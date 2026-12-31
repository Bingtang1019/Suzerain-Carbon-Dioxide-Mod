using System;
using System.Collections.Generic;
using System.Text;

namespace Oikonomia
{
    
    internal enum QuoteEffect
    {
        Typewriter = 0,       
        Subtle = 1,     
        Electric = 2,   
        Crt = 3,
        
        
        LedgerReveal = 4,   
        VaultLock = 5,      
        TickerSlip = 6,     
        AuditPulse = 7      
    }

    internal static class QuoteAnimation
    {
        internal static readonly QuoteEffect[] All =
        {
            QuoteEffect.Typewriter, QuoteEffect.Subtle, QuoteEffect.Electric, QuoteEffect.Crt
        };

        
        internal static readonly QuoteEffect[] WealthAll =
        {
            QuoteEffect.LedgerReveal, QuoteEffect.VaultLock, QuoteEffect.TickerSlip, QuoteEffect.AuditPulse
        };

        







        private static readonly QuoteEffect[,] WealthCellEffects =
        {
            
            { QuoteEffect.AuditPulse, QuoteEffect.TickerSlip, QuoteEffect.LedgerReveal,     QuoteEffect.TickerSlip },  
            { QuoteEffect.AuditPulse, QuoteEffect.TickerSlip, QuoteEffect.LedgerReveal,     QuoteEffect.TickerSlip },  
            { QuoteEffect.AuditPulse, QuoteEffect.TickerSlip, QuoteEffect.LedgerReveal,     QuoteEffect.TickerSlip },  
            { QuoteEffect.AuditPulse, QuoteEffect.TickerSlip, QuoteEffect.VaultLock,        QuoteEffect.TickerSlip }   
        };

        
        internal static QuoteEffect ForWealthCell(int xIndex, int yIndex)
        {
            return WealthCellEffects[(xIndex % 4 + 4) % 4, (yIndex % 4 + 4) % 4];
        }

        
        internal static bool IsWealthEffect(QuoteEffect effect)
        {
            return effect == QuoteEffect.LedgerReveal || effect == QuoteEffect.VaultLock
                || effect == QuoteEffect.TickerSlip || effect == QuoteEffect.AuditPulse;
        }

        private static readonly char[] GlitchChars = { '▓', '▒', '░', '█', '＃' };
        private static readonly char[] PixelChars = { '░', '▒', '▓', '█' };

        
        
        private static readonly QuoteEffect[,] CellEffects =
        {
            { QuoteEffect.Crt,      QuoteEffect.Crt,      QuoteEffect.Electric, QuoteEffect.Subtle },
            { QuoteEffect.Crt,      QuoteEffect.Electric, QuoteEffect.Typewriter,     QuoteEffect.Subtle },
            { QuoteEffect.Electric, QuoteEffect.Typewriter,     QuoteEffect.Typewriter,     QuoteEffect.Subtle },
            { QuoteEffect.Crt,      QuoteEffect.Electric, QuoteEffect.Typewriter,     QuoteEffect.Subtle }
        };

        private static readonly Dictionary<string, QuoteEffect> Specials =
            new Dictionary<string, QuoteEffect>(StringComparer.Ordinal)
            {
                { "nuclear_war", QuoteEffect.Typewriter },
                { "rumburg_war_lost", QuoteEffect.Crt },
                { "rumburg_war_win", QuoteEffect.Electric },
                { "black_tuesday", QuoteEffect.Crt },
                { "global_trade_war", QuoteEffect.Subtle }
            };

        internal static string Name(QuoteEffect effect)
        {
            switch (effect)
            {
                case QuoteEffect.Typewriter: return "Typewriter";
                case QuoteEffect.Subtle: return "Subtle";
                case QuoteEffect.Electric: return "Electric";
                case QuoteEffect.Crt: return "Crt";
                
                case QuoteEffect.LedgerReveal: return "LedgerReveal";
                case QuoteEffect.VaultLock: return "VaultLock";
                case QuoteEffect.TickerSlip: return "TickerSlip";
                case QuoteEffect.AuditPulse: return "AuditPulse";
                default: return "Typewriter";
            }
        }

        internal static QuoteEffect ForCell(int xIndex, int yIndex)
        {
            return CellEffects[(xIndex % 4 + 4) % 4, (yIndex % 4 + 4) % 4];
        }

        internal static QuoteEffect ForId(string id)
        {
            QuoteEffect e;
            if (!string.IsNullOrEmpty(id) && Specials.TryGetValue(id, out e)) return e;
            uint h = 2166136261u;
            if (!string.IsNullOrEmpty(id))
            {
                for (int i = 0; i < id.Length; i++) { h ^= id[i]; h *= 16777619u; }
            }
            return All[(int)(h & 3)];
        }

        
        internal const int BodyTickFrames = 10;
        internal const int BodyStepCount = 15;
        internal const int BodyTotalFrames = BodyTickFrames * BodyStepCount;

        
        internal static bool BodyAdvanceAt(int tick)
        {
            return tick > 0 && tick % BodyTickFrames == 0;
        }

        
        internal static bool BodySwitchAt(int tick)
        {
            return tick >= BodyTotalFrames;
        }

        internal static int FrameCount(QuoteEffect effect)
        {
            switch (effect)
            {
                case QuoteEffect.Typewriter: return 20;
                case QuoteEffect.Subtle: return 9;
                case QuoteEffect.Electric: return 11;
                case QuoteEffect.Crt: return 64; 
                
                case QuoteEffect.LedgerReveal: return 24;   
                case QuoteEffect.VaultLock: return 30;      
                case QuoteEffect.TickerSlip: return 10;     
                case QuoteEffect.AuditPulse: return 48;     
                default: return 20;
            }
        }

        





















        internal static int FrameForStep(QuoteEffect effect, int step, int total)
        {
            if (step <= 0) return 0;
            if (total <= 1) return total;
            if (total <= BodyStepCount) return Math.Min(step, total);      
            if (effect == QuoteEffect.Crt) return Math.Min(step, total);   
            if (step >= BodyStepCount) return total;                       
            int f = (int)Math.Round(step * (double)total / BodyStepCount);
            if (f < 1) f = 1;
            if (f > total) f = total;
            return f;
        }

        
        internal static bool IsClosingStep(QuoteEffect effect, int step, int total)
        {
            return FrameForStep(effect, step, total) >= total;
        }

        
        internal const string QuoteOpen = "<size=18><i>";
        internal const string QuoteClose = "</i></size>";
        internal static string Stable(string quote) { return StyledBlock(quote); }

        internal const char PadGlyph = (char)0x56FD;   

        internal static string StyledBlock(string text, string reference)
        {
            string[] lines = (text ?? "").Split((char)10);
            string[] refLines = (reference ?? "").Split((char)10);
            double width = 0;
            if (refLines.Length > 1 || lines.Length > 1)
            {
                for (int i = 0; i < refLines.Length; i++)
                {
                    double n = VisibleWidth(refLines[i]);
                    if (n > width) width = n;
                }
            }
            var sb = new System.Text.StringBuilder();
            sb.Append(QuoteOpen);
            for (int i = 0; i < lines.Length; i++)
            {
                
                
                bool attrib = IsAttributionLine(lines[i]);
                sb.Append(attrib ? "<align=right>" : "<align=center>");
                sb.Append(lines[i]);
                if (!attrib)
                {
                    double acc = VisibleWidth(lines[i]);
                    int pad = 0;
                    while (acc + 0.999 < width) { pad++; acc += 1.0; }
                    if (pad > 0)
                    {
                        sb.Append(AlphaOff);
                        for (int k = 0; k < pad; k++) sb.Append(PadGlyph);
                        sb.Append(AlphaOn);
                    }
                }
                sb.Append("</align>");
                if (i < lines.Length - 1) sb.Append((char)10);
            }
            sb.Append(QuoteClose);
            return sb.ToString();
        }

        
        internal static bool IsAttributionLine(string line)
        {
            string s = (line ?? "").TrimStart();
            return s.StartsWith("——", StringComparison.Ordinal);
        }

        internal static string StyledBlock(string text) { return StyledBlock(text, text); }

        













        internal static string LeftBlock(string text, double indentPercent)
        {
            if (indentPercent < 0) indentPercent = 0;
            if (indentPercent > 40) indentPercent = 40;
            string pct = indentPercent.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            string[] lines = (text ?? "").Split((char)10);
            var sb = new System.Text.StringBuilder();
            sb.Append(QuoteOpen);
            for (int i = 0; i < lines.Length; i++)
            {
                sb.Append("<align=left>");
                if (indentPercent > 0) sb.Append("<indent=").Append(pct).Append("%>");
                sb.Append(lines[i]).Append("</align>");
                if (i < lines.Length - 1) sb.Append((char)10);
            }
            sb.Append(QuoteClose);
            return sb.ToString();
        }

        internal static string CenteredBlock(string text)
        {
            return CenteredBlock(text, 0);
        }

        



        internal static string CenteredBlock(string text, double indentPercent)
        {
            if (indentPercent < 0) indentPercent = 0;
            if (indentPercent > 40) indentPercent = 40;
            string pct = indentPercent.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            string[] lines = (text ?? "").Split((char)10);
            var sb = new System.Text.StringBuilder();
            sb.Append(QuoteOpen);
            for (int i = 0; i < lines.Length; i++)
            {
                sb.Append("<align=center>");
                if (indentPercent > 0) sb.Append("<indent=").Append(pct).Append("%>");
                sb.Append(lines[i]).Append("</align>");
                if (i < lines.Length - 1) sb.Append((char)10);
            }
            sb.Append(QuoteClose);
            return sb.ToString();
        }

        internal static string StyledBlockIndent(string text, double indentPercent)
        {
            if (indentPercent < 0) indentPercent = 0;
            if (indentPercent > 60) indentPercent = 60;
            string pct = indentPercent.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            string[] lines = (text ?? "").Split((char)10);
            var sb = new System.Text.StringBuilder();
            sb.Append(QuoteOpen);
            for (int i = 0; i < lines.Length; i++)
            {
                sb.Append("<align=left><indent=").Append(pct).Append("%>");
                sb.Append(lines[i]);
                sb.Append("</align>");
                if (i < lines.Length - 1) sb.Append((char)10);
            }
            sb.Append(QuoteClose);
            return sb.ToString();
        }

        internal static int VisibleLength(string s) { return (int)Math.Round(VisibleWidth(s)); }

        internal static double VisibleWidth(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            double w = 0;
            bool inTag = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == (char)60) { inTag = true; continue; }
                if (c == (char)62) { inTag = false; continue; }
                if (inTag) continue;
                if (c == (char)0x258C) continue;
                w += CharWidth(c);
            }
            return w;
        }

        internal static double CharWidth(char c)
        {
            if (c < 0x2E80)
            {
                if (c == (char)0x2014) return 1.0;
                return 0.5;
            }
            return 1.0;
        }

        internal const string CursorGlyph = "▌";
        internal const string AlphaOff = "<alpha=#00>";
        internal const string AlphaOn = "<alpha=#FF>";

        
        internal const string SignalMarker = "[Signal Interruption]";

        
        internal const int SignalTransitionFrames = 30;
        
        private const int SignalStepFrames = 12;
        private const int SignalFirstGlitchFrame = 2;

        
        private static int SignalStepCount()
        {
            int span = SignalTransitionFrames - SignalFirstGlitchFrame;
            return (span + SignalStepFrames - 1) / SignalStepFrames;
        }

        
        internal static int SignalStep(int frame)
        {
            if (frame < SignalFirstGlitchFrame) return 0;
            int step = 1 + (frame - SignalFirstGlitchFrame) / SignalStepFrames;
            int max = SignalStepCount();
            return step > max ? max : step;
        }

        
        internal static List<int> SignalSlots()
        {
            var slots = new List<int>();
            for (int i = 1; i < SignalMarker.Length - 1; i++)
                if (SignalMarker[i] != ' ') slots.Add(i);
            uint seed = Fnv(SignalMarker + "|transition|slots");
            for (int i = slots.Count - 1; i > 0; i--)
            {
                seed = seed * 1664525u + 1013904223u;
                int j = (int)(seed % (uint)(i + 1));
                int t = slots[i];
                slots[i] = slots[j];
                slots[j] = t;
            }
            return slots;
        }

        
        
        
        
        internal static HashSet<int> SignalMask(int frame)
        {
            var mask = new HashSet<int>();
            int step = SignalStep(frame);
            if (step <= 0) return mask;
            var slots = SignalSlots();
            int total = SignalStepCount();
            
            
            
            int target = (slots.Count * step + total - 1) / total;
            for (int i = 0; i < target && i < slots.Count; i++) mask.Add(slots[i]);
            return mask;
        }

        
        private static char SignalGlyph(int index)
        {
            uint h = Fnv(SignalMarker + "|transition|" + index);
            return PixelChars[(int)(h % (uint)PixelChars.Length)];
        }

        
        
        
        
        internal static string SignalTransition(int frame)
        {
            if (frame < 0) frame = 0;
            bool invisible = frame > 0 && frame % 5 == 0;
            int alpha = invisible ? 0 : (frame % 3 == 0 ? 205 : 255);
            string marker = SignalMarker;
            if (!invisible)
            {
                var mask = SignalMask(frame);
                if (mask.Count > 0)
                {
                    var chars = marker.ToCharArray();
                    foreach (int idx in mask) chars[idx] = SignalGlyph(idx);
                    marker = new string(chars);
                }
                
                marker += " " + new string(PixelChars[frame % PixelChars.Length], 1 + frame % 3);
            }
            return "<align=center><alpha=#" + alpha.ToString("X2")
                + "><size=20><b>" + marker + "</b></size></align>";
        }

        
        internal static string TypewriterTransition(string quote, int frame)
        {
            int a = 255 - Math.Max(0, Math.Min(30, frame)) * 8;
            if (a < 0) a = 0;
            return "<size=18><i><alpha=#" + a.ToString("X2") + ">"
                + (quote ?? "") + "<alpha=#FF></i></size>";
        }

        
        internal static string SubtleTransition(string quote, int frame)
        {
            int a = 235 - (int)(18 * Math.Abs(Math.Sin(frame / 4.0)));
            return "<size=18><i><alpha=#" + a.ToString("X2") + ">"
                + (quote ?? "") + "<alpha=#FF></i></size>";
        }

        
        internal static string Frame(string quote, QuoteEffect effect, int frame, int total)
        {
            quote = quote ?? "";
            if (total <= 1 || frame <= 0 || frame >= total) return Stable(quote);

            
            string source = effect == QuoteEffect.Electric ? PixelizeBody(quote, frame) : quote;
            string body;
            switch (effect)
            {
                case QuoteEffect.Typewriter:
                    body = TypewriterBody(source, frame, total);
                    break;
                case QuoteEffect.Subtle:
                    body = SubtleBody(source, frame, total);
                    break;
                case QuoteEffect.Electric:
                    body = ElectricBody(source, frame, total);
                    break;
                case QuoteEffect.Crt:
                    body = CrtBody(quote, frame);
                    break;
                
                case QuoteEffect.LedgerReveal:
                    body = LedgerRevealBody(quote, frame, total);
                    break;
                case QuoteEffect.VaultLock:
                    body = VaultLockBody(quote, frame, total);
                    break;
                case QuoteEffect.TickerSlip:
                    body = TickerSlipBody(quote, frame, total);
                    break;
                case QuoteEffect.AuditPulse:
                    body = AuditPulseBody(quote, frame, total);
                    break;
                default:
                    body = source;
                    break;
            }
            return StyledBlock(body, quote);
        }

        
        
        
        
        

        private static readonly char[] ClauseSeps = { '，', ',', '、', '；', ';', '。', '！', '？', '!', '?' };

        
        internal static int ClauseCount(string quote)
        {
            if (string.IsNullOrEmpty(quote)) return 1;
            int n = 1;
            for (int i = 0; i < quote.Length; i++)
                if (Array.IndexOf(ClauseSeps, quote[i]) >= 0) n++;
            return n;
        }

        
        internal static string FirstClauses(string quote, int k)
        {
            if (string.IsNullOrEmpty(quote)) return "";
            if (k <= 0) return "";
            int n = 1;
            for (int i = 0; i < quote.Length; i++)
            {
                if (Array.IndexOf(ClauseSeps, quote[i]) >= 0)
                {
                    if (n >= k) return quote.Substring(0, i + 1);
                    n++;
                }
            }
            return quote;
        }

        
        private static string LedgerRevealBody(string quote, int frame, int total)
        {
            if (string.IsNullOrEmpty(quote)) return quote;
            if (total <= 1 || frame >= total) return quote;
            int clauses = ClauseCount(quote);
            int shown = (int)Math.Ceiling(clauses * (double)frame / total);
            if (shown < 1) shown = 1;
            string part = FirstClauses(quote, shown);
            int a = 255 - (int)(80 * ((double)frame / total));   
            if (a < 140) a = 140;
            return "<alpha=#" + a.ToString("X2") + ">" + part + "<alpha=#FF>";
        }

        
        private static string VaultLockBody(string quote, int frame, int total)
        {
            if (string.IsNullOrEmpty(quote)) return quote;
            int a = 240;
            return "<align=center><alpha=#" + a.ToString("X2") + ">" + quote + "<alpha=#FF></align>";
        }

        
        private static string TickerSlipBody(string quote, int frame, int total)
        {
            if (string.IsNullOrEmpty(quote)) return quote;
            int k = quote.Length >= 3 ? 3 : quote.Length;
            string head = quote.Substring(0, k);
            string rest = quote.Substring(k);
            int pulse = (int)(Math.Abs(Math.Sin(frame * Math.PI / 5.0)) * 90.0);
            int a = 255 - pulse; if (a < 120) a = 120;
            return "<alpha=#" + a.ToString("X2") + ">" + head + "<alpha=#FF>" + rest;
        }

        
        private static string AuditPulseBody(string quote, int frame, int total)
        {
            if (string.IsNullOrEmpty(quote)) return quote;
            double w = Math.Sin(frame * Math.PI / 12.0);          
            int a = 150 + (int)(90.0 * (0.5 + 0.5 * w));
            if (a < 90) a = 90; if (a > 255) a = 255;
            return "<alpha=#" + a.ToString("X2") + ">" + quote + "<alpha=#FF>";
        }

        private static string TypewriterBody(string quote, int frame, int total)
        {
            if (string.IsNullOrEmpty(quote)) return quote;
            if (total <= 1 || frame >= total) return quote;
            int shown = (int)Math.Ceiling(quote.Length * (double)frame / total);
            return TypewriterFrame(quote, shown, shown < quote.Length);
        }

        internal static string TypewriterFrame(string quote, int shown)
        {
            return TypewriterFrame(quote, shown, true);
        }

        internal static string TypewriterFrame(string quote, int shown, bool cursorOn)
        {
            if (string.IsNullOrEmpty(quote)) return quote ?? "";
            string cursor = cursorOn ? CursorGlyph : "";
            if (shown <= 0) return cursor + AlphaOff + quote + AlphaOn;
            if (shown >= quote.Length) return quote + cursor;
            return quote.Substring(0, shown) + cursor + AlphaOff + quote.Substring(shown) + AlphaOn;
        }

        internal const int TypewriterCharFrames = 12;
        internal const int TypewriterHoldFrames = 90;

        internal static int TypewriterPhaseFrames(int length)
        {
            return TypewriterPhaseFrames(length, TypewriterCharFrames, TypewriterHoldFrames);
        }

        internal static int TypewriterPhaseFrames(int length, int charFrames, int holdFrames)
        {
            int n = length <= 0 ? 1 : length;
            if (charFrames < 1) charFrames = 1;
            if (holdFrames < 0) holdFrames = 0;
            return n * charFrames + holdFrames;
        }

        internal static int TypewriterCycleFrames(int length)
        {
            return TypewriterCycleFrames(length, TypewriterCharFrames, TypewriterHoldFrames);
        }

        internal static int TypewriterCycleFrames(int length, int charFrames, int holdFrames)
        {
            return TypewriterPhaseFrames(length, charFrames, holdFrames) * 2;
        }

        internal static bool TypewriterCursorBlink(int holdTick)
        {
            if (holdTick < 0) return true;
            if (holdTick < 20) return true;
            if (holdTick < 35) return false;
            if (holdTick < 55) return true;
            if (holdTick < 70) return false;
            return true;
        }

        internal static int TypewriterShown(int length, int tick)
        {
            return TypewriterShown(length, tick, TypewriterCharFrames, TypewriterHoldFrames);
        }

        internal static int TypewriterShown(int length, int tick, int charFrames, int holdFrames)
        {
            if (length <= 0) return 0;
            if (tick < 0) tick = 0;
            if (charFrames < 1) charFrames = 1;
            if (holdFrames < 0) holdFrames = 0;
            int phase = TypewriterPhaseFrames(length, charFrames, holdFrames);
            if (tick < phase)
            {
                int shown = tick / charFrames;
                return shown > length ? length : shown;
            }
            int gone = (tick - phase) / charFrames;
            if (gone >= length) return 0;
            return length - gone;
        }

        internal static bool TypewriterInReverse(int length, int tick)
        {
            return tick >= TypewriterPhaseFrames(length);
        }

        private static string SubtleBody(string quote, int frame, int total)
        {
            if (quote.Length == 0) return quote;
            
            int a = 230 - ((frame * 17) % 50);
            int span = Math.Max(2, quote.Length / 5);
            int start = ((frame - 1) * Math.Max(1, quote.Length / 4)) % Math.Max(1, quote.Length);
            int len = Math.Min(span, quote.Length - start);
            if (len <= 0) return quote;
            return quote.Substring(0, start)
                + "<alpha=#" + a.ToString("X2") + ">" + quote.Substring(start, len) + "<alpha=#FF>"
                + quote.Substring(start + len);
        }

        private static string ElectricBody(string quote, int frame, int total)
        {
            if (quote.Length == 0) return quote;
            
            int count = 2 + (frame % 2);
            var mask = new HashSet<int>();
            for (int k = 0; k < count; k++)
            {
                int pos = (frame * 13 + k * 7 + 3) % quote.Length;
                mask.Add(pos);
            }
            var sb = new StringBuilder(quote.Length);
            for (int i = 0; i < quote.Length; i++)
                sb.Append(mask.Contains(i) ? GlitchChars[(i + frame) % GlitchChars.Length] : quote[i]);
            return sb.ToString();
        }

        
        internal static HashSet<int> CrtMask(string quote, int frame)
        {
            var mask = new HashSet<int>();
            string body = SplitAttribution(quote, out _);
            int len = body.Length;
            if (len == 0) return mask;

            for (int step = 1; step <= frame && mask.Count < len; step++)
            {
                uint h = Fnv(body + "|" + step);
                int count = 3 + (int)(h % 3); 
                for (int k = 0; k < count && mask.Count < len; k++)
                {
                    h = h * 1664525u + 1013904223u;
                    int idx = (int)(h % (uint)len);
                    while (mask.Contains(idx))
                    {
                        idx++;
                        if (idx >= len) idx = 0;
                    }
                    mask.Add(idx);
                }
            }
            return mask;
        }

        
        internal static bool CrtFullyGlitched(string quote, int frame)
        {
            string body = SplitAttribution(quote, out _);
            return body.Length > 0 && CrtMask(quote, frame).Count >= body.Length;
        }

        private static string CrtBody(string quote, int frame)
        {
            string body = SplitAttribution(quote, out string tail);
            var mask = CrtMask(quote, frame);
            var sb = new StringBuilder(body.Length + tail.Length);
            for (int i = 0; i < body.Length; i++)
            {
                if (mask.Contains(i))
                {
                    
                    uint h = Fnv(body + "|" + i);
                    sb.Append(GlitchChars[(int)(h % (uint)GlitchChars.Length)]);
                }
                else sb.Append(body[i]);
            }
            sb.Append(tail);
            return sb.ToString();
        }

        private static string PixelizeBody(string quote, int frame)
        {
            string body = SplitAttribution(quote, out string tail);
            if (body.Length == 0) return quote;
            var chars = body.ToCharArray();
            int count = 1 + (frame % 2);
            for (int k = 0; k < count; k++)
            {
                uint h = Fnv(body + "|pixel|" + frame + "|" + k);
                int idx = (int)(h % (uint)chars.Length);
                chars[idx] = PixelChars[(int)(h % (uint)PixelChars.Length)];
            }
            return new string(chars) + tail;
        }

        private static string SplitAttribution(string quote, out string tail)
        {
            quote = quote ?? "";
            int i = quote.IndexOf("\n——", StringComparison.Ordinal);
            if (i < 0)
            {
                tail = "";
                return quote;
            }
            tail = quote.Substring(i);
            return quote.Substring(0, i);
        }

        private static uint Fnv(string s)
        {
            uint h = 2166136261u;
            if (s == null) return h;
            for (int i = 0; i < s.Length; i++) { h ^= s[i]; h *= 16777619u; }
            return h;
        }
    }
}
