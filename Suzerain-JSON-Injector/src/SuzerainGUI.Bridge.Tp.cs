using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace SuzerainTrainer
{
    













    static class TpBridge
    {
        public const string StateName = "TerraPromissa.state.json";
        public const string OverrideName = "TerraPromissa.override.json";
        public static string LastError = "";

        public static string Dir()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TerraPromissa");
        }

        public static string StatePath { get { return Path.Combine(Dir(), StateName); } }
        public static string OverridePath { get { return Path.Combine(Dir(), OverrideName); } }

        public static bool Installed()
        {
            try { return File.Exists(StatePath); }
            catch { return false; }
        }

        public static DateTime UpdatedAt()
        {
            try
            {
                string raw = File.ReadAllText(StatePath, Encoding.UTF8);
                Match m = Regex.Match(raw, "\"updatedAt\"\\s*:\\s*\"([^\"]+)\"");
                if (m.Success)
                {
                    DateTime t;
                    if (DateTime.TryParse(m.Groups[1].Value, out t)) return t;
                }
            }
            catch { }
            return DateTime.MinValue;
        }

        public static bool Running()
        {
            DateTime t = UpdatedAt();
            return t != DateTime.MinValue && (DateTime.Now - t).TotalMinutes <= 5;
        }

        public static string State(string key)
        {
            try
            {
                string raw = File.ReadAllText(StatePath, Encoding.UTF8);
                Match m = Regex.Match(raw, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(\"[^\"]*\"|true|false|null|-?\\d+(?:\\.\\d+)?)");
                if (!m.Success) return "";
                string v = m.Groups[1].Value;
                return v.StartsWith("\"") ? v.Substring(1, v.Length - 2) : v;
            }
            catch { return ""; }
        }

        public static bool OverrideBool(string key, bool fallback)
        {
            try
            {
                if (!File.Exists(OverridePath)) return fallback;
                string raw = File.ReadAllText(OverridePath, Encoding.UTF8);
                Match m = Regex.Match(raw, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(true|false)");
                if (!m.Success) return fallback;
                return string.Equals(m.Groups[1].Value, "true", StringComparison.OrdinalIgnoreCase);
            }
            catch { return fallback; }
        }

        



        public static string ConfigPath()
        {
            string p = TpBridge.State("configPath");
            if (string.IsNullOrEmpty(p)) return "";
            try { return File.Exists(p) ? p : ""; }
            catch { return ""; }
        }

        

        
        public static bool WriteDebugOverride(bool debugMode)
        {
            return WriteOverrides(true, debugMode, false, true, false);
        }

        



        public static bool WriteOverrides(bool applyOwnerNotes, bool debugMode, bool localDebugMode,
            bool safeMode, bool diagnostics)
        {
            LastError = "";
            try
            {
                Directory.CreateDirectory(Dir());
                
                bool local = debugMode ? false : localDebugMode;
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"apiVersion\": 1,");
                sb.AppendLine("  \"applyOwnerNotes\": " + (applyOwnerNotes ? "true" : "false") + ",");
                sb.AppendLine("  \"debugMode\": " + (debugMode ? "true" : "false") + ",");
                sb.AppendLine("  \"localDebugMode\": " + (local ? "true" : "false") + ",");
                sb.AppendLine("  \"safeMode\": " + (safeMode ? "true" : "false") + ",");
                sb.AppendLine("  \"diagnostics\": " + (diagnostics ? "true" : "false") + ",");
                sb.AppendLine("  \"source\": \"Suzerain 修改器 v" + BuildInfo.AssemblyVersion3() + "\"");
                sb.AppendLine("}");
                string json = sb.ToString();

                string tmp = OverridePath + ".tmp";
                File.WriteAllText(tmp, json, new UTF8Encoding(false));
                if (File.Exists(OverridePath)) File.Delete(OverridePath);
                File.Move(tmp, OverridePath);
                return true;
            }
            catch (Exception e)
            {
                LastError = e.GetType().Name + ": " + e.Message;
                return false;
            }
        }

        public static bool DeleteOverride()
        {
            try
            {
                if (File.Exists(OverridePath)) File.Delete(OverridePath);
                LastError = "";
                return true;
            }
            catch (Exception e)
            {
                LastError = e.GetType().Name + ": " + e.Message;
                return false;
            }
        }

        
        
        
        
        
        

        
        public static bool CfgReadBool(string path, string section, string key, bool fallback)
        {
            bool v;
            if (CfgReadBoolCore(path, section, key, out v)) return v;
            return fallback;
        }

        
        public static bool CfgTryReadBool(string path, string section, string key, out bool value)
        {
            return CfgReadBoolCore(path, section, key, out value);
        }

        static bool CfgReadBoolCore(string path, string section, string key, out bool value)
        {
            value = false;
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
                string cur = "";
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string t = line.Trim();
                    if (t.Length == 0) continue;
                    if (t.StartsWith("[") && t.EndsWith("]"))
                    {
                        cur = t.Substring(1, t.Length - 2).Trim();
                        continue;
                    }
                    if (!string.Equals(cur, section, StringComparison.OrdinalIgnoreCase)) continue;
                    Match m = Regex.Match(t, "^([A-Za-z0-9_.]+)\\s*=\\s*(.+)$");
                    if (!m.Success) continue;
                    if (!string.Equals(m.Groups[1].Value, key, StringComparison.OrdinalIgnoreCase)) continue;
                    string raw = m.Groups[2].Value.Trim();
                    if (raw.Equals("true", StringComparison.OrdinalIgnoreCase)) { value = true; return true; }
                    if (raw.Equals("false", StringComparison.OrdinalIgnoreCase)) { value = false; return true; }
                    return false;   
                }
            }
            catch { }
            return false;
        }

        








        public static bool CfgWriteBools(string path, Dictionary<string, bool> values, out int changed, out List<string> missing)
        {
            changed = 0;
            missing = new List<string>();
            LastError = "";
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    LastError = "cfg 不存在（先启动一次游戏让模组生成它）";
                    return false;
                }
                string text = File.ReadAllText(path, Encoding.UTF8);
                
                List<string> lines = new List<string>();
                using (StringReader sr = new StringReader(text))
                {
                    string ln;
                    while ((ln = sr.ReadLine()) != null) lines.Add(ln);
                }
                bool crlf = text.IndexOf("\r\n", StringComparison.Ordinal) >= 0;

                Dictionary<string, int> found = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                string cur = "";
                for (int i = 0; i < lines.Count; i++)
                {
                    string t = lines[i].Trim();
                    if (t.Length == 0) continue;
                    if (t.StartsWith("[") && t.EndsWith("]"))
                    {
                        cur = t.Substring(1, t.Length - 2).Trim();
                        continue;
                    }
                    Match m = Regex.Match(t, "^([A-Za-z0-9_.]+)\\s*=\\s*(.+)$");
                    if (!m.Success) continue;
                    string composite = cur + "/" + m.Groups[1].Value;
                    if (!values.ContainsKey(composite)) continue;
                    found[composite] = i;
                    string want = values[composite] ? "true" : "false";
                    if (m.Groups[2].Value.Trim().Equals(want, StringComparison.OrdinalIgnoreCase)) continue;
                    
                    lines[i] = m.Groups[1].Value + " = " + want;
                    changed++;
                }
                foreach (KeyValuePair<string, bool> kv in values)
                    if (!found.ContainsKey(kv.Key)) missing.Add(kv.Key);

                if (changed == 0)
                {
                    if (missing.Count > 0) LastError = "没有可写的键（缺失 " + missing.Count + " 项）";
                    return true;    
                }

                string bak = path + ".bak-injector";
                try { if (!File.Exists(bak)) File.Copy(path, bak, false); } catch { }

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < lines.Count; i++)
                {
                    sb.Append(lines[i]);
                    if (i < lines.Count - 1) sb.Append(crlf ? "\r\n" : "\n");
                }
                if (crlf) sb.Append("\r\n");

                string tmp = path + ".tmp";
                File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
                File.Copy(tmp, path, true);
                File.Delete(tmp);
                return true;
            }
            catch (Exception e)
            {
                LastError = e.GetType().Name + ": " + e.Message;
                return false;
            }
        }
    }
}
