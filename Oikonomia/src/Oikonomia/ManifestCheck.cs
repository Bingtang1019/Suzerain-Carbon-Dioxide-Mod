using System;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    

















    internal static class ManifestCheck
    {
        internal const string FileName = "Oikonomia.features.json";

        
        internal static void Run(ManualLogSource log)
        {
            try
            {
                string dir = null;
                try { dir = Path.GetDirectoryName(typeof(ManifestCheck).Assembly.Location); } catch { }
                if (string.IsNullOrEmpty(dir))
                {
                    try { dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location); } catch { }
                }
                if (string.IsNullOrEmpty(dir))
                {
                    Safe(log, LogLevel.Warning, "[OI][manifest] 取不到插件目录 ⇒ 跳过清单自检");
                    return;
                }

                string path = Path.Combine(dir, FileName);
                if (!File.Exists(path))
                {
                    
                    
                    Safe(log, LogLevel.Warning,
                        "[OI][manifest] 未找到 " + FileName + "（" + dir + "）"
                        + " ⇒ 安装不完整或版本较旧；本版功能清单无法自证");
                    return;
                }

                string raw = File.ReadAllText(path, Encoding.UTF8);
                string fileVersion = ExtractString(raw, "\"version\"");
                string features = ExtractFeatures(raw);

                string self = VersionInfo.PluginVersion;

                if (string.IsNullOrEmpty(fileVersion))
                {
                    Safe(log, LogLevel.Warning, "[OI][manifest] 清单里没有 version 字段 ⇒ 无法比对（清单可疑）");
                    return;
                }

                if (!string.Equals(fileVersion, self, StringComparison.Ordinal))
                {
                    
                    Safe(log, LogLevel.Warning,
                        "[OI][manifest] ★★ 版本不一致：dll=" + self + " 清单=" + fileVersion
                        + " ⇒ **混装**（旧 dll 配新清单，或反之）。请重装完整发行包，不要只替换 dll。");
                    return;
                }

                Safe(log, LogLevel.Info,
                    "[OI][manifest] 清单一致 v" + self + "｜本版功能：" + features);
            }
            catch (Exception e)
            {
                Safe(log, LogLevel.Warning, "[OI][manifest] 自检异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        

        private static string ExtractString(string raw, string quotedKey)
        {
            int i = raw.IndexOf(quotedKey, StringComparison.Ordinal);
            if (i < 0) return null;
            int c = raw.IndexOf(':', i + quotedKey.Length);
            if (c < 0) return null;
            int q1 = raw.IndexOf('"', c + 1);
            if (q1 < 0) return null;
            int q2 = raw.IndexOf('"', q1 + 1);
            if (q2 < 0) return null;
            return raw.Substring(q1 + 1, q2 - q1 - 1);
        }

        
        private static string ExtractFeatures(string raw)
        {
            int i = raw.IndexOf("\"features\"", StringComparison.Ordinal);
            if (i < 0) return "（未声明）";
            int a = raw.IndexOf('[', i);
            int b = raw.IndexOf(']', a < 0 ? i : a);
            if (a < 0 || b < 0) return "（格式不符）";
            string inner = raw.Substring(a + 1, b - a - 1);
            var parts = inner.Split(',');
            var sb = new StringBuilder();
            int n = 0;
            foreach (var p in parts)
            {
                string t = p.Trim().Trim('"');
                if (t.Length == 0) continue;
                if (n > 0) sb.Append(", ");
                sb.Append(t);
                n++;
            }
            return n == 0 ? "（空）" : (n + " 项：" + sb.ToString());
        }

        private static void Safe(ManualLogSource log, LogLevel lv, string msg)
        {
            try { if (log != null) log.Log(lv, msg); } catch { }
        }
    }
}
