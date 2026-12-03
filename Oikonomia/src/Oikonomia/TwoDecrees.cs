using System;
using System.Text;
using BepInEx.Logging;
using Suzerain.Shared;   

namespace Oikonomia
{
    





































    internal static class TwoDecrees
    {
        
        
        

        
        internal const string HydroFlag = "BaseGame.Situation_Economy_ModernHydroelectricTechnology";

        
        internal const string ExportsFlag = "BaseGame.Situation_Economy_SordishAgriculturalExports";

        
        












        internal const string SubsidyOn = "BaseGame.OI_Dec_AgriSubsidyOn";

        private const string AgriSigned = "BaseGame.OI_Dec_AgriSigned";
        private const string AgriTurn = "BaseGame.OI_Dec_AgriSignTurn";
        private static readonly string[] AgriSteps = {
            "BaseGame.OI_Dec_AgriStep1", "BaseGame.OI_Dec_AgriStep2", "BaseGame.OI_Dec_AgriStep3"
        };

        private const string HydroSigned = "BaseGame.OI_Dec_HydroSigned";
        private const string HydroTurn = "BaseGame.OI_Dec_HydroSignTurn";
        private static readonly string[] HydroSteps = {
            "BaseGame.OI_Dec_HydroStep1", "BaseGame.OI_Dec_HydroStep2", "BaseGame.OI_Dec_HydroStep3"
        };

        


        internal const int TurnBits = 7;

        
        
        
        
        
        
        
        
        
        

        





        internal const string HydroEnact =
            HydroFlag + " = true;\\n"
            + "BaseGame.GovernmentBudget -= 2;\\n"
            + "BaseGame.Sollist += 1;\\n"
            + "BaseGame.Economy += 1;";

        




        internal const string AgriEnact =
            "BaseGame.Situation_Economy_DiverseAgriculture = true;\\n"
            + "BaseGame.Situation_Economy_SelfSufficiencyAgriculture = false;\\n"
            + "BaseGame.GovernmentBudget -= 3;\\n"
            + "BaseGame.Malenyevist += 2;";

        
        
        
        
        
        
        

        private static readonly string[][] HydroEffects = {
            new string[0],                                              
            new[] { "BaseGame.Economy_Bergia += 1;",                    
                    "BaseGame.Economy += 1;" },
            new[] { "BaseGame.Economy_Lorren += 1;",                    
                    "BaseGame.Economy_Agnland += 1;",
                    "BaseGame.Economy_Gruni += 1;",
                    "BaseGame.Economy += 1;" }
        };

        private static readonly string[][] AgriEffects = {
            new[] { "BaseGame.Economy += 1;",                            
                    "BaseGame.Economy_Bergia += 1;",
                    "BaseGame.Economy_Gruni += 1;" },
            new[] { "BaseGame.Economy_Lorren += 1;",                     
                    "BaseGame.Economy_Agnland += 1;",
                    "BaseGame.Economy_Bergia += 1;",
                    "BaseGame.Economy_Gruni += 1;",
                    "BaseGame.Economy += 2;" },
            new string[0]                                                
        };

        
        
        

        
        internal const string SubsidyLabel = "对经济作物的必要补贴";
        internal const int SubsidyDelta = -2;

        
        internal const string ExportsLabel = "索德兰农副产品畅销国际";
        internal const int ExportsDelta = 1;

        





        internal const string SubsidyCondition = SubsidyOn;

        








        internal const string ExportsCondition = ExportsFlag + " && " + SubsidyOn;

        







        internal const string SubsidyPreviewCondition = AgriSigned;

        
        internal const string ExportsPreviewCondition = ExportsFlag + " && " + AgriSigned;

        
        
        

        private static ManualLogSource _log;
        private static bool _loggedInstall;
        

        private static int _lastTurnSeen;
        private static bool _preCaptured;
        private static int _preBudget = int.MinValue, _preSollist = int.MinValue,
                           _preMalenyevist = int.MinValue, _preEconomy = int.MinValue;

        internal static void Init(ManualLogSource log)
        {
            _log = log;
            FarmingMode.Init(log);
            OiLua.Init(log);
        }

        

        
        internal static void DeclareAll()
        {
            try
            {
                FarmingMode.Declare();
                ArticyVars.DeclareBool(HydroFlag);
                ArticyVars.DeclareBool(ExportsFlag);
                ArticyVars.DeclareBool(HydroSigned);
                ArticyVars.DeclareBool(AgriSigned);
                ArticyVars.DeclareBool(SubsidyOn);
                for (int b = 0; b < TurnBits; b++)
                {
                    ArticyVars.DeclareBool(HydroTurn + "B" + b);
                    ArticyVars.DeclareBool(AgriTurn + "B" + b);
                }
                for (int i = 0; i < HydroSteps.Length; i++) ArticyVars.DeclareBool(HydroSteps[i]);
                for (int i = 0; i < AgriSteps.Length; i++) ArticyVars.DeclareBool(AgriSteps[i]);
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313] DeclareAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        
        internal static void OnGameLoaded()
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                DeclareAll();
                _preCaptured = false;                       
                _lastTurnSeen = 0;                          
                FarmingMode.Seed("读档/新战役");
                FarmingMode.EnsureInvariant("读档/新战役");
                if (!_loggedInstall)
                {
                    _loggedInstall = true;
                    bool self, div;
                    bool ok = FarmingMode.Holds(out self, out div);
                    Info("[OI][decree21313] 装载完成：法令1 flag=" + OiLua.IsTrue(HydroFlag)
                        + " 法令2 signed=" + OiLua.IsTrue(AgriSigned)
                        + " | 农业 自给=" + self + " 多样=" + div + " 不变量=" + (ok ? "OK" : "VIOLATED"));
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313] OnGameLoaded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        





        internal static void OnBeforeSign(string panelName, object panelInstance)
        {
            try
            {
                _preCaptured = false;
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                
                
                if (!IsOurPanel(panelName, panelInstance)) return;
                DeclareAll();
                _preBudget = ReadInt("BaseGame.GovernmentBudget", -40, 40);
                _preSollist = ReadInt("BaseGame.Sollist", -60, 60);
                _preMalenyevist = ReadInt("BaseGame.Malenyevist", 0, 120);
                _preEconomy = ReadInt("BaseGame.Economy", 0, 120);
                _preCaptured = true;
            }
            catch (Exception e)
            {
                _preCaptured = false;
                Warn("[OI][decree21313][sign] 签署前快照异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        





        internal static void OnSignConfirmed(string panelName, object panelInstance, object decreeArg)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                if (!IsOurPanel(panelName, panelInstance)) { _preCaptured = false; return; }
                DeclareAll();
                ProbeArg(decreeArg);

                bool hydroNow = OiLua.IsTrue(HydroFlag);
                bool agriNow = OiLua.IsTrue(FarmingMode.Diverse);
                bool hydroActive = OiLua.IsTrue(HydroSigned);
                bool agriActive = OiLua.IsTrue(AgriSigned);

                if (!hydroNow && !agriNow)
                {
                    Info("[OI][decree21313][sign] 本面板未签署我方两条新法令（两个开关均未变为真）");
                    _preCaptured = false;
                    return;
                }
                if (hydroNow && !hydroActive) ActivateHydro("签署钩子");
                if (agriNow && !agriActive) ActivateAgri("签署钩子", true);

                
                
                
                if (FastForwardOn())
                {
                    if (hydroNow) FastForward("索尔大坝现代化", HydroSteps, HydroEffects, false);
                    if (agriNow) FastForward("经济作物补贴", AgriSteps, AgriEffects, true);
                }
                if ((hydroNow && hydroActive && agriNow && agriActive))
                    Info("[OI][decree21313][sign] 两条新法令均已签署并已登记（本次为重复确认，无新动作）");

                _preCaptured = false;
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][sign] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        












        internal static bool IsOurPanel(string panelName, object panelInstance)
        {
            try
            {
                if (string.Equals(panelName, OurDecrees.PanelName, StringComparison.Ordinal)) return true;
                if (panelInstance == null) return false;
                var data = Reflect.Prop(panelInstance, "currentOneTimeDecreesPanelData");
                var nm = Reflect.Str(Reflect.Prop(data, "NameInDatabase"));
                return string.Equals(nm, OurDecrees.PanelName, StringComparison.Ordinal);
            }
            catch { return false; }
        }

        
        private static void ProbeArg(object arg)
        {
            try
            {
                if (arg == null) { Info("[OI][decree21313][sign] arg0=null"); return; }
                string type = arg.GetType().Name;
                string name = Reflect.Str(Reflect.Prop(arg, "NameInDatabase")) ?? "(无 NameInDatabase)";
                Info("[OI][decree21313][sign] arg0 type=" + type + " NameInDatabase=" + name);
            }
            catch (Exception e)
            {
                Info("[OI][decree21313][sign] arg0 诊断失败：" + e.GetType().Name);
            }
        }

        

        



        internal static void OnTurnEnd(int turn)
        {
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
                DeclareAll();

                
                
                if (turn > 0) _lastTurnSeen = turn;

                
                if (OiLua.IsTrue(HydroFlag) && !OiLua.IsTrue(HydroSigned))
                    ActivateHydro("回合末补检");
                if (OiLua.IsTrue(FarmingMode.Diverse) && !OiLua.IsTrue(AgriSigned))
                    ActivateAgri("回合末补检", false);

                
                FarmingMode.EnsureInvariant("回合末");

                
                Advance("索尔大坝现代化", HydroSigned, HydroTurn, HydroSteps, HydroEffects, turn);
                Advance("经济作物补贴", AgriSigned, AgriTurn, AgriSteps, AgriEffects, turn);

                
                
                
                
                
                TryEnableSubsidy(turn);
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][turn] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void ActivateHydro(string why)
        {
            var sb = new StringBuilder();
            bool repaired = false;

            
            if (_preCaptured)
            {
                repaired |= RepairDelta(sb, "BaseGame.GovernmentBudget", _preBudget, -2, -40, 40);
                repaired |= RepairDelta(sb, "BaseGame.Sollist", _preSollist, +1, -60, 60);
                repaired |= RepairDelta(sb, "BaseGame.Economy", _preEconomy, +1, 0, 120);
            }
            if (!OiLua.IsTrue(HydroFlag)) { sb.Append(HydroFlag).Append(" = true; "); repaired = true; }

            int turn = ReadSignTurn();
            sb.Append(HydroSigned).Append(" = true; ");
            AppendTurnBits(sb, HydroTurn, turn);

            bool ok = OiLua.RunInstant(sb.ToString());
            Info("[OI][decree21313][sign] ★ 法令1『索尔大坝现代化』已登记（" + why + "）turn=" + DescribeTurn(turn)
                + " 补漏=" + repaired + " run=" + ok
                + " | 词条=" + OiLua.IsTrue(HydroFlag)
                + "｜预算=" + ShowInt("BaseGame.GovernmentBudget", -40, 40)
                + " 索尔值=" + ShowInt("BaseGame.Sollist", -60, 60)
                + " 全国ed=" + ShowInt("BaseGame.Economy", 0, 120)
                + "｜lua=" + OiLua.Brief(sb.ToString()));
        }

        private static void ActivateAgri(string why, bool evaluateBranch)
        {
            var sb = new StringBuilder();
            bool repaired = false;

            
            bool branch = OiLua.IsTrue(
                "BaseGame.Policy_Law_EmergencyDecree == false && BaseGame.Situation_Economy_GlobalTradeWar == false");

            if (_preCaptured)
            {
                repaired |= RepairDelta(sb, "BaseGame.GovernmentBudget", _preBudget, -3, -40, 40);
                repaired |= RepairDelta(sb, "BaseGame.Malenyevist", _preMalenyevist, +2, 0, 120);
                repaired |= RepairDelta(sb, "BaseGame.Economy", _preEconomy, branch ? 1 : 0, 0, 120);
            }

            
            bool self, div;
            if (!FarmingMode.Holds(out self, out div) || !(div && !self))
            {
                sb.Append(FarmingMode.Diverse).Append(" = true; ")
                  .Append(FarmingMode.SelfSuff).Append(" = false; ");
                repaired = true;
            }

            if (branch && !OiLua.IsTrue(ExportsFlag))
            {
                sb.Append(ExportsFlag).Append(" = true; ");
                repaired = true;
            }

            int turn = ReadSignTurn();
            sb.Append(AgriSigned).Append(" = true; ");
            AppendTurnBits(sb, AgriTurn, turn);

            bool ok = OiLua.RunInstant(sb.ToString());

            bool self2, div2;
            bool inv = FarmingMode.Holds(out self2, out div2);
            Info("[OI][decree21313][sign] ★ 法令2『经济作物补贴』已登记（" + why + "）turn=" + DescribeTurn(turn)
                + " 分支=" + branch + (evaluateBranch ? "" : "（★ 补检路径 ⇒ 分支判定时点晚于签署，属边角）")
                + " 补漏=" + repaired + " run=" + ok
                + " | 自给=" + self2 + " 多样=" + div2 + " 不变量=" + (inv ? "OK" : "VIOLATED")
                + " 农副产品=" + OiLua.IsTrue(ExportsFlag)
                
                
                + " ｜★诊断 signed=" + OiLua.IsTrue(AgriSigned)
                + " subsidyOn=" + OiLua.IsTrue(SubsidyOn)
                + " agriStep1=" + OiLua.IsTrue(AgriSteps[0])
                + "｜预算=" + ShowInt("BaseGame.GovernmentBudget", -40, 40)
                + " 左值=" + ShowInt("BaseGame.Malenyevist", 0, 120)
                + " 全国ed=" + ShowInt("BaseGame.Economy", 0, 120)
                + "｜lua=" + OiLua.Brief(sb.ToString()));
        }

        
        private static bool RepairDelta(StringBuilder sb, string varName, int before, int expectedDelta, int lo, int hi)
        {
            if (before == int.MinValue)   
            {
                Warn("[OI][decree21313][sign] 快照读不到 " + varName + "（超出扫描区间 " + lo + ".." + hi
                    + "）⇒ 跳过该项补漏（不改动）");
                return false;
            }
            int now = ReadInt(varName, lo, hi);
            if (now == int.MinValue)
            {
                Warn("[OI][decree21313][sign] 复核读不到 " + varName + " ⇒ 跳过该项补漏（不改动）");
                return false;
            }
            int observed = now - before;
            int need = expectedDelta - observed;
            if (need == 0) return false;

            Warn("[OI][decree21313][sign] ★ OnDecreeEnact 疑似未完整执行：" + varName
                + " 期望 " + Sign(expectedDelta) + " 实测 " + Sign(observed) + " ⇒ 补 " + Sign(need));
            sb.Append(varName).Append(need > 0 ? " += " : " -= ").Append(Math.Abs(need)).Append("; ");
            return true;
        }

        

        

        internal static bool FastForwardOn()
        {
            try
            {
                var e = OIConfig.FastForwardDelayedEffects;
                return e != null && e.Value;
            }
            catch { return false; }
        }

        















        private static void FastForward(string label, string[] stepVars, string[][] effects, bool enableSubsidy)
        {
            try
            {
                var sb = new StringBuilder();
                int applied = 0;
                for (int i = 0; i < stepVars.Length; i++)
                {
                    if (OiLua.IsTrue(stepVars[i])) continue;          
                    var fx = effects != null && i < effects.Length ? effects[i] : null;
                    if (fx != null) foreach (var one in fx) sb.Append(one).Append(' ');
                    sb.Append(stepVars[i]).Append(" = true; ");        
                    applied++;
                }
                if (enableSubsidy && !OiLua.IsTrue(SubsidyOn))
                {
                    sb.Append(SubsidyOn).Append(" = true; ");
                    applied++;
                }
                if (applied == 0)
                {
                    Info("[OI][decree][debug] 快速推进：'" + label + "' 全部步已置闩，无需应用（幂等跳过）");
                    return;
                }

                bool ok = OiLua.RunInstant(sb.ToString());
                if (ok)
                {
                    Warn("[OI][decree][debug] 快速推进已启用：'" + label + "' 的 T+1/T+2/T+3 效果已立即应用并置闩"
                        + "（步骤数=" + applied + (enableSubsidy ? "，含每回合收支起算闩" : "") + "）"
                        + "｜回读置闩=" + ReadAllLatched(stepVars) + " 起算闩=" + OiLua.IsTrue(SubsidyOn));
                }
                else
                {
                    Warn("[OI][decree][debug] ★ 快速推进**失败**：'" + label + "' 的延迟效果未被应用"
                        + "（lua=" + OiLua.Brief(sb.ToString()) + "）⇒ 正常回合路径仍会按 T+N 补齐");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][decree][debug] 快速推进异常（已吞，正常路径仍会按 T+N 补齐）："
                    + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static bool ReadAllLatched(string[] stepVars)
        {
            for (int i = 0; i < stepVars.Length; i++)
                if (!OiLua.IsTrue(stepVars[i])) return false;
            return true;
        }

        

        
















        private static void TryEnableSubsidy(int turn)
        {
            try
            {
                if (turn <= 0) return;
                if (!OiLua.IsTrue(AgriSigned)) return;      
                if (OiLua.IsTrue(SubsidyOn)) return;        

                int signedTurn = ReadTurnBits(AgriTurn);
                if (signedTurn <= 0)
                {
                    
                    
                    Warn("[OI][decree21313][subsidy] 已签法令2 但签署回合号读不到 ⇒ 本边界不起算（下次再判）turn=" + turn);
                    return;
                }
                if (turn <= signedTurn) return;             

                bool ok = OiLua.RunInstant(SubsidyOn + " = true; ");
                Info("[OI][decree21313][subsidy] ★ 每回合收支起算（次回合起算已满足）：turn=" + turn
                    + " signedTurn=" + signedTurn + " run=" + ok
                    + " 回读=" + OiLua.IsTrue(SubsidyOn)
                    + " ⇒ 两条规则（" + SubsidyLabel + " " + Sign(SubsidyDelta)
                    + " / " + ExportsLabel + " " + Sign(ExportsDelta) + "）自本回合起入账");
            }
            catch (Exception e)
            {
                Warn("[OI][decree21313][subsidy] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        

        private static void Advance(string label, string signedVar, string turnPrefix,
                                    string[] stepVars, string[][] effects, int turn)
        {
            if (turn <= 0) return;
            if (!OiLua.IsTrue(signedVar)) return;

            int signedTurn = ReadTurnBits(turnPrefix);
            if (signedTurn <= 0)
            {
                
                Warn("[OI][decree21313][turn] " + label + " 已签但回合号读不到 ⇒ 以当前 turn=" + turn
                    + " 作锚（延迟效果可能整体晚一回合）");
                var sb0 = new StringBuilder();
                AppendTurnBits(sb0, turnPrefix, turn);
                OiLua.RunInstant(sb0.ToString());
                signedTurn = turn;
            }

            for (int i = 0; i < stepVars.Length; i++)
            {
                if (OiLua.IsTrue(stepVars[i])) continue;
                int due = signedTurn + (i + 1);
                if (turn < due) return;                     

                var sb = new StringBuilder();
                var fx = effects != null && i < effects.Length ? effects[i] : null;
                if (fx != null) foreach (var s in fx) sb.Append(s).Append(' ');
                sb.Append(stepVars[i]).Append(" = true; ");  

                bool ok = OiLua.RunInstant(sb.ToString());
                Info("[OI][decree21313][turn] ★ " + label + " 第 " + (i + 1) + " 步到期：turn=" + turn
                    + " signedTurn=" + signedTurn + " due=" + due + " run=" + ok
                    + " 效果=" + (fx == null || fx.Length == 0 ? "（仅推进闩）" : string.Join(" ", fx)));
            }
        }

        

        
        internal static int ReadCurrentTurn()
        {
            try
            {
                if (!OiLua.IsTrue("BaseGameSetup.CurrentTurn >= 1")) return 0;   
                int lo = 1, hi = (1 << TurnBits) - 1;
                while (lo < hi)
                {
                    int mid = (lo + hi + 1) / 2;
                    if (OiLua.IsTrue("BaseGameSetup.CurrentTurn >= " + mid)) lo = mid; else hi = mid - 1;
                }
                return lo;
            }
            catch { return 0; }
        }

        










        internal static int ReadSignTurn()
        {
            int t = ReadCurrentTurn();
            if (t > 0) return t;
            if (_lastTurnSeen > 0) return _lastTurnSeen;
            return 0;
        }

        internal static void AppendTurnBits(StringBuilder sb, string prefix, int turn)
        {
            int v = turn < 0 ? 0 : (turn > (1 << TurnBits) - 1 ? (1 << TurnBits) - 1 : turn);
            for (int b = 0; b < TurnBits; b++)
                sb.Append(prefix).Append('B').Append(b).Append(" = ")
                  .Append(((v >> b) & 1) != 0 ? "true" : "false").Append("; ");
        }

        internal static int ReadTurnBits(string prefix)
        {
            int v = 0;
            for (int b = 0; b < TurnBits; b++)
                if (OiLua.IsTrue(prefix + "B" + b)) v |= 1 << b;
            return v;
        }

        internal static string DescribeTurn(int t) { return t <= 0 ? "未知" : t.ToString(); }

        

        
        internal static int ReadInt(string varName, int lo, int hi)
        {
            for (int v = lo; v <= hi; v++)
                if (OiLua.IsTrue(varName + " == " + v)) return v;
            return int.MinValue;
        }

        internal static string ShowInt(string varName, int lo, int hi)
        {
            int v = ReadInt(varName, lo, hi);
            return v == int.MinValue ? "读不到" : v.ToString();
        }

        private static string Sign(int v) { return v > 0 ? "+" + v : v.ToString(); }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
    }
}
