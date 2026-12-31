












using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Logging;

namespace Oikonomia
{
    internal static class RegionEDGate
    {
        private static ManualLogSource _log;
        private static RegionEDGateState _state;
        private static bool _probed;
        private static bool _dataPlaneLogged;
        private static bool _yieldLogged;

        internal static void Init(ManualLogSource log) { _log = log; }

        private static RegionEDGateState State
        {
            get
            {
                if (_state == null) _state = new RegionEDGateState();
                var x = _state.Inputs;
                
                x.Enabled = CfgEnabled();
                x.Force = CfgForce();
                x.YieldEnabled = CfgYield();
                if (!_probed)
                {
                    _probed = true;
                    ProbeFiles(x);            
                }
                return _state;
            }
        }

        
        internal static bool Allowed
        {
            get
            {
                var d = State.Evaluate();
                Log(State);
                return d != null && d.Allowed;
            }
        }

        internal static AgardVerdict Verdict
        {
            get { var d = State.Evaluate(); Log(State); return d == null ? AgardVerdict.Unknown : d.Verdict; }
        }

        internal static string ReasonKey
        {
            get { var d = State.Evaluate(); return d == null ? "?" : d.ReasonKey; }
        }

        
        private static void Log(RegionEDGateState st)
        {
            try
            {
                string line = st.TakeLogLine();
                if (!string.IsNullOrEmpty(line)) _log?.LogInfo(line);
            }
            catch { }
        }

        
        
        

        


        internal static bool PayloadBlocked(string table, string tableJson)
        {
            try
            {
                var st = State;
                bool blocked = st.PayloadBlocked(table, tableJson);
                Log(st);
                if (!string.IsNullOrEmpty(st.DataPlaneWhat) && !_dataPlaneLogged)
                {
                    _dataPlaneLogged = true;
                    try
                    {
                        _log?.LogInfo("[OI][regionED][gate][data] 数据面兜底命中：" + st.DataPlaneWhat
                                      + " ⇒ 判定「AGARD 在场」（文件面没命中时这条是**唯一**的解锁依据）");
                    }
                    catch { }
                }
                if (blocked && st.Inputs.Enabled && st.Allowed)
                {
                    
                    if (!_yieldLogged)
                    {
                        _yieldLogged = true;
                        string hit = RegionEDGateCore.YieldHit(table, tableJson);
                        try
                        {
                            _log?.LogWarning("[OI][regionED][gate][yield] 让位：表=" + table
                                             + " 原文已含 AGARD 的 ED 条目「" + (hit ?? "?") + "」⇒ 本轮我们**不注**"
                                             + "（避免同名实体两份）。原因 = 玩家装的是**还没 cut 的旧版 AGARD**；"
                                             + "要强制接管请设 [RegionED] YieldIfAgardEDPresent=false");
                        }
                        catch { }
                    }
                }
                return blocked;
            }
            catch (Exception e)
            {
                
                
                
                
                try { _log?.LogWarning("[OI][regionED][gate] ⚠ 闸门求值异常 ⇒ 按「不在场」（fail-closed）本轮**不注入**："
                                       + e.GetType().Name + ": " + e.Message); }
                catch { }
                return true;
            }
        }

        
        
        

        private static void ProbeFiles(GateInputs x)
        {
            var hits = new List<string>(4);
            var notes = new List<string>(4);
            bool probeOk = false;
            try
            {
                
                string plugins = null;
                try { plugins = BepInEx.Paths.PluginPath; } catch { }
                if (!string.IsNullOrEmpty(plugins))
                {
                    notes.Add("PluginPath=" + plugins);
                    string a1 = Path.Combine(Path.Combine(plugins, "AgardMod"), "AgardMod.dll");
                    string a2 = Path.Combine(Path.Combine(plugins, "AgardProbe"), "AgardProbe.dll");
                    if (File.Exists(a1)) hits.Add("BepInEx\\plugins\\AgardMod\\AgardMod.dll");
                    if (File.Exists(a2)) hits.Add("BepInEx\\plugins\\AgardProbe\\AgardProbe.dll");
                    probeOk = true;
                }
                else notes.Add("PluginPath 取不到");

                
                string broot = null;
                try { broot = BepInEx.Paths.BepInExRootPath; } catch { }
                if (!string.IsNullOrEmpty(broot))
                {
                    if (File.Exists(Path.Combine(broot, "agard_install_state.json")))
                        hits.Add("BepInEx\\agard_install_state.json");
                    probeOk = true;
                }

                
                string root = null;
                try { root = BepInEx.Paths.GameRootPath; } catch { }
                if (!string.IsNullOrEmpty(root))
                {
                    string dir = Path.Combine(root, "Suzerain_Data", "StreamingAssets", "aa", "StandaloneWindows64");
                    if (Directory.Exists(dir))
                    {
                        int nBundles = 0, oldHits = 0;
                        try { nBundles = Directory.GetFiles(dir, "*.bundle").Length; } catch { }
                        try
                        {
                            var a = Directory.GetFiles(dir, "*rummland*.bundle");
                            if (a != null && a.Length > 0)
                            {
                                oldHits += a.Length;
                                hits.Add("StandaloneWindows64\\" + Path.GetFileName(a[0])
                                         + (a.Length > 1 ? "（等 " + a.Length + " 个 *rummland*）" : ""));
                            }
                            var b = Directory.GetFiles(dir, "*agard*.bundle");
                            if (b != null && b.Length > 0)
                            {
                                oldHits += b.Length;
                                if (a == null || a.Length == 0)
                                    hits.Add("StandaloneWindows64\\" + Path.GetFileName(b[0])
                                             + (b.Length > 1 ? "（等 " + b.Length + " 个 *agard*）" : ""));
                            }
                        }
                        catch { }
                        notes.Add("StandaloneWindows64 目录在（" + nBundles + " 个 bundle，旧式名命中 " + oldHits
                                  + "）；★ 新包 bundle 名全是 hash ⇒ 这一路只对 v28~v32 有效");
                        probeOk = true;
                    }
                    else notes.Add("StandaloneWindows64 目录不存在：" + dir);
                }
                else notes.Add("GameRootPath 取不到");
            }
            catch (Exception e)
            {
                notes.Add("探针异常 " + e.GetType().Name + ": " + e.Message);
            }

            x.FilePlaneHit = hits.Count > 0;
            x.FilePlaneWhat = hits.Count > 0 ? string.Join(" + ", hits.ToArray()) : "";
            x.ProbeOk = probeOk;
            x.ProbeDetail = notes.Count > 0 ? string.Join("｜", notes.ToArray()) : "探针没跑出任何信息";
        }

        
        
        

        private static bool CfgEnabled() { try { return EconomyConfig.RegionEDOn; } catch { return false; } }
        private static string CfgForce() { try { return EconomyConfig.RegionEDForceValue; } catch { return "auto"; } }
        private static bool CfgYield() { try { return EconomyConfig.RegionEDYieldOn; } catch { return true; } }

        
        internal static string Describe()
        {
            try
            {
                var st = State;
                var d = st.Evaluate();
                Log(st);
                return "enabled=" + (CfgEnabled() ? "true" : "false")
                       + " force=" + CfgForce()
                       + " agard=" + (d == null ? "?" : d.Verdict.ToString())
                       + " reason=" + (d == null ? "?" : d.ReasonKey)
                       + " allowed=" + (d != null && d.Allowed ? "true" : "false")
                       + " yield=" + (CfgYield() ? "true" : "false")
                       + " dataPlane=" + (string.IsNullOrEmpty(st.DataPlaneWhat) ? "-" : st.DataPlaneWhat);
            }
            catch { return "?"; }
        }
    }
}
