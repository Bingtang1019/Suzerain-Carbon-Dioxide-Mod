

































using System;

namespace Oikonomia
{
    internal static class L10n
    {
        
        internal const string DefaultLang = "zh";

        
        internal static string Lang = DefaultLang;

        
        internal static string Source = "default";

        



        internal static int? CurrentLanguage;

        



        internal static string T(string zh, string en)
        {
            if (Lang == "en" && !string.IsNullOrEmpty(en)) return en;
            return zh;
        }

        
        internal static string T(string zh)
        {
            return zh;
        }

        



        private static string ParseExplicitCfg(string cfgValue)
        {
            try
            {
                if (string.IsNullOrEmpty(cfgValue)) return null;
                string s = cfgValue.Trim().ToLowerInvariant();
                if (s == "zh") return "zh";
                if (s == "en") return "en";
                return null;
            }
            catch { return null; }
        }

        



        internal static string NormalizeCfg(string cfgValue)
        {
            string explicitCfg = ParseExplicitCfg(cfgValue);
            return explicitCfg ?? DefaultLang;
        }

        
        private static void Commit(string lang, string source, Action<string> log)
        {
            Lang = lang;
            Source = source;
            CurrentLanguage = null;

            try
            {
                if (log != null)
                    log("[OI][i18n] lang=" + lang + " source=" + source + " CurrentLanguage=-");
            }
            catch { }
        }

        







        internal static void Resolve(string cfgValue, Action<string> log)
        {
            string explicitCfg = ParseExplicitCfg(cfgValue);

            if (explicitCfg != null)
            {
                Commit(explicitCfg, "cfg", log);      
                return;
            }

            Commit(DefaultLang, "fallback", log);      
        }

        
        internal struct ProbeInfo
        {
            public string lang;
            public string source;
            public int? currentLanguage;

            public override string ToString()
            {
                return "lang=" + lang + " source=" + source
                       + " CurrentLanguage=" + (currentLanguage.HasValue ? currentLanguage.Value.ToString() : "-");
            }
        }

        
        internal static ProbeInfo Probe()
        {
            return new ProbeInfo { lang = Lang, source = Source, currentLanguage = CurrentLanguage };
        }
    }
}
