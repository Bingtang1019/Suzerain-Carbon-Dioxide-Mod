











using System;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail;

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label
                          + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static int Main()
    {
        Console.WriteLine("══════ LuaExpr：简单比较表达式的解析与比较 ══════");

        
        Console.WriteLine();
        Console.WriteLine("── ① TryParse 应接受（变量 op 字面量）──");
        ParseOk("X >= 6", "X", LuaExpr.Op.GreaterOrEqual, "6", "整数 >= 整数");
        ParseOk("BaseGame.Economy >= 4", "BaseGame.Economy", LuaExpr.Op.GreaterOrEqual, "4", "带点号的全名");
        ParseOk("BaseGame.Economy>=6", "BaseGame.Economy", LuaExpr.Op.GreaterOrEqual, "6", "无空格");
        ParseOk("A <= -1", "A", LuaExpr.Op.LessOrEqual, "-1", "负数字面量");
        ParseOk("A > 1.5", "A", LuaExpr.Op.Greater, "1.5", "小数字面量");
        ParseOk("A < 0", "A", LuaExpr.Op.Less, "0", "小于零");
        ParseOk("A == true", "A", LuaExpr.Op.Equal, "true", "布尔字面量 true");
        ParseOk("A == false", "A", LuaExpr.Op.Equal, "false", "布尔字面量 false");
        ParseOk("A != false", "A", LuaExpr.Op.NotEqual, "false", "不等于 false");
        ParseOk("A != true", "A", LuaExpr.Op.NotEqual, "true", "不等于 true");
        ParseOk("   A   ==   7   ", "A", LuaExpr.Op.Equal, "7", "首尾与内部空白");
        ParseOk("BaseGame.Economy_Nargis == 99", "BaseGame.Economy_Nargis", LuaExpr.Op.Equal, "99",
                "本仓真实变量名");

        
        Console.WriteLine();
        Console.WriteLine("── ② TryParse 应拒绝（复合/非法一律不解析）──");
        ParseBad("X >= 1 && Y >= 2", "含 && 的复合式");
        ParseBad("X >= 1 || Y >= 2", "含 || 的复合式");
        ParseBad("(X) >= 1", "含括号");
        ParseBad("X = 3", "单等号是赋值，不是比较");
        ParseBad("!A", "取反");
        ParseBad("A >= B", "右侧是变量（本实现只认字面量）");
        ParseBad("", "空串");
        ParseBad("   ", "全空白");
        ParseBad("BaseGame.SomeFlag", "裸名（不是比较式）");
        ParseBad("A >= 5 extra", "字面量后面还有垃圾");
        ParseBad("A >= \"x\"", "带引号的字符串字面量");
        ParseBad("1 >= A", "左侧是数字（不是变量名）");

        
        Console.WriteLine();
        Console.WriteLine("── ③ TryCompare 数字 ──");
        Cmp(true, "3", LuaExpr.Op.Less, "6", "3 < 6");
        Cmp(true, "6", LuaExpr.Op.GreaterOrEqual, "6", "6 >= 6（边界，本仓 X>=N 的核心）");
        Cmp(false, "3", LuaExpr.Op.GreaterOrEqual, "6", "3 >= 6 ⇒ 假");
        Cmp(true, "7", LuaExpr.Op.Greater, "6", "7 > 6");
        Cmp(true, "3", LuaExpr.Op.LessOrEqual, "3", "3 <= 3");
        Cmp(true, "4", LuaExpr.Op.Equal, "4", "4 == 4");
        Cmp(true, "4", LuaExpr.Op.NotEqual, "6", "4 != 6");
        Cmp(true, "3.0", LuaExpr.Op.Equal, "3", "3.0 == 3（小数形态）");
        Cmp(true, "-2", LuaExpr.Op.Less, "0", "-2 < 0");
        Cmp(true, " 5 ", LuaExpr.Op.GreaterOrEqual, "5", "左值带空白");

        
        Console.WriteLine();
        Console.WriteLine("── ④ TryCompare 布尔 ──");
        Cmp(true, "true", LuaExpr.Op.Equal, "true", "true == true");
        Cmp(false, "false", LuaExpr.Op.Equal, "true", "false == true ⇒ 假");
        Cmp(false, "false", LuaExpr.Op.NotEqual, "false", "false != false ⇒ 假");
        Cmp(true, "True", LuaExpr.Op.Equal, "true", "大小写不敏感");
        Cmp(true, "1", LuaExpr.Op.Equal, "true", "1 == true（通道给出 1 的布尔）");
        Cmp(true, "0", LuaExpr.Op.Equal, "false", "0 == false");
        CmpUnjudgeable("true", LuaExpr.Op.Greater, "false", "布尔用 > ⇒ 判不了（不是 false）");

        
        Console.WriteLine();
        Console.WriteLine("── ⑤ TryCompare 判不了的三类（必须返回 false，且不是「结果=假」）──");
        CmpUnjudgeable("hello", LuaExpr.Op.GreaterOrEqual, "6", "左值不是数字");
        CmpUnjudgeable("", LuaExpr.Op.Equal, "1", "左值为空");
        CmpUnjudgeable("maybe", LuaExpr.Op.Equal, "true", "左值不是布尔词");

        
        Console.WriteLine();
        Console.WriteLine("── ⑥ Shape（每形态只告警一次的键）──");
        Check(LuaExpr.Shape("X >= 6") == "cmp:>=", "Shape(X >= 6) == cmp:>=", LuaExpr.Shape("X >= 6"));
        Check(LuaExpr.Shape("X == true") == "cmp:==", "Shape(X == true) == cmp:==", LuaExpr.Shape("X == true"));
        Check(LuaExpr.Shape("X >= 1 && Y >= 2") == "and", "Shape(&&) == and", LuaExpr.Shape("X >= 1 && Y >= 2"));
        Check(LuaExpr.Shape("X >= 1 || Y >= 2") == "or", "Shape(||) == or", LuaExpr.Shape("X >= 1 || Y >= 2"));
        Check(LuaExpr.Shape("BaseGame.SomeFlag") == "单名", "Shape(裸名) == 单名", LuaExpr.Shape("BaseGame.SomeFlag"));
        Check(LuaExpr.Shape("") == "空", "Shape(空) == 空");

        
        Console.WriteLine();
        Console.WriteLine("── ⑦ Tri 三态渲染（「读不到」与「读到 false」必须可区分）──");
        Check(LuaExpr.Text(Tri.True) == "真", "Tri.True → 真");
        Check(LuaExpr.Text(Tri.False) == "假", "Tri.False → 假");
        Check(LuaExpr.Text(Tri.Unknown) != "假", "Tri.Unknown **不得**渲染成「假」", LuaExpr.Text(Tri.Unknown));
        Check(LuaExpr.Text(Tri.Unknown).IndexOf("未知", StringComparison.Ordinal) >= 0,
              "Tri.Unknown 文案里必须出现「未知」", LuaExpr.Text(Tri.Unknown));
        Check((int)Tri.False == 0 && (int)Tri.True == 1 && (int)Tri.Unknown == 2,
              "Tri 枚举值稳定（历史兼容：0/1/2）");
        Check(Tri.Unknown != Tri.False, "Tri.Unknown != Tri.False（编译期就分得开）");

        
        Console.WriteLine();
        Console.WriteLine("── ⑧ IsIdentifier（裸名只认布尔，形状先判）──");
        Check(LuaExpr.IsIdentifier("BaseGame.Economy"), "BaseGame.Economy 是合法名");
        Check(LuaExpr.IsIdentifier("A_1.b2"), "A_1.b2 是合法名");
        Check(!LuaExpr.IsIdentifier("1A"), "1A 不是合法名（不能以数字开头）");
        Check(!LuaExpr.IsIdentifier("A B"), "A B 不是合法名（含空格）");
        Check(!LuaExpr.IsIdentifier("A >= 1"), "A >= 1 不是裸名");
        Check(!LuaExpr.IsIdentifier(""), "空串不是合法名");

        
        Console.WriteLine();
        Console.WriteLine("═══════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ═══════════════");
        return _fail == 0 ? 0 : 1;
    }

    

    private static void ParseOk(string expr, string var, LuaExpr.Op op, string lit, string label)
    {
        string v, l;
        LuaExpr.Op o;
        bool ok = LuaExpr.TryParse(expr, out v, out o, out l);
        bool exact = ok
                     && string.Equals(v, var, StringComparison.Ordinal)
                     && o == op
                     && string.Equals(l, lit, StringComparison.Ordinal);
        Check(exact, "解析 " + label,
              ok ? ("var=" + v + " op=" + LuaExpr.OpText(o) + " lit=" + l) : "TryParse=false（不该拒绝）");
    }

    private static void ParseBad(string expr, string label)
    {
        string v, l;
        LuaExpr.Op o;
        bool ok = LuaExpr.TryParse(expr, out v, out o, out l);
        Check(!ok, "拒绝 " + label, ok ? ("不该接受，却解析成 var=" + v + " op=" + LuaExpr.OpText(o) + " lit=" + l) : "");
    }

    private static void Cmp(bool expect, string left, LuaExpr.Op op, string lit, string label)
    {
        bool r;
        bool judged = LuaExpr.TryCompare(left, op, lit, out r);
        Check(judged && r == expect, label,
              judged ? ("结果=" + r) : "判不了（TryCompare=false）");
    }

    private static void CmpUnjudgeable(string left, LuaExpr.Op op, string lit, string label)
    {
        bool r;
        bool judged = LuaExpr.TryCompare(left, op, lit, out r);
        Check(!judged, label, judged ? ("本应判不了，却给出 结果=" + r) : "判不了 ✓（不等于 false）");
    }
}
