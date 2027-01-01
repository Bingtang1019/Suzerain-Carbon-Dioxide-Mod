

















using System;

namespace Oikonomia
{
    internal static class ExtraTurnCore
    {
        internal const string EndingPrefix = "Turn_Endings_";
        internal const string SpeechFragment = "Turn_Endings_A_ElectionSpeech";
        internal const string StoryPackMain = "StoryPack_Main";

        internal static bool IsEndingFragment(string name)
        {
            return !string.IsNullOrEmpty(name) && name.StartsWith(EndingPrefix, StringComparison.Ordinal);
        }

        private static int FindTurnWith(string[][] turnFragments, Func<string, bool> pred)
        {
            if (turnFragments == null) return -1;
            for (int i = 0; i < turnFragments.Length; i++)
            {
                string[] fr = turnFragments[i];
                if (fr == null) continue;
                for (int j = 0; j < fr.Length; j++)
                    if (pred(fr[j])) return i;
            }
            return -1;
        }

        
        internal static int FindEndingTurn(string[][] turnFragments)
        {
            return FindTurnWith(turnFragments, IsEndingFragment);
        }

        
        internal static int FindSpeechTurn(string[][] turnFragments)
        {
            return FindTurnWith(turnFragments, n => string.Equals(n, SpeechFragment, StringComparison.Ordinal));
        }

        




        internal static int Decide(string[][] turnFragments, out int endingIndex)
        {
            endingIndex = FindEndingTurn(turnFragments);
            if (endingIndex < 0) return -1;
            int speech = FindSpeechTurn(turnFragments);
            if (speech < 0) return -1;
            if (speech == endingIndex) return 0;            
            if (speech == endingIndex + 1) return 1;        
            return -1;                                      
        }

        
        internal static int SpeechTurnNoAfterSplit(int endingIndex)
        {
            return endingIndex + 2;
        }
    }
}
