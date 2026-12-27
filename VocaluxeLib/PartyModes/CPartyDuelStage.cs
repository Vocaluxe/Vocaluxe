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
using VocaluxeLib.Menu;

namespace VocaluxeLib.PartyModes
{
    public class CPartyDuelStage
    {
        private class CSide
        {
            public CStatic Background;
            public CStatic Avatar;
            public CText Name;
            public SRectF BackgroundRect;
            public SRectF AvatarRect;
            public float NameY;
            public float OffsetX;
            public float OffsetY;
        }

        private const float _Z = -20f;
        private const float _SlideDuration = 550f;
        private const float _BadgeDelay = 400f;
        private const float _BadgeDuration = 450f;
        private const float _Duration = 2600f;
        private const float _MinSkipTime = 350f;
        private const float _HalfOverlap = 120f;
        private const float _BadgeSize = 190f;

        private static readonly SColorF _White = new SColorF(1f, 1f, 1f, 1f);
        private static readonly SColorF _BadgeColor = new SColorF(1f, 0.76f, 0.1f, 1f);
        private static readonly SColorF _BadgeTextColor = new SColorF(0.05f, 0.04f, 0.14f, 1f);
        private static readonly SColorF _TitleBarColor = new SColorF(0.05f, 0.04f, 0.14f, 0.85f);

        private readonly int _PartyModeId;
        private readonly Stopwatch _Timer = new Stopwatch();
        private readonly List<CSide> _Sides = new List<CSide>();
        private CStatic _TitleBar;
        private CText _Title;
        private CStatic _Badge;
        private CText _BadgeText;
        private Action _OnFinished;

        public bool Active { get; private set; }

        public CPartyDuelStage(int partyModeId)
        {
            _PartyModeId = partyModeId;
        }

        public void Start(IList<Guid> profileIds, string title, string badgeText, Action onFinished)
        {
            _OnFinished = onFinished;
            _Sides.Clear();
            for (var i = 0; i < profileIds.Count; i++)
            {
                _Sides.Add(profileIds.Count == 2 ? _CreateHalf(profileIds[i], i) : _CreateColumn(profileIds[i], i, profileIds.Count));
            }

            float renderW = CBase.Settings.GetRenderW();
            float renderH = CBase.Settings.GetRenderH();
            _TitleBar = new CStatic(_PartyModeId, string.Empty, _TitleBarColor, new SRectF(0f, 60f, renderW, 80f, _Z - 2f));
            _Title = _CreateText(title, renderW / 2, 78f, 44f, renderW - 200f, _White, _Z - 3f);

            _Badge = null;
            _BadgeText = null;
            if (profileIds.Count == 2)
            {
                _Badge = new CStatic(_PartyModeId, "PartyCircle", _BadgeColor,
                    new SRectF((renderW - _BadgeSize) / 2, (renderH - _BadgeSize) / 2, _BadgeSize, _BadgeSize, _Z - 4f));
                _BadgeText = _CreateText(badgeText, renderW / 2, 0f, 90f, _BadgeSize - 30f, _BadgeTextColor, _Z - 5f);
                _BadgeText.Font = new CFont("Normal", EStyle.Bold, _BadgeText.Font.Height);
                _BadgeText.Y = (renderH - _BadgeText.Font.Height) / 2;
            }

            Active = true;
            _Timer.Restart();
        }

        public void Stop()
        {
            Active = false;
            _OnFinished = null;
            _Timer.Stop();
        }

        public void Skip()
        {
            if (_Timer.ElapsedMilliseconds < _MinSkipTime)
            {
                return;
            }

            if (_OnFinished == null)
            {
                Stop();
                return;
            }

            _Finish();
        }

        public void Update()
        {
            if (Active && _OnFinished != null && _Timer.ElapsedMilliseconds >= _Duration)
            {
                _Finish();
            }
        }

        public void Draw()
        {
            if (!Active)
            {
                return;
            }

            var time = (float)_Timer.ElapsedMilliseconds;
            var slide = 1f - CPartyEasing.EaseOut(CPartyEasing.Progress(time, 0f, _SlideDuration));
            var pulse = 1f + 0.02f * (float)Math.Sin(time / 1000.0 * Math.PI * 1.6);
            for (var i = _Sides.Count - 1; i >= 0; i--)
            {
                _DrawSide(_Sides[i], slide, pulse);
            }

            _TitleBar.Alpha = 1f - slide;
            _TitleBar.Draw();
            _Title.Alpha = 1f - slide;
            _Title.Draw();

            if (_Badge == null || time < _BadgeDelay)
            {
                return;
            }

            var scale = CPartyEasing.EaseOutBack(CPartyEasing.Progress(time, _BadgeDelay, _BadgeDuration));
            _Badge.Draw(EAspect.Stretch, Math.Max(0.01f, scale));
            if (scale > 0.6f)
            {
                _BadgeText.Draw();
            }
        }

        private void _Finish()
        {
            var onFinished = _OnFinished;
            _OnFinished = null;
            onFinished();
        }

        private static void _DrawSide(CSide side, float slide, float pulse)
        {
            var dx = side.OffsetX * slide;
            var dy = side.OffsetY * slide;
            side.Background.MaxRect = _Move(side.BackgroundRect, dx, dy);
            side.Background.Draw();

            side.Avatar.MaxRect = _Move(side.AvatarRect, dx * 1.4f, dy * 1.4f).Scale(pulse);
            side.Avatar.Draw();

            side.Name.Y = side.NameY + dy;
            side.Name.Alpha = 1f - slide;
            side.Name.Draw();
        }

        private static SRectF _Move(SRectF rect, float dx, float dy)
        {
            return new SRectF(rect.X + dx, rect.Y + dy, rect.W, rect.H, rect.Z);
        }

        private CSide _CreateHalf(Guid profileId, int index)
        {
            float renderW = CBase.Settings.GetRenderW();
            float renderH = CBase.Settings.GetRenderH();
            var width = renderW / 2 + _HalfOverlap;
            var background = new SRectF(index == 0 ? 0f : renderW - width, 0f, width, renderH, _Z - 0.1f * (1 - index));
            var centerX = index == 0 ? renderW * 0.23f : renderW * 0.77f;
            return _CreateSide(profileId, index, index == 0 ? "PartyStageLeft" : "PartyStageRight", background, centerX, 430f, 72f, 700f,
                index == 0 ? -width : width, 0f);
        }

        private CSide _CreateColumn(Guid profileId, int index, int count)
        {
            var width = (float)CBase.Settings.GetRenderW() / count;
            float renderH = CBase.Settings.GetRenderH();
            var background = new SRectF(index * width, 0f, width, renderH, _Z);
            return _CreateSide(profileId, index, string.Empty, background, (index + 0.5f) * width, Math.Min(430f, width - 80f), 54f, width - 30f, 0f,
                index % 2 == 0 ? -renderH : renderH);
        }

        private CSide _CreateSide(Guid profileId, int index, string skin, SRectF background, float centerX, float avatarSize, float nameH, float nameW, float offsetX, float offsetY)
        {
            var color = CBase.Themes.GetPlayerColor(index + 1);
            var avatarRect = new SRectF(centerX - avatarSize / 2, (CBase.Settings.GetRenderH() - avatarSize) / 2 - 20f, avatarSize, avatarSize, _Z - 1f);
            var side = new CSide
            {
                Background = new CStatic(_PartyModeId, skin, new SColorF(color.R, color.G, color.B, 1f), background),
                Avatar = new CStatic(_PartyModeId, CBase.Profiles.GetAvatar(profileId), _White, avatarRect) { Aspect = EAspect.Crop },
                BackgroundRect = background,
                AvatarRect = avatarRect,
                NameY = avatarRect.Y + avatarSize + 45f,
                OffsetX = offsetX,
                OffsetY = offsetY
            };
            side.Name = _CreateText(CBase.Profiles.GetPlayerName(profileId), centerX, side.NameY, nameH, nameW, _White, _Z - 1.5f);
            return side;
        }

        private CText _CreateText(string text, float x, float y, float h, float maxW, SColorF color, float z)
        {
            return new CText(x, y, z, h, maxW, EAlignment.Center, EStyle.Bold, "Outline", color, text, _PartyModeId);
        }
    }
}
