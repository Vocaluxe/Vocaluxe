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
using SkiaSharp;
using VocaluxeLib;
using VocaluxeLib.Draw;
using VocaluxeLib.Log;

namespace Vocaluxe.Base.Fonts
{
    class CFontStyle : IDisposable
    {
        private readonly string _FilePath;
        public readonly float Outline; //0..1, 0=not outline 1=100% outline
        public readonly SColorF OutlineColor;
        private readonly float _MaxGlyphHeight;
        private readonly Dictionary<char, CGlyph> _Glyphs = new Dictionary<char, CGlyph>();
        private SKTypeface _Typeface;
        private bool _TypefaceLoaded;
        private readonly Dictionary<char, SKTypeface> _FallbackTypefaces = new Dictionary<char, SKTypeface>();
        private readonly Dictionary<string, SKTypeface> _FallbackFamilies = new Dictionary<string, SKTypeface>();

        public CFontStyle(string file, float outline, SColorF outlineColor)
        {
            _FilePath = file;
            Outline = outline;
            OutlineColor = outlineColor;

            switch (CConfig.Config.Graphics.TextureQuality)
            {
                case ETextureQuality.TR_CONFIG_TEXTURE_LOWEST:
                    _MaxGlyphHeight = 40f;
                    break;
                case ETextureQuality.TR_CONFIG_TEXTURE_LOW:
                    _MaxGlyphHeight = 60f;
                    break;
                case ETextureQuality.TR_CONFIG_TEXTURE_MEDIUM:
                    _MaxGlyphHeight = 80f;
                    break;
                case ETextureQuality.TR_CONFIG_TEXTURE_HIGH:
                    _MaxGlyphHeight = 120f;
                    break;
                case ETextureQuality.TR_CONFIG_TEXTURE_HIGHEST:
                    _MaxGlyphHeight = 160f;
                    break;
                default:
                    _MaxGlyphHeight = 80f;
                    break;
            }
        }

        public SKTypeface GetTypeface()
        {
            if (!_TypefaceLoaded)
            {
                _TypefaceLoaded = true;
                try
                {
                    _Typeface = SKTypeface.FromFile(_FilePath);
                    if (_Typeface == null)
                    {
                        CLog.Error("Error opening font file " + _FilePath);
                    }
                }
                catch (Exception e)
                {
                    CLog.Error("Error opening font file " + _FilePath + ": " + e.Message);
                }
            }

            return _Typeface ?? SKTypeface.Default;
        }

        public SKTypeface GetTypeface(char chr)
        {
            var typeface = GetTypeface();
            if (_ContainsGlyph(typeface, chr))
            {
                return typeface;
            }

            lock (_FallbackTypefaces)
            {
                SKTypeface fallback;
                if (!_FallbackTypefaces.TryGetValue(chr, out fallback))
                {
                    fallback = _FallbackFamilies.Values.FirstOrDefault(known => _ContainsGlyph(known, chr));
                    if (fallback != null)
                    {
                        _FallbackTypefaces.Add(chr, fallback);
                        return fallback;
                    }

                    fallback = SKFontManager.Default.MatchCharacter(typeface.FamilyName, typeface.FontStyle, null, chr);
                    if (fallback != null && !_ContainsGlyph(fallback, chr))
                    {
                        fallback.Dispose();
                        fallback = null;
                    }

                    if (fallback != null)
                    {
                        SKTypeface known;
                        if (_FallbackFamilies.TryGetValue(fallback.FamilyName, out known))
                        {
                            fallback.Dispose();
                            fallback = known;
                        }
                        else
                        {
                            _FallbackFamilies.Add(fallback.FamilyName, fallback);
                        }
                    }

                    _FallbackTypefaces.Add(chr, fallback);
                }

                return fallback ?? typeface;
            }
        }

        private static bool _ContainsGlyph(SKTypeface typeface, char chr)
        {
            using (var font = new SKFont(typeface))
            {
                return font.ContainsGlyph(chr);
            }
        }

        public void DrawGlyph(char chr, float fontHeight, float x, float y, float z, SColorF color, bool allMonitors = true)
        {
            CTextureRef texture;
            SRectF rect;
            GetOrAddGlyph(chr, fontHeight).GetTextureAndRect(fontHeight, x, y, z, out texture, out rect);
            CDraw.DrawTexture(texture, rect, color, false, allMonitors);
        }

        public void DrawGlyph(char chr, float fontHeight, float x, float y, float z, SColorF color, float begin, float end)
        {
            CTextureRef texture;
            SRectF rect;
            GetOrAddGlyph(chr, fontHeight).GetTextureAndRect(fontHeight, x, y, z, out texture, out rect);
            CDraw.DrawTexture(texture, rect, color, begin, end);
        }

        public void DrawGlyphReflection(char chr, float fontHeight, float x, float y, float z, SColorF color, float rspace, float rheight)
        {
            CTextureRef texture;
            SRectF rect;
            GetOrAddGlyph(chr, fontHeight).GetTextureAndRect(fontHeight, x, y, z, out texture, out rect);
            CDraw.DrawTextureReflection(texture, rect, color, rect, rspace, rheight);
        }

        public float GetWidth(char chr, float height)
        {
            return GetOrAddGlyph(chr, height).GetWidth(height);
        }

        public float GetHeight(char chr, float height)
        {
            return GetOrAddGlyph(chr, height).GetHeight(height);
        }

        public CGlyph GetOrAddGlyph(char chr, float height)
        {
            CGlyph glyph;
            if (!_Glyphs.TryGetValue(chr, out glyph))
            {
                var maxHeight = height < 0 || _MaxGlyphHeight + 50 >= height ? _MaxGlyphHeight : (float)Math.Round(height / 50) * 50;
                glyph = new CGlyph(chr, this, maxHeight);
                _Glyphs.Add(chr, glyph);
            }

            if (glyph.MaxHeight + 50 < height)
            {
                glyph.UnloadTexture();
                glyph = new CGlyph(chr, this, (float)Math.Round(height / 50) * 50);
                _Glyphs[chr] = glyph;
            }

            return glyph;
        }

        private void _UnloadGlyphs()
        {
            foreach (var glyph in _Glyphs.Values)
            {
                glyph.UnloadTexture();
            }

            _Glyphs.Clear();
        }

        private bool _Disposed;

        public void Dispose()
        {
            if (!_Disposed)
            {
                if (_Typeface != null)
                {
                    _Typeface.Dispose();
                    _Typeface = null;
                }

                lock (_FallbackTypefaces)
                {
                    foreach (var fallback in _FallbackFamilies.Values)
                    {
                        fallback.Dispose();
                    }

                    _FallbackFamilies.Clear();
                    _FallbackTypefaces.Clear();
                }

                _UnloadGlyphs();
                _Disposed = true;
            }

            GC.SuppressFinalize(this);
        }
    }
}