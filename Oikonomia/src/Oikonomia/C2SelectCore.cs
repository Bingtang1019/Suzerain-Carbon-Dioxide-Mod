
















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
        




        private readonly Dictionary<int, string> _undo = new Dictionary<int, string>();
        






        private readonly Dictionary<int, int> _cost = new Dictionary<int, int>();
        





        private readonly Dictionary<int, bool> _charged = new Dictionary<int, bool>();
        







        private readonly Dictionary<int, Dictionary<string, int>> _numDelta =
            new Dictionary<int, Dictionary<string, int>>();
        







        private readonly List<int> _exclusive = new List<int>();

        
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
            _undo.Clear();
            _cost.Clear();
            _charged.Clear();
            
            
            
            
            _numDelta.Clear();
            _exclusive.Clear();
            OptionCount = optionCount;
            Min = limits.Min;
            Max = limits.Max;
            _legal.Clear();
            for (int i = 0; i < optionCount; i++) _legal.Add(i);
        }

        



        public void Reset(IList<int> legal, int optionCount, C2Limits limits)
        {
            _picked.Clear();
            _undo.Clear();
            _cost.Clear();
            _charged.Clear();
            _numDelta.Clear();   
            _exclusive.Clear();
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
                if (_exclusive.Count > 0)
                {
                    bool vEx = _exclusive.Contains(v);
                    bool conflict = false;
                    if (vEx && _picked.Count > 0)
                    {
                        for (int k = 0; k < _picked.Count; k++)
                            if (!_exclusive.Contains(_picked[k])) { conflict = true; break; }
                    }
                    else if (!vEx)
                    {
                        for (int k = 0; k < _picked.Count; k++)
                            if (_exclusive.Contains(_picked[k])) { conflict = true; break; }
                    }
                    if (conflict) { dropped++; continue; }
                }
                _picked.Add(v);
                kept++;
            }
            return kept;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        public void SetExclusive(IList<int> exclusive)
        {
            _exclusive.Clear();
            if (exclusive == null) return;
            for (int i = 0; i < exclusive.Count; i++)
                if (exclusive[i] >= 0 && !_exclusive.Contains(exclusive[i])) _exclusive.Add(exclusive[i]);
        }

        
        public bool IsExclusive(int index) { return _exclusive.Contains(index); }

        
        public int ExclusiveCount { get { return _exclusive.Count; } }

        
        public void NoteCost(int index, int cost) { _cost[index] = cost; }

        
        public int CostOf(int index)
        {
            int v;
            return _cost.TryGetValue(index, out v) ? v : 0;
        }

        
        public void NoteCharged(int index, bool ok) { _charged[index] = ok; }

        




        public bool ChargedOf(int index)
        {
            bool v;
            if (!_charged.TryGetValue(index, out v)) return true;
            return v;
        }

        
        public int UnchargedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _picked.Count; i++) if (!ChargedOf(_picked[i])) n++;
                return n;
            }
        }

        
        
        

        
        public void NoteNumDeltas(int index, IDictionary<string, int> deltas)
        {
            if (index < 0) return;
            if (deltas == null || deltas.Count == 0)
            {
                _numDelta.Remove(index);
                return;
            }
            var copy = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var kv in deltas) copy[kv.Key] = kv.Value;
            _numDelta[index] = copy;
        }

        
        public int? MeasuredDeltaOf(int index, string name)
        {
            Dictionary<string, int> d;
            if (index < 0 || string.IsNullOrEmpty(name)) return null;
            if (!_numDelta.TryGetValue(index, out d) || d == null) return null;
            int v;
            return d.TryGetValue(name, out v) ? (int?)v : null;
        }

        
        public IDictionary<string, int> NumDeltasOf(int index)
        {
            Dictionary<string, int> d;
            if (index < 0 || !_numDelta.TryGetValue(index, out d) || d == null)
                return new Dictionary<string, int>(StringComparer.Ordinal);
            return new Dictionary<string, int>(d, StringComparer.Ordinal);
        }

        



        public int ExpectedInverseDelta(int index, string name, int declaredInverse)
        {
            return C2UndoCore.ExpectedInverseDelta(declaredInverse, MeasuredDeltaOf(index, name));
        }

        
        public int MeasuredNumItemsCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _picked.Count; i++) if (_numDelta.ContainsKey(_picked[i])) n++;
                return n;
            }
        }

        
        public int DeclaredCostTotal
        {
            get
            {
                int s = 0;
                for (int i = 0; i < _picked.Count; i++) s += CostOf(_picked[i]);
                return s;
            }
        }

        
        public int ChargedCostTotal
        {
            get
            {
                int s = 0;
                for (int i = 0; i < _picked.Count; i++)
                    if (ChargedOf(_picked[i])) s += CostOf(_picked[i]);
                return s;
            }
        }

        



        public bool HasIllegalExclusiveMix
        {
            get
            {
                if (_exclusive.Count == 0 || _picked.Count == 0) return false;
                bool hasEx = false, hasOther = false;
                for (int i = 0; i < _picked.Count; i++)
                {
                    if (_exclusive.Contains(_picked[i])) hasEx = true; else hasOther = true;
                }
                return hasEx && hasOther;
            }
        }

        







        public string TryRollback(int index, out string why)
        {
            why = "";
            if (index < 0 || !HasIndex(index))
            {
                why = "索引非法（index=" + index + " 选项数=" + OptionCount + " 合法下标=" + LegalText() + "）";
                return "bad-index";
            }
            if (!_picked.Contains(index))
            {
                why = "第 " + index + " 项没在已选里 ⇒ 无需回滚";
                return "not-picked";
            }
            
            
            _picked.Remove(index);
            _undo.Remove(index);
            _cost.Remove(index);
            _charged.Remove(index);
            _numDelta.Remove(index);   
            why = "已回滚（" + Describe() + "）";
            return "ok";
        }

        
        public string LegalText()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append('[');
            for (int i = 0; i < _legal.Count; i++) { if (i > 0) sb.Append(','); sb.Append(_legal[i]); }
            sb.Append(']');
            return sb.ToString();
        }

        
        public string PickedText()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < _picked.Count; i++) { if (i > 0) sb.Append(','); sb.Append(_picked[i]); }
            return sb.ToString();
        }

        




        public string TryPick(int index, out string why)
        {
            why = "";
            if (index < 0 || !HasIndex(index)) { why = "索引非法（index=" + index + " 选项数=" + OptionCount + " 合法下标=" + LegalText() + "）"; return "bad-index"; }
            if (_picked.Contains(index)) { why = "该项已选过（幂等：不再执行它的指令）"; return "dup"; }

            
            
            
            if (_exclusive.Count > 0)
            {
                if (_exclusive.Contains(index) && _picked.Count > 0)
                {
                    why = "第 " + index + " 项是「否决型（不投资）」，与已选 [" + PickedText() + "] 互斥"
                        + " ⇒ 若要不投资，请**再点一次那已选项把它取消**（2.17.4 起可取消）";
                    return "mutex";
                }
                if (!_exclusive.Contains(index))
                {
                    for (int i = 0; i < _picked.Count; i++)
                    {
                        if (!_exclusive.Contains(_picked[i])) continue;
                        why = "已选了「否决型（不投资）」第 " + _picked[i] + " 项 ⇒ 不能再选第 " + index
                            + " 项（★ 再点一次那个已选项即可取消它）";
                        return "mutex";
                    }
                }
            }

            if (Max <= 0) { why = "本页上限为 0（配置异常）⇒ 拒绝"; return "full"; }
            if (_picked.Count >= Max) { why = "已达上限 " + Max + " 项 ⇒ 拒绝"; return "full"; }
            _picked.Add(index);
            
            
            _numDelta.Remove(index);
            why = "已选 " + _picked.Count + "/" + Max;
            return "ok";
        }

        
        
        
        
        
        
        

        




        public void NoteUndo(int index, string inverseInstruction)
        {
            _undo[index] = inverseInstruction ?? "";
        }

        
        public string UndoOf(int index)
        {
            string v;
            if (!_undo.TryGetValue(index, out v)) return "";
            return v ?? "";
        }

        
        public int UndoCappableCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _picked.Count; i++) if (UndoOf(_picked[i]).Length > 0) n++;
                return n;
            }
        }

        









        public string CanUnpick(int index, out string why, out string inverse)
        {
            why = "";
            inverse = "";
            if (index < 0 || !HasIndex(index))
            {
                why = "索引非法（index=" + index + " 选项数=" + OptionCount + " 合法下标=" + LegalText() + "）";
                return "bad-index";
            }
            if (!_picked.Contains(index))
            {
                why = "第 " + index + " 项**没有**被选中 ⇒ 这一下是「选中」而不是「取消」";
                return "not-picked";
            }
            string inv = UndoOf(index);
            if (inv.Length == 0)
            {
                why = "第 " + index + " 项已选，但它的副作用**没有可靠的撤回方式**（撤回指令未登记）"
                    + " ⇒ 不许取消（只摘勾不撤账是错账）";
                return "no-undo";
            }
            inverse = inv;
            why = "可取消（" + Describe() + "）";
            return "ok";
        }

        





        public string TryUnpick(int index, out string why, out string inverse)
        {
            string r = CanUnpick(index, out why, out inverse);
            if (r != "ok") return r;
            _picked.Remove(index);
            _undo.Remove(index);
            _cost.Remove(index);
            _charged.Remove(index);
            _numDelta.Remove(index);   
            why = "已取消（" + Describe() + "）";
            return "ok";
        }

        






        public string TryToggle(int index, out string why, out string inverse, out bool nowPicked)
        {
            inverse = "";
            nowPicked = false;
            if (_picked.Contains(index))
            {
                string r = TryUnpick(index, out why, out inverse);
                if (r != "ok") return r;
                return "unpick";
            }
            string r2 = TryPick(index, out why);
            if (r2 != "ok") return r2;
            nowPicked = true;
            return "pick";
        }

        
        public bool CanConfirm(out string why)
        {
            why = "";
            if (_picked.Count < Min) { why = "至少选 " + Min + " 项（当前 " + _picked.Count + " 项）"; return false; }
            if (Max > 0 && _picked.Count > Max) { why = "超过上限 " + Max + " 项（当前 " + _picked.Count + " 项）"; return false; }

            
            
            
            
            
            
            
            
            
            int uncharged = UnchargedCount;
            if (uncharged > 0)
            {
                why = "有 " + uncharged + " 个已选项的**代价没有落地**（预算没扣 / 回读不符）"
                    + " ⇒ 不许确认（不扣钱就不许开工）"
                    + "｜已扣 " + ChargedCostTotal + "/" + DeclaredCostTotal + " 点";
                return false;
            }
            if (HasIllegalExclusiveMix)
            {
                why = "账本里同时有「否决型（不投资）」与项目型已选项 [" + PickedText()
                    + "] ⇒ 非法世界态，不许确认（请再点一次已选项取消其中一个）";
                return false;
            }

            why = "已选 " + _picked.Count + "/" + Max + " ⇒ 可确认";
            return true;
        }

        
        public const string ConfirmTextDefault = "确认上述选择（已选 {n} 项）";
        
        public const string ConfirmTextDefaultEn = "Confirm selection ({n} selected)";
        
        public const string ConfirmTextFallback = "确认上述选择";
        public const string ConfirmTextFallbackEn = "Confirm selection";

        









        public string ConfirmText(string template)
        {
            string t;
            if (string.IsNullOrEmpty(template)) t = L10n.T(ConfirmTextFallback, ConfirmTextFallbackEn);
            else if (string.Equals(template, ConfirmTextDefault, StringComparison.Ordinal))
                t = L10n.T(ConfirmTextDefault, ConfirmTextDefaultEn);
            else t = template;
            string n = _picked.Count.ToString();
            if (t.IndexOf("{n}", StringComparison.Ordinal) >= 0) return t.Replace("{n}", n);
            return t + L10n.T("（已选 ", " (") + n + L10n.T(" 项）", " selected)");
        }

        
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("已选=").Append(_picked.Count).Append('/').Append(Max).Append(" 下限=").Append(Min);
            sb.Append(" 项=[");
            for (int i = 0; i < _picked.Count; i++) { if (i > 0) sb.Append(','); sb.Append(_picked[i]); }
            sb.Append(']');
            sb.Append(" 可撤回=").Append(UndoCappableCount);
            
            if (_cost.Count > 0 || _charged.Count > 0)
                sb.Append(" 已扣=").Append(ChargedCostTotal).Append('/').Append(DeclaredCostTotal);
            if (_exclusive.Count > 0 && HasIllegalExclusiveMix) sb.Append(" ⚠否决型与项目型并存");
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

    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    

    
    internal struct C2UndoStmt
    {
        
        public string Raw;
        
        public string Name;
        
        public char Op;
        
        public string Value;
        public bool Reversible;
        
        public string Why;
        
        public string Inverse;

        public string Describe()
        {
            return "\"" + Raw + "\" → " + (Reversible ? "可撤销 ⇒ " + Inverse : "不可撤销（" + Why + "）");
        }
    }

    
    internal sealed class C2UndoPlan
    {
        public bool Reversible;
        
        public string InverseInstruction = "";
        public List<C2UndoStmt> Stmts = new List<C2UndoStmt>();
        
        public string Why = "";
        public int ReversibleCount;

        public int Count { get { return Stmts.Count; } }

        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(Reversible ? "可撤销" : "不可撤销");
            sb.Append("（语句 ").Append(Stmts.Count).Append(" 条 · 可逆 ").Append(ReversibleCount).Append(" 条）");
            if (!Reversible && Why.Length > 0) sb.Append("：").Append(Why);
            if (Reversible) sb.Append("｜反向指令=").Append(InverseInstruction.Replace("\n", " ｜ "));
            return sb.ToString();
        }
    }

    
    internal static class C2UndoRule
    {
        





















        public static string FlagOnlyInverse(string instruction)
        {
            var plan = Plan(instruction);
            if (plan == null || plan.Stmts == null) return "";
            var keep = new List<string>();
            for (int i = 0; i < plan.Stmts.Count; i++)
            {
                var st = plan.Stmts[i];
                if (!st.Reversible) continue;
                if (st.Op != '=') continue;          
                if (st.Inverse.Length == 0) continue;
                keep.Add(st.Inverse);
            }
            return string.Join("\n", keep.ToArray());
        }

        public static C2UndoPlan Plan(string instruction)
        {
            var plan = new C2UndoPlan();
            if (string.IsNullOrEmpty(instruction))
            {
                plan.Reversible = false;
                plan.Why = "指令为空 ⇒ 没有可撤回的副作用";
                return plan;
            }

            var inverse = new List<string>();
            var bad = new List<string>();

            var lines = instruction.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i] == null ? "" : lines[i].Trim();
                if (line.Length == 0) continue;

                if (line.IndexOf('"') >= 0)
                {
                    
                    var q = new C2UndoStmt
                    {
                        Raw = line,
                        Reversible = false,
                        Why = "含引号（字符串字面量 / 函数调用）⇒ 无法安全求逆"
                    };
                    plan.Stmts.Add(q);
                    bad.Add(q.Why);
                    continue;
                }

                
                var parts = line.Split(';');
                for (int k = 0; k < parts.Length; k++)
                {
                    string s = parts[k] == null ? "" : parts[k].Trim();
                    if (s.Length == 0) continue;
                    var st = ParseStatement(s);
                    plan.Stmts.Add(st);
                    if (st.Reversible) { plan.ReversibleCount++; inverse.Add(st.Inverse); }
                    else bad.Add(st.Why);
                }
            }

            if (plan.Stmts.Count == 0)
            {
                plan.Reversible = false;
                plan.Why = "指令里没有任何赋值语句 ⇒ 没有可撤回的副作用";
                return plan;
            }

            plan.Reversible = bad.Count == 0 && plan.ReversibleCount == plan.Stmts.Count;
            if (plan.Reversible)
            {
                plan.InverseInstruction = string.Join("\n", inverse.ToArray());
                return plan;
            }
            plan.Why = bad.Count > 0 ? bad[0] : "有语句不可撤销";
            plan.InverseInstruction = "";       
            return plan;
        }

        
        private static C2UndoStmt ParseStatement(string s)
        {
            var st = new C2UndoStmt();
            st.Raw = s;
            st.Reversible = false;
            st.Value = "";
            st.Inverse = "";

            
            int atPlus = s.IndexOf("+=", StringComparison.Ordinal);
            int atMinus = s.IndexOf("-=", StringComparison.Ordinal);
            int atMul = s.IndexOf("*=", StringComparison.Ordinal);
            int atDiv = s.IndexOf("/=", StringComparison.Ordinal);
            int atEq = s.IndexOf('=');
            int at = int.MaxValue;
            char op = '?';
            if (atPlus >= 0 && atPlus < at) { at = atPlus; op = '+'; }
            if (atMinus >= 0 && atMinus < at) { at = atMinus; op = '-'; }
            if (atMul >= 0 && atMul < at) { at = atMul; op = '*'; }
            if (atDiv >= 0 && atDiv < at) { at = atDiv; op = '/'; }
            if (atEq >= 0 && atEq < at) { at = atEq; op = '='; }

            if (at == int.MaxValue) { st.Why = "不是赋值语句（没有 `=`）⇒ 不认"; return st; }
            
            if (op == '=' && at + 1 < s.Length && s[at + 1] == '=') { st.Why = "是比较（`==`）不是赋值 ⇒ 不认"; return st; }

            string lhs = at > 0 ? s.Substring(0, at).Trim() : "";
            int rhsFrom = at + (op == '=' ? 1 : 2);
            string rhs = rhsFrom <= s.Length ? s.Substring(rhsFrom).Trim() : "";
            st.Name = lhs;
            st.Op = op;
            st.Value = rhs;

            if (lhs.Length == 0) { st.Why = "赋值目标为空 ⇒ 不认"; return st; }
            if (!IsVarName(lhs)) { st.Why = "赋值目标不是纯变量名（\"" + lhs + "\"）⇒ 不认"; return st; }
            if (rhs.Length == 0) { st.Why = "右值为空 ⇒ 不认"; return st; }

            if (op == '+' || op == '-')
            {
                if (!IsInteger(rhs))
                {
                    st.Why = "`" + op + "=` 的右值不是整数字面量（\"" + rhs + "\"）⇒ 无法求逆";
                    return st;
                }
                
                st.Reversible = true;
                st.Inverse = lhs + " " + (op == '+' ? '-' : '+') + "= " + rhs + ";";
                return st;
            }
            if (op == '*') { st.Why = "`*=` 复合赋值无法求逆（没有点前快照）"; return st; }
            if (op == '/') { st.Why = "`/=` 复合赋值无法求逆（没有点前快照）"; return st; }

            
            if (string.Equals(rhs, "true", StringComparison.OrdinalIgnoreCase))
            { st.Reversible = true; st.Inverse = lhs + " = false;"; return st; }
            if (string.Equals(rhs, "false", StringComparison.OrdinalIgnoreCase))
            { st.Reversible = true; st.Inverse = lhs + " = true;"; return st; }

            st.Why = "`= " + rhs + "` 是绝对值赋值（不是 true/false）⇒ 没有点前快照就恢复不了原值";
            return st;
        }

        
        private static bool IsVarName(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')
                       || (c >= '0' && c <= '9') || c == '_' || c == '.';
                if (!ok) return false;
            }
            return true;
        }

        
        private static bool IsInteger(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            int i = 0;
            if (s[0] == '+' || s[0] == '-') i = 1;
            if (i >= s.Length) return false;
            for (; i < s.Length; i++) if (s[i] < '0' || s[i] > '9') return false;
            return true;
        }
    }
}

namespace Oikonomia
{
    


















    internal static class C2UndoCore
    {
        





        internal static int ExpectedInverseDelta(int declaredInverse, int? pickMeasured)
        {
            return pickMeasured.HasValue ? -pickMeasured.Value : declaredInverse;
        }

        





        internal static bool Effective(bool ranOk, int flagKnown, int flagMiss, int numKnown, int numMiss)
        {
            if (!ranOk) return false;
            if (flagKnown > 0 && flagMiss > 0) return false;
            if (numKnown > 0 && numMiss > 0) return false;
            return true;
        }

        
        internal static bool MustCompensate(bool ranOk, int flagKnown, int flagMiss, int numKnown, int numMiss)
        {
            return !Effective(ranOk, flagKnown, flagMiss, numKnown, numMiss);
        }

        
        internal static bool KeepLedgerOnFailure(bool compensated)
        {
            return true;   
        }
    }
}
