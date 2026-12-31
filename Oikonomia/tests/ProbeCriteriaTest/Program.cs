

















using System;
using Oikonomia;
using Suzerain.Shared;

class Program
{
    static int fails = 0;
    static int total = 0;

    static void Ok(string name, bool cond, string detail)
    {
        total++;
        if (!cond) fails++;
        Console.WriteLine((cond ? "  PASS  " : "  FAIL  ") + name.PadRight(52) + (detail == null ? "" : detail));
    }

    static void EqS(string name, string expect, string got)
    {
        total++;
        bool ok = string.Equals(expect, got, StringComparison.Ordinal);
        if (!ok) fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(52)
            + (ok ? "= " + got : "期望「" + expect + "」实得「" + got + "」"));
    }

    static void EqB(string name, bool expect, bool got)
    {
        total++;
        bool ok = (expect == got);
        if (!ok) fails++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(52)
            + (ok ? "" : "期望 " + expect + " 实得 " + got));
    }

    



    static void WeakLiveStandIn(string detailsName)
    {
        CampaignGate.ResetForTests();
        CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
        global::StoryPackManager.currentStoryPackDetails =
            new ProbeStoryPackDetails { NameInDatabase = detailsName };
        CampaignGate.Refresh(null, CampaignMode.BaseOnly, "ProbeCriteriaTest", null, "test");
    }

    static void Main()
    {
        Console.WriteLine("═══ 诊断判据：ProbeCriteria 单元测试（真实源码）═══");
        Console.WriteLine("");

        
        
        
        Console.WriteLine("── ① 武装判据四态（Verdict）──");
        var armed = ProbeCriteria.Verdict(true, true, true, false, false);
        EqS("①-1 判据可用 + 在待办名单里 ⇒ 是", "是", ProbeCriteria.ArmText(armed));
        EqB("①-2 …且不算失败", false, ProbeCriteria.IsFailure(armed));
        EqB("①-3 …且算正常", true, ProbeCriteria.IsNormal(armed));

        var notArmed = ProbeCriteria.Verdict(true, false, false, false, false);
        EqS("①-4 判据可用 + 四张名单都没有它 ⇒ 否", "否", ProbeCriteria.ArmText(notArmed));
        EqB("①-5 …这才是真失败（✘ 只给它）", true, ProbeCriteria.IsFailure(notArmed));
        EqB("①-6 …不算正常", false, ProbeCriteria.IsNormal(notArmed));

        var done = ProbeCriteria.Verdict(true, false, true, true, false);
        EqS("①-7 已启用/已完成但不在待办里 ⇒ 已完成", "已完成", ProbeCriteria.ArmText(done));
        EqB("①-8 …从待办名单消失是正常的（不算失败）", false, ProbeCriteria.IsFailure(done));
        EqB("①-9 …算正常", true, ProbeCriteria.IsNormal(done));

        var disabled = ProbeCriteria.Verdict(true, false, true, false, true);
        EqS("①-10 被显式禁用（优先级高于 enabled）⇒ 否", "否", ProbeCriteria.ArmText(disabled));
        EqB("①-11 …算真失败", true, ProbeCriteria.IsFailure(disabled));

        var unreadable = ProbeCriteria.Verdict(false, false, false, false, false);
        EqS("①-12 判据不可用 ⇒ 读不到", "读不到", ProbeCriteria.ArmText(unreadable));
        EqB("①-13 ★ 判据不可用【不许】算失败（旧版就是这里报 False）", false, ProbeCriteria.IsFailure(unreadable));
        EqB("①-14 …也不算正常（不许当通过）", false, ProbeCriteria.IsNormal(unreadable));

        var unreadableButDone = ProbeCriteria.Verdict(false, false, false, true, false);
        EqS("①-15 判据不可用 ⇒ 仍报读不到（不被 done 冒充成已完成）", "读不到",
            ProbeCriteria.ArmText(unreadableButDone));

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ② 判据可用性（读不到 ≠ 没有）──");
        EqB("②-1 四张名单全空 ⇒ 判据不可用（不能据此说没有）", false, ProbeCriteria.ListsReadable(0, 0, 0, 0));
        EqB("②-2 待办名单有 1 条 ⇒ 可用", true, ProbeCriteria.ListsReadable(1, 0, 0, 0));
        EqB("②-3 enabled 有 1 条 ⇒ 可用", true, ProbeCriteria.ListsReadable(0, 1, 0, 0));
        EqB("②-4 done 有 1 条 ⇒ 可用", true, ProbeCriteria.ListsReadable(0, 0, 1, 0));
        EqB("②-5 disabled 有 1 条 ⇒ 可用", true, ProbeCriteria.ListsReadable(0, 0, 0, 1));
        EqB("②-6 必需名单读不到（-1）⇒ 不可用", false, ProbeCriteria.ListsReadable(-1, 5, 5, 5));
        EqB("②-7 enabled 读不到（-1）⇒ 不可用", false, ProbeCriteria.ListsReadable(5, -1, 5, 5));
        
        
        
        
        EqB("②-8 done 读不到（-1）不得抵消 enabledNotDone 的 1 ⇒ 仍可用",
            true, ProbeCriteria.ListsReadable(1, 0, -1, 0));
        EqB("②-9 disabled 读不到（-1）不得抵消 enabledNotDone 的 1 ⇒ 仍可用",
            true, ProbeCriteria.ListsReadable(1, 0, 0, -1));
        EqB("②-10 done/disabled 都读不到（-1）且前两张为 0 ⇒ 仍不可用（没有可用的条数）",
            false, ProbeCriteria.ListsReadable(0, 0, -1, -1));

        Console.WriteLine("");
        Console.WriteLine("── ②b 阳性对照行（名单口径自证）──");
        string roster0 = ProbeCriteria.RosterLine(0, 0, 0, 0, 0);
        Ok("②b-1 全 0 时明写「不可用」", roster0.IndexOf("判据=不可用", StringComparison.Ordinal) >= 0, roster0);
        string roster1 = ProbeCriteria.RosterLine(56, 9, 0, 7, 2);
        Ok("②b-2 有数字时明写「可用」并带分母", roster1.IndexOf("判据=可用", StringComparison.Ordinal) >= 0
            && roster1.IndexOf("all=56", StringComparison.Ordinal) >= 0
            && roster1.IndexOf("enabledNotDone=2", StringComparison.Ordinal) >= 0, roster1);
        Ok("②b-3 读不到时打「读不到」而不是 0", ProbeCriteria.RosterLine(-1, -1, 0, 0, 0)
            .IndexOf("all=读不到", StringComparison.Ordinal) >= 0, null);

        
        
        
        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ③ 历史回归钉：同一幕，旧判据 vs 新判据 ──");
        const string decisionName = "Turn06_Decision_RegionalInvestment_Pillar";
        
        string storyFragmentCondition = "";                       
        bool oldCriterionSaysLoaded = !string.IsNullOrEmpty(storyFragmentCondition);
        EqB("③-1 旧判据在真机上给出 False（= 那次误报本身）", false, oldCriterionSaysLoaded);
        
        bool newCriterionSaysArmed = (ProbeCriteria.Verdict(
            ProbeCriteria.ListsReadable(2, 9, 0, 7), true, true, false, false) == ProbeCriteria.ArmVerdict.Armed);
        EqB("③-2 新判据在同一幕给出「是」（功能正常能看出来）", true, newCriterionSaysArmed);
        EqB("③-3 ★ 两侧不同：旧=False 而新=是 ⇒ 这条测试就是那次误报的护栏",
            oldCriterionSaysLoaded != newCriterionSaysArmed, true);
        
        var reallyBroken = ProbeCriteria.Verdict(ProbeCriteria.ListsReadable(0, 9, 0, 7), false, false, false, false);
        EqS("③-4 真坏（名单可用且没有它）⇒ 否", "否", ProbeCriteria.ArmText(reallyBroken));
        EqB("③-5 …并且算失败（✘ 会出现）", true, ProbeCriteria.IsFailure(reallyBroken));
        
        EqB("③-6 名字是全等比对（" + decisionName + " ≠ 原版 Turn04_Decision_RegionalInvestment）",
            false, string.Equals(decisionName, "Turn04_Decision_RegionalInvestment", StringComparison.Ordinal));

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ④ 噪音抑制（RepeatGuard：真机同一条刷了 6 次）──");
        var g = new ProbeCriteria.RepeatGuard();
        int folded;
        EqB("④-1 第一次必打", true, g.Should("evaluated|4|2|0", out folded));
        EqB("④-2 第二次同 key 不打", false, g.Should("evaluated|4|2|0", out folded));
        EqB("④-3 第三次同 key 不打", false, g.Should("evaluated|4|2|0", out folded));
        EqB("④-4 两次被折叠后内部计数=2", true, g.Suppressed == 2);
        EqB("④-5 key 一变立刻打（不许吞状态变化）", true, g.Should("evaluated|4|2|1", out folded));
        EqB("④-6 变化那一行带回折叠次数 2", true, folded == 2);
        EqB("④-7 折叠说明非空", true, ProbeCriteria.FoldedSuffix(2).IndexOf("2 次", StringComparison.Ordinal) >= 0);
        EqS("④-8 folded=0 时不多打一个字", "", ProbeCriteria.FoldedSuffix(0));
        g.Reset();
        EqB("④-9 Reset 后同一个 key 重新放行", true, g.Should("evaluated|4|2|1", out folded));
        EqB("④-10 Reset 后 folded 归 0", true, folded == 0);

        
        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ④b IsEnabled 读取计划（门控条目 + GameFlowManager）──");
        EqB("④b-1 turn<=0 且 step<=0 ⇒ 不需要 GameFlowManager（纯字段读）", false,
            ProbeCriteria.NeedsGameFlow(-1, -1));
        EqB("④b-2 turn>0 但 step<=0 ⇒ 仍不需要（前哨 return true）", false,
            ProbeCriteria.NeedsGameFlow(8, -1));
        EqB("④b-3 step>0 但 turn<=0 ⇒ 仍不需要", false, ProbeCriteria.NeedsGameFlow(-1, 1));
        EqB("④b-4 turn>0 且 step>0 ⇒ 需要（真机 121 条 Royal + 我方 Our04）", true,
            ProbeCriteria.NeedsGameFlow(8, 1));
        EqB("④b-5 非门控条目永远可读（与 GameFlowManager 无关）", true,
            ProbeCriteria.PlanIsEnabledRead(-1, -1, false) == ProbeCriteria.IsEnabledPlan.Read);
        EqB("④b-6 门控 + GameFlowManager 未就绪 ⇒ 不许读（报未判定）", true,
            ProbeCriteria.PlanIsEnabledRead(8, 1, false) == ProbeCriteria.IsEnabledPlan.UnknownNeedsFlow);
        EqB("④b-7 门控 + GameFlowManager 就绪 ⇒ 照常读（不许退化成永久跳过）", true,
            ProbeCriteria.PlanIsEnabledRead(8, 1, true) == ProbeCriteria.IsEnabledPlan.Read);
        string unk = ProbeCriteria.UnknownIsEnabledText(8, 1);
        Ok("④b-8 「未判定」文案带 turn/step",
            unk.IndexOf("turn=8", StringComparison.Ordinal) >= 0
            && unk.IndexOf("step=1", StringComparison.Ordinal) >= 0, unk);
        Ok("④b-9 「未判定」文案明确写「不是 false」（防被读成『这条法令是关的』）",
            unk.IndexOf("不是 false", StringComparison.Ordinal) >= 0, unk);
        Ok("④b-10 非门控条目的 flow 列由 turn/step 推得（不再穿 il2cpp 边界）",
            ProbeCriteria.IsEnabledInFlowText(-1, -1, false).StartsWith("true", StringComparison.Ordinal),
            ProbeCriteria.IsEnabledInFlowText(-1, -1, false));
        Ok("④b-11 门控条目 + 未就绪 ⇒ flow 列写「未判定」而不是 false",
            ProbeCriteria.IsEnabledInFlowText(8, 1, false).StartsWith("未判定", StringComparison.Ordinal),
            ProbeCriteria.IsEnabledInFlowText(8, 1, false));
        EqB("④b-12 Listed 该不该调：面板有门控条目而 GameFlowManager 未就绪 ⇒ 会抛", true,
            ProbeCriteria.ListedMayThrow(1, false));
        EqB("④b-13 Listed 该不该调：GameFlowManager 就绪 ⇒ 不抛", false,
            ProbeCriteria.ListedMayThrow(1, true));
        EqB("④b-14 Listed 该不该调：面板没有门控条目 ⇒ 不抛（原版面板就是这一支）", false,
            ProbeCriteria.ListedMayThrow(0, false));

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑤ 公告（③）措辞与时机 ──");
        string pending = ProbeCriteria.PendingLoadLine(0);
        Ok("⑤-1 复位点那行【不含】ran=", pending.IndexOf("ran=", StringComparison.Ordinal) < 0, pending);
        Ok("⑤-2 复位点那行【不含】conditionA", pending.IndexOf("conditionA", StringComparison.Ordinal) < 0, null);
        Ok("⑤-3 复位点那行【不含】False", pending.IndexOf("False", StringComparison.Ordinal) < 0, null);
        Ok("⑤-4 复位点那行【不含】NotRunYet（那是内部枚举名，不该出现在给人看的行里）",
            pending.IndexOf("NotRunYet", StringComparison.Ordinal) < 0, null);
        Ok("⑤-5 复位点那行仍说明「已挂起待弹标记」（保留有用信息）",
            pending.IndexOf("挂起待弹公告标记", StringComparison.Ordinal) >= 0, null);
        Ok("⑤-6 复位点那行带 load# 定位", pending.IndexOf("load#0", StringComparison.Ordinal) >= 0, null);

        string condA = ProbeCriteria.ConditionAText(
            "load#1 ran=True panel=Injected page=Injected option=Injected ⇒ conditionA=True");
        Ok("⑤-7 判定点那行原样带 round{…}（与判据同一时刻）",
            condA.IndexOf("round{load#1 ran=True", StringComparison.Ordinal) >= 0, condA);
        Ok("⑤-8 判定点那行写明它是条件 A 的唯一依据",
            condA.IndexOf("条件 A 的唯一依据", StringComparison.Ordinal) >= 0, null);
        
        string condABad = ProbeCriteria.ConditionAText(
            "load#2 ran=True panel=Injected page=Failed option=NotRunYet ⇒ conditionA=False");
        Ok("⑤-9 真失败时判定行仍如实出现 conditionA=False",
            condABad.IndexOf("conditionA=False", StringComparison.Ordinal) >= 0, null);

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑥ 文本护栏 ──");
        string[] texts = { ProbeCriteria.ArmText(armed), ProbeCriteria.ArmText(notArmed),
                           ProbeCriteria.ArmText(done), ProbeCriteria.ArmText(unreadable) };
        bool anyBool = false;
        foreach (var s in texts)
            if (s.IndexOf("True", StringComparison.Ordinal) >= 0 || s.IndexOf("False", StringComparison.Ordinal) >= 0)
                anyBool = true;
        EqB("⑥-1 四态文本里【没有】True/False（避免再被 grep 成布尔）", false, anyBool);
        EqS("⑥-2 判据不可用行只给原因、正常行不加括号", "",
            ProbeCriteria.Explain(armed, "不该出现"));

        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑦ ① 判据行的整行文本（正常 / 真坏 / 读不到）──");
        const string stepName = "Sordland_Turn_4_Step_2(合成)";
        const string obs = "表=在表里（StoryFragmentCondition 为空；★ 4.0.0 上不代表未武装）｜StoryFragmentCondition=''";

        string lineNormal = ProbeCriteria.ProbeLine("evaluated", 4, 2, stepName,
            armed, "在 enabledNotDoneStoryFragmentsNames 里（启用且未完成）", obs, 2, 2, 0);
        Console.WriteLine("          正常 ⇒ " + lineNormal);
        Ok("⑦-1 正常时出现「已在=是」", lineNormal.IndexOf("已在=是", StringComparison.Ordinal) >= 0, null);
        Ok("⑦-2 正常时【没有】✘ / False", lineNormal.IndexOf("✘", StringComparison.Ordinal) < 0
            && lineNormal.IndexOf("False", StringComparison.Ordinal) < 0, null);
        Ok("⑦-3 正常时带首次落点", lineNormal.IndexOf("首次落点=2", StringComparison.Ordinal) >= 0, null);
        Ok("⑦-4 正常时也把 StoryFragmentCondition 作为【观察】保留（不是判据）",
            lineNormal.IndexOf("观察{", StringComparison.Ordinal) >= 0
            && lineNormal.IndexOf("StoryFragmentCondition=''", StringComparison.Ordinal) >= 0, null);

        string lineBroken = ProbeCriteria.ProbeLine("evaluated", 4, 2, stepName,
            notArmed, "四张名字表都没有它（enabledNotDone=5 enabled=9 done=1 disabled=0）", obs, 2, -1, 0);
        Console.WriteLine("          真坏 ⇒ " + lineBroken);
        Ok("⑦-5 真坏时出现「已在=否」", lineBroken.IndexOf("已在=否", StringComparison.Ordinal) >= 0, null);
        Ok("⑦-6 真坏时【不再】出现首次落点（没落点就不许写落点）",
            lineBroken.IndexOf("首次落点", StringComparison.Ordinal) < 0, null);

        string lineUnread = ProbeCriteria.ProbeLine("evaluated", 4, 2, stepName,
            unreadable, ProbeCriteria.WhyEmptyAll, obs, 2, -1, 0);
        Console.WriteLine("          读不到 ⇒ " + lineUnread);
        Ok("⑦-7 读不到时出现「已在=读不到」并附原因", lineUnread.IndexOf("已在=读不到（", StringComparison.Ordinal) >= 0
            && lineUnread.IndexOf("全是空的", StringComparison.Ordinal) >= 0, null);
        Ok("⑦-8 读不到时【没有】✘", lineUnread.IndexOf("✘", StringComparison.Ordinal) < 0, null);

        string lineFolded = ProbeCriteria.ProbeLine("evaluated", 4, 2, stepName,
            notArmed, "四张名字表都没有它", obs, 2, -1, 3);
        Ok("⑦-9 折叠次数接在行尾", lineFolded.EndsWith("（同状态另有 3 次重复已折叠）", StringComparison.Ordinal),
            lineFolded);

        
        string lineOtherStep = ProbeCriteria.ProbeLine("evaluated", 4, 1, "Sordland_Turn_4_Step_1(合成)",
            notArmed, "四张名字表都没有它", obs, 2, -1, 0);
        Console.WriteLine("          非目标步 ⇒ " + lineOtherStep);
        Ok("⑦-11 非目标步自带「只作观测、不判」", lineOtherStep.IndexOf("非目标步，本行只作观测、不判", StringComparison.Ordinal) >= 0, null);
        Ok("⑦-12 目标步（step=2）不带那句", lineBroken.IndexOf("非目标步", StringComparison.Ordinal) < 0, null);

        
        bool anyBool2 = false;
        foreach (var s in new[] { lineNormal, lineBroken, lineUnread, lineFolded })
            if (s.IndexOf("True", StringComparison.Ordinal) >= 0 || s.IndexOf("False", StringComparison.Ordinal) >= 0)
                anyBool2 = true;
        EqB("⑦-10 三种判据行里都没有 True/False", false, anyBool2);

        
        
        
        
        
        
        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑧ 克隆重试失败分类真值表（CloneRetryPolicy）──");

        
        var points = new[]
        {
            CloneRetryPolicy.FailPoint.PanelsInstanceNull,
            CloneRetryPolicy.FailPoint.OurDataMissing,
            CloneRetryPolicy.FailPoint.TemplatePanelNull,
            CloneRetryPolicy.FailPoint.CloneComponentNull,
            CloneRetryPolicy.FailPoint.Threw,
            CloneRetryPolicy.FailPoint.SetupNotShown,
            CloneRetryPolicy.FailPoint.TemplateGoNull,
            CloneRetryPolicy.FailPoint.TemplateNotComponent,
            CloneRetryPolicy.FailPoint.SetupMethodMissing,
        };
        var expectKinds = new[]
        {
            CloneRetryPolicy.FailKind.Transient,   
            CloneRetryPolicy.FailKind.Transient,   
            CloneRetryPolicy.FailKind.Transient,   
            CloneRetryPolicy.FailKind.Transient,   
            CloneRetryPolicy.FailKind.Transient,   
            CloneRetryPolicy.FailKind.Transient,   
            CloneRetryPolicy.FailKind.Permanent,   
            CloneRetryPolicy.FailKind.Permanent,   
            CloneRetryPolicy.FailKind.Permanent,   
        };
        var why = new[]
        {
            "场景还没建好", "数据还没装载（本次事故根因行）", "模板可能只是场景未就绪",
            "Instantiate 返回 null = 帧内状态未知", "抛异常 = 未知", "Setup 后仍未显示（预算只有 1 次）",
            "gameObject 为 null = 数据损坏", "模板不是 Component", "面板类型上没有 Setup",
        };

        double permanentCount = 0, transientCount = 0;
        for (int i = 0; i < points.Length; i++)
        {
            var got = CloneRetryPolicy.Classify(points[i]);
            EqS("⑧-" + (i + 1) + " " + CloneRetryPolicy.Name(points[i]) + " ⇒ " + CloneRetryPolicy.KindText(expectKinds[i])
                + "（" + why[i] + "）",
                CloneRetryPolicy.KindText(expectKinds[i]), CloneRetryPolicy.KindText(got));
            if (expectKinds[i] == CloneRetryPolicy.FailKind.Permanent) permanentCount++; else transientCount++;
        }

        
        int covered = 0;
        foreach (var v in Enum.GetValues(typeof(CloneRetryPolicy.FailPoint)))
            for (int i = 0; i < points.Length; i++) if (Equals(points[i], v)) { covered++; break; }
        EqS("⑧-10 失败点枚举全部登记（漏登记 ⇒ 红）", points.Length.ToString(), covered.ToString());
        EqS("⑧-11 永久 / 暂时 的条数", "3/6", permanentCount + "/" + transientCount);

        
        EqB("⑧-12 次数 599 ⇒ 未耗尽", false, CloneRetryPolicy.BudgetExhausted(599, 0f));
        EqB("⑧-13 次数 600 ⇒ 耗尽（= 预算上限）", true, CloneRetryPolicy.BudgetExhausted(600, 0f));
        EqB("⑧-14 秒数 29.9 ⇒ 未耗尽", false, CloneRetryPolicy.BudgetExhausted(1, 29.9f));
        
        
        
        EqB("⑧-15 秒数 30 ⇒ **不再**耗尽（A3：时长不参与判定）", false, CloneRetryPolicy.BudgetExhausted(1, 30f));
        
        EqS("⑧-16 Setup 后仍未显示 ⇒ 预算 1 次（不许逐帧跑 Setup）", "1",
            CloneRetryPolicy.BudgetAttempts(CloneRetryPolicy.FailPoint.SetupNotShown).ToString());
        EqS("⑧-17 其余点 ⇒ 默认 600 次预算", CloneRetryPolicy.RetryBudgetAttempts.ToString(),
            CloneRetryPolicy.BudgetAttempts(CloneRetryPolicy.FailPoint.OurDataMissing).ToString());

        
        EqS("⑧-18 数据未装载第 1 次 ⇒ 重试（★ P1 根因行，绝不许判永久）", "暂时（保留重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.OurDataMissing, 1, 0f)));
        EqS("⑧-19 数据未装载第 599 次 ⇒ 仍重试", "暂时（保留重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.OurDataMissing, 599, 0f)));
        EqS("⑧-20 数据未装载第 600 次 ⇒ 只停自动重试（不置死）", "暂时但已耗尽预算（只停自动重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.OurDataMissing, 600, 0f)));
        
        EqS("⑧-21 数据未装载 + 30 秒 ⇒ **仍重试**（A3：30 秒不再是预算）", "暂时（保留重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.OurDataMissing, 1, 30f)));
        EqS("⑧-22 模板取不到第 599 次 ⇒ 仍重试（模板先按暂时处理）", "暂时（保留重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.TemplatePanelNull, 599, 0f)));
        EqS("⑧-23 Panels.Instance 未就绪 ⇒ 重试", "暂时（保留重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.PanelsInstanceNull, 1, 0f)));
        EqS("⑧-24 Setup 后仍未显示第 1 次 ⇒ 就只停自动重试（预算 1）", "暂时但已耗尽预算（只停自动重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.SetupNotShown, 1, 0f)));
        EqS("⑧-25 模板 gameObject 为 null ⇒ 永久", "永久（不再重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.TemplateGoNull, 1, 0f)));
        EqS("⑧-26 无 Setup ⇒ 永久", "永久（不再重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.SetupMethodMissing, 1, 0f)));
        EqS("⑧-27 永久点的预算无意义：第 1 次就判死", "永久（不再重试）",
            CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(CloneRetryPolicy.FailPoint.TemplateNotComponent, 1, 0f)));

        
        EqB("⑧-28 第 1 次必打", true, CloneRetryPolicy.ShouldLog(1, 0, false));
        EqB("⑧-29 第 2 次同因不打（防刷屏）", false, CloneRetryPolicy.ShouldLog(2, 1, false));
        EqB("⑧-30 失败点变了 ⇒ 必打", true, CloneRetryPolicy.ShouldLog(2, 1, true));
        EqB("⑧-31 距上次差 299 ⇒ 还不到周期", false, CloneRetryPolicy.ShouldLog(300, 1, false));
        EqB("⑧-32 距上次差 300 ⇒ 心跳一条", true, CloneRetryPolicy.ShouldLog(301, 1, false));
        EqB("⑧-33 复位过（last > streak）⇒ 必打", true, CloneRetryPolicy.ShouldLog(5, 9, false));

        
        int logged = 0; int lastLogged = 0;
        for (int s = 1; s <= CloneRetryPolicy.RetryBudgetAttempts; s++)
            if (CloneRetryPolicy.ShouldLog(s, lastLogged, false)) { logged++; lastLogged = s; }
        EqS("⑧-34 600 次预算里同因日志条数（P2 要求 ≤2）", "2", logged.ToString());

        
        EqS("⑧-35 性质文案（暂时）", "暂时", CloneRetryPolicy.KindText(CloneRetryPolicy.FailKind.Transient));
        EqS("⑧-36 性质文案（永久）", "永久", CloneRetryPolicy.KindText(CloneRetryPolicy.FailKind.Permanent));
        bool anyBool3 = false;
        foreach (CloneRetryPolicy.FailPoint p in Enum.GetValues(typeof(CloneRetryPolicy.FailPoint)))
            foreach (var s in new[] { CloneRetryPolicy.Name(p),
                                      CloneRetryPolicy.ActionText(CloneRetryPolicy.Decide(p, 1, 0f)) })
                if (s.IndexOf("True", StringComparison.Ordinal) >= 0 || s.IndexOf("False", StringComparison.Ordinal) >= 0)
                    anyBool3 = true;
        EqB("⑧-37 分类/动作文案里都没有 True/False", false, anyBool3);

        
        
        
        
        
        
        
        
        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑨ A1：建按钮判据真值表（OurDecreeUiPolicy.DecideButton）──");

        const CampaignMode BaseOnly = CampaignMode.BaseOnly;
        var S1 = OurDecreeUiPolicy.DecideButton(CampaignKind.Base, GateConfidence.Live, BaseOnly, CampaignKind.Unknown);
        EqB("⑨-1 ★ S1 kind=Base + confidence=Live（真机 :1838）⇒ **允许**", true, S1.Allow);
        EqS("⑨-2 S1 的理由要能读懂（含 kind/confidence/极性）", "true",
            (S1.Reason.IndexOf("Base", StringComparison.Ordinal) >= 0
             && S1.Reason.IndexOf("Live", StringComparison.Ordinal) >= 0
             && S1.Reason.IndexOf("BaseOnly", StringComparison.Ordinal) >= 0).ToString().ToLowerInvariant());

        var S2 = OurDecreeUiPolicy.DecideButton(CampaignKind.Dlc, GateConfidence.Definite, BaseOnly, CampaignKind.Dlc);
        EqB("⑨-3 ★ S2 kind=Dlc（确定是里齐亚）⇒ **不建**（fail-closed 未放宽）", false, S2.Allow);
        EqB("⑨-4 S2 的拒绝理由是「极性不符」", true, S2.Verdict == OurDecreeUiPolicy.ButtonVerdict.DenyWrongPolarity);

        var S3 = OurDecreeUiPolicy.DecideButton(CampaignKind.Unknown, GateConfidence.None, BaseOnly, CampaignKind.Unknown);
        EqB("⑨-5 ★ S3 kind=Unknown ⇒ **不建**（拿不准就不显示）", false, S3.Allow);
        EqB("⑨-6 S3 的理由分类必须是「还没确定」，不是「别人的档」",
            true, S3.Verdict == OurDecreeUiPolicy.ButtonVerdict.DenyUnknownPack);
        EqB("⑨-7 S3 的文案含「还没确定」", true, S3.Reason.IndexOf("还没确定", StringComparison.Ordinal) >= 0);
        EqB("⑨-8 S3 的文案明确否认「别人的档」（★ 本病就是这两件事被混成一个 false）",
            true, S3.Reason.IndexOf("这不是", StringComparison.Ordinal) >= 0
               && S3.Reason.IndexOf("还没确定", StringComparison.Ordinal) >= 0);

        var other = OurDecreeUiPolicy.DecideButton(CampaignKind.Other, GateConfidence.Definite, BaseOnly, CampaignKind.Other);
        EqB("⑨-9 kind=Other（中立视角 / 未发布）⇒ **不建**", false, other.Allow);
        EqB("⑨-10 Other 的理由分类 = 确定是别人的档",
            true, other.Verdict == OurDecreeUiPolicy.ButtonVerdict.DenyOtherPack);

        
        var stale = OurDecreeUiPolicy.DecideButton(CampaignKind.Base, GateConfidence.Live, BaseOnly, CampaignKind.Dlc);
        EqB("⑨-11 确定过 Dlc，本次弱源只说 Base 且只有 Live ⇒ **不建**（弱源可能滞后）", false, stale.Allow);
        EqB("⑨-12 上一条的拒绝理由 = 弱源滞后防护",
            true, stale.Verdict == OurDecreeUiPolicy.ButtonVerdict.DenyPriorOpposite);
        var flipped = OurDecreeUiPolicy.DecideButton(CampaignKind.Base, GateConfidence.Definite, BaseOnly, CampaignKind.Dlc);
        EqB("⑨-13 但**真确定**是 Base（Definite）⇒ 允许（确定值可以翻过来，滞后防护不应把真值挡掉）",
            true, flipped.Allow);
        var staleSame = OurDecreeUiPolicy.DecideButton(CampaignKind.Base, GateConfidence.Live, BaseOnly, CampaignKind.Base);
        EqB("⑨-14 确定过 Base，本次弱源也说 Base + Live ⇒ 允许（没有「相反」，不该拦）", true, staleSame.Allow);

        
        EqB("⑨-15 ObserveConfirmed：Definite ⇒ 记住", true,
            OurDecreeUiPolicy.ObserveConfirmed(CampaignKind.Base, GateConfidence.Definite, CampaignKind.Unknown) == CampaignKind.Base);
        EqB("⑨-16 ObserveConfirmed：Live **不覆盖**已知的确定值", true,
            OurDecreeUiPolicy.ObserveConfirmed(CampaignKind.Base, GateConfidence.Live, CampaignKind.Dlc) == CampaignKind.Dlc);
        EqB("⑨-17 ObserveConfirmed：Definite 但分类不出来（Unknown）⇒ 不记（记了会误伤）", true,
            OurDecreeUiPolicy.ObserveConfirmed(CampaignKind.Unknown, GateConfidence.Definite, CampaignKind.Base) == CampaignKind.Base);

        
        
        
        
        
        CampaignGate.ResetForTests();
        CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
        
        global::StoryPackManager.currentStoryPackDetails = new ProbeStoryPackDetails { NameInDatabase = "StoryPackDetails_Main" };
        CampaignGate.Refresh(null, BaseOnly, "ProbeCriteriaTest", null, "test");   
        EqB("⑨-18 同一状态下 `CampaignGate.Confirmed` = False（弱源只有 Live）", false, CampaignGate.Confirmed);
        EqB("⑨-19 同一状态下**旧判据** `UiAllowed(BaseOnly)` = False（★ 这就是真机 :1838 的病）",
            false, CampaignGate.UiAllowed(BaseOnly));
        EqB("⑨-19b 同一状态下 `Kind` = Base（所以「不是索德兰本体档」这句话本身是假的）",
            true, CampaignGate.Kind == CampaignKind.Base);
        var live = OurDecreeUiPolicy.DecideButton(CampaignGate.Kind, CampaignGate.Confidence, BaseOnly, CampaignKind.Unknown);
        EqB("⑨-20 同一状态（kind=" + CampaignGate.Kind + "）下**新判据** = True（按钮该建）", true, live.Allow);

        
        
        
        
        int polarMis = 0, polarSetupMis = 0;
        foreach (var kk in new[] { CampaignKind.Base, CampaignKind.Dlc })
        {
            string pack = kk == CampaignKind.Base ? "StoryPackDetails_Main" : "StoryPackDetails_Rizia";
            foreach (var md in new[] { CampaignMode.BaseOnly, CampaignMode.DlcOnly, CampaignMode.Both })
            {
                CampaignGate.ResetForTests();
                CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
                CampaignGate.RefreshFromStoryPack(pack, md, "ProbeCriteriaTest", null, "test");
                if (CampaignGate.Kind != kk) { polarSetupMis++; continue; }   
                if (OurDecreeUiPolicy.WrongPolarity(kk, md) != CampaignGate.BlockedFor(md)) polarMis++;
            }
        }
        EqS("⑨-21 极性等价式的前置条件：闸门真的被推到 Base/Dlc（0 处不符）", "0", polarSetupMis.ToString());
        EqS("⑨-22 极性函数与共享层 `BlockedFor` 等价（6 组，0 处不符）", "0", polarMis.ToString());

        
        
        
        
        var stateNames = new string[0];
        var oldAllow = new bool[0];
        var newAllow = new bool[0];
        var stNames = new System.Collections.Generic.List<string>();
        var stOld = new System.Collections.Generic.List<bool>();
        var stNew = new System.Collections.Generic.List<bool>();
        {
            
            Action<string, bool> record = (label, unused) =>
            {
                bool o = CampaignGate.UiAllowed(BaseOnly);
                var dn = OurDecreeUiPolicy.DecideButton(CampaignGate.Kind, CampaignGate.Confidence, BaseOnly, CampaignKind.Unknown);
                stNames.Add(label + "[" + CampaignGate.Describe() + "]");
                stOld.Add(o);
                stNew.Add(dn.Allow);
            };
            CampaignGate.ResetForTests();
            CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
            record("Unknown/None", false);

            WeakLiveStandIn("StoryPackDetails_Main");
            record("Base/Live", false);

            CampaignGate.ResetForTests();
            CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
            CampaignGate.ConfirmFromStoryPack("StoryPack_Main", BaseOnly, "ProbeCriteriaTest", null, "test");
            record("Base/Definite", false);

            CampaignGate.ResetForTests();
            CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
            CampaignGate.ConfirmFromStoryPack("StoryPack_Rizia", BaseOnly, "ProbeCriteriaTest", null, "test");
            record("Dlc/Definite", false);

            CampaignGate.ResetForTests();
            CampaignGate.BeginLoad("ProbeCriteriaTest", null, "test");
            CampaignGate.ConfirmFromStoryPack("StoryPack_Stories_NeutralLens", BaseOnly, "ProbeCriteriaTest", null, "test");
            record("Other/Definite", false);

            WeakLiveStandIn("StoryPackDetails_Rizia");
            record("Dlc/Live", false);
        }
        int oldNotNew = 0, newNotOld = 0;
        for (int i = 0; i < stNames.Count; i++)
        {
            if (stOld[i] && !stNew[i]) { oldNotNew++; Console.WriteLine("    !! 旧放行、新拒绝：" + stNames[i]); }
            if (!stOld[i] && stNew[i]) { newNotOld++; Console.WriteLine("    -- 旧拒绝、新放行：" + stNames[i]); }
        }
        EqS("⑨-23 ★ 新判据 ⊇ 旧判据：旧放行而新拒绝的格数（必须 0）", "0", oldNotNew.ToString());
        EqS("⑨-24 旧拒绝而新放行的格数（= A1 的修复面，唯一可能存在的是 Base/Live）", "1", newNotOld.ToString());

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑩ A2：面板打开路线（DecideRoute）──");

        var routeGame = OurDecreeUiPolicy.DecideRoute(true, null);
        EqB("⑩-1 游戏入口可用 ⇒ 走 GameEntry", true, routeGame.Route == OurDecreeUiPolicy.OpenRoute.GameEntry);
        EqB("⑩-2 走 GameEntry 时不该有降级原因", true, routeGame.DegradedReason == null);
        EqB("⑩-3 走 GameEntry 的文案点名 ShowOneTimeDecreesPanel",
            true, routeGame.Text.IndexOf("ShowOneTimeDecreesPanel", StringComparison.Ordinal) >= 0);

        var routeClone = OurDecreeUiPolicy.DecideRoute(false, "宿主上没有 ShowOneTimeDecreesPanel(String)");
        EqB("⑩-4 游戏入口不可用 ⇒ 降级到 CloneFallback",
            true, routeClone.Route == OurDecreeUiPolicy.OpenRoute.CloneFallback);
        EqB("⑩-5 降级原因非空（不许静默降级）", true, !string.IsNullOrEmpty(routeClone.DegradedReason));
        EqB("⑩-6 降级文案含「降级原因」四个字（可 grep）",
            true, routeClone.Text.IndexOf("降级原因", StringComparison.Ordinal) >= 0);
        EqB("⑩-7 降级文案把原始原因带出来",
            true, routeClone.Text.IndexOf("ShowOneTimeDecreesPanel(String)", StringComparison.Ordinal) >= 0);

        var routeNoWhy = OurDecreeUiPolicy.DecideRoute(false, null);
        EqB("⑩-8 原因是空串时也不许静默（给占位文案）", true, !string.IsNullOrEmpty(routeNoWhy.DegradedReason));

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑪ S6：Decrees.Listed 诊断文案 ──");

        var clean = new OurDecreeUiPolicy.PoisonScan { Total = 304, NullProps = 0, FirstBadName = null };
        var dirty = new OurDecreeUiPolicy.PoisonScan { Total = 304, NullProps = 2, FirstBadName = "Decree_TP_Broken07" };
        var blind = new OurDecreeUiPolicy.PoisonScan { Total = -1, NullProps = 0, FirstBadName = null };

        EqB("⑪-1 干净时 DescribePoisonScan 返回空串（无异常不刷屏）", true,
            string.IsNullOrEmpty(OurDecreeUiPolicy.DescribePoisonScan(clean)));
        EqB("⑪-2 读不到 DecreesData ⇒ 明确说是仪器问题", true,
            OurDecreeUiPolicy.DescribePoisonScan(blind).IndexOf("仪器问题", StringComparison.Ordinal) >= 0);
        EqB("⑪-3 有毒条目 ⇒ 文案含条数与首条名", true,
            OurDecreeUiPolicy.DescribePoisonScan(dirty).IndexOf("2 / 304", StringComparison.Ordinal) >= 0
            && OurDecreeUiPolicy.DescribePoisonScan(dirty).IndexOf("Decree_TP_Broken07", StringComparison.Ordinal) >= 0);
        EqB("⑪-4 有毒条目 ⇒ 点出它会毒死 Decrees.Listed", true,
            OurDecreeUiPolicy.DescribePoisonScan(dirty).IndexOf("Listed", StringComparison.Ordinal) >= 0);

        string fail1 = OurDecreeUiPolicy.DiagnoseListedFailure("NullReferenceException", "Object reference not set", dirty);
        string fail2 = OurDecreeUiPolicy.DiagnoseListedFailure("NullReferenceException", "Object reference not set", clean);
        string fail3 = OurDecreeUiPolicy.DiagnoseListedFailure(null, null, blind);
        EqB("⑪-5 抛异常的诊断文案恒非空（S6：不许静默）", true,
            !string.IsNullOrEmpty(fail1) && !string.IsNullOrEmpty(fail2) && !string.IsNullOrEmpty(fail3));
        EqB("⑪-6 命中已知病灶 ⇒ 文案点名「毒死」+ 条数", true,
            fail1.IndexOf("毒死", StringComparison.Ordinal) >= 0 && fail1.IndexOf("2 / 304", StringComparison.Ordinal) >= 0);
        EqB("⑪-7 已排除病灶 ⇒ 文案明说「已排除已知病灶」（不许含糊）", true,
            fail2.IndexOf("已排除已知病灶", StringComparison.Ordinal) >= 0);
        EqB("⑪-8 无类型/无消息时也有落点", true, fail3.IndexOf("<无类型>", StringComparison.Ordinal) >= 0);

        string emptyOk = OurDecreeUiPolicy.DiagnoseEmptyRows(0, clean, "Panel_OikonomiaDecrees", "Panel_OikonomiaDecrees");
        string emptyBad = OurDecreeUiPolicy.DiagnoseEmptyRows(0, clean, "Panel_PresidentialDecrees", "Panel_OikonomiaDecrees");
        EqB("⑪-9 0 行 + 绑对了 ⇒ 文案说明「已绑到我们的面板数据」", true,
            emptyOk.IndexOf("已绑到", StringComparison.Ordinal) >= 0);
        EqB("⑪-10 0 行 + 绑错了 ⇒ 文案必须点出「没绑到」（这是另一类病）", true,
            emptyBad.IndexOf("没绑到", StringComparison.Ordinal) >= 0);
        EqB("⑪-11 0 行文案要给出唯一的两种可能（Listed 返回空 / 它抛了）", true,
            emptyOk.IndexOf("Decrees.Listed", StringComparison.Ordinal) >= 0);

        
        
        
        Console.WriteLine("");
        Console.WriteLine("── ⑫ A3：时长不参与判定（ElapsedIsLogOnly）──");

        int elapsedMis = 0;
        foreach (CloneRetryPolicy.FailPoint p in Enum.GetValues(typeof(CloneRetryPolicy.FailPoint)))
            for (int s = 1; s <= CloneRetryPolicy.RetryBudgetAttempts; s += 199)
                if (!CloneRetryPolicy.ElapsedIsLogOnly(s, p)) elapsedMis++;
        EqS("⑫-1 全失败点 × 全 streak：任意时长给出**同一个**动作（0 处不符）", "0", elapsedMis.ToString());
        EqS("⑫-2 600 次 —— 只有次数能花掉预算", "true",
            CloneRetryPolicy.BudgetExhausted(CloneRetryPolicy.RetryBudgetAttempts, 0f).ToString().ToLowerInvariant());

        Console.WriteLine("");
        Console.WriteLine("═══ 结果：" + (fails == 0 ? (total + "/" + total + " 全部通过 ✓") : (fails + " 项失败 ✗（共 " + total + " 项）")) + " ═══");
        Environment.Exit(fails == 0 ? 0 : 1);
    }
}















public class ProbeStoryPackDetails
{
    public string NameInDatabase { get; set; }
}



public static class StoryPackManager
{
    public static object currentStoryPackDetails { get; set; }
    public static object CurrentStoryPackDetails { get { return currentStoryPackDetails; } }
}
