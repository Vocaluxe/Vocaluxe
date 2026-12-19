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

using System.Diagnostics;
using Vocaluxe.Base;
using Vocaluxe.Base.Web;
using VocaluxeLib;
using VocaluxeLib.Menu;

namespace Vocaluxe.Screens
{
    public class CScreenMain : CMenu
    {
        // Version number for theme files. Increment it, if you've changed something on the theme files!
        protected override int _ScreenVersion
        {
            get { return 7; }
        }

        private const string _ButtonSing = "ButtonSing";
        private const string _ButtonParty = "ButtonParty";
        private const string _ButtonJukebox = "ButtonJukebox";
        private const string _ButtonStatistics = "ButtonStatistics";
        private const string _ButtonOptions = "ButtonOptions";
        private const string _ButtonProfiles = "ButtonProfiles";
        private const string _ButtonExit = "ButtonExit";
        private const string _StaticWarningProfiles = "StaticWarningProfiles";
        private const string _TextWarningProfiles = "TextWarningProfiles";
        private const string _TextRelease = "TextRelease";

        private const string _ButtonWebQueue = "ButtonWebQueue";
        private const string _StaticServerQR = "StaticServerQR";
        private const string _TextServerOff = "TextServerOff";
        private const string _TextServerOffInfo = "TextServerOffInfo";
        private const string _StaticLogo = "LogoMain";
        private const string _QueueLayoutSuffix = "Queue";

        private const long _InfoRefreshIntervalMs = 1000;

        private readonly Stopwatch _InfoTimer = new Stopwatch();
        private bool _QueueLayoutActive;
        private int _WarningStream = -1;
        private bool _HasPlayedWarningSound = false;

        private static int PlaySound(ESounds sound, int volume)
        {
            var streamId = CSound.PlaySound(sound, false);
            CSound.SetStreamVolume(streamId, volume);

            return streamId;
        }

        //CParticleEffect Snowflakes;
        public override void Init()
        {
            base.Init();

            _ThemeStatics = new string[] { "StaticMenuBar", _StaticWarningProfiles };
            _ThemeButtons = new string[] { _ButtonSing, _ButtonParty, _ButtonJukebox, _ButtonStatistics, _ButtonOptions, _ButtonProfiles, _ButtonExit };
            _ThemeTexts = new string[] { _TextRelease, _TextWarningProfiles };
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            _Texts[_TextRelease].Text = CSettings.GetFullVersionText();
            _Texts[_TextRelease].Visible = true;
            _Statics[_StaticWarningProfiles].Visible = false;
            _Texts[_TextWarningProfiles].Visible = false;
            _SelectElement(_Buttons[_ButtonSing]);
            _HideQueueLayout();
            _QueueLayoutActive = false;
            _UpdateWebQueue();
        }

        public override void ReloadSkin()
        {
            base.ReloadSkin();
            _QueueLayoutActive = false;
            _UpdateWebQueue();
        }

        public override void OnShow()
        {
            base.OnShow();
            _UpdateWebQueue();
        }

        public override bool HandleInput(SKeyEvent keyEvent)
        {
            var wasWebQueueSelected = _IsWebQueueSelected();
            base.HandleInput(keyEvent);

            if (wasWebQueueSelected && keyEvent.Key == Keys.Left && _Buttons[_ButtonSing].Selectable)
            {
                _SelectElement(_Buttons[_ButtonSing]);
            }

            if (keyEvent.KeyPressed) { }
            else
            {
                switch (keyEvent.Key)
                {
                    case Keys.O:
                        CGraphics.FadeTo(EScreen.OptionsGame);
                        _LeaveScreen();
                        break;

                    case Keys.S:
                        if (CProfiles.NumProfiles > 0)
                        {
                            CGraphics.FadeTo(EScreen.Song);
                        }

                        _LeaveScreen();
                        break;

                    case Keys.C:
                        CGraphics.FadeTo(EScreen.Credits);
                        _LeaveScreen();
                        break;

                    case Keys.T:
                        CGraphics.FadeTo(EScreen.Test);
                        _LeaveScreen();
                        break;

                    case Keys.Enter:
                        if (_Buttons[_ButtonSing].Selected)
                        {
                            CParty.SetNormalGameMode();
                            CGraphics.FadeTo(EScreen.Song);
                            _LeaveScreen();
                        }

                        if (_Buttons[_ButtonParty].Selected)
                        {
                            CGraphics.FadeTo(EScreen.Party);
                            _LeaveScreen();
                        }

                        if (_Buttons[_ButtonJukebox].Selected)
                        {
                            CGraphics.FadeTo(EScreen.Jukebox);
                            _LeaveScreen();
                        }

                        if (_Buttons[_ButtonStatistics].Selected)
                        {
                            CGraphics.FadeTo(EScreen.Statistics);
                            _LeaveScreen();
                        }

                        if (_Buttons[_ButtonOptions].Selected)
                        {
                            CGraphics.FadeTo(EScreen.OptionsGame);
                            _LeaveScreen();
                        }

                        if (_Buttons[_ButtonProfiles].Selected)
                        {
                            CGraphics.FadeTo(EScreen.Profiles);
                            _LeaveScreen();
                        }

                        if (_IsWebQueueSelected())
                        {
                            _OpenWebQueue();
                        }

                        if (_Buttons[_ButtonExit].Selected)
                        {
                            return false;
                        }

                        break;

                    case Keys.Escape:
                        _SelectElement(_Buttons[_ButtonExit]);
                        break;
                }
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            base.HandleMouse(mouseEvent);

            if (mouseEvent.LB && _IsMouseOverCurSelection(mouseEvent))
            {
                if (_Buttons[_ButtonSing].Selected)
                {
                    CParty.SetNormalGameMode();
                    CGraphics.FadeTo(EScreen.Song);
                    _LeaveScreen();
                }

                if (_Buttons[_ButtonParty].Selected)
                {
                    CGraphics.FadeTo(EScreen.Party);
                    _LeaveScreen();
                }

                if (_Buttons[_ButtonJukebox].Selected)
                {
                    CGraphics.FadeTo(EScreen.Jukebox);
                    _LeaveScreen();
                }

                if (_Buttons[_ButtonStatistics].Selected)
                {
                    CGraphics.FadeTo(EScreen.Statistics);
                    _LeaveScreen();
                }

                if (_Buttons[_ButtonOptions].Selected)
                {
                    CGraphics.FadeTo(EScreen.OptionsGame);
                    _LeaveScreen();
                }

                if (_Buttons[_ButtonProfiles].Selected)
                {
                    CGraphics.FadeTo(EScreen.Profiles);
                    _LeaveScreen();
                }

                if (_IsWebQueueSelected())
                {
                    _OpenWebQueue();
                }

                if (_Buttons[_ButtonExit].Selected)
                {
                    return false;
                }
            }

            return true;
        }

        public override bool UpdateGame()
        {
            if (_InfoTimer.ElapsedMilliseconds > _InfoRefreshIntervalMs)
            {
                _UpdateWebQueue();
            }

            var profileOK = CProfiles.NumProfiles > 0;
            _Statics[_StaticWarningProfiles].Visible = !profileOK;
            _Texts[_TextWarningProfiles].Visible = !profileOK;
            _Buttons[_ButtonSing].Selectable = profileOK;
            _Buttons[_ButtonParty].Selectable = profileOK;
            _Buttons[_ButtonSing].Visible = profileOK;
            _Buttons[_ButtonParty].Visible = profileOK;
            _Buttons[_ButtonJukebox].Selectable = profileOK;
            _Buttons[_ButtonJukebox].Visible = profileOK;
            if (_Buttons.ContainsKey(_ButtonWebQueue))
            {
                _Buttons[_ButtonWebQueue].Selectable = profileOK;
            }

            if (_Texts[_TextWarningProfiles].Visible && !_HasPlayedWarningSound)
            {
                _WarningStream = CScreenMain.PlaySound(ESounds.Warning, CConfig.SoundEffectVolume);
                _HasPlayedWarningSound = true;
            }

            return true;
        }

        private bool _IsWebQueueSelected()
        {
            return _Buttons.ContainsKey(_ButtonWebQueue) && _Buttons[_ButtonWebQueue].Selected;
        }

        private void _OpenWebQueue()
        {
            CParty.SetNormalGameMode();
            CWebQueue.Open(EScreen.Main);
            _LeaveScreen();
        }

        private void _UpdateWebQueue()
        {
            _InfoTimer.Restart();
            var showQueue = _Buttons.ContainsKey(_ButtonWebQueue) && CConfig.Config.Server.ShowQueueInMainMenu == EOffOn.TR_CONFIG_ON;
            var serverRunning = CWebServer.IsServerRunning();

            if (_Buttons.ContainsKey(_ButtonWebQueue))
            {
                if (!showQueue && _Buttons[_ButtonWebQueue].Selected)
                {
                    _SelectElement(_Buttons[_ButtonSing]);
                }

                _Buttons[_ButtonWebQueue].Visible = showQueue;
            }

            if (_Statics.ContainsKey(_StaticServerQR))
            {
                _Statics[_StaticServerQR].Visible = showQueue && serverRunning;
                _Statics[_StaticServerQR].Texture = showQueue && serverRunning ? CPopupScreenServerQR.GetServerQR() : null;
            }

            _SetTextVisible(_TextServerOff, showQueue && !serverRunning);
            _SetTextVisible(_TextServerOffInfo, showQueue && !serverRunning);

            _SetQueueLayout(showQueue);
        }

        private void _SetTextVisible(string name, bool visible)
        {
            if (_Texts.ContainsKey(name))
            {
                _Texts[name].Visible = visible;
            }
        }

        private void _HideQueueLayout()
        {
            foreach (var name in _ThemeButtons)
            {
                if (_Buttons.ContainsKey(name + _QueueLayoutSuffix))
                {
                    _Buttons[name + _QueueLayoutSuffix].Visible = false;
                }
            }

            foreach (var name in new string[] { _StaticLogo, _StaticWarningProfiles })
            {
                if (_Statics.ContainsKey(name + _QueueLayoutSuffix))
                {
                    _Statics[name + _QueueLayoutSuffix].Visible = false;
                }
            }

            _SetTextVisible(_TextWarningProfiles + _QueueLayoutSuffix, false);
        }

        private void _SetQueueLayout(bool active)
        {
            if (_QueueLayoutActive == active)
            {
                return;
            }

            _QueueLayoutActive = active;
            foreach (var name in _ThemeButtons)
            {
                _Buttons[name].ReloadSkin();
                if (active && _Buttons.ContainsKey(name + _QueueLayoutSuffix))
                {
                    var layout = _Buttons[name + _QueueLayoutSuffix];
                    _Buttons[name].MaxRect = layout.MaxRect;
                    _CopyTextLayout(layout.Text, _Buttons[name].Text);
                }
            }

            foreach (var name in new string[] { _StaticLogo, _StaticWarningProfiles })
            {
                if (!_Statics.ContainsKey(name))
                {
                    continue;
                }

                _Statics[name].ReloadSkin();
                if (active && _Statics.ContainsKey(name + _QueueLayoutSuffix))
                {
                    _Statics[name].MaxRect = _Statics[name + _QueueLayoutSuffix].MaxRect;
                }
            }

            _Texts[_TextWarningProfiles].ReloadSkin();
            if (active && _Texts.ContainsKey(_TextWarningProfiles + _QueueLayoutSuffix))
            {
                _CopyTextLayout(_Texts[_TextWarningProfiles + _QueueLayoutSuffix], _Texts[_TextWarningProfiles]);
            }
        }

        private static void _CopyTextLayout(CText source, CText target)
        {
            target.MaxRect = source.MaxRect;
            target.Font = new CFont(source.Font);
        }

        private void _LeaveScreen()
        {
            if (_WarningStream != -1)
            {
                CSound.Close(_WarningStream);
                _WarningStream = -1;
            }
        }
    }
}