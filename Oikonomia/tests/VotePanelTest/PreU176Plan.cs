using System;

namespace Oikonomia
{
    

























    internal static class PreU176Plan
    {
        
        
        
        
        internal const float CourtButtonH = 16f;
        
        internal static float CourtButtonGap { get { return 18.954f; } }
        
        internal const float CourtDealIconSide = 12f;
        
        internal const float CourtDealIconGap = 4f;
        
        internal const float CourtDealTextHalfW = 12f;
        
        internal const float CourtDealTextSlack = 6f;
        
        internal const float CourtDealFontSize = 12f;
        
        internal static float CourtDealTextShift { get { return (CourtDealIconSide + CourtDealIconGap) * 0.5f; } }

        
        
        
        
        
        internal static VotePanelV2Plan.Box CourtHoverRingBox(int i)
        {
            return VotePanelSelfPlan.CourtCell(i);
        }
        
        internal static bool CourtHoverRingHugsPortrait(int i) { return false; }
        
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
    }
}
