using System;
using System.Globalization;
using BepInEx.Logging;

namespace Oikonomia
{
    

















    internal static class VoteGate
    {
        private static ManualLogSource _log;
        private static string _lastMessage;

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _lastMessage = null;
        }

        



        internal static GateOutcome Sync(string decreeName, int?[] att, int? courtYes)
        {
            var o = new GateOutcome();
            try
            {
                if (string.IsNullOrEmpty(decreeName))
                {
                    o.Message = "门禁结果｜法令名为空 ⇒ 不动";
                    return o;
                }
                
                try { ArticyVars.DeclareBool(VoteUiData.PassVar(decreeName)); } catch { }
                try { ArticyVars.DeclareBool(VoteUiData.CourtVar(decreeName)); } catch { }

                o = VoteGatePlan.Sync(decreeName, att, courtYes, ReadState, WriteBool);

                string line = "[OI][vote] " + o.Message;
                bool anyKnown = o.ParliamentKnown || o.CourtKnown;
                if (!anyKnown)
                {
                    
                    
                    if (!string.Equals(_lastMessage, o.Message, StringComparison.Ordinal))
                    {
                        _lastMessage = o.Message;
                        Info(line + "｜（两侧票数都读不到 ⇒ 本轮不写；属预期）");
                    }
                }
                else if (o.Verified)
                {
                    if (!string.Equals(_lastMessage, o.Message, StringComparison.Ordinal))
                    {
                        _lastMessage = o.Message;
                        Info(line);
                    }
                }
                else
                {
                    _lastMessage = o.Message;
                    Warn(line + "｜✘ 回读不符（看上面的 [OI][vars] 布尔写入通道）");
                }
            }
            catch (Exception e)
            {
                Warn("Sync 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
            return o;
        }

        

        internal static GateRead ReadState(string variable)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                bool got = ArticyVars.TryReadScalar(variable, out raw, out kind, out pres, out how);
                if (got)
                {
                    string t = (raw ?? "").Trim();
                    if (string.Equals(t, "true", StringComparison.OrdinalIgnoreCase))
                        return GateRead.Present(true, how);
                    if (string.Equals(t, "false", StringComparison.OrdinalIgnoreCase))
                        return GateRead.Present(false, how);
                    
                    return GateRead.Unknown("非布尔 kind=" + kind + " raw=" + raw + " how=" + how);
                }
                if (pres == ArticyVars.Presence.Absent) return GateRead.Absent(how);
                return GateRead.Unknown(how);
            }
            catch (Exception e)
            {
                return GateRead.Unknown("ReadState 异常：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        internal static bool WriteBool(string variable, bool value)
        {
            try
            {
                if (string.IsNullOrEmpty(variable)) return false;
                return ArticyVars.SetBoolVerified(variable, value);
            }
            catch (Exception e)
            {
                Warn("WriteBool 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        internal static string Summary(GateOutcome o)
        {
            return (o.Message ?? "") + "｜校验=" + (o.Verified ? "✓" : "✘")
                + " 议会票=" + (o.ParliamentKnown ? o.ParliamentYes.ToString(CultureInfo.InvariantCulture) : "?")
                + " 法院票=" + (o.CourtKnown ? o.CourtYes.ToString(CultureInfo.InvariantCulture) : "?");
        }

        private static void Info(string s)
        {
            try { if (_log != null) _log.LogInfo(s); } catch { }
        }

        private static void Warn(string s)
        {
            try { if (_log != null) _log.LogWarning(s); } catch { }
        }
    }
}
