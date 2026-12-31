using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LawRegionBonusSequenceTest
{
    using Oikonomia;

    

















    internal static class Program
    {
        
        
        private static readonly string[] Vars =
        {
            "BaseGame.Economy_Nargis",
            "BaseGame.Economy_Gelsland",
            "BaseGame.Economy_GreaterHolsord",
        };

        private static readonly string[] Labels = { "纳尔吉斯", "盖尔斯兰", "大霍尔索德" };

        private const int IxNargis = 0, IxGelsland = 1, IxHolsord = 2;

        
        
        
        








        internal sealed class World
        {
            internal readonly Dictionary<string, bool> Bools = new Dictionary<string, bool>(StringComparer.Ordinal);
            internal readonly Dictionary<string, int> Ints = new Dictionary<string, int>(StringComparer.Ordinal);
            internal readonly HashSet<string> UnknownNames = new HashSet<string>(StringComparer.Ordinal);

            
            internal bool Ready = true;

            internal int ApplyCount;
            internal string LastInstructions;
            
            internal int Unparsed;

            internal Tri Read(string name)
            {
                if (!Ready) return Tri.Unknown;
                if (UnknownNames.Contains(name)) return Tri.Unknown;
                bool b;
                if (Bools.TryGetValue(name, out b)) return b ? Tri.True : Tri.False;
                if (Ints.ContainsKey(name)) return Tri.Unknown;   
                return Tri.False;                                  
            }

            internal int GetInt(string name)
            {
                int v;
                return Ints.TryGetValue(name, out v) ? v : int.MinValue;
            }

            internal void SetInt(string name, int v) { Ints[name] = v; }
            internal void SetBool(string name, bool v) { Bools[name] = v; }

            
            internal World Reload()
            {
                var w = new World { Ready = Ready };
                foreach (var kv in Bools) w.Bools[kv.Key] = kv.Value;
                foreach (var kv in Ints) w.Ints[kv.Key] = kv.Value;
                foreach (var s in UnknownNames) w.UnknownNames.Add(s);
                LawRegionBonus.ForgetMemory();                 
                return w;
            }

            internal bool Apply(string instructions)
            {
                ApplyCount++;
                LastInstructions = instructions;
                if (string.IsNullOrEmpty(instructions)) return true;
                int i = 0, n = instructions.Length;
                bool any = false;
                while (i < n)
                {
                    while (i < n && char.IsWhiteSpace(instructions[i])) i++;
                    if (i >= n) break;
                    if (!Lit(instructions, i, "Variable[\"")) { Unparsed++; return false; }
                    i += "Variable[\"".Length;
                    int e = instructions.IndexOf('"', i);
                    if (e < 0) { Unparsed++; return false; }
                    string name = instructions.Substring(i, e - i);
                    i = e + 1;
                    if (!Lit(instructions, i, "] = ")) { Unparsed++; return false; }
                    i += 4;
                    int semi = instructions.IndexOf(';', i);
                    if (semi < 0) { Unparsed++; return false; }
                    string val = instructions.Substring(i, semi - i).Trim();
                    i = semi + 1;
                    if (string.Equals(val, "true", StringComparison.Ordinal)) Bools[name] = true;
                    else if (string.Equals(val, "false", StringComparison.Ordinal)) Bools[name] = false;
                    else
                    {
                        int num;
                        if (!int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
                        { Unparsed++; return false; }
                        Ints[name] = num;
                    }
                    any = true;
                }
                return any;
            }

            private static bool Lit(string s, int i, string lit)
            {
                return i + lit.Length <= s.Length && string.CompareOrdinal(s, i, lit, 0, lit.Length) == 0;
            }
        }

        
        
        
        internal sealed class RunResult
        {
            internal LawBonusStep Step;
            internal string Instructions;
            internal int[] Before;
            internal int[] After;
            internal bool ApplyOk;
            internal bool AllOk;
            internal string AppliedLine;
            internal string DeltaLine;
        }

        private static List<RunResult> RunOnce(World w, IList<LawBonusRule> rules, bool enabled)
        {
            var outp = new List<RunResult>();
            var steps = LawRegionBonus.Plan(rules, w.Read, enabled);
            for (int s = 0; s < steps.Length; s++)
            {
                var st = steps[s];
                var res = new RunResult { Step = st };
                outp.Add(res);
                if (st.Verdict != LawBonusVerdict.Applied) continue;   

                var rule = st.Rule;
                var cur = new int[Vars.Length];
                bool bad = false;
                for (int k = 0; k < rule.Regions.Length; k++)
                {
                    int idx = rule.Regions[k];
                    cur[idx] = w.GetInt(Vars[idx]);
                    if (cur[idx] == int.MinValue) bad = true;
                }
                if (bad) continue;                                     

                res.Before = new int[rule.Regions.Length];
                var labels = new string[rule.Regions.Length];
                for (int k = 0; k < rule.Regions.Length; k++)
                {
                    res.Before[k] = cur[rule.Regions[k]];
                    labels[k] = Labels[rule.Regions[k]];
                }

                res.Instructions = LawRegionBonus.BuildInstructions(rule, Vars, cur);
                if (string.IsNullOrEmpty(res.Instructions)) continue;
                res.ApplyOk = w.Apply(res.Instructions);

                res.After = new int[rule.Regions.Length];
                int hit = 0;
                for (int k = 0; k < rule.Regions.Length; k++)
                {
                    int idx = rule.Regions[k];
                    res.After[k] = w.GetInt(Vars[idx]);
                    if (res.After[k] == res.Before[k] + rule.Delta) hit++;
                }
                Tri stampBack = w.Read(rule.Stamp);
                res.AllOk = hit == rule.Regions.Length && stampBack == Tri.True;

                res.AppliedLine = LawRegionBonus.AppliedLog(rule, labels);
                res.DeltaLine = LawRegionBonus.DeltaLog(labels, res.Before, res.After, res.AllOk);
            }
            return outp;
        }

        
        
        
        private static int _pass, _fail;
        private static readonly StringBuilder Rep = new StringBuilder();

        private static void Check(string name, bool ok, string detail)
        {
            if (ok) { _pass++; Rep.AppendLine("  [PASS] " + name + "｜" + detail); }
            else { _fail++; Rep.AppendLine("  [FAIL] " + name + "｜" + detail); }
        }

        private static string N(object o) { return o == null ? "<null>" : o.ToString(); }

        private static World Fresh()
        {
            LawRegionBonus.ForgetMemory();
            var w = new World();
            w.SetInt(Vars[IxNargis], 12);        
            w.SetInt(Vars[IxGelsland], 8);
            w.SetInt(Vars[IxHolsord], 15);
            
            w.SetBool(LawRegionBonus.TourismFlag, true);
            return w;
        }

        private static RunResult Only(List<RunResult> r, string who)
        {
            if (r.Count != 1) throw new InvalidOperationException(who + "：期望 1 条规划，实得 " + r.Count);
            return r[0];
        }

        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Rep.AppendLine("═══ 法案三地区经济奖励 · 序列装置 ═══");
            Rep.AppendLine("被测 = 生产源码 LawRegionBonus.cs（" + (IsNaive() ? "★ BEFORE 模型在编：Naive\\LawRegionBonusNaive.cs" : "AFTER：生产 LawRegionBonus 本体") + "）");

            
            var w = Fresh();
            var a = Only(RunOnce(w, LawRegionBonus.Rules, true), "A");
            Check("A1 flag=True+无标记 ⇒ 判据=Applied", a.Step.Verdict == LawBonusVerdict.Applied, "verdict=" + a.Step.Verdict);
            Check("A2 指令含 3 条地区写入且值 = 现值+1",
                a.Instructions != null
                && a.Instructions.Contains(LawRegionBonus.NumInstr(Vars[IxNargis], 13))
                && a.Instructions.Contains(LawRegionBonus.NumInstr(Vars[IxGelsland], 9))
                && a.Instructions.Contains(LawRegionBonus.NumInstr(Vars[IxHolsord], 16)),
                "指令=" + N(a.Instructions));
            Check("A3 指令含标记置真（同批 chunk）",
                a.Instructions != null && a.Instructions.Contains(LawRegionBonus.BoolInstr(LawRegionBonus.TourismStamp, true)),
                "标记=" + LawRegionBonus.TourismStamp);
            Check("A4 应用后三地区各 +1",
                w.GetInt(Vars[IxNargis]) == 13 && w.GetInt(Vars[IxGelsland]) == 9 && w.GetInt(Vars[IxHolsord]) == 16,
                "实际=" + w.GetInt(Vars[IxNargis]) + "/" + w.GetInt(Vars[IxGelsland]) + "/" + w.GetInt(Vars[IxHolsord])
                + "（装置不认识的语句 " + w.Unparsed + " 条）");
            Check("A5 ★ 标记落进**游戏变量**（不是进程内存）", w.Read(LawRegionBonus.TourismStamp) == Tri.True,
                "读回=" + LuaExpr.Text(w.Read(LawRegionBonus.TourismStamp)));
            Check("A6 触发日志行形态", a.AppliedLine != null
                && a.AppliedLine.Contains("触发 flag=" + LawRegionBonus.TourismFlag)
                && a.AppliedLine.Contains("三地区各 +1"),
                a.AppliedLine);
            Check("A7 数值日志行形态", a.DeltaLine ==
                "[OI][regionbonus] 纳尔吉斯 12→13 ｜ 盖尔斯兰 8→9 ｜ 大霍尔索德 15→16 ok=True",
                a.DeltaLine);

            
            var b = Only(RunOnce(w, LawRegionBonus.Rules, true), "B");
            Check("B1 再跑一次 ⇒ AlreadyApplied", b.Step.Verdict == LawBonusVerdict.AlreadyApplied, "verdict=" + b.Step.Verdict);
            Check("B2 再跑一次 ⇒ 不写（指令为空）", string.IsNullOrEmpty(b.Instructions), "指令=" + N(b.Instructions));
            Check("B3 再跑一次 ⇒ 数值不变",
                w.GetInt(Vars[IxNargis]) == 13 && w.GetInt(Vars[IxGelsland]) == 9 && w.GetInt(Vars[IxHolsord]) == 16,
                "实际=" + w.GetInt(Vars[IxNargis]) + "/" + w.GetInt(Vars[IxGelsland]) + "/" + w.GetInt(Vars[IxHolsord]));
            Check("B4 跳过日志行形态", LawRegionBonus.SkipLog(LawRegionBonus.Rules[0]).Contains("已发放（标记=1）⇒ 跳过"),
                LawRegionBonus.SkipLog(LawRegionBonus.Rules[0]));

            LawRegionBonus.ForgetMemory();      
            var b5 = Only(RunOnce(w, LawRegionBonus.Rules, true), "B5");
            Check("B5 ★ 清内存后仍 AlreadyApplied（幂等不靠内存）", b5.Step.Verdict == LawBonusVerdict.AlreadyApplied,
                "verdict=" + b5.Step.Verdict);

            var w2 = w.Reload();                
            var b6 = Only(RunOnce(w2, LawRegionBonus.Rules, true), "B6");
            Check("B6 ★ 读档后不重复发放", b6.Step.Verdict == LawBonusVerdict.AlreadyApplied
                && w2.GetInt(Vars[IxNargis]) == 13 && w2.GetInt(Vars[IxGelsland]) == 9 && w2.GetInt(Vars[IxHolsord]) == 16,
                "verdict=" + b6.Step.Verdict + " 值=" + w2.GetInt(Vars[IxNargis]) + "/" + w2.GetInt(Vars[IxGelsland]) + "/" + w2.GetInt(Vars[IxHolsord]));

            
            var wc = Fresh();
            wc.UnknownNames.Add(LawRegionBonus.TourismFlag);        
            var c1 = Only(RunOnce(wc, LawRegionBonus.Rules, true), "C1");
            Check("C1 ★ flag 读不到 ⇒ FlagUnknown、不写、不置标记",
                c1.Step.Verdict == LawBonusVerdict.FlagUnknown && string.IsNullOrEmpty(c1.Instructions)
                && wc.Read(LawRegionBonus.TourismStamp) != Tri.True,
                "verdict=" + c1.Step.Verdict);

            wc.UnknownNames.Clear();             
            var c2 = Only(RunOnce(wc, LawRegionBonus.Rules, true), "C2");
            Check("C2 Unknown 之后 flag 变真 ⇒ 照样发放（未知没被当成「已决定」）",
                c2.Step.Verdict == LawBonusVerdict.Applied, "verdict=" + c2.Step.Verdict);

            
            
            var wc3 = Fresh();
            wc3.Ready = false;
            var c3 = Only(RunOnce(wc3, LawRegionBonus.Rules, true), "C3");
            Check("C3 整表读不到 ⇒ 报 StampUnknown（标记先判）、照样一个字都不写",
                c3.Step.Verdict == LawBonusVerdict.StampUnknown && string.IsNullOrEmpty(c3.Instructions)
                && wc3.GetInt(Vars[IxNargis]) == 12,
                "verdict=" + c3.Step.Verdict);

            var wd = Fresh();
            wd.SetBool(LawRegionBonus.TourismFlag, true);
            wd.UnknownNames.Add(LawRegionBonus.TourismStamp);         
            var d2 = Only(RunOnce(wd, LawRegionBonus.Rules, true), "D2");
            Check("D2 ★ 标记读不到 ⇒ StampUnknown、不写（宁可不发，不可重复发）",
                d2.Step.Verdict == LawBonusVerdict.StampUnknown && string.IsNullOrEmpty(d2.Instructions),
                "verdict=" + d2.Step.Verdict);

            
            var wf = Fresh();
            wf.SetBool(LawRegionBonus.TourismFlag, false);
            var e1 = Only(RunOnce(wf, LawRegionBonus.Rules, true), "D1");
            Check("D1 flag=False ⇒ NotTriggered、不写、标记仍非真",
                e1.Step.Verdict == LawBonusVerdict.NotTriggered && string.IsNullOrEmpty(e1.Instructions)
                && wf.Read(LawRegionBonus.TourismStamp) != Tri.True,
                "verdict=" + e1.Step.Verdict);

            
            var we = Fresh();
            we.SetBool(LawRegionBonus.TourismFlag, true);
            RunOnce(we, LawRegionBonus.Rules, true);                   
            we.SetBool(LawRegionBonus.TourismFlag, false);              
            var f1 = Only(RunOnce(we, LawRegionBonus.Rules, true), "E1");
            Check("E1 已发放后 flag 变假 ⇒ 不重复发、不回滚",
                f1.Step.Verdict == LawBonusVerdict.AlreadyApplied && string.IsNullOrEmpty(f1.Instructions)
                && we.GetInt(Vars[IxNargis]) == 13,
                "verdict=" + f1.Step.Verdict + " 纳尔吉斯=" + we.GetInt(Vars[IxNargis]));
            we.SetBool(LawRegionBonus.TourismFlag, true);
            var f2 = Only(RunOnce(we, LawRegionBonus.Rules, true), "E2");
            Check("E2 flag 再变真 ⇒ 仍不二次发放",
                f2.Step.Verdict == LawBonusVerdict.AlreadyApplied && we.GetInt(Vars[IxNargis]) == 13,
                "verdict=" + f2.Step.Verdict + " 纳尔吉斯=" + we.GetInt(Vars[IxNargis]));

            
            var wg = Fresh();
            wg.SetBool("BaseGame.Policy_SyntheticA", true);
            wg.SetBool("BaseGame.Policy_SyntheticB", true);
            var synth = new List<LawBonusRule>
            {
                new LawBonusRule("synthA", "BaseGame.Policy_SyntheticA", new[] { IxNargis }, 2,
                                 "BaseGame.OI_SynthA", "合成规则A"),
                new LawBonusRule("synthB", "BaseGame.Policy_SyntheticB", new[] { IxHolsord }, 3,
                                 "BaseGame.OI_SynthB", "合成规则B"),
            };
            var g = RunOnce(wg, synth, true);
            Check("G1 ★ 自造 2 行规则表 ⇒ 两条都生效（加一行就够，没有第二处要改）",
                g.Count == 2
                && g[0].Step.Verdict == LawBonusVerdict.Applied && g[1].Step.Verdict == LawBonusVerdict.Applied,
                "条数=" + g.Count + " 判据=" + (g.Count > 1 ? N(g[0].Step.Verdict) + "/" + N(g[1].Step.Verdict) : "-"));
            Check("G2 两条规则各写各的标记、各加各的地区（不串味）",
                wg.Read("BaseGame.OI_SynthA") == Tri.True && wg.Read("BaseGame.OI_SynthB") == Tri.True
                && wg.GetInt(Vars[IxNargis]) == 14 && wg.GetInt(Vars[IxGelsland]) == 8 && wg.GetInt(Vars[IxHolsord]) == 18,
                "纳尔吉斯=" + wg.GetInt(Vars[IxNargis]) + " 盖尔斯兰=" + wg.GetInt(Vars[IxGelsland])
                + " 大霍尔索德=" + wg.GetInt(Vars[IxHolsord]));

            
            var wh = Fresh();
            wh.SetBool(LawRegionBonus.TourismFlag, true);
            var h1 = Only(RunOnce(wh, LawRegionBonus.Rules, false), "H1");
            Check("H1 ★ cfg 关 ⇒ Disabled、一个字都不写",
                h1.Step.Verdict == LawBonusVerdict.Disabled && string.IsNullOrEmpty(h1.Instructions)
                && wh.Read(LawRegionBonus.TourismStamp) != Tri.True && wh.GetInt(Vars[IxNargis]) == 12,
                "verdict=" + h1.Step.Verdict);
            var h2 = Only(RunOnce(wh, LawRegionBonus.Rules, true), "H2");
            Check("H2 cfg 开回来 ⇒ 恢复发放", h2.Step.Verdict == LawBonusVerdict.Applied, "verdict=" + h2.Step.Verdict);

            
            var r0 = LawRegionBonus.Rules[0];
            Check("I1 规则表 = 1 条", LawRegionBonus.Rules.Length == 1, "长度=" + LawRegionBonus.Rules.Length);
            Check("I2 触发变量 = Policy_Economy_TourismAct", r0.Flag == "BaseGame.Policy_Economy_TourismAct", r0.Flag);
            Check("I3 标记 = OI_TourismLawRegionBonus", r0.Stamp == "BaseGame.OI_TourismLawRegionBonus", r0.Stamp);
            Check("I4 目标 = 三个地区{0,1,2}、增量 +1",
                r0.Regions.Length == 3 && r0.Regions[0] == 0 && r0.Regions[1] == 1 && r0.Regions[2] == 2 && r0.Delta == 1,
                "regions=" + string.Join(",", r0.Regions) + " delta=" + r0.Delta);
            Check("I5 规则表自检通过", string.IsNullOrEmpty(LawRegionBonus.SelfCheck(Vars.Length)),
                LawRegionBonus.SelfCheck(Vars.Length) == "" ? "PASS" : LawRegionBonus.SelfCheck(Vars.Length));

            
            var wj = Fresh();
            var j = Only(RunOnce(wj, LawRegionBonus.Rules, true), "J");
            Check("J1 每条语句都是 Variable[\"…\"] 全表形式（裸名会被原样输出成 Lua 全局 ⇒ 静默失效）",
                wj.Unparsed == 0 && j.Instructions != null && !j.Instructions.Contains("+= "),
                "不认识的语句=" + wj.Unparsed + " 指令=" + N(j.Instructions));
            Check("J2 数值是绝对值（不是 += ⇒ 重放不翻倍）",
                j.Instructions != null && j.Instructions.Contains("= 13;") && j.Instructions.Contains("= 9;")
                && j.Instructions.Contains("= 16;"),
                N(j.Instructions));

            var wj2 = new World();                       
            wj2.SetInt(Vars[IxNargis], 12); wj2.SetInt(Vars[IxGelsland], 8); wj2.SetInt(Vars[IxHolsord], 15);
            wj2.Apply(j.Instructions);
            wj2.Apply(j.Instructions);                   
            Check("J3 同一批指令重放两次 ⇒ 仍是 13/9/16（绝对值幂等；+= 会翻倍）",
                wj2.GetInt(Vars[IxNargis]) == 13 && wj2.GetInt(Vars[IxGelsland]) == 9 && wj2.GetInt(Vars[IxHolsord]) == 16,
                "重放后=" + wj2.GetInt(Vars[IxNargis]) + "/" + wj2.GetInt(Vars[IxGelsland]) + "/" + wj2.GetInt(Vars[IxHolsord])
                + "（装置不认识的语句 " + wj2.Unparsed + " 条）");

            Console.WriteLine(Rep.ToString());
            Console.WriteLine("CHECKS total=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail
                              + (IsNaive() ? "  [BEFORE 模型]" : "  [AFTER 生产源码]"));
            Console.WriteLine("VERDICT " + (_fail == 0 ? "GREEN" : "RED"));
            return _fail == 0 ? 0 : 1;
        }

        
        private static bool IsNaive()
        {
            return LawRegionBonus.Describe().Contains("BEFORE");
        }
    }
}
