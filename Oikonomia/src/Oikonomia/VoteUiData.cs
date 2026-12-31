using System;
using System.Collections.Generic;
using System.Text;

namespace Oikonomia
{
    









    internal sealed class VoteCellDef
    {
        
        internal readonly string Id;
        
        internal readonly string Group;
        
        internal readonly int Weight;

        internal VoteCellDef(string id, string group, int weight)
        {
            Id = id; Group = group; Weight = weight;
        }
    }

    













    internal sealed class VoteCardDef
    {
        
        internal readonly string Name;
        
        internal readonly string Visible;
        
        internal readonly int Cell;
        
        internal readonly int Bloc;

        internal VoteCardDef(string name, string visible, int cell, int bloc)
        {
            Name = name; Visible = visible ?? ""; Cell = cell; Bloc = bloc;
        }

        
        internal bool IsCourt { get { return Bloc > 0; } }
    }

    






















    internal static class VoteUiData
    {
        
        
        internal const int CellCount = 11;
        
        internal const int SeatTotal = 21;
        
        internal const int PassThreshold = 11;
        
        internal const int CourtSeats = 11;
        
        internal const int CourtThreshold = 6;

        
        internal const int CardCount = 10;
        
        internal const int RepCardCount = 6;
        
        internal const int JudgeCardCount = 4;

        
        
        
        
        
        
        
        
        
        
        
        
        internal const int ApprovalRecordBandFirst = 0xD2;
        
        internal const int ApprovalRecordBandCount = 3;
        
        internal const int ApprovalRecordPerBand = 255;
        
        internal const int ApprovalRecordCapacity = ApprovalRecordBandCount * ApprovalRecordPerBand;

        
        internal static string ApprovalRecordId(int seq)
        {
            int idx = seq - 1;
            if (idx < 0) idx = 0;
            int band = ApprovalRecordBandFirst + idx / ApprovalRecordPerBand;
            int within = idx % ApprovalRecordPerBand + 1;
            return "0x010000CA0000" + band.ToString("X2") + within.ToString("X2");
        }

        
        internal const string CellVarPrefix = "BaseGame.OI_Cell_";
        
        internal const string CourtCellVarPrefix = "BaseGame.OI_CourtCell_";

        







        internal const int ProbeDecreeIndex = 10;

        



        internal static string ProbeErrorMessage
        {
            get { return L10n.T("【探针】当前预算 {BaseGame.GovernmentBudget}", "[Probe] Current budget {BaseGame.GovernmentBudget}"); }
        }

        
        internal const string ProbeErrorCondition = "1 == 1";

        

        






        internal static string GateParliamentMessage
        {
            get { return L10n.T("议会以简单多数否决了对该总统令的授权申请", "The Assembly rejected the authorisation request for this decree by simple majority"); }
        }

        
        internal static string GateCourtMessage
        {
            get { return L10n.T("最高法院裁定该法令违宪。", "The Supreme Court has ruled this decree unconstitutional."); }
        }

        









        internal static string GatePassCondition(string decreeName)
        {
            return "BaseGame.Policy_Law_Decree_Weaker == true && " + PassVar(decreeName) + " ~= true";
        }

        







        internal static string GateCourtCondition(string decreeName)
        {
            return "(BaseGame.Policy_Law_Decree_Weaker == true || (BaseGame.Policy_Law_Decree_Weaker == false && BaseGame.Policy_Law_Decree_Stronger == false)) && "
                + CourtVar(decreeName) + " ~= true";
        }

        

        














        internal static readonly VoteCellDef[] Cells = new VoteCellDef[]
        {
            
            new VoteCellDef("USP-C",  "USP",  3),
            new VoteCellDef("USP-M",  "USP",  2),
            new VoteCellDef("USP-U",  "USP",  3),
            new VoteCellDef("USP-R",  "USP",  2),
            new VoteCellDef("NFP-C",  "NFP",  2),
            new VoteCellDef("NFP-R",  "NFP",  2),
            new VoteCellDef("PFJP-C", "PFJP", 2),
            new VoteCellDef("PFJP-M", "PFJP", 2),
            new VoteCellDef("PFJP-U", "PFJP", 1),
            new VoteCellDef("PFJP-R", "PFJP", 1),
            new VoteCellDef("IND",    "IND",  1),
        };

        
        internal static int WeightSum()
        {
            int s = 0;
            for (int i = 0; i < Cells.Length; i++) s += Cells[i].Weight;
            return s;
        }

        
        internal static int CardWeightSum()
        {
            int s = 0;
            for (int i = 0; i < Cards.Length; i++)
                if (!Cards[i].IsCourt && Cards[i].Cell >= 1 && Cards[i].Cell <= Cells.Length)
                    s += Cells[Cards[i].Cell - 1].Weight;
            return s;
        }

        
        internal static int IndexOf(string cellId)
        {
            for (int i = 0; i < Cells.Length; i++)
                if (string.Equals(Cells[i].Id, cellId, StringComparison.Ordinal)) return i;
            return -1;
        }

        
        internal static bool GroupCovers(string group, int cellIndex)
        {
            if (cellIndex < 0 || cellIndex >= Cells.Length) return false;
            
            if (string.Equals(group, "USP", StringComparison.Ordinal)
                && string.Equals(Cells[cellIndex].Id, "USP-U", StringComparison.Ordinal)) return false;
            return string.Equals(Cells[cellIndex].Group, group, StringComparison.Ordinal);
        }

        

        
        
        
        
        
        
        
        
        
        
        
        
        internal const string VisibleOrso =
            "BaseGameSupport.Codex_Characters_SupremeCourt_OrsoHawker == true";
        internal const string VisibleHeron =
            "BaseGameSupport.Codex_Characters_SupremeCourt_HeronGaraci == true || BaseGameSupport.Codex_Characters_SupremeCourt_HeronGaraci_ChiefJustice == true";
        internal const string VisibleEdmonds =
            "BaseGameSupport.Codex_Characters_SupremeCourt_IsabelEdmonds == true";
        internal const string VisibleNia =
            "BaseGameSupport.Codex_Characters_Cabinet_NiaMorgna == true";

        

















        internal static readonly VoteCardDef[] Cards = new VoteCardDef[]
        {
            
            
            new VoteCardDef("Gloria Tory",     "", 1,  0),   
            new VoteCardDef("Albin Clavin",    "", 4,  0),   
            new VoteCardDef("Frens Ricter",    "", 8,  0),   
            new VoteCardDef("Manoly Suheil",   "", 10, 0),   
            new VoteCardDef("Kesaro Kibener",  "", 5,  0),   
            new VoteCardDef("Remus Holstron",  "", 6,  0),   
            
            new VoteCardDef("Orso Hawker",    VisibleOrso,    0, 1),
            new VoteCardDef("Heron Garaci",   VisibleHeron,   0, 1),
            new VoteCardDef("Isabel Edmonds", VisibleEdmonds, 0, 2),
            new VoteCardDef("Nia Morgna",     VisibleNia,     0, 3),
        };

        

        
        internal const int CourtBlocCount = 3;
        
        internal static readonly int[] CourtBlocPol = new int[] { -2, 0, 2 };
        








        internal static readonly int[] CourtBribeCap = new int[] { 2, 1, 1 };

        
        
        
        internal static readonly int[] CourtNominalOrso = new int[] { 5, 3, 3 };
        internal static readonly int[] CourtAttainOrso = new int[] { 3, 3, 3 };
        internal static readonly int[] CourtNominalGaraci = new int[] { 4, 4, 3 };
        internal static readonly int[] CourtAttainGaraci = new int[] { 4, 4, 3 };
        internal static readonly int[] CourtNominalGrecer = new int[] { 3, 5, 3 };
        internal static readonly int[] CourtAttainGrecer = new int[] { 3, 5, 3 };

        





        internal const string CourtChiefGrecer = "BaseGameSupport.Codex_Characters_StateFigures_OvidGrecer_ChiefJustice";
        internal const string CourtChiefGaraci = "BaseGameSupport.Codex_Characters_SupremeCourt_HeronGaraci_ChiefJustice";
        
        internal const string CourtChiefHawker = "BaseGameSupport.Codex_Characters_SupremeCourt_OrsoHawker";

        internal static int PickCourtWeightSet(bool grecer, bool garaci, bool hawker)
        {
            if (grecer) return 2;
            if (garaci) return 1;
            return 0;   
        }

        






        internal static int CourtBribeBonus(int blocIndex, int bribe)
        {
            if (blocIndex < 0 || blocIndex >= CourtBribeCap.Length) return 0;
            if (bribe <= 0) return 0;
            int cap = CourtBribeCap[blocIndex];
            return bribe < cap ? bribe : cap;
        }

        

        
        internal static string ShortDecree(string decreeName)
        {
            const string p = "Decree_OI_";
            if (decreeName != null && decreeName.StartsWith(p, StringComparison.Ordinal))
                return decreeName.Substring(p.Length);
            if (decreeName != null && decreeName.StartsWith("Decree_", StringComparison.Ordinal))
                return decreeName.Substring("Decree_".Length);
            return decreeName ?? "";
        }

        
        internal static string CellVar(string decreeName, int cellIndex1Based)
        {
            return CellVarPrefix + ShortDecree(decreeName) + "_" + cellIndex1Based;
        }

        
        internal static string CourtCellVar(string decreeName, int blocIndex1Based)
        {
            return CourtCellVarPrefix + ShortDecree(decreeName) + "_" + blocIndex1Based;
        }

        


        internal static string CardVar(string decreeName, int cardIndex)
        {
            VoteCardDef c = Cards[cardIndex];
            return c.IsCourt ? CourtCellVar(decreeName, c.Bloc) : CellVar(decreeName, c.Cell);
        }

        
        internal static string YesVar(string decreeName) { return "BaseGame.OI_Yes_" + ShortDecree(decreeName); }
        
        internal static string CourtVar(string decreeName) { return "BaseGame.OI_Court_" + ShortDecree(decreeName); }
        
        internal static string PassVar(string decreeName) { return "BaseGame.OI_Pass_" + ShortDecree(decreeName); }
        
        internal static string VotedVar(string decreeName) { return "BaseGame.OI_Voted_" + ShortDecree(decreeName); }
        
        internal static string BribeVar(string decreeName, string group)
        {
            return "BaseGame.OI_Bribe_" + ShortDecree(decreeName) + "_" + group;
        }

        


        internal static string ApprovalCharName(int idx)
        {
            return "OI_ApprovalChar_" + Cards[idx].Name.Replace(" ", "");
        }

        
        internal static string ApprovalEntityName(string decreeName, int idx1Based)
        {
            return "OI_Approval_" + decreeName + "_" + idx1Based;
        }

        

        




        internal static string ApprovalCharsJson(string storyPackFragment)
        {
            var sb = new StringBuilder();
            string sp = storyPackFragment ?? "";
            for (int idx = 0; idx < Cards.Length; idx++)
            {
                if (idx > 0) sb.Append(',');
                sb.Append("{");
                sb.Append("\"Id\":\"0x010000CA0000D1").Append((idx + 1).ToString("X2")).Append("\",");
                sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decree Approvals/").Append(idx + 1).Append("\",");
                sb.Append("\"IsWIP\":false,\"Notes\":\"Oikonomia 态度卡\",");
                sb.Append("\"NameInDatabase\":\"").Append(ApprovalCharName(idx)).Append("\"");
                sb.Append(sp);
                sb.Append(",\"DecreeApprovalCharacterProperties\":{");
                sb.Append("\"Character\":\"").Append(Cards[idx].Name).Append("\",");
                sb.Append("\"Condition\":\"").Append(Cards[idx].Visible).Append("\",");
                sb.Append("\"CharacterTitleOverride\":\"\"");   
                sb.Append("}}");
            }
            return sb.ToString();
        }

        

        







        internal static string ApproveCond(string decreeName, int idx)
        {
            return CardVar(decreeName, idx) + " == true";
        }

        
        internal static string RejectCond(string decreeName, int idx)
        {
            return CardVar(decreeName, idx) + " == false";
        }

        



        internal static string ApprovalsJson(string decreeName, int seqStart, string storyPackFragment)
        {
            var sb = new StringBuilder();
            string sp = storyPackFragment ?? "";
            for (int k = 0; k < Cards.Length; k++)
            {
                int seq = seqStart + k;
                if (k > 0) sb.Append(',');
                sb.Append("{");
                sb.Append("\"Id\":\"").Append(ApprovalRecordId(seq)).Append("\",");
                sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decree Approvals/").Append(k + 1).Append("\",");
                sb.Append("\"IsWIP\":false,\"Notes\":\"Oikonomia 态度\",");
                sb.Append("\"NameInDatabase\":\"").Append(ApprovalEntityName(decreeName, k + 1)).Append("\"");
                sb.Append(sp);
                sb.Append(",\"DecreeApprovalProperties\":{");
                sb.Append("\"DecreeApprovalCharacter\":\"").Append(ApprovalCharName(k)).Append("\",");
                sb.Append("\"DecreeApprovalConditions\":[");
                sb.Append("{\"Approval\":1,\"Condition\":\"").Append(ApproveCond(decreeName, k)).Append("\"},");
                sb.Append("{\"Approval\":-1,\"Condition\":\"").Append(RejectCond(decreeName, k)).Append("\"},");
                sb.Append("{\"Approval\":0,\"Condition\":\"\"}");
                sb.Append("]}}");
            }
            return sb.ToString();
        }

        
        internal static string DecreeApprovalNames(string decreeName)
        {
            var sb = new StringBuilder();
            for (int k = 0; k < Cards.Length; k++)
            {
                if (k > 0) sb.Append(',');
                sb.Append("\"").Append(ApprovalEntityName(decreeName, k + 1)).Append("\"");
            }
            return sb.ToString();
        }

        

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (Cells.Length != CellCount)
                errs.Add("格数=" + Cells.Length + "（应为 " + CellCount + "）");
            int sum = WeightSum();
            if (sum != SeatTotal)
                errs.Add("权重合计=" + sum + "（应为 " + SeatTotal + "）");
            
            
            int half = (WeightSum() + 1) / 2;
            if (PassThreshold != half)
                errs.Add("门槛=" + PassThreshold + "（应为 ⌈" + sum + "/2⌉ = " + half + "）");

            
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < Cells.Length; i++)
            {
                if (!ids.Add(Cells[i].Id)) errs.Add("格 id 重复：" + Cells[i].Id);
                if (Cells[i].Weight <= 0) errs.Add("格 " + Cells[i].Id + " 权重非正：" + Cells[i].Weight);
            }

            
            if (Cards.Length != CardCount)
                errs.Add("卡数=" + Cards.Length + "（应为 " + CardCount + "）");
            int rep = 0, court = 0;
            var names = new HashSet<string>(StringComparer.Ordinal);
            var entityNames = new HashSet<string>(StringComparer.Ordinal);
            var cellUsed = new HashSet<int>();
            for (int i = 0; i < Cards.Length; i++)
            {
                if (!names.Add(Cards[i].Name)) errs.Add("人物重复：" + Cards[i].Name);
                if (!entityNames.Add(ApprovalCharName(i))) errs.Add("人物实体名重复：" + ApprovalCharName(i));
                if (Cards[i].IsCourt)
                {
                    court++;
                    if (Cards[i].Bloc < 1 || Cards[i].Bloc > CourtBlocCount)
                        errs.Add("卡 " + Cards[i].Name + " 的法院仓越界：" + Cards[i].Bloc);
                }
                else
                {
                    rep++;
                    if (Cards[i].Cell < 1 || Cards[i].Cell > Cells.Length)
                        errs.Add("卡 " + Cards[i].Name + " 的议会格越界：" + Cards[i].Cell);
                    else if (!cellUsed.Add(Cards[i].Cell))
                        errs.Add("议会格被两张卡占用：" + Cells[Cards[i].Cell - 1].Id);
                }
            }
            if (rep != RepCardCount) errs.Add("代表卡=" + rep + "（应为 " + RepCardCount + "）");
            if (court != JudgeCardCount) errs.Add("法官卡=" + court + "（应为 " + JudgeCardCount + "）");

            
            
            int courtHalf = (CourtSeats + 1) / 2;
            if (CourtThreshold != courtHalf)
                errs.Add("法院门槛=" + CourtThreshold + "（应为 ⌈" + CourtSeats + "/2⌉ = " + courtHalf + "）");
            if (CourtBribeCap.Length != CourtBlocCount)
                errs.Add("贿赂封顶数组长=" + CourtBribeCap.Length + "（应为 " + CourtBlocCount + "）");
            if (CourtBlocPol.Length != CourtBlocCount)
                errs.Add("三仓政治坐标数组长=" + CourtBlocPol.Length + "（应为 " + CourtBlocCount + "）");
            if (CourtNominalOrso.Length != CourtBlocCount || CourtAttainOrso.Length != CourtBlocCount
                || CourtNominalGaraci.Length != CourtBlocCount || CourtAttainGaraci.Length != CourtBlocCount
                || CourtNominalGrecer.Length != CourtBlocCount || CourtAttainGrecer.Length != CourtBlocCount)
                errs.Add("三套权重表的数组长不等于 " + CourtBlocCount);
            else
            {
                if (ArrSum(CourtNominalOrso) != CourtSeats) errs.Add("奥索表名义合计=" + ArrSum(CourtNominalOrso));
                if (ArrSum(CourtNominalGaraci) != CourtSeats) errs.Add("赫伦表名义合计=" + ArrSum(CourtNominalGaraci));
                if (ArrSum(CourtNominalGrecer) != CourtSeats) errs.Add("格雷瑟表名义合计=" + ArrSum(CourtNominalGrecer));
                for (int b = 0; b < CourtBlocCount; b++)
                {
                    if (CourtAttainOrso[b] > CourtNominalOrso[b]) errs.Add("奥索表 仓" + (b + 1) + " 可争取 > 名义");
                    if (CourtAttainGaraci[b] > CourtNominalGaraci[b]) errs.Add("赫伦表 仓" + (b + 1) + " 可争取 > 名义");
                    if (CourtAttainGrecer[b] > CourtNominalGrecer[b]) errs.Add("格雷瑟表 仓" + (b + 1) + " 可争取 > 名义");
                }
            }

            
            {
                if (ApprovalRecordCapacity < 640)
                    errs.Add("审批记录 Id 容量=" + ApprovalRecordCapacity + "（应 ≥ 640 = 64×10）");
                var recIds = new HashSet<string>(StringComparer.Ordinal);
                for (int seq = 1; seq <= 640; seq++)
                {
                    string id = ApprovalRecordId(seq);
                    if (id.Length != 18)
                    {
                        errs.Add("审批记录 Id 长度≠18：seq=" + seq + " ⇒ " + id + "（" + id.Length + "）");
                        break;
                    }
                    bool hexOk = id[0] == '0' && id[1] == 'x';
                    for (int k = 2; k < id.Length && hexOk; k++)
                    {
                        char c = id[k];
                        hexOk = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
                    }
                    if (!hexOk) { errs.Add("审批记录 Id 不是 0x+16hex：" + id); break; }
                    if (!recIds.Add(id)) { errs.Add("审批记录 Id 重复：" + id + "（seq=" + seq + "）"); break; }
                }
                if (ApprovalRecordId(1) != "0x010000CA0000D201")
                    errs.Add("审批记录 Id(seq=1)=" + ApprovalRecordId(1) + "（既有 D201 须逐字不变）");
                if (ApprovalRecordId(130) != "0x010000CA0000D282")
                    errs.Add("审批记录 Id(seq=130)=" + ApprovalRecordId(130) + "（既有 D282 须逐字不变）");
                if (ApprovalRecordId(256) != "0x010000CA0000D301")
                    errs.Add("审批记录 Id(seq=256)=" + ApprovalRecordId(256) + "（应 D301）");
                if (ApprovalRecordId(640) != "0x010000CA0000D482")
                    errs.Add("审批记录 Id(seq=640)=" + ApprovalRecordId(640) + "（应 D482）");
                for (int i = 0; i < Cards.Length; i++)
                {
                    string cid = "0x010000CA0000D1" + (i + 1).ToString("X2");
                    if (recIds.Contains(cid)) errs.Add("审批记录 Id 与人物卡 Id 撞号：" + cid);
                }
            }
            return errs;
        }

        private static int ArrSum(int[] a)
        {
            int s = 0;
            for (int i = 0; i < a.Length; i++) s += a[i];
            return s;
        }
    }
}
