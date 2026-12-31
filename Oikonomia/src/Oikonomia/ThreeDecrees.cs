using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Logging;
using Suzerain.Shared;   

namespace Oikonomia
{
    













































    internal static class ThreeDecrees
    {
        
        
        

        
        internal const string RoadSigned = "BaseGame.OI_Dec_RoadSigned";
        private const string RoadTurnPrefix = "BaseGame.OI_Dec_RoadSignTurn";
        


        private static readonly string[] RoadSteps = {
            "BaseGame.OI_Dec_RoadStep1",
            "BaseGame.OI_Dec_RoadStep2",
            EconRules.RoadUpkeepTrigger
        };
        
        internal const string RoadUpkeepOn = EconRules.RoadUpkeepLatch;
        internal const int RoadCost = 4;

        
        internal const string AirshipSigned = "BaseGame.OI_Dec_AirshipSigned";
        private const string AirshipTurnPrefix = "BaseGame.OI_Dec_AirshipSignTurn";
        
        private static readonly string[] AirshipSteps = {
            "BaseGame.OI_Dec_AirshipStep1",
            EconRules.AirshipRevenueTrigger
        };
        internal const string AirshipRevenueOn = EconRules.AirshipRevenueLatch;
        internal const int AirshipCost = 3;

        
        internal const string AntitrustSigned = "BaseGame.OI_Dec_AntitrustSigned";
        private const string AntitrustTurnPrefix = "BaseGame.OI_Dec_AntitrustSignTurn";
        
        private static readonly string[] AntitrustSteps = {
            "BaseGame.OI_Dec_AntitrustStep1",
            EconRules.AntitrustFineTrigger
        };
        internal const string AntitrustFineOn = EconRules.AntitrustFineLatch;
        internal const int AntitrustCost = 2;

        
        private const string VarBudget = "BaseGame.GovernmentBudget";
        private const string VarSollist = "BaseGame.Sollist";
        private const string VarCapitalist = "BaseGame.Capitalist";
        private const string VarOpinion = "BaseGame.Public_Opinion";
        private const string VarEconomy = "BaseGame.Economy";
        private const string EdAgnland = FirstMegaCore.EdAgnland;   
        private const string EdBergia = FirstMegaCore.EdBergia;
        private const string EdGruni = FirstMegaCore.EdGruni;
        private const string EdLorren = "BaseGame.Economy_Lorren";  
        
        private const string PolicyHighway = "BaseGame.Policy_Economy_HighwayProject";
        
        private const string PolicyAirport = "BaseGame.Policy_Economy_AirportProject";

        
        
        
        private const string EdNargis = FirstMegaCore.EdNargis;
        private const string EdGelsland = FirstMegaCore.EdGelsland;
        private const string EdGreaterHolsord = FirstMegaCore.EdGreaterHolsord;

        
        
        
        
        
        
        
        
        

        
        internal const string RoadEnact =
            RoadSigned + " = true;\\n"
            + "BaseGame.GovernmentBudget -= 4;\\n"
            + "BaseGame.Sollist += 1;";

        
        internal const string AirshipEnact =
            AirshipSigned + " = true;\\n"
            + "BaseGame.GovernmentBudget -= 3;\\n"
            + "BaseGame.Capitalist += 1;";

        
        internal const string AntitrustEnact =
            AntitrustSigned + " = true;\\n"
            + "BaseGame.GovernmentBudget -= 2;\\n"
            + "BaseGame.Capitalist -= 2;\\n"
            + "BaseGame.Sollist += 1;\\n"
            + "BaseGame.Public_Opinion += 1;";

        
        
        

        private static ManualLogSource _log;
        private static bool _loggedInstall, _loggedNoMarker;
        
        private static bool _loggedRegionOff;
        
        private static bool _preCaptured;
        private static int _preBudget = int.MinValue, _preSollist = int.MinValue,
                           _preCapitalist = int.MinValue, _preOpinion = int.MinValue;

        internal static void Init(ManualLogSource log) { _log = log; }

        

        



        internal static void DeclareAll()
        {
            try
            {
                ArticyVars.DeclareBool(RoadSigned);
                ArticyVars.DeclareBool(AirshipSigned);
                ArticyVars.DeclareBool(AntitrustSigned);
                for (int b = 0; b < TwoDecrees.TurnBits; b++)
                {
                    ArticyVars.DeclareBool(RoadTurnPrefix + "B" + b);
                    ArticyVars.DeclareBool(AirshipTurnPrefix + "B" + b);
                    ArticyVars.DeclareBool(AntitrustTurnPrefix + "B" + b);
                }
                for (int i = 0; i < RoadSteps.Length; i++) ArticyVars.DeclareBool(RoadSteps[i]);
                for (int i = 0; i < AirshipSteps.Length; i++) ArticyVars.DeclareBool(AirshipSteps[i]);
                for (int i = 0; i < AntitrustSteps.Length; i++) ArticyVars.DeclareBool(AntitrustSteps[i]);
            }
            catch (Exception e)
            {
                Warn("[OI][decree3] DeclareAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        internal static void OnGameLoaded()
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                DeclareAll();
                _preCaptured = false;
                if (!_loggedInstall)
                {
                    _loggedInstall = true;
                    Info("[OI][decree3] 装载完成：法令4 签=" + OiLua.IsTrue(RoadSigned)
                        + "（登记=" + Registered(RoadTurnPrefix) + "）"
                        + " 法令5 签=" + OiLua.IsTrue(AirshipSigned)
                        + "（登记=" + Registered(AirshipTurnPrefix) + "）"
                        + " 法令6 签=" + OiLua.IsTrue(AntitrustSigned)
                        + "（登记=" + Registered(AntitrustTurnPrefix) + "）"
                        + " ｜起算闩 养护=" + OiLua.IsTrue(RoadUpkeepOn)
                        + " 飞艇收入=" + OiLua.IsTrue(AirshipRevenueOn)
                        + " 反垄断罚金=" + OiLua.IsTrue(AntitrustFineOn));
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree3] OnGameLoaded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        



        internal static void OnBeforeSign(string panelName, object panelInstance)
        {
            try
            {
                _preCaptured = false;
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                if (!TwoDecrees.IsOurPanel(panelName, panelInstance)) return;
                DeclareAll();
                _preBudget = TwoDecrees.ReadInt(VarBudget, -40, 40);
                _preSollist = TwoDecrees.ReadInt(VarSollist, -60, 60);
                _preCapitalist = TwoDecrees.ReadInt(VarCapitalist, -60, 60);
                _preOpinion = TwoDecrees.ReadInt(VarOpinion, -100, 100);
                _preCaptured = true;
            }
            catch (Exception e)
            {
                _preCaptured = false;
                Warn("[OI][decree3][sign] 签署前快照异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        


        internal static void OnSignConfirmed(string panelName, object panelInstance, object decreeArg)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                if (!TwoDecrees.IsOurPanel(panelName, panelInstance)) { _preCaptured = false; return; }
                DeclareAll();

                bool road = OiLua.IsTrue(RoadSigned);
                bool air = OiLua.IsTrue(AirshipSigned);
                bool anti = OiLua.IsTrue(AntitrustSigned);
                if (!road && !air && !anti)
                {
                    
                    
                    if (!_loggedNoMarker)
                    {
                        _loggedNoMarker = true;
                        Info("[OI][decree3][sign] 本次签署未点亮三条法令的任何签署标记 ⇒ 不是索引 4/5/6 之一"
                            + "（或 OnDecreeEnact 未执行；若你确实签了这三条之一而看到这行，请抄给开发者）");
                    }
                    _preCaptured = false;
                    return;
                }

                bool regRoad = Registered(RoadTurnPrefix);
                bool regAir = Registered(AirshipTurnPrefix);
                bool regAnti = Registered(AntitrustTurnPrefix);
                bool anyNew = (road && !regRoad) || (air && !regAir) || (anti && !regAnti);

                if (road && !regRoad) ActivateRoad("签署钩子", true);
                if (air && !regAir) ActivateAirship("签署钩子", true);
                if (anti && !regAnti) ActivateAntitrust("签署钩子", true);
                if (!anyNew)
                    Info("[OI][decree3][sign] 本次签署的法令此前已登记（重复确认，无新动作）");

                
                if (TwoDecrees.FastForwardOn())
                {
                    if (road) FastForwardRoad();
                    if (air) FastForwardAirship();
                    if (anti) FastForwardAntitrust();
                }

                _preCaptured = false;
            }
            catch (Exception e)
            {
                Warn("[OI][decree3][sign] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        




        internal static void OnTurnEnd(int turn)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                DeclareAll();

                
                if (OiLua.IsTrue(RoadSigned) && !Registered(RoadTurnPrefix)) ActivateRoad("回合末补检", false);
                if (OiLua.IsTrue(AirshipSigned) && !Registered(AirshipTurnPrefix)) ActivateAirship("回合末补检", false);
                if (OiLua.IsTrue(AntitrustSigned) && !Registered(AntitrustTurnPrefix))
                    ActivateAntitrust("回合末补检", false);

                
                AdvanceRoad(turn);
                AdvanceAirship(turn);
                AdvanceAntitrust(turn);
            }
            catch (Exception e)
            {
                Warn("[OI][decree3][turn] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void ActivateRoad(string why, bool repair)
        {
            var sb = new StringBuilder();
            bool repaired = false;
            if (repair && _preCaptured)
            {
                repaired |= RepairDelta(sb, VarBudget, _preBudget, -RoadCost, -40, 40);
                repaired |= RepairDelta(sb, VarSollist, _preSollist, +1, -60, 60);
            }
            if (!OiLua.IsTrue(RoadSigned)) { sb.Append(RoadSigned).Append(" = true; "); repaired = true; }
            int turn = TwoDecrees.ReadSignTurn();
            TwoDecrees.AppendTurnBits(sb, RoadTurnPrefix, turn);
            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree3][sign] ★ 法令4『新建并维护全国高速主干道』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + "｜预算=" + TwoDecrees.ShowInt(VarBudget, -40, 40)
                + " 索尔值=" + TwoDecrees.ShowInt(VarSollist, -60, 60)
                + "｜lua=" + OiLua.Brief(sb.ToString()));
        }

        private static void ActivateAirship(string why, bool repair)
        {
            var sb = new StringBuilder();
            bool repaired = false;
            if (repair && _preCaptured)
            {
                repaired |= RepairDelta(sb, VarBudget, _preBudget, -AirshipCost, -40, 40);
                repaired |= RepairDelta(sb, VarCapitalist, _preCapitalist, +1, -60, 60);
            }
            if (!OiLua.IsTrue(AirshipSigned)) { sb.Append(AirshipSigned).Append(" = true; "); repaired = true; }
            int turn = TwoDecrees.ReadSignTurn();
            TwoDecrees.AppendTurnBits(sb, AirshipTurnPrefix, turn);
            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree3][sign] ★ 法令5『大霍尔索德地区飞艇旅游业计划』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + "｜预算=" + TwoDecrees.ShowInt(VarBudget, -40, 40)
                + " 资本值=" + TwoDecrees.ShowInt(VarCapitalist, -60, 60)
                + "｜lua=" + OiLua.Brief(sb.ToString()));
        }

        private static void ActivateAntitrust(string why, bool repair)
        {
            var sb = new StringBuilder();
            bool repaired = false;
            if (repair && _preCaptured)
            {
                repaired |= RepairDelta(sb, VarBudget, _preBudget, -AntitrustCost, -40, 40);
                repaired |= RepairDelta(sb, VarCapitalist, _preCapitalist, -2, -60, 60);
                repaired |= RepairDelta(sb, VarSollist, _preSollist, +1, -60, 60);
                repaired |= RepairDelta(sb, VarOpinion, _preOpinion, +1, -100, 100);
            }
            if (!OiLua.IsTrue(AntitrustSigned)) { sb.Append(AntitrustSigned).Append(" = true; "); repaired = true; }
            int turn = TwoDecrees.ReadSignTurn();
            TwoDecrees.AppendTurnBits(sb, AntitrustTurnPrefix, turn);
            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree3][sign] ★ 法令6『反垄断法』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + "｜预算=" + TwoDecrees.ShowInt(VarBudget, -40, 40)
                + " 资本值=" + TwoDecrees.ShowInt(VarCapitalist, -60, 60)
                + " 索尔值=" + TwoDecrees.ShowInt(VarSollist, -60, 60)
                + " 民意=" + TwoDecrees.ShowInt(VarOpinion, -100, 100)
                + "｜lua=" + OiLua.Brief(sb.ToString()));
        }

        

        private static bool RepairDelta(StringBuilder sb, string varName, int before, int expectedDelta, int lo, int hi)
        {
            if (before == int.MinValue)
            {
                Warn("[OI][decree3][sign] 快照读不到 " + varName + "（超出扫描区间 " + lo + ".." + hi
                    + "）⇒ 跳过该项补漏（不改动）");
                return false;
            }
            int now = TwoDecrees.ReadInt(varName, lo, hi);
            if (now == int.MinValue)
            {
                Warn("[OI][decree3][sign] 复核读不到 " + varName + " ⇒ 跳过该项补漏（不改动）");
                return false;
            }
            int observed = now - before;
            int need = expectedDelta - observed;
            if (need == 0) return false;

            Warn("[OI][decree3][sign] ★ OnDecreeEnact 疑似未完整执行：" + varName
                + " 期望 " + Signed(expectedDelta) + " 实测 " + Signed(observed) + " ⇒ 补 " + Signed(need));
            sb.Append(varName).Append(need > 0 ? " += " : " -= ").Append(Math.Abs(need)).Append("; ");
            return true;
        }

        

        private static void AdvanceRoad(int turn)
        {
            if (turn <= 0) return;
            if (!OiLua.IsTrue(RoadSigned)) return;
            int signedTurn = AnchorTurn(RoadTurnPrefix, "全国高速主干道", turn);
            if (signedTurn <= 0) return;

            for (int i = 0; i < RoadSteps.Length; i++)
            {
                if (OiLua.IsTrue(RoadSteps[i])) continue;
                int due = signedTurn + (i + 1);
                if (turn < due) return;

                var sb = new StringBuilder();
                var plans = new List<NumPlan>();
                string desc;
                if (!BuildRoadStep(i, sb, plans, out desc))
                {
                    Warn("[OI][road][turn] ✘ 第 " + (i + 1) + " 步（T+" + (i + 1) + "，due=" + due
                        + "）**未应用**：数值变量读不到 ⇒ 不打闩、下回合重试｜turn=" + turn);
                    return;
                }
                sb.Append(RoadSteps[i]).Append(" = true; ");        
                bool ok = OiLua.RunInstant(sb.ToString());
                string back = VerifyPlans(plans);
                Info("[OI][road][turn] ★ 全国高速主干道 第 " + (i + 1) + " 步到期：turn=" + turn
                    + " signedTurn=" + signedTurn + " due=" + due + " run=" + ok
                    + " 效果=" + desc
                    + (back.Length > 0 ? "｜回读 " + back : "")
                    + "｜全国ed=" + TwoDecrees.ShowInt(VarEconomy, FirstMegaCore.NirEdLo, FirstMegaCore.NirEdHi)
                    + " 民意=" + TwoDecrees.ShowInt(VarOpinion, -100, 100)
                    + "｜闩回读=" + OiLua.IsTrue(RoadSteps[i])
                    + "｜lua=" + OiLua.Brief(sb.ToString()));
            }
        }

        private static void AdvanceAirship(int turn)
        {
            if (turn <= 0) return;
            if (!OiLua.IsTrue(AirshipSigned)) return;
            int signedTurn = AnchorTurn(AirshipTurnPrefix, "大霍尔索德飞艇旅游业计划", turn);
            if (signedTurn <= 0) return;

            for (int i = 0; i < AirshipSteps.Length; i++)
            {
                if (OiLua.IsTrue(AirshipSteps[i])) continue;
                int due = signedTurn + (i + 1);
                if (turn < due) return;

                var sb = new StringBuilder();
                var plans = new List<NumPlan>();
                string desc;
                if (!BuildAirshipStep(i, sb, plans, out desc))
                {
                    Warn("[OI][air][turn] ✘ 第 " + (i + 1) + " 步（T+" + (i + 1) + "，due=" + due
                        + "）**未应用**：数值变量读不到 ⇒ 不打闩、下回合重试｜turn=" + turn);
                    return;
                }
                sb.Append(AirshipSteps[i]).Append(" = true; ");
                bool ok = OiLua.RunInstant(sb.ToString());
                string back = VerifyPlans(plans);
                Info("[OI][air][turn] ★ 大霍尔索德飞艇旅游业计划 第 " + (i + 1) + " 步到期：turn=" + turn
                    + " signedTurn=" + signedTurn + " due=" + due + " run=" + ok
                    + " 效果=" + desc
                    + (back.Length > 0 ? "｜回读 " + back : "")
                    + "｜民意=" + TwoDecrees.ShowInt(VarOpinion, -100, 100)
                    + "｜闩回读=" + OiLua.IsTrue(AirshipSteps[i])
                    + "｜lua=" + OiLua.Brief(sb.ToString()));
            }
        }

        private static void AdvanceAntitrust(int turn)
        {
            if (turn <= 0) return;
            if (!OiLua.IsTrue(AntitrustSigned)) return;
            int signedTurn = AnchorTurn(AntitrustTurnPrefix, "反垄断法", turn);
            if (signedTurn <= 0) return;

            for (int i = 0; i < AntitrustSteps.Length; i++)
            {
                if (OiLua.IsTrue(AntitrustSteps[i])) continue;
                int due = signedTurn + (i + 1);
                if (turn < due) return;

                var sb = new StringBuilder();
                var plans = new List<NumPlan>();
                string desc;
                if (!BuildAntitrustStep(i, sb, plans, out desc))
                {
                    Warn("[OI][anti][turn] ✘ 第 " + (i + 1) + " 步（T+" + (i + 1) + "，due=" + due
                        + "）**未应用**：数值变量读不到 ⇒ 不打闩、下回合重试｜turn=" + turn);
                    return;
                }
                sb.Append(AntitrustSteps[i]).Append(" = true; ");
                bool ok = OiLua.RunInstant(sb.ToString());
                string back = VerifyPlans(plans);
                Info("[OI][anti][turn] ★ 反垄断法 第 " + (i + 1) + " 步到期：turn=" + turn
                    + " signedTurn=" + signedTurn + " due=" + due + " run=" + ok
                    + " 效果=" + desc
                    + (back.Length > 0 ? "｜回读 " + back : "")
                    + "｜预算=" + TwoDecrees.ShowInt(VarBudget, -40, 40)
                    + "｜闩回读=" + OiLua.IsTrue(AntitrustSteps[i])
                    + "｜lua=" + OiLua.Brief(sb.ToString()));
            }
        }

        

        private static int AnchorTurn(string turnPrefix, string label, int turn)
        {
            int signedTurn = TwoDecrees.ReadTurnBits(turnPrefix);
            if (signedTurn > 0) return signedTurn;

            Warn("[OI][decree3][turn] " + label + " 已签但回合号读不到 ⇒ 以当前 turn=" + turn
                + " 作锚（延迟效果可能整体晚一回合）");
            var sb0 = new StringBuilder();
            TwoDecrees.AppendTurnBits(sb0, turnPrefix, turn);
            OiLua.RunInstant(sb0.ToString());
            return turn;
        }

        

        

        private static bool BuildRoadStep(int i, StringBuilder sb, List<NumPlan> plans, out string desc)
        {
            desc = "";
            if (i == 0) { desc = "（仅推进闩）"; return true; }

            if (i == 1)
            {
                
                sb.Append(VarEconomy).Append(" += 1; ");
                var parts = new StringBuilder();
                if (!AddNewRegion(sb, plans, EdGreaterHolsord, +1, parts)) return false;
                if (!AddNewRegion(sb, plans, EdGelsland, +1, parts)) return false;
                if (!AddNewRegion(sb, plans, EdNargis, +1, parts)) return false;
                desc = "全国ED+1；" + parts;
                return true;
            }

            
            sb.Append(VarEconomy).Append(" += 1; ");
            sb.Append(EdAgnland).Append(" += 1; ");
            sb.Append(EdBergia).Append(" += 1; ");
            sb.Append(EdGruni).Append(" += 1; ");
            sb.Append(EdLorren).Append(" += 1; ");
            sb.Append(VarOpinion).Append(" += 1; ");

            
            bool h3 = SafeTrue(PolicyHighway + " == true");
            if (h3)
            {
                sb.Append(VarEconomy).Append(" += 1; ");
                Info("[OI][road][synergy] H-3 已成网 ⇒ 全国 ED 追加 +1（" + PolicyHighway + " == true）");
            }
            else
            {
                Info("[OI][road][synergy] H-3 未建成 ⇒ 全国 ED 不追加（" + PolicyHighway + " != true）");
            }
            desc = "全国ED+1；阿格兰+1；贝吉亚+1；格鲁尼+1；洛伦+1；民意+1；成网加成=" + (h3 ? "全国ED+1" : "无");
            return true;
        }

        
        private static bool BuildAirshipStep(int i, StringBuilder sb, List<NumPlan> plans, out string desc)
        {
            desc = "";
            if (i == 0) { desc = "（仅推进闩）"; return true; }

            
            var parts = new StringBuilder();
            if (!AddNewRegion(sb, plans, EdGreaterHolsord, +2, parts)) return false;
            sb.Append(VarOpinion).Append(" += 1; ");

            bool airport = SafeTrue(PolicyAirport + " == true");
            if (airport)
            {
                if (!AddNewRegion(sb, plans, EdGreaterHolsord, +1, parts)) return false;
                Info("[OI][air][synergy] 机场已建成 ⇒ 大霍尔索德 ED 追加 +1（" + PolicyAirport + " == true）");
            }
            else
            {
                Info("[OI][air][synergy] 机场未建成 ⇒ 大霍尔索德 ED 不追加（" + PolicyAirport + " != true）");
            }
            desc = "大霍尔索德ED+2" + (airport ? "(+1 换乘)" : "") + "；民意+1｜" + parts;
            return true;
        }

        
        private static bool BuildAntitrustStep(int i, StringBuilder sb, List<NumPlan> plans, out string desc)
        {
            desc = "";
            if (i == 0) { desc = "（仅推进闩）"; return true; }

            
            
            
            
            
            
            sb.Append(VarBudget).Append(" += 2; ");
            desc = "政府预算+2（首例判决与和解金）";
            return true;
        }

        

        
        internal sealed class NumPlan
        {
            internal string Var;
            internal int Before;
            internal int Want;
            internal string Label;
        }

        







        internal static bool AddNewRegion(StringBuilder sb, List<NumPlan> plans, string var, int delta,
                                         StringBuilder note)
        {
            bool regionsOn;
            try { regionsOn = EconomyConfig.NewRegionsEnabledOn; } catch { regionsOn = false; }
            if (!regionsOn)
            {
                if (!_loggedRegionOff)
                {
                    _loggedRegionOff = true;
                    Info("[OI][decree3] 三地区系统关闭（cfg [NewRegions] Enabled=false）⇒ 两个法令的"
                        + "三个新地区 ED 一律不写（本行只打一次）");
                }
                note.Append("（三地区系统关闭：跳过 ").Append(var).Append("）");
                return true;                       
            }

            EnsureName(var);                       

            
            int cur = TwoDecrees.ReadInt(var, FirstMegaCore.NewRegLo, FirstMegaCore.NewRegHi);
            if (cur == int.MinValue)
            {
                
                try { Regions214.EnsureInit(); } catch { }
                cur = TwoDecrees.ReadInt(var, FirstMegaCore.NewRegLo, FirstMegaCore.NewRegHi);
            }
            if (cur == int.MinValue) return false; 

            int want = cur + delta;
            plans.Add(new NumPlan { Var = var, Before = cur, Want = want, Label = var });
            note.Append(ShortRegion(var)).Append(' ').Append(cur).Append('→').Append(want).Append("；");
            sb.Append(FirstMegaCore.NumInstr(var, want));   
            return true;
        }

        
        internal static string VerifyPlans(List<NumPlan> plans)
        {
            if (plans == null || plans.Count == 0) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < plans.Count; i++)
            {
                var p = plans[i];
                if (sb.Length > 0) sb.Append("｜");
                int back = TwoDecrees.ReadInt(p.Var, FirstMegaCore.NewRegLo, FirstMegaCore.NewRegHi);
                sb.Append(ShortRegion(p.Var)).Append(' ')
                  .Append(p.Before).Append("→")
                  .Append(back == int.MinValue ? "?" : back.ToString())
                  .Append(back == p.Want ? " ✓" : " ✘(期望 " + p.Want + ")");
            }
            return sb.ToString();
        }

        
        internal static string ShortRegion(string var)
        {
            if (var == EdGreaterHolsord) return "大霍尔索德";
            if (var == EdGelsland) return "盖尔斯兰";
            if (var == EdNargis) return "纳尔吉斯";
            return var ?? "?";
        }

        


        private static bool EnsureName(string name)
        {
            try
            {
                bool asked;
                if (ArticyVars.InEngineNameTable(name, out asked)) return true;   
                if (asked) return ArticyVars.DeclareBool(name);                    
                bool declared;
                if (ArticyVars.TryIsDeclared(name, out declared) && declared) return true;
                return ArticyVars.DeclareBool(name);
            }
            catch { return false; }
        }

        

        private static void FastForwardRoad()
        {
            try
            {
                var sb = new StringBuilder();
                var plans = new List<NumPlan>();
                int applied = 0;
                for (int i = 0; i < RoadSteps.Length; i++)
                {
                    if (OiLua.IsTrue(RoadSteps[i])) continue;
                    string desc;
                    if (!BuildRoadStep(i, sb, plans, out desc))
                    {
                        Warn("[OI][road][debug] 快速推进：第 " + (i + 1) + " 步读不到数值变量 ⇒ 中止");
                        return;
                    }
                    sb.Append(RoadSteps[i]).Append(" = true; ");
                    applied++;
                }
                if (applied == 0) { Info("[OI][road][debug] 快速推进：全部步已置闩（幂等跳过）"); return; }
                bool ok = OiLua.RunInstant(sb.ToString());
                Warn("[OI][road][debug] 快速推进已启用：全国高速主干道 T+2/T+3 已立即应用并置闩"
                    + "（步骤数=" + applied + " run=" + ok + "）"
                    + "｜回读=" + VerifyPlans(plans));
            }
            catch (Exception e) { Warn("[OI][road][debug] 快速推进异常（已吞）：" + e.GetType().Name + ": " + e.Message); }
        }

        private static void FastForwardAirship()
        {
            try
            {
                var sb = new StringBuilder();
                var plans = new List<NumPlan>();
                int applied = 0;
                for (int i = 0; i < AirshipSteps.Length; i++)
                {
                    if (OiLua.IsTrue(AirshipSteps[i])) continue;
                    string desc;
                    if (!BuildAirshipStep(i, sb, plans, out desc))
                    {
                        Warn("[OI][air][debug] 快速推进：第 " + (i + 1) + " 步读不到数值变量 ⇒ 中止");
                        return;
                    }
                    sb.Append(AirshipSteps[i]).Append(" = true; ");
                    applied++;
                }
                if (applied == 0) { Info("[OI][air][debug] 快速推进：全部步已置闩（幂等跳过）"); return; }
                bool ok = OiLua.RunInstant(sb.ToString());
                Warn("[OI][air][debug] 快速推进已启用：飞艇旅游业计划 T+2 已立即应用并置闩"
                    + "（步骤数=" + applied + " run=" + ok + "）｜回读=" + VerifyPlans(plans));
            }
            catch (Exception e) { Warn("[OI][air][debug] 快速推进异常（已吞）：" + e.GetType().Name + ": " + e.Message); }
        }

        private static void FastForwardAntitrust()
        {
            try
            {
                var sb = new StringBuilder();
                var plans = new List<NumPlan>();
                int applied = 0;
                for (int i = 0; i < AntitrustSteps.Length; i++)
                {
                    if (OiLua.IsTrue(AntitrustSteps[i])) continue;
                    string desc;
                    if (!BuildAntitrustStep(i, sb, plans, out desc)) return;
                    sb.Append(AntitrustSteps[i]).Append(" = true; ");
                    applied++;
                }
                if (applied == 0) { Info("[OI][anti][debug] 快速推进：全部步已置闩（幂等跳过）"); return; }
                bool ok = OiLua.RunInstant(sb.ToString());
                Warn("[OI][anti][debug] 快速推进已启用：反垄断法 T+2 回款已立即应用并置闩"
                    + "（步骤数=" + applied + " run=" + ok + "）");
            }
            catch (Exception e) { Warn("[OI][anti][debug] 快速推进异常（已吞）：" + e.GetType().Name + ": " + e.Message); }
        }

        

        
        private static bool Registered(string turnPrefix)
        {
            try { return TwoDecrees.ReadTurnBits(turnPrefix) > 0; } catch { return false; }
        }

        
        private static bool SafeTrue(string expr)
        {
            try { return OiLua.IsTrue(expr); } catch { return false; }
        }

        private static string Signed(int v) { return v > 0 ? "+" + v : v.ToString(); }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
    }
}
