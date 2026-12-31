using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    

















    internal static class VoteBribePlan
    {
        
        
        

        internal const string GroupUsp = "USP";
        internal const string GroupNfp = "NFP";
        internal const string GroupPfjp = "PFJP";
        internal const string GroupInd = "IND";
        internal const string GroupCourt = "COURT";

        
        internal static readonly string[] GroupKeys = new string[]
        {
            GroupUsp, GroupNfp, GroupPfjp, GroupInd, GroupCourt,
        };

        
        internal static readonly string[] GroupLabelsZh = new string[]
        {
            "USP", "NFP", "PFJP", "独立议员", "最高法院",
        };

        
        internal static readonly string[] GroupLabelsEn = new string[]
        {
            "USP", "NFP", "PFJP", "Independents", "Supreme Court",
        };

        
        internal static string[] GroupLabels
        {
            get { return L10n.Lang == "en" ? GroupLabelsEn : GroupLabelsZh; }
        }

        
        internal const int GroupCount = 5;

        
        internal static string TooltipHead { get { return L10n.T("贿赂", "Bribe"); } }

        internal static bool IsCourtGroup(string group)
        {
            return string.Equals(group, GroupCourt, StringComparison.Ordinal);
        }

        
        internal static int IndexOf(string group)
        {
            for (int i = 0; i < GroupKeys.Length; i++)
                if (string.Equals(GroupKeys[i], group, StringComparison.Ordinal)) return i;
            return -1;
        }

        internal static string LabelOf(string group)
        {
            int i = IndexOf(group);
            return i < 0 ? group : GroupLabels[i];
        }

        
        internal static string Tooltip(string group)
        {
            return TooltipHead + " · " + LabelOf(group);
        }

        
        internal static string TooltipPaid(string group, int paidTier)
        {
            return TooltipHead + " · " + LabelOf(group) + L10n.T("（已付 ", " (paid ")
                 + paidTier.ToString(CultureInfo.InvariantCulture)
                 + L10n.T(" 财富，每案只能买一次）", " wealth, once per bill)");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal static int[] CoveredCellIndices(string group)
        {
            var l = new List<int>();
            if (IsCourtGroup(group) || IndexOf(group) < 0) return l.ToArray();
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
                if (VoteUiData.GroupCovers(group, i)) l.Add(i);
            return l.ToArray();
        }

        
        internal static int[] CoveredCardIndices(string group)
        {
            var l = new List<int>();
            if (IndexOf(group) < 0) return l.ToArray();
            bool court = IsCourtGroup(group);
            for (int i = 0; i < VoteUiData.Cards.Length; i++)
            {
                VoteCardDef c = VoteUiData.Cards[i];
                if (c.IsCourt)
                {
                    if (court) l.Add(i);
                }
                else if (!court && c.Cell >= 1 && VoteUiData.GroupCovers(group, c.Cell - 1))
                {
                    l.Add(i);
                }
            }
            return l.ToArray();
        }

        
        internal static bool CoversCard(string group, int cardIndex)
        {
            int[] idx = CoveredCardIndices(group);
            for (int i = 0; i < idx.Length; i++) if (idx[i] == cardIndex) return true;
            return false;
        }

        
        internal static int[] CardBonuses(string group, int tier)
        {
            int[] cards = CoveredCardIndices(group);
            var outp = new int[cards.Length];
            for (int k = 0; k < cards.Length; k++)
            {
                VoteCardDef c = VoteUiData.Cards[cards[k]];
                outp[k] = c.IsCourt ? CourtBlocBonus(c.Bloc - 1, tier) : ParliamentBonus(tier);
            }
            return outp;
        }

        
        
        

        


        internal static int ParliamentBonus(int tier)
        {
            return TierLegal(tier) ? tier : 0;
        }

        




        internal static int CourtBlocBonus(int blocIndex, int tier)
        {
            if (!TierLegal(tier)) return 0;
            return VoteUiData.CourtBribeBonus(blocIndex, tier);
        }

        
        internal static int[] CourtBonuses(int tier)
        {
            var a = new int[VoteUiData.CourtBlocCount];
            for (int b = 0; b < a.Length; b++) a[b] = CourtBlocBonus(b, tier);
            return a;
        }

        



        internal static int TotalBonus(string group, int tier)
        {
            if (!TierLegal(tier)) return 0;
            if (IsCourtGroup(group))
            {
                int s = 0;
                int[] a = CourtBonuses(tier);
                for (int i = 0; i < a.Length; i++) s += a[i];
                return s;
            }
            return ParliamentBonus(tier);
        }

        
        
        

        
        internal static bool TierLegal(int tier)
        {
            int[] t = VotePanelPlan.BribeTiers;
            for (int i = 0; i < t.Length; i++) if (t[i] == tier) return true;
            return false;
        }

        
        internal static bool AlreadyPaid(int? paidTier)
        {
            return paidTier.HasValue && paidTier.Value > 0;
        }

        



        internal static bool CanPay(string group, int tier, int? paidTier, int? wealth, out string reason)
        {
            if (IndexOf(group) < 0) { reason = "未知集团：" + (group ?? "<null>"); return false; }
            if (!TierLegal(tier))
            {
                reason = "档位非法：" + tier.ToString(CultureInfo.InvariantCulture)
                       + "（只允许 " + JoinInts(VotePanelPlan.BribeTiers) + "）";
                return false;
            }
            if (AlreadyPaid(paidTier))
            {
                reason = "这一（议案, 集团）已经付过 "
                       + paidTier.Value.ToString(CultureInfo.InvariantCulture)
                       + " 财富 —— 同一 (议案, 集团) 只允许一次";
                return false;
            }
            if (!wealth.HasValue)
            {
                reason = "读不到 BaseGame.PersonalWealth（fail-closed：不许当 0，也不放行）";
                return false;
            }
            if (wealth.Value < tier)
            {
                reason = "个人财富不足：现有 " + wealth.Value.ToString(CultureInfo.InvariantCulture)
                       + " < 出价 " + tier.ToString(CultureInfo.InvariantCulture);
                return false;
            }
            reason = "";
            return true;
        }

        
        
        
        
        
        
        

        








        internal static bool Affordable(int? wealth, int tier)
        {
            if (!wealth.HasValue) return false;
            if (!TierLegal(tier)) return false;
            return wealth.Value >= tier;
        }

        







        internal static int? PickWealth(int? live, int? table)
        {
            return live.HasValue ? live : table;
        }

        
        
        
        

        
        internal static string BribeVar(string decreeName, string group)
        {
            return VoteUiData.BribeVar(decreeName, group);
        }

        
        internal const string WealthVar = "BaseGame.PersonalWealth";

        
        internal static string[] PayLuaLeftValues(string decreeName, string group)
        {
            return new string[] { BribeVar(decreeName, group), WealthVar };
        }

        



        internal static string PayLua(string decreeName, string group, int tier)
        {
            string v = BribeVar(decreeName, group);
            string t = tier.ToString(CultureInfo.InvariantCulture);
            return v + " = " + t + "; " + WealthVar + " = " + WealthVar + " - " + t + ";";
        }

        
        
        

        internal static string DialogTitle(string group)
        {
            return TooltipHead + " · " + LabelOf(group);
        }

        



        internal static string DialogSubtitle(string decreeName, string group, int? wealth, int? paidTier)
        {
            string shortName = VoteUiData.ShortDecree(decreeName ?? "");
            string w = wealth.HasValue ? wealth.Value.ToString(CultureInfo.InvariantCulture) : "?";
            if (AlreadyPaid(paidTier))
            {
                return L10n.T("议案 ", "Bill ") + shortName + " · " + LabelOf(group) + L10n.T(" 已付 ", " paid ")
                     + paidTier.Value.ToString(CultureInfo.InvariantCulture)
                     + L10n.T(" 财富（同一议案每集团只能买一次）· 个人财富 ", " wealth (once per group per bill) · personal wealth ") + w;
            }
            if (IsCourtGroup(group))
            {
                return L10n.T("议案 ", "Bill ") + shortName + L10n.T(" · 个人财富 ", " · personal wealth ") + w
                     + L10n.T(" · 法院 3 仓；封顶 守旧 2 · 中间 1 · 改革 1",
                              " · 3 Supreme Court blocs; caps Traditionalists 2 · Centrists 1 · Reformists 1")
                     + L10n.T("（按钮上的 2/1/1 就是这三个加成；付出超过封顶的部分不产生额外加成）",
                              " (the 2/1/1 on the buttons are those three bonuses; paying above a cap grants no extra bonus)")
                     + L10n.T(" · 每案只能买一次", " · once per bill");
            }
            int[] cells = CoveredCellIndices(group);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0) sb.Append('·');
                sb.Append(VoteUiData.Cells[cells[i]].Id);
            }
            int wsum = 0;
            for (int i = 0; i < cells.Length; i++) wsum += VoteUiData.Cells[cells[i]].Weight;
            return L10n.T("议案 ", "Bill ") + shortName + L10n.T(" · 个人财富 ", " · personal wealth ") + w
                 + " · " + LabelOf(group) + L10n.T(" 覆盖 ", " covers ") + sb
                 + L10n.T("（", " (") + cells.Length.ToString(CultureInfo.InvariantCulture) + L10n.T(" 格 / ", " cells / ")
                 + wsum.ToString(CultureInfo.InvariantCulture) + L10n.T(" 票", " votes")
                 + (cells.Length == 0 ? L10n.T("·无卡但仍计票", "·no card but still voting") : "")
                 + L10n.T("）", ")")
                 + L10n.T(" · 付 1/2/4 财富 ⇒ 各格态度 +1/+2/+4 · 每案只能买一次",
                          " · Pay 1/2/4 wealth -> each cell's attitude +1/+2/+4 · once per bill");
        }

        



        internal static string TierButtonText(string group, int tier)
        {
            string pay = L10n.T("付 ", "Pay ") + tier.ToString(CultureInfo.InvariantCulture)
                 + L10n.T(" 财富 → ", " wealth -> ");
            if (!IsCourtGroup(group)) return pay + "+" + tier.ToString(CultureInfo.InvariantCulture);
            int[] a = CourtBonuses(tier);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append('/');
                sb.Append(a[i].ToString(CultureInfo.InvariantCulture));
            }
            return pay + sb;
        }

        
        internal static string[] TierButtonTexts(string group)
        {
            int[] t = VotePanelPlan.BribeTiers;
            var outp = new string[t.Length];
            for (int i = 0; i < t.Length; i++) outp[i] = TierButtonText(group, t[i]);
            return outp;
        }

        
        internal static string PayLog(string decreeName, string group, int tier, int? wealthBefore, int? wealthAfter)
        {
            return "D=" + VoteUiData.ShortDecree(decreeName ?? "")
                 + " G=" + group
                 + " 档位=" + tier.ToString(CultureInfo.InvariantCulture)
                 + " 加成=" + TotalBonus(group, tier).ToString(CultureInfo.InvariantCulture)
                 + " 财富 " + (wealthBefore.HasValue ? wealthBefore.Value.ToString(CultureInfo.InvariantCulture) : "?")
                 + "→" + (wealthAfter.HasValue ? wealthAfter.Value.ToString(CultureInfo.InvariantCulture) : "?");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const int RowCount = GroupCount;
        
        internal const float RowHeight = VotePanelPlan.RowHeight;
        
        internal const float RowWidth = VotePanelPlan.RowWidth;
        
        internal const float RowGap = VotePanelPlan.RowGap;
        
        internal const float RowsPosX = VotePanelPlan.RowsPosX;
        internal const float RowsPosY = VotePanelPlan.RowsPosY;

        
        internal static float RowsHeight() { return VotePanelPlan.RowsHeight(); }

        
        internal static float RowPageRightX() { return RowsPosX + RowWidth; }

        
        internal static float RowPageTopY()
        {
            return VotePanelPlan.PageHeight - RowsPosY - RowsHeight();
        }

        
        internal static bool RowsClearSignButton()
        {
            return RowPageRightX() < VotePanelPlan.SignButtonLeftX;
        }

        






        internal static string RowTitle(string group, int? paidTier)
        {
            string head = TooltipHead + " · " + LabelOf(group);
            string scope;
            if (IsCourtGroup(group))
            {
                int[] cap = VoteUiData.CourtBribeCap;
                scope = L10n.T("（封顶 ", " (caps ") + cap[0].ToString(CultureInfo.InvariantCulture)
                      + "/" + cap[1].ToString(CultureInfo.InvariantCulture)
                      + "/" + cap[2].ToString(CultureInfo.InvariantCulture) + L10n.T("）", ")");
            }
            else
            {
                int[] cells = CoveredCellIndices(group);
                int wsum = 0;
                for (int i = 0; i < cells.Length; i++) wsum += VoteUiData.Cells[cells[i]].Weight;
                scope = L10n.T("（", " (") + cells.Length.ToString(CultureInfo.InvariantCulture)
                      + L10n.T(" 格 · ", " cells · ")
                      + wsum.ToString(CultureInfo.InvariantCulture) + L10n.T(" 票）", " votes)");
            }
            string state = AlreadyPaid(paidTier)
                ? L10n.T("已付 ", "Paid ") + paidTier.Value.ToString(CultureInfo.InvariantCulture) + L10n.T(" 财富", " wealth")
                : L10n.T("未付", "Unpaid");
            return head + scope + "· " + state;
        }

        
        
        

        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (GroupKeys.Length != GroupCount) errs.Add("集团数=" + GroupKeys.Length + "（应为 " + GroupCount + "）");
            if (GroupLabels.Length != GroupKeys.Length) errs.Add("GroupLabels 长度 != GroupKeys");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < GroupKeys.Length; i++)
            {
                if (!seen.Add(GroupKeys[i])) errs.Add("集团 key 重复：" + GroupKeys[i]);
                if (string.IsNullOrEmpty(GroupKeys[i])) errs.Add("集团 key 为空（下标 " + i + "）");
            }

            
            for (int i = 0; i < GroupKeys.Length; i++)
            {
                string g = GroupKeys[i];
                if (IsCourtGroup(g))
                {
                    if (CoveredCardIndices(g).Length != VoteUiData.JudgeCardCount)
                        errs.Add(g + " 覆盖的卡数=" + CoveredCardIndices(g).Length
                            + "（应为法官卡数 " + VoteUiData.JudgeCardCount + "）");
                    continue;
                }
                int[] cells = CoveredCellIndices(g);
                if (cells.Length == 0) errs.Add(g + " 一格都没覆盖 ⇒ 按钮点了不会有任何效果");
            }

            
            
            var coverCount = new int[VoteUiData.Cells.Length];
            for (int gi = 0; gi < GroupKeys.Length; gi++)
            {
                if (IsCourtGroup(GroupKeys[gi])) continue;
                int[] cells = CoveredCellIndices(GroupKeys[gi]);
                for (int k = 0; k < cells.Length; k++) coverCount[cells[k]]++;
            }
            int uspU = VoteUiData.IndexOf("USP-U");
            for (int c = 0; c < coverCount.Length; c++)
            {
                int want = (c == uspU) ? 0 : 1;
                if (coverCount[c] != want)
                    errs.Add("格 " + VoteUiData.Cells[c].Id + " 被 " + coverCount[c]
                        + " 个集团覆盖（应为 " + want + (c == uspU ? "：无所属不吃贿赂" : "") + "）");
            }

            
            if (CoveredCardIndices(GroupUsp).Length != 2) errs.Add("USP 覆盖卡数 ≠ 2");
            if (CoveredCardIndices(GroupNfp).Length != 2) errs.Add("NFP 覆盖卡数 ≠ 2");
            if (CoveredCardIndices(GroupPfjp).Length != 2) errs.Add("PFJP 覆盖卡数 ≠ 2");
            if (CoveredCardIndices(GroupInd).Length != 0) errs.Add("IND 覆盖卡数 ≠ 0");

            
            if (!Affordable(10, 1)) errs.Add("Affordable(财富10, 档1) 应为 true");
            if (!Affordable(10, 4)) errs.Add("Affordable(财富10, 档4) 应为 true");
            if (!Affordable(2, 2)) errs.Add("Affordable(财富2, 档2) 应为 true（**等于**即够）");
            if (Affordable(0, 1)) errs.Add("Affordable(财富0, 档1) 应为 false（静默不执行）");
            if (Affordable(1, 2)) errs.Add("Affordable(财富1, 档2) 应为 false");
            if (Affordable(3, 4)) errs.Add("Affordable(财富3, 档4) 应为 false");
            if (Affordable(null, 1)) errs.Add("Affordable(读不到) 应为 false（fail-closed）");
            if (Affordable(10, 3)) errs.Add("Affordable(非法档位 3) 应为 false");
            if (PickWealth(10, 0) != 10) errs.Add("PickWealth(活口10, 表0) 应取活口 10");
            if (PickWealth(null, 0) != 0) errs.Add("PickWealth(无活口, 表0) 应退回活值表 0");
            if (PickWealth(null, null).HasValue) errs.Add("PickWealth(都读不到) 应为 null");
            if (PickWealth(10, 10) != 10) errs.Add("PickWealth(两读口一致) 应为 10");

            
            int[] tiers = VotePanelPlan.BribeTiers;
            if (tiers.Length != 3) errs.Add("贿赂档位数=" + tiers.Length + "（应为 3）");
            for (int i = 0; i < tiers.Length; i++)
            {
                if (ParliamentBonus(tiers[i]) != tiers[i])
                    errs.Add("议会加成(" + tiers[i] + ")=" + ParliamentBonus(tiers[i]));
                if (CourtBlocBonus(0, tiers[i]) != Math.Min(tiers[i], 2)) errs.Add("守旧封顶(" + tiers[i] + ") 不对");
                if (CourtBlocBonus(1, tiers[i]) != Math.Min(tiers[i], 1)) errs.Add("中间封顶(" + tiers[i] + ") 不对");
                if (CourtBlocBonus(2, tiers[i]) != Math.Min(tiers[i], 1)) errs.Add("改革封顶(" + tiers[i] + ") 不对");
            }
            
            for (int bad = -1; bad <= 5; bad++)
            {
                if (TierLegal(bad)) continue;
                if (ParliamentBonus(bad) != 0) errs.Add("非法档位 " + bad + " 的议会加成 ≠ 0");
                if (CourtBlocBonus(0, bad) != 0) errs.Add("非法档位 " + bad + " 的法院加成 ≠ 0");
            }
            return errs;
        }

        private static string JoinInts(int[] a)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append('/');
                sb.Append(a[i].ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }
    }
}
