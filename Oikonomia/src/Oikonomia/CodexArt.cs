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
    



    internal static class CodexArt
    {
        internal const string ImagePath = "Codex Entries/c_mtfc";
        private const string Suffix = "c_mtfc";

        private static ManualLogSource _log;
        private static Sprite _sprite;
        private static bool _tried;
        private static int _logged;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwner = "Oikonomia.CodexArt";

        
        private const int BusPrioResultWriter = 1000;

        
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
                try { _log?.LogWarning("[OI][art][bus] Configure 失败（订阅仍继续，但可能没有 [bus] 日志）："
                    + e.GetType().Name + " — " + e.Message); } catch { }
            }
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
            if (TryServe(BusArg0(ctx) as string, out sp)) ctx.Result = sp;
        }

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, bool suppress, ref int ok, ref int miss)
        {
            _log = log;
            
            
            
            if (suppress)
            {
                try { _log?.LogInfo("[OI][art] 已抑制（[Codex] SuppressCustomArt=true）⇒ 零 detour、不碰 MakeGenericMethod"); } catch { }
                return;
            }
            try
            {
                var t = Reflect.FindType(asm, "AssetLoader");
                if (t == null) { miss++; _log.LogWarning("[OI][art] AssetLoader not found"); return; }
                EnsureBus();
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
                    catch (Exception e) { _log.LogWarning("[OI][art] patch fail: " + e.Message); }
                }
                if (patched > 0) { ok++; _log.LogInfo("[OI][art] hooked LoadAsset<Sprite> x" + patched); }
                else { miss++; _log.LogWarning("[OI][art] nothing patched"); }
            }
            catch (Exception e) { miss++; _log.LogWarning("[OI][art] install fail: " + e.Message); }
        }

        



        private static bool TryServe(string path, out Sprite sp)
        {
            sp = null;
            try
            {
                if (path == null || path.IndexOf(Suffix, StringComparison.OrdinalIgnoreCase) < 0) return false;
                var s = Ensure();
                if (s == null) return false;
                sp = s;
                if (_logged < 3) { _logged++; _log.LogInfo("[OI][art] sprite served " + path); }
                return true;
            }
            catch (Exception e)
            {
                if (_logged < 3) { _logged++; _log.LogWarning("[OI][art] serve fail: " + e.Message); }
                return false;
            }
        }

        private static Sprite Ensure()
        {
            if (_tried) return _sprite;
            _tried = true;
            try
            {
                var asm = typeof(CodexArt).Assembly;
                Stream st = null;
                foreach (var n in asm.GetManifestResourceNames())
                    if (n.EndsWith("c_mtfc.png", StringComparison.OrdinalIgnoreCase)) { st = asm.GetManifestResourceStream(n); break; }
                if (st == null) { _log.LogWarning("[OI][art] embedded png missing"); return null; }
                byte[] bytes;
                using (var ms = new MemoryStream()) { st.CopyTo(ms); bytes = ms.ToArray(); }
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!ImageConversion.LoadImage(tex, bytes)) { _log.LogWarning("[OI][art] LoadImage failed"); return null; }
                tex.wrapMode = TextureWrapMode.Clamp;
                _sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                _log.LogInfo("[OI][art] sprite built " + tex.width + "x" + tex.height);
                return _sprite;
            }
            catch (Exception e) { _log.LogWarning("[OI][art] build fail: " + e.Message); return null; }
        }
    }
}
