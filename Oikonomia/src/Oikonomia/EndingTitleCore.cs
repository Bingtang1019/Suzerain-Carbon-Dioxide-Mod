




































using System;

namespace Oikonomia
{
    internal static class EndingTitleCore
    {
        
        internal const string RuleNone = "none";
        internal const string RuleUnknown = "unknown";
        internal const string RuleP0 = "P0";
        internal const string RuleP1 = "P1";
        internal const string RuleP2 = "P2";
        internal const string RuleP3 = "P3";
        internal const string RuleP4 = "P4";
        internal const string RuleP5 = "P5";
        internal const string RuleP6 = "P6";

        
        internal const string TextP0 = "Dispensator Oikonomiae";
        internal const string TextP1 = "the Sordish Miracle";
        internal const string TextP2 = "Architect of Modern Sordland";
        internal const string TextP3 = "the Miracle Worker";
        internal const string TextP4 = "the Merchant-Statesman";
        internal const string TextP5 = "the Great Spendthrift";
        internal const string TextP6 = "the Fiscal Realist";

        
        internal const int BudgetFloor = -10;   
        internal const int IndicatorBoom = 2;   
        internal const int IndicatorGrow = 1;   
        internal const int TradeNeed = 10;      

        


        internal struct State
        {
            
            public bool? Miracle;
            
            public bool? SixProjects;
            
            public int? Indicator;
            
            public int TradeTrue;
            
            public int TradeUnknown;
            
            public int? Budget;
        }

        internal struct Decision
        {
            
            public string Rule;
            
            public string Text;
        }

        


        internal static bool? And(bool? a, bool? b)
        {
            if (a == false || b == false) return false;
            if (a == null || b == null) return null;
            return true;
        }

        private static bool? Ge(int? v, int k)
        {
            if (v == null) return null;
            return v.Value >= k;
        }

        private static bool? Le(int? v, int k)
        {
            if (v == null) return null;
            return v.Value <= k;
        }

        private static bool? Gt(int? v, int k)
        {
            if (v == null) return null;
            return v.Value > k;
        }

        




        internal static bool? TradeAtLeast(int trueCount, int unknown)
        {
            if (trueCount >= TradeNeed) return true;
            if (trueCount + unknown < TradeNeed) return false;
            return null;
        }

        internal static string TextOf(string rule)
        {
            if (rule == RuleP0) return TextP0;
            if (rule == RuleP1) return TextP1;
            if (rule == RuleP2) return TextP2;
            if (rule == RuleP3) return TextP3;
            if (rule == RuleP4) return TextP4;
            if (rule == RuleP5) return TextP5;
            if (rule == RuleP6) return TextP6;
            return null;
        }

        


        internal static Decision Decide(State s)
        {
            bool? p1 = s.Miracle;                                   
            bool? p2 = s.SixProjects;                                
            bool? p3 = Ge(s.Indicator, IndicatorBoom);               
            bool? p0 = And(And(p1, p2), And(p3, Gt(s.Budget, BudgetFloor)));   
            bool? p4 = TradeAtLeast(s.TradeTrue, s.TradeUnknown);     
            bool? p5 = Le(s.Budget, BudgetFloor);                    
            bool? p6 = And(Ge(s.Budget, 0), Ge(s.Indicator, IndicatorGrow));   

            string[] ids = { RuleP0, RuleP1, RuleP2, RuleP3, RuleP4, RuleP5, RuleP6 };
            bool?[] conds = { p0, p1, p2, p3, p4, p5, p6 };

            for (int i = 0; i < ids.Length; i++)
            {
                if (conds[i] == true)
                {
                    Decision hit;
                    hit.Rule = ids[i];
                    hit.Text = TextOf(ids[i]);
                    return hit;
                }
                if (conds[i] == null)
                {
                    
                    Decision unk;
                    unk.Rule = RuleUnknown;
                    unk.Text = null;
                    return unk;
                }
                
            }

            Decision none;
            none.Rule = RuleNone;
            none.Text = null;
            return none;
        }
    }
}
