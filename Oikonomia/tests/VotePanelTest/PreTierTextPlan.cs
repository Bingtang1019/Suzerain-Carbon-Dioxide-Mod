using Oikonomia;

namespace VotePanelTest
{
    






    internal static class PreTierTextPlan
    {
        
        internal const bool Dynamic = false;

        
        internal static string MainText(int cellIndex, int tier)
        {
            return VotePanelSelfPlan.TierPayLabel(tier);
        }

        
        internal static string SubText(int tier)
        {
            return VotePanelSelfPlan.TierGainLabel(tier);
        }
    }
}
