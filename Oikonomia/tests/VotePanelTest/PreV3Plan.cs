using System;
using Oikonomia;

namespace VotePanelTest
{
    
















    internal static class PreV3Plan
    {
        
        internal static VotePanelPlan.CloseButtonWire PlanCloseButtonWire(int persistentCount)
        {
            return persistentCount == 0
                ? VotePanelPlan.CloseButtonWire.AddOnly
                : VotePanelPlan.CloseButtonWire.Skip;          
        }

        internal static bool CloseButtonAlwaysWired(int persistentCount) { return persistentCount == 0; }

        
        internal static string BallotTitle(string vanillaTitle) { return (vanillaTitle ?? "").Trim(); }

        
        internal static string BallotStatusText(int? yes, int? court, int? wealth, int bribedGroups) { return ""; }

        
        internal static string WealthLine(int? wealth) { return ""; }
        internal static bool BallotCostTextShowsWealth() { return false; }
        internal static bool BallotCostTextShowsTotal() { return true; }

        
        internal const bool BallotHidesStateInfo = false;

        
        internal static string ParliamentBarLabel(int? yes) { return ""; }
        internal static string CourtBarLabel(int? court) { return ""; }
        internal const float BarLabelHeight = 0f;
        internal static float BarLabelTopY(int line) { return 0f; }
        internal static float BarTopY(int line) { return line * (VotePanelPlan.BarHeight + VotePanelPlan.BarLineGap); }

        
        internal static float BarStackHeight()
        {
            return 2f * VotePanelPlan.BarHeight + VotePanelPlan.BarLineGap;
        }

        
        internal const string CloseButtonNodeName = "";
        internal const string InfoButtonNodeName = "";
        internal const string CloseGlyph = "";
        internal const string InfoGlyph = "";
        internal static bool TopButtonsDoNotOverlap() { return false; }
        internal static bool TopButtonsInsidePage() { return false; }

        
        internal static VotePanelPlan.BarModel SupportBar(int? paidTier) { return new VotePanelPlan.BarModel(); }
        internal static float SupportBarWidth() { return 0f; }
        internal static float RowTitleWidth() { return VotePanelPlan.RowWidth - 2f * VotePanelPlan.RowTitlePadX; }
        internal static float RowSupportBarLeftX() { return 0f; }
        internal static bool SupportBarFitsRow() { return false; }

        
        
        internal static bool BarCellIsThreshold(VotePanelPlan.BarModel m, int i)
        {
            return m.Threshold > 0 && i == m.Threshold - 1;
        }

        
        internal const string InfoDialogTitleText = "";
        internal static string InfoDialogSubtitle(string decreeName) { return ""; }
        internal static bool InfoDialogHidesExtraButtons() { return false; }
    }
}
