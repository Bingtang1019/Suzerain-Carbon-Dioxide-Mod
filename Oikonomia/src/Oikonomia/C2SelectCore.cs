
















using System;
using System.Collections.Generic;

namespace Oikonomia
{
    
    internal static class C2Scope
    {
        
        public static string[] SplitPrefixes(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return new string[0];
            var parts = raw.Split(new[] { '|', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            var outp = new List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                var q = parts[i] == null ? "" : parts[i].Trim();
                if (q.Length > 0) outp.Add(q);
            }
            return outp.ToArray();
        }

        




        public static bool Match(string nameInDatabase, string prefixList, out string family)
        {
            family = "";
            if (string.IsNullOrEmpty(nameInDatabase)) return false;
            var toks = SplitPrefixes(prefixList);
            for (int i = 0; i < toks.Length; i++)
            {
                if (nameInDatabase.IndexOf(toks[i], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    family = toks[i];
                    return true;
                }
            }
            return false;
        }
    }

    
    internal struct C2Limits
    {
        public int Min;
        public int Max;

        public string Describe() { return "min=" + Min + " max=" + Max; }
    }

    



    internal sealed class C2Selection
    {
        private readonly List<int> _picked = new List<int>();
        private readonly List<int> _legal = new List<int>();

        
        public int Min = 1;
        
        public int Max = 9;
        
        public int OptionCount;

        public int Count { get { return _picked.Count; } }
        public IReadOnlyList<int> Picked { get { return _picked; } }
        
        public IReadOnlyList<int> Legal { get { return _legal; } }
        public int LegalCount { get { return _legal.Count; } }

        public bool Contains(int index) { return _picked.Contains(index); }

        








        public bool HasIndex(int index)
        {
            for (int i = 0; i < _legal.Count; i++) if (_legal[i] == index) return true;
            return false;
        }

        
        public void Reset(int optionCount, C2Limits limits)
        {
            _picked.Clear();
            OptionCount = optionCount;
            Min = limits.Min;
            Max = limits.Max;
            _legal.Clear();
            for (int i = 0; i < optionCount; i++) _legal.Add(i);
        }

        



        public void Reset(IList<int> legal, int optionCount, C2Limits limits)
        {
            _picked.Clear();
            OptionCount = optionCount;
            Min = limits.Min;
            Max = limits.Max;
            _legal.Clear();
            if (legal != null)
            {
                for (int i = 0; i < legal.Count; i++)
                {
                    int v = legal[i];
                    if (v < 0) continue;
                    if (optionCount > 0 && v >= optionCount) continue;
                    if (!_legal.Contains(v)) _legal.Add(v);
                }
            }
            if (_legal.Count == 0)
            {
                for (int i = 0; i < optionCount; i++) _legal.Add(i);
            }
            _legal.Sort();
        }

        





        public int Restore(IList<int> picks, out int dropped)
        {
            dropped = 0;
            if (picks == null) return 0;
            int kept = 0;
            for (int i = 0; i < picks.Count; i++)
            {
                int v = picks[i];
                if (!HasIndex(v) || _picked.Contains(v)) { dropped++; continue; }
                _picked.Add(v);
                kept++;
            }
            return kept;
        }

        
        public string LegalText()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append('[');
            for (int i = 0; i < _legal.Count; i++) { if (i > 0) sb.Append(','); sb.Append(_legal[i]); }
            sb.Append(']');
            return sb.ToString();
        }

        




        public string TryPick(int index, out string why)
        {
            why = "";
            if (index < 0 || !HasIndex(index)) { why = "索引非法（index=" + index + " 选项数=" + OptionCount + " 合法下标=" + LegalText() + "）"; return "bad-index"; }
            if (_picked.Contains(index)) { why = "该项已选过（幂等：不再执行它的指令）"; return "dup"; }
            if (Max <= 0) { why = "本页上限为 0（配置异常）⇒ 拒绝"; return "full"; }
            if (_picked.Count >= Max) { why = "已达上限 " + Max + " 项 ⇒ 拒绝"; return "full"; }
            _picked.Add(index);
            why = "已选 " + _picked.Count + "/" + Max;
            return "ok";
        }

        
        public bool CanConfirm(out string why)
        {
            why = "";
            if (_picked.Count < Min) { why = "至少选 " + Min + " 项（当前 " + _picked.Count + " 项）"; return false; }
            if (Max > 0 && _picked.Count > Max) { why = "超过上限 " + Max + " 项（当前 " + _picked.Count + " 项）"; return false; }
            why = "已选 " + _picked.Count + "/" + Max + " ⇒ 可确认";
            return true;
        }

        




        public string ConfirmText(string template)
        {
            string t = string.IsNullOrEmpty(template) ? "确认上述选择" : template;
            string n = _picked.Count.ToString();
            if (t.IndexOf("{n}", StringComparison.Ordinal) >= 0) return t.Replace("{n}", n);
            return t + "（已选 " + n + " 项）";
        }

        
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("已选=").Append(_picked.Count).Append('/').Append(Max).Append(" 下限=").Append(Min);
            sb.Append(" 项=[");
            for (int i = 0; i < _picked.Count; i++) { if (i > 0) sb.Append(','); sb.Append(_picked[i]); }
            sb.Append(']');
            return sb.ToString();
        }
    }

    
    internal static class C2Plan
    {
        public const int DefaultMin = 1;
        public const int DefaultMax = 9;

        




        public static C2Limits Limits(int optionCount, int cfgMin, int cfgMax)
        {
            if (optionCount <= 0) return new C2Limits { Min = 0, Max = 0 };

            int wantMax = cfgMax < 1 || cfgMax > 99 ? DefaultMax : cfgMax;
            int wantMin = cfgMin < 1 || cfgMin > 99 ? DefaultMin : cfgMin;

            int max = wantMax;
            if (max > optionCount) max = optionCount;
            if (max < 1) max = 1;

            int min = wantMin;
            if (min > max) min = max;
            if (min < 1) min = 1;

            return new C2Limits { Min = min, Max = max };
        }
    }

    
    
    
    
    
    
    
    
    
    
    
    
    

    
    internal struct C2BudgetCost
    {
        
        public int Delta;
        
        public int Hits;
        
        public string Evidence;

        public bool Found { get { return Hits > 0; } }

        public string Describe()
        {
            if (!Found) return "无预算语句 ⇒ 成本记 0";
            return "净变化 " + (Delta >= 0 ? "+" : "") + Delta + "（" + Hits + " 条：" + Evidence + "）";
        }
    }

    
    internal static class C2BudgetRule
    {
        
        public const string BudgetVar = "BaseGame.GovernmentBudget";
        
        public const string BudgetToken = "GovernmentBudget";

        






        public static C2BudgetCost Parse(string instruction)
        {
            var cost = new C2BudgetCost();
            if (string.IsNullOrEmpty(instruction)) return cost;

            int from = 0;
            while (from < instruction.Length)
            {
                int at = instruction.IndexOf(BudgetToken, from, StringComparison.OrdinalIgnoreCase);
                if (at < 0) break;
                int p = at + BudgetToken.Length;
                while (p < instruction.Length && IsSpace(instruction[p])) p++;

                
                if (p + 1 >= instruction.Length) break;
                char op = instruction[p];
                if ((op != '+' && op != '-') || instruction[p + 1] != '=') { from = p; continue; }
                p += 2;
                while (p < instruction.Length && IsSpace(instruction[p])) p++;

                int numSign = 1;
                if (p < instruction.Length && (instruction[p] == '+' || instruction[p] == '-'))
                {
                    if (instruction[p] == '-') numSign = -1;
                    p++;
                    while (p < instruction.Length && IsSpace(instruction[p])) p++;
                }

                int digits = 0;
                long value = 0;
                while (p < instruction.Length && instruction[p] >= '0' && instruction[p] <= '9')
                {
                    value = value * 10 + (instruction[p] - '0');
                    p++;
                    digits++;
                    if (value > 1000000) break;      
                }
                if (digits == 0) { from = p; continue; }

                int delta = (int)((op == '-' ? -1L : 1L) * numSign * value);
                cost.Delta += delta;
                cost.Hits++;
                string frag = instruction.Substring(at, p - at);
                cost.Evidence = string.IsNullOrEmpty(cost.Evidence) ? frag : cost.Evidence + " ; " + frag;
                from = p;
            }
            return cost;
        }

        private static bool IsSpace(char c) { return c == ' ' || c == '\t' || c == '\r' || c == '\n'; }
    }

    
    internal struct C2BudgetVerdict
    {
        
        public bool Allow;
        
        public int Cost;
        
        public int Budget;
        
        public int After;
        
        public int Floor;
        
        public int Gap;
        
        public string Reason;
    }

    
    internal static class C2BudgetGate
    {
        





        public static C2BudgetVerdict Decide(C2BudgetCost cost, int budget, int floor)
        {
            var v = new C2BudgetVerdict();
            v.Cost = -cost.Delta;                 
            v.Budget = budget;
            v.Floor = floor;

            if (!cost.Found)
            {
                v.Allow = true;
                v.Reason = "allow-nocost";
                
                v.After = budget == int.MinValue ? int.MinValue : budget;
                return v;
            }
            if (budget == int.MinValue)
            {
                v.Allow = true;
                v.Reason = "allow-nobudget";
                v.After = int.MinValue;             
                return v;
            }

            v.After = budget - v.Cost;             
            if (v.After >= floor)
            {
                v.Allow = true;
                v.Reason = v.Cost <= 0 ? "allow-gain" : "allow";
                return v;
            }

            v.Allow = false;
            v.Reason = "deny";
            v.Gap = floor - v.After;
            return v;
        }

        



        public static string LogLine(C2BudgetVerdict v, C2BudgetCost cost, string label)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("[OI][c2][budget] 选项=\"").Append(label == null ? "" : label).Append('"');
            if (!cost.Found) sb.Append(" 成本=0(解析不到)");
            else sb.Append(" 成本=").Append(v.Cost);
            sb.Append(" 当前预算=").Append(v.Budget == int.MinValue ? "?" : v.Budget.ToString());
            sb.Append(" 选后=").Append(v.After == int.MinValue ? "?" : v.After.ToString());
            sb.Append(" 下限=").Append(v.Floor);
            sb.Append(v.Allow ? " → 允许" : " → 拒绝");
            if (!v.Allow && v.Gap > 0) sb.Append("（差 ").Append(v.Gap).Append("）");
            return sb.ToString();
        }

        
        public static string WhyAllowNote(C2BudgetVerdict v, C2BudgetCost cost)
        {
            if (v.Reason == "allow-nocost") return "⚠ 成本解析不到（该选项 Instruction 里没有 GovernmentBudget ±= n）⇒ 成本记 0、一律放行";
            if (v.Reason == "allow-nobudget") return "⚠ 预算读不到，放行";
            if (v.Reason == "allow-gain") return "进账型选项（净变化为正）⇒ 不受下限约束";
            return "";
        }
    }
}
