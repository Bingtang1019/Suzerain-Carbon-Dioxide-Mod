using System;
using System.Text;

namespace Oikonomia
{
    

























    internal static class OwnDecreeLimitCore
    {
        
        
        

        
        internal const int TierUnknown = -1;
        
        internal const int TierDanger = 0;
        
        internal const int TierUnstable = 1;
        
        internal const int TierStable = 2;
        
        internal const int TierGrowing = 3;

        
        internal static string TierName(int tier)
        {
            switch (tier)
            {
                case TierDanger: return "危险";
                case TierUnstable: return "不稳定";
                case TierStable: return "稳定";
                case TierGrowing: return "增长";
                default: return "未知";
            }
        }

        

        




        public static int Compute(
            int baseValue,
            int ministryCount, int ministryBonus, int ministryTotal, int ministryFullBonus,
            int economyTier,
            int dangerDelta, int unstableDelta, int stableDelta, int growingDelta,
            bool constitutionPassed, int constitutionBonus,
            bool emergency, int emergencyBonus,
            bool anyCrisis, int crisisPenalty,
            bool corruption, int corruptionPenalty,
            bool protests, int unrestPenalty,
            bool revolt, int revoltPenalty,
            int floor, out string detail)
        {
            var sb = new StringBuilder();
            int total = baseValue;
            sb.Append("基础 ").Append(baseValue);

            if (ministryCount > 0)
            {
                int d = ministryCount * ministryBonus;
                total += d;
                sb.Append(" + 部门预算×").Append(ministryCount).Append("(").Append(Signed(d)).Append(")");
                if (ministryTotal > 0 && ministryCount >= ministryTotal && ministryFullBonus != 0)
                {
                    total += ministryFullBonus;
                    sb.Append(" + 四部门齐全(").Append(Signed(ministryFullBonus)).Append(")");
                }
            }

            
            int ecoDelta = 0;
            switch (economyTier)
            {
                case TierDanger: ecoDelta = dangerDelta; break;
                case TierUnstable: ecoDelta = unstableDelta; break;
                case TierStable: ecoDelta = stableDelta; break;
                case TierGrowing: ecoDelta = growingDelta; break;
                default: ecoDelta = 0; break;
            }
            if (ecoDelta != 0)
            {
                total += ecoDelta;
                sb.Append(" + 经济").Append(TierName(economyTier)).Append("(").Append(Signed(ecoDelta)).Append(")");
            }
            else
            {
                sb.Append(" · 经济").Append(TierName(economyTier)).Append("(0)");
            }

            if (constitutionBonus != 0 && constitutionPassed)
            {
                total += constitutionBonus;
                sb.Append(" + 宪法通过(").Append(Signed(constitutionBonus)).Append(")");
            }
            if (emergencyBonus != 0 && emergency)
            {
                total += emergencyBonus;
                sb.Append(" + 紧急状态(").Append(Signed(emergencyBonus)).Append(")");
            }
            if (crisisPenalty != 0 && anyCrisis)
            {
                total += crisisPenalty;
                sb.Append(" − 危机(").Append(Signed(crisisPenalty)).Append(")");
            }
            if (corruptionPenalty != 0 && corruption)
            {
                total += corruptionPenalty;
                sb.Append(" − 腐败(").Append(Signed(corruptionPenalty)).Append(")");
            }
            if (unrestPenalty != 0 && protests)
            {
                total += unrestPenalty;
                sb.Append(" − 和平抗议(").Append(Signed(unrestPenalty)).Append(")");
            }
            if (revoltPenalty != 0 && revolt)
            {
                total += revoltPenalty;
                sb.Append(" − 全国起义(").Append(Signed(revoltPenalty)).Append(")");
            }

            int raw = total;
            if (total < floor)
            {
                total = floor;
                sb.Append(" → 触底取 ").Append(floor);
            }
            sb.Append(" = ").Append(total).Append("（每回合）");
            if (raw != total) sb.Append("〔原始 ").Append(raw).Append("〕");
            detail = sb.ToString();
            return total;
        }

        

        


















        public static int ResolveTurnNo(int flowTurn, int saveTurn)
        {
            if (flowTurn >= 1) return flowTurn;
            if (saveTurn >= 1) return saveTurn;
            return -1;
        }

        




        public static int SignedThisTurn(int storedTurn, int storedSignedThisTurn, int currentTurn)
        {
            if (currentTurn < 0) return storedSignedThisTurn < 0 ? 0 : storedSignedThisTurn;
            if (currentTurn != storedTurn) return 0;
            return storedSignedThisTurn < 0 ? 0 : storedSignedThisTurn;
        }

        
        public static bool QuotaExhausted(int signedThisTurn, int limit)
        {
            return signedThisTurn >= limit;
        }

        private static string Signed(int v) { return v >= 0 ? ("+" + v) : v.ToString(); }
    }
}
