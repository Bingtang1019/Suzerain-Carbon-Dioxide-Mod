using System;
using Oikonomia;

namespace VoteCourtTest
{
    













    internal static class PreCourtPlan
    {
        
        internal const int SeedCourtYes = 6;

        internal static int Yes(int turnNo, bool emergency, bool dictator, bool reformist, int tier)
        {
            return SeedCourtYes;      
        }

        
        internal static int BlocYesSeats(int bloc4, int attitude)
        {
            return -999;
        }

        
        internal static int[] Attitudes(int turnNo, bool emergency, bool dictator, bool reformist, int tier)
        {
            return null;
        }

        
        internal static int BribeBonus(int bloc4, int tier)
        {
            return 0;
        }

        


        internal static CourtOutcome Sync(string decreeName, int turnNo,
            bool? emergency, bool? dictator, bool? reformist, int? bribeTier,
            Oikonomia.CourtIntReader reader, Oikonomia.CourtIntWriter writer)
        {
            var o = new CourtOutcome();
            o.Ran = true;
            o.Complete = true;
            o.TurnNo = turnNo;
            o.Emergency = emergency == true;
            o.Dictator = dictator == true;
            o.Reformist = reformist == true;
            o.Bribe = bribeTier.HasValue ? bribeTier.Value : 0;
            o.Modifier = new int[] { 0, 0, 0, 0 };
            o.Att = new int[] { 0, 0, 0, 0 };
            o.BlocYes = new int[] { 0, 0, 0, 0 };
            o.Yes = SeedCourtYes;       
            o.Pass = o.Yes >= Oikonomia.VoteUiData.CourtThreshold;
            o.Wrote = 0;                
            o.Verified = false;
            o.Message = "（2.17.41）没有计票器：合宪票 = 种子常量 6";
            return o;
        }
    }

    











    internal static class PreDecreePlan
    {
        internal const string TargetShort = "Our06";

        
        internal static readonly int[] Our06Attitudes =
            new int[] { 3, 2, 2, 1, 2, 2, -1, 1, 0, 1, 0 };

        internal const int CourtYesSeed = 6;

        internal static bool IsTarget(string decreeName)
        {
            return string.Equals(Oikonomia.VoteUiData.ShortDecree(decreeName ?? ""), TargetShort,
                StringComparison.Ordinal);
        }

        
        internal static int[] ExpectedAttitudes(string decreeName)
        {
            if (!IsTarget(decreeName)) return null;
            var copy = new int[Our06Attitudes.Length];
            Array.Copy(Our06Attitudes, copy, copy.Length);
            return copy;
        }

        
        internal static int[] ExpectedCourtBase(string decreeName)
        {
            return null;
        }

        
        internal static string[] CourtBaseVars(string decreeName)
        {
            return new string[0];
        }

        
        internal static int[] Base(int turnNo, bool emergency, bool dictator, bool reformist)
        {
            if (emergency) return new int[] { 2, 2, 1, -2 };
            int old = turnNo >= 2 ? -2 : 0;
            int refl = dictator ? -2 : (reformist ? 2 : 0);
            return new int[] { old, old, 0, refl };
        }

        internal static readonly int[] BribeCap = new int[] { 2, 0, 1, 1 };

        
        internal static int[] CourtAttitudes(int turnNo, bool emergency, bool dictator, bool reformist, int tier)
        {
            int[] b = Base(turnNo, emergency, dictator, reformist);
            var att = new int[4];
            for (int i = 0; i < 4; i++)
            {
                int bonus = tier <= 0 ? 0 : Math.Min(tier, BribeCap[i]);
                int v = b[i] + bonus;
                if (v < -3) v = -3;
                if (v > 3) v = 3;
                att[i] = v;
            }
            return att;
        }

        
        internal static int Yes(int[] att4)
        {
            if (att4 == null) return 0;
            int[] seats = new int[] { 3, 2, 3, 3 };
            int sum = 0;
            for (int i = 0; i < 4; i++)
            {
                int a = att4[i];
                if (a < -3) a = -3;
                if (a > 3) a = 3;
                int yes = seats[i] >= 3 ? a + 1 : a;
                if (yes < 0) yes = 0;
                if (yes > seats[i]) yes = seats[i];
                sum += yes;
            }
            return sum;
        }
    }
}
