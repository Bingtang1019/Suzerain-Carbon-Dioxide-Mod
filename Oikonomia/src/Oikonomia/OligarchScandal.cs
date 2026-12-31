using System;

namespace Oikonomia
{
    











    internal static class OligarchScandal
    {
        internal const string KeyMarcelDeal = "BaseGameSupport.Journal_Turn02_StruckDealWithMarcel";
        internal const string KeyMediaCensored = "BaseGame.Situation_Law_MediaCensored";
        internal const string KeySecretPolice = "BaseGame.Policy_Order_SecretStatePolice";
        internal const string KeyNationalization = "BaseGame.HeartOfSordland_Nationalization";
        internal const string KeyMediaBias = "BaseGame.Situation_Law_MediaBias";
        internal const string KeySeverity = "BaseGame.LeakedScandals_Severity";
        
        
        
        
        
        
        internal const string KeyPublicOpinion = "BaseGame.Public_Opinion";

        
        internal const int SeverityPerTurn = 1;
        internal const int PublicOpinionPerTurn = -2;

        


        internal static bool IsExempted(Func<string, bool> isTrue, Func<string, int, int, int> readInt)
        {
            try
            {
                if (isTrue != null)
                {
                    if (isTrue(KeyMarcelDeal)) return true;
                    if (isTrue(KeyMediaCensored)) return true;
                    if (isTrue(KeySecretPolice)) return true;
                    if (isTrue(KeyMediaBias))
                    {
                        int nat = readInt == null ? 0 : readInt(KeyNationalization, -100, 100);
                        if (nat >= 1) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        
        internal static void Next(int severity, int publicOpinion, out int nextSeverity, out int nextPublicOpinion)
        {
            nextSeverity = severity + SeverityPerTurn;
            nextPublicOpinion = publicOpinion + PublicOpinionPerTurn;
        }

        
        internal static string BuildInstruction()
        {
            return KeySeverity + " = " + KeySeverity + " + " + SeverityPerTurn + "; "
                 + KeyPublicOpinion + " = " + KeyPublicOpinion + " + (" + PublicOpinionPerTurn + ");";
        }
    }
}
