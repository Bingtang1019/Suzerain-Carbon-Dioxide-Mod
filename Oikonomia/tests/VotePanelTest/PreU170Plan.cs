using System;

namespace Oikonomia
{
    































    internal static class PreU170Plan
    {
        
        internal const bool UseCourtPortraits = false;

        
        internal static VotePanelV2Plan.Box CourtCell(int i) { return VotePanelSelfPlan.CourtCell(i); }

        
        
        
        
        internal const float CourtCellNameH = 30f;
        
        internal const float CourtCellGapB = 2f;
        
        internal const float CourtCellVoteH = 24f;
        
        internal const float CourtCellPadX = 8f, CourtCellPadTop = 6f, CourtCellPadBottom = 8f;

        



        internal static VotePanelV2Plan.Box CourtCellPortrait(int i)
        {
            VotePanelV2Plan.Box c = CourtCell(i);
            float w = c.W - 2f * CourtCellPadX;
            float h = c.H - (CourtCellPadTop + CourtCellNameH + CourtCellGapB + CourtCellVoteH + CourtCellPadBottom);
            return new VotePanelV2Plan.Box(c.X1 + CourtCellPadX, c.Y1 + CourtCellPadTop,
                c.X1 + CourtCellPadX + w, c.Y1 + CourtCellPadTop + h);
        }
        
        internal static VotePanelV2Plan.Box CourtCellName(int i)
        {
            VotePanelV2Plan.Box c = CourtCell(i);
            VotePanelV2Plan.Box p = CourtCellPortrait(i);
            return new VotePanelV2Plan.Box(c.X1 + CourtCellPadX, p.Y2 + CourtCellGapB,
                c.X2 - CourtCellPadX, p.Y2 + CourtCellGapB + CourtCellNameH);
        }
        
        internal static VotePanelV2Plan.Box CourtCellVote(int i)
        {
            VotePanelV2Plan.Box c = CourtCell(i);
            return new VotePanelV2Plan.Box(c.X1 + CourtCellPadX,
                c.Y2 - CourtCellPadBottom - CourtCellVoteH, c.X2 - CourtCellPadX, c.Y2 - CourtCellPadBottom);
        }
        
        internal static VotePanelV2Plan.Box CourtCellCrest(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
    }
}
