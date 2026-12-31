using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;

namespace Oikonomia
{
    







    internal static class OiLua
    {
        private const BindingFlags SF = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static ManualLogSource _log;
        private static Type _luaType;
        private static int _errLogged;
        private static bool _probed;

        internal static void Init(ManualLogSource log) { _log = log; }

        
        internal static void Invalidate() { _luaType = null; _probed = false; }

        









        private static bool Ready()
        {
            if (_probed) return _luaType != null;
            _probed = true;
            try
            {
                var t = ArticyVars.HelperType();
                if (t == null)
                {
                    if (_errLogged++ < 5)
                        Warn("[OI][decree21313][lua] ✘ 解析失败：VeinsLuaHelper / ArticyLuaHelper 都不在"
                             + " ⇒ 本特性的 Lua 求值与指令执行全部失效（会静默返回 false）");
                    return false;
                }
                if (Reflect.FindMethod(t, "IsTrue") == null || Reflect.FindMethod(t, "RunInstant") == null)
                {
                    Warn("[OI][decree21313][lua] ✘ " + t.Name + " 上缺 IsTrue 或 RunInstant"
                         + "（IsTrue=" + (Reflect.FindMethod(t, "IsTrue") != null)
                         + " RunInstant=" + (Reflect.FindMethod(t, "RunInstant") != null) + "）");
                    return false;
                }
                _luaType = t;
                Info("[OI][decree21313][lua] Lua 助手 = " + t.Name + "（RunInstant 实参个数="
                     + Reflect.FindMethod(t, "RunInstant").GetParameters().Length + "）");
            }
            catch (Exception e)
            {
                if (_errLogged++ < 5)
                    Warn("[OI][decree21313][lua] 解析异常：" + e.GetType().Name + ": " + e.Message);
            }
            return _luaType != null;
        }

        









        internal static bool IsTrue(string expr)
        {
            string how;
            return Eval(expr, out how) == Tri.True;
        }

        































        internal static Tri Eval(string expr, out string how)
        {
            how = null;
            if (string.IsNullOrEmpty(expr)) { how = L10n.T("表达式为空", "expression is empty"); return Tri.Unknown; }
            if (!Ready())
            {
                how = L10n.T("Lua 助手不可用（", "Lua helper unavailable (") + (_luaType == null
                    ? L10n.T("VeinsLuaHelper / ArticyLuaHelper 都解析不到", "neither VeinsLuaHelper nor ArticyLuaHelper can be resolved")
                    : _luaType.Name + L10n.T(" 上缺 IsTrue 或 RunInstant", " is missing IsTrue or RunInstant")) + "）";
                return Tri.Unknown;
            }

            try
            {
                string shape = LuaExpr.Shape(expr);
                var st = ShapeOf(shape);
                st.Attempts++;
                string why = null;

                
                
                
                
                
                
                bool localRes;
                string localHow;
                if (TryLocalEval(expr, out localRes, out localHow))
                {
                    if (!st.LocalOk)
                    {
                        st.LocalOk = true;
                        Info("[OI][decree21313][lua] 本地求值接管形态 shape=" + shape
                             + "（首例 expr=" + Brief(expr) + " ⇒ " + localRes + "）" + localHow);
                    }
                    how = L10n.T("本地求值", "local evaluation") + localHow;
                    return localRes ? Tri.True : Tri.False;
                }
                why = Append(why, localHow);

                
                
                
                
                
                
                
                
                object r; string whyN;
                if (ArticyVars.TryInvokeLua("IsTrue", new object[] { expr }, out r, out whyN))
                {
                    st.NativeOk = true;
                    if (r is bool b)
                    {
                        how = L10n.T("原生 ", "native ") + _luaType.Name + ".IsTrue";
                        return b ? Tri.True : Tri.False;
                    }
                    why = Append(why, L10n.T("原生 IsTrue 返回非布尔 ", "native IsTrue returned a non-boolean ") + (r == null ? "(null)" : r.GetType().Name));
                }
                else
                {
                    st.NativeFails++;
                    why = Append(why, L10n.T("原生 IsTrue 失败：", "native IsTrue failed: ") + whyN);
                    if (st.NativeFails == 1)
                        Warn("[OI][decree21313][lua] ⚠ 原生 IsTrue 在形态 shape=" + shape
                             + " 上失败（首例 expr=" + Brief(expr) + "）why=" + Brief(whyN)
                             + " ⇒ 该形态本地也求不了，只能报「未知」；"
                             + "本条每形态只打一次，不再按表达式刷屏");
                }

                
                how = why;
                if (st.UnknownLogged++ == 0)
                    Warn("[OI][decree21313][lua] ✘ 求值结果 = **未知**（不是 false！）shape=" + shape
                         + " 首例 expr=" + Brief(expr) + " ⇒ " + Brief(why)
                         + "；调用方必须自己决定怎么办，不得把它当成 false。本条每形态只打一次");
                return Tri.Unknown;
            }
            catch (Exception e)
            {
                how = L10n.T("求值异常 ", "evaluation exception ") + e.GetType().Name + ": " + e.Message;
                return Tri.Unknown;
            }
        }

        









        private static bool TryLocalEval(string expr, out bool result, out string how)
        {
            result = false;
            how = null;
            if (string.IsNullOrEmpty(expr)) { how = L10n.T("：表达式为空", ": expression is empty"); return false; }
            try
            {
                string v, lit;
                LuaExpr.Op op;
                if (LuaExpr.TryParse(expr, out v, out op, out lit))
                {
                    string raw, kind, howRead;
                    ArticyVars.Presence pres;
                    if (!ArticyVars.TryReadScalar(v, out raw, out kind, out pres, out howRead))
                    {
                        
                        how = L10n.T("：读不到左值 ", ": left-hand value unreadable ") + v + L10n.T("（存在性=", " (presence=") + pres + "）—— " + howRead;
                        return false;
                    }
                    if (!LuaExpr.TryCompare(raw, op, lit, out result))
                    {
                        how = L10n.T("：左值 ", ": left-hand value ") + v + L10n.T(" 读到 kind=", " read kind=") + kind + L10n.T(" 值=\"", " value=\"") + Brief(raw)
                              + L10n.T("\"，与字面量 ", "\", and literal ") + lit + L10n.T(" 类型不兼容（不猜）", " has an incompatible type (no guessing)");
                        return false;
                    }
                    how = "（" + v + "=" + Brief(raw) + " " + LuaExpr.OpText(op) + " " + lit
                          + "，via " + howRead + "）";
                    return true;
                }

                string bare = expr.Trim();
                if (LuaExpr.IsIdentifier(bare))
                {
                    string raw, kind, howRead;
                    ArticyVars.Presence pres;
                    if (!ArticyVars.TryReadScalar(bare, out raw, out kind, out pres, out howRead))
                    {
                        
                        
                        
                        if (pres == ArticyVars.Presence.Absent)
                        {
                            result = false;
                            how = L10n.T("（裸名 ", "(bare name ") + bare + L10n.T(" **确实不存在** ⇒ nil ⇒ 读作 false）", " genuinely absent => nil => read as false)");
                            return true;
                        }
                        how = L10n.T("：读不到 ", ": cannot read ") + bare + L10n.T("（存在性=", " (presence=") + pres + "）—— " + howRead;
                        return false;
                    }
                    if (!string.Equals(kind, ArticyVars.KindBoolean, StringComparison.Ordinal))
                    {
                        
                        how = L10n.T("：裸名 ", ": bare name ") + bare + L10n.T(" 读到 kind=", " read kind=") + kind + L10n.T(" 值=\"", " value=\"") + Brief(raw)
                              + L10n.T("\"，不是布尔 ⇒ 裸名求值只认布尔（不猜 Lua 真值语义）", "\", not a boolean ⇒ bare-name evaluation accepts only booleans (no guessing Lua truthiness)");
                        return false;
                    }
                    result = string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase);
                    how = L10n.T("（裸名 ", "(bare name ") + bare + "=" + Brief(raw) + "，via " + howRead + "）";
                    return true;
                }

                how = L10n.T("：形态既不是「变量 运算符 字面量」也不是裸名 ⇒ 本地求值不支持", ": shape is neither \"variable operator literal\" nor a bare name => local evaluation not supported")
                      + L10n.T("（含 &&、||、括号 的复合式一律不解析、不猜）", " (compound expressions containing &&, || or parentheses are never parsed or guessed)");
                return false;
            }
            catch (Exception e)
            {
                how = L10n.T("：本地求值异常 ", ": local evaluation exception ") + e.GetType().Name + ": " + e.Message;
                return false;
            }
        }

        
        private sealed class ShapeState
        {
            
            public bool NativeOk;
            
            public int Attempts;
            
            public int NativeFails;
            
            public bool LocalOk;
            
            public int UnknownLogged;
        }

        private static readonly Dictionary<string, ShapeState> _shapes =
            new Dictionary<string, ShapeState>(StringComparer.Ordinal);

        private static ShapeState ShapeOf(string shape)
        {
            ShapeState st;
            if (_shapes.TryGetValue(shape, out st)) return st;
            st = new ShapeState();
            _shapes[shape] = st;
            return st;
        }

        private static string Append(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return b;
            if (string.IsNullOrEmpty(b)) return a;
            return a + "；" + b;
        }

        
        internal static bool RunInstant(string lua)
        {
            if (string.IsNullOrEmpty(lua)) return false;
            if (!Ready()) return false;

            
            
            
            
            
            
            
            
            if (!ArticyVars.AuditLuaWrite(lua, "OiLua.RunInstant")) return false;

            try
            {
                
                
                
                
                
                
                
                
                
                object r; string why;
                if (ArticyVars.TryInvokeLua("RunInstant", new object[] { lua }, out r, out why))
                    return true;
                Warn("[OI][decree21313][lua] RunInstant 未成 lua=" + Brief(lua) + " why=" + Brief(why));
                return false;
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][lua] RunInstant 异常 lua=" + Brief(lua) + " err=" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        internal static string Brief(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= 200 ? s : s.Substring(0, 200) + "…";
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
    }

    


























    internal static class FarmingMode
    {
        
        internal const string SelfSuff = "BaseGame.Situation_Economy_SelfSufficiencyAgriculture";

        
        internal const string Diverse = "BaseGame.Situation_Economy_DiverseAgriculture";

        

        internal const string SeedLatch = "BaseGame.OI_AgriModeSeeded";

        internal enum Mode
        {
            
            SelfSufficiency,
            
            Diversified
        }

        private static ManualLogSource _log;
        internal static void Init(ManualLogSource log) { _log = log; }

        
        internal static void Declare()
        {
            ArticyVars.DeclareBool(SelfSuff);
            ArticyVars.DeclareBool(Diverse);
            ArticyVars.DeclareBool(SeedLatch);
        }

        





        internal static bool Holds(out bool selfSuff, out bool diversified)
        {
            Tri self, div;
            bool decided = Holds3(out self, out div);
            selfSuff = self == Tri.True;
            diversified = div == Tri.True;
            return decided && selfSuff != diversified;   
        }

        






        internal static bool Holds3(out Tri selfSuff, out Tri diversified)
        {
            string how1, how2;
            selfSuff = OiLua.Eval(SelfSuff, out how1);
            diversified = OiLua.Eval(Diverse, out how2);
            return selfSuff != Tri.Unknown && diversified != Tri.Unknown;
        }

        



        internal static bool SetMode(Mode mode, string why)
        {
            try
            {
                Declare();
                bool toDiverse = mode == Mode.Diversified;
                
                string lua = Diverse + " = " + (toDiverse ? "true" : "false") + "; "
                           + SelfSuff + " = " + (toDiverse ? "false" : "true") + ";";
                bool ran = OiLua.RunInstant(lua);
                
                int fellBack = EnsureLanded(new string[] { Diverse, SelfSuff },
                                            new bool[] { toDiverse, !toDiverse });

                Tri self, div;
                bool decided = Holds3(out self, out div);
                bool ok = decided && self != div;
                string verdict = !decided ? L10n.T("**未知（读不到，不是 VIOLATED）**", "unknown (unreadable, not VIOLATED)") : (ok ? "OK" : "VIOLATED");
                Log(ok ? "info" : "warn",
                    L10n.T("[OI][decree21313][farm] 转移 → ", "[OI][decree21313][farm] transition -> ") + (toDiverse ? L10n.T("多样化农业", "Diversified Agriculture") : L10n.T("自给导向农业", "Self-Sufficiency Agriculture"))
                    + "（" + why + "）ran=" + ran
                    + L10n.T(" 补写=", " fallback-writes=") + fellBack
                    + L10n.T(" readback: 自给=", " readback: self-sufficiency=") + LuaExpr.Text(self) + L10n.T(" 多样=", " diversified=") + LuaExpr.Text(div)
                    + L10n.T(" 不变量=", " invariant=") + verdict);
                return ok;
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][farm] SetMode 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        







        internal static void Seed(string why)
        {
            try
            {
                Declare();

                
                
                
                string howLatch;
                Tri latch = OiLua.Eval(SeedLatch, out howLatch);
                if (latch == Tri.True)
                {
                    Log("info", L10n.T("[OI][decree21313][farm] 播种闩=真 ⇒ 本局已播种，跳过（", "[OI][decree21313][farm] seed latch=true => already seeded this run, skipping (") + why + "）");
                    return;
                }
                if (latch == Tri.Unknown)
                {
                    Warn("[OI][decree21313][farm] ⚠ 播种闩读不到 = **未知**（不是 false）⇒ **本次不播种**"
                         + "（以免把已转移到「多样化」的局拨回「自给」；下次读档/回合末再试）：" + howLatch);
                    return;
                }

                string lua = Diverse + " = false; "
                           + SelfSuff + " = true; "
                           + SeedLatch + " = true;";
                bool ran = OiLua.RunInstant(lua);
                
                int fellBack = EnsureLanded(new string[] { Diverse, SelfSuff, SeedLatch },
                                            new bool[] { false, true, true });

                Tri self, div;
                bool decided = Holds3(out self, out div);
                bool ok = decided && self != div;
                string latchText;
                string howLatch2;
                latchText = LuaExpr.Text(OiLua.Eval(SeedLatch, out howLatch2));
                Log(ok ? "info" : "warn",
                    L10n.T("[OI][decree21313][farm] 首次播种（", "[OI][decree21313][farm] first seeding (") + why + L10n.T("）初始 = 自给导向农业", ") initial = Self-Sufficiency Agriculture")
                    + " ran=" + ran + L10n.T(" readback: 自给=", " readback: self-sufficiency=") + LuaExpr.Text(self) + L10n.T(" 多样=", " diversified=") + LuaExpr.Text(div)
                    + L10n.T(" 闩=", " latch=") + latchText + L10n.T(" 补写=", " fallback-writes=") + fellBack
                    + L10n.T(" 不变量=", " invariant=") + (!decided ? L10n.T("**未知（读不到）**", "unknown (unreadable)") : (ok ? "OK" : "VIOLATED")));
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][farm] Seed 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        













        private static int EnsureLanded(string[] names, bool[] values)
        {
            int fellBack = 0;
            try
            {
                if (names == null || values == null) return 0;
                int n = Math.Min(names.Length, values.Length);
                for (int i = 0; i < n; i++)
                {
                    
                    
                    
                    string raw, kind, how;
                    ArticyVars.Presence pres;
                    bool readable = ArticyVars.TryReadScalar(names[i], out raw, out kind, out pres, out how);
                    if (readable && pres == ArticyVars.Presence.Present
                        && string.Equals(kind, ArticyVars.KindBoolean, StringComparison.Ordinal)
                        && string.Equals(raw, values[i] ? "true" : "false", StringComparison.OrdinalIgnoreCase))
                        continue;                                   
                    if (ArticyVars.SetBoolVerified(names[i], values[i])) fellBack++;
                    else Warn("[OI][decree21313][farm] ⚠ 补写也失败 name=" + names[i]
                              + " want=" + (values[i] ? "true" : "false") + " ⇒ 这个旗仍是「读不回」状态");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][farm] EnsureLanded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
            return fellBack;
        }

        





        internal static void EnsureInvariant(string why)
        {
            try
            {
                Declare();

                
                string howLatch;
                Tri latch = OiLua.Eval(SeedLatch, out howLatch);
                if (latch == Tri.Unknown)
                {
                    Warn("[OI][decree21313][farm] ⚠ 播种闩读不到 = **未知**（不是 false）⇒ 本次**既不播种、"
                         + "也不做不变量修复**（以免盲写把已转移到「多样化」的局拨回「自给」）：" + howLatch);
                    return;
                }
                if (latch == Tri.False) { Seed(why); return; }

                Tri self, div;
                if (!Holds3(out self, out div))
                {
                    
                    Warn("[OI][decree21313][farm] ⚠ 农业两态至少一侧读不到（自给=" + LuaExpr.Text(self)
                         + " 多样=" + LuaExpr.Text(div) + "）⇒ **不判定**不变量是否被破坏，本次不修复");
                    return;
                }
                if (self != div) return;   

                bool toDiverse = div == Tri.True;   
                Warn("[OI][decree21313][farm] ★ 不变量被破坏（自给=" + LuaExpr.Text(self)
                    + " 多样=" + LuaExpr.Text(div)
                    + "，来源=" + why + "）⇒ 修复到「" + (toDiverse ? "多样化农业" : "自给导向农业") + "」");
                SetMode(toDiverse ? Mode.Diversified : Mode.SelfSufficiency, L10n.T("不变量修复:", "invariant repair:") + why);
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][farm] EnsureInvariant 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        private static void Log(string level, string s)
        {
            try
            {
                if (_log == null) return;
                if (level == "warn") _log.LogWarning(s); else _log.LogInfo(s);
            }
            catch { }
        }

        private static void Warn(string s) { Log("warn", s); }
    }
}
