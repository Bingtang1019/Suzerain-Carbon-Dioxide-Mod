































































using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Oikonomia
{
    







    internal static class FirstMegaCore
    {
        
        
        
        
        internal const string InvHighway = "BaseGame.Turn01_InT_Investment_Highway";
        
        internal const string InvRailway = "BaseGame.Turn01_InT_Investment_Railway";

        
        internal const string OnTimeHighway = "BaseGameSupport.Journal_Turn06_HighwayOpening";
        
        internal const string OnTimeRailway = "BaseGameSupport.Journal_Turn06_RailwayOpening";

        
        internal const string LateOpenHighway = "BaseGameSupport.Journal_Turn08_LateHighwayOpening";
        
        internal const string LateOpenRailway = "BaseGameSupport.Journal_Turn08_LateRailwayOpening";

        
        internal const string LateEnableHighway = "BaseGame.Enable_LateOpenHighway";
        
        internal const string LateEnableRailway = "BaseGame.Enable_LateOpenRailway";

        




        internal const string ProjHighway = "BaseGame.Policy_Economy_HighwayProject";
        
        internal const string ProjRailway = "BaseGame.Policy_Economy_RailwayProject";

        




        internal const string SharedOnTime = "BaseGame.Turn06_InT_OnTime";

        
        
        
        
        internal const string NirEd = "BaseGame.Economy";
        
        internal const string NirEdHist = "BaseGame.Economy_HistoricalData";
        internal const string EdGruni = "BaseGame.Economy_Gruni";
        internal const string EdBergia = "BaseGame.Economy_Bergia";

        internal const string TrWeak = "BaseGame.Situation_Economy_WeakTransportation";
        internal const string TrAverage = "BaseGame.Situation_Economy_AverageTransportation";
        internal const string TrImproved = "BaseGame.Situation_Economy_ImprovedTransportation";

        internal const string EdAgnland = "BaseGame.Economy_Agnland";
        internal const string EdNargis = "BaseGame.Economy_Nargis";
        internal const string EdGelsland = "BaseGame.Economy_Gelsland";
        internal const string EdGreaterHolsord = "BaseGame.Economy_GreaterHolsord";

        
        
        
        
        
        internal const string LatchStart = "BaseGameSupport.OI_ED_InT_Start_Done";
        
        internal const string LatchBothStart = "BaseGameSupport.OI_ED_InT_BothStart_Done";
        
        internal const string LatchDone = "BaseGameSupport.OI_ED_InT_Both_Done";
        
        internal const string LatchH3 = "BaseGameSupport.OI_ED_InT_H3_OnTime_Done";
        
        internal const string LatchL1 = "BaseGameSupport.OI_ED_InT_L1_OnTime_Done";

        
        
        
        
        internal const int NirEdLo = -50;
        internal const int NirEdHi = 500;
        
        internal const int OldRegLo = -20;
        internal const int OldRegHi = 200;
        
        internal const int NewRegLo = -20;
        internal const int NewRegHi = 50;
        
        internal const int RegionAdd = 1;

        






        internal const bool AlsoBackfillOldSaves = true;

        
        
        
        
        internal sealed class Line
        {
            
            internal readonly string Key;
            
            internal readonly string Label;
            
            internal readonly string Invest;
            
            internal readonly string OnTime;
            
            internal readonly string LateOpen;
            
            internal readonly string LateEnable;
            
            internal readonly string Proj;
            
            internal readonly string RegionLatch;
            
            internal readonly string[] RegionVars;
            
            internal readonly string[] RegionLabels;

            internal Line(string key, string label, string invest, string onTime, string lateOpen,
                          string lateEnable, string proj, string regionLatch,
                          string[] vars, string[] labels)
            {
                Key = key; Label = label; Invest = invest; OnTime = onTime; LateOpen = lateOpen;
                LateEnable = lateEnable; Proj = proj; RegionLatch = regionLatch;
                RegionVars = vars; RegionLabels = labels;
            }
        }

        





        internal static readonly Line[] Lines =
        {
            new Line("H3", "H-3 公路", InvHighway, OnTimeHighway, LateOpenHighway,
                     LateEnableHighway, ProjHighway, LatchH3,
                     new[] { EdAgnland, EdNargis },
                     new[] { "阿格兰", "纳尔吉斯" }),
            new Line("L1", "L-1 铁路", InvRailway, OnTimeRailway, LateOpenRailway,
                     LateEnableRailway, ProjRailway, LatchL1,
                     new[] { EdNargis, EdGelsland, EdGreaterHolsord },
                     new[] { "纳尔吉斯", "盖尔斯兰", "大霍尔索德" }),
        };

        
        internal enum EdStep
        {
            
            None = 0,
            
            GrantStart = 1,
            
            GrantBothTopUp = 2,
            
            MarkOnly = 3,
        }

        
        internal struct EdPlan
        {
            
            internal EdStep Start;
            
            internal int StartAdd;
            
            internal EdStep BothStep;
            
            internal int BothAdd;
        }

        











        internal static EdPlan PlanStartEd(bool any, bool both, bool startLatched, bool bothLatched,
                                           int startEd, int bothEd)
        {
            var p = new EdPlan { Start = EdStep.None, StartAdd = 0, BothStep = EdStep.None, BothAdd = 0 };
            if (!any) return p;

            if (!startLatched)
            {
                p.StartAdd = startEd;
                p.Start = startEd > 0 ? EdStep.GrantStart : EdStep.MarkOnly;
                
            }

            if (both && !bothLatched)
            {
                p.BothAdd = bothEd - startEd;
                p.BothStep = p.BothAdd > 0 ? EdStep.GrantBothTopUp : EdStep.MarkOnly;
            }
            return p;
        }

        


        internal static bool IsOpened(Line ln, Func<string, bool> isTrue)
        {
            if (ln == null || isTrue == null) return false;
            return isTrue(ln.OnTime) || isTrue(ln.LateOpen);
        }

        
        internal static string OpenedCriterion(Line ln)
        {
            if (ln == null) return "";
            return "(" + ln.OnTime + " == true || " + ln.LateOpen + " == true)";
        }

        
        internal static string OnTimeCriterion(Line ln)
        {
            if (ln == null) return "";
            return ln.OnTime + " == true";
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        


        internal enum NameGate
        {
            
            InTable,
            
            NeedDeclare,
            
            LedgerFallback,
        }

        





        internal static NameGate NameGateFor(bool inTable, bool asked)
        {
            if (inTable) return NameGate.InTable;
            return asked ? NameGate.NeedDeclare : NameGate.LedgerFallback;
        }

        





        internal static bool NameReadableAfterDeclare(bool declared, bool recheckInTable)
        {
            return declared && recheckInTable;
        }

        




        internal interface INameTable
        {
            



            bool InEngineNameTable(string name, out bool asked);
            
            bool TryIsDeclared(string name, out bool declared);
            




            bool DeclareBool(string name);
        }

        


        internal struct NameEnsure
        {
            
            internal NameGate Gate;
            
            internal bool Declared;
            
            internal bool RecheckAsked;
            
            internal bool RecheckInTable;
        }

        








        internal static bool EnsureName(INameTable table, string name, out NameEnsure r)
        {
            r = new NameEnsure();
            if (table == null || string.IsNullOrEmpty(name)) { r.Gate = NameGate.LedgerFallback; return false; }

            bool asked;
            bool inTable = table.InEngineNameTable(name, out asked);
            r.Gate = NameGateFor(inTable, asked);

            if (r.Gate == NameGate.InTable)
            {
                r.RecheckAsked = true;
                r.RecheckInTable = true;
                return true;
            }

            if (r.Gate == NameGate.LedgerFallback)
            {
                
                bool declaredOld;
                if (table.TryIsDeclared(name, out declaredOld) && declaredOld) return true;
                return table.DeclareBool(name);
            }

            
            bool declared = table.DeclareBool(name);
            bool asked2;
            bool inTable2 = table.InEngineNameTable(name, out asked2);
            r.Declared = declared;
            r.RecheckAsked = asked2;
            r.RecheckInTable = inTable2;
            return NameReadableAfterDeclare(declared, inTable2);
        }

        
        
        
        
        
        
        
        
        
        internal static string NumInstr(string name, int value)
        {
            return "Variable[\"" + name + "\"] = " + value.ToString(CultureInfo.InvariantCulture) + ";";
        }

        internal static string BoolInstr(string name, bool value)
        {
            return "Variable[\"" + name + "\"] = " + (value ? "true" : "false") + ";";
        }

        
        internal static string Chunk(params string[] stmts)
        {
            if (stmts == null || stmts.Length == 0) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < stmts.Length; i++) sb.Append(stmts[i]);
            return sb.ToString();
        }

        




        internal static string RegionGrantInstr(Line ln, int[] current)
        {
            if (ln == null || current == null || current.Length != ln.RegionVars.Length) return "";
            var stmts = new string[ln.RegionVars.Length + 1];
            for (int k = 0; k < ln.RegionVars.Length; k++)
                stmts[k] = NumInstr(ln.RegionVars[k], current[k] + RegionAdd);
            stmts[ln.RegionVars.Length] = BoolInstr(ln.RegionLatch, true);
            return Chunk(stmts);
        }

        
        internal static string NirEdInstr(int current, int add, string latch)
        {
            return Chunk(NumInstr(NirEd, current + add), BoolInstr(latch, true));
        }

        
        internal static string DoneInstr(int gruni, int bergia, int add, string latch)
        {
            return Chunk(NumInstr(EdGruni, gruni + add), NumInstr(EdBergia, bergia + add), BoolInstr(latch, true));
        }

        
        
        
        











        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            var expect = new Dictionary<string, string[]>
            {
                { "H3", new[] { EdAgnland, EdNargis } },
                { "L1", new[] { EdNargis, EdGelsland, EdGreaterHolsord } },
            };
            if (Lines.Length != expect.Count)
                errs.Add("S1 线数 = " + Lines.Length + "，期望 " + expect.Count);

            
            var forbidden = new[] { SharedOnTime };

            var latches = new HashSet<string>();
            var allWritten = new HashSet<string> { NirEd, EdGruni, EdBergia };
            for (int i = 0; i < Lines.Length; i++)
            {
                Line ln = Lines[i];
                string[] want;
                if (!expect.TryGetValue(ln.Key, out want)) { errs.Add("S1 未知线键 " + ln.Key); continue; }

                
                if (ln.RegionVars.Length != want.Length)
                    errs.Add("S1 " + ln.Key + " 地区数 = " + ln.RegionVars.Length + "，期望 " + want.Length);
                else
                    for (int k = 0; k < want.Length; k++)
                        if (ln.RegionVars[k] != want[k])
                            errs.Add("S1 " + ln.Key + " 第 " + (k + 1) + " 个地区 = " + ln.RegionVars[k]
                                     + "，期望 " + want[k]);
                if (ln.RegionLabels.Length != ln.RegionVars.Length)
                    errs.Add("S1 " + ln.Key + " 标签数与变量数不一致");
                foreach (var v in ln.RegionVars) allWritten.Add(v);

                
                if (ln.OnTime.IndexOf("Journal_Turn06_", StringComparison.Ordinal) < 0)
                    errs.Add("S2 " + ln.Key + " 准时判据不是分线 Journal 旗：" + ln.OnTime);
                
                if (ln.LateOpen.IndexOf("Journal_Turn08_Late", StringComparison.Ordinal) < 0)
                    errs.Add("S3 " + ln.Key + " 缺少『迟开通』分线旗（完工判据会退化成只认准时）：" + ln.LateOpen);
                if (ln.LateOpen == ln.OnTime)
                    errs.Add("S3 " + ln.Key + " 准时旗与迟开旗同一个变量（等于丢掉『含迟到』这一半）：" + ln.OnTime);
                if (ln.Invest.IndexOf("Turn01_InT_Investment_", StringComparison.Ordinal) < 0)
                    errs.Add("S2 " + ln.Key + " 开工前置不是 Turn01_InT_Investment_*：" + ln.Invest);

                
                foreach (var badName in forbidden)
                    foreach (var criterion in new[] { ln.OnTime, ln.LateOpen, ln.Invest, ln.Proj })
                        if (criterion == badName)
                            errs.Add("S4 " + ln.Key + " 判据里出现了禁用共用旗：" + badName);

                
                if (string.IsNullOrEmpty(ln.RegionLatch) || !latches.Add(ln.RegionLatch))
                    errs.Add("S5 " + ln.Key + " 沿线闩为空或重复：" + ln.RegionLatch);
            }
            foreach (var g in new[] { LatchStart, LatchBothStart, LatchDone })
            {
                if (string.IsNullOrEmpty(g) || !latches.Add(g))
                    errs.Add("S5 全局闩为空或重复：" + g);
            }
            foreach (var l in latches)
                if (allWritten.Contains(l))
                    errs.Add("S5 闩与某个被写变量同名：" + l);

            
            var samples = new List<KeyValuePair<string, string>>();
            samples.Add(new KeyValuePair<string, string>("ED 单档", NirEdInstr(10, 1, LatchStart)));
            samples.Add(new KeyValuePair<string, string>("ED 双线档", NirEdInstr(10, 2, LatchBothStart)));
            samples.Add(new KeyValuePair<string, string>("完工档", DoneInstr(5, 3, 1, LatchDone)));
            for (int L = 0; L < Lines.Length; L++)
                samples.Add(new KeyValuePair<string, string>(
                    "沿线档(" + Lines[L].Key + ")",
                    RegionGrantInstr(Lines[L], new int[Lines[L].RegionVars.Length])));

            for (int i = 0; i < samples.Count; i++)
            {
                string tag = "S6[" + samples[i].Key + "]";
                CheckInstr(samples[i].Value, tag, errs);
                
                if (!EndsWithLatch(samples[i].Value, latches))
                    errs.Add("S7 " + samples[i].Key + " 的 chunk 没有以闩收尾（值+闩必须同批）：" + samples[i].Value);
            }

            
            if (CountStmts(NirEdInstr(0, 1, LatchStart)) != 2) errs.Add("S6 ED 档语句数 ≠ 2");
            if (CountStmts(DoneInstr(0, 0, 1, LatchDone)) != 3) errs.Add("S6 完工档语句数 ≠ 3");
            for (int L = 0; L < Lines.Length; L++)
            {
                int want = Lines[L].RegionVars.Length + 1;
                int got = CountStmts(RegionGrantInstr(Lines[L], new int[Lines[L].RegionVars.Length]));
                if (got != want)
                    errs.Add("S6 " + Lines[L].Key + " 沿线 chunk 语句数 = " + got + "，期望 " + want + "（地区数+闩）");
            }
            
            CheckPlan("S8[a]", PlanStartEd(false, false, false, false, 1, 3),
                EdStep.None, 0, EdStep.None, 0, errs);
            CheckPlan("S8[b] 单条开工", PlanStartEd(true, false, false, false, 1, 3),
                EdStep.GrantStart, 1, EdStep.None, 0, errs);
            CheckPlan("S8[c] 已发过", PlanStartEd(true, false, true, false, 1, 3),
                EdStep.None, 0, EdStep.None, 0, errs);
            CheckPlan("S8[d] 两条同时开工（一次落地两档）", PlanStartEd(true, true, false, false, 1, 3),
                EdStep.GrantStart, 1, EdStep.GrantBothTopUp, 2, errs);
            CheckPlan("S8[e] 先一条、后补第二条", PlanStartEd(true, true, true, false, 1, 3),
                EdStep.None, 0, EdStep.GrantBothTopUp, 2, errs);
            CheckPlan("S8[f] 两档都发过", PlanStartEd(true, true, true, true, 1, 3),
                EdStep.None, 0, EdStep.None, 0, errs);
            CheckPlan("S8[g] StartEd=0 ⇒ 只打闩", PlanStartEd(true, false, false, false, 0, 3),
                EdStep.MarkOnly, 0, EdStep.None, 0, errs);
            CheckPlan("S8[h] BothEd==StartEd ⇒ 只打闩", PlanStartEd(true, true, true, false, 2, 2),
                EdStep.None, 0, EdStep.MarkOnly, 0, errs);
            CheckPlan("S8[i] cfg 写反（BothEd<StartEd）⇒ 不倒扣", PlanStartEd(true, true, true, false, 3, 1),
                EdStep.None, 0, EdStep.MarkOnly, -2, errs);

            return errs;
        }

        
        private static void CheckPlan(string tag, EdPlan got,
            EdStep s, int sAdd, EdStep b, int bAdd, List<string> errs)
        {
            if (got.Start != s || got.StartAdd != sAdd || got.BothStep != b || got.BothAdd != bAdd)
                errs.Add(tag + " 期望 (" + s + "," + sAdd + "," + b + "," + bAdd + ") 实得 ("
                         + got.Start + "," + got.StartAdd + "," + got.BothStep + "," + got.BothAdd + ")");
        }

        
        private static bool EndsWithLatch(string chunk, HashSet<string> latches)
        {
            if (string.IsNullOrEmpty(chunk)) return false;
            string last = null;
            foreach (var raw in chunk.Split(';'))
            {
                string f = raw.Trim();
                if (f.Length > 0) last = f;
            }
            if (last == null) return false;
            foreach (var l in latches)
                if (last == "Variable[\"" + l + "\"] = true") return true;
            return false;
        }

        
        private static void CheckInstr(string t, string tag, List<string> errs)
        {
            if (t == null) { errs.Add(tag + " 为 null"); return; }
            if (!t.TrimEnd().EndsWith(";", StringComparison.Ordinal))
                errs.Add(tag + " 不以 ; 结尾：" + t);
            int n = 0;
            foreach (var raw in t.Split(';'))
            {
                string f = raw.Trim();
                if (f.Length == 0) continue;
                n++;
                if (f.IndexOf("Variable[\"", StringComparison.Ordinal) != 0)
                    errs.Add(tag + " 第 " + n + " 句不以 Variable[\" 开头：" + f);
                if (f.IndexOf("+=", StringComparison.Ordinal) >= 0 || f.IndexOf("-=", StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " 第 " + n + " 句含复合赋值糖：" + f);
                if (f.IndexOf("Wait(", StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " 第 " + n + " 句含 Wait(：" + f);
                string stripped = Regex.Replace(f, "Variable\\[\"[^\"]*\"\\]", "");
                string rest = Regex.Replace(stripped, "[\\s=\\-0-9truefals;]", "");
                if (rest.Length != 0)
                    errs.Add(tag + " 第 " + n + " 句引号外有裸名残留：'" + rest + "' 原句=" + f);
            }
            if (n == 0) errs.Add(tag + " 一条语句都没有");
        }

        private static int CountStmts(string t)
        {
            if (string.IsNullOrEmpty(t)) return 0;
            int n = 0;
            foreach (var raw in t.Split(';')) if (raw.Trim().Length > 0) n++;
            return n;
        }
    }
}
