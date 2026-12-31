using System;

namespace Oikonomia
{
    




















    internal static class PreU173Plan
    {
        
        
        
        
        internal const string DefaultGroup = VoteBribePlan.GroupUsp;

        
        internal static VotePanelSelfPlan.SelfUiState Initial()
        {
            return new VotePanelSelfPlan.SelfUiState { Group = DefaultGroup, Cell = -1 };
        }

        


        internal static VotePanelSelfPlan.SelfUiState ChooseParty(
            VotePanelSelfPlan.SelfUiState s, string group)
        {
            s.Group = string.IsNullOrEmpty(group) ? VoteBribePlan.GroupUsp : group;
            s.Cell = -1;
            return s;
        }

        
        internal static VotePanelSelfPlan.SelfUiState ChooseCell(
            VotePanelSelfPlan.SelfUiState s, int slot)
        {
            return VotePanelSelfPlan.ChooseCell(s, slot);
        }

        
        
        internal static bool ShowFactionGrid(VotePanelSelfPlan.SelfUiState s) { return true; }
        
        internal static bool ShowTierBlocks(VotePanelSelfPlan.SelfUiState s) { return s.Cell >= 0; }
        
        internal static bool ShowBigFlag(VotePanelSelfPlan.SelfUiState s) { return false; }
        
        internal static bool ShowSmallFlag(VotePanelSelfPlan.SelfUiState s) { return s.Cell < 0; }

        
        
        
        
        internal static VotePanelV2Plan.Box FlagDefaultBox()
        {
            return VoteFlagPlan.FlagBox();      
        }
        
        internal const float FlagVignetteAlpha = 0f;
        internal const float FlagFrameW = 0f;

        
        
        
        internal const float AmendIconInsetX = 18f;
        internal const float AmendSideGlyphInsetX = 18f;
        internal static float AmendTextRightPad
        {
            get { return AmendSideGlyphInsetX + VotePanelSelfPlan.AmendSideGlyphSide + 8f; }   
        }
        
        internal static VotePanelV2Plan.Box AmendIconBox()
        {
            VotePanelV2Plan.Box s = VotePanelSelfPlan.AmendSlot;
            float cy = (s.Y1 + s.Y2) * 0.5f;
            float x1 = s.X1 + AmendIconInsetX;
            float h = VotePanelSelfPlan.AmendIconSide * 0.5f;
            return new VotePanelV2Plan.Box(x1, cy - h, x1 + VotePanelSelfPlan.AmendIconSide, cy + h);
        }
        
        internal static VotePanelV2Plan.Box AmendTextBox()
        {
            VotePanelV2Plan.Box s = VotePanelSelfPlan.AmendSlot;
            return new VotePanelV2Plan.Box(AmendIconBox().X2 + VotePanelSelfPlan.AmendTextGapAfterIcon,
                s.Y1, s.X2 - AmendTextRightPad, s.Y2);
        }
        
        internal static VotePanelV2Plan.Box AmendSideGlyphBox()
        {
            VotePanelV2Plan.Box s = VotePanelSelfPlan.AmendSlot;
            float cy = (s.Y1 + s.Y2) * 0.5f;
            float x2 = s.X2 - AmendSideGlyphInsetX;
            float h = VotePanelSelfPlan.AmendSideGlyphSide * 0.5f;
            return new VotePanelV2Plan.Box(x2 - VotePanelSelfPlan.AmendSideGlyphSide, cy - h, x2, cy + h);
        }
    }
}
