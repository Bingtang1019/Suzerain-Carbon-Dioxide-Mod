using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    

































    internal static class VoteModelPlan
    {
        
        
        
        
        
        
        

        
        internal const int ParliamentSeats = 250;

        
        internal const int VotesPerWeight = 12;

        
        internal const int IndVotesPerWeight = 10;

        
        internal const int WeightTotal = 21;

        
        internal const int MaxAttainable = 250;

        
        internal const int ParliamentThreshold = 126;

        
        internal static int Majority(int seats)
        {
            if (seats <= 0) return 0;
            return seats / 2 + 1;
        }

        
        
        internal const int AttitudeMin = -4;
        
        internal const int AttitudeMax = 4;
        
        internal const int AttitudeCount = 9;

        


        internal static readonly string[] AttitudeNamesZh = new string[]
        {
            "极力反对",   
            "大加挞伐",   
            "略有不满",   
            "兴致缺缺",   
            "漠不关心",   
            "审慎支持",   
            "乐见其成",   
            "公开褒扬",   
            "全力支持",   
        };

        

        internal static readonly string[] AttitudeNamesEn = new string[]
        {
            "Strongly Opposed",       
            "Harshly Critical",       
            "Slightly Displeased",    
            "Unenthusiastic",         
            "Indifferent",            
            "Cautiously Supportive",  
            "Favourably Inclined",    
            "Openly Praised",         
            "Fully Supportive",       
        };

        
        internal static string[] AttitudeNames
        {
            get { return L10n.Lang == "en" ? AttitudeNamesEn : AttitudeNamesZh; }
        }

        




        internal static readonly string[] CourtAttitudeNamesZh = new string[]
        {
            "原则否决",   
            "高度戒备",   
            "倾向阻拦",   
            "疑虑加深",   
            "有待裁量",   
            "轻微保留",   
            "倾向放行",   
            "整体认可",   
            "高度背书",   
        };

        
        internal static readonly string[] CourtAttitudeNamesEn = new string[]
        {
            "Rejects on Principle",  
            "Highly Wary",           
            "Leans to Block",        
            "Growing Doubt",         
            "For Deliberation",      
            "Minor Reservations",    
            "Leans to Allow",        
            "Broadly Approves",      
            "Strong Endorsement",    
        };

        
        internal static string[] CourtAttitudeNames
        {
            get { return L10n.Lang == "en" ? CourtAttitudeNamesEn : CourtAttitudeNamesZh; }
        }

        




        internal static readonly int[] VotesPerWeightByAttitude = new int[]
        {
            0,   
            0,   
            0,   
            0,   
            1,   
            3,   
            7,   
            10,  
            12,  
        };

        




        internal static readonly int[] IndVotesPerWeightByAttitude = new int[]
        {
            0,   
            0,   
            0,   
            0,   
            1,   
            3,   
            6,   
            8,   
            10,  
        };

        
        internal static readonly int IndCellIndex = FindIndCell();

        private static int FindIndCell()
        {
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
                if (string.Equals(VoteUiData.Cells[i].Id, "IND", StringComparison.Ordinal)) return i;
            return VoteUiData.Cells.Length - 1;
        }

        
        internal static bool IsIndCell(int cell)
        {
            return cell == IndCellIndex;
        }

        
        internal static int ClampAttitude(int attitude)
        {
            if (attitude < AttitudeMin) return AttitudeMin;
            if (attitude > AttitudeMax) return AttitudeMax;
            return attitude;
        }

        
        internal static int AttitudeIndex(int attitude)
        {
            return ClampAttitude(attitude) - AttitudeMin;
        }

        
        internal static int VotesPerWeightFor(int attitude)
        {
            return VotesPerWeightByAttitude[AttitudeIndex(attitude)];
        }

        


        internal static int VotesPerWeightForCell(int cell, int attitude)
        {
            if (IsIndCell(cell)) return IndVotesPerWeightByAttitude[AttitudeIndex(attitude)];
            return VotesPerWeightByAttitude[AttitudeIndex(attitude)];
        }

        



        internal static int CellVotes(int weight, int attitude)
        {
            if (weight <= 0) return 0;
            return weight * VotesPerWeightFor(attitude);
        }

        
        internal static int CellVotesForCell(int cell, int attitude)
        {
            if (cell < 0 || cell >= VoteUiData.Cells.Length) return 0;
            int w = VoteUiData.Cells[cell].Weight;
            if (w <= 0) return 0;
            return w * VotesPerWeightForCell(cell, attitude);
        }

        
        internal static string AttitudeName(int attitude)
        {
            return AttitudeNames[AttitudeIndex(attitude)];
        }

        
        internal static string CourtAttitudeName(int attitude)
        {
            return CourtAttitudeNames[AttitudeIndex(attitude)];
        }

        
        internal static string AttitudeBadge(int attitude)
        {
            
            return L10n.T("【", "[") + AttitudeName(attitude) + L10n.T("】", "]");
        }

        
        internal static string CourtAttitudeBadge(int attitude)
        {
            
            return L10n.T("【", "[") + CourtAttitudeName(attitude) + L10n.T("】", "]");
        }

        






        internal static int AttitudeTone(int attitude)
        {
            return ClampAttitude(attitude);
        }

        
        




        internal static int ParliamentYes(int?[] attitudes)
        {
            if (attitudes == null) return 0;
            int n = Math.Min(attitudes.Length, VoteUiData.Cells.Length);
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                if (!attitudes[i].HasValue) continue;
                
                sum += CellVotesForCell(i, attitudes[i].Value);
            }
            return sum;
        }

        
        internal static bool AllKnown(int?[] attitudes)
        {
            if (attitudes == null) return false;
            if (attitudes.Length < VoteUiData.Cells.Length) return false;
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
                if (!attitudes[i].HasValue) return false;
            return true;
        }

        
        internal static bool ParliamentPasses(int yesVotes)
        {
            return yesVotes >= ParliamentThreshold;
        }

        
        internal static bool ParliamentPassesTri(int? yesVotes)
        {
            return yesVotes.HasValue && ParliamentPasses(yesVotes.Value);
        }

        
        internal static int CellMaxVotes(int weight)
        {
            return weight <= 0 ? 0 : weight * VotesPerWeight;
        }

        
        internal static int CellMaxVotesForCell(int cell)
        {
            if (cell < 0 || cell >= VoteUiData.Cells.Length) return 0;
            int w = VoteUiData.Cells[cell].Weight;
            if (w <= 0) return 0;
            return w * (IsIndCell(cell) ? IndVotesPerWeight : VotesPerWeight);
        }

        
        internal static int AttainableFromWeights()
        {
            int s = 0;
            for (int i = 0; i < VoteUiData.Cells.Length; i++) s += CellMaxVotesForCell(i);
            return s;
        }

        
        
        internal const string AttitudeVarPrefix = "BaseGame.OI_Att_";

        


        internal static string AttitudeVar(string decreeName, int cellIndex1Based)
        {
            return AttitudeVarPrefix + VoteUiData.ShortDecree(decreeName ?? "") + "_"
                 + cellIndex1Based.ToString(CultureInfo.InvariantCulture);
        }

        










        internal const string AttitudeBaseVarPrefix = "BaseGame.OI_AttBase_";

        
        internal static string AttitudeBaseVar(string decreeName, int cellIndex1Based)
        {
            return AttitudeBaseVarPrefix + VoteUiData.ShortDecree(decreeName ?? "") + "_"
                 + cellIndex1Based.ToString(CultureInfo.InvariantCulture);
        }

        
        
        
        internal struct ParliamentBarModel
        {
            
            internal int Total;
            
            internal int Filled;
            
            internal int Threshold;
            
            internal bool Known;
        }

        internal static ParliamentBarModel ParliamentBar(int? yesVotes)
        {
            return new ParliamentBarModel
            {
                Total = ParliamentSeats,
                Threshold = ParliamentThreshold,
                Filled = yesVotes.HasValue ? ClampInt(yesVotes.Value, ParliamentSeats) : 0,
                Known = yesVotes.HasValue,
            };
        }

        
        internal static bool ParliamentCellFilled(ParliamentBarModel m, int i)
        {
            return m.Known && i >= 0 && i < m.Total && i < m.Filled;
        }

        
        internal static bool ParliamentCellIsThreshold(ParliamentBarModel m, int i)
        {
            return m.Threshold > 0 && i == m.Threshold - 1;
        }

        
        internal static bool ParliamentThresholdCleared(ParliamentBarModel m)
        {
            return m.Known && m.Filled >= m.Threshold;
        }

        
        
        

        
        internal const int CourtBloc4Count = 4;

        
        internal static readonly string[] CourtBloc4NamesZh = new string[]
        {
            "守旧（强硬）", "守旧（投机）", "中间", "改革",
        };

        

        internal static readonly string[] CourtBloc4NamesEn = new string[]
        {
            "Traditionalist (Hardline)", "Traditionalist (Opportunist)", "Centrist", "Reformist",
        };

        
        internal static string[] CourtBloc4Names
        {
            get { return L10n.Lang == "en" ? CourtBloc4NamesEn : CourtBloc4NamesZh; }
        }

        
        internal static readonly int[] CourtBloc4Seats = new int[] { 3, 2, 3, 3 };

        
        internal static int CourtBloc4SeatSum()
        {
            int s = 0;
            for (int i = 0; i < CourtBloc4Seats.Length; i++) s += CourtBloc4Seats[i];
            return s;
        }

        
        internal static int LegacyBlocOf(int bloc4)
        {
            switch (bloc4)
            {
                case 0: return 0;   
                case 1: return 0;   
                case 2: return 1;   
                case 3: return 2;   
                default: return -1;
            }
        }

        




        internal static int ChiefJusticeBloc4(bool grecer, bool garaci, bool hawker)
        {
            if (grecer) return 2;   
            if (garaci) return 1;   
            return 0;               
        }

        
        internal static string ChiefJusticeFaction(bool grecer, bool garaci, bool hawker)
        {
            return CourtBloc4Names[ChiefJusticeBloc4(grecer, garaci, hawker)];
        }

        






        internal static int[] CourtSeatBlocs(int chiefBloc4)
        {
            int chief = (chiefBloc4 < 0 || chiefBloc4 >= CourtBloc4Count) ? 0 : chiefBloc4;
            var seats = new List<int>(VoteUiData.CourtSeats);
            for (int b = 0; b < CourtBloc4Count; b++)
            {
                int n = CourtBloc4Seats[b] - (b == chief ? 1 : 0);   
                for (int k = 0; k < n; k++) seats.Add(b);
            }
            seats.Add(chief);                                       
            return seats.ToArray();
        }

        
        



        internal static int CourtBribeCapOf(int bloc4)
        {
            int legacy = LegacyBlocOf(bloc4);
            if (legacy < 0) return 0;
            return VoteUiData.CourtBribeCap[legacy];
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            if (ParliamentSeats != 250) errs.Add("议会席数=" + ParliamentSeats + "（人类逐字：250）");
            {
                int vpw = VotesPerWeight, indVpw = IndVotesPerWeight;
                if (vpw != 12) errs.Add("非 IND 每权重最高票=" + vpw + "（人类 2026-12-26：12）");
                if (indVpw != 10) errs.Add("IND 每权重最高票=" + indVpw + "（人类 2026-12-26：10）");
            }
            if (WeightTotal != VoteUiData.WeightSum())
                errs.Add("权重合计=" + WeightTotal + " ≠ 11 格权重和 " + VoteUiData.WeightSum());
            if (AttainableFromWeights() != MaxAttainable)
                errs.Add("上限=" + AttainableFromWeights() + "（人类 2026-12-26：250 = 20×12 + 10）");
            int maj = Majority(ParliamentSeats);
            if (ParliamentThreshold != maj)
                errs.Add("门槛=" + ParliamentThreshold + "（应为 250 的过半 = " + maj + "）");
            if (MaxAttainable > ParliamentSeats)
                errs.Add("上限 " + MaxAttainable + " > 席数 " + ParliamentSeats);
            if (MaxAttainable != ParliamentSeats)
                errs.Add("上限 " + MaxAttainable + " ≠ 席数 " + ParliamentSeats + "（2.18.0-CTP.1：上限恰 = 250）");
            
            {
                int indIdx = IndCellIndex;
                if (indIdx < 0 || indIdx >= VoteUiData.Cells.Length)
                    errs.Add("IND 下标越界：" + indIdx);
                else
                {
                    if (!string.Equals(VoteUiData.Cells[indIdx].Id, "IND", StringComparison.Ordinal))
                        errs.Add("IND 下标 " + indIdx + " 那一格 Id=" + VoteUiData.Cells[indIdx].Id + "（应 IND）");
                    if (VoteUiData.Cells[indIdx].Weight != 1)
                        errs.Add("IND 那一格权重=" + VoteUiData.Cells[indIdx].Weight + "（应 1）");
                }
            }

            
            int cntLocal = AttitudeCount;      
            if (cntLocal != 9) errs.Add("档数=" + cntLocal + "（人类 2026-12-26：9 档）");
            {
                int lo = AttitudeMin, hi = AttitudeMax, cnt = AttitudeCount;
                if (lo != -4 || hi != 4) errs.Add("态度值域=" + lo + ".." + hi + "（应 −4..+4）");
                if (hi - lo + 1 != cnt) errs.Add("值域长度 " + (hi - lo + 1) + " ≠ 档数 " + cnt);
            }
            if (AttitudeNames.Length != AttitudeCount)
                errs.Add("议会态度名个数=" + AttitudeNames.Length + "（应为 " + AttitudeCount + "）");
            if (CourtAttitudeNames.Length != AttitudeCount)
                errs.Add("法院态度名个数=" + CourtAttitudeNames.Length + "（应为 " + AttitudeCount + "）");
            if (VotesPerWeightByAttitude.Length != AttitudeCount)
                errs.Add("态度票表长度=" + VotesPerWeightByAttitude.Length + "（应为 " + AttitudeCount + "）");
            else
            {
                int last = -1;
                for (int i = 0; i < AttitudeCount; i++)
                {
                    int v = VotesPerWeightByAttitude[i];
                    if (v < 0 || v > VotesPerWeight)
                        errs.Add("态度 " + (i + AttitudeMin) + " 的每权重票=" + v + " 越界 [0," + VotesPerWeight + "]");
                    if (v < last) errs.Add("态度票表不是单调不减：第 " + i + " 项 " + v + " < 前一项 " + last);
                    last = v;
                }
                
                int[] want = new int[] { 0, 0, 0, 0, 1, 3, 7, 10, 12 };
                int[] wantInd = new int[] { 0, 0, 0, 0, 1, 3, 6, 8, 10 };
                for (int i = 0; i < AttitudeCount; i++)
                {
                    if (VotesPerWeightByAttitude[i] != want[i])
                        errs.Add("（非 IND）态度 " + (i + AttitudeMin) + " 的每权重票=" + VotesPerWeightByAttitude[i]
                               + "（人类 2026-12-26 应为 " + want[i] + "）");
                    if (i < IndVotesPerWeightByAttitude.Length && IndVotesPerWeightByAttitude[i] != wantInd[i])
                        errs.Add("（IND）态度 " + (i + AttitudeMin) + " 的每权重票=" + IndVotesPerWeightByAttitude[i]
                               + "（人类 2026-12-26 应为 " + wantInd[i] + "）");
                }
                if (IndVotesPerWeightByAttitude.Length != AttitudeCount)
                    errs.Add("IND 票表长度=" + IndVotesPerWeightByAttitude.Length + "（应为 " + AttitudeCount + "）");
                if (VotesPerWeightByAttitude[AttitudeIndex(AttitudeMax)] != VotesPerWeight)
                    errs.Add("全支持不是全票（应为 " + VotesPerWeight + "）");
                if (IndVotesPerWeightByAttitude[AttitudeIndex(AttitudeMax)] != IndVotesPerWeight)
                    errs.Add("IND 全支持=" + IndVotesPerWeightByAttitude[AttitudeIndex(AttitudeMax)]
                        + "（应为 " + IndVotesPerWeight + " = 10 位独立议员）");
                if (VotesPerWeightByAttitude[AttitudeIndex(AttitudeMin)] != 0)
                    errs.Add("极力反对不是 0 票");
                if (IndVotesPerWeightByAttitude[AttitudeIndex(AttitudeMin)] != 0)
                    errs.Add("IND 极力反对不是 0 票");
                
                for (int i = 0; i < AttitudeCount && i < AttitudeNames.Length && i < CourtAttitudeNames.Length; i++)
                    if (string.Equals(AttitudeNames[i], CourtAttitudeNames[i], StringComparison.Ordinal))
                        errs.Add("议会名与法院名在第 " + i + " 档重复：" + AttitudeNames[i]);
            }
            for (int i = 0; i < AttitudeNames.Length; i++)
                if (string.IsNullOrEmpty(AttitudeNames[i])) errs.Add("议会态度名第 " + i + " 项为空");
            for (int i = 0; i < CourtAttitudeNames.Length; i++)
                if (string.IsNullOrEmpty(CourtAttitudeNames[i])) errs.Add("法院态度名第 " + i + " 项为空");

            
            if (CourtBloc4Names.Length != CourtBloc4Count)
                errs.Add("法院 4 仓名个数=" + CourtBloc4Names.Length + "（应为 " + CourtBloc4Count + "）");
            if (CourtBloc4Seats.Length != CourtBloc4Count)
                errs.Add("法院 4 仓席数数组长=" + CourtBloc4Seats.Length + "（应为 " + CourtBloc4Count + "）");
            else
            {
                if (CourtBloc4SeatSum() != VoteUiData.CourtSeats)
                    errs.Add("法院 4 仓合计=" + CourtBloc4SeatSum() + "（应为 " + VoteUiData.CourtSeats + "）");
                int[] want = new int[] { 3, 2, 3, 3 };
                for (int b = 0; b < CourtBloc4Count; b++)
                    if (CourtBloc4Seats[b] != want[b])
                        errs.Add("4 仓第 " + b + " 仓席数=" + CourtBloc4Seats[b] + "（人类逐字：3/2/3/3）");
            }
            for (int chief = 0; chief < CourtBloc4Count; chief++)
            {
                int[] seats = CourtSeatBlocs(chief);
                if (seats.Length != VoteUiData.CourtSeats)
                    errs.Add("首席仓 " + chief + " 的座位表长=" + seats.Length + "（应为 " + VoteUiData.CourtSeats + "）");
                else if (seats[seats.Length - 1] != chief)
                    errs.Add("首席仓 " + chief + " 的单点不在最后一席");
                var cnt = new int[CourtBloc4Count];
                for (int i = 0; i < seats.Length; i++)
                    if (seats[i] >= 0 && seats[i] < CourtBloc4Count) cnt[seats[i]]++;
                for (int b = 0; b < CourtBloc4Count; b++)
                    if (cnt[b] != CourtBloc4Seats[b])
                        errs.Add("首席仓 " + chief + " 的 4 仓计数 " + b + "=" + cnt[b]
                               + "（应为 " + CourtBloc4Seats[b] + "）");
            }
            return errs;
        }

        private static int ClampInt(int v, int total)
        {
            if (v < 0) return 0;
            if (v > total) return total;
            return v;
        }
    }
}
