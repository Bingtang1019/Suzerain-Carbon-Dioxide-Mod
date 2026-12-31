using System.Globalization;
using System.Text;
using Oikonomia;

namespace VotePanelTest
{
    










    internal static class PreAdjust2Plan
    {
        internal const float LeftHeaderTextY1 = 210f, LeftHeaderTextY2 = 264f;
        internal const float RightHeaderTextY1 = 212f, RightHeaderTextY2 = 264f;
        internal const float TierBlockTop = 641f, TierBlockBottom = 881f, TierBlockH = 240f;

        
        internal static string OldSeedLua()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < VoteSeedPlan.Our06Attitudes.Length; i++)
            {
                sb.Append("BaseGame.OI_Att_Our06_")
                    .Append((i + 1).ToString(CultureInfo.InvariantCulture))
                    .Append(" = ")
                    .Append(VoteSeedPlan.Our06Attitudes[i].ToString(CultureInfo.InvariantCulture))
                    .Append("; ");
            }
            sb.Append("BaseGame.OI_CourtYes_Our06 = 6; BaseGame.OI_AttSeed_Our06 = 1; ");
            return sb.ToString();
        }
    }
}
