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
            _luaHelper = Reflect.FindType(asm, "ArticyLuaHelper");

            if (_luaHelper != null)
            {
                _isTrue = Reflect.FindMethod(_luaHelper, "IsTrue");
                _runInstant = Reflect.FindMethod(_luaHelper, "RunInstant");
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
                var actionEnum = flowType.GetNestedType("GameFlowAction");
                var m = actionEnum != null
                    ? AccessTools.Method(condHelper, "Evaluate", new[] { actionEnum, typeof(int), typeof(int) })
                    : null;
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

            
            InstallT1Experiment(harmony, asm, ref ok, ref miss);

            
            
            InstallPagedDecisionProbe(harmony, asm, ref ok, ref miss);

            
            
            InstallPagedDecisionMarkerProbe(harmony, asm, ref ok, ref miss);

            
            InstallT1BothProjects(harmony, asm, ref ok, ref miss);

            
            
            
            
            Mega2.InstallMega2(harmony, asm, ref ok, ref miss);

            
            
            
            InstallTransportTier(harmony, asm, ref ok, ref miss);

            
            
            FullRunProbe.InstallFullRunProbe(harmony, asm, ref ok, ref miss);

            
            InstallCompanyProbe(harmony, ref ok, ref miss);

            
            InstallBench(harmony, asm, ref ok, ref miss);

            
            ArticyVars.Init(asm, _log);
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

            
            OurDecrees.Install(harmony, asm, _log, ref ok, ref miss);
            OurDecreePanel.Install(harmony, asm, _log, ref ok, ref miss);

            
            
            
            
            
            try
            {
                TwoDecrees.Init(_log);
                
                
                TaxCredit.Init(_log);
                Regions214.Init(_log);
                SituationInject.Install(harmony, asm, _log, ref ok, ref miss);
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
                
                
                foreach (var name in new[] { "Run", "RunInstant" })
                {
                    MethodInfo runM = null;
                    foreach (var mm in _luaHelper.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (mm == null || mm.Name != name || mm.GetParameters().Length != 1) continue;
                        if (mm.GetParameters()[0].ParameterType != typeof(string)) continue;
                        runM = mm; break;
                    }
                    
                    
                    
                    
                    
                    
                    
                    
                    ok += PatchMethod(harmony, runM,
                        ctx => { if (!Pre_ArticyRun(BusStr(ctx, 0))) ctx.Skip = true; },
                        ctx => Post_ArticyRun(BusStr(ctx, 0)),
                        ref miss, "ArticyLuaHelper." + name + "(string)", true, BusPrioLuaPost);
                }

                
                try
                {
                    Type luaT = null;
                    foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        if (a == null) continue;
                        try { luaT = a.GetType("PixelCrushers.DialogueSystem.Lua"); } catch { luaT = null; }
                        if (luaT != null) break;
                    }
                    if (luaT != null)
                    {
                        foreach (var mm in luaT.GetMethods(BindingFlags.Public | BindingFlags.Static))
                        {
                            if (mm == null || mm.Name != "Run") continue;
                            var ps = mm.GetParameters();
                            if (ps.Length < 1 || ps[0].ParameterType != typeof(string)) continue;
                            ok += PatchMethod(harmony, mm, null, ctx => Post_LuaRun(BusStr(ctx, 0)),
                                ref miss, "Lua.Run/" + ps.Length);
                        }
                    }
                    else { miss++; _log.LogWarning("[OI][wealth][prologue] 找不到 PixelCrushers.DialogueSystem.Lua"); }
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][wealth][prologue] Lua.Run 挂载异常：" + e.Message); }

                
                try
                {
                    var sp = Reflect.FindType(asm, "SkipProloguePanel");
                    var onConfirm = sp == null ? null : Reflect.FindMethod(sp, "OnConfirmClick");
                    ok += PatchMethod(harmony, onConfirm, ctx => Pre_SkipPrologueConfirm(ctx.Instance),
                        null, ref miss, "SkipProloguePanel.OnConfirmClick");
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


        

        
        private static int _pwDiag;
        private static bool _prologueBonusDone;
        private static bool _inLuaRunHook;
        private static int _prologueDelta;
        private static string _prologueKey;
        private static bool _budgetBonusDone;

        







        private static bool HasTrueFlag(string s, string key)
        {
            int i = s.IndexOf(key, StringComparison.Ordinal);
            while (i >= 0)
            {
                int end = Math.Min(s.Length, i + key.Length + 20);
                string seg = s.Substring(i, end - i);
                int eq = seg.IndexOf('=');
                if (eq >= 0)
                {
                    string rest = seg.Substring(eq + 1).TrimStart();
                    if (rest.StartsWith("true", StringComparison.OrdinalIgnoreCase)) return true;
                }
                i = s.IndexOf(key, i + key.Length, StringComparison.Ordinal);
            }
            return false;
        }

        private static void Post_LuaRun(string __0)
        {
            if (_inLuaRunHook) return;                       
            if (string.IsNullOrEmpty(__0)) return;
            
            if (__0.IndexOf("PersonalWealth", StringComparison.Ordinal) >= 0)
            {
                if (_prologueDelta > 0 && !_prologueBonusDone)
                {
                    _prologueBonusDone = true;
                    try
                    {
                        int b0 = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                        bool ok0;
                        _inLuaRunHook = true;
                        try { ok0 = RunInstant("BaseGame.PersonalWealth = BaseGame.PersonalWealth + " + _prologueDelta + ";"); }
                        finally { _inLuaRunHook = false; }
                        int a0 = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                        
                        ApplyOpeningBudget("序章");
                        _log.LogInfo("[OI][wealth][prologue] ★ R1 补发 +" + _prologueDelta + "（档位=" + _prologueKey
                            + "）前=" + (b0 == int.MinValue ? "未读到" : b0.ToString())
                            + " 后=" + (a0 == int.MinValue ? "未读到" : a0.ToString()) + " ok=" + ok0);
                    }
                    catch { }
                }
                return;
            }
            if (__0.IndexOf("Prologue_Birthplace_", StringComparison.Ordinal) < 0) return;
            if (_prologueBonusDone) return;
            try
            {
                int d = 0; string key = null;
                
                
                if (HasTrueFlag(__0, "Lachaven_Rich")) { d = 3; key = "Lachaven_Rich"; }
                else if (HasTrueFlag(__0, "Holsord_Middle")) { d = 2; key = "Holsord_Middle"; }
                else if (HasTrueFlag(__0, "Deyr_Poor")) { d = 1; key = "Deyr_Poor"; }
                if (d <= 0) return;

                
                
                
                _prologueDelta = d; _prologueKey = key;
                _log.LogInfo("[OI][wealth][prologue] 记下档位=" + key + " ⇒ 待游戏写完财富后补 +" + d);
            }
            catch (Exception e) { _log.LogWarning("[OI][wealth][prologue] Lua.Run 钩子异常：" + e.Message); }
        }


        
























        private static void ApplyOpeningBudget(string where)
        {
            if (_budgetBonusDone) return;
            int bud;
            try { bud = EconomyConfig.WealthOpeningBudgetOn; } catch { return; }
            if (bud <= 0) return;
            _budgetBonusDone = true;
            try
            {
                int bb = ReadIntVar("BaseGame.GovernmentBudget", -40, 200);
                bool bok;
                _inLuaRunHook = true;
                try { bok = RunInstant("BaseGame.GovernmentBudget = BaseGame.GovernmentBudget + " + bud + ";"); }
                finally { _inLuaRunHook = false; }
                int ba = ReadIntVar("BaseGame.GovernmentBudget", -40, 200);
                _log.LogInfo("[OI][budget][open] ★ 开局政府预算 +" + bud + "（时机=" + where + "）"
                    + " 前=" + (bb == int.MinValue ? "未读到" : bb.ToString())
                    + " 后=" + (ba == int.MinValue ? "未读到" : ba.ToString()) + " ok=" + bok);
            }
            catch (Exception e) { _log.LogWarning("[OI][budget][open] 写入异常：" + e.Message); }
        }

        private static void Pre_SkipPrologueConfirm(object __instance)
        {
            try
            {
                object list = Reflect.Prop(__instance, "SelectedOptions");
                var sb = new System.Text.StringBuilder();
                int n = 0;
                var en = list as System.Collections.IEnumerable;
                if (en != null)
                {
                    foreach (var o in en)
                    {
                        if (o == null) continue;
                        n++;
                        
                        object props = Reflect.Prop(o, "CarouselChoiceOptionProperties");
                        if (props == null) props = Reflect.Prop(o, "properties");
                        string instr = props == null ? null : Reflect.Str(Reflect.Prop(props, "Instruction"));
                        if (string.IsNullOrEmpty(instr)) instr = Reflect.Str(Reflect.Prop(o, "Instruction"));
                        sb.Append("Ff5c#").Append(n).Append(" instr=").Append(Short(instr));
                    }
                }
                string all = sb.ToString();
                _log.LogInfo("[OI][wealth][prologue] 确认时已选 " + n + " 项" + all);
                if (_prologueBonusDone) return;

                int d = 0; string key = null;
                if (all.IndexOf("Impoverished", StringComparison.OrdinalIgnoreCase) >= 0
                    || all.IndexOf("Deyr_Poor", StringComparison.OrdinalIgnoreCase) >= 0) { d = 1; key = "Deyr_Poor"; }
                else if (all.IndexOf("Middle", StringComparison.OrdinalIgnoreCase) >= 0) { d = 2; key = "Holsord_Middle"; }
                else if (all.IndexOf("Wealthy", StringComparison.OrdinalIgnoreCase) >= 0
                    || all.IndexOf("Lachaven_Rich", StringComparison.OrdinalIgnoreCase) >= 0) { d = 3; key = "Lachaven_Rich"; }

                if (d <= 0) { _log.LogInfo("[OI][wealth][prologue] 未识别档位 ⇒ 不补"); return; }

                int before = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                bool ok = RunInstant("BaseGame.PersonalWealth = BaseGame.PersonalWealth + " + d + ";");
                int after = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                _prologueBonusDone = true;
                
                
                ApplyOpeningBudget("跳过序章");
                _log.LogInfo("[OI][wealth][prologue] ★ R1 按出身补发 +" + d + "（档位=" + key
                    + "）前=" + (before == int.MinValue ? "未读到" : before.ToString())
                    + " 后=" + (after == int.MinValue ? "未读到" : after.ToString()) + " ok=" + ok);
            }
            catch (Exception e) { _log.LogWarning("[OI][wealth][prologue] 挂钩异常：" + e.Message); }
        }

        private static bool _openingCatchUpDone;
        private static int _pendingOpeningDelta;

        private static bool Pre_ArticyRun(string __0)
        {
            _pendingOpeningDelta = 0;
            try
            {
                
                
                
                
                
                if (string.IsNullOrEmpty(__0)) return false;
                
                if (__0.IndexOf("PersonalWealth", StringComparison.Ordinal) >= 0 && _pwDiag < 5)
                {
                    _pwDiag++;
                    _log.LogInfo("[OI][wealth][diag] 执行串含 PersonalWealth：\"" + Short(__0) + "\"");
                }
                if (__0.IndexOf("Prologue_Birthplace_", StringComparison.Ordinal) < 0) return true;
                
                if (__0.IndexOf("Deyr_Poor", StringComparison.Ordinal) >= 0
                    && !IsTrue("BaseGame.Prologue_Birthplace_Deyr_Poor")) _pendingOpeningDelta = 1;
                else if (__0.IndexOf("Holsord_Middle", StringComparison.Ordinal) >= 0
                    && !IsTrue("BaseGame.Prologue_Birthplace_Holsord_Middle")) _pendingOpeningDelta = 2;
                else if (__0.IndexOf("Lachaven_Rich", StringComparison.Ordinal) >= 0
                    && !IsTrue("BaseGame.Prologue_Birthplace_Lachaven_Rich")) _pendingOpeningDelta = 3;
            }
            catch { _pendingOpeningDelta = 0; }
            return true;
        }

        private static void Post_ArticyRun(string __0)
        {
            int d = _pendingOpeningDelta;
            _pendingOpeningDelta = 0;
            if (d <= 0) return;
            try
            {
                int before = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                bool ok = RunInstant("BaseGame.PersonalWealth = BaseGame.PersonalWealth + " + d + ";");
                int after = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                _log.LogInfo("[OI][wealth][open] ★ Run 命中开局选项 ⇒ 追加 R1 +" + d
                    + " 前=" + (before == int.MinValue ? "未读到" : before.ToString())
                    + " 后=" + (after == int.MinValue ? "未读到" : after.ToString()) + " ok=" + ok);
            }
            catch (Exception e) { _log.LogWarning("[OI][wealth][open] 追加失败：" + e.Message); }
        }

        
        private static object _tmInstance;
        private static bool _turnSrcLogged;
        private static bool _turnUnknownWarned;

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
                var action = Reflect.Str(__0) ?? "";
                if (action.IndexOf("TurnEnd", StringComparison.OrdinalIgnoreCase) < 0) return;
                int turn = Reflect.ToInt(__1);
                _pendingTurn = turn;
                
                
                
                
                try { TwoDecrees.OnTurnEnd(turn); } catch { }
                
                
                
                try { TaxCredit.OnTurnEnd(turn); } catch { }
                
                
                
                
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
                if (_pendingTurn < 0) return;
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
                
                _prologueBonusDone = false;
                _prologueDelta = 0;
                _prologueKey = null;
                _budgetBonusDone = false;
                
                
                
                
                
                
                
                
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
            }
            catch { }
        }

        private static void Pre_TurnSave(object __instance)
        {
            if (Blocked) return;
            try
            {
                if (__instance != null) _pmInstance = __instance;
                if (_pendingTurn < 0) return;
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
            for (int i = 0; i < st.Edge.Length; i++)
            {
                st.Edge[i] = IsTrue(EdgeTerms[i][1]);
                st.EdgeIsTrade[i] = EdgeTerms[i][2] == "T";
                st.EdgeNames[i] = EdgeTerms[i][0];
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
            foreach (var rule in RuleTable.PerTurnConditions())
            {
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
            return list;
        }

        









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

        





        internal static void ApplyWealthNow()
        {
            try
            {
                int turn = CurrentTurnNo();
                if (turn < 0) turn = _pendingTurn;
                if (EconomyConfig.WealthProbeOn) WealthProbe.ProbeOncePerTurn(turn, IsTrue, ReadIntVar, _log);
                if (EconomyConfig.WealthEnabledOn) WealthProbe.ApplyTurn(turn, IsTrue, ReadIntVar, RunInstant, _log);
                
                if (EconomyConfig.WealthOpeningCatchUpOn && !_openingCatchUpDone)
                {
                    _openingCatchUpDone = true;
                    int d = 0; string key = null;
                    if (IsTrue("BaseGame.Prologue_Birthplace_Lachaven_Rich")) { d = 3; key = "Lachaven_Rich"; }
                    else if (IsTrue("BaseGame.Prologue_Birthplace_Holsord_Middle")) { d = 2; key = "Holsord_Middle"; }
                    else if (IsTrue("BaseGame.Prologue_Birthplace_Deyr_Poor")) { d = 1; key = "Deyr_Poor"; }
                    if (d > 0)
                    {
                        int before = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                        bool okc = RunInstant("BaseGame.PersonalWealth = BaseGame.PersonalWealth + " + d + ";");
                        int after = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                        _log.LogInfo("[OI][wealth][catchup] ★ 旧存档补发 R1 +" + d + "（档位=" + key
                            + "）前=" + (before == int.MinValue ? "未读到" : before.ToString())
                            + " 后=" + (after == int.MinValue ? "未读到" : after.ToString()) + " ok=" + okc);
                    }
                    else _log.LogInfo("[OI][wealth][catchup] 未识别档位 ⇒ 不补发");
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
                WealthProbe.ApplyTurn(turn, IsTrue, ReadIntVar, RunInstant, _log);

            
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
            _pendingTurn = -1;

            
            
            
            RefreshDetailPreview("结算后");
    }
}
}
