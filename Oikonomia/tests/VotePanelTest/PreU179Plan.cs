using System;

namespace Oikonomia
{
    


















    internal static class PreU179Plan
    {
        
        
        
        internal const float TierIconSide = 26f;
        internal const float TierIconLeftOffset = 14f;
        internal const float TierIconTopOffset = 11f;
        internal const float TierTickStart = 46f;
        internal const float TierTickCyOffset = 24f;
        internal const float TierTickW = 4f, TierTickH = 16f, TierTickGap = 4f;
        internal const float TierGainTextLeftOffset = 74f;
        internal const float TierHeadTop = 11f, TierHeadBottom = 37f;

        internal static VotePanelV2Plan.Box TierIconBox(int i)
        {
            VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
            float x = b.X1 + TierIconLeftOffset;
            float y = b.Y1 + TierIconTopOffset;
            return new VotePanelV2Plan.Box(x, y, x + TierIconSide, y + TierIconSide);
        }

        internal static VotePanelV2Plan.Box TierTickBox(int i, int k)
        {
            VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
            float x = b.X1 + TierTickStart + k * (TierTickW + TierTickGap);
            float cy = b.Y1 + TierTickCyOffset;
            return new VotePanelV2Plan.Box(x, cy - TierTickH * 0.5f, x + TierTickW, cy + TierTickH * 0.5f);
        }

        internal static VotePanelV2Plan.Box TierGainText(int i)
        {
            VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
            return new VotePanelV2Plan.Box(b.X1 + TierGainTextLeftOffset, b.Y1 + TierHeadTop,
                b.X2 - 12f, b.Y1 + TierHeadBottom);
        }

        internal static VotePanelV2Plan.Box TierPayText(int i)
        {
            VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
            return new VotePanelV2Plan.Box(b.X1 + 12f, b.Y1 + TierHeadBottom,
                b.X2 - 12f, VotePanelSelfPlan.TierChooseButton(i).Y1);
        }

        
        
        
        internal const bool TierCardFaceOn = false;
        internal const float TierHeadRuleY = 0f, TierHeadRuleH = 0f;
        internal const float TierFootRuleGap = 0f, TierFootRuleH = 0f;
        internal const float TierCardArchiveInset = 0f, TierCardArchiveW = 0f;
        internal const float TierCardArchiveCornerLen = 0f, TierCardArchiveCornerW = 0f;
        internal const float TierCardArchiveAlpha = 0f;
        internal const float TierCardRuleAlpha = 0f;
        internal const float TierCardHoverWashAlpha = 0f;
        internal const float TierCardWatermarkAlpha = 0f;
        internal const float TierCardGrainColorAlpha = 0f;
        internal const float TierCardGrainEffectiveMax = 0f;
        internal const float TierCardNameRuleW = 0f, TierCardNameRuleAlpha = 0f;
        internal const float TierCardStampBarH = 0f, TierCardStampBarBottomInset = 0f;
        internal const float TierCardGradTopAlpha = 0f, TierCardGradBottomAlpha = 0f;
        internal const float TierCardFrameNormalAlpha = 1f;
        internal static VotePanelV2Plan.Rgb TierCardFrameNormal { get { return VotePanelV2Plan.GoldDim; } }
        internal const float TierPayFontSize = 28f;
        internal const float TierPayLetterSpacing = 0f;

        internal static VotePanelV2Plan.Box TierCardWatermarkBox(int i)
        {
            VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i), pay = TierPayText(i);
            float cx = (b.X1 + b.X2) * 0.5f, cy = (pay.Y1 + pay.Y2) * 0.5f;
            const float half = 84f;   
            return new VotePanelV2Plan.Box(cx - half, cy - half, cx + half, cy + half);
        }

        internal static VotePanelV2Plan.Box TierCardArchiveBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box TierCardHeadRuleBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box TierCardFootRuleBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box TierCardNameRuleBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box TierCardStampBarBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
    }
}
