using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Logging;
using Suzerain.Shared;   

namespace Oikonomia
{
    

































    internal static class ThreeMoreDecrees
    {
        
        
        
        
        
        
        
        
        
        

        

        internal static readonly string CapitalEnact =
            ThreeMoreDecreeCore.CapitalSigned + " = true;\\n"
            + TwoDecrees_UnrestDelta(ThreeMoreDecreeCore.CapitalUnrest)
            + TwoDecrees_OpinionDelta(ThreeMoreDecreeCore.CapitalOpinion)
            + TwoDecrees_EconomyDelta(ThreeMoreDecreeCore.CapitalEconomy)
            + RegionDeltaLine(ThreeMoreDecreeCore.CapitalIndex)
            + ThreeMoreDecreeCore.SitCapitalControls + " = true;";

        

        internal static readonly string WorkersEnact =
            ThreeMoreDecreeCore.WorkersSigned + " = true;\\n"
            + BudgetDelta(ThreeMoreDecreeCore.WorkersBudget)
            + TwoDecrees_UnrestDelta(ThreeMoreDecreeCore.WorkersUnrest)
            + TwoDecrees_OpinionDelta(ThreeMoreDecreeCore.WorkersOpinion)
            + BludishDelta(ThreeMoreDecreeCore.WorkersBludish)
            + TwoDecrees_EconomyDelta(ThreeMoreDecreeCore.WorkersEconomy)
            + RegionDeltaLine(ThreeMoreDecreeCore.WorkersIndex)
            + ThreeMoreDecreeCore.SitExpandedWorkersComp + " = true;";

        

        internal static readonly string CleanEnergyEnact =
            ThreeMoreDecreeCore.CleanEnergySigned + " = true;\\n"
            + BudgetDelta(ThreeMoreDecreeCore.CleanBudget)
            + TwoDecrees_UnrestDelta(ThreeMoreDecreeCore.CleanUnrest)
            + TwoDecrees_OpinionDelta(ThreeMoreDecreeCore.CleanOpinion)
            + BludishDelta(ThreeMoreDecreeCore.CleanBludish)
            + RegionDeltaLine(ThreeMoreDecreeCore.CleanEnergyIndex)
            + ThreeMoreDecreeCore.SitPowerGridModernization + " = true;";

        
        private const string VarBudget = "BaseGame.GovernmentBudget";
        private const string VarUnrest = "BaseGame.Country_Unrest";
        private const string VarOpinion = "BaseGame.Public_Opinion";
        private const string VarBludish = "BaseGame.Bludish_Opinion";
        private const string VarEconomy = "BaseGame.Economy";

        
        private const int BudgetLo = -40, BudgetHi = 40;
        private const int UnrestLo = -10, UnrestHi = 20;
        private const int OpinionLo = -100, OpinionHi = 100;
        private const int BludishLo = -20, BludishHi = 20;
        private const int EconomyLo = -20, EconomyHi = 120;

        
        
        

        private static string BudgetDelta(int v)
        {
            if (v == 0) return "";
            return VarBudget + (v > 0 ? " += " : " -= ") + Math.Abs(v) + ";\\n";
        }

        private static string TwoDecrees_UnrestDelta(int v)
        {
            if (v == 0) return "";
            return VarUnrest + (v > 0 ? " += " : " -= ") + Math.Abs(v) + ";\\n";
        }

        private static string TwoDecrees_OpinionDelta(int v)
        {
            if (v == 0) return "";
            return VarOpinion + (v > 0 ? " += " : " -= ") + Math.Abs(v) + ";\\n";
        }

        private static string TwoDecrees_EconomyDelta(int v)
        {
            if (v == 0) return "";
            return VarEconomy + (v > 0 ? " += " : " -= ") + Math.Abs(v) + ";\\n";
        }

        private static string BludishDelta(int v)
        {
            if (v == 0) return "";
            return VarBludish + (v > 0 ? " += " : " -= ") + Math.Abs(v) + ";\\n";
        }

        

        private static string RegionDeltaLine(int decreeIndex)
        {
            var list = ThreeMoreDecreeCore.OnEnactRegionVars(decreeIndex);
            var sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                int v = list[i].Value;
                if (v == 0) continue;
                sb.Append(list[i].Key).Append(v > 0 ? " += " : " -= ").Append(Math.Abs(v)).Append(";\\n");
            }
            return sb.ToString();
        }

        
        
        

        private static ManualLogSource _log;
        private static bool _loggedInstall, _loggedNoMarker;
        
        private static bool _loggedCoreCheck;
        private static bool _preCaptured;
        private static int _preBudget = int.MinValue, _preUnrest = int.MinValue, _preOpinion = int.MinValue,
                           _preBludish = int.MinValue, _preEconomy = int.MinValue;

        internal static void Init(ManualLogSource log) { _log = log; }

        

        
        internal static void DeclareAll()
        {
            try
            {
                string[] names = ThreeMoreDecreeCore.AllDeclaredBools();
                for (int i = 0; i < names.Length; i++) ArticyVars.DeclareBool(names[i]);
                
                
                
                string[] sw = ThreeMoreDecreeCore.AllSituationSwitchVars();
                for (int i = 0; i < sw.Length; i++) ArticyVars.DeclareBool(sw[i]);
            }
            catch (Exception e)
            {
                Warn("[OI][decree4] DeclareAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        internal static void CheckCore(bool force)
        {
            try
            {
                if (_loggedCoreCheck && !force) return;
                _loggedCoreCheck = true;
                
                
                int coreBits = ThreeMoreDecreeCore.TurnBits;
                int twoBits = TwoDecrees.TurnBits;
                if (coreBits != twoBits)
                    Warn("[OI][decree4] ★ 回合号位宽不一致：ThreeMoreDecreeCore.TurnBits="
                        + coreBits + " vs TwoDecrees.TurnBits=" + twoBits
                        + " ⇒ 回合号编码会写错，必须修（两处必须相等）");
                List<string> errs = ThreeMoreDecreeCore.SelfCheck();
                if (errs.Count == 0)
                    Info("[OI][decree4] 核心自检 ✓（三条的数值 / 七地区矩阵 / 变量名形态 / 三态判定）");
                else
                    Warn("[OI][decree4] ★ 核心自检失败 " + errs.Count + " 项：" + string.Join("；", errs.ToArray()));
            }
            catch (Exception e)
            {
                Warn("[OI][decree4] CheckCore 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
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
                    CheckCore(true);
                    Info("[OI][decree4] 装载完成：法令11 签=" + OiLua.IsTrue(ThreeMoreDecreeCore.CapitalSigned)
                        + "（登记=" + Registered(ThreeMoreDecreeCore.CapitalTurnPrefix) + "）"
                        + " 法令12 签=" + OiLua.IsTrue(ThreeMoreDecreeCore.WorkersSigned)
                        + "（登记=" + Registered(ThreeMoreDecreeCore.WorkersTurnPrefix) + "）"
                        + " 法令13 签=" + OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySigned)
                        + "（登记=" + Registered(ThreeMoreDecreeCore.CleanEnergyTurnPrefix) + "）"
                        + "｜联动闩 危机=" + OiLua.IsTrue(ThreeMoreDecreeCore.CapitalSynergyLatch)
                        + " 降级=" + OiLua.IsTrue(ThreeMoreDecreeCore.WorkersDowngradeLatch)
                        + " 电网协同=" + OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySynergyLatch));
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree4] OnGameLoaded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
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
                _preBudget = TwoDecrees.ReadInt(VarBudget, BudgetLo, BudgetHi);
                _preUnrest = TwoDecrees.ReadInt(VarUnrest, UnrestLo, UnrestHi);
                _preOpinion = TwoDecrees.ReadInt(VarOpinion, OpinionLo, OpinionHi);
                _preBludish = TwoDecrees.ReadInt(VarBludish, BludishLo, BludishHi);
                _preEconomy = TwoDecrees.ReadInt(VarEconomy, EconomyLo, EconomyHi);
                _preCaptured = true;
            }
            catch (Exception e)
            {
                _preCaptured = false;
                Warn("[OI][decree4][sign] 签署前快照异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        internal static void OnSignConfirmed(string panelName, object panelInstance, object decreeArg)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                if (!TwoDecrees.IsOurPanel(panelName, panelInstance)) { _preCaptured = false; return; }
                DeclareAll();

                bool cap = OiLua.IsTrue(ThreeMoreDecreeCore.CapitalSigned);
                bool wrk = OiLua.IsTrue(ThreeMoreDecreeCore.WorkersSigned);
                bool cln = OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySigned);
                if (!cap && !wrk && !cln)
                {
                    if (!_loggedNoMarker)
                    {
                        _loggedNoMarker = true;
                        Info("[OI][decree4][sign] 本次签署未点亮三条新法令的任何签署标记 ⇒ 不是索引 11/12/13 之一"
                            + "（或 OnDecreeEnact 未执行；若你确实签了这三条之一而看到这行，请抄给开发者）");
                    }
                    _preCaptured = false;
                    return;
                }

                bool regCap = Registered(ThreeMoreDecreeCore.CapitalTurnPrefix);
                bool regWrk = Registered(ThreeMoreDecreeCore.WorkersTurnPrefix);
                bool regCln = Registered(ThreeMoreDecreeCore.CleanEnergyTurnPrefix);
                bool anyNew = (cap && !regCap) || (wrk && !regWrk) || (cln && !regCln);

                if (cap && !regCap) ActivateCapital("签署钩子", true);
                if (wrk && !regWrk) ActivateWorkers("签署钩子", true);
                if (cln && !regCln) ActivateCleanEnergy("签署钩子", true);
                if (!anyNew)
                    Info("[OI][decree4][sign] 本次签署的法令此前已登记（重复确认，无新动作）");

                
                if (TwoDecrees.FastForwardOn() && cln) FastForwardCleanEnergy();

                _preCaptured = false;
            }
            catch (Exception e)
            {
                Warn("[OI][decree4][sign] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        

        internal static void OnTurnEnd(int turn)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                DeclareAll();

                if (OiLua.IsTrue(ThreeMoreDecreeCore.CapitalSigned) && !Registered(ThreeMoreDecreeCore.CapitalTurnPrefix))
                    ActivateCapital("回合末补检", false);
                if (OiLua.IsTrue(ThreeMoreDecreeCore.WorkersSigned) && !Registered(ThreeMoreDecreeCore.WorkersTurnPrefix))
                    ActivateWorkers("回合末补检", false);
                if (OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySigned) && !Registered(ThreeMoreDecreeCore.CleanEnergyTurnPrefix))
                    ActivateCleanEnergy("回合末补检", false);

                AdvanceCleanEnergy(turn);
            }
            catch (Exception e)
            {
                Warn("[OI][decree4][turn] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void ActivateCapital(string why, bool repair)
        {
            var sb = new StringBuilder();
            bool repaired = false;
            if (repair && _preCaptured)
            {
                repaired |= RepairDelta(sb, VarUnrest, _preUnrest, ThreeMoreDecreeCore.CapitalUnrest, UnrestLo, UnrestHi);
                repaired |= RepairDelta(sb, VarOpinion, _preOpinion, ThreeMoreDecreeCore.CapitalOpinion, OpinionLo, OpinionHi);
                repaired |= RepairDelta(sb, VarEconomy, _preEconomy, ThreeMoreDecreeCore.CapitalEconomy, EconomyLo, EconomyHi);
            }
            if (!OiLua.IsTrue(ThreeMoreDecreeCore.CapitalSigned)) { sb.Append(ThreeMoreDecreeCore.CapitalSigned).Append(" = true; "); repaired = true; }
            int turn = TwoDecrees.ReadSignTurn();
            TwoDecrees.AppendTurnBits(sb, ThreeMoreDecreeCore.CapitalTurnPrefix, turn);
            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree4][sign] ★ 法令11『资本外流管制法』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + "｜动乱=" + TwoDecrees.ShowInt(VarUnrest, UnrestLo, UnrestHi)
                + " 民意=" + TwoDecrees.ShowInt(VarOpinion, OpinionLo, OpinionHi)
                + " 全国ed=" + TwoDecrees.ShowInt(VarEconomy, EconomyLo, EconomyHi)
                + "｜lua=" + OiLua.Brief(sb.ToString()));

            ApplyNewRegions(ThreeMoreDecreeCore.CapitalIndex, "法令11");
            ApplyCapitalSynergy();
        }

        private static void ActivateWorkers(string why, bool repair)
        {
            var sb = new StringBuilder();
            bool repaired = false;
            if (repair && _preCaptured)
            {
                repaired |= RepairDelta(sb, VarBudget, _preBudget, ThreeMoreDecreeCore.WorkersBudget, BudgetLo, BudgetHi);
                repaired |= RepairDelta(sb, VarUnrest, _preUnrest, ThreeMoreDecreeCore.WorkersUnrest, UnrestLo, UnrestHi);
                repaired |= RepairDelta(sb, VarOpinion, _preOpinion, ThreeMoreDecreeCore.WorkersOpinion, OpinionLo, OpinionHi);
                repaired |= RepairDelta(sb, VarBludish, _preBludish, ThreeMoreDecreeCore.WorkersBludish, BludishLo, BludishHi);
                repaired |= RepairDelta(sb, VarEconomy, _preEconomy, ThreeMoreDecreeCore.WorkersEconomy, EconomyLo, EconomyHi);
            }
            if (!OiLua.IsTrue(ThreeMoreDecreeCore.WorkersSigned)) { sb.Append(ThreeMoreDecreeCore.WorkersSigned).Append(" = true; "); repaired = true; }
            int turn = TwoDecrees.ReadSignTurn();
            TwoDecrees.AppendTurnBits(sb, ThreeMoreDecreeCore.WorkersTurnPrefix, turn);
            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree4][sign] ★ 法令12『工伤与失业保险扩面法』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + "｜预算=" + TwoDecrees.ShowInt(VarBudget, BudgetLo, BudgetHi)
                + " 动乱=" + TwoDecrees.ShowInt(VarUnrest, UnrestLo, UnrestHi)
                + " 民意=" + TwoDecrees.ShowInt(VarOpinion, OpinionLo, OpinionHi)
                + " 布尔德民意=" + TwoDecrees.ShowInt(VarBludish, BludishLo, BludishHi)
                + "｜lua=" + OiLua.Brief(sb.ToString()));

            ApplyNewRegions(ThreeMoreDecreeCore.WorkersIndex, "法令12");
            ApplyWorkersDowngrade();
        }

        private static void ActivateCleanEnergy(string why, bool repair)
        {
            var sb = new StringBuilder();
            bool repaired = false;
            if (repair && _preCaptured)
            {
                repaired |= RepairDelta(sb, VarBudget, _preBudget, ThreeMoreDecreeCore.CleanBudget, BudgetLo, BudgetHi);
                repaired |= RepairDelta(sb, VarUnrest, _preUnrest, ThreeMoreDecreeCore.CleanUnrest, UnrestLo, UnrestHi);
                repaired |= RepairDelta(sb, VarOpinion, _preOpinion, ThreeMoreDecreeCore.CleanOpinion, OpinionLo, OpinionHi);
                repaired |= RepairDelta(sb, VarBludish, _preBludish, ThreeMoreDecreeCore.CleanBludish, BludishLo, BludishHi);
            }
            if (!OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySigned)) { sb.Append(ThreeMoreDecreeCore.CleanEnergySigned).Append(" = true; "); repaired = true; }
            int turn = TwoDecrees.ReadSignTurn();
            TwoDecrees.AppendTurnBits(sb, ThreeMoreDecreeCore.CleanEnergyTurnPrefix, turn);
            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree4][sign] ★ 法令13『能源清洁与电网现代化法』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + "｜预算=" + TwoDecrees.ShowInt(VarBudget, BudgetLo, BudgetHi)
                + " 动乱=" + TwoDecrees.ShowInt(VarUnrest, UnrestLo, UnrestHi)
                + " 民意=" + TwoDecrees.ShowInt(VarOpinion, OpinionLo, OpinionHi)
                + "｜lua=" + OiLua.Brief(sb.ToString()));

            ApplyNewRegions(ThreeMoreDecreeCore.CleanEnergyIndex, "法令13");
            LatchCleanEnergySynergy();
        }

        




        private static void ApplyNewRegions(int decreeIndex, string label)
        {
            try
            {
                var list = ThreeMoreDecreeCore.NewRegionVars(decreeIndex);
                if (list.Count == 0) return;
                var sb = new StringBuilder();
                var plans = new List<ThreeDecrees.NumPlan>();
                var note = new StringBuilder();
                for (int i = 0; i < list.Count; i++)
                {
                    bool okOne = ThreeDecrees.AddNewRegion(sb, plans, list[i].Key, list[i].Value, note);
                    if (!okOne) { sb.Length = 0; plans.Clear(); break; }     
                }
                if (sb.Length == 0)
                {
                    Warn("[OI][decree4] " + label + " 新地区 ED **未应用**（读不到活值表 / 地区变量未建）⇒ 下回合再试｜"
                        + note.ToString().Trim());
                    return;
                }
                bool ok = OiLua.RunInstant(sb.ToString());
                Info("[OI][decree4] " + label + " 新地区 ED：run=" + ok + " 效果=" + note.ToString().Trim()
                    + "｜回读=" + ThreeDecrees.VerifyPlans(plans));
            }
            catch (Exception e)
            {
                Warn("[OI][decree4] ApplyNewRegions 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void ApplyCapitalSynergy()
        {
            try
            {
                if (OiLua.IsTrue(ThreeMoreDecreeCore.CapitalSynergyLatch)) return;   
                bool on = ThreeMoreDecreeCore.CapitalSynergyOn(EvalCond);
                if (!on)
                {
                    Info("[OI][decree4][synergy] 法令11 联动**未触发**（既不在贸易战、也不在经济衰退代理旗上）"
                        + "⇒ 不给 +2 ED");
                    return;
                }
                var sb = new StringBuilder();
                sb.Append(VarEconomy).Append(" += ").Append(ThreeMoreDecreeCore.CapitalSynergyEconomy).Append("; ");
                sb.Append(ThreeMoreDecreeCore.CapitalSynergyLatch).Append(" = true; ");
                bool ok = OiLua.RunInstant(sb.ToString());
                Info("[OI][decree4][synergy] ★ 法令11 联动**触发**（贸易战/经济衰退期间签署）⇒ 全国 ED +"
                    + ThreeMoreDecreeCore.CapitalSynergyEconomy + " run=" + ok
                    + "｜全国ed=" + TwoDecrees.ShowInt(VarEconomy, EconomyLo, EconomyHi)
                    + "｜lua=" + OiLua.Brief(sb.ToString()));
            }
            catch (Exception e)
            {
                Warn("[OI][decree4][synergy] 联动异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        


        private static void ApplyWorkersDowngrade()
        {
            try
            {
                List<ThreeMoreDecreeCore.BoolWrite> plan = ThreeMoreDecreeCore.WorkersDowngradePlan(EvalCond);
                if (plan.Count == 0)
                {
                    Info("[OI][decree4][downgrade] 法令12 降级**无对象**（既无『全国起义』也无『失业危机』"
                        + "为真，或读不到）⇒ 不写任何词条开关");
                    return;
                }
                int okCount = 0;
                var sb = new StringBuilder();
                var whyNote = new StringBuilder();
                for (int i = 0; i < plan.Count; i++)
                {
                    bool ok = false;
                    try { ok = ArticyVars.SetBoolVerified(plan[i].Var, plan[i].Value); } catch { ok = false; }
                    if (ok) okCount++;
                    sb.Append(plan[i].Var.Substring(plan[i].Var.LastIndexOf('.') + 1))
                      .Append('=').Append(plan[i].Value ? "true" : "false")
                      .Append(ok ? " ✓" : " ✘").Append('；');
                    if (whyNote.Length > 0) whyNote.Append(" / ");
                    whyNote.Append(plan[i].Why);
                }
                bool allOk = okCount == plan.Count;
                if (allOk)
                {
                    try { ArticyVars.SetBoolVerified(ThreeMoreDecreeCore.WorkersDowngradeLatch, true); } catch { }
                    Info("[OI][decree4][downgrade] ★ 法令12 降级已执行（" + okCount + "/" + plan.Count + "）：" + sb
                        + "｜明细：" + whyNote);
                }
                else
                {
                    Warn("[OI][decree4][downgrade] 降级**部分失败**（" + okCount + "/" + plan.Count + "）：" + sb
                        + " ⇒ 未打「已降级」闩（回执见上；可再看 `[OI][vars]` 的布尔写入通道日志）");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree4][downgrade] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void LatchCleanEnergySynergy()
        {
            try
            {
                if (OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySynergyLatch)) return;
                bool on = ThreeMoreDecreeCore.CleanEnergySynergyOn(EvalCond);
                if (!on)
                {
                    Info("[OI][decree4][synergy] 法令13 联动：签署时未见『对洛伦的投资 / L-1』⇒ 不落闩"
                        + "（T+2 时若已在做，仍会触发）");
                    return;
                }
                bool ok = OiLua.RunInstant(ThreeMoreDecreeCore.CleanEnergySynergyLatch + " = true; ");
                Info("[OI][decree4][synergy] ★ 法令13 联动：签署时已在做『对洛伦的投资 / L-1』⇒ 落闩 run=" + ok
                    + " 回读=" + OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySynergyLatch));
            }
            catch (Exception e)
            {
                Warn("[OI][decree4][synergy] 落闩异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void AdvanceCleanEnergy(int turn)
        {
            if (turn <= 0) return;
            if (!OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySigned)) return;
            int signedTurn = AnchorTurn(ThreeMoreDecreeCore.CleanEnergyTurnPrefix, "能源清洁与电网现代化", turn);
            if (signedTurn <= 0) return;

            for (int i = 0; i < ThreeMoreDecreeCore.CleanEnergySteps.Length; i++)
            {
                if (OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySteps[i])) continue;
                int due = signedTurn + (i + 1);
                if (turn < due) return;

                if (i == 0)
                {
                    
                    bool ok0 = OiLua.RunInstant(ThreeMoreDecreeCore.CleanEnergySteps[0] + " = true; ");
                    Info("[OI][decree4][clean][turn] 第 1 步（T+1 空槽）到期：turn=" + turn + " run=" + ok0);
                    continue;
                }

                
                bool synergy = OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySynergyLatch)
                               || ThreeMoreDecreeCore.CleanEnergySynergyOn(EvalCond);

                
                
                List<ThreeMoreDecreeCore.BoolWrite> tiers = ThreeMoreDecreeCore.PowerSurplusWrites();
                int okTier = 0;
                var tnote = new StringBuilder();
                for (int k = 0; k < tiers.Count; k++)
                {
                    bool ok = false;
                    try { ok = ArticyVars.SetBoolVerified(tiers[k].Var, tiers[k].Value); } catch { ok = false; }
                    if (ok) okTier++;
                    tnote.Append(tiers[k].Var.Substring(tiers[k].Var.LastIndexOf('.') + 1))
                         .Append('=').Append(tiers[k].Value ? "true" : "false")
                         .Append(ok ? " ✓" : " ✘").Append('；');
                }
                if (okTier != tiers.Count)
                {
                    Warn("[OI][decree4][clean][turn] ✘ 第 2 步（T+2，due=" + due + "）**未应用**：电力三档写失败 "
                        + okTier + "/" + tiers.Count + "：" + tnote + " ⇒ 不打闩、下回合重试｜turn=" + turn);
                    return;
                }

                
                var sb = new StringBuilder();
                sb.Append(VarEconomy).Append(" += ").Append(ThreeMoreDecreeCore.CleanEconomyLate).Append("; ");
                int synDelta = 0;
                if (synergy)
                {
                    synDelta = ThreeMoreDecreeCore.CleanEconomySynergy;
                    sb.Append(VarEconomy).Append(" += ").Append(synDelta).Append("; ");
                }
                sb.Append(ThreeMoreDecreeCore.CleanEnergySteps[i]).Append(" = true; ");   
                bool ok2 = OiLua.RunInstant(sb.ToString());
                Info("[OI][decree4][clean][turn] ★ 能源清洁与电网现代化法 第 2 步到期：turn=" + turn
                    + " signedTurn=" + signedTurn + " due=" + due + " run=" + ok2
                    + " 效果=全国ED+" + ThreeMoreDecreeCore.CleanEconomyLate
                    + (synergy ? " ＋基础设施协同效应 全国ED+" + ThreeMoreDecreeCore.CleanEconomySynergy : "（无协同效应）")
                    + "｜电力三档：" + tnote
                    + "｜全国ed=" + TwoDecrees.ShowInt(VarEconomy, EconomyLo, EconomyHi)
                    + "｜闩回读=" + OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySteps[i])
                    + "｜lua=" + OiLua.Brief(sb.ToString()));
            }
        }

        
        private static int AnchorTurn(string turnPrefix, string label, int turn)
        {
            int signedTurn = TwoDecrees.ReadTurnBits(turnPrefix);
            if (signedTurn > 0) return signedTurn;

            Warn("[OI][decree4][turn] " + label + " 已签但回合号读不到 ⇒ 以当前 turn=" + turn
                + " 作锚（延迟效果可能整体晚一回合）");
            var sb0 = new StringBuilder();
            TwoDecrees.AppendTurnBits(sb0, turnPrefix, turn);
            OiLua.RunInstant(sb0.ToString());
            return turn;
        }

        

        private static void FastForwardCleanEnergy()
        {
            try
            {
                var sb = new StringBuilder();
                int applied = 0;
                for (int i = 0; i < ThreeMoreDecreeCore.CleanEnergySteps.Length; i++)
                {
                    if (OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySteps[i])) continue;
                    sb.Append(ThreeMoreDecreeCore.CleanEnergySteps[i]).Append(" = true; ");
                    applied++;
                }
                if (applied == 0) { Info("[OI][decree4][debug] 快速推进：索引 13 全部步已置闩（幂等跳过）"); return; }
                bool synergy = OiLua.IsTrue(ThreeMoreDecreeCore.CleanEnergySynergyLatch)
                               || ThreeMoreDecreeCore.CleanEnergySynergyOn(EvalCond);
                sb.Append(VarEconomy).Append(" += ").Append(ThreeMoreDecreeCore.CleanEconomyLate).Append("; ");
                if (synergy) sb.Append(VarEconomy).Append(" += ").Append(ThreeMoreDecreeCore.CleanEconomySynergy).Append("; ");
                bool ok = OiLua.RunInstant(sb.ToString());
                List<ThreeMoreDecreeCore.BoolWrite> tiers = ThreeMoreDecreeCore.PowerSurplusWrites();
                int okTier = 0;
                for (int k = 0; k < tiers.Count; k++)
                {
                    try { if (ArticyVars.SetBoolVerified(tiers[k].Var, tiers[k].Value)) okTier++; } catch { }
                }
                Warn("[OI][decree4][debug] 快速推进已启用：索引 13 的 T+1/T+2 已立即应用并置闩"
                    + "（步骤数=" + applied + " run=" + ok + " 电力三档=" + okTier + "/" + tiers.Count
                    + " 协同=" + synergy + "）");
            }
            catch (Exception e)
            {
                Warn("[OI][decree4][debug] 快速推进异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        

        private static bool RepairDelta(StringBuilder sb, string varName, int before, int expectedDelta, int lo, int hi)
        {
            if (lo == 0 && hi == 0) return false;                     
            if (before == int.MinValue)
            {
                Warn("[OI][decree4][sign] 快照读不到 " + varName + "（超出扫描区间 " + lo + ".." + hi
                    + "）⇒ 跳过该项补漏（不改动）");
                return false;
            }
            int now = TwoDecrees.ReadInt(varName, lo, hi);
            if (now == int.MinValue)
            {
                Warn("[OI][decree4][sign] 复核读不到 " + varName + " ⇒ 跳过该项补漏（不改动）");
                return false;
            }
            int observed = now - before;
            int need = expectedDelta - observed;
            if (need == 0) return false;

            Warn("[OI][decree4][sign] ★ OnDecreeEnact 疑似未完整执行：" + varName
                + " 期望 " + SignedStr(expectedDelta) + " 实测 " + SignedStr(observed) + " ⇒ 补 " + SignedStr(need));
            sb.Append(varName).Append(need > 0 ? " += " : " -= ").Append(Math.Abs(need)).Append("; ");
            return true;
        }

        private static string SignedStr(int v) { return v > 0 ? "+" + v : v.ToString(); }

        
        private static bool Registered(string turnPrefix)
        {
            try { return TwoDecrees.ReadTurnBits(turnPrefix) > 0; } catch { return false; }
        }

        

        private static ThreeMoreDecreeCore.CondTri EvalCond(string expr)
        {
            try
            {
                string how;
                Tri t = OiLua.Eval(expr, out how);
                if (t == Tri.True) return ThreeMoreDecreeCore.CondTri.True;
                if (t == Tri.False) return ThreeMoreDecreeCore.CondTri.False;
                return ThreeMoreDecreeCore.CondTri.Unknown;
            }
            catch { return ThreeMoreDecreeCore.CondTri.Unknown; }
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
    }
}
