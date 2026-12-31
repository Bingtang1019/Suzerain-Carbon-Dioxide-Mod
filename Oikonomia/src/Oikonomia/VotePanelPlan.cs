using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    
















    internal static class VotePanelPlan
    {
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float MirrorAnchorMinX = 1f;
        internal const float MirrorAnchorMinY = 0f;
        internal const float MirrorAnchorMaxX = 1f;
        internal const float MirrorAnchorMaxY = 1f;
        internal const float MirrorPivotX = 0f;
        internal const float MirrorPivotY = 0.5f;
        internal const float MirrorPosX = -8f;
        internal const float MirrorPosY = 0f;
        internal const float MirrorSizeX = 100f;   
        internal const float MirrorSizeY = 200f;

        
        internal const int MirrorChildAlignment = 3;

        internal const string MirrorNodeName = "Approvals Panel (mirror)";
        internal const string MirrorContainerName = "Container";
        internal const string TemplateCardName = "Template Decree Approval";

        
        
        
        
        internal const float PageWidth = 702f;
        

        internal const float PageHeight = 667f;
        internal const float CardWidth = 100f;
        internal const float CostTextRightEdgeX = 692f;

        
        internal static float MirrorPageLeftX() { return PageWidth + MirrorPosX; }

        
        internal static float MirrorPageRightX() { return MirrorPageLeftX() + MirrorSizeX; }

        
        internal static bool MirrorColumnIsCardWidth()
        {
            return System.Math.Abs(MirrorSizeX - CardWidth) < 0.01f;
        }

        
        internal static bool MirrorClearsCostText() { return MirrorPageLeftX() > CostTextRightEdgeX; }

        
        internal static int[] MirrorCardIndices()
        {
            var l = new List<int>();
            for (int i = 0; i < VoteUiData.Cards.Length; i++)
                if (VoteUiData.Cards[i].IsCourt) l.Add(i);
            return l.ToArray();
        }

        
        internal static bool IsMirrorCard(int cardIndex)
        {
            return cardIndex >= 0 && cardIndex < VoteUiData.Cards.Length && VoteUiData.Cards[cardIndex].IsCourt;
        }

        
        internal static string[] MirrorCharNames()
        {
            var idx = MirrorCardIndices();
            var outp = new string[idx.Length];
            for (int k = 0; k < idx.Length; k++) outp[k] = VoteUiData.ApprovalCharName(idx[k]);
            return outp;
        }

        
        internal static bool IsMirrorCharName(string charEntityName)
        {
            if (string.IsNullOrEmpty(charEntityName)) return false;
            var names = MirrorCharNames();
            for (int k = 0; k < names.Length; k++)
                if (string.Equals(names[k], charEntityName, System.StringComparison.Ordinal)) return true;
            return false;
        }

        
        
        
        
        
        


        internal static string CostLineHead { get { return L10n.T("议会 ", "Parliament "); } }

        




        internal static string CourtYesVar(string decreeName)
        {
            return "BaseGame.OI_CourtYes_" + VoteUiData.ShortDecree(decreeName);
        }

        




        internal static string TotalLine(int? yes, int? court)
        {
            return CostLineHead + (yes.HasValue ? yes.Value.ToString(CultureInfo.InvariantCulture) : "?")
                 + "/" + VoteModelPlan.ParliamentSeats
                 + L10n.T(" · 门槛 ", " · Threshold ") + VoteModelPlan.ParliamentThreshold
                 + L10n.T(" · 法院 ", " · Court ") + (court.HasValue ? court.Value.ToString(CultureInfo.InvariantCulture) : "?")
                 + "/" + VoteUiData.CourtSeats
                 + L10n.T("（门槛 ", " (Threshold ") + VoteUiData.CourtThreshold + L10n.T("）", ")");
        }

        



        internal static string ComposeCostText(string original, string voteLine)
        {
            string keep = original ?? "";
            int cut = keep.IndexOf(CostLineHead, System.StringComparison.Ordinal);
            if (cut >= 0) keep = keep.Substring(0, cut);
            keep = keep.TrimEnd('\n', '\r', ' ');
            if (keep.Length == 0) return voteLine ?? "";
            return keep + "\n" + (voteLine ?? "");
        }

        
        
        
        
        internal static readonly int[] BribeTiers = new int[] { 1, 2, 4 };

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal struct ApprovalCardState
        {
            
            internal bool Alive;
            
            internal bool Judge;
            
            internal bool InMirror;
        }

        
        internal sealed class MirrorPassPlan
        {
            
            internal int[] Evict = new int[0];
            
            internal int[] Move = new int[0];
        }

        














        internal static MirrorPassPlan PlanMirrorPass(ApprovalCardState[] cards)
        {
            var evict = new List<int>();
            var move = new List<int>();
            int lastMirror = -1;      
            int lastOther = -1;       

            if (cards != null)
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    if (!cards[i].Alive) continue;

                    if (cards[i].InMirror)
                    {
                        evict.Add(i);                       
                        if (i > lastMirror) lastMirror = i;
                        continue;
                    }

                    if (i > lastOther) lastOther = i;
                    if (cards[i].Judge) move.Add(i);       
                }
            }

            bool rebuilt = lastMirror >= 0 && lastOther > lastMirror;
            if (move.Count == 0 && !rebuilt) evict.Clear();   

            return new MirrorPassPlan { Evict = evict.ToArray(), Move = move.ToArray() };
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string DecreeNodeName = "Oikonomia Vote Panel (clone)";

        
        internal const string BallotNodeName = "Oikonomia Ballot Panel (clone)";

        
        internal const float V2ContainerWidth = 1900f;

        
        internal const string V2RootNodeName = "OI Ballot V2 Root";

        
        
        internal const int AlignLeftMid = 513;
        internal const int AlignCenterMid = 514;
        internal const int AlignRightMid = 516;

        
        internal const string EntryNodeName = "Oikonomia Ballot Entry";

        
        internal const string RowsNodeName = "Oikonomia Ballot Rows";

        
        internal const string RowNamePrefix = "OI Ballot Row ";

        
        internal const string EntryRowName = RowNamePrefix + "ENTRY";

        
        internal const float RowHeight = 66.89f;
        
        internal const float RowWidth = 320f;
        
        internal const float RowGap = 6f;
        
        internal const float RowTitlePadX = 8f;

        
        internal const float EntryPosX = 60f;
        internal const float EntryPosY = 8f;
        








        internal const float DetailsLeftInnerX = 20f;
        internal const float DetailsDividerX = 420f;
        
        internal static float EntryCenterX() { return (DetailsLeftInnerX + DetailsDividerX) * 0.5f; }
        
        internal static float EntryLeftXCentered() { return EntryCenterX() - RowWidth * 0.5f; }
        





        internal const float EntryRowHeight = 84f;

        
        internal const float RowsPosX = 20f;
        internal const float RowsPosY = 8f;

        
        
        
        
        internal const float BarWidthDesign = 936f;
        internal const float BarCellGap = 1f;
        internal const float BarHeight = 34f;
        internal const float BarLineGap = 4f;
        internal const float BarTopGap = 10f;      

        
        internal static string EntryRowText
        {
            
            get { return L10n.T("表 决 · 议 会 与 法 院", "Vote · Assembly and Court"); }
        }

        
        internal const int EntryRowCount = 1;

        


        internal static bool BallotMirrorEnabled() { return false; }

        
        internal const bool BallotHidesApprovalColumn = true;

        
        internal static bool BallotWritesTotal() { return true; }
        
        internal static bool DecreeWritesTotal() { return false; }

        
        internal const bool BribeRowsAreTextRows = true;
        
        internal const bool BribeUsesApprovalCardTemplate = false;

        
        
        internal struct BarModel
        {
            
            internal int Total;
            
            internal int Filled;
        
            internal int Threshold;
            
            internal bool Known;
            




            internal bool ThresholdMark;
        }

        



        internal static BarModel ParliamentBar(int? yes)
        {
            return new BarModel
            {
                Total = VoteModelPlan.ParliamentSeats,
                Threshold = VoteModelPlan.ParliamentThreshold,
                Filled = yes.HasValue ? Clamp(yes.Value, VoteModelPlan.ParliamentSeats) : 0,
                Known = yes.HasValue,
                ThresholdMark = true,
            };
        }

        internal static BarModel CourtBar(int? court)
        {
            return new BarModel
            {
                Total = VoteUiData.CourtSeats,
                Threshold = VoteUiData.CourtThreshold,
                Filled = court.HasValue ? Clamp(court.Value, VoteUiData.CourtSeats) : 0,
                Known = court.HasValue,
                ThresholdMark = true,
            };
        }

        private static int Clamp(int v, int total)
        {
            if (v < 0) return 0;
            if (v > total) return total;
            return v;
        }

        
        internal static bool BarCellFilled(BarModel m, int i)
        {
            return m.Known && i >= 0 && i < m.Total && i < m.Filled;
        }

        
        internal static bool BarCellIsThreshold(BarModel m, int i)
        {
            return m.ThresholdMark && m.Threshold > 0 && i == m.Threshold - 1;
        }

        
        internal static float BarCellWidthFor(int cells)
        {
            if (cells <= 0) return 0f;
            return (BarWidthDesign - (cells - 1) * BarCellGap) / cells;
        }

        
        internal static float BarPixelWidth(int cells)
        {
            if (cells <= 0) return 0f;
            return cells * BarCellWidthFor(cells) + (cells - 1) * BarCellGap;
        }

        
        internal static float BarCellLeftX(int cells, int i)
        {
            return i * (BarCellWidthFor(cells) + BarCellGap);
        }

        
        
        internal const float BarLabelHeight = 20f;
        
        internal const float BarLabelGap = 2f;

        







        internal static string ParliamentBarLabel(int? yes)
        {
            return L10n.T("大国民议会  赞成 ", "Grand National Assembly  Yes ")
                 + Num(yes) + " / " + VoteModelPlan.ParliamentSeats;
        }

        




        internal static string CourtBarLabel(int? court)
        {
            return L10n.T("最高法院  合宪 ", "Supreme Court  Constitutional ")
                 + Num(court) + " / " + VoteUiData.CourtSeats;
        }

        







        internal static string BarThresholdText(BarModel m)
        {
            return m.Threshold > 0 ? m.Threshold.ToString(CultureInfo.InvariantCulture) : "";
        }

        
        internal static float BarLabelTopY(int line)
        {
            return line * (BarLabelHeight + BarLabelGap + BarHeight + BarLineGap);
        }

        
        internal static float BarTopY(int line)
        {
            return BarLabelTopY(line) + BarLabelHeight + BarLabelGap;
        }

        
        
        internal static float BarStackHeight()
        {
            return 2f * (BarLabelHeight + BarLabelGap + BarHeight) + BarLineGap;
        }

        
        internal static float RowsHeight()
        {
            int n = VoteBribePlan.GroupCount;
            return n * RowHeight + (n - 1) * RowGap;
        }

        
        internal static float BallotBodyHeight() { return BarStackHeight() + BarTopGap + RowsHeight(); }

        
        internal static float BallotBodyWidth()
        {
            float bar = BarPixelWidth(VoteUiData.SeatTotal);
            return bar > RowWidth ? bar : RowWidth;
        }

        
        internal static float BallotBodyRightX() { return RowsPosX + BallotBodyWidth(); }

        
        internal static float BallotBodyTopY() { return PageHeight - RowsPosY - BallotBodyHeight(); }

        
        internal const float SignButtonLeftX = 522f;
        internal static bool BallotBodyClearsSignButton() { return BallotBodyRightX() < SignButtonLeftX; }

        
        internal static float EntryRightX() { return EntryPosX + RowWidth; }
        internal static bool EntryClearsSignButton() { return EntryRightX() < SignButtonLeftX; }

        
        internal static float EntryTopY() { return PageHeight - EntryPosY - EntryRowHeight; }   

        
        
        internal enum EscTarget
        {
            
            Nothing = 0,
            
            CloseBribeDialog = 1,
            
            CloseBallotPanel = 2,
            
            CloseDecreePanel = 3,
        }

        




        internal static EscTarget RouteEsc(bool confirmationShowing, bool ballotShowing, bool decreeShowing)
        {
            if (confirmationShowing) return EscTarget.CloseBribeDialog;
            if (ballotShowing) return EscTarget.CloseBallotPanel;
            if (decreeShowing) return EscTarget.CloseDecreePanel;
            return EscTarget.Nothing;
        }

        
        internal enum BackTarget
        {
            
            PassThrough = 0,
            
            CloseBallot = 1,
        }

        internal static BackTarget RouteBackButton(bool isBallotClone)
        {
            return isBallotClone ? BackTarget.CloseBallot : BackTarget.PassThrough;
        }

        



        internal static bool PanelsExclusive(bool decreeShowing, bool ballotShowing)
        {
            return !(decreeShowing && ballotShowing);
        }

        


        internal static bool MustHideDecreeBeforeBallot(bool decreeShowing) { return decreeShowing; }

        
        






        internal static bool ClearButtonAction1AfterSetup() { return true; }

        

        internal static bool EnableCloseButton() { return true; }

        







        internal enum CloseButtonWire
        {
            
            Skip = 0,
            
            AddOnly = 1,
            
            RemoveAllThenAdd = 2,
        }

        
        internal static CloseButtonWire PlanCloseButtonWire(int persistentCount)
        {
            return persistentCount > 0 ? CloseButtonWire.RemoveAllThenAdd : CloseButtonWire.AddOnly;
        }

        
        internal static bool CloseButtonAlwaysWired(int persistentCount)
        {
            return PlanCloseButtonWire(persistentCount) != CloseButtonWire.Skip;
        }

        
        internal static bool EscChargesMoney() { return false; }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal static string BallotTitlePrefix { get { return L10n.T("议会表决", "Assembly Vote"); } }

        




        internal static string BallotTitle(string vanillaTitle)
        {
            string t = (vanillaTitle ?? "").Trim();
            if (t.StartsWith(BallotTitlePrefix, System.StringComparison.Ordinal)) return t;
            if (t.Length == 0) return BallotTitlePrefix;
            return BallotTitlePrefix + " · " + t;
        }

        
        internal static string Num(int? v)
        {
            return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "?";
        }

        




        internal static string BallotStatusText(int? yes, int? court, int? wealth, int bribedGroups)
        {
            
            
            return L10n.T("议会  赞成 ", "Parliament  Yes ") + Num(yes) + " / " + VoteModelPlan.ParliamentSeats
                 + L10n.T("　·　门槛 ", " · Threshold ") + VoteModelPlan.ParliamentThreshold
                 + L10n.T("\n最高法院  合宪 ", "\nSupreme Court  Constitutional ") + Num(court) + " / " + VoteUiData.CourtSeats
                 + L10n.T("　·　门槛 ", " · Threshold ") + VoteUiData.CourtThreshold
                 + L10n.T("\n已贿赂 ", "\nBribed ") + bribedGroups.ToString(CultureInfo.InvariantCulture)
                 + " / " + VoteBribePlan.GroupCount.ToString(CultureInfo.InvariantCulture)
                 + L10n.T(" 个集团　·　个人财富 ", " groups · Personal wealth ") + Num(wealth);
        }

        
        internal static string WealthHead { get { return L10n.T("个人财富", "Personal wealth"); } }

        
        internal static string WealthLine(int? wealth)
        {
            return WealthHead + " " + Num(wealth);
        }

        
        internal static bool BallotCostTextShowsWealth() { return true; }

        

        internal static bool BallotCostTextShowsTotal() { return false; }

        

        internal const bool BallotHidesStateInfo = true;

        
        internal const string CloseButtonNodeName = "OI Ballot Close";
        internal const string InfoButtonNodeName = "OI Ballot Info";
        
        internal const float TopButtonSize = 48f;
        
        internal const float CloseButtonRight = 8f;
        
        internal const float TopButtonTop = 4f;
        
        internal const float TopButtonGap = 6f;
        
        internal const string CloseGlyph = "×";
        
        internal const string InfoGlyph = "ⓘ";

        internal static float CloseButtonRightX() { return PageWidth - CloseButtonRight; }
        internal static float InfoButtonRightX() { return CloseButtonRightX() - TopButtonSize - TopButtonGap; }
        internal static float InfoButtonLeftX() { return InfoButtonRightX() - TopButtonSize; }
        
        internal static bool TopButtonsDoNotOverlap()
        {
            return InfoButtonRightX() < CloseButtonRightX() - TopButtonSize + 0.01f;
        }
        
        internal static bool TopButtonsInsidePage() { return InfoButtonLeftX() >= 0f; }

        
        
        internal const int SupportBarCells = 4;
        
        internal const float SupportBarGap = 8f;

        




        internal static BarModel SupportBar(int? paidTier)
        {
            return new BarModel
            {
                Total = SupportBarCells,
                Threshold = 0,
                Filled = paidTier.HasValue ? Clamp(paidTier.Value, SupportBarCells) : 0,
                Known = true,
                ThresholdMark = false,
            };
        }

        
        internal const float SupportBarCellWidth = 6f;
        
        internal const float SupportBarCellGap = 2f;

        
        internal static float SupportBarWidth()
        {
            return SupportBarCells * SupportBarCellWidth + (SupportBarCells - 1) * SupportBarCellGap;
        }

        
        internal static float RowTitleWidth()
        {
            return RowWidth - 2f * RowTitlePadX - (SupportBarWidth() + SupportBarGap);
        }

        
        internal static float RowSupportBarLeftX()
        {
            return RowTitlePadX + RowTitleWidth() + SupportBarGap;
        }

        
        internal static bool SupportBarFitsRow()
        {
            return RowSupportBarLeftX() + SupportBarWidth() <= RowWidth - RowTitlePadX + 0.01f;
        }

        
        internal static string InfoDialogTitleText { get { return L10n.T("表决须知", "Voting Notes"); } }

        internal static string InfoDialogSubtitle(string decreeName)
        {
            string shortName = VoteUiData.ShortDecree(decreeName ?? "");
            return L10n.T("议案 ", "Bill ") + (string.IsNullOrEmpty(shortName) ? "?" : shortName) + "\n"
                 + L10n.T("先决条件：议会需 ", "Prerequisite: the Assembly needs ")
                 + VoteModelPlan.ParliamentThreshold + " / " + VoteModelPlan.ParliamentSeats
                 + L10n.T(" 席赞成（1 权重 = 11 票，最多 231 票）；最高法院需 ",
                          " seats in favour (1 weight = 11 votes, 231 votes at most); the Supreme Court needs ")
                 + VoteUiData.CourtThreshold + " / " + VoteUiData.CourtSeats
                 + L10n.T(" 票合宪。\n", " votes to be constitutional.\n")
                 + L10n.T("效果：贿赂每个集团每案只能买一次，三档 1 / 2 / 4 财富（议会各格态度 +1 / +2 / +4；",
                          "Effect: a bribe may be bought only once per group per bill, three tiers 1 / 2 / 4 wealth (each Assembly cell's attitude +1 / +2 / +4; ")
                 + L10n.T("法院封顶 守旧 2 · 中间 1 · 改革 1），花个人财富。\n",
                          "Supreme Court caps: Traditionalists 2 · Centrists 1 · Reformists 1), paid from personal wealth.\n")
                 + L10n.T("关闭本面板不花钱；已付的贿赂保留。",
                          "Closing this panel costs nothing; bribes already paid are kept.");
        }

        
        internal static bool InfoDialogHidesExtraButtons() { return true; }
        
        internal static string InfoDialogOkText { get { return L10n.T("知道了", "Got it"); } }
    }
}
