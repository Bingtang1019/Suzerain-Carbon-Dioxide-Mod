

using System;
using System.Collections.Generic;

namespace BepInEx.Logging
{
    
    public class ManualLogSource
    {
        public static readonly List<string> Lines = new List<string>();
        public void LogInfo(string s) { Lines.Add("I|" + s); }
        public void LogWarning(string s) { Lines.Add("W|" + s); }
        public void LogError(string s) { Lines.Add("E|" + s); }
        public void LogDebug(string s) { Lines.Add("D|" + s); }
    }
}

namespace Oikonomia
{
    






    internal static class Bridge
    {
        
        internal const string SourceFile = "file";
        internal const string SourcePipe = "pipe";

        internal static string LastApplied;
        internal static string LastSource;
        internal static int ApplyCalls;

        internal static void Reset()
        {
            LastApplied = null;
            LastSource = null;
            ApplyCalls = 0;
        }

        internal static void ApplyOverrideJson(string raw) { ApplyOverrideJson(raw, "file"); }

        internal static void ApplyOverrideJson(string raw, string source)
        {
            LastApplied = raw;
            LastSource = source;
            ApplyCalls++;
        }

        internal static string BuildStateForPipe() { return "{\"state\":\"stub-state\"}"; }
    }
}
