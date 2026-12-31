using System;
using System.Collections.Generic;

namespace Oikonomia
{
    





























    internal static class VoteFactionPlan
    {
        
        
        
        






        internal static readonly VotePanelV2Plan.Rgb[] FactionColors = new VotePanelV2Plan.Rgb[]
        {
            
            new VotePanelV2Plan.Rgb(214f / 255f,  74f / 255f, 116f / 255f),   
            new VotePanelV2Plan.Rgb(240f / 255f, 164f / 255f,  64f / 255f),   
            new VotePanelV2Plan.Rgb(152f / 255f,  90f / 255f, 190f / 255f),   
            new VotePanelV2Plan.Rgb(228f / 255f,  96f / 255f, 190f / 255f),   
            
            new VotePanelV2Plan.Rgb(140f / 255f,  44f / 255f,  26f / 255f),   
            new VotePanelV2Plan.Rgb(200f / 255f,  96f / 255f,  36f / 255f),   
            
            new VotePanelV2Plan.Rgb( 72f / 255f, 176f / 255f, 226f / 255f),   
            new VotePanelV2Plan.Rgb( 62f / 255f, 108f / 255f, 206f / 255f),   
            new VotePanelV2Plan.Rgb( 72f / 255f, 198f / 255f, 156f / 255f),   
            new VotePanelV2Plan.Rgb(152f / 255f, 216f / 255f, 238f / 255f),   
            
            new VotePanelV2Plan.Rgb(199f / 255f, 185f / 255f, 145f / 255f),   
        };

        
        internal static readonly string[] FactionShortNames = new string[]
        {
            "USP-C", "USP-M", "USP-U", "USP-R", "NFP-C", "NFP-R",
            "PFJP-C", "PFJP-M", "PFJP-U", "PFJP-R", "IND",
        };

        
        internal const float MinColorDistance = 50f;
        
        internal const float MinTrackDistance = 60f;

        
        
        
        





        internal static int FactionVotes(int faction, int? attitude)
        {
            if (faction < 0 || faction >= VoteUiData.Cells.Length) return 0;
            if (!attitude.HasValue) return 0;
            
            return VoteModelPlan.CellVotesForCell(faction, attitude.Value);
        }

        
        internal static int[] FactionVoteCounts(int?[] attitudes)
        {
            var v = new int[VoteUiData.Cells.Length];
            for (int i = 0; i < v.Length; i++)
                v[i] = FactionVotes(i, AttitudeOf(attitudes, i));
            return v;
        }

        
        internal static int ParliamentFilledCells(int?[] attitudes)
        {
            int[] v = FactionVoteCounts(attitudes);
            int s = 0;
            for (int i = 0; i < v.Length; i++) s += v[i];
            return s;
        }

        



        internal static int[] ParliamentSegmentStarts(int?[] attitudes)
        {
            int n = VoteUiData.Cells.Length;
            var starts = new int[n + 1];
            int acc = 0;
            for (int i = 0; i < n; i++)
            {
                starts[i] = acc;
                acc += FactionVotes(i, AttitudeOf(attitudes, i));
            }
            starts[n] = acc;
            return starts;
        }

        




        internal static int ParliamentFactionAt(int barCell, int?[] attitudes)
        {
            if (barCell < 0) return -1;
            int acc = 0;
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
            {
                int v = FactionVotes(i, AttitudeOf(attitudes, i));
                if (barCell < acc + v) return i;
                acc += v;
            }
            return -1;
        }

        



        internal static int[] ParliamentCellFactions(int?[] attitudes, int barCells)
        {
            var a = new int[Math.Max(0, barCells)];
            for (int i = 0; i < a.Length; i++) a[i] = ParliamentFactionAt(i, attitudes);
            return a;
        }

        
        private static int? AttitudeOf(int?[] attitudes, int i)
        {
            if (attitudes == null || i < 0 || i >= attitudes.Length) return null;
            return attitudes[i];
        }

        
        
        
        




        internal static int CourtBlocAt(int seat, int chiefBloc4)
        {
            int[] seats = VoteModelPlan.CourtSeatBlocs(chiefBloc4);
            if (seat < 0 || seat >= seats.Length) return -1;
            return seats[seat];
        }

        
        
        
        
        internal static VotePanelV2Plan.Rgb FactionColor(int faction)
        {
            if (faction < 0 || faction >= FactionColors.Length) return VotePanelV2Plan.BarTrack;
            return FactionColors[faction];
        }

        
        internal static VotePanelV2Plan.Rgb CourtBlocColor(int bloc4)
        {
            if (bloc4 < 0 || bloc4 >= VotePanelV2Plan.BlocColors.Length) return VotePanelV2Plan.BarTrack;
            return VotePanelV2Plan.BlocColors[bloc4];
        }

        
        internal static float ColorDistance(VotePanelV2Plan.Rgb a, VotePanelV2Plan.Rgb b)
        {
            float dr = (a.R - b.R) * 255f, dg = (a.G - b.G) * 255f, db = (a.B - b.B) * 255f;
            return (float)Math.Sqrt(dr * dr + dg * dg + db * db);
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            if (FactionColors.Length != VoteUiData.Cells.Length)
                errs.Add("派系色数=" + FactionColors.Length + "（应 = 11 格 = " + VoteUiData.Cells.Length + "）");
            if (FactionShortNames.Length != FactionColors.Length)
                errs.Add("派系短名数=" + FactionShortNames.Length + "（应 = " + FactionColors.Length + "）");

            
            for (int i = 0; i < FactionColors.Length; i++)
            {
                for (int j = i + 1; j < FactionColors.Length; j++)
                {
                    float d = ColorDistance(FactionColors[i], FactionColors[j]);
                    if (d < MinColorDistance)
                        errs.Add("派系色太近：" + Short(i) + " ↔ " + Short(j)
                            + " 距离 " + d.ToString("0.#") + " < " + MinColorDistance);
                }
                
                float dt = ColorDistance(FactionColors[i], VotePanelV2Plan.BarTrack);
                if (dt < MinTrackDistance)
                    errs.Add("派系色 " + Short(i) + " 离轨道色太近（" + dt.ToString("0.#") + " < " + MinTrackDistance + "）");
            }

            
            var all3 = new int?[VoteUiData.Cells.Length];
            for (int i = 0; i < all3.Length; i++) all3[i] = VoteModelPlan.AttitudeMax;
            int[] counts = FactionVoteCounts(all3);
            int total = 0;
            for (int i = 0; i < counts.Length; i++)
            {
                
                int want = VoteModelPlan.CellMaxVotesForCell(i);
                if (counts[i] != want)
                    errs.Add("全支持时 " + Short(i) + " 的票数=" + counts[i] + "（应为 权重 "
                        + VoteUiData.Cells[i].Weight + " × " + (VoteModelPlan.IsIndCell(i)
                            ? VoteModelPlan.IndVotesPerWeight : VoteModelPlan.VotesPerWeight)
                        + " = " + want + "）");
                total += counts[i];
            }
            if (total != VoteModelPlan.MaxAttainable)
                errs.Add("全支持合计=" + total + "（应为 " + VoteModelPlan.MaxAttainable + "）");
            if (total > VoteModelPlan.ParliamentSeats)
                errs.Add("派系段合计 " + total + " > 条上格数 " + VoteModelPlan.ParliamentSeats);

            
            int[] starts = ParliamentSegmentStarts(all3);
            if (starts.Length != VoteUiData.Cells.Length + 1)
                errs.Add("段起点数组长=" + starts.Length + "（应为 12）");
            else
            {
                if (starts[0] != 0) errs.Add("段起点首项=" + starts[0] + "（应为 0）");
                if (starts[VoteUiData.Cells.Length] != total)
                    errs.Add("段起点末项=" + starts[VoteUiData.Cells.Length] + "（应 = 合计 " + total + "）");
                for (int i = 1; i < starts.Length; i++)
                    if (starts[i] < starts[i - 1]) errs.Add("段起点不是单调不降（第 " + i + " 项）");
                for (int i = 0; i < VoteUiData.Cells.Length; i++)
                {
                    int len = starts[i + 1] - starts[i];
                    if (len <= 0) continue;
                    int got = ParliamentFactionAt(starts[i], all3);
                    if (got != i)
                        errs.Add("第 " + starts[i] + " 格应属 " + Short(i) + "，实际 " + (got < 0 ? "未填(-1)" : Short(got)));
                    int outside = ParliamentFactionAt(starts[i + 1] - 1, all3);
                    if (outside != i)
                        errs.Add("段尾第 " + (starts[i + 1] - 1) + " 格应属 " + Short(i) + "，实际 "
                            + (outside < 0 ? "未填(-1)" : Short(outside)));
                }
                
                
                
                var all3b = new int?[VoteUiData.Cells.Length];
                for (int i = 0; i < all3b.Length; i++) all3b[i] = VoteModelPlan.AttitudeMax - 1;
                int total3b = ParliamentFilledCells(all3b);
                if (ParliamentFactionAt(total3b, all3b) != -1)
                    errs.Add("第 " + total3b + " 格（已填段之后）不是未填(-1)");
                if (ParliamentFactionAt(VoteModelPlan.ParliamentSeats - 1, all3b) != -1)
                    errs.Add("最后一格不是未填(-1)");
            }

            
            for (int att = VoteModelPlan.AttitudeMin; att <= VoteModelPlan.AttitudeMax; att++)
            {
                var one = new int?[VoteUiData.Cells.Length];
                for (int i = 0; i < one.Length; i++) one[i] = att;
                int seg = ParliamentFilledCells(one);
                int yes = VoteModelPlan.ParliamentYes(one);
                if (seg != yes)
                    errs.Add("态度 " + att + "：派系段合计 " + seg + " ≠ ParliamentYes " + yes);
                if (seg > VoteModelPlan.ParliamentSeats)
                    errs.Add("态度 " + att + "：派系段合计 " + seg + " 超出条上格数");
            }

            
            for (int chief = 0; chief < VoteModelPlan.CourtBloc4Count; chief++)
            {
                int[] seats = VoteModelPlan.CourtSeatBlocs(chief);
                for (int s = 0; s < seats.Length; s++)
                {
                    int got = CourtBlocAt(s, chief);
                    if (got != seats[s])
                        errs.Add("法院首席仓 " + chief + " 第 " + s + " 席：CourtBlocAt=" + got
                            + " ≠ CourtSeatBlocs=" + seats[s]);
                }
                if (CourtBlocAt(seats.Length, chief) != -1)
                    errs.Add("法院首席仓 " + chief + " 的第 12 席没有返回 -1");
            }
            return errs;
        }

        private static string Short(int faction)
        {
            if (faction < 0 || faction >= FactionShortNames.Length) return "?" + faction;
            return FactionShortNames[faction];
        }
    }
}
