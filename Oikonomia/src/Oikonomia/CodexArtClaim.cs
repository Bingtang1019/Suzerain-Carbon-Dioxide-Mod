using System;

namespace Oikonomia
{
    































    internal static class CodexArtClaim
    {
        



        internal const string OwnedPath = "Codex Entries/c_mtfc";

        



        internal const string OwnedName = "c_mtfc";

        


        internal static bool IsOurs(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;   

            string p = StripPngSuffix(path);                

            
            if (string.Equals(p, OwnedPath, StringComparison.OrdinalIgnoreCase)) return true;

            
            if (p.Length <= OwnedPath.Length) return false;
            if (!p.EndsWith(OwnedPath, StringComparison.OrdinalIgnoreCase)) return false;
            char prev = p[p.Length - OwnedPath.Length - 1];
            return prev == '/' || prev == '\\';
        }

        





        internal static bool TryGetName(string path, out string name)
        {
            name = null;
            if (!IsOurs(path)) return false;
            name = OwnedName;
            return true;
        }

        
        private static string StripPngSuffix(string path)
        {
            if (path.Length > 4 && path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                return path.Substring(0, path.Length - 4);
            return path;
        }
    }
}
