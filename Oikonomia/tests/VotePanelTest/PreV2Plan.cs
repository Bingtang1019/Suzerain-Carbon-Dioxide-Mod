using System;
using Oikonomia;

namespace VotePanelTest
{
    














    internal static class PreV2Plan
    {
        
        internal const string DecreeNodeName = "Oikonomia Vote Panel (clone)";
        internal const string BallotNodeName = "";                  

        
        internal const bool BallotMirrorEnabled = true;
        internal const bool BallotHidesApprovalColumn = false;

        
        internal const bool BallotWritesTotal = false;
        internal const bool DecreeWritesTotal = false;

        
        internal const string EntryNodeName = "";
        internal const string EntryRowText = "";
        internal const int EntryRowCount = 0;

        
        internal const bool BribeRowsAreTextRows = false;
        internal const bool BribeUsesApprovalCardTemplate = true;
        internal const int BribeRowCount = 0;
        internal const float BribeRowHeight = 60f;                  
        internal const float BribeRowWidth = 60f;

        
        internal static float BribeRowPageRightX() { return 68f; }
        
        internal static float BribeRowPageTopY() { return 279f; }
        
        internal static bool BribeRowsClearSignButton() { return true; }

        
        internal static string BribeRowTitle(string group, int? paidTier) { return "贿赂 · " + group; }

        
        internal static VotePanelPlan.BarModel ParliamentBar(int? yes) { return new VotePanelPlan.BarModel(); }
        internal static VotePanelPlan.BarModel CourtBar(int? court) { return new VotePanelPlan.BarModel(); }
        internal static float BarPixelWidth(int cells) { return 0f; }

        
        internal static VotePanelPlan.EscTarget RouteEsc(bool confirmationShowing, bool ballotShowing, bool decreeShowing)
        {
            if (decreeShowing) return VotePanelPlan.EscTarget.CloseDecreePanel;
            if (ballotShowing) return VotePanelPlan.EscTarget.CloseBallotPanel;
            return VotePanelPlan.EscTarget.Nothing;
        }

        
        internal static VotePanelPlan.BackTarget RouteBackButton(bool isBallotClone)
        {
            return VotePanelPlan.BackTarget.PassThrough;
        }

        
        internal static bool PanelsExclusive(bool decreeShowing, bool ballotShowing) { return true; }

        
        
        internal static bool ClearButtonAction1AfterSetup() { return false; }
        
        internal static bool EnableCloseButton() { return false; }
        
        internal static bool EscChargesMoney() { return true; }
    }
}
