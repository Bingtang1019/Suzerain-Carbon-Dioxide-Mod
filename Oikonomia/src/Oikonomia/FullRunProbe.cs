
























using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    internal static class FullRunProbe
    {
        
        
        
        private static readonly object _lock = new object();
        private static ManualLogSource _log;
        private static Assembly _asm;
        private static bool _active;
        private static bool _installed;
        private static JsonlWriter _writer;
        private static string _session = "";
        private static string _filePath = "";
        private static int _seq;
        private static int _totalLines;
        private static int _normalCap;
        private static int _maxLines;
        private static int _maxPerType;
        private static int _suppressEvery;
        private static int _suppressedTotal;
        private static int _suppressedSinceReport;
        private static bool _hardCapReported;
        private static readonly Dictionary<string, int> _perType = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly Dictionary<string, int> _suppressedByType = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly Dictionary<string, HookStat> _stats = new Dictionary<string, HookStat>(StringComparer.Ordinal);

        private static int _turn = -1;
        private static int _stepNo = -1;
        private static string _stepName = "";
        private static string _stepNameSource = "none";
        private static int _stepNameKeyTurn = -9999;
        private static int _stepNameKeyStep = -9999;
        private static object _gfm;
        private static int _lastStepTurn = -9999;
        private static int _lastStepNo = -9999;
        private static int _lastSnapshotTurn = -9999;

        
        private static Type _tGfm;
        private static Type _tTokenManager;
        





        private static object _tmInstance;
        private static Type _tUnityObject;
        private static MethodInfo _mIsTrue;
        private static MethodInfo _mGetStepName;
        private static MethodInfo _mGetTokenData;
        private static MethodInfo _mFindObjectsOfType;
        private static MethodInfo _mFindObjectsOfTypeAll;

        
        private static FieldInfo _fC2Sel;
        private static FieldInfo _fC2Exclusive;
        private static FieldInfo _fC2Active;
        private static FieldInfo _fC2Panel;
        private static FieldInfo _fC2PanelName;
        private static FieldInfo _fC2ConfirmOption;
        private static FieldInfo _fC2ConfirmIndex;

        
        private static PageCtx _lastOpen;
        private static ClickCtx _click;

        
        private static readonly Dictionary<string, OptionMeta> _optionByHash = new Dictionary<string, OptionMeta>(StringComparer.Ordinal);
        private static readonly Dictionary<string, int> _luaRunCount = new Dictionary<string, int>(StringComparer.Ordinal);

        
        private static readonly Dictionary<string, int> _doneCount = new Dictionary<string, int>(StringComparer.Ordinal);
        private static int _doneTotal;

        
        private static bool _t1Seen;
        private static bool _lastT1Highway;
        private static bool _lastT1Railway;
        private static bool _t1ProgressKnown;
        private static bool? _lastT1BothProgress;

        
        private static MegaSnap _megaBefore;
        private static long _megaEventCounter;

        
        private static SaveCtx _save;
        private static long _addEntityUpdateCalls;

        
        private static readonly HashSet<string> _anomalyKeys = new HashSet<string>(StringComparer.Ordinal);

        private static readonly string[] InterestingFlags =
        {
            "BaseGame.Decision_Turn01_InfrastructureProject_Invest",
            "BaseGame.Decision_Turn01_InfrastructureProject_RejectThePlans",
            "BaseGame.Turn01_InT_Investment_Highway",
            "BaseGame.Turn01_InT_Investment_Railway",
            "BaseGameSupport.Journal_Turn01_PickedHighway",
            "BaseGameSupport.Journal_Turn01_PickedRailway",
            "BaseGame.Decision_Turn04_RegionalInvestment_Agnland",
            "BaseGame.Decision_Turn04_RegionalInvestment_Bergia",
            "BaseGame.Decision_Turn04_RegionalInvestment_Lorren",
            "BaseGame.Decision_Turn04_RegionalInvestment_DontInvest",
            "BaseGame.Decision_Turn06_Megaproject_Benfi",
            "BaseGame.Decision_Turn06_Megaproject_Conriat",
            "BaseGame.Decision_Turn06_Megaproject_Morna",
            "BaseGame.Decision_Turn06_Megaproject_Sarna",
            "BaseGame.Decision_Turn06_Megaproject_NoInvestment",
            "BaseGame.Decision_Turn06_2ndCompanyChoice_SSC",
            "BaseGame.Decision_Turn06_2ndCompanyChoice_Taurus",
            "BaseGame.Decision_Turn06_2ndCompanyChoice_Underhall",
            "BaseGame.Decision_Turn08_IndustrialExpansion_Automative",
            "BaseGame.Decision_Turn08_IndustrialExpansion_Electronics",
            "BaseGame.Decision_Turn08_IndustrialExpansion_Military",
            "BaseGame.Decision_Turn08_IndustrialExpansion_NavalArchitecture",
            "BaseGame.Policy_Economy_HighwayProject",
            "BaseGame.Policy_Economy_RailwayProject",
            "BaseGame.Turn06_EnT_Started2ndMegaproject"
        };

        private static readonly string[] RegionNames = { "Gruni", "Bergia", "Lorren", "Agnland" };

        private static readonly CityTarget[] ProgressTargets =
        {
            new CityTarget("Sordland_City_Benfi",   "Progress_InternationalAirport", true),
            new CityTarget("Sordland_City_Conriat", "Progress_IndustrialZone",      true),
            new CityTarget("Sordland_City_Morna",   "Progress_SeaPort",             true),
            new CityTarget("Sordland_City_Sarna",   "Progress_AgriculturalZone",    true),
            new CityTarget("Sordland_City_Lachaven","Progress_Highway",             false),
            new CityTarget("Sordland_City_Holsord", "Progress_Railway",             false)
        };

        
        
        

        
        private const string BusOwnerFullRun = "Oikonomia.FullRunProbe";

        
        private static object BArg(PatchContext c, int i) { return EconomyPatches.BusArg(c, i); }
        private static string BStr(PatchContext c, int i) { return EconomyPatches.BusStr(c, i); }
        private static bool BBoolArg(PatchContext c, int i) { return EconomyPatches.BusBoolArg(c, i); }

        internal static void InstallFullRunProbe(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                if (!EconomyConfig.FullRunProbeOn)
                {
                    SafeLogInfo("[OI][fullrun] 探针开关关闭（[Probe.FullRun] Enabled=false）⇒ 不挂任何钩子、不写文件");
                    return;
                }
                if (_installed) return;
                _installed = true;

                if (_log == null)
                {
                    try { _log = Logger.CreateLogSource("Oikonomia.FullRunProbe"); }
                    catch { _log = null; }
                }
                _asm = asm;

                _maxLines = EconomyConfig.FullRunProbeMaxLinesValue;
                _maxPerType = EconomyConfig.FullRunProbeMaxPerTypeValue;
                _suppressEvery = EconomyConfig.FullRunProbeSuppressEveryValue;
                _normalCap = Math.Max(1, _maxLines - 256);

                string dir = ProbePaths.EnsureWritable(EconomyConfig.FullRunProbeDirValue);
                if (string.IsNullOrEmpty(dir))
                {
                    SafeLogError("[OI][fullrun] ✘ 无法创建 JSONL 目录（Dir 为空且插件目录不可写）⇒ 探针不启用");
                    miss++;
                    return;
                }
                string fileName = Path.GetFileName(EconomyConfig.FullRunProbeFileValue);
                if (string.IsNullOrEmpty(fileName)) fileName = "fullrun.jsonl";
                _filePath = Path.Combine(dir, fileName);
                _session = Guid.NewGuid().ToString("N").Substring(0, 12);
                _writer = new JsonlWriter();
                if (!_writer.Open(_filePath))
                {
                    SafeLogError("[OI][fullrun] ✘ 无法打开 JSONL：" + _filePath + " ⇒ 探针不启用");
                    miss++;
                    return;
                }
                _active = true;

                try
                {
                    AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
                    AppDomain.CurrentDomain.DomainUnload += OnProcessExit;
                }
                catch { }

                ResolveTypesAndCaches();
                
                
                EconomyPatches.EnsurePatchBus();
                int hooked = InstallHooks(harmony);
                DeriveHookStats();

                Stat("session.start").Attempted = 1;
                Stat("session.start").Ok = 1;
                Stat("probe.suppressed").Attempted = 1;
                Stat("probe.suppressed").Ok = 1;
                Stat("anomaly").Attempted = 1;
                Stat("anomaly").Ok = 1;
                Stat("state.snapshot").Attempted = 1;
                if (Stat("state.snapshot").Ok == 0) Stat("state.snapshot").Ok = hooked > 0 ? 1 : 0;

                EmitSessionStart(hooked);
                if (hooked > 0) ok++;
                else { miss++; SafeLogError("[OI][fullrun] ✘✘ 一个钩子都没挂上 ⇒ 本探针不会产生事件（session.start 仍写了分母）"); }
            }
            catch (Exception e)
            {
                SafeLogError("[OI][fullrun] ✘ 安装异常（已吞）：" + e.GetType().Name + " — " + Short(e.Message));
                try { _active = false; } catch { }
                miss++;
            }
        }

        
        
        
        private static void ResolveTypesAndCaches()
        {
            try { _tGfm = Reflect.FindType(_asm, "GameFlowManager"); } catch { _tGfm = null; }
            try { _tTokenManager = DialogueInjector.ResolveTypeSimple("TokenManager"); } catch { _tTokenManager = null; }
            try { _tUnityObject = DialogueInjector.ResolveType("UnityEngine.Object"); } catch { _tUnityObject = null; }

            try
            {
                var lua = ArticyVars.HelperType();   
                if (lua == null) lua = Reflect.FindType(_asm, "ArticyLuaHelper");
                _mIsTrue = FindExact(lua, "IsTrue", typeof(string));
                if (_mIsTrue == null) WarnOnce("mIsTrue", "[OI][fullrun] ⚠ ArticyLuaHelper.IsTrue(string) 未解析 ⇒ 预算/旗/进度读数会标 UNVERIFIED");
            }
            catch { }

            try
            {
                _mGetStepName = FindExact(_tGfm, "GetStepNameInDatabase", typeof(int), typeof(int));
                if (_mGetStepName == null) WarnOnce("mGetStepName", "[OI][fullrun] ⚠ GameFlowManager.GetStepNameInDatabase(int,int) 未解析 ⇒ step 名回退索引标签");
            }
            catch { }

            try
            {
                if (_tTokenManager != null) _mGetTokenData = FindExact(_tTokenManager, "GetTokenDataByTokenDataNameInDatabase", typeof(string));
                if (_mGetTokenData == null) WarnOnce("mGetTokenData", "[OI][fullrun] ⚠ TokenManager.GetTokenDataByTokenDataNameInDatabase(string) 未解析 ⇒ Progress_* 读数会标 UNVERIFIED");
            }
            catch { }

            try
            {
                if (_tUnityObject != null)
                {
                    _mFindObjectsOfType = _tUnityObject.GetMethod("FindObjectsOfType", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                    _mFindObjectsOfTypeAll = _tUnityObject.GetMethod("FindObjectsOfTypeAll", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                }
            }
            catch { }

            
            try
            {
                var t = typeof(EconomyPatches);
                const BindingFlags F = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
                _fC2Sel = t.GetField("_c2Sel", F);
                _fC2Exclusive = t.GetField("_c2ExclusiveIdx", F);
                _fC2Active = t.GetField("_c2Active", F);
                _fC2Panel = t.GetField("_c2Panel", F);
                _fC2PanelName = t.GetField("_c2PanelName", F);
                _fC2ConfirmOption = t.GetField("_c2ConfirmOption", F);
                _fC2ConfirmIndex = t.GetField("_c2ConfirmIndex", F);
            }
            catch { }
        }

        private static int InstallHooks(Harmony harmony)
        {
            int n = 0;
            
            n += PatchTarget(harmony, FindByArity(_tGfm, "EndStep", 0), "step.enter",
                "GameFlowManager.EndStep()", null, Post_FlowHook("EndStep"), 0, (int)Priority.Last);
            n += PatchTarget(harmony, FindByArity(_tGfm, "EndTurn", 0), "step.enter",
                "GameFlowManager.EndTurn()", null, Post_FlowHook("EndTurn"), 0, (int)Priority.Last);
            n += PatchTarget(harmony, FindByArity(_tGfm, "EvaluateCurrentStep", 0), "step.enter",
                "GameFlowManager.EvaluateCurrentStep()", null, Post_FlowHook("EvaluateCurrentStep"), 0, (int)Priority.Last);
            n += PatchTarget(harmony, FindByArity(_tGfm, "set_CurrentTurnNo", 1), "step.enter",
                "GameFlowManager.set_CurrentTurnNo(int)", null, Post_FlowHook("set_CurrentTurnNo"), 0, (int)Priority.Last);
            n += PatchTarget(harmony, FindByArity(_tGfm, "set_CurrentStepNo", 1), "step.enter",
                "GameFlowManager.set_CurrentStepNo(int)", null, Post_FlowHook("set_CurrentStepNo"), 0, (int)Priority.Last);

            
            var panel = Reflect.FindType(_asm, "DecisionPanel");
            MethodInfo setup = null;
            if (panel != null)
            {
                foreach (var m in panel.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != "Setup") continue;
                    var ps = m.GetParameters();
                    if (ps.Length == 2 && ps[0].ParameterType.Name == "DecisionData" && ps[1].ParameterType == typeof(bool))
                    { setup = m; break; }
                }
            }
            n += PatchTarget(harmony, setup, "decision.open",
                "DecisionPanel.Setup(DecisionData,bool)", null, ctx => Post_DecisionOpen(ctx.Instance, BArg(ctx, 0)), 0, (int)Priority.Last);

            
            var btn = Reflect.FindType(_asm, "TemplateDecisionOptionButton");
            var onClick = FindByArity(btn, "OnClick", 0);
            n += PatchTarget(harmony, onClick, "decision.click",
                "TemplateDecisionOptionButton.OnClick()", ctx => Pre_OptionClick(ctx.Instance), ctx => Post_OptionClick(ctx.Instance),
                (int)Priority.First, (int)Priority.Last);

            
            var dd = Reflect.FindType(_asm, "DecisionData");
            n += PatchTarget(harmony, FindExact(dd, "set_IsDone", typeof(bool)), "decision.done",
                "DecisionData.set_IsDone(bool)", null, ctx => Post_SetIsDone(ctx.Instance, BBoolArg(ctx, 0)), 0, (int)Priority.Last);

            
            
            var lua = ArticyVars.HelperType();   
                if (lua == null) lua = Reflect.FindType(_asm, "ArticyLuaHelper");
            int runHooked = PatchTarget(harmony, FindExact(lua, "Run", typeof(string)), "lua.run",
                "ArticyLuaHelper.Run(string)", ctx => Pre_LuaRun(BStr(ctx, 0)), ctx => Post_LuaT1Check(BStr(ctx, 0)), (int)Priority.First, (int)Priority.Last);
            n += runHooked;

            
            int instantHooked = PatchTarget(harmony, FindExact(lua, "RunInstant", typeof(string)), "t1.both",
                "ArticyLuaHelper.RunInstant(string) [T1 旗回读]", null, ctx => Post_LuaInstantT1Check(BStr(ctx, 0)), 0, (int)Priority.Last);
            n += instantHooked;
            var t1s = Stat("t1.both");
            t1s.Attempted = 2;
            t1s.Ok = (runHooked > 0 ? 1 : 0) + (instantHooked > 0 ? 1 : 0);
            t1s.Missing = 2 - t1s.Ok;

            
            n += PatchTarget(harmony, FindExact(typeof(Mega2), "SelfHeal", typeof(string)), "mega2.heal",
                "Mega2.SelfHeal(string)", ctx => Pre_MegaSelfHeal(BStr(ctx, 0)), ctx => Post_MegaSelfHeal(BStr(ctx, 0)),
                (int)Priority.First, (int)Priority.Last);

            
            var pm = Reflect.FindType(_asm, "PersistenceManager");
            n += PatchTarget(harmony, FindByArity(pm, "TurnSave", 1), "save.event",
                "PersistenceManager.TurnSave(Action)", ctx => Pre_SaveTurn(ctx.Instance), ctx => Post_SaveTurn(),
                (int)Priority.First, (int)Priority.Last);
            n += PatchTarget(harmony, FindByArity(pm, "Autosave", 1), "save.event",
                "PersistenceManager.Autosave(Action)", ctx => Pre_SaveAuto(ctx.Instance), ctx => Post_SaveAuto(),
                (int)Priority.First, (int)Priority.Last);
            n += PatchTarget(harmony, FindByArity(pm, "ManualSave", 2), "save.event",
                "PersistenceManager.ManualSave(string,Action)", ctx => Pre_SaveManual(ctx.Instance, BStr(ctx, 0)), ctx => Post_SaveManual(),
                (int)Priority.First, (int)Priority.Last);

            
            
            
            
            
            
            var vrmT = Reflect.FindType(_asm, "VeinsRuntimeManager");
            var addM = FindByArity(pm, "AddEntityUpdate", 3);                     
            var trackM = FindByArity(vrmT, "TrackEntityUpdate", 3);               
            const string addLabel = "PersistenceManager.AddEntityUpdate(string,string,string) [计数]";
            const string trackLabel = "VeinsRuntimeManager.TrackEntityUpdate(string,string,string) [计数]";
            int rbCount = EntityUpdateBridge.ReadBackCount();
            SafeLogInfo("[OI][probe][记账] AddEntityUpdate=" + (addM == null ? "missing" : "found")
                + " → " + EntityUpdateBridge.DescribeChannel()
                + " → 挂载目标=" + (addM != null ? addLabel : (trackM != null ? trackLabel : "none"))
                + " → 回读通道=" + (rbCount < 0 ? "读不回来" : "可用（此刻 " + rbCount + " 条）"));
            n += PatchTarget(harmony, addM != null ? addM : trackM, "save.event",
                addM != null ? addLabel : trackLabel, null, ctx => Post_AddEntityUpdate(),
                0, (int)Priority.Last);

            
            n += PatchTarget(harmony, FindByArity(_tTokenManager, "Awake", 0), "probe.tm",
                "TokenManager.Awake() [实例捕获]", null, ctx => Post_TokenManagerAwake(ctx.Instance), 0, (int)Priority.Last);

            
            var decree = Reflect.FindType(_asm, "OneTimeDecreesPanel");
            n += PatchTarget(harmony, FindByArity(decree, "OnSignConfirmed", 1), "decree.sign",
                "OneTimeDecreesPanel.OnSignConfirmed(DecreeData)", ctx => Pre_DecreeSign(ctx.Instance, BArg(ctx, 0)), ctx => Post_DecreeSign(ctx.Instance, BArg(ctx, 0)),
                (int)Priority.First, (int)Priority.Last);

            return n;
        }

        private static void DeriveHookStats()
        {
            CopyStat("decision.click", "decision.budget");
            CopyStat("decision.click", "decision.mutex");
            CopyStat("decision.click", "decision.confirm");
        }

        
        private static Action<PatchContext> Post_FlowHook(string source)
        {
            switch (source)
            {
                case "EndStep": return ctx => Post_EndStep(ctx.Instance);
                case "EndTurn": return ctx => Post_EndTurn(ctx.Instance);
                case "EvaluateCurrentStep": return ctx => Post_EvaluateCurrentStep(ctx.Instance);
                case "set_CurrentTurnNo": return ctx => Post_SetCurrentTurnNo(ctx.Instance);
                case "set_CurrentStepNo": return ctx => Post_SetCurrentStepNo(ctx.Instance);
                default: return null;
            }
        }
        
        private static void Post_TokenManagerAwake(object __instance)
        {
            try { if (__instance != null) _tmInstance = __instance; } catch { }
        }

        private static MethodInfo FindByArity(Type t, string name, int argc)
        {
            if (t == null) return null;
            try
            {
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
                {
                    if (m == null || m.Name != name) continue;
                    if (m.GetParameters().Length == argc) return m;
                }
            }
            catch { }
            return null;
        }

        private static MethodInfo FindExact(Type t, string name, params Type[] args)
        {
            if (t == null) return null;
            try
            {
                return t.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static,
                    null, args, null);
            }
            catch { return null; }
        }

        private static int PatchTarget(Harmony harmony, MethodInfo target, string type, string label,
            Action<PatchContext> prefix, Action<PatchContext> postfix, int prefixPriority, int postfixPriority)
        {
            var st = Stat(type);
            st.Attempted++;
            if (target == null)
            {
                st.Missing++;
                SafeLogWarn("[OI][fullrun] ✘ 未挂上 " + label + "（方法不存在/签名不符）");
                return 0;
            }
            try
            {
                
                
                
                
                
                
                
                
                if (prefix != null)
                    EconomyPatches.BusPreRo(harmony, BusOwnerFullRun, target, 1000 - prefixPriority, prefix);
                if (postfix != null)
                    EconomyPatches.BusPost(harmony, BusOwnerFullRun, target, 1000 - postfixPriority, postfix);
                st.Ok++;
                SafeLogInfo("[OI][fullrun] ✓ 挂上 " + label);
                return 1;
            }
            catch (Exception e)
            {
                st.Missing++;
                SafeLogWarn("[OI][fullrun] ✘ 挂 " + label + " 抛异常：" + e.GetType().Name + " — " + Short(e.Message));
                return 0;
            }
        }

        private static HookStat Stat(string type)
        {
            HookStat st;
            if (!_stats.TryGetValue(type, out st))
            {
                st = new HookStat();
                _stats[type] = st;
            }
            return st;
        }

        private static void CopyStat(string from, string to)
        {
            var a = Stat(from);
            var b = Stat(to);
            b.Attempted = a.Attempted;
            b.Ok = a.Ok;
            b.Missing = a.Missing;
        }

        
        
        
        private static void Post_EndStep(object __instance) { try { ObserveFlow(__instance, "EndStep"); } catch { } }
        private static void Post_EndTurn(object __instance) { try { ObserveFlow(__instance, "EndTurn"); } catch { } }
        private static void Post_EvaluateCurrentStep(object __instance) { try { ObserveFlow(__instance, "EvaluateCurrentStep"); } catch { } }
        private static void Post_SetCurrentTurnNo(object __instance) { try { ObserveFlow(__instance, "set_CurrentTurnNo"); } catch { } }
        private static void Post_SetCurrentStepNo(object __instance) { try { ObserveFlow(__instance, "set_CurrentStepNo"); } catch { } }

        private static void ObserveFlow(object gfm, string source)
        {
            try
            {
                if (gfm != null) _gfm = gfm;
                RefreshFlow();
                if (_turn < 0) return;
                bool changed = (_turn != _lastStepTurn || _stepNo != _lastStepNo);
                if (!changed) return;

                _lastStepTurn = _turn;
                _lastStepNo = _stepNo;
                string name = StepLabel();
                var f = new J()
                    .P("source", source)
                    .P("turnNo", _turn)
                    .P("stepNo", _stepNo)
                    .P("stepName", name)
                    .P("stepNameSource", _stepNameSource);
                Emit("step.enter", f);

                if (_turn != _lastSnapshotTurn && EconomyConfig.FullRunProbeSnapshotOnStepOn)
                {
                    _lastSnapshotTurn = _turn;
                    Snapshot("turn_boundary", null, null);
                }
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] step 钩子异常（已吞）：" + Short(e.Message)); }
        }

        private static void RefreshFlow()
        {
            try
            {
                if (_gfm == null) return;
                object t = Reflect.Prop(_gfm, "CurrentTurnNo");
                object s = Reflect.Prop(_gfm, "currentStepNo");
                if (t != null) _turn = SafeInt(t, _turn);
                if (s != null) _stepNo = SafeInt(s, _stepNo);
            }
            catch { }
        }

        private static string StepLabel()
        {
            try
            {
                if (_turn < 0) return "";
                if (_stepNameKeyTurn == _turn && _stepNameKeyStep == _stepNo && _stepName.Length > 0) return _stepName;
                _stepNameKeyTurn = _turn;
                _stepNameKeyStep = _stepNo;
                _stepName = "";
                _stepNameSource = "none";
                if (_gfm != null && _mGetStepName != null)
                {
                    try
                    {
                        object v = _mGetStepName.Invoke(_gfm, new object[] { _turn, _stepNo });
                        string s = Convert.ToString(v);
                        if (!string.IsNullOrEmpty(s)) { _stepName = s; _stepNameSource = "GetStepNameInDatabase"; return _stepName; }
                    }
                    catch { }
                }
                _stepName = "turn" + _turn + ".step" + _stepNo;
                _stepNameSource = "fallback-index";
                return _stepName;
            }
            catch { return "turn" + _turn + ".step" + _stepNo; }
        }

        
        
        
        private static void Post_DecisionOpen(object __instance, object __0)
        {
            try
            {
                if (__instance == null) return;
                RefreshFlow();
                string name = DecisionName(__0);
                object opts = GetOptions(__0);
                int optCount = Count(opts);
                object buttons = Reflect.Prop(__instance, "instantiatedDecisionOptionButtons");
                int btnCount = Count(buttons);
                bool isWar = Reflect.ToBool(Reflect.Prop(__instance, "isWarDecision"));

                var btnJ = new List<object>();
                for (int i = 0; i < btnCount; i++)
                {
                    object b = Item(buttons, i);
                    object o = b == null ? null : Reflect.Prop(b, "currentDecisionOption");
                    btnJ.Add(new J()
                        .P("slot", i)
                        .P("index", ButtonIndex(b))
                        .P("text", Cap(Text(o), 300))
                        .P("instructionHash", Hash(Instruction(o)))
                        .P("isSyntheticConfirm", IsSyntheticConfirm(b, o)));
                }

                _lastOpen = new PageCtx
                {
                    Name = name,
                    Data = __0,
                    Panel = __instance,
                    Turn = _turn,
                    StepNo = _stepNo,
                    CapturedUtc = DateTime.UtcNow
                };

                var f = new J()
                    .P("decision", name)
                    .P("optionCount", optCount)
                    .P("buttonCount", btnCount)
                    .P("buttons", btnJ)
                    .P("isWar", isWar)
                    .P("syntheticConfirmIndex", C2ConfirmIndex())
                    .P("c2Active", C2Active())
                    .P("turnNo", _turn)
                    .P("stepNo", _stepNo);
                int seq = Emit("decision.open", f);
                if (_lastOpen != null) _lastOpen.Seq = seq;
                RegisterOptionInstructions(name, opts);
                Snapshot("decision.open", name, null);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] decision.open 异常（已吞）：" + Short(e.Message)); }
        }

        private static void Pre_OptionClick(object __instance)
        {
            try
            {
                if (__instance == null) return;
                object opt = Reflect.Prop(__instance, "currentDecisionOption");
                if (opt == null) return;

                int index = ButtonIndex(__instance);
                object data = Reflect.Prop(__instance, "currentDecisionData");
                if (data == null && _lastOpen != null) data = _lastOpen.Data;
                string name = DecisionName(data);
                if (string.IsNullOrEmpty(name) && _lastOpen != null) name = _lastOpen.Name;
                string instr = Instruction(opt) ?? "";
                bool synthetic = IsSyntheticConfirm(__instance, opt);
                string kind = synthetic ? "confirm" : "option";
                int openSeq = _lastOpen == null ? -1 : _lastOpen.Seq;
                C2Selection sel = C2Sel();
                var before = sel == null ? new List<int>() : new List<int>(sel.Picked);

                var ctx = new ClickCtx();
                ctx.Decision = name;
                ctx.Index = index;
                ctx.OptionText = Text(opt);
                ctx.Instruction = instr;
                ctx.IsSynthetic = synthetic;
                ctx.OpenSeq = openSeq;
                ctx.Turn = _turn;
                ctx.StepNo = _stepNo;
                ctx.BudgetBefore = ReadBudgetOrNull();
                ctx.Cost = C2BudgetRule.Parse(instr);
                ctx.Floor = EconomyConfig.C2BudgetFloorValue;
                ctx.C2ActiveBefore = C2Active();
                ctx.PickedBefore = before;
                ctx.CanConfirmBefore = sel != null && sel.CanConfirm(out _);
                ctx.Mutex = PredictMutex(index, before, ctx.C2ActiveBefore, synthetic);
                if (sel != null && !synthetic)
                {
                    bool full = sel.Max > 0 && sel.Count >= sel.Max;
                    ctx.GateApplies = ctx.C2ActiveBefore && !sel.Contains(index) && !full;
                    ctx.Verdict = C2BudgetGate.Decide(ctx.Cost, ctx.BudgetBefore.HasValue ? ctx.BudgetBefore.Value : int.MinValue, ctx.Floor);
                }
                else
                {
                    ctx.GateApplies = false;
                }
                _click = ctx;

                var f = new J()
                    .P("decision", name)
                    .P("index", index)
                    .P("optionText", Cap(ctx.OptionText, 500))
                    .P("instructionHash", Hash(instr))
                    .P("instruction", EconomyConfig.FullRunProbeIncludeInstructionOn ? Cap(instr, 2000) : null)
                    .P("kind", kind)
                    .P("isSyntheticConfirm", synthetic)
                    .P("openSeq", openSeq)
                    .P("buttonCount", Count(Reflect.Prop(_lastOpen == null ? null : _lastOpen.Panel, "instantiatedDecisionOptionButtons")))
                    .P("c2Active", ctx.C2ActiveBefore)
                    .P("pickedBefore", before)
                    .P("cost", -ctx.Cost.Delta)
                    .P("budgetBefore", ctx.BudgetBefore)
                    .P("mutexPredicted", ctx.Mutex == null ? "" : ctx.Mutex.Reason);
                int seq = Emit("decision.click", f);
                ctx.ClickSeq = seq;

                if (synthetic) EmitConfirm(ctx);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] decision.click prefix 异常（已吞）：" + Short(e.Message)); }
        }

        private static void Post_OptionClick(object __instance)
        {
            ClickCtx c = _click;
            _click = null;
            if (c == null) return;
            try
            {
                int? after = ReadBudgetOrNull();
                C2Selection sel = C2Sel();
                var pickedAfter = sel == null ? new List<int>() : new List<int>(sel.Picked);
                bool containsBefore = c.PickedBefore != null && c.PickedBefore.Contains(c.Index);
                bool containsAfter = pickedAfter.Contains(c.Index);

                bool? applied = null;
                string gate;
                bool? allowed = null;
                string reason = "";
                int gap = 0;

                if (c.IsSynthetic)
                {
                    gate = "confirm";
                    allowed = c.CanConfirmBefore;
                    applied = c.CanConfirmBefore;
                    reason = c.CanConfirmBefore ? "confirm-accepted" : "confirm-refused";
                }
                else if (!c.C2ActiveBefore)
                {
                    gate = "not-managed";
                    reason = "C2 not active for this page";
                }
                else if (containsBefore)
                {
                    gate = "duplicate";
                    allowed = false;
                    applied = false;
                    reason = "already picked";
                }
                else if (containsAfter)
                {
                    gate = c.Verdict.Reason;
                    allowed = true;
                    applied = true;
                    reason = C2BudgetGate.WhyAllowNote(c.Verdict, c.Cost);
                }
                else
                {
                    gate = "blocked";
                    allowed = false;
                    applied = false;
                    if (c.Mutex != null) { reason = "mutex"; }
                    else if (!c.Verdict.Allow) { reason = c.Verdict.Reason; }
                    else { reason = "not-added"; }
                }
                if (c.Verdict.Reason == "deny") gap = c.Verdict.Gap;

                int? delta = (c.BudgetBefore.HasValue && after.HasValue) ? (int?)(after.Value - c.BudgetBefore.Value) : null;
                var f = new J()
                    .P("decision", c.Decision)
                    .P("index", c.Index)
                    .P("optionText", Cap(c.OptionText, 500))
                    .P("kind", c.IsSynthetic ? "confirm" : "option")
                    .P("cost", -c.Cost.Delta)
                    .P("budgetBefore", c.BudgetBefore)
                    .P("budgetAfter", after)
                    .P("delta", delta)
                    .P("gate", gate)
                    .P("allowed", allowed)
                    .P("applied", applied)
                    .P("gap", gap)
                    .P("floor", c.Floor)
                    .P("reason", reason)
                    .P("costHits", c.Cost.Hits)
                    .P("costEvidence", Cap(c.Cost.Evidence, 400))
                    .P("clickSeq", c.ClickSeq)
                    .P("openSeq", c.OpenSeq)
                    .P("c2Active", c.C2ActiveBefore)
                    .P("selectedAfter", pickedAfter)
                    .P("mutex", c.Mutex == null ? "" : c.Mutex.Reason);
                Emit("decision.budget", f);

                if (c.Mutex != null && !containsAfter && !c.IsSynthetic)
                {
                    var pair = new List<int>(c.Mutex.Against);
                    pair.Add(c.Index);
                    Emit("decision.mutex", new J()
                        .P("decision", c.Decision)
                        .P("blockedIndex", c.Index)
                        .P("against", c.Mutex.Against)
                        .P("pair", pair)
                        .P("reason", c.Mutex.Reason)
                        .P("blocked", true));
                }
                else if (c.Mutex != null && containsAfter && !c.IsSynthetic)
                {
                    EmitAnomaly("mutex.not-blocked", "blocked pair", "click applied despite mutex", c.Decision + "#" + c.Index);
                }

                if (c.GateApplies && !c.Verdict.Allow && containsAfter)
                    EmitAnomaly("budget.deny-but-applied", "not applied", "applied", c.Decision + "#" + c.Index);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] decision.budget postfix 异常（已吞）：" + Short(e.Message)); }
        }

        private static void Post_SetIsDone(object __instance, bool __0)
        {
            try
            {
                if (!__0 || __instance == null) return;
                string name = DecisionName(__instance);
                if (string.IsNullOrEmpty(name)) name = "(unknown)";
                int count;
                _doneCount.TryGetValue(name, out count);
                count++;
                _doneCount[name] = count;
                _doneTotal++;

                if (count > 1)
                {
                    EmitAnomaly("decision.done.duplicate", 1, count, name);
                }

                Emit("decision.done", new J()
                    .P("decision", name)
                    .P("doneCount", count)
                    .P("totalDone", _doneTotal)
                    .P("isDone", true));
                Snapshot("decision.done", name, null);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] decision.done 异常（已吞）：" + Short(e.Message)); }
        }

        private static void Pre_LuaRun(string __0)
        {
            try
            {
                string instr = __0 ?? "";
                string h = Hash(instr);
                int runCount;
                _luaRunCount.TryGetValue(h, out runCount);
                runCount++;
                _luaRunCount[h] = runCount;

                OptionMeta meta;
                bool matched = _optionByHash.TryGetValue(h, out meta);
                var f = new J()
                    .P("instructionHash", h)
                    .P("instruction", EconomyConfig.FullRunProbeIncludeInstructionOn ? Cap(instr, 2000) : null)
                    .P("length", instr.Length)
                    .P("matchedOption", matched)
                    .P("matchedDecision", matched ? meta.Decision : "")
                    .P("matchedText", matched ? Cap(meta.Text, 300) : "")
                    .P("runCountForHash", runCount)
                    .P("duringClick", _click != null)
                    .P("clickDecision", _click == null ? "" : _click.Decision)
                    .P("clickIndex", _click == null ? -1 : _click.Index);
                Emit("lua.run", f);

                if (matched && runCount > 1)
                    EmitAnomaly("lua.duplicate_instruction", 1, runCount, meta.Decision + " | " + Cap(meta.Text, 120));
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] lua.run 异常（已吞）：" + Short(e.Message)); }
        }

        private static void Post_LuaT1Check(string __0) { try { CheckT1("Run", __0); } catch { } }
        private static void Post_LuaInstantT1Check(string __0) { try { CheckT1("RunInstant", __0); } catch { } }

        
        
        
        private static void Pre_MegaSelfHeal(string __0)
        {
            try
            {
                if (!EconomyConfig.Mega2On) return;
                _megaBefore = ReadMegaSnapshot(__0 ?? "SelfHeal");
            }
            catch { }
        }

        private static void Post_MegaSelfHeal(string __0)
        {
            try
            {
                if (!EconomyConfig.Mega2On) return;
                EmitMegaHeal(_megaBefore, __0 ?? "SelfHeal", "Mega2.SelfHeal");
                _megaBefore = null;
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] mega2.heal 异常（已吞）：" + Short(e.Message)); }
        }

        private static void EmitMegaHeal(MegaSnap before, string where, string source)
        {
            MegaSnap after = ReadMegaSnapshot(where);
            int? n = (after == null || !after.FlagsOk) ? null : (int?)after.N;
            int? m = null;
            int? w = null;
            bool? identity = null;
            var details = new List<object>();
            bool readOk = after != null && after.ReadOk;
            if (after != null)
            {
                m = after.ReadOk ? (int?)after.M : null;
                if (before != null && before.ReadOk && after.ReadOk)
                {
                    int wrote = 0;
                    for (int i = 0; i < after.Details.Count; i++)
                    {
                        var cur = after.Details[i];
                        var old = before.Find(cur.City, cur.Status);
                        bool was = old != null && old.Present;
                        if (!was && cur.Present) wrote++;
                    }
                    w = wrote;
                }
                identity = (after.FlagsOk && after.ReadOk) ? (bool?)(after.N == after.M) : null;
                for (int i = 0; i < after.Details.Count; i++)
                {
                    var d = after.Details[i];
                    var old = before == null ? null : before.Find(d.City, d.Status);
                    details.Add(new J()
                        .P("city", d.City)
                        .P("status", d.Status)
                        .P("flag", d.Flag)
                        .P("flagValue", d.FlagValue)
                        .P("beforePresent", old == null ? null : (object)old.Present)
                        .P("afterPresent", d.Present)
                        .P("beforeCount", old == null ? null : (object)old.Count)
                        .P("afterCount", d.Count)
                        .P("duplicateCount", d.Count)
                        .P("wrote", old != null && !old.Present && d.Present)
                        .P("orphan", !d.FlagValue && d.Present));
                }
            }

            var f = new J()
                .P("where", where)
                .P("source", source)
                .P("featureEnabled", EconomyConfig.Mega2On)
                .P("N", n)
                .P("M", m)
                .P("W", w)
                .P("identity", identity)
                .P("readOk", readOk)
                .P("orphanCount", after == null ? (object)null : after.OrphanCount())
                .P("details", details);
            Emit("mega2.heal", f);
            _megaEventCounter++;

            if (identity.HasValue && identity.Value == false)
                EmitAnomaly("mega2.identity", "N == M", "N=" + n + " M=" + m, where);
            if (readOk && after != null)
            {
                for (int i = 0; i < after.Details.Count; i++)
                {
                    if (after.Details[i].Count > 1)
                        EmitAnomaly("progress.duplicate", 1, after.Details[i].Count,
                            after.Details[i].City + " | " + after.Details[i].Status);
                }
            }
        }

        private static MegaSnap ReadMegaSnapshot(string where)
        {
            var snap = new MegaSnap();
            snap.Where = where;
            snap.FlagsOk = _mIsTrue != null;
            snap.N = 0;
            snap.M = 0;
            snap.Details = new List<MegaDetail>();
            if (_mIsTrue == null) { snap.ReadOk = false; return snap; }

            for (int i = 0; i < ProgressTargets.Length; i++)
            {
                var t = ProgressTargets[i];
                if (!t.Mega2) continue;
                bool flag = LuaTrue(t.Flag);
                if (flag) snap.N++;
            }

            object tm = FindTokenManager();
            if (tm == null) { snap.ReadOk = false; return snap; }

            bool allRead = true;
            for (int i = 0; i < ProgressTargets.Length; i++)
            {
                var t = ProgressTargets[i];
                if (!t.Mega2) continue;
                string[] list; string why;
                bool ok = TryReadStatusList(tm, t.City, out list, out why);
                if (!ok) { allRead = false; list = new string[0]; }
                int count = CountOf(list, t.Status);
                bool present = count > 0;
                if (present) snap.M++;
                snap.Details.Add(new MegaDetail
                {
                    City = t.City,
                    Status = t.Status,
                    Flag = t.Flag,
                    FlagValue = LuaTrue(t.Flag),
                    Present = present,
                    Count = count
                });
            }
            snap.ReadOk = allRead;
            return snap;
        }

        private static void CheckT1(string source, string instr)
        {
            if (string.IsNullOrEmpty(instr)) return;
            bool mentions = instr.IndexOf("Turn01_InT_Investment_Highway", StringComparison.OrdinalIgnoreCase) >= 0
                         || instr.IndexOf("Turn01_InT_Investment_Railway", StringComparison.OrdinalIgnoreCase) >= 0
                         || instr.IndexOf("Decision_Turn01_InfrastructureProject", StringComparison.OrdinalIgnoreCase) >= 0;
            if (!mentions) return;
            ReadAndEmitT1(source);
        }

        









        private static void ReadAndEmitT1(string source)
        {
            bool h = LuaTrue("BaseGame.Turn01_InT_Investment_Highway");
            bool r = LuaTrue("BaseGame.Turn01_InT_Investment_Railway");
            bool flagsChanged;
            if (!_t1Seen)
            {
                _t1Seen = true;
                _lastT1Highway = h;
                _lastT1Railway = r;
                flagsChanged = true;
                if (!h && !r) return;
            }
            else
            {
                flagsChanged = (h != _lastT1Highway || r != _lastT1Railway);
                if (!flagsChanged && !(h && r)) return;
            }

            string p1s; string p2s;
            bool? lach = ReadProgressBool("Sordland_City_Lachaven", "Progress_Highway", out p1s);
            bool? hols = ReadProgressBool("Sordland_City_Holsord", "Progress_Railway", out p2s);
            bool? bothProgress = (lach.HasValue && hols.HasValue) ? (bool?)(lach.Value && hols.Value) : null;

            
            if (!flagsChanged && h && r && _t1ProgressKnown && Nullable.Equals(_lastT1BothProgress, bothProgress))
                return;

            Emit("t1.both", new J()
                .P("highway", h)
                .P("railway", r)
                .P("bothStarted", h && r)
                .P("lachavenHighway", lach)
                .P("holsordRailway", hols)
                .P("bothProgress", bothProgress)
                .P("progressReadOk", lach.HasValue && hols.HasValue)
                .P("source", source)
                .P("turnNo", _turn));

            _lastT1Highway = h;
            _lastT1Railway = r;
            _t1ProgressKnown = true;
            _lastT1BothProgress = bothProgress;

            if (h && r)
            {
                if (bothProgress == false)
                    EmitAnomaly("t1.progress_missing", "both Progress_* present", p1s + " / " + p2s, source);
                else if (bothProgress == null)
                    EmitAnomaly("t1.progress_unreadable", "readable", p1s + " / " + p2s, source);
            }
        }

        
        
        
        private static void Pre_SaveTurn(object __instance) { BeginSave("TurnSave", __instance); }
        private static void Pre_SaveAuto(object __instance) { BeginSave("Autosave", __instance); }
        private static void Pre_SaveManual(object __instance, string __0) { BeginSave("ManualSave", __instance); }

        private static void Post_SaveTurn() { EndSave("TurnSave"); }
        private static void Post_SaveAuto() { EndSave("Autosave"); }
        private static void Post_SaveManual() { EndSave("ManualSave"); }

        private static void BeginSave(string path, object pm)
        {
            try
            {
                if (!_active) return;
                _save = new SaveCtx();
                _save.Path = path;
                _save.StartTicks = Stopwatch.GetTimestamp();
                _save.EntityCount = ReadEntityUpdateCount(pm);
                _save.Source = _save.EntityCount.HasValue ? "activeSaveFile.saveData.entityUpdates" : "unreadable";
                _save.MegaCounter = _megaEventCounter;
                if (EconomyConfig.Mega2On) _megaBefore = ReadMegaSnapshot("save:" + path);
            }
            catch { }
        }

        private static void EndSave(string path)
        {
            SaveCtx c = _save;
            _save = null;
            if (c == null) return;
            try
            {
                double ms = 0;
                try { ms = (Stopwatch.GetTimestamp() - c.StartTicks) * 1000.0 / Stopwatch.Frequency; } catch { }
                int? after = ReadEntityUpdateCount(null);
                Emit("save.event", new J()
                    .P("path", path)
                    .P("elapsedMs", Math.Round(ms, 3))
                    .P("entityUpdates", c.EntityCount)
                    .P("entityUpdatesAfter", after)
                    .P("entityUpdatesSource", c.Source)
                    .P("addEntityUpdateCalls", _addEntityUpdateCalls)
                    .P("budget", ReadBudgetOrNull())
                    .P("turnNo", _turn)
                    .P("stepNo", _stepNo));

                if (EconomyConfig.FullRunProbeSnapshotOnSaveOn) Snapshot("save", null, path);

                if (EconomyConfig.Mega2On && _megaEventCounter == c.MegaCounter)
                {
                    EmitMegaHeal(_megaBefore, "save:" + path, "save-postfix-fallback");
                    _megaBefore = null;
                }
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] save.event 异常（已吞）：" + Short(e.Message)); }
        }

        private static void Post_AddEntityUpdate()
        {
            try
            {
                _addEntityUpdateCalls++;
                
                
                
                if (_addEntityUpdateCalls <= 3 || (_addEntityUpdateCalls % 25) == 0)
                {
                    int n = EntityUpdateBridge.ReadBackCount();
                    SafeLogInfo("[OI][probe][记账] 第 " + _addEntityUpdateCalls + " 次记账调用 ⇒ 回读="
                        + (n < 0 ? "读不回来" : n + " 条"));
                }
            }
            catch { }
        }

        private static int? ReadEntityUpdateCount(object pm)
        {
            try
            {
                object p = pm;
                if (p == null)
                {
                    p = FindSceneComponent(DialogueInjector.ResolveTypeSimple("PersistenceManager"));
                }
                if (p == null) return null;
                object file = Reflect.Prop(p, "activeSaveFile");
                if (file == null) return null;
                object data = Reflect.Prop(file, "saveData");
                if (data == null) return null;
                object updates = Reflect.Prop(data, "entityUpdates");
                int n = Count(updates);
                return n < 0 ? (int?)null : n;
            }
            catch { return null; }
        }

        
        
        
        private static DecreeCtx _decree;

        private static void Pre_DecreeSign(object __instance, object __0)
        {
            try
            {
                var c = new DecreeCtx();
                c.Name = DecisionName(__0);
                c.Before = ReadBudgetOrNull();
                c.StartTicks = Stopwatch.GetTimestamp();
                object props = Reflect.Prop(__0, "DecreeProperties");
                c.CostText = Str(Reflect.Prop(props, "CostText")) ?? "";
                c.EffectText = Str(Reflect.Prop(props, "OnDecreeEnact")) ?? "";
                c.IsValid = Reflect.ToBool(Reflect.Prop(__0, "IsValid"));
                c.IsEnacted = Reflect.ToBool(Reflect.Prop(__0, "IsEnacted"));
                c.PanelCount = Reflect.ToInt(Reflect.Prop(__instance, "currentEnactedDecreeCount"));
                _decree = c;
            }
            catch { }
        }

        private static void Post_DecreeSign(object __instance, object __0)
        {
            DecreeCtx c = _decree;
            _decree = null;
            if (c == null) return;
            try
            {
                int? after = ReadBudgetOrNull();
                int? delta = (c.Before.HasValue && after.HasValue) ? (int?)(after.Value - c.Before.Value) : null;
                double ms = 0;
                try { ms = (Stopwatch.GetTimestamp() - c.StartTicks) * 1000.0 / Stopwatch.Frequency; } catch { }
                Emit("decree.sign", new J()
                    .P("decree", c.Name)
                    .P("validation", c.IsValid ? "valid" : "invalid")
                    .P("isValid", c.IsValid)
                    .P("isEnacted", c.IsEnacted)
                    .P("costText", Cap(c.CostText, 300))
                    .P("effect", Cap(c.EffectText, 1000))
                    .P("budgetBefore", c.Before)
                    .P("budgetAfter", after)
                    .P("budgetDelta", delta)
                    .P("panelCount", c.PanelCount)
                    .P("elapsedMs", Math.Round(ms, 3)));
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] decree.sign 异常（已吞）：" + Short(e.Message)); }
        }

        
        
        
        private static void Snapshot(string reason, string decisionName, string savePath)
        {
            try
            {
                if (!_active) return;
                RefreshFlow();
                int? budget = ReadBudgetOrNull();
                var economy = new J()
                    .P("Economy", ReadIntOrNull("BaseGame.Economy", -20, 40))
                    .P("Gruni", ReadIntOrNull("BaseGame.Economy_Gruni", -20, 40))
                    .P("Bergia", ReadIntOrNull("BaseGame.Economy_Bergia", -20, 40))
                    .P("Lorren", ReadIntOrNull("BaseGame.Economy_Lorren", -20, 40))
                    .P("Agnland", ReadIntOrNull("BaseGame.Economy_Agnland", -20, 40));
                var flags = new J();
                for (int i = 0; i < InterestingFlags.Length; i++)
                    flags.P(InterestingFlags[i], LuaTrue(InterestingFlags[i]));
                var progress = ReadProgressSnapshot();
                CheckSnapshotAnomalies(flags, progress, reason);
                ReadAndEmitT1("snapshot");

                var f = new J()
                    .P("reason", reason)
                    .P("decision", decisionName ?? "")
                    .P("savePath", savePath ?? "")
                    .P("budget", budget)
                    .P("economy", economy)
                    .P("publicOpinion", ReadIntOrNull("BaseGame.Public_Opinion", -100, 100))
                    .P("flags", flags)
                    .P("progress", progress)
                    .P("doneTotal", _doneTotal)
                    .P("turnNo", _turn)
                    .P("stepNo", _stepNo);
                Emit("state.snapshot", f);

                if (budget.HasValue && budget.Value < 0)
                    EmitAnomaly("budget.negative", ">= 0", budget.Value, reason);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] state.snapshot 异常（已吞）：" + Short(e.Message)); }
        }

        private static J ReadProgressSnapshot()
        {
            var result = new J();
            var cities = new List<object>();
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            var present = new J();
            var dup = new J();
            object tm = FindTokenManager();
            bool any = false, all = true;
            if (tm == null)
            {
                result.P("readOk", false).P("reason", "TokenManager not found").P("cities", cities);
                return result;
            }

            for (int i = 0; i < ProgressTargets.Length; i++)
            {
                var t = ProgressTargets[i];
                string[] list; string why;
                bool ok = TryReadStatusList(tm, t.City, out list, out why);
                if (!ok) { all = false; list = new string[0]; }
                else any = true;
                int n = CountOf(list, t.Status);
                counts[t.Status] = n;
                present.P(t.Status, n > 0);
                dup.P(t.Status, n > 1);
                cities.Add(new J()
                    .P("city", t.City)
                    .P("status", t.Status)
                    .P("mega2", t.Mega2)
                    .P("readOk", ok)
                    .P("count", n)
                    .P("present", n > 0)
                    .P("reason", ok ? "" : why)
                    .P("items", Cap(Join(list), 300)));
            }
            result.P("readOk", all)
                  .P("anyRead", any)
                  .P("cities", cities)
                  .P("counts", ToJ(counts))
                  .P("present", present)
                  .P("duplicate", dup);
            return result;
        }

        
        
        
        private static int Emit(string type, J fields)
        {
            if (!_active || _writer == null) return -1;
            lock (_lock)
            {
                if (!_active) return -1;
                int per;
                _perType.TryGetValue(type, out per);
                if (_totalLines >= _normalCap || per >= _maxPerType)
                {
                    SuppressLocked(type);
                    return -1;
                }

                var root = new J();
                root.P("ts", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture))
                    .P("seq", _seq)
                    .P("type", type)
                    .P("turn", _turn)
                    .P("step", StepLabel())
                    .P("stepNo", _stepNo)
                    .P("session", _session);
                if (fields != null)
                {
                    for (int i = 0; i < fields.Count; i++) root.Add(fields[i]);
                }

                string line;
                try { line = Json.Serialize(root); }
                catch (Exception e) { SafeLogWarn("[OI][fullrun] JSON 序列化异常（事件丢弃）：" + Short(e.Message)); return -1; }
                if (!_writer.WriteLine(line))
                {
                    _active = false;
                    SafeLogError("[OI][fullrun] ✘ JSONL 写失败 ⇒ 探针停止（之后不再有事件）");
                    return -1;
                }
                int seq = _seq;
                _seq++;
                _totalLines++;
                _perType[type] = per + 1;
                if (EconomyConfig.FullRunProbeConsoleOn)
                {
                    try { _log.LogInfo("[OI][fullrun] " + line); } catch { }
                }
                return seq;
            }
        }

        private static void SuppressLocked(string type)
        {
            int n;
            _suppressedByType.TryGetValue(type, out n);
            _suppressedByType[type] = n + 1;
            _suppressedTotal++;
            _suppressedSinceReport++;
            if (_suppressedSinceReport >= _suppressEvery) WriteSuppressedLocked("periodic");
        }

        private static void WriteSuppressedLocked(string reason)
        {
            if (_writer == null || _totalLines >= _maxLines) return;
            var cum = new J();
            int total = 0;
            foreach (var kv in _suppressedByType) { cum.P(kv.Key, kv.Value); total += kv.Value; }
            bool hardCap = _totalLines >= _maxLines - 1;
            var root = new J();
            root.P("ts", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture))
                .P("seq", _seq)
                .P("type", "probe.suppressed")
                .P("turn", _turn)
                .P("step", StepLabel())
                .P("stepNo", _stepNo)
                .P("session", _session)
                .P("reason", reason)
                .P("suppressedCumulative", cum)
                .P("suppressedTotal", total)
                .P("sinceLastReport", _suppressedSinceReport)
                .P("linesWritten", _totalLines)
                .P("maxLines", _maxLines)
                .P("maxPerType", _maxPerType)
                .P("hardCap", hardCap || _hardCapReported);
            string line;
            try { line = Json.Serialize(root); } catch { return; }
            if (!_writer.WriteLine(line)) { _active = false; return; }
            _seq++;
            _totalLines++;
            _suppressedSinceReport = 0;
            if (_totalLines >= _maxLines - 1) _hardCapReported = true;
        }

        private static void EmitAnomaly(string type, object expected, object actual, string context)
        {
            try
            {
                string key = type + "|" + _turn + "|" + (context ?? "");
                if (!_anomalyKeys.Add(key)) return;
                Emit("anomaly", new J()
                    .P("anomaly", type)
                    .P("expected", expected)
                    .P("actual", actual)
                    .P("context", Cap(context ?? "", 500)));
            }
            catch { }
        }

        private static void EmitSessionStart(int hooked)
        {
            try
            {
                var hooks = new J();
                int totalAttempt = 0, totalOk = 0, totalMissing = 0;
                foreach (var kv in _stats)
                {
                    hooks.P(kv.Key, new J()
                        .P("attempted", kv.Value.Attempted)
                        .P("ok", kv.Value.Ok)
                        .P("missing", kv.Value.Missing));
                    totalAttempt += kv.Value.Attempted;
                    totalOk += kv.Value.Ok;
                    totalMissing += kv.Value.Missing;
                }
                var cfg = new J()
                    .P("probeEnabled", true)
                    .P("dir", ProbePaths.Resolve(EconomyConfig.FullRunProbeDirValue))
                    .P("file", _filePath)
                    .P("maxLines", _maxLines)
                    .P("maxPerType", _maxPerType)
                    .P("suppressEvery", _suppressEvery)
                    .P("snapshotOnSave", EconomyConfig.FullRunProbeSnapshotOnSaveOn)
                    .P("snapshotOnStep", EconomyConfig.FullRunProbeSnapshotOnStepOn)
                    .P("includeInstruction", EconomyConfig.FullRunProbeIncludeInstructionOn)
                    .P("console", EconomyConfig.FullRunProbeConsoleOn)
                    .P("c2MultiSelect", EconomyConfig.C2MultiSelectOn)
                    .P("c2Engine", EconomyConfig.C2EngineValue)
                    .P("mega2", EconomyConfig.Mega2On)
                    .P("t1Both", EconomyConfig.T1BothOn);
                var f = new J()
                    .P("plugin", Plugin.PluginVersion)
                    .P("assembly", _asm == null ? "" : _asm.GetName().Name)
                    .P("session", _session)
                    .P("startedAt", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture))
                    .P("runtime", Environment.Version.ToString())
                    .P("turnSource", "GameFlowManager.currentTurnNo/currentStepNo; step name via GetStepNameInDatabase(turnNo,stepNo)")
                    .P("hooksHooked", hooked)
                    .P("hooksAttempted", totalAttempt)
                    .P("hooksOk", hooked)
                    .P("hooksOkAll", totalOk)
                    .P("hooksMissing", totalMissing)
                    .P("cfg", cfg)
                    .P("hooks", hooks);
                Emit("session.start", f);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] session.start 异常（已吞）：" + Short(e.Message)); }
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            try
            {
                lock (_lock)
                {
                    if (_writer == null) return;
                    if (_suppressedSinceReport > 0) WriteSuppressedLocked("process-exit");
                    _writer.Flush();
                }
            }
            catch { }
        }

        
        
        
        private static bool LuaTrue(string cond)
        {
            try
            {
                if (_mIsTrue == null || string.IsNullOrEmpty(cond)) return false;
                object v = _mIsTrue.Invoke(null, new object[] { cond });
                return v is bool && (bool)v;
            }
            catch { return false; }
        }

        private static int ReadIntVar(string name, int lo, int hi)
        {
            if (_mIsTrue == null) return int.MinValue;
            for (int v = lo; v <= hi; v++)
            {
                if (LuaTrue(name + " == " + v.ToString(CultureInfo.InvariantCulture))) return v;
            }
            return int.MinValue;
        }

        private static int? ReadBudgetOrNull()
        {
            int v = ReadIntVar("BaseGame.GovernmentBudget", 0, 24);
            if (v == int.MinValue) v = ReadIntVar("BaseGame.GovernmentBudget", -40, 120);
            return v == int.MinValue ? (int?)null : v;
        }

        private static int? ReadIntOrNull(string name, int lo, int hi)
        {
            int v = ReadIntVar(name, lo, hi);
            return v == int.MinValue ? (int?)null : v;
        }

        private static object FindTokenManager()
        {
            try
            {
                
                object tm = _tmInstance;
                if (tm != null) return tm;
                
                if (_tTokenManager == null) _tTokenManager = DialogueInjector.ResolveTypeSimple("TokenManager");
                tm = FindSceneComponent(_tTokenManager);
                if (tm != null) _tmInstance = tm;
                return tm;
            }
            catch { return null; }
        }

        
        private static void DropTokenManagerIfDead()
        {
            try { _tmInstance = null; } catch { }
        }

        private static object FindSceneComponent(Type t)
        {
            try
            {
                if (t == null) return null;
                if (_tUnityObject == null) _tUnityObject = DialogueInjector.ResolveType("UnityEngine.Object");
                if (_tUnityObject == null) return null;
                if (_mFindObjectsOfType == null)
                    _mFindObjectsOfType = _tUnityObject.GetMethod("FindObjectsOfType", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                if (_mFindObjectsOfTypeAll == null)
                    _mFindObjectsOfTypeAll = _tUnityObject.GetMethod("FindObjectsOfTypeAll", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                Array arr = null;
                if (_mFindObjectsOfType != null)
                {
                    try { arr = _mFindObjectsOfType.Invoke(null, new object[] { t }) as Array; } catch { }
                }
                if ((arr == null || arr.Length == 0) && _mFindObjectsOfTypeAll != null)
                {
                    try { arr = _mFindObjectsOfTypeAll.Invoke(null, new object[] { t }) as Array; } catch { }
                }
                if (arr == null) return null;
                for (int i = 0; i < arr.Length; i++) { object o = arr.GetValue(i); if (o != null) return o; }
            }
            catch { }
            return null;
        }

        private static bool TryReadStatusList(object tm, string city, out string[] items, out string why)
        {
            items = null;
            why = "";
            if (tm == null) { why = "TokenManager=null"; return false; }
            if (_mGetTokenData == null)
            {
                if (_tTokenManager == null) _tTokenManager = DialogueInjector.ResolveTypeSimple("TokenManager");
                _mGetTokenData = FindExact(_tTokenManager, "GetTokenDataByTokenDataNameInDatabase", typeof(string));
            }
            if (_mGetTokenData == null) { why = "GetTokenData 未解析"; return false; }
            try
            {
                object td = _mGetTokenData.Invoke(tm, new object[] { city });
                if (td == null) { why = "返回 null（城市不在当前地图）"; return false; }
                object list = Reflect.Prop(td, "StatusEffects");
                if (list == null) { why = "StatusEffects=null"; return false; }
                int n = Count(list);
                if (n < 0) { why = "StatusEffects.Count 读不到"; return false; }
                items = new string[n];
                for (int i = 0; i < n; i++)
                {
                    object v = Item(list, i);
                    items[i] = Str(v) ?? "";
                }
                return true;
            }
            catch (Exception e)
            {
                
                string tn = e.GetType().Name;
                if (tn == "NullReferenceException" || tn == "MissingReferenceException") DropTokenManagerIfDead();
                why = tn + " — " + Short(e.Message);
                return false;
            }
        }

        private static bool? ReadProgressBool(string city, string status, out string detail)
        {
            detail = "";
            try
            {
                object tm = FindTokenManager();
                if (tm == null) { detail = "TokenManager=null"; return null; }
                string[] list; string why;
                if (!TryReadStatusList(tm, city, out list, out why)) { detail = why; return null; }
                int n = CountOf(list, status);
                detail = city + ":" + status + " ×" + n;
                return n > 0;
            }
            catch (Exception e) { detail = e.GetType().Name; return null; }
        }

        
        
        
        private static C2Selection C2Sel()
        {
            try { return _fC2Sel == null ? null : _fC2Sel.GetValue(null) as C2Selection; } catch { return null; }
        }

        private static HashSet<int> C2Exclusive()
        {
            try { return _fC2Exclusive == null ? null : _fC2Exclusive.GetValue(null) as HashSet<int>; } catch { return null; }
        }

        private static bool C2Active()
        {
            try { return _fC2Active != null && Convert.ToBoolean(_fC2Active.GetValue(null)); } catch { return false; }
        }

        private static int C2ConfirmIndex()
        {
            try { return _fC2ConfirmIndex == null ? -1 : Convert.ToInt32(_fC2ConfirmIndex.GetValue(null)); } catch { return -1; }
        }

        private static object C2ConfirmOption()
        {
            try { return _fC2ConfirmOption == null ? null : _fC2ConfirmOption.GetValue(null); } catch { return null; }
        }

        private static bool IsSyntheticConfirm(object button, object option)
        {
            try
            {
                object co = C2ConfirmOption();
                if (co != null && ReferenceEquals(co, option)) return true;
                int ci = C2ConfirmIndex();
                if (ci >= 0 && ButtonIndex(button) == ci) return true;
            }
            catch { }
            return false;
        }

        private static MutexPred PredictMutex(int idx, List<int> picked, bool c2Active, bool synthetic)
        {
            try
            {
                if (!c2Active || synthetic) return null;
                var ex = C2Exclusive();
                if (ex == null || ex.Count == 0) return null;
                bool idxEx = ex.Contains(idx);
                if (idxEx)
                {
                    var ag = new List<int>();
                    for (int i = 0; i < picked.Count; i++) if (!ex.Contains(picked[i])) ag.Add(picked[i]);
                    if (ag.Count > 0) return new MutexPred { Against = ag, Reason = "exclusive vs non-exclusive" };
                }
                else
                {
                    var ag = new List<int>();
                    for (int i = 0; i < picked.Count; i++) if (ex.Contains(picked[i])) ag.Add(picked[i]);
                    if (ag.Count > 0) return new MutexPred { Against = ag, Reason = "non-exclusive vs exclusive" };
                }
            }
            catch { }
            return null;
        }

        private static void EmitConfirm(ClickCtx c)
        {
            try
            {
                C2Selection sel = C2Sel();
                var selected = sel == null ? new List<int>() : new List<int>(sel.Picked);
                var hashes = new List<object>();
                var uniq = new List<object>();
                var texts = new List<object>();
                var kinds = new List<object>();
                var regions = new List<object>();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                object panel = null;
                try { panel = _fC2Panel == null ? null : _fC2Panel.GetValue(null); } catch { }
                object data = panel == null ? null : Reflect.Prop(panel, "currentDecisionData");
                if (data == null && _lastOpen != null) data = _lastOpen.Data;
                object opts = GetOptions(data);
                int veto = 0, invest = 0;
                for (int i = 0; i < selected.Count; i++)
                {
                    object o = Item(opts, selected[i]);
                    string instr = Instruction(o) ?? "";
                    string h = Hash(instr);
                    hashes.Add(h);
                    if (seen.Add(h)) uniq.Add(h);
                    texts.Add(Cap(Text(o), 300));
                    List<string> rs;
                    string kind = Classify(instr, out rs);
                    kinds.Add(kind);
                    if (kind == "veto" || kind == "empty") veto++; else invest++;
                    for (int r = 0; r < rs.Count; r++) if (!regions.Contains(rs[r])) regions.Add(rs[r]);
                }
                bool can = sel != null && sel.CanConfirm(out _);
                Emit("decision.confirm", new J()
                    .P("decision", c.Decision)
                    .P("openSeq", c.OpenSeq)
                    .P("selected", selected)
                    .P("selectedCount", selected.Count)
                    .P("min", sel == null ? 0 : sel.Min)
                    .P("max", sel == null ? 0 : sel.Max)
                    .P("canConfirm", can)
                    .P("instructionHashes", hashes)
                    .P("uniqueInstructionHashes", uniq)
                    .P("optionTexts", texts)
                    .P("kinds", kinds)
                    .P("regions", regions)
                    .P("vetoCount", veto)
                    .P("investCount", invest)
                    .P("syntheticConfirmIndex", c.Index));

                if (veto > 0 && invest > 0)
                    EmitAnomaly("confirm.veto_and_invest", "not both", "veto=" + veto + " invest=" + invest, c.Decision);
                if (sel != null && uniq.Count != selected.Count)
                    EmitAnomaly("confirm.duplicate_instruction", selected.Count, uniq.Count, c.Decision);
            }
            catch (Exception e) { SafeLogWarn("[OI][fullrun] decision.confirm 异常（已吞）：" + Short(e.Message)); }
        }

        private static void RegisterOptionInstructions(string decision, object opts)
        {
            try
            {
                int n = Count(opts);
                for (int i = 0; i < n; i++)
                {
                    object o = Item(opts, i);
                    string instr = Instruction(o) ?? "";
                    if (instr.Length == 0) continue;
                    string h = Hash(instr);
                    if (!_optionByHash.ContainsKey(h))
                        _optionByHash[h] = new OptionMeta { Decision = decision, Text = Text(o) };
                }
            }
            catch { }
        }

        private static object GetOptions(object data)
        {
            try
            {
                object props = data == null ? null : Reflect.Prop(data, "DecisionProperties");
                return props == null ? null : Reflect.Prop(props, "Options");
            }
            catch { return null; }
        }

        private static string DecisionName(object data)
        {
            try
            {
                if (data == null) return "";
                object v = Reflect.Prop(data, "NameInDatabase") ?? Reflect.Prop(data, "Path") ?? Reflect.Prop(data, "Id");
                return v == null ? "" : Convert.ToString(v);
            }
            catch { return ""; }
        }

        private static string Instruction(object option)
        {
            try { return option == null ? "" : (Convert.ToString(Reflect.Prop(option, "Instruction")) ?? ""); }
            catch { return ""; }
        }

        private static string Text(object option)
        {
            try { return option == null ? "" : (Convert.ToString(Reflect.Prop(option, "Text")) ?? ""); }
            catch { return ""; }
        }

        private static int ButtonIndex(object button)
        {
            try
            {
                object v = button == null ? null : Reflect.Prop(button, "index");
                return v == null ? -1 : SafeInt(v, -1);
            }
            catch { return -1; }
        }

        private static string Classify(string instr, out List<string> regions)
        {
            regions = new List<string>();
            if (string.IsNullOrEmpty(instr)) return "empty";
            for (int i = 0; i < RegionNames.Length; i++)
                if (instr.IndexOf("Economy_" + RegionNames[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    regions.Add(RegionNames[i]);
            if (instr.IndexOf("GovernmentBudget", StringComparison.OrdinalIgnoreCase) >= 0 || regions.Count > 0)
                return "invest";
            return "veto";
        }

        
        
        
        private static int Count(object list) { try { return Reflect.ListCount(list); } catch { return -1; } }

        private static object Item(object list, int i)
        {
            try
            {
                if (list == null || i < 0) return null;
                var t = list.GetType();
                var m = t.GetMethod("get_Item", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (m != null && m.GetParameters().Length == 1) return m.Invoke(list, new object[] { i });
                var p = t.GetProperty("Item", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (p != null && p.GetIndexParameters().Length == 1) return p.GetValue(list, new object[] { i });
            }
            catch { }
            return null;
        }

        private static int CountOf(string[] arr, string value)
        {
            if (arr == null || value == null) return 0;
            int c = 0;
            for (int i = 0; i < arr.Length; i++) if (string.Equals(arr[i], value, StringComparison.Ordinal)) c++;
            return c;
        }

        private static string Join(string[] arr)
        {
            if (arr == null) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < arr.Length; i++) { if (i > 0) sb.Append(", "); sb.Append(arr[i]); }
            return sb.ToString();
        }

        private static object JVal(J j, string key)
        {
            if (j == null) return null;
            for (int i = 0; i < j.Count; i++) if (j[i].Key == key) return j[i].Value;
            return null;
        }

        private static void CheckSnapshotAnomalies(J flags, J progress, string reason)
        {
            try
            {
                J dup = JVal(progress, "duplicate") as J;
                if (dup != null)
                {
                    for (int i = 0; i < dup.Count; i++)
                    {
                        if (dup[i].Value is bool && (bool)dup[i].Value)
                            EmitAnomaly("progress.duplicate", 1, "duplicate", dup[i].Key);
                    }
                }

                object ro = JVal(progress, "readOk");
                J present = JVal(progress, "present") as J;
                if (!(ro is bool) || !(bool)ro || present == null) return;

                int n = 0, m = 0;
                for (int i = 0; i < ProgressTargets.Length; i++)
                {
                    var t = ProgressTargets[i];
                    if (!t.Mega2) continue;
                    object fv = JVal(flags, t.Flag);
                    if (fv is bool && (bool)fv) n++;
                    object pv = JVal(present, t.Status);
                    if (pv is bool && (bool)pv) m++;
                }
                if (n != m) EmitAnomaly("mega2.identity", "N == M", "N=" + n + " M=" + m, reason);

                object hf = JVal(flags, "BaseGame.Turn01_InT_Investment_Highway");
                object rf = JVal(flags, "BaseGame.Turn01_InT_Investment_Railway");
                if (hf is bool && (bool)hf && rf is bool && (bool)rf)
                {
                    object hp = JVal(present, "Progress_Highway");
                    object rp = JVal(present, "Progress_Railway");
                    bool hOk = hp is bool && (bool)hp;
                    bool rOk = rp is bool && (bool)rp;
                    if (!hOk || !rOk) EmitAnomaly("t1.progress_missing", "both Progress_* present", "highway=" + hOk + " railway=" + rOk, reason);
                }
            }
            catch { }
        }

        private static J ToJ(Dictionary<string, int> d)
        {
            var j = new J();
            foreach (var kv in d) j.P(kv.Key, kv.Value);
            return j;
        }

        private static string Hash(string s)
        {
            
            ulong h = 14695981039346656037UL;
            if (s != null)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(s);
                for (int i = 0; i < bytes.Length; i++) { h ^= bytes[i]; h *= 1099511628211UL; }
            }
            return h.ToString("x16", CultureInfo.InvariantCulture);
        }

        private static int SafeInt(object v, int dflt)
        {
            try { return v == null ? dflt : Convert.ToInt32(v, CultureInfo.InvariantCulture); }
            catch { return dflt; }
        }

        private static string Str(object v)
        {
            try { return v == null ? null : Convert.ToString(v); } catch { return null; }
        }

        private static string Cap(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            s = s.Replace("\r", " ").Replace("\n", " ");
            return s.Length <= max ? s : s.Substring(0, max) + "…";
        }

        private static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace('\r', ' ').Replace('\n', ' ').Trim();
            return s.Length <= 180 ? s : s.Substring(0, 180) + "…";
        }

        private static void SafeLogInfo(string s) { try { if (_log != null) _log.LogInfo(s); } catch { } }
        private static void SafeLogWarn(string s) { try { if (_log != null) _log.LogWarning(s); } catch { } }
        private static void SafeLogError(string s) { try { if (_log != null) _log.LogError(s); } catch { } }
        private static void WarnOnce(string key, string msg)
        {
            try { if (_warned.Add(key)) SafeLogWarn(msg); } catch { }
        }
        private static readonly HashSet<string> _warned = new HashSet<string>(StringComparer.Ordinal);

        
        
        
        private sealed class HookStat { public int Attempted; public int Ok; public int Missing; }

        private sealed class PageCtx
        {
            public int Seq = -1;
            public string Name = "";
            public object Data;
            public object Panel;
            public int Turn;
            public int StepNo;
            public DateTime CapturedUtc;
        }

        private sealed class ClickCtx
        {
            public int ClickSeq = -1;
            public string Decision = "";
            public int Index = -1;
            public string OptionText = "";
            public string Instruction = "";
            public bool IsSynthetic;
            public int OpenSeq = -1;
            public int Turn;
            public int StepNo;
            public int? BudgetBefore;
            public C2BudgetCost Cost;
            public int Floor;
            public bool C2ActiveBefore;
            public List<int> PickedBefore = new List<int>();
            public bool CanConfirmBefore;
            public bool GateApplies;
            public C2BudgetVerdict Verdict;
            public MutexPred Mutex;
        }

        private sealed class MutexPred
        {
            public List<int> Against = new List<int>();
            public string Reason = "";
        }

        private sealed class SaveCtx
        {
            public string Path = "";
            public long StartTicks;
            public int? EntityCount;
            public string Source = "";
            public long MegaCounter;
        }

        private sealed class DecreeCtx
        {
            public string Name = "";
            public int? Before;
            public long StartTicks;
            public string CostText = "";
            public string EffectText = "";
            public bool IsValid;
            public bool IsEnacted;
            public int PanelCount;
        }

        private sealed class OptionMeta
        {
            public string Decision = "";
            public string Text = "";
        }

        private sealed class CityTarget
        {
            public readonly string City;
            public readonly string Status;
            public readonly string Flag;
            public readonly bool Mega2;
            public CityTarget(string city, string status, bool mega2)
            {
                City = city; Status = status; Mega2 = mega2;
                Flag = mega2 ? ("BaseGame.Decision_Turn06_Megaproject_" + Mega2FlagSuffix(city)) : "";
            }
            private static string Mega2FlagSuffix(string city)
            {
                if (city == "Sordland_City_Benfi") return "Benfi";
                if (city == "Sordland_City_Conriat") return "Conriat";
                if (city == "Sordland_City_Morna") return "Morna";
                if (city == "Sordland_City_Sarna") return "Sarna";
                return "";
            }
        }

        private sealed class MegaSnap
        {
            public string Where = "";
            public bool ReadOk;
            public bool FlagsOk;
            public int N;
            public int M;
            public List<MegaDetail> Details = new List<MegaDetail>();
            public int OrphanCount()
            {
                int n = 0;
                for (int i = 0; i < Details.Count; i++) if (!Details[i].FlagValue && Details[i].Present) n++;
                return n;
            }
            public MegaDetail Find(string city, string status)
            {
                for (int i = 0; i < Details.Count; i++)
                    if (Details[i].City == city && Details[i].Status == status) return Details[i];
                return null;
            }
        }

        private sealed class MegaDetail
        {
            public string City = "";
            public string Status = "";
            public string Flag = "";
            public bool FlagValue;
            public bool Present;
            public int Count;
        }

        
        
        
        private static class Json
        {
            public static string Serialize(object v)
            {
                var sb = new StringBuilder(1024);
                Write(sb, v);
                return sb.ToString();
            }

            private static void Write(StringBuilder sb, object v)
            {
                if (v == null) { sb.Append("null"); return; }
                if (v is string) { Str(sb, (string)v); return; }
                if (v is bool) { sb.Append((bool)v ? "true" : "false"); return; }
                if (v is int) { sb.Append(((int)v).ToString(CultureInfo.InvariantCulture)); return; }
                if (v is long) { sb.Append(((long)v).ToString(CultureInfo.InvariantCulture)); return; }
                if (v is double) { sb.Append(((double)v).ToString("0.###", CultureInfo.InvariantCulture)); return; }
                if (v is float) { sb.Append(((float)v).ToString("0.###", CultureInfo.InvariantCulture)); return; }
                if (v is J)
                {
                    var j = (J)v;
                    sb.Append('{');
                    for (int i = 0; i < j.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        Str(sb, j[i].Key);
                        sb.Append(':');
                        Write(sb, j[i].Value);
                    }
                    sb.Append('}');
                    return;
                }
                if (v is System.Collections.IEnumerable)
                {
                    sb.Append('[');
                    bool first = true;
                    foreach (var x in (System.Collections.IEnumerable)v)
                    {
                        if (!first) sb.Append(',');
                        first = false;
                        Write(sb, x);
                    }
                    sb.Append(']');
                    return;
                }
                
                
                
                
                
                
                if (v != null)
                {
                    var listItems = Il2CppListScan.Items(v);
                    
                    
                    if (listItems == null)
                    {
                        try
                        {
                            var gm = v.GetType().GetMethod("get_Count",
                                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                null, Type.EmptyTypes, null);
                            if (gm != null)
                            {
                                int n = Convert.ToInt32(gm.Invoke(v, null));
                                var idx = n >= 0 ? Il2CppListScan.IntIndexer(v) : null;
                                if (idx != null)
                                {
                                    listItems = new List<object>(n);
                                    for (int i = 0; i < n; i++)
                                    {
                                        object e = null;
                                        try { e = idx.Invoke(v, new object[] { i }); } catch { }
                                        listItems.Add(e);
                                    }
                                }
                            }
                        }
                        catch { listItems = null; }
                    }
                    if (listItems != null)
                    {
                        sb.Append('[');
                        bool first2 = true;
                        for (int i = 0; i < listItems.Count; i++)
                        {
                            if (!first2) sb.Append(',');
                            first2 = false;
                            Write(sb, listItems[i]);
                        }
                        sb.Append(']');
                        return;
                    }
                }
                Str(sb, Convert.ToString(v, CultureInfo.InvariantCulture));
            }

            private static void Str(StringBuilder sb, string s)
            {
                if (s == null) { sb.Append("null"); return; }
                sb.Append('"');
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    switch (c)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\b': sb.Append("\\b"); break;
                        case '\f': sb.Append("\\f"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            else sb.Append(c);
                            break;
                    }
                }
                sb.Append('"');
            }
        }

        private sealed class J : List<KeyValuePair<string, object>>
        {
            public J P(string key, object value)
            {
                Add(new KeyValuePair<string, object>(key, value));
                return this;
            }
        }

        private sealed class JsonlWriter
        {
            private FileStream _fs;
            private StreamWriter _sw;

            public bool Open(string path)
            {
                try
                {
                    _fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite, 8192, false);
                    _sw = new StreamWriter(_fs, new UTF8Encoding(false));
                    _sw.NewLine = "\n";
                    _sw.AutoFlush = true;
                    return true;
                }
                catch
                {
                    try { if (_sw != null) _sw.Dispose(); } catch { }
                    try { if (_fs != null) _fs.Dispose(); } catch { }
                    _sw = null; _fs = null;
                    return false;
                }
            }

            public bool WriteLine(string line)
            {
                try
                {
                    if (_sw == null) return false;
                    _sw.WriteLine(line);
                    _sw.Flush();
                    return true;
                }
                catch { return false; }
            }

            public void Flush()
            {
                try { if (_sw != null) _sw.Flush(); } catch { }
            }
        }
    }
}
