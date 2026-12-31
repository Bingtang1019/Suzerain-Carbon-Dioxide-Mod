
































using System;
using System.Collections.Generic;
using Oikonomia;

namespace FirstMegaNameTest
{
    





    internal sealed class FakeTable : FirstMegaCore.INameTable
    {
        
        internal bool EngineLoaded = true;
        
        internal readonly HashSet<string> Engine = new HashSet<string>(StringComparer.Ordinal);
        
        internal readonly HashSet<string> Ledger = new HashSet<string>(StringComparer.Ordinal);

        internal int DeclareCalls;
        
        internal bool RegisterLands = true;
        
        internal bool DeclareReturnsTrue = true;

        internal FakeTable Seed(params string[] names)
        {
            if (names != null) for (int i = 0; i < names.Length; i++) if (names[i] != null) Engine.Add(names[i]);
            return this;
        }

        public bool InEngineNameTable(string name, out bool asked)
        {
            if (!EngineLoaded) { asked = false; return false; }   
            asked = true;
            return Engine.Contains(name);
        }

        public bool TryIsDeclared(string name, out bool declared)
        {
            if (Ledger.Contains(name)) { declared = true; return true; }
            declared = Engine.Contains(name);
            return declared;
        }

        public bool DeclareBool(string name)
        {
            DeclareCalls++;
            Ledger.Add(name);
            if (!DeclareReturnsTrue) return false;
            if (EngineLoaded && RegisterLands) Engine.Add(name);
            return true;     
        }
    }

    
    internal sealed class GameVars
    {
        private readonly FakeTable _t;
        internal bool LatchTrue;     
        internal int Ed;             
        internal GameVars(FakeTable t) { _t = t; }

        
        internal bool ReadLatch(string name) { return _t.Engine.Contains(name) && LatchTrue; }

        
        internal void WriteLatch(string name) { if (_t.Engine.Contains(name)) LatchTrue = true; }
    }

    internal static class Program
    {
        private static bool _before;
        private static int _checks, _passed, _failed;

        private static void Check(string name, bool ok, string detail)
        {
            _checks++;
            if (ok) { _passed++; Console.WriteLine("  PASS  " + name + (detail.Length > 0 ? "   " + detail : "")); }
            else { _failed++; Console.WriteLine("  FAIL  " + name + "   <<< " + detail); }
        }

        
        private static bool OldEnsure(FakeTable t, string name)
        {
            bool asked;
            if (t.InEngineNameTable(name, out asked)) return true;   
            if (asked) return false;                                  
            bool declared;
            if (t.TryIsDeclared(name, out declared) && declared) return true;
            return t.DeclareBool(name);
        }

        
        private static bool NewEnsure(FakeTable t, string name)
        {
            FirstMegaCore.NameEnsure r;
            return FirstMegaCore.EnsureName(t, name, out r);
        }

        private static bool Ensure(FakeTable t, string name)
        {
            return _before ? OldEnsure(t, name) : NewEnsure(t, name);
        }

        



        private static string Settle(FakeTable t, GameVars g, string latch, int startEd)
        {
            if (!Ensure(t, latch)) return "拒发（闩名不可读）";
            bool latched = g.ReadLatch(latch);
            var plan = FirstMegaCore.PlanStartEd(true, false, latched, false, startEd, 3);
            if (plan.Start == FirstMegaCore.EdStep.GrantStart)
            {
                g.WriteLatch(latch);
                g.Ed += plan.StartAdd;
                return "发放 +" + plan.StartAdd;
            }
            if (plan.Start == FirstMegaCore.EdStep.MarkOnly) { g.WriteLatch(latch); return "只落闩"; }
            return "已发过（不重复加）";
        }

        private static int Main(string[] args)
        {
            try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }
            for (int i = 0; i < args.Length; i++)
                if (string.Equals(args[i], "--before", StringComparison.Ordinal)) _before = true;

            const string H3 = FirstMegaCore.LatchH3;        
            const string Start = FirstMegaCore.LatchStart;
            const int StartEd = 1;                          

            Console.WriteLine("FirstMegaNameTest —— 第一巨构闩名登记闸（AGENTS §4.7）");
            Console.WriteLine("臂 = " + (_before
                ? "BEFORE（旧 FmEnsureName：if (asked) return false;）"
                : "AFTER（生产 FirstMegaCore.EnsureName：先 DeclareBool 再复查活表）"));
            Console.WriteLine("");

            
            Console.WriteLine("[S1] 玩家日志 4213 的现场：引擎已装载、活表里没有我们的闩名（我们自己造的）");
            {
                var t = new FakeTable().Seed(FirstMegaCore.InvHighway, FirstMegaCore.OnTimeHighway, "BaseGame.Economy");
                var g = new GameVars(t);
                int declareBefore = t.DeclareCalls;
                string a = Settle(t, g, H3, StartEd);
                string b = Settle(t, g, H3, StartEd);
                string c = Settle(t, g, H3, StartEd);
                Console.WriteLine("         逐回合：" + a + " → " + b + " → " + c
                    + "｜ED=" + g.Ed + "｜DeclareCalls=" + t.DeclareCalls
                    + "｜活表含闩=" + t.Engine.Contains(H3));
                Check("S1.1 第 1 回合就能发（登记成功 ⇒ 闩可读）", g.Ed == 1,
                    "ED=" + g.Ed + "（期望 1）" + (_before ? "  ← BEFORE：asked=true 且不在表 ⇒ 直接 return false ⇒ 永不登记 ⇒ 永不发" : ""));
                Check("S1.2 3 回合只发一次（不许重复发）", g.Ed <= 1, "ED=" + g.Ed + "（必须 <= 1）");
                Check("S1.3 闩名真的进过活表", t.Engine.Contains(H3),
                    "活表含闩=" + t.Engine.Contains(H3) + "｜DeclareCalls=" + (t.DeclareCalls - declareBefore));
                Check("S1.4 登记只做一次（后续回合不再调 DeclareBool，不刷日志）",
                    t.DeclareCalls - declareBefore <= 1, "DeclareCalls=" + (t.DeclareCalls - declareBefore));
            }
            Console.WriteLine("");

            
            Console.WriteLine("[S2] 重试：第 1 回合 DeclareBool 返回 true 但引擎侧登记被回滚（真机口径）");
            {
                var t = new FakeTable().Seed(FirstMegaCore.InvHighway, FirstMegaCore.OnTimeHighway);
                var g = new GameVars(t);
                t.RegisterLands = false;                       
                string a = Settle(t, g, H3, StartEd);
                Check("S2.1 未登记 ⇒ **本回合绝不发放**（安全性质）", g.Ed == 0,
                    "ED=" + g.Ed + "（期望 0）｜第 1 回合=" + a);
                t.RegisterLands = true;                        
                string b = Settle(t, g, H3, StartEd);
                string c = Settle(t, g, H3, StartEd);
                Console.WriteLine("         逐回合：" + a + " → " + b + " → " + c + "｜ED=" + g.Ed
                    + "｜DeclareCalls=" + t.DeclareCalls);
                Check("S2.2 下一回合重试成功 ⇒ 发一次", g.Ed == 1,
                    "ED=" + g.Ed + "（期望 1）" + (_before ? "  ← BEFORE：fail 是终局，永不再试" : ""));
                Check("S2.3 重试后仍只发一次（不重复发）", g.Ed == 1, "ED=" + g.Ed);
                Check("S2.4 失败那一回合没有把登记闸钉死（真的又试了一次）", t.DeclareCalls >= 2,
                    "DeclareCalls=" + t.DeclareCalls);
            }
            Console.WriteLine("");

            
            Console.WriteLine("[S3] `DeclareBool` 本身返回 false ⇒ 必须拒绝发放");
            {
                var t = new FakeTable().Seed(FirstMegaCore.InvHighway, FirstMegaCore.OnTimeHighway);
                var g = new GameVars(t);
                t.DeclareReturnsTrue = false;
                string a = Settle(t, g, Start, StartEd);
                Check("S3.1 登记失败 ⇒ 不发放", g.Ed == 0, "ED=" + g.Ed + "（期望 0）｜回合=" + a);
                Check("S3.2 真的去试过登记（不是跳过）", t.DeclareCalls >= 1,
                    "DeclareCalls=" + t.DeclareCalls + (_before ? "  ← BEFORE：从不登记" : ""));
            }
            Console.WriteLine("");

            
            Console.WriteLine("[S4] 名字已在活表里 ⇒ 直接放行、且不再调 DeclareBool");
            {
                var t = new FakeTable().Seed(Start, H3);
                var g = new GameVars(t);
                g.LatchTrue = true;          
                bool o1 = Ensure(t, Start);
                bool o2 = Ensure(t, Start);
                string s1 = Settle(t, g, Start, StartEd);
                string s2 = Settle(t, g, Start, StartEd);
                Console.WriteLine("         Ensure×2=" + o1 + "/" + o2 + "｜逐回合：" + s1 + " → " + s2
                    + "｜ED=" + g.Ed + "｜DeclareCalls=" + t.DeclareCalls);
                Check("S4.1 已在活表 ⇒ 判可读", o1 && o2, "o1=" + o1 + " o2=" + o2);
                Check("S4.2 已在活表 ⇒ 一次 DeclareBool 都不调", t.DeclareCalls == 0, "DeclareCalls=" + t.DeclareCalls);
                Check("S4.3 闩已为真 ⇒ 不重复发", g.Ed == 0, "ED=" + g.Ed + "（闩已 true ⇒ 应 0）");
            }
            Console.WriteLine("");

            
            Console.WriteLine("[S5] 引擎未装载（asked=false）：问不到 ≠ 不在 ⇒ 不许把它当登记失败");
            {
                var t = new FakeTable();
                t.EngineLoaded = false;
                bool ok = Ensure(t, Start);
                Check("S5.1 asked=false 时仍按老路登记（≤3.x / 运行库未装载）", ok,
                    "Ensure=" + ok + "｜DeclareCalls=" + t.DeclareCalls);
            }

            Console.WriteLine("");
            Console.WriteLine("───────────────────────────────────────────────");
            Console.WriteLine("checks=" + _checks + " passed=" + _passed + " failed=" + _failed);
            Console.WriteLine(_failed == 0 ? "RESULT: GREEN" : "RESULT: RED");
            return _failed == 0 ? 0 : 1;
        }
    }
}
