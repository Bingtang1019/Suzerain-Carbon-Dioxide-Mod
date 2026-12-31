












using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        
        
        
        
        
        
        
        

        





        internal static void InstallT1BothProjects(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                
                
                EnsurePatchBus();

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                if (T1Both4.RuntimePresent(asm))
                {
                    
                    
                    
                    
                    T1HandlerDiag.Install(harmony, asm, _log);

                    T1Both4.Install(harmony, asm, _log,
                        () => EconomyConfig.T1BothOn,
                        () => EconomyConfig.T1OptionText != null ? EconomyConfig.T1OptionText.Value : "",
                        () => EconomyConfig.T1Mode400Value,
                        
                        
                        () => EconomyConfig.T1AskOn,
                        () => EconomyConfig.T1AskOptionValue,
                        () => EconomyConfig.T1AskSimonValue,
                        () => EconomyConfig.T1AskSimonEconValue,
                        () => EconomyConfig.T1AskSimonEconGapValue,
                        AskEconomy);
                    if (T1Both4.Installed) ok++;
                    DumpT1BusMatrixTail("4.0.0 (t1v4)");
                    return;
                }
                _log.LogInfo("[OI][t1] 未检测到 4.0.0 对话运行时（GatheredChoices/Choice 解析不到）"
                    + " ⇒ 3.x 注入层已于 2.17.60 删除（4.0.0 上本来一行都跑不到）⇒ 不挂任何 T1 钩子");
                DumpT1BusMatrixTail("无 4.0.0 运行时（无注入层）");
                return;
            }
            catch (Exception e) { _log.LogWarning("[OI][t1] 安装异常（忽略，不影响游戏）：" + e.Message); }
        }

        














        private static bool AskEconomy()
        {
            try
            {
                string varName = T1Ask4.EconEducatedVar;
                bool v; string how;
                if (ArticyVars.TryReadBool(varName, out v, out how)) return v;
                if (_log != null)
                    _log.LogInfo("[OI][t1ask][econ] " + varName + " 读不到（" + (how ?? "原因未知")
                                 + "）⇒ 按「没学过经济学」处理（只用 [T1Ask] Simon 原句）");
                return false;
            }
            catch (Exception e)
            {
                if (_log != null)
                    _log.LogWarning("[OI][t1ask][econ] 经济学探针异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        private static void DumpT1BusMatrixTail(string why)
        {
            try
            {
                string m = PatchBus.DumpMatrix() ?? "";
                var lines = m.Replace("\r\n", "\n").Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Length == 0) continue;
                    _log.LogInfo(i == 0
                        ? "[OI][bus][matrix] B4(T1) 安装完成后（" + why + "；3.x 注入层已于 2.17.60 删除，本片只剩 4.0.0 的 T1Both4 + T1HandlerDiag） " + lines[i]
                        : lines[i]);
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][bus][matrix] 矩阵转储失败：" + e.GetType().Name); }
        }

        


        private static readonly System.Collections.Generic.Dictionary<string, Type> _typeCache =
            new System.Collections.Generic.Dictionary<string, Type>(StringComparer.Ordinal);
        private static readonly System.Collections.Generic.HashSet<string> _typeLogged =
            new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);

        private static Type ResolveTypeSimple(string simple)
        {
            try
            {
                if (simple != null && _typeCache.ContainsKey(simple)) return _typeCache[simple];
                int n = 0; string first = "无"; Type firstType = null;
                foreach (var asm2 in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        foreach (var ty2 in asm2.GetTypes())
                        {
                            if (ty2 == null || ty2.Name != simple) continue;
                            n++; if (n == 1) { first = asm2.GetName().Name + "!" + ty2.FullName; firstType = ty2; }
                        }
                    }
                    catch { }
                }
                if (simple != null && firstType != null) { try { _typeCache[simple] = firstType; } catch { } }
                if (simple != null && _typeLogged.Add(simple))
                    _log.LogDebug("[OI][t1][type] 按简单名找 " + simple + " ⇒ 命中 " + n + " 个，首个=" + first);
                if (n > 0)
                {
                    foreach (var asm3 in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try { foreach (var ty3 in asm3.GetTypes()) { if (ty3 != null && ty3.Name == simple) return ty3; } } catch { }
                    }
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][t1][type] 简单名解析异常 ✗：" + e.GetType().Name); }
            return null;
        }

        private static Type ResolveType(string full)
        {
            try
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try { var t = a.GetType(full); if (t != null) return t; } catch { }
                }
            }
            catch { }
            return null;
        }
        
        

        private static object IndexN(object arr, int i)
        {
            try
            {
                if (arr == null || i < 0) return null;
                var ty = arr.GetType();
                var mi = ty.GetMethod("get_Item", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance) ?? ty.GetMethod("Get", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (mi != null && mi.GetParameters().Length == 1) return mi.Invoke(arr, new object[] { i });
                var pi = ty.GetProperty("Item", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (pi != null && pi.GetIndexParameters().Length == 1) return pi.GetValue(arr, new object[] { i });
            }
            catch { }
            return null;
        }

        private static int ListCount(object o)
        {
            try
            {
                if (o == null) return -1;
                var v = Reflect.Prop(o, "Count") ?? Reflect.Prop(o, "Length");
                return v == null ? -1 : Convert.ToInt32(v);
            }
            catch { return -1; }
        }

        

        private static string EntryField(object entry, string title)
        {
            try
            {
                
                
                var fld = entry == null ? null : entry.GetType().GetField("fields",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (fld == null) return null;
                object fs = fld.GetValue(entry);
                int n = ListCount(fs);
                for (int i = 0; i < n; i++)
                {
                    object f = IndexN(fs, i);
                    if (f == null) continue;
                    string t = Convert.ToString(Reflect.Prop(f, "title"));
                    if (!string.Equals(t, title, StringComparison.OrdinalIgnoreCase)) continue;
                    return Convert.ToString(Reflect.Prop(f, "value"));
                }
            }
            catch { }
            return null;
        }
    }
}
