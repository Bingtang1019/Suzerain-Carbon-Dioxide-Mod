using System;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    

































    internal static class Regions214
    {
        private static ManualLogSource _log;
        internal static void Init(ManualLogSource log) { _log = log; }

        
        internal static readonly string[] Vars =
        {
            "BaseGame.Economy_Nargis",
            "BaseGame.Economy_Gelsland",
            "BaseGame.Economy_GreaterHolsord",
        };

        internal static readonly string[] Labels = { "纳尔吉斯", "盖尔斯兰", "大霍尔索德" };

        








        internal static string EconomyVarFor(string regionKey)
        {
            int i = Array.IndexOf(RegionKeys, regionKey);
            if (i < 0 || i >= Vars.Length)
                throw new ArgumentException("Regions214 没有地区键 '" + (regionKey ?? "(null)") + "'（已知："
                                            + string.Join(",", RegionKeys) + "）", "regionKey");
            return Vars[i];
        }

        
        internal static string LabelFor(string regionKey)
        {
            int i = Array.IndexOf(RegionKeys, regionKey);
            if (i < 0 || i >= Labels.Length)
                throw new ArgumentException("Regions214 没有地区键 '" + (regionKey ?? "(null)") + "'", "regionKey");
            return Labels[i];
        }

        




        private const int Lo = -20, Hi = 50;

        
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
                Info("[OI][region214] ① 声明完成：数值变量 " + ok + "/" + Vars.Length + " ＋ 档位开关 " + tierOk + "/" + (Vars.Length * TierSuffixes.Length + 1) + " 个新地区数值变量（名字登记，与类型无关）");
            }
            catch (Exception e) { Warn("[OI][region214] DeclareAll 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        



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
                    if (cur == int.MinValue) cur = 0;     
                    sb.Append("Variable[\"").Append(Vars[i]).Append("\"] = ").Append(cur).Append("; ");
                }
                for (int r = 0; r < Vars.Length; r++)
                {
                    for (int t = 0; t < TierSuffixes.Length; t++)
                    {
                        string tv = TierVar(r, t);
                        sb.Append(tv).Append(" = ").Append(OiLua.IsTrue(tv) ? "true" : "false").Append("; ");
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
                const string A = "BaseGameSupport.Journal_Turn06_HighwayOpening";
                const string B = "BaseGameSupport.Journal_Turn06_RailwayOpening";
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

        
        private static bool ReadGate(int threshold)
        {
            try { return OiLua.IsTrue(NationalEconomyVar + " >= " + threshold); }
            catch { return false; }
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
                + "，当前 中门槛=" + (ReadGate(RecoveryGateMid) ? "达成" : "未达成")
                + " 高门槛=" + (ReadGate(RecoveryGateHigh) ? "达成" : "未达成")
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
                bool midGate = lift && ReadGate(RecoveryGateMid);
                bool highGate = lift && ReadGate(RecoveryGateHigh);
                var sb = new StringBuilder();
                for (int r = 0; r < Vars.Length; r++)
                {
                    int v = TwoDecrees.ReadInt(Vars[r], Lo, Hi);
                    if (v == int.MinValue) v = 0;
                    int on = TierIndexFor(v, midGate, highGate);
                    for (int t = 0; t < TierSuffixes.Length; t++)
                        sb.Append(TierVar(r, t)).Append(" = ").Append(t == on ? "true" : "false").Append("; ");
                }
                OiLua.RunInstant(sb.ToString());
                Info("[OI][region214] 读档同步档位：全国门槛 中=" + (midGate ? "达成" : "未达成")
                    + " 高=" + (highGate ? "达成" : "未达成")
                    + "（" + (lift ? "复兴抬档已接入" : "复兴抬档未接入") + "）");
                if (lift) SelfCheckTierExpr(midGate, highGate);
            }
            catch (Exception e) { Warn("[OI][region214] SyncTiers 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        
















        private static void SelfCheckTierExpr(bool midGate, bool highGate)
        {
            try
            {
                int pass = 0, total = 0;
                for (int r = 0; r < Vars.Length; r++)
                {
                    int v = TwoDecrees.ReadInt(Vars[r], Lo, Hi);
                    if (v == int.MinValue) v = 0;
                    int expect = TierIndexFor(v, midGate, highGate);
                    int luaTier = -1;
                    for (int t = 0; t < TierSuffixes.Length; t++)
                        if (OiLua.IsTrue(TierCondition(r, t, true))) luaTier = t;   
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
                Info("[OI][region214] ②b 自检 " + (pass == total ? "PASS" : "FAIL") + " " + pass + "/" + total
                    + "（换算式求值取最高档 vs TierIndexFor）");
            }
            catch (Exception e) { Warn("[OI][region214] ②b 自检异常：" + e.GetType().Name + " — " + e.Message); }
        }


    }
}
