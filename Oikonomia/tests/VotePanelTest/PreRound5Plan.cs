using System;

namespace VotePanelTest
{
    















    internal static class PreRound5Plan
    {
        
        
        internal const bool SealTapeSpanToEdge = false;
        
        internal const float SealDangerInset = 14f;
        internal const float SealDangerPadY = 24f;
        internal const float SealDangerBandH = 38f;

        
        internal const bool ShowPartyWeightText = true;
        internal const bool ShowBlocSeatText = true;

        
        internal const float FinishFontSize = 28f;
        
        internal const string FinishFontName = "TMP_Settings.defaultFontAsset（我们的中文主字体）";
        
        internal const float FinishTextR = 220f / 255f, FinishTextG = 218f / 255f, FinishTextB = 80f / 255f;
        
        internal const float FinishSpriteAlpha = 0.698f;

        
        internal const float FrameY1 = 105f;
        internal const float FrameY2 = 1072f;

        
        internal const bool OpaquePanel = false;
        internal const float BackdropAlpha = 0.985f;
        internal const float PanelAlpha = 0.502f;
        internal const float RowAlpha = 0.698f;

        
        internal const float TierBlockW = 262f;
        internal const float TierBlockH = 240f;
        internal const float TierBlockTop = 641f;
        internal const float TierBlockBottom = 881f;
        
        internal static float TierBlockX(int i)
        {
            return (551f + i * 280f - 98f) * (1920f / (1821f - 98f));
        }
        
        internal static float MidX1 { get { return (533f - 98f) * (1920f / (1821f - 98f)); } }
        internal static float MidX2 { get { return (1387f - 98f) * (1920f / (1821f - 98f)); } }
    }
}
