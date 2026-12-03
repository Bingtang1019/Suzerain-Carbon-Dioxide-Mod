



















using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Oikonomia;
using Oikonomia.PagedDecision;
using Suzerain.Shared;

internal static class D5Harness
{
    





    private const string TestMark = "OI_D5_U_TESTMARK_";
    private static int _checks;
    private static int _failed;

    private static void Ok(string name, bool cond, string detail)
    {
        _checks++;
        if (cond) { Console.WriteLine("ok   " + name + (string.IsNullOrEmpty(detail) ? "" : "   " + detail)); }
        else { _failed++; Console.WriteLine("FAIL " + name + "   " + detail); }
    }

    private static void Fatal(string name, string detail)
    {
        _checks++;
        _failed++;
        Console.WriteLine("FAIL " + name + "   " + detail);
    }

    
    private sealed class Host
    {
        internal string Value;
        internal int Writes;
    }

    




    private static PdPlan RunOne(Host h, string prop, string marker, string tag,
                                 string payload, int intended, out string caught)
    {
        caught = null;
        try
        {
            string input = h.Value;
            var plan = PagedDecisionInjectCore.Decide(prop, marker, tag, payload, intended, input);
            if (plan.Verdict == PdVerdict.Write)
            {
                h.Value = plan.Output;      
                h.Writes++;
                plan = PagedDecisionInjectCore.ConfirmReadback(plan, h.Value);   
            }
            return plan;
        }
        catch (Exception e)
        {
            caught = e.GetType().Name;      
            return null;
        }
    }

    
    private static int ParsedItems(string json)
    {
        using (var doc = JsonDocument.Parse(json))
        {
            JsonElement items;
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("items", out items)
                && items.ValueKind == JsonValueKind.Array)
            {
                int n = 0;
                foreach (var _ in items.EnumerateArray()) n++;
                return n;
            }
            return -1;
        }
    }

    private static List<string> ParsedRawTexts(string json)
    {
        var list = new List<string>();
        using (var doc = JsonDocument.Parse(json))
        {
            JsonElement items;
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("items", out items)
                && items.ValueKind == JsonValueKind.Array)
            {
                foreach (var e in items.EnumerateArray()) list.Add(e.GetRawText());
            }
        }
        return list;
    }

    private static int Main(string[] args)
    {
        Console.WriteLine("== d5-harness（分页决策注入接线 · 离线验收）");
        string ws = ResolveWorkspace(args);
        Console.WriteLine("== workspace : " + ws);
        if (ws == null || !Directory.Exists(ws))
        {
            Fatal("workspace", "找不到工作区；请把工作区路径作为第 1 个参数传入");
            return Summary();
        }

        string dir = Path.Combine(ws, "RoR175", "out-v9", "_work", "payloads-A");
        if (!Directory.Exists(dir))
        {
            Fatal("payloads-dir", "找不到真实表副本目录: " + dir);
            return Summary();
        }

        string zhPanelPath = Path.Combine(dir, "ZH_PagedDecisionPanelsDataJson.json");
        string zhPagePath = Path.Combine(dir, "ZH_CarouselChoicePageDataJson.json");
        string zhOptPath = Path.Combine(dir, "ZH_CarouselChoiceOptionDataJson.json");
        string enPanelPath = Path.Combine(dir, "EN_PagedDecisionPanelData.json");
        string enOptPath = Path.Combine(dir, "EN_CarouselChoiceOptionData.json");

        foreach (var p in new[] { zhPanelPath, zhPagePath, zhOptPath, enPanelPath, enOptPath })
        {
            if (!File.Exists(p)) { Fatal("payload-exists", "缺文件: " + p); return Summary(); }
        }

        string zhPanel = File.ReadAllText(zhPanelPath);
        string zhPage = File.ReadAllText(zhPagePath);
        string zhOpt = File.ReadAllText(zhOptPath);
        string enPanel = File.ReadAllText(enPanelPath);
        string enOpt = File.ReadAllText(enOptPath);

        
        string panelPayload = PagedDecisionContent.BuildPanelItems();
        string pagePayload = PagedDecisionContent.BuildPageItems();
        int nPanel = PagedDecisionContent.Panels().Count;
        int nPage = PagedDecisionContent.Pages().Count;
        string panelMarker = PagedDecisionInjectCore.PanelMarker;
        string pageMarker = PagedDecisionInjectCore.PageMarker;

        Console.WriteLine("== 真实表副本");
        Console.WriteLine("   ZH panel  : " + zhPanel.Length + " chars, items=" + ParsedItems(zhPanel));
        Console.WriteLine("   ZH page   : " + zhPage.Length + " chars, items=" + ParsedItems(zhPage));
        Console.WriteLine("   ZH options: " + zhOpt.Length + " chars, items=" + ParsedItems(zhOpt));
        Console.WriteLine("   EN panel  : " + enPanel.Length + " chars, items=" + ParsedItems(enPanel));
        Console.WriteLine("   EN options: " + enOpt.Length + " chars, items=" + ParsedItems(enOpt));
        Console.WriteLine("   payload   : panel=" + panelPayload.Length + "B n=" + nPanel
                          + " | page=" + pagePayload.Length + "B n=" + nPage);

        
        
        
        var errs = PagedDecisionInjectCore.ValidateContent();
        Ok("P01.ValidateContent-empty", errs.Count == 0,
            errs.Count == 0 ? "0 errors" : (errs.Count + " errors: " + string.Join(" | ", errs.ToArray())));

        Ok("P02.panelPayload-is-element-array",
            panelPayload.StartsWith("[", StringComparison.Ordinal)
            && RootJson.ItemCount(panelPayload) == nPanel,
            "itemCount=" + RootJson.ItemCount(panelPayload) + " intended=" + nPanel);

        Ok("P03.pagePayload-is-element-array",
            pagePayload.StartsWith("[", StringComparison.Ordinal)
            && RootJson.ItemCount(pagePayload) == nPage,
            "itemCount=" + RootJson.ItemCount(pagePayload) + " intended=" + nPage);

        
        Ok("P04.no-nested-payload",
            !RootJson.HasNestedPayload(panelPayload) && !RootJson.HasNestedPayload(pagePayload),
            "HasNestedPayload(panel)=" + RootJson.HasNestedPayload(panelPayload)
            + " (page)=" + RootJson.HasNestedPayload(pagePayload));

        
        Ok("P05.StoryPacks-per-element",
            PagedDecisionInjectCore.CountOf(panelPayload, PagedDecisionInjectCore.StoryPackNeedle) == nPanel
            && PagedDecisionInjectCore.CountOf(pagePayload, PagedDecisionInjectCore.StoryPackNeedle) == nPage,
            "panel=" + PagedDecisionInjectCore.CountOf(panelPayload, PagedDecisionInjectCore.StoryPackNeedle)
            + "/" + nPanel + " page="
            + PagedDecisionInjectCore.CountOf(pagePayload, PagedDecisionInjectCore.StoryPackNeedle) + "/" + nPage);

        Ok("P06.markers-disjoint",
            panelMarker.IndexOf(pageMarker, StringComparison.Ordinal) < 0
            && pageMarker.IndexOf(panelMarker, StringComparison.Ordinal) < 0,
            "panel='" + panelMarker + "' page='" + pageMarker + "'");

        
        Ok("P07.panelPayload-parses", TryParseOk(panelPayload), "");
        Ok("P08.pagePayload-parses", TryParseOk(pagePayload), "");

        
        string synWhy;
        bool pSyn = PagedDecisionInjectCore.PayloadSyntaxOk(panelPayload, out synWhy);
        Ok("P09.panelPayload-passes-element-separator-check", pSyn, "why=" + (synWhy ?? "-"));
        bool gSyn = PagedDecisionInjectCore.PayloadSyntaxOk(pagePayload, out synWhy);
        Ok("P10.pagePayload-passes-element-separator-check", gSyn, "why=" + (synWhy ?? "-"));

        
        
        
        int basePanelItems = ParsedItems(zhPanel);
        Ok("E01.input-parses", basePanelItems == 19, "items=" + basePanelItems);
        Ok("E02.itemCount==parser",
            RootJson.ItemCount(zhPanel) == basePanelItems,
            "ItemCount=" + RootJson.ItemCount(zhPanel) + " parser=" + basePanelItems);
        Ok("E03.input-wellformed", RootJson.IsWellFormed(zhPanel), "");

        var hostPanel = new Host { Value = zhPanel };
        string caught1 = null;
        var plan1 = RunOne(hostPanel, PagedDecisionInjectCore.PanelRoot, panelMarker,
                           PagedDecisionInjectCore.TagPanel, panelPayload, nPanel, out caught1);

        Ok("E04.verdict==write", plan1 != null && plan1.Verdict == PdVerdict.Write,
            "verdict=" + (plan1 == null ? "(caught " + caught1 + ")" : plan1.Reason));
        Ok("E05.output-parses", TryParseOk(hostPanel.Value), "");
        Ok("E06.count==base+N",
            ParsedItems(hostPanel.Value) == basePanelItems + nPanel,
            "parsed=" + ParsedItems(hostPanel.Value) + " exp=" + (basePanelItems + nPanel));
        Ok("E07.ItemCount(OUT)==base+N",
            RootJson.ItemCount(hostPanel.Value) == RootJson.ItemCount(zhPanel) + nPanel,
            "ItemCount=" + RootJson.ItemCount(hostPanel.Value));
        Ok("E08.readback-ok", plan1 != null && plan1.ReadbackOk, "");
        Ok("E09.prefix-preserved", plan1 != null && plan1.PrefixPreserved, "");
        Ok("E10.trailing-preserved", plan1 != null && plan1.TrailingPreserved, "");

        
        var before = ParsedRawTexts(zhPanel);
        var after = ParsedRawTexts(hostPanel.Value);
        int sameCount = 0;
        int min = Math.Min(before.Count, basePanelItems);
        for (int i = 0; i < min; i++) if (before[i] == after[i]) sameCount++;
        Ok("E11.original-entries-byte-identical", sameCount == basePanelItems,
            "相同 " + sameCount + "/" + basePanelItems);

        
        Ok("E12.injected-entry-equals-payload",
            after.Count == basePanelItems + 1 && after[basePanelItems] == TrimArray(panelPayload),
            after.Count == basePanelItems + 1 ? "len=" + after[basePanelItems].Length : "count=" + after.Count);

        
        string afterFirst = hostPanel.Value;
        string caught2 = null;
        var plan2 = RunOne(hostPanel, PagedDecisionInjectCore.PanelRoot, panelMarker,
                           PagedDecisionInjectCore.TagPanel, panelPayload, nPanel, out caught2);
        Ok("E13.second-call==skip-already",
            plan2 != null && plan2.Verdict == PdVerdict.SkipAlready,
            "verdict=" + (plan2 == null ? "(caught " + caught2 + ")" : PagedDecisionInjectCore.VerdictText(plan2.Verdict)));
        Ok("E14.second-call-writes-nothing", hostPanel.Writes == 1, "writes=" + hostPanel.Writes);
        Ok("E15.second-call-string-identical",
            string.Equals(afterFirst, hostPanel.Value, StringComparison.Ordinal),
            "len " + afterFirst.Length + " vs " + hostPanel.Value.Length);
        Ok("E16.second-call-count-unchanged",
            ParsedItems(hostPanel.Value) == basePanelItems + nPanel,
            "parsed=" + ParsedItems(hostPanel.Value));

        
        int basePageItems = ParsedItems(zhPage);
        var hostPage = new Host { Value = zhPage };
        string caught3 = null;
        var planPage = RunOne(hostPage, PagedDecisionInjectCore.PageRoot, pageMarker,
                              PagedDecisionInjectCore.TagPage, pagePayload, nPage, out caught3);
        Ok("E17.page.verdict==write", planPage != null && planPage.Verdict == PdVerdict.Write,
            "verdict=" + (planPage == null ? "(caught " + caught3 + ")" : planPage.Reason));
        Ok("E18.page.count==base+N",
            ParsedItems(hostPage.Value) == basePageItems + nPage,
            "parsed=" + ParsedItems(hostPage.Value) + " exp=" + (basePageItems + nPage));
        Ok("E19.page.original-entries-identical",
            SameFirst(ParsedRawTexts(zhPage), ParsedRawTexts(hostPage.Value), basePageItems),
            "base=" + basePageItems);

        
        
        
        {
            
            var h = new Host { Value = "{\"items\":[{\"a\":1}" };
            string c = null;
            var p = RunOne(h, "X", TestMark, "x01", panelPayload, nPanel, out c);
            Ok("X01.corrupt-root-skipped",
                p != null && p.Verdict == PdVerdict.SkipCorrupt && h.Writes == 0 && h.Value == "{\"items\":[{\"a\":1}",
                "verdict=" + (p == null ? "(caught)" : p.Reason) + " writes=" + h.Writes);
        }
        {
            
            var h = new Host { Value = "" };
            string c = null;
            var p = RunOne(h, "X", TestMark, "x02", panelPayload, nPanel, out c);
            Ok("X02.empty-root-skipped",
                p != null && p.Verdict == PdVerdict.SkipRootNull && h.Writes == 0,
                "verdict=" + (p == null ? "(caught)" : p.Reason));
        }
        {
            
            
            
            
            string nested = "[" + panelPayload + "]";
            var h = new Host { Value = zhPanel };
            string c = null;
            var p = RunOne(h, "X", TestMark, "x03", nested, nPanel, out c);
            bool blocked = c != null || (p != null && (p.Verdict == PdVerdict.RollbackPayloadSyntax
                                                     || p.Verdict == PdVerdict.RollbackPayloadItemset
                                                     || p.Verdict == PdVerdict.RollbackOutput));
            Ok("X03.nested-payload-blocked",
                blocked && h.Writes == 0 && string.Equals(h.Value, zhPanel, StringComparison.Ordinal),
                "verdict=" + (p == null ? "caught:" + c : p.Reason) + " writes=" + h.Writes);
        }
        {
            
            string nested = "[" + panelPayload + "]";
            string kind = "(none)";
            try { RootJson.AppendItems(zhPanel, nested); }
            catch (Exception e) { kind = e.GetType().Name; }
            Ok("X08.AppendItems-throws-on-nested-payload", kind == "InvalidOperationException", "caught=" + kind);
        }
        {
            
            var h = new Host { Value = zhPanel };
            string c = null;
            var p = RunOne(h, "X", TestMark, "x04", panelPayload, nPanel + 1, out c);
            Ok("X04.payload-itemset-mismatch",
                p != null && p.Verdict == PdVerdict.RollbackPayloadItemset && h.Writes == 0,
                "verdict=" + (p == null ? "(caught)" : p.Reason));
        }
        {
            
            
            string glued = "[" + TrimArray(panelPayload) + TrimArray(panelPayload) + "]";
            var h = new Host { Value = zhPanel };
            string c = null;
            var p = RunOne(h, "X", TestMark, "x05", glued, 2, out c);
            Ok("X05.glued-payload-rolls-back",
                p != null && p.Verdict == PdVerdict.RollbackPayloadSyntax && h.Writes == 0,
                "verdict=" + (p == null ? "(caught " + c + ")" : p.Reason) + " writes=" + h.Writes
                + " | IsWellFormed(glued-array)=" + RootJson.IsWellFormed(glued));
        }
        {
            
            
            
            
            string glued = "[" + TrimArray(panelPayload) + TrimArray(panelPayload) + "]";
            string gluedRoot = "{\"items\":" + glued + "}";
            bool wf = RootJson.IsWellFormed(gluedRoot);
            string syn; bool synOk = PagedDecisionInjectCore.PayloadSyntaxOk(glued, out syn);
            Ok("X09.IsWellFormed-does-NOT-catch-glued", wf && !synOk,
                "IsWellFormed(写入后根)=" + wf + "（True ⇒ 确实是 A 层漏洞）"
                + " / PayloadSyntaxOk=" + synOk + " why=" + (syn ?? "-"));
        }
        {
            
            var h = new Host { Value = "{\"items\":[]}" };
            string c = null;
            var p = RunOne(h, "X", TestMark, "x06", panelPayload, nPanel, out c);
            bool parses = false;
            try { parses = ParsedItems(h.Value) == nPanel; } catch { }
            Ok("X06.empty-array-root-gets-first-item",
                p != null && p.Verdict == PdVerdict.Write && parses,
                "verdict=" + (p == null ? "(caught " + c + ")" : p.Reason) + " parsed=" + TryParsed(h.Value));
        }
        {
            
            var h = new Host { Value = zhPanel.Replace("\"Notes\": \"\"", "\"Notes\": \"" + panelMarker + "\"") };
            string c = null;
            var p = RunOne(h, "X", panelMarker, "x07", panelPayload, nPanel, out c);
            Ok("X07.marker-spoof-skips",
                p != null && p.Verdict == PdVerdict.SkipAlready && h.Writes == 0,
                "verdict=" + (p == null ? "(caught " + c + ")" : p.Reason) + " writes=" + h.Writes);
        }

        
        
        
        string assume = PagedDecisionInjectCore.OptionsAssumption(
            PagedDecisionInjectCore.PageName, PagedDecisionContent.ProbeOptions,
            zhOpt, RootJson.ItemCount(zhOpt));

        Ok("O01.assume-has-page-name",
            assume.IndexOf(PagedDecisionInjectCore.PageName, StringComparison.Ordinal) >= 0,
            PagedDecisionInjectCore.PageName);
        bool allNames = true;
        foreach (var n in PagedDecisionContent.ProbeOptions)
            allNames &= assume.IndexOf(n, StringComparison.Ordinal) >= 0;
        Ok("O02.assume-has-all-option-names", allNames, "n=" + PagedDecisionContent.ProbeOptions.Length);
        Ok("O03.assume-has-hypothesis-wording",
            assume.IndexOf("假设", StringComparison.Ordinal) >= 0
            && assume.IndexOf("若面板出现但按钮不出现", StringComparison.Ordinal) >= 0,
            "");
        Ok("O04.assume-resolved-3-of-3",
            assume.IndexOf("resolvedSTR=3/3", StringComparison.Ordinal) >= 0,
            Extract(assume, "resolvedSTR="));
        Ok("O05.assume-reports-option-table-size",
            assume.IndexOf("optionTableItems=" + RootJson.ItemCount(zhOpt), StringComparison.Ordinal) >= 0,
            "optionTableItems=" + RootJson.ItemCount(zhOpt));

        
        
        
        int zhOptItems = ParsedItems(zhOpt), enOptItems = ParsedItems(enOpt);
        Ok("F01.option-families-differ", zhOptItems != enOptItems,
            "ZH=" + zhOptItems + " EN=" + enOptItems);

        int enBase = ParsedItems(enPanel);
        var hostEn = new Host { Value = enPanel };
        string cEn = null;
        var planEn = RunOne(hostEn, PagedDecisionInjectCore.PanelRoot, panelMarker,
                            PagedDecisionInjectCore.TagPanel, panelPayload, nPanel, out cEn);
        Ok("F02.other-family-injects-independently",
            planEn != null && planEn.Verdict == PdVerdict.Write
            && ParsedItems(hostEn.Value) == enBase + nPanel,
            "verdict=" + (planEn == null ? "(caught " + cEn + ")" : planEn.Reason)
            + " base=" + enBase + " parsed=" + TryParsed(hostEn.Value));

        
        
        
        string line = PagedDecisionInjectCore.LogLine(plan1);
        Ok("L01.log-has-root", line.IndexOf("root=" + PagedDecisionInjectCore.PanelRoot, StringComparison.Ordinal) >= 0, "");
        Ok("L02.log-has-owner", line.IndexOf("owner=OI", StringComparison.Ordinal) >= 0, "");
        Ok("L03.log-has-verdict-inject", line.IndexOf("verdict=inject", StringComparison.Ordinal) >= 0, "");
        Ok("L04.log-has-delta", line.IndexOf("+" + nPanel, StringComparison.Ordinal) >= 0, "");
        Ok("L05.log-ok-true", line.IndexOf("ok=True", StringComparison.Ordinal) >= 0, "");
        Console.WriteLine("   样例注入行: " + line);
        Console.WriteLine("   样例可诊断行: " + assume);

        
        
        try
        {
            string outDir = Path.Combine(ws, "_tmp_d5");
            Directory.CreateDirectory(outDir);
            File.WriteAllText(Path.Combine(outDir, "paged-lines.txt"),
                "== 注入成功行 ==\r\n" + line + "\r\n\r\n== Options 假设可诊断行 ==\r\n" + assume + "\r\n",
                new UTF8Encoding(false));
        }
        catch (Exception e) { Console.WriteLine("   (调试行落盘失败: " + e.GetType().Name + ")"); }

        return Summary();
    }

    
    private static int Summary()
    {
        Console.WriteLine("SUMMARY checks=" + _checks + " failed=" + _failed);
        return _failed == 0 ? 0 : 1;
    }

    private static bool TryParseOk(string json)
    {
        try { using (var d = JsonDocument.Parse(json)) { return true; } }
        catch { return false; }
    }

    private static string TryParsed(string json)
    {
        try { return ParsedItems(json).ToString(); } catch { return "(unparsable)"; }
    }

    private static bool SameFirst(List<string> a, List<string> b, int n)
    {
        if (a.Count < n || b.Count < n) return false;
        for (int i = 0; i < n; i++) if (a[i] != b[i]) return false;
        return true;
    }

    
    private static string TrimArray(string elementArray)
    {
        string t = elementArray.Trim();
        if (t.Length >= 2 && t[0] == '[' && t[t.Length - 1] == ']') return t.Substring(1, t.Length - 2);
        return t;
    }

    private static string Extract(string s, string key)
    {
        int i = s.IndexOf(key, StringComparison.Ordinal);
        if (i < 0) return "(none)";
        int j = i + key.Length;
        var sb = new StringBuilder();
        while (j < s.Length && sb.Length < 24 && s[j] != ' ' && s[j] != '|') { sb.Append(s[j]); j++; }
        return key + sb;
    }

    
    private static string ResolveWorkspace(string[] args)
    {
        if (args != null && args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            return Path.GetFullPath(args[0]);

        var d = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 8 && d != null; i++)
        {
            try
            {
                if (Directory.Exists(Path.Combine(d.FullName, "Oikonomia", "src", "Oikonomia")))
                    return d.FullName;
            }
            catch { }
            d = d.Parent;
        }
        return null;
    }
}
