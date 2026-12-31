


































using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    
    internal static class T1HandlerDiag
    {
        
        internal const string Owner = "Oikonomia.T1Diag";

        
        internal const int Prio = 550;

        private static readonly List<PatchSubscription> Subs = new List<PatchSubscription>();
        private static readonly HashSet<string> Seen = new HashSet<string>(StringComparer.Ordinal);
        private static ManualLogSource _log;
        private static bool _installed;

        
        internal static bool Installed { get { return _installed; } }

        
        internal static int InstalledCount { get { return Subs.Count; } }

        




        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log)
        {
            try
            {
                _log = log;
                if (_installed)
                {
                    Emit("[OI][t1diag][install] ⚠ 已安装过 ⇒ 跳过重复安装（幂等闸）");
                    return;
                }

                int ok = 0;
                for (int i = 0; i < T14.HandlerTypeNames.Length; i++)
                {
                    string tn = T14.HandlerTypeNames[i];
                    try
                    {
                        Type t = Reflect.FindType(asm, tn);
                        if (t == null)
                        {
                            EmitWarning("[OI][t1diag][install] ✘ " + tn + "：类型解析不到 ⇒ 这个类不会有诊断行");
                            continue;
                        }
                        if (!string.Equals(t.Name, tn, StringComparison.Ordinal))
                        {
                            EmitWarning("[OI][t1diag][install] ✘ " + tn + "：解析到的是 " + t.Name + " ⇒ 跳过（不猜）");
                            continue;
                        }

                        MethodInfo m = FindMenuMethod(t);
                        if (m == null)
                        {
                            EmitWarning("[OI][t1diag][install] ✘ " + tn
                                        + ".OnConversationResponseMenu(List<Choice>) 找不到（arity=1、实参泛型实参名=Choice）"
                                        + " ⇒ 这个类不会有诊断行");
                            continue;
                        }

                        Subs.Add(PatchBus.SubscribePrefixReadOnly(harmony, Owner + "." + tn, m,
                                                                 PatchScope.Any, Prio, MakeCallback(tn)));
                        ok++;
                        Emit("[OI][t1diag][install] ✔ " + tn + ".OnConversationResponseMenu(" + DescribeParams(m)
                             + ") p" + Prio + "（只读）");
                    }
                    catch (Exception e)
                    {
                        EmitWarning("[OI][t1diag][install] ✘ " + tn + " 订阅失败：" + e.GetType().Name + ": " + e.Message);
                    }
                }

                _installed = Subs.Count > 0;
                Emit("[OI][t1diag][install] 面 " + ok + "/" + T14.HandlerTypeNames.Length + " 成功"
                     + "｜判据（人类一分钟）：进任意对话选项屏 ⇒ 应出现一行 `[OI][t1diag] handler=<哪个类>`；"
                     + "进 T1 决策屏 ⇒ 同一行应带 `T1白名单=是`。"
                     + "｜未挂 IConversationHandler（接口代理，刻意不订阅）"
                     + "｜优先级 p" + Prio + "（升序派发：早于 T1 的 p600）");
            }
            catch (Exception e)
            {
                try
                {
                    if (_log != null)
                        _log.LogWarning("[OI][t1diag][install] ✘ 安装异常（已吞，不影响游戏）："
                                        + e.GetType().Name + ": " + e.Message);
                }
                catch { }
            }
        }

        
        internal static void Uninstall()
        {
            for (int i = 0; i < Subs.Count; i++) { try { Subs[i].Dispose(); } catch { } }
            Subs.Clear();
            _installed = false;
        }

        
        internal static void ResetSeen()
        {
            lock (Seen) { Seen.Clear(); }
        }

        
        
        

        private static Action<PatchContext> MakeCallback(string handlerType)
        {
            return ctx =>
            {
                try { OnFirstSeen(handlerType, ctx); }
                catch (Exception e)
                {
                    
                    try
                    {
                        if (_log != null)
                            _log.LogWarning("[OI][t1diag] 诊断异常（已吞，游戏不受影响）：handler=" + (handlerType ?? "?")
                                            + "｜" + e.GetType().Name + ": " + e.Message);
                    }
                    catch { }
                }
            };
        }

        private static void OnFirstSeen(string handlerType, PatchContext ctx)
        {
            string key = handlerType ?? "?";
            
            
            
            bool first;
            lock (Seen)
            {
                first = !Seen.Contains(key);
                if (first) Seen.Add(key);
            }

            string instType = "?";
            try { instType = (ctx == null || ctx.Instance == null) ? "null" : ctx.Instance.GetType().Name; } catch { }

            string nText = "?";
            string idsText = "(读不到)";
            string whitelist = "?";
            try
            {
                object responses = (ctx != null && ctx.Args != null && ctx.Args.Length >= 1) ? ctx.Args[0] : null;
                if (responses == null) nText = "null";
                else
                {
                    int n = Reflect.Count(responses);
                    if (n < 0) nText = "?";
                    else
                    {
                        nText = n.ToString();
                        var ids = new string[n];
                        for (int i = 0; i < n; i++)
                        {
                            object item = T1Both4.ItemAt(responses, i);
                            ids[i] = Reflect.Str(Reflect.Prop(item, "NodeId"));
                        }
                        idsText = T14.FmtIds(ids);
                        
                        whitelist = T14.QuickWhitelist(ids) ? "是" : "否";
                    }
                }
            }
            catch (Exception e) { idsText = "(读异常 " + e.GetType().Name + ")"; }

            
            bool isT1Screen = string.Equals(whitelist, "是", StringComparison.Ordinal);
            if (!first && !isT1Screen) return;

            try
            {
                if (_log != null)
                    _log.LogInfo("[OI][t1diag] handler=" + key
                                 + (first ? "（本进程首次命中）" : "（白名单命中·每次都打）")
                                 + "｜inst=" + instType
                                 + "｜n=" + nText
                                 + "｜ids=" + idsText
                                 + "｜T1白名单=" + whitelist);
            }
            catch { }
        }

        
        
        

        
        private static MethodInfo FindMenuMethod(Type t)
        {
            MethodInfo[] ms = Reflect.FindMethods(t, "OnConversationResponseMenu");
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
                return ms[i];
            }
            return null;
        }

        private static string DescribeParams(MethodInfo m)
        {
            if (m == null) return "?";
            ParameterInfo[] ps;
            try { ps = m.GetParameters(); } catch { return "?"; }
            var parts = new string[ps.Length];
            for (int i = 0; i < ps.Length; i++) parts[i] = ps[i].ParameterType.Name;
            return string.Join(", ", parts);
        }

        private static void Emit(string line)
        {
            try { if (_log != null) _log.LogInfo(line); } catch { }
        }

        private static void EmitWarning(string line)
        {
            try { if (_log != null) _log.LogWarning(line); } catch { }
        }
    }
}
