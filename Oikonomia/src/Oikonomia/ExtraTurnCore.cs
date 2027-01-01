















using System;

namespace Oikonomia
{
    
    internal static class ExtraTurnCore
    {
        
        internal const string EndingPrefix = "Turn_Endings_";

        
        internal const string Marker = "OI_ExtraTurn_Noop";

        
        internal const string StoryPackMain = "StoryPack_Main";

        
        internal static bool IsEndingFragment(string name)
        {
            return !string.IsNullOrEmpty(name) && name.StartsWith(EndingPrefix, StringComparison.Ordinal);
        }

        
        internal static int FindEndingTurn(string[][] turnFragments)
        {
            if (turnFragments == null) return -1;
            for (int i = 0; i < turnFragments.Length; i++)
            {
                string[] fr = turnFragments[i];
                if (fr == null) continue;
                for (int j = 0; j < fr.Length; j++)
                    if (IsEndingFragment(fr[j])) return i;
            }
            return -1;
        }

        
        internal static int FindMarkerTurn(string[][] turnFragments)
        {
            if (turnFragments == null) return -1;
            for (int i = 0; i < turnFragments.Length; i++)
            {
                string[] fr = turnFragments[i];
                if (fr == null) continue;
                for (int j = 0; j < fr.Length; j++)
                    if (string.Equals(fr[j], Marker, StringComparison.Ordinal)) return i;
            }
            return -1;
        }

        




        internal static int Decide(string[][] turnFragments, out int index)
        {
            index = -1;
            int m = FindMarkerTurn(turnFragments);
            if (m >= 0) { index = m; return 1; }
            int e = FindEndingTurn(turnFragments);
            if (e < 0) return -1;
            index = e;
            return 0;
        }

        
        internal static int EndingTurnNoAfterInsert(int endingIndex)
        {
            return endingIndex + 2;
        }
    }
}
