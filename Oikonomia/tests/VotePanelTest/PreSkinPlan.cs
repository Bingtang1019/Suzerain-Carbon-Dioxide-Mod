using System;

namespace VotePanelTest
{
    














    internal static class PreSkinPlan
    {
        internal const float CanvasW = 1920f;
        internal const float CanvasH = 1080f;

        
        internal const float BandX1 = 0f, BandY1 = 0f, BandX2 = 1920f, BandY2 = 92f;
        internal const float CrestX1 = 800f, CrestY1 = 8f, CrestX2 = 1120f, CrestY2 = 71f;

        
        internal const float EmblemImgW = 777f, EmblemImgH = 157f;
        internal const float CrestSrcW = 131f, CrestSrcH = 130f;

        
        internal static float Scale()
        {
            return Math.Min((CrestX2 - CrestX1) / EmblemImgW, (CrestY2 - CrestY1) / EmblemImgH);
        }

        
        internal static float DrawnCrestW() { return CrestSrcW * Scale(); }

        
        internal static float DrawnCrestH() { return CrestSrcH * Scale(); }

        internal static float BandWidth() { return BandX2 - BandX1; }

        
        internal static float CrestBoxW() { return CrestX2 - CrestX1; }

        
        internal static float CrestCenterY() { return (CrestY1 + CrestY2) * 0.5f; }

        
        internal static float CrestBoxH() { return CrestY2 - CrestY1; }

        internal static float BandCenterY() { return (BandY1 + BandY2) * 0.5f; }

        internal static float BandHeight() { return BandY2 - BandY1; }
    }
}
