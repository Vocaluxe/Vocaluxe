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
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using VocaluxeLib;
using VocaluxeLib.Draw;
using VocaluxeLib.Log;
using VocaluxeLib.Songs;
using VocaluxeLib.Xml;

namespace Vocaluxe.Base
{
    static class CCover
    {
        private const string _NoCoverName = "No Cover";
        private const string _NoCoverNameAlt = "NoCover";
        private const string _CoverCacheFolderName = "CoverCache";
        private const int _CoverCacheVersion = 1;
        private static readonly Dictionary<string, CTextureRef> _Covers = new Dictionary<string, CTextureRef>();
        private static readonly Dictionary<ECoverGeneratorType, CCoverGenerator> _CoverGenerators = new Dictionary<ECoverGeneratorType, CCoverGenerator>();
        private static readonly List<SThemeCover> _CoverThemes = new List<SThemeCover>();
        private static readonly CancellationTokenSource _CancelToken = new CancellationTokenSource();

        public static CTextureRef NoCover { get; private set; }

        public static bool Init()
        {
            _LoadCoverThemes();
            return _CoverThemes.Count != 0 && _LoadCovers();
        }

        public static void Close()
        {
            _CancelToken.Cancel();
            _UnloadCovers();
            _CoverThemes.Clear();
        }

        /// <summary>
        ///     Returns an array of CoverThemes-Names
        /// </summary>
        public static string[] CoverThemes
        {
            get { return _CoverThemes.Select(th => th.Info.Name).ToArray(); }
        }

        /// <summary>
        ///     Returns the current cover theme index
        /// </summary>
        /// <returns></returns>
        public static int GetCoverThemeIndex()
        {
            for (var i = 0; i < _CoverThemes.Count; i++)
            {
                if (_CoverThemes[i].Info.Name == CConfig.Config.Theme.CoverTheme)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        ///     Returns a Texture reference for a given cover name. Returns "NoCover" if the cover does not exist.
        /// </summary>
        public static CTextureRef Cover(string name)
        {
            lock (_Covers)
            {
                if (!_CoverExists(name))
                {
                    return NoCover;
                }

                return _Covers[name];
            }
        }

        public static CTextureRef GenerateCover(string text, ECoverGeneratorType type, CSong firstSong)
        {
            lock (_Covers)
            {
                if (_CoverExists(text))
                    return _Covers[text];
            }

            CTextureRef texture;
            if (_TryLoadCachedCover(text, type, firstSong, out texture))
            {
                lock (_Covers)
                {
                    if (!_CoverExists(text))
                        _Covers.Add(text, texture);
                    else
                    {
                        var existingTexture = _Covers[text];
                        CDraw.RemoveTexture(ref texture);
                        texture = existingTexture;
                    }
                }

                return texture;
            }

            texture = CDraw.CopyTexture(NoCover);
            var startGeneration = false;

            lock (_Covers)
            {
                if (!_CoverExists(text))
                {
                    _Covers.Add(text, texture);
                    startGeneration = true;
                }
                else
                {
                    var existingTexture = _Covers[text];
                    CDraw.RemoveTexture(ref texture);
                    texture = existingTexture;
                }
            }

            if (startGeneration)
            {
                Task.Factory.StartNew(() =>
                {
                    _CancelToken.Token.ThrowIfCancellationRequested();

                    var firstCoverPath = firstSong != null ? Path.Combine(firstSong.Folder, firstSong.Cover) : null;
                    var coverBmp = !_CoverGenerators.ContainsKey(type)
                        ? null
                        : _CoverGenerators[type].GetCover(text, firstCoverPath);

                    _CancelToken.Token.ThrowIfCancellationRequested();

                    if (coverBmp == null && _CoverGenerators.ContainsKey(ECoverGeneratorType.Default))
                        coverBmp = _CoverGenerators[ECoverGeneratorType.Default].GetCover(text, firstCoverPath);

                    _CancelToken.Token.ThrowIfCancellationRequested();

                    if (coverBmp != null)
                    {
                        _TrySaveCachedCover(text, type, firstSong, coverBmp);
                        CDraw.EnqueueTextureUpdate(texture, coverBmp);
                    }

                    _CancelToken.Token.ThrowIfCancellationRequested();
                }, _CancelToken.Token);
            }

            return texture;
        }

        /// <summary>
        ///     Returns true if a cover with the given name exists.
        ///     MUST HOLD _Covers lock at this point
        /// </summary>
        private static bool _CoverExists(string name)
        {
            return _Covers.ContainsKey(name);
        }

        /// <summary>
        ///     Reloads cover to use a new cover-theme
        /// </summary>
        public static void ReloadCovers()
        {
            _UnloadCovers();
            _LoadCovers();

            // Stefan1200: Added a workaround to fix issue #446, because switching the cover theme gets bugged on the song screen and needed a game restart.
            //             Toggle the tabs view fixes this bug somehow.
            CSongs.Categorizer.Tabs = CConfig.Config.Game.Tabs == EOffOn.TR_CONFIG_ON ? EOffOn.TR_CONFIG_OFF : EOffOn.TR_CONFIG_ON;
            CSongs.Categorizer.Tabs = CConfig.Config.Game.Tabs;
        }

        private static void _UnloadCovers()
        {
            lock (_Covers)
            {
                foreach (var key in _Covers.Keys)
                {
                    var texture = _Covers[key];
                    CDraw.RemoveTexture(ref texture);
                }

                _Covers.Clear();
            }

            lock (_CoverGenerators)
            {
                _CoverGenerators.Clear();
            }
        }

        /// <summary>
        ///     Returns a SCoverTheme by cover-theme-name
        /// </summary>
        private static SThemeCover _GetCoverTheme()
        {
            var index = GetCoverThemeIndex();
            if (index < 0)
            {
                index = 0;
                CConfig.Config.Theme.CoverTheme = _CoverThemes[0].Info.Name;
            }

            return _CoverThemes[index];
        }

        /// <summary>
        ///     Loads all cover-themes to list.
        /// </summary>
        private static void _LoadCoverThemes()
        {
            _CoverThemes.Clear();

            var folderPath = Path.Combine(CSettings.ProgramFolder, CSettings.FolderNameCover);
            var files = CHelper.ListFiles(folderPath, "*.xml");

            var xml = new CXmlDeserializer();
            foreach (var file in files)
            {
                SThemeCover theme;
                try
                {
                    theme = xml.Deserialize<SThemeCover>(Path.Combine(folderPath, file));
                }
                catch (Exception e) when (e is CXmlException || e is System.Xml.XmlException)
                {
                    CLog.Error("Error loading cover theme " + file + ": " + e);
                    continue;
                }

                if (!string.IsNullOrEmpty(theme.Info.Folder) && !string.IsNullOrEmpty(theme.Info.Name))
                {
                    theme.FolderPath = Path.Combine(folderPath, theme.Info.Folder);
                    _CoverThemes.Add(theme);
                }
            }
        }

        /// <summary>
        ///     Loads all covers from the theme
        /// </summary>
        private static bool _LoadCovers()
        {
            var coverTheme = _GetCoverTheme();

            Debug.Assert(!string.IsNullOrEmpty(coverTheme.Info.Name));

            var files = CHelper.ListImageFiles(coverTheme.FolderPath, true, true);

            lock (_Covers)
            {
                foreach (var file in files)
                {
                    _AddCover(Path.GetFileNameWithoutExtension(file), file);
                }

                if (_CoverExists(_NoCoverName))
                {
                    NoCover = _Covers[_NoCoverName];
                }
                else if (_CoverExists(_NoCoverNameAlt))
                {
                    NoCover = _Covers[_NoCoverNameAlt];
                }
                else
                {
                    CLog.Fatal("Covertheme \"{ThemeName}\" does not include a cover file named \"{MissingFileName}\" and cannot be used!",
                        CLog.Params(coverTheme.Info.Name, _NoCoverName));
                    _UnloadCovers();
                    // Remove current theme and recursively try the other themes
                    _CoverThemes.Remove(coverTheme);
                    return _CoverThemes.Count > 0 && _LoadCovers();
                }
            }

            _LoadCoverGenerators(coverTheme);
            return true;
        }

        public static ECoverGeneratorType _SongSortingToType(ESongSorting sorting)
        {
            switch (sorting)
            {
                case ESongSorting.TR_CONFIG_NONE:
                    return ECoverGeneratorType.Default;
                case ESongSorting.TR_CONFIG_FOLDER:
                    return ECoverGeneratorType.Folder;
                case ESongSorting.TR_CONFIG_ARTIST:
                    return ECoverGeneratorType.Artist;
                case ESongSorting.TR_CONFIG_ARTIST_LETTER:
                case ESongSorting.TR_CONFIG_TITLE_LETTER:
                    return ECoverGeneratorType.Letter;
                case ESongSorting.TR_CONFIG_EDITION:
                    return ECoverGeneratorType.Edition;
                case ESongSorting.TR_CONFIG_GENRE:
                    return ECoverGeneratorType.Genre;
                case ESongSorting.TR_CONFIG_TAGS:
                    return ECoverGeneratorType.Tags;
                case ESongSorting.TR_CONFIG_LANGUAGE:
                    return ECoverGeneratorType.Language;
                case ESongSorting.TR_CONFIG_YEAR:
                    return ECoverGeneratorType.Year;
                case ESongSorting.TR_CONFIG_DECADE:
                    return ECoverGeneratorType.Decade;
                case ESongSorting.TR_CONFIG_DATEADDED:
                    return ECoverGeneratorType.Date;
                default:
                    throw new ArgumentOutOfRangeException("sorting");
            }
        }

        private static void _LoadCoverGenerators(SThemeCover coverTheme)
        {
            lock (_CoverGenerators)
            {
                foreach (var theme in coverTheme.CoverGenerators)
                {
                    if (_CoverGenerators.ContainsKey(theme.Type))
                    {
                        continue;
                    }

                    var el = new CCoverGenerator(theme, coverTheme.FolderPath);
                    _CoverGenerators.Add(theme.Type, el);
                }
            }
        }

        /// <summary>
        ///     Ads a cover with the given name if it does not exist yet
        /// </summary>
        /// <param name="name">Name of the cover</param>
        /// <param name="file">Filename of image file</param>
        private static void _AddCover(string name, string file)
        {
            lock (_Covers)
            {
                if (!_CoverExists(name))
                {
                    _Covers.Add(name, CDraw.AddTexture(file));
                }
            }
        }
        
        private static bool _TryLoadCachedCover(string text, ECoverGeneratorType type, CSong firstSong, out CTextureRef texture)
        {
            texture = null;
            try
            {
                var coverTheme = _GetCoverTheme();
                var cachePath = _GetCoverCacheFilePath(text, type, firstSong, coverTheme);
                if (!File.Exists(cachePath))
                    return false;

                texture = CDraw.AddTexture(cachePath);
                return texture != null;
            }
            catch (Exception e)
            {
                CLog.Error("Error loading generated cover cache: " + e);
                return false;
            }
        }

        private static void _TrySaveCachedCover(string text, ECoverGeneratorType type, CSong firstSong, SKBitmap bmp)
        {
            try
            {
                var coverTheme = _GetCoverTheme();
                var cachePath = _GetCoverCacheFilePath(text, type, firstSong, coverTheme);
                var cacheFolder = Path.GetDirectoryName(cachePath);
                if (string.IsNullOrEmpty(cacheFolder))
                    return;

                Directory.CreateDirectory(cacheFolder);

                var tmpPath = cachePath + ".tmp";
                using (var stream = File.Create(tmpPath))
                {
                    bmp.Encode(stream, SKEncodedImageFormat.Png, 100);
                }

                if (File.Exists(cachePath))
                    File.Delete(cachePath);

                File.Move(tmpPath, cachePath);
            }
            catch (Exception e)
            {
                CLog.Error("Error writing generated cover cache: " + e);
            }
        }

        private static string _GetCoverCacheFolder(SThemeCover coverTheme)
        {
            // DataFolder is writable in every build (equals ProgramFolder for portable builds)
            return Path.Combine(CSettings.DataFolder, _CoverCacheFolderName, coverTheme.Info.Name);
        }

        private static string _GetCoverCacheFilePath(string text, ECoverGeneratorType type, CSong firstSong, SThemeCover coverTheme)
        {
            return Path.Combine(_GetCoverCacheFolder(coverTheme), _GetCoverCacheKey(text, type, firstSong, coverTheme) + ".png");
        }

        private static string _GetCoverCacheKey(string text, ECoverGeneratorType type, CSong firstSong, SThemeCover coverTheme)
        {
            var firstCoverPath = firstSong != null ? Path.Combine(firstSong.Folder, firstSong.Cover) : "";
            var firstCoverStamp = "";

            if (!string.IsNullOrEmpty(firstCoverPath) && File.Exists(firstCoverPath))
                firstCoverStamp = File.GetLastWriteTimeUtc(firstCoverPath).Ticks.ToString();

            var rawKey = string.Join("|",
                _CoverCacheVersion,
                coverTheme.Info.Name,
                type,
                text,
                firstCoverPath,
                firstCoverStamp
            );

            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(rawKey));
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
    }
}
