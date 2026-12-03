using System;
using System.Reflection;
using BepInEx.Logging;

namespace Oikonomia
{
    







    internal static class OiLua
    {
        private const BindingFlags SF = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static ManualLogSource _log;
        private static MethodInfo _isTrue;
        private static MethodInfo _runInstant;
        private static int _errLogged;

        internal static void Init(ManualLogSource log) { _log = log; }

        
        internal static void Invalidate() { _isTrue = null; _runInstant = null; }

        private static bool Ready()
        {
            if (_isTrue != null && _runInstant != null) return true;
            try
            {
                var t = ArticyVars.ResolveType("ArticyLuaHelper");
                if (t == null) return false;
                _isTrue = t.GetMethod("IsTrue", SF, null, new[] { typeof(string) }, null);
                _runInstant = t.GetMethod("RunInstant", SF, null, new[] { typeof(string) }, null);
            }
            catch (Exception e)
            {
                if (_errLogged++ < 5)
                    Warn("[OI][decree21313][lua] 解析 ArticyLuaHelper 失败：" + e.GetType().Name + ": " + e.Message);
            }
            return _isTrue != null && _runInstant != null;
        }

        

        internal static bool IsTrue(string expr)
        {
            if (string.IsNullOrEmpty(expr)) return false;
            if (!Ready()) return false;
            try
            {
                var r = _isTrue.Invoke(null, new object[] { expr });
                return r is bool b && b;
            }
            catch (Exception e)
            {
                if (_errLogged++ < 20)
                    Warn("[OI][decree21313][lua] IsTrue 异常 expr=" + expr + " err=" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        
        internal static bool RunInstant(string lua)
        {
            if (string.IsNullOrEmpty(lua)) return false;
            if (!Ready()) return false;
            try
            {
                _runInstant.Invoke(null, new object[] { lua });
                return true;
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
            selfSuff = OiLua.IsTrue(SelfSuff);
            diversified = OiLua.IsTrue(Diverse);
            return selfSuff != diversified;   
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

                bool self, div;
                bool ok = Holds(out self, out div);
                Log(ok ? "info" : "warn",
                    "[OI][decree21313][farm] 转移 → " + (toDiverse ? "多样化农业" : "自给导向农业")
                    + "（" + why + "）ran=" + ran
                    + " readback: 自给=" + self + " 多样=" + div + " 不变量=" + (ok ? "OK" : "VIOLATED"));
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
                if (OiLua.IsTrue(SeedLatch)) return;

                string lua = Diverse + " = false; "
                           + SelfSuff + " = true; "
                           + SeedLatch + " = true;";
                bool ran = OiLua.RunInstant(lua);

                bool self, div;
                bool ok = Holds(out self, out div);
                Log(ok ? "info" : "warn",
                    "[OI][decree21313][farm] 首次播种（" + why + "）初始 = 自给导向农业"
                    + " ran=" + ran + " readback: 自给=" + self + " 多样=" + div
                    + " 闩=" + OiLua.IsTrue(SeedLatch) + " 不变量=" + (ok ? "OK" : "VIOLATED"));
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][farm] Seed 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        





        internal static void EnsureInvariant(string why)
        {
            try
            {
                Declare();
                if (!OiLua.IsTrue(SeedLatch)) { Seed(why); return; }

                bool self, div;
                if (Holds(out self, out div)) return;   

                bool toDiverse = div;   
                Warn("[OI][decree21313][farm] ★ 不变量被破坏（自给=" + self + " 多样=" + div
                    + "，来源=" + why + "）⇒ 修复到「" + (toDiverse ? "多样化农业" : "自给导向农业") + "」");
                SetMode(toDiverse ? Mode.Diversified : Mode.SelfSufficiency, "不变量修复:" + why);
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
