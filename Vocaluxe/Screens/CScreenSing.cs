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
using System.IO;
using System.Linq;
using System.Timers;
using Vocaluxe.Base;
using Vocaluxe.Base.Fonts;
using Vocaluxe.Lib.Sound;
using VocaluxeLib;
using VocaluxeLib.Draw;
using VocaluxeLib.Log;
using VocaluxeLib.Menu;
using VocaluxeLib.PartyModes;
using VocaluxeLib.Songs;

namespace Vocaluxe.Screens
{
    public class CScreenSing : CMenu
    {
        // Version number for theme files. Increment it, if you've changed something on the theme files!
        protected override int _ScreenVersion
        {
            get { return 16; }
        }

        private struct STimeRect
        {
            public CStatic Rect;
            public float StartBeat;
            public float EndBeat;
        }

        private const string _TextShortInfoTop = "TextShortInfoTop";
        private const string _TextSongName = "TextSongName";
        private const string _TextTime = "TextTime";
        private const string _TextDuetName1 = "TextDuetName1";
        private const string _TextDuetName2 = "TextDuetName2";
        private const string _TextMedleyCountdown = "TextMedleyCountdown";
        private const string _TextPauseSongName = "TextPauseSongName";
        private const string _TextPauseVocalsVolume = "TextPauseVocalsVolume";
        private const string _TextPauseArtist = "TextPauseArtist";
        private const string _TextPauseTimeCurrent = "TextPauseTimeCurrent";
        private const string _TextPauseTimeRemaining = "TextPauseTimeRemaining";
        private const string _TextPauseName = "TextPauseNameP";
        private const string _TextPauseScore = "TextPauseScoreP";
        private string[,,] _TextScores;
        private string[,,] _TextNames;
        private List<string> _TextsPause;

        private const string _StaticShortInfoTop = "StaticShortInfoTop";
        private const string _StaticSongText = "StaticSongText";
        private const string _StaticLyrics = "StaticLyrics";
        private const string _StaticLyricsDuet = "StaticLyricsDuet";
        private const string _StaticLyricsTop = "StaticLyricsTop";
        private const string _StaticTimeBar = "StaticTimeBar";
        private const string _StaticTimeLine = "StaticTimeLine";
        private const string _StaticTimeLineExpandedNormal = "StaticTimeLineExpandedNormal";
        private const string _StaticTimeLineExpandedHighlighted = "StaticTimeLineExpandedHighlighted";
        private const string _StaticTimePointer = "StaticTimePointer";
        private const string _StaticLyricHelper = "StaticLyricHelper";
        private const string _StaticLyricHelperDuet = "StaticLyricHelperDuet";
        private const string _StaticLyricHelperTop = "StaticLyricHelperTop";
        private const string _StaticCountdownRing = "StaticCountdownRing";
        private const string _StaticPauseCover = "StaticPauseCover";
        private const string _StaticPauseTimeLineProgress = "StaticPauseTimeLineProgress";
        private const string _StaticPauseVocalsIcon = "StaticPauseVocalsIcon";
        private const string _StaticPauseAvatar = "StaticPauseAvatarP";
        private List<string> _StaticsPause;

        private string[,,] _StaticScores;
        private string[,,] _StaticAvatars;

        private string[,,] _ProgressBarsRating;
        private string[,,] _RatingPopupsStrings;

        private const string _ButtonCancel = "ButtonCancel";
        private const string _ButtonContinue = "ButtonContinue";
        private const string _ButtonRestartRound = "ButtonRestartRound";
        private const string _ButtonRestartGame = "ButtonRestartGame";
        private const string _ButtonSkip = "ButtonSkip";

        private static readonly string[] _PauseButtons = { _ButtonContinue, _ButtonSkip, _ButtonRestartRound, _ButtonRestartGame, _ButtonCancel };
        private static readonly string[] _PauseIcons =
            { "StaticPauseIconContinue", "StaticPauseIconSkip", "StaticPauseIconRestartRound", "StaticPauseIconRestartGame", "StaticPauseIconCancel" };
        private SRectF[] _PauseButtonSlots;
        private SRectF[] _PauseIconOffsets;
        private float _PauseTimeLineW;
        private float _PauseVocalsIconOffset;

        private const string _SelectSlidePauseVocalsVolume = "SelectSlidePauseVocalsVolume";
        private List<string> _SelectSlidesPause;

        private const string _LyricMain = "LyricMain";
        private const string _LyricSub = "LyricSub";
        private const string _LyricMainDuet = "LyricMainDuet";
        private const string _LyricSubDuet = "LyricSubDuet";
        private const string _LyricMainTop = "LyricMainTop";
        private const string _LyricSubTop = "LyricSubTop";

        private const string _SingBars = "SingBars";

        private string[] _PlayerTextScore;
        private string[] _PlayerTextName;
        private string[] _PlayerProgressBarRating;
        private string[] _PlayerRatingPopup;
        private string[] _PlayerStaticScore;
        private string[] _PlayerStaticAvatar;
        private List<string>[] _StaticsExtra;
        private List<string>[] _TextsExtra;

        private bool _DynamicLyricsTop;
        private bool _DynamicLyricsBottom;

        private SRectF _TimeLineRect;
        private List<STimeRect> _TimeRects;
        private bool _FadeOut;

        private int _CurrentBeat;
        private int _CurrentStream = -1;
        private int _CurrentStreamVocals = -1;
        private float _Length = -1f;

        private CVideoStream _CurrentVideo;
        private EAspect _VideoAspect = EAspect.Automatic;
        private CTextureRef _CurrentWebcamFrameTexture;
        private CTextureRef _Background;

        private float _CurrentTime;
        private float _FinishTime;

        private float _PausePosition;

        private float _TimeToFirstNote;
        private float _RemainingTimeToFirstNote;
        private float _TimeToFirstNoteDuet;
        private float _RemainingTimeToFirstNoteDuet;
        private float _TimeShowSongTextTotal;

        private Stopwatch _TimerSongText;
        private Stopwatch _TimerDuetText1;
        private Stopwatch _TimerDuetText2;
        private Stopwatch _TimerStartCountdown;
        private Stopwatch _TimerMedleyCountdown;
        private float _MedleyCountdownStart;
        private float _CountdownProgress = -1f;

        private float[] _ScoreTextHeight;
        private float[] _ScoreTextY;

        private readonly Stopwatch _TimerPauseAnimation = new Stopwatch();
        private readonly List<IMenuElement> _PauseAnimationBackgrounds = new List<IMenuElement>();
        private readonly List<IMenuElement> _PauseAnimationElements = new List<IMenuElement>();
        private bool _PauseAnimationOpening;

        private bool _StartDelayed;
        private bool _WaitForLoudness;
        private const float _StartCountdownSeconds = 3f;
        private const float _MaxLoudnessWaitSeconds = 2f;
        private const int _CountdownRingDots = 60;
        private const float _BreakFadeTime = 2f;
        private const float _BreakFadeDuration = _BreakFadeTime * 0.8f;

        private bool _Pause;
        private bool _Webcam;

        private CBackground _SlideShow;
        private SScreenSongOptions _Sso;

        private System.Timers.Timer _TimerShortInfoText;

        public override EMusicType CurrentMusicType
        {
            get { return EMusicType.Game; }
        }

        public override void Init()
        {
            base.Init();

            var texts = new List<string> { _TextShortInfoTop, _TextSongName, _TextTime, _TextDuetName1, _TextDuetName2, _TextMedleyCountdown };
            _BuildTextStrings(texts);
            _ThemeTexts = texts.ToArray();

            var statics = new List<string>
            {
                _StaticShortInfoTop,
                _StaticSongText,
                _StaticLyrics,
                _StaticLyricsDuet,
                _StaticLyricsTop,
                _StaticTimeBar,
                _StaticTimeLine,
                _StaticTimeLineExpandedNormal,
                _StaticTimeLineExpandedHighlighted,
                _StaticTimePointer,
                _StaticLyricHelper,
                _StaticLyricHelperDuet,
                _StaticLyricHelperTop,
                _StaticCountdownRing
            };
            _BuildStaticStrings(ref statics);
            _ThemeStatics = statics.ToArray();

            var progressbars = new List<string>();
            _BuildProgressBarStrings(ref progressbars);
            _ThemeProgressBars = progressbars.ToArray();

            var ratingPopups = new List<string>();
            _BuildRatingPopupStrings(ref ratingPopups);
            _ThemeRatingPopups = ratingPopups.ToArray();

            _CreatePlayerStatics();
            _CreatePlayerStrings();
            _CreateProgressBars();
            _CreateRatingPopups();
            _AssignPlayerElements();

            _ThemeButtons = new string[] { _ButtonCancel, _ButtonContinue, _ButtonRestartGame, _ButtonRestartRound, _ButtonSkip };
            _ThemeLyrics = new string[] { _LyricMain, _LyricSub, _LyricMainDuet, _LyricSubDuet, _LyricMainTop, _LyricSubTop };
            _ThemeSingNotes = new string[] { _SingBars };
            _ThemeSelectSlides = new string[] { _SelectSlidePauseVocalsVolume };

            _TimeRects = new List<STimeRect>();
            _TimerSongText = new Stopwatch();
            _TimerDuetText1 = new Stopwatch();
            _TimerDuetText2 = new Stopwatch();
            _TimerStartCountdown = new Stopwatch();
            _TimerMedleyCountdown = new Stopwatch();

            _ScoreTextHeight = new float[CSettings.MaxNumPlayer];
            _ScoreTextY = new float[CSettings.MaxNumPlayer];

            _TimerShortInfoText = new System.Timers.Timer(5000);
            _TimerShortInfoText.AutoReset = false;
            _TimerShortInfoText.Elapsed += OnTimedEventShortInfoText;
        }

        private void OnTimedEventShortInfoText(Object source, ElapsedEventArgs e)
        {
            _Statics[_StaticShortInfoTop].Visible = false;
            _Texts[_TextShortInfoTop].Visible = false;
        }

        private void _ShowInfoText(String text)
        {
            _Texts[_TextShortInfoTop].Text = text;
            _Statics[_StaticShortInfoTop].Visible = true;
            _Texts[_TextShortInfoTop].Visible = true;
            _TimerShortInfoText.Stop();
            _TimerShortInfoText.Enabled = true;
        }

        public override void ReloadTheme(string xmlPath)
        {
            if (string.IsNullOrEmpty(ThemePath))
            {
                return;
            }

            base.ReloadTheme(xmlPath);

            // ReloadTheme removes all elements, including the per-screen copies created in Init, so create them again
            _CreatePlayerStatics();
            _CreatePlayerStrings();
            _CreateProgressBars();
            _CreateRatingPopups();
            _StaticsExtra = null;
            _TextsExtra = null;
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            _StaticsPause = new List<string>();
            _TextsPause = new List<string>();
            _SelectSlidesPause = new List<string>();

            _SelectSlides[_SelectSlidePauseVocalsVolume].AddValues(new string[]
                { "0", "5", "10", "15", "20", "25", "30", "35", "40", "45", "50", "55", "60", "65", "70", "75", "80", "85", "90", "95", "100" });
            _SelectSlides[_SelectSlidePauseVocalsVolume].Selection = CConfig.VocalsVolume / 5;
            _Statics[_StaticCountdownRing].Visible = false;

            _PauseButtonSlots = _PauseButtons.Select(b => _Buttons[b].Rect).OrderBy(r => r.Y).ThenBy(r => r.X).ToArray();
            _PauseIconOffsets = new SRectF[_PauseButtons.Length];
            for (var i = 0; i < _PauseButtons.Length; i++)
            {
                var button = _Buttons[_PauseButtons[i]].Rect;
                var icon = _Statics[_PauseIcons[i]].Rect;
                _PauseIconOffsets[i] = new SRectF(icon.X - button.X, icon.Y - button.Y, icon.W, icon.H, icon.Z);
            }

            _PauseTimeLineW = _Statics[_StaticPauseTimeLineProgress].W;
            _PauseVocalsIconOffset = _Statics[_StaticPauseVocalsIcon].X - _Texts[_TextPauseVocalsVolume].Rect.X;

            //Automatically find statics and texts with pause prefix
            foreach (var s in _Statics.Where(s => s.ThemeLoaded && s.GetThemeName().StartsWith("StaticPause")))
            {
                _StaticsPause.Add(s.GetThemeName());
            }

            foreach (var t in _Texts.Where(s => s.ThemeLoaded && s.GetThemeName().StartsWith("TextPause")))
            {
                _TextsPause.Add(t.GetThemeName());
            }

            foreach (var t in _SelectSlides.Where(s => s.ThemeLoaded && s.GetThemeName().StartsWith("SelectSlidePause")))
            {
                _SelectSlidesPause.Add(t.GetThemeName());
            }
        }

        public override bool HandleInput(SKeyEvent keyEvent)
        {
            base.HandleInput(keyEvent);

            if (!keyEvent.KeyPressed)
            {
                switch (keyEvent.Key)
                {
                    case Keys.Escape:
                        _TogglePause();
                        if (_Pause)
                        {
                            _SelectElement(_Buttons[_ButtonContinue]);
                        }

                        break;

                    case Keys.P:
                        _TogglePause();
                        if (_Pause)
                        {
                            _SelectElement(_Buttons[_ButtonContinue]);
                        }

                        break;

                    case Keys.T:
                        var mode = (int)CConfig.Config.Game.TimerMode;

                        mode++;
                        if (mode > Enum.GetNames(typeof(ETimerMode)).Length - 1)
                        {
                            mode = 0;
                        }

                        CConfig.Config.Game.TimerMode = (ETimerMode)mode;
                        CConfig.SaveConfig();
                        break;

                    case Keys.I:
                        mode = (int)CConfig.Config.Theme.PlayerInfo;

                        mode++;
                        if (mode > Enum.GetNames(typeof(EPlayerInfo)).Length - 1)
                        {
                            mode = 0;
                        }

                        CConfig.Config.Theme.PlayerInfo = (EPlayerInfo)mode;
                        CConfig.SaveConfig();
                        _SetVisibility();
                        break;

                    case Keys.S:
                        if (keyEvent.ModCtrl)
                        {
                            if (CGame.NumRounds > CGame.RoundNr)
                            {
                                _NextSong();
                            }
                            else
                            {
                                _ShowInfoText(CBase.Language.Translate("TR_SCREENSING_NOMORESONGS"));
                            }
                        }

                        break;
                    case Keys.W:
                        if (CWebcam.IsDeviceAvailable())
                        {
                            _Webcam = !CWebcam.IsCapturing();
                            if (_Webcam)
                            {
                                CWebcam.Start();
                            }
                            else
                            {
                                CWebcam.Stop();
                            }
                        }
                        else
                        {
                            _ShowInfoText(CBase.Language.Translate("TR_SCREENSING_NOWEBCAM"));
                        }

                        break;
                    case Keys.Enter:
                        if (_Pause)
                        {
                            if (_Buttons[_ButtonContinue].Selected)
                            {
                                _SetPause(false);
                            }

                            if (_Buttons[_ButtonCancel].Selected)
                            {
                                _Stop();
                            }

                            if (_Buttons[_ButtonRestartGame].Selected)
                            {
                                _RestartGame();
                                _SetPause(false);
                            }

                            if (_Buttons[_ButtonRestartRound].Selected)
                            {
                                _RestartRound();
                                _SetPause(false);
                            }

                            if (_Buttons[_ButtonSkip].Selected)
                            {
                                _NextSong();
                                _SetPause(false);
                            }
                        }

                        break;

                    case Keys.V:
                        if (_VideoAspect == EAspect.Zoom2)
                        {
                            _VideoAspect = EAspect.Crop;
                        }
                        else
                        {
                            _VideoAspect++;
                        }

                        var song = CGame.GetSong();
                        song.VideoAspect = _VideoAspect;

                        _ShowInfoText(CBase.Language.Translate("TR_SCREENSING_ASPECTRATIO").Replace("%a", _VideoAspect.ToString()));

                        if (CConfig.Config.Debug.SaveModifiedSongs == EOffOn.TR_CONFIG_ON)
                        {
                            song.Save();
                        }

                        break;

                    // Restart Song and reload song from disk (not in party modes with multiple rounds)
                    case Keys.R:
                        if (keyEvent.Mod == EModifier.Ctrl && _Pause && CGame.NumRounds == 1)
                        {
                            _RestartGame();
                            _SetPause(false);
                        }

                        break;

                    // Restart Song and reload song from disk (not in party modes with multiple rounds)
                    case Keys.F5:
                        if (_Pause && CGame.NumRounds == 1)
                        {
                            _RestartGame();
                            _SetPause(false);
                        }

                        break;

                    // Skip 10/30 seconds
                    case Keys.Right:
                        if ((keyEvent.Mod == EModifier.Shift || keyEvent.Mod == EModifier.Ctrl) && !_Pause && !_Sso.Selection.PartyMode)
                        {
                            if (_TimerSongText.IsRunning)
                            {
                                _TimerSongText.Stop();
                            }

                            var newTime = _CurrentTime + (keyEvent.Mod == EModifier.Shift ? 10f : 30f);
                            if (CSound.GetLength(_CurrentStream) < newTime)
                            {
                                newTime = CSound.GetLength(_CurrentStream) - 1f;
                            }

                            CSound.SetPosition(_CurrentStream, newTime);

                            if (CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS)
                            {
                                CSound.SetPosition(_CurrentStreamVocals, newTime);
                            }

                            _ShowInfoText(CBase.Language.Translate("TR_SCREENSING_SKIPPEDSECONDS").Replace("%s", keyEvent.Mod == EModifier.Shift ? "10" : "30"));
                        }

                        break;
                }
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            base.HandleMouse(mouseEvent);

            if (mouseEvent.RB)
            {
                _TogglePause();
                if (_Pause)
                {
                    _SelectElement(_Buttons[_ButtonContinue]);
                }
            }

            if (mouseEvent.LB && _IsMouseOverCurSelection(mouseEvent) && _Pause)
            {
                if (_Buttons[_ButtonContinue].Selected)
                {
                    _SetPause(false);
                }

                if (_Buttons[_ButtonCancel].Selected)
                {
                    _Stop();
                }

                if (_Buttons[_ButtonRestartGame].Selected)
                {
                    _RestartGame();
                    _SetPause(false);
                }

                if (_Buttons[_ButtonRestartRound].Selected)
                {
                    _RestartRound();
                    _SetPause(false);
                }

                if (_Buttons[_ButtonSkip].Selected)
                {
                    _NextSong();
                    _SetPause(false);
                }
            }

            return true;
        }

        #region screen-handling
        public override void OnShow()
        {
            base.OnShow();
            CLoudness.Paused = true;

            _InitiatePlayerStatics();
            _InitiatePlayerStrings();
            _InitiateProgressBars();
            _InitiateRatingPopups();
            if (_StaticsExtra == null)
            {
                _CreateExtraStatics();
            }

            if (_TextsExtra == null)
            {
                _CreateExtraTexts();
            }

            _FadeOut = false;

            _CurrentVideo = null;
            _CurrentWebcamFrameTexture = null;
            _CurrentBeat = -100;
            _CurrentTime = 0f;
            _FinishTime = 0f;
            _Length = -1f;
            _TimeToFirstNote = 0f;
            _TimeToFirstNoteDuet = 0f;
            _StartDelayed = false;
            _TimerStartCountdown.Reset();
            _TimerMedleyCountdown.Reset();
            _CountdownProgress = -1f;
            _PrepareCountdownFont();
            _SetPause(false);
            _TimerPauseAnimation.Reset();

            _TimeRects.Clear();
            try
            {
                _Sso = CParty.GetSongSelectionOptions();
            }
            catch (ArgumentException)
            {
                // Workaround to assume party mode here (TicTacToe party mode throw the ArgumentException) / Stefan1200
                _Sso.Selection.PartyMode = true;
            }

            _SingNotes[_SingBars].Init(0);
            _AssignPlayerElements();

            foreach (var lyric in _Lyrics)
            {
                lyric.LyricStyle = CConfig.Config.Theme.LyricStyle;
            }

            for (var p = 0; p < CGame.NumPlayers; p++)
            {
                _Statics[_PlayerStaticAvatar[p]].Aspect = EAspect.Crop;
                _Texts[_PlayerTextScore[p]].Color = new SColorF(CBase.Themes.GetPlayerColor(p + 1), _Texts[_PlayerTextScore[p]].Color.A);
                _ScoreTextHeight[p] = _Texts[_PlayerTextScore[p]].Font.Height;
                _ScoreTextY[p] = _Texts[_PlayerTextScore[p]].Y;
            }

            _SetVisibility();

            _UpdateAvatars();
            _UpdateNames();

            _CloseSong();
        }

        public override void OnShowFinish()
        {
            base.OnShowFinish();

            CGame.Start();
            _NextSong();
        }

        public override void OnClose()
        {
            base.OnClose();
            _CloseSong();
            if (_Webcam)
            {
                CWebcam.Stop();
            }

            CBackgroundMusic.Disabled = false;
            CLoudness.Paused = false;
        }
        #endregion

        #region update game
        public override bool UpdateGame()
        {
            var finish = false;
            if (CSound.IsPlaying(_CurrentStream) || CSound.IsPaused(_CurrentStream))
            {
                _CurrentTime = CSound.GetPosition(_CurrentStream);

                if (_FinishTime > 0.001 && _CurrentTime >= _FinishTime)
                {
                    finish = true;
                }
            }
            else
            {
                finish = true;
            }

            if (finish && !_FadeOut && !_StartDelayed)
            {
                _NextSong();
            }

            _UpdateSongText();
            _UpdateDuetNames();

            if (_FadeOut)
            {
                return true;
            }

            if (_StartDelayed)
            {
                _UpdateStartCountdown();
                _UpdateRatingPopups();
                return true;
            }

            if (CGame.GameMode == EGameMode.TR_GAMEMODE_MEDLEY)
            {
                _UpdateMedleyCountdown();
            }

            _UpdateTimeLine();

            CGame.UpdatePoints(_CurrentTime);
            _UpdateRatingBars();
            _UpdateRatingPopups();
            _UpdateLyrics();

            var alpha = _CalcFadingAlpha();
            if (alpha != null)
            {
                _Lyrics[_LyricMain].Alpha = alpha[0];
                _Lyrics[_LyricSub].Alpha = alpha[1];

                _Lyrics[_LyricMainTop].Alpha = alpha[0];
                _Lyrics[_LyricSubTop].Alpha = alpha[1];

                _Statics[_StaticLyrics].Alpha = alpha[0];
                _Statics[_StaticLyricsTop].Alpha = alpha[0];

                _Statics[_StaticLyricHelper].Alpha = alpha[0];
                _Statics[_StaticLyricHelperTop].Alpha = alpha[0];

                for (var p = 0; p < CGame.NumPlayers; p++)
                {
                    _SingNotes[_SingBars].PlayerNotes[p].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                    if (CConfig.Config.Theme.FadePlayerInfo == EFadePlayerInfo.TR_CONFIG_FADEPLAYERINFO_INFO ||
                        CConfig.Config.Theme.FadePlayerInfo == EFadePlayerInfo.TR_CONFIG_FADEPLAYERINFO_ALL)
                    {
                        _Statics[_PlayerStaticAvatar[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                        _Texts[_PlayerTextName[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                    }

                    if (CConfig.Config.Theme.FadePlayerInfo == EFadePlayerInfo.TR_CONFIG_FADEPLAYERINFO_ALL)
                    {
                        _Statics[_PlayerStaticScore[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                        _Statics[_PlayerStaticAvatar[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                        _Texts[_PlayerTextName[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                        _Texts[_PlayerTextScore[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                        _ProgressBars[_PlayerProgressBarRating[p]].Alpha = alpha[CGame.Players[p].VoiceNr * 2];
                        _RatingPopups[_PlayerRatingPopup[p]].Alpha *= alpha[CGame.Players[p].VoiceNr * 2];
                    }
                }

                if (alpha.Length > 2)
                {
                    _Lyrics[_LyricMainDuet].Alpha = alpha[2];
                    _Lyrics[_LyricSubDuet].Alpha = alpha[3];

                    _Statics[_StaticLyricsDuet].Alpha = alpha[2];
                    _Statics[_StaticLyricHelperDuet].Alpha = alpha[2];
                }
            }


            for (var p = 0; p < CGame.NumPlayers; p++)
            {
                _UpdateScoreText(p);
            }

            if (_CurrentVideo != null && !_FadeOut && CConfig.Config.Video.VideosInSongs == EOffOn.TR_CONFIG_ON)
            {
                CVideo.GetFrame(_CurrentVideo, _CurrentTime);
            }

            if (_Webcam)
            {
                CWebcam.GetFrame(ref _CurrentWebcamFrameTexture);
            }

            return true;
        }

        private void _UpdateLyrics()
        {
            if (_FadeOut)
            {
                return;
            }

            var song = CGame.GetSong();

            if (song == null)
            {
                return;
            }

            _CurrentBeat = CGame.CurrentBeat;
            _Lyrics[_LyricSub].Update(-100);
            _Lyrics[_LyricMain].Update(CGame.CurrentBeatF);

            _Lyrics[_LyricSubDuet].Update(-100);
            _Lyrics[_LyricMainDuet].Update(CGame.CurrentBeatF);

            _Lyrics[_LyricSubTop].Update(-100);
            _Lyrics[_LyricMainTop].Update(CGame.CurrentBeatF);

            for (var i = 0; i < song.Notes.VoiceCount; i++)
            {
                if (i > 1)
                {
                    break; // for later
                }

                var voice = song.Notes.GetVoice(i);
                var lines = voice.Lines;

                // find current line
                var nr = _FindCurrentLine(voice, lines, song);

                if (nr != -1)
                {
                    for (var j = 0; j < CGame.NumPlayers; j++)
                    {
                        if (CGame.Players[j].VoiceNr == i)
                        {
                            _SingNotes[_SingBars].PlayerNotes[j].SetLine(nr);
                        }
                    }

                    if (i == 0)
                    {
                        _Lyrics[_LyricMain].SetLine(lines[nr]);
                        _Lyrics[_LyricMainTop].SetLine(lines[nr]);
                        _TimeToFirstNote = CGame.GetTimeFromBeats(lines[nr].FirstNoteBeat - lines[nr].StartBeat, song.Bpm);
                        _RemainingTimeToFirstNote = CGame.GetTimeFromBeats(lines[nr].FirstNoteBeat - CGame.GetBeatFromTime(_CurrentTime, song.Bpm, song.Gap), song.Bpm);

                        if (lines.Length >= nr + 2)
                        {
                            _Lyrics[_LyricSub].SetLine(lines[nr + 1]);
                            _Lyrics[_LyricSubTop].SetLine(lines[nr + 1]);
                        }
                        else
                        {
                            _Lyrics[_LyricSub].Clear();
                            _Lyrics[_LyricSubTop].Clear();
                        }
                    }

                    if (i == 1 && song.IsDuet)
                    {
                        _Lyrics[_LyricMainDuet].SetLine(lines[nr]);
                        _TimeToFirstNoteDuet = CGame.GetTimeFromBeats(lines[nr].FirstNoteBeat - lines[nr].StartBeat, song.Bpm);
                        _RemainingTimeToFirstNoteDuet = CGame.GetTimeFromBeats(lines[nr].FirstNoteBeat - CGame.GetBeatFromTime(_CurrentTime, song.Bpm, song.Gap), song.Bpm);

                        if (lines.Length >= nr + 2)
                        {
                            _Lyrics[_LyricSubDuet].SetLine(lines[nr + 1]);
                        }
                        else
                        {
                            _Lyrics[_LyricSubDuet].Clear();
                        }
                    }
                }
                else
                {
                    if (i == 0)
                    {
                        _Lyrics[_LyricMain].Clear();
                        _Lyrics[_LyricSub].Clear();
                        _Lyrics[_LyricMainTop].Clear();
                        _Lyrics[_LyricSubTop].Clear();
                        _TimeToFirstNote = 0f;
                    }

                    if (i == 1 && song.IsDuet)
                    {
                        _Lyrics[_LyricMainDuet].Clear();
                        _Lyrics[_LyricSubDuet].Clear();
                        _TimeToFirstNoteDuet = 0f;
                    }
                }
            }
        }

        private void _UpdateMedleyCountdown()
        {
            var song = CGame.GetSong();
            if (song == null)
            {
                return;
            }

            var timeToFirstMedleyNote = CGame.GetTimeFromBeats(song.Medley.StartBeat, song.Bpm) + song.Gap;
            var countdownActive = _CurrentTime < timeToFirstMedleyNote;
            foreach (var notes in _SingNotes[_SingBars].PlayerNotes)
            {
                notes.ToneHelperVisible = !countdownActive;
            }

            if (countdownActive)
            {
                _SetCountdown(_GetSmoothedMedleyCountdown(timeToFirstMedleyNote - _CurrentTime));
            }
            else
            {
                _TimerMedleyCountdown.Reset();
                _SetCountdown(0f);
            }
        }

        private float _GetSmoothedMedleyCountdown(float remaining)
        {
            if (_Pause)
            {
                _TimerMedleyCountdown.Reset();
                return remaining;
            }

            var predicted = _MedleyCountdownStart - _TimerMedleyCountdown.ElapsedMilliseconds / 1000f;
            if (!_TimerMedleyCountdown.IsRunning || Math.Abs(predicted - remaining) > 0.1f)
            {
                _MedleyCountdownStart = remaining;
                _TimerMedleyCountdown.Restart();
                return remaining;
            }

            return predicted;
        }

        private float _GetCountdownHeight()
        {
            return Math.Min(_Statics[_StaticCountdownRing].Rect.W, _Statics[_StaticCountdownRing].Rect.H) * 0.62f;
        }

        private void _PrepareCountdownFont()
        {
            var text = _Texts[_TextMedleyCountdown];
            text.Text = "0123456789";
            text.Font.Height = _GetCountdownHeight() * 1.2f;
            CFonts.GetTextBounds(text);
            text.Text = string.Empty;
            text.Visible = false;
        }

        private void _SetCountdown(float remaining)
        {
            var text = _Texts[_TextMedleyCountdown];
            if (remaining <= 0f)
            {
                text.Visible = false;
                _CountdownProgress = -1f;
                return;
            }

            var fullSeconds = (float)Math.Ceiling(remaining);
            var phase = fullSeconds - remaining;
            var scale = 0.6f + 0.4f * CHelper.EaseOutBack(Math.Min(1f, phase / 0.35f));
            var alpha = 1f;
            if (phase > 0.75f)
            {
                var fade = (phase - 0.75f) / 0.25f;
                alpha = 1f - fade;
                scale += fade * 0.2f;
            }

            text.Visible = true;
            text.Text = fullSeconds.ToString("0");
            text.Font.Height = _GetCountdownHeight() * scale;
            text.Alpha = alpha;

            var ring = _Statics[_StaticCountdownRing].Rect;
            var textBounds = CFonts.GetTextBounds(text);
            text.X = ring.X + ring.W / 2f - textBounds.Width / 2f;
            text.Y = ring.Y + ring.H / 2f - textBounds.Height / 2f;

            _CountdownProgress = 1f - phase;
        }

        private void _DrawCountdownRing()
        {
            var ring = _Statics[_StaticCountdownRing];
            if (!_Texts[_TextMedleyCountdown].Visible || _CountdownProgress <= 0f || ring.Texture == null)
            {
                return;
            }

            var rect = ring.Rect;
            var radius = Math.Min(rect.W, rect.H) / 2f;
            var dotSize = radius * 0.05f;
            var centerX = rect.X + rect.W / 2f;
            var centerY = rect.Y + rect.H / 2f;
            var dots = _CountdownRingDots * _CountdownProgress;

            for (var i = 0; i < _CountdownRingDots && i < dots; i++)
            {
                var angle = (i + 0.5f) / _CountdownRingDots * 2f * (float)Math.PI;
                var x = centerX + radius * (float)Math.Sin(angle) - dotSize / 2f;
                var y = centerY - radius * (float)Math.Cos(angle) - dotSize / 2f;
                var color = new SColorF(ring.Color.R, ring.Color.G, ring.Color.B, ring.Color.A * Math.Min(1f, dots - i));
                CDraw.DrawTexture(ring.Texture, new SRectF(x, y, dotSize, dotSize, rect.Z), color);
            }
        }

        private void _UpdateStartCountdown()
        {
            if (!_StartDelayed)
            {
                return;
            }

            var elapsed = _TimerStartCountdown.ElapsedMilliseconds / 1000f;
            if (_WaitForLoudness)
            {
                if (!_Pause && (elapsed >= _MaxLoudnessWaitSeconds || !CLoudness.IsPending(CGame.GetSong())))
                {
                    _TimerStartCountdown.Reset();
                    _WaitForLoudness = false;

                    _StartSongNow();
                    _StartDelayed = false;
                }

                return;
            }

            var remaining = _StartCountdownSeconds - elapsed;

            if (remaining > 0f)
            {
                _SetCountdown(remaining);
            }
            else
            {
                _SetCountdown(0f);
                _Texts[_TextMedleyCountdown].Text = string.Empty;
                _TimerStartCountdown.Reset();

                _StartSongNow();
                _StartDelayed = false;
            }
        }

        private void _UpdateSongText()
        {
            if (_TimerSongText.IsRunning)
            {
                var t = _TimerSongText.ElapsedMilliseconds / 1000f;
                if (t < _TimeShowSongTextTotal)
                {
                    _Statics[_StaticSongText].Visible = true;
                    _Texts[_TextSongName].Visible = true;

                    if (t < _TimeShowSongTextTotal - 3f)
                    {
                        _Statics[_StaticSongText].Color.A = 1f;
                        _Texts[_TextSongName].Color.A = 1f;
                    }
                    else
                    {
                        _Statics[_StaticSongText].Color.A = (_TimeShowSongTextTotal - t) / 3f;
                        _Texts[_TextSongName].Color.A = (_TimeShowSongTextTotal - t) / 3f;
                    }
                }
                else
                {
                    _Statics[_StaticSongText].Visible = false;
                    _Texts[_TextSongName].Visible = false;
                    _TimerSongText.Stop();
                }
            }
            else
            {
                _Statics[_StaticSongText].Visible = false;
                _Texts[_TextSongName].Visible = false;
            }
        }

        private void _UpdateDuetNames(CText textName, Stopwatch timer, CLyric lyric)
        {
            if (timer.IsRunning)
            {
                var t = timer.ElapsedMilliseconds / 1000f;
                if (t < 10f)
                {
                    textName.Visible = true;

                    if (t < 3f)
                    {
                        textName.Color.A = t / 3f;
                    }
                    else if (t < 7f)
                    {
                        textName.Color.A = 1f;
                    }
                    else
                    {
                        textName.Color.A = (10f - t) / 3f;
                    }
                }
                else
                {
                    textName.Visible = false;
                    timer.Stop();
                }
            }
            else if (!timer.IsRunning && timer.ElapsedMilliseconds == 0 && lyric.Alpha > 0 && CGame.GetSong().IsDuet)
            {
                timer.Start();
            }
            else
            {
                textName.Visible = false;
            }
        }

        private void _UpdateDuetNames()
        {
            if (CGame.GetSong() == null)
            {
                return;
            }

            //Timer for first duet-part
            _UpdateDuetNames(_Texts[_TextDuetName1], _TimerDuetText1, _Lyrics[_LyricMainTop]);
            //Timer for second duet-part
            _UpdateDuetNames(_Texts[_TextDuetName2], _TimerDuetText2, _Lyrics[_LyricMainDuet]);
        }

        private void _UpdateTimeLine()
        {
            var song = CGame.GetSong();

            if (song == null)
            {
                return;
            }

            var totalTime = CSound.GetLength(_CurrentStream);
            if (Math.Abs(song.End) > 0.001)
            {
                totalTime = song.End;
            }

            var remainingTime = totalTime - _CurrentTime;
            totalTime -= song.Start;
            var currentTime = _CurrentTime - song.Start;

            if (_Length < 0 && totalTime > 0)
            {
                _PrepareTimeLine();
            }

            if (totalTime <= 0f)
            {
                return;
            }

            switch (CConfig.Config.Game.TimerMode)
            {
                case ETimerMode.TR_CONFIG_TIMERMODE_CURRENT:
                    var min = (int)Math.Floor(currentTime / 60f);
                    var sec = (int)(currentTime - min * 60f);
                    _Texts[_TextTime].Text = min.ToString("00") + ":" + sec.ToString("00");
                    break;

                case ETimerMode.TR_CONFIG_TIMERMODE_REMAINING:
                    min = (int)Math.Floor(remainingTime / 60f);
                    sec = (int)(remainingTime - min * 60f);
                    _Texts[_TextTime].Text = "-" + min.ToString("00") + ":" + sec.ToString("00");
                    break;

                case ETimerMode.TR_CONFIG_TIMERMODE_TOTAL:
                    min = (int)Math.Floor(totalTime / 60f);
                    sec = (int)(totalTime - min * 60f);
                    _Texts[_TextTime].Text = "#" + min.ToString("00") + ":" + sec.ToString("00");
                    break;
            }


            switch (CConfig.Config.Theme.TimerLook)
            {
                case ETimerLook.TR_CONFIG_TIMERLOOK_NORMAL:
                    _TimeLineRect.W = _Statics[_StaticTimeLine].Rect.W * (currentTime / totalTime);
                    break;

                case ETimerLook.TR_CONFIG_TIMERLOOK_EXPANDED:
                    var stat = _Statics[_StaticTimeLine];
                    var currentBeat = CGame.CurrentBeat;
                    for (var i = 0; i < _TimeRects.Count; i++)
                    {
                        if (currentBeat >= _TimeRects[i].StartBeat && currentBeat <= _TimeRects[i].EndBeat)
                        {
                            _TimeRects[i].Rect.Texture = _Statics[_StaticTimeLineExpandedHighlighted].Texture;
                            _TimeRects[i].Rect.Color = _Statics[_StaticTimeLineExpandedHighlighted].Color;
                        }
                        else
                        {
                            _TimeRects[i].Rect.Texture = _Statics[_StaticTimeLineExpandedNormal].Texture;
                            _TimeRects[i].Rect.Color = _Statics[_StaticTimeLineExpandedNormal].Color;
                        }
                    }

                    _Statics[_StaticTimePointer].X = stat.X + stat.W * (currentTime / totalTime);
                    break;
            }
        }

        private void _UpdateRatingBars()
        {
            for (var i = 0; i < CGame.NumPlayers; i++)
            {
                _ProgressBars[_PlayerProgressBarRating[i]].Progress = (float)CGame.Players[i].Rating;
            }
        }

        private void _UpdateScoreText(int player)
        {
            var fmtString = CGame.Players[player].Points < 10000 ? "0000" : "00000";
            var text = _Texts[_PlayerTextScore[player]];
            text.Text = CGame.Players[player].Points.ToString(fmtString);

            var scale = 1f;
            var timeSinceLastLine = _CurrentTime - CGame.Players[player].TimeLastLineChange;
            if (timeSinceLastLine >= 0f && timeSinceLastLine < 0.5f)
            {
                scale = 1f + 0.05f * (float)Math.Sin(Math.PI * timeSinceLastLine / 0.5f);
            }

            text.Font.Height = _ScoreTextHeight[player] * scale;
            text.Y = _ScoreTextY[player] - _ScoreTextHeight[player] * (scale - 1f) / 2f;
        }

        private void _UpdateRatingPopups()
        {
            for (var i = 0; i < CGame.NumPlayers; i++)
            {
                var fadeInTime = 0.25f;
                var fadeOutTime = 0.5f;
                var showTime = 0.9f;
                var popup = _RatingPopups[_PlayerRatingPopup[i]];
                var timeSinceLastLine = Math.Abs(_CurrentTime - CGame.Players[i].TimeLastLineChange);
                if (timeSinceLastLine < fadeInTime)
                {
                    var progress = timeSinceLastLine / fadeInTime;
                    popup.Alpha = Math.Min(1f, timeSinceLastLine / 0.12f);
                    popup.Scale = 0.6f + 0.4f * CHelper.EaseOutBack(progress);
                    popup.OffsetY = (1f - CHelper.EaseOutCubic(progress)) * popup.Rect.H * 0.5f;
                }
                else if (timeSinceLastLine < showTime)
                {
                    popup.Alpha = 1;
                    popup.Scale = 1;
                    popup.OffsetY = 0;
                }
                else if (timeSinceLastLine < showTime + fadeOutTime)
                {
                    var progress = (timeSinceLastLine - showTime) / fadeOutTime;
                    popup.Alpha = 1 - progress;
                    popup.Scale = 1;
                    popup.OffsetY = -CHelper.EaseOutCubic(progress) * popup.Rect.H * 0.5f;
                }
                else
                {
                    popup.Alpha = 0;
                    popup.Scale = 1;
                    popup.OffsetY = 0;
                }

                switch (CGame.Players[i].RatingLastLine)
                {
                    case 1:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_1";
                        break;
                    case double rating when rating > 0.90:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_2";
                        break;
                    case double rating when rating > 0.75:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_3";
                        break;
                    case double rating when rating > 0.60:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_4";
                        break;
                    case double rating when rating > 0.45:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_5";
                        break;
                    case double rating when rating > 0.30:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_6";
                        break;
                    case double rating when rating >= 0.15:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_7";
                        break;
                    case double rating when rating < 0.15:
                        _RatingPopups[_PlayerRatingPopup[i]].Text.Text = "TR_SCREENSING_RATING_8";
                        break;
                }

                _RatingPopups[_PlayerRatingPopup[i]].Color = new SColorF(CBase.Themes.GetPlayerColor(i + 1), 1);
            }
        }
        #endregion

        #region drawing
        public override void Draw()
        {
            if (_Active)
            {
                CTextureRef background;
                var aspect = EAspect.Crop;
                if (_CurrentVideo != null && CConfig.Config.Video.VideosInSongs == EOffOn.TR_CONFIG_ON && !_Webcam)
                {
                    background = _CurrentVideo.Texture;
                }
                else if (_Webcam)
                {
                    background = _CurrentWebcamFrameTexture;
                }
                else
                {
                    background = _Background;
                }

                if (background != null)
                {
                    var bounds = CSettings.RenderRect;

                    if (_VideoAspect == EAspect.Automatic)
                    {
                        _VideoAspect = background.OrigAspect <= 1.5 || background.OrigAspect >= 1.9 ? EAspect.LetterBox : EAspect.Crop;
                    }

                    aspect = _VideoAspect;

                    var rect = CHelper.FitInBounds(bounds, background.OrigAspect, aspect);
                    CDraw.DrawTexture(background, rect, background.Color, bounds);
                }
                else if (_SlideShow != null)
                {
                    _SlideShow.Draw();
                }
            }

            if (_Pause)
            {
                _UpdatePauseIconColors();
            }

            var pauseAnimation = _GetPauseAnimation(out var pauseAlpha, out var pauseScale);
            if (pauseAnimation)
            {
                _SetPauseAnimationVisibility(false);
            }

            base.Draw();

            if (pauseAnimation)
            {
                _SetPauseAnimationVisibility(true);
                CDraw.PushTransform(1f, 0f, 0f, 0f, pauseAlpha);
                _PauseAnimationBackgrounds.ForEach(element => element.Draw());
                CDraw.PushTransform(pauseScale, CSettings.RenderW / 2f, CSettings.RenderH / 2f, 0f, 1f);
                _PauseAnimationElements.ForEach(element => element.Draw());
                CDraw.PopTransform();
                CDraw.PopTransform();
                _SetPauseAnimationVisibility(_PauseAnimationOpening);
            }

            switch (CConfig.Config.Theme.TimerLook)
            {
                case ETimerLook.TR_CONFIG_TIMERLOOK_NORMAL:
                    CDraw.DrawTexture(_Statics[_StaticTimeLine].Texture, _Statics[_StaticTimeLine].Rect, new SColorF(1, 1, 1, 1), _TimeLineRect);
                    break;
                case ETimerLook.TR_CONFIG_TIMERLOOK_EXPANDED:
                    for (var i = 0; i < _TimeRects.Count; i++)
                    {
                        CDraw.DrawTexture(_TimeRects[i].Rect.Texture, _Statics[_StaticTimeLine].Rect, _TimeRects[i].Rect.Color, _TimeRects[i].Rect.Rect);
                    }

                    break;
            }

            _DrawLyricHelper();
            _DrawCountdownRing();
        }

        private void _DrawLyricHelper()
        {
            if (_FadeOut)
            {
                return;
            }

            if (!CSound.IsPlaying(_CurrentStream) && !CSound.IsPaused(_CurrentStream))
            {
                return;
            }

            var song = CGame.GetSong();

            if (song == null)
            {
                return;
            }

            var alpha = (float)((Math.Cos(_CurrentTime * Math.PI * 2) + 1) / 2.0) / 2f + 0.5f;

            if (_TimeToFirstNote > CSettings.LyricHelperMinTime && _RemainingTimeToFirstNote > 0f && _RemainingTimeToFirstNote < CSettings.LyricHelperEnableTime)
            {
                var time = _RemainingTimeToFirstNote;
                var totaltime = CSettings.LyricHelperMoveTime;

                if (totaltime > _TimeToFirstNote)
                {
                    totaltime = _TimeToFirstNote;
                }

                if (time > totaltime)
                {
                    time = totaltime;
                }

                if (_Statics[_StaticLyrics].Visible)
                {
                    var rect = _Statics[_StaticLyricHelper].Rect;
                    var color = new SColorF(
                        _Statics[_StaticLyricHelper].Color.R,
                        _Statics[_StaticLyricHelper].Color.G,
                        _Statics[_StaticLyricHelper].Color.B,
                        _Statics[_StaticLyricHelper].Color.A * _Statics[_StaticLyricHelper].Alpha * alpha);

                    var distance = _Lyrics[_LyricMain].GetCurrentLyricPosX() - rect.X - rect.W;
                    CDraw.DrawTexture(_Statics[_StaticLyricHelper].Texture,
                        new SRectF(rect.X + distance * (1f - time / totaltime), rect.Y, rect.W, rect.H, rect.Z), color);
                }

                if (_Statics[_StaticLyricsTop].Visible)
                {
                    var rect = _Statics[_StaticLyricHelperTop].Rect;
                    var color = new SColorF(
                        _Statics[_StaticLyricHelperTop].Color.R,
                        _Statics[_StaticLyricHelperTop].Color.G,
                        _Statics[_StaticLyricHelperTop].Color.B,
                        _Statics[_StaticLyricHelperTop].Color.A * _Statics[_StaticLyricHelperTop].Alpha * alpha);

                    var distance = _Lyrics[_LyricMainTop].GetCurrentLyricPosX() - rect.X - rect.W;
                    CDraw.DrawTexture(_Statics[_StaticLyricHelperTop].Texture,
                        new SRectF(rect.X + distance * (1f - time / totaltime), rect.Y, rect.W, rect.H, rect.Z), color);
                }
            }

            if (song.IsDuet)
            {
                if (_TimeToFirstNoteDuet > CSettings.LyricHelperMinTime && _RemainingTimeToFirstNoteDuet > 0f && _RemainingTimeToFirstNoteDuet < CSettings.LyricHelperEnableTime)
                {
                    var time = _RemainingTimeToFirstNoteDuet;
                    var totaltime = CSettings.LyricHelperMoveTime;

                    if (totaltime > _TimeToFirstNoteDuet)
                    {
                        totaltime = _TimeToFirstNoteDuet;
                    }

                    if (time > totaltime)
                    {
                        time = totaltime;
                    }

                    var rect = _Statics[_StaticLyricHelperDuet].Rect;

                    var color = new SColorF(
                        _Statics[_StaticLyricHelperDuet].Color.R,
                        _Statics[_StaticLyricHelperDuet].Color.G,
                        _Statics[_StaticLyricHelperDuet].Color.B,
                        _Statics[_StaticLyricHelperDuet].Color.A * _Statics[_StaticLyricHelperDuet].Alpha * alpha);

                    var distance = _Lyrics[_LyricMainDuet].GetCurrentLyricPosX() - rect.X - rect.W;
                    CDraw.DrawTexture(_Statics[_StaticLyricHelperDuet].Texture,
                        new SRectF(rect.X + distance * (1f - time / totaltime), rect.Y, rect.W, rect.H, rect.Z),
                        color);
                }
            }
        }
        #endregion

        #region game-handling
        /// <summary>
        /// Start recording and playing current loaded song.
        /// </summary>
        private void _StartSong()
        {
            var song = CGame.GetSong();
            if (song == null)
            {
                return;
            }

            var useStartCountdown = CGame.GameMode != EGameMode.TR_GAMEMODE_MEDLEY && song.Gap <= 2f;

            if (useStartCountdown)
            {
                _StartDelayed = true;
                _TimerStartCountdown.Reset();
                _TimerStartCountdown.Start();

                _Texts[_TextMedleyCountdown].Text = string.Empty;
                _Texts[_TextMedleyCountdown].Visible = true;
                _SetPlayerInfoAlpha(0f);
                return;
            }

            // Wait a moment for the loudness of the song, its volume can't be changed anymore while singing.
            // The start countdown takes longer than the maximum time, so it doesn't need this
            if (CLoudness.IsPending(song))
            {
                _StartDelayed = true;
                _WaitForLoudness = true;
                _TimerStartCountdown.Restart();
                _SetCountdown(0f);
                return;
            }

            _StartSongNow();
        }

        private void _SetPlayerInfoAlpha(float alpha)
        {
            for (var p = 0; p < CGame.NumPlayers; p++)
            {
                _Statics[_PlayerStaticAvatar[p]].Alpha = alpha;
                _Statics[_PlayerStaticScore[p]].Alpha = alpha;
                _Texts[_PlayerTextName[p]].Alpha = alpha;
                _Texts[_PlayerTextScore[p]].Alpha = alpha;
                _ProgressBars[_PlayerProgressBarRating[p]].Alpha = alpha;
            }
        }

        private void _StartSongNow()
        {
            _SetPlayerInfoAlpha(1f);
            _PrepareTimeLine();
            // The loudness may have been measured after the streams were loaded
            CSound.UpdateGain(_CurrentStream);
            CSound.UpdateGain(_CurrentStreamVocals);
            CSound.Play(_CurrentStream);

            if (CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS)
            {
                CSound.Play(_CurrentStreamVocals);
            }

            CRecord.Start();
            if (_Webcam)
            {
                CWebcam.Start();
            }
        }

        /// <summary>
        /// Stop singing and skip all possible unsung songs.
        /// </summary>
        private void _Stop()
        {
            _CloseSong();

            //Need this to set other songs to points-var
            while (!CGame.IsFinished())
            {
                CGame.NextRound();
                CGame.ResetPlayer();
            }

            _FinishedSinging();
        }

        /// <summary>
        /// Singing is finished, stop webcam and call PartyMode method.
        /// </summary>
        private void _FinishedSinging()
        {
            _FadeOut = true;
            CParty.FinishedSinging();

            if (_Webcam)
            {
                CWebcam.Stop();
            }
        }

        /// <summary>
        /// Restart current round: Only sing current song again.
        /// </summary>
        private void _RestartRound()
        {
            _CloseSong();

            _ResetPlayerKeepVoices();
            _LoadCurrentSong();

            _StartSong();
        }

        /// <summary>
        /// Restart complete game: If there is more than one song, sing every song again.
        /// </summary>
        private void _RestartGame()
        {
            _CloseSong();

            CGame.Reset();
            _ResetPlayerKeepVoices();
            CGame.NextRound();
            _SetVisibility();

            _LoadCurrentSong();

            _StartSong();
        }

        /// <summary>
        /// Load next song.
        /// </summary>
        private void _NextSong()
        {
            _CloseSong();

            CGame.NextRound();
            _SetVisibility();
            if (CGame.GetSong() != null && CGame.GetSong().IsDuet)
            {
                _ResetPlayerKeepVoices();
            }
            else
            {
                CGame.ResetPlayer();
            }


            _LoadCurrentSong();

            _StartSong();
        }

        private static void _ResetPlayerKeepVoices()
        {
            var voiceAssignments = new int[CGame.NumPlayers];
            for (var i = 0; i < voiceAssignments.Length; i++)
            {
                voiceAssignments[i] = CGame.Players[i].VoiceNr;
            }

            CGame.ResetPlayer();
            for (var i = 0; i < voiceAssignments.Length; i++)
            {
                CGame.Players[i].VoiceNr = voiceAssignments[i];
            }
        }

        private void _TogglePause()
        {
            _SetPause(!_Pause);
        }

        private bool _GetPauseAnimation(out float alpha, out float scale)
        {
            alpha = 1f;
            scale = 1f;
            if (!_TimerPauseAnimation.IsRunning || CSettings.ProgramState == EProgramState.EditTheme)
            {
                return false;
            }

            var duration = _PauseAnimationOpening ? 250f : 200f;
            var progress = _TimerPauseAnimation.ElapsedMilliseconds / duration;
            if (progress >= 1f)
            {
                _TimerPauseAnimation.Stop();
                return false;
            }

            if (_PauseAnimationOpening)
            {
                alpha = Math.Min(1f, progress / 0.6f);
                scale = 0.85f + 0.15f * CHelper.EaseOutBack(progress);
            }
            else
            {
                alpha = 1f - progress;
                scale = 1f - 0.08f * progress;
            }

            return true;
        }

        private void _SetPauseAnimationVisibility(bool visible)
        {
            foreach (var element in _PauseAnimationBackgrounds.Concat(_PauseAnimationElements))
            {
                element.Visible = visible;
            }
        }

        private void _StorePauseAnimationElements()
        {
            _PauseAnimationBackgrounds.Clear();
            _PauseAnimationElements.Clear();

            _PauseAnimationBackgrounds.AddRange(_StaticsPause.Select(s => (IMenuElement)_Statics[s]).Where(s => s.Visible && _IsFullScreen(s)));

            var elements = new List<IMenuElement>
            {
                _Buttons[_ButtonCancel],
                _Buttons[_ButtonContinue],
                _Buttons[_ButtonSkip],
                _Buttons[_ButtonRestartGame],
                _Buttons[_ButtonRestartRound],
                _SelectSlides[_SelectSlidePauseVocalsVolume]
            };
            elements.AddRange(_StaticsPause.Select(s => (IMenuElement)_Statics[s]).Where(s => !_IsFullScreen(s)));
            elements.AddRange(_SelectSlidesPause.Select(s => (IMenuElement)_SelectSlides[s]));
            elements.AddRange(_TextsPause.Select(s => (IMenuElement)_Texts[s]));
            _PauseAnimationElements.AddRange(elements.Distinct().Where(e => e.Visible).OrderByDescending(e => e.Rect.Z));
        }

        private static bool _IsFullScreen(IMenuElement element)
        {
            return element.Rect.W >= CSettings.RenderW && element.Rect.H >= CSettings.RenderH;
        }

        private void _ArrangePauseButtons()
        {
            var slot = 0;
            for (var i = 0; i < _PauseButtons.Length; i++)
            {
                var button = _Buttons[_PauseButtons[i]];
                var icon = _Statics[_PauseIcons[i]];
                icon.Visible = button.Visible;
                if (!button.Visible)
                {
                    continue;
                }

                var rect = _PauseButtonSlots[slot++];
                button.X = rect.X;
                button.Y = rect.Y;
                icon.X = rect.X + _PauseIconOffsets[i].X;
                icon.Y = rect.Y + _PauseIconOffsets[i].Y;
            }
        }

        private void _UpdatePauseIconColors()
        {
            for (var i = 0; i < _PauseButtons.Length; i++)
            {
                var text = _Buttons[_PauseButtons[i]].Text;
                _Statics[_PauseIcons[i]].Color = text.Selected ? text.SelColor : text.Color;
            }
        }

        private void _UpdatePauseInfo()
        {
            var song = CGame.GetSong();
            if (song != null)
            {
                var endTime = Math.Abs(song.End) > 0.001 ? song.End : CSound.GetLength(_CurrentStream);
                var length = endTime - song.Start;
                var currentTime = Math.Max(0f, _CurrentTime - song.Start);

                _Texts[_TextPauseTimeCurrent].Text = _FormatPauseTime(currentTime);
                _Texts[_TextPauseTimeRemaining].Text = "-" + _FormatPauseTime(Math.Max(0f, endTime - _CurrentTime));
                _Statics[_StaticPauseTimeLineProgress].W = length > 0f ? _PauseTimeLineW * Math.Min(1f, currentTime / length) : 0f;
            }

            for (var i = 0; i < CSettings.MaxNumPlayer; i++)
            {
                var avatar = _Statics[_StaticPauseAvatar + (i + 1)];
                var name = _Texts[_TextPauseName + (i + 1)];
                var score = _Texts[_TextPauseScore + (i + 1)];
                var visible = i < CGame.NumPlayers && CProfiles.IsProfileIdValid(CGame.Players[i].ProfileId);

                avatar.Visible = visible;
                name.Visible = visible;
                score.Visible = visible;
                if (!visible)
                {
                    continue;
                }

                avatar.Texture = CProfiles.GetAvatarTextureFromProfile(CGame.Players[i].ProfileId) ?? CBase.Themes.GetSkinTexture("NoAvatar", PartyModeId);
                avatar.Aspect = EAspect.Crop;
                name.Text = CProfiles.GetPlayerName(CGame.Players[i].ProfileId);
                score.Text = CGame.Players[i].Points.ToString(CGame.Players[i].Points < 10000 ? "0000" : "00000");
                score.Color = new SColorF(CBase.Themes.GetPlayerColor(i + 1), score.Color.A);
            }
        }

        private static string _FormatPauseTime(float time)
        {
            var min = (int)Math.Floor(time / 60f);
            var sec = (int)(time - min * 60f);
            return min.ToString("00") + ":" + sec.ToString("00");
        }

        private void _SetPause(bool paused)
        {
            var pauseChanged = paused != _Pause;
            if (pauseChanged && !paused)
            {
                _StorePauseAnimationElements();
                _PauseAnimationOpening = false;
                _TimerPauseAnimation.Restart();
            }

            _Pause = paused;

            foreach (var s in _StaticsPause)
            {
                _Statics[s].Visible = _Pause;
            }

            foreach (var s in _TextsPause)
            {
                _Texts[s].Visible = _Pause;
            }

            foreach (var s in _SelectSlidesPause)
            {
                _SelectSlides[s].Visible = _Pause;
            }

            _Buttons[_ButtonCancel].Visible = _Pause;
            _Buttons[_ButtonContinue].Visible = _Pause;
            _Buttons[_ButtonSkip].Visible = _Pause && CGame.NumRounds > CGame.RoundNr && CGame.NumRounds > 1;
            _Buttons[_ButtonRestartGame].Visible = _Pause;
            _Buttons[_ButtonRestartRound].Visible = _Pause && CGame.NumRounds > 1;

            _SelectSlides[_SelectSlidePauseVocalsVolume].Visible = _Pause && CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS;
            _Texts[_TextPauseVocalsVolume].Visible = _Pause && CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS;
            _Statics[_StaticPauseVocalsIcon].Visible = _Pause && CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS;

            if (_Pause)
            {
                _ArrangePauseButtons();
                _UpdatePauseInfo();
                _Statics[_StaticPauseVocalsIcon].X = _Texts[_TextPauseVocalsVolume].Rect.X + _PauseVocalsIconOffset;
            }

            if (pauseChanged && paused)
            {
                _StorePauseAnimationElements();
                _PauseAnimationOpening = true;
                _TimerPauseAnimation.Restart();
            }

            if (_StartDelayed)
            {
                if (_Pause)
                {
                    if (_TimerStartCountdown.IsRunning)
                    {
                        _TimerStartCountdown.Stop();
                    }
                }
                else
                {
                    if (!_TimerStartCountdown.IsRunning)
                    {
                        _TimerStartCountdown.Start();
                    }
                }

                _Texts[_TextMedleyCountdown].Visible = !_Pause && !_WaitForLoudness;
                return;
            }

            if (_Pause && _TimerSongText.IsRunning)
            {
                _TimerSongText.Stop();
            }
            else
            {
                _TimerSongText.Start();
            }

            _Texts[_TextSongName].Visible = !_Pause;

            if (CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS)
            {
                if (_Pause)
                {
                    // Store current position before pausing
                    _PausePosition = CSound.GetPosition(_CurrentStream);
                    CSound.Pause(_CurrentStream);
                    CSound.Pause(_CurrentStreamVocals);
                }
                else
                {
                    // Reset both streams to stored position to keep them in sync and update vocals volume
                    CConfig.VocalsVolume = _SelectSlides[_SelectSlidePauseVocalsVolume].Selection * 5;
                    CConfig.SaveConfig();
                    CSound.SetStreamVolume(_CurrentStreamVocals, CConfig.VocalsVolume);
                    if (_PausePosition >= 0f)
                    {
                        CSound.SetPosition(_CurrentStream, _PausePosition);
                        CSound.SetPosition(_CurrentStreamVocals, _PausePosition);
                        _PausePosition = -1f;
                    }

                    // Start both streams simultaneously
                    CSound.Play(_CurrentStream);
                    CSound.Play(_CurrentStreamVocals);
                }
            }
            else
            {
                if (_Pause)
                {
                    CSound.Pause(_CurrentStream);
                }
                else
                {
                    CSound.Play(_CurrentStream);
                }
            }
        }
        #endregion

        #region song-handling
        /// <summary>
        /// Prepare streams and screen for current song.
        /// </summary>
        private void _LoadCurrentSong()
        {
            if (CGame.IsFinished())
            {
                _FinishedSinging();
                return;
            }

            var song = CGame.GetSong();

            if (song == null)
            {
                CLog.Error("Critical Error! ScreenSing.LoadNextSong() song is null!");
                return;
            }

            var songname = song.Artist + " - " + song.Title;
            var rounds = CGame.GetNumSongs();
            if (rounds > 1)
            {
                songname += " (" + CGame.RoundNr + "/" + rounds + ")";
            }

            _Texts[_TextSongName].Text = songname;
            _Texts[_TextPauseSongName].Text = rounds > 1 ? song.Title + " (" + CGame.RoundNr + "/" + rounds + ")" : song.Title;
            _Texts[_TextPauseArtist].Text = song.Artist;
            _Statics[_StaticPauseCover].Texture = song.CoverTextureSmall;
            _Statics[_StaticPauseCover].Aspect = EAspect.Crop;

            if (CGame.AudioMode == EAudioMode.TR_AUDIOMODE_INSTRUMENTAL || CGame.AudioMode == EAudioMode.TR_AUDIOMODE_KARAOKE)
            {
                _CurrentStream = CSound.Load(song.GetInstrumental(), false, true, EAudioEffect.None);
            }
            else if (CGame.AudioMode == EAudioMode.TR_AUDIOMODE_VOCALS)
            {
                _CurrentStream = CSound.Load(song.GetInstrumental(), false, true, EAudioEffect.None);
                _CurrentStreamVocals = CSound.Load(song.GetVocals(), false, true, EAudioEffect.None);
                CSound.SetStreamVolume(_CurrentStreamVocals, CConfig.VocalsVolume);
                CSound.SetPosition(_CurrentStreamVocals, song.Start);
            }
            else
            {
                _CurrentStream = CSound.Load(song.GetMP3(), false, true, CConfig.Config.Sound.KaraokeEffect == EOffOn.TR_CONFIG_ON ? EAudioEffect.Karaoke : EAudioEffect.None);
            }

            CSound.SetStreamVolume(_CurrentStream, 100);
            CSound.SetPosition(_CurrentStream, song.Start);
            _CurrentTime = song.Start;
            _FinishTime = song.End;
            _TimeToFirstNote = 0f;
            _TimeToFirstNoteDuet = 0f;
            _Length = -1f;
            var voiceAssignments = new int[CGame.NumPlayers];
            if (song.IsDuet)
            {
                //Save duet-assignment before resetting
                for (var i = 0; i < voiceAssignments.Length; i++)
                {
                    voiceAssignments[i] = CGame.Players[i].VoiceNr;
                }
            }

            _VideoAspect = song.VideoAspect;
            if (!string.IsNullOrEmpty(song.Video))
            {
                CLog.Information("Loading video {File}", CLog.Params(Path.Combine(song.Folder, song.Video)));
                _CurrentVideo = CVideo.Load(Path.Combine(song.Folder, song.Video));
                if (_CurrentVideo != null)
                {
                    CVideo.Skip(_CurrentVideo, song.Start, song.VideoGap);
                }
            }

            CDraw.RemoveTexture(ref _Background);
            if (song.BackgroundFileNames.Count > 1)
            {
                _SlideShow = GetNewBackground();
                foreach (var bgFile in song.BackgroundFileNames)
                {
                    _SlideShow.AddSlideShowTexture(Path.Combine(song.Folder, bgFile));
                }
            }
            else if (song.BackgroundFileNames.Count == 1)
            {
                if (!string.IsNullOrEmpty(song.BackgroundFileNames[0]))
                {
                    _Background = CDraw.AddTexture(Path.Combine(song.Folder, song.BackgroundFileNames[0]));
                }
            }

            if (song.IsDuet)
            {
                //TODO: Show more than 2 voicenames
                _Texts[_TextDuetName1].Text = song.Notes.VoiceNames[0];
                _Texts[_TextDuetName2].Text = song.Notes.VoiceNames[1];
                //More than one song: Player is not assigned to line by user
                //Otherwise, this is done by CScreenNames
                if (CGame.GetNumSongs() > 1)
                {
                    for (var i = 0; i < CGame.NumPlayers; i++)
                    {
                        CGame.Players[i].VoiceNr = i % 2;
                    }
                }
                else
                {
                    for (var i = 0; i < CGame.NumPlayers; i++)
                    {
                        CGame.Players[i].VoiceNr = voiceAssignments[i];
                    }
                }
            }

            _UpdateVoiceColors(song);

            //Attention: This needs to be done after player-assignment!
            _SingNotes[_SingBars].Init(CGame.NumPlayers, CConfig.Config.Graphics.NumScreens);

            _DynamicLyricsTop = false;
            _DynamicLyricsBottom = false;

            foreach (var notes in _SingNotes[_SingBars].PlayerNotes)
            {
                if (notes.Rect.Bottom >= CSettings.RenderH / 2)
                {
                    _DynamicLyricsBottom = true;
                }
                else
                {
                    _DynamicLyricsTop = true;
                }
            }

            for (var p = 0; p < CGame.NumPlayers; p++)
            {
                _ProgressBars[_PlayerProgressBarRating[p]].Reset();
            }

            _SetNormalLyricsVisibility();

            _TimerSongText.Reset();
            _TimerDuetText1.Reset();
            _TimerDuetText2.Reset();

            // Getting the real start of the first line from the first voice, no other voices are on top since #454.
            // Needed for displaying song name on duet game mode or lyric on top settings (implemented with #455).
            var voice = song.Notes.GetVoice(0); // As long as only voice 0 is on top (no matter if duet or other modes).
            var lines = voice.Lines;
            var realGap = CGame.GetTimeFromBeats(lines[0].FirstNoteBeat, song.Bpm) + (song.Gap - song.Start);
            _TimeShowSongTextTotal = 10f;
            if (_Lyrics[_LyricMainDuet].Visible || _Lyrics[_LyricMainTop].Visible)
            {
                if (realGap < 11f)
                {
                    _TimeShowSongTextTotal = 0;
                }
                else if (realGap < 17f)
                {
                    _TimeShowSongTextTotal = realGap - 7f;
                }
            }

            if (_TimeShowSongTextTotal > 0)
            {
                _TimerSongText.Start();
            }
        }

        /// <summary>
        /// Stop playing audio/video, recording and clear some ui-elements.
        /// </summary>
        private void _CloseSong()
        {
            if (_CurrentStream > -1)
            {
                CSound.FadeAndClose(_CurrentStream, 0, 0.5f);
                CSound.FadeAndClose(_CurrentStreamVocals, 0, 0.5f);
                _CurrentStream = -1;
                _CurrentStreamVocals = -1;
            }

            _PausePosition = -1f;
            CRecord.Stop();
            if (_CurrentVideo != null)
            {
                CVideo.Close(ref _CurrentVideo);
            }

            CDraw.RemoveTexture(ref _Background);

            if (_SlideShow != null)
            {
                _SlideShow.RemoveSlideShowTextures();
            }

            _Lyrics[_LyricMain].Clear();
            _Lyrics[_LyricSub].Clear();
            _Lyrics[_LyricMainDuet].Clear();
            _Lyrics[_LyricSubDuet].Clear();
            _Lyrics[_LyricMainTop].Clear();
            _Lyrics[_LyricSubTop].Clear();
            _Texts[_TextShortInfoTop].Text = string.Empty;
            _Texts[_TextSongName].Text = string.Empty;
            _Texts[_TextDuetName1].Text = string.Empty;
            _Texts[_TextDuetName2].Text = string.Empty;
            _Texts[_TextMedleyCountdown].Visible = false;
            _Texts[_TextMedleyCountdown].Text = string.Empty;
            _StartDelayed = false;
            _WaitForLoudness = false;
            _TimerStartCountdown.Reset();
        }
        #endregion

        #region visibility and fading
        private void _SetNormalLyricsVisibility()
        {
            var bottomLyricsVisible = CConfig.Config.Game.LyricsPosition == ELyricsPosition.TR_CONFIG_LYRICSPOSITION_BOTTOM
                                      || CConfig.Config.Game.LyricsPosition == ELyricsPosition.TR_CONFIG_LYRICSPOSITION_BOTH
                                      || (CConfig.Config.Game.LyricsPosition == ELyricsPosition.TR_CONFIG_LYRICSPOSITION_DYNAMIC && _DynamicLyricsBottom);

            var topLyricsVisible = CConfig.Config.Game.LyricsPosition == ELyricsPosition.TR_CONFIG_LYRICSPOSITION_TOP
                                   || CConfig.Config.Game.LyricsPosition == ELyricsPosition.TR_CONFIG_LYRICSPOSITION_BOTH
                                   || (CConfig.Config.Game.LyricsPosition == ELyricsPosition.TR_CONFIG_LYRICSPOSITION_DYNAMIC && _DynamicLyricsTop);

            var duetLyricsVisible = false;

            if (CGame.GetSong() != null && CGame.GetSong().IsDuet)
            {
                bottomLyricsVisible = false;
                topLyricsVisible = true;
                duetLyricsVisible = true;
            }

            _Lyrics[_LyricMain].Visible = bottomLyricsVisible;
            _Lyrics[_LyricSub].Visible = bottomLyricsVisible;
            _Statics[_StaticLyrics].Visible = bottomLyricsVisible;

            _Lyrics[_LyricMainTop].Visible = topLyricsVisible;
            _Lyrics[_LyricSubTop].Visible = topLyricsVisible;
            _Statics[_StaticLyricsTop].Visible = topLyricsVisible;

            _Lyrics[_LyricMainDuet].Visible = duetLyricsVisible;
            _Lyrics[_LyricSubDuet].Visible = duetLyricsVisible;
            _Statics[_StaticLyricsDuet].Visible = duetLyricsVisible;
        }

        private void _SetVisibility()
        {
            _Statics[_StaticLyricsDuet].Visible = false;
            _Statics[_StaticLyricHelper].Visible = false;
            _Statics[_StaticLyricHelperDuet].Visible = false;
            _Statics[_StaticLyricHelperTop].Visible = false;
            _Lyrics[_LyricMainDuet].Visible = false;
            _Lyrics[_LyricSubDuet].Visible = false;

            _Statics[_StaticShortInfoTop].Visible = false;
            _Statics[_StaticSongText].Visible = false;
            _Texts[_TextShortInfoTop].Visible = false;
            _Texts[_TextSongName].Visible = false;
            _Texts[_TextDuetName1].Visible = false;
            _Texts[_TextDuetName2].Visible = false;

            var screenPlayers = CGame.NumPlayers / CConfig.GetNumScreens();
            var remainingScreenPlayers = CGame.NumPlayers - screenPlayers * CConfig.GetNumScreens();

            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                var currentScreenPlayers = screenPlayers;

                if (remainingScreenPlayers > 0)
                {
                    currentScreenPlayers++;
                    remainingScreenPlayers--;
                }

                var curN = "N" + currentScreenPlayers;
                var curS = "S" + (screen + 1);

                foreach (var se in _StaticsExtra[screen])
                {
                    var n = se.Substring(se.Length - 2);
                    var s = se.Substring(0, 2);
                    //Make StaticExtra elements with matching player number and active screen visible 
                    if (n == curN && s == curS && screen < CConfig.GetNumScreens())
                    {
                        _Statics[se].Visible = true;
                    }
                    else
                    {
                        _Statics[se].Visible = false;
                    }
                }

                foreach (var te in _TextsExtra[screen])
                {
                    var n = te.Substring(te.Length - 2);
                    var s = te.Substring(0, 2);
                    //Make TextExtra elements with matching player number and active screen visible 
                    if (n == curN && s == curS && screen < CConfig.GetNumScreens())
                    {
                        _Texts[te].Visible = true;
                    }
                    else
                    {
                        _Texts[te].Visible = false;
                    }
                }

                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer && player <= numplayer; player++)
                    {
                        _Texts[_TextScores[screen, player, numplayer]].AllMonitors = false;
                        _Texts[_TextScores[screen, player, numplayer]].Visible = false;
                        _Texts[_TextNames[screen, player, numplayer]].AllMonitors = false;
                        _Texts[_TextNames[screen, player, numplayer]].Visible = false;
                        _Statics[_StaticScores[screen, player, numplayer]].AllMonitors = false;
                        _Statics[_StaticScores[screen, player, numplayer]].Visible = false;
                        _Statics[_StaticAvatars[screen, player, numplayer]].AllMonitors = false;
                        _Statics[_StaticAvatars[screen, player, numplayer]].Visible = false;
                        _ProgressBars[_ProgressBarsRating[screen, player, numplayer]].AllMonitors = false;
                        _ProgressBars[_ProgressBarsRating[screen, player, numplayer]].Visible = false;
                        _RatingPopups[_RatingPopupsStrings[screen, player, numplayer]].Visible = false;
                    }
                }
            }

            for (var player = 0; player < CGame.NumPlayers; player++)
            {
                if (CGame.AudioMode == EAudioMode.TR_AUDIOMODE_KARAOKE)
                {
                    _Texts[_PlayerTextScore[player]].Visible = false;
                    _Statics[_PlayerStaticScore[player]].Visible = false;
                    _ProgressBars[_PlayerProgressBarRating[player]].Visible = false;
                    _RatingPopups[_PlayerRatingPopup[player]].Visible = false;
                    _SingNotes[_SingBars].Visible = false;
                }
                else
                {
                    _Texts[_PlayerTextScore[player]].Visible = true;
                    _Statics[_PlayerStaticScore[player]].Visible = true;
                    _ProgressBars[_PlayerProgressBarRating[player]].Visible = true;
                    _RatingPopups[_PlayerRatingPopup[player]].Visible = true;
                    _SingNotes[_SingBars].Visible = true;
                }

                var validProfile = CProfiles.IsProfileIdValid(CGame.Players[player].ProfileId);
                _Texts[_PlayerTextName[player]].Visible = validProfile && (CConfig.Config.Theme.PlayerInfo == EPlayerInfo.TR_CONFIG_PLAYERINFO_BOTH ||
                                                                           CConfig.Config.Theme.PlayerInfo == EPlayerInfo.TR_CONFIG_PLAYERINFO_NAME);
                _Statics[_PlayerStaticAvatar[player]].Visible = validProfile && (CConfig.Config.Theme.PlayerInfo == EPlayerInfo.TR_CONFIG_PLAYERINFO_BOTH ||
                                                                                 CConfig.Config.Theme.PlayerInfo == EPlayerInfo.TR_CONFIG_PLAYERINFO_AVATAR);
            }

            _Lyrics[_LyricMain].Alpha = 0f;
            _Lyrics[_LyricSub].Alpha = 0f;

            _Lyrics[_LyricMainTop].Alpha = 0f;
            _Lyrics[_LyricSubTop].Alpha = 0f;

            _Statics[_StaticLyrics].Alpha = 0f;
            _Statics[_StaticLyricsTop].Alpha = 0f;

            _Statics[_StaticLyricHelper].Alpha = 0f;
            _Statics[_StaticLyricHelperTop].Alpha = 0f;

            _Lyrics[_LyricMainDuet].Alpha = 0f;
            _Lyrics[_LyricSubDuet].Alpha = 0f;

            _Statics[_StaticLyricsDuet].Alpha = 0f;
            _Statics[_StaticLyricHelperDuet].Alpha = 0f;

            _Statics[_StaticTimeLine].Visible = CConfig.Config.Theme.TimerLook == ETimerLook.TR_CONFIG_TIMERLOOK_NORMAL;
            _Statics[_StaticTimeLineExpandedHighlighted].Visible = false;
            _Statics[_StaticTimeLineExpandedNormal].Visible = false;
        }

        private float[] _CalcFadingAlpha()
        {
            const float dt = 4f;
            const float rt = dt * 0.8f;

            var song = CGame.GetSong();
            if (song == null || !song.NotesLoaded)
            {
                return null;
            }

            var alpha = new float[song.Notes.VoiceCount * 2];
            var currentTime = _CurrentTime - song.Gap;

            for (var i = 0; i < song.Notes.VoiceCount; i++)
            {
                var voice = song.Notes.GetVoice(i);
                var lines = voice.Lines;

                // find current line for lyric sub fading
                var currentLineSub = _FindCurrentLine(voice, lines, song);

                // find current line for lyric main fading
                var currentLine = 0;
                for (var j = 0; j < lines.Length; j++)
                {
                    if (lines[j].FirstNoteBeat <= _CurrentBeat)
                    {
                        currentLine = j;
                    }
                }

                // default values
                alpha[i * 2] = 1f;
                alpha[i * 2 + 1] = 1f;

                // main line alpha
                if (currentLine == 0 && currentTime < CGame.GetTimeFromBeats(lines[currentLine].FirstNoteBeat, song.Bpm))
                {
                    // first main line and fist note is not reached
                    // => fade in
                    var diff = CGame.GetTimeFromBeats(lines[currentLine].FirstNoteBeat, song.Bpm) - currentTime;
                    if (diff > dt)
                    {
                        alpha[i * 2] = 1f - (diff - dt) / rt;
                    }
                }
                else if (currentLine < lines.Length - 1 && CGame.GetTimeFromBeats(lines[currentLine].LastNoteBeat, song.Bpm) < currentTime &&
                         CGame.GetTimeFromBeats(lines[currentLine + 1].FirstNoteBeat, song.Bpm) > currentTime)
                {
                    // current position is between two lines

                    // time between the to lines
                    var diff = CGame.GetTimeFromBeats(lines[currentLine + 1].FirstNoteBeat, song.Bpm) -
                               CGame.GetTimeFromBeats(lines[currentLine].LastNoteBeat, song.Bpm);

                    // fade only if there is enough time for fading
                    if (diff > 3.3f * _BreakFadeTime)
                    {
                        // time elapsed since last line
                        var last = currentTime - CGame.GetTimeFromBeats(lines[currentLine].LastNoteBeat, song.Bpm);

                        // time to next line
                        var next = CGame.GetTimeFromBeats(lines[currentLine + 1].FirstNoteBeat, song.Bpm) - currentTime;

                        if (last < next)
                        {
                            // fade out
                            alpha[i * 2] = 1f - last / _BreakFadeDuration;
                        }
                        else
                        {
                            // fade in if it is time for
                            if (next > _BreakFadeTime)
                            {
                                alpha[i * 2] = 1f - (next - _BreakFadeTime) / _BreakFadeDuration;
                            }
                        }
                    }
                }
                else if (currentLine == lines.Length - 1 && CGame.GetTimeFromBeats(lines[currentLine].LastNoteBeat, song.Bpm) < currentTime)
                {
                    // last main line and last note was reached
                    // => fade out
                    var diff = currentTime - CGame.GetTimeFromBeats(lines[currentLine].LastNoteBeat, song.Bpm);
                    alpha[i * 2] = 1f - diff / rt;
                }

                // sub
                if (currentLineSub + 1 < lines.Length)
                {
                    var diff = CGame.GetTimeFromBeats(lines[currentLineSub + 1].FirstNoteBeat, song.Bpm) - currentTime;

                    if (diff > dt)
                    {
                        alpha[i * 2 + 1] = 1f - (diff - dt) / rt;
                    }
                }

                if (alpha[i * 2] < 0f)
                {
                    alpha[i * 2] = 0f;
                }

                if (alpha[i * 2 + 1] < 0f)
                {
                    alpha[i * 2 + 1] = 0f;
                }

                alpha[i * 2 + 1] = Math.Min(alpha[i * 2 + 1], alpha[i * 2]);
            }

            return alpha;
        }
        #endregion

        #region theme loading
        private void _BuildTextStrings(List<string> texts)
        {
            _TextScores = new string[CSettings.MaxNumScreens, CSettings.MaxNumPlayer, CSettings.MaxNumPlayer];
            _TextNames = new string[CSettings.MaxNumScreens, CSettings.MaxNumPlayer, CSettings.MaxNumPlayer];

            for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
            {
                for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                {
                    if (player <= numplayer)
                    {
                        var target = "P" + (player + 1) + "N" + (numplayer + 1);
                        for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
                        {
                            _TextScores[screen, player, numplayer] = "TextScoreS" + (screen + 1) + target;
                            _TextNames[screen, player, numplayer] = "TextNameS" + (screen + 1) + target;
                        }

                        texts.Add("TextScore" + target);
                        texts.Add("TextName" + target);
                    }
                }
            }
        }

        private void _CreatePlayerStrings()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "S" + (screen + 1) + "P" + (player + 1) + "N" + (numplayer + 1);
                            _AddText(GetNewText(), "TextScore" + target);
                            _AddText(GetNewText(), "TextName" + target);
                        }
                    }
                }
            }
        }

        private void _InitiatePlayerStrings()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "P" + (player + 1) + "N" + (numplayer + 1);
                            _Texts["TextName" + target].Visible = false;
                            _Texts["TextNameS" + (screen + 1) + target] = GetNewText(_Texts["TextName" + target]);
                            _Texts["TextNameS" + (screen + 1) + target].X += screen * CSettings.RenderW;

                            _Texts["TextScore" + target].Visible = false;
                            _Texts["TextScoreS" + (screen + 1) + target] = GetNewText(_Texts["TextScore" + target]);
                            _Texts["TextScoreS" + (screen + 1) + target].X += screen * CSettings.RenderW;
                        }
                    }
                }
            }
        }

        private void _BuildStaticStrings(ref List<string> statics)
        {
            _StaticScores = new string[CSettings.MaxNumScreens, CSettings.MaxNumPlayer, CSettings.MaxNumPlayer];
            _StaticAvatars = new string[CSettings.MaxNumScreens, CSettings.MaxNumPlayer, CSettings.MaxNumPlayer];

            for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
            {
                for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                {
                    if (player <= numplayer)
                    {
                        var target = "P" + (player + 1) + "N" + (numplayer + 1);
                        for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
                        {
                            _StaticScores[screen, player, numplayer] = "StaticScoreS" + (screen + 1) + target;
                            _StaticAvatars[screen, player, numplayer] = "StaticAvatarS" + (screen + 1) + target;
                        }

                        statics.Add("StaticScore" + target);
                        statics.Add("StaticAvatar" + target);
                    }
                }
            }
        }

        private void _CreatePlayerStatics()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "S" + (screen + 1) + "P" + (player + 1) + "N" + (numplayer + 1);
                            _AddStatic(GetNewStatic(), "StaticScore" + target);
                            _AddStatic(GetNewStatic(), "StaticAvatar" + target);
                        }
                    }
                }
            }
        }

        private void _InitiatePlayerStatics()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "P" + (player + 1) + "N" + (numplayer + 1);
                            _Statics["StaticAvatar" + target].Visible = false;
                            _Statics["StaticAvatarS" + (screen + 1) + target] = GetNewStatic(_Statics["StaticAvatar" + target]);
                            _Statics["StaticAvatarS" + (screen + 1) + target].X += screen * CSettings.RenderW;

                            _Statics["StaticScore" + target].Visible = false;
                            _Statics["StaticScoreS" + (screen + 1) + target] = GetNewStatic(_Statics["StaticScore" + target]);
                            _Statics["StaticScoreS" + (screen + 1) + target].X += screen * CSettings.RenderW;
                        }
                    }
                }
            }
        }

        private void _BuildProgressBarStrings(ref List<string> progressbars)
        {
            _ProgressBarsRating = new string[CSettings.MaxNumScreens, CSettings.MaxNumPlayer, CSettings.MaxNumPlayer];
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "P" + (player + 1) + "N" + (numplayer + 1);
                            _ProgressBarsRating[screen, player, numplayer] = "ProgressBarRatingS" + (screen + 1) + target;
                            progressbars.Add("ProgressBarRating" + target);
                        }
                    }
                }
            }
        }

        private void _BuildRatingPopupStrings(ref List<string> ratingPopups)
        {
            _RatingPopupsStrings = new string[CSettings.MaxNumScreens, CSettings.MaxNumPlayer, CSettings.MaxNumPlayer];
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "P" + (player + 1) + "N" + (numplayer + 1);
                            _RatingPopupsStrings[screen, player, numplayer] = "RatingPopupS" + (screen + 1) + target;
                            ratingPopups.Add("RatingPopup" + target);
                        }
                    }
                }
            }
        }

        private void _CreateProgressBars()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "S" + (screen + 1) + "P" + (player + 1) + "N" + (numplayer + 1);
                            _AddProgressBar(GetNewProgressBar(), "ProgressBarRating" + target);
                        }
                    }
                }
            }
        }

        private void _CreateRatingPopups()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "S" + (screen + 1) + "P" + (player + 1) + "N" + (numplayer + 1);
                            _AddRatingPopup(GetNewRatingPopup(), "RatingPopup" + target);
                        }
                    }
                }
            }
        }

        private void _InitiateProgressBars()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "P" + (player + 1) + "N" + (numplayer + 1);
                            _ProgressBars["ProgressBarRating" + target].Visible = false;
                            _ProgressBars["ProgressBarRatingS" + (screen + 1) + target] = GetNewProgressBar(_ProgressBars["ProgressBarRating" + target]);
                            _ProgressBars["ProgressBarRatingS" + (screen + 1) + target].X += screen * CSettings.RenderW;
                        }
                    }
                }
            }
        }

        private void _InitiateRatingPopups()
        {
            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                for (var numplayer = 0; numplayer < CSettings.MaxNumPlayer; numplayer++)
                {
                    for (var player = 0; player < CSettings.MaxNumPlayer; player++)
                    {
                        if (player <= numplayer)
                        {
                            var target = "P" + (player + 1) + "N" + (numplayer + 1);
                            _RatingPopups["RatingPopup" + target].Visible = false;
                            _RatingPopups["RatingPopupS" + (screen + 1) + target] = GetNewRatingPopup(_RatingPopups["RatingPopup" + target]);
                            _RatingPopups["RatingPopupS" + (screen + 1) + target].X += screen * CSettings.RenderW;
                            _RatingPopups["RatingPopupS" + (screen + 1) + target].Alpha = 0f;
                        }
                    }
                }
            }
        }

        private void _CreateExtraStatics()
        {
            _StaticsExtra = new List<string>[CSettings.MaxNumScreens];

            var extraStatics = new List<string>();

            foreach (var se in _Statics)
            {
                if (se.GetThemeName() != null && se.GetThemeName().StartsWith("StaticExtra"))
                {
                    extraStatics.Add(se.GetThemeName());
                    _Statics[se.GetThemeName()].Visible = false;
                }
            }

            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                _StaticsExtra[screen] = new List<string>();
                foreach (var es in extraStatics)
                {
                    var name = "S" + (screen + 1) + es;
                    _AddStatic(GetNewStatic(), name);
                    _Statics[name] = GetNewStatic(_Statics[es]);
                    _Statics[name].X += screen * CSettings.RenderW;
                    _Statics[name].AllMonitors = false;
                    _StaticsExtra[screen].Add(name);
                }
            }
        }

        private void _CreateExtraTexts()
        {
            _TextsExtra = new List<string>[CSettings.MaxNumScreens];

            var extraTexts = new List<string>();

            foreach (var te in _Texts)
            {
                if (te.GetThemeName() != null && te.GetThemeName().StartsWith("TextExtra"))
                {
                    extraTexts.Add(te.GetThemeName());
                    _Texts[te.GetThemeName()].Visible = false;
                }
            }

            for (var screen = 0; screen < CSettings.MaxNumScreens; screen++)
            {
                _TextsExtra[screen] = new List<string>();
                foreach (var et in extraTexts)
                {
                    var name = "S" + (screen + 1) + et;
                    _AddText(GetNewText(), name);
                    _Texts[name] = GetNewText(_Texts[et]);
                    _Texts[name].X += screen * CSettings.RenderW;
                    _Texts[name].AllMonitors = false;
                    _TextsExtra[screen].Add(name);
                }
            }
        }
        #endregion

        private void _UpdateVoiceColors(CSong song)
        {
            _SetVoiceColor(song, 0, new[] { _LyricMain, _LyricMainTop }, new[] { _StaticLyricHelper, _StaticLyricHelperTop });
            _SetVoiceColor(song, 1, new[] { _LyricMainDuet }, new[] { _StaticLyricHelperDuet });
        }

        private void _SetVoiceColor(CSong song, int voiceNr, string[] lyrics, string[] lyricHelpers)
        {
            var player = -1;
            if (song.IsDuet)
            {
                for (var p = 0; p < CGame.NumPlayers; p++)
                {
                    if (CGame.Players[p].VoiceNr == voiceNr)
                    {
                        player = p;
                        break;
                    }
                }
            }

            foreach (var name in lyrics)
            {
                ((SThemeLyrics)_Lyrics[name].GetTheme()).ProcessedColor.Get(PartyModeId, out var color);
                _Lyrics[name].ProcessedColor = player < 0 ? color : new SColorF(CBase.Themes.GetPlayerColor(player + 1), color.A);
            }

            foreach (var name in lyricHelpers)
            {
                ((SThemeStatic)_Statics[name].GetTheme()).Color.Get(PartyModeId, out var color);
                _Statics[name].Color = player < 0 ? color : new SColorF(CBase.Themes.GetPlayerColor(player + 1), color.A);
            }
        }

        private int _FindCurrentLine(CVoice voice, CSongLine[] lines, CSong song)
        {
            var currentTime = _CurrentTime - song.Gap;
            //We are only interested in the last matching line, so either do not check further after line[j].StartBeat > _CurrentBeat or go backwards!
            var j = voice.FindPreviousLine(_CurrentBeat);
            for (; j >= 0; j--)
            {
                var firstNoteTime = CGame.GetTimeFromBeats(lines[j].FirstNoteBeat, song.Bpm);
                //Earlist possible line break is 10s before first note
                if (firstNoteTime <= currentTime + 10f)
                {
                    //First line has no predecessor or line has to be shown
                    if (j == 0 || firstNoteTime - CConfig.Config.Game.MinLineBreakTime <= currentTime)
                    {
                        return j;
                    }

                    var lastNoteTime = CGame.GetTimeFromBeats(lines[j - 1].LastNoteBeat, song.Bpm);
                    //No line break if last line is not fully evaluated (with 50% tolerance -> tested so notes are drawn)
                    if (lastNoteTime + CConfig.Config.Record.MicDelay / 1000f * 1.5f >= currentTime)
                    {
                        return j - 1;
                    }

                    if (firstNoteTime - lastNoteTime > 3.3f * _BreakFadeTime && lastNoteTime + _BreakFadeDuration > currentTime)
                    {
                        return j - 1;
                    }

                    return j;
                }
            }

            return -1;
        }

        private void _PrepareTimeLine()
        {
            var stat = _Statics[_StaticTimeLine];
            switch (CConfig.Config.Theme.TimerLook)
            {
                case ETimerLook.TR_CONFIG_TIMERLOOK_NORMAL:
                    _TimeLineRect = stat.Rect;
                    _Statics[_StaticTimePointer].Visible = false;
                    break;

                case ETimerLook.TR_CONFIG_TIMERLOOK_EXPANDED:
                    _TimeRects.Clear();
                    _Statics[_StaticTimePointer].Visible = true;

                    var song = CGame.GetSong();

                    if (song == null)
                    {
                        return;
                    }

                    var totalTime = CSound.GetLength(_CurrentStream);
                    if (Math.Abs(song.End) > 0.001)
                    {
                        totalTime = song.End;
                    }

                    totalTime -= song.Start;

                    if (totalTime <= 0f)
                    {
                        return;
                    }

                    _Length = totalTime;

                    foreach (var voice in song.Notes.Voices)
                    {
                        foreach (var line in voice.Lines.Where(line => line.VisibleInTimeLine))
                        {
                            var trect = new STimeRect { StartBeat = line.FirstNoteBeat, EndBeat = line.EndBeat };
                            trect.Rect = GetNewStatic(null,
                                new SColorF(1f, 1f, 1f, 1f),
                                new SRectF(
                                    stat.Rect.X + stat.Rect.W * ((CGame.GetTimeFromBeats(trect.StartBeat, song.Bpm) + song.Gap - song.Start) / totalTime),
                                    stat.Rect.Y,
                                    stat.Rect.W * (CGame.GetTimeFromBeats(trect.EndBeat - trect.StartBeat, song.Bpm) / totalTime),
                                    stat.Rect.H,
                                    stat.Rect.Z));

                            _TimeRects.Add(trect);
                        }
                    }

                    break;
            }
        }

        private void _UpdateAvatars()
        {
            for (var i = 0; i < CGame.NumPlayers; i++)
            {
                if (CProfiles.IsProfileIdValid(CGame.Players[i].ProfileId))
                {
                    _Statics[_PlayerStaticAvatar[i]].Texture = CProfiles.GetAvatarTextureFromProfile(CGame.Players[i].ProfileId) ??
                                                                CBase.Themes.GetSkinTexture("NoAvatar", PartyModeId);
                }
                else
                {
                    _Statics[_PlayerStaticAvatar[i]].Visible = false;
                }
            }
        }

        private void _UpdateNames()
        {
            for (var i = 0; i < CGame.NumPlayers; i++)
            {
                if (CProfiles.IsProfileIdValid(CGame.Players[i].ProfileId))
                {
                    _Texts[_PlayerTextName[i]].Text = CProfiles.GetPlayerName(CGame.Players[i].ProfileId);
                }
                else
                {
                    _Texts[_PlayerTextName[i]].Visible = false;
                }
            }
        }

        private void _AssignPlayerElements()
        {
            _PlayerTextScore = new String[CGame.NumPlayers];
            _PlayerTextName = new String[CGame.NumPlayers];
            _PlayerStaticAvatar = new String[CGame.NumPlayers];
            _PlayerStaticScore = new String[CGame.NumPlayers];
            _PlayerProgressBarRating = new String[CGame.NumPlayers];
            _PlayerRatingPopup = new String[CGame.NumPlayers];

            var screenPlayers = CGame.NumPlayers / CConfig.GetNumScreens();
            var remainingPlayers = CGame.NumPlayers - screenPlayers * CConfig.GetNumScreens();
            var player = 0;

            for (var s = 0; s < CConfig.GetNumScreens(); s++)
            {
                for (var p = 0; p < screenPlayers; p++)
                {
                    if (remainingPlayers > 0)
                    {
                        _PlayerTextScore[player] = _TextScores[s, p, screenPlayers];
                        _PlayerTextName[player] = _TextNames[s, p, screenPlayers];
                        _PlayerProgressBarRating[player] = _ProgressBarsRating[s, p, screenPlayers];
                        _PlayerRatingPopup[player] = _RatingPopupsStrings[s, p, screenPlayers];
                        _PlayerStaticAvatar[player] = _StaticAvatars[s, p, screenPlayers];
                        _PlayerStaticScore[player++] = _StaticScores[s, p, screenPlayers];
                        if (p == screenPlayers - 1)
                        {
                            _PlayerTextScore[player] = _TextScores[s, p + 1, screenPlayers];
                            _PlayerTextName[player] = _TextNames[s, p + 1, screenPlayers];
                            _PlayerProgressBarRating[player] = _ProgressBarsRating[s, p + 1, screenPlayers];
                            _PlayerRatingPopup[player] = _RatingPopupsStrings[s, p + 1, screenPlayers];
                            _PlayerStaticAvatar[player] = _StaticAvatars[s, p + 1, screenPlayers];
                            _PlayerStaticScore[player++] = _StaticScores[s, p + 1, screenPlayers];
                            remainingPlayers--;
                        }
                    }
                    else
                    {
                        _PlayerTextScore[player] = _TextScores[s, p, screenPlayers - 1];
                        _PlayerTextName[player] = _TextNames[s, p, screenPlayers - 1];
                        _PlayerProgressBarRating[player] = _ProgressBarsRating[s, p, screenPlayers - 1];
                        _PlayerRatingPopup[player] = _RatingPopupsStrings[s, p, screenPlayers - 1];
                        _PlayerStaticAvatar[player] = _StaticAvatars[s, p, screenPlayers - 1];
                        _PlayerStaticScore[player++] = _StaticScores[s, p, screenPlayers - 1];
                    }
                }

                //Handle when players < screens
                if (screenPlayers == 0 && remainingPlayers > 0)
                {
                    _PlayerTextScore[player] = _TextScores[s, 0, 0];
                    _PlayerTextName[player] = _TextNames[s, 0, 0];
                    _PlayerProgressBarRating[player] = _ProgressBarsRating[s, 0, 0];
                    _PlayerRatingPopup[player] = _RatingPopupsStrings[s, 0, 0];
                    _PlayerStaticAvatar[player] = _StaticAvatars[s, 0, 0];
                    _PlayerStaticScore[player++] = _StaticScores[s, 0, 0];
                    remainingPlayers--;
                }
            }
        }
    }
}