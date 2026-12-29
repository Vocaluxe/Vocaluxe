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
using System.IO;
using Vocaluxe.Lib.Database;
using VocaluxeLib;
using VocaluxeLib.Draw;
using VocaluxeLib.Log;

namespace Vocaluxe.Base
{
    static class CDataBase
    {
        private static CHighscoreDB _HighscoreDB;
        private static CCoverDB _CoverDB;

        public static bool Init()
        {
            _HighscoreDB = new CHighscoreDB(CConfig.FileHighscoreDB);
            _CoverDB = new CCoverDB(Path.Combine(CSettings.DataFolder, CSettings.FileNameCoverDB));

            if (!_HighscoreDB.Init())
            {
                CLog.Fatal("Error initializing Highscore-DB");
                return false;
            }

            if (!_CoverDB.Init())
            {
                CLog.Fatal("Error initializing Cover-DB");
                return false;
            }

            return true;
        }

        public static void Close()
        {
            if (_HighscoreDB != null)
            {
                _HighscoreDB.Close();
                _HighscoreDB = null;
            }

            if (_CoverDB != null)
            {
                _CoverDB.Close();
                _CoverDB = null;
            }
        }

        public static void BeginSongInfoCache()
        {
            if (_HighscoreDB != null)
            {
                _HighscoreDB.BeginSongInfoCache();
            }
        }

        public static void EndSongInfoCache()
        {
            if (_HighscoreDB != null)
            {
                _HighscoreDB.EndSongInfoCache();
            }
        }

        public static bool GetDataBaseSongInfos(string artist, string title, out int numPlayed, out DateTime dateAdded, out int highscoreId)
        {
            if (_HighscoreDB == null)
            {
                numPlayed = 0;
                dateAdded = new DateTime();
                highscoreId = 0;
                return false;
            }

            return _HighscoreDB.GetDataBaseSongInfos(artist, title, out numPlayed, out dateAdded, out highscoreId);
        }

        public static List<SDBStatisticsScore> LoadRecentScores(int count)
        {
            return _HighscoreDB == null ? new List<SDBStatisticsScore>() : _HighscoreDB.LoadRecentScores(count);
        }

        public static List<SDBStatisticsScore> LoadTopScores(EGameDifficulty difficulty, int count)
        {
            return _HighscoreDB == null ? new List<SDBStatisticsScore>() : _HighscoreDB.LoadTopScores(difficulty, count);
        }

        public static List<SDBStatisticsScore> LoadPlayerScores(string playerName)
        {
            return _HighscoreDB == null ? new List<SDBStatisticsScore>() : _HighscoreDB.LoadPlayerScores(playerName);
        }

        public static List<SDBPlayerStatistics> LoadPlayerStatistics()
        {
            return _HighscoreDB == null ? new List<SDBPlayerStatistics>() : _HighscoreDB.LoadPlayerStatistics();
        }

        public static List<SDBScoreEntry> LoadScore(int songId, EGameMode gameMode, EHighscoreStyle style)
        {
            return _HighscoreDB == null ? null : _HighscoreDB.LoadScore(songId, gameMode, style);
        }

        public static int AddScore(SPlayer player)
        {
            return _HighscoreDB == null ? -1 : _HighscoreDB.AddScore(player);
        }

        public static void IncreaseSongCounter(int dataBaseSongId)
        {
            if (_HighscoreDB != null)
            {
                _HighscoreDB.IncreaseSongCounter(dataBaseSongId);
            }
        }

        public static bool GetCover(string fileName, ref CTextureRef tex, int maxSize)
        {
            return _CoverDB != null && _CoverDB.GetCover(fileName, ref tex, maxSize);
        }

        public static void CommitCovers()
        {
            if (_CoverDB != null)
            {
                _CoverDB.CommitCovers();
            }
        }
    }
}