








































using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwnerC2 = "Oikonomia.C2MultiSelect";

        
        private const int BusPrioC2AfterProbe = 200;

        

        private const int BusPrioC2Control = 1000;

        
        private static int _c2Hooks;
        private static int _c2Lines;
        private const int C2LineCap = 80;
        
        private static readonly HashSet<string> _c2Done = new HashSet<string>(StringComparer.Ordinal);
        
        private static readonly HashSet<string> _c2Families = new HashSet<string>(StringComparer.Ordinal);

        
        
        private const int C2PageLineCap = 60;
        private static int _c2PageLines;
        
        private const int C2ClickLineCap = 40;
        private static int _c2ClickLines;
        
        private static int _c2OnFinishLines;
        
        private const int C2IdxLineCap = 60;
        private static int _c2IdxLines;
        
        private const int C2BudgetLineCap = 200;
        private static int _c2BudgetLines;
        
        private static object _c2Panel;
        private static string _c2PanelName = "";
        
        private static string _c2DecisionId = "";
        
        private static readonly C2Selection _c2Sel = new C2Selection();
        
        private static object _c2ConfirmOption;
        
        private static int _c2ConfirmIndex = -1;
        private static bool _c2Active;
        
        private static readonly HashSet<int> _c2ExclusiveIdx = new HashSet<int>();
        
        private static System.Reflection.MethodInfo _c2LuaRun;

        



        internal static void InstallC2MultiSelect(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                if (EconomyConfig.C2MultiSelect == null || !EconomyConfig.C2MultiSelectOn)
                {
                    _log.LogDebug("[OI][c2] 决策多选补丁：已关闭（未挂任何钩子）");
                    return;
                }
                if (asm == null) { _log.LogWarning("[OI][c2] 跳过：Assembly-CSharp 未加载"); return; }

                
                
                EnsurePatchBus();

                string engine = EconomyConfig.C2EngineValue;
                int hit = 0;
                if (engine == "decision" || engine == "both") hit += InstallC2DecisionFamily(harmony, asm, ref miss);
                if (engine == "legacy" || engine == "both") hit += InstallC2LegacyFamily(harmony, asm, ref miss);
                _c2Hooks = hit;

                if (hit > 0) { ok++; }
                else { miss++; _log.LogError("[OI][c2] ✘✘ **未挂上任何挂点** ⇒ 本轮 C2 不生效（如实报告，不静默）"); }

                var cf = EconomyConfig.C2Prefixes != null ? EconomyConfig.C2Prefixes.Value : "";
                _log.LogInfo("[OI][c2] 安装完成：Engine=" + engine + "｜钩子 " + hit + " 个｜目标族前缀 = [" + cf + "]｜"
                    + "min=" + C2Min + " max=" + C2Max + "｜确认项文案=[" + EconomyConfig.C2ConfirmTextValue + "]"
                    + "｜预算闸：下限=" + EconomyConfig.C2BudgetFloorValue + "（cfg [C2] BudgetFloor）"
                    + " 变量=" + C2BudgetRule.BudgetVar
                    + "｜★【2.17.4】再点已选项 = 取消：" + (EconomyConfig.C2DeselectOn
                        ? "开 ✓（cfg [C2] Deselect=true）⇒ 再点已选项会**反向执行**它的指令把副作用撤回去"
                        : "关（cfg [C2] Deselect=false）⇒ 回到 2.17.3 幂等语义（再点 = 什么都不做 + 告警）")
                    + "｜★ 判据行：[OI][c2][setup] / [OI][c2][idx] / [OI][c2][budget] / [OI][c2][pick]"
                    + " / [OI][c2][undo]（登记撤回指令）/ [OI][c2][unpick]（真的取消了） / [OI][c2][confirm]"
                    + "｜回退：cfg [C2] MultiSelect=false（关掉即完全无副作用 ✓）或 [C2] Engine=legacy");
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][c2] 安装异常（已忽略，不影响游戏）：" + e.Message);
            }
        }

        
        
        
        private static int InstallC2DecisionFamily(Harmony harmony, Assembly asm, ref int miss)
        {
            int hit = 0;
            try
            {
                var t = Reflect.FindType(asm, "DecisionPanel");
                if (t == null)
                {
                    miss++;
                    _log.LogError("[OI][c2][decision] ✘✘ 找不到 DecisionPanel 类型 ⇒ 新族一个挂点都没挂上"
                        + "（回退：[C2] Engine=legacy）");
                    return 0;
                }

                
                

                
                int n1 = 0;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != "Setup" || m.GetParameters().Length != 2) continue;
                    try
                    {
                        
                        BusPost(harmony, BusOwnerC2, m, BusPrioC2AfterProbe,
                            ctx => Post_C2DecisionSetup(ctx.Instance, BusArg(ctx, 0)));
                        n1++;
                        _log.LogInfo("[OI][c2][decision] 已挂 Postfix：[一] DecisionPanel.Setup("
                            + m.GetParameters()[0].ParameterType.Name + ", " + m.GetParameters()[1].ParameterType.Name + ")");
                    }
                    catch (Exception e) { _log.LogError("[OI][c2][decision] ✘✘ Setup Postfix 挂载失败：" + e.GetType().Name); }
                }
                if (n1 == 0)
                {
                    miss++;
                    _log.LogError("[OI][c2][decision] ✘✘ **未挂上** DecisionPanel.Setup(2 参数) ⇒ 新族回读与追加都不会发生");
                }
                else hit++;

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                var t2 = Reflect.FindType(asm, "TemplateDecisionOptionButton");
                int n2 = 0;
                if (t2 == null)
                {
                    miss++;
                    _log.LogError("[OI][c2][decision] ✘✘ 找不到 TemplateDecisionOptionButton 类型 ⇒ 多选不可用（只能单选）");
                }
                else
                {
                    foreach (var m in t2.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                    {
                        if (m == null || m.Name != "OnClick" || m.GetParameters().Length != 0) continue;
                        try
                        {
                            
                            
                            
                            
                            
                            
                            BusPreCtl(harmony, BusOwnerC2, m, BusPrioC2Control,
                                ctx => { if (!Pre_C2OptionClick(ctx.Instance)) ctx.Skip = true; });
                            n2++;
                            _log.LogInfo("[OI][c2][decision] 已挂 Prefix：[二] TemplateDecisionOptionButton.OnClick()"
                                + "（★ 真实点击入口）");
                        }
                        catch (Exception e) { _log.LogError("[OI][c2][decision] ✘✘ OnClick Prefix 挂载失败：" + e.GetType().Name); }
                    }
                    if (n2 == 0)
                    {
                        miss++;
                        _log.LogError("[OI][c2][decision] ✘✘ **未挂上** TemplateDecisionOptionButton.OnClick(0 参数)"
                            + " ⇒ 多选不可用（只能单选）");
                    }
                    else hit++;
                }

                
                
                
                
                
                
                
                int n3 = 0;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != "OnFinish" || m.GetParameters().Length != 1) continue;
                    try
                    {
                        
                        
                        
                        
                        BusPreRo(harmony, BusOwnerC2, m, BusPrioC2AfterProbe,
                            ctx => Pre_C2DecisionFinish(ctx.Instance, BusArg(ctx, 0)));
                        n3++;
                        _log.LogInfo("[OI][c2][decision] 已挂 Prefix：[三] DecisionPanel.OnFinish("
                            + m.GetParameters()[0].ParameterType.Name + ")—— 仅自证，不改行为");
                    }
                    catch (Exception e) { _log.LogError("[OI][c2][decision] ✘✘ OnFinish 自证钩挂载失败：" + e.GetType().Name); }
                }

                _log.LogInfo("[OI][c2][decision] 新族挂载完成：Setup=" + n1 + " 个 · OnClick=" + n2 + " 个 · OnFinish(自证)=" + n3 + " 个"
                    + "｜★ 可多选判据看 [OI][c2][pick] / [OI][c2][confirm] 两行"
                    + "｜★ 入口判据看 [OI][c2][click]（OnClick）与 [OI][c2][onfinish]（应为 0 行）");
            }
            catch (Exception e)
            {
                miss++;
                _log.LogError("[OI][c2][decision] ✘✘ 安装异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
            return hit;
        }

        





        private static void Post_C2DecisionSetup(object __instance, object __0)
        {
            try
            {
                if (EconomyConfig.C2MultiSelect == null || !EconomyConfig.C2MultiSelectOn) return;
                if (__instance == null || __0 == null) return;

                
                
                
                
                
                
                
                
                _c2Active = false;
                _c2Panel = null;
                _c2ConfirmOption = null;
                _c2ConfirmIndex = -1;
                _c2ExclusiveIdx.Clear();

                string name = IdentifyDecisionName(__0);
                _c2DecisionId = Convert.ToString(Reflect.Prop(__0, "Id")) ?? "";   
                object props = Reflect.Prop(__0, "DecisionProperties");
                object opts = props == null ? null : Reflect.Prop(props, "Options");
                int optCount = ListCount(opts);
                int shown = ListCount(Reflect.Prop(__instance, "instantiatedDecisionOptionButtons"));
                string family;
                bool inScope = C2Scope.Match(name, CfgPrefixes(), out family);

                if (inScope || _c2PageLines < C2PageLineCap)   
                {
                    _c2PageLines++;
                    _log.LogInfo("[OI][c2][page] name=" + Short(name) + " 选项=" + optCount + " 已建按钮=" + shown
                        + " in-scope=" + (inScope ? "true ✓ 族=" + family : "false")
                        + "（★ 这一行是「这四个决策走哪一族」的唯一判据 ✓）");
                }
                if (!inScope) return;

                
                
                
                
                
                
                
                
                
                var legal = new List<int>();
                object btnList = Reflect.Prop(__instance, "instantiatedDecisionOptionButtons");
                int btnCount = ListCount(btnList);
                bool legalOk = CollectLegalIndices(btnList, btnCount, optCount, legal);
                if (!legalOk || legal.Count == 0)
                {
                    legal.Clear();
                    int fallback = optCount > 0 ? optCount : (btnCount > 0 ? btnCount : 0);
                    for (int i = 0; i < fallback; i++) legal.Add(i);
                    if (_c2IdxLines < C2IdxLineCap)
                    {
                        _c2IdxLines++;
                        _log.LogWarning("[OI][c2][idx] 选项数=" + optCount + " 按钮数=" + btnCount
                            + " ⇒ ⚠ 读不到按钮 index，回退连续区间 [0.." + (fallback - 1) + "]"
                            + "｜若本页有被 Condition 过滤的选项，高位下标会选不中（本行出现即需回报）");
                    }
                }
                else if (btnCount != optCount && _c2IdxLines < C2IdxLineCap)
                {
                    
                    _c2IdxLines++;
                    _log.LogInfo("[OI][c2][idx] 选项数=" + optCount + " 按钮数=" + btnCount
                        + " 合法下标=" + Join(legal) + "（★ 按钮数<选项数 ⇒ 有选项被 Condition 过滤；"
                        + "不是错误，是 Setup 0x009B2985 的正常行为 ⇒ 合法下标本就该跳过被过滤的那些）");
                }

                
                int pickable = legal.Count;
                var lim = C2Plan.Limits(pickable, C2Min, C2Max);
                if (lim.Max <= 1)
                {
                    _log.LogWarning("[OI][c2][pick] ⚠ 本页只有 " + pickable + " 个可选按钮 ⇒ 多选无意义（不改行为）");
                    return;
                }

                
                
                
                
                
                
                
                
                bool sameDecision = !string.IsNullOrEmpty(name) && _c2PanelName == name;
                var carry = new List<int>();
                
                
                var carryUndo = new List<string>();
                
                
                
                
                
                
                
                var carryCost = new List<int>();
                var carryCharged = new List<bool>();
                var carryNum = new List<IDictionary<string, int>>();
                if (sameDecision)
                {
                    for (int i = 0; i < _c2Sel.Picked.Count; i++)
                    {
                        carry.Add(_c2Sel.Picked[i]);
                        carryUndo.Add(_c2Sel.UndoOf(_c2Sel.Picked[i]));
                        carryCost.Add(_c2Sel.CostOf(_c2Sel.Picked[i]));
                        carryCharged.Add(_c2Sel.ChargedOf(_c2Sel.Picked[i]));
                        carryNum.Add(_c2Sel.NumDeltasOf(_c2Sel.Picked[i]));
                    }
                }

                _c2Panel = __instance;
                _c2PanelName = name;

                
                
                _c2ExclusiveIdx.Clear();
                for (int i = 0; i < optCount; i++)
                {
                    object oi = IndexN(opts, i);
                    if (oi != null && IsExclusiveOption(oi)) _c2ExclusiveIdx.Add(i);
                }
                if (_c2ExclusiveIdx.Count > 0)
                {
                    var sb = new System.Text.StringBuilder();
                    foreach (var x in _c2ExclusiveIdx) { if (sb.Length > 0) sb.Append(','); sb.Append(x); }
                    _log.LogInfo("[OI][c2][mutex] 本页否决型选项下标=[" + sb + "]"
                        + "（判据：Instruction 既不扣预算也不改地区经济）⇒ 与其它选项互斥");
                }
                _c2Sel.Reset(legal, optCount, lim);
                
                
                
                
                {
                    var ex = new List<int>(_c2ExclusiveIdx.Count);
                    foreach (var x in _c2ExclusiveIdx) ex.Add(x);
                    _c2Sel.SetExclusive(ex);
                }
                _c2Active = true;
                _c2ConfirmOption = null;
                _c2ConfirmIndex = -1;
                _c2Families.Add(family);

                if (sameDecision && carry.Count > 0)
                {
                    int dropped;
                    int kept = _c2Sel.Restore(carry, out dropped);
                    int undoKept = 0, ledgerBack = 0, numBack = 0;
                    for (int i = 0; i < carry.Count; i++)
                    {
                        if (!_c2Sel.Contains(carry[i])) continue;
                        
                        _c2Sel.NoteCost(carry[i], carryCost[i]);
                        ledgerBack++;
                        
                        
                        if (!carryCharged[i]) _c2Sel.NoteCharged(carry[i], false);
                        if (carryNum[i] != null && carryNum[i].Count > 0)
                        {
                            _c2Sel.NoteNumDeltas(carry[i], carryNum[i]);
                            numBack++;
                        }
                        if (carryUndo[i].Length == 0) continue;
                        _c2Sel.NoteUndo(carry[i], carryUndo[i]);
                        undoKept++;
                    }
                    _log.LogWarning("[OI][c2][sync] 同一决策重进（name=" + Short(name) + "）⇒ 保留已落账的 " + kept
                        + " 项" + (dropped > 0 ? "、丢弃 " + dropped + " 项（不在本页合法下标内）" : "")
                        + "｜撤回指令带过来 " + undoKept + " 条（可取消）"
                        + "｜★【CTP.8】代价账带回来 " + ledgerBack + " 条 · 实测数值账带回来 " + numBack + " 条"
                        + "（重进后「代价未落地不许确认」与「撤回按实测」都不失效）"
                        + "｜★ 这些项再点 = **取消**（2.17.4 起；配置 [C2] Deselect=false 则回到幂等 dup）"
                        + "，**不会重跑 Instruction**（不二次扣款）");
                }
                else if (sameDecision)
                {
                    _log.LogInfo("[OI][c2][sync] 同一决策重进（name=" + Short(name) + "）⇒ 已选账本为空，按新页重建");
                }


                
                
                
                {
                    int projectCount = 0;
                    for (int i = 0; i < _c2Sel.LegalCount; i++)
                    {
                        if (!_c2ExclusiveIdx.Contains(_c2Sel.Legal[i])) projectCount++;
                    }
                    if (projectCount <= 1)
                    {
                        _c2Active = false;
                        _log.LogInfo("[OI][c2][skip] 本页可叠加的项目型选项只有 " + projectCount
                            + " 个（合法下标=" + _c2Sel.LegalText() + "｜否决型=" + _c2ExclusiveIdx.Count
                            + "）⇒ 多选无意义 ⇒ **本页按原版单选**（不追加确认项、不改行为）");
                        return;
                    }
                }

                
                object sample = optCount > 0 ? IndexN(opts, 0) : null;
                if (sample == null)
                {
                    _c2Active = false;
                    _log.LogError("[OI][c2][setup] ✘✘ name=" + Short(name) + " 的 Options 里没有可克隆的选项"
                        + " ⇒ 造不出「确认」项 ⇒ 本页退回单选（不改行为）");
                    return;
                }
                object confirm = null;
                try { confirm = Activator.CreateInstance(sample.GetType()); }
                catch (Exception e)
                {
                    _c2Active = false;
                    _log.LogError("[OI][c2][setup] ✘✘ 合成 DecisionOption 失败（无参构造）：" + e.GetType().Name
                        + " ⇒ 本页退回单选");
                    return;
                }
                string wantText = _c2Sel.ConfirmText(EconomyConfig.C2ConfirmTextValue);
                Reflect.SetPropOrField(confirm, "Text", wantText);
                Reflect.SetPropOrField(confirm, "Condition", "");
                Reflect.SetPropOrField(confirm, "Instruction", "");

                
                string rbText = Convert.ToString(Reflect.Prop(confirm, "Text"));
                string rbCond = Convert.ToString(Reflect.Prop(confirm, "Condition"));
                string rbInstr = Convert.ToString(Reflect.Prop(confirm, "Instruction"));
                if (rbText != wantText || !string.IsNullOrEmpty(rbCond) || !string.IsNullOrEmpty(rbInstr))
                {
                    _c2Active = false;
                    _log.LogError("[OI][c2][setup] ✘✘ B4 合成选项回读不符：Text=\"" + Short(rbText) + "\"（期望 \"" + Short(wantText)
                        + "\"）Condition=\"" + Short(rbCond) + "\" Instruction=\"" + Short(rbInstr) + "\" ⇒ 本页退回单选");
                    return;
                }

                
                var mk = FindCreateOptionButton(__instance);
                if (mk == null)
                {
                    _c2Active = false;
                    _log.LogError("[OI][c2][setup] ✘✘ B2 CreateDecisionOptionButton 取不到（DecisionPanel 上未找到 2 参方法）"
                        + " ⇒ 无法追加确认项 ⇒ 本页退回单选");
                    return;
                }
                int before = ListCount(Reflect.Prop(__instance, "instantiatedDecisionOptionButtons"));
                
                
                
                
                _c2ConfirmIndex = _c2Sel.LegalCount > 0 ? (_c2Sel.Legal[_c2Sel.LegalCount - 1] + 1) : 1;
                try { mk.Invoke(__instance, new object[] { confirm, _c2ConfirmIndex }); }
                catch (Exception e)
                {
                    _c2Active = false;
                    _log.LogError("[OI][c2][setup] ✘✘ CreateDecisionOptionButton 抛异常（" + e.GetType().Name
                        + "）⇒ 本页退回单选（**面板仍是原样，游戏不受影响**）");
                    return;
                }
                int after = ListCount(Reflect.Prop(__instance, "instantiatedDecisionOptionButtons"));
                _c2ConfirmOption = confirm;

                if (before >= 0 && after != before + 1)
                {
                    _c2Active = false;
                    _log.LogError("[OI][c2][setup] ✘✘ B3 追加后按钮数 " + before + " → " + after + "（期望 +1）"
                        + " ⇒ 确认项没建出来 ⇒ 本页退回单选");
                    return;
                }

                
                
                SyncButtonTexts(__instance, wantText);

                _log.LogInfo("[OI][c2][setup] ★ 多选模式已开：name=" + Short(name) + " 族=" + family
                    + " " + lim.Describe() + "（cfg min=" + C2Min + " max=" + C2Max
                    + "，本页可点=" + _c2Sel.LegalCount + " 合法下标=" + _c2Sel.LegalText() + "）"
                    + "｜确认项已追加：index=" + _c2ConfirmIndex + " 文本=\"" + Short(wantText) + "\""
                    + "｜B3 回读：按钮 " + before + " → " + after + " ✓");
                _log.LogInfo("[OI][c2][setup] 选择账本：" + _c2Sel.Describe() + "（★ 每点一项会打一行 [OI][c2][pick] ✓）");
                _log.LogInfo("[OI][c2][setup] 预算闸：下限=" + EconomyConfig.C2BudgetFloorValue
                    + " 预算读数通道=" + C2BudgetRule.BudgetVar + "（当前读数=" + BudgetText(C2ReadBudgetVar())
                    + "）｜★ 成本从每个选项自己的 Instruction 解析，不写死");
            }
            catch (Exception e)
            {
                _c2Active = false;
                _log.LogError("[OI][c2][setup] ✘✘ 异常（已吞，本页退回单选）：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        








        private static bool Pre_C2DecisionFinish(object __instance, object __0)
        {
            try
            {
                if (_c2OnFinishLines < 20)
                {
                    _c2OnFinishLines++;
                    _log.LogInfo("[OI][c2][onfinish] ★ OnFinish 被调用了（自证行 " + _c2OnFinishLines + "）：选项=\""
                        + Short(Convert.ToString(Reflect.Prop(__0, "Text"))) + "\""
                        + "｜若出现这行，说明旧钩点并非死代码，请回报");
                }
            }
            catch { }
            return true;   
        }

        







        private static bool RunUndoInstruction(int idx, string inverse, string forward)
        {
            var plan = C2UndoRule.Plan(inverse);

            
            
            
            
            
            
            var numNames = new List<string>();
            var numExpect = new List<int>();
            var numBefore = new List<int?>();
            for (int i = 0; i < plan.Stmts.Count; i++)
            {
                var s0 = plan.Stmts[i];
                if (s0.Op != '+' && s0.Op != '-') continue;
                if (string.Equals(s0.Name, C2BudgetRule.BudgetVar, StringComparison.OrdinalIgnoreCase)) continue;
                int v0;
                if (!int.TryParse(s0.Value, out v0)) continue;
                int declaredInv = s0.Op == '+' ? v0 : -v0;      
                
                
                int wantInv = _c2Sel.ExpectedInverseDelta(idx, s0.Name, declaredInv);
                numNames.Add(s0.Name);
                numExpect.Add(wantInv);
                numBefore.Add(C2ReadIntScalar(s0.Name));
                if (wantInv != declaredInv)
                    _log.LogInfo("[OI][c2][unpick][num] " + s0.Name + "：声明反向 " + declaredInv
                        + " ⇒ 按**选中时实测**改判为 " + wantInv + "（选中时实测 "
                        + (_c2Sel.MeasuredDeltaOf(idx, s0.Name) ?? 0) + "）");
            }

            
            bool ranOk = true;
            if (!string.IsNullOrEmpty(inverse))
            {
                ranOk = RunWholeInstruction(inverse);
                if (!ranOk)
                    _log.LogError("[OI][c2][unpick] ✘✘ 第 " + idx + " 项的撤回指令**执行未生效**"
                        + "（回读不符；明细看同一行的 [OI][c2][verify]）：" + Short(inverse));
            }

            
            int numKnown = 0, numMiss = 0;
            {
                var sbNum = new StringBuilder();
                for (int i = 0; i < numNames.Count; i++)
                {
                    int? before = numBefore[i];
                    int? after = C2ReadIntScalar(numNames[i]);
                    if (before == null || after == null) continue;      
                    numKnown++;
                    int actual = after.Value - before.Value;
                    bool ok = actual == numExpect[i];
                    if (!ok) numMiss++;
                    sbNum.Append(' ').Append(numNames[i]).Append(' ').Append(before.Value)
                         .Append("→").Append(after.Value).Append("（实测 ")
                         .Append(actual >= 0 ? "+" : "").Append(actual)
                         .Append("，期望 ").Append(numExpect[i] >= 0 ? "+" : "").Append(numExpect[i])
                         .Append("）").Append(ok ? " ✓" : " ✘");
                }
                if (numKnown > 0)
                {
                    string line = "[OI][c2][unpick][verify] 数值回读：" + (numKnown - numMiss) + "/" + numKnown
                        + " 符合反向净变化" + sbNum;
                    if (numMiss == 0) _log.LogInfo(line);
                    else _log.LogError(line + " ⇒ 撤回没按预期落地（可能被钳制，或有别处改了同一个变量）");
                }
            }

            
            int known = 0, hit = 0, miss = 0;
            var sb = new StringBuilder();
            for (int i = 0; i < plan.Stmts.Count; i++)
            {
                var st = plan.Stmts[i];
                if (st.Op != '=' || string.IsNullOrEmpty(st.Value)) continue;   
                bool want = string.Equals(st.Value, "true", StringComparison.OrdinalIgnoreCase);
                bool? got = C2VarIsTrue(st.Name);
                if (got == null) continue;                                     
                known++;
                bool ok = got.Value == want;
                if (ok) hit++; else miss++;
                sb.Append(" Variable[\"").Append(st.Name).Append("\"]=")
                  .Append(got.Value ? "True" : "False").Append(ok ? " ✓" : " ✘");
            }
            if (known > 0)
            {
                string line = "[OI][c2][unpick][verify] 撤回后旗标回读：" + hit + "/" + known + " 回到期望值" + sb;
                if (miss == 0) _log.LogInfo(line);
                else _log.LogError(line + " ⇒ 撤回没落地（旗标还是旧值）");
            }
            
            
            
            
            
            
            
            
            
            
            bool undoTe = C2UndoCore.Effective(ranOk, known, miss, numKnown, numMiss);
            if (undoTe) return true;

            bool compensated = false;
            if (C2UndoCore.MustCompensate(ranOk, known, miss, numKnown, numMiss)
                && !string.IsNullOrEmpty(forward))
            {
                int bBefore = C2ReadBudgetVar();
                bool rf = RunWholeInstruction(forward);
                int bAfter = C2ReadBudgetVar();
                
                
                
                
                
                
                C2BudgetCost fcost = C2BudgetRule.Parse(forward);
                bool budgetApplies = fcost.Found && fcost.Delta != 0;
                bool budgetOk = !budgetApplies
                    || bBefore == int.MinValue || bAfter == int.MinValue || bAfter < bBefore;
                compensated = rf && budgetOk;
                _log.LogError("[OI][c2][unpick][comp] 撤回未确证落地 ⇒ 已**重放正向指令**把「选中态」恢复回去"
                    + "（补偿=" + (compensated ? "成功 ✓" : "**未确证** ✘") + "）｜"
                    + (budgetApplies ? "" : "本选项不动预算 ⇒ **预算判据不适用**（只看旗标回读）｜")
                    + C2BudgetRule.BudgetVar + " " + BudgetText(bBefore) + " → " + BudgetText(bAfter)
                    + "｜正向指令=\"" + Short(forward) + "\"｜预期结果：取消作废 = 旗标/预算/数值/账本**全都没变**");
            }
            else
            {
                _log.LogError("[OI][c2][unpick][comp] ⚠ 撤回未确证落地，但**没有可重放的正向指令**"
                    + "（forward 为空）⇒ 无法补偿 ⇒ 账实可能不符，请回报！｜撤回=\"" + Short(inverse) + "\"");
            }
            return false;
        }

        




        private static int? C2ReadIntScalar(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name)) return null;

                
                
                
                
                int lua = int.MinValue;
                try { lua = ReadIntVar(name, C2NumScanLo, C2NumScanHi); } catch { }

                
                int? tbl = null;
                try
                {
                    string raw, kind, how;
                    if (ArticyVars.TryReadScalar(name, out raw, out kind, out how))
                    {
                        int v;
                        if (int.TryParse(raw, out v)) tbl = v;
                    }
                }
                catch { }

                if (lua != int.MinValue)
                {
                    if (tbl.HasValue && tbl.Value != lua)
                        _log.LogWarning("[OI][c2][num] ⚠ 两个读口**不一致** " + name
                            + "：Lua==" + lua + " · 活值表=" + tbl.Value
                            + " ⇒ **以 Lua 为准**（撤回/回读判据都用它）｜这就是 2.17.56 真机"
                            + "「0→0 期望 −1」那种假失败的形态");
                    return lua;
                }
                return tbl;
            }
            catch { return null; }
        }

        










        private const int C2NumScanLo = -40;
        private const int C2NumScanHi = 120;

        







        private static bool Pre_C2OptionClick(object __instance)
        {
            try
            {
                if (EconomyConfig.C2MultiSelect == null || !EconomyConfig.C2MultiSelectOn) return true;
                if (!_c2Active || _c2Panel == null || __instance == null) return true;

                
                
                
                
                
                {
                    object btnData = null;
                    try { btnData = Reflect.Prop(__instance, "currentDecisionData"); } catch { btnData = null; }
                    if (btnData != null && !string.IsNullOrEmpty(_c2PanelName))
                    {
                        string btnName = IdentifyDecisionName(btnData);
                        if (!string.IsNullOrEmpty(btnName)
                            && !string.Equals(btnName, _c2PanelName, StringComparison.Ordinal))
                            return true;   
                    }
                }

                
                object opt = Reflect.Prop(__instance, "currentDecisionOption");
                if (opt == null)
                {
                    
                    if (_c2ClickLines < C2ClickLineCap)
                    {
                        _c2ClickLines++;
                        object d0 = Reflect.Prop(__instance, "currentDecisionData");
                        _log.LogWarning("[OI][c2][click] ⚠ 进了 OnClick 钩子但读不到 currentDecisionOption"
                            + "（按钮=" + Short(__instance.GetType().Name)
                            + " 决策=" + Short(IdentifyDecisionName(d0))
                            + "）⇒ 放行原逻辑（按单选）");
                    }
                    return true;
                }

                
                int btnIndex = -1;
                try
                {
                    object iv = Reflect.Prop(__instance, "index");
                    if (iv != null) btnIndex = Convert.ToInt32(iv);
                }
                catch { }

                
                if (_c2ClickLines < C2ClickLineCap)
                {
                    _c2ClickLines++;
                    object d0 = Reflect.Prop(__instance, "currentDecisionData");
                    _log.LogInfo("[OI][c2][click] ★ 点击进入 OnClick 钩子：按钮=" + Short(__instance.GetType().Name)
                        + " 决策=" + Short(IdentifyDecisionName(d0)) + " 按钮index=" + btnIndex
                        + " 选项文本=\"" + Short(Convert.ToString(Reflect.Prop(opt, "Text"))) + "\"");
                }

                
                
                
                bool isConfirm = (_c2ConfirmOption != null && ReferenceEquals(opt, _c2ConfirmOption))
                    || (_c2ConfirmOption != null && _c2ConfirmIndex >= 0 && btnIndex == _c2ConfirmIndex);
                if (isConfirm)
                {
                    string whyOk;
                    bool can = _c2Sel.CanConfirm(out whyOk);
                    if (!can)
                    {
                        _log.LogWarning("[OI][c2][confirm] ⚠ 还不能确认：" + whyOk + " ⇒ **面板不关**（继续选）");
                        return false;
                    }
                    _log.LogInfo("[OI][c2][confirm] ★ 确认（" + whyOk + "）⇒ 放行游戏自己的落账流程 ✓"
                        + "｜本页已选 [" + Join(_c2Sel.Picked) + "]"
                        + "｜★【2.17.59】对账：已扣 " + _c2Sel.ChargedCostTotal + "/" + _c2Sel.DeclaredCostTotal
                        + " 点（账实" + (_c2Sel.ChargedCostTotal == _c2Sel.DeclaredCostTotal ? "相符 ✓" : "不符 ✘")
                        + "）｜否决型并存=" + (_c2Sel.HasIllegalExclusiveMix ? "有 ✘" : "无 ✓")
                        + "｜★ 确认项自己的 Instruction 是空串 ⇒ 扣款全在上面的点击里，所以这里必须对账");
                    _c2Active = false;
                    _c2ConfirmOption = null;
                    _c2Panel = null;
                    
                    
                    
                    
                    
                    _c2PanelName = "";
                    _c2Sel.Reset(0, new C2Limits { Min = 0, Max = 0 });
                    return true;
                }

                
                int idx = btnIndex >= 0 ? btnIndex : IndexOfOption(_c2Panel, opt);
                if (idx < 0)
                {
                    _log.LogError("[OI][c2][pick] ✘✘ 点了选项但定位不到下标（引用与文本都没匹配）"
                        + " ⇒ 放行原逻辑（这一下按单选处理）");
                    return true;
                }

                
                
                
                
                
                
                
                
                
                
                
                if (_c2Sel.Contains(idx))
                {
                    if (!EconomyConfig.C2DeselectOn)
                    {
                        _log.LogWarning("[OI][c2][pick] ⚠ 第 " + idx + " 项未选中：该项已选过（cfg [C2] Deselect=false ⇒"
                            + " 取消功能已关，回到 2.17.3 的幂等语义：不再执行它的指令）"
                            + " ⇒ 面板不关，已选不变（" + _c2Sel.Describe() + "）");
                        return false;
                    }

                    string whyU, inverse;
                    string can = _c2Sel.CanUnpick(idx, out whyU, out inverse);
                    if (can != "ok")
                    {
                        _log.LogWarning("[OI][c2][unpick] ⚠ 第 " + idx + " 项**不能取消**：" + whyU
                            + " ⇒ 面板不关，已选不变（" + _c2Sel.Describe() + "）");
                        return false;
                    }

                    
                    
                    
                    
                    if (!_c2Sel.ChargedOf(idx))
                    {
                        string whyRb2;
                        string rb2 = _c2Sel.TryRollback(idx, out whyRb2);
                        _log.LogWarning("[OI][c2][unpick] ⚠ 第 " + idx + " 项的代价从未落地 ⇒ **不跑撤回指令**"
                            + "（撤回会白送钱），只回滚账本（" + rb2 + "：" + whyRb2 + "）⇒ " + _c2Sel.Describe());
                        SyncButtonTexts(_c2Panel, _c2Sel.ConfirmText(EconomyConfig.C2ConfirmTextValue));
                        return false;
                    }

                    
                    string fwdInstr = ReadOptionInstruction(opt);
                    bool undoOk = RunUndoInstruction(idx, inverse, fwdInstr);

                    
                    if (!undoOk)
                    {
                        _log.LogError("[OI][c2][unpick] ✘✘ 第 " + idx + " 项的撤回**未生效** ⇒ 取消作废，"
                            + "已选保持不变（" + _c2Sel.Describe() + "）｜撤回指令=\"" + Short(inverse) + "\""
                            + "｜★ CTP.7：撤回失败已重放正向指令补偿（见上一行 [comp]）⇒ 世界态 = 取消前的选中态"
                            + "｜★ 这是「少扣钱/多退钱」那道门的兜底：宁可取消不了，也不许账实不符");
                        SyncButtonTexts(_c2Panel, _c2Sel.ConfirmText(EconomyConfig.C2ConfirmTextValue));
                        return false;
                    }

                    
                    string whyU2, inv2;
                    string ru = _c2Sel.TryUnpick(idx, out whyU2, out inv2);
                    if (ru != "ok")
                    {
                        _log.LogError("[OI][c2][unpick] ✘✘ 撤回已执行但改账本失败（" + ru + "：" + whyU2
                            + "）⇒ **账实不符，请回报**（副作用已撤回、勾还在）");
                        return false;
                    }

                    
                    string cancelText = _c2Sel.ConfirmText(EconomyConfig.C2ConfirmTextValue);
                    if (_c2ConfirmOption != null)
                    {
                        Reflect.SetPropOrField(_c2ConfirmOption, "Text", cancelText);
                        string rb = Convert.ToString(Reflect.Prop(_c2ConfirmOption, "Text"));
                        if (rb != cancelText)
                            _log.LogWarning("[OI][c2][unpick] ⚠ 确认项文案改写未生效（回读=\"" + Short(rb) + "\"）");
                    }
                    SyncButtonTexts(_c2Panel, cancelText);

                    _log.LogInfo("[OI][c2][unpick] ★ 已取消第 " + idx + " 项（" + _c2Sel.Describe() + "）"
                        + "｜撤回指令=\"" + Short(inverse) + "\"｜撤回执行+回读=生效=True ✓"
                        + "｜确认项=\"" + Short(cancelText) + "\"｜面板**不关**（可继续选）");
                    _c2Lines++;
                    return false;
                }

                
                bool pickExclusive = _c2ExclusiveIdx.Contains(idx);
                if (pickExclusive && _c2Sel.Picked.Count > 0)
                {
                    _log.LogWarning("[OI][c2][mutex] ⚠ 第 " + idx + " 项是「否决型」，与已选项 ["
                        + Join(_c2Sel.Picked) + "] 互斥 ⇒ 本次不选、面板不关");
                    
                    
                    
                    SyncButtonTexts(_c2Panel, L10n.T("⚠ 「不投资」与已选 ", "⚠ \"Don't invest\" conflicts with ")
                        + _c2Sel.Picked.Count
                        + L10n.T(" 项互斥：要改成不投资，请先**再点一次那些已选项**把它们取消",
                                 " selected option(s): to switch to Don't invest, click those selected options again to deselect them"));
                    return false;
                }
                if (!pickExclusive)
                {
                    for (int i = 0; i < _c2Sel.Picked.Count; i++)
                    {
                        if (!_c2ExclusiveIdx.Contains(_c2Sel.Picked[i])) continue;
                        _log.LogWarning("[OI][c2][mutex] ⚠ 已选了「否决型」第 " + _c2Sel.Picked[i]
                            + " 项 ⇒ 不能再选第 " + idx + " 项（★ 再点一次那个已选项即可取消它）⇒ 本次不选、面板不关");
                        SyncButtonTexts(_c2Panel, L10n.T("⚠ 已选了「不投资」⇒ 不能再选这一项；",
                                                           "⚠ \"Don't invest\" is already selected ⇒ you cannot pick this option; ")
                            + L10n.T("要改选，请先**再点一次「不投资」**把它取消",
                                     "to change your choice, click \"Don't invest\" again to deselect it"));
                        return false;
                    }
                }

                string why;
                
                
                
                
                
                
                if ((_c2Sel.Max <= 0 || _c2Sel.Count < _c2Sel.Max)
                    && !BudgetAllowsPick(idx, opt)) return false;

                
                
                string invFromToggle;
                bool nowPicked;
                string r = _c2Sel.TryToggle(idx, out why, out invFromToggle, out nowPicked);
                if (r != "pick" || !nowPicked)
                {
                    _log.LogWarning("[OI][c2][pick] ⚠ 第 " + idx + " 项未选中：" + why + " ⇒ 面板不关，已选不变（"
                        + _c2Sel.Describe() + "）");
                    return false;
                }

                
                
                
                string instr = ReadOptionInstruction(opt);
                bool ranOk = false;
                
                var pickNumDeltas = new Dictionary<string, int>(StringComparer.Ordinal);
                if (!string.IsNullOrEmpty(instr))
                {
                    ranOk = RunWholeInstruction(instr, pickNumDeltas);
                    
                    
                    
                    
                    _c2Sel.NoteNumDeltas(idx, pickNumDeltas);
                    if (!ranOk)
                        _log.LogError("[OI][c2][pick] ✘✘ 第 " + idx + " 项的 Instruction **执行未生效**（回读不符或通道失败；"
                            + "明细看同一行的 [OI][c2][verify]）：" + Short(instr));
                }
                else
                {
                    _log.LogWarning("[OI][c2][pick] ⚠ 第 " + idx + " 项的 Instruction 为空（没有要落账的东西）");
                }

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                var pickCost = C2BudgetRule.Parse(instr);
                _c2Sel.NoteCost(idx, pickCost.Found ? -pickCost.Delta : 0);
                bool chargeOk = string.IsNullOrEmpty(instr) || ranOk;
                _c2Sel.NoteCharged(idx, chargeOk);
                if (!chargeOk)
                {
                    string whyRb;
                    string rb = _c2Sel.TryRollback(idx, out whyRb);
                    string flagOnly = C2UndoRule.FlagOnlyInverse(instr);
                    bool flagCleaned = false;
                    if (flagOnly.Length > 0) flagCleaned = RunWholeInstruction(flagOnly);
                    _log.LogError("[OI][c2][rollback] ✘✘ 第 " + idx + " 项的代价**没有落地** ⇒ 回滚账本（" + rb
                        + "：" + whyRb + "）｜已清旗标=" + (flagOnly.Length == 0 ? "无需（该指令没有布尔语句）"
                            : (flagCleaned ? "true ✓" : "false ✘")) + "｜清旗指令=\"" + Short(flagOnly) + "\""
                        + "｜★ 现在已选=" + _c2Sel.Describe()
                        + "｜★ 这一下**不算你选了**（不扣钱就不许开工）；再点一次会重新尝试");
                    string rbText = L10n.T("⚠ 本项代价未落地，已自动撤销（", "⚠ This option's cost did not land; automatically reverted (")
                        + _c2Sel.ConfirmText(EconomyConfig.C2ConfirmTextValue) + L10n.T("）", ")");
                    SyncButtonTexts(_c2Panel, rbText);
                    _c2Lines++;
                    return false;      
                }

                
                
                
                
                
                
                
                
                var undoPlan = C2UndoRule.Plan(instr);
                if (undoPlan.Reversible)
                {
                    _c2Sel.NoteUndo(idx, undoPlan.InverseInstruction);
                    _log.LogInfo("[OI][c2][undo] 第 " + idx + " 项已登记撤回指令（" + undoPlan.Describe() + "）");
                }
                else
                {
                    _c2Sel.NoteUndo(idx, "");
                    _log.LogWarning("[OI][c2][undo] ⚠ 第 " + idx + " 项**不可取消**：" + undoPlan.Why
                        + " ⇒ 再点它不会取消（面板不关、已选不变）｜语句数=" + undoPlan.Count
                        + "｜原文=\"" + Short(instr) + "\"");
                }

                
                string newText = _c2Sel.ConfirmText(EconomyConfig.C2ConfirmTextValue);
                if (_c2ConfirmOption != null)
                {
                    Reflect.SetPropOrField(_c2ConfirmOption, "Text", newText);
                    string rb = Convert.ToString(Reflect.Prop(_c2ConfirmOption, "Text"));
                    if (rb != newText)
                        _log.LogWarning("[OI][c2][pick] ⚠ 确认项文案改写未生效（回读=\"" + Short(rb) + "\"）");
                }

                
                
                SyncButtonTexts(_c2Panel, newText);

                _log.LogInfo("[OI][c2][pick] ★ 已选第 " + idx + " 项（" + _c2Sel.Describe() + "）"
                    + " ｜ 指令执行+回读=" + (string.IsNullOrEmpty(instr) ? "空" : (ranOk ? "生效=True ✓" : "生效=False ✘"))
                    + " ｜ 面板**不关**（多选模式）｜ 确认项=\"" + Short(newText) + "\""
                    + " ｜ 可取消=" + (undoPlan.Reversible
                        ? "true ✓（再点一次 = 撤回到点之前）"
                        : "false ✘（再点不会取消：撤回不了）"));
                _c2Lines++;
                return false;   
            }
            catch (Exception e)
            {
                _log.LogError("[OI][c2][pick] ✘✘ 异常（放行原逻辑，按单选处理）：" + e.GetType().Name + " — " + Short(e.Message));
                return true;
            }
        }

        
        
        
        private static int InstallC2LegacyFamily(Harmony harmony, Assembly asm, ref int miss)
        {
            try
            {
                
                
                
                int hit = 0;
                hit += C2Patch(harmony, asm, "TemplatePagedDecisionsPage", "SetupMultipleChoicePage", 1, ref miss, "主挂点");
                hit += C2Patch(harmony, asm, "TemplatePagedDecisionsPage", "Setup", 1, ref miss, "备挂点（更早）");
                hit += C2Patch(harmony, asm, "PagedDecisionPanel", "CreatePage", 1, ref miss, "备挂点（最早）");
                return hit;
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][c2][legacy] 安装异常（忽略）：" + e.GetType().Name);
                return 0;
            }
        }

        private static int C2Patch(Harmony harmony, Assembly asm,
            string typeName, string methodName, int paramCount, ref int miss, string tag)
        {
            try
            {
                var t = Reflect.FindType(asm, typeName);
                if (t == null) { _log.LogError("[OI][c2][legacy] ✘✘ **未挂上**" + tag + "：找不到类型 " + typeName); return 0; }
                int n = 0;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != methodName) continue;
                    if (m.GetParameters().Length != paramCount) continue;
                    try
                    {
                        
                        BusPost(harmony, BusOwnerC2, m, BusPrioC2AfterProbe,
                            ctx => Post_C2PageWrite(BusArg(ctx, 0)));
                        n++;
                        _log.LogInfo("[OI][c2][legacy] 已挂 Postfix：" + tag + " ⇒ " + typeName + "." + methodName
                            + "(" + paramCount + " 参数)");
                    }
                    catch (Exception e)
                    {
                        _log.LogError("[OI][c2][legacy] ✘✘ 挂载失败（跳过）：" + typeName + "." + methodName + " — " + e.Message);
                    }
                }
                if (n == 0) _log.LogError("[OI][c2][legacy] ✘✘ **未挂上**" + tag + "：" + typeName + "." + methodName
                    + "(" + paramCount + ") 不存在或签名不同");
                return n;
            }
            catch (Exception e) { _log.LogError("[OI][c2][legacy] ✘✘ 挂点异常：" + tag + " — " + e.Message); return 0; }
        }

        private static int C2Min
        {
            get { return EconomyConfig.C2MinChoices != null ? EconomyConfig.C2MinChoices.Value : 1; }
        }
        private static int C2Max
        {
            get { return EconomyConfig.C2MaxChoices != null ? EconomyConfig.C2MaxChoices.Value : 9; }
        }

        
        private static void Post_C2PageWrite(object __0)
        {
            try
            {
                if (EconomyConfig.C2MultiSelect == null || !EconomyConfig.C2MultiSelectOn) return;
                var page = __0;                       
                if (page == null) return;
                if (_c2Lines >= C2LineCap) return;

                string id = Identify(page);            
                string family;
                if (!C2Scope.Match(id, CfgPrefixes(), out family))
                {
                    
                    _log.LogInfo("[OI][c2][legacy][skip] page=" + Short(id) + " 不在目标族内（配置的前缀都不匹配）⇒ 保持原样 ✓");
                    return;
                }

                var props = Reflect.Prop(page, "MultipleChoicePageProperties");
                if (props == null)
                {
                    _log.LogInfo("[OI][c2][legacy][skip] page=" + Short(id) + " 族=" + family
                        + " ⇒ 该页**没有** MultipleChoicePageProperties（可能不是多选页 ✗）");
                    return;
                }

                object oldMin = Reflect.Prop(props, "MinimumChoiceCount");
                object oldMax = Reflect.Prop(props, "MaximumChoiceCount");
                int newMin = C2Min, newMax = C2Max;
                string key = id + "|" + newMin + "|" + newMax;
                if (_c2Done.Contains(key)) return;     

                bool w1 = Reflect.SetPropOrField(props, "MinimumChoiceCount", newMin);
                bool w2 = Reflect.SetPropOrField(props, "MaximumChoiceCount", newMax);
                _c2Done.Add(key);
                _c2Lines++;

                object chkMin = Reflect.Prop(props, "MinimumChoiceCount");
                object chkMax = Reflect.Prop(props, "MaximumChoiceCount");
                _log.LogInfo("[OI][c2][legacy][hit] page=" + Short(id) + " 族=" + family
                    + " 旧=(min=" + S(oldMin) + ",max=" + S(oldMax) + ")"
                    + " 写=(min=" + newMin + ",max=" + newMax + ") 写入=" + (w1 && w2 ? "ok" : ("部分失败 min:" + w1 + " max:" + w2))
                    + " **回读=(min=" + S(chkMin) + ",max=" + S(chkMax) + ")**");
            }
            catch { }   
        }

        
        
        
        private static string CfgPrefixes()
        {
            try
            {
                string s = EconomyConfig.C2Prefixes == null ? "" : (EconomyConfig.C2Prefixes.Value ?? "");
                
                
                
                
                const string need = "Turn06_Decision_RegionalInvestment";
                if (s.IndexOf(need, StringComparison.Ordinal) < 0)
                    s = s.Length == 0 ? need : (s + "|" + need);
                return s;
            }
            catch { return ""; }
        }

        
        private static string Identify(object page)
        {
            try
            {
                var v = Reflect.Prop(page, "NameInDatabase") ?? Reflect.Prop(page, "nameInDatabase")
                     ?? Reflect.Prop(page, "Path") ?? Reflect.Prop(page, "Id");
                return v == null ? "" : v.ToString();
            }
            catch { return ""; }
        }

        
        private static string IdentifyDecisionName(object data)
        {
            try
            {
                var v = Reflect.Prop(data, "NameInDatabase") ?? Reflect.Prop(data, "Path") ?? Reflect.Prop(data, "Id");
                return v == null ? "" : v.ToString();
            }
            catch { return ""; }
        }

        
        private static MethodInfo FindCreateOptionButton(object panel)
        {
            try
            {
                foreach (var m in panel.GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m.Name != "CreateDecisionOptionButton") continue;
                    if (m.GetParameters().Length == 2) return m;
                }
            }
            catch { }
            return null;
        }

        
        private static string ReadOptionInstruction(object option)
        {
            try { return Convert.ToString(Reflect.Prop(option, "Instruction")) ?? ""; }
            catch { return ""; }
        }

        
        
        

        





        private static bool CollectLegalIndices(object btnList, int btnCount, int optCount, List<int> into)
        {
            try
            {
                if (into == null) return false;
                if (btnList == null || btnCount <= 0) return false;
                for (int i = 0; i < btnCount; i++)
                {
                    object b = IndexN(btnList, i);
                    if (b == null) return false;
                    object iv = Reflect.Prop(b, "index");
                    if (iv == null) return false;
                    int v;
                    try { v = Convert.ToInt32(iv); } catch { return false; }
                    if (v < 0) return false;
                    if (optCount > 0 && v >= optCount) return false;   
                    if (!into.Contains(v)) into.Add(v);
                }
                return into.Count > 0;
            }
            catch { return false; }
        }

        




        private static int C2ReadBudgetVar()
        {
            try
            {
                
                int v = ReadIntVar(C2BudgetRule.BudgetVar, 0, 24);
                if (v != int.MinValue) return v;
                
                return ReadIntVar(C2BudgetRule.BudgetVar, -40, 120);
            }
            catch { return int.MinValue; }
        }

        





        private static bool BudgetAllowsPick(int idx, object opt)
        {
            try
            {
                string label = Short(Convert.ToString(Reflect.Prop(opt, "Text")));
                var cost = C2BudgetRule.Parse(ReadOptionInstruction(opt));
                int floor = EconomyConfig.C2BudgetFloorValue;
                int budget = C2ReadBudgetVar();
                var v = C2BudgetGate.Decide(cost, budget, floor);

                string line = C2BudgetGate.LogLine(v, cost, label);
                string note = C2BudgetGate.WhyAllowNote(v, cost);
                if (note.Length > 0) line += " ｜ " + note;
                line += " ｜ 第 " + idx + " 项 · 决策=" + Short(_c2PanelName)
                    + " 已选=" + _c2Sel.Count + "/" + _c2Sel.Max;

                if (!v.Allow)
                {
                    
                    _log.LogWarning(line + " ⇒ **本次不选、面板不关**（预算不够再投一个；"
                        + "可以先确认已选的，或改选成本更低的 —— ★【2.17.4】也可以**再点一次已选项把它取消**"
                        + "（会把它扣的预算退回来））");
                    
                    
                    SyncButtonTexts(_c2Panel, L10n.T("⚠ 预算不足：本项需 ", "⚠ Insufficient budget: this option costs ") + v.Cost
                        + L10n.T("，当前 ", ", current ") + v.Budget
                        + L10n.T("（选后 ", " (after pick ") + v.After
                        + L10n.T(" < 下限 ", " < floor ") + v.Floor + L10n.T("）", ")"));
                    return false;
                }
                if (_c2BudgetLines < C2BudgetLineCap)
                {
                    _c2BudgetLines++;
                    _log.LogInfo(line);
                }
                else if (_c2BudgetLines == C2BudgetLineCap)
                {
                    _c2BudgetLines++;
                    _log.LogInfo("[OI][c2][budget] 「允许」行已达上限 " + C2BudgetLineCap
                        + " 行，后续不再打印（**拒绝行仍然打印**；需要全量请提高上限）");
                }
                return true;
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][c2][budget] ⚠ 闸内异常（" + e.GetType().Name + "）⇒ 放行"
                    + "（★ 绝不让闸的故障变成玩家选不了）");
                return true;
            }
        }

        




        private static System.Reflection.MethodInfo LuaRunMethod()
        {
            if (_c2LuaRun != null) return _c2LuaRun;
            try
            {
                if (_runInstant == null) return null;
                var t = _runInstant.DeclaringType;
                if (t == null) return null;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                {
                    if (m == null || m.Name != "Run") continue;
                    var ps = m.GetParameters();
                    if (ps.Length == 1 && ps[0].ParameterType == typeof(string)) { _c2LuaRun = m; break; }
                }
            }
            catch { }
            return _c2LuaRun;
        }

        





















        private static bool RunWholeInstruction(string instruction)
        {
            return RunWholeInstruction(instruction, null);
        }

        
        private static bool RunWholeInstruction(string instruction, Dictionary<string, int> numDeltas)
        {
            if (string.IsNullOrEmpty(instruction)) return true;

            
            
            var cost = C2BudgetRule.Parse(instruction);
            int expect = cost.Delta;

            
            
            
            
            
            
            
            
            int need = 0, declared = 0, patched = 0;
            
            
            PillarInvestment.EnsureDeclaredForRun(instruction, out need, out declared, out patched);

            
            
            
            var ownFlags = OwnFlagTargets(instruction);
            _log.LogInfo("[OI][c2][prep] 声明表（**只认活表** _variableNames）：本条指令+自有旗标共需名字=" + need
                + " 引擎侧在表=" + declared + "/" + need + " 本次补登记=" + patched
                + "｜本条指令涉及自有旗标=" + ownFlags.Count
                + "（★ 2026-12-15：读档会把 `LuaEngine` 的两张表**换成新对象**，所以这里每次都重新问、缺了就补）");

            
            
            
            
            
            
            
            
            
            var early = PillarInvestment.EarlyOutTriggers(instruction);
            string converted = C2ConvertExpression(instruction);
            int ownMapped = 0;
            for (int i = 0; i < ownFlags.Count; i++)
                
                
                if (converted != null
                    && converted.IndexOf("\"" + ownFlags[i] + "\"", StringComparison.Ordinal) >= 0)
                    ownMapped++;
            
            
            
            bool bareLeft = converted != null && HasBareNameToken(converted);
            
            
            
            
            bool sugarLeft = converted != null
                ? HasCompoundSugar(converted)
                : (early.Count > 0 && HasCompoundSugar(instruction));

            if (converted == null)
                _log.LogWarning("[OI][c2][conv] ⚠ 拿不到 LuaConverter.ConvertExpression（反射失败）⇒ 判据降级为"
                    + "静态形态判据：早退触发="
                    + (early.Count == 0 ? "无 ✓" : string.Join(", ", early.ToArray()) + " ✘"));
            else
                _log.LogInfo("[OI][c2][conv] 早退触发="
                    + (early.Count == 0 ? "无 ✓" : string.Join(", ", early.ToArray()) + " ✘")
                    + " 自有旗标已换算=" + ownMapped + "/" + ownFlags.Count
                    + " 换算后引号外裸名=" + (bareLeft ? "有 ✘" : "无 ✓")
                    + " 换算结果的复合赋值糖=" + (sugarLeft ? "有 ✘" : "无 ✓")
                    + "｜换算后=" + Short(converted));

            
            
            
            
            
            
            
            
            
            bool isOurOwn = ownFlags.Count > 0;
            if (sugarLeft && isOurOwn)
            {
                _log.LogError("[OI][c2][pick] ✘✘ **拒绝执行**：换算结果里仍有复合赋值糖（`+=`/`-=`）"
                    + " ⇒ 目标 Lua（5.1）解析失败，执行只会「零生效且无日志」。"
                    + "｜早退触发=[" + string.Join(", ", early.ToArray()) + "]"
                    + "｜原文=" + Short(instruction) + "｜换算后=" + Short(converted));
                return false;
            }
            if (sugarLeft && !isOurOwn)
                _log.LogWarning("[OI][c2][conv] ⚠ 这条**原版**指令的换算结果里仍有复合赋值糖"
                    + "（可能与我们的形态判据无关）⇒ 按原样放行，不改原版行为｜语句=" + Short(instruction));
            if (converted != null && ownFlags.Count > 0 && bareLeft)
            {
                _log.LogError("[OI][c2][pick] ✘✘ **拒绝执行**：换算后仍有**引号外裸名**"
                    + "（自有旗标已换算=" + ownMapped + "/" + ownFlags.Count + "）"
                    + " ⇒ 名字不在 LuaConverter 声明表里（[OI][c2][prep] 已声明=" + declared + "/" + need + "）"
                    + " ⇒ 那句会被原样输出、运行期 index nil ⇒ 后面语句全不执行。｜旗标=["
                    + string.Join(", ", ownFlags.ToArray()) + "]｜换算后=" + Short(converted));
                return false;
            }

            int before = expect != 0 ? C2ReadBudgetVar() : int.MinValue;

            
            
            
            
            
            
            
            var numNames = new List<string>();
            var numDeclared = new List<int>();
            var numBefore = new List<int?>();
            {
                var fwdPlan = C2UndoRule.Plan(instruction);
                for (int i = 0; i < fwdPlan.Stmts.Count; i++)
                {
                    var s0 = fwdPlan.Stmts[i];
                    if (s0.Op != '+' && s0.Op != '-') continue;
                    if (string.Equals(s0.Name, C2BudgetRule.BudgetVar, StringComparison.OrdinalIgnoreCase)) continue;
                    int v0;
                    if (!int.TryParse(s0.Value, out v0)) continue;
                    numNames.Add(s0.Name);
                    numDeclared.Add(s0.Op == '+' ? v0 : -v0);
                    numBefore.Add(C2ReadIntScalar(s0.Name));
                }
            }

            
            
            
            bool invoked = false;
            var m = LuaRunMethod();
            if (m != null)
            {
                try { m.Invoke(null, new object[] { instruction }); invoked = true; }
                catch (Exception e)
                {
                    _log.LogWarning("[OI][c2][pick] ⚠ ArticyLuaHelper.Run(整串) 抛异常："
                        + e.GetType().Name + " — " + Short(e.Message));
                }
            }
            if (!invoked)
            {
                
                
                
                int probeBefore = C2ReadBudgetVar();
                bool flagFree = true;
                for (int i = 0; i < ownFlags.Count; i++)
                    if (C2VarIsTrue(ownFlags[i]) == true) flagFree = false;
                bool nothingHappened = probeBefore != int.MinValue && flagFree
                    && (expect == 0 || before == int.MinValue || probeBefore == before);
                if (!nothingHappened)
                {
                    _log.LogError("[OI][c2][verify] 生效=False（`Run` 抛异常，但**已有副作用可能落地** ⇒ "
                        + "不做分段重跑，避免双扣）｜" + C2BudgetRule.BudgetVar + "=" + BudgetText(probeBefore)
                        + "｜语句=" + Short(instruction));
                    return false;
                }
                bool ok = true;
                var parts = instruction.Split(';');
                for (int i = 0; i < parts.Length; i++)
                {
                    string one = parts[i] == null ? "" : parts[i].Trim();
                    if (one.Length == 0) continue;
                    if (!RunInstant(one + ";")) ok = false;
                }
                if (!ok)
                {
                    _log.LogWarning("[OI][c2][verify] 生效=False（执行通道本身失败：Run 与 RunInstant 都没成）");
                    return false;
                }
            }

            
            
            
            
            
            
            {
                var sbNum = new StringBuilder();
                int known = 0, miss = 0;
                for (int i = 0; i < numNames.Count; i++)
                {
                    int? b0 = numBefore[i];
                    int? a0 = C2ReadIntScalar(numNames[i]);
                    if (b0 == null || a0 == null) continue;      
                    known++;
                    int numAct = a0.Value - b0.Value;
                    bool okDecl = numAct == numDeclared[i];
                    if (!okDecl) miss++;
                    if (numDeltas != null) numDeltas[numNames[i]] = numAct;
                    sbNum.Append(' ').Append(numNames[i]).Append(' ').Append(b0.Value)
                         .Append("→").Append(a0.Value).Append("（实测 ")
                         .Append(numAct >= 0 ? "+" : "").Append(numAct)
                         .Append("，声明 ").Append(numDeclared[i] >= 0 ? "+" : "").Append(numDeclared[i])
                         .Append("）").Append(okDecl ? " ✓" : " ⚠");
                }
                if (known > 0)
                {
                    string pickNumLine = "[OI][c2][pick][num] 数值回读：" + (known - miss) + "/" + known
                        + " 与声明一致" + sbNum;
                    if (miss == 0) _log.LogInfo(pickNumLine);
                    else
                    {
                        _log.LogWarning(pickNumLine + " ⇒ 有数值语句**没按声明落地**（选中时它就没生效）"
                            + "｜不判失败：撤回的期望按**实测**算（C2UndoCore.ExpectedInverseDelta）"
                            + "｜本条是 2.17.56 真机「0→0 期望 −1」那类形态的判据行");
                    }
                }
            }

            
            
            
            
            
            
            
            
            
            
            
            
            int repaired = 0;
            for (int i = 0; i < ownFlags.Count; i++)
            {
                if (C2VarIsTrue(ownFlags[i]) != false) continue;      
                if (WriteOwnFlagFullTable(ownFlags[i])) repaired++;
            }
            if (repaired > 0)
                _log.LogWarning("[OI][c2][verify] ⚠ 指令里的旗标行没落地 ⇒ 已用**全表形式**补写 " + repaired
                    + " 个：[" + string.Join(", ", ownFlags.ToArray()) + "]"
                    + "｜这是兜底不是正常路径：正常路径是 [OI][c2][prep] 把名字放进 LuaEngine 的声明表，"
                    + "裸名被 ConvertStatement 换算成 Variable[\"名\"]（4.0.0 IL 0x33EE77A/0x33EE792）。"
                    + "**看到这行请把同次的 [OI][vars] 那几行一起报上来**");

            int flagTrue = 0, flagKnown = 0;
            for (int i = 0; i < ownFlags.Count; i++)
            {
                bool? v = C2VarIsTrue(ownFlags[i]);
                if (v == null) continue;           
                flagKnown++;
                if (v.Value) flagTrue++;
            }
            if (ownFlags.Count > 0 && flagKnown > 0)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < ownFlags.Count; i++)
                {
                    bool? v = C2VarIsTrue(ownFlags[i]);
                    sb.Append(" Variable[\"").Append(ownFlags[i]).Append("\"]=")
                      .Append(v == null ? "未知" : (v.Value ? "True ✓" : "False ✘"));
                }
                string fl = "[OI][c2][verify] 旗标回读：" + flagTrue + "/" + flagKnown + " 为 True" + sb;
                if (flagTrue == flagKnown) _log.LogInfo(fl + "（政策条目应出现在 Currently Active）");
                else _log.LogError(fl + " ⇒ 旗标没写进去（政策条目不会亮）｜语句=" + Short(instruction));
            }
            bool flagsOk = flagKnown == 0 || flagTrue == flagKnown;

            if (expect == 0)
            {
                if (ownFlags.Count > 0 && flagKnown > 0)
                {
                    _log.LogInfo("[OI][c2][verify] 生效=" + (flagsOk ? "True ✓" : "False ✘")
                        + "（本项不动 " + C2BudgetRule.BudgetVar + "，判据 = 自有旗标回读）");
                    return flagsOk;
                }
                _log.LogInfo("[OI][c2][verify] 生效=n/a（本项指令不动 " + C2BudgetRule.BudgetVar
                    + "、也没有自有旗标 ⇒ 没有可回读的判据，不冒充成功）｜语句=" + Short(instruction));
                return true;
            }
            int after = C2ReadBudgetVar();
            if (before == int.MinValue || after == int.MinValue)
            {
                _log.LogWarning("[OI][c2][verify] 生效=未知（" + C2BudgetRule.BudgetVar + " 读不到："
                    + (before == int.MinValue ? "执行前" : "执行后") + "探测失效）⇒ 不据此判失败");
                return true;
            }
            int actual = after - before;
            bool verified = actual == expect && flagsOk;
            string line = "[OI][c2][verify] 执行回读：" + C2BudgetRule.BudgetVar + " " + before + " → " + after
                + "（实测 " + (actual >= 0 ? "+" : "") + actual + "，期望 " + (expect >= 0 ? "+" : "") + expect + "）"
                + (ownFlags.Count > 0 && flagKnown > 0 ? " ＋旗标 " + flagTrue + "/" + flagKnown : "")
                + " ⇒ 生效=" + (verified ? "True ✓" : "False ✘");
            if (verified) _log.LogInfo(line);
            else
                _log.LogError(line + " ｜判据口径（第三轮）：整串必须**形态同质** —— 含 `Variable[` 会让"
                    + " ConvertExpression 整串早退（裸名不换算、`-=` 糖不展开）⇒ Lua 解析失败 ⇒ 零生效。"
                    + "看同次的 [OI][c2][conv] 一行即可定位。｜语句=" + Short(instruction));
            return verified;
        }

        








        private static bool WriteOwnFlagFullTable(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name)) return false;
                if (!OiLua.RunInstant("Variable[\"" + name + "\"] = true; "))
                {
                    _log.LogWarning("[OI][c2][verify] ⚠ 兜底补写的 RunInstant 通道失败：" + name);
                    return false;
                }
                bool? now = C2VarIsTrue(name);
                if (now == true) return true;
                _log.LogWarning("[OI][c2][verify] ⚠ 兜底补写已调用但回读仍是 "
                    + (now == null ? "未知" : now.Value.ToString()) + "：变量名=" + name
                    + "（⇒ 这个名字在游戏变量库里根本不存在，先看 [OI][vars] 的登记行）");
                return false;
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][c2][verify] ⚠ 兜底补写异常 " + e.GetType().Name + "：" + name);
                return false;
            }
        }

        private static List<string> OwnFlagTargets(string instruction)
        {
            var back = new List<string>();
            try
            {
                var targets = PillarInvestment.StatementTargets(instruction);
                for (int i = 0; i < targets.Count; i++)
                {
                    var t = targets[i];
                    if (t.Name == null || !PillarInvestment.IsOwnFlag(t.Name)) continue;
                    
                    if (t.Raw != null && t.Raw.IndexOf("= true", StringComparison.Ordinal) >= 0
                        && back.IndexOf(t.Name) < 0) back.Add(t.Name);
                }
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][c2][conv] OwnFlagTargets 异常（忽略）：" + e.GetType().Name);
            }
            return back;
        }

        




        private static string C2ConvertExpression(string expression)
        {
            try
            {
                
                
                
                
                
                
                
                bool askedLive;
                string live = ArticyVars.ConvertExpressionFor(expression, out askedLive);
                if (askedLive) return live;

                if (_c2ConvertExpr == null)
                {
                    var t = ArticyVars.ResolveType("LuaConverter");
                    if (t == null) return null;
                    _c2ConvertExpr = t.GetMethod("ConvertExpression",
                        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                        null, new[] { typeof(string) }, null);
                    if (_c2ConvertExpr == null) return null;
                }
                return _c2ConvertExpr.Invoke(null, new object[] { expression }) as string;
            }
            catch (Exception e)
            {
                if (!_c2ConvWarned)
                {
                    _c2ConvWarned = true;
                    _log.LogWarning("[OI][c2][conv] ConvertExpression 调用异常（降级为静态判据）："
                        + e.GetType().Name + " — " + Short(e.Message));
                }
                return null;
            }
        }
        private static System.Reflection.MethodInfo _c2ConvertExpr;
        private static bool _c2ConvWarned;

        
        private static bool? C2VarIsTrue(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name)) return null;
                if (_isTrue == null) return null;
                
                
                
                object r; string why;
                if (!ArticyVars.TryInvokeLua("IsTrue", new object[] { name }, out r, out why)) return null;
                if (r is bool b) return b;
                return null;
            }
            catch { return null; }
        }

        





        private static bool HasBareNameToken(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            bool inStr = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"' && (i == 0 || s[i - 1] != '\\')) { inStr = !inStr; continue; }
                if (inStr) continue;
                if (string.CompareOrdinal(s, i, "BaseGame.", 0, 9) == 0 && i + 9 <= s.Length) return true;
                if (string.CompareOrdinal(s, i, "BaseGameSupport.", 0, 16) == 0 && i + 16 <= s.Length) return true;
            }
            return false;
        }

        





        private static bool HasCompoundSugar(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            bool inStr = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"' && (i == 0 || s[i - 1] != '\\')) { inStr = !inStr; continue; }
                if (inStr) continue;
                if (i + 1 >= s.Length) break;
                if ((c == '+' || c == '-' || c == '*' || c == '/') && s[i + 1] == '=') return true;
            }
            return false;
        }

        



        private static bool IsExclusiveOption(object option)
        {
            string ins = ReadOptionInstruction(option);
            if (string.IsNullOrEmpty(ins)) return false;
            return ins.IndexOf("GovernmentBudget", StringComparison.Ordinal) < 0
                && ins.IndexOf("Economy_", StringComparison.Ordinal) < 0;
        }

        









        private static string C2Localize(string text, string id)
        {
            try
            {
                if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(id)) return text;
                var t = Reflect.FindType(null, "StringExtensions");
                if (t == null) return text;
                var ms = t.GetMethods(BindingFlags.Public | BindingFlags.Static);
                for (int i = 0; i < ms.Length; i++)
                {
                    var m = ms[i];
                    if (!string.Equals(m.Name, "Localize", StringComparison.Ordinal)) continue;
                    var ps = m.GetParameters();
                    if (ps.Length < 2 || ps.Length > 3) continue;
                    if (ps[0].ParameterType != typeof(string)) continue;
                    object r = ps.Length == 2
                        ? m.Invoke(null, new object[] { text, id })
                        : m.Invoke(null, new object[] { text, id, null });
                    string s = Convert.ToString(r);
                    if (!string.IsNullOrEmpty(s)) return s;
                }
            }
            catch { }
            return text;
        }

        private static void SyncButtonTexts(object panel, string confirmText)
        {
            try
            {
                object list = Reflect.Prop(panel, "instantiatedDecisionOptionButtons");
                int n = Reflect.ListCount(list);
                if (n <= 0) return;
                for (int i = 0; i < n; i++)
                {
                    object btn = IndexN(list, i);
                    if (btn == null) continue;
                    object opt = Reflect.Prop(btn, "currentDecisionOption");
                    if (opt == null) continue;
                    object tmp = Reflect.Prop(btn, "decisionOptionText");
                    if (tmp == null) continue;

                    string label;
                    if (_c2ConfirmOption != null && ReferenceEquals(opt, _c2ConfirmOption))
                    {
                        label = confirmText;
                    }
                    else
                    {
                        string baseText = Convert.ToString(Reflect.Prop(opt, "Text")) ?? "";
                        
                        
                        
                        
                        baseText = C2Localize(baseText, _c2DecisionId);
                        int oi = IndexOfOption(panel, opt);
                        bool picked = false;
                        if (oi >= 0)
                        {
                            for (int k = 0; k < _c2Sel.Picked.Count; k++)
                            { if (_c2Sel.Picked[k] == oi) { picked = true; break; } }
                        }
                        label = picked ? "✓ " + baseText : baseText;
                    }
                    Reflect.SetPropOrField(tmp, "text", label);
                }
            }
            catch { }
        }

        
        private static int IndexOfOption(object panel, object option)
        {
            try
            {
                object data = Reflect.Prop(panel, "currentDecisionData");
                object props = data == null ? null : Reflect.Prop(data, "DecisionProperties");
                object opts = props == null ? null : Reflect.Prop(props, "Options");
                int n = ListCount(opts);
                if (n <= 0) return -1;
                for (int i = 0; i < n; i++)
                {
                    object o = IndexN(opts, i);
                    if (o == null) continue;
                    if (ReferenceEquals(o, option)) return i;
                }
                string want = Convert.ToString(Reflect.Prop(option, "Text")) ?? "";
                if (want.Length == 0) return -1;
                for (int i = 0; i < n; i++)
                {
                    object o = IndexN(opts, i);
                    if (o == null) continue;
                    string t = Convert.ToString(Reflect.Prop(o, "Text")) ?? "";
                    if (t == want) return i;
                }
            }
            catch { }
            return -1;
        }

        private static string Join(IReadOnlyList<int> xs)
        {
            if (xs == null || xs.Count == 0) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < xs.Count; i++) { if (i > 0) sb.Append(','); sb.Append(xs[i]); }
            return sb.ToString();
        }

        private static string S(object o) { return o == null ? "?" : o.ToString(); }

        private static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "(空)";
            s = s.Replace('\n', ' ').Replace('\r', ' ').Trim();
            return s.Length <= 64 ? s : s.Substring(0, 64) + "…";
        }
    }
}
