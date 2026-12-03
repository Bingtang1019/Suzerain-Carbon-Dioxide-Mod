using System;
using System.Reflection;
using BepInEx.Logging;

namespace Oikonomia
{
    







    internal static class ArticyVars
    {
        private const BindingFlags SF = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static ManualLogSource _log;
        private static Assembly _asm;
        private static bool _logged;

        internal static void Init(Assembly asm, ManualLogSource log)
        {
            _asm = asm;
            _log = log;
        }

        
        internal static bool DeclareBool(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return false;
            try
            {
                var lc = ResolveType("LuaConverter");
                if (lc == null) { Warn("[OI][vars] 找不到 LuaConverter"); return false; }

                for (int attempt = 0; attempt < 3; attempt++)
                {
                    var names = lc.GetProperty("_variableNames", SF)?.GetValue(null);
                    var map = lc.GetProperty("_variableToLuaMap", SF)?.GetValue(null);
                    if (names == null || map == null)
                    {
                        System.Threading.Thread.Sleep(50);   
                        continue;
                    }

                    var contains = names.GetType().GetMethod("Contains", new[] { typeof(string) });
                    bool has = contains != null && (bool)contains.Invoke(names, new object[] { fullName });
                    if (!has)
                    {
                        names.GetType().GetMethod("Add")?.Invoke(names, new object[] { fullName });
                        map.GetType().GetMethod("Add")?.Invoke(map,
                            new object[] { fullName, "Variable[\"" + fullName + "\"]" });
                    }
                    Info("[OI][vars] declare " + fullName + " already=" + has);
                    return true;
                }
                Warn("[OI][vars] 声明表取不到（重试 3 次）");
                return false;
            }
            catch (Exception e) { Warn("[OI][vars] declare fail: " + e.Message); return false; }
        }

        











        internal static bool TryIsDeclared(string fullName, out bool declared)
        {
            declared = false;
            if (string.IsNullOrEmpty(fullName)) return false;
            try
            {
                var lc = ResolveType("LuaConverter");
                if (lc == null) return false;
                var names = lc.GetProperty("_variableNames", SF)?.GetValue(null);
                if (names == null) return false;
                var contains = names.GetType().GetMethod("Contains", new[] { typeof(string) });
                if (contains == null) return false;
                declared = (bool)contains.Invoke(names, new object[] { fullName });
                return true;
            }
            catch { return false; }
        }

        
        internal static bool SetBool(string fullName, bool value)
        {
            if (string.IsNullOrEmpty(fullName)) return false;
            try
            {
                var helper = ResolveType("ArticyLuaHelper");
                if (helper == null) { Warn("[OI][vars] 找不到 ArticyLuaHelper"); return false; }

                var run = helper.GetMethod("RunInstant", SF, null, new[] { typeof(string) }, null);
                if (run == null) { Warn("[OI][vars] 找不到 RunInstant(string)"); return false; }
                run.Invoke(null, new object[] { fullName + " = " + (value ? "true" : "false") + ";" });

                var isTrue = helper.GetMethod("IsTrue", SF, null, new[] { typeof(string) }, null);
                var got = isTrue == null ? null : isTrue.Invoke(null, new object[] { fullName });
                bool ok = got is bool && (bool)got == value;
                Info("[OI][vars] set " + fullName + "=" + value + " readback=" + (got == null ? "null" : got.ToString()) + " ok=" + ok);
                return ok;
            }
            catch (Exception e) { Warn("[OI][vars] set fail: " + e.Message); return false; }
        }

        
        internal static Type ResolveType(string fullName)
        {
            try
            {
                if (_asm != null)
                {
                    var t = _asm.GetType(fullName);
                    if (t != null) return t;
                }
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        var t = a.GetType(fullName);
                        if (t != null) return t;
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        private static void Info(string s) { if (_log != null) _log.LogInfo(s); }
        private static void Warn(string s) { if (_log != null) _log.LogWarning(s); }
    }
}
