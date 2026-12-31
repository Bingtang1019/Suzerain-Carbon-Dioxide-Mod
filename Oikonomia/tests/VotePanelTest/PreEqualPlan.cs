using System;
using Oikonomia;

namespace VotePanelTest
{
    












    internal static class PreEqualPlan
    {
        
        internal static VotePanelV2Plan.Box BarCell(VotePanelV2Plan.Box bar, int cells, int i)
        {
            if (cells <= 0 || i < 0 || i >= cells)
                return new VotePanelV2Plan.Box(bar.X1, bar.Y1, bar.X1, bar.Y1);
            float pad = VoteVisualPolish.BarCellPad;
            float innerW = bar.W - pad * 2f;
            float cw = innerW / cells;
            float gap = Math.Min(VoteVisualPolish.BarCellGapMax,
                Math.Max(VoteVisualPolish.BarCellGapMin, cw * 0.08f));
            float x1 = bar.X1 + pad + i * cw + gap * 0.5f;
            float x2 = bar.X1 + pad + (i + 1) * cw - gap * 0.5f;
            float y1 = bar.Y1 + VoteVisualPolish.BarCellPadY;
            float y2 = bar.Y2 - VoteVisualPolish.BarCellPadY;
            return new VotePanelV2Plan.Box(x1, y1, x2, y2);
        }

        
        internal static int PixelLeft(VotePanelV2Plan.Box b, float scale)
        {
            return (int)Math.Round(b.X1 * scale);
        }

        internal static int PixelRight(VotePanelV2Plan.Box b, float scale)
        {
            return (int)Math.Round(b.X2 * scale);
        }

        internal static int PixelWidth(VotePanelV2Plan.Box b, float scale)
        {
            return PixelRight(b, scale) - PixelLeft(b, scale);
        }

        
        internal static float ThresholdX(VotePanelV2Plan.Box bar, float fraction)
        {
            return bar.X1 + bar.W * fraction;
        }
    }
}
