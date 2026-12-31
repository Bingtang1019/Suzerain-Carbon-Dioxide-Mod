using System;

namespace Oikonomia
{
    
























    internal static class PreU171Plan
    {
        
        
        
        
        internal const float CourtGridTop = 582f;
        
        internal const float CourtGridGapX = 8f, CourtGridGapY = 10f;
        
        internal const int CourtGridCols = 2;
        
        internal const float CourtCellPadX = 8f, CourtCellPadTop = 6f, CourtCellPadBottom = 8f;
        




        internal const float CourtPortraitAspect = 352f / 290f;
        internal static float CourtGridX1 { get { return VotePanelSelfPlan.CourtGridX1; } }
        internal static float CourtGridX2 { get { return VotePanelSelfPlan.CourtGridX2; } }
        
        internal static float CourtCellW
        {
            get { return (CourtGridX2 - CourtGridX1 - (CourtGridCols - 1) * CourtGridGapX) / CourtGridCols; }
        }
        
        internal static float CourtCellH
        {
            get
            {
                return (VotePanelSelfPlan.ColumnBottomLineY - CourtGridTop
                    - (CourtGridCols - 1) * CourtGridGapY) / CourtGridCols;
            }
        }
        
        internal static float CourtGridH
        {
            get { return CourtGridCols * CourtCellH + (CourtGridCols - 1) * CourtGridGapY; }
        }
        internal static VotePanelV2Plan.Box CourtCell(int i)
        {
            int col = ((i % CourtGridCols) + CourtGridCols) % CourtGridCols;
            int row = i / CourtGridCols;
            float x1 = CourtGridX1 + col * (CourtCellW + CourtGridGapX);
            float y1 = CourtGridTop + row * (CourtCellH + CourtGridGapY);
            return new VotePanelV2Plan.Box(x1, y1, x1 + CourtCellW, y1 + CourtCellH);
        }
        internal static VotePanelV2Plan.Box CourtGridFrame()
        {
            return new VotePanelV2Plan.Box(CourtGridX1, CourtGridTop, CourtGridX2,
                VotePanelSelfPlan.ColumnBottomLineY);
        }
        
        internal static VotePanelV2Plan.Box CourtCellPortrait(int i)
        {
            VotePanelV2Plan.Box c = CourtCell(i);
            float w = c.W - 2f * CourtCellPadX;
            float h = w / CourtPortraitAspect;
            float areaTop = c.Y1 + CourtCellPadTop;
            float areaBottom = c.Y2 - CourtCellPadBottom;
            float y1 = areaTop + (areaBottom - areaTop - h) * 0.5f;
            return new VotePanelV2Plan.Box(c.X1 + CourtCellPadX, y1, c.X2 - CourtCellPadX, y1 + h);
        }
        
        internal static float CourtCellDeadBand
        {
            get
            {
                return (CourtCellH - CourtCellPadTop - CourtCellPadBottom) - CourtCellPortrait(0).H;
            }
        }

        
        
        
        
        internal static float AmendIconSide { get { return 0f; } }
        
        internal static float AmendSideGlyphSide { get { return 0f; } }
        
        internal static float AmendLetterSpacing { get { return 0f; } }
        
        internal static float AmendDiamondHalf { get { return 0f; } }
        
        internal static float AmendIconInsetX { get { return 0f; } }
        
        internal static float AmendSideGlyphInsetX { get { return 0f; } }
        
        internal static float AmendBorderAlphaNormal { get { return 1f; } }
        
        internal static float AmendBorderAlphaHover { get { return 1f; } }
        
        internal static float AmendDisabledAlpha { get { return 1f; } }
        
        internal static VotePanelV2Plan.Rgb AmendButtonFillNormal { get { return VotePanelSelfPlan.AmendSlotFill; } }
        
        internal static VotePanelV2Plan.Rgb AmendButtonFillHover { get { return VotePanelSelfPlan.AmendSlotFill; } }
        
        internal static bool AmendButtonDefaultEnabled { get { return false; } }
    }
}
