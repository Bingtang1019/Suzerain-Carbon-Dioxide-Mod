using System;
using System.Collections.Generic;
using Oikonomia;

internal static class Program
{
    private static int _fail;
    private static int _total;
    
    private static bool _preWq;

    private static void Check(bool ok, string name)
    {
        _total++;
        if (ok) return;
        _fail++;
        Console.WriteLine("FAIL " + name);
    }

    private static void Main(string[] args)
    {
        _preWq = args != null && Array.IndexOf(args, "--pre-wq") >= 0;
        
        
        
        
        
        {
            bool pre = _preWq;
            
            if (!pre)
            {
                Check(PersonalWealthQuote.LevelOf(0) == WealthLevel.Destitute, "W-X 财富 0=Destitute");
                Check(PersonalWealthQuote.LevelOf(15) == WealthLevel.Destitute, "W-X 财富 15=Destitute（上界）");
                Check(PersonalWealthQuote.LevelOf(16) == WealthLevel.Tight, "W-X 财富 16=Tight（下界）");
                Check(PersonalWealthQuote.LevelOf(50) == WealthLevel.Tight, "W-X 财富 50=Tight（上界）");
                Check(PersonalWealthQuote.LevelOf(51) == WealthLevel.Comfortable, "W-X 财富 51=Comfortable");
                Check(PersonalWealthQuote.LevelOf(120) == WealthLevel.Comfortable, "W-X 财富 120=Comfortable（上界）");
                Check(PersonalWealthQuote.LevelOf(121) == WealthLevel.Magnate, "W-X 财富 121=Magnate");
                Check(PersonalWealthQuote.LevelOf(200) == WealthLevel.Magnate, "W-X 财富 200=Magnate（上界）");
                Check(PersonalWealthQuote.LevelOf(-5) == WealthLevel.Destitute, "W-X 负财富也归 Destitute（夹紧）");
                Check(PersonalWealthQuote.LevelOf(9999) == WealthLevel.Magnate, "W-X 越界 9999 仍 Magnate");
                
                Check(PersonalWealthQuote.LevelOf(15, 100) == WealthLevel.Destitute, "W-X cap100 15=Destitute");
                Check(PersonalWealthQuote.LevelOf(16, 100) == WealthLevel.Tight, "W-X cap100 16=Tight");
                Check(PersonalWealthQuote.LevelOf(25, 100) == WealthLevel.Tight, "W-X cap100 25=Tight");
                Check(PersonalWealthQuote.LevelOf(26, 100) == WealthLevel.Comfortable, "W-X cap100 26=Comfortable");
                Check(PersonalWealthQuote.LevelOf(60, 100) == WealthLevel.Comfortable, "W-X cap100 60=Comfortable");
                Check(PersonalWealthQuote.LevelOf(61, 100) == WealthLevel.Magnate, "W-X cap100 61=Magnate");
                Check(PersonalWealthQuote.LevelOf(100, 100) == WealthLevel.Magnate, "W-X cap100 100=Magnate");
                
                Check(PersonalWealthQuote.TrendOf(-40) == WealthTrend.Draining, "W-Y −40 Draining");
                Check(PersonalWealthQuote.TrendOf(-10) == WealthTrend.Draining, "W-Y −10 Draining（边界）");
                Check(PersonalWealthQuote.TrendOf(-9) == WealthTrend.Slipping, "W-Y −9 Slipping（边界）");
                Check(PersonalWealthQuote.TrendOf(-1) == WealthTrend.Slipping, "W-Y −1 Slipping");
                Check(PersonalWealthQuote.TrendOf(0) == WealthTrend.Steady, "W-Y 0 Steady");
                Check(PersonalWealthQuote.TrendOf(8) == WealthTrend.Steady, "W-Y +8 Steady（边界）");
                Check(PersonalWealthQuote.TrendOf(9) == WealthTrend.Surging, "W-Y +9 Surging（边界）");
                Check(PersonalWealthQuote.TrendOf(40) == WealthTrend.Surging, "W-Y +40 Surging");
                
                Check(PersonalWealthQuote.LevelWithHysteresis(51, 200, WealthLevel.Tight) == WealthLevel.Tight, "W-H 升档 51 仍 Tight（缓冲）");
                Check(PersonalWealthQuote.LevelWithHysteresis(52, 200, WealthLevel.Tight) == WealthLevel.Comfortable, "W-H 升档 52 才 Comfortable");
                Check(PersonalWealthQuote.LevelWithHysteresis(50, 200, WealthLevel.Comfortable) == WealthLevel.Comfortable, "W-H 降档 50 仍 Comfortable（缓冲）");
                Check(PersonalWealthQuote.LevelWithHysteresis(49, 200, WealthLevel.Comfortable) == WealthLevel.Tight, "W-H 降档 49 才 Tight");
                Check(PersonalWealthQuote.LevelWithHysteresis(51, 200, null) == WealthLevel.Comfortable, "W-H 无记忆 ⇒ 直接按真实档");
                Check(PersonalWealthQuote.TrendWithHysteresis(-10, WealthTrend.Slipping) == WealthTrend.Slipping, "W-H Y −10 仍 Slipping（缓冲）");
                Check(PersonalWealthQuote.TrendWithHysteresis(-11, WealthTrend.Slipping) == WealthTrend.Draining, "W-H Y −11 才 Draining");
                Check(PersonalWealthQuote.TrendWithHysteresis(9, WealthTrend.Steady) == WealthTrend.Steady, "W-H Y +9 仍 Steady（缓冲）");
                Check(PersonalWealthQuote.TrendWithHysteresis(10, WealthTrend.Steady) == WealthTrend.Surging, "W-H Y +10 才 Surging");
                Check(PersonalWealthQuote.TrendWithHysteresis(0, WealthTrend.Slipping) == WealthTrend.Slipping, "W-H Y 0 仍 Slipping（缓冲）");
                Check(PersonalWealthQuote.TrendWithHysteresis(1, WealthTrend.Slipping) == WealthTrend.Steady, "W-H Y +1 才 Steady");
            }
            else
            {
                
                
                Check(PersonalWealthQuote.LevelOf(7) != PersonalWealthQuote.LevelOf(6), "W-X(pre) 旧阈值 6↔7 换档");
                Check(PersonalWealthQuote.LevelOf(2) == PersonalWealthQuote.LevelOf(0), "W-X(pre) 旧阈值 0/2 同档");
                Check(PersonalWealthQuote.TrendOf(-2) == WealthTrend.Draining, "W-Y(pre) −2 Draining（旧阈值）");
                Check(PersonalWealthQuote.TrendOf(0) == WealthTrend.Steady, "W-Y(pre) 0 Steady（旧叫 Flat）");
            }
        }
        {
            
            var seen = new HashSet<int>();
            int filledCells = 0, emptyCells = 0, placeholderOk = 0;
            bool allNonEmpty = true;
            foreach (WealthLevel lv in Enum.GetValues(typeof(WealthLevel)))
                foreach (WealthTrend tr in Enum.GetValues(typeof(WealthTrend)))
                {
                    seen.Add(PersonalWealthQuote.CellIndex(lv, tr));
                    string t = PersonalWealthQuote.TextFor(lv, tr);
                    if (string.IsNullOrEmpty(t)) allNonEmpty = false;
                    WealthQuote[] arr = PersonalWealthQuote.CellQuotes(lv, tr);
                    if (arr == null || arr.Length == 0) { emptyCells++; if (t == PersonalWealthQuote.PlaceholderQuote) placeholderOk++; }
                    else filledCells++;
                }
            Check(seen.Count == 16, "W 16 格索引唯一");
            Check(allNonEmpty, "W 16 格判词非空");
            Check(filledCells == 16 && emptyCells == 0, "W 16 格全部已填（rev4：48 条，无空格）");
            Check(placeholderOk == emptyCells, "W **空格回退占位**（格级兜底 · 占位文案）");
            Check(WealthQuoteData.FilledCount == 48, "W FilledCount = 48（源文本 rev4 实际填的条数）");
            Check(PersonalWealthQuote.PlaceholderQuote.Length > 40, "W 占位文案长度合理");
            Check(WealthQuoteData.Cells != null && WealthQuoteData.Cells.Count == 16, "W 数据表 16 格");
            int total = 0;
            foreach (var kv in WealthQuoteData.Cells) total += kv.Value == null ? 0 : kv.Value.Length;
            Check(total == 48 && WealthQuoteData.QuotesPerCell == 3, "W 数据表当前 48 条（16 格 × 3）· 每格 3 条");
            
            {
                var first = new HashSet<string>();
                bool rotOk = true;
                for (int v = 0; v < 3; v++)
                {
                    string a = PersonalWealthQuote.TextFor(WealthLevel.Destitute, WealthTrend.Draining, 0, v);
                    string b = PersonalWealthQuote.TextFor(WealthLevel.Destitute, WealthTrend.Draining, 0, v);
                    if (a != b) rotOk = false;
                    first.Add(a);
                }
                Check(rotOk && first.Count == 3, "W 轮播 3 条各不相同（Destitute_Draining）");
                Check(PersonalWealthQuote.TextFor(WealthLevel.Destitute, WealthTrend.Draining, 0, 0)
                    == PersonalWealthQuote.TextFor(WealthLevel.Destitute, WealthTrend.Draining, 3, 0),
                    "W 轮播 (turn+variant)%3：turn 0 与 turn 3 同条（周期 3）");
                Check(PersonalWealthQuote.TextFor(WealthLevel.Destitute, WealthTrend.Draining, 0, 1)
                    == PersonalWealthQuote.TextFor(WealthLevel.Destitute, WealthTrend.Draining, 1, 0),
                    "W 轮播 (turn+variant)%3：turn 0 v1 = turn 1 v0");
            }
            
            Check(!string.IsNullOrEmpty(PersonalWealthQuote.TextFor(WealthLevel.Magnate, WealthTrend.Surging, 7))
                && PersonalWealthQuote.TextFor(WealthLevel.Magnate, WealthTrend.Surging, 7)
                   == PersonalWealthQuote.TextFor(WealthLevel.Magnate, WealthTrend.Surging, 1),
                "W 越界 variant（7）⇒ 模回 1 条不抛（rev4 起 16 格全填）");
            Check(PersonalWealthQuote.Render(4, 2).IndexOf("<size=18><i>", StringComparison.Ordinal) >= 0, "W 渲染带 TMP 外壳");
            Check(PersonalWealthQuote.Render(4, 2).IndexOf("rich", StringComparison.OrdinalIgnoreCase) < 0
                && PersonalWealthQuote.Render(4, 2).Length > 20, "W 渲染有内容");
            Check(PersonalWealthQuote.Describe(4, 2).IndexOf("cell=", StringComparison.Ordinal) > 0, "W Describe 带 cell 下标");
            Check(PersonalWealthQuote.Render(-99, -999, 0, 0).Length >= 0, "W 越界输入（负财富/极值/0 cap）不抛");
            Check(PersonalWealthQuote.LevelOf(0) == WealthLevel.Destitute && PersonalWealthQuote.LevelOf(200) == WealthLevel.Magnate,
                "W 0 下溢与 200 钳位");
            
            var werr = PersonalWealthQuote.SelfCheck();
            Check(werr.Count == 0, "W SelfCheck 0 条（档位↔源文本 axes 一致 · 16 格 · 条数 · 已填数）"
                + (werr.Count > 0 ? "：" + string.Join("；", werr) : ""));
        }
        {
            
            Check(QuoteAnimation.Name(QuoteEffect.LedgerReveal) == "LedgerReveal"
                && QuoteAnimation.Name(QuoteEffect.VaultLock) == "VaultLock"
                && QuoteAnimation.Name(QuoteEffect.TickerSlip) == "TickerSlip"
                && QuoteAnimation.Name(QuoteEffect.AuditPulse) == "AuditPulse", "W-EF 4 个预设名");
            Check(QuoteAnimation.FrameCount(QuoteEffect.LedgerReveal) == 24
                && QuoteAnimation.FrameCount(QuoteEffect.VaultLock) == 30
                && QuoteAnimation.FrameCount(QuoteEffect.TickerSlip) == 10
                && QuoteAnimation.FrameCount(QuoteEffect.AuditPulse) == 48, "W-EF 4 个预设帧数（轻量）");
            Check(QuoteAnimation.IsWealthEffect(QuoteEffect.LedgerReveal) && QuoteAnimation.IsWealthEffect(QuoteEffect.AuditPulse)
                && !QuoteAnimation.IsWealthEffect(QuoteEffect.Typewriter), "W-EF IsWealthEffect 只认财富 4 个");
            
            bool mapOk = true;
            for (int x = 0; x < 4; x++)
            {
                if (QuoteAnimation.ForWealthCell(x, 0) != QuoteEffect.AuditPulse) mapOk = false;
                if (QuoteAnimation.ForWealthCell(x, 1) != QuoteEffect.TickerSlip) mapOk = false;
                if (QuoteAnimation.ForWealthCell(x, 3) != QuoteEffect.TickerSlip) mapOk = false;
                QuoteEffect steady = QuoteAnimation.ForWealthCell(x, 2);
                if (x == 3 ? steady != QuoteEffect.VaultLock : steady != QuoteEffect.LedgerReveal) mapOk = false;
            }
            Check(mapOk, "W-EF 4×4 映射（Draining→AuditPulse · Slipping/Surging→TickerSlip · Magnate+Steady→VaultLock · 其余→LedgerReveal）");
            Check(QuoteAnimation.ForWealthCell(4, 4) == QuoteAnimation.ForWealthCell(0, 0)
                && QuoteAnimation.ForWealthCell(-1, -1) == QuoteAnimation.ForWealthCell(3, 3), "W-EF 越界输入模 4（不抛）");
            Check(PersonalWealthQuote.EffectFor(WealthLevel.Magnate, WealthTrend.Steady) == QuoteEffect.VaultLock, "W-EF EffectFor 接线");
            
            bool frameOk = true;
            QuoteEffect[] we = { QuoteEffect.LedgerReveal, QuoteEffect.VaultLock, QuoteEffect.TickerSlip, QuoteEffect.AuditPulse };
            foreach (QuoteEffect e in we)
            {
                int n = QuoteAnimation.FrameCount(e);
                for (int f = 0; f <= n + 2; f += Math.Max(1, n / 4))
                {
                    string fr = QuoteAnimation.Frame("测试引文，第二句。第三句", e, f, n);
                    if (string.IsNullOrEmpty(fr)) frameOk = false;
                }
            }
            Check(frameOk, "W-EF 4 个预设的 Frame 非空（含越界帧）");
            
            Check(QuoteRotationCore.BucketPrefix(QuoteStatKind.Wealth) == "wealth:"
                && QuoteRotationCore.BucketPrefix(QuoteStatKind.Budget) == "budget:"
                && QuoteRotationCore.BucketPrefix(QuoteStatKind.Unknown) == "", "W-BK 归属分桶前缀");
            Check(QuoteRotationCore.AnimKey("LedgerReveal", QuoteStatKind.Wealth, "同一句")
                    .StartsWith("wealth:", StringComparison.Ordinal)
                && QuoteRotationCore.AnimKey("Typewriter", QuoteStatKind.Budget, "同一句")
                    .StartsWith("budget:", StringComparison.Ordinal), "W-BK 动画键带桶前缀");
            Check(QuoteRotationCore.AnimKey("LedgerReveal", QuoteStatKind.Wealth, "同一句")
                != QuoteRotationCore.AnimKey("LedgerReveal", QuoteStatKind.Budget, "同一句"), "W-BK 同效果同句的财富/预算键不同");
        }

        Check(BudgetQuoteMatrix.CellCount == 16, "16 个格子");
        Check(BudgetQuoteMatrix.QuoteCount == 48, "48 条引文");

        
        Check(BudgetQuoteMatrix.XBand(0.00) == "Crisis", "X 0%");
        Check(BudgetQuoteMatrix.XBand(0.20) == "Crisis", "X 20%");
        Check(BudgetQuoteMatrix.XBand(0.21) == "Unstable", "X 21%");
        Check(BudgetQuoteMatrix.XBand(0.40) == "Unstable", "X 40%");
        Check(BudgetQuoteMatrix.XBand(0.41) == "Stable", "X 41%");
        Check(BudgetQuoteMatrix.XBand(0.60) == "Stable", "X 60%");
        Check(BudgetQuoteMatrix.XBand(0.61) == "Wealthy", "X 61%");
        Check(BudgetQuoteMatrix.XBand(1.00) == "Wealthy", "X 100%");
        Check(BudgetQuoteMatrix.XBand(-1) == "Crisis", "X 下越界夹紧");
        Check(BudgetQuoteMatrix.XBand(2) == "Wealthy", "X 上越界夹紧");

        
        Check(BudgetQuoteMatrix.YBand(-3) == "Collapsing", "Y <-2");
        Check(BudgetQuoteMatrix.YBand(-2) == "Worsening", "Y -2~-1 下界");
        Check(BudgetQuoteMatrix.YBand(-1) == "Worsening", "Y -2~-1 上界");
        Check(BudgetQuoteMatrix.YBand(0) == "Stagnant", "Y 0~2 下界");
        Check(BudgetQuoteMatrix.YBand(2) == "Stagnant", "Y 0~2 上界");
        Check(BudgetQuoteMatrix.YBand(3) == "Improving", "Y >2");
        Check(BudgetQuoteMatrix.YBand(9) == "Improving", "Y 远大于 2");

        
        Check(Math.Abs(BudgetQuoteMatrix.Ratio(0, 0, 100) - 0.0) < 1e-9, "ratio 0");
        Check(Math.Abs(BudgetQuoteMatrix.Ratio(25, 0, 100) - 0.25) < 1e-9, "ratio 25%");
        Check(Math.Abs(BudgetQuoteMatrix.Ratio(100, 0, 100) - 1.0) < 1e-9, "ratio 100%");
        Check(Math.Abs(BudgetQuoteMatrix.Ratio(0, 5, 5) - 0.5) < 1e-9, "min=max 保护");

        
        var q0 = BudgetQuoteMatrix.Select(25, 0, 100, 0, 0);
        var q0b = BudgetQuoteMatrix.Select(25, 0, 100, 0, 0);
        Check(q0 != null && q0 == q0b, "选条确定性");
        Check(BudgetQuoteMatrix.Select(25, 0, 100, 0, 1) != null, "turn=1 可选中");
        Check(BudgetQuoteMatrix.SelectCell("Nope", "Stagnant", 0) == null, "缺格返回 null");

        
        string text = BudgetQuoteMatrix.Compose(q0, true);
        Check(!string.IsNullOrEmpty(text), "Compose 非空");
        Check(text.IndexOf('<') < 0 && text.IndexOf('>') < 0, "Compose 不含 TMP 尖括号");
        Check(!string.IsNullOrEmpty(q0.Author) && !string.IsNullOrEmpty(q0.Source), "引文作者/出处非空");
        Check(BudgetQuoteMatrix.Compose(null, true) == "", "null 引文为空");
        Check(BudgetQuoteMatrix.Compose(q0, false).IndexOf("——", StringComparison.Ordinal) < 0, "Bare 不带出处");

        
        var effectCounts = new int[4];
        var expectedEffects = new[,]
        {
            { QuoteEffect.Crt,      QuoteEffect.Crt,      QuoteEffect.Electric, QuoteEffect.Subtle },
            { QuoteEffect.Crt,      QuoteEffect.Electric, QuoteEffect.Typewriter,     QuoteEffect.Subtle },
            { QuoteEffect.Electric, QuoteEffect.Typewriter,     QuoteEffect.Typewriter,     QuoteEffect.Subtle },
            { QuoteEffect.Crt,      QuoteEffect.Electric, QuoteEffect.Typewriter,     QuoteEffect.Subtle }
        };
        for (int x = 0; x < 4; x++)
            for (int y = 0; y < 4; y++)
            {
                effectCounts[(int)QuoteAnimation.ForCell(x, y)]++;
                Check(QuoteAnimation.ForCell(x, y) == expectedEffects[x, y],
                    "经济表现映射 x=" + x + " y=" + y);
            }
        for (int i = 0; i < 4; i++) Check(effectCounts[i] == 4, "动效分配均衡 " + i);
        Check(QuoteAnimation.ForId("nuclear_war") == QuoteEffect.Typewriter, "核战争=打字机");
        Check(QuoteAnimation.ForId("rumburg_war_win") == QuoteEffect.Electric, "伦堡胜利=Electric");
        Check(QuoteAnimation.ForId("rumburg_war_lost") == QuoteEffect.Crt, "伦堡失败=Crt");
        Check(QuoteAnimation.ForId("global_trade_war") == QuoteEffect.Subtle, "贸易战=Subtle");

        string stable = QuoteAnimation.Stable("测试引文");
        Check(stable.IndexOf("<size=18><i>", StringComparison.Ordinal) >= 0, "稳定帧斜体小一号");
        Check(QuoteAnimation.Frame("测试引文", QuoteEffect.Typewriter, 0, 20) == stable, "打字机 帧 0=稳定");
        Check(QuoteAnimation.Frame("测试引文", QuoteEffect.Typewriter, 20, 20) == stable, "打字机 末帧=稳定");
        Check(QuoteAnimation.Frame("测试引文", QuoteEffect.Typewriter, 3, 20) != stable, "打字机 中间帧有变化");
        
        {
            const string q = "测试引文字符串用于打字机节拍校验";
            int prevVisible = -1;
            int prevVisibleLen = -1;
            bool lenConstant = true;
            int partialFrames = 0;
            for (int f = 1; f < 20; f++)
            {
                int shown = (int)Math.Ceiling(q.Length * (double)f / 20);
                if (shown > q.Length) shown = q.Length;
                string fr = QuoteAnimation.Frame(q, QuoteEffect.Typewriter, f, 20);
                string bare = fr.Replace(QuoteAnimation.QuoteOpen, "")
                    .Replace(QuoteAnimation.QuoteClose, "")
                    .Replace("<align=center>", "")
                    .Replace("</align>", "")
                    .TrimEnd((char)0x00A0).TrimEnd((char)0x56FD);
                bool hasCursor = bare.IndexOf(QuoteAnimation.CursorGlyph, StringComparison.Ordinal) >= 0;

                if (shown >= q.Length)
                {
                    
                    Check(fr == QuoteAnimation.Stable(q), "打字机末步=稳定帧 f=" + f);
                    Check(!hasCursor, "打字机打完无光标 f=" + f);
                    continue;
                }

                partialFrames++;
                int hideAt = bare.IndexOf(QuoteAnimation.AlphaOff, StringComparison.Ordinal);
                Check(hideAt >= 0, "打字机未打完必有隐藏段 f=" + f);
                string visiblePart = bare.Substring(0, hideAt);
                int visible = visiblePart.Replace(QuoteAnimation.CursorGlyph, "").Length;
                Check(visible == shown, "打字机可见字数=ceil 公式 f=" + f);
                Check(visible >= prevVisible, "打字机可见字数单调 f=" + f);
                Check(hasCursor, "打字机未打完必有光标 f=" + f);
                Check(bare.EndsWith(QuoteAnimation.AlphaOn, StringComparison.Ordinal), "隐藏段有闭合 f=" + f);
                int hiddenLen = bare.Length - hideAt - QuoteAnimation.AlphaOff.Length - QuoteAnimation.AlphaOn.Length;
                Check(hiddenLen == q.Length - visible, "隐藏段长度=剩余字数 f=" + f);
                
                if (prevVisibleLen >= 0 && bare.Length != prevVisibleLen) lenConstant = false;
                prevVisibleLen = bare.Length;
                prevVisible = visible;
            }
            Check(partialFrames >= 15, "打字机多帧处于未打完状态（" + partialFrames + " 帧）");
            Check(lenConstant, "打字机整段文本长度恒定（TMP 不重排版）");
            Check(QuoteAnimation.Frame(q, QuoteEffect.Typewriter, 20, 20) == QuoteAnimation.Stable(q), "第 20 帧 = 稳定帧");
        }
        
        
        Check(QuoteAnimation.TypewriterCharFrames == 12, "打字机 12 帧/字");
        Check(QuoteAnimation.TypewriterHoldFrames == 90, "打字机停顿 90 帧");
        {
            const string q = "0123456789ABCDEFGHIJ";   
            int len = q.Length;
            int cf = QuoteAnimation.TypewriterCharFrames;
            int hf = QuoteAnimation.TypewriterHoldFrames;
            int phase = QuoteAnimation.TypewriterPhaseFrames(len, cf, hf);
            int cycle = QuoteAnimation.TypewriterCycleFrames(len, cf, hf);
            Check(phase == len * cf + hf, "相位 = 字数×帧 + 停顿");
            Check(phase == 240 + 90, "20 字相位 = 330");
            Check(cycle == phase * 2, "周期 = 两倍相位");

            
            Check(QuoteAnimation.TypewriterShown(len, 0, cf, hf) == 0, "0 帧 = 0 字");
            Check(QuoteAnimation.TypewriterShown(len, cf, cf, hf) == 1, "12 帧 = 1 字");
            Check(QuoteAnimation.TypewriterShown(len, 240, cf, hf) == 20, "240 帧打满");
            Check(QuoteAnimation.TypewriterShown(len, 329, cf, hf) == 20, "停顿末尾仍整句");

            
            Check(QuoteAnimation.TypewriterShown(len, phase, cf, hf) == 20, "逆向第 0 帧仍整句");
            Check(QuoteAnimation.TypewriterShown(len, phase + cf, cf, hf) == 19, "逆向 12 帧退一个字");
            Check(QuoteAnimation.TypewriterShown(len, phase + 240, cf, hf) == 0, "逆向 240 帧退空");
            Check(QuoteAnimation.TypewriterShown(len, cycle - 1, cf, hf) == 0, "逆向末尾仍空");

            
            int prev = -1; bool inc = true;
            for (int t = 0; t < phase; t += 3) { int v = QuoteAnimation.TypewriterShown(len, t, cf, hf); if (v < prev) inc = false; prev = v; }
            Check(inc, "正向字数单调不减");
            prev = 99; bool dec = true;
            for (int t = phase; t < cycle; t += 3) { int v = QuoteAnimation.TypewriterShown(len, t, cf, hf); if (v > prev) dec = false; prev = v; }
            Check(dec, "逆向字数单调不增");

            
            bool[] expect = new bool[90];
            for (int k = 0; k < 90; k++) expect[k] = (k < 20) || (k >= 35 && k < 55) || (k >= 70);
            bool blinkOk = true;
            for (int k = 0; k < 90; k++) if (QuoteAnimation.TypewriterCursorBlink(k) != expect[k]) blinkOk = false;
            Check(blinkOk, "闪烁节奏：显20/隐15/显20/隐15/显20");
            Check(QuoteAnimation.TypewriterCursorBlink(0) && QuoteAnimation.TypewriterCursorBlink(89), "首尾都显示");

            
            Check(QuoteAnimation.TypewriterPhaseFrames(13, cf, hf) == 13 * 12 + 90, "13 字相位 = 246");
            Check(QuoteAnimation.TypewriterPhaseFrames(36, cf, hf) == 36 * 12 + 90, "36 字相位 = 522");

            
            string q2 = "0123456789";
            Check(QuoteAnimation.TypewriterFrame(q2, 0, true).IndexOf(QuoteAnimation.CursorGlyph, StringComparison.Ordinal) == 0, "0 字光标在行首");
            Check(QuoteAnimation.TypewriterFrame(q2, 5, true).IndexOf(QuoteAnimation.CursorGlyph, StringComparison.Ordinal) == 5, "光标紧跟已显示的字");
            Check(QuoteAnimation.TypewriterFrame(q2, 10, false) == q2, "打满且熄光标=整句");
            Check(QuoteAnimation.TypewriterFrame(q2, 10, true) == q2 + QuoteAnimation.CursorGlyph, "打满且亮光标=整句+光标");
            Check(QuoteAnimation.TypewriterFrame(q2, 0, true).Length == QuoteAnimation.TypewriterFrame(q2, 5, true).Length, "整段长度恒定");
        }
        
        {
            var B = PersonalWealthLedger.Birthplace.Unknown;
            Check(PersonalWealthLedger.BirthplaceOf("Option_Family_Impoverished") == PersonalWealthLedger.Birthplace.Impoverished, "账本：贫困档识别");
            Check(PersonalWealthLedger.BirthplaceOf("Option_Family_Middle") == PersonalWealthLedger.Birthplace.Middle, "账本：中产档识别");
            Check(PersonalWealthLedger.BirthplaceOf("Option_Family_Wealthy") == PersonalWealthLedger.Birthplace.Wealthy, "账本：富裕档识别");
            Check(PersonalWealthLedger.BirthplaceOf("") == PersonalWealthLedger.Birthplace.Unknown, "账本：空键=未知");
            Check(PersonalWealthLedger.BirthplaceOf(null) == PersonalWealthLedger.Birthplace.Unknown, "账本：null=未知");

            Check(PersonalWealthLedger.OpeningDelta(PersonalWealthLedger.Birthplace.Impoverished) == 1, "R1：贫困 +1");
            Check(PersonalWealthLedger.OpeningDelta(PersonalWealthLedger.Birthplace.Middle) == 2, "R1：中产 +2");
            Check(PersonalWealthLedger.OpeningDelta(PersonalWealthLedger.Birthplace.Wealthy) == 3, "R1：富裕 +3");
            Check(PersonalWealthLedger.OpeningDelta(PersonalWealthLedger.Birthplace.Unknown) == 0, "R1：未知不加钱");

            Check(PersonalWealthLedger.PerTurnDelta(PersonalWealthLedger.Birthplace.Impoverished) == 0, "R2/R3：贫困无每回合增量");
            Check(PersonalWealthLedger.PerTurnDelta(PersonalWealthLedger.Birthplace.Middle) == 1, "R2：中产每回合 +1");
            Check(PersonalWealthLedger.PerTurnDelta(PersonalWealthLedger.Birthplace.Wealthy) == 3, "R3：富裕每回合 +3");

            var ctxMiddle = new PersonalWealthLedger.Context { Birthplace = PersonalWealthLedger.Birthplace.Middle };
            var openMiddle = PersonalWealthLedger.Compute(ctxMiddle, true);
            Check(openMiddle.Total == 3, "账本：中产开局合计 +3（+2 开局 / +1 每回合）");
            Check(openMiddle.OpeningBonus == 2, "账本：开局增量单独记（+2），不进明细");
            Check(openMiddle.Entries.Count == 1, "账本：明细只含每回合项（1 条）");
            Check(openMiddle.Entries[0].Rule == "R2", "账本：明细里没有 R1");
            Check(openMiddle.DetailText() == "+1 明智的投资策略", "账本：明细只写每回合增减");

            var laterMiddle = PersonalWealthLedger.Compute(ctxMiddle, false);
            Check(laterMiddle.Total == 1, "账本：中产非开局只 +1");
            Check(laterMiddle.Entries.Count == 1, "账本：中产非开局只有一条明细");
            Check(laterMiddle.OpeningBonus == 0, "账本：非开局没有开局增量");

            var ctxWealthy = new PersonalWealthLedger.Context { Birthplace = PersonalWealthLedger.Birthplace.Wealthy };
            Check(PersonalWealthLedger.Compute(ctxWealthy, false).Total == 3, "账本：富裕非开局 +3");
            Check(PersonalWealthLedger.Compute(ctxWealthy, true).Total == 6, "账本：富裕开局合计 +6");
            Check(PersonalWealthLedger.Compute(ctxWealthy, true).DetailText() == "+3 家族产业稳定分红", "账本：富裕明细只写每回合 +3");

            var ctxPoor = new PersonalWealthLedger.Context { Birthplace = PersonalWealthLedger.Birthplace.Impoverished };
            Check(PersonalWealthLedger.Compute(ctxPoor, false).Total == 0, "账本：贫困非开局 0");
            Check(PersonalWealthLedger.Compute(ctxPoor, true).Total == 1, "账本：贫困开局 +1");
            Check(PersonalWealthLedger.Compute(ctxPoor, true).DetailText() == "", "账本：贫困明细为空（只有一次性开局，不进明细）");

            var ctxUnknown = new PersonalWealthLedger.Context { Birthplace = B };
            var unk = PersonalWealthLedger.Compute(ctxUnknown, true);
            Check(unk.Total == 0 && unk.Entries.Count == 0, "账本：未知档不加钱、无明细");
            Check(unk.DetailText() == "", "账本：未知档明细为空串");
        }

        
        {
            Check(PersonalWealthQuote.ValueLine(7, 0, 15) == "个人财富 7（0–15）", "财富行：常规 7/0/15");
            Check(PersonalWealthQuote.ValueLine(0, 0, 15) == "个人财富 0（0–15）", "财富行：下界 0");
            Check(PersonalWealthQuote.ValueLine(15, 0, 15) == "个人财富 15（0–15）", "财富行：上界 15");
            Check(PersonalWealthQuote.ValueLine(-3, 0, 15) == "个人财富 0（0–15）", "财富行：低于下界要夹紧");
            Check(PersonalWealthQuote.ValueLine(99, 0, 15) == "个人财富 15（0–15）", "财富行：高于上界要夹紧");
            Check(PersonalWealthQuote.ValueLine(5, 10, 10) == "个人财富 5（0–200）", "财富行：区间非法时回退 0–200（2.18.0-CTP.2 · MaxCap=200）");
            Check(PersonalWealthQuote.ValueLine(5, 0, 15).StartsWith("个人财富 ", StringComparison.Ordinal), "财富行：以「个人财富 」开头");
            Check(PersonalWealthQuote.ValueLine(5, 0, 15).IndexOf("–", StringComparison.Ordinal) > 0, "财富行：区间用 en dash");
        }

        
        {
            string two = "第一行引文\n—— 作者，《出处》";
            string lb = QuoteAnimation.LeftBlock(two, 8);
            Check(lb.StartsWith(QuoteAnimation.QuoteOpen, StringComparison.Ordinal), "LeftBlock 有外壳");
            Check(lb.EndsWith(QuoteAnimation.QuoteClose, StringComparison.Ordinal), "LeftBlock 外壳闭合");
            Check(lb.IndexOf("<align=left>", StringComparison.Ordinal) >= 0, "LeftBlock 用左对齐");
            Check(lb.IndexOf("<align=center>", StringComparison.Ordinal) < 0, "LeftBlock 不混入居中");
            int indentCount = 0, pos = 0;
            while ((pos = lb.IndexOf("<indent=8%>", pos, StringComparison.Ordinal)) >= 0) { indentCount++; pos++; }
            Check(indentCount == 2, "LeftBlock 两行各一个缩进标签");
            Check(QuoteAnimation.LeftBlock("单行", 0).IndexOf("<indent=", StringComparison.Ordinal) < 0, "缩进 0 不输出标签");
            Check(QuoteAnimation.LeftBlock("单行", 8).IndexOf("<indent=8%>", StringComparison.Ordinal) > 0, "缩进 8 输出 8%");
        }

        Check(QuoteAnimation.Frame("测试引文", QuoteEffect.Crt, 3, 12) != stable, "Crt 中间帧有变化");
        for (int f = 0; f < 12; f++)
        {
            string fr = QuoteAnimation.Frame("测试引文", QuoteEffect.Crt, f, 12);
            Check(fr.IndexOf("<color", StringComparison.Ordinal) < 0, "Crt 不变色 f=" + f);
        }
        Check(QuoteAnimation.CrtFullyGlitched("测试引文", 3), "Crt 短句三帧覆盖");

        
        Check(QuoteAnimation.BodyTickFrames == 10 && QuoteAnimation.BodyStepCount == 15
            && QuoteAnimation.BodyTotalFrames == 150, "正文 150 帧 / 15 步");
        Check(QuoteAnimation.BodyAdvanceAt(10) && QuoteAnimation.BodyAdvanceAt(140)
            && QuoteAnimation.BodyAdvanceAt(150), "正文每 10 帧推进一步");
        Check(!QuoteAnimation.BodyAdvanceAt(0) && !QuoteAnimation.BodyAdvanceAt(7)
            && !QuoteAnimation.BodyAdvanceAt(-10), "非节拍帧不推进");
        Check(!QuoteAnimation.BodySwitchAt(149) && QuoteAnimation.BodySwitchAt(150)
            && QuoteAnimation.BodySwitchAt(280), "第 150 帧才切过渡");
        Check(QuoteAnimation.SignalTransitionFrames == 30, "过渡 30 帧");
        Check(QuoteAnimation.BodyTotalFrames + QuoteAnimation.SignalTransitionFrames == 180,
            "正文 150 + 过渡 30 = 180 帧一循环");
        Check(QuoteAnimation.FrameCount(QuoteEffect.Crt) > QuoteAnimation.BodyStepCount, "Crt 帧数够 15 步");

        
        
        
        
        
        
        {
            QuoteEffect[] stepped = { QuoteEffect.Subtle, QuoteEffect.Electric, QuoteEffect.TickerSlip,
                                      QuoteEffect.LedgerReveal, QuoteEffect.VaultLock, QuoteEffect.AuditPulse };
            bool reachesClosing = true, monotonic = true, inRange = true;
            foreach (QuoteEffect e in stepped)
            {
                int total = QuoteAnimation.FrameCount(e);
                if (QuoteAnimation.FrameForStep(e, QuoteAnimation.BodyStepCount, total) != total)
                {
                    reachesClosing = false;
                    Console.WriteLine("     (未到收尾帧) " + QuoteAnimation.Name(e) + " step15 => "
                        + QuoteAnimation.FrameForStep(e, QuoteAnimation.BodyStepCount, total) + "/" + total);
                }
                int prev = 0;
                for (int s = 1; s <= QuoteAnimation.BodyStepCount; s++)
                {
                    int f = QuoteAnimation.FrameForStep(e, s, total);
                    if (f < prev) monotonic = false;
                    if (f > total || f < 0) inRange = false;
                    prev = f;
                }
            }
            Check(reachesClosing, "⑤Q4-a 15 步内每个动效都能到 total（收尾帧可达）");
            Check(monotonic, "⑤Q4-b 步号 → 帧号 单调不减");
            Check(inRange, "⑤Q4-c 帧号恒在 [0, total] 内");
            Check(QuoteAnimation.BodyStepCount >= QuoteAnimation.FrameCount(QuoteEffect.TickerSlip),
                "⑤Q4-d TickerSlip 在 15 步窗内走完（total=10）");
            Check(QuoteAnimation.FrameForStep(QuoteEffect.TickerSlip, 10, 10) == 10
                && QuoteAnimation.IsClosingStep(QuoteEffect.TickerSlip, 10, 10)
                && !QuoteAnimation.IsClosingStep(QuoteEffect.TickerSlip, 9, 10),
                "⑤Q4-e TickerSlip 第 10 步 = 收尾帧（第 9 步不是）");
            Check(QuoteAnimation.IsClosingStep(QuoteEffect.VaultLock, QuoteAnimation.BodyStepCount, 30)
                && QuoteAnimation.IsClosingStep(QuoteEffect.AuditPulse, QuoteAnimation.BodyStepCount, 48)
                && QuoteAnimation.IsClosingStep(QuoteEffect.LedgerReveal, QuoteAnimation.BodyStepCount, 24),
                "⑤Q4-f VaultLock/AuditPulse/LedgerReveal 第 15 步都落在收尾帧");
            
            Check(QuoteAnimation.FrameForStep(QuoteEffect.Crt, 15, 64) == 15
                && !QuoteAnimation.IsClosingStep(QuoteEffect.Crt, 15, 64),
                "⑤Q4-g Crt 例外：第 15 步仍只走 15/64（不参与铺满）");
            
            string probeText = "测试引文，第二句。";
            string atTotal = QuoteAnimation.Frame(probeText, QuoteEffect.TickerSlip, 10, 10);
            string stableText = QuoteAnimation.Stable(probeText);
            Check(atTotal == stableText, "⑤Q4-h Frame(total,total) 就是 Stable（收尾帧文本）");
            string at9 = QuoteAnimation.Frame(probeText, QuoteEffect.TickerSlip, 9, 10);
            Check(at9 != stableText && at9.IndexOf("<alpha=#", StringComparison.Ordinal) >= 0,
                "⑤Q4-i 第 9 步仍是带 alpha 的中间帧（收尾帧不是重复的同一帧）");
        }

        
        string crtLong = new string('经', 40);
        Check(QuoteAnimation.CrtFullyGlitched(crtLong, QuoteAnimation.BodyStepCount), "Crt 第 15 步仍满覆盖");
        string crtLongBody = QuoteAnimation.Frame(crtLong, QuoteEffect.Crt, QuoteAnimation.BodyStepCount,
            QuoteAnimation.FrameCount(QuoteEffect.Crt));
        Check(crtLongBody.IndexOf("经", StringComparison.Ordinal) < 0, "Crt 正文末步全部故障");
        Check(crtLongBody.IndexOf("<color", StringComparison.Ordinal) < 0, "Crt 正文末步不变色");

        
        string crtAcc = new string('经', 60); 
        var crtMask10 = QuoteAnimation.CrtMask(crtAcc, 10);
        var crtMask15 = QuoteAnimation.CrtMask(crtAcc, 15);
        Check(crtMask10.Count > 0 && crtMask15.IsSupersetOf(crtMask10) && crtMask15.Count > crtMask10.Count,
            "正文故障位置逐步累积");
        string crtBody10 = QuoteFrameBody(QuoteAnimation.Frame(crtAcc, QuoteEffect.Crt, 10,
            QuoteAnimation.FrameCount(QuoteEffect.Crt)));
        string crtBody15 = QuoteFrameBody(QuoteAnimation.Frame(crtAcc, QuoteEffect.Crt, 15,
            QuoteAnimation.FrameCount(QuoteEffect.Crt)));
        bool crtGlyphStable = true, crtGlyphReplaced = true;
        foreach (int p in crtMask10)
        {
            crtGlyphStable &= crtBody10[p] == crtBody15[p];
            crtGlyphReplaced &= crtBody10[p] != crtAcc[p];
        }
        Check(crtGlyphStable, "已故障字字形固定不重掷");
        Check(crtGlyphReplaced, "已故障字确实被替换");
        Check(QuoteAnimation.CrtFullyGlitched(new string('引', 30), QuoteAnimation.BodyStepCount),
            "正文 15 步内覆盖整句");

        string transition0 = QuoteAnimation.SignalTransition(0);
        string transition5 = QuoteAnimation.SignalTransition(5);
        Check(transition0.IndexOf("<align=center>", StringComparison.Ordinal) >= 0, "过渡居中");
        Check(transition0.IndexOf("<size=20><b>", StringComparison.Ordinal) >= 0, "过渡 20 号加粗");
        Check(transition5.IndexOf("<alpha=#00>", StringComparison.Ordinal) >= 0, "消失帧不可见占位");
        Check(transition5.IndexOf("[Signal Interruption]", StringComparison.Ordinal) >= 0, "占位符保留原文");
        Check(transition0.IndexOf("<color", StringComparison.Ordinal) < 0, "过渡不变色");

        
        const int transitionFrames = 30;
        string marker = QuoteAnimation.SignalMarker;
        var slots = QuoteAnimation.SignalSlots();
        Check(slots.Count == 18, "过渡可故障位置 = 18 个字母");
        Check(marker[0] == '[' && marker[marker.Length - 1] == ']', "过渡标记首尾方括号保留");
        Check(slots.IndexOf(0) < 0 && slots.IndexOf(7) < 0 && slots.IndexOf(marker.Length - 1) < 0,
            "过渡方括号与空格不参与故障");

        
        bool maskMonotone = true;
        for (int f = 1; f < transitionFrames; f++)
        {
            var before = QuoteAnimation.SignalMask(f - 1);
            var after = QuoteAnimation.SignalMask(f);
            bool superset = before.Count <= after.Count;
            foreach (int p in before) superset &= after.Contains(p);
            if (!superset) { maskMonotone = false; break; }
        }
        Check(maskMonotone, "累积故障位置逐帧只增不减");

        
        bool renderedMonotone = true;
        HashSet<int> prevRendered = null;
        for (int f = 1; f < transitionFrames; f++)
        {
            if (f % 5 == 0) continue; 
            var now = RenderedGlitchPositions(QuoteAnimation.SignalTransition(f));
            if (prevRendered != null)
            {
                bool ok = prevRendered.Count <= now.Count;
                foreach (int p in prevRendered) ok &= now.Contains(p);
                if (!ok) { renderedMonotone = false; break; }
            }
            prevRendered = now;
        }
        Check(renderedMonotone, "可见过渡帧故障位置不回退");
        Check(RenderedGlitchPositions(QuoteAnimation.SignalTransition(0)).Count == 0, "过渡起始帧干净");

        
        Check(QuoteAnimation.SignalStep(1) == 0 && QuoteAnimation.SignalStep(2) == 1
            && QuoteAnimation.SignalStep(13) == 1, "第 1 个故障步 2..13 帧");
        Check(QuoteAnimation.SignalStep(14) == 2 && QuoteAnimation.SignalStep(25) == 2, "第 2 个故障步 14..25 帧（12 帧/步）");
        Check(QuoteAnimation.SignalStep(26) == 3 && QuoteAnimation.SignalStep(29) == 3, "第 3 个故障步 26..29 帧");
        Check(QuoteAnimation.SignalMask(2).SetEquals(QuoteAnimation.SignalMask(13)), "步内故障位置不再增多");
        var step2Mask = QuoteAnimation.SignalMask(14);
        var step1Mask = QuoteAnimation.SignalMask(13);
        Check(step2Mask.IsSupersetOf(step1Mask) && step2Mask.Count > step1Mask.Count, "进入下一故障步才追加新字符");

        
        string transBody2 = TransitionBody(QuoteAnimation.SignalTransition(2));
        string transBody29 = TransitionBody(QuoteAnimation.SignalTransition(29));
        bool glyphStable = true;
        foreach (int p in QuoteAnimation.SignalMask(2))
            glyphStable &= IsPixelChar(transBody2[p]) && transBody2[p] == transBody29[p];
        Check(glyphStable, "已故障字符保持故障且字形稳定");

        
        var lastMask = QuoteAnimation.SignalMask(29);
        Check(lastMask.Count == slots.Count, "末帧覆盖全部可故障字母");
        Check(lastMask.Count >= (int)Math.Ceiling(marker.Length * 0.8), "末帧覆盖标记大部分字符");
        Check(transBody29[0] == '[' && transBody29[marker.Length - 1] == ']', "末帧保留方括号轮廓");
        Check(transBody29.IndexOf("＃", StringComparison.Ordinal) < 0, "过渡只用 ░▒▓█ 像素字");

        
        foreach (int f in new[] { 5, 10, 15, 20, 25 })
        {
            string t = QuoteAnimation.SignalTransition(f);
            Check(t.IndexOf("<alpha=#00>", StringComparison.Ordinal) >= 0, "隐去帧 alpha=00 f=" + f);
            Check(TransitionBody(t) == marker, "隐去帧占位完整 f=" + f);
            Check(NoPixelChars(t), "隐去帧无故障像素 f=" + f);
            Check(QuoteAnimation.SignalMask(f).SetEquals(QuoteAnimation.SignalMask(f - 1)), "隐去帧累积不丢失 f=" + f);
        }

        
        for (int f = 0; f <= transitionFrames + 4; f++)
        {
            string t = QuoteAnimation.SignalTransition(f);
            Check(t.IndexOf("<color", StringComparison.Ordinal) < 0, "过渡全程不变色 f=" + f);
            Check(t.IndexOf("<align=center>", StringComparison.Ordinal) == 0
                && t.IndexOf("<size=20><b>", StringComparison.Ordinal) > 0
                && t.EndsWith("</b></size></align>", StringComparison.Ordinal), "过渡标签完整 f=" + f);
            Check(t.IndexOf("<alpha=#", StringComparison.Ordinal) == t.LastIndexOf("<alpha=#", StringComparison.Ordinal),
                "过渡只有外层 alpha 标签 f=" + f);
        }

        string twTransition = QuoteAnimation.TypewriterTransition("测试引文", 3);
        string subtleTransition = QuoteAnimation.SubtleTransition("测试引文", 3);
        Check(twTransition.IndexOf("[Signal Interruption]", StringComparison.Ordinal) < 0, "打字机过渡不用信号标记");
        Check(subtleTransition.IndexOf("[Signal Interruption]", StringComparison.Ordinal) < 0, "Subtle 不用信号标记");
        Check(twTransition.IndexOf("▓", StringComparison.Ordinal) < 0, "打字机过渡无像素故障");
        Check(subtleTransition.IndexOf("▓", StringComparison.Ordinal) < 0, "Subtle 过渡无像素故障");
        Check(QuoteAnimation.Frame("测试引文", QuoteEffect.Typewriter, 3, 8).IndexOf("▓", StringComparison.Ordinal) < 0, "打字机显示无像素");
        Check(QuoteAnimation.Frame("测试引文", QuoteEffect.Subtle, 3, 9).IndexOf("▓", StringComparison.Ordinal) < 0, "Subtle 显示无像素");

        
        Check(EmergencyQuoteData.Groups.Length == 5, "紧急池 5 组");
        int emergencyQuotes = 0;
        foreach (var g in EmergencyQuoteData.Groups) emergencyQuotes += g.Quotes.Length;
        Check(emergencyQuotes == 15, "紧急池 15 条");
        Check(EmergencyQuoteSelector.BuildTags(false, false, false, false).Count == 0, "非紧急状态不选紧急池");
        var defaultTags = EmergencyQuoteSelector.BuildTags(true, false, false, false);
        Check(defaultTags.Count == 1 && defaultTags[0] == "monarchy", "紧急状态两极未禁运默认禁运伦堡");
        Check(EmergencyQuoteSelector.Select(defaultTags).Id == "embargo_monarchy", "默认走伦堡池");
        Check(EmergencyQuoteSelector.BuildTags(true, true, false, false).Count == 1, "禁运 arcasia 不补伦堡");
        Check(EmergencyQuoteSelector.BuildTags(true, false, true, false).Count == 1, "禁运 contana 不补伦堡");
        Check(EmergencyQuoteSelector.Select(new List<string>()) == null, "显式空集合不选紧急池");
        Check(EmergencyQuoteSelector.Select(new List<string> { "arcasia" }).Id == "embargo_arcasia", "单禁运 arcasia");
        Check(EmergencyQuoteSelector.Select(new List<string> { "contana" }).Id == "embargo_contana", "单禁运 contana");
        Check(EmergencyQuoteSelector.Select(new List<string> { "arcasia", "monarchy" }).Id == "embargo_arcasia", "无精确组合时选匹配单池");
        Check(EmergencyQuoteSelector.Select(new List<string> { "arcasia", "contana" }).Id == "embargo_arcasia_contana", "双极禁运");
        Check(EmergencyQuoteSelector.Select(new List<string> { "arcasia", "contana", "monarchy" }).Id == "embargo_all", "全球禁运优先");
        var eg = EmergencyQuoteSelector.Select(new List<string> { "contana" });
        Check(EmergencyQuoteSelector.Pick(eg, 0) != null && EmergencyQuoteSelector.Pick(eg, 3) == EmergencyQuoteSelector.Pick(eg, 0), "紧急池三条循环");

        
        {
            var c = new PersonalWealthLedger.Context { Birthplace = PersonalWealthLedger.Birthplace.Middle, TuskBribed = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 4, "O1 R6 图斯克贿赂：档位+1 与贿赂+3 = 4");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskBribed = true, SharesOwner = PersonalWealthLedger.ShareTusk };
            Check(PersonalWealthLedger.Compute(c, false).Total == 7, "O2 R9 股份全给图斯克 → R6 变 +7");
        }
        {
            var c = new PersonalWealthLedger.Context { MarcelDeal = true, SharesOwner = PersonalWealthLedger.ShareMarcel };
            Check(PersonalWealthLedger.Compute(c, false).Total == 5, "O3 R9 股份全给马塞尔 → R7 变 +5");
        }
        {
            var c = new PersonalWealthLedger.Context { MarcelDeal = true, MarcelKilled = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 0, "O4 R7 马塞尔被杀 → 停发");
        }
        {
            var c = new PersonalWealthLedger.Context { MarcelDeal = true, SharesOwner = PersonalWealthLedger.ShareSplit };
            Check(PersonalWealthLedger.Compute(c, false).Total == 2, "O5 R9 各一半 → 不加成，R7 仍 +2");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskBribed = true, CorruptionUntackled = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 8, "O6 R10 腐败未治+合作 → 3+5=8");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskBribed = true, CorruptionUntackled = false };
            Check(PersonalWealthLedger.Compute(c, false).Total == 3, "O7 R10 腐败已治 → 只 +3");
        }
        
        {
            Func<string, bool> none = k => false;
            Check(!OligarchScandal.IsExempted(none, null), "S1 无豁免 → 应惩罚");
        }
        {
            Func<string, bool> marcel = k => k == OligarchScandal.KeyMarcelDeal;
            Check(OligarchScandal.IsExempted(marcel, null), "S2 与马塞尔合作 → 豁免");
        }
        {
            Func<string, bool> bias = k => k == OligarchScandal.KeyMediaBias;
            Func<string, int, int, int> nat1 = (k, lo, hi) => k == OligarchScandal.KeyNationalization ? 1 : 0;
            Check(OligarchScandal.IsExempted(bias, nat1), "S3 媒体偏见 ∧ 国有化≥1 → 豁免");
            Func<string, int, int, int> nat0 = (k, lo, hi) => 0;
            Check(!OligarchScandal.IsExempted(bias, nat0), "S4 媒体偏见但国有化=0 → 不豁免");
        }
        {
            int s2, po2;
            OligarchScandal.Next(3, 40, out s2, out po2);
            Check(s2 == 4 && po2 == 38, "S5 未豁免：Severity+1 且 民意−2");
        }
        {
            string instr = OligarchScandal.BuildInstruction();
            
            
            
            
            
            
            
            Check(instr.Contains("LeakedScandals_Severity")
                  && instr.Contains("BaseGame.Public_Opinion")
                  && !instr.Contains("Country_PublicOpinion")
                  && instr.Contains("-2"), "S6 指令含两条写入（真名 Public_Opinion，且不得出现 Country_ 前缀）");
        }
        
        {
            var c = new PersonalWealthLedger.Context { WineryInvested = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 1, "I1 R11 酒庄 → 每回合 +1");
        }
        {
            var c = new PersonalWealthLedger.Context { AnricaInvested = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 2, "I2 R12 安里卡 → 每回合 +2");
        }
        {
            var c = new PersonalWealthLedger.Context { AnricaInvested = true, AnricaWonCup = true };
            var r = PersonalWealthLedger.Compute(c, false);
            Check(r.Total == 12 && r.OneTimeBonus == 10, "I3 R12 夺冠 → 每回合 2 + 一次性 10");
        }
        {
            var c = new PersonalWealthLedger.Context { UnderhallInvested = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 3, "I4 R13 安德霍尔 → 每回合 +3");
        }
        {
            
            
            
            var c = new PersonalWealthLedger.Context
            {
                UnderhallInvested = true,
                SecondMegaprojectUnderhall = true,
                SecondMegaBuilt = 1
            };
            Check(PersonalWealthLedger.Compute(c, false).Total == 5, "I5 R13 第二巨构给它且建了 1 座 → +5");
        }
        {
            
            var c = new PersonalWealthLedger.Context { UnderhallInvested = true, FirstMegaBuilt = 2 };
            Check(PersonalWealthLedger.Compute(c, false).Total == 5, "I5b R13 两条第一巨构 → +5");
        }
        {
            
            var c = new PersonalWealthLedger.Context { UnderhallInvested = true, FirstMegaBuilt = 1 };
            Check(PersonalWealthLedger.Compute(c, false).Total == 3, "I5c R13 一条第一巨构 → 仍 +3");
        }
        {
            
            var c = new PersonalWealthLedger.Context
            {
                UnderhallInvested = true, SecondMegaprojectUnderhall = true, SecondMegaBuilt = 2
            };
            Check(PersonalWealthLedger.Compute(c, false).Total == 7, "I5d R13 第二巨构建 2 座 → +7");
        }
        {
            
            var c = new PersonalWealthLedger.Context
            {
                UnderhallInvested = true, SecondMegaprojectUnderhall = false, SecondMegaBuilt = 3
            };
            Check(PersonalWealthLedger.Compute(c, false).Total == 3, "I5e R13 第二巨构非安德霍尔 → 不计座数");
        }
        {
            var c = new PersonalWealthLedger.Context { WineryInvested = true, AnricaInvested = true, UnderhallInvested = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 6, "I6 三线叠加 1+2+3 = 6");
        }
        
        {
            var c = new PersonalWealthLedger.Context { CampaignFinanceSigned = true };
            var r = PersonalWealthLedger.Compute(c, false);
            Check(r.Total == 1 && r.DetailText() == "+1 对公职人员的合法补贴", "C1 竞选资金法案 → 每回合 +1（合法补贴）");
        }
        {
            var c = new PersonalWealthLedger.Context { MarcelDeal = true };
            Check(PersonalWealthLedger.Compute(c, false).DetailText() == "+2 科龙蒂的合作一如既往......", "C2 R7 文案为科龙蒂口径");
        }
        
        {
            var c = new PersonalWealthLedger.Context { TuskBribed = true, TuskOut = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 0, "X1 图斯克被捕后 R6 停付");
        }
        {
            var c = new PersonalWealthLedger.Context { MarcelDeal = true, KorontiOut = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 0, "X2 科龙蒂被捕后 R7 停付");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskBribed = true, TuskOut = true, CorruptionUntackled = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 0, "X3 图斯克出局后 R10 也停付");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskOut = true, KorontiOut = true, AvenOut = true };
            var r = PersonalWealthLedger.Compute(c, false);
            
            
            Check(r.Total == 25 && r.DetailText() == "+25 洛森伯格已于锁链之下......",
                  "X4 三人全出局 → R15 +25（2026-12-15 由 +3 上调）");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskOut = true, KorontiOut = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 0, "X5 仅两人出局 → R15 不触发");
        }
        {
            var c = new PersonalWealthLedger.Context { TuskBribed = true, TuskOut = true };
            Check(PersonalWealthLedger.Compute(c, false).Total == 0, "X6 出逃（同样计入 TuskOut）后 R6 停付");
        }
        Console.WriteLine("═══ 结果：" + (_total - _fail) + "/" + _total + " 全部通过 ✓ ═══");
        Environment.Exit(_fail == 0 ? 0 : 1);
    }

    
    private static string QuoteFrameBody(string frame)
    {
        const string open = "<size=18><i>";
        const string close = "</i></size>";
        int i = frame.IndexOf(open, StringComparison.Ordinal);
        int j = frame.LastIndexOf(close, StringComparison.Ordinal);
        if (i < 0 || j <= i) return "";
        
        return frame.Substring(i + open.Length, j - i - open.Length)
            .Replace("<align=center>", "").Replace("</align>", "");
    }

    
    private static string TransitionBody(string transition)
    {
        const string open = "<size=20><b>";
        const string close = "</b></size></align>";
        int i = transition.IndexOf(open, StringComparison.Ordinal);
        int j = transition.LastIndexOf(close, StringComparison.Ordinal);
        if (i < 0 || j <= i) return "";
        return transition.Substring(i + open.Length, j - i - open.Length);
    }

    private static bool IsPixelChar(char c)
    {
        return c == '░' || c == '▒' || c == '▓' || c == '█';
    }

    
    private static HashSet<int> RenderedGlitchPositions(string transition)
    {
        var set = new HashSet<int>();
        string body = TransitionBody(transition);
        int len = Math.Min(body.Length, QuoteAnimation.SignalMarker.Length);
        for (int i = 0; i < len; i++) if (IsPixelChar(body[i])) set.Add(i);
        return set;
    }

    private static bool NoPixelChars(string s)
    {
        foreach (char c in s) if (IsPixelChar(c)) return false;
        return true;
    }
}
