








































using System;
using System.Collections;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using Suzerain.Shared;

namespace Oikonomia
{
    internal static class RegionEDT11
    {
        internal const string BusOwner = "Oikonomia.RegionEDT11";
        private const int BusPrio = 1250;          

        
        internal const int Turn = 11;

        
        internal const string ElectionSpeechFragment = "Turn_Endings_A_ElectionSpeech";

        
        internal const int FallbackStepNo = 2;

        private static ManualLogSource _log;
        private static bool _installed;
        private static bool _payloadDelivered;
        private static bool _loggedNotDelivered, _loggedMismatch, _loggedAddFail, _loggedNoHook;
        private static bool _loggedProbe, _loggedWarwinUnknown, _loggedWarwinFalse, _loggedStepByNumber;
        
        private static bool _loggedListNotEnumerable;
        private static int _addCalls, _addOk, _errLogged;
        private static string _lastKey, _lastVerdict;
        private static Type _tGameFlow;
        private static MethodInfo _miAddToCurrentStep;

        private static void L(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void W(string s) { try { _log?.LogWarning(s); } catch { } }

        
        internal static void NotePayloadDelivered()
        {
            _payloadDelivered = true;
        }

        internal static bool PayloadDelivered { get { return _payloadDelivered; } }

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            if (log != null) _log = log;
            if (_installed) return;
            _installed = true;
            try
            {
                _tGameFlow = Reflect.FindType(asm, "GameFlow");
                if (_tGameFlow == null)
                {
                    miss++;
                    W(RegionED.LogTag + "[t11] ✘ GameFlow 类型找不到（4.0.0 应在 Suzerain.Runtime）"
                      + " ⇒ 数据仍会注入，但**没有任何使能钩子** ⇒ T11 的重建决策不会出现（看不见 ≠ 没注入）");
                    return;
                }
                _miAddToCurrentStep = Reflect.FindMethod(_tGameFlow, "AddToCurrentStep", 1);
                MethodInfo mEval = Reflect.FindMethod(_tGameFlow, "EvaluateCurrentStep", 0);
                if (_miAddToCurrentStep == null || mEval == null)
                {
                    miss++;
                    W(RegionED.LogTag + "[t11] ✘ 反射不到 "
                      + "AddToCurrentStep=" + (_miAddToCurrentStep != null)
                      + " EvaluateCurrentStep=" + (mEval != null)
                      + " ⇒ 无使能通道（T11 的决策不会出现）");
                    return;
                }
                if (harmony == null)
                {
                    miss++;
                    W(RegionED.LogTag + "[t11] ✘ harmony=null ⇒ 钩子不装（决策不会出现）");
                    return;
                }
                PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, mEval, PatchScope.Any, BusPrio,
                    ctx => Pre_EvaluateCurrentStep());
                PatchBus.SubscribePostfix(harmony, BusOwner, mEval, PatchScope.Any, BusPrio,
                    ctx => Post_EvaluateCurrentStep());
                ok++;
                L(RegionED.LogTag + "[t11] 安装完成：使能通道 = GameFlow.EvaluateCurrentStep prefix"
                  + "（在 fragment 枚举之前调 AddToCurrentStep）｜AddToCurrentStep 可反射="
                  + (_miAddToCurrentStep != null) + "｜目标 = turn " + Turn
                  + " 的「" + ElectionSpeechFragment + "」那一步｜决策名=" + RegionEDCore.DecisionName);
                L(RegionED.LogTag + "[t11][判据] 『决策已弹出』的正判据 = 面板出现「"
                  + RegionEDCore.DecisionTitle + "」；"
                  + "游戏侧判据 = GameFlow 的 EnabledNotDoneStoryFragmentsNames 里有 " + RegionEDCore.DecisionName
                  + "（本类每次塞完都会打一行 `[OI][regionED][t11][probe]`）");
            }
            catch (Exception e)
            {
                miss++;
                W(RegionED.LogTag + "[t11] 安装异常（已隔离）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        private static void Pre_EvaluateCurrentStep()
        {
            try
            {
                if (!EconomyConfig.RegionEDOn) return;
                if (!RegionEDGate.Allowed) return;                 

                if (!_payloadDelivered)
                {
                    if (!_loggedNotDelivered)
                    {
                        _loggedNotDelivered = true;
                        L(RegionED.LogTag + "[t11] ⚠ 决策载荷还没交付给装载器（GetJson(\"DecisionData\") 还没被问过）"
                          + " ⇒ 本次不塞（这是**时序**，不是失败；表一到就会在后面的 step 补上）");
                    }
                    return;
                }
                if (_miAddToCurrentStep == null || _tGameFlow == null)
                {
                    if (!_loggedNoHook)
                    {
                        _loggedNoHook = true;
                        W(RegionED.LogTag + "[t11] ✘ 没有 AddToCurrentStep（反射不到）⇒ 无法使能");
                    }
                    return;
                }

                object stepEntry = Reflect.GetStatic(_tGameFlow, "currentStep", out _);
                if (!Reflect.Usable(stepEntry)) return;            

                int turn = ReadFlowInt("CurrentTurnNo", "currentTurnNo");
                int stepNo = ReadFlowInt("CurrentStepNo", "currentStepNo");
                if (turn != Turn) return;

                
                bool isTarget;
                string howStep;
                bool hasSpeech = StepHasFragment(stepEntry, ElectionSpeechFragment, out howStep);
                if (hasSpeech) { isTarget = true; howStep = "fragments 含 " + ElectionSpeechFragment; }
                else if (howStep == null)
                {
                    
                    isTarget = stepNo == FallbackStepNo;
                    if (!_loggedStepByNumber)
                    {
                        _loggedStepByNumber = true;
                        W(RegionED.LogTag + "[t11] ⚠ 读不到 currentStep.Fragments ⇒ 退回**步号判据** step=="
                          + FallbackStepNo + "（硬编码，跨版本脆）｜turn=" + turn + " step=" + stepNo);
                    }
                    howStep = "步号=" + stepNo;
                }
                else { isTarget = false; howStep = "fragments 不含 " + ElectionSpeechFragment; }

                if (!isTarget)
                {
                    if (!_loggedMismatch)
                    {
                        _loggedMismatch = true;
                        L(RegionED.LogTag + "[t11] 本步不是目标（turn=" + turn + " step=" + stepNo
                          + "｜" + howStep + "）⇒ 不塞");
                    }
                    return;
                }

                
                string howWar;
                Tri warwin = OiLua.Eval(RegionEDCore.WarWinGuard, out howWar);
                if (warwin != Tri.True)
                {
                    if (warwin == Tri.Unknown)
                    {
                        if (!_loggedWarwinUnknown)
                        {
                            _loggedWarwinUnknown = true;
                            W(RegionED.LogTag + "[t11] warwin=**unknown**（" + (howWar ?? "-")
                              + "）⇒ 不塞决策（三态，不冒充 false/true）");
                        }
                    }
                    else if (!_loggedWarwinFalse)
                    {
                        _loggedWarwinFalse = true;
                        L(RegionED.LogTag + "[t11] warwin=false ⇒ 没赢得伦堡战争 ⇒ 不塞决策（正常分支）");
                    }
                    return;
                }

                
                int loadId = 0;
                try { loadId = CampaignGate.LoadId; } catch { }
                string key = turn + "|" + stepNo + "|L" + loadId;
                if (string.Equals(key, _lastKey, StringComparison.Ordinal)) return;
                
                
                
                

                _addCalls++;
                bool invoked;
                string why = null;
                try
                {
                    object r;
                    invoked = Reflect.TryInvokeStatic(_tGameFlow, "AddToCurrentStep",
                        new object[] { RegionEDCore.DecisionName }, out r, out why);
                }
                catch (Exception e)
                {
                    invoked = false;
                    why = e.GetType().Name + ": " + (e.InnerException ?? e).Message;
                }
                if (invoked)
                {
                    _lastKey = key;      
                    _addOk++;
                    L(RegionED.LogTag + "[t11] 已把决策 " + RegionEDCore.DecisionName + " 塞进当前 step"
                      + "（turn=" + turn + " step=" + stepNo + "｜" + howStep + "｜warwin=true）"
                      + "｜累计调用=" + _addCalls + " 成功=" + _addOk);
                }
                else if (!_loggedAddFail)
                {
                    _loggedAddFail = true;
                    W(RegionED.LogTag + "[t11] ✘ AddToCurrentStep 调用失败：" + (why ?? "(无原因)")
                      + "｜turn=" + turn + " step=" + stepNo);
                }
            }
            catch (Exception e)
            {
                if (_errLogged < 3)
                {
                    _errLogged++;
                    W(RegionED.LogTag + "[t11] Prefix 异常（已吞，游戏不受影响）：" + e.GetType().Name + ": " + e.Message);
                }
            }
        }

        
        
        

        private static void Post_EvaluateCurrentStep()
        {
            try
            {
                if (!EconomyConfig.RegionEDOn) return;
                if (_tGameFlow == null) return;
                object lEND = Reflect.GetStatic(_tGameFlow, "EnabledNotDoneStoryFragmentsNames", out _);
                object lE = Reflect.GetStatic(_tGameFlow, "EnabledStoryFragmentsNames", out _);
                object lD = Reflect.GetStatic(_tGameFlow, "DoneStoryFragmentsNames", out _);
                object lX = Reflect.GetStatic(_tGameFlow, "DisabledStoryFragmentsNames", out _);
                if (lEND == null && lE == null && lD == null && lX == null) return;

                bool inEND = ContainsString(lEND, RegionEDCore.DecisionName);
                bool inE = ContainsString(lE, RegionEDCore.DecisionName);
                bool inD = ContainsString(lD, RegionEDCore.DecisionName);
                bool inX = ContainsString(lX, RegionEDCore.DecisionName);

                int turn = ReadFlowInt("CurrentTurnNo", "currentTurnNo");
                int stepNo = ReadFlowInt("CurrentStepNo", "currentStepNo");
                int loadId = 0;
                try { loadId = CampaignGate.LoadId; } catch { }

                string verdict = inEND ? "能弹" : (inE ? "已启用" : (inD ? "已完成" : (inX ? "被禁用" : "读不到/未出现")));
                string k = turn + "|" + stepNo + "|" + verdict + "|L" + loadId;
                if (string.Equals(k, _lastVerdict, StringComparison.Ordinal)) return;
                _lastVerdict = k;

                if (_loggedProbe) { } else _loggedProbe = true;
                L(RegionED.LogTag + "[t11][probe] turn=" + turn + " step=" + stepNo
                  + " 已在=" + verdict + "（enabledNotDone=" + inEND + " enabled=" + inE
                  + " done=" + inD + " disabled=" + inX + "）");
                if (!inEND && !inE && !inD && !inX && _lastKey != null)
                {
                    W(RegionED.LogTag + "[t11][probe] ✘ 我们刚塞过（key=" + _lastKey + "）但 4 张名字表里都没出现 "
                      + RegionEDCore.DecisionName + " ⇒ 三条链里有一条没成："
                      + "[OI][veins][DecisionData]（数据交付）／[OI][regionED][t11]（AddToCurrentStep 有没有调到）"
                      + "／决策自身 IsEnabled（StoryFragmentCondition 是空串 ⇒ 应为 true）");
                }
            }
            catch (Exception e)
            {
                if (_errLogged < 3)
                {
                    _errLogged++;
                    W(RegionED.LogTag + "[t11] Postfix 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                }
            }
        }

        
        
        

        
        private static int ReadFlowInt(string propertyName, string fieldName)
        {
            try
            {
                string why;
                object v = Reflect.GetStatic(_tGameFlow, propertyName, out why);
                if (v != null) return Reflect.ToInt(v);
                object f = Reflect.GetStatic(_tGameFlow, fieldName, out why);
                if (f != null) return Reflect.ToInt(f);
            }
            catch { }
            return -1;
        }

        









        private static bool StepHasFragment(object stepEntry, string fragment, out string how)
        {
            how = null;
            try
            {
                if (stepEntry == null) return false;
                object frags = Reflect.Prop(stepEntry, "Fragments");
                if (frags == null) return false;
                var items = Il2CppListScan.Items(frags);
                if (items == null) return false;      
                bool found = false;
                int n = 0;
                for (int i = 0; i < items.Count; i++)
                {
                    object o = items[i];
                    n++;
                    string s = o as string;
                    if (s == null) { try { s = o.ToString(); } catch { s = null; } }
                    if (string.Equals(s, fragment, StringComparison.Ordinal)) found = true;
                }
                how = "读了 " + n + " 个 fragment";
                return found;
            }
            catch { how = null; return false; }
        }

        





        private static bool ContainsString(object list, string name)
        {
            if (list == null || string.IsNullOrEmpty(name)) return false;
            try
            {
                var items = Il2CppListScan.Items(list);
                if (items == null)
                {
                    if (!_loggedListNotEnumerable)
                    {
                        _loggedListNotEnumerable = true;
                        W(RegionED.LogTag + "[t11] ⚠ 名字表**不可枚举**（既没有 get_Item(int)+Count 也不是 IEnumerable）"
                          + " ⇒ 本次判据作废（不是「没在表里」）：" + (name ?? "-"));
                    }
                    return false;
                }
                for (int i = 0; i < items.Count; i++)
                {
                    object o = items[i];
                    if (o == null) continue;
                    string s = o as string;
                    if (s == null) { try { s = o.ToString(); } catch { s = null; } }
                    if (string.Equals(s, name, StringComparison.Ordinal)) return true;
                }
            }
            catch { }
            return false;
        }

        
        internal static string Describe()
        {
            var sb = new StringBuilder();
            sb.Append("t11enabled=").Append(EconomyConfig.RegionEDOn ? "true" : "false")
              .Append(" delivered=").Append(_payloadDelivered)
              .Append(" addCalls=").Append(_addCalls)
              .Append(" addOk=").Append(_addOk)
              .Append(" hook=").Append(_miAddToCurrentStep != null)
              .Append(" decision=").Append(RegionEDCore.DecisionName);
            return sb.ToString();
        }
    }
}
