using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using UnityEngine;

namespace Oikonomia
{
    

















































    internal static class PagedDecisionArtHook
    {
        
        internal const string BusOwner = "Oikonomia.PagedDecisionArt.AssignPoint";

        private const string TargetTypeName = "TemplateCarouselChoiceOption";
        private const string TargetMethodName = "Setup";

        private const BindingFlags BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        





        private const int BusPrioAssignPoint = 1000;

        


        private static readonly string[] ImageNames =
            { "image", "Image", "buttonImage", "optionImage", "mainImage", "currentImage" };

        private static PatchSubscription _sub;
        private static ManualLogSource _log;
        private static bool _installed;
        private static bool _busChecked;

        
        
        private static int _fired;        
        private static int _nsMissed;     
        private static int _imgMissed;    
        private static int _served;       

        private static int _shape = -1;         
        private static bool _shapeFailLogged;
        private static string _imageMember;     
        private static int _noImageLogged;

        
        internal static Action<string> Log = delegate { };

        private static void L(string msg)
        {
            try { Log(msg); } catch { }
        }

        



        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            if (log != null) Log = delegate (string s) { try { log.LogInfo(s); } catch { } };
            if (_installed) return;
            _installed = true;
            try
            {
                if (harmony == null) { miss++; L("[OI][pdart-hook] harmony 为 null ⇒ 跳过"); return; }
                var t = Reflect.FindType(asm, TargetTypeName);
                if (t == null)
                {
                    miss++;
                    L("[OI][pdart-hook] 找不到类型 " + TargetTypeName + " ⇒ 公告配图仍只能靠加载器（已抑制时则无图）");
                    return;
                }
                var m = FindSetup(t);
                if (m == null)
                {
                    miss++;
                    L("[OI][pdart-hook] 找不到方法 " + TargetTypeName + "." + TargetMethodName);
                    return;
                }
                if (m.IsGenericMethodDefinition || m.ContainsGenericParameters)
                {
                    
                    miss++;
                    L("[OI][pdart-hook] " + TargetTypeName + "." + TargetMethodName
                        + " 竟然是泛型 ⇒ 拒绝挂载（本修法只允许非泛型赋值点）");
                    return;
                }

                _sub = PatchBus.SubscribePostfix(harmony, BusOwner, m, PatchScope.Any, BusPrioAssignPoint, Post_Setup);
                ok++;
                L("[OI][pdart-hook] 已挂 " + TargetTypeName + "." + TargetMethodName
                    + " 的 Postfix（非泛型赋值点 · 零泛型 detour · 参数=" + m.GetParameters().Length
                    + " · 不受 SuppressCustomArt 管辖）");

                
                var keys = PagedDecisionArt.RegisteredNames();
                L("[OI][pdart-hook] 命名空间 OI/PagedDecision/ ｜嵌入素材 " + keys.Count + " 张"
                  + (keys.Count == 0 ? "（★ 0 张 ⇒ 本钩子只会放行）" : "：" + string.Join(",", keys.ToArray())));

                VerifyBusTarget();
            }
            catch (Exception e)
            {
                miss++;
                L("[OI][pdart-hook] 安装失败：" + e.GetType().Name + " / " + e.Message);
            }
        }

        



        private static MethodInfo FindSetup(Type t)
        {
            try
            {
                var exact = Reflect.FindMethod(t, TargetMethodName);
                if (exact != null && !exact.IsGenericMethodDefinition) return exact;
            }
            catch { }

            try
            {
                MethodInfo best = null;
                int bestScore = -1;
                foreach (var m in t.GetMethods(BF))
                {
                    if (m == null || m.Name != TargetMethodName) continue;
                    if (m.IsGenericMethodDefinition || m.ContainsGenericParameters) continue;
                    int score = m.GetParameters().Length == 3 ? 100 : 0;
                    if (score > bestScore) { bestScore = score; best = m; }
                }
                return best;
            }
            catch (Exception e)
            {
                L("[OI][pdart-hook] 枚举方法失败（已吞）：" + e.GetType().Name);
                return null;
            }
        }

        



        private static void Post_Setup(PatchContext ctx)
        {
            try
            {
                var option = ctx == null ? null : ctx.Instance;
                if (!Reflect.Usable(option)) return;

                var path = ResolvePath(ctx);
                
                if (_fired < 8) { _fired++; L("[OI][pdart-hook] 触发#" + _fired + " path=" + (path ?? "(null)")); }
                if (string.IsNullOrEmpty(path)) return;

                string name;
                if (!PagedDecisionArt.TryParseName(path, out name))
                {
                    
                    if (_nsMissed < 3) { _nsMissed++; L("[OI][pdart-hook] 非本命名空间，跳过：" + path); }
                    return;                                   
                }

                Sprite sp;
                try { sp = PagedDecisionArt.ServeForPatch(path); }
                catch (Exception e)
                {
                    L("[OI][pdart-hook] 取图异常（已吞）：" + e.GetType().Name + " — " + e.Message);
                    return;
                }
                if (sp == null)
                {
                    
                    L("[OI][pdart-hook] 命名空间命中但无嵌入图：" + path
                      + "（把 pd_" + name + ".png 放进 assets/paged/ 或工程根即可）");
                    return;
                }

                var img = FindImage(option);
                if (img == null)
                {
                    
                    if (_imgMissed < 3) { _imgMissed++; L("[OI][pdart-hook] 命名空间命中、图已造好，但找不到 Image 组件：path=" + path); }
                    return;
                }
                if (!SetSprite(img, sp))
                {
                    L("[OI][pdart-hook] 写 sprite 失败（属性不可写？）path=" + path);
                    return;
                }

                if (_served < 5)
                {
                    _served++;
                    L("[OI][pdart-hook] 赋值点供给 " + path + " ← " + sp.name
                      + "（第 " + _served + " 次；走 Setup 后直接写 Image.sprite，未经泛型加载器）");
                }
            }
            catch (Exception e)
            {
                L("[OI][pdart-hook] Postfix 异常（已吞，图不显示）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        
        
        

        










        private static string ResolvePath(PatchContext ctx)
        {
            if (_shape >= 0)
            {
                var cached = TryShape(ctx, _shape);
                if (cached != null) return cached;
                
            }

            for (int i = 0; i < 4; i++)
            {
                var p = TryShape(ctx, i);
                if (p == null) continue;
                _shape = i;
                L("[OI][pdart-hook] ImagePath 布局 #" + i + " 命中（" + ShapeDesc(i) + "）");
                return p;
            }

            if (!_shapeFailLogged)
            {
                _shapeFailLogged = true;
                L("[OI][pdart-hook] 四种布局都没读到 ImagePath ⇒ 本次及以后都不供给（面板照常显示文字）。"
                  + " 实参个数=" + (ctx == null || ctx.Args == null ? -1 : ctx.Args.Length)
                  + "；请把 <Setup 实参> 的属性清单贴给开发。");
            }
            return null;
        }

        
        private static string TryShape(PatchContext ctx, int shape)
        {
            try
            {
                switch (shape)
                {
                    case 0:     
                        return Reflect.Prop(Reflect.Prop(Arg(ctx, 1), "CarouselChoicePageProperties"), "ImagePath") as string;
                    case 1:     
                        return Reflect.Prop(Arg(ctx, 1), "ImagePath") as string;
                    case 2:     
                        var pageData = Reflect.Prop(Instance(ctx), "currentPageData");
                        if (pageData == null) return null;
                        return Reflect.Prop(Reflect.Prop(pageData, "CarouselChoicePageProperties"), "ImagePath") as string;
                    default:    
                        return Reflect.Prop(Reflect.Prop(Arg(ctx, 0), "CarouselChoicePageProperties"), "ImagePath") as string;
                }
            }
            catch { return null; }
        }

        private static string ShapeDesc(int i)
        {
            switch (i)
            {
                case 0: return "__1.CarouselChoicePageProperties.ImagePath";
                case 1: return "__1.ImagePath";
                case 2: return "__instance.currentPageData.CarouselChoicePageProperties.ImagePath";
                default: return "__0.CarouselChoicePageProperties.ImagePath";
            }
        }

        
        private static object Arg(PatchContext ctx, int index)
        {
            try
            {
                var a = ctx == null ? null : ctx.Args;
                return a != null && index >= 0 && index < a.Length ? a[index] : null;
            }
            catch { return null; }
        }

        private static object Instance(PatchContext ctx)
        {
            try { return ctx == null ? null : ctx.Instance; } catch { return null; }
        }

        
        
        

        private static object FindImage(object option)
        {
            
            if (_imageMember != null)
            {
                var hit = Reflect.Prop(option, _imageMember);
                if (IsImageLike(hit)) return hit;
                _imageMember = null;             
            }

            
            for (int i = 0; i < ImageNames.Length; i++)
            {
                var v = Reflect.Prop(option, ImageNames[i]);
                if (!IsImageLike(v)) continue;
                _imageMember = ImageNames[i];
                L("[OI][pdart-hook] Image 成员名 = " + _imageMember + "（命中候选名表）");
                return v;
            }

            
            object only = null;
            string onlyName = null;
            int n = 0;
            try
            {
                var t = option.GetType();
                foreach (var p in t.GetProperties(BF))
                {
                    if (p == null || !p.CanRead) continue;
                    object v;
                    try { v = p.GetValue(option); } catch { continue; }
                    if (!IsImageLike(v)) continue;
                    if (++n > 1) { only = null; break; }
                    only = v; onlyName = p.Name;
                }
                if (n <= 1)
                {
                    foreach (var f in t.GetFields(BF))
                    {
                        if (f == null) continue;
                        object v;
                        try { v = f.GetValue(option); } catch { continue; }
                        if (!IsImageLike(v)) continue;
                        if (v != null && only != null && ReferenceEquals(v, only)) continue;   
                        if (++n > 1) { only = null; break; }
                        only = v; onlyName = f.Name;
                    }
                }
            }
            catch (Exception e)
            {
                L("[OI][pdart-hook] 枚举成员失败（已吞）：" + e.GetType().Name);
                return null;
            }

            if (n == 1 && only != null)
            {
                _imageMember = onlyName;
                L("[OI][pdart-hook] Image 成员名由类型唯一发现得到：" + onlyName + "（可把候选名加进 ImageNames 免掉这次枚举）");
                return only;
            }

            if (_noImageLogged < 2)
            {
                _noImageLogged++;
                L("[OI][pdart-hook] 无法唯一确定 " + option.GetType().Name
                  + " 的 Image（候选 " + n + " 个）⇒ 本次不供给（不改任何 UI）");
            }
            return null;
        }

        
        private static bool IsImageLike(object o)
        {
            if (!Reflect.Usable(o)) return false;
            try
            {
                var p = o.GetType().GetProperty("sprite", BF);
                if (p == null || !p.CanWrite) return false;
                return p.PropertyType == typeof(Sprite) || p.PropertyType.Name == "Sprite";
            }
            catch { return false; }
        }

        private static bool SetSprite(object img, Sprite sp)
        {
            try
            {
                var p = img.GetType().GetProperty("sprite", BF);
                if (p == null || !p.CanWrite) return false;
                p.SetValue(img, sp);
                return true;
            }
            catch { return false; }
        }

        
        
        

        







        private static void VerifyBusTarget()
        {
            if (_busChecked) return;
            _busChecked = true;
            try
            {
                var dump = PatchBus.DumpMatrix();
                if (string.IsNullOrEmpty(dump)) return;
                var lines = dump.Replace("\r\n", "\n").Split('\n');
                string want = TargetTypeName + "." + TargetMethodName;

                int idx = -1;
                for (int i = 0; i < lines.Length; i++)
                {
                    var ln = lines[i];
                    if (ln == null) continue;
                    if (ln.StartsWith("  ", StringComparison.Ordinal) && !ln.StartsWith("    ", StringComparison.Ordinal)
                        && ln.IndexOf(want, StringComparison.Ordinal) >= 0) { idx = i; break; }
                }
                if (idx < 0)
                {
                    L("[OI][pdart-hook] 总线自检：DumpMatrix 里没找到 " + want + " 那一行（不影响功能，仅少一条证据）");
                    return;
                }

                var owners = new List<string>();
                for (int i = idx + 1; i < lines.Length; i++)
                {
                    var ln = lines[i];
                    if (ln == null || ln.Trim().Length == 0) break;
                    if (!ln.StartsWith("    ", StringComparison.Ordinal)) break;
                    int dash = ln.IndexOf("- ", StringComparison.Ordinal);
                    if (dash < 0) continue;
                    var rest = ln.Substring(dash + 2).Trim();
                    int sp = rest.IndexOf(' ');
                    owners.Add(sp > 0 ? rest.Substring(0, sp) : rest);
                }

                L("[OI][pdart-hook] 总线自检：" + want + " 订阅者=" + owners.Count
                  + " → " + string.Join(" | ", owners.ToArray()));

                if (owners.Count < 2 && IsTpLoaded())
                {
                    L("[OI][pdart-hook] ★ 警告：TerraPromissa 已加载，但总线里本目标只有 " + owners.Count
                      + " 个订阅者 ⇒ 两方拿到的可能不是同一个 MethodBase（两条 detour，一方会静默失效）。"
                      + " 排查见 docs 的 §8。");
                }
            }
            catch (Exception e)
            {
                L("[OI][pdart-hook] 总线自检异常（已吞）：" + e.GetType().Name);
            }
        }

        private static bool IsTpLoaded()
        {
            try
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    var n = a == null ? null : a.GetName();
                    if (n == null || n.Name == null) continue;
                    if (n.Name.IndexOf("TerraPromissa", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                }
            }
            catch { }
            return false;
        }

        
        internal static void DisposeBusSub()
        {
            try { if (_sub != null) { _sub.Dispose(); _sub = null; } } catch { }
        }

        
        internal static void __ResetCountersForTest()
        {
            _fired = 0; _nsMissed = 0; _imgMissed = 0; _served = 0;
            _shape = -1; _shapeFailLogged = false; _imageMember = null; _noImageLogged = 0;
        }
    }
}
