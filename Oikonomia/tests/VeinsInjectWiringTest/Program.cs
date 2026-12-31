















using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using Suzerain.PatchBus;
using Oikonomia;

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

    
    private static PatchContext MakeCtx(string table, string json)
    {
        return new PatchContext { Args = new object[] { table }, Result = json };
    }

    private static string Entry(string id, string marker)
    {
        return "{ \"Id\": \"" + id + "\", \"NameInDatabase\": \"" + marker + "\" }";
    }

    
    
    

    


    private static readonly string RealTableDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "Desktop", "Suzerain", "archive", "_probe", "veins-tables");

    private static string RealTable(string table)
    {
        string p = Path.Combine(RealTableDir, table + ".json");
        return File.Exists(p) ? File.ReadAllText(p) : null;
    }

    
    private static string Entries(IEnumerable<string> names)
    {
        var sb = new System.Text.StringBuilder();
        int i = 0;
        foreach (var n in names)
        {
            if (i > 0) sb.Append(',');
            sb.Append("{\"Id\":\"0xOI").Append((++i).ToString("X4"))
              .Append("\",\"NameInDatabase\":\"").Append(n).Append("\"}");
        }
        return sb.ToString();
    }

    private static List<string> DecreeNames(int count)
    {
        
        
        
        var list = new List<string>(count);
        for (int i = 0; i < count; i++) list.Add("Decree_OI_Our" + (i + 1).ToString("D2"));
        return list;
    }

    
    private static void Section9DecreeRoots()
    {
        if (!Directory.Exists(RealTableDir))
        {
            Console.WriteLine("  SKIP  未找到 " + RealTableDir + "（无真实表样本）");
            return;
        }

        
        
        
        
        
        var roster = new[] { "Gloria Tory", "Albin Clavin", "Kesaro Kibener", "Frens Ricter",
                             "Orso Hawker", "Isabel Edmonds", "Nia Morgna" };

        var panelNames = new List<string> { "Panel_OikonomiaDecrees" };
        var charNames = new List<string>();
        foreach (var r in roster) charNames.Add("OI_ApprovalChar_" + r.Replace(" ", ""));
        var approvalNames = new List<string>();
        for (int i = 0; i < 4; i++)                       
            for (int k = 0; k < roster.Length; k++)
                approvalNames.Add("OI_Approval_Decree_OI_Our" + (i + 1).ToString("D2") + "_" + (k + 1));

        var specs = new[]
        {
            new { Table = "OneTimeDecreesPanelData",     Marker = "Panel_OikonomiaDecrees",                 Entries = Entries(panelNames) },
            new { Table = "DecreeData",                  Marker = "Decree_OI_Our01",                        Entries = Entries(DecreeNames(32)) },
            new { Table = "DecreeApprovalCharacterData", Marker = "OI_ApprovalChar_GloriaTory",             Entries = Entries(charNames) },
            new { Table = "DecreeApprovalData",          Marker = "OI_Approval_Decree_OI_Our01_1",          Entries = Entries(approvalNames) },
        };

        foreach (var s in specs)
        {
            string orig = RealTable(s.Table);
            if (orig == null) { Console.WriteLine("  SKIP  " + s.Table + " 无样本"); continue; }

            
            
            
            int hits = CountOf(orig, s.Marker);
            Check(hits == 0, "[法令根] " + s.Table + "：marker 在原版表里 0 命中（幂等判据不会误触发）",
                  "marker=" + s.Marker + " hits=" + hits);

            VeinsInject.Register("test.decree." + s.Table, s.Table, s.Marker, () => s.Entries);

            int n0 = ItemsMerge.CountItems(orig);
            int added = ItemsMerge.CountItems("{\"items\":[" + s.Entries + "]}");

            
            var c1 = MakeCtx(s.Table, orig);
            VeinsInject.PostfixGetJson(c1);
            string merged = c1.Result as string;
            Check(!ReferenceEquals(merged, orig), "[法令根] " + s.Table + " 第一次：文本被替换（真的写回）");
            Check(ItemsMerge.CountItems(merged) == n0 + added,
                  "[法令根] " + s.Table + " 第一次：items " + n0 + " -> " + (n0 + added),
                  "实际 " + ItemsMerge.CountItems(merged));

            var b = ItemsMerge.GetItems(orig);
            var a = ItemsMerge.GetItems(merged ?? "");
            int eq = 0;
            for (int i = 0; i < Math.Min(b.Count, a.Count); i++)
                if (string.Equals(b[i], a[i], StringComparison.Ordinal)) eq++;
            Check(eq == n0, "[法令根] " + s.Table + " 第一次：原版 " + n0 + " 条逐字不变", "相同 " + eq + "/" + n0);

            
            var c2 = MakeCtx(s.Table, merged);
            VeinsInject.PostfixGetJson(c2);
            Check(ReferenceEquals(c2.Result, merged),
                  "[法令根] " + s.Table + " 世界A：原文已含 marker ⇒ 原引用返回（不重复追加）",
                  "items=" + ItemsMerge.CountItems(c2.Result as string));

            
            var c3 = MakeCtx(s.Table, orig);
            VeinsInject.PostfixGetJson(c3);
            string merged2 = c3.Result as string;
            Check(string.Equals(merged, merged2, StringComparison.Ordinal),
                  "[法令根] " + s.Table + " 世界B：重新合并的文本与第一次**逐字相同**（幂等不是靠运气）",
                  "len " + (merged == null ? -1 : merged.Length) + " vs " + (merged2 == null ? -1 : merged2.Length));

            
            VeinsInject.Register("test.decree." + s.Table, s.Table, s.Marker, () => null);
        }

        
        Check(Log.Lines.Exists(l => l.Contains("原文已含 marker ⇒ 跳过合并（幂等）")),
              "[法令根] 幂等跳过有可 grep 的一行（曾被误读成「注入被跳过」）");
        Check(Log.Lines.Exists(l => l.Contains("✔ GetJson 已返回**合并后**文本")
                                    && l.Contains("[DecreeData]") && l.Contains("items=189->221")),
              "[法令根] DecreeData 打出 items=189->221（= 真机日志 :973 的同形判据）");
    }

    

    private const string LoaderAsked79 =
        "AdvisorsPageData, AnalyticsEventData, ArchetypeData, AssignmentEntryData, AssignmentPanelData, BillData, " +
        "CarouselChoiceOptionData, CarouselChoicePageData, CharacterCustomizationOptionData, CharacterCustomizationPanelData, " +
        "CharacterCustomizationTypeData, CharacterData, CharacterDetailsPanelData, CharacterDetailsSectionData, CodexCategoryData, " +
        "CodexEntryData, CodexTopicData, CollectionItemData, CompassCharacterData, CompassCharacterGroupData, CompassConfigurationData, " +
        "CompassData, CompassTitleData, CompositionData, CompositionPageData, ConditionalAchievementData, ConditionalInstructionData, " +
        "ConditionalTokenStatusEffectGroupData, ConnectionData, ConnectionPositionData, ConnectionsPanelData, ConversationData, " +
        "CountryDetailsDemographicData, CountryDetailsPanelData, DLCCollectionItemData, DecisionData, DecreeApprovalCharacterData, " +
        "DecreeApprovalData, DecreeData, FactionData, FactionsPageData, GraphPanelData, HUDPanelData, HUDPeriodicStatModifierData, " +
        "HUDPortraitStatData, HUDStatData, HUDTextStatData, JournalEntryData, MapLayerData, MapSegmentData, MapTokenData, " +
        "MultipleChoiceOptionData, MultipleChoicePageData, NarrationData, NewsCategoryData, NewsData, OneTimeDecreesPanelData, " +
        "OperationData, PagedDecisionPanelData, PolicyData, ReminderPanelData, ReminderPanelSegmentData, ReportData, " +
        "ReusableDecreesPanelData, SituationData, StoryPackDetails, SummaryData, SummarySegmentData, TimelineData, TimelineElementData, " +
        "TokenStatusEffectData, TooltipData, TutorialPageData, TutorialPanelData, WarFragmentData, WarProductionPanelData, " +
        "_GameFlow, _StoryPacks, _Variables";

    private static int CountOf(string hay, string needle)
    {
        int n = 0, i = 0;
        while ((i = hay.IndexOf(needle, i, StringComparison.Ordinal)) >= 0) { n++; i += needle.Length; }
        return n;
    }

    
    private static void Section10TableNames()
    {
        var white = new HashSet<string>(StringComparer.Ordinal);
        foreach (var part in LoaderAsked79.Split(','))
        {
            string t = part.Trim();
            if (t.Length > 0) white.Add(t);
        }
        Check(white.Count == 79, "真机「装载器索取过的表」解析出 79 条", "实际 " + white.Count);

        
        var map = new[]
        {
            
            Tuple.Create("NewsDataJson",                    "NewsData"),
            Tuple.Create("CodexEntriesDataJson",            "CodexEntryData"),
            Tuple.Create("SituationsDataJson",              "SituationData"),
            Tuple.Create("PoliciesDataJson",                "PolicyData"),
            Tuple.Create("DecisionsDataJson",               "DecisionData"),
            Tuple.Create("ConditionalInstructionDataJson",  "ConditionalInstructionData"),
            Tuple.Create("DecreesDataJson",                 "DecreeData"),
            Tuple.Create("DecreeApprovalDataJson",          "DecreeApprovalData"),
            Tuple.Create("DecreeApprovalCharacterDataJson", "DecreeApprovalCharacterData"),
            Tuple.Create("OneTimeDecreesPanelDataJson",     "OneTimeDecreesPanelData"),
            Tuple.Create("ReusableDecreesPanelDataJson",    "ReusableDecreesPanelData"),
            Tuple.Create("PagedDecisionPanelsDataJson",     "PagedDecisionPanelData"),
            Tuple.Create("CarouselChoicePageDataJson",      "CarouselChoicePageData"),
            
            Tuple.Create("CarouselChoiceOptionDataJson",    "CarouselChoiceOptionData"),
            
            Tuple.Create("NewsCategoryDataJson",            "NewsCategoryData"),
            Tuple.Create("HUDStatDataJson",                 "HUDStatData"),
            Tuple.Create("HUDPeriodicStatModifierDataJson", "HUDPeriodicStatModifierData"),
        };

        foreach (var kv in map)
        {
            string got = VeinsInject.TableNameFor(kv.Item1);
            Check(got != null, "TableNameFor(" + kv.Item1 + ") 非 null（未移植必须显式，不许打印 GetJson(\"?\")）",
                  got ?? "null");
            Check(got == kv.Item2, "  ⇒ " + kv.Item2, got ?? "null");
            Check(got != null && white.Contains(got), "  ⇒ 该表名在真机 79 表清单里", got ?? "null");
        }
        Check(VeinsInject.TableNameFor("NoSuchLegacyJson") == null, "未登记的名字仍返回 null（不瞎猜）");

        
        
        string frag = VeinsInject.StoryPackFragment("StoryPack_Main");
        Check(frag == ",\"StoryPacks\":[\"StoryPack_Main\"]",
              "StoryPackFragment 产出实体根 StoryPacks（4.0.0 形态）", frag);
        Check(frag.IndexOf("AppBundleProperties", StringComparison.Ordinal) < 0,
              "4.0.0 形态里没有 AppBundleProperties（契约 §2）", frag);

        if (!Directory.Exists(RealTableDir))
        {
            Console.WriteLine("  SKIP  未找到 " + RealTableDir + "（无真实表样本）");
            return;
        }

        
        string srcPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            @"..\..\..\..\..\src\Oikonomia\OurDecrees.cs"));
        if (!File.Exists(srcPath))
        {
            Console.WriteLine("  SKIP  找不到 OurDecrees.cs：" + srcPath);
            return;
        }
        string src = File.ReadAllText(srcPath);

        string[] white2 = RealRootKeys("OneTimeDecreesPanelData");
        string[] white3 = RealRootKeys("DecreeApprovalCharacterData");
        string[] white4 = RealRootKeys("DecreeApprovalData");

        ContractOfBuilders(src, "OneTimeDecreesPanelData", "private static string BuildPanelJson()",
            "private static string BuildApprovalCharsJson()", "OneTimeDecreesPanelProperties", white2);
        
        
        
        string voteSrcPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            @"..\..\..\..\..\src\Oikonomia\VoteUiData.cs"));
        if (!File.Exists(voteSrcPath))
        {
            Console.WriteLine("  SKIP  找不到 VoteUiData.cs：" + voteSrcPath);
            return;
        }
        string voteSrc = File.ReadAllText(voteSrcPath);
        string both = src + voteSrc;   
        ContractOfBuilders(voteSrc, "DecreeApprovalCharacterData",
            "internal static string ApprovalCharsJson(string storyPackFragment)",
            "internal static string ApprovalsJson(string decreeName",
            "DecreeApprovalCharacterProperties", white3, both);
        ContractOfBuilders(voteSrc, "DecreeApprovalData",
            "internal static string ApprovalsJson(string decreeName",
            "internal static string DecreeApprovalNames(string decreeName)",
            "DecreeApprovalProperties", white4, both);
        
        ContractOfBuilders(src, "DecreeData", "private static string BuildDecreesJson()",
            null, "DecreeProperties", null);
    }

    private static string[] RealRootKeys(string table)
    {
        string raw = RealTable(table);
        if (raw == null) return Array.Empty<string>();
        using var doc = System.Text.Json.JsonDocument.Parse(raw);
        var item = doc.RootElement.GetProperty("items")[0];
        var list = new List<string>();
        foreach (var p in item.EnumerateObject()) list.Add(p.Name);
        return list.ToArray();
    }

    
    private static void ContractOfBuilders(string src, string table, string fromSig, string toSig,
                                           string propNode, string[] rootKeysOverride,
                                           string storyPackSource = null)
    {
        string tableReal = RealTable(table);
        if (tableReal == null) { Console.WriteLine("  SKIP  " + table + " 无真实表样本"); return; }

        int from = src.IndexOf(fromSig, StringComparison.Ordinal);
        if (from < 0)
        {
            Check(false, "[形态] 找不到构造器 " + fromSig + "（源码结构变了？）");
            return;
        }
        int end = toSig == null ? -1 : src.IndexOf(toSig, from, StringComparison.Ordinal);
        if (end <= from) end = src.Length;
        string slice = src.Substring(from, Math.Min(9000, end - from));

        
        using var doc = System.Text.Json.JsonDocument.Parse(tableReal);
        var item = doc.RootElement.GetProperty("items")[0];
        var rootKeys = rootKeysOverride ?? RealRootKeys(table);
        var propKeys = new List<string>();
        foreach (var p in item.EnumerateObject())
            if (p.Name == propNode)
                foreach (var q in p.Value.EnumerateObject()) propKeys.Add(q.Name);

        int missingRoot = 0, missingProp = 0;
        foreach (var k in rootKeys)
        {
            
            
            
            
            if (k == "StoryPacks") { if ((storyPackSource ?? slice).IndexOf("StoryPackFragment", StringComparison.Ordinal) < 0) missingRoot++; continue; }
            if (!Emits(slice, k)) missingRoot++;
        }
        foreach (var k in propKeys)
            if (!Emits(slice, k)) missingProp++;

        Check(missingRoot == 0, "[形态] " + table + " 构造器覆盖真实表的 " + rootKeys.Length + " 个根键",
              "缺 " + missingRoot);
        Check(missingProp == 0, "[形态] " + table + " 构造器覆盖 " + propNode + " 的 " + propKeys.Count + " 个键",
              "缺 " + missingProp);
        Check(!Emits(slice, "AppBundleProperties"),
              "[形态] " + table + " 构造器里没有 AppBundleProperties（契约 §2）");
    }

    





    private static bool Emits(string src, string key)
    {
        return src.IndexOf("\\\"" + key + "\\\":", StringComparison.Ordinal) >= 0;
    }

    private static int Main()
    {
        
        var logField = typeof(VeinsInject).GetField("_log", BindingFlags.NonPublic | BindingFlags.Static);
        if (logField == null) { Console.WriteLine("FAIL 找不到 _log 字段（被测源码改了？）"); return 1; }
        logField.SetValue(null, Log);

        const string SAMPLE =
            "{\r\n" +
            "  \"items\": [\r\n" +
            "    { \"Id\": \"0xV1\", \"NameInDatabase\": \"Vanilla_1\" },\r\n" +
            "    { \"Id\": \"0xV2\", \"NameInDatabase\": \"Vanilla_2\" },\r\n" +
            "    { \"Id\": \"0xV3\", \"NameInDatabase\": \"Vanilla_3\" }\r\n" +
            "  ]\r\n" +
            "}\r\n";

        
        Console.WriteLine("═══ ① 成功路径：GetJson(\"WiringTable\") 原文 3 条 ⇒ 写回 4 条且前 3 条逐字不变 ═══");
        
        VeinsInject.Register("test.success", "WiringTable", "OI_WIRING_MARK",
            () => Entry("0xO1", "OI_WIRING_MARK"));

        var before = ItemsMerge.GetItems(SAMPLE);
        var ctx = MakeCtx("WiringTable", SAMPLE);
        VeinsInject.PostfixGetJson(ctx);

        Check(!ReferenceEquals(ctx.Result, SAMPLE), "ctx.Result 被换成了新文本（= 真的写回了）");
        string merged = ctx.Result as string;
        Check(merged != null, "ctx.Result 是字符串");
        Check(ItemsMerge.CountItems(merged) == 4, "合并后 items=4",
              "实际 " + (merged == null ? "null" : ItemsMerge.CountItems(merged).ToString()));
        Check(merged != null && merged.Contains("OI_WIRING_MARK"), "合并结果含 marker");

        var after = ItemsMerge.GetItems(merged ?? "");
        int same = 0;
        for (int i = 0; i < Math.Min(before.Count, after.Count); i++)
            if (string.Equals(before[i], after[i], StringComparison.Ordinal)) same++;
        Check(same == 3, "前 3 条原文条目逐字不变（Ordinal）", "相同 " + same + "/3");
        Check(merged != null && merged.EndsWith("}\r\n", StringComparison.Ordinal),
              "文件尾 CRLF 保留（旧实现 TrimEnd 会吃掉）");

        bool logLine = Log.Lines.Exists(l => l.Contains("✔ GetJson 已返回**合并后**文本")
                                             && l.Contains("items=3->4")
                                             && l.Contains("markerInResult=True")
                                             && l.Contains("originalPreserved=True"));
        Check(logLine, "真的打出了可 grep 的成功判据行（✔ ... items=3->4 ... markerInResult=True）");
        Check(Log.Lines.Exists(l => l.Contains("WiringTable") && l.StartsWith("E ")) == false,
              "成功路径没有误报 LogError");

        
        Console.WriteLine("═══ ② 不是我们的表 ⇒ 一个字节都不碰 ═══");
        
        var other = MakeCtx("SomeVanillaTable", SAMPLE);
        VeinsInject.PostfixGetJson(other);
        Check(ReferenceEquals(other.Result, SAMPLE), "未注册的表：ctx.Result 原引用不变");

        
        Console.WriteLine("═══ ③ 幂等：把已合并的文本再问一次 ⇒ 不再追加 ═══");
        
        var again = MakeCtx("WiringTable", merged);
        VeinsInject.PostfixGetJson(again);
        Check(ReferenceEquals(again.Result, merged), "原文已含 marker ⇒ ctx.Result 原引用不变");
        Check(ItemsMerge.CountItems(again.Result as string) == 4, "items 仍是 4（没有变成 5）",
              "实际 " + ItemsMerge.CountItems(again.Result as string));

        
        Console.WriteLine("═══ ④ 坏输入不崩、原样放行 ═══");
        
        VeinsInject.Register("test.nulljson", "WiringNullJson", "OI_NULL_MARK",
            () => Entry("0xN1", "OI_NULL_MARK"));
        var nctx = MakeCtx("WiringNullJson", null);
        try { VeinsInject.PostfixGetJson(nctx); Check(true, "GetJson 返回 null ⇒ 不抛异常"); }
        catch (Exception e) { Check(false, "GetJson 返回 null ⇒ 不抛异常", e.GetType().Name); }
        Check(nctx.Result == null, "GetJson 返回 null ⇒ ctx.Result 保持 null（无原文可合并）");

        VeinsInject.Register("test.emptybuilder", "WiringEmptyBuilder", "OI_EMPTY_MARK", () => "");
        var ectx = MakeCtx("WiringEmptyBuilder", SAMPLE);
        VeinsInject.PostfixGetJson(ectx);
        Check(ReferenceEquals(ectx.Result, SAMPLE), "构造器返回空 ⇒ 原引用不变");

        VeinsInject.Register("test.throwbuilder", "WiringThrowingBuilder", "OI_THROW_MARK",
            () => throw new InvalidOperationException("boom"));
        var tctx = MakeCtx("WiringThrowingBuilder", SAMPLE);
        try { VeinsInject.PostfixGetJson(tctx); Check(true, "构造器抛异常 ⇒ 不冒泡"); }
        catch (Exception e) { Check(false, "构造器抛异常 ⇒ 不冒泡", e.GetType().Name); }
        Check(ReferenceEquals(tctx.Result, SAMPLE), "构造器抛异常 ⇒ 原引用不变（原文照常交给游戏）");
        Check(Log.Lines.Exists(l => l.Contains("WiringThrowingBuilder") && l.StartsWith("E ")),
              "构造器抛异常 ⇒ 有一行 LogError（不静默）");

        
        Console.WriteLine("═══ ⑤ 同一张表多个 owner 的载荷都要进去 ═══");
        
        VeinsInject.Register("owner.a", "WiringMulti", "OI_MULTI_A", () => Entry("0xM1", "OI_MULTI_A"));
        VeinsInject.Register("owner.b", "WiringMulti", "OI_MULTI_B", () => Entry("0xM2", "OI_MULTI_B"));
        var mctx = MakeCtx("WiringMulti", SAMPLE);
        VeinsInject.PostfixGetJson(mctx);
        string mm = mctx.Result as string;
        Check(ItemsMerge.CountItems(mm) == 5, "两条载荷 ⇒ items 3->5",
              "实际 " + ItemsMerge.CountItems(mm));
        Check(mm != null && mm.Contains("OI_MULTI_A") && mm.Contains("OI_MULTI_B"),
              "两个 owner 的 marker 都在结果里");

        
        Console.WriteLine("═══ ⑥ 空表（items=[]）与 MergeTable 的直接语义 ═══");
        
        VeinsInject.Register("test.emptyitems", "WiringEmptyItems", "OI_EI_MARK",
            () => Entry("0xE1", "OI_EI_MARK"));
        var eiCtx = MakeCtx("WiringEmptyItems", "{\"items\":[]}");
        VeinsInject.PostfixGetJson(eiCtx);
        Check(eiCtx.Result as string == "{\"items\":[" + Entry("0xE1", "OI_EI_MARK") + "]}",
              "items=[] ⇒ 恰好 {\"items\":[…]}，无前导逗号", eiCtx.Result as string);

        string same1 = VeinsInject.MergeTable("NoSuchPayloadTable", SAMPLE);
        Check(ReferenceEquals(same1, SAMPLE), "MergeTable(未注册表) ⇒ 原引用返回");

        
        Console.WriteLine("═══ ⑦ 状态可判定：Describe() 能看出哪张表成了 ═══");
        
        string desc = VeinsInject.Describe();
        Check(desc.Contains("WiringTable=OK"), "Describe() 含 WiringTable=OK", desc);
        Check(desc.Contains("writeHook="), "Describe() 含 writeHook 字段");
        Check(desc.Contains("WiringThrowingBuilder=FAIL"), "构造器抛异常的表在 Describe 里是 FAIL（不是 OK）");

        
        Console.WriteLine("═══ ⑨ 法令四根：marker 不撞原版 + 「装载器问两次」的两个世界 ═══");
        
        
        
        
        
        
        
        
        
        Section9DecreeRoots();

        
        Console.WriteLine("═══ ⑩ 表名口径：17 条映射 × 真机 79 表白名单 + 生产构造器的键集契约 ═══");
        
        Section10TableNames();

        
        Console.WriteLine("═══ ⑧ 真实 4.0.0 表 JSON 走同一条接线 ═══");
        
        string dir = RealTableDir;
        if (!Directory.Exists(dir))
        {
            Console.WriteLine("  SKIP  未找到 " + dir + "（无真实表样本）");
        }
        else
        {
            var files = Directory.GetFiles(dir, "*.json");
            Array.Sort(files, StringComparer.Ordinal);
            foreach (var f in files)
            {
                string table = Path.GetFileNameWithoutExtension(f);
                string raw = File.ReadAllText(f);
                int n0 = ItemsMerge.CountItems(raw);
                string marker = "OI_WIRE_" + table;

                VeinsInject.Register("test.real." + table, table, marker, () => Entry("0xW1", "OI_WIRE_" + table));
                var rc = MakeCtx(table, raw);
                VeinsInject.PostfixGetJson(rc);
                string rm = rc.Result as string;

                Check(ItemsMerge.CountItems(rm) == n0 + 1,
                      "[真实] " + table + " items " + n0 + " -> " + (n0 + 1),
                      "实际 " + ItemsMerge.CountItems(rm));

                var b = ItemsMerge.GetItems(raw);
                var a = ItemsMerge.GetItems(rm ?? "");
                int eq = 0;
                for (int i = 0; i < Math.Min(b.Count, a.Count); i++)
                    if (string.Equals(b[i], a[i], StringComparison.Ordinal)) eq++;
                Check(eq == n0, "[真实] " + table + " 原有 " + n0 + " 条逐字不变", "相同 " + eq + "/" + n0);
            }
        }

        
        Console.WriteLine("═══ ⑪ AddAfterDataReady 去重（2026-12-27 · 修 审查-分区4-F9）═══");
        
        Section11AfterDataReadyDedupe();

        
        Console.WriteLine("═══ ⑫ 汇总行 ALREADY= 的计数口径（2026-12-27 · 修2 审查-分区4-疑点5）═══");
        
        Section12AlreadyCounter();

        Console.WriteLine();
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        if (_fail == 0)
            Console.WriteLine("结论：GetJson 通道的**接线**在离线可证范围内成立 —— "
                + "表名命中载荷、合并后写回 ctx.Result、非我方表/坏输入一律原引用放行、幂等生效。"
                + "游戏解析器是否消费这段文本 = 真机验证（不在本工程能力内）。");
        return _fail == 0 ? 0 : 1;
    }

    
    
    
    
    
    
    
    
    
    
    private static void Section11AfterDataReadyDedupe()
    {
        var saved = VeinsInject.AfterDataReady;      
        try
        {
            VeinsInject.AfterDataReady = null;
            int hub = 0;
            Action cb = () => { hub++; };
            VeinsInject.AddAfterDataReady(cb);
            VeinsInject.AddAfterDataReady(cb);
            VeinsInject.AddAfterDataReady(cb);
            var chain = VeinsInject.AfterDataReady;
            int len = chain == null ? 0 : chain.GetInvocationList().Length;
            Check(len == 1, "同一回调挂 3 次 ⇒ 链上只留 1 份", "实际 " + len);
            if (chain != null) chain();
            Check(hub == 1, "同一回调挂 3 次 ⇒ 触发一次只跑 1 遍", "实际 " + hub);

            int a = 0, b = 0;
            VeinsInject.AfterDataReady = null;
            Action cbA = () => { a++; };
            Action cbB = () => { b++; };
            VeinsInject.AddAfterDataReady(cbA);
            VeinsInject.AddAfterDataReady(cbB);
            var chain2 = VeinsInject.AfterDataReady;
            int len2 = chain2 == null ? 0 : chain2.GetInvocationList().Length;
            Check(len2 == 2, "阳性对照：两个不同回调都保留", "实际 " + len2);
            if (chain2 != null) chain2();
            Check(a == 1 && b == 1, "阳性对照：两个回调各跑 1 遍", "a=" + a + " b=" + b);
        }
        finally
        {
            VeinsInject.AfterDataReady = saved;
        }
    }

    
    
    
    
    
    
    
    
    
    
    
    
    
    
    private static void Section12AlreadyCounter()
    {
        const string table = "AlreadyCounterTable";
        const string orig = "{\"items\":[{\"Id\":\"0xV1\",\"NameInDatabase\":\"Vanilla_1\"}]}";
        VeinsInject.Register("test.already", table, "OI_ALREADY_MARK",
            () => Entry("0xA1", "OI_ALREADY_MARK"));

        
        var c1 = MakeCtx(table, orig);
        VeinsInject.PostfixGetJson(c1);
        string mergedText = c1.Result as string;
        Check(mergedText != null && mergedText.Contains("OI_ALREADY_MARK"), "第一次：原文无 marker ⇒ 合并并含 marker");

        Func<int> readSkip = () =>
        {
            Log.Lines.Clear();
            VeinsInject.LogStatus("test-already", final: false);
            string line0 = "";
            foreach (var l in Log.Lines) if (l.Contains("汇总(test-already)")) line0 = l;
            int a = line0.IndexOf("marker跳过=", StringComparison.Ordinal);
            if (a < 0) return -1;
            int j = a + "marker跳过=".Length, k = j;
            while (k < line0.Length && line0[k] >= '0' && line0[k] <= '9') k++;
            int v;
            return int.TryParse(line0.Substring(j, k - j), out v) ? v : -1;
        };
        int skip0 = readSkip();
        Check(skip0 >= 0, "汇总行含 marker跳过=<数字>", "解析到 " + skip0);

        
        var c2 = MakeCtx(table, mergedText ?? orig);
        VeinsInject.PostfixGetJson(c2);
        Check(ReferenceEquals(c2.Result, mergedText), "第二次：原文已含 marker ⇒ 原引用放行（幂等）");

        int before, after, mergedN, alreadyN, gateN;
        VeinsInject.TryGetPayloadStats(table, out before, out after, out mergedN, out alreadyN, out gateN);
        Check(mergedN == 1, "载荷统计：合并 1 次", "实际 " + mergedN);
        Check(alreadyN == 1, "载荷统计：marker 跳过 1 次（AlreadyCount 合计）", "实际 " + alreadyN);

        
        int skip1 = readSkip();
        Log.Lines.Clear();
        VeinsInject.LogStatus("test-already", final: false);
        string sum = "";
        foreach (var l in Log.Lines) if (l.Contains("汇总(test-already)")) sum = l;
        Check(sum.Contains("ALREADY=0"), "汇总行保留状态口径 ALREADY=0（该载荷同时是 OK）", sum);
        Check(skip1 == skip0 + 1, "★ 汇总行真数 marker跳过= 在「幂等跳过」后恰好 +1", skip0 + " → " + skip1);
    }
}
