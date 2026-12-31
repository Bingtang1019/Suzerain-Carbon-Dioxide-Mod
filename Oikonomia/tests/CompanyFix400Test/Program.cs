












using System;
using System.Collections.Generic;
using Oikonomia;

namespace CompanyFix400Test
{
    internal static class Program
    {
        private const int ExpectedChecks = 52;
        private static int _checks;
        private static int _fails;

        private static void Check(string name, bool ok, string detail = null)
        {
            _checks++;
            if (!ok) _fails++;
            Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(64)
                + (ok ? "" : "  " + (detail ?? "")));
        }

        
        
        

        





        internal sealed class Port400
        {
            internal readonly Dictionary<string, bool> Flags = new Dictionary<string, bool>(StringComparer.Ordinal);
            
            internal Func<string, bool?> Hook;

            internal bool EvalBool(string cond)
            {
                if (Hook != null)
                {
                    bool? r = Hook(cond);
                    if (r.HasValue) return r.Value;
                }
                return Truth(cond);        
            }

            
            internal bool Truth(string cond)
            {
                if (string.IsNullOrEmpty(cond)) return false;
                string[] terms = cond.Split(new[] { "&&" }, StringSplitOptions.None);
                for (int i = 0; i < terms.Length; i++)
                {
                    string t = terms[i].Trim();
                    bool wantTrue = true;
                    int eq = t.IndexOf("==", StringComparison.Ordinal);
                    string name = t;
                    if (eq >= 0)
                    {
                        name = t.Substring(0, eq).Trim();
                        string rhs = t.Substring(eq + 2).Trim();
                        wantTrue = string.Equals(rhs, "true", StringComparison.OrdinalIgnoreCase);
                    }
                    bool v;
                    if (!Flags.TryGetValue(name, out v)) return false;   
                    if (v != wantTrue) return false;
                }
                return true;
            }
        }

        




        private static Func<string, bool?> MakeHook(Port400 port, string h3, string l1)
        {
            return cond =>
            {
                bool hw, rw;
                bool readable = port.Flags.TryGetValue(CompanyFix400Core.VarHighway, out hw)
                                & port.Flags.TryGetValue(CompanyFix400Core.VarRailway, out rw);
                bool answer; string proj, want, got, why;
                CompanyFix400Verdict v = CompanyFix400Core.Decide(
                    cond, true, readable, hw, rw, h3, l1,
                    out answer, out proj, out want, out got, out why);
                if (v == CompanyFix400Verdict.Answered) return answer;
                return null;      
            };
        }

        
        private const string CondSscRailway =
            "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_SordishState == true";
        
        private const string CondSscHighway =
            "BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn02_InT_Corporation_SordishState == true";

        private static int Main()
        {
            try { Console.OutputEncoding = new System.Text.UTF8Encoding(false); } catch { }
            Console.WriteLine("═══ CompanyFix400：4.0.0 读口『按项目自答』+ 归属（bug⑤）═══");
#if BEFORE
            Console.WriteLine("【BEFORE 模式】4.0.0 读口没挂（= 现状：3.x 的读口挂在已不存在的 Lua.IsTrue 上）");
#else
            Console.WriteLine("【AFTER 模式】读口 = CompanyFix400Core.Decide（4.0.0 的 EvalBool/IsTrue 前缀）");
#endif

            SectionA_ReadPort();
            SectionB_Gate();
            SectionC_Attribution();
            SectionD_Sequence050();

            Console.WriteLine();
            Console.WriteLine("summary: checks=" + _checks + " passed=" + (_checks - _fails) + " failed=" + _fails);
            if (_checks != ExpectedChecks)
            {
                _fails++;
                Console.WriteLine("  FAIL  断言总数锁定：期望 " + ExpectedChecks + "，实际 " + _checks);
            }
            Console.WriteLine("RESULT: " + (_fails == 0 ? "PASS" : "FAIL"));
            return _fails == 0 ? 0 : 1;
        }

        
        private static void SectionA_ReadPort()
        {
            Console.WriteLine();
            Console.WriteLine("── A｜读口接管（H-3 选 SSC、L-1 选安德霍尔 ⇒ L-1 的 SSC 条件必须答假）──");

            var port = new Port400();
            port.Flags[CompanyFix400Core.VarHighway] = true;
            port.Flags[CompanyFix400Core.VarRailway] = true;
            port.Flags[CompanyFix400Core.VarSsc] = true;        
            port.Flags[CompanyFix400Core.VarUnderhall] = true;  

#if BEFORE
            port.Hook = null;                                   // ★ 4.0.0 现状：这个口没挂
#else
            port.Hook = MakeHook(port, "SSC", "Underhall");      
#endif

            bool sscRailway = port.EvalBool(CondSscRailway);
            Console.WriteLine("   读口(" + CondSscRailway.Substring(0, 46) + "…) = " + sscRailway
                              + "   ｜ Enable_SSCRailwayIssue 会被写成 " + (sscRailway ? "true ⇒ 弹 SSC 差分 ✗" : "false ✓"));
            Check("A1 L-1 的 SSC 条件答 **假**（bug⑤ 的正解）", sscRailway == false, "实际=" + sscRailway);

            
            bool sscHighway = port.EvalBool(CondSscHighway);
            Check("A2 H-3 的 SSC 条件仍答 **真**（对照，不误伤）", sscHighway == true, "实际=" + sscHighway);

            
            string condUhRailway = "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_UnderhallConstruction == true";
            Check("A3 L-1 的安德霍尔条件答 **真**", port.EvalBool(condUhRailway) == true);

            
            string condOnlyCompany = "BaseGame.Turn02_InT_Corporation_SordishState == true";
            Check("A4 无项目旗的条件原样放行（仍为真）", port.EvalBool(condOnlyCompany) == true);

            
            port.Flags["BaseGame.Economy_Consistent"] = true;
            Check("A5 无关条件（无公司/项目 token）原样放行（仍为真）",
                port.EvalBool("BaseGame.Economy_Consistent == true") == true);
        }

        
        private static void SectionB_Gate()
        {
            Console.WriteLine();
            Console.WriteLine("── B｜门（只在双线都开工时接管；其余一律放行）──");

            bool ans; string p, w, g, why;

            
            var v = CompanyFix400Core.Decide(CondSscRailway, true, true, false, true, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B1 单线（只有 Railway）⇒ 不接管", v == CompanyFix400Verdict.SingleLine, v.ToString());

            v = CompanyFix400Core.Decide(CondSscRailway, true, true, true, false, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B2 单线（只有 Highway）⇒ 不接管", v == CompanyFix400Verdict.SingleLine, v.ToString());

            v = CompanyFix400Core.Decide(CondSscRailway, true, true, false, false, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B3 都没开工 ⇒ 不接管", v == CompanyFix400Verdict.SingleLine, v.ToString());

            v = CompanyFix400Core.Decide(CondSscRailway, true, false, true, true, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B4 两条项目旗读不到 ⇒ 保守放行（读不到≠false）", v == CompanyFix400Verdict.GateUnknown, v.ToString());

            v = CompanyFix400Core.Decide(CondSscRailway, false, true, true, true, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B5 [Company] Enabled=false ⇒ 不接管", v == CompanyFix400Verdict.SwitchOff, v.ToString());

            v = CompanyFix400Core.Decide(null, true, true, true, true, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B6 条件串 null ⇒ 不接管", v == CompanyFix400Verdict.NoCondition, v.ToString());

            v = CompanyFix400Core.Decide(CondSscRailway, true, true, true, true, "SSC", null,
                out ans, out p, out w, out g, out why);
            Check("B7 该项目没记下归属 ⇒ 放行（无归属不介入）", v == CompanyFix400Verdict.PolicyPass, v.ToString());

            v = CompanyFix400Core.Decide(CondSscRailway, true, true, true, true, "SSC", "Underhall",
                out ans, out p, out w, out g, out why);
            Check("B8 双线＋有归属 ⇒ 接管", v == CompanyFix400Verdict.Answered, v.ToString());
            Check("B9 且答案 = 假（L-1 选的是 Underhall）", ans == false, "实际=" + ans);

            
            v = CompanyFix400Core.Decide("BaseGame.Turn02_InT_Corporation_SordishState == false", true, true, true, true,
                "SSC", "Underhall", out ans, out p, out w, out g, out why);
            Check("B10 含 == false 形态 ⇒ 放行", v == CompanyFix400Verdict.PolicyPass, v.ToString());

            v = CompanyFix400Core.Decide("!BaseGame.Turn02_InT_Corporation_SordishState", true, true, true, true,
                "SSC", "Underhall", out ans, out p, out w, out g, out why);
            Check("B11 含 '!' ⇒ 放行", v == CompanyFix400Verdict.PolicyPass, v.ToString());

            v = CompanyFix400Core.Decide(
                "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_SordishState == true"
                + " && BaseGame.Turn02_InT_Corporation_UnderhallConstruction == true",
                true, true, true, true, "SSC", "Underhall", out ans, out p, out w, out g, out why);
            Check("B12 条件里公司旗不是恰好一枚 ⇒ 放行", v == CompanyFix400Verdict.PolicyPass, v.ToString());

            v = CompanyFix400Core.Decide(
                "BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn01_InT_Investment_Railway == true"
                + " && BaseGame.Turn02_InT_Corporation_SordishState == true",
                true, true, true, true, "SSC", "Underhall", out ans, out p, out w, out g, out why);
            Check("B13 条件里两个项目旗都在 ⇒ 放行", v == CompanyFix400Verdict.PolicyPass, v.ToString());
        }

        
        private static void SectionC_Attribution()
        {
            Console.WriteLine();
            Console.WriteLine("── C｜归属（节点→簇 · 公司旗上升沿 · 记下/不记）──");

            
            Check("C1 0F2C ⇒ H-3", CompanyFix400Core.ClusterOfNode("0x0100000100000F2C", null) == "H-3");
            Check("C2 0F6A ⇒ L-1", CompanyFix400Core.ClusterOfNode("0x0100000100000F6A", null) == "L-1");
            Check("C3 C3A3 ⇒ H-3", CompanyFix400Core.ClusterOfNode("0x010000000000C3A3", null) == "H-3");
            Check("C4 BEB7 ⇒ L-1", CompanyFix400Core.ClusterOfNode("0x010000000000BEB7", null) == "L-1");
            Check("C5 未知节点且无父表 ⇒ null（不猜）",
                CompanyFix400Core.ClusterOfNode("0x0100000000000000", null) == null);

            
            Func<string, string> parentOf = id => id == "0x010000000000C396" ? "0x010000000000ADC5" : "0x010000000000ADD5";
            Check("C6 未在节点表但在 InT_HighwayContract(ADC5) 下 ⇒ H-3",
                CompanyFix400Core.ClusterOfNode("0x010000000000C396", parentOf) == "H-3");
            Check("C7 未在节点表但在 InT_RailwayContract(ADD5) 下 ⇒ L-1",
                CompanyFix400Core.ClusterOfNode("0x010000000000BEA4", parentOf) == "L-1");
            Check("C8 父会话不认识 ⇒ null",
                CompanyFix400Core.ClusterOfParent("0x0100000000009999") == null);
            Check("C9 父会话 id 大小写不敏感",
                CompanyFix400Core.ClusterOfParent("0x010000000000adc5") == "H-3");

            
            Check("C10 SSC 上升 ⇒ SSC", CompanyFix400Core.RisingCompany(false, false, false, true, false, false) == "SSC");
            Check("C11 Underhall 上升 ⇒ Underhall",
                CompanyFix400Core.RisingCompany(true, false, false, true, false, true) == "Underhall");
            Check("C12 没变 ⇒ null", CompanyFix400Core.RisingCompany(true, true, false, true, true, false) == null);
            Check("C13 两枚同时上升 ⇒ null（判不出 ⇒ 不记）",
                CompanyFix400Core.RisingCompany(false, false, false, true, true, false) == null);
            Check("C14 旗保持真（不重复记）⇒ null",
                CompanyFix400Core.RisingCompany(true, false, false, true, false, false) == null);

            
            string h3 = "SSC", l1 = null, why;
            bool ok = CompanyFix400Core.TryAttribute(ref h3, ref l1, "L-1", "Underhall", out why);
            Check("C15 簇 L-1 + Underhall ⇒ 记到 L-1", ok && l1 == "Underhall");
            ok = CompanyFix400Core.TryAttribute(ref h3, ref l1, "H-3", "SSC", out why);
            Check("C16 簇 H-3 + SSC ⇒ 记到 H-3（H-3 不被 L-1 覆盖）", ok && h3 == "SSC" && l1 == "Underhall");
            ok = CompanyFix400Core.TryAttribute(ref h3, ref l1, null, "SSC", out why);
            Check("C17 没戳 ⇒ 不记", !ok);
            ok = CompanyFix400Core.TryAttribute(ref h3, ref l1, "H-3", null, out why);
            Check("C18 公司判不出 ⇒ 不记", !ok);

            
            bool val;
            Check("C19 ParseFlag(\"true\")", CompanyFix400Core.TryParseFlag("true", out val) && val);
            Check("C20 ParseFlag(\"false\")", CompanyFix400Core.TryParseFlag("false", out val) && !val);
            Check("C21 ParseFlag(\"\") 失败（读不到 ≠ false）", !CompanyFix400Core.TryParseFlag("", out val));
            Check("C22 ParseFlag(\"1\") 失败（不是布尔文本）", !CompanyFix400Core.TryParseFlag("1", out val));
        }

        
        private static void SectionD_Sequence050()
        {
            Console.WriteLine();
            Console.WriteLine("── D｜整局序列（H-3 选 SSC → L-1 选安德霍尔 → L-1 的 SSC 条件）──");

            var port = new Port400();
            port.Flags[CompanyFix400Core.VarHighway] = true;
            port.Flags[CompanyFix400Core.VarRailway] = true;

            string h3 = null, l1 = null;
            string stamp = null;
            bool pSsc = false, pTau = false, pUh = false;

            
            stamp = CompanyFix400Core.ClusterOfNode("0x0100000100000F2C", null);
            Check("D1 打戳 ⇒ H-3", stamp == "H-3");

            
            bool cSsc = true, cTau = false, cUh = false;
            port.Flags[CompanyFix400Core.VarSsc] = cSsc;          
            string rising = CompanyFix400Core.RisingCompany(pSsc, pTau, pUh, cSsc, cTau, cUh);
            pSsc = cSsc; pTau = cTau; pUh = cUh;
            Check("D2 上升沿 = SSC", rising == "SSC");
            string why;
            bool rec = CompanyFix400Core.TryAttribute(ref h3, ref l1, stamp, rising, out why);
            Check("D3 记下 H-3 = SSC", rec && h3 == "SSC");
            if (rec) stamp = null;      

            
            stamp = CompanyFix400Core.ClusterOfNode("0x010000000000BEB7", null);
            Check("D4 打戳 ⇒ L-1", stamp == "L-1");

            
            cSsc = true; cTau = false; cUh = true;
            port.Flags[CompanyFix400Core.VarUnderhall] = true;    
            rising = CompanyFix400Core.RisingCompany(pSsc, pTau, pUh, cSsc, cTau, cUh);
            pSsc = cSsc; pTau = cTau; pUh = cUh;
            Check("D5 上升沿 = Underhall", rising == "Underhall");
            rec = CompanyFix400Core.TryAttribute(ref h3, ref l1, stamp, rising, out why);
            Check("D6 记下 L-1 = Underhall（H-3 仍是 SSC）", rec && l1 == "Underhall" && h3 == "SSC");
            if (rec) stamp = null;

            
#if BEFORE
            port.Hook = null;
#else
            port.Hook = MakeHook(port, h3, l1);
#endif

            bool sscRailway = port.EvalBool(CondSscRailway);
            Console.WriteLine("   " + (sscRailway
                ? "BEFORE（读口没挂）: 该条件答 true ⇒ Enable_SSCRailwayIssue=true ⇒ L-1 弹 SSC 差分（人类的 bug⑤）"
                : "AFTER（读口已挂）: 该条件答 false ⇒ Enable_SSCRailwayIssue 不写真 ⇒ L-1 不再弹 SSC 差分"));
            Check("D7 L-1 的 SSC 条件答 **假**", sscRailway == false, "实际=" + sscRailway);
            Check("D8 H-3 的 SSC 条件仍答 **真**（不误伤）", port.EvalBool(CondSscHighway) == true);

            
            var port2 = new Port400();
            port2.Flags[CompanyFix400Core.VarHighway] = true;
            port2.Flags[CompanyFix400Core.VarRailway] = true;
            port2.Flags[CompanyFix400Core.VarSsc] = true;
            port2.Flags[CompanyFix400Core.VarUnderhall] = true;
            port2.Hook = MakeHook(port2, "Underhall", "SSC");
            Check("D9 反向配法：H-3 的 SSC 条件答 假", port2.EvalBool(CondSscHighway) == false);
            Check("D10 反向配法：L-1 的 SSC 条件答 真", port2.EvalBool(CondSscRailway) == true);
            Check("D11 反向配法：H-3 的安德霍尔条件答 真",
                port2.EvalBool("BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn02_InT_Corporation_UnderhallConstruction == true") == true);

            
            var port3 = new Port400();
            port3.Flags[CompanyFix400Core.VarHighway] = false;
            port3.Flags[CompanyFix400Core.VarRailway] = true;
            port3.Flags[CompanyFix400Core.VarSsc] = true;
            port3.Hook = MakeHook(port3, null, "Underhall");
            Check("D12 单线时读口不接管（原版行为不变）", port3.EvalBool(CondSscRailway) == true);
        }
    }
}
