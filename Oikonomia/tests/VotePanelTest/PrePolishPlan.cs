using System;

namespace VotePanelTest
{
    















    internal static class PrePolishPlan
    {
        
        internal const float TitleFontSize = 40f;
        internal const float HeaderFontSize = 28f;
        internal const float CaptionFontSize = 20f;
        internal const float BarLabelFontSize = 24f;
        internal const float PartyNameFontSize = 24f;
        internal const float BlocTitleFontSize = 24f;
        internal const float AttitudeLeftFontSize = 22f;
        internal const float AttitudeTailFontSize = 18f;
        internal const float AttitudeBadgeFontSize = 20f;
        internal const float TierPayFontSize = 26f;
        internal const float TierGainFontSize = 24f;
        internal const float TierChooseFontSize = 22f;
        internal const float SealTextFontSize = 22f;

        
        internal const bool FrameInnerLine = false;
        internal const float FrameInnerInset = 0f;
        internal const bool FrameGoldCorners = false;
        internal const float FrameCornerLen = 0f;
        internal const bool PanelDoubleBorder = false;
        internal const float PanelBorderThickness = 0f;
        internal const float PanelInnerInset = 0f;
        internal const bool TitleBarRule = false;
        internal const bool HeaderBackdrop = false;
        internal const float HeaderBackdropH = 0f;
        internal const bool TitleOrnaments = false;
        internal const float TitleOrnamentLineLen = 0f;
        internal const bool HeaderRules = false;
        internal const float HeaderRuleGoldLen = 0f;
        internal const bool TierAreaCorners = false;
        internal const float TierAreaCornerLen = 0f;
        internal const bool PartyColorBar = false;
        internal const float PartyColorBarW = 0f;
        internal const bool PartyNameCentered = false;
        internal const float PartyNameTopOffset = 10f;
        internal const float PartyNameBottomOffset = 52f;
        internal const bool SealPlateBorder = false;
        internal const float SealPlateBorderW = 0f;
        internal const float SealPlateH = 52f;
        internal const float SealPlatePadX = 30f;
        internal const bool BarBorders = false;
        internal const float BarBorderThickness = 0f;
        internal const bool BarCells = false;
        internal const int ParliamentBarCells = 0;
        internal const int CourtBarCells = 0;
        internal const bool TitleShadow = false;
        internal const float TitleShadowOffset = 0f;

        
        internal const float PanelR = 12f / 255f, PanelG = 28f / 255f, PanelB = 34f / 255f;
        internal const float LineR = 106f / 255f, LineG = 191f / 255f, LineB = 190f / 255f;
        internal const float LineDimR = 60f / 255f, LineDimG = 110f / 255f, LineDimB = 110f / 255f;
        internal const float TextR = 233f / 255f, TextG = 227f / 255f, TextB = 210f / 255f;
        internal const float TextDimR = 128f / 255f, TextDimG = 158f / 255f, TextDimB = 154f / 255f;
        internal const float GoldR = 220f / 255f, GoldG = 218f / 255f, GoldB = 80f / 255f;
        internal const float GreenR = 123f / 255f, GreenG = 224f / 255f, GreenB = 139f / 255f;
        internal const float CellEmptyR = 40f / 255f, CellEmptyG = 56f / 255f, CellEmptyB = 62f / 255f;
        internal const float RowTintR = 1f, RowTintG = 1f, RowTintB = 1f;
        internal const float PanelTintR = 1f, PanelTintG = 1f, PanelTintB = 1f;
        internal const float Party0R = 68f / 255f, Party0G = 63f / 255f, Party0B = 118f / 255f;
        internal const float Party1R = 227f / 255f, Party1G = 193f / 255f, Party1B = 87f / 255f;
        internal const float Party2R = 27f / 255f, Party2G = 44f / 255f, Party2B = 144f / 255f;
        internal const float Party3R = 145f / 255f, Party3G = 185f / 255f, Party3B = 199f / 255f;

        internal static Oikonomia.VotePanelV2Plan.Box PartyNameBox(int i)
        {
            Oikonomia.VotePanelV2Plan.Box r = Oikonomia.VotePanelSelfPlan.PartyRow(i);
            return new Oikonomia.VotePanelV2Plan.Box(r.X1 + 92f, r.Y1 + PartyNameTopOffset,
                r.X2 - 84f, r.Y1 + PartyNameBottomOffset);
        }

        internal static Oikonomia.VotePanelV2Plan.Box SealPlate(Oikonomia.VotePanelV2Plan.Box col)
        {
            float my = (col.Y1 + col.Y2) * 0.5f;
            return new Oikonomia.VotePanelV2Plan.Box(col.X1 + SealPlatePadX, my - SealPlateH * 0.5f,
                col.X2 - SealPlatePadX, my + SealPlateH * 0.5f);
        }
    }
}
