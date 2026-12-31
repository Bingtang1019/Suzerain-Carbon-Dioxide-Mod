namespace Oikonomia
{
    













    internal static class PreArtPlan
    {
        
        internal static string IconKey(int cellIndex, int tier)
        {
            return VotePanelSelfPlan.TierIconKey(tier);
        }

        
        internal static bool IsSelfColored(string key) { return false; }

        
        internal const int NewArtCell = -1;

        
        internal static VotePanelV2Plan.Box BannerBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal const float BannerInset = 0f;

        
        internal static VotePanelV2Plan.Box FabricBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal const float FabricAlpha = 0f;
        internal const float FabricTile = 0f;
    }
}
