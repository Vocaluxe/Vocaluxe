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
using System.Timers;
using Vocaluxe.Base;
using Vocaluxe.Base.Web;
using VocaluxeLib;
using VocaluxeLib.Menu;
using VocaluxeLib.Menu.SongMenu;
using VocaluxeLib.PartyModes;
using VocaluxeLib.Songs;

namespace Vocaluxe.Screens
{
    public class CScreenSong : CMenu
    {
        private enum ESongOptionsView
        {
            None,
            Song,
            General,
            Medley
        }

        // Version number for theme files. Increment it, if you've changed something on the theme files!
        protected override int _ScreenVersion
        {
            get { return 17; }
        }

        private const string _TextCategory = "TextCategory";
        private const string _TextSelection = "TextSelection";
        private const string _TextSearchBarTitle = "TextSearchBarTitle";
        private const string _TextSearchBar = "TextSearchBar";
        private const string _TextHelpBar = "TextHelpBar";
        private const string _TextHelpBarSearch = "TextHelpBarSearch";
        private const string _TextHelpBarParty = "TextHelpBarParty";
        private const string _TextOptionsTitle = "TextOptionsTitle";
        private const string _TextOptionsLength = "TextOptionsLength";
        private const string _TextOptionsAudioMode = "TextOptionsAudioMode";
        private const string _TextOptionsPlayerSelect = "TextOptionsPlayerSelect";
        private const string _TextOptionsPlaylist = "TextOptionsPlaylist";
        private const string _TextShortInfoTop = "TextShortInfoTop";
        private const string _TextOptionsSongTitle = "TextOptionsSongTitle";
        private const string _TextOptionsSongArtist = "TextOptionsSongArtist";
        private const string _TextOptionsGeneralSelection = "TextOptionsGeneralSelection";
        private const string _TextOptionsGeneralPlaylist = "TextOptionsGeneralPlaylist";
        private const string _TextOptionsGeneralSingAll = "TextOptionsGeneralSingAll";
        private const string _TextOptionsGeneralMedley = "TextOptionsGeneralMedley";

        private static readonly string[] _TextsOptionsGeneral =
        {
            _TextOptionsGeneralSelection, _TextOptionsGeneralPlaylist, _TextOptionsGeneralSingAll, _TextOptionsGeneralMedley
        };
        private const string _TextInfoYear = "TextInfoYear";
        private const string _TextInfoLength = "TextInfoLength";
        private const string _TextInfoHighscore = "TextInfoHighscore";
        private const string _TextInfoPlayed = "TextInfoPlayed";
        private const string _TextInfoHighscoreValue = "TextInfoHighscoreValue";
        private const string _TextInfoPlayedValue = "TextInfoPlayedValue";

        private const string _ButtonOpenOptions = "ButtonOpenOptions";
        private const string _ButtonOptionsSing = "ButtonOptionsSing";
        private const string _ButtonOptionsPlaylist = "ButtonOptionsPlaylist";
        private const string _ButtonOptionsClose = "ButtonOptionsClose";
        private const string _ButtonOptionsRandom = "ButtonOptionsRandom";
        private const string _ButtonOptionsRandomCategory = "ButtonOptionsRandomCategory";
        private const string _ButtonOptionsSingAll = "ButtonOptionsSingAll";
        private const string _ButtonOptionsSingAllVisible = "ButtonOptionsSingAllVisible";
        private const string _ButtonOptionsOpenSelectedItem = "ButtonOptionsOpenSelectedItem";
        private const string _ButtonOptionsRandomMedley = "ButtonOptionsRandomMedley";
        private const string _ButtonOptionsWebQueue = "ButtonOptionsWebQueue";
        private const string _ButtonOptionsStartMedley = "ButtonOptionsStartMedley";
        private const string _ButtonStart = "ButtonStart";
        private const string _ButtonOptionsHighscore = "ButtonOptionsHighscore";

        private const string _SelectSlideOptionsMode = "SelectSlideOptionsMode";
        private const string _SelectSlideOptionsPlayerSelect = "SelectSlideOptionsPlayerSelect";
        private const string _SelectSlideOptionsAudioMode = "SelectSlideOptionsAudioMode";
        private const string _SelectSlideOptionsPlaylistAdd = "SelectSlideOptionsPlaylistAdd";
        private const string _SelectSlideOptionsPlaylistOpen = "SelectSlideOptionsPlaylistOpen";
        private const string _SelectSlideOptionsNumMedleySongs = "SelectSlideOptionsNumMedleySongs";

        private const string _StaticSearchBar = "StaticSearchBar";
        private const string _StaticOptionsBG = "StaticOptionsBG";
        private const string _StaticShortInfoTop = "StaticShortInfoTop";
        private const string _StaticOptionsCover = "StaticOptionsCover";
        private const string _StaticInfoYear = "StaticInfoYear";
        private const string _StaticInfoLength = "StaticInfoLength";
        private const string _StaticInfoHighscore = "StaticInfoHighscore";
        private const string _StaticInfoPlayed = "StaticInfoPlayed";
        private const string _StaticInfoIcons = "StaticInfoIcons";
        private const string _StaticOptionsGroupGame = "StaticOptionsGroupGame";
        private const string _StaticOptionsGroupAudio = "StaticOptionsGroupAudio";
        private const string _StaticOptionsGroupPlayer = "StaticOptionsGroupPlayer";
        private const string _StaticOptionsGroupPlaylist = "StaticOptionsGroupPlaylist";
        private const string _StaticOptionsIconSing = "StaticOptionsIconSing";
        private const string _StaticOptionsIconGame = "StaticOptionsIconGame";
        private const string _StaticOptionsIconAudio = "StaticOptionsIconAudio";
        private const string _StaticOptionsIconPlayer = "StaticOptionsIconPlayer";
        private const string _StaticOptionsIconPlaylist = "StaticOptionsIconPlaylist";
        private const string _StaticOptionsIconAdd = "StaticOptionsIconAdd";
        private const string _StaticOptionsIconHighscore = "StaticOptionsIconHighscore";
        private const string _StaticOptionsIconClose = "StaticOptionsIconClose";
        private const string _StaticOptionsGroupRandom = "StaticOptionsGroupRandom";
        private const string _StaticOptionsGroupPlaylistOpen = "StaticOptionsGroupPlaylistOpen";
        private const string _StaticOptionsGroupSingAll = "StaticOptionsGroupSingAll";
        private const string _StaticOptionsGroupSingAllSingle = "StaticOptionsGroupSingAllSingle";
        private const string _StaticOptionsGroupRandomMedley = "StaticOptionsGroupRandomMedley";
        private const string _StaticOptionsGroupMedley = "StaticOptionsGroupMedley";

        private static readonly string[] _StaticsOptionsGeneral =
        {
            _StaticOptionsGroupRandom, _StaticOptionsGroupPlaylistOpen, _StaticOptionsGroupSingAll, _StaticOptionsGroupSingAllSingle, _StaticOptionsGroupRandomMedley,
            _StaticOptionsGroupMedley
        };

        private static readonly string[] _StaticsOptionsSong =
        {
            _StaticOptionsGroupGame, _StaticOptionsGroupPlayer, _StaticOptionsGroupPlaylist, _StaticOptionsIconSing, _StaticOptionsIconGame, _StaticOptionsIconPlayer,
            _StaticOptionsIconPlaylist, _StaticOptionsIconAdd, _StaticOptionsIconHighscore
        };
        private const string _SongMenuName = "SongMenu";
        private const string _PlaylistName = "Playlist";

        private string _SearchText = string.Empty;
        private bool _SearchActive;

        private int _JumpTo_lastCharTime = 0;
        private String _JumpTo_lastSearchString = "";

        private readonly List<string> _ButtonsJoker = new List<string>();
        private readonly List<string> _TextsPlayer = new List<string>();
        private ESongOptionsView _CurSongOptionsView;
        private readonly List<EGameMode> _AvailableGameModes;
        private SScreenSongOptions _Sso;

        private CStatic _DragAndDropCover;
        private int _OldMousePosX;
        private int _OldMousePosY;

        private int _SelectedSongId;
        private int _SelectedCategoryIndex;
        private int _InfoSongId = -1;

        private ISongMenu _SongMenu;
        private CPlaylist _Playlist;
        private int _PlaylistVersion;

        private System.Timers.Timer _TimerShortInfoText;

        private static EAudioMode _AudioMode = EAudioMode.TR_AUDIOMODE_NORMAL;

        public static EAudioMode GetAudioMode()
        {
            return _AudioMode;
        }

        private static EPlayerSelect _PlayerSelect = EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_ON;

        public static EPlayerSelect GetPlayerSelect()
        {
            return _PlayerSelect;
        }

        private static int _StaticSelectedCategoryIndex = -1;

        private static void SetStaticSelectedCategoryIndex(int categoryIndex)
        {
            _StaticSelectedCategoryIndex = categoryIndex;
        }

        private static int GetStaticSelectedCategoryIndex()
        {
            return _StaticSelectedCategoryIndex;
        }

        private static int _StaticSelectedSongId;

        private static void setStaticSelectedSongId(int songId)
        {
            _StaticSelectedSongId = songId;
        }

        public static int getSelectedSongId()
        {
            return _StaticSelectedSongId;
        }

        public override EMusicType CurrentMusicType
        {
            get { return CSongs.IsInCategory ? EMusicType.Preview : EMusicType.Background; }
        }

        public CScreenSong()
        {
            _AvailableGameModes = new List<EGameMode>();
        }

        public override void Init()
        {
            base.Init();

            _ButtonsJoker.Clear();
            for (var i = 0; i < CSettings.MaxNumPlayer; i++)
            {
                _ButtonsJoker.Add("ButtonJoker" + (i + 1));
            }

            var blist = new List<string>();
            blist.AddRange(_ButtonsJoker);
            blist.Add(_ButtonOptionsClose);
            blist.Add(_ButtonOptionsPlaylist);
            blist.Add(_ButtonOptionsSing);
            blist.Add(_ButtonOptionsRandom);
            blist.Add(_ButtonOptionsRandomCategory);
            blist.Add(_ButtonOptionsSingAll);
            blist.Add(_ButtonOptionsSingAllVisible);
            blist.Add(_ButtonOptionsOpenSelectedItem);
            blist.Add(_ButtonOpenOptions);
            blist.Add(_ButtonStart);
            blist.Add(_ButtonOptionsRandomMedley);
            blist.Add(_ButtonOptionsWebQueue);
            blist.Add(_ButtonOptionsStartMedley);
            blist.Add(_ButtonOptionsHighscore);

            _TextsPlayer.Clear();
            for (var i = 0; i < CSettings.MaxNumPlayer; i++)
            {
                _TextsPlayer.Add("TextPlayer" + (i + 1));
            }

            var tlist = new List<string>();
            tlist.AddRange(_TextsPlayer);
            tlist.Add(_TextCategory);
            tlist.Add(_TextSelection);
            tlist.Add(_TextSearchBarTitle);
            tlist.Add(_TextSearchBar);
            tlist.Add(_TextHelpBar);
            tlist.Add(_TextHelpBarSearch);
            tlist.Add(_TextHelpBarParty);
            tlist.Add(_TextOptionsTitle);
            tlist.Add(_TextOptionsLength);
            tlist.Add(_TextOptionsAudioMode);
            tlist.Add(_TextOptionsPlayerSelect);
            tlist.Add(_TextOptionsPlaylist);

            tlist.Add(_TextShortInfoTop);
            tlist.Add(_TextOptionsSongTitle);
            tlist.Add(_TextOptionsSongArtist);
            tlist.AddRange(_TextsOptionsGeneral);
            tlist.Add(_TextInfoYear);
            tlist.Add(_TextInfoLength);
            tlist.Add(_TextInfoHighscore);
            tlist.Add(_TextInfoPlayed);
            tlist.Add(_TextInfoHighscoreValue);
            tlist.Add(_TextInfoPlayedValue);

            _ThemeStatics = new string[]
            {
                _StaticSearchBar, _StaticOptionsBG, _StaticShortInfoTop, _StaticOptionsCover, _StaticInfoYear, _StaticInfoLength, _StaticInfoHighscore, _StaticInfoPlayed,
                _StaticInfoIcons, _StaticOptionsGroupGame, _StaticOptionsGroupAudio, _StaticOptionsGroupPlayer, _StaticOptionsGroupPlaylist, _StaticOptionsIconSing,
                _StaticOptionsIconGame, _StaticOptionsIconAudio, _StaticOptionsIconPlayer, _StaticOptionsIconPlaylist, _StaticOptionsIconAdd, _StaticOptionsIconHighscore,
                _StaticOptionsIconClose, _StaticOptionsGroupRandom, _StaticOptionsGroupPlaylistOpen, _StaticOptionsGroupSingAll, _StaticOptionsGroupSingAllSingle,
                _StaticOptionsGroupRandomMedley, _StaticOptionsGroupMedley
            };
            _ThemeTexts = tlist.ToArray();
            _ThemeButtons = blist.ToArray();
            _ThemeSelectSlides = new string[]
            {
                _SelectSlideOptionsMode, _SelectSlideOptionsPlayerSelect, _SelectSlideOptionsAudioMode, _SelectSlideOptionsPlaylistAdd, _SelectSlideOptionsPlaylistOpen,
                _SelectSlideOptionsNumMedleySongs
            };
            _ThemeSongMenus = new string[] { _SongMenuName };
            _ThemePlaylists = new string[] { _PlaylistName };

            _DragAndDropCover = GetNewStatic();

            _TimerShortInfoText = new System.Timers.Timer(5000);
            _TimerShortInfoText.AutoReset = false;
            _TimerShortInfoText.Elapsed += OnTimedEventShortInfoText;
        }

        protected override void _OnSongMenuChanged()
        {
            base._OnSongMenuChanged();
            _SongMenu = _SongMenus[_SongMenuName];
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);
            _SongMenu = _SongMenus[_SongMenuName];
            _Playlist = _Playlists[_PlaylistName];
            _ToggleSongOptions(ESongOptionsView.None);

            _Playlist.Init();
            _Playlist.Visible = false;

            _AvailableGameModes.Clear();
            _AddStatic(_DragAndDropCover);
        }

        public override bool HandleInput(SKeyEvent keyEvent)
        {
            if (_Playlist.Visible)
            {
                keyEvent.Handled = _Playlist.HandleInput(keyEvent);
                if (keyEvent.Handled)
                {
                    //Check if playlist was closed and song menu needed to be resized
                    if (!_Playlist.Visible)
                    {
                        _SongMenu.SmallView = false;
                    }

                    return true;
                }

                if (!keyEvent.KeyPressed && keyEvent.Key == Keys.Escape)
                {
                    _ClosePlaylist();
                    keyEvent.Handled = true;
                    return true;
                }

                if (keyEvent.Key == Keys.Enter && _Playlist.isButtonPlaylistListSelected())
                {
                    _TogglePlaylistFilter();
                    return true;
                }
            }

            var jokerSelection = (keyEvent.Key == Keys.Left || keyEvent.Key == Keys.Right) && _Sso.Selection.RandomOnly && _Sso.Selection.NumJokers != null &&
                                 (_Buttons[_ButtonStart].Selected || _ButtonsJoker.Any(button => _Buttons[button].Selected));

            // Playlist selection is handled below not in base!
            _Playlist.Selectable = false;
            if (!jokerSelection)
            {
                base.HandleInput(keyEvent);
            }

            _Playlist.Selectable = true;
            if (keyEvent.Handled)
            {
                return true;
            }

            if (_CurSongOptionsView == ESongOptionsView.None)
            {
                if (keyEvent.KeyPressed && !Char.IsControl(keyEvent.Unicode) && keyEvent.Mod != EModifier.Ctrl)
                {
                    if (_SearchActive)
                    {
                        _ApplyNewSearchFilter(_SearchText + keyEvent.Unicode);
                    }
                    else if (!_Sso.Selection.PartyMode)
                    {
                        _JumpTo(keyEvent.Unicode);
                        return true;
                    }
                }
                else
                {
                    if (_SongMenu.HandleInput(ref keyEvent, _Sso))
                    {
                        keyEvent.Handled = true;
                    }

                    if (keyEvent.Handled)
                    {
                        return true;
                    }

                    switch (keyEvent.Key)
                    {
                        case Keys.Escape:
                            if ((CSongs.Category < 0 || _Sso.Sorting.Tabs == EOffOn.TR_CONFIG_OFF) && !_Sso.Selection.PartyMode && !_SearchActive)
                            {
                                CGraphics.FadeTo(EScreen.Main);
                            }

                            if (_SearchActive)
                            {
                                _SearchActive = false;
                                _SearchText = string.Empty;
                                _ApplyNewSearchFilter(_SearchText);
                            }

                            break;

                        case Keys.Enter:
                            if (_Sso.Selection.RandomOnly && _Sso.Selection.NumJokers != null)
                            {
                                for (var i = 0; i < _ButtonsJoker.Count; i++)
                                {
                                    if (i < _Sso.Selection.NumJokers.Length)
                                    {
                                        if (_Buttons[_ButtonsJoker[i]].Selected)
                                        {
                                            _SelectNextRandom(i);
                                            return true;
                                        }
                                    }
                                }

                                if (_Buttons[_ButtonStart].Selected)
                                {
                                    _HandlePartySongSelection(_SongMenu.GetPreviewSongNr());
                                }
                            }
                            else if (_Sso.Selection.PartyMode && !_Sso.Selection.RandomOnly)
                            {
                                _HandlePartySongSelection(_SongMenu.GetPreviewSongNr());
                            }

                            if (CSongs.NumSongsVisible > 0 && !_Sso.Selection.PartyMode)
                            {
                                if (_SongMenu.GetPreviewSongNr() != -1)
                                {
                                    _ToggleSongOptions(ESongOptionsView.Song);
                                }
                            }

                            break;

                        case Keys.Tab:
                            if (_Playlist.Visible)
                            {
                                _Playlist.Selected = !_Playlist.Selected;
                                _SongMenu.Selected = !_Playlist.Selected;
                            }

                            break;

                        case Keys.Back:
                            if (_SearchActive)
                            {
                                if (_SearchText != "")
                                {
                                    _ApplyNewSearchFilter(_SearchText.Remove(_SearchText.Length - 1));
                                }
                            }
                            else if ((!CSongs.IsInCategory || _Sso.Sorting.Tabs == EOffOn.TR_CONFIG_OFF) && !_Sso.Selection.PartyMode)
                            {
                                CGraphics.FadeTo(EScreen.Main);
                            }

                            break;

                        case Keys.F3:
                            if (_SearchActive)
                            {
                                _SearchActive = false;
                                _SearchText = string.Empty;
                                _ApplyNewSearchFilter(_SearchText);
                            }
                            else if (!_Sso.Selection.PartyMode)
                            {
                                _SearchActive = true;
                            }

                            break;

                        case Keys.V:
                            if (keyEvent.Mod == EModifier.Ctrl && !_Sso.Selection.PartyMode)
                            {
                                _StartRandomVisibleSongs();
                            }

                            break;

                        case Keys.R:
                            if (keyEvent.Mod == EModifier.Ctrl && !_Sso.Selection.RandomOnly)
                            {
                                _SelectNextRandom(-1);
                            }

                            break;

                        case Keys.S:
                            if (keyEvent.Mod == EModifier.Ctrl && CSongs.NumSongsVisible > 0 && !_Sso.Selection.PartyMode)
                            {
                                _StartMedleySong(_SongMenu.GetPreviewSongNr());
                            }

                            break;

                        case Keys.T:
                            if (keyEvent.Mod == EModifier.Ctrl && !_Sso.Selection.PartyMode)
                            {
                                _ToggleTabs();
                            }

                            break;

                        case Keys.D0:
                        case Keys.D1:
                        case Keys.D2:
                        case Keys.D3:
                        case Keys.D4:
                        case Keys.D5:
                        case Keys.D6:
                        case Keys.D7:
                        case Keys.D8:
                        case Keys.D9:
                            if (keyEvent.Mod == EModifier.Ctrl && !_Sso.Selection.PartyMode)
                            {
                                var tempSortNr = -1;
                                int.TryParse(keyEvent.Key.ToString().Substring(1), out tempSortNr);

                                if (tempSortNr == 0)
                                {
                                    tempSortNr = 10;
                                }

                                _ToggleSort(tempSortNr);
                            }

                            break;

                        case Keys.H:
                            if (keyEvent.Mod == EModifier.Ctrl && CSongs.NumSongsVisible > 0 && !_Sso.Selection.PartyMode)
                            {
                                _ShowHighscore();
                            }

                            break;

                        case Keys.L:
                            if (keyEvent.Mod == EModifier.Ctrl)
                            {
                                _TogglePlaylistFilter();
                            }

                            break;
                    }

                    if (!_SearchActive)
                    {
                        switch (keyEvent.Key)
                        {
                            case Keys.Space:
                                if (!_Sso.Selection.PartyMode && !_Playlist.isPlaylistNameEditMode())
                                {
                                    _ToggleSongOptions(ESongOptionsView.General);
                                }

                                break;

                            case Keys.A:
                                if (keyEvent.Mod == EModifier.Ctrl && !_Sso.Selection.PartyMode)
                                {
                                    _StartRandomAllSongs();
                                }

                                break;

                            case Keys.F:
                                if (keyEvent.Mod == EModifier.Ctrl && !_Sso.Selection.PartyMode)
                                {
                                    _SearchActive = true;
                                }

                                break;

                            case Keys.D1:
                            case Keys.NumPad1:
                                _SelectNextRandom(0);
                                break;

                            case Keys.D2:
                            case Keys.NumPad2:
                                _SelectNextRandom(1);
                                break;

                            case Keys.D3:
                            case Keys.NumPad3:
                                _SelectNextRandom(2);
                                break;

                            case Keys.D4:
                            case Keys.NumPad4:
                                _SelectNextRandom(3);
                                break;

                            case Keys.D5:
                            case Keys.NumPad5:
                                _SelectNextRandom(4);
                                break;

                            case Keys.D6:
                            case Keys.NumPad6:
                                _SelectNextRandom(5);
                                break;
                        }
                    }
                }
            }
            else
            {
                switch (keyEvent.Key)
                {
                    case Keys.Enter:
                        if (_Buttons[_ButtonOptionsClose].Selected)
                        {
                            _ToggleSongOptions(ESongOptionsView.None);
                        }
                        else if (_Buttons[_ButtonOptionsSing].Selected)
                        {
                            _ToggleSongOptions(ESongOptionsView.None);
                            _StartSong(_SongMenu.GetPreviewSongNr());
                        }
                        else if (_Buttons[_ButtonOptionsPlaylist].Selected)
                        {
                            _ToggleSongOptions(ESongOptionsView.None);
                            _OpenAndAddPlaylistAction();
                        }
                        else if (_Buttons[_ButtonOptionsRandom].Selected)
                        {
                            if (CSongs.IsInCategory)
                            {
                                _SongMenu.SetSelectedSong(CSongs.GetRandomSong());
                            }
                        }
                        else if (_Buttons[_ButtonOptionsRandomCategory].Selected)
                        {
                            if (!CSongs.IsInCategory)
                            {
                                _SongMenu.SetSelectedCategory(CSongs.GetRandomCategory());
                            }
                        }
                        else if (_Buttons[_ButtonOptionsSingAll].Selected)
                        {
                            _StartRandomAllSongs();
                        }
                        else if (_Buttons[_ButtonOptionsSingAllVisible].Selected)
                        {
                            _StartRandomVisibleSongs();
                        }
                        else if (_Buttons[_ButtonOptionsOpenSelectedItem].Selected)
                        {
                            _HandleSelectButton();
                        }
                        else if (_SelectSlides[_SelectSlideOptionsPlaylistOpen].Selected)
                        {
                            _OpenPlaylist(_SelectSlides[_SelectSlideOptionsPlaylistOpen].SelectedTag);
                        }
                        else if (_SelectSlides[_SelectSlideOptionsPlaylistAdd].Selected)
                        {
                            _OpenPlaylist(_SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag);
                        }
                        else if (_Buttons[_ButtonOptionsRandomMedley].Selected)
                        {
                            _ToggleSongOptions(ESongOptionsView.Medley);
                        }
                        else if (_Buttons[_ButtonOptionsWebQueue].Selected)
                        {
                            _ToggleSongOptions(ESongOptionsView.None);
                            CWebQueue.Open(EScreen.Song);
                        }
                        else if (_Buttons[_ButtonOptionsStartMedley].Selected)
                        {
                            _ToggleSongOptions(ESongOptionsView.None);
                            _StartRandomMedley(_SelectSlides[_SelectSlideOptionsNumMedleySongs].Selection + 1, !CSongs.IsInCategory);
                        }
                        else if (_Buttons[_ButtonOptionsHighscore].Selected)
                        {
                            _ShowHighscore();
                        }

                        break;

                    case Keys.Escape:
                    case Keys.Back:
                    case Keys.Space:
                        _ToggleSongOptions(ESongOptionsView.None);
                        break;
                }
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            base.HandleMouse(mouseEvent);

            var overSearchBar = _Statics[_StaticSearchBar].Visible && CHelper.IsInBounds(_Statics[_StaticSearchBar].Rect, mouseEvent) && !_Sso.Selection.PartyMode;
            _Texts[_TextSearchBarTitle].Selected = overSearchBar;

            if (mouseEvent.LB && overSearchBar)
            {
                if (_SearchActive)
                {
                    _SearchActive = false;
                    _SearchText = string.Empty;
                    _ApplyNewSearchFilter(_SearchText);
                }
                else if (!_Sso.Selection.PartyMode)
                {
                    _SearchActive = true;
                }

                return true;
            }

            if (_DragAndDropCover.Visible)
            {
                _DragAndDropCover.X += mouseEvent.X - _OldMousePosX;
                _DragAndDropCover.Y += mouseEvent.Y - _OldMousePosY;
            }

            _OldMousePosX = mouseEvent.X;
            _OldMousePosY = mouseEvent.Y;

            if (_Playlist.Visible && _Playlist.Selected)
            {
                _SongMenu.Selected = false;
                _ToggleSongOptions(ESongOptionsView.None);
                if (_Playlist.HandleMouse(mouseEvent))
                {
                    //Check if playlist was closed and song menu needed to be resized
                    if (!_Playlist.Visible)
                    {
                        _SongMenu.SmallView = false;
                    }

                    return true;
                }

                if (mouseEvent.LB && _Playlist.isButtonPlaylistListSelected())
                {
                    _TogglePlaylistFilter();
                    return true;
                }
            }
            else if (CHelper.IsInBounds(_SongMenu.Rect, mouseEvent))
            {
                _Playlist.Selected = false;
                _SongMenu.Selected = true;
                if (mouseEvent.LB)
                {
                    _ToggleSongOptions(ESongOptionsView.None);
                }
            }

            if (mouseEvent.RB)
            {
                if (_CurSongOptionsView != ESongOptionsView.None)
                {
                    _ToggleSongOptions(ESongOptionsView.None);
                    return true;
                }

                if (_SearchActive)
                {
                    _SearchActive = false;
                    _SearchText = string.Empty;
                    _ApplyNewSearchFilter(_SearchText);
                    return true;
                }

                if (CSongs.Category < 0 && !_Sso.Selection.PartyMode && !_SearchActive)
                {
                    CGraphics.FadeTo(EScreen.Main);
                    return true;
                }
            }

            if (mouseEvent.MB && !_Sso.Selection.PartyMode)
            {
                return _SelectNextRandom(-1);
            }

            if (mouseEvent.LD && !_Sso.Selection.PartyMode)
            {
                if (CSongs.NumSongsVisible > 0 && _SongMenu.GetPreviewSongNr() != -1 && _SongMenu.IsMouseOverSelectedSong(mouseEvent))
                {
                    _ToggleSongOptions(ESongOptionsView.None);
                    _StartVisibleSong(_SongMenu.GetPreviewSongNr());
                    return true;
                }
            }

            if (_CurSongOptionsView == ESongOptionsView.None)
            {
                if (_SongMenu.HandleMouse(ref mouseEvent, _Sso))
                {
                    mouseEvent.Handled = true;
                }
            }

            if (mouseEvent.Handled)
            {
                if (_CurSongOptionsView != ESongOptionsView.None)
                {
                    _ToggleSongOptions(ESongOptionsView.None);
                }

                return true;
            }

            if (mouseEvent.LB)
            {
                if (_IsMouseOverCurSelection(mouseEvent))
                {
                    if (_Buttons[_ButtonOpenOptions].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.General);
                        return true;
                    }

                    if (_Buttons[_ButtonOptionsClose].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        return true;
                    }

                    if (_Buttons[_ButtonOptionsSing].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        _StartSong(_SongMenu.GetPreviewSongNr());
                        return true;
                    }

                    if (_Buttons[_ButtonOptionsPlaylist].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        _OpenAndAddPlaylistAction();
                        return true;
                    }

                    if (_Buttons[_ButtonOptionsRandom].Selected)
                    {
                        if (CSongs.IsInCategory)
                        {
                            _SongMenu.SetSelectedSong(CSongs.GetRandomSong());
                            return true;
                        }
                    }
                    else if (_Buttons[_ButtonOptionsRandomCategory].Selected)
                    {
                        if (!CSongs.IsInCategory)
                        {
                            _SongMenu.SetSelectedCategory(CSongs.GetRandomCategory());
                            return true;
                        }
                    }
                    else if (_Buttons[_ButtonOptionsSingAll].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        _StartRandomAllSongs();
                        return true;
                    }
                    else if (_Buttons[_ButtonOptionsSingAllVisible].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        _StartRandomVisibleSongs();
                        return true;
                    }
                    else if (_Buttons[_ButtonOptionsOpenSelectedItem].Selected)
                    {
                        _HandleSelectButton();
                        return true;
                    }
                    else if (_SelectSlides[_SelectSlideOptionsPlaylistOpen].IsValueSelected)
                    {
                        _OpenPlaylist(_SelectSlides[_SelectSlideOptionsPlaylistOpen].SelectedTag);
                        return true;
                    }
                    else if (_SelectSlides[_SelectSlideOptionsPlaylistAdd].IsValueSelected)
                    {
                        _OpenPlaylist(_SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag);
                        return true;
                    }
                    else if (_Buttons[_ButtonOptionsRandomMedley].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.Medley);
                        return true;
                    }
                    else if (_Buttons[_ButtonOptionsWebQueue].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        CWebQueue.Open(EScreen.Song);
                        return true;
                    }
                    else if (_Buttons[_ButtonOptionsStartMedley].Selected)
                    {
                        _ToggleSongOptions(ESongOptionsView.None);
                        _StartRandomMedley(_SelectSlides[_SelectSlideOptionsNumMedleySongs].Selection + 1, !CSongs.IsInCategory);
                        return true;
                    }
                    else if (_Buttons[_ButtonOptionsHighscore].Selected)
                    {
                        _ShowHighscore();
                    }
                    else if (_Sso.Selection.RandomOnly && _Sso.Selection.NumJokers != null)
                    {
                        if (_Buttons[_ButtonStart].Selected)
                        {
                            _HandlePartySongSelection(_SongMenu.GetPreviewSongNr());
                            return true;
                        }

                        for (var i = 0; i < _ButtonsJoker.Count; i++)
                        {
                            if (i < _Sso.Selection.NumJokers.Length)
                            {
                                if (_Buttons[_ButtonsJoker[i]].Selected)
                                {
                                    _SelectNextRandom(i);
                                    return true;
                                }
                            }
                        }
                    }
                }

                if (_SongMenu.GetPreviewSongNr() != -1 && _SongMenu.IsMouseOverSelectedSong(mouseEvent))
                {
                    if (!_Sso.Selection.PartyMode)
                    {
                        _ToggleSongOptions(ESongOptionsView.Song);
                        return true;
                    }

                    if (!_Sso.Selection.RandomOnly)
                    {
                        _HandlePartySongSelection(_SongMenu.GetPreviewSongNr());
                        return true;
                    }
                }
            }

            if (mouseEvent.LBH)
            {
                if (!_DragAndDropCover.Visible && _Playlist.Visible && CSongs.NumSongsVisible > 0 && _SongMenu.GetSelectedSongNr() != -1)
                {
                    var cover = _SongMenu.GetSelectedSongCover();
                    _DragAndDropCover.Texture = cover.Texture;
                    _DragAndDropCover.Aspect = cover.Aspect;
                    _DragAndDropCover.MaxRect = cover.Rect;
                    _DragAndDropCover.Color = cover.Color;
                    _DragAndDropCover.Z = CSettings.ZNear;
                    _Playlist.DragAndDropSongId = CSongs.VisibleSongs[_SongMenu.GetSelectedSongNr()].Id;
                    _DragAndDropCover.Visible = true;
                    return true;
                }
            }


            if (!mouseEvent.LBH && _DragAndDropCover.Visible)
            {
                _DragAndDropCover.Visible = false;
                _Playlist.DragAndDropSongId = -1;
                return true;
            }

            return true;
        }

        private void _HandleSelectButton()
        {
            if (CSongs.IsInCategory)
            {
                if (!_Sso.Selection.PartyMode && _SongMenu.GetPreviewSongNr() != -1)
                {
                    _ToggleSongOptions(ESongOptionsView.Song);
                }
            }
            else if (_Sso.Selection.CategoryChangeAllowed)
            {
                _ToggleSongOptions(ESongOptionsView.None);
                _SelectedCategoryIndex = _SongMenu.GetSelectedCategory();
                _SongMenu.EnterSelectedCategory();
            }
        }

        public override void OnShow()
        {
            base.OnShow();

            _SelectedSongId = -1;
            _SelectedCategoryIndex = -2;
            _InfoSongId = -1;

            _Sso = CParty.GetSongSelectionOptions();
            CSongs.Sort(_Sso.Sorting.SongSorting, _Sso.Sorting.Tabs, _Sso.Sorting.IgnoreArticles, _Sso.Sorting.SearchString, _Sso.Sorting.DuetOptions,
                _Sso.Sorting.FilterPlaylistId);
            if (_Sso.Selection.CategoryIndex != -1 && _Sso.Selection.CategoryIndex != CBase.Songs.GetCurrentCategoryIndex())
            {
                _SelectedCategoryIndex = _Sso.Selection.CategoryIndex;
                _SongMenu.SetSelectedCategory(_SelectedCategoryIndex);
                _SongMenu.EnterSelectedCategory();
            }

            _SearchActive = _Sso.Sorting.SearchActive;
            _SearchText = _Sso.Sorting.SearchString;

            CGame.Reset();
            _SongMenu.OnShow();

            if (_Sso.Sorting.Tabs == EOffOn.TR_CONFIG_ON && !CBase.Songs.IsInCategory())
            {
                var lastCategoryIndex = GetStaticSelectedCategoryIndex();
                if (lastCategoryIndex >= 0 && lastCategoryIndex < CSongs.Categories.Count)
                {
                    _SongMenu.SetSelectedCategory(lastCategoryIndex);
                }
            }

            var lastSongId = getSelectedSongId();
            if (CSongs.IsInCategory && lastSongId >= 0)
            {
                for (var i = 0; i < CSongs.VisibleSongs.Count; i++)
                {
                    if (CSongs.VisibleSongs[i].Id == lastSongId)
                    {
                        _SongMenu.SetSelectedSong(i);
                        break;
                    }
                }
            }

            if (_Sso.Selection.PartyMode)
            {
                _ClosePlaylist();
                _ToggleSongOptions(ESongOptionsView.None);
                _SelectElement(_Buttons[_ButtonStart]);
            }

            _SongMenu.Selected = !_Playlist.Visible;
            _SongMenu.SmallView = _Playlist.Visible;

            if (_Playlist.ActivePlaylistId != -1)
            {
                _Playlist.LoadPlaylist(_Playlist.ActivePlaylistId);
            }

            _DragAndDropCover.Visible = false;
            _Playlist.DragAndDropSongId = -1;

            _Statics[_StaticShortInfoTop].Visible = false;
            _Texts[_TextShortInfoTop].Visible = false;
            _PreloadVisibleCovers();

            UpdateGame();
        }

        public override void OnShowFinish()
        {
            base.OnShowFinish();
            CSongs.OnCategoryChanged += _OnCategoryChanged;
        }

        private void _UpdatePlaylistIfChanged()
        {
            if (_PlaylistVersion != CWebServer.PlaylistVersion)
            {
                _PlaylistVersion = CWebServer.PlaylistVersion;
                _Playlist.UpdatePlaylist();
            }
        }

        private static void _OnCategoryChanged()
        {
            CSound.SetGlobalVolume(CSongs.IsInCategory ? CConfig.PreviewMusicVolume : CConfig.BackgroundMusicVolume);
        }

        public override bool UpdateGame()
        {
            // This screen is still updated while fading to the next one, the songs that were started must stay the first ones then
            if (CLoudness.Enabled && CGraphics.NextScreen == null)
            {
                CLoudness.Prioritize(CSongs.GetVisibleSongByIndex(_SongMenu.GetSelectedSongNr()));
            }

            if (_Playlist.Visible)
            {
                if (_Playlist.ActivePlaylistId == -1)
                {
                    _ClosePlaylist();
                }
                else
                {
                    _UpdatePlaylistIfChanged();
                    _Playlist.UpdateGame();
                }
            }

            _Texts[_TextCategory].Text = CSongs.GetCurrentCategoryName();

            var selectionText = "";
            if (CSongs.IsInCategory)
            {
                var song = _SongMenu.GetSelectedSongNr();
                if (song >= 0 && song < CSongs.VisibleSongs.Count)
                {
                    selectionText = CSongs.VisibleSongs[song].Artist + " - " + CSongs.VisibleSongs[song].Title + "   ( " + (song + 1) + " / " + CSongs.NumSongsVisible + " )";
                }
            }
            else
            {
                var cat = _SongMenu.GetSelectedCategory();
                if (!CSongs.IsInCategory && cat >= 0 && cat < CSongs.Categories.Count)
                {
                    _Texts[_TextSelection].Text = CSongs.Categories[cat].Name;
                }
            }

            _Texts[_TextSelection].Text = selectionText;

            _Texts[_TextSearchBar].Text = _SearchText;
            if (_SearchActive)
            {
                _Texts[_TextSearchBar].Text += '|';

                _Texts[_TextSearchBar].Visible = true;
                _Texts[_TextSearchBarTitle].Visible = false;
                _Texts[_TextHelpBar].Visible = false;
                _Texts[_TextHelpBarSearch].Visible = true;
                _Texts[_TextHelpBarParty].Visible = false;
            }
            else
            {
                _Texts[_TextSearchBar].Visible = false;
                _Texts[_TextSearchBarTitle].Visible = !_Sso.Selection.PartyMode;
                _Texts[_TextHelpBar].Visible = !_Sso.Selection.PartyMode;
                _Texts[_TextHelpBarSearch].Visible = false;
                _Texts[_TextHelpBarParty].Visible = _Sso.Selection.PartyMode;
            }

            _UpdatePartyModeOptions();
            _UpdateSongInfo();

            return true;
        }

        private void _UpdateSongInfo()
        {
            CSong song = null;
            var songNr = _SongMenu.GetPreviewSongNr();
            if (CSongs.IsInCategory && songNr >= 0 && songNr < CSongs.VisibleSongs.Count)
            {
                song = CSongs.VisibleSongs[songNr];
            }

            var visible = song != null && _CurSongOptionsView == ESongOptionsView.None;
            foreach (var staticName in new[] { _StaticInfoYear, _StaticInfoLength, _StaticInfoHighscore, _StaticInfoPlayed, _StaticInfoIcons })
            {
                _Statics[staticName].Visible = visible;
            }

            foreach (var textName in new[] { _TextInfoYear, _TextInfoLength, _TextInfoHighscore, _TextInfoPlayed, _TextInfoHighscoreValue, _TextInfoPlayedValue })
            {
                _Texts[textName].Visible = visible;
            }

            if (song == null)
            {
                return;
            }

            _Texts[_TextInfoPlayedValue].Text = song.NumPlayed.ToString();
            if (song.Id == _InfoSongId)
            {
                return;
            }

            if (!CSongs.SongsLoaded)
            {
                _Texts[_TextInfoHighscoreValue].Text = "-";
                return;
            }

            _InfoSongId = song.Id;
            var gameMode = song.IsDuet ? EGameMode.TR_GAMEMODE_DUET : EGameMode.TR_GAMEMODE_NORMAL;
            var scores = CDataBase.LoadScore(song.Id, gameMode, EHighscoreStyle.TR_CONFIG_HIGHSCORE_LIST_BEST);
            if (scores == null || scores.Count == 0)
            {
                _Texts[_TextInfoHighscoreValue].Text = "-";
                return;
            }

            var best = scores.OrderByDescending(score => score.Score).First();
            _Texts[_TextInfoHighscoreValue].Text = best.Score + " (" + best.Name + ")";
        }
        private void _PreloadVisibleCovers()
        {
            if (CSongs.IsInCategory)
            {
                var coverType = CCover._SongSortingToType(_Sso.Sorting.SongSorting);
                foreach (var song in CSongs.VisibleSongs)
                {
                    if (song == null)
                        continue;

                    if (string.IsNullOrEmpty(song.Cover))
                    {
                        var text = _GetGeneratedCoverText(song, coverType);
                        if (!string.IsNullOrEmpty(text))
                            CCover.GenerateCover(text, coverType, song);
                    }
                }
            }
            else
            {
                foreach (var category in CSongs.Categories)
                {
                    if (category == null || string.IsNullOrEmpty(category.Name))
                        continue;

                    var coverType = CCover._SongSortingToType(_Sso.Sorting.SongSorting);
                    CCover.GenerateCover(category.Name, coverType, null);
                }
            }
        }
    
        private static string _GetGeneratedCoverText(CSong song, ECoverGeneratorType coverType)
        {
            switch (coverType)
            {
                case ECoverGeneratorType.Artist:
                    return song.Artist;
                case ECoverGeneratorType.Folder:
                    return song.FolderName;
                case ECoverGeneratorType.Edition:
                    return song.Editions.Count > 0 ? song.Editions[0] : "";
                case ECoverGeneratorType.Genre:
                    return song.Genres.Count > 0 ? song.Genres[0] : "";
                case ECoverGeneratorType.Language:
                    return song.Languages.Count > 0 ? song.Languages[0] : "";
                case ECoverGeneratorType.Year:
                    return song.Year;
                case ECoverGeneratorType.Decade:
                    return !string.IsNullOrEmpty(song.Year) && song.Year.Length >= 3
                        ? song.Year.Substring(0, 3) + "0s"
                        : "";
                case ECoverGeneratorType.Tags:
                    return song.Tags.Count > 0 ? song.Tags[0] : "";
                case ECoverGeneratorType.Date:
                    return song.DateAdded.ToString("yyyy-MM-dd");
                case ECoverGeneratorType.Letter:
                    return !string.IsNullOrEmpty(song.Artist) ? song.Artist.Substring(0, 1) : "";
                default:
                    return "";
            }
        }

        public override void OnClose()
        {
            base.OnClose();

            _SongMenu.OnHide();
            CSongs.OnCategoryChanged -= _OnCategoryChanged;
        }

        private void _HandlePartySongSelection(int songNr)
        {
            if (CSongs.IsInCategory && songNr >= 0)
            {
                var song = CSongs.VisibleSongs[songNr];
                if (song != null)
                {
                    CParty.SongSelected(song.Id);
                }
            }
        }

        private void _UpdatePartyModeOptions()
        {
            if (!CSongs.IsInCategory)
            {
                _SelectedSongId = -1;
            }

            if (_SelectedCategoryIndex != CSongs.Category)
            {
                _SelectedCategoryIndex = CSongs.Category;
                CParty.OnCategoryChange(_SelectedCategoryIndex, ref _Sso);

                if (_Sso.Selection.SelectNextRandomSong)
                {
                    _SelectNextRandomSong();
                }

                if (_Sso.Selection.SongIndex != -1)
                {
                    _SongMenu.SetSelectedSong(_Sso.Selection.SongIndex);
                }
            }

            if (_SelectedSongId != _SongMenu.GetPreviewSongNr() && CSongs.IsInCategory)
            {
                _SelectedSongId = _SongMenu.GetPreviewSongNr();
                CParty.OnSongChange(_SelectedSongId, ref _Sso);
            }

            if (_Sso.Selection.PartyMode)
            {
                CSongs.Sort(_Sso.Sorting.SongSorting, _Sso.Sorting.Tabs, _Sso.Sorting.IgnoreArticles, _Sso.Sorting.SearchString, _Sso.Sorting.DuetOptions,
                    _Sso.Sorting.FilterPlaylistId);
                _SearchActive = _Sso.Sorting.SearchActive;
                _SearchText = _Sso.Sorting.SearchString;

                _ClosePlaylist();
                _ToggleSongOptions(ESongOptionsView.None);
            }

            _SongMenu.Update(_Sso);

            if (_Sso.Selection.RandomOnly && _Sso.Selection.NumJokers != null)
            {
                //Show and select start button
                if (!_Buttons[_ButtonStart].Visible)
                {
                    _Buttons[_ButtonStart].Visible = true;
                    _SelectElement(_Buttons[_ButtonStart]);
                }

                _SongMenu.SmallView = true;

                for (var i = 0; i < CSettings.MaxNumPlayer; i++)
                {
                    if (i < _Sso.Selection.NumJokers.Length)
                    {
                        _Buttons[_ButtonsJoker[i]].Visible = true;
                        _Buttons[_ButtonsJoker[i]].Text.Text = _Sso.Selection.NumJokers[i].ToString();
                        _Texts[_TextsPlayer[i]].Visible = true;

                        var nameExists = false;
                        if (_Sso.Selection.TeamNames != null)
                        {
                            if (_Sso.Selection.TeamNames.Length > i)
                            {
                                _Texts[_TextsPlayer[i]].Text = _Sso.Selection.TeamNames[i];
                                nameExists = true;
                            }
                        }

                        if (!nameExists)
                        {
                            _Texts[_TextsPlayer[i]].Text = i.ToString();
                        }
                    }
                    else
                    {
                        _Buttons[_ButtonsJoker[i]].Visible = false;
                        _Texts[_TextsPlayer[i]].Visible = false;
                    }
                }
            }
            else
            {
                if (_Sso.Selection.PartyMode)
                {
                    _SongMenu.SmallView = false;
                }

                for (var i = 0; i < CSettings.MaxNumPlayer; i++)
                {
                    _Buttons[_ButtonsJoker[i]].Visible = false;
                    _Texts[_TextsPlayer[i]].Visible = false;
                }

                _Buttons[_ButtonStart].Visible = false;
            }
        }

        private void _ToggleSort(int sortNr)
        {
            if (CBase.Songs.IsInCategory() && _Sso.Selection.CategoryChangeAllowed)
            {
                CBase.Songs.SetCategory(-1);
            }

            CSongs.Sorter.SongSorting = (ESongSorting)sortNr;
            CConfig.Config.Game.SongSorting = CSongs.Sorter.SongSorting;
            _Sso.Sorting.SongSorting = CSongs.Sorter.SongSorting;

            _SongMenu.Update(_Sso);
            _SongMenu.OnHide();
            _SongMenu.OnShow();

            _ShowInfoText(CBase.Language.Translate("TR_SCREENSONG_SORTING").Replace("%s", CBase.Language.Translate(_Sso.Sorting.SongSorting.ToString())));
        }

        private void _ShowInfoText(String text)
        {
            _Texts[_TextShortInfoTop].Text = text;
            _Statics[_StaticShortInfoTop].Visible = true;
            _Texts[_TextShortInfoTop].Visible = true;
            _TimerShortInfoText.Stop();
            _TimerShortInfoText.Enabled = true;
        }

        private void OnTimedEventShortInfoText(Object source, ElapsedEventArgs e)
        {
            _Statics[_StaticShortInfoTop].Visible = false;
            _Texts[_TextShortInfoTop].Visible = false;
        }

        private void _ToggleTabs()
        {
            var tmpStatus = CSongs.Categorizer.Tabs;

            if (tmpStatus == EOffOn.TR_CONFIG_ON)
            {
                CSongs.Categorizer.Tabs = EOffOn.TR_CONFIG_OFF;
            }
            else
            {
                CSongs.Categorizer.Tabs = EOffOn.TR_CONFIG_ON;
            }

            CConfig.Config.Game.Tabs = CSongs.Categorizer.Tabs;
            _Sso.Sorting.Tabs = CSongs.Categorizer.Tabs;
            _SongMenu.Update(_Sso);
            _SongMenu.OnHide();
            _SongMenu.OnShow();
        }

        private void _ShowHighscore()
        {
            var songNr = _SongMenu.GetPreviewSongNr();
            if (songNr < 0 || songNr >= CSongs.VisibleSongs.Count)
            {
                return;
            }

            CGame.ClearSongs();
            CScreenSong.setStaticSelectedSongId(CSongs.VisibleSongs[songNr].Id);
            _SongMenu.SetSelectedSong(songNr);
            CBase.Graphics.FadeTo(EScreen.Highscore);
        }

        private void _StartSong(int songNr)
        {
            if (CSongs.IsInCategory && songNr >= 0)
            {
                SetStaticSelectedCategoryIndex(CBase.Songs.GetCurrentCategoryIndex());
                setStaticSelectedSongId(CSongs.VisibleSongs[songNr].Id);

                EGameMode gm;
                if (_AvailableGameModes.Count >= _SelectSlides[_SelectSlideOptionsMode].Selection)
                {
                    gm = _AvailableGameModes[_SelectSlides[_SelectSlideOptionsMode].Selection];
                }
                else
                {
                    gm = CSongs.VisibleSongs[songNr].IsDuet ? EGameMode.TR_GAMEMODE_DUET : EGameMode.TR_GAMEMODE_NORMAL;
                }

                _AudioMode = _SelectSlides[_SelectSlideOptionsAudioMode].SelectedTag >= 0 ? (EAudioMode)_SelectSlides[_SelectSlideOptionsAudioMode].SelectedTag : EAudioMode.TR_AUDIOMODE_NORMAL;
                _PlayerSelect = (EPlayerSelect)_SelectSlides[_SelectSlideOptionsPlayerSelect].Selection;

                CGame.Reset();
                CGame.ClearSongs();

                if (CGame.AddVisibleSong(songNr, gm))
                {
                    if (_PlayerSelect == EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_OFF)
                    {
                        CGraphics.FadeTo(EScreen.Sing);
                    }
                    else
                    {
                        CGraphics.FadeTo(EScreen.Names);
                    }
                }
            }
        }

        private void _StartVisibleSong(int songNr)
        {
            if (CSongs.IsInCategory && songNr >= 0 && CSongs.NumSongsVisible > songNr)
            {
                SetStaticSelectedCategoryIndex(CBase.Songs.GetCurrentCategoryIndex());
                setStaticSelectedSongId(CSongs.VisibleSongs[songNr].Id);

                var gm = CSongs.VisibleSongs[songNr].IsDuet ? EGameMode.TR_GAMEMODE_DUET : EGameMode.TR_GAMEMODE_NORMAL;

                CGame.Reset();
                CGame.ClearSongs();

                if (CGame.AddVisibleSong(songNr, gm))
                {
                    if (_PlayerSelect == EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_OFF)
                    {
                        CGraphics.FadeTo(EScreen.Sing);
                    }
                    else
                    {
                        CGraphics.FadeTo(EScreen.Names);
                    }
                }
            }
        }

        private void _StartMedleySong(int songNr)
        {
            if (CSongs.IsInCategory && songNr >= 0)
            {
                if (!CSongs.VisibleSongs[songNr].IsGameModeAvailable(EGameMode.TR_GAMEMODE_MEDLEY))
                {
                    _ShowInfoText(CBase.Language.Translate("TR_SCREENSONG_NOMEDLEY"));
                    return;
                }

                CGame.Reset();
                CGame.ClearSongs();
                if (CGame.AddVisibleSong(songNr, EGameMode.TR_GAMEMODE_MEDLEY))
                {
                    if (_PlayerSelect == EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_OFF)
                    {
                        CGraphics.FadeTo(EScreen.Sing);
                    }
                    else
                    {
                        CGraphics.FadeTo(EScreen.Names);
                    }
                }
            }
        }

        private void _StartRandomAllSongs()
        {
            CGame.Reset();
            CGame.ClearSongs();

            var ids = new List<int>();
            for (var i = 0; i < CSongs.AllSongs.Count; i++)
            {
                ids.Add(i);
            }

            while (ids.Count > 0)
            {
                var songNr = ids[CGame.Rand.Next(ids.Count)];

                var gm = EGameMode.TR_GAMEMODE_NORMAL;
                if (CSongs.AllSongs[songNr].IsDuet)
                {
                    gm = EGameMode.TR_GAMEMODE_DUET;
                }

                CGame.AddSong(songNr, gm);

                ids.Remove(songNr);
            }

            if (CGame.GetNumSongs() > 0)
            {
                if (_PlayerSelect == EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_OFF)
                {
                    CGraphics.FadeTo(EScreen.Sing);
                }
                else
                {
                    CGraphics.FadeTo(EScreen.Names);
                }
            }
        }

        private void _StartRandomVisibleSongs()
        {
            CGame.Reset();
            CGame.ClearSongs();

            var ids = CSongs.VisibleSongs.Select(t => t.Id).ToList();

            while (ids.Count > 0)
            {
                var songNr = ids[CGame.Rand.Next(ids.Count)];

                var gm = EGameMode.TR_GAMEMODE_NORMAL;
                if (CSongs.AllSongs[songNr].IsDuet)
                {
                    gm = EGameMode.TR_GAMEMODE_DUET;
                }

                CGame.AddSong(songNr, gm);

                ids.Remove(songNr);
            }

            if (CGame.GetNumSongs() > 0)
            {
                if (_PlayerSelect == EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_OFF)
                {
                    CGraphics.FadeTo(EScreen.Sing);
                }
                else
                {
                    CGraphics.FadeTo(EScreen.Names);
                }
            }
        }

        private void _StartRandomMedley(int numSongs, bool allSongs)
        {
            CGame.Reset();
            CGame.ClearSongs();

            List<int> ids;
            if (allSongs)
            {
                ids = new List<int>();
                for (var i = 0; i < CSongs.AllSongs.Count; i++)
                {
                    ids.Add(i);
                }
            }
            else
            {
                ids = CSongs.VisibleSongs.Select(t => t.Id).ToList();
            }

            var s = 0;
            while (s < numSongs && ids.Count > 0)
            {
                var songNr = ids[CGame.Rand.Next(ids.Count)];

                foreach (var gm in CSongs.AllSongs[songNr].AvailableGameModes)
                {
                    if (gm == EGameMode.TR_GAMEMODE_MEDLEY)
                    {
                        CGame.AddSong(songNr, gm);
                        s++;
                        break;
                    }
                }

                ids.Remove(songNr);
            }

            if (CGame.GetNumSongs() > 0)
            {
                if (_PlayerSelect == EPlayerSelect.TR_SCREENSONG_PLAYERSELECT_OFF)
                {
                    CGraphics.FadeTo(EScreen.Sing);
                }
                else
                {
                    CGraphics.FadeTo(EScreen.Names);
                }
            }
        }

        private bool _SelectNextRandom(int teamNr)
        {
            if (teamNr != -1 && _Sso.Selection.RandomOnly && _Sso.Selection.NumJokers != null)
            {
                var result = false;
                if (_Sso.Selection.NumJokers.Length > teamNr)
                {
                    if (_Sso.Selection.NumJokers[teamNr] > 0)
                    {
                        result = _SelectNextRandomSong() || _SelectNextRandomCategory();
                        CParty.JokerUsed(teamNr);
                        _Sso = CParty.GetSongSelectionOptions();
                    }
                }

                return result;
            }

            if (teamNr == -1)
            {
                return _SelectNextRandomSong() || _SelectNextRandomCategory();
            }

            return false;
        }

        private bool _SelectNextRandomSong()
        {
            if (CSongs.IsInCategory)
            {
                _ToggleSongOptions(ESongOptionsView.None);
                _SongMenu.SetSelectedSong(CSongs.GetRandomSong());
                return true;
            }

            return false;
        }

        private bool _SelectNextRandomCategory()
        {
            if (!CSongs.IsInCategory)
            {
                _ToggleSongOptions(ESongOptionsView.None);
                _SongMenu.SetSelectedCategory(CSongs.GetRandomCategory());
                return true;
            }

            return false;
        }

        private int _FindIndex<T>(IList<T> list, int start, Predicate<T> match)
        {
            for (var i = start; i < list.Count; i++)
            {
                if (match(list[i]))
                {
                    return i;
                }
            }

            for (var i = 0; i < start; i++)
            {
                if (match(list[i]))
                {
                    return i;
                }
            }

            return -1;
        }

        private void _JumpTo(char letter)
        {
            // Stefan1200: Add all letters from a key press within one second to a search string. Clear search string, if last key press is older than one second.
            String searchString;
            if (Environment.TickCount - _JumpTo_lastCharTime < 1000)
            {
                searchString = _JumpTo_lastSearchString + letter.ToString();
            }
            else
            {
                searchString = letter.ToString();
            }

            var start = 0;
            var firstLevel = CConfig.Config.Game.Tabs == EOffOn.TR_CONFIG_OFF && CSongs.IsInCategory;
            var secondSort = CConfig.Config.Game.Tabs == EOffOn.TR_CONFIG_ON &&
                             (CConfig.Config.Game.SongSorting == ESongSorting.TR_CONFIG_ARTIST ||
                              CConfig.Config.Game.SongSorting == ESongSorting.TR_CONFIG_ARTIST_LETTER ||
                              CConfig.Config.Game.SongSorting == ESongSorting.TR_CONFIG_FOLDER ||
                              CConfig.Config.Game.SongSorting == ESongSorting.TR_CONFIG_TITLE_LETTER);
            if (firstLevel && !secondSort)
            {
                //TODO: What's to do with multiple tags?
                //Flamefire: What? We only sorted by one tag, sorting by multiple tags (e.g. Album) will be by e.g. the first entry. That can be used here too as otherwhise it will confuse users because it jumps randomly
                var songs = CSongs.VisibleSongs;
                var visibleId = -1;
                switch (CConfig.Config.Game.SongSorting)
                {
                    case ESongSorting.TR_CONFIG_ARTIST:
                    case ESongSorting.TR_CONFIG_ARTIST_LETTER:
                        visibleId = _FindIndex(songs, start,
                            element => _Sso.Sorting.IgnoreArticles == EOffOn.TR_CONFIG_ON ? element.ArtistSorting.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                                : element.Artist.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                        break;

                    case ESongSorting.TR_CONFIG_YEAR:
                    case ESongSorting.TR_CONFIG_DECADE:
                        visibleId = _FindIndex(songs, start, element => element.Year.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                        break;

                    case ESongSorting.TR_CONFIG_TITLE_LETTER:
                        visibleId = _FindIndex(songs, start,
                            element => _Sso.Sorting.IgnoreArticles == EOffOn.TR_CONFIG_ON ? element.TitleSorting.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                                : element.Title.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                        break;

                    case ESongSorting.TR_CONFIG_FOLDER:
                        visibleId = _FindIndex(songs, start, element => element.FolderName.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                        break;
                }

                if (visibleId > -1)
                {
                    _SongMenu.SetSelectedSong(visibleId);
                }
            }
            else if (secondSort && CSongs.IsInCategory)
            {
                var songs = CSongs.VisibleSongs;
                var visibleId = -1;
                switch (CConfig.Config.Game.SongSorting)
                {
                    case ESongSorting.TR_CONFIG_FOLDER:
                    case ESongSorting.TR_CONFIG_TITLE_LETTER:
                        visibleId = _FindIndex(songs, start,
                            element => _Sso.Sorting.IgnoreArticles == EOffOn.TR_CONFIG_ON ? element.ArtistSorting.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                                : element.Artist.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                        break;

                    case ESongSorting.TR_CONFIG_ARTIST:
                    case ESongSorting.TR_CONFIG_ARTIST_LETTER:
                        visibleId = _FindIndex(songs, start,
                            element => _Sso.Sorting.IgnoreArticles == EOffOn.TR_CONFIG_ON ? element.TitleSorting.StartsWith(searchString, StringComparison.OrdinalIgnoreCase)
                                : element.Title.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                        break;
                }

                if (visibleId > -1)
                {
                    _SongMenu.SetSelectedSong(visibleId);
                }
            }
            else if (!CSongs.IsInCategory)
            {
                var categories = CSongs.Categories;
                var visibleId = _FindIndex(categories, start, element => element.Name.StartsWith(searchString, StringComparison.OrdinalIgnoreCase));
                if (visibleId > -1)
                {
                    _SongMenu.SetSelectedCategory(visibleId);
                }
            }

            // Stefan1200: Remember search string and current TickCount in class variables.
            _JumpTo_lastCharTime = Environment.TickCount;
            _JumpTo_lastSearchString = searchString;
        }

        public void _TogglePlaylistFilter()
        {
            if (_Sso.Sorting.FilterPlaylistId == _Playlist.ActivePlaylistId)
            {
                if (_Playlist.ActivePlaylistId == -1)
                {
                    return;
                }

                _Sso.Sorting.FilterPlaylistId = -1;
            }
            else
            {
                _Sso.Sorting.FilterPlaylistId = _Playlist.ActivePlaylistId;
            }

            CSongs.Sort(_Sso.Sorting.SongSorting, _Sso.Sorting.Tabs, _Sso.Sorting.IgnoreArticles, _Sso.Sorting.SearchString, _Sso.Sorting.DuetOptions,
                _Sso.Sorting.FilterPlaylistId);
            _SongMenu.OnHide();
            _SongMenu.OnShow();
        }

        private void _ApplyNewSearchFilter(string newFilterString)
        {
            CParty.SetSearchString(newFilterString, _SearchActive);
            _Sso = CParty.GetSongSelectionOptions();

            var refresh = false;
            _SearchText = newFilterString;

            var songIndex = _SongMenu.GetSelectedSongNr();
            var songId = -1;
            if (songIndex != -1)
            {
                songId = CSongs.VisibleSongs[songIndex].Id;
            }

            if (newFilterString == "" && _Sso.Sorting.Tabs == EOffOn.TR_CONFIG_ON)
            {
                CSongs.Category = -1;
                refresh = true;
            }

            if (newFilterString != "" && CSongs.Category != 0)
            {
                CSongs.Category = 0;
                refresh = true;
            }

            CSongs.Sort(_Sso.Sorting.SongSorting, _Sso.Sorting.Tabs, _Sso.Sorting.IgnoreArticles, newFilterString, _Sso.Sorting.DuetOptions, _Sso.Sorting.FilterPlaylistId);

            if (songId == -1 || CSongs.NumSongsVisible <= songIndex || CSongs.GetVisibleSongByIndex(songIndex).Id != songId)
            {
                refresh = true;
            }

            if (refresh)
            {
                _SongMenu.OnHide();
            }

            _SongMenu.OnShow();
        }

        private void _ToggleSongOptions(ESongOptionsView view)
        {
            _SelectSlides[_SelectSlideOptionsMode].Visible = false;
            _SelectSlides[_SelectSlideOptionsPlayerSelect].Visible = false;
            _SelectSlides[_SelectSlideOptionsAudioMode].Visible = false;
            _SelectSlides[_SelectSlideOptionsPlaylistAdd].Visible = false;
            _SelectSlides[_SelectSlideOptionsPlaylistOpen].Visible = false;
            _SelectSlides[_SelectSlideOptionsNumMedleySongs].Visible = false;
            _Buttons[_ButtonOptionsClose].Visible = false;
            _Buttons[_ButtonOptionsSing].Visible = false;
            _Buttons[_ButtonOptionsPlaylist].Visible = false;
            _Buttons[_ButtonOptionsRandom].Visible = false;
            _Buttons[_ButtonOptionsRandomCategory].Visible = false;
            _Buttons[_ButtonOptionsSingAll].Visible = false;
            _Buttons[_ButtonOptionsSingAllVisible].Visible = false;
            _Buttons[_ButtonOptionsOpenSelectedItem].Visible = false;
            _Buttons[_ButtonOptionsRandomMedley].Visible = false;
            _Buttons[_ButtonOptionsWebQueue].Visible = false;
            _Buttons[_ButtonOptionsStartMedley].Visible = false;
            _Buttons[_ButtonOptionsHighscore].Visible = false;
            _Texts[_TextOptionsTitle].Visible = false;
            _Texts[_TextOptionsLength].Visible = false;
            _Texts[_TextOptionsAudioMode].Visible = false;
            _Texts[_TextOptionsPlayerSelect].Visible = false;
            _Texts[_TextOptionsPlaylist].Visible = false;
            _Texts[_TextOptionsSongTitle].Visible = false;
            _Texts[_TextOptionsSongArtist].Visible = false;
            _Statics[_StaticOptionsCover].Visible = false;
            foreach (var staticName in _StaticsOptionsSong)
            {
                _Statics[staticName].Visible = false;
            }

            _Statics[_StaticOptionsGroupAudio].Visible = false;
            _Statics[_StaticOptionsIconAudio].Visible = false;
            _Statics[_StaticOptionsIconClose].Visible = false;
            _SetSongOptionsOffsetY(0f);
            _SetGeneralOptionsOffsetY(0f, 0f);
            foreach (var staticName in _StaticsOptionsGeneral)
            {
                _Statics[staticName].Visible = false;
            }

            foreach (var textName in _TextsOptionsGeneral)
            {
                _Texts[textName].Visible = false;
            }

            _Statics[_StaticOptionsBG].Visible = false;
            _Statics[_StaticSearchBar].Visible = !_Sso.Selection.PartyMode;
            _Buttons[_ButtonOpenOptions].Visible = true;
            _SongMenu.PreviewVisible = true;

            if (view == ESongOptionsView.None)
            {
                _CurSongOptionsView = view;
            }
            else if (CSongs.IsInCategory)
            {
                _CurSongOptionsView = CSongs.VisibleSongs.Count > 0 ? view : ESongOptionsView.None;
            }
            else
            {
                _CurSongOptionsView = CSongs.Categories.Count > 0 ? view : ESongOptionsView.None;
            }

            if (_CurSongOptionsView == ESongOptionsView.None)
            {
                return;
            }

            //Has to be done here otherwhise changed playlist names will not appear until OnShow is called!
            _UpdatePlaylistNames();

            _Texts[_TextOptionsTitle].Visible = true;
            _Texts[_TextOptionsLength].Visible = true;
            _Texts[_TextOptionsPlayerSelect].Visible = true;
            _Texts[_TextOptionsPlaylist].Visible = true;
            _Buttons[_ButtonOptionsClose].Visible = true;
            _Statics[_StaticOptionsBG].Visible = true;
            _Buttons[_ButtonOpenOptions].Visible = false;
            _Statics[_StaticOptionsIconClose].Visible = true;
            _SongMenu.PreviewVisible = false;
            if (view == ESongOptionsView.Song)
            {
                _ShowSongOptionsSong();
            }
            else if (view == ESongOptionsView.General)
            {
                _ShowSongOptionsGeneral();
            }
            else if (view == ESongOptionsView.Medley)
            {
                _ShowSongOptionsMedley();
            }
        }

        private void _SetSongOptionsOffsetY(float offset)
        {
            _SetOffsetY(offset,
                new[]
                {
                    _StaticOptionsGroupPlayer, _StaticOptionsGroupPlaylist, _StaticOptionsIconPlayer, _StaticOptionsIconPlaylist, _StaticOptionsIconAdd,
                    _StaticOptionsIconHighscore, _StaticOptionsIconClose
                },
                new[] { _TextOptionsPlayerSelect, _TextOptionsPlaylist },
                new[] { _SelectSlideOptionsPlayerSelect, _SelectSlideOptionsPlaylistAdd },
                new[] { _ButtonOptionsPlaylist, _ButtonOptionsWebQueue, _ButtonOptionsHighscore, _ButtonOptionsClose });
        }

        private void _SetGeneralOptionsOffsetY(float singAllOffset, float medleyOffset)
        {
            _SetOffsetY(singAllOffset, new[] { _StaticOptionsGroupSingAll, _StaticOptionsGroupSingAllSingle }, new[] { _TextOptionsGeneralSingAll }, new string[0],
                new[] { _ButtonOptionsSingAll, _ButtonOptionsSingAllVisible });
            _SetOffsetY(medleyOffset, new[] { _StaticOptionsGroupRandomMedley }, new[] { _TextOptionsGeneralMedley }, new string[0], new[] { _ButtonOptionsRandomMedley });
        }

        private static float _GetThemeY(CStatic element)
        {
            return ((SThemeStatic)element.GetTheme()).Rect.Y;
        }

        private void _SetOffsetY(float offset, string[] staticNames, string[] textNames, string[] slideNames, string[] buttonNames)
        {
            foreach (var staticName in staticNames)
            {
                _Statics[staticName].Y = _GetThemeY(_Statics[staticName]) + offset;
            }

            foreach (var textName in textNames)
            {
                _Texts[textName].Y = ((SThemeText)_Texts[textName].GetTheme()).Y + offset;
            }

            foreach (var slideName in slideNames)
            {
                _SelectSlides[slideName].Y = ((SThemeSelectSlide)_SelectSlides[slideName].GetTheme()).Rect.Y + offset;
            }

            foreach (var buttonName in buttonNames)
            {
                _Buttons[buttonName].Y = ((SThemeButton)_Buttons[buttonName].GetTheme()).Rect.Y + offset;
            }
        }

        private void _CheckAndAddGameMode(EGameMode gameMode)
        {
            if (CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].IsGameModeAvailable(gameMode))
            {
                _SelectSlides[_SelectSlideOptionsMode].AddValue(Enum.GetName(typeof(EGameMode), gameMode), null, (int)gameMode);
                _AvailableGameModes.Add(gameMode);
            }
        }

        private void _ShowSongOptionsSong()
        {
            var lastMode = EGameMode.TR_GAMEMODE_NORMAL;
            if (_AvailableGameModes.Count > 0)
            {
                lastMode = _AvailableGameModes[_SelectSlides[_SelectSlideOptionsMode].Selection];
            }

            _AvailableGameModes.Clear();
            _SelectSlides[_SelectSlideOptionsMode].Clear();
            _CheckAndAddGameMode(EGameMode.TR_GAMEMODE_NORMAL);
            _CheckAndAddGameMode(EGameMode.TR_GAMEMODE_DUET);
            _CheckAndAddGameMode(EGameMode.TR_GAMEMODE_SHORTSONG);
            _CheckAndAddGameMode(EGameMode.TR_GAMEMODE_MEDLEY);

            //Set SelectSlide-Selection to last selected game-mode if possible
            _SelectSlides[_SelectSlideOptionsMode].SelectedTag = (int)lastMode;

            _SelectSlides[_SelectSlideOptionsAudioMode].Clear();
            var currentSong = CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()];

            if (currentSong.HasInstrumental())
            {
                _SelectSlides[_SelectSlideOptionsAudioMode].AddValue("TR_AUDIOMODE_NORMAL", tag: (int)EAudioMode.TR_AUDIOMODE_NORMAL);
                _SelectSlides[_SelectSlideOptionsAudioMode].AddValue("TR_AUDIOMODE_INSTRUMENTAL", tag: (int)EAudioMode.TR_AUDIOMODE_INSTRUMENTAL);

                if (currentSong.HasVocals())
                {
                    _SelectSlides[_SelectSlideOptionsAudioMode].AddValue("TR_AUDIOMODE_VOCALS", tag: (int)EAudioMode.TR_AUDIOMODE_VOCALS);
                }

                _SelectSlides[_SelectSlideOptionsAudioMode].AddValue("TR_AUDIOMODE_KARAOKE", tag: (int)EAudioMode.TR_AUDIOMODE_KARAOKE);
                _SelectSlides[_SelectSlideOptionsAudioMode].Visible = true;
                _Texts[_TextOptionsAudioMode].Visible = true;
            }
            else
            {
                _SelectSlides[_SelectSlideOptionsAudioMode].Visible = false;
                _Texts[_TextOptionsAudioMode].Visible = false;
            }

            _SelectSlides[_SelectSlideOptionsAudioMode].SelectedTag = (int)_AudioMode;
            if (_SelectSlides[_SelectSlideOptionsAudioMode].SelectedTag != (int)_AudioMode)
            {
                _SelectSlides[_SelectSlideOptionsAudioMode].SelectedTag = (int)EAudioMode.TR_AUDIOMODE_NORMAL;
            }

            _SelectSlides[_SelectSlideOptionsPlayerSelect].Clear();
            _SelectSlides[_SelectSlideOptionsPlayerSelect].AddValue("TR_SCREENSONG_PLAYERSELECT_ON");
            _SelectSlides[_SelectSlideOptionsPlayerSelect].AddValue("TR_SCREENSONG_PLAYERSELECT_OFF");
            _SelectSlides[_SelectSlideOptionsPlayerSelect].Visible = true;
            _SelectSlides[_SelectSlideOptionsPlayerSelect].Selection = (int)_PlayerSelect;

            _SelectSlides[_SelectSlideOptionsMode].Visible = true;
            _SelectSlides[_SelectSlideOptionsPlaylistAdd].Visible = true;
            _Buttons[_ButtonOptionsSing].Visible = true;
            _Buttons[_ButtonOptionsPlaylist].Visible = true;
            _Buttons[_ButtonOptionsWebQueue].Visible = !_Sso.Selection.PartyMode;
            _Buttons[_ButtonOptionsHighscore].Visible = true;

            _Texts[_TextOptionsTitle].Visible = false;
            _Texts[_TextOptionsSongTitle].Text = currentSong.Title;
            _Texts[_TextOptionsSongTitle].Visible = true;
            _Texts[_TextOptionsSongArtist].Text = currentSong.Artist;
            _Texts[_TextOptionsSongArtist].Visible = true;
            _Statics[_StaticOptionsCover].Texture = currentSong.CoverTextureSmall;
            _Statics[_StaticOptionsCover].Aspect = EAspect.Crop;
            _Statics[_StaticOptionsCover].Visible = true;

            foreach (var staticName in _StaticsOptionsSong)
            {
                _Statics[staticName].Visible = true;
            }

            _Statics[_StaticOptionsGroupAudio].Visible = _SelectSlides[_SelectSlideOptionsAudioMode].Visible;
            _Statics[_StaticOptionsIconAudio].Visible = _SelectSlides[_SelectSlideOptionsAudioMode].Visible;
            if (!_SelectSlides[_SelectSlideOptionsAudioMode].Visible)
            {
                _SetSongOptionsOffsetY(_GetThemeY(_Statics[_StaticOptionsGroupAudio]) - _GetThemeY(_Statics[_StaticOptionsGroupPlayer]));
            }

            _SelectElement(_Buttons[_ButtonOptionsSing]);
            _SetSelectSlidePlaylistToCurrentPlaylist();
        }

        private void _ShowSongOptionsGeneral()
        {
            _Texts[_TextOptionsLength].Visible = false;
            _Texts[_TextOptionsPlayerSelect].Visible = false;
            _Texts[_TextOptionsPlaylist].Visible = false;

            if (CSongs.IsInCategory)
            {
                _Buttons[_ButtonOptionsRandom].Visible = true;
                _Buttons[_ButtonOptionsSingAllVisible].Visible = true;
            }
            else
            {
                _Buttons[_ButtonOptionsRandomCategory].Visible = true;
            }

            _Buttons[_ButtonOptionsSingAll].Visible = true;
            _Buttons[_ButtonOptionsRandomMedley].Visible = true;
            _Buttons[_ButtonOptionsOpenSelectedItem].Visible = true;

            if (_SelectSlides[_SelectSlideOptionsPlaylistOpen].NumValues > 0)
            {
                _SelectSlides[_SelectSlideOptionsPlaylistOpen].Visible = true;
            }

            _Statics[_StaticOptionsGroupRandom].Visible = true;
            _Statics[_StaticOptionsGroupPlaylistOpen].Visible = _SelectSlides[_SelectSlideOptionsPlaylistOpen].Visible;
            _Statics[_StaticOptionsGroupSingAll].Visible = CSongs.IsInCategory;
            _Statics[_StaticOptionsGroupSingAllSingle].Visible = !CSongs.IsInCategory;
            _Statics[_StaticOptionsGroupRandomMedley].Visible = true;
            foreach (var textName in _TextsOptionsGeneral)
            {
                _Texts[textName].Visible = true;
            }

            _Texts[_TextOptionsGeneralPlaylist].Visible = _SelectSlides[_SelectSlideOptionsPlaylistOpen].Visible;

            var singAllOffset = 0f;
            if (!_SelectSlides[_SelectSlideOptionsPlaylistOpen].Visible)
            {
                singAllOffset = _GetThemeY(_Statics[_StaticOptionsGroupPlaylistOpen]) - _GetThemeY(_Statics[_StaticOptionsGroupSingAll]);
            }

            var medleyOffset = singAllOffset;
            if (!CSongs.IsInCategory)
            {
                medleyOffset += ((SThemeStatic)_Statics[_StaticOptionsGroupSingAllSingle].GetTheme()).Rect.H -
                                ((SThemeStatic)_Statics[_StaticOptionsGroupSingAll].GetTheme()).Rect.H;
            }

            _SetGeneralOptionsOffsetY(singAllOffset, medleyOffset);

            // ReSharper disable ConvertIfStatementToConditionalTernaryExpression
            if (_Buttons[_ButtonOptionsRandom].Visible)
                // ReSharper restore ConvertIfStatementToConditionalTernaryExpression
            {
                _SelectElement(_Buttons[_ButtonOptionsRandom]);
            }
            else
            {
                _SelectElement(_Buttons[_ButtonOptionsRandomCategory]);
            }
        }

        private void _ShowSongOptionsMedley()
        {
            _Texts[_TextOptionsLength].Visible = false;
            _Texts[_TextOptionsPlayerSelect].Visible = false;
            _Texts[_TextOptionsPlaylist].Visible = false;
            _Buttons[_ButtonOptionsStartMedley].Visible = true;
            _SelectSlides[_SelectSlideOptionsNumMedleySongs].Visible = true;
            _Statics[_StaticOptionsGroupMedley].Visible = true;
            _SelectSlides[_SelectSlideOptionsNumMedleySongs].Clear();
            if (CSongs.IsInCategory)
            {
                for (var i = 1; i <= CSongs.VisibleSongs.Count; i++)
                {
                    _SelectSlides[_SelectSlideOptionsNumMedleySongs].AddValue(i.ToString());
                }
            }
            else
            {
                for (var i = 1; i <= CSongs.AllSongs.Count; i++)
                {
                    _SelectSlides[_SelectSlideOptionsNumMedleySongs].AddValue(i.ToString());
                }
            }

            if (_SelectSlides[_SelectSlideOptionsNumMedleySongs].NumValues >= 5)
            {
                _SelectSlides[_SelectSlideOptionsNumMedleySongs].SelectedValue = "5";
            }
            else
            {
                _SelectSlides[_SelectSlideOptionsNumMedleySongs].SelectLastValue();
            }

            _SelectElement(_Buttons[_ButtonOptionsStartMedley]);
        }

        #region Playlist Actions
        private void _OpenPlaylist(int playlistId)
        {
            if (_Playlist.LoadPlaylist(playlistId))
            {
                _SongMenu.SmallView = true;
                _Playlist.Visible = true;
                _SelectElement(_Playlist);
                _ToggleSongOptions(ESongOptionsView.None);
            }
        }

        private void _ClosePlaylist()
        {
            if (_Playlist.Visible)
            {
                _SongMenu.SmallView = false;
                _Playlist.Visible = false;
                _Playlist.Selected = false;
                _SongMenu.Selected = false;
                _Playlist.ClosePlaylist();
            }
        }

        private void _UpdatePlaylistNames()
        {
            _SelectSlides[_SelectSlideOptionsPlaylistAdd].Clear();
            _SelectSlides[_SelectSlideOptionsPlaylistAdd].AddValue("TR_SCREENSONG_NEWPLAYLIST", tag: -1);
            _SelectSlides[_SelectSlideOptionsPlaylistAdd].AddValues(CPlaylists.Names, CPlaylists.Ids);
            _SelectSlides[_SelectSlideOptionsPlaylistOpen].Clear();
            _SelectSlides[_SelectSlideOptionsPlaylistOpen].AddValues(CPlaylists.Names, CPlaylists.Ids);
        }

        private void _OpenAndAddPlaylistAction()
        {
            if (_Playlist.ActivePlaylistId != _SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag &&
                _SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag != -1)
            {
                //Open an existing playlist and add song
                //Check selected game-mode
                EGameMode gm;
                if (_AvailableGameModes.Count >= _SelectSlides[_SelectSlideOptionsMode].Selection)
                {
                    gm = _AvailableGameModes[_SelectSlides[_SelectSlideOptionsMode].Selection];
                }
                else if (CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].IsDuet)
                {
                    gm = EGameMode.TR_GAMEMODE_DUET;
                }
                else
                {
                    gm = EGameMode.TR_GAMEMODE_NORMAL;
                }

                //Check if Playlist really exists
                if (_SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag >= 0)
                {
                    _Playlist.ActivePlaylistId = _SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag;

                    //Add song to playlist
                    CPlaylists.AddSong(_Playlist.ActivePlaylistId, CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].Id, gm);

                    //Open playlist
                    _OpenPlaylist(_Playlist.ActivePlaylistId);

                    _Playlist.ScrollToBottom();
                }
            }
            else if (_SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag == -1)
            {
                //Create a new playlist and add song
                //Check selected game-mode
                EGameMode gm;
                if (_AvailableGameModes.Count >= _SelectSlides[_SelectSlideOptionsMode].Selection)
                {
                    gm = _AvailableGameModes[_SelectSlides[_SelectSlideOptionsMode].Selection];
                }
                else if (CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].IsDuet)
                {
                    gm = EGameMode.TR_GAMEMODE_DUET;
                }
                else
                {
                    gm = EGameMode.TR_GAMEMODE_NORMAL;
                }

                //Create new playlist
                _Playlist.ActivePlaylistId = CPlaylists.NewPlaylist(CLanguage.Translate("TR_SCREENSONG_NEWPLAYLIST"));

                //Add song to playlist
                CPlaylists.AddSong(_Playlist.ActivePlaylistId, CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].Id, gm);

                //Open playlist
                _OpenPlaylist(_Playlist.ActivePlaylistId);

                //Add new playlist to select-slide
                _SelectSlides[_SelectSlideOptionsPlaylistAdd].AddValue(CPlaylists.GetName(_Playlist.ActivePlaylistId), _Playlist.ActivePlaylistId);
                _SelectSlides[_SelectSlideOptionsPlaylistOpen].AddValue(CPlaylists.GetName(_Playlist.ActivePlaylistId), _Playlist.ActivePlaylistId);
            }
            else
            {
                //Add song to loaded playlist
                //Check selected game-mode
                EGameMode gm;
                if (_AvailableGameModes.Count >= _SelectSlides[_SelectSlideOptionsMode].Selection)
                {
                    gm = _AvailableGameModes[_SelectSlides[_SelectSlideOptionsMode].Selection];
                }
                else if (CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].IsDuet)
                {
                    gm = EGameMode.TR_GAMEMODE_DUET;
                }
                else
                {
                    gm = EGameMode.TR_GAMEMODE_NORMAL;
                }

                CPlaylists.AddSong(_Playlist.ActivePlaylistId, CSongs.VisibleSongs[_SongMenu.GetPreviewSongNr()].Id, gm);
                _Playlist.UpdatePlaylist();
                _Playlist.ScrollToBottom();
            }
        }

        private void _SetSelectSlidePlaylistToCurrentPlaylist()
        {
            if (_Playlist.ActivePlaylistId > -1)
            {
                _SelectSlides[_SelectSlideOptionsPlaylistAdd].SelectedTag = _Playlist.ActivePlaylistId;
            }
            else
            {
                _SelectSlides[_SelectSlideOptionsPlaylistAdd].Selection = 0;
            }
        }
        #endregion Playlist Actions
    }
}
