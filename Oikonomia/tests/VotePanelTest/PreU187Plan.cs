










using System;
using Oikonomia;

namespace VotePanelTest
{
    internal static class PreU187Plan
    {
        internal const int AttitudeMin = -3;
        internal const int AttitudeMax = 3;
        internal const int AttitudeCount = 7;

        
        internal static readonly int[] VotesPerWeightByAttitude = new int[] { 0, 0, 0, 1, 5, 8, 11 };

        
        internal static readonly string[] AttitudeNames = new string[]
        {
            "极力反对", "大加挞伐", "略有不满", "漠不关心", "兴致缺缺", "饶有兴趣", "全力支持",
        };

        internal static int Clamp(int a)
        {
            if (a < AttitudeMin) return AttitudeMin;
            if (a > AttitudeMax) return AttitudeMax;
            return a;
        }

        internal static int Index(int a) { return Clamp(a) - AttitudeMin; }

        internal static int VotesFor(int a) { return VotesPerWeightByAttitude[Index(a)]; }

        internal static string Name(int a) { return AttitudeNames[Index(a)]; }

        internal static int CellVotes(int weight, int a)
        {
            if (weight <= 0) return 0;
            return weight * VotesFor(a);
        }

        
        internal static int ParliamentYes(int?[] attitudes)
        {
            if (attitudes == null) return 0;
            int n = Math.Min(attitudes.Length, VoteUiData.Cells.Length);
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                if (!attitudes[i].HasValue) continue;
                sum += VoteUiData.Cells[i].Weight * VotesFor(attitudes[i].Value);
            }
            return sum;
        }
    }
}
