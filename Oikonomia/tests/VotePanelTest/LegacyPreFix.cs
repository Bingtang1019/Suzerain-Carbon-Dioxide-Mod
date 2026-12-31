using System;
using Oikonomia;

namespace VotePanelTest
{
    





    internal static class LegacyPreFix
    {
        
        internal static int[] MirrorCardIndices() { return new int[0]; }
        internal static bool IsMirrorCard(int cardIndex) { return false; }
        internal static string[] MirrorCharNames() { return new string[0]; }
        internal static bool IsMirrorCharName(string n) { return false; }

        
        internal const float MirrorAnchorMinX = 0f;
        internal const float MirrorAnchorMinY = 0f;
        internal const float MirrorAnchorMaxX = 0f;
        internal const float MirrorAnchorMaxY = 0f;
        internal const float MirrorPivotX = 0f;
        internal const float MirrorPivotY = 0f;
        internal const float MirrorPosX = 0f;
        internal const float MirrorPosY = 0f;
        internal const float MirrorSizeX = 0f;
        internal const float MirrorSizeY = 0f;
        internal const int MirrorChildAlignment = 0;

        internal const string MirrorNodeName = "";
        internal const string MirrorContainerName = "";

        
        internal static float MirrorPageLeftX() { return 0f; }
        internal static float MirrorPageRightX() { return 0f; }
        internal static bool MirrorColumnIsCardWidth() { return false; }
        internal static bool MirrorClearsCostText() { return false; }

        
        internal static string TotalLine(int? yes, int? court) { return ""; }
        internal static string ComposeCostText(string original, string line) { return original ?? ""; }

        
        internal static readonly int[] BribeTiers = new int[0];

        
        
        internal static string[] BribeGroupKeys() { return new string[0]; }
        internal static int[] BribeCoveredCards(string g) { return new int[0]; }
        internal static int[] BribeCoveredCells(string g) { return new int[0]; }
        internal static int BribeParliamentBonus(int tier) { return 0; }
        internal static int BribeCourtBlocBonus(int bloc, int tier) { return 0; }
        internal static bool BribeCanPay(string g, int tier, int? paid, int? wealth, out string why)
        { why = "2.17.17 还没有贿赂"; return false; }
        internal static string BribePayLua(string d, string g, int tier) { return ""; }
        internal static string BribeDialogTitle(string g) { return ""; }
        internal static string BribeTooltip(string g) { return ""; }
        internal static string BribeTierButtonText(string g, int tier) { return ""; }

        
        internal static string CourtYesVar(string decreeName) { return ""; }

        
        internal static VotePanelPlan.MirrorPassPlan PlanMirrorPass(VotePanelPlan.ApprovalCardState[] cards)
        {
            return new VotePanelPlan.MirrorPassPlan { Evict = new int[0], Move = new int[0] };
        }

        
        internal const string DecreeNodeName = "";
        internal const string BallotNodeName = "";
        internal const bool BallotMirrorEnabled = true;
        internal const bool BallotHidesApprovalColumn = false;
        internal const bool BallotWritesTotal = false;
        internal const bool DecreeWritesTotal = false;
        internal const string EntryNodeName = "";
        internal const string EntryRowText = "";
        internal const int EntryRowCount = 0;
        internal const bool BribeRowsAreTextRows = false;
        internal const bool BribeUsesApprovalCardTemplate = false;
        internal const int BribeRowCount = 0;
        internal const float BribeRowHeight = 0f;
        internal const float BribeRowWidth = 0f;
        internal static float BribeRowPageRightX() { return 0f; }
        internal static float BribeRowPageTopY() { return 0f; }
        internal static bool BribeRowsClearSignButton() { return false; }
        internal static string BribeRowTitle(string g, int? paidTier) { return ""; }
        internal static VotePanelPlan.BarModel ParliamentBar(int? yes) { return new VotePanelPlan.BarModel(); }
        internal static VotePanelPlan.BarModel CourtBar(int? court) { return new VotePanelPlan.BarModel(); }
        internal static float BarPixelWidth(int cells) { return 0f; }
        internal static VotePanelPlan.EscTarget RouteEsc(bool a, bool b, bool c)
        {
            return VotePanelPlan.EscTarget.Nothing;
        }
        internal static VotePanelPlan.BackTarget RouteBackButton(bool isBallotClone)
        {
            return VotePanelPlan.BackTarget.PassThrough;
        }
        internal static bool PanelsExclusive(bool a, bool b) { return true; }
        internal static bool ClearButtonAction1AfterSetup() { return false; }
        internal static bool EnableCloseButton() { return false; }
        internal static bool EscChargesMoney() { return true; }
    }
}
