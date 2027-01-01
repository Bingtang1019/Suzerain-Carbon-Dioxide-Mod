























































































































using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    
    internal sealed class Mega2Building
    {
        
        internal readonly string Name;
        
        internal readonly string Flag;
        
        internal readonly string City;
        
        internal readonly string Status;
        









        internal readonly int FallbackSlot;

        








        internal readonly string Policy;

        





        internal readonly string[] BuiltOnComplete;

        
        internal readonly string[] RemovedOnComplete;

        



        internal readonly string NewsFlag;

        internal Mega2Building(string name, string flag, string city, string status, int fallbackSlot, string policy,
                               string[] builtOnComplete, string[] removedOnComplete, string newsFlag)
        {
            Name = name; Flag = flag; City = city; Status = status; FallbackSlot = fallbackSlot; Policy = policy;
            BuiltOnComplete = builtOnComplete ?? new string[0];
            RemovedOnComplete = removedOnComplete ?? new string[0];
            NewsFlag = newsFlag ?? "";
        }
    }

    


    internal static class Mega2
    {
        
        




        
        
        internal static bool Enabled { get { return Oikonomia.EconomyConfig.Mega2On; } }

        




        internal static bool ForceBuilt { get { return Oikonomia.EconomyConfig.Mega2ForceBuiltOn; } }
        
        internal static bool SyncBuilt { get { return Oikonomia.EconomyConfig.Mega2SyncBuiltOn; } }

        







        internal static readonly bool UseNativeAddStatus = true;

        
        internal static readonly bool UseEntityUpdateFallback = true;

        
        internal static readonly bool HealOnLoad = true;

        
        private const string FlagPrefix = "BaseGame.Decision_Turn06_Megaproject_";
        private const string FlagNoInvestment = "BaseGame.Decision_Turn06_Megaproject_NoInvestment";
        private const string FlagStarted2nd = "BaseGame.Turn06_EnT_Started2ndMegaproject";

        
        private static readonly Mega2Building[] Buildings = new[]
        {
            new Mega2Building("Benfi",   FlagPrefix + "Benfi",   "Sordland_City_Benfi",   "Progress_InternationalAirport", 3, "BaseGame.Policy_Economy_AirportProject",
                new[] { "City_TheJewel", "City_RapidGrowth" }, null,
                "BaseGameSupport.News_Turn09_LT_BenfiAirport_Opens"),
            new Mega2Building("Conriat", FlagPrefix + "Conriat", "Sordland_City_Conriat", "Progress_IndustrialZone",       2, "BaseGame.Policy_Economy_IndustrialZone",
                new[] { "City_IndustrialCenter", "City_RapidGrowth", "City_IncreasedBusinessTrade" }, null,
                "BaseGameSupport.News_Turn09_HP_ConriatIndustrial_Opens"),
            new Mega2Building("Morna",   FlagPrefix + "Morna",   "Sordland_City_Morna",   "Progress_SeaPort",              3, "BaseGame.Policy_Economy_PortProject",
                new[] { "City_MornaPort", "City_RapidGrowth" }, new[] { "City_DecreasingJobOpenings" },
                "BaseGameSupport.News_Turn09_HP_MornaPort_Opens"),
            new Mega2Building("Sarna",   FlagPrefix + "Sarna",   "Sordland_City_Sarna",   "Progress_AgriculturalZone",     2, "BaseGame.Policy_Economy_AgriculturalZone",
                new[] { "City_SarnaAgricultureCity", "City_RapidGrowth" }, null,
                ""),   
        };

        
        private static ManualLogSource _log;
        private static bool _installed;
        private static readonly HashSet<string> _onceKeys = new HashSet<string>();
        private static int _lastN = int.MinValue;
        private static int _lastM = int.MinValue;

        







        internal static string LastPlayerLine = "";
        
        private static string _announcedKey = "";

        
        private static bool _refReady;
        private static bool _refBroken;
        private static string _refWhy = "";
        



        private static MethodInfo _mIsTrue;
        




        private static MethodInfo _mRunInstant;        
        private static MethodInfo _mGetTokenData;      
        



        private static MethodInfo _mAddTokenStatus;
        











        private static MethodInfo _mAddTokenStatusImmediate;
        


        private static MethodInfo _mOnStatusAdded;
        

        private static MethodInfo _mAddTokenStatus3;
        private static MethodInfo _mApplyEntityUpdates;
        


        private static ConstructorInfo _cEntityUpdate; 
        
        private static PropertyInfo[] _entityUpdateSetters;
        private static Type _tTokenManager;
        
        private static Type _tMapLayerManager;
        
        private static Mega2Core.Capabilities _caps;
        



        private static object _tmInstance;

        





        internal static object TmInstance { get { return _tmInstance; } }
        private static Type _tLuaHelper;

        
        
        
        
        private static MethodInfo _mScheduleProgress;   
        private static MethodInfo _mIsStatusInToken;    
        private static MethodInfo _mRemoveTokenStatusMap; 
        
        private static MethodInfo _mRemoveTokenStatusStr2;
        private static Type _tEntityDataManager;        
        private static Type _tMapTokenData;             
        private static Type _tEffect;                   

        



        private const int ScheduleTurns = 4;

        
        
        
        





        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwner = "Oikonomia.Mega2";

        
        private const int BusPrioDefault = 600;

        
        private const int BusPrioPrefixSave = 610;

        
        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();
        private static bool _busConfigured;

        
        private static void EnsureBus()
        {
            if (_busConfigured) return;
            try
            {
                PatchBus.Configure(null, line => { try { _log?.LogInfo(line); } catch { } });
                _busConfigured = true;
            }
            catch (Exception e)
            {
                
                try { Warn("[OI][mega2][bus] Configure 失败（订阅仍继续，但可能没有 [bus] 日志）："
                    + e.GetType().Name + " — " + Short(e.Message)); } catch { }
            }
        }

        





        internal static void DisposeBusSubs()
        {
            for (int i = _busSubs.Count - 1; i >= 0; i--)
            { try { _busSubs[i].Dispose(); } catch { } }
            _busSubs.Clear();
        }

        
        private static string BusStr0(PatchContext ctx)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && a.Length > 0 ? a[0] as string : null; }
            catch { return null; }
        }

        internal static void InstallMega2(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            try
            {
                if (_log == null) { try { _log = Logger.CreateLogSource("Oikonomia.Mega2"); } catch { } }

                if (!Enabled)
                {
                    Info("[OI][mega2][install] 开关关闭（Mega2.Enabled=false）⇒ 不挂任何钩子、零行为变化"
                       + "（分母：候选挂点 4 个 / 本次挂 0 个）");
                    return;
                }
                if (_installed)
                {
                    Info("[OI][mega2][install] 已挂过，跳过重复安装（幂等）");
                    return;
                }

                ResolveReflection(asm);   
                EnsureBus();              

                
                
                
                
                
                
                
                
                var led = new Mega2Core.InstallLedger();

                var persistence = DialogueInjector.ResolveTypeSimple("PersistenceManager");
                if (persistence == null)
                {
                    miss++;
                    
                    for (int i = 0; i < 4; i++) { led.Candidate(); led.Outcome(1); }
                    Err("[OI][mega2][install] ✘✘ 找不到 PersistenceManager 类型 ⇒ 4 个存档入口全部不可用"
                        + "（候选 4 / 成功 0 / 失败 4）");
                }
                else
                {
                    
                    led.Candidate();
                    led.Outcome(PatchEntry(harmony, persistence, "TurnSave", false,
                        ctx => Pre_TurnSave(), BusPrioPrefixSave, "PersistenceManager.TurnSave", ref miss));
                    led.Candidate();
                    led.Outcome(PatchEntry(harmony, persistence, "Autosave", false,
                        ctx => Pre_Autosave(), BusPrioPrefixSave, "PersistenceManager.Autosave", ref miss));
                    led.Candidate();
                    led.Outcome(PatchEntry(harmony, persistence, "ManualSave", false,
                        ctx => Pre_ManualSave(), BusPrioPrefixSave, "PersistenceManager.ManualSave", ref miss));

                    
                    led.Candidate();
                    if (HealOnLoad)
                        led.Outcome(PatchEntry(harmony, persistence, "LoadSaveFile", true,
                            ctx => Post_LoadSaveFile(), BusPrioDefault, "PersistenceManager.LoadSaveFile", ref miss));
                    else
                    {
                        led.Skip();     
                        Info("[OI][mega2][install] HealOnLoad=false ⇒ 不挂 LoadSaveFile（候选 4 / **跳过 1**，不算成功也不算失败）");
                    }
                }

                
                
                
                
                
                
                
                int luaCandidates = 0;
                int luaOkBefore = led.Ok;
                try
                {
                    Type luaT = ArticyVars.HelperType();       
                    if (luaT != null)
                    {
                        foreach (string nm in new[] { "Run", "RunInstant" })
                        {
                            luaCandidates++;
                            led.Candidate();
                            led.Outcome(PatchEntry(harmony, luaT, nm, true,
                                ctx => Post_LuaTick(BusStr0(ctx)), BusPrioDefault,
                                luaT.Name + "." + nm + " → Mega2.Tick", ref miss,
                                
                                new[] { 1, 2 }));
                        }
                        Info("[OI][mega2][install] ✓ Lua 运行中重试驱动：" + (led.Ok - luaOkBefore) + "/" + luaCandidates
                            + "（助手=" + luaT.Name + "@" + SafeAsmName(luaT) + "）");
                    }
                    else
                    {
                        luaCandidates = 2;
                        for (int i = 0; i < 2; i++) { led.Candidate(); led.Outcome(1); }   
                        Warn("[OI][mega2][install] ⚠ 找不到 Lua 助手（VeinsLuaHelper / ArticyLuaHelper 都没有）"
                            + "⇒ 无运行中重试驱动（候选 2 / 失败 2）");
                    }
                }
                catch (Exception eLu)
                {
                    
                    while (luaCandidates < 2) { led.Candidate(); led.Outcome(1); luaCandidates++; }
                    Warn("[OI][mega2][install] ⚠ 挂 Lua 重试驱动失败：" + Short(eLu.Message)
                        + "（候选 " + luaCandidates + " / 失败 " + (luaCandidates - (led.Ok - luaOkBefore)) + "）");
                }

                
                
                
                
                
                
                try
                {
                    Type tmT = DialogueInjector.ResolveTypeSimple("TokenManager");
                    if (tmT != null)
                    {
                        led.Candidate();
                        int aw = PatchEntry(harmony, tmT, "Awake", true,
                            ctx => Post_TokenManagerAwake(ctx.Instance), BusPrioDefault,
                            "TokenManager.Awake", ref miss,
                            new[] { 0 });      
                        led.Outcome(aw);
                        if (aw == 0) Info("[OI][mega2][install] ✓ 挂上 TokenManager.Awake（出现即自愈）");
                    }
                    else
                    {
                        led.Candidate(); led.Outcome(1);   
                        Warn("[OI][mega2][install] ⚠ 找不到 TokenManager 类型 ⇒ 无法挂\"出现即自愈\"（候选 1 / 失败 1）");
                    }
                }
                catch (Exception eAw)
                {
                    led.Candidate(); led.Outcome(1);
                    Warn("[OI][mega2][install] ⚠ 挂 TokenManager.Awake 失败：" + Short(eAw.Message) + "（候选 1 / 失败 1）");
                }

                ok += led.Ok;
                _installed = Mega2Core.InstalledOk(led.Ok);

                
                
                string tally = led.Tally();
                Info("[OI][mega2][install] ★ 挂载完成：" + tally
                   + "｜反射：Helper=" + (_tLuaHelper != null ? _tLuaHelper.Name : "✘")
                   + " IsTrue=" + Yes(_mIsTrue) + " GetTokenData=" + Yes(_mGetTokenData)
                   + " AddStatusImm=" + Yes(_mAddTokenStatusImmediate) + " OnStatusAdded=" + Yes(_mOnStatusAdded)
                   + " AddTokenStatus3(≤3.x)=" + Yes(_mAddTokenStatus3)
                   + " ScheduleProgress=" + Yes(_mScheduleProgress) + " EffectType=" + (_tEffect != null ? "✓" : "✘")
                   + " ApplyEntityUpdates=" + Yes(_mApplyEntityUpdates)
                   + " EntityUpdate3ctor=" + Yes(_cEntityUpdate) + " EntityUpdateSetters=" + (_entityUpdateSetters != null ? "✓" : "✘"));
                if (!led.Balanced || !Mega2Core.TallyConsistent(led.Candidates, led.Ok, led.Failed, led.Skipped))
                    Err("[OI][mega2][install] ✘✘ 计数不自洽：" + tally + "（成功+失败+跳过 ≠ 候选）—— 这是本文件自己的缺陷，请报出来");
                Info("[OI][mega2][install] ★ 写路自证：" + LegsText(_caps));
                if (_refBroken) Err("[OI][mega2][install] ✘ 反射缺口：" + _refWhy);
            }
            catch (Exception e)
            {
                miss++;
                Err("[OI][mega2][install] ✘✘ 安装异常：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        
        
        
        private static void Pre_TurnSave() { SelfHeal("TurnSave"); }
        private static void Pre_Autosave() { SelfHeal("Autosave"); }
        private static void Pre_ManualSave() { SelfHeal("ManualSave"); }
        




        private static void Post_LoadSaveFile()
        {
            _healDone = false;
            _lastTickMs = 0;
            _announcedKey = "";
            SelfHeal("LoadSaveFile");
        }
        
        private static void Post_TokenManagerAwake(object __instance)
        {
            try { if (__instance != null) _tmInstance = __instance; } catch { }
            SelfHeal("TokenManager.Awake");
        }

        
        
        
        private static bool _healDone;
        private static int _lastTickMs;
        
        private static int _lastHudMs;

        internal static void Tick()
        {
            try
            {
                if (!Enabled || _healDone) return;
                int now = Environment.TickCount;
                
                
                
                
                if (!Mega2Core.ShouldAttempt(Enabled, _healDone, now, _lastTickMs, 2000)) return;
                _lastTickMs = now;
                SelfHeal("tick");
            }
            catch { }
        }

        
        private static void Post_LuaTick(string __0) { Tick(); }

        
        
        
        




        internal static void SelfHeal(string where)
        {
            try
            {
                if (!Enabled) return;
                ResolveReflection(null);
                if (_refBroken)
                {
                    NoteOnce("refbroken", "[OI][mega2][heal] ✘ 反射缺口 ⇒ 本回合判定**作废**（不是'没有旗'）：" + _refWhy);
                    return;
                }
                if (!_caps.FlagsReadable)
                {
                    NoteOnce("noistrue", "[OI][mega2][heal] ✘ 读旗通道不可用 ⇒ 本回合判定作废（分母=4 旗 / 读到 0 条）");
                    return;
                }

                
                
                var on = new Mega2Core.Tri[Buildings.Length];
                int n = 0, unknown = 0;
                for (int i = 0; i < Buildings.Length; i++)
                {
                    on[i] = FlagValue(Buildings[i].Flag);
                    if (on[i] == Mega2Core.Tri.True) n++;
                    else if (on[i] == Mega2Core.Tri.Unknown) unknown++;
                }
                bool noInvest = LuaIsTrue(FlagNoInvestment);
                bool total = LuaIsTrue(FlagStarted2nd);

                if (n == 0 && unknown == 0)
                {
                    
                    if (_lastN != 0)
                    {
                        _lastN = 0; _lastM = 0;
                        Info("[OI][mega2][heal] where=" + where + " 分母=4 旗为真 N=0"
                           + "（NoInvestment=" + noInvest + " 总旗=" + total + "）⇒ 零动作（不写任何东西）");
                    }
                    return;
                }
                if (n == 0 && unknown > 0)
                {
                    
                    NoteOnce("allunknown", "[OI][mega2][heal] ✘ 4 条旗**全部读不到**（unknown=4）"
                        + " ⇒ 本回合判定作废（**不是「没有选建筑」**）｜阳性对照：读旗通道是否存在=" + _caps.FlagsReadable);
                    return;
                }

                
                object tm = _tmInstance;
                if (tm == null) tm = FindSceneComponent(_tTokenManager);
                if (tm == null)
                {
                    NoteOnce("notm", "[OI][mega2][heal] ⚠ 还没有 TokenManager 实例（Awake 尚未发生）⇒ 本次不补（旗为真 N=" + n
                                    + "，分母 4；阳性对照：读旗链路本身是通的）");
                    return;
                }
                
                
                
                

                
                
                
                int preDone = 0;
                if (ForceBuilt || SyncBuilt)
                {
                    for (int pi = 0; pi < Buildings.Length; pi++)
                    {
                        if (on[pi] != Mega2Core.Tri.True) continue;
                        string[] preLst; string preWhy;
                        if (!TryReadStatusList(tm, Buildings[pi], out preLst, out preWhy)) continue;
                        if (Contains(preLst, Buildings[pi].Status)) continue;   
                        string preEWhy;
                        object preEff = FindEffect(Buildings[pi].Status, out preEWhy);
                        if (preEff != null && Reflect.ToInt(Reflect.Prop(preEff, "ProgressPercentage")) > 0) preDone++;
                    }
                    if (preDone > 0)
                        Info("[OI][mega2][heal] [mega2] 同步完工（SyncBuilt=" + SyncBuilt + " / ForceBuilt=" + ForceBuilt + "）：本档已有 " + preDone + " 个建筑建成 ⇒ 被 Hub 落下的同批建筑将直接收尾成已建成");
                }
                bool siblingDone = preDone > 0;

                
                
                
                int attached = 0, wrote = 0, readOk = 0, dup = 0, nonEmpty = 0, orphan = 0, noList = 0, completed = 0, forced = 0, failed = 0;
                int hubBuiltAtEntry = 0;    
                var detail = new List<string>(Buildings.Length);
                for (int i = 0; i < Buildings.Length; i++)
                {
                    var b = Buildings[i];
                    bool has = false, haveList = false;
                    string[] before = null;
                    string why = "";
                    haveList = TryReadStatusList(tm, b, out before, out why);
                    if (haveList)
                    {
                        readOk++;
                        if (before.Length > 0) nonEmpty++;   
                        int hits = CountOf(before, b.Status);
                        has = hits > 0;
                        if (has) hubBuiltAtEntry++;
                        if (hits > 1) { dup++; Warn("[OI][mega2][heal] ⚠ 重复挂载：" + b.City + " 列表里 [" + b.Status + "] 出现 " + hits + " 次（观测项，见破坏面）"); }
                    }

                    
                    
                    object eff = null; int pct = 0;
                    if (on[i] == Mega2Core.Tri.True)
                    {
                        string ewhy = "";
                        eff = FindEffect(b.Status, out ewhy);
                        if (eff != null) pct = Reflect.ToInt(Reflect.Prop(eff, "ProgressPercentage"));
                    }

                    var act = Mega2Core.Decide(on[i], haveList, has, pct, ForceBuilt || SyncBuilt, siblingDone);
                    switch (act)
                    {
                        case Mega2Core.Act.SkipUnknown:
                            
                            NoteOnce("unknown_" + b.Name, "[OI][mega2][heal] ⚠ " + b.Name
                                + " 的决策旗读不到 ⇒ 本条**不判定**（既不当假也不当真），已计入 unknown");
                            continue;

                        case Mega2Core.Act.SkipFlagFalse:
                            if (!haveList) NoteOnce("readfail_" + b.Name, "[OI][mega2][heal] ⚠ 读不到 " + b.City + " 的 StatusEffects（" + why + "）⇒ 无法判断是否已挂");
                            continue;

                        case Mega2Core.Act.Orphan:
                            orphan++;   
                            continue;

                        case Mega2Core.Act.CompleteAttached:
                        {
                            
                            if (Mega2Core.CountsAttached(act)) attached++;
                            string rwhy;
                            NativeRemove(tm, b.City, b.Status, out rwhy);
                            
                            bool built1 = ApplyBuiltState(tm, b);
                            if (built1) { completed++; forced++; } else failed++;
                            NoteOnce("force1_" + b.Name, "[OI][mega2][heal] " + (built1 ? "★" : "✘") + "强制完工 " + b.Name
                                + "（在建 → 已建成）｜摘施工效果 " + (rwhy.Length == 0 ? "ok" : "✘ " + rwhy)
                                + "｜建成态=" + (built1 ? "已挂" : "**未生效** ⇒ 不计入已建成，下轮重试"));
                            continue;
                        }

                        case Mega2Core.Act.RepairSchedule:
                        {
                            attached++;
                            
                            
                            
                            string swhy;
                            if (eff != null && !EnsureSchedule(tm, eff, b, out swhy))
                                NoteOnce("sched_" + b.Name, "[OI][mega2][heal] ⚠ " + b.Name + " 已挂但排程未能建立：" + swhy);
                            continue;
                        }

                        case Mega2Core.Act.CompleteAbsent:
                        {
                            
                            
                            bool built0 = ApplyBuiltState(tm, b);
                            if (built0) { completed++; forced++; } else failed++;
                            NoteOnce("force0_" + b.Name, "[OI][mega2][heal] " + (built0 ? "★" : "✘") + "强制完工 " + b.Name
                                + "（从未开工 → 已建成）｜按原版完工块重放｜建成态="
                                + (built0 ? "已挂" : "**未生效** ⇒ 不计入已建成，下轮重试"));
                            continue;
                        }

                        case Mega2Core.Act.MarkCompleted:
                        {
                            
                            
                            
                            
                            completed++;
                            
                            
                            
                            
                            
                            if (pct >= 100 && !ApplyBuiltState(tm, b)) failed++;
                            NoteOnce("done_" + b.Name, "[OI][mega2][heal] ✔ " + b.Name + " 判定为**已建成**（" + b.Status
                                + " 进度 " + pct + "% 且已从城市摘除）⇒ 不回挂");
                            continue;
                        }

                        case Mega2Core.Act.RefuseBlindWrite:
                        {
                            
                            
                            
                            noList++;
                            NoteOnce("nowrite_" + b.Name, "[OI][mega2][heal] ⛔ 旗=true 但读不到 " + b.City
                                + " 的 StatusEffects（" + why + "）⇒ **本次不写**（拒绝盲写，避免覆盖已有条目）");
                            continue;
                        }
                    }

                    
                    string path = "", wwhy = "";
                    bool okWrite = false;
                    if (UseNativeAddStatus) { okWrite = WriteNative(tm, b, out wwhy); if (okWrite) path = wwhy; }
                    if (!okWrite && UseEntityUpdateFallback)
                    {
                        int count = haveList ? before.Length : -1;
                        string key = "";
                        okWrite = WriteEntityUpdate(b, count, out key, out wwhy);
                        if (okWrite) path = "EntityUpdate(" + b.City + "," + key + "," + b.Status + ")（槽位=" + (count >= 0 ? "运行时条数 " + count + " + 1" : "静态兜底 " + b.FallbackSlot.ToString(System.Globalization.CultureInfo.InvariantCulture)) + "）";
                    }
                    else if (!okWrite)
                    {
                        path = "（无可用路径：" + wwhy + "）";
                    }

                    
                    bool afterHas = false; string[] after = null; string awhy = "";
                    if (TryReadStatusList(tm, b, out after, out awhy)) afterHas = Contains(after, b.Status);
                    else awhy = "回读失败：" + awhy;

                    
                    
                    
                    
                    if (!afterHas && okWrite
                        && _caps.PrimaryLeg == Mega2Core.Legs.NativeImmediate
                        && (_caps.WriteLegs & Mega2Core.Legs.ObjectAdd) != 0)
                    {
                        string w2 = "";
                        if (WriteObjectAdd(tm, b, out w2))
                        {
                            path += "｜✘腿1未生效 ⇒ 降级腿2：" + w2;
                            if (TryReadStatusList(tm, b, out after, out awhy)) afterHas = Contains(after, b.Status);
                            else awhy = "回读失败：" + awhy;
                            okWrite = afterHas;
                        }
                        else path += "｜腿2 也不可用：" + w2;
                    }

                    
                    
                    if (afterHas) { wrote++; attached++; }
                    else failed++;

                    string line = "[OI][mega2][heal] " + (afterHas ? "★补写成功" : "✘补写未生效")
                        + " " + b.Name + "｜旗=true 城=" + b.City + " 效果=" + b.Status
                        + "｜补前列表=[" + Join(before) + "] 条数=" + (haveList ? before.Length.ToString() : "?")
                        + "｜路径=" + (path.Length == 0 ? "（无可用路径）" : path)
                        + "｜补后列表=[" + Join(after) + "] 命中=" + afterHas;
                    if (!afterHas)
                    {
                        line += "｜原因=" + (wwhy.Length > 0 ? wwhy : "未知") + "／" + awhy;
                        Warn(line);
                    }
                    else Info(line);
                    detail.Add(b.Name + "=" + (afterHas ? "已挂" : "未挂"));
                }

                
                int m = attached;
                
                
                
                
                
                bool identity = Mega2Core.Identity(n, m, completed, unknown);
                
                
                if (Mega2Core.ShouldSetDone(identity, n, Buildings.Length)) _healDone = true;
                bool mismatch = !identity;

                
                
                
                
                
                
                
                
                bool refreshHud = Mega2Core.ShouldRefreshHud(wrote > 0, forced > 0, mismatch);
                bool proactive = wrote > 0 || forced > 0;
                if (refreshHud && !proactive)
                {
                    int nowMs = Environment.TickCount;
                    if (unchecked(nowMs - _lastHudMs) < 5000) refreshHud = false;
                    else _lastHudMs = nowMs;
                }
                if (refreshHud)
                {
                    RefreshHud(tm);
                    if (mismatch) Info("[OI][mega2][heal] 数量失配（M+K=" + (m + completed) + " vs N=" + n
                        + "，unknown=" + unknown + "）⇒ 已主动刷新 HUD 并保持可重试");
                }

                
                
                
                
                string playerLine = Mega2Core.MultiSelectLine(n, hubBuiltAtEntry, wrote, completed, failed);
                LastPlayerLine = playerLine;
                if (playerLine.Length > 0 && (wrote > 0 || forced > 0 || failed > 0))
                {
                    Info("[OI][mega2][heal] 玩家可见：" + playerLine);
                    AnnounceToPlayer(playerLine);
                }

                if (!Mega2Core.ShouldLogSummary(wrote > 0, n, m, _lastN, _lastM)) return;   
                _lastN = n; _lastM = m;

                Info("[OI][mega2][heal] where=" + where
                   + " 分母=4 旗为真 N=" + n + " 读不到 U=" + unknown
                   + "（" + FlagsBrief(on) + " NoInvestment=" + noInvest + " 总旗=" + total + "）"
                   + "｜挂载命中 M=" + m + " 已建成 K=" + completed + " 本轮强制完工 F=" + forced
                   + "｜本次补写 W=" + wrote + " 补写未生效=" + failed
                   + "｜读不到列表拒写 R=" + noList
                   + "｜读口自证：读到 " + readOk + "/4 城的列表，其中非空 " + nonEmpty + "/4"
                   + "｜重复=" + dup + " 旗假却已挂=" + orphan
                   + "｜写路=" + _caps.PrimaryLeg
                   + "｜恒等式 N==M+K ⇒ " + (identity ? "成立" : "★不成立")
                   + (detail.Count > 0 ? "｜" + string.Join(" ", detail.ToArray()) : ""));
            }
            catch (Exception e)
            {
                Err("[OI][mega2][heal] ✘✘ where=" + where + " 异常（已吞掉，不影响存档）：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        
        
        

        
        private static bool TryReadStatusList(object tm, Mega2Building b, out string[] items, out string why)
        {
            items = null; why = "";
            if (_mGetTokenData == null) { why = "GetTokenDataByTokenDataNameInDatabase 未解析"; return false; }
            object td;
            try { td = _mGetTokenData.Invoke(tm, new object[] { b.City }); }
            catch (Exception e) { why = "调用抛异常：" + Short(Innermost(e)); return false; }
            if (td == null) { why = "返回 null（该城市不在当前地图 / 实体数据未初始化）"; return false; }

            object list = Reflect.Prop(td, "StatusEffects");
            if (list == null) { why = "MapTokenData.StatusEffects 取不到"; return false; }
            items = ReadStringList(list, out why);
            return items != null;
        }

        
        private static string[] ReadStringList(object list, out string why)
        {
            why = "";
            int count = Reflect.ListCount(list);
            if (count < 0) { why = "List.Count 读不到"; return null; }
            MethodInfo getItem = null;
            try
            {
                var t = list.GetType();
                getItem = t.GetMethod("get_Item", BindingFlags.Instance | BindingFlags.Public, null, new[] { typeof(int) }, null);
            }
            catch { getItem = null; }
            if (getItem == null) { why = "List 没有 get_Item(int)"; return null; }

            var outp = new string[count];
            for (int i = 0; i < count; i++)
            {
                try
                {
                    object v = getItem.Invoke(list, new object[] { i });
                    outp[i] = Reflect.Str(v) ?? "";
                }
                catch (Exception e) { why = "get_Item(" + i + ") 抛异常：" + Short(Innermost(e)); return null; }
            }
            return outp;
        }

        













        private static bool WriteNative(object tm, Mega2Building b, out string why)
        {
            why = "";
            if (tm == null) { why = "TokenManager 实例为空"; return false; }

            
            object td = null;
            try { td = _mGetTokenData.Invoke(tm, new object[] { b.City }); }
            catch (Exception e) { why = "GetTokenData 抛异常：" + Short(Innermost(e)) + "；"; return false; }
            if (td == null) { why = "城市名解析失败（GetTokenDataByTokenDataNameInDatabase 返回 null）"; return false; }

            
            
            int tt = Reflect.ToInt(Reflect.Prop(td, "Type"));
            if (tt != 1 && tt != 2) { why = "token.Type=" + tt + "（非 City/Country）⇒ set_StatusEffects 会丢弃"; return false; }

            var leg = _caps.PrimaryLeg;

            
            
            
            
            
            if (leg == Mega2Core.Legs.NativeImmediate)
            {
                if (_mAddTokenStatusImmediate != null)
                {
                    try { _mAddTokenStatusImmediate.Invoke(tm, new object[] { b.City, b.Status }); }
                    catch (Exception e) { why = "AddTokenStatusImmediately 抛异常：" + Short(Innermost(e)) + "；"; return false; }
                    why = "AddTokenStatusImmediately(" + b.City + "," + b.Status + ") + ScheduleProgress(" + ScheduleTurns + "回合)";
                    ScheduleProgressOn(tm, b, ref why);
                    return true;
                }
                
                if (_mAddTokenStatus3 != null)
                {
                    string ewhy;
                    object eff = FindEffect(b.Status, out ewhy);
                    if (eff == null) { why = "效果名不在 EntityDataManager.TokenStatusEffectsData（" + ewhy + "）"; return false; }
                    try { _mAddTokenStatus3.Invoke(tm, new[] { td, eff, (object)true }); }
                    catch (Exception e) { why = "AddTokenStatus(3 参) 抛异常：" + Short(Innermost(e)) + "；"; return false; }
                    why = "AddTokenStatus(MapTokenData,Effect,true)(≤3.x) + ScheduleProgress(" + ScheduleTurns + "回合)";
                    ScheduleProgressOn(tm, b, ref why);
                    return true;
                }
                why = "腿 1 不可用；";
            }

            
            
            if (leg == Mega2Core.Legs.ObjectAdd && _mOnStatusAdded != null)
            {
                if (!WriteObjectAdd(tm, b, out why)) return false;
                return true;
            }

            why += "无原生腿可用（legs=" + _caps.WriteLegs + "）";
            return false;
        }

        







        private static bool WriteObjectAdd(object tm, Mega2Building b, out string why)
        {
            why = "";
            if (_mOnStatusAdded == null) { why = "OnStatusAdded 未解析"; return false; }
            object td;
            try { td = _mGetTokenData.Invoke(tm, new object[] { b.City }); }
            catch (Exception e) { why = "GetTokenData 抛异常：" + Short(Innermost(e)); return false; }
            if (td == null) { why = "城市名解析失败"; return false; }
            string ewhy;
            object eff = FindEffect(b.Status, out ewhy);
            if (eff == null) { why = "效果名不在全局表（" + ewhy + "）"; return false; }
            try { _mOnStatusAdded.Invoke(tm, new[] { td, eff, (object)true }); }
            catch (Exception e) { why = "OnStatusAdded 抛异常：" + Short(Innermost(e)); return false; }
            why = "OnStatusAdded(" + b.City + "," + b.Status + ",true) + ScheduleProgress(" + ScheduleTurns + "回合)";
            ScheduleProgressOn(tm, b, ref why);
            return true;
        }

        







        private static void ScheduleProgressOn(object tm, Mega2Building b, ref string why)
        {
            if (_mScheduleProgress == null) { why += "｜ScheduleProgress 未解析（进度不会自己走）"; return; }
            try { _mScheduleProgress.Invoke(tm, new object[] { b.Status, (float)ScheduleTurns }); }
            catch (Exception e) { why += "｜ScheduleProgress 抛异常：" + Short(Innermost(e)); }
        }

        



        private static object FindEffect(string name, out string why)
        {
            why = "";
            if (_tEntityDataManager == null || _tEffect == null) { why = "EntityDataManager/TokenStatusEffectData 类型未解析"; return null; }
            object list = null;
            try { list = Reflect.Static(_tEntityDataManager, "TokenStatusEffectsData"); }
            catch (Exception e) { why = "读 TokenStatusEffectsData 抛异常：" + Short(Innermost(e)); return null; }
            if (list == null) { why = "TokenStatusEffectsData 为 null（实体数据未初始化）"; return null; }

            int n = Reflect.ListCount(list);
            if (n < 0) { why = "TokenStatusEffectsData.Count 读不到"; return null; }

            MethodInfo getItem;
            try
            {
                getItem = list.GetType().GetMethod("get_Item", BindingFlags.Instance | BindingFlags.Public,
                                                   null, new[] { typeof(int) }, null);
            }
            catch { getItem = null; }
            if (getItem == null) { why = "全局效果表没有 get_Item(int)"; return null; }

            for (int i = 0; i < n; i++)
            {
                object e;
                try { e = getItem.Invoke(list, new object[] { i }); }
                catch (Exception ex) { why = "get_Item(" + i + ") 抛异常：" + Short(Innermost(ex)); return null; }
                if (e == null) continue;
                if (Reflect.Str(Reflect.Prop(e, "NameInDatabase")) == name) return e;
            }
            why = "扫了 " + n + " 条，没有同名效果";
            return null;
        }

        











        private static bool NativeAdd(object tm, string city, string effect, out string why)
        {
            why = "";
            if (_mOnStatusAdded == null && _mAddTokenStatus3 == null && _mAddTokenStatusImmediate == null)
            { why = "Add 腿全不可用（OnStatusAdded / AddTokenStatus(3 参) / AddTokenStatusImmediately 都未解析）"; return false; }
            object td;
            try { td = _mGetTokenData.Invoke(tm, new object[] { city }); }
            catch (Exception e) { why = "GetTokenData 抛异常：" + Short(Innermost(e)); return false; }
            if (td == null) { why = "城市名解析失败"; return false; }
            string ewhy;
            object eff = FindEffect(effect, out ewhy);
            if (eff == null) { why = "效果名不在全局表（" + ewhy + "）"; return false; }
            int tt = Reflect.ToInt(Reflect.Prop(td, "Type"));
            if (tt != 1 && tt != 2) { why = "token.Type=" + tt + " 非 City/Country"; return false; }
            
            if (_mOnStatusAdded != null)
            {
                try { _mOnStatusAdded.Invoke(tm, new[] { td, eff, (object)true }); }
                catch (Exception e) { why = "OnStatusAdded 抛异常：" + Short(Innermost(e)); return false; }
                why = "OnStatusAdded(" + city + "," + effect + ",true)";
                return true;
            }
            
            if (_mAddTokenStatus3 != null)
            {
                try { _mAddTokenStatus3.Invoke(tm, new[] { td, eff, (object)true }); }
                catch (Exception e) { why = "AddTokenStatus(3 参) 抛异常：" + Short(Innermost(e)); return false; }
                why = "AddTokenStatus(3 参)(≤3.x)";
                return true;
            }
            
            try { _mAddTokenStatusImmediate.Invoke(tm, new object[] { city, effect }); }
            catch (Exception e) { why = "AddTokenStatusImmediately 抛异常：" + Short(Innermost(e)); return false; }
            why = "AddTokenStatusImmediately(" + city + "," + effect + ")";
            return true;
        }

        






        private static bool NativeRemove(object tm, string city, string effect, out string why)
        {
            why = "";
            bool useMap = _mRemoveTokenStatusMap != null;
            bool useStr = !useMap && _mRemoveTokenStatusStr2 != null;
            if (!useMap && !useStr)
            { why = "RemoveTokenStatus 腿全不可用（Map 2 参 / String 2 参都未解析）"; return false; }
            string ewhy;
            object eff = FindEffect(effect, out ewhy);
            if (eff == null) { why = "效果名不在全局表（" + ewhy + "）"; return false; }
            if (useMap)
            {
                object td;
                try { td = _mGetTokenData.Invoke(tm, new object[] { city }); }
                catch (Exception e) { why = "GetTokenData 抛异常：" + Short(Innermost(e)); return false; }
                if (td == null) { why = "城市名解析失败"; return false; }
                try { _mRemoveTokenStatusMap.Invoke(tm, new[] { td, eff }); }
                catch (Exception e) { why = "RemoveTokenStatus(Map,Effect) 抛异常：" + Short(Innermost(e)); return false; }
                why = "RemoveTokenStatus(Map,Effect)";
                return true;
            }
            try { _mRemoveTokenStatusStr2.Invoke(tm, new object[] { city, effect }); }
            catch (Exception e) { why = "RemoveTokenStatus(String,String) 抛异常：" + Short(Innermost(e)); return false; }
            why = "RemoveTokenStatus(\"" + city + "\",\"" + effect + "\")";
            return true;
        }

        





        private static bool ApplyBuiltState(object tm, Mega2Building b)
        {
            
            
            
            int okAdd = 0, okRm = 0;
            var fail = new List<string>();
            for (int i = 0; i < b.RemovedOnComplete.Length; i++)
            {
                string wy;
                if (NativeRemove(tm, b.City, b.RemovedOnComplete[i], out wy)) okRm++;
                else fail.Add("摘" + b.RemovedOnComplete[i] + "：" + wy);
            }
            for (int i = 0; i < b.BuiltOnComplete.Length; i++)
            {
                string wy;
                if (NativeAdd(tm, b.City, b.BuiltOnComplete[i], out wy)) okAdd++;
                else fail.Add("挂" + b.BuiltOnComplete[i] + "：" + wy);
            }
            
            bool polOk = true; string pwy = "";
            if (!string.IsNullOrEmpty(b.Policy) && !LuaIsTrue(b.Policy))
            {
                try { if (!ArticyVars.SetBool(b.Policy, true)) { polOk = false; pwy = "ArticyVars.SetBool 返回 false"; } }
                catch (Exception ep) { polOk = false; pwy = Short(Innermost(ep)); }
            }
            
            string newsState = "（无）";
            if (!string.IsNullOrEmpty(b.NewsFlag))
            {
                if (LuaIsTrue(b.NewsFlag)) newsState = "已真";
                else
                {
                    try { newsState = ArticyVars.SetBool(b.NewsFlag, true) ? "已置真" : "★失败"; }
                    catch (Exception en) { newsState = "★异常：" + Short(Innermost(en)); }
                }
            }
            
            
            bool effectsOk = fail.Count == 0;
            string builtLine = "[OI][mega2][heal] " + (effectsOk ? "★完工转场 " : "✘完工转场**未生效** ") + b.Name
                + "｜挂建成态 " + okAdd + "/" + b.BuiltOnComplete.Length
                + " 摘旧效果 " + okRm + "/" + b.RemovedOnComplete.Length
                + "｜建造旗 " + (string.IsNullOrEmpty(b.Policy) ? "（无）" : LuaIsTrue(b.Policy) ? "已真" : polOk ? "已置真" : "★失败：" + pwy)
                + "｜开通新闻 " + newsState
                + (fail.Count > 0 ? "｜失败：" + string.Join("；", fail.ToArray()) : "");
            if (effectsOk) NoteOnce("built_" + b.Name, builtLine);
            else WarnOnce("builtfail_" + b.Name, builtLine + "｜⇒ 本条**不计入**已建成（下轮重试）");
            return effectsOk;
        }

        





        private static void RefreshHud(object tm)
        {
            int ok = 0;
            try
            {
                var tPanels = DialogueInjector.ResolveTypeSimple("Panels");
                if (tPanels != null)
                {
                    var pInst = tPanels.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                    object panels = pInst != null ? pInst.GetValue(null) : null;
                    if (panels != null)
                    {
                        var pTpp = panels.GetType().GetProperty("TokenProgressPanel", BindingFlags.Public | BindingFlags.Instance);
                        object tpp = pTpp != null ? pTpp.GetValue(panels) : null;
                        if (tpp != null)
                        {
                            var mSetup = tpp.GetType().GetMethod("Setup", BindingFlags.Public | BindingFlags.Instance,
                                                                 null, Type.EmptyTypes, null);
                            if (mSetup != null) { mSetup.Invoke(tpp, null); ok++; }
                        }
                    }
                }
            }
            catch (Exception e) { NoteOnce("hud1", "[OI][mega2][hud] ⚠ 刷新进度面板失败：" + Short(Innermost(e))); }

            try
            {
                
                
                
                
                object mlm = null;
                try { mlm = Reflect.Prop(tm, "MapLayerManager"); } catch { mlm = null; }
                if (mlm == null)
                {
                    if (_tMapLayerManager == null) _tMapLayerManager = DialogueInjector.ResolveTypeSimple("MapLayerManager");
                    mlm = FindSceneComponent(_tMapLayerManager);
                }
                if (mlm != null)
                {
                    var mSetup = mlm.GetType().GetMethod("Setup", BindingFlags.Public | BindingFlags.Instance,
                                                         null, Type.EmptyTypes, null);
                    if (mSetup != null) { mSetup.Invoke(mlm, null); ok++; }
                }
            }
            catch (Exception e) { NoteOnce("hud2", "[OI][mega2][hud] ⚠ 刷新地图图层失败：" + Short(Innermost(e))); }

            NoteOnce("hud0", "[OI][mega2][hud] ✓ 主动刷新 HUD（进度面板/地图图层 命中 " + ok + "/2）");
        }

        





        private static bool EnsureSchedule(object tm, object eff, Mega2Building b, out string why)
        {
            why = "";
            if (eff == null) { why = "效果实体为空"; return false; }
            int pct = Reflect.ToInt(Reflect.Prop(eff, "ProgressPercentage"));
            if (pct >= 100) { why = "已完成（pct=100），无需排程"; return true; }
            int st = Reflect.ToInt(Reflect.Prop(eff, "StartingTurn"));
            int en = Reflect.ToInt(Reflect.Prop(eff, "EndingTurn"));
            if (st >= 0 && en > st) return true;                    

            int cur = CurrentTurn(tm);
            if (cur < 0) { why = "读不到 GameFlowManager.CurrentTurnNo"; return false; }
            int start = cur - (pct * ScheduleTurns) / 100;
            if (start < 0) start = 0;
            if (!Reflect.SetPropOrField(eff, "StartingTurn", start)) { why = "写 StartingTurn 失败"; return false; }
            if (!Reflect.SetPropOrField(eff, "EndingTurn", start + ScheduleTurns)) { why = "写 EndingTurn 失败"; return false; }
            why = "已修排程：起点=" + start + " 终点=" + (start + ScheduleTurns) + "（按 pct=" + pct + "% 反推）";
            return true;
        }

        
        private static int CurrentTurn(object tm)
        {
            try
            {
                object gfm = Reflect.Prop(tm, "GameFlowManager");
                if (gfm == null) return -1;
                object v = Reflect.Prop(gfm, "CurrentTurnNo");
                return v == null ? -1 : Reflect.ToInt(v);
            }
            catch { return -1; }
        }

        








        private static bool WriteEntityUpdate(Mega2Building b, int listCount, out string key, out string why)
        {
            key = ""; why = "";
            if (_mApplyEntityUpdates == null) { why += "ApplyEntityUpdates 未解析；"; }
            bool canMake = _cEntityUpdate != null || _entityUpdateSetters != null;
            if (!canMake) { why += "EntityUpdate 造不出来（既无三参构造也无三个可写属性）；"; }
            if (_mApplyEntityUpdates == null || !canMake) return false;

            int slot = listCount >= 0 ? listCount + 1 : b.FallbackSlot;
            key = "StatusEffect_" + slot.ToString(System.Globalization.CultureInfo.InvariantCulture);
            try
            {
                var listT = _mApplyEntityUpdates.GetParameters()[0].ParameterType;
                object list = Activator.CreateInstance(listT);
                if (list == null) { why = "造不出 " + listT.Name + "；"; return false; }
                var addM = listT.GetMethod("Add");
                if (addM == null) { why = listT.Name + " 没有 Add；"; return false; }

                object eu;
                if (_cEntityUpdate != null)
                {
                    eu = _cEntityUpdate.Invoke(new object[] { b.City, key, b.Status });
                }
                else
                {
                    
                    eu = Activator.CreateInstance(_entityUpdateSetters[0].DeclaringType);
                    if (eu == null) { why = "Activator 造不出 EntityUpdate；"; return false; }
                    _entityUpdateSetters[0].SetValue(eu, b.City, null);   
                    _entityUpdateSetters[1].SetValue(eu, key, null);      
                    _entityUpdateSetters[2].SetValue(eu, b.Status, null); 
                }
                addM.Invoke(list, new[] { eu });
                _mApplyEntityUpdates.Invoke(null, new[] { list });
                return true;
            }
            catch (Exception e)
            {
                why = "ApplyEntityUpdates 失败：" + Short(Innermost(e)) + "；";
                return false;
            }
        }

        
        
        
        
        
        
        
        
        private static void ResolveReflection(Assembly asm)
        {
            if (_refReady || _refBroken) return;
            var why = new List<string>();

            try
            {
                
                
                
                _tLuaHelper = ArticyVars.HelperType();
                if (_tLuaHelper != null)
                {
                    _mIsTrue = FindStatic(_tLuaHelper, "IsTrue", 1, typeof(string));
                    _mRunInstant = FindStatic(_tLuaHelper, "RunInstant", 1, typeof(string));
                    if (_mRunInstant == null) _mRunInstant = FindStatic(_tLuaHelper, "Run", 1, typeof(string));
                }

                
                _tTokenManager = DialogueInjector.ResolveTypeSimple("TokenManager");
                if (_tTokenManager != null)
                {
                    _mGetTokenData = FindInstance(_tTokenManager, "GetTokenDataByTokenDataNameInDatabase", new[] { typeof(string) });
                    _mAddTokenStatus = FindInstance(_tTokenManager, "AddTokenStatus", new[] { typeof(string), typeof(string) });
                    _mAddTokenStatusImmediate = FindInstance(_tTokenManager, "AddTokenStatusImmediately", new[] { typeof(string), typeof(string) });
                    _mScheduleProgress = FindInstance(_tTokenManager, "ScheduleProgress", new[] { typeof(string), typeof(float) });
                    _mIsStatusInToken = FindInstance(_tTokenManager, "IsStatusInToken", new[] { typeof(string), typeof(string) });
                }

                
                
                
                
                
                
                if (_mGetTokenData != null) _tMapTokenData = _mGetTokenData.ReturnType;
                _tEntityDataManager = DialogueInjector.ResolveTypeSimple("EntityDataManager");
                if (_tEntityDataManager != null)
                {
                    try
                    {
                        var pEff = _tEntityDataManager.GetProperty("TokenStatusEffectsData", BindingFlags.Public | BindingFlags.Static);
                        if (pEff != null && pEff.PropertyType.IsGenericType)
                            _tEffect = pEff.PropertyType.GetGenericArguments()[0];
                    }
                    catch { _tEffect = null; }
                }
                if (_tTokenManager != null && _tMapTokenData != null && _tEffect != null)
                {
                    _mAddTokenStatus3 = FindInstance(_tTokenManager, "AddTokenStatus", new[] { _tMapTokenData, _tEffect, typeof(bool) });
                    _mOnStatusAdded = FindInstance(_tTokenManager, "OnStatusAdded", new[] { _tMapTokenData, _tEffect, typeof(bool) });
                    _mRemoveTokenStatusMap = FindInstance(_tTokenManager, "RemoveTokenStatus", new[] { _tMapTokenData, _tEffect });
                }
                
                
                if (_tTokenManager != null)
                    _mRemoveTokenStatusStr2 = FindInstance(_tTokenManager, "RemoveTokenStatus", new[] { typeof(string), typeof(string) });

                
                var helperT = DialogueInjector.ResolveTypeSimple("EntityHelper");
                if (helperT != null)
                {
                    foreach (var m in helperT.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (m == null || m.Name != "ApplyEntityUpdates" || m.GetParameters().Length != 1) continue;
                        _mApplyEntityUpdates = m; break;
                    }
                }

                
                var euT = DialogueInjector.ResolveTypeSimple("EntityUpdate");
                if (euT != null)
                {
                    _cEntityUpdate = euT.GetConstructor(new[] { typeof(string), typeof(string), typeof(string) });
                    _entityUpdateSetters = FindEntityUpdateSetters(euT);
                }
            }
            catch (Exception e)
            {
                _refBroken = true;
                _refWhy = "解析过程抛异常：" + e.GetType().Name + " — " + Short(e.Message);
                return;
            }

            
            var inv = new Mega2Core.Inventory();
            inv.ArticyLuaHelper = DialogueInjector.ResolveTypeSimple("ArticyLuaHelper") != null;
            inv.VeinsLuaHelper = DialogueInjector.ResolveTypeSimple("VeinsLuaHelper") != null;
            inv.GetTokenDataByName = _mGetTokenData != null;
            inv.TokenStatusEffectsData = _tEffect != null;
            inv.AddTokenStatus3 = _mAddTokenStatus3 != null;
            inv.AddTokenStatusImmediately = _mAddTokenStatusImmediate != null;
            inv.OnStatusAdded = _mOnStatusAdded != null;
            inv.ScheduleProgress = _mScheduleProgress != null;
            inv.RemoveTokenStatusMap = _mRemoveTokenStatusMap != null;
            inv.EntityUpdateCtor3 = _cEntityUpdate != null;
            inv.EntityUpdateSetters = _entityUpdateSetters != null;
            inv.ApplyEntityUpdates = _mApplyEntityUpdates != null;

            _caps = Mega2Core.Resolve(inv);
            var verdict = Mega2Core.Judge(_caps);

            if (!inv.VeinsLuaHelper && !inv.ArticyLuaHelper) why.Add("Lua 助手（VeinsLuaHelper / ArticyLuaHelper 都不在）");
            if (!inv.GetTokenDataByName) why.Add("TokenManager.GetTokenDataByTokenDataNameInDatabase(string)");
            if (!inv.TokenStatusEffectsData) why.Add("TokenStatusEffectData 类型（EntityDataManager.TokenStatusEffectsData）");
            if (_caps.WriteLegs == Mega2Core.Legs.None)
                why.Add("三条写路都缺：AddTokenStatusImmediately(String,String) / OnStatusAdded(MapTokenData,TokenStatusEffectData,bool) / EntityHelper.ApplyEntityUpdates(List<EntityUpdate>)");
            if (_caps.ScheduleProgress == false) why.Add("TokenManager.ScheduleProgress(string,float)（软缺口：进度条不会自己走）");

            if (verdict == Mega2Core.Verdict.HardGap)
            {
                _refBroken = true;
                _refWhy = "硬缺口：" + string.Join("、", why.ToArray());
                return;
            }
            _refWhy = why.Count == 0 ? "" : ("软缺口（可降级）：" + string.Join("、", why.ToArray()));
            _refReady = true;
            if (_refWhy.Length > 0 && _log != null) Info("[OI][mega2][ref] " + _refWhy);
            Info("[OI][mega2][ref] ★ 4.0.0 写路选择：" + LegsText(_caps));
        }

        



        private static PropertyInfo[] FindEntityUpdateSetters(Type euT)
        {
            try
            {
                var a = euT.GetProperty("nameInDatabase", BindingFlags.Public | BindingFlags.Instance);
                var b = euT.GetProperty("fieldName", BindingFlags.Public | BindingFlags.Instance);
                var c = euT.GetProperty("fieldValue", BindingFlags.Public | BindingFlags.Instance);
                if (a == null || b == null || c == null) return null;
                if (!a.CanWrite || !b.CanWrite || !c.CanWrite) return null;
                return new[] { a, b, c };
            }
            catch { return null; }
        }

        
        private static string LegsText(Mega2Core.Capabilities c)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("legs=").Append(c.WriteLegs.ToString()).Append(" primary=").Append(c.PrimaryLeg.ToString());
            sb.Append(" flags=").Append(c.FlagsReadable ? "✓" : "✘");
            sb.Append(" tokenData=").Append(c.TokenDataReadable ? "✓" : "✘");
            sb.Append(" effectTable=").Append(c.EffectTable ? "✓" : "✘");
            sb.Append(" schedule=").Append(c.ScheduleProgress ? "✓" : "✘");
            sb.Append(" remove=").Append(c.RemoveStatus ? "✓" : "✘");
            return sb.ToString();
        }

        private static MethodInfo FindStatic(Type t, string name, int argc, Type arg0)
        {
            try
            {
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                {
                    if (m == null || m.Name != name) continue;
                    var ps = m.GetParameters();
                    if (ps.Length != argc) continue;
                    if (ps[0].ParameterType != arg0) continue;
                    return m;
                }
            }
            catch { }
            return null;
        }

        private static MethodInfo FindInstance(Type t, string name, Type[] args)
        {
            try
            {
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m == null || m.Name != name) continue;
                    var ps = m.GetParameters();
                    if (ps.Length != args.Length) continue;
                    bool same = true;
                    for (int i = 0; i < ps.Length; i++) if (ps[i].ParameterType != args[i]) { same = false; break; }
                    if (!same) continue;
                    return m;
                }
            }
            catch { }
            return null;
        }

        
        
        

        









        private static Mega2Core.Tri FlagValue(string key)
        {
            try
            {
                bool v; string how;
                if (ArticyVars.TryReadBool(key, out v, out how))
                    return v ? Mega2Core.Tri.True : Mega2Core.Tri.False;
                NoteOnce("istrue_" + key, "[OI][mega2] ⚠ 旗读不到（判定作废项，**不等于旗为假**）：" + key
                    + "｜原因=" + Short(how));
                return Mega2Core.Tri.Unknown;
            }
            catch (Exception e)
            {
                NoteOnce("istruex_" + key, "[OI][mega2] ⚠ 读旗抛异常（当读不到处理）：" + key
                    + " — " + Short(Innermost(e)));
                return Mega2Core.Tri.Unknown;
            }
        }

        
        private static bool LuaIsTrue(string key) { return FlagValue(key) == Mega2Core.Tri.True; }

        
        private static object FindSceneComponent(Type t)
        {
            if (t == null) return null;
            try
            {
                
                
                var uoT = DialogueInjector.ResolveType("UnityEngine.Object");
                if (uoT == null) uoT = DialogueInjector.ResolveTypeSimple("UnityEngine.Object");
                if (uoT == null) uoT = DialogueInjector.ResolveTypeSimple("Object");
                if (uoT == null) return null;
                Array arr = null;
                var m = uoT.GetMethod("FindObjectsOfType", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                if (m != null) { try { arr = m.Invoke(null, new object[] { t }) as Array; } catch { } }
                if (arr == null || arr.Length == 0)
                {
                    var m2 = uoT.GetMethod("FindObjectsOfTypeAll", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                    if (m2 != null) { try { arr = m2.Invoke(null, new object[] { t }) as Array; } catch { } }
                }
                if (arr == null) return null;
                foreach (var o in arr) if (o != null) return o;
            }
            catch { }
            return null;
        }

        









        private static MethodInfo PickBySignature(Type type, string methodName, int[] arities,
                                                  string label, out string selWhy)
        {
            selWhy = "";
            var cands = new List<MethodInfo>();
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic
                                              | BindingFlags.Instance | BindingFlags.Static))
            {
                if (m == null || m.Name != methodName) continue;
                cands.Add(m);
            }
            int[] counts = new int[cands.Count];
            for (int i = 0; i < cands.Count; i++) counts[i] = cands[i].GetParameters().Length;

            string coreWhy;
            int pick = Mega2Core.PickCandidate(counts, arities, out coreWhy);

            
            if (cands.Count > 1)
                Warn("[OI][mega2][install] ⚠ " + label + " 有 " + cands.Count + " 个同名重载 ⇒ 改按签名选："
                     + CandsBrief(cands));

            if (pick == Mega2Core.PickNoCandidate)
            {
                selWhy = coreWhy;
                return null;
            }
            if (pick == Mega2Core.PickAmbiguous)
            {
                selWhy = coreWhy + "（候选：" + CandsBrief(cands) + (arities == null ? "" : "｜期望参数个数 [" + JoinInts(arities) + "]") + "）";
                return null;
            }
            
            if (coreWhy.Length > 0)
                Warn("[OI][mega2][install] ⚠ " + label + "：" + coreWhy + "（" + SigOf(cands[pick]) + "）");
            if (cands.Count > 1)
                selWhy = coreWhy + "（" + SigOf(cands[pick]) + "）";
            return cands[pick];
        }

        private static string SigOf(MethodInfo m)
        {
            try
            {
                var ps = m.GetParameters();
                var sb = new System.Text.StringBuilder();
                sb.Append(m.Name).Append('(');
                for (int i = 0; i < ps.Length; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.Append(ps[i].ParameterType.Name);
                }
                sb.Append(')');
                return sb.ToString();
            }
            catch { return m == null ? "?" : m.Name; }
        }

        private static string CandsBrief(List<MethodInfo> ms)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < ms.Count; i++)
            {
                if (i > 0) sb.Append(" ／ ");
                sb.Append(SigOf(ms[i]));
            }
            return sb.ToString();
        }

        private static string JoinInts(int[] a)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append('/');
                sb.Append(a[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        private static int PatchEntry(Harmony harmony, Type type, string methodName, bool isPost,
                                      Action<PatchContext> body, int prio, string label, ref int miss,
                                      int[] arities = null)
        {
            try
            {
                string selWhy;
                MethodInfo target = PickBySignature(type, methodName, arities, label, out selWhy);
                if (target == null)
                {
                    miss++;
                    Err("[OI][mega2][install] ✘ 找不到 " + label + " ⇒ 该挂点缺失（" + selWhy + "）");
                    return 1;
                }
                if (selWhy.Length > 0)
                    Info("[OI][mega2][install] ✓ " + label + " 目标已按签名确定：" + selWhy);

                if (body == null) { miss++; Err("[OI][mega2][install] ✘ 补丁体为空 " + label + " ⇒ 该挂点缺失"); return 1; }

                
                
                if (isPost)
                    _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, target, PatchScope.Any, prio, body));
                else
                    _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, target, PatchScope.Any, prio, body));
                Info("[OI][mega2][install] ✓ 挂上 " + label + (isPost ? "（Postfix）" : "（Prefix）"));
                return 0;
            }
            catch (Exception e)
            {
                miss++;
                Err("[OI][mega2][install] ✘ 挂 " + label + " 抛异常：" + e.GetType().Name + " — " + Short(e.Message));
                return 1;
            }
        }

        private static bool Contains(string[] arr, string value)
        {
            return CountOf(arr, value) > 0;
        }

        private static int CountOf(string[] arr, string value)
        {
            if (arr == null || value == null) return 0;
            int c = 0;
            for (int i = 0; i < arr.Length; i++)
                if (string.Equals(arr[i], value, StringComparison.Ordinal)) c++;
            return c;
        }

        private static string Join(string[] arr)
        {
            if (arr == null) return "?";
            if (arr.Length == 0) return "（空）";
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(arr[i]);
            }
            return sb.ToString();
        }

        private static string FlagsBrief(Mega2Core.Tri[] on)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Buildings.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(Buildings[i].Name).Append('=')
                  .Append(on[i] == Mega2Core.Tri.True ? "true"
                        : on[i] == Mega2Core.Tri.False ? "false" : "★读不到");
            }
            return sb.ToString();
        }

        private static string Yes(MethodBase m) { return m == null ? "✘" : "✓"; }

        private static string SafeAsmName(Type t)
        {
            try { return t.Assembly.GetName().Name; } catch { return "?"; }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        



        internal static void AnnounceToPlayer(string line)
        {
            if (string.IsNullOrEmpty(line)) return;
            if (string.Equals(_announcedKey, line, StringComparison.Ordinal)) return;
            try
            {
                var panelsT = DialogueInjector.ResolveTypeSimple("Panels");
                if (panelsT == null) { NoteOnce("ann_nopanel", "[OI][mega2][ui] ⚠ 找不到 Panels 类型 ⇒ 玩家通知发不出（只留日志）"); return; }
                object panels = Reflect.Static(panelsT, "Instance", "instance");
                if (panels == null) { NoteOnce("ann_noinst", "[OI][mega2][ui] ⚠ Panels.Instance 为 null ⇒ 玩家通知发不出（只留日志）"); return; }

                object np = Reflect.Prop(panels, "NotificationPanel");
                if (np == null) { NoteOnce("ann_nonp", "[OI][mega2][ui] ⚠ Panels.Instance.NotificationPanel 为 null ⇒ 玩家通知发不出（只留日志）"); return; }

                
                Type ndT = null;
                try
                {
                    var nt = np.GetType();
                    foreach (var cand in nt.GetNestedTypes(BindingFlags.Public)) { if (cand.Name == "NotificationData") { ndT = cand; break; } }
                }
                catch { ndT = null; }
                if (ndT == null) { NoteOnce("ann_nodata", "[OI][mega2][ui] ⚠ 找不到 NotificationPanel.NotificationData ⇒ 玩家通知发不出（只留日志）"); return; }

                object nd = Activator.CreateInstance(ndT);
                if (nd == null) { NoteOnce("ann_nowrap", "[OI][mega2][ui] ⚠ 造不出 NotificationData 实例 ⇒ 玩家通知发不出（只留日志）"); return; }
                Reflect.SetPropOrField(nd, "title", "第二巨构");
                Reflect.SetPropOrField(nd, "subtitle", line);

                var show = np.GetType().GetMethod("ShowNotification", BindingFlags.Public | BindingFlags.Instance,
                                                  null, new[] { ndT }, null);
                if (show == null) { NoteOnce("ann_nomethod", "[OI][mega2][ui] ⚠ NotificationPanel 没有 ShowNotification(NotificationData) ⇒ 玩家通知发不出（只留日志）"); return; }
                show.Invoke(np, new[] { nd });
                _announcedKey = line;
                Info("[OI][mega2][ui] ✓ 已向玩家弹出多选结果一行");
            }
            catch (Exception e)
            {
                NoteOnce("ann_ex", "[OI][mega2][ui] ⚠ 玩家通知抛异常（已吞，不影响存档）：" + Short(Innermost(e)));
            }
        }

        private static Exception Innermost(Exception e)
        {
            while (e != null && e.InnerException != null) e = e.InnerException;
            return e;
        }

        
        private static string Short(Exception e)
        {
            var inner = Innermost(e);
            return Short(inner == null ? "(无)" : inner.Message);
        }

        private static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "(空)";
            s = s.Replace('\n', ' ').Replace('\r', ' ').Trim();
            return s.Length <= 120 ? s : s.Substring(0, 120) + "…";
        }

        
        private static void NoteOnce(string key, string msg)
        {
            try
            {
                if (_onceKeys.Contains(key)) return;
                _onceKeys.Add(key);
            }
            catch { }
            Info(msg);
        }

        
        private static void WarnOnce(string key, string msg)
        {
            try
            {
                if (_onceKeys.Contains(key)) return;
                _onceKeys.Add(key);
            }
            catch { }
            Warn(msg);
        }

        private static void Info(string s) { try { if (_log != null) _log.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { if (_log != null) _log.LogWarning(s); } catch { } }
        private static void Err(string s) { try { if (_log != null) _log.LogError(s); } catch { } }
    }
}
