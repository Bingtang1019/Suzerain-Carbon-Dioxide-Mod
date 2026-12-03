

































































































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

        
        private static bool _refReady;
        private static bool _refBroken;
        private static string _refWhy = "";
        private static MethodInfo _mIsTrue;
        



        private static MethodInfo _mRunInstant;        
        private static MethodInfo _mGetTokenData;      
        private static MethodInfo _mAddTokenStatus;
        




        private static MethodInfo _mAddTokenStatusImmediate;
        




        private static MethodInfo _mAddTokenStatus3;
        private static MethodInfo _mApplyEntityUpdates;
        private static ConstructorInfo _cEntityUpdate; 
        private static Type _tTokenManager;
        



        private static object _tmInstance;

        





        internal static object TmInstance { get { return _tmInstance; } }
        private static Type _tLuaHelper;

        
        
        
        
        private static MethodInfo _mScheduleProgress;   
        private static MethodInfo _mIsStatusInToken;    
        private static MethodInfo _mRemoveTokenStatusMap; 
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

                int gone = 0;
                var persistence = DialogueInjector.ResolveTypeSimple("PersistenceManager");
                if (persistence == null)
                {
                    miss++; gone++;
                    Err("[OI][mega2][install] ✘✘ 找不到 PersistenceManager 类型 ⇒ 全部挂点不可用（分母 4 / 挂 0）");
                }
                else
                {
                    
                    gone += PatchEntry(harmony, persistence, "TurnSave", false,
                        ctx => Pre_TurnSave(), BusPrioPrefixSave, "PersistenceManager.TurnSave", ref miss);
                    gone += PatchEntry(harmony, persistence, "Autosave", false,
                        ctx => Pre_Autosave(), BusPrioPrefixSave, "PersistenceManager.Autosave", ref miss);
                    gone += PatchEntry(harmony, persistence, "ManualSave", false,
                        ctx => Pre_ManualSave(), BusPrioPrefixSave, "PersistenceManager.ManualSave", ref miss);

                    
                    if (HealOnLoad)
                        gone += PatchEntry(harmony, persistence, "LoadSaveFile", true,
                            ctx => Post_LoadSaveFile(), BusPrioDefault, "PersistenceManager.LoadSaveFile", ref miss);
                    else
                        Info("[OI][mega2][install] HealOnLoad=false ⇒ 不挂 LoadSaveFile（分母 4 / 本次少挂 1）");
                }

                int good = 4 - gone;

                
                
                
                
                try
                {
                    Type luaT = DialogueInjector.ResolveTypeSimple("ArticyLuaHelper");
                    if (luaT != null)
                    {
                        int lu = 0;
                        foreach (string nm in new[] { "Run", "RunInstant" })
                        {
                            lu += PatchEntry(harmony, luaT, nm, true,
                                ctx => Post_LuaTick(BusStr0(ctx)), BusPrioDefault,
                                "ArticyLuaHelper." + nm + " → Mega2.Tick", ref miss);
                        }
                        if (lu > 0) Info("[OI][mega2][install] ✓ 挂上 ArticyLuaHelper.Run/RunInstant → 运行中重试驱动（" + lu + "/2）");
                        good += lu;
                    }
                    else Warn("[OI][mega2][install] ⚠ 找不到 ArticyLuaHelper ⇒ 无运行中重试驱动");
                }
                catch (Exception eLu) { Warn("[OI][mega2][install] ⚠ 挂 Lua 重试驱动失败：" + Short(eLu.Message)); }

                
                
                
                
                
                
                try
                {
                    Type tmT = DialogueInjector.ResolveTypeSimple("TokenManager");
                    if (tmT != null)
                    {
                        int aw = PatchEntry(harmony, tmT, "Awake", true,
                            ctx => Post_TokenManagerAwake(ctx.Instance), BusPrioDefault,
                            "TokenManager.Awake", ref miss);
                        if (aw > 0) Info("[OI][mega2][install] ✓ 挂上 TokenManager.Awake（出现即自愈）");
                        good += aw;
                    }
                    else Warn("[OI][mega2][install] ⚠ 找不到 TokenManager 类型 ⇒ 无法挂\"出现即自愈\"");
                }
                catch (Exception eAw) { Warn("[OI][mega2][install] ⚠ 挂 TokenManager.Awake 失败：" + Short(eAw.Message)); }

                ok += good;
                _installed = good > 0;
                Info("[OI][mega2][install] ★ 挂载完成：成功 " + good + " / 候选 5（失败 " + gone + "）"
                   + "｜反射：IsTrue=" + Yes(_mIsTrue) + " GetTokenData=" + Yes(_mGetTokenData)
                   + " AddTokenStatus3(立即)=" + Yes(_mAddTokenStatus3) + " AddTokenStatus2(延迟)=" + Yes(_mAddTokenStatus)
                   + " ScheduleProgress=" + Yes(_mScheduleProgress) + " IsStatusInToken=" + Yes(_mIsStatusInToken)
                   + " EffectType=" + (_tEffect != null ? "✓" : "✘") + " ApplyEntityUpdates=" + Yes(_mApplyEntityUpdates)
                   + " EntityUpdate.ctor=" + Yes(_cEntityUpdate));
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
        private static void Post_LoadSaveFile() { SelfHeal("LoadSaveFile"); }
        
        private static void Post_TokenManagerAwake(object __instance)
        {
            try { if (__instance != null) _tmInstance = __instance; } catch { }
            SelfHeal("TokenManager.Awake");
        }

        
        
        
        private static bool _healDone;
        private static int _lastTickMs;

        internal static void Tick()
        {
            try
            {
                if (!Enabled || _healDone) return;
                int now = Environment.TickCount;
                if (now - _lastTickMs < 2000) return;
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
                if (_mIsTrue == null)
                {
                    NoteOnce("noistrue", "[OI][mega2][heal] ✘ ArticyLuaHelper.IsTrue 未解析 ⇒ 读不到旗，本回合判定作废（分母=4 旗 / 读到 0 条）");
                    return;
                }

                
                var on = new bool[Buildings.Length];
                int n = 0;
                for (int i = 0; i < Buildings.Length; i++)
                {
                    on[i] = LuaIsTrue(Buildings[i].Flag);
                    if (on[i]) n++;
                }
                bool noInvest = LuaIsTrue(FlagNoInvestment);
                bool total = LuaIsTrue(FlagStarted2nd);

                if (n == 0)
                {
                    
                    if (_lastN != 0)
                    {
                        _lastN = 0; _lastM = 0;
                        Info("[OI][mega2][heal] where=" + where + " 分母=4 旗为真 N=0"
                           + "（NoInvestment=" + noInvest + " 总旗=" + total + "）⇒ 零动作（不写任何东西）");
                    }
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
                if (ForceBuilt)
                {
                    for (int pi = 0; pi < Buildings.Length; pi++)
                    {
                        if (!on[pi]) continue;
                        string[] preLst; string preWhy;
                        if (!TryReadStatusList(tm, Buildings[pi], out preLst, out preWhy)) continue;
                        if (Contains(preLst, Buildings[pi].Status)) continue;   
                        string preEWhy;
                        object preEff = FindEffect(Buildings[pi].Status, out preEWhy);
                        if (preEff != null && Reflect.ToInt(Reflect.Prop(preEff, "ProgressPercentage")) > 0) preDone++;
                    }
                    if (preDone > 0)
                        Info("[OI][mega2][heal] 强制完工模式：本档已有 " + preDone + " 个建筑建成 ⇒ 被 Hub 落下的同批建筑将直接收尾成已建成");
                }

                
                int attached = 0, wrote = 0, readOk = 0, dup = 0, nonEmpty = 0, orphan = 0, noList = 0, completed = 0, forced = 0;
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
                        if (hits > 1) { dup++; Warn("[OI][mega2][heal] ⚠ 重复挂载：" + b.City + " 列表里 [" + b.Status + "] 出现 " + hits + " 次（观测项，见破坏面）"); }
                    }

                    if (has)
                    {
                        if (on[i])
                        {
                            attached++;
                            
                            if (ForceBuilt && preDone > 0)
                            {
                                string rwhy;
                                NativeRemove(tm, b.City, b.Status, out rwhy);
                                ApplyBuiltState(tm, b);
                                completed++; forced++;
                                NoteOnce("force1_" + b.Name, "[OI][mega2][heal] ★强制完工 " + b.Name
                                    + "（在建 → 已建成）｜摘施工效果 " + (rwhy.Length == 0 ? "ok" : "✘ " + rwhy));
                                continue;
                            }
                            
                            
                            
                            string gwhy2;
                            object effA = FindEffect(b.Status, out gwhy2);
                            string swhy;
                            if (effA != null && !EnsureSchedule(tm, effA, b, out swhy))
                                NoteOnce("sched_" + b.Name, "[OI][mega2][heal] ⚠ " + b.Name + " 已挂但排程未能建立：" + swhy);
                        }
                        else orphan++;   
                        continue;
                    }
                    
                    if (!on[i])
                    {
                        if (!haveList) NoteOnce("readfail_" + b.Name, "[OI][mega2][heal] ⚠ 读不到 " + b.City + " 的 StatusEffects（" + why + "）⇒ 无法判断是否已挂");
                        continue;
                    }

                    
                    if (ForceBuilt && preDone > 0)
                    {
                        ApplyBuiltState(tm, b);
                        completed++; forced++;
                        NoteOnce("force0_" + b.Name, "[OI][mega2][heal] ★强制完工 " + b.Name
                            + "（从未开工 → 已建成）｜按原版完工块重放");
                        continue;
                    }

                    
                    
                    
                    
                    string gwhy0;
                    object eff0 = FindEffect(b.Status, out gwhy0);
                    if (eff0 != null)
                    {
                        int pct0 = Reflect.ToInt(Reflect.Prop(eff0, "ProgressPercentage"));
                        if (pct0 > 0)
                        {
                            completed++;
                            
                            
                            
                            
                            if (pct0 >= 100) ApplyBuiltState(tm, b);
                            NoteOnce("done_" + b.Name, "[OI][mega2][heal] ✔ " + b.Name + " 判定为**已建成**（" + b.Status
                                + " 进度 " + pct0 + "% 且已从城市摘除）⇒ 不回挂");
                            continue;
                        }
                    }

                    
                    
                    
                    
                    if (!haveList)
                    {
                        noList++;
                        NoteOnce("nowrite_" + b.Name, "[OI][mega2][heal] ⛔ 旗=true 但读不到 " + b.City
                            + " 的 StatusEffects（" + why + "）⇒ **本次不写**（拒绝盲写，避免覆盖已有条目）");
                        continue;
                    }

                    
                    string path = "", wwhy = "";
                    bool okWrite = false;
                    if (UseNativeAddStatus) okWrite = WriteNative(tm, b, out wwhy);
                    if (okWrite) path = "原生AddTokenStatus(3参,立即)+ScheduleProgress(" + b.City + "," + b.Status + "," + ScheduleTurns + "回合)";
                    if (!okWrite && UseEntityUpdateFallback)
                    {
                        int count = haveList ? before.Length : -1;
                        string key = "";
                        okWrite = WriteEntityUpdate(b, count, out key, out wwhy);
                        if (okWrite) path = "EntityUpdate(" + b.City + "," + key + "," + b.Status + ")（槽位=" + (count >= 0 ? "运行时条数 " + count + " + 1" : "静态兜底 " + b.FallbackSlot.ToString(System.Globalization.CultureInfo.InvariantCulture)) + "）";
                    }

                    
                    bool afterHas = false; string[] after = null; string awhy = "";
                    if (TryReadStatusList(tm, b, out after, out awhy)) afterHas = Contains(after, b.Status);
                    else awhy = "回读失败：" + awhy;

                    
                    
                    if (afterHas) { wrote++; attached++; }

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
                
                
                
                bool identity = (m + completed == n);
                
                
                if (identity) _healDone = true;
                bool mismatch = !identity;

                if (wrote == 0 && n == _lastN && m == _lastM) return;   
                _lastN = n; _lastM = m;

                
                
                
                if (wrote > 0 || forced > 0 || mismatch)
                {
                    RefreshHud(tm);
                    if (mismatch) Info("[OI][mega2][heal] 数量失配（M+K=" + (m + completed) + " vs N=" + n + "）⇒ 已主动刷新 HUD 并保持可重试");
                }

                Info("[OI][mega2][heal] where=" + where
                   + " 分母=4 旗为真 N=" + n
                   + "（" + FlagsBrief(on) + " NoInvestment=" + noInvest + " 总旗=" + total + "）"
                   + "｜挂载命中 M=" + m + " 已建成 K=" + completed + " 本轮强制完工 F=" + forced
                   + "｜本次补写 W=" + wrote
                   + "｜读不到列表拒写 R=" + noList
                   + "｜读口自证：读到 " + readOk + "/4 城的列表，其中非空 " + nonEmpty + "/4"
                   + "｜重复=" + dup + " 旗假却已挂=" + orphan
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

            
            string ewhy;
            object eff = FindEffect(b.Status, out ewhy);
            if (eff == null) { why = "效果名不在 EntityDataManager.TokenStatusEffectsData（" + ewhy + "）"; return false; }

            
            int tt = Reflect.ToInt(Reflect.Prop(td, "Type"));
            if (tt != 1 && tt != 2) { why = "token.Type=" + tt + "（非 City/Country）⇒ set_StatusEffects 会丢弃"; return false; }

            
            if (_mAddTokenStatus3 == null) { why = "AddTokenStatus(MapTokenData,TokenStatusEffectData,bool) 未解析；"; return false; }
            try { _mAddTokenStatus3.Invoke(tm, new[] { td, eff, (object)true }); }
            catch (Exception e) { why = "AddTokenStatus(3 参) 抛异常：" + Short(Innermost(e)) + "；"; return false; }

            
            
            if (_mScheduleProgress != null)
            {
                try { _mScheduleProgress.Invoke(tm, new object[] { b.Status, (float)ScheduleTurns }); }
                catch (Exception e) { why += "ScheduleProgress 抛异常：" + Short(Innermost(e)) + "；"; }
            }
            else why += "ScheduleProgress(string,float) 未解析（进度不会自己走）；";

            return true;   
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
            if (_mAddTokenStatus3 == null) { why = "AddTokenStatus(3 参) 未解析"; return false; }
            object td;
            try { td = _mGetTokenData.Invoke(tm, new object[] { city }); }
            catch (Exception e) { why = "GetTokenData 抛异常：" + Short(Innermost(e)); return false; }
            if (td == null) { why = "城市名解析失败"; return false; }
            string ewhy;
            object eff = FindEffect(effect, out ewhy);
            if (eff == null) { why = "效果名不在全局表（" + ewhy + "）"; return false; }
            int tt = Reflect.ToInt(Reflect.Prop(td, "Type"));
            if (tt != 1 && tt != 2) { why = "token.Type=" + tt + " 非 City/Country"; return false; }
            try { _mAddTokenStatus3.Invoke(tm, new[] { td, eff, (object)true }); }
            catch (Exception e) { why = "AddTokenStatus(3 参) 抛异常：" + Short(Innermost(e)); return false; }
            return true;
        }

        
        private static bool NativeRemove(object tm, string city, string effect, out string why)
        {
            why = "";
            if (_mRemoveTokenStatusMap == null) { why = "RemoveTokenStatus(2 参) 未解析"; return false; }
            object td;
            try { td = _mGetTokenData.Invoke(tm, new object[] { city }); }
            catch (Exception e) { why = "GetTokenData 抛异常：" + Short(Innermost(e)); return false; }
            if (td == null) { why = "城市名解析失败"; return false; }
            string ewhy;
            object eff = FindEffect(effect, out ewhy);
            if (eff == null) { why = "效果名不在全局表（" + ewhy + "）"; return false; }
            try { _mRemoveTokenStatusMap.Invoke(tm, new[] { td, eff }); }
            catch (Exception e) { why = "RemoveTokenStatus(2 参) 抛异常：" + Short(Innermost(e)); return false; }
            return true;
        }

        





        private static void ApplyBuiltState(object tm, Mega2Building b)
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
            NoteOnce("built_" + b.Name, "[OI][mega2][heal] ★完工转场 " + b.Name + "｜挂建成态 " + okAdd + "/" + b.BuiltOnComplete.Length
                + " 摘旧效果 " + okRm + "/" + b.RemovedOnComplete.Length
                + "｜建造旗 " + (string.IsNullOrEmpty(b.Policy) ? "（无）" : LuaIsTrue(b.Policy) ? "已真" : polOk ? "已置真" : "★失败：" + pwy)
                + "｜开通新闻 " + newsState
                + (fail.Count > 0 ? "｜失败：" + string.Join("；", fail.ToArray()) : ""));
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
                object mlm = tm != null ? Reflect.Prop(tm, "MapLayerManager") : null;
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
            if (_cEntityUpdate == null) { why += "EntityUpdate.ctor 未解析；"; }
            if (_mApplyEntityUpdates == null || _cEntityUpdate == null) return false;

            int slot = listCount >= 0 ? listCount + 1 : b.FallbackSlot;
            key = "StatusEffect_" + slot.ToString(System.Globalization.CultureInfo.InvariantCulture);
            try
            {
                var listT = _mApplyEntityUpdates.GetParameters()[0].ParameterType;
                object list = Activator.CreateInstance(listT);
                if (list == null) { why = "造不出 " + listT.Name + "；"; return false; }
                var addM = listT.GetMethod("Add");
                if (addM == null) { why = listT.Name + " 没有 Add；"; return false; }

                object eu = _cEntityUpdate.Invoke(new object[] { b.City, key, b.Status });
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
                _tLuaHelper = DialogueInjector.ResolveTypeSimple("ArticyLuaHelper");
                if (_tLuaHelper != null) _mIsTrue = FindStatic(_tLuaHelper, "IsTrue", 1, typeof(string));
                if (_tLuaHelper != null)
                {
                    _mRunInstant = FindStatic(_tLuaHelper, "RunInstant", 1, typeof(string));
                    if (_mRunInstant == null) _mRunInstant = FindStatic(_tLuaHelper, "Run", 1, typeof(string));
                }
                if (_mIsTrue == null) why.Add("ArticyLuaHelper.IsTrue(string)");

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
                    _mRemoveTokenStatusMap = FindInstance(_tTokenManager, "RemoveTokenStatus", new[] { _tMapTokenData, _tEffect });
                }

                if (_mGetTokenData == null) why.Add("TokenManager.GetTokenDataByTokenDataNameInDatabase(string)");
                if (_mAddTokenStatus3 == null) why.Add("TokenManager.AddTokenStatus(MapTokenData,TokenStatusEffectData,bool)(3 参立即)");
                if (_mAddTokenStatus == null) why.Add("TokenManager.AddTokenStatus(string,string)");
                if (_mScheduleProgress == null) why.Add("TokenManager.ScheduleProgress(string,float)");
                if (_tEffect == null) why.Add("TokenStatusEffectData 类型（EntityDataManager.TokenStatusEffectsData）");

                var helperT = DialogueInjector.ResolveTypeSimple("EntityHelper");
                if (helperT != null)
                {
                    foreach (var m in helperT.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (m == null || m.Name != "ApplyEntityUpdates" || m.GetParameters().Length != 1) continue;
                        _mApplyEntityUpdates = m; break;
                    }
                }
                if (_mApplyEntityUpdates == null) why.Add("EntityHelper.ApplyEntityUpdates(1 参数)");

                var euT = DialogueInjector.ResolveTypeSimple("EntityUpdate");
                if (euT != null) _cEntityUpdate = euT.GetConstructor(new[] { typeof(string), typeof(string), typeof(string) });
                if (_cEntityUpdate == null) why.Add("EntityUpdate(string,string,string)");
            }
            catch (Exception e)
            {
                _refBroken = true;
                _refWhy = "解析过程抛异常：" + e.GetType().Name + " — " + Short(e.Message);
                return;
            }

            
            if (_mIsTrue == null || _mGetTokenData == null)
            {
                _refBroken = true;
                _refWhy = "硬缺口：" + string.Join("、", why.ToArray());
                return;
            }
            if (_mAddTokenStatus3 == null && _mAddTokenStatusImmediate == null && _mApplyEntityUpdates == null)
            {
                _refBroken = true;
                _refWhy = "三条写路都缺：" + string.Join("、", why.ToArray());
                return;
            }
            _refWhy = why.Count == 0 ? "" : ("软缺口（可降级）：" + string.Join("、", why.ToArray()));
            _refReady = true;
            if (_refWhy.Length > 0 && _log != null) Info("[OI][mega2][ref] " + _refWhy);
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

        
        
        

        
        private static bool LuaIsTrue(string key)
        {
            try
            {
                if (_mIsTrue == null) return false;
                object v = _mIsTrue.Invoke(null, new object[] { key });
                if (v is bool) return (bool)v;
                return false;
            }
            catch (Exception e)
            {
                NoteOnce("istrue_" + key, "[OI][mega2] ⚠ IsTrue(" + key + ") 抛异常：" + Short(Innermost(e)) + " ⇒ 当假处理");
                return false;
            }
        }

        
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

        private static int PatchEntry(Harmony harmony, Type type, string methodName, bool isPost,
                                      Action<PatchContext> body, int prio, string label, ref int miss)
        {
            try
            {
                MethodInfo target = null;
                foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
                {
                    if (m == null || m.Name != methodName) continue;
                    target = m; break;   
                }
                if (target == null) { miss++; Err("[OI][mega2][install] ✘ 找不到 " + label + " ⇒ 该挂点缺失"); return 1; }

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

        private static string FlagsBrief(bool[] on)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Buildings.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(Buildings[i].Name).Append('=').Append(on[i] ? "true" : "false");
            }
            return sb.ToString();
        }

        private static string Yes(MethodBase m) { return m == null ? "✘" : "✓"; }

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

        private static void Info(string s) { try { if (_log != null) _log.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { if (_log != null) _log.LogWarning(s); } catch { } }
        private static void Err(string s) { try { if (_log != null) _log.LogError(s); } catch { } }
    }
}
