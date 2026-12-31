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
    











































    internal static class TaxBillsMove
    {
        internal const string BusOwner = "Oikonomia.TaxBillsMove";

        
        private const int BusPrio = 1300;

        private static ManualLogSource _log;
        private static bool _installed;

        private static Type _tGameFlow;
        private static Type _tEntityDataManager;
        private static MethodInfo _miSetDone;      

        
        private static string _lastActKey = "";
        private static int _suppressCalls, _suppressOk, _removeCalls, _removeOk;
        private static bool _loggedInstall, _loggedNoHook, _loggedSelfCheck;
        private static int _errLogged;

        private static void L(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void W(string s) { try { _log?.LogWarning(s); } catch { } }

        
        
        

        



        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            if (_installed) return;

            try
            {
                if (!EconomyConfig.TaxMoveOn)
                {
                    miss++;
                    L("[OI][taxmove] 关闭（cfg [TaxMove] Enabled=false）⇒ 不挂钩子"
                      + "（置 true 即启用：签了我们的 Our08/09/10 之后，原版那三条税收法案不再弹）");
                    return;
                }
                
                
                
                _installed = true;

                _tGameFlow = Reflect.FindType(asm, "GameFlow");
                _tEntityDataManager = Reflect.FindType(asm, "EntityDataManager");
                if (_tGameFlow == null)
                {
                    miss++;
                    W("[OI][taxmove] ✘ GameFlow 类型找不到（4.0.0 应在 Suzerain.Runtime）⇒ 不挂钩子"
                      + "（效果侧仍成立：我们的法令照样写那批旗，只是原版按钮还会弹）");
                    return;
                }

                
                _miSetDone = Reflect.FindMethod(_tGameFlow, "SetStoryFragmentAsDone", 1);
                if (_miSetDone == null)
                    W("[OI][taxmove] ⚠ GameFlow.SetStoryFragmentAsDone(arity 1) 反射不到 ⇒ S1 走"
                      + "「直接写 StoryFragmentProperties.IsDone」那条兜底（S2 摘名不受影响）");

                MethodInfo mEval = Reflect.FindMethod(_tGameFlow, "EvaluateCurrentStep", 0);
                if (mEval == null)
                {
                    miss++;
                    W("[OI][taxmove] ✘ GameFlow.EvaluateCurrentStep() 反射不到 ⇒ 无挂点");
                    return;
                }
                if (harmony == null)
                {
                    miss++;
                    W("[OI][taxmove] ✘ harmony=null ⇒ 钩子不装");
                    return;
                }

                try
                {
                    PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, mEval, PatchScope.Any, BusPrio,
                        ctx => Pre_EvaluateCurrentStep());
                    ok++;
                }
                catch (Exception e)
                {
                    miss++;
                    W("[OI][taxmove] ✘ 订阅 GameFlow.EvaluateCurrentStep 失败：" + e.GetType().Name + ": " + e.Message);
                    return;
                }

                if (!_loggedInstall)
                {
                    _loggedInstall = true;
                    L("[OI][taxmove] 安装完成：挂 GameFlow.EvaluateCurrentStep 的 prefix（在 fragment 枚举之前）"
                      + "｜三条=" + TaxBillsMoveCore.BillNamesCsv()
                      + "｜对应法令=" + OurDecreeNameAligned()
                      + "｜SetStoryFragmentAsDone 可反射=" + (_miSetDone != null)
                      + "｜抑制= S1(SetStoryFragmentAsDone→IsDone) + S2(currentStep.Fragments.Remove)");
                    L("[OI][taxmove][判据] 签了 Our08《减少吸烟法》之后，Turn 8 Step 15 点霍尔索德 token "
                      + "**看不到**《减少吸烟法》按钮 ⇒ 成；看到了 ⇒ 抑制没成（看 [OI][taxmove] 那几行）"
                      + "｜★ 反证：同一个存档里**没签**那条法令 ⇒ 同一步**有**按钮");
                }

                SelfCheckOnce();
            }
            catch (Exception e)
            {
                miss++;
                W("[OI][taxmove] 安装异常（已隔离，本体不受影响）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static string OurDecreeNameAligned()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < TaxBillsMoveCore.Bills.Length; i++)
            {
                if (i > 0) sb.Append(" / ");
                sb.Append(TaxBillsMoveCore.Bills[i].DecreeName);
            }
            return sb.ToString();
        }

        private static void SelfCheckOnce()
        {
            if (_loggedSelfCheck) return;
            _loggedSelfCheck = true;
            try
            {
                var errs = TaxBillsMoveCore.SelfCheck();
                if (errs.Count == 0)
                {
                    L("[OI][taxmove][selfcheck] 通过：3 条对应 / 判据真值表 / JSON 安全性（0 条不合格）");
                }
                else
                {
                    W("[OI][taxmove][selfcheck] ✘ " + errs.Count + " 条不合格：" + string.Join("；", errs.ToArray()));
                }
            }
            catch (Exception e)
            {
                W("[OI][taxmove][selfcheck] 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        











        private static void Pre_EvaluateCurrentStep()
        {
            try
            {
                if (!EconomyConfig.TaxMoveOn) return;

                int n = TaxBillsMoveCore.BillCount;
                var readOk = new bool[n];
                var flag = new bool[n];
                var how = new string[n];

                bool anyUnknown = false, anyTrue = false;
                for (int i = 0; i < n; i++)
                {
                    bool v;
                    string h;
                    bool ok = false;
                    try { ok = ArticyVars.TryReadBool(TaxBillsMoveCore.Bills[i].SignedFlag, out v, out h); }
                    catch (Exception e) { v = false; h = e.GetType().Name + ": " + e.Message; }
                    readOk[i] = ok;
                    flag[i] = ok && v;
                    how[i] = h;
                    if (!ok) anyUnknown = true;
                    if (ok && v) anyTrue = true;
                }

                
                if (!anyTrue) return;

                bool[] plan = TaxBillsMoveCore.Plan(readOk, flag);

                string key = "";
                try
                {
                    int turn = ReadFlowInt("CurrentTurnNo", "currentTurnNo");
                    int stepNo = ReadFlowInt("CurrentStepNo", "currentStepNo");
                    int loadId = 0;
                    try { loadId = CampaignGate.LoadId; } catch { }
                    key = turn + "|" + stepNo + "|L" + loadId;
                }
                catch { }

                var detail = new StringBuilder();
                bool acted = false;
                for (int i = 0; i < n; i++)
                {
                    if (!plan[i]) continue;
                    bool s1, s2;
                    string note;
                    SuppressOne(i, out s1, out s2, out note);
                    acted = true;
                    detail.Append("｜[").Append(i).Append("] ").Append(TaxBillsMoveCore.Describe(i, readOk[i], flag[i], true))
                          .Append(" ⇒ S1=").Append(s1 ? "已置IsDone" : "跳过")
                          .Append(" S2=").Append(s2 ? "已摘名" : "未摘")
                          .Append(" ").Append(note);
                }

                if (acted && !string.Equals(key, _lastActKey, StringComparison.Ordinal))
                {
                    _lastActKey = key;
                    L("[OI][taxmove] " + key + detail
                      + "｜累计 抑制=调" + _suppressCalls + "/成" + _suppressOk
                      + " 摘名=调" + _removeCalls + "/成" + _removeOk);
                }
                else if (acted)
                {
                    L("[OI][taxmove] " + key + " 本步再次命中（幂等，已为真/已摘）" + detail);
                }

                if (anyUnknown && !_loggedNoHook)
                {
                    _loggedNoHook = true;
                    L("[OI][taxmove] ⚠ 至少一条旗**读不到**（引擎未就绪 / 反射失败）⇒ 那一条本次不抑制"
                      + "（fail-open：原版按钮还在）。读法=" + DescribeHow(how));
                }
            }
            catch (Exception e)
            {
                if (_errLogged < 3)
                {
                    _errLogged++;
                    W("[OI][taxmove] 异常（已吞，游戏不受影响）：" + e.GetType().Name + ": " + e.Message);
                }
            }
        }

        private static string DescribeHow(string[] how)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < how.Length; i++)
            {
                if (i > 0) sb.Append(" | ");
                sb.Append(i).Append(":").Append(how[i] ?? "(null)");
            }
            return sb.ToString();
        }

        private static int ReadFlowInt(string propertyName, string fieldName)
        {
            try
            {
                object v = Reflect.Static(_tGameFlow, propertyName);
                if (v != null) return Reflect.ToInt(v);
                object f = Reflect.Static(_tGameFlow, fieldName);
                if (f != null) return Reflect.ToInt(f);
            }
            catch { }
            return -1;
        }

        

        




        private static void SuppressOne(int i, out bool s1, out bool s2, out string note)
        {
            s1 = false;
            s2 = false;
            note = "";
            string billName = TaxBillsMoveCore.Bills[i].BillName;

            object bill = null;
            try { bill = FindBill(billName); }
            catch (Exception e) { note += "(找法案异常 " + e.GetType().Name + ") "; }

            if (bill == null)
            {
                note += "(BillsData 里找不到 " + billName + " —— 可能是表还没装载/这条被剧情包过滤掉了) ";
            }
            else
            {
                bool doneBefore = false;
                try
                {
                    object sfp = Reflect.Prop(bill, "StoryFragmentProperties");
                    object done = sfp == null ? null : Reflect.Prop(sfp, "IsDone");
                    doneBefore = done != null && Reflect.ToBool(done);
                }
                catch { }

                if (doneBefore)
                {
                    note += "(IsDone 早已为真 —— 原版签过，或上一次已经抑制过) ";
                }
                else
                {
                    s1 = SetDone(bill, out note);
                }
            }

            s2 = RemoveFromCurrentStep(billName);
            if (!s2) note += "(Fragments 里本来就没有这个名字 / 取不到 currentStep) ";
        }

        
        private static object FindInList(object list, string billName)
        {
            if (list == null || string.IsNullOrEmpty(billName)) return null;
            try
            {
                var items = Il2CppListScan.Items(list);
                if (items == null) return null;
                for (int i = 0; i < items.Count; i++)
                {
                    object item = items[i];
                    if (item == null) continue;
                    string n = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (string.Equals(n, billName, StringComparison.Ordinal)) return item;
                }
            }
            catch { }
            return null;
        }

        
        private static object FindBill(string billName)
        {
            if (_tEntityDataManager == null || string.IsNullOrEmpty(billName)) return null;
            object list = Reflect.Static(_tEntityDataManager, "BillsData");
            if (list == null) return null;                 
            try
            {
                
                
                
                
                
                object hit = FindInList(list, billName);
                if (hit != null) return hit;
                
                
                object all = Reflect.Static(_tEntityDataManager, "AllBillsData");
                if (all != null)
                {
                    hit = FindInList(all, billName);
                    if (hit != null) return hit;
                }
            }
            catch { }
            return null;
        }

        





        private static bool SetDone(object bill, out string note)
        {
            note = "";
            _suppressCalls++;
            try
            {
                if (_miSetDone != null)
                {
                    object r;
                    string why;
                    bool invoked = Reflect.TryInvokeStatic(_tGameFlow, "SetStoryFragmentAsDone",
                        new object[] { bill }, out r, out why);
                    if (invoked)
                    {
                        _suppressOk++;
                        note += "(S1=SetStoryFragmentAsDone ✓) ";
                        return true;
                    }
                    note += "(SetStoryFragmentAsDone 调用失败：" + (why ?? "?") + " ⇒ 退到直写 IsDone) ";
                }

                object sfp = Reflect.Prop(bill, "StoryFragmentProperties");
                if (sfp == null) { note += "(取不到 StoryFragmentProperties) "; return false; }
                string setWhy = Reflect.SetPropOrFieldReason(sfp, "IsDone", true);
                if (string.IsNullOrEmpty(setWhy)) { _suppressOk++; note += "(S1=直写 IsDone ✓) "; return true; }
                note += "(直写 IsDone 失败：" + setWhy + ") ";
            }
            catch (Exception e)
            {
                note += "(S1 异常 " + e.GetType().Name + ": " + e.Message + ") ";
            }
            return false;
        }

        
        private static bool RemoveFromCurrentStep(string name)
        {
            if (_tGameFlow == null || string.IsNullOrEmpty(name)) return false;
            _removeCalls++;
            try
            {
                object step = Reflect.Static(_tGameFlow, "currentStep");
                if (!Reflect.Usable(step)) return false;
                object frags = Reflect.Prop(step, "Fragments");
                if (!Reflect.Usable(frags)) return false;
                
                if (!ContainsString(frags, name)) return false;
                object r = Reflect.Call1(frags, "Remove", name);
                if (r is bool && (bool)r) { _removeOk++; return true; }
                
                return !ContainsString(frags, name);
            }
            catch { return false; }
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
            sb.Append("enabled=").Append(EconomyConfig.TaxMoveOn ? "true" : "false")
              .Append(" hook=").Append(_tGameFlow != null)
              .Append(" setDone=").Append(_miSetDone != null)
              .Append(" suppress 调").Append(_suppressCalls).Append("/成").Append(_suppressOk)
              .Append(" remove 调").Append(_removeCalls).Append("/成").Append(_removeOk)
              .Append(" bills=").Append(TaxBillsMoveCore.BillNamesCsv());
            return sb.ToString();
        }
    }
}
