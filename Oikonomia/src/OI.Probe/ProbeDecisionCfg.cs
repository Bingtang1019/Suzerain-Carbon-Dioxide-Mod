using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Oikonomia.Probe
{
    






















    internal sealed class ProbeDecisionCfg
    {
        
        
        public bool P1;
        
        public bool P1B;
        
        public bool P2;
        
        public bool P3;
        
        public bool P4;
        
        public bool P4C;
        
        public bool P4D;
        
        public bool P4E;
        
        public bool P5;
        
        public bool P5B;

        
        
        public string P2Marker = "\u200bOI_SENT_DP";
        
        public int P3Turn = -1;
        
        public int P3Step = -1;
        
        public int P3Priority = -1;

        
        public bool AllOff
        {
            get { return !(P1 || P1B || P2 || P3 || P4 || P4C || P4D || P4E || P5 || P5B); }
        }

        
        public bool P3Lazy
        {
            get { return P3Turn < 1 || P3Step < 1; }
        }

        
        public static ProbeDecisionCfg Parse(string raw)
        {
            var c = new ProbeDecisionCfg();
            if (raw == null) return c;
            try
            {
                c.P1 = ReadBool(raw, "probeP1");
                c.P1B = ReadBool(raw, "probeP1b");
                c.P2 = ReadBool(raw, "probeP2");
                c.P3 = ReadBool(raw, "probeP3");
                c.P4 = ReadBool(raw, "probeP4");
                c.P4C = ReadBool(raw, "probeP4c");
                c.P4D = ReadBool(raw, "probeP4d");
                c.P4E = ReadBool(raw, "probeP4e");
                c.P5 = ReadBool(raw, "probeP5");
                c.P5B = ReadBool(raw, "probeP5b");

                var mk = ReadStr(raw, "probeP2Marker");
                if (!string.IsNullOrEmpty(mk)) c.P2Marker = mk;

                c.P3Turn = ReadInt(raw, "probeP3Turn", -1);
                c.P3Step = ReadInt(raw, "probeP3Step", -1);
                c.P3Priority = ReadInt(raw, "probeP3Priority", -1);

                
                if (c.P3Turn >= 1 && c.P3Step >= 1 && c.P3Priority <= 0) c.P3Priority = 1000;
            }
            catch
            {
                return new ProbeDecisionCfg();     
            }
            return c;
        }

        
        public static ProbeDecisionCfg Load(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                    return new ProbeDecisionCfg();
                return Parse(System.IO.File.ReadAllText(path, System.Text.Encoding.UTF8));
            }
            catch
            {
                return new ProbeDecisionCfg();
            }
        }

        
        public string Summary()
        {
            return "P1=" + P1 + " P1b=" + P1B + " P2=" + P2 + " P3=" + P3
                 + " P4=" + P4 + " P4c=" + P4C + " P4d=" + P4D + " P4e=" + P4E
                 + " P5=" + P5 + " P5b=" + P5B
                 + " p3(turn=" + P3Turn + ",step=" + P3Step + ",prio=" + P3Priority + ")";
        }

        
        
        
        

        
        private static bool ReadBool(string raw, string key, bool dflt = false)
        {
            try
            {
                var m = Regex.Match(raw,
                    "\"" + Regex.Escape(key) + "\"\\s*:\\s*(true|false)",
                    RegexOptions.IgnoreCase);
                if (m.Success) return m.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
            }
            catch { }
            return dflt;
        }

        
        private static string ReadStr(string raw, string key, string dflt = null)
        {
            try
            {
                var m = Regex.Match(raw,
                    "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
                if (!m.Success) return dflt ?? "";
                return Unescape(m.Groups[1].Value);
            }
            catch { return dflt ?? ""; }
        }

        
        private static int ReadInt(string raw, string key, int dflt)
        {
            try
            {
                var m = Regex.Match(raw,
                    "\"" + Regex.Escape(key) + "\"\\s*:\\s*(-?\\d+)");
                if (m.Success) return int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            }
            catch { }
            return dflt;
        }

        




        private static string Unescape(string s)
        {
            if (s == null || s.IndexOf('\\') < 0) return s ?? "";
            var sb = new System.Text.StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch != '\\' || i + 1 >= s.Length) { sb.Append(ch); continue; }
                char n = s[++i];
                switch (n)
                {
                    case 'u':
                        if (i + 4 < s.Length)
                        {
                            int code;
                            if (int.TryParse(s.Substring(i + 1, 4), NumberStyles.HexNumber,
                                             CultureInfo.InvariantCulture, out code))
                            {
                                sb.Append((char)code);
                                i += 4;
                                continue;
                            }
                        }
                        sb.Append('u');
                        break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    default: sb.Append(n); break;
                }
            }
            return sb.ToString();
        }
    }
}
