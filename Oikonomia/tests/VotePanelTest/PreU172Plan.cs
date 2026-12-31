using System;

namespace Oikonomia
{
    


















    internal static class PreU172Plan
    {
        
        internal const float CourtPortraitAspect = 352f / 290f;

        internal static float CourtGridX1 { get { return VotePanelSelfPlan.CourtGridX1; } }
        internal static float CourtGridX2 { get { return VotePanelSelfPlan.CourtGridX2; } }
        
        internal const int CourtGridCols = 2;
        
        internal const float CourtGridGapX = 8f, CourtGridGapY = 10f;
        
        internal const float CourtCellPadX = 8f, CourtCellPadTop = 6f, CourtCellPadBottom = 8f;

        
        internal static float CourtCellW
        {
            get { return (CourtGridX2 - CourtGridX1 - (CourtGridCols - 1) * CourtGridGapX) / CourtGridCols; }
        }
        
        internal static float CourtPortraitW { get { return CourtCellW - 2f * CourtCellPadX; } }
        
        internal static float CourtPortraitH { get { return CourtPortraitW / CourtPortraitAspect; } }
        
        internal static float CourtCellH
        {
            get { return CourtPortraitH + CourtCellPadTop + CourtCellPadBottom; }
        }
        
        internal static float CourtGridH
        {
            get { return CourtGridCols * CourtCellH + (CourtGridCols - 1) * CourtGridGapY; }
        }
        
        internal static float CourtGridTop { get { return VotePanelSelfPlan.ColumnBottomLineY - CourtGridH; } }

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
        
        internal static VotePanelV2Plan.Box CourtCellCrest(int i)
        {
            VotePanelV2Plan.Box p = CourtCellPortrait(i);
            float inset = VotePanelSelfPlan.CourtCrestInset;
            float side = VotePanelSelfPlan.CourtCrestSide;
            return new VotePanelV2Plan.Box(p.X1 + inset, p.Y1 + inset,
                p.X1 + inset + side, p.Y1 + inset + side);
        }
    }
}
