using System;
using System.Collections.Generic;
using System.Text;

namespace Oikonomia
{
    
    internal enum RuleKind
    {
        
        PerTurnCondition
    }

    
    internal sealed class RuleDef
    {
        public RuleKind Kind;
        
        public string Id;
        
        public string Label;
        
        public string Condition;
        
        public int Delta;
        
        public string Group;
        
        public string Source;
        






        public string PreviewCondition;

        public override string ToString()
        {
            return Label + "(" + (Delta >= 0 ? "+" + Delta : Delta.ToString()) + ") ← " + Condition + "  [" + Source + "]";
        }
    }

    


















    internal static class RuleTable
    {
        




        public static List<RuleDef> PerTurnConditions()
        {
            var list = new List<RuleDef>();

            
            if (EconomyConfig.TaxOn)
            {
                list.Add(new RuleDef
                {
                    Kind = RuleKind.PerTurnCondition,
                    Id = "BaseGame.Situation_Economy_TaxEvasion",
                    Label = "逃税",
                    Condition = "BaseGame.Situation_Economy_TaxEvasion",
                    Delta = EconomyConfig.EffTaxEvasionDelta,
                    Source = "Economy.Tax.EvasionDelta"
                });
            }

            
            
            
            foreach (var fc in EconomyPatches.FixedCostList())
            {
                list.Add(fc);
            }

            
            
            
            return list;
        }

        





        public static string KnownGroupForLabel(string label)
        {
            return EconRules.KnownGroupForLabel(label);
        }

        
        public static string Describe()
        {
            var rules = PerTurnConditions();
            var cfg = EconRules.ParseCfg(EconomyConfig.PerTurnExtraConditionsRaw);
            int n = rules.Count + cfg.Count;
            if (n == 0) return "（无每回合条件词条）";
            var sb = new StringBuilder();
            for (int i = 0; i < rules.Count; i++)
            {
                if (sb.Length > 0) sb.Append(" · ");
                sb.Append(rules[i].Label).Append(rules[i].Delta >= 0 ? "+" : "").Append(rules[i].Delta);
            }
            for (int i = 0; i < cfg.Count; i++)
            {
                if (sb.Length > 0) sb.Append(" · ");
                sb.Append(cfg[i].Label).Append(cfg[i].Delta >= 0 ? "+" : "").Append(cfg[i].Delta);
            }
            return n + " 条：" + sb;
        }
    }
}
