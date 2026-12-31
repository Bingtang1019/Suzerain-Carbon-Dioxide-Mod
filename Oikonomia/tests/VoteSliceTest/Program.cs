
























using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Oikonomia;
using VoteSliceTest;

internal static class Program
{
    private static int checks, failed;
    private static bool legacy;

    private static void Check(string name, bool ok, string note = null)
    {
        checks++;
        if (!ok) failed++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(64) + (ok ? "" : "  " + (note ?? "")));
    }

    private const string Sp = ",\"StoryPacks\":[\"StoryPack_Main\"]";

    private static int Main(string[] args)
    {
        
        try { Console.OutputEncoding = new System.Text.UTF8Encoding(false); } catch { }
        legacy = args != null && Array.IndexOf(args, "--legacy") >= 0;
        Console.WriteLine("═══ 议会投票 UI 改版（2026-12-16 人类反馈）· 判据 ═══");
        Console.WriteLine("  臂 = " + (legacy
            ? "BEFORE / 2.17.12（11 张卡 · 副标题「USP · 保守派 · 3 票」· costText 一行）"
            : "AFTER / 生产源码（10 张卡 = 6 代表 + 4 法官 · 默认副标题 · 无 costText 行）"));

        
        Func<int> cardCount = () => legacy ? LegacyPreFix.CardCount : VoteUiData.Cards.Length;
        Func<int, string> cardName = i => legacy ? LegacyPreFix.Cards[i].Name : VoteUiData.Cards[i].Name;
        Func<int, string> cardVisible = i => legacy ? LegacyPreFix.Cards[i].Visible : VoteUiData.Cards[i].Visible;
        Func<int, int> cardCell = i => legacy ? LegacyPreFix.Cards[i].Cell : VoteUiData.Cards[i].Cell;
        Func<int, int> cardBloc = i => legacy ? LegacyPreFix.Cards[i].Bloc : VoteUiData.Cards[i].Bloc;
        Func<string, string> charsJson = sp => legacy ? LegacyPreFix.ApprovalCharsJson(sp) : VoteUiData.ApprovalCharsJson(sp);
        Func<string, int, string, string> approvalsJson = (d, seq, sp) => legacy
            ? LegacyPreFix.ApprovalsJson(d, seq, sp) : VoteUiData.ApprovalsJson(d, seq, sp);
        Func<string, string> apprNames = d => legacy ? LegacyPreFix.DecreeApprovalNames(d) : VoteUiData.DecreeApprovalNames(d);
        Func<string, int, string> cardVar = (d, i) => legacy
            ? LegacyPreFix.CellVar(d, cardCell(i))
            : VoteUiData.CardVar(d, i);
        Func<int> probeIdx = () => legacy ? 7 : VoteUiData.ProbeDecreeIndex;
        Func<string> probeMsg = () => legacy ? "【探针】当前预算 {BaseGame.GovernmentBudget}" : VoteUiData.ProbeErrorMessage;
        Func<string> probeCond = () => legacy ? "1 == 1" : VoteUiData.ProbeErrorCondition;

        const string D1 = "Decree_OI_Our01";
        const string D2 = "Decree_OI_Our02";

        
        Section("A 权重模型（人类 2026-12-12 已定；本轮反馈没动它）");
        Check("A1 格数 = 11", VoteUiData.Cells.Length == 11, "got=" + VoteUiData.Cells.Length);
        Check("A2 权重合计 = 21", VoteUiData.WeightSum() == 21, "got=" + VoteUiData.WeightSum());
        Check("A3 门槛 = 11（= ⌈21/2⌉）", VoteUiData.PassThreshold == 11, "got=" + VoteUiData.PassThreshold);
        var cellIds = VoteUiData.Cells.Select(c => c.Id).ToArray();
        Check("A4 格 id 唯一", cellIds.Distinct().Count() == cellIds.Length, "distinct=" + cellIds.Distinct().Count());
        string[] wantIds = { "USP-C", "USP-M", "USP-U", "USP-R", "NFP-C", "NFP-R",
                             "PFJP-C", "PFJP-M", "PFJP-U", "PFJP-R", "IND" };
        Check("A5 11 格顺序与规格 §1.2 一致", cellIds.SequenceEqual(wantIds), "got=" + string.Join(",", cellIds));
        int[] wantW = { 3, 2, 3, 2, 2, 2, 2, 2, 1, 1, 1 };
        var gotW = VoteUiData.Cells.Select(c => c.Weight).ToArray();
        Check("A6 逐格权重 = 3/2/3/2/2/2/2/2/1/1/1", gotW.SequenceEqual(wantW), "got=" + string.Join("/", gotW));
        var sums = new Dictionary<string, int>();
        foreach (var c in VoteUiData.Cells)
            sums[c.Group] = (sums.ContainsKey(c.Group) ? sums[c.Group] : 0) + c.Weight;
        Check("A7 集团小计 USP=10 NFP=4 PFJP=6 IND=1",
            sums["USP"] == 10 && sums["NFP"] == 4 && sums["PFJP"] == 6 && sums["IND"] == 1,
            "USP=" + sums["USP"] + " NFP=" + sums["NFP"] + " PFJP=" + sums["PFJP"] + " IND=" + sums["IND"]);
        Check("A8 USP-U 不吃贿赂（GroupCovers(USP,USP-U)=false）",
            !VoteUiData.GroupCovers("USP", VoteUiData.IndexOf("USP-U")), "GroupCovers 返回 true");
        Check("A9 USP-C 吃 USP 贿赂", VoteUiData.GroupCovers("USP", VoteUiData.IndexOf("USP-C")), "");

        
        Section("B 卡片表（人类 2026-12-16：左 6 代表 + 右 4 法官 = 10 张）");
        int n = cardCount();
        Check("B1 卡片数 = 10", n == 10, "got=" + n);
        int repN = 0, judgeN = 0;
        for (int i = 0; i < n; i++) { if (cardBloc(i) > 0) judgeN++; else repN++; }
        Check("B2 代表卡 = 6 张", repN == 6, "got=" + repN);
        Check("B3 法官卡 = 4 张", judgeN == 4, "got=" + judgeN);
        string[] wantReps = { "Gloria Tory", "Albin Clavin", "Frens Ricter",
                              "Manoly Suheil", "Kesaro Kibener", "Remus Holstron" };
        bool repsOk = n >= 6;
        for (int i = 0; i < 6 && repsOk; i++) if (cardName(i) != wantReps[i]) repsOk = false;
        Check("B4 前 6 张 = 托利 / 克拉文 / 里克特 / 苏海尔 / 基宾纳 / 莱姆斯", repsOk,
            "got=" + string.Join(",", Enumerable.Range(0, Math.Min(6, n)).Select(cardName)));
        string[] wantJudges = { "Orso Hawker", "Heron Garaci", "Isabel Edmonds", "Nia Morgna" };
        bool judgesOk = n >= 10;
        for (int i = 0; i < 4 && judgesOk; i++) if (cardName(6 + i) != wantJudges[i]) judgesOk = false;
        Check("B5 后 4 张 = 奥索 / 赫伦 / 埃德蒙兹 / 妮娅", judgesOk,
            "got=" + string.Join(",", Enumerable.Range(6, Math.Max(0, n - 6)).Select(cardName)));
        int[] wantCells = { 1, 4, 8, 10, 5, 6 };
        bool cellsOk = n >= 6;
        for (int i = 0; i < 6 && cellsOk; i++) if (cardCell(i) != wantCells[i]) cellsOk = false;
        Check("B6 代表卡 ↔ 11 格：1/4/8/10/5/6（1 基）", cellsOk,
            "got=" + string.Join(",", Enumerable.Range(0, Math.Min(6, n)).Select(cardCell)));
        Check("B7 代表卡权重合计 = 12（12 + 无卡的 9 = 21）",
            VoteUiData.CardWeightSum() == 12, "got=" + VoteUiData.CardWeightSum());
        bool repVisOk = n >= 6;
        for (int i = 0; i < 6 && repVisOk; i++) if (cardVisible(i).Length != 0) repVisOk = false;
        Check("B8 代表卡的在位条件为空（恒在）", repVisOk, "");
        bool judgeVisOk = n >= 10;
        for (int i = 6; i < 10 && judgeVisOk; i++) if (cardVisible(i).Length == 0) judgeVisOk = false;
        Check("B9 四张法院卡都绑在任者（在位条件非空）", judgeVisOk, "");
        int[] wantBlocs = { 1, 1, 2, 3 };
        bool blocsOk = n >= 10;
        for (int i = 0; i < 4 && blocsOk; i++) if (cardBloc(6 + i) != wantBlocs[i]) blocsOk = false;
        Check("B10 法官卡 ↔ 法院三仓：1(守旧) 1(守旧) 2(中间) 3(改革)", blocsOk,
            "got=" + string.Join(",", Enumerable.Range(6, Math.Max(0, Math.Min(4, n - 6))).Select(cardBloc)));

        
        Section("C 人物实体（10 张卡）");
        var chars = ParseArray(charsJson(Sp));
        Check("C1 人物实体 JSON 可解析", chars != null, "JSON 解析失败");
        int charN = chars == null ? 0 : chars.Value.GetArrayLength();
        Check("C2 人物实体条数 = 10", charN == 10, "got=" + charN);
        if (chars != null && charN > 0)
        {
            var names = new List<string>();
            var persons = new List<string>();
            var conds = new List<string>();
            var titles = new List<string>();
            foreach (var e in chars.Value.EnumerateArray())
            {
                names.Add(Str(e, "NameInDatabase"));
                var p = e.GetProperty("DecreeApprovalCharacterProperties");
                persons.Add(Str(p, "Character"));
                conds.Add(p.TryGetProperty("Condition", out var c) ? (c.GetString() ?? "") : "");
                titles.Add(p.TryGetProperty("CharacterTitleOverride", out var t) ? (t.GetString() ?? "") : "(missing)");
            }
            Check("C3 NameInDatabase 全部非空且互不相同",
                names.All(s => !string.IsNullOrEmpty(s)) && names.Distinct().Count() == names.Count,
                string.Join(",", names));
            Check("C4 Character 全部非空且互不相同",
                persons.All(s => !string.IsNullOrEmpty(s)) && persons.Distinct().Count() == persons.Count,
                string.Join(",", persons));
            Check("C5 第 0 张仍是 Gloria Tory（注入 marker 不变）",
                persons.Count > 0 && names[0] == "OI_ApprovalChar_GloriaTory",
                "name0=" + (names.Count > 0 ? names[0] : "(none)"));
            Check("C6 副标题全部留空（= 默认，人类 2026-12-16 ②）",
                titles.All(s => s.Length == 0), "got=[" + string.Join("|", titles) + "]");
            bool condSplitOk = conds.Count == 10;
            for (int i = 0; i < conds.Count && condSplitOk; i++)
            {
                if (i < 6 && conds[i].Length != 0) condSplitOk = false;
                if (i >= 6 && conds[i].Length == 0) condSplitOk = false;
            }
            Check("C7 前 6 张 Condition 空（恒在）；后 4 张非空（在任）", condSplitOk,
                "got=[" + string.Join("|", conds) + "]");
        }
        else
        {
            Check("C3 NameInDatabase 全部非空且互不相同", false, "无可解析实体");
            Check("C4 Character 全部非空且互不相同", false, "无可解析实体");
            Check("C5 第 0 张仍是 Gloria Tory（注入 marker 不变）", false, "无可解析实体");
            Check("C6 副标题全部留空（= 默认）", false, "无可解析实体");
            Check("C7 前 6 张 Condition 空；后 4 张非空", false, "无可解析实体");
        }

        
        Section("D 态度记录（DecreeApprovalData）");
        var d1 = ParseArray(approvalsJson(D1, 1, Sp));
        Check("D1 一条法令的 10 条态度记录可解析", d1 != null, "JSON 解析失败");
        int d1n = d1 == null ? 0 : d1.Value.GetArrayLength();
        Check("D2 单条法令态度记录数 = 10", d1n == 10, "got=" + d1n);

        var plus1 = new List<string>();
        var minus1 = new List<string>();
        var zero = new List<string>();
        var recNames = new List<string>();
        var recChars = new List<string>();
        int apprVals = 0;
        if (d1n > 0)
        {
            foreach (var e in d1.Value.EnumerateArray())
            {
                recNames.Add(Str(e, "NameInDatabase"));
                var p = e.GetProperty("DecreeApprovalProperties");
                recChars.Add(Str(p, "DecreeApprovalCharacter"));
                if (!p.TryGetProperty("DecreeApprovalConditions", out var cs)) continue;
                int i = 0;
                foreach (var c in cs.EnumerateArray())
                {
                    int ap = c.TryGetProperty("Approval", out var a) ? a.GetInt32() : -99;
                    string cd = c.TryGetProperty("Condition", out var cc) ? (cc.GetString() ?? "") : "";
                    apprVals++;
                    if (i == 0) plus1.Add(ap + "|" + cd);
                    if (i == 1) minus1.Add(ap + "|" + cd);
                    if (i == 2) zero.Add(ap + "|" + cd);
                    i++;
                }
            }
        }
        Check("D3 每条记录恰 3 个条件条目（+1 / −1 / 0）", apprVals == d1n * 3, "got=" + apprVals);
        Check("D4 每条记录名 = OI_Approval_<法令>_<1..10>",
            recNames.Count == 10 && recNames.SequenceEqual(Enumerable.Range(1, 10).Select(k => "OI_Approval_" + D1 + "_" + k)),
            "got=" + string.Join(",", recNames.Take(3)));
        Check("D5 每条记录指向不同的人物实体",
            recChars.Distinct().Count() == recChars.Count && recChars.Count == d1n,
            "n=" + recChars.Distinct().Count());

        bool plusOk = plus1.Count == 10 && plus1.Count == d1n;
        for (int k = 0; k < plus1.Count && plusOk; k++)
            if (plus1[k] != "1|" + cardVar(D1, k) + " == true") plusOk = false;
        Check("D6 +1 条件 = 该卡读的那个变量 == true（代表→OI_Cell，法官→OI_CourtCell）", plusOk,
            string.Join(" ; ", plus1.Take(2)));
        bool minusOk = minus1.Count == 10 && minus1.Count == d1n;
        for (int k = 0; k < minus1.Count && minusOk; k++)
            if (minus1[k] != "-1|" + cardVar(D1, k) + " == false") minusOk = false;
        Check("D7 −1 条件 = 同一变量 == false", minusOk, string.Join(" ; ", minus1.Take(2)));
        Check("D8 第 3 个条目是中立（Approval=0 且条件为空）",
            zero.Count == 10 && zero.All(s => s == "0|"), string.Join(" ; ", zero.Take(2)));

        
        bool mapOk = true;
        int[] wantCellIdx = { 1, 4, 8, 10, 5, 6 };
        for (int i = 0; i < 6; i++)
            if (!plus1[i].Contains("BaseGame.OI_Cell_Our01_" + wantCellIdx[i] + " == true")) mapOk = false;
        Check("D9 代表卡的条件变量用**格下标**（不是卡序）：_1/_4/_8/_10/_5/_6", mapOk,
            string.Join(" ; ", plus1.Take(6)));

        
        bool courtVarOk = true;
        int[] wantBlocIdx = { 1, 1, 2, 3 };
        for (int i = 0; i < 4; i++)
            if (!plus1[6 + i].Contains("BaseGame.OI_CourtCell_Our01_" + wantBlocIdx[i] + " == true")) courtVarOk = false;
        Check("D10 法官卡的条件 = BaseGame.OI_CourtCell_Our01_<仓> == true", courtVarOk,
            string.Join(" ; ", plus1.Skip(6).Take(4)));

        
        var d2 = ParseArray(approvalsJson(D2, 1, Sp));
        string d2cond = "";
        if (d2 != null && d2.Value.GetArrayLength() > 0)
        {
            var p2 = d2.Value[0].GetProperty("DecreeApprovalProperties");
            d2cond = p2.GetProperty("DecreeApprovalConditions")[0].GetProperty("Condition").GetString() ?? "";
        }
        Check("D11 另一条法令的条件里是该法令自己的变量（Our02 而非 Our01）",
            d2cond.Contains("BaseGame.OI_Cell_Our02_1") && !d2cond.Contains("Our01"), "got=" + d2cond);

        
        var namesRaw = apprNames(D1);
        var nameList = namesRaw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(s => s.Trim().Trim('"')).ToList();
        Check("D12 法令的 DecreeApprovals 名单 = 10 条", nameList.Count == 10, "got=" + nameList.Count);

        
        Section("E 条件求值（假变量表：模拟真机 IsTrue 的两种形态）");
        var table = new Dictionary<string, bool>(StringComparer.Ordinal);
        
        table[cardVar(D1, 0)] = true;      
        table[cardVar(D1, 1)] = false;     
        if (!legacy) table[VoteUiData.CourtCellVar(D1, 1)] = true;   
        var verdict = new string[d1n];
        for (int k = 0; k < d1n; k++)
        {
            string cPlus = plus1.Count > k ? plus1[k].Split('|')[1] : "";
            string cMinus = minus1.Count > k ? minus1[k].Split('|')[1] : "";
            verdict[k] = EvalCard(table, cPlus, cMinus);
        }
        Check("E1 第 1 张的变量已写 true ⇒ 赞成 +1", d1n > 0 && verdict[0] == "+1",
            "got=" + (d1n > 0 ? verdict[0] : "(none)"));
        Check("E2 第 2 张的变量已写 false ⇒ 反对 −1", d1n > 1 && verdict[1] == "-1",
            "got=" + (d1n > 1 ? verdict[1] : "(none)"));
        Check("E3 其余 8 张（未赋值）⇒ 中性 0（不是「全反对」）",
            d1n == 10 && verdict.Skip(2).Take(4).Concat(verdict.Skip(8)).All(v => v == "0"),
            "got=" + string.Join(",", verdict.Skip(2)));
        if (!legacy)
        {
            Check("E4 守旧仓 true ⇒ 奥索（第 7 张）与赫伦（第 8 张）都是 +1",
                d1n == 10 && verdict[6] == "+1" && verdict[7] == "+1",
                "got=" + (d1n == 10 ? verdict[6] + "," + verdict[7] : "(n/a)"));
            Check("E5 中间/改革仓未赋值 ⇒ 埃德蒙兹/妮娅 是 0",
                d1n == 10 && verdict[8] == "0" && verdict[9] == "0",
                "got=" + (d1n == 10 ? verdict[8] + "," + verdict[9] : "(n/a)"));
        }
        else
        {
            Check("E4 守旧仓 true ⇒ 奥索（第 7 张）与赫伦（第 8 张）都是 +1", false, "legacy 没有法院卡");
            Check("E5 中间/改革仓未赋值 ⇒ 埃德蒙兹/妮娅 是 0", false, "legacy 没有法院卡");
        }

        
        Section("F costText 一行（人类 2026-12-16 ③：那些数字属于独立界面）");
        MethodInfo costMethod = legacy
            ? typeof(LegacyPreFix).GetMethod("CostTextLine", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            : typeof(VoteUiData).GetMethod("CostTextLine", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        Check("F1 VoteUiData 不再有 CostTextLine / ComposeCostText",
            costMethod == null
            && typeof(VoteUiData).GetMethod("ComposeCostText", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public) == null,
            "还能找到 CostTextLine / ComposeCostText");
        string tallyPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            @"..\..\..\..\..\src\Oikonomia\VoteTally.cs"));
        bool tallyExists = File.Exists(tallyPath);
        string tallySrc = tallyExists ? File.ReadAllText(tallyPath) : "";
        
        
        bool tallyClean = tallyExists
            && tallySrc.IndexOf("SubscribePostfix", StringComparison.Ordinal) < 0
            && tallySrc.IndexOf("Post_DetailsSetup", StringComparison.Ordinal) < 0
            && tallySrc.IndexOf("PatchBus", StringComparison.Ordinal) < 0
            && tallySrc.IndexOf("Reflect.Prop", StringComparison.Ordinal) < 0;
        Check("F2 VoteTally.cs 不再订阅任何补丁（无 SubscribePostfix / PatchBus）",
            !legacy && tallyClean,
            legacy ? "legacy 臂：2.17.12 的 VoteTally.cs 就是订阅 DecreeDetailsPage.Setup 的"
                   : (tallyExists ? "源码里还出现 SubscribePostfix / PatchBus" : "找不到 " + tallyPath));

        
        Section("G 占位符探针（2026-12-16 切片遗留，本轮没动）");
        Check("G1 探针挂在第一条**仍然是占位**的法令上（2.17.62 起 = 索引 10；legacy = 7）",
            probeIdx() == (legacy ? 7 : 10), "got=" + probeIdx());
        Check("G2 探针文案含 {BaseGame.GovernmentBudget}",
            probeMsg().Contains("{BaseGame.GovernmentBudget}"), "got=\"" + probeMsg() + "\"");
        Check("G3 探针条件是恒真 1 == 1", probeCond() == "1 == 1", "got=\"" + probeCond() + "\"");

        
        Section("H 变量名");
        if (!legacy)
        {
            Check("H1 Yes/Court/Pass/Voted 名形状",
                VoteUiData.YesVar(D1) == "BaseGame.OI_Yes_Our01"
                && VoteUiData.CourtVar(D1) == "BaseGame.OI_Court_Our01"
                && VoteUiData.PassVar(D1) == "BaseGame.OI_Pass_Our01"
                && VoteUiData.VotedVar(D1) == "BaseGame.OI_Voted_Our01",
                VoteUiData.YesVar(D1) + " / " + VoteUiData.CourtVar(D1) + " / " + VoteUiData.PassVar(D1));
            Check("H2 Cell 名形状（1 基）", VoteUiData.CellVar(D1, 1) == "BaseGame.OI_Cell_Our01_1"
                && VoteUiData.CellVar(D1, 11) == "BaseGame.OI_Cell_Our01_11", VoteUiData.CellVar(D1, 1));
            Check("H3 CourtCell 名形状（1 基）",
                VoteUiData.CourtCellVar(D1, 1) == "BaseGame.OI_CourtCell_Our01_1"
                && VoteUiData.CourtCellVar(D1, 3) == "BaseGame.OI_CourtCell_Our01_3",
                VoteUiData.CourtCellVar(D1, 1));
            Check("H4 Bribe 名形状（5 处）",
                VoteUiData.BribeVar(D1, "USP") == "BaseGame.OI_Bribe_Our01_USP"
                && VoteUiData.BribeVar(D1, "COURT") == "BaseGame.OI_Bribe_Our01_COURT",
                VoteUiData.BribeVar(D1, "USP"));
            
            var bad = new List<string>();
            var all = new List<string>();
            for (int k = 1; k <= 11; k++) all.Add(VoteUiData.CellVar(D1, k));
            for (int k = 1; k <= 3; k++) all.Add(VoteUiData.CourtCellVar(D1, k));
            all.Add(VoteUiData.YesVar(D1)); all.Add(VoteUiData.CourtVar(D1));
            all.Add(VoteUiData.PassVar(D1)); all.Add(VoteUiData.VotedVar(D1));
            foreach (var g in new[] { "USP", "NFP", "PFJP", "IND", "COURT" }) all.Add(VoteUiData.BribeVar(D1, g));
            foreach (var nm in all)
            {
                string why;
                var v = ArticyVarNames.Classify(nm, out why);
                if (ArticyVarNames.IsFatal(v)) bad.Add(nm + ":" + v);
            }
            Check("H5 全部变量名通过 ArticyVarNames（无致命判定）", bad.Count == 0, string.Join(" ; ", bad.Take(3)));
        }
        else
        {
            Check("H1 Yes/Court/Pass/Voted 名形状", false, "legacy 没有变量名 API");
            Check("H2 Cell 名形状（1 基）", false, "legacy 没有变量名 API");
            Check("H3 CourtCell 名形状（1 基）", false, "legacy 没有变量名 API");
            Check("H4 Bribe 名形状（5 处）", false, "legacy 没有变量名 API");
            Check("H5 全部变量名通过 ArticyVarNames", false, "legacy 没有变量名 API");
        }

        
        
        
        
        
        Section("I 装配（64 条法令 × 10 卡 = 640 条拼成一段）");
        var hDecreeNames = new List<string>();
        for (int i = 1; i <= 64; i++) hDecreeNames.Add("Our" + i.ToString("D2"));
        var chunks = new List<string>();
        int seqAcc = 0;
        foreach (var sn in hDecreeNames)
        {
            chunks.Add(approvalsJson("Decree_OI_" + sn, seqAcc + 1, Sp));
            seqAcc += cardCount();   
        }
        var hAll = ParseArray(string.Join(",", chunks));
        Check("I1 64 条法令的 640 条态度记录拼起来是合法 JSON", hAll != null, "拼接后解析失败（逗号/花括号写错？）");
        int allN = hAll == null ? 0 : hAll.Value.GetArrayLength();
        Check("I2 合计 640 条（64 × 10）", allN == 640, "got=" + allN);
        if (allN > 0)
        {
            var hIds = new List<string>();
            var hNms = new List<string>();
            foreach (var e in hAll.Value.EnumerateArray()) { hIds.Add(Str(e, "Id")); hNms.Add(Str(e, "NameInDatabase")); }
            Check("I3 640 个 Id 互不相同", hIds.Distinct().Count() == hIds.Count, "distinct=" + hIds.Distinct().Count());
            Check("I4 640 个 NameInDatabase 互不相同", hNms.Distinct().Count() == hNms.Count, "distinct=" + hNms.Distinct().Count());
            
            
            int badLen = 0, badShape = 0;
            for (int i = 0; i < hIds.Count; i++)
            {
                string id = hIds[i] ?? "";
                if (id.Length != 18) badLen++;
                bool okShape = id.Length == 18 && id[0] == '0' && id[1] == 'x';
                for (int k = 2; k < id.Length && okShape; k++)
                {
                    char c = id[k];
                    okShape = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
                }
                if (!okShape) badShape++;
            }
            Check("I6 640 个 Id 全部 18 字符 · `^0x[0-9A-Fa-f]{16}$`（旧 D2+X2 在 seq≥256 溢出）",
                badLen == 0 && badShape == 0, "坏长度=" + badLen + " 坏形态=" + badShape);
            Check("I7 Id 号段锚点：seq1=D201 · seq130=D282（前 255 条逐字不变）· seq256=D301 · seq640=D482",
                hIds.Count == 640 && hIds[0] == "0x010000CA0000D201" && hIds[129] == "0x010000CA0000D282"
                && hIds[255] == "0x010000CA0000D301" && hIds[639] == "0x010000CA0000D482",
                "1=" + (hIds.Count > 0 ? hIds[0] : "?") + " 130=" + (hIds.Count > 129 ? hIds[129] : "?")
                + " 256=" + (hIds.Count > 255 ? hIds[255] : "?") + " 640=" + (hIds.Count > 639 ? hIds[639] : "?"));
        }
        else
        {
            Check("I3 640 个 Id 互不相同", false, "无可解析条目");
            Check("I4 640 个 NameInDatabase 互不相同", false, "无可解析条目");
            Check("I6 640 个 Id 全部 18 字符 · `^0x[0-9A-Fa-f]{16}$`（旧 D2+X2 在 seq≥256 溢出）", false, "无可解析条目");
            Check("I7 Id 号段锚点：seq1=D201 · seq130=D282（前 255 条逐字不变）· seq256=D301 · seq640=D482", false, "无可解析条目");
        }
        string charsRaw = charsJson(Sp);
        string apprsRaw1 = approvalsJson(D1, 1, Sp);
        Check("I5 两张表的注入 marker 不变（OI_ApprovalChar_GloriaTory / OI_Approval_Decree_OI_Our01_1）",
            charsRaw.Contains("OI_ApprovalChar_GloriaTory") && apprsRaw1.Contains("OI_Approval_Decree_OI_Our01_1"),
            "marker 缺失");

        
        Section("J 法院裁定常量（门槛 6 / 坐标 / 贿赂封顶 / 权重表）");
        Check("J1 法院门槛 = 6", VoteUiData.CourtThreshold == 6, "got=" + VoteUiData.CourtThreshold);
        Check("J2 法院 11 席 / 三仓",
            VoteUiData.CourtSeats == 11 && VoteUiData.CourtBlocCount == 3,
            VoteUiData.CourtSeats + " / " + VoteUiData.CourtBlocCount);
        Check("J3 三仓政治坐标 = {-2, 0, +2}（「按它来」= agent-12 的倾向）",
            VoteUiData.CourtBlocPol.SequenceEqual(new[] { -2, 0, 2 }),
            string.Join(",", VoteUiData.CourtBlocPol));
        Check("J4 贿赂封顶 = {2, 1, 1}（守旧 / 中间 / 改革）",
            VoteUiData.CourtBribeCap.SequenceEqual(new[] { 2, 1, 1 }),
            string.Join(",", VoteUiData.CourtBribeCap));
        Check("J5 封顶语义：付 4 也只买到 {2,1,1}；付 2 → {2,1,1}；付 1 → {1,1,1}",
            VoteUiData.CourtBribeBonus(0, 4) == 2 && VoteUiData.CourtBribeBonus(1, 4) == 1
            && VoteUiData.CourtBribeBonus(2, 4) == 1
            && VoteUiData.CourtBribeBonus(0, 2) == 2 && VoteUiData.CourtBribeBonus(1, 2) == 1
            && VoteUiData.CourtBribeBonus(0, 1) == 1 && VoteUiData.CourtBribeBonus(1, 1) == 1
            && VoteUiData.CourtBribeBonus(2, 1) == 1
            && VoteUiData.CourtBribeBonus(0, 0) == 0,
            "cap 语义不对");
        bool orsoOk = VoteUiData.CourtNominalOrso.SequenceEqual(new[] { 5, 3, 3 })
                      && VoteUiData.CourtAttainOrso.SequenceEqual(new[] { 3, 3, 3 });
        bool garaciOk = VoteUiData.CourtNominalGaraci.SequenceEqual(new[] { 4, 4, 3 })
                        && VoteUiData.CourtAttainGaraci.SequenceEqual(new[] { 4, 4, 3 });
        bool grecerOk = VoteUiData.CourtNominalGrecer.SequenceEqual(new[] { 3, 5, 3 })
                        && VoteUiData.CourtAttainGrecer.SequenceEqual(new[] { 3, 5, 3 });
        Check("J6 三套权重表与人类 2026-12-16 逐字一致（奥索 5/3·3·3，赫伦 4/4/3，格雷瑟 3/5/3）",
            orsoOk && garaciOk && grecerOk, "表不对");
        Check("J7 选表顺序：Grecer → Garaci → Hawker；全假回落奥索",
            VoteUiData.PickCourtWeightSet(true, true, true) == 2
            && VoteUiData.PickCourtWeightSet(false, true, true) == 1
            && VoteUiData.PickCourtWeightSet(false, false, true) == 0
            && VoteUiData.PickCourtWeightSet(false, false, false) == 0,
            "PickCourtWeightSet 不对");
        Check("J8 自检返回空（人类已定的数全对；10 张卡唯一、法院数组完整）",
            VoteUiData.SelfCheck().Count == 0, string.Join("；", VoteUiData.SelfCheck()));

        Console.WriteLine();
        Console.WriteLine("SUMMARY " + (legacy ? "before-2.17.12" : "after-fixed")
            + " checks=" + checks + " passed=" + (checks - failed) + " failed=" + failed);
        Console.WriteLine("结果：" + (failed == 0 ? (checks + "/" + checks + " 全部通过 ✓")
            : ("PASS=" + (checks - failed) + "  FAIL=" + failed)));
        return failed == 0 ? 0 : 1;
    }

    

    private static void Section(string t)
    {
        Console.WriteLine();
        Console.WriteLine("── " + t + " ──");
    }

    private static JsonElement? ParseArray(string payload)
    {
        if (payload == null) return null;
        try
        {
            using (var doc = JsonDocument.Parse("[" + payload + "]"))
                return doc.RootElement.Clone();
        }
        catch (Exception e)
        {
            Console.WriteLine("    [JSON] " + e.Message);
            return null;
        }
    }

    private static string Str(JsonElement e, string key)
    {
        return e.TryGetProperty(key, out var v) ? (v.GetString() ?? "") : "";
    }

    




    private static bool? EvalTri(Dictionary<string, bool> table, string cond)
    {
        if (string.IsNullOrEmpty(cond)) return null;
        string c = cond.Trim();
        int i = c.IndexOf(" == ", StringComparison.Ordinal);
        if (i <= 0) return null;
        string name = c.Substring(0, i).Trim();
        string rhs = c.Substring(i + 4).Trim();
        if (rhs != "true" && rhs != "false") return null;
        bool want = rhs == "true";
        bool v;
        if (!table.TryGetValue(name, out v)) return false;   
        return v == want;
    }

    
    private static string EvalCard(Dictionary<string, bool> table, string plusCond, string minusCond)
    {
        var p = EvalTri(table, plusCond);
        if (p == null) return "?";
        if (p.Value) return "+1";
        var m = EvalTri(table, minusCond);
        if (m == null) return "?";
        if (m.Value) return "-1";
        return "0";
    }
}
