using System;

namespace Oikonomia
{
    




















    internal static class CompanyPerProjectPolicy
    {
        







        internal const bool DefaultEnabled = true;

        internal const string Ssc = "SSC";
        internal const string Taurus = "Taurus";
        internal const string Underhall = "Underhall";

        





        internal static readonly string[] FlagNames = new string[]
        {
            "Journal_Turn02_ConstructionSSC",
            "Journal_Turn02_ConstructionTaurus",
            "Journal_Turn02_ConstructionUnderhall",
            
            "Turn02_InT_Corporation_SordishState",
            "Turn02_InT_Corporation_TaurusHolding",
            "Turn02_InT_Corporation_UnderhallConstruction",
        };

        
        internal static string Short(string flag)
        {
            if (flag == null) return "?";
            if (flag.IndexOf("Turn02_InT_Corporation_SordishState", StringComparison.Ordinal) >= 0) return Ssc;
            if (flag.IndexOf("Turn02_InT_Corporation_TaurusHolding", StringComparison.Ordinal) >= 0) return Taurus;
            if (flag.IndexOf("Turn02_InT_Corporation_UnderhallConstruction", StringComparison.Ordinal) >= 0) return Underhall;
            if (flag.EndsWith("SSC", StringComparison.Ordinal)) return Ssc;
            if (flag.EndsWith("Taurus", StringComparison.Ordinal)) return Taurus;
            if (flag.EndsWith("Underhall", StringComparison.Ordinal)) return Underhall;
            return "?";
        }

        










        internal static CompanyPerProjectVerdict Decide(
            string cond, bool companyOn, string h3Company, string l1Company,
            out bool result, out string project, out string wanted, out string got)
        {
            result = false; project = null; wanted = null; got = null;
            if (cond == null) return CompanyPerProjectVerdict.NullCond;
            if (!companyOn) return CompanyPerProjectVerdict.SwitchOff;
            if (cond.IndexOf('!') >= 0) return CompanyPerProjectVerdict.Bang;
            if (cond.IndexOf("== false", StringComparison.Ordinal) >= 0) return CompanyPerProjectVerdict.FalseForm;

            bool hw = cond.IndexOf("Investment_Highway", StringComparison.Ordinal) >= 0;
            bool rw = cond.IndexOf("Investment_Railway", StringComparison.Ordinal) >= 0;
            if (!hw && !rw) return CompanyPerProjectVerdict.NoProject;
            if (hw && rw) return CompanyPerProjectVerdict.TwoProjects;
            project = hw ? "H-3" : "L-1";

            string want = hw ? h3Company : l1Company;
            wanted = want;
            if (string.IsNullOrEmpty(want)) return CompanyPerProjectVerdict.NoAttribution;

            string g = null; int n = 0;
            for (int i = 0; i < FlagNames.Length; i++)
            {
                if (cond.IndexOf(FlagNames[i], StringComparison.Ordinal) < 0) continue;
                n++; g = Short(FlagNames[i]);
            }
            got = g;
            if (n != 1) return CompanyPerProjectVerdict.CompanyNotOne;

            result = string.Equals(g, want, StringComparison.Ordinal);
            return CompanyPerProjectVerdict.Answered;
        }
    }

    
    internal enum CompanyPerProjectVerdict
    {
        
        NullCond = 0,
        
        SwitchOff,
        
        Bang,
        
        FalseForm,
        
        NoProject,
        
        TwoProjects,
        
        NoAttribution,
        
        CompanyNotOne,
        
        Answered,
    }
}
