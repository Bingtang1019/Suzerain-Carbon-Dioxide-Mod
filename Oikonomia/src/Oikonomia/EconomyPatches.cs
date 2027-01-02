using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using Suzerain.Shared;

namespace Oikonomia
{
    














    internal static partial class EconomyPatches
    {
        
        private static readonly string[] RegionLabels = { "贝吉亚", "格鲁尼", "洛伦", "阿格兰" };

        private static readonly string[][] RegionTerms = {
            new[] { "BaseGame.Situation_Economy_Bergia_EconomicDownturn",
                    "BaseGame.Situation_Economy_Bergia_EconomicStabilisation",
                    "BaseGame.Situation_Economy_Bergia_MajorAgriculturalZone" },
            new[] { "BaseGame.Situation_Economy_Gruni_LaggingBehind",
                    "BaseGame.Situation_Economy_Gruni_MaintainingGrowth",
                    "BaseGame.Situation_Economy_Gruni_LightTowerRegion" },
            new[] { "BaseGame.Situation_Economy_Lorren_RustBelt",
                    "BaseGame.Situation_Economy_Lorren_EconomicStabilisation",
                    "BaseGame.Situation_Economy_Lorren_ProductionAndTradeCenter" },
            new[] { "BaseGame.Situation_Economy_Agnland_LackInvestment",
                    "BaseGame.Situation_Economy_Agnland_EconomicStabilisation",
                    "BaseGame.Situation_Economy_Agnland_MajorFishExport" }
        };


    
    
    
    
    
    
    
    
    
    
        
        
        
        
        
        
        
        

        
        public static object FlowInstanceForLimit { get { return _flowInstance; } }

        











        internal static int SaveTurnNoForLimit
        {
            get
            {
                try
                {
                    object pm = _pmInstance;
                    if (pm == null) return -1;
                    int tn = Reflect.ToInt(Reflect.Call0(pm, "GetTurnNo"));
                    return tn >= 1 ? tn : -1;
                }
                catch { return -1; }
            }
        }

        
        internal static object FlowInstanceFallback
        {
            get
            {
                try { if (_flowInstance != null) return _flowInstance; } catch { }
                try { if (_tmInstance != null) return Reflect.Prop(_tmInstance, "GameFlowManager"); } catch { }
                try { if (Mega2.TmInstance != null) return Reflect.Prop(Mega2.TmInstance, "GameFlowManager"); } catch { }
                return null;
            }
        }

        
        private static bool Blocked
        {
            get { return CampaignGate.BlockedFor(CampaignMode.BaseOnly); }
        }

        private static string SnapshotPath
        {
            get
            {
                return Path.Combine(
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Oikonomia"),
                    "terms-snapshot.json");
            }
        }

        

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwnerEconomy = "Oikonomia.EconomyPatches";

        
        private const int BusPrioDefault = 600;

        
        private const int BusPrioControl = 1000;

        
        private const int BusPrioPostLoadSave = 610;

        
        private const int BusPrioLuaPost = 620;

        public static void Install(Harmony harmony, Assembly asm, ManualLogSource log)
        {
            _log = log;
            
            
            EnsurePatchBus();

            var flowType = Reflect.FindType(asm, "GameFlowManager");
            var condHelper = Reflect.FindType(asm, "ConditionalInstructionHelper");
            var persistence = Reflect.FindType(asm, "PersistenceManager");
            _pmType = persistence;
            var dataType = Reflect.FindType(asm, "ConditionalInstructionData");
            
            
            
            _luaHelper = ArticyVars.HelperType();

            if (_luaHelper != null)
            {
                _isTrue = Reflect.FindMethod(_luaHelper, "IsTrue");
                _runInstant = Reflect.FindMethod(_luaHelper, "RunInstant");
                
                
                try
                {
                    int aIs = _isTrue == null ? -1 : _isTrue.GetParameters().Length;
                    int aRun = _runInstant == null ? -1 : _runInstant.GetParameters().Length;
                    log.LogInfo("[OI][economy] Lua 助手 = " + _luaHelper.Name
                        + "（IsTrue arity=" + aIs + " RunInstant arity=" + aRun + "）"
                        + (aRun == 2 ? " —— 4.0.0 签名：调用时需补 IEntity，已由 Reflect.TryInvokeStatic 自动处理" : ""));
                    Suzerain.DiagKit.Diag.Ok(_luaHelper.Name + " IsTrue=" + aIs + " RunInstant=" + aRun);
                }
                catch { }
            }
            else
            {
                Suzerain.DiagKit.Diag.Missing("VeinsLuaHelper/ArticyLuaHelper", "Lua 读写入口整体缺失");
                log.LogError("[OI][economy] ✘ Lua 助手类型解析失败（VeinsLuaHelper + ArticyLuaHelper 都不在）"
                             + " ⇒ 经济结算/纪律检查全部写入无效，且**不会抛异常**，只会表现为数值不变化");
            }

            int ok = 0, miss = 0;

            
            ok += Patch(harmony, flowType, "EndTurn", ctx => Pre_EndTurn(ctx.Instance), null, ref miss);

            
            
            
            
            
            
            try
            {
                var tmT = DialogueInjector.ResolveTypeSimple("TokenManager");
                if (tmT != null)
                    ok += Patch(harmony, tmT, "Awake", null, ctx => Post_TokenManagerAwake(ctx.Instance), ref miss);
                else _log.LogWarning("[OI][turn] TokenManager 类型未找到 ⇒ 回合号只能靠 EndTurn 钩子拿");
            }
            catch (Exception eTm) { _log.LogWarning("[OI][turn] TokenManager.Awake 挂载异常：" + eTm.Message); }

            
            if (condHelper != null && flowType != null)
            {
                
                
                
                
                
                
                
                Type actionEnum = null;
                try { actionEnum = flowType.GetNestedType("GameFlowAction"); } catch { }
                if (actionEnum == null)
                {
                    
                    try { actionEnum = DialogueInjector.ResolveTypeSimple("GameFlowAction"); } catch { }
                }
                var m = actionEnum != null
                    ? AccessTools.Method(condHelper, "Evaluate", new[] { actionEnum, typeof(int), typeof(int) })
                    : null;
                if (actionEnum != null && m == null)
                    _log.LogWarning("[OI][turn] GameFlowAction 已找到（" + actionEnum.FullName
                        + "）但 Evaluate(GameFlowAction,int,int) 仍取不到 ⇒ 回合末钩子又要 miss");
                ok += PatchMethod(harmony, m, null,
                    ctx => Post_EvalTurnEnd(BusArg(ctx, 0), BusArg(ctx, 1), BusArg(ctx, 2)),
                    ref miss, "ConditionalInstructionHelper.Evaluate(TurnEnd)");
            }

            
            if (condHelper != null && dataType != null)
            {
                var m = AccessTools.Method(condHelper, "Evaluate", new[] { dataType });
                ok += PatchMethod(harmony, m, null,
                    ctx => Post_EvalData(BusArg(ctx, 0)), ref miss, "ConditionalInstructionHelper.Evaluate(data)");
            }

            
            ok += Patch(harmony, persistence, "TurnSave", ctx => Pre_TurnSave(ctx.Instance), null, ref miss);

            
            var numStat = Reflect.FindType(asm, "TemplateHUDStat");
            var numStatData = Reflect.FindType(asm, "HUDStatData");
            if (numStat != null && numStatData != null)
            {
                var m = AccessTools.Method(numStat, "Setup", new[] { numStatData });
                ok += PatchMethod(harmony, m, null,
                    ctx => Post_StatSetup(ctx.Instance, BusArg(ctx, 0)),
                    ref miss, "TemplateHUDStat.Setup(HUDStatData)");
            }
            else { miss++; Suzerain.DiagKit.Diag.Missing("TemplateHUDStat/HUDStatData", "HUD 刷新不可用"); _log.LogWarning("[OI][economy] 未找到 TemplateHUDStat/HUDStatData，HUD 刷新不可用"); }

            
            
            InstallInGameDetail(harmony, asm, ref ok, ref miss);

            
            InstallIsRadioProbe(harmony, asm, ref ok, ref miss);

            
            InstallC2MultiSelect(harmony, asm, ref ok, ref miss);

            
            
            InstallPagedDecisionProbe(harmony, asm, ref ok, ref miss);

            
            
            InstallPagedDecisionMarkerProbe(harmony, asm, ref ok, ref miss);

            
            InstallT1BothProjects(harmony, asm, ref ok, ref miss);

            
            
            
            
            Mega2.InstallMega2(harmony, asm, ref ok, ref miss);

            
            ExtraTurn.InstallExtraTurn(harmony, asm, ref ok, ref miss);

            
            
            EndingTitle.Install(harmony, asm, ref ok, ref miss);

            
            
            
            InstallTransportTier(harmony, asm, ref ok, ref miss);

            
            
            FullRunProbe.InstallFullRunProbe(harmony, asm, ref ok, ref miss);

            
            InstallCompanyProbe(harmony, ref ok, ref miss);

            
            InstallBench(harmony, asm, ref ok, ref miss);

            
            ArticyVars.Init(asm, _log);

            
            
            
            
            
            
            
            
            
            CompanyFix400.Install(harmony, asm, _log, () => EconomyConfig.CompanyFix != null && EconomyConfig.CompanyFix.Value);
            CodexInject.Install(harmony, asm, _log, ref ok, ref miss);
            
            
            
            
            
            
            
            
            if (EconomyConfig.SuppressCustomArtOn)
            {
                _log.LogWarning("[OI][art] 自建图供给已抑制（[Codex] SuppressCustomArt=true）"
                    + " ⇒ 不安装任何 AssetLoader.LoadAsset detour（保音频）。"
                    + "⚠ 本开关**不再**影响任何配图：词条配图与轮播公告配图都已改走植入点（各自独立订阅，"
                    + "彼此不碰泛型入口）；本开关现在只剩「加载器这条路整条不装」这一个作用。");
            }
            else
            {
                CodexArt.Install(harmony, asm, _log, EconomyConfig.SuppressCustomArtOn, ref ok, ref miss);
                
                
                
                PagedDecisionArt.Install(harmony, asm, _log, EconomyConfig.SuppressCustomArtOn, ref ok, ref miss);
            }

            
            
            
            
            
            
            
            PagedDecisionArtHook.Install(harmony, asm, _log, ref ok, ref miss);

            
            
            
            
            
            
            
            
            
            CodexArtAssignHook.Install(harmony, asm, _log, ref ok, ref miss);

            NewsInject.Install(harmony, asm, _log, ref ok, ref miss);

            
            
            
            NewsIndexFix.Install(harmony, asm, _log, ref ok, ref miss);

            
            OurDecrees.Install(harmony, asm, _log, ref ok, ref miss);
            OurDecreePanel.Install(harmony, asm, _log, ref ok, ref miss);
            
            
            
            VotePanel.Install(harmony, asm, _log, ref ok, ref miss);

            
            
            
            
            
            try
            {
                TwoDecrees.Init(_log);
                
                
                TaxCredit.Init(_log);
                
                
                
                ThreeDecrees.Init(_log);
                
                
                
                
                ThreeMoreDecrees.Init(_log);
                OpeningSituations.Init(_log);
                
                
                
                
                CorruptionSituations.Init(_log);
                
                
                
                EconRuleLatches.Init(_log);
                Regions214.Init(_log);
                SituationInject.Install(harmony, asm, _log, ref ok, ref miss);
                
                
                try
                {
                    RegionED.Init(_log);
                    RegionED.Install(harmony, asm, _log, ref ok, ref miss);
                }
                catch (Exception eRED)
                {
                    miss++;
                    _log.LogWarning("[OI][regionED] 安装异常（已隔离，本体不受影响）："
                        + eRED.GetType().Name + ": " + eRED.Message);
                }
                
                
                try { VeinsInject.AddAfterDataReady(OpeningSituations.OnAfterDataReady); }
                catch (Exception eOA)
                {
                    _log.LogWarning("[OI][opening] 订阅「数据就绪」失败（已吞）：" + eOA.GetType().Name + ": " + eOA.Message);
                }
                
                
                try { VeinsInject.AddAfterDataReady(CorruptionSituations.OnAfterDataReady); }
                catch (Exception eOC) { _log.LogWarning("[OI][corruption] 订阅「数据就绪」失败（已吞）：" + eOC.GetType().Name + ": " + eOC.Message); }
            }
            catch (Exception e21313)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("decree21313", "outer: " + e21313.GetType().Name + ": " + e21313.Message);
                _log.LogWarning("[OI][decree21313] 安装异常（已隔离，本体不受影响）："
                    + e21313.GetType().Name + ": " + e21313.Message);
            }

            
            
            
            
            
            
            
            
            ok += Patch(harmony, persistence, "LoadSaveFile",
                ctx => Pre_CampaignGate(ctx, "LoadSaveFile"),
                ctx => Post_GameLoaded(ctx.Instance), ref miss, BusPrioPostLoadSave);
            ok += Patch(harmony, persistence, "LoadLastCheckpoint",
                ctx => Pre_CampaignGate(ctx, "LoadLastCheckpoint"),
                ctx => Post_GameLoaded(ctx.Instance), ref miss);
            ok += Patch(harmony, persistence, "CreateNewCampaign",
                ctx => Pre_CampaignGate(ctx, "CreateNewCampaign"),
                ctx => Post_GameLoaded(ctx.Instance), ref miss);

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            if (_luaHelper != null)
            {
                ok += InstallOpeningLuaHooks(harmony, ref miss);

                
                
                
                
                
                try
                {
                    var sp = Reflect.FindType(asm, "SkipProloguePanel");
                    var onConfirm = sp == null ? null : Reflect.FindMethod(sp, "OnConfirmClick");
                    ok += PatchMethod(harmony, onConfirm, ctx => Pre_SkipPrologueConfirm(ctx.Instance),
                        ctx => OpeningObserve(OpeningTick.SkipPrologueConfirm, null, "跳过序章确认后"),
                        ref miss, "SkipProloguePanel.OnConfirmClick");
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][wealth][prologue] 挂载异常：" + e.Message); }
            }

            if (_isTrue == null || _runInstant == null)
            {
                Suzerain.DiagKit.Diag.Fail("ArticyLuaHelper.IsTrue/RunInstant（经济读写入口）", "句柄缺失，经济结算不可用");
                _log.LogError("[OI][economy] ArticyLuaHelper 读写入口缺失，经济结算不可用。");
            }
            else
            {
                Suzerain.DiagKit.Diag.Ok("ArticyLuaHelper.IsTrue/RunInstant（经济读写入口）");
            }

            _log.LogInfo("[OI][economy] 经济结算挂载：成功 " + ok + " 个，缺失 " + miss + " 个。");
            _log.LogInfo("[OI][economy] 每回合条件词条（规则表）：" + RuleTable.Describe());
            LoadSnapshot();
        }

        private static int Patch(Harmony harmony, Type type, string method, Action<PatchContext> prefix,
                                 Action<PatchContext> postfix, ref int miss, int postPrio = BusPrioDefault)
        {
            if (type == null) { miss++; return 0; }
            var m = Reflect.FindMethod(type, method);
            return PatchMethod(harmony, m, prefix, postfix, ref miss, type.Name + "." + method, false, postPrio);
        }

        









        private static int PatchMethod(Harmony harmony, MethodInfo target, Action<PatchContext> prefix,
                                       Action<PatchContext> postfix, ref int miss, string label,
                                       bool controlPrefix = false, int postPrio = BusPrioDefault)
        {
            if (target == null) { miss++; Suzerain.DiagKit.Diag.Missing(label); return 0; }
            try
            {
                if (prefix != null)
                {
                    if (controlPrefix)
                        BusPreCtl(harmony, BusOwnerEconomy, target, BusPrioControl, prefix);
                    else
                        BusPreRo(harmony, BusOwnerEconomy, target, BusPrioDefault, prefix);
                }
                if (postfix != null)
                    BusPost(harmony, BusOwnerEconomy, target, postPrio, postfix);
                Suzerain.DiagKit.Diag.Ok(label);
                return 1;
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail(label, e.Message);
                _log.LogWarning("[OI][economy] 挂载失败 " + label + "：" + e.Message);
                return 0;
            }
        }


        

        
        
        
        
        
        
        
        
        

        private static readonly OpeningBoost _opening = new OpeningBoost();

        
        private static bool _inLuaRunHook;

        
        private static int _pwDiag;
        private static bool _openingLegsLogged;

        







        private static int InstallOpeningLuaHooks(Harmony harmony, ref int miss)
        {
            int ok = 0;
            var legs = new System.Text.StringBuilder();
            var names = new[] { "Run", "RunStatements", "RunInstant" };
            foreach (var name in names)
            {
                MethodInfo leg = null;
                
                leg = FindLuaLeg(_luaHelper, name, 2) ?? FindLuaLeg(_luaHelper, name, 1);
                if (leg == null) { miss++; legs.Append(name).Append("=✘ "); continue; }
                int arity = leg.GetParameters().Length;
                ok += PatchMethod(harmony, leg,
                    ctx => { if (!Pre_ArticyRun(BusStr(ctx, 0))) ctx.Skip = true; },
                    ctx => Post_ArticyRun(BusStr(ctx, 0)),
                    ref miss, "VeinsLuaHelper." + name + "/" + arity, true, BusPrioLuaPost);
                legs.Append(name).Append("/").Append(arity).Append("=✓ ");
            }
            if (!_openingLegsLogged)
            {
                _openingLegsLogged = true;
                
                
                _log.LogInfo("[OI][wealth][open] Lua 钩子腿：" + legs.ToString().TrimEnd()
                    + "（4.0.0 常态 = Run/2 + RunStatements/1；全 ✘ ⇒ 只剩落点探针兜底）");
            }
            return ok;
        }

        
        private static MethodInfo FindLuaLeg(Type host, string name, int arity)
        {
            if (host == null) return null;
            try
            {
                foreach (var mm in host.GetMethods(BindingFlags.Public | BindingFlags.Static))
                {
                    if (mm == null || mm.Name != name) continue;
                    var ps = mm.GetParameters();
                    if (ps.Length != arity) continue;
                    if (ps.Length == 0 || ps[0].ParameterType != typeof(string)) continue;
                    return mm;
                }
            }
            catch { }
            return null;
        }

        




        private static OpeningReading ReadOpeningFacts()
        {
            return OpeningReading.Of(
                TriRead("BaseGame.Prologue_Birthplace_Deyr_Poor == true"),
                TriRead("BaseGame.Prologue_Birthplace_Holsord_Middle == true"),
                TriRead("BaseGame.Prologue_Birthplace_Lachaven_Rich == true"));
        }

        private static int _triUnknownLogged;

        
        private static OpeningTri TriRead(string expr)
        {
            if (_isTrue == null || _luaHelper == null) return OpeningTri.Unknown;
            try
            {
                
                
                
                
                
                
                
                object raw; string why;
                if (!ArticyVars.TryInvokeLua("IsTrue", new object[] { expr }, out raw, out why))
                {
                    if (_triUnknownLogged < 5)
                    {
                        _triUnknownLogged++;
                        _log.LogWarning("[OI][wealth][open] 读 " + expr + " 未成：" + why + " ⇒ 记为 Unknown");
                    }
                    return OpeningTri.Unknown;
                }
                if (raw is bool) return ((bool)raw) ? OpeningTri.True : OpeningTri.False;
                
                if (_triUnknownLogged < 5)
                {
                    _triUnknownLogged++;
                    _log.LogWarning("[OI][wealth][open] 读 " + expr + " 得到非 bool："
                        + (raw == null ? "null" : raw.GetType().FullName) + " ⇒ 记为 Unknown");
                }
                return OpeningTri.Unknown;
            }
            catch (Exception e)
            {
                if (_triUnknownLogged < 5)
                {
                    _triUnknownLogged++;
                    _log.LogWarning("[OI][wealth][open] 读 " + expr + " 异常："
                        + e.GetType().Name + " " + e.Message + " ⇒ 记为 Unknown");
                }
                return OpeningTri.Unknown;
            }
        }

        private static OpeningCfg OpeningCfgNow()
        {
            int bud = 0; bool cu = false;
            try { bud = EconomyConfig.WealthOpeningBudgetOn; } catch { }
            try { cu = EconomyConfig.WealthOpeningCatchUpOn; } catch { }
            return OpeningCfg.Of(bud, cu);
        }

        
        private static void OpeningObserve(OpeningTick tick, string luaText, string source)
        {
            try
            {
                var plan = _opening.Observe(ReadOpeningFacts(), OpeningCfgNow(), tick, luaText, source);
                if (plan.Changed || (plan.Talk && plan.Note.Length > 0))
                    _log.LogInfo("[OI][wealth][open] " + plan.Note
                        + "｜" + (plan.Changed ? "★" : "") + _opening.Describe());
                if (plan.PayWealth) PayOpening("BaseGame.PersonalWealth", plan.WealthDelta, true, plan, source);
                if (plan.PayBudget) PayOpening("BaseGame.GovernmentBudget", plan.BudgetDelta, false, plan, source);
            }
            catch (Exception e) { _log.LogWarning("[OI][wealth][open] 观察异常：" + e.Message); }
        }

        




        private static void PayOpening(string varName, int delta, bool isWealth, OpeningPlan plan, string where)
        {
            int before = ReadIntVar(varName, -40, 200);
            bool ok;
            _inLuaRunHook = true;
            try { ok = RunInstant(varName + " = " + varName + " + " + delta + ";"); }
            finally { _inLuaRunHook = false; }
            int after = ReadIntVar(varName, -40, 200);
            var verdict = OpeningBoost.VerdictOf(before, after);
            string line = isWealth
                ? OpeningBoost.FormatWealthLog(delta, plan.TierKey, before, after, ok, verdict)
                : OpeningBoost.FormatBudgetLog(delta, where, before, after, ok, verdict);
            _log.LogInfo("[OI][" + (isWealth ? "wealth][open] " : "budget][open] ") + line);
            if (verdict == WriteVerdict.Applied) return;
            bool revoked = isWealth
                ? _opening.RevokeWealthIfNothingWritten(ok, before, after)
                : _opening.RevokeBudgetIfNothingWritten(ok, before, after);
            _log.LogWarning("[OI][" + (isWealth ? "wealth][open] " : "budget][open] ")
                + "这笔没落地（" + OpeningBoost.VerdictText(verdict) + "）⇒ "
                + (revoked ? "已撤回『已发』标记，下一跳重试" : "**不撤回**（回读不到或值动过 ⇒ 宁可少加一次）"));
        }

        





        private static bool Pre_ArticyRun(string __0)
        {
            if (string.IsNullOrEmpty(__0)) return false;      
            try
            {
                if (_pwDiag < 5
                    && (__0.IndexOf("Prologue_Birthplace_", StringComparison.Ordinal) >= 0
                        || __0.IndexOf("PersonalWealth", StringComparison.Ordinal) >= 0))
                {
                    _pwDiag++;
                    _log.LogInfo("[OI][wealth][diag] 执行串含开局字样（第 " + _pwDiag + " 条）：\"" + Short(__0) + "\"");
                }
                if (!_inLuaRunHook) OpeningObserve(OpeningTick.LuaInstruction, __0, "Lua前置");
            }
            catch (Exception e) { _log.LogWarning("[OI][wealth][open] Lua 前置观察异常：" + e.Message); }
            return true;
        }

        
        private static void Post_ArticyRun(string __0)
        {
            if (_inLuaRunHook) return;                       
            OpeningObserve(OpeningTick.LuaInstruction, __0, "Lua后");
        }


        














        private static void Pre_SkipPrologueConfirm(object __instance)
        {
            try
            {
                object list = Reflect.Prop(__instance, "SelectedOptions");
                var sb = new System.Text.StringBuilder();
                int n = 0;
                
                
                
                
                var items = Il2CppListScan.Items(list);
                if (items != null)
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        object o = items[i];
                        if (o == null) continue;
                        n++;
                        
                        
                        
                        object props = Reflect.Prop(o, "CarouselChoiceOptionProperties");
                        if (props == null) props = Reflect.Prop(o, "properties");
                        string instr = props == null ? null : Reflect.Str(Reflect.Prop(props, "Instruction"));
                        if (string.IsNullOrEmpty(instr)) instr = Reflect.Str(Reflect.Prop(o, "Instruction"));
                        sb.Append("｜#").Append(n).Append(" instr=").Append(Short(instr));
                    }
                }
                _log.LogInfo("[OI][wealth][open] 跳过序章确认：已选 " + n + " 项" + sb.ToString()
                    + "（★ 这里只留痕，判档位/发钱由事实状态机决定）");
                
                OpeningObserve(OpeningTick.SkipPrologueConfirm, null, "跳过序章确认前");
            }
            catch (Exception e) { _log.LogWarning("[OI][wealth][open] 跳过序章确认异常：" + e.Message); }
        }

        
        private static object _tmInstance;
        private static bool _turnSrcLogged;
        private static bool _turnUnknownWarned;

        





        private static int _lastTurnEndTurn = -1;

        

        private static int _evalTurnEndDiag;

        private static void Post_TokenManagerAwake(object __instance)
        {
            try { if (__instance != null) _tmInstance = __instance; } catch { }
        }

        private static void Pre_EndTurn(object __instance)
        {
            if (Blocked) return;
            try { _flowInstance = __instance; } catch { }
        }

        private static void Post_EvalTurnEnd(object __0, object __1, object __2)
        {
            if (Blocked) return;
            try
            {
                
                
                
                if (_evalTurnEndDiag < 5)
                {
                    _evalTurnEndDiag++;
                    string t0 = "?", dstr = "";
                    try { t0 = __0 == null ? "(null)" : __0.GetType().FullName; } catch { }
                    try { dstr = Reflect.Str(__0) ?? ""; } catch { }
                    if (dstr.Length > 70) dstr = dstr.Substring(0, 70);
                    int tn = -1;
                    try { tn = CurrentTurnNo(); } catch { }
                    _log.LogInfo("[OI][economy][diag] EvalTurnEnd #" + _evalTurnEndDiag
                        + " __0type=" + t0
                        + " __0str=\"" + dstr + "\""
                        + " __1=" + (__1 == null ? "(null)" : __1.ToString())
                        + " turn=" + tn + " pending=" + _pendingTurn);
                }

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                int turn;
                if (__0 is string s0)
                {
                    if (s0.IndexOf("TurnEnd", StringComparison.OrdinalIgnoreCase) < 0) return;
                    turn = Reflect.ToInt(__1);
                    if (turn < 0) turn = CurrentTurnNo();
                }
                else
                {
                    turn = CurrentTurnNo();
                }
                if (turn < 0) turn = _pendingTurn;
                if (turn < 0) return;
                if (turn == _lastTurnEndTurn) return;      
                _lastTurnEndTurn = turn;

                _pendingTurn = turn;
                
                
                
                
                try { TwoDecrees.OnTurnEnd(turn); } catch { }
                
                
                
                try { TaxCredit.OnTurnEnd(turn); } catch { }
                
                
                
                try { ThreeDecrees.OnTurnEnd(turn); } catch { }
                
                try { ThreeMoreDecrees.OnTurnEnd(turn); } catch { }
                
                try { OpeningSituations.OnTurn(turn); } catch { }
                
                try { if (EconomyConfig.CorruptionOn) CorruptionSituations.OnTurn(turn); } catch { }
                
                
                try { VoteGateCore.OnTurn(turn); } catch { }
                
                
                
                
                try { RefreshBudgetHud("回合边界（每回合一次）"); }
                catch (Exception eHud) { _log.LogWarning("[OI][hud] 回合边界刷新异常：" + eHud.GetType().Name); }
                
                
                try { RefreshDetailPreview("回合边界"); }
                catch (Exception ePrev) { _log.LogWarning("[OI][hud] 回合边界预演异常：" + ePrev.GetType().Name); }
                if (EconomyConfig.VerboseLog != null && EconomyConfig.VerboseLog.Value)
                    _log.LogInfo("[OI][economy] 新回合开始 turn=" + turn + "，等待经济指示器重算后结算…");
            }
            catch (Exception e) { _log.LogWarning("[OI][economy] TurnEnd 处理异常：" + e.Message); }
        }

        private static void Post_EvalData(object __0)
        {
            if (Blocked) return;
            try
            {
                
                
                
                
                
                
                
                
                
                
                var name = Reflect.Str(Reflect.Prop(__0, "NameInDatabase")) ?? "";
                if (name.IndexOf("Calculation_Economy_Indicator", StringComparison.OrdinalIgnoreCase) < 0) return;
                Settle("指示器重算后");
            }
            catch (Exception e) { _log.LogWarning("[OI][economy] 结算点处理异常：" + e.Message); }
        }

        
        private static void Post_StatSetup(object __instance, object __0)
        {
            if (Blocked) return;
            try
            {
                var name = Reflect.Str(Reflect.Prop(__0, "NameInDatabase")) ?? "";
                if (name.IndexOf("GovernmentBudget", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _budgetStat = __instance;
                    
                    EnsureModifierVisible(__instance, name);
                    
                    
                    RefreshDetailPreview("捕获预算统计");
                    if (EconomyConfig.VerboseLog != null && EconomyConfig.VerboseLog.Value)
                        _log.LogInfo("[OI][economy] 已捕获预算 HUD 统计：" + name);
                }
            }
            catch { }
        }

        

        private static object[] _gateArgs;

        

        private static void Pre_CampaignGate(Suzerain.PatchBus.PatchContext ctx, string entry)
        {
            _gateArgs = ctx == null ? null : ctx.Args;
            Pre_CampaignGateCore(ctx == null ? null : ctx.Instance, entry);
        }

        private static void Pre_CampaignGateCore(object __instance, string entry)
        {
            try
            {
                
                
                
                try { PagedDecisionInject.OnGameLoaded(); } catch { }
                
                
                
                
                
                
                
                
                
                string early = Suzerain.Shared.StoryPackProbe.Parse(_gateArgs);
                string source = "读档/新战役:" + entry;
                CampaignGate.OnLoadStarting(early, __instance, CampaignMode.BaseOnly, "Oikonomia",
                    s => _log.LogInfo(s), s => _log.LogWarning(s), source);
                if (string.IsNullOrEmpty(early) && !string.IsNullOrEmpty(Suzerain.Shared.StoryPackProbe.LastRejected))
                {
                    
                    _log.LogWarning("[OI][gate][early] entry=" + entry + " Probe 拒绝取值域外的值="
                                    + Suzerain.Shared.StoryPackProbe.LastRejected
                                    + " ⇒ 本次不作确定值（宁少弹一次）");
                }
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][gate] 读档前检查失败：" + e.Message);
            }
        }

        







        private static void Post_GameLoaded(object __instance)
        {
            try
            {
                if (__instance != null) _pmInstance = __instance;
                
                
                
                
                
                
                
                _opening.BeginLoad("读档/新战役");
                
                
                
                try { DecreeLimit.ResetOwnState("读档/新战役:" + "Post_GameLoaded"); } catch { }
                
                
                
                
                
                try { CompanyFix400.ClearAttribution(); } catch { }
                
                
                
                
                
                
                
                
                CampaignGate.Refresh(__instance, CampaignMode.BaseOnly, "Oikonomia",
                    s => _log.LogInfo(s), "读档/新战役");
                if (Blocked)
                {
                    _pendingTurn = -1;
                    _lastSettledTurn = -1;
                    _budgetStat = null;
                    _log.LogInfo("[OI][gate] 当前为 DLC 档 → Oikonomia 经济/UI/结算全部停止");
                    return;
                }
                _needsRebase = true;
                _lastSettledTurn = -1;
                _budgetStat = null;   
                
                
                
                _maxTurnSeen = -1;
                
                    
                    
                    try
                    {
                        ClearPendingCluster("读档/新战役");
                        _log.LogInfo("[OI][company-map] 读档 ⇒ 待消费戳已清 ✓（★ 防旧戳被误用 ✓）");
                    }
                    catch { }
                    _log.LogInfo("[OI][economy] 检测到读档/新战役 → 本回合只重建基线（升降与一次性机制本期不结算，ED/税务效率照常）");
                
                
                
                try { MegaSyncTransportTier("load"); } catch { }
                
                
                try { TwoDecrees.OnGameLoaded(); } catch { }
                
                
                try { TaxCredit.OnGameLoaded(); } catch { }
                
                
                try { ThreeDecrees.OnGameLoaded(); } catch { }
                
                try { ThreeMoreDecrees.OnGameLoaded(); } catch { }
                
                try { OpeningSituations.OnGameLoaded(); } catch { }
                
                try { if (EconomyConfig.CorruptionOn) CorruptionSituations.OnGameLoaded(); } catch { }
                
                
                try { EconRuleLatches.OnGameLoaded(); } catch { }
                
                
                
                
                
                
                try { VoteGateCore.OnGameLoaded(); } catch { }
                
                try { WealthProbe.OnGameLoaded(); } catch { }
                
                try { ArticyVars.DeclareBool(VarBudgetSettledTurn); } catch { }
                
                
                
                try { Regions214.ForgetLawBonusMemory(); } catch { }
                try { Regions214.DeclareLawBonusStamps(); } catch { }
                
                
                try { FirstMegaForgetMemory(); } catch { }
            }
            catch { }
        }

        private static void Pre_TurnSave(object __instance)
        {
            if (Blocked) return;
            try
            {
                if (__instance != null) _pmInstance = __instance;
                
                
                
                
                
                Settle("回合存档前（兜底）");
            }
            catch (Exception e) { _log.LogWarning("[OI][economy] 兜底结算异常：" + e.Message); }
        }

        

        




        private static bool DecideRebase(int turn)
        {
            bool rebase = _needsRebase;
            if (_hasSnapshot && _snapTurn >= 0 && turn < _snapTurn) rebase = true;
            if (_snapCampaignHash != 0 && CampaignHash() != _snapCampaignHash) rebase = true;
            return rebase;
        }

        



        private static SettleCfg ReadSettleCfg()
        {
            var c = new SettleCfg();
            c.Enabled = EconomyConfig.EffectiveEnabled;
            c.EdOn = EconomyConfig.EdOn;
            c.RegionsOn = EconomyConfig.RegionsOn;
            c.TradeOn = EconomyConfig.TradeOn;
            c.TourismOn = EconomyConfig.TourismOn;
            c.TaxOn = EconomyConfig.TaxOn;
            c.GrowthOn = EconomyConfig.GrowthOn;
            c.TradeDealsOn = EconomyConfig.TradeDealsOn;
            c.EffDangerDelta = EconomyConfig.EffDangerDelta;
            c.EffUnstableDelta = EconomyConfig.EffUnstableDelta;
            c.EffStableDelta = EconomyConfig.EffStableDelta;
            c.EffGrowingDelta = EconomyConfig.EffGrowingDelta;
            c.EffVeryGoodDelta = EconomyConfig.EffVeryGoodDelta;
            c.EffRegionStepDelta = EconomyConfig.EffRegionStepDelta;
            c.EffTaxEfficientDelta = EconomyConfig.EffTaxEfficientDelta;
            c.EffTaxAvoidanceDelta = EconomyConfig.EffTaxAvoidanceDelta;
            c.EffTradeIncreasedDelta = EconomyConfig.EffTradeIncreasedDelta;
            c.EffTradeRecoveredDelta = EconomyConfig.EffTradeRecoveredDelta;
            c.EffTradeDecreasedDelta = EconomyConfig.EffTradeDecreasedDelta;
            c.EffTourismGoodDelta = EconomyConfig.EffTourismGoodDelta;
            c.EffTourismAverageDelta = EconomyConfig.EffTourismAverageDelta;
            c.EffTourismBadDelta = EconomyConfig.EffTourismBadDelta;
            c.EffGrowthBonus = EconomyConfig.EffGrowthBonus;
            c.EffTradeDealBonus = EconomyConfig.EffTradeDealBonus;
            return c;
        }

        






        private static SettleInput ReadSettleState(bool baselineValid, SettleCfg cfg)
        {
            var st = new SettleInput();
            st.Enabled = cfg.Enabled;
            st.BaselineValid = baselineValid;

            st.IndicatorTier = ReadIndicatorTier();           
            st.IndicatorLabels = IndicatorLabels;

            st.Tier = new int[4];
            for (int r = 0; r < 4; r++) st.Tier[r] = ReadRegionTier(r);
            st.RegionLabels = RegionLabels;

            st.TaxAvoid = IsTrue(TaxAvoidance);
            st.TaxEfficient = IsTrue(TaxEfficient);

            st.Edge = new bool[EdgeTerms.Length];
            st.EdgeIsTrade = new bool[EdgeTerms.Length];
            st.EdgeNames = new string[EdgeTerms.Length];
            
            
            
            st.EdgeVars = new string[EdgeTerms.Length];
            for (int i = 0; i < st.Edge.Length; i++)
            {
                st.Edge[i] = IsTrue(EdgeTerms[i][1]);
                st.EdgeIsTrade[i] = EdgeTerms[i][2] == "T";
                st.EdgeNames[i] = EdgeTerms[i][0];
                st.EdgeVars[i] = EdgeTerms[i][1];
            }

            
            st.PrevTier = (int[])PrevTier.Clone();
            st.PrevEdge = (bool[])PrevEdge.Clone();
            st.PrevTaxAvoid = PrevTaxAvoid;
            st.EdgeShort = _edgeShort;
            st.EdgeLoaded = _edgeLoaded;

            st.TradeLabels = TradeLabels;
            st.TourismLabels = TourismLabels;
            st.TradeTier = cfg.TradeOn ? ReadTradeTier() : -1;
            st.TourismTier = cfg.TourismOn ? ReadTourismTier() : -1;
            return st;
        }

        




        private static List<PerTurnRule> ReadPerTurnRules(bool preview = false)
        {
            var list = new List<PerTurnRule>();
            var legacyIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var rule in RuleTable.PerTurnConditions())
            {
                if (!string.IsNullOrEmpty(rule.Id)) legacyIds.Add(rule.Id);
                if (rule.Delta == 0) continue;
                
                
                
                string cond = (preview && !string.IsNullOrEmpty(rule.PreviewCondition))
                    ? rule.PreviewCondition
                    : rule.Condition;
                if (!IsTrue(cond)) continue;
                var r = new PerTurnRule();
                r.Label = rule.Label;
                r.Delta = rule.Delta;
                r.Group = GroupNameOf(rule);
                list.Add(r);
            }

            
            
            
            
            
            
            
            
            var cfgRules = EconRules.ParseCfg(EconomyConfig.PerTurnExtraConditionsRaw);
            
            
            
            
            Func<string, bool> flagEval = delegate (string name)
            {
                try
                {
                    if (!string.IsNullOrEmpty(name) && name.IndexOf(' ') < 0 && name.IndexOf('=') < 0
                        && name.IndexOf('>') < 0 && name.IndexOf('<') < 0 && name.IndexOf('!') < 0)
                    {
                        bool v; string how;
                        if (ArticyVars.TryReadBool(name, out v, out how)) return v;
                    }
                }
                catch { }
                return OiLua.IsTrue(name);
            };
            list = EconRules.Compose(list, cfgRules, flagEval, preview, legacyIds);

            
            int probeSlot = preview ? 2 : 1;
            if ((_econTierProbeLogged & probeSlot) == 0)
            {
                _econTierProbeLogged |= probeSlot;
                try
                {
                    int tg = EconRules.ReadTierGroup(flagEval);
                    bool smb = flagEval(EconRules.SmallBusinessGrowth);
                    bool large = flagEval(EconRules.LargeBusinessJobs);
                    var tr = EconRules.TieredRules(flagEval, preview);
                    string tn = "";
                    for (int i = 0; i < tr.Count; i++)
                        tn += (i > 0 ? "、" : "") + tr[i].Label + " " + (tr[i].Delta > 0 ? "+" : "") + tr[i].Delta;
                    _log.LogInfo("[OI][econrules][probe] tierGroup=" + EconRules.TierGroupName(tg) + "（" + tg + "）"
                        + "｜小企业成长=" + smb + "｜大企业创造就业=" + large
                        + "｜档位表命中=" + tr.Count + (tn.Length > 0 ? "（" + tn + "）" : "")
                        + "｜合成后条目=" + list.Count + "｜preview=" + preview);
                }
                catch (Exception e)
                {
                    _log.LogWarning("[OI][econrules][probe] 异常：" + e.GetType().Name + " " + e.Message);
                }
            }
            return list;
        }

        private static int _econTierProbeLogged;

        









        private static int ComputeDelta(bool baselineValid, StringBuilder parts,
                                        List<InGameDetailFormat.Entry> entries, out SettleInput state)
        {
            var cfg = ReadSettleCfg();
            state = ReadSettleState(baselineValid, cfg);
            
            return SettleMath.Compute(state, cfg, ReadPerTurnRules(false), parts, entries);
        }

        




        private static bool TryComputePreview(bool baselineValid, StringBuilder parts,
                                              List<InGameDetailFormat.Entry> entries, out int delta)
        {
            var cfg = ReadSettleCfg();
            var state = ReadSettleState(baselineValid, cfg);
            delta = 0;
            if (!SettleMath.HasSignal(state)) return false;
            
            delta = SettleMath.Compute(state, cfg, ReadPerTurnRules(true), parts, entries);
            return true;
        }

        






        private static int PreviewTurn()
        {
            if (_pendingTurn >= 0) return _pendingTurn;
            if (_lastSettledTurn >= 0) return _lastSettledTurn;
            if (_snapTurn >= 0) return _snapTurn;
            return 0;
        }

        










        internal static void RefreshHudAfterSign(string why)
        {
            try { RefreshBudgetHud("签署法令：" + (why ?? "")); }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][hud] 签署后刷新异常：" + e.GetType().Name + ": " + e.Message); }
                catch { }
            }
            RefreshDetailPreview("签署法令");
        }

        





        internal static void RefreshDetailPreview(string where)
        {
            if (Blocked) return;
            try
            {
                if (EconomyConfig.InGameDetail == null || !EconomyConfig.InGameDetail.Value) return;

                int turn = PreviewTurn();
                bool baselineValid = _hasSnapshot && !DecideRebase(turn);

                var parts = new StringBuilder();
                var entries = new List<InGameDetailFormat.Entry>();
                int delta;
                if (!TryComputePreview(baselineValid, parts, entries, out delta))
                {
                    if (EconomyConfig.VerboseLog != null && EconomyConfig.VerboseLog.Value)
                        _log.LogInfo("[OI][ui] 预演跳过（未读到战役经济信号，不接管原生 tooltip）触发点=" + where);
                    return;
                }

                PublishPreview(delta, entries, where);
            }
            catch (Exception e) { _log.LogWarning("[OI][ui] 预演异常：" + e.Message); }
        }

        

        private static void Settle(string where)
        {
            if (Blocked) return;
            if (_inSettle) return;
            _inSettle = true;
            try { SettleCore(where); }
            catch (Exception e) { _log.LogWarning("[OI][economy] 结算异常：" + e.Message); }
            finally { _inSettle = false; }
        }

        






        private static bool _wealthCapApplied;

        









        internal static void ApplyWealthNow(string where = null)
        {
            try
            {
                
                OpeningObserve(OpeningTick.SettledProbe, null, string.IsNullOrEmpty(where) ? "落点探针" : where);
                int turn = CurrentTurnNo();
                if (turn < 0) turn = _pendingTurn;
                if (EconomyConfig.WealthProbeOn) WealthProbe.ProbeOncePerTurn(turn, IsTrue, ReadIntVar, _log);
                if (EconomyConfig.WealthEnabledOn)
                {
                    WealthProbe.ApplyTurn(turn, IsTrue, ReadIntVar, RunInstant, _log);
                    
                    try { RefreshWealthHud(where); } catch { }
                }
                
                
                
                ApplyWealthMaxCap();
            }
            catch (Exception ex) { _log.LogWarning("[OI][wealth] 即时应用异常：" + ex.Message); }
        }

        internal static void ApplyWealthMaxCap()
        {
            if (_wealthCapApplied) return;
            int want;
            try { want = EconomyConfig.WealthMaxCapOn; } catch { return; }
            if (want <= 0) return;
            _wealthCapApplied = true;
            
            
            ApplyWealthMaxCapOne("BaseGame.Sordland_HUDStat_PersonalWealth_Max", want, "HUD");
        }

        private static void ApplyWealthMaxCapOne(string var, int want, string tag)
        {
            try
            {
                int now = ReadIntVar(var, -40, 100000);
                string nowS = now == int.MinValue ? "未读到" : now.ToString();
                if (now == want) { _log.LogInfo("[OI][wealth] " + tag + " 上限已是 " + want + "，无需改写"); return; }
                bool ok = RunInstant(var + " = " + want + ";");
                int after = ReadIntVar(var, -40, 100000);
                _log.LogInfo("[OI][wealth] " + tag + " 上限改写 " + nowS + " → " + want + " ok=" + ok
                    + "｜回读=" + (after == int.MinValue ? "未读到" : after.ToString()));
            }
            catch (Exception ex) { _log.LogWarning("[OI][wealth] " + tag + " 上限改写失败：" + ex.Message); }
        }

        private static void SettleCore(string where)
        {
            int turn = CurrentTurnNo();
            if (turn < 0) turn = _pendingTurn;

            
            if (EconomyConfig.WealthProbeOn)
                WealthProbe.ProbeOncePerTurn(turn, IsTrue, ReadIntVar, _log);

            
            if (EconomyConfig.WealthEnabledOn)
            {
                WealthProbe.ApplyTurn(turn, IsTrue, ReadIntVar, RunInstant, _log);
                
                try { RefreshWealthHud("SettleCore"); } catch { }
            }

            
            ApplyWealthMaxCap();

            
            if (EconomyConfig.OligarchScandalOn && _lastScandalTurn != turn)
            {
                _lastScandalTurn = turn;
                try
                {
                    bool exempt = OligarchScandal.IsExempted(IsTrue, ReadIntVar);
                    if (!exempt)
                    {
                        string instr = OligarchScandal.BuildInstruction();
                        bool ok = RunInstant(instr);
                        int sev = ReadIntVar(OligarchScandal.KeySeverity, -99, 99);
                        int po = ReadIntVar(OligarchScandal.KeyPublicOpinion, -99, 99);
                        _log.LogInfo("[OI][scandal] 未豁免：写入 Severity+1 / 民意−2 ok=" + ok
                            + "｜回读 Severity=" + (sev == int.MinValue ? "未读到" : sev.ToString())
                            + " 民意=" + (po == int.MinValue ? "未读到" : po.ToString()));
                    }
                    else _log.LogInfo("[OI][scandal] 已豁免（四条之一命中）→ 不加不扣");
                }
                catch (Exception e) { _log.LogWarning("[OI][scandal] 异常：" + e.Message); }
            }

            
            
            
            
            
            
            if (turn < 0)
            {
                if (!_turnUnknownWarned)
                {
                    _turnUnknownWarned = true;
                    _log.LogWarning("[OI][economy] ⚠ 回合号读不到（turn=-1）⇒ "
                        + "**本次不结算**，且在读到之前每次都不结算。"
                        + "根因是 `_flowInstance`/回合源未就绪；请把本行发给开发者。");
                }
                return;
            }
            if (turn == _lastSettledTurn) { _pendingTurn = -1; return; }

            
            
            
            
            
            
            
            
            
            
            
            try { TwoDecrees.OnTurnEnd(turn); } catch (Exception eTd) { _log.LogWarning("[OI][economy] TwoDecrees.OnTurnEnd 异常：" + eTd.GetType().Name); }
            try { TaxCredit.OnTurnEnd(turn); } catch (Exception eTc) { _log.LogWarning("[OI][economy] TaxCredit.OnTurnEnd 异常：" + eTc.GetType().Name); }
            
            
            
            try { ThreeDecrees.OnTurnEnd(turn); } catch (Exception eT3) { _log.LogWarning("[OI][economy] ThreeDecrees.OnTurnEnd 异常：" + eT3.GetType().Name); }
            
            
            try { ThreeMoreDecrees.OnTurnEnd(turn); } catch (Exception eT4) { _log.LogWarning("[OI][economy] ThreeMoreDecrees.OnTurnEnd 异常：" + eT4.GetType().Name); }
            
            try { OpeningSituations.OnTurn(turn); } catch (Exception eOS) { _log.LogWarning("[OI][economy] OpeningSituations.OnTurn 异常：" + eOS.GetType().Name); }
            
            if (EconomyConfig.CorruptionOn)
            { try { CorruptionSituations.OnTurn(turn); } catch (Exception eCS) { _log.LogWarning("[OI][economy] CorruptionSituations.OnTurn 异常：" + eCS.GetType().Name); } }

            
            
            
            
            
            
            
            
            FirstMegaTurn(turn);

            
            FlushPendingBoth(turn);
            EnsureBuildTokens(turn);

            bool rebase = DecideRebase(turn);
            bool baselineValid = _hasSnapshot && !rebase;   
            if (rebase)
                _log.LogInfo("[OI][economy] 本回合基线重建（turn=" + turn + "，快照 turn=" + _snapTurn + "）");

            
            
            
            var parts = new StringBuilder();
            
            
            var detailEntries = new List<InGameDetailFormat.Entry>();
            SettleInput state;
            int delta = ComputeDelta(baselineValid, parts, detailEntries, out state);

            
            
            
            
            
            bool settledOnDisk = false;
            try
            {
                
                int onDisk = ReadIntVar(VarBudgetSettledTurn, -5, 60);
                settledOnDisk = (onDisk == turn);
            }
            catch { }
            if (settledOnDisk)
            {
                _log.LogInfo("[OI][economy] 读档幂等：turn=" + turn + " 已在盘上结算过 "
                    + "⇒ **本次只重建基线、不重复写预算**"
                    + "（否则会再 " + Signed(delta) + "）");
            }

            
            int indicatorTier = state.IndicatorTier;          
            var tier = state.Tier;
            bool taxAvoid = state.TaxAvoid;
            bool taxEfficient = state.TaxEfficient;
            var edge = state.Edge;
            bool enabled = state.Enabled;

            
            
            

            
            int budgetBefore = ReadIntVar("BaseGame.GovernmentBudget", -40, 120);
            int budgetAfter = budgetBefore;
            string applied = "未改动";
            if (!enabled)
            {
                
                applied = "总开关关闭，跳过写入";
            }
            else if (settledOnDisk)
            {
                
                string hudNoteSkip = RefreshBudgetHud("读档幂等（未写入）");
                applied = "本回合已结算过（落盘标记）⇒ 跳过写入，仅重建基线" + hudNoteSkip;
            }
            else if (delta != 0)
            {
                string instr = delta > 0
                    ? "BaseGame.GovernmentBudget += " + delta.ToString(CultureInfo.InvariantCulture) + ";"
                    : "BaseGame.GovernmentBudget -= " + (-delta).ToString(CultureInfo.InvariantCulture) + ";";
                bool ok = RunInstant(instr);
                budgetAfter = ReadIntVar("BaseGame.GovernmentBudget", -40, 120);
                string hudNote = RefreshBudgetHud("结算写入后");
                applied = ok
                    ? ("写入 " + instr + "（预算 " + BudgetText(budgetBefore) + " → " + BudgetText(budgetAfter) + "）" + hudNote)
                    : "写入失败";
            }
            else
            {
                
                
                
                
                string hudNote0 = RefreshBudgetHud("结算（delta=0 · 无写入）");
                applied = "未改动（delta=0）" + hudNote0;
            }

            _log.LogInfo("[OI][economy] 结算 turn=" + turn + "（" + where + "）"
                + " 合计=" + Signed(delta)
                + " ｜ " + (parts.Length == 0 ? "无分项" : parts.ToString().Trim())
                + " ｜ " + applied);

            
            try
            {
                int growthActive = 0;
                for (int i = 0; i < edge.Length; i++) if (edge[i] && EdgeTerms[i][2] == "G") growthActive++;
                Bridge.SetEconomyState(TierLabel(indicatorTier), TierString(tier), taxEfficient, taxAvoid,
                    growthActive, turn, delta, parts.ToString().Trim(), budgetAfter);
                Bridge.WriteState("回合结算", null, -1);
            }
            catch { }

            
            
            PublishDetail(delta, detailEntries);

            
            SaveBaseline(turn, tier, taxAvoid, edge);
            _needsRebase = false;
            _lastSettledTurn = turn;
            
            
            try { RunInstant(VarBudgetSettledTurn + " = " + turn + ";"); } catch { }
            _pendingTurn = -1;

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            try { EconRuleLatches.ObserveAfterSettle(turn); }
            catch (Exception eLatch) { _log.LogWarning("[OI][econrules][latch] 回合观察异常：" + eLatch.GetType().Name); }

            
            
            
            
            
            
            
            
            
            
            
            
            try { Regions214.ApplyLawBonus(turn); }
            catch (Exception eLb) { _log.LogWarning("[OI][regionbonus] 回合调用异常：" + eLb.GetType().Name); }

            
            
            
            RefreshDetailPreview("结算后");
    }
}
}
