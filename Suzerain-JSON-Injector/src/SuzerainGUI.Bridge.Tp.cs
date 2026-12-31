using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace SuzerainTrainer
{
    

























    public static class TpBridge
    {
        public const string StateName = "TerraPromissa.state.json";
        public const string OverrideName = "TerraPromissa.override.json";
        public const int SupportedApiVersion = 3;
        public static string LastError = "";

        private static string _lastRequestId = "";
        
        public static string LastRequestId { get { return _lastRequestId; } }

        
        public static string AckRequestId()
        {
            return State("lastOverrideRequestId");
        }

        public static string Dir()
        {
            
            string testDir = Environment.GetEnvironmentVariable("SUZERAIN_BRIDGE_DIR");
            if (!string.IsNullOrWhiteSpace(testDir)) return testDir;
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

        
        public static int ApiVersion()
        {
            string raw = State("apiVersion");
            int v;
            return int.TryParse(raw, out v) ? v : 1;
        }

        
        public static bool CanWrite()
        {
            int v = ApiVersion();
            return v <= SupportedApiVersion;
        }

        public static bool Running()
        {
            DateTime t = UpdatedAt();
            return t != DateTime.MinValue && (DateTime.Now - t).TotalMinutes <= 5;
        }

        
        public static bool GameRunning()
        {
            try { return Process.GetProcessesByName("Suzerain").Length > 0; }
            catch { return false; }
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
            if (!CanWrite())
            {
                LastError = "TP state apiVersion=" + ApiVersion()
                    + " 高于 Injector 支持的 " + SupportedApiVersion + "；已拒绝写入。";
                return false;
            }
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
                sb.AppendLine("  \"source\": \"" + ModBridgeHost.TrainerSourceText() + "\"");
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

        


        public static bool WriteDecreesOverrides(
            bool debugMode, bool localDebugMode, bool safeMode, bool diagnostics, bool applyOwnerNotes)
        {
            LastError = "";
            if (!CanWrite())
            {
                LastError = "TP state apiVersion=" + ApiVersion()
                    + " 高于 Injector 支持的 " + SupportedApiVersion + "；已拒绝写入。";
                return false;
            }
            try
            {
                if (debugMode) localDebugMode = false;
                Directory.CreateDirectory(Dir());
                string requestId = Guid.NewGuid().ToString("N").Substring(0, 12);
                _lastRequestId = requestId;
                string json = "{"
                    + "\"apiVersion\":3,"
                    + "\"requestId\":\"" + requestId + "\","
                    + "\"source\":\"" + ModBridgeHost.InjectorSourceText() + "\","
                    + "\"debugMode\":" + (debugMode ? "true" : "false")
                    + ",\"localDebugMode\":" + (localDebugMode ? "true" : "false")
                    + ",\"decrees\":{"
                    + "\"debugMode\":" + (debugMode ? "true" : "false")
                    + ",\"localDebugMode\":" + (localDebugMode ? "true" : "false")
                    + ",\"safeMode\":" + (safeMode ? "true" : "false")
                    + ",\"diagnostics\":" + (diagnostics ? "true" : "false")
                    + ",\"applyOwnerNotes\":" + (applyOwnerNotes ? "true" : "false")
                    + "}}";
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

        
        public static bool ReadConfigBool(string key, bool fallback)
        {
            string path = ConfigPath();
            if (string.IsNullOrEmpty(path)) return fallback;
            bool v;
            if (CfgReadBoolAnySection(path, key, out v)) return v;
            return fallback;
        }

        




        public static bool WriteConfigBools(IDictionary<string, bool> values)
        {
            LastError = "";
            if (values == null || values.Count == 0) return true;
            if (GameRunning())
            {
                LastError = "Suzerain 正在运行；请退出游戏后再改 .cfg。";
                return false;
            }
            string path = ConfigPath();
            if (string.IsNullOrEmpty(path))
            {
                LastError = "TP state 没有 configPath（或 cfg 文件不存在）；请先启动一次新版 TP。";
                return false;
            }
            Dictionary<string, bool> loose = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, bool> kv in values) loose[kv.Key] = kv.Value;
            int changed;
            List<string> missing;
            bool ok = CfgWriteBoolsCore(path, loose, out changed, out missing);
            if (!ok) return false;
            if (missing.Count > 0)
                LastError = "以下键在 cfg 里不存在、已跳过（不新增键）：" + string.Join(", ", missing.ToArray());
            return true;
        }

        static bool CfgReadBoolCore(string path, string section, string key, out bool value)
        {
            return CfgReadBoolImpl(path, section, key, false, out value);
        }

        static bool CfgReadBoolAnySection(string path, string key, out bool value)
        {
            return CfgReadBoolImpl(path, null, key, true, out value);
        }

        static bool CfgReadBoolImpl(string path, string section, string key, bool anySection, out bool value)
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
                    if (!anySection && !string.Equals(cur, section, StringComparison.OrdinalIgnoreCase)) continue;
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
            LastError = "";
            if (GameRunning())
            {
                changed = 0;
                missing = new List<string>();
                LastError = "Suzerain 正在运行；请退出游戏后再改 .cfg。";
                return false;
            }
            return CfgWriteBoolsCore(path, values, out changed, out missing);
        }

        static bool CfgWriteBoolsCore(string path, Dictionary<string, bool> values, out int changed, out List<string> missing)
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
                    string bare = m.Groups[1].Value;
                    string want = null;
                    string hit = null;
                    if (values.ContainsKey(composite)) { hit = composite; want = values[composite] ? "true" : "false"; }
                    else if (values.ContainsKey(bare)) { hit = bare; want = values[bare] ? "true" : "false"; }
                    if (hit == null) continue;
                    if (found.ContainsKey(hit)) continue;   
                    found[hit] = i;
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
    }
}
