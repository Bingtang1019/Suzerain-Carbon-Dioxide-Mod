






















using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class P
{
    private const int MaxPrint = 12;

    private static string[] Patterns()
    {
        var p = new List<string>
        {
            @"[A-Za-z]:\\",          
            @"[A-Za-z]:/",           
            @"^\\\\[A-Za-z0-9._-]",  
            @"/home/",               
            @"/Users/"               
        };
        var user = Environment.GetEnvironmentVariable("USERNAME");
        
        
        if (!string.IsNullOrEmpty(user) && user.Length >= 3)
        {
            var u = Regex.Escape(user);
            p.Add(@"Users[\\/]+" + u + @"(?![A-Za-z0-9])");
            p.Add(@"home/" + u + @"(?![A-Za-z0-9])");
        }
        return p.ToArray();
    }

    private static IEnumerable<TypeDefinition> Walk(TypeDefinition t)
    {
        yield return t;
        if (!t.HasNestedTypes) yield break;
        foreach (var n in t.NestedTypes) foreach (var x in Walk(n)) yield return x;
    }

    private static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: cfg-default-scan <assembly.dll> [--quiet]");
            return 2;
        }
        var quiet = args.Any(a => string.Equals(a, "--quiet", StringComparison.OrdinalIgnoreCase));
        var path = args[0];
        if (!File.Exists(path)) { Console.Error.WriteLine("[STOP] not found: " + path); return 2; }

        AssemblyDefinition asm;
        try { asm = AssemblyDefinition.ReadAssembly(path); }
        catch (Exception e) { Console.Error.WriteLine("[STOP] cannot read assembly: " + e.Message); return 2; }

        var pats = Patterns();
        var hits = new List<string>();
        int scanned = 0, types = 0;

        foreach (var t in asm.MainModule.Types.SelectMany(Walk))
        {
            types++;
            foreach (var m in t.Methods)
            {
                if (!m.HasBody) continue;
                foreach (var ins in m.Body.Instructions)
                {
                    if (ins.OpCode.Code != Code.Ldstr) continue;
                    var s = ins.Operand as string;
                    if (s == null || s.Length == 0) continue;
                    scanned++;
                    foreach (var p in pats)
                    {
                        if (!Regex.IsMatch(s, p)) continue;
                        hits.Add(t.FullName + "::" + m.Name + "  <<" + s + ">>");
                        break;
                    }
                }
            }
        }

        if (!quiet) Console.WriteLine("[scan] ldstr=" + scanned + " types=" + types);

        if (hits.Count > 0)
        {
            Console.WriteLine("[FAIL] machine-local absolute path(s) in string constants: " + hits.Count);
            foreach (var h in hits.Distinct().Take(MaxPrint)) Console.WriteLine("   " + h);
            if (hits.Count > MaxPrint) Console.WriteLine("   … (+" + (hits.Count - MaxPrint) + " more)");
            Console.WriteLine("[HINT] 默认这种值用 \"\"（关闭）或相对插件目录的路径；描述文本里也不要写本机路径。");
            return 1;
        }

        Console.WriteLine("[PASS] no machine-local absolute path in " + scanned + " string constant(s)");
        return 0;
    }
}
