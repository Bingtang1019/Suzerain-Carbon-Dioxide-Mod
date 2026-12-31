using System;

namespace Oikonomia
{
    





















    internal static class PreU182Plan
    {
        
        internal const bool InteractableFollowsDisabled = true;

        



        internal static bool Disabled(bool alreadyPaid, int? wealth, int tier)
        {
            bool poor = wealth.HasValue && tier > wealth.Value;
            return alreadyPaid || poor;
        }

        



        internal static bool Clickable(bool alreadyPaid, int? wealth, int tier)
        {
            return !Disabled(alreadyPaid, wealth, tier);
        }
    }
}
