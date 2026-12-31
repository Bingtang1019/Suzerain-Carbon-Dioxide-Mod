namespace Oikonomia
{
    










    internal static class PreCompactPlan
    {
        
        internal const float TierBlockTop = 641f, TierBlockBaseBottom = 881f, TierBlockGrowDown = 18f;
        internal static float TierBlockBottom { get { return TierBlockBaseBottom + TierBlockGrowDown; } }
        internal const float TierBlockW = 262f;

        internal static VotePanelV2Plan.Box TierBlock(int i)
        {
            float x = VotePanelSelfPlan.TierBlockX0 + i * (TierBlockW + VotePanelSelfPlan.TierBlockGap);
            return new VotePanelV2Plan.Box(x, TierBlockTop, x + TierBlockW, TierBlockBottom);
        }

        
        
        internal static VotePanelV2Plan.Box TierPayText(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            return new VotePanelV2Plan.Box(b.X1, b.Y1 + 22f, b.X2, b.Y1 + 66f);
        }

        
        internal static VotePanelV2Plan.Box TierGainText(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            return new VotePanelV2Plan.Box(b.X1, b.Y1 + 76f, b.X2, b.Y1 + 116f);
        }

        
        internal const float TierChooseSide = 100f;

        internal static VotePanelV2Plan.Box TierChooseButton(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float s = TierChooseSide;
            float cx = (b.X1 + b.X2) * 0.5f;
            float bottom = b.Y2 - VotePanelSelfPlan.TierChooseBottomInset;
            return new VotePanelV2Plan.Box(cx - s * 0.5f, bottom - s, cx + s * 0.5f, bottom);
        }

        
        internal const float TierIconSide = 44f, TierIconTopOffset = 78f;

        internal static VotePanelV2Plan.Box TierIconBox(int i)
        {
            VotePanelV2Plan.Box b = TierBlock(i);
            float cx = (b.X1 + b.X2) * 0.5f;
            return new VotePanelV2Plan.Box(cx - TierIconSide * 0.5f, b.Y1 + TierIconTopOffset,
                cx + TierIconSide * 0.5f, b.Y1 + TierIconTopOffset + TierIconSide);
        }

        
        internal static VotePanelV2Plan.Box TierCardFrameBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box TierCardBadgeBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box TierTickBox(int i, int k)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal const int TierTickCount = 0;
        internal const float TierCardFrameW = 0f, TierCardFrameSelW = 0f;
        internal static string TierHeadLabel(int tier) { return ""; }
        internal static string TierPaidLabel(int tier) { return ""; }

        
        internal const string FinishText = "Finish";

        
        internal const float BlocColorBarW = 4f;
        internal const float BlocVoteW = 96f;

        internal static VotePanelV2Plan.Box BlocRowTitle(int i)
        {
            VotePanelV2Plan.Box r = VotePanelSelfPlan.BlocRow(i);
            return new VotePanelV2Plan.Box(r.X1 + 78f, r.Y1 + 14f, r.X2 - 96f, r.Y1 + 58f);
        }

        
        internal static VotePanelV2Plan.Box BlocRowVote(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }

        
        internal static VotePanelV2Plan.Box BlocAttText(int i)
        {
            VotePanelV2Plan.Box r = VotePanelSelfPlan.BlocRow(i);
            return new VotePanelV2Plan.Box(r.X1 + 78f, r.Y1 + 70f, r.X2 - 12f, r.Y1 + 98f);
        }

        
        internal static VotePanelV2Plan.Box BlocDotBox(int i)
        {
            VotePanelV2Plan.Box r = VotePanelSelfPlan.BlocRow(i);
            return new VotePanelV2Plan.Box(r.X1 + 18f, r.Y1 + 18f, r.X1 + 58f, r.Y1 + 58f);
        }
        internal static VotePanelV2Plan.Box BlocPipBox(int i, int k)
        {
            VotePanelV2Plan.Box r = VotePanelSelfPlan.BlocRow(i);
            float px = r.X1 + 78f + k * 15f;
            float py = r.Y1 + 60f;
            return new VotePanelV2Plan.Box(px, py, px + 10f, py + 10f);
        }

        
        internal const int ChiefJusticeDotIndex = -1;
        internal static VotePanelV2Plan.Box CourtChiefRingBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal const float CourtRulerY = 0f;
        internal static VotePanelV2Plan.Box CourtRulerBaseBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box CourtRulerPointerBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static VotePanelV2Plan.Box CourtRulerNumberBox()
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }
        internal static int CourtRulerTickCount() { return 0; }
        internal static int CourtRulerThresholdTick() { return -1; }
        internal static VotePanelV2Plan.Box CourtRulerTickBox(int i)
        {
            return new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
        }

        
        internal static string BlocVoteText(int bloc4, int? yes) { return ""; }

        
        internal const float AttitudeLeftFontSize = 23f, AttitudeBadgeFontSize = 21f;
        internal const float AttitudeInkLift = 0f;
    }
}
