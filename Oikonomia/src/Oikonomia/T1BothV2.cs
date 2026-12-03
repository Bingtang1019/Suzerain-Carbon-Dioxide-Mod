























using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwnerT1V2 = "Oikonomia.T1BothV2";

        

        
        
        
        
        
        
        
        
        
        
        private static int _t1v2LogLines;            
        private const int T1v2LogCap = 120;
        private static bool _t1v2LogCapNotified;
        private static int _t1v2LogDropped;
        private static int _t1v2LogDropReportNext = 500;

        private static int _t1v2KeyLogLines;         
        private const int T1v2KeyLogCap = 600;
        private static bool _t1v2KeyCapNotified;
        private static int _t1v2KeyDropped;
        private static int _t1v2KeyDropReportNext = 500;

        





        private static bool IsKeyLog(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return false;
            return msg.IndexOf("[v2][decision]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][vars]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][swap]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][stage1]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][stage2]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][build]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][rejoin]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][scope]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][install]", StringComparison.Ordinal) >= 0;
        }
        
        private static string _t1v2LastScreen = "";
        
        private static bool _t1v2Stage1Added;
        
        private static bool _t1v2Stage2Added;
        





        private static bool _t1v2SwapDone;

        
        
        
        
        
        
        
        
        
        private static readonly HashSet<int> _t1v2OwnConvs = new HashSet<int>();

        
        
        
        
        
        
        
        private static object _t1v2Handler;
        
        private static object _t1v2OursStage1;
        
        private static object _t1v2OursStage2;

        
        
        
        
        internal static void InstallT1BothV2(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                
                DialogueInjector.LogInfo = _log.LogInfo;
                DialogueInjector.LogWarn = _log.LogWarning;
                DialogueInjector.LogError = _log.LogError;

                var t = Reflect.FindType(asm, "ConversationHandler");
                if (t == null)
                {
                    miss++;
                    _log.LogError("[OI][t1][v2][install] ✘✘ 找不到 ConversationHandler ⇒ v2 **一个挂点都没挂上**"
                        + "（回退：[T1] Engine=legacy 或 [T1] Enabled=false）");
                    return;
                }

                int hit = 0;

                
                
                
                
                int nMenu = 0;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != "OnConversationResponseMenu" || m.GetParameters().Length != 1) continue;
                    try
                    {
                        
                        
                        
                        
                        BusPreCtl(harmony, BusOwnerT1V2, m, BusPrioT1Control, ctx =>
                        {
                            object a0 = BusArg(ctx, 0);
                            Pre_T1MenuSwapV2(ctx.Instance, ref a0);   
                            ctx.Args[0] = a0;                        
                        });
                        
                        BusPost(harmony, BusOwnerT1V2, m, BusPrioT1Post,
                            ctx => Post_T1MenuV2(ctx.Instance, BusArg(ctx, 0)));
                        nMenu++;
                        _log.LogInfo("[OI][t1][v2][install] 菜单 Prefix(换数组·主)＋Postfix(退路) 挂上 ✓ ⇒ " + t.Name
                            + ".OnConversationResponseMenu(" + m.GetParameters()[0].ParameterType.Name + ")");
                    }
                    catch (Exception e)
                    {
                        _log.LogError("[OI][t1][v2][install] ✘✘ 菜单 Prefix/Postfix 挂载失败：" + e.GetType().Name + " — " + Short(e.Message));
                    }
                }
                if (nMenu > 0) { ok++; hit++; }
                else
                {
                    miss++;
                    _log.LogError("[OI][t1][v2][install] ✘✘ **菜单补丁未挂上**（OnConversationResponseMenu(1 参数) 不存在或签名不同）"
                        + " ⇒ v2 不生效");
                }

                
                int nClick = 0;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != "OnResponseClick" || m.GetParameters().Length != 1) continue;
                    try
                    {
                        
                        
                        
                        BusPreRo(harmony, BusOwnerT1V2, m, BusPrioT1Observe,
                            ctx => Pre_T1ClickV2(ctx.Instance, BusArg(ctx, 0)));
                        nClick++;
                        _log.LogInfo("[OI][t1][v2][install] 点击 Prefix 挂上 ✓ ⇒ " + t.Name + ".OnResponseClick("
                            + m.GetParameters()[0].ParameterType.Name + ")");
                    }
                    catch (Exception e)
                    {
                        _log.LogError("[OI][t1][v2][install] ✘✘ 点击 Prefix 挂载失败：" + e.GetType().Name + " — " + Short(e.Message));
                    }
                }
                if (nClick > 0) { ok++; hit++; }
                else
                {
                    miss++;
                    _log.LogError("[OI][t1][v2][install] ✘✘ **点击 Prefix 未挂上**（OnResponseClick(1 参数) 不存在）"
                        + " ⇒ 变量不会写（开工标记缺失）");
                }

                
                
                
                
                
                
                
                
                
                try
                {
                    var pmT = Reflect.FindType(asm, "PersistenceManager");
                    if (pmT == null)
                    {
                        miss++;
                        _log.LogError("[OI][t1][v2][install] ✘✘ 找不到 PersistenceManager ⇒ 落盘前补写未挂"
                            + "（旗仍可能在轮末被重置）");
                    }
                    else
                    {
                        int nPersist = 0;
                        foreach (var m in pmT.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                        {
                            if (m == null || m.Name != "AppendVariableData" || m.GetParameters().Length != 1) continue;
                            try
                            {
                                
                                
                                
                                BusPreRo(harmony, BusOwnerT1V2, m, BusPrioT1Observe,
                                    ctx => Pre_T1PersistFlush(ctx.Instance));
                                nPersist++;
                                _log.LogInfo("[OI][t1][v2][install] 落盘前补写 Prefix 挂上 ✓ ⇒ PersistenceManager.AppendVariableData("
                                    + m.GetParameters()[0].ParameterType.Name + ")");
                            }
                            catch (Exception e)
                            {
                                _log.LogError("[OI][t1][v2][install] ✘✘ AppendVariableData 挂载失败：" + e.GetType().Name
                                    + " — " + Short(e.Message));
                            }
                        }
                        if (nPersist > 0) { ok++; hit++; }
                        else { miss++; _log.LogError("[OI][t1][v2][install] ✘✘ AppendVariableData(1 参数) 未找到 ⇒ 落盘前补写未挂"); }
                    }
                }
                catch (Exception e)
                {
                    miss++;
                    _log.LogError("[OI][t1][v2][install] ✘✘ 落盘前补写安装异常：" + e.GetType().Name + " — " + Short(e.Message));
                }

                
                var tx = T1TextsFromCfg();
                string symonJoined; var specs = T1Flow.BuildChainSpecs(tx, out symonJoined);
                _log.LogInfo("[OI][t1][v2][install] ★ Engine=v2 ⇒ 菜单 1 Prefix(换数组·主)＋1 Postfix(退路) ＋ 点击 1 Prefix"
                    + "（共挂上 " + hit + "｜旧 b0/b1/b2/t1ask 四个补丁**未安装**）｜回退：cfg [T1] Engine=legacy");
                _log.LogInfo("[OI][t1][v2][install] 链规格 = " + specs.Length + " 条 ｜ 说话人：旁白=" + T1Flow.ActorNarration
                    + " 莉亚斯=" + T1Flow.ActorLileas + " 格斯=" + T1Flow.ActorGus + " 西蒙=" + T1Flow.ActorSymon
                    + " ｜ 选项文字=[" + tx.OptionText + "]"
                    + " ｜ 西蒙两句 " + (string.IsNullOrEmpty(symonJoined) ? "**都为空 ⇒ 只建 3 条**" : "已拼成 1 条"));
                _log.LogInfo("[OI][t1][v2][install] 节点文案只写 fields[\"en\"] / Menu Text en"
                    + "（★ current* 四写兼容开关 WriteCurrentCompat=" + (DialogueInjector.WriteCurrentCompat ? "true" : "false") + "）");
                _log.LogInfo("[OI][t1][v2][install] ★ v2 **不读** [T1] HookMenu/HookText/HookClick/HookAsk/HookPrefix 这五个逐钩子开关"
                    + "（它只有一条路，没有可隔离的第二条 ✓）；需要逐钩子隔离或对照 ⇒ 改 [T1] Engine=legacy");
                if (DialogueInjector.WriteCurrentCompat)
                    _log.LogWarning("[OI][t1][v2][install] ⚠ DialogueInjector.WriteCurrentCompat=true ⇒ 仍会四写 current*（★ 与任务要求相反，只因排查需要才开）");
            }
            catch (Exception e)
            {
                miss++;
                _log.LogError("[OI][t1][v2] ✘✘ 安装异常（已吞，不影响游戏）：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static bool Pre_T1MenuSwapV2(object __instance, ref object __0)
        {
            _t1v2SwapDone = false;
            try
            {
                if (!EconomyConfig.T1BothOn) return true;
                if (__instance == null || __0 == null) return true;

                int arr = ArrayLen(__0);
                if (arr <= 0) return true;                      

                string[] items = ItemTexts(__0, arr);
                var tx = T1TextsFromCfg();

                
                
                
                
                
                
                
                var content = T1Flow.ClassifyContent(items, CfgTargetTokens(), CfgAskToken(), AskEnabledCfg());
                var scope = (content.Kind == T1ScreenKind.None)
                    ? T1Scope.NotResolved()          
                    : ScopeOfMenu(__0);
                var cls = T1Flow.Gate(content, scope);

                
                
                
                
                
                
                if (_t1v2WantsHighwayScript && !_t1v2HighwayScripted)
                {
                    int scripted = 0;
                    for (int i = 0; i < arr; i++)
                    {
                        try
                        {
                            object r = IndexN(__0, i);
                            object de = r == null ? null : Reflect.Prop(r, "destinationEntry");
                            if (de == null) continue;
                            string t0 = DialogueInjector.EntryField(de, "Title");
                            if (t0 != null && t0.IndexOf("Progress_Highway", StringComparison.Ordinal) >= 0) { scripted++; continue; }
                            string nv = (string.IsNullOrEmpty(t0) ? "" : t0 + " ")
                                + "AddTokenStatus(\"Sordland_City_Lachaven\", \"Progress_Highway\");";
                            string why;
                            bool ok = DialogueInjector.SetEntryField(de, "Title", nv, out why);
                            string back = DialogueInjector.EntryField(de, "Title") ?? "";
                            Info("[OI][t1][v2][script] 选项 #" + i + " 追加公路指令：写入=" + ok
                                + " 回读含=" + back.Contains("Progress_Highway")
                                + (string.IsNullOrEmpty(why) ? "" : "｜" + why));
                            scripted++;
                        }
                        catch (Exception e) { Err("[OI][t1][v2][script] #" + i + " 异常：" + e.GetType().Name); }
                    }
                    if (scripted > 0) _t1v2HighwayScripted = true;
                    Info("[OI][t1][v2][script] 本轮菜单已给 " + scripted + "/" + arr + " 个选项挂上公路指令");
                }

                if (cls.Kind == T1ScreenKind.None) return true;  

                
                
                
                
                
                
                
                
                string wantText = cls.IsStage1 ? tx.OptionText : tx.AskOption;
                if (MenuHasOurs(items, wantText))
                {
                    Info("[OI][t1][v2][sync] 本次数组里已含我们那一项（arr=" + arr + "，文本命中）⇒ 不重复塞 ✓");
                    return true;
                }

                object first = IndexN(__0, 0);
                if (first == null) { Err("[OI][t1][v2][swap] ✘✘ 第 0 项取不到 ⇒ 不换数组（交回 Postfix）"); return true; }
                object de0 = Reflect.Prop(first, "destinationEntry");
                if (de0 == null) { Err("[OI][t1][v2][swap] ✘✘ 第 0 项 destinationEntry 为 null ⇒ 不换数组（交回 Postfix）"); return true; }
                int convId = ReadInt(de0, "conversationID", -1);
                int tplId = ReadInt(de0, "id", -1);
                if (convId < 0 || tplId < 0)
                {
                    Err("[OI][t1][v2][swap] ✘✘ 模板条目 conv/id 读不到（conv=" + convId + " id=" + tplId + "）⇒ 不换数组");
                    return true;
                }

                bool stage1 = cls.IsStage1;
                object ours = stage1
                    ? BuildStage1Ours(first, de0, convId, tplId, tx, cls)
                    : BuildStage2Ours(first, de0, convId, tplId, tx, cls);
                if (ours == null) return true;                  

                object newArr = MakeLongerArray(__0, arr, ours);
                if (newArr == null) return true;                

                __0 = newArr;                                   
                _t1v2SwapDone = true;
                _t1v2Handler = __instance;
                if (stage1) { _t1v2Stage1Added = true; _t1v2OursStage1 = ours; }
                else { _t1v2Stage2Added = true; _t1v2OursStage2 = ours; }
                
                NoteOwnConversation(convId, stage1 ? "阶段一" : "阶段二");

                Info("[OI][t1][v2][swap] ★ 已替换 __0：" + arr + " → " + (arr + 1)
                    + "（我们的项在末尾）⇒ 第 " + (arr + 1) + " 项由**游戏自己**创建"
                    + " ⇒ YOU 复述 / 对话推进 / 索引 / 布局全是原生 ✓");
            }
            catch (Exception e)
            {
                _t1v2SwapDone = false;
                Err("[OI][t1][v2][swap] ✘✘ 数组替换异常（已吞，交回 Postfix）：" + e.GetType().Name + " — " + Short(e.Message));
            }
            return true;    
        }

        






        private static object MakeLongerArray(object arr, int n, object extra)
        {
            try
            {
                var tyA = arr.GetType();
                object newArr = null;
                try { newArr = Activator.CreateInstance(tyA, new object[] { (long)(n + 1) }); }
                catch (Exception e) { Err("[OI][t1][v2][swap] ✘✘ 新数组 ctor(Int64) 失败：" + e.GetType().Name); }
                if (newArr == null) return null;

                var setI = tyA.GetMethod("set_Item", new[] { typeof(int), extra.GetType() });
                if (setI == null) setI = tyA.GetMethod("set_Item", new[] { typeof(int), typeof(object) });
                if (setI == null)
                {
                    Err("[OI][t1][v2][swap] ✘✘ 找不到 set_Item(int," + extra.GetType().Name + ") ⇒ 放弃数组替换");
                    return null;
                }
                for (int i = 0; i < n; i++) setI.Invoke(newArr, new object[] { i, IndexN(arr, i) });
                setI.Invoke(newArr, new object[] { n, extra });

                object len = Reflect.Prop(newArr, "Length");
                Info("[OI][t1][v2][swap] 新数组回读 Length=" + (len == null ? "读失败 ✗" : len.ToString())
                    + "（期望 " + (n + 1) + "）");
                return newArr;
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][swap] ✘✘ 造新数组异常：" + e.GetType().Name + " — " + Short(e.Message));
                return null;
            }
        }

        
        
        
        












        private static void Post_T1MenuV2(object __instance, object __0)
        {
            try
            {
                if (!EconomyConfig.T1BothOn) return;

                if (__instance == null)
                {
                    Err("[OI][t1][v2][screen] ✘✘ handler 为 null ⇒ **菜单未建立**（第 1 种情形）⇒ 本屏不追加");
                    return;
                }
                if (__0 == null)
                {
                    Err("[OI][t1][v2][screen] ✘✘ 选项数组为 null ⇒ **菜单未建立**（第 2 种情形）⇒ 本屏不追加");
                    return;
                }

                
                
                
                
                if (_t1v2SwapDone)
                {
                    _t1v2SwapDone = false;
                    
                    int nAfter = ArrayLen(__0);
                    int uiAfter = ListCount(Reflect.Prop(__instance, "instantiatedResponses"));
                    if (nAfter > 0 && uiAfter >= nAfter)
                        Info("[OI][t1][v2][swap] ✓ 数组替换生效：__0 现有 " + nAfter + " 项，游戏已建 "
                            + uiAfter + " 个按钮 ⇒ YOU 复述与推进都是原生");
                    else
                        Err("[OI][t1][v2][swap] ✘✘ 数组替换**没长出来**：__0=" + nAfter + " 项但游戏只建了 "
                            + uiAfter + " 个按钮 ⇒ 这一屏没有第三项（下一轮改用 CreateResponse 退路）");
                    return;
                }

                int arr = ArrayLen(__0);
                if (arr < 0)
                {
                    Err("[OI][t1][v2][screen] ✘✘ 选项数组 Length 读不到（类型=" + __0.GetType().Name
                        + "）⇒ 无法判定本屏 ⇒ 不追加");
                    return;
                }
                if (arr == 0)
                {
                    Err("[OI][t1][v2][screen] ✘✘ 本屏 0 个选项 ⇒ **菜单未建立**（第 3 种情形）⇒ 不追加");
                    return;
                }

                
                
                
                string[] items = ItemTexts(__0, arr);
                var tx = T1TextsFromCfg();
                var content = T1Flow.ClassifyContent(items, CfgTargetTokens(), CfgAskToken(), AskEnabledCfg());
                var scope = (content.Kind == T1ScreenKind.None)
                    ? T1Scope.NotResolved()
                    : ScopeOfMenu(__0);
                var cls = T1Flow.Gate(content, scope);

                string key = (__instance.GetHashCode().ToString()) + "|" + arr + "|" + T1Flow.Short(items.Length > 0 ? items[0] : "");
                bool fresh = (key != _t1v2LastScreen);
                if (fresh)
                {
                    _t1v2LastScreen = key;
                    Info("[OI][t1][v2][screen] 本屏 items=" + arr + " 首项=\"" + T1Flow.Short(items.Length > 0 ? items[0] : "")
                        + "\" ｜ " + cls.Describe()
                        + " ｜ instantiatedResponses=" + ListCount(Reflect.Prop(__instance, "instantiatedResponses"))
                        + " ｜ 已追加过(阶段1/2)=" + _t1v2Stage1Added + "/" + _t1v2Stage2Added);
                }

                if (cls.Kind == T1ScreenKind.None) return;   

                
                
                string wantPost = cls.IsStage1 ? tx.OptionText : tx.AskOption;
                if (MenuHasOurs(items, wantPost))
                {
                    Info("[OI][t1][v2][sync] 本次数组里已含我们那一项（arr=" + arr + "，文本命中）⇒ 本屏不重复追加 ✓");
                    return;
                }
                if (Reflect.Prop(__instance, "instantiatedResponses") == null)
                {
                    Err("[OI][t1][v2][screen] ⚠ instantiatedResponses 取不到 ⇒ 无法确认菜单是否已建"
                        + " ⇒ 仍然用游戏自己的 CreateResponse 试（成败由追加后的回读判定）");
                }

                
                object first = IndexN(__0, 0);
                if (first == null)
                {
                    Err("[OI][t1][v2][screen] ✘✘ 第 0 项 response 取不到 ⇒ 没有模板可克隆 ⇒ 不追加");
                    return;
                }
                object de0 = Reflect.Prop(first, "destinationEntry");
                if (de0 == null)
                {
                    Err("[OI][t1][v2][screen] ✘✘ 第 0 项的 destinationEntry 为 null"
                        + " ⇒ **没有落点条目可当模板**（第 4 种情形）⇒ 本屏不追加");
                    return;
                }
                int convId = ReadInt(de0, "conversationID", -1);
                int tplId = ReadInt(de0, "id", -1);
                if (convId < 0 || tplId < 0)
                {
                    Err("[OI][t1][v2][screen] ✘✘ 模板条目的 conversationID/id 读不到（conv=" + convId + " id=" + tplId
                        + "）⇒ 不追加");
                    return;
                }

                if (!_t1v2SwapDone)
                {
                    if (cls.IsStage1)
                    {
                        object ours = BuildStage1Ours(first, de0, convId, tplId, tx, cls);
                        if (ours != null && AppendResponseV2(__instance, ours, arr, nameof(T1BothClickV2), "阶段一"))
                        {
                            _t1v2Stage1Added = true;
                            
                            NoteOwnConversation(convId, "阶段一(退路)");
                        }
                    }
                    else
                    {
                        object ours = BuildStage2Ours(first, de0, convId, tplId, tx, cls);
                        if (ours != null && AppendResponseV2(__instance, ours, arr, nameof(T1AskClickV2), "阶段二"))
                        {
                            _t1v2Stage2Added = true;
                            NoteOwnConversation(convId, "阶段二(退路)");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][menu] ✘✘ 异常（已吞，不影响游戏）：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        
        private static object BuildStage1Ours(object first, object de0, int convId, int tplId,
            T1Texts tx, T1Classify cls)
        {
            Info("[OI][t1][v2][stage1] ★ 目标屏（" + cls.Why + "，命中第 " + cls.HitAt + " 项）⇒ 开始注入 4 条链");

            string symonJoined;
            var specs = T1Flow.BuildChainSpecs(tx, out symonJoined);
            if (specs.Length == 0 || string.IsNullOrEmpty(specs[0].Text))
            {
                Err("[OI][t1][v2][stage1] ✘✘ cfg 的 [T1] BothLine 为空 ⇒ 没有台词可播 ⇒ 本屏不追加"
                    + "（改 cfg 那一行即可，不用重编译）");
                return null;
            }

            
            
            
            
            
            
            
            
            
            
            int rejoinId = tplId;
            try
            {
                object links = Reflect.Prop(de0, "outgoingLinks");
                int ln = ListCount(links);
                if (ln > 0)
                {
                    object l0 = IndexN(links, 0);
                    if (l0 != null)
                    {
                        int d = ReadInt(l0, "destinationDialogueID", -1);
                        if (d >= 0) rejoinId = d;
                    }
                }
            }
            catch (Exception e) { Err("[OI][t1][v2][stage1] ⚠ 取接回点出边异常（退回模板条目）：" + e.GetType().Name); }

            
            
            
            int railScript = DialogueInjector.FindEntryByTitleContains(convId, "AddTokenStatus", "Progress_Railway");
            int hiScript = DialogueInjector.FindEntryByTitleContains(convId, "AddTokenStatus", "Progress_Highway");
            Info("[OI][t1][v2][stage1] script 节点定位：公路 id=" + hiScript + " 铁路 id=" + railScript);
            if (hiScript >= 0 && railScript >= 0)
            {
                
                string howRw;
                bool rw = DialogueInjector.RewireFirstLink(convId, hiScript, railScript, out howRw);
                Info("[OI][t1][v2][stage1] 改写公路 script 节点出边 -> 铁路：" + rw + "｜" + howRw);
                if (rw) { railScript = hiScript; }   
            }
            if (railScript >= 0)
            {
                rejoinId = railScript;
                Info("[OI][t1][v2][stage1] ★ 接回点改为原版铁路 script 节点 id=" + railScript + " => 游戏自己执行 AddTokenStatus(Holsord,Progress_Railway)");
            }
            else
            {
                Err("[OI][t1][v2][stage1] ⚠ 会话里找不到铁路 script 节点 => 仍接回 (" + convId + "," + rejoinId + ")（施工不会自己挂上）");
            }
            var rejoin = InjectRejoin.Fixed(convId, rejoinId);
            string rjHow = "选项节点(" + convId + "," + tplId + ")的下一跳 Fixed(" + convId + "," + rejoinId
                + ")（★ 接回选项节点本身会回到菜单，实测会重问）";

            var oc = DialogueInjector.Inject(convId, tplId, de0, specs, rejoin, "t1chain");
            if (!AssertOutcomeV2(oc, specs, "t1chain", rjHow)) return null;

            
            
            
            
            
            
            try
            {
                string t0 = DialogueInjector.EntryField(de0, "Title");
                Info("[OI][t1][v2][exp] 原版选项节点 Title 原值=\"" + T1Flow.Short(t0) + "\"");
                if (!string.IsNullOrEmpty(t0) && t0.IndexOf("AddTokenStatus", StringComparison.Ordinal) >= 0)
                {
                    if (t0.IndexOf("Progress_Railway", StringComparison.Ordinal) >= 0)
                    {
                        Info("[OI][t1][v2][exp] 原版 Title 已含 Progress_Railway ⇒ 无需追加");
                    }
                    else
                    {
                        string t1v = t0 + " AddTokenStatus(\"Sordland_City_Holsord\",\"Progress_Railway\");";
                        string whyExp;
                        bool okExp = DialogueInjector.SetEntryField(de0, "Title", t1v, out whyExp);
                        string backExp = DialogueInjector.EntryField(de0, "Title");
                        Info("[OI][t1][v2][exp] ★ 已给原版节点追加铁路指令：写入=" + okExp
                            + " 回读含Railway=" + (backExp != null && backExp.IndexOf("Progress_Railway", StringComparison.Ordinal) >= 0)
                            + (string.IsNullOrEmpty(whyExp) ? "" : "｜" + whyExp)
                            + " ⇒ 若接下来存档出现 Progress_Railway ⇒ 游戏读 Title（只是不读我们插入的节点）");
                    }
                }
                else
                {
                    Info("[OI][t1][v2][exp] ⚠ 原版选项节点的 Title **不含** AddTokenStatus ⇒ 原版不是把施工指令写在这里"
                        + " ⇒ 子代理那条『Title 是脚本位』的结论可疑，本实验无效");
                }
            }
            catch (Exception e) { Err("[OI][t1][v2][exp] ✘ 判别实验异常：" + e.GetType().Name + " — " + Short(e.Message)); }

            
            
            
            
            HopDump(oc.PrimaryDb, convId, tplId, 2, "接回点");

            
            string why;
            object ours = BuildResponseV2(first, oc.Entry, tx.OptionText, out why);
            if (ours == null)
            {
                Err("[OI][t1][v2][stage1] ✘✘ " + why + " ⇒ **中止**（宁可没有第三项，也不要一个写着别人的字、"
                    + "却给两个项目拨款的项）");
                return null;
            }

            Info("[OI][t1][v2][stage1] 我们那一项已造好（落点=链首 id=" + ReadInt(oc.Entry, "id", -1)
                + " ｜ 链 " + specs.Length + " 条 ｜ 接回=" + rjHow + "）");
            return ours;
        }

        
        private static object BuildStage2Ours(object first, object de0, int convId, int tplId,
            T1Texts tx, T1Classify cls)
        {
            bool econ = false;
            try { econ = IsTrue(T1Flow.EconEducatedVar); } catch { econ = false; }
            Info("[OI][t1][v2][stage2] ★ 目标屏（" + cls.Why + "，命中第 " + cls.HitAt + " 项）⇒ 注入西蒙那句"
                + " ｜ 经济学=" + (econ ? "有" : "无") + " ⇒ " + T1Flow.DescribeAskCompose(tx, econ));

            
            var specs = T1Flow.BuildAskSpecs(tx, econ);
            if (specs.Length < 2 || string.IsNullOrEmpty(specs[specs.Length - 1].Text))
            {
                Err("[OI][t1][v2][stage2] ✘✘ cfg 的 [T1Ask] Simon 为空 ⇒ 没有台词可播 ⇒ 本屏不追加");
                return null;
            }

            string rjHow;
            var rejoin = ResolveRejoinV2(convId, out rjHow);
            var oc = DialogueInjector.Inject(convId, tplId, de0, specs, rejoin, "t1ask");
            if (!AssertOutcomeV2(oc, specs, "t1ask", rjHow)) return null;

            string why;
            object ours = BuildResponseV2(first, oc.Entry, tx.AskOption, out why);
            if (ours == null)
            {
                Err("[OI][t1][v2][stage2] ✘✘ " + why + " ⇒ 中止");
                return null;
            }
            Info("[OI][t1][v2][stage2] 提问项已造好（落点=西蒙节点 id=" + ReadInt(oc.Entry, "id", -1)
                + " ｜ 接回=" + rjHow + "）");
            return ours;
        }

        
        
        
        





        private static object BuildResponseV2(object first, object destinationEntry, string text, out string why)
        {
            why = "";
            try
            {
                object firstFt = Reflect.Prop(first, "formattedText");
                object ft = null;
                string ftHow = "none";

                
                if (firstFt != null)
                {
                    var t = firstFt.GetType();
                    foreach (var mm in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                    {
                        if (mm.Name != "Parse") continue;
                        var ps = mm.GetParameters();
                        if (ps.Length != 2 || ps[0].ParameterType != typeof(string)) continue;
                        try { ft = mm.Invoke(null, new object[] { text, null }); } catch { ft = null; }
                        if (ft == null)
                        {
                            try
                            {
                                var p1 = ps[1].ParameterType;
                                var elem = p1.IsArray ? p1.GetElementType() : null;
                                object emptyArr = elem == null ? null : Array.CreateInstance(elem, 0);
                                ft = mm.Invoke(null, new object[] { text, emptyArr });
                            }
                            catch { ft = null; }
                        }
                        if (ft != null) { ftHow = "FormattedText.Parse ✓"; break; }
                    }

                    
                    if (ft == null)
                    {
                        try { ft = Activator.CreateInstance(t, new[] { firstFt }); ftHow = "拷贝构造 + 改 text"; } catch { ft = null; }
                    }
                    if (ft == null)
                    {
                        try { ft = Activator.CreateInstance(t); ftHow = "无参构造 + 改 text"; } catch { ft = null; }
                    }
                }
                if (ft == null) { why = "文本对象造不出来（FormattedText.Parse / 拷贝构造 / 无参构造 三级都失败）"; return null; }

                bool wroteText = Reflect.SetPropOrField(ft, "text", text);
                string back = Convert.ToString(Reflect.Prop(ft, "text"));
                if (string.IsNullOrEmpty(back) || back != text)
                {
                    why = "FormattedText.text 写不进（写入=" + wroteText + " 回读=\"" + T1Flow.Short(back) + "\"）";
                    return null;
                }

                
                object ours = null;
                try { ours = Activator.CreateInstance(first.GetType(), new object[] { ft, destinationEntry, true }); }
                catch (Exception e)
                {
                    why = "Response 克隆失败（ctor(FormattedText, DialogueEntry, bool)）：" + e.GetType().Name;
                    return null;
                }
                if (ours == null) { why = "Response 克隆返回 null"; return null; }

                Reflect.SetPropOrField(ours, "destinationEntry", destinationEntry);
                object backDe = Reflect.Prop(ours, "destinationEntry");
                if (backDe == null || !DialogueInjector.SameNative(backDe, destinationEntry))
                {
                    
                    int wantId = ReadInt(destinationEntry, "id", -1);
                    int gotId = ReadInt(backDe, "id", -2);
                    if (wantId < 0 || gotId != wantId)
                    {
                        why = "Response.destinationEntry 回读不符（期望 id=" + wantId + " 读到 id=" + gotId + "）";
                        return null;
                    }
                }

                why = "文本=" + ftHow + "（\"" + T1Flow.Short(text) + "\"）｜ 落点 id=" + ReadInt(destinationEntry, "id", -1);
                return ours;
            }
            catch (Exception e)
            {
                why = "造 Response 异常：" + e.GetType().Name + " — " + Short(e.Message);
                return null;
            }
        }

        



        private static bool AppendResponseV2(object handler, object ours, int index, string callbackName, string stage)
        {
            try
            {
                MethodInfo cr = null;
                foreach (var m in handler.GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m.Name != "CreateResponse") continue;
                    if (m.GetParameters().Length != 3) continue;
                    cr = m; break;
                }
                if (cr == null)
                {
                    Err("[OI][t1][v2][" + stage + "] ✘✘ **菜单建不起来**：`ConversationHandler.CreateResponse(Response,int,UnityAction)` 取不到"
                        + " ⇒ 本屏不追加（★ 这是「菜单未建立」的第 5 种情形：没有 UI 工厂）");
                    return false;
                }

                object uiList = Reflect.Prop(handler, "instantiatedResponses");
                int uiBefore = ListCount(uiList);
                object cont = Reflect.Prop(handler, "responseContainer");
                int childBefore = ChildCount(cont);
                if (cont == null)
                    Err("[OI][t1][v2][" + stage + "] ⚠ responseContainer 取不到 ⇒ 新项可能挂不上（仍然试，成败看下面的回读）");

                string cbHow;
                object cb = BuildUnityActionFor(typeof(EconomyPatches).GetMethod(callbackName,
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public), out cbHow);

                try
                {
                    cr.Invoke(handler, new object[] { ours, index, cb });
                    Info("[OI][t1][v2][" + stage + "] 已调游戏自己的 CreateResponse(ours, index=" + index + ", " + cbHow + ") ✓");
                }
                catch (Exception e)
                {
                    Err("[OI][t1][v2][" + stage + "] ✘✘ CreateResponse 抛异常：" + e.GetType().Name + " — " + Short(e.Message));
                    return false;
                }

                
                int uiAfter = ListCount(Reflect.Prop(handler, "instantiatedResponses"));
                int childAfter = ChildCount(Reflect.Prop(handler, "responseContainer"));
                bool grew = (uiList == null) || (uiAfter == uiBefore + 1);
                string line = "[OI][t1][v2][" + stage + "] 回读 UI：instantiatedResponses " + uiBefore + " → " + uiAfter
                    + "（期望 +1）｜ 容器 child " + childBefore + " → " + childAfter;
                if (grew)
                {
                    
                    _t1v2Handler = handler;
                    if (callbackName == nameof(T1BothClickV2)) _t1v2OursStage1 = ours;
                    else if (callbackName == nameof(T1AskClickV2)) _t1v2OursStage2 = ours;
                    Info(line + " ⇒ ✓（已记下点击上下文：ours=有 · handler=有）");
                    return true;
                }
                Err(line + " ⇒ ✘✘ **追加后 UI 没长出来**：CreateResponse 调用了但没登记新项"
                    + "（判据来自 调查-IL2CPP元数据…md §2：`instantiatedResponses` 是「已实例化的 UI 清单」）");
                return false;
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][" + stage + "] ✘✘ 追加异常（已吞）：" + e.GetType().Name + " — " + Short(e.Message));
                return false;
            }
        }

        
        
        
        






        private static bool Pre_T1ClickV2(object __instance, object __0)
        {
            try
            {
                if (!EconomyConfig.T1BothOn) return true;
                if (__0 == null) return true;

                string txt = "";
                try
                {
                    var ft = Reflect.Prop(__0, "formattedText");
                    if (ft != null) txt = Convert.ToString(Reflect.Prop(ft, "text")) ?? "";
                }
                catch { }

                var tx = T1TextsFromCfg();
                bool isOursS1 = _t1v2Stage1Added && !string.IsNullOrEmpty(tx.OptionText)
                                && txt.IndexOf(tx.OptionText, StringComparison.OrdinalIgnoreCase) >= 0;
                bool isOursS2 = _t1v2Stage2Added && !string.IsNullOrEmpty(tx.AskOption)
                                && txt.IndexOf(tx.AskOption, StringComparison.OrdinalIgnoreCase) >= 0;

                if (!isOursS1 && !isOursS2)
                {
                    Info("[OI][t1][v2][click] 非我们的项 ⇒ 放行 ✓（文本=\"" + T1Flow.Short(txt) + "\"）");
                    return true;
                }

                
                
                
                
                
                
                int clickConv = ClickConvId(__0);
                if (clickConv < 0)
                {
                    Info("[OI][t1][v2][click] ★ 场次身份取不到（destinationEntry.conversationID 读不到）"
                        + " ⇒ **fail-closed：不写任何变量**（文本=\"" + T1Flow.Short(txt) + "\"）");
                    return true;
                }
                if (!_t1v2OwnConvs.Contains(clickConv))
                {
                    Info("[OI][t1][v2][click] ★ 场次不认：conv=" + clickConv + " 不在凭证表（本进程已认："
                        + OwnConvsBrief() + "）⇒ **不写任何变量**（文本=\"" + T1Flow.Short(txt) + "\"）");
                    return true;
                }

                Info("[OI][t1][v2][click] ★ 我们的项被点击（" + (isOursS1 ? "阶段一" : "阶段二") + "）⇒ 写开工标记后放行 ✓"
                    + "（场次 conv=" + clickConv + " 已认）");

                if (isOursS1)
                {
                    
                    
                    
                    _t1v2PlayerChoseOurs = true;
                    
                    _t1v2PendingBoth = true;
                    _t1v2WantsHighwayScript = true;
                    Info("[OI][t1][v2][click] 已记下「两条都开工」意向 ⇒ 本轮结算时落盘"
                        + "（★ 点击期写入会被游戏的轮末批量写覆盖，见 2026-11-11 存档实证）");
                    
                    
                    CommitDecisionV2("点击");
                }
                else Info("[OI][t1][v2][click] 阶段二不写任何变量（只播西蒙那句）✓");
                return true;
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][click] ✘✘ 异常（放行）：" + e.GetType().Name + " — " + Short(e.Message));
                return true;
            }
        }

        





        
        
        
        
        
        private static bool _t1v2PendingBoth;
        
        private static bool _t1v2HighwayScripted;
        

        private static bool _t1v2WantsHighwayScript;
        









        private static bool _t1v2PlayerChoseOurs;
        
        private static bool _t1v2DecisionSkipLogged;
        private static bool _t1v2DecisionCommitted;
        private static bool _t1v2BuildEnsured;
        
        private static object _t1v2Persist;
        private static bool _t1v2PersistLogged;

        
















        private static void CommitDecisionV2(string trigger)
        {
            try
            {
                if (_t1v2DecisionCommitted) return;

                
                bool okVar = RunInstant("BaseGame.Decision_Turn01_InfrastructureProject_Invest = true;");
                bool backVar = false;
                try { backVar = IsTrue("BaseGame.Decision_Turn01_InfrastructureProject_Invest"); } catch { }
                
                
                
                Info("[OI][t1][v2][decision] 触发=" + trigger + "｜② 选项变量 Invest 写入=" + okVar + "｜回读=" + backVar
                    + "（★ 本行只报 ② Lua 变量，**不代表**决策已落账 —— ① entityUpdates 见下条 [decision] 行）");

                
                bool ok = false; string how; string howSrc = null;
                try
                {
                    var t = ResolveTypeSimple("PersistenceManager");
                    if (t == null) how = "找不到 PersistenceManager 类型";
                    else
                    {
                        var m = t.GetMethod("AddEntityUpdate",
                            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static,
                            null, new[] { typeof(string), typeof(string), typeof(string) }, null);
                        if (m == null) how = "找不到 AddEntityUpdate(String,String,String)";
                        else
                        {
                            object inst = null;
                            if (!m.IsStatic)
                            {
                                var pi = t.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                                if (pi != null) { try { inst = pi.GetValue(null); } catch { } }
                                if (inst == null)
                                {
                                    var fi = t.GetField("instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                                    if (fi != null) { try { inst = fi.GetValue(null); } catch { } }
                                }
                            }
                            if (!m.IsStatic && inst == null)
                            {
                                
                                inst = FindSceneComponent("PersistenceManager");
                            }
                            
                            
                            
                            
                            
                            
                            
                            if (!m.IsStatic && inst == null && _t1v2Persist != null)
                            {
                                inst = _t1v2Persist;
                                howSrc = "落盘前缀缓存的活实例";
                            }
                            if (!m.IsStatic && inst == null) how = "需要实例但找不到单例，且场景里也没有 PersistenceManager 组件";
                            else
                            {
                                m.Invoke(m.IsStatic ? null : inst, new object[] { "Turn01_Decision_InfrastructureProject", "IsDone", "True" });
                                ok = true;
                                how = (m.IsStatic ? "static" : "instance") + (howSrc == null ? "" : "／" + howSrc);
                            }
                        }
                    }
                }
                catch (Exception e) { how = e.GetType().Name + " — " + Short(e.Message); }

                if (ok)
                {
                    _t1v2DecisionCommitted = true;
                    Info("[OI][t1][v2][decision] ★ 已记 entityUpdates：(\"Turn01_Decision_InfrastructureProject\", \"IsDone\", \"True\") via " + how
                        + " ⇒ 游戏应认为该决策已做出（★ 若面板仍重问 ⇒ 见未证#2：可能要补 EntityHelper.ApplyEntityUpdates）");
                    Info("[OI][t1][v2][decision] 内存回读（未证#2 判据）：" + ReadPanelIsDone());
                }
                else
                {
                    Err("[OI][t1][v2][decision] ✘✘ 决策落账没写成功：" + how
                        + " ⇒ 同一个决策很可能仍被重问第二次");
                }
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][decision] ✘✘ 落账异常：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        







        private static void Pre_T1PersistFlush(object __instance)
        {
            try
            {
                
                
                if (__instance != null) _t1v2Persist = __instance;
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                if (__instance != null)
                {
                    var verdict = T1PersistGuard.Decide(_t1v2PlayerChoseOurs, _t1v2DecisionCommitted);
                    if (T1PersistGuard.ShouldCommit(verdict))
                    {
                        CommitDecisionV2("落盘重试");
                    }
                    else if (verdict == T1CommitVerdict.PlayerNeverChose && !_t1v2DecisionSkipLogged)
                    {
                        
                        
                        _t1v2DecisionSkipLogged = true;
                        Info("[OI][t1][v2][decision] 落盘前置检查：" + T1PersistGuard.Why(verdict)
                            + "｜⇒ 本次及后续存档都**不写** BaseGame.Decision_Turn01_InfrastructureProject_Invest"
                            + "（★ 玩家之后真点了我们那一项，下一条 [decision] 会出现在点击之后，且带 触发=点击）");
                    }
                }
                
                
                
                
                if (__instance != null) FlushPendingBoth(-1);
                
                if (__instance != null) EconomyPatches.ApplyWealthNow();
                if (__instance != null) EnsureBuildTokens(-1);
                
                
                
                
                
                Regions214.PersistReflush();   
                
                
                if (__instance != null) FirstMegaTurn(-1);
                if (!_t1v2PersistLogged)
                {
                    _t1v2PersistLogged = true;
                    Info("[OI][t1][v2][vars] ★ AppendVariableData Prefix **首次触发**（B2/B3 判据）：实例="
                        + (__instance == null ? "null ✘" : "有 ✓") + " ⇒ 落盘入口" + (__instance == null ? "不可用" : "可用"));
                }
                if (!_t1v2PendingBoth) return;
                Info("[OI][t1][v2][vars] ★ 落盘前补写（AppendVariableData Prefix）⇒ 这次存档一定带上这 4 个旗");
                FlushPendingBoth(-1);
            }
            catch (Exception e) { Err("[OI][t1][v2][vars] ✘✘ 落盘前补写异常：" + e.GetType().Name); }
        }

        








        private static object FindSceneComponent(string typeName)
        {
            try
            {
                var t = ResolveTypeSimple(typeName);
                if (t == null) return null;
                var uoT = ResolveTypeSimple("UnityEngine.Object") ?? ResolveTypeSimple("Object");
                if (uoT == null) return null;
                var m = uoT.GetMethod("FindObjectsOfType", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                var arr = m == null ? null : m.Invoke(null, new object[] { t }) as Array;
                if (arr == null || arr.Length == 0)
                {
                    var m2 = uoT.GetMethod("FindObjectsOfTypeAll", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                    arr = m2 == null ? null : m2.Invoke(null, new object[] { t }) as Array;
                }
                if (arr == null) return null;
                foreach (var o in arr) if (o != null) return o;
                return null;
            }
            catch { return null; }
        }

        





        internal static void EnsureBuildTokens(int turn)
        {
            try
            {
                if (_t1v2BuildEnsured) return;
                if (!EconomyConfig.T1BothOn) return;
                if (!IsTrue("BaseGame.Turn01_InT_Investment_Highway")) return;
                if (!IsTrue("BaseGame.Turn01_InT_Investment_Railway")) return;
                _t1v2BuildEnsured = true;


                
                

                
                
                
                
                
                
                
                bool okE = ApplyBuildEntityUpdates(turn);
                Info("[OI][t1][v2][build] 每回合自检：两条开工旗都为真 ⇒ 施工改走实体更新管道 ok=" + okE
                    + "（turn=" + turn + "）");
            }
            catch (Exception e) { Err("[OI][t1][v2][build] ✘ 自检异常：" + e.GetType().Name); }
        }

        





        private static bool ApplyBuildEntityUpdates(int turn)
        {
            try
            {
                var euT = ResolveTypeSimple("EntityUpdate");
                if (euT == null) { Err("[OI][t1][v2][build] ✘✘ 找不到 EntityUpdate 类型"); return false; }
                var helperT = ResolveTypeSimple("EntityHelper");
                if (helperT == null) { Err("[OI][t1][v2][build] ✘✘ 找不到 EntityHelper 类型"); return false; }

                MethodInfo apply = null;
                foreach (var m in helperT.GetMethods(BindingFlags.Public | BindingFlags.Static))
                {
                    if (m == null || m.Name != "ApplyEntityUpdates" || m.GetParameters().Length != 1) continue;
                    apply = m; break;
                }
                if (apply == null) { Err("[OI][t1][v2][build] ✘✘ 找不到 EntityHelper.ApplyEntityUpdates(1 参数)"); return false; }

                var ctor = euT.GetConstructor(new[] { typeof(string), typeof(string), typeof(string) });
                if (ctor == null) { Err("[OI][t1][v2][build] ✘✘ EntityUpdate 没有 (string,string,string) 构造"); return false; }

                var listT = apply.GetParameters()[0].ParameterType;
                object list = Activator.CreateInstance(listT);
                if (list == null) { Err("[OI][t1][v2][build] ✘✘ 造不出 " + listT.Name); return false; }
                var addM = listT.GetMethod("Add");
                if (addM == null) { Err("[OI][t1][v2][build] ✘✘ " + listT.Name + " 没有 Add"); return false; }

                object o1 = ctor.Invoke(new object[] { "Sordland_City_Lachaven", "StatusEffect_4", "Progress_Highway" });
                object o2 = ctor.Invoke(new object[] { "Sordland_City_Holsord", "StatusEffect_5", "Progress_Railway" });
                addM.Invoke(list, new[] { o1 });
                addM.Invoke(list, new[] { o2 });

                apply.Invoke(null, new[] { list });
                Info("[OI][t1][v2][build] ★ ApplyEntityUpdates 已调：Lachaven/StatusEffect_4=Progress_Highway ｜ "
                    + "Holsord/StatusEffect_5=Progress_Railway（turn=" + turn + "）");
                return true;
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][build] ✘✘ ApplyEntityUpdates 失败：" + e.GetType().Name + " — " + Short(e.Message));
                return false;
            }
        }

        private static string ReadPanelIsDone()
        {
            try
            {
                var panelT = ResolveTypeSimple("DecisionPanel");
                if (panelT == null) return "取不到 DecisionPanel 类型";
                var uoT = ResolveTypeSimple("UnityEngine.Object") ?? ResolveTypeSimple("Object");
                if (uoT == null) return "取不到 UnityEngine.Object 类型";

                Array arr = null;
                var m = uoT.GetMethod("FindObjectsOfType", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                if (m != null) { try { arr = m.Invoke(null, new object[] { panelT }) as Array; } catch { } }
                if (arr == null || arr.Length == 0)
                {
                    var m2 = uoT.GetMethod("FindObjectsOfTypeAll", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                    if (m2 != null) { try { arr = m2.Invoke(null, new object[] { panelT }) as Array; } catch { } }
                }
                if (arr == null || arr.Length == 0) return "场景里找不到 DecisionPanel（此刻没开决策页）";

                var sb = new StringBuilder();
                int n = 0;
                foreach (var p in arr)
                {
                    if (p == null) continue;
                    n++;
                    if (n > 3) break;
                    object dd = Reflect.Prop(p, "currentDecisionData");
                    if (dd == null) { sb.Append("｜面板#").Append(n).Append(" currentDecisionData=null"); continue; }
                    string name = Convert.ToString(Reflect.Prop(dd, "NameInDatabase"));
                    object done = Reflect.Prop(dd, "IsDone");
                    object enabled = Reflect.Prop(dd, "IsEnabled");
                    sb.Append("｜面板#").Append(n).Append(" name=").Append(T1Flow.Short(name))
                      .Append(" IsDone=").Append(done == null ? "读不到" : (Convert.ToBoolean(done) ? "**True ✓**" : "**False ✘**"))
                      .Append(" IsEnabled=").Append(enabled == null ? "读不到" : Convert.ToString(enabled));
                }
                return n == 0 ? "面板数组全 null" : sb.ToString();
            }
            catch (Exception e) { return "回读异常：" + e.GetType().Name + " — " + Short(e.Message); }
        }

        
        internal static void FlushPendingBoth(int turn)
        {
            if (!_t1v2PendingBoth) return;
            _t1v2PendingBoth = false;
            Info("[OI][t1][v2][vars] ★ 本轮结算：补写「两条都开工」4 个变量（turn=" + turn
                + "｜点击时记意向、此处落盘 ⇒ 不会被轮末批量写覆盖）");
            try { WriteBothStartedV2(); }
            catch (Exception e) { Err("[OI][t1][v2][vars] ✘✘ 补写异常：" + e.GetType().Name); }
        }

        private static void WriteBothStartedV2()
        {
            string[] vars =
            {
                "BaseGame.Turn01_InT_Investment_Highway",
                "BaseGame.Turn01_InT_Investment_Railway",
                "BaseGameSupport.Journal_Turn01_PickedHighway",
                "BaseGameSupport.Journal_Turn01_PickedRailway",
            };
            int okN = 0;
            for (int i = 0; i < vars.Length; i++)
            {
                string lua = "Variable[\"" + vars[i] + "\"] = true;";
                bool ran = RunInstant(lua);
                bool back = false;
                try { back = IsTrue(vars[i] + " == true"); } catch { back = false; }
                if (back) okN++;
                string line = "[OI][t1][v2][vars] " + vars[i] + "：写入=" + (ran ? "ok" : "失败") + " 回读=" + (back ? "true ✓" : "false ✘");
                if (back) Info(line); else Err(line + "（★ 该变量没写成 ⇒ 「两条都算开工」不成立）");
            }
            Info("[OI][t1][v2][vars] ★ 汇总：" + okN + "/" + vars.Length + " 个变量回读为 true"
                + (okN == vars.Length ? " ⇒ 两条都算开工 ✓" : " ⇒ ✘✘ 未全绿，见上面逐条 ✘ 行"));

            
            
            
            
            
            
            
            
            bool p1 = RunInstant("Variable[\"BaseGame.Policy_Economy_HighwayProject\"] = true;");
            bool p2 = RunInstant("Variable[\"BaseGame.Policy_Economy_RailwayProject\"] = true;");
            bool b1 = false, b2 = false;
            try { b1 = IsTrue("BaseGame.Policy_Economy_HighwayProject"); } catch { }
            try { b2 = IsTrue("BaseGame.Policy_Economy_RailwayProject"); } catch { }
            Info("[OI][t1][v2][build] 政策旗 Highway=" + (b1 ? "true ✓" : "false ✘") + "(写" + p1 + ")"
                + " Railway=" + (b2 ? "true ✓" : "false ✘") + "(写" + p2 + ")");

            bool t1 = RunInstant("AddTokenStatus(\"Sordland_City_Lachaven\", \"Progress_Highway\");");
            bool t2 = RunInstant("AddTokenStatus(\"Sordland_City_Holsord\", \"Progress_Railway\");");
            Info("[OI][t1][v2][build] 施工挂载：Lachaven+Progress_Highway 调用=" + t1
                + " ｜ Holsord+Progress_Railway 调用=" + t2
                + "（★ 到「城市 Token」面板确认两条进度条都在）");
        }

        
        
        
        








        private static InjectRejoin ResolveRejoinV2(int convId, out string how)
        {
            how = "TextAnchorNext(谈判将于今年年中开始)";
            try
            {
                var cands = DialogueInjector.DatabaseCandidates(convId);
                for (int i = 0; i < cands.Count; i++)
                {
                    if (cands[i] == null || !cands[i].HasConv) continue;
                    object db = cands[i].Db;
                    object conv = DialogueInjector.GetConversation(db, convId);
                    if (conv == null) continue;
                    object list = Reflect.Prop(conv, "dialogueEntries");
                    int n = ListCount(list);
                    object byText = null;
                    for (int k = 0; k < n; k++)
                    {
                        object e = IndexN(list, k);
                        if (e == null) continue;
                        string aid = DialogueInjector.EntryField(e, "Articy Id");
                        if (!string.IsNullOrEmpty(aid) && string.Equals(aid.Trim(), "0x010000000002EF9A", StringComparison.OrdinalIgnoreCase))
                        {
                            int id = ReadInt(e, "id", -1);
                            if (id >= 0)
                            {
                                how = "Fixed(Articy Id 0x010000000002EF9A ⇒ id=" + id + ")";
                                return InjectRejoin.Fixed(convId, id);
                            }
                        }
                        if (byText == null)
                        {
                            string t = DialogueInjector.NodeText(e);
                            if (!string.IsNullOrEmpty(t) && t.IndexOf("我已经决定了。", StringComparison.Ordinal) >= 0) byText = e;
                        }
                    }
                    if (byText != null)
                    {
                        int id = ReadInt(byText, "id", -1);
                        if (id >= 0)
                        {
                            how = "Fixed(文本「我已经决定了。」⇒ id=" + id + ")";
                            return InjectRejoin.Fixed(convId, id);
                        }
                    }
                }
                Info("[OI][t1][v2][rejoin] 未在库里认出「我已经决定了。」（Articy Id 与文本都试过）"
                    + " ⇒ 退回旧实现同款的文本锚点兜底：" + how);
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][rejoin] ✘ 解析接回点异常（退回文本锚点）：" + e.GetType().Name);
            }
            return InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8);
        }

        




        private static bool AssertOutcomeV2(InjectOutcome oc, InjectNodeSpec[] specs, string tag, string rjHow)
        {
            bool allOk = true;
            if (oc == null)
            {
                Err("[OI][t1][v2][" + tag + "] ✘✘ 注入层返回 null");
                return false;
            }
            
            if (!oc.Pass())
            {
                allOk = false;
                Err("[OI][t1][v2][" + tag + "] ✘✘ A1 注入总判定 FAIL ⇒ " + (oc.Summary ?? "") + "（★ 逐条看 [OI][inj] 的 ✘ 行）");
            }
            
            if (oc.NodesInPrimary != specs.Length)
            {
                allOk = false;
                Err("[OI][t1][v2][" + tag + "] ✘✘ A2 主库建了 " + oc.NodesInPrimary + " 条，期望 " + specs.Length + " 条");
            }
            
            object db = oc.PrimaryDb;
            for (int k = 0; k < oc.Entries.Count; k++)
            {
                object e = oc.Entries[k];
                if (e == null) { allOk = false; Err("[OI][t1][v2][" + tag + "] ✘✘ A3 第 " + k + " 条为 null"); continue; }

                string en = DialogueInjector.EntryField(e, "en");
                string want = k < specs.Length ? (specs[k].Text ?? "") : "";
                
                
                
                
                if (string.IsNullOrEmpty(en) || !SameNodeText(en, want))
                {
                    allOk = false;
                    Err("[OI][t1][v2][" + tag + "] ✘✘ A3 第 " + k + " 条 fields[\"en\"] 不符：读到=\"" + T1Flow.Short(en)
                        + "\" 期望=\"" + T1Flow.Short(want) + "\"（指南 §4.1：该句不会显示）");
                }

                object links = Reflect.Prop(e, "outgoingLinks");
                int ln = ListCount(links);
                if (ln != 1)
                {
                    allOk = false;
                    Err("[OI][t1][v2][" + tag + "] ✘✘ A4 第 " + k + " 条出边 " + ln + " 条（期望 1 条）");
                    continue;
                }
                object l0 = IndexN(links, 0);
                int selfId = ReadInt(e, "id", -1);
                int oConv = ReadInt(l0, "originConversationID", -1);
                int oId = ReadInt(l0, "originDialogueID", -1);
                int dConv = ReadInt(l0, "destinationConversationID", -1);
                int dId = ReadInt(l0, "destinationDialogueID", -1);
                if (oId != selfId || oConv != ReadInt(e, "conversationID", -1))
                {
                    allOk = false;
                    Err("[OI][t1][v2][" + tag + "] ✘✘ A5 第 " + k + " 条出边 origin=(" + oConv + "," + oId
                        + ") ≠ 自己(conv=" + ReadInt(e, "conversationID", -1) + ", id=" + selfId + ")");
                }
                
                object dest = DialogueInjector.LookupEntry(db, dConv, dId);
                if (dest == null)
                {
                    allOk = false;
                    Err("[OI][t1][v2][" + tag + "] ✘✘ A6 第 " + k + " 条的落点 (" + dConv + "," + dId
                        + ") 在库里**查不到** ⇒ 播到这句对话会直接结束");
                }
                else
                {
                    string dt = DialogueInjector.NodeText(dest);
                    Info("[OI][t1][v2][" + tag + "] 链 [" + k + "] id=" + selfId + " → (" + dConv + "," + dId + ")"
                        + " \"" + T1Flow.Short(dt) + "\" ✓");
                }
            }
            
            if (!oc.TemplateUntouched)
            {
                allOk = false;
                Err("[OI][t1][v2][" + tag + "] ✘✘ A7 模板条目**被污染**（原版台词可能被改）");
            }
            
            
            
            
            
            
            
            bool usable = specs.Length > 0 && oc.Entry != null
                          && (oc.Reused || oc.NodesInPrimary == specs.Length);
            if (!usable)
            {
                Err("[OI][t1][v2][" + tag + "] ✘✘ **结构不可用**（落点=" + (oc.Entry == null ? "null" : "有")
                    + " 主库条数=" + oc.NodesInPrimary + "/" + specs.Length + " 复用=" + oc.Reused
                    + "）⇒ 本屏不追加");
            }
            Info("[OI][t1][v2][" + tag + "] 断言汇总：注入=" + (oc.Pass() ? "PASS" : "FAIL")
                + " 断言 ✓" + oc.AssertOk + "/✘" + oc.AssertFail + " ｜ 接回=" + rjHow
                + " ｜ 报告=" + (allOk ? "全部通过 ✓" : "有条目不符（**不阻断**，见上面 ✘ 行）")
                + " ｜ 功能=" + (usable ? "可用 ✓" : "否决 ✘✘"));
            return usable;
        }

        


        private static void HopDump(object db, int convId, int id, int depth, string tag)
        {
            try
            {
                if (db == null) { Info("[OI][t1][v2][hop] " + tag + " 库为空 ⇒ 无法追踪"); return; }
                HopDumpRec(db, convId, id, depth, tag, 0);
            }
            catch (Exception e) { Err("[OI][t1][v2][hop] ✘ 追踪异常：" + e.GetType().Name); }
        }

        private static void HopDumpRec(object db, int convId, int id, int depth, string tag, int level)
        {
            object e = DialogueInjector.LookupEntry(db, convId, id);
            if (e == null) { Info("[OI][t1][v2][hop] " + tag + " " + level + "跳 (" + convId + "," + id + ") ⇒ **库里查不到**"); return; }
            Info("[OI][t1][v2][hop] " + tag + " " + level + "跳 (" + convId + "," + id + ") 正文=\""
                + T1Flow.Short(DialogueInjector.NodeText(e)) + "\" actor=" + ReadInt(e, "ActorID", -1));
            if (level >= depth) return;
            object links = Reflect.Prop(e, "outgoingLinks");
            int n = ListCount(links);
            if (n <= 0) { Info("[OI][t1][v2][hop] " + tag + " " + level + "跳 无出边 ⇒ 对话在此结束"); return; }
            for (int i = 0; i < n && i < 4; i++)
            {
                object l = IndexN(links, i);
                if (l == null) continue;
                int dc = ReadInt(l, "destinationConversationID", -1);
                int di = ReadInt(l, "destinationDialogueID", -1);
                HopDumpRec(db, dc, di, depth, tag, level + 1);
            }
        }

        




        private static bool SameNodeText(string a, string b)
        {
            return string.Equals(NormQuotes(a), NormQuotes(b), StringComparison.Ordinal);
        }

        private static string NormQuotes(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length);
            bool lastSpace = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '“': case '”': case '「': case '」': case '『': case '』': c = '"'; break;
                    case '‘': case '’': c = '\''; break;
                }
                if (char.IsWhiteSpace(c))
                {
                    if (lastSpace) continue;
                    lastSpace = true;
                    sb.Append(' ');
                    continue;
                }
                lastSpace = false;
                sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        
        
        
        
        
        
        
        
        private static void T1BothClickV2()
        {
            try
            {
                Info("[OI][t1][v2][click] 按钮 UnityAction 被调用（阶段一）⇒ 写开工标记 + 交回游戏推进");
                WriteBothStartedV2();
            }
            catch (Exception e) { Err("[OI][t1][v2][click] ✘✘ 写变量异常：" + e.GetType().Name); }
            AdvanceViaGame(_t1v2OursStage1, "阶段一");
        }

        private static void T1AskClickV2()
        {
            Info("[OI][t1][v2][click] 按钮 UnityAction 被调用（阶段二）⇒ 交回游戏推进");
            AdvanceViaGame(_t1v2OursStage2, "阶段二");
        }

        






        private static void AdvanceViaGame(object ours, string stage)
        {
            object h = _t1v2Handler;
            if (h == null || ours == null)
            {
                Err("[OI][t1][v2][click] ✘✘ " + stage + "无法交回游戏：handler=" + (h == null ? "null" : "有")
                    + " ours=" + (ours == null ? "null" : "有") + " ⇒ 这一下**不会**让剧情前进");
                return;
            }

            MethodInfo m = null;
            try
            {
                foreach (var mm in h.GetType().GetMethods(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (mm == null || mm.Name != "OnResponseClick") continue;
                    if (mm.GetParameters().Length != 1) continue;
                    m = mm; break;
                }
            }
            catch (Exception e) { Err("[OI][t1][v2][click] ✘✘ 找 OnResponseClick 异常：" + e.GetType().Name); }

            if (m == null)
            {
                Err("[OI][t1][v2][click] ✘✘ " + stage + "交回游戏失败：找不到 ConversationHandler.OnResponseClick(1 参数)"
                    + " ⇒ 这一下**不会**让剧情前进（改成 [T1] Engine=legacy 可回退）");
                return;
            }

            try
            {
                m.Invoke(h, new[] { ours });
                Info("[OI][t1][v2][click] " + stage + "已调游戏自己的 OnResponseClick(ours) ✓ ⇒ 剧情应继续");
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][click] ✘✘ " + stage + "调 OnResponseClick 抛异常：" + e.GetType().Name
                    + " — " + Short(e.Message) + " ⇒ 这一下**不会**让剧情前进");
            }
        }

        






        private static string QuoteOption(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            try { if (EconomyConfig.T1QuoteOptions != null && !EconomyConfig.T1QuoteOptions.Value) return s; }
            catch { }
            char c = s[0];
            if (c == '"' || c == '“' || c == '「' || c == '『' || c == '《') return s;
            return "\"" + s + "\"";
        }

        
        
        
        
        private static T1Texts T1TextsFromCfg()
        {
            var t = new T1Texts();
            try
            {
                t.BothLine = CfgT1("T1BothLine", "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。");
                t.OptionText = QuoteOption(CfgT1("OptionText", "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。"));
                t.Lileas = CfgT1("T1ChainLileas", "“感谢上帝，我就知道你是个明白事理的人。”");
                t.Gus = CfgT1("T1ChainGus", "“这是个了不起的选择，总统先生。”");
                t.Symon = CfgT1("T1ChainSymon", "“谈判将于今年年中开始，您可以将合同授予您选择的公司。”");
                t.Symon2 = CfgT1("T1ChainSymon2", "“我们估计，如果每一步都能顺利完成，工程将在两年内完成。”");
                t.AskOption = QuoteOption(CfgT1("T1AskOption", "如果我们设法追加预算，能否同时启动两个项目？"));
                t.AskSimon = CfgT1("T1AskSimon", "“事实上，当然可以，但那样一来所付出的预算很可能将同我们所需的成果不匹配。”");
                t.AskSimonEcon = CfgT1("T1AskSimonEcon", "“这很有魄力。”");
                var gap = EconomyConfig.T1AskSimonEconGap;
                t.AskSimonEconGap = gap == null ? 1 : gap.Value;
            }
            catch (Exception e) { Err("[OI][t1][v2][cfg] ✘ cfg 取值异常（用内置默认）：" + e.GetType().Name); }
            return t;
        }

        private static bool AskEnabledCfg()
        {
            try { return EconomyConfig.T1AskEnabled == null || EconomyConfig.T1AskEnabled.Value; }
            catch { return false; }
        }

        
        private static string CfgTargetTokens()
        {
            try { return EconomyConfig.T1TargetText == null ? "" : (EconomyConfig.T1TargetText.Value ?? ""); }
            catch { return ""; }
        }

        
        private static string CfgAskToken()
        {
            try { return EconomyConfig.T1AskToken == null ? "" : (EconomyConfig.T1AskToken.Value ?? ""); }
            catch { return ""; }
        }

        
        private static int ArrayLen(object arr)
        {
            try
            {
                var v = Reflect.Prop(arr, "Length");
                if (v != null) return Convert.ToInt32(v);
                v = Reflect.Prop(arr, "Count");
                if (v != null) return Convert.ToInt32(v);
            }
            catch { }
            return -1;
        }

        
        
        
        
        

        










        private static T1Scope ScopeOfMenu(object arr)
        {
            object first = null;
            try { first = IndexN(arr, 0); } catch { first = null; }
            object de0 = first == null ? null : Reflect.Prop(first, "destinationEntry");
            int convId = de0 == null ? -1 : ReadInt(de0, "conversationID", -1);

            bool known = (de0 != null && convId >= 0);
            bool credentialed = known && _t1v2OwnConvs.Contains(convId);

            int vanilla = 0, ours = 0, scanned = 0, dbs = 0;
            string sample = "";
            if (known && !credentialed)
                DialogueInjector.ScanT1Anchors(convId, out vanilla, out ours, out scanned, out dbs, out sample);

            var scope = T1Flow.ResolveScope(known, convId, vanilla, ours, credentialed, scanned);

            
            
            
            
            Info("[OI][t1][v2][scope] " + (scope.Allows ? "✓ 认这场对话" : "✘ 不认这场对话")
                + "：" + scope.Describe()
                + (known && !credentialed ? "（库 " + dbs + " 套" + (sample.Length == 0 ? "" : "｜锚点例：" + sample) + "）" : ""));
            return scope;
        }

        



        private static void NoteOwnConversation(int convId, string stage)
        {
            if (convId < 0) return;
            if (_t1v2OwnConvs.Add(convId))
                Info("[OI][t1][v2][scope] ★ 会话入账 conv=" + convId + "（" + stage
                    + " 注入成功）⇒ 此后本会话直接认（不必再扫锚点）");
        }

        
        private static string OwnConvsBrief()
        {
            try
            {
                if (_t1v2OwnConvs.Count == 0) return "无";
                var sb = new StringBuilder();
                foreach (var c in _t1v2OwnConvs)
                {
                    if (sb.Length > 0) sb.Append(',');
                    sb.Append(c);
                }
                return sb.ToString();
            }
            catch { return "?"; }
        }

        




        private static int ClickConvId(object response)
        {
            try
            {
                object de = response == null ? null : Reflect.Prop(response, "destinationEntry");
                return de == null ? -1 : ReadInt(de, "conversationID", -1);
            }
            catch { return -1; }
        }

        







        private static bool MenuHasOurs(string[] items, string want)
        {
            if (items == null || string.IsNullOrEmpty(want)) return false;
            for (int i = 0; i < items.Length; i++)
            {
                string it = items[i];
                if (string.IsNullOrEmpty(it)) continue;
                if (it.IndexOf(want, StringComparison.Ordinal) >= 0) return true;
            }
            return false;
        }

        private static string[] ItemTexts(object arr, int n)
        {
            var outp = new string[n < 0 ? 0 : n];
            for (int i = 0; i < outp.Length; i++)
            {
                try
                {
                    object it = IndexN(arr, i);
                    object ft = it == null ? null : Reflect.Prop(it, "formattedText");
                    object t = ft == null ? null : (Reflect.Prop(ft, "text") ?? Reflect.Prop(ft, "Text"));
                    outp[i] = t == null ? "" : t.ToString();
                }
                catch { outp[i] = ""; }
            }
            return outp;
        }

        private static int ReadInt(object obj, string name, int dflt)
        {
            try
            {
                var v = Reflect.Prop(obj, name);
                return v == null ? dflt : Convert.ToInt32(v);
            }
            catch { return dflt; }
        }

        
        
        private static void Info(string msg)
        {
            try
            {
                if (IsKeyLog(msg))
                {
                    EmitCapped("判据行", msg, T1v2KeyLogCap,
                        ref _t1v2KeyLogLines, ref _t1v2KeyCapNotified, ref _t1v2KeyDropped, ref _t1v2KeyDropReportNext);
                    return;
                }
                EmitCapped("高频行（screen/click/menu）", msg, T1v2LogCap,
                    ref _t1v2LogLines, ref _t1v2LogCapNotified, ref _t1v2LogDropped, ref _t1v2LogDropReportNext);
            }
            catch { }
        }

        





        private static void EmitCapped(string tag, string msg, int cap,
            ref int used, ref bool notified, ref int dropped, ref int reportNext)
        {
            if (used >= cap)
            {
                dropped++;
                if (!notified)
                {
                    notified = true;
                    _log.LogWarning("[OI][t1][v2][throttle] ★ " + tag + " 已达上限 " + cap
                        + " ⇒ 后续同类不再记录（★ 这不等于「没发生」：丢弃量会按 500/1000/2000… 逐级报数）");
                    return;
                }
                if (dropped >= reportNext)
                {
                    int n = dropped;
                    reportNext *= 2;
                    _log.LogWarning("[OI][t1][v2][throttle] " + tag + " 已累计丢弃 " + n + " 条（上限 " + cap + "）");
                }
                return;
            }
            used++;
            _log.LogInfo(msg);
        }

        private static void Err(string msg)
        {
            
            
            
            try { _log.LogError(msg); }
            catch { }
        }
    }
}
