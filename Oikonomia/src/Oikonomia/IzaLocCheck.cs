using System;
using BepInEx.Logging;

namespace Oikonomia
{
    





























    internal static class IzaLocCheck
    {
        
        internal const string VarName = "SharedSupport.IzaLoc";

        
        internal const string ProtoTag = "IZALOC1";

        



        internal static void Run(ManualLogSource log)
        {
            try
            {
                
                
                
                bool asked;
                bool declared;
                try { declared = ArticyVars.QueryDeclared(VarName, out asked); }
                catch (Exception e)
                {
                    Safe(log, LogLevel.Warning, "[OI][izaloc] 存在性查询异常（不影响功能）: " + e.GetType().Name);
                    return;
                }

                if (!asked)
                {
                    
                    Safe(log, LogLevel.Warning,
                        "[OI][izaloc] 变量引擎不可用 ⇒ 跳过汉化包批次自检（不影响功能）");
                    return;
                }

                if (!declared)
                {
                    
                    
                    Safe(log, LogLevel.Info,
                        "[OI][izaloc] 未检测到汉化包标记（" + VarName + "）"
                        + " ⇒ 若你没装我们的汉化包，这是正常的");
                    return;
                }

                
                string raw;
                string why;
                if (!TryReadString(out raw, out why))
                {
                    Safe(log, LogLevel.Warning,
                        "[OI][izaloc] 标记存在但读不出值（" + why + "）⇒ 跳过批次比对（不影响功能）");
                    return;
                }

                if (string.IsNullOrEmpty(raw))
                {
                    Safe(log, LogLevel.Warning, "[OI][izaloc] 标记为空串 ⇒ 跳过批次比对");
                    return;
                }

                
                
                
                string[] parts = raw.Split('|');
                if (parts.Length < 2 || parts[0] != ProtoTag)
                {
                    Safe(log, LogLevel.Warning,
                        "[OI][izaloc] 标记格式不认识（读到 \"" + Trunc(raw) + "\"）"
                        + " ⇒ 可能是更新/更旧的汉化包，或不是我们的包");
                    return;
                }

                string packModVersion = parts[1].Trim();
                string packDate = parts.Length > 2 ? parts[2].Trim() : "?";
                string packSerial = parts.Length > 3 ? parts[3].Trim() : "?";

                string self = VersionInfo.PluginVersion;

                
                if (string.Equals(packModVersion, self, StringComparison.OrdinalIgnoreCase))
                {
                    Safe(log, LogLevel.Info,
                        "[OI][izaloc] ✔ 汉化包与本体批次一致"
                        + "（mod=" + self + " 包构建日=" + packDate + " 序列=" + packSerial + "）");
                    return;
                }

                
                Safe(log, LogLevel.Warning,
                    "[OI][izaloc] ✘ 汉化包与本版本**批次不一致** —— 这很可能就是你遇到的问题的原因");
                Safe(log, LogLevel.Warning,
                    "[OI][izaloc]     汉化包给的是 mod " + packModVersion
                    + "（构建日 " + packDate + " / 序列 " + packSerial + "）");
                Safe(log, LogLevel.Warning,
                    "[OI][izaloc]     你现在跑的是 mod " + self);
                Safe(log, LogLevel.Warning,
                    "[OI][izaloc]     ⇒ 请换成配套的那一版；混装可能出现「功能在但行为不对」或「功能整个没有」");
                Safe(log, LogLevel.Warning,
                    "[OI][izaloc]     ⚠ 本条只是提示，**不阻断、不改任何功能**");
            }
            catch (Exception e)
            {
                
                Safe(log, LogLevel.Warning, "[OI][izaloc] 自检异常（已忽略，不影响功能）: " + e.GetType().Name + " / " + e.Message);
            }
        }

        



        private static bool TryReadString(out string value, out string why)
        {
            value = null;
            why = null;

            
            
            
            Type helper = null;
            try { helper = Reflect.FindType(null, "VeinsLuaHelper"); } catch { }
            if (helper == null) { why = "找不到 VeinsLuaHelper"; return false; }

            object r;
            string why2;
            if (!Reflect.TryInvokeStatic(helper, "GetVariable", new object[] { VarName }, out r, out why2))
            {
                why = "GetVariable 调用失败: " + why2;
                return false;
            }
            if (r == null) { why = "GetVariable 返回 null"; return false; }

            
            try
            {
                var m = r.GetType().GetMethod("AsString",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                    null, Type.EmptyTypes, null);
                if (m == null) { why = "LuaResult 没有无参 AsString()"; return false; }
                object s = m.Invoke(r, null);
                value = s as string;
                if (value == null) { why = "AsString() 返回非字符串"; return false; }
                return true;
            }
            catch (Exception e)
            {
                why = "AsString 异常: " + e.GetType().Name;
                return false;
            }
        }

        private static string Trunc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= 60 ? s : s.Substring(0, 57) + "...";
        }

        private static void Safe(ManualLogSource log, LogLevel lv, string msg)
        {
            try { if (log != null) log.Log(lv, msg); } catch { }
        }
    }
}
