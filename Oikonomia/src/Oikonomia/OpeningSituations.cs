using System;
using System.Text;
using BepInEx.Logging;
using Suzerain.Shared;   

namespace Oikonomia
{
    






























    internal static class OpeningSituations
    {
        private static ManualLogSource _log;
        private static bool _loggedInstall;
        private static bool _loggedDeclare;
        
        private static bool _seedDone;
        private static int _lastSeedTurn = -1;

        internal static void Init(ManualLogSource log) { _log = log; }

        
        
        

        
        private enum Sw { Unknown = 0, Absent = 1, Present = 2 }

        private static Sw ReadSwitch(string name, out bool value, out string how)
        {
            value = false;
            how = null;
            try
            {
                string raw, kind, h;
                ArticyVars.Presence pres;
                bool ok = ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out h);
                how = h;
                if (!ok)
                {
                    
                    if (pres == ArticyVars.Presence.Absent) return Sw.Absent;
                    return Sw.Unknown;
                }
                if (pres == ArticyVars.Presence.Absent) return Sw.Absent;
                
                bool b;
                if (TryParseBool(raw, out b)) { value = b; return Sw.Present; }
                how = (how ?? "") + L10n.T("｜值=\"", " | value=\"") + (raw ?? "(null)") + L10n.T("\" 不是布尔文本 ⇒ 判不了（按 Unknown 处理）", "\" is not a boolean literal ⇒ cannot decide (treated as Unknown)");
                return Sw.Unknown;
            }
            catch (Exception e)
            {
                how = L10n.T("读通道异常 ", "read-channel exception ") + e.GetType().Name + ": " + e.Message;
                return Sw.Unknown;
            }
        }

        private static bool TryParseBool(string raw, out bool v)
        {
            v = false;
            if (string.IsNullOrEmpty(raw)) return false;
            if (raw == "true" || raw == "True" || raw == "TRUE" || raw == "1") { v = true; return true; }
            if (raw == "false" || raw == "False" || raw == "FALSE" || raw == "0") { v = false; return true; }
            return false;
        }

        
        
        

        
        internal static void OnGameLoaded()
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                _seedDone = false;          
                _lastSeedTurn = -1;
                Declare();
                if (!_loggedInstall)
                {
                    _loggedInstall = true;
                    Info("[OI][opening] 装载完成：开局词条 4 条 = " + string.Join("、", ThreeMoreDecreeCore.OpeningSituationTitles)
                        + "｜电力三档 = 限制(红) / 充足(黄) / 溢出(绿)｜当前 充足="
                        + ReadStr(ThreeMoreDecreeCore.SitPowerSupplyAdequate));
                }
                Ensure(L10n.T("读档/新战役", "Load / New Campaign"));
            }
            catch (Exception e)
            {
                Warn("[OI][opening] OnGameLoaded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        internal static void OnAfterDataReady()
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                Declare();
                Ensure(L10n.T("数据就绪", "Data ready"));
            }
            catch (Exception e)
            {
                Warn("[OI][opening] OnAfterDataReady 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        


        internal static void OnTurn(int turn)
        {
            try
            {
                if (_seedDone) return;
                if (turn == _lastSeedTurn) return;
                _lastSeedTurn = turn;
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                Declare();
                Ensure(L10n.T("回合 ", "Turn ") + turn);
            }
            catch (Exception e)
            {
                Warn("[OI][opening] OnTurn 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        private static void Declare()
        {
            try
            {
                
                string[] vars = ThreeMoreDecreeCore.AllSituationSwitchVars();
                int n = 0;
                for (int i = 0; i < vars.Length; i++) if (ArticyVars.DeclareBool(vars[i])) n++;
                if (!_loggedDeclare)
                {
                    _loggedDeclare = true;
                    Info("[OI][opening] 词条开关声明完成：共 " + vars.Length
                        + " 条（3 条法令词条 + 全国电力供应三档 + 三座大坝；本次新登记 " + n + " 个）");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][opening] Declare 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static void Ensure(string where)
        {
            try
            {
                if (_seedDone) return;
                string[] vars = ThreeMoreDecreeCore.OpeningSituationVars();
                string[] titles = ThreeMoreDecreeCore.OpeningSituationTitles;
                var states = new Sw[vars.Length];
                var values = new bool[vars.Length];
                int absent = 0, unknown = 0;
                var sb = new StringBuilder();
                for (int i = 0; i < vars.Length; i++)
                {
                    string how;
                    bool v;
                    states[i] = ReadSwitch(vars[i], out v, out how);
                    values[i] = v;
                    if (states[i] == Sw.Absent) absent++;
                    else if (states[i] == Sw.Unknown) unknown++;
                    sb.Append(titles[i]).Append('=').Append(StateText(states[i], v)).Append('；');
                }

                if (unknown > 0)
                {
                    
                    Info("[OI][opening] " + where + "：读状态未知 " + unknown + "/" + vars.Length
                        + " ⇒ 本次**不写**（下次再试）｜" + sb);
                    return;
                }
                if (absent == 0)
                {
                    _seedDone = true;
                    Info("[OI][opening] " + where + "：4 条开局词条已有值 ⇒ 跳过（不覆盖）｜" + sb);
                    return;
                }

                int ok = 0;
                var wnote = new StringBuilder();
                for (int i = 0; i < vars.Length; i++)
                {
                    if (states[i] != Sw.Absent) continue;
                    bool wrote = false;
                    try { wrote = ArticyVars.SetBoolVerified(vars[i], true); } catch { wrote = false; }
                    if (wrote) ok++;
                    wnote.Append(titles[i]).Append(wrote ? "=true ✓" : "=true ✘").Append('；');
                }

                
                int backOk = 0;
                var bnote = new StringBuilder();
                for (int i = 0; i < vars.Length; i++)
                {
                    string how;
                    bool v;
                    Sw st = ReadSwitch(vars[i], out v, out how);
                    bool good = st == Sw.Present && v;
                    if (good) backOk++;
                    bnote.Append(titles[i]).Append('=').Append(StateText(st, v)).Append('；');
                }
                bool allOk = backOk == vars.Length;
                if (allOk) _seedDone = true;
                string line = "[OI][opening] " + where + L10n.T("：开局词条播种 写=", ": opening entry seeding write=") + absent + L10n.T(" 成功=", " success=") + ok
                    + L10n.T(" 通行=", " via=") + L10n.T("ArticyVars.SetBoolVerified(逐值+回读)", "ArticyVars.SetBoolVerified(per-value+readback)")
                    + L10n.T("｜写入：", " | written: ") + wnote + L10n.T("｜回读 ", " | readback ") + backOk + "/" + vars.Length + "：" + bnote;
                if (allOk) Info(line + " ✓");
                else Warn(line + " ✘（未全绿 ⇒ 下次再试；见上 `[OI][vars]` 的写入通道日志）");
            }
            catch (Exception e)
            {
                Warn("[OI][opening] Ensure 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        private static string StateText(Sw s, bool v)
        {
            if (s == Sw.Unknown) return "?";
            if (s == Sw.Absent) return L10n.T("(缺)", "(absent)");
            return v ? "true" : "false";
        }

        private static string ReadStr(string name)
        {
            try
            {
                bool v; string how;
                Sw s = ReadSwitch(name, out v, out how);
                return StateText(s, v);
            }
            catch { return "?"; }
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
    }
}
