










































using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    
    internal static class CompanyFix400
    {
        internal const string Owner = "Oikonomia.CompanyFix400";
        
        internal const int Prio = 1000;

        private static ManualLogSource _log;
        private static Func<bool> _companyOn;

        
        private static Type _tEval;       
        private static Type _tHelper;     
        private static Type _tRunner;     
        private static Type _tManager;    
        private static MethodInfo _mEval;   
        private static MethodInfo _mIsTrue; 
        private static readonly List<MethodInfo> _mMenus = new List<MethodInfo>();
        private static readonly List<string> _menuTypeNames = new List<string>();
        private static string _resolveWhy;

        private static readonly List<PatchSubscription> _subs = new List<PatchSubscription>();
        private static bool _installed;

        
        private static string _attrH3;
        private static string _attrL1;
        
        private static string _stamp;
        private static bool _prevSsc, _prevTaurus, _prevUnderhall, _prevKnown;

        
        private static long _calls, _relevant, _answered, _gateUnknown, _singleLine, _policyPass, _switchOff;
        private static long _attrRecorded, _attrNoRising;
        private static long _reentry;
        private static readonly HashSet<string> _noteSeen = new HashSet<string>(StringComparer.Ordinal);
        private static int _tickSeq;

        
        
        
        
        private static readonly string[] AttrVars = new string[]
        {
            "BaseGame.OI_CompanyAttr_H3_SSC",
            "BaseGame.OI_CompanyAttr_H3_Taurus",
            "BaseGame.OI_CompanyAttr_H3_Underhall",
            "BaseGame.OI_CompanyAttr_L1_SSC",
            "BaseGame.OI_CompanyAttr_L1_Taurus",
            "BaseGame.OI_CompanyAttr_L1_Underhall",
        };
        private static bool _seedDone;
        private static long _attrSeeded;

        internal static bool Installed { get { return _installed; } }
        internal static string ResolveWhy { get { return _resolveWhy; } }

        
        internal static string TargetSummary
        {
            get
            {
                return "EvalBool=" + (_mEval != null ? "✓" : "✘")
                       + " IsTrue=" + (_mIsTrue != null ? "✓" : "✘")
                       + " menus=" + _mMenus.Count + "/" + T14.HandlerTypeNames.Length;
            }
        }

        
        internal static string AttributionText
        {
            get { return "H-3=" + (_attrH3 ?? "-") + " L-1=" + (_attrL1 ?? "-"); }
        }

        
        internal static void ClearAttribution()
        {
            _attrH3 = null; _attrL1 = null; _stamp = null;
            _prevKnown = false; _prevSsc = _prevTaurus = _prevUnderhall = false;
            _seedDone = false;   
        }

        
        
        

        




        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, Func<bool> companyOn)
        {
            _log = log;
            _companyOn = companyOn ?? (() => false);

            if (!Resolve(harmony, asm, true))
            {
                if (_log != null)
                    _log.LogWarning("[OI][company400][install] ✘ 4.0.0 读口面解析不全：" + (_resolveWhy ?? "原因未知")
                                    + " ⇒ **本层一个钩子都不挂**（3.x 的 Lua.IsTrue 钩子在 4.0.0 也挂不上 ⇒ 按项目自答在 4.0.0 上不可用）");
                return;
            }

            if (!SafeOn())
            {
                if (_log != null)
                    _log.LogInfo("[OI][company400][install] ○ 4.0.0 读口**已就绪但未启用**：[Company] Enabled=false"
                                 + " ⇒ 一个钩子都不挂（置 true 即启用）｜可挂面=" + TargetSummary);
                return;
            }

            if (_subs.Count > 0)
            {
                if (_log != null) _log.LogWarning("[OI][company400][install] ⚠ 已订阅过 ⇒ 跳过重复安装（幂等闸）");
                return;
            }

            
            
            try { for (int i = 0; i < AttrVars.Length; i++) ArticyVars.DeclareBool(AttrVars[i]); } catch { }

            int ok = 0;
            var failed = new List<string>();

            try
            {
                _subs.Add(PatchBus.SubscribeControlPrefix(harmony, Owner + ".EvalBool", _mEval,
                    PatchScope.Any, Prio, OnRead)); ok++;
            }
            catch (Exception e) { failed.Add("LuaEngine.EvalBool：" + e.GetType().Name + ": " + e.Message); }

            try
            {
                _subs.Add(PatchBus.SubscribeControlPrefix(harmony, Owner + ".IsTrue", _mIsTrue,
                    PatchScope.Any, Prio, OnRead)); ok++;
            }
            catch (Exception e) { failed.Add("VeinsLuaHelper.IsTrue：" + e.GetType().Name + ": " + e.Message); }

            
            for (int i = 0; i < _mMenus.Count; i++)
            {
                try
                {
                    _subs.Add(PatchBus.SubscribePrefixReadOnly(harmony, Owner + ".menu." + _menuTypeNames[i],
                        _mMenus[i], PatchScope.Any, 600, OnMenu)); ok++;
                }
                catch (Exception e) { failed.Add(_menuTypeNames[i] + ".OnConversationResponseMenu：" + e.GetType().Name); }
            }

            _installed = ok > 0;
            if (_log != null)
            {
                if (!_installed)
                    _log.LogError("[OI][company400][install] ✘ 一个钩子都没订上：" + string.Join("｜", failed.ToArray())
                                  + " ⇒ **按项目自答在 4.0.0 上不可用**（其余功能不受影响）");
                else
                    _log.LogInfo("[OI][company400][install] ✔ 4.0.0 读口已挂（" + ok + " 条）：" + TargetSummary
                                 + "｜写回面 = ctx.Result + Skip（=3.x 的 return false 短路）｜不改任何游戏变量"
                                 + (failed.Count > 0 ? "｜⚠ 订不上的：" + string.Join("｜", failed.ToArray()) : ""));
            }
        }

        internal static void Uninstall()
        {
            for (int i = _subs.Count - 1; i >= 0; i--) { try { _subs[i].Dispose(); } catch { } }
            _subs.Clear();
            _installed = false;
        }

        
        private static bool Resolve(Harmony harmony, Assembly asm, bool verbose)
        {
            var miss = new List<string>();

            _tEval = Reflect.FindType(asm, "LuaEngine");
            if (_tEval == null) miss.Add("LuaEngine");
            _tHelper = Reflect.FindType(asm, "VeinsLuaHelper");
            if (_tHelper == null) miss.Add("VeinsLuaHelper");
            _tRunner = Reflect.FindType(asm, "FlowRunner");
            if (_tRunner == null) miss.Add("FlowRunner");
            _tManager = Reflect.FindType(asm, "VeinsRuntimeManager");
            if (_tManager == null) miss.Add("VeinsRuntimeManager");

            _mEval = FindStringBool(_tEval, "EvalBool");
            if (_mEval == null && _tEval != null) miss.Add("LuaEngine.EvalBool(String)→bool");
            _mIsTrue = FindStringBool(_tHelper, "IsTrue");
            if (_mIsTrue == null && _tHelper != null) miss.Add("VeinsLuaHelper.IsTrue(String)→bool");

            _mMenus.Clear();
            _menuTypeNames.Clear();
            for (int hi = 0; hi < T14.HandlerTypeNames.Length; hi++)
            {
                string tn = T14.HandlerTypeNames[hi];
                var tH = Reflect.FindType(asm, tn);
                if (tH == null) continue;
                MethodInfo hit = null;
                MethodInfo[] ms = Reflect.FindMethods(tH, "OnConversationResponseMenu");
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
                if (hit == null) continue;
                _mMenus.Add(hit);
                _menuTypeNames.Add(hit.DeclaringType != null ? hit.DeclaringType.Name : tn);
            }

            if (miss.Count > 0)
            {
                _resolveWhy = "缺 " + string.Join("、", miss.ToArray())
                              + (_mMenus.Count == 0 ? "｜三个 handler 的 OnConversationResponseMenu 一个都没解析到" : "");
                if (verbose && _log != null) _log.LogWarning("[OI][company400][resolve] 类型面不全：" + _resolveWhy);
                return false;
            }
            _resolveWhy = null;
            if (verbose && _log != null)
                _log.LogInfo("[OI][company400][resolve] ✔ 类型面齐了：LuaEngine.EvalBool(String)@"
                             + SafeAsm(_tEval) + "｜VeinsLuaHelper.IsTrue(String)@" + SafeAsm(_tHelper)
                             + "｜FlowRunner/VeinsRuntimeManager 可读｜菜单目标="
                             + (_menuTypeNames.Count == 0 ? "（无）" : string.Join("/", _menuTypeNames.ToArray())));
            return true;
        }

        
        private static MethodInfo FindStringBool(Type t, string name)
        {
            if (t == null) return null;
            MethodInfo[] ms;
            try { ms = t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static); }
            catch { return null; }
            for (int i = 0; i < ms.Length; i++)
            {
                if (!string.Equals(ms[i].Name, name, StringComparison.Ordinal)) continue;
                if (ms[i].ReturnType != typeof(bool)) continue;
                ParameterInfo[] ps;
                try { ps = ms[i].GetParameters(); } catch { continue; }
                if (ps.Length != 1 || ps[0].ParameterType != typeof(string)) continue;
                return ms[i];
            }
            return null;
        }

        
        
        

        


        private static void OnRead(PatchContext ctx)
        {
            try
            {
                string cond = BusStr(ctx, 0);
                bool r = false;
                if (!Pre_Read(cond, ref r)) return;
                ctx.Result = r;
                ctx.Skip = true;
            }
            catch { }
        }

        
        private static void OnMenu(PatchContext ctx)
        {
            try
            {
                if (_stamp == null) TryStampFromRunner();
            }
            catch { }
        }

        
        private static bool Pre_Read(string cond, ref bool result)
        {
            _calls++;
            if (_inTick) { _reentry++; return false; }      
            _inTick = true;
            try
            {
                Tick();

                bool relevant = IsRelevant(cond);
                if (!relevant) return false;
                _relevant++;
                if (_relevant == 1) Census("首条相关条件");

                if (!SafeOn()) { _switchOff++; return false; }

                bool hw, rw;
                bool readable = TryReadFlag(CompanyFix400Core.VarHighway, out hw) & TryReadFlag(CompanyFix400Core.VarRailway, out rw);

                bool answer; string project, want, got, why;
                CompanyFix400Verdict v = CompanyFix400Core.Decide(
                    cond, true, readable, hw, rw, _attrH3, _attrL1,
                    out answer, out project, out want, out got, out why);

                switch (v)
                {
                    case CompanyFix400Verdict.Answered:
                        _answered++;
                        if (_answered == 1 || _answered % 50 == 0) Census("接管第 " + _answered + " 次");
                        result = answer;
                        Note("answer|" + project + "|" + got + "|" + answer,
                            "[OI][company400][answer] 按项目自答 ⇒ 项目=" + project
                            + " ｜ 条件要=" + got + " ｜ 该项目选的是=" + want
                            + " ⇒ 结果=" + (answer ? "真 ✓" : "假 ✗") + " ｜ 条件=" + Short(cond));
                        return true;
                    case CompanyFix400Verdict.GateUnknown: _gateUnknown++; return false;
                    case CompanyFix400Verdict.SingleLine: _singleLine++; return false;
                    case CompanyFix400Verdict.PolicyPass: _policyPass++; return false;
                    case CompanyFix400Verdict.SwitchOff: _switchOff++; return false;
                    default: return false;
                }
            }
            catch { return false; }
            finally { _inTick = false; }
        }

        private static bool _inTick;

        


        private static void Census(string why)
        {
            try
            {
                if (_log == null) return;
                _log.LogInfo("[OI][company400][census] " + why + " ⇒ 读口调用=" + _calls + " 相关=" + _relevant
                    + " ｜ 接管=" + _answered + " 放行：开关关=" + _switchOff + " 旗读不到=" + _gateUnknown
                    + " 单线=" + _singleLine + " 判定核放行=" + _policyPass
                    + " ｜ 归属：记下=" + _attrRecorded + " 旗读不到=" + _attrNoRising
                    + " ｜ 归属现值=" + AttributionText + " ｜ 重入=" + _reentry);
            }
            catch { }
        }

        
        private static bool IsRelevant(string cond)
        {
            if (cond == null) return false;
            return cond.IndexOf("Investment_Highway", StringComparison.Ordinal) >= 0
                || cond.IndexOf("Investment_Railway", StringComparison.Ordinal) >= 0
                || cond.IndexOf("Turn02_InT_Corporation_", StringComparison.Ordinal) >= 0
                || cond.IndexOf("Journal_Turn02_Construction", StringComparison.Ordinal) >= 0;
        }

        
        
        

        
        private static string AttrVarFor(string cluster, string company)
        {
            int p = string.Equals(cluster, CompanyFix400Core.ClusterH3, StringComparison.Ordinal) ? 0
                  : string.Equals(cluster, CompanyFix400Core.ClusterL1, StringComparison.Ordinal) ? 3 : -1;
            if (p < 0) return null;
            int c = string.Equals(company, CompanyPerProjectPolicy.Ssc, StringComparison.Ordinal) ? 0
                  : string.Equals(company, CompanyPerProjectPolicy.Taurus, StringComparison.Ordinal) ? 1
                  : string.Equals(company, CompanyPerProjectPolicy.Underhall, StringComparison.Ordinal) ? 2 : -1;
            if (c < 0) return null;
            return AttrVars[p + c];
        }

        
        private static void PersistAttr(string cluster, string company)
        {
            try
            {
                string vn = AttrVarFor(cluster, company);
                if (vn == null) return;
                ArticyVars.DeclareBool(vn);
                ArticyVars.SetBoolVerified(vn, true);
            }
            catch { }
        }

        
        private static void TrySeedFromSave()
        {
            if (_seedDone) return;
            try
            {
                bool any = false;
                for (int i = 0; i < AttrVars.Length; i++)
                {
                    bool v; string how;
                    if (!ArticyVars.TryReadBool(AttrVars[i], out v, out how)) continue;
                    if (!v) continue;
                    string comp = (i % 3 == 0) ? CompanyPerProjectPolicy.Ssc
                                : (i % 3 == 1) ? CompanyPerProjectPolicy.Taurus
                                : CompanyPerProjectPolicy.Underhall;
                    if (i < 3) { _attrH3 = comp; } else { _attrL1 = comp; }
                    any = true;
                }
                if (any)
                {
                    _seedDone = true;
                    _attrSeeded++;
                    Note("seed", "[OI][company400][attr] 从存档恢复归属 ⇒ " + AttributionText
                        + "（来自 BaseGame.OI_CompanyAttr_* 6 枚 bool）");
                }
            }
            catch { }
        }

        
        private static void Tick()
        {
            TrySeedFromSave();
            if (_stamp == null && (++_tickSeq & 7) == 0) TryStampFromRunner();
            if (_stamp != null) TryConsumeRising();
        }

        



        private static void TryStampFromRunner()
        {
            try
            {
                if (_tManager == null || _tRunner == null) return;
                object runner = Reflect.Static(_tManager, "_runner");
                if (runner == null) return;

                string id1 = Reflect.Str(Reflect.Prop(runner, "_currentNodeId"));
                string id2 = Reflect.Str(Reflect.Prop(runner, "_choiceSourceNodeId"));

                string cluster = CompanyFix400Core.ClusterOfNode(id1, ParentOf);
                string src = "currentNodeId";
                if (cluster == null)
                {
                    cluster = CompanyFix400Core.ClusterOfNode(id2, ParentOf);
                    src = "choiceSourceNodeId";
                }
                if (cluster == null) return;

                string was = _stamp;
                _stamp = cluster;
                BaselineCompanyFlags();     
                if (!string.Equals(was, cluster, StringComparison.Ordinal))
                    Note("stamp|" + cluster,
                        "[OI][company400][stamp] 归属戳=" + cluster + " ｜ 来源=" + src
                        + " ｜ 节点=" + (id1 ?? "-") + "/" + (id2 ?? "-")
                        + " ｜ 此刻归属=" + AttributionText + "（只读；不改任何游戏变量）");
            }
            catch { }
        }

        
        private static string ParentOf(string nodeId)
        {
            try
            {
                if (_tManager == null || string.IsNullOrEmpty(nodeId)) return null;
                object all = Reflect.Static(_tManager, "AllNodes");
                if (all == null) return null;
                var gi = FindGetItem(all);
                if (gi == null) return null;
                object node;
                try { node = gi.Invoke(all, new object[] { nodeId }); }
                catch { return null; }
                if (!Reflect.Usable(node)) return null;
                return Reflect.Str(Reflect.Prop(node, "Parent"));
            }
            catch { return null; }
        }

        private static Dictionary<Type, MethodInfo> _getItemCache = new Dictionary<Type, MethodInfo>();

        private static MethodInfo FindGetItem(object dict)
        {
            if (dict == null) return null;
            Type t;
            try { t = dict.GetType(); } catch { return null; }
            lock (_getItemCache)
            {
                MethodInfo m;
                if (_getItemCache.TryGetValue(t, out m)) return m;
                m = null;
                try
                {
                    foreach (var mi in t.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                    {
                        if (!string.Equals(mi.Name, "get_Item", StringComparison.Ordinal)) continue;
                        var ps = mi.GetParameters();
                        if (ps.Length == 1 && ps[0].ParameterType == typeof(string)) { m = mi; break; }
                    }
                }
                catch { }
                _getItemCache[t] = m;
                return m;
            }
        }

        
        private static void TryConsumeRising()
        {
            try
            {
                bool ssc, taurus, underhall;
                bool okS = TryReadFlag(CompanyFix400Core.VarSsc, out ssc);
                bool okT = TryReadFlag(CompanyFix400Core.VarTaurus, out taurus);
                bool okU = TryReadFlag(CompanyFix400Core.VarUnderhall, out underhall);
                if (!(okS && okT && okU)) { _attrNoRising++; return; }

                if (!_prevKnown)
                {
                    _prevSsc = ssc; _prevTaurus = taurus; _prevUnderhall = underhall; _prevKnown = true;
                    return;
                }

                string rising = CompanyFix400Core.RisingCompany(_prevSsc, _prevTaurus, _prevUnderhall, ssc, taurus, underhall);
                _prevSsc = ssc; _prevTaurus = taurus; _prevUnderhall = underhall;
                if (rising == null) return;

                string why;
                if (CompanyFix400Core.TryAttribute(ref _attrH3, ref _attrL1, _stamp, rising, out why))
                {
                    _attrRecorded++;
                    PersistAttr(_stamp, rising);   
                    Note("attr|" + _stamp + "|" + rising,
                        "[OI][company400][attr] 记下归属 ⇒ " + why + "（旗的上升沿）｜此刻归属=" + AttributionText
                        + "（★ 归属存进 BaseGame.OI_CompanyAttr_* 6 枚 bool；不改原版旗）");
                    _stamp = null;          
                }
                else
                {
                    Note("attrfail|" + rising, "[OI][company400][attr] 未记 ⇒ " + why);
                }
            }
            catch { }
        }

        
        private static void BaselineCompanyFlags()
        {
            bool ssc, taurus, underhall;
            bool okS = TryReadFlag(CompanyFix400Core.VarSsc, out ssc);
            bool okT = TryReadFlag(CompanyFix400Core.VarTaurus, out taurus);
            bool okU = TryReadFlag(CompanyFix400Core.VarUnderhall, out underhall);
            if (!(okS && okT && okU)) return;
            _prevSsc = ssc; _prevTaurus = taurus; _prevUnderhall = underhall;
            _prevKnown = true;
        }

        
        
        

        
        private static bool TryReadFlag(string name, out bool value)
        {
            value = false;
            string raw, kind, how;
            ArticyVars.Presence pres;
            try
            {
                if (!ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how)) return false;
            }
            catch { return false; }
            return CompanyFix400Core.TryParseFlag(raw, out value);
        }

        private static bool SafeOn()
        {
            try { return _companyOn != null && _companyOn(); } catch { return false; }
        }

        private static string BusStr(PatchContext ctx, int i)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && i < a.Length ? a[i] as string : null; }
            catch { return null; }
        }

        
        private static void Note(string key, string line)
        {
            try
            {
                if (_log == null) return;
                if (_noteSeen.Count >= 200) return;
                if (!_noteSeen.Add(key)) return;
                _log.LogInfo(line);
            }
            catch { }
        }

        private static string Short(string s)
        {
            if (s == null) return "null";
            return s.Length <= 160 ? s : s.Substring(0, 157) + "...";
        }

        private static string SafeAsm(Type t)
        {
            try { return t == null ? "?" : (t.Assembly.GetName().Name ?? "?"); } catch { return "?"; }
        }
    }
}
