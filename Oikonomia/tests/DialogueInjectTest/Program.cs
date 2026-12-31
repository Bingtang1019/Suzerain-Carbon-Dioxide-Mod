










using System;
using Oikonomia;

namespace DialogueInjectTest
{
    internal static class Program
    {
        private static int _pass, _fail;

        private static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== C2SelectCore · 离线机械断言（原 DialogueInjectTest 工程）===");
            Console.WriteLine();

            T9_C2SelectCore();
            T9b_C2Deselect();

            Console.WriteLine();
            Console.WriteLine("=== 结果：" + _pass + " 通过 / " + _fail + " 失败 ===");
            if (_fail > 0) Console.WriteLine("★ 有失败项 ⇒ 退出码 1");
            return _fail == 0 ? 0 : 1;
        }

        
        
        
        
        private static void T9_C2SelectCore()
        {
            Section("T9 C2 判定核：作用域 / 上下限夹紧 / 选择四态 / 确认文案（C2SelectCore）");

            const string Prefixes =
                "Turn06_Decision_Megaproject|Turn04_Decision_RegionalInvestment|Turn08_Decision_IndustrialExpansion|Turn01_Decision_InfrastructureProject";

            
            Check("T9 前缀拆分 4 个", C2Scope.SplitPrefixes(Prefixes).Length == 4,
                "实际=" + C2Scope.SplitPrefixes(Prefixes).Length);
            Check("T9 空前缀串 ⇒ 0 个", C2Scope.SplitPrefixes("").Length == 0);

            
            string fam;
            Check("T9 命中 Megaproject",
                C2Scope.Match("Turn06_Decision_Megaproject", Prefixes, out fam) && fam == "Turn06_Decision_Megaproject");
            Check("T9 命中带后缀的变体（RoR 新增项自动覆盖）",
                C2Scope.Match("Turn06_Decision_Megaproject_Arvory", Prefixes, out fam), "族=" + fam);
            Check("T9 忽略大小写",
                C2Scope.Match("turn04_decision_regionalinvestment", Prefixes, out fam), "族=" + fam);
            Check("T9 不命中 ⇒ false 且族为空",
                !C2Scope.Match("Turn02_Decision_Funeral", Prefixes, out fam) && fam == "");
            Check("T9 空身份 ⇒ false", !C2Scope.Match("", Prefixes, out fam));
            Check("T9 空前缀表 ⇒ false", !C2Scope.Match("Turn06_Decision_Megaproject", "", out fam));

            
            var l1 = C2Plan.Limits(4, 1, 9);
            Check("T9 4 项 / cfg 1..9 ⇒ 1..4", l1.Min == 1 && l1.Max == 4, l1.Describe());
            var l2 = C2Plan.Limits(9, 1, 9);
            Check("T9 9 项 / cfg 1..9 ⇒ 1..9", l2.Min == 1 && l2.Max == 9, l2.Describe());
            var l3 = C2Plan.Limits(2, 3, 9);
            Check("T9 ★ min 超过本页项数 ⇒ min 夹到 max", l3.Min == 2 && l3.Max == 2, l3.Describe());
            var l4 = C2Plan.Limits(0, 1, 9);
            Check("T9 0 项 ⇒ min=max=0（本页不做多选）", l4.Min == 0 && l4.Max == 0, l4.Describe());
            var l5 = C2Plan.Limits(5, 0, 0);
            Check("T9 cfg 非法（0/0）⇒ 回落默认 1..min(9,项数)", l5.Min == 1 && l5.Max == 5, l5.Describe());
            var l6 = C2Plan.Limits(5, 1, 200);
            Check("T9 cfg max 越界（200）⇒ 回落 9 再夹到项数", l6.Min == 1 && l6.Max == 5, l6.Describe());

            
            var sel = new C2Selection();
            sel.Reset(3, C2Plan.Limits(3, 1, 2));
            string why;
            Check("T9 选第 0 项 ⇒ ok", sel.TryPick(0, out why) == "ok", why);
            Check("T9 重复选第 0 项 ⇒ dup（幂等，不再执行指令）", sel.TryPick(0, out why) == "dup", why);
            Check("T9 选第 1 项 ⇒ ok", sel.TryPick(1, out why) == "ok", why);
            Check("T9 已达上限 2 ⇒ 第 2 项 full", sel.TryPick(2, out why) == "full", why);
            Check("T9 越界索引 ⇒ bad-index", sel.TryPick(9, out why) == "bad-index", why);
            Check("T9 负索引 ⇒ bad-index", sel.TryPick(-1, out why) == "bad-index", why);
            Check("T9 已选数 = 2", sel.Count == 2, "Count=" + sel.Count);
            Check("T9 Picked 顺序 = 0,1", sel.Picked.Count == 2 && sel.Picked[0] == 0 && sel.Picked[1] == 1);
            Check("T9 Describe 带分子分母", sel.Describe().Contains("已选=2/2"), sel.Describe());

            
            var sel2 = new C2Selection();
            sel2.Reset(4, C2Plan.Limits(4, 2, 9));
            sel2.TryPick(0, out why);
            Check("T9 只选 1 项 / 下限 2 ⇒ 不能确认", !sel2.CanConfirm(out why), why);
            Check("T9 不能确认的原因串非空", !string.IsNullOrEmpty(why), "why=[" + why + "]");
            sel2.TryPick(1, out why);
            Check("T9 选 2 项 / 下限 2 ⇒ 可以确认", sel2.CanConfirm(out why), why);

            
            Check("T9 ConfirmText 替换 {n}", sel2.ConfirmText("确认（已选 {n} 项）") == "确认（已选 2 项）",
                sel2.ConfirmText("确认（已选 {n} 项）"));
            Check("T9 ConfirmText 无 {n} ⇒ 末尾补计数",
                sel2.ConfirmText("确认上述选择") == "确认上述选择（已选 2 项）", sel2.ConfirmText("确认上述选择"));
            Check("T9 ConfirmText 空模板 ⇒ 有兜底文案",
                sel2.ConfirmText("") == "确认上述选择（已选 2 项）", sel2.ConfirmText(""));

            
            sel2.Reset(4, C2Plan.Limits(4, 1, 9));
            Check("T9 Reset 清空已选", sel2.Count == 0 && !sel2.Contains(0), sel2.Describe());
        }

        
        
        
        
        
        private static void T9b_C2Deselect()
        {
            Section("T9b C2 取消：撤回规则（C2UndoRule）/ 账本（CanUnpick·TryUnpick·TryToggle）/ 边界");
            string why;

            
            const string RegionalInstr =
                "BaseGame.Policy_Turn04_RegionalInvestment_Gruni = true;\n"
                + "BaseGame.Decision_Turn04_RegionalInvestment_Gruni = true;\n"
                + "BaseGame.GovernmentBudget -= 2;\n"
                + "BaseGame.Public_Opinion += 1;\n"
                + "BaseGame.Economy_Gruni += 1;";

            
            var p1 = C2UndoRule.Plan(RegionalInstr);
            Check("T9b 地区投资指令（5 句）可撤销", p1.Reversible, p1.Describe());
            Check("T9b 5 句全部可逆", p1.Count == 5 && p1.ReversibleCount == 5, p1.Describe());
            Check("T9b `-= 2` 的逆是 `+= 2`",
                p1.InverseInstruction.IndexOf("BaseGame.GovernmentBudget += 2;", StringComparison.Ordinal) >= 0,
                p1.InverseInstruction);
            Check("T9b `+= 1` 的逆是 `-= 1`",
                p1.InverseInstruction.IndexOf("BaseGame.Public_Opinion -= 1;", StringComparison.Ordinal) >= 0,
                p1.InverseInstruction);
            Check("T9b `= true` 的逆是 `= false`",
                p1.InverseInstruction.IndexOf("BaseGame.Policy_Turn04_RegionalInvestment_Gruni = false;", StringComparison.Ordinal) >= 0,
                p1.InverseInstruction);
            Check("T9b 反向指令非空且不再残留原文的净变化",
                p1.InverseInstruction.Length > 0
                && p1.InverseInstruction.IndexOf("GovernmentBudget -= 2", StringComparison.Ordinal) < 0,
                p1.InverseInstruction);

            var p2 = C2UndoRule.Plan("BaseGame.Decision_Turn04_RegionalInvestment_DontInvest = true;");
            Check("T9b 「不投资」那种纯旗标指令可撤销（1 行 ↔ 1 行）",
                p2.Reversible
                && p2.InverseInstruction == "BaseGame.Decision_Turn04_RegionalInvestment_DontInvest = false;",
                p2.Describe());

            var p3 = C2UndoRule.Plan("BaseGame.Economy += -3;");
            Check("T9b 右值带负号时原样保留（+= -3 ⇒ -= -3）",
                p3.Reversible && p3.InverseInstruction == "BaseGame.Economy -= -3;", p3.Describe());

            
            var b1 = C2UndoRule.Plan("BaseGame.Economy = 5;");
            Check("T9b `= 5` 绝对值赋值 ⇒ 不可撤销", !b1.Reversible, b1.Describe());
            var b2 = C2UndoRule.Plan("BaseGame.Economy *= 2;");
            Check("T9b `*=` ⇒ 不可撤销", !b2.Reversible, b2.Describe());
            var b3 = C2UndoRule.Plan("EnableDecision(\"Turn04_XXX\");");
            Check("T9b 函数调用 / 含引号 ⇒ 不可撤销", !b3.Reversible, b3.Describe());
            var b4 = C2UndoRule.Plan("");
            Check("T9b 空指令 ⇒ 不可撤销（没有可撤回的副作用）", !b4.Reversible, b4.Describe());
            var b5 = C2UndoRule.Plan("BaseGame.A = true;\nBaseGame.B = 5;");
            Check("T9b 混合（1 可逆 + 1 不可逆）⇒ 整串不可撤销，且**不发**反向指令（不做部分撤回）",
                !b5.Reversible && b5.InverseInstruction.Length == 0, b5.Describe());

            
            var s = new C2Selection();
            s.Reset(3, C2Plan.Limits(3, 1, 3));
            Check("T9b 选第 0 项 ⇒ ok", s.TryPick(0, out why) == "ok", why);
            s.NoteUndo(0, p1.InverseInstruction);
            string inv, uw;
            Check("T9b 已选且有撤回指令 ⇒ CanUnpick=ok",
                s.CanUnpick(0, out uw, out inv) == "ok" && inv.Length > 0, uw);
            Check("T9b UndoOf 交回同一条（非空）撤回指令",
                s.UndoOf(0).Length > 0 && s.UndoOf(0) == p1.InverseInstruction, s.UndoOf(0));
            Check("T9b 可撤回项数 = 1", s.UndoCappableCount == 1, s.Describe());

            string r1 = s.TryUnpick(0, out uw, out inv);
            Check("T9b TryUnpick(0) ⇒ ok", r1 == "ok", uw);
            Check("T9b ★ 取消后第 0 项**真的不在已选里**（不是只改了勾）",
                !s.Contains(0) && s.Count == 0, s.Describe());

            
            bool nowPicked;
            string t1 = s.TryToggle(0, out why, out inv, out nowPicked);
            Check("T9b 取消后再点 ⇒ 是「选中」不是取消",
                t1 == "pick" && nowPicked && s.Contains(0), t1 + "｜" + why);
            Check("T9b 没选过的 TryUnpick ⇒ not-picked（不是取消）",
                s.TryUnpick(1, out uw, out inv) == "not-picked", uw);

            
            s.NoteUndo(0, "");                       
            Check("T9b 已选但无可撤回方式 ⇒ CanUnpick=no-undo",
                s.CanUnpick(0, out uw, out inv) == "no-undo", uw);
            Check("T9b 已选但无可撤回方式 ⇒ TryUnpick 也拒绝，且**已选不变**",
                s.TryUnpick(0, out uw, out inv) == "no-undo" && s.Contains(0), uw + "｜" + s.Describe());

            
            s.NoteUndo(0, p1.InverseInstruction);
            s.TryUnpick(0, out uw, out inv);
            Check("T9b 取消到 0 项 / 下限 1 ⇒ 不能确认",
                !s.CanConfirm(out why) && s.Count == 0, why);

            
            var s2 = new C2Selection();
            s2.Reset(3, C2Plan.Limits(3, 1, 2));
            s2.TryPick(0, out why); s2.NoteUndo(0, "BaseGame.A -= 1;");
            s2.TryPick(1, out why); s2.NoteUndo(1, "BaseGame.B -= 1;");
            Check("T9b 已满（2/2）", s2.Count == 2, s2.Describe());
            Check("T9b 满员时点第 2 项仍 full",
                s2.TryToggle(2, out why, out inv, out nowPicked) == "full", why);
            string t2 = s2.TryToggle(1, out why, out inv, out nowPicked);
            Check("T9b ★ 满员时**再点已选项** ⇒ 取消（不是 full）",
                t2 == "unpick" && !nowPicked && s2.Count == 1, t2 + "｜" + why);
            Check("T9b 取消后空出名额 ⇒ 第 2 项又能选",
                s2.TryToggle(2, out why, out inv, out nowPicked) == "pick" && nowPicked, why);

            
            s2.NoteUndo(2, "BaseGame.C -= 1;");
            Check("T9b 登记后可撤回项数 = 2", s2.UndoCappableCount == 2, s2.Describe());
            s2.Reset(3, C2Plan.Limits(3, 1, 3));
            Check("T9b Reset 清空已选**与撤回登记**",
                s2.Count == 0 && s2.UndoCappableCount == 0 && s2.UndoOf(2).Length == 0, s2.Describe());
        }

        
        
        
        private static void Section(string title)
        {
            Console.WriteLine("── " + title);
        }

        private static void Check(string label, bool ok, string detail = "")
        {
            if (ok) { _pass++; Console.WriteLine("  ✔ " + label); }
            else
            {
                _fail++;
                Console.WriteLine("  ✘ " + label + (string.IsNullOrEmpty(detail) ? "" : "  ｜ " + detail));
            }
        }
    }
}
