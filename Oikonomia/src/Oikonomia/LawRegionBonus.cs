using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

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

        
        
        
        internal static readonly LawBonusRule[] Rules =
        {
            new LawBonusRule(
                "tourism",                       
                TourismFlag,                     
                new[] { 0, 1, 2 },               
                1,                               
                TourismStamp,                    
                TourismWhy),                     
        };

        
        internal const int DefaultRegionCount = 3;

        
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

        





        internal static void ForgetMemory()
        {
            
        }

        
        
        
        














        internal static LawBonusVerdict Decide(LawBonusRule rule, Tri flag, Tri stamp, bool enabled)
        {
            if (rule == null) return LawBonusVerdict.NotTriggered;
            if (!enabled) return LawBonusVerdict.Disabled;
            if (stamp == Tri.True) return LawBonusVerdict.AlreadyApplied;
            if (stamp == Tri.Unknown) return LawBonusVerdict.StampUnknown;
            if (flag == Tri.Unknown) return LawBonusVerdict.FlagUnknown;
            if (flag == Tri.False) return LawBonusVerdict.NotTriggered;
            return LawBonusVerdict.Applied;
        }

        






        internal static LawBonusStep[] Plan(IList<LawBonusRule> rules, Func<string, Tri> readBool, bool enabled)
        {
            if (rules == null || rules.Count == 0) return new LawBonusStep[0];
            var list = new List<LawBonusStep>(rules.Count);
            for (int i = 0; i < rules.Count; i++)
            {
                var r = rules[i];
                if (r == null) continue;
                Tri flag = Tri.Unknown, stamp = Tri.Unknown;
                if (enabled && !string.IsNullOrEmpty(r.Flag) && readBool != null)
                    flag = readBool(r.Flag);
                if (enabled && !string.IsNullOrEmpty(r.Stamp) && readBool != null)
                    stamp = readBool(r.Stamp);
                list.Add(new LawBonusStep
                {
                    Rule = r,
                    Verdict = Decide(r, flag, stamp, enabled),
                    Instructions = ""
                });
            }
            return list.ToArray();
        }

        
        
        
        
        internal static string NumInstr(string name, int value)
        {
            return "Variable[\"" + name + "\"] = " + value.ToString(CultureInfo.InvariantCulture) + ";";
        }

        
        internal static string BoolInstr(string name, bool value)
        {
            return "Variable[\"" + name + "\"] = " + (value ? "true" : "false") + ";";
        }

        








        internal static string BuildInstructions(LawBonusRule rule, string[] regionVars, int[] current)
        {
            if (rule == null || regionVars == null || current == null) return "";
            if (rule.Regions == null || rule.Regions.Length == 0) return "";
            if (current.Length < regionVars.Length) return "";

            var sb = new StringBuilder();
            for (int k = 0; k < rule.Regions.Length; k++)
            {
                int idx = rule.Regions[k];
                if (idx < 0 || idx >= regionVars.Length) return "";     
                string name = regionVars[idx];
                if (string.IsNullOrEmpty(name)) return "";
                sb.Append(NumInstr(name, current[idx] + rule.Delta));
            }
            if (!string.IsNullOrEmpty(rule.Stamp)) sb.Append(BoolInstr(rule.Stamp, true));
            return sb.ToString();
        }

        
        
        
        internal const string Tag = "[OI][regionbonus] ";

        
        internal static string AppliedLog(LawBonusRule rule, string[] labels)
        {
            if (rule == null) return Tag + "触发（规则为空，不发放）";
            int n = rule.Regions == null ? 0 : rule.Regions.Length;
            string cnt = n == 3 ? "三地区"
                       : (n.ToString(CultureInfo.InvariantCulture) + " 个地区");
            return Tag + "触发 flag=" + rule.Flag + " ⇒ " + cnt + "各 "
                 + (rule.Delta >= 0 ? "+" : "") + rule.Delta.ToString(CultureInfo.InvariantCulture)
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
            var sb = new StringBuilder(Tag);
            int n = Math.Min(labels.Length, Math.Min(before.Length, after.Length));
            for (int i = 0; i < n; i++)
            {
                if (i > 0) sb.Append(" ｜ ");
                sb.Append(labels[i]).Append(' ')
                  .Append(before[i].ToString(CultureInfo.InvariantCulture)).Append('→')
                  .Append(after[i].ToString(CultureInfo.InvariantCulture));
            }
            sb.Append(" ok=").Append(ok ? "True" : "False");
            return sb.ToString();
        }

        
        
        
        









        internal static string SelfCheck(int regionCount)
        {
            var errs = new List<string>();
            if (Rules.Length == 0) errs.Add("S1 规则表为空");
            for (int i = 0; i < Rules.Length; i++)
            {
                var r = Rules[i];
                if (r == null) { errs.Add("S1 第 " + i + " 行为 null"); continue; }
                if (string.IsNullOrEmpty(r.Id)) errs.Add("S1 第 " + i + " 行 Id 为空");
                if (string.IsNullOrEmpty(r.Flag)) errs.Add("S1 " + r.Id + " Flag 为空");
                if (string.IsNullOrEmpty(r.Stamp)) errs.Add("S1 " + r.Id + " Stamp 为空");
                if (r.Delta == 0) errs.Add("S5 " + r.Id + " Delta=0（永不发放）");
                for (int j = i + 1; j < Rules.Length; j++)
                {
                    var o = Rules[j];
                    if (o == null) continue;
                    if (!string.IsNullOrEmpty(r.Id) && string.Equals(r.Id, o.Id, StringComparison.Ordinal))
                        errs.Add("S2 Id 重复：" + r.Id);
                    if (!string.IsNullOrEmpty(r.Stamp) && string.Equals(r.Stamp, o.Stamp, StringComparison.Ordinal))
                        errs.Add("S3 Stamp 重复：" + r.Stamp);
                }
                for (int j = 0; j < Rules.Length; j++)
                {
                    var o = Rules[j];
                    if (o == null || i == j) continue;
                    if (!string.IsNullOrEmpty(r.Stamp) && string.Equals(r.Stamp, o.Flag, StringComparison.Ordinal))
                        errs.Add("S3 Stamp 与另一条的 Flag 同名：" + r.Stamp);
                }
                if (r.Regions == null || r.Regions.Length == 0) errs.Add("S4 " + r.Id + " 没有目标地区");
                else
                {
                    for (int k = 0; k < r.Regions.Length; k++)
                    {
                        int idx = r.Regions[k];
                        if (idx < 0 || idx >= regionCount)
                            errs.Add("S4 " + r.Id + " 地区下标越界：" + idx + "（应 0.." + (regionCount - 1) + "）");
                        for (int m = k + 1; m < r.Regions.Length; m++)
                            if (r.Regions[m] == idx) errs.Add("S4 " + r.Id + " 地区下标重复：" + idx);
                    }
                }
            }
            return errs.Count == 0 ? "" : string.Join("；", errs.ToArray());
        }

        
        internal static string Describe()
        {
            var sb = new StringBuilder();
            sb.Append("规则 ").Append(Rules.Length).Append(" 条");
            for (int i = 0; i < Rules.Length; i++)
            {
                var r = Rules[i];
                sb.Append(" ｜").Append(r.Why)
                  .Append(" ⇒ 地区[").Append(string.Join(",", Array.ConvertAll(r.Regions, x => x.ToString(CultureInfo.InvariantCulture)))).Append("]")
                  .Append(" 各 +").Append(r.Delta)
                  .Append(" 标记=").Append(r.Stamp);
            }
            return sb.ToString();
        }
    }
}
