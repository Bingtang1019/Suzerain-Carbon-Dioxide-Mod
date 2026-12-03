using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Oikonomia.Probe.Tests
{
    














    internal static class Program
    {
        private static int _pass, _fail;

        
        private static readonly string[] Flags =
            { "P1", "P1B", "P2", "P3", "P4", "P4C", "P4D", "P4E", "P5", "P5B" };

        




        private static readonly Dictionary<string, string[]> ExpectedGates =
            new Dictionary<string, string[]>
            {
                { "Pre_Initialize",          new[] { "P1", "P5" } },          
                { "Post_FilterWIP",          new[] { "P1", "P2", "P3" } },    
                { "Pre_LdftaCount",          new[] { "P1B" } },               
                { "Pre_LoadData",            new[] { "P2", "P3" } },          
                { "Post_EnableDecision",     new[] { "P4" } },                
                { "Post_TryProcessDecision", new[] { "P4" } },                
                { "Post_EvaluateCurrentStep",new[] { "P4C" } },               
                { "Post_PanelSetup",         new[] { "P4D" } },               
                { "Post_LuaRun",             new[] { "P4E" } },               
                { "Post_TextAssetText",      new[] { "P5B" } },               
            };

        private static int Main(string[] argv)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string root = FindRepoRoot(argv);

            Console.WriteLine("================================================================");
            Console.WriteLine("OI.Probe.Tests —— 决策探针离线验收");
            Console.WriteLine("  仓库根      : " + root);
            Console.WriteLine("  配置文件    : " + Path.Combine(root, @"_handoff\探针-开关块-default-off-20261119.json"));
            Console.WriteLine("  探针源码    : " + Path.Combine(root, @"Oikonomia\src\OI.Probe\ProbeDecision.cs"));
            Console.WriteLine("================================================================");
            Console.WriteLine();

            GroupA_CfgParsing(root);
            Console.WriteLine();
            GroupB_DefaultOffGate(root);

            Console.WriteLine();
            Console.WriteLine("================================================================");
            Console.WriteLine("汇总：" + _pass + " PASS / " + _fail + " FAIL");
            Console.WriteLine("================================================================");
            return _fail == 0 ? 0 : 1;
        }

        
        
        

        private static void GroupA_CfgParsing(string root)
        {
            Console.WriteLine("── A 组：开关解析（ProbeDecisionCfg.Parse，同源编译）──────────────");

            
            string dfltPath = Path.Combine(root, @"_handoff\探针-开关块-default-off-20261119.json");
            if (File.Exists(dfltPath))
            {
                var c = ProbeDecisionCfg.Parse(File.ReadAllText(dfltPath));
                Check("A1 default-off 真文件 → 10 个开关全 false",
                      c.AllOff && BoolAll(c, false),
                      c.Summary());
                Check("A1b default-off → P3 惰性档 turn=-1 step=-1 prio=-1",
                      c.P3Turn == -1 && c.P3Step == -1 && c.P3Priority == -1 && c.P3Lazy,
                      "turn=" + c.P3Turn + " step=" + c.P3Step + " prio=" + c.P3Priority);
                Check("A1c default-off → 哨兵 = 零宽空格 + OI_SENT_DP（11 字符，首字符 U+200B）",
                      c.P2Marker.Length == 11 && c.P2Marker[0] == '\u200b' && c.P2Marker == "\u200bOI_SENT_DP",
                      "len=" + c.P2Marker.Length + " hex=" + Hex(c.P2Marker));
            }
            else
            {
                Check("A1 default-off 真文件存在", false, "找不到 " + dfltPath);
            }

            
            Check("A2 空字符串 → 全关（缺键 = 默认值）", ProbeDecisionCfg.Parse("").AllOff, "");
            Check("A2b null → 全关（不抛）", ProbeDecisionCfg.Parse(null).AllOff, "");

            
            string allTrue =
                "{ \"probeP1\": true, \"probeP1b\": true, \"probeP2\": true, \"probeP3\": true,"
                + " \"probeP4\": true, \"probeP4c\": true, \"probeP4d\": true, \"probeP4e\": true,"
                + " \"probeP5\": true, \"probeP5b\": true,"
                + " \"probeP3Turn\": -1, \"probeP3Step\": -1, \"probeP3Priority\": -1 }";
            var t = ProbeDecisionCfg.Parse(allTrue);
            Check("A3 全 true → 10 个开关全 true", !t.AllOff && BoolAll(t, true), t.Summary());
            Check("A3b 全 true 但仍 turn/step=-1 → 仍是惰性档（不会真弹窗）", t.P3Lazy, "P3Lazy=" + t.P3Lazy);

            
            var live = ProbeDecisionCfg.Parse(allTrue.Replace("\"probeP3Turn\": -1", "\"probeP3Turn\": 5")
                                                      .Replace("\"probeP3Step\": -1", "\"probeP3Step\": 2"));
            Check("A4 turn=5 step=2 → 自动取 prio=1000（触发档），且不再是惰性档",
                  !live.P3Lazy && live.P3Priority == 1000,
                  "turn=" + live.P3Turn + " step=" + live.P3Step + " prio=" + live.P3Priority);

            
            var live2 = ProbeDecisionCfg.Parse(allTrue.Replace("\"probeP3Turn\": -1", "\"probeP3Turn\": 5")
                                                       .Replace("\"probeP3Step\": -1", "\"probeP3Step\": 2")
                                                       .Replace("\"probeP3Priority\": -1", "\"probeP3Priority\": 7"));
            Check("A5 turn=5 step=2 prio=7 → 显式值优先（不改成 1000）", live2.P3Priority == 7,
                  "prio=" + live2.P3Priority);

            
            var onlyP1b = ProbeDecisionCfg.Parse("{ \"probeP1b\": true }");
            Check("A6 只有 probeP1b=true → P1=false P1B=true（不串键）", !onlyP1b.P1 && onlyP1b.P1B,
                  "P1=" + onlyP1b.P1 + " P1B=" + onlyP1b.P1B);

            
            var commented = ProbeDecisionCfg.Parse(
                "{ \"//probeP1\": \"偏移映射自证：挂 FilterWIPEntities\", \"probeP1\": false,"
                + " \"//probeP2\": \"true\" }");
            Check("A7 注释键 \"//probeP2\": \"true\" 不把 P2 打开", !commented.P1 && !commented.P2,
                  "P1=" + commented.P1 + " P2=" + commented.P2);

            
            var p1Only = ProbeDecisionCfg.Parse("{ \"probeP1\": true }");
            Check("A8 只开 probeP1 → 只有 P1（其余 9 个 false）",
                  p1Only.P1 && CountTrue(p1Only) == 1, p1Only.Summary());

            
            var p23 = ProbeDecisionCfg.Parse("{ \"probeP2\": true, \"probeP3\": true }");
            Check("A9 只开 probeP2+P3 → 恰好这两个", p23.P2 && p23.P3 && CountTrue(p23) == 2, p23.Summary());

            
            var p4 = ProbeDecisionCfg.Parse("{ \"probeP4\": true }");
            Check("A10 只开 probeP4 → 只有 P4", p4.P4 && CountTrue(p4) == 1, p4.Summary());

            
            var mk = ProbeDecisionCfg.Parse("{ \"probeP2Marker\": \"\\u200bZZ\" }");
            Check("A11 probeP2Marker=\"\\u200bZZ\" → 解码成 3 字符（U+200B + ZZ）",
                  mk.P2Marker == "\u200bZZ", "hex=" + Hex(mk.P2Marker));

            
            bool threw = false;
            try { ProbeDecisionCfg.Parse("{{{ 这不是 JSON ]]"); } catch { threw = true; }
            Check("A12 脏文本不抛异常（宁可不探，不可误探）", !threw, "");
        }

        
        
        

        private static void GroupB_DefaultOffGate(string root)
        {
            Console.WriteLine("── B 组：默认全关的静态证明（解析 ProbeDecision.cs 源文本）────────");

            string srcPath = Path.Combine(root, "Oikonomia", "src", "OI.Probe", "ProbeDecision.cs");

            if (!File.Exists(srcPath))
            {
                Check("B0 找到 ProbeDecision.cs", false, srcPath);
                return;
            }
            string src = File.ReadAllText(srcPath);

            
            var handlers = new List<string>();
            foreach (Match m in Regex.Matches(src, "self\\.GetMethod\\(\"(\\w+)\",\\s*All\\)"))
                if (!handlers.Contains(m.Groups[1].Value)) handlers.Add(m.Groups[1].Value);
            handlers.Sort(StringComparer.Ordinal);

            Check("B1 Install 里引用的钩子方法数 = " + ExpectedGates.Count,
                  handlers.Count == ExpectedGates.Count,
                  "实际 " + handlers.Count + "：" + string.Join(",", handlers));

            
            Console.WriteLine();
            Console.WriteLine("    挂载闸门 → 钩子方法 → 方法体早退（全部从源码解析）");
            foreach (var h in handlers)
            {
                string body = ExtractBody(src, h);
                if (body == null)
                {
                    Check("B2 " + h + " 方法体可解析", false, "找不到方法或花括号不配对");
                    continue;
                }
                string first = FirstStatement(body);
                var flags = GuardFlags(first);
                if (flags == null)
                {
                    Check("B2 " + h + " 方法体第一句是 if (!开关) return;", false, "实际第一句：" + first);
                    continue;
                }
                string[] expected;
                bool known = ExpectedGates.TryGetValue(h, out expected);
                string exp = known ? string.Join(" || ", expected) : "(未登记)";
                string act = string.Join(" || ", flags);
                Check("B2 " + h + " 方法体早退 = " + act + "（期望 " + exp + "）",
                      known && Same(flags, expected), "第一句：" + first);
                Console.WriteLine("        " + h.PadRight(26) + " → " + first);
            }

            
            Console.WriteLine();
            Console.WriteLine("    挂载闸门 ⊇ 方法体闸门（子集断言）");
            foreach (var h in handlers)
            {
                var mount = MountGuard(src, h);
                var body = GuardFlags(FirstStatement(ExtractBody(src, h) ?? ""));
                if (mount == null || body == null)
                {
                    Check("B3 " + h + " 能找到挂载闸门", false, "mount=" + (mount == null ? "?" : string.Join("|", mount)));
                    continue;
                }
                bool subset = body.All(f => mount.Contains(f));
                Check("B3 " + h + " body{" + string.Join(",", body) + "} ⊆ mount{" + string.Join(",", mount) + "}",
                      subset,
                      subset ? "" : "方法体用 " + string.Join(",", body) + " 但挂载只在 " + string.Join(",", mount) + " 下发生");
                string bodyText = body.Count == 1
                    ? "if (!" + body[0] + ") return;"
                    : "if (!(" + string.Join(" || ", body) + ")) return;";
                Console.WriteLine("        " + ("if (" + string.Join(" || ", mount) + ")").PadRight(26)
                                  + " → " + h.PadRight(26) + " → " + bodyText);
            }

            
            Check("B4 Install 首句读 cfg 后按 AllOff 直接返回（默认全关时零挂载）",
                  src.Contains("if (_cfg.AllOff)") && src.Contains("全部关闭（默认），不挂任何钩子"),
                  "");
        }

        
        private static string ExtractBody(string src, string name)
        {
            int at = src.IndexOf("private static void " + name + "(", StringComparison.Ordinal);
            if (at < 0) return null;
            int p = src.IndexOf('(', at);
            if (p < 0) return null;
            int closeParen = NextStructural(src, p, ')');     
            if (closeParen < 0) return null;
            int open = NextStructural(src, closeParen, '{');
            if (open < 0) return null;
            int close = MatchBrace(src, open);
            if (close < 0) return null;
            return src.Substring(open + 1, close - open - 1);
        }

        
        private static int NextStructural(string s, int from, char target)
        {
            int state = 0;   
            for (int i = Math.Max(0, from); i < s.Length; i++)
            {
                char c = s[i], n = i + 1 < s.Length ? s[i + 1] : '\0';
                switch (state)
                {
                    case 0:
                        if (c == '"') { state = 1; continue; }
                        if (c == '\'') { state = 2; continue; }
                        if (c == '/' && n == '/') { state = 3; continue; }
                        if (c == '/' && n == '*') { state = 4; i++; continue; }
                        if (c == target) return i;
                        break;
                    case 1:
                        if (c == '\\') { i++; continue; }
                        if (c == '"') state = 0;
                        break;
                    case 2:
                        if (c == '\\') { i++; continue; }
                        if (c == '\'') state = 0;
                        break;
                    case 3:
                        if (c == '\n') state = 0;
                        break;
                    case 4:
                        if (c == '*' && n == '/') { state = 0; i++; }
                        break;
                }
            }
            return -1;
        }

        
        private static int MatchBrace(string s, int open)
        {
            int depth = 0, state = 0;
            for (int i = open; i < s.Length; i++)
            {
                char c = s[i], n = i + 1 < s.Length ? s[i + 1] : '\0';
                switch (state)
                {
                    case 0:
                        if (c == '"') { state = 1; continue; }
                        if (c == '\'') { state = 2; continue; }
                        if (c == '/' && n == '/') { state = 3; continue; }
                        if (c == '/' && n == '*') { state = 4; i++; continue; }
                        if (c == '{') depth++;
                        else if (c == '}') { depth--; if (depth == 0) return i; }
                        break;
                    case 1:
                        if (c == '\\') { i++; continue; }
                        if (c == '"') state = 0;
                        break;
                    case 2:
                        if (c == '\\') { i++; continue; }
                        if (c == '\'') state = 0;
                        break;
                    case 3:
                        if (c == '\n') state = 0;
                        break;
                    case 4:
                        if (c == '*' && n == '/') { state = 0; i++; }
                        break;
                }
            }
            return -1;
        }

        
        private static string FirstStatement(string body)
        {
            foreach (var raw in body.Split('\n'))
            {
                var line = StripComment(raw).Trim();
                if (line.Length == 0) continue;
                if (line == "{" || line == "}" || line == "try" || line == "finally") continue;
                if (line.StartsWith("catch", StringComparison.Ordinal)) continue;
                return line;
            }
            return "";
        }

        private static string StripComment(string line)
        {
            int i = line.IndexOf("//", StringComparison.Ordinal);
            return i < 0 ? line : line.Substring(0, i);
        }

        private static readonly Regex GuardRe =
            new Regex(@"^if \(!\(?([A-Za-z0-9]+(?:\s*\|\|\s*[A-Za-z0-9]+)*)\)?\)\s*return;$",
                      RegexOptions.Compiled);

        
        private static List<string> GuardFlags(string statement)
        {
            var m = GuardRe.Match(statement ?? "");
            if (!m.Success) return null;
            return m.Groups[1].Value.Split(new[] { "||" }, StringSplitOptions.None)
                                   .Select(x => x.Trim())
                                   .Where(x => x.Length > 0 && Flags.Contains(x))
                                   .ToList();
        }

        
        private static List<string> MountGuard(string src, string handler)
        {
            int hAt = src.IndexOf("\"" + handler + "\"", StringComparison.Ordinal);
            if (hAt < 0) return null;
            var lines = src.Substring(0, hAt).Split('\n');
            for (int i = lines.Length - 1; i >= 0 && i >= lines.Length - 30; i--)
            {
                var line = StripComment(lines[i]).Trim();
                if (!line.StartsWith("if (", StringComparison.Ordinal)) continue;
                var flags = Flags.Where(f => Regex.IsMatch(line,
                    @"[ (]" + Regex.Escape(f) + @"[ )]")).ToList();
                if (flags.Count > 0) return flags;
            }
            return null;
        }

        
        
        

        private static bool BoolAll(ProbeDecisionCfg c, bool v)
        {
            return c.P1 == v && c.P1B == v && c.P2 == v && c.P3 == v && c.P4 == v
                && c.P4C == v && c.P4D == v && c.P4E == v && c.P5 == v && c.P5B == v;
        }

        private static int CountTrue(ProbeDecisionCfg c)
        {
            int n = 0;
            if (c.P1) n++; if (c.P1B) n++; if (c.P2) n++; if (c.P3) n++; if (c.P4) n++;
            if (c.P4C) n++; if (c.P4D) n++; if (c.P4E) n++; if (c.P5) n++; if (c.P5B) n++;
            return n;
        }

        private static bool Same(List<string> a, string[] b)
        {
            if (a == null || b == null) return false;
            return a.OrderBy(x => x, StringComparer.Ordinal)
                    .SequenceEqual(b.OrderBy(x => x, StringComparer.Ordinal));
        }

        private static string Hex(string s)
        {
            if (s == null) return "(null)";
            var sb = new System.Text.StringBuilder();
            foreach (char c in s) sb.Append(((int)c).ToString("x4")).Append(' ');
            return sb.ToString().Trim();
        }

        private static void Check(string name, bool ok, string detail)
        {
            if (ok)
            {
                _pass++;
                Console.WriteLine("  [PASS] " + name);
            }
            else
            {
                _fail++;
                Console.WriteLine("  [FAIL] " + name + (string.IsNullOrEmpty(detail) ? "" : "  ｜ " + detail));
            }
        }

        
        private static string FindRepoRoot(string[] argv)
        {
            for (int i = 0; i < argv.Length - 1; i++)
                if (argv[i] == "--repo") return Path.GetFullPath(argv[i + 1]);

            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Oikonomia", "src", "OI.Probe")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            return Directory.GetCurrentDirectory();
        }
    }
}
