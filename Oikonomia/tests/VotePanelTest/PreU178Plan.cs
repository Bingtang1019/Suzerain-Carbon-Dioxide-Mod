using System;

namespace Oikonomia
{
    






























    internal static class PreU178Plan
    {
        
        
        
        
        internal const float FlagBigTintR = 1f, FlagBigTintG = 1f, FlagBigTintB = 1f;
        internal static VotePanelV2Plan.Rgb FlagBigTint
        {
            get { return new VotePanelV2Plan.Rgb(FlagBigTintR, FlagBigTintG, FlagBigTintB); }
        }
        
        internal const float FlagVignetteAlpha = 0.40f;
        
        internal static float FlagVignettePeakAlpha
        {
            get { return FlagVignetteAlpha * VoteArt2Plan.CourtPortraitVignetteAlpha; }
        }
        
        internal static float FlagWhiteBandAfterTintMax { get { return 245f * FlagBigTintB; } }
        internal static float FlagWhiteBandAfterTintMin { get { return 245f * FlagBigTintR; } }

        
        
        
        
        internal static VotePanelV2Plan.Rgb CourtPanelFrame { get { return VotePanelV2Plan.Line; } }
        
        internal static VotePanelV2Plan.Rgb CourtPanelFrameInner { get { return VotePanelV2Plan.LineDim; } }
        
        internal static float CourtPanelFrameW { get { return VoteVisualPolish.PanelBorderThickness; } }
        
        internal const float CourtPanelFrameAlphaOuter = 1f;
        
        internal const float CourtPanelFrameAlphaInner = 1f;
        
        internal static bool PanelFrameGold(string panelName) { return false; }

        
        
        
        
        internal const float CourtDealIconSide = 18f;
        
        internal const float CourtDealIconGap = 6f;
        
        internal const float CourtDealFontSize = 18f;
        
        internal const float CourtDealLetterSpacing = 0f;
        
        internal const float CourtDealTextHalfW = 18f;
        
        internal const float CourtDealTextSlack = 8f;
        
        internal static float CourtDealTextShift { get { return (CourtDealIconSide + CourtDealIconGap) * 0.5f; } }
        
        internal static float CourtDealPlanTextW { get { return 2f * CourtDealTextHalfW; } }
        
        internal static float CourtDealGroupW
        {
            get { return CourtDealIconSide + CourtDealIconGap + CourtDealPlanTextW; }
        }
    }
}
