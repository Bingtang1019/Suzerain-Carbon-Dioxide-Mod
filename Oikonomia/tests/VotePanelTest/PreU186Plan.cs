










using System;
using System.Collections.Generic;
using Oikonomia;

namespace VotePanelTest
{
    internal static class PreU186Plan
    {
        
        internal static void Seed(string decreeName, Dictionary<string, int> world)
        {
            if (world == null) return;
            int row = VoteSeedPlan.RowOf(decreeName);
            if (row < 0) return;
            int[] att = VoteSeedPlan.DecreeAttitudes[row];
            for (int i = 0; i < VoteUiData.CellCount; i++)
            {
                string n = VoteModelPlan.AttitudeVar(decreeName, i + 1);
                if (!world.ContainsKey(n)) world[n] = att[i];
            }
            string cy = VotePanelPlan.CourtYesVar(decreeName);
            if (!world.ContainsKey(cy)) world[cy] = VoteSeedPlan.Our06CourtYes;
            string latch = VoteSeedPlan.LatchVar(decreeName);
            if (!world.ContainsKey(latch)) world[latch] = 1;
        }

        
        internal static bool HasBaseVars { get { return false; } }
    }
}
