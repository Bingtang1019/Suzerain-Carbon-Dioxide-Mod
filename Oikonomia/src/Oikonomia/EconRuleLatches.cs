using System;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    




























    internal static class EconRuleLatches
    {
        private static ManualLogSource _log;
        private static bool _loggedInstall;

        
        private static int _lastOn = -1;
        private static int _latchProbeTurn = -1;

        internal static void Init(ManualLogSource log) { _log = log; }

        






        internal static void DeclareAll()
        {
            try
            {
                var names = EconRules.LatchNames();
                int ok = 0;
                for (int i = 0; i < names.Length; i++)
                    if (ArticyVars.DeclareBool(names[i])) ok++;
                if (ok < names.Length)
                    Warn("[OI][econrules][latch] ⚠ 起算闩声明 " + ok + "/" + names.Length
                         + " 条（未声明的那几条写入会静默失败）");
            }
            catch (Exception e)
            {
                Warn("[OI][econrules][latch] DeclareAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        internal static void OnGameLoaded()
        {
            try
            {
                DeclareAll();
                if (_loggedInstall) return;
                _loggedInstall = true;

                var sb = new StringBuilder();
                var latches = EconRules.Latches;
                int on = 0;
                for (int i = 0; i < latches.Length; i++)
                {
                    bool v = OiLua.IsTrue(latches[i].Latch);
                    if (v) on++;
                    if (sb.Length > 0) sb.Append(" ");
                    sb.Append(latches[i].Why).Append("=").Append(v ? "已起算" : "待起算");
                }
                _lastOn = on;
                Info("[OI][econrules][latch] 装载：已起算 " + on + "/" + latches.Length + " ｜ " + sb);
                Info("[OI][econrules] 规则表 " + EconRules.Describe());
            }
            catch (Exception e)
            {
                Warn("[OI][econrules][latch] OnGameLoaded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        







        internal static void ObserveAfterSettle(int turn)
        {
            try
            {
                if (turn <= 0) return;

                string[] need = EconRules.LatchesToTurnOn(OiLua.IsTrue);

                
                if (_latchProbeTurn != turn)
                {
                    _latchProbeTurn = turn;
                    var p = new StringBuilder();
                    var ls = EconRules.Latches;
                    for (int i = 0; i < ls.Length; i++)
                    {
                        var sp = ls[i];
                        if (sp == null) continue;
                        bool v = OiLua.IsTrue(sp.Var);
                        bool l = OiLua.IsTrue(sp.Latch);
                        if (v || l) p.Append("|").Append(sp.Latch).Append(" var=").Append(v).Append(" latch=").Append(l).Append(" ");
                    }
                    Info("[OI][econrules][latch][probe] turn=" + turn + " need=" + (need == null ? 0 : need.Length)
                        + " " + p.ToString());
                }

                if (need == null || need.Length == 0) return;

                DeclareAll();   

                var sb = new StringBuilder();
                for (int i = 0; i < need.Length; i++)
                    sb.Append(need[i]).Append(" = true; ");

                bool ok = OiLua.RunInstant(sb.ToString());

                
                
                
                
                int fellBack = 0;
                for (int i = 0; i < need.Length; i++)
                {
                    if (OiLua.IsTrue(need[i])) continue;
                    if (ArticyVars.SetBoolVerified(need[i], true)) fellBack++;
                    else Warn("[OI][econrules][latch] ⚠ 补写也失败 name=" + need[i]
                              + " ⇒ 这条规则这一回合起不了算（下次回合边界再试）");
                }

                
                int readBack = 0;
                for (int i = 0; i < need.Length; i++)
                    if (OiLua.IsTrue(need[i])) readBack++;

                int allOn = CountOn();
                _lastOn = allOn;

                string msg = "[OI][econrules][latch] ★ 起算闩置真 turn=" + turn
                             + " 本次 " + need.Length + " 个 run=" + ok
                             + " 补写=" + fellBack
                             + " 回读 " + readBack + "/" + need.Length
                             + " ｜累计已起算 " + allOn + "/" + EconRules.Latches.Length
                             + " ｜ lua=" + OiLua.Brief(sb.ToString());

                if (readBack == need.Length) Info(msg);
                else Warn(msg + " ← ⚠ 回读不完整，下次回合边界会再试（幂等，不会重复给钱）");
            }
            catch (Exception e)
            {
                Warn("[OI][econrules][latch] ObserveAfterSettle 异常（已吞，下次回合边界会再试）："
                     + e.GetType().Name + ": " + e.Message);
            }
        }

        private static int CountOn()
        {
            var latches = EconRules.Latches;
            int on = 0;
            for (int i = 0; i < latches.Length; i++) if (OiLua.IsTrue(latches[i].Latch)) on++;
            return on;
        }

        
        internal static string Describe()
        {
            var sb = new StringBuilder();
            var latches = EconRules.Latches;
            for (int i = 0; i < latches.Length; i++)
            {
                if (i > 0) sb.Append(" ");
                sb.Append(latches[i].Why).Append("=").Append(OiLua.IsTrue(latches[i].Latch) ? "1" : "0");
            }
            return sb.ToString();
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
    }
}
