





















































using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace Oikonomia
{
    




    internal static class PdMarkerVerdict
    {
        






        internal static string Of(bool refIsNull, bool nameReadable, int instanceId, bool destroyedByUs)
        {
            bool aliveByRef = !refIsNull;
            bool aliveByName = nameReadable;
            if (aliveByRef != aliveByName)
            {
                
                return "存活=?（两原语不一致 refNull=" + B(refIsNull) + " nameReadable=" + B(nameReadable)
                     + " id=" + instanceId.ToString(CultureInfo.InvariantCulture) + "）";
            }
            if (aliveByRef) return "存活=true";
            return destroyedByUs ? "存活=false（我方清理）" : "存活=false（被游戏销毁）";
        }

        private static string B(bool v) { return v ? "true" : "false"; }
    }

    internal static partial class EconomyPatches
    {
        
        
        

        internal const string BusOwnerPmHead = "Oikonomia.PagedDecisionMarker.head";
        internal const string BusOwnerPmTail = "Oikonomia.PagedDecisionMarker.tail";
        internal const string BusOwnerPmPre = "Oikonomia.PagedDecisionMarker.before";
        internal const string BusOwnerPmHide = "Oikonomia.PagedDecisionMarker.hide";

        
        private const int BusPrioPmHead = 90;
        
        private const int BusPrioPmTail = 1000;
        
        private const int BusPrioPmPre = 1000;
        
        private const int BusPrioPmHide = 90;

        private const string PmTag = "[OI][pdmarker]";

        
        private const string PmNamePrefix = "OI_PD_MARKER_";

        
        private const string PmOptionsContainerName = "Decision Options Container";

        
        
        

        private static bool _pmTripped;
        private static int _pmErrStreak;
        private static int _pmSetupNo;            
        private static bool _pmCreated;           
        private static bool _pmBCreated;          
        private static bool _pmCalibrated;        
        private static bool _pmFinished;          
        private static bool _pmCleanupVerifyPending; 

        private static UnityEngine.GameObject _pmA;
        private static UnityEngine.GameObject _pmB;
        private static UnityEngine.GameObject _pmC;
        private static int _pmAId, _pmBId, _pmCId;
        private static string _pmWhereA = "?";
        private static string _pmWhereB = "?（未创建）";

        
        
        

        



        internal static void InstallPagedDecisionMarkerProbe(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                if (!EconomyConfig.PagedDecisionMarkerOn)
                {
                    if (_log != null)
                        _log.LogDebug(PmTag + " marker 生存验证探针：已关闭（cfg [Probe] PagedDecisionMarker=false ⇒ 未挂任何钩子）");
                    return;
                }
                if (asm == null)
                {
                    miss++;
                    if (_log != null) _log.LogWarning(PmTag + " 跳过：Assembly-CSharp 未加载");
                    return;
                }

                EnsurePatchBus();

                var t = Reflect.FindType(asm, "DecisionPanel");
                if (t == null)
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("DecisionPanel（pdmarker）");
                    if (_log != null) _log.LogError(PmTag + " ✘ 找不到 DecisionPanel 类型 ⇒ 探针未挂上（如实报告）");
                    return;
                }

                string note;
                var setup = PdFindSetup(t, out note);
                if (setup == null)
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("DecisionPanel.Setup（pdmarker）");
                    if (_log != null) _log.LogError(PmTag + " ✘ DecisionPanel 上找不到 2 参 Setup ⇒ 探针未挂上");
                    return;
                }

                
                BusPreRo(harmony, BusOwnerPmPre, setup, BusPrioPmPre, ctx => Pre_PmSetup(ctx.Instance));
                BusPost(harmony, BusOwnerPmHead, setup, BusPrioPmHead, ctx => Post_PmSetupHead(ctx.Instance));
                BusPost(harmony, BusOwnerPmTail, setup, BusPrioPmTail, ctx => Post_PmSetupTail(ctx.Instance));
                ok++;

                
                int hideHooked = 0;
                try
                {
                    var hide = Reflect.FindMethod(t, "Hide");
                    if (hide != null)
                    {
                        BusPost(harmony, BusOwnerPmHide, hide, BusPrioPmHide, ctx => Post_PmHide());
                        hideHooked = 1;
                    }
                }
                catch (Exception e)
                {
                    if (_log != null) _log.LogWarning(PmTag + " Hide 补漏钩子挂载失败（不影响主实验）：" + e.GetType().Name);
                }

                Suzerain.DiagKit.Diag.Ok("DecisionPanel.Setup[pdmarker A/B/C]");

                if (_log != null)
                {
                    _log.LogInfo(PmTag + " ✓ 挂上（写探针）：Setup prefix@p" + BusPrioPmPre + " + postfix@p" + BusPrioPmHead
                        + "/p" + BusPrioPmTail + " + Hide postfix" + (hideHooked > 0 ? "（补漏清理）" : "（未挂上）")
                        + "｜" + note);
                    _log.LogInfo(PmTag + " 设计：A=插 Content（实验组）· B=插 +0x50 的容器（阴性候选）· "
                        + "C=插 Content 但**由我方在 t2 销毁**（仪器自证：证明检测路径能识别销毁）");
                    _log.LogInfo(PmTag + " 写入面：只 new/Destroy 自己的 GameObject（名字前缀 " + PmNamePrefix
                        + "*），不写任何游戏字段/数据/存档｜判据行 " + PmTag + "[marker] 与 [verdict]"
                        + "｜回退：cfg [Probe] PagedDecisionMarker=false 并重启");
                }
            }
            catch (Exception e)
            {
                miss++;
                try { Suzerain.DiagKit.Diag.Fail("DecisionPanel.Setup（pdmarker）", e.Message); } catch { }
                if (_log != null) _log.LogWarning(PmTag + " 安装异常（已忽略，不影响游戏）：" + e.GetType().Name + " — " + PdClip(e.Message, 200));
            }
        }

        
        
        

        
        private static void Pre_PmSetup(object panel)
        {
            if (_pmTripped) return;
            if (!EconomyConfig.PagedDecisionMarkerOn)
            {
                PmDrainIfOff("Setup.prefix");
                return;
            }
            try
            {
                _pmSetupNo++;
                if (_pmSetupNo <= 1)
                {
                    PmLog(PmTag + "[state] ── Setup #1 开始（prefix 已跑，函数体尚未执行）：尚无 marker");
                    return;
                }
                if (_pmCleanupVerifyPending)
                {
                    _pmCleanupVerifyPending = false;
                    PmLog(PmTag + "[state] t6/清理后核对（下一帧；这一行才是「清理成功」的可靠判据）");
                    PmObserve("t6/清理后核对", "A", _pmA, _pmAId, _pmWhereA, true);
                    PmObserve("t6/清理后核对", "B", _pmB, _pmBId, _pmWhereB, true);
                }
                PmLog(PmTag + "[state] ── Setup #" + _pmSetupNo + " 开始（prefix 已跑，**函数体尚未执行** ⇒ RemoveAllInstances 还没跑）");
                PmObserve("t3/Setup#" + _pmSetupNo + "之前", "A", _pmA, _pmAId, _pmWhereA, false);
                PmObserve("t3/Setup#" + _pmSetupNo + "之前", "B", _pmB, _pmBId, _pmWhereB, false);
                PmObserve("t3/Setup#" + _pmSetupNo + "之前", "C", _pmC, _pmCId, _pmWhereC, true);
            }
            catch (Exception e) { PmErr("Pre_PmSetup", e); }
        }

        
        private static void Post_PmSetupHead(object panel)
        {
            if (_pmTripped) return;
            if (!EconomyConfig.PagedDecisionMarkerOn)
            {
                PmDrainIfOff("Setup.postfix.head");
                return;
            }
            try
            {
                if (_pmSetupNo <= 0) _pmSetupNo = 1;   

                if (!_pmCreated)
                {
                    PmCreateAll(panel);
                    return;
                }

                if (!_pmFinished)
                {
                    PmLog(PmTag + "[state] ── Setup #" + _pmSetupNo + " 的 postfix（**函数体已执行** ⇒ RemoveAllInstances 已跑）");
                    PmObserve("t4/Setup#" + _pmSetupNo + "之后", "A", _pmA, _pmAId, _pmWhereA, false);
                    PmObserve("t4/Setup#" + _pmSetupNo + "之后", "B", _pmB, _pmBId, _pmWhereB, false);
                    PmObserve("t4/Setup#" + _pmSetupNo + "之后", "C", _pmC, _pmCId, _pmWhereC, true);
                }
            }
            catch (Exception e) { PmErr("Post_PmSetupHead", e); }
        }

        
        private static void Post_PmSetupTail(object panel)
        {
            if (_pmTripped) return;
            if (!EconomyConfig.PagedDecisionMarkerOn)
            {
                PmDrainIfOff("Setup.postfix.tail");
                return;
            }
            try
            {
                if (!_pmCreated) return;

                if (!_pmCalibrated)
                {
                    
                    PmObserve("t2/Setup#1 postfix末尾", "A", _pmA, _pmAId, _pmWhereA, false);
                    PmObserve("t2/Setup#1 postfix末尾", "B", _pmB, _pmBId, _pmWhereB, false);
                    PmObserve("t2/Setup#1 postfix末尾", "C(销毁前)", _pmC, _pmCId, _pmWhereC, false);

                    bool destroyed = PmDestroy(ref _pmC, "C");
                    _pmCalibrated = true;
                    PmObserve("t2b/我方Destroy(C)之后立刻", "C(销毁后)", _pmC, _pmCId, _pmWhereC, destroyed);
                    PmLog(PmTag + "[verdict] 仪器自证：" + (destroyed ? "已下发 Destroy(C)" : "Destroy(C) 未执行/异常")
                        + " ⇒ **真正判据是 t3（第 2 次 Setup 之前）那行**：那时 C 必须 存活=false。"
                        + "若 t2b 这一行仍读 存活=true，先别判仪器坏 —— Unity 的 Destroy 是「标记立即、析构帧末」，"
                        + "下一帧才是可靠读数（见交付文档 §9 的「检测时延」注记）");
                    return;
                }

                if (!_pmFinished && _pmSetupNo >= 2)
                {
                    
                    PmVerdict();
                    PmObserve("t5/清理前", "A", _pmA, _pmAId, _pmWhereA, false);
                    PmObserve("t5/清理前", "B", _pmB, _pmBId, _pmWhereB, false);
                    bool da = PmDestroy(ref _pmA, "A");
                    bool db = PmDestroy(ref _pmB, "B");
                    _pmFinished = true;
                    _pmCleanupVerifyPending = true;
                    PmObserve("t5/清理后", "A", _pmA, _pmAId, _pmWhereA, da);
                    PmObserve("t5/清理后", "B", _pmB, _pmBId, _pmWhereB, db);
                    PmLog(PmTag + "[cleanup] 已清理：A=" + (da ? "已下发Destroy" : "无需/失败")
                        + " B=" + (db ? "已下发Destroy" : "无需/失败")
                        + "｜★ 判据：上面两行必须 存活=false（否则说明未清干净，请看 §9 的「清理失败」分支）");
                }
            }
            catch (Exception e) { PmErr("Post_PmSetupTail", e); }
        }

        
        private static void Post_PmHide()
        {
            if (_pmTripped) return;
            if (EconomyConfig.PagedDecisionMarkerOn) return;   
            try { PmDrainIfOff("Hide.postfix"); } catch { }
        }

        
        
        

        private static void PmCreateAll(object panel)
        {
            object contentObj = PdContentNode(panel);
            var content = contentObj as UnityEngine.Transform;
            if (content == null)
            {
                PmLog(PmTag + " ✘ 取不到 Content（decisionTitleText.transform.parent）⇒ 本次不创建 marker（实验无法进行）");
                _pmCreated = true;   
                return;
            }
            _pmWhereA = content.name;

            _pmA = PmCreateMarker("A", content, out _pmAId);
            _pmC = PmCreateMarker("C", content, out _pmCId);
            _pmWhereC = _pmWhereA;

            
            object bParent = PmPickNegativeControlParent(panel, content, out string bWhy);
            var bT = bParent as UnityEngine.Transform;
            if (bT != null)
            {
                _pmB = PmCreateMarker("B", bT, out _pmBId);
                _pmBCreated = _pmB != null;
                _pmWhereB = bT.name + "（" + bWhy + "）";
            }
            else
            {
                _pmWhereB = "（未创建：" + bWhy + "）";
                PmLog(PmTag + " ⚠ 阴性对照 B **未创建**：" + bWhy
                    + " ⇒ 本实验降级为「仅 A/C」：A 的存活仍可判（C 负责证明仪器有效），但「B 应被销毁」这一分支缺失");
            }

            _pmCreated = true;

            PmLog(PmTag + "[state] 创建完成：" + PmNamePrefix + "{A,C} → '" + _pmWhereA + "'；"
                + (bT != null ? (PmNamePrefix + "B → '" + bT.name + "'（" + bWhy + "）") : ("B 未创建：" + bWhy)));
            PmObserve("t0/创建", "A", _pmA, _pmAId, _pmWhereA, false);
            PmObserve("t1/插入后", "A", _pmA, _pmAId, _pmWhereA, false);
            PmObserve("t1/插入后", "B", _pmB, _pmBId, _pmWhereB, false);
            PmObserve("t1/插入后", "C", _pmC, _pmCId, _pmWhereC, false);

            PmLog(PmTag + "[state] 下一步：**再开一个决策**（或最小化→恢复）触发第 2 次 Setup —— "
                + "那一刻 RemoveAllInstances 才会跑；跑完看 t4 的三行");
        }

        




        private static UnityEngine.GameObject PmCreateMarker(string role, UnityEngine.Transform parent, out int id)
        {
            id = 0;
            try
            {
                var go = new UnityEngine.GameObject(PmNamePrefix + role);
                if (go == null) { PmLog(PmTag + " ✘ new GameObject(" + role + ") 返回空"); return null; }
                
                go.transform.SetParent(parent, false);
                id = go.GetInstanceID();
                return go;
            }
            catch (Exception e)
            {
                PmLog(PmTag + " ✘ 创建 marker " + role + " 失败：" + e.GetType().Name + " — " + PdClip(e.Message, 160));
                return null;
            }
        }

        




        private static bool PmDestroy(ref UnityEngine.GameObject field, string role)
        {
            try
            {
                var go = field;
                if (go == null) { field = null; return false; }
                UnityEngine.Object.Destroy(go);
                return true;
            }
            catch (Exception e)
            {
                PmLog(PmTag + " ✘ Destroy(" + role + ") 异常：" + e.GetType().Name + " — " + PdClip(e.Message, 160));
                return false;
            }
        }

        



        private static object PmPickNegativeControlParent(object panel, UnityEngine.Transform content, out string why)
        {
            why = "";
            string fieldName = null;
            try
            {
                lock (_pdTableLock) { _pdOffToName.TryGetValue(0x50u, out fieldName); }
            }
            catch { fieldName = null; }

            string src;
            object holder = null;
            if (!string.IsNullOrEmpty(fieldName))
            {
                holder = PdGet(panel, fieldName.Replace('<', '_').Replace('>', '_'));
                src = "+0x50 的字段 '" + fieldName + "'（来自只读探针 [A] 的偏移表）";
            }
            else
            {
                holder = PdGet(panel, "contentHolder");
                src = "+0x50 未定名 ⇒ 用 contentHolder（只读探针预测它就是 +0x50；建议同时开 PagedDecisionProbe 以定名）";
                if (holder == null)
                {
                    holder = PdGet(panel, "container");
                    src = "+0x50 未定名且 contentHolder 为空 ⇒ 退用 container";
                }
            }

            var holderT = holder as UnityEngine.Transform;
            if (holderT == null)
            {
                why = "取不到容器（" + src + "）";
                return null;
            }

            IntPtr hp = PdNativePtr(holder);
            IntPtr cp = PdNativePtr(content);
            if (hp != IntPtr.Zero && hp == cp)
            {
                
                object opt = null;
                try { opt = Reflect.Call1(content, "Find", PmOptionsContainerName); } catch { opt = null; }
                if (opt != null)
                {
                    why = src + "，但它 == Content ⇒ 退到 Content/" + PmOptionsContainerName;
                    return opt;
                }
                why = src + "，但它 == Content 且找不到 Content/" + PmOptionsContainerName + " ⇒ 无阴性对照";
                return null;
            }

            why = src;
            return holderT;
        }

        
        
        

        



        private static void PmObserve(string stage, string role, UnityEngine.GameObject go, int createdId, string where, bool destroyedByUs)
        {
            try
            {
                if (go == null && createdId == 0)
                {
                    PmLog(PmTag + "[marker] role=" + role + " 位置=" + where + " 阶段=" + stage
                        + " 存活=?（未创建 / 未持有引用 —— 不作判据）");
                    return;
                }

                bool refIsNull;
                bool nameReadable = false;
                string name = null;
                int nowId = 0;

                try { refIsNull = go == null; }
                catch { refIsNull = true; }      

                if (!refIsNull)
                {
                    try { name = go.name; nameReadable = name != null; }
                    catch { nameReadable = false; }   
                    try { nowId = go.GetInstanceID(); } catch { nowId = 0; }
                }

                string verdict = PdMarkerVerdict.Of(refIsNull, nameReadable, nowId, destroyedByUs);

                string parentName = "?";
                if (!refIsNull)
                {
                    try
                    {
                        var tr = go.transform;
                        if (tr != null)
                        {
                            var pt = tr.parent;
                            parentName = pt == null ? "(根)" : pt.name;
                        }
                    }
                    catch { parentName = "(读不到)"; }
                }

                PmLog(PmTag + "[marker] role=" + role
                    + " 位置=" + where
                    + " 阶段=" + stage
                    + " " + verdict
                    + " id(现在)=" + nowId.ToString(CultureInfo.InvariantCulture)
                    + " id(创建时)=" + createdId.ToString(CultureInfo.InvariantCulture)
                    + " refNull=" + (refIsNull ? "true" : "false")
                    + " nameReadable=" + (nameReadable ? "true" : "false")
                    + " name=" + (name == null ? "(读不到)" : "\"" + name + "\"")
                    + " parent=" + (parentName == null ? "?" : "\"" + parentName + "\""));
            }
            catch (Exception e)
            {
                try { PmLog(PmTag + "[marker] role=" + role + " 阶段=" + stage + " 观测失败：" + e.GetType().Name); } catch { }
            }
        }

        



        private static void PmVerdict()
        {
            try
            {
                bool aAlive = PmAlive(_pmA);
                bool bAlive = PmAlive(_pmB);
                bool cAlive = PmAlive(_pmC);
                bool bExists = _pmBCreated;

                var sb = new StringBuilder();
                sb.Append(PmTag).Append("[verdict] 观测汇总：")
                  .Append("A(").Append(_pmWhereA).Append(")=").Append(aAlive ? "存活" : "已销毁")
                  .Append(" · B(").Append(_pmWhereB).Append(")=")
                  .Append(bExists ? (bAlive ? "存活" : "已销毁") : "无")
                  .Append(" · C(仪器自证,我方在 t2 销毁)=").Append(cAlive ? "**仍存活**" : "已销毁");
                PmLog(sb.ToString());

                string concl;
                if (cAlive)
                {
                    concl = "✘ **仪器无效**：C（我方已 Destroy）仍读到存活 ⇒ 本探针的检测路径测不到销毁 ⇒ "
                          + "A 的「存活」**不能**作为「安全」的证据。本次实验作废，需要换检测手段（见 §9 分支 ②）。";
                }
                else if (!aAlive)
                {
                    concl = "✘ **A 已销毁** ⇒ `RemoveAllInstances`（或 Setup#2 的其它代码）**会**删掉 Content 下的外来子节点 ⇒ "
                          + "Route B 的「插一次持久存在」不成立，必须改成「每次 Setup 后重建」（且要按 SetSiblingIndex 抢位）。";
                }
                else if (bExists && bAlive)
                {
                    concl = "△ **A 幸存 + B 也幸存（C 已销毁 ⇒ 仪器有效）** ⇒ 命题「Content 下的外来子节点不会被删」成立；"
                          + "但「B 应当被销毁」这个先验**被证否**（该容器里的非列表子节点同样幸存）⇒ "
                          + "`RemoveAllInstances` 的判断面比调查报告推断的更窄（很可能只删列表内实例）。"
                          + "**不要**因为 B 没死就说「仪器无效」——C 已经证明仪器是好的。";
                }
                else if (bExists && !bAlive)
                {
                    concl = "✅ **最强结论**：B（容器=" + _pmWhereB + "）被销毁、A（Content）幸存、C 证明仪器有效 ⇒ "
                          + "`RemoveAllInstances` **只清它自己的容器**，Content 下的外来子节点安全 ⇒ **Route B 的硬前提成立**。";
                }
                else
                {
                    concl = "△ **A 幸存 + B 无（未创建）** ⇒ 只能得到弱结论：Content 下的外来子节点在 Setup#2 后仍存活"
                          + "（仪器由 C 证明有效）。阴性对照分支缺失，见 §9 分支 ⑤。";
                }
                PmLog(PmTag + "[verdict] 结论：" + concl);
            }
            catch (Exception e) { PmErr("PmVerdict", e); }
        }

        
        private static bool PmAlive(UnityEngine.GameObject go)
        {
            try
            {
                if (go == null) return false;
                string n;
                try { n = go.name; } catch { return false; }
                return n != null;
            }
            catch { return false; }
        }

        
        
        

        




        private static void PmDrainIfOff(string why)
        {
            try
            {
                if (_pmA == null && _pmB == null && _pmC == null) return;
                bool da = PmDestroy(ref _pmA, "A");
                bool db = PmDestroy(ref _pmB, "B");
                bool dc = PmDestroy(ref _pmC, "C");
                _pmCreated = false;
                _pmBCreated = false;
                _pmFinished = true;
                PmLog(PmTag + "[cleanup] t9/补漏（触发=" + why + "，cfg 已关）已清理：A="
                    + (da ? "y" : "-") + " B=" + (db ? "y" : "-") + " C=" + (dc ? "y" : "-"));
            }
            catch { }
        }

        
        
        

        private static string _pmWhereC = "?";

        private static void PmLog(string line)
        {
            try { if (_log != null) _log.LogInfo(line); } catch { }
        }

        private static void PmErr(string where, Exception e)
        {
            try
            {
                _pmErrStreak++;
                if (_pmErrStreak == 1)
                    PmLog(PmTag + " ⚠ " + where + " 异常（已吞，不影响面板）：" + e.GetType().Name + " — " + PdClip(e.Message, 200));
                if (_pmErrStreak >= 3)
                {
                    _pmTripped = true;
                    PmLog(PmTag + " ✘ 累计 3 次异常 ⇒ 探针自行熔断（本局不再尝试；面板未受任何影响）");
                }
            }
            catch { }
        }
    }
}
