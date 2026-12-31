using System;

namespace Oikonomia
{
    



















    internal static class PreTierPlan
    {
        private static readonly string[] Old3 = { "person", "deal", "cash" };
        private static readonly string[] N3 = { "medal", "mic", "safe" };
        
        private static readonly string[][] Usp3 = new string[][]
        {
            new string[] { "usp_c_1", "usp_c_2", "usp_c_4" },
            new string[] { "usp_m_1", "usp_m_2", "usp_m_4" },
            new string[] { "usp_u_1", "usp_u_2", "usp_u_4" },
        };

        
        internal static string IconKey(int cellIndex, int tier)
        {
            int slot = VoteTierTextPlan.SlotOfTier(tier);
            if (slot < 0 || slot >= 3) return null;
            if (cellIndex == 3) return N3[slot];
            if (cellIndex >= 0 && cellIndex < Usp3.Length) return Usp3[cellIndex][slot];
            return Old3[slot];
        }

        
        internal static bool IsSelfColored(string key)
        {
            if (key == "medal" || key == "mic" || key == "safe") return true;
            return UspTierRes(key) != null;
        }

        
        internal static string TierKey(int cellIndex, int slot)
        {
            if (slot < 0 || slot >= 3) return null;
            if (cellIndex == 3) return N3[slot];
            if (cellIndex >= 0 && cellIndex < Usp3.Length) return Usp3[cellIndex][slot];
            return null;
        }

        
        internal static string TierRes(string key)
        {
            return UspTierRes(key);
        }

        private static string UspTierRes(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            for (int c = 0; c < Usp3.Length; c++)
                for (int s = 0; s < Usp3[c].Length; s++)
                    if (string.Equals(Usp3[c][s], key, StringComparison.Ordinal))
                        return "vote_tier_" + key + ".png";
            return null;
        }
    }
}
