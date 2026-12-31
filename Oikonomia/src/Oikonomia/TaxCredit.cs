using System;
using System.Text;
using BepInEx.Logging;
using Suzerain.Shared;   

namespace Oikonomia
{
    








































    internal static class TaxCredit
    {
        
        
        
        internal const string PolElectronics  = "BaseGame.Policy_Economy_IndustrialExpansion_Electronics";
        
        internal const string PolAutomotive   = "BaseGame.Policy_Economy_IndustrialExpansion_Automotive";
        internal const string PolAgricultural = "BaseGame.Policy_Economy_IndustrialExpansion_Agricultural";
        internal const string PolMilitary     = "BaseGame.Policy_Economy_IndustrialExpansion_Military";

        





















        internal const string GunRights = "BaseGame.Reform_PresiPower_Strong_GunRights";

        
        
        
        


        internal const string Elected = "BaseGame.OI_Dec_TaxCreditElected";

        
        internal const string Signed = "BaseGame.OI_Dec_TaxCreditSigned";

        





        internal const string CreditOn = "BaseGame.OI_Dec_TaxCreditOn";

        private const string SignTurnPrefix = "BaseGame.OI_Dec_TaxCreditSignTurn";

        

        private static readonly string[] Steps = {
            "BaseGame.OI_Dec_TaxCreditStep1",
            "BaseGame.OI_Dec_TaxCreditStep2"
        };

        
        
        
        
        
        
        
        
        internal const string Enact =
            Elected
            + " = true;\\n"
            + "BaseGame.GovernmentBudget -= 5;";

        
        internal const int SignCost = 5;

        
        internal const int EdRich = 20;

        
        
        
        
        
        
        
        

        internal static string CreditLabel => L10n.T("定向税收抵免", "Targeted Tax Credit");
        internal const int CreditDelta = -1;

        
        internal static readonly string[] CreditRuleIds = {
            "OI_TaxCredit_Electronics",
            "OI_TaxCredit_Automotive",
            "OI_TaxCredit_Agricultural",
            "OI_TaxCredit_Military"
        };

        
        internal static readonly string[] CreditRulePolicies = {
            PolElectronics, PolAutomotive, PolAgricultural, PolMilitary
        };

        
        internal static readonly string[] IndustryLabels = { "电子工业", "汽车工业", "农业工业", "军事工业" };

        
        
        

        private static ManualLogSource _log;
        private static bool _loggedInstall, _loggedNoMarker;
        private static bool _preCaptured;
        private static int _preBudget = int.MinValue;

        internal static void Init(ManualLogSource log) { _log = log; }

        


        internal static void DeclareAll()
        {
            try
            {
                ArticyVars.DeclareBool(Elected);
                ArticyVars.DeclareBool(Signed);
                ArticyVars.DeclareBool(CreditOn);
                for (int b = 0; b < TwoDecrees.TurnBits; b++)
                    ArticyVars.DeclareBool(SignTurnPrefix + "B" + b);
                for (int i = 0; i < Steps.Length; i++) ArticyVars.DeclareBool(Steps[i]);

                
                int declared = 0, missing = 0;
                for (int i = SituationInject.IdxCircuitComputers; i <= SituationInject.IdxEveryoneArmed; i++)
                {
                    string v = SituationInject.EnabledVarAt(i);
                    if (string.IsNullOrEmpty(v)) { missing++; continue; }
                    if (ArticyVars.DeclareBool(v)) declared++;
                }
                if (missing > 0)
                    Warn("[OI][decree2140] ★ 词条开关声明表有 " + missing
                        + " 条取不到变量名（SituationInject.EnabledVarAt 返回空）⇒ 那几条词条永远不会出现");
                Regions214.DeclareAll();
                Regions214.EnsureInit();
                Regions214.SyncTiers();   
                
                
                
                RegionED.DeclareAll();
                RegionED.EnsureInit();
                RegionED.SyncTiers();
                Regions214.LogValues("装载");
                RegionED.LogValues("装载");
                Regions214.ProbePrefix();
                Info("[OI][decree2140] 声明完成：词条开关 " + declared + " 条 + 法令闩 " + (3 + TwoDecrees.TurnBits + Steps.Length));
            }
            catch (Exception e)
            {
                Warn("[OI][decree2140] DeclareAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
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
                    Info("[OI][decree2140] 装载完成：法令3 elected=" + OiLua.IsTrue(Elected)
                        + " signed=" + OiLua.IsTrue(Signed)
                        + " creditOn=" + OiLua.IsTrue(CreditOn)
                        + " | 选中产业 n=" + CountSelected()
                        + "（电子=" + OiLua.IsTrue(PolElectronics)
                        + " 汽车=" + OiLua.IsTrue(PolAutomotive)
                        + " 农业=" + OiLua.IsTrue(PolAgricultural)
                        + " 军事=" + OiLua.IsTrue(PolMilitary) + "）"
                        + " 持枪=" + OiLua.IsTrue(GunRights)
                        + " | 词条表=" + SituationInject.Count + " 条");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree2140] OnGameLoaded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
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
                _preBudget = TwoDecrees.ReadInt("BaseGame.GovernmentBudget", -40, 40);
                _preCaptured = true;
            }
            catch (Exception e)
            {
                _preCaptured = false;
                Warn("[OI][decree2140][sign] 签署前快照异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        


        internal static void OnSignConfirmed(string panelName, object panelInstance, object decreeArg)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                if (!TwoDecrees.IsOurPanel(panelName, panelInstance)) { _preCaptured = false; return; }
                DeclareAll();

                bool elected = OiLua.IsTrue(Elected);
                bool already = OiLua.IsTrue(Signed);
                if (!elected)
                {
                    
                    
                    if (!_loggedNoMarker)
                    {
                        _loggedNoMarker = true;
                        Info("[OI][decree2140][sign] 本次签署未点亮 elected 标记 ⇒ 不是「定向投资税收抵免」"
                            + "（或 OnDecreeEnact 未执行；若你确实签了本法令而看到这行，请抄给开发者）");
                    }
                    _preCaptured = false;
                    return;
                }

                if (!already) Activate("签署钩子");
                else Info("[OI][decree2140][sign] 本法令此前已登记（重复确认，无新动作）");

                
                if (TwoDecrees.FastForwardOn()) FastForward();

                _preCaptured = false;
            }
            catch (Exception e)
            {
                Warn("[OI][decree2140][sign] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static void Activate(string why)
        {
            var sb = new StringBuilder();
            bool repaired = false;

            
            if (_preCaptured)
                repaired = RepairBudget(sb);

            int n = CountSelected();
            sb.Append("BaseGame.Economy += ").Append(n).Append("; ");   

            int turn = TwoDecrees.ReadSignTurn();
            sb.Append(Signed).Append(" = true; ");
            TwoDecrees.AppendTurnBits(sb, SignTurnPrefix, turn);

            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree2140][sign] ★ 法令3『定向投资税收抵免』已登记（" + why + "）turn="
                + TwoDecrees.DescribeTurn(turn) + " 补漏=" + repaired + " run=" + ok
                + " | n=" + n + " 全国ed+=" + n
                + "｜预算=" + TwoDecrees.ShowInt("BaseGame.GovernmentBudget", -40, 40)
                + " 全国ed=" + TwoDecrees.ShowInt("BaseGame.Economy", 0, 120)
                + "｜lua=" + OiLua.Brief(sb.ToString()));
        }

        
        private static bool RepairBudget(StringBuilder sb)
        {
            if (_preBudget == int.MinValue)
            {
                Warn("[OI][decree2140][sign] 预算快照读不到（超出扫描区间 -40..40）⇒ 跳过补漏（不改动）");
                return false;
            }
            int now = TwoDecrees.ReadInt("BaseGame.GovernmentBudget", -40, 40);
            if (now == int.MinValue)
            {
                Warn("[OI][decree2140][sign] 预算复核读不到 ⇒ 跳过补漏（不改动）");
                return false;
            }
            int observed = now - _preBudget;
            int need = -SignCost - observed;
            if (need == 0) return false;

            Warn("[OI][decree2140][sign] ★ OnDecreeEnact 疑似未完整执行：BaseGame.GovernmentBudget 期望 "
                + (-SignCost) + " 实测 " + observed + " ⇒ 补 " + (need > 0 ? "+" + need : need.ToString()));
            sb.Append("BaseGame.GovernmentBudget ").Append(need > 0 ? "+= " : "-= ")
              .Append(Math.Abs(need)).Append("; ");
            return true;
        }

        

        internal static void OnTurnEnd(int turn)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                DeclareAll();

                
                if (OiLua.IsTrue(Elected) && !OiLua.IsTrue(Signed)) Activate("回合末补检");

                
                TryEnableCredit(turn);

                
                Advance(turn);
            }
            catch (Exception e)
            {
                Warn("[OI][decree2140][turn] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        


        private static void TryEnableCredit(int turn)
        {
            try
            {
                if (turn <= 0) return;
                if (!OiLua.IsTrue(Signed)) return;
                if (OiLua.IsTrue(CreditOn)) return;                 
                int signedTurn = TwoDecrees.ReadTurnBits(SignTurnPrefix);
                if (signedTurn <= 0)
                {
                    Warn("[OI][decree2140][credit] 已签但签署回合号读不到 ⇒ 本边界不起算（下次再判）turn=" + turn);
                    return;
                }
                if (turn <= signedTurn) return;                     

                bool ok = OiLua.RunInstant(CreditOn + " = true; ");
                Info("[OI][decree2140][credit] ★ 每回合收支起算（次回合起算已满足）：turn=" + turn
                    + " signedTurn=" + signedTurn + " run=" + ok + " 回读=" + OiLua.IsTrue(CreditOn)
                    + " ⇒ 四条规则（" + CreditLabel + " −1 × 选中产业数）自本回合起入账");
            }
            catch (Exception e)
            {
                Warn("[OI][decree2140][credit] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        private static void Advance(int turn)
        {
            if (turn <= 0) return;
            if (!OiLua.IsTrue(Signed)) return;

            int signedTurn = TwoDecrees.ReadTurnBits(SignTurnPrefix);
            if (signedTurn <= 0)
            {
                Warn("[OI][decree2140][turn] 已签但回合号读不到 ⇒ 以当前 turn=" + turn
                    + " 作锚（延迟效果可能整体晚一回合）");
                var sb0 = new StringBuilder();
                TwoDecrees.AppendTurnBits(sb0, SignTurnPrefix, turn);
                OiLua.RunInstant(sb0.ToString());
                signedTurn = turn;
            }

            for (int i = 0; i < Steps.Length; i++)
            {
                if (OiLua.IsTrue(Steps[i])) continue;
                int due = signedTurn + (i + 1);
                if (turn < due) return;                 

                var sb = new StringBuilder();
                string desc;
                if (i == 0)
                {
                    
                    desc = "（仅推进闩）";
                }
                else
                {
                    desc = BuildGrant(sb);
                }
                sb.Append(Steps[i]).Append(" = true; ");     

                bool ok = OiLua.RunInstant(sb.ToString());
                Info("[OI][decree2140][turn] ★ 定向投资税收抵免 第 " + (i + 1) + " 步到期：turn=" + turn
                    + " signedTurn=" + signedTurn + " due=" + due + " run=" + ok + " 效果=" + desc);
            }
        }

        

        








        private static string BuildGrant(StringBuilder sb)
        {
            bool e, a, ag, m;
            int n = CountSelected(out e, out a, out ag, out m);
            bool rich = OiLua.IsTrue("BaseGame.Economy >= " + EdRich);
            bool gun = OiLua.IsTrue(GunRights);

            sb.Append("BaseGame.Economy += ").Append(2 * n + 1).Append("; ");

            var hits = new StringBuilder();
            int granted = 0;

            Action<int> give = idx =>
            {
                string v = SituationInject.EnabledVarAt(idx);
                if (string.IsNullOrEmpty(v))
                {
                    Error("[OI][decree2140][turn] ★ 词条索引 " + idx + " 取不到开关变量名 ⇒ 该词条未发放");
                    return;
                }
                sb.Append(v).Append(" = true; ");
                granted++;
                if (granted > 1) hits.Append("、");
                hits.Append(SituationInject.TitleAt(idx));
            };

            
            if (e)  give(SituationInject.IdxCircuitComputers);
            if (a)  give(SituationInject.IdxAutomobilesWorldwide);
            if (ag) give(SituationInject.IdxProcessedFoodExports);
            if (m)  give(SituationInject.IdxVariableRotorHelicopters);

            
            if (e && a)  { give(SituationInject.IdxFuelInjection);      give(SituationInject.IdxElectricVehicles); }
            if (e && m)  { give(SituationInject.IdxInfraredFocalPlane); give(SituationInject.IdxInfraredSights); }
            if (e && ag) { give(SituationInject.IdxHydroponics); }
            if (a && m)  { give(SituationInject.IdxTankEngine);         give(SituationInject.IdxAttackHelicopters); }
            if (a && ag) { give(SituationInject.IdxMechanizedFarming);  give(SituationInject.IdxCheapFarmMachinery); }
            if (m && ag) { give(SituationInject.IdxLogisticsStandards); give(SituationInject.IdxLogisticsOrders); }

            
            if (rich && e)  give(SituationInject.IdxConsumerElectronics);
            if (rich && a)  give(SituationInject.IdxBrandedCars);
            if (rich && ag) { give(SituationInject.IdxShoppingBasket); give(SituationInject.IdxIncomeGapNarrowed); }

            
            if (m && gun) give(SituationInject.IdxEveryoneArmed);

            return "全国ed+" + (2 * n + 1) + " n=" + n + " rich=" + rich + " gun=" + gun
                 + " 词条=" + granted + "〔" + hits + "〕";
        }

        

        

        private static void FastForward()
        {
            try
            {
                var sb = new StringBuilder();
                int applied = 0;
                for (int i = 0; i < Steps.Length; i++)
                {
                    if (OiLua.IsTrue(Steps[i])) continue;
                    if (i == 1) BuildGrant(sb);
                    sb.Append(Steps[i]).Append(" = true; ");
                    applied++;
                }
                if (applied == 0)
                {
                    Info("[OI][decree][debug] 快速推进：'定向投资税收抵免' 全部步已置闩，无需应用（幂等跳过）");
                    return;
                }
                bool ok = OiLua.RunInstant(sb.ToString());
                if (ok)
                {
                    
                    if (!OiLua.IsTrue(CreditOn))
                        OiLua.RunInstant(CreditOn + " = true; ");
                    Warn("[OI][decree][debug] 快速推进已启用：'定向投资税收抵免' 的 T+1/T+2 效果已立即应用并置闩"
                        + "（步骤数=" + applied + "，含每回合收支起算闩）｜回读=" + ReadAllLatched()
                        + " 起算闩=" + OiLua.IsTrue(CreditOn));
                }
                else
                {
                    Warn("[OI][decree][debug] ★ 快速推进**失败**：'定向投资税收抵免' 的延迟效果未被应用"
                        + "（lua=" + OiLua.Brief(sb.ToString()) + "）⇒ 正常回合路径仍会按 T+N 补齐");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree][debug] 快速推进异常（已吞，正常路径仍会按 T+N 补齐）："
                    + e.GetType().Name + ": " + e.Message);
            }
        }

        private static bool ReadAllLatched()
        {
            for (int i = 0; i < Steps.Length; i++)
                if (!OiLua.IsTrue(Steps[i])) return false;
            return true;
        }

        

        
        internal static int CountSelected()
        {
            bool e, a, ag, m;
            return CountSelected(out e, out a, out ag, out m);
        }

        
        internal static int CountSelected(out bool e, out bool a, out bool ag, out bool m)
        {
            e  = OiLua.IsTrue(PolElectronics);
            a  = OiLua.IsTrue(PolAutomotive);
            ag = OiLua.IsTrue(PolAgricultural);
            m  = OiLua.IsTrue(PolMilitary);
            return (e ? 1 : 0) + (a ? 1 : 0) + (ag ? 1 : 0) + (m ? 1 : 0);
        }

        
        internal static string DescribeSelection()
        {
            bool e, a, ag, m;
            int n = CountSelected(out e, out a, out ag, out m);
            return "n=" + n + "（电子=" + e + " 汽车=" + a + " 农业=" + ag + " 军事=" + m + " 持枪="
                 + OiLua.IsTrue(GunRights) + "）";
        }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
        private static void Error(string s) { try { _log?.LogError(s); } catch { } }
    }
}
