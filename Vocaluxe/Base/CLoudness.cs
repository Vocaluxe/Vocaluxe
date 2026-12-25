#region license
// This file is part of Vocaluxe.
// 
// Vocaluxe is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// Vocaluxe is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with Vocaluxe. If not, see <http://www.gnu.org/licenses/>.
#endregion

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Vocaluxe.Lib.Database;
using Vocaluxe.Lib.Sound;
using VocaluxeLib;
using VocaluxeLib.Log;
using VocaluxeLib.Songs;

namespace Vocaluxe.Base
{
    static class CLoudness
    {
        private const float _TargetLoudness = -16f;
        private const float _MaxBoost = 6f;
        private const float _Headroom = 1f;
        private const int _CommitInterval = 20;
        private const int _PauseSleepMs = 100;

        private static CLoudnessDB _DB;
        private static readonly ConcurrentDictionary<string, SLoudnessEntry> _Entries = new ConcurrentDictionary<string, SLoudnessEntry>(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, SLoudnessEntry> _Verified = new ConcurrentDictionary<string, SLoudnessEntry>(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, bool> _Failed = new ConcurrentDictionary<string, bool>(StringComparer.Ordinal);
        private static volatile Dictionary<string, string> _References = new Dictionary<string, string>(StringComparer.Ordinal);
        // Instrumental and vocals of the songs that are played next, _References is empty until all songs were collected
        private static readonly ConcurrentDictionary<string, string> _QueueReferences = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

        private static readonly object _ThreadLock = new object();
        private static Thread _Thread;
        private static volatile bool _Stop;
        private static volatile bool _Restart;
        private static volatile bool _Paused;
        private static volatile bool _Unavailable;
        // Files to measure first, even while the analysis is paused. Never modify the array, replace it
        private static volatile string[] _PriorityFiles = Array.Empty<string>();
        private static volatile HashSet<string> _BackgroundFiles = new HashSet<string>(StringComparer.Ordinal);
        private static CSong _LastPrioritizedSong;
        private static Dictionary<string, string> _LastPrioritizedReferences;
        private static string _LastPrioritizedReference;
        private static int _Version;
        private static int _BackgroundVersion;
        private static int _Measured;
        private static int _Uncommitted;
        private static bool _DBFailed;

        public static bool Enabled
        {
            get { return CConfig.Config.Sound.LoudnessNormalization == EOffOn.TR_CONFIG_ON; }
        }

        public static int Version
        {
            get { return Volatile.Read(ref _Version); }
        }

        /// <summary>
        ///     Changes if a file of the background music was measured. Only its volume is adjusted during the playback,
        ///     songs (e.g. the preview) keep their volume until they are loaded again.
        /// </summary>
        public static int BackgroundVersion
        {
            get { return Volatile.Read(ref _BackgroundVersion); }
        }

        /// <summary>
        ///     Pauses the analysis, except for the prioritized files
        /// </summary>
        public static bool Paused
        {
            get { return _Paused; }
            set { _Paused = value; }
        }

        public static void Init()
        {
            var db = new CLoudnessDB(Path.Combine(CSettings.DataFolder, CSettings.FileNameLoudnessDB));
            try
            {
                if (!db.Init())
                {
                    CLog.Error("Error initializing Loudness-DB");
                    db.Close();
                    return;
                }

                foreach (var entry in db.LoadAll())
                {
                    _Entries[entry.Key] = entry.Value;
                }
            }
            catch (Exception e)
            {
                CLog.Error(e, "Error loading Loudness-DB");
                db.Close();
                return;
            }

            _DB = db;
        }

        public static void Close()
        {
            _Stop = true;

            Thread thread;
            lock (_ThreadLock)
            {
                thread = _Thread;
            }

            if (thread != null)
            {
                thread.Join(5000);
            }

            if (_DB != null)
            {
                _DB.Close();
                _DB = null;
            }
        }

        public static void StartAnalysis()
        {
            Interlocked.Increment(ref _Version);
            if (!Enabled || _Unavailable || _DB == null || !CSongs.SongsLoaded)
            {
                return;
            }

            lock (_ThreadLock)
            {
                if (_Thread != null)
                {
                    _Restart = true;
                    return;
                }

                _StartThread();
            }
        }

        public static void Prioritize(CSong song)
        {
            if (!Enabled || song == null)
            {
                return;
            }

            var references = _References;
            if (song != _LastPrioritizedSong || references != _LastPrioritizedReferences)
            {
                _LastPrioritizedSong = null;
                if (!references.TryGetValue(song.GetMP3(), out var reference) && (!song.HasInstrumental() || !references.TryGetValue(song.GetInstrumental(), out reference)))
                {
                    return;
                }

                _LastPrioritizedSong = song;
                _LastPrioritizedReferences = references;
                _LastPrioritizedReference = reference;
            }

            var file = _LastPrioritizedReference;
            var files = _PriorityFiles;
            if ((files.Length != 1 || files[0] != file) && _NeedsMeasurement(file))
            {
                _SetPriorityFiles(new[] { file });
            }
        }

        /// <summary>
        ///     Prioritizes the songs that are played next, in the given order
        /// </summary>
        public static void Prioritize(IEnumerable<CSong> songs)
        {
            if (!Enabled)
            {
                return;
            }

            var files = new List<string>();
            foreach (var song in songs.Where(song => song != null))
            {
                var reference = _GetReference(song);
                if (reference == null)
                {
                    continue;
                }

                if (song.HasInstrumental())
                {
                    _QueueReferences[song.GetInstrumental()] = reference;
                }

                if (song.HasVocals())
                {
                    _QueueReferences[song.GetVocals()] = reference;
                }

                if (_NeedsMeasurement(reference) && !files.Contains(reference))
                {
                    files.Add(reference);
                }
            }

            if (files.Count > 0)
            {
                _SetPriorityFiles(files.ToArray());
            }
        }

        /// <summary>
        ///     Returns true as long as the loudness of a prioritized song is not known, but will be soon
        /// </summary>
        public static bool IsPending(CSong song)
        {
            var files = _PriorityFiles;
            if (!Enabled || _Unavailable || song == null || files.Length == 0)
            {
                return false;
            }

            if (!_References.TryGetValue(song.GetMP3(), out var file))
            {
                file = _GetReference(song);
            }

            return _NeedsMeasurement(file) && files.Contains(file) && !_TryGetCurrent(file, out _);
        }

        public static bool IsBackgroundMusic(string file)
        {
            return file != null && _BackgroundFiles.Contains(file);
        }

        private static bool _NeedsMeasurement(string file)
        {
            return !string.IsNullOrEmpty(file) && !_Failed.ContainsKey(file) && !_Verified.ContainsKey(file);
        }

        private static string _GetPriorityFile()
        {
            foreach (var file in _PriorityFiles)
            {
                if (_NeedsMeasurement(file))
                {
                    return file;
                }
            }

            return null;
        }

        private static void _SetPriorityFiles(string[] files)
        {
            if (!Enabled || _Unavailable || _DB == null)
            {
                return;
            }

            _PriorityFiles = files;
            if (!CSongs.SongsLoaded)
            {
                return;
            }

            lock (_ThreadLock)
            {
                if (_Thread == null)
                {
                    _StartThread();
                }
            }
        }

        private static void _StartThread()
        {
            _Restart = false;
            _Thread = new Thread(_Analyze) { Name = "LoudnessAnalyzer", IsBackground = true, Priority = ThreadPriority.Lowest };
            _Thread.Start();
        }

        public static float GetGain(string file)
        {
            if (!Enabled || string.IsNullOrEmpty(file))
            {
                return 1f;
            }

            var isKnown = _References.TryGetValue(file, out var reference) || _QueueReferences.TryGetValue(file, out reference);
            if (!isKnown)
            {
                reference = file;
            }

            if (!_Verified.TryGetValue(reference, out var entry) && (!_TryGetCurrent(reference, out entry) || entry.Failed))
            {
                var files = _PriorityFiles;
                if (isKnown && _NeedsMeasurement(reference) && !files.Contains(reference))
                {
                    _SetPriorityFiles(files.Prepend(reference).ToArray());
                }

                return 1f;
            }

            return (float)Math.Pow(10.0, _GetGainDb(entry.Loudness, entry.Peak) / 20.0);
        }

        private static float _GetGainDb(float loudness, float peak)
        {
            var gainDb = _TargetLoudness - loudness;
            if (gainDb > 0f)
            {
                gainDb = Math.Min(gainDb, _MaxBoost);
                if (peak > 0f)
                {
                    gainDb = Math.Max(0f, Math.Min(gainDb, (float)(-20.0 * Math.Log10(peak)) - _Headroom));
                }
            }

            return gainDb;
        }

        /// <summary>
        ///     The peak only limits a boost. The true peak is never lower than the sample peak, so if that one already prevents
        ///     the boost (or if the file is loud enough) there is no need for the slow measurement of the true peak.
        ///     Increase CSettings.DatabaseLoudnessVersion if the constants for the gain are changed!
        /// </summary>
        private static bool _NeedsTruePeak(float loudness, float samplePeak)
        {
            return _GetGainDb(loudness, samplePeak) > 0f;
        }

        private static bool _IsUpToDate(string file, SLoudnessEntry entry)
        {
            try
            {
                var info = new FileInfo(file);
                return info.Exists && info.Length == entry.FileSize && info.LastWriteTimeUtc.Ticks == entry.LastWrite;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string _GetReference(CSong song)
        {
            if (!string.IsNullOrEmpty(song.Audio) && File.Exists(song.GetMP3()))
            {
                return song.GetMP3();
            }

            if (song.HasInstrumental() && File.Exists(song.GetInstrumental()))
            {
                return song.GetInstrumental();
            }

            return null;
        }

        private static IEnumerable<string> _GetProgramSounds()
        {
            return CHelper.ListSoundFiles(Path.Combine(CSettings.ProgramFolder, CSettings.FolderNameSounds), true, true)
                .Where(file => Path.GetFileName(file) != CSettings.FileNameSoundT440);
        }

        private static List<string> _CollectFiles(CLoudnessDB db)
        {
            var files = new List<string>();
            var references = new Dictionary<string, string>(StringComparer.Ordinal);

            var backgroundFiles = CHelper.ListSoundFiles(CSettings.FolderNameBackgroundMusic, true, true).ToList();
            _BackgroundFiles = new HashSet<string>(backgroundFiles, StringComparer.Ordinal);

            foreach (var file in backgroundFiles.Concat(_GetProgramSounds()))
            {
                if (references.TryAdd(file, file))
                {
                    files.Add(file);
                }
            }

            foreach (var song in CSongs.AllSongs.ToList())
            {
                // Only looks for the files, so there is no need to pause
                if (_HandlePriority(db, false))
                {
                    return null;
                }

                var reference = _GetReference(song);
                if (reference == null)
                {
                    continue;
                }

                if (!references.ContainsKey(reference))
                {
                    files.Add(reference);
                }

                references[reference] = reference;

                if (song.HasInstrumental())
                {
                    references[song.GetInstrumental()] = reference;
                }

                if (song.HasVocals())
                {
                    references[song.GetVocals()] = reference;
                }
            }

            _References = references;
            return files;
        }

        private static string _GetSongFolder(List<string> songFolders, string file)
        {
            return songFolders.FirstOrDefault(folder => file.StartsWith(folder, StringComparison.Ordinal));
        }

        private static bool _Prune(CLoudnessDB db, List<string> files)
        {
            var known = new HashSet<string>(files, StringComparer.Ordinal);
            // The longest folder first, one song folder can contain another one
            var songFolders = CConfig.SongFolders.Select(folder => folder.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar)
                .OrderByDescending(folder => folder.Length).ToList();
            // The mount point of a disconnected drive still exists, so a folder without any song says nothing about its files
            var foldersWithSongs = new HashSet<string>(files.Select(file => _GetSongFolder(songFolders, file)).Where(folder => folder != null), StringComparer.Ordinal);

            foreach (var file in _Entries.Keys.ToList())
            {
                if (known.Contains(file))
                {
                    continue;
                }

                if (_HandlePriority(db))
                {
                    return false;
                }

                var songFolder = _GetSongFolder(songFolders, file);
                var obsolete = songFolder != null ? foldersWithSongs.Contains(songFolder) : !File.Exists(file);
                if (obsolete && _Entries.TryRemove(file, out _))
                {
                    _Verified.TryRemove(file, out _);
                    _Failed.TryRemove(file, out _);
                    _Save(db, () => db.Delete(file));
                }
            }

            return true;
        }

        private static bool _MustAbort()
        {
            return _Stop || _Restart || _Unavailable || !Enabled;
        }

        /// <summary>
        ///     Waits during a pause, unless the file is the prioritized one.
        /// </summary>
        /// <returns>True if the measurement of the file must be aborted</returns>
        private static bool _WaitAndCheckAbort(CLoudnessDB db, string file)
        {
            while (!_MustAbort())
            {
                var priorityFile = _GetPriorityFile();
                if (priorityFile != null)
                {
                    return priorityFile != file;
                }

                if (!_Paused)
                {
                    return false;
                }

                _Commit(db);
                Thread.Sleep(_PauseSleepMs);
            }

            return true;
        }

        /// <summary>
        ///     Measures the prioritized files and waits during a pause (if wanted).
        /// </summary>
        /// <returns>True if the analysis must be aborted</returns>
        private static bool _HandlePriority(CLoudnessDB db, bool waitWhilePaused = true)
        {
            while (!_MustAbort())
            {
                var file = _GetPriorityFile();
                if (file != null)
                {
                    _Process(db, file);
                }
                else if (_Paused && waitWhilePaused)
                {
                    _Commit(db);
                    Thread.Sleep(_PauseSleepMs);
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        ///     Changes the database. If this fails (e.g. the disk is full) the analysis goes on without it, the results are kept in memory then.
        /// </summary>
        private static void _Save(CLoudnessDB db, Action change)
        {
            if (_DBFailed)
            {
                return;
            }

            try
            {
                change();
                if (++_Uncommitted >= _CommitInterval)
                {
                    db.Commit();
                    _Uncommitted = 0;
                }
            }
            catch (Exception e)
            {
                _HandleDBError(e);
            }
        }

        private static void _Commit(CLoudnessDB db)
        {
            if (_DBFailed || _Uncommitted == 0)
            {
                return;
            }

            try
            {
                db.Commit();
                _Uncommitted = 0;
            }
            catch (Exception e)
            {
                _HandleDBError(e);
            }
        }

        private static void _HandleDBError(Exception e)
        {
            _DBFailed = true;
            CLog.Error(e, "Error writing Loudness-DB, the loudness is not stored until the next start of the program");
        }

        private static void _Publish(string file, SLoudnessEntry entry)
        {
            if (entry.Failed)
            {
                _Verified.TryRemove(file, out _);
                _Failed[file] = true;
            }
            else
            {
                _Failed.TryRemove(file, out _);
                _Verified[file] = entry;
            }
        }

        private static bool _TryGetCurrent(string file, out SLoudnessEntry entry)
        {
            return _Entries.TryGetValue(file, out entry) && _IsUpToDate(file, entry);
        }

        private static List<string> _Verify(CLoudnessDB db, List<string> files)
        {
            var pending = new List<string>();
            foreach (var file in files)
            {
                if (_HandlePriority(db))
                {
                    return null;
                }

                if (_TryGetCurrent(file, out var entry))
                {
                    _Publish(file, entry);
                }
                else
                {
                    pending.Add(file);
                }
            }

            return pending;
        }

        private static bool _Process(CLoudnessDB db, string file)
        {
            if (_TryGetCurrent(file, out var cached))
            {
                _Publish(file, cached);
                return true;
            }

            var entry = new SLoudnessEntry();
            var aborted = false;
            var error = false;
            var success = false;
            try
            {
                var info = new FileInfo(file);
                entry.FileSize = info.Length;
                entry.LastWrite = info.LastWriteTimeUtc.Ticks;
                success = CLoudnessMeter.Measure(file, () => aborted = _WaitAndCheckAbort(db, file), _NeedsTruePeak, out entry.Loudness, out entry.Peak);
            }
            catch (Exception e)
            {
                CLog.Error(e, "Error measuring loudness of {File}", CLog.Params(file));
                error = true;
            }

            if (aborted)
            {
                return false;
            }

            entry.Failed = !success;
            if (error || (entry.Failed && !_IsUpToDate(file, entry)))
            {
                // Not stored, so the next start of the program tries it again (e.g. with another version of FFmpeg)
                _Publish(file, entry);
                return true;
            }

            _Entries[file] = entry;
            _Publish(file, entry);
            if (success)
            {
                _Measured++;
                if (IsBackgroundMusic(file))
                {
                    Interlocked.Increment(ref _BackgroundVersion);
                }
            }

            _Save(db, () => db.Store(file, entry));
            return true;
        }

        private static void _Analyze()
        {
            var db = _DB;
            _Measured = 0;
            try
            {
                if (!CLoudnessMeter.IsAvailable(out var reason))
                {
                    _Unavailable = true;
                    CLog.Error("Loudness can't be measured, libavfilter of FFmpeg is missing or incomplete: {Reason}", CLog.Params(reason));
                    return;
                }

                var files = _CollectFiles(db);
                if (files != null && _Prune(db, files))
                {
                    files = _Verify(db, files);
                }
                else
                {
                    files = null;
                }

                var index = 0;
                while (files != null && !_HandlePriority(db) && index < files.Count)
                {
                    if (_Process(db, files[index]))
                    {
                        index++;
                    }
                }

                _Commit(db);
                if (_Measured > 0)
                {
                    CLog.Information("Measured loudness of {Count} files", CLog.Params(_Measured));
                }
            }
            catch (Exception e)
            {
                CLog.Error(e, "Error measuring song loudness");
                _PriorityFiles = Array.Empty<string>();
            }
            finally
            {
                lock (_ThreadLock)
                {
                    _Thread = null;
                    if (!_Stop && !_Unavailable && Enabled && (_Restart || _GetPriorityFile() != null))
                    {
                        _StartThread();
                    }
                }
            }
        }
    }
}
