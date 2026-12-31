










using System;

namespace TaxBillsMoveTest
{
    internal static class LegacyNoSuppress
    {
        
        internal static bool[] Plan(bool[] readOk, bool[] signedFlag)
        {
            return new bool[3];
        }

        
        internal static void Suppress(ref bool isDone, ref bool inCurrentStepFragments, bool suppress)
        {
            
            if (suppress) {  }
        }

        
        internal static string EnactOf(int i)
        {
            return "";
        }

        
        internal static string TitleOf(int i)
        {
            return "备用法令 · " + (7 + i + 1).ToString("D2", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
