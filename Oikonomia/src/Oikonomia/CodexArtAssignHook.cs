using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using UnityEngine;

namespace Oikonomia
{
    







































































    internal static class CodexArtAssignHook
    {
        

        internal const string BusOwner = "Oikonomia.CodexArt.AssignPoint";

        private const string TargetTypeName = "CodexEntryPage";
        private const string TargetMethodName = "Setup";

        private const BindingFlags BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        




        private const int BusPrioAssignPoint = 1000;

        



        private const float LayoutScale = 0.5f;

        



        private static readonly string[] ImageNames =
            { "codexImage", "codexEntryImage", "entryImage", "codexImageRect" };

        
        private static readonly string[] OwnedNames = { CodexArtClaim.OwnedName };

        
        
        

        private static PatchSubscription _sub;
        private static ManualLogSource _log;
        private static bool _installed;
        private static bool _busChecked;

        
        
        
        
        
        
        private static readonly Dictionary<string, Sprite> _sprites =
            new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);

        







        private static readonly object _gate = new object();
        private static readonly Dictionary<string, byte[]> _bytesCache =
            new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> _failed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, string> _resIndex;   
        private static bool _resTried;

        
        private static int _fired;          
        private static int _nsMissed;       
        private static int _imgMissed;      
        private static int _noImageLogged;
        private static int _served;         
        private static int _shape = -1;     
        private static bool _shapeFailLogged;
        private static string _imageMember; 
        private static readonly Dictionary<string, int> _servedByName =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        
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
                if (harmony == null) { miss++; L("[OI][codexassign] harmony 为 null ⇒ 跳过"); return; }

                var t = Reflect.FindType(asm, TargetTypeName);
                if (t == null)
                {
                    miss++;
                    L("[OI][codexassign] 找不到类型 " + TargetTypeName
                      + " ⇒ 本模组词条配图不供给（词条照常显示文字）");
                    return;
                }

                var m = FindSetup(t);
                if (m == null)
                {
                    miss++;
                    L("[OI][codexassign] 找不到方法 " + TargetTypeName + "." + TargetMethodName);
                    return;
                }
                if (m.IsGenericMethodDefinition || m.ContainsGenericParameters)
                {
                    
                    miss++;
                    L("[OI][codexassign] " + TargetTypeName + "." + TargetMethodName
                      + " 竟然是泛型 ⇒ 拒绝挂载（本修法只允许非泛型赋值点）");
                    return;
                }
                var ps = m.GetParameters();
                if (ps.Length < 1)
                {
                    miss++;
                    L("[OI][codexassign] " + TargetTypeName + "." + TargetMethodName
                      + " 实参个数=" + ps.Length + "（期望 ≥1：第 1 个应是词条数据）⇒ 拒绝挂载");
                    return;
                }

                _sub = PatchBus.SubscribePostfix(harmony, BusOwner, m, PatchScope.Any, BusPrioAssignPoint, Post_Setup);
                ok++;
                L("[OI][codexassign] 已挂 " + TargetTypeName + "." + TargetMethodName
                  + " 的 Postfix（owner=" + BusOwner + " · 非泛型赋值点 · 零泛型 detour · arity=" + ps.Length
                  + " · 不受 SuppressCustomArt 管辖）");

                
                EnsureResIndex();
                L("[OI][codexassign] 只认领 1 条路径：" + CodexArtClaim.OwnedPath
                  + "｜嵌入素材 " + (_resIndex == null ? 0 : _resIndex.Count) + " 张"
                  + (_resIndex == null || _resIndex.Count == 0
                      ? "（★ 0 张 ⇒ 本钩子只会放行所有路径，检查 csproj 的 EmbeddedResource）"
                      : "：" + CodexArtClaim.OwnedName + ".png"));

                VerifyBusTarget();
            }
            catch (Exception e)
            {
                miss++;
                L("[OI][codexassign] 安装失败：" + e.GetType().Name + " / " + e.Message);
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
                    int score = m.GetParameters().Length == 2 ? 100 : 0;   
                    if (score > bestScore) { bestScore = score; best = m; }
                }
                return best;
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 枚举方法失败（已吞）：" + e.GetType().Name);
                return null;
            }
        }

        
        
        

        




        private static void Post_Setup(PatchContext ctx)
        {
            try
            {
                var page = Instance(ctx);
                if (!Reflect.Usable(page)) return;

                var path = ResolvePath(ctx, page);
                
                if (_fired < 8) { _fired++; L("[OI][codexassign] 触发#" + _fired + " path=" + (path ?? "(null)")); }
                if (string.IsNullOrEmpty(path)) return;                     

                string name;
                if (!CodexArtClaim.TryGetName(path, out name))
                {
                    
                    if (_nsMissed < 3) { _nsMissed++; L("[OI][codexassign] 非本模组路径，跳过：" + path); }
                    return;                                                 
                }

                var sp = ServeFor(name, path);
                if (sp == null)
                {
                    
                    return;                                                 
                }

                var img = FindImage(page);
                if (img == null)
                {
                    if (_imgMissed < 3)
                    {
                        _imgMissed++;
                        L("[OI][codexassign] 图已造好但找不到唯一的 codexImage 组件：path=" + path
                          + "｜__instance 类型=" + TypeNameOf(page)
                          + "｜含 \"mage\" 的成员=" + ImageLikeMemberList(page));
                    }
                    return;                                                 
                }
                if (!SetSprite(img, sp))
                {
                    L("[OI][codexassign] 写 sprite 失败（属性不可写？）path=" + path);
                    return;                                                 
                }

                
                bool imgGo = Activate(img);
                bool container = ActivateMember(page, "codexEntryImageContainer");
                bool layout = ApplyLayout(page, sp);
                int steps = 1 + (imgGo ? 1 : 0) + (container ? 1 : 0) + (layout ? 1 : 0);

                int n;
                lock (_gate)
                {
                    _servedByName.TryGetValue(name, out n);
                    if (n < 2) _servedByName[name] = n + 1;
                }
                if (n < 2)
                {
                    L("[OI][codexassign] 供给 " + path + " ← " + name
                      + "（sprite=" + SpriteName(sp, name) + "，" + SizeText(sp)
                      + "，生效 " + steps + "/4：sprite"
                      + (imgGo ? "+图像物体" : "·图像物体✗")
                      + (container ? "+容器" : "·容器✗")
                      + (layout ? "+布局" : "·布局✗") + "）");
                }
                _served++;
            }
            catch (Exception e)
            {
                L("[OI][codexassign] Postfix 异常（已吞，配图不显示）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        
        
        

        






        private static string ResolvePath(PatchContext ctx, object page)
        {
            if (_shape >= 0)
            {
                var cached = TryShape(ctx, page, _shape);
                if (cached != null) return cached;
                
            }

            for (int i = 0; i < 3; i++)
            {
                var p = TryShape(ctx, page, i);
                if (p == null) continue;
                _shape = i;
                L("[OI][codexassign] ImagePath 布局 #" + i + " 命中（" + ShapeDesc(i) + "）");
                return p;
            }

            if (!_shapeFailLogged)
            {
                _shapeFailLogged = true;
                L("[OI][codexassign] 三种布局都读不到 ImagePath ⇒ 本次不供给（词条照常显示文字；本条只打一次）。"
                  + " 实参个数=" + (ctx == null || ctx.Args == null ? -1 : ctx.Args.Length)
                  + "；请把 <Setup 实参> 的属性清单贴给开发。");
            }
            return null;
        }

        
        private static string TryShape(PatchContext ctx, object page, int shape)
        {
            try
            {
                switch (shape)
                {
                    case 0:     
                        return Reflect.Prop(Reflect.Prop(Arg(ctx, 0), "CodexEntryProperties"), "ImagePath") as string;
                    case 1:     
                        return Reflect.Prop(
                            Reflect.Prop(Reflect.Prop(page, "codexEntryData"), "CodexEntryProperties"), "ImagePath") as string;
                    default:    
                        return Reflect.Prop(Arg(ctx, 0), "ImagePath") as string;
                }
            }
            catch { return null; }
        }

        private static string ShapeDesc(int i)
        {
            switch (i)
            {
                case 0: return "__0.CodexEntryProperties.ImagePath";
                case 1: return "__instance.codexEntryData.CodexEntryProperties.ImagePath";
                default: return "__0.ImagePath（拍平形态）";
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

        
        
        

        



        private static Sprite ServeFor(string name, string path)
        {
            try
            {
                if (string.IsNullOrEmpty(name)) return null;
                lock (_gate)
                {
                    Sprite cached;
                    if (_sprites.TryGetValue(name, out cached) && cached != null) return cached;
                    if (_failed.Contains(name)) return null;          

                    byte[] bytes;
                    if (!TryGetBytes(name, out bytes)) return null;   

                    var sp = BuildSprite(name, bytes);
                    if (sp == null)
                    {
                        _failed.Add(name);
                        L("[OI][codexassign] 降级：'" + name + "' 建图失败 ⇒ 该词条无图（sprite 保持 null），path=" + path);
                        return null;
                    }
                    _sprites[name] = sp;
                    return sp;
                }
            }
            catch (Exception e)
            {
                try { lock (_gate) _failed.Add(name); } catch { }
                L("[OI][codexassign] 取图异常（已吞 ⇒ 无图）：" + e.GetType().Name + " — " + e.Message);
                return null;
            }
        }

        



        private static void EnsureResIndex()
        {
            if (_resTried) return;
            _resTried = true;
            _resIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var asm = typeof(CodexArtAssignHook).Assembly;
                foreach (var n in asm.GetManifestResourceNames())
                {
                    if (n == null) continue;
                    if (!n.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
                    var baseName = BaseNameOf(n);
                    if (!IsOwnedName(baseName)) continue;
                    _resIndex[baseName] = n;
                }
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 建素材索引失败（将放行所有路径）：" + e.GetType().Name + " — " + e.Message);
                _resIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        
        private static string BaseNameOf(string resName)
        {
            if (string.IsNullOrEmpty(resName)) return null;
            var s = resName;
            if (s.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) s = s.Substring(0, s.Length - 4);
            int dot = s.LastIndexOf('.');
            return dot >= 0 ? s.Substring(dot + 1) : s;
        }

        private static bool IsOwnedName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            for (int i = 0; i < OwnedNames.Length; i++)
                if (string.Equals(name, OwnedNames[i], StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        




        private static bool TryGetBytes(string name, out byte[] bytes)
        {
            bytes = null;
            if (string.IsNullOrEmpty(name)) return false;
            try
            {
                byte[] cached;
                if (_bytesCache.TryGetValue(name, out cached)) { bytes = cached; return cached != null && cached.Length > 0; }

                EnsureResIndex();
                string resName;
                if (_resIndex == null || !_resIndex.TryGetValue(name, out resName))
                {
                    _bytesCache[name] = null;
                    L("[OI][codexassign] 嵌入素材里没有 '" + name + ".png' ⇒ 放行（不供给）");
                    return false;
                }
                if (!string.Equals(BaseNameOf(resName), name, StringComparison.OrdinalIgnoreCase))
                {
                    _bytesCache[name] = null;
                    L("[OI][codexassign] ★ 拒绝：资源名 '" + resName + "' 的基名不等于 '" + name
                      + "' ⇒ 不放行（防一个槽接受任意资源）");
                    return false;
                }

                var asm = typeof(CodexArtAssignHook).Assembly;
                using (var st = asm.GetManifestResourceStream(resName))
                {
                    if (st == null)
                    {
                        L("[OI][codexassign] 资源流打不开：" + resName);
                        _bytesCache[name] = null;
                        return false;
                    }
                    using (var ms = new MemoryStream())
                    {
                        st.CopyTo(ms);
                        var b = ms.ToArray();
                        _bytesCache[name] = b;
                        bytes = b;
                        return b.Length > 0;
                    }
                }
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 读素材失败（" + name + "）：" + e.GetType().Name + " — " + e.Message);
                _bytesCache[name] = null;
                return false;
            }
        }

        






        private static Sprite BuildSprite(string name, byte[] bytes)
        {
            try
            {
                if (bytes == null || bytes.Length == 0) { L("[OI][codexassign] 素材字节为空 ⇒ 回落无图"); return null; }

                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex == null) { L("[OI][codexassign] Texture2D 创建失败 ⇒ 回落无图"); return null; }

                bool loaded;
                try { loaded = ImageConversion.LoadImage(tex, bytes); }
                catch (Exception e)
                {
                    L("[OI][codexassign] PNG 解码抛异常（已吞，回落无图）：" + e.GetType().Name + " — " + e.Message);
                    try { UnityEngine.Object.Destroy(tex); } catch { }
                    return null;
                }
                if (!loaded)
                {
                    L("[OI][codexassign] PNG 解码失败（LoadImage=false）⇒ 回落无图，字节数=" + bytes.Length);
                    try { UnityEngine.Object.Destroy(tex); } catch { }
                    return null;
                }

                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.name = "OI_codex_" + name;

                
                var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                if (sp == null) { L("[OI][codexassign] Sprite.Create 返回 null ⇒ 回落无图"); return null; }
                sp.name = tex.name;
                L("[OI][codexassign] 精灵就绪 '" + name + "' " + tex.width + "x" + tex.height
                  + "（布局将写成 " + (tex.width * LayoutScale) + "x" + (tex.height * LayoutScale) + "）");
                return sp;
            }
            catch (Exception e)
            {
                L("[OI][codexassign] BuildSprite 异常（已吞 ⇒ 回落无图）：" + e.GetType().Name + " — " + e.Message);
                return null;
            }
        }

        
        
        

        private static object FindImage(object page)
        {
            
            if (_imageMember != null)
            {
                var hit = Reflect.Prop(page, _imageMember);
                if (IsImageLike(hit)) return hit;
                _imageMember = null;                 
            }

            
            for (int i = 0; i < ImageNames.Length; i++)
            {
                var v = Reflect.Prop(page, ImageNames[i]);
                if (!IsImageLike(v)) continue;
                _imageMember = ImageNames[i];
                L("[OI][codexassign] Image 成员名 = " + _imageMember + "（命中候选名表）");
                return v;
            }

            
            object only = null;
            string onlyName = null;
            int n = 0;
            try
            {
                var t = page.GetType();
                foreach (var p in t.GetProperties(BF))
                {
                    if (p == null || !p.CanRead) continue;
                    object v;
                    try { v = p.GetValue(page); } catch { continue; }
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
                        try { v = f.GetValue(page); } catch { continue; }
                        if (!IsImageLike(v)) continue;
                        if (v != null && only != null && ReferenceEquals(v, only)) continue;   
                        if (++n > 1) { only = null; break; }
                        only = v; onlyName = f.Name;
                    }
                }
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 枚举成员失败（已吞）：" + e.GetType().Name);
                return null;
            }

            if (n == 1 && only != null)
            {
                _imageMember = onlyName;
                L("[OI][codexassign] Image 成员名由类型唯一发现得到：" + onlyName
                  + "（可把该名字加进 ImageNames 免掉这次枚举）");
                return only;
            }

            if (_noImageLogged < 2)
            {
                _noImageLogged++;
                L("[OI][codexassign] 无法唯一确定 " + TypeNameOf(page) + " 的 Image（候选 " + n
                  + " 个）⇒ 本次不供给（不改任何 UI）");
            }
            return null;
        }

        
        private static bool IsImageLike(object o)
        {
            if (!Reflect.Usable(o)) return false;
            try
            {
                var p = o.GetType().GetProperty("sprite", BF);
                if (p != null && p.CanWrite && IsSpriteType(p.PropertyType)) return true;
                var f = o.GetType().GetField("sprite", BF);
                return f != null && !f.IsInitOnly && IsSpriteType(f.FieldType);
            }
            catch { return false; }
        }

        private static bool IsSpriteType(Type t)
        {
            return t != null && (t == typeof(Sprite) || t.Name == "Sprite");
        }

        private static bool SetSprite(object img, Sprite sp)
        {
            try
            {
                var t = img.GetType();
                var p = t.GetProperty("sprite", BF);
                if (p != null && p.CanWrite) { p.SetValue(img, sp); return true; }
                var f = t.GetField("sprite", BF);
                if (f != null && !f.IsInitOnly && !f.IsLiteral) { f.SetValue(img, sp); return true; }
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 写 sprite 异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
            return false;
        }

        
        
        

        
        private static bool Activate(object component)
        {
            if (!Reflect.Usable(component)) return false;
            try
            {
                var go = Reflect.Prop(component, "gameObject");
                if (!Reflect.Usable(go)) return false;
                var m = go.GetType().GetMethod("SetActive", BF, null, new[] { typeof(bool) }, null);
                if (m == null) return false;
                m.Invoke(go, new object[] { true });
                return true;
            }
            catch { return false; }
        }

        private static bool ActivateMember(object page, string name)
        {
            try { return Activate(Reflect.Prop(page, name)); } catch { return false; }
        }

        




        private static bool ApplyLayout(object page, Sprite sp)
        {
            try
            {
                float w, h;
                if (!SpriteSize(sp, out w, out h))
                {
                    L("[OI][codexassign] 读不到 sprite 尺寸 ⇒ 跳过布局同步（图仍会显示，可能比例不对）");
                    return false;
                }
                var le = Reflect.Prop(page, "codexEntryImageLayoutElement");
                if (!Reflect.Usable(le))
                {
                    L("[OI][codexassign] 找不到 codexEntryImageLayoutElement ⇒ 跳过布局同步");
                    return false;
                }
                float lw = w * LayoutScale, lh = h * LayoutScale;
                bool a = SetNum(le, "preferredWidth", lw);
                bool b = SetNum(le, "preferredHeight", lh);
                bool c = SetNum(le, "minWidth", lw);
                bool d = SetNum(le, "minHeight", lh);
                if (!(a || b || c || d))
                {
                    L("[OI][codexassign] 布局元素的 4 个尺寸一个都写不进去 ⇒ 布局同步失败");
                    return false;
                }
                L("[OI][codexassign] 布局同步：" + lw + "x" + lh + "（sprite " + w + "x" + h
                  + " × " + LayoutScale + "，写入 " + (a ? "1" : "0") + (b ? "1" : "0") + (c ? "1" : "0") + (d ? "1" : "0") + "/4 项）");
                return true;
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 布局同步异常（已吞）：" + e.GetType().Name);
                return false;
            }
        }

        private static bool SetNum(object o, string name, float v)
        {
            if (!Reflect.Usable(o)) return false;
            try
            {
                var t = o.GetType();
                var p = t.GetProperty(name, BF);
                if (p != null && p.CanWrite) { p.SetValue(o, v); return true; }
                var f = t.GetField(name, BF);
                if (f != null && !f.IsInitOnly && !f.IsLiteral) { f.SetValue(o, v); return true; }
            }
            catch { }
            return false;
        }

        
        private static bool SpriteSize(Sprite sp, out float w, out float h)
        {
            w = 0f; h = 0f;
            if (sp == null) return false;
            try
            {
                var r = Reflect.Prop(sp, "rect");
                if (r != null)
                {
                    w = Num(Reflect.Prop(r, "width"), -1f);
                    h = Num(Reflect.Prop(r, "height"), -1f);
                    if (w > 0f && h > 0f) return true;
                    
                    w = Num(Reflect.Prop(r, "m_Width"), -1f);
                    h = Num(Reflect.Prop(r, "m_Height"), -1f);
                    if (w > 0f && h > 0f) return true;
                }
                var tex = Reflect.Prop(sp, "texture");
                if (tex != null)
                {
                    w = Num(Reflect.Prop(tex, "width"), -1f);
                    h = Num(Reflect.Prop(tex, "height"), -1f);
                    if (w > 0f && h > 0f) return true;
                }
            }
            catch { }
            return false;
        }

        private static float Num(object o, float fallback)
        {
            try { return o == null ? fallback : Convert.ToSingle(o); } catch { return fallback; }
        }

        private static string SizeText(Sprite sp)
        {
            float w, h;
            return SpriteSize(sp, out w, out h) ? (w.ToString("0") + "×" + h.ToString("0")) : "尺寸未知";
        }

        
        private static string SpriteName(Sprite sp, string fallback)
        {
            try
            {
                var n = sp == null ? null : sp.name;
                if (string.IsNullOrEmpty(n) || n.Length <= 3) return fallback;
                return n;
            }
            catch { return fallback; }
        }

        private static string TypeNameOf(object o)
        {
            try { return o == null ? "null" : o.GetType().FullName; } catch { return "?"; }
        }

        
        private static string ImageLikeMemberList(object page)
        {
            var sb = new System.Text.StringBuilder();
            try
            {
                var t = page.GetType();
                foreach (var p in t.GetProperties(BF))
                    if (p.Name.IndexOf("mage", StringComparison.OrdinalIgnoreCase) >= 0) sb.Append(p.Name).Append(' ');
                foreach (var f in t.GetFields(BF))
                    if (f.Name.IndexOf("mage", StringComparison.OrdinalIgnoreCase) >= 0) sb.Append(f.Name).Append(' ');
            }
            catch { }
            return sb.Length == 0 ? "(无)" : sb.ToString().Trim();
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
                    L("[OI][codexassign] 总线自检：DumpMatrix 里没找到 " + want + " 那一行（不影响功能，仅少一条证据）");
                    return;
                }

                
                string targets = null;
                for (int i = 0; i < idx; i++)
                    if (lines[i] != null && lines[i].StartsWith("[bus] targets=", StringComparison.Ordinal))
                        targets = lines[i].Substring("[bus] targets=".Length).Trim();

                int declared;
                try { declared = ParseSubs(lines[idx]); } catch { declared = -1; }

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

                L("[OI][codexassign] 总线自检：" + want + " 订阅者=" + owners.Count
                  + (declared >= 0 ? "（目标行 subs=" + declared + "）" : "")
                  + (targets != null ? "（全库 targets=" + targets + "）" : "")
                  + " → " + string.Join(" | ", owners.ToArray()));

                if (owners.Count < 2 && IsTpLoaded())
                {
                    L("[OI][codexassign] ★ 警告：TerraPromissa 已加载，但总线里本目标只有 " + owners.Count
                      + " 个订阅者 ⇒ 两方拿到的可能不是同一个 MethodBase（两条 detour，一方会静默失效）。");
                }
            }
            catch (Exception e)
            {
                L("[OI][codexassign] 总线自检异常（已吞）：" + e.GetType().Name);
            }
        }

        
        private static int ParseSubs(string line)
        {
            if (line == null) return -1;
            var key = " subs=";
            int at = line.IndexOf(key, StringComparison.Ordinal);
            if (at < 0) return -1;
            at += key.Length;
            int end = at;
            while (end < line.Length && line[end] >= '0' && line[end] <= '9') end++;
            if (end == at) return -1;
            int v;
            return int.TryParse(line.Substring(at, end - at), out v) ? v : -1;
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
            _fired = 0; _nsMissed = 0; _imgMissed = 0; _served = 0; _noImageLogged = 0;
            _shape = -1; _shapeFailLogged = false; _imageMember = null;
            try { _servedByName.Clear(); _sprites.Clear(); _failed.Clear(); } catch { }
        }
    }
}
