using System;

namespace Oikonomia
{
    





























    internal static class PreU175Plan
    {
        
        
        
        
        internal static VotePanelV2Plan.Box BandBox()
        {
            return new VotePanelV2Plan.Box(VotePanelSelfPlan.MidX1, 620f,
                VotePanelSelfPlan.MidX2 + 1f, 920f);
        }
        
        internal static VotePanelV2Plan.Box SceneBox() { return BandBox(); }
        
        internal static VotePanelV2Plan.Box TierArea() { return BandBox(); }

        
        
        
        
        internal static VotePanelV2Plan.Box TierBlock(int i)
        {
            float x = VotePanelSelfPlan.TierBlockX0 + i * (262f + 50f);
            return new VotePanelV2Plan.Box(x, 620f, x + 262f, 774f);
        }

        
        
        
        internal const float FinishTopY = 936f;
        internal const float FinishBottomY = 1022.88f;

        
        
        
        internal const float SceneTexW = 1280f, SceneTexH = 400f;
        internal static float SceneAspect { get { return SceneTexW / SceneTexH; } }   
        
        internal static void CropRect(float texW, float texH,
            out float rx, out float ry, out float rw, out float rh)
        {
            float want = BandBox().W / BandBox().H;      
            float have = texW / texH;                    
            rx = 0f; ry = 0f; rw = texW; rh = texH;
            if (want <= 0f || have <= 0f) return;
            if (have < want) { rw = texW; rh = texW / want; }
            else { rh = texH; rw = texH * want; }
            if (rw > texW) rw = texW;
            if (rh > texH) rh = texH;
            rx = (texW - rw) * 0.5f;
            ry = (texH - rh) * 0.5f;
            if (rx < 0f) rx = 0f;
            if (ry < 0f) ry = 0f;
        }
        internal static float CropAspect
        {
            get
            {
                float rx, ry, rw, rh;
                CropRect(SceneTexW, SceneTexH, out rx, out ry, out rw, out rh);
                return rh > 0.0001f ? rw / rh : 0f;
            }
        }

        
        
        
        internal static bool ShowBandFrame(VotePanelSelfPlan.SelfUiState s)
        {
            return !string.IsNullOrEmpty(s.Group) && s.Cell < 0;
        }

        
        
        
        
        
        internal const float CourtCellH = 236.76f;
        internal const float CourtPortraitW = 161f;
        internal static float CourtPortraitH { get { return CourtPortraitW / (500f / 580f); } }   
        internal const float CourtButtonH = 32f;
        internal const float CourtButtonGap = 4f;
        internal const float CourtDealIconSide = 18f;
        internal const float CourtDealFontSize = 18f;
        internal const float ColumnBottomLineY = 1022.88f;
        
        internal const float CourtGridTopY = 539.36f;
    }
}
