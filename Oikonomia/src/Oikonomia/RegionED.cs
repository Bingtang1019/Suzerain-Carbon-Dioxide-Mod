


































using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.Shared;

namespace Oikonomia
{
    internal static class RegionED
    {
        
        internal const string BusOwner = "Oikonomia.RegionED";

        internal const string LogTag = "[OI][regionED]";

        
        internal const int EdLo = -20, EdHi = 50;

        private static ManualLogSource _log;
        private static bool _installed;
        private static bool _loggedSelfCheck;
        private static bool _loggedOff;
        private static bool _loggedEnsure;
        private static bool _loggedSync;
        private static bool _loggedSyncSkipped;
        private static bool _loggedDeclared;
        private static bool _loggedCondPayload;
        private static bool _loggedSitPayload;
        private static bool _loggedGateBlocked;

        internal static void Init(ManualLogSource log)
        {
            _log = log;
            RegionEDGate.Init(log);
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
        private static void Error(string s) { try { _log?.LogError(s); } catch { } }

        private static bool On { get { try { return EconomyConfig.RegionEDOn; } catch { return false; } } }

        








        private static bool Active
        {
            get
            {
                if (!On) return false;
                bool allowed;
                try { allowed = RegionEDGate.Allowed; } catch { allowed = false; }   
                if (allowed) return true;
                if (!_loggedGateBlocked)
                {
                    _loggedGateBlocked = true;
                    Info(LogTag + " 变量侧闸门=关（AGARD 不在场 / fail-closed）⇒ **不声明、不建变量、不写档位**"
                         + "（与载荷侧同一道闸门；原因看上面的 [OI][regionED][gate] 行）");
                }
                return false;
            }
        }

        
        
        

        



        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            if (log != null && _log == null) _log = log;
            if (_installed) return;
            _installed = true;
            try
            {
                if (!On)
                {
                    miss++;
                    if (!_loggedOff)
                    {
                        _loggedOff = true;
                        Info(LogTag + " 关闭（cfg [RegionED] Enabled=false）⇒ 零注入零写入"
                             + "（不注册载荷 / 不声明变量 / 不求值联动闸门）");
                    }
                    return;
                }

                
                if (!RunSelfCheck()) { miss++; return; }

                RegisterPayloads();

                
                try
                {
                    JournalInject.Init(log);
                    JournalInject.Install(log);
                }
                catch (Exception eJ)
                {
                    miss++;
                    Warn(LogTag + "[journal] 安装异常（已隔离）：" + eJ.GetType().Name + ": " + eJ.Message);
                }

                
                try
                {
                    RegionEDT11.Install(harmony, asm, log, ref ok, ref miss);
                }
                catch (Exception eT11)
                {
                    miss++;
                    Warn(LogTag + "[t11] 安装异常（已隔离）：" + eT11.GetType().Name + ": " + eT11.Message);
                }

                ok++;
                Info(LogTag + " 安装完成：表=5 张（SituationData/ConditionalInstructionData"
                     + "/DecisionData/PolicyData/JournalEntryData，各自独立 owner）+ T11 使能通道；"
                     + "闸门=" + (RegionEDGate.Allowed ? "开" : "关") + "｜" + RegionEDGate.Describe()
                     + "｜" + RegionEDT11.Describe());
            }
            catch (Exception e)
            {
                miss++;
                Warn(LogTag + " 安装异常（已隔离，本体不受影响）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        private static bool RunSelfCheck()
        {
            if (_loggedSelfCheck) return _selfCheckOk;
            _loggedSelfCheck = true;
            try
            {
                var errs = RegionEDCore.SelfCheck();
                _selfCheckOk = errs.Count == 0;
                if (_selfCheckOk)
                {
                    Info(LogTag + " 自检 PASS：16 变量名与 AGARD 权威名单逐位一致 · 6 条状态 · 7 条条件指令"
                         + "（与 AGARD 原文逐字节一致）· 档位算术一致 · 载荷是合法 JSON");
                }
                else
                {
                    Error(LogTag + " ✘ 自检未过（" + errs.Count + " 条）⇒ **拒绝注入**："
                          + string.Join(" ｜ ", errs.ToArray()));
                }
            }
            catch (Exception e)
            {
                _selfCheckOk = false;
                Error(LogTag + " ✘ 自检抛异常 ⇒ 拒绝注入：" + e.GetType().Name + ": " + e.Message);
            }
            return _selfCheckOk;
        }

        private static bool _selfCheckOk;

        
        
        

        
        internal static void DeclareAll()
        {
            if (!Active) return;
            try
            {
                int okc = 0;
                var names = RegionEDCore.AllVariables;
                for (int i = 0; i < names.Length; i++)
                    if (ArticyVars.DeclareBool(names[i])) okc++;
                if (!_loggedDeclared)
                {
                    _loggedDeclared = true;
                    Info(LogTag + " ① 声明完成：" + okc + "/" + names.Length
                         + " 个变量（名字登记，与类型无关）｜真登记是否成功看同轮的 [OI][vars] 行");
                }
            }
            catch (Exception e) { Warn(LogTag + " DeclareAll 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        
        
        

        







        internal static void EnsureInit()
        {
            if (!Active) return;
            try
            {
                
                string howCtl;
                Tri ctl = OiLua.Eval(RegionEDCore.NationalEconomy, out howCtl);
                if (ctl == Tri.Unknown)
                {
                    if (!_loggedEnsure)
                    {
                        _loggedEnsure = true;
                        Warn(LogTag + " ② 引擎未就绪（正对照 " + RegionEDCore.NationalEconomy
                             + " 读不到：" + howCtl + "）⇒ **本轮不建变量**（读档后会重试）");
                    }
                    return;
                }

                var sb = new StringBuilder();
                int createdInt = 0, createdBool = 0, skipped = 0;

                
                var ints = RegionEDCore.IntVariables;
                for (int i = 0; i < ints.Length; i++)
                {
                    if (TwoDecrees.ReadInt(ints[i], EdLo, EdHi) != int.MinValue) { skipped++; continue; }
                    sb.Append("Variable[\"").Append(ints[i]).Append("\"] = 0; ");
                    createdInt++;
                }

                
                
                
                
                
                
                
                
                
                
                
                
                int unknownBool = 0;
                var all = RegionEDCore.AllVariables;
                for (int i = 0; i < all.Length; i++)
                {
                    string n = all[i];
                    if (Array.IndexOf(ints, n) >= 0) continue;          
                    bool absent;
                    if (!BoolAbsent(n, out absent)) { unknownBool++; continue; }   
                    if (!absent) { skipped++; continue; }                          
                    sb.Append("Variable[\"").Append(n).Append("\"] = false; ");
                    createdBool++;
                }

                if (sb.Length == 0) return;                                
                if (!OiLua.RunInstant(sb.ToString()))
                {
                    Warn(LogTag + " ② 初始化写入失败（RunInstant 返回 false）｜待建 整数=" + createdInt
                         + " 布尔=" + createdBool);
                    return;
                }
                Info(LogTag + " ② 初始化：整数 " + createdInt + " 个为 0 ＋ 布尔 " + createdBool
                     + " 个为 false（已存在 " + skipped + " 个不动）"
                     + (unknownBool > 0 ? "｜读不到 " + unknownBool + " 个 ⇒ 本轮跳过（下次再试）" : ""));
            }
            catch (Exception e) { Warn(LogTag + " EnsureInit 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        







        private static bool BoolAbsent(string name, out bool absent)
        {
            absent = false;
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                bool got = ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how);
                if (got) { absent = false; return true; }                                  
                if (pres == ArticyVars.Presence.Absent) { absent = true; return true; }    
                return false;                                                              
            }
            catch { return false; }
        }

        
        
        

        





        internal static void SyncTiers()
        {
            if (!Active) return;
            try
            {
                string howWar, howInit, howAgn = null;
                Tri warwin = ReadBool(RegionEDCore.WarWinGuard, out howWar);
                if (warwin != Tri.True)
                {
                    if (!_loggedSyncSkipped)
                    {
                        _loggedSyncSkipped = true;
                        Info(LogTag + " 读档同步：warwin=" + LuaExpr.Text(warwin)
                             + "（" + (howWar ?? "-") + "）⇒ 未赢得伦堡战争 ⇒ **不写档位**（这是正常分支）");
                    }
                    return;
                }
                Tri init = ReadBool(RegionEDCore.InitLatch, out howInit);
                if (init != Tri.True)
                {
                    if (!_loggedSyncSkipped)
                    {
                        _loggedSyncSkipped = true;
                        Info(LogTag + " 读档同步：init=" + LuaExpr.Text(init) + "（" + (howInit ?? "-")
                             + "）⇒ 还没做过初始化 ⇒ 不写档位（初始化那条 CI 会负责）");
                    }
                    return;
                }

                Tri agn = ReadBool(RegionEDCore.AgnoliaAlliance, out howAgn);
                bool domeAllowed = agn == Tri.False;

                string howMid, howHigh;
                Tri midTri = ReadGate(RegionEDCore.RecoveryGateMid, out howMid);
                Tri highTri = ReadGate(RegionEDCore.RecoveryGateHigh, out howHigh);
                
                
                
                
                
                if (midTri == Tri.Unknown || highTri == Tri.Unknown)
                {
                    Warn(LogTag + " ⚠ 全国门槛读不到 ⇒ **本次不写档位**（保留旧档，下次同步再算）——"
                         + "这不是「门槛确实未达成」：中=" + LuaExpr.Text(midTri) + "（" + (howMid ?? "-") + "）"
                         + " 高=" + LuaExpr.Text(highTri) + "（" + (howHigh ?? "-") + "）");
                    return;
                }
                bool midGate = midTri == Tri.True;
                bool highGate = highTri == Tri.True;

                var sb = new StringBuilder();
                int skippedEd = 0;
                for (int r = 0; r < RegionEDCore.RegionKeys.Length; r++)
                {
                    if (r == 1 && !domeAllowed) continue;               
                    string edVar = r == 0 ? RegionEDCore.EdRummland : RegionEDCore.EdDome;
                    int ed = TwoDecrees.ReadInt(edVar, EdLo, EdHi);
                    
                    
                    if (ed == int.MinValue) { skippedEd++; continue; }
                    int on = RegionEDCore.TierIndexFor(ed, midGate, highGate);
                    string rk = RegionEDCore.RegionKeys[r];
                    var keys = RegionEDCore.TierKeysFor(rk);
                    for (int t = 0; t < keys.Length; t++)
                        sb.Append(RegionEDCore.SituationVar(rk, keys[t]))
                          .Append(" = ").Append(t == on ? "true" : "false").Append("; ");
                }
                if (sb.Length == 0)
                {
                    if (skippedEd > 0)
                        Warn(LogTag + " 读档同步：ED 读不到 " + skippedEd + " 个 ⇒ **不写档位**（保留旧档）");
                    return;
                }
                bool wrote = OiLua.RunInstant(sb.ToString());
                if (!_loggedSync)
                {
                    _loggedSync = true;
                    Info(LogTag + " 读档同步档位：全国门槛 中=" + LuaExpr.Text(midTri) + " 高=" + LuaExpr.Text(highTri)
                         + "｜Agnolia=" + LuaExpr.Text(agn) + (domeAllowed ? "（a0 ⇒ 多姆参与）" : "（a1/未知 ⇒ 多姆不碰）")
                         + "｜RunInstant=" + wrote
                         + (skippedEd > 0 ? "｜ED 读不到 " + skippedEd + " 个 ⇒ 跳过（不改它的旗）" : ""));
                }
            }
            catch (Exception e) { Warn(LogTag + " SyncTiers 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        private static Tri ReadBool(string expr, out string how)
        {
            try
            {
                
                
                
                
                
                bool hasCmp = expr != null && expr.IndexOf("==", StringComparison.Ordinal) >= 0;
                return OiLua.Eval(hasCmp ? expr : expr + " == true", out how);
            }
            catch (Exception e) { how = "异常 " + e.GetType().Name + ": " + e.Message; return Tri.Unknown; }
        }

        private static Tri ReadGate(int threshold, out string how)
        {
            try { return OiLua.Eval(RegionEDCore.NationalEconomy + " >= " + threshold, out how); }
            catch (Exception e) { how = "异常 " + e.GetType().Name + ": " + e.Message; return Tri.Unknown; }
        }

        
        internal static void LogValues(string why)
        {
            if (!Active) return;
            try
            {
                var sb = new StringBuilder(LogTag + " 当前值（" + why + "）");
                sb.Append("｜").Append(RegionEDCore.EdRummland).Append('=')
                  .Append(TwoDecrees.ShowInt(RegionEDCore.EdRummland, EdLo, EdHi));
                sb.Append("｜").Append(RegionEDCore.EdDome).Append('=')
                  .Append(TwoDecrees.ShowInt(RegionEDCore.EdDome, EdLo, EdHi));
                string how;
                sb.Append("｜init=").Append(LuaExpr.Text(ReadBool(RegionEDCore.InitLatch, out how)));
                
                Info(sb.ToString());
            }
            catch { }
        }

        
        
        

        private static void RegisterPayloads()
        {
            
            VeinsInject.Register(BusOwner + ".Situations", "SituationData",
                RegionEDCore.SituationMarker, BuildSituationEntries, null, null,
                tableJson => EdGateBlocked("SituationData", tableJson));

            
            VeinsInject.Register(BusOwner + ".Conditionals", "ConditionalInstructionData",
                RegionEDCore.ConditionalMarker, BuildConditionalEntries, null, null,
                tableJson => EdGateBlocked("ConditionalInstructionData", tableJson));

            
            VeinsInject.Register(BusOwner + ".Decision", "DecisionData",
                RegionEDCore.DecisionName, BuildDecisionEntries,
                RegionEDT11.NotePayloadDelivered, null,
                tableJson => EdGateBlocked("DecisionData", tableJson));

            
            VeinsInject.Register(BusOwner + ".Policies", "PolicyData",
                RegionEDCore.PolicyMarker, BuildPolicyEntries, null, null,
                tableJson => EdGateBlocked("PolicyData", tableJson));
        }

        




        private static bool EdGateBlocked(string table, string tableJson)
        {
            return RegionEDGate.PayloadBlocked(table, tableJson);
        }

        private static string BuildSituationEntries()
        {
            if (!On || !RegionEDGate.Allowed) return null;
            string payload = RegionEDCore.BuildSituationEntries();
            if (!_loggedSitPayload)
            {
                _loggedSitPayload = true;
                Info(LogTag + " 载荷 SituationData：entries=" + RegionEDCore.Situations.Length
                     + " marker=" + RegionEDCore.SituationMarker);
            }
            return payload;
        }

        




        private static string BuildConditionalEntries()
        {
            if (!On || !RegionEDGate.Allowed) return null;
            string payload = RegionEDCore.BuildConditionalEntries();
            if (!_loggedCondPayload)
            {
                _loggedCondPayload = true;
                Info(LogTag + " 载荷 ConditionalInstructionData：entries=" + RegionEDCore.ConditionalNames.Length
                     + " marker=" + RegionEDCore.ConditionalMarker + "（4.0.0 真表形状，顶层 StoryPacks）");
            }
            return payload;
        }

        private static bool _loggedDecPayload, _loggedPolPayload;

        private static string BuildDecisionEntries()
        {
            if (!On || !RegionEDGate.Allowed) return null;
            string payload = RegionEDCore.BuildDecisionEntries();
            if (!_loggedDecPayload)
            {
                _loggedDecPayload = true;
                Info(LogTag + " 载荷 DecisionData：entries=1 name=" + RegionEDCore.DecisionName
                     + "（3 个选项；多姆选项 Condition=" + RegionEDCore.AgnoliaAlliance + " == false）");
            }
            return payload;
        }

        private static string BuildPolicyEntries()
        {
            if (!On || !RegionEDGate.Allowed) return null;
            string payload = RegionEDCore.BuildPolicyEntries();
            if (!_loggedPolPayload)
            {
                _loggedPolPayload = true;
                Info(LogTag + " 载荷 PolicyData：entries=" + RegionEDCore.Policies.Length
                     + " marker=" + RegionEDCore.PolicyMarker);
            }
            return payload;
        }

        
        internal static string Describe()
        {
            var sb = new StringBuilder();
            sb.Append("enabled=").Append(On ? "true" : "false")
              .Append(" gate[").Append(RegionEDGate.Describe()).Append(']')
              .Append(" t11[").Append(RegionEDT11.Describe()).Append(']');
            return sb.ToString();
        }
    }
}
