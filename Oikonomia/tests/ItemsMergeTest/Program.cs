









using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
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

    
    private static int JsonItemsCount(string json)
    {
        if (json == null) return -1;
        try
        {
            using var d = JsonDocument.Parse(json);
            if (d.RootElement.ValueKind != JsonValueKind.Object) return -1;
            JsonElement items;
            if (!d.RootElement.TryGetProperty("items", out items)) return -1;
            if (items.ValueKind != JsonValueKind.Array) return -1;
            return items.GetArrayLength();
        }
        catch { return -1; }
    }

    
    private static List<string> JsonItemsRaw(string json)
    {
        var list = new List<string>();
        if (json == null) return list;
        using var d = JsonDocument.Parse(json);
        foreach (var e in d.RootElement.GetProperty("items").EnumerateArray())
            list.Add(e.GetRawText());
        return list;
    }

    private static int Main()
    {
        
        
        
        
        Console.WriteLine("═══ ① 核心判据：3 条原文 + 1 条我们的 ⇒ 4 条，前 3 条逐字不变 ═══");

        string original3 =
            "{\r\n" +
            "  \"items\": [\r\n" +
            "    { \"Id\": \"0x01\", \"NameInDatabase\": \"Vanilla_A\", \"Text\": \"中文 a\\\",] } , b\" },\r\n" +
            "    { \"Id\": \"0x02\", \"NameInDatabase\": \"Vanilla_B\", \"N\": 2 },\r\n" +
            "    { \"Id\": \"0x03\", \"NameInDatabase\": \"Vanilla_C\", \"Arr\": [1, 2, 3] }\r\n" +
            "  ],\r\n" +
            "  \"Note\": \"danger ] and } here\"\r\n" +
            "}\r\n";
        string ourEntry = "{ \"Id\": \"0x04\", \"NameInDatabase\": \"OI_New\", \"Marker\": \"OI_UNIT_MARK\" }";

        var r = ItemsMerge.Append(original3, ourEntry);
        Check(r.Ok, "合并成功", r.Why ?? "");
        Check(r.ItemsBefore == 3, "合并前 items=3", "实际 " + r.ItemsBefore);
        Check(r.ItemsAfter == 4, "合并后 items=4", "实际 " + r.ItemsAfter);
        Check(r.Added == 1, "追加条目数=1", "实际 " + r.Added);
        Check(r.PrefixPreserved, "原文前缀（items 的 ']' 之前）逐字保留");
        Check(r.SuffixPreserved, "原文后缀（自 ']' 起，含 CRLF 与 Note 字段）逐字保留");
        Check(r.OriginalPreserved, "原文整体逐字保留（前缀+后缀+条目数三项合计）", r.ToString());

        
        var before = ItemsMerge.GetItems(original3);
        var after = ItemsMerge.GetItems(r.Merged);
        Check(before.Count == 3, "切片：原文 3 条", "实际 " + before.Count);
        Check(after.Count == 4, "切片：结果 4 条", "实际 " + after.Count);
        int same = 0;
        for (int i = 0; i < Math.Min(before.Count, after.Count); i++)
            if (string.Equals(before[i], after[i], StringComparison.Ordinal)) same++;
        Check(same == 3, "前 3 条与原文**逐字相同（Ordinal 逐字节）**", "相同 " + same + "/3");
        Check(before.Count > 0 && after.Count > 3
              && after[3].Trim() == ourEntry, "第 4 条 = 我们追加的那一条（逐字）");
        Check(r.Merged != null && r.Merged.Contains("OI_UNIT_MARK"), "结果里含 marker");

        
        Check(JsonItemsCount(r.Merged) == 4, "真相库(System.Text.Json)解析：items=4",
              "实际 " + JsonItemsCount(r.Merged));
        var jsonBefore = JsonItemsRaw(original3);
        var jsonAfter = JsonItemsRaw(r.Merged);
        bool deepSame = jsonBefore.Count == 3 && jsonAfter.Count == 4;
        for (int i = 0; deepSame && i < 3; i++) deepSame = jsonBefore[i] == jsonAfter[i];
        Check(deepSame, "真相库同样判定：前 3 条元素文本逐字不变");
        Check(r.Merged.Contains("\"Note\": \"danger ] and } here\""),
              "items 之后的含 ']' 字段没被动过（旧实现 LastIndexOf(']') 会在这里错位）");
        Check(r.Merged.EndsWith("}\r\n", StringComparison.Ordinal),
              "文件尾 CRLF 被保留（旧实现 TrimEnd 会吃掉）");

        
        
        
        Console.WriteLine("═══ ② 幂等：结果里 marker 可检出（下一次 GetJson 据此跳过）═══");
        Check(r.Merged.IndexOf("OI_UNIT_MARK", StringComparison.Ordinal) >= 0,
              "结果的 indexOf(marker) >= 0 —— 幂等判定有依据");

        var r2 = ItemsMerge.Append(r.Merged, ourEntry);
        Check(r2.Ok && r2.ItemsBefore == 4 && r2.ItemsAfter == 5,
              "（对照）若上层不判幂等而硬拼，会变成 5 条 —— 说明幂等闸必须由调用方按 marker 把关",
              r2.ToString());

        
        
        
        Console.WriteLine("═══ ③ 方括号契约 ═══");
        string bare = "{\"items\":[{\"Id\":\"a\"}]}";
        string bracketed = "[" + ourEntry + "]";

        var rb = ItemsMerge.Append(bare, bracketed);
        Check(rb.Ok && rb.Normalized, "元素数组文本 \"[… ]\" ⇒ 剥一层（Normalized=true）");
        Check(rb.Ok && ItemsMerge.CountItems(rb.Merged) == 2, "剥一层后 items=2（不是嵌套数组）",
              "实际 " + (rb.Ok ? ItemsMerge.CountItems(rb.Merged).ToString() : "null"));
        Check(rb.Ok && !rb.Merged.Contains("[["), "结果全文无 \"[[\"");
        Check(rb.Ok && JsonItemsCount(rb.Merged) == 2, "真相库：items 元素仍是 2 个 Object");

        var rd = ItemsMerge.Append(bare, "[[" + ourEntry + "]]");
        Check(!rd.Ok && rd.Why == ItemsMerge.WhyDoubleWrapped,
              "双层 [[…]] ⇒ 拒绝，why=double-wrapped entries", rd.Why ?? "<null>");

        
        
        
        Console.WriteLine("═══ ④ 空根 / 空载荷 / 坏形状 ═══");
        var re = ItemsMerge.Append("{\"items\":[]}", bracketed);
        Check(re.Ok && re.Merged == "{\"items\":[" + ourEntry + "]}",
              "空 items 根 ⇒ 恰好 {\"items\":[…]}`，无前导逗号", re.Merged ?? "<null>");
        Check(re.Ok && JsonItemsCount(re.Merged) == 1, "空 items 根 ⇒ 真相库 items=1");

        var re2 = ItemsMerge.Append("{\"items\": [  ] }", ourEntry);
        Check(re2.Ok && ItemsMerge.CountItems(re2.Merged) == 1 && !re2.Merged.Contains(",{"),
              "items 内只有空白 ⇒ 也不插前导逗号", re2.Merged ?? "<null>");

        var rn0 = ItemsMerge.Append(null, ourEntry);
        Check(!rn0.Ok && rn0.Why == ItemsMerge.WhyEmpty, "原文为 null ⇒ why=empty", rn0.Why ?? "<null>");
        var rn1 = ItemsMerge.Append("", ourEntry);
        Check(!rn1.Ok && rn1.Why == ItemsMerge.WhyEmpty, "原文为空串 ⇒ why=empty", rn1.Why ?? "<null>");

        var rn2 = ItemsMerge.Append(bare, "[]");
        Check(!rn2.Ok && rn2.Why == ItemsMerge.WhyEmptyEntries, "\"[]\" ⇒ why=empty entries", rn2.Why ?? "<null>");
        var rn3 = ItemsMerge.Append(bare, "   ");
        Check(!rn3.Ok && rn3.Why == ItemsMerge.WhyEmptyEntries, "空白 ⇒ why=empty entries", rn3.Why ?? "<null>");
        var rn4 = ItemsMerge.Append(bare, null);
        Check(!rn4.Ok && rn4.Why == ItemsMerge.WhyEmptyEntries, "null 载荷 ⇒ why=empty entries", rn4.Why ?? "<null>");

        var rbad = ItemsMerge.Append("[1,2,3", ourEntry);
        Check(!rbad.Ok && rbad.Why == ItemsMerge.WhyNoItemsArray, "未闭合根 ⇒ why=no items array", rbad.Why ?? "<null>");
        var rbad2 = ItemsMerge.Append("{\"rows\":[]}", ourEntry);
        Check(!rbad2.Ok && rbad2.Why == ItemsMerge.WhyNoItemsArray, "没有 items 键 ⇒ why=no items array", rbad2.Why ?? "<null>");
        var rbad3 = ItemsMerge.Append("{\"items\":{}}", ourEntry);
        Check(!rbad3.Ok && rbad3.Why == ItemsMerge.WhyNoItemsArray, "items 不是数组 ⇒ why=no items array", rbad3.Why ?? "<null>");

        
        
        
        Console.WriteLine("═══ ⑤ 扫描器抗欺骗（字符串里的 ']' '\"' ',' 不算结构）═══");
        string tricky = "{\"items\":[{\"Text\":\"a\\\",]b\",\"Id\":\"x\"}]}";
        var rt = ItemsMerge.Append(tricky, "{\"Id\":\"y\"}");
        Check(rt.Ok && rt.ItemsBefore == 1 && rt.ItemsAfter == 2, "字符串内含 \\\" 与 ] ⇒ 仍是 1→2", rt.ToString());
        Check(rt.Ok && JsonItemsCount(rt.Merged) == 2, "真相库确认结果合法且 items=2");

        string nestedKey = "{\"items\":[{\"items\":[{\"z\":1}],\"Id\":\"x\"}]}";
        var rk = ItemsMerge.Append(nestedKey, "{\"Id\":\"y\"}");
        Check(rk.Ok && rk.ItemsBefore == 1 && rk.ItemsAfter == 2,
              "元素内部也有 items 键 ⇒ 不能把**内层**当根", rk.ToString());

        
        
        
        Console.WriteLine("═══ ⑥ 一次追加多条 ═══");
        string two = "{\"Id\":\"p1\"},{\"Id\":\"p2\"}";
        var r2e = ItemsMerge.Append(bare, two);
        Check(r2e.Ok && r2e.Added == 2 && r2e.ItemsAfter == 3, "2 条一起追加 ⇒ 1→3 added=2", r2e.ToString());
        Check(r2e.Ok && JsonItemsCount(r2e.Merged) == 3, "真相库确认 items=3");

        
        
        
        Console.WriteLine("═══ ⑦ 真实 4.0.0 表 JSON（离线，来自 bundle 解包样本）═══");
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Desktop", "Suzerain", "archive", "_probe", "veins-tables");
        string realEntry = "{\"Id\":\"0x010000CA00FFFFFF\",\"NameInDatabase\":\"OI_ITEMS_MERGE_PROBE\"}";
        if (!Directory.Exists(dir))
        {
            Console.WriteLine("  SKIP  未找到 " + dir + "（无真实表样本，跳过）");
        }
        else
        {
            var files = Directory.GetFiles(dir, "*.json");
            Array.Sort(files, StringComparer.Ordinal);
            if (files.Length == 0) Console.WriteLine("  SKIP  目录里没有 *.json");
            foreach (var f in files)
            {
                string table = Path.GetFileNameWithoutExtension(f);
                string raw = File.ReadAllText(f);
                int n0 = ItemsMerge.CountItems(raw);
                int j0 = JsonItemsCount(raw);
                Check(n0 >= 0 && n0 == j0, "[真实] " + table + " 原文 items=" + n0 + "（真相库一致）",
                      "扫描器 " + n0 + " / 真相库 " + j0);

                var rr = ItemsMerge.Append(raw, realEntry);
                Check(rr.Ok, "[真实] " + table + " 合并成功", rr.Why ?? "");
                if (!rr.Ok) continue;
                Check(rr.ItemsBefore == n0 && rr.ItemsAfter == n0 + 1,
                      "[真实] " + table + " items " + n0 + " -> " + (n0 + 1),
                      "实际 " + rr.ItemsBefore + " -> " + rr.ItemsAfter);
                Check(rr.OriginalPreserved, "[真实] " + table + " 原文逐字保留");
                Check(JsonItemsCount(rr.Merged) == n0 + 1,
                      "[真实] " + table + " 结果仍是合法 JSON 且 items=" + (n0 + 1),
                      "真相库 " + JsonItemsCount(rr.Merged));

                var b = ItemsMerge.GetItems(raw);
                var a = ItemsMerge.GetItems(rr.Merged);
                int eq = 0;
                for (int i = 0; i < Math.Min(b.Count, a.Count); i++)
                    if (string.Equals(b[i], a[i], StringComparison.Ordinal)) eq++;
                Check(eq == n0, "[真实] " + table + " 原有 " + n0 + " 条逐字不变", "相同 " + eq + "/" + n0);
            }
        }

        
        Console.WriteLine();
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        if (_fail == 0) Console.WriteLine("结论：合并函数在离线可证范围内成立 —— "
            + "原文条目逐字保留、我们的条目追加在末尾、结果仍是合法 JSON。"
            + "游戏是否读这段文本 = 真机验证（不在本工程能力内）。");
        return _fail == 0 ? 0 : 1;
    }
}
