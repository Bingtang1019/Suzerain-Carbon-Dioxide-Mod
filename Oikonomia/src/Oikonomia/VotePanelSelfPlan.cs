using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    





















    internal static class VotePanelSelfPlan
    {
        
        
        
        internal const float CanvasW = 1920f;
        internal const float CanvasH = 1080f;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float RootAnchorMinX = 0f, RootAnchorMinY = 0f;
        internal const float RootAnchorMaxX = 1f, RootAnchorMaxY = 1f;
        
        internal const float RootOffsetMinX = 0f, RootOffsetMinY = 0f;
        internal const float RootOffsetMaxX = 0f, RootOffsetMaxY = 0f;
        



        internal const bool AnchorPlacement = true;
        



        internal const float CanvasMatchWidthOrHeight = 1f;

        
        internal static float NormX(float designX) { return designX / CanvasW; }
        
        internal static float NormY(float designY) { return 1f - designY / CanvasH; }

        
        
        
        
        
        
        
        
        
        
        
        
        internal const float DesignX1 = 98f, DesignX2 = 1821f;
        
        internal const float SpreadX = CanvasW / (DesignX2 - DesignX1);
        
        internal static float FX(float designX) { return (designX - DesignX1) * SpreadX; }

        
        internal struct Placement
        {
            internal float AnchorMinX, AnchorMinY, AnchorMaxX, AnchorMaxY;
            
            internal bool Normalized;
        }

        



        internal static Placement Place(VotePanelV2Plan.Box b)
        {
            
            bool normalized = AnchorPlacement;
            Placement p = new Placement();
            if (normalized)
            {
                p.AnchorMinX = NormX(b.X1); p.AnchorMinY = NormY(b.Y2);
                p.AnchorMaxX = NormX(b.X2); p.AnchorMaxY = NormY(b.Y1);
                p.Normalized = true;
            }
            else
            {
                p.AnchorMinX = 0f; p.AnchorMinY = 1f; p.AnchorMaxX = 0f; p.AnchorMaxY = 1f;
                p.Normalized = false;
            }
            return p;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float VanillaBandHeight = 28f;
        
        internal const float VanillaEmblemSide = 120f;
        
        internal const float VanillaEmblemAboveBand = 6f;
        
        internal const float VanillaBtnSignSide = 100f;
        
        internal const float VanillaBtnWideW = 150f;
        internal const float VanillaBtnWideH = 66.88f;
        
        internal const float VanillaPanelW = 782f;
        




        internal const float PartyGoSide = 64f;

        






        internal const float DrawScaleX = 1f;
        internal const float DrawScaleY = 1f;

        internal const string CanvasNodeName = "OI Vote Panel Canvas";
        internal const string RootNodeName = "OI Vote Panel Root";
        internal const string SealRootName = "OI Vote Seal";

        
        internal static string SealSideName(string tag) { return "OI Vote Seal " + tag; }

        
        internal const int CanvasSortingOrder = 30000;

        
        
        
        
        
        
        internal static readonly VotePanelV2Plan.Box Frame =
            new VotePanelV2Plan.Box(FX(98f), FrameTop, FX(1821f), 1072f);
        







        internal const float FrameTop = 0f;
        internal static readonly VotePanelV2Plan.Box TitleBar =
            new VotePanelV2Plan.Box(FX(98f), FrameTop, FX(1821f), 185f);
        


        internal const float EmblemSide = VanillaEmblemSide;
        





        internal static readonly VotePanelV2Plan.Box EmblemImage =
            new VotePanelV2Plan.Box((CanvasW - EmblemSide) * 0.5f, 0f, (CanvasW + EmblemSide) * 0.5f, EmblemSide);
        
        internal static float EmblemCenterY
        {
            get { return (EmblemImage.Y1 + EmblemImage.Y2) * 0.5f; }
        }
        






        internal static readonly VotePanelV2Plan.Box EmblemBand = new VotePanelV2Plan.Box(
            Frame.X1,
            EmblemCenterY + VanillaEmblemAboveBand - VanillaBandHeight * 0.5f,
            Frame.X2,
            EmblemCenterY + VanillaEmblemAboveBand + VanillaBandHeight * 0.5f);
        




        
        
        internal const float TitleTextBaseY1 = 124f, TitleTextBaseY2 = 185f;
        internal const float TitleShiftUp = 4f;
        internal static readonly VotePanelV2Plan.Box TitleText =
            new VotePanelV2Plan.Box(FX(120f), TitleTextBaseY1 - TitleShiftUp,
                FX(1800f), TitleTextBaseY2 - TitleShiftUp);

        
        
        
        
        
        internal const float TitlePlaqueX1 = 300f, TitlePlaqueX2 = 1620f;
        internal static readonly VotePanelV2Plan.Box TitlePlaque =
            new VotePanelV2Plan.Box(TitlePlaqueX1, TitleText.Y1 - 10f, TitlePlaqueX2, TitleText.Y2 - 4f);

        
        internal const float ColShrink = 12f;   
        
        
        
        
        
        
        
        
        
        
        internal static readonly float ColShiftX = (CanvasW - (FX(1802f) - FX(98f))) * 0.5f;
        
        
        
        internal const float LeftRightPullBack = 8f;
        internal static readonly float LeftX1 = FX(98f) + ColShiftX;
        internal static readonly float LeftX2 = FX(513f) - ColShrink + ColShiftX - LeftRightPullBack;
        
        
        
        
        internal const float LeftTopBottomY = 531f;
        internal const float LeftBottomShiftUp = 72f;
        internal static readonly VotePanelV2Plan.Box LeftTopPanel =
            new VotePanelV2Plan.Box(FX(98f) + ColShiftX, 196f, LeftX2, LeftTopBottomY);

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float PartyRowMarginX = 6f, PartyRowTopGap = 8f, PartyRowGap = 8f;
        
        internal static readonly float PartyRowOldW = FX(508f) - ColShrink - FX(124f);
        internal static readonly float PartyRowX1 =
            LeftX1 + VoteVisualPolish.PanelBorderThickness + PartyRowMarginX;
        internal static readonly float PartyRowX2 =
            LeftX2 - VoteVisualPolish.PanelBorderThickness - PartyRowMarginX;
        internal static readonly float PartyRowW = PartyRowX2 - PartyRowX1;
        
        internal const float LeftBottomTopY = 615f - LeftBottomShiftUp;
        internal static readonly float PartyRowTop =
            LeftBottomTopY + VoteVisualPolish.PanelBorderThickness + PartyRowTopGap;
        internal static readonly float PartyRowH = 91f * (PartyRowW / PartyRowOldW);
        internal static readonly float PartyRowStep = PartyRowH + PartyRowGap;
        internal const int PartyRowCount = 4;
        
        internal const float PartyPanelBottomSlack = 8f;
        
        internal static readonly float PartyRowsBottom =
            PartyRowTop + (PartyRowCount - 1) * PartyRowStep + PartyRowH;
        
        internal static readonly float PartyPanelBottomY = PartyRowsBottom + PartyPanelBottomSlack;
        internal static readonly VotePanelV2Plan.Box LeftBottomPanel =
            new VotePanelV2Plan.Box(FX(98f) + ColShiftX, LeftBottomTopY, LeftX2, PartyPanelBottomY);
        










        internal const float ColumnBottomLineY = TierAreaBaseBottom + FinishGapBeforeAdjust
            + FinishShiftDown + FinishShiftDown2 + VanillaBtnWideH + FinishHeightGrow;
        

        internal const float AmendSlotH = 56f;
        










        internal const float AmendSlotTopGap = 20f;
        
        internal static string AmendSlotText { get { return L10n.T("修正案", "Amendments"); } }
        







        internal static readonly VotePanelV2Plan.Box AmendSlot =
            new VotePanelV2Plan.Box(PartyRowX1, PartyPanelBottomY + AmendSlotTopGap, PartyRowX2,
                PartyPanelBottomY + AmendSlotTopGap + AmendSlotH);
        




        internal static float AmendSlotBottomGap { get { return ColumnBottomLineY - AmendSlot.Y2; } }
        



        internal static float AmendSlotTopGapActual { get { return AmendSlot.Y1 - PartyPanelBottomY; } }
        
        internal static readonly VotePanelV2Plan.Rgb AmendSlotFill =
            new VotePanelV2Plan.Rgb(11f / 255f, 13f / 255f, 14f / 255f);
        
        internal static readonly VotePanelV2Plan.Rgb AmendSlotBorder =
            new VotePanelV2Plan.Rgb(246f / 255f, 224f / 255f, 156f / 255f);

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal enum AmendButtonState
        {
            
            Disabled = 0,
            
            Normal = 1,
            
            Hover = 2
        }
        






        internal const bool AmendButtonDefaultEnabled = true;
        
        internal const float AmendIconSide = 20f;
        




        internal const float AmendIconInsetX = 28f;
        
        internal const float AmendTextGapAfterIcon = 12f;
        
        internal const float AmendSideGlyphSide = 18f;
        






        internal const float AmendSideGlyphInsetX = 28f;
        
        internal static float AmendTextRightPad
        {
            get { return AmendSideGlyphInsetX + AmendSideGlyphSide + 8f; }
        }
        




        internal const float AmendInnerPadMin = 26f;
        
        internal const float AmendLetterSpacing = 8f;
        
        internal const float AmendDiamondHalf = 3.5f;
        
        internal const float AmendBorderThickness = 1f;
        
        internal const float AmendBorderAlphaNormal = 0.45f;
        
        internal const float AmendBorderAlphaHover = 1f;
        
        internal const float AmendDisabledAlpha = 0.45f;
        




        internal static readonly VotePanelV2Plan.Rgb AmendButtonFillNormal =
            new VotePanelV2Plan.Rgb(13f / 255f, 30f / 255f, 34f / 255f);
        
        internal static readonly VotePanelV2Plan.Rgb AmendButtonFillHover =
            new VotePanelV2Plan.Rgb(20f / 255f, 40f / 255f, 45f / 255f);
        
        internal static VotePanelV2Plan.Rgb AmendButtonBorder { get { return AmendSlotBorder; } }
        
        internal static VotePanelV2Plan.Box AmendIconBox()
        {
            float cy = (AmendSlot.Y1 + AmendSlot.Y2) * 0.5f;
            float x1 = AmendSlot.X1 + AmendIconInsetX;
            float h = AmendIconSide * 0.5f;
            return new VotePanelV2Plan.Box(x1, cy - h, x1 + AmendIconSide, cy + h);
        }
        



        internal static VotePanelV2Plan.Box AmendTextBox()
        {
            float x1 = AmendIconBox().X2 + AmendTextGapAfterIcon;
            return new VotePanelV2Plan.Box(x1, AmendSlot.Y1, AmendSlot.X2 - AmendTextRightPad, AmendSlot.Y2);
        }
        



        internal static VotePanelV2Plan.Box AmendSideGlyphBox()
        {
            float cy = (AmendSlot.Y1 + AmendSlot.Y2) * 0.5f;
            float x2 = AmendSlot.X2 - AmendSideGlyphInsetX;
            float h = AmendSideGlyphSide * 0.5f;
            return new VotePanelV2Plan.Box(x2 - AmendSideGlyphSide, cy - h, x2, cy + h);
        }
        



        internal static VotePanelV2Plan.Box AmendDiamondBox(int i)
        {
            float cy = (AmendSlot.Y1 + AmendSlot.Y2) * 0.5f;
            float cx = i == 0 ? AmendSlot.X1 : AmendSlot.X2;
            return new VotePanelV2Plan.Box(cx - AmendDiamondHalf, cy - AmendDiamondHalf,
                cx + AmendDiamondHalf, cy + AmendDiamondHalf);
        }
        
        internal static VotePanelV2Plan.Rgb AmendButtonFill(AmendButtonState s)
        {
            return s == AmendButtonState.Hover ? AmendButtonFillHover : AmendButtonFillNormal;
        }
        
        internal static float AmendButtonBorderAlpha(AmendButtonState s)
        {
            return s == AmendButtonState.Hover ? AmendBorderAlphaHover : AmendBorderAlphaNormal;
        }
        
        internal static float AmendButtonAlpha(AmendButtonState s)
        {
            return s == AmendButtonState.Disabled ? AmendDisabledAlpha : 1f;
        }
        
        internal static AmendButtonState AmendButtonDefaultState
        {
            get { return AmendButtonDefaultEnabled ? AmendButtonState.Normal : AmendButtonState.Disabled; }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static string CourtDealText { get { return L10n.T("交涉", "Deal"); } }
        




        internal const float CourtDealFontSize = 24f;
        

        internal const float CourtDealLetterSpacing = 8f;
        
        internal enum CourtDealState
        {
            
            Disabled = 0,
            
            Normal = 1,
            
            Hover = 2
        }
        
        internal const bool CourtDealDefaultEnabled = true;
        
        internal static VotePanelV2Plan.Rgb CourtDealFillNormal { get { return AmendSlotFill; } }
        
        internal static VotePanelV2Plan.Rgb CourtDealFillHover { get { return AmendButtonFillHover; } }
        
        internal static VotePanelV2Plan.Rgb CourtDealBorder { get { return AmendSlotBorder; } }
        
        internal const float CourtDealBorderW = 1f;
        
        internal const float CourtDealBorderAlphaNormal = AmendBorderAlphaNormal;
        
        internal const float CourtDealBorderAlphaHover = AmendBorderAlphaHover;
        
        internal const float CourtDealDisabledAlpha = AmendDisabledAlpha;
        
        internal static VotePanelV2Plan.Rgb CourtDealFill(CourtDealState s)
        {
            return s == CourtDealState.Hover ? CourtDealFillHover : CourtDealFillNormal;
        }
        
        internal static float CourtDealBorderAlpha(CourtDealState s)
        {
            return s == CourtDealState.Hover ? CourtDealBorderAlphaHover : CourtDealBorderAlphaNormal;
        }
        
        internal static float CourtDealAlpha(CourtDealState s)
        {
            return s == CourtDealState.Disabled ? CourtDealDisabledAlpha : 1f;
        }
        
        internal static CourtDealState CourtDealDefaultState
        {
            get { return CourtDealDefaultEnabled ? CourtDealState.Normal : CourtDealState.Disabled; }
        }
        
        internal static CourtDealState CourtDealStateFor(bool enabled, bool hovered)
        {
            if (!enabled) return CourtDealState.Disabled;
            return hovered ? CourtDealState.Hover : CourtDealState.Normal;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        





        internal static CourtDealState CourtDealStateForHover(int i, int cellHoverBloc, int dealHoverBloc,
            bool enabled)
        {
            bool hovered = i == dealHoverBloc;
            return CourtDealStateFor(enabled, hovered);
        }
        

        internal static bool CourtDealHoverClearsCell(int cellHoverBloc, int dealHoverBloc)
        {
            return dealHoverBloc >= 0 && cellHoverBloc == dealHoverBloc;
        }
        
        internal static bool CourtCellHoverClearsDeal(int cellHoverBloc, int dealHoverBloc)
        {
            return cellHoverBloc >= 0 && dealHoverBloc == cellHoverBloc;
        }
        



        internal struct CourtHoverPair
        {
            
            internal int CellHoverBloc;
            
            internal int DealHoverBloc;
        }
        
        internal static CourtHoverPair CourtHoverIdle
        {
            get { return new CourtHoverPair { CellHoverBloc = -1, DealHoverBloc = -1 }; }
        }
        
        internal static CourtHoverPair CourtCellEnter(CourtHoverPair s, int bloc)
        {
            CourtHoverPair n = s;
            n.CellHoverBloc = bloc;
            if (CourtCellHoverClearsDeal(bloc, s.DealHoverBloc)) n.DealHoverBloc = -1;
            return n;
        }
        
        internal static CourtHoverPair CourtCellExit(CourtHoverPair s, int bloc)
        {
            CourtHoverPair n = s;
            if (n.CellHoverBloc == bloc) n.CellHoverBloc = -1;
            return n;
        }
        

        internal static CourtHoverPair CourtDealEnter(CourtHoverPair s, int bloc)
        {
            CourtHoverPair n = s;
            n.DealHoverBloc = bloc;
            if (CourtDealHoverClearsCell(s.CellHoverBloc, bloc)) n.CellHoverBloc = -1;
            return n;
        }
        
        internal static CourtHoverPair CourtDealExit(CourtHoverPair s, int bloc)
        {
            CourtHoverPair n = s;
            if (n.DealHoverBloc == bloc) n.DealHoverBloc = -1;
            return n;
        }
        
        internal static bool CourtRingOn(CourtHoverPair s, int i)
        {
            return i == s.CellHoverBloc;
        }
        
        internal static bool CourtFrameHiOn(CourtHoverPair s, int i, bool high)
        {
            return high || i == s.CellHoverBloc;
        }
        

        internal static CourtDealState CourtDealStateOn(CourtHoverPair s, int i, bool enabled)
        {
            return CourtDealStateForHover(i, s.CellHoverBloc, s.DealHoverBloc, enabled);
        }
        

        internal static int CourtHoverLitCount(CourtHoverPair s, int what)
        {
            int n = 0;
            for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
            {
                bool lit = what == 0 ? CourtRingOn(s, i)
                    : what == 1 ? CourtFrameHiOn(s, i, false)
                    : CourtDealStateOn(s, i, true) == CourtDealState.Hover;
                if (lit) n++;
            }
            return n;
        }

        
        
        
        internal const string AmendGlyphArrow = "→";
        
        internal const float AmendGlyphFontSize = 24f;
        
        internal const float AmendLockBodyW = 10f, AmendLockBodyH = 8f, AmendLockBarT = 1.5f;
        
        internal const float AmendLockShackleW = 8f, AmendLockShackleH = 6.5f;
        
        internal static VotePanelV2Plan.Box AmendLockBodyBox()
        {
            VotePanelV2Plan.Box g = AmendSideGlyphBox();
            float cx = (g.X1 + g.X2) * 0.5f;
            return new VotePanelV2Plan.Box(cx - AmendLockBodyW * 0.5f, g.Y2 - AmendLockBodyH,
                cx + AmendLockBodyW * 0.5f, g.Y2);
        }
        
        internal static VotePanelV2Plan.Box AmendLockBarBox(int i)
        {
            VotePanelV2Plan.Box g = AmendSideGlyphBox();
            VotePanelV2Plan.Box b = AmendLockBodyBox();
            float cx = (g.X1 + g.X2) * 0.5f;
            float hx = AmendLockShackleW * 0.5f;
            float yTop = b.Y1 - AmendLockShackleH;      
            float yMid = b.Y1 - (AmendLockShackleH - AmendLockBarT);   
            if (i == 0)
                return new VotePanelV2Plan.Box(cx - hx, yMid, cx - hx + AmendLockBarT, b.Y1);
            if (i == 1)
                return new VotePanelV2Plan.Box(cx + hx - AmendLockBarT, yMid, cx + hx, b.Y1);
            return new VotePanelV2Plan.Box(cx - hx, yTop, cx + hx, yTop + AmendLockBarT);
        }
        
        
        internal const float LeftHeaderBaseY1 = 214f, LeftHeaderBaseY2 = 268f;
        internal const float HeaderShiftUp = 4f;
        internal static readonly VotePanelV2Plan.Box LeftHeader =
            new VotePanelV2Plan.Box(FX(124f) + ColShiftX, LeftHeaderBaseY1 - HeaderShiftUp,
                FX(500f) - ColShrink + ColShiftX, LeftHeaderBaseY2 - HeaderShiftUp);
        
        
        
        
        
        
        
        internal const float HeaderTextShiftUp = 11f;
        





        internal const float HeaderTextShiftLeft = 4f;
        internal static readonly VotePanelV2Plan.Box LeftHeaderText =
            new VotePanelV2Plan.Box(FX(124f) + ColShiftX - HeaderTextShiftLeft,
                LeftHeader.Y1 - HeaderTextShiftUp,
                FX(500f) - ColShrink + ColShiftX - HeaderTextShiftLeft,
                LeftHeader.Y2 - HeaderTextShiftUp);
        
        
        
        internal static readonly float LeftSeatsW = FX(482f) - FX(140f);
        internal static readonly float LeftSeatsCx = (LeftX1 + LeftX2) * 0.5f;
        



        internal const float LeftSeatsTopY = 313f;
        internal static readonly VotePanelV2Plan.Box LeftSeatsImage =
            new VotePanelV2Plan.Box(LeftSeatsCx - LeftSeatsW * 0.5f, LeftSeatsTopY,
                LeftSeatsCx + LeftSeatsW * 0.5f, LeftSeatsTopY + 342f * 122f / 234f);

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const bool ShowPartyWeightText = false;
        







        internal const bool ShowPartyGoButton = false;
        
        internal const float PartyNameRightPad = 24f;
        







        internal const bool ShowAmendGlyph = false;
        
        internal const bool ShowBlocSeatText = false;

        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const string RowSkinSprite = "sordland_button";
        
        internal const float RowSkinBorder = 20f;
        
        internal const bool RowSkinSliced = true;
        
        internal const bool RowSkinIsRoundHolder = false;

        
        internal static bool FitsNineSlice(VotePanelV2Plan.Box b, float border)
        {
            float need = border * 2f + 2f;
            return b.W >= need && b.H >= need;
        }

        internal static VotePanelV2Plan.Box PartyRow(int i)
        {
            float y = PartyRowTop + i * PartyRowStep;
            return new VotePanelV2Plan.Box(PartyRowX1, y, PartyRowX2, y + PartyRowH);
        }
        
        internal static VotePanelV2Plan.Box PartyLogo(int i)
        {
            VotePanelV2Plan.Box r = PartyRow(i);
            
            float ly = (r.H - 62f) * 0.5f;
            return new VotePanelV2Plan.Box(r.X1 + 18f, r.Y1 + ly, r.X1 + 18f + 62f, r.Y1 + ly + 62f);
        }
        
        internal static VotePanelV2Plan.Box PartyName(int i)
        {
            VotePanelV2Plan.Box r = PartyRow(i);
            
            
            
            
            
            float nh = VoteVisualPolish.PartyNameBottomOffset - VoteVisualPolish.PartyNameTopOffset;
            float ny = (r.H - nh) * 0.5f;
            return new VotePanelV2Plan.Box(r.X1 + 92f, r.Y1 + ny,
                r.X2 - PartyNameRightPad, r.Y1 + ny + nh);
        }
        



        internal static VotePanelV2Plan.Box PartyColorBar(int i)
        {
            VotePanelV2Plan.Box r = PartyRow(i);
            float inset = VoteVisualPolish.PartyColorBarInsetY;
            float w = VoteVisualPolish.PartyColorBarW;
            
            return new VotePanelV2Plan.Box(r.X1 + 8f, r.Y1 + inset, r.X1 + 8f + w, r.Y2 - inset);
        }
        
        internal static VotePanelV2Plan.Box PartyWeight(int i)
        {
            VotePanelV2Plan.Box r = PartyRow(i);
            return new VotePanelV2Plan.Box(r.X1 + 92f, r.Y1 + 50f, r.X2 - 84f, r.Y1 + 84f);
        }
        
        internal static VotePanelV2Plan.Box PartyGoButton(int i)
        {
            VotePanelV2Plan.Box r = PartyRow(i);
            
            
            float s = PartyGoSide;
            float cx = r.X2 - 46f;                 
            float cy = (r.Y1 + r.Y2) * 0.5f;        
            return new VotePanelV2Plan.Box(cx - s * 0.5f, cy - s * 0.5f, cx + s * 0.5f, cy + s * 0.5f);
        }

        
        internal static readonly float MidX1 = FX(533f) - ColShrink + ColShiftX,
            MidX2 = FX(1387f) + ColShrink + ColShiftX;
        internal static readonly VotePanelV2Plan.Box ParliamentLabel =
            new VotePanelV2Plan.Box(MidX1, 196f, MidX2, 242f);
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const int BarPeriodPx = 4;
        internal const int BarCellsParliament = 250;
        
        internal const int BarFramePx = 2;
        
        internal const int BarEdgeGapPx = 1;
        
        internal static int BarGridSpanPx
        {
            get { return (BarCellsParliament - 1) * BarPeriodPx + (BarPeriodPx - 1); }
        }
        



        internal static float BarInnerW { get { return 2 * BarEdgeGapPx + BarGridSpanPx; } }
        
        internal static float BarBoxW { get { return BarInnerW + 2 * BarFramePx; } }
        









        internal static VotePanelV2Plan.Box BarBoxCentered(float y1, float y2, float w)
        {
            float x1 = (float)Math.Round((MidX1 + MidX2) * 0.5f - w * 0.5f);
            return new VotePanelV2Plan.Box(x1, y1, x1 + w, y2);
        }
        internal static readonly VotePanelV2Plan.Box ParliamentBar = BarBoxCentered(247f, 282f, BarBoxW);
        internal static readonly VotePanelV2Plan.Box CourtLabel =
            new VotePanelV2Plan.Box(MidX1, 300f, MidX2, 346f);
        internal static readonly VotePanelV2Plan.Box CourtBar = BarBoxCentered(351f, 386f, BarBoxW);
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        
        
        
        
        
        
        
        
        
        
        
        
        

        








        internal static float PixelScaleX(int screenW)
        {
            float sw = screenW > 0 ? screenW : (int)CanvasW;
            return sw / CanvasW;
        }

        



        internal static float PixelScaleY(int screenH)
        {
            float sh = screenH > 0 ? screenH : (int)CanvasH;
            float m = CanvasMatchWidthOrHeight;
            float a = 1f, b = sh / CanvasH;
            if (m <= 0f) return a;
            if (m >= 1f) return b;
            return a * (1f - m) + b * m;
        }

        
        internal struct BarGrid
        {
            internal int Cells;
            
            internal int InnerPx;
            
            internal int PeriodPx;
            
            internal int CellPx;
            
            internal int GapPx;
            
            internal int TotalPx;
            
            internal int LeftPx;
            internal float Scale;
            
            internal float GridX1;
        }

        





        internal static BarGrid BarGridFor(VotePanelV2Plan.Box bar, int cells, float scale)
        {
            var g = new BarGrid();
            g.Cells = cells;
            g.Scale = scale > 0f ? scale : 1f;
            if (cells <= 0) return g;

            float pad = VoteVisualPolish.BarCellPad;
            float inner = bar.W - pad * 2f;
            float cw = inner / cells;
            float gapDesign = Math.Min(VoteVisualPolish.BarCellGapMax,
                Math.Max(VoteVisualPolish.BarCellGapMin, cw * 0.08f));

            g.InnerPx = (int)Math.Round(inner * g.Scale);
            g.GapPx = Math.Max(1, (int)Math.Round(gapDesign * g.Scale));
            g.PeriodPx = g.InnerPx / cells;
            if (g.PeriodPx <= g.GapPx) g.PeriodPx = g.GapPx + 1;   
            g.CellPx = g.PeriodPx - g.GapPx;
            
            g.TotalPx = (cells - 1) * g.PeriodPx + g.CellPx;
            g.LeftPx = (g.InnerPx - g.TotalPx) / 2;                
            
            
            
            
            
            g.GridX1 = (float)Math.Round((bar.X1 + pad + g.LeftPx / g.Scale) * g.Scale) / g.Scale;
            return g;
        }

        





        internal static VotePanelV2Plan.Box BarCell(VotePanelV2Plan.Box bar, int cells, int i)
        {
            return BarCell(bar, cells, i, 1f);
        }

        
        internal static VotePanelV2Plan.Box BarCell(VotePanelV2Plan.Box bar, int cells, int i, float scale)
        {
            if (cells <= 0 || i < 0 || i >= cells)
                return new VotePanelV2Plan.Box(bar.X1, bar.Y1, bar.X1, bar.Y1);
            BarGrid g = BarGridFor(bar, cells, scale);
            float x1 = g.GridX1 + (i * g.PeriodPx) / g.Scale;
            float x2 = x1 + g.CellPx / g.Scale;
            float y1 = bar.Y1 + VoteVisualPolish.BarCellPadY;
            float y2 = bar.Y2 - VoteVisualPolish.BarCellPadY;
            return new VotePanelV2Plan.Box(x1, y1, x2, y2);
        }

        




        internal static float BarThresholdX(VotePanelV2Plan.Box bar, int cells, float scale, float fraction)
        {
            
            bool segmented = VoteVisualPolish.BarCells;
            if (!segmented) return bar.X1 + bar.W * fraction;
            BarGrid g = BarGridFor(bar, cells, scale);
            int k = (int)Math.Round(fraction * cells);
            if (k < 0) k = 0;
            if (k > cells) k = cells;
            return g.GridX1 + (k * g.PeriodPx) / g.Scale;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float BarThresholdNumberW = 72f;
        
        internal const float BarThresholdNumberBottomGap = 5f;
        
        internal const float BarThresholdNumberH = 46f;
        








        internal static readonly float ParliamentBarLabelTextRightX = 813.5f + ColShiftX;
        




        internal static readonly float CourtBarLabelTextRightX = 738f + ColShiftX;

        




        internal static VotePanelV2Plan.Box BarThresholdNumber(VotePanelV2Plan.Box bar, int cells,
            float scale, float fraction)
        {
            float cx = BarThresholdX(bar, cells, scale, fraction);
            float y2 = bar.Y1 - BarThresholdNumberBottomGap;
            float y1 = y2 - BarThresholdNumberH;
            return new VotePanelV2Plan.Box(cx - BarThresholdNumberW * 0.5f, y1,
                cx + BarThresholdNumberW * 0.5f, y2);
        }
        





        internal static VotePanelV2Plan.Box BarThresholdTickBox(VotePanelV2Plan.Box bar, int cells,
            float scale, float fraction)
        {
            float x = BarThresholdX(bar, cells, scale, fraction) - 1f;
            return new VotePanelV2Plan.Box(x, bar.Y1 - 6f, x + 2f, bar.Y2 + 6f);
        }
        internal static readonly VotePanelV2Plan.Box AttitudeRule =
            new VotePanelV2Plan.Box(MidX1, 400f, MidX2, 401f);

        internal static readonly float AttitudeRowX1 = MidX1, AttitudeRowX2 = MidX2;
        
        
        
        
        
        
        
        
        
        internal const int AttitudeCols = 2;
        internal const float AttitudeCellGapX = 8f, AttitudeCellGapY = 2f;
        
        internal const float AttitudeAreaTop = 422f, AttitudeAreaBottom = 616f;
        
        internal static float AttitudeCellW
        {
            get
            {
                float w = (AttitudeRowX2 - AttitudeRowX1 - (AttitudeCols - 1) * AttitudeCellGapX) / AttitudeCols;
                return w;
            }
        }
        
        internal static float AttitudeCellH
        {
            get
            {
                float h = (AttitudeAreaBottom - AttitudeAreaTop - AttitudeCellGapY) / AttitudeCols;
                return h;
            }
        }
        
        internal const int AttitudeRowMax = 4;

        
        internal static VotePanelV2Plan.Box AttitudeRow(int i)
        {
            int col = ((i % AttitudeCols) + AttitudeCols) % AttitudeCols;
            int row = i / AttitudeCols;
            float x1 = AttitudeRowX1 + col * (AttitudeCellW + AttitudeCellGapX);
            float y1 = AttitudeAreaTop + row * (AttitudeCellH + AttitudeCellGapY);
            return new VotePanelV2Plan.Box(x1, y1, x1 + AttitudeCellW, y1 + AttitudeCellH);
        }
        
        internal static VotePanelV2Plan.Box AttitudeRowBar(int i)
        {
            VotePanelV2Plan.Box r = AttitudeRow(i);
            return new VotePanelV2Plan.Box(r.X1, r.Y1, r.X1 + 5f, r.Y2);
        }
        
        internal static VotePanelV2Plan.Box AttitudeRowLeft(int i)
        {
            
            
            VotePanelV2Plan.Box r = AttitudeRow(i);
            float split = r.Y1 + AttitudeCellH * 0.5f;
            return new VotePanelV2Plan.Box(r.X1 + 12f, r.Y1 + 2f, r.X2 - 12f, split);
        }
        




        internal static VotePanelV2Plan.Box AttitudeRowBadge(int i)
        {
            VotePanelV2Plan.Box r = AttitudeRow(i);
            float split = r.Y1 + AttitudeCellH * 0.5f;
            return new VotePanelV2Plan.Box(r.X1 + 12f, split, r.X2 - 12f, r.Y2 - 4f);
        }

        





        
        
        
        
        
        
        
        internal const float TierAreaTop = 620f + TierBandShiftDown, TierAreaBaseBottom = 902f, TierAreaGrowDown = 18f;
        

        internal const float TierBandShiftDown = 12f;
        
        internal const float TierAreaBottom = TierAreaBaseBottom + TierAreaGrowDown + TierBandShiftDown;
        





        internal static float TierAreaX1
        {
            get { return (MidX1 + MidX2) * 0.5f - TierGroupW * 0.5f; }
        }
        internal static float TierAreaX2
        {
            get { return (MidX1 + MidX2) * 0.5f + TierGroupW * 0.5f; }
        }
        







        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float TierBlockTop = TierAreaTop, TierBlockH = TierAreaBottom - TierAreaTop;
        internal static float TierBlockBottom { get { return TierBlockTop + TierBlockH; } }
        internal const float TierBlockW = 262f;
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float TierBlockGap = 50f;
        
        internal static float TierGroupW { get { return 3f * TierBlockW + 2f * TierBlockGap; } }
        

        internal static float TierBlockX0 { get { return (MidX1 + MidX2) * 0.5f - TierGroupW * 0.5f; } }
        




        internal static readonly VotePanelV2Plan.Box TierArea =
            new VotePanelV2Plan.Box(TierAreaX1, TierAreaTop, TierAreaX2, TierAreaBottom);
        
        internal const float TierChooseBottomInset = 12f;

        internal static VotePanelV2Plan.Box TierBlock(int i)
        {
            
            float x = TierBlockX0 + i * (TierBlockW + TierBlockGap);
            return new VotePanelV2Plan.Box(x, TierBlockTop, x + TierBlockW, TierBlockBottom);
        }
        
        internal static VotePanelV2Plan.Box TierPayText(int i)
        {
            
            
            
            
            
            
            
            VotePanelV2Plan.Box b = TierBlock(i);
            return new VotePanelV2Plan.Box(b.X1 + 12f, b.Y1 + TierHeadBottom,
                b.X2 - 12f, TierChooseButton(i).Y1);
        }
        




        internal static VotePanelV2Plan.Box TierGainText(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            return new VotePanelV2Plan.Box(b.X1 + TierGainTextLeftOffset, b.Y1 + TierHeadTop,
                b.X2 - 12f, b.Y1 + TierHeadBottom);
        }
        

        internal const float TierGainTextLeftOffset = 90f;
        

        internal const float TierPayLetterSpacing = 6f;
        
        internal const float TierHeadTop = 4.5f, TierHeadBottom = 47f;
        






        internal static VotePanelV2Plan.Box TierChooseButton(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float bottom = b.Y2 - TierChooseBottomInset;
            return new VotePanelV2Plan.Box(b.X1 + TierCardPadX, bottom - TierChooseH,
                b.X2 - TierCardPadX, bottom);
        }

        
        
        
        
        internal static VotePanelV2Plan.Box TierCardFrameBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float k = TierCardFrameInset;
            return new VotePanelV2Plan.Box(b.X1 + k, b.Y1 + k, b.X2 - k, b.Y2 - k);
        }
        
        internal const float TierCardBadgeSide = 10f;
        internal static VotePanelV2Plan.Box TierCardBadgeBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float k = TierCardFrameInset + 6f;
            return new VotePanelV2Plan.Box(b.X2 - k - TierCardBadgeSide, b.Y1 + k,
                b.X2 - k, b.Y1 + k + TierCardBadgeSide);
        }
        












        internal const bool TierHeadLabelOn = false;
        
        internal static string TierHeadCostHead { get { return L10n.T("耗 ", "Costs "); } }
        internal static string TierHeadGainHead { get { return L10n.T(" · 态度 +", " · Attitude +"); } }
        internal static string TierHeadLabel(int tier)
        {
            return TierHeadCostHead + tier.ToString(CultureInfo.InvariantCulture)
                + TierHeadGainHead + tier.ToString(CultureInfo.InvariantCulture);
        }
        
        internal static string TierPaidHead { get { return L10n.T("已付 ", "Paid "); } }
        internal static string TierPaidLabel(int tier)
        {
            return TierPaidHead + tier.ToString(CultureInfo.InvariantCulture) + TierPayTail;
        }

        
        
        
        
        internal const float TierCardPadX = 14f;
        
        internal const float TierChooseH = 44f;
        
        internal const float TierCardFrameInset = 4f;
        internal const float TierCardFrameThin = 1f, TierCardFrameThick = 2f;
        

        internal const float TierIconSide = 39f;
        

        internal const float TierTickStart = 62f;
        
        internal const float TierTickCyOffset = 24f;
        
        internal const int TierTickCount = 3;
        internal const float TierTickW = 4f, TierTickH = 16f, TierTickGap = 4f;

        
        internal static VotePanelV2Plan.Box TierTickBox(int i, int k)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float x = b.X1 + TierTickStart + k * (TierTickW + TierTickGap);
            float cy = b.Y1 + TierTickCyOffset;          
            return new VotePanelV2Plan.Box(x, cy - TierTickH * 0.5f, x + TierTickW, cy + TierTickH * 0.5f);
        }
        
        internal static int TierTicksLit(int tierSlot)
        {
            int n = tierSlot + 1;
            if (n < 1) n = 1;
            if (n > TierTickCount) n = TierTickCount;
            return n;
        }

        
        
        
        
        
        

        internal const float TierIconTopOffset = 4.5f;
        
        internal const float TierIconLeftOffset = 14f;

        














        internal static VotePanelV2Plan.Box TierIconBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float x = b.X1 + TierIconLeftOffset;
            float y = b.Y1 + TierIconTopOffset;
            return new VotePanelV2Plan.Box(x, y, x + TierIconSide, y + TierIconSide);
        }

        
        
        
        
        
        
        
        
        internal const float TierHeadRuleY = 46f, TierHeadRuleH = 1f;
        
        internal const float TierFootRuleGap = 4f, TierFootRuleH = 1f;
        
        internal const float TierCardArchiveInset = 6f;
        
        internal const float TierCardArchiveW = 1f;
        
        internal const float TierCardArchiveCornerLen = 10f, TierCardArchiveCornerW = 1f;
        
        internal const float TierCardFaceInset = 5f;
        



        internal const float TierCardWatermarkScale = 0.85f;
        
        internal const float TierCardNameRuleW = 32f, TierCardNameRuleH = 1f, TierCardNameRuleOffsetY = 20f;
        
        internal const float TierCardStampBarH = 2f, TierCardStampBarBottomInset = 6f,
            TierCardStampBarXInset = 14f;
        
        internal const float TierTickIconGapMin = 8f;
        
        internal const float TierIconLeftMarginMin = 12f;

        
        internal static VotePanelV2Plan.Box TierCardFaceBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float k = TierCardFaceInset;
            return new VotePanelV2Plan.Box(b.X1 + k, b.Y1 + k, b.X2 - k, b.Y2 - k);
        }

        
        internal static VotePanelV2Plan.Box TierCardArchiveBox(int i)
        {
            VotePanelV2Plan.Box fr = TierCardFrameBox(i);
            float k = TierCardArchiveInset;
            return new VotePanelV2Plan.Box(fr.X1 + k, fr.Y1 + k, fr.X2 - k, fr.Y2 - k);
        }

        
        internal static VotePanelV2Plan.Box TierCardHeadRuleBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i), a = TierCardArchiveBox(i);
            float y = b.Y1 + TierHeadRuleY;
            return new VotePanelV2Plan.Box(a.X1, y, a.X2, y + TierHeadRuleH);
        }

        
        internal static VotePanelV2Plan.Box TierCardFootRuleBox(int i)
        {
            VotePanelV2Plan.Box a = TierCardArchiveBox(i), cb = TierChooseButton(i);
            float y = cb.Y1 - TierFootRuleGap;
            return new VotePanelV2Plan.Box(a.X1, y, a.X2, y + TierFootRuleH);
        }

        



        internal static VotePanelV2Plan.Box TierCardWatermarkBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float fullY1 = b.Y1 + TierHeadBottom;
            float fullY2 = TierCardFootRuleBox(i).Y1;
            float cx = (b.X1 + b.X2) * 0.5f;
            float cy = (fullY1 + fullY2) * 0.5f;
            float w = b.W * TierCardWatermarkScale;
            float h = (fullY2 - fullY1) * TierCardWatermarkScale;
            return new VotePanelV2Plan.Box(cx - w * 0.5f, cy - h * 0.5f,
                cx + w * 0.5f, cy + h * 0.5f);
        }

        




        internal static void TierCardWatermarkCrop(int texW, int texH,
            out float rx, out float ry, out float rw, out float rh)
        {
            VotePanelV2Plan.Box wm = TierCardWatermarkBox(0);
            float target = wm.W / wm.H;
            float src = texW / (float)texH;
            if (src > target)
            {
                rh = texH;
                rw = texH * target;
                rx = (texW - rw) * 0.5f;
                ry = 0f;
            }
            else
            {
                rw = texW;
                rh = texW / target;
                rx = 0f;
                ry = (texH - rh) * 0.5f;
            }
        }

        
        internal static VotePanelV2Plan.Box TierCardNameRuleBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i), pay = TierPayText(i);
            float cx = (b.X1 + b.X2) * 0.5f;
            float cy = (pay.Y1 + pay.Y2) * 0.5f + TierCardNameRuleOffsetY;
            float hw = TierCardNameRuleW * 0.5f;
            return new VotePanelV2Plan.Box(cx - hw, cy, cx + hw, cy + TierCardNameRuleH);
        }

        
        internal static VotePanelV2Plan.Box TierCardStampBarBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float y2 = b.Y2 - TierCardStampBarBottomInset;
            float y1 = y2 - TierCardStampBarH;
            return new VotePanelV2Plan.Box(b.X1 + TierCardStampBarXInset, y1,
                b.X2 - TierCardStampBarXInset, y2);
        }

        



        internal static VotePanelV2Plan.Box TierCardArchiveCornerBox(int i, int corner, int seg)
        {
            VotePanelV2Plan.Box a = TierCardArchiveBox(i);
            float len = TierCardArchiveCornerLen, w = TierCardArchiveCornerW;
            bool left = (corner == 0 || corner == 2);
            bool top = (corner == 0 || corner == 1);
            if (seg == 0)
            {
                float x1 = left ? a.X1 : a.X2 - len;
                float y1 = top ? a.Y1 : a.Y2 - w;
                return new VotePanelV2Plan.Box(x1, y1, x1 + len, y1 + w);
            }
            else
            {
                float x1 = left ? a.X1 : a.X2 - w;
                float y1 = top ? a.Y1 : a.Y2 - len;
                return new VotePanelV2Plan.Box(x1, y1, x1 + w, y1 + len);
            }
        }

        






        internal static string TierIconKey(int tier)
        {
            switch (tier)
            {
                case 1: return "person";
                case 2: return "deal";
                case 4: return "cash";
                default: return null;
            }
        }

        







        
        
        
        
        
        
        
        
        
        
        
        internal const float FinishGapBeforeAdjust = 10f;
        internal const float FinishShiftDown = 24f;
        internal const float FinishHeightGrow = 20f;
        
        internal const float FinishShiftDown2 = 32f;
        
        internal const float FinishTopY = TierAreaBaseBottom + FinishGapBeforeAdjust
            + FinishShiftDown + FinishShiftDown2;
        
        internal const float FinishBottomY = FinishTopY + VanillaBtnWideH + FinishHeightGrow;
        internal static readonly VotePanelV2Plan.Box FinishButton =
            new VotePanelV2Plan.Box(
                (MidX1 + MidX2) * 0.5f - VanillaBtnWideW * 0.5f,
                FinishTopY,
                (MidX1 + MidX2) * 0.5f + VanillaBtnWideW * 0.5f,
                FinishBottomY);

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const string FinishFontName = "Lora-Regular SDF";
        
        internal const float FinishFontSize = 21f;
        
        internal const float FinishTextR = 0.851f, FinishTextG = 0.839f, FinishTextB = 0.839f;
        




        internal const float FinishSpriteAlpha = 1f;
        
        internal const float VanillaFinishAlpha = 0.698f;

        
        
        
        
        
        
        
        
        
        
        
        
        internal const bool OpaquePanel = true;
        
        internal const float LegacyBackdropAlpha = 0.985f;
        
        internal const float LegacyPanelAlpha = 0.502f;
        
        internal const float LegacyRowAlpha = 0.698f;

        
        internal static readonly float RightX1 = FX(1412f) + ColShrink + ColShiftX,
            RightX2 = FX(1802f) + ColShiftX;
        
        
        internal static readonly VotePanelV2Plan.Box RightTopPanel =
            new VotePanelV2Plan.Box(RightX1, 196f, RightX2, LeftTopBottomY);
        internal static readonly VotePanelV2Plan.Box RightBottomPanel =
            new VotePanelV2Plan.Box(RightX1, RightBottomTopY, RightX2, 1066f);
        






        internal const float RightBottomTopY = 535f;
        
        
        internal const float RightHeaderBaseY1 = 216f, RightHeaderBaseY2 = 268f;
        internal static readonly VotePanelV2Plan.Box RightHeader =
            new VotePanelV2Plan.Box(FX(1436f) + ColShrink + ColShiftX, RightHeaderBaseY1 - HeaderShiftUp,
                FX(1790f) + ColShiftX, RightHeaderBaseY2 - HeaderShiftUp);
        
        internal static readonly VotePanelV2Plan.Box RightHeaderText =
            new VotePanelV2Plan.Box(FX(1436f) + ColShrink + ColShiftX - HeaderTextShiftLeft,
                RightHeader.Y1 - HeaderTextShiftUp,
                FX(1790f) + ColShiftX - HeaderTextShiftLeft,
                RightHeader.Y2 - HeaderTextShiftUp);
        internal static readonly VotePanelV2Plan.Box RightCaption =
            new VotePanelV2Plan.Box(FX(1436f) + ColShrink + ColShiftX, 486f,
                FX(1790f) + ColShiftX, 524f);

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static readonly float CourtGridX1 = FX(1426f) + ColShrink + ColShiftX,
            CourtGridX2 = FX(1788f) + ColShiftX;
        
        internal const int CourtGridCols = 2;
        
        internal const float CourtGridGapX = 8f, CourtGridGapY = 10f;
        
        internal static float CourtGridBottomY { get { return ColumnBottomLineY; } }
        
        internal const float CourtCellPadX = 8f;
        
        internal const float CourtCellPadTop = 6f, CourtCellPadBottom = 8f;
        






        internal const float CourtPortraitAspect = 500f / 580f;
        
        internal static float CourtCellW
        {
            get { return (CourtGridX2 - CourtGridX1 - (CourtGridCols - 1) * CourtGridGapX) / CourtGridCols; }
        }
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        








        internal static float CourtPortraitW { get { return CourtCellW - 2f * CourtCellPadX; } }
        
        internal static float CourtPortraitH { get { return CourtPortraitW / CourtPortraitAspect; } }
        







        internal const float CourtButtonH = 28f;
        








        internal static float CourtButtonGap
        {
            get { return CourtCellH - CourtCellPadTop - CourtPortraitH - CourtButtonH - CourtCellPadBottom; }
        }
        







        internal const float CourtGridTopY = 539.36f;
        




        internal static float CourtCellH
        {
            get { return (ColumnBottomLineY - CourtGridTopY - (CourtGridCols - 1) * CourtGridGapY) / CourtGridCols; }
        }
        
        internal static float CourtGridH
        {
            get { return CourtGridCols * CourtCellH + (CourtGridCols - 1) * CourtGridGapY; }
        }
        




        internal static float CourtGridTop
        {
            get { return CourtGridTopY; }
        }
        
        internal static VotePanelV2Plan.Box CourtGridFrame()
        {
            return new VotePanelV2Plan.Box(CourtGridX1, CourtGridTop, CourtGridX2, ColumnBottomLineY);
        }
        



        internal static VotePanelV2Plan.Box CourtCell(int i)
        {
            int col = ((i % CourtGridCols) + CourtGridCols) % CourtGridCols;
            int row = i / CourtGridCols;
            float x1 = CourtGridX1 + col * (CourtCellW + CourtGridGapX);
            float y1 = CourtGridTop + row * (CourtCellH + CourtGridGapY);
            return new VotePanelV2Plan.Box(x1, y1, x1 + CourtCellW, y1 + CourtCellH);
        }
        
        
        
        
        
        
        
        
        
        
        
        
        
        





        internal static VotePanelV2Plan.Box CourtCellPortrait(int i)
        {
            VotePanelV2Plan.Box c = CourtCell(i);
            float w = CourtPortraitW;                    
            float h = CourtPortraitH;
            float areaTop = c.Y1 + CourtCellPadTop;      
            float y1 = areaTop;                          
            float cx = (c.X1 + c.X2) * 0.5f;             
            return new VotePanelV2Plan.Box(cx - w * 0.5f, y1, cx + w * 0.5f, y1 + h);
        }
        





        internal static VotePanelV2Plan.Box CourtDealBox(int i)
        {
            VotePanelV2Plan.Box c = CourtCell(i);
            VotePanelV2Plan.Box p = CourtCellPortrait(i);
            float x1 = c.X1 + CourtCellPadX, x2 = c.X2 - CourtCellPadX;
            float y1 = p.Y2 + CourtButtonGap;
            return new VotePanelV2Plan.Box(x1, y1, x2, y1 + CourtButtonH);
        }
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        



        internal const float CourtDealIconSide = 20f;
        
        internal const float CourtDealIconGap = 6f;
        








        internal const float CourtDealTextHalfW = 28f;

        
        internal static float CourtDealTextHalfWNow
        {
            get { return CourtDealPlanTextWidth(CourtDealText) * 0.5f; }
        }

        
        internal static float CourtDealPlanTextWidth(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0f;
            float f = CourtDealFontSize, ls = CourtDealLetterSpacing, w = 0f;
            for (int i = 0; i < s.Length; i++)
                w += (s[i] < 0x80) ? f * VoteVisualPolish.AsciiWidthFactor : f;
            if (s.Length > 1) w += (s.Length - 1) * ls;
            return w;
        }
        

        internal const float CourtDealTextSlack = 8f;
        

        internal static float CourtDealTextShift { get { return (CourtDealIconSide + CourtDealIconGap) * 0.5f; } }
        





        internal static VotePanelV2Plan.Box CourtDealIconBox(int i)
        {
            VotePanelV2Plan.Box d = CourtDealBox(i);
            float cx = (d.X1 + d.X2) * 0.5f;
            float groupW = CourtDealIconSide + CourtDealIconGap + 2f * CourtDealTextHalfWNow;
            float x1 = cx - groupW * 0.5f;
            float x2 = x1 + CourtDealIconSide;
            float cy = (d.Y1 + d.Y2) * 0.5f;
            return new VotePanelV2Plan.Box(x1, cy - CourtDealIconSide * 0.5f, x2, cy + CourtDealIconSide * 0.5f);
        }
        






        internal static VotePanelV2Plan.Box CourtDealTextBox(int i)
        {
            VotePanelV2Plan.Box d = CourtDealBox(i);
            float cx = (d.X1 + d.X2) * 0.5f + CourtDealTextShift;
            float half = CourtDealTextHalfWNow + CourtDealTextSlack;
            return new VotePanelV2Plan.Box(cx - half, d.Y1, cx + half, d.Y2);
        }
        
        internal static VotePanelV2Plan.Box CourtCellFrame(int i) { return CourtCellPortrait(i); }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float CourtPanelFrameW = 1f;
        
        internal static VotePanelV2Plan.Rgb CourtPanelFrame { get { return AmendSlotBorder; } }
        
        internal const float CourtPanelFrameAlphaOuter = 1f;
        
        internal const float CourtPanelFrameAlphaInner = 0.45f;
        
        internal static float CourtPanelFrameInnerInset { get { return VoteVisualPolish.PanelInnerInset; } }
        

        internal static bool PanelFrameGold(string panelName)
        {
            return panelName == "OI VP Right Bottom";
        }
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        




        internal static VotePanelV2Plan.Box CourtHoverRingBox(int i) { return CourtCellPortrait(i); }
        




        internal static bool CourtHoverRingHugsPortrait(int i)
        {
            VotePanelV2Plan.Box r = CourtHoverRingBox(i);
            VotePanelV2Plan.Box p = CourtCellPortrait(i);
            VotePanelV2Plan.Box c = CourtCell(i);
            VotePanelV2Plan.Box d = CourtDealBox(i);
            bool sameAsPortrait = Math.Abs(r.X1 - p.X1) < 0.01f && Math.Abs(r.X2 - p.X2) < 0.01f
                && Math.Abs(r.Y1 - p.Y1) < 0.01f && Math.Abs(r.Y2 - p.Y2) < 0.01f;
            bool smallerThanCell = (r.W * r.H) < (c.W * c.H) - 1f;
            bool noDeal = !VotePanelV2Plan.Overlaps(r, d);
            return sameAsPortrait && smallerThanCell && noDeal;
        }
        







        internal static bool CourtHoverRingLit(int i, int hoverBloc)
        {
            if (i < 0 || i >= VoteModelPlan.CourtBloc4Count) return false;
            return i == hoverBloc;
        }
        



        internal static int CourtHoverRingLitCount(int hoverBloc)
        {
            int n = 0;
            for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                if (CourtHoverRingLit(i, hoverBloc)) n++;
            return n;
        }
        
        
        internal const float CourtCrestSide = 22f;
        
        internal const float CourtCrestInset = 4f;
        



        internal static VotePanelV2Plan.Box CourtCellCrest(int i)
        {
            VotePanelV2Plan.Box p = CourtCellPortrait(i);
            float x1 = p.X1 + CourtCrestInset;
            float y1 = p.Y1 + CourtCrestInset;
            return new VotePanelV2Plan.Box(x1, y1, x1 + CourtCrestSide, y1 + CourtCrestSide);
        }
        
        internal const int BlocPipCountLegacy = VoteUiData.CourtSeats;
        
        
        
        
        
        
        
        
        internal const float BlocRowTop = 582f, BlocRowH = 108f, BlocRowStep = 119f;
        internal static VotePanelV2Plan.Box BlocRow(int i)
        {
            float y = BlocRowTop + i * BlocRowStep;
            return new VotePanelV2Plan.Box(FX(1426f) + ColShrink + ColShiftX, y,
                FX(1788f) + ColShiftX, y + BlocRowH);
        }

        
        


        internal const int ChiefJusticeDotIndex = 10;
        




        internal const float CourtChiefRingSide = 52f;
        internal static VotePanelV2Plan.Box CourtChiefRingBox()
        {
            float[] c = CourtDotCenter(ChiefJusticeDotIndex);
            float h = CourtChiefRingSide * 0.5f;
            return new VotePanelV2Plan.Box(c[0] - h, c[1] - h, c[0] + h, c[1] + h);
        }
        
        
        

        
        
        
        




        internal const float CourtRulerY = 470f;
        
        internal static readonly float CourtRulerX1 = RightX1 + 24f, CourtRulerX2 = RightX2 - 24f;
        
        internal const float CourtRulerTickH = 8f, CourtRulerThresholdTickH = 18f, CourtRulerTickW = 2f;
        
        internal const float CourtRulerNumberFontSize = 20f;
        
        internal static int CourtRulerTickCount() { return VoteUiData.CourtSeats + 1; }
        
        internal static int CourtRulerThresholdTick() { return VoteUiData.CourtThreshold; }
        
        internal static float CourtRulerTickX(int i)
        {
            int n = CourtRulerTickCount();
            if (n < 2) return (CourtRulerX1 + CourtRulerX2) * 0.5f;
            if (i < 0) i = 0;
            if (i > n - 1) i = n - 1;
            return CourtRulerX1 + (CourtRulerX2 - CourtRulerX1) * ((float)i / (n - 1));
        }
        
        internal static VotePanelV2Plan.Box CourtRulerTickBox(int i)
        {
            float x = CourtRulerTickX(i);
            float h = (i == CourtRulerThresholdTick()) ? CourtRulerThresholdTickH : CourtRulerTickH;
            return new VotePanelV2Plan.Box(x - CourtRulerTickW * 0.5f, CourtRulerY,
                x + CourtRulerTickW * 0.5f, CourtRulerY + h);
        }
        
        internal static VotePanelV2Plan.Box CourtRulerBaseBox()
        {
            return new VotePanelV2Plan.Box(CourtRulerX1, CourtRulerY, CourtRulerX2, CourtRulerY + 1f);
        }
        
        internal static VotePanelV2Plan.Box CourtRulerPointerBox()
        {
            float x = CourtRulerTickX(CourtRulerThresholdTick());
            float y = CourtRulerY - 6f;
            return new VotePanelV2Plan.Box(x - 4f, y - 4f, x + 4f, y + 4f);
        }
        
        internal static VotePanelV2Plan.Box CourtRulerNumberBox()
        {
            float x = CourtRulerTickX(CourtRulerThresholdTick());
            float y1 = CourtRulerY + CourtRulerThresholdTickH + 4f;
            return new VotePanelV2Plan.Box(x - 24f, y1, x + 24f, y1 + 28f);
        }

        
        
        
        
        
        
        
        
        
        
        
        internal static readonly float CourtCx = FX(1607f) + ColShrink * 0.5f + ColShiftX;   
        internal const float CourtRowY0 = 338f, CourtRowStep = 43f, CourtDotStep = 44f;
        internal const float CourtDotR = 18f;

        
        internal static float[] CourtDotCenter(int i)
        {
            if (i < 0 || i >= VoteUiData.CourtSeats) return new float[] { CourtCx, CourtRowY0 };
            int row, col, n;
            if (i < 5) { row = 0; col = i; n = 5; }
            else if (i < 10) { row = 1; col = i - 5; n = 5; }
            else { row = 2; col = 0; n = 1; }
            float x = CourtCx + (col - (n - 1) * 0.5f) * CourtDotStep;
            float y = CourtRowY0 + row * CourtRowStep;
            return new float[] { x, y };
        }

        internal static VotePanelV2Plan.Box CourtDot(int i)
        {
            float[] c = CourtDotCenter(i);
            return new VotePanelV2Plan.Box(c[0] - CourtDotR, c[1] - CourtDotR, c[0] + CourtDotR, c[1] + CourtDotR);
        }

        
        
        internal static readonly VotePanelV2Plan.Box SealLeft =
            new VotePanelV2Plan.Box(LeftX1, 196f, LeftX2, 1066f);
        internal static readonly VotePanelV2Plan.Box SealRight =
            new VotePanelV2Plan.Box(RightX1, 196f, RightX2, 1066f);

        
        
        
        
        
        
        
        
        
        
        
        
        
        internal struct SealTapeSpec
        {
            
            internal float AngleDeg;
            
            internal float PerpOffset;
            
            internal float YOffset;
            
            internal float Thickness;

            internal SealTapeSpec(float angleDeg, float perpOffset, float yOffset, float thickness)
            { AngleDeg = angleDeg; PerpOffset = perpOffset; YOffset = yOffset; Thickness = thickness; }
        }

        
        internal static readonly SealTapeSpec[] SealTapesLeft = new SealTapeSpec[]
        {
            new SealTapeSpec( 74f,  +30f, -200f, 52f),
            new SealTapeSpec( 48f, -100f,  -60f, 44f),
            new SealTapeSpec( 22f,  +40f, +120f, 48f),
            new SealTapeSpec(-70f,  -40f, +180f, 58f),
            new SealTapeSpec(-36f, +120f, -140f, 46f),
            new SealTapeSpec(-14f,  -90f, +220f, 40f),
        };

        
        internal static readonly SealTapeSpec[] SealTapesRight = new SealTapeSpec[]
        {
            new SealTapeSpec(-62f,  +30f, -190f, 52f),
            new SealTapeSpec( 18f,  -90f,  -90f, 44f),
            new SealTapeSpec( 56f, +110f, +150f, 56f),
            new SealTapeSpec(-30f, -110f, -150f, 48f),
            new SealTapeSpec( 72f,  -20f,  +60f, 42f),
        };

        
        internal static float SealTapeCenterX(SealTapeSpec t, VotePanelV2Plan.Box col)
        {
            double th = t.AngleDeg * Math.PI / 180.0;
            return (float)((col.X1 + col.X2) * 0.5f - Math.Sin(th) * t.PerpOffset);
        }
        
        internal static float SealTapeCenterY(SealTapeSpec t, VotePanelV2Plan.Box col)
        {
            double th = t.AngleDeg * Math.PI / 180.0;
            return (float)((col.Y1 + col.Y2) * 0.5f + Math.Cos(th) * t.PerpOffset + t.YOffset);
        }

        




        internal static float MaxTapeLengthInside(float cx, float cy, float angleDeg, float thickness,
            VotePanelV2Plan.Box box)
        {
            double th = angleDeg * Math.PI / 180.0;
            float c = (float)Math.Abs(Math.Cos(th));
            float s = (float)Math.Abs(Math.Sin(th));
            float lim = float.MaxValue;
            if (c > 1e-4f)
            {
                float dx = Math.Min(cx - box.X1, box.X2 - cx);
                lim = Math.Min(lim, (2f * dx - thickness * s) / c);
            }
            if (s > 1e-4f)
            {
                float dy = Math.Min(cy - box.Y1, box.Y2 - cy);
                lim = Math.Min(lim, (2f * dy - thickness * c) / s);
            }
            if (lim == float.MaxValue || lim < 1f) lim = 0f;
            return lim;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        



        internal const bool SealTapeSpanToEdge = true;

        






        internal static float SealTapeSpan(SealTapeSpec t, VotePanelV2Plan.Box col, bool spanToEdge,
            out float cx, out float cy)
        {
            cx = SealTapeCenterX(t, col);
            cy = SealTapeCenterY(t, col);
            if (spanToEdge)
            {
                double th = t.AngleDeg * Math.PI / 180.0;
                float c = (float)Math.Abs(Math.Cos(th));
                float s = (float)Math.Abs(Math.Sin(th));
                float Lx = c > 1e-4f ? (col.W - t.Thickness * s) / c : float.MaxValue;
                float Ly = s > 1e-4f ? (col.H - t.Thickness * c) / s : float.MaxValue;
                if (Lx <= Ly)
                {
                    cx = (col.X1 + col.X2) * 0.5f;
                    float ey = Lx * 0.5f * s + t.Thickness * 0.5f * c;
                    float lo = col.Y1 + ey, hi = col.Y2 - ey;
                    cy = lo <= hi ? Math.Min(Math.Max(cy, lo), hi) : (col.Y1 + col.Y2) * 0.5f;
                }
                else
                {
                    cy = (col.Y1 + col.Y2) * 0.5f;
                    float ex = Ly * 0.5f * c + t.Thickness * 0.5f * s;
                    float lo = col.X1 + ex, hi = col.X2 - ex;
                    cx = lo <= hi ? Math.Min(Math.Max(cx, lo), hi) : (col.X1 + col.X2) * 0.5f;
                }
            }
            return MaxTapeLengthInside(cx, cy, t.AngleDeg, t.Thickness, col);
        }

        
        internal static VotePanelV2Plan.Box SealTapeBox(SealTapeSpec t, VotePanelV2Plan.Box col)
        {
            return SealTapeBox(t, col, SealTapeSpanToEdge);
        }

        
        internal static VotePanelV2Plan.Box SealTapeBox(SealTapeSpec t, VotePanelV2Plan.Box col,
            bool spanToEdge)
        {
            float cx, cy;
            float len = SealTapeSpan(t, col, spanToEdge, out cx, out cy);
            return new VotePanelV2Plan.Box(cx - len * 0.5f, cy - t.Thickness * 0.5f,
                cx + len * 0.5f, cy + t.Thickness * 0.5f);
        }

        
        internal static VotePanelV2Plan.Box SealTapeRotatedAabb(SealTapeSpec t, VotePanelV2Plan.Box col)
        {
            return SealTapeRotatedAabb(t, col, SealTapeSpanToEdge);
        }

        
        internal static VotePanelV2Plan.Box SealTapeRotatedAabb(SealTapeSpec t, VotePanelV2Plan.Box col,
            bool spanToEdge)
        {
            float cx, cy;
            float len = SealTapeSpan(t, col, spanToEdge, out cx, out cy);
            double th = t.AngleDeg * Math.PI / 180.0;
            float c = (float)Math.Abs(Math.Cos(th));
            float s = (float)Math.Abs(Math.Sin(th));
            float ex = len * 0.5f * c + t.Thickness * 0.5f * s;
            float ey = len * 0.5f * s + t.Thickness * 0.5f * c;
            return new VotePanelV2Plan.Box(cx - ex, cy - ey, cx + ex, cy + ey);
        }

        



        internal static bool SealTapeSpansColumn(SealTapeSpec t, VotePanelV2Plan.Box col, bool spanToEdge)
        {
            VotePanelV2Plan.Box a = SealTapeRotatedAabb(t, col, spanToEdge);
            bool spanX = Math.Abs(a.X1 - col.X1) <= SealTapeEdgeTolerance
                && Math.Abs(a.X2 - col.X2) <= SealTapeEdgeTolerance;
            bool spanY = Math.Abs(a.Y1 - col.Y1) <= SealTapeEdgeTolerance
                && Math.Abs(a.Y2 - col.Y2) <= SealTapeEdgeTolerance;
            return spanX || spanY;
        }

        
        internal const float SealTapeEdgeTolerance = 1.5f;

        




        internal const float SealDangerInset = 0f;
        
        internal const float SealDangerPadY = 24f;
        
        internal const float SealDangerBandH = 38f;

        internal static VotePanelV2Plan.Box SealDangerTop(VotePanelV2Plan.Box col)
        {
            return new VotePanelV2Plan.Box(col.X1 + SealDangerInset, col.Y1 + SealDangerPadY,
                col.X2 - SealDangerInset, col.Y1 + SealDangerPadY + SealDangerBandH);
        }

        internal static VotePanelV2Plan.Box SealDangerBottom(VotePanelV2Plan.Box col)
        {
            return new VotePanelV2Plan.Box(col.X1 + SealDangerInset,
                col.Y2 - SealDangerPadY - SealDangerBandH,
                col.X2 - SealDangerInset, col.Y2 - SealDangerPadY);
        }
        




        internal static VotePanelV2Plan.Box SealPlate(VotePanelV2Plan.Box col)
        {
            float my = (col.Y1 + col.Y2) * 0.5f;
            float half = VoteVisualPolish.SealPlateH * 0.5f;
            return new VotePanelV2Plan.Box(col.X1 + VoteVisualPolish.SealPlatePadX, my - half,
                col.X2 - VoteVisualPolish.SealPlatePadX, my + half);
        }

        
        
        
        
        internal static string HeaderLegislative { get { return L10n.T("大国民议会", "Grand National Assembly"); } }
        internal static string HeaderCourt { get { return L10n.T("最高法院", "Supreme Court"); } }
        internal static string AttitudeRowTailText { get { return L10n.T("对这一总统令", "on this decree"); } }
        internal static string TierChooseText { get { return L10n.T("选择", "Choose"); } }
        internal static string TierPayHead { get { return L10n.T("付 ", "Pay "); } }
        internal static string TierPayTail { get { return L10n.T(" 财富", " wealth"); } }
        internal static string TierGainHead { get { return L10n.T("态度 +", "Attitude +"); } }
        
        internal static string FinishText { get { return L10n.T("完成", "Finish"); } }
        internal static string CourtCaption { get { return L10n.T("11 席 · 合宪门槛 6", "11 seats · Constitution threshold 6"); } }
        



        internal const bool ShowCourtCaption = false;
        internal static string WeightHead { get { return L10n.T("权重 ", "Weight "); } }
        internal static string SeatHead { get { return L10n.T("席位 ", "Seats "); } }
        internal static string UnknownBadge { get { return L10n.T("【未定】", "[Undecided]"); } }

        









        internal static string TitleFor(string decreeName, string resolvedTitle = null)
        {
            string nm = string.IsNullOrEmpty(resolvedTitle) ? null : resolvedTitle;
            if (nm == null) nm = string.IsNullOrEmpty(decreeName) ? L10n.T("（未知法令）", "(unknown decree)") : decreeName;
            return L10n.T("大国民议会与最高法院对于《", "The Grand National Assembly and the Supreme Court on ")
                 + nm
                 + (L10n.Lang == "en" ? "" : "》的态度");
        }

        
        internal static string TierPayLabel(int tier)
        {
            return TierPayHead + tier.ToString(CultureInfo.InvariantCulture) + TierPayTail;
        }

        
        internal static string TierGainLabel(int tier)
        {
            return TierGainHead + tier.ToString(CultureInfo.InvariantCulture);
        }

        
        
        

        





        internal static int[] PartyCellIndices(string group)
        {
            var l = new List<int>();
            if (string.IsNullOrEmpty(group)) return l.ToArray();
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
                if (string.Equals(VoteUiData.Cells[i].Group, group, StringComparison.Ordinal)) l.Add(i);
            return l.ToArray();
        }

        
        internal static int[] Tiers() { return VotePanelPlan.BribeTiers; }

        
        
        
        
        
        internal struct SelfUiState
        {
            





            internal string Group;
            
            internal int Cell;
        }

        





        internal static SelfUiState Initial()
        {
            return new SelfUiState { Group = null, Cell = -1 };
        }

        






        internal static SelfUiState ChooseParty(SelfUiState s, string group)
        {
            string g = string.IsNullOrEmpty(group) ? null : group;
            
            if (g != null && string.Equals(g, s.Group, StringComparison.Ordinal)) g = null;
            s.Group = g;
            s.Cell = -1;
            return s;
        }

        
        internal static SelfUiState ChooseCell(SelfUiState s, int slot)
        {
            int[] cells = PartyCellIndices(s.Group);
            if (slot < 0 || slot >= cells.Length) return s;
            s.Cell = cells[slot];
            return s;
        }

        



        internal static int[] VisibleCells(SelfUiState s)
        {
            return PartyCellIndices(s.Group);
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static bool PartySelected(SelfUiState s)
        {
            return !string.IsNullOrEmpty(s.Group);
        }
        
        internal static bool FactionSelected(SelfUiState s)
        {
            return s.Cell >= 0;
        }
        
        internal static bool ShowFactionGrid(SelfUiState s)
        {
            return PartySelected(s);
        }
        
        internal static bool ShowTierBlocks(SelfUiState s)
        {
            return PartySelected(s) && FactionSelected(s);
        }
        
        internal static bool ShowBigFlag(SelfUiState s)
        {
            return !PartySelected(s);
        }
        

        internal static bool ShowSmallFlag(SelfUiState s)
        {
            bool on = SmallFlagOn;
            return on && PartySelected(s) && !FactionSelected(s);
        }
        





        internal static bool ShowSceneBand(SelfUiState s)
        {
            return PartySelected(s) && !FactionSelected(s);
        }
        









        internal static bool ShowBandFrame(SelfUiState s)
        {
            return PartySelected(s);
        }
        







        internal const bool SmallFlagOn = false;

        






        internal static string TierTargetGroup(SelfUiState s)
        {
            return string.IsNullOrEmpty(s.Group) ? null : s.Group;
        }

        
        internal static float BarFraction(VotePanelPlan.BarModel m)
        {
            if (!m.Known || m.Total <= 0) return 0f;
            float f = m.Filled / (float)m.Total;
            if (f < 0f) f = 0f;
            if (f > 1f) f = 1f;
            return f;
        }

        
        internal static float BarThresholdFraction(VotePanelPlan.BarModel m)
        {
            if (m.Total <= 0 || m.Threshold <= 0) return 0f;
            float f = m.Threshold / (float)m.Total;
            if (f < 0f) f = 0f;
            if (f > 1f) f = 1f;
            return f;
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            if (CanvasW != 1920f || CanvasH != 1080f) errs.Add("画布不是 1920x1080");

            
            
            
            bool anchorPlacement = AnchorPlacement;
            if (!anchorPlacement) errs.Add("摆位不是归一化锚点（元素被钉死在 1920x1080 的绝对像素上 ⇒ 铺不满屏幕）");
            {
                
                float aminx = RootAnchorMinX, aminy = RootAnchorMinY, amaxx = RootAnchorMaxX, amaxy = RootAnchorMaxY;
                float omx = RootOffsetMinX, omy = RootOffsetMinY, oxx = RootOffsetMaxX, oxy = RootOffsetMaxY;
                if (aminx != 0f || aminy != 0f || amaxx != 1f || amaxy != 1f)
                    errs.Add("根 RectTransform 没有撑满 Canvas（anchorMin=" + aminx + "," + aminy
                        + " anchorMax=" + amaxx + "," + amaxy + "）");
                if (omx != 0f || omy != 0f || oxx != 0f || oxy != 0f)
                    errs.Add("根的 offset 不是 0（四边不贴边 ⇒ 面板会小一圈）");
            }
            float matchMode = CanvasMatchWidthOrHeight;
            if (Math.Abs(matchMode - 1f) > 0.001f)
                errs.Add("CanvasScaler.matchWidthOrHeight = " + CanvasMatchWidthOrHeight
                    + "（原版 Canvas 实测 = 1 = 匹配高度；0.5 会让我们的 UI 比原版小 5.4%）");
            
            {
                float nx0 = NormX(0f), nxMax = NormX(CanvasW), ny0 = NormY(0f), nyMax = NormY(CanvasH);
                if (Math.Abs(nx0) > 1e-5f || Math.Abs(nxMax - 1f) > 1e-5f
                    || Math.Abs(ny0 - 1f) > 1e-5f || Math.Abs(nyMax) > 1e-5f)
                    errs.Add("设计坐标 → 归一化锚点的映射不对（nx0=" + nx0 + " nxMax=" + nxMax
                        + " ny0=" + ny0 + " nyMax=" + nyMax + "）");
            }
            
            if (Math.Abs(Frame.X1) > 0.01f || Math.Abs(Frame.X2 - CanvasW) > 0.01f)
                errs.Add("面板外框没有撑满整屏宽（" + Frame.X1 + ".." + Frame.X2 + " vs 画布 0.." + CanvasW + "）");
            {
                Placement fp = Place(Frame);
                if (!fp.Normalized || Math.Abs(fp.AnchorMinX) > 0.001f || Math.Abs(fp.AnchorMaxX - 1f) > 0.001f)
                    errs.Add("面板外框不是按整屏锚定的（anchor x " + fp.AnchorMinX + ".." + fp.AnchorMaxX + "）");
            }

            
            if (LeftX2 >= MidX1) errs.Add("左栏压到中栏");
            if (MidX2 >= RightX1) errs.Add("中栏压到右栏");
            if (!(LeftTopPanel.Y2 <= LeftBottomPanel.Y1)) errs.Add("左栏两块重叠");
            if (!(RightTopPanel.Y2 <= RightBottomPanel.Y1)) errs.Add("右栏两块重叠");

            
            {
                float lgap = LeftX1 - Frame.X1, rgap = Frame.X2 - RightX2;
                if (Math.Abs(lgap - rgap) > 0.02f)
                    errs.Add("三栏没在面板里居中（左余 " + lgap.ToString("0.###")
                        + " vs 右余 " + rgap.ToString("0.###") + "）");
                if (lgap < 4f)
                    errs.Add("左栏又贴到面板左框了（余 " + lgap.ToString("0.###") + "；人类说「粘连」）");
                if (Math.Abs(ColShiftX - 10.5865f) > 0.01f)
                    errs.Add("ColShiftX = " + ColShiftX.ToString("0.####") + "（应 10.5865）");
            }

            
            
            {
                if (Math.Abs(LeftRightPullBack - 8f) > 0.01f)
                    errs.Add("左栏右沿回拉量 = " + LeftRightPullBack + "（应 8）");
                if (LeftX2 > ParliamentBar.X1 - 0.01f)
                    errs.Add("议会条左端撞到左栏（条 " + ParliamentBar.X1 + " vs 左栏右沿 " + LeftX2 + "）");
                if (LeftX2 > CourtBar.X1 - 0.01f)
                    errs.Add("法院条左端撞到左栏（条 " + CourtBar.X1 + " vs 左栏右沿 " + LeftX2 + "）");
                
                if (Math.Abs(LeftSeatsCx - (LeftX1 + LeftX2) * 0.5f) > 0.01f)
                    errs.Add("扇形图没有对左栏居中（" + LeftSeatsCx + " vs "
                        + ((LeftX1 + LeftX2) * 0.5f) + "）");
                if (LeftSeatsImage.X1 < LeftX1 || LeftSeatsImage.X2 > LeftX2)
                    errs.Add("扇形图盒掉出左栏");
                if (LeftSeatsImage.Y1 < LeftHeader.Y2)
                    errs.Add("扇形图压到栏头块（顶 " + LeftSeatsImage.Y1 + " vs 栏头底 " + LeftHeader.Y2 + "）");
                if (!(LeftSeatsImage.Y2 <= LeftTopPanel.Y2))
                    errs.Add("扇形图掉出左栏上侧（图底 " + LeftSeatsImage.Y2 + " vs 框底 "
                        + LeftTopPanel.Y2 + "）");
                
                if (LeftHeaderText.X1 < LeftX1 || LeftHeaderText.X2 > LeftX2)
                    errs.Add("左栏头文字掉出左栏（x " + LeftHeaderText.X1 + ".." + LeftHeaderText.X2 + "）");
                if (RightHeaderText.X1 < RightX1 || RightHeaderText.X2 > RightX2)
                    errs.Add("右栏头文字掉出右栏（x " + RightHeaderText.X1 + ".." + RightHeaderText.X2 + "）");
                
                if (Math.Abs(RightTopPanel.Y2 - LeftTopPanel.Y2) > 0.01f)
                    errs.Add("右栏上侧下缘没和左栏上侧下缘对齐（" + RightTopPanel.Y2 + " vs "
                        + LeftTopPanel.Y2 + "）");
                if (LeftBottomPanel.Y1 - LeftTopPanel.Y2 < 8f)
                    errs.Add("左栏上下两块缝太小（" + (LeftBottomPanel.Y1 - LeftTopPanel.Y2) + "）");
                
                
                if (Math.Abs(LeftBottomPanel.Y1 - 543f) > 0.01f)
                    errs.Add("左栏下侧顶被动了（" + LeftBottomPanel.Y1 + "，应仍为 543 —— 只许动底）");
                if (Math.Abs(LeftBottomPanel.Y2 - (PartyRowsBottom + PartyPanelBottomSlack)) > 0.01f)
                    errs.Add("左栏下侧底不是「最底行底 + " + PartyPanelBottomSlack + "」（实测 底 "
                        + LeftBottomPanel.Y2 + " vs 最底行底 " + PartyRowsBottom + "）");
                if (Math.Abs(PartyPanelBottomY - PartyRow(PartyRowCount - 1).Y2 - PartyPanelBottomSlack) > 0.01f)
                    errs.Add("党派面板底 ≠ 第 " + (PartyRowCount - 1) + " 行底 + " + PartyPanelBottomSlack);
                
                bool capOn = ShowCourtCaption;
                if (capOn) errs.Add("「11 席 · 合宪门槛 6」还没删掉");
                
                if (CourtDot(10).Y2 > RightTopPanel.Y2)
                    errs.Add("法院点阵末排（底 " + CourtDot(10).Y2 + "）掉出右栏上侧（底 "
                        + RightTopPanel.Y2 + "）");
            }

            
            
            {
                float lm = PartyRowX1 - LeftBottomPanel.X1, rm = LeftBottomPanel.X2 - PartyRowX2;
                if (Math.Abs(lm - (VoteVisualPolish.PanelBorderThickness + PartyRowMarginX)) > 0.01f)
                    errs.Add("党团行左间距不是「框线 2 + 6」（实际 " + lm.ToString("0.###") + "）");
                if (Math.Abs(lm - rm) > 0.01f)
                    errs.Add("党团行左右间距不等（左 " + lm.ToString("0.###")
                        + " vs 右 " + rm.ToString("0.###") + "）");
                if (Math.Abs(PartyRow(0).Y1
                    - (LeftBottomPanel.Y1 + VoteVisualPolish.PanelBorderThickness + PartyRowTopGap)) > 0.01f)
                    errs.Add("统一索德兰党行顶到框上沿不是「框线 2 + 8」（实际 "
                        + (PartyRow(0).Y1 - LeftBottomPanel.Y1).ToString("0.###") + "）");
                float gap = PartyRow(1).Y1 - PartyRow(0).Y2;
                if (Math.Abs(gap - PartyRowGap) > 0.01f)
                    errs.Add("党团行之间不是 " + PartyRowGap + "（实际 " + gap.ToString("0.###") + "）");
                
                
                
                if (Math.Abs(PartyRow(0).Y1 - 553f) > 0.01f)
                    errs.Add("统一索德兰党（第 0 行）顶被动了（" + PartyRow(0).Y1 + "，应仍为 553 —— 原位不动）");
                {
                    float g194 = PartyRowGap;         
                    if (!(g194 < 12f)) errs.Add("党团行行距没缩小（" + g194 + "，2.17.68 是 12）");
                    
                    float oldStep = PartyRowH + 12f;
                    float oldTop = 553f;
                    for (int i = 1; i < PartyRowCount; i++)
                    {
                        float oldY = oldTop + i * oldStep;
                        if (!(PartyRow(i).Y1 < oldY - 0.01f))
                            errs.Add("第 " + i + " 个党团行没上移（现 " + PartyRow(i).Y1 + " vs 2.17.68 "
                                + oldY + "）");
                    }
                }
                float ratioW = PartyRow(0).W / PartyRowOldW, ratioH = PartyRow(0).H / 91f;
                if (Math.Abs(ratioW - ratioH) > 0.001f)
                    errs.Add("党团行不是**等比例**放大（宽比 " + ratioW.ToString("0.####")
                        + " vs 高比 " + ratioH.ToString("0.####") + "）");
                for (int i = 0; i < PartyRowCount; i++)
                    if (PartyRow(i).Y2 > LeftBottomPanel.Y2 - VoteVisualPolish.PanelBorderThickness)
                        errs.Add("第 " + i + " 个党团行掉出左栏下侧框（底 " + PartyRow(i).Y2 + "）");
            }

            
            
            
            
            
            if (Math.Abs(EmblemBand.X1 - Frame.X1) > 0.01f || Math.Abs(EmblemBand.X2 - Frame.X2) > 0.01f)
                errs.Add("暗红带不是面板宽（" + EmblemBand.X1 + ".." + EmblemBand.X2
                    + " vs 面板 " + Frame.X1 + ".." + Frame.X2 + "）");
            if (Math.Abs(EmblemBand.H - VanillaBandHeight) > 0.01f)
                errs.Add("暗红带高 " + EmblemBand.H + " ≠ 原版 [Banner] 的 " + VanillaBandHeight);
            if (Math.Abs(EmblemImage.W - VanillaEmblemSide) > 0.01f
                || Math.Abs(EmblemImage.H - VanillaEmblemSide) > 0.01f)
                errs.Add("国徽盒 " + EmblemImage.W + "×" + EmblemImage.H
                    + " ≠ 原版 [Country Icon] 的 " + VanillaEmblemSide + "×" + VanillaEmblemSide);
            
            if (!(EmblemImage.Y1 < EmblemBand.Y1 && EmblemImage.Y2 > EmblemBand.Y2))
                errs.Add("国徽没有跨在暗红带上（国徽 " + EmblemImage.Y1 + ".." + EmblemImage.Y2
                    + " vs 带 " + EmblemBand.Y1 + ".." + EmblemBand.Y2 + "）");
            {
                float bandCy = (EmblemBand.Y1 + EmblemBand.Y2) * 0.5f;
                if (Math.Abs((bandCy - EmblemCenterY) - VanillaEmblemAboveBand) > 0.5f)
                    errs.Add("国徽中心不在带中心上方 " + VanillaEmblemAboveBand + " px（差 "
                        + (bandCy - EmblemCenterY) + "）");
            }
            if (EmblemImage.Y1 < -0.01f)
                errs.Add("国徽顶出画布（顶 " + EmblemImage.Y1 + "）");
            if (Math.Abs((EmblemImage.X1 + EmblemImage.X2) * 0.5f - CanvasW * 0.5f) > 0.5f)
                errs.Add("国徽没有水平居中");
            if (EmblemImage.Y2 > TitleText.Y1 + 0.01f)
                errs.Add("国徽压住标题**文字**（国徽底 " + EmblemImage.Y2 + " vs 标题文字顶 " + TitleText.Y1 + "）");

            
            
            if (!Contains(Frame, EmblemImage))
                errs.Add("面板外框没把国徽囊括进去（外框 " + Frame.Y1 + ".." + Frame.Y2
                    + " vs 国徽 " + EmblemImage.Y1 + ".." + EmblemImage.Y2 + "）");
            if (!Contains(Frame, EmblemBand))
                errs.Add("面板外框没把暗红带囊括进去（外框顶 " + Frame.Y1 + " vs 带顶 " + EmblemBand.Y1 + "）");
            if (!Contains(TitleBar, EmblemImage))
                errs.Add("标题条没把国徽囊括进去（标题条顶 " + TitleBar.Y1 + " vs 国徽顶 " + EmblemImage.Y1 + "）");
            if (!Contains(TitleBar, EmblemBand))
                errs.Add("标题条没把暗红带囊括进去（标题条顶 " + TitleBar.Y1 + " vs 带顶 " + EmblemBand.Y1 + "）");
            if (Frame.Y1 > 0.01f)
                errs.Add("面板外框顶 " + Frame.Y1 + "（应贴画布顶 0 —— 国徽的顶就在 0）");

            
            
            
            
            {
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = TierBlock(i);
                    VotePanelV2Plan.Box cb = TierChooseButton(i);
                    float wantW = TierBlockW - 2f * TierCardPadX;
                    if (Math.Abs(cb.W - wantW) > 0.01f || Math.Abs(cb.H - TierChooseH) > 0.01f)
                        errs.Add("第 " + i + " 个「选择」不是贴底横矩形 " + wantW + "×" + TierChooseH
                            + "（是 " + cb.W + "×" + cb.H + "）");
                    if (Math.Abs(cb.Y2 - (b.Y2 - TierChooseBottomInset)) > 0.01f)
                        errs.Add("第 " + i + " 个「选择」没贴底（底 " + cb.Y2 + " vs 卡底−"
                            + TierChooseBottomInset + " = " + (b.Y2 - TierChooseBottomInset) + "）");
                    if (Math.Abs((cb.X1 + cb.X2) * 0.5f - (b.X1 + b.X2) * 0.5f) > 0.01f)
                        errs.Add("第 " + i + " 个「选择」没在卡内水平居中");
                    if (cb.X1 < b.X1 || cb.X2 > b.X2 || cb.Y1 < b.Y1 || cb.Y2 > b.Y2)
                        errs.Add("第 " + i + " 个「选择」掉出它自己的三档块");
                    
                    VotePanelV2Plan.Box fr = TierCardFrameBox(i);
                    if (cb.Y2 > fr.Y2 + 0.01f)
                        errs.Add("第 " + i + " 个「选择」压到细金内框的下沿（键底 " + cb.Y2
                            + " > 框底 " + fr.Y2 + "）");
                }
                
                
                if (Math.Abs(FinishButton.W - VanillaBtnWideW) > 0.01f
                    || Math.Abs(FinishButton.H - (VanillaBtnWideH + FinishHeightGrow)) > 0.01f)
                    errs.Add("Finish " + FinishButton.W + "×" + FinishButton.H
                        + " ≠ 150×" + (VanillaBtnWideH + FinishHeightGrow)
                        + "（原版高 66.88 + 人类要求 +20）");
                for (int i = 0; i < PartyRowCount; i++)
                {
                    VotePanelV2Plan.Box g = PartyGoButton(i);
                    
                    if (Math.Abs(g.W - g.H) > 0.01f)
                        errs.Add("第 " + i + " 个「→」不是正方形（" + g.W + "×" + g.H + "）⇒ 方形 sprite 会被拉扁");
                    if (g.X1 < PartyRow(i).X1 || g.X2 > PartyRow(i).X2
                        || g.Y1 < PartyRow(i).Y1 || g.Y2 > PartyRow(i).Y2)
                        errs.Add("第 " + i + " 个「→」掉出它的党团行");
                }
            }

            
            for (int i = 1; i < PartyRowCount; i++)
                if (PartyRow(i - 1).Y2 > PartyRow(i).Y1) errs.Add("党团行 " + (i - 1) + " 与 " + i + " 重叠");
            
            
            for (int i = 0; i < AttitudeRowMax; i++)
            {
                for (int j = i + 1; j < AttitudeRowMax; j++)
                {
                    VotePanelV2Plan.Box a = AttitudeRow(i), b = AttitudeRow(j);
                    bool ox = a.X1 < b.X2 && a.X2 > b.X1;
                    bool oy = a.Y1 < b.Y2 && a.Y2 > b.Y1;
                    if (ox && oy) errs.Add("态度格 " + i + " 与 " + j + " 重叠");
                }
            }
            
            {
                VotePanelV2Plan.Box g0 = AttitudeRow(0), g1 = AttitudeRow(1);
                VotePanelV2Plan.Box g2 = AttitudeRow(2), g3 = AttitudeRow(3);
                int cols = AttitudeCols;      
                if (cols != 2) errs.Add("态度格列数 = " + cols + "（人类要 2×2 ⇒ 列数应 2）");
                if (Math.Abs(g0.W - g1.W) > 0.01f || Math.Abs(g0.W - g2.W) > 0.01f
                    || Math.Abs(g0.H - g1.H) > 0.01f || Math.Abs(g0.H - g2.H) > 0.01f)
                    errs.Add("态度格不等大（" + g0.W + "×" + g0.H + " / " + g1.W + "×" + g1.H
                        + " / " + g2.W + "×" + g2.H + "）");
                if (!(g0.Y1 == g1.Y1 && g2.Y1 == g3.Y1 && g2.Y1 > g0.Y2))
                    errs.Add("态度格不是「两行 × 每行两格」的形状（" + g0.Y1 + "/" + g1.Y1 + "/" + g2.Y1 + "）");
                if (!(g1.X1 >= g0.X2 && g3.X1 >= g2.X2))
                    errs.Add("态度格左右两列没有并排（" + g0.X2 + " → " + g1.X1 + "）");
                if (g0.X1 < AttitudeRowX1 - 0.01f || g1.X2 > AttitudeRowX2 + 0.01f)
                    errs.Add("态度格越出中栏（" + g0.X1.ToString("0.##") + ".." + g1.X2.ToString("0.##") + "）");
            }
            
            
            
            
            
            
            
            {
                
                int gcols = CourtGridCols;    
                if (gcols != 2) errs.Add("法院 2×2 网格列数 = " + gcols + "（应 2）");
                VotePanelV2Plan.Box c0 = CourtCell(0), c1 = CourtCell(1);
                VotePanelV2Plan.Box c2 = CourtCell(2), c3 = CourtCell(3);
                if (Math.Abs(c0.W - CourtCellW) > 0.01f || Math.Abs(c0.H - CourtCellH) > 0.01f)
                    errs.Add("第 0 格的盒不是 " + CourtCellW.ToString("0.##") + "×"
                        + CourtCellH.ToString("0.##") + "（实测 " + c0.W.ToString("0.##") + "×"
                        + c0.H.ToString("0.##") + "）");
                for (int i = 1; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box ci = CourtCell(i);
                    if (Math.Abs(ci.W - c0.W) > 0.01f || Math.Abs(ci.H - c0.H) > 0.01f)
                        errs.Add("第 " + i + " 格与第 0 格不等大（" + ci.W.ToString("0.##") + "×"
                            + ci.H.ToString("0.##") + "）");
                }
                if (!(c0.Y1 == c1.Y1 && c2.Y1 == c3.Y1 && c2.Y1 > c0.Y2))
                    errs.Add("法院格不是「两行 × 每行两格」的形状（" + c0.Y1 + "/" + c1.Y1 + "/" + c2.Y1 + "）");
                if (!(c1.X1 >= c0.X2 && c3.X1 >= c2.X2))
                    errs.Add("法院格左右两列没有并排（" + c0.X2 + " → " + c1.X1 + "）");
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                    for (int j = i + 1; j < VoteModelPlan.CourtBloc4Count; j++)
                        if (VotePanelV2Plan.Overlaps(CourtCell(i), CourtCell(j)))
                            errs.Add("法院格 " + i + " 与 " + j + " 重叠");
                if (Math.Abs((c1.X1 - c0.X2) - CourtGridGapX) > 0.01f
                    || Math.Abs((c2.Y1 - c0.Y2) - CourtGridGapY) > 0.01f)
                    errs.Add("法院格的格间缝不是 横 " + CourtGridGapX + " / 纵 " + CourtGridGapY
                        + "（实测 横 " + (c1.X1 - c0.X2).ToString("0.##") + " / 纵 "
                        + (c2.Y1 - c0.Y2).ToString("0.##") + "）");

                
                
                VotePanelV2Plan.Box grid = CourtGridFrame();
                if (Math.Abs(grid.Y2 - ColumnBottomLineY) > 0.01f)
                    errs.Add("法院 2×2 外框底 ≠ 三栏底线（" + grid.Y2 + " vs " + ColumnBottomLineY + "）");
                if (Math.Abs(grid.Y2 - FinishButton.Y2) > 0.01f)
                    errs.Add("法院 2×2 外框底没和「完成」钮底对齐（" + grid.Y2 + " vs " + FinishButton.Y2 + "）");
                if (Math.Abs(grid.Y1 - CourtGridTop) > 0.01f)
                    errs.Add("法院 2×2 外框顶不是 " + CourtGridTop + "（实测 " + grid.Y1 + "）");
                if (grid.X1 < RightBottomPanel.X1 - 0.01f || grid.X2 > RightBottomPanel.X2 + 0.01f
                    || grid.Y1 < RightBottomPanel.Y1 - 0.01f || grid.Y2 > RightBottomPanel.Y2 + 0.01f)
                    errs.Add("法院 2×2 外框掉出右栏下块（网格 " + grid.X1 + ".." + grid.X2 + " y "
                        + grid.Y1 + ".." + grid.Y2 + " vs 块 " + RightBottomPanel.X1 + ".."
                        + RightBottomPanel.X2 + " y " + RightBottomPanel.Y1 + ".." + RightBottomPanel.Y2 + "）");
                
                if (VotePanelV2Plan.Overlaps(grid, FinishButton))
                    errs.Add("法院 2×2 外框压到「完成」按钮区域");
                
                if (Math.Abs(c3.Y2 - grid.Y2) > 0.01f || Math.Abs(c2.Y2 - grid.Y2) > 0.01f)
                    errs.Add("最底那两格的底 ≠ 网格外框底（" + c3.Y2 + " / " + c2.Y2 + " vs " + grid.Y2 + "）");

                
                
                
                {
                    float gr = CourtPanelFrame.R * 255f, gg = CourtPanelFrame.G * 255f, gb = CourtPanelFrame.B * 255f;
                    if (Math.Abs(gr - 246f) > 0.01f || Math.Abs(gg - 224f) > 0.01f || Math.Abs(gb - 156f) > 0.01f)
                        errs.Add("2×2 外框不是金 #F6E09C（实测 " + gr.ToString("0.#") + ","
                            + gg.ToString("0.#") + "," + gb.ToString("0.#") + "）");
                    if (Math.Abs(CourtPanelFrameW - 1f) > 0.001f)
                        errs.Add("2×2 外框不是 **1 px**（实测 " + CourtPanelFrameW.ToString("0.##") + "）");
                    
                    float ao = CourtPanelFrameAlphaOuter, ai2 = CourtPanelFrameAlphaInner;
                    if (!(ao > 0.9f && ai2 > 0.2f && ai2 < ao))
                        errs.Add("2×2 外框 alpha 不是「外亮内暗」（外 " + ao + " · 内 " + ai2 + "）");
                    
                    if (!PanelFrameGold("OI VP Right Bottom"))
                        errs.Add("2×2 那只面板没判成「换金」");
                    if (PanelFrameGold("OI VP Left Top") || PanelFrameGold("OI VP Left Bottom")
                        || PanelFrameGold("OI VP Right Top"))
                        errs.Add("另 3 栏被误判成「换金」（它们的外框是**原版青** · 人类：不动）");
                    
                    if (!(gg > gb + 1f))
                        errs.Add("2×2 外框色不像金（G " + gg.ToString("0.#") + " ≤ B " + gb.ToString("0.#") + "）");
                }

                
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box c = CourtCell(i);
                    VotePanelV2Plan.Box por = CourtCellPortrait(i), fr = CourtCellFrame(i);
                    VotePanelV2Plan.Box cr = CourtCellCrest(i);
                    if (por.W < 60f || por.H < 60f)
                        errs.Add("第 " + i + " 格的肖像层太小（" + por.W.ToString("0.##") + "×"
                            + por.H.ToString("0.##") + "）");
                    if (Math.Abs(fr.X1 - por.X1) > 0.01f || Math.Abs(fr.X2 - por.X2) > 0.01f
                        || Math.Abs(fr.Y1 - por.Y1) > 0.01f || Math.Abs(fr.Y2 - por.Y2) > 0.01f)
                        errs.Add("第 " + i + " 格的细金边框不是套在肖像层上");
                    if (por.X1 < c.X1 - 0.01f || por.X2 > c.X2 + 0.01f
                        || por.Y1 < c.Y1 - 0.01f || por.Y2 > c.Y2 + 0.01f)
                        errs.Add("第 " + i + " 格的肖像层掉出格");
                    
                    if (Math.Abs(por.W / por.H - CourtPortraitAspect) > 0.01f)
                        errs.Add("第 " + i + " 格肖像层宽高比 " + (por.W / por.H).ToString("0.###")
                            + " ≠ 原版立绘 " + CourtPortraitAspect.ToString("0.###"));
                    
                    
                    
                    
                    
                    float top = por.Y1 - (c.Y1 + CourtCellPadTop);
                    float bot = (c.Y2 - CourtCellPadBottom) - por.Y2;
                    VotePanelV2Plan.Box deal = CourtDealBox(i);
                    if (Math.Abs(top) > 0.01f)
                        errs.Add("第 " + i + " 格肖像层没贴内容带顶（上余 " + top.ToString("0.##") + "）");
                    if (Math.Abs(bot - (CourtButtonGap + CourtButtonH)) > 0.01f)
                        errs.Add("第 " + i + " 格肖像层之下剩下的不是「缝 " + CourtButtonGap + " + 按钮 "
                            + CourtButtonH + "」（实测 " + bot.ToString("0.##") + "）");
                    if (Math.Abs(deal.Y1 - (por.Y2 + CourtButtonGap)) > 0.01f)
                        errs.Add("第 " + i + " 格「" + CourtDealText + "」按钮没紧跟肖像（缝 "
                            + CourtButtonGap + "）· 按钮顶 " + deal.Y1.ToString("0.##")
                            + " vs 肖像底 " + por.Y2.ToString("0.##"));
                    if (Math.Abs(deal.H - CourtButtonH) > 0.01f)
                        errs.Add("第 " + i + " 格「" + CourtDealText + "」按钮不是等高 " + CourtButtonH
                            + "（实测 " + deal.H.ToString("0.##") + "）");
                    if (deal.X1 < c.X1 - 0.01f || deal.X2 > c.X2 + 0.01f
                        || deal.Y1 < c.Y1 - 0.01f || deal.Y2 > c.Y2 + 0.01f)
                        errs.Add("第 " + i + " 格「" + CourtDealText + "」按钮掉出格");
                    if (VotePanelV2Plan.Overlaps(deal, por))
                        errs.Add("第 " + i + " 格「" + CourtDealText + "」按钮压到肖像层");
                    if (VotePanelV2Plan.Overlaps(deal, cr))
                        errs.Add("第 " + i + " 格「" + CourtDealText + "」按钮压到左上角徽记");
                    
                    if (Math.Abs(cr.X1 - (por.X1 + CourtCrestInset)) > 0.01f
                        || Math.Abs(cr.Y1 - (por.Y1 + CourtCrestInset)) > 0.01f)
                        errs.Add("第 " + i + " 格的徽记没贴在肖像层左上角内缩 " + CourtCrestInset
                            + "（徽记 " + cr.X1 + "," + cr.Y1 + " vs 肖像 " + por.X1 + "," + por.Y1 + "）");
                    if (Math.Abs(cr.W - CourtCrestSide) > 0.01f || Math.Abs(cr.H - CourtCrestSide) > 0.01f)
                        errs.Add("第 " + i + " 格徽记不是正方形 " + CourtCrestSide + "（实测 "
                            + cr.W.ToString("0.##") + "×" + cr.H.ToString("0.##") + "）");
                    float crestSide = CourtCrestSide;   
                    if (crestSide < 20f || crestSide > 26f)
                        errs.Add("徽记边长 " + crestSide + " 不在人类给的 20–26 区间");
                    if (cr.X1 < por.X1 - 0.01f || cr.X2 > por.X2 + 0.01f
                        || cr.Y1 < por.Y1 - 0.01f || cr.Y2 > por.Y2 + 0.01f)
                        errs.Add("第 " + i + " 格徽记掉出肖像层");
                    if (cr.W * cr.H >= por.W * por.H)
                        errs.Add("第 " + i + " 格徽记比肖像层还大");
                    
                    if (i > 0)
                    {
                        VotePanelV2Plan.Box cz = CourtCell(0);
                        float pdx = (por.X1 - c.X1) - (CourtCellPortrait(0).X1 - cz.X1);
                        float pdy = (por.Y1 - c.Y1) - (CourtCellPortrait(0).Y1 - cz.Y1);
                        float cdx = (cr.X1 - c.X1) - (CourtCellCrest(0).X1 - cz.X1);
                        float cdy = (cr.Y1 - c.Y1) - (CourtCellCrest(0).Y1 - cz.Y1);
                        if (Math.Abs(pdx) > 0.01f || Math.Abs(pdy) > 0.01f
                            || Math.Abs(cdx) > 0.01f || Math.Abs(cdy) > 0.01f)
                            errs.Add("法院格 " + i + " 的内部相对位置与第 0 格不一致（格子不统一）");
                    }
                }

                
                
                
                
                
                
                
                
                
                
                
                
                
                {
                    float wantCellH = CourtPortraitH + CourtCellPadTop + CourtButtonGap
                        + CourtButtonH + CourtCellPadBottom;
                    if (Math.Abs(CourtCellH - wantCellH) > 0.01f)
                        errs.Add("法院格高常量 " + CourtCellH.ToString("0.##") + " 与「肖像 + 3 条缝 + 按钮」对不上（应 "
                            + wantCellH.ToString("0.##") + "）");
                    if (Math.Abs(c0.H - CourtCellH) > 0.01f)
                        errs.Add("法院格高 " + c0.H.ToString("0.##") + " ≠ 肖像 "
                            + CourtPortraitH.ToString("0.##") + " + 上 " + CourtCellPadTop + " + 缝 "
                            + CourtButtonGap + " + 按钮 " + CourtButtonH + " + 下 " + CourtCellPadBottom
                            + "（应 " + wantCellH.ToString("0.##") + "）");
                }
                VotePanelV2Plan.Box por0 = CourtCellPortrait(0);
                float bandH = c0.H - CourtCellPadTop - CourtCellPadBottom;
                
                if (Math.Abs(bandH - (por0.H + CourtButtonGap + CourtButtonH)) > 0.01f)
                    errs.Add("法院格内**死空白** " + (bandH - por0.H - CourtButtonGap - CourtButtonH)
                        .ToString("0.##") + " px（内容带高 " + bandH.ToString("0.##")
                        + " vs 肖像 " + por0.H.ToString("0.##") + " + 缝 " + CourtButtonGap
                        + " + 按钮 " + CourtButtonH + "）—— 都要求 ≈ 0");
                
                {
                    string dt = CourtDealText;      
                    if (dt != L10n.T("交涉", "Deal")) errs.Add("法院「交涉」按钮文案不是「交涉」（实测 " + dt + "）");
                    if (CourtDealStateFor(true, false) != CourtDealState.Normal)
                        errs.Add("「交涉」按钮常态不是 Normal");
                    if (CourtDealStateFor(true, true) != CourtDealState.Hover)
                        errs.Add("「交涉」按钮悬停态不是 Hover");
                    if (CourtDealStateFor(false, false) != CourtDealState.Disabled
                        || CourtDealStateFor(false, true) != CourtDealState.Disabled)
                        errs.Add("「交涉」按钮禁用态不对（禁用时不随悬停变）");
                    if (CourtDealDefaultState != CourtDealState.Normal)
                        errs.Add("「交涉」按钮默认外观不是 Normal");
                    
                    float fr2 = CourtDealFill(CourtDealState.Normal).R * 255f,
                        fg2 = CourtDealFill(CourtDealState.Normal).G * 255f,
                        fb2 = CourtDealFill(CourtDealState.Normal).B * 255f;
                    if (Math.Abs(fr2 - 11f) > 0.01f || Math.Abs(fg2 - 13f) > 0.01f
                        || Math.Abs(fb2 - 14f) > 0.01f)
                        errs.Add("「交涉」按钮常态底不是 #0B0D0E（实测 " + fr2.ToString("0.#") + ","
                            + fg2.ToString("0.#") + "," + fb2.ToString("0.#") + "）");
                    var hn = CourtDealFill(CourtDealState.Hover);
                    var nm = CourtDealFill(CourtDealState.Normal);
                    if (!((hn.R + hn.G + hn.B) > (nm.R + nm.G + nm.B) + 0.01f))
                        errs.Add("「交涉」按钮悬停底没比常态更亮");
                    if (Math.Abs(CourtDealBorder.R * 255f - 246f) > 0.01f
                        || Math.Abs(CourtDealBorder.G * 255f - 224f) > 0.01f
                        || Math.Abs(CourtDealBorder.B * 255f - 156f) > 0.01f)
                        errs.Add("「交涉」按钮边不是 #F6E09C");
                    if (Math.Abs(CourtDealBorderW - 1f) > 0.001f)
                        errs.Add("「交涉」按钮边不是 1 px（实测 " + CourtDealBorderW + "）");
                    if (Math.Abs(CourtDealBorderAlpha(CourtDealState.Normal) - 0.45f) > 0.001f
                        || Math.Abs(CourtDealBorderAlpha(CourtDealState.Hover) - 1f) > 0.001f)
                        errs.Add("「交涉」按钮边 alpha 不是 0.45 → 悬停 1.0");
                    float da2 = CourtDealAlpha(CourtDealState.Disabled);
                    if (da2 < 0.40f || da2 > 0.50f)
                        errs.Add("「交涉」按钮禁用整体 alpha " + da2 + " 不在 40–50%");
                }
                
                {
                    
                    float iconSide = CourtDealIconSide, iconGap = CourtDealIconGap;
                    
                    if (!(iconSide >= 10f && iconSide <= CourtButtonH - 2f))
                        errs.Add("「交涉」按钮图标边长 " + iconSide + " 不在 10..(按钮高 "
                            + CourtButtonH + " − 2)");
                    if (!(iconGap >= 4f && iconGap <= 10f))
                        errs.Add("「交涉」按钮图标与文字的净距 " + iconGap + " 不在 4..10");
                    for (int cb = 0; cb < VoteModelPlan.CourtBloc4Count; cb++)
                    {
                        VotePanelV2Plan.Box db2 = CourtDealBox(cb);
                        VotePanelV2Plan.Box ib = CourtDealIconBox(cb);
                        VotePanelV2Plan.Box tb2 = CourtDealTextBox(cb);
                        
                        if (ib.X1 < db2.X1 - 0.01f || ib.X2 > db2.X2 + 0.01f
                            || ib.Y1 < db2.Y1 - 0.01f || ib.Y2 > db2.Y2 + 0.01f)
                            errs.Add("第 " + cb + " 格「交涉」按钮的图标掉出按钮（图标 " + ib.X1.ToString("0.##")
                                + ".." + ib.X2.ToString("0.##") + " y " + ib.Y1.ToString("0.##") + ".."
                                + ib.Y2.ToString("0.##") + " vs 按钮 " + db2.X1.ToString("0.##") + ".."
                                + db2.X2.ToString("0.##") + " y " + db2.Y1.ToString("0.##") + ".."
                                + db2.Y2.ToString("0.##") + "）");
                        
                        float icy = (ib.Y1 + ib.Y2) * 0.5f, dcy = (db2.Y1 + db2.Y2) * 0.5f;
                        if (Math.Abs(icy - dcy) > 0.01f)
                            errs.Add("第 " + cb + " 格「交涉」图标不竖直居中（" + icy.ToString("0.##")
                                + " vs " + dcy.ToString("0.##") + "）");
                        
                        float dcx = (db2.X1 + db2.X2) * 0.5f;
                        float tcx = (tb2.X1 + tb2.X2) * 0.5f;            
                        float textLeft = tcx - CourtDealTextHalfWNow;    
                        if (ib.X2 > textLeft - (CourtDealIconGap - 0.01f))
                            errs.Add("第 " + cb + " 格「交涉」图标压到文字（图标右沿 " + ib.X2.ToString("0.##")
                                + " > 字左沿 " + textLeft.ToString("0.##") + " − 缝 " + CourtDealIconGap + "）");
                        
                        float grpL = ib.X1, grpR = tcx + CourtDealTextHalfWNow;
                        if (Math.Abs((grpL - db2.X1) - (db2.X2 - grpR)) > 0.5f)
                            errs.Add("第 " + cb + " 格「交涉」图标+文字整组不居中（左余 "
                                + (grpL - db2.X1).ToString("0.##") + " vs 右余 "
                                + (db2.X2 - grpR).ToString("0.##") + "）");
                        
                        if (tb2.X1 < db2.X1 - 0.01f || tb2.X2 > db2.X2 + 0.01f
                            || tb2.Y1 < db2.Y1 - 0.01f || tb2.Y2 > db2.Y2 + 0.01f)
                            errs.Add("第 " + cb + " 格「交涉」文字盒掉出按钮");
                        if (Math.Abs(tcx - (dcx + CourtDealTextShift)) > 0.01f)
                            errs.Add("第 " + cb + " 格「交涉」文字没右移 (图标+缝)/2 = "
                                + CourtDealTextShift.ToString("0.##") + "（实测 " + (tcx - dcx).ToString("0.##") + "）");
                        if (tb2.W < 2f * CourtDealTextHalfWNow - 0.01f)
                            errs.Add("第 " + cb + " 格「交涉」文字盒太窄（" + tb2.W.ToString("0.##")
                                + " < 计划字宽 " + (2f * CourtDealTextHalfWNow).ToString("0.##") + "）⇒ 会挤");
                    }
                }
                if (Math.Abs(CourtGridH - (CourtGridCols * CourtCellH + (CourtGridCols - 1) * CourtGridGapY)) > 0.01f)
                    errs.Add("法院 2×2 网格整高 " + CourtGridH.ToString("0.##") + " 与 2×格高+纵缝 对不上");
                if (Math.Abs(CourtGridFrame().Y2 - ColumnBottomLineY) > 0.01f)
                    errs.Add("法院 2×2 网格底 ≠ 三栏底线（2.17.71 保 1022.88 那条）");
                
                if (Math.Abs(CourtGridFrame().Y1 - CourtGridTopY) > 0.01f)
                    errs.Add("法院 2×2 网格顶不是钉死的 " + CourtGridTopY.ToString("0.##") + "（实测 "
                        + CourtGridFrame().Y1.ToString("0.##") + "）");
                
                if (Math.Abs(CourtGridFrame().Y2 - ColumnBottomLineY) > 0.01f)
                    errs.Add("法院 2×2 网格底 ≠ 新三栏底线 " + ColumnBottomLineY.ToString("0.##")
                        + "（实测 " + CourtGridFrame().Y2.ToString("0.##") + "）");
                
                
                {
                    float bh = CourtButtonH, gap2 = CourtButtonGap, fs = CourtDealFontSize;
                    if (Math.Abs(bh - 28f) > 0.01f)
                        errs.Add("「交涉」按钮高 " + bh + "（应 **28** · 人类逐字「交涉按钮太细了…拉长」）");
                    if (!(gap2 >= 4f && gap2 <= 8f))
                        errs.Add("肖像底 → 「交涉」按钮顶 的缝 " + gap2.ToString("0.##")
                            + " 不在 4..8（人类：「和法官立绘间很明显有很大一块地方」⇒ 要收成小缝）");
                    if (!(fs <= bh - 2f))
                        errs.Add("「交涉」字号 " + fs + " 放不进 " + bh + " 高的按钮（应 ≤ " + (bh - 2f) + "）");
                    if (!(CourtDealIconSide <= bh - 2f))
                        errs.Add("「交涉」图标 " + CourtDealIconSide + " 放不进 " + bh
                            + " 高的按钮（应 ≤ " + (bh - 2f) + "）");
                    if (!(CourtPortraitH >= 200f))
                        errs.Add("立绘没放大（" + CourtPortraitW.ToString("0.##") + "×"
                            + CourtPortraitH.ToString("0.##") + " · 应仍是 175.694×203.806）");
                    
                    
                    {
                        float fsd = CourtDealFontSize, icd = CourtDealIconSide, lsd = CourtDealLetterSpacing;
                        
                        if (Math.Abs(icd - AmendIconSide) > 0.001f)
                            errs.Add("「交涉」图标边长 " + icd + " ≠ 修正案 AmendIconSide " + AmendIconSide
                                + "（2.17.78 人类：统一一套）");
                        if (Math.Abs(fsd - VoteVisualPolish.AmendFontSize) > 0.001f)
                            errs.Add("「交涉」字号 " + fsd + " ≠ 修正案 AmendFontSize "
                                + VoteVisualPolish.AmendFontSize + "（2.17.78 人类：统一一套）");
                        if (Math.Abs(lsd - AmendLetterSpacing) > 0.001f)
                            errs.Add("「交涉」字距 " + lsd + " ≠ 修正案 AmendLetterSpacing " + AmendLetterSpacing
                                + "（2.17.78 人类：统一一套）");
                        
                        
                        
                        float planTw = CourtDealPlanTextWidth(CourtDealText);
                        if (Math.Abs(planTw - 2f * CourtDealTextHalfWNow) > 0.01f)
                            errs.Add("「交涉」计划字宽 " + planTw.ToString("0.##") + " ≠ 2 × 半宽 "
                                + (2f * CourtDealTextHalfWNow).ToString("0.##") + "（字数×字号 + (字数−1)×字距 口径）");
                        float grpW = icd + CourtDealIconGap + planTw;
                        for (int cb2 = 0; cb2 < VoteModelPlan.CourtBloc4Count; cb2++)
                        {
                            VotePanelV2Plan.Box db3 = CourtDealBox(cb2);
                            float side = (db3.W - grpW) * 0.5f;
                            if (side < 8f)
                                errs.Add("第 " + cb2 + " 格「交涉」整组 " + grpW.ToString("0.##")
                                    + " 装不进按钮宽 " + db3.W.ToString("0.##")
                                    + "（每侧只余 " + side.ToString("0.##") + " · 应 ≥ 8）");
                        }
                        
                        if (!(fsd <= CourtButtonH - 2f))
                            errs.Add("「交涉」字号 " + fsd + " 放不进 " + CourtButtonH + " 高的按钮");
                        if (!(icd <= CourtButtonH - 2f))
                            errs.Add("「交涉」图标 " + icd + " 放不进 " + CourtButtonH + " 高的按钮");
                    }
                    
                    float sum = CourtCellPadTop + CourtPortraitH + gap2 + bh + CourtCellPadBottom;
                    if (Math.Abs(sum - CourtCellH) > 0.01f)
                        errs.Add("法院格高账对不上：上 " + CourtCellPadTop + " + 肖像 " + CourtPortraitH.ToString("0.##")
                            + " + 缝 " + gap2.ToString("0.##") + " + 按钮 " + bh + " + 下 " + CourtCellPadBottom
                            + " = " + sum.ToString("0.##") + " ≠ 格高 " + CourtCellH.ToString("0.##"));
                }
                
                {
                    for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                        if (!CourtHoverRingHugsPortrait(i))
                            errs.Add("第 " + i + " 格悬停描边圈不是只围肖像层（整格 "
                                + CourtCell(i).W.ToString("0.##") + "×" + CourtCell(i).H.ToString("0.##")
                                + " vs 圈 " + CourtHoverRingBox(i).W.ToString("0.##") + "×"
                                + CourtHoverRingBox(i).H.ToString("0.##") + "）");
                    if (CourtHoverRingLitCount(-1) != 0)
                        errs.Add("没悬停时描边圈亮了 " + CourtHoverRingLitCount(-1) + " 格（应 0）");
                    for (int hb = 0; hb < VoteModelPlan.CourtBloc4Count; hb++)
                    {
                        if (CourtHoverRingLitCount(hb) != 1)
                            errs.Add("悬停第 " + hb + " 格时描边圈亮了 " + CourtHoverRingLitCount(hb) + " 格（应恰好 1）");
                        for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                            if (CourtHoverRingLit(i, hb) != (i == hb))
                                errs.Add("悬停第 " + hb + " 格时第 " + i + " 格的圈亮灭不对（应只有自己亮）");
                    }

                    
                    
                    for (int b2 = 0; b2 < VoteModelPlan.CourtBloc4Count; b2++)
                    {
                        CourtHoverPair s2 = CourtDealEnter(CourtHoverIdle, b2);
                        if (s2.CellHoverBloc != -1)
                            errs.Add("进第 " + b2 + " 格「交涉」按钮后整格悬停还活着（" + s2.CellHoverBloc + "）");
                        if (s2.DealHoverBloc != b2)
                            errs.Add("进第 " + b2 + " 格「交涉」按钮后按钮悬停没亮（" + s2.DealHoverBloc + "）");
                        if (CourtHoverLitCount(s2, 0) != 0)
                            errs.Add("按钮悬停时描边圈亮着 " + CourtHoverLitCount(s2, 0) + " 格（应 0）");
                        if (CourtHoverLitCount(s2, 1) != 0)
                            errs.Add("按钮悬停时肖像细金框提亮着 " + CourtHoverLitCount(s2, 1) + " 格（应 0）");
                        if (CourtHoverLitCount(s2, 2) != 1)
                            errs.Add("按钮悬停时「交涉」按钮 Hover 亮着 " + CourtHoverLitCount(s2, 2)
                                + " 格（应恰好 1）");
                        for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                            if ((CourtDealStateOn(s2, i, true) == CourtDealState.Hover) != (i == b2))
                                errs.Add("按钮悬停第 " + b2 + " 格时第 " + i + " 格按钮态不对");
                        
                        CourtHoverPair s3 = CourtDealEnter(CourtCellEnter(CourtHoverIdle, b2), b2);
                        if (s3.CellHoverBloc != -1 || s3.DealHoverBloc != b2)
                            errs.Add("序列「进整格→进按钮」后状态不对（cell=" + s3.CellHoverBloc
                                + " deal=" + s3.DealHoverBloc + "）");
                        
                        CourtHoverPair s4 = CourtCellEnter(CourtDealEnter(CourtHoverIdle, b2), b2);
                        if (s4.CellHoverBloc != b2 || s4.DealHoverBloc != -1)
                            errs.Add("序列「进按钮→回整格」后状态不对（cell=" + s4.CellHoverBloc
                                + " deal=" + s4.DealHoverBloc + "）");
                        
                        CourtHoverPair s5 = CourtCellEnter(CourtHoverIdle, b2);
                        if (CourtHoverLitCount(s5, 2) != 0)
                            errs.Add("悬停整格时「交涉」按钮 Hover 亮着 " + CourtHoverLitCount(s5, 2) + " 格（应 0）");
                        if (CourtHoverLitCount(s5, 0) != 1)
                            errs.Add("悬停整格时描边圈亮着 " + CourtHoverLitCount(s5, 0) + " 格（应恰好 1）");
                    }
                }
            }

            
            
            
            
            
            {
                VotePanelV2Plan.Box s = AmendSlot;
                float w = AmendSlotFill.R * 255f, g = AmendSlotFill.G * 255f, b = AmendSlotFill.B * 255f;
                if (Math.Abs(w - 11f) > 0.01f || Math.Abs(g - 13f) > 0.01f || Math.Abs(b - 14f) > 0.01f)
                    errs.Add("修正案槽底色不是 #0B0D0E（实测 " + w.ToString("0.#") + ","
                        + g.ToString("0.#") + "," + b.ToString("0.#") + "）");
                float bw = AmendSlotBorder.R * 255f, bg2 = AmendSlotBorder.G * 255f, bb = AmendSlotBorder.B * 255f;
                if (Math.Abs(bw - 246f) > 0.01f || Math.Abs(bg2 - 224f) > 0.01f || Math.Abs(bb - 156f) > 0.01f)
                    errs.Add("修正案槽金边不是 #F6E09C（实测 " + bw.ToString("0.#") + ","
                        + bg2.ToString("0.#") + "," + bb.ToString("0.#") + "）");
                if (s.W < 120f || s.H < 36f)
                    errs.Add("修正案槽太小（" + s.W.ToString("0.##") + "×" + s.H.ToString("0.##") + "）");
                if (s.X1 < LeftX1 - 0.01f || s.X2 > LeftX2 + 0.01f)
                    errs.Add("修正案槽掉出左栏（" + s.X1 + ".." + s.X2 + " vs " + LeftX1 + ".." + LeftX2 + "）");
                
                if (!(s.Y1 >= LeftBottomPanel.Y2 + 4f))
                    errs.Add("修正案槽压在党派面板上/离得太近（槽顶 " + s.Y1 + " vs 面板底 "
                        + LeftBottomPanel.Y2 + "，要 ≥ +4）");
                
                
                
                
                
                
                if (AmendSlotTopGapActual < 12f)
                    errs.Add("修正案槽离党派面板底只有 " + AmendSlotTopGapActual.ToString("0.###")
                        + "（要 ≥ 12）");
                if (s.Y2 > ColumnBottomLineY - 8f)
                    errs.Add("修正案槽**没**离开三栏底线（槽底 " + s.Y2 + " vs 底线 "
                        + ColumnBottomLineY + "，要 ≥ −8）");
                if (AmendSlotBottomGap < 8f)
                    errs.Add("修正案槽底离三栏底线的净空 " + AmendSlotBottomGap.ToString("0.###")
                        + "（要 ≥ 8）");
                if (Math.Abs(FinishButton.Y2 - ColumnBottomLineY) > 0.01f)
                    errs.Add("「完成」钮底 ≠ 三栏底线（" + FinishButton.Y2 + " vs "
                        + ColumnBottomLineY + "）");
                if (FinishButton.Y2 > CanvasH - 0.01f)
                    errs.Add("「完成」钮底掉出画布 1080（" + FinishButton.Y2 + "）");
                if (FinishButton.Y2 > Frame.Y2 + 0.01f)
                    errs.Add("「完成」钮底掉出面板外框（" + FinishButton.Y2 + " > " + Frame.Y2 + "）");
                if (FinishButton.Y1 < TierArea.Y2 - 0.01f)
                    errs.Add("「完成」钮压住底栏框（顶 " + FinishButton.Y1 + " < 框底 " + TierArea.Y2 + "）");
                if (Math.Abs(CourtGridFrame().Y2 - ColumnBottomLineY) > 0.01f)
                    errs.Add("法院 2×2 外框底 ≠ 三栏底线（" + CourtGridFrame().Y2 + " vs "
                        + ColumnBottomLineY + "）");
                if (s.Y2 > Frame.Y2)
                    errs.Add("修正案槽掉出面板外框（" + s.Y2 + " > " + Frame.Y2 + "）");

                
                
                
                
                
                
                {
                    float cy = (s.Y1 + s.Y2) * 0.5f;
                    
                    VotePanelV2Plan.Box ic = AmendIconBox();
                    float iconSide = AmendIconSide;            
                    if (iconSide < 18f || iconSide > 20f)
                        errs.Add("修正案图标边长 " + iconSide + " 不在人类给的 18–20 区间");
                    if (Math.Abs(ic.W - iconSide) > 0.01f || Math.Abs(ic.H - iconSide) > 0.01f)
                        errs.Add("修正案图标盒不是正方形 " + iconSide + "（实测 "
                            + ic.W.ToString("0.##") + "×" + ic.H.ToString("0.##") + "）");
                    if (Math.Abs(ic.X1 - (s.X1 + AmendIconInsetX)) > 0.01f)
                        errs.Add("修正案图标没距左沿 " + AmendIconInsetX + "（实测 " + ic.X1 + " vs " + s.X1 + "）");
                    float icCy = (ic.Y1 + ic.Y2) * 0.5f;
                    if (Math.Abs(icCy - cy) > 0.01f)
                        errs.Add("修正案图标没竖直居中（中心 " + icCy.ToString("0.##") + " vs 槽中心 "
                            + cy.ToString("0.##") + "）");
                    if (ic.X1 < s.X1 - 0.01f || ic.X2 > s.X2 + 0.01f
                        || ic.Y1 < s.Y1 - 0.01f || ic.Y2 > s.Y2 + 0.01f)
                        errs.Add("修正案图标掉出按钮");

                    
                    VotePanelV2Plan.Box tb = AmendTextBox();
                    if (Math.Abs(tb.X1 - (ic.X2 + AmendTextGapAfterIcon)) > 0.01f)
                        errs.Add("修正案文字盒没接在图标右侧净距 " + AmendTextGapAfterIcon + "（实测 "
                            + tb.X1.ToString("0.##") + " vs 图标右沿 " + ic.X2.ToString("0.##") + "）");
                    if (tb.W < 90f)
                        errs.Add("修正案文字盒太窄（" + tb.W.ToString("0.##") + "）—— 三字要放得下");
                    if (!(tb.X2 < s.X2 - AmendSideGlyphInsetX - AmendSideGlyphSide))
                        errs.Add("修正案文字盒压到右侧符号（文字右沿 " + tb.X2.ToString("0.##") + "）");
                    if (VotePanelV2Plan.Overlaps(tb, ic))
                        errs.Add("修正案文字盒压到左侧图标");
                    float ls = AmendLetterSpacing;             
                    if (ls < 4f || ls > 14f)
                        errs.Add("修正案字距 " + ls + " 不在「略宽」的区间 4–14");
                    if (Math.Abs(VoteVisualPolish.AmendFontSize - VoteVisualPolish.PartyNameFontSize) > 2f)
                        errs.Add("修正案字号 " + VoteVisualPolish.AmendFontSize + " 与党派名 "
                            + VoteVisualPolish.PartyNameFontSize + " 差 > 2（人类：字号微调至与党派名协调）");

                    
                    
                    
                    
                    {
                        float padL = AmendIconInsetX, padR = AmendSideGlyphInsetX;
                        float padMin = AmendInnerPadMin;      
                        if (padL < padMin)
                            errs.Add("修正案左内边距 " + padL + " < " + padMin + "（人类：图标要离开边框）");
                        if (padR < padMin)
                            errs.Add("修正案右内边距 " + padR + " < " + padMin + "（人类：箭头要离开边框）");
                        if (Math.Abs(padL - padR) > 0.01f)
                            errs.Add("修正案左右内边距不对称（" + padL + " vs " + padR + "）");
                        float sum = (ic.X1 - s.X1) + ic.W + (AmendTextBox().X1 - ic.X2)
                            + AmendTextBox().W + (AmendSideGlyphBox().X1 - AmendTextBox().X2)
                            + AmendSideGlyphBox().W + (s.X2 - AmendSideGlyphBox().X2);
                        if (Math.Abs(sum - s.W) > 0.05f)
                            errs.Add("修正案三段账算不平（各段合计 " + sum.ToString("0.###") + " vs 按钮内宽 "
                                + s.W.ToString("0.###") + "）");
                        if (AmendTextBox().W < 90f)
                            errs.Add("加大内边距后文字盒变太窄（" + AmendTextBox().W.ToString("0.##") + "）");
                    }
                    VotePanelV2Plan.Box sg = AmendSideGlyphBox();
                    if (Math.Abs(sg.W - AmendSideGlyphSide) > 0.01f || Math.Abs(sg.H - AmendSideGlyphSide) > 0.01f)
                        errs.Add("修正案右侧符号盒不是正方形 " + AmendSideGlyphSide + "（实测 "
                            + sg.W.ToString("0.##") + "×" + sg.H.ToString("0.##") + "）");
                    if (Math.Abs(sg.X2 - (s.X2 - AmendSideGlyphInsetX)) > 0.01f)
                        errs.Add("修正案右侧符号没距右沿 " + AmendSideGlyphInsetX + "（实测 "
                            + sg.X2.ToString("0.##") + " vs " + s.X2.ToString("0.##") + "）");
                    float sgCy = (sg.Y1 + sg.Y2) * 0.5f;
                    if (Math.Abs(sgCy - cy) > 0.01f)
                        errs.Add("修正案右侧符号没竖直居中（中心 " + sgCy.ToString("0.##") + "）");
                    if (VotePanelV2Plan.Overlaps(sg, tb))
                        errs.Add("修正案右侧符号压到文字盒");
                    if (sg.X2 > s.X2 + 0.01f || sg.X1 < s.X1 - 0.01f
                        || sg.Y1 < s.Y1 - 0.01f || sg.Y2 > s.Y2 + 0.01f)
                        errs.Add("修正案右侧符号掉出按钮");

                    
                    for (int d = 0; d < 2; d++)
                    {
                        VotePanelV2Plan.Box db = AmendDiamondBox(d);
                        float dcx = (db.X1 + db.X2) * 0.5f, dcy = (db.Y1 + db.Y2) * 0.5f;
                        float wantCx = d == 0 ? s.X1 : s.X2;
                        if (Math.Abs(dcx - wantCx) > 0.01f || Math.Abs(dcy - cy) > 0.01f)
                            errs.Add("修正案菱形 " + d + " 不在「边沿中点」（" + dcx.ToString("0.##") + ","
                                + dcy.ToString("0.##") + " vs " + wantCx.ToString("0.##") + "," + cy.ToString("0.##") + "）");
                        if (Math.Abs(db.W - 2f * AmendDiamondHalf) > 0.01f)
                            errs.Add("修正案菱形 " + d + " 边长不是 2×" + AmendDiamondHalf + "（实测 "
                                + db.W.ToString("0.##") + "）");
                        if (db.X1 < LeftX1 - 0.01f || db.X2 > LeftX2 + 0.01f)
                            errs.Add("修正案菱形 " + d + " 掉出左栏（" + db.X1 + ".." + db.X2 + "）");
                    }

                    
                    string arrowGlyph = AmendGlyphArrow;   
                    if (arrowGlyph != "→")
                        errs.Add("修正案右侧箭头字形不是 →（实测 " + arrowGlyph + "）");
                    VotePanelV2Plan.Box lb = AmendLockBodyBox();
                    if (Math.Abs(lb.W - AmendLockBodyW) > 0.01f || Math.Abs(lb.H - AmendLockBodyH) > 0.01f)
                        errs.Add("小锁的体不是 " + AmendLockBodyW + "×" + AmendLockBodyH + "（实测 "
                            + lb.W.ToString("0.##") + "×" + lb.H.ToString("0.##") + "）");
                    for (int k = 0; k < 3; k++)
                    {
                        VotePanelV2Plan.Box kb = AmendLockBarBox(k);
                        if (kb.H <= 0f || kb.W <= 0f)
                            errs.Add("小锁第 " + k + " 根细条是空盒");
                        if (kb.X1 < sg.X1 - 0.01f || kb.X2 > sg.X2 + 0.01f
                            || kb.Y1 < sg.Y1 - 0.01f || kb.Y2 > sg.Y2 + 0.01f)
                            errs.Add("小锁第 " + k + " 根细条掉出右侧符号盒");
                    }
                    if (lb.Y1 < sg.Y1 - 0.01f || lb.Y2 > sg.Y2 + 0.01f
                        || lb.X1 < sg.X1 - 0.01f || lb.X2 > sg.X2 + 0.01f)
                        errs.Add("小锁的体掉出右侧符号盒");
                    if (Math.Abs(AmendLockBarBox(0).Y2 - lb.Y1) > 0.01f
                        || Math.Abs(AmendLockBarBox(1).Y2 - lb.Y1) > 0.01f)
                        errs.Add("小锁的锁梁竖条没接到体的上沿（" + AmendLockBarBox(0).Y2.ToString("0.##")
                            + " vs " + lb.Y1.ToString("0.##") + "）");

                    
                    VotePanelV2Plan.Rgb fn = AmendButtonFillNormal, fh = AmendButtonFillHover;
                    if (Math.Abs(fn.R * 255f - 13f) > 0.01f || Math.Abs(fn.G * 255f - 30f) > 0.01f
                        || Math.Abs(fn.B * 255f - 34f) > 0.01f)
                        errs.Add("修正案按钮常态底色不是 #0D1E22（实测 " + (fn.R * 255f).ToString("0.#") + ","
                            + (fn.G * 255f).ToString("0.#") + "," + (fn.B * 255f).ToString("0.#") + "）");
                    if (Math.Abs(fh.R * 255f - 20f) > 0.01f || Math.Abs(fh.G * 255f - 40f) > 0.01f
                        || Math.Abs(fh.B * 255f - 45f) > 0.01f)
                        errs.Add("修正案按钮悬停底色不是 #14282D（实测 " + (fh.R * 255f).ToString("0.#") + ","
                            + (fh.G * 255f).ToString("0.#") + "," + (fh.B * 255f).ToString("0.#") + "）");
                    float nLum = fn.R + fn.G + fn.B, hLum = fh.R + fh.G + fh.B;
                    if (!(hLum > nLum + 0.01f))
                        errs.Add("修正案按钮悬停底色没比常态亮（" + nLum.ToString("0.###") + " → "
                            + hLum.ToString("0.###") + "）");
                    VotePanelV2Plan.Rgb pn = VotePanelV2Plan.Panel;
                    float dR = Math.Abs(fn.R - pn.R) * 255f, dG = Math.Abs(fn.G - pn.G) * 255f,
                        dB = Math.Abs(fn.B - pn.B) * 255f;
                    float dMax = Math.Max(dR, Math.Max(dG, dB));
                    if (dMax < 2f || dMax > 12f)
                        errs.Add("修正案按钮底色与左栏底板 #0A191C 的差 " + dMax.ToString("0.#")
                            + " 不在「略区别」区间 2–12");
                    
                    VotePanelV2Plan.Rgb bd = AmendButtonBorder;
                    if (Math.Abs(bd.R * 255f - 246f) > 0.01f || Math.Abs(bd.G * 255f - 224f) > 0.01f
                        || Math.Abs(bd.B * 255f - 156f) > 0.01f)
                        errs.Add("修正案按钮边框色不是 #F6E09C");
                    if (Math.Abs(AmendBorderAlphaNormal - 0.45f) > 0.001f)
                        errs.Add("修正案按钮常态边框 alpha 不是 0.45（实测 " + AmendBorderAlphaNormal + "）");
                    if (Math.Abs(AmendButtonBorderAlpha(AmendButtonState.Hover) - 1f) > 0.001f)
                        errs.Add("修正案按钮悬停边框 alpha 不是 1.0");
                    if (Math.Abs(AmendBorderThickness - 1f) > 0.001f)
                        errs.Add("修正案按钮边框不是 1 px（实测 " + AmendBorderThickness + "）");

                    
                    float da = AmendDisabledAlpha;              
                    if (da < 0.40f || da > 0.50f)
                        errs.Add("修正案禁用透明度 " + da + " 不在人类给的 40%–50% 区间");
                    if (Math.Abs(AmendButtonAlpha(AmendButtonState.Disabled) - 0.45f) > 0.001f)
                        errs.Add("修正案 Disabled 态整体透明度不是 0.45");
                    if (Math.Abs(AmendButtonAlpha(AmendButtonState.Normal) - 1f) > 0.001f
                        || Math.Abs(AmendButtonAlpha(AmendButtonState.Hover) - 1f) > 0.001f)
                        errs.Add("修正案 Normal/Hover 态整体透明度应为 1.0");
                    if (Math.Abs(AmendButtonBorderAlpha(AmendButtonState.Normal) - 0.45f) > 0.001f
                        || Math.Abs(AmendButtonBorderAlpha(AmendButtonState.Disabled) - 0.45f) > 0.001f)
                        errs.Add("修正案 Normal/Disabled 态边框 alpha 应为 0.45");
                    if (Math.Abs(AmendButtonFill(AmendButtonState.Normal).G - fn.G) > 1e-6f
                        || Math.Abs(AmendButtonFill(AmendButtonState.Disabled).G - fn.G) > 1e-6f)
                        errs.Add("修正案 Normal/Disabled 态底色应同为常态底色");
                    if (Math.Abs(AmendButtonFill(AmendButtonState.Hover).G - fh.G) > 1e-6f)
                        errs.Add("修正案 Hover 态底色不是悬停底色");
                }
                
                
            }

            
            
            
            {
                
                float[] scales = new float[] { PixelScaleX(1920), PixelScaleX(2560), PixelScaleX(1280) };
                for (int s = 0; s < scales.Length; s++)
                {
                    float sc = scales[s];
                    BarGrid pg = BarGridFor(ParliamentBar, VoteVisualPolish.ParliamentBarCells, sc);
                    BarGrid cg = BarGridFor(CourtBar, VoteVisualPolish.CourtBarCells, sc);
                    if (pg.CellPx < 1) errs.Add("议会格宽 = " + pg.CellPx + " px（scale=" + sc + "）");
                    if (cg.CellPx < 1) errs.Add("法院格宽 = " + cg.CellPx + " px（scale=" + sc + "）");
                    if (pg.GapPx < 1 || cg.GapPx < 1)
                        errs.Add("分段条的缝被取整吃掉了（议会 " + pg.GapPx + " / 法院 " + cg.GapPx
                            + " px，scale=" + sc + "）");
                    
                    int pcells = VoteVisualPolish.ParliamentBarCells;
                    float w0 = BarCell(ParliamentBar, pcells, 0, sc).W;
                    for (int i = 1; i < pcells; i++)
                    {
                        float w = BarCell(ParliamentBar, pcells, i, sc).W;
                        if (Math.Abs(w - w0) > 1e-4f)
                        {
                            errs.Add("议会分段条第 " + i + " 格宽 " + w.ToString("0.###") + " ≠ 第 0 格 "
                                + w0.ToString("0.###") + " px（scale=" + sc + "）⇒ 一粗一细");
                            break;
                        }
                    }
                    int ccells = VoteVisualPolish.CourtBarCells;
                    float cw0 = BarCell(CourtBar, ccells, 0, sc).W;
                    for (int i = 1; i < ccells; i++)
                    {
                        float w = BarCell(CourtBar, ccells, i, sc).W;
                        if (Math.Abs(w - cw0) > 1e-4f)
                        {
                            errs.Add("法院分段条第 " + i + " 格宽 " + w.ToString("0.###") + " ≠ 第 0 格 "
                                + cw0.ToString("0.###") + " px（scale=" + sc + "）⇒ 一粗一细");
                            break;
                        }
                    }
                    
                    float lastX2 = BarCell(ParliamentBar, pcells, pcells - 1, sc).X2;
                    float firstX1 = BarCell(ParliamentBar, pcells, 0, sc).X1;
                    if (firstX1 < ParliamentBar.X1 - 0.01f || lastX2 > ParliamentBar.X2 + 0.01f)
                        errs.Add("议会分段条溢出外框（" + firstX1.ToString("0.##") + ".." + lastX2.ToString("0.##")
                            + " vs " + ParliamentBar.X1.ToString("0.##") + ".." + ParliamentBar.X2.ToString("0.##")
                            + "，scale=" + sc + "）");

                    
                    if (Math.Abs(firstX1 * sc - Math.Round(firstX1 * sc)) > 0.001f)
                        errs.Add("议会首格左沿不在整屏幕 px 上（" + (firstX1 * sc).ToString("0.###")
                            + "，scale=" + sc + "）⇒ 会子像素抖动");
                    float cellWpx = BarCell(ParliamentBar, pcells, 0, sc).W * sc;   
                    if (Math.Abs(cellWpx - Math.Round(cellWpx)) > 0.001f)
                        errs.Add("议会格宽不是整屏幕 px（" + cellWpx.ToString("0.###") + "，scale=" + sc + "）");
                }

                
                int pc = VoteVisualPolish.ParliamentBarCells;
                float sc1 = PixelScaleX(1920);                      
                BarGrid pg1 = BarGridFor(ParliamentBar, pc, sc1);
                
                
                if (pg1.LeftPx != BarEdgeGapPx)
                    errs.Add("议会条的首尾缝 = " + pg1.LeftPx + " px（应 " + BarEdgeGapPx + "）");
                if (pg1.InnerPx != pg1.TotalPx + 2 * BarEdgeGapPx)
                    errs.Add("议会条内宽 " + pg1.InnerPx + " ≠ 网格 " + pg1.TotalPx + " + 2×首尾缝");
                if (pg1.CellPx != 3)
                    errs.Add("议会条格宽 = " + pg1.CellPx + " px（应 3）");
                if (pg1.PeriodPx * (pc - 1) + pg1.CellPx + 2 * BarEdgeGapPx + 2 * BarFramePx != 1005)
                    errs.Add("议会条外框总宽 = " + (pg1.PeriodPx * (pc - 1) + pg1.CellPx
                        + 2 * BarEdgeGapPx + 2 * BarFramePx) + " px（人类算的是 1005）");
                if (Math.Abs(BarBoxW - 1005f) > 0.01f)
                    errs.Add("BarBoxW=" + BarBoxW + "（应 1005）");
                if (Math.Abs(ParliamentBar.W - 1005f) > 0.01f || Math.Abs(CourtBar.W - 1005f) > 0.01f)
                    errs.Add("两条条的框宽应同为 1005（议会 " + ParliamentBar.W + " / 法院 " + CourtBar.W + "）");
                
                
                
                float overL = LeftX2 - ParliamentBar.X1, overR = ParliamentBar.X2 - RightX1;
                if (overL > 8f || overR > 8f)
                    errs.Add("议会条加宽后压到左右栏了（左越 " + overL.ToString("0.##") + " px · 右越 "
                        + overR.ToString("0.##") + " px，上限 8）");
                if (CourtBar.X1 < LeftX2 - 8f || CourtBar.X2 > RightX1 + 8f)
                    errs.Add("法院条加宽后压到左右栏了");
                
                
                
                float barMidC = (MidX1 + MidX2) * 0.5f;
                if (Math.Abs((ParliamentBar.X1 + ParliamentBar.X2) * 0.5f - barMidC) > 0.6f)
                    errs.Add("议会条没有按中栏中心居中（中心 "
                        + ((ParliamentBar.X1 + ParliamentBar.X2) * 0.5f) + " vs 中栏中心 " + barMidC + "）");
                if (Math.Abs((CourtBar.X1 + CourtBar.X2) * 0.5f - barMidC) > 0.6f)
                    errs.Add("法院条没有按中栏中心居中（中心 "
                        + ((CourtBar.X1 + CourtBar.X2) * 0.5f) + "）");
                if (ParliamentBar.X1 <= LeftX2 || CourtBar.X1 <= LeftX2)
                    errs.Add("条左端撞进左栏（条 " + ParliamentBar.X1 + " vs 左栏右沿 " + LeftX2 + "）");
                if (Math.Abs(ParliamentBar.X1 - Math.Round(ParliamentBar.X1)) > 0.001f)
                    errs.Add("议会条框左沿不是整数设计 x（" + ParliamentBar.X1.ToString("0.###") + "）");
            }
            if (!(ParliamentLabel.Y2 <= ParliamentBar.Y1)) errs.Add("议会标签压住议会条");

            
            {
                
                float pCx = BarThresholdX(ParliamentBar, VoteVisualPolish.ParliamentBarCells, 1f,
                    BarThresholdFraction(VotePanelPlan.ParliamentBar(null)));
                VotePanelV2Plan.Box pNum = BarThresholdNumber(ParliamentBar,
                    VoteVisualPolish.ParliamentBarCells, 1f,
                    BarThresholdFraction(VotePanelPlan.ParliamentBar(null)));
                if (Math.Abs((pNum.X1 + pNum.X2) * 0.5f - pCx) > 0.01f)
                    errs.Add("议会门槛数字没在门槛线上居中（盒心 " + ((pNum.X1 + pNum.X2) * 0.5f)
                        + " vs 门槛线 " + pCx + "）");
                float cCx = BarThresholdX(CourtBar, VoteVisualPolish.CourtBarCells, 1f,
                    BarThresholdFraction(VotePanelPlan.CourtBar(null)));
                VotePanelV2Plan.Box cNum = BarThresholdNumber(CourtBar,
                    VoteVisualPolish.CourtBarCells, 1f,
                    BarThresholdFraction(VotePanelPlan.CourtBar(null)));
                if (Math.Abs((cNum.X1 + cNum.X2) * 0.5f - cCx) > 0.01f)
                    errs.Add("法院门槛数字没在门槛线上居中（盒心 " + ((cNum.X1 + cNum.X2) * 0.5f)
                        + " vs 门槛线 " + cCx + "）");
                
                if (Math.Abs(pNum.Y1 - ParliamentLabel.Y1) > 0.01f
                    || Math.Abs(pNum.Y2 - ParliamentLabel.Y2) > 0.01f)
                    errs.Add("议会门槛数字盒与条上标签不在同一行（" + pNum.Y1 + ".." + pNum.Y2
                        + " vs " + ParliamentLabel.Y1 + ".." + ParliamentLabel.Y2 + "）");
                if (Math.Abs(cNum.Y1 - CourtLabel.Y1) > 0.01f
                    || Math.Abs(cNum.Y2 - CourtLabel.Y2) > 0.01f)
                    errs.Add("法院门槛数字盒与条上标签不在同一行（" + cNum.Y1 + ".." + cNum.Y2
                        + " vs " + CourtLabel.Y1 + ".." + CourtLabel.Y2 + "）");
                
                if (!(pNum.Y2 < ParliamentBar.Y1)) errs.Add("议会门槛数字压住议会条");
                if (!(cNum.Y2 < CourtBar.Y1)) errs.Add("法院门槛数字压住法院条");
                if (pNum.X1 < ParliamentBar.X1 || pNum.X2 > ParliamentBar.X2)
                    errs.Add("议会门槛数字盒掉出议会条的水平范围");
                if (cNum.X1 < CourtBar.X1 || cNum.X2 > CourtBar.X2)
                    errs.Add("法院门槛数字盒掉出法院条的水平范围");
                
                
                float pTextR = ParliamentBarLabelTextRightX, cTextR = CourtBarLabelTextRightX;
                if (pNum.X1 - pTextR < 100f)
                    errs.Add("议会门槛数字离条上标签文字太近（数字左沿 " + pNum.X1
                        + " vs 标签文字右沿 " + pTextR + "，余 " + (pNum.X1 - pTextR).ToString("0.#") + "）");
                if (cNum.X1 - cTextR < 100f)
                    errs.Add("法院门槛数字离条上标签文字太近（数字左沿 " + cNum.X1
                        + " vs 标签文字右沿 " + cTextR + "，余 " + (cNum.X1 - cTextR).ToString("0.#") + "）");

                
                
                
                
                
                
                
                
                
                
                {
                    
                    VotePanelV2Plan.Box pTick = BarThresholdTickBox(ParliamentBar,
                        VoteVisualPolish.ParliamentBarCells, 1f,
                        BarThresholdFraction(VotePanelPlan.ParliamentBar(null)));
                    VotePanelV2Plan.Box cTick = BarThresholdTickBox(CourtBar,
                        VoteVisualPolish.CourtBarCells, 1f,
                        BarThresholdFraction(VotePanelPlan.CourtBar(null)));
                    float pTickCx = (pTick.X1 + pTick.X2) * 0.5f;
                    float cTickCx = (cTick.X1 + cTick.X2) * 0.5f;
                    if (Math.Abs(pTickCx - (pNum.X1 + pNum.X2) * 0.5f) > 0.01f)
                        errs.Add("议会 126 门槛线（x=" + pTickCx + "）与门槛数字（盒心 "
                            + ((pNum.X1 + pNum.X2) * 0.5f) + "）不共轴");
                    if (Math.Abs(cTickCx - (cNum.X1 + cNum.X2) * 0.5f) > 0.01f)
                        errs.Add("法院 6 门槛线（x=" + cTickCx + "）与门槛数字（盒心 "
                            + ((cNum.X1 + cNum.X2) * 0.5f) + "）不共轴");
                    float pGapDown = AttitudeAreaTop - pNum.Y2;
                    if (pGapDown < 8f)
                        errs.Add("议会门槛数字贴着下方 2×2 态度矩阵（余 " + pGapDown.ToString("0.#") + " px，要 ≥ 8）");
                    float cGapDown = AttitudeAreaTop - cNum.Y2;
                    if (cGapDown < 8f)
                        errs.Add("法院门槛数字贴着下方 2×2 态度矩阵（余 " + cGapDown.ToString("0.#") + " px，要 ≥ 8）");
                    VotePanelV2Plan.Box rn = CourtRulerNumberBox();
                    float rTickCx = CourtRulerTickX(CourtRulerThresholdTick());
                    if (Math.Abs((rn.X1 + rn.X2) * 0.5f - rTickCx) > 0.01f)
                        errs.Add("右栏标尺的 6 没在门槛刻度上居中（盒心 " + ((rn.X1 + rn.X2) * 0.5f)
                            + " vs 刻度 " + rTickCx + "）");
                    VotePanelV2Plan.Box rTick = CourtRulerTickBox(CourtRulerThresholdTick());
                    if (Math.Abs((rTick.X1 + rTick.X2) * 0.5f - rTickCx) > 0.01f)
                        errs.Add("右栏门槛刻度的线心不是 CourtRulerTickX（" + ((rTick.X1 + rTick.X2) * 0.5f) + "）");
                    float rGap = rn.Y1 - rTick.Y2;
                    if (rGap < 1f)
                        errs.Add("右栏标尺的 6 粘在门槛刻度上（余 " + rGap.ToString("0.#") + " px）");
                    float rGapDown = CourtGridTop - rn.Y2;
                    if (rGapDown < 8f)
                        errs.Add("右栏标尺的 6 贴着法院 2×2 网格（余 " + rGapDown.ToString("0.#") + " px，要 ≥ 8）");
                    float rGapUp = rn.Y1 - CourtRulerY;
                    if (rGapUp < 8f)
                        errs.Add("右栏标尺的 6 粘着点阵/基线（数字顶 " + rn.Y1 + " vs 基线 " + CourtRulerY + "）");
                }
            }
            if (!(ParliamentBar.Y2 <= CourtLabel.Y1)) errs.Add("议会条压住法院标签");
            if (!(CourtLabel.Y2 <= CourtBar.Y1)) errs.Add("法院标签压住法院条");
            if (!(CourtBar.Y2 <= AttitudeRow(0).Y1)) errs.Add("法院条压住态度行");
            if (!(AttitudeRow(AttitudeRowMax - 1).Y2 <= TierArea.Y1)) errs.Add("态度行压住三档区");
            if (!(TierBlock(0).Y1 >= TierArea.Y1)) errs.Add("三档块在三档区之上");
            if (TierBlock(0).Y2 > TierArea.Y2) errs.Add("三档块掉出三档区");
            if (!(TierBlock(2).X2 <= TierArea.X2)) errs.Add("第三个三档块掉出三档区");
            
            
            if (Overlaps(FinishButton, TierArea))
                errs.Add("Finish 还在三档框里面/压着框（Finish " + FinishButton.Y1 + ".." + FinishButton.Y2
                    + " vs 框 " + TierArea.Y1 + ".." + TierArea.Y2 + "）");
            if (!(FinishButton.Y1 >= TierArea.Y2))
                errs.Add("Finish 不在三档框的下方（Finish 顶 " + FinishButton.Y1 + " < 框底 " + TierArea.Y2 + "）");
            if (FinishButton.X1 < Frame.X1 || FinishButton.X2 > Frame.X2
                || FinishButton.Y1 < Frame.Y1 || FinishButton.Y2 > Frame.Y2)
                errs.Add("Finish 掉出面板外框");
            
            
            
            
            if (Math.Abs(TierBlock(0).Y1 - TierArea.Y1) > 0.01f
                || Math.Abs(TierBlock(0).Y2 - TierArea.Y2) > 0.01f)
                errs.Add("三档卡高没对齐底栏框（卡 " + TierBlock(0).Y1 + ".." + TierBlock(0).Y2
                    + " vs 框 " + TierArea.Y1 + ".." + TierArea.Y2 + "）");
            if (Math.Abs(TierBlock(0).H - TierArea.H) > 0.01f)
                errs.Add("三档卡高 ≠ 底栏框高（" + TierBlock(0).H + " vs " + TierArea.H + "）");
            if (Math.Abs(TierBlock(0).X1 - TierArea.X1) > 0.01f
                || Math.Abs(TierBlock(2).X2 - TierArea.X2) > 0.01f)
                errs.Add("三档卡组左右沿没对齐底栏框（卡组 " + TierBlock(0).X1 + ".." + TierBlock(2).X2
                    + " vs 框 " + TierArea.X1 + ".." + TierArea.X2 + "）");
            
            if (Math.Abs(TierBlock(0).W - 262f) > 0.01f || Math.Abs(TierBlockGap - 50f) > 0.01f
                || Math.Abs(TierGroupW - 886f) > 0.01f)
                errs.Add("三档卡 宽/间距/组宽 被动了（" + TierBlock(0).W + " / " + TierBlockGap
                    + " / " + TierGroupW + "）—— 2.17.75 只动高（154 → 300）");
            if (Overlaps(TierBlock(0), TierBlock(1)) || Overlaps(TierBlock(1), TierBlock(2)))
                errs.Add("三档块互相重叠");
            if (Overlaps(FinishButton, TierBlock(1))) errs.Add("Finish 压住中间那个三档块");

            
            
            
            {
                float w0 = TierBlock(0).W, w1 = TierBlock(1).W, w2 = TierBlock(2).W;
                if (Math.Abs(w0 - w1) > 0.01f || Math.Abs(w1 - w2) > 0.01f)
                    errs.Add("三个三档块**不等宽**（" + w0 + " / " + w1 + " / " + w2 + "）");
                float gapA = TierBlock(1).X1 - TierBlock(0).X2;
                float gapB = TierBlock(2).X1 - TierBlock(1).X2;
                if (Math.Abs(gapA - gapB) > 0.01f)
                    errs.Add("三个三档块**间距不等**（" + gapA + " / " + gapB + "）");
                float colC = (MidX1 + MidX2) * 0.5f;
                float grpC = (TierBlock(0).X1 + TierBlock(2).X2) * 0.5f;
                if (Math.Abs(grpC - colC) > 0.5f)
                    errs.Add("三个三档块**整组没在中栏居中**（组心 " + grpC + " vs 中栏心 " + colC
                        + "；2.17.28 是左偏 12.7 px ⇒ 左留 20.1 / 右留 45.5）");
                float leftPad = TierBlock(0).X1 - MidX1;
                float rightPad = MidX2 - TierBlock(2).X2;
                if (Math.Abs(leftPad - rightPad) > 0.5f)
                    errs.Add("三档块组左右留白不等（左 " + leftPad + " / 右 " + rightPad + "）");
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = TierBlock(i);
                    float bc = (b.X1 + b.X2) * 0.5f;
                    VotePanelV2Plan.Box cb = TierChooseButton(i);
                    if (Math.Abs((cb.X1 + cb.X2) * 0.5f - bc) > 0.01f)
                        errs.Add("第 " + i + " 个「选择」没在自己的块里水平居中（块心 " + bc
                            + " vs 按钮心 " + ((cb.X1 + cb.X2) * 0.5f) + "）");
                    VotePanelV2Plan.Box pay = TierPayText(i), gain = TierGainText(i);
                    if (Math.Abs((pay.X1 + pay.X2) * 0.5f - bc) > 0.01f)
                        errs.Add("第 " + i + " 块的主文案盒没居中");
                    
                    
                    if (Math.Abs(gain.X1 - (b.X1 + TierGainTextLeftOffset)) > 0.01f)
                        errs.Add("第 " + i + " 块的头行短标签左沿不是卡左 + " + TierGainTextLeftOffset
                            + "（实测 " + gain.X1 + "）");
                    
                    float rel = cb.Y1 - b.Y1;
                    if (Math.Abs(rel - (TierChooseButton(0).Y1 - TierBlock(0).Y1)) > 0.01f)
                        errs.Add("第 " + i + " 块「选择」相对块顶的位置与第 0 块不一致（" + rel + "）");
                }
            }

            
            
            
            
            
            {
                int[] tiers3 = Tiers();
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = TierBlock(i), ic = TierIconBox(i);
                    float bc = (b.X1 + b.X2) * 0.5f;
                    
                    
                    if (Math.Abs(ic.X1 - (b.X1 + TierIconLeftOffset)) > 0.01f)
                        errs.Add("第 " + i + " 块的档位图标没在**头行左内缩 " + TierIconLeftOffset
                            + "** 处（实测左沿 " + ic.X1 + "，卡左 " + b.X1 + "）");
                    if (Math.Abs(ic.W - TierIconSide) > 0.01f || Math.Abs(ic.H - TierIconSide) > 0.01f)
                        errs.Add("第 " + i + " 块的档位图标不是 " + TierIconSide + "×" + TierIconSide
                            + "（" + ic.W + "×" + ic.H + "）");
                    
                    
                    {
                        float icCy = (ic.Y1 + ic.Y2) * 0.5f;
                        float tkCy = (TierTickBox(i, 0).Y1 + TierTickBox(i, 0).Y2) * 0.5f;
                        if (Math.Abs(icCy - tkCy) > 0.01f)
                            errs.Add("第 " + i + " 块图标中心 y=" + icCy + " 与刻线 cy=" + tkCy + " 不同高");
                        if (Math.Abs(tkCy - (b.Y1 + TierTickCyOffset)) > 0.01f)
                            errs.Add("第 " + i + " 块刻线 cy 不是卡顶 + " + TierTickCyOffset);
                        float leftOff = TierIconLeftOffset, leftMin = TierIconLeftMarginMin;
                        if (leftOff < leftMin)
                            errs.Add("第 " + i + " 块图标左内缩 " + leftOff
                                + " < " + leftMin + "（贴卡左）");
                        float gap = TierTickBox(i, 0).X1 - ic.X2;
                        if (gap < TierTickIconGapMin - 0.01f)
                            errs.Add("第 " + i + " 块图标右↔刻线左只 " + gap + " px（要 ≥ "
                                + TierTickIconGapMin + "）");
                        if (ic.Y2 > b.Y1 + TierHeadRuleY + 0.01f)
                            errs.Add("第 " + i + " 块图标底 " + ic.Y2 + " 压到头行分隔线 " + (b.Y1 + TierHeadRuleY));
                        float tail = TierGainText(i).X1 - TierTickBox(i, TierTickCount - 1).X2;
                        if (tail < 8f - 0.01f)
                            errs.Add("第 " + i + " 块末条刻线↔头行标签只 " + tail + " px（要 ≥ 8）");
                    }
                    if (ic.X1 < b.X1 || ic.X2 > b.X2 || ic.Y1 < b.Y1 || ic.Y2 > b.Y2)
                        errs.Add("第 " + i + " 块的档位图标掉出三档块（图标 " + ic.X1 + ".." + ic.X2
                            + " / " + ic.Y1 + ".." + ic.Y2 + " vs 块 " + b.X1 + ".." + b.X2
                            + " / " + b.Y1 + ".." + b.Y2 + "）");
                    if (Overlaps(ic, TierPayText(i)))
                        errs.Add("第 " + i + " 块的档位图标**压住主文案**");
                    if (Overlaps(ic, TierChooseButton(i)))
                        errs.Add("第 " + i + " 块的档位图标**压住「选择」按钮**");
                    if (Math.Abs((ic.Y1 - b.Y1) - (TierIconBox(0).Y1 - TierBlock(0).Y1)) > 0.01f)
                        errs.Add("第 " + i + " 块的档位图标相对块顶的位置与第 0 块不一致");
                    int tier = (i < tiers3.Length) ? tiers3[i] : 0;
                    if (TierIconKey(tier) == null)
                        errs.Add("第 " + i + " 块的档位 " + tier + " 没有图标映射（应只有 1/2/4 三档）");
                }
                if (TierIconKey(1) != "person" || TierIconKey(2) != "deal" || TierIconKey(4) != "cash")
                    errs.Add("档位图标映射不是 1=person / 2=deal / 4=cash"
                        + "（实测 " + (TierIconKey(1) ?? "null") + "/" + (TierIconKey(2) ?? "null")
                        + "/" + (TierIconKey(4) ?? "null") + "）");
                if (TierIconKey(3) != null || TierIconKey(0) != null)
                    errs.Add("档位 0/3 不该有图标（只有 1/2/4 三档有）");
            }

            
            
            
            
            {
                
                
                float side = TierIconSide, topOff = TierIconTopOffset, leftOff = TierIconLeftOffset;
                float tickCyOff = TierTickCyOffset, leftMin = TierIconLeftMarginMin;
                if (side < 26f * 1.4f - 0.01f || side > 26f * 1.6f + 0.01f)
                    errs.Add("图标边长 " + side + " 不在 26 的 1.4–1.6× 内");
                if (Math.Abs(topOff - (tickCyOff - side * 0.5f)) > 0.01f)
                    errs.Add("图标顶偏移 " + topOff + " ≠ 24 − 边长/2");
                if (leftOff < leftMin)
                    errs.Add("图标左内缩 " + leftOff + " < " + leftMin);
                if (TierTickBox(0, 0).X1 - TierIconBox(0).X2 < TierTickIconGapMin - 0.01f)
                    errs.Add("图标↔刻线缝不足 " + TierTickIconGapMin + "（实测 "
                        + (TierTickBox(0, 0).X1 - TierIconBox(0).X2) + "）");

                
                float archInset = TierCardArchiveInset, archW = TierCardArchiveW;
                float cornerLen = TierCardArchiveCornerLen, cornerW = TierCardArchiveCornerW;
                if (archInset < 6f - 0.01f || archInset > 8f + 0.01f)
                    errs.Add("档案框再缩 " + archInset + " px（人类：6–8）");
                if (Math.Abs(archW - 1f) > 0.01f)
                    errs.Add("档案框线宽 " + archW + "（应 1 px）");
                if (cornerLen <= 0f || cornerLen > 16f)
                    errs.Add("四角 L 线长 " + cornerLen + " 不合理");
                if (Math.Abs(cornerW - 1f) > 0.01f)
                    errs.Add("四角 L 线宽 " + cornerW + "（应 1 px）");
                float headRh = TierHeadRuleH, footRh = TierFootRuleH;
                if (headRh != 1f || footRh != 1f)
                    errs.Add("上下分隔带不是 1 px（" + headRh + " / " + footRh + "）");
                float archA = VoteVisualPolish.TierCardArchiveAlpha, ruleA = VoteVisualPolish.TierCardRuleAlpha;
                float hoverA = VoteVisualPolish.TierCardHoverWashAlpha;
                float wmAlpha = VoteVisualPolish.TierCardWatermarkAlpha;
                float grainMin = VoteVisualPolish.TierCardGrainAlphaMin;
                float grainMax = VoteVisualPolish.TierCardGrainAlphaMax;
                float nameRuleA = VoteVisualPolish.TierCardNameRuleAlpha;
                float nameRuleW = TierCardNameRuleW, stampH = TierCardStampBarH;
                float frameNormalA = VoteVisualPolish.TierCardFrameNormalAlpha;
                float payFont = VoteVisualPolish.TierPayFontSize, payTrack = TierPayLetterSpacing;
                if (archA < 0.15f - 0.001f || archA > 0.25f + 0.001f)
                    errs.Add("档案框 alpha " + archA + "（应 15–25%）");
                if (ruleA <= 0f || ruleA > 0.6f)
                    errs.Add("分隔带 alpha " + ruleA + " 不合理");
                if (hoverA < 0.08f - 0.001f || hoverA > 0.12f + 0.001f)
                    errs.Add("悬停底晕 alpha " + hoverA + "（应 8–12%）");
                if (wmAlpha < 0.04f - 0.001f || wmAlpha > 0.07f + 0.001f)
                    errs.Add("水印 alpha " + wmAlpha + "（应 4–7%）");
                if (grainMin < 0.02f - 0.001f || grainMax > 0.04f + 0.001f || grainMin > grainMax)
                    errs.Add("颗粒 alpha 不在 2–4%（" + grainMin + ".." + grainMax + "）");
                if (grainMax <= 0f)
                    errs.Add("颗粒 alpha 为 0（没打开）");
                if (nameRuleA <= 0f)
                    errs.Add("卡名短横线 alpha 为 0");
                if (nameRuleW < 24f - 0.01f || nameRuleW > 36f + 0.01f)
                    errs.Add("卡名短横线宽 " + nameRuleW + "（人类：24–36）");
                if (Math.Abs(stampH - 2f) > 0.01f)
                    errs.Add("选中金条高 " + stampH + "（应 2 px）");
                if (frameNormalA < 0.30f || frameNormalA > 0.60f)
                    errs.Add("常态细框 alpha " + frameNormalA + " 不合理");
                
                if (payFont < 24f || payFont > 27f)
                    errs.Add("卡名字号 " + payFont + " 不在 24..27（人类：稍收小）");
                if (payTrack <= 0f)
                    errs.Add("卡名字距 " + payTrack + " 没拉宽");
                {
                    float maxW = VoteTierTextPlan.PhraseMaxChars * payFont
                        + (VoteTierTextPlan.PhraseMaxChars - 1) * payTrack;
                    float boxW = TierPayText(0).W;
                    if (maxW > boxW - 8f)
                        errs.Add("卡名 6 字估宽 " + maxW + " > 主文案盒宽 " + boxW + " − 8（会溢出/贴边）");
                }
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = TierBlock(i), fr = TierCardFrameBox(i),
                        face = TierCardFaceBox(i), ar = TierCardArchiveBox(i),
                        hr = TierCardHeadRuleBox(i), frl = TierCardFootRuleBox(i),
                        wm = TierCardWatermarkBox(i), nr = TierCardNameRuleBox(i),
                        sb = TierCardStampBarBox(i), pay = TierPayText(i), cb = TierChooseButton(i);
                    if (ar.X1 <= fr.X1 || ar.X2 >= fr.X2 || ar.Y1 <= fr.Y1 || ar.Y2 >= fr.Y2
                        || face.X1 <= b.X1 || face.X2 >= b.X2 || face.Y1 <= b.Y1 || face.Y2 >= b.Y2)
                        errs.Add("第 " + i + " 卡档案框/卡面盒没缩在卡/外框内");
                    if (Math.Abs((ar.X1 - fr.X1) - TierCardArchiveInset) > 0.01f)
                        errs.Add("第 " + i + " 卡档案框相对外框内缩不是 " + TierCardArchiveInset);
                    for (int corner = 0; corner < 4; corner++)
                        for (int seg = 0; seg < 2; seg++)
                        {
                            VotePanelV2Plan.Box c = TierCardArchiveCornerBox(i, corner, seg);
                            if (c.X1 < ar.X1 - 0.01f || c.X2 > ar.X2 + 0.01f
                                || c.Y1 < ar.Y1 - 0.01f || c.Y2 > ar.Y2 + 0.01f)
                                errs.Add("第 " + i + " 卡档案框角 L(" + corner + "/" + seg + ") 掉出档案框");
                            if (Math.Abs(c.W - TierCardArchiveCornerW) > 0.01f
                                && Math.Abs(c.H - TierCardArchiveCornerW) > 0.01f)
                                errs.Add("第 " + i + " 卡档案框角 L(" + corner + "/" + seg + ") 不是 1 px 粗");
                        }
                    if (hr.X1 < b.X1 || hr.X2 > b.X2 || hr.Y1 < b.Y1 || hr.Y2 > b.Y2
                        || Math.Abs(hr.H - 1f) > 0.01f || Math.Abs(hr.X1 - ar.X1) > 0.01f
                        || Math.Abs(hr.X2 - ar.X2) > 0.01f)
                        errs.Add("第 " + i + " 卡头行分隔带盒不对（应 1 px · 档案框左右沿）");
                    if (frl.X1 < b.X1 || frl.X2 > b.X2 || frl.Y1 < b.Y1 || frl.Y2 > b.Y2
                        || Math.Abs(frl.H - 1f) > 0.01f || !(frl.Y2 <= cb.Y1 + 0.01f)
                        || !(frl.Y1 >= pay.Y1 - 0.01f))
                        errs.Add("第 " + i + " 卡「选择」上分隔带盒不对（应 1 px · 在操作键之上）");
                    if (!(hr.Y1 >= TierIconBox(i).Y2 - 0.01f) || !(hr.Y2 <= pay.Y1 + 0.01f))
                        errs.Add("第 " + i + " 卡头行分隔带没落在图标底与主文案顶之间");
                    
                    float wmScale = TierCardWatermarkScale;
                    float wmFullW = b.W;
                    float wmFullH = frl.Y1 - (b.Y1 + TierHeadBottom);
                    float wmCx = (b.X1 + b.X2) * 0.5f;
                    float wmCy = ((b.Y1 + TierHeadBottom) + frl.Y1) * 0.5f;
                    float wmW = wm.W, wmH = wm.H;
                    if (wmScale < 0.84f || wmScale > 0.86f
                        || Math.Abs(wmW - wmFullW * wmScale) > 0.01f
                        || Math.Abs(wmH - wmFullH * wmScale) > 0.01f
                        || Math.Abs((wm.X1 + wm.X2) * 0.5f - wmCx) > 0.01f
                        || Math.Abs((wm.Y1 + wm.Y2) * 0.5f - wmCy) > 0.01f
                        || wm.X1 < b.X1 || wm.X2 > b.X2
                        || wm.Y1 < b.Y1 + TierHeadBottom - 0.01f || wm.Y2 > frl.Y1 + 0.01f)
                        errs.Add("第 " + i + " 卡水印盒不是标题带 × " + wmScale
                            + "（实测 " + wmW + "×" + wmH + " @" + wm.X1 + ".." + wm.X2
                            + " / " + wm.Y1 + ".." + wm.Y2 + "）");
                    {
                        float crx, cry, crw, crh;
                        TierCardWatermarkCrop(512, 512, out crx, out cry, out crw, out crh);
                        if (crw <= 0f || crh <= 0f || crx < 0f || cry < 0f
                            || crx + crw > 512.01f || cry + crh > 512.01f
                            || Math.Abs(crw / crh - wm.W / wm.H) > 0.005f)
                            errs.Add("第 " + i + " 卡水印裁切矩形与盒比例不一致（" + crw + "×" + crh + "）");
                    }
                    float nameCy = (pay.Y1 + pay.Y2) * 0.5f;
                    if (nr.W < 24f - 0.01f || nr.W > 36f + 0.01f
                        || Math.Abs((nr.X1 + nr.X2) * 0.5f - (b.X1 + b.X2) * 0.5f) > 0.01f
                        || nr.Y1 < nameCy + VoteVisualPolish.TierPayFontSize * 0.5f + 2f
                        || nr.Y2 > frl.Y1 + 0.01f)
                        errs.Add("第 " + i + " 卡卡名短横线盒不对（24–36 宽 · 居中 · 在卡名正下方）");
                    if (Math.Abs(sb.H - 2f) > 0.01f || sb.X1 < b.X1 || sb.X2 > b.X2
                        || sb.Y1 < cb.Y2 - 0.01f || sb.Y2 > b.Y2)
                        errs.Add("第 " + i + " 卡选中金条盒不对（2 px · 在操作键之下/卡内）");
                    
                    VotePanelV2Plan.Box ar0 = TierCardArchiveBox(0), hr0 = TierCardHeadRuleBox(0),
                        frl0 = TierCardFootRuleBox(0), wm0 = TierCardWatermarkBox(0),
                        nr0 = TierCardNameRuleBox(0), sb0 = TierCardStampBarBox(0);
                    if (Math.Abs((ar.X1 - b.X1) - (ar0.X1 - TierBlock(0).X1)) > 0.01f
                        || Math.Abs((ar.Y1 - b.Y1) - (ar0.Y1 - TierBlock(0).Y1)) > 0.01f
                        || Math.Abs((hr.Y1 - b.Y1) - (hr0.Y1 - TierBlock(0).Y1)) > 0.01f
                        || Math.Abs((frl.Y1 - b.Y1) - (frl0.Y1 - TierBlock(0).Y1)) > 0.01f
                        || Math.Abs((wm.Y1 - b.Y1) - (wm0.Y1 - TierBlock(0).Y1)) > 0.01f
                        || Math.Abs((nr.Y1 - b.Y1) - (nr0.Y1 - TierBlock(0).Y1)) > 0.01f
                        || Math.Abs((sb.Y1 - b.Y1) - (sb0.Y1 - TierBlock(0).Y1)) > 0.01f)
                        errs.Add("第 " + i + " 卡卡面几何相对块顶与第 0 块不一致");
                }
            }

            
            
            
            SealTapeCheck(errs, SealTapesLeft, SealLeft, "左封（议会）", 6);
            SealTapeCheck(errs, SealTapesRight, SealRight, "右封（法院）", 5);

            
            
            
            {
                bool span = SealTapeSpanToEdge;
                if (!span) errs.Add("封带没有延长到框沿（SealTapeSpanToEdge=false ⇒ 带子在列中间就断）");
                float inset = SealDangerInset;
                if (Math.Abs(inset) > 0.01f)
                    errs.Add("DANGER 带左右各缩了 " + inset + " px ⇒ 没贴到框沿（人类：到框沿）");
                SealDangerCheck(errs, SealLeft, "左封（议会）");
                SealDangerCheck(errs, SealRight, "右封（法院）");
            }

            
            
            
            {
                bool w = ShowPartyWeightText, s = ShowBlocSeatText;
                if (w) errs.Add("左栏还画着「权重 N」副标题（人类：左边关于几权重的描述删掉）");
                if (s) errs.Add("右栏还画着「席位 N」文字（人类：右边关于几席位的描述删掉）");
            }

            
            
            {
                float fsz = FinishFontSize;
                if (Math.Abs(fsz - 21f) > 0.01f)
                    errs.Add("Finish 字号 = " + fsz + "（原版 `Finish Button/Title Text` = 21）");
                if (!string.Equals(FinishFontName, "Lora-Regular SDF", StringComparison.Ordinal))
                    errs.Add("Finish 字体 = " + FinishFontName + "（原版 = Lora-Regular SDF）");
                float fa = FinishSpriteAlpha;
                if (Math.Abs(fa - 1f) > 0.001f)
                    errs.Add("Finish 底图 alpha = " + fa + "（原版 0.698 是叠在不透明底上的；我们要 1 = 不透明）");
                
                float tr = FinishTextR, tg = FinishTextG, tb = FinishTextB;
                if (!(tr > 0.8f && tg > 0.8f && tb > 0.8f))
                    errs.Add("Finish 字色不是原版的浅灰白 (0.851,0.839,0.839)：("
                        + tr + "," + tg + "," + tb + ")");
            }

            
            
            {
                bool opq = OpaquePanel;
                if (!opq) errs.Add("面板/行底还是半透明（人类：半透明看起来怪怪的）");
            }

            
            {
                string skin = RowSkinSprite;
                float border = RowSkinBorder;
                bool sliced = RowSkinSliced;
                bool roundHolder = RowSkinIsRoundHolder;
                if (roundHolder || skin.IndexOf("ui_button_holder", StringComparison.Ordinal) >= 0)
                    errs.Add("行/块底还是圆钮（" + skin + "，border=" + border
                        + "，Sliced=" + sliced + "）⇒ 拉进宽盒就是椭圆（人类：「而不是拉伸一个圆」）");
                if (!sliced) errs.Add("行/块底不走 Sliced ⇒ 9-slice 的圆角会被拉变形");
                if (border < 1f) errs.Add("行/块底的 border = " + border + "（9-slice 必须非零）");
                
                for (int i = 0; i < PartyRowCount; i++)
                    if (!FitsNineSlice(PartyRow(i), border))
                        errs.Add("党团行 " + i + "（" + PartyRow(i).W + "×" + PartyRow(i).H
                            + "）装不下 border " + border + " 的 9-slice");
                for (int i = 0; i < AttitudeRowMax; i++)
                    if (!FitsNineSlice(AttitudeRow(i), border))
                        errs.Add("态度行 " + i + "（" + AttitudeRow(i).W + "×" + AttitudeRow(i).H
                            + "）装不下 border " + border + " 的 9-slice");
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                    if (!FitsNineSlice(CourtCell(i), border))
                        errs.Add("法院格 " + i + " 装不下 border " + border + " 的 9-slice");
                for (int i = 0; i < 3; i++)
                    if (!FitsNineSlice(TierBlock(i), border))
                        errs.Add("三档块 " + i + "（" + TierBlock(i).W + "×" + TierBlock(i).H
                            + "）装不下 border " + border + " 的 9-slice");
            }

            
            float midC = (MidX1 + MidX2) * 0.5f;
            float finC = (FinishButton.X1 + FinishButton.X2) * 0.5f;
            if (Math.Abs(midC - finC) > 6f)
                errs.Add("Finish 没在中栏居中（中 " + midC + " vs Finish " + finC + "）");

            
            for (int i = 0; i < VoteUiData.CourtSeats; i++)
            {
                VotePanelV2Plan.Box d = CourtDot(i);
                if (d.X1 < RightTopPanel.X1 || d.X2 > RightTopPanel.X2
                    || d.Y1 < RightTopPanel.Y1 || d.Y2 > RightTopPanel.Y2)
                    errs.Add("法院点 " + i + " 掉出右栏上块");
            }
            
            if (CourtDotCount() != VoteUiData.CourtSeats) errs.Add("法院点数=" + CourtDotCount());

            
            
            {
                VotePanelV2Plan.Box d0 = CourtDot(0), d1 = CourtDot(1);
                if (Math.Abs(d0.W - 2f * CourtDotR) > 0.01f || Math.Abs(d0.W - 36f) > 0.01f)
                    errs.Add("法院点的直径不是 36（实际 " + d0.W + "，R=" + CourtDotR + "）");
                float stepX = Math.Abs(CourtDotCenter(1)[0] - CourtDotCenter(0)[0]);
                float stepY = Math.Abs(CourtDotCenter(5)[1] - CourtDotCenter(0)[1]);
                if (Math.Abs(stepX - 44f) > 0.01f) errs.Add("法院点中心距不是 44（实际 " + stepX + "）");
                if (Math.Abs(stepY - 43f) > 0.01f) errs.Add("法院点行距不是 43（实际 " + stepY + "）");
                
                float ratio = d0.W / stepX;
                if (ratio < 0.75f || ratio > 0.90f)
                    errs.Add("法院点径/距 = " + ratio.ToString("0.00") + "（原版 0.82，应 0.75..0.90）");
                
                float span = 4f * CourtDotStep + 2f * CourtDotR;
                if (span > RightX2 - RightX1)
                    errs.Add("法院点阵（" + span + "）宽过右栏（" + (RightX2 - RightX1) + "）");
                if (CourtDot(0).X1 < RightX1 || CourtDot(4).X2 > RightX2)
                    errs.Add("法院上排点掉出右栏");
                if (CourtDot(5).X1 < RightX1 || CourtDot(9).X2 > RightX2)
                    errs.Add("法院中排点掉出右栏");
                
                if (!(CourtDot(10).Y2 <= RightCaption.Y1))
                    errs.Add("法院点阵末排（底 " + CourtDot(10).Y2 + "）压到右栏说明盒（顶 "
                        + RightCaption.Y1 + "）");
                
                if (!(CourtDot(10).Y2 <= CourtGridTop))
                    errs.Add("法院点阵末排压到法院 2×2 网格（末排底 " + CourtDot(10).Y2
                        + " vs 网格顶 " + CourtGridTop + "）");
                
                if (!(RightHeader.Y2 <= CourtDot(0).Y1))
                    errs.Add("法院点阵首排（顶 " + CourtDot(0).Y1 + "）压到栏头块（底 "
                        + RightHeader.Y2 + "）");
            }

            
            if (VotePanelV2Plan.PartyCodesNames.GetLength(0) != PartyRowCount)
                errs.Add("党团行数=" + VotePanelV2Plan.PartyCodesNames.GetLength(0));

            
            int[] usp = PartyCellIndices(VoteBribePlan.GroupUsp);
            int[] pfjp = PartyCellIndices(VoteBribePlan.GroupPfjp);
            int[] nfp = PartyCellIndices(VoteBribePlan.GroupNfp);
            int[] ind = PartyCellIndices(VoteBribePlan.GroupInd);
            if (usp.Length != 4) errs.Add("USP 派系数=" + usp.Length + "（应为 4）");
            if (pfjp.Length != 4) errs.Add("PFJP 派系数=" + pfjp.Length + "（应为 4）");
            if (nfp.Length != 2) errs.Add("NFP 派系数=" + nfp.Length + "（应为 2）");
            if (ind.Length != 1) errs.Add("IND 派系数=" + ind.Length + "（应为 1）");
            
            bool hasUnattached = false;
            for (int i = 0; i < usp.Length; i++)
                if (string.Equals(VoteUiData.Cells[usp[i]].Id, "USP-U", StringComparison.Ordinal)) hasUnattached = true;
            if (!hasUnattached) errs.Add("USP 的派系里没有 USP-U（该由 PartyCellIndices 给出）");

            
            if (Tiers().Length != 3 || Tiers()[0] != 1 || Tiers()[1] != 2 || Tiers()[2] != 4)
                errs.Add("三档不是 1/2/4");

            
            
            
            
            
            {
                
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = TierBlock(i), fr = TierCardFrameBox(i), bd = TierCardBadgeBox(i);
                    if (fr.X1 <= b.X1 || fr.X2 >= b.X2 || fr.Y1 <= b.Y1 || fr.Y2 >= b.Y2)
                        errs.Add("第 " + i + " 张卡的细金内框没缩在卡内（框 " + fr.X1 + ".." + fr.X2
                            + " vs 卡 " + b.X1 + ".." + b.X2 + "）");
                    if (bd.X1 < fr.X1 || bd.X2 > fr.X2 || bd.Y1 < fr.Y1 || bd.Y2 > fr.Y2)
                        errs.Add("第 " + i + " 张卡的选中角标掉出细金内框");
                    if (bd.W < TierCardBadgeSide - 0.01f || bd.H < TierCardBadgeSide - 0.01f)
                        errs.Add("第 " + i + " 张卡的选中角标不是 " + TierCardBadgeSide + "×" + TierCardBadgeSide);
                    
                    VotePanelV2Plan.Box ic = TierIconBox(i), gn = TierGainText(i);
                    for (int k = 0; k < TierTickCount; k++)
                    {
                        VotePanelV2Plan.Box tk = TierTickBox(i, k);
                        if (tk.W < TierTickW - 0.01f || tk.H < TierTickH - 0.01f)
                            errs.Add("第 " + i + " 张卡第 " + k + " 条刻线不是 " + TierTickW + "×" + TierTickH);
                        if (tk.X1 < ic.X2 - 0.01f && tk.X2 > ic.X1 + 0.01f && tk.Y1 < ic.Y2 && tk.Y2 > ic.Y1)
                            errs.Add("第 " + i + " 张卡第 " + k + " 条刻线压在档位图标上");
                        if (tk.X2 > gn.X1 + 0.01f)
                            errs.Add("第 " + i + " 张卡第 " + k + " 条刻线压到头行短标签（刻线右沿 " + tk.X2
                                + " vs 标签左沿 " + gn.X1 + "）");
                        if (tk.Y1 < b.Y1 || tk.Y2 > b.Y2)
                            errs.Add("第 " + i + " 张卡第 " + k + " 条刻线掉出卡");
                        
                        if (k > 0 && VotePanelV2Plan.Overlaps(TierTickBox(i, k - 1), tk))
                            errs.Add("第 " + i + " 张卡第 " + k + " 条刻线与前一条重叠");
                    }
                    if (gn.Y1 < b.Y1 || gn.Y2 > b.Y2 || gn.X2 > b.X2 - 1f)
                        errs.Add("第 " + i + " 张卡的头行短标签掉出卡/贴边");
                    if (VotePanelV2Plan.Overlaps(gn, TierPayText(i)))
                        errs.Add("第 " + i + " 张卡的头行短标签压住主文案");
                    if (VotePanelV2Plan.Overlaps(gn, TierChooseButton(i)))
                        errs.Add("第 " + i + " 张卡的头行短标签压住操作键");
                    
                    int lit = TierTicksLit(i);
                    if (lit != i + 1 || lit < 1 || lit > TierTickCount)
                        errs.Add("第 " + i + " 张卡亮的刻线数 = " + lit + "（应 " + (i + 1) + "，上限 " + TierTickCount + "）");
                }
                
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box gn = TierGainText(i), pay = TierPayText(i), cb = TierChooseButton(i);
                    if (!(gn.Y2 <= pay.Y1)) errs.Add("第 " + i + " 张卡的头行压在主文案上");
                    if (!(pay.Y2 <= cb.Y1)) errs.Add("第 " + i + " 张卡的主文案压在操作键上");
                }
                
                
                
                
                
                
                
                
                {
                    float matBottom = AttitudeAreaBottom;
                    float gapToMatrix = TierBlock(0).Y1 - matBottom;
                    if (gapToMatrix < 0f)
                        errs.Add("三档卡压到 2×2 态度矩阵（卡顶 " + TierBlock(0).Y1
                            + " < 矩阵底 " + matBottom + "）");
                    if (gapToMatrix > 16.01f)
                        errs.Add("三档卡离 2×2 矩阵太远（中间空着 " + gapToMatrix + " px · 2.17.75 起应 = 16）");
                    if (Math.Abs(gapToMatrix - 16f) > 0.01f)
                        errs.Add("矩阵底 → 卡顶 的缝不是 16（实测 " + gapToMatrix
                            + "）—— 2.17.75：框整体下移 12（4 → 16）");
                    if (Math.Abs(TierBlock(0).Y1 - TierArea.Y1) > 0.01f)
                        errs.Add("三档卡顶没落到三档区顶 " + TierArea.Y1 + "（实测 " + TierBlock(0).Y1
                            + "）—— 2.17.69 起卡顶 = 三档区顶（2.17.75：框顶 = 632）");
                    float up = TierBlock(0).Y1 - TierArea.Y1;
                    if (!(up < 1f))
                        errs.Add("三档卡上方还留着 " + up + " px 的空带（横幅已删 ⇒ 不许留空高）");
                }
                
                if (TierHeadLabel(1) != L10n.T("耗 1 · 态度 +1", "Costs 1 · Attitude +1")
                    || TierHeadLabel(4) != L10n.T("耗 4 · 态度 +4", "Costs 4 · Attitude +4"))
                    errs.Add("头行短标签不是「耗 N · 态度 +N」（实测「" + TierHeadLabel(1) + "」/「"
                        + TierHeadLabel(4) + "」）");
                if (TierPaidLabel(2) != L10n.T("已付 2 财富", "Paid 2 wealth"))
                    errs.Add("已付短标签不是「已付 2 财富」（实测「" + TierPaidLabel(2) + "」）");
                string fin = FinishText;
                if (fin != L10n.T("完成", "Finish"))
                    errs.Add("底部按钮文案不是「完成」（实测「" + fin + "」）");
                
                {
                    VotePanelV2Plan.Box ring = CourtChiefRingBox();
                    float[] c = CourtDotCenter(ChiefJusticeDotIndex);
                    if (Math.Abs((ring.X1 + ring.X2) * 0.5f - c[0]) > 0.01f
                        || Math.Abs((ring.Y1 + ring.Y2) * 0.5f - c[1]) > 0.01f)
                        errs.Add("首席大法官标识的金环没和第 " + ChiefJusticeDotIndex + " 个点同心");
                    if (!(ring.W > CourtDotR * 2f))
                        errs.Add("首席大法官的金环没包住那个点（环边 " + ring.W + " vs 点径 " + (CourtDotR * 2f) + "）");
                    if (ring.X1 < RightTopPanel.X1 || ring.X2 > RightTopPanel.X2
                        || ring.Y1 < RightTopPanel.Y1 || ring.Y2 > RightTopPanel.Y2)
                        errs.Add("首席大法官的金环掉出右栏上块");
                }
                
                {
                    float dotBottom = CourtDot(ChiefJusticeDotIndex).Y2;
                    if (CourtRulerY < dotBottom + 8f)
                        errs.Add("标尺基线 y=" + CourtRulerY + " 离点阵末排底 " + dotBottom + " 太近（要 ≥ +8）");
                    if (!(CourtRulerBaseBox().Y2 <= RightTopPanel.Y2))
                        errs.Add("标尺基线掉出右栏上块");
                    if (CourtRulerX1 < RightX1 || CourtRulerX2 > RightX2)
                        errs.Add("标尺左右沿掉出右栏");
                    int n = CourtRulerTickCount();
                    if (n != VoteUiData.CourtSeats + 1)
                        errs.Add("标尺刻度数 = " + n + "（应 = 席位 + 1 = " + (VoteUiData.CourtSeats + 1) + "）");
                    if (CourtRulerThresholdTick() != VoteUiData.CourtThreshold)
                        errs.Add("标尺上的门槛刻度不是第 " + VoteUiData.CourtThreshold + " 根");
                    VotePanelV2Plan.Box th = CourtRulerTickBox(CourtRulerThresholdTick());
                    VotePanelV2Plan.Box nm = CourtRulerTickBox(0);
                    if (!(th.H > nm.H))
                        errs.Add("门槛刻度不比普通刻度长（" + th.H + " vs " + nm.H + "）");
                    if (th.Y1 < CourtRulerY - 0.01f || nm.Y1 < CourtRulerY - 0.01f)
                        errs.Add("刻度没从基线向下画");
                    VotePanelV2Plan.Box ptr = CourtRulerPointerBox(), num = CourtRulerNumberBox();
                    if (Math.Abs((ptr.X1 + ptr.X2) * 0.5f - CourtRulerTickX(CourtRulerThresholdTick())) > 0.01f
                        || Math.Abs((num.X1 + num.X2) * 0.5f - CourtRulerTickX(CourtRulerThresholdTick())) > 0.01f)
                        errs.Add("门槛指针/数字没对齐门槛刻度");
                    for (int i = 0; i < VoteUiData.CourtSeats; i++)
                    {
                        if (VotePanelV2Plan.Overlaps(ptr, CourtDot(i)) || VotePanelV2Plan.Overlaps(num, CourtDot(i)))
                        {
                            errs.Add("标尺的指针/数字压到第 " + i + " 个席位点");
                            break;
                        }
                    }
                    if (num.Y2 > RightTopPanel.Y2)
                        errs.Add("门槛数字盒掉出右栏上块（底 " + num.Y2 + " > " + RightTopPanel.Y2 + "）");
                    if (num.Y2 > CourtGridTop)
                        errs.Add("门槛数字盒压到法院 2×2 网格（底 " + num.Y2 + " > " + CourtGridTop + "）");
                }
                
                if (VotePanelV2Plan.BlocVoteText(0, 3) != L10n.T("3 票", "3 votes")
                    || VotePanelV2Plan.BlocVoteText(0, null) != L10n.T("? 票", "? votes"))
                    errs.Add("档案行票数字面不对（" + VotePanelV2Plan.BlocVoteText(0, 3) + " / "
                        + VotePanelV2Plan.BlocVoteText(0, null) + "）");
            }

            return errs;
        }

        internal static int CourtDotCount()
        {
            return VoteUiData.CourtSeats;
        }

        



        private static void SealTapeCheck(List<string> errs, SealTapeSpec[] tapes,
            VotePanelV2Plan.Box col, string label, int expectCount)
        {
            if (tapes == null) { errs.Add(label + "：封带表是 null"); return; }
            if (tapes.Length != expectCount)
                errs.Add(label + "：封带 **" + tapes.Length + " 条** ≠ 设计稿的 " + expectCount + " 条"
                    + "（2.17.27 只有 1 条 ⇒ 人类看到的「左边封条就一个」）");
            for (int i = 0; i < tapes.Length; i++)
            {
                for (int j = i + 1; j < tapes.Length; j++)
                {
                    if (Math.Abs(tapes[i].AngleDeg - tapes[j].AngleDeg) < 3f)
                        errs.Add(label + "：第 " + i + "/" + j + " 条角度一样（" + tapes[i].AngleDeg
                            + "°）—— 设计稿是角度各异");
                    if (Math.Abs(tapes[i].Thickness - tapes[j].Thickness) < 1f)
                        errs.Add(label + "：第 " + i + "/" + j + " 条粗细一样（" + tapes[i].Thickness
                            + "）—— 设计稿是粗细不一");
                }
                VotePanelV2Plan.Box a = SealTapeRotatedAabb(tapes[i], col);
                if (a.W < 40f || a.H < 40f)
                    errs.Add(label + "：第 " + i + " 条封带太短/太细（AABB " + a.W.ToString("0.#")
                        + "×" + a.H.ToString("0.#") + "）");
                if (a.X1 < col.X1 - 0.5f || a.X2 > col.X2 + 0.5f
                    || a.Y1 < col.Y1 - 0.5f || a.Y2 > col.Y2 + 0.5f)
                    errs.Add(label + "：第 " + i + " 条封带跑出列框（" + a.X1.ToString("0.#") + ".."
                        + a.X2.ToString("0.#") + " × " + a.Y1.ToString("0.#") + ".." + a.Y2.ToString("0.#")
                        + " vs 列 " + col.X1.ToString("0.#") + ".." + col.X2.ToString("0.#") + " × "
                        + col.Y1.ToString("0.#") + ".." + col.Y2.ToString("0.#") + "）");
                
                
                
                if (!SealTapeSpansColumn(tapes[i], col, SealTapeSpanToEdge))
                    errs.Add(label + "：第 " + i + " 条封带**没跨满框沿**（AABB " + a.X1.ToString("0.#") + ".."
                        + a.X2.ToString("0.#") + " × " + a.Y1.ToString("0.#") + ".." + a.Y2.ToString("0.#")
                        + " vs 列 " + col.X1.ToString("0.#") + ".." + col.X2.ToString("0.#") + " × "
                        + col.Y1.ToString("0.#") + ".." + col.Y2.ToString("0.#")
                        + " ⇒ 带子只在列中间断，没延长到框沿）");
            }
        }

        
        private static void SealDangerCheck(List<string> errs, VotePanelV2Plan.Box col, string label)
        {
            VotePanelV2Plan.Box top = SealDangerTop(col);
            VotePanelV2Plan.Box bot = SealDangerBottom(col);
            if (top.X1 > col.X1 + 0.01f || top.X2 < col.X2 - 0.01f)
                errs.Add(label + "：上面那条 DANGER 没到框沿（" + top.X1.ToString("0.#") + ".."
                    + top.X2.ToString("0.#") + " vs 列 " + col.X1.ToString("0.#") + ".."
                    + col.X2.ToString("0.#") + "）");
            if (bot.X1 > col.X1 + 0.01f || bot.X2 < col.X2 - 0.01f)
                errs.Add(label + "：下面那条 DANGER 没到框沿（" + bot.X1.ToString("0.#") + ".."
                    + bot.X2.ToString("0.#") + " vs 列 " + col.X1.ToString("0.#") + ".."
                    + col.X2.ToString("0.#") + "）");
            if (!(top.Y2 <= bot.Y1))
                errs.Add(label + "：上下两条 DANGER 重叠（上底 " + top.Y2 + " ≥ 下顶 " + bot.Y1 + "）");
            if (top.Y1 < col.Y1 - 0.01f || bot.Y2 > col.Y2 + 0.01f)
                errs.Add(label + "：DANGER 带掉出列框");
        }

        
        private static bool Contains(VotePanelV2Plan.Box outer, VotePanelV2Plan.Box inner)
        {
            return inner.X1 >= outer.X1 - 0.01f && inner.X2 <= outer.X2 + 0.01f
                && inner.Y1 >= outer.Y1 - 0.01f && inner.Y2 <= outer.Y2 + 0.01f;
        }

        private static bool Overlaps(VotePanelV2Plan.Box a, VotePanelV2Plan.Box b)
        {
            return a.X1 < b.X2 - 1f && b.X1 < a.X2 - 1f && a.Y1 < b.Y2 - 1f && b.Y1 < a.Y2 - 1f;
        }
    }
}
