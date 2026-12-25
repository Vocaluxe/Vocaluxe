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
using System.Drawing;
using System.Linq;
using VocaluxeLib.Draw;
using VocaluxeLib.Songs;

namespace VocaluxeLib.Menu.SingNotes
{
    public class CNoteBars
    {
        private readonly SThemeSingBar _Theme;
        private readonly int _PartyModeId;
        private readonly int _Player;
        public readonly SRectF Rect;
        private readonly SColorF _Color;
        private readonly SColorF _NoteLinesColor;
        private readonly SColorF _NoteBaseColor;
        public float Alpha = 1;
        public bool ToneHelperVisible = true;
        private readonly CSongLine[] _Lines;

        /// <summary>
        ///     Height of one line (tone)
        /// </summary>
        private readonly float _NoteLineHeight;
        /// <summary>
        ///     Additional height of a note according to selected difficulty
        /// </summary>
        private readonly float _AddNoteHeight;

        private int _CurrentLine = -1;

        private readonly Stopwatch _Timer = new Stopwatch();
        private readonly List<CParticleEffect> _GoldenStars = new List<CParticleEffect>();
        private readonly List<CParticleEffect> _Flares = new List<CParticleEffect>();
        private readonly List<CParticleEffect> _PerfectNoteEffect = new List<CParticleEffect>();
        private readonly List<CParticleEffect> _PerfectLineTwinkle = new List<CParticleEffect>();

        public CNoteBars(int partyModeId, int player, SRectF rect, SThemeSingBar theme)
        {
            _Player = player;
            _Theme = theme;
            _PartyModeId = partyModeId;
            Rect = rect;

            _Color = CBase.Themes.GetPlayerColor(player + 1);

            if (!CBase.Themes.GetColor("NoteLinesColor", _PartyModeId, out _NoteLinesColor))
            {
                _NoteLinesColor = new SColorF(Color.Gray, 0.5f);
            }

            if (!CBase.Themes.GetColor("NoteBaseColor", _PartyModeId, out _NoteBaseColor))
            {
                _NoteBaseColor = new SColorF(Color.White);
            }

            var playerData = CBase.Game.GetPlayers()[player];
            _Lines = CBase.Game.GetSong().Notes.GetVoice(playerData.VoiceNr).Lines;
            _NoteLineHeight = Rect.H / CBase.Settings.GetNumNoteLines();
            _AddNoteHeight = _NoteLineHeight / 2f * (2f - (int)CBase.Profiles.GetDifficulty(playerData.ProfileId));
        }

        public void SetLine(int line)
        {
            if (_CurrentLine == line)
            {
                return;
            }

            _CurrentLine = line;
            _GoldenStars.Clear();
            _Flares.Clear();
            _PerfectNoteEffect.Clear();

            foreach (var note in _Lines[_CurrentLine].Notes.Where(note => note.IsGoldenNote))
            {
                _AddGoldenNote(_GetNoteRect(note));
            }
        }

        public void Draw()
        {
            if (_CurrentLine == -1 || _CurrentLine >= _Lines.Length)
            {
                return;
            }

            var line = _Lines[_CurrentLine];

            if (CBase.Config.GetDrawNoteLines() == EOffOn.TR_CONFIG_ON)
            {
                _DrawNoteLines(new SColorF(_NoteLinesColor, _NoteLinesColor.A * Alpha));
            }

            float beats = line.LastNoteBeat - line.FirstNoteBeat + 1;

            var color = new SColorF(_Color, _Color.A * Alpha);

            foreach (var note in line.Notes)
            {
                if (note.Type != ENoteType.Freestyle)
                {
                    var rect = _GetNoteRect(note);

                    _DrawNoteBG(rect, color, note.IsRapNote);
                    _DrawNoteBase(rect, new SColorF(_NoteBaseColor, _NoteBaseColor.A * Alpha), 1f, note.IsRapNote);
                }
            }

            if (ToneHelperVisible && CBase.Config.GetDrawToneHelper() == EOffOn.TR_CONFIG_ON)
            {
                _DrawToneHelper(line, (CBase.Game.GetMidRecordedBeat() - line.FirstNoteBeat) / beats * Rect.W);
            }

            var sungLines = CBase.Game.GetPlayers()[_Player].SungLines;
            if (_CurrentLine >= 0 && _CurrentLine < sungLines.Count)
            {
                foreach (var note in sungLines[_CurrentLine].Notes)
                {
                    var rect = _GetNoteRect(note);
                    if (note.EndBeat == CBase.Game.GetRecordedBeat())
                    {
                        rect.W -= (1 - (CBase.Game.GetMidRecordedBeat() - CBase.Game.GetRecordedBeat())) * Rect.W / beats;
                    }

                    var factor = note.Hit ? 1f : 0.6f;

                    _DrawNoteFill(rect, color, factor, note.IsRapNote);

                    if (note.EndBeat >= CBase.Game.GetRecordedBeat() && note.Hit && note.IsGoldenNote)
                    {
                        var re = rect;
                        re.W = (CBase.Game.GetMidRecordedBeat() - note.StartBeat) / beats * Rect.W;
                        _AddFlare(re);
                    }

                    if (note.Perfect && !note.PerfectDrawn && note.EndBeat < CBase.Game.GetRecordedBeat())
                    {
                        _AddPerfectNote(rect);
                        note.PerfectDrawn = true;
                    }
                }
            }

            if (sungLines.Count > 0 && sungLines[sungLines.Count - 1].PerfectLine)
            {
                _AddPerfectLine();
                sungLines[sungLines.Count - 1].PerfectLine = false;
            }

            _Flares.RemoveAll(el => !el.IsAlive);
            _PerfectNoteEffect.RemoveAll(el => !el.IsAlive);
            _PerfectLineTwinkle.RemoveAll(el => !el.IsAlive);

            foreach (var perfline in _PerfectLineTwinkle)
            {
                perfline.Draw();
            }

            foreach (var stars in _GoldenStars)
            {
                stars.Alpha = Alpha;
                stars.Draw();
            }

            foreach (var flare in _Flares)
            {
                flare.Draw();
            }

            foreach (var perfnote in _PerfectNoteEffect)
            {
                perfnote.Draw();
            }
        }

        private SRectF _GetNoteRect(CBaseNote note)
        {
            var line = _Lines[_CurrentLine];
            float beats = line.LastNoteBeat - line.FirstNoteBeat + 1;
            var width = note.Duration * Rect.W / beats;
            var linePosition = note.IsRapNote ? (CBase.Settings.GetNumNoteLines() - 1) / 2f : CBase.Settings.GetNumNoteLines() - 1 - (note.Tone - line.BaseLine) / 2f;
            var y = Rect.Y + linePosition * _NoteLineHeight - _AddNoteHeight / 2;
            var height = _NoteLineHeight + _AddNoteHeight;

            var noteRect = new SRectF(
                Rect.X + (note.StartBeat - line.FirstNoteBeat) * Rect.W / beats,
                y,
                width,
                height,
                Rect.Z
            );
            return noteRect;
        }

        private void _DrawNoteLines(SColorF color)
        {
            var lineRect = Rect;
            lineRect.H = 1.5f;
            for (var i = 0; i < CBase.Settings.GetNumNoteLines(); i++)
            {
                lineRect.Y = Rect.Y + Rect.H / CBase.Settings.GetNumNoteLines() * (i + 1) - lineRect.H / 2;
                CBase.Drawing.DrawRect(color, lineRect, false);
            }
        }

        private void _DrawToneHelper(CSongLine line, float offsetX)
        {
            var tonePlayer = CBase.Record.GetToneAbs(_Player);
            var noteIndex = line.FindPreviousNote(CBase.Game.GetCurrentBeat()).Clamp(0, line.Notes.Count() - 1);
            if (line.Notes[noteIndex].IsRapNote)
            {
                return;
            }

            var note = line.Notes[noteIndex].Tone;

            while (tonePlayer - note < -6)
            {
                tonePlayer += 12;
            }

            while (tonePlayer - note > 6)
            {
                tonePlayer -= 12;
            }

            if (offsetX < 0f)
            {
                offsetX = 0f;
            }

            if (offsetX > Rect.W)
            {
                offsetX = Rect.W;
            }

            var drawRect = new SRectF(
                Rect.X - _NoteLineHeight + offsetX,
                Rect.Y + _NoteLineHeight * (CBase.Settings.GetNumNoteLines() - 1 - (tonePlayer - line.BaseLine) / 2f),
                _NoteLineHeight,
                _NoteLineHeight,
                Rect.Z
            );

            var color = new SColorF(_Color, _Color.A * Alpha);

            var toneHelper = CBase.Themes.GetSkinTexture(_Theme.SkinToneHelper, _PartyModeId);
            CBase.Drawing.DrawTexture(toneHelper, drawRect, color, false);
        }

        private static void _DrawNote(SRectF rect, SColorF color, CTextureRef noteBegin, CTextureRef noteMiddle, CTextureRef noteEnd, float factor)
        {
            if (factor <= 0)
            {
                return;
            }

            //Width-related variables rounded and then floored to prevent 1px gaps in notes
            rect.X = (float)Math.Round(rect.X);
            rect.W = (float)Math.Round(rect.W);

            var dh = (int)((1f - factor) * rect.H / 2);
            var dw = (int)Math.Min(dh, rect.W / 2);

            var noteRect = new SRectF(rect.X + dw, rect.Y + dh, rect.W - 2 * dw, rect.H - 2 * dh, rect.Z);

            //Width of each of the ends (round parts)
            //Need 2 of them so use minimum
            var endsW = (int)Math.Min(noteRect.H * noteBegin.OrigAspect, noteRect.W / 2);

            CBase.Drawing.DrawTexture(noteBegin, new SRectF(noteRect.X, noteRect.Y, endsW, noteRect.H, noteRect.Z), color, false);

            var middleRect = new SRectF(noteRect.X + endsW, noteRect.Y, noteRect.W - 2 * endsW, noteRect.H, noteRect.Z);

            var midW = (int)Math.Round(noteRect.H * noteMiddle.OrigAspect);

            var midCount = (int)middleRect.W / midW;

            for (var i = 0; i < midCount; ++i)
            {
                CBase.Drawing.DrawTexture(noteMiddle, new SRectF(middleRect.X + i * midW, noteRect.Y, midW, noteRect.H, noteRect.Z), color, false);
            }

            var lastMidRect = new SRectF(middleRect.X + midCount * midW, noteRect.Y, middleRect.W - midCount * midW, noteRect.H, noteRect.Z);

            CBase.Drawing.DrawTexture(noteMiddle, new SRectF(middleRect.X + midCount * midW, middleRect.Y, midW, middleRect.H, middleRect.Z), color, lastMidRect, false, false);

            CBase.Drawing.DrawTexture(noteEnd, new SRectF(noteRect.X + noteRect.W - endsW, noteRect.Y, endsW, noteRect.H, noteRect.Z), color, false);
        }

        private void _DrawNoteBase(SRectF rect, SColorF color, float factor, bool isRapNote = false)
        {
            var noteBegin = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapLeft : _Theme.SkinLeft, _PartyModeId);
            var noteMiddle = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapMiddle : _Theme.SkinMiddle, _PartyModeId);
            var noteEnd = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapRight : _Theme.SkinRight, _PartyModeId);

            _DrawNote(rect, color, noteBegin, noteMiddle, noteEnd, factor);
        }

        private void _DrawNoteFill(SRectF rect, SColorF color, float factor, bool isRapNote = false)
        {
            var noteBegin = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapFillLeft : _Theme.SkinFillLeft, _PartyModeId);
            var noteMiddle = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapFillMiddle : _Theme.SkinFillMiddle, _PartyModeId);
            var noteEnd = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapFillRight : _Theme.SkinFillRight, _PartyModeId);

            _DrawNote(rect, color, noteBegin, noteMiddle, noteEnd, factor);
        }

        private void _DrawNoteBG(SRectF rect, SColorF color, bool isRapNote = false)
        {
            const float period = 1500; //[ms]

            if (!_Timer.IsRunning)
            {
                _Timer.Start();
            }

            if (_Timer.ElapsedMilliseconds > period)
            {
                _Timer.Restart();
            }

            var alpha = (float)(Math.Cos(_Timer.ElapsedMilliseconds / period * Math.PI * 2) + 1) / 4 + 0.5f;

            var col = new SColorF(color, color.A * alpha);

            var noteBegin = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapBackgroundLeft : _Theme.SkinBackgroundLeft, _PartyModeId);
            var noteMiddle = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapBackgroundMiddle : _Theme.SkinBackgroundMiddle, _PartyModeId);
            var noteEnd = CBase.Themes.GetSkinTexture(isRapNote ? _Theme.SkinRapBackgroundRight : _Theme.SkinBackgroundRight, _PartyModeId);

            _DrawNote(rect, col, noteBegin, noteMiddle, noteEnd, 1f);
        }

        private void _AddGoldenNote(SRectF noteRect)
        {
            var numstars = (int)(noteRect.W * 0.25f);
            var stars = new CParticleEffect(_PartyModeId, numstars, new SColorF(Color.Yellow), noteRect, _Theme.SkinGoldenStar, 20, EParticleType.Star);
            stars.AllMonitors = false;
            _GoldenStars.Add(stars);
        }

        private void _AddFlare(SRectF noteRect)
        {
            var rect = new SRectF(noteRect.Right, noteRect.Y, 0f, noteRect.H, noteRect.Z);

            var flares = new CParticleEffect(_PartyModeId, 15, new SColorF(Color.White), rect, _Theme.SkinGoldenStar, 20, EParticleType.Flare);
            flares.AllMonitors = false;
            _Flares.Add(flares);
        }

        private void _AddPerfectNote(SRectF noteRect)
        {
            var noteBegin = CBase.Themes.GetSkinTexture(_Theme.SkinRight, _PartyModeId);
            var dx = noteRect.H * noteBegin.OrigAspect;
            if (2 * dx > noteRect.W)
            {
                dx = noteRect.W / 2;
            }

            var r = new SRectF(noteRect.Right - dx, noteRect.Y, dx * 0.5f, dx * 0.2f, noteRect.Z);

            var stars = new CParticleEffect(_PartyModeId, CBase.Game.GetRandom(2) + 1, new SColorF(Color.White), r, _Theme.SkinPerfectNoteStart, 35,
                EParticleType.PerfNoteStar);
            stars.AllMonitors = false;
            _PerfectNoteEffect.Add(stars);
        }

        private void _AddPerfectLine()
        {
            var twinkle = new CParticleEffect(_PartyModeId, 200, _Color, Rect, _Theme.SkinGoldenStar, 25, EParticleType.Twinkle);
            twinkle.AllMonitors = false;
            _PerfectLineTwinkle.Add(twinkle);
        }
    }
}