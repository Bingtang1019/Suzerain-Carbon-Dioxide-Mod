using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Oikonomia.Probe
{
    



















    internal sealed class ProbeR1Cfg
    {
        

        




        public bool R1A;

        





        public bool R1B;

        







        public bool R1Bp;

        



        public bool Kill;

        

        
        public string ExprFalse = "1 == 2";

        
        public string ExprTrue = "1 == 1";

        
        public bool AllOff
        {
            get { return !(R1A || R1B || R1Bp); }
        }

        
        public bool NeedsTargetA
        {
            get { return R1A || R1Bp; }
        }

        
        public string Summary()
        {
            return "A=" + (R1A ? "on" : "off")
                 + " B=" + (R1B ? "on" : "off")
                 + " B'=" + (R1Bp ? "on" : "off")
                 + " kill=" + (Kill ? "ON" : "off")
                 + " exprFalse=\"" + ExprFalse + "\" exprTrue=\"" + ExprTrue + "\"";
        }

        


        public static ProbeR1Cfg Parse(string raw)
        {
            var c = new ProbeR1Cfg();
            if (raw == null) return c;
            try
            {
                c.R1A = ReadBool(raw, "probeR1A");
                c.R1B = ReadBool(raw, "probeR1B");
                c.R1Bp = ReadBool(raw, "probeR1Bp");
                c.Kill = ReadBool(raw, "probeR1Kill");

                var ef = ReadStr(raw, "probeR1ExprFalse");
                if (IsSafeExpression(ef)) c.ExprFalse = ef;

                var et = ReadStr(raw, "probeR1ExprTrue");
                if (IsSafeExpression(et)) c.ExprTrue = et;

                
                if (string.Equals(c.ExprFalse, c.ExprTrue, StringComparison.Ordinal))
                {
                    c.ExprFalse = "1 == 2";
                    c.ExprTrue = "1 == 1";
                }
            }
            catch
            {
                return new ProbeR1Cfg();     
            }
            return c;
        }

        
        public static ProbeR1Cfg Load(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                    return new ProbeR1Cfg();
                return Parse(System.IO.File.ReadAllText(path, System.Text.Encoding.UTF8));
            }
            catch
            {
                return new ProbeR1Cfg();
            }
        }

        
        public const string DefaultCfgFragment =
            "  \"//─ R-1 写回能力探针（默认全关；改完必须重启，kill 键热生效）─────────────────────\": \"\",\n"
            + "  \"probeR1A\": false,\n"
            + "  \"probeR1Bp\": false,\n"
            + "  \"probeR1B\": false,\n"
            + "  \"probeR1Kill\": false,\n"
            + "  \"probeR1ExprFalse\": \"1 == 2\",\n"
            + "  \"probeR1ExprTrue\": \"1 == 1\",\n";

        
        
        
        

        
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

        
        private static string ReadStr(string raw, string key)
        {
            try
            {
                var m = Regex.Match(raw,
                    "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
                if (!m.Success) return null;
                return Unescape(m.Groups[1].Value);
            }
            catch { return null; }
        }

        





        private static bool IsSafeExpression(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length > 40) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                bool ok = (ch >= '0' && ch <= '9')
                          || (ch >= 'a' && ch <= 'z')
                          || (ch >= 'A' && ch <= 'Z')
                          || ch == ' ' || ch == '=' || ch == '!'
                          || ch == '<' || ch == '>' || ch == '.' || ch == '_';
                if (!ok) return false;
            }
            return true;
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
