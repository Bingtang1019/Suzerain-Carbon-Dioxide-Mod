using System;
using System.Collections.Generic;

namespace Oikonomia
{
    































    internal static class ThreeMoreDecreeCore
    {
        
        
        
        internal const int CapitalIndex = 11;      
        internal const int WorkersIndex = 12;      
        internal const int CleanEnergyIndex = 13;  

        
        internal static readonly int[] Indices = { CapitalIndex, WorkersIndex, CleanEnergyIndex };

        
        
        

        
        internal const string CapitalSigned = "BaseGame.OI_Dec_CapitalSigned";
        internal const string CapitalTurnPrefix = "BaseGame.OI_Dec_CapitalSignTurn";
        
        internal const string CapitalSynergyLatch = "BaseGame.OI_Dec_CapitalSynergyOn";

        
        internal const string WorkersSigned = "BaseGame.OI_Dec_WorkersSigned";
        internal const string WorkersTurnPrefix = "BaseGame.OI_Dec_WorkersSignTurn";
        
        internal const string WorkersDowngradeLatch = "BaseGame.OI_Dec_WorkersDowngradeOn";

        
        internal const string CleanEnergySigned = "BaseGame.OI_Dec_CleanEnergySigned";
        internal const string CleanEnergyTurnPrefix = "BaseGame.OI_Dec_CleanEnergySignTurn";
        

        internal static readonly string[] CleanEnergySteps = {
            "BaseGame.OI_Dec_CleanEnergyStep1",
            "BaseGame.OI_Dec_CleanEnergyStep2",
        };
        
        internal const string CleanEnergySynergyLatch = "BaseGame.OI_Dec_CleanEnergySynergyOn";

        
        internal static string[] AllDeclaredBools()
        {
            var a = new List<string>();
            a.Add(CapitalSigned);
            a.Add(CapitalSynergyLatch);
            a.Add(WorkersSigned);
            a.Add(WorkersDowngradeLatch);
            a.Add(CleanEnergySigned);
            a.Add(CleanEnergySynergyLatch);
            for (int b = 0; b < TurnBits; b++)
            {
                a.Add(CapitalTurnPrefix + "B" + b);
                a.Add(WorkersTurnPrefix + "B" + b);
                a.Add(CleanEnergyTurnPrefix + "B" + b);
            }
            for (int i = 0; i < CleanEnergySteps.Length; i++) a.Add(CleanEnergySteps[i]);
            return a.ToArray();
        }

        



        internal const int TurnBits = 7;

        
        
        
        

        internal const string SitCapitalControls = "BaseGame.Situation_Economy_CapitalControls";
        internal const string SitExpandedWorkersComp = "BaseGame.Situation_Economy_ExpandedWorkersCompensation";
        internal const string SitPowerGridModernization = "BaseGame.Situation_Economy_PowerGridModernization";
        
        internal const string SitPowerSupplyRestricted = "BaseGame.Situation_Economy_PowerSupply_Restricted";
        
        internal const string SitPowerSupplyAdequate = "BaseGame.Situation_Economy_PowerSupply_Adequate";
        
        internal const string SitPowerSupplySurplus = "BaseGame.Situation_Economy_PowerSupply_Surplus";
        internal const string SitLarenDamLow = "BaseGame.Situation_Economy_LarenDam_LowGeneration";
        internal const string SitSollDamMedium = "BaseGame.Situation_Economy_SollDam_MediumGeneration";
        internal const string SitValgenDamMedium = "BaseGame.Situation_Economy_ValgenDam_MediumGeneration";

        internal static string CapitalControlsSituation { get { return SitCapitalControls; } }
        internal static string WorkersCompSituation { get { return SitExpandedWorkersComp; } }
        internal static string PowerGridSituation { get { return SitPowerGridModernization; } }

        
        internal static string PowerRestrictedSituation { get { return SitPowerSupplyRestricted; } }
        internal static string PowerAdequateSituation { get { return SitPowerSupplyAdequate; } }
        internal static string PowerSurplusSituation { get { return SitPowerSupplySurplus; } }

        
        internal static string[] OpeningSituationVars()
        {
            return new[]
            {
                SitLarenDamLow,
                SitSollDamMedium,
                SitValgenDamMedium,
                SitPowerSupplyAdequate,
            };
        }

        
        internal static readonly string[] OpeningSituationTitles =
        {
            "拉伦大坝：发电量低",
            "索尔大坝：发电量中",
            "瓦尔根大坝：发电量中",
            "全国电力供应：充足",
        };

        


        internal static string[] AllSituationSwitchVars()
        {
            return new[]
            {
                SitCapitalControls,
                SitExpandedWorkersComp,
                SitPowerGridModernization,
                SitPowerSupplyRestricted,
                SitPowerSupplyAdequate,
                SitPowerSupplySurplus,
                SitLarenDamLow,
                SitSollDamMedium,
                SitValgenDamMedium,
            };
        }

        
        
        

        
        internal const int CapitalBudget = 0;
        internal const int CapitalUnrest = +1;
        internal const int CapitalOpinion = -1;
        internal const int CapitalBludish = 0;
        internal const int CapitalEconomy = -1;
        internal const int CapitalGreaterHolsord = -1;
        internal const int CapitalLorren = -1;
        
        internal const int CapitalSynergyEconomy = +2;

        
        internal const int WorkersBudget = -1;
        internal const int WorkersUnrest = -2;
        internal const int WorkersOpinion = +2;
        internal const int WorkersBludish = +1;
        internal const int WorkersEconomy = -1;
        internal const int WorkersLorren = +1;
        internal const int WorkersBergia = +1;

        
        internal const int CleanBudget = -2;
        internal const int CleanUnrest = -1;
        internal const int CleanOpinion = +1;
        internal const int CleanBludish = +1;
        
        internal const int CleanEconomyImmediate = 0;
        
        internal const int CleanEconomyLate = +2;
        
        internal const int CleanEconomySynergy = +1;
        internal const int CleanGruni = +1;
        internal const int CleanNargis = +1;
        internal const int CleanBergia = +1;
        internal const int CleanGelsland = +1;

        
        
        

        
        internal static readonly string[] RegionsOriginal = {
            "BaseGame.Economy_Agnland",
            "BaseGame.Economy_Bergia",
            "BaseGame.Economy_Gruni",
            "BaseGame.Economy_Lorren",
        };

        
        internal static readonly string[] RegionsNew = {
            "BaseGame.Economy_Nargis",
            "BaseGame.Economy_Gelsland",
            "BaseGame.Economy_GreaterHolsord",
        };

        

        internal static int[] RegionDeltas(int decreeIndex)
        {
            switch (decreeIndex)
            {
                case CapitalIndex:
                    
                    return new[] { 0, 0, 0, CapitalLorren, 0, 0, CapitalGreaterHolsord };
                case WorkersIndex:
                    
                    return new[] { 0, WorkersBergia, 0, WorkersLorren, 0, 0, 0 };
                case CleanEnergyIndex:
                    
                    return new[] { 0, CleanBergia, CleanGruni, 0, CleanNargis, CleanGelsland, 0 };
                default:
                    return null;
            }
        }

        
        internal static readonly string[] RegionsAll = {
            "BaseGame.Economy_Agnland",
            "BaseGame.Economy_Bergia",
            "BaseGame.Economy_Gruni",
            "BaseGame.Economy_Lorren",
            "BaseGame.Economy_Nargis",
            "BaseGame.Economy_Gelsland",
            "BaseGame.Economy_GreaterHolsord",
        };

        
        internal static bool IsNewRegion(string varName)
        {
            for (int i = 0; i < RegionsNew.Length; i++)
                if (string.Equals(RegionsNew[i], varName, StringComparison.Ordinal)) return true;
            return false;
        }

        

        internal static List<KeyValuePair<string, int>> OnEnactRegionVars(int decreeIndex)
        {
            var list = new List<KeyValuePair<string, int>>();
            int[] d = RegionDeltas(decreeIndex);
            if (d == null) return list;
            for (int i = 0; i < RegionsAll.Length; i++)
            {
                if (d[i] == 0) continue;
                if (IsNewRegion(RegionsAll[i])) continue;   
                list.Add(new KeyValuePair<string, int>(RegionsAll[i], d[i]));
            }
            return list;
        }

        
        internal static List<KeyValuePair<string, int>> NewRegionVars(int decreeIndex)
        {
            var list = new List<KeyValuePair<string, int>>();
            int[] d = RegionDeltas(decreeIndex);
            if (d == null) return list;
            for (int i = 0; i < RegionsAll.Length; i++)
            {
                if (d[i] == 0) continue;
                if (!IsNewRegion(RegionsAll[i])) continue;
                list.Add(new KeyValuePair<string, int>(RegionsAll[i], d[i]));
            }
            return list;
        }

        
        
        

        
        internal const string CondGlobalTradeWar = "BaseGame.Situation_Economy_GlobalTradeWar == true";
        

        internal static readonly string[] RecessionProxies = {
            "BaseGame.Situation_Economy_ProductionStagnation == true",
            "BaseGame.Situation_Economy_MarketsCrash == true",
            "BaseGame.Situation_Economy_DebtCrisis == true",
        };

        
        internal const string CondNationwideRevolt = "BaseGame.Situation_Order_Nationwide_Revolt == true";
        

        internal const string CondNationwideProtests = "BaseGame.Situation_Order_Nationwide_Protests == true";
        
        internal const string CondUnemploymentCrisis = "BaseGame.Situation_Economy_UnemploymentCrisis == true";
        
        internal const string CondUnemploymentWage = "BaseGame.Situation_Welfare_UnemploymentWage == true";
        
        internal const string CondLorrenInvestment = "BaseGame.Policy_Economy_RegionalInvestment_Lorren == true";
        
        internal const string CondRailwayProject = "BaseGame.Policy_Economy_RailwayProject == true";

        
        
        

        
        internal enum CondTri { Unknown = 0, False = 1, True = 2 }

        
        internal delegate CondTri CondReader(string expr);

        
        internal static CondTri Or(CondReader read, string[] exprs)
        {
            bool unknown = false;
            for (int i = 0; i < exprs.Length; i++)
            {
                CondTri v = read(exprs[i]);
                if (v == CondTri.True) return CondTri.True;
                if (v == CondTri.Unknown) unknown = true;
            }
            return unknown ? CondTri.Unknown : CondTri.False;
        }

        



        internal static bool CapitalSynergyOn(CondReader read)
        {
            return CrisisState(read) == CondTri.True;
        }

        
        internal static CondTri CrisisState(CondReader read)
        {
            var exprs = new string[1 + RecessionProxies.Length];
            exprs[0] = CondGlobalTradeWar;
            Array.Copy(RecessionProxies, 0, exprs, 1, RecessionProxies.Length);
            return Or(read, exprs);
        }

        



        internal static bool CleanEnergySynergyOn(CondReader read)
        {
            return Or(read, new[] { CondLorrenInvestment, CondRailwayProject }) == CondTri.True;
        }

        
        internal struct BoolWrite
        {
            internal string Var;
            internal bool Value;
            internal string Why;
            internal BoolWrite(string v, bool w, string why) { Var = v; Value = w; Why = why; }
        }

        





        internal static List<BoolWrite> WorkersDowngradePlan(CondReader read)
        {
            var list = new List<BoolWrite>();
            if (read(CondNationwideRevolt) == CondTri.True)
            {
                list.Add(new BoolWrite("BaseGame.Situation_Order_Nationwide_Revolt", false,
                    "全国起义（红 High）⇒ 降级：关掉"));
                list.Add(new BoolWrite("BaseGame.Situation_Order_Nationwide_Protests", true,
                    "全国范围的和平抗议（黄 Medium）⇒ 降级：打开"));
            }
            if (read(CondUnemploymentCrisis) == CondTri.True)
            {
                list.Add(new BoolWrite("BaseGame.Situation_Economy_UnemploymentCrisis", false,
                    "失业危机（红 High）⇒ 降级：关掉"));
                list.Add(new BoolWrite("BaseGame.Situation_Welfare_UnemploymentWage", true,
                    "失业工资津贴（绿 Low）⇒ 降级：打开"));
            }
            return list;
        }

        



        internal static List<BoolWrite> PowerSurplusWrites()
        {
            return new List<BoolWrite>
            {
                new BoolWrite(SitPowerSupplyRestricted, false, "电力三档：关掉『限制』(红)"),
                new BoolWrite(SitPowerSupplyAdequate, false, "电力三档：关掉『充足』(黄)"),
                new BoolWrite(SitPowerSupplySurplus, true, "电力三档：打开『溢出』(绿)"),
            };
        }

        
        
        

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            Same(errs, "索引 11 预算", CapitalBudget, 0);
            Same(errs, "索引 11 动乱", CapitalUnrest, +1);
            Same(errs, "索引 11 民意", CapitalOpinion, -1);
            Same(errs, "索引 11 布尔德民意", CapitalBludish, 0);
            Same(errs, "索引 11 ED", CapitalEconomy, -1);
            Same(errs, "索引 11 大霍尔索德", CapitalGreaterHolsord, -1);
            Same(errs, "索引 11 洛伦", CapitalLorren, -1);
            Same(errs, "索引 11 联动 ED", CapitalSynergyEconomy, +2);

            Same(errs, "索引 12 预算", WorkersBudget, -1);
            Same(errs, "索引 12 动乱", WorkersUnrest, -2);
            Same(errs, "索引 12 民意", WorkersOpinion, +2);
            Same(errs, "索引 12 布尔德民意", WorkersBludish, +1);
            Same(errs, "索引 12 ED", WorkersEconomy, -1);
            Same(errs, "索引 12 洛伦", WorkersLorren, +1);
            Same(errs, "索引 12 贝吉亚", WorkersBergia, +1);

            Same(errs, "索引 13 预算", CleanBudget, -2);
            Same(errs, "索引 13 动乱", CleanUnrest, -1);
            Same(errs, "索引 13 民意", CleanOpinion, +1);
            Same(errs, "索引 13 布尔德民意", CleanBludish, +1);
            Same(errs, "索引 13 短期 ED", CleanEconomyImmediate, 0);
            Same(errs, "索引 13 后期 ED", CleanEconomyLate, +2);
            Same(errs, "索引 13 联动 ED", CleanEconomySynergy, +1);
            Same(errs, "索引 13 格鲁尼", CleanGruni, +1);
            Same(errs, "索引 13 纳尔吉斯", CleanNargis, +1);
            Same(errs, "索引 13 贝吉亚", CleanBergia, +1);
            Same(errs, "索引 13 盖尔斯兰", CleanGelsland, +1);

            
            int[] c = RegionDeltas(CapitalIndex);
            int[] w = RegionDeltas(WorkersIndex);
            int[] e = RegionDeltas(CleanEnergyIndex);
            if (c == null || w == null || e == null)
            {
                errs.Add("RegionDeltas 有三条里的一条返回 null");
            }
            else
            {
                int[] wantC = { 0, 0, 0, -1, 0, 0, -1 };
                int[] wantW = { 0, +1, 0, +1, 0, 0, 0 };
                int[] wantE = { 0, +1, +1, 0, +1, +1, 0 };
                ArrSame(errs, "索引 11 七地区", c, wantC);
                ArrSame(errs, "索引 12 七地区", w, wantW);
                ArrSame(errs, "索引 13 七地区", e, wantE);
                
                if (RegionsAll.Length != 7) errs.Add("RegionsAll 长度=" + RegionsAll.Length + "（应 7）");
                if (RegionsOriginal.Length != 4) errs.Add("RegionsOriginal 长度=" + RegionsOriginal.Length + "（应 4）");
                if (RegionsNew.Length != 3) errs.Add("RegionsNew 长度=" + RegionsNew.Length + "（应 3）");
                for (int i = 0; i < 4 && i < RegionsAll.Length; i++)
                    if (!string.Equals(RegionsAll[i], RegionsOriginal[i], StringComparison.Ordinal))
                        errs.Add("RegionsAll[" + i + "]=" + RegionsAll[i] + " 与原版四地区顺序不一致");
                for (int i = 0; i < 3 && 4 + i < RegionsAll.Length; i++)
                    if (!string.Equals(RegionsAll[4 + i], RegionsNew[i], StringComparison.Ordinal))
                        errs.Add("RegionsAll[" + (4 + i) + "]=" + RegionsAll[4 + i] + " 与 RegionNew 顺序不一致");
            }

            
            for (int k = 0; k < Indices.Length; k++)
            {
                List<KeyValuePair<string, int>> onEnact = OnEnactRegionVars(Indices[k]);
                for (int i = 0; i < onEnact.Count; i++)
                    if (IsNewRegion(onEnact[i].Key))
                        errs.Add("索引 " + Indices[k] + " 的 OnDecreeEnact 地区里有**新地区** " + onEnact[i].Key
                            + " ⇒ 在 `_Variables` 里不存在 ⇒ 静默失效");
            }

            
            var seen = new HashSet<string>(StringComparer.Ordinal);
            string[] bools = AllDeclaredBools();
            for (int i = 0; i < bools.Length; i++)
            {
                if (!seen.Add(bools[i])) errs.Add("自造布尔重名：" + bools[i]);
                string why;
                if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(bools[i], out why)))
                    errs.Add("自造布尔形态致命：" + bools[i] + " ⇒ " + why);
            }

            
            CondReader none = x => CondTri.False;
            CondReader allUnknown = x => CondTri.Unknown;
            CondReader tradeWar = x => x == CondGlobalTradeWar ? CondTri.True : CondTri.False;
            CondReader stagnation = x => x == RecessionProxies[0] ? CondTri.True : CondTri.False;
            if (CapitalSynergyOn(none)) errs.Add("危机判定：全假时应为「不触发」");
            if (CapitalSynergyOn(allUnknown)) errs.Add("危机判定：全未知时应为「不触发」（fail-closed）");
            if (!CapitalSynergyOn(tradeWar)) errs.Add("危机判定：贸易战为真时应触发");
            if (!CapitalSynergyOn(stagnation)) errs.Add("危机判定：生产停滞为真时应触发");
            if (CrisisState(tradeWar) != CondTri.True) errs.Add("CrisisState(贸易战) 应为 True");
            if (CrisisState(allUnknown) != CondTri.Unknown) errs.Add("CrisisState(全未知) 应为 Unknown");
            if (CrisisState(none) != CondTri.False) errs.Add("CrisisState(全假) 应为 False");

            if (CleanEnergySynergyOn(none)) errs.Add("清洁能源联动：全假时应为「不触发」");
            if (CleanEnergySynergyOn(allUnknown)) errs.Add("清洁能源联动：全未知时应为「不触发」");
            if (!CleanEnergySynergyOn(x => x == CondLorrenInvestment ? CondTri.True : CondTri.False))
                errs.Add("清洁能源联动：对洛伦的投资为真时应触发");
            if (!CleanEnergySynergyOn(x => x == CondRailwayProject ? CondTri.True : CondTri.False))
                errs.Add("清洁能源联动：L-1 为真时应触发");

            
            List<BoolWrite> d0 = WorkersDowngradePlan(none);
            if (d0.Count != 0) errs.Add("降级：两条红词条都不在时不应写（写=" + d0.Count + "）");
            List<BoolWrite> dU = WorkersDowngradePlan(allUnknown);
            if (dU.Count != 0) errs.Add("降级：读不到时不应写（写=" + dU.Count + "）");
            List<BoolWrite> dR = WorkersDowngradePlan(x => x == CondNationwideRevolt ? CondTri.True : CondTri.False);
            if (dR.Count != 2) errs.Add("降级：只有起义时应写 2 条（写=" + dR.Count + "）");
            else if (dR[0].Var != "BaseGame.Situation_Order_Nationwide_Revolt" || dR[0].Value
                  || dR[1].Var != "BaseGame.Situation_Order_Nationwide_Protests" || !dR[1].Value)
                errs.Add("降级：起义那条的开关对不对（应 关 Revolt / 开 Protests）");
            List<BoolWrite> dE = WorkersDowngradePlan(x => x == CondUnemploymentCrisis ? CondTri.True : CondTri.False);
            if (dE.Count != 2) errs.Add("降级：只有失业危机时应写 2 条（写=" + dE.Count + "）");
            else if (dE[0].Var != "BaseGame.Situation_Economy_UnemploymentCrisis" || dE[0].Value
                  || dE[1].Var != "BaseGame.Situation_Welfare_UnemploymentWage" || !dE[1].Value)
                errs.Add("降级：失业危机那条的开关对不对（应 关 UnemploymentCrisis / 开 UnemploymentWage）");

            
            List<BoolWrite> p = PowerSurplusWrites();
            if (p.Count != 3) errs.Add("电力三档切换应写 3 个变量（实际 " + p.Count + "）");
            else
            {
                int trues = 0;
                for (int i = 0; i < p.Count; i++)
                {
                    if (p[i].Value) trues++;
                    if (p[i].Var.IndexOf("Situation_Economy_PowerSupply_", StringComparison.Ordinal) < 0)
                        errs.Add("电力三档变量名不对：" + p[i].Var);
                }
                if (trues != 1) errs.Add("电力三档切换后应恰好 1 条为真（实际 " + trues + "）");
            }

            
            string[] open = OpeningSituationVars();
            if (open.Length != 4) errs.Add("开局词条数=" + open.Length + "（应 4）");
            for (int i = 0; i < open.Length; i++)
                if (string.IsNullOrEmpty(open[i])) errs.Add("开局词条第 " + (i + 1) + " 条的开关变量名为空");

            
            {
                string[] sw = AllSituationSwitchVars();
                if (sw.Length != 9) errs.Add("新词条开关数=" + sw.Length + "（应 9）");
                var seenSw = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < sw.Length; i++)
                {
                    if (!seenSw.Add(sw[i])) errs.Add("新词条开关重名：" + sw[i]);
                    if (sw[i].IndexOf("BaseGame.Situation_", StringComparison.Ordinal) != 0)
                        errs.Add("新词条开关名不是 BaseGame.Situation_* 形态：" + sw[i]);
                    string whySw;
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(sw[i], out whySw)))
                        errs.Add("新词条开关形态致命：" + sw[i] + " ⇒ " + whySw);
                }
                
                for (int i = 0; i < open.Length; i++)
                    if (!seenSw.Contains(open[i])) errs.Add("开局词条 " + open[i] + " 不在新词条开关清单里");
            }

            
            if (CleanEnergySteps.Length != 2) errs.Add("索引 13 的 Steps 长度=" + CleanEnergySteps.Length + "（应 2 = T+1 空槽 + T+2）");

            return errs;
        }

        private static void Same(List<string> errs, string what, int got, int want)
        {
            if (got != want) errs.Add(what + "=" + got + "（人类 2026-12-26 给的是 " + want + "）");
        }

        private static void ArrSame(List<string> errs, string what, int[] got, int[] want)
        {
            if (got == null || got.Length != want.Length)
            {
                errs.Add(what + " 长度=" + (got == null ? "null" : got.Length.ToString()) + "（应 " + want.Length + "）");
                return;
            }
            for (int i = 0; i < want.Length; i++)
                if (got[i] != want[i])
                    errs.Add(what + " 第 " + (i + 1) + " 格=" + got[i] + "（应 " + want[i] + "）");
        }
    }
}
