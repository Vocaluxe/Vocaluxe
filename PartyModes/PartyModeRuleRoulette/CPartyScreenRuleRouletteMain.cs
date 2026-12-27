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

namespace VocaluxeLib.PartyModes.RuleRoulette
{
    class CWheelCard
    {
        public CStatic Active;
        public CStatic Box;
        public CText Name;
        public CStatic Icon;
        public CStatic Segment;
        public CStatic SegmentIcon;
    }

    class CTableRow
    {
        public CStatic Highlight;
        public CStatic Avatar;
        public CText Pos;
        public CText Name;
        public CText Points;
    }

    public class CPartyScreenRuleRouletteMain : CPartyScreenRuleRoulette
    {
        protected override int _ScreenVersion
        {
            get { return 2; }
        }

        private const string _TextPopupReallyExit = "TextPopupReallyExit";
        private const string _TextDuel = "TextDuel";
        private const string _TextRowPos = "TextRowPos";
        private const string _TextRowName = "TextRowName";
        private const string _TextRowPoints = "TextRowPoints";
        private const string _TextCardName = "TextCardName";
        private const string _TextCardNameResult = "TextCardNameResult";
        private const string _TextName1 = "TextName1";
        private const string _TextName2 = "TextName2";
        private const string _TextVersus = "TextVersus";
        private const string _TextRuleTitle = "TextRuleTitle";
        private const string _TextRuleDescription = "TextRuleDescription";
        private const string _TextRuleInfo = "TextRuleInfo";
        private const string _TextLastResult = "TextLastResult";
        private const string _TextChampionLabel = "TextChampionLabel";
        private const string _TextChampion = "TextChampion";

        private const string _ButtonNextRound = "ButtonNextRound";
        private const string _ButtonBack = "ButtonBack";
        private const string _ButtonExit = "ButtonExit";
        private const string _ButtonPopupYes = "ButtonPopupYes";
        private const string _ButtonPopupNo = "ButtonPopupNo";

        private const string _StaticPopupBG = "StaticPopupBG";
        private const string _StaticRowHighlight = "StaticRowHighlight";
        private const string _StaticRowAvatar = "StaticRowAvatar";
        private const string _StaticCardBox = "StaticCardBox";
        private const string _StaticCardActive = "StaticCardActive";
        private const string _StaticAvatar1 = "StaticAvatar1";
        private const string _StaticAvatar2 = "StaticAvatar2";

        private const string _ParticleEffectChampion = "ParticleEffectChampion";

        private const float _AreaCenterX = 1240f;
        private const float _WheelCenterX = 905f;
        private const float _WheelCenterY = 555f;
        private const float _WheelRadius = 300f;
        private const float _WheelRimW = 12f;
        private const float _WheelIconRadius = 0.7f;
        private const float _WheelMaxIcon = 96f;
        private const float _WheelHubSize = 120f;
        private const float _WheelPointerSize = 64f;
        private const float _WheelZ = 0.45f;
        private const float _ListX = 1262f;
        private const float _ListY = 490f;
        private const float _ListH = 390f;
        private const float _ListBoxW = 295f;
        private const float _ListSpace = 6f;
        private const float _ListMaxStep = 78f;
        private const float _CardW = 1220f;
        private const float _CardY = 485f;
        private const float _CardH = 390f;
        private const float _CardIconSize = 150f;
        private const float _CardIconY = 505f;
        private const float _PodiumDelay = 1200f;
        private const float _ActiveBorder = 4f;
        private const float _UsedAlpha = 0.35f;
        private const float _FirstRowY = 255f;
        private const float _RowStep = 52f;
        private const float _PopDuration = 700f;
        private const int _SpinRounds = 5;
        private const float _SpinDuration = 5000f;
        private const float _SpinResultDelay = 900f;
        private const float _SpinMaxOffset = 0.7f;

        private readonly string[] _RankColors = new string[] { "Top1Color", "Top2Color", "Top3Color" };

        private bool _ExitPopupVisible;
        private List<CWheelCard> _Cards;
        private List<CTableRow> _Rows;
        private readonly Stopwatch _AnimTimer = new Stopwatch();
        private readonly Stopwatch _SpinTimer = new Stopwatch();
        private CStatic _WheelRim;
        private CStatic _WheelHub;
        private CStatic _WheelPointer;
        private CStatic _RuleCard;
        private CStatic _RuleCardIcon;
        private float _WheelAngle;
        private float _SpinStartAngle;
        private float _SpinDistance;
        private bool _ShowRuleCard;
        private int _SpinTarget = -1;
        private bool _Spinning;
        private int _LastSeenDuels = -1;
        private bool _ShowNewResult;
        private float _LastResultHeight;
        private float _ChampionHeight;
        private SRectF _Avatar1Rect;
        private float _Avatar2X;
        private float _Name1X;
        private float _Name2X;
        private float _VersusX;
        private float _DuelX;

        public override void Init()
        {
            base.Init();

            _ThemeTexts = new string[]
            {
                _TextPopupReallyExit, _TextDuel, _TextRowPos, _TextRowName, _TextRowPoints, _TextCardName, _TextCardNameResult, _TextName1, _TextName2, _TextVersus,
                _TextRuleTitle, _TextRuleDescription, _TextRuleInfo, _TextLastResult, _TextChampionLabel, _TextChampion
            };
            _ThemeButtons = new string[] { _ButtonNextRound, _ButtonBack, _ButtonExit, _ButtonPopupYes, _ButtonPopupNo };
            _ThemeStatics = new string[] { _StaticPopupBG, _StaticRowHighlight, _StaticRowAvatar, _StaticCardBox, _StaticCardActive, _StaticAvatar1, _StaticAvatar2 };
            _ThemeParticleEffects = new string[] { _ParticleEffectChampion };
        }

        public override void LoadTheme(string xmlPath)
        {
            base.LoadTheme(xmlPath);

            _Cards = new List<CWheelCard>();
            for (var i = 0; i < CPartyModeRuleRoulette.MaxRulesOnWheel; i++)
            {
                var card = new CWheelCard
                {
                    Active = GetNewStatic(_Statics[_StaticCardActive]),
                    Box = GetNewStatic(_Statics[_StaticCardBox]),
                    Name = GetNewText(_Texts[_TextCardName])
                };
                _AddStatic(card.Active);
                _AddStatic(card.Box);
                _AddText(card.Name);
                card.Icon = new CStatic(PartyModeId, string.Empty, new SColorF(1f, 1f, 1f, 1f), new SRectF());
                card.Segment = new CStatic(PartyModeId, string.Empty, new SColorF(1f, 1f, 1f, 1f),
                    new SRectF(_WheelCenterX - _WheelRadius, _WheelCenterY - _WheelRadius, 2 * _WheelRadius, 2 * _WheelRadius, _WheelZ));
                card.SegmentIcon = new CStatic(PartyModeId, string.Empty, new SColorF(1f, 1f, 1f, 1f), new SRectF());
                _AddStatic(card.Icon);
                _AddStatic(card.Segment);
                _AddStatic(card.SegmentIcon);
                _Cards.Add(card);
            }

            _CreateWheel();

            _Rows = new List<CTableRow>();
            for (var i = 0; i < _PartyMode.MaxPlayers; i++)
            {
                var row = new CTableRow
                {
                    Highlight = GetNewStatic(_Statics[_StaticRowHighlight]),
                    Avatar = GetNewStatic(_Statics[_StaticRowAvatar]),
                    Pos = GetNewText(_Texts[_TextRowPos]),
                    Name = GetNewText(_Texts[_TextRowName]),
                    Points = GetNewText(_Texts[_TextRowPoints])
                };
                row.Avatar.Aspect = EAspect.Crop;
                var y = _FirstRowY + i * _RowStep;
                row.Highlight.Y = y + (row.Name.H - row.Highlight.H) / 2;
                row.Avatar.Y = y + (row.Name.H - row.Avatar.H) / 2;
                row.Pos.Y = y;
                row.Name.Y = y;
                row.Points.Y = y;
                _AddStatic(row.Highlight);
                _AddStatic(row.Avatar);
                _AddText(row.Pos);
                _AddText(row.Name);
                _AddText(row.Points);
                _Rows.Add(row);
            }

            _Statics[_StaticCardBox].Visible = false;
            _Statics[_StaticCardActive].Visible = false;
            _Statics[_StaticRowHighlight].Visible = false;
            _Statics[_StaticRowAvatar].Visible = false;
            _Texts[_TextCardName].Visible = false;
            _Texts[_TextCardNameResult].Visible = false;
            _Texts[_TextRowPos].Visible = false;
            _Texts[_TextRowName].Visible = false;
            _Texts[_TextRowPoints].Visible = false;
            _Statics[_StaticAvatar1].Aspect = EAspect.Crop;
            _Statics[_StaticAvatar2].Aspect = EAspect.Crop;
            _Avatar1Rect = _Statics[_StaticAvatar1].Rect;
            _Avatar2X = _Statics[_StaticAvatar2].X;
            _Name1X = _Texts[_TextName1].X;
            _Name2X = _Texts[_TextName2].X;
            _VersusX = _Texts[_TextVersus].X;
            _DuelX = _Texts[_TextDuel].X;

            _LastResultHeight = _Texts[_TextLastResult].Font.Height;
            _ChampionHeight = _Texts[_TextChampion].Font.Height;
        }

        private void _CreateWheel()
        {
            var white = new SColorF(1f, 1f, 1f, 1f);
            const float rim = _WheelRadius + _WheelRimW;
            _WheelRim = new CStatic(PartyModeId, "PartyCircle", white, new SRectF(_WheelCenterX - rim, _WheelCenterY - rim, 2 * rim, 2 * rim, _WheelZ + 0.05f));
            _WheelHub = new CStatic(PartyModeId, "WheelHub", white,
                new SRectF(_WheelCenterX - _WheelHubSize / 2, _WheelCenterY - _WheelHubSize / 2, _WheelHubSize, _WheelHubSize, _WheelZ - 0.15f));
            _WheelPointer = new CStatic(PartyModeId, "WheelPointer", white,
                new SRectF(_WheelCenterX - _WheelPointerSize / 2, _WheelCenterY - rim - _WheelPointerSize / 2, _WheelPointerSize, _WheelPointerSize, _WheelZ - 0.2f));
            _RuleCard = new CStatic(PartyModeId, string.Empty, white, new SRectF(_AreaCenterX - _CardW / 2, _CardY, _CardW, _CardH, 0.2f));
            _RuleCardIcon = new CStatic(PartyModeId, string.Empty, white,
                new SRectF(_AreaCenterX - _CardIconSize / 2, _CardIconY, _CardIconSize, _CardIconSize, 0.1f));
            _AddStatic(_WheelRim);
            _AddStatic(_WheelHub);
            _AddStatic(_WheelPointer);
            _AddStatic(_RuleCard);
            _AddStatic(_RuleCardIcon);
        }

        public override bool HandleInput(SKeyEvent keyEvent)
        {
            if (_HandleOverlayInput(keyEvent))
            {
                return true;
            }

            base.HandleInput(keyEvent);

            if (!keyEvent.KeyPressed)
            {
                switch (keyEvent.Key)
                {
                    case Keys.Back:
                    case Keys.Escape:
                        _OnBack();
                        break;

                    case Keys.Enter:
                        _OnSelect();
                        break;
                }
            }

            return true;
        }

        public override bool HandleMouse(SMouseEvent mouseEvent)
        {
            if (_HandleOverlayMouse(mouseEvent))
            {
                return true;
            }

            base.HandleMouse(mouseEvent);

            if (mouseEvent.LB && _IsMouseOverCurSelection(mouseEvent))
            {
                _OnSelect();
            }

            if (mouseEvent.RB)
            {
                _OnBack();
            }

            return true;
        }

        public override void OnShow()
        {
            base.OnShow();

            _ShowNewResult = _PartyMode.GameData.LastDuel != null && _PartyMode.GameData.NumDuelsPlayed != _LastSeenDuels;
            _LastSeenDuels = _PartyMode.GameData.NumDuelsPlayed;
            _Spinning = false;
            _SpinTarget = _PartyMode.GameData.RuleChosen && _PartyMode.CurrentDuel != null ? _PartyMode.GameData.Wheel.IndexOf(_PartyMode.CurrentDuel.Rule) : -1;

            _ShowRuleCard = _SpinTarget >= 0;
            _WheelAngle = _ShowRuleCard ? _NormalizeAngle(-_SpinTarget * _GetSegmentAngle()) : 0f;

            _LayoutCards();
            _UpdateVisibility();
            _UpdateWheel();
            _UpdateTable();
            _UpdateCenter();
            _UpdateCards(_SpinTarget);
            _UpdateButtons();

            _AnimTimer.Reset();
            _AnimTimer.Start();
            _UpdateAnimations();

            _ShowPopup(false);

            if (_PartyMode.IsFinished)
            {
                _ShowRankingPodium();
            }
        }

        public override bool UpdateGame()
        {
            _UpdateOverlays();

            if (_Spinning)
            {
                _UpdateSpin();
            }

            _UpdateAnimations();
            return true;
        }

        private void _OnBack()
        {
            if (_Spinning)
            {
                return;
            }

            if (_ExitPopupVisible)
            {
                _ShowPopup(false);
            }
            else if (_PartyMode.GameData.NumDuelsPlayed == 0 && !_PartyMode.GameData.RuleChosen)
            {
                _PartyMode.Back();
            }
            else if (_PartyMode.IsFinished)
            {
                _EndParty();
            }
            else
            {
                _ShowPopup(true);
            }
        }

        private void _OnSelect()
        {
            if (_Spinning)
            {
                return;
            }

            if (_ExitPopupVisible)
            {
                if (_Buttons[_ButtonPopupYes].Selected)
                {
                    _EndParty();
                }

                if (_Buttons[_ButtonPopupNo].Selected)
                {
                    _ShowPopup(false);
                }

                return;
            }

            if (_Buttons[_ButtonNextRound].Selected && _Buttons[_ButtonNextRound].Visible)
            {
                if (_PartyMode.GameData.RuleChosen)
                {
                    _StartDuel();
                }
                else
                {
                    _StartSpin();
                }
            }

            if (_Buttons[_ButtonBack].Selected && _Buttons[_ButtonBack].Visible)
            {
                _PartyMode.Back();
            }

            if (_Buttons[_ButtonExit].Selected && _Buttons[_ButtonExit].Visible)
            {
                if (_PartyMode.IsFinished)
                {
                    _EndParty();
                }
                else
                {
                    _ShowPopup(true);
                }
            }
        }

        private void _EndParty()
        {
            CBase.Graphics.FadeTo(EScreen.Party);
        }

        private void _ShowPopup(bool visible)
        {
            _ExitPopupVisible = visible;

            _Statics[_StaticPopupBG].Visible = _ExitPopupVisible;
            _Texts[_TextPopupReallyExit].Visible = _ExitPopupVisible;
            _Buttons[_ButtonPopupYes].Visible = _ExitPopupVisible;
            _Buttons[_ButtonPopupNo].Visible = _ExitPopupVisible;

            if (_ExitPopupVisible)
            {
                _LimitSelection(_Buttons[_ButtonPopupYes], _Buttons[_ButtonPopupNo]);
                _SelectElement(_Buttons[_ButtonPopupNo]);
            }
            else
            {
                _ClearSelectionLimit();
            }
        }

        private void _UpdateButtons()
        {
            var started = _PartyMode.GameData.NumDuelsPlayed > 0 || _PartyMode.GameData.RuleChosen;
            _Buttons[_ButtonBack].Visible = !started;
            _Buttons[_ButtonExit].Visible = started;
            _Buttons[_ButtonNextRound].Visible = !_PartyMode.IsFinished;
            _Buttons[_ButtonNextRound].Text.Text = _PartyMode.GameData.RuleChosen ? "TR_BUTTON_START_DUEL" : "TR_BUTTON_SPIN";

            if (_PartyMode.IsFinished)
            {
                _SelectElement(_Buttons[_ButtonExit]);
            }
            else
            {
                _SelectElement(_Buttons[_ButtonNextRound]);
            }
        }

        private string _GetName(CRoulettePlayer player)
        {
            return CBase.Profiles.GetPlayerName(player.ProfileId);
        }

        private string _Translate(string key)
        {
            return CBase.Language.Translate(key, PartyModeId);
        }

        private void _LayoutCards()
        {
            var wheel = _PartyMode.GameData.Wheel;
            var rowsPerColumn = (int)Math.Ceiling(wheel.Count / 2f);
            var step = Math.Min(_ListMaxStep, _ListH / Math.Max(1, rowsPerColumn));
            for (var i = 0; i < _Cards.Count; i++)
            {
                var card = _Cards[i];
                if (i >= wheel.Count)
                {
                    continue;
                }

                var texture = CBase.Themes.GetSkinTexture("Rule" + wheel[i], PartyModeId);
                var box = new SRectF(_ListX + i / rowsPerColumn * (_ListBoxW + _ListSpace), _ListY + i % rowsPerColumn * step, _ListBoxW, step - _ListSpace,
                    _Statics[_StaticCardBox].Rect.Z);
                var iconSize = box.H - 2 * _ListSpace;
                card.Box.MaxRect = box;
                card.Active.MaxRect = new SRectF(box.X - _ActiveBorder, box.Y - _ActiveBorder, box.W + 2 * _ActiveBorder, box.H + 2 * _ActiveBorder,
                    _Statics[_StaticCardActive].Rect.Z);
                card.Icon.MaxRect = new SRectF(box.X + _ListSpace, box.Y + _ListSpace, iconSize, iconSize, box.Z - 0.1f);
                card.Icon.Texture = texture;
                card.Name.X = box.X + (box.W + iconSize + _ListSpace) / 2;
                card.Name.Y = box.Y + (box.H - card.Name.H) / 2;
                card.Name.W = box.W - iconSize - 4 * _ListSpace;
                card.Name.Text = CPartyModeRuleRoulette.GetRuleKey(wheel[i]);
                card.Segment.Texture = CBase.Themes.GetSkinTexture("Wheel" + wheel.Count, PartyModeId);
                card.SegmentIcon.Texture = texture;
            }
        }

        private void _UpdateVisibility()
        {
            var showWheel = !_PartyMode.IsFinished && !_ShowRuleCard;
            for (var i = 0; i < _Cards.Count; i++)
            {
                var card = _Cards[i];
                var visible = showWheel && i < _PartyMode.GameData.Wheel.Count;
                card.Box.Visible = visible;
                card.Name.Visible = visible;
                card.Icon.Visible = visible;
                card.Segment.Visible = visible;
                card.SegmentIcon.Visible = visible;
                if (!visible)
                {
                    card.Active.Visible = false;
                }
            }

            _WheelRim.Visible = showWheel;
            _WheelHub.Visible = showWheel;
            _WheelPointer.Visible = showWheel;
        }

        private float _GetSegmentAngle()
        {
            return 360f / Math.Max(1, _PartyMode.GameData.Wheel.Count);
        }

        private static float _NormalizeAngle(float angle)
        {
            return (angle % 360f + 360f) % 360f;
        }

        private void _UpdateWheel()
        {
            var count = _PartyMode.GameData.Wheel.Count;
            var segmentAngle = _GetSegmentAngle();
            var iconRadius = _WheelRadius * _WheelIconRadius;
            var iconSize = Math.Min(_WheelMaxIcon, 2 * iconRadius * (float)Math.Sin(Math.PI / Math.Max(2, count)) * 0.62f);
            for (var i = 0; i < _Cards.Count && i < count; i++)
            {
                var angle = _NormalizeAngle(_WheelAngle + i * segmentAngle);
                var radians = angle * Math.PI / 180;
                var x = _WheelCenterX + iconRadius * (float)Math.Sin(radians);
                var y = _WheelCenterY - iconRadius * (float)Math.Cos(radians);
                _Cards[i].Segment.Rotation = angle;
                _Cards[i].SegmentIcon.MaxRect = new SRectF(x - iconSize / 2, y - iconSize / 2, iconSize, iconSize, _WheelZ - 0.1f);
                _Cards[i].SegmentIcon.Rotation = angle;
            }
        }

        private static SColorF _GetSegmentColor(int index, int count)
        {
            var hue = 6f * index / count;
            var part = hue - (float)Math.Floor(hue);
            const float high = 0.77f;
            const float low = 0.27f;
            var rising = low + (high - low) * part;
            var falling = high - (high - low) * part;
            switch ((int)hue)
            {
                case 0:
                    return new SColorF(high, rising, low, 1f);
                case 1:
                    return new SColorF(falling, high, low, 1f);
                case 2:
                    return new SColorF(low, high, rising, 1f);
                case 3:
                    return new SColorF(low, falling, high, 1f);
                case 4:
                    return new SColorF(rising, low, high, 1f);
                default:
                    return new SColorF(high, low, falling, 1f);
            }
        }

        private void _UpdateCards(int highlight)
        {
            var wheel = _PartyMode.GameData.Wheel;
            for (var i = 0; i < _Cards.Count && i < wheel.Count; i++)
            {
                var card = _Cards[i];
                if (!card.Box.Visible)
                {
                    continue;
                }

                var used = _PartyMode.GameData.UsedInCycle.Contains(wheel[i]) && i != _SpinTarget;
                var isResult = !_Spinning && i == _SpinTarget;
                var alpha = used && i != highlight ? _UsedAlpha : 1f;
                var boxColor = _Statics[_StaticCardBox].Color;
                card.Box.Color = new SColorF(boxColor.R, boxColor.G, boxColor.B, boxColor.A * alpha);
                var nameColor = isResult ? _Texts[_TextCardNameResult].Color : _Texts[_TextCardName].Color;
                card.Name.Color = new SColorF(nameColor.R, nameColor.G, nameColor.B, nameColor.A * alpha);
                card.Icon.Alpha = alpha;
                card.Active.Visible = i == highlight;

                var segmentColor = _GetSegmentColor(i, wheel.Count);
                card.Segment.Color = used
                                         ? new SColorF(0.3f, 0.29f, 0.38f, 1f)
                                         : new SColorF(segmentColor.R, segmentColor.G, segmentColor.B, 1f);
                card.SegmentIcon.Alpha = used ? _UsedAlpha : 1f;
            }
        }

        private void _StartSpin()
        {
            int target;
            _PartyMode.SpinWheel(out target);
            if (target < 0)
            {
                return;
            }

            _SpinTarget = target;
            var segmentAngle = _GetSegmentAngle();
            var offset = ((float)CBase.Game.GetRandomDouble() - 0.5f) * segmentAngle * _SpinMaxOffset;
            _SpinStartAngle = _WheelAngle;
            _SpinDistance = _SpinRounds * 360f + _NormalizeAngle(offset - target * segmentAngle - _WheelAngle);
            _Spinning = true;
            _SpinTimer.Reset();
            _SpinTimer.Start();
            _UpdateCenter();
            _Buttons[_ButtonNextRound].Visible = false;
            _Buttons[_ButtonBack].Visible = false;
            _Buttons[_ButtonExit].Visible = true;
        }

        private void _UpdateSpin()
        {
            var elapsed = _SpinTimer.ElapsedMilliseconds;
            _WheelAngle = _NormalizeAngle(_SpinStartAngle + _SpinDistance * CPartyEasing.EaseOut(CPartyEasing.Progress(elapsed, 0f, _SpinDuration)));
            _UpdateWheel();

            if (elapsed >= _SpinDuration + _SpinResultDelay)
            {
                _Spinning = false;
                _ShowRuleCard = true;
                _UpdateVisibility();
                _UpdateCenter();
                _UpdateButtons();
                _AnimTimer.Reset();
                _AnimTimer.Start();
                _UpdateAnimations();
                return;
            }

            var segmentAngle = _GetSegmentAngle();
            _UpdateCards((int)(_NormalizeAngle(segmentAngle / 2 - _WheelAngle) / segmentAngle) % _PartyMode.GameData.Wheel.Count);
        }

        private void _StartDuel()
        {
            var duel = _PartyMode.CurrentDuel;
            var profileIds = new Guid[] { duel.Players[0].ProfileId, duel.Players[1].ProfileId };
            _ShowDuelStage(profileIds, CPartyModeRuleRoulette.GetRuleKey(duel.Rule), duel.Rule == ERule.Teamwork ? "&" : "TR_SCREENMAIN_VERSUS", _PartyMode.Next);
        }

        private void _ShowRankingPodium()
        {
            var places = new List<CPodiumPlace>();
            foreach (var player in _PartyMode.GetRanking())
            {
                var place = new CPodiumPlace { Name = _GetName(player), Info = player.TablePoints.ToString() };
                place.ProfileIds.Add(player.ProfileId);
                places.Add(place);
            }

            _ShowPodium(places, "TR_SCREENMAIN_CHAMPION", _PodiumDelay);
        }

        private void _MoveDuel(float offset)
        {
            _Statics[_StaticAvatar1].X = _Avatar1Rect.X + offset;
            _Statics[_StaticAvatar2].X = _Avatar2X + offset;
            _Texts[_TextName1].X = _Name1X + offset;
            _Texts[_TextName2].X = _Name2X + offset;
            _Texts[_TextVersus].X = _VersusX + offset;
            _Texts[_TextDuel].X = _DuelX + offset;
        }

        private void _UpdateTable()
        {
            var ranking = _PartyMode.GetRanking();
            for (var i = 0; i < _Rows.Count; i++)
            {
                var row = _Rows[i];
                var visible = i < ranking.Count;
                row.Avatar.Visible = visible;
                row.Pos.Visible = visible;
                row.Name.Visible = visible;
                row.Points.Visible = visible;
                row.Highlight.Visible = visible && i == 0 && ranking[0].TablePoints > 0;
                if (!visible)
                {
                    continue;
                }

                var player = ranking[i];
                row.Avatar.Texture = CBase.Profiles.GetAvatar(player.ProfileId);
                row.Pos.Text = (i + 1) + ".";
                row.Name.Text = _GetName(player);
                row.Points.Text = player.TablePoints.ToString();

                SColorF rankColor;
                var color = _Texts[_TextRowName].Color;
                if (_PartyMode.GameData.NumDuelsPlayed > 0 && i < _RankColors.Length && CBase.Themes.GetColor(_RankColors[i], PartyModeId, out rankColor))
                {
                    color = rankColor;
                }

                row.Pos.Color = color;
                row.Name.Color = color;
            }
        }

        private void _UpdateCenter()
        {
            var finished = _PartyMode.IsFinished;
            var duel = _PartyMode.CurrentDuel;
            var showDuel = !finished && duel != null;
            var showRule = showDuel && _PartyMode.GameData.RuleChosen && !_Spinning;

            _Statics[_StaticAvatar2].Visible = showDuel;
            _Texts[_TextName1].Visible = showDuel;
            _Texts[_TextName2].Visible = showDuel;
            _Texts[_TextVersus].Visible = showDuel;
            _Texts[_TextDuel].Visible = showDuel;
            _RuleCard.Visible = showRule;
            _RuleCardIcon.Visible = showRule;
            _Texts[_TextRuleTitle].Visible = showRule;
            _Texts[_TextRuleDescription].Visible = showRule;
            _Texts[_TextRuleInfo].Visible = false;
            _Texts[_TextLastResult].Visible = !finished && _PartyMode.GameData.LastDuel != null && !showRule && !_Spinning;

            _Statics[_StaticAvatar1].MaxRect = _Avatar1Rect;
            _MoveDuel(showRule ? _AreaCenterX - _DuelX : 0f);
            _Statics[_StaticAvatar1].Visible = showDuel || finished;

            if (showDuel)
            {
                _Statics[_StaticAvatar1].Texture = CBase.Profiles.GetAvatar(duel.Players[0].ProfileId);
                _Statics[_StaticAvatar2].Texture = CBase.Profiles.GetAvatar(duel.Players[1].ProfileId);
                _Texts[_TextName1].Text = _GetName(duel.Players[0]);
                _Texts[_TextName2].Text = _GetName(duel.Players[1]);
                _Texts[_TextDuel].Text = _Translate("TR_SCREENMAIN_DUEL") + " " + (_PartyMode.GameData.DuelIndex + 1) + " / " + _PartyMode.GameData.Duels.Count;
            }

            if (showRule)
            {
                var key = CPartyModeRuleRoulette.GetRuleKey(duel.Rule);
                var color = _GetSegmentColor(_PartyMode.GameData.Wheel.IndexOf(duel.Rule), _PartyMode.GameData.Wheel.Count);
                _RuleCard.Color = new SColorF(color.R * 0.65f, color.G * 0.65f, color.B * 0.65f, 0.95f);
                _RuleCardIcon.Texture = CBase.Themes.GetSkinTexture("Rule" + duel.Rule, PartyModeId);
                _Texts[_TextRuleTitle].Text = key;
                _Texts[_TextRuleDescription].Text = key + "_DESC";
                if (duel.Rule == ERule.TargetScore)
                {
                    _Texts[_TextRuleInfo].Visible = true;
                    _Texts[_TextRuleInfo].Text = _Translate("TR_SCREENMAIN_TARGET") + " " + duel.TargetScore.ToString("N0");
                }
                else if (duel.Rule == ERule.UnderdogChoice && duel.Chooser != null)
                {
                    _Texts[_TextRuleInfo].Visible = true;
                    _Texts[_TextRuleInfo].Text = _Translate("TR_SCREENMAIN_CHOOSER").Replace("%s", _GetName(duel.Chooser));
                }
                else if (duel.Rule == ERule.JokerRain)
                {
                    _Texts[_TextRuleInfo].Visible = true;
                    _Texts[_TextRuleInfo].Text = _Translate("TR_SCREENMAIN_JOKERS") + " " + _GetName(duel.Players[0]) + " " + duel.Players[0].Jokers + "  ·  " +
                                                 _GetName(duel.Players[1]) + " " + duel.Players[1].Jokers;
                }
            }

            var last = _PartyMode.GameData.LastDuel;
            if (last != null)
            {
                _Texts[_TextLastResult].Text = _Translate("TR_SCREENMAIN_LAST_DUEL") + " " + _GetName(last.Players[0]) + " " + last.Scores[0].ToString("N0") + " (" +
                                               _FormatAward(last.Awarded[0]) + ")  ·  " + _GetName(last.Players[1]) + " " + last.Scores[1].ToString("N0") + " (" +
                                               _FormatAward(last.Awarded[1]) + ")";
            }

            _Texts[_TextChampionLabel].Visible = finished;
            _Texts[_TextChampion].Visible = finished;
            _ParticleEffects[_ParticleEffectChampion].Visible = finished;
            if (finished)
            {
                var champion = _PartyMode.GetRanking()[0];
                _Texts[_TextChampion].Text = _GetName(champion);
                _Statics[_StaticAvatar1].Texture = CBase.Profiles.GetAvatar(champion.ProfileId);
                _Statics[_StaticAvatar1].X = _AreaCenterX - _Avatar1Rect.W / 2;
                _Statics[_StaticAvatar1].Y = _Avatar1Rect.Y + 80f;
            }
        }

        private static string _FormatAward(int award)
        {
            return award > 0 ? "+" + award : award.ToString();
        }

        private void _UpdateAnimations()
        {
            var time = _AnimTimer.ElapsedMilliseconds;
            var pop = time < _PopDuration ? 0.3f + 0.7f * CPartyEasing.EaseOutBack(time / _PopDuration) : 1f;

            _Texts[_TextLastResult].Font.Height = _LastResultHeight * (_ShowNewResult ? pop : 1f);

            if (_RuleCard.Visible)
            {
                var width = _CardW * pop;
                var height = _CardH * pop;
                _RuleCard.MaxRect = new SRectF(_AreaCenterX - width / 2, _CardY + (_CardH - height) / 2, width, height, _RuleCard.Z);
                var alpha = CPartyEasing.Progress(time, _PopDuration * 0.5f, _PopDuration * 0.5f);
                _RuleCardIcon.Alpha = alpha;
                _Texts[_TextRuleTitle].Alpha = alpha;
                _Texts[_TextRuleDescription].Alpha = alpha;
                _Texts[_TextRuleInfo].Alpha = alpha;
            }

            if (_PartyMode.IsFinished)
            {
                var scale = time < _PopDuration ? pop : 1f + 0.03f * (float)Math.Sin((time - _PopDuration) / 1000.0 * Math.PI * 1.4);
                _Texts[_TextChampion].Font.Height = _ChampionHeight * scale;
            }
        }
    }
}
