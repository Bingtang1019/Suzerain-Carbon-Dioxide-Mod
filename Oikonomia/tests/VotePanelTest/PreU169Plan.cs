using System;
using System.Globalization;

namespace Oikonomia
{
    

















    internal static class PreU169Plan
    {
        
        internal const bool BannerOn = true;
        internal const float TierBlockTop = 693f, TierBlockBottom = 847f;
        internal const float BannerBoxY1 = 624f, BannerBoxY2 = 689f;

        
        internal const bool TierHeadLabelOn = true;
        internal static string TierHeadLabel(int tier)
        {
            return "耗 " + tier.ToString(CultureInfo.InvariantCulture)
                + " · 态度 +" + tier.ToString(CultureInfo.InvariantCulture);
        }

        
        internal const float BlocIconSide = 26f;

        
        internal const float CourtCellW = 391.389437f, CourtCellH = 108f;
        internal const int CourtGridCols = 1;                 
        internal const float CourtGridTop = 582f, CourtGridBottom = 994f;
        internal static VotePanelV2Plan.Box CourtCell(int i)
        {
            float y = 582f + i * 119f;
            return new VotePanelV2Plan.Box(1502.42368f, y, 1893.81312f, y + 108f);
        }
        internal static VotePanelV2Plan.Box CourtCellPortrait(int i)
        {
            
            VotePanelV2Plan.Box r = CourtCell(i);
            return new VotePanelV2Plan.Box(r.X1 + 12f, r.Y1 + 43f, r.X1 + 34f, r.Y1 + 65f);
        }
        internal static VotePanelV2Plan.Box CourtCellName(int i)
        {
            VotePanelV2Plan.Box r = CourtCell(i);
            return new VotePanelV2Plan.Box(r.X1 + 40f, r.Y1 + 34f, r.X2 - 96f - 14f, r.Y1 + 74f);
        }
        internal static VotePanelV2Plan.Box CourtCellVote(int i)
        {
            VotePanelV2Plan.Box r = CourtCell(i);
            return new VotePanelV2Plan.Box(r.X2 - 96f - 14f, r.Y1 + 34f, r.X2 - 14f, r.Y1 + 74f);
        }
        internal static VotePanelV2Plan.Box CourtGridFrame()
        {
            return new VotePanelV2Plan.Box(1502.42368f, 582f, 1893.81312f, 1047f);   
        }
        internal const bool UseCourtPortraits = false;

        
        internal const float PartyRowGap = 12f;
        internal const float LeftBottomPanelY2 = 994f;
        internal static readonly float PartyRowTop = 553f;
        internal static readonly float PartyRowH = 93.307115f;
        internal static readonly float PartyRowStep = PartyRowH + PartyRowGap;
        internal static VotePanelV2Plan.Box PartyRow(int i)
        {
            float y = PartyRowTop + i * PartyRowStep;
            return new VotePanelV2Plan.Box(18.586187f, y, 445.03540f, y + PartyRowH);
        }
        
        internal static VotePanelV2Plan.Box AmendSlot()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }

        
        internal const float BarHoverScale = 1f;
        internal const bool BarHasTip = false;
        internal const string BarTipPrefix = "";
    }
}
