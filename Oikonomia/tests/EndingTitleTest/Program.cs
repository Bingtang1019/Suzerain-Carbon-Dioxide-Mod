

using System;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail;

    private static void Check(string name, bool ok, string detail)
    {
        if (ok) { _pass++; Console.WriteLine("  [OK] " + name); }
        else { _fail++; Console.WriteLine("  [FAIL] " + name + "  << " + detail); }
    }

    private static EndingTitleCore.State S(bool? miracle, bool? six, int? ind, int tradeTrue, int tradeUnknown, int? budget)
    {
        var s = new EndingTitleCore.State();
        s.Miracle = miracle;
        s.SixProjects = six;
        s.Indicator = ind;
        s.TradeTrue = tradeTrue;
        s.TradeUnknown = tradeUnknown;
        s.Budget = budget;
        return s;
    }

    private static string Show(EndingTitleCore.Decision d)
    {
        return d.Rule + "/" + (d.Text ?? "<null>");
    }

    private static int Main()
    {
        
        Check("T1 TextP0 逐字（无 the）", EndingTitleCore.TextP0 == "Dispensator Oikonomiae", EndingTitleCore.TextP0);
        Check("T2 TextP1", EndingTitleCore.TextP1 == "the Sordish Miracle", EndingTitleCore.TextP1);
        Check("T3 TextP2", EndingTitleCore.TextP2 == "Architect of Modern Sordland", EndingTitleCore.TextP2);
        Check("T4 TextP3", EndingTitleCore.TextP3 == "the Miracle Worker", EndingTitleCore.TextP3);
        Check("T5 TextP4", EndingTitleCore.TextP4 == "the Merchant-Statesman", EndingTitleCore.TextP4);
        Check("T6 TextP5", EndingTitleCore.TextP5 == "the Great Spendthrift", EndingTitleCore.TextP5);
        Check("T7 TextP6", EndingTitleCore.TextP6 == "the Fiscal Realist", EndingTitleCore.TextP6);

        
        var d = EndingTitleCore.Decide(S(true, true, 2, 14, 0, 0));
        Check("P0-1 全条件 ⇒ P0", d.Rule == "P0" && d.Text == "Dispensator Oikonomiae", Show(d));
        d = EndingTitleCore.Decide(S(true, true, 2, 0, 0, -9));   
        Check("P0-2 budget=-9（> -10）仍 ⇒ P0", d.Rule == "P0", Show(d));
        d = EndingTitleCore.Decide(S(true, true, 2, 0, 0, -10));  
        Check("P0-3 budget=-10（不大于 -10）⇒ 落到 P1", d.Rule == "P1" && d.Text == "the Sordish Miracle", Show(d));
        d = EndingTitleCore.Decide(S(true, true, 1, 0, 0, 0));    
        Check("P0-4 indicator=1（<2）⇒ 落到 P1", d.Rule == "P1", Show(d));
        d = EndingTitleCore.Decide(S(true, false, 2, 0, 0, 0));   
        Check("P0-5 six=false ⇒ 落到 P1", d.Rule == "P1", Show(d));

        
        d = EndingTitleCore.Decide(S(true, false, 0, 0, 0, -5));
        Check("P1-1 只有 Miracle ⇒ P1", d.Rule == "P1" && d.Text == "the Sordish Miracle", Show(d));

        
        d = EndingTitleCore.Decide(S(false, true, 0, 0, 0, -5));
        Check("P2-1 只有 六巨构 ⇒ P2", d.Rule == "P2" && d.Text == "Architect of Modern Sordland", Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, 2, 14, 0, -5));
        Check("P3-1 indicator=2 且 trade=14 ⇒ P3（优先于 P4）", d.Rule == "P3" && d.Text == "the Miracle Worker", Show(d));
        d = EndingTitleCore.Decide(S(false, false, 1, 14, 0, -5));
        Check("P3-2 indicator=1（不足 2）⇒ 落到 P4", d.Rule == "P4", Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, 0, 9, 0, -5));
        Check("P4-1 边界 9 ⇒ 不中（无其他命中）⇒ none", d.Rule == "none" && d.Text == null, Show(d));
        d = EndingTitleCore.Decide(S(false, false, 0, 10, 0, -5));
        Check("P4-2 边界 10 ⇒ P4", d.Rule == "P4" && d.Text == "the Merchant-Statesman", Show(d));
        d = EndingTitleCore.Decide(S(false, false, 0, 9, 1, -5));
        Check("P4-3 9 真 + 1 读不到 ⇒ unknown（不当作 false，也不当作 10）", d.Rule == "unknown" && d.Text == null, Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, 0, 0, 0, -9));
        Check("P5-1 边界 -9 ⇒ 不中 ⇒ none", d.Rule == "none" && d.Text == null, Show(d));
        d = EndingTitleCore.Decide(S(false, false, 0, 0, 0, -10));
        Check("P5-2 边界 -10 ⇒ P5", d.Rule == "P5" && d.Text == "the Great Spendthrift", Show(d));
        d = EndingTitleCore.Decide(S(false, false, 1, 0, 0, -10));
        Check("P5-3 budget=-10 且 indicator=1 ⇒ P5 胜 P6", d.Rule == "P5" && d.Text == "the Great Spendthrift", Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, 1, 0, 0, 0));
        Check("P6-1 budget=0 且 indicator=1 ⇒ P6", d.Rule == "P6" && d.Text == "the Fiscal Realist", Show(d));
        d = EndingTitleCore.Decide(S(false, false, 0, 0, 0, 0));
        Check("P6-2 budget=0 但 indicator=0（<1）⇒ none", d.Rule == "none" && d.Text == null, Show(d));
        d = EndingTitleCore.Decide(S(false, false, 1, 0, 0, -1));
        Check("P6-3 indicator=1 但 budget=-1（<0）⇒ none", d.Rule == "none" && d.Text == null, Show(d));
        d = EndingTitleCore.Decide(S(false, false, 5, 0, 0, -1));
        Check("P6-4 indicator=5（≥2）⇒ 先命中 P3（不是 P6）", d.Rule == "P3", Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, -2, 3, 0, -4));
        Check("N1 全不中 ⇒ none 且 Text=null", d.Rule == "none" && d.Text == null, Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, null, 0, 0, -5));
        Check("U1 indicator 读不到 ⇒ unknown（不是 none）", d.Rule == "unknown" && d.Text == null, Show(d));
        d = EndingTitleCore.Decide(S(false, false, 0, 0, 0, null));
        Check("U2 budget 读不到 ⇒ unknown", d.Rule == "unknown" && d.Text == null, Show(d));
        d = EndingTitleCore.Decide(S(null, false, 0, 0, 0, -5));
        Check("U3 miracle 读不到且 other 假 ⇒ unknown（停在 P1）", d.Rule == "unknown" && d.Text == null, Show(d));

        
        d = EndingTitleCore.Decide(S(false, false, null, 0, 0, null));
        Check("U4 Kleene：P0 有 false ⇒ P0 假；随后 P3 读不到 ⇒ unknown", d.Rule == "unknown", Show(d));

        
        d = EndingTitleCore.Decide(S(null, true, 0, 0, 0, -5));
        Check("U5 miracle 未知 + 六巨构真 ⇒ unknown（不许写 P2）", d.Rule == "unknown" && d.Text == null, Show(d));

        
        Check("U6a TradeAtLeast(10,0)=true", EndingTitleCore.TradeAtLeast(10, 0) == true, "");
        Check("U6b TradeAtLeast(9,0)=false", EndingTitleCore.TradeAtLeast(9, 0) == false, "");
        Check("U6c TradeAtLeast(9,1)=null", EndingTitleCore.TradeAtLeast(9, 1) == null, "");
        Check("U6d TradeAtLeast(0,14)=null（全都读不到 ⇒ 判不了）", EndingTitleCore.TradeAtLeast(0, 14) == null, "");
        Check("U6e TradeAtLeast(0,4)=false（读不到也凑不够 10）", EndingTitleCore.TradeAtLeast(0, 4) == false, "");

        
        Check("U7a And(false,true)=false", EndingTitleCore.And(false, true) == false, "");
        Check("U7b And(false,null)=false", EndingTitleCore.And(false, null) == false, "");
        Check("U7c And(true,null)=null", EndingTitleCore.And(true, null) == null, "");
        Check("U7d And(true,true)=true", EndingTitleCore.And(true, true) == true, "");
        Check("U7e And(null,null)=null", EndingTitleCore.And(null, null) == null, "");

        Console.WriteLine();
        Console.WriteLine("checks=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
        Console.WriteLine(_fail == 0 ? "RESULT: GREEN" : "RESULT: RED");
        return _fail == 0 ? 0 : 1;
    }
}
