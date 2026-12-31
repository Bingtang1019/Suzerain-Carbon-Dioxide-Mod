using System;

namespace Oikonomia
{
    
    internal enum WealthLevel
    {
        Destitute = 0,     
        Tight = 1,         
        Comfortable = 2,   
        Magnate = 3        
    }

    
    internal enum WealthTrend
    {
        Draining = 0,   
        Slipping = 1,   
        Steady = 2,     
        Surging = 3     
    }

    











    internal static class PersonalWealthQuote
    {
        
        
        

        
        internal const int MinWealth = 0;

        
        internal const int MaxWealth = 200;

        
        internal const int Band1Max = 15;
        internal const int Band2Max = 50;
        internal const int Band3Max = 120;

        
        internal const int DrainMax = -10;
        internal const int SlipMax = -1;
        internal const int SteadyMax = 8;

        
        internal const string PlaceholderQuote =
            "我看Oikonomia搞得不错，风味文本极大丰富，自身Bug基本消灭，架构优雅，可游玩性也受重视，" +
            "如果加上Suzerain JSON-Interior，Oikonomia就是我们理想中的Suzerain功能扩展。";

        
        internal const bool PlaceholderMode = false;

        
        
        

        
        internal static int NormCap(int maxCap)
        {
            return maxCap <= 0 ? MaxWealth : maxCap;
        }

        
        internal static WealthLevel LevelOf(int wealth, int maxCap)
        {
            int cap = NormCap(maxCap);
            if (wealth < 0) wealth = 0;
            if (wealth > cap) wealth = cap;
            double k = cap / (double)MaxWealth;
            int b1 = Band1Max;
            int b2 = (int)Math.Round(Band2Max * k, MidpointRounding.AwayFromZero);
            int b3 = (int)Math.Round(Band3Max * k, MidpointRounding.AwayFromZero);
            if (b2 < b1) b2 = b1;
            if (b3 < b2) b3 = b2;
            if (wealth <= b1) return WealthLevel.Destitute;
            if (wealth <= b2) return WealthLevel.Tight;
            if (wealth <= b3) return WealthLevel.Comfortable;
            return WealthLevel.Magnate;
        }

        
        internal static WealthLevel LevelOf(int wealth)
        {
            return LevelOf(wealth, MaxWealth);
        }

        
        internal static WealthTrend TrendOf(int deltaPerTurn)
        {
            if (deltaPerTurn <= DrainMax) return WealthTrend.Draining;
            if (deltaPerTurn <= SlipMax) return WealthTrend.Slipping;
            if (deltaPerTurn <= SteadyMax) return WealthTrend.Steady;
            return WealthTrend.Surging;
        }

        

        
        internal static WealthLevel LevelWithHysteresis(int wealth, int maxCap, WealthLevel? previous)
        {
            WealthLevel raw = LevelOf(wealth, maxCap);
            if (!previous.HasValue || raw == previous.Value) return raw;
            int p = (int)previous.Value, r = (int)raw;
            int cap = NormCap(maxCap);
            if (r > p)
            {
                int lower = BandLower(r, cap);
                if (wealth < lower + 1) return previous.Value;
            }
            else
            {
                int upper = BandUpperOf(r, cap);
                if (wealth > upper - 1) return previous.Value;
            }
            return raw;
        }

        
        internal static WealthTrend TrendWithHysteresis(int delta, WealthTrend? previous)
        {
            WealthTrend raw = TrendOf(delta);
            if (!previous.HasValue || raw == previous.Value) return raw;
            int p = (int)previous.Value, r = (int)raw;
            if (r > p)
            {
                int lower = TrendLower(r);
                if (delta < lower + 1) return previous.Value;
            }
            else
            {
                int upper = TrendUpperOf(r);
                if (delta > upper - 1) return previous.Value;
            }
            return raw;
        }

        internal static int BandLower(int level, int cap)
        {
            switch (level)
            {
                case 1: return Band1Max + 1;   
                case 2: return (int)Math.Round(Band2Max * (cap / (double)MaxWealth), MidpointRounding.AwayFromZero) + 1;
                case 3: return (int)Math.Round(Band3Max * (cap / (double)MaxWealth), MidpointRounding.AwayFromZero) + 1;
                default: return 0;
            }
        }

        internal static int BandUpperOf(int level, int cap)
        {
            switch (level)
            {
                case 0: return Band1Max;
                case 1: return (int)Math.Round(Band2Max * (cap / (double)MaxWealth), MidpointRounding.AwayFromZero);
                case 2: return (int)Math.Round(Band3Max * (cap / (double)MaxWealth), MidpointRounding.AwayFromZero);
                default: return cap;
            }
        }

        internal static int TrendLower(int trend)
        {
            switch (trend)
            {
                case 1: return DrainMax + 1;  
                case 2: return 0;
                case 3: return SteadyMax + 1; 
                default: return int.MinValue / 2;
            }
        }

        internal static int TrendUpperOf(int trend)
        {
            switch (trend)
            {
                case 0: return DrainMax;          
                case 1: return SlipMax;           
                case 2: return SteadyMax;         
                default: return int.MaxValue / 2;
            }
        }

        
        
        

        internal static string LevelName(WealthLevel level)
        {
            switch (level)
            {
                case WealthLevel.Destitute: return "Destitute";
                case WealthLevel.Tight: return "Tight";
                case WealthLevel.Comfortable: return "Comfortable";
                case WealthLevel.Magnate: return "Magnate";
                default: return "Destitute";
            }
        }

        internal static string TrendName(WealthTrend trend)
        {
            switch (trend)
            {
                case WealthTrend.Draining: return "Draining";
                case WealthTrend.Slipping: return "Slipping";
                case WealthTrend.Steady: return "Steady";
                case WealthTrend.Surging: return "Surging";
                default: return "Steady";
            }
        }

        
        internal static int CellIndex(WealthLevel level, WealthTrend trend)
        {
            return ((int)trend * 4) + (int)level;
        }

        
        internal static string CellId(WealthLevel level, WealthTrend trend)
        {
            return LevelName(level) + "_" + TrendName(trend);
        }

        
        
        

        
        internal static WealthQuote[] CellQuotes(WealthLevel level, WealthTrend trend)
        {
            WealthQuote[] arr;
            try
            {
                if (WealthQuoteData.Cells != null &&
                    WealthQuoteData.Cells.TryGetValue(CellId(level, trend), out arr)) return arr;
            }
            catch { }
            return null;
        }

        




        internal static WealthQuote ResolveCell(WealthLevel level, WealthTrend trend, int variant)
        {
            return ResolveCell(level, trend, 0, variant);
        }

        
        internal static WealthQuote ResolveCell(WealthLevel level, WealthTrend trend, int turn, int variant)
        {
            WealthQuote[] arr = CellQuotes(level, trend);
            if (arr == null || arr.Length == 0) return null;
            int n = arr.Length;
            int idx = ((turn + variant) % n + n) % n;
            WealthQuote pick = arr[idx];
            if (pick != null && !string.IsNullOrEmpty(pick.Text)) return pick;
            for (int k = 0; k < n; k++)
            {
                int j = (idx + k) % n;
                if (arr[j] != null && !string.IsNullOrEmpty(arr[j].Text)) return arr[j];
            }
            return pick;   
        }

        
        internal static string TextFor(WealthLevel level, WealthTrend trend)
        {
            return TextFor(level, trend, 0, 0);
        }

        internal static string TextFor(WealthLevel level, WealthTrend trend, int variant)
        {
            return TextFor(level, trend, 0, variant);
        }

        internal static string TextFor(WealthLevel level, WealthTrend trend, int turn, int variant)
        {
            WealthQuote q = ResolveCell(level, trend, turn, variant);
            if (q == null || string.IsNullOrEmpty(q.Text)) return PlaceholderQuote;
            
            
            string text = Sanitize(L10n.T(q.Text, q.TextEn));
            bool en = L10n.Lang == "en";
            string author = Sanitize(L10n.T(q.Author, q.AuthorEn)), source = Sanitize(L10n.T(q.Source, q.SourceEn));
            string line = "";
            if (!string.IsNullOrEmpty(author)) line = "—— " + author;
            if (!string.IsNullOrEmpty(source))
                line += (line.Length > 0 ? (en ? ", " : "，") : "—— ")
                     + ((en || source.StartsWith("《", StringComparison.Ordinal)) ? source : "《" + source + "》");
            return line.Length > 0 ? text + "\n" + line : text;
        }

        private static string Sanitize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace('<', '＜').Replace('>', '＞').Replace("&", "＆").Trim();
        }

        
        
        

        
        internal static QuoteEffect EffectFor(WealthLevel level, WealthTrend trend)
        {
            return QuoteAnimation.ForWealthCell((int)level, (int)trend);
        }

        internal static QuoteEffect EffectFor(int wealth, int deltaPerTurn, int maxCap)
        {
            return EffectFor(LevelOf(wealth, maxCap), TrendOf(deltaPerTurn));
        }

        
        
        

        private static WealthLevel? _lastLevel;
        private static WealthTrend? _lastTrend;

        
        internal static void ResetHysteresis()
        {
            _lastLevel = null;
            _lastTrend = null;
        }

        
        internal static WealthLevel LevelNow(int wealth, int maxCap)
        {
            WealthLevel lv = LevelWithHysteresis(wealth, maxCap, _lastLevel);
            _lastLevel = lv;
            return lv;
        }

        internal static WealthTrend TrendNow(int delta)
        {
            WealthTrend tr = TrendWithHysteresis(delta, _lastTrend);
            _lastTrend = tr;
            return tr;
        }

        
        
        

        


        internal static string ValueLine(int value, int min, int max)
        {
            if (max <= min) { max = MaxWealth; min = 0; }
            if (value < min) value = min;
            if (value > max) value = max;
            return "个人财富 " + value + "（" + min + "–" + max + "）";
        }

        
        internal static string Render(int wealth, int deltaPerTurn)
        {
            return Render(wealth, deltaPerTurn, MaxWealth, 0);
        }

        internal static string Render(int wealth, int deltaPerTurn, int maxCap)
        {
            return Render(wealth, deltaPerTurn, maxCap, 0);
        }

        
        internal static string Render(int wealth, int deltaPerTurn, int maxCap, int variant)
        {
            return Render(wealth, deltaPerTurn, maxCap, 0, variant);
        }

        
        internal static string Render(int wealth, int deltaPerTurn, int maxCap, int turn, int variant)
        {
            WealthLevel lv = LevelNow(wealth, maxCap);
            WealthTrend tr = TrendNow(deltaPerTurn);
            string text = TextFor(lv, tr, turn, variant) ?? "";
            if (text.Length == 0) return "";
            try { return QuoteAnimation.Stable(text); }
            catch { return "<size=18><i>" + text + "</i></size>"; }
        }

        
        internal static string Describe(int wealth, int deltaPerTurn)
        {
            WealthLevel lv = LevelOf(wealth);
            WealthTrend tr = TrendOf(deltaPerTurn);
            return "wealth=" + wealth + "(" + LevelName(lv) + ")"
                 + " delta=" + deltaPerTurn + "(" + TrendName(tr) + ")"
                 + " cell=" + CellIndex(lv, tr)
                 + " cellId=" + CellId(lv, tr);
        }

        
        
        

        
        internal static System.Collections.Generic.List<string> SelfCheck()
        {
            var errs = new System.Collections.Generic.List<string>();
            
            try
            {
                if (WealthQuoteData.MaxCap != MaxWealth)
                    errs.Add("源文本 maxCap=" + WealthQuoteData.MaxCap + " ≠ MaxWealth=" + MaxWealth);
                int[] xm = WealthQuoteData.XBandMax;
                int[] want = new int[] { Band1Max, Band2Max, Band3Max, MaxWealth };
                if (xm == null || xm.Length != 4) errs.Add("源文本 X 档上界长度 ≠ 4");
                else
                    for (int i = 0; i < 4; i++)
                        if (xm[i] != want[i])
                            errs.Add("源文本 X 档上界[" + i + "]=" + xm[i] + " ≠ 常量 " + want[i]);
                string[] xn = WealthQuoteData.XBandNames;
                string[] yn = WealthQuoteData.YBandNames;
                if (xn == null || xn.Length != 4) errs.Add("源文本 X 档名长度 ≠ 4");
                else
                    for (int i = 0; i < 4; i++)
                        if (!string.Equals(xn[i], LevelName((WealthLevel)i), StringComparison.Ordinal))
                            errs.Add("源文本 X 档名[" + i + "]=" + xn[i] + " ≠ " + LevelName((WealthLevel)i));
                if (yn == null || yn.Length != 4) errs.Add("源文本 Y 档名长度 ≠ 4");
                else
                    for (int i = 0; i < 4; i++)
                        if (!string.Equals(yn[i], TrendName((WealthTrend)i), StringComparison.Ordinal))
                            errs.Add("源文本 Y 档名[" + i + "]=" + yn[i] + " ≠ " + TrendName((WealthTrend)i));
                
                if (WealthQuoteData.Cells == null || WealthQuoteData.Cells.Count != 16)
                    errs.Add("数据表格数=" + (WealthQuoteData.Cells == null ? -1 : WealthQuoteData.Cells.Count) + "（应 16）");
                else
                    foreach (var kv in WealthQuoteData.Cells)
                    {
                        int n = kv.Value == null ? -1 : kv.Value.Length;
                        if (n < 0 || n > WealthQuoteData.QuotesPerCell)
                            errs.Add("格 " + kv.Key + " 条数=" + n + "（应 0.." + WealthQuoteData.QuotesPerCell + "）");
                    }
                
                int filled = 0;
                if (WealthQuoteData.Cells != null)
                    foreach (var kv in WealthQuoteData.Cells)
                        if (kv.Value != null)
                            foreach (var q in kv.Value)
                                if (q != null && !string.IsNullOrEmpty(q.Text)) filled++;
                if (filled != WealthQuoteData.FilledCount)
                    errs.Add("已填条数=" + filled + " ≠ 生成器写的 FilledCount=" + WealthQuoteData.FilledCount);
            }
            catch (Exception e)
            {
                errs.Add("SelfCheck 异常：" + e.Message);
            }
            
            if (LevelOf(0) != WealthLevel.Destitute || LevelOf(Band1Max) != WealthLevel.Destitute) errs.Add("X 档 0..15 不是 Destitute");
            if (LevelOf(Band1Max + 1) != WealthLevel.Tight) errs.Add("X 档 16 不是 Tight");
            if (LevelOf(Band2Max + 1) != WealthLevel.Comfortable) errs.Add("X 档 51 不是 Comfortable");
            if (LevelOf(Band3Max + 1) != WealthLevel.Magnate) errs.Add("X 档 121 不是 Magnate");
            if (TrendOf(DrainMax) != WealthTrend.Draining || TrendOf(DrainMax + 1) != WealthTrend.Slipping) errs.Add("Y 档 −10/−9 边界错");
            if (TrendOf(SlipMax + 1) != WealthTrend.Steady) errs.Add("Y 档 0 不是 Steady");
            if (TrendOf(SteadyMax) != WealthTrend.Steady || TrendOf(SteadyMax + 1) != WealthTrend.Surging) errs.Add("Y 档 8/9 边界错");
            return errs;
        }
    }
}
