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
    























    internal static class PagedDecisionArt
    {
        
        
        

        










        internal const string NsPrefix = "OI/PagedDecision/";

        
        internal const string ResPrefix = ".pd_";

        













        internal const string NsPrefixCompat = "OI Paged Decision Panel/";

        
        private static readonly string[] NsPrefixes = { NsPrefix, NsPrefixCompat };

        
        private const int MaxNameLen = 64;

        





        private const string CodexArtMarker = "c_mtfc";

        
        
        
        
        
        
        
        
        
        

        
        internal const int SlotWidth = 702;
        
        internal const int SlotHeight = 160;
        
        internal const double SlotAspect = (double)SlotWidth / SlotHeight;
        
        private const double AspectTolerance = 0.01;

        
        
        

        
        internal const string BusOwner = "Oikonomia.PagedDecisionArt";

        







        private const int BusPrioResultWriter = 1000;

        
        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();

        private static ManualLogSource _log;
        private static bool _loggedInstall;

        
        private static Dictionary<string, Sprite> _sprites;                 
        private static readonly HashSet<string> _failed = new HashSet<string>(StringComparer.OrdinalIgnoreCase); 
        private static Dictionary<string, string> _resIndex;                
        private static bool _resTried;
        private static readonly Dictionary<string, byte[]> _bytesCache = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

        




        internal static Action<string> Log = delegate { };

        
        private static void L(string msg)
        {
            try { Log(msg); } catch { }
        }

        

        internal static void DisposeBusSubs()
        {
            for (int i = _busSubs.Count - 1; i >= 0; i--)
            { try { _busSubs[i].Dispose(); } catch { } }
            _busSubs.Clear();
        }

        
        private static object BusArg0(PatchContext ctx)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && a.Length > 0 ? a[0] : null; }
            catch { return null; }
        }

        







        private static void BusPostLoad(PatchContext ctx)
        {
            Sprite sp;
            try { sp = ServeForPatch(BusArg0(ctx) as string); }
            catch (Exception e)
            {
                L("[OI][pdart] postfix 异常（已吞，图不显示）：" + e.GetType().Name + " — " + e.Message);
                return;
            }
            if (sp == null) return;              
            try { ctx.Result = sp; }
            catch (Exception e) { L("[OI][pdart] 写回 __result 失败（已吞）：" + e.GetType().Name + " — " + e.Message); }
        }

        




        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, bool suppress, ref int ok, ref int miss)
        {
            _log = log;
            if (log != null) Log = delegate (string s) { try { log.LogInfo(s); } catch { } };
            
            if (suppress)
            {
                L("[OI][pdart] 已抑制（[Codex] SuppressCustomArt=true）⇒ 零 detour、不碰 MakeGenericMethod");
                return;
            }
            try
            {
                var t = Reflect.FindType(asm, "AssetLoader");
                if (t == null) { miss++; L("[OI][pdart] 找不到 AssetLoader 类型"); return; }

                
                var keys = RegisteredNames();
                L("[OI][pdart] 命名空间=" + string.Join(" | ", NsPrefixes) + "｜嵌入素材 " + keys.Count + " 张"
                  + (keys.Count == 0 ? "（★ 0 张 ⇒ 本钩子只会放行所有路径）" : "：" + string.Join(",", keys.ToArray())));

                int patched = 0;
                foreach (var m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (m == null || !m.IsGenericMethodDefinition) continue;
                    if (m.Name != "LoadAsset") continue;
                    var ps = m.GetParameters();
                    if (ps.Length == 0 || ps[0].ParameterType != typeof(string)) continue;
                    try
                    {
                        
                        
                        _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner,
                            m.MakeGenericMethod(typeof(Sprite)), PatchScope.Any,
                            BusPrioResultWriter, BusPostLoad));
                        patched++;
                    }
                    catch (Exception e) { L("[OI][pdart] 订阅失败：L" + e.GetType().Name + " — " + e.Message); }
                }

                if (patched > 0)
                {
                    ok++;
                    if (!_loggedInstall) { _loggedInstall = true; }
                    L("[OI][pdart] 已挂 LoadAsset<Sprite> x" + patched
                      + "（与 CodexArt 共用同一 detour，两条路径按前缀分流）");
                }
                else { miss++; L("[OI][pdart] 一个都没挂上"); }
            }
            catch (Exception e) { miss++; L("[OI][pdart] Install 失败：" + e.GetType().Name + " — " + e.Message); }
        }

        
        
        

        












        internal static bool TryParseName(string path, out string name)
        {
            name = null;
            if (string.IsNullOrEmpty(path)) return false;

            
            if (path.IndexOf(CodexArtMarker, StringComparison.OrdinalIgnoreCase) >= 0) return false;

            
            string matched = null;
            for (int i = 0; i < NsPrefixes.Length; i++)
            {
                var pfx = NsPrefixes[i];
                if (path.Length <= pfx.Length) continue;
                if (path.StartsWith(pfx, StringComparison.Ordinal)) { matched = pfx; break; }
            }
            if (matched == null) return false;

            string rest = path.Substring(matched.Length);

            
            if (rest.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                rest = rest.Substring(0, rest.Length - 4);

            if (rest.Length == 0 || rest.Length > MaxNameLen) return false;

            
            for (int i = 0; i < rest.Length; i++)
            {
                char c = rest[i];
                bool okChar = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')
                              || c == '_' || c == '-';
                if (!okChar) return false;
            }

            name = rest;
            return true;
        }

        
        internal static bool TryGetBytes(string name, out byte[] bytes)
        {
            bytes = null;
            if (string.IsNullOrEmpty(name)) return false;
            try
            {
                byte[] cached;
                if (_bytesCache.TryGetValue(name, out cached)) { bytes = cached; return cached != null && cached.Length > 0; }

                EnsureIndex();
                string resName;
                if (_resIndex == null || !_resIndex.TryGetValue(name, out resName))
                    return false;                            

                var asm = typeof(PagedDecisionArt).Assembly;
                using (var st = asm.GetManifestResourceStream(resName))
                {
                    if (st == null) { L("[OI][pdart] 资源流打不开：" + resName); _bytesCache[name] = null; return false; }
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
                L("[OI][pdart] 读素材失败（" + name + "）：" + e.GetType().Name + " — " + e.Message);
                _bytesCache[name] = null;
                return false;
            }
        }

        
        internal static bool TryResolve(string path, out string name, out byte[] bytes)
        {
            name = null; bytes = null;
            try
            {
                if (!TryParseName(path, out name)) return false;
                if (!TryGetBytes(name, out bytes)) { name = null; return false; }
                return true;
            }
            catch (Exception e)
            {
                L("[OI][pdart] TryResolve 异常（已吞）：" + e.GetType().Name + " — " + e.Message);
                name = null; bytes = null;
                return false;
            }
        }

        
        internal static List<string> RegisteredNames()
        {
            EnsureIndex();
            var list = new List<string>();
            if (_resIndex != null) list.AddRange(_resIndex.Keys);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        
        private static void EnsureIndex()
        {
            if (_resTried) return;
            _resTried = true;
            _resIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var asm = typeof(PagedDecisionArt).Assembly;
                string prefix = asm.GetName().Name + ResPrefix;      
                foreach (var n in asm.GetManifestResourceNames())
                {
                    if (n == null) continue;
                    if (!n.StartsWith(prefix, StringComparison.Ordinal)) continue;
                    if (!n.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
                    string key = n.Substring(prefix.Length, n.Length - prefix.Length - 4);
                    if (key.Length == 0) continue;
                    _resIndex[key] = n;
                }
            }
            catch (Exception e)
            {
                L("[OI][pdart] 建素材索引失败（将放行所有路径）：" + e.GetType().Name + " — " + e.Message);
                _resIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        
        
        

        











        internal static Sprite BuildSprite(byte[] bytes)
        {
            try
            {
                if (bytes == null || bytes.Length == 0)
                {
                    L("[OI][pdart] 素材字节为空 ⇒ 回落无图");
                    return null;
                }

                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex == null) { L("[OI][pdart] Texture2D 创建失败 ⇒ 回落无图"); return null; }

                bool loaded;
                try { loaded = ImageConversion.LoadImage(tex, bytes); }
                catch (Exception e)
                {
                    L("[OI][pdart] PNG 解码抛异常（已吞，回落无图）：" + e.GetType().Name + " — " + e.Message);
                    try { UnityEngine.Object.Destroy(tex); } catch { }
                    return null;
                }
                if (!loaded)
                {
                    L("[OI][pdart] PNG 解码失败（LoadImage=false，字节不是合法 PNG）⇒ 回落无图，字节数=" + bytes.Length);
                    try { UnityEngine.Object.Destroy(tex); } catch { }
                    return null;
                }

                
                double aspect = tex.height == 0 ? 0 : (double)tex.width / tex.height;
                if (aspect > 0 && Math.Abs(aspect - SlotAspect) / SlotAspect > AspectTolerance)
                {
                    L("[OI][pdart] ★ 比例警告：素材 " + tex.width + "x" + tex.height + " 比例 " + aspect.ToString("0.###")
                      + " 偏离槽位 " + SlotWidth + "x" + SlotHeight + " 的 " + SlotAspect.ToString("0.####")
                      + "；preserveAspect=0 会被拉伸变形，=1 会留透明边。建议按 351:80 出图。");
                }

                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.name = "OI_pdart_" + tex.width + "x" + tex.height;

                
                var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                if (sp == null) { L("[OI][pdart] Sprite.Create 返回 null ⇒ 回落无图"); return null; }
                sp.name = tex.name;
                L("[OI][pdart] 精灵就绪 " + tex.width + "x" + tex.height + "（槽位 " + SlotWidth + "x" + SlotHeight
                  + "，比例 " + aspect.ToString("0.###") + "）");
                return sp;
            }
            catch (Exception e)
            {
                L("[OI][pdart] BuildSprite 异常（已吞 ⇒ 回落无图）：" + e.GetType().Name + " — " + e.Message);
                return null;
            }
        }

        











        internal static Sprite ServeForPatch(string path)
        {
            string name = null;
            try
            {
                
                
                if (!TryParseName(path, out name)) return null;               

                Sprite cached;
                if (_sprites != null && _sprites.TryGetValue(name, out cached) && cached != null)
                    return cached;

                if (_failed.Contains(name)) return null;                     

                byte[] bytes;
                
                if (!TryGetBytes(name, out bytes)) return null;

                var sp = BuildSprite(bytes);
                if (sp == null)
                {
                    MarkFailed(name);
                    L("[OI][pdart] 降级：'" + name + "' 建图失败 ⇒ 该页无图（sprite 保持 null），路径=" + path);
                    return null;
                }

                if (_sprites == null) _sprites = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
                _sprites[name] = sp;
                L("[OI][pdart] 供给 " + path + " ← " + name);
                return sp;
            }
            catch (Exception e)
            {
                MarkFailed(name);
                L("[OI][pdart] ServeForPatch 异常（已吞 ⇒ 无图）：" + e.GetType().Name + " — " + e.Message);
                return null;
            }
        }

        
        private static void MarkFailed(string name)
        {
            if (name == null) return;
            try { _failed.Add(name); } catch { }
        }

        
        
        

        
        internal static void __ResetCachesForTest()
        {
            try { if (_sprites != null) _sprites.Clear(); } catch { }
            _failed.Clear();
            _bytesCache.Clear();
        }
    }
}
