using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Suzerain.PatchBus
{
    





    public enum LoaderCompatMode
    {
        
        Off = 0,

        
        Report = 1,

        



        PatchFile = 2
    }

    















    public enum LoaderCompatState
    {
        
        Unknown = 0,

        
        KitLoaderAbsent = 1,

        
        KitLoaderIncomplete = 2,

        

        WallA = 3,

        
        WallB = 4,

        

        DoorstopWonSlot = 5,

        

        Coexist = 6,

        

        WallCSuspected = 7,

        

        WallCRisk = 8,

        







        ChainedPending = 9
    }

    
    public enum VersionDllClass
    {
        
        Absent = 0,
        
        Original = 1,
        
        Patched = 2,
        
        Unknown = 3,

        

        CGamma = 4,

        

        CGamma2 = 5
    }

    
    public enum LogFreshness
    {
        
        Unknown = 0,
        
        Stale = 1,
        
        Fresh = 2
    }

    
    public enum PatchOutcome
    {
        
        NotAttempted = 0,
        
        DryRunOk = 1,
        
        AlreadyPatched = 2,
        
        Patched = 3,
        
        Refused = 4,
        
        Failed = 5
    }

    
    public sealed class LoaderCompatStatus
    {
        
        
        public LoaderCompatMode Mode;
        
        public string GameDir;
        
        public bool GameDirFound;
        
        public bool VersionDllPresent;
        
        public bool KitLoaderDirPresent;
        
        public bool KitLoaderPresent;
        
        public bool DoorstopProxyPresent;
        
        public bool DoorstopConfigPresent;
        
        public bool DoorstopPresent;
        
        public string VersionDllPath;
        
        public string VersionDllSha256;
        
        public VersionDllClass VersionDllClass;
        
        public bool VersionDllPatched;
        
        public string CoreClrBepInEx;
        
        public string CoreClrKitLoader;
        
        public string KitLoaderLogPath;
        
        public bool KitLoaderLogPresent;
        
        public LogFreshness LogFreshness;
        
        public bool LogProxyDll;
        
        public bool LogModsRunning;
        
        public bool LogHostfxrFailed;
        
        public bool LogWaitingIl2Cpp;
        


        public bool LogInlineHooks;
        
        public bool LogLateStartDeferred;
        
        public bool LogLateStartFired;

        
        
        public LoaderCompatState State;
        
        public string Summary;
        
        public string Advice;
        
        public bool WallCArmed;
        
        public bool CanPatch;
        
        public string PatchRefusal;
        
        public string Error;

        
        public string OneLine()
        {
            return "kitloader=" + (KitLoaderPresent ? "present" : "absent")
                 + " doorstop=" + (DoorstopPresent ? "present" : "absent")
                 + " version.dll=" + VersionDllClassToText(VersionDllClass)
                 + " coreclr " + (CoreClrBepInEx ?? "?") + "/" + (CoreClrKitLoader ?? "?");
        }

        internal static string VersionDllClassToText(VersionDllClass c)
        {
            switch (c)
            {
                case VersionDllClass.Original: return "original(未打墙A)";
                case VersionDllClass.Patched: return "patched(已打墙A)";
                case VersionDllClass.CGamma: return "Cγ(墙A已拆+内联hook il2cpp_init/runtime_invoke)";
                case VersionDllClass.CGamma2: return "Cγ2(墙A已拆+内联hook+late start 延迟)";
                case VersionDllClass.Unknown: return "unknown(不在白名单)";
                default: return "absent";
            }
        }
    }

    
    public sealed class PatchResult
    {
        
        public PatchOutcome Outcome;
        
        public string Message;
        
        public string VersionDllPath;
        
        public string BackupPath;
        
        public string ShaBefore;
        
        public string ShaAfter;
        
        public bool Written;
    }

    




















































    public static class LoaderCompat
    {
        
        
        

        
        public const string EnvVarName = "SUIZERAIN_PATCHBUS_KITLOADER_COMPAT";

        
        public const string FeaturesJsonKey = "kitLoaderCompat";

        
        public const string VersionDllSha256Original =
            "bf37a82d4bb7836de1b104ae71f88ebaa7201a4c6549414ce425c7ad905de4c1";

        
        public const string VersionDllSha256Patched =
            "a7160dc0546233351031a3ef1ce4e0d331a7ab00447bfab03aa50aaf6a750a89";

        




        public const string VersionDllSha256CGamma =
            "583807328c551a7c6678244ef2d069e3e09cefb63e1132b6fb11cdcb2415b52f";

        





        public const string VersionDllSha256CGamma2 =
            "e78702bf64f9edd245153c82d8140f8a1ddcee08dbdf43ee45acc874dfdb43ae";

        
        public const int WallAPatchOffset = 0x16D5;

        
        private const byte Nop = 0x90;

        
        public const long VersionDllSizeOriginal = 66048;

        
        
        
        private static string _shaOriginal = VersionDllSha256Original;
        private static string _shaPatched = VersionDllSha256Patched;
        private static string _shaCGamma = VersionDllSha256CGamma;
        private static string _shaCGamma2 = VersionDllSha256CGamma2;

        
        private const string NeedleProxyDll = "Another loader's proxy DLL";
        private const string NeedleModsRunning = "Mods are running.";
        private const string NeedleWaitingIl2Cpp = "Waiting for IL2CPP";

        
        
        
        
        
        private const string NeedleInlineHooks = "IL2CPP inline hooks installed";
        private const string NeedleLateStartDeferred = "late start deferred";
        private const string NeedleLateStartFired = "late start (deferred) fired.";
        private static readonly string[] NeedlesHostfxrFailed =
        {
            ".NET did not start (hostfxr 0x",
            "hostfxr.dll did not load",
            "hostfxr.dll is too old",
            "has no Boot entry point (hostfxr 0x",
            ".NET started but gave no entry point (hostfxr 0x"
        };

        
        private const int LogReadLimit = 2 * 1024 * 1024;

        
        
        

        private static bool _explicitSet;
        private static LoaderCompatMode _explicit;
        private static bool _envRead;
        private static LoaderCompatMode? _envMode;
        private static bool _envWarned;

        








        public static LoaderCompatMode Mode
        {
            get { return ResolveEffectiveMode(); }
            set { _explicit = value; _explicitSet = true; }
        }

        private static LoaderCompatMode ResolveEffectiveMode()
        {
            if (!_envRead)
            {
                _envRead = true;
                LoaderCompatMode? m = ReadEnvMode();
                _envMode = m;
            }
            return ResolveMode(_envMode, _explicitSet ? (LoaderCompatMode?)_explicit : null);
        }

        



        internal static LoaderCompatMode? ReadEnvMode()
        {
            string raw = null;
            try { raw = Environment.GetEnvironmentVariable(EnvVarName); } catch { }
            if (string.IsNullOrEmpty(raw)) return null;
            LoaderCompatMode m;
            if (TryParseMode(raw, out m)) return m;
            if (!_envWarned)
            {
                _envWarned = true;
                Emit("[bus][compat] 环境变量 " + EnvVarName + "=" + raw + " 不是 off|report|patch ⇒ 忽略（按下一层/默认 report）");
            }
            return null;
        }

        
        internal static LoaderCompatMode ResolveMode(LoaderCompatMode? env, LoaderCompatMode? explicitMode)
        {
            if (env.HasValue) return env.Value;
            if (explicitMode.HasValue) return explicitMode.Value;
            return LoaderCompatMode.Report;
        }

        
        internal static bool TryParseMode(string raw, out LoaderCompatMode mode)
        {
            mode = LoaderCompatMode.Report;
            if (raw == null) return false;
            string t = raw.Trim();
            if (t.Length == 0) return false;
            if (string.Equals(t, "off", StringComparison.OrdinalIgnoreCase)) { mode = LoaderCompatMode.Off; return true; }
            if (string.Equals(t, "report", StringComparison.OrdinalIgnoreCase)) { mode = LoaderCompatMode.Report; return true; }
            if (string.Equals(t, "patch", StringComparison.OrdinalIgnoreCase)) { mode = LoaderCompatMode.PatchFile; return true; }
            return false;
        }

        
        internal static string ModeName(LoaderCompatMode m)
        {
            switch (m)
            {
                case LoaderCompatMode.Off: return "off";
                case LoaderCompatMode.Report: return "report";
                case LoaderCompatMode.PatchFile: return "patch";
                default: return "?(" + (int)m + ")";
            }
        }

        




        public static bool ApplyFeaturesJson(string jsonText)
        {
            string raw = ExtractJsonString(jsonText, FeaturesJsonKey);
            if (raw == null) return false;
            LoaderCompatMode m;
            if (!TryParseMode(raw, out m))
            {
                Emit("[bus][compat] " + FeaturesJsonKey + "=\"" + raw + "\" 不是 off|report|patch ⇒ 忽略（按下一层/默认 report）");
                return false;
            }
            Mode = m;
            return true;
        }

        
        internal static string ExtractJsonString(string json, string key)
        {
            if (json == null || string.IsNullOrEmpty(key)) return null;
            string quotedKey = "\"" + key + "\"";
            int i = json.IndexOf(quotedKey, StringComparison.Ordinal);
            if (i < 0) return null;
            int c = json.IndexOf(':', i + quotedKey.Length);
            if (c < 0) return null;
            
            int p = c + 1;
            while (p < json.Length && (json[p] == ' ' || json[p] == '\t' || json[p] == '\r' || json[p] == '\n')) p++;
            if (p >= json.Length || json[p] != '"') return null;
            int q1 = p;
            int q2 = json.IndexOf('"', q1 + 1);
            if (q2 < 0) return null;
            return json.Substring(q1 + 1, q2 - q1 - 1);
        }

        
        internal static void ResetModeCacheForTests()
        {
            _envRead = false;
            _envMode = null;
            _envWarned = false;
        }

        
        
        

        



        public static LoaderCompatStatus Probe(string gameDir = null)
        {
            var s = new LoaderCompatStatus();
            try
            {
                s.Mode = Mode;
                string dir = string.IsNullOrEmpty(gameDir) ? ResolveGameDir() : gameDir;
                s.GameDir = dir;
                s.GameDirFound = !string.IsNullOrEmpty(dir) && SafeDirectoryExists(dir);

                if (s.GameDirFound)
                {
                    s.VersionDllPath = Path.Combine(dir, "version.dll");
                    s.VersionDllPresent = SafeFileExists(s.VersionDllPath);
                    s.KitLoaderDirPresent = SafeDirectoryExists(Path.Combine(dir, "KitLoader"));
                    s.KitLoaderPresent = s.VersionDllPresent || s.KitLoaderDirPresent;

                    s.DoorstopProxyPresent = SafeFileExists(Path.Combine(dir, "winhttp.dll"));
                    s.DoorstopConfigPresent = SafeFileExists(Path.Combine(dir, "doorstop_config.ini"));
                    s.DoorstopPresent = s.DoorstopProxyPresent || s.DoorstopConfigPresent;

                    if (s.VersionDllPresent)
                    {
                        s.VersionDllSha256 = Sha256OfFile(s.VersionDllPath);
                        s.VersionDllClass = ClassifySha(s.VersionDllSha256);
                        s.VersionDllPatched = BytesShowWallAPatch(ReadWindow(s.VersionDllPath, WallAPatchOffset, 2));
                    }
                    else
                    {
                        s.VersionDllClass = VersionDllClass.Absent;
                    }

                    s.CoreClrBepInEx = BepInExRuntimeVersion(dir);
                    s.CoreClrKitLoader = KitLoaderRuntimeVersion(dir);

                    s.KitLoaderLogPath = Path.Combine(dir, "KitLoader.log");
                    s.KitLoaderLogPresent = SafeFileExists(s.KitLoaderLogPath);
                    if (s.KitLoaderLogPresent) ReadKitLoaderLog(s);
                }
                else
                {
                    s.VersionDllClass = VersionDllClass.Absent;
                }
            }
            catch (Exception e)
            {
                
                s.Error = e.GetType().Name + ": " + e.Message;
            }

            Describe(s);
            return s;
        }

        private static void ReadKitLoaderLog(LoaderCompatStatus s)
        {
            string text = ReadTextBounded(s.KitLoaderLogPath, LogReadLimit);
            if (text == null) return;
            s.LogProxyDll = text.IndexOf(NeedleProxyDll, StringComparison.Ordinal) >= 0;
            s.LogModsRunning = text.IndexOf(NeedleModsRunning, StringComparison.Ordinal) >= 0;
            s.LogWaitingIl2Cpp = text.IndexOf(NeedleWaitingIl2Cpp, StringComparison.Ordinal) >= 0;
            s.LogInlineHooks = text.IndexOf(NeedleInlineHooks, StringComparison.Ordinal) >= 0;
            s.LogLateStartDeferred = text.IndexOf(NeedleLateStartDeferred, StringComparison.Ordinal) >= 0;
            s.LogLateStartFired = text.IndexOf(NeedleLateStartFired, StringComparison.Ordinal) >= 0;
            for (int i = 0; i < NeedlesHostfxrFailed.Length; i++)
                if (text.IndexOf(NeedlesHostfxrFailed[i], StringComparison.Ordinal) >= 0) { s.LogHostfxrFailed = true; break; }
            s.LogFreshness = FreshnessOf(s.KitLoaderLogPath);
        }

        
        
        

        





















        internal static LoaderCompatState DecideState(LoaderCompatStatus s)
        {
            if (s == null) return LoaderCompatState.Unknown;
            if (!s.KitLoaderPresent) return LoaderCompatState.KitLoaderAbsent;
            if (s.VersionDllPresent != s.KitLoaderDirPresent) return LoaderCompatState.KitLoaderIncomplete;
            if (s.LogProxyDll) return LoaderCompatState.WallA;
            if (s.LogHostfxrFailed) return LoaderCompatState.WallB;
            if (s.LogModsRunning)
            {
                if (s.LogFreshness == LogFreshness.Stale) return LoaderCompatState.WallCSuspected;
                return LoaderCompatState.Coexist;
            }
            
            
            
            if (s.LogInlineHooks) return LoaderCompatState.ChainedPending;
            if (s.LogWaitingIl2Cpp) return LoaderCompatState.DoorstopWonSlot;
            
            
            if (s.VersionDllPatched && !IsChained(s.VersionDllClass)) return LoaderCompatState.WallCRisk;
            return LoaderCompatState.Unknown;
        }

        




        internal static bool IsChained(VersionDllClass c)
        {
            return c == VersionDllClass.CGamma || c == VersionDllClass.CGamma2;
        }

        
        internal static bool IsWhitelisted(VersionDllClass c)
        {
            return c == VersionDllClass.Original || c == VersionDllClass.Patched
                || c == VersionDllClass.CGamma || c == VersionDllClass.CGamma2;
        }

        
        internal static void Describe(LoaderCompatStatus s)
        {
            if (s == null) return;
            s.State = DecideState(s);
            
            
            
            s.WallCArmed = s.Mode == LoaderCompatMode.PatchFile
                         || (s.VersionDllPatched && !IsChained(s.VersionDllClass));

            
            s.CanPatch = false;
            s.PatchRefusal = null;
            if (!s.VersionDllPresent) s.PatchRefusal = "没有 version.dll（KitLoader 未安装）";
            else if (IsChained(s.VersionDllClass)) s.PatchRefusal = "盘上是串接版（C-γ/C-γ2：墙 A 已拆 + 内联 hook）⇒ 不是原版、也无需再打";
            else if (s.VersionDllPatched) s.PatchRefusal = "已经打过墙 A 补丁（幂等，不需要再打）";
            else if (s.VersionDllClass != VersionDllClass.Original) s.PatchRefusal = "version.dll 不在白名单（sha256=" + (s.VersionDllSha256 ?? "?") + "）";
            else s.CanPatch = true;

            string head = s.State.ToString() + " ｜ ";
            switch (s.State)
            {
                case LoaderCompatState.KitLoaderAbsent:
                    s.Summary = head + "本机没有 KitLoader（既没有 version.dll 也没有 KitLoader\\ 目录）⇒ 没有共存问题，BepInEx 与插件独占。";
                    s.Advice = "无需处理。若要装 KitLoader，要知道它和 BepInEx 现在不能同时生效（见 Env：off/report/patch 三档）。";
                    break;

                case LoaderCompatState.KitLoaderIncomplete:
                    s.Summary = head + "KitLoader 装了一半：" + (s.VersionDllPresent ? "只有 version.dll，没有 KitLoader\\ 目录" : "只有 KitLoader\\ 目录，没有 version.dll")
                              + " ⇒ 它起不来（或起不来一半）。";
                    s.Advice = "重装一份完整的 KitLoader，或把它删干净（不要留半份在游戏目录里）。";
                    break;

                case LoaderCompatState.WallA:
                    s.Summary = head + "墙 A 命中：KitLoader 的 version.dll 发现游戏目录里还有另一个 loader 的代理 DLL"
                              + (s.DoorstopProxyPresent ? "（winhttp.dll = BepInEx/Doorstop）" : "")
                              + " ⇒ 它**主动关闭**，StoryMod 一个都不会加载（日志里有一行 Another loader's proxy DLL…）。这是 BepInEx 与 KitLoader 同时装在游戏目录里的**必然结果**，不是崩溃。";
                    s.Advice = "三选一（都已知代价）：① 现在这样就够 —— BepInEx 正常，但 StoryMod 不加载；"
                             + "② 要用 StoryMod ⇒ 别用 BepInEx（换成另一份只装 KitLoader 的游戏目录）；"
                             + "③ 实验性：把档位设成 patch 打掉墙 A（2 字节）—— 但那只拆墙 A、**不拆墙 C**，"
                             + "打完之后下次启动 KitLoader 会抢到 UnityPlayer 的 GetProcAddress 槽 ⇒ **BepInEx 与全部插件静默不启动**。";
                    break;

                case LoaderCompatState.WallB:
                    s.Summary = head + "墙 B 命中：KitLoader 的 .NET 没起来（KitLoader.log 里有 hostfxr 失败那行，"
                              + "如 .NET did not start (hostfxr 0x…)/hostfxr.dll did not load）。";
                    s.Advice = "把 KitLoader.log 里那行 hostfxr 0x… 发回来（那是唯一能定论的证据）；"
                             + "在那之前不要动 version.dll（墙 A 还在，至少 BepInEx 是好的）。";
                    break;

                case LoaderCompatState.DoorstopWonSlot:
                    s.Summary = head + "KitLoader 的 GetProcAddress 监视装上了（日志有 Waiting for IL2CPP），但从未收到 il2cpp_init"
                              + " ⇒ 那个 UnityPlayer 的 IAT 槽多半被另一家抢到了（Doorstop）。";
                    s.Advice = "这状态下 KitLoader 不会加载任何 mod。要 StoryMod ⇒ 走「一份游戏只装一个 loader」；"
                             + "别去打墙 A（那只会把赢家换成 KitLoader ⇒ BepInEx 静默）。";
                    break;

                case LoaderCompatState.Coexist:
                    s.Summary = head + "共存成立：KitLoader.log 里有 Mods are running.，而本轮 BepInEx 与 PatchBus 也在跑 ⇒ 两家同一个进程里都起来了。"
                              + (s.LogFreshness == LogFreshness.Unknown ? "（日志时间不可判，无法确认那份日志就是本轮写的。）" : "");
                    s.Advice = "两家都跑起来了 —— 这就是真共存（C-γ2 串接版下也是正常结局；真机 2026-12-20 17:17 那一轮已实测："
                             + "Mods are running. + BepInEx 7 个插件全加载 + 无崩溃）。接着看稳定性：双 CLR / 双 Harmony 的长期共存没长期跑过；"
                             + "若之后崩溃/静默，把 BepInEx\\LogOutput.log 与 KitLoader.log 一起发回来。";
                    break;

                case LoaderCompatState.ChainedPending:
                    s.Summary = head + "串接版（C-γ/C-γ2）已装：KitLoader.log 里有 IL2CPP inline hooks installed"
                              + (s.LogLateStartFired ? "，late start (deferred) fired. 已经出现" :
                                 (s.LogLateStartDeferred ? "，late start 已延迟（等下一次 il2cpp_runtime_invoke）" : ""))
                              + "，但还没到 Mods are running. ⇒ KitLoader 正在起 mods（真机实测这一步要 ~19 秒）"
                              + " ⇒ 本插件会延迟重判（判到 Coexist 就停）。";
                    s.Advice = "等几秒：后面会有一行 `state=Coexist（重判 n/N）`（只在状态改变时打，最多 30 次 / 每 2 秒一次）。"
                             + "若一直没等到 `Mods are running.`，把 KitLoader.log 的最后 20 行发回来。"
                             + "此刻**不要**再去打墙 A：盘上的 version.dll 已经是串接版（墙 A 已拆）。";
                    break;

                case LoaderCompatState.WallCSuspected:
                    s.Summary = head + "墙 C 疑似（上一轮）：KitLoader.log 里有 Mods are running.，但那份日志**不是本轮**写的"
                              + " ⇒ 上一轮 KitLoader 赢到了 il2cpp_init，而那一轮 BepInEx 很可能被挡掉了（Doorstop 的 CAS 抢不到 IAT 槽）。";
                    s.Advice = "看 BepInEx\\LogOutput.log 在那一轮有没有内容可以坐实。"
                             + "要真共存 ⇒ 换成 C-γ2 串接版 version.dll（sha256=e78702bf…dfdb43ae，2026-12-20 真机实测可共存）；"
                             + "在那之前请走「一份游戏只装一个 loader」。";
                    break;

                case LoaderCompatState.WallCRisk:
                    s.Summary = head + "墙 C 已武装：盘上 version.dll 是**已打过墙 A 补丁**的那份（sha256=a7160dc0…）"
                              + " ⇒ 下一次启动 KitLoader 会抢到 UnityPlayer 的 GetProcAddress 槽，Doorstop 装不上 ⇒ **BepInEx 与全部插件静默不启动**。";
                    s.Advice = "把 version.dll 换回原版（sha256=bf37a82d…，或删掉它）即可把 BepInEx 救回来 —— 这不需要我们帮忙，"
                             + "手工替换/删除就行；要 StoryMod 请另开一份只装 KitLoader 的游戏目录。";
                    break;

                default:
                    s.Summary = head + "判不出来：KitLoader 在盘上，但 KitLoader.log "
                              + (s.KitLoaderLogPresent ? "里没有任何关键行" : "不存在")
                              + " ⇒ 它这一轮大概没跑到（或从没启动过）。";
                    s.Advice = "启动一次游戏再看这份日志；若日志仍无关键行，把 KitLoader\\ 与 version.dll 的清单发回来。";
                    break;
            }
            if (!string.IsNullOrEmpty(s.Error))
                s.Summary = s.Summary + "（探测出错：" + s.Error + "）";
        }

        
        
        

        









        public static string Report(string gameDir = null)
        {
            LoaderCompatMode mode = Mode;
            if (mode == LoaderCompatMode.Off)
            {
                string off = "[bus][compat] mode=off（不探测：不读任何文件）";
                Emit(off);
                return off;
            }

            LoaderCompatStatus s = Probe(gameDir);
            List<string> lines = BuildReportLines(s);
            for (int i = 0; i < lines.Count; i++) Emit(lines[i]);

            
            
            
            
            if (OpenRejudgeWindow(s.GameDir, s.State))
            {
                string pendingLine = RejudgePendingLine();
                Emit(pendingLine);
                lines.Add(pendingLine);
            }
            return string.Join("\n", lines.ToArray());
        }

        
        internal static List<string> BuildReportLines(LoaderCompatStatus s)
        {
            var lines = new List<string>();
            if (s == null) return lines;

            lines.Add("[bus][compat] mode=" + ModeName(s.Mode) + "（只读探测；本功能默认不改盘）");
            lines.Add("[bus][compat] " + s.OneLine()
                      + " ｜ game=" + (string.IsNullOrEmpty(s.GameDir) ? "<探不到>" : s.GameDir)
                      + " ｜ version.dll sha256=" + (s.VersionDllSha256 ?? "<无>")
                      + (IsWhitelisted(s.VersionDllClass)
                          ? (IsChained(s.VersionDllClass) ? "（命中白名单：串接版）" : "（命中白名单）")
                          : (s.VersionDllPresent ? "（**不在白名单** ⇒ 拒打）" : "")));

            if (s.KitLoaderLogPresent)
            {
                lines.Add("[bus][compat] kitloader.log=found " + s.LogFreshness
                          + " ｜ proxy-dll=" + YesNo(s.LogProxyDll)
                          + " mods-running=" + YesNo(s.LogModsRunning)
                          + " hostfxr-failed=" + YesNo(s.LogHostfxrFailed)
                          + " waiting-il2cpp=" + YesNo(s.LogWaitingIl2Cpp)
                          + " inline-hooks=" + YesNo(s.LogInlineHooks)
                          + " late-start=" + (s.LogLateStartFired ? "fired" : (s.LogLateStartDeferred ? "deferred" : "no")));
            }
            else
            {
                lines.Add("[bus][compat] kitloader.log=" + (s.GameDirFound ? "未找到" : "游戏目录探不到 ⇒ 未读"));
            }

            lines.Add("[bus][compat] state=" + s.State + " ｜ 结论：" + s.Summary);
            lines.Add("[bus][compat] 指引：" + s.Advice);
            if (s.WallCArmed)
            {
                lines.Add("[bus][compat] 警告：两家都改 UnityPlayer 的 GetProcAddress IAT 槽；只打墙 A 会让 BepInEx 不启动"
                          + "（KitLoader 的无条件写先占了槽 ⇒ Doorstop 的 CAS 装不上 ⇒ 插件全静默）。"
                          + " 依据：Oikonomia\\docs\\研究-补丁共存KitLoader与BepInEx-20261219.md §3");
            }
            return lines;
        }

        private static string YesNo(bool b) { return b ? "yes" : "no"; }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal static int RejudgeIntervalMs = 2000;

        
        internal static int RejudgeMaxAttempts = 30;

        private static bool _rejudgeOpen;
        private static string _rejudgeGameDir;
        private static int _rejudgeTries;
        private static long _rejudgeNextDueMs;
        private static LoaderCompatState _rejudgeLastState;

        
        public static bool RejudgePending { get { return _rejudgeOpen; } }

        
        public static int RejudgeAttempts { get { return _rejudgeTries; } }

        
        private static long NowMs() { return Environment.TickCount64; }

        








        public static bool OpenRejudgeWindow(string gameDir, LoaderCompatState initialState)
        {
            _rejudgeOpen = false;
            _rejudgeGameDir = gameDir;
            _rejudgeTries = 0;
            _rejudgeLastState = initialState;
            _rejudgeNextDueMs = NowMs() + (RejudgeIntervalMs > 0 ? RejudgeIntervalMs : 0);
            if (Mode == LoaderCompatMode.Off) return false;
            if (initialState == LoaderCompatState.Coexist) return false;
            if (initialState == LoaderCompatState.KitLoaderAbsent) return false;
            _rejudgeOpen = true;
            return true;
        }

        
        internal static void RejudgeResetForTests()
        {
            _rejudgeOpen = false;
            _rejudgeGameDir = null;
            _rejudgeTries = 0;
            _rejudgeNextDueMs = 0;
            _rejudgeLastState = LoaderCompatState.Unknown;
        }

        








        public static bool RejudgeTick()
        {
            if (!_rejudgeOpen) return false;
            if (Mode == LoaderCompatMode.Off) { _rejudgeOpen = false; return false; }

            long now = NowMs();
            if (now < _rejudgeNextDueMs) return true;   

            _rejudgeNextDueMs = now + (RejudgeIntervalMs > 0 ? RejudgeIntervalMs : 0);
            _rejudgeTries++;

            LoaderCompatStatus s = Probe(_rejudgeGameDir);
            if (s.State != _rejudgeLastState)
            {
                _rejudgeLastState = s.State;
                Emit(RejudgeLine(s));
            }

            if (s.State == LoaderCompatState.Coexist) { _rejudgeOpen = false; return false; }
            if (_rejudgeTries >= RejudgeMaxAttempts) { _rejudgeOpen = false; return false; }
            return true;
        }

        
        internal static string RejudgeLine(LoaderCompatStatus s)
        {
            return "[bus][compat] state=" + s.State + "（重判 " + _rejudgeTries + "/" + RejudgeMaxAttempts
                 + "）｜ 结论：" + s.Summary + " ｜ 指引：" + s.Advice;
        }

        
        internal static string RejudgePendingLine()
        {
            return "[bus][compat] 延迟重判已排队：每 " + RejudgeIntervalMs + " ms 重探一次，最多 " + RejudgeMaxAttempts
                 + " 次；只在 state 改变时再打一行（判到 Coexist 就停）"
                 + " —— 因为 Load() 那一刻 KitLoader 还没到 Mods are running.（真机 2026-12-20 17:17 实测晚 ~19.5 秒）";
        }

        
        
        

        



















        public static PatchResult EnsureVersionDllPatched(bool dryRun = true, string gameDir = null)
        {
            var r = new PatchResult();
            LoaderCompatMode mode = Mode;

            if (mode != LoaderCompatMode.PatchFile)
            {
                r.Outcome = PatchOutcome.NotAttempted;
                r.Message = "[bus][compat] patch: 跳过（mode=" + ModeName(mode) + "；只有 mode=patch 才会写盘）";
                Emit(r.Message);
                return r;
            }

            
            Emit("[bus][compat] 警告：两家都改 UnityPlayer 的 GetProcAddress IAT 槽；只打墙 A 会让 BepInEx 不启动"
               + "（KitLoader 的无条件写先占了槽 ⇒ Doorstop 的 CAS 装不上 ⇒ 插件全静默）");

            LoaderCompatStatus s = Probe(gameDir);
            r.VersionDllPath = s.VersionDllPath;
            r.ShaBefore = s.VersionDllSha256;

            if (!s.VersionDllPresent)
            {
                r.Outcome = PatchOutcome.Refused;
                r.Message = "[bus][compat] 拒绝打补丁：没有 version.dll（KitLoader 未安装，或游戏目录探不到：" + (s.GameDir ?? "<null>") + "）";
                Emit(r.Message);
                throw new InvalidOperationException(r.Message);
            }

            if (s.VersionDllPatched)
            {
                r.Outcome = PatchOutcome.AlreadyPatched;
                r.ShaAfter = s.VersionDllSha256;
                r.Message = IsChained(s.VersionDllClass)
                    ? "[bus][compat] 盘上是串接版 version.dll（" + LoaderCompatStatus.VersionDllClassToText(s.VersionDllClass)
                      + "，off 0x16D5 已是 90 90，sha256=" + s.VersionDllSha256 + "）⇒ 无需再打（幂等跳过）"
                    : "[bus][compat] version.dll 已打过墙 A 补丁（off 0x16D5 == 90 90，sha256=" + s.VersionDllSha256 + "）⇒ 幂等跳过";
                Emit(r.Message);
                return r;
            }

            if (s.VersionDllClass != VersionDllClass.Original)
            {
                
                r.Outcome = PatchOutcome.Refused;
                r.Message = "[bus][compat] version.dll sha256=" + (s.VersionDllSha256 ?? "<读不到>")
                          + " 不在白名单；拒绝打补丁（本版只认 " + _shaOriginal + "）";
                Emit(r.Message);
                throw new InvalidOperationException(r.Message
                    + " ｜ 处置：把 KitLoader 换回白名单里那一版（version.dll 66,048 B），或把本功能设成 report（默认）只做探测。");
            }

            if (dryRun)
            {
                r.Outcome = PatchOutcome.DryRunOk;
                r.Message = "[bus][compat] dryRun：version.dll 命中白名单且未打过 ⇒ **会**改 off 0x16D5 的 74 72 → 90 90（本次未写）";
                Emit(r.Message);
                return r;
            }

            
            string target = s.VersionDllPath;
            string shaBefore = s.VersionDllSha256;
            string backup = target + ".bak-" + shaBefore.Substring(0, 8);
            string tmp = target + ".tmp";
            try
            {
                byte[] bytes = File.ReadAllBytes(target);
                if (bytes.Length <= WallAPatchOffset + 1)
                {
                    r.Outcome = PatchOutcome.Failed;
                    r.Message = "[bus][compat] 打补丁失败：version.dll 大小 " + bytes.Length + " 太小（偏移 0x16D5 越界）";
                    Emit(r.Message);
                    return r;
                }
                if (bytes[WallAPatchOffset] != 0x74 || bytes[WallAPatchOffset + 1] != 0x72)
                {
                    
                    r.Outcome = PatchOutcome.Failed;
                    r.Message = "[bus][compat] 打补丁失败：偏移 0x16D5 不是 74 72（是 "
                              + bytes[WallAPatchOffset].ToString("x2") + " " + bytes[WallAPatchOffset + 1].ToString("x2")
                              + "）；文件未改";
                    Emit(r.Message);
                    return r;
                }
                bytes[WallAPatchOffset] = Nop;
                bytes[WallAPatchOffset + 1] = Nop;

                File.WriteAllBytes(tmp, bytes);
                string tmpSha = Sha256OfFile(tmp);
                if (!string.Equals(tmpSha, _shaPatched, StringComparison.OrdinalIgnoreCase))
                {
                    try { File.Delete(tmp); } catch { }
                    r.Outcome = PatchOutcome.Failed;
                    r.Message = "[bus][compat] 打补丁失败：写的 tmp 回读 sha256=" + (tmpSha ?? "<读不到>")
                              + " ≠ 已打白名单 " + _shaPatched + "；原文件未改";
                    Emit(r.Message);
                    return r;
                }

                try { if (File.Exists(backup)) File.Delete(backup); } catch { }
                bool replaced = false;
                try
                {
                    
                    File.Replace(tmp, target, backup, true);
                    replaced = true;
                }
                catch
                {
                    
                    File.Copy(target, backup, true);
                    File.Copy(tmp, target, true);
                    try { File.Delete(tmp); } catch { }
                }

                string after = Sha256OfFile(target);
                r.ShaAfter = after;
                r.BackupPath = backup;
                if (string.Equals(after, _shaPatched, StringComparison.OrdinalIgnoreCase))
                {
                    r.Outcome = PatchOutcome.Patched;
                    r.Written = true;
                    r.Message = "[bus][compat] patched version.dll (off 0x16D5 74 72 → 90 90); backup=" + Path.GetFileName(backup)
                              + " ｜ 下次启动才生效；**记住墙 C**：BepInEx 可能静默不启动，还原 = 把 .bak 改回 version.dll";
                    Emit(r.Message);
                }
                else
                {
                    r.Outcome = PatchOutcome.Failed;
                    r.Message = "[bus][compat] 打补丁失败：写后回读 sha256=" + (after ?? "<读不到>")
                              + " ≠ 已打白名单；备份在 " + Path.GetFileName(backup)
                              + "（replaced=" + replaced + "）";
                    Emit(r.Message);
                }
            }
            catch (Exception e)
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                r.Outcome = PatchOutcome.Failed;
                r.Message = "[bus][compat] 打补丁失败（" + e.GetType().Name + "）：" + e.Message
                          + " ｜ 原文件未动；备份/临时文件请手工清理：" + Path.GetFileName(backup);
                Emit(r.Message);
            }
            return r;
        }

        
        
        

        
        internal static VersionDllClass ClassifySha(string sha)
        {
            if (string.IsNullOrEmpty(sha)) return VersionDllClass.Unknown;
            if (string.Equals(sha, _shaOriginal, StringComparison.OrdinalIgnoreCase)) return VersionDllClass.Original;
            if (string.Equals(sha, _shaPatched, StringComparison.OrdinalIgnoreCase)) return VersionDllClass.Patched;
            if (string.Equals(sha, _shaCGamma, StringComparison.OrdinalIgnoreCase)) return VersionDllClass.CGamma;
            if (string.Equals(sha, _shaCGamma2, StringComparison.OrdinalIgnoreCase)) return VersionDllClass.CGamma2;
            return VersionDllClass.Unknown;
        }

        
        internal static bool BytesShowWallAPatch(byte[] window)
        {
            return window != null && window.Length >= 2 && window[0] == Nop && window[1] == Nop;
        }

        
        internal static byte[] ReadWindow(string path, int offset, int count)
        {
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    if (fs.Length < (long)offset + count) return new byte[0];
                    fs.Seek(offset, SeekOrigin.Begin);
                    byte[] buf = new byte[count];
                    int read = 0;
                    while (read < count)
                    {
                        int n = fs.Read(buf, read, count - read);
                        if (n <= 0) break;
                        read += n;
                    }
                    if (read == count) return buf;
                    byte[] shrunk = new byte[read];
                    Array.Copy(buf, shrunk, read);
                    return shrunk;
                }
            }
            catch { return new byte[0]; }
        }

        
        internal static string Sha256OfFile(string path)
        {
            try
            {
                using (var sha = SHA256.Create())
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    byte[] h = sha.ComputeHash(fs);
                    var sb = new StringBuilder(64);
                    for (int i = 0; i < h.Length; i++) sb.Append(h[i].ToString("x2"));
                    return sb.ToString();
                }
            }
            catch { return null; }
        }

        
        internal static LogFreshness FreshnessOf(string logPath)
        {
            try
            {
                DateTime written = File.GetLastWriteTime(logPath);
                DateTime started;
                try { started = Process.GetCurrentProcess().StartTime; }
                catch { return LogFreshness.Unknown; }
                if (started == DateTime.MinValue) return LogFreshness.Unknown;
                return written >= started.AddSeconds(-5) ? LogFreshness.Fresh : LogFreshness.Stale;
            }
            catch { return LogFreshness.Unknown; }
        }

        
        
        

        
        internal static string ResolveGameDir()
        {
            try
            {
                Process p = Process.GetCurrentProcess();
                System.Diagnostics.ProcessModule mod = p.MainModule;
                if (mod != null && !string.IsNullOrEmpty(mod.FileName))
                {
                    string d = Path.GetDirectoryName(mod.FileName);
                    if (!string.IsNullOrEmpty(d) && LooksLikeGameDir(d)) return d;
                }
            }
            catch { }

            try
            {
                string d = AppContext.BaseDirectory;
                for (int i = 0; i < 8 && !string.IsNullOrEmpty(d); i++)
                {
                    if (LooksLikeGameDir(d)) return d;
                    string parent = Path.GetDirectoryName(d.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                    if (string.IsNullOrEmpty(parent) || parent == d) break;
                    d = parent;
                }
            }
            catch { }

            try { return Environment.CurrentDirectory; } catch { }
            return null;
        }

        private static bool LooksLikeGameDir(string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(dir)) return false;
                return File.Exists(Path.Combine(dir, "UnityPlayer.dll"))
                    || File.Exists(Path.Combine(dir, "GameAssembly.dll"))
                    || File.Exists(Path.Combine(dir, "Suzerain.exe"));
            }
            catch { return false; }
        }

        






        internal static string BepInExRuntimeVersion(string gameDir)
        {
            try
            {
                string deps = Path.Combine(gameDir, "dotnet", "Microsoft.NETCore.App.deps.json");
                string text = ReadTextBounded(deps, 512 * 1024);
                if (text != null)
                {
                    const string marker = "Microsoft.NETCore.App.Runtime.win-x64/";
                    int i = text.IndexOf(marker, StringComparison.Ordinal);
                    if (i >= 0)
                    {
                        int s = i + marker.Length;
                        int e = s;
                        while (e < text.Length && (char.IsDigit(text[e]) || text[e] == '.')) e++;
                        if (e > s) return text.Substring(s, e - s);
                    }
                }
            }
            catch { }
            return ShortVersion(FileVersionOf(Path.Combine(gameDir, "dotnet", "coreclr.dll")));
        }

        





        internal static string KitLoaderRuntimeVersion(string gameDir)
        {
            try
            {
                string shared = Path.Combine(gameDir, "KitLoader", "dotnet", "shared", "Microsoft.NETCore.App");
                if (Directory.Exists(shared))
                {
                    string[] dirs = Directory.GetDirectories(shared);
                    Array.Sort(dirs);
                    for (int i = dirs.Length - 1; i >= 0; i--)
                    {
                        if (File.Exists(Path.Combine(dirs[i], "coreclr.dll")))
                            return Path.GetFileName(dirs[i]);
                    }
                }
            }
            catch { }
            return ShortVersion(FileVersionOf(FindKitLoaderCoreClr(gameDir)));
        }

        private static string FindKitLoaderCoreClr(string gameDir)
        {
            try
            {
                string flat = Path.Combine(gameDir, "KitLoader", "dotnet", "coreclr.dll");
                if (File.Exists(flat)) return flat;
                string shared = Path.Combine(gameDir, "KitLoader", "dotnet", "shared", "Microsoft.NETCore.App");
                if (Directory.Exists(shared))
                {
                    string[] dirs = Directory.GetDirectories(shared);
                    Array.Sort(dirs);
                    for (int i = dirs.Length - 1; i >= 0; i--)
                    {
                        string p = Path.Combine(dirs[i], "coreclr.dll");
                        if (File.Exists(p)) return p;
                    }
                }
            }
            catch { }
            return null;
        }

        private static string FileVersionOf(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
                FileVersionInfo vi = FileVersionInfo.GetVersionInfo(path);
                if (vi == null) return null;
                return !string.IsNullOrEmpty(vi.FileVersion) ? vi.FileVersion : vi.ProductVersion;
            }
            catch { return null; }
        }

        




        internal static string ShortVersion(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            string t = v.Trim();
            int sp = t.IndexOfAny(new[] { ' ', '\t', '@' });
            if (sp > 0) t = t.Substring(0, sp);
            t = t.Replace(',', '.');
            string[] parts = t.Split('.');
            if (parts.Length >= 3) return parts[0] + "." + parts[1] + "." + parts[2];
            return t.Length == 0 ? null : t;
        }

        private static bool SafeFileExists(string path)
        {
            try { return !string.IsNullOrEmpty(path) && File.Exists(path); } catch { return false; }
        }

        private static bool SafeDirectoryExists(string path)
        {
            try { return !string.IsNullOrEmpty(path) && Directory.Exists(path); } catch { return false; }
        }

        
        internal static string ReadTextBounded(string path, int maxBytes)
        {
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    long len = fs.Length;
                    long start = Math.Max(0L, len - maxBytes);
                    fs.Seek(start, SeekOrigin.Begin);
                    byte[] buf = new byte[len - start];
                    int read = 0;
                    while (read < buf.Length)
                    {
                        int n = fs.Read(buf, read, buf.Length - read);
                        if (n <= 0) break;
                        read += n;
                    }
                    return Encoding.UTF8.GetString(buf, 0, read);
                }
            }
            catch { return null; }
        }

        
        private static void Emit(string line)
        {
            try { PatchBus.EmitLine(line); } catch { }
        }
    }
}
