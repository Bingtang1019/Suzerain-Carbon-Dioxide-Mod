using System;

namespace Oikonomia
{
    

















    internal static class PreCourtPlan
    {
        
        internal static string CourtIconRes(int bloc) { return null; }
        internal static bool UseWhiteTint(int bloc) { return false; }
        internal static VotePanelV2Plan.Box BlocRowIcon(int i) { return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f); }
        internal const float BlocIconSide = 0f;
        internal const float BlocIconInset = 0f;
        
        internal const float BlocTitleLeftInset = 24f;

        
        internal static string ChiefRes() { return VoteHoverPlan.ResRingRound; }
        internal const bool ChiefStacksOldRing = true;

        
        internal const int BannerCount = 1;
        internal static int BannerPick(int openSerial) { return 0; }
        internal static string BannerResAt(int index)
        {
            return index == 0 ? VoteArtPlan.ResBannerAirships : null;
        }
        internal static int BannerOther(int index) { return -1; }
        internal static float BannerAspect(int index)
        {
            return index == 0 ? VoteArtPlan.BannerTexW / VoteArtPlan.BannerTexH : 0f;
        }

        
        private static readonly string[] Old = { "person", "deal", "cash" };
        private static readonly string[] New3 = { "medal", "mic", "safe" };
        internal static string IconKey(int cellIndex, int tier)
        {
            int slot = VoteTierTextPlan.SlotOfTier(tier);
            if (slot < 0 || slot >= 3) return null;
            return cellIndex == VoteArtPlan.NewArtCell ? New3[slot] : Old[slot];
        }
        internal static bool IsSelfColored(string key)
        {
            return key == "medal" || key == "mic" || key == "safe";
        }
        internal static string UspTierKey(int cell, int slot) { return null; }
        internal static string UspTierRes(string key) { return null; }
        internal static string[] AllRes() { return new string[0]; }
    }
}
