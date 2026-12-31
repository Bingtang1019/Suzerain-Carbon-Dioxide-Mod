using System;
using System.Collections.Generic;

namespace VotePanelTest
{
    











    internal static class PreV4Plan
    {
        
        internal const int ParliamentSeats = 21;        
        internal const int ParliamentThreshold = 11;    
        internal const int VotesPerWeight = 1;          
        internal const int MaxAttainable = 21;          

        internal static int Majority(int seats) { return seats <= 0 ? 0 : seats / 2 + 1; }

        
        internal static int VotesPerWeightFor(int attitude) { return 1; }

        internal static int CellVotes(int weight, int attitude) { return weight <= 0 ? 0 : weight; }

        internal static string AttitudeName(int attitude) { return attitude >= 0 ? "支持" : "反对"; }

        internal static string AttitudeBadge(int attitude) { return attitude >= 0 ? "【支持】" : "【反对】"; }

        internal static bool ParliamentPasses(int yesVotes) { return yesVotes >= ParliamentThreshold; }

        internal static bool AllKnown(int?[] attitudes)
        {
            if (attitudes == null) return false;
            for (int i = 0; i < attitudes.Length; i++) if (!attitudes[i].HasValue) return false;
            return true;
        }

        
        internal static int ParliamentYes(int?[] attitudes)
        {
            if (attitudes == null) return 0;
            int n = Math.Min(attitudes.Length, 11);
            int s = 0;
            for (int i = 0; i < n; i++)
                if (attitudes[i].HasValue) s += 1;
            return s;
        }

        
        internal const int BlocCount = 3;
        internal static readonly string[] BlocNames = new string[] { "守旧", "中间", "改革" };
        internal static readonly int[] BlocSeats = new int[] { 5, 3, 3 };

        
        internal static int ChiefJusticeBloc4(bool grecer, bool garaci, bool hawker)
        {
            if (grecer) return 1;
            if (garaci) return 0;
            return 0;
        }

        internal static int[] CourtSeatBlocs(int chiefBloc)
        {
            var l = new List<int>();
            for (int b = 0; b < BlocCount; b++)
                for (int k = 0; k < BlocSeats[b]; k++) l.Add(b);
            return l.ToArray();
        }

        internal static int LegacyBlocOf(int bloc4) { return bloc4; }
    }
}
