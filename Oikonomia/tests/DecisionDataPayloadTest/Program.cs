





















using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using BepInEx.Logging;
using Oikonomia;
using Suzerain.PatchBus;
using Suzerain.Shared;

internal static class Program
{
    private static int _pass, _fail;
    private static readonly ManualLogSource Log = new ManualLogSource();

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label
                          + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine("═══ " + title + " ═══");
    }

    
    private static readonly string TablesDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "Desktop", "Suzerain", "archive", "_probe", "b220", "tables");

    private static string LoadTable(string name)
    {
        string p = Path.Combine(TablesDir, name + ".json");
        return File.Exists(p) ? File.ReadAllText(p) : null;
    }

    
    
    
    
    
    

    internal const string PillarDecisionName = "Turn06_Decision_RegionalInvestment_Pillar";
    internal const string PillarPolicyPrefix = "Economy_RegionalInvestment_Pillar_";
    private static readonly string[] RegionKeys = { "GreaterHolsord", "Nargis", "Gelsland" };

    private static readonly DecisionBuildOptions BuildOptions = new DecisionBuildOptions
    {
        StoryPack = StoryPackPolicy.MainPack,
        DefaultDecisionPath = "Sordland/Decisions",
        DefaultConditionalPath = "Sordland/Conditional Instructions/Check Per Turn"
    };

    private static DecisionSpec PillarDecision()
    {
        var d = new DecisionSpec
        {
            
            NameInDatabase = PillarDecisionName,
            Path = "Sordland/Decisions",
            Title = "对三大经济支柱地区的投资",
            Description = "（复刻用占位文案；键集与产品逐字一致）",
            HubTitle = "对三大经济支柱地区的投资",
            HubDescription = "（复刻用占位文案）",
            StoryFragmentCondition = "",
            AssignedToken = "Sordland_City_Holsord",
            OnStoryFragmentBeginInstruction = "",
            OnStoryFragmentEndInstruction = "",
            Options = new List<DecisionOptionSpec>()
        };
        for (int i = 0; i < RegionKeys.Length; i++)
            d.Options.Add(new DecisionOptionSpec
            {
                Text = "对" + RegionKeys[i] + "的投资",
                Condition = "",
                Instruction = "BaseGame.Policy_" + PillarPolicyPrefix + RegionKeys[i] + " = true;"
            });
        return d;
    }

    private static ConditionalInstructionSpec PillarConditional()
    {
        return new ConditionalInstructionSpec
        {
            NameInDatabase = PillarDecisionName + "_CI",
            Path = "Sordland/Conditional Instructions/Check Per Turn",
            Priority = 0,
            CheckPerTurn = true,
            CheckPerStep = false,
            CheckPerStoryFragment = false,
            CheckOnTurnNo = -1,
            CheckOnStepNo = -1,
            IsOneTime = false,
            Condition = "BaseGameSetup.CurrentTurn >= 4",
            Instruction = "EnableDecision(\"" + PillarDecisionName + "\");"
        };
    }

    


    private static string PolicyElement(string regionKey)
    {
        string name = PillarPolicyPrefix + regionKey;
        return "{\"Id\":\"" + DecisionContractStubId("policy", name) + "\",\"IsWIP\":false,\"Notes\":\"\","
             + "\"StoryPacks\":[\"" + StoryPackPolicy.MainPack + "\"],"
             + "\"NameInDatabase\":\"" + name + "\","
             + "\"PolicyProperties\":{\"Title\":\"对" + regionKey + "的投资\",\"Description\":\"（占位）\","
             + "\"IsEnabled\":false}}";
    }

    
    private static string DecisionContractStubId(string kind, string name)
    {
        try { return EntityIds.For(kind, name, 0); }
        catch { return "0x0100004600000001"; }
    }

    private static string PolicyItems()
    {
        var parts = new List<string>();
        for (int i = 0; i < RegionKeys.Length; i++) parts.Add(PolicyElement(RegionKeys[i]));
        return "[" + string.Join(",", parts.ToArray()) + "]";      
    }

    

    private static int Main()
    {
        
        var logField = typeof(VeinsInject).GetField("_log", BindingFlags.NonPublic | BindingFlags.Static);
        if (logField == null) { Console.WriteLine("FAIL 找不到 VeinsInject._log 字段（被测源码改了？）"); return 1; }
        logField.SetValue(null, Log);

        
        Section("① 载体自证：三张**真实 4.0.0 表**，条目数固定，且此刻**不含**我们的条目");
        
        string rawDecision = LoadTable("DecisionData");
        string rawConditional = LoadTable("ConditionalInstructionData");
        string rawPolicy = LoadTable("PolicyData");

        if (rawDecision == null || rawConditional == null || rawPolicy == null)
        {
            Console.WriteLine("  SKIP  未找到真实表：" + TablesDir + "（无载体 ⇒ 本工程无法自证）");
            return 1;
        }

        int nDec = ItemsMerge.CountItems(rawDecision);
        int nCon = ItemsMerge.CountItems(rawConditional);
        int nPol = ItemsMerge.CountItems(rawPolicy);
        Check(nDec == 487, "DecisionData items=487（b218 dump 基线）", "实际 " + nDec);
        Check(nCon == 491, "ConditionalInstructionData items=491（build220 基线：218 的 490 + 《中立之镜》新增 1 条）", "实际 " + nCon);
        Check(nPol == 320, "PolicyData items=320", "实际 " + nPol);
        Check(rawDecision.IndexOf(PillarDecisionName, StringComparison.Ordinal) < 0,
              "★ 基线里**没有** " + PillarDecisionName + " ⇒ 这正是真机那个 ✘ 的静态镜像");
        Check(rawPolicy.IndexOf(PillarPolicyPrefix, StringComparison.Ordinal) < 0,
              "★ 基线里没有 " + PillarPolicyPrefix + "* ⇒ 政策表同理");

        
        Section("② 形态核对：两个 builder 产出的是**元素数组文本**（带外层方括号），不是裸条目");
        
        var decSpecs = new List<DecisionSpec> { PillarDecision() };
        var conSpecs = new List<ConditionalInstructionSpec> { PillarConditional() };

        string decPayload = DecisionModel.BuildDecisionItems(decSpecs, BuildOptions);
        string conPayload = DecisionModel.BuildConditionalItems(conSpecs, BuildOptions);
        string polPayload = PolicyItems();

        Console.WriteLine("    decPayload 前 60 字：" + Head(decPayload, 60));
        Check(decPayload.StartsWith("[", StringComparison.Ordinal), "BuildDecisionItems 以 '[' 开头（元素数组文本）");
        Check(decPayload.EndsWith("]", StringComparison.Ordinal), "BuildDecisionItems 以 ']' 结尾");
        Check(ItemsMerge.CountElements(decPayload) == 1, "decPayload 顶层条目数 = 1",
              "实际 " + ItemsMerge.CountElements(decPayload));
        Check(conPayload.StartsWith("[", StringComparison.Ordinal), "BuildConditionalItems 以 '[' 开头");
        Check(polPayload.StartsWith("[", StringComparison.Ordinal), "政策 payload 以 '[' 开头（与 PillarPolicies.BuildItemsCore 同形）");
        Check(DecisionModel.BuildDecisionItems(new List<DecisionSpec>(), BuildOptions) == "[]",
              "★ 空列表 ⇒ BuildDecisionItems 返回 \"[]\"（不是 null，也不是空串）"
              + " ⇒ 这就是「删除探针后必须早退」的**实证**");
        Check(DecisionModel.BuildConditionalItems(new List<ConditionalInstructionSpec>(), BuildOptions) == "[]",
              "★ 空列表 ⇒ BuildConditionalItems 也返回 \"[]\"");

        
        Section("③ 合并接受：DecisionData 487 → 488，合法 JSON，原文逐字保留，末条是我们的");
        
        var rDec = ItemsMerge.Append(rawDecision, decPayload);
        Check(rDec.Ok, "ItemsMerge.Append(DecisionData, decPayload).Ok", rDec.Why ?? "");
        Check(rDec.Normalized, "★ 载荷外层方括号被**自动剥掉**（Normalized=true）—— 这正是旧/新通道形态差异的落点");
        Check(rDec.Added == 1, "本次追加 1 条", "实际 " + rDec.Added);
        Check(rDec.ItemsAfter == nDec + 1, "items 487 → 488", rDec.ToString());
        Check(rDec.OriginalPreserved, "原文逐字保留（prefix+suffix+条目数三重校验）", rDec.ToString());

        var beforeDec = ItemsMerge.GetItems(rawDecision);
        var afterDec = ItemsMerge.GetItems(rDec.Merged);
        int eq = 0;
        for (int i = 0; i < Math.Min(beforeDec.Count, afterDec.Count); i++)
            if (string.Equals(beforeDec[i], afterDec[i], StringComparison.Ordinal)) eq++;
        Check(eq == beforeDec.Count, "原有 " + beforeDec.Count + " 条**逐字**不变（Ordinal）", "相同 " + eq);

        bool decParses = ParsesAsJson(rDec.Merged);
        Check(decParses, "★ 合并结果仍是**合法 JSON**（System.Text.Json 解析通过）");

        var lastDec = afterDec.Count > 0 ? afterDec[afterDec.Count - 1] : "";
        Check(lastDec.IndexOf(PillarDecisionName, StringComparison.Ordinal) >= 0,
              "★ 末条就是 " + PillarDecisionName);
        Check(lastDec.IndexOf("\"DecisionProperties\"", StringComparison.Ordinal) >= 0,
              "末条含 DecisionProperties（10 键形态）");
        Check(lastDec.IndexOf("\"StoryPacks\":[\"" + StoryPackPolicy.MainPack + "\"]", StringComparison.Ordinal) >= 0,
              "末条 StoryPacks = " + StoryPackPolicy.MainPack + "（写错包会被 FilterByCurrentStoryPack 静默丢掉）");

        
        Section("④ 条件指令表：490 → 491，同样合法 + 逐字保留");
        
        var rCon = ItemsMerge.Append(rawConditional, conPayload);
        Check(rCon.Ok, "ItemsMerge.Append(ConditionalInstructionData, conPayload).Ok", rCon.Why ?? "");
        Check(rCon.ItemsAfter == nCon + 1, "items 490 → 491", rCon.ToString());
        Check(rCon.OriginalPreserved, "原文逐字保留", rCon.ToString());
        Check(ParsesAsJson(rCon.Merged), "合并结果仍是合法 JSON");
        var afterCon = ItemsMerge.GetItems(rCon.Merged);
        Check(afterCon.Count > 0 && afterCon[afterCon.Count - 1].IndexOf(PillarDecisionName + "_CI", StringComparison.Ordinal) >= 0,
              "★ 末条是按名调用 EnableDecision 的条件指令");

        
        Section("⑤ 政策表：320 → 323（3 条地区条目）");
        
        var rPol = ItemsMerge.Append(rawPolicy, polPayload);
        Check(rPol.Ok, "ItemsMerge.Append(PolicyData, polPayload).Ok", rPol.Why ?? "");
        Check(rPol.Added == 3, "本次追加 3 条", "实际 " + rPol.Added);
        Check(rPol.ItemsAfter == nPol + 3, "items 320 → 323", rPol.ToString());
        Check(rPol.OriginalPreserved, "原文逐字保留", rPol.ToString());
        Check(ParsesAsJson(rPol.Merged), "合并结果仍是合法 JSON");
        var afterPol = ItemsMerge.GetItems(rPol.Merged);
        int polHits = 0;
        for (int i = 0; i < afterPol.Count; i++)
            if (afterPol[i].IndexOf(PillarPolicyPrefix, StringComparison.Ordinal) >= 0) polHits++;
        Check(polHits == 3, "★ 政策表里按前缀找到 3 条", "实际 " + polHits);

        
        Section("⑥ marker 策略：**删掉探针决策之后**，旧 marker「OI_Decision_」必然判失败（负对照）");
        
        
        
        
        
        Check(decPayload.IndexOf("OI_Decision_", StringComparison.Ordinal) < 0,
              "负对照：pillar 载荷里**不含** \"OI_Decision_\" ⇒ 用它当 marker 会判 marker-missing");
        bool decByPillarName = rDec.Merged.IndexOf(PillarDecisionName, StringComparison.Ordinal) >= 0;
        Check(decByPillarName, "正对照：改用**第一条 NameInDatabase** 当 marker ⇒ 合并结果里能找到");

        VeinsInject.Register("test.decision.badmarker", "PayloadMarkerProbe", "OI_Decision_",
            () => decPayload);
        var badCtx = new PatchContext { Args = new object[] { "PayloadMarkerProbe" }, Result = rawDecision };
        VeinsInject.PostfixGetJson(badCtx);
        Check(Log.Lines.Exists(l => l.Contains("PayloadMarkerProbe") && l.StartsWith("E ")
                                    && l.Contains("找不到 marker")),
              "★ 负对照复现：marker 取错真的会打一行 Error「返回的合并文本里找不到 marker」");

        VeinsInject.Register("test.decision.goodmarker", "PayloadMarkerProbe2", PillarDecisionName,
            () => decPayload);
        var goodCtx = new PatchContext { Args = new object[] { "PayloadMarkerProbe2" }, Result = rawDecision };
        VeinsInject.PostfixGetJson(goodCtx);
        string goodMerged = goodCtx.Result as string;
        Check(!ReferenceEquals(goodCtx.Result, rawDecision), "正对照：ctx.Result 被换成合并后的文本");
        Check(goodMerged != null && ItemsMerge.CountItems(goodMerged) == nDec + 1,
              "正对照：items 487 → 488", "实际 " + (goodMerged == null ? -1 : ItemsMerge.CountItems(goodMerged)));
        Check(Log.Lines.Exists(l => l.Contains("PayloadMarkerProbe2") && l.Contains("✔ GetJson 已返回")
                                    && l.Contains("markerInResult=True")),
              "正对照：打出可 grep 的成功判据行（markerInResult=True）");

        
        Section("⑦ 闸门：`gate` 返回 true ⇒ 一个字节都不写（这是「闸门跟着搬」的机械证明）");
        
        VeinsInject.Register("test.gated", "PayloadGatedTable", PillarDecisionName,
            () => decPayload, null, () => true);
        var gctx = new PatchContext { Args = new object[] { "PayloadGatedTable" }, Result = rawDecision };
        VeinsInject.PostfixGetJson(gctx);
        Check(ReferenceEquals(gctx.Result, rawDecision), "gate=true ⇒ ctx.Result 原引用不变（原文原样交给解析器）");
        Check(Log.Lines.Exists(l => l.Contains("PayloadGatedTable") && l.Contains("闸门阻断")),
              "gate=true ⇒ 留一行「闸门阻断」日志（不静默）");
        Check(!Log.Lines.Exists(l => l.Contains("PayloadGatedTable") && l.StartsWith("E ")),
              "gate=true ⇒ **没有** Error（「有意跳过」不能被报成失败）");

        VeinsInject.Register("test.gated2", "PayloadGateOpenTable", PillarDecisionName,
            () => decPayload, null, () => false);
        var g2ctx = new PatchContext { Args = new object[] { "PayloadGateOpenTable" }, Result = rawDecision };
        VeinsInject.PostfixGetJson(g2ctx);
        Check(!ReferenceEquals(g2ctx.Result, rawDecision), "gate=false ⇒ 照常合并（阳性对照：闸门不是恒真）");

        int gBefore, gAfter, gMerged, gAlready, gSkips;
        bool hasStats = VeinsInject.TryGetPayloadStats("PayloadGatedTable",
            out gBefore, out gAfter, out gMerged, out gAlready, out gSkips);
        Check(hasStats && gSkips == 1 && gMerged == 0,
              "TryGetPayloadStats：gate 表 skips=1 merged=0（统计口径可用）",
              "has=" + hasStats + " skips=" + gSkips + " merged=" + gMerged);

        
        Section("⑧ 空载荷：「[]」与 null 的区别（删除探针后的 cfg 关闭形态）");
        
        
        
        
        
        var rEmpty = ItemsMerge.Append(rawDecision, "[]");
        Check(!rEmpty.Ok && rEmpty.Why == ItemsMerge.WhyEmptyEntries,
              "★ ItemsMerge 对 \"[]\" 返回 Ok=false（" + ItemsMerge.WhyEmptyEntries + "）"
              + " ⇒ 产品必须在送进去之前就早退");

        VeinsInject.Register("test.nullload", "PayloadNullTable", null, () => null);
        var nctx = new PatchContext { Args = new object[] { "PayloadNullTable" }, Result = rawDecision };
        VeinsInject.PostfixGetJson(nctx);
        Check(ReferenceEquals(nctx.Result, rawDecision), "构造器返回 null ⇒ 原引用不变（零字节写入）");
        Check(Log.Lines.Exists(l => l.Contains("PayloadNullTable") && l.Contains("本轮无载荷")),
              "构造器返回 null ⇒ 记 Info「本轮无载荷」（不是 Warning、不是 Error）");
        Check(!Log.Lines.Exists(l => l.Contains("PayloadNullTable") && l.StartsWith("E ")),
              "构造器返回 null ⇒ 没有 Error");

        
        Console.WriteLine();
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        if (_fail == 0)
            Console.WriteLine("结论：① 旧 builder 的「元素数组文本」形态能被新通道接受（ItemsMerge 自动剥一层方括号）；\n"
                + "      ② 三张真实表逐表 +N 条、原文逐字保留、结果仍是合法 JSON；\n"
                + "      ③ 删除探针决策后，marker 必须改成「取第一条 NameInDatabase」（负对照已复现旧写法会失败）；\n"
                + "      ④ 闸门阻断时零字节写入、且不会被报成失败。\n"
                + "      游戏解析器是否消费这段文本 = 真机验证（不在本工程能力内）。");
        return _fail == 0 ? 0 : 1;
    }

    private static bool ParsesAsJson(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        try { using (var d = JsonDocument.Parse(s)) return d.RootElement.ValueKind == JsonValueKind.Object; }
        catch { return false; }
    }

    private static string Head(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) return "（空）";
        return s.Length <= n ? s : s.Substring(0, n) + "…";
    }
}
