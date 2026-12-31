namespace VotePanelTest
{
    











    internal static class PreGatePlan
    {
        
        internal const string ParliamentMessage = "议会否决了该法令（弱总统令需议会与最高法院同时同意）。";

        
        internal const string CourtMessage = "最高法院裁定该法令违宪。";

        
        internal const string ParliamentCondition =
            "BaseGame.Policy_Law_Decree_Weaker == true && BaseGame.Reform_Reform_AssemblyVote_Success == false";

        
        internal const string CourtCondition =
            "(BaseGame.Policy_Law_Decree_Weaker == true || (BaseGame.Policy_Law_Decree_Weaker == false && BaseGame.Policy_Law_Decree_Stronger == false)) && BaseGame.Reform_Autocrat_CourtVote_Success == false";

        
        internal static string ParliamentConditionFor(string decreeName)
        {
            return ParliamentCondition;
        }

        internal static string CourtConditionFor(string decreeName)
        {
            return CourtCondition;
        }

        
        internal const string ReformAssemblyVar = "BaseGame.Reform_Reform_AssemblyVote_Success";
        internal const string ReformCourtVar = "BaseGame.Reform_Autocrat_CourtVote_Success";
    }
}
