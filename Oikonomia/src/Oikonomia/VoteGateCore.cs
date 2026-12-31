using System;
using BepInEx.Logging;

namespace Oikonomia
{
    




























    internal static class VoteGateCore
    {
        private static ManualLogSource _log;
        private static string _lastSummary;
        private static bool _hooked;

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _lastSummary = null;
            if (_hooked) return;
            _hooked = true;
            try { VeinsInject.AddAfterDataReady(OnAfterDataReady); }
            catch (Exception e)
            {
                Warn("[OI][vote][core] 订阅「数据就绪」失败（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        
        internal static void OnGameLoaded()
        {
            
            try { VoteAttitudeFeed.Reset(); } catch { }
            RecomputeAll("读档");
        }

        
        internal static void OnAfterDataReady()
        {
            RecomputeAll("数据就绪");
        }

        
        internal static void OnTurn(int turn)
        {
            RecomputeAll("回合 " + turn);
        }

        



        internal static GateOutcome Recompute(string decreeName, int?[] att, int? courtYes)
        {
            return VoteGate.Sync(decreeName, att, courtYes);
        }

        







        internal static GateCoreOutcome RecomputeAll(string trigger)
        {
            var o = new GateCoreOutcome();
            try
            {
                
                try { VoteSeed.EnsureAllTargets(); } catch { }

                
                
                
                
                try { VoteCourt.RecomputeAll(trigger); } catch { }

                o = VoteGateCorePlan.Recompute(VoteGateCorePlan.AllDecreeNames(),
                    ReadInt, ReadBool, WriteBool, Declare);

                string line = "[OI][vote][core] " + o.Message;
                if (o.Failures > 0)
                {
                    _lastSummary = null;
                    Warn(line + "｜✘ 有法令写后回读不符（看上面的 [OI][vars] 布尔写入通道）");
                }
                else if (!string.Equals(_lastSummary, line, StringComparison.Ordinal))
                {
                    _lastSummary = line;
                    Info(line);
                }
            }
            catch (Exception e)
            {
                Warn("[OI][vote][core] RecomputeAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
            return o;
        }

        
        
        

        private static int? ReadInt(string variable)
        {
            try { return VotePanel.ReadInt(variable); } catch { return null; }
        }

        private static GateRead ReadBool(string variable)
        {
            return VoteGate.ReadState(variable);
        }

        private static bool WriteBool(string variable, bool value)
        {
            return VoteGate.WriteBool(variable, value);
        }

        private static bool Declare(string variable)
        {
            try { return ArticyVars.DeclareBool(variable); } catch { return false; }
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
