namespace VotePanelTest
{
    



    internal static class PreAdjustPlan
    {
        internal const float TitleY1 = 124f, TitleY2 = 185f;
        internal const float LeftHeaderY1 = 214f, LeftHeaderY2 = 268f;
        internal const float RightHeaderY1 = 216f, RightHeaderY2 = 268f;
        internal const float FinishY1 = 912f, FinishY2 = 978.88f;
        internal const float FinishW = 150f, FinishH = 66.88f;
        internal const float TierAreaY1 = 620f, TierAreaY2 = 902f;
        internal const float AttTop0 = 424f, AttH = 43f, AttStep = 49f;

        internal static float AttTop(int i) { return AttTop0 + i * AttStep; }
        internal static float AttBottom(int i) { return AttTop(i) + AttH; }
    }
}
