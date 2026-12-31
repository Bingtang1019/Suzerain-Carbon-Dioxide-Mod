
































using System;
using System.Reflection;
using HarmonyLib;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        
        
        private const string TrOpenHw06 = FirstMegaCore.OnTimeHighway;
        private const string TrOpenRw06 = FirstMegaCore.OnTimeRailway;
        private const string TrOpenHw08 = FirstMegaCore.LateOpenHighway;
        private const string TrOpenRw08 = FirstMegaCore.LateOpenRailway;

        
        private static bool _trBusy;

        
        private static bool _trDiagLogged;

        



        internal static bool MegaSyncTransportTier(string why)
        {
            if (_trBusy) return false;
            try
            {
                if (!EconomyConfig.MegaBonusOn) return false;
                if (!EconomyConfig.MegaGreenTransportValue) return false;

                
                if (!IsTrue(FirstMegaCore.InvHighway) || !IsTrue(FirstMegaCore.InvRailway)) return false;

                bool hw06 = IsTrue(TrOpenHw06), hw08 = IsTrue(TrOpenHw08);
                bool rw06 = IsTrue(TrOpenRw06), rw08 = IsTrue(TrOpenRw08);
                
                
                
                
                bool hwOpened = FirstMegaCore.IsOpened(FirstMegaCore.Lines[0], IsTrue);
                bool rwOpened = FirstMegaCore.IsOpened(FirstMegaCore.Lines[1], IsTrue);
                int open = (hwOpened ? 1 : 0) + (rwOpened ? 1 : 0);
                if (!_trDiagLogged)
                {
                    
                    _trDiagLogged = true;
                    _log.LogInfo("[OI][mega][transport] 探针（" + why + "）｜两条都投 ✓"
                        + "｜Hw06=" + hw06 + " Hw08=" + hw08 + " Rw06=" + rw06 + " Rw08=" + rw08
                        + " ⇒ 开通=" + open + "/2"
                        + "｜当前档位 绿=" + IsTrue(FirstMegaCore.TrImproved)
                        + " 中=" + IsTrue(FirstMegaCore.TrAverage) + " 弱=" + IsTrue(FirstMegaCore.TrWeak));
                }
                if (open <= 0) return false;   

                bool wantI = open >= 2;        
                bool wantA = open == 1;        

                bool curI = IsTrue(FirstMegaCore.TrImproved);
                bool curA = IsTrue(FirstMegaCore.TrAverage);
                bool curW = IsTrue(FirstMegaCore.TrWeak);
                if (curI == wantI && curA == wantA && !curW)
                {
                    return true;               
                }

                _trBusy = true;
                try
                {
                    
                    RunInstant(FirstMegaCore.Chunk(
                        FirstMegaCore.BoolInstr(FirstMegaCore.TrImproved, wantI),
                        FirstMegaCore.BoolInstr(FirstMegaCore.TrAverage, wantA),
                        FirstMegaCore.BoolInstr(FirstMegaCore.TrWeak, false)));
                }
                finally { _trBusy = false; }

                bool nowI = IsTrue(FirstMegaCore.TrImproved);
                bool nowA = IsTrue(FirstMegaCore.TrAverage);
                bool nowW = IsTrue(FirstMegaCore.TrWeak);
                bool hit = nowI == wantI && nowA == wantA && !nowW;
                _log.LogInfo("[OI][mega][transport] 档位归算(" + why + ")｜开通=" + open + "/2 ⇒ 目标="
                    + (wantI ? "绿" : "黄")
                    + "｜改前 绿=" + curI + " 中=" + curA + " 弱=" + curW
                    + "｜改后 绿=" + nowI + " 中=" + nowA + " 弱=" + nowW
                    + (hit ? " ✓" : " ✘"));
                return hit;
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][mega][transport] 档位归算异常（已吞）：" + e.GetType().Name + " — " + e.Message);
                return false;
            }
        }

        

        internal static void Post_LuaTransportTier(string __0)
        {
            try
            {
                if (__0 == null) return;
                if (__0.IndexOf("Transportation", StringComparison.Ordinal) < 0
                    && __0.IndexOf("Opening", StringComparison.Ordinal) < 0) return;
                MegaSyncTransportTier("lua");
            }
            catch {  }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwnerTransportTier = "Oikonomia.EconomyPatches.TransportTier";

        
        private const int BusPrioTransportLuaPost = 610;

        internal static void InstallTransportTier(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                if (!EconomyConfig.MegaBonusOn)
                {
                    _log.LogInfo("[OI][mega][transport] [Mega] Enabled=false ⇒ 不挂档位归算钩子（原版语义）");
                    return;
                }
                
                
                
                Type lua = null;
                try { lua = ArticyVars.HelperType(); } catch { }
                if (lua == null) { try { lua = asm.GetType("ArticyLuaHelper"); } catch { } }
                if (lua == null) { miss++; _log.LogWarning("[OI][mega][transport] 找不到 ArticyLuaHelper"); return; }

                EnsurePatchBus();

                string[] names = { "Run", "RunInstant" };
                int hooked = 0;
                foreach (string nm in names)
                {
                    
                    
                    
                    
                    MethodInfo m = null;
                    try
                    {
                        foreach (var cand in lua.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                        {
                            if (cand.Name != nm) continue;
                            var ps = cand.GetParameters();
                            if (ps.Length < 1 || ps[0].ParameterType != typeof(string)) continue;
                            m = cand;
                            break;
                        }
                    }
                    catch { }
                    if (m == null)
                    {
                        miss++;
                        _log.LogWarning("[OI][mega][transport] 找不到 ArticyLuaHelper." + nm + "(string)");
                        continue;
                    }
                    try
                    {
                        
                        BusPost(harmony, BusOwnerTransportTier, m, BusPrioTransportLuaPost,
                            ctx => Post_LuaTransportTier(BusStr(ctx, 0)));
                        hooked++;
                    }
                    catch (Exception e)
                    {
                        miss++;
                        _log.LogWarning("[OI][mega][transport] 挂 " + nm + " 失败：" + e.Message);
                    }
                }
                ok += hooked;
                _log.LogInfo("[OI][mega][transport] 档位归算钩子 " + hooked + "/" + names.Length
                    + "（Run / RunInstant）｜规则：两条都投时 开通1条=黄 开通2条=绿");
            }
            catch (Exception e)
            {
                miss++;
                _log.LogWarning("[OI][mega][transport] 安装异常：" + e.Message);
            }
        }
    }
}
