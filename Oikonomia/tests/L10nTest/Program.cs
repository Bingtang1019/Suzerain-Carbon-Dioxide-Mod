



















using System;
using System.Collections.Generic;
using System.Reflection;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail;
    private static readonly List<string> Lines = new List<string>();

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label
                          + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static void Eq(string actual, string expect, string label)
    {
        Check(actual == expect, label, "期望=" + (expect ?? "<null>") + " 实得=" + (actual ?? "<null>"));
    }

    
    private static string Resolve(string cfg, bool logNull = false)
    {
        Lines.Clear();
        Action<string> log = null;
        if (!logNull) log = line => Lines.Add(line);
        L10n.Resolve(cfg, log);
        return Lines.Count > 0 ? Lines[Lines.Count - 1] : "";
    }

    private static int Main()
    {
        try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }
        Console.WriteLine("══════ L10n：选语机制（2026-12-31 起：去掉 auto，默认 zh） ══════");

        
        Console.WriteLine();
        Console.WriteLine("── ① 默认 Lang=zh（没 Resolve 过 = 今天的输出）──");
        Eq(L10n.Lang, "zh", "默认 Lang == zh");
        Eq(L10n.T("中文", "English"), "中文", "默认 T(中文,English) == 中文");
        Eq(L10n.T("中文"), "中文", "默认 T(中文) == 中文");
        var p0 = L10n.Probe();
        Eq(p0.source, "default", "默认 Probe().source == default（还没解析过）");
        Check(!p0.currentLanguage.HasValue, "默认 Probe().currentLanguage == null");

        
        Console.WriteLine();
        Console.WriteLine("── ② Lang=zh / en 两态取值 · en 空/缺 ⇒ 回退 zh ──");
        L10n.Lang = "zh";
        Eq(L10n.T("中文", "English"), "中文", "Lang=zh ⇒ T(中文,English) == 中文");
        Eq(L10n.T("中文", ""), "中文", "Lang=zh ⇒ T(中文,\"\") == 中文");
        L10n.Lang = "en";
        Eq(L10n.T("中文", "English"), "English", "Lang=en ⇒ T(中文,English) == English");
        Eq(L10n.T("中文", ""), "中文", "Lang=en 且 en 为空 ⇒ 回退 zh");
        Eq(L10n.T("中文", null), "中文", "Lang=en 且 en 为 null ⇒ 回退 zh");
        Eq(L10n.T("中文"), "中文", "Lang=en ⇒ T(中文) 单参重载原样 zh");
        L10n.Lang = "zh";
        Eq(L10n.T("中文"), "中文", "Lang=zh ⇒ T(中文) 单参重载原样 zh");

        
        Console.WriteLine();
        Console.WriteLine("── ③ cfg 显式 zh/en（大小写不敏感 · 去空白）⇒ source=cfg ──");
        string line = Resolve("zh");
        Eq(L10n.Lang, "zh", "cfg=zh ⇒ Lang == zh");
        Eq(L10n.Source, "cfg", "cfg=zh ⇒ source == cfg");
        Eq(line, "[OI][i18n] lang=zh source=cfg CurrentLanguage=-", "cfg=zh ⇒ 诊断行逐字");
        Check(!L10n.Probe().currentLanguage.HasValue, "cfg 显式 ⇒ Probe().currentLanguage == null");

        line = Resolve("en");
        Eq(L10n.Lang, "en", "cfg=en ⇒ Lang == en");
        Eq(L10n.Source, "cfg", "cfg=en ⇒ source == cfg");
        Eq(line, "[OI][i18n] lang=en source=cfg CurrentLanguage=-", "cfg=en ⇒ 诊断行逐字");
        Eq(L10n.T("中文", "English"), "English", "cfg=en 立刻生效：T(中文,English) == English");

        Resolve("EN");
        Eq(L10n.Lang, "en", "cfg=EN（大写）⇒ 大小写不敏感 == en");
        Eq(L10n.Source, "cfg", "cfg=EN ⇒ source == cfg");
        Resolve("  zh  ");
        Eq(L10n.Lang, "zh", "cfg=\"  zh  \"（首尾空白）⇒ == zh");
        Eq(L10n.Source, "cfg", "cfg=\"  zh  \" ⇒ source == cfg");
        Resolve("  En ");
        Eq(L10n.Lang, "en", "cfg=\"  En \"（空白+大写）⇒ == en");
        Eq(L10n.Source, "cfg", "cfg=\"  En \" ⇒ source == cfg");

        
        Console.WriteLine();
        Console.WriteLine("── ④ cfg 没给合法值（auto / 空 / null / 乱写）⇒ **默认 zh**，不再读游戏语言 ──");
        line = Resolve("auto");
        Eq(L10n.Lang, "zh", "cfg=auto ⇒ **zh**（不再跟随游戏语言；旧行为=读 CurrentLanguage）");
        Eq(L10n.Source, "fallback", "cfg=auto ⇒ source == fallback");
        Eq(line, "[OI][i18n] lang=zh source=fallback CurrentLanguage=-", "cfg=auto ⇒ 诊断行逐字");
        Check(!L10n.Probe().currentLanguage.HasValue, "cfg=auto ⇒ Probe().currentLanguage == null（不再读）");
        Eq(L10n.T("中文", "English"), "中文", "cfg=auto ⇒ T(中文,English) == 中文");

        line = Resolve("");
        Eq(L10n.Lang, "zh", "cfg=\"\"（空）⇒ zh");
        Eq(L10n.Source, "fallback", "cfg=\"\" ⇒ source == fallback");
        Eq(line, "[OI][i18n] lang=zh source=fallback CurrentLanguage=-", "cfg=\"\" ⇒ 诊断行逐字");

        Resolve(null);
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=null ⇒ zh（source=fallback）");
        Resolve("   ");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\"   \"（纯空白）⇒ zh fallback");
        Resolve("Auto");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\"Auto\"（旧 auto 的大小写变体）⇒ zh fallback");
        Resolve("AUTO");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\"AUTO\" ⇒ zh fallback");
        Resolve("xx");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\"xx\"（乱写）⇒ zh fallback");
        Resolve("en-US");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\"en-US\"（不认前缀/后缀）⇒ zh fallback");
        Resolve(" english ");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\" english \"（非法）⇒ zh fallback");
        Resolve("1");
        Check(L10n.Lang == "zh" && L10n.Source == "fallback", "cfg=\"1\"（数字，旧版也不是合法值）⇒ zh fallback");

        
        Console.WriteLine();
        Console.WriteLine("── ⑤ NormalizeCfg：只认 zh|en；其它一律 zh ──");
        Eq(L10n.NormalizeCfg("zh"), "zh", "NormalizeCfg(\"zh\") == zh");
        Eq(L10n.NormalizeCfg("en"), "en", "NormalizeCfg(\"en\") == en");
        Eq(L10n.NormalizeCfg("EN"), "en", "NormalizeCfg(\"EN\") == en");
        Eq(L10n.NormalizeCfg("  En "), "en", "NormalizeCfg(\"  En \") == en");
        Eq(L10n.NormalizeCfg("  zh  "), "zh", "NormalizeCfg(\"  zh  \") == zh");
        Eq(L10n.NormalizeCfg("auto"), "zh", "NormalizeCfg(\"auto\") == zh（★ 去掉 auto）");
        Eq(L10n.NormalizeCfg("Auto"), "zh", "NormalizeCfg(\"Auto\") == zh");
        Eq(L10n.NormalizeCfg(""), "zh", "NormalizeCfg(\"\") == zh");
        Eq(L10n.NormalizeCfg(null), "zh", "NormalizeCfg(null) == zh");
        Eq(L10n.NormalizeCfg("xx"), "zh", "NormalizeCfg(\"xx\") == zh");
        Eq(L10n.NormalizeCfg("en-US"), "zh", "NormalizeCfg(\"en-US\") == zh");

        
        Console.WriteLine();
        Console.WriteLine("── ⑥ Probe()：lang / source / CurrentLanguage ──");
        Resolve("en");
        var pa = L10n.Probe();
        Check(pa.lang == "en" && pa.source == "cfg" && !pa.currentLanguage.HasValue,
              "Probe() after cfg=en ⇒ lang=en source=cfg CurrentLanguage=null",
              "lang=" + pa.lang + " source=" + pa.source);
        Resolve("zh");
        var pb = L10n.Probe();
        Check(pb.lang == "zh" && pb.source == "cfg" && !pb.currentLanguage.HasValue,
              "Probe() after cfg=zh ⇒ lang=zh source=cfg CurrentLanguage=null",
              "lang=" + pb.lang + " source=" + pb.source);
        Resolve("auto");
        var pc = L10n.Probe();
        Check(pc.lang == "zh" && pc.source == "fallback" && !pc.currentLanguage.HasValue,
              "Probe() after cfg=auto ⇒ lang=zh source=fallback CurrentLanguage=null",
              "lang=" + pc.lang + " source=" + pc.source);

        
        Console.WriteLine();
        Console.WriteLine("── ⑦ 热切换：Resolve 再调一次立刻生效（约 1 秒热重载那条路）──");
        Resolve("en");
        Eq(L10n.Lang, "en", "热切换 1/5：cfg=en ⇒ en");
        Resolve("zh");
        Eq(L10n.Lang, "zh", "热切换 2/5：cfg 从 en 改 zh ⇒ 立刻 zh");
        Resolve("en");
        Eq(L10n.Lang, "en", "热切换 3/5：cfg 从 zh 改回 en ⇒ 立刻 en");
        Resolve("auto");
        Eq(L10n.Lang, "zh", "热切换 4/5：cfg 改成 auto ⇒ 立刻回默认 zh");
        Resolve("en");
        Eq(L10n.Lang, "en", "热切换 5/5：cfg 写回 en ⇒ 立刻 en");

        
        Console.WriteLine();
        Console.WriteLine("── ⑧ 边界：日志回调为 null 不抛 ──");
        bool threw = false;
        try { Resolve("en", logNull: true); } catch { threw = true; }
        Check(!threw && L10n.Lang == "en" && L10n.Source == "cfg", "log=null ⇒ 不抛，照常生效（en）");
        threw = false;
        try { Resolve("auto", logNull: true); } catch { threw = true; }
        Check(!threw && L10n.Lang == "zh" && L10n.Source == "fallback", "log=null + cfg=auto ⇒ 不抛，zh fallback");
        threw = false;
        try { Resolve(null, logNull: true); } catch { threw = true; }
        Check(!threw && L10n.Lang == "zh" && L10n.Source == "fallback", "log=null + cfg=null ⇒ 不抛，zh fallback");

        
        Console.WriteLine();
        Console.WriteLine("── ⑨ 结构性判据：auto 专用件 / L10nGame 已删 · Resolve 没有读口参数 ──");
        const BindingFlags AnyStatic =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        Type t = typeof(L10n);
        Check(t.GetMethod("PickAutoLanguage", AnyStatic) == null,
              "L10n 已无 PickAutoLanguage（auto 选语纯函数已删）");
        Check(t.GetMethod("IsKnownLanguageValue", AnyStatic) == null,
              "L10n 已无 IsKnownLanguageValue（auto 专用件已删）");
        Check(t.GetMethod("SafeRead", AnyStatic) == null,
              "L10n 已无 SafeRead（auto 读口包装已删）");

        MethodInfo res = t.GetMethod("Resolve", AnyStatic);
        Check(res != null, "L10n.Resolve 仍在");
        int argc = res == null ? -1 : res.GetParameters().Length;
        Check(argc == 2, "Resolve 只有 2 个参数（cfg, log）—— 没有读游戏语言的读口参数",
              "实得参数个数=" + argc);

        Type lg = t.Assembly.GetType("Oikonomia.L10nGame", false);
        Check(lg == null, "Oikonomia.L10nGame 类型已不存在（反射读游戏语言的那条路已删）",
              lg == null ? "null" : "仍存在：" + lg.FullName);

        
        Console.WriteLine();
        int total = _pass + _fail;
        if (_fail == 0)
        {
            Console.WriteLine("═══ 结果：" + _pass + "/" + total + " 全部通过 ✓ ═══");
            return 0;
        }
        Console.WriteLine("═══ 结果：" + _pass + "/" + total + " 有 FAIL ✗ ═══");
        return 1;
    }
}
