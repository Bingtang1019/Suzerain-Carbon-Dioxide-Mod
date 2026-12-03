











using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Oikonomia.PagedDecision;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);

        var outDir = args.Length > 0 && !string.IsNullOrWhiteSpace(args[0])
            ? args[0]
            : Path.Combine(Directory.GetCurrentDirectory(), "Oikonomia", "_out", "pageddecision");
        Directory.CreateDirectory(outDir);

        var report = new StringBuilder();
        int errors = 0;

        
        var disjoint = PagedDecisionContract.MarkersAreDisjoint();
        report.AppendLine("ASSERT markers-disjoint = " + (disjoint ? "PASS" : "FAIL")
                          + "  (PanelMarker='" + PagedDecisionContract.PanelMarker
                          + "' PageMarker='" + PagedDecisionContract.PageMarker + "')");
        if (!disjoint) errors++;

        
        var errs = PagedDecisionContent.Validate(null, null, null);
        report.AppendLine("ASSERT validate-errors = " + errs.Count);
        foreach (var e in errs)
        {
            errors++;
            Console.Error.WriteLine("VALIDATION-ERROR: " + e);
            report.AppendLine("VALIDATION-ERROR: " + e);
        }

        
        var panelItems = PagedDecisionContent.BuildPanelItems();
        var pageItems = PagedDecisionContent.BuildPageItems();
        var panelDoc = PagedDecisionContent.BuildPanelDocument();
        var pageDoc = PagedDecisionContent.BuildPageDocument();

        Write(outDir, "panel-items.json", panelItems);
        Write(outDir, "page-items.json", pageItems);
        Write(outDir, "panel-document.json", panelDoc);
        Write(outDir, "page-document.json", pageDoc);

        
        Section(report, "PANEL element keys", PagedDecisionModel.ObjectKeys(StripArray(panelItems)));
        foreach (var nested in NestedObjects(panelItems))
            Section(report, "PANEL ." + nested.Key + " keys", PagedDecisionModel.ObjectKeys(nested.Value));

        Section(report, "PAGE element keys", PagedDecisionModel.ObjectKeys(StripArray(pageItems)));
        foreach (var nested in NestedObjects(pageItems))
            Section(report, "PAGE ." + nested.Key + " keys", PagedDecisionModel.ObjectKeys(nested.Value));

        
        var panels = PagedDecisionContent.Panels();
        var pages = PagedDecisionContent.Pages();
        foreach (var p in panels)
            report.AppendLine("ID panel '" + p.NameInDatabase + "' = "
                              + (string.IsNullOrWhiteSpace(p.Id) ? PagedDecisionIds.ForPanel(p.NameInDatabase) : p.Id));
        foreach (var p in pages)
            report.AppendLine("ID page  '" + p.NameInDatabase + "' = "
                              + (string.IsNullOrWhiteSpace(p.Id) ? PagedDecisionIds.ForPage(p.NameInDatabase) : p.Id));
        foreach (var p in panels)
            report.AppendLine("REF panel '" + p.NameInDatabase + "'.Pages = [" + string.Join(", ", p.Pages.ToArray()) + "]");
        foreach (var p in pages)
            report.AppendLine("REF page  '" + p.NameInDatabase + "'.Options = [" + string.Join(", ", p.Options.ToArray()) + "]"
                              + "  ImagePath='" + p.ImagePath + "'");

        
        var idA = PagedDecisionIds.ForPanel(PagedDecisionContent.PanelName);
        var idB = PagedDecisionIds.ForPanel(PagedDecisionContent.PanelName);
        report.AppendLine("ASSERT id-stability = " + (idA == idB ? "PASS" : "FAIL") + "  (" + idA + ")");
        if (idA != idB) errors++;

        var pgA = PagedDecisionIds.ForPage(PagedDecisionContent.PageName);
        var pgB = PagedDecisionIds.ForPage(PagedDecisionContent.PageName);
        report.AppendLine("ASSERT id-stability-page = " + (pgA == pgB ? "PASS" : "FAIL") + "  (" + pgA + ")");
        if (pgA != pgB) errors++;

        report.AppendLine("RESULT errors=" + errors);
        Write(outDir, "harness-report.txt", report.ToString());

        Console.WriteLine(report.ToString());
        Console.WriteLine("OUT_DIR=" + Path.GetFullPath(outDir));
        return errors == 0 ? 0 : 2;
    }

    private static void Write(string dir, string name, string text)
    {
        File.WriteAllText(Path.Combine(dir, name), text, new UTF8Encoding(false));
    }

    private static void Section(StringBuilder sb, string title, List<string> keys)
    {
        sb.AppendLine("KEYSET " + title + " (" + keys.Count + ") = " + string.Join(", ", keys.ToArray()));
    }

    
    private static string StripArray(string itemsJson)
    {
        var s = itemsJson.Trim();
        if (s.Length >= 2 && s[0] == '[') s = s.Substring(1, s.Length - 2);
        return s;
    }

    



    private static List<KeyValuePair<string, string>> NestedObjects(string itemsJson)
    {
        var result = new List<KeyValuePair<string, string>>();
        var s = itemsJson;
        int i = 0;
        while (i < s.Length)
        {
            if (s[i] != '"') { i++; continue; }
            int keyStart = i + 1;
            int j = keyStart;
            while (j < s.Length && s[j] != '"') { if (s[j] == '\\') j++; j++; }
            var key = s.Substring(keyStart, j - keyStart);
            int k = j + 1;
            while (k < s.Length && (s[k] == ' ' || s[k] == ':')) k++;
            if (k < s.Length && s[k] == '{')
            {
                int end = MatchBrace(s, k);
                if (end > k) result.Add(new KeyValuePair<string, string>(key, s.Substring(k, end - k + 1)));
                i = end + 1;
            }
            else i = j + 1;
        }
        return result;
    }

    private static int MatchBrace(string s, int start)
    {
        int depth = 0; bool inStr = false; bool esc = false;
        for (int i = start; i < s.Length; i++)
        {
            char c = s[i];
            if (inStr)
            {
                if (esc) esc = false;
                else if (c == '\\') esc = true;
                else if (c == '"') inStr = false;
            }
            else
            {
                if (c == '"') inStr = true;
                else if (c == '{') depth++;
                else if (c == '}') { depth--; if (depth == 0) return i; }
            }
        }
        return -1;
    }
}
