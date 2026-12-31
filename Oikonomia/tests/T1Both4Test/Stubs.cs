













using System;
using System.Collections.Generic;
using System.Reflection;

namespace HarmonyLib
{
    
    public class Harmony
    {
        public readonly string Id;
        public Harmony(string id) { Id = id; }
    }

    



    public static class AccessTools
    {
        private const BindingFlags Any =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        public static MethodInfo Method(Type type, string name)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            MethodInfo found = null;
            int hits = 0;
            foreach (var m in type.GetMethods(Any))
            {
                if (m.Name != name) continue;
                hits++;
                if (found == null) found = m;
            }
            if (hits > 1) throw new AmbiguousMatchException(type.Name + "." + name + " 有 " + hits + " 个重载");
            return found;
        }

        public static PropertyInfo Property(Type type, string name)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            try { return type.GetProperty(name, Any); } catch { return null; }
        }

        public static FieldInfo Field(Type type, string name)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            return type.GetField(name, Any);
        }
    }
}

namespace Il2CppInterop.Runtime.InteropTypes
{
    
    public abstract class Il2CppObjectBase
    {
        public IntPtr Pointer { get { return IntPtr.Zero; } }
    }
}

namespace BepInEx.Logging
{
    
    public class ManualLogSource
    {
        public readonly List<string> Lines = new List<string>();
        public void LogInfo(string s) { Lines.Add("I " + s); }
        public void LogDebug(string s) { Lines.Add("D " + s); }
        public void LogWarning(string s) { Lines.Add("W " + s); }
        public void LogError(string s) { Lines.Add("E " + s); }

        public bool Has(string needle, char level = '\0')
        {
            foreach (var l in Lines)
            {
                if (level != '\0' && (l.Length == 0 || l[0] != level)) continue;
                if (l.IndexOf(needle, StringComparison.Ordinal) >= 0) return true;
            }
            return false;
        }

        public string Find(string needle)
        {
            foreach (var l in Lines)
                if (l.IndexOf(needle, StringComparison.Ordinal) >= 0) return l;
            return null;
        }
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

    public sealed class PatchSubscription : IDisposable
    {
        public bool Disposed;
        public void Dispose() { Disposed = true; }
    }

    



    public static class PatchBus
    {
        public sealed class Rec
        {
            public string Owner;
            public MethodBase Target;
            public PatchScope Scope;
            public int Priority;
            public Action<PatchContext> Callback;
        }

        public static readonly List<Rec> Subs = new List<Rec>();

        public static void Reset() { Subs.Clear(); }

        public static void Configure(Func<string> storyPackProvider, Action<string> logSink) { }

        public static PatchSubscription SubscribePrefixReadOnly(HarmonyLib.Harmony harmony, string owner,
            MethodBase target, PatchScope scope, int priority, Action<PatchContext> callback)
        {
            Subs.Add(new Rec { Owner = owner, Target = target, Scope = scope, Priority = priority, Callback = callback });
            return new PatchSubscription();
        }
    }
}
