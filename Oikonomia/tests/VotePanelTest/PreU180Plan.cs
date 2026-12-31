using System;

namespace Oikonomia
{
    













    internal static class PreU180Plan
    {
        
        internal const float TierCardWatermarkScale = 1.0f;

        
        internal static VotePanelV2Plan.Box TierCardWatermarkBox(int i)
        {
            VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
            float y1 = b.Y1 + VotePanelSelfPlan.TierHeadBottom;
            float y2 = VotePanelSelfPlan.TierCardFootRuleBox(i).Y1;
            return new VotePanelV2Plan.Box(b.X1, y1, b.X2, y2);
        }
    }
}
