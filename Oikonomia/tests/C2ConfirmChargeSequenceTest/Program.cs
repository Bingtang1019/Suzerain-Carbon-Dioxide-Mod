





















using System;
using System.Collections.Generic;
using Oikonomia;

namespace C2ConfirmChargeSequenceTest
{
    
    internal interface ISel
    {
        int Min { get; }
        int Max { get; }
        int Count { get; }
        IReadOnlyList<int> Picked { get; }
        bool Contains(int index);
        bool HasIndex(int index);
        void Reset(int optionCount, C2Limits limits);
        void Reset(IList<int> legal, int optionCount, C2Limits limits);
        string TryPick(int index, out string why);
        string TryToggle(int index, out string why, out string inverse, out bool nowPicked);
        bool CanConfirm(out string why);
        string ConfirmText(string template);
        void NoteUndo(int index, string inverseInstruction);
        string UndoOf(int index);
        string CanUnpick(int index, out string why, out string inverse);
        string TryUnpick(int index, out string why, out string inverse);
        int Restore(IList<int> picks, out int dropped);
        string Describe();

        
        void SetExclusive(IList<int> exclusive);
        void NoteCost(int index, int cost);
        void NoteCharged(int index, bool ok);
        int UnchargedCount { get; }
        bool ChargedOf(int index);
        int DeclaredCostTotal { get; }
        int ChargedCostTotal { get; }
        bool HasIllegalExclusiveMix { get; }
        string TryRollback(int index, out string why);
    }

    
    
    
    
    internal sealed class PreSel : ISel
    {
        private readonly List<int> _picked = new List<int>();
        private readonly List<int> _legal = new List<int>();
        private readonly Dictionary<int, string> _undo = new Dictionary<int, string>();
        private readonly Dictionary<int, int> _cost = new Dictionary<int, int>();
        private readonly Dictionary<int, bool> _charged = new Dictionary<int, bool>();

        private int _min = 1;
        private int _max = 9;
        public int Min { get { return _min; } }
        public int Max { get { return _max; } }
        public int OptionCount;

        public int Count { get { return _picked.Count; } }
        public IReadOnlyList<int> Picked { get { return _picked; } }
        public bool Contains(int index) { return _picked.Contains(index); }
        public bool HasIndex(int index) { return _legal.Contains(index); }

        public void Reset(int optionCount, C2Limits limits)
        {
            _picked.Clear(); _undo.Clear(); _cost.Clear(); _charged.Clear();
            OptionCount = optionCount; _min = limits.Min; _max = limits.Max;
            _legal.Clear();
            for (int i = 0; i < optionCount; i++) _legal.Add(i);
        }

        public void Reset(IList<int> legal, int optionCount, C2Limits limits)
        {
            _picked.Clear(); _undo.Clear(); _cost.Clear(); _charged.Clear();
            OptionCount = optionCount; _min = limits.Min; _max = limits.Max;
            _legal.Clear();
            if (legal != null)
                for (int i = 0; i < legal.Count; i++)
                {
                    int v = legal[i];
                    if (v < 0) continue;
                    if (optionCount > 0 && v >= optionCount) continue;
                    if (!_legal.Contains(v)) _legal.Add(v);
                }
            if (_legal.Count == 0) for (int i = 0; i < optionCount; i++) _legal.Add(i);
            _legal.Sort();
        }

        
        public string TryPick(int index, out string why)
        {
            why = "";
            if (index < 0 || !HasIndex(index)) { why = "索引非法"; return "bad-index"; }
            if (_picked.Contains(index)) { why = "该项已选过"; return "dup"; }
            if (Max <= 0) { why = "上限为 0"; return "full"; }
            if (_picked.Count >= Max) { why = "已达上限 " + Max; return "full"; }
            _picked.Add(index);
            why = "已选 " + _picked.Count + "/" + Max;
            return "ok";
        }

        public void NoteUndo(int index, string inverseInstruction) { _undo[index] = inverseInstruction ?? ""; }

        public string UndoOf(int index)
        {
            string v;
            if (!_undo.TryGetValue(index, out v)) return "";
            return v ?? "";
        }

        public string CanUnpick(int index, out string why, out string inverse)
        {
            why = ""; inverse = "";
            if (index < 0 || !HasIndex(index)) { why = "索引非法"; return "bad-index"; }
            if (!_picked.Contains(index)) { why = "没被选中"; return "not-picked"; }
            string inv = UndoOf(index);
            if (inv.Length == 0) { why = "撤回指令未登记"; return "no-undo"; }
            inverse = inv; why = "可取消";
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
            why = "已取消";
            return "ok";
        }

        public string TryToggle(int index, out string why, out string inverse, out bool nowPicked)
        {
            inverse = ""; nowPicked = false;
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
            if (Max > 0 && _picked.Count > Max) { why = "超过上限 " + Max; return false; }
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

        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("已选=").Append(_picked.Count).Append('/').Append(Max).Append(" 下限=").Append(Min);
            sb.Append(" 项=[");
            for (int i = 0; i < _picked.Count; i++) { if (i > 0) sb.Append(','); sb.Append(_picked[i]); }
            sb.Append(']');
            return sb.ToString();
        }

        
        public void SetExclusive(IList<int> exclusive) {  }
        public void NoteCost(int index, int cost) { _cost[index] = cost; }
        public void NoteCharged(int index, bool ok) { _charged[index] = ok; }

        public bool ChargedOf(int index)
        {
            bool ok;
            if (!_charged.TryGetValue(index, out ok)) return true;
            return ok;
        }

        public int UnchargedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _picked.Count; i++)
                {
                    bool ok;
                    if (_charged.TryGetValue(_picked[i], out ok) && !ok) n++;
                }
                return n;
            }
        }

        public int DeclaredCostTotal
        {
            get
            {
                int s = 0;
                for (int i = 0; i < _picked.Count; i++)
                {
                    int v;
                    if (_cost.TryGetValue(_picked[i], out v)) s += v;
                }
                return s;
            }
        }

        public int ChargedCostTotal
        {
            get
            {
                int s = 0;
                for (int i = 0; i < _picked.Count; i++)
                {
                    bool ok;
                    if (!_charged.TryGetValue(_picked[i], out ok) || !ok) continue;
                    int v;
                    if (_cost.TryGetValue(_picked[i], out v)) s += v;
                }
                return s;
            }
        }

        public bool HasIllegalExclusiveMix { get { return false; } }   
        public string TryRollback(int index, out string why) { why = "2.17.58 没有回滚这条路"; return "n/a"; }
    }

    
    
    
    internal sealed class ProdSel : ISel
    {
        private readonly C2Selection _s = new C2Selection();
        public int Min { get { return _s.Min; } }
        public int Max { get { return _s.Max; } }
        public int Count { get { return _s.Count; } }
        public IReadOnlyList<int> Picked { get { return _s.Picked; } }
        public bool Contains(int index) { return _s.Contains(index); }
        public bool HasIndex(int index) { return _s.HasIndex(index); }
        public void Reset(int optionCount, C2Limits limits) { _s.Reset(optionCount, limits); }
        public void Reset(IList<int> legal, int optionCount, C2Limits limits) { _s.Reset(legal, optionCount, limits); }
        public string TryPick(int index, out string why) { return _s.TryPick(index, out why); }
        public string TryToggle(int index, out string why, out string inverse, out bool nowPicked)
        { return _s.TryToggle(index, out why, out inverse, out nowPicked); }
        public bool CanConfirm(out string why) { return _s.CanConfirm(out why); }
        public string ConfirmText(string template) { return _s.ConfirmText(template); }
        public void NoteUndo(int index, string inverseInstruction) { _s.NoteUndo(index, inverseInstruction); }
        public string UndoOf(int index) { return _s.UndoOf(index); }
        public string CanUnpick(int index, out string why, out string inverse) { return _s.CanUnpick(index, out why, out inverse); }
        public string TryUnpick(int index, out string why, out string inverse) { return _s.TryUnpick(index, out why, out inverse); }
        public int Restore(IList<int> picks, out int dropped) { return _s.Restore(picks, out dropped); }
        public string Describe() { return _s.Describe(); }
        public void SetExclusive(IList<int> exclusive) { _s.SetExclusive(exclusive); }
        public void NoteCost(int index, int cost) { _s.NoteCost(index, cost); }
        public void NoteCharged(int index, bool ok) { _s.NoteCharged(index, ok); }
        public int UnchargedCount { get { return _s.UnchargedCount; } }
        public bool ChargedOf(int index) { return _s.ChargedOf(index); }
        public int DeclaredCostTotal { get { return _s.DeclaredCostTotal; } }
        public int ChargedCostTotal { get { return _s.ChargedCostTotal; } }
        public bool HasIllegalExclusiveMix { get { return _s.HasIllegalExclusiveMix; } }
        public string TryRollback(int index, out string why) { return _s.TryRollback(index, out why); }
    }

    
    
    
    internal sealed class Page
    {
        internal string Name;
        internal string[] Labels;
        internal string[] Instructions;
        internal int ExclusiveIdx;
    }

    internal static class Pages
    {
        
        private const string Benfi =
            "BaseGame.Decision_Turn06_Megaproject_Benfi = true;\n"
          + "BaseGame.Turn06_EnT_Started2ndMegaproject = true;\n"
          + "BaseGameSupport.Journal_Turn06_Megaproject_Benfi = true;\n"
          + "BaseGame.GovernmentBudget -= 2;\n"
          + "BaseGame.Economy_Gruni += 1;";
        private const string Conriat =
            "BaseGame.Decision_Turn06_Megaproject_Conriat = true;\n"
          + "BaseGame.Turn06_EnT_Started2ndMegaproject = true;\n"
          + "BaseGameSupport.Journal_Turn06_Megaproject_Conriat = true;\n"
          + "BaseGame.GovernmentBudget -= 2;";
        private const string Morna =
            "BaseGame.Decision_Turn06_Megaproject_Morna = true;\n"
          + "BaseGame.Turn06_EnT_Started2ndMegaproject = true;\n"
          + "BaseGameSupport.Journal_Turn06_Megaproject_Morna = true;\n"
          + "BaseGame.GovernmentBudget -= 2;\n"
          + "BaseGame.Economy_Lorren += 1;";
        private const string Sarna =
            "BaseGame.Decision_Turn06_Megaproject_Sarna = true;\n"
          + "BaseGame.Turn06_EnT_Started2ndMegaproject = true;\n"
          + "BaseGameSupport.Journal_Turn06_Megaproject_Sarna = true;\n"
          + "BaseGame.GovernmentBudget -= 2;\n"
          + "BaseGame.Economy_Bergia += 1;";
        private const string Mega2NoInvest =
            "BaseGame.Decision_Turn06_Megaproject_NoInvestment = true;\n"
          + "GameCondition.Turn06_InT_Investment2CompanyChoice = true;";

        
        private const string PillarHolsord =
            "BaseGame.Policy_Economy_RegionalInvestment_Pillar_GreaterHolsord = true;\n"
          + "BaseGame.GovernmentBudget -= 2;\n"
          + "BaseGame.Public_Opinion += 2;\n"
          + "BaseGame.Economy_GreaterHolsord += 1;";
        private const string PillarNargis =
            "BaseGame.Policy_Economy_RegionalInvestment_Pillar_Nargis = true;\n"
          + "BaseGame.GovernmentBudget -= 2;\n"
          + "BaseGame.Public_Opinion += 1;\n"
          + "BaseGame.Economy_Nargis += 1;";
        private const string PillarGelsland =
            "BaseGame.Policy_Economy_RegionalInvestment_Pillar_Gelsland = true;\n"
          + "BaseGame.GovernmentBudget -= 2;\n"
          + "BaseGame.Public_Opinion += 1;\n"
          + "BaseGame.Economy_Gelsland += 1;";
        private const string PillarDontInvest =
            "BaseGame.Decision_Turn06_RegionalInvestment_Pillar_DontInvest = true;";

        internal static Page Mega2()
        {
            return new Page
            {
                Name = "Turn06_Decision_Megaproject",
                Labels = new[] { "本菲国际机场", "科里亚特工业区", "莫尔纳港", "萨尔纳农业区", "不投资" },
                Instructions = new[] { Benfi, Conriat, Morna, Sarna, Mega2NoInvest },
                ExclusiveIdx = 4
            };
        }

        internal static Page Pillar()
        {
            return new Page
            {
                Name = "Turn04_Decision_RegionalInvestment",
                Labels = new[] { "大霍尔索德地区", "纳尔吉斯地区", "盖尔斯兰地区", "不投资" },
                Instructions = new[] { PillarHolsord, PillarNargis, PillarGelsland, PillarDontInvest },
                ExclusiveIdx = 3
            };
        }
    }

    
    
    
    
    internal sealed class Device
    {
        
        internal static bool Before;
        private readonly ISel _sel;
        private readonly Page _page;
        private readonly bool _patchBodyMutex;      

        internal int Budget;
        internal readonly List<string> FlagList = new List<string>();
        internal readonly List<string> UndoRunLog = new List<string>();
        internal int UndoRuns;
        internal string LastConfirm = "";

        internal Device(ISel sel, Page page, int budget, bool patchBodyMutex)
        {
            _sel = sel; _page = page; Budget = budget; _patchBodyMutex = patchBodyMutex;
            _sel.Reset(page.Instructions.Length,
                       C2Plan.Limits(page.Instructions.Length, 1, 9));
            _sel.SetExclusive(new[] { page.ExclusiveIdx });
        }

        internal ISel Sel { get { return _sel; } }

        





        internal string Click(int idx, bool budgetLanded = true)
        {
            string why;

            
            if (_sel.Contains(idx))
            {
                string whyU, inverse;
                string can = _sel.CanUnpick(idx, out whyU, out inverse);
                if (can != "ok") return "no-undo:" + can;
                RunInstruction(inverse, true);
                UndoRuns++;
                UndoRunLog.Add(inverse);
                string why2, inv2;
                return _sel.TryUnpick(idx, out why2, out inv2);
            }

            
            if (_patchBodyMutex)
            {
                bool wantExclusive = idx == _page.ExclusiveIdx;
                if (wantExclusive && _sel.Count > 0) return "blocked-by-patch-body";
                if (!wantExclusive)
                    for (int i = 0; i < _sel.Picked.Count; i++)
                        if (_sel.Picked[i] == _page.ExclusiveIdx) return "blocked-by-patch-body";
            }

            
            C2BudgetCost cost = C2BudgetRule.Parse(_page.Instructions[idx]);
            C2BudgetVerdict v = C2BudgetGate.Decide(cost, Budget, -20);
            if (!v.Allow) return "deny-budget";

            
            string invFromToggle;
            bool nowPicked;
            string r = _sel.TryToggle(idx, out why, out invFromToggle, out nowPicked);
            if (r != "pick" || !nowPicked) return r;      

            _sel.NoteCost(idx, cost.Found ? -cost.Delta : 0);

            
            RunInstruction(_page.Instructions[idx], budgetLanded);
            string undoPlanText = MakeInverse(_page.Instructions[idx]);
            _sel.NoteUndo(idx, undoPlanText);
            _sel.NoteCharged(idx, budgetLanded);

            
            if (!budgetLanded)
            {
                string whyRb;
                string rb = _sel.TryRollback(idx, out whyRb);
                
                
                
                if (!Before)
                {
                    string flagOnly = C2UndoRule.FlagOnlyInverse(_page.Instructions[idx]);
                    if (flagOnly.Length > 0) RunInstruction(flagOnly, true);
                }
                return "pick-charge-failed:" + rb;
            }
            return "pick";
        }

        internal bool CanConfirm(out string why) { return _sel.CanConfirm(out why); }

        
        internal bool ClickConfirm(out string why)
        {
            bool ok = _sel.CanConfirm(out why);
            LastConfirm = why;
            return ok;
        }

        
        internal int BuiltCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < FlagList.Count; i++)
                {
                    string f = FlagList[i];
                    if (f.IndexOf("Decision_Turn06_Megaproject_", StringComparison.Ordinal) < 0) continue;
                    if (f.EndsWith("NoInvestment", StringComparison.Ordinal)) continue;
                    n++;
                }
                return n;
            }
        }

        internal bool HasFlag(string name) { return FlagList.Contains(name); }

        
        private void RunInstruction(string instr, bool budgetLanded)
        {
            if (string.IsNullOrEmpty(instr)) return;
            foreach (string raw in instr.Split('\n'))
            {
                string s = raw.Trim();
                while (s.EndsWith(";", StringComparison.Ordinal)) s = s.Substring(0, s.Length - 1).Trim();
                if (s.Length == 0) continue;

                int at;
                if ((at = s.IndexOf("-=", StringComparison.Ordinal)) >= 0)
                {
                    string name = s.Substring(0, at).Trim();
                    int n;
                    if (!int.TryParse(s.Substring(at + 2).Trim(), out n)) continue;
                    if (name == C2BudgetRule.BudgetVar && budgetLanded) Budget -= n;
                    continue;
                }
                if ((at = s.IndexOf("+=", StringComparison.Ordinal)) >= 0)
                {
                    string name = s.Substring(0, at).Trim();
                    int n;
                    if (!int.TryParse(s.Substring(at + 2).Trim(), out n)) continue;
                    if (name == C2BudgetRule.BudgetVar && budgetLanded) Budget += n;
                    continue;
                }
                const string TrueTail = "= true";
                const string FalseTail = "= false";
                if (s.EndsWith(TrueTail, StringComparison.Ordinal))
                {
                    string name = s.Substring(0, s.Length - TrueTail.Length).Trim();
                    if (!FlagList.Contains(name)) FlagList.Add(name);
                    continue;
                }
                if (s.EndsWith(FalseTail, StringComparison.Ordinal))
                {
                    string name = s.Substring(0, s.Length - FalseTail.Length).Trim();
                    FlagList.Remove(name);
                    continue;
                }
            }
        }

        private static string MakeInverse(string instr)
        {
            C2UndoPlan p = C2UndoRule.Plan(instr);
            return p.Reversible ? p.InverseInstruction : "";
        }
    }

    
    internal static class Program
    {
        private static bool _before;
        private static int _checks, _pass, _fail;

        private static int Main(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
                if (string.Equals(args[i], "--before", StringComparison.Ordinal)) _before = true;
            Device.Before = _before;

            Console.WriteLine("════════════════════════════════════════════════════════════════");
            Console.WriteLine("C2 多选 · 「点击序列 → 确认以上」序列级装置");
            Console.WriteLine("臂=" + (_before
                ? "BEFORE（2.17.58 判定核：只看已选个数 / 无互斥 / 无代价闸 / 无回滚）"
                : "AFTER（生产源码 C2Selection.cs，2.17.59）"));
            Console.WriteLine("════════════════════════════════════════════════════════════════");

            Sec1_Data();
            Sec2_NormalMultiSelect();
            Sec3_PlayerSequence();
            Sec4_ConfirmGate();
            Sec5_RestoreMutex();
            Sec6_Regression();
            Sec7_UndoAtomicity();
            Sec8_LedgerCarry();

            Console.WriteLine("");
            Console.WriteLine("──────────────────────────────────────────────────────────────");
            Console.WriteLine("checks=" + _checks + " passed=" + _pass + " failed=" + _fail);
            Console.WriteLine(_fail == 0 ? "RESULT: GREEN" : "RESULT: RED");
            return _fail == 0 ? 0 : 1;
        }

        
        private static void Sec1_Data()
        {
            Console.WriteLine("[1] 数据层：成本解析 / 否决型判据（两臂都必须绿）");
            Page m = Pages.Mega2();
            for (int i = 0; i < 4; i++)
            {
                C2BudgetCost c = C2BudgetRule.Parse(m.Instructions[i]);
                Chk("1." + (i + 1) + " 第二巨构 " + m.Labels[i] + " 成本 = 2",
                    c.Found && c.Delta == -2, c.Describe());
                Chk("1." + (i + 1) + "b 它不是「否决型」（含 GovernmentBudget）",
                    m.Instructions[i].IndexOf("GovernmentBudget", StringComparison.Ordinal) >= 0, "");
            }
            C2BudgetCost ni = C2BudgetRule.Parse(m.Instructions[4]);
            Chk("1.5 第二巨构「不投资」无预算语句 ⇒ 成本 0", !ni.Found, ni.Describe());
            Chk("1.6 「不投资」被数据驱动判据认成否决型（不含 GovernmentBudget / Economy_）",
                m.Instructions[4].IndexOf("GovernmentBudget", StringComparison.Ordinal) < 0
                && m.Instructions[4].IndexOf("Economy_", StringComparison.Ordinal) < 0, "");

            Page p = Pages.Pillar();
            for (int i = 0; i < 3; i++)
            {
                C2BudgetCost c = C2BudgetRule.Parse(p.Instructions[i]);
                Chk("1." + (7 + i) + " 地区投资 " + p.Labels[i] + " 成本 = 2", c.Found && c.Delta == -2, c.Describe());
            }
            Chk("1.10 地区投资「不投资」无预算语句", !C2BudgetRule.Parse(p.Instructions[3]).Found, "");
            Console.WriteLine("");
        }

        
        private static void Sec2_NormalMultiSelect()
        {
            Console.WriteLine("[2] 正常多选（两臂都必须绿 ⇒ 证明修复没有破坏既有语义）");
            Device d = NewDevice(Pages.Mega2(), _before ? (ISel)new PreSel() : new ProdSel(), 20, true);

            Chk("2.1 点 本菲 ⇒ pick", d.Click(0) == "pick", d.Click(0).ToString());
            
            d = NewDevice(Pages.Mega2(), _before ? (ISel)new PreSel() : new ProdSel(), 20, true);
            string r0 = d.Click(0), r1 = d.Click(1), r2 = d.Click(2), r3 = d.Click(3);
            Chk("2.1b 4 次点击都 pick", r0 == "pick" && r1 == "pick" && r2 == "pick" && r3 == "pick",
                r0 + "/" + r1 + "/" + r2 + "/" + r3);
            Chk("2.2 已选 4 项", d.Sel.Count == 4, d.Sel.Describe());
            Chk("2.3 预算 20 → 12（4×2）", d.Budget == 12, "Budget=" + d.Budget);
            string why;
            Chk("2.4 4 项全落地 ⇒ CanConfirm = true", d.CanConfirm(out why), why);
            Chk("2.5 重复点第 0 项 ⇒ dup（不二次扣款）", d.Sel.TryPick(0, out why) == "dup", why);
            Chk("2.6 已达上限（Max=5）前的第 5 项仍可点：Max=5",
                d.Sel.Max == 5, "Max=" + d.Sel.Max);
            Chk("2.7 确认文案带计数", d.Sel.ConfirmText("确认上述选择（已选 {n} 项）") == "确认上述选择（已选 4 项）",
                d.Sel.ConfirmText("确认上述选择（已选 {n} 项）"));

            
            int before = d.Budget;
            string ru = d.Click(3);
            Chk("2.8 再点已选的第 3 项 ⇒ 取消（unpick/ok）", ru == "ok", ru);
            Chk("2.9 取消后预算退回 2 点", d.Budget == before + 2, before + " → " + d.Budget);
            Chk("2.10 取消后已选 3 项且不含 3", d.Sel.Count == 3 && !d.Sel.Contains(3), d.Sel.Describe());
            Console.WriteLine("");
        }

        
        private static void Sec3_PlayerSequence()
        {
            Console.WriteLine("[3] ★ 玩家那条序列：四个选项点完 → 再点「不投资」→ 点「确认以上」");

            
            {
                ISel s = _before ? (ISel)new PreSel() : new ProdSel();
                s.Reset(5, C2Plan.Limits(5, 1, 9));
                s.SetExclusive(new[] { 4 });
                string w1;
                for (int i = 0; i < 4; i++) s.TryPick(i, out w1);
                string got = s.TryPick(4, out w1);
                Chk("3.1 4 项已选后点「不投资」⇒ 核必须拒（BEFORE: ok ✘ / AFTER: mutex ✓）",
                    got == "mutex", "核返回=" + got + " why=" + w1);
            }
            {
                ISel s = _before ? (ISel)new PreSel() : new ProdSel();
                s.Reset(5, C2Plan.Limits(5, 1, 9));
                s.SetExclusive(new[] { 4 });
                string w2;
                s.TryPick(4, out w2);
                string got = s.TryPick(0, out w2);
                Chk("3.2 反过来：先选「不投资」再点建筑 ⇒ 核必须拒",
                    got == "mutex", "核返回=" + got + " why=" + w2);
            }
            {
                
                ISel s = _before ? (ISel)new PreSel() : new ProdSel();
                s.Reset(5, C2Plan.Limits(5, 1, 9));
                s.SetExclusive(new[] { 4 });
                string w3;
                s.TryPick(4, out w3);
                string r3 = s.TryPick(0, out w3);        
                bool can3 = s.CanConfirm(out w3);
                Chk("3.3 「非法项选上了 ∧ 确认还放行」这个组合绝不许出现（核要么拒选、要么拒确认）",
                    !(r3 == "ok" && can3), "TryPick(0)=" + r3 + " CanConfirm=" + can3 + " why=" + w3);
            }

            
            Device d = NewDevice(Pages.Mega2(), _before ? (ISel)new PreSel() : new ProdSel(), 20, true);
            string c0 = d.Click(0);
            string t0 = d.Sel.Count + " 预算=" + d.Budget;
            string c1 = d.Click(1, false);   
            string t1 = d.Sel.Count + " 预算=" + d.Budget;
            string c2 = d.Click(2);
            string t2 = d.Sel.Count + " 预算=" + d.Budget;
            string c3 = d.Click(3);
            string t3 = d.Sel.Count + " 预算=" + d.Budget;
            string c4 = d.Click(4);          
            string t4 = d.Sel.Count + " 预算=" + d.Budget;
            string why;
            bool can = d.CanConfirm(out why);

            Console.WriteLine("      ── 序列轨迹（预算起点 20 ；第 2 下 budgetLanded=false = 旗标写了、预算没扣）");
            Console.WriteLine("      点#1 本菲       → " + c0 + "  已选=" + t0);
            Console.WriteLine("      点#2 科里亚特   → " + c1 + "  已选=" + t1 + "  ← 这一下预算没落地");
            Console.WriteLine("      点#3 莫尔纳     → " + c2 + "  已选=" + t2);
            Console.WriteLine("      点#4 萨尔纳     → " + c3 + "  已选=" + t3);
            Console.WriteLine("      点#5「不投资」  → " + c4 + "  已选=" + t4);
            Console.WriteLine("      点#6「确认以上」→ CanConfirm=" + can + " ｜" + why
                + " ｜ 账本=" + d.Sel.Describe() + " ｜ 开工旗标=" + d.BuiltCount);
            Console.WriteLine("");

            
            Chk("3.4 ★ 代价没落地的那一下不得留在账本（BEFORE: 4 项 ✘ / AFTER: 3 项 ✓）",
                d.Sel.Count == 3 && !d.Sel.Contains(1),
                "已选=" + d.Sel.Count + " 项=[" + JoinInts(d.Sel.Picked) + "] 轨迹=" + c1);

            
            Chk("3.5 ★ 账实恒等：ChargedCostTotal == DeclaredCostTotal（不许有欠账的已选项）",
                d.Sel.ChargedCostTotal == d.Sel.DeclaredCostTotal,
                "已扣=" + d.Sel.ChargedCostTotal + " 声明=" + d.Sel.DeclaredCostTotal);
            Chk("3.6 ★ 未落地项数 UnchargedCount == 0", d.Sel.UnchargedCount == 0, "" + d.Sel.UnchargedCount);

            
            int chargedCount = 0;
            foreach (int idx in d.Sel.Picked) if (d.Sel.ChargedOf(idx)) chargedCount++;
            Chk("3.7 ★ 确认后开工的座数 == 账本里真扣过款的项数",
                d.BuiltCount == chargedCount && d.BuiltCount == d.Sel.Count,
                "开工=" + d.BuiltCount + " 已选=" + d.Sel.Count + " 已核对到账的项=" + chargedCount
                + " 预算=" + d.Budget);

            
            Chk("3.8 ★ 未落地项不得留下撤回指令（否则撤回能白拿 +2）",
                d.Sel.UndoOf(1).Length == 0, "UndoOf(1)=[" + d.Sel.UndoOf(1) + "]");
            Chk("3.9 没有「不投资」与建筑并存的非法世界态",
                !d.Sel.HasIllegalExclusiveMix, d.Sel.Describe());

            
            {
                ISel s = _before ? (ISel)new PreSel() : new ProdSel();
                s.Reset(5, C2Plan.Limits(5, 1, 9));
                s.SetExclusive(new[] { 4 });
                string why2;
                s.TryPick(0, out why2);
                s.NoteCost(0, 2);
                s.TryPick(2, out why2);
                s.NoteCost(2, 2);
                s.NoteCharged(0, true);
                s.NoteCharged(2, false);      
                bool can2 = s.CanConfirm(out why2);
                Chk("3.10 ★ 有「代价未落地」的已选项 ⇒ CanConfirm 必须 false（不扣钱就不许开工）",
                    !can2, "CanConfirm=" + can2 + " why=" + why2);
                Chk("3.11 UnchargedCount 反映未落地项数 = 1", s.UnchargedCount == 1, "" + s.UnchargedCount);
            }

            
            {
                Device pd = NewDevice(Pages.Pillar(), _before ? (ISel)new PreSel() : new ProdSel(), 20, true);
                pd.Click(0);
                pd.Click(1, false);     
                pd.Click(2);
                pd.Click(3);            
                string why3;
                pd.CanConfirm(out why3);
                Chk("3.12 ★ 地区投资页同一条根因：未落地项被回滚 ⇒ 只 2 项且不含 1",
                    pd.Sel.Count == 2 && !pd.Sel.Contains(1),
                    "已选=" + pd.Sel.Count + " 项=[" + JoinInts(pd.Sel.Picked) + "]");
                Chk("3.13 地区投资页账实恒等", pd.Sel.ChargedCostTotal == pd.Sel.DeclaredCostTotal,
                    "已扣=" + pd.Sel.ChargedCostTotal + " 声明=" + pd.Sel.DeclaredCostTotal);
            }
            Console.WriteLine("");
        }

        
        private static void Sec4_ConfirmGate()
        {
            Console.WriteLine("[4] 确认闸：代价未落地 ⇒ 不许确认（不扣钱就不许开工）");
            ISel s = _before ? (ISel)new PreSel() : new ProdSel();
            s.Reset(5, C2Plan.Limits(5, 1, 9));
            s.SetExclusive(new[] { 4 });
            string why;
            s.TryPick(0, out why);
            s.NoteCost(0, 2);
            s.NoteCharged(0, true);
            Chk("4.1 第 0 项就绪 ⇒ CanConfirm true", s.CanConfirm(out why), why);

            s.TryPick(1, out why);
            s.NoteCost(1, 2);
            s.NoteCharged(1, false);
            Chk("4.2 第 1 项代价未落地 ⇒ CanConfirm false", !s.CanConfirm(out why), why);
            Chk("4.3 原因串里点出「未落地」", why.IndexOf("代价", StringComparison.Ordinal) >= 0, why);
            Chk("4.4 DeclaredCostTotal=4 / ChargedCostTotal=2",
                s.DeclaredCostTotal == 4 && s.ChargedCostTotal == 2,
                s.DeclaredCostTotal + "/" + s.ChargedCostTotal);
            Console.WriteLine("");
        }

        
        private static void Sec5_RestoreMutex()
        {
            Console.WriteLine("[5] Restore：把已落账的选择带过来时不得引入「不投资 + 建筑」并存");
            ISel s = _before ? (ISel)new PreSel() : new ProdSel();
            s.Reset(5, C2Plan.Limits(5, 1, 9));
            s.SetExclusive(new[] { 4 });
            int dropped;
            int kept = s.Restore(new List<int> { 0, 1, 4 }, out dropped);
            Chk("5.1 混着带的 carry=[0,1,4] ⇒ 只留 2 项（否决型被丢）",
                kept == 2 && s.Count == 2 && !s.Contains(4),
                "kept=" + kept + " 已选=[" + JoinInts(s.Picked) + "] dropped=" + dropped);
            Chk("5.2 HasIllegalExclusiveMix = false", !s.HasIllegalExclusiveMix, "");
            string why;
            Chk("5.3 只带「不投资」= 合法 ⇒ 保留", true && RestoreOnlyExclusive(s, out why), why);

            
            ISel s2 = _before ? (ISel)new PreSel() : new ProdSel();
            s2.Reset(5, C2Plan.Limits(5, 1, 9));
            s2.SetExclusive(new[] { 4 });
            int d2;
            int k2 = s2.Restore(new List<int> { 0, 1, 2, 3 }, out d2);
            Chk("5.4 纯建筑 carry=[0,1,2,3] ⇒ 全部保留", k2 == 4 && s2.Count == 4,
                "kept=" + k2 + " dropped=" + d2);
            Console.WriteLine("");
        }

        private static bool RestoreOnlyExclusive(ISel s, out string why)
        {
            why = "";
            ISel t = _before ? (ISel)new PreSel() : new ProdSel();
            t.Reset(5, C2Plan.Limits(5, 1, 9));
            t.SetExclusive(new[] { 4 });
            int dropped;
            int kept = t.Restore(new List<int> { 4 }, out dropped);
            if (kept != 1 || !t.Contains(4)) { why = "kept=" + kept; return false; }
            return true;
        }

        
        private static void Sec6_Regression()
        {
            Console.WriteLine("[6] 回归：上下限 / 越界 / 取消 / 文案（两臂都必须绿）");
            ISel s = _before ? (ISel)new PreSel() : new ProdSel();
            s.Reset(3, C2Plan.Limits(3, 2, 2));
            s.SetExclusive(new[] { 9 });
            string why;
            Chk("6.1 Min=2：选 1 项不能确认", s.TryPick(0, out why) == "ok" && !s.CanConfirm(out why), why);
            Chk("6.2 选第 2 项 OK", s.TryPick(1, out why) == "ok", why);
            Chk("6.3 已满 Max=2 ⇒ 第 3 项 full", s.TryPick(2, out why) == "full", why);
            Chk("6.4 满员状态可确认", s.CanConfirm(out why), why);
            Chk("6.5 越界索引 ⇒ bad-index", s.TryPick(9, out why) == "bad-index"
                || s.TryPick(99, out why) == "bad-index", why);
            Chk("6.6 负索引 ⇒ bad-index", s.TryPick(-1, out why) == "bad-index", why);

            ISel s2 = _before ? (ISel)new PreSel() : new ProdSel();
            s2.Reset(4, C2Plan.Limits(4, 1, 9));
            s2.SetExclusive(new[] { 4 });
            s2.TryPick(0, out why);
            Chk("6.7 无 {n} 的模板自动补计数",
                s2.ConfirmText("确认上述选择") == "确认上述选择（已选 1 项）", s2.ConfirmText("确认上述选择"));
            Chk("6.8 空模板有兜底", s2.ConfirmText("") == "确认上述选择（已选 1 项）", s2.ConfirmText(""));

            ISel s3 = _before ? (ISel)new PreSel() : new ProdSel();
            s3.Reset(4, C2Plan.Limits(4, 1, 9));
            s3.SetExclusive(new[] { 4 });
            s3.TryPick(0, out why);
            s3.NoteUndo(0, "BaseGame.X = false;");
            string why2, inv;
            Chk("6.9 取消：TryUnpick ok", s3.TryUnpick(0, out why2, out inv) == "ok", why2);
            Chk("6.10 取消后 Count=0", s3.Count == 0, s3.Describe());
            Console.WriteLine("");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        private sealed class MiniWorld
        {
            internal int Budget;
            internal readonly Dictionary<string, int> Nums = new Dictionary<string, int>(StringComparer.Ordinal);
            internal readonly HashSet<string> Flags = new HashSet<string>(StringComparer.Ordinal);
            
            internal bool EconomyLanded = true;
            
            internal bool FlagsLanded = true;

            internal int Num(string n) { int v; return Nums.TryGetValue(n, out v) ? v : 0; }
            internal bool Has(string f) { return Flags.Contains(f); }

            internal void Apply(string instr)
            {
                if (string.IsNullOrEmpty(instr)) return;
                C2UndoPlan p = C2UndoRule.Plan(instr);
                for (int i = 0; i < p.Stmts.Count; i++)
                {
                    C2UndoStmt st = p.Stmts[i];
                    if (st.Op == '=')
                    {
                        bool wantTrue = string.Equals(st.Value, "true", StringComparison.OrdinalIgnoreCase);
                        bool wantFalse = string.Equals(st.Value, "false", StringComparison.OrdinalIgnoreCase);
                        if (!FlagsLanded) continue;
                        if (wantTrue) Flags.Add(st.Name);
                        else if (wantFalse) Flags.Remove(st.Name);
                        continue;
                    }
                    if (st.Op == '+' || st.Op == '-')
                    {
                        int n;
                        if (!int.TryParse(st.Value, out n)) continue;
                        int d = st.Op == '+' ? n : -n;
                        if (string.Equals(st.Name, C2BudgetRule.BudgetVar, StringComparison.OrdinalIgnoreCase))
                        {
                            Budget += d;
                            continue;
                        }
                        if (!EconomyLanded) continue;       
                        Nums[st.Name] = Num(st.Name) + d;
                    }
                }
            }
        }

        
        private static void NumericTargets(string instr, List<string> names, List<int> deltas)
        {
            names.Clear();
            deltas.Clear();
            if (string.IsNullOrEmpty(instr)) return;
            C2UndoPlan p = C2UndoRule.Plan(instr);
            for (int i = 0; i < p.Stmts.Count; i++)
            {
                C2UndoStmt st = p.Stmts[i];
                if (st.Op != '+' && st.Op != '-') continue;
                if (string.Equals(st.Name, C2BudgetRule.BudgetVar, StringComparison.OrdinalIgnoreCase)) continue;
                int n;
                if (!int.TryParse(st.Value, out n)) continue;
                names.Add(st.Name);
                deltas.Add(st.Op == '+' ? n : -n);
            }
        }

        





        private static string TryCancel(MiniWorld w, C2Selection sel, int idx, bool before)
        {
            string whyU, inv;
            if (sel.CanUnpick(idx, out whyU, out inv) != "ok") return "no-undo";

            var names = new List<string>();
            var declared = new List<int>();
            NumericTargets(inv, names, declared);
            var pre = new List<int>();
            for (int i = 0; i < names.Count; i++) pre.Add(w.Num(names[i]));
            int budgetBefore = w.Budget;

            w.Apply(inv);       

            bool budgetOk = w.Budget == budgetBefore + 2;
            int numKnown = 0, numMiss = 0;
            for (int i = 0; i < names.Count; i++)
            {
                int actual = w.Num(names[i]) - pre[i];
                int want = before ? declared[i] : sel.ExpectedInverseDelta(idx, names[i], declared[i]);
                numKnown++;
                if (actual != want) numMiss++;
            }
            
            bool flagOk = true;
            {
                C2UndoPlan p = C2UndoRule.Plan(inv);
                for (int i = 0; i < p.Stmts.Count; i++)
                {
                    C2UndoStmt st = p.Stmts[i];
                    if (st.Op != '=') continue;
                    bool wantTrue = string.Equals(st.Value, "true", StringComparison.OrdinalIgnoreCase);
                    if (w.Has(st.Name) != wantTrue) flagOk = false;
                }
            }

            bool effective = C2UndoCore.Effective(budgetOk, 1, flagOk ? 0 : 1, numKnown, numMiss);
            if (!effective)
            {
                
                if (!before) w.Apply(Pages.Mega2().Instructions[idx]);
                return "aborted";
            }
            string why2, inv2;
            return sel.TryUnpick(idx, out why2, out inv2) == "ok" ? "ok" : "unpick-failed";
        }

        private static void Sec7_UndoAtomicity()
        {
            Console.WriteLine("[7] ★ 真机 2.17.56 回归：取消不回滚 / 失败重复点 ⇒ 预算虚增");

            
            Chk("7.1 期望=实测的相反数：实测 0 ⇒ 0（不是 −1）",
                C2UndoCore.ExpectedInverseDelta(-1, 0) == 0, "got=" + C2UndoCore.ExpectedInverseDelta(-1, 0));
            Chk("7.2 实测 +1 ⇒ 期望 −1", C2UndoCore.ExpectedInverseDelta(-1, 1) == -1, "");
            Chk("7.3 没测到 ⇒ 退回声明值 −1", C2UndoCore.ExpectedInverseDelta(-1, null) == -1, "");
            Chk("7.4 判定：预算/旗标/数值全中才算成功",
                C2UndoCore.Effective(true, 3, 0, 1, 0) && !C2UndoCore.Effective(true, 3, 1, 1, 0)
                && !C2UndoCore.Effective(true, 3, 0, 1, 1) && !C2UndoCore.Effective(false, 3, 0, 1, 0), "");
            Chk("7.5 失败 ⇒ 必须补偿", C2UndoCore.MustCompensate(true, 3, 0, 1, 1)
                && !C2UndoCore.MustCompensate(true, 3, 0, 1, 0), "");

            
            Page page = Pages.Mega2();
            var sel = new C2Selection();
            sel.Reset(5, C2Plan.Limits(5, 1, 9));
            sel.SetExclusive(new[] { page.ExclusiveIdx });
            var w = new MiniWorld { Budget = 20, EconomyLanded = false };
            int[] order = { 1, 2, 3, 0 };
            for (int k = 0; k < order.Length; k++)
            {
                int idx = order[k];
                string why;
                sel.TryPick(idx, out why);
                var names = new List<string>();
                var dels = new List<int>();
                NumericTargets(page.Instructions[idx], names, dels);
                var pre = new List<int>();
                for (int i = 0; i < names.Count; i++) pre.Add(w.Num(names[i]));
                w.Apply(page.Instructions[idx]);
                var measured = new Dictionary<string, int>(StringComparer.Ordinal);
                for (int i = 0; i < names.Count; i++) measured[names[i]] = w.Num(names[i]) - pre[i];
                sel.NoteNumDeltas(idx, measured);
                sel.NoteCost(idx, 2);
                sel.NoteCharged(idx, true);
                C2UndoPlan up = C2UndoRule.Plan(page.Instructions[idx]);
                sel.NoteUndo(idx, up.Reversible ? up.InverseInstruction : "");
            }
            Chk("7.6 4 项选中 · 预算 20→12", sel.Count == 4 && w.Budget == 12,
                "已选=" + sel.Count + " 预算=" + w.Budget);
            Chk("7.7 复现：选中时 Economy_Bergia 实测 = 0（+1 没落地）",
                sel.MeasuredDeltaOf(3, "BaseGame.Economy_Bergia") == 0,
                "实测=" + (sel.MeasuredDeltaOf(3, "BaseGame.Economy_Bergia") ?? -99));
            Chk("7.8 撤回的期望按实测 ⇒ 0（不是 −1）",
                sel.ExpectedInverseDelta(3, "BaseGame.Economy_Bergia", -1) == 0,
                "期望=" + sel.ExpectedInverseDelta(3, "BaseGame.Economy_Bergia", -1));

            string rc = TryCancel(w, sel, 3, _before);

            Chk("7.9 ★ 取消第 3 项 = 成功（BEFORE: 旧期望 −1 ⇒ aborted ✘）", rc == "ok", "返回=" + rc);
            Chk("7.10 账本：3 项且不含 3", sel.Count == 3 && !sel.Contains(3), sel.Describe());
            Chk("7.11 世界：预算 14（只退 2，不多退）", w.Budget == 14, "预算=" + w.Budget);
            Chk("7.12 世界：Sarna 旗标 false、其余 3 项仍 true",
                !w.Has("BaseGame.Decision_Turn06_Megaproject_Sarna")
                && w.Has("BaseGame.Decision_Turn06_Megaproject_Morna")
                && w.Has("BaseGame.Decision_Turn06_Megaproject_Conriat")
                && w.Has("BaseGame.Decision_Turn06_Megaproject_Benfi"), "");
            Chk("7.13 世界：Economy 三个变量仍 0（没被退成负数）",
                w.Num("BaseGame.Economy_Bergia") == 0 && w.Num("BaseGame.Economy_Lorren") == 0
                && w.Num("BaseGame.Economy_Gruni") == 0,
                "Bergia=" + w.Num("BaseGame.Economy_Bergia") + " Lorren=" + w.Num("BaseGame.Economy_Lorren")
                + " Gruni=" + w.Num("BaseGame.Economy_Gruni"));
            Chk("7.14 ★ 三者一致：账本 3 项 ↔ 3 个施工旗标 ↔ 预算 14",
                sel.Count == 3 && w.Budget == 20 - 3 * 2, "已选=" + sel.Count + " 预算=" + w.Budget);

            
            {
                var sel2 = new C2Selection();
                sel2.Reset(5, C2Plan.Limits(5, 1, 9));
                sel2.SetExclusive(new[] { page.ExclusiveIdx });
                var w2 = new MiniWorld { Budget = 20, EconomyLanded = true };
                int[] ord2 = { 1, 2, 3, 0 };
                for (int k = 0; k < ord2.Length; k++)
                {
                    int idx = ord2[k];
                    string why;
                    sel2.TryPick(idx, out why);
                    var names = new List<string>(); var dels = new List<int>();
                    NumericTargets(page.Instructions[idx], names, dels);
                    var pre = new List<int>();
                    for (int i = 0; i < names.Count; i++) pre.Add(w2.Num(names[i]));
                    w2.Apply(page.Instructions[idx]);
                    var measured = new Dictionary<string, int>(StringComparer.Ordinal);
                    for (int i = 0; i < names.Count; i++) measured[names[i]] = w2.Num(names[i]) - pre[i];
                    sel2.NoteNumDeltas(idx, measured);
                    sel2.NoteCost(idx, 2); sel2.NoteCharged(idx, true);
                    C2UndoPlan up = C2UndoRule.Plan(page.Instructions[idx]);
                    sel2.NoteUndo(idx, up.Reversible ? up.InverseInstruction : "");
                }
                int b0 = w2.Budget;
                w2.FlagsLanded = false;                 
                string r1 = TryCancel(w2, sel2, 3, _before);
                string r2 = TryCancel(w2, sel2, 3, _before);
                string r3 = TryCancel(w2, sel2, 3, _before);
                Chk("7.15 ★ 撤回失败（旗标没落地）⇒ 取消作废（aborted）",
                    r1 == "aborted" && r2 == "aborted" && r3 == "aborted", r1 + "/" + r2 + "/" + r3);
                Chk("7.16 ★ AFTER：失败已补偿 ⇒ 预算回到 12（连点 3 次不累加）",
                    w2.Budget == b0, "起始=" + b0 + " 连点后=" + w2.Budget);
                Chk("7.17 AFTER：失败后账本仍 4 项（已选不变）", sel2.Count == 4, sel2.Describe());
                Chk("7.18 AFTER：失败后世界仍 4 个施工旗标（补偿把选中态放回去了）",
                    w2.Has("BaseGame.Decision_Turn06_Megaproject_Sarna")
                    && w2.Has("BaseGame.Decision_Turn06_Megaproject_Morna")
                    && w2.Has("BaseGame.Decision_Turn06_Megaproject_Conriat")
                    && w2.Has("BaseGame.Decision_Turn06_Megaproject_Benfi"), "");
            }
            Console.WriteLine("");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static void Sec8_LedgerCarry()
        {
            Console.WriteLine("[8] ★ 账本生命周期：实测值跨页残留（F1）· 重进丢三本账（F3）");
            const string Ber = "BaseGame.Economy_Bergia";

            
            {
                var s = new C2Selection();
                s.Reset(5, C2Plan.Limits(5, 1, 9));
                string why;
                s.TryPick(0, out why);
                var d = new Dictionary<string, int>(StringComparer.Ordinal);
                d[Ber] = 0;                       
                s.NoteNumDeltas(0, d);
                Chk("8.1 立账：选中时实测 0 ⇒ 撤回期望 = 0（不是声明值 −1）",
                    s.ExpectedInverseDelta(0, Ber, -1) == 0,
                    "got=" + s.ExpectedInverseDelta(0, Ber, -1));

                s.Reset(5, C2Plan.Limits(5, 1, 9));            
                int? got = s.MeasuredDeltaOf(0, Ber);
                Chk("8.2 ★ Reset(旧重载) 必须清掉实测数值账（MeasuredDeltaOf ⇒ null）",
                    got == null, "got=" + (got.HasValue ? got.Value.ToString() : "null"));
                Chk("8.3 ★ 清掉之后撤回期望退回**声明值** −1（不许沿用上一页的实测 0）",
                    s.ExpectedInverseDelta(0, Ber, -1) == -1,
                    "got=" + s.ExpectedInverseDelta(0, Ber, -1));
            }
            {
                var s = new C2Selection();
                var legal = new List<int> { 0, 1, 2, 3, 4 };
                s.Reset(legal, 5, C2Plan.Limits(5, 1, 9));
                string why;
                s.TryPick(0, out why);
                var d = new Dictionary<string, int>(StringComparer.Ordinal);
                d[Ber] = 0;
                s.NoteNumDeltas(0, d);
                s.Reset(legal, 5, C2Plan.Limits(5, 1, 9));     
                int? got2 = s.MeasuredDeltaOf(0, Ber);
                Chk("8.4 ★ Reset(新重载 · Setup 走这条) 必须清掉实测数值账",
                    got2 == null, "got=" + (got2.HasValue ? got2.Value.ToString() : "null"));
            }
            {
                
                var s = new C2Selection();
                s.Reset(5, C2Plan.Limits(5, 1, 9));
                var d = new Dictionary<string, int>(StringComparer.Ordinal);
                d[Ber] = 0;
                s.NoteNumDeltas(2, d);                         
                string why;
                s.TryPick(2, out why);                         
                int? got3 = s.MeasuredDeltaOf(2, Ber);
                Chk("8.5 ★ TryPick 成功后旧实测作废（MeasuredDeltaOf ⇒ null）",
                    got3 == null, "got=" + (got3.HasValue ? got3.Value.ToString() : "null"));
            }

            
            {
                Page page = Pages.Mega2();
                var legal = new List<int> { 0, 1, 2, 3, 4 };
                var lim = C2Plan.Limits(5, 1, 9);
                var sel = new C2Selection();
                sel.Reset(legal, 5, lim);
                string why;
                sel.TryPick(0, out why);
                sel.NoteCost(0, 2);
                sel.NoteCharged(0, true);
                var d = new Dictionary<string, int>(StringComparer.Ordinal);
                d[Ber] = 0;
                sel.NoteNumDeltas(0, d);
                C2UndoPlan up = C2UndoRule.Plan(page.Instructions[0]);
                sel.NoteUndo(0, up.Reversible ? up.InverseInstruction : "");
                Chk("8.6 立账：已选 1 项 · 已扣 2/2 · 撤回期望 0",
                    sel.Count == 1 && sel.ChargedCostTotal == 2 && sel.DeclaredCostTotal == 2
                    && sel.ExpectedInverseDelta(0, Ber, -1) == 0, sel.Describe());

                
                var carry = new List<int>();
                var carryUndo = new List<string>();
                var carryCost = new List<int>();
                var carryCharged = new List<bool>();
                var carryNum = new List<IDictionary<string, int>>();
                for (int i = 0; i < sel.Picked.Count; i++)
                {
                    int v = sel.Picked[i];
                    carry.Add(v);
                    carryUndo.Add(sel.UndoOf(v));
                    carryCost.Add(sel.CostOf(v));
                    carryCharged.Add(sel.ChargedOf(v));
                    carryNum.Add(sel.NumDeltasOf(v));
                }
                sel.Reset(legal, 5, lim);                      
                int dropped;
                sel.Restore(carry, out dropped);
                for (int i = 0; i < carry.Count; i++)
                {
                    if (!sel.Contains(carry[i])) continue;
                    if (carryUndo[i].Length > 0) sel.NoteUndo(carry[i], carryUndo[i]);
                    if (_before) continue;                     
                    sel.NoteCost(carry[i], carryCost[i]);
                    if (!carryCharged[i]) sel.NoteCharged(carry[i], false);
                    if (carryNum[i] != null && carryNum[i].Count > 0) sel.NoteNumDeltas(carry[i], carryNum[i]);
                }
                Chk("8.7 ★ 重进后：代价账带回来了（已扣 2/2 · 声明不再变 0）",
                    sel.ChargedCostTotal == 2 && sel.DeclaredCostTotal == 2,
                    "已扣=" + sel.ChargedCostTotal + "/" + sel.DeclaredCostTotal + "｜" + sel.Describe());
                Chk("8.8 ★ 重进后：撤回期望仍按**实测** = 0（不退回声明值 −1）",
                    sel.ExpectedInverseDelta(0, Ber, -1) == 0,
                    "got=" + sel.ExpectedInverseDelta(0, Ber, -1));
                Chk("8.9 ★ 重进后：已选/可撤回不丢（1 项 · 可撤回 1）",
                    sel.Count == 1 && sel.UndoCappableCount == 1, sel.Describe());
                Chk("8.10 ★ 重进后「代价未落地不许确认」仍有据：把这一项当欠账登记 ⇒ CanConfirm 必须拦住",
                    Gate_ChargedStillWorks(sel), "");
            }
            Console.WriteLine("");
        }

        
        private static bool Gate_ChargedStillWorks(C2Selection sel)
        {
            sel.NoteCharged(0, false);
            string why;
            bool can = sel.CanConfirm(out why);
            return !can && sel.UnchargedCount == 1;
        }

        
        private static Device NewDevice(Page p, ISel s, int budget, bool patchBodyMutex)
        {
            return new Device(s, p, budget, patchBodyMutex);
        }

        private static string JoinInts(IReadOnlyList<int> xs)
        {
            if (xs == null || xs.Count == 0) return "";
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < xs.Count; i++) { if (i > 0) sb.Append(','); sb.Append(xs[i]); }
            return sb.ToString();
        }

        private static void Chk(string name, bool ok, string detail)
        {
            _checks++;
            if (ok) _pass++; else _fail++;
            Console.WriteLine((ok ? "  PASS  " : "  FAIL  ")
                + name.PadRight(74) + "  " + detail);
        }
    }
}
