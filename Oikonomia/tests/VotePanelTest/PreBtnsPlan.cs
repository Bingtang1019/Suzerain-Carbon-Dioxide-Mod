using System;

namespace VotePanelTest
{
    

















    internal static class PreBtnsPlan
    {
        internal const float CanvasW = 1920f;

        
        internal const float BandX1 = 0f, BandY1 = 0f, BandX2 = 1920f, BandY2 = 92f;
        internal const float CrestX1 = 914f, CrestY1 = 0f, CrestX2 = 1006f, CrestY2 = 92f;

        internal static float BandH() { return BandY2 - BandY1; }
        internal static float BandCenterY() { return (BandY1 + BandY2) * 0.5f; }
        internal static float CrestW() { return CrestX2 - CrestX1; }
        internal static float CrestH() { return CrestY2 - CrestY1; }
        internal static float CrestCenterY() { return (CrestY1 + CrestY2) * 0.5f; }
        internal static float CrestCenterX() { return (CrestX1 + CrestX2) * 0.5f; }

        
        
        internal const float ChooseY1 = 921f, ChooseY2 = 966f, ChooseInsetX = 40f;
        internal static float ChooseW() { return 262f - 2f * ChooseInsetX; }
        internal static float ChooseH() { return ChooseY2 - ChooseY1; }

        
        internal const float FinishX1 = 845f, FinishY1 = 995f, FinishX2 = 1075f, FinishY2 = 1040f;
        internal static float FinishW() { return FinishX2 - FinishX1; }
        internal static float FinishH() { return FinishY2 - FinishY1; }

        
        internal const float GoW = 64f, GoH = 52f;

        
        internal const float VanillaSignSide = 100f;
        internal const float VanillaWideW = 150f, VanillaWideH = 66.88f;
        internal const float VanillaBandH = 28f;
        internal const float VanillaEmblemSide = 120f;
        internal const float VanillaEmblemAboveBand = 6f;

        
        internal static float ChooseAspect() { return ChooseW() / ChooseH(); }
        internal static float FinishAspect() { return FinishW() / FinishH(); }
        internal static float GoAspect() { return GoW / GoH; }
        internal static float VanillaWideAspect() { return VanillaWideW / VanillaWideH; }
    }
}
