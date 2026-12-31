using System;
using System.Collections.Generic;
using Oikonomia;













internal static class Program
{
    private static int _fail;
    private static int _total;
    
    private static bool _preCtp6;

    private static void Check(bool ok, string name)
    {
        _total++;
        if (ok) return;
        _fail++;
        Console.WriteLine("FAIL " + name);
    }

    private static void Eq<T>(T actual, T expected, string name)
    {
        bool ok = EqualityComparer<T>.Default.Equals(actual, expected);
        _total++;
        if (ok) return;
        _fail++;
        Console.WriteLine("FAIL " + name + "：期望=" + expected + " 实得=" + actual);
    }

    
    private const string BudgetName = "Sordland_HUDStat_GovernmentBudget";
    private const string WealthName = "Sordland_HUDStat_PersonalWealth";

    
    private const string BudgetText = "[BUDGET-BLOCKS] 政府预算明细 + 引文 58 字";
    private const string WealthText = "[WEALTH-BLOCKS] 个人财富明细 + 判词";

    private static void Main(string[] args)
    {
        _preCtp6 = args != null && Array.IndexOf(args, "--pre-ctp6") >= 0;
        SectionOwnership();
        SectionPickFor();
        SectionCoreAssertionNoCrossWrite();
        SectionVariantIndependence();
        SectionRestart();
        SectionCycleBoundary();
        SectionAnimKey();
        SectionRegistry();
        SectionOwnerTexts();

        Console.WriteLine("── QuoteRotationTest 子项 ──");
        Console.WriteLine("归属判定 / 按归属选正文（含「绝不跨写」反证） / 逐 stat 轮次独立"
            + " / 重启判据 / 周期边界不永久错过 / 动画键含归属 / 登记表按引用相等");
        Console.WriteLine(_fail == 0
            ? "═══ 结果：" + (_total - _fail) + "/" + _total + " 全部通过 ✓ ═══"
            : "═══ 结果：" + (_total - _fail) + "/" + _total + "（失败 " + _fail + "）✗ ═══");
        Environment.Exit(_fail == 0 ? 0 : 1);
    }

    
    private static void SectionOwnership()
    {
        Eq(QuoteRotationCore.KindFromName(BudgetName), QuoteStatKind.Budget, "O1 预算名 → Budget");
        Eq(QuoteRotationCore.KindFromName(WealthName), QuoteStatKind.Wealth, "O2 财富名 → Wealth");
        Eq(QuoteRotationCore.KindFromName("Rizia_HUDStat_GovernmentBudget"), QuoteStatKind.Unknown,
            "O3 里齐亚预算 → Unknown（域边界：那个槽归 TP，OI 不许接管）");
        Eq(QuoteRotationCore.KindFromName("Rizia_HUDStat_Budget"), QuoteStatKind.Unknown,
            "O4 里齐亚 HUDStat_Budget → Unknown");
        Eq(QuoteRotationCore.KindFromName("HUDStat_Budget"), QuoteStatKind.Budget, "O5 通用预算名 → Budget");
        Eq(QuoteRotationCore.KindFromName("sordland_hudstat_governmentbudget"), QuoteStatKind.Budget,
            "O6 大小写不敏感");
        Eq(QuoteRotationCore.KindFromName("sordland_hudstat_personalwealth"), QuoteStatKind.Wealth,
            "O7 财富名大小写不敏感");
        Eq(QuoteRotationCore.KindFromName("Sordland_HUDStat_Military"), QuoteStatKind.Unknown,
            "O8 其它 stat → Unknown（不许乱接管）");
        Eq(QuoteRotationCore.KindFromName(""), QuoteStatKind.Unknown, "O9 空名 → Unknown");
        Eq(QuoteRotationCore.KindFromName(null), QuoteStatKind.Unknown, "O10 null 名 → Unknown");
        
        Check(QuoteRotationCore.IsBudgetName(BudgetName) && !QuoteRotationCore.IsWealthName(BudgetName),
            "O11 预算名不是财富名");
        Check(QuoteRotationCore.IsWealthName(WealthName) && !QuoteRotationCore.IsBudgetName(WealthName),
            "O12 财富名不是预算名");
        Check(!QuoteRotationCore.IsBudgetName("Rizia_HUDStat_Budget"), "O13 里齐亚预算不算预算（回归保护）");
    }

    
    private static void SectionPickFor()
    {
        int budgetCalls = 0, wealthCalls = 0;
        Func<string> b = () => { budgetCalls++; return BudgetText; };
        Func<string> w = () => { wealthCalls++; return WealthText; };

        string forBudget = QuoteRotationCore.PickFor(QuoteStatKind.Budget, b, w, "");
        Eq(forBudget, BudgetText, "P1 预算槽拿到预算文本（逐字）");
        Eq(budgetCalls, 1, "P2 预算槽调用了预算 composer 一次");
        Eq(wealthCalls, 0, "P3 预算槽**没有**调用财富 composer");

        budgetCalls = 0; wealthCalls = 0;
        string forWealth = QuoteRotationCore.PickFor(QuoteStatKind.Wealth, b, w, "");
        Eq(forWealth, WealthText, "P4 财富槽拿到财富文本（逐字）");
        Eq(wealthCalls, 1, "P5 财富槽调用了财富 composer 一次");
        Eq(budgetCalls, 0, "P6 财富槽**没有**调用预算 composer");

        budgetCalls = 0; wealthCalls = 0;
        string forUnknown = QuoteRotationCore.PickFor(QuoteStatKind.Unknown, b, w, "(fallback)");
        Eq(forUnknown, "(fallback)", "P7 归属未知 ⇒ 只给 fallback");
        Eq(budgetCalls + wealthCalls, 0, "P8 归属未知 ⇒ 两条 composer 都不许被调用");

        
        Eq(QuoteRotationCore.PickFor(QuoteStatKind.Budget, null, null, "F"), "F", "P9 预算委托为 null ⇒ fallback");
        Eq(QuoteRotationCore.PickFor(QuoteStatKind.Wealth, null, null, "F"), "F", "P10 财富委托为 null ⇒ fallback");
    }

    
    
    
    private static void SectionCoreAssertionNoCrossWrite()
    {
        
        bool budgetThrew = false;
        Func<string> explodingBudget = () =>
        {
            budgetThrew = true;
            throw new InvalidOperationException("财富槽越界取了预算正文！");
        };
        Func<string> realWealth = () => WealthText;

        string got = "";
        bool threw = false;
        try { got = QuoteRotationCore.PickFor(QuoteStatKind.Wealth, explodingBudget, realWealth, ""); }
        catch { threw = true; }

        Check(!threw, "X1 财富槽：预算 composer 抛异常也不能被触发（结构上取不到）");
        Check(!budgetThrew, "X2 财富槽：预算 composer 的调用计数必须为 0");
        Eq(got, WealthText, "X3 财富槽正文 === 财富正文");

        
        bool wealthThrew = false;
        Func<string> explodingWealth = () =>
        {
            wealthThrew = true;
            throw new InvalidOperationException("预算槽越界取了财富正文！");
        };
        Func<string> realBudget = () => BudgetText;
        string gotB = "";
        bool threwB = false;
        try { gotB = QuoteRotationCore.PickFor(QuoteStatKind.Budget, realBudget, explodingWealth, ""); }
        catch { threwB = true; }
        Check(!threwB && !wealthThrew, "X4 预算槽：财富 composer 一次都不许被调用");
        Eq(gotB, BudgetText, "X5 预算槽正文 === 预算正文");

        
        Func<string> sameA = () => "SAME";
        Func<string> sameB = () => "SAME";
        Eq(QuoteRotationCore.PickFor(QuoteStatKind.Budget, sameA, sameB, ""), "SAME", "X6 同串情形不改变归属判据");
        Eq(QuoteRotationCore.PickFor(QuoteStatKind.Wealth, sameA, sameB, ""), "SAME", "X7 同串情形（财富侧）");

        
        var kinds = new[] { QuoteStatKind.Unknown, QuoteStatKind.Budget, QuoteStatKind.Wealth };
        bool cross = false;
        foreach (var k in kinds)
        {
            string text = QuoteRotationCore.PickFor(k, () => BudgetText, () => WealthText, "");
            if (k == QuoteStatKind.Budget && text != BudgetText) cross = true;
            if (k == QuoteStatKind.Wealth && text != WealthText) cross = true;
            if (k == QuoteStatKind.Unknown && text != "") cross = true;
        }
        Check(!cross, "X8 穷举三态归属：无一次交叉取值");
    }

    
    private static void SectionVariantIndependence()
    {
        var reg = new QuoteOwnerRegistry();
        object budgetStat = new object();
        object wealthStat = new object();

        Eq(reg.VariantOf(budgetStat), 0, "V1 新登记的槽从第 0 条开始");
        Eq(reg.VariantOf(wealthStat), 0, "V2 另一个槽也从第 0 条开始");

        
        reg.SetVariant(budgetStat, QuoteRotationCore.Advance(reg.VariantOf(budgetStat)));
        Eq(reg.VariantOf(budgetStat), 1, "V3 预算槽推进到 1");
        Eq(reg.VariantOf(wealthStat), 0, "V4 预算推进不影响财富槽");

        
        reg.SetVariant(wealthStat, QuoteRotationCore.Advance(reg.VariantOf(wealthStat)));
        reg.SetVariant(wealthStat, QuoteRotationCore.Advance(reg.VariantOf(wealthStat)));
        Eq(reg.VariantOf(wealthStat), 2, "V5 财富槽推进到 2");
        Eq(reg.VariantOf(budgetStat), 1, "V6 财富推进不影响预算槽");

        
        reg.SetVariant(budgetStat, QuoteRotationCore.Advance(reg.VariantOf(budgetStat)));
        reg.SetVariant(budgetStat, QuoteRotationCore.Advance(reg.VariantOf(budgetStat)));
        Eq(reg.VariantOf(budgetStat), 0, "V7 三条一轮 ⇒ 预算槽回到 0");
        Eq(reg.VariantOf(wealthStat), 2, "V8 预算回环不影响财富槽");

        
        var a = new object();
        var b = new object();
        var reg2 = new QuoteOwnerRegistry();
        for (int i = 0; i < 9; i++)
        {
            reg2.SetVariant(a, QuoteRotationCore.Advance(reg2.VariantOf(a)));
            reg2.SetVariant(b, QuoteRotationCore.Advance(reg2.VariantOf(b)));
        }
        Eq(reg2.VariantOf(a), 0, "V9 交替 9 轮后槽 A 回到 0（9 % 3 == 0）");
        Eq(reg2.VariantOf(b), 0, "V10 交替 9 轮后槽 B 回到 0");

        
        var reg3 = new QuoteOwnerRegistry();
        var statA = new object();
        var statB = new object();
        reg3.SetVariant(statA, QuoteRotationCore.Advance(reg3.VariantOf(statA)));   
        reg3.SetVariant(statB, QuoteRotationCore.Advance(reg3.VariantOf(statB)));   
        reg3.SetVariant(statB, QuoteRotationCore.Advance(reg3.VariantOf(statB)));   
        Eq(reg3.VariantOf(statA), 1, "V11 切走再切回：槽 A 的轮次保留在 1");
        Eq(reg3.VariantOf(statB), 2, "V12 切走再切回：槽 B 的轮次保留在 2");

        
        Eq(QuoteRotationCore.Normalize(-1), 0, "V13 Normalize(-1) == 0");
        Eq(QuoteRotationCore.Normalize(3), 0, "V14 Normalize(3) == 0");
        Eq(QuoteRotationCore.Normalize(2), 2, "V15 Normalize(2) == 2");
        Eq(QuoteRotationCore.Advance(2), 0, "V16 Advance(2) == 0");
        Eq(QuoteRotationCore.Advance(-5), 1, "V17 Advance(负) == 1（绝不产生负轮次）");
        Eq(QuoteRotationCore.VariantCount, 3, "V18 每格三条（与 BudgetQuoteMatrix 一致）");

        
        reg.Forget(wealthStat);
        Eq(reg.VariantOf(wealthStat), 0, "V19 Forget 之后该槽回到 0");
        Eq(reg.VariantOf(budgetStat), 0, "V20 Forget 一个槽不影响另一个");
    }

    
    private static void SectionRestart()
    {
        
        Check(!QuoteRotationCore.ShouldRestart(true, true), "R1 正在播且同键 ⇒ 不重启");
        
        Check(QuoteRotationCore.ShouldRestart(true, false), "R2 正在播但换了一句 ⇒ 重启");
        
        Check(QuoteRotationCore.ShouldRestart(false, true), "R3 已停播且同键 ⇒ 必须重启（本 bug 的死锁点）");
        Check(QuoteRotationCore.ShouldRestart(false, false), "R4 已停播且不同键 ⇒ 重启");

        
        Func<bool, bool, bool> oldSemantics = (active, keyEquals) => !keyEquals;
        Check(!oldSemantics(false, true),
            "R5 反证：旧语义在「已停播 + 同键」时拒绝重启 ⇒ 正是用户看到的永久停住");
        Check(oldSemantics(false, true) != QuoteRotationCore.ShouldRestart(false, true),
            "R6 新旧语义在该场景下确实不同（改动是有效的，不是空转）");

        
        int restartCount = 0;
        foreach (bool active in new[] { true, false })
            foreach (bool keyEq in new[] { true, false })
                if (QuoteRotationCore.ShouldRestart(active, keyEq)) restartCount++;
        Eq(restartCount, 3, "R7 四象限里只有 1 种不重启");
    }

    
    private static void SectionCycleBoundary()
    {
        Eq(QuoteRotationCore.CycleIndexOf(0, 1572), 0L, "C1 tick=0 在周期 0");
        Eq(QuoteRotationCore.CycleIndexOf(1571, 1572), 0L, "C2 tick=1571 仍在周期 0");
        Eq(QuoteRotationCore.CycleIndexOf(1572, 1572), 1L, "C3 tick=1572 进入周期 1");
        Eq(QuoteRotationCore.CycleIndexOf(3144, 1572), 2L, "C4 tick=3144 进入周期 2");
        Eq(QuoteRotationCore.CycleIndexOf(999, 0), 0L, "C5 cycle<=0 ⇒ 恒 0（不换句，但也不崩）");
        Eq(QuoteRotationCore.CycleIndexOf(-5, 1572), 0L, "C6 负 tick 归 0");

        
        const int typeLen = 58, cf = 12, hf = 90;
        int phase = typeLen * cf + hf;
        int cycle = phase * 2;
        Eq(phase, 786, "C7 真机相位 58*12+90 == 786（与日志一致）");
        Eq(cycle, 1572, "C8 真机周期 1572");

        
        long prev = 0; int switches = 0;
        for (int tick = 0; tick <= cycle + 1; tick++)
        {
            if (QuoteRotationCore.ShouldSwitch(tick, cycle, prev))
            {
                prev = QuoteRotationCore.CycleIndexOf(tick, cycle);
                switches++;
            }
        }
        Eq(switches, 1, "C9 一个周期内恰好换句一次（逐帧推进）");

        
        bool jumped = QuoteRotationCore.ShouldSwitch(1740, cycle, 0);
        Check(jumped, "C10 tick 从 540 直接跳到 1740（卡顿）仍然换句，不永久错过");

        
        prev = 0; switches = 0;
        for (int tick = 0; tick <= cycle * 10; tick++)
        {
            if (QuoteRotationCore.ShouldSwitch(tick, cycle, prev))
            {
                prev = QuoteRotationCore.CycleIndexOf(tick, cycle);
                switches++;
            }
        }
        Eq(switches, 10, "C11 连续 10 个周期换句 10 次（不会漏）");

        
        
        Check(!QuoteRotationCore.ShouldSwitch(0, cycle, 0), "C12 换句后重置相位，下一次 tick=0 不会再换");
        Check(!QuoteRotationCore.ShouldSwitch(30, cycle, 0), "C13 重置后再走 30 帧也不会提前换");

        
        int tiny = 1 * cf + hf;
        Eq(tiny, 102, "C14 空引文相位 1*12+90 == 102（TypewriterPhaseFrames 的 n<=0 兜底）");
        
        Eq(QuoteRotationCore.CycleIndexOf(102, tiny * 2), 0L, "C15 极短周期：半周期仍在周期 0");
        Eq(QuoteRotationCore.CycleIndexOf(204, tiny * 2), 1L, "C16 极短周期：满一周期跨到周期 1");
        Check(QuoteRotationCore.ShouldSwitch(205, tiny * 2, 0),
            "C17 极短周期也能触发换句（不会因为周期短而卡死）");
    }

    
    private static void SectionAnimKey()
    {
        string kBudget = QuoteRotationCore.AnimKey("Typewriter", QuoteStatKind.Budget, "同一句引文");
        string kWealth = QuoteRotationCore.AnimKey("Typewriter", QuoteStatKind.Wealth, "同一句引文");
        Check(!string.Equals(kBudget, kWealth, StringComparison.Ordinal),
            "K1 同一条引文在两个归属下键不同（否则第二个 tooltip 起不来）");
        Eq(kBudget, QuoteRotationCore.AnimKey("Typewriter", QuoteStatKind.Budget, "同一句引文"),
            "K2 同输入同输出（键是纯函数）");
        Check(!string.Equals(kBudget,
                QuoteRotationCore.AnimKey("Crt", QuoteStatKind.Budget, "同一句引文"), StringComparison.Ordinal),
            "K3 效果不同 ⇒ 键不同");
        Check(!string.Equals(kBudget,
                QuoteRotationCore.AnimKey("Typewriter", QuoteStatKind.Budget, "另一句"), StringComparison.Ordinal),
            "K4 正文不同 ⇒ 键不同");
        Eq(QuoteRotationCore.AnimKey(null, QuoteStatKind.Budget, null),
            QuoteRotationCore.AnimKey("", QuoteStatKind.Budget, ""), "K5 null 与空串等价（不抛）");
    }

    
    
    
    
    
    
    
    private static void SectionOwnerTexts()
    {
        if (_preCtp6)
        {
            
            string styled = BudgetText, plain = "[budget-plain]";
            styled = WealthText; plain = "[wealth-plain]";     
            Eq(styled, BudgetText, "OT-1(pre) 写财富后预算 styled 应不变");
            Eq(plain, "[budget-plain]", "OT-2(pre) 写财富后预算 plain 应不变");
            return;
        }
        var t = new QuoteRotationCore.QuoteOwnerTexts();
        t.Set(QuoteStatKind.Budget, BudgetText, "[budget-plain]");
        t.Set(QuoteStatKind.Wealth, WealthText, "[wealth-plain]");
        Eq(t.Styled(QuoteStatKind.Budget), BudgetText, "OT-1 预算 styled 是预算的");
        Eq(t.Plain(QuoteStatKind.Budget), "[budget-plain]", "OT-2 预算 plain 是预算的");
        Eq(t.Styled(QuoteStatKind.Wealth), WealthText, "OT-3 财富 styled 是财富的");
        Eq(t.Plain(QuoteStatKind.Wealth), "[wealth-plain]", "OT-4 财富 plain 是财富的");
        
        t.Set(QuoteStatKind.Wealth, "[wealth2]", "[wealth-plain2]");
        Eq(t.Styled(QuoteStatKind.Budget), BudgetText, "OT-5 再写财富 ⇒ 预算 styled 不变");
        Eq(t.Plain(QuoteStatKind.Budget), "[budget-plain]", "OT-6 再写财富 ⇒ 预算 plain 不变");
        
        Check(t.Styled(QuoteStatKind.Wealth) != t.Styled(QuoteStatKind.Budget), "OT-7 财富/预算 styled 不同");
        Check(t.Plain(QuoteStatKind.Wealth) != t.Plain(QuoteStatKind.Budget), "OT-8 财富/预算 plain 不同");
        
        Eq(t.Styled(QuoteStatKind.Unknown), t.Styled(QuoteStatKind.Budget), "OT-9 Unknown 取预算桶");
        Eq(t.Plain(QuoteStatKind.Unknown), t.Plain(QuoteStatKind.Budget), "OT-10 Unknown plain 取预算桶");
        
        t.Clear();
        Eq(t.Styled(QuoteStatKind.Budget), "", "OT-11 Clear 清预算");
        Eq(t.Plain(QuoteStatKind.Wealth), "", "OT-12 Clear 清财富");
    }

    private static void SectionRegistry()
    {
        var reg = new QuoteOwnerRegistry();
        var oldStat = new object();      
        var newStat = new object();      

        reg.SetVariant(oldStat, 2);
        Eq(reg.VariantOf(newStat), 0,
            "G1 同一名字的**新实例**不会继承旧实例的轮次（按引用，不按 Equals/名字）");
        Eq(reg.VariantOf(oldStat), 2, "G2 旧实例自己的轮次还在");
        
        Eq(reg.Count, 1, "G3 只读未登记实例不会新增登记行");
        reg.SetVariant(newStat, 1);
        Eq(reg.Count, 2, "G4 显式写入才新增登记行");
        Eq(reg.VariantOf(newStat), 1, "G5 新实例写入后读到自己的轮次");

        
        int v = reg.VariantOf(null);
        Eq(v, 0, "G6 null 统计实例 ⇒ 轮次 0，不抛");
        reg.SetVariant(null, 2);
        Eq(reg.VariantOf(null), 2, "G7 null 统计实例也能记（用占位键）");
        reg.Forget(null);
        Eq(reg.VariantOf(null), 0, "G8 Forget(null) 生效且不抛");
    }
}
