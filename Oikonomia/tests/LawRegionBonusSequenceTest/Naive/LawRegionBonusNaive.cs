using System;
using System.Collections.Generic;












namespace Oikonomia
{
    internal sealed class LawBonusRule
    {
        internal string Id;
        internal string Flag;
        internal int[] Regions;
        internal int Delta;
        internal string Stamp;
        internal string Why;

        internal LawBonusRule(string id, string flag, int[] regions, int delta, string stamp, string why)
        {
            Id = id; Flag = flag; Regions = regions; Delta = delta; Stamp = stamp; Why = why;
        }
    }

    internal enum LawBonusVerdict
    {
        Disabled = 0,
        NotTriggered = 1,
        FlagUnknown = 2,
        AlreadyApplied = 3,
        StampUnknown = 4,
        Applied = 5
    }

    internal sealed class LawBonusStep
    {
        internal LawBonusRule Rule;
        internal LawBonusVerdict Verdict;
        internal string Instructions;
        internal bool Writes { get { return !string.IsNullOrEmpty(Instructions); } }
    }

    internal static class LawRegionBonus
    {
        internal const string TourismFlag = "BaseGame.Policy_Economy_TourismAct";
        internal const string TourismStamp = "BaseGame.OI_TourismLawRegionBonus";
        internal const string TourismWhy = "旅游及文化保护法";
        internal const int DefaultRegionCount = 3;

        internal static readonly LawBonusRule[] Rules =
        {
            new LawBonusRule("tourism", TourismFlag, new[] { 0, 1, 2 }, 1, TourismStamp, TourismWhy),
        };

        
        private static readonly HashSet<string> _mem = new HashSet<string>(StringComparer.Ordinal);

        internal static string[] StampNames()
        {
            var a = new string[Rules.Length];
            for (int i = 0; i < Rules.Length; i++) a[i] = Rules[i].Stamp;
            return a;
        }

        internal static string[] FlagNames()
        {
            var a = new string[Rules.Length];
            for (int i = 0; i < Rules.Length; i++) a[i] = Rules[i].Flag;
            return a;
        }

        
        internal static void ForgetMemory() { _mem.Clear(); }

        
        internal static LawBonusVerdict Decide(LawBonusRule rule, Tri flag, Tri stamp, bool enabled)
        {
            if (rule == null) return LawBonusVerdict.NotTriggered;
            if (_mem.Contains(rule.Id)) return LawBonusVerdict.AlreadyApplied;
            if (flag == Tri.Unknown) return LawBonusVerdict.FlagUnknown;
            if (flag == Tri.False) return LawBonusVerdict.NotTriggered;
            return LawBonusVerdict.Applied;
        }

        
        internal static LawBonusStep[] Plan(IList<LawBonusRule> rules, Func<string, Tri> readBool, bool enabled)
        {
            var r = Rules[0];
            Tri flag = readBool == null ? Tri.Unknown : readBool(TourismFlag);
            LawBonusVerdict v = Decide(r, flag, Tri.False, true);
            
            if (v == LawBonusVerdict.Applied) _mem.Add(r.Id);
            return new[]
            {
                new LawBonusStep
                {
                    Rule = r,
                    Verdict = v,
                    Instructions = ""
                }
            };
        }

        internal static string NumInstr(string name, int value)
        {
            return "Variable[\"" + name + "\"] = " + value.ToString(System.Globalization.CultureInfo.InvariantCulture) + ";";
        }

        internal static string BoolInstr(string name, bool value)
        {
            return "Variable[\"" + name + "\"] = " + (value ? "true" : "false") + ";";
        }

        
        internal static string BuildInstructions(LawBonusRule rule, string[] regionVars, int[] current)
        {
            if (rule == null || regionVars == null || current == null) return "";
            var sb = new System.Text.StringBuilder();
            for (int k = 0; k < rule.Regions.Length; k++)
            {
                int idx = rule.Regions[k];
                if (idx < 0 || idx >= regionVars.Length) return "";
                sb.Append(regionVars[idx]).Append(" += ").Append(rule.Delta)
                  .Append("; ");
            }
            return sb.ToString();
        }

        
        internal const string Tag = "[OI][regionbonus] ";

        internal static string AppliedLog(LawBonusRule rule, string[] labels)
        {
            if (rule == null) return Tag + "触发（规则为空，不发放）";
            int n = rule.Regions == null ? 0 : rule.Regions.Length;
            string cnt = n == 3 ? "三地区" : (n.ToString() + " 个地区");
            return Tag + "触发 flag=" + rule.Flag + " ⇒ " + cnt + "各 "
                 + (rule.Delta >= 0 ? "+" : "") + rule.Delta
                 + (labels != null && labels.Length > 0 ? "（" + string.Join(" / ", labels) + "）" : "");
        }

        internal static string SkipLog(LawBonusRule rule)
        {
            if (rule == null) return Tag + "已发放 ⇒ 跳过";
            return Tag + "已发放（标记=1）⇒ 跳过｜标记=" + rule.Stamp + " 规则=" + rule.Why;
        }

        internal static string UnknownLog(LawBonusRule rule, LawBonusVerdict v)
        {
            string what = v == LawBonusVerdict.StampUnknown
                ? "读不到**标记**（=未知，不是「未发放」）"
                : "读不到 flag（=未知，不是 false）";
            string name = v == LawBonusVerdict.StampUnknown
                ? (rule == null ? "?" : rule.Stamp)
                : (rule == null ? "?" : rule.Flag);
            return Tag + what + " name=" + name + " ⇒ 本次不发放（Unknown）";
        }

        internal static string NotTriggeredLog(LawBonusRule rule)
        {
            return Tag + "flag=false（法案未生效/被否决）⇒ 不发放｜flag=" + (rule == null ? "?" : rule.Flag);
        }

        internal static string DisabledLog()
        {
            return Tag + "cfg [Economy.Regions] LawRegionBonus=false ⇒ 不参与（本行只打一次）";
        }

        internal static string DeltaLog(string[] labels, int[] before, int[] after, bool ok)
        {
            if (labels == null || before == null || after == null) return Tag + "ok=" + ok;
            var sb = new System.Text.StringBuilder(Tag);
            int n = Math.Min(labels.Length, Math.Min(before.Length, after.Length));
            for (int i = 0; i < n; i++)
            {
                if (i > 0) sb.Append(" ｜ ");
                sb.Append(labels[i]).Append(' ').Append(before[i]).Append('→').Append(after[i]);
            }
            sb.Append(" ok=").Append(ok ? "True" : "False");
            return sb.ToString();
        }

        internal static string SelfCheck(int regionCount) { return ""; }

        internal static string Describe()
        {
            return "规则 " + Rules.Length + " 条（BEFORE 模型：内存闩、无标记、无 cfg）";
        }
    }
}
