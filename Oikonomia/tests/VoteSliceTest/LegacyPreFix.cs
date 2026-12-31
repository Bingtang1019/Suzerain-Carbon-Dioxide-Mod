using System;
using System.Text;

namespace VoteSliceTest
{
    











    internal static class LegacyPreFix
    {
        internal sealed class Card
        {
            internal string Name;
            internal string Title;
            internal string Visible;
            internal int Cell;    
            internal int Bloc;    
        }

        internal static readonly Card[] Cards = new Card[]
        {
            new Card { Name = "Gloria Tory",    Title = "USP · 保守派 · 3 票",            Visible = "", Cell = 1,  Bloc = 0 },
            new Card { Name = "Symon Holl",     Title = "USP · 中间派 · 2 票",            Visible = "", Cell = 2,  Bloc = 0 },
            new Card { Name = "Lucian Galade",  Title = "USP · 雷恩派（我方自造）· 3 票", Visible = "", Cell = 3,  Bloc = 0 },
            new Card { Name = "Albin Clavin",   Title = "USP · 激进派 · 2 票",            Visible = "", Cell = 4,  Bloc = 0 },
            new Card { Name = "Kesaro Kibener", Title = "NFP · 保守派 · 2 票",            Visible = "", Cell = 5,  Bloc = 0 },
            new Card { Name = "Remus Holstron", Title = "NFP · 激进派 · 2 票",            Visible = "", Cell = 6,  Bloc = 0 },
            new Card { Name = "Didier Meye",    Title = "PFJP · 保守派 · 2 票",           Visible = "", Cell = 7,  Bloc = 0 },
            new Card { Name = "Frens Ricter",   Title = "PFJP · 中间派 · 2 票",           Visible = "", Cell = 8,  Bloc = 0 },
            new Card { Name = "Katarina Horten",Title = "PFJP · 无所属 · 1 票",           Visible = "", Cell = 9,  Bloc = 0 },
            new Card { Name = "Manoly Suheil",  Title = "PFJP · 激进派 · 1 票",           Visible = "", Cell = 10, Bloc = 0 },
            new Card { Name = "Bernard Circas", Title = "独立议员 · 1 票",                Visible = "", Cell = 11, Bloc = 0 },
        };

        internal static int CardCount { get { return Cards.Length; } }

        internal static string ApprovalCharName(int idx)
        {
            return "OI_ApprovalChar_" + Cards[idx].Name.Replace(" ", "");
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

        internal static string CellVar(string decreeName, int i)
        {
            return "BaseGame.OI_Cell_" + ShortDecree(decreeName) + "_" + i;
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
                sb.Append("\"CharacterTitleOverride\":\"").Append(Cards[idx].Title).Append("\"");
                sb.Append("}}");
            }
            return sb.ToString();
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
                sb.Append("\"Id\":\"0x010000CA0000D2").Append(seq.ToString("X2")).Append("\",");
                sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decree Approvals/").Append(k + 1).Append("\",");
                sb.Append("\"IsWIP\":false,\"Notes\":\"Oikonomia 态度\",");
                sb.Append("\"NameInDatabase\":\"").Append("OI_Approval_").Append(decreeName).Append("_").Append(k + 1).Append("\"");
                sb.Append(sp);
                sb.Append(",\"DecreeApprovalProperties\":{");
                sb.Append("\"DecreeApprovalCharacter\":\"").Append(ApprovalCharName(k)).Append("\",");
                sb.Append("\"DecreeApprovalConditions\":[");
                sb.Append("{\"Approval\":1,\"Condition\":\"").Append(CellVar(decreeName, k + 1)).Append(" == true\"},");
                sb.Append("{\"Approval\":-1,\"Condition\":\"").Append(CellVar(decreeName, k + 1)).Append(" == false\"},");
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
                sb.Append("\"OI_Approval_").Append(decreeName).Append("_").Append(k + 1).Append("\"");
            }
            return sb.ToString();
        }

        

        internal static string CostTextLine(int? yes, int? court)
        {
            return "议会 " + (yes.HasValue ? yes.Value.ToString() : "?") + "/21"
                 + " · 门槛 11"
                 + " · 法院 " + (court.HasValue ? court.Value.ToString() : "?") + "/11";
        }

        internal static string ComposeCostText(string original, string voteLine)
        {
            string keep = original ?? "";
            int cut = keep.IndexOf("议会 ", StringComparison.Ordinal);
            if (cut >= 0) keep = keep.Substring(0, cut);
            keep = keep.TrimEnd('\n', '\r', ' ');
            if (keep.Length == 0) return voteLine ?? "";
            return keep + "\n" + (voteLine ?? "");
        }
    }
}
