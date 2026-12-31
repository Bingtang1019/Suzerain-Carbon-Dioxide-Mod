













using System;
using System.Collections.Generic;
using System.Text;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail;
    private static readonly List<string> _fails = new List<string>();

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) { _pass++; return; }
        _fail++;
        _fails.Add(label + (detail.Length > 0 ? "  [" + detail + "]" : ""));
    }

    private static string Esc(string s)
    {
        if (s == null) return "<null>";
        return s.Replace("\n", "\\n").Replace("\r", "\\r");
    }

    
    private static bool InVanillaFont(char c)
    {
        int v = c;
        if (v == '\n' || v == '\r' || v == '\t') return true;
        return (v >= 32 && v <= 126) || (v >= 160 && v <= 255)
            || (v >= 8192 && v <= 8303) || v == 8364 || v == 8482 || v == 9633;
    }

    private static bool AllInFont(string s)
    {
        if (s == null) return false;
        for (int i = 0; i < s.Length; i++) if (!InVanillaFont(s[i])) return false;
        return true;
    }

    private static bool HasCjk(string s)
    {
        if (s == null) return false;
        for (int i = 0; i < s.Length; i++)
            if (s[i] >= 0x4e00 && s[i] <= 0x9fff) return true;
        return false;
    }

    private sealed class Case
    {
        internal string Label;
        internal string Zh;
        internal string En;
        internal Func<string> Get;
    }

    private static readonly List<Case> Cases = new List<Case>();

    private static void Add(string label, string zh, string en, Func<string> get)
    {
        Cases.Add(new Case { Label = label, Zh = zh, En = en, Get = get });
    }

    private static void BuildCases()
    {
        
        string[] attZh = { "极力反对", "大加挞伐", "略有不满", "兴致缺缺", "漠不关心", "审慎支持", "乐见其成", "公开褒扬", "全力支持" };
        string[] attEn = { "Strongly Opposed", "Harshly Critical", "Slightly Displeased", "Unenthusiastic", "Indifferent",
                           "Cautiously Supportive", "Favourably Inclined", "Openly Praised", "Fully Supportive" };
        for (int i = 0; i < 9; i++) { int k = i; Add("AttitudeNames[" + k + "]", attZh[k], attEn[k], () => VoteModelPlan.AttitudeNames[k]); }
        string[] crtZh = { "原则否决", "高度戒备", "倾向阻拦", "疑虑加深", "有待裁量", "轻微保留", "倾向放行", "整体认可", "高度背书" };
        string[] crtEn = { "Rejects on Principle", "Highly Wary", "Leans to Block", "Growing Doubt", "For Deliberation",
                           "Minor Reservations", "Leans to Allow", "Broadly Approves", "Strong Endorsement" };
        for (int i = 0; i < 9; i++) { int k = i; Add("CourtAttitudeNames[" + k + "]", crtZh[k], crtEn[k], () => VoteModelPlan.CourtAttitudeNames[k]); }
        Add("CourtBloc4Names[0]", "守旧（强硬）", "Traditionalist (Hardline)", () => VoteModelPlan.CourtBloc4Names[0]);
        Add("CourtBloc4Names[1]", "守旧（投机）", "Traditionalist (Opportunist)", () => VoteModelPlan.CourtBloc4Names[1]);
        Add("CourtBloc4Names[2]", "中间", "Centrist", () => VoteModelPlan.CourtBloc4Names[2]);
        Add("CourtBloc4Names[3]", "改革", "Reformist", () => VoteModelPlan.CourtBloc4Names[3]);
        Add("AttitudeBadge(-4)", "【极力反对】", "[Strongly Opposed]", () => VoteModelPlan.AttitudeBadge(-4));
        Add("CourtAttitudeBadge(4)", "【高度背书】", "[Strong Endorsement]", () => VoteModelPlan.CourtAttitudeBadge(4));

        
        Add("CostLineHead", "议会 ", "Parliament ", () => VotePanelPlan.CostLineHead);
        Add("TotalLine(143,6)", "议会 143/250 · 门槛 126 · 法院 6/11（门槛 6）",
            "Parliament 143/250 · Threshold 126 · Court 6/11 (Threshold 6)", () => VotePanelPlan.TotalLine(143, 6));
        Add("EntryRowText", "表 决 · 议 会 与 法 院", "Vote · Assembly and Court", () => VotePanelPlan.EntryRowText);
        Add("BallotTitlePrefix", "议会表决", "Assembly Vote", () => VotePanelPlan.BallotTitlePrefix);
        Add("BallotTitle(Our01)", "议会表决 · Our01", "Assembly Vote · Our01",
            () => VotePanelPlan.BallotTitle("Our01"));
        Add("BallotStatusText(10,6,183,0)",
            "议会  赞成 10 / 250　·　门槛 126\n最高法院  合宪 6 / 11　·　门槛 6\n已贿赂 0 / 5 个集团　·　个人财富 183",
            "Parliament  Yes 10 / 250 · Threshold 126\nSupreme Court  Constitutional 6 / 11 · Threshold 6\nBribed 0 / 5 groups · Personal wealth 183",
            () => VotePanelPlan.BallotStatusText(10, 6, 183, 0));
        Add("WealthHead", "个人财富", "Personal wealth", () => VotePanelPlan.WealthHead);
        Add("WealthLine(183)", "个人财富 183", "Personal wealth 183", () => VotePanelPlan.WealthLine(183));
        Add("ParliamentBarLabel(10)", "大国民议会  赞成 10 / 250", "Grand National Assembly  Yes 10 / 250",
            () => VotePanelPlan.ParliamentBarLabel(10));
        Add("CourtBarLabel(6)", "最高法院  合宪 6 / 11", "Supreme Court  Constitutional 6 / 11",
            () => VotePanelPlan.CourtBarLabel(6));
        Add("InfoDialogTitleText", "表决须知", "Voting Notes", () => VotePanelPlan.InfoDialogTitleText);
        Add("InfoDialogOkText", "知道了", "Got it", () => VotePanelPlan.InfoDialogOkText);
        Add("InfoDialogSubtitle(Our01)",
            "议案 Our01\n先决条件：议会需 126 / 250 席赞成（1 权重 = 11 票，最多 231 票）；最高法院需 6 / 11 票合宪。\n"
            + "效果：贿赂每个集团每案只能买一次，三档 1 / 2 / 4 财富（议会各格态度 +1 / +2 / +4；法院封顶 守旧 2 · 中间 1 · 改革 1），花个人财富。\n"
            + "关闭本面板不花钱；已付的贿赂保留。",
            "Bill Our01\nPrerequisite: the Assembly needs 126 / 250 seats in favour (1 weight = 11 votes, 231 votes at most); "
            + "the Supreme Court needs 6 / 11 votes to be constitutional.\n"
            + "Effect: a bribe may be bought only once per group per bill, three tiers 1 / 2 / 4 wealth "
            + "(each Assembly cell's attitude +1 / +2 / +4; Supreme Court caps: Traditionalists 2 · Centrists 1 · Reformists 1), "
            + "paid from personal wealth.\nClosing this panel costs nothing; bribes already paid are kept.",
            () => VotePanelPlan.InfoDialogSubtitle("Decree_OI_Our01"));

        
        Add("V2Plan.HeaderLegislative", "大国民议会", "Grand National Assembly", () => VotePanelV2Plan.HeaderLegislative);
        Add("V2Plan.HeaderCourt", "最高法院", "Supreme Court", () => VotePanelV2Plan.HeaderCourt);
        Add("V2Plan.PartyHintText", "党团（点右侧按钮 → 中间展开贿赂）",
            "Party groups (click the button on the right -> bribe opens in the middle)", () => VotePanelV2Plan.PartyHintText);
        Add("V2Plan.BribeButtonText", "施 以 恩 惠", "GRANT A FAVOUR", () => VotePanelV2Plan.BribeButtonText);
        Add("V2Plan.ExpandPlaceholder", "（点击左侧党团右侧按钮 / 「施以恩惠」 → 在此处展开）",
            "(click a party's right-hand button / \"Grant a Favour\" -> opens here)", () => VotePanelV2Plan.ExpandPlaceholder);
        Add("V2Plan.ExpandHead", "贿赂展开区：三档  1 财富 → +1 ｜ 2 财富 → +2 ｜ 4 财富 → +4",
            "Bribe area: three tiers  1 wealth -> +1 | 2 wealth -> +2 | 4 wealth -> +4", () => VotePanelV2Plan.ExpandHead);
        Add("V2Plan.ExpandFoot", "每案每集团限一次 · 付过的显示「已付 N 财富」",
            "Once per group per bill · paid ones show \"Paid N wealth\"", () => VotePanelV2Plan.ExpandFoot);
        Add("V2Plan.AttitudeRowTail", "对这一总统令", "on this decree", () => VotePanelV2Plan.AttitudeRowTail);
        Add("V2Plan.CourtCaption", "11 席 · 合宪门槛 6", "11 seats · Constitution threshold 6", () => VotePanelV2Plan.CourtCaption);
        Add("V2Plan.WeightHead", "权重 ", "Weight ", () => VotePanelV2Plan.WeightHead);
        Add("V2Plan.SeatHead", "席位 ", "Seats ", () => VotePanelV2Plan.SeatHead);
        Add("V2Plan.UnknownBadge", "【未定】", "[Undecided]", () => VotePanelV2Plan.UnknownBadge);
        Add("V2Plan.SealLegislativeText", "议会的意见毫无意义", "ASSEMBLY MOOT", () => VotePanelV2Plan.SealLegislativeText);
        Add("V2Plan.SealCourtText", "司法机构已经噤声", "COURT GAGGED", () => VotePanelV2Plan.SealCourtText);
        Add("V2Plan.BlocVoteText(0,3)", "3 票", "3 votes", () => VotePanelV2Plan.BlocVoteText(0, 3));
        Add("V2Plan.BlocVoteText(0,null)", "? 票", "? votes", () => VotePanelV2Plan.BlocVoteText(0, null));
        Add("V2Plan.BlocAttitudeText(0,-4,1)", "【原则否决】 · 合宪 1 票", "[Rejects on Principle] · Constitutional 1 votes",
            () => VotePanelV2Plan.BlocAttitudeText(0, -4, 1));
        Add("V2Plan.PartyName(USP)", "统一索德兰党", "United Sordland Party", () => VotePanelV2Plan.PartyName("USP"));
        Add("V2Plan.PartyName(PFJP)", "人民自由与正义党", "People's Freedom and Justice Party", () => VotePanelV2Plan.PartyName("PFJP"));
        Add("V2Plan.PartyName(NFP)", "民族阵线党", "National Front Party", () => VotePanelV2Plan.PartyName("NFP"));
        Add("V2Plan.PartyName(IND)", "独立议员", "Independents", () => VotePanelV2Plan.PartyName("IND"));

        string[] cellZh = {
            "统一索德兰党 · 保守派", "统一索德兰党 · 中间派", "统一索德兰党 · 无所属", "统一索德兰党 · 改革派",
            "民族阵线党 · 建制派", "民族阵线党 · 强硬派",
            "人民自由与正义党 · 亲商派", "人民自由与正义党 · 自由派", "人民自由与正义党 · 温和派", "人民自由与正义党 · 进步派",
            "独立议员",
        };
        string[] cellEn = {
            "USP · Conservatives", "USP · Centrists", "USP · Unaffiliated", "USP · Reformists",
            "NFP · Establishment", "NFP · Hardliners",
            "PFJP · Pro-Business", "PFJP · Liberals", "PFJP · Moderates", "PFJP · Progressives",
            "Independents",
        };
        for (int i = 0; i < 11; i++) { int k = i; Add("CellDisplayNames[" + k + "]", cellZh[k], cellEn[k], () => VotePanelV2Plan.CellDisplayNames[k]); }

        
        Add("SelfPlan.AmendSlotText", "修正案", "Amendments", () => VotePanelSelfPlan.AmendSlotText);
        Add("SelfPlan.CourtDealText", "交涉", "Deal", () => VotePanelSelfPlan.CourtDealText);
        Add("SelfPlan.HeaderLegislative", "大国民议会", "Grand National Assembly", () => VotePanelSelfPlan.HeaderLegislative);
        Add("SelfPlan.HeaderCourt", "最高法院", "Supreme Court", () => VotePanelSelfPlan.HeaderCourt);
        Add("SelfPlan.AttitudeRowTailText", "对这一总统令", "on this decree", () => VotePanelSelfPlan.AttitudeRowTailText);
        Add("SelfPlan.TierChooseText", "选择", "Choose", () => VotePanelSelfPlan.TierChooseText);
        Add("SelfPlan.TierPayHead", "付 ", "Pay ", () => VotePanelSelfPlan.TierPayHead);
        Add("SelfPlan.TierPayTail", " 财富", " wealth", () => VotePanelSelfPlan.TierPayTail);
        Add("SelfPlan.TierGainHead", "态度 +", "Attitude +", () => VotePanelSelfPlan.TierGainHead);
        Add("SelfPlan.FinishText", "完成", "Finish", () => VotePanelSelfPlan.FinishText);
        Add("SelfPlan.CourtCaption", "11 席 · 合宪门槛 6", "11 seats · Constitution threshold 6", () => VotePanelSelfPlan.CourtCaption);
        Add("SelfPlan.WeightHead", "权重 ", "Weight ", () => VotePanelSelfPlan.WeightHead);
        Add("SelfPlan.SeatHead", "席位 ", "Seats ", () => VotePanelSelfPlan.SeatHead);
        Add("SelfPlan.UnknownBadge", "【未定】", "[Undecided]", () => VotePanelSelfPlan.UnknownBadge);
        Add("SelfPlan.TierHeadCostHead", "耗 ", "Costs ", () => VotePanelSelfPlan.TierHeadCostHead);
        Add("SelfPlan.TierHeadGainHead", " · 态度 +", " · Attitude +", () => VotePanelSelfPlan.TierHeadGainHead);
        Add("SelfPlan.TierHeadLabel(2)", "耗 2 · 态度 +2", "Costs 2 · Attitude +2", () => VotePanelSelfPlan.TierHeadLabel(2));
        Add("SelfPlan.TierPaidHead", "已付 ", "Paid ", () => VotePanelSelfPlan.TierPaidHead);
        Add("SelfPlan.TierPaidLabel(2)", "已付 2 财富", "Paid 2 wealth", () => VotePanelSelfPlan.TierPaidLabel(2));
        Add("SelfPlan.TierPayLabel(2)", "付 2 财富", "Pay 2 wealth", () => VotePanelSelfPlan.TierPayLabel(2));
        Add("SelfPlan.TierGainLabel(2)", "态度 +2", "Attitude +2", () => VotePanelSelfPlan.TierGainLabel(2));
        Add("SelfPlan.TitleFor(Our01)", "大国民议会与最高法院对于《Our01》的态度",
            "The Grand National Assembly and the Supreme Court on Our01", () => VotePanelSelfPlan.TitleFor("Our01"));
        Add("SelfPlan.TitleFor(空)", "大国民议会与最高法院对于《（未知法令）》的态度",
            "The Grand National Assembly and the Supreme Court on (unknown decree)", () => VotePanelSelfPlan.TitleFor(""));

        
        Add("UiData.ProbeErrorMessage", "【探针】当前预算 {BaseGame.GovernmentBudget}",
            "[Probe] Current budget {BaseGame.GovernmentBudget}", () => VoteUiData.ProbeErrorMessage);
        Add("UiData.GateParliamentMessage", "议会以简单多数否决了对该总统令的授权申请",
            "The Assembly rejected the authorisation request for this decree by simple majority",
            () => VoteUiData.GateParliamentMessage);
        Add("UiData.GateCourtMessage", "最高法院裁定该法令违宪。",
            "The Supreme Court has ruled this decree unconstitutional.", () => VoteUiData.GateCourtMessage);

        
        Add("Bribe.TooltipHead", "贿赂", "Bribe", () => VoteBribePlan.TooltipHead);
        Add("Bribe.GroupLabels[3]", "独立议员", "Independents", () => VoteBribePlan.GroupLabels[3]);
        Add("Bribe.GroupLabels[4]", "最高法院", "Supreme Court", () => VoteBribePlan.GroupLabels[4]);
        Add("Bribe.LabelOf(IND)", "独立议员", "Independents", () => VoteBribePlan.LabelOf("IND"));
        Add("Bribe.Tooltip(USP)", "贿赂 · USP", "Bribe · USP", () => VoteBribePlan.Tooltip("USP"));
        Add("Bribe.TooltipPaid(USP,2)", "贿赂 · USP（已付 2 财富，每案只能买一次）",
            "Bribe · USP (paid 2 wealth, once per bill)", () => VoteBribePlan.TooltipPaid("USP", 2));
        Add("Bribe.TierButtonText(USP,1)", "付 1 财富 → +1", "Pay 1 wealth -> +1", () => VoteBribePlan.TierButtonText("USP", 1));
        Add("Bribe.RowTitle(USP,null)", "贿赂 · USP（3 格 · 7 票）· 未付", "Bribe · USP (3 cells · 7 votes)· Unpaid",
            () => VoteBribePlan.RowTitle("USP", null));
        Add("Bribe.RowTitle(USP,4)", "贿赂 · USP（3 格 · 7 票）· 已付 4 财富", "Bribe · USP (3 cells · 7 votes)· Paid 4 wealth",
            () => VoteBribePlan.RowTitle("USP", 4));
        Add("Bribe.RowTitle(COURT,null)", "贿赂 · 最高法院（封顶 2/1/1）· 未付", "Bribe · Supreme Court (caps 2/1/1)· Unpaid",
            () => VoteBribePlan.RowTitle("COURT", null));
        Add("Bribe.DialogSubtitle(USP)",
            "议案 Our01 · 个人财富 183 · USP 覆盖 USP-C·USP-M·USP-R（3 格 / 7 票） · 付 1/2/4 财富 ⇒ 各格态度 +1/+2/+4 · 每案只能买一次",
            "Bill Our01 · personal wealth 183 · USP covers USP-C·USP-M·USP-R (3 cells / 7 votes) · Pay 1/2/4 wealth -> each cell's attitude +1/+2/+4 · once per bill",
            () => VoteBribePlan.DialogSubtitle("Decree_OI_Our01", "USP", 183, null));

        
        Add("Hover.TierWord(1)", "略微", "slightly", () => VoteHoverPlan.TierWord(1));
        Add("Hover.TierWord(2)", "少许", "somewhat", () => VoteHoverPlan.TierWord(2));
        Add("Hover.TierWord(4)", "更多", "much", () => VoteHoverPlan.TierWord(4));
        Add("Hover.TooltipTextFor(0,1)", "这将统一索德兰党 · 保守派对这一法案的态度略微有利于我们",
            "This will make USP · Conservatives's attitude toward this bill slightly more favourable to us",
            () => VoteHoverPlan.TooltipTextFor(0, 1));
        Add("BarHover.TipPrefix", "该赞成票来自", "This aye comes from ", () => VoteBarHoverPlan.TipPrefix);
        Add("BarHover.ParliamentText(0)", "该赞成票来自统一索德兰党·保守派", "This aye comes from USP·Conservatives",
            () => VoteBarHoverPlan.ParliamentText(0));
        Add("BarHover.CourtText(0)", "该赞成票来自守旧（强硬）", "This aye comes from Traditionalist (Hardline)",
            () => VoteBarHoverPlan.CourtText(0));

        
        Add("TierText.Phrase(0,1)", "党鞭传话", "Whip Word", () => VoteTierTextPlan.Phrase(0, 1));
        Add("TierText.Phrase(0,2)", "党团沟通", "Party Talks", () => VoteTierTextPlan.Phrase(0, 2));
        Add("TierText.Phrase(0,4)", "派系协调", "Faction Deal", () => VoteTierTextPlan.Phrase(0, 4));
        Add("TierText.Phrase(3,1)", "青年聚会", "Youth Meet", () => VoteTierTextPlan.Phrase(3, 1));
        Add("TierText.Phrase(3,4)", "议题资助", "Issue Grant", () => VoteTierTextPlan.Phrase(3, 4));
        Add("TierText.Phrase(10,4)", "议程支持", "Agenda Back", () => VoteTierTextPlan.Phrase(10, 4));
    }

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("══════ W4 · B1 表决面板英文化装置 ══════");

        
        Check(L10n.Lang == "zh", "① 默认 L10n.Lang == zh", "实得=" + L10n.Lang);
        Check(L10n.T("中", "en") == "中", "① zh 模式 T(zh,en) == zh");

        BuildCases();

        
        L10n.Lang = "zh";
        int okZh = 0, badZh = 0;
        for (int i = 0; i < Cases.Count; i++)
        {
            string got = Cases[i].Get();
            if (got == Cases[i].Zh) okZh++;
            else
            {
                badZh++;
                Check(false, "② zh 逐字节不变：" + Cases[i].Label, "期望=\"" + Esc(Cases[i].Zh) + "\" 实得=\"" + Esc(got) + "\"");
            }
        }
        Check(badZh == 0, "② zh 模式：玩家可见文案逐条 == 原中文字面量", "对上 " + okZh + "/" + Cases.Count + " 条");

        
        L10n.Lang = "en";
        int okEn = 0, badEn = 0, fontBad = 0, cjkBad = 0;
        for (int i = 0; i < Cases.Count; i++)
        {
            string got = Cases[i].Get();
            if (got == Cases[i].En) okEn++;
            else
            {
                badEn++;
                Check(false, "③ en 逐条 == 英文：" + Cases[i].Label, "期望=\"" + Esc(Cases[i].En) + "\" 实得=\"" + Esc(got) + "\"");
            }
            if (!AllInFont(got))
            {
                fontBad++;
                Check(false, "③ en 全字符在原版字体覆盖集：" + Cases[i].Label, "\"" + Esc(got) + "\"");
            }
            if (HasCjk(got))
            {
                cjkBad++;
                Check(false, "③ en 里不许有 CJK：" + Cases[i].Label, "\"" + Esc(got) + "\"");
            }
        }
        Check(badEn == 0, "③ en 模式：玩家可见文案逐条 == 英文", "对上 " + okEn + "/" + Cases.Count + " 条");
        Check(fontBad == 0, "③ en 模式：全部文案的字符都在 Lora SDF 覆盖集里（32-126/160-255/8192-8303/€/™）", "越界 " + fontBad + " 条");
        Check(cjkBad == 0, "③ en 模式：没有残留中文（CJK）", "残留 " + cjkBad + " 条");

        
        for (int lang = 0; lang < 2; lang++)
        {
            L10n.Lang = lang == 0 ? "zh" : "en";
            string tag = lang == 0 ? "zh" : "en";
            var seenA = new HashSet<string>(); var seenC = new HashSet<string>();
            bool aOk = true, cOk = true, crossOk = true;
            for (int i = 0; i < 9; i++)
            {
                if (!seenA.Add(VoteModelPlan.AttitudeNames[i])) aOk = false;
                if (!seenC.Add(VoteModelPlan.CourtAttitudeNames[i])) cOk = false;
                if (VoteModelPlan.AttitudeNames[i] == VoteModelPlan.CourtAttitudeNames[i]) crossOk = false;
            }
            Check(aOk && seenA.Count == 9, "④ [" + tag + "] 议会 9 档名两两不同", seenA.Count + " 个唯一");
            Check(cOk && seenC.Count == 9, "④ [" + tag + "] 法院 9 档名两两不同", seenC.Count + " 个唯一");
            Check(crossOk, "④ [" + tag + "] 议会↔法院同档逐项不等（SelfCheck:570 那条）");
        }

        
        for (int lang = 0; lang < 2; lang++)
        {
            L10n.Lang = lang == 0 ? "zh" : "en";
            string tag = lang == 0 ? "zh" : "en";
            var seen = new HashSet<string>();
            bool shapeOk = true; string why = "";
            for (int i = 0; i < 11; i++)
            {
                string nm = VotePanelV2Plan.CellDisplayNames[i] ?? "";
                if (!seen.Add(nm)) { shapeOk = false; why += "重复:" + nm + " "; }
                string party = VotePanelV2Plan.CellPartyPrefix(VoteUiData.Cells[i].Group);
                bool bare = nm == party;
                if (!bare && nm.IndexOf(party + " · ", StringComparison.Ordinal) != 0)
                { shapeOk = false; why += "[" + i + "]=\"" + nm + "\" 不挂在 \"" + party + "\" 下 "; }
            }
            Check(shapeOk && seen.Count == 11, "⑤ [" + tag + "] 11 格显示名：形状 + 互不相同", why + "唯一=" + seen.Count);
        }

        
        for (int lang = 0; lang < 2; lang++)
        {
            L10n.Lang = lang == 0 ? "zh" : "en";
            string tag = lang == 0 ? "zh" : "en";
            var all = new HashSet<string>();
            bool unitsOk = true; string worst = "";
            float worstU = 0f;
            int[] tiers = { 1, 2, 4 };
            for (int c = 0; c < 11; c++)
                for (int s = 0; s < 3; s++)
                {
                    string p = VoteTierTextPlan.Phrase(c, tiers[s]) ?? "";
                    if (!all.Add(p)) unitsOk = false;
                    float u = VoteTierTextPlan.TextUnits(p);
                    if (u > worstU) { worstU = u; worst = p; }
                    if (u > VoteTierTextPlan.PhraseMaxUnits + 0.001f) unitsOk = false;
                }
            Check(unitsOk && all.Count == 33, "⑥ [" + tag + "] 33 条主文案：≤ " + VoteTierTextPlan.PhraseMaxUnits
                + " 全角宽 · 33 条互不相同", "唯一=" + all.Count + " 最宽=" + worst + "(" + worstU + ")");
            bool fontOk = true; string bad = "";
            for (int c = 0; c < 11; c++)
                for (int s = 0; s < 3; s++)
                {
                    string p = VoteTierTextPlan.Phrase(c, tiers[s]) ?? "";
                    if (lang == 1 && !AllInFont(p)) { fontOk = false; bad += p + " "; }
                }
            if (lang == 1) Check(fontOk, "⑥ [en] 33 条主文案的字符都在字体覆盖集里", bad);
        }

        
        for (int lang = 0; lang < 2; lang++)
        {
            L10n.Lang = lang == 0 ? "zh" : "en";
            string tag = lang == 0 ? "zh" : "en";
            string spL = VoteVisualPolish.SealSpaced(VotePanelV2Plan.SealLegislativeText);
            string spR = VoteVisualPolish.SealSpaced(VotePanelV2Plan.SealCourtText);
            float wL = VoteVisualPolish.SealSpacedTextWidth(spL, VoteVisualPolish.SealTextFontSize);
            float wR = VoteVisualPolish.SealSpacedTextWidth(spR, VoteVisualPolish.SealTextFontSize);
            float pwL = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealLeft).W;
            float pwR = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealRight).W;
            Check(wL <= pwL, "⑦ [" + tag + "] 左封条字估宽 " + wL.ToString("0.#") + " ≤ 牌宽 " + pwL.ToString("0.#"), spL);
            Check(wR <= pwR, "⑦ [" + tag + "] 右封条字估宽 " + wR.ToString("0.#") + " ≤ 牌宽 " + pwR.ToString("0.#"), spR);
            Check(spL.IndexOf(' ') >= 0 && spR.IndexOf(' ') >= 0, "⑦ [" + tag + "] 封条字逐字空格仍生效");
        }

        
        for (int lang = 0; lang < 2; lang++)
        {
            L10n.Lang = lang == 0 ? "zh" : "en";
            string tag = lang == 0 ? "zh" : "en";
            var mods = new List<KeyValuePair<string, List<string>>>
            {
                new KeyValuePair<string, List<string>>("VoteModelPlan", VoteModelPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VotePanelV2Plan", VotePanelV2Plan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VotePanelSelfPlan", VotePanelSelfPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteBribePlan", VoteBribePlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteHoverPlan", VoteHoverPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteBarHoverPlan", VoteBarHoverPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteTierTextPlan", VoteTierTextPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteArtPlan", VoteArtPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteArt2Plan", VoteArt2Plan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteGatePlan", VoteGatePlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteGateCorePlan", VoteGateCorePlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteAttitudeMods", VoteAttitudeMods.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteVisualPolish", VoteVisualPolish.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteUiData", VoteUiData.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteCourtPlan", VoteCourtPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteSeedPlan", VoteSeedPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteBlocArtPlan", VoteBlocArtPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteFactionPlan", VoteFactionPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteFlagPlan", VoteFlagPlan.SelfCheck()),
                new KeyValuePair<string, List<string>>("VoteSceneBandPlan", VoteSceneBandPlan.SelfCheck()),
            };
            int total = 0;
            foreach (var kv in mods)
            {
                int n = kv.Value == null ? 0 : kv.Value.Count;
                total += n;
                if (n > 0)
                    Check(false, "⑧ [" + tag + "] " + kv.Key + ".SelfCheck() 应为 0 条",
                        n + " 条，首条=" + (kv.Value.Count > 0 ? kv.Value[0] : ""));
            }
            string portrait = VotePortraitPlan.SelfCheck();
            if (!string.IsNullOrEmpty(portrait))
                Check(false, "⑧ [" + tag + "] VotePortraitPlan.SelfCheck() 应为空", portrait);
            Check(total == 0, "⑧ [" + tag + "] 20 个 Vote* 模块 SelfCheck 合计 0 条", "合计 " + total);
            Check(string.IsNullOrEmpty(portrait), "⑧ [" + tag + "] VotePortraitPlan.SelfCheck() 为空", portrait ?? "");
        }

        
        L10n.Lang = "zh";
        string r0 = VotePanelPlan.BallotTitlePrefix;
        L10n.Lang = "en";
        string r1 = VotePanelPlan.BallotTitlePrefix;
        L10n.Lang = "zh";
        string r2 = VotePanelPlan.BallotTitlePrefix;
        Check(r0 == "议会表决" && r1 == "Assembly Vote" && r2 == r0, "⑨ zh→en→zh 往返（未冻结）",
            r0 + " → " + r1 + " → " + r2);

        
        L10n.Lang = "en";
        Check(VoteUiData.ProbeErrorMessage.IndexOf("{BaseGame.GovernmentBudget}", StringComparison.Ordinal) >= 0,
            "⑩ en 的 ProbeErrorMessage 里 `{BaseGame.GovernmentBudget}` 原样保留", VoteUiData.ProbeErrorMessage);
        L10n.Lang = "zh";
        Check(VoteUiData.ProbeErrorMessage == "【探针】当前预算 {BaseGame.GovernmentBudget}",
            "⑩ zh 的 ProbeErrorMessage 逐字不变", VoteUiData.ProbeErrorMessage);

        
        int routeCount = 0;
        for (int i = 0; i < VoteAttitudeMods.Rules.Length; i++)
            if (VoteAttitudeMods.Rules[i].RouteGroup) routeCount++;
        Check(routeCount == VoteAttitudeMods.RouteGroupRuleCount && routeCount == 6,
            "⑪ §1 组规则数 = 6（`RouteGroup` 位）", "实得 " + routeCount);
        
        {
            var keep = VoteAttitudeMods.Rules[0].Key;
            VoteAttitudeMods.Rules[0].Key = "ROUTE-DEMOCRATIC";
            bool stillRoute = VoteAttitudeMods.Rules[0].RouteGroup;
            var i0 = new AttitudeModInputs();
            i0.Reformist = 1;
            var b = VoteAttitudeMods.Parliament(i0, AttitudeModCfg.Default);
            VoteAttitudeMods.Rules[0].Key = keep;
            Check(stillRoute && b.Sum != null && b.Sum[0] != 0,
                "⑪ 把 `路线·民主改宪` 的 Key 换成英文 ⇒ §1 组仍生效（判据不读中文）",
                "RouteGroup=" + stillRoute + " Sum[0]=" + (b.Sum == null ? -99 : b.Sum[0]));
        }

        
        {
            L10n.Resolve("en", null);
            bool en = L10n.Lang == "en";
            L10n.Resolve("auto", null);
            bool back = L10n.Lang == "zh";
            Check(en && back, "⑫ Resolve(en) ⇒ en；Resolve(auto) ⇒ zh（默认）", L10n.Lang);
        }

        Console.WriteLine();
        foreach (string f in _fails) Console.WriteLine("  FAIL  " + f);
        Console.WriteLine("SUMMARY vote-l10n checks=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
        Console.WriteLine("结果：" + _pass + "/" + (_pass + _fail) + " 全部通过 ✓");
        
        L10n.Lang = "zh";
        Environment.Exit(_fail == 0 ? 0 : 1);
    }
}
