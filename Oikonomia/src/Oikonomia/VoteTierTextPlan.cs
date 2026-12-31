using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    
















    internal static class VoteTierTextPlan
    {
        
        internal const int CellCount = 11;
        
        internal const int TierCount = 3;
        
        internal const int PhraseMaxChars = 6;

        









        internal static readonly string[,] Phrases = new string[,]
        {
            
            
            { "党鞭传话",   "党团沟通",   "派系协调" },   
            { "部委吹风",   "政策简报",   "专项咨询" },   
            { "闭门茶叙",   "竞选资助",   "选区拨款" },   
            { "青年聚会",   "舆论造势",   "议题资助" },   
            { "议会通气",   "地方人情",   "委任协调" },   
            { "爱国募捐",   "外围协调",   "专案合作" },   
            { "私人酒会",   "税制沟通",   "商界公关" },   
            { "沙龙邀约",   "社论背书",   "智库资助" },   
            { "咖啡会面",   "折中协商",   "议程协调" },   
            { "工会茶话",   "民生协商",   "基层动员" },   
            { "选区调研",   "地方补助",   "议程支持" },   
        };

        


        internal static readonly string[,] PhrasesEn = new string[,]
        {
            
            { "Whip Word",       "Party Talks",      "Faction Deal" },    
            { "Ministry Nod",    "Policy Brief",     "Pro Advice" },      
            { "Private Tea",     "Campaign Aid",     "Seat Grant" },      
            { "Youth Meet",      "Media Push",       "Issue Grant" },     
            { "Assembly Ear",    "Local Favour",     "Appointments" },    
            { "Patriot Fund",    "Outer Circle",     "Ad-hoc Deal" },     
            { "Drinks Night",    "Tax Talks",        "Business PR" },     
            { "Salon Invite",    "Editorial OK",     "Expert Grant" },    
            { "Coffee Chat",     "Halfway Deal",     "Agenda Align" },    
            { "Union Tea",       "Welfare Deal",     "Street Push" },     
            { "Seat Survey",     "Local Grant",      "Agenda Back" },     
        };

        


        internal static string[,] CurrentPhrases()
        {
            return L10n.Lang == "en" ? PhrasesEn : Phrases;
        }

        
        internal const float PhraseMaxUnits = 6f;

        
        internal static float TextUnits(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0f;
            float u = 0f;
            for (int i = 0; i < s.Length; i++) u += (s[i] < 0x80 ? 0.5f : 1f);
            return u;
        }

        
        internal static int SlotOfTier(int tier)
        {
            int[] tiers = VotePanelPlan.BribeTiers;
            for (int i = 0; i < tiers.Length; i++) if (tiers[i] == tier) return i;
            return -1;
        }

        
        internal static string Phrase(int cellIndex, int tier)
        {
            int slot = SlotOfTier(tier);
            if (cellIndex < 0 || cellIndex >= CellCount || slot < 0) return "";
            return CurrentPhrases()[cellIndex, slot] ?? "";
        }

        








        internal static string MainText(int cellIndex, int tier)
        {
            return Phrase(cellIndex, tier);
        }

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            if (Phrases.GetLength(0) != CellCount)
                errs.Add("三档文案表行数=" + Phrases.GetLength(0) + "（应 11 = 格数）");
            if (Phrases.GetLength(1) != TierCount)
                errs.Add("三档文案表列数=" + Phrases.GetLength(1) + "（应 3 = 档数）");
            
            int uiCells = VoteUiData.CellCount, mineCells = CellCount;
            if (uiCells != mineCells)
                errs.Add("VoteUiData.CellCount=" + uiCells + "（应 " + mineCells + "）");

            
            int[] tiers = VotePanelPlan.BribeTiers;
            if (tiers == null || tiers.Length != TierCount || tiers[0] != 1 || tiers[1] != 2 || tiers[2] != 4)
                errs.Add("三档不是 {1,2,4}（功能口径被改了？）");

            
            var all = new HashSet<string>(StringComparer.Ordinal);
            string[,] table = CurrentPhrases();
            for (int c = 0; c < CellCount; c++)
            {
                var mine = new HashSet<string>(StringComparer.Ordinal);
                for (int s = 0; s < TierCount; s++)
                {
                    string p = table[c, s] ?? "";
                    if (p.Length == 0) errs.Add("格 " + c + " 档 " + s + " 主文案为空");
                    
                    
                    if (TextUnits(p) > PhraseMaxUnits + 0.001f)
                        errs.Add("格 " + c + " 档 " + s + " 主文案 \"" + p + "\" 折合 " + TextUnits(p)
                            + " 个全角字 > " + PhraseMaxUnits + "（会溢出块宽 262）");
                    if (!mine.Add(p)) errs.Add("格 " + c + " 三档主文案有重复：" + p);
                    all.Add(p);
                }
            }
            if (all.Count != CellCount * TierCount)
                errs.Add("33 条主文案里有跨格重复（去重后只有 " + all.Count + " 条）");

            
            if (MainText(-1, 1).Length != 0) errs.Add("未选中时主文案=\"" + MainText(-1, 1) + "\"（应空串：不显示付 N 财富）");
            if (MainText(-1, 4).Length != 0) errs.Add("未选中时主文案(档4)=\"" + MainText(-1, 4) + "\"（应空串）");
            
            if (MainText(0, 1) != L10n.T("党鞭传话", "Whip Word"))
                errs.Add("格 0 档 1 主文案=" + MainText(0, 1) + "（应 党鞭传话 / Whip Word）");
            if (MainText(3, 4) != L10n.T("议题资助", "Issue Grant"))
                errs.Add("格 3 档 4 主文案=" + MainText(3, 4) + "（应 议题资助 / Issue Grant）");
            if (Phrase(99, 1).Length != 0) errs.Add("越界格应返回空串");
            if (Phrase(0, 7).Length != 0) errs.Add("越界档应返回空串");
            return errs;
        }
    }
}
