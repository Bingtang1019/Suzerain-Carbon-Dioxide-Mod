using System;
using System.IO;

namespace Oikonomia
{
    








    internal static class ProbePaths
    {
        private const string Root = "_verify";

        
        public static string Resolve(string configured)
        {
            var v = (configured ?? "").Trim();
            if (v.Length > 0) return v;
            try
            {
                var plugins = BepInEx.Paths.PluginPath;
                if (!string.IsNullOrEmpty(plugins)) return Path.Combine(plugins, Root, "artifacts");
            }
            catch { }
            return "";
        }

        
        public static string EnsureDir(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return "";
            try { Directory.CreateDirectory(dir); return dir; }
            catch { return ""; }
        }

        
        public static string EnsureWritable(string configured)
        {
            var d = EnsureDir(Resolve(configured));
            if (d.Length > 0) return d;
            try { return EnsureDir(Path.Combine(Path.GetTempPath(), "oik-probe", "artifacts")); }
            catch { return ""; }
        }
    }
}
