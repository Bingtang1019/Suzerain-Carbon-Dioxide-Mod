using System;
using Oikonomia;

namespace VotePanelTest
{
    















    internal static class PreIconGreyPlan
    {
        
        internal static VotePanelV2Plan.Rgb ToneColor(int tone)
        {
            if (tone > 0) return VotePanelV2Plan.Green;
            if (tone < 0) return VotePanelV2Plan.Red;
            return VotePanelV2Plan.Gold;              
        }

        
        internal static string TierIconKey(int tier) { return null; }
    }
}
