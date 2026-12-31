namespace Oikonomia
{
    

















    internal static class PreHoverPlan
    {
        internal const float BackgroundMaxScale = 0f;
        internal const float IconMaxScale = 0f;
        internal const float RoundRingSide = 0f;
        internal const float RectRingBorder = 0f;
        internal const float TooltipFontSize = 0f;
        internal const float TooltipTextR = 0f, TooltipTextG = 0f, TooltipTextB = 0f;
        internal const float TooltipBorder = 0f;
        internal const float TooltipPadX = 0f, TooltipPadY = 0f, TooltipGap = 0f, TooltipScreenMargin = 0f;

        internal static float TextLocalScale { get { return 0f; } }

        internal static string TierWord(int tier) { return ""; }

        internal static string TooltipText(string cellName, int tier) { return ""; }

        internal static string TooltipTextFor(int cellIndex, int tier) { return ""; }

        internal static float TextUnits(string text) { return 0f; }

        internal static float TooltipWidth(string text, float fontSize) { return 0f; }

        internal static float TooltipHeight(float fontSize) { return 0f; }

        
        internal static VotePanelV2Plan.Box TooltipBox(string text, VotePanelV2Plan.Box anchor, float fontSize)
        {
            return anchor;
        }

        
        internal static VotePanelV2Plan.Box RoundRingBox(VotePanelV2Plan.Box button)
        {
            return button;
        }

        
        internal static VotePanelV2Plan.Box RectRingBox(VotePanelV2Plan.Box button)
        {
            return button;
        }
    }

    
    internal static class PreFlagPlan
    {
        internal const float FlagHeight = 0f;
        internal const float FlagTexW = 0f, FlagTexH = 0f;

        internal static bool ShowFlag(int cellIndex) { return false; }

        internal static bool ShowTierBlocks(int cellIndex) { return true; }

        internal static VotePanelV2Plan.Box FlagBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }

        internal static bool[] TierBlockVisible(int cellIndex)
        {
            return new bool[] { true, true, true };
        }
    }
}
