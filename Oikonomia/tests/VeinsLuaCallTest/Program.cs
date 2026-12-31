using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Logging;
using Oikonomia;

namespace VeinsLuaCallTest
{
    



























    internal static class Program
    {
        private static ManualLogSource _log;
        private static readonly List<string> _refl = new List<string>();
        private static int _pass, _fail;
        private static readonly StringBuilder Rep = new StringBuilder();

        private static int Main()
        {
            try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
            _log = new ManualLogSource();
            Reflect.Log = s => _refl.Add(s ?? "");
            ArticyVars.Init(typeof(ArticyVars).Assembly, _log);
            OiLua.Init(_log);

            ScenarioA_CallShape();
            ScenarioB_EarlyWindow();
            ScenarioC_AfterReady();

            Console.WriteLine(Rep.ToString());
            Console.WriteLine("CHECKS total=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
            Console.WriteLine("VERDICT " + (_fail == 0 ? "GREEN" : "RED"));
            return _fail == 0 ? 0 : 1;
        }

        
        
        
        private static void ScenarioA_CallShape()
        {
            Section("A ① 调用形状（引擎就绪）");

            
            FakeEngine.ResetReady();
            ClearLogs();
            bool ran = OiLua.RunInstant("BaseGame.Sordland_HUDStat_PersonalWealth_Max = 200;");
            int? wealth = null;
            VariableValue vv;
            if (VeinsRuntimeManager.Variables.TryGetValue("BaseGame.Sordland_HUDStat_PersonalWealth_Max", out vv)
                && vv != null && vv.Value is int iv) wealth = iv;

            Check("A1 写入口跑通（ran=True）且值落地：PersonalWealth_Max = 200（真机 :4287 同一通道）",
                ran && wealth == 200, "ran=" + ran + " 回读=" + (wealth.HasValue ? wealth.Value.ToString() : "null"));

            int pad = CountContains("arg padding");
            Check("A2 ★ 日志里**没有** `arg padding … padding missing with null`（16 次刷屏的源头）",
                pad == 0, "arg padding 行数=" + pad + "｜" + LastContains("arg padding"));

            Check("A3 ★ 实际调用形状 = RunInstant(instruction, null)（第 2 参 = 声明默认值 null，不是瞎塞的）",
                VeinsLuaHelper.RunInstantCalls == 1
                && VeinsLuaHelper.Shapes.Count == 1
                && VeinsLuaHelper.Shapes[0] == "RunInstant|instr=BaseGame.Sordland_HUDStat_PersonalWealth_Max = 200;|source=(null)",
                "calls=" + VeinsLuaHelper.RunInstantCalls + " shape=" + (VeinsLuaHelper.Shapes.Count > 0 ? VeinsLuaHelper.Shapes[0] : "(无)"));

            
            ClearLogs();
            object r; string why;
            bool okRun = Reflect.TryInvokeStatic(typeof(VeinsLuaHelper), "Run",
                new object[] { "BaseGame.Sordland_HUDStat_PersonalWealth_Max = 15;" }, out r, out why);
            Check("A4 ★ 另一条腿 Run(String, IEntity) 也给 1 参 ⇒ 不告警、照常成功（覆盖第二个调用形状）",
                okRun && CountContains("arg padding") == 0,
                "ok=" + okRun + " why=" + why + "｜" + LastContains("arg padding"));

            
            ClearLogs();
            bool ok2 = Reflect.TryInvokeStatic(typeof(VeinsLuaHelper), "TwoNoDefault",
                new object[] { "x" }, out r, out why);
            Check("A5 反向对照：无默认值的形参被省略 ⇒ 仍然告警（不能把真不匹配吞成静默）",
                ok2 && CountContains("arg padding") == 1,
                "ok=" + ok2 + " warning行数=" + CountContains("arg padding") + "｜" + LastContains("arg padding"));
        }

        
        
        
        private static void ScenarioB_EarlyWindow()
        {
            Section("B ② 早窗口（VeinsRuntimeManager.Lua == null，日志 :408/:693）");

            FakeEngine.ResetNotReady();
            ClearLogs();

            
            bool ran = OiLua.RunInstant("BaseGame.Sordland_HUDStat_PersonalWealth_Max = 200;");
            Check("B1 ★ 未就绪 ⇒ **不调** VeinsLuaHelper.RunInstant（0 次），返回 false（不是 NRE）",
                !ran && VeinsLuaHelper.RunInstantCalls == 0,
                "ran=" + ran + " RunInstant 调用=" + VeinsLuaHelper.RunInstantCalls
                + "｜NRE行=" + CountContains("NullReferenceException"));

            
            string how;
            Tri hi = OiLua.Eval("BaseGame.Economy >= 4 && BaseGame.GovBudget == false", out how);
            Check("B2 ★ 未就绪 ⇒ 求值口不调 IsTrue（0 次），结果仍是 **Unknown**（不是 False）",
                hi == Tri.Unknown && VeinsLuaHelper.IsTrueCalls == 0,
                "结果=" + hi + " IsTrue 调用=" + VeinsLuaHelper.IsTrueCalls + " how=" + Shorten(how));

            
            bool vb; string howB;
            bool got = ArticyVars.TryReadBool("BaseGame.Decision_Turn06_Megaproject_Benfi", out vb, out howB);
            Check("B3 ★ 未就绪 ⇒ 读旗口不调 IsTrue（0 次），返回「读不到」而不是「读到 false」",
                !got && VeinsLuaHelper.IsTrueCalls == 0,
                "got=" + got + " value=" + vb + " IsTrue 调用=" + VeinsLuaHelper.IsTrueCalls + " how=" + Shorten(howB));

            string raw, kind, howS;
            ArticyVars.Presence pres;
            bool gotS = ArticyVars.TryReadScalar("BaseGame.Economy", out raw, out kind, out pres, out howS);
            Check("B4 ★ 未就绪 ⇒ 标量读口不调 GetVariable（0 次），presence 仍是 Unknown（不是 Absent）",
                !gotS && pres == ArticyVars.Presence.Unknown && VeinsLuaHelper.GetVariableCalls == 0,
                "got=" + gotS + " presence=" + pres + " GetVariable 调用=" + VeinsLuaHelper.GetVariableCalls);

            
            int nre = CountContains("NullReferenceException") + CountContains("Object reference not set");
            Check("B5 ★ 全场景 0 条 NRE 文案（原本 32 次 NRE × 每条 3 行 IL2CPP 栈）",
                nre == 0, "NRE 行数=" + nre + "｜" + LastContains("Object reference not set")
                + LastContains("NullReferenceException"));

            
            string howNb;
            bool vb9; string howB9;
            OiLua.Eval("BaseGame.Economy >= 4 && BaseGame.GovBudget == false", out howNb);
            ArticyVars.TryReadBool("BaseGame.Decision_Turn06_Megaproject_Benfi", out vb9, out howB9);
            Check("B7 ★ 未就绪的原因写进 how（「未就绪」≠「调用失败」）：求值口与读旗口各一条",
                howNb != null && howNb.IndexOf("未就绪", StringComparison.Ordinal) >= 0
                && howB9 != null && howB9.IndexOf("未就绪", StringComparison.Ordinal) >= 0,
                "Eval.how=" + Shorten(howNb) + " ｜ TryReadBool.how=" + Shorten(howB9));

            
            VeinsLuaHelper.ClearCounters();
            for (int i = 0; i < 3; i++)
            {
                OiLua.Eval("BaseGame.Economy >= 4 && BaseGame.GovBudget == false", out how);
                ArticyVars.TryReadBool("BaseGame.Decision_Turn06_Megaproject_Benfi", out vb, out howB);
            }
            Check("B6 反复读 6 次：原生通道 0 次调用（未就绪期间不进异常路径）",
                VeinsLuaHelper.IsTrueCalls == 0 && VeinsLuaHelper.GetVariableCalls == 0,
                "IsTrue=" + VeinsLuaHelper.IsTrueCalls + " GetVariable=" + VeinsLuaHelper.GetVariableCalls);
        }

        
        
        
        private static void ScenarioC_AfterReady()
        {
            Section("C 就绪之后（不回归：日志 :3583 起的 `本地求值接管` / :4287 `财富已发=True`）");

            FakeEngine.ResetReady();
            ClearLogs();
            string how;

            Tri t1 = OiLua.Eval("BaseGame.Economy >= 4", out how);
            Check("C1 简单比较仍走**本地求值**（不经 Lua 引擎，IsTrue 0 次）且值正确：3 >= 4 ⇒ False",
                t1 == Tri.False && VeinsLuaHelper.IsTrueCalls == 0,
                "结果=" + t1 + " IsTrue 调用=" + VeinsLuaHelper.IsTrueCalls + " how=" + Shorten(how));

            FakeEngine.SetGameVar("BaseGame.Flag", true);
            FakeEngine.SetGameVar("BaseGame.Flag2", true);
            Tri t2 = OiLua.Eval("BaseGame.Flag == true && BaseGame.Flag2 == true", out how);
            Check("C2 ★ 复合形态仍走原生 IsTrue（通道没被冻住）且读到 True",
                t2 == Tri.True && VeinsLuaHelper.IsTrueCalls >= 1,
                "结果=" + t2 + " IsTrue 调用=" + VeinsLuaHelper.IsTrueCalls + " how=" + Shorten(how));

            FakeEngine.SetGameVar("BaseGame.Flag", false);
            Tri t3 = OiLua.Eval("BaseGame.Flag == true", out how);
            bool vb; string howB;
            bool got = ArticyVars.TryReadBool("BaseGame.Flag", out vb, out howB);
            Check("C3 ★ 「读到了 false」仍然与「读不到」分开：Eval=False（不是 Unknown）/ TryReadBool=true+false",
                t3 == Tri.False && got && vb == false,
                "Eval=" + t3 + " TryReadBool=" + got + " value=" + vb);

            bool vb2; string howB2;
            bool got2 = ArticyVars.TryReadBool("BaseGame.NoSuchFlag_XYZ", out vb2, out howB2);
            Check("C4 表已装载 + 键确实不存在 ⇒ 确定的 false（不是未知）—— 新战役播种靠这条",
                got2 && vb2 == false, "got=" + got2 + " value=" + vb2 + " how=" + Shorten(howB2));

            bool ran = OiLua.RunInstant("BaseGame.Flag2 = false;");
            bool? back = FakeEngine.ReadBool("BaseGame.Flag2");
            Check("C5 写入通道就绪时照常生效：Flag2 = false",
                ran && back == false, "ran=" + ran + " 回读=" + (back.HasValue ? back.Value.ToString() : "null"));
        }

        
        private static void ClearLogs() { _log.Lines.Clear(); _refl.Clear(); }

        private static int CountContains(string needle)
        {
            int n = 0;
            for (int i = 0; i < _log.Lines.Count; i++) if (_log.Lines[i].IndexOf(needle, StringComparison.Ordinal) >= 0) n++;
            for (int i = 0; i < _refl.Count; i++) if (_refl[i].IndexOf(needle, StringComparison.Ordinal) >= 0) n++;
            return n;
        }

        private static string LastContains(string needle)
        {
            for (int i = _log.Lines.Count - 1; i >= 0; i--)
                if (_log.Lines[i].IndexOf(needle, StringComparison.Ordinal) >= 0) return Shorten(_log.Lines[i]);
            for (int i = _refl.Count - 1; i >= 0; i--)
                if (_refl[i].IndexOf(needle, StringComparison.Ordinal) >= 0) return Shorten(_refl[i]);
            return "";
        }

        private static string Shorten(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\n", " ").Replace("\r", " ");
            return s.Length <= 160 ? s : s.Substring(0, 160) + "…";
        }

        private static void Section(string s)
        {
            Rep.AppendLine();
            Rep.AppendLine("── " + s + " ──");
        }

        private static void Check(string name, bool ok, string detail)
        {
            if (ok) _pass++; else _fail++;
            string line = (ok ? "  [PASS] " : "  [FAIL] ") + name + (string.IsNullOrEmpty(detail) ? "" : "  ⟵ " + detail);
            Rep.AppendLine(line);
            Console.WriteLine(line);
        }
    }
}
