









































using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using Suzerain.Shared;
using Oikonomia.PagedDecision;

namespace Oikonomia
{
    



    internal static class PagedDecisionInject
    {
        
        internal const string BusOwner = "Oikonomia.PagedDecisionInject";

        



        private const int BusPrioInject = 130;
        private const int BusPrioRuntimeProbe = 110;

        private static readonly List<PatchSubscription> _busSubs = new List<PatchSubscription>();
        private static bool _mounted;
        private static ManualLogSource _log;

        
        private static bool _loggedPanel;
        private static bool _loggedPage;
        private static bool _loggedOptions;
        private static bool _loggedSummary;
        private static bool _loggedRuntime;

        
        private static int _basePanel = -1, _addedPanel;
        private static int _basePage = -1, _addedPage;
        
        private static bool _loggedOption;
        private static int _baseOption = -1, _addedOption;

        
        
        
        
        
        
        
        
        
        private static readonly AnnounceRound Round = new AnnounceRound();

        
        
        

        




        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log)
        {
            _log = log;
            
            
            
            
            if (!EconomyConfig.PagedDecisionInjectOn)
            {
                Suzerain.DiagKit.Diag.Ok("pageddecision.inject(off)");
                LogInfo(log, "[OI][paged] cfg [PagedDecision] Inject=false ⇒ 未挂载（不写任何表）");
                return;
            }
            try
            {
                if (_mounted) { LogInfo(log, "[OI][paged] already mounted, skip"); return; }
                if (harmony == null)
                {
                    Suzerain.DiagKit.Diag.Missing("pageddecision.inject", "harmony==null");
                    LogWarning(log, "[OI][paged] harmony 为 null，分页决策注入未挂载");
                    return;
                }

                var t = FindType(asm, "EntityDataManager");
                if (t == null)
                {
                    Suzerain.DiagKit.Diag.Missing("pageddecision.inject", "EntityDataManager not found");
                    LogWarning(log, "[OI][paged] EntityDataManager not found，分页决策注入未挂载");
                    return;
                }

                var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
                if (m == null)
                {
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    Suzerain.DiagKit.Diag.Missing("pageddecision.inject", "LoadDataFromTextAssets gone (4.0.0)");
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    System.Action<AnnounceTable> noteTable = table =>
                    {
                        Round.NoteInjectionRan();                 
                        Round.Set(table, AnnounceOutcome.Injected); 
                    };
                    
                    
                    
                    
                    
                    
                    Func<bool> injectGate = () => !CampaignGate.DataInjectionAllowed(CampaignMode.BaseOnly);
                    VeinsInject.Register(BusOwner, "PagedDecisionPanelData",
                        PagedDecisionInjectCore.PanelMarker, PagedDecisionContent.BuildPanelItems,
                        () => noteTable(AnnounceTable.Panel), injectGate);
                    VeinsInject.Register(BusOwner, "CarouselChoicePageData",
                        PagedDecisionInjectCore.PageMarker, PagedDecisionContent.BuildPageItems,
                        () => noteTable(AnnounceTable.Page), injectGate);
                    
                    
                    
                    
                    
                    VeinsInject.Register(BusOwner, "CarouselChoiceOptionData",
                        PagedDecisionContent.OptionNameAck, PagedDecisionContent.BuildOptionItems,
                        () => noteTable(AnnounceTable.Option), injectGate);
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    VeinsInject.AddAfterDataReady(() => TryShowAnnouncement(log));
                    LogWarning(log, "[OI][paged] LoadDataFromTextAssets 不存在（4.0.0）⇒ 改注册 VeinsInject 载荷"
                                    + "（3 张表：PagedDecisionPanelData / CarouselChoicePageData / CarouselChoiceOptionData，Route B）"
                                    + "；公告触发器订阅 VeinsInject.AfterDataReady"
                                    + "；三表判决由 OnApplied 逐表置位（Round.Set）");
                    return;
                }

                
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioInject, Pre_LoadData));
                _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioRuntimeProbe, Post_LoadData));

                _mounted = true;

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                try
                {
                    _gateSub = CampaignGate.OnConfirmed(v =>
                    {
                        try
                        {
                            LogInfo(_log, "[OI][paged][gate] 档位已确定 " + v
                                         + " ⇒ 公告由数据就绪点裁决（此处不弹：确定永远早于注入）"
                                         + " pending=" + _pendingShow
                                         
                                         
                                         
                                         
                                         
                                         + "（此刻早于注入 ⇒ 本轮注入结果尚未产生，此处不判）");
                        }
                        catch (Exception eg)
                        {
                            LogWarning(_log, "[OI][paged][gate] 订阅回调异常（已吞）：" + eg.GetType().Name);
                        }
                    });
                }
                catch (Exception eSub)
                {
                    LogWarning(log, "[OI][paged] 订阅闸门失败（不影响注入）：" + eSub.GetType().Name);
                }

                Suzerain.DiagKit.Diag.Ok("pageddecision.inject");
                LogInfo(log, "[OI][paged] mounted owner=" + BusOwner
                             + " panel=" + PagedDecisionInjectCore.PanelRoot
                             + " page=" + PagedDecisionInjectCore.PageRoot
                             + " optionTable=readonly(未写)"
                             + " prio=" + BusPrioInject + "/" + BusPrioRuntimeProbe);
            }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("pageddecision.inject", e.GetType().Name + ": " + e.Message);
                LogWarning(log, "[OI][paged] patch failed（本功能禁用，本体不受影响）："
                                + e.GetType().Name + ": " + e.Message);
            }
        }

        
        internal static void Dispose()
        {
            try
            {
                for (int i = 0; i < _busSubs.Count; i++)
                {
                    try { _busSubs[i].Dispose(); } catch { }
                }
                _busSubs.Clear();
                _mounted = false;
            }
            catch { }
        }

        
        
        

        



        private static void Pre_LoadData(PatchContext ctx)
        {
            string stage = "arg";
            try
            {
                object host = (ctx != null && ctx.Args != null && ctx.Args.Length > 0) ? ctx.Args[0] : null;
                if (host == null)
                {
                    
                    
                    
                    
                    LogWarning(_log, "[OI][paged][gate] " + CampaignGate.Describe()
                                   + " host=null（LoadDataFromTextAssets 的 __0 为空）"
                                   + " ⇒ 本轮不注入、不弹（待弹标记保留）");
                    return;
                }

                stage = "gate";
                
                
                
                
                
                
                
                
                
                
                
                
                bool injectAllowed = CampaignGate.DataInjectionAllowed(CampaignMode.BaseOnly);

                
                
                
                
                
                
                
                LogInfo(_log, "[OI][paged][gate] " + CampaignGate.Describe()
                             + " host=present mode=BaseOnly => "
                             + (injectAllowed ? "RUN（继续注入）" : "STOP（分页决策注入跳过）")
                             + (CampaignGate.NoLoadYet
                                ? " ｜冷启动：本进程尚未开始任何读档，数据表只在此时装载 ⇒ 必须注入"
                                : ""));
                if (!injectAllowed) return;

                stage = "inject";
                
                Round.NoteInjectionRan();
                PreInject(host, _log);
            }
            catch (Exception e)
            {
                LogError(_log, "[OI][paged][pre] stage=" + stage
                               + " 捕获异常（已吞，不阻断后续 prefix 与游戏加载）："
                               + e.GetType().Name + ": " + e.Message);
            }
        }

        


        internal static void PreInject(object host, ManualLogSource log)
        {
            try
            {
                if (host == null) return;

                
                
                
                var errs = PagedDecisionInjectCore.ValidateContent();
                if (errs != null && errs.Count > 0)
                {
                    LogError(log, "[OI][paged][contract] 拒绝注入 " + PagedDecisionInjectCore.PanelRoot
                                  + " / " + PagedDecisionInjectCore.PageRoot
                                  + " owner=OI errors=" + errs.Count + " :: " + string.Join(" | ", errs.ToArray()));
                    return;
                }

                
                string panelPayload = null, pagePayload = null;
                int nPanel = -1, nPage = -1;
                try
                {
                    var list = PagedDecisionContent.Panels();
                    panelPayload = PagedDecisionContent.BuildPanelItems();
                    nPanel = list == null ? -1 : list.Count;
                }
                catch (Exception e)
                {
                    LogError(log, "[OI][paged][panel][ROLLBACK] stage=builder wrote=false :: "
                                   + e.GetType().Name + ": " + e.Message);
                }
                try
                {
                    var list = PagedDecisionContent.Pages();
                    pagePayload = PagedDecisionContent.BuildPageItems();
                    nPage = list == null ? -1 : list.Count;
                }
                catch (Exception e)
                {
                    LogError(log, "[OI][paged][page][ROLLBACK] stage=builder wrote=false :: "
                                   + e.GetType().Name + ": " + e.Message);
                }

                string optionPayload = null;
                int nOption = -1;
                try
                {
                    var list = PagedDecisionContent.Options();
                    optionPayload = PagedDecisionContent.BuildOptionItems();
                    nOption = list == null ? -1 : list.Count;
                }
                catch (Exception e)
                {
                    LogError(log, "[OI][paged][option][ROLLBACK] stage=builder wrote=false :: "
                                   + e.GetType().Name + ": " + e.Message);
                }

                
                
                
                PdVerdict vPanel = InjectOne(host, log,
                    PagedDecisionInjectCore.PanelRoot, PagedDecisionInjectCore.PanelMarker,
                    PagedDecisionInjectCore.TagPanel, panelPayload, nPanel,
                    ref _loggedPanel, ref _basePanel, ref _addedPanel);
                Round.Set(AnnounceTable.Panel, Outcome(vPanel));

                PdVerdict vPage = InjectOne(host, log,
                    PagedDecisionInjectCore.PageRoot, PagedDecisionInjectCore.PageMarker,
                    PagedDecisionInjectCore.TagPage, pagePayload, nPage,
                    ref _loggedPage, ref _basePage, ref _addedPage);
                Round.Set(AnnounceTable.Page, Outcome(vPage));

                PdVerdict vOption = InjectOne(host, log,
                    PagedDecisionInjectCore.OptionRoot, PagedDecisionContent.OptionNameAck,
                    PagedDecisionInjectCore.TagOption, optionPayload, nOption,
                    ref _loggedOption, ref _baseOption, ref _addedOption);
                
                
                
                
                
                Round.Set(AnnounceTable.Option, Outcome(vOption));

                
                
                if (!_loggedOptions)
                {
                    _loggedOptions = true;
                    string optRoot = null;
                    try { optRoot = Reflect.Str(Reflect.Prop(host, PagedDecisionInjectCore.OptionRoot)); }
                    catch { }
                    int optItems = string.IsNullOrEmpty(optRoot)
                        ? -1
                        : Suzerain.Shared.RootJson.ItemCount(optRoot);
                    LogInfo(log, PagedDecisionInjectCore.OptionsAssumption(
                        PagedDecisionInjectCore.PageName,
                        PagedDecisionContent.ProbeOptions,
                        optRoot, optItems));
                }

                
                if (!_loggedSummary)
                {
                    _loggedSummary = true;
                    bool ok = Quiet(vPanel) && Quiet(vPage) && Quiet(vOption);
                    string line = "[OI][paged][summary] owner=OI"
                        + " panel=" + PagedDecisionInjectCore.PanelRoot + ":" + PagedDecisionInjectCore.VerdictText(vPanel)
                        + "(base=" + _basePanel + ",+" + _addedPanel + ")"
                        + " page=" + PagedDecisionInjectCore.PageRoot + ":" + PagedDecisionInjectCore.VerdictText(vPage)
                        + "(base=" + _basePage + ",+" + _addedPage + ")"
                        + " option=" + PagedDecisionInjectCore.OptionRoot + ":" + PagedDecisionInjectCore.VerdictText(vOption)
                        + "(base=" + _baseOption + ",+" + _addedOption + ")"
                        + " ok=" + ok
                        + " round{" + Round.Describe() + "}";
                    if (ok) LogInfo(log, line); else LogError(log, line);
                }
            }
            catch (Exception e)
            {
                LogError(log, "[OI][paged][pre] 捕获异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        






        private static bool ActuallyInjected(PdVerdict v)
        {
            return v == PdVerdict.Write || v == PdVerdict.SkipAlready;
        }

        







        private static AnnounceOutcome Outcome(PdVerdict v)
        {
            return ActuallyInjected(v) ? AnnounceOutcome.Injected : AnnounceOutcome.Failed;
        }

        private static bool Quiet(PdVerdict v)
        {
            return v == PdVerdict.Write || v == PdVerdict.SkipAlready
                   || v == PdVerdict.SkipRootNull || v == PdVerdict.Noop;
        }

        


        private static PdVerdict InjectOne(object host, ManualLogSource log,
                                           string prop, string marker, string tag,
                                           string payload, int intendedItems,
                                           ref bool logged, ref int baseItems, ref int added)
        {
            try
            {
                string input = null;
                try { input = Reflect.Str(Reflect.Prop(host, prop)); }
                catch { }

                var plan = PagedDecisionInjectCore.Decide(prop, marker, tag, payload, intendedItems, input);

                if (plan.Verdict == PdVerdict.Write)
                {
                    
                    bool wrote = false;
                    try { wrote = Reflect.SetPropOrField(host, prop, plan.Output); }
                    catch (Exception e)
                    {
                        LogError(log, "[OI][paged][" + tag + "][ROLLBACK] reason=write-threw root=" + prop
                                      + " owner=OI wrote=false :: " + e.GetType().Name + ": " + e.Message);
                        return PdVerdict.RollbackOutput;
                    }

                    string back = null;
                    try { back = Reflect.Str(Reflect.Prop(host, prop)); }
                    catch { }

                    plan = PagedDecisionInjectCore.ConfirmReadback(plan, back);

                    if (!wrote)
                    {
                        
                        LogError(log, "[OI][paged][" + tag + "][ROLLBACK] reason=no-writable-member root=" + prop
                                      + " owner=OI wrote=false（属性存在但没有 setter / 名字变了）");
                    }
                }

                baseItems = plan.BaseItems;
                added = plan.Verdict == PdVerdict.Write ? plan.PayloadItems : 0;

                if (!logged)
                {
                    logged = true;
                    string line = PagedDecisionInjectCore.LogLine(plan);
                    if (PagedDecisionInjectCore.IsLoud(plan.Verdict)) LogWarning(log, line);
                    else LogInfo(log, line);
                }
                return plan.Verdict;
            }
            catch (Exception e)
            {
                
                
                LogError(log, "[OI][paged][" + tag + "][ROLLBACK] reason=exception root=" + prop
                              + " owner=OI wrote=false :: " + e.GetType().Name + ": " + e.Message);
                return PdVerdict.RollbackOutput;
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private static void Post_LoadData(PatchContext ctx)
        {
            try
            {
                var t = FindType(null, "EntityDataManager");
                if (t == null) return;
                VerifyAtRuntime(t, _log);
                TryShowAnnouncement(_log);
            }
            catch (Exception e)
            {
                LogError(_log, "[OI][paged][runtime] postfix 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static bool _pendingShow;
        
        private static IDisposable _gateSub;

        
        internal static void OnGameLoaded()
        {
            try
            {
                if (!EconomyConfig.PagedDecisionOpenProbeOn) return;
                _pendingShow = true;
                
                
                
                
                
                
                
                Round.BeginLoad(CampaignGate.LoadId);
                if (_log != null)
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    LogInfo(_log, "[OI][paged][open] " + ProbeCriteria.PendingLoadLine(CampaignGate.LoadId));
            }
            catch { }
        }

        
        internal static void TryShowAnnouncement(ManualLogSource log)
        {
            if (!_pendingShow) return;
            try
            {
                if (!EconomyConfig.PagedDecisionOpenProbeOn) { _pendingShow = false; return; }

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                bool gateConfirmed = CampaignGate.Confirmed;

                
                LogInfo(log, "[OI][paged][open] 闸门判定 " + CampaignGate.Describe());

                if (!CampaignGate.AnnouncementAllowed(CampaignMode.BaseOnly))
                {
                    if (!gateConfirmed)
                    {
                        
                        
                        
                        
                        
                        Suzerain.DiagKit.Diag.Missing("pageddecision.open", "gate not confirmed yet");
                        LogInfo(log, "[OI][paged][open] 档位尚未确定 ⇒ 本次不判、不弹、不消费待弹标记"
                                     + "（宁少弹一次；等下一次能确定档位的读档，无「确认即补弹」机制）");
                    }
                    else
                    {
                        Suzerain.DiagKit.Diag.Missing("pageddecision.open",
                            "blocked-by-gate(" + CampaignGate.Kind + ")");
                        LogInfo(log, "[OI][paged][open] 闸门判定=非本体档（" + CampaignGate.Kind + " / "
                                     + (CampaignGate.StoryPack ?? "") + "）⇒ Oikonomia 公告不弹"
                                     + "（保留待弹标记，切回本体档再读档时仍会弹）");
                    }
                    return;
                }

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                LogInfo(log, "[OI][paged][open] " + ProbeCriteria.ConditionAText(Round.Describe()));

                bool injected = Round.ConditionA;
                if (!injected)
                {
                    Suzerain.DiagKit.Diag.Missing("pageddecision.open", "injection not ok this round");
                    LogWarning(log, "[OI][paged][open] 本轮注入未成功（" + Round.Describe()
                                    + "）⇒ 本轮不弹，保留待弹标记等下一次读档");
                    return;                  
                }

                
                var t = FindType(null, "PagedDecisionPanel");
                if (t == null)
                {
                    Suzerain.DiagKit.Diag.Missing("pageddecision.open", "PagedDecisionPanel type missing");
                    LogWarning(log, "[OI][paged][open] PagedDecisionPanel 类型未找到 ⇒ 本轮不弹");
                    return;
                }
                var mi = t.GetMethod("ShowPagedDecisionsPanel",
                                     System.Reflection.BindingFlags.Instance
                                     | System.Reflection.BindingFlags.NonPublic
                                     | System.Reflection.BindingFlags.Public);
                if (mi == null)
                {
                    Suzerain.DiagKit.Diag.Missing("pageddecision.open", "method missing");
                    LogWarning(log, "[OI][paged][open] ShowPagedDecisionsPanel 方法未找到 ⇒ 本轮不弹");
                    return;
                }

                object inst = null;
                try
                {
                    
                    
                    
                    var arr = UnityEngine.Resources.FindObjectsOfTypeAll(
                        Il2CppInterop.Runtime.Il2CppType.From(t));
                    if (arr != null && arr.Length > 0)
                    {
                        
                        
                        
                        
                        object raw0 = arr[0];
                        try
                        {
                            var tc = raw0.GetType().GetMethod("TryCast",
                                System.Reflection.BindingFlags.Instance
                                | System.Reflection.BindingFlags.Public
                                | System.Reflection.BindingFlags.NonPublic);
                            if (tc != null && tc.IsGenericMethodDefinition)
                            {
                                inst = tc.MakeGenericMethod(t).Invoke(raw0, null);
                            }
                        }
                        catch (Exception e3)
                        {
                            LogWarning(log, "[OI][paged][open] TryCast 失败：" + e3.GetType().Name + ": " + e3.Message);
                        }
                        if (inst == null) inst = raw0;   
                        LogInfo(log, "[OI][paged][open] 数组长度=" + arr.Length
                                     + " 原始类型=" + raw0.GetType().Name
                                     + " 解包后=" + (inst == null ? "null" : inst.GetType().Name));
                    }
                }
                catch (Exception e2)
                {
                    LogWarning(log, "[OI][paged][open] 取实例失败：" + e2.GetType().Name + ": " + e2.Message);
                }
                if (inst == null)
                {
                    Suzerain.DiagKit.Diag.Missing("pageddecision.open", "no instance yet");
                    LogWarning(log, "[OI][paged][open] 面板实例尚未创建 ⇒ 本轮不弹，保留标记等下一次读档");
                    return;                  
                }

                LogInfo(log, "[OI][paged][open] 实例就绪 " + inst.GetType().Name
                             + " ⇒ 打开公告：" + PagedDecisionInjectCore.PanelName);
                mi.Invoke(inst, new object[] { PagedDecisionInjectCore.PanelName });
                _pendingShow = false;        
                Suzerain.DiagKit.Diag.Ok("pageddecision.open");
                LogInfo(log, "[OI][paged][open] 调用已返回（若屏幕无变化，查紧跟其后的游戏 Error）");
            }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("pageddecision.open", e.GetType().Name + ": " + e.Message);
                LogWarning(log, "[OI][paged][open] 打开异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        internal static void VerifyAtRuntime(object edmType, ManualLogSource log)
        {
            try
            {
                if (edmType == null) return;

                bool ok = true;
                var detail = new List<string>();
                try
                {
                    ok &= CheckOneTable(edmType, log, detail, "panel",
                        PagedDecisionInjectCore.PanelName,
                        _basePanel, _addedPanel,
                        "PagedDecisionPanelsData", "pagedDecisionPanelsData");

                    ok &= CheckOneTable(edmType, log, detail, "page",
                        PagedDecisionInjectCore.PageName,
                        _basePage, _addedPage,
                        "CarouselChoicePageData", "carouselChoicePageData");
                }
                catch (Exception e)
                {
                    ok = false;
                    detail.Add("table-check-threw:" + e.GetType().Name);
                }

                
                try
                {
                    var optF = Reflect.Static(edmType, "CarouselChoiceOptionData");
                    var optR = Reflect.Static(edmType, "carouselChoiceOptionData");
                    int nf = Reflect.ListCount(optF);
                    int nr = Reflect.ListCount(optR);
                    string[] names = PagedDecisionContent.ProbeOptions;
                    int want = names == null ? 0 : names.Length;
                    int resolved = 0;
                    var per = new List<string>();
                    for (int i = 0; i < want; i++)
                    {
                        int hit = CountByName(optF, names[i]);
                        if (hit > 0) resolved++;
                        per.Add(names[i] + "=" + hit);
                    }
                    detail.Add("options{filtered=" + nf + ",raw=" + nr
                               + ",resolved=" + resolved + "/" + want
                               + ",hits[" + string.Join(" ", per.ToArray()) + "]}");
                    if (resolved != want) ok = false;
                }
                catch (Exception e)
                {
                    ok = false;
                    detail.Add("options-check-threw:" + e.GetType().Name);
                }

                if (!_loggedRuntime || !ok)
                {
                    _loggedRuntime = true;
                    string line = "[OI][paged][runtime] owner=OI " + string.Join(" ", detail.ToArray())
                                  + " ok=" + ok;
                    if (ok) LogInfo(log, line); else LogError(log, line);
                }
            }
            catch (Exception e)
            {
                LogError(log, "[OI][paged][runtime] probe failed（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static bool CheckOneTable(object edmType, ManualLogSource log, List<string> detail,
                                          string tag, string ourName,
                                          int baseItems, int added,
                                          string filteredProp, string rawProp)
        {
            bool ok = true;
            try
            {
                var filt = Reflect.Static(edmType, filteredProp);
                var raw = Reflect.Static(edmType, rawProp);
                int nf = Reflect.ListCount(filt);
                int nr = Reflect.ListCount(raw);

                
                if (filt == null) { detail.Add(tag + "{table=null}"); return false; }

                
                bool countOk = true;
                if (added > 0 && baseItems >= 0)
                {
                    countOk = nf == baseItems + added;
                    if (!countOk) ok = false;
                }

                
                object ent = FindByName(filt, ourName);
                bool found = ent != null;
                bool idOk = false, pathOk = false, packsOk = false;
                string idText = "(none)", packsText = "(none)";
                if (found)
                {
                    try
                    {
                        idText = Reflect.Str(Reflect.Prop(ent, "Id"));
                        idOk = !string.IsNullOrEmpty(idText);
                        pathOk = !string.IsNullOrEmpty(Reflect.Str(Reflect.Prop(ent, "Path")));
                        var abp = Reflect.Prop(ent, "AppBundleProperties");
                        var packs = abp == null ? null : Reflect.Prop(abp, "StoryPacks");
                        int pc = Reflect.ListCount(packs);
                        packsOk = packs != null && pc > 0;
                        packsText = packs == null ? "(null)" : ("n=" + pc);
                    }
                    catch { }
                }

                
                
                bool mustBeVisible = added > 0;
                if (mustBeVisible && (!found || !idOk || !pathOk || !packsOk)) ok = false;

                
                bool rawFilteredSame = nr == nf;
                bool inRaw = nr > 0 && FindByName(raw, ourName) != null;
                string vis;
                if (found) vis = "visible";
                else if (inRaw) vis = "filtered-out";        
                else if (added > 0) vis = "missing";          
                else vis = "absent-expected";                 

                detail.Add(tag + "{filtered=" + nf + ",raw=" + nr
                           + ",rawFilteredSame=" + rawFilteredSame
                           + ",our=" + vis
                           + ",exp=" + (added > 0 && baseItems >= 0 ? (baseItems + added).ToString() : "-")
                           + ",countOk=" + countOk
                           + ",idOk=" + idOk + ",pathOk=" + pathOk + ",packsOk=" + packsOk
                           + ",id=" + idText + ",packs=" + packsText + "}");
            }
            catch (Exception e)
            {
                ok = false;
                detail.Add(tag + "{check-threw=" + e.GetType().Name + "}");
            }
            return ok;
        }

        
        
        

        



        private static Type FindType(Assembly asm, string name)
        {
            try
            {
                if (asm != null)
                {
                    var t0 = Reflect.FindType(asm, name);
                    if (t0 != null) return t0;
                }
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        var t = a.GetType(name, false);
                        if (t != null) return t;
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        
        private static object FindByName(object list, string name)
        {
            try
            {
                if (list == null || string.IsNullOrEmpty(name)) return null;
                int n = Reflect.ListCount(list);
                if (n <= 0) return null;
                var itemProp = list.GetType().GetProperty("Item");
                if (itemProp == null) return null;
                for (int i = 0; i < n; i++)
                {
                    object item;
                    try { item = itemProp.GetValue(list, new object[] { i }); }
                    catch { continue; }
                    if (item == null) continue;
                    var nm = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (string.Equals(nm, name, StringComparison.Ordinal)) return item;
                }
            }
            catch { }
            return null;
        }

        
        private static int CountByName(object list, string name)
        {
            try
            {
                if (list == null || string.IsNullOrEmpty(name)) return 0;
                int n = Reflect.ListCount(list);
                if (n <= 0) return 0;
                var itemProp = list.GetType().GetProperty("Item");
                if (itemProp == null) return 0;
                int hit = 0;
                for (int i = 0; i < n; i++)
                {
                    object item;
                    try { item = itemProp.GetValue(list, new object[] { i }); }
                    catch { continue; }
                    if (item == null) continue;
                    var nm = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (string.Equals(nm, name, StringComparison.Ordinal)) hit++;
                }
                return hit;
            }
            catch { return 0; }
        }

        

        private static void LogInfo(ManualLogSource log, string msg)
        {
            try { if (log != null) log.LogInfo(msg); } catch { }
        }

        private static void LogWarning(ManualLogSource log, string msg)
        {
            try { if (log != null) log.LogWarning(msg); } catch { }
        }

        private static void LogError(ManualLogSource log, string msg)
        {
            try { if (log != null) log.LogError(msg); } catch { }
        }
    }
}
