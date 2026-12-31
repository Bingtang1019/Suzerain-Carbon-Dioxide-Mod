using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Oikonomia
{
    




    internal enum SeedReadState
    {
        Unknown = 0,
        Absent = 1,
        Present = 2,
    }

    
    internal struct SeedRead
    {
        internal SeedReadState State;
        internal int Value;
        internal string How;

        internal static SeedRead Unknown(string how)
        {
            return new SeedRead { State = SeedReadState.Unknown, Value = 0, How = how };
        }
        internal static SeedRead Absent(string how)
        {
            return new SeedRead { State = SeedReadState.Absent, Value = 0, How = how };
        }
        internal static SeedRead Present(int value, string how)
        {
            return new SeedRead { State = SeedReadState.Present, Value = value, How = how };
        }
    }

    
    internal delegate SeedRead SeedReader(string variable);
    





    internal delegate bool SeedIntWriter(string variable, int value);

    
    internal struct SeedOutcome
    {
        internal bool Target;
        internal bool Wrote;
        internal int PresentAtStart;
        internal int UnknownCount;
        internal int SeededCount;
        internal bool Verified;
        internal int[] Want;
        internal int[] Values;
        internal int CourtWant;
        internal int CourtValue;
        internal string Lua;
        internal string Message;
        
        
        internal int[] Base;
        
        internal int[] Mods;
        
        internal int[] Bribe;
        
        internal int[] Att;
        
        internal int AttWrote;
        
        internal bool AttVerified;
        
        internal string ModText;
    }

    

























    internal static class VoteSeedPlan
    {
        

        internal const string TargetDecree = "Decree_OI_Our06";
        
        internal const string TargetShort = "Our06";

        









        internal static readonly string[] DecreeShorts = new string[]
        {
            "Our01", "Our02", "Our03", "Our04", "Our05", "Our06", "Our07",
            "Our08", "Our09", "Our10",
            
            
            "Our12", "Our13", "Our14",
            
            
            
            
            "Our11",
            "Our15", "Our16", "Our17", "Our18", "Our19", "Our20", "Our21", "Our22",
            "Our23", "Our24", "Our25", "Our26", "Our27", "Our28", "Our29", "Our30",
            "Our31", "Our32", "Our33", "Our34", "Our35", "Our36", "Our37", "Our38",
            "Our39", "Our40", "Our41", "Our42", "Our43", "Our44", "Our45", "Our46",
            "Our47", "Our48", "Our49", "Our50", "Our51", "Our52", "Our53", "Our54",
            "Our55", "Our56", "Our57", "Our58", "Our59", "Our60", "Our61", "Our62",
            "Our63", "Our64",
        };

        














        internal static readonly int[][] DecreeAttitudes = new int[][]
        {
            
            new int[] { 3, 2, 2, 1, 3, 3, -3, -2, -1, -2, -1 },   
            new int[] { 3, 3, 2, 2, 0, 0,  1,  1,  0,  0,  0 },   
            new int[] { 2, 2, 2, 2, 1, 1,  2,  1,  1,  2,  3 },   
            new int[] { 2, 3, 2, 2, 1, 0,  3,  2,  1, -1,  1 },   
            new int[] { 3, 2, 2, 2, 0, 0,  1,  1,  1,  2,  1 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 0, 1, 2, 1, 0, 1, -2, -1,  1,  3,  2 },   

            
            
            
            
            
            
            
            new int[] { 2, 1, 2, 2, 3, 3, -1,  0,  0,  2,  1 },   
            new int[] { 1, 2, 2, 2, 3, 3, -1,  0,  0,  1,  1 },   
            new int[] { 1, 0, 2, 2, 0, -1, -2, -1,  0,  3,  2 },  

            
            
            
            
            
            
            new int[] { 3, 2, 2, 2, 3, 3, -2, -1,  0, -1,  0 },   
            new int[] { 1, 2, 3, 1, 2, 3,  1,  2,  1,  2,  2 },   
            new int[] { 1, 2, 2, 1, 1, 1,  3,  2,  2,  2,  1 },   

            
            
            
            
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
            new int[] { 3, 2, 2, 1, 2, 2, -1,  1,  0,  1,  0 },   
        };

        



























        internal static readonly int[][] DecreeCourtBase = new int[][]
        {
            
            new int[] { 2, 2, 1, -2 },   
            new int[] { 1, 1, 1,  2 },   
            new int[] { 1, 1, 0,  2 },   
            new int[] { 1, 1, 1,  1 },   
            new int[] { 1, 1, 1,  1 },   
            new int[] { 1, 1, 1,  1 },   
            new int[] { 0, 0, 1,  2 },   

            
            
            
            
            
            new int[] { 1, 1, 1,  2 },   
            new int[] { 1, 1, 1,  1 },   
            new int[] { 0, 0, 1,  2 },   

            
            
            new int[] { 1, 1, 0, -1 },   
            new int[] { 0, 0, 0,  1 },   
            new int[] { 0, 0, 1,  2 },   

            
            
            
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
            new int[] { 1, 1, 1, 1 },   
        };

        








        internal static int Stretch7to9(int x)
        {
            if (x == 0) return 0;
            
            
            double y = x * 4.0 / 3.0;
            double a = Math.Abs(y);
            int r = (int)Math.Floor(a);
            if (a - r > 0.5) r++;                 
            if (y < 0) r = -r;
            if (r > 4) r = 4;
            if (r < -4) r = -4;
            return r;
        }

        private static int[][] StretchRows(int[][] rows)
        {
            if (rows == null) return null;
            var out9 = new int[rows.Length][];
            for (int r = 0; r < rows.Length; r++)
            {
                if (rows[r] == null) continue;
                out9[r] = new int[rows[r].Length];
                for (int i = 0; i < rows[r].Length; i++) out9[r][i] = Stretch7to9(rows[r][i]);
            }
            return out9;
        }

        

        internal static readonly int[][] DecreeAttitudes9 = StretchRows(DecreeAttitudes);

        
        internal static readonly int[][] DecreeCourtBase9 = StretchRows(DecreeCourtBase);

        




        internal static readonly int[] Our06Attitudes = DecreeAttitudes9[5];

        
        internal static readonly int[] Our06Attitudes7 = DecreeAttitudes[5];

        

        internal const int Our06CourtYes = 6;

        











        internal const int CourtSeedValue = 0;

        
        internal const string SeedLatchPrefix = "BaseGame.OI_AttSeed_";

        
        internal const string Our06SeedLatch = SeedLatchPrefix + "Our06";

        
        internal const int MissingValue = -9999;

        
        internal static int RowOf(string decreeName)
        {
            string shortName = VoteUiData.ShortDecree(decreeName ?? "");
            for (int i = 0; i < DecreeShorts.Length; i++)
                if (string.Equals(shortName, DecreeShorts[i], StringComparison.Ordinal)) return i;
            return -1;
        }

        
        internal static bool IsTarget(string decreeName)
        {
            return RowOf(decreeName) >= 0;
        }

        private static int[] CopyRow(int[] src)
        {
            if (src == null) return null;
            var copy = new int[src.Length];
            Array.Copy(src, copy, copy.Length);
            return copy;
        }

        
        internal static int[] ExpectedAttitudes(string decreeName)
        {
            int row = RowOf(decreeName);
            if (row < 0) return null;
            return CopyRow(DecreeAttitudes9[row]);
        }

        
        internal static int? ExpectedCourt(string decreeName)
        {
            
            return IsTarget(decreeName) ? (int?)CourtSeedValue : null;
        }

        
        internal static int[] ExpectedCourtBase(string decreeName)
        {
            int row = RowOf(decreeName);
            if (row < 0) return null;
            return CopyRow(DecreeCourtBase9[row]);
        }

        
        internal static string[] CourtBaseVars(string decreeName)
        {
            if (!IsTarget(decreeName)) return new string[0];
            return VoteCourtPlan.CourtBaseVars(decreeName);
        }

        
        internal static string[] TargetDecrees()
        {
            var a = new string[DecreeShorts.Length];
            for (int i = 0; i < a.Length; i++) a[i] = "Decree_OI_" + DecreeShorts[i];
            return a;
        }

        internal static string[] AttitudeVars(string decreeName)
        {
            var names = new string[VoteUiData.CellCount];
            for (int i = 0; i < names.Length; i++)
                names[i] = VoteModelPlan.AttitudeVar(decreeName, i + 1);
            return names;
        }

        
        internal static string[] AttitudeBaseVars(string decreeName)
        {
            var names = new string[VoteUiData.CellCount];
            for (int i = 0; i < names.Length; i++)
                names[i] = VoteModelPlan.AttitudeBaseVar(decreeName, i + 1);
            return names;
        }

        internal static string CourtVar(string decreeName)
        {
            return VotePanelPlan.CourtYesVar(decreeName);
        }

        internal static string LatchVar(string decreeName)
        {
            
            
            int row = RowOf(decreeName);
            return row < 0 ? "" : SeedLatchPrefix + DecreeShorts[row];
        }

        



        internal static string[] AllNames(string decreeName)
        {
            if (!IsTarget(decreeName)) return new string[0];
            var att = AttitudeVars(decreeName);
            var all = new string[att.Length + 2];
            Array.Copy(att, all, att.Length);
            all[att.Length] = CourtVar(decreeName);
            all[att.Length + 1] = LatchVar(decreeName);
            return all;
        }

        


        internal static string[] AllDeclareNames(string decreeName)
        {
            if (!IsTarget(decreeName)) return new string[0];
            string[] baseNames = AllNames(decreeName);
            string[] courtBase = CourtBaseVars(decreeName);
            string[] attBase = AttitudeBaseVars(decreeName);
            var all = new string[baseNames.Length + courtBase.Length + attBase.Length];
            Array.Copy(baseNames, all, baseNames.Length);
            Array.Copy(courtBase, 0, all, baseNames.Length, courtBase.Length);
            Array.Copy(attBase, 0, all, baseNames.Length + courtBase.Length, attBase.Length);
            return all;
        }

        





        internal static string BuildSeedLua(string decreeName, bool[] missingAtt,
            bool missingCourt, bool includeLatch, bool[] missingCourtBase = null)
        {
            var sb = new StringBuilder();
            int row = RowOf(decreeName);
            if (row < 0) return "";
            int[] att = DecreeAttitudes9[row];
            
            string[] names = AttitudeBaseVars(decreeName);
            for (int i = 0; i < names.Length; i++)
            {
                if (missingAtt == null || i >= missingAtt.Length || !missingAtt[i]) continue;
                sb.Append("Variable[\"").Append(names[i]).Append("\"] = ")
                    .Append(att[i].ToString(CultureInfo.InvariantCulture)).Append("; ");
            }
            if (missingCourt)
                sb.Append("Variable[\"").Append(CourtVar(decreeName)).Append("\"] = ")
                    .Append(CourtSeedValue.ToString(CultureInfo.InvariantCulture)).Append("; ");
            if (includeLatch)
                sb.Append("Variable[\"").Append(LatchVar(decreeName)).Append("\"] = 1; ");
            
            if (missingCourtBase != null)
            {
                int[] courtBase = DecreeCourtBase9[row];
                for (int b = 0; b < courtBase.Length; b++)
                {
                    if (b >= missingCourtBase.Length || !missingCourtBase[b]) continue;
                    sb.Append("Variable[\"").Append(VoteCourtPlan.CourtBaseVar(decreeName, b)).Append("\"] = ")
                        .Append(courtBase[b].ToString(CultureInfo.InvariantCulture)).Append("; ");
                }
            }
            return sb.ToString();
        }

        private static int[] ReadAttitudes(SeedReader reader, string[] names,
            out int present, out int absent, out int unknown, out bool[] missing)
        {
            var values = new int[names.Length];
            missing = new bool[names.Length];
            present = absent = unknown = 0;
            for (int i = 0; i < names.Length; i++)
            {
                SeedRead r = reader(names[i]);
                if (r.State == SeedReadState.Present)
                {
                    values[i] = r.Value;
                    present++;
                }
                else
                {
                    values[i] = MissingValue;
                    if (r.State == SeedReadState.Absent) { missing[i] = true; absent++; }
                    else unknown++;
                }
            }
            return values;
        }

        
















        internal static SeedOutcome EnsureSeeded(string decreeName, SeedReader reader, SeedIntWriter writer,
            int turnNo = 0, int[] precomputedMods = null, int?[] groupTiers = null)
        {
            var o = new SeedOutcome();
            o.Want = new int[VoteUiData.CellCount];
            o.Values = new int[VoteUiData.CellCount];
            o.Base = new int[VoteUiData.CellCount];
            o.Mods = new int[VoteUiData.CellCount];
            o.Bribe = new int[VoteUiData.CellCount];
            o.Att = new int[VoteUiData.CellCount];
            for (int i = 0; i < o.Want.Length; i++)
            {
                o.Want[i] = MissingValue; o.Values[i] = MissingValue;
                o.Base[i] = MissingValue; o.Mods[i] = 0; o.Bribe[i] = 0; o.Att[i] = MissingValue;
            }
            o.CourtWant = MissingValue;
            o.CourtValue = MissingValue;
            o.Target = IsTarget(decreeName);
            if (!o.Target)
            {
                o.Message = "非目标法令 ⇒ 不写种子";
                return o;
            }
            int row = RowOf(decreeName);
            int[] att = DecreeAttitudes9[row];
            string shortName = VoteUiData.ShortDecree(decreeName);
            if (reader == null || writer == null)
            {
                o.Message = "D=" + shortName + " 读/写回调缺失 ⇒ 不写种子";
                return o;
            }

            
            string[] attNames = AttitudeBaseVars(decreeName);
            int present, absent, unknown;
            bool[] missing;
            int[] values = ReadAttitudes(reader, attNames, out present, out absent, out unknown, out missing);
            string courtVar = CourtVar(decreeName);
            SeedRead cr = reader(courtVar);
            bool courtMissing = cr.State == SeedReadState.Absent;
            if (cr.State == SeedReadState.Unknown) unknown++;
            o.PresentAtStart = present;
            o.UnknownCount = unknown;
            Array.Copy(values, o.Values, values.Length);
            if (cr.State == SeedReadState.Present) { o.CourtValue = cr.Value; o.CourtWant = cr.Value; }
            else if (cr.State == SeedReadState.Absent) { o.CourtValue = MissingValue; o.CourtWant = CourtSeedValue; }
            else { o.CourtValue = MissingValue; o.CourtWant = CourtSeedValue; }

            
            for (int i = 0; i < o.Want.Length; i++)
                o.Want[i] = missing[i] ? att[i] : values[i];

            if (unknown > 0)
            {
                o.Verified = false;
                o.Message = "D=" + shortName + " 11 格=" + AttitudeList(o.Want)
                    + " 读状态未知=" + unknown.ToString(CultureInfo.InvariantCulture)
                    + " ⇒ 本次不写（下次再试；不把「读不到」当「没写过」）";
                return o;
            }

            if (absent == 0 && !courtMissing)
            {
                o.Verified = true;
                o.Base = (int[])o.Values.Clone();
                o.Message = "D=" + shortName + " 基础值=" + AttitudeList(o.Values)
                    + " 回读=" + AttitudeList(o.Values) + " ✓"
                    + "｜法院=" + CourtText(o.CourtValue) + " 回读=" + CourtText(o.CourtValue)
                    + "｜已有 " + present.ToString(CultureInfo.InvariantCulture)
                    + "/" + VoteUiData.CellCount.ToString(CultureInfo.InvariantCulture)
                    + " + 法院 ⇒ 跳过（不覆盖基础值）";
                
                RecomputeAttitudes(decreeName, ref o, reader, writer, turnNo, precomputedMods, groupTiers);
                return o;
            }

            
            
            o.Lua = BuildSeedLua(decreeName, missing, courtMissing, true);
            o.SeededCount = absent + (courtMissing ? 1 : 0);
            bool allCallsOk = true;
            for (int i = 0; i < attNames.Length; i++)
            {
                if (!missing[i]) continue;
                if (!writer(attNames[i], att[i])) allCallsOk = false;
            }
            if (courtMissing)
            {
                
                if (!writer(CourtVar(decreeName), CourtSeedValue)) allCallsOk = false;
            }
            
            if (o.SeededCount > 0)
            {
                if (!writer(LatchVar(decreeName), 1)) allCallsOk = false;
            }
            o.Wrote = o.SeededCount > 0 && allCallsOk;

            
            int okAtt = 0, badAtt = 0;
            for (int i = 0; i < attNames.Length; i++)
            {
                SeedRead r = reader(attNames[i]);
                if (r.State == SeedReadState.Present)
                {
                    o.Values[i] = r.Value;
                    if (r.Value == o.Want[i]) okAtt++; else badAtt++;
                }
                else
                {
                    o.Values[i] = MissingValue;
                    badAtt++;
                }
            }
            SeedRead cr2 = reader(courtVar);
            bool courtOk = cr2.State == SeedReadState.Present && cr2.Value == o.CourtWant;
            o.CourtValue = cr2.State == SeedReadState.Present ? cr2.Value : MissingValue;
            o.Verified = o.Wrote && okAtt == attNames.Length && badAtt == 0 && courtOk;
            o.Base = (int[])o.Values.Clone();

            o.Message = "D=" + shortName + " 基础值=" + AttitudeList(o.Want)
                + " 回读=" + AttitudeList(o.Values) + (o.Verified ? " ✓" : " ✘")
                + "｜法院=" + CourtText(o.CourtWant) + " 回读=" + CourtText(o.CourtValue)
                + (o.Verified ? "" : " ✘")
                + "｜写=" + o.SeededCount.ToString(CultureInfo.InvariantCulture)
                + " 保留=" + present.ToString(CultureInfo.InvariantCulture)
                + " 通道=" + (o.Wrote ? "SetInt(逐值)" : "✘失败");

            
            RecomputeAttitudes(decreeName, ref o, reader, writer, turnNo, precomputedMods, groupTiers);
            return o;
        }

        





        private static void RecomputeAttitudes(string decreeName, ref SeedOutcome o, SeedReader reader,
            SeedIntWriter writer, int turnNo, int[] precomputedMods, int?[] groupTiers)
        {
            int n = VoteUiData.CellCount;
            string[] baseNames = AttitudeBaseVars(decreeName);
            string[] attNames = AttitudeVars(decreeName);

            
            for (int i = 0; i < n; i++)
            {
                SeedRead r = reader(baseNames[i]);
                o.Base[i] = r.State == SeedReadState.Present ? r.Value : MissingValue;
            }

            
            int[] mods = new int[n];
            if (precomputedMods != null && precomputedMods.Length >= n)
            {
                for (int i = 0; i < n; i++) mods[i] = VoteAttitudeMods.ClampAssembly(precomputedMods[i]);
            }
            else
            {
                AttitudeModInputs inputs = ReadModInputs(reader, turnNo);
                AttitudeModBreakdown bd = VoteAttitudeMods.Parliament(inputs, AttitudeModCfg.Default);
                for (int i = 0; i < n; i++) mods[i] = VoteAttitudeMods.ClampAssembly(bd.Sum[i]);
                o.ModText = "临=" + VoteAttitudeMods.RouteText(bd.RouteKind)
                    + " 分项=Ideo/Econ/Unrest/Route/Ambient Σ=" + AttitudeList(bd.Sum);
            }

            
            int?[] tiers = groupTiers;
            if (tiers == null)
            {
                tiers = new int?[5];
                for (int g = 0; g < 5; g++)
                {
                    SeedRead br = reader(VoteUiData.BribeVar(decreeName, VoteBribePlan.GroupKeys[g]));
                    tiers[g] = br.State == SeedReadState.Present ? (int?)br.Value : null;
                }
            }
            o.Bribe = VoteAttitudeMods.ParliamentBribe(tiers);

            
            int wrote = 0;
            bool allOk = true, anyKnown = false;
            for (int i = 0; i < n; i++)
            {
                o.Mods[i] = mods[i];
                if (o.Base[i] == MissingValue)
                {
                    o.Att[i] = MissingValue;      
                    continue;
                }
                anyKnown = true;
                int want = VoteAttitudeMods.ParliamentAttitude(o.Base[i], mods[i], o.Bribe[i]);
                o.Att[i] = want;
                SeedRead cur = reader(attNames[i]);
                if (!(cur.State == SeedReadState.Present && cur.Value == want))
                {
                    if (writer(attNames[i], want)) wrote++;
                }
                SeedRead back = reader(attNames[i]);
                if (!(back.State == SeedReadState.Present && back.Value == want)) allOk = false;
            }
            o.AttWrote = wrote;
            o.AttVerified = anyKnown && allOk;
        }

        

        internal static AttitudeModInputs ReadModInputs(SeedReader reader, int turnNo)
        {
            var i = new AttitudeModInputs();
            i.TurnNo = turnNo;
            if (reader == null) return i;
            i.Malenyevist = ReadPresent(reader, VoteAttitudeMods.VarMalenyevist);
            i.Capitalist = ReadPresent(reader, VoteAttitudeMods.VarCapitalist);
            i.Sollist = ReadPresent(reader, VoteAttitudeMods.VarSollist);
            i.Democratic = ReadPresent(reader, VoteAttitudeMods.VarDemocratic);
            i.EconomyIndicator = ReadPresent(reader, VoteAttitudeMods.VarEconomyIndicator);
            i.CountryUnrest = ReadPresent(reader, VoteAttitudeMods.VarCountryUnrest);
            i.PublicOpinion = ReadPresent(reader, VoteAttitudeMods.VarPublicOpinion);
            i.BludishOpinion = ReadPresent(reader, VoteAttitudeMods.VarBludishOpinion);
            i.ReformAssemblyVote = ReadPresent(reader, VoteAttitudeMods.VarReformAssemblyVote);
            i.ReformCourtVote = ReadPresent(reader, VoteAttitudeMods.VarReformCourtVote);
            i.OligarchAlly = ReadPresent(reader, VoteAttitudeMods.VarOligarchAlly);
            i.OligarchEnemy = ReadPresent(reader, VoteAttitudeMods.VarOligarchEnemy);
            i.Reformist = ReadPresent(reader, VoteAttitudeMods.VarReformistPath);
            i.Dictator = ReadPresent(reader, VoteAttitudeMods.VarDictatorPath);
            i.Autocrat = ReadPresent(reader, VoteAttitudeMods.VarAutocratPath);
            i.Emergency = ReadPresent(reader, VoteAttitudeMods.VarEmergency);
            i.AutocratCourtVoteSuccess = ReadPresent(reader, VoteAttitudeMods.VarAutocratCourtVoteSuccess);
            i.ReformProposalOpen = ReadPresent(reader, VoteAttitudeMods.VarReformProposalOpen);
            i.ReformistIntention = ReadPresent(reader, VoteAttitudeMods.VarReformistIntention);
            i.DictatorIntention = ReadPresent(reader, VoteAttitudeMods.VarDictatorIntention);
            i.AutocratIntention = ReadPresent(reader, VoteAttitudeMods.VarAutocratIntention);
            int? dealA = ReadPresent(reader, VoteAttitudeMods.VarNfpDealA);
            int? dealB = ReadPresent(reader, VoteAttitudeMods.VarNfpDealB);
            i.NfpDeal = (dealA == 1 || dealB == 1) ? (int?)1 : ((dealA == 0 && dealB == 0) ? (int?)0 : (int?)null);

            
            bool draft = i.ReformProposalOpen == 1;
            i.VetoLimited = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyVetoLimited, VoteAttitudeMods.VarReformVetoLimited);
            i.VetoLoophole = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyVetoLoophole, VoteAttitudeMods.VarReformVetoLoophole);
            i.VetoRemoved = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyVetoRemoved, VoteAttitudeMods.VarReformVetoRemoved);
            i.AmendmentNoCourt = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyAmendmentNoCourt, VoteAttitudeMods.VarReformAmendmentNoCourt);
            i.Threshold15 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyThreshold15, VoteAttitudeMods.VarReformThreshold15);
            i.Threshold8 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyThreshold8, VoteAttitudeMods.VarReformThreshold8);
            i.Threshold3 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyThreshold3, VoteAttitudeMods.VarReformThreshold3);
            i.DecreeStronger = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyDecreeStronger, VoteAttitudeMods.VarReformDecreeStronger);
            i.DecreeWeaker = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyDecreeWeaker, VoteAttitudeMods.VarReformDecreeWeaker);
            i.DecreeRemoved = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyDecreeRemoved, VoteAttitudeMods.VarReformDecreeRemoved);
            i.JudgesImpeachmentPresident = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyJudgesPresident, VoteAttitudeMods.VarReformJudgesPresident);
            i.HonoraryAbolished = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyHonoraryAbolished, VoteAttitudeMods.VarReformHonoraryAbolished);
            i.HonoraryNoImmunity = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyHonoraryNoImmunity, VoteAttitudeMods.VarReformHonoraryNoImmunity);
            i.TermLimits2 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyTermLimits2, VoteAttitudeMods.VarReformTermLimits2);
            i.OrderAuthority = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyOrderAuthority, VoteAttitudeMods.VarReformOrderAuthority);
            i.OrderSuspendedProtests = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyOrderProtests, VoteAttitudeMods.VarReformOrderProtests);
            i.OrderDetention = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyOrderDetention, VoteAttitudeMods.VarReformOrderDetention);
            
            i.OldGuardContent = ReadPresent(reader, VoteAttitudeMods.VarOldGuardContent);
            i.AutocratSetUpMeeting = ReadPresent(reader, VoteAttitudeMods.VarAutocratSetUpMeeting);
            i.ExtendEmergencyTurn05 = ReadPresent(reader, VoteAttitudeMods.VarExtendT05);
            i.ExtendEmergencyTurn08 = ReadPresent(reader, VoteAttitudeMods.VarExtendT08);
            return i;
        }

        
        private static int? MirrorRead(SeedReader reader, bool draft, string policyVar, string reformVar)
        {
            return VoteAttitudeMods.MirrorPick(
                ReadPresent(reader, policyVar), ReadPresent(reader, reformVar), draft);
        }

        private static int? ReadPresent(SeedReader reader, string name)
        {
            try
            {
                SeedRead r = reader(name);
                return r.State == SeedReadState.Present ? (int?)r.Value : null;
            }
            catch { return null; }
        }


        
        
        
        
        
        

        
        internal struct CourtBaseSeedOutcome
        {
            internal bool Target;
            internal bool Wrote;
            internal int WroteCount;
            internal int PresentAtStart;
            internal int UnknownCount;
            internal bool Verified;
            internal int[] Want;
            internal int[] Values;
            internal string Lua;
            internal string Message;
        }

        







        internal static CourtBaseSeedOutcome EnsureCourtBaseSeeded(string decreeName, SeedReader reader, SeedIntWriter writer)
        {
            var o = new CourtBaseSeedOutcome();
            int n = VoteCourtPlan.BlocCount;
            o.Want = new int[n];
            o.Values = new int[n];
            for (int b = 0; b < n; b++) { o.Want[b] = MissingValue; o.Values[b] = MissingValue; }
            int row = RowOf(decreeName);
            o.Target = row >= 0;
            if (!o.Target)
            {
                o.Message = "非目标法令 ⇒ 不写法院法案基础值";
                return o;
            }
            string shortName = VoteUiData.ShortDecree(decreeName);
            if (reader == null || writer == null)
            {
                o.Message = "D=" + shortName + " 读/写回调缺失 ⇒ 不写法院法案基础值";
                return o;
            }

            int[] table = DecreeCourtBase9[row];
            string[] names = VoteCourtPlan.CourtBaseVars(decreeName);
            var missing = new bool[n];
            int absent = 0, unknown = 0, present = 0;
            for (int b = 0; b < n; b++)
            {
                SeedRead r = reader(names[b]);
                if (r.State == SeedReadState.Present) { o.Values[b] = r.Value; present++; }
                else if (r.State == SeedReadState.Absent) { missing[b] = true; absent++; }
                else unknown++;
            }
            o.PresentAtStart = present;
            o.UnknownCount = unknown;
            for (int b = 0; b < n; b++) o.Want[b] = missing[b] ? table[b] : o.Values[b];

            if (unknown > 0)
            {
                o.Verified = false;
                o.Message = "D=" + shortName + " 法院法案基础值=" + AttitudeList(o.Want)
                    + " 读状态未知=" + unknown.ToString(CultureInfo.InvariantCulture)
                    + " ⇒ 本次不写（下次再试）";
                return o;
            }
            if (absent == 0)
            {
                o.Verified = true;
                o.Message = "D=" + shortName + " 法院法案基础值=" + AttitudeList(o.Values)
                    + " 回读=" + AttitudeList(o.Values) + " ✓｜已有 "
                    + present.ToString(CultureInfo.InvariantCulture) + "/" + n.ToString(CultureInfo.InvariantCulture)
                    + " ⇒ 跳过（不覆盖）";
                return o;
            }

            o.Lua = BuildSeedLua(decreeName, null, false, false, missing);
            o.WroteCount = absent;
            bool allCallsOk = true;
            for (int b = 0; b < n; b++)
            {
                if (!missing[b]) continue;
                if (!writer(names[b], table[b])) allCallsOk = false;
            }
            o.Wrote = o.WroteCount > 0 && allCallsOk;

            int ok = 0, bad = 0;
            for (int b = 0; b < n; b++)
            {
                SeedRead r = reader(names[b]);
                if (r.State == SeedReadState.Present)
                {
                    o.Values[b] = r.Value;
                    if (r.Value == o.Want[b]) ok++; else bad++;
                }
                else { o.Values[b] = MissingValue; bad++; }
            }
            o.Verified = o.Wrote && ok == n && bad == 0;
            o.Message = "D=" + shortName + " 法院法案基础值=" + AttitudeList(o.Want)
                + " 回读=" + AttitudeList(o.Values) + (o.Verified ? " ✓" : " ✘")
                + "｜写=" + o.WroteCount.ToString(CultureInfo.InvariantCulture)
                + " 保留=" + present.ToString(CultureInfo.InvariantCulture)
                + " 通道=" + (o.Wrote ? "SetInt(逐值)" : "✘失败");
            return o;
        }

        internal static string AttitudeList(int[] values)
        {
            if (values == null) return "（无）";
            var sb = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0) sb.Append(",");
                if (values[i] == MissingValue) sb.Append("?");
                else sb.Append(values[i].ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        internal static string CourtText(int value)
        {
            return value == MissingValue ? "?" : value.ToString(CultureInfo.InvariantCulture);
        }

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (Our06Attitudes == null || Our06Attitudes.Length != VoteUiData.CellCount)
            {
                errs.Add("Our06 态度表长度=" + (Our06Attitudes == null ? "null" : Our06Attitudes.Length.ToString())
                    + "（应 = " + VoteUiData.CellCount + "）");
                return errs;
            }
            var seen = new HashSet<string>(StringComparer.Ordinal);
            string why;
            for (int i = 0; i < Our06Attitudes.Length; i++)
            {
                int a = Our06Attitudes[i];
                if (a < VoteModelPlan.AttitudeMin || a > VoteModelPlan.AttitudeMax)
                    errs.Add("Our06 第 " + (i + 1) + " 格态度=" + a + " 越界（应 −4..+4）");
                string name = VoteModelPlan.AttitudeVar(TargetDecree, i + 1);
                if (!seen.Add(name)) errs.Add("Our06 态度变量名重复：" + name);
                if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(name, out why)))
                    errs.Add("Our06 态度变量名形态致命：" + name + " ⇒ " + why);
                
                string bname = VoteModelPlan.AttitudeBaseVar(TargetDecree, i + 1);
                if (!seen.Add(bname)) errs.Add("Our06 基础值变量名重复（与结果撞名？）：" + bname);
                if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(bname, out why)))
                    errs.Add("Our06 基础值变量名形态致命：" + bname + " ⇒ " + why);
                if (string.Equals(bname, name, StringComparison.Ordinal))
                    errs.Add("基础值变量与结果变量同名：" + bname);
            }
            
            int cyRange = Our06CourtYes;
            if (cyRange < 0 || cyRange > VoteUiData.CourtSeats)
                errs.Add("Our06 法院合宪票数=" + Our06CourtYes + " 越界（应 0.." + VoteUiData.CourtSeats + "）");
            int seedRange = CourtSeedValue;
            if (seedRange < 0 || seedRange > VoteUiData.CourtSeats)
                errs.Add("法院种子的值=" + CourtSeedValue + " 越界（应 0.." + VoteUiData.CourtSeats + "）");
            string cy = VotePanelPlan.CourtYesVar(TargetDecree);
            if (!seen.Add(cy)) errs.Add("Our06 法院变量名重复：" + cy);
            if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(cy, out why)))
                errs.Add("Our06 法院变量名形态致命：" + cy + " ⇒ " + why);
            if (!seen.Add(Our06SeedLatch)) errs.Add("Our06 种子标记与其它变量重名：" + Our06SeedLatch);
            if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(Our06SeedLatch, out why)))
                errs.Add("Our06 种子标记形态致命：" + Our06SeedLatch + " ⇒ " + why);

            var att = new int?[Our06Attitudes.Length];
            for (int i = 0; i < att.Length; i++) att[i] = Our06Attitudes[i];
            int yes = VoteModelPlan.ParliamentYes(att);
            if (!VoteModelPlan.AllKnown(att)) errs.Add("Our06 11 格态度不是全可读");
            
            
            
            if (yes != 143) errs.Add("Our06 种子→议会票=" + yes + "（stretch + 两张票表下应 = 143）");
            if (!VoteModelPlan.ParliamentPasses(yes))
                errs.Add("Our06 种子→议会票=" + yes + " 未过门槛 " + VoteModelPlan.ParliamentThreshold
                    + "（stretch 后应 = 过）");
            
            int seedThreshold = CourtSeedValue;
            if (seedThreshold >= VoteUiData.CourtThreshold)
                errs.Add("法院种子的值=" + CourtSeedValue + " ≥ 门槛 " + VoteUiData.CourtThreshold
                    + " ⇒ 计票没跑时门禁会 fail-open（OI_Court 会变 true，13 条目标法令直接可签）");

            
            var allMissing = new bool[Our06Attitudes.Length];
            for (int i = 0; i < allMissing.Length; i++) allMissing[i] = true;
            string tableLua = BuildSeedLua(TargetDecree, allMissing, true, true);
            for (int i = 0; i < Our06Attitudes.Length; i++)
            {
                
                string expect = "Variable[\"" + VoteModelPlan.AttitudeBaseVar(TargetDecree, i + 1) + "\"] = "
                    + Our06Attitudes[i].ToString(CultureInfo.InvariantCulture) + ";";
                if (tableLua.IndexOf(expect, StringComparison.Ordinal) < 0)
                    errs.Add("Our06 种子 Lua 缺整表赋值：" + expect);
            }
            if (tableLua.IndexOf("Variable[\"" + VotePanelPlan.CourtYesVar(TargetDecree) + "\"] = "
                    + CourtSeedValue.ToString(CultureInfo.InvariantCulture) + ";", StringComparison.Ordinal) < 0)
                errs.Add("Our06 种子 Lua 缺法院整表赋值");
            if (tableLua.IndexOf("BaseGame.OI_AttBase_Our06_1 = 3;", StringComparison.Ordinal) >= 0
                || tableLua.IndexOf("BaseGame.OI_Att_Our06_1 = 3;", StringComparison.Ordinal) >= 0)
                errs.Add("Our06 种子 Lua 仍有点号赋值（真机实测读不到）");

            
            {
                if (DecreeShorts.Length != DecreeAttitudes.Length)
                    errs.Add("真法令短名数=" + DecreeShorts.Length + " 与态度表行数=" + DecreeAttitudes.Length + " 不一致");
                if (DecreeShorts.Length != DecreeCourtBase.Length)
                    errs.Add("态度表行数=" + DecreeAttitudes.Length + " 与法院法案基础值表行数="
                        + DecreeCourtBase.Length + " 不一致");
                
                
                
                
                
                
                
                
                
                int[] wantYes = new int[64];
                for (int k = 0; k < wantYes.Length; k++) wantYes[k] = 143;   
                int[] realYes = new int[] { 140, 129, 161, 162, 138, 143, 76, 150, 136, 84, 156, 162, 144 };
                for (int k = 0; k < realYes.Length; k++) wantYes[k] = realYes[k];
                
                bool[] wantPass = new bool[64];
                for (int k = 0; k < wantPass.Length; k++) wantPass[k] = true;
                wantPass[6] = false;   
                wantPass[9] = false;   
                for (int r = 0; r < DecreeAttitudes.Length; r++)
                {
                    string shortName = DecreeShorts[r];
                    string full = "Decree_OI_" + shortName;
                    if (RowOf(full) != r)
                        errs.Add(shortName + " 不是目标法令（IsTarget=" + IsTarget(full) + "）");
                    if (LatchVar(full) != SeedLatchPrefix + shortName)
                        errs.Add(shortName + " 种子标记名=" + LatchVar(full) + "（应 " + SeedLatchPrefix + shortName + "）");
                    int[] row = DecreeAttitudes9[r];
                    if (row == null || row.Length != VoteUiData.CellCount)
                    {
                        errs.Add(shortName + " 态度表长度=" + (row == null ? "null" : row.Length.ToString())
                            + "（应 = " + VoteUiData.CellCount + "）");
                        continue;
                    }
                    var cell = new int?[row.Length];
                    for (int i = 0; i < row.Length; i++)
                    {
                        if (row[i] < VoteModelPlan.AttitudeMin || row[i] > VoteModelPlan.AttitudeMax)
                            errs.Add(shortName + " 第 " + (i + 1) + " 格态度=" + row[i] + " 越界（应 −4..+4）");
                        cell[i] = row[i];
                    }
                    int total = VoteModelPlan.ParliamentYes(cell);
                    if (r < wantYes.Length && total != wantYes[r])
                        errs.Add(shortName + " 种子→议会票=" + total + "（2026-12-24 新表实算应 = " + wantYes[r] + "）");
                    if (r < wantPass.Length
                        && VoteModelPlan.ParliamentPasses(total) != wantPass[r])
                        errs.Add(shortName + " 种子→议会票=" + total + " · 门槛 "
                            + VoteModelPlan.ParliamentThreshold + " ⇒ "
                            + (wantPass[r] ? "应过（人类 2026-12-24 新表）"
                                           : "应不过（人类 2026-12-24 有意为之）"));
                    int[] courtBaseRow = DecreeCourtBase9[r];
                    if (courtBaseRow == null || courtBaseRow.Length != VoteCourtPlan.BlocCount)
                    {
                        errs.Add(shortName + " 法院法案基础值表长度="
                            + (courtBaseRow == null ? "null" : courtBaseRow.Length.ToString())
                            + "（应 = " + VoteCourtPlan.BlocCount + "）");
                        continue;
                    }
                    for (int b = 0; b < courtBaseRow.Length; b++)
                    {
                        if (courtBaseRow[b] < VoteCourtPlan.CourtBaseMin || courtBaseRow[b] > VoteCourtPlan.CourtBaseMax)
                            errs.Add(shortName + " 第 " + (b + 1) + " 仓法案基础值=" + courtBaseRow[b]
                                + " 越界（应 " + VoteCourtPlan.CourtBaseMin + ".." + VoteCourtPlan.CourtBaseMax + "）");
                        string bn = VoteCourtPlan.CourtBaseVar(full, b);
                        if (!seen.Add(bn)) errs.Add(shortName + " 法院法案基础值变量名重复：" + bn);
                        if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(bn, out why)))
                            errs.Add(shortName + " 法院法案基础值变量名形态致命：" + bn + " ⇒ " + why);
                    }
                }

                
                
                
                
                
                
                int[] human = new int[] { 3, 2, 2, 1, 2, 2, -1, 1, 0, 1, 0 };
                int row6 = RowOf(TargetDecree);
                if (row6 < 0) errs.Add("Our06 不再是目标法令（既有契约被破坏）");
                else
                {
                    for (int i = 0; i < human.Length; i++)
                        if (DecreeAttitudes[row6][i] != human[i])
                            errs.Add("Our06 第 " + (i + 1) + " 格被改=" + DecreeAttitudes[row6][i]
                                + "（人类给定应 = " + human[i] + "）");
                    int[] wantOur06Base = new int[] { 1, 1, 1, 1 };
                    for (int b = 0; b < VoteCourtPlan.BlocCount; b++)
                        if (DecreeCourtBase[row6][b] != wantOur06Base[b])
                            errs.Add("Our06 第 " + (b + 1) + " 仓法案基础值=" + DecreeCourtBase[row6][b]
                                + "（2026-12-24 态度基础值 +1 后应 = " + wantOur06Base[b] + "）");
                }
                
                
                
                
                if (DecreeShorts.Length != VoteGateCorePlan.DecreeCount)
                    errs.Add("种子表行数=" + DecreeShorts.Length + "（应 " + VoteGateCorePlan.DecreeCount + " = 槽位数）");
                for (int i = 0; i < DecreeShorts.Length; i++)
                {
                    string dfull = "Decree_OI_" + DecreeShorts[i];
                    if (!IsTarget(dfull)) errs.Add("第 " + (i + 1) + " 槽不是种子目标：" + dfull);
                    if (ExpectedAttitudes(dfull) == null) errs.Add("第 " + (i + 1) + " 槽没有态度表：" + dfull);
                    if (ExpectedCourtBase(dfull) == null) errs.Add("第 " + (i + 1) + " 槽没有法院法案基础值表：" + dfull);
                }
                if (IsTarget("Decree_Base_01")) errs.Add("原版法令 Decree_Base_01 被当成种子目标了");
                if (ExpectedAttitudes("Decree_Base_01") != null) errs.Add("原版法令竟然有态度表");
                if (ExpectedCourtBase("Decree_Base_01") != null) errs.Add("原版法令竟然有法院法案基础值表");
                if (CourtBaseVars("Decree_Base_01").Length != 0) errs.Add("原版法令竟然有修正变量名");
                
                for (int k = 0; k < 3; k++)
                {
                    string full = "Decree_OI_" + DecreeShorts[7 + k];
                    if (!IsTarget(full)) errs.Add("税收法案法令 " + full + " 不是种子目标（应 = 目标）");
                    if (ExpectedAttitudes(full) == null) errs.Add("税收法案法令 " + full + " 没有态度表");
                    if (ExpectedCourtBase(full) == null) errs.Add("税收法案法令 " + full + " 没有法院法案基础值表");
                }
                
                for (int k = 0; k < 3; k++)
                {
                    string full = "Decree_OI_" + DecreeShorts[10 + k];
                    if (!IsTarget(full)) errs.Add("新法令 " + full + " 不是种子目标（应 = 目标）");
                    if (ExpectedAttitudes(full) == null) errs.Add("新法令 " + full + " 没有态度表");
                    if (ExpectedCourtBase(full) == null) errs.Add("新法令 " + full + " 没有法院法案基础值表");
                }
                
                for (int k = 0; k < 3; k++)
                {
                    string want = "Our" + (11 + k + 1).ToString(CultureInfo.InvariantCulture);
                    if (!string.Equals(DecreeShorts[10 + k], want, StringComparison.Ordinal))
                        errs.Add("第 " + (11 + k) + " 条法令的短名=" + DecreeShorts[10 + k] + "（应 " + want + "）");
                }

                
                var world = new Dictionary<string, int>(StringComparer.Ordinal);
                int writes = 0;
                SeedReader rd = n =>
                {
                    int v;
                    return world.TryGetValue(n, out v) ? SeedRead.Present(v, "自检") : SeedRead.Absent("自检");
                };
                SeedIntWriter wr = (n, v) => { writes++; world[n] = v; return true; };
                CourtBaseSeedOutcome s1 = EnsureCourtBaseSeeded("Decree_OI_Our02", rd, wr);
                if (!s1.Wrote || !s1.Verified || s1.WroteCount != VoteCourtPlan.BlocCount)
                    errs.Add("Our02 法院法案基础值首次播种失败：" + s1.Message);
                int got;
                if (!world.TryGetValue(VoteCourtPlan.CourtBaseVar("Decree_OI_Our02", 0), out got) || got != 1)
                    errs.Add("Our02 第 1 仓法案基础值写进去的不是 1");
                if (!world.TryGetValue(VoteCourtPlan.CourtBaseVar("Decree_OI_Our02", 1), out got) || got != 1)
                    errs.Add("Our02 第 2 仓法案基础值写进去的不是 1");
                if (!world.TryGetValue(VoteCourtPlan.CourtBaseVar("Decree_OI_Our02", 2), out got) || got != 1)
                    errs.Add("Our02 第 3 仓法案基础值写进去的不是 1");
                
                if (!world.TryGetValue(VoteCourtPlan.CourtBaseVar("Decree_OI_Our02", 3), out got) || got != 3)
                    errs.Add("Our02 第 4 仓法案基础值写进去的不是 3（stretch 后）");
                int writesBefore = writes;
                CourtBaseSeedOutcome s2 = EnsureCourtBaseSeeded("Decree_OI_Our02", rd, wr);
                if (s2.Wrote || writes != writesBefore || !s2.Verified)
                    errs.Add("Our02 法院法案基础值第二次应 0 写（幂等）：写=" + s2.Wrote + " 次数差=" + (writes - writesBefore));
                CourtBaseSeedOutcome s3 = EnsureCourtBaseSeeded("Decree_OI_Our02", n => SeedRead.Unknown("自检"), wr);
                if (s3.Wrote || s3.UnknownCount != VoteCourtPlan.BlocCount)
                    errs.Add("法院法案基础值读状态未知时不应写（未知=" + s3.UnknownCount + " 写=" + s3.Wrote + "）");
                
                
                CourtBaseSeedOutcome s4 = EnsureCourtBaseSeeded("Decree_Base_01", rd, wr);
                if (s4.Target || s4.Wrote) errs.Add("非我们的法令 Decree_Base_01 不应被播种法院法案基础值");
                CourtBaseSeedOutcome s5 = EnsureCourtBaseSeeded("Decree_OI_Our11", rd, wr);
                if (!s5.Target || !s5.Wrote || !s5.Verified)
                    errs.Add("占位槽 Our11 应被播种法院法案基础值（安全默认）：" + s5.Message);
                for (int b = 0; b < VoteCourtPlan.BlocCount; b++)
                {
                    if (!world.TryGetValue(VoteCourtPlan.CourtBaseVar("Decree_OI_Our11", b), out got) || got != 1)
                        errs.Add("Our11 第 " + (b + 1) + " 仓法案基础值应 = 1（安全默认）");
                }
            }

            
            
            
            {
                string[] bn = AttitudeBaseVars(TargetDecree);
                if (bn.Length != VoteUiData.CellCount)
                    errs.Add("基础值变量名个数=" + bn.Length + "（应 " + VoteUiData.CellCount + "）");
                for (int i = 0; i < bn.Length; i++)
                {
                    if (bn[i] != VoteModelPlan.AttitudeBaseVar(TargetDecree, i + 1))
                        errs.Add("基础值变量名第 " + i + " 个=" + bn[i]);
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(bn[i], out why)))
                        errs.Add("基础值变量名形态致命：" + bn[i] + " ⇒ " + why);
                }
                string[] decl = AllDeclareNames(TargetDecree);
                int declWant = VoteUiData.CellCount + 2 + VoteCourtPlan.BlocCount + VoteUiData.CellCount;
                if (decl.Length != declWant)
                    errs.Add("声明名字数=" + decl.Length + "（应 " + declWant + " = 11 结果 + 法院 + latch + 4 法院基础 + 11 基础）");
                for (int i = 0; i < decl.Length; i++)
                {
                    string d = decl[i];
                    if (Array.IndexOf(decl, d) != i) { errs.Add("声明名字重复：" + d); break; }
                }

                
                var w2 = new Dictionary<string, int>(StringComparer.Ordinal);
                int writes2 = 0;
                SeedReader rd2 = n =>
                {
                    int v;
                    return w2.TryGetValue(n, out v) ? SeedRead.Present(v, "自检") : SeedRead.Absent("自检");
                };
                SeedIntWriter wr2 = (n, v) => { writes2++; w2[n] = v; return true; };
                SeedOutcome so = EnsureSeeded(TargetDecree, rd2, wr2);
                bool baseOk = true;
                for (int i = 0; i < VoteUiData.CellCount; i++)
                {
                    int got;
                    if (!w2.TryGetValue(bn[i], out got) || got != Our06Attitudes[i]) baseOk = false;
                }
                if (!baseOk) errs.Add("空世界播种后 OI_AttBase_Our06_* 不等于种子表");
                if (!so.Verified) errs.Add("空世界播种 Verified=false：" + so.Message);
                if (!so.AttVerified) errs.Add("空世界播种后结果 OI_Att_* 回读不符：" + AttitudeList(so.Att));
                bool resOk = true;
                for (int i = 0; i < VoteUiData.CellCount; i++)
                {
                    int got;
                    if (!w2.TryGetValue(VoteModelPlan.AttitudeVar(TargetDecree, i + 1), out got)
                        || got != Our06Attitudes[i]) resOk = false;
                }
                if (!resOk) errs.Add("无 mods 时结果 OI_Att_Our06_* 应等于 base（种子表）");
                
                int writesBefore2 = writes2;
                SeedOutcome so2 = EnsureSeeded(TargetDecree, rd2, wr2);
                if (so2.Wrote || writes2 != writesBefore2 || !so2.AttVerified)
                    errs.Add("第二次播种应 0 写且结果仍一致（写次差=" + (writes2 - writesBefore2) + "）");
            }
            return errs;
        }
    }
}
