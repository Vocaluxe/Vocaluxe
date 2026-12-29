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
using VocaluxeLib.Draw;
using VocaluxeLib.Menu;
using VocaluxeLib.Songs;

namespace Vocaluxe.Screens
{
    public class CScreenStatistics : CMenu
    {
        protected override int _ScreenVersion
        {
            get { return 3; }
        }

        private const int _NumTiles = 5;
        private const int _NumMostSung = 4;
        private const int _NumRecent = 5;
        private const int _NumDifficulties = 3;
        private const int _NumBest = 3;
        private const int _NumTopScores = 1000;
        private const int _NumPlayers = 4;
        private const int _RingTextureSize = 512;
        private const float _RingWidth = 0.1f;

        private const int _TileOverview = 0;
        private const int _TileMostSung = 1;
        private const int _TileBest = 2;
        private const int _TileRecent = 3;
        private const int _TilePlayers = 4;

        private const string _StaticTileSelection = "StaticTileSelection";
        private const string _StaticRing = "StaticRing";
        private const string _StaticRingBackground = "StaticRingBackground";
        private const string _TextRingValue = "TextRingValue";
        private const string _TextSongsValue = "TextSongsValue";
        private const string _TextSungValue = "TextSungValue";
        private const string _TextPlayersValue = "TextPlayersValue";
        private const string _TextMostSungNoData = "TextMostSungNoData";
        private const string _TextRecentNoData = "TextRecentNoData";
        private const string _TextBestNoData = "TextBestNoData";

        private string[] _StaticTile;
        private string[] _StaticMostSungCover;
        private string[] _StaticMostSungRank;
        private string[] _TextMostSungRank;
        private string[] _TextMostSungTitle;
        private string[] _TextMostSungArtist;
        private string[] _TextMostSungCount;
        private string[] _StaticRecentCover;
        private string[] _TextRecentTitle;
        private string[] _TextRecentInfo;
        private string[] _TextRecentScore;
        private string[] _ProgressBarRecent;
        private string[] _TextDifficulty;
        private string[] _TextBestName;
        private string[] _StaticBestAvatar;
        private string[] _TextBestInfo;
        private string[] _TextBestScore;
        private string[] _StaticAvatar;
        private string[] _TextPlayerName;
        private string[] _TextPlayerInfo;
        private string[] _TextPlayerAverage;
        private string[] _ProgressBarPlayer;

        private readonly Dictionary<string, CSong> _Covers = new Dictionary<string, CSong>();
        private int _BestDifficulty;
        private int _SelectedTile;
        private int _RingCoverage = -1;
        private CTextureRef _RingTexture;
        private CTextureRef _RingBackgroundTexture;

        public override EMusicType CurrentMusicType
        {
            get { return EMusicType.Background; }
        }

        public override void Init()
        {
            base.Init();

            _StaticTile = _GetNames("StaticTile", _NumTiles);
            _StaticMostSungCover = _GetNames("StaticMostSungCover", _NumMostSung);
            _StaticMostSungRank = _GetNames("StaticMostSungRank", _NumMostSung);
            _TextMostSungRank = _GetNames("TextMostSungRank", _NumMostSung);
            _TextMostSungTitle = _GetNames("TextMostSungTitle", _NumMostSung);
            _TextMostSungArtist = _GetNames("TextMostSungArtist", _NumMostSung);
            _TextMostSungCount = _GetNames("TextMostSungCount", _NumMostSung);
            _StaticRecentCover = _GetNames("StaticRecentCover", _NumRecent);
            _TextRecentTitle = _GetNames("TextRecentTitle", _NumRecent);
            _TextRecentInfo = _GetNames("TextRecentInfo", _NumRecent);
            _TextRecentScore = _GetNames("TextRecentScore", _NumRecent);
            _ProgressBarRecent = _GetNames("ProgressBarRecent", _NumRecent);
            _TextDifficulty = _GetNames("TextDifficulty", _NumDifficulties);
            _TextBestName = _GetNames("TextBestName", _NumDifficulties);
            _StaticBestAvatar = _GetNames("StaticBestAvatar", _NumDifficulties);
            _TextBestInfo = _GetNames("TextBestInfo", _NumDifficulties);
            _TextBestScore = _GetNames("TextBestScore", _NumDifficulties);
            _StaticAvatar = _GetNames("StaticAvatar", _NumPlayers);
            _TextPlayerName = _GetNames("TextPlayerName", _NumPlayers);
            _TextPlayerInfo = _GetNames("TextPlayerInfo", _NumPlayers);
            _TextPlayerAverage = _GetNames("TextPlayerAverage", _NumPlayers);
            _ProgressBarPlayer = _GetNames("ProgressBarPlayer", _NumPlayers);

            _ThemeStatics = new[] { _StaticTileSelection, _StaticRing, _StaticRingBackground }
                            .Concat(_StaticTile).Concat(_StaticMostSungCover).Concat(_StaticMostSungRank).Concat(_StaticRecentCover)
                            .Concat(_StaticBestAvatar).Concat(_StaticAvatar).ToArray();
            _ThemeTexts = new[]
                {
                    _TextRingValue, _TextSongsValue, _TextSungValue, _TextPlayersValue, _TextMostSungNoData, _TextRecentNoData, _TextBestNoData
                }
                .Concat(_TextMostSungRank).Concat(_TextMostSungTitle).Concat(_TextMostSungArtist).Concat(_TextMostSungCount)
                .Concat(_TextRecentTitle).Concat(_TextRecentInfo).Concat(_TextRecentScore)
                .Concat(_TextDifficulty).Concat(_TextBestName).Concat(_TextBestInfo).Concat(_TextBestScore)
                .Concat(_TextPlayerName).Concat(_TextPlayerInfo).Concat(_TextPlayerAverage).ToArray();
            _ThemeProgressBars = _ProgressBarRecent.Concat(_ProgressBarPlayer).ToArray();
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            foreach (var name in _StaticAvatar.Concat(_StaticBestAvatar).Concat(_StaticMostSungCover).Concat(_StaticRecentCover))
            {
                _Statics[name].Aspect = EAspect.Crop;
            }

            _Statics[_StaticRing].Visible = false;
            _Statics[_StaticRingBackground].Visible = false;
        }

        public override void OnShow()
        {
            base.OnShow();

            _Covers.Clear();
            _UpdateOverview();
            _UpdateMostSung();
            _UpdateRecent();
            _UpdateBest();
            _UpdatePlayers();
            _UpdateCovers();
            _SelectTile(_SelectedTile);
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
                    _SelectTile((_SelectedTile + _NumTiles - 1) % _NumTiles);
                    break;

                case Keys.Right:
                    _SelectTile((_SelectedTile + 1) % _NumTiles);
                    break;

                case Keys.Up:
                case Keys.Down:
                    _SelectTile(_SelectedTile < _TileBest ? _SelectedTile + _TileBest : Math.Min(_SelectedTile - _TileBest, _TileMostSung));
                    break;

                case Keys.Enter:
                    _OpenDetail();
                    break;

                case Keys.Escape:
                case Keys.Back:
                    CGraphics.FadeTo(EScreen.Main);
                    break;
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            base.HandleMouse(mouseEvent);

            for (var i = 0; i < _NumTiles; i++)
            {
                if (CHelper.IsInBounds(_Statics[_StaticTile[i]].Rect, mouseEvent))
                {
                    _SelectTile(i);
                    if (mouseEvent.LB)
                    {
                        _OpenDetail();
                    }
                }
            }

            if (mouseEvent.RB)
            {
                CGraphics.FadeTo(EScreen.Main);
            }

            return true;
        }

        public override bool UpdateGame()
        {
            _UpdateCovers();
            return true;
        }

        public override void Draw()
        {
            base.Draw();

            _DrawRing(_Statics[_StaticRingBackground], _RingBackgroundTexture);
            _DrawRing(_Statics[_StaticRing], _RingTexture);
        }

        private static string[] _GetNames(string prefix, int count)
        {
            return Enumerable.Range(1, count).Select(i => prefix + i).ToArray();
        }

        private static void _DrawRing(CStatic ring, CTextureRef texture)
        {
            if (texture != null)
            {
                CBase.Drawing.DrawTexture(texture, ring.Rect, ring.Color);
            }
        }

        private void _UpdateRing()
        {
            if (_RingBackgroundTexture == null)
            {
                _RingBackgroundTexture = _CreateRingTexture(1f);
            }

            if (_RingCoverage == CStatistics.Coverage)
            {
                return;
            }

            _RingCoverage = CStatistics.Coverage;
            CDraw.RemoveTexture(ref _RingTexture);
            if (_RingCoverage > 0)
            {
                _RingTexture = _CreateRingTexture(_RingCoverage / 100f);
            }
        }

        private static CTextureRef _CreateRingTexture(float progress)
        {
            const float halfWidth = _RingTextureSize * _RingWidth / 2f;
            const float center = _RingTextureSize / 2f;
            const float radius = center - halfWidth - 1f;

            var endAngle = 2 * Math.PI * Math.Min(1f, progress);
            var endX = radius * Math.Sin(endAngle);
            var endY = -radius * Math.Cos(endAngle);
            var data = new byte[_RingTextureSize * _RingTextureSize * 4];

            for (var row = 0; row < _RingTextureSize; row++)
            {
                for (var column = 0; column < _RingTextureSize; column++)
                {
                    var x = column + 0.5 - center;
                    var y = row + 0.5 - center;
                    var angle = Math.Atan2(x, -y);
                    if (angle < 0)
                    {
                        angle += 2 * Math.PI;
                    }

                    var distance = angle <= endAngle
                                       ? Math.Abs(Math.Sqrt(x * x + y * y) - radius)
                                       : Math.Min(Math.Sqrt(x * x + (y + radius) * (y + radius)), Math.Sqrt((x - endX) * (x - endX) + (y - endY) * (y - endY)));
                    var index = (row * _RingTextureSize + column) * 4;
                    data[index] = 255;
                    data[index + 1] = 255;
                    data[index + 2] = 255;
                    data[index + 3] = (byte)Math.Round(255 * Math.Clamp(halfWidth + 0.5 - distance, 0, 1));
                }
            }

            return CDraw.AddTexture(_RingTextureSize, _RingTextureSize, data);
        }

        private void _SelectTile(int tile)
        {
            _SelectedTile = tile;
            foreach (var name in _TextDifficulty.Concat(_TextBestInfo))
            {
                _Texts[name].Selected = tile == _TileBest;
            }

            var selection = _Statics[_StaticTileSelection];
            var rect = _Statics[_StaticTile[tile]].Rect;
            selection.X = rect.X;
            selection.Y = rect.Y;
            selection.W = rect.W;
            selection.H = rect.H;

            for (var i = 0; i < _StaticTile.Length; i++)
            {
                _Statics[_StaticTile[i]].Visible = i != tile;
            }
        }

        private void _OpenDetail()
        {
            switch (_SelectedTile)
            {
                case _TileOverview:
                    CScreenStatisticsDetail.Open(EStatisticsPage.Overview, 1);
                    break;

                case _TileMostSung:
                    CScreenStatisticsDetail.Open(EStatisticsPage.Overview);
                    break;

                case _TileBest:
                    CScreenStatisticsDetail.Open(EStatisticsPage.Best, _BestDifficulty);
                    break;

                case _TileRecent:
                    CScreenStatisticsDetail.Open(EStatisticsPage.Recent);
                    break;

                case _TilePlayers:
                    CScreenStatisticsDetail.Open(EStatisticsPage.Players);
                    break;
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

        private void _UpdateOverview()
        {
            _UpdateRing();
            _Texts[_TextRingValue].Text = CStatistics.Coverage + " %";
            _Texts[_TextSongsValue].Text = CStatistics.NumSongs.ToString("N0");
            _Texts[_TextSungValue].Text = CStatistics.NumSungSongs.ToString("N0");
            _Texts[_TextPlayersValue].Text = CStatistics.NumPlayers.ToString("N0");
        }

        private void _UpdateMostSung()
        {
            var mostSung = CStatistics.GetMostSung(_NumMostSung);
            _Texts[_TextMostSungNoData].Visible = mostSung.Count == 0;
            for (var i = 0; i < _NumMostSung; i++)
            {
                var isEntry = i < mostSung.Count;
                _Statics[_StaticMostSungCover[i]].Visible = isEntry;
                _Statics[_StaticMostSungRank[i]].Visible = isEntry;
                _Texts[_TextMostSungRank[i]].Visible = isEntry;
                _Texts[_TextMostSungTitle[i]].Visible = isEntry;
                _Texts[_TextMostSungArtist[i]].Visible = isEntry;
                _Texts[_TextMostSungCount[i]].Visible = isEntry;
                if (!isEntry)
                {
                    continue;
                }

                _Covers[_StaticMostSungCover[i]] = mostSung[i];
                _Texts[_TextMostSungRank[i]].Text = (i + 1).ToString();
                _Texts[_TextMostSungTitle[i]].Text = mostSung[i].Title;
                _Texts[_TextMostSungArtist[i]].Text = mostSung[i].Artist;
                _Texts[_TextMostSungCount[i]].Text = mostSung[i].NumPlayed + "×";
            }
        }

        private void _UpdateRecent()
        {
            var scores = CDataBase.LoadRecentScores(_NumRecent);
            _Texts[_TextRecentNoData].Visible = scores.Count == 0;
            for (var i = 0; i < _NumRecent; i++)
            {
                var isEntry = i < scores.Count;
                _Statics[_StaticRecentCover[i]].Visible = isEntry;
                _Texts[_TextRecentTitle[i]].Visible = isEntry;
                _Texts[_TextRecentInfo[i]].Visible = isEntry;
                _Texts[_TextRecentScore[i]].Visible = isEntry;
                _ProgressBars[_ProgressBarRecent[i]].Visible = isEntry;
                if (!isEntry)
                {
                    continue;
                }

                _Covers[_StaticRecentCover[i]] = CStatistics.FindSong(scores[i].Artist, scores[i].Title);
                _Texts[_TextRecentTitle[i]].Text = scores[i].Title;
                _Texts[_TextRecentInfo[i]].Text = scores[i].PlayerName + " · " + CStatistics.FormatDate(scores[i].Date, false);
                _Texts[_TextRecentScore[i]].Text = scores[i].Score.ToString("N0");
                _ProgressBars[_ProgressBarRecent[i]].Progress = scores[i].Score / (float)CSettings.MaxScore;
            }
        }

        private void _UpdateBest()
        {
            var bestScores = Enumerable.Range(0, _NumDifficulties)
                                       .Select(difficulty => CDataBase.LoadTopScores((EGameDifficulty)difficulty, _NumTopScores)
                                                                      .DistinctBy(score => score.PlayerName).Take(_NumBest).ToList()).ToList();
            var hasScores = bestScores.Any(scores => scores.Count > 0);
            _BestDifficulty = Math.Max(0, bestScores.FindIndex(scores => scores.Count > 0));
            _Texts[_TextBestNoData].Visible = !hasScores;

            for (var d = 0; d < _NumDifficulties; d++)
            {
                var scores = bestScores[d];
                _Texts[_TextDifficulty[d]].Visible = hasScores;
                _Texts[_TextDifficulty[d]].Text = Enum.GetName(typeof(EGameDifficulty), (EGameDifficulty)d);
                _Texts[_TextBestName[d]].Visible = hasScores;
                _Texts[_TextBestName[d]].Text = scores.Count > 0 ? scores[0].PlayerName : "-";
                _Texts[_TextBestInfo[d]].Visible = scores.Count > 1;
                _Texts[_TextBestInfo[d]].Text = string.Join(" · ", scores.Skip(1).Select((score, i) => i + 2 + ". " + score.PlayerName));
                _Texts[_TextBestScore[d]].Visible = scores.Count > 0;
                _Statics[_StaticBestAvatar[d]].Visible = scores.Count > 0;
                if (scores.Count > 0)
                {
                    _Texts[_TextBestScore[d]].Text = scores[0].Score.ToString("N0");
                    _Statics[_StaticBestAvatar[d]].Texture = CStatistics.GetAvatar(scores[0].PlayerName);
                }
            }
        }

        private void _UpdatePlayers()
        {
            var players = CDataBase.LoadPlayerStatistics();
            for (var i = 0; i < _NumPlayers; i++)
            {
                var isEntry = i < players.Count;
                _Texts[_TextPlayerName[i]].Visible = isEntry;
                _Texts[_TextPlayerInfo[i]].Visible = isEntry;
                _Texts[_TextPlayerAverage[i]].Visible = isEntry;
                _Statics[_StaticAvatar[i]].Visible = isEntry;
                _ProgressBars[_ProgressBarPlayer[i]].Visible = isEntry;
                if (!isEntry)
                {
                    continue;
                }

                _Statics[_StaticAvatar[i]].Texture = CStatistics.GetAvatar(players[i].PlayerName);
                _Texts[_TextPlayerName[i]].Text = players[i].PlayerName;
                _Texts[_TextPlayerInfo[i]].Text = string.Format(CLanguage.Translate("TR_SCREENSTATISTICS_SONGCOUNT"), players[i].NumSongs.ToString("N0"));
                _Texts[_TextPlayerAverage[i]].Text = string.Format(CLanguage.Translate("TR_SCREENSTATISTICS_AVERAGE"), Math.Round(players[i].AverageScore).ToString("N0"));
                _ProgressBars[_ProgressBarPlayer[i]].Progress = (float)players[i].AverageScore / CSettings.MaxScore;
            }
        }
    }
}
