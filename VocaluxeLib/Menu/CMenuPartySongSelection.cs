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
using VocaluxeLib.Songs;

namespace VocaluxeLib.Menu
{
    public abstract class CMenuPartySongSelection : CMenuParty
    {
        private const string _ButtonNext = "ButtonNext";
        private const string _ButtonBack = "ButtonBack";

        private const string _SelectSlideSongMode = "SelectSlideSongMode";
        private const string _SelectSlideSource = "SelectSlideSource";
        private const string _SelectSlidePlaylist = "SelectSlidePlaylist";
        private const string _SelectSlideSorting = "SelectSlideSorting";
        private const string _SelectSlideCategory = "SelectSlideCategory";
        private const string _SelectSlideNumMedleySongs = "SelectSlideNumMedleySongs";

        private const float _NoSongsTextH = 40f;

        private CText _NoSongsText;
        private bool _SongsAvailable;

        protected int Playlist;
        protected EGameMode SongMode
        {
            get { return AllowedSongModes[_SongMode]; }
            set
            {
                _SongMode = 0;
                for (var i = 0; i < AllowedSongModes.Length; i++)
                {
                    if (AllowedSongModes[i] == value)
                    {
                        _SongMode = i;
                        break;
                    }
                }
            }
        }
        private int _SongMode;

        protected ESongSource Source
        {
            get { return AllowedSongSources[_Source]; }
            set
            {
                _Source = 0;
                for (var i = 0; i < AllowedSongSources.Length; i++)
                {
                    if (AllowedSongSources[i] == value)
                    {
                        _Source = i;
                        break;
                    }
                }
            }
        }
        private int _Source;

        protected ESongSorting Sorting
        {
            get { return AllowedSongSorting[_Sorting]; }
            set
            {
                _Sorting = 0;
                for (var i = 0; i < AllowedSongSorting.Length; i++)
                {
                    if (AllowedSongSorting[i] == value)
                    {
                        _Sorting = i;
                        break;
                    }
                }
            }
        }
        private int _Sorting;

        protected int Category;

        protected EGameMode[] AllowedSongModes;
        protected ESongSource[] AllowedSongSources;
        protected ESongSorting[] AllowedSongSorting;

        protected int NumMedleySongs = 5;
        protected int NumMinMedleySongs = 3;
        protected int NumMaxMedleySongs = 10;

        private List<int> _PlaylistIds;

        protected override bool _HasSettingsPanel
        {
            get { return true; }
        }

        protected override int _MaxSettingsRows
        {
            get { return 5; }
        }

        public override void Init()
        {
            base.Init();

            _ThemeButtons = new string[] { _ButtonNext, _ButtonBack };
            _ThemeSelectSlides = new string[]
                { _SelectSlideSongMode, _SelectSlideSource, _SelectSlidePlaylist, _SelectSlideSorting, _SelectSlideCategory, _SelectSlideNumMedleySongs };

            _SetAllowedOptions();
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            var button = _Buttons[_ButtonNext].Rect;
            _NoSongsText = new CText(CBase.Settings.GetRenderW() / 2f, button.Y + (button.H - _NoSongsTextH) / 2, button.Z, _NoSongsTextH, 0f, EAlignment.Center, EStyle.Bold, "Outline",
                new SColorF(1f, 1f, 1f, 1f), "TR_SCREENJUKEBOX_NOSONGS", PartyModeId) { Visible = false };
            _AddText(_NoSongsText);
        }

        public override bool HandleInput(SKeyEvent keyEvent)
        {
            base.HandleInput(keyEvent);

            switch (keyEvent.Key)
            {
                case Keys.Back:
                case Keys.Escape:
                    Back();
                    break;
                case Keys.Enter:
                    if (_Buttons[_ButtonNext].Selected && _SongsAvailable)
                    {
                        Next();
                    }
                    else if (_Buttons[_ButtonBack].Selected)
                    {
                        Back();
                    }

                    break;

                case Keys.Left:
                case Keys.Right:
                    _GetSelectedOptions();
                    _UpdateSelectSlideVisibility();
                    break;
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            base.HandleMouse(mouseEvent);

            if (mouseEvent.LB && _IsMouseOverCurSelection(mouseEvent))
            {
                if (_Buttons[_ButtonBack].Selected)
                {
                    Back();
                }
                else if (_Buttons[_ButtonNext].Selected && _SongsAvailable)
                {
                    Next();
                }
                else
                {
                    _GetSelectedOptions();
                    _UpdateSelectSlideVisibility();
                }
            }
            else if (mouseEvent.RB)
            {
                Back();
            }

            return true;
        }

        public abstract void Back();
        public abstract void Next();

        public override void OnShow()
        {
            base.OnShow();

            CBase.Songs.SortSongs(Sorting, EOffOn.TR_CONFIG_ON, CBase.Config.GetIgnoreArticles(), "", EDuetOptions.All, -1);

            _FillSlides();
            if (!_PlaylistIds.Contains(Playlist))
            {
                Playlist = _PlaylistIds.Count > 0 ? _PlaylistIds[0] : -1;
            }

            _SetSelectedOptions();
            _UpdateSelectSlideVisibility();
        }

        private void _FillSlides()
        {
            _SelectSlides[_SelectSlideSongMode].Clear();
            foreach (var gm in AllowedSongModes)
            {
                _SelectSlides[_SelectSlideSongMode].AddValue(gm.ToString());
            }

            _SelectSlides[_SelectSlideSource].Clear();
            foreach (var ss in AllowedSongSources)
            {
                _SelectSlides[_SelectSlideSource].AddValue(ss.ToString());
            }

            _SelectSlides[_SelectSlideSorting].Clear();
            foreach (var ss in AllowedSongSorting)
            {
                _SelectSlides[_SelectSlideSorting].AddValue(ss.ToString());
            }

            _SelectSlides[_SelectSlidePlaylist].Clear();
            _SelectSlides[_SelectSlidePlaylist].NumVisible = 1; // Make sure that only one playlist at a time will be displayed (or the names overlap)
            _PlaylistIds = CBase.Playlist.GetIds();
            var playlists = CBase.Playlist.GetNames();
            for (var i = 0; i < playlists.Count; i++)
            {
                var value = playlists[i] + " (" + CBase.Playlist.GetSongCount(_PlaylistIds[i]) + " " + CBase.Language.Translate("TR_SONGS", PartyModeId) + ")";
                _SelectSlides[_SelectSlidePlaylist].AddValue(value);
            }

            _SelectSlides[_SelectSlideNumMedleySongs].Clear();
            for (var num = NumMinMedleySongs; num <= NumMaxMedleySongs; num++)
            {
                _SelectSlides[_SelectSlideNumMedleySongs].AddValue(num + " " + CBase.Language.Translate("TR_SONGS", PartyModeId));
            }

            _FillCategorySlide();
        }

        private void _FillCategorySlide()
        {
            _SelectSlides[_SelectSlideCategory].Clear();
            for (var i = 0; i < CBase.Songs.GetNumCategories(); i++)
            {
                var cat = CBase.Songs.GetCategory(i);
                var value = cat.Name + " (" + cat.GetNumSongsNotSung() + " " + CBase.Language.Translate("TR_SONGS", PartyModeId) + ")";
                _SelectSlides[_SelectSlideCategory].AddValue(value);
            }
        }

        private void _GetSelectedOptions()
        {
            _SongMode = _SelectSlides[_SelectSlideSongMode].Selection;
            _Source = _SelectSlides[_SelectSlideSource].Selection;
            NumMedleySongs = NumMinMedleySongs + _SelectSlides[_SelectSlideNumMedleySongs].Selection;

            var playlistSelection = _SelectSlides[_SelectSlidePlaylist].Selection;
            if (playlistSelection >= 0 && playlistSelection < _PlaylistIds.Count)
            {
                Playlist = _PlaylistIds[playlistSelection];
            }
            else
            {
                Playlist = -1;
            }

            if (_SelectSlides[_SelectSlideSorting].Selection != _Sorting)
            {
                _Sorting = _SelectSlides[_SelectSlideSorting].Selection;
                CBase.Songs.SortSongs(Sorting, EOffOn.TR_CONFIG_ON, CBase.Config.GetIgnoreArticles(), "", EDuetOptions.All, -1);
                _FillCategorySlide();

                _SelectSlides[_SelectSlideCategory].Selection = 0;
            }

            Category = _SelectSlides[_SelectSlideCategory].Selection;
        }

        private void _SetSelectedOptions()
        {
            _SelectSlides[_SelectSlideSongMode].Selection = _SongMode;
            _SelectSlides[_SelectSlideSource].Selection = _Source;
            _SelectSlides[_SelectSlideNumMedleySongs].Selection = NumMedleySongs - NumMinMedleySongs;
            _SelectSlides[_SelectSlidePlaylist].Selection = Math.Max(0, _PlaylistIds.IndexOf(Playlist));
            _SelectSlides[_SelectSlideSorting].Selection = _Sorting;
            _SelectSlides[_SelectSlideCategory].Selection = Category;
        }

        private void _UpdateSelectSlideVisibility()
        {
            _SelectSlides[_SelectSlideNumMedleySongs].Visible = SongMode == EGameMode.TR_GAMEMODE_MEDLEY;
            _SelectSlides[_SelectSlidePlaylist].Visible = Source == ESongSource.TR_SONGSOURCE_PLAYLIST;
            _SelectSlides[_SelectSlideSorting].Visible = Source == ESongSource.TR_SONGSOURCE_CATEGORY;
            _SelectSlides[_SelectSlideCategory].Visible = Source == ESongSource.TR_SONGSOURCE_CATEGORY;

            _SongsAvailable = _GetSourceSongs().Any(song => song != null && _IsSongUsable(song));
            _Buttons[_ButtonNext].Visible = _SongsAvailable;
            _NoSongsText.Visible = !_SongsAvailable;
        }

        protected virtual bool _IsSongUsable(CSong song)
        {
            return song.IsGameModeAvailable(SongMode) && (SongMode == EGameMode.TR_GAMEMODE_MEDLEY || !song.IsDuet);
        }

        private IEnumerable<CSong> _GetSourceSongs()
        {
            switch (Source)
            {
                case ESongSource.TR_SONGSOURCE_PLAYLIST:
                    var playlist = Playlist;
                    return _PlaylistIds.Contains(playlist)
                        ? Enumerable.Range(0, CBase.Playlist.GetSongCount(playlist)).Select(i => CBase.Songs.GetSongById(CBase.Playlist.GetSong(playlist, i).SongId))
                        : Enumerable.Empty<CSong>();
                case ESongSource.TR_SONGSOURCE_CATEGORY:
                    var category = Category >= 0 && Category < CBase.Songs.GetNumCategories() ? CBase.Songs.GetCategory(Category) : null;
                    return category == null ? Enumerable.Empty<CSong>() : category.Songs.Select(pointer => CBase.Songs.GetSongById(pointer.SongId));
                default:
                    return CBase.Songs.GetSongs();
            }
        }

        protected virtual void _SetAllowedOptions()
        {
            AllowedSongModes = (EGameMode[])Enum.GetValues(typeof(EGameMode));
            AllowedSongSources = (ESongSource[])Enum.GetValues(typeof(ESongSource));
            AllowedSongSorting = (ESongSorting[])Enum.GetValues(typeof(ESongSorting));
        }
    }
}