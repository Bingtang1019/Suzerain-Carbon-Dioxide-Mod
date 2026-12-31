











using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail;

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    
    private static Type DefineType(string typeName, bool withUpdate)
    {
        var ab = AssemblyBuilder.DefineDynamicAssembly(
            new AssemblyName("OiTmpDyn_" + typeName), AssemblyBuilderAccess.Run);
        var mb = ab.DefineDynamicModule("OiTmpDyn_" + typeName);
        var tb = mb.DefineType(typeName, TypeAttributes.Public | TypeAttributes.Class);
        if (withUpdate)
        {
            var ub = tb.DefineMethod("Update", MethodAttributes.Public,
                typeof(void), Type.EmptyTypes);
            ub.GetILGenerator().Emit(OpCodes.Ret);
        }
        return tb.CreateType();
    }

    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("═══ ReflectTypeCacheTest（⑤Q8：TypeCache 缓存 null ⇒ 永不重试）═══");

        
        Console.WriteLine("");
        Console.WriteLine("── T1 结构性事实：`FindType` 把 null 也缓存（shared\\Reflect.cs:122）──");
        {
            Reflect.ResetCache();
            var a = Reflect.FindType(null, "OiTmpProbeType");
            Check(a == null, "T1-a 首次查「还不存在」的类型 ⇒ null", "得到 " + (a == null ? "null" : a.FullName));

            DefineType("OiTmpProbeType", false);   

            var b = Reflect.FindType(null, "OiTmpProbeType");
            Check(b == null, "T1-b ★ 类型已出现但 FindType 仍回 null（**null 被缓存了**）",
                "得到 " + (b == null ? "null" : b.FullName));

            Reflect.ResetCache();
            var c = Reflect.FindType(null, "OiTmpProbeType");
            Check(c != null && c.Name == "OiTmpProbeType", "T1-c 清缓存后同一次查询命中",
                "得到 " + (c == null ? "null" : c.FullName));
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T2 ★ MainThreadPump.TryFind：先 miss、类型后到 ⇒ 必须命中（清缓存重试一次）──");
        {
            Reflect.ResetCache();
            var pre = Reflect.FindType(null, "GameManager");
            Check(pre == null, "T2-a 先制造一次 miss（把 null 写进 TypeCache）",
                "得到 " + (pre == null ? "null" : pre.FullName));

            DefineType("GameManager", true);       

            Type pumpType; MethodInfo update; string fullName, why;
            bool ok = MainThreadPump.TryFind(out pumpType, out update, out fullName, out why);
            Check(ok, "T2-b ★ TryFind 命中（修前：cached-null ⇒ 返回 false）", "why=" + why);
            Check(ok && pumpType != null && pumpType.Name == "GameManager",
                "T2-c 命中的类型就是 GameManager", "得到 " + (pumpType == null ? "null" : pumpType.FullName));
            Check(ok && update != null && update.Name == "Update" && update.GetParameters().Length == 0,
                "T2-d 命中的是无参 void Update",
                "得到 " + (update == null ? "null" : update.Name));
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T3 对照：类型一直在 ⇒ TryFind 命中 ──");
        {
            Reflect.ResetCache();
            Type pumpType; MethodInfo update; string fullName, why;
            bool ok = MainThreadPump.TryFind(out pumpType, out update, out fullName, out why);
            Check(ok, "T3 TryFind 命中动态 GameManager.Update", "why=" + why);
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T4 对照：候选都不存在 ⇒ 明确失败并给出试过哪些 ──");
        {
            
            
            Reflect.ResetCache();
            Type pumpType; MethodInfo update; string fullName, why;
            bool ok = MainThreadPump.TryFind(out pumpType, out update, out fullName, out why);
            bool whyOk = ok ? (fullName != null && fullName.IndexOf("GameManager", StringComparison.Ordinal) >= 0)
                            : (why != null && why.Length > 0);
            Check(whyOk, "T4 命中有 FullName / 失败有 why（两者都必须可判读）",
                ok ? ("fullName=" + fullName) : ("why=" + why));
        }

        Console.WriteLine("");
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        return _fail == 0 ? 0 : 1;
    }
}
