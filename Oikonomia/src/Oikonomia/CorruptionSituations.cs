












using System;
using BepInEx.Logging;

namespace Oikonomia
{
    internal static class CorruptionSituations
    {
        
        internal const string Prefix = "BaseGame.OI_Corrupt_";

        

        


        internal static string TierVar(int track, int tier)
        {
            string t = track == CorruptionCore.TrackAdmin ? "Admin"
                     : track == CorruptionCore.TrackDonation ? "Donation"
                     : track == CorruptionCore.TrackCapacity ? "Capacity"
                     : ("Track" + track);
            return Prefix + t + "_" + tier;
        }

        
        internal static string[] AllTierVars()
        {
            var list = new string[18];
            int n = 0;
            for (int t = 0; t < 3; t++)
                for (int k = CorruptionCore.MinTier; k <= CorruptionCore.MaxTier; k++)
                    list[n++] = TierVar(t, k);
            return list;
        }

        

        private static ManualLogSource _log;

        internal static void Init(ManualLogSource log)
        {
            _log = log;
            try { Corruption.Init(log); } catch { }
        }

        internal static void OnAfterDataReady() { if (!EconomyConfig.CorruptionOn) return; Corruption.OnAfterDataReady(); }
        internal static void OnGameLoaded() { if (!EconomyConfig.CorruptionOn) return; Corruption.OnGameLoaded(); }
        internal static void OnTurn(int turn) { if (!EconomyConfig.CorruptionOn) return; Corruption.OnTurn(turn); }

        
        internal static void ForceLog()
        {
            if (!EconomyConfig.CorruptionOn) return;
            Corruption.Recompute("手动", true);
        }

        internal static ManualLogSource Log { get { return _log; } }
    }
}
