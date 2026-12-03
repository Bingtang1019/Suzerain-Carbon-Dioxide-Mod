using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using Suzerain.Shared;

namespace Oikonomia
{
    














    internal static class DecreePatches
    {
        private static ManualLogSource _log;
        private static Type _panelType;

        private static bool _inSetup;
        private static bool _mountedOnce;
        private static string _currentPanelName;

        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwner = "Oikonomia.DecreePatches";

        
        private const int BusPrio = 600;

        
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
                
                try { _log?.LogWarning("[OI][bus] Configure 失败（订阅仍继续，但可能没有 [bus] 日志）："
                    + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }

        





        internal static void DisposeBusSubs()
        {
            for (int i = _busSubs.Count - 1; i >= 0; i--)
            { try { _busSubs[i].Dispose(); } catch { } }
            _busSubs.Clear();
        }

        
        internal static object BusArg0(PatchContext ctx)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && a.Length > 0 ? a[0] : null; }
            catch { return null; }
        }

        public static void Install(Harmony harmony, Assembly asm, ManualLogSource log)
        {
            _log = log;

            _panelType = Reflect.FindType(asm, "OneTimeDecreesPanel");
            if (_panelType == null)
            {
                Suzerain.DiagKit.Diag.Fail("OneTimeDecreesPanel", "类型未找到 —— 模组功能全部禁用");
                _log.LogError("[OI] 未找到 OneTimeDecreesPanel —— 模组功能全部禁用（游戏版本可能已变化）。");
                return;
            }
            EnsureBus();

            int ok = 0, missing = 0;

            
            
            ok += Add(harmony, "Setup",
                ctx => Pre_PanelSetup(ctx.Instance, BusArg0(ctx)),
                ctx => Post_PanelSetup(ctx.Instance, BusArg0(ctx)), ref missing);
            ok += Add(harmony, "ShowDecreeList",
                ctx => Pre_ShowDecreeList(ctx.Instance),
                ctx => Post_ShowDecreeList(ctx.Instance), ref missing);
            ok += Add(harmony, "ResetPageCounter",
                ctx => Pre_ResetPageCounter(ctx.Instance),
                ctx => Post_ResetPageCounter(ctx.Instance), ref missing);

            
            ok += Add(harmony, "ShowDecreeDetails",
                ctx => Pre_EnsureTarget(ctx.Instance), null, ref missing);
            ok += Add(harmony, "OnDecreeClick",
                ctx => Pre_EnsureTarget(ctx.Instance), null, ref missing);
            
            
            
            
            ok += Add(harmony, "OnSignConfirmed",
                ctx =>
                {
                    Pre_EnsureTarget(ctx.Instance);
                    TwoDecrees.OnBeforeSign(_currentPanelName, ctx.Instance);
                    
                    TaxCredit.OnBeforeSign(_currentPanelName, ctx.Instance);
                },
                ctx => Post_OnSignConfirmed(ctx.Instance, BusArg0(ctx)), ref missing);

            _log.LogInfo("[OI] 补丁挂载完成：成功 " + ok + " 个，缺失 " + missing + " 个。");
        }

        private static int Add(Harmony harmony, string methodName,
                               Action<PatchContext> prefix, Action<PatchContext> postfix, ref int missing)
        {
            try
            {
                var target = Reflect.FindMethod(_panelType, methodName);
                if (target == null)
                {
                    missing++;
                    Suzerain.DiagKit.Diag.Missing("OneTimeDecreesPanel." + methodName);
                    _log.LogWarning("[OI] 未找到 OneTimeDecreesPanel." + methodName + " —— 跳过该补丁。");
                    return 0;
                }
                
                if (prefix != null)
                    _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, target, PatchScope.Any, BusPrio, prefix));
                if (postfix != null)
                    _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, target, PatchScope.Any, BusPrio, postfix));
                Suzerain.DiagKit.Diag.Ok("OneTimeDecreesPanel." + methodName);
                _log.LogDebug("[OI] 已挂载 OneTimeDecreesPanel." + methodName);
                return 1;
            }
            catch (Exception e)
            {
                missing++;
                Suzerain.DiagKit.Diag.Fail("OneTimeDecreesPanel." + methodName, e.Message);
                _log.LogError("[OI] 挂载 " + methodName + " 失败：" + e.Message);
                return 0;
            }
        }

        

        private static object PropsOf(object panel)
        {
            var data = Reflect.Prop(panel, "currentOneTimeDecreesPanelData");
            if (data == null) return null;
            return Reflect.Prop(data, "OneTimeDecreesPanelProperties");
        }

        private static string PanelNameOf(object data)
        {
            return Reflect.Str(Reflect.Prop(data, "NameInDatabase"));
        }

        
        private static string WriteMax(object props, int value)
        {
            if (props == null) return "面板属性对象为空";
            try
            {
                
                
                var err = Reflect.SetPropOrFieldReason(props, "MaxNumberOfEnactedDecrees", value);
                if (err != null) return err;
                int back = Reflect.ToInt(Reflect.Prop(props, "MaxNumberOfEnactedDecrees"));
                return back == value ? null : ("写入后读回=" + back);
            }
            catch (Exception e) { return "写入后回读异常：" + e.Message; }
        }

        private static void EnsureTarget(object panel)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                if (!OIConfig.ShouldApply) return;
                var props = PropsOf(panel);
                if (props == null) return;
                int now = Reflect.ToInt(Reflect.Prop(props, "MaxNumberOfEnactedDecrees"));
                if (now == OIConfig.TargetValue) return;
                var err = WriteMax(props, OIConfig.TargetValue);
                if (err != null) _log.LogWarning("[OI] 写入上限失败：" + err);
                else if (OIConfig.VerboseLog.Value) _log.LogInfo("[OI] 上限已写入：" + now + " → " + OIConfig.TargetValue);
            }
            catch { }
        }

        

        private static void ApplyUiState(object panel)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                bool modOn = OIConfig.EffectiveEnabled;
                bool hideCounter = modOn && OIConfig.EffectiveHideCounter;
                bool hideSubtitle = modOn && OIConfig.EffectiveHideSubtitle;

                
                var canvas = Reflect.Prop(panel, "pageCounterContainerCanvas");
                if (Reflect.Usable(canvas))
                {
                    bool want = !hideCounter;
                    bool now = Reflect.ToBool(Reflect.Prop(canvas, "enabled"));
                    if (now != want) Reflect.SetPropOrField(canvas, "enabled", want);
                }

                
                
                
                
                
                
                var desc = Reflect.Prop(panel, "description");
                if (Reflect.Usable(desc)
                    && _currentPanelName != OurDecrees.PanelName)   
                {
                    bool want = !hideSubtitle;
                    bool now = Reflect.ToBool(Reflect.Prop(desc, "enabled"));
                    if (now != want) Reflect.SetPropOrField(desc, "enabled", want);
                }
            }
            catch { }
        }

        

        private static void Pre_PanelSetup(object __instance, object __0)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                _inSetup = true;
                _currentPanelName = PanelNameOf(__0);

                if (!_mountedOnce)
                {
                    _mountedOnce = true;
                    OIConfig.LogValues("模组生效");
                }

                if (!OIConfig.ShouldApply) return;
                if (!OIConfig.IsPanelAffected(_currentPanelName)) return;

                
                
                
                if (OIConfig.EffectiveDynamicLimit)
                {
                    bool ok = DecreeLimit.Recompute();
                    _log.LogInfo("[OI][limit] 总统令上限" + (ok ? "计算" : "计算失败，退回静态值") + "：" + DecreeLimit.CachedDetail);
                    Bridge.SetDecreeLimit(OIConfig.TargetValue, DecreeLimit.CachedDetail);
                }

                
                
                
                
                
                var props = Reflect.Prop(__0, "OneTimeDecreesPanelProperties");
                var err = WriteMax(props, OIConfig.TargetValue);
                if (err != null) _log.LogWarning("[OI] 上限写入失败：" + err);
                else if (OIConfig.VerboseLog.Value)
                    _log.LogInfo("[OI] 面板打开：上限写为 " + OIConfig.TargetValue + "（点位将按此数量创建）");

                Bridge.WriteState("面板打开", _currentPanelName, 0);
            }
            catch (Exception e) { _log.LogWarning("[OI] Setup 前置处理异常：" + e.Message); }
        }

        private static void Post_PanelSetup(object __instance, object __0)
        {
            try
            {
                _inSetup = false;
                if (OIConfig.ShouldApply && OIConfig.IsPanelAffected(_currentPanelName))
                {
                    EnsureTarget(__instance);
                }
                ApplyUiState(__instance);
            }
            catch (Exception e) { _log.LogWarning("[OI] Setup 后置处理异常：" + e.Message); }
        }

        private static void Pre_ShowDecreeList(object __instance)
        {
            try
            {
                if (!OIConfig.ShouldApply) return;
                if (!OIConfig.IsPanelAffected(_currentPanelName)) return;
                
                EnsureTarget(__instance);
            }
            catch { }
        }

        private static void Post_ShowDecreeList(object __instance)
        {
            try { ApplyUiState(__instance); } catch { }
        }

        private static void Pre_ResetPageCounter(object __instance)
        {
            try
            {
                if (!OIConfig.ShouldApply) return;
                if (!OIConfig.IsPanelAffected(_currentPanelName)) return;
                
                EnsureTarget(__instance);
            }
            catch { }
        }

        private static void Post_ResetPageCounter(object __instance)
        {
            try
            {
                if (OIConfig.ShouldApply && OIConfig.IsPanelAffected(_currentPanelName))
                    EnsureTarget(__instance);
                ApplyUiState(__instance);
            }
            catch { }
        }

        private static void Pre_EnsureTarget(object __instance)
        {
            try
            {
                if (!OIConfig.ShouldApply) return;
                if (!OIConfig.IsPanelAffected(_currentPanelName)) return;
                EnsureTarget(__instance);
            }
            catch { }
        }

        
        private static void Post_OnSignConfirmed(object __instance, object __0)
        {
            
            
            
            try { TwoDecrees.OnSignConfirmed(_currentPanelName, __instance, __0); }
            catch { }
            
            
            try { TaxCredit.OnSignConfirmed(_currentPanelName, __instance, __0); }
            catch { }
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            
            
            
            
            
            try { EconomyPatches.RefreshHudAfterSign(_currentPanelName); }
            catch { }
            try
            {
                Bridge.WriteState("签署法令", _currentPanelName, PanelCount(__instance));
            }
            catch { }
        }

        private static int PanelCount(object panel)
        {
            try { return Reflect.ToInt(Reflect.Prop(panel, "currentEnactedDecreeCount")); } catch { return 0; }
        }
    }
}
