




























using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Suzerain.PatchBus;

internal static class Program
{
    private static int _pass, _fail;
    private static readonly List<string> BusLog = new List<string>();

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label
                          + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static void Section(string t)
    {
        Console.WriteLine();
        Console.WriteLine("── " + t + " ──");
    }

    
    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("══════ LoaderCompat：探测 / 状态机 / 白名单 / mode 解析 ══════");

        
        PatchBus.Configure(null, line => { try { BusLog.Add(line); } catch { } });

        
        
        
        string tmpRoot = Path.Combine(AppContext.BaseDirectory, "lc-fixture-" + Guid.NewGuid().ToString("N").Substring(0, 8));
        Directory.CreateDirectory(tmpRoot);
        try
        {
            TestParseMode();
            TestEnv();
            TestJsonAndPrecedence();
            TestWhitelist();
            TestWallABytes();
            TestDecideState();
            TestCGammaAndChained(tmpRoot);
            TestProbeFilesystem(tmpRoot);
            TestPatchGuards(tmpRoot);
            TestReportLines(tmpRoot);
            TestCoreClrVersions(tmpRoot);
            TestEveryStateHasAdvice();
            TestRejudge(tmpRoot);
        }
        finally
        {
            try { Directory.Delete(tmpRoot, true); } catch { }
            try { Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null); } catch { }
        }

        Console.WriteLine();
        Console.WriteLine("═══ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ═══");
        return _fail == 0 ? 0 : 1;
    }

    
    private static void TestParseMode()
    {
        Section("① TryParseMode：只认 off / report / patch 三个字面量");

        ParseOk("off", LoaderCompatMode.Off, "小写 off");
        ParseOk("report", LoaderCompatMode.Report, "小写 report");
        ParseOk("patch", LoaderCompatMode.PatchFile, "小写 patch → PatchFile");
        ParseOk("OFF", LoaderCompatMode.Off, "大写 OFF");
        ParseOk("RePort", LoaderCompatMode.Report, "混合大小写 RePort");
        ParseOk("  patch  ", LoaderCompatMode.PatchFile, "首尾空白");
        ParseOk("patch\r\n", LoaderCompatMode.PatchFile, "行尾换行（配置文件常见）");

        ParseBad("", "空串");
        ParseBad("   ", "全空白");
        ParseBad(null, "null");
        ParseBad("patched", "错拼 patched（不许猜）");
        ParseBad("patchfile", "枚举名不是字面量：patchfile 必须拒绝");
        ParseBad("2", "数字不接受");
        ParseBad("yes", "yes 不接受");
        ParseBad("report,patch", "不接受并列值");
    }

    private static void ParseOk(string raw, LoaderCompatMode want, string label)
    {
        LoaderCompatMode got;
        bool ok = LoaderCompat.TryParseMode(raw, out got);
        Check(ok && got == want, "TryParseMode 接受 «" + (raw ?? "<null>") + "» → " + want, label);
    }

    private static void ParseBad(string raw, string label)
    {
        LoaderCompatMode got;
        bool ok = LoaderCompat.TryParseMode(raw, out got);
        Check(!ok, "TryParseMode 拒绝 «" + (raw ?? "<null>") + "»", label + "｜got=" + got);
    }

    
    private static void TestEnv()
    {
        Section("② 环境变量 SUIZERAIN_PATCHBUS_KITLOADER_COMPAT");

        string saved = Environment.GetEnvironmentVariable(LoaderCompat.EnvVarName);
        try
        {
            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, "patch");
            Check(LoaderCompat.ReadEnvMode() == LoaderCompatMode.PatchFile, "env=patch ⇒ PatchFile");

            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, "OFF");
            Check(LoaderCompat.ReadEnvMode() == LoaderCompatMode.Off, "env=OFF ⇒ Off（大小写不敏感）");

            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, "report");
            Check(LoaderCompat.ReadEnvMode() == LoaderCompatMode.Report, "env=report ⇒ Report");

            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, "bogus");
            Check(LoaderCompat.ReadEnvMode() == null, "env=bogus ⇒ null（非法值不猜，回落下一层）");

            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, "");
            Check(LoaderCompat.ReadEnvMode() == null, "env=空串 ⇒ null");

            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null);
            Check(LoaderCompat.ReadEnvMode() == null, "env 未设 ⇒ null");
        }
        finally
        {
            Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, saved);
        }
        Check(LoaderCompat.EnvVarName == "SUIZERAIN_PATCHBUS_KITLOADER_COMPAT",
            "环境变量名逐字 = SUIZERAIN_PATCHBUS_KITLOADER_COMPAT", LoaderCompat.EnvVarName);
    }

    
    private static void TestJsonAndPrecedence()
    {
        Section("③ features.json 的 \"kitLoaderCompat\" 取值 + 三层优先级");

        string real = "{\"schema\":1,\"plugin\":\"Oikonomia\",\"version\":\"9.9.9\","
                    + "\"features\":[\"ourDecrees\",\"ceMoved\"],"
                    + "\"kitLoaderCompat\":\"report\","
                    + "\"note\":\"dll 版本与此处 version 必须一致\"}";
        Check(LoaderCompat.ExtractJsonString(real, "kitLoaderCompat") == "report", "取到 kitLoaderCompat=report");
        Check(LoaderCompat.ExtractJsonString(real, "version") == "9.9.9", "同名取值不受影响（version 仍取得到）");
        Check(LoaderCompat.ExtractJsonString(real, "nope") == null, "缺键 ⇒ null");
        Check(LoaderCompat.ExtractJsonString("{\"kitLoaderCompat\" : \"patch\"}", "kitLoaderCompat") == "patch",
            "冒号后有空格（本仓 JSON 的老坑）");
        Check(LoaderCompat.ExtractJsonString("{\"kitLoaderCompat\":\"\"}", "kitLoaderCompat") == "", "空值 ⇒ 空串（不是 null）");
        Check(LoaderCompat.ExtractJsonString("{\"kitLoaderCompat\": 5}", "kitLoaderCompat") == null, "非字符串值 ⇒ null");
        Check(LoaderCompat.ExtractJsonString("不是 JSON", "kitLoaderCompat") == null, "非 JSON ⇒ null");
        Check(LoaderCompat.ExtractJsonString(null, "kitLoaderCompat") == null, "null 文本 ⇒ null");

        
        Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null);
        LoaderCompat.ResetModeCacheForTests();
        LoaderCompat.Mode = LoaderCompatMode.Report;
        Check(LoaderCompat.ApplyFeaturesJson("{\"kitLoaderCompat\":\"off\"}") == true, "ApplyFeaturesJson(off) ⇒ true");
        Check(LoaderCompat.Mode == LoaderCompatMode.Off, "⇒ Mode 变成 Off");
        Check(LoaderCompat.ApplyFeaturesJson("{\"kitLoaderCompat\":\"bogus\"}") == false, "乱值 ⇒ false（不改档）");
        Check(LoaderCompat.Mode == LoaderCompatMode.Off, "⇒ Mode 保持 Off（乱值不许把档改掉）");
        Check(LoaderCompat.ApplyFeaturesJson("{\"version\":\"1\"}") == false, "缺键 ⇒ false");
        Check(LoaderCompat.Mode == LoaderCompatMode.Off, "⇒ Mode 仍 Off");
        Check(LoaderCompat.ApplyFeaturesJson(null) == false, "null ⇒ false");

        
        Check(LoaderCompat.ResolveMode(LoaderCompatMode.PatchFile, LoaderCompatMode.Off) == LoaderCompatMode.PatchFile,
            "优先级：env(patch) 压过 显式(off)");
        Check(LoaderCompat.ResolveMode(null, LoaderCompatMode.Off) == LoaderCompatMode.Off,
            "env 未设 ⇒ 显式(off)");
        Check(LoaderCompat.ResolveMode(null, null) == LoaderCompatMode.Report,
            "两层都未设 ⇒ 默认 Report（**只读探测**）");

        
        Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, "patch");
        LoaderCompat.ResetModeCacheForTests();
        LoaderCompat.Mode = LoaderCompatMode.Off;
        Check(LoaderCompat.Mode == LoaderCompatMode.PatchFile, "Mode 属性同样：env 最高");
        Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null);
        LoaderCompat.ResetModeCacheForTests();
        LoaderCompat.Mode = LoaderCompatMode.Report;
        Check(LoaderCompat.Mode == LoaderCompatMode.Report, "env 清掉后回到显式值（Report）");
    }

    
    private static void TestWhitelist()
    {
        Section("④ version.dll 的 sha256 白名单（agent-62 实测的两个值）");

        Check(LoaderCompat.VersionDllSha256Original
              == "bf37a82d4bb7836de1b104ae71f88ebaa7201a4c6549414ce425c7ad905de4c1",
            "原版白名单常量 = agent-62 实测值", LoaderCompat.VersionDllSha256Original);
        Check(LoaderCompat.VersionDllSha256Patched
              == "a7160dc0546233351031a3ef1ce4e0d331a7ab00447bfab03aa50aaf6a750a89",
            "已打白名单常量 = agent-62 实测值", LoaderCompat.VersionDllSha256Patched);

        Check(LoaderCompat.ClassifySha(LoaderCompat.VersionDllSha256Original) == VersionDllClass.Original, "原版 ⇒ Original");
        Check(LoaderCompat.ClassifySha(LoaderCompat.VersionDllSha256Patched) == VersionDllClass.Patched, "已打 ⇒ Patched");
        Check(LoaderCompat.ClassifySha(LoaderCompat.VersionDllSha256Original.ToUpperInvariant()) == VersionDllClass.Original,
            "大写 hex 同样认（大小写不敏感）");

        
        
        const string CGammaSha = "583807328c551a7c6678244ef2d069e3e09cefb63e1132b6fb11cdcb2415b52f";
        const string CGamma2Sha = "e78702bf64f9edd245153c82d8140f8a1ddcee08dbdf43ee45acc874dfdb43ae";
        Check(LoaderCompat.ClassifySha(CGammaSha) != VersionDllClass.Unknown,
            "C-γ 的 sha ⇒ 必须被认出（不是 unknown）", LoaderCompat.ClassifySha(CGammaSha).ToString());
        Check(LoaderCompat.ClassifySha(CGamma2Sha) != VersionDllClass.Unknown,
            "C-γ2 的 sha ⇒ 必须被认出（不是 unknown）", LoaderCompat.ClassifySha(CGamma2Sha).ToString());
        Check(LoaderCompat.ClassifySha("0000000000000000000000000000000000000000000000000000000000000000")
              == VersionDllClass.Unknown, "另一个 sha ⇒ Unknown");
        Check(LoaderCompat.ClassifySha(LoaderCompat.VersionDllSha256Original.Substring(0, 63))
              == VersionDllClass.Unknown, "少一位 ⇒ Unknown（不做前缀匹配）");
        Check(LoaderCompat.ClassifySha(null) == VersionDllClass.Unknown, "null ⇒ Unknown");
        Check(LoaderCompat.ClassifySha("") == VersionDllClass.Unknown, "空串 ⇒ Unknown");
        Check(LoaderCompat.ClassifySha("bf37a82d") == VersionDllClass.Unknown, "只有前 8 位 ⇒ Unknown（不是前缀匹配）");
    }

    
    private static void TestWallABytes()
    {
        Section("⑤ 墙 A 的字节判据（偏移 0x16D5：74 72 → 90 90）");

        Check(LoaderCompat.WallAPatchOffset == 0x16D5, "偏移常量 = 0x16D5", "0x" + LoaderCompat.WallAPatchOffset.ToString("X"));

        Check(LoaderCompat.BytesShowWallAPatch(new byte[] { 0x74, 0x72 }) == false, "74 72 ⇒ 未打");
        Check(LoaderCompat.BytesShowWallAPatch(new byte[] { 0x90, 0x90 }) == true, "90 90 ⇒ 已打");
        Check(LoaderCompat.BytesShowWallAPatch(new byte[] { 0x90, 0x72 }) == false, "90 72 ⇒ 未打（半打不算）");
        Check(LoaderCompat.BytesShowWallAPatch(new byte[] { 0x90 }) == false, "只有一个字节 ⇒ 未打（不越界）");
        Check(LoaderCompat.BytesShowWallAPatch(new byte[0]) == false, "空数组 ⇒ 未打");
        Check(LoaderCompat.BytesShowWallAPatch(null) == false, "null ⇒ 未打");

        
        string kit = Path.Combine(RepoRoot(), "archive", "_probe", "agent62", "version_kitsrc.dll");
        if (File.Exists(kit))
        {
            string sha = Sha256File(kit);
            Check(LoaderCompat.ClassifySha(sha) == VersionDllClass.Original, "样本 version_kitsrc.dll 命中 Original 白名单", sha);
            byte[] head = ReadWindow(kit, LoaderCompat.WallAPatchOffset, 2);
            Check(LoaderCompat.BytesShowWallAPatch(head) == false, "样本 version_kitsrc.dll 偏移 0x16D5 是 74 72（未打）");
        }
        string patched = Path.Combine(RepoRoot(), "archive", "_probe", "agent62", "version_patched.dll");
        if (File.Exists(patched))
        {
            string sha = Sha256File(patched);
            Check(LoaderCompat.ClassifySha(sha) == VersionDllClass.Patched, "样本 version_patched.dll 命中 Patched 白名单", sha);
            byte[] head = ReadWindow(patched, LoaderCompat.WallAPatchOffset, 2);
            Check(LoaderCompat.BytesShowWallAPatch(head) == true, "样本 version_patched.dll 偏移 0x16D5 是 90 90（已打）");
        }
    }

    
    private static LoaderCompatStatus Full()
    {
        
        return new LoaderCompatStatus
        {
            GameDir = "X:/fake",
            GameDirFound = true,
            VersionDllPresent = true,
            KitLoaderDirPresent = true,
            KitLoaderPresent = true,
            DoorstopProxyPresent = true,
            DoorstopConfigPresent = true,
            DoorstopPresent = true,
            VersionDllClass = VersionDllClass.Original,
            VersionDllPatched = false,
            KitLoaderLogPresent = true,
            LogFreshness = LogFreshness.Fresh
        };
    }

    private static void TestDecideState()
    {
        Section("⑥ 状态机（9 个状态 + 阴性对照）");

        
        var s = Full(); s.VersionDllPresent = false; s.KitLoaderDirPresent = false; s.KitLoaderPresent = false;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.KitLoaderAbsent, "只有 BepInEx（无 version.dll / KitLoader\\）⇒ KitLoaderAbsent");

        
        s = Full(); s.KitLoaderDirPresent = false;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.KitLoaderIncomplete, "只有 version.dll 没有 KitLoader\\ ⇒ KitLoaderIncomplete");
        s = Full(); s.VersionDllPresent = false;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.KitLoaderIncomplete, "只有 KitLoader\\ 没有 version.dll ⇒ KitLoaderIncomplete");

        
        s = Full(); s.LogProxyDll = true;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.WallA, "日志含 Another loader's proxy DLL ⇒ WallA");
        s = Full(); s.LogProxyDll = false;
        Check(LoaderCompat.DecideState(s) != LoaderCompatState.WallA, "阴性对照：没有那行 ⇒ 不是 WallA");

        
        s = Full(); s.LogHostfxrFailed = true;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.WallB, "日志含 hostfxr 失败行 ⇒ WallB");
        s = Full(); s.LogHostfxrFailed = false;
        Check(LoaderCompat.DecideState(s) != LoaderCompatState.WallB, "阴性对照：没有那行 ⇒ 不是 WallB");

        
        s = Full(); s.LogModsRunning = true; s.LogFreshness = LogFreshness.Fresh;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.Coexist, "日志含 Mods are running. 且是本轮 ⇒ Coexist");
        s = Full(); s.LogModsRunning = true; s.LogFreshness = LogFreshness.Unknown;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.Coexist, "时间不可判 ⇒ 仍判 Coexist（并在文案里注明不可判）");

        
        s = Full(); s.LogModsRunning = true; s.LogFreshness = LogFreshness.Stale;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.WallCSuspected, "Mods are running. 但是上一轮的日志 ⇒ WallCSuspected");
        s = Full(); s.LogModsRunning = false; s.LogFreshness = LogFreshness.Stale;
        Check(LoaderCompat.DecideState(s) != LoaderCompatState.WallCSuspected, "阴性对照：没有 Mods are running. ⇒ 不是 WallCSuspected");

        
        s = Full(); s.LogWaitingIl2Cpp = true;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.DoorstopWonSlot, "Waiting for IL2CPP 但无 Mods are running. ⇒ DoorstopWonSlot");
        s = Full(); s.LogWaitingIl2Cpp = true; s.LogModsRunning = true; s.LogFreshness = LogFreshness.Fresh;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.Coexist, "Waiting + Mods are running. ⇒ Coexist（日志状态优先）");

        
        s = Full(); s.VersionDllClass = VersionDllClass.Patched; s.VersionDllPatched = true;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.WallCRisk, "version.dll 已打墙 A 补丁（无其它证据）⇒ WallCRisk");
        s = Full(); s.VersionDllPatched = false;
        Check(LoaderCompat.DecideState(s) != LoaderCompatState.WallCRisk, "阴性对照：未打 ⇒ 不是 WallCRisk");

        
        s = Full();
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.Unknown, "装全了但日志没有任何关键行 ⇒ Unknown");

        Check(Enum.GetValues(typeof(LoaderCompatState)).Length == 10,
            "LoaderCompatState 共 10 个成员（★2026-12-20 新增 ChainedPending）");
    }

    
    
    private static void TestCGammaAndChained(string root)
    {
        Section("⑫ C-γ / C-γ2 白名单 + 状态机识别（version.dll=Cγ2 ⇒ 不再误报）");

        const string CGammaSha = "583807328c551a7c6678244ef2d069e3e09cefb63e1132b6fb11cdcb2415b52f";
        const string CGamma2Sha = "e78702bf64f9edd245153c82d8140f8a1ddcee08dbdf43ee45acc874dfdb43ae";

        Check(LoaderCompat.VersionDllSha256CGamma == CGammaSha,
            "C-γ 白名单常量 = agent-65 实测值", LoaderCompat.VersionDllSha256CGamma);
        Check(LoaderCompat.VersionDllSha256CGamma2 == CGamma2Sha,
            "C-γ2 白名单常量 = 真机 2026-12-20 17:17 那一份（67,072 B）", LoaderCompat.VersionDllSha256CGamma2);

        Check(LoaderCompat.ClassifySha(CGamma2Sha) == VersionDllClass.CGamma2, "C-γ2 的 sha ⇒ CGamma2");
        Check(LoaderCompat.ClassifySha(CGammaSha) == VersionDllClass.CGamma, "C-γ 的 sha ⇒ CGamma");
        Check(LoaderCompat.ClassifySha(CGamma2Sha.ToUpperInvariant()) == VersionDllClass.CGamma2,
            "C-γ2 的 sha 大写同样认（大小写不敏感）");
        Check(LoaderCompat.ClassifySha(CGamma2Sha.Substring(0, 63)) == VersionDllClass.Unknown,
            "C-γ2 少一位 ⇒ Unknown（不做前缀匹配）");
        Check(LoaderCompatStatus.VersionDllClassToText(VersionDllClass.CGamma2).Contains("Cγ2"),
            "version.dll 归类文案含 Cγ2（日志里能一眼看出）", LoaderCompatStatus.VersionDllClassToText(VersionDllClass.CGamma2));
        Check(LoaderCompatStatus.VersionDllClassToText(VersionDllClass.CGamma2).Contains("version.dll=") == false,
            "归类文案本身不带 version.dll= 前缀（那是 OneLine 的事）");

        
        string cg2 = Path.Combine(RepoRoot(), "archive", "_probe", "agent69", "version_cgamma2.dll");
        if (File.Exists(cg2))
        {
            string sha = Sha256File(cg2);
            Check(sha == CGamma2Sha, "样本 version_cgamma2.dll 的 sha == 白名单常量", sha);
            Check(LoaderCompat.ClassifySha(sha) == VersionDllClass.CGamma2, "样本 ⇒ CGamma2");
            Check(LoaderCompat.BytesShowWallAPatch(ReadWindow(cg2, LoaderCompat.WallAPatchOffset, 2)),
                "样本偏移 0x16D5 是 90 90（墙 A 已拆 —— 所以它带 VersionDllPatched=true）");
        }
        string cg1 = Path.Combine(RepoRoot(), "archive", "_probe", "agent69", "version_cgamma_ref.dll");
        if (File.Exists(cg1))
        {
            string sha1 = Sha256File(cg1);
            Check(LoaderCompat.ClassifySha(sha1) == VersionDllClass.CGamma, "样本 version_cgamma_ref.dll ⇒ CGamma", sha1);
        }

        
        var s = Full();
        s.VersionDllClass = VersionDllClass.CGamma2;
        s.VersionDllPatched = true;
        s.LogWaitingIl2Cpp = true;
        s.LogInlineHooks = true;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.ChainedPending,
            "日志有 IL2CPP inline hooks installed（C-γ2 串接版）⇒ ChainedPending", LoaderCompat.DecideState(s).ToString());

        s.LogModsRunning = true; s.LogFreshness = LogFreshness.Fresh;
        Check(LoaderCompat.DecideState(s) == LoaderCompatState.Coexist,
            "串接版走到 Mods are running. 且本轮 ⇒ Coexist", LoaderCompat.DecideState(s).ToString());

        
        var s0 = Full();
        s0.LogWaitingIl2Cpp = true;
        Check(LoaderCompat.DecideState(s0) == LoaderCompatState.DoorstopWonSlot,
            "阴性对照：Waiting for IL2CPP 但没有 inline hooks 行 ⇒ 仍 DoorstopWonSlot（旧判据保留）");

        
        var s1 = Full();
        s1.LogInlineHooks = true;
        Check(LoaderCompat.DecideState(s1) == LoaderCompatState.ChainedPending,
            "只有 IL2CPP inline hooks installed（没有 Waiting 行）⇒ ChainedPending");

        
        var c2 = Full();
        c2.VersionDllClass = VersionDllClass.CGamma2;
        c2.VersionDllPatched = true;
        LoaderCompat.Describe(c2);
        Check(c2.WallCArmed == false, "C-γ2 ⇒ WallCArmed=false（串接版不是「只打墙 A」）");
        Check(!string.IsNullOrEmpty(c2.PatchRefusal), "C-γ2 ⇒ PatchRefusal 非空（不该再被当成可打）", c2.PatchRefusal);
        Check(c2.CanPatch == false, "C-γ2 ⇒ CanPatch=false");
        Check(LoaderCompat.DecideState(c2) != LoaderCompatState.WallCRisk,
            "C-γ2 + 日志空 ⇒ 不是 WallCRisk（不该说「BepInEx 会静默」）", LoaderCompat.DecideState(c2).ToString());

        
        var p = Full();
        p.VersionDllClass = VersionDllClass.Patched;
        p.VersionDllPatched = true;
        LoaderCompat.Describe(p);
        Check(p.WallCArmed, "只打墙 A（Patched）⇒ WallCArmed=true（旧判据保留）");
        Check(p.State == LoaderCompatState.WallCRisk, "只打墙 A + 日志空 ⇒ WallCRisk（旧判据保留）", p.State.ToString());

        
        var d = Full();
        d.VersionDllClass = VersionDllClass.CGamma2;
        d.VersionDllPatched = true;
        d.LogInlineHooks = true;
        LoaderCompat.Describe(d);
        Check(d.State == LoaderCompatState.ChainedPending, "Describe 复算 ⇒ ChainedPending", d.State.ToString());
        Check(!string.IsNullOrEmpty(d.Summary) && d.Summary.IndexOf("应该", StringComparison.Ordinal) < 0,
            "ChainedPending：Summary 非空且不含「应该」");
        Check(!string.IsNullOrEmpty(d.Advice) && d.Advice.IndexOf("应该", StringComparison.Ordinal) < 0,
            "ChainedPending：Advice 非空且不含「应该」");
    }

    
    private static void TestProbeFilesystem(string root)
    {
        Section("⑦ Probe 真文件系统（合成 fixture）");

        
        string empty = Path.Combine(root, "empty");
        Directory.CreateDirectory(empty);
        var p1 = LoaderCompat.Probe(empty);
        Check(p1.KitLoaderPresent == false, "空目录 ⇒ KitLoaderPresent=false");
        Check(p1.State == LoaderCompatState.KitLoaderAbsent, "⇒ 状态 KitLoaderAbsent", p1.State.ToString());
        Check(p1.DoorstopPresent == false, "空目录 ⇒ DoorstopPresent=false");
        Check(p1.VersionDllSha256 == null, "没有 version.dll ⇒ sha=null");
        Check(p1.GameDirFound, "gameDir 可读");

        
        string fake = Path.Combine(root, "fake");
        Directory.CreateDirectory(fake);
        Directory.CreateDirectory(Path.Combine(fake, "KitLoader"));
        File.WriteAllBytes(Path.Combine(fake, "version.dll"), MakeFakeVersionDll(0x74, 0x72));
        File.WriteAllBytes(Path.Combine(fake, "winhttp.dll"), new byte[16]);
        File.WriteAllText(Path.Combine(fake, "doorstop_config.ini"), "[UnityDoorstop]\nenabled=true\n");
        File.WriteAllText(Path.Combine(fake, "KitLoader.log"),
            "Another loader's proxy DLL is loaded from the game folder; KitLoader stays off so two loaders don't fight.\n");

        var p2 = LoaderCompat.Probe(fake);
        Check(p2.KitLoaderPresent, "version.dll + KitLoader\\ ⇒ KitLoaderPresent");
        Check(p2.DoorstopPresent, "winhttp.dll + doorstop_config.ini ⇒ DoorstopPresent");
        Check(p2.VersionDllSha256 != null && p2.VersionDllSha256.Length == 64, "算了 sha256（64 hex）", p2.VersionDllSha256);
        Check(p2.VersionDllClass == VersionDllClass.Unknown, "合成文件不在白名单 ⇒ Unknown");
        Check(p2.VersionDllPatched == false, "合成文件偏移 0x16D5 = 74 72 ⇒ 未打");
        Check(p2.KitLoaderLogPresent, "KitLoader.log 读到了");
        Check(p2.LogProxyDll, "抓到 Another loader's proxy DLL");
        Check(p2.State == LoaderCompatState.WallA, "⇒ 状态 WallA", p2.State.ToString());
        Check(p2.CanPatch == false, "sha 不在白名单 ⇒ CanPatch=false（拒打）");
        Check(!string.IsNullOrEmpty(p2.PatchRefusal), "拒打理由非空", p2.PatchRefusal);

        
        File.WriteAllText(Path.Combine(fake, "KitLoader.log"),
            ".NET did not start (hostfxr 0x80008094); the game starts without mods.\n");
        var p3 = LoaderCompat.Probe(fake);
        Check(p3.LogHostfxrFailed, "抓到 hostfxr 失败行");
        Check(p3.State == LoaderCompatState.WallB, "⇒ 状态 WallB", p3.State.ToString());

        
        File.WriteAllText(Path.Combine(fake, "KitLoader.log"),
            "Waiting for IL2CPP (watching GetProcAddress calls from winhttp.dll).\n");
        var p4 = LoaderCompat.Probe(fake);
        Check(p4.LogWaitingIl2Cpp, "抓到 Waiting for IL2CPP");
        Check(p4.State == LoaderCompatState.DoorstopWonSlot, "⇒ 状态 DoorstopWonSlot", p4.State.ToString());

        
        File.WriteAllText(Path.Combine(fake, "KitLoader.log"), "Mods are running.\n");
        var p5 = LoaderCompat.Probe(fake);
        Check(p5.LogModsRunning, "抓到 Mods are running.");
        Check(p5.LogFreshness == LogFreshness.Fresh, "刚写的日志 ⇒ Fresh", p5.LogFreshness.ToString());
        Check(p5.State == LoaderCompatState.Coexist, "⇒ 状态 Coexist", p5.State.ToString());

        
        File.SetLastWriteTime(Path.Combine(fake, "KitLoader.log"), DateTime.Now.AddHours(-1));
        var p6 = LoaderCompat.Probe(fake);
        Check(p6.LogFreshness == LogFreshness.Stale, "1 小时前的日志 ⇒ Stale", p6.LogFreshness.ToString());
        Check(p6.State == LoaderCompatState.WallCSuspected, "⇒ 状态 WallCSuspected", p6.State.ToString());

        
        File.Delete(Path.Combine(fake, "KitLoader.log"));
        var p7 = LoaderCompat.Probe(fake);
        Check(p7.KitLoaderLogPresent == false, "删掉日志 ⇒ KitLoaderLogPresent=false");
        Check(p7.State == LoaderCompatState.Unknown, "无日志 ⇒ Unknown", p7.State.ToString());

        
        var p8 = LoaderCompat.Probe(Path.Combine(root, "不存在-" + Guid.NewGuid().ToString("N").Substring(0, 4)));
        Check(p8.GameDirFound == false, "不存在的 gameDir ⇒ GameDirFound=false");
        Check(p8.State == LoaderCompatState.KitLoaderAbsent, "⇒ KitLoaderAbsent（不抛）", p8.State.ToString());

        
        Check(p8.CoreClrBepInEx == null, "没有 dotnet\\coreclr.dll ⇒ CoreClrBepInEx=null");
        Check(p8.CoreClrKitLoader == null, "没有 KitLoader\\dotnet ⇒ CoreClrKitLoader=null");
    }

    
    private static void TestPatchGuards(string root)
    {
        Section("⑧ 写盘边界（默认只读 / 拒打 / dryRun / 真打 / 幂等）");

        string dir = Path.Combine(root, "patch");
        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(Path.Combine(dir, "KitLoader"));
        string dll = Path.Combine(dir, "version.dll");
        byte[] before = MakeFakeVersionDll(0x74, 0x72);
        File.WriteAllBytes(dll, before);

        string shaOrig = Sha256File(dll);
        byte[] patchedBytes = (byte[])before.Clone();
        patchedBytes[0x16D5] = 0x90;
        patchedBytes[0x16D6] = 0x90;
        string shaPatched = Sha256Bytes(patchedBytes);

        
        Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null);
        LoaderCompat.ResetModeCacheForTests();
        LoaderCompat.Mode = LoaderCompatMode.Report;
        var r1 = LoaderCompat.EnsureVersionDllPatched(false, dir);
        Check(r1.Outcome == PatchOutcome.NotAttempted, "mode=report ⇒ NotAttempted", r1.Outcome.ToString());
        Check(!r1.Written, "mode=report ⇒ Written=false");
        Check(BytesEqual(before, File.ReadAllBytes(dll)), "mode=report ⇒ 文件逐字节未变");
        Check(!File.Exists(dll + ".tmp"), "mode=report ⇒ 没有 .tmp 残留");

        
        LoaderCompat.Mode = LoaderCompatMode.PatchFile;
        bool threw = false; string msg = null;
        try { LoaderCompat.EnsureVersionDllPatched(false, dir); }
        catch (InvalidOperationException e) { threw = true; msg = e.Message; }
        Check(threw, "不认的 sha ⇒ 抛 InvalidOperationException");
        Check(msg != null && msg.Contains("不在白名单"), "异常消息含「不在白名单」", Flatten(msg));
        Check(BytesEqual(before, File.ReadAllBytes(dll)), "不认的 sha ⇒ 文件逐字节未变");
        Check(!File.Exists(dll + ".tmp"), "不认的 sha ⇒ 没有 .tmp 残留");

        
        SetPrivate("_shaOriginal", shaOrig);
        SetPrivate("_shaPatched", shaPatched);
        try
        {
            var p = LoaderCompat.Probe(dir);
            Check(p.VersionDllClass == VersionDllClass.Original, "白名单覆盖后：合成文件 ⇒ Original", shaOrig);
            Check(p.CanPatch, "CanPatch=true");

            
            var r2 = LoaderCompat.EnsureVersionDllPatched(true, dir);
            Check(r2.Outcome == PatchOutcome.DryRunOk, "dryRun ⇒ DryRunOk", r2.Outcome.ToString());
            Check(!r2.Written, "dryRun ⇒ Written=false");
            Check(BytesEqual(before, File.ReadAllBytes(dll)), "dryRun ⇒ 文件逐字节未变");

            
            var r3 = LoaderCompat.EnsureVersionDllPatched(false, dir);
            Check(r3.Outcome == PatchOutcome.Patched, "白名单命中 ⇒ Patched", r3.Outcome.ToString() + "｜" + Flatten(r3.Message));
            Check(r3.Written, "Patched ⇒ Written=true");
            byte[] after = File.ReadAllBytes(dll);
            Check(LoaderCompat.BytesShowWallAPatch(ReadWindow(dll, LoaderCompat.WallAPatchOffset, 2)),
                "打后偏移 0x16D5 = 90 90");
            Check(Sha256File(dll) == shaPatched, "打后 sha256 == 白名单里的「已打」值", Sha256File(dll));
            Check(after.Length == before.Length, "文件大小未变（只改 2 字节）", before.Length + " → " + after.Length);
            Check(CountDiffs(before, after) == 2, "整份文件只有 2 个字节变了", CountDiffs(before, after).ToString());
            Check(after[0x16D5] == 0x90 && after[0x16D6] == 0x90, "变的正是 0x16D5/0x16D6");
            string backup = dll + ".bak-" + shaOrig.Substring(0, 8);
            Check(r3.BackupPath == backup, "BackupPath = version.dll.bak-<打前 sha 前 8 位>", r3.BackupPath);
            Check(File.Exists(backup), "备份文件存在", Path.GetFileName(backup));
            Check(Sha256File(backup) == shaOrig, "备份的 sha == 打前 sha（可一键还原）");
            Check(!File.Exists(dll + ".tmp"), "临时文件已清理");

            
            var r4 = LoaderCompat.EnsureVersionDllPatched(false, dir);
            Check(r4.Outcome == PatchOutcome.AlreadyPatched, "再调一次 ⇒ AlreadyPatched（幂等）", r4.Outcome.ToString());
            Check(!r4.Written, "AlreadyPatched ⇒ Written=false");
            Check(Sha256File(dll) == shaPatched, "文件仍是打后的 sha");

            
            File.Delete(Path.Combine(dir, "KitLoader.log"));
            var p2 = LoaderCompat.Probe(dir);
            Check(p2.VersionDllPatched && p2.VersionDllClass == VersionDllClass.Patched, "拷后判据：已打");
            Check(p2.WallCArmed, "WallCArmed=true（已打墙 A ⇒ 下次启动 KitLoader 会抢 IAT）");
            Check(p2.State == LoaderCompatState.WallCRisk, "状态 ⇒ WallCRisk", p2.State.ToString());
        }
        finally
        {
            SetPrivate("_shaOriginal", LoaderCompat.VersionDllSha256Original);
            SetPrivate("_shaPatched", LoaderCompat.VersionDllSha256Patched);
            LoaderCompat.Mode = LoaderCompatMode.Report;
        }
    }

    
    private static void TestReportLines(string root)
    {
        Section("⑨ 报告日志（[bus][compat] + 指引 + 墙 C 警告）");

        string dir = Path.Combine(root, "log");
        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(Path.Combine(dir, "KitLoader"));
        File.WriteAllBytes(Path.Combine(dir, "version.dll"), MakeFakeVersionDll(0x74, 0x72));
        File.WriteAllText(Path.Combine(dir, "KitLoader.log"),
            "Another loader's proxy DLL is loaded from the game folder; KitLoader stays off so two loaders don't fight.\n");
        File.WriteAllText(Path.Combine(dir, "doorstop_config.ini"), "[UnityDoorstop]\n");

        Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null);
        LoaderCompat.ResetModeCacheForTests();
        LoaderCompat.Mode = LoaderCompatMode.Off;
        int n0 = BusLog.Count;
        string off = LoaderCompat.Report(dir);
        Check(off.Contains("mode=off"), "mode=off ⇒ 返回 mode=off 行", Flatten(off));
        Check(BusLog.Count == n0 + 1, "mode=off ⇒ 只打 1 行总线日志", (BusLog.Count - n0).ToString());
        Check(!off.Contains("state="), "mode=off ⇒ 不探测（没有 state= 行）");

        LoaderCompat.Mode = LoaderCompatMode.Report;
        n0 = BusLog.Count;
        string rep = LoaderCompat.Report(dir);
        string[] lines = rep.Split('\n');
        Check(rep.Contains("[bus][compat]"), "Report ⇒ 行首 [bus][compat]");
        Check(rep.Contains("kitloader=present"), "Report ⇒ 写出 kitloader=present");
        Check(rep.Contains("doorstop=present"), "Report ⇒ 写出 doorstop=present");
        Check(rep.Contains("version.dll="), "Report ⇒ 写出 version.dll 归类");
        Check(rep.Contains("coreclr"), "Report ⇒ 写出 coreclr 版本位");
        Check(rep.Contains("state=WallA"), "Report ⇒ 写出 state=WallA", FirstLineWith(rep, "state="));
        Check(rep.Contains("结论"), "Report ⇒ 有一行「结论」（人话）", FirstLineWith(rep, "结论"));
        Check(rep.Contains("指引："), "Report ⇒ 有一行「指引」", FirstLineWith(rep, "指引"));
        Check(!rep.Contains("KitLoader stays off so two loaders don't fight"),
            "Report 里不回显整段 KitLoader 原文（只回显判据，不搬日志正文）");
        Check(BusLog.Count == n0 + lines.Length, "每一行都真的经 PatchBus 的 sink 送达", (BusLog.Count - n0) + " vs " + lines.Length);
        for (int i = n0; i < BusLog.Count; i++)
            if (!BusLog[i].StartsWith("[bus][compat]"))
            { Check(false, "sink 收到非 [bus][compat] 行", BusLog[i]); break; }
        Check(true, "sink 收到的全部是 [bus][compat] 行");

        
        
        LoaderCompat.Mode = LoaderCompatMode.PatchFile;
        PatchResult r = null;
        bool threwPatch = false;
        try { r = LoaderCompat.EnsureVersionDllPatched(true, dir); }
        catch (InvalidOperationException) { threwPatch = true; }
        Check(threwPatch, "mode=patch + 不认的 sha ⇒ 抛（绝不静默跳过）");
        string all = string.Join("\n", BusLog.ToArray());
        Check(all.Contains("警告：两家都改 UnityPlayer 的 GetProcAddress IAT 槽"),
            "mode=patch ⇒ 日志里必须有墙 C 警告（grep 那行）", FirstLineWith(all, "警告"));
        Check(all.Contains("只打墙 A 会让 BepInEx 不启动"), "墙 C 警告含「只打墙 A 会让 BepInEx 不启动」");
        Check(all.Contains("不在白名单"), "拒打必留痕：日志里有「不在白名单」", FirstLineWith(all, "不在白名单"));
        if (r != null) Check(false, "（不该有返回值）", r.Outcome.ToString());
        else Check(true, "拒打路径没有「看起来成功」的返回值（抛掉了）");
        LoaderCompat.Mode = LoaderCompatMode.Report;
    }

    
    private static void TestCoreClrVersions(string root)
    {
        Section("⑩ coreclr 版本解析（deps.json / shared 目录名 / FileVersion 洗牌）");

        Check(LoaderCompat.ShortVersion("6,0,722,32202 @Commit: 0ec02c8c96e2eda06dc5b5edfdbdba0f36415082") == "6.0.722",
            "ShortVersion 洗「6,0,722,32202 @Commit: …」⇒ 6.0.722",
            LoaderCompat.ShortVersion("6,0,722,32202 @Commit: 0ec02c8"));
        Check(LoaderCompat.ShortVersion("6.0.7.0") == "6.0.7", "ShortVersion 洗 6.0.7.0 ⇒ 6.0.7");
        Check(LoaderCompat.ShortVersion("6.0.36") == "6.0.36", "ShortVersion 两段原样");
        Check(LoaderCompat.ShortVersion(null) == null, "ShortVersion(null) ⇒ null");
        Check(LoaderCompat.ShortVersion("   ") == null, "ShortVersion(空白) ⇒ null");

        string d = Path.Combine(root, "ver");
        Directory.CreateDirectory(Path.Combine(d, "dotnet"));
        File.WriteAllText(Path.Combine(d, "dotnet", "Microsoft.NETCore.App.deps.json"),
            "{\n  \"runtimeTarget\": { \"name\": \".NETCoreApp,Version=v6.0/win-x64\" },\n"
            + "  \"targets\": { \"Microsoft.NETCore.App.Runtime.win-x64/6.0.7\": { \"runtime\": {} } }\n}");
        Check(LoaderCompat.BepInExRuntimeVersion(d) == "6.0.7", "BepInEx：deps.json 里的运行期版本 ⇒ 6.0.7",
            LoaderCompat.BepInExRuntimeVersion(d));

        string kl = Path.Combine(d, "KitLoader", "dotnet", "shared", "Microsoft.NETCore.App", "6.0.36");
        Directory.CreateDirectory(kl);
        File.WriteAllBytes(Path.Combine(kl, "coreclr.dll"), new byte[8]);
        Check(LoaderCompat.KitLoaderRuntimeVersion(d) == "6.0.36", "KitLoader：shared 目录名 ⇒ 6.0.36",
            LoaderCompat.KitLoaderRuntimeVersion(d));

        string nope = Path.Combine(root, "nope-" + Guid.NewGuid().ToString("N").Substring(0, 4));
        Check(LoaderCompat.BepInExRuntimeVersion(nope) == null, "没有 dotnet\\ ⇒ null（不抛）");
        Check(LoaderCompat.KitLoaderRuntimeVersion(nope) == null, "没有 KitLoader\\ ⇒ null（不抛）");
    }

    
    private static void TestEveryStateHasAdvice()
    {
        Section("⑪ 每个状态都有人话结论 + 指引（不许有空文案）");

        var cases = new List<KeyValuePair<string, LoaderCompatStatus>>();
        var a = Full(); a.VersionDllPresent = false; a.KitLoaderDirPresent = false; a.KitLoaderPresent = false;
        cases.Add(new KeyValuePair<string, LoaderCompatStatus>("KitLoaderAbsent", a));
        var b = Full(); b.KitLoaderDirPresent = false; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("KitLoaderIncomplete", b));
        var c = Full(); c.LogProxyDll = true; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("WallA", c));
        var d = Full(); d.LogHostfxrFailed = true; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("WallB", d));
        var e = Full(); e.LogWaitingIl2Cpp = true; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("DoorstopWonSlot", e));
        var e2 = Full(); e2.VersionDllClass = VersionDllClass.CGamma2; e2.VersionDllPatched = true;
        e2.LogInlineHooks = true; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("ChainedPending", e2));
        var f = Full(); f.LogModsRunning = true; f.LogFreshness = LogFreshness.Fresh; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("Coexist", f));
        var g = Full(); g.LogModsRunning = true; g.LogFreshness = LogFreshness.Stale; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("WallCSuspected", g));
        var h = Full(); h.VersionDllClass = VersionDllClass.Patched; h.VersionDllPatched = true; cases.Add(new KeyValuePair<string, LoaderCompatStatus>("WallCRisk", h));
        cases.Add(new KeyValuePair<string, LoaderCompatStatus>("Unknown", Full()));

        foreach (var kv in cases)
        {
            LoaderCompat.Describe(kv.Value);
            Check(kv.Value.State.ToString() == kv.Key, kv.Key + "：Describe 复算的状态一致", kv.Value.State.ToString());
            Check(!string.IsNullOrEmpty(kv.Value.Summary) && kv.Value.Summary.Length >= 8, kv.Key + "：Summary 非空");
            Check(!string.IsNullOrEmpty(kv.Value.Advice) && kv.Value.Advice.Length >= 8, kv.Key + "：Advice 非空");
            Check(kv.Value.Summary.IndexOf("应该", StringComparison.Ordinal) < 0
                  && kv.Value.Advice.IndexOf("应该", StringComparison.Ordinal) < 0,
                  kv.Key + "：Summary/Advice 不含「应该」（证据纪律）");
        }
    }

    
    
    
    
    
    
    
    
    
    private static void TestRejudge(string root)
    {
        Section("⑬ 延迟重判：Report 的快照 → 日志长到 Mods are running. → 判到 Coexist 就停");

        string dir = Path.Combine(root, "rejudge");
        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(Path.Combine(dir, "KitLoader"));
        File.WriteAllBytes(Path.Combine(dir, "version.dll"), MakeFakeVersionDll(0x90, 0x90)); 
        File.WriteAllText(Path.Combine(dir, "winhttp.dll"), "doorstop");
        File.WriteAllText(Path.Combine(dir, "doorstop_config.ini"), "[UnityDoorstop]\n");

        string log = Path.Combine(dir, "KitLoader.log");
        File.WriteAllText(log,
            "Waiting for IL2CPP (watching LoadLibraryW of GameAssembly from UnityPlayer.dll).\n"
            + "IL2CPP inline hooks installed (il2cpp_init + il2cpp_runtime_invoke).\n");

        Environment.SetEnvironmentVariable(LoaderCompat.EnvVarName, null);
        LoaderCompat.ResetModeCacheForTests();
        LoaderCompat.Mode = LoaderCompatMode.Report;
        LoaderCompat.RejudgeResetForTests();
        LoaderCompat.RejudgeIntervalMs = 0;   
        LoaderCompat.RejudgeMaxAttempts = 30;

        string rep = LoaderCompat.Report(dir);
        Check(rep.Contains("state=ChainedPending"), "① Report 那一刻：state=ChainedPending（不是 DoorstopWonSlot）",
            FirstLineWith(rep, "state="));
        Check(LoaderCompat.RejudgePending, "② Report 之后 ⇒ 重判窗口开着");
        Check(rep.Contains("延迟重判"), "② Report 里有一行说明重判已排队", FirstLineWith(rep, "延迟重判"));

        int n1 = BusLog.Count;
        Check(LoaderCompat.RejudgeTick(), "③ 到点重判：状态没变 ⇒ 返回 true（继续等）");
        Check(BusLog.Count == n1, "③ 状态没变 ⇒ **0 行**新日志（不刷屏）", (BusLog.Count - n1).ToString());

        
        File.AppendAllText(log, "The first scene is active; late start deferred to the next il2cpp_runtime_invoke.\n");
        LoaderCompat.RejudgeTick();
        File.AppendAllText(log, "late start (deferred) fired.\n");
        LoaderCompat.RejudgeTick();
        Check(BusLog.Count == n1, "④ 日志长了但 state 没变（仍 ChainedPending）⇒ 还是 0 行",
            (BusLog.Count - n1).ToString());

        
        File.AppendAllText(log, "Mods are running.\n");
        LoaderCompat.RejudgeTick();
        LoaderCompat.RejudgeTick();   
        Check(BusLog.Count == n1 + 1, "⑤ 状态变成 Coexist ⇒ 正好 1 行", (BusLog.Count - n1).ToString());
        string rl = BusLog.Count > n1 ? BusLog[n1] : "";
        Check(rl.Contains("[bus][compat] state=Coexist"), "⑤ 那一行是 [bus][compat] state=Coexist", Flatten(rl));
        Check(rl.Contains("（重判"), "⑤ 那一行带「（重判 n/N）」标记", Flatten(rl));
        Check(!LoaderCompat.RejudgePending, "⑥ 判到 Coexist ⇒ 窗口关闭");
        Check(LoaderCompat.RejudgeTick() == false, "⑥ 关窗后 RejudgeTick 返回 false");
        Check(BusLog.Count == n1 + 1, "⑥ 关窗后不再打任何行", (BusLog.Count - n1).ToString());

        
        string dir2 = Path.Combine(root, "rejudge2");
        Directory.CreateDirectory(dir2);
        Directory.CreateDirectory(Path.Combine(dir2, "KitLoader"));
        File.WriteAllBytes(Path.Combine(dir2, "version.dll"), MakeFakeVersionDll(0x74, 0x72));
        File.WriteAllText(Path.Combine(dir2, "KitLoader.log"),
            "Waiting for IL2CPP (watching GetProcAddress calls from winhttp.dll).\n");   

        LoaderCompat.RejudgeResetForTests();
        LoaderCompat.RejudgeMaxAttempts = 5;
        string rep2 = LoaderCompat.Report(dir2);
        Check(rep2.Contains("state=DoorstopWonSlot"),
            "⑦ 原版 KitLoader（无 inline hooks 行）⇒ 仍 DoorstopWonSlot", FirstLineWith(rep2, "state="));
        Check(LoaderCompat.RejudgePending, "⑦ 窗口开着");
        int n2 = BusLog.Count;
        int guard = 0;
        while (LoaderCompat.RejudgeTick() && guard++ < 100) { }
        Check(!LoaderCompat.RejudgePending, "⑦ 状态一直不变 ⇒ 到上限（5 次）窗口关闭");
        Check(BusLog.Count == n2, "⑦ 5 次重判**一行都没打**（只在状态改变时打）", (BusLog.Count - n2).ToString());
        Check(LoaderCompat.RejudgeAttempts == 5, "⑦ 重判次数 == 上限 5", LoaderCompat.RejudgeAttempts.ToString());

        
        LoaderCompat.RejudgeResetForTests();
        LoaderCompat.RejudgeMaxAttempts = 30;

        string dir3 = Path.Combine(root, "rejudge3");
        Directory.CreateDirectory(dir3);
        Directory.CreateDirectory(Path.Combine(dir3, "KitLoader"));
        File.WriteAllBytes(Path.Combine(dir3, "version.dll"), MakeFakeVersionDll(0x74, 0x72));
        File.WriteAllText(Path.Combine(dir3, "KitLoader.log"), "Mods are running.\n");
        string rep3 = LoaderCompat.Report(dir3);
        Check(rep3.Contains("state=Coexist"), "⑧ 一上来就是 Coexist ⇒ 不排队重判", FirstLineWith(rep3, "state="));
        Check(!LoaderCompat.RejudgePending, "⑧ Coexist ⇒ 窗口不开");
        Check(!rep3.Contains("延迟重判"), "⑧ Coexist ⇒ 连「重判已排队」那行都不打");

        LoaderCompat.RejudgeResetForTests();
        string emptyDir = Path.Combine(root, "rejudge-empty");
        Directory.CreateDirectory(emptyDir);
        LoaderCompat.Report(emptyDir);
        Check(!LoaderCompat.RejudgePending, "⑨ KitLoaderAbsent ⇒ 窗口不开（没 KitLoader 没啥可等）");

        LoaderCompat.RejudgeResetForTests();
        LoaderCompat.Mode = LoaderCompatMode.Off;
        LoaderCompat.Report(dir);
        Check(!LoaderCompat.RejudgePending, "⑩ mode=off ⇒ 窗口不开（Off 档 0 次文件读）");
        LoaderCompat.Mode = LoaderCompatMode.Report;
        LoaderCompat.RejudgeResetForTests();
        LoaderCompat.RejudgeIntervalMs = 2000;
        LoaderCompat.RejudgeMaxAttempts = 30;
    }

    
    
    
    private static byte[] MakeFakeVersionDll(byte atOffset, byte next)
    {
        var b = new byte[0x2000];
        for (int i = 0; i < b.Length; i++) b[i] = (byte)(i * 31 + 7);
        b[LoaderCompat.WallAPatchOffset] = atOffset;
        b[LoaderCompat.WallAPatchOffset + 1] = next;
        return b;
    }

    private static byte[] ReadWindow(string path, int offset, int count)
    {
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            fs.Seek(offset, SeekOrigin.Begin);
            var buf = new byte[count];
            int read = 0;
            while (read < count) { int n = fs.Read(buf, read, count - read); if (n <= 0) break; read += n; }
            if (read == count) return buf;
            var shrunk = new byte[read];
            Array.Copy(buf, shrunk, read);
            return shrunk;
        }
    }

    private static bool BytesEqual(byte[] a, byte[] b)
    {
        if (a == null || b == null) return false;
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
        return true;
    }

    private static int CountDiffs(byte[] a, byte[] b)
    {
        int n = Math.Min(a.Length, b.Length);
        int c = Math.Abs(a.Length - b.Length);
        for (int i = 0; i < n; i++) if (a[i] != b[i]) c++;
        return c;
    }

    private static string Sha256File(string path)
    {
        using (var sha = SHA256.Create())
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            return Hex(sha.ComputeHash(fs));
        }
    }

    private static string Sha256Bytes(byte[] bytes)
    {
        using (var sha = SHA256.Create()) return Hex(sha.ComputeHash(bytes));
    }

    private static string Hex(byte[] h)
    {
        var sb = new StringBuilder(64);
        for (int i = 0; i < h.Length; i++) sb.Append(h[i].ToString("x2"));
        return sb.ToString();
    }

    private static string Flatten(string s)
    {
        if (s == null) return "<null>";
        s = s.Replace("\r", " ").Replace("\n", " ");
        return s.Length > 160 ? s.Substring(0, 160) + "…" : s;
    }

    private static string FirstLineWith(string text, string needle)
    {
        foreach (var l in text.Split('\n'))
            if (l.Contains(needle)) return Flatten(l);
        return "(未找到含 " + needle + " 的行)";
    }

    private static void SetPrivate(string field, string value)
    {
        var f = typeof(LoaderCompat).GetField(field, BindingFlags.Static | BindingFlags.NonPublic);
        if (f == null) { Check(false, "反射找不到字段 " + field); return; }
        f.SetValue(null, value);
    }

    private static string RepoRoot()
    {
        
        string d = AppContext.BaseDirectory;
        for (int i = 0; i < 12 && !string.IsNullOrEmpty(d); i++)
        {
            if (Directory.Exists(Path.Combine(d, "archive"))) return d;
            string parent = Path.GetDirectoryName(d.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (string.IsNullOrEmpty(parent) || parent == d) break;
            d = parent;
        }
        return AppContext.BaseDirectory;
    }
}
