using System;
using System.Globalization;

namespace Oikonomia
{
    
    
    
    
    
    
    
    
    
    
    
    
    

    



















    internal static class LuaExpr
    {
        
        internal enum Op
        {
            Equal = 0,
            NotEqual = 1,
            Greater = 2,
            GreaterOrEqual = 3,
            Less = 4,
            LessOrEqual = 5
        }

        
        internal const int MaxLength = 200;

        internal static string OpText(Op op)
        {
            switch (op)
            {
                case Op.Equal: return "==";
                case Op.NotEqual: return "!=";
                case Op.Greater: return ">";
                case Op.GreaterOrEqual: return ">=";
                case Op.Less: return "<";
                default: return "<=";
            }
        }

        private static bool IsBodyChar(char c)
        {
            return c == '_' || c == '.'
                   || (c >= '0' && c <= '9')
                   || (c >= 'A' && c <= 'Z')
                   || (c >= 'a' && c <= 'z');
        }

        private static bool IsIdentStart(char c)
        {
            return c == '_' || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        
        internal static bool IsIdentifier(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            if (!IsIdentStart(s[0])) return false;
            for (int i = 1; i < s.Length; i++)
                if (!IsBodyChar(s[i])) return false;
            return true;
        }

        private static bool IsNumber(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            int i = 0;
            if (s[0] == '-' || s[0] == '+') i = 1;
            if (i >= s.Length) return false;
            bool digit = false, dot = false;
            for (; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '0' && c <= '9') { digit = true; continue; }
                if (c == '.' && !dot) { dot = true; continue; }
                return false;
            }
            return digit;
        }

        internal static bool IsBoolWord(string s)
        {
            return string.Equals(s, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(s, "false", StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryParseBoolWord(string s, out bool value)
        {
            value = false;
            if (string.IsNullOrEmpty(s)) return false;
            if (string.Equals(s, "true", StringComparison.OrdinalIgnoreCase)) { value = true; return true; }
            if (string.Equals(s, "false", StringComparison.OrdinalIgnoreCase)) { value = false; return true; }
            
            
            if (s == "1") { value = true; return true; }
            if (s == "0") { value = false; return true; }
            return false;
        }

        private static bool IsLiteral(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            if (IsBoolWord(s)) return true;
            return IsNumber(s);
        }

        




        internal static bool TryParse(string expr, out string variable, out Op op, out string literal)
        {
            variable = null;
            literal = null;
            op = Op.Equal;

            if (string.IsNullOrEmpty(expr)) return false;
            string s = expr.Trim();
            if (s.Length == 0 || s.Length > MaxLength) return false;

            
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '&' || c == '|' || c == '(' || c == ')' || c == '[' || c == ']'
                    || c == '"' || c == '\'' || c == '{' || c == '}')
                    return false;
            }

            
            int pos = -1, oplen = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                char n = (i + 1 < s.Length) ? s[i + 1] : '\0';
                if (n == '=')
                {
                    if (c == '>') { pos = i; oplen = 2; op = Op.GreaterOrEqual; break; }
                    if (c == '<') { pos = i; oplen = 2; op = Op.LessOrEqual; break; }
                    if (c == '=') { pos = i; oplen = 2; op = Op.Equal; break; }
                    if (c == '!') { pos = i; oplen = 2; op = Op.NotEqual; break; }
                }
                if (c == '>') { pos = i; oplen = 1; op = Op.Greater; break; }
                if (c == '<') { pos = i; oplen = 1; op = Op.Less; break; }
                
                if (c == '=' || c == '!') return false;
            }
            if (pos <= 0 || oplen == 0) return false;

            string left = s.Substring(0, pos).Trim();
            string right = s.Substring(pos + oplen).Trim();

            if (!IsIdentifier(left)) return false;
            if (!IsLiteral(right)) return false;

            variable = left;
            literal = right;
            return true;
        }

        




        internal static bool TryCompare(string leftRaw, Op op, string literal, out bool result)
        {
            result = false;
            if (leftRaw == null || literal == null) return false;
            string left = leftRaw.Trim();
            if (left.Length == 0) return false;

            
            if (IsBoolWord(literal))
            {
                bool lit;
                if (!TryParseBoolWord(literal, out lit)) return false;
                bool lv;
                if (!TryParseBoolWord(left, out lv)) return false;
                switch (op)
                {
                    case Op.Equal: result = lv == lit; return true;
                    case Op.NotEqual: result = lv != lit; return true;
                    default: return false;      
                }
            }

            
            if (IsNumber(literal))
            {
                double ln, rn;
                if (!double.TryParse(left, NumberStyles.Float, CultureInfo.InvariantCulture, out ln)) return false;
                if (!double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out rn)) return false;
                switch (op)
                {
                    case Op.Equal: result = ln == rn; return true;
                    case Op.NotEqual: result = ln != rn; return true;
                    case Op.Greater: result = ln > rn; return true;
                    case Op.GreaterOrEqual: result = ln >= rn; return true;
                    case Op.Less: result = ln < rn; return true;
                    case Op.LessOrEqual: result = ln <= rn; return true;
                    default: return false;
                }
            }

            return false;
        }

        



        internal static string Shape(string expr)
        {
            string v, lit;
            Op op;
            if (TryParse(expr, out v, out op, out lit)) return "cmp:" + OpText(op);

            if (string.IsNullOrEmpty(expr)) return "空";
            if (expr.IndexOf("||", StringComparison.Ordinal) >= 0) return "or";
            if (expr.IndexOf("&&", StringComparison.Ordinal) >= 0) return "and";
            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];
                if (c == '>' || c == '<' || c == '=' || c == '!') return "cmp杂";
            }
            return "单名";
        }

        
        internal static string Text(Tri t)
        {
            switch (t)
            {
                case Tri.True: return "真";
                case Tri.False: return "假";
                default: return "**未知**";
            }
        }
    }
}
