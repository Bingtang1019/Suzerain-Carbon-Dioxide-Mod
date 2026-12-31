using System;
using System.Collections.Generic;
using System.Text;

namespace Oikonomia
{
    
























    internal static class ItemsMerge
    {
        
        internal const string WhyEmpty = "empty";                          
        internal const string WhyEmptyEntries = "empty entries";            
        internal const string WhyNoItemsArray = "no items array";           
        internal const string WhyDoubleWrapped = "double-wrapped entries";  

        
        internal sealed class Report
        {
            
            public bool Ok;

            
            public string Merged;

            
            public string Why;

            
            public bool Normalized;

            
            public int ItemsBefore = -1;

            
            public int ItemsAfter = -1;

            
            public int Added = -1;

            
            public bool PrefixPreserved;

            
            public bool SuffixPreserved;

            
            public bool OriginalPreserved;

            
            public override string ToString()
            {
                if (!Ok) return "MERGED=FAIL why=" + (Why ?? "?");
                return "items=" + ItemsBefore + "->" + ItemsAfter + " added=" + Added
                       + " originalPreserved=" + OriginalPreserved
                       + (Normalized ? " normalized=[strip]" : "");
            }
        }

        







        internal static Report Append(string originalJson, string entries)
        {
            var r = new Report();

            if (string.IsNullOrEmpty(originalJson)) { r.Why = WhyEmpty; return r; }

            
            string inner = (entries ?? string.Empty).Trim();
            if (inner.Length >= 2 && inner[0] == '[' && inner[inner.Length - 1] == ']')
            {
                inner = inner.Substring(1, inner.Length - 2).Trim();
                r.Normalized = true;
            }
            if (inner.Length == 0) { r.Why = WhyEmptyEntries; return r; }

            
            
            if (inner[0] == '[') { r.Why = WhyDoubleWrapped; return r; }

            
            int open, close;
            if (!TryLocateItemsArray(originalJson, out open, out close))
            {
                r.Why = WhyNoItemsArray;
                return r;
            }

            
            r.ItemsBefore = SplitElements(originalJson, open, close).Count;
            r.Added = CountElements(inner);
            if (r.Added <= 0) { r.Why = WhyEmptyEntries; return r; }

            
            string inside = originalJson.Substring(open + 1, close - open - 1);
            bool emptyArray = inside.Trim().Length == 0;
            string sep = emptyArray ? string.Empty : ",";

            var sb = new StringBuilder(originalJson.Length + inner.Length + sep.Length + 8);
            sb.Append(originalJson, 0, close);
            sb.Append(sep);
            sb.Append(inner);
            sb.Append(originalJson, close, originalJson.Length - close);
            string merged = sb.ToString();

            
            r.PrefixPreserved = string.CompareOrdinal(merged, 0, originalJson, 0, close) == 0;
            int tailLen = originalJson.Length - close;
            r.SuffixPreserved = string.CompareOrdinal(merged, merged.Length - tailLen,
                                                      originalJson, close, tailLen) == 0;

            int mOpen, mClose;
            r.ItemsAfter = TryLocateItemsArray(merged, out mOpen, out mClose)
                           ? SplitElements(merged, mOpen, mClose).Count
                           : -1;

            r.Ok = true;
            r.Merged = merged;
            r.OriginalPreserved = r.PrefixPreserved && r.SuffixPreserved
                                  && r.ItemsAfter == r.ItemsBefore + r.Added;
            if (!r.OriginalPreserved) r.Why = "verify failed (prefix/suffix/count)";
            return r;
        }

        
        
        

        





        internal static bool TryLocateItemsArray(string json, out int open, out int close)
        {
            open = close = -1;
            if (string.IsNullOrEmpty(json)) return false;

            int n = json.Length;
            int i = SkipWs(json, 0);
            if (i >= n) return false;

            if (json[i] == '[')
            {
                open = i;
                close = MatchBracket(json, i);
                return close > open;
            }

            if (json[i] != '{') return false;

            int depth = 0;        
            int arrDepth = 0;     
            while (i < n)
            {
                char c = json[i];
                if (c == '"')
                {
                    int after = SkipString(json, i);
                    if (after < 0) return false;
                    bool isKey = depth == 1 && arrDepth == 0 && NextNonWs(json, after) == ':';
                    if (isKey)
                    {
                        string token = json.Substring(i + 1, after - i - 2);
                        if (token == "items")
                        {
                            int colon = SkipWs(json, after);        
                            if (colon >= n || json[colon] != ':') return false;
                            int val = SkipWs(json, colon + 1);
                            if (val >= n) return false;
                            if (json[val] == '[')
                            {
                                open = val;
                                close = MatchBracket(json, val);
                                return close > open;
                            }
                            return false;   
                        }
                    }
                    i = after;
                    continue;
                }

                if (c == '{') depth++;
                else if (c == '}') depth--;
                else if (c == '[') arrDepth++;
                else if (c == ']') arrDepth--;
                i++;
            }
            return false;
        }

        
        internal static int CountItems(string json)
        {
            int open, close;
            if (!TryLocateItemsArray(json, out open, out close)) return -1;
            return SplitElements(json, open, close).Count;
        }

        



        internal static List<string> GetItems(string json)
        {
            int open, close;
            if (!TryLocateItemsArray(json, out open, out close)) return new List<string>();
            return SplitElements(json, open, close);
        }

        
        internal static List<string> GetItemsTrimmed(string json)
        {
            var raw = GetItems(json);
            for (int i = 0; i < raw.Count; i++) raw[i] = raw[i].Trim();
            return raw;
        }

        


        private static int MatchBracket(string json, int open)
        {
            int n = json.Length, depth = 0;
            for (int i = open; i < n; i++)
            {
                char c = json[i];
                if (c == '"') { i = SkipString(json, i); if (i < 0) return -1; i--; continue; }
                if (c == '[') depth++;
                else if (c == ']')
                {
                    depth--;
                    if (depth == 0) return i;
                }
            }
            return -1;
        }

        



        internal static List<string> SplitElements(string json, int open, int close)
        {
            var list = new List<string>();
            if (json == null || open < 0 || close <= open) return list;

            int start = open + 1;
            int depth = 0;
            for (int i = start; i < close; i++)
            {
                char c = json[i];
                if (c == '"') { i = SkipString(json, i); if (i < 0) break; i--; continue; }
                if (c == '{' || c == '[') depth++;
                else if (c == '}' || c == ']') depth--;
                else if (c == ',' && depth == 0)
                {
                    string part = json.Substring(start, i - start);
                    if (part.Trim().Length > 0) list.Add(part);
                    start = i + 1;
                }
            }
            string last = json.Substring(start, close - start);
            if (last.Trim().Length > 0) list.Add(last);
            return list;
        }

        
        internal static int CountElements(string entries)
        {
            if (string.IsNullOrEmpty(entries)) return 0;
            int n = entries.Length, count = 0, depth = 0;
            bool any = false;
            for (int i = 0; i < n; i++)
            {
                char c = entries[i];
                if (c == '"') { i = SkipString(entries, i); if (i < 0) break; i--; continue; }
                if (c == '{' || c == '[') { depth++; any = true; }
                else if (c == '}' || c == ']') depth--;
                else if (c == ',' && depth == 0) { if (any) { count++; any = false; } }
                else if (!char.IsWhiteSpace(c)) any = true;
            }
            if (any) count++;
            return count;
        }

        private static int SkipWs(string s, int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
            return i;
        }

        private static int NextNonWs(string s, int i)
        {
            i = SkipWs(s, i);
            return i < s.Length ? s[i] : '\0';
        }

        



        private static int SkipString(string s, int quote)
        {
            if (quote < 0 || quote >= s.Length || s[quote] != '"') return -1;
            for (int i = quote + 1; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\') { i++; continue; }
                if (c == '"') return i + 1;
            }
            return -1;
        }
    }
}
