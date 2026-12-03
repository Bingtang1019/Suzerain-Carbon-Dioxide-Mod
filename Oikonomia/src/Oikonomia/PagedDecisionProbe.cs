







































using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Il2Cpp = Il2CppInterop.Runtime.IL2CPP;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        
        

        
        internal const string BusOwnerPdProbe = "Oikonomia.PagedDecisionProbe";

        




        private const int BusPrioPdProbe = 90;

        
        private const int PdDumpCap = 8;
        
        private const int PdStateCap = 40;
        
        private const int PdFieldCap = 64;
        
        private const int PdChildCap = 12;
        
        private const int PdAncestorCap = 16;

        private const string PdTag = "[OI][pdprobe]";

        



















        private static readonly uint[] PdKnownOffsets = { 0x50u, 0x58u, 0x60u, 0x78u };
        private static readonly string[] PdKnownNames =
            { "(待定)", "templateDecisionOptionButton", "instantiatedDecisionOptionButtons", "currentDecisionData" };

        
        private static readonly string[] PdKeyMembers =
        {
            "container", "contentHolder", "decisionTitleText", "decisionDescriptionText",
            "templateDecisionOptionButton", "instantiatedDecisionOptionButtons",
            "minimizeButton", "inputBlockerPanel", "canvasGroup", "centerPanelAnimation",
            "currentDecisionData", "isMinimizable", "isWarDecision"
        };

        
        private static readonly string[] PdCompCandidates =
        {
            "UnityEngine.RectTransform",
            "UnityEngine.UI.VerticalLayoutGroup", "UnityEngine.UI.HorizontalLayoutGroup",
            "UnityEngine.UI.ContentSizeFitter", "UnityEngine.UI.LayoutElement",
            "UnityEngine.UI.Image", "UnityEngine.UI.Mask", "UnityEngine.UI.RectMask2D",
            "UnityEngine.UI.ScrollRect", "UnityEngine.UI.CanvasScaler",
            "UnityEngine.Canvas", "ScalableCanvas"
        };

        
        
        

        private static Assembly _pdAsm;
        private static bool _pdTripped;            
        private static int _pdErrStreak;
        private static int _pdErrors;
        private static int _pdSetupCount;
        private static int _pdDumps;
        private static int _pdStateLines;
        private static bool _pdCapReported;
        private static readonly HashSet<string> _pdDumped = new HashSet<string>(StringComparer.Ordinal);
        private static readonly object _pdTypeLock = new object();
        private static readonly Dictionary<string, Type> _pdTypes = new Dictionary<string, Type>(StringComparer.Ordinal);
        private static readonly Dictionary<Type, MethodInfo> _pdGetComp = new Dictionary<Type, MethodInfo>();
        private static readonly object _pdTableLock = new object();
        private static readonly Dictionary<uint, string> _pdOffToName = new Dictionary<uint, string>();
        private static readonly Dictionary<string, uint> _pdNameToOff = new Dictionary<string, uint>(StringComparer.Ordinal);

        
        
        

        



        internal static void InstallPagedDecisionProbe(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                if (!EconomyConfig.PagedDecisionProbeOn)
                {
                    
                    
                    if (_log != null)
                        _log.LogDebug(PdTag + " 决策面板观测探针：已关闭（cfg [Probe] PagedDecisionProbe=false ⇒ 未挂任何钩子）");
                    return;
                }
                if (asm == null)
                {
                    miss++;
                    if (_log != null) _log.LogWarning(PdTag + " 跳过：Assembly-CSharp 未加载");
                    return;
                }

                _pdAsm = asm;
                EnsurePatchBus();   

                var t = Reflect.FindType(asm, "DecisionPanel");
                if (t == null)
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("DecisionPanel（pdprobe）");
                    if (_log != null) _log.LogError(PdTag + " ✘ 找不到 DecisionPanel 类型 ⇒ 探针未挂上（如实报告，不静默）");
                    return;
                }

                string note;
                var setup = PdFindSetup(t, out note);
                if (setup == null)
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("DecisionPanel.Setup（pdprobe）");
                    if (_log != null) _log.LogError(PdTag + " ✘ DecisionPanel 上找不到 2 参 Setup ⇒ 探针未挂上（如实报告）");
                    return;
                }

                BusPost(harmony, BusOwnerPdProbe, setup, BusPrioPdProbe,
                    ctx => Post_PdSetup(ctx.Instance, BusArg(ctx, 0), BusBoolArg(ctx, 1)));

                ok++;
                Suzerain.DiagKit.Diag.Ok("DecisionPanel.Setup(DecisionData,bool) [pdprobe]");

                if (_log != null)
                {
                    _log.LogInfo(PdTag + " ✓ 挂上 Postfix：DecisionPanel.Setup("
                        + setup.GetParameters()[0].ParameterType.Name + ", " + setup.GetParameters()[1].ParameterType.Name
                        + ")｜" + note
                        + "｜只读：不写字段/不建节点/不改状态/不写盘");
                    _log.LogInfo(PdTag + " 自证：dump 上限 " + PdDumpCap + " 次 · state 上限 " + PdStateCap
                        + " 行 · 字段表上限 " + PdFieldCap + " 行 · 连续 3 次异常自动熔断"
                        + "｜原生偏移通道=" + (PdNativeReady() ? "可用" : "未就绪（偏移表会跳过，其余段照打）")
                        + "｜判据行 " + PdTag + "[A]/[B]/[C]/[D]/[E]/[F]"
                        + "｜回退：cfg [Probe] PagedDecisionProbe=false 并重启（= 一个钩子都不挂）");
                }
            }
            catch (Exception e)
            {
                miss++;
                try { Suzerain.DiagKit.Diag.Fail("DecisionPanel.Setup（pdprobe）", e.Message); } catch { }
                if (_log != null) _log.LogWarning(PdTag + " 安装异常（已忽略，不影响游戏）：" + e.GetType().Name + " — " + PdClip(e.Message, 200));
            }
        }

        




        private static MethodInfo PdFindSetup(Type t, out string note)
        {
            note = "";
            MethodInfo any = null;
            try
            {
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != "Setup") continue;
                    var ps = m.GetParameters();
                    if (ps.Length != 2) continue;
                    any = m;
                    if (ps[0].ParameterType.Name == "DecisionData" && ps[1].ParameterType == typeof(bool))
                    {
                        note = "精确签名匹配";
                        return m;
                    }
                }
            }
            catch { }
            if (any != null)
            {
                note = "⚠ 按参数个数回退（唯一 2 参 Setup，类型名与调查记录不同 ⇒ 游戏版本可能变了）";
                return any;
            }
            return null;
        }

        
        
        

        



        private static void Post_PdSetup(object instance, object decisionData, bool isWarDecision)
        {
            if (_pdTripped) return;
            
            if (!EconomyConfig.PagedDecisionProbeOn) return;
            if (instance == null) return;
            _pdSetupCount++;
            try
            {
                PdRun(instance, decisionData, isWarDecision);
                _pdErrStreak = 0;
            }
            catch (Exception e)
            {
                _pdErrors++;
                _pdErrStreak++;
                if (_pdErrStreak == 1)
                    PdLog(PdTag + " ⚠ 探针异常（已吞，不影响面板）：" + e.GetType().Name + " — " + PdClip(e.Message, 240));
                if (_pdErrStreak >= 3)
                {
                    _pdTripped = true;
                    PdLog(PdTag + " ✘ 连续 3 次异常 ⇒ 探针自行熔断（本局不再尝试；面板未受任何影响）");
                }
            }
        }

        
        private static void PdRun(object panel, object data, bool isWarDecision)
        {
            string decKey, decName, decId, title;
            PdDecisionIdentity(data, out decKey, out decName, out decId, out title);

            int contentChildren = -1;
            int buttonChildren = -1;
            object contentRt = PdContentNode(panel);
            if (contentRt != null)
            {
                contentChildren = PdInt(contentRt, "childCount", -1);
                buttonChildren = PdCountContentButtons(contentRt);
            }

            
            bool first = _pdDumped.Add(decKey);
            if (!first)
            {
                if (_pdStateLines < PdStateCap)
                {
                    _pdStateLines++;
                    PdLog(PdTag + "[state] setup#" + _pdSetupCount + " decision=" + PdQ(decName)
                        + " id=" + PdQ(decId) + "（已 dump 过，只打 state）"
                        + "｜content.children=" + PdNum(contentChildren)
                        + " content.buttons=" + PdNum(buttonChildren)
                        + " content.rectH=" + PdRectH(contentRt)
                        + "｜viewportH=" + PdRectH(PdParentOf(contentRt)));
                }
                else if (_pdStateLines == PdStateCap)
                {
                    _pdStateLines++;
                    PdLog(PdTag + "[sum] state 行已达上限 " + PdStateCap + " ⇒ 后续重复 Setup 不再打印（setup 总数=" + _pdSetupCount + "）");
                }
                return;
            }

            if (_pdDumps >= PdDumpCap)
            {
                if (!_pdCapReported)
                {
                    _pdCapReported = true;
                    PdLog(PdTag + "[sum] 完整 dump 已达上限 " + PdDumpCap + " 次 ⇒ 后续只打 [state] 行（去重后不同决策数=" + _pdDumped.Count + "）");
                }
                return;
            }
            _pdDumps++;

            var sb = new StringBuilder(2048);

            
            PdLog(PdTag + " ══ Setup dump #" + _pdDumps + "/" + PdDumpCap
                + "  decision=" + PdQ(decName) + "  id=" + PdQ(decId)
                + "  title=" + PdQ(PdHead(title, 60))
                + "  isWarDecision=" + (isWarDecision ? "true" : "false")
                + "  panelPtr=" + PdPtrHex(panel) + " ══");

            
            sb.Length = 0;
            PdSectionA(sb, panel);
            PdLogBlock(sb);

            
            sb.Length = 0;
            PdSectionB(sb, panel);
            PdLogBlock(sb);

            
            sb.Length = 0;
            PdSectionC(sb, panel);
            PdLogBlock(sb);

            
            sb.Length = 0;
            PdSectionD(sb, panel, contentRt);
            PdLogBlock(sb);

            
            sb.Length = 0;
            PdSectionE(sb, panel);
            PdLogBlock(sb);

            
            sb.Length = 0;
            PdSectionF(sb, panel);
            PdLogBlock(sb);
        }

        
        
        

        private static void PdSectionA(StringBuilder sb, object panel)
        {
            sb.Append(PdTag).Append("[A] 字段↔偏移（原生 il2cpp 元数据：il2cpp_class_get_fields / _offset）\n");

            IntPtr obj = PdNativePtr(panel);
            if (obj == IntPtr.Zero)
            {
                sb.Append("  ⚠ 原生指针为空 ⇒ [A]/[C] 跳过（其余段照打；不要把空白当「没有字段」）\n");
                return;
            }
            IntPtr klass = PdClassOf(obj);
            if (klass == IntPtr.Zero)
            {
                sb.Append("  ⚠ il2cpp_object_get_class 返回 0 ⇒ [A]/[C] 跳过\n");
                return;
            }

            IntPtr iter = IntPtr.Zero;
            int n = 0, rows = 0;
            lock (_pdTableLock) { _pdOffToName.Clear(); _pdNameToOff.Clear(); }
            while (n < PdFieldCap)
            {
                IntPtr f = PdNextField(klass, ref iter);
                if (f == IntPtr.Zero) break;
                n++;
                string nm = PdFieldName(f);
                uint off = PdFieldOffset(f);
                string tn = PdFieldTypeName(f);
                bool known = Array.IndexOf(PdKnownOffsets, off) >= 0;
                string val = PdFieldValue(panel, nm);
                lock (_pdTableLock)
                {
                    if (!string.IsNullOrEmpty(nm) && !_pdOffToName.ContainsKey(off)) _pdOffToName[off] = nm;
                    if (!string.IsNullOrEmpty(nm)) _pdNameToOff[nm] = off;
                }
                sb.Append("  +0x").Append(off.ToString("X2", CultureInfo.InvariantCulture))
                  .Append(known ? " ★" : "  ")
                  .Append(' ').Append(PadRight(nm, 32))
                  .Append(" : ").Append(PadRight(ShortType(tn), 30))
                  .Append(' ').Append(val).Append('\n');
                rows++;
            }
            sb.Append("  （共 ").Append(rows).Append(" 个字段；★ = 调查点名的四个偏移 0x50/0x58/0x60/0x78）\n");
            if (rows == 0)
                sb.Append("  ✘ **0 行 ⇒ 本段仪器无效**（不是「面板没有字段」）：原生枚举没返回任何字段，[C] 的结论一律作废\n");
        }

        
        
        

        






        private static string PdFieldValue(object owner, string fieldName)
        {
            try
            {
                if (string.IsNullOrEmpty(fieldName)) return "=?";
                string prop = fieldName.Replace('<', '_').Replace('>', '_');
                object v;
                if (!PdTryGet(owner, prop, out v)) return "=(读不到)";
                if (v == null) return "=null";
                if (v is bool) return (bool)v ? "=true" : "=false";
                if (v is string) return "=" + PdQ((string)v);
                if (v is int || v is long || v is float || v is double || v is uint || v is short || v is byte)
                    return "=" + Convert.ToString(v, CultureInfo.InvariantCulture);
                if (v.GetType().IsEnum) return "=" + v.ToString();
                int count = PdListCount(v);
                if (count >= 0) return "List.Count=" + count;
                string nm = PdText(v, "name");
                if (nm != null)
                {
                    int cc = PdInt(v, "childCount", -1);
                    return "='" + nm + "'" + (cc >= 0 ? (" children=" + cc) : "");
                }
                string nid = PdText(v, "NameInDatabase");
                if (nid != null) return "NameInDatabase=" + PdQ(nid);
                return "=<" + v.GetType().Name + ">";
            }
            catch { return "=(摘要失败)"; }
        }

        private static void PdSectionB(StringBuilder sb, object panel)
        {
            sb.Append(PdTag).Append("[B] 关键成员 → 节点（只读；name/parent/childCount/rect/sizeDelta/comps）\n");
            for (int i = 0; i < PdKeyMembers.Length; i++)
            {
                string name = PdKeyMembers[i];
                object v;
                bool ok = PdTryGet(panel, name, out v);
                sb.Append("  ").Append(PadRight(name, 32)).Append(" = ");
                if (!ok)
                {
                    sb.Append("(读不到：代理上没有这个属性/字段 —— 可能游戏版本改了)\n");
                    continue;
                }
                sb.Append(PdDescribeMember(v)).Append('\n');
            }
        }

        
        private static string PdDescribeMember(object v)
        {
            if (v == null) return "(null)";
            try
            {
                
                if (v is bool) return (bool)v ? "true" : "false";
                if (v is string) return PdQ((string)v);

                
                int count = PdListCount(v);
                if (count >= 0) return "Count=" + count;

                
                object tr = PdGet(v, "transform");
                if (tr == null) tr = v;                         
                string nm = PdText(tr, "name");
                if (nm == null)
                {
                    
                    string nid = PdText(v, "NameInDatabase");
                    if (nid != null) return "NameInDatabase=" + PdQ(nid);
                    return "<" + v.GetType().Name + ">";
                }

                var sb = new StringBuilder();
                sb.Append('\'').Append(nm).Append('\'');
                object parent = PdGet(tr, "parent");
                
                
                sb.Append(" 父=").Append(parent == null
                    ? "(根)"
                    : (PdQ(PdText(parent, "name")) + "(children=" + PdNum(PdInt(parent, "childCount", -1)) + ")"));
                sb.Append(" children=").Append(PdNum(PdInt(tr, "childCount", -1)));
                sb.Append(' ').Append(PdGeometry(tr));
                sb.Append(" comps=[").Append(PdComponentList(PdGet(tr, "gameObject"))).Append(']');

                
                string text = PdText(v, "text");
                if (!string.IsNullOrEmpty(text)) sb.Append(" text=").Append(PdQ(PdHead(text, 40)));
                return sb.ToString();
            }
            catch { return "(描述失败)"; }
        }

        
        
        

        private static void PdSectionC(StringBuilder sb, object panel)
        {
            sb.Append(PdTag).Append("[C] ★ +0x50 判定 + 仪器自证\n");

            string n50, n58, n60, n78;
            lock (_pdTableLock)
            {
                _pdOffToName.TryGetValue(0x50u, out n50);
                _pdOffToName.TryGetValue(0x58u, out n58);
                _pdOffToName.TryGetValue(0x60u, out n60);
                _pdOffToName.TryGetValue(0x78u, out n78);
            }

            
            int selfOk = 0, selfAll = 0;
            selfAll++; if (n58 == PdKnownNames[1]) selfOk++;
            selfAll++; if (n60 == PdKnownNames[2]) selfOk++;
            selfAll++; if (n78 == PdKnownNames[3]) selfOk++;
            sb.Append("  自证：+0x58=").Append(PdQOr(n58)).Append(n58 == PdKnownNames[1] ? " ✓" : " ✗")
              .Append("  +0x60=").Append(PdQOr(n60)).Append(n60 == PdKnownNames[2] ? " ✓" : " ✗")
              .Append("  +0x78=").Append(PdQOr(n78)).Append(n78 == PdKnownNames[3] ? " ✓" : " ✗")
              .Append("  ⇒ ").Append(selfOk).Append('/').Append(selfAll)
              .Append(selfOk == selfAll
                  ? " 吻合 ⇒ **偏移表可信，下面 +0x50 的定名可用**\n"
                  : " **不吻合 ⇒ 偏移表不可信，[C] 关于 +0x50 的定名作废（只能看 [B] 的节点形状）**\n");

            
            sb.Append("  +0x50 = ").Append(PdQOr(n50)).Append('\n');
            if (!string.IsNullOrEmpty(n50))
            {
                object v;
                PdTryGet(panel, n50.Replace('<', '_').Replace('>', '_'), out v);
                sb.Append("    ↳ 该字段指向 ").Append(PdDescribeMember(v)).Append('\n');

                
                object title = PdGet(panel, "decisionTitleText");
                object titleParent = title == null ? null : PdGet(PdGet(title, "transform"), "parent");
                IntPtr a = PdNativePtr(v);
                IntPtr b = PdNativePtr(titleParent);
                sb.Append("    ↳ 与 decisionTitleText.transform.parent(='")
                  .Append(PdText(titleParent, "name") ?? "?").Append("') 同一对象? ")
                  .Append(a != IntPtr.Zero && a == b ? "**是**（+0x50 就是 Content 这一类节点）"
                                                     : "**否**（+0x50 与标题父节点不是同一个节点）")
                  .Append("  [ptr ").Append(PdPtrHex(v)).Append(" vs ").Append(PdPtrHex(titleParent)).Append("]\n");
            }
            sb.Append("  读法：+0x50 是 `SContentCreator::RemoveAllInstances` 的**容器实参**"
                    + "（0x009B27D6 → 0x009B2800）；它到底等于 Content 还是选项容器，就看上面两行\n");

            
            uint oMin, oWar;
            bool hMin, hWar;
            lock (_pdTableLock)
            {
                hMin = _pdNameToOff.TryGetValue("isMinimizable", out oMin);
                hWar = _pdNameToOff.TryGetValue("isWarDecision", out oWar);
            }
            sb.Append("  附：isMinimizable=+0x").Append(hMin ? oMin.ToString("X2", CultureInfo.InvariantCulture) : "?")
              .Append("  isWarDecision=+0x").Append(hWar ? oWar.ToString("X2", CultureInfo.InvariantCulture) : "?")
              .Append("（反汇编 0x009B2785/0x009B278B 连续写两个 bool ⇒ 应当紧挨着、且在 +0x80/+0x81）\n");
        }

        
        
        

        private static void PdSectionD(StringBuilder sb, object panel, object contentRt)
        {
            sb.Append(PdTag).Append("[D] Content / Viewport（★ rect 是**本帧读到**的运行时值，见交付文档 §7 读法）\n");

            if (contentRt == null)
            {
                sb.Append("  ⚠ 取不到 decisionTitleText.transform.parent ⇒ 本段跳过\n");
                return;
            }

            PdNodeDetail(sb, "  Content(标题父节点)", contentRt, true);
            sb.Append("      子节点: ").Append(PdChildNames(contentRt, PdChildCap)).Append('\n');

            object viewport = PdGet(contentRt, "parent");
            if (viewport != null)
            {
                PdNodeDetail(sb, "  Viewport(可见窗口)", viewport, true);
                sb.Append("      子节点: ").Append(PdChildNames(viewport, PdChildCap)).Append('\n');
            }
            else sb.Append("  Viewport: (Content 无父节点?)\n");

            
            object go = PdGet(contentRt, "gameObject");
            object vlg = PdGetComponent(go, PdType("UnityEngine.UI.VerticalLayoutGroup"));
            if (vlg != null)
                sb.Append("  Content.VerticalLayoutGroup.preferredHeight = ")
                  .Append(PdNum(PdFloat(vlg, "preferredHeight", float.NaN)))
                  .Append("（NaN/0 = 布局尚未重排，属正常：读布局值要给下一帧）\n");
            object fitter = PdGetComponent(go, PdType("UnityEngine.UI.ContentSizeFitter"));
            if (fitter != null)
                sb.Append("  Content.ContentSizeFitter.verticalFit = ").Append(PdText(fitter, "verticalFit") ?? "?").Append('\n');

            
            int sw = PdScreenDim("width"), sh = PdScreenDim("height");
            if (sw > 0 && sh > 0)
                sb.Append("  Screen = ").Append(sw).Append('×').Append(sh)
                  .Append("（画布单位换算见 [F] 的 scaleFactor；二者不同系，别直接相减）\n");
            else sb.Append("  Screen = (未解析，跳过)\n");
        }

        
        
        

        private static void PdSectionE(StringBuilder sb, object panel)
        {
            sb.Append(PdTag).Append("[E] 选项按钮归属\n");
            object list = PdGet(panel, "instantiatedDecisionOptionButtons");
            sb.Append("  instantiatedDecisionOptionButtons.Count = ").Append(PdNum(PdListCount(list))).Append('\n');

            object content = PdContentNode(panel);
            int inContent = PdCountContentButtons(content);
            sb.Append("  Content 的子节点 = ").Append(PdNum(PdInt(content, "childCount", -1)))
              .Append(" ｜其中是 TemplateDecisionOptionButton 的 = ").Append(PdNum(inContent)).Append('\n');

            object holder = PdGet(panel, "contentHolder");
            object container = PdGet(panel, "container");
            sb.Append("  contentHolder.childCount = ").Append(PdNum(PdInt(holder, "childCount", -1)))
              .Append(" ｜container.childCount = ").Append(PdNum(PdInt(container, "childCount", -1))).Append('\n');
        }

        
        
        

        private static void PdSectionF(StringBuilder sb, object panel)
        {
            sb.Append(PdTag).Append("[F] Canvas 链（向上最多 ").Append(PdAncestorCap)
              .Append(" 层；只看有 Canvas / CanvasScaler / ScalableCanvas 的节点）\n");
            object tr = PdGet(panel, "transform");
            int printed = 0, depth = 0;
            while (tr != null && depth < PdAncestorCap)
            {
                object go = PdGet(tr, "gameObject");
                object canvas = PdGetComponent(go, PdType("UnityEngine.Canvas"));
                object scaler = PdGetComponent(go, PdType("UnityEngine.UI.CanvasScaler"));
                object scalable = PdGetComponent(go, PdType("ScalableCanvas"));
                if ((canvas != null || scaler != null || scalable != null) && printed < 4)
                {
                    printed++;
                    sb.Append("  @").Append(depth).Append(" '").Append(PdText(tr, "name") ?? "?").Append("'");
                    sb.Append(" canvas=").Append(canvas != null ? "y" : "n")
                      .Append(" canvasScaler=").Append(scaler != null ? "y" : "n")
                      .Append(" ScalableCanvas=").Append(scalable != null ? "y" : "n");
                    if (canvas != null)
                        sb.Append(" | Canvas{scaleFactor=").Append(PdNum(PdFloat(canvas, "scaleFactor", float.NaN)))
                          .Append(" renderMode=").Append(PdText(canvas, "renderMode") ?? "?")
                          .Append(" refPPU=").Append(PdNum(PdFloat(canvas, "referencePixelsPerUnit", float.NaN)))
                          .Append(" isRoot=").Append(PdText(canvas, "isRootCanvas") ?? "?")
                          .Append('}');
                    if (scaler != null)
                        sb.Append(" | CanvasScaler{uiScaleMode=").Append(PdText(scaler, "uiScaleMode") ?? "?")
                          .Append(" refRes=").Append(PdV2(scaler, "referenceResolution"))
                          .Append(" matchWH=").Append(PdNum(PdFloat(scaler, "matchWidthOrHeight", float.NaN)))
                          .Append(" scaleFactor=").Append(PdNum(PdFloat(scaler, "scaleFactor", float.NaN)))
                          .Append('}');
                    if (scalable != null)
                    {
                        object inner = PdGet(scalable, "canvasScaler");
                        sb.Append(" | ScalableCanvas{canvasScaler=")
                          .Append(inner == null ? "(null)" : ("'" + (PdText(inner, "name") ?? "?") + "'"))
                          .Append(" 同一对象? ").Append(
                              (PdNativePtr(inner) != IntPtr.Zero && PdNativePtr(inner) == PdNativePtr(scaler)) ? "是" : "否")
                          .Append('}');
                    }
                    sb.Append('\n');
                }
                tr = PdGet(tr, "parent");
                depth++;
            }
            if (printed == 0)
                sb.Append("  （向上 ").Append(PdAncestorCap).Append(" 层未见 Canvas/CanvasScaler/ScalableCanvas —— 类型可能换了名字）\n");
        }

        
        
        

        private static void PdNodeDetail(StringBuilder sb, string head, object rt, bool withComps)
        {
            sb.Append(head).Append(" '").Append(PdText(rt, "name") ?? "?").Append('\'');
            object parent = PdGet(rt, "parent");
            sb.Append(" 父=").Append(parent == null ? "(根)" : PdQ(PdText(parent, "name")));
            sb.Append(" children=").Append(PdNum(PdInt(rt, "childCount", -1)));
            sb.Append(' ').Append(PdGeometry(rt));
            if (withComps)
                sb.Append(" comps=[").Append(PdComponentList(PdGet(rt, "gameObject"))).Append(']');
            sb.Append('\n');
        }

        private static string PdGeometry(object rt)
        {
            if (rt == null) return "rect=?";
            var sb = new StringBuilder();
            sb.Append("rect=").Append(PdRectW(rt)).Append('×').Append(PdRectH(rt));
            object size = PdGet(rt, "sizeDelta");
            if (size != null)
                sb.Append(" sizeDelta=(").Append(PdNum(PdFloat(size, "x", float.NaN)))
                  .Append(',').Append(PdNum(PdFloat(size, "y", float.NaN))).Append(')');
            object ap = PdGet(rt, "anchoredPosition");
            if (ap != null)
                sb.Append(" anchoredPos=(").Append(PdNum(PdFloat(ap, "x", float.NaN)))
                  .Append(',').Append(PdNum(PdFloat(ap, "y", float.NaN))).Append(')');
            return sb.ToString();
        }

        private static object PdContentNode(object panel)
        {
            try
            {
                object title = PdGet(panel, "decisionTitleText");
                object tr = title == null ? null : PdGet(title, "transform");
                return tr == null ? null : PdGet(tr, "parent");
            }
            catch { return null; }
        }

        private static object PdParentOf(object rt) { return rt == null ? null : PdGet(rt, "parent"); }

        private static int PdCountContentButtons(object content)
        {
            try
            {
                if (content == null) return -1;
                var btnType = PdType("TemplateDecisionOptionButton");
                if (btnType == null) return -1;
                int n = PdInt(content, "childCount", -1);
                if (n < 0) return -1;
                int hit = 0;
                for (int i = 0; i < Math.Min(n, PdChildCap + 8); i++)
                {
                    object child = Reflect.Call1(content, "GetChild", i);
                    if (child == null) continue;
                    if (PdGetComponent(child, btnType) != null) hit++;
                }
                return hit;
            }
            catch { return -1; }
        }

        private static string PdChildNames(object tr, int max)
        {
            try
            {
                int n = PdInt(tr, "childCount", -1);
                if (n < 0) return "(无 childCount)";
                var sb = new StringBuilder();
                sb.Append(n).Append(":[");
                for (int i = 0; i < Math.Min(n, max); i++)
                {
                    if (i > 0) sb.Append(", ");
                    object c = Reflect.Call1(tr, "GetChild", i);
                    string nm = PdText(c, "name");
                    sb.Append(nm == null ? "?" : nm);
                }
                if (n > max) sb.Append(", …(+" + (n - max) + ")");
                return sb.Append(']').ToString();
            }
            catch { return "(读子节点失败)"; }
        }

        private static string PdComponentList(object go)
        {
            if (go == null) return "?";
            var sb = new StringBuilder();
            for (int i = 0; i < PdCompCandidates.Length; i++)
            {
                var t = PdType(PdCompCandidates[i]);
                if (t == null) continue;
                if (PdGetComponent(go, t) == null) continue;
                if (sb.Length > 0) sb.Append(',');
                sb.Append(PdSimpleName(PdCompCandidates[i]));
            }
            return sb.ToString();
        }

        
        
        

        private static bool PdNativeReady()
        {
            try
            {
                
                return Il2Cpp.il2cpp_domain_get() != IntPtr.Zero;
            }
            catch { return false; }
        }

        private static IntPtr PdNativePtr(object o)
        {
            try
            {
                var b = o as Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase;
                return b == null ? IntPtr.Zero : b.Pointer;
            }
            catch { return IntPtr.Zero; }
        }

        private static IntPtr PdClassOf(IntPtr obj)
        {
            try { return Il2Cpp.il2cpp_object_get_class(obj); } catch { return IntPtr.Zero; }
        }

        private static IntPtr PdNextField(IntPtr klass, ref IntPtr iter)
        {
            try { return Il2Cpp.il2cpp_class_get_fields(klass, ref iter); } catch { return IntPtr.Zero; }
        }

        private static string PdFieldName(IntPtr f)
        {
            try { return Il2Cpp.il2cpp_field_get_name_(f); } catch { return null; }
        }

        private static uint PdFieldOffset(IntPtr f)
        {
            try { return Il2Cpp.il2cpp_field_get_offset(f); } catch { return 0xFFFFFFFFu; }
        }

        private static string PdFieldTypeName(IntPtr f)
        {
            try
            {
                IntPtr t = Il2Cpp.il2cpp_field_get_type(f);
                return t == IntPtr.Zero ? null : Il2Cpp.il2cpp_type_get_name_(t);
            }
            catch { return null; }
        }

        
        
        

        
        private static bool PdTryGet(object o, string name, out object value)
        {
            value = null;
            if (name == null || !Reflect.Usable(o)) return false;
            try
            {
                var t = o.GetType();
                var p = AccessTools.Property(t, name);
                if (p != null && p.CanRead && p.GetIndexParameters().Length == 0)
                {
                    value = p.GetValue(o);
                    return true;
                }
                var f = AccessTools.Field(t, name);
                if (f != null)
                {
                    value = f.GetValue(o);
                    return true;
                }
            }
            catch { return false; }
            return false;
        }

        private static object PdGet(object o, string name)
        {
            object v;
            return PdTryGet(o, name, out v) ? v : null;
        }

        private static string PdText(object o, string name)
        {
            try
            {
                object v = PdGet(o, name);
                return v == null ? null : Reflect.Str(v);
            }
            catch { return null; }
        }

        private static int PdInt(object o, string name, int fallback)
        {
            try
            {
                object v = PdGet(o, name);
                return v == null ? fallback : Convert.ToInt32(v, CultureInfo.InvariantCulture);
            }
            catch { return fallback; }
        }

        private static float PdFloat(object o, string name, float fallback)
        {
            try
            {
                object v = PdGet(o, name);
                if (v == null) return fallback;
                return Convert.ToSingle(v, CultureInfo.InvariantCulture);
            }
            catch { return fallback; }
        }

        private static string PdNum(int v) { return v < 0 ? "?" : v.ToString(CultureInfo.InvariantCulture); }

        private static string PdNum(float v)
        {
            if (float.IsNaN(v) || float.IsInfinity(v)) return "NaN";
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string PdRectW(object rt)
        {
            float v = PdFloat(PdGet(rt, "rect"), "width", float.NaN);
            return float.IsNaN(v) ? "?" : PdNum(v);
        }

        private static string PdRectH(object rt)
        {
            float v = PdFloat(PdGet(rt, "rect"), "height", float.NaN);
            return float.IsNaN(v) ? "?" : PdNum(v);
        }

        private static string PdV2(object o, string name)
        {
            try
            {
                object v = PdGet(o, name);
                if (v == null) return "?";
                return "(" + PdNum(PdFloat(v, "x", float.NaN)) + "," + PdNum(PdFloat(v, "y", float.NaN)) + ")";
            }
            catch { return "?"; }
        }

        private static int PdListCount(object list)
        {
            try
            {
                if (list == null) return -1;
                if (!Reflect.Usable(list)) return -1;
                object c = PdGet(list, "Count");
                if (c != null) return Convert.ToInt32(c, CultureInfo.InvariantCulture);
                var il = list as System.Collections.ICollection;
                if (il != null) return il.Count;
            }
            catch { }
            return -1;
        }

        private static int PdScreenDim(string which)
        {
            try
            {
                var t = PdType("UnityEngine.Screen");
                if (t == null) return -1;
                var p = t.GetProperty(which, BindingFlags.Public | BindingFlags.Static);
                if (p == null) return -1;
                object v = p.GetValue(null);
                return v == null ? -1 : Convert.ToInt32(v, CultureInfo.InvariantCulture);
            }
            catch { return -1; }
        }

        
        private static Type PdType(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return null;
            lock (_pdTypeLock)
            {
                Type cached;
                if (_pdTypes.TryGetValue(fullName, out cached)) return cached;
            }
            Type found = null;
            try
            {
                
                if (_pdAsm != null && fullName.IndexOf('.') < 0)
                {
                    try { found = _pdAsm.GetType(fullName, false); } catch { found = null; }
                }
                
                if (found == null) { try { found = Type.GetType(fullName, false); } catch { found = null; } }
            }
            catch { found = null; }
            if (found == null)
            {
                Assembly[] all = null;
                try { all = AppDomain.CurrentDomain.GetAssemblies(); } catch { all = null; }
                if (all != null)
                {
                    for (int i = 0; i < all.Length; i++)
                    {
                        var a = all[i];
                        if (a == null) continue;
                        try { found = a.GetType(fullName, false); } catch { found = null; }
                        if (found != null) break;
                    }
                }
            }
            lock (_pdTypeLock) { _pdTypes[fullName] = found; }
            return found;
        }

        
        private static object PdGetComponent(object compOrGo, Type compType)
        {
            if (compOrGo == null || compType == null) return null;
            try
            {
                MethodInfo mi = null;
                lock (_pdTypeLock) { _pdGetComp.TryGetValue(compType, out mi); }
                if (mi == null)
                {
                    foreach (var m in compOrGo.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (m == null || m.Name != "GetComponent" || !m.IsGenericMethodDefinition) continue;
                        if (m.GetGenericArguments().Length != 1) continue;
                        try { mi = m.MakeGenericMethod(compType); } catch { mi = null; continue; }
                        if (mi != null) break;
                    }
                    lock (_pdTypeLock) { if (mi != null) _pdGetComp[compType] = mi; }
                }
                if (mi == null) return null;
                object v = mi.Invoke(compOrGo, null);
                return v;
            }
            catch { return null; }
        }

        
        
        

        private static void PdDecisionIdentity(object data, out string key, out string name, out string id, out string title)
        {
            key = "?"; name = "?"; id = "?"; title = "";
            try
            {
                if (data == null) return;
                name = PdText(data, "NameInDatabase") ?? "?";
                id = PdText(data, "Id") ?? "?";
                object props = PdGet(data, "DecisionProperties");
                if (props != null) title = PdText(props, "Title") ?? "";
                key = id + "|" + name;
            }
            catch { }
        }

        private static string PdQ(string s)
        {
            return s == null ? "null" : "\"" + PdClip(s, 120) + "\"";
        }

        private static string PdQOr(string s) { return s == null ? "(未在字段表里找到)" : "\"" + s + "\""; }

        private static string PdClip(string s, int max)
        {
            if (s == null) return "";
            s = s.Replace("\r", " ").Replace("\n", " ");
            return s.Length <= max ? s : s.Substring(0, max) + "…";
        }

        private static string PdHead(string s, int max) { return PdClip(s, max); }

        private static string PadRight(string s, int width)
        {
            if (s == null) s = "?";
            return s.Length >= width ? s : s + new string(' ', width - s.Length);
        }

        private static string ShortType(string tn)
        {
            if (string.IsNullOrEmpty(tn)) return "?";
            int dot = tn.LastIndexOf('.');
            return dot < 0 ? tn : tn.Substring(dot + 1);
        }

        private static string PdSimpleName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return "?";
            int dot = fullName.LastIndexOf('.');
            return dot < 0 ? fullName : fullName.Substring(dot + 1);
        }

        private static string PdPtrHex(object o)
        {
            try
            {
                IntPtr p = PdNativePtr(o);
                return p == IntPtr.Zero ? "0x0" : "0x" + p.ToInt64().ToString("X8", CultureInfo.InvariantCulture);
            }
            catch { return "0x?"; }
        }

        
        
        

        private static void PdLog(string line)
        {
            try { if (_log != null) _log.LogInfo(line); } catch { }
        }

        private static void PdLogBlock(StringBuilder sb)
        {
            if (sb == null || sb.Length == 0) return;
            
            string all = sb.ToString();
            int start = 0;
            while (start < all.Length)
            {
                int nl = all.IndexOf('\n', start);
                if (nl < 0) nl = all.Length;
                string line = all.Substring(start, nl - start);
                if (line.Length > 0)
                {
                    
                    
                    if (!line.StartsWith(PdTag, StringComparison.Ordinal)) line = PdTag + " " + line;
                    PdLog(line);
                }
                start = nl + 1;
            }
        }
    }
}
