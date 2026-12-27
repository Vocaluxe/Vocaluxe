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
using VocaluxeLib.PartyModes;

namespace VocaluxeLib.Menu
{
    public abstract class CMenuParty : CMenu
    {
        private const string _TextTitle = "TextTitle";
        private const string _StaticMenuBar = "StaticMenuBar";
        private const string _PartyModeColor = "PartyModeColor";
        private const string _PartyModeIcon = "PartyModeIcon";
        private const float _TitleIconSize = 58f;
        private const float _TitleIconSpace = 18f;
        private const float _TitleLineH = 5f;

        protected IPartyMode _PartyMode;

        private CStatic _TitleIcon;
        private CPartyDuelStage _DuelStage;
        private CPartyPodium _Podium;
        private CPartySettingsPanel _SettingsPanel;

        protected virtual bool _HasSettingsPanel
        {
            get { return false; }
        }

        protected virtual int _MaxSettingsRows
        {
            get { return 0; }
        }

        public void AssignPartyMode(IPartyMode partyMode)
        {
            _PartyMode = partyMode;
            PartyModeId = partyMode.Id;
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            _DuelStage = new CPartyDuelStage(PartyModeId);
            _Podium = new CPartyPodium(PartyModeId);
            _AddTitleDecoration();
            _AddSettingsPanel();
        }

        public override void OnShow()
        {
            base.OnShow();

            _StopOverlays();
            _UpdateTitleIcon();
            if (_SettingsPanel != null)
            {
                _SettingsPanel.ApplyStyle();
                _SettingsPanel.Update();
            }
        }

        public override void OnClose()
        {
            base.OnClose();

            _StopOverlays();
        }

        public override void Draw()
        {
            if (_SettingsPanel != null)
            {
                _SettingsPanel.Update();
            }

            base.Draw();

            if (!_Active)
            {
                return;
            }

            _DuelStage.Draw();
            _Podium.Draw();
        }

        protected void _ShowDuelStage(IList<Guid> profileIds, string title, string badgeText, Action onFinished)
        {
            _DuelStage.Start(profileIds, title, badgeText, onFinished);
        }

        protected void _ShowPodium(IEnumerable<CPodiumPlace> places, string title, float delay)
        {
            _Podium.Start(places, title, delay);
        }

        protected void _UpdateOverlays()
        {
            _DuelStage.Update();
            _Podium.Update();
        }

        protected bool _HandleOverlayInput(SKeyEvent keyEvent)
        {
            if (!_DuelStage.Active && !_Podium.Active)
            {
                return false;
            }

            if (keyEvent.KeyPressed)
            {
                return true;
            }

            switch (keyEvent.Key)
            {
                case Keys.Enter:
                    _SkipOverlay();
                    break;

                case Keys.Back:
                case Keys.Escape:
                    _CancelOverlay();
                    break;
            }

            return true;
        }

        protected bool _HandleOverlayMouse(SMouseEvent mouseEvent)
        {
            if (!_DuelStage.Active && !_Podium.Active)
            {
                return false;
            }

            if (mouseEvent.LB)
            {
                _SkipOverlay();
            }
            else if (mouseEvent.RB)
            {
                _CancelOverlay();
            }

            return true;
        }

        private void _SkipOverlay()
        {
            if (_DuelStage.Active)
            {
                _DuelStage.Skip();
            }
            else
            {
                _Podium.Skip();
            }
        }

        private void _CancelOverlay()
        {
            if (_DuelStage.Active)
            {
                _DuelStage.Stop();
            }
            else
            {
                _Podium.Skip();
            }
        }

        private void _StopOverlays()
        {
            _DuelStage.Stop();
            _Podium.Stop();
        }

        private void _AddTitleDecoration()
        {
            _TitleIcon = null;
            SColorF color;
            if (!_Statics.ContainsKey(_StaticMenuBar) || !_Texts.ContainsKey(_TextTitle) || !CBase.Themes.GetColor(_PartyModeColor, PartyModeId, out color))
            {
                return;
            }

            var bar = _Statics[_StaticMenuBar].Rect;
            _AddStatic(new CStatic(PartyModeId, string.Empty, color, new SRectF(bar.X, bar.Y + bar.H, bar.W, _TitleLineH, bar.Z)));
            _TitleIcon = new CStatic(PartyModeId, _PartyModeIcon, color, new SRectF(0f, bar.Y + (bar.H - _TitleIconSize) / 2, _TitleIconSize, _TitleIconSize, _Texts[_TextTitle].Z));
            _AddStatic(_TitleIcon);
        }

        private void _AddSettingsPanel()
        {
            _SettingsPanel = null;
            SColorF color;
            if (!_HasSettingsPanel || !CBase.Themes.GetColor(_PartyModeColor, PartyModeId, out color))
            {
                return;
            }

            _SettingsPanel = new CPartySettingsPanel(PartyModeId, color, _SelectSlides, _Texts.Where(text => text != _Texts[_TextTitle]), _MaxSettingsRows);
            foreach (var element in _SettingsPanel.Statics)
            {
                _AddStatic(element);
            }
        }

        private void _UpdateTitleIcon()
        {
            if (_TitleIcon != null)
            {
                var title = _Texts[_TextTitle];
                title.Text = title.Text;
                _TitleIcon.X = title.Rect.X - _TitleIconSpace - _TitleIconSize;
            }
        }
    }
}
