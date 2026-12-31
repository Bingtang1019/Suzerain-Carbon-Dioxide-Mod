using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;

namespace Oikonomia
{
    






















































    internal static class VoteCourtPortrait
    {
        private static ManualLogSource _log;
        private static Assembly _asm;
        
        private static Type _loaderType;

        
        private static MethodInfo _loadAssetSprite;
        
        private static MethodInfo _loadAtAddressSprite;
        
        private static MethodInfo _getAddress;
        
        private static MethodInfo _getFileExt;
        
        private static string _imagesRoot;
        private static string _audioRoot;
        
        private static object _pngExt;
        private static bool _resolved;
        private static int _warned;

        
        private static readonly VoteArtCache<Sprite> _cache = new VoteArtCache<Sprite>(s => s != null);

        
        private static readonly HashSet<int> _loggedBloc = new HashSet<int>();
        private static int _loggedMissed;
        
        private static int _trackLogged;

        internal static void Install(Assembly asm, ManualLogSource log)
        {
            _asm = asm;
            _log = log;
            _loaderType = null;
            _resolved = false;
            _loadAssetSprite = null;
            _loadAtAddressSprite = null;
            _getAddress = null;
            _getFileExt = null;
            _imagesRoot = null;
            _audioRoot = null;
            _pngExt = null;
            try { _loggedBloc.Clear(); } catch { }
            _loggedMissed = 0;
            _trackLogged = 0;
            _cache.Reset();
        }

        
        
        
        private static void Resolve()
        {
            if (_resolved) return;
            _resolved = true;
            try
            {
                Type t = Reflect.FindType(_asm, "AssetLoader");
                if (t == null)
                {
                    Warn("找不到 AssetLoader 类型 ⇒ 运行时立绘关闭（自动落到「嵌入原版」那一级）");
                    return;
                }
                _loaderType = t;

                foreach (MethodInfo m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (m == null) continue;
                    ParameterInfo[] ps = m.GetParameters();
                    
                    if (!m.IsGenericMethodDefinition)
                    {
                        if (m.Name == "GetAddress" && _getAddress == null
                            && m.ReturnType == typeof(string) && ps.Length == 2
                            && ps[0].ParameterType == typeof(string))
                            _getAddress = m;
                        else if (m.Name == "GetFileExtension" && _getFileExt == null
                            && m.ReturnType == typeof(string) && ps.Length == 1)
                            _getFileExt = m;
                        continue;
                    }
                    if (m.Name == "LoadAsset" && _loadAssetSprite == null)
                    {
                        if (ps.Length != 2) continue;
                        if (ps[0].ParameterType != typeof(string)) continue;
                        try { _loadAssetSprite = m.MakeGenericMethod(typeof(Sprite)); }
                        catch (Exception e) { Warn("MakeGenericMethod(LoadAsset<Sprite>) 失败：" + e.GetType().Name + " " + e.Message); }
                    }
                    else if (m.Name == "LoadAssetAtAddress" && _loadAtAddressSprite == null)
                    {
                        if (ps.Length != 1) continue;
                        if (ps[0].ParameterType != typeof(string)) continue;
                        try { _loadAtAddressSprite = m.MakeGenericMethod(typeof(Sprite)); }
                        catch (Exception e) { Warn("MakeGenericMethod(LoadAssetAtAddress<Sprite>) 失败：" + e.GetType().Name + " " + e.Message); }
                    }
                }

                Type ext = Reflect.FindType(_asm, "FileExtension");
                if (ext != null && ext.IsEnum)
                {
                    try { _pngExt = Enum.Parse(ext, "PNG"); }      
                    catch (Exception e) { Warn("FileExtension.PNG 解析失败：" + e.GetType().Name + " " + e.Message); }
                }
                else Warn("找不到 FileExtension 枚举 ⇒ 运行时立绘关闭");

                
                bool loadAssetOk = _loadAssetSprite != null && _pngExt != null;
                _log?.LogInfo("[OI][voteui][portrait] 运行时通道｜AssetLoader.LoadAsset<Sprite>("
                    + "string, FileExtension.PNG)=" + (loadAssetOk ? "可用" : "不可用")
                    + "｜LoadAssetAtAddress<Sprite>(string)=" + (_loadAtAddressSprite != null ? "可用" : "不可用")
                    + "｜FileExtension.PNG=" + (_pngExt == null ? "null" : _pngExt.ToString())
                    + "｜候选表=" + VotePortraitPlan.CandidateCount + " 条/仓");

                
                try
                {
                    _imagesRoot = ReadStaticString(t, "IMAGES_ROOT");
                    _audioRoot = ReadStaticString(t, "AUDIO_ROOT");
                }
                catch { }
                if (_getAddress != null || _getFileExt != null || _imagesRoot != null)
                {
                    string probe0 = AddrProbe(VotePortraitPlan.ImagePath(0));
                    string probe1 = AddrProbe(VotePortraitPlan.Token(0));
                    string extProbe = ExtProbe();
                    _log?.LogInfo("[OI][voteui][portrait] 地址探查｜GetAddress(\""
                        + (VotePortraitPlan.ImagePath(0) ?? "?") + "\", FileExtension.PNG)=\"" + probe0 + "\""
                        + "｜GetAddress(\"" + (VotePortraitPlan.Token(0) ?? "?") + "\", FileExtension.PNG)=\"" + probe1 + "\""
                        + "｜GetFileExtension(PNG)=\"" + extProbe + "\""
                        + "｜IMAGES_ROOT=\"" + (_imagesRoot ?? "(null)") + "\""
                        + "｜AUDIO_ROOT=\"" + (_audioRoot ?? "(null)") + "\"");
                }
                
                
                try { _log?.LogInfo("[OI][voteui][portrait] 记账快照（我们 Load 之前）｜" + TrackText()); } catch { }
            }
            catch (Exception e)
            {
                Warn("Resolve 异常（已吞）：" + e.GetType().Name + " " + e.Message);
            }
        }

        private static void Warn(string s)
        {
            if (_warned++ < 6) { try { _log?.LogWarning("[OI][voteui][portrait] " + s); } catch { } }
        }

        
        
        
        
        private static string ReadStaticString(Type t, string name)
        {
            try
            {
                PropertyInfo p = t.GetProperty(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (p != null && p.CanRead)
                {
                    object v = p.GetValue(null);
                    if (v is string) return (string)v;
                }
                FieldInfo f = t.GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (f != null)
                {
                    object v = f.GetValue(null);
                    if (v is string) return (string)v;
                }
            }
            catch { }
            return null;
        }

        
        private static int? ReadStaticInt(Type t, string name)
        {
            try
            {
                if (t == null || string.IsNullOrEmpty(name)) return null;
                PropertyInfo p = t.GetProperty(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (p == null || !p.CanRead) return null;
                object v = p.GetValue(null);
                if (v == null) return null;
                return Convert.ToInt32(v, CultureInfo.InvariantCulture);
            }
            catch { }
            return null;
        }

        
        private static string TrackText()
        {
            try
            {
                int? n = ReadStaticInt(_loaderType, "TrackedAssetCount");
                int? r = ReadStaticInt(_loaderType, "TrackedAssetRefTotal");
                if (!n.HasValue && !r.HasValue) return "(不可读)";
                return "TrackedAssetCount="
                    + (n.HasValue ? n.Value.ToString(CultureInfo.InvariantCulture) : "?")
                    + " TrackedAssetRefTotal="
                    + (r.HasValue ? r.Value.ToString(CultureInfo.InvariantCulture) : "?");
            }
            catch { return "(异常)"; }
        }

        
        private static string AddrProbe(string path)
        {
            if (_getAddress == null || _pngExt == null) return "(不可用)";
            if (path == null) return "(null path)";
            try
            {
                object v = _getAddress.Invoke(null, new object[] { path, _pngExt });
                return v as string ?? "null";
            }
            catch (Exception e)
            {
                Exception inner = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
                return "(抛 " + inner.GetType().Name + ": " + inner.Message + ")";
            }
        }

        
        private static string ExtProbe()
        {
            if (_getFileExt == null || _pngExt == null) return "(不可用)";
            try
            {
                object v = _getFileExt.Invoke(null, new object[] { _pngExt });
                return v as string ?? "null";
            }
            catch (Exception e)
            {
                Exception inner = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
                return "(抛 " + inner.GetType().Name + ": " + inner.Message + ")";
            }
        }

        
        
        
        internal static Sprite Runtime(int bloc)
        {
            Resolve();
            if (_loadAssetSprite == null && _loadAtAddressSprite == null) return null;
            if (VotePortraitPlan.Token(bloc) == null) return null;

            ArtCacheEvent ev;
            Sprite sp = _cache.Get("rt:" + bloc.ToString(CultureInfo.InvariantCulture),
                () => Load(bloc), out ev);
            return sp;
        }

        
        private static Sprite Load(int bloc)
        {
            
            
            var diag = new List<string>();
            for (int c = 0; c < VotePortraitPlan.CandidateCount; c++)
            {
                string path = VotePortraitPlan.CandidatePath(bloc, c);
                int mode = VotePortraitPlan.CandidateMode(bloc, c);
                if (path == null) continue;

                string why;
                Sprite sp = TryCandidate(path, mode, out why);
                diag.Add("#" + c + " " + VotePortraitPlan.CandidateLabel(bloc, c) + " → " + why);
                if (sp == null) continue;

                if (_loggedBloc.Add(bloc))
                {
                    float w = 0f, h = 0f;
                    try { w = sp.rect.width; h = sp.rect.height; } catch { }
                    _log?.LogInfo("[OI][voteui][portrait] 走了**运行时**路径｜仓=" + bloc
                        + "（" + (VotePortraitPlan.JudgeName(bloc) ?? "?") + "）"
                        + "｜命中候选#" + c + " = " + VotePortraitPlan.CandidateLabel(bloc, c)
                        + "｜sprite=" + w.ToString("0", CultureInfo.InvariantCulture) + "x"
                        + h.ToString("0", CultureInfo.InvariantCulture)
                        + "｜记账=" + TrackText()
                        + "｜逐条=" + string.Join(" ； ", diag.ToArray()));
                }
                
                
                if (_trackLogged++ < 20)
                {
                    try
                    {
                        _log?.LogInfo("[OI][voteui][portrait] 记账｜仓=" + bloc + "｜" + TrackText()
                            + "｜(第 " + _trackLogged + " 次运行时 Load)");
                    }
                    catch { }
                }
                return sp;
            }

            if (_loggedMissed++ < 4)
            {
                _log?.LogInfo("[OI][voteui][portrait] 仓=" + bloc + " 的 " + VotePortraitPlan.CandidateCount
                    + " 条候选都没取到 ⇒ **回退到嵌入原版**（vote_court_portrait_" + bloc + ".png）"
                    + "；再没有就落 4 张单色法院符号"
                    + "｜逐条=" + string.Join(" ； ", diag.ToArray())
                    + "｜GetAddress(\"" + (VotePortraitPlan.ImagePath(bloc) ?? "?") + "\", FileExtension.PNG)="
                    + "\"" + AddrProbe(VotePortraitPlan.ImagePath(bloc)) + "\"");
            }
            return null;
        }

        




        private static Sprite TryCandidate(string path, int mode, out string why)
        {
            object r;
            try
            {
                if (mode == VotePortraitPlan.ModeAtAddress)
                {
                    if (_loadAtAddressSprite == null) { why = "LoadAssetAtAddress<Sprite> 未解析"; return null; }
                    r = _loadAtAddressSprite.Invoke(null, new object[] { path });
                }
                else
                {
                    if (_loadAssetSprite == null) { why = "LoadAsset<Sprite> 未解析"; return null; }
                    if (_pngExt == null) { why = "FileExtension.PNG 未解析"; return null; }
                    r = _loadAssetSprite.Invoke(null, new object[] { path, _pngExt });
                }
            }
            catch (Exception e)
            {
                Exception inner = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
                why = "抛 " + inner.GetType().Name + ": " + inner.Message;
                return null;
            }

            if (r == null) { why = "null"; return null; }
            Sprite sp = r as Sprite;
            if (sp == null)
            {
                why = "返回类型不是 Sprite（" + r.GetType().Name + "）";
                return null;
            }
            float w = 0f, h = 0f;
            try { w = sp.rect.width; h = sp.rect.height; } catch { }
            why = "拿到 Sprite " + w.ToString("0", CultureInfo.InvariantCulture) + "x"
                + h.ToString("0", CultureInfo.InvariantCulture);
            return sp;
        }
    }
}
