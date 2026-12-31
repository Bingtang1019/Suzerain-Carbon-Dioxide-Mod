using System;

namespace Oikonomia
{
    















    internal static class PreU181Plan
    {
        
        internal const int CandidateCount = 3;
        
        internal const string PortraitsFolder = "Portraits/";
        
        internal const string PngSuffix = ".png";

        
        internal static string CandidatePath(int bloc, int cand)
        {
            string tok = VotePortraitPlan.Token(bloc);
            if (tok == null) return null;
            switch (cand)
            {
                case 0: return tok;
                case 1: return PortraitsFolder + tok;
                case 2: return tok + PngSuffix;
                default: return null;
            }
        }

        
        internal static int CandidateMode(int bloc, int cand)
        {
            if (VotePortraitPlan.Token(bloc) == null) return -1;
            switch (cand)
            {
                case 0: return VotePortraitPlan.ModeLoadAsset;
                case 1: return VotePortraitPlan.ModeLoadAsset;
                case 2: return VotePortraitPlan.ModeAtAddress;
                default: return -1;
            }
        }
    }
}
