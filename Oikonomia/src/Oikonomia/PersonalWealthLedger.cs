using System;
using System.Collections.Generic;

namespace Oikonomia
{
    








    internal static class PersonalWealthLedger
    {
        
        internal enum Birthplace
        {
            Unknown = 0,
            Impoverished = 1,   
            Middle = 2,         
            Wealthy = 3         
        }

        
        internal struct Entry
        {
            public string Rule;      
            public string Label;     
            public int Delta;        

            public Entry(string rule, string label, int delta)
            {
                Rule = rule; Label = label; Delta = delta;
            }
        }

        

        internal const int ShareNone = 0;
        internal const int ShareMarcel = 1;
        internal const int ShareTusk = 2;
        internal const int ShareSplit = 3;

        internal struct Context
        {
            public Birthplace Birthplace;
            public bool CampaignFinanceSigned;   

            
            
            public bool TuskBribed;
            
            public bool MarcelDeal;
            
            public bool MarcelKilled;
            
            public int SharesOwner;
            
            public bool CorruptionUntackled;
            



            public bool AntitrustEnacted;

            
            
            public bool TuskOut;
            
            public bool KorontiOut;
            
            public bool AvenOut;

            
            
            public bool WineryInvested;
            
            public bool AnricaInvested;
            
            public bool AnricaWonCup;
            
            public bool UnderhallInvested;
            
            public bool SecondMegaprojectUnderhall;
            
            public int FirstMegaBuilt;
            
            public int SecondMegaBuilt;
        }

        
        internal sealed class Result
        {
            
            public int Total;
            
            public int OpeningBonus;
            
            public int OneTimeBonus;
            
            public readonly List<Entry> Entries = new List<Entry>();

            public string DetailText()
            {
                if (Entries.Count == 0) return "";
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < Entries.Count; i++)
                {
                    if (i > 0) sb.Append('\n');
                    sb.Append(Entries[i].Delta >= 0 ? "+" : "");
                    sb.Append(Entries[i].Delta);
                    sb.Append(' ');
                    sb.Append(Entries[i].Label);
                }
                return sb.ToString();
            }
        }

        
        internal static Birthplace BirthplaceOf(string optionKey)
        {
            if (string.IsNullOrEmpty(optionKey)) return Birthplace.Unknown;
            
            
            
            if (optionKey.IndexOf("Impoverished", StringComparison.OrdinalIgnoreCase) >= 0) return Birthplace.Impoverished;
            if (optionKey.IndexOf("Deyr_Poor", StringComparison.OrdinalIgnoreCase) >= 0) return Birthplace.Impoverished;
            if (optionKey.IndexOf("Middle", StringComparison.OrdinalIgnoreCase) >= 0) return Birthplace.Middle;
            if (optionKey.IndexOf("Wealthy", StringComparison.OrdinalIgnoreCase) >= 0) return Birthplace.Wealthy;
            if (optionKey.IndexOf("Lachaven_Rich", StringComparison.OrdinalIgnoreCase) >= 0) return Birthplace.Wealthy;
            return Birthplace.Unknown;
        }

        



        internal static int OpeningDelta(Birthplace b)
        {
            switch (b)
            {
                case Birthplace.Impoverished: return 1;
                case Birthplace.Middle: return 2;
                case Birthplace.Wealthy: return 3;
                default: return 0;
            }
        }

        
        internal static int PerTurnDelta(Birthplace b)
        {
            switch (b)
            {
                case Birthplace.Middle: return 1;
                case Birthplace.Wealthy: return 3;
                default: return 0;
            }
        }

        


        internal static Result Compute(Context ctx, bool opening)
        {
            var r = new Result();

            
            if (opening) r.OpeningBonus = OpeningDelta(ctx.Birthplace);

            int dPT = PerTurnDelta(ctx.Birthplace);
            if (dPT != 0)
            {
                string rule = ctx.Birthplace == Birthplace.Middle ? "R2" : "R3";
                string label = ctx.Birthplace == Birthplace.Middle ? "明智的投资策略" : "家族产业稳定分红";
                r.Entries.Add(new Entry(rule, label, dPT));
            }

            
            if (ctx.CampaignFinanceSigned)
                r.Entries.Add(new Entry("R5", "对公职人员的合法补贴", 1));

            
            if (ctx.TuskBribed && !ctx.TuskOut)
            {
                int d = ctx.SharesOwner == ShareTusk ? 7 : 3;
                r.Entries.Add(new Entry("R6", "图斯克的分红如期而至......", d));
            }

            
            bool korontiOut = ctx.KorontiOut || ctx.MarcelKilled;   
            if (ctx.MarcelDeal && !korontiOut)
            {
                int d = ctx.SharesOwner == ShareMarcel ? 5 : 2;
                r.Entries.Add(new Entry("R7", "科龙蒂的合作一如既往......", d));
            }

            
            if (ctx.CorruptionUntackled && ((ctx.TuskBribed && !ctx.TuskOut) || (ctx.MarcelDeal && !ctx.KorontiOut)))
                r.Entries.Add(new Entry("R10", "政治献金闻风而来......", 5));

            
            
            
            
            
            if (ctx.AntitrustEnacted && (ctx.TuskBribed || ctx.MarcelDeal))
                r.Entries.Add(new Entry("R16", "寡头们的律师团开始行动......", -2));

            
            if (ctx.WineryInvested) r.Entries.Add(new Entry("R11", "酒庄酿造出的收益", 1));

            
            if (ctx.AnricaInvested)
            {
                r.Entries.Add(new Entry("R12", "球队带来的商业收益", 2));
                if (ctx.AnricaWonCup) r.OneTimeBonus += 10;
            }

            
            
            
            
            
            
            if (ctx.UnderhallInvested)
            {
                const int Base = 3;      
                const int PerExtraMega = 2;   
                int firstExtra = ctx.FirstMegaBuilt > 1 ? (ctx.FirstMegaBuilt - 1) : 0;
                int secondBuilt = ctx.SecondMegaprojectUnderhall ? ctx.SecondMegaBuilt : 0;
                int d = Base + PerExtraMega * (firstExtra + secondBuilt);
                r.Entries.Add(new Entry("R13", "安德霍尔的工程回报......", d));
            }

            
            
            
            if (ctx.TuskOut && ctx.KorontiOut && ctx.AvenOut)
                r.Entries.Add(new Entry("R15", "洛森伯格已于锁链之下......", 25));

            r.Total = r.OpeningBonus + r.OneTimeBonus;
            for (int i = 0; i < r.Entries.Count; i++) r.Total += r.Entries[i].Delta;
            return r;
        }
    }
}
