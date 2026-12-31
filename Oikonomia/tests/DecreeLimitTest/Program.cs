













using System;
using Oikonomia;

class Program
{
    static int fails = 0;
    static int total = 0;
    static bool before = false;

    static void Check(string name, int expect, int baseV,
        int depts, int ministryBonus, bool eco, int ecoBonus, bool con, int conBonus,
        bool emg, int emgBonus, bool crisis, int crisisPenalty,
        bool protest, int unrest, bool revolt, int revoltPenalty, int floor,
        string mustContain = null,
        bool corruption = false, int corruptionPenalty = -1)
    {
        total++;
        string detail;
        int got = DecreeLimitCore.Compute(baseV, depts, ministryBonus, 4, 2, eco, ecoBonus, con, conBonus,
            emg, emgBonus, crisis, crisisPenalty, corruption, corruptionPenalty,
            protest, unrest, revolt, revoltPenalty, floor, out detail);
        bool ok = got == expect;
        if (mustContain != null && detail.IndexOf(mustContain, StringComparison.Ordinal) < 0) ok = false;
        if (!ok) fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(34)
            + " = " + got + "（期望 " + expect + "）"
            + (mustContain != null ? ("  含「" + mustContain + "」" + (detail.IndexOf(mustContain, StringComparison.Ordinal) >= 0 ? "✓" : "✗")) : ""));
        if (name.StartsWith("明细")) Console.WriteLine("          明细：" + detail);
    }

    
    
    
    
    static void CheckOwn(string name, int expect,
        int baseV, int depts, bool con, bool emg, bool crisis, bool corruption, bool protest,
        bool revolt, int economyTier, int floor = 1,
        string mustContain = null, int ministryBonus = 1, int ministryFullBonus = 2,
        int dangerDelta = -1, int unstableDelta = 0, int stableDelta = 1, int growingDelta = 2,
        int constitutionBonus = 1, int emergencyBonus = 2, int crisisPenalty = -2,
        int corruptionPenalty = -1, int unrestPenalty = -1, int revoltPenalty = -2)
    {
        total++;
        string detail;
        int got = OwnDecreeLimitCore.Compute(baseV,
            depts, ministryBonus, 4, ministryFullBonus,
            economyTier, dangerDelta, unstableDelta, stableDelta, growingDelta,
            con, constitutionBonus,
            emg, emergencyBonus,
            crisis, crisisPenalty,
            corruption, corruptionPenalty,
            protest, unrestPenalty,
            revolt, revoltPenalty,
            floor, out detail);
        bool ok = got == expect;
        if (mustContain != null && detail.IndexOf(mustContain, StringComparison.Ordinal) < 0) ok = false;
        if (!ok) fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(34)
            + " = " + got + "（期望 " + expect + "）"
            + (mustContain != null ? ("  含「" + mustContain + "」" + (detail.IndexOf(mustContain, StringComparison.Ordinal) >= 0 ? "✓" : "✗")) : ""));
        if (name.StartsWith("明细")) Console.WriteLine("          明细：" + detail);
    }

    
    
    
    
    
    
    
    
    
    
    sealed class PanelSim
    {
        public int TurnNo;
        public int Limit;
        public int Count;                 
        public int StoredTurn = int.MinValue;
        public int StoredSigned;
        public bool PerTurn;              

        
        public void OpenPanel()
        {
            Count = 0;
            if (!PerTurn) return;
            int signed = OwnDecreeLimitCore.SignedThisTurn(StoredTurn, StoredSigned, TurnNo);
            
            if (TurnNo >= 0) StoredTurn = TurnNo;
            StoredSigned = signed;
            Count = signed;
        }

        
        public bool Sign()
        {
            if (PerTurn && OwnDecreeLimitCore.QuotaExhausted(Count, Limit)) return false;
            if (Count < Limit) Count++;          
            
            if (PerTurn) { if (TurnNo >= 0) StoredTurn = TurnNo; StoredSigned = Count; }
            return true;
        }

        public bool Exhausted
        {
            get { return OwnDecreeLimitCore.QuotaExhausted(Count, Limit); }
        }
    }

    static void CheckSeq(string name, bool want, bool got, string note)
    {
        total++;
        bool ok = want == got;
        if (!ok) fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(34) + " = " + got
            + "（期望 " + want + "）  " + note);
    }

    static void CheckSeqInt(string name, int want, int got, string note)
    {
        total++;
        bool ok = want == got;
        if (!ok) fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(34) + " = " + got
            + "（期望 " + want + "）  " + note);
    }

    static void Main(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
            if (string.Equals(args[i], "--before", StringComparison.Ordinal)) before = true;

        Console.WriteLine("═══ 总统令动态上限：计算核心单元测试 ═══");
        Console.WriteLine("（默认参数：基数 4 / 部门 +1 / 经济 +1 / 宪法 +1 / 紧急 +2 / 危机 −2 / 腐败 −1 / 抗议 −1 / 起义 −2 / 下限 2）");
        Console.WriteLine("");

        Check("① 纯基线（无任何加成）", 4, 4, 0, 1, false, 1, false, 1, false, 2, false, -2, false, -1, false, -2, 2);
        Check("② 四部门全加（+4 再额外 +2）", 10, 4, 4, 1, false, 1, false, 1, false, 2, false, -2, false, -1, false, -2, 2, "四部门齐全(+2)");
        Check("③ 四部门 + 经济 + 宪法", 12, 4, 4, 1, true, 1, true, 1, false, 2, false, -2, false, -1, false, -2, 2, "+4");
        Check("④ 全部加成（含紧急 +2）", 14, 4, 4, 1, true, 1, true, 1, true, 2, false, -2, false, -1, false, -2, 2, "紧急状态");
        Check("⑤ 危机 −2", 12, 4, 4, 1, true, 1, true, 1, true, 2, true, -2, false, -1, false, -2, 2, "危机");
        Check("⑥ 危机 + 和平抗议", 11, 4, 4, 1, true, 1, true, 1, true, 2, true, -2, true, -1, false, -2, 2, "和平抗议");
        Check("⑦ 危机 + 起义 −2", 10, 4, 4, 1, true, 1, true, 1, true, 2, true, -2, false, -1, true, -2, 2, "全国起义");
        Check("⑧ 下限触发（4−2−1−2=−1→2）", 2, 4, 0, 1, false, 1, false, 1, false, 2, true, -2, true, -1, true, -2, 2, "触底取 2");
        Check("⑨ 长局负面全开仍不低于下限", 2, 4, 0, 1, false, 1, false, 1, false, 2, true, -2, true, -1, true, -2, 2);
        Check("⑩ 单项加成 0 但四部门齐全仍 +2", 6, 4, 4, 0, false, 1, false, 1, false, 2, false, -2, false, -1, false, -2, 2);
        Check("⑪ 危机惩罚设为 0 时不扣", 4, 4, 0, 1, false, 1, false, 1, false, 2, true, 0, false, -1, false, -2, 2);
        Check("⑫ 下限可配（改 5）", 5, 4, 0, 1, false, 1, false, 1, false, 2, true, -2, true, -1, true, -2, 5, "触底取 5");
        Check("⑬ 基数可配（改 10，负面全开）", 5, 10, 0, 1, false, 1, false, 1, false, 2, true, -2, true, -1, true, -2, 2);
        
        Check("⑭ 明细含负原始值", 2, 4, 0, 1, false, 1, false, 1, false, 2, true, -2, true, -1, true, -2, 2, "原始 -1");
        
        Check("⑮ 明细含零原始值", 2, 4, 1, 1, false, 1, false, 1, false, 2, true, -2, true, -1, true, -2, 2, "原始 0");

        
        
        Check("⑯ 仅腐败 −1（4−1=3）", 3, 4, 0, 1, false, 1, false, 1, false, 2, false, -2, false, -1, false, -2, 2, "腐败(-1)", true, -1);
        Check("⑰ 腐败 + 危机 → 触底 2", 2, 4, 0, 1, false, 1, false, 1, false, 2, true, -2, false, -1, false, -2, 2, "触底取 2", true, -1);
        Check("⑱ 腐败 + 四部门全加 = 9", 9, 4, 4, 1, false, 1, false, 1, false, 2, false, -2, false, -1, false, -2, 2, "腐败(-1)", true, -1);
        Check("⑲ CorruptionPenalty=0 不扣", 4, 4, 0, 1, false, 1, false, 1, false, 2, false, -2, false, -1, false, -2, 2, null, true, 0);

        
        
        
        Console.WriteLine("");
        Console.WriteLine("═══ 自建总统令独立名额（人类 2026-12-25：下限 1 · 基础 2 · 经济三档 · 其余同原版）═══");
        Console.WriteLine("（缺省参数：基础 2 / 部门 +1（四部门齐全再 +2）/ 危险 −1 · 不稳定 0 · 稳定 +1 · 增长 +2 /");
        Console.WriteLine("  宪法 +1 / 紧急 +2 / 危机 −2 / 腐败 −1 / 抗议 −1 / 起义 −2 / 下限 1）");
        Console.WriteLine("");

        CheckOwn("O1 纯基线（经济未知）", 2, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierUnknown);
        CheckOwn("O2 经济危险 −1 → 1", 1, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierDanger, 1, "经济危险(-1)");
        CheckOwn("O3 经济不稳定 0 → 2", 2, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierUnstable, 1, "经济不稳定(0)");
        CheckOwn("O4 经济稳定 +1 → 3", 3, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierStable, 1, "经济稳定(+1)");
        CheckOwn("O5 经济增长 +2 → 4", 4, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierGrowing, 1, "经济增长(+2)");
        CheckOwn("O6 四部门全加 → 2+4+2=8", 8, 2, 4, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierUnknown, 1, "四部门齐全(+2)");
        CheckOwn("O7 四部门全加 + 稳定 → 9", 9, 2, 4, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierStable);
        CheckOwn("O8 增长 + 宪法 + 紧急 → 7", 7, 2, 0, true, true, false, false, false, false,
            OwnDecreeLimitCore.TierGrowing, 1, "紧急状态");
        CheckOwn("O9 危险 + 危机 → 触底 1", 1, 2, 0, false, false, true, false, false, false,
            OwnDecreeLimitCore.TierDanger, 1, "触底取 1");
        CheckOwn("O10 负面全开 → 触底 1", 1, 2, 0, false, false, true, true, true, true,
            OwnDecreeLimitCore.TierDanger, 1, "原始 -5");
        CheckOwn("O11 增长 + 抗议 → 3", 3, 2, 0, false, false, false, false, true, false,
            OwnDecreeLimitCore.TierGrowing);
        CheckOwn("O12 稳定 + 腐败 → 2", 2, 2, 0, false, false, false, true, false, false,
            OwnDecreeLimitCore.TierStable);
        CheckOwn("O13 增长 + 紧急 → 6", 6, 2, 0, false, true, false, false, false, false,
            OwnDecreeLimitCore.TierGrowing);
        CheckOwn("O14 危险 + 起义 → 触底 1", 1, 2, 0, false, false, false, false, false, true,
            OwnDecreeLimitCore.TierDanger, 1, "触底取 1");
        CheckOwn("O15 下限可配（改 3）", 3, 2, 0, false, false, true, true, true, true,
            OwnDecreeLimitCore.TierDanger, 3, "触底取 3");
        CheckOwn("O16 基础可配（改 5）+ 增长 → 7", 7, 5, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierGrowing);
        CheckOwn("O17 不稳定加成可配（改 −2）→ 0→1", 1, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierUnstable, 1, null, 1, 2, -1, -2, 1, 2);
        CheckOwn("O18 两部门 + 稳定 → 2+2+1=5", 5, 2, 2, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierStable);
        CheckOwn("O19 未到门槛（档位=未知）→ 2", 2, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierUnknown);
        CheckOwn("明细 O20 含「每回合」", 4, 2, 0, false, false, false, false, false, false,
            OwnDecreeLimitCore.TierGrowing, 1, "每回合");

        
        total++;
        bool tierOk = OwnDecreeLimitCore.TierDanger == 0 && OwnDecreeLimitCore.TierUnstable == 1
                      && OwnDecreeLimitCore.TierStable == 2 && OwnDecreeLimitCore.TierGrowing == 3
                      && OwnDecreeLimitCore.TierUnknown == -1;
        if (!tierOk) fails++;
        Console.WriteLine((tierOk ? "  PASS  " : "  FAIL  ") + "O21 档位常量 = 0/1/2/3（未知 −1）".PadRight(34)
            + " = " + (tierOk ? "一致" : "不一致"));

        total++;
        bool nameOk = OwnDecreeLimitCore.TierName(OwnDecreeLimitCore.TierDanger) == "危险"
                      && OwnDecreeLimitCore.TierName(OwnDecreeLimitCore.TierStable) == "稳定"
                      && OwnDecreeLimitCore.TierName(OwnDecreeLimitCore.TierGrowing) == "增长";
        if (!nameOk) fails++;
        Console.WriteLine((nameOk ? "  PASS  " : "  FAIL  ") + "O22 档位名 危险/稳定/增长".PadRight(34)
            + " = " + (nameOk ? "一致" : "不一致"));

        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("═══ 序列级：自建总统令的「每回合可签数」═══");
        Console.WriteLine("  臂 = " + (before
            ? "BEFORE（2.17.62 复现：上限 = 原版公式那条数，且没有每回合记账）⇒ 应当**红**"
            : "AFTER（2.17.63 实现：独立公式 + 每回合记账 + 签满拦截）⇒ 应当**绿**"));
        Console.WriteLine("");

        
        int limitGrowing = before
            ? DecreeLimitCore.Compute(4, 0, 1, 4, 2, true, 1, false, 1, false, 2, false, -2,
                false, -1, false, -1, false, -2, 2, out _)
            : OwnDecreeLimitCore.Compute(2, 0, 1, 4, 2, OwnDecreeLimitCore.TierGrowing, -1, 0, 1, 2,
                false, 1, false, 2, false, -2, false, -1, false, -1, false, -2, 1, out _);
        Console.WriteLine("  上限（经济=增长，其余无加成）= " + limitGrowing
            + (before ? "  ← BEFORE：原版公式 base 4 + 增长 +1" : "  ← AFTER：人类公式 base 2 + 增长 +2"));

        
        var sim = new PanelSim { TurnNo = 3, Limit = limitGrowing, PerTurn = !before };
        sim.OpenPanel();
        for (int i = 0; i < limitGrowing; i++)
        {
            bool signed = sim.Sign();
            if (!signed) Console.WriteLine("  （第 " + (i + 1) + " 次签署被挡）");
        }
        int afterFull = sim.Count;
        sim.OpenPanel();                       
        int afterReopen = sim.Count;
        Console.WriteLine("  已签满（计数 " + afterFull + "）→ 同回合重开面板 → 计数 " + afterReopen
            + " ⇒ " + (sim.Exhausted ? "挡住" : "又放开了"));
        CheckSeq("S1 同回合重开面板仍被挡", true, sim.Exhausted,
            before ? "BEFORE 臂：Setup 清零 ⇒ 又放开（白拿一轮）" : "AFTER：写回本回合已签 ⇒ 挡住");
        CheckSeqInt("S2 同回合重开面板计数 = 已签满", limitGrowing, afterReopen,
            before ? "BEFORE 臂：重开后计数回 0" : "AFTER：计数就是本回合已签");
        CheckSeq("S3 签满后第 N+1 次签署被挡", false,
            new PanelSim { TurnNo = 3, Limit = limitGrowing, PerTurn = !before, Count = afterReopen }.Sign(),
            before ? "BEFORE 臂：没有拦截" : "AFTER：OnSignClick 被 veto");

        
        sim.TurnNo = 4;
        sim.OpenPanel();
        Console.WriteLine("  回合推进到 T4 ⇒ 重开面板 → 计数 " + sim.Count + " ⇒ " + (sim.Exhausted ? "仍挡住" : "可签"));
        CheckSeq("S4 回合推进后配额恢复", false, sim.Exhausted,
            before ? "BEFORE 臂：本来就没记账（也『恢复』了，但不是每回合语义）" : "AFTER：SignedThisTurn 判回合变 ⇒ 归零");

        
        total++;
        int keep = OwnDecreeLimitCore.SignedThisTurn(3, 2, -1);
        bool keepOk = keep == 2;
        if (!keepOk) fails++;
        Console.WriteLine((keepOk ? "  PASS  " : "  FAIL  ")
            + "S5 读不到回合号时不清零".PadRight(34) + " = " + keep + "（期望 2）");

        
        int ownStable = OwnDecreeLimitCore.Compute(2, 0, 1, 4, 2, OwnDecreeLimitCore.TierStable, -1, 0, 1, 2,
            false, 1, false, 2, false, -2, false, -1, false, -1, false, -2, 1, out _);
        CheckSeqInt("S6 稳定档 = 3（2+1）", 3, ownStable, "人类：经济为稳定时 +1");

        int ownDanger = OwnDecreeLimitCore.Compute(2, 0, 1, 4, 2, OwnDecreeLimitCore.TierDanger, -1, 0, 1, 2,
            false, 1, false, 2, false, -2, false, -1, false, -1, false, -2, 1, out _);
        CheckSeqInt("S7 危险档 = 1（2−1，触底 1）", 1, ownDanger, "人类：经济为危险时 −1 + 下限 1");

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("═══ S8：回合号读不到时「每回合刷新」是否成立（人类 bug ③ 的复现装置）═══");

        
        
        Func<int, int, int> TurnOf = before
            ? (Func<int, int, int>)((flowTurn, saveTurn) => flowTurn)
            : ((flowTurn, saveTurn) => OwnDecreeLimitCore.ResolveTurnNo(flowTurn, saveTurn));

        
        
        
        
        
        
        var s8 = new PanelSim { TurnNo = TurnOf(-1, 1), Limit = 2, PerTurn = true };
        Console.WriteLine("  T1（流程号=-1、存档号=1）⇒ 回合号=" + s8.TurnNo);
        s8.OpenPanel(); s8.Sign(); s8.Sign();
        Console.WriteLine("    签满 2 条 ⇒ 已签 " + s8.Count);
        s8.TurnNo = TurnOf(-1, 2);                   
        s8.OpenPanel();
        Console.WriteLine("  回合推进到 T2（存档号=2、流程号仍=-1）⇒ 回合号=" + s8.TurnNo
            + " ⇒ 重开面板后已签 " + s8.Count + " ⇒ " + (s8.Exhausted ? "**仍签满（配额卡死）**" : "**配额回满**"));
        CheckSeq("S8 回合推进后配额应回满", false, s8.Exhausted,
            before ? "BEFORE 臂（CTP.17 只认流程号）：回合号恒 −1 ⇒ SignedThisTurn 不清零 ⇒ 卡死"
                   : "AFTER：存档号兜底读到 T2 ⇒ SignedThisTurn 判回合变 ⇒ 归零");
        CheckSeqInt("S9 兜底后回合号 = 存档号", before ? -1 : 2, s8.TurnNo,
            before ? "BEFORE 臂：只认流程号 ⇒ −1" : "流程号读不到 ⇒ 用 PersistenceManager.GetTurnNo() 的 2");
        CheckSeqInt("S10 两路都读不到 ⇒ −1（不许白送配额）", -1, OwnDecreeLimitCore.ResolveTurnNo(-1, -1),
            "保持既有契约：读不到 ⇒ 不清零");
        CheckSeqInt("S11 流程号优先（存档号不许盖掉它）", 5, OwnDecreeLimitCore.ResolveTurnNo(5, 2),
            "两路都在时以流程号为准（原语义一字未变）");

        Console.WriteLine("");
        Console.WriteLine("═══ 结果：" + (fails == 0 ? (total + "/" + total + " 全部通过 ✓") : (fails + " 项失败 ✗（共 " + total + " 项）")) + " ═══");
        Environment.Exit(fails == 0 ? 0 : 1);
    }
}
