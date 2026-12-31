using System;
using BepInEx.Logging;

namespace Oikonomia
{
    







    internal static class CorruptionSituations
    {
        internal const string SitAdmin    = "BaseGame.Situation_Law_Corruption_Admin";
        internal const string SitDonation = "BaseGame.Situation_Law_Corruption_Donation";
        internal const string SitCapacity = "BaseGame.Situation_Law_Corruption_Capacity";

        internal static string[] Vars()
        {
            return new[] { SitAdmin, SitDonation, SitCapacity };
        }

        private static ManualLogSource _log;
        private static bool _declared;
        private static bool _logged;

        internal static void Init(ManualLogSource log) { _log = log; }

        internal static void OnAfterDataReady() { Ensure(L10n.T("数据就绪", "Data ready")); }
        internal static void OnGameLoaded() { Ensure(L10n.T("读档", "Load")); }
        internal static void OnTurn(int turn) { Ensure(L10n.T("回合 ", "Turn ") + turn); }

        internal static void Ensure(string where)
        {
            try
            {
                string[] vars = Vars();
                if (!_declared)
                {
                    _declared = true;
                    for (int i = 0; i < vars.Length; i++)
                    {
                        try { ArticyVars.DeclareBool(vars[i]); } catch { }
                    }
                }
                int ok = 0;
                for (int i = 0; i < vars.Length; i++)
                {
                    bool cur;
                    string how;
                    try
                    {
                        if (ArticyVars.TryReadBool(vars[i], out cur, out how) && cur) { ok++; continue; }
                    }
                    catch { }
                    try { if (ArticyVars.SetBoolVerified(vars[i], true)) ok++; } catch { }
                }
                if (ok == vars.Length)
                {
                    if (!_logged)
                    {
                        _logged = true;
                        if (_log != null)
                            _log.LogInfo("[OI][corruption] 腐败三词条 = 恒真（" + ok + "/" + vars.Length + "：" + string.Join(", ", vars) + "）");
                    }
                }
                else if (_log != null)
                {
                    _log.LogWarning("[OI][corruption] " + where + "：腐败三词条恒真未全绿 " + ok + "/" + vars.Length);
                }
            }
            catch (Exception e)
            {
                if (_log != null) _log.LogWarning("[OI][corruption] Ensure 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }
    }
}
