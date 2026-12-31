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
    

























































    internal static class OurBills
    {
        internal const string BusOwner = "Oikonomia.OurBills";

        




        private const int BusPrio = 1200;

        private static ManualLogSource _log;
        private static bool _installed;
        private static bool _billDelivered;      
        private static bool _deliveredLogged;
        private static bool _verified;           

        
        private static Type _tGameFlow;
        private static Type _tEntityDataManager;
        private static MethodInfo _miAddToCurrentStep;

        
        private static int _addCalls, _addOk;
        private static bool _loggedNotDelivered, _loggedAddFail, _loggedNoHook;
        private static bool _loggedMismatch;
        private static bool _loggedGateBlocked;
        private static bool _loggedVarsDeclared;
        private static int _errLogged;
        private static readonly ProbeCriteria.RepeatGuard _probeGuard = new ProbeCriteria.RepeatGuard();
        
        private static readonly OurBillsCore.EnableGate _gate = new OurBillsCore.EnableGate();

        private static void L(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void W(string s) { try { _log?.LogWarning(s); } catch { } }

        
        
        

        



        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            if (_installed) return;

            try
            {
                if (!EconomyConfig.BillsOn)
                {
                    miss++;
                    L("[OI][bills] 关闭（cfg [Bills] Enabled=false）⇒ 不注册载荷、不声明变量、不挂钩子"
                      + "（置 true 即启用：注入 1 条占位法案 + 在目标回合/步把它塞进当前 step）");
                    return;
                }
                
                
                
                
                
                _installed = true;

                
                EnsureOwnVariables();

                
                VeinsInject.Register(BusOwner, "BillData", OurBillsCore.BillName,
                    OurBillsCore.BuildEntries, OnBillDataApplied, Gate);

                
                _tGameFlow = Reflect.FindType(asm, "GameFlow");
                _tEntityDataManager = Reflect.FindType(asm, "EntityDataManager");
                if (_tGameFlow == null)
                {
                    miss++;
                    W("[OI][bills] ✘ GameFlow 类型找不到（4.0.0 应在 Suzerain.Runtime）⇒ 数据仍会注入，"
                      + "但**没有任何使能钩子** ⇒ 法案不会出现在任何 step（看不见 ≠ 没注入）");
                    return;
                }

                
                
                
                _miAddToCurrentStep = Reflect.FindMethod(_tGameFlow, "AddToCurrentStep", 1);
                if (_miAddToCurrentStep == null)
                {
                    miss++;
                    W("[OI][bills] ✘ GameFlow.AddToCurrentStep(string) 反射不到 ⇒ 无使能通道"
                      + "（数据仍会注入；此时只能靠改 bundle 那条路）");
                }

                
                MethodInfo mEval = Reflect.FindMethod(_tGameFlow, "EvaluateCurrentStep", 0);
                if (mEval == null)
                {
                    miss++;
                    W("[OI][bills] ✘ GameFlow.EvaluateCurrentStep() 反射不到 ⇒ 无使能钩点");
                    return;
                }

                if (harmony == null)
                {
                    miss++;
                    W("[OI][bills] ✘ harmony=null ⇒ 钩子不装（数据仍会注入，但法案不会出现）");
                    return;
                }

                try
                {
                    
                    PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, mEval, PatchScope.Any, BusPrio,
                        ctx => Pre_EvaluateCurrentStep());
                    
                    PatchBus.SubscribePostfix(harmony, BusOwner, mEval, PatchScope.Any, BusPrio,
                        ctx => Post_EvaluateCurrentStep());
                    ok++;
                }
                catch (Exception e)
                {
                    miss++;
                    W("[OI][bills] ✘ 订阅 GameFlow.EvaluateCurrentStep 失败：" + e.GetType().Name + ": " + e.Message);
                    return;
                }

                L("[OI][bills] 安装完成：表=BillData 条目=1（NameInDatabase=" + OurBillsCore.BillName
                  + "，Id=" + OurBillsCore.BillId + "）");
                L("[OI][bills] 变量声明：" + string.Join(" / ", OurBillsCore.OwnVariables)
                  + "（ArticyVars.DeclareBool；引擎未就绪时会挂 Pending，随后自愈补登记）");
                L("[OI][bills] 使能通道：钩 GameFlow.EvaluateCurrentStep prefix（在 fragment 枚举之前调 "
                  + "AddToCurrentStep）＋ postfix 只读判据｜AddToCurrentStep 可反射="
                  + (_miAddToCurrentStep != null)
                  + "｜cfg[TurnNo]=" + EconomyConfig.BillsTurnNoValue
                  + " cfg[StepNo]=" + EconomyConfig.BillsStepNoValue + "（0=任意）");
                L("[OI][bills] 不调 GameFlow.EnableBill：它会把 StoryFragmentCondition 写成一个未解析的静态值"
                  + "（配方 §7 U2 未定）；我们的 bill 的条件本来就是 \"\" ⇒ IsEnabled 直接 true");
                L("[OI][bills][判据] 『已在』= 游戏自己那四张名字表里有没有 " + OurBillsCore.BillName
                  + "（GameFlow.EnabledNotDoneStoryFragmentsNames / EnabledStoryFragmentsNames / "
                  + "DoneStoryFragmentsNames / DisabledStoryFragmentsNames）"
                  + " ｜ 是 ⇒ 该出现（点霍尔索德 token 看按钮）｜否 ⇒ 真失败｜已完成 ⇒ 玩家签过了（正常）"
                  + "｜读不到 ⇒ 判据还没就绪（不算失败）");
            }
            catch (Exception e)
            {
                miss++;
                W("[OI][bills] 安装异常（已隔离，本体不受影响）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        






        private static void EnsureOwnVariables()
        {
            try
            {
                int okc = 0;
                var names = OurBillsCore.OwnVariables;
                for (int i = 0; i < names.Length; i++)
                    if (ArticyVars.DeclareBool(names[i])) okc++;
                if (!_loggedVarsDeclared)
                {
                    _loggedVarsDeclared = true;
                    L("[OI][bills][vars] 声明结果：" + okc + "/" + names.Length
                      + "（" + string.Join(" / ", names) + "）"
                      + " ｜真登记是否成功看同轮的 [OI][vars] 行（`登记 <名字> via=DeclareBool 引擎侧=✓/✘`）");
                }
            }
            catch (Exception e)
            {
                if (_errLogged < 3) { _errLogged++; W("[OI][bills][vars] 声明异常（已吞）：" + e.GetType().Name + ": " + e.Message); }
            }
        }

        
        
        

        





        private static bool Gate()
        {
            if (!EconomyConfig.BillsOn) return true;
            bool blocked;
            try { blocked = !CampaignGate.DataInjectionAllowed(CampaignMode.BaseOnly); }
            catch { return false; }          
            if (blocked && !_loggedGateBlocked)
            {
                _loggedGateBlocked = true;
                L("[OI][bills][gate] 载荷闸门阻断：CampaignGate=" + CampaignGate.Describe()
                  + " ⇒ 本次 BillData 不注入（原文原样放行）");
            }
            return blocked;
        }

        
        private static void OnBillDataApplied()
        {
            _billDelivered = true;
            if (_deliveredLogged) return;
            _deliveredLogged = true;
            try
            {
                int before = -1, after = -1, merged = 0, already = 0, gateSkip = 0;
                VeinsInject.TryGetPayloadStats("BillData", out before, out after, out merged, out already, out gateSkip);
                L("[OI][bills] 载荷已交付：表=BillData items=" + before + "->" + after
                  + "（merged=" + merged + " already=" + already + " gateSkip=" + gateSkip + "）"
                  + " ｜marker=" + OurBillsCore.BillName
                  + " ｜★ 这只证明「交给装载器的文本里有我们那一条」；"
                  + "实体是否真被建立，看 [OI][bills][verify] 与 [OI][bills][probe] 两行");
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][bills] 交付统计异常（不影响注入）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        

















        private static void Pre_EvaluateCurrentStep()
        {
            try
            {
                if (!EconomyConfig.BillsOn) return;

                if (!_billDelivered)
                {
                    if (!_loggedNotDelivered)
                    {
                        _loggedNotDelivered = true;
                        L("[OI][bills][enable] ⚠ BillData 尚未交付（GetJson 还没问过这张表）⇒ 本次不使能"
                          + "（这是**时序**，不是失败；表一到就会在后面的 step 里补上）");
                    }
                    return;
                }

                if (_miAddToCurrentStep == null || _tGameFlow == null)
                {
                    if (!_loggedNoHook)
                    {
                        _loggedNoHook = true;
                        W("[OI][bills][enable] ✘ 没有 AddToCurrentStep（反射不到）⇒ 无法使能");
                    }
                    return;
                }

                
                
                
                int loadId = 0;
                try { loadId = CampaignGate.LoadId; } catch { }
                if (_gate.VarsNeedRefresh(loadId)) EnsureOwnVariables();

                
                
                object stepEntry = Reflect.GetStatic(_tGameFlow, "currentStep", out _);
                if (!Reflect.Usable(stepEntry)) return;

                int turn = ReadFlowInt("CurrentTurnNo", "currentTurnNo");
                int stepNo = ReadFlowInt("CurrentStepNo", "currentStepNo");
                int cfgTurn = EconomyConfig.BillsTurnNoValue;
                int cfgStep = EconomyConfig.BillsStepNoValue;

                if (!OurBillsCore.ShouldEnable(turn, stepNo, cfgTurn, cfgStep))
                {
                    
                    
                    if (!_loggedMismatch)
                    {
                        _loggedMismatch = true;
                        L(OurBillsCore.EnableLine(turn, stepNo, cfgTurn, cfgStep, true, true, null));
                    }
                    return;
                }

                
                if (!_gate.ShouldAct(turn, stepNo, cfgTurn, cfgStep, loadId)) return;

                _addCalls++;
                bool invoked;
                string why = null;
                try
                {
                    object r;
                    invoked = Reflect.TryInvokeStatic(_tGameFlow, "AddToCurrentStep",
                        new object[] { OurBillsCore.BillName }, out r, out why);
                }
                catch (Exception e)
                {
                    invoked = false;
                    why = e.GetType().Name + ": " + (e.InnerException ?? e).Message;
                }

                if (invoked)
                {
                    _addOk++;
                    L(OurBillsCore.EnableLine(turn, stepNo, cfgTurn, cfgStep, true, true, null)
                      + "（累计调用=" + _addCalls + " 成功=" + _addOk + "）");
                }
                else if (!_loggedAddFail)
                {
                    _loggedAddFail = true;
                    W(OurBillsCore.EnableLine(turn, stepNo, cfgTurn, cfgStep, true, false, why));
                }

                if (!_verified)
                {
                    _verified = true;
                    VerifyBillInTable();
                }
            }
            catch (Exception e)
            {
                if (_errLogged < 3)
                {
                    _errLogged++;
                    W("[OI][bills][enable] 异常（已吞，游戏不受影响）：" + e.GetType().Name + ": " + e.Message);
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

        
        
        

        





        private static void VerifyBillInTable()
        {
            try
            {
                if (_tEntityDataManager == null) return;
                string why1, why2;
                object filtered = Reflect.GetStatic(_tEntityDataManager, "BillsData", out why1);
                object all = Reflect.GetStatic(_tEntityDataManager, "AllBillsData", out why2);

                if (filtered == null && all == null)
                {
                    W("[OI][bills][verify] ⚠ 读不到 BillsData/AllBillsData（仪器问题，不是「找不到法案」）："
                      + why1 + " / " + why2);
                    return;
                }

                int nF = Reflect.Count(filtered), nA = Reflect.Count(all);
                
                
                
                
                
                int inF3 = NamePresence(filtered, OurBillsCore.BillName);
                int inA3 = NamePresence(all, OurBillsCore.BillName);
                if (inF3 < 0 && inA3 < 0)
                {
                    W("[OI][bills][verify] ⚠ 两张表都**枚举不了**（既没有 int 索引器 + Count，也不是 IEnumerable）"
                      + " ⇒ 这是**仪器问题**，不是「找不到法案」｜类型="
                      + (filtered != null ? filtered.GetType().Name : "(null)") + " / "
                      + (all != null ? all.GetType().Name : "(null)"));
                    return;
                }
                bool inF = inF3 > 0;
                bool inA = inA3 > 0;

                if (inF || inA)
                {
                    L("[OI][bills][verify] BillsData=" + nF + "（含我们=" + inF + "） AllBillsData=" + nA
                      + "（含我们=" + inA + "） ｜★ 法案已进**解析层** ⇒ 数据这一跳成立"
                      + "（下一步看 [OI][bills][probe] 的『已在』）");
                }
                else
                {
                    W("[OI][bills][verify] ✘ 表读到了，但按名找不到 " + OurBillsCore.BillName
                      + "：BillsData=" + nF + " AllBillsData=" + nA
                      + " ⇒ **找不到法案**（R4 的首查点：All 里也没有 ⇒ 合并没进实体；"
                      + "All 里有而 Bills 里没有 ⇒ StoryPacks 被剧情包过滤器砍了）");
                }
            }
            catch (Exception e)
            {
                W("[OI][bills][verify] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        






        private static int NamePresence(object list, string name)
        {
            if (list == null || string.IsNullOrEmpty(name)) return -1;
            try
            {
                var items = Il2CppListScan.Items(list);
                if (items == null) return -1;
                for (int i = 0; i < items.Count; i++)
                {
                    object item = items[i];
                    if (item == null) continue;
                    string n = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (string.Equals(n, name, StringComparison.Ordinal)) return 1;
                }
                return 0;
            }
            catch { return -1; }
        }

        
        
        

        








        private static void Post_EvaluateCurrentStep()
        {
            try
            {
                if (!EconomyConfig.BillsOn) return;
                if (_tGameFlow == null) return;

                object lEND = Reflect.GetStatic(_tGameFlow, "EnabledNotDoneStoryFragmentsNames", out _);
                object lE = Reflect.GetStatic(_tGameFlow, "EnabledStoryFragmentsNames", out _);
                object lD = Reflect.GetStatic(_tGameFlow, "DoneStoryFragmentsNames", out _);
                object lX = Reflect.GetStatic(_tGameFlow, "DisabledStoryFragmentsNames", out _);
                object lAll = Reflect.GetStatic(_tGameFlow, "AllStoryFragmentsNames", out _);

                int nAll = Reflect.Count(lAll), nE = Reflect.Count(lE), nD = Reflect.Count(lD),
                    nX = Reflect.Count(lX), nEND = Reflect.Count(lEND);
                if (nEND < 0 && nE < 0 && nD < 0 && nX < 0) return;      

                bool inEND = ContainsString(lEND, OurBillsCore.BillName);
                bool inE = ContainsString(lE, OurBillsCore.BillName);
                bool inD = ContainsString(lD, OurBillsCore.BillName);
                bool inX = ContainsString(lX, OurBillsCore.BillName);

                bool readable = ProbeCriteria.ListsReadable(nEND, nE, nD, nX);
                var verdict = ProbeCriteria.Verdict(readable, inEND, inE, inD, inX);

                int turn = ReadFlowInt("CurrentTurnNo", "currentTurnNo");
                int stepNo = ReadFlowInt("CurrentStepNo", "currentStepNo");
                int loadId = 0;
                try { loadId = CampaignGate.LoadId; } catch { }

                
                string key = turn + "|" + stepNo + "|" + verdict + "|L" + loadId;
                int folded;
                if (!_probeGuard.Should(key, out folded)) return;

                L("[OI][bills][probe] turn=" + turn + " step=" + stepNo
                  + " 已在=" + ProbeCriteria.ArmText(verdict)
                  + ProbeCriteria.Explain(verdict,
                        readable ? "" : "四张名字表此刻读不到/全空（判据还没就绪，**不是**『没启用』）")
                  + " ｜ 名字表 all=" + nAll + " enabled=" + nE + " disabled=" + nX
                  + " done=" + nD + " enabledNotDone=" + nEND
                  + " ｜ " + ProbeCriteria.RosterLine(nAll, nE, nX, nD, nEND)
                  + ProbeCriteria.FoldedSuffix(folded));

                
                
                
                bool weActedHere = string.Equals(_gate.LastKey, turn + "|" + stepNo + "|L" + loadId,
                                                 StringComparison.Ordinal);
                if (ProbeCriteria.IsFailure(verdict) && weActedHere)
                {
                    W("[OI][bills][probe] ✘ 处理完本步的 fragments 之后，游戏自己的名字表说 "
                      + OurBillsCore.BillName + " **没启用** ⇒ 三条链里有一条没成："
                      + "看 [OI][veins][BillData]（数据交付）／[OI][bills][verify]（表里有没有）／"
                      + "[OI][bills][enable]（AddToCurrentStep 有没有调到）"
                      + "｜★ 若游戏里**确实出现了**这个按钮 ⇒ 本判据在该版本上不成立（不是功能坏了），把这行发回");
                }
                else if (ProbeCriteria.IsFailure(verdict))
                {
                    L("[OI][bills][probe] （本步我们没动手 —— cfg 限定了回合/步 ⇒「已在=否」是正常的，不判失败）");
                }
            }
            catch (Exception e)
            {
                if (_errLogged < 3)
                {
                    _errLogged++;
                    W("[OI][bills][probe] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                }
            }
        }

        private static bool ContainsString(object list, string name)
        {
            if (list == null || string.IsNullOrEmpty(name)) return false;
            try
            {
                
                
                
                var items = Il2CppListScan.Items(list);
                if (items == null) return false;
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
            sb.Append("enabled=").Append(EconomyConfig.BillsOn ? "true" : "false")
              .Append(" delivered=").Append(_billDelivered)
              .Append(" addToStepCalls=").Append(_addCalls)
              .Append(" addToStepOk=").Append(_addOk)
              .Append(" hook=").Append(_miAddToCurrentStep != null)
              .Append(" bill=").Append(OurBillsCore.BillName);
            return sb.ToString();
        }
    }
}
