using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;

namespace Oikonomia
{
    












































    internal static class VeinsInject
    {
        private static ManualLogSource _log;

        
        internal sealed class Payload
        {
            public string Owner;      
            public string Table;      
            







            public string Marker;
            public Func<string> BuildEntries;  
            







            public Action OnApplied;

            







            public Func<bool> Gate;

            











            public Func<string, bool> GateWithJson;

            
            public int ServedCount;      
            public int MergedCount;      
            


            public int AlreadyCount;
            public int GateSkipCount;    
            public int GateJsonSkipCount; 
            public string LastWhy;       
            public int LastItemsBefore = -1;
            public int LastItemsAfter = -1;
            public bool LastMarkerInResult;
            public bool LastOriginalPreserved;
        }

        private static readonly List<Payload> Payloads = new List<Payload>();

        
        private static readonly Dictionary<string, List<Payload>> ByTable =
            new Dictionary<string, List<Payload>>(StringComparer.Ordinal);

        private static readonly object Gate = new object();

        
        private static Type _dbMgr;        
        private static Type _rtMgr;        
        private static MethodInfo _getJson;
        private static MethodInfo _loadEntityFile;   
        private static PropertyInfo _isLoaded;
        private static MethodInfo _tryOverrideDir;

        private static bool _installed;
        private static bool _writeHooked; 
        private static int _dataReadyRuns;

        
        private static readonly List<string> _hookedLabels = new List<string>();
        private static readonly List<string> _unhookable = new List<string>();

        
        private static readonly HashSet<string> _asked = new HashSet<string>(StringComparer.Ordinal);
        private static int _getJsonCalls;

        




        [ThreadStatic] private static bool _merging;

        private static bool _everLoadedTrue;
        private static bool _allServedLogged;

        





        internal static string OverrideDirectory;

        
        
        

        










        internal static void Register(string owner, string table, string marker, Func<string> buildEntries,
                                      Action onApplied = null, Func<bool> gate = null,
                                      Func<string, bool> gateWithJson = null)
        {
            if (string.IsNullOrEmpty(table) || buildEntries == null) return;
            lock (Gate)
            {
                List<Payload> list;
                if (!ByTable.TryGetValue(table, out list))
                {
                    list = new List<Payload>();
                    ByTable[table] = list;
                }
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Owner == owner)
                    {
                        list[i].BuildEntries = buildEntries;   
                        list[i].Marker = marker;
                        list[i].OnApplied = onApplied;
                        list[i].Gate = gate;
                        list[i].GateWithJson = gateWithJson;
                        return;
                    }
                }
                var p = new Payload
                {
                    Owner = owner,
                    Table = table,
                    Marker = marker,
                    BuildEntries = buildEntries,
                    OnApplied = onApplied,
                    Gate = gate,
                    GateWithJson = gateWithJson,
                };
                list.Add(p);
                Payloads.Add(p);
            }
            if (_log != null) _log.LogInfo("[OI][veins] registered payload table=" + table + " owner=" + owner
                                          + " gate=" + (gate != null)
                                          + (gateWithJson != null ? " gateWithJson=true" : ""));
        }

        
        
        

        









        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log)
        {
            _log = log;
            if (_installed) return;
            _installed = true;
            _asm0 = asm;

            
            if (string.IsNullOrEmpty(OverrideDirectory))
            {
                try { OverrideDirectory = Environment.GetEnvironmentVariable("OI_VEINS_OVERRIDE_DIR"); }
                catch { }
                if (!string.IsNullOrEmpty(OverrideDirectory))
                    _log.LogInfo("[OI][veins][A] override 目录（来自环境变量 OI_VEINS_OVERRIDE_DIR）= "
                                 + OverrideDirectory);
            }

            _dbMgr = Reflect.FindType(asm, "VeinsDatabaseManager");
            _rtMgr = Reflect.FindType(asm, "VeinsRuntimeManager");

            if (_dbMgr == null)
            {
                _log.LogError("[OI][veins] ✘ 解析不到 VeinsDatabaseManager ⇒ 4.0.0 运行期数据注入**整体不可用**；"
                              + "请改走离线 bundle 路线");
                Suzerain.DiagKit.Diag.Missing("veins.inject", "VeinsDatabaseManager 缺失");
                return;
            }

            
            
            
            _getJson = Reflect.FindMethod(_dbMgr, "GetJson", 1);
            _isLoaded = _dbMgr.GetProperty("IsLoaded",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            _tryOverrideDir = Reflect.FindMethod(_dbMgr, "TryUseOverrideDirectory");
            if (_rtMgr != null) _loadEntityFile = Reflect.FindMethod(_rtMgr, "LoadEntityFile");

            _log.LogInfo("[OI][veins] 装载面解析：VeinsDatabaseManager @" + SafeAsm(_dbMgr)
                         + "（GetJson=" + (_getJson != null) + " IsLoaded=" + (_isLoaded != null)
                         + " TryUseOverrideDirectory=" + (_tryOverrideDir != null) + "）"
                         + "｜VeinsRuntimeManager @" + (SafeAsm(_rtMgr) ?? "MISSING")
                         + "（LoadEntityFile=" + (_loadEntityFile != null)
                         + " ← ★ 本版**只记录不调用**：实测它不是写入通道）");

            if (_getJson == null)
            {
                _log.LogError("[OI][veins] ✘ GetJson 不存在 ⇒ 没有写入通道：4.0.0 的数据注入无法进行"
                              + "（上一版靠 LoadEntityFile 写，实测**静默丢弃**）。请改走离线 bundle 路线");
                Suzerain.DiagKit.Diag.Missing("veins.inject", "VeinsDatabaseManager.GetJson 缺失");
                return;
            }

            
            try
            {
                var h = harmony;
                Suzerain.PatchBus.PatchBus.Configure(null, line => { try { _log?.LogInfo(line); } catch { } });

                
                TryPost(h, _getJson, "VeinsDatabaseManager.GetJson", "Oikonomia.VeinsInject.GetJson",
                    ctx => PostfixGetJson(ctx), isWriteChannel: true);

                
                var loadAsync = Reflect.FindMethod(_dbMgr, "LoadAsync");
                if (loadAsync != null && _tryOverrideDir != null)
                {
                    try
                    {
                        _subs.Add(Suzerain.PatchBus.PatchBus.SubscribePrefixReadOnly(
                            h, "Oikonomia.VeinsInject.A", loadAsync, Suzerain.PatchBus.PatchScope.Any,
                            700, ctx => ApplyOverrideDirectory()));
                        Suzerain.DiagKit.Diag.Ok("veins:VeinsDatabaseManager.LoadAsync(prefix/A)");
                        _log.LogInfo("[OI][veins] prefix 已挂 VeinsDatabaseManager.LoadAsync（Route A override 目录）");
                    }
                    catch (Exception e)
                    {
                        _log.LogWarning("[OI][veins][A] LoadAsync prefix 挂载失败：" + e.GetType().Name + ": " + e.Message);
                    }
                }
                else
                {
                    _log.LogWarning("[OI][veins][A] LoadAsync=" + (loadAsync != null)
                                    + " TryUseOverrideDirectory=" + (_tryOverrideDir != null)
                                    + " ⇒ Route A 不挂");
                }

                
                TryPost(h, Reflect.FindMethod(_dbMgr, "LoadRuntimeData"),
                    "VeinsDatabaseManager.LoadRuntimeData", "Oikonomia.VeinsInject.DataReady",
                    ctx => OnDataReady("hook:VeinsDatabaseManager.LoadRuntimeData"), isWriteChannel: false);
                if (_rtMgr != null)
                    TryPost(h, Reflect.FindMethod(_rtMgr, "FinalizeLoad"),
                        "VeinsRuntimeManager.FinalizeLoad", "Oikonomia.VeinsInject.DataReady",
                        ctx => OnDataReady("hook:VeinsRuntimeManager.FinalizeLoad"), isWriteChannel: false);

                
                TryPost(h, Reflect.FindMethod(_dbMgr, "AddEntities"),
                    "VeinsDatabaseManager.AddEntities", "Oikonomia.VeinsInject.AddEntities",
                    ctx => OnDataReady("hook:VeinsDatabaseManager.AddEntities"), isWriteChannel: false);
            }
            catch (Exception e)
            {
                _log.LogError("[OI][veins] ✘ 钩子挂载异常：" + e.GetType().Name + ": " + e.Message);
            }

            LogHookStatus();
            _log.LogInfo("[OI][veins] 安装完成：writeHooked=" + _writeHooked + " subs=" + _subs.Count
                         + " payloads=" + Payloads.Count);

            if (!_writeHooked)
            {
                _log.LogError("[OI][veins] ✘✘ 写入通道（GetJson postfix）没挂上 ⇒ 本次启动**不会有任何内容注入**。"
                              + "用户可见后果：新闻/百科/局势/自建法令/分页公告全都不出现。"
                              + "请按上面的挂载失败原因处理，或改走离线 bundle 路线。");
                Suzerain.DiagKit.Diag.Fail("veins.gate", "GetJson postfix not hooked");
            }
        }

        
        private static void TryPost(Harmony h, MethodBase target, string label, string owner,
            Action<Suzerain.PatchBus.PatchContext> cb, bool isWriteChannel)
        {
            if (target == null)
            {
                string why = "目标方法不存在";
                if (!isWriteChannel) _unhookable.Add(label + "（" + why + "）");
                _log.LogWarning("[OI][veins] 钩点 " + label + " " + why + " ⇒ 少一条触发路径（其余钩点仍生效）");
                return;
            }
            try
            {
                _subs.Add(Suzerain.PatchBus.PatchBus.SubscribePostfix(
                    h, owner, target, Suzerain.PatchBus.PatchScope.Any, 700, cb));
                Suzerain.DiagKit.Diag.Ok("veins:" + label + "(postfix)");
                _log.LogInfo("[OI][veins] postfix 已挂 " + label + (isWriteChannel ? "　★ 写入通道" : "（数据就绪报告）"));
                if (!_hookedLabels.Contains(label)) _hookedLabels.Add(label);
                if (isWriteChannel) _writeHooked = true;
            }
            catch (Exception e)
            {
                string detail = e.GetType().Name + ": " + e.Message;
                _unhookable.Add(label + "（" + detail + "）");
                _log.LogWarning("[OI][veins] postfix 挂载失败 " + label + "：" + detail
                                + (isWriteChannel
                                    ? "　⇒ **写入通道没挂上，本次启动无法注入**"
                                    : "　⇒ 只是少一个报告点，写入不受影响"));
            }
        }

        private static readonly List<IDisposable> _subs = new List<IDisposable>();

        















        private static void LogHookStatus()
        {
            if (_log == null) return;
            try
            {
                var sb = new StringBuilder();
                sb.Append("[OI][veins] 钩子状态：写入通道=").Append(_writeHooked ? "GetJson✔" : "GetJson✘");
                sb.Append("（上一版用的是 LoadEntityFile，实测**静默丢弃**，本版已弃用）");
                sb.Append("；数据就绪报告=已挂[").Append(string.Join(",", _hookedLabels.ToArray())).Append(']');
                if (_unhookable.Count > 0)
                    sb.Append("；挂不上[").Append(string.Join(" | ", _unhookable.ToArray())).Append(']');
                sb.Append("　← 旧日志里的 hooks=2/3 少的就是 AddEntities：")
                  .Append("本 build 下 Harmony 挂不上它（Il2CppInterop 泛型限制，见安装前那条 Il2CppInterop 警告），")
                  .Append("而本版**不再需要**它：写入由装载器自己的 GetJson 调用触发。");
                _log.LogInfo(sb.ToString());
            }
            catch { }
        }

        
        
        

        





















        internal static void PostfixGetJson(Suzerain.PatchBus.PatchContext ctx)
        {
            if (_log == null || ctx == null) return;
            if (_merging) return;

            string name = ArgStr(ctx, 0);
            if (string.IsNullOrEmpty(name)) return;

            _getJsonCalls++;
            _asked.Add(name);

            List<Payload> list;
            lock (Gate)
            {
                if (!ByTable.TryGetValue(name, out list)) list = null;
            }
            if (list == null) return;      

            string baseJson = null;
            try { baseJson = ctx.Result as string; } catch { }

            string cur = MergeTable(name, baseJson);

            if (cur != null && !ReferenceEquals(cur, baseJson))
            {
                try { ctx.Result = cur; }       
                catch (Exception e)
                {
                    _log.LogError("[OI][veins][" + name + "] ✘ 写回 ctx.Result 失败：" + e.GetType().Name);
                }
            }

            MaybeLogAllServed();
        }

        





        internal static string MergeTable(string table, string baseJson)
        {
            if (_log == null || string.IsNullOrEmpty(table)) return baseJson;

            List<Payload> list;
            lock (Gate)
            {
                if (!ByTable.TryGetValue(table, out list)) list = null;
            }
            if (list == null) return baseJson;      

            var arr = list.ToArray();               
            string cur = baseJson;
            _merging = true;
            try
            {
                for (int i = 0; i < arr.Length; i++) cur = MergeOne(arr[i], cur);
            }
            catch (Exception e)
            {
                _log.LogError("[OI][veins][" + table + "] ✘ 合并异常（原文原样放行）："
                              + e.GetType().Name + ": " + e.Message);
                Suzerain.DiagKit.Diag.Fail("veins:" + table, e.GetType().Name);
                return baseJson;
            }
            finally { _merging = false; }
            return cur;
        }

        
        private static string MergeOne(Payload p, string cur)
        {
            string tag = "[OI][veins][" + p.Table + "]";
            p.ServedCount++;

            try
            {
                if (string.IsNullOrEmpty(cur))
                {
                    p.LastWhy = "GetJson 返回空";
                    _log.LogError(tag + " ✘ GetJson(\"" + p.Table + "\") 返回空 ⇒ 没有原文可合并。"
                                  + "两种可能：① 表名与 bundle 里的 TextAsset 名不一致；"
                                  + "② 已被 DropConsumedJson 清掉（【实测】VeinsDatabaseManager 确有 "
                                  + "DropConsumedJson() + consumedJsonFileNames 这对成员）。"
                                  + "owner=" + p.Owner + "　⇒ 该载荷**没有**交出去（用户可见后果：内容不出现）");
                    Suzerain.DiagKit.Diag.Fail("veins:" + p.Table, "GetJson 返回空");
                    return cur;
                }

                
                
                
                
                if (p.Gate != null)
                {
                    bool blocked = false;
                    try { blocked = p.Gate(); }
                    catch (Exception ge)
                    {
                        
                        _log.LogWarning(tag + " ⚠ 闸门求值异常（按放行处理）owner=" + p.Owner
                                        + "：" + ge.GetType().Name + ": " + ge.Message);
                    }
                    if (blocked)
                    {
                        p.GateSkipCount++;
                        p.LastWhy = "闸门阻断（本轮不注入）";
                        
                        if (p.GateSkipCount == 1)
                            _log.LogInfo(tag + " 闸门阻断 ⇒ 本表本轮不注入（原文原样放行）owner=" + p.Owner);
                        return cur;
                    }
                }

                
                
                
                
                
                
                
                
                
                
                
                
                
                if (!string.IsNullOrEmpty(p.Marker)
                    && cur.IndexOf(p.Marker, StringComparison.Ordinal) >= 0)
                {
                    p.AlreadyCount++;
                    p.LastWhy = "原文已含 marker（幂等跳过）";
                    _log.LogInfo(tag + " 原文已含 marker ⇒ 跳过合并（幂等）owner=" + p.Owner);
                    FireApplied(p);           
                    return cur;
                }

                
                
                
                
                if (p.GateWithJson != null)
                {
                    bool blocked2 = false;
                    try { blocked2 = p.GateWithJson(cur); }
                    catch (Exception ge2)
                    {
                        _log.LogWarning(tag + " ⚠ 带原文的闸门求值异常（按放行处理）owner=" + p.Owner
                                        + "：" + ge2.GetType().Name + ": " + ge2.Message);
                    }
                    if (blocked2)
                    {
                        p.GateJsonSkipCount++;
                        p.LastWhy = "带原文的闸门阻断（本轮不注入）";
                        if (p.GateJsonSkipCount == 1)
                            _log.LogInfo(tag + " 带原文的闸门阻断 ⇒ 本表本轮不注入（原文原样放行）owner=" + p.Owner);
                        return cur;
                    }
                }

                string entries;
                try { entries = p.BuildEntries(); }
                catch (Exception e)
                {
                    p.LastWhy = "构造器异常 " + e.GetType().Name;
                    _log.LogError(tag + " ✘ 载荷构造器异常 ⇒ 该载荷没交出去："
                                  + e.GetType().Name + ": " + e.Message + "（owner=" + p.Owner + "）");
                    Suzerain.DiagKit.Diag.Fail("veins:" + p.Table, "builder " + e.GetType().Name);
                    return cur;
                }
                
                
                
                
                
                
                if (entries == null)
                {
                    p.LastWhy = "构造器声明本轮无载荷（null）";
                    _log.LogInfo(tag + " 构造器声明本轮无载荷（null）⇒ 跳过（有意，不算失败）owner=" + p.Owner);
                    return cur;
                }
                if (entries.Length == 0)
                {
                    p.LastWhy = "构造器返回空串";
                    _log.LogWarning(tag + " 载荷构造器返回空串 ⇒ 跳过（owner=" + p.Owner + "）");
                    return cur;
                }

                var r = ItemsMerge.Append(cur, entries);
                if (!r.Ok)
                {
                    p.LastWhy = "合并失败: " + r.Why;
                    _log.LogError(tag + " ✘ 合并失败（" + r.Why + "）⇒ 原文原样放行。前 80 字："
                                  + Head(cur, 80));
                    Suzerain.DiagKit.Diag.Fail("veins:" + p.Table, "merge: " + r.Why);
                    return cur;
                }

                
                bool markerInResult = string.IsNullOrEmpty(p.Marker)
                                      || r.Merged.IndexOf(p.Marker, StringComparison.Ordinal) >= 0;

                p.MergedCount++;
                p.LastItemsBefore = r.ItemsBefore;
                p.LastItemsAfter = r.ItemsAfter;
                p.LastMarkerInResult = markerInResult;
                p.LastOriginalPreserved = r.OriginalPreserved;
                p.LastWhy = markerInResult ? null : "返回值里找不到 marker";

                if (markerInResult && r.OriginalPreserved)
                {
                    _log.LogInfo(tag + " ✔ GetJson 已返回**合并后**文本 owner=" + p.Owner
                                 + " items=" + r.ItemsBefore + "->" + r.ItemsAfter
                                 + " chars=" + cur.Length + "->" + r.Merged.Length
                                 + " markerInResult=True originalPreserved=True"
                                 + (r.Normalized ? "（载荷契约归一：剥了一层外层方括号）" : "")
                                 + "　← 至此只证明「交给装载器的文本里有我们的条目」；"
                                 + "实体是否真被建立**只能真机看面板**");
                }
                else if (markerInResult)
                {
                    _log.LogWarning(tag + " ⚠ 已返回合并文本，但原文逐字保留校验未全过"
                                   + "（prefix=" + r.PrefixPreserved + " suffix=" + r.SuffixPreserved
                                   + "）⇒ 请把这条日志连同 items 数一起上报");
                    Suzerain.DiagKit.Diag.Fail("veins:" + p.Table, "preserve check failed");
                }
                else
                {
                    _log.LogError(tag + " ✘ 返回的合并文本里**找不到 marker**（"
                                  + (string.IsNullOrEmpty(p.Marker) ? "<marker 为空>" : p.Marker)
                                  + "）⇒ 载荷构造器产出的条目里没有这个 id，"
                                  + "或 Register 传的 marker 与条目对不上。owner=" + p.Owner);
                    Suzerain.DiagKit.Diag.Fail("veins:" + p.Table, "marker missing in merged");
                }

                if (markerInResult) FireApplied(p);   
                return r.Merged;
            }
            catch (Exception e)
            {
                p.LastWhy = e.GetType().Name;
                _log.LogError(tag + " ✘ 合并异常（原文原样放行）：" + e.GetType().Name + ": " + e.Message);
                Suzerain.DiagKit.Diag.Fail("veins:" + p.Table, e.GetType().Name);
                return cur;
            }
        }

        
        
        

        




        private static void FireApplied(Payload p)
        {
            if (p == null || p.OnApplied == null) return;
            try { p.OnApplied(); }
            catch (Exception e)
            {
                if (_log != null)
                    _log.LogWarning("[OI][veins][" + p.Table + "] OnApplied 回调异常（已吞，不影响合并）："
                                    + e.GetType().Name + ": " + e.Message);
            }
        }

        








        internal static Action AfterDataReady;

        











        internal static void AddAfterDataReady(Action cb)
        {
            if (cb == null) return;
            var prev = AfterDataReady;
            
            
            
            
            
            
            
            
            if (prev != null)
            {
                var chain = prev.GetInvocationList();
                for (int i = 0; i < chain.Length; i++)
                {
                    var d = chain[i] as Action;
                    if (d != null && d.Equals(cb)) return;
                }
            }
            AfterDataReady = prev == null ? cb : (Action)Delegate.Combine(prev, cb);
        }

        







        internal static bool TryGetPayloadStats(string table, out int itemsBefore, out int itemsAfter,
                                                out int merged, out int already, out int gateSkips)
        {
            itemsBefore = itemsAfter = -1;
            merged = already = gateSkips = 0;
            if (string.IsNullOrEmpty(table)) return false;
            lock (Gate)
            {
                List<Payload> list;
                if (!ByTable.TryGetValue(table, out list) || list == null || list.Count == 0) return false;
                
                for (int i = 0; i < list.Count; i++)
                {
                    var p = list[i];
                    merged += p.MergedCount;
                    already += p.AlreadyCount;
                    gateSkips += p.GateSkipCount + p.GateJsonSkipCount;
                    if (p.LastItemsBefore >= 0) itemsBefore = p.LastItemsBefore;
                    if (p.LastItemsAfter >= 0) itemsAfter = p.LastItemsAfter;
                }
                return true;
            }
        }

        private static void OnDataReady(string why)
        {
            if (_log == null) return;
            _dataReadyRuns++;
            RefreshLoadedFlag();
            LogStatus(why + "（final）", final: true);
            
            var cb = AfterDataReady;
            if (cb == null) return;
            try { cb(); }
            catch (Exception e)
            {
                if (_log != null)
                    _log.LogWarning("[OI][veins] AfterDataReady 回调异常（已吞）："
                                    + e.GetType().Name + ": " + e.Message);
            }
        }

        private static void RefreshLoadedFlag()
        {
            try
            {
                if (_isLoaded == null) return;
                var v = _isLoaded.GetValue(null);
                if (v is bool b && b) _everLoadedTrue = true;
            }
            catch { }
        }

        
        private static void MaybeLogAllServed()
        {
            if (_allServedLogged || _log == null) return;
            int total, served;
            lock (Gate)
            {
                total = Payloads.Count;
                if (total == 0) return;
                served = 0;
                for (int i = 0; i < Payloads.Count; i++)
                    if (Payloads[i].MergedCount > 0 || Payloads[i].AlreadyCount > 0
                        || Payloads[i].GateSkipCount > 0
                        || Payloads[i].GateJsonSkipCount > 0) served++;   
            }
            if (served < total) return;
            _allServedLogged = true;
            _log.LogInfo("[OI][veins] ✔ 全部载荷已交付（GetJson 通道）：" + served + "/" + total
                         + "；getJsonCalls=" + _getJsonCalls
                         + "　← 判据到此为止是本进程内的字符串级证据"
                         + "（含闸门跳过：那类表是**有意不注**，不是失败，见汇总里的 GATED）");
            LogStatus("all-served", final: false);
        }

        




















        internal static void LogStatus(string when, bool final = false)
        {
            if (_log == null) return;
            try
            {
                int ok = 0, already = 0, fail = 0, notAsked = 0, pending = 0, gated = 0;
                
                
                
                
                
                
                
                
                
                int markerSkip = 0;
                var sb = new StringBuilder();
                lock (Gate)
                {
                    for (int i = 0; i < Payloads.Count; i++)
                    {
                        var p = Payloads[i];
                        markerSkip += p.AlreadyCount;
                        if (i > 0) sb.Append(' ');
                        string st;
                        if (p.MergedCount > 0) { st = "OK"; ok++; }
                        else if (p.AlreadyCount > 0) { st = "ALREADY"; already++; }
                        else if (p.GateSkipCount > 0 || p.GateJsonSkipCount > 0) { st = "GATED"; gated++; }   
                        else if (p.ServedCount > 0) { st = "FAIL"; fail++; }
                        else if (final) { st = "NOTASKED"; notAsked++; }
                        else { st = "PENDING"; pending++; }
                        sb.Append(p.Table).Append('=').Append(st);
                    }
                }
                string line = "[OI][veins] 汇总(" + when + ")：OK=" + ok
                              + " ALREADY=" + already + "(marker跳过=" + markerSkip + ")"
                              + " GATED=" + gated
                              + " FAIL=" + fail + " NOTASKED=" + notAsked + " PENDING=" + pending
                              + " getJson=" + _getJsonCalls + " runs=" + _dataReadyRuns
                              + " everLoaded=" + _everLoadedTrue
                              + " hooks=" + _hookedLabels.Count + "/" + (_hookedLabels.Count + _unhookable.Count)
                              + " writeHook=" + _writeHooked
                              + " | " + sb;
                if (fail > 0 || notAsked > 0 || !_writeHooked)
                    _log.LogWarning(line + "　← 具体原因见下面的逐表原因行");
                else
                    _log.LogInfo(line);

                
                lock (Gate)
                {
                    for (int i = 0; i < Payloads.Count; i++)
                    {
                        var p = Payloads[i];
                        if (p.MergedCount > 0 || p.AlreadyCount > 0) continue;
                        if (p.GateSkipCount > 0 || p.GateJsonSkipCount > 0) continue;     
                        if (p.ServedCount > 0)
                            _log.LogError("[OI][veins][" + p.Table + "] ✘ 未交付："
                                          + (p.LastWhy ?? "（无原因记录）")
                                          + " served=" + p.ServedCount + " owner=" + p.Owner);
                        else if (final)
                            _log.LogError("[OI][veins][" + p.Table + "] ✘ 未交付：装载器**截至此刻**从未对这张表调用 GetJson"
                                          + "（getJsonCalls=" + _getJsonCalls + "，见下面的『装载器索取过的表』）"
                                          + " ⇒ GetJson 通道拿不到它，owner=" + p.Owner
                                          + "；这类表只能靠真机确认装载器是否根本不问它");
                    }
                }

                
                if (final)
                {
                    string[] asked;
                    lock (Gate) { asked = new string[_asked.Count]; _asked.CopyTo(asked); }
                    Array.Sort(asked, StringComparer.Ordinal);
                    _log.LogInfo("[OI][veins] 装载器索取过的表（" + asked.Length + "）："
                                 + string.Join(", ", asked));
                }
            }
            catch { }
        }

        
        private static string ArgStr(Suzerain.PatchBus.PatchContext ctx, int i)
        {
            try
            {
                var a = ctx == null ? null : ctx.Args;
                return a != null && i >= 0 && i < a.Length ? a[i] as string : null;
            }
            catch { return null; }
        }

        
        
        

        private static void ApplyOverrideDirectory()
        {
            try
            {
                if (string.IsNullOrEmpty(OverrideDirectory)) return;
                if (_tryOverrideDir == null) return;
                var r = _tryOverrideDir.Invoke(null, new object[] { OverrideDirectory });
                bool ok = r is bool b && b;
                _log.LogInfo("[OI][veins][A] TryUseOverrideDirectory(\"" + OverrideDirectory + "\") => " + ok
                             + (ok ? "（游戏改用该目录的 93 张同名 JSON）" : "（游戏拒绝了该目录 ⇒ 退回主通道）"));
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][veins][A] TryUseOverrideDirectory 调用异常：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        





        internal static string AppendToItems(string json, string entries, out string why)
        {
            var r = ItemsMerge.Append(json, entries);
            why = r.Why;
            return r.Ok ? r.Merged : null;
        }

        private static string Head(string s, int n)
        {
            if (string.IsNullOrEmpty(s)) return "（空）";
            return s.Length <= n ? s : s.Substring(0, n) + "…";
        }

        private static string SafeAsm(Type t)
        {
            if (t == null) return null;
            try { return t.Assembly.GetName().Name; } catch { return "?"; }
        }

        
        
        

        




























        internal static string TableNameFor(string legacyProperty)
        {
            if (string.IsNullOrEmpty(legacyProperty)) return null;
            switch (legacyProperty)
            {
                case "NewsDataJson": return "NewsData";
                case "CodexEntriesDataJson": return "CodexEntryData";
                case "JournalEntriesDataJson": return "JournalEntryData";   
                case "SituationsDataJson": return "SituationData";
                case "PoliciesDataJson": return "PolicyData";
                case "DecisionsDataJson": return "DecisionData";
                case "ConditionalInstructionDataJson": return "ConditionalInstructionData";
                case "OneTimeDecreesPanelDataJson": return "OneTimeDecreesPanelData";
                case "ReusableDecreesPanelDataJson": return "ReusableDecreesPanelData";
                case "DecreesDataJson": return "DecreeData";
                case "DecreeApprovalDataJson": return "DecreeApprovalData";                        
                case "DecreeApprovalCharacterDataJson": return "DecreeApprovalCharacterData";
                case "PagedDecisionPanelsDataJson": return "PagedDecisionPanelData";
                case "CarouselChoicePageDataJson": return "CarouselChoicePageData";
                case "CarouselChoiceOptionDataJson": return "CarouselChoiceOptionData";            
                case "NewsCategoryDataJson": return "NewsCategoryData";                            
                case "HUDStatDataJson": return "HUDStatData";                                      
                case "HUDPeriodicStatModifierDataJson": return "HUDPeriodicStatModifierData";      
                default: return null;
            }
        }

        




        internal static string StoryPackFragment(string pack)
        {
            if (string.IsNullOrEmpty(pack)) pack = "StoryPack_Main";
            var legacy = _asm0 == null ? null : Reflect.FindType(_asm0, "AppBundleProperties");
            if (legacy != null)
                return ",\"AppBundleProperties\":{\"StoryPacks\":[\"" + pack + "\"]}";
            return ",\"StoryPacks\":[\"" + pack + "\"]";
        }

        
        internal static void ReportAnchorMissing(string owner, string legacyProperty, string legacyMethod)
        {
            string table = TableNameFor(legacyProperty);
            if (_log != null)
            {
                _log.LogError("[OI][veins][" + owner + "] ✘ 4.0.0 锚点缺失："
                              + (legacyMethod ?? "EntityDataManager.LoadDataFromTextAssets")
                              + " + EntityTextAssets." + legacyProperty
                              + " ⇒ 该注入器**在 4.0.0 上不会生效**。"
                              + "新挂点 = GetJson(\"" + (table ?? "?") + "\") postfix（写入通道）");
            }
            Suzerain.DiagKit.Diag.Missing("veins." + owner, "anchor gone (4.0.0): " + legacyProperty);
        }

        private static Assembly _asm0;

        
        internal static void SetAssembly(Assembly asm) { _asm0 = asm; }

        
        internal static string Describe()
        {
            var sb = new StringBuilder();
            sb.Append("writeHook=").Append(_writeHooked)
              .Append(" hooks=").Append(_hookedLabels.Count).Append('/')
              .Append(_hookedLabels.Count + _unhookable.Count)
              .Append(" getJsonCalls=").Append(_getJsonCalls).Append(" [");
            lock (Gate)
            {
                for (int i = 0; i < Payloads.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    var p = Payloads[i];
                    sb.Append(p.Table).Append(p.MergedCount > 0 ? "=OK"
                        : (p.AlreadyCount > 0 ? "=ALREADY"
                            : ((p.GateSkipCount > 0 || p.GateJsonSkipCount > 0) ? "=GATED"
                                : (p.ServedCount > 0 ? "=FAIL" : "=pending"))));
                }
            }
            sb.Append(']');
            return sb.ToString();
        }
    }
}
