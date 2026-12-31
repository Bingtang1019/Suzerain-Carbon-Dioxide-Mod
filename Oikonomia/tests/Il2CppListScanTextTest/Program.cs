












using System;
using System.IO;
using System.Text;

internal static class Program
{
    private static int _pass, _fail;

    private static string FindOikonomiaSrc()
    {
        string d = AppContext.BaseDirectory;
        for (int i = 0; i < 12 && !string.IsNullOrEmpty(d); i++)
        {
            string cand = Path.Combine(d, "src", "Oikonomia");
            if (File.Exists(Path.Combine(cand, "Oikonomia.csproj"))) return cand + "\\";
            string p = Path.GetDirectoryName(d.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (string.IsNullOrEmpty(p) || p == d) break;
            d = p;
        }
        return Path.Combine("src", "Oikonomia") + "\\";
    }

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static int CountOf(string hay, string needle)
    {
        if (string.IsNullOrEmpty(hay) || string.IsNullOrEmpty(needle)) return 0;
        int n = 0, i = 0;
        while ((i = hay.IndexOf(needle, i, StringComparison.Ordinal)) >= 0) { n++; i += needle.Length; }
        return n;
    }

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string root = (args != null && args.Length > 0 && !string.IsNullOrEmpty(args[0]))
            ? args[0]
            : FindOikonomiaSrc();
        if (!root.EndsWith("\\")) root += "\\";
        Console.WriteLine("═══ Il2CppListScanTextTest（`as IEnumerable` 恒 null · 源码文本断言）═══");
        Console.WriteLine("src 目录 = " + root);
        Console.WriteLine("");

        string cp = root + "CompanyProbe.cs";
        string fr = root + "FullRunProbe.cs";

        
        Console.WriteLine("── A/B 目标文件：剥注释与字符串之后数 ──");
        if (!File.Exists(cp)) { Check(false, "A0 读不到 CompanyProbe.cs", cp); }
        else
        {
            string code = StripCommentsAndStrings(File.ReadAllText(cp));
            int asCast = CountOf(code, "as System.Collections.IEnumerable") + CountOf(code, "as IEnumerable");
            Check(asCast == 0, "A1 CompanyProbe.cs 正文里**没有** `as (System.Collections.)IEnumerable`",
                "命中=" + asCast);
            int scan = CountOf(code, "Il2CppListScan.Items(");
            Check(scan >= 1, "A2 CompanyProbe.cs 走 `Il2CppListScan.Items(`（在 `EnumResponses` 助手里）",
                "命中=" + scan);
            int enumCalls = CountOf(code, "EnumResponses(");
            Check(enumCalls >= 2, "A2b CompanyProbe.cs 的两处 `responses` 枚举都改走 `EnumResponses`（Post_MenuNode + Post_DumpMenu）",
                "命中=" + enumCalls);
            Check(code.IndexOf("Post_MenuNode", StringComparison.Ordinal) >= 0
                  && code.IndexOf("Post_DumpMenu", StringComparison.Ordinal) >= 0,
                "A3 阳性对照：剥离逻辑没把这两个方法的代码剥掉");
            
            Check(code.IndexOf("既无 int 索引器", StringComparison.Ordinal) < 0,
                "A4 阳性对照：字符串字面量被剥掉了（Warning 文案不在 code 里）");
        }

        if (!File.Exists(fr)) { Check(false, "B0 读不到 FullRunProbe.cs", fr); }
        else
        {
            string code = StripCommentsAndStrings(File.ReadAllText(fr));
            int asCast = CountOf(code, "as System.Collections.IEnumerable") + CountOf(code, "as IEnumerable");
            Check(asCast == 0, "B1 FullRunProbe.cs 正文里**没有** `as (System.Collections.)IEnumerable`",
                "命中=" + asCast);
            int scan = CountOf(code, "Il2CppListScan.Items(");
            Check(scan >= 1, "B2 FullRunProbe.cs 的 Json.Write 加了 il2cpp List 腿（`Il2CppListScan.Items(`）",
                "命中=" + scan);
            int isLeg = CountOf(code, "is System.Collections.IEnumerable");
            Check(isLeg >= 1, "B3 ★ `is System.Collections.IEnumerable` 那条腿**仍在**"
                + "（通用 writer 不许被改成只认 List —— 数组/字典/托管 List 还靠它）", "命中=" + isLeg);
            Check(code.IndexOf("Json", StringComparison.Ordinal) >= 0
                  && code.IndexOf("Convert.ToString", StringComparison.Ordinal) >= 0,
                "B4 阳性对照：剥离逻辑没把 Json.Write 的代码剥掉");
        }

        
        Console.WriteLine("");
        Console.WriteLine("── D 全仓扫描：`as (System.Collections.)IEnumerable` 的残留清单 ──");
        try
        {
            var files = Directory.GetFiles(root, "*.cs");
            int total = 0;
            var detail = new StringBuilder();
            for (int i = 0; i < files.Length; i++)
            {
                string name = Path.GetFileName(files[i]);
                string code;
                try { code = StripCommentsAndStrings(File.ReadAllText(files[i])); } catch { continue; }
                int n = CountOf(code, "as System.Collections.IEnumerable") + CountOf(code, "as IEnumerable");
                if (n == 0) continue;
                total += n;
                detail.Append(name).Append('=').Append(n).Append(' ');
                
                
                
                if (string.Equals(name, "OurBillsCore.cs", StringComparison.Ordinal))
                    Check(n == 1, "D1 OurBillsCore.cs 只剩 1 条**有意的**降级腿（Il2CppListScan.Items 内）", "命中=" + n);
                else if (string.Equals(name, "NewsIndexFix.cs", StringComparison.Ordinal))
                    Check(n == 1, "D1b NewsIndexFix.cs 只剩 1 条**有意的**降级腿（无 int 索引器才走，失败会 Warn）", "命中=" + n);
                else
                    Check(false, "D2 ★ " + name + " 里仍有 `as … IEnumerable`（il2cpp List 上是恒 null 的写法）",
                        "命中=" + n);
            }
            Check(total <= 2, "D3 全仓 `as … IEnumerable` 总数 ≤ 2（只剩两处有意的降级腿）",
                "总数=" + total + " ｜ " + detail.ToString().Trim());
        }
        catch (Exception e)
        {
            Check(false, "D0 全仓扫描异常", e.GetType().Name + ": " + e.Message);
        }

        Console.WriteLine("");
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        return _fail == 0 ? 0 : 1;
    }

    


    private static string StripCommentsAndStrings(string src)
    {
        if (string.IsNullOrEmpty(src)) return "";
        var sb = new StringBuilder(src.Length);
        int i = 0, n = src.Length;
        while (i < n)
        {
            char c = src[i];
            if (c == '/' && i + 1 < n && src[i + 1] == '/')            
            {
                i += 2;
                while (i < n && src[i] != '\n') i++;
                continue;
            }
            if (c == '/' && i + 1 < n && src[i + 1] == '*')            
            {
                i += 2;
                while (i + 1 < n && !(src[i] == '*' && src[i + 1] == '/')) i++;
                i = Math.Min(n, i + 2);
                continue;
            }
            if (c == '@' && i + 1 < n && src[i + 1] == '"')            
            {
                i += 2;
                while (i < n)
                {
                    if (src[i] == '"')
                    {
                        if (i + 1 < n && src[i + 1] == '"') { i += 2; continue; }
                        i++; break;
                    }
                    i++;
                }
                continue;
            }
            if (c == '"' || c == '\'')                                  
            {
                char q = c; i++;
                while (i < n)
                {
                    if (src[i] == '\\') { i += 2; continue; }
                    if (src[i] == q) { i++; break; }
                    i++;
                }
                continue;
            }
            sb.Append(c);
            i++;
        }
        return sb.ToString();
    }
}
