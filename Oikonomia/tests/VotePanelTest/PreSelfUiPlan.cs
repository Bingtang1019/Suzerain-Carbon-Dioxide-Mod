using System;
using System.Collections.Generic;
using Oikonomia;

namespace VotePanelTest
{
    
















    internal static class PreSelfUiPlan
    {
        
        internal const float CanvasW = 702f;
        internal const float CanvasH = 667f;

        internal static float ScaleX() { return 702f / 1920f; }
        internal static float ScaleY() { return 667f / 1080f; }

        internal static float MidColumnWidth() { return (1387f - 533f) * ScaleX(); }
        internal static float TitleBoxWidth() { return (1800f - 120f) * ScaleX(); }
        internal static float AttitudeLeftWidth() { return (1387f - 330f - 553f) * ScaleX(); }
        internal static float PartyRowWidth() { return (508f - 124f) * ScaleX(); }
        internal static float TierBlockWidth() { return 0f; }       
        internal static int TierBlockCount() { return 0; }
        internal static bool SelfCanvas() { return false; }          

        
        internal static int[] PartyCells(string group) { return VoteBribePlan.CoveredCellIndices(group); }

        



        internal static string[] SelfSeq()
        {
            var st = new List<string>();
            string group = "USP";
            int rows = VoteBribePlan.CoveredCellIndices(group).Length;
            st.Add("init=" + group + "/-1");
            st.Add("p1=" + group + "/-1");                          
            st.Add("c1=" + group + "/-1/rows=" + rows);              
            st.Add("p2=" + group + "/-1/rows=" + rows);              
            return st.ToArray();
        }
    }
}
