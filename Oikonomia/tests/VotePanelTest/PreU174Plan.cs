using System;

namespace Oikonomia
{
    





















    internal static class PreU174Plan
    {
        
        
        
        
        internal static bool ShowSceneBand(VotePanelSelfPlan.SelfUiState s) { return false; }

        
        internal static bool ShowSmallFlag(VotePanelSelfPlan.SelfUiState s)
        {
            return !string.IsNullOrEmpty(s.Group) && s.Cell < 0;
        }

        
        internal static VotePanelV2Plan.Box BandBox() { return VoteSceneBandPlan.BandBox(); }

        
        
        
        
        internal static VotePanelV2Plan.Box SceneBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        
        internal static void CropRect(float texW, float texH,
            out float rx, out float ry, out float rw, out float rh)
        {
            rx = 0f; ry = 0f; rw = 0f; rh = 0f;
        }
        
        internal const float SceneTintR = 0f, SceneTintG = 0f, SceneTintB = 0f;
        
        internal const float SceneVignetteAlpha = 0f;
        
        internal const float SceneFrameW = 0f;
        
        internal const bool SceneVignetteOn = false;
        
        internal static float CropAspect { get { return 0f; } }
        
        internal static float SceneAspect { get { return 0f; } }
    }
}
