using System;
using Oikonomia;

namespace VotePanelTest
{
    







    internal static class PreGridPlan
    {
        internal const int Cols = 1;                 
        internal const float RowTop0 = 422f, RowH = 47f, RowStep = 49f;

        internal static VotePanelV2Plan.Box AttitudeRow(int i)
        {
            float y = RowTop0 + i * RowStep;
            return new VotePanelV2Plan.Box(VotePanelSelfPlan.AttitudeRowX1, y,
                VotePanelSelfPlan.AttitudeRowX2, y + RowH);
        }

        internal static VotePanelV2Plan.Box AttitudeRowLeft(int i)
        {
            VotePanelV2Plan.Box r = AttitudeRow(i);
            return new VotePanelV2Plan.Box(r.X1 + 20f, r.Y1, r.X2 - 330f, r.Y2);
        }
    }
}
