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
using System.Linq;
using VocaluxeLib.Menu;

namespace VocaluxeLib.PartyModes
{
    public class CPodiumPlace
    {
        public readonly List<Guid> ProfileIds = new List<Guid>();
        public string Name;
        public string Info;
    }

    public class CPartyPodium
    {
        private class CStep
        {
            public CStatic Block;
            public CStatic Medal;
            public List<CStatic> Avatars;
            public List<SRectF> AvatarRects;
            public CText Name;
            public CText Info;
            public SRectF BlockRect;
            public float Start;
        }

        private class CConfetti
        {
            public float X;
            public float Speed;
            public float Delay;
            public float Size;
            public float Phase;
            public SColorF Color;
        }

        private const float _Z = -20f;
        private const int _MaxPlaces = 3;
        private const int _NumConfetti = 90;
        private const float _BlockW = 400f;
        private const float _BlockSpace = 20f;
        private const float _BlockBottom = 900f;
        private const float _AvatarAreaH = 240f;
        private const float _FadeDuration = 400f;
        private const float _FirstStepDelay = 500f;
        private const float _StepDelay = 900f;
        private const float _RiseDuration = 700f;
        private const float _PopDuration = 600f;

        private static readonly SColorF _White = new SColorF(1f, 1f, 1f, 1f);
        private static readonly SColorF _Gold = new SColorF(1f, 0.8f, 0f, 1f);
        private static readonly SColorF _BackgroundColor = new SColorF(0.06f, 0.04f, 0.17f, 0.95f);
        private readonly float[] _BlockHeights = new float[] { 360f, 270f, 200f };

        private readonly SColorF[] _BlockColors = new SColorF[]
            { new SColorF(0.95f, 0.65f, 0.05f, 1f), new SColorF(0.55f, 0.6f, 0.72f, 1f), new SColorF(0.72f, 0.4f, 0.18f, 1f) };

        private readonly int _PartyModeId;
        private readonly Stopwatch _Timer = new Stopwatch();
        private readonly List<CStep> _Steps = new List<CStep>();
        private readonly List<CConfetti> _Confetti = new List<CConfetti>();
        private CStatic _Background;
        private CStatic _Button;
        private CText _ButtonText;
        private CText _Title;
        private CText _Winner;
        private float _WinnerHeight;
        private float _Delay;
        private float _SkippedTime;
        private bool _Started;
        private bool _ApplausePlayed;
        private int _ApplauseStream = -1;

        public bool Pending { get; private set; }

        public bool Active
        {
            get { return Pending && _Started; }
        }

        private float _Time
        {
            get { return _Timer.ElapsedMilliseconds + _SkippedTime; }
        }

        private float _WinnerTime
        {
            get { return _FirstStepDelay + (_Steps.Count - 1) * _StepDelay + _RiseDuration; }
        }

        public CPartyPodium(int partyModeId)
        {
            _PartyModeId = partyModeId;
        }

        public void Start(IEnumerable<CPodiumPlace> places, string title, float delay)
        {
            Stop();

            var shownPlaces = places.Where(place => place.ProfileIds.Count > 0).Take(_MaxPlaces).ToList();
            if (shownPlaces.Count == 0)
            {
                return;
            }

            float renderW = CBase.Settings.GetRenderW();
            float renderH = CBase.Settings.GetRenderH();
            _Steps.Clear();
            for (var i = shownPlaces.Count - 1; i >= 0; i--)
            {
                _Steps.Add(_CreateStep(shownPlaces[i], i, shownPlaces.Count));
            }

            _Background = new CStatic(_PartyModeId, string.Empty, _BackgroundColor, new SRectF(0f, 0f, renderW, renderH, _Z));
            _Title = _CreateText(title, renderW / 2, 45f, 44f, renderW - 200f, _White, _Z - 5f);
            _WinnerHeight = 90f;
            _Winner = _CreateText(shownPlaces[0].Name, renderW / 2, 105f, _WinnerHeight, renderW - 200f, _Gold, _Z - 5f);
            _Button = new CStatic(_PartyModeId, "Button", _White, new SRectF((renderW - 225f) / 2, 960f, 225f, 75f, _Z - 5f));
            _ButtonText = _CreateText("TR_BUTTON_NEXT", renderW / 2, 0f, 40f, 200f, _White, _Z - 6f);
            _ButtonText.Y = _Button.Y + (_Button.H - _ButtonText.Rect.H) / 2;
            _CreateConfetti(renderW);

            _Delay = delay;
            _SkippedTime = 0f;
            _Started = false;
            _ApplausePlayed = false;
            Pending = true;
            _Timer.Restart();
        }

        public void Stop()
        {
            Pending = false;
            _Timer.Stop();
            if (_ApplauseStream >= 0)
            {
                CBase.Sound.Fade(_ApplauseStream, 0, 0.5f, EStreamAction.Close);
                _ApplauseStream = -1;
            }
        }

        public void Skip()
        {
            if (_Time < _WinnerTime)
            {
                _SkippedTime += _WinnerTime - _Time;
                return;
            }

            if (_Time >= _WinnerTime + _PopDuration)
            {
                Stop();
            }
        }

        public void Update()
        {
            if (!Pending)
            {
                return;
            }

            if (!_Started && _Timer.ElapsedMilliseconds >= _Delay)
            {
                _Started = true;
                _Timer.Restart();
            }

            if (_Started && !_ApplausePlayed && _Time >= _WinnerTime)
            {
                _ApplausePlayed = true;
                _ApplauseStream = CBase.Sound.PlayApplause();
            }
        }

        public void Draw()
        {
            if (!Active)
            {
                return;
            }

            var time = _Time;
            _Background.Alpha = CPartyEasing.Progress(time, 0f, _FadeDuration);
            _Background.Draw();
            _Title.Alpha = _Background.Alpha;
            _Title.Draw();

            foreach (var step in _Steps)
            {
                _DrawStep(step, time);
            }

            if (time < _WinnerTime)
            {
                return;
            }

            var pop = CPartyEasing.EaseOutBack(CPartyEasing.Progress(time, _WinnerTime, _PopDuration));
            _Winner.Font.Height = _WinnerHeight * (0.3f + 0.7f * pop);
            _Winner.Draw();
            _DrawConfetti(time - _WinnerTime);

            _Button.Alpha = CPartyEasing.Progress(time, _WinnerTime + _PopDuration, _FadeDuration);
            _ButtonText.Alpha = _Button.Alpha;
            _Button.Draw();
            _ButtonText.Draw();
        }

        private static void _DrawStep(CStep step, float time)
        {
            var rise = CPartyEasing.EaseOut(CPartyEasing.Progress(time, step.Start, _RiseDuration));
            if (rise <= 0f)
            {
                return;
            }

            var rect = step.BlockRect;
            var offset = rect.H * (1f - rise);
            step.Block.MaxRect = new SRectF(rect.X, rect.Y + offset, rect.W, rect.H * rise, rect.Z);
            step.Block.Draw();

            for (var i = 0; i < step.Avatars.Count; i++)
            {
                var avatarRect = step.AvatarRects[i];
                step.Avatars[i].MaxRect = new SRectF(avatarRect.X, avatarRect.Y + offset, avatarRect.W, avatarRect.H, avatarRect.Z);
                step.Avatars[i].Alpha = rise;
                step.Avatars[i].Draw();
            }

            if (rise < 0.75f)
            {
                return;
            }

            var alpha = (rise - 0.75f) * 4f;
            step.Medal.Alpha = alpha;
            step.Medal.Draw();
            step.Name.Alpha = alpha;
            step.Name.Draw();
            step.Info.Alpha = alpha;
            step.Info.Draw();
        }

        private void _DrawConfetti(float time)
        {
            var height = CBase.Settings.GetRenderH() + 60f;
            foreach (var confetti in _Confetti)
            {
                var fallTime = time - confetti.Delay;
                if (fallTime < 0f)
                {
                    continue;
                }

                var y = fallTime * confetti.Speed % height - 30f;
                var x = confetti.X + 35f * (float)Math.Sin(fallTime / 600f + confetti.Phase);
                var rect = new SRectF(x, y, confetti.Size, confetti.Size * 0.6f, _Z - 4f) { Rotation = (fallTime * 0.2f + confetti.Phase * 57f) % 360f };
                CBase.Drawing.DrawRect(confetti.Color, rect);
            }
        }

        private void _CreateConfetti(float renderW)
        {
            _Confetti.Clear();
            for (var i = 0; i < _NumConfetti; i++)
            {
                var color = i % 4 == 0 ? _Gold : CBase.Themes.GetPlayerColor(i % 6 + 1);
                _Confetti.Add(new CConfetti
                {
                    X = (float)CBase.Game.GetRandomDouble() * renderW,
                    Speed = 0.18f + (float)CBase.Game.GetRandomDouble() * 0.22f,
                    Delay = (float)CBase.Game.GetRandomDouble() * 2500f,
                    Size = 14f + (float)CBase.Game.GetRandomDouble() * 14f,
                    Phase = (float)CBase.Game.GetRandomDouble() * 6f,
                    Color = new SColorF(color.R, color.G, color.B, 0.9f)
                });
            }
        }

        private CStep _CreateStep(CPodiumPlace place, int placeIndex, int numPlaces)
        {
            var centerX = CBase.Settings.GetRenderW() / 2f;
            if (numPlaces == 2)
            {
                centerX += (placeIndex == 0 ? -1 : 1) * (_BlockW + _BlockSpace) / 2;
            }
            else if (placeIndex > 0)
            {
                centerX += (placeIndex == 1 ? -1 : 1) * (_BlockW + _BlockSpace);
            }

            var height = _BlockHeights[placeIndex];
            var block = new SRectF(centerX - _BlockW / 2, _BlockBottom - height, _BlockW, height, _Z - 1f);
            var step = new CStep
            {
                Block = new CStatic(_PartyModeId, "PartyPodium", _BlockColors[placeIndex], block),
                Medal = new CStatic(_PartyModeId, "PartyMedal" + (placeIndex + 1), _White, new SRectF(centerX - 52f, block.Y + 16f, 104f, 99f, _Z - 2f)),
                Avatars = new List<CStatic>(),
                AvatarRects = new List<SRectF>(),
                Name = _CreateText(place.Name, centerX, block.Y + 118f, 40f, _BlockW - 30f, _White, _Z - 2f),
                Info = _CreateText(place.Info ?? string.Empty, centerX, block.Y + 160f, 30f, _BlockW - 30f, _White, _Z - 2f),
                BlockRect = block,
                Start = _FirstStepDelay + (numPlaces - 1 - placeIndex) * _StepDelay
            };

            var count = place.ProfileIds.Count;
            var columns = count;
            while (columns > 1 && (_BlockW / columns < _AvatarAreaH / (float)Math.Ceiling((double)count / (columns - 1))))
            {
                columns--;
            }

            var rows = (int)Math.Ceiling((double)count / columns);
            var size = Math.Min(_BlockW / columns, _AvatarAreaH / rows);
            for (var i = 0; i < count; i++)
            {
                var row = i / columns;
                var inRow = Math.Min(columns, count - row * columns);
                var x = centerX - inRow * size / 2 + i % columns * size;
                var y = block.Y - 10f - (rows - row) * size;
                var rect = new SRectF(x + 4f, y + 4f, size - 8f, size - 8f, _Z - 1.5f);
                step.AvatarRects.Add(rect);
                step.Avatars.Add(new CStatic(_PartyModeId, CBase.Profiles.GetAvatar(place.ProfileIds[i]), _White, rect) { Aspect = EAspect.Crop });
            }

            return step;
        }

        private CText _CreateText(string text, float x, float y, float h, float maxW, SColorF color, float z)
        {
            return new CText(x, y, z, h, maxW, EAlignment.Center, EStyle.Bold, "Outline", color, text, _PartyModeId);
        }
    }
}
