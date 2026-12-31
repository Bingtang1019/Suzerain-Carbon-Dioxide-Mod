using System;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    

































    internal static class Regions214
    {
        private static ManualLogSource _log;
        internal static void Init(ManualLogSource log) { _log = log; }

        
        private static bool _persistUnknownLogged;

        
        private static bool _persistIntUnknownLogged;

        

        internal static readonly string[] Vars =
        {
            FirstMegaCore.EdNargis,
            FirstMegaCore.EdGelsland,
            FirstMegaCore.EdGreaterHolsord,
        };

        
        internal static readonly string[] Labels = { "纳尔吉斯", "盖尔斯兰", "大霍尔索德" };

        





        internal static readonly string[] LabelsEn = { "Nargis", "Gelsland", "Greater Holsord" };

        








        internal static string EconomyVarFor(string regionKey)
        {
            int i = Array.IndexOf(RegionKeys, regionKey);
            if (i < 0 || i >= Vars.Length)
                throw new ArgumentException("Regions214 没有地区键 '" + (regionKey ?? "(null)") + "'（已知："
                                            + string.Join(",", RegionKeys) + "）", "regionKey");
            return Vars[i];
        }

        
        internal static string LabelZhFor(string regionKey)
        {
            int i = Array.IndexOf(RegionKeys, regionKey);
            if (i < 0 || i >= Labels.Length)
                throw new ArgumentException("Regions214 没有地区键 '" + (regionKey ?? "(null)") + "'", "regionKey");
            return Labels[i];
        }

        




        internal static string LabelFor(string regionKey)
        {
            int i = Array.IndexOf(RegionKeys, regionKey);
            if (i < 0 || i >= Labels.Length)
                throw new ArgumentException("Regions214 没有地区键 '" + (regionKey ?? "(null)") + "'", "regionKey");
            return L10n.T(Labels[i], i < LabelsEn.Length ? LabelsEn[i] : null);
        }

        





        private const int Lo = FirstMegaCore.NewRegLo, Hi = FirstMegaCore.NewRegHi;

        
        internal static void DeclareAll()
        {
            if (!EconomyConfig.NewRegionsEnabledOn) { Info("[OI][region214] 三地区系统关闭（cfg [NewRegions] Enabled=false）⇒ 跳过"); return; }

            try
            {
                int ok = 0;
                for (int i = 0; i < Vars.Length; i++)
                    if (ArticyVars.DeclareBool(Vars[i])) ok++;
                int tierOk = 0;
                for (int r = 0; r < Vars.Length; r++)
                    for (int t = 0; t < TierSuffixes.Length; t++)
                        if (ArticyVars.DeclareBool(TierVar(r, t))) tierOk++;
                if (ArticyVars.DeclareBool(MiracleVar)) tierOk++;
                
                
                
                if (!_loggedDeclared)
                {
                    _loggedDeclared = true;
                    Info("[OI][region214] ① 声明完成：数值变量 " + ok + "/" + Vars.Length + " ＋ 档位开关 " + tierOk + "/" + (Vars.Length * TierSuffixes.Length + 1) + " 个新地区数值变量（名字登记，与类型无关）");
                }
            }
            catch (Exception e) { Warn("[OI][region214] DeclareAll 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        
        private static bool _loggedDeclared;

        



        internal static void EnsureInit()
        {
            if (!EconomyConfig.NewRegionsEnabledOn) { Info("[OI][region214] 三地区系统关闭（cfg [NewRegions] Enabled=false）⇒ 跳过"); return; }

            try
            {
                var sb = new StringBuilder();
                int init = 0;
                for (int i = 0; i < Vars.Length; i++)
                {
                    if (TwoDecrees.ReadInt(Vars[i], Lo, Hi) != int.MinValue) continue;   
                    sb.Append("Variable[\"").Append(Vars[i]).Append("\"] = 0; ");
                    init++;
                }
                if (sb.Length == 0) return;                                   
                if (!OiLua.RunInstant(sb.ToString()))
                {
                    Warn("[OI][region214] ② 初始化写入失败（RunInstant 返回 false）");
                    return;
                }
                Info("[OI][region214] ② 初始化 " + init + " 个变量为 0");
            }
            catch (Exception e) { Warn("[OI][region214] EnsureInit 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        




        internal static void PersistReflush()
        {
            try
            {
                var sb = new StringBuilder();
                for (int i = 0; i < Vars.Length; i++)
                {
                    int cur = TwoDecrees.ReadInt(Vars[i], Lo, Hi);
                    if (cur == int.MinValue)
                    {
                        
                        
                        
                        
                        
                        
                        
                        
                        if (!_persistIntUnknownLogged)
                        {
                            _persistIntUnknownLogged = true;
                            Warn("[OI][region214] ⚠ PersistReflush 读不到数值变量（=未知，不是 0）"
                                 + " 首例 " + Vars[i] + "（查询区间 [" + Lo + ", " + Hi + "]）"
                                 + " ⇒ 该批数值**跳过不写**（写 0 会抹掉玩家进度）；本条只打一次");
                        }
                        continue;
                    }
                    sb.Append("Variable[\"").Append(Vars[i]).Append("\"] = ").Append(cur).Append("; ");
                }
                for (int r = 0; r < Vars.Length; r++)
                {
                    for (int t = 0; t < TierSuffixes.Length; t++)
                    {
                        string tv = TierVar(r, t);
                        string howT;
                        Tri tri = OiLua.Eval(tv, out howT);
                        if (tri == Tri.Unknown)
                        {
                            
                            
                            if (!_persistUnknownLogged)
                            {
                                _persistUnknownLogged = true;
                                Warn("[OI][region214] ⚠ PersistReflush 读不到档位旗（=未知，不是 false）"
                                     + " 首例 " + tv + "：" + howT
                                     + " ⇒ 该批旗标**跳过不写**（写死 false 会抹掉已置真的档位）；本条只打一次");
                            }
                            continue;
                        }
                        sb.Append(tv).Append(" = ").Append(tri == Tri.True ? "true" : "false").Append("; ");
                    }
                }
                OiLua.RunInstant(sb.ToString());
            }
            catch (Exception e) { Warn("[OI][region214] PersistReflush 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        
        internal static void LogValues(string why)
        {
            try
            {
                var sb = new StringBuilder("[OI][region214] 当前值（" + why + "）");
                for (int i = 0; i < Vars.Length; i++)
                    sb.Append("｜").Append(Labels[i]).Append('=').Append(TwoDecrees.ShowInt(Vars[i], Lo, Hi));
                Info(sb.ToString());
            }
            catch { }
        }

        













        internal static void ProbePrefix()
        {
            try
            {
                
                string A = FirstMegaCore.OnTimeHighway;
                string B = FirstMegaCore.OnTimeRailway;
                bool aT = OiLua.IsTrue(A + " == true");
                bool aF = OiLua.IsTrue(A + " == false");
                bool bT = OiLua.IsTrue(B + " == true");
                bool bF = OiLua.IsTrue(B + " == false");
                
                bool ctlT = OiLua.IsTrue(Vars[0] + " == 0");
                bool ctlF = OiLua.IsTrue(Vars[0] + " == 99");
                Info("[OI][region214][U1] BaseGameSupport 前缀探针"
                    + " ｜Highway: ==true?" + aT + " ==false?" + aF
                    + " ｜Railway: ==true?" + bT + " ==false?" + bF
                    + " ｜正对照(Nargis==0)?" + ctlT + " (==99)?" + ctlF);
                bool aOk = aT || aF, bOk = bT || bF;
                Info("[OI][region214][U1] 结论：" + (aOk && bOk
                        ? "★ BaseGameSupport 前缀可用（两变量各自 true/false 有一边成立）⇒ 分线判据能落地"
                        : "✘ BaseGameSupport 前缀**不可用**（两边都不成立 ⇒ 名字分辨率失败）⇒ 退到判据 B"));
                if (!ctlT || ctlF)
                    Warn("[OI][region214][U1] ⚠ 正对照异常（Nargis==0 应 true、==99 应 false）⇒ 本次 U1 结论不可信");
            }
            catch (Exception e) { Warn("[OI][region214] ProbePrefix 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private static bool _lawBonusOffLogged;

        
        private static bool _lawBonusNoRegionsLogged;

        
        private static bool _lawBonusDeclLogged;

        
        private static bool _lawBonusSelfChecked;

        
        private static readonly System.Collections.Generic.HashSet<string> _lawBonusSkipLogged =
            new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);

        






        private static readonly System.Collections.Generic.HashSet<string> _lawBonusNotYetLogged =
            new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);

        





        private static readonly System.Collections.Generic.HashSet<string> _lawBonusFuse =
            new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);

        










        internal static void ForgetLawBonusMemory()
        {
            try
            {
                _lawBonusFuse.Clear();
                _lawBonusSkipLogged.Clear();
                _lawBonusNotYetLogged.Clear();
            }
            catch { }
        }

        




        internal static bool DeclareLawBonusStamps()
        {
            try
            {
                var names = LawRegionBonus.StampNames();
                int ok = 0;
                for (int i = 0; i < names.Length; i++)
                    if (ArticyVars.DeclareBool(names[i])) ok++;
                if (ok < names.Length)
                {
                    if (!_lawBonusDeclLogged)
                    {
                        _lawBonusDeclLogged = true;
                        Warn("[OI][regionbonus] ⚠ 标记变量声明 " + ok + "/" + names.Length
                             + " 条（未登记的那几条写入会静默失效）⇒ 该规则**拒绝发放**");
                    }
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                if (!_lawBonusDeclLogged)
                {
                    _lawBonusDeclLogged = true;
                    Warn("[OI][regionbonus] ⚠ DeclareLawBonusStamps 异常（已吞，该规则拒绝发放）："
                         + e.GetType().Name + " — " + e.Message);
                }
                return false;
            }
        }

        
        private static Tri ReadBoolTri(string name)
        {
            string how = null;
            try { return OiLua.Eval(name, out how); }
            catch (Exception e) { how = "ReadBoolTri 异常 " + e.GetType().Name + ": " + e.Message; return Tri.Unknown; }
        }

        



        internal static void ApplyLawBonus(int turn)
        {
            bool on;
            try { on = EconomyConfig.LawRegionBonusOn; } catch { on = false; }
            if (!on)
            {
                if (!_lawBonusOffLogged) { _lawBonusOffLogged = true; Info(LawRegionBonus.DisabledLog()); }
                return;
            }
            
            bool regions;
            try { regions = EconomyConfig.NewRegionsEnabledOn; } catch { regions = false; }
            if (!regions)
            {
                if (!_lawBonusNoRegionsLogged)
                {
                    _lawBonusNoRegionsLogged = true;
                    Info("[OI][regionbonus] 三地区系统关闭（cfg [NewRegions] Enabled=false）⇒ 本机制不参与（本行只打一次）");
                }
                return;
            }

            try
            {
                if (!_lawBonusSelfChecked)
                {
                    _lawBonusSelfChecked = true;
                    string bad = LawRegionBonus.SelfCheck(Vars.Length);
                    if (string.IsNullOrEmpty(bad)) Info("[OI][regionbonus] 规则表自检 PASS：" + LawRegionBonus.Describe());
                    else Warn("[OI][regionbonus] ⚠ 规则表自检 FAIL：" + bad);
                }

                
                if (!DeclareLawBonusStamps()) return;

                
                var steps = LawRegionBonus.Plan(LawRegionBonus.Rules, ReadBoolTri, true);
                for (int i = 0; i < steps.Length; i++)
                {
                    var st = steps[i];
                    var rule = st.Rule;
                    switch (st.Verdict)
                    {
                        case LawBonusVerdict.AlreadyApplied:
                            if (_lawBonusSkipLogged.Add(rule.Id)) Info(LawRegionBonus.SkipLog(rule));
                            continue;
                        case LawBonusVerdict.NotTriggered:
                            
                            
                            if (_lawBonusNotYetLogged.Add(rule.Id)) Info(LawRegionBonus.NotTriggeredLog(rule));
                            continue;
                        case LawBonusVerdict.FlagUnknown:
                        case LawBonusVerdict.StampUnknown:
                            Warn(LawRegionBonus.UnknownLog(rule, st.Verdict));
                            continue;
                        case LawBonusVerdict.Disabled:
                            continue;
                    }

                    
                    if (_lawBonusFuse.Contains(rule.Id))
                    {
                        Warn("[OI][regionbonus] ⚠ 规则 " + rule.Id + " 本进程已发过但**标记仍未读出**"
                             + " ⇒ 本次不重复发放（进程内保险丝）｜标记=" + rule.Stamp
                             + " ⇒ 请把本行发给开发者");
                        continue;
                    }

                    
                    var cur = new int[Vars.Length];
                    int unread = 0;
                    for (int k = 0; k < rule.Regions.Length; k++)
                    {
                        int idx = rule.Regions[k];
                        cur[idx] = TwoDecrees.ReadInt(Vars[idx], Lo, Hi);
                        if (cur[idx] == int.MinValue) unread++;
                    }
                    if (unread > 0)
                    {
                        Warn("[OI][regionbonus] ⚠ 目标地区经济读不到（" + unread + "/" + rule.Regions.Length
                             + "，查询区间 [" + Lo + ", " + Hi + "]）⇒ **一个都不写**，本回合不发、标记不置"
                             + "（下回合重试）｜规则=" + rule.Why);
                        continue;
                    }

                    
                    var before = new int[rule.Regions.Length];
                    var labels = new string[rule.Regions.Length];
                    for (int k = 0; k < rule.Regions.Length; k++)
                    {
                        before[k] = cur[rule.Regions[k]];
                        labels[k] = Labels[rule.Regions[k]];
                    }
                    string instr = LawRegionBonus.BuildInstructions(rule, Vars, cur);
                    if (string.IsNullOrEmpty(instr))
                    {
                        Warn("[OI][regionbonus] ⚠ 规则 " + rule.Id + " 的指令串为空（规则表写坏？）⇒ 不写");
                        continue;
                    }
                    bool ok = OiLua.RunInstant(instr);

                    
                    var after = new int[rule.Regions.Length];
                    int hit = 0;
                    for (int k = 0; k < rule.Regions.Length; k++)
                    {
                        int idx = rule.Regions[k];
                        after[k] = TwoDecrees.ReadInt(Vars[idx], Lo, Hi);
                        if (after[k] == before[k] + rule.Delta) hit++;
                    }
                    Tri stampBack = ReadBoolTri(rule.Stamp);
                    bool allOk = hit == rule.Regions.Length && stampBack == Tri.True;

                    Info(LawRegionBonus.AppliedLog(rule, labels));
                    Info(LawRegionBonus.DeltaLog(labels, before, after, allOk)
                         + "｜回合=" + turn + "｜匹配 " + hit + "/" + rule.Regions.Length
                         + "｜标记回读=" + LuaExpr.Text(stampBack) + "｜RunInstant=" + ok);

                    if (allOk)
                    {
                        _lawBonusFuse.Add(rule.Id);          
                        continue;
                    }

                    
                    
                    if (stampBack != Tri.True)
                        Warn("[OI][regionbonus] ✘✘ 规则 " + rule.Id + " **已发放但标记未落下**"
                             + "（标记回读=" + LuaExpr.Text(stampBack) + "）⇒ 本进程已上保险丝，"
                             + "但**读档后会重复发放**；请把本行发给开发者｜标记=" + rule.Stamp
                             + "｜指令串=\"" + instr + "\"");
                    else
                        Warn("[OI][regionbonus] ✘ 规则 " + rule.Id + " 数值回读不完整（" + hit + "/"
                             + rule.Regions.Length + "），但标记已落下 ⇒ 本档不再重试"
                             + "（这是「标记到了、值没到」的形态，不会再重复加）");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][regionbonus] ApplyLawBonus 异常（已吞，下回合重试）：" + e.GetType().Name + " — " + e.Message);
            }
        }


        
        
        
        internal static readonly string[] TierSuffixes = { "EconomicDownturn", "EconomicStabilisation", "EconomicBoom" };
        internal static readonly string[] RegionKeys = { "Nargis", "Gelsland", "GreaterHolsord" };
        internal const string MiracleVar = "BaseGame.Situation_Economy_Sordland_SordlandMiracle";

        
        
        
        






















        internal const string NationalEconomyVar = "BaseGame.Economy";

        
        internal const int RecoveryGateMid = 4;

        
        internal const int RecoveryGateHigh = 6;

        










        internal static bool RecoveryLiftOn
        {
            get { try { return EconomyConfig.NewRegionsEnabledOn; } catch { return false; } }
        }

        







        private static Tri ReadGate(int threshold, out string how)
        {
            try { return OiLua.Eval(NationalEconomyVar + " >= " + threshold, out how); }
            catch (Exception e) { how = "ReadGate 异常 " + e.GetType().Name + ": " + e.Message; return Tri.Unknown; }
        }

        
        private static bool ReadGate(int threshold)
        {
            string how;
            return ReadGate(threshold, out how) == Tri.True;
        }

        
        private static string GateText(int threshold)
        {
            string how;
            Tri t = ReadGate(threshold, out how);
            if (t == Tri.True) return "达成";
            if (t == Tri.False) return "未达成";
            return "**未知**（不是「未达成」；读不到的原因：" + how + " ⇒ 按「不抬档」处理）";
        }

        















        private static string TierCondition(int r, int t, bool lift)
        {
            string v = Vars[r];
            if (!lift)
            {
                
                return t == 0 ? v + " <= 1" : (t == 1 ? v + " >= 2" : v + " >= 3");
            }
            const string N = NationalEconomyVar;
            int gm = RecoveryGateMid, gh = RecoveryGateHigh;
            switch (t)
            {
                case 0:
                    return "(" + v + " <= 1 && " + N + " < " + gm + ") || (" + v + " <= 0 && " + N + " >= " + gm + ")";
                case 1:
                    return "(" + v + " >= 2 && " + N + " < " + gm + ") || (" + v + " >= 1 && " + N + " >= " + gm + ")";
                default:
                    return "(" + v + " >= 3 && " + N + " < " + gh + ") || (" + v + " >= 2 && " + N + " >= " + gh + ")";
            }
        }

        




        private static int TierIndexFor(int ed, bool midGate, bool highGate)
        {
            bool mid = (ed >= 2 && !midGate) || (midGate && ed >= 1);
            bool high = (ed >= 3 && !highGate) || (highGate && ed >= 2);
            return high ? 2 : (mid ? 1 : 0);
        }

        
        internal static readonly string[] VanillaHighVars =
        {
            "BaseGame.Situation_Economy_Bergia_MajorAgriculturalZone",
            "BaseGame.Situation_Economy_Gruni_LightTowerRegion",
            "BaseGame.Situation_Economy_Lorren_ProductionAndTradeCenter",
            "BaseGame.Situation_Economy_Agnland_MajorFishExport",
        };

        internal static string TierVar(int r, int t)
        {
            return "BaseGame.Situation_Economy_" + RegionKeys[r] + "_" + TierSuffixes[t];
        }

        private static string SetTier(int r, int onTier)
        {
            var sb = new StringBuilder();
            for (int t = 0; t < TierSuffixes.Length; t++)
                sb.Append(TierVar(r, t)).Append(" = ").Append(t == onTier ? "true" : "false").Append("; ");
            return sb.ToString();
        }

        


















        internal static System.Collections.Generic.List<Suzerain.Shared.ConditionalInstructionSpec> BuildTierConditionals()
        {
            if (!EconomyConfig.NewRegionsEnabledOn) return new System.Collections.Generic.List<Suzerain.Shared.ConditionalInstructionSpec>();

            var list = new System.Collections.Generic.List<Suzerain.Shared.ConditionalInstructionSpec>();
            bool lift = RecoveryLiftOn;
            for (int r = 0; r < Vars.Length; r++)
            {
                list.Add(MakeTier(r, 0, TierCondition(r, 0, lift), 10));   
                list.Add(MakeTier(r, 1, TierCondition(r, 1, lift), 20));   
                list.Add(MakeTier(r, 2, TierCondition(r, 2, lift), 30));   
            }
            list.Add(BuildMiracleConditional());
            Info("[OI][region214] ② 档位驱动已构造 " + list.Count + " 条 ConditionalInstruction"
                + "（" + Vars.Length + " 地区 × " + TierSuffixes.Length + " 档 + 索德兰奇迹）");
            Info("[OI][region214] ②b 复兴抬档 " + (lift ? "已接入" : "未接入")
                + "：判据 " + NationalEconomyVar + " >= " + RecoveryGateMid + "（中）/ >= " + RecoveryGateHigh + "（高）"
                + "，当前 中门槛=" + GateText(RecoveryGateMid)
                + " 高门槛=" + GateText(RecoveryGateHigh)
                + "；抬档 = 门槛各减 1，只改条件、不写 ED");
            if (lift)
                for (int r = 0; r < Vars.Length; r++)
                    Info("[OI][region214] ②b 条件 " + RegionKeys[r]
                        + "｜低 = " + TierCondition(r, 0, true)
                        + "｜中 = " + TierCondition(r, 1, true)
                        + "｜高 = " + TierCondition(r, 2, true));
            return list;
        }

        private static Suzerain.Shared.ConditionalInstructionSpec MakeTier(int r, int t, string cond, int prio)
        {
            return new Suzerain.Shared.ConditionalInstructionSpec
            {
                NameInDatabase = "OI_Conditional_Economy_" + RegionKeys[r] + "_" + TierSuffixes[t],
                Path = "Sordland/Conditional Instructions/Check Per Turn",
                Priority = prio,
                CheckPerTurn = true,
                CheckPerStep = false,
                CheckPerStoryFragment = false,
                CheckOnTurnNo = -1,
                CheckOnStepNo = -1,
                IsOneTime = false,
                Condition = cond,
                Instruction = SetTier(r, t),
            };
        }

        
        private static Suzerain.Shared.ConditionalInstructionSpec BuildMiracleConditional()
        {
            var cond = new StringBuilder();
            for (int i = 0; i < VanillaHighVars.Length; i++) cond.Append(VanillaHighVars[i]).Append(" == true && ");
            for (int r = 0; r < Vars.Length; r++) cond.Append(TierVar(r, 2)).Append(" == true && ");
            string condition = cond.ToString();
            if (condition.EndsWith(" && ")) condition = condition.Substring(0, condition.Length - 4);
            return new Suzerain.Shared.ConditionalInstructionSpec
            {
                NameInDatabase = "OI_Conditional_Economy_SordlandMiracle",
                Path = "Sordland/Conditional Instructions/Check Per Turn",
                Priority = 60,
                CheckPerTurn = true,
                CheckPerStep = false,
                CheckPerStoryFragment = false,
                CheckOnTurnNo = -1,
                CheckOnStepNo = -1,
                IsOneTime = false,
                Condition = condition,
                Instruction = MiracleVar + " = true;",
            };
        }

        



        internal static void SyncTiers()
        {
            if (!EconomyConfig.NewRegionsEnabledOn) { Info("[OI][region214] 三地区系统关闭（cfg [NewRegions] Enabled=false）⇒ 跳过"); return; }

            try
            {
                bool lift = RecoveryLiftOn;
                string howMid = null, howHigh = null;
                Tri midTri = lift ? ReadGate(RecoveryGateMid, out howMid) : Tri.False;
                Tri highTri = lift ? ReadGate(RecoveryGateHigh, out howHigh) : Tri.False;
                bool midGate = midTri == Tri.True;
                bool highGate = highTri == Tri.True;

                
                
                
                
                
                if (midTri == Tri.Unknown || highTri == Tri.Unknown)
                {
                    Warn("[OI][region214] ⚠ 全国门槛读不到 ⇒ **本次不写档位**（保留旧档，下次再同步）"
                         + "：中=" + LuaExpr.Text(midTri) + "（" + (howMid ?? "-") + "）"
                         + " 高=" + LuaExpr.Text(highTri) + "（" + (howHigh ?? "-") + "）");
                    return;
                }

                var sb = new StringBuilder();
                int skippedEd = 0;
                for (int r = 0; r < Vars.Length; r++)
                {
                    int v = TwoDecrees.ReadInt(Vars[r], Lo, Hi);
                    if (v == int.MinValue) { skippedEd++; continue; }   
                    int on = TierIndexFor(v, midGate, highGate);
                    for (int t = 0; t < TierSuffixes.Length; t++)
                        sb.Append(TierVar(r, t)).Append(" = ").Append(t == on ? "true" : "false").Append("; ");
                }
                if (sb.Length == 0)
                {
                    if (skippedEd > 0)
                        Warn("[OI][region214] 读档同步：ED 读不到 " + skippedEd + " 个 ⇒ **不写档位**（保留旧档）");
                    return;
                }
                OiLua.RunInstant(sb.ToString());
                Info("[OI][region214] 读档同步档位：全国门槛 中=" + LuaExpr.Text(midTri)
                    + " 高=" + LuaExpr.Text(highTri)
                    + "（" + (lift ? "复兴抬档已接入" : "复兴抬档未接入") + "）"
                    + (skippedEd > 0 ? "｜ED 读不到 " + skippedEd + " 个 ⇒ 跳过（不改它的档位旗）" : ""));

                if (lift) SelfCheckTierExpr(midGate, highGate);
            }
            catch (Exception e) { Warn("[OI][region214] SyncTiers 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        
















        private static void SelfCheckTierExpr(bool midGate, bool highGate)
        {
            try
            {
                int pass = 0, total = 0, unusable = 0;
                for (int r = 0; r < Vars.Length; r++)
                {
                    int v = TwoDecrees.ReadInt(Vars[r], Lo, Hi);
                    if (v == int.MinValue) v = 0;
                    int expect = TierIndexFor(v, midGate, highGate);
                    int luaTier = -1, unknown = 0;
                    string howC = null;
                    for (int t = 0; t < TierSuffixes.Length; t++)
                    {
                        
                        Tri tri = OiLua.Eval(TierCondition(r, t, true), out howC);
                        if (tri == Tri.Unknown) unknown++;
                        else if (tri == Tri.True) luaTier = t;   
                    }
                    if (unknown > 0)
                    {
                        unusable++;
                        Warn("[OI][region214] ②b 自检**判据不可用**：" + RegionKeys[r]
                             + " 的条件串有 " + unknown + "/" + TierSuffixes.Length + " 档求值=未知"
                             + "（首个原因：" + (howC ?? "-") + "）"
                             + " ⇒ 本地区**不计入** PASS/FAIL —— 这类未知不算证据，也不算失败");
                        continue;
                    }
                    total++;
                    if (luaTier == expect) pass++;
                    else
                        Warn("[OI][region214] ②b 自检不一致：" + RegionKeys[r]
                             + " ED=" + v + " 中门槛=" + midGate + " 高门槛=" + highGate
                             + " 换算式档位=" + luaTier + " 期望档位=" + expect
                             + "｜条件低 = " + TierCondition(r, 0, true)
                             + "｜中 = " + TierCondition(r, 1, true)
                             + "｜高 = " + TierCondition(r, 2, true));
                }
                string head = total == 0
                    ? "**判据不可用**（0 个可判地区，全部因求值未知被排除）"
                    : (pass == total ? "PASS" : "FAIL");
                Info("[OI][region214] ②b 自检 " + head + " " + pass + "/" + total
                    + "（换算式求值取最高档 vs TierIndexFor）"
                    + (unusable > 0 ? "；另有 " + unusable + " 个地区**判据不可用**（求值未知，不计入）" : ""));
            }
            catch (Exception e) { Warn("[OI][region214] ②b 自检异常：" + e.GetType().Name + " — " + e.Message); }
        }


    }
}
