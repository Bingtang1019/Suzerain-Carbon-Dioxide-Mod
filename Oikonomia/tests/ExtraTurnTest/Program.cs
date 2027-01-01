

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

    private static int Main()
    {
        
        var t = new string[11][];
        for (int i = 0; i < 10; i++) t[i] = new[] { "T" + (i + 1) + "_Step1_Frag" };
        t[10] = new[] { "Turn_Endings_A_ElectionSpeech", "Turn_Endings_SnO_WorldWar" };

        Check("E1 结局 turn 下标 = 10（不写死 10：判据是 Turn_Endings_*）",
            ExtraTurnCore.FindEndingTurn(t) == 10, ExtraTurnCore.FindEndingTurn(t).ToString());

        
        var t2 = new string[9][];
        for (int i = 0; i < 8; i++) t2[i] = new[] { "x" + i };
        t2[8] = new[] { "Turn_Endings_A_ElectionSpeech" };
        Check("E2 结局在下标 8 时也找得到（不是硬编码 10）",
            ExtraTurnCore.FindEndingTurn(t2) == 8, ExtraTurnCore.FindEndingTurn(t2).ToString());

        int idx;
        Check("E3 未插过 ⇒ Decide=0 且 index=结局下标",
            ExtraTurnCore.Decide(t, out idx) == 0 && idx == 10, ExtraTurnCore.Decide(t, out idx) + "/" + idx);

        
        var t3 = new string[12][];
        for (int i = 0; i < 10; i++) t3[i] = new[] { "T" + (i + 1) + "_Step1_Frag" };
        t3[10] = new[] { "OI_ExtraTurn_Noop" };
        t3[11] = new[] { "Turn_Endings_A_ElectionSpeech" };
        Check("E4 已插过 ⇒ Decide=1 且 index=marker 的位置（幂等）",
            ExtraTurnCore.Decide(t3, out idx) == 1 && idx == 10, ExtraTurnCore.Decide(t3, out idx) + "/" + idx);
        Check("E5 插过后结局 turn 是 12（1 基）", ExtraTurnCore.FindEndingTurn(t3) == 11,
            ExtraTurnCore.FindEndingTurn(t3).ToString());
        Check("E6 EndingTurnNoAfterInsert(10)=12", ExtraTurnCore.EndingTurnNoAfterInsert(10) == 12,
            ExtraTurnCore.EndingTurnNoAfterInsert(10).ToString());

        
        var t4 = new string[3][];
        t4[0] = new[] { "a" }; t4[1] = new[] { "b" }; t4[2] = new[] { "c" };
        Check("E7 没有 Turn_Endings_* ⇒ FindEndingTurn=-1 且 Decide=-1",
            ExtraTurnCore.FindEndingTurn(t4) == -1 && ExtraTurnCore.Decide(t4, out idx) == -1,
            ExtraTurnCore.FindEndingTurn(t4) + "/" + ExtraTurnCore.Decide(t4, out idx));
        Check("E8 IsEndingFragment 区分前缀", ExtraTurnCore.IsEndingFragment("Turn_Endings_X") &&
            !ExtraTurnCore.IsEndingFragment("Turn10_X") && !ExtraTurnCore.IsEndingFragment(null), "prefix");
        Check("E9 marker 名不与结局前缀冲突", !ExtraTurnCore.IsEndingFragment(ExtraTurnCore.Marker), ExtraTurnCore.Marker);

        Console.WriteLine();
        Console.WriteLine("checks=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
        Console.WriteLine(_fail == 0 ? "RESULT: GREEN" : "RESULT: RED");
        return _fail == 0 ? 0 : 1;
    }
}
