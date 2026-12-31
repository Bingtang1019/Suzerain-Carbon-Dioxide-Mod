using System;

namespace Oikonomia
{
    










    internal static class PreU185Plan
    {
        
        internal static readonly string[,] Phrases = new string[,]
        {
            
            { "老臣情面",   "元老授意",   "高层交易" },   
            { "专业背书",   "数据口径",   "项目经费" },   
            { "私下问问",   "人情往来",   "重金打点" },   
            { "新锐引荐",   "媒体造势",   "改革基金" },   
            { "党内说情",   "选区好处",   "人事安排" },   
            { "民族大义",   "军警预算",   "强硬承诺" },   
            { "商界饭局",   "减税承诺",   "商业大单" },   
            { "智库邀约",   "专栏吹风",   "政治捐款" },   
            { "寒暄几句",   "折中方案",   "台面交易" },   
            { "议题共鸣",   "劳工承诺",   "改革红利" },   
            { "小笔资助",   "地方项目",   "一笔巨款" },   
        };

        



        internal static string Phrase(int cellIndex, int tier)
        {
            int[] tiers = VotePanelPlan.BribeTiers;
            int slot = -1;
            for (int i = 0; i < tiers.Length; i++) if (tiers[i] == tier) slot = i;
            if (cellIndex < 0 || cellIndex >= VoteTierTextPlan.CellCount || slot < 0) return "";
            return Phrases[cellIndex, slot] ?? "";
        }

        
        internal static string MainText(int cellIndex, int tier)
        {
            return Phrase(cellIndex, tier);
        }
    }
}
