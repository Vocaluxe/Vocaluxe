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
using System.Linq;
using Vocaluxe.Base;
using Vocaluxe.Lib.Database;
using VocaluxeLib;
using VocaluxeLib.Menu;
using VocaluxeLib.Songs;

namespace Vocaluxe.Screens
{
    public class CScreenStatisticsPlayer : CMenu
    {
        protected override int _ScreenVersion
        {
            get { return 1; }
        }

        private const int _NumBest = 5;
        private const int _NumHistory = 20;

        private const string _StaticAvatar = "StaticAvatar";
        private const string _StaticFavoriteCover = "StaticFavoriteCover";
        private const string _StaticHistoryAverage = "StaticHistoryAverage";
        private const string _TextTitle = "TextTitle";
        private const string _TextName = "TextName";
        private const string _TextSongsValue = "TextSongsValue";
        private const string _TextAverageValue = "TextAverageValue";
        private const string _TextBestValue = "TextBestValue";
        private const string _TextHighscoresValue = "TextHighscoresValue";
        private const string _TextDuetsValue = "TextDuetsValue";
        private const string _TextFavoriteTitle = "TextFavoriteTitle";
        private const string _TextFavoriteArtist = "TextFavoriteArtist";
        private const string _TextFavoriteCount = "TextFavoriteCount";
        private const string _TextHistoryAverage = "TextHistoryAverage";
        private const string _TextHistoryFirst = "TextHistoryFirst";
        private const string _TextHistoryLast = "TextHistoryLast";
        private const string _BestColor = "Top1Color";

        private string[] _StaticHistory;
        private string[] _StaticBestCover;
        private string[] _TextBestTitle;
        private string[] _TextBestInfo;
        private string[] _TextBestScore;
        private string[] _ProgressBarBest;

        private readonly Dictionary<string, CSong> _Covers = new Dictionary<string, CSong>();
        private List<SDBPlayerStatistics> _Players = new List<SDBPlayerStatistics>();
        private SRectF _HistoryRect;
        private SColorF _HistoryColor;
        private int _Player;

        public static string PlayerName { get; set; } = string.Empty;

        public override EMusicType CurrentMusicType
        {
            get { return EMusicType.Background; }
        }

        public override void Init()
        {
            base.Init();

            _StaticHistory = _GetNames("StaticHistory", _NumHistory);
            _StaticBestCover = _GetNames("StaticBestCover", _NumBest);
            _TextBestTitle = _GetNames("TextBestTitle", _NumBest);
            _TextBestInfo = _GetNames("TextBestInfo", _NumBest);
            _TextBestScore = _GetNames("TextBestScore", _NumBest);
            _ProgressBarBest = _GetNames("ProgressBarBest", _NumBest);

            _ThemeStatics = new[] { _StaticAvatar, _StaticFavoriteCover, _StaticHistoryAverage }.Concat(_StaticHistory).Concat(_StaticBestCover).ToArray();
            _ThemeTexts = new[]
            {
                _TextTitle, _TextName, _TextSongsValue, _TextAverageValue, _TextBestValue, _TextHighscoresValue, _TextDuetsValue, _TextFavoriteTitle,
                _TextFavoriteArtist, _TextFavoriteCount, _TextHistoryAverage, _TextHistoryFirst, _TextHistoryLast
            }.Concat(_TextBestTitle).Concat(_TextBestInfo).Concat(_TextBestScore).ToArray();
            _ThemeProgressBars = _ProgressBarBest;
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            foreach (var name in _StaticBestCover.Concat(new[] { _StaticAvatar, _StaticFavoriteCover }))
            {
                _Statics[name].Aspect = EAspect.Crop;
            }

            _HistoryRect = _Statics[_StaticHistory[0]].Rect;
            _HistoryColor = _Statics[_StaticHistory[0]].Color;
        }

        public override void OnShow()
        {
            base.OnShow();

            _Players = CDataBase.LoadPlayerStatistics();
            _Player = Math.Max(0, _Players.FindIndex(player => player.PlayerName == PlayerName));
            _Update();
        }

        public override bool HandleInput(SKeyEvent keyEvent)
        {
            base.HandleInput(keyEvent);

            if (keyEvent.KeyPressed)
            {
                return true;
            }

            switch (keyEvent.Key)
            {
                case Keys.Left:
                    _ChangePlayer(-1);
                    break;

                case Keys.Right:
                    _ChangePlayer(1);
                    break;

                case Keys.Escape:
                case Keys.Back:
                case Keys.Enter:
                    CGraphics.FadeTo(EScreen.StatisticsDetail);
                    break;
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            base.HandleMouse(mouseEvent);

            if (mouseEvent.Wheel != 0)
            {
                _ChangePlayer(mouseEvent.Wheel);
            }

            if (mouseEvent.LB && CHelper.IsInBounds(_Texts[_TextTitle].Rect, mouseEvent))
            {
                _ChangePlayer(1);
            }

            if (mouseEvent.RB)
            {
                CGraphics.FadeTo(EScreen.StatisticsDetail);
            }

            return true;
        }

        public override bool UpdateGame()
        {
            _UpdateCovers();
            return true;
        }

        private static string[] _GetNames(string prefix, int count)
        {
            return Enumerable.Range(1, count).Select(i => prefix + i).ToArray();
        }

        private void _ChangePlayer(int step)
        {
            if (_Players.Count <= 1)
            {
                return;
            }

            _Player = (_Player + Math.Sign(step) + _Players.Count) % _Players.Count;
            PlayerName = _Players[_Player].PlayerName;
            _Update();
        }

        private void _Update()
        {
            _Covers.Clear();
            var player = _Player < _Players.Count ? _Players[_Player] : new SDBPlayerStatistics { PlayerName = string.Empty };
            var scores = CDataBase.LoadPlayerScores(player.PlayerName);

            _Texts[_TextTitle].Text = _Players.Count > 1 ? "<  " + player.PlayerName + "  >" : player.PlayerName;
            _Texts[_TextName].Text = player.PlayerName;
            _Statics[_StaticAvatar].Texture = CStatistics.GetAvatar(player.PlayerName);
            _Texts[_TextSongsValue].Text = player.NumSongs.ToString("N0");
            _Texts[_TextAverageValue].Text = Math.Round(player.AverageScore).ToString("N0");
            _Texts[_TextBestValue].Text = player.BestScore.ToString("N0");
            _Texts[_TextHighscoresValue].Text = player.NumHighscores.ToString("N0");
            _Texts[_TextDuetsValue].Text = player.NumDuets.ToString("N0");

            _UpdateFavorite(scores);
            _UpdateHistory(scores.Take(_NumHistory).Reverse().ToList(), (float)player.AverageScore);
            _UpdateBest(scores);
            _UpdateCovers();
        }

        private void _UpdateFavorite(IEnumerable<SDBStatisticsScore> scores)
        {
            var favorite = scores.GroupBy(score => new { score.Artist, score.Title }).OrderByDescending(song => song.Count()).FirstOrDefault();
            _Statics[_StaticFavoriteCover].Visible = favorite != null;
            _Texts[_TextFavoriteTitle].Text = favorite == null ? "TR_SCREENSTATISTICS_NODATA" : favorite.Key.Title;
            _Texts[_TextFavoriteArtist].Text = favorite == null ? string.Empty : favorite.Key.Artist;
            _Texts[_TextFavoriteCount].Text = favorite == null ? string.Empty : favorite.Count() + "×";
            if (favorite != null)
            {
                _Covers[_StaticFavoriteCover] = CStatistics.FindSong(favorite.Key.Artist, favorite.Key.Title);
            }
        }

        private void _UpdateHistory(List<SDBStatisticsScore> scores, float average)
        {
            var best = scores.Count == 0 ? -1 : scores.Max(score => score.Score);
            SColorF bestColor;
            if (!CBase.Themes.GetColor(_BestColor, PartyModeId, out bestColor))
            {
                bestColor = _HistoryColor;
            }

            for (var i = 0; i < _NumHistory; i++)
            {
                var bar = _Statics[_StaticHistory[i]];
                bar.Visible = i < scores.Count;
                if (!bar.Visible)
                {
                    continue;
                }

                bar.H = Math.Max(4f, _HistoryRect.H * scores[i].Score / CSettings.MaxScore);
                bar.Y = _HistoryRect.Y + _HistoryRect.H - bar.H;
                bar.Color = scores[i].Score == best ? bestColor : _HistoryColor;
            }

            var averageLine = _Statics[_StaticHistoryAverage];
            averageLine.Visible = scores.Count > 0;
            averageLine.Y = _HistoryRect.Y + _HistoryRect.H * (1f - average / CSettings.MaxScore) - averageLine.H / 2f;
            _Texts[_TextHistoryAverage].Text = string.Format(CLanguage.Translate("TR_SCREENSTATISTICS_AVERAGE"), Math.Round(average).ToString("N0"));
            _Texts[_TextHistoryFirst].Text = scores.Count == 0 ? string.Empty : CStatistics.FormatDate(scores[0].Date, true);
            _Texts[_TextHistoryLast].Text = scores.Count < 2 ? string.Empty : CStatistics.FormatDate(scores[scores.Count - 1].Date, true);
        }

        private void _UpdateBest(IEnumerable<SDBStatisticsScore> scores)
        {
            var best = scores.GroupBy(score => new { score.Artist, score.Title }).Select(song => song.OrderByDescending(score => score.Score).First())
                             .OrderByDescending(score => score.Score).Take(_NumBest).ToList();
            for (var i = 0; i < _NumBest; i++)
            {
                var isEntry = i < best.Count;
                _Statics[_StaticBestCover[i]].Visible = isEntry;
                _Texts[_TextBestTitle[i]].Visible = isEntry;
                _Texts[_TextBestInfo[i]].Visible = isEntry;
                _Texts[_TextBestScore[i]].Visible = isEntry;
                _ProgressBars[_ProgressBarBest[i]].Visible = isEntry;
                if (!isEntry)
                {
                    continue;
                }

                _Covers[_StaticBestCover[i]] = CStatistics.FindSong(best[i].Artist, best[i].Title);
                _Texts[_TextBestTitle[i]].Text = best[i].Title;
                _Texts[_TextBestInfo[i]].Text = best[i].Artist + " · " + CLanguage.Translate(Enum.GetName(typeof(EGameDifficulty), best[i].Difficulty)) + " · " +
                                                CStatistics.FormatDate(best[i].Date, true);
                _Texts[_TextBestScore[i]].Text = best[i].Score.ToString("N0");
                _ProgressBars[_ProgressBarBest[i]].Progress = best[i].Score / (float)CSettings.MaxScore;
            }
        }

        private void _UpdateCovers()
        {
            foreach (var cover in _Covers)
            {
                var texture = cover.Value == null ? null : cover.Value.CoverTextureSmallNoWait;
                _Statics[cover.Key].Texture = texture ?? CCover.NoCover;
            }
        }
    }
}
