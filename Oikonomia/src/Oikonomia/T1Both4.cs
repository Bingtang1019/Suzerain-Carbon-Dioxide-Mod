





























































using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    
    internal static class T1Both4
    {
        
        internal const string Owner = "Oikonomia.T1Both4";
        





        internal const int Prio = 600;

        private static ManualLogSource _log;
        private static Func<bool> _enabled;
        private static Func<string> _optionText;
        private static Func<string> _mode;

        
        private static Func<bool> _askEnabled;        
        private static Func<string> _askOption;       
        private static Func<string> _askSimon;        
        private static Func<string> _askSimonEcon;    
        private static Func<int> _askGap;             
        private static Func<bool> _askEconomy;        

        
        private static Type _tChoice;         
        private static Type _tRunner;         
        private static Type _tGathered;       
        private static Type _tFragment;       
        private static Type _tInstruction;    
        private static Type _tManager;        
        private static readonly List<MethodInfo> _mMenus = new List<MethodInfo>();       
        private static readonly List<string> _patchedTypeNames = new List<string>();     
        private static MethodInfo _mAdd;      
        private static string _resolveWhy;        

        private static readonly List<PatchSubscription> _subs = new List<PatchSubscription>();
        private static bool _installed;
        private static int _menuLines;

        
        
        

        




        internal static bool RuntimePresent(Assembly asm)
        {
            try { return ResolveRuntime(asm, false); }
            catch { return false; }
        }

        
        internal static bool Installed { get { return _installed; } }

        
        internal static string PatchedTypeName { get { return _patchedTypeNames.Count == 0 ? null : _patchedTypeNames[0]; } }

        
        internal static string PatchedTypeNames { get { return string.Join(" / ", _patchedTypeNames.ToArray()); } }

        
        internal static int SubscribedCount { get { return _subs.Count; } }

        






        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log,
            Func<bool> enabled, Func<string> optionText, Func<string> mode,
            
            Func<bool> askEnabled = null, Func<string> askOption = null, Func<string> askSimon = null,
            Func<string> askSimonEcon = null, Func<int> askGap = null, Func<bool> askEconomy = null)
        {
            _log = log;
            _enabled = enabled ?? (() => false);
            _optionText = optionText ?? (() => "");
            _mode = mode ?? (() => T14.EngineMode);
            
            
            _askEnabled = askEnabled ?? (() => true);
            _askOption = askOption ?? (() => T1Ask4.OptionTextZh);
            _askSimon = askSimon ?? (() => T1Ask4.SimonTextZh);
            _askSimonEcon = askSimonEcon ?? (() => T1Ask4.SimonEconTextZh);
            _askGap = askGap ?? (() => T1Ask4.SimonEconGapDefault);
            _askEconomy = askEconomy ?? (() => false);

            if (!ResolveRuntime(asm, true))
            {
                if (_log != null)
                    _log.LogWarning("[OI][t1v4][install] ✘ 4.0.0 对话运行时的类型面解析不全：" + (_resolveWhy ?? "原因未知")
                                    + " ⇒ **本层一个钩子都不挂**（3.x 注入层也不会被接管：见上一条 [t1v4] 判定）");
                return;
            }

            if (!_enabled())
            {
                
                
                
                if (_log != null)
                    _log.LogInfo("[OI][t1v4][install] ○ 4.0.0 注入层**已就绪但未启用**：[T1] Enabled=false "
                                 + "⇒ 置 true 即启用（写入面=" + DescribeWriteFace()
                                 + "；T1 自己一个钩子都没挂｜只读诊断 [OI][t1diag] 仍挂，与本开关无关，零写入）");
                return;
            }

            if (_subs.Count > 0)
            {
                if (_log != null) _log.LogWarning("[OI][t1v4][install] ⚠ 已订阅过 ⇒ 跳过重复安装（幂等闸）");
                return;
            }

            try
            {
                
                
                
                int okCount = 0;
                var failed = new List<string>();
                for (int i = 0; i < _mMenus.Count; i++)
                {
                    string tn = _patchedTypeNames[i];
                    try
                    {
                        _subs.Add(PatchBus.SubscribePrefixReadOnly(harmony, Owner + "." + tn, _mMenus[i],
                                                                  PatchScope.Any, Prio, MakeMenuCallback(tn)));
                        okCount++;
                    }
                    catch (Exception e)
                    {
                        failed.Add(tn + "：" + e.GetType().Name + ": " + e.Message);
                    }
                }

                if (okCount == 0)
                {
                    _installed = false;
                    if (_log != null)
                        _log.LogError("[OI][t1v4][install] ✘ 三个 handler 一个都没订上："
                                      + (failed.Count == 0 ? "（解析阶段就没拿到任何 OnConversationResponseMenu）"
                                                           : string.Join("｜", failed.ToArray()))
                                      + " ⇒ **T1 双选在 4.0.0 上不可用**（其余功能不受影响）");
                    return;
                }

                _installed = true;
                if (_log != null)
                {
                    _log.LogInfo("[OI][t1v4][install] ✔ 精确补丁 = " + okCount + "/" + T14.HandlerTypeNames.Length
                                 + " 个具体 handler，各一条 prefix p" + Prio + "：" + PatchedTypeNames
                                 + "｜每个目标 = OnConversationResponseMenu(List`1)"
                                 + "｜写入面=" + DescribeWriteFace()
                                 + "｜未触碰：IConversationHandler（接口代理，刻意不订阅）"
                                 + (failed.Count > 0 ? "｜⚠ 订不上的：" + string.Join("｜", failed.ToArray()) : ""));
                    for (int i = 0; i < _mMenus.Count; i++)
                    {
                        _log.LogInfo("[OI][t1v4][install]   · 订阅 " + (i + 1) + "/" + _mMenus.Count + "："
                                     + _patchedTypeNames[i] + "." + _mMenus[i].Name
                                     + "(" + DescribeParams(_mMenus[i]) + ") p" + Prio);
                    }
                    _log.LogInfo("[OI][t1v4][install] 判据（人类一分钟）：进 T1 那个决策页 ⇒ 屏上应 3 行；"
                                 + "另：进「先听哪个」那一屏（H-3 高速公路项目。/ L-1 高速铁路项目。）⇒ **也**应 3 行"
                                 + "（第三项「如果我们设法追加预算，能否同时启动两个项目？」⇒ 点它 ⇒ 西蒙答一句 ⇒ "
                                 + "「我已经决定了。」）；"
                                 + "日志应出现一行 `[OI][t1diag] handler=<哪个类>`（带 T1白名单=是）"
                                 + "与一行 `[OI][t1v4][menu] type=<哪个类>` 与一行 `[OI][t1v4][inject]`，"
                                 + "其中阶段一的 `→ 3/3/3` 与 `crossed=[…474A, …EF35]` 是"
                                 + "「候选表真的多了一条、且同时含两条指令」的铁证；"
                                 + "阶段二的 `crossed=[]` + `[t1v4][narr] 阶段二` 就是它那一条。");
                }
            }
            catch (Exception e)
            {
                _installed = false;
                if (_log != null)
                    _log.LogError("[OI][t1v4][install] ✘ 订阅失败：" + e.GetType().Name + ": " + e.Message
                                  + " ⇒ **T1 双选在 4.0.0 上不可用**（其余功能不受影响）");
            }
        }

        
        internal static void Uninstall()
        {
            for (int i = 0; i < _subs.Count; i++) { try { _subs[i].Dispose(); } catch { } }
            _subs.Clear();
            _installed = false;
        }

        
        
        

        







        private static Action<PatchContext> MakeMenuCallback(string handlerType)
        {
            return ctx => OnMenu(ctx, handlerType);
        }

        private static void OnMenu(PatchContext ctx, string handlerType)
        {
            try
            {
                object responses = (ctx != null && ctx.Args != null && ctx.Args.Length == 1) ? ctx.Args[0] : null;
                TryInject(responses, ctx == null ? null : ctx.Instance, handlerType);
            }
            catch (Exception e)
            {
                
                if (_log != null)
                    _log.LogError("[OI][t1v4][menu] 前缀异常（已吞，游戏不受影响）：handler=" + (handlerType ?? "?")
                                  + "｜" + e.GetType().Name + ": " + e.Message);
            }
        }

        



        internal static void TryInject(object responses, object handlerInstance, string handlerType)
        {
            if (responses == null) return;

            var env = new T14Env
            {
                Enabled = _enabled != null && _enabled(),
                AskEnabled = _askEnabled != null && _askEnabled(),
                Mode = _mode != null ? _mode() : T14.EngineMode,
                HandlerType = handlerType,
            };

            
            int n = Reflect.Count(responses);
            if (n < 0) n = 0;
            var ids = new string[n];
            var texts = new string[n];
            for (int i = 0; i < n; i++)
            {
                object item = ItemAt(responses, i);
                ids[i] = Reflect.Str(Reflect.Prop(item, "NodeId"));
                texts[i] = Reflect.Str(Reflect.Prop(item, "MenuText"));
            }
            env.NodeIds = ids;
            env.MenuTexts = texts;
            env.ChoicesCount = n;

            
            
            bool maybe = env.Enabled && T14.QuickWhitelist(ids);

            
            
            T14Screen screen = maybe ? T14.ScreenOf(ids) : T14Screen.None;

            
            
            
            
            env.Label = screen == T14Screen.AskBudget
                ? T1Ask4.LocalizeOption(_askOption != null ? _askOption() : "")
                : T1Narrative4.LocalizeOptionText(_optionText != null ? _optionText() : "");

            if (maybe)
            {
                
                string why;
                object g = PendingChoices(out why);
                env.EngineListPresent = g != null;
                env.EngineWhy = why;
                if (g != null)
                {
                    object engineChoices = Reflect.Prop(g, "Choices");
                    
                    
                    env.SameListAsEngine = SameObject(engineChoices, responses);
                    env.PathsCount = Reflect.Count(Reflect.Prop(g, "InstructionPaths"));
                    env.PositionsCount = Reflect.Count(Reflect.Prop(g, "_positions"));
                }

                
                
                
                
                object allNodes = AllNodes();
                string narrWhy = null;
                string probeId;                 
                if (screen == T14Screen.AskBudget)
                {
                    env.OptionNodeId = T1Ask4.OptionId;
                    probeId = ids[0];
                    env.Crossed = new string[0];
                    env.CrossedWhy = "阶段二：**不写任何变量**（旧 T1AskClickV2 也什么变量都不写）⇒ crossed 传空表";
                    env.AskEconWhy = AskEconomyWhy();
                }
                else
                {
                    env.OptionNodeId = T1Narrative4.CandidateId;
                    int iH = T14.IndexOfId(ids, T14.HighwayCandidate);
                    int iR = T14.IndexOfId(ids, T14.RailwayCandidate);
                    string hwId = (iH >= 0 && iH < ids.Length) ? ids[iH] : null;
                    string rwId = (iR >= 0 && iR < ids.Length) ? ids[iR] : null;
                    probeId = hwId;
                    string crossedWhy;
                    env.Crossed = DeriveCrossed(allNodes, hwId, rwId, out crossedWhy);
                    env.CrossedWhy = crossedWhy;
                }

                object fragRaw = DictGet(allNodes, probeId);
                if (fragRaw == null) narrWhy = "AllNodes[\"" + (probeId ?? "null") + "\"] 取不到";
                else
                {
                    
                    
                    object cast = CastTo(fragRaw, _tFragment);
                    if (cast == null)
                        narrWhy = "AllNodes[\"" + probeId + "\"] 转不成 FlowDialogueFragmentData（实际 "
                                   + SafeTypeName(fragRaw) + "）";
                    else env.ReuseParentId = Reflect.Str(Reflect.Prop(cast, "Parent"));
                }
                
                if (narrWhy == null && (_tFragment == null || _tInstruction == null))
                    narrWhy = "造叙事节点需要的类型面不全（FlowDialogueFragmentData=" + (_tFragment != null)
                              + " / FlowInstructionData=" + (_tInstruction != null) + "）";
                if (narrWhy == null && allNodes == null)
                    narrWhy = "VeinsRuntimeManager.AllNodes 是 null（流程节点表还没装载）";
                env.NarrativeReady = narrWhy == null;
                env.NarrativeWhy = narrWhy;
            }

            
            T14Plan plan = T14.Decide(env);

            
            LogPlan(plan, env, n, handlerInstance);

            
            if (!plan.IsInject) return;
            if (plan.IsUiMode) UiInject(plan, responses);
            else EngineInject(plan);
        }

        
        
        

        private static void EngineInject(T14Plan plan)
        {
            string why;
            object g = PendingChoices(out why);
            if (g == null)
            {
                LogRefused("拿不到 _pendingChoices：" + why);
                return;
            }
            MethodInfo add = _mAdd;
            if (add == null)
            {
                LogRefused("GatheredChoices.Add 的签名与实测不一致（3 参 public Add）⇒ 不写");
                return;
            }
            var ps = add.GetParameters();
            if (ps.Length != 3)
            {
                LogRefused("Add 参数个数=" + ps.Length + "（期望 3）");
                return;
            }

            object allNodes = AllNodes();
            
            
            
            
            
            string narrWhy;
            bool narrOk = plan.Screen == T14Screen.AskBudget
                ? EnsureAskNarrative(allNodes, plan.Label, AskSimonText(), out narrWhy)
                : EnsureNarrative(allNodes, plan.Label, out narrWhy);
            if (!narrOk)
            {
                LogRefused("我们自己的叙事节点造不出来：" + narrWhy
                           + " ⇒ 不注入（**不**回退到复用原版候选：那条路只会再犯「只走 H-3 分支」）");
                return;
            }

            object frag = CastTo(DictGet(allNodes, plan.OptionNodeId), ps[0].ParameterType);
            if (frag == null)
            {
                LogRefused("第三项节点 AllNodes[\"" + plan.OptionNodeId + "\"] 取不到/转不成 "
                           + ps[0].ParameterType.Name + "（真机是按声明类型包代理的）");
                return;
            }

            
            object crossed;
            try { crossed = Activator.CreateInstance(ps[2].ParameterType); }
            catch (Exception e) { LogRefused("构造 crossed 列表失败：" + e.GetType().Name + ": " + e.Message); return; }
            
            string e1 = null;
            for (int ci = 0; ci < plan.Crossed.Length; ci++)
            {
                string le = Reflect.ListAdd(crossed, plan.Crossed[ci]);
                if (le != null) { e1 = le; break; }
            }
            if (e1 != null)
            {
                
                LogRefused("往 crossed 里塞指令 id 失败：" + e1);
                return;
            }

            object choicesList = Reflect.Prop(g, "Choices");
            object pathsList = Reflect.Prop(g, "InstructionPaths");
            object posList = Reflect.Prop(g, "_positions");

            
            string invokeErr = null;
            try { add.Invoke(g, new object[] { frag, plan.Label, crossed }); }
            catch (Exception e) { invokeErr = e.GetType().Name + ": " + (e.InnerException ?? e).Message; }

            
            int c1 = Reflect.Count(choicesList), p1 = Reflect.Count(pathsList), s1 = Reflect.Count(posList);
            object last = (c1 > 0) ? ItemAt(choicesList, c1 - 1) : null;
            string lastId = Reflect.Str(Reflect.Prop(last, "NodeId"));
            string lastText = Reflect.Str(Reflect.Prop(last, "MenuText"));

            T14Post post = T14.Postcheck(plan.ChoicesBefore, plan.PathsBefore, plan.PositionsBefore,
                                         c1, p1, s1, lastId, lastText, plan.OptionNodeId, plan.Label);

            if (post.Keep)
            {
                if (_log != null)
                    _log.LogInfo("[OI][t1v4][inject] ✔ key=" + plan.Key
                                 + "｜表长 " + plan.ChoicesBefore + "/" + plan.PathsBefore + "/" + plan.PositionsBefore
                                 + " → " + c1 + "/" + p1 + "/" + s1
                                 + "｜新项 idx=" + (c1 - 1) + " nodeId=" + lastId + " text=\"" + lastText + "\""
                                 + "｜crossed=" + T14.FmtIds(plan.Crossed)
                                 + (invokeErr == null ? "" : "｜⚠ Add 抛异常但仍生效：" + invokeErr));
                return;
            }

            
            int target = post.TargetCount >= 0 ? post.TargetCount : plan.ChoicesBefore;
            string rb = TruncateTo(choicesList, pathsList, posList, target);
            if (_log != null)
                _log.LogError("[OI][t1v4][inject] ✘ 验收不通过（" + post.Why + "）⇒ 已回滚到 " + target
                              + " 条" + (rb == null ? "" : "（回滚告警：" + rb + "）")
                              + (invokeErr == null ? "" : "｜Add 抛异常：" + invokeErr)
                              + "｜**这一屏没有第三个选项**（宁可不加，也不留半截）");
        }

        
        
        

        private static void UiInject(T14Plan plan, object responses)
        {
            if (_log != null)
                _log.LogWarning("[OI][t1v4][inject] ⚠ [T1] Mode400=ui ⇒ 走**历史路线 C**（只往 UI 那份 List<Choice> "
                                + "追加一项）。这在 4.0.0 上是**已知的 soft-lock**：`Choices` 会比 "
                                + "`InstructionPaths`/`_positions` 长一条，点它即在引擎里越界。仅用于复现/对照。");
            object choice;
            try
            {
                if (_tChoice == null) { LogRefused("ui 模式：Choice 类型未解析"); return; }
                choice = Activator.CreateInstance(_tChoice);
            }
            catch (Exception e) { LogRefused("ui 模式：构造 Choice 失败：" + e.GetType().Name + ": " + e.Message); return; }

            Reflect.SetPropOrField(choice, "NodeId", plan.OptionNodeId);
            Reflect.SetPropOrField(choice, "MenuText", plan.Label);
            Reflect.SetPropOrField(choice, "Index", plan.ChoicesBefore);

            string err = Reflect.ListAdd(responses, choice);
            if (err != null) { LogRefused("ui 模式：追加失败：" + err); return; }
            if (_log != null)
                _log.LogInfo("[OI][t1v4][inject] ui 模式已追加：count " + plan.ChoicesBefore + " → " + Reflect.Count(responses)
                             + "（★ 引擎侧 InstructionPaths 仍是 " + plan.PathsBefore + " 条 ⇒ 点它会越界，这就是被复现的 bug）");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        


        private static bool EnsureNarrative(object allNodes, string label, out string why)
        {
            why = null;
            if (allNodes == null) { why = "AllNodes 是 null"; return false; }

            string partial;
            if (NarrativePresent(allNodes, T1Narrative4.NodeIds, out partial))
            {
                
                LogAllNodesIdentity(allNodes, "幂等命中");
                return true;     
            }
            if (!string.IsNullOrEmpty(partial))
            {
                
                why = "AllNodes 里已有同名节点的一部分：" + partial + "（不是我们插的 ⇒ 不覆盖）";
                return false;
            }

            T1NodeSpec[] specs = T1Narrative4.Build(label);
            string bad = T1Narrative4.SelfCheck(specs);
            if (bad != null) { why = "节点规格自检不通过：" + bad; return false; }
            if (DictGet(allNodes, T1Narrative4.RejoinNodeId) == null)
            {
                why = "汇合节点 " + T1Narrative4.RejoinNodeId + " 不在 AllNodes 里（原版数据与预期不符）";
                return false;
            }
            
            
            if (DictGet(allNodes, T1Narrative4.LookAtOffNodeId) == null)
            {
                why = "关镜头节点 " + T1Narrative4.LookAtOffNodeId + " 不在 AllNodes 里（原版数据与预期不符）";
                return false;
            }

            var added = new List<string>();
            try
            {
                for (int i = 0; i < specs.Length; i++)
                {
                    object node;
                    string bwhy;
                    if (!BuildNarrativeNode(specs[i], out node, out bwhy))
                    {
                        RollbackNarrative(allNodes, added);
                        why = "造节点 " + specs[i].Id + " 失败：" + bwhy;
                        return false;
                    }
                    string perr = DictPut(allNodes, specs[i].Id, node);
                    if (perr != null)
                    {
                        RollbackNarrative(allNodes, added);
                        why = "插入 AllNodes[" + specs[i].Id + "] 失败：" + perr;
                        return false;
                    }
                    added.Add(specs[i].Id);
                }
            }
            catch (Exception e)
            {
                RollbackNarrative(allNodes, added);
                why = "造节点抛异常：" + e.GetType().Name + ": " + e.Message;
                return false;
            }

            
            if (!NarrativePresent(allNodes, T1Narrative4.NodeIds, out partial))
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：4 个节点没有全部落到 AllNodes（" + (partial ?? "4 个都不在") + "）";
                return false;
            }
            object cand = CastTo(DictGet(allNodes, T1Narrative4.CandidateId), _tFragment);
            string next = FirstNextId(cand);
            if (!T14.SameId(next, T1Narrative4.EffectsId))
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：候选节点的出边=\"" + (next ?? "null") + "\"（期望 "
                      + T1Narrative4.EffectsId + "）";
                return false;
            }
            object effects = CastTo(DictGet(allNodes, T1Narrative4.EffectsId), _tInstruction);
            string expr = effects == null ? null : Reflect.Str(Reflect.Prop(effects, "Expression"));
            if (string.IsNullOrEmpty(expr) || expr.IndexOf(T1Narrative4.InvHighway, StringComparison.Ordinal) < 0
                || expr.IndexOf(T1Narrative4.InvRailway, StringComparison.Ordinal) < 0)
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：指令节点读回的 Expression 不对（\"" + (expr ?? "null") + "\"）";
                return false;
            }

            
            string linkWhy;
            bool linked = LinkNarrativeReverse(allNodes, T1Narrative4.NodeIds, out linkWhy);

            if (_log != null)
            {
                _log.LogInfo("[OI][t1v4][narr] ✔ B 方案：造了 " + specs.Length + " 个节点并插进 AllNodes："
                             + string.Join(" → ", T1Narrative4.NodeIds)
                             + " → " + T1Narrative4.LookAtOffNodeId + "（原版 LookAtModeOff）"
                             + " → " + T1Narrative4.RejoinNodeId
                             + "｜label=\"" + (label ?? "") + "\""
                             + "｜指令=" + OneLineText(expr)
                             + "｜判据：点第三项 ⇒ 下一句是旁白那句「" + T1Narrative4.NarratorLine + "」"
                             + " ⇒ 莉亚斯 ⇒ 格斯 ⇒ 原版关镜头 ⇒ 西蒙（原版 2EF03）");
                
                LogAllNodesIdentity(allNodes, "注入成功");
                
                if (linked)
                    _log.LogInfo("[OI][t1v4][narr] reverseLinks ✔ 已把 " + specs.Length + " 个新节点补进 "
                                 + "FlowRunner._reverseLinks（AddReverseLinks）");
                else
                    _log.LogWarning("[OI][t1v4][narr] reverseLinks ⚠ 静默跳过（不影响注入）：" + (linkWhy ?? "?"));
            }
            return true;
        }

        
        
        
        
        
        
        
        
        
        

        


        private static bool EnsureAskNarrative(object allNodes, string optionText, string simonText, out string why)
        {
            why = null;
            if (allNodes == null) { why = "AllNodes 是 null"; return false; }

            string partial;
            if (NarrativePresent(allNodes, T1Ask4.NodeIds, out partial))
            {
                LogAllNodesIdentity(allNodes, "阶段二幂等命中");
                return true;
            }
            if (!string.IsNullOrEmpty(partial))
            {
                why = "AllNodes 里已有阶段二同名节点的一部分：" + partial + "（不是我们插的 ⇒ 不覆盖）";
                return false;
            }

            T1NodeSpec[] specs = T1Ask4.Build(optionText, simonText);
            string bad = T1Ask4.SelfCheck(specs);
            if (bad != null) { why = "阶段二节点规格自检不通过：" + bad; return false; }
            if (DictGet(allNodes, T1Ask4.RejoinNodeId) == null)
            {
                why = "接回节点 " + T1Ask4.RejoinNodeId + "（「我已经决定了。」）不在 AllNodes 里（原版数据与预期不符）";
                return false;
            }

            var added = new List<string>();
            try
            {
                for (int i = 0; i < specs.Length; i++)
                {
                    object node;
                    string bwhy;
                    if (!BuildNarrativeNode(specs[i], out node, out bwhy))
                    {
                        RollbackNarrative(allNodes, added);
                        why = "造节点 " + specs[i].Id + " 失败：" + bwhy;
                        return false;
                    }
                    string perr = DictPut(allNodes, specs[i].Id, node);
                    if (perr != null)
                    {
                        RollbackNarrative(allNodes, added);
                        why = "插入 AllNodes[" + specs[i].Id + "] 失败：" + perr;
                        return false;
                    }
                    added.Add(specs[i].Id);
                }
            }
            catch (Exception e)
            {
                RollbackNarrative(allNodes, added);
                why = "造节点抛异常：" + e.GetType().Name + ": " + e.Message;
                return false;
            }

            
            if (!NarrativePresent(allNodes, T1Ask4.NodeIds, out partial))
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：2 个节点没有全部落到 AllNodes（" + (partial ?? "2 个都不在") + "）";
                return false;
            }
            object ask = CastTo(DictGet(allNodes, T1Ask4.OptionId), _tFragment);
            string askNext = FirstNextId(ask);
            if (!T14.SameId(askNext, T1Ask4.SimonId))
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：提问节点的出边=\"" + (askNext ?? "null") + "\"（期望 " + T1Ask4.SimonId + "）";
                return false;
            }
            object simon = CastTo(DictGet(allNodes, T1Ask4.SimonId), _tFragment);
            string simonNext = FirstNextId(simon);
            if (!T14.SameId(simonNext, T1Ask4.RejoinNodeId))
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：西蒙节点的出边=\"" + (simonNext ?? "null") + "\"（期望 " + T1Ask4.RejoinNodeId + "）";
                return false;
            }
            string simonBack = simon == null ? null : Reflect.Str(Reflect.Prop(simon, "Text"));
            if (!string.Equals(simonBack, simonText, StringComparison.Ordinal))
            {
                RollbackNarrative(allNodes, added);
                why = "回读验收不通过：西蒙节点的 Text 读回来与期望不一致（读回=\"" + OneLineText(simonBack) + "\"）";
                return false;
            }

            
            string linkWhy;
            bool linked = LinkNarrativeReverse(allNodes, T1Ask4.NodeIds, out linkWhy);

            if (_log != null)
            {
                _log.LogInfo("[OI][t1v4][narr] ✔ 阶段二：造了 " + specs.Length + " 个节点并插进 AllNodes："
                             + string.Join(" → ", T1Ask4.NodeIds)
                             + " → " + T1Ask4.RejoinNodeId + "（原版「我已经决定了。」）"
                             + "｜label=\"" + (optionText ?? "") + "\""
                             + "｜西蒙句=" + OneLineText(simonText)
                             + "｜判据：点第三项 ⇒ 西蒙那句 ⇒ 原版「我已经决定了。」⇒ 原版继续（不写任何变量）");
                LogAllNodesIdentity(allNodes, "阶段二注入成功");
                if (linked)
                    _log.LogInfo("[OI][t1v4][narr] reverseLinks ✔ 已把 " + specs.Length + " 个阶段二节点补进 "
                                 + "FlowRunner._reverseLinks（AddReverseLinks）");
                else
                    _log.LogWarning("[OI][t1v4][narr] reverseLinks ⚠ 静默跳过（不影响注入）：" + (linkWhy ?? "?"));
            }
            return true;
        }

        



        private static string AskSimonText()
        {
            string simon = T1Ask4.LocalizeSimon(_askSimon != null ? _askSimon() : "");
            string econText = T1Ask4.LocalizeSimonEcon(_askSimonEcon != null ? _askSimonEcon() : "");
            bool econ; string econWhy; TryAskEconomy(out econ, out econWhy);
            return T1Ask4.ComposeSimon(simon, econText, AskGapValue(), econ);
        }

        private static int AskGapValue()
        {
            try { return _askGap != null ? _askGap() : T1Ask4.SimonEconGapDefault; }
            catch { return T1Ask4.SimonEconGapDefault; }
        }

        




        private static void TryAskEconomy(out bool econ, out string why)
        {
            econ = false; why = null;
            try
            {
                if (_askEconomy == null) { why = "没有经济学探针（离线装置/旧调用点）⇒ 只用 Simon 原句"; return; }
                econ = _askEconomy();
                why = "经济学 " + T1Ask4.EconEducatedVar + "=" + (econ ? "true" : "false");
            }
            catch (Exception e)
            {
                econ = false;
                why = "经济学探针抛异常（" + e.GetType().Name + "）⇒ 只用 Simon 原句";
            }
        }

        
        private static string AskEconomyWhy()
        {
            bool econ; string why;
            TryAskEconomy(out econ, out why);
            string econText = "";
            try { econText = _askSimonEcon != null ? _askSimonEcon() : ""; } catch { }
            return (why ?? "") + "｜" + T1Ask4.DescribeCompose(econText, AskGapValue(), econ);
        }

        








        private static string AllNodesIdentity(object allNodes)
        {
            try
            {
                if (_tManager == null || _tRunner == null) return "?（VeinsRuntimeManager/FlowRunner 类型未解析）";
                object runner = Reflect.Static(_tManager, "_runner");
                if (runner == null) return "?（VeinsRuntimeManager._runner 是 null：流程未在跑）";
                object runnerNodes = Reflect.Prop(runner, "_allNodes");
                if (runnerNodes == null) return "?（FlowRunner._allNodes 读不到）";
                if (allNodes == null) return "?（VeinsRuntimeManager.AllNodes 读不到）";
                if (SameObject(allNodes, runnerNodes))
                    return "True（两张表是同一个对象 ⇒ 插一张即两张）";
                return "False（⚠ 不是同一张表 ⇒ 我们只插了 AllNodes，runner 那份里没有这 4 个节点）";
            }
            catch (Exception e) { return "?（探针抛 " + e.GetType().Name + "）"; }
        }

        
        private static void LogAllNodesIdentity(object allNodes, string where)
        {
            if (_log == null) return;
            _log.LogInfo("[OI][t1v4][narr] AllNodes sameObject=" + AllNodesIdentity(allNodes) + "｜" + where);
        }

        








        private static bool LinkNarrativeReverse(object allNodes, string[] ids, out string why)
        {
            why = null;
            if (_tManager == null || _tRunner == null) { why = "VeinsRuntimeManager/FlowRunner 类型未解析"; return false; }
            object runner = Reflect.Static(_tManager, "_runner");
            if (runner == null) { why = "VeinsRuntimeManager._runner 是 null（流程未在跑）"; return false; }
            if (ids == null || ids.Length == 0) { why = "没有要补的节点 id"; return false; }

            MethodInfo m = Reflect.FindMethod(_tRunner, "AddReverseLinks", 1);
            if (m == null) { why = "FlowRunner.AddReverseLinks 找不到（4.0.0 应有一个 1 参公开重载）"; return false; }
            ParameterInfo[] ps;
            try { ps = m.GetParameters(); } catch { ps = null; }
            if (ps == null || ps.Length != 1)
            {
                why = "FlowRunner.AddReverseLinks 的签名不对（参数个数=" + (ps == null ? "?" : ps.Length.ToString()) + "）";
                return false;
            }
            
            Type pt = ps[0].ParameterType;
            if (!pt.IsGenericType || pt.GetGenericArguments().Length != 1
                || !string.Equals(pt.GetGenericArguments()[0].Name, "FlowNodeData", StringComparison.Ordinal))
            {
                why = "FlowRunner.AddReverseLinks 的参数不是 List<FlowNodeData>（实际 " + pt.Name + "）";
                return false;
            }
            object list;
            try { list = Activator.CreateInstance(pt); }
            catch (Exception e) { why = "构造 " + pt.Name + " 失败：" + e.GetType().Name + "：" + e.Message; return false; }
            if (list == null) { why = "构造 " + pt.Name + " 返回 null"; return false; }

            for (int i = 0; i < ids.Length; i++)
            {
                object n = DictGet(allNodes, ids[i]);
                if (n == null) { why = "AllNodes[" + ids[i] + "] 取不到 ⇒ 无法补反向索引"; return false; }
                string le = Reflect.ListAdd(list, n);
                if (le != null)
                {
                    why = "往 " + pt.Name + " 里塞 " + ids[i] + " 失败：" + le;
                    return false;
                }
            }
            try { m.Invoke(runner, new object[] { list }); }
            catch (Exception e)
            {
                why = "AddReverseLinks 抛 " + e.GetType().Name + "：" + (e.InnerException ?? e).Message;
                return false;
            }
            return true;
        }

        
        private static bool NarrativePresent(object allNodes, string[] ids, out string partial)
        {
            partial = null;
            if (allNodes == null) return false;
            if (ids == null || ids.Length == 0) return false;
            int got = 0;
            var missing = new List<string>();
            for (int i = 0; i < ids.Length; i++)
            {
                if (DictGet(allNodes, ids[i]) != null) got++;
                else missing.Add(ids[i]);
            }
            if (got == ids.Length) return true;
            if (got > 0) partial = got + "/" + ids.Length + "（缺 " + string.Join(",", missing.ToArray()) + "）";
            return false;
        }

        
        private static void RollbackNarrative(object allNodes, List<string> added)
        {
            if (allNodes == null || added == null) return;
            for (int i = added.Count - 1; i >= 0; i--) DictRemove(allNodes, added[i]);
        }

        
        private static bool BuildNarrativeNode(T1NodeSpec s, out object node, out string why)
        {
            node = null; why = null;
            Type t = s.IsInstruction ? _tInstruction : _tFragment;
            if (t == null)
            {
                why = "类型未解析（" + (s.IsInstruction ? "FlowInstructionData" : "FlowDialogueFragmentData") + "）";
                return false;
            }
            object n;
            try { n = Activator.CreateInstance(t); }
            catch (Exception e) { why = "Activator.CreateInstance 抛 " + e.GetType().Name + "：" + e.Message; return false; }
            if (n == null) { why = "Activator.CreateInstance 返回 null"; return false; }

            if (!SetMember(n, "Id", s.Id, out why)) return false;
            if (!SetMember(n, "Parent", s.Parent, out why)) return false;
            if (!SetMember(n, "Text", s.Text ?? "", out why)) return false;
            if (s.IsInstruction)
            {
                if (!SetMember(n, "Expression", s.Expression ?? "", out why)) return false;
                string dwhy;
                SetMember(n, "DisplayName", T1Narrative4.EffectsDisplayName, out dwhy);   
            }
            else
            {
                if (!SetMember(n, "MenuText", s.MenuText ?? "", out why)) return false;
                if (!SetMember(n, "Speaker", s.Speaker ?? "", out why)) return false;
                string dwhy;
                SetMember(n, "StageDirections", "", out dwhy);     
            }
            string bwhy;
            SetMember(n, "ZIndex", s.ZIndex, out bwhy);              
            SetMember(n, "IsStartNode", false, out bwhy);
            SetMember(n, "IsExitNode", false, out bwhy);

            if (!SetNarrativePosition(n, t, s.X, s.Y, out why)) return false;
            SetNarrativeSize(t, n, s.W, s.H);
            if (!SetNarrativeOutputPin(n, t, s.NextId, out why)) return false;

            node = n;
            return true;
        }

        
        private static bool SetMember(object obj, string name, object value, out string why)
        {
            why = null;
            if (Reflect.SetPropOrField(obj, name, value)) return true;
            why = "写不上 " + name + "（属性/字段都探不到或不可写）";
            return false;
        }

        
        private static bool SetNarrativePosition(object node, Type t, float x, float y, out string why)
        {
            why = null;
            PropertyInfo p = null;
            try { p = t.GetProperty("Position", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic); }
            catch { }
            if (p == null || !p.CanWrite) { why = "节点类型没有可写的 Position 属性"; return false; }
            object pos;
            try { pos = Activator.CreateInstance(p.PropertyType); }
            catch (Exception e) { why = "造不出 " + p.PropertyType.Name + "：" + e.Message; return false; }
            if (pos == null) { why = "造不出 " + p.PropertyType.Name; return false; }
            Reflect.SetPropOrField(pos, "x", x);
            Reflect.SetPropOrField(pos, "y", y);
            try { p.SetValue(node, pos); }
            catch (Exception e) { why = "写 Position 抛 " + e.GetType().Name + "：" + (e.InnerException ?? e).Message; return false; }
            return true;
        }

        
        private static void SetNarrativeSize(Type t, object node, float w, float h)
        {
            try
            {
                var p = t.GetProperty("Size", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (p == null || !p.CanWrite) return;
                object sz = Activator.CreateInstance(p.PropertyType);
                if (sz == null) return;
                Reflect.SetPropOrField(sz, "w", w);
                Reflect.SetPropOrField(sz, "h", h);
                p.SetValue(node, sz);
            }
            catch { }
        }

        
        private static bool SetNarrativeOutputPin(object node, Type t, string nextId, out string why)
        {
            why = null;
            PropertyInfo p = null;
            try { p = t.GetProperty("OutputPins", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic); }
            catch { }
            if (p == null || !p.CanWrite) { why = "节点类型没有可写的 OutputPins 属性"; return false; }

            Type listT = p.PropertyType;
            Type pinT = null;
            if (listT.IsGenericType)
            {
                var ga = listT.GetGenericArguments();
                if (ga.Length == 1) pinT = ga[0];
            }
            if (pinT == null) { why = "OutputPins 的元素类型取不到（" + listT.Name + "）"; return false; }

            object pins, pin;
            try { pins = Activator.CreateInstance(listT); pin = Activator.CreateInstance(pinT); }
            catch (Exception e) { why = "造 OutputPins/pin 抛 " + e.GetType().Name + "：" + e.Message; return false; }
            if (pins == null || pin == null) { why = "造 OutputPins/pin 返回 null"; return false; }

            PropertyInfo np = null;
            try { np = pinT.GetProperty("NextNodeIds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic); }
            catch { }
            if (np == null || !np.CanWrite) { why = pinT.Name + " 没有可写的 NextNodeIds 属性"; return false; }

            object nextIds;
            try { nextIds = Activator.CreateInstance(np.PropertyType); }
            catch (Exception e) { why = "造 NextNodeIds 抛 " + e.GetType().Name + "：" + e.Message; return false; }
            if (nextIds == null) { why = "造 NextNodeIds 返回 null"; return false; }

            if (!string.IsNullOrEmpty(nextId))
            {
                string e1 = Reflect.ListAdd(nextIds, nextId);
                if (e1 != null) { why = "往 NextNodeIds 塞出边失败：" + e1; return false; }
            }
            try { np.SetValue(pin, nextIds); }
            catch (Exception e) { why = "写 NextNodeIds 抛 " + e.GetType().Name + "：" + (e.InnerException ?? e).Message; return false; }

            string e2 = Reflect.ListAdd(pins, pin);
            if (e2 != null) { why = "往 OutputPins 塞 pin 失败：" + e2; return false; }
            try { p.SetValue(node, pins); }
            catch (Exception e) { why = "写 OutputPins 抛 " + e.GetType().Name + "：" + (e.InnerException ?? e).Message; return false; }
            return true;
        }

        
        private static string FirstNextId(object node)
        {
            try
            {
                object pins = Reflect.Prop(node, "OutputPins");
                if (pins == null) return null;
                object pin = ItemAt(pins, 0);
                if (pin == null) return null;
                object next = Reflect.Prop(pin, "NextNodeIds");
                if (next == null) return null;
                return Reflect.Str(ItemAt(next, 0));
            }
            catch { return null; }
        }

        




        private static string DictPut(object dict, string key, object value)
        {
            if (dict == null) return "字典是 null";
            if (string.IsNullOrEmpty(key)) return "key 为空";
            if (value == null) return "value 为 null";
            var t = dict.GetType();
            var has = FindMethod1(t, "ContainsKey", typeof(string));
            if (has != null)
            {
                try
                {
                    object r = has.Invoke(dict, new object[] { key });
                    if (r is bool && (bool)r) return "键已存在：" + key + "（不覆盖原版数据）";
                }
                catch (Exception e) { return "ContainsKey 抛 " + e.GetType().Name + "：" + e.Message; }
            }
            MethodInfo add = null;
            MethodInfo[] ms = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int i = 0; i < ms.Length; i++)
            {
                var m = ms[i];
                if (m.Name != "Add") continue;
                var ps = m.GetParameters();
                if (ps.Length != 2) continue;
                if (ps[0].ParameterType != typeof(string)) continue;
                if (!ps[1].ParameterType.IsInstanceOfType(value)) continue;
                add = m; break;
            }
            if (add == null)
                return t.Name + " 没有 Add(string, " + value.GetType().Name + ")";
            try { add.Invoke(dict, new[] { key, value }); }
            catch (Exception e) { return "Add 抛 " + e.GetType().Name + "：" + (e.InnerException ?? e).Message; }
            return null;
        }

        
        private static void DictRemove(object dict, string key)
        {
            try
            {
                if (dict == null || string.IsNullOrEmpty(key)) return;
                var m = FindMethod1(dict.GetType(), "Remove", typeof(string));
                if (m != null) m.Invoke(dict, new object[] { key });
            }
            catch { }
        }

        
        private static string OneLineText(string s)
        {
            if (s == null) return "(null)";
            var one = s.Replace("\r", "").Replace("\n", " ; ");
            return one.Length > 200 ? one.Substring(0, 200) + "…" : one;
        }

        
        
        

        
        private static object PendingChoices(out string why)
        {
            why = null;
            try
            {
                if (_tManager == null || _tRunner == null) { why = "VeinsRuntimeManager/FlowRunner 类型未解析"; return null; }
                object runner = Reflect.Static(_tManager, "_runner");
                if (runner == null) { why = "VeinsRuntimeManager._runner 是 null（流程未在跑）"; return null; }
                object g = Reflect.Prop(runner, "_pendingChoices");
                if (g == null) { why = "FlowRunner._pendingChoices 是 null（不在等选择状态）"; return null; }
                return g;
            }
            catch (Exception e) { why = e.GetType().Name + ": " + e.Message; return null; }
        }

        
        private static object AllNodes()
        {
            try { return _tManager == null ? null : Reflect.Static(_tManager, "AllNodes"); }
            catch { return null; }
        }

        






        private static string[] DeriveCrossed(object allNodes, string hwCandidateId, string rwCandidateId, out string why)
        {
            why = null;
            string hw, hwWhy, rw, rwWhy;
            bool okH = DeriveOneInstruction(allNodes, hwCandidateId, T14.HighwayFlag, out hw, out hwWhy);
            bool okR = DeriveOneInstruction(allNodes, rwCandidateId, T14.RailwayFlag, out rw, out rwWhy);
            if (!okH || !okR)
            {
                why = (okH ? "" : "公路侧：" + hwWhy + "｜") + (okR ? "" : "铁路侧：" + rwWhy);
                return null;
            }
            why = "派生自图：公路候选→" + hw + "（Expression 含 " + T14.HighwayFlag + "）、"
                  + "铁路候选→" + rw + "（Expression 含 " + T14.RailwayFlag + "）";
            return new[] { hw, rw };
        }

        
        private static bool DeriveOneInstruction(object allNodes, string candidateId, string flag,
            out string instrId, out string why)
        {
            instrId = null; why = null;
            object frag = CastTo(DictGet(allNodes, candidateId), _tFragment);
            if (frag == null)
            {
                why = "候选节点 AllNodes[\"" + (candidateId ?? "null") + "\"] 取不到/转不成 FlowDialogueFragmentData";
                return false;
            }

            object pins = Reflect.Prop(frag, "OutputPins");
            int pinCount = Reflect.Count(pins);
            if (pinCount <= 0) { why = "候选节点没有 OutputPins（count=" + pinCount + "）"; return false; }

            if (_tInstruction == null)
            {
                why = "FlowInstructionData 类型未解析（无法读 Expression 校验指令 id）";
                return false;
            }
            var tried = new System.Text.StringBuilder();
            var tried2 = new System.Text.StringBuilder();
            for (int i = 0; i < pinCount; i++)
            {
                object pin = ItemAt(pins, i);
                object next = Reflect.Prop(pin, "NextNodeIds");
                int nextCount = Reflect.Count(next);
                for (int k = 0; k < nextCount; k++)
                {
                    string id = Reflect.Str(ItemAt(next, k));
                    if (string.IsNullOrEmpty(id)) continue;
                    if (tried.Length > 0) tried.Append(",");
                    tried.Append(id);
                    object node = CastTo(DictGet(allNodes, id), _tInstruction);
                    if (node == null)
                    {
                        if (tried2.Length > 0) tried2.Append(",");
                        tried2.Append(id + "(转不成 FlowInstructionData)");
                        continue;
                    }
                    string expr = Reflect.Str(Reflect.Prop(node, "Expression"));
                    if (!string.IsNullOrEmpty(expr) && expr.IndexOf(flag, StringComparison.Ordinal) >= 0)
                    {
                        instrId = id;
                        return true;
                    }
                }
            }
            why = "下游节点 [" + tried + "]" + (tried2.Length > 0 ? "（另 " + tried2 + "）" : "")
                  + " 里没有 Expression 含 " + flag + " 的指令节点";
            return false;
        }

        





        private static bool SameObject(object a, object b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null) return false;
            try
            {
                IntPtr pa = PointerOf(a), pb = PointerOf(b);
                if (pa != IntPtr.Zero && pa == pb) return true;
            }
            catch { }
            return false;
        }

        private static IntPtr PointerOf(object o)
        {
            try
            {
                var v = Reflect.Prop(o, "Pointer");
                if (v is IntPtr) return (IntPtr)v;
            }
            catch { }
            return IntPtr.Zero;
        }

        










        private static object CastTo(object obj, Type target)
        {
            if (obj == null) return null;
            if (target == null) return obj;
            if (target.IsInstanceOfType(obj)) return obj;
            try
            {
                var t = obj.GetType();
                var bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                var tm = t.GetMethod("TryCast", bf);
                if (tm != null && tm.IsGenericMethodDefinition && tm.GetParameters().Length == 0)
                {
                    try
                    {
                        object r = tm.MakeGenericMethod(target).Invoke(obj, null);
                        if (r != null) return r;
                    }
                    catch { }
                }
                var cm = t.GetMethod("Cast", bf);
                if (cm != null && cm.IsGenericMethodDefinition && cm.GetParameters().Length == 0)
                {
                    try { return cm.MakeGenericMethod(target).Invoke(obj, null); } catch { }
                }
            }
            catch { }
            return null;
        }

        
        internal static object ItemAt(object list, int index)
        {
            if (list == null) return null;
            try
            {
                var t = list.GetType();
                var m = t.GetMethod("get_Item", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                    null, new[] { typeof(int) }, null);
                if (m == null)
                {
                    var all = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    for (int i = 0; i < all.Length; i++)
                    {
                        var cand = all[i];
                        if (cand.Name != "get_Item") continue;
                        var cps = cand.GetParameters();
                        if (cps.Length == 1 && cps[0].ParameterType == typeof(int)) { m = cand; break; }
                    }
                }
                return m == null ? null : m.Invoke(list, new object[] { index });
            }
            catch { return null; }
        }

        
        private static object DictGet(object dict, string key)
        {
            if (dict == null || string.IsNullOrEmpty(key)) return null;
            try
            {
                var t = dict.GetType();
                var has = FindMethod1(t, "ContainsKey", typeof(string));
                if (has != null)
                {
                    object r = has.Invoke(dict, new object[] { key });
                    if (!(r is bool) || !(bool)r) return null;
                }
                var get = FindMethod1(t, "get_Item", typeof(string));
                if (get == null) return null;
                return get.Invoke(dict, new object[] { key });
            }
            catch { return null; }
        }

        private static MethodInfo FindMethod1(Type t, string name, Type arg)
        {
            try
            {
                var m = t.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                    null, new[] { arg }, null);
                if (m != null) return m;
                var all = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i].Name != name) continue;
                    var ps = all[i].GetParameters();
                    if (ps.Length == 1 && ps[0].ParameterType == arg) return all[i];
                }
            }
            catch { }
            return null;
        }

        
        private static string TruncateTo(object choices, object paths, object positions, int target)
        {
            string bad = null;
            bad = TrimOne(choices, target) ?? bad;
            bad = TrimOne(paths, target) ?? bad;
            bad = TrimOne(positions, target) ?? bad;
            return bad;
        }

        private static string TrimOne(object list, int target)
        {
            if (list == null) return "列表为 null，无法截断";
            try
            {
                var t = list.GetType();
                var remove = t.GetMethod("RemoveAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                         null, new[] { typeof(int) }, null);
                if (remove == null) return t.Name + " 没有 RemoveAt(Int32)，无法截断";
                int guard = 0;
                while (Reflect.Count(list) > target && guard++ < 64)
                    remove.Invoke(list, new object[] { Reflect.Count(list) - 1 });
                int left = Reflect.Count(list);
                return left == target ? null : t.Name + " 截断后仍是 " + left + "（期望 " + target + "）";
            }
            catch (Exception e) { return "截断抛异常 " + e.GetType().Name + ": " + e.Message; }
        }

        
        
        

        







        private static bool ResolveRuntime(Assembly asm, bool verbose)
        {
            if (_mMenus.Count == T14.HandlerTypeNames.Length && _mAdd != null) return true;

            var miss = new System.Collections.Generic.List<string>();
            _tManager = Reflect.FindType(asm, "VeinsRuntimeManager");
            if (_tManager == null) miss.Add("VeinsRuntimeManager");
            _tRunner = Reflect.FindType(asm, "FlowRunner");
            if (_tRunner == null) miss.Add("FlowRunner");
            _tChoice = Reflect.FindType(asm, "Choice");
            if (_tChoice == null) miss.Add("Choice");
            _tFragment = Reflect.FindType(asm, "FlowDialogueFragmentData");
            if (_tFragment == null) miss.Add("FlowDialogueFragmentData");
            
            
            
            _tInstruction = Reflect.FindType(asm, "FlowInstructionData");
            if (_tInstruction == null) miss.Add("FlowInstructionData");

            _tGathered = null;
            if (_tRunner != null)
            {
                try { _tGathered = _tRunner.GetNestedType("GatheredChoices", BindingFlags.Public | BindingFlags.NonPublic); }
                catch { }
                if (_tGathered == null) miss.Add("FlowRunner+GatheredChoices");
            }

            
            _mAdd = null;
            if (_tGathered != null)
            {
                _mAdd = Reflect.FindMethod(_tGathered, "Add", 3);
                if (_mAdd == null) miss.Add("GatheredChoices.Add(3 参)");
            }

            
            
            
            _mMenus.Clear();
            _patchedTypeNames.Clear();
            var handlerMiss = new List<string>();
            for (int hi = 0; hi < T14.HandlerTypeNames.Length; hi++)
            {
                string tn = T14.HandlerTypeNames[hi];
                var tHandler = Reflect.FindType(asm, tn);
                if (tHandler == null) { handlerMiss.Add(tn + "：类型解析不到"); continue; }
                if (!string.Equals(tHandler.Name, tn, StringComparison.Ordinal))
                { handlerMiss.Add(tn + "：解析到的是 " + tHandler.Name); continue; }

                MethodInfo hit = null;
                MethodInfo[] ms = Reflect.FindMethods(tHandler, "OnConversationResponseMenu");
                for (int i = 0; i < ms.Length; i++)
                {
                    ParameterInfo[] ps;
                    try { ps = ms[i].GetParameters(); } catch { continue; }
                    if (ps.Length != 1) continue;
                    var pt = ps[0].ParameterType;
                    if (!pt.IsGenericType) continue;     
                    var ga = pt.GetGenericArguments();
                    if (ga.Length != 1) continue;
                    if (!string.Equals(ga[0].Name, "Choice", StringComparison.Ordinal)) continue;
                    hit = ms[i];
                    break;
                }
                if (hit == null) { handlerMiss.Add(tn + ".OnConversationResponseMenu(List<Choice>)"); continue; }
                _mMenus.Add(hit);
                _patchedTypeNames.Add(hit.DeclaringType != null ? hit.DeclaringType.Name : tn);
            }
            if (_mMenus.Count == 0)
                miss.Add("三个 handler 的 OnConversationResponseMenu(List<Choice>)");
            else if (verbose && handlerMiss.Count > 0 && _log != null)
                _log.LogWarning("[OI][t1v4][resolve] ⚠ 有 handler 面解析不到（其余照挂，不是整体降级）："
                                + string.Join("、", handlerMiss.ToArray()));

            if (miss.Count > 0)
            {
                _resolveWhy = "缺 " + string.Join("、", miss.ToArray());
                if (verbose && _log != null)
                    _log.LogWarning("[OI][t1v4][resolve] 4.0.0 类型面不全：" + _resolveWhy);
                return false;
            }
            if (verbose && _log != null)
                _log.LogInfo("[OI][t1v4][resolve] ✔ 类型面齐了：补丁目标=" + PatchedTypeNames
                             + "（" + _mMenus.Count + "/" + T14.HandlerTypeNames.Length + " 类）"
                             + "｜Add=" + _mAdd.Name + "(" + DescribeParams(_mAdd) + ")"
                             + "｜Choice=" + (_tChoice.IsValueType ? "struct" : "class"));
            _resolveWhy = null;
            return true;
        }

        private static string DescribeWriteFace()
        {
            if (_mode == null) return "?";
            string m;
            try { m = _mode(); } catch { m = "?"; }
            var norm = T14.NormalizeMode(m);
            if (norm == T14.UiMode) return "ui（⚠ 历史路线 C：只改 UI ⇒ soft-lock，仅供复现）";
            if (norm == T14.EngineMode) return "engine（GatheredChoices.Add）";
            return "?（[T1] Mode400=\"" + (m ?? "") + "\" 不认识 ⇒ 注入会被拒绝）";
        }

        private static string DescribeParams(MethodInfo m)
        {
            if (m == null) return "?";
            var ps = m.GetParameters();
            var parts = new string[ps.Length];
            for (int i = 0; i < ps.Length; i++) parts[i] = ps[i].ParameterType.Name;
            return string.Join(", ", parts);
        }

        private static string SafeTypeName(object o)
        {
            try { return o == null ? "null" : o.GetType().FullName; } catch { return "?"; }
        }

        private static void LogRefused(string why)
        {
            if (_log != null) _log.LogWarning("[OI][t1v4][inject] ✘ 放弃写入：" + why + "（宁可不加，也不留半截）");
        }

        private static void LogPlan(T14Plan plan, T14Env env, int n, object handlerInstance)
        {
            if (_log == null) return;

            bool isCriterion = plan.Verdict == T14Verdict.Inject
                               || plan.Verdict == T14Verdict.AlreadyInjected
                               || (plan.Verdict == T14Verdict.Refused && T14.QuickWhitelist(env.NodeIds));
            
            
            bool first = _menuLines == 0;
            if (!isCriterion && !first)
            {
                if (_menuLines >= T14.MenuLogCap) return;   
            }
            _menuLines++;

            string instType = "?";
            try { instType = handlerInstance == null ? "null" : handlerInstance.GetType().Name; } catch { }

            string line = "[OI][t1v4][menu] " + T14.VerdictTag(plan.Verdict)
                          
                          
                          
                          + " type=" + (env.HandlerType ?? "?")
                          + " inst=" + instType
                          + " n=" + n
                          + " ids=" + T14.FmtIds(env.NodeIds)
                          + "｜" + plan.Why;

            if (plan.Verdict == T14Verdict.NotOurs)
            {
                if (first) _log.LogInfo(line + "｜（本进程第一条菜单：补丁确实被调到过）");
                else _log.LogDebug(line);
            }
            else if (plan.Verdict == T14Verdict.Refused) _log.LogWarning(line);
            else _log.LogInfo(line);
        }
    }
}
