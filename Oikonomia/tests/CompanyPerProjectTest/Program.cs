


















using System;
using Oikonomia;

internal static class Program
{
    private const int ExpectedChecks = 41;

    private static int _checks;
    private static int _fails;

    
    private const string CondL1Ssc =
        "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_SordishState == true";
    private const string CondH3Ssc =
        "BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn02_InT_Corporation_SordishState == true";
    private const string CondL1Underhall =
        "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_UnderhallConstruction == true";
    private const string CondH3Underhall =
        "BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn02_InT_Corporation_UnderhallConstruction == true";
    private const string CondH3Taurus =
        "BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn02_InT_Corporation_TaurusHolding == true";
    private const string CondL1Taurus =
        "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_TaurusHolding == true";
    private const string CondL1JournalSsc =
        "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Journal_Turn02_ConstructionSSC == true";
    private const string CondL1JournalUnderhall =
        "BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Journal_Turn02_ConstructionUnderhall == true";

    private static void Check(string name, bool ok, string detail = null)
    {
        _checks++;
        if (!ok) _fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(60)
            + (ok ? "" : "  " + (detail ?? "")));
    }

    private static CompanyPerProjectVerdict Decide(string cond, bool on, string h3, string l1,
        out bool result, out string project, out string want, out string got)
    {
        return CompanyPerProjectPolicy.Decide(cond, on, h3, l1, out result, out project, out want, out got);
    }

    
    private static bool Effective(string cond, bool on, string h3, string l1, bool gameTruth)
    {
        bool answer; string project, want, got;
        var v = Decide(cond, on, h3, l1, out answer, out project, out want, out got);
        return v == CompanyPerProjectVerdict.Answered ? answer : gameTruth;
    }

    private static int Main()
    {
        Console.WriteLine("═══ CompanyPerProject：按项目回答公司旗（bug⑤ 公司串台） ═══");
        bool on = CompanyPerProjectPolicy.DefaultEnabled;
        Console.WriteLine("  [sut] CompanyPerProjectPolicy.DefaultEnabled = " + (on ? "true" : "false")
            + "   （期望 after = true；false 即 before 的红）");

        
        Check("① 缺省值 [Company] Enabled == true", on,
            "DefaultEnabled=" + on + " ⇒ EconomyConfig 的 Bind 缺省就是它 ⇒ 判定器第一道门放行");
        Check("①-b 默认配置下 L-1 的 SSC 条件**被接管**（不是靠放行巧合）",
            Decide(CondL1Ssc, on, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.Answered,
            "verdict=" + Decide(CondL1Ssc, on, "SSC", "Underhall", out _, out _, out _, out _));
        Check("①-c ★ 默认配置下 L-1 的 SSC 条件有效答案 = 假（bug⑤ 关闭判据）",
            Effective(CondL1Ssc, on, "SSC", "Underhall", true) == false,
            "有效答案=" + Effective(CondL1Ssc, on, "SSC", "Underhall", true));
        Check("①-d 默认配置下 H-3 的 SSC 条件有效答案 = 真（不误伤自己）",
            Effective(CondH3Ssc, on, "SSC", "Underhall", true) == true);

        
        {
            var v = Decide(CondL1Ssc, true, "SSC", "Underhall", out bool r, out string p, out string w, out string g);
            Check("② L-1 SSC 条件 ⇒ 接管 + 答 false", v == CompanyPerProjectVerdict.Answered && r == false, v + "/" + r);
            Check("②-b 日志字段：项目=L-1 / 条件要=SSC / 该项目选的是=Underhall",
                p == "L-1" && g == "SSC" && w == "Underhall", p + "/" + g + "/" + w);
        }
        {
            var v = Decide(CondH3Ssc, true, "SSC", "Underhall", out bool r, out string p, out string w, out string g);
            Check("③ H-3 SSC 条件 ⇒ 接管 + 答 true", v == CompanyPerProjectVerdict.Answered && r == true, v + "/" + r);
            Check("③-b 日志字段：项目=H-3 / 条件要=SSC / 该项目选的是=SSC",
                p == "H-3" && g == "SSC" && w == "SSC", p + "/" + g + "/" + w);
        }
        {
            var v = Decide(CondL1Underhall, true, "SSC", "Underhall", out bool r, out _, out _, out _);
            Check("④ L-1 Underhall 条件 ⇒ 答 true（该项目确实选了 Underhall）",
                v == CompanyPerProjectVerdict.Answered && r == true, v + "/" + r);
        }
        {
            var v = Decide(CondH3Underhall, true, "SSC", "Underhall", out bool r, out _, out _, out _);
            Check("⑤ H-3 Underhall 条件 ⇒ 答 false（H-3 选的是 SSC）",
                v == CompanyPerProjectVerdict.Answered && r == false, v + "/" + r);
        }
        {
            var v = Decide(CondH3Taurus, true, "SSC", "Underhall", out bool r, out _, out _, out _);
            Check("⑥ H-3 Taurus 条件 ⇒ 答 false", v == CompanyPerProjectVerdict.Answered && r == false, v + "/" + r);
        }
        {
            var v = Decide(CondL1Taurus, true, "SSC", "Underhall", out bool r, out _, out _, out _);
            Check("⑦ L-1 Taurus 条件 ⇒ 答 false", v == CompanyPerProjectVerdict.Answered && r == false, v + "/" + r);
        }
        {
            var v = Decide(CondL1JournalSsc, true, "SSC", "Underhall", out bool r, out _, out _, out _);
            Check("⑧ L-1 + Journal_…ConstructionSSC 形 ⇒ 答 false（Journal 族也认）",
                v == CompanyPerProjectVerdict.Answered && r == false, v + "/" + r);
        }
        {
            var v = Decide(CondL1JournalUnderhall, true, "SSC", "Underhall", out bool r, out _, out _, out _);
            Check("⑧-b L-1 + Journal_…ConstructionUnderhall 形 ⇒ 答 true",
                v == CompanyPerProjectVerdict.Answered && r == true, v + "/" + r);
        }

        
        {
            var v = Decide(CondL1Ssc, true, null, null, out bool r, out _, out _, out _);
            Check("⑨ 两个归属都空 ⇒ 放行（NoAttribution）", v == CompanyPerProjectVerdict.NoAttribution, v.ToString());
            Check("⑨-b 放行时有效答案 = 原版真值 true（未知就不介入）",
                Effective(CondL1Ssc, true, null, null, true) == true);
        }
        {
            var v = Decide(CondL1Ssc, true, "SSC", null, out _, out _, out _, out _);
            Check("⑩ 只有 H-3 归属、L-1 空 ⇒ L-1 条件放行", v == CompanyPerProjectVerdict.NoAttribution, v.ToString());
        }
        {
            var v = Decide(CondH3Ssc, true, null, "Underhall", out _, out _, out _, out _);
            Check("⑪ 只有 L-1 归属、H-3 空 ⇒ H-3 条件放行", v == CompanyPerProjectVerdict.NoAttribution, v.ToString());
        }
        {
            var v = Decide(CondL1Ssc, true, "SSC", "", out _, out _, out _, out _);
            Check("⑪-b 归属是空串 ⇒ 放行", v == CompanyPerProjectVerdict.NoAttribution, v.ToString());
        }

        
        {
            var v = Decide(CondL1Ssc, false, "SSC", "Underhall", out _, out _, out _, out _);
            Check("⑫ [Company] Enabled=false ⇒ 放行（开关关）", v == CompanyPerProjectVerdict.SwitchOff, v.ToString());
            Check("⑫-b ★ before 形态：默认 false 时 L-1 的 SSC 条件仍答 true（复现串台）",
                Effective(CondL1Ssc, false, "SSC", "Underhall", true) == true);
        }

        
        Check("⑬ cond=null ⇒ 放行（NullCond）",
            Decide(null, true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.NullCond);
        Check("⑭ 含 '!' ⇒ 放行（Bang）",
            Decide("BaseGame.Turn01_InT_Investment_Railway == true && !BaseGame.Turn02_InT_Corporation_SordishState",
                true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.Bang);
        Check("⑮ 含 \"== false\" ⇒ 放行（FalseForm）",
            Decide("BaseGame.Turn01_InT_Investment_Railway == false && BaseGame.Turn02_InT_Corporation_SordishState == true",
                true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.FalseForm);
        Check("⑯ 没有项目旗 ⇒ 放行（NoProject）",
            Decide("BaseGame.Turn02_InT_Corporation_SordishState == true",
                true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.NoProject);
        Check("⑰ 两个项目旗都出现 ⇒ 放行（TwoProjects）",
            Decide("BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn01_InT_Investment_Highway == true && BaseGame.Turn02_InT_Corporation_SordishState == true",
                true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.TwoProjects);
        Check("⑱ 条件里两枚公司旗 ⇒ 放行（CompanyNotOne）",
            Decide("BaseGame.Turn01_InT_Investment_Railway == true && BaseGame.Turn02_InT_Corporation_SordishState == true && BaseGame.Turn02_InT_Corporation_UnderhallConstruction == true",
                true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.CompanyNotOne);
        Check("⑲ 条件里没有公司旗 ⇒ 放行（CompanyNotOne）",
            Decide("BaseGame.Turn01_InT_Investment_Railway == true",
                true, "SSC", "Underhall", out _, out _, out _, out _) == CompanyPerProjectVerdict.CompanyNotOne);

        
        Check("⑳ Short(SordishState) == SSC",
            CompanyPerProjectPolicy.Short("Turn02_InT_Corporation_SordishState") == "SSC");
        Check("⑳-b Short(TaurusHolding) == Taurus",
            CompanyPerProjectPolicy.Short("Turn02_InT_Corporation_TaurusHolding") == "Taurus");
        Check("⑳-c Short(UnderhallConstruction) == Underhall",
            CompanyPerProjectPolicy.Short("Turn02_InT_Corporation_UnderhallConstruction") == "Underhall");
        Check("⑳-d Short(Journal_…ConstructionSSC) == SSC",
            CompanyPerProjectPolicy.Short("Journal_Turn02_ConstructionSSC") == "SSC");
        Check("⑳-e Short(Journal_…ConstructionTaurus) == Taurus",
            CompanyPerProjectPolicy.Short("Journal_Turn02_ConstructionTaurus") == "Taurus");
        Check("⑳-f Short(Journal_…ConstructionUnderhall) == Underhall",
            CompanyPerProjectPolicy.Short("Journal_Turn02_ConstructionUnderhall") == "Underhall");
        Check("⑳-g Short(null) == ?", CompanyPerProjectPolicy.Short(null) == "?");
        Check("⑳-h 六面公司旗数组长度 == 6", CompanyPerProjectPolicy.FlagNames.Length == 6);
        Check("⑳-i 数组里含三枚 Turn02_InT_Corporation_* 真旗",
            Array.IndexOf(CompanyPerProjectPolicy.FlagNames, "Turn02_InT_Corporation_SordishState") >= 0
            && Array.IndexOf(CompanyPerProjectPolicy.FlagNames, "Turn02_InT_Corporation_TaurusHolding") >= 0
            && Array.IndexOf(CompanyPerProjectPolicy.FlagNames, "Turn02_InT_Corporation_UnderhallConstruction") >= 0
            && Array.IndexOf(CompanyPerProjectPolicy.FlagNames, "Journal_Turn02_ConstructionSSC") >= 0
            && Array.IndexOf(CompanyPerProjectPolicy.FlagNames, "Journal_Turn02_ConstructionTaurus") >= 0
            && Array.IndexOf(CompanyPerProjectPolicy.FlagNames, "Journal_Turn02_ConstructionUnderhall") >= 0);

        
        {
            var v = Decide(CondH3Underhall, true, "Underhall", "SSC", out bool r, out _, out _, out _);
            Check("㉑ H-3=Underhall / L-1=SSC ⇒ H-3 的 Underhall 条件答 true",
                v == CompanyPerProjectVerdict.Answered && r == true, v + "/" + r);
        }
        {
            var v = Decide(CondL1Ssc, true, "Underhall", "SSC", out bool r, out _, out _, out _);
            Check("㉒ H-3=Underhall / L-1=SSC ⇒ L-1 的 SSC 条件答 true",
                v == CompanyPerProjectVerdict.Answered && r == true, v + "/" + r);
        }
        {
            var v = Decide(CondL1Ssc, true, "Underhall", "SSC", out bool r, out _, out _, out _);
            Check("㉓ 且此时 L-1 的 Underhall 条件答 false",
                Decide(CondL1Underhall, true, "Underhall", "SSC", out bool r2, out _, out _, out _)
                == CompanyPerProjectVerdict.Answered && r2 == false && v == CompanyPerProjectVerdict.Answered);
        }

        
        {
            bool a1, a2;
            var v1 = Decide(CondL1Ssc, true, "SSC", "Underhall", out a1, out _, out _, out _);
            var v2 = Decide(CondL1Ssc, true, "SSC", "Underhall", out a2, out _, out _, out _);
            Check("㉔ 重复判定幂等（同一输入 ⇒ 同一判定/同一答案）", v1 == v2 && a1 == a2);
        }

        Console.WriteLine();
        Console.WriteLine("summary: checks=" + _checks + " passed=" + (_checks - _fails) + " failed=" + _fails);
        if (_checks != ExpectedChecks)
        {
            Console.WriteLine("  FAIL  ExpectedChecks 与实际不符：期望 " + ExpectedChecks + " 实际 " + _checks);
            _fails++;
        }
        Console.WriteLine(_fails == 0 ? "RESULT: PASS" : "RESULT: FAIL");
        return _fails == 0 ? 0 : 1;
    }
}
