using System;
using System.Collections.Generic;

namespace VotePanelTest
{
    















    internal static class GateEval
    {
        private struct V
        {
            internal bool IsNil;
            internal bool B;
        }

        private static V Nil() { return new V { IsNil = true, B = false }; }
        private static V Bool(bool b) { return new V { IsNil = false, B = b }; }
        private static bool Truth(V v) { return !v.IsNil && v.B; }

        private static bool Eq(V a, V b)
        {
            if (a.IsNil || b.IsNil) return a.IsNil && b.IsNil;   
            return a.B == b.B;
        }

        private static bool IsIdentChar(char c)
        {
            return c == '_' || c == '.' || (c >= '0' && c <= '9')
                || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        
        internal static bool? Eval(string expr, IDictionary<string, bool> vars)
        {
            return EvalCore(expr, vars, null);
        }

        












        internal static bool? EvalDeclared(string expr, IDictionary<string, bool> vars, ISet<string> declared)
        {
            return EvalCore(expr, vars, declared);
        }

        private static List<string> Tokenize(string expr)
        {
            var tokens = new List<string>();
            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];
                if (char.IsWhiteSpace(c)) continue;
                if (c == '(' || c == ')') { tokens.Add(c.ToString()); continue; }
                if (c == '=' && i + 1 < expr.Length && expr[i + 1] == '=') { tokens.Add("=="); i++; continue; }
                if (c == '~' && i + 1 < expr.Length && expr[i + 1] == '=') { tokens.Add("~="); i++; continue; }
                if (c == '!' && i + 1 < expr.Length && expr[i + 1] == '=') { tokens.Add("!="); i++; continue; }
                if (c == '&' && i + 1 < expr.Length && expr[i + 1] == '&') { tokens.Add("&&"); i++; continue; }
                if (c == '|' && i + 1 < expr.Length && expr[i + 1] == '|') { tokens.Add("||"); i++; continue; }
                if (IsIdentChar(c))
                {
                    int j = i;
                    while (j < expr.Length && IsIdentChar(expr[j])) j++;
                    tokens.Add(expr.Substring(i, j - i));
                    i = j - 1;
                    continue;
                }
                return null;      
            }
            return tokens;
        }

        private static bool IsOperator(string t)
        {
            return t == "(" || t == ")" || t == "==" || t == "~=" || t == "!=" || t == "&&" || t == "||";
        }

        private static bool? EvalCore(string expr, IDictionary<string, bool> vars, ISet<string> declared)
        {
            if (string.IsNullOrEmpty(expr)) return null;
            var tokens = Tokenize(expr);
            if (tokens == null) return null;

            if (declared != null)
            {
                for (int i = 0; i < tokens.Count; i++)
                {
                    string t = tokens[i];
                    if (IsOperator(t)) continue;
                    if (t == "true" || t == "false") continue;
                    if (!declared.Contains(t)) return false;   
                }
            }

            int p = 0;
            V v = ParseOr(tokens, ref p, vars);
            if (v.IsNil && p == 0 && tokens.Count == 0) return null;
            if (p != tokens.Count) return null;
            return Truth(v);
        }

        private static string Peek(List<string> t, int p)
        {
            return p >= t.Count ? null : t[p];
        }

        private static V ParseOr(List<string> t, ref int p, IDictionary<string, bool> vars)
        {
            V a = ParseAnd(t, ref p, vars);
            while (Peek(t, p) == "||")
            {
                p++;
                V b = ParseAnd(t, ref p, vars);
                a = Bool(Truth(a) || Truth(b));
            }
            return a;
        }

        private static V ParseAnd(List<string> t, ref int p, IDictionary<string, bool> vars)
        {
            V a = ParseCmp(t, ref p, vars);
            while (Peek(t, p) == "&&")
            {
                p++;
                V b = ParseCmp(t, ref p, vars);
                a = Bool(Truth(a) && Truth(b));
            }
            return a;
        }

        private static V ParseCmp(List<string> t, ref int p, IDictionary<string, bool> vars)
        {
            V a = ParsePrimary(t, ref p, vars);
            string op = Peek(t, p);
            if (op == "==" || op == "~=" || op == "!=")
            {
                p++;
                V b = ParsePrimary(t, ref p, vars);
                bool eq = Eq(a, b);
                return Bool(op == "==" ? eq : !eq);
            }
            return a;
        }

        private static V ParsePrimary(List<string> t, ref int p, IDictionary<string, bool> vars)
        {
            string tok = Peek(t, p);
            if (tok == null) return Nil();
            if (tok == "(")
            {
                p++;
                V v = ParseOr(t, ref p, vars);
                if (Peek(t, p) == ")") p++;
                return v;
            }
            p++;
            if (tok == "true") return Bool(true);
            if (tok == "false") return Bool(false);
            bool b;
            if (vars != null && vars.TryGetValue(tok, out b)) return Bool(b);
            return Nil();       
        }
    }
}
