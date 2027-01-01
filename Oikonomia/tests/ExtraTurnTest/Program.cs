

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

    private static string[][] Make(int n)
    {
        var t = new string[n][];
        for (int i = 0; i < n; i++) t[i] = new[] { "T" + (i + 1) + "_Step1_Frag" };
        t[n - 1] = new[] { "Turn_Endings_SnO_WorldWar", "Turn_Endings_SnO_RumburgWarWin" };
        return t;
    }

    private static int Main()
    {
        
        var orig = Make(11);
        var t11 = new string[13][];
        for (int i = 0; i < 10; i++) t11[i] = orig[i];
        t11[10] = new[] { "Turn_Endings_SnO_WorldWar", "Turn_Endings_SnO_RumburgWarWin",
                           "Turn_Endings_A_ElectionSpeech", "Turn_Endings_A_ElectionSpeech_MaroonSquare" };
        t11[11] = new string[0];
        t11[12] = new string[0];

        int e;
        Check("E1 结局 turn 下标 = 10", ExtraTurnCore.FindEndingTurn(t11) == 10, ExtraTurnCore.FindEndingTurn(t11).ToString());
        Check("E2 演说 turn = 10（未拆时与结局同下标）", ExtraTurnCore.FindSpeechTurn(t11) == 10, ExtraTurnCore.FindSpeechTurn(t11).ToString());
        Check("E3 未拆 ⇒ Decide=0 且 endingIndex=10",
            ExtraTurnCore.Decide(t11, out e) == 0 && e == 10, ExtraTurnCore.Decide(t11, out e) + "/" + e);

        
        var split = new string[12][];
        for (int i = 0; i < 10; i++) split[i] = orig[i];
        split[10] = new[] { "Turn_Endings_SnO_WorldWar", "Turn_Endings_SnO_RumburgWarWin" };
        split[11] = new[] { "Turn_Endings_A_ElectionSpeech", "Turn_Endings_A_ElectionSpeech_MaroonSquare" };
        Check("E4 已拆 ⇒ Decide=1 且 endingIndex=10",
            ExtraTurnCore.Decide(split, out e) == 1 && e == 10, ExtraTurnCore.Decide(split, out e) + "/" + e);
        Check("E5 拆后演说 turn = 11（T12）", ExtraTurnCore.FindSpeechTurn(split) == 11, ExtraTurnCore.FindSpeechTurn(split).ToString());
        Check("E6 拆后结局 turn 仍 = 10（T11 第一步留在 T11）", ExtraTurnCore.FindEndingTurn(split) == 10, ExtraTurnCore.FindEndingTurn(split).ToString());
        Check("E7 SpeechTurnNoAfterSplit(10)=12", ExtraTurnCore.SpeechTurnNoAfterSplit(10) == 12, ExtraTurnCore.SpeechTurnNoAfterSplit(10).ToString());

        
        var v = new string[6][];
        for (int i = 0; i < 4; i++) v[i] = new[] { "x" + i };
        v[4] = new[] { "Turn_Endings_A_ElectionSpeech" };
        v[5] = new[] { "y" };
        Check("E8 结局在别处（下标 4）也认", ExtraTurnCore.FindEndingTurn(v) == 4 && ExtraTurnCore.FindSpeechTurn(v) == 4,
            ExtraTurnCore.FindEndingTurn(v) + "/" + ExtraTurnCore.FindSpeechTurn(v));

        
        var none = new string[3][];
        none[0] = new[] { "a" }; none[1] = new[] { "b" }; none[2] = new[] { "c" };
        Check("E9 没有 Turn_Endings_* ⇒ Decide=-1", ExtraTurnCore.Decide(none, out e) == -1, ExtraTurnCore.Decide(none, out e).ToString());
        Check("E10 有结局没演说 ⇒ Decide=-1", ExtraTurnCore.Decide(orig, out e) == -1, ExtraTurnCore.Decide(orig, out e).ToString());
        Check("E11 IsEndingFragment 只认 Turn_Endings_ 前缀",
            ExtraTurnCore.IsEndingFragment("Turn_Endings_X") && !ExtraTurnCore.IsEndingFragment("Turn10_X")
            && !ExtraTurnCore.IsEndingFragment(null), "prefix");

        Console.WriteLine();
        Console.WriteLine("checks=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
        Console.WriteLine(_fail == 0 ? "RESULT: GREEN" : "RESULT: RED");
        return _fail == 0 ? 0 : 1;
    }
}
