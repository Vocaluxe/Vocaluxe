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
using VocaluxeLib.Menu;

namespace VocaluxeLib.PartyModes
{
    public class CPartySettingsPanel
    {
        private class CSettingsRow
        {
            public CSelectSlide Slide;
            public CText Label;
        }

        private const float _PanelX = 60f;
        private const float _PanelW = 1800f;
        private const float _MaxRowH = 100f;
        private const float _MinMargin = 15f;
        private const float _AreaTop = 132.5f;
        private const float _AreaBottom = 885f;
        private const float _LineSpace = 40f;
        private const float _LineH = 1.5f;
        private const float _BarW = 8f;
        private const float _LabelSpace = 25f;
        private const float _MaxLabelDistance = 45f;
        private const float _PanelZ = 0.8f;
        private const float _LineZ = 0.7f;
        private const float _ActiveZ = 0.65f;
        private const float _BarZ = 0.6f;

        public static readonly SColorF PanelColor = new SColorF(0.1f, 0.09f, 0.25f, 0.5f);
        private static readonly SColorF _LineColor = new SColorF(1f, 1f, 1f, 0.18f);
        private static readonly SColorF _ValueColor = new SColorF(1f, 1f, 1f, 0.55f);

        private readonly List<CSettingsRow> _Rows = new List<CSettingsRow>();
        private readonly List<CStatic> _Lines = new List<CStatic>();
        private readonly CStatic _Panel;
        private readonly CStatic _ActiveRow;
        private readonly CStatic _ActiveBar;
        private readonly SColorF _SelectedValueColor;
        private readonly int _MaxVisibleRows;
        private readonly float _RowH;

        public CPartySettingsPanel(int partyModeId, SColorF color, IEnumerable<CSelectSlide> slides, IEnumerable<CText> texts, int maxVisibleRows, SColorF? selectedValueColor = null)
        {
            _SelectedValueColor = selectedValueColor ?? color;
            var labels = texts.ToList();
            foreach (var slide in slides.OrderBy(slide => slide.Y))
            {
                var label = labels.Where(text => Math.Abs(text.Y - slide.Y) < _MaxLabelDistance).OrderBy(text => Math.Abs(text.Y - slide.Y)).FirstOrDefault();
                labels.Remove(label);
                if (label != null && label.W <= 0f)
                {
                    label.W = slide.X - label.X - _LabelSpace;
                }

                _Rows.Add(new CSettingsRow { Slide = slide, Label = label });
            }

            _MaxVisibleRows = maxVisibleRows > 0 ? maxVisibleRows : _Rows.Count;
            _RowH = Math.Min(_MaxRowH, (_AreaBottom - _AreaTop - 2 * _MinMargin) / _MaxVisibleRows);
            _Panel = new CStatic(partyModeId, string.Empty, PanelColor, new SRectF(_PanelX, 0f, _PanelW, 0f, _PanelZ));
            _ActiveRow = new CStatic(partyModeId, string.Empty, GetActiveColor(color), new SRectF(_PanelX, 0f, _PanelW, _RowH, _ActiveZ));
            _ActiveBar = new CStatic(partyModeId, string.Empty, color, new SRectF(_PanelX, 0f, _BarW, _RowH, _BarZ));
            for (var i = 1; i < _Rows.Count; i++)
            {
                _Lines.Add(new CStatic(partyModeId, string.Empty, _LineColor, new SRectF(_PanelX + _LineSpace, 0f, _PanelW - 2 * _LineSpace, _LineH, _LineZ)));
            }
        }

        public IEnumerable<CStatic> Statics
        {
            get { return new[] { _Panel, _ActiveRow, _ActiveBar }.Concat(_Lines); }
        }

        public static SColorF GetActiveColor(SColorF color)
        {
            return new SColorF(color.R, color.G, color.B, 0.22f);
        }

        public void ApplyStyle()
        {
            foreach (var row in _Rows)
            {
                row.Slide.SetRowStyle(_ValueColor, _SelectedValueColor);
            }
        }

        public void Update()
        {
            var top = (_AreaTop + _AreaBottom - _MaxVisibleRows * _RowH) / 2f;
            var visibleRows = _Rows.Where(row => row.Slide.Visible).ToList();
            var activeIndex = -1;
            for (var i = 0; i < visibleRows.Count; i++)
            {
                var row = visibleRows[i];
                var rowY = top + i * _RowH;
                var slideY = rowY + (_RowH - row.Slide.H) / 2f;
                if (Math.Abs(row.Slide.Y - slideY) > 0.01f)
                {
                    row.Slide.Y = slideY;
                }

                if (row.Label != null)
                {
                    row.Label.Y = rowY + (_RowH - row.Label.H) / 2f;
                }

                if (row.Slide.Selected)
                {
                    activeIndex = i;
                }
            }

            _Panel.Y = top;
            _Panel.H = visibleRows.Count * _RowH;
            for (var i = 0; i < _Lines.Count; i++)
            {
                _Lines[i].Y = top + (i + 1) * _RowH - _LineH / 2f;
                _Lines[i].Visible = i + 1 < visibleRows.Count && visibleRows[i + 1].Label != null;
            }

            _ActiveRow.Visible = activeIndex >= 0;
            _ActiveBar.Visible = activeIndex >= 0;
            _ActiveRow.Y = top + activeIndex * _RowH;
            _ActiveBar.Y = _ActiveRow.Y;
        }
    }
}
