using System;

namespace VotePanelTest
{
    
















    internal static class PreTitlePlan
    {
        
        internal static string TitleFor(string decreeName, string resolvedTitle = null)
        {
            string nm = string.IsNullOrEmpty(decreeName) ? "（未知法令）" : decreeName;
            return "大国民议会与最高法院对于《" + nm + "》的态度";
        }

        
        internal static int IndexOf(string decreeName) { return -1; }

        
        internal static string TitleOf(string decreeName, string[] titles) { return null; }
    }
}
