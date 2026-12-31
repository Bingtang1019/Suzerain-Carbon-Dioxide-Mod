

using System;
using System.Reflection;

namespace HarmonyLib { public class Harmony { } }

namespace BepInEx.Logging
{
    
    public class ManualLogSource
    {
        public readonly System.Collections.Generic.List<string> Lines =
            new System.Collections.Generic.List<string>();
        public void LogInfo(string s) { Lines.Add("I " + s); }
        public void LogWarning(string s) { Lines.Add("W " + s); }
        public void LogError(string s) { Lines.Add("E " + s); }
    }
}

namespace Suzerain.DiagKit
{
    public static class Diag
    {
        public static void Ok(string n) { }
        public static void Ok(string n, string note) { }
        public static void Missing(string n) { }
        public static void Missing(string n, string note) { }
        public static void Fail(string n, string m) { }
        public static void Fail(string n) { }
    }
}

namespace Suzerain.PatchBus
{
    public enum PatchScope { Any }

    
    public sealed class PatchContext
    {
        public object Instance;
        public object[] Args = Array.Empty<object>();
        public object Result;
    }

    public static class PatchBus
    {
        public static void Configure(object provider, Action<string> log) { }
        public static IDisposable SubscribePrefixReadOnly(HarmonyLib.Harmony h, string owner,
            MethodBase m, PatchScope s, int prio, Action<PatchContext> cb) => new Dummy();
        public static IDisposable SubscribePostfix(HarmonyLib.Harmony h, string owner,
            MethodBase m, PatchScope s, int prio, Action<PatchContext> cb) => new Dummy();
        private sealed class Dummy : IDisposable { public void Dispose() { } }
    }
}

namespace Oikonomia
{
    
    internal static class Reflect
    {
        internal static Type FindType(Assembly a, string name) => null;
        internal static MethodInfo FindMethod(Type t, string name) => null;
        internal static MethodInfo FindMethod(Type t, string name, int arity) => null;
        internal static string Str(object o) => null;
    }
}
