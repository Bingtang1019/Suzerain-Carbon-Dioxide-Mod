using System;

namespace VotePanelTest
{
    













    internal static class PreFactionPlan
    {
        
        internal const bool FactionColoring = false;

        
        internal const float SealTextFontSize = 28f;

        
        internal const bool SealTextLetterSpaced = false;

        
        internal static int ParliamentFactionAt(int barCell, int?[] attitudes) { return -1; }

        
        internal static int CourtBlocAt(int seat, int chiefBloc4) { return -1; }

        
        internal static Oikonomia.VotePanelV2Plan.Rgb[] FactionColors()
        {
            var a = new Oikonomia.VotePanelV2Plan.Rgb[Oikonomia.VoteUiData.Cells.Length];
            for (int i = 0; i < a.Length; i++) a[i] = Oikonomia.VotePanelV2Plan.Green;
            return a;
        }
    }
}
