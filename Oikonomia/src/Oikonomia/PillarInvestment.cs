using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.Shared;
using Suzerain.PatchBus;

namespace Oikonomia
{
    

























































































    internal static class PillarInvestment
    {
        
        
        

        









        internal const string DecisionName = "Turn06_Decision_RegionalInvestment_Pillar";

        



        internal const string C2RequiredPrefix = "Turn06_Decision_RegionalInvestment";

        
        internal const string ConditionalName = "OI_Conditional_EnableRegionalInvestmentPillar";

        internal const string DecisionPath = "Sordland/Decisions";

        






        internal const string ConditionalPath = "Sordland/Conditional Instructions/Check On Specific Turn + Step";

        
        internal const string AssignedToken = "Sordland_City_Holsord";

        
        
        

        
        internal const int TargetTurnNo = 6;

        













        internal const int TargetStepNo = 3;

        





        private static readonly int TurnNoRuntime = TargetTurnNo;
        private static readonly int StepNoRuntime = TargetStepNo;

        
        
        

        

        internal static string TitleV => L10n.T("区域投资决定", "Regional Investment Decision");

        
        internal static string HubTitleV => L10n.T("区域投资决定", "Regional Investment Decision");

        
        internal static string HubDescriptionV => L10n.T("一项面向三大经济支柱地区的协议区域投资。",
            "A negotiated regional investment covering the three economic pillar regions.");

        













        internal static string DescriptionV => L10n.T(
            "格斯·曼格 和 西蒙·霍尔 制定了一项广泛的地区投资计划，通过增加市政预算、针对特定行业进行补助和向有流动性问题的公司提供无息贷款，来振兴三大经济支柱地区的其中之一或更多，以便使其得以将增益辐射至全国，并通过其建立的产业优势来协同其他经济脆弱地区的发展，从而更快结束经济衰退。该提案可以在以下地区实施：大霍尔索德地区，纳尔吉斯地区和盖尔斯兰地区[-2 政府预算]",
            "Gus Manger and Symon Holl have prepared an extensive regional investment package to revitalize one or more of the three economic pillar regions by boosting municipal budgets, providing grants to specific industries and giving interest-free loans to companies with liquidity problems, so that the gains spread across the country and its established industrial strengths work with other economically fragile regions, ending the recession sooner. The proposal can be implemented in one of the following regions: Greater Holsord Region, Nargis Region and Gelsland Region[-2 Government Budget]");

        
        
        

        
        internal sealed class RegionRow
        {
            public string Label;       
            public string LabelEn;     
            public string RegionKey;   
            public int Opinion;        
        }

        

        internal static string DisplayLabel(RegionRow row)
        {
            if (row == null) return "";
            return L10n.T(row.Label, row.LabelEn);
        }

        



        internal static readonly RegionRow[] Rows =
        {
            
            new RegionRow { Label = "大霍尔索德地区", LabelEn = "Greater Holsord Region", RegionKey = "GreaterHolsord", Opinion = 2 },
            
            new RegionRow { Label = "纳尔吉斯地区",   LabelEn = "Nargis Region",          RegionKey = "Nargis",         Opinion = 1 },
            
            new RegionRow { Label = "盖尔斯兰地区",   LabelEn = "Gelsland Region",        RegionKey = "Gelsland",       Opinion = 1 },
        };

        

        internal static string DontInvestText => L10n.T("不投资", "Don't invest");

        
        internal const string DontInvestTextZh = "不投资";

        
        internal const int BudgetPerRegion = 2;

        
        internal const string DontInvestKey = "DontInvest";

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal enum FlagEmit { None = 0, PolicyOnly = 1, DecisionOnly = 2, AllFour = 3 }

        



        internal const FlagEmit EmitFlags = FlagEmit.PolicyOnly;

        





        private static readonly FlagEmit EmitNow = EmitFlags;

        
        internal static string EmitFlagsNow { get { return EmitNow.ToString(); } }

        




        internal static bool EmitsPolicyFlag
        {
            get { return EmitNow == FlagEmit.PolicyOnly || EmitNow == FlagEmit.AllFour; }
        }

        
        private static bool EmitsDecisionFlag
        {
            get { return EmitNow == FlagEmit.DecisionOnly || EmitNow == FlagEmit.AllFour; }
        }

        internal static string DecisionFlag(string regionKey) { return "BaseGame.Decision_Turn06_RegionalInvestment_Pillar_" + regionKey; }
        internal static string PolicyFlag(string regionKey) { return "BaseGame.Policy_Economy_RegionalInvestment_Pillar_" + regionKey; }
        internal static string JournalFlag(string regionKey) { return "BaseGameSupport.Journal_Turn06_RegionalInvestmentPillar_" + regionKey; }
        internal static string NewsFlag(string regionKey) { return "BaseGameSupport.News_Turn06_RegionalInvestmentPillar_" + regionKey; }

        



        internal static List<string> EmittedFlagNames()
        {
            var names = new List<string>();
            for (int i = 0; i < Rows.Length; i++)
            {
                if (EmitsPolicyFlag) names.Add(PolicyFlag(Rows[i].RegionKey));
                if (EmitsDecisionFlag) names.Add(DecisionFlag(Rows[i].RegionKey));
                if (EmitNow == FlagEmit.AllFour)
                {
                    names.Add(JournalFlag(Rows[i].RegionKey));
                    names.Add(NewsFlag(Rows[i].RegionKey));
                }
            }
            names.Add(DecisionFlag(DontInvestKey));
            return names;
        }

        
        private static readonly HashSet<string> _declaredFlags = new HashSet<string>(StringComparer.Ordinal);

        








        private static bool IsDeclared(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            
            
            
            
            
            
            
            bool asked;
            if (ArticyVars.InEngineNameTable(name, out asked)) return true;   
            if (asked) return false;                                          
            bool live;
            if (ArticyVars.TryIsDeclared(name, out live)) return live;        
            return _declaredFlags.Contains(name);                             
        }

        















        internal static void RegisterFlags()
        {
            try
            {
                _declaredFlags.Clear();
                var want = EmittedFlagNames();
                int ok = 0;
                var sb = new StringBuilder();
                for (int i = 0; i < want.Count; i++)
                {
                    if (!ArticyVars.DeclareBool(want[i]))
                    {
                        W("[OI][pillar][vars] ⚠ 旗标声明没成功（DeclareBool=false）：" + want[i]
                          + " ⇒ **注入期不影响指令内容**（指令是无条件写的），但**点卡时必须已登记**"
                          + "（裸名要靠它换算成 Variable[\"名\"]）⇒ C2 会在执行前用 EnsureDeclaredForRun 再补一次；"
                          + "若那次仍失败，`[OI][c2][prep] 已声明<需要` 会明白报出来");
                        continue;
                    }
                    _declaredFlags.Add(want[i]);
                    sb.Append("Variable[\"").Append(want[i]).Append("\"] = false; ");
                    ok++;
                }
                if (sb.Length > 0 && !OiLua.RunInstant(sb.ToString()))
                    W("[OI][pillar][vars] ⚠ 旗标建键（Variable[...]=false）失败 ⇒ 只有内存声明，重进可能丢");
                L("[OI][pillar][vars] 旗标登记：策略=" + EmitFlagsNow + " 需要=" + want.Count + " 成功=" + ok
                  + "｜口径（2026-11-30 第三轮）：登记不决定指令写不写（指令里的旗标行一律写成裸名"
                  + " <名> = true;，无条件输出）；登记决定的是「点卡时裸名能不能被换算成 Variable[\"名\"]」。"
                  + "本行 成功<需要 不是失败——点卡那一刻 C2 会先跑 EnsureDeclaredForRun 再换算，"
                  + "并以 [OI][c2][conv] / [OI][c2][verify] 旗标回读 为准");
            }
            catch (Exception e) { W("[OI][pillar][vars] RegisterFlags 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        














        internal static string FlagStatement(string name)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("旗标名为空", "name");
            return name + " = true;";
        }

        
        internal static bool IsBareFlagStatement(string stmt)
        {
            var t = ParseStatement(stmt);
            return t != null && !t.FullTable;
        }

        








        internal static readonly string[] ConvertEarlyOutMarkers = { "Variable[", "Variable={" };

        
        internal static List<string> EarlyOutTriggers(string instruction)
        {
            var hit = new List<string>();
            if (string.IsNullOrEmpty(instruction)) return hit;
            for (int i = 0; i < ConvertEarlyOutMarkers.Length; i++)
                if (instruction.IndexOf(ConvertEarlyOutMarkers[i], StringComparison.Ordinal) >= 0)
                    hit.Add(ConvertEarlyOutMarkers[i]);
            return hit;
        }

        







        internal const string DeferMarker = "Wait(";

        



        internal static bool IsOwnFlag(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            var want = EmittedFlagNames();
            for (int i = 0; i < want.Count; i++)
                if (string.Equals(want[i], name, StringComparison.Ordinal)) return true;
            return false;
        }

        











        private static List<string> FlagStatementsFor(string regionKey)
        {
            var stmts = new List<string>(4);

            
            if (string.Equals(regionKey, DontInvestKey, StringComparison.Ordinal))
            {
                stmts.Add(FlagStatement(DecisionFlag(regionKey)));
                return stmts;
            }

            if (EmitsPolicyFlag) stmts.Add(FlagStatement(PolicyFlag(regionKey)));
            if (EmitsDecisionFlag) stmts.Add(FlagStatement(DecisionFlag(regionKey)));
            if (EmitNow == FlagEmit.AllFour)
            {
                stmts.Add(FlagStatement(JournalFlag(regionKey)));
                stmts.Add(FlagStatement(NewsFlag(regionKey)));
            }
            return stmts;
        }

        












        private static bool EconomyVarWritable(string varName)
        {
            if (!EconomyConfig.NewRegionsEnabledOn) return false;
            if (!_econDeclWarned)
            {
                bool live;
                if (ArticyVars.TryIsDeclared(varName, out live) && !live)
                {
                    _econDeclWarned = true;
                    W("[OI][pillar][vars] ⚠ 注入此刻 " + varName + " 还不在声明表里（Regions214 稍后才 DeclareAll）"
                      + " ⇒ 仍然写进指令；点卡时若仍未登记，`[OI][c2][verify] 生效=False` 会抓到");
                }
            }
            return true;
        }

        
        private static bool _econDeclWarned;

        








        internal static string DontInvestInstruction
        {
            get
            {
                
                return string.Join("\n", FlagStatementsFor(DontInvestKey).ToArray());
            }
        }

        
        
        

        







        internal static string InstructionFor(RegionRow row)
        {
            if (row == null) throw new ArgumentNullException("row");

            var stmts = FlagStatementsFor(row.RegionKey);                  
            stmts.Add("BaseGame.GovernmentBudget -= " + BudgetPerRegion + ";");
            stmts.Add("BaseGame.Public_Opinion += " + row.Opinion + ";");
            
            
            
            var eco = Regions214.EconomyVarFor(row.RegionKey);
            if (EconomyVarWritable(eco)) stmts.Add(eco + " += 1;");
            else W("[OI][pillar][vars] ⚠ " + eco + " 未登记（cfg [NewRegions] Enabled=false？）"
                   + " ⇒ 该行**不写进指令**（写进去会让整串中止）｜「" + row.Label + "」");
            return string.Join("\n", stmts.ToArray());
        }

        
        
        

        private static bool On { get { return EconomyConfig.PillarInvestmentOn; } }

        


        internal static List<DecisionSpec> Decisions()
        {
            var list = new List<DecisionSpec>();
            if (!On) return list;

            var opts = new List<DecisionOptionSpec>(Rows.Length + 1);
            for (int i = 0; i < Rows.Length; i++)
            {
                opts.Add(new DecisionOptionSpec
                {
                    Text = DisplayLabel(Rows[i]),
                    Condition = "",                    
                    Instruction = InstructionFor(Rows[i])
                });
            }
            opts.Add(new DecisionOptionSpec
            {
                Text = DontInvestText,
                Condition = "",
                Instruction = DontInvestInstruction
            });

            list.Add(new DecisionSpec
            {
                
                NameInDatabase = DecisionName,
                Path = DecisionPath,
                Title = TitleV,
                Description = DescriptionV,
                HubTitle = HubTitleV,
                HubDescription = HubDescriptionV,
                
                StoryFragmentCondition = "",
                AssignedToken = AssignedToken,
                
                OnStoryFragmentBeginInstruction = "",
                OnStoryFragmentEndInstruction = "",
                Options = opts
            });

            LogOnce();
            return list;
        }

        








        internal static List<ConditionalInstructionSpec> Conditionals()
        {
            var list = new List<ConditionalInstructionSpec>();
            if (!On) return list;

            list.Add(new ConditionalInstructionSpec
            {
                NameInDatabase = ConditionalName,
                Path = ConditionalPath,
                
                Priority = 0,
                CheckPerTurn = false,                 
                CheckPerStep = false,                 
                CheckOnTurnNo = TargetTurnNo,         
                CheckOnStepNo = TargetStepNo,         
                CheckPerStoryFragment = false,        
                IsOneTime = false,                    
                Condition = "",                       
                
                Instruction = "EnableDecision(\"" + DecisionName + "\");"
            });

            LogOnce();
            return list;
        }

        
        internal static bool OwnsDecisionName(string name)
        {
            return string.Equals(name, DecisionName, StringComparison.Ordinal);
        }

        
        
        

        
        internal sealed class StmtTarget
        {
            
            public string Name;
            
            public bool FullTable;
            
            public string Raw;
        }

        








        internal static StmtTarget ParseStatement(string stmt)
        {
            if (stmt == null) return null;
            string s = stmt.Trim();
            if (s.Length == 0) return null;

            
            const string kPrefix = "Variable[\"";
            if (s.StartsWith(kPrefix, StringComparison.Ordinal))
            {
                int q = s.IndexOf('"', kPrefix.Length);
                if (q > kPrefix.Length)
                {
                    int k = q + 1;
                    while (k < s.Length && s[k] == ' ') k++;
                    if (k < s.Length && s[k] == ']')
                    {
                        k++;
                        while (k < s.Length && s[k] == ' ') k++;
                        
                        if (k < s.Length && "=+-*/.".IndexOf(s[k]) >= 0)
                            return new StmtTarget
                            {
                                Name = s.Substring(kPrefix.Length, q - kPrefix.Length),
                                FullTable = true,
                                Raw = s
                            };
                    }
                }
            }

            
            int at = s.Length;
            int a1 = s.IndexOf("+=", StringComparison.Ordinal);
            int a2 = s.IndexOf("-=", StringComparison.Ordinal);
            int a3 = s.IndexOf('=');
            if (a1 >= 0 && a1 < at) at = a1;
            if (a2 >= 0 && a2 < at) at = a2;
            if (a3 >= 0 && a3 < at) at = a3;
            if (at >= s.Length) return null;                       
            string name = s.Substring(0, at).Trim();
            if (name.Length == 0) return null;
            return new StmtTarget { Name = name, FullTable = false, Raw = s };
        }

        
        internal static List<string> StatementVars(string instruction)
        {
            var back = new List<string>();
            if (string.IsNullOrEmpty(instruction)) return back;
            var parts = instruction.Split('\n');
            for (int i = 0; i < parts.Length; i++)
            {
                string s = parts[i] == null ? "" : parts[i].Trim();
                if (s.Length == 0) continue;
                var t = ParseStatement(s);
                back.Add(t == null ? s : t.Name);                  
            }
            return back;
        }

        
        internal static List<StmtTarget> StatementTargets(string instruction)
        {
            var back = new List<StmtTarget>();
            if (string.IsNullOrEmpty(instruction)) return back;
            var parts = instruction.Split('\n');
            for (int i = 0; i < parts.Length; i++)
            {
                var t = ParseStatement(parts[i]);
                if (t != null) back.Add(t);
            }
            return back;
        }

        
        internal static readonly string[] AlwaysRegistered =
        {
            "BaseGame.GovernmentBudget",
            "BaseGame.Public_Opinion",
        };

        
        internal static bool IsStaticallySafeBareName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            for (int k = 0; k < AlwaysRegistered.Length; k++)
                if (string.Equals(name, AlwaysRegistered[k], StringComparison.Ordinal)) return true;
            for (int k = 0; k < Regions214.Vars.Length; k++)
                if (string.Equals(name, Regions214.Vars[k], StringComparison.Ordinal)) return true;
            return false;
        }

        







        internal static List<string> NeededVars(string instruction)
        {
            var names = new List<string>();
            var targets = StatementTargets(instruction);
            for (int i = 0; i < targets.Count; i++)
            {
                string n = targets[i].Name;
                if (string.IsNullOrEmpty(n)) continue;
                if (names.IndexOf(n) < 0) names.Add(n);
            }
            return names;
        }

        















        internal static void EnsureDeclaredForRun(string instruction, out int need, out int declared, out int patched)
        {
            need = declared = patched = 0;
            try
            {
                var want = NamesNeededAtRun(instruction);
                need = want.Count;
                for (int i = 0; i < want.Count; i++)
                {
                    string n = want[i];
                    bool asked;
                    if (ArticyVars.InEngineNameTable(n, out asked)) { declared++; continue; }   

                    
                    
                    
                    if (ArticyVars.DeclareBool(n))
                    {
                        _declaredFlags.Add(n);
                        patched++;
                        if (asked)
                        {
                            bool asked2;
                            if (ArticyVars.InEngineNameTable(n, out asked2) || !asked2) declared++;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                W("[OI][pillar][decl] 执行前声明异常：" + e.GetType().Name + " — " + e.Message);
            }
        }

        







        private static List<string> NamesNeededAtRun(string instruction)
        {
            var names = new List<string>();
            var own = EmittedFlagNames();
            for (int i = 0; i < own.Count; i++)
                if (names.IndexOf(own[i]) < 0) names.Add(own[i]);
            var targets = NeededVars(instruction);
            for (int i = 0; i < targets.Count; i++)
                if (names.IndexOf(targets[i]) < 0) names.Add(targets[i]);
            return names;
        }

        






        internal static void EnsureDeclaredOnly()
        {
            var want = EmittedFlagNames();
            int ok = 0;
            for (int i = 0; i < want.Count; i++)
                if (ArticyVars.DeclareBool(want[i])) { _declaredFlags.Add(want[i]); ok++; }
            L("[OI][pillar][decl] 自愈：只声明、**不写 Lua**（不会把已置 true 的旗标打回 false）｜需要="
              + want.Count + " 声明成功=" + ok);
        }

        
        
        
        
        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (!On) return errs;                      

            const string tag = "pillar[" + DecisionName + "]";

            
            var expect = new[] { "大霍尔索德地区", "纳尔吉斯地区", "盖尔斯兰地区", DontInvestTextZh };
            if (Rows.Length != 3)
                errs.Add(tag + " S1 地区选项数=" + Rows.Length + "（期望 3）");
            for (int i = 0; i < Rows.Length && i < 3; i++)
            {
                if (!string.Equals(Rows[i].Label, expect[i], StringComparison.Ordinal))
                    errs.Add(tag + " S1 选项顺序错：Rows[" + i + "]='" + Rows[i].Label + "'，人类定稿是 '" + expect[i] + "'");
            }

            for (int i = 0; i < Rows.Length; i++)
            {
                var row = Rows[i];
                var eco = Regions214.EconomyVarFor(row.RegionKey);   
                
                
                var lab = Regions214.LabelZhFor(row.RegionKey);

                
                if (!string.Equals(row.Label, lab + "地区", StringComparison.Ordinal))
                    errs.Add(tag + " S2 文本错位：选项 '" + row.Label + "' 的 RegionKey=" + row.RegionKey
                             + "，但 Regions214 里该键的标签是 '" + lab + "'（应为 '" + lab + "地区'）");

                
                var expectEco = "BaseGame.Economy_" + row.RegionKey;
                if (!string.Equals(eco, expectEco, StringComparison.Ordinal))
                    errs.Add(tag + " S3 变量名不一致：Regions214 给出 '" + eco + "'，按键应为 '" + expectEco + "'");

                
                var instr = InstructionFor(row);
                if (instr.IndexOf(eco + " += 1;", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " S4 「" + row.Label + "」指令里没有 '" + eco + " += 1;'");
                if (instr.IndexOf("BaseGame.Public_Opinion += " + row.Opinion + ";", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " S4 「" + row.Label + "」指令里没有 'Public_Opinion += " + row.Opinion + ";'");
                if (instr.IndexOf("BaseGame.GovernmentBudget -= " + BudgetPerRegion + ";", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " S4 「" + row.Label + "」指令里没有 'GovernmentBudget -= " + BudgetPerRegion + ";'");
                
                for (int j = 0; j < Rows.Length; j++)
                {
                    if (j == i) continue;
                    var other = Regions214.EconomyVarFor(Rows[j].RegionKey);
                    if (instr.IndexOf(other, StringComparison.Ordinal) >= 0)
                        errs.Add(tag + " S4/陷阱1 「" + row.Label + "」的指令里出现了**别的地区**的变量 '" + other
                                 + "' ⇒ 疑似按索引对齐");
                }

                
                if (instr.IndexOf("Bludish_Opinion", StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " S5 人类裁定「不给 Bludish_Opinion」，但 「" + row.Label + "」的指令里有它");

                
                int lines = StatementVars(instr).Count;
                int want = FlagStatementsFor(row.RegionKey).Count + 2 + (EconomyVarWritable(eco) ? 1 : 0);
                if (lines != want)
                    errs.Add(tag + " S6 「" + row.Label + "」指令语句数=" + lines + "（期望 " + want
                             + " = 旗标 " + FlagStatementsFor(row.RegionKey).Count + " + 扣预算 + 民意"
                             + (EconomyVarWritable(eco) ? " + 地区经济" : "（地区经济行按 cfg [NewRegions] 开关省略）") + "）");

                
                
                
                
                
                
                
                
                
                
                var early = EarlyOutTriggers(instr);
                if (early.Count > 0)
                    errs.Add(tag + " S11a 「" + row.Label + "」指令含 ConvertExpression 的**早退触发串**："
                             + string.Join(", ", early.ToArray())
                             + " ⇒ 整串不会被换算（裸名不映射、`-=`/`+=` 不展开）⇒ Lua 解析失败、零生效");
                if (instr.IndexOf(DeferMarker, StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " S11c 「" + row.Label + "」指令含 `" + DeferMarker
                             + "` ⇒ 会走 ArticyLuaHelper::Run 的协程分支（延迟一帧，同帧回读必假）");
                var wantFlags = FlagStatementsFor(row.RegionKey);
                for (int k = 0; k < wantFlags.Count; k++)
                {
                    if (instr.IndexOf(wantFlags[k], StringComparison.Ordinal) < 0)
                        errs.Add(tag + " S11b 「" + row.Label + "」指令里**缺**旗标语句：'" + wantFlags[k]
                                 + "'（旗标行必须无条件写进指令，不许按登记状态裁）");
                    else if (!IsBareFlagStatement(wantFlags[k]))
                        errs.Add(tag + " S11b 「" + row.Label + "」旗标语句不是裸名形式：'" + wantFlags[k]
                                 + "'（全表形式会触发串级早退，第二轮已证死）");
                }
            }

            
            var dont = DontInvestInstruction;
            if (dont.Length == 0)
                errs.Add(tag + " S7 「不投资」指令不能为空（C2 互斥闸靠「非空」判定）");
            if (dont.IndexOf("GovernmentBudget", StringComparison.Ordinal) >= 0)
                errs.Add(tag + " S7 「不投资」不许含 GovernmentBudget（否则不再被认成否决型）");
            for (int k = 0; k < Regions214.Vars.Length; k++)
                if (dont.IndexOf(Regions214.Vars[k], StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " S7 「不投资」不许写地区经济（" + Regions214.Vars[k] + "）");
            var earlyDont = EarlyOutTriggers(dont);
            if (earlyDont.Count > 0)
                errs.Add(tag + " S11a 「不投资」指令含**早退触发串**："
                         + string.Join(", ", earlyDont.ToArray()) + " ⇒ 整串不会被换算");
            if (dont.IndexOf(DeferMarker, StringComparison.Ordinal) >= 0)
                errs.Add(tag + " S11c 「不投资」指令含 `" + DeferMarker + "` ⇒ 会走协程分支（延迟一帧）");
            
            var wantDont = FlagStatement(DecisionFlag(DontInvestKey));
            if (dont.IndexOf(wantDont, StringComparison.Ordinal) < 0)
                errs.Add(tag + " S11b 「不投资」指令里缺 '" + wantDont + "'（C2 互斥闸 + 裸名形式）");
            else if (!IsBareFlagStatement(wantDont))
                errs.Add(tag + " S11b 「不投资」旗标语句不是裸名形式：'" + wantDont + "'");

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            var policyErrs = PillarPolicies.SelfCheck();
            if (EmitsPolicyFlag)
            {
                for (int i = 0; i < Rows.Length; i++)
                {
                    var key = Rows[i].RegionKey;
                    var pv = PillarPolicies.VariableFor(key);
                    if (!string.Equals(pv, PolicyFlag(key), StringComparison.Ordinal))
                        errs.Add(tag + " S12 政策开关变量与选项指令里的 PolicyFlag 不同名：'"
                                 + pv + "' vs '" + PolicyFlag(key) + "'");
                }
            }
            
            errs.AddRange(policyErrs);

            
            
            
            int iG = Array.IndexOf(Regions214.RegionKeys, "GreaterHolsord");
            if (iG != 2)
                errs.Add(tag + " S8 前提变了：Regions214.RegionKeys 里 GreaterHolsord 的下标=" + iG
                         + "（本文件按「人类顺序 #1 = 大霍尔索德 = Regions214 下标 2」设计并测试）");
            var gVar = Regions214.EconomyVarFor("GreaterHolsord");
            if (Regions214.Vars.Length > 0 && string.Equals(Regions214.Vars[0], gVar, StringComparison.Ordinal))
                errs.Add(tag + " S8 前提变了：Regions214.Vars[0] 竟然就是大霍尔索德 ⇒ 索引对齐会「碰巧对」，"
                         + "本仓的陷阱 1 断言失去鉴别力，必须重写映射测试");

            
            
            
            if (TurnNoRuntime < 1) errs.Add(tag + " S9 TargetTurnNo=" + TurnNoRuntime + "（必须 ≥1）");
            if (StepNoRuntime < 1) errs.Add(tag + " S9 TargetStepNo=" + StepNoRuntime + "（必须 ≥1；0 号步在原版 738 条里 0 次）");

            
            var cis = Conditionals();
            if (cis.Count != 1)
                errs.Add(tag + " S10 条件指令条数=" + cis.Count + "（期望 1）");
            else
            {
                var ci = cis[0];
                if (ci.Instruction.IndexOf("\"" + DecisionName + "\"", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " S10 条件指令没有按名调用 EnableDecision(\"" + DecisionName + "\")");
                if (ci.CheckPerTurn || ci.CheckPerStep)
                    errs.Add(tag + " S10 精确匹配必须 CheckPerTurn=false 且 CheckPerStep=false");
                if (ci.CheckOnTurnNo != TargetTurnNo || ci.CheckOnStepNo != TargetStepNo)
                    errs.Add(tag + " S10 条件指令的 (turn,step) 与常量不一致");
            }

            return errs;
        }

        
        
        

        






        internal static bool CheckC2Scope()
        {
            string family = "";
            bool ok = false;
            try
            {
                string prefixes = "";
                try { prefixes = EconomyConfig.C2Prefixes == null ? "" : (EconomyConfig.C2Prefixes.Value ?? ""); }
                catch { prefixes = ""; }
                ok = C2Scope.Match(DecisionName, prefixes, out family);
                L("[OI][pillar][c2] 自动接管判据：name=" + DecisionName
                  + " in-scope=" + ok
                  + (ok ? " family=" + family : " prefixes='" + prefixes + "'")
                  + "（判定函数 = C2MultiSelect.cs:328 的 C2Scope.Match｜无需改 cfg）");
            }
            catch (Exception e)
            {
                L("[OI][pillar][c2] 判据计算异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
            return ok;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        internal const string BusOwner = "Oikonomia.Pillar.InvestmentProbe";
        private const int BusPrio = 1200;

        private static ManualLogSource _log;
        private static bool _probeInstalled;
        private static int _firstFireStep = -1;
        private static int _loggedEvents;
        private static Type _tEntityDataManager;
        private static MethodInfo _miStepName;
        private static object _cachedDecision;

        
        
        
        
        
        private static MethodInfo _miEnableDecision;
        private static bool _enabledByUs, _fireLogged, _lookupFailLogged, _enableFailLogged, _inspectLogged;
        private static int _ensureCalls;

        


        private const int StUnknown = -1;    
        private const int StNotFound = 0;    
        private const int StFoundOff = 1;    
        private const int StFoundOn = 2;     

        private static int _ownState = StUnknown;
        private static string _ownStateWhy = "(未探测)";

        
        
        
        
        
        
        private static int _rosterLogged;                 
        private static readonly ProbeCriteria.RepeatGuard _probeGuard = new ProbeCriteria.RepeatGuard();
        private static readonly ProbeCriteria.RepeatGuard _probeFailGuard = new ProbeCriteria.RepeatGuard();

        internal static void Init(ManualLogSource log) { _log = log; }

        private static void L(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void W(string s) { try { _log?.LogWarning(s); } catch { } }

        






        private static void EnsureFlagsRegistered()
        {
            bool allOk = _declaredFlags.Count > 0;
            if (allOk)
            {
                var want = EmittedFlagNames();
                for (int i = 0; i < want.Count && allOk; i++)
                    if (!IsDeclared(want[i])) allOk = false;
            }
            if (allOk) return;
            
            
            
            
            EnsureDeclaredOnly();
        }

        



        internal static void InstallProbe(Harmony harmony, Assembly asm, ManualLogSource log)
        {
            try
            {
                Init(log == null ? _log : log);
                if (!On)
                {
                    L("[OI][pillar] 区域投资镜像决策关闭（cfg [NewRegions] PillarInvestment=false）⇒ 不注入、不挂钩子");
                    return;
                }
                if (_probeInstalled) return;

                
                
                
                RegisterFlags();
                if (harmony == null)
                {
                    W("[OI][pillar] ✘ harmony=null ⇒ 探针不装（决策数据仍会注入，只是没有落点日志）");
                    return;
                }

                _tEntityDataManager = Reflect.FindType(asm, "EntityDataManager");
                var tGfm = Reflect.FindType(asm, "GameFlowManager");
                if (tGfm == null || _tEntityDataManager == null)
                {
                    W("[OI][pillar] ✘ 找不到 GameFlowManager / EntityDataManager ⇒ 探针不装");
                    return;
                }

                var mSetStep = tGfm.GetMethod("set_CurrentStepNo",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null, new[] { typeof(int) }, null);
                var mEval = tGfm.GetMethod("EvaluateCurrentStep",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null, Type.EmptyTypes, null);

                
                
                _miEnableDecision = null;
                try
                {
                    foreach (var m in tGfm.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                    {
                        if (m.Name != "EnableDecision") continue;
                        var ps = m.GetParameters();
                        if (ps.Length == 1 && ps[0].ParameterType == typeof(string)) { _miEnableDecision = m; break; }
                    }
                }
                catch { _miEnableDecision = null; }

                int hooked = 0;
                if (mSetStep != null) { PatchBus.SubscribePostfix(harmony, BusOwner, mSetStep, PatchScope.Any, BusPrio, Post_StepEnter); hooked++; }
                else W("[OI][pillar] ✘ GameFlowManager::set_CurrentStepNo(int) 未找到");
                if (mEval != null)
                {
                    
                    PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, mEval, PatchScope.Any, BusPrio, Pre_StepEvaluate);
                    
                    PatchBus.SubscribePostfix(harmony, BusOwner, mEval, PatchScope.Any, BusPrio, Post_StepEvaluated);
                    hooked += 2;
                }
                else W("[OI][pillar] ✘ GameFlowManager::EvaluateCurrentStep() 未找到");
                if (_miEnableDecision == null)
                    W("[OI][pillar] ✘ GameFlowManager::EnableDecision(string) 未找到 ⇒ C# 兜底不可用，只能靠条件指令（装载后不会补武装）");

                _probeInstalled = hooked > 0;

                
                L("[OI][pillar] 安装：决策=" + DecisionName + " ｜ AssignedToken=" + AssignedToken
                  + " ｜ 触发=EnableDecision 于 turn=" + TargetTurnNo + " step=" + TargetStepNo
                  + "（1 基；旧格式步名 Sordland_Turn_" + TargetTurnNo + "_Step_" + TargetStepNo + "）"
                  + " ｜ 探针钩子=" + hooked + "/3（set_CurrentStepNo postfix / EvaluateCurrentStep prefix+postfix）");
                L("[OI][pillar] 武装通道=两条：①条件指令 CI（只在 EndStep 推进步时求值）"
                  + " ②C# 兜底 EnsureEnabled（挂在 EvaluateCurrentStep **Prefix**，装载/读档后也会补一次；"
                  + "两条都幂等，靠 EnableDecision 自己的 Contains 闸）"
                  + " ｜ EnableDecision 可反射=" + (_miEnableDecision != null));
                
                L("[OI][pillar][判据] 『已在』= 游戏自己的名字表里有没有它"
                  + "（GameFlowManager.enabledNotDoneStoryFragmentsNames / enabledStoryFragmentsNames / "
                  + "doneStoryFragmentsNames / disabledStoryFragmentsNames，4.0.0 interop 实测均为 public List<string>）"
                  + " ｜**不再**用决策的 StoryFragmentCondition 判武装（4.0.0 真机：调完 EnableDecision 它仍是 ''，"
                  + "而同一次运行里卡片确实出现了 ⇒ 拿它判必然误报 False）"
                  + " ｜四态=是/否/已完成/读不到：只有『否』才打 ✘，『读不到』不许当失败；同状态重复只打一次");
                L(ProbeHint());
                LogMapping();
                LogInstructionAudit();      
                CheckC2Scope();

                if (EconomyConfig.NewRegionsEnabledOn)
                    L("[OI][pillar] 前置：三地区经济系统已开（cfg [NewRegions] Enabled=true）⇒ Economy_<新地区> 已登记，末行 += 1 有效");
                else
                    W("[OI][pillar] ⚠ 前置未满足：cfg [NewRegions] Enabled=false ⇒ BaseGame.Economy_<新地区> 未登记。"
                      + "★ 2026-11-29 更正（旧文案写的是「静默无效、前面几行仍生效」，那是错的）："
                      + "这一行现在**不会**被写进指令；若硬写，未登记的名字会让 Lua **整串中止**，连扣预算都不生效。"
                      + "要完整镜像，两个开关都要开。");
            }
            catch (Exception e)
            {
                W("[OI][pillar] 探针安装异常（已吞，不影响决策注入）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        



        internal static string ProbeHint()
        {
            return "[OI][pillar][判据] 读法（『已在』= 游戏名字表里的四态，不是 bool）："
                 + "①已在=是 ⇒ 本步之前就武装好了（两条通道之一成功）⇒ 卡片该出现；"
                 + "②已在=已完成 ⇒ 玩家做过这条决策 ⇒ 它从待办名单里消失是**正常**的，不是失败；"
                 + "③已在=否 ⇒ 判据可用且游戏说『没启用』⇒ **这才是真失败**（会另打一行 ✘ 说明是 CI 还是 C# 兜底的问题）；"
                 + "④已在=读不到 ⇒ 判据本身不可用（名字表读不到/全空）⇒ **不算失败**，看同一行末尾括号里的原因"
                 + "，并看 [OI][pillar][判据] 名单口径自证那一行的四个数字（全 0 = 判据没就绪）。"
                 + "期望 step=" + TargetStepNo + "（1 基）／期望 turn=" + TargetTurnNo;
        }

        private static void LogMapping()
        {
            try
            {
                var sb = new StringBuilder("[OI][pillar] 选项→变量→民意 三元组（★按名字映射，非按下标）");
                for (int i = 0; i < Rows.Length; i++)
                {
                    sb.Append("｜#").Append(i + 1).Append(" ").Append(Rows[i].Label)
                      .Append(" → ").Append(Regions214.EconomyVarFor(Rows[i].RegionKey))
                      .Append(" 民意+").Append(Rows[i].Opinion);
                }
                sb.Append("｜#4 ").Append(DontInvestText).Append(" → 无副作用");
                sb.Append("｜预算 每项-").Append(BudgetPerRegion).Append("｜无 Bludish_Opinion");
                L(sb.ToString());
            }
            catch (Exception e) { W("[OI][pillar] LogMapping 异常：" + e.Message); }
        }

        private static void LogOnce()
        {
            
            if (_loggedEvents > 0) return;
            _loggedEvents = 1;
            L("[OI][pillar] 内容已产出：1 条决策（4 选项）＋ 1 条条件指令（turn=" + TargetTurnNo
              + " step=" + TargetStepNo + "）");
            LogMapping();
        }

        













        private static void LogInstructionAudit()
        {
            try
            {
                for (int i = 0; i < Rows.Length; i++)
                    AuditOne(i + 1, Rows[i].Label, InstructionFor(Rows[i]), FlagStatementsFor(Rows[i].RegionKey));
                AuditOne(Rows.Length + 1, DontInvestText, DontInvestInstruction,
                         FlagStatementsFor(DontInvestKey));
                LogPolicyAudit();
            }
            catch (Exception e) { W("[OI][pillar][audit] 异常：" + e.GetType().Name + " — " + e.Message); }
        }

        private static void AuditOne(int no, string label, string instruction, List<string> wantFlags)
        {
            var targets = StatementTargets(instruction);
            int full = 0;
            var names = new List<string>(targets.Count);
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i].FullTable) full++;
                names.Add(targets[i].Name);
            }
            var early = EarlyOutTriggers(instruction);
            bool defer = instruction.IndexOf(DeferMarker, StringComparison.Ordinal) >= 0;
            int flagsOk = 0;
            for (int i = 0; i < wantFlags.Count; i++)
                if (instruction.IndexOf(wantFlags[i], StringComparison.Ordinal) >= 0
                    && IsBareFlagStatement(wantFlags[i])) flagsOk++;
            var need = NeededVars(instruction);
            L("[OI][pillar][audit] #" + no + " " + label + " 语句=" + targets.Count
              + " 裸名=" + (targets.Count - full) + " 全表=" + full
              + " 目标=[" + string.Join(", ", names.ToArray()) + "]"
              + " 旗标=" + flagsOk + "/" + wantFlags.Count + "（必须全是裸名形式）"
              + " 待声明=" + need.Count + " 个"
              + " 早退触发=" + (early.Count == 0 ? "无 ✓" : string.Join(", ", early.ToArray()) + " ✘")
              + " 协程标记=" + (defer ? DeferMarker + " ✘" : "无 ✓"));
        }

        











        private static void LogPolicyAudit()
        {
            bool inj = PillarPolicies.Injectable;
            var regIssues = PillarPolicies.RegistrationIssues();
            for (int i = 0; i < Rows.Length; i++)
            {
                var key = Rows[i].RegionKey;
                string id;
                try { id = PillarPolicies.IdFor(PillarPolicies.NameFor(key)); }
                catch (Exception e) { id = "✘" + e.GetType().Name; }
                bool sameName = string.Equals(PillarPolicies.VariableFor(key), PolicyFlag(key), StringComparison.Ordinal);
                bool regOk = true;
                for (int k = 0; k < regIssues.Count; k++)
                    if (regIssues[k].IndexOf(key, StringComparison.Ordinal) >= 0
                        || regIssues[k].IndexOf(PillarPolicies.TitleFor(key), StringComparison.Ordinal) >= 0)
                    { regOk = false; break; }
                
                bool inInstr = InstructionFor(Rows[i]).IndexOf(
                    FlagStatement(PillarPolicies.VariableFor(key)), StringComparison.Ordinal) >= 0;
                
                bool declared, known = ArticyVars.TryIsDeclared(PillarPolicies.VariableFor(key), out declared);
                L("[OI][pillar][policy][audit] #" + (i + 1) + " " + PillarPolicies.TitleFor(key)
                  + " Id=" + id
                  + " 名=" + PillarPolicies.NameFor(key)
                  + " 开关变量=" + PillarPolicies.VariableFor(key)
                  + " 与指令同名=" + (sameName ? "✓" : "✘")
                  + " 指令含该行=" + ((regOk && inInstr) ? "✓" : "✘（配置/策略问题 ⇒ 点卡后条目不会亮）")
                  + " 此刻登记=" + (known ? (declared ? "✓" : "✘") : "(未知)")
                  + "〔只作观测：点卡前会由 EnsureDeclaredForRun 补〕"
                  + " 注入=" + (inj ? "是" : "否（策略/EmitFlags/自证未过）"));
            }
        }

        

        private static void Post_StepEnter(PatchContext ctx) { Observe(ctx, "enter"); }

        private static void Post_StepEvaluated(PatchContext ctx) { Observe(ctx, "evaluated"); }

        

























        private static void Pre_StepEvaluate(PatchContext ctx) { EnsureEnabled(ctx, "prefix"); }

        








        private static void EnsureEnabled(PatchContext ctx, string phase)
        {
            try
            {
                if (!On) return;
                object flow = ctx == null ? null : ctx.Instance;
                if (!Reflect.Usable(flow)) return;
                _ensureCalls++;

                
                
                int turn = Reflect.ToInt(Reflect.Prop(flow, "CurrentTurnNo"));
                if (turn != TargetTurnNo) return;
                int step = Reflect.ToInt(Reflect.Prop(flow, "CurrentStepNo"));
                if (step != TargetStepNo) return;

                
                
                
                
                EnsureFlagsRegistered();

                InspectOwnTables();

                int st = ReadOwnDecisionState(true);
                if (st == StFoundOn) return;                        
                if (st == StUnknown)
                {
                    if (!_lookupFailLogged)
                    {
                        _lookupFailLogged = true;
                        
                        
                        W("[OI][pillar][enable] ⚠ 读不到我们那条决策的**表内状态** —— 这是**仪器问题**（反射失败），"
                          + "不是「决策没进表」：" + _ownStateWhy + "（武装判据另有其道，见 [OI][pillar][判据] 行）");
                    }
                    return;
                }
                if (st == StNotFound)
                {
                    if (!_lookupFailLogged)
                    {
                        _lookupFailLogged = true;
                        W("[OI][pillar][enable] ✘ 表读到了但按名找不到 —— 决策**真的没进表**：" + _ownStateWhy);
                    }
                    return;
                }
                
                if (_miEnableDecision == null)
                {
                    if (!_enableFailLogged)
                    {
                        _enableFailLogged = true;
                        W("[OI][pillar][enable] ✘ GameFlowManager::EnableDecision(string) 反射不到 ⇒ C# 兜底不可用（只能等 CI，装载后不会补）");
                    }
                    return;
                }
                if (OwnDecisionDone()) return;                      

                
                
                string whyBefore;
                ProbeCriteria.ArmVerdict before = ReadArmProbe(flow, out whyBefore);

                try { _miEnableDecision.Invoke(flow, new object[] { DecisionName }); }
                catch (Exception e)
                {
                    if (!_enableFailLogged)
                    {
                        _enableFailLogged = true;
                        W("[OI][pillar][enable] ✘ EnableDecision 调用异常：" + e.GetType().Name + " — " + e.Message);
                    }
                    return;
                }

                string whyAfter;
                ProbeCriteria.ArmVerdict after = ReadArmProbe(flow, out whyAfter);
                if (ProbeCriteria.IsNormal(after))
                {
                    bool ours = (before != ProbeCriteria.ArmVerdict.Armed);
                    _enabledByUs = ours;
                    if (!_fireLogged)
                    {
                        _fireLogged = true;
                        _firstFireStep = step;
                        L("[OI][pillar][fire] ★ 我们的决策已武装 via="
                          + (ours ? "csharp(本文件第 2 条通道)" : "ci(条件指令先武装的，C# 兜底这一调是幂等空转)")
                          + " —— 落点 turn=" + turn + " step=" + step
                          + "（" + StepNameOf(flow, turn, step) + "），"
                          + (step == TargetStepNo ? "正好是原版决策那一步 ⇒ 预期并排" : "不是原版决策那一步（期望 " + TargetStepNo + "）⇒ 会错屏")
                          + "；判据=" + whyAfter);
                        L("[OI][pillar][fire] 面板当前展示的 step = " + step
                          + "（面板按 step 重建）；玩家点霍尔索德 token 时 CreateStoryFragmentButtons(0x0081A820) 会重新遍历本 step 的 Fragments ⇒ 我们的卡在里面");
                        CheckC2Scope();
                    }
                }
                else if (ProbeCriteria.IsFailure(after))
                {
                    if (!_enableFailLogged)
                    {
                        _enableFailLogged = true;
                        W("[OI][pillar][enable] ✘ 调了 EnableDecision，但游戏自己的名字表里仍然没有它（" + whyAfter + "）"
                          + " ⇒ **这一次调用确实没生效**：另一条通道（条件指令）也没留下痕迹"
                          + "（enabledNotDone / enabled / done / disabled 四张名单都没有它）"
                          + "｜★若游戏里**确实出现了**这张卡 ⇒ 说明本判据在该版本上不成立（不是功能坏了），请把这一行发回；"
                          + "判据口径见 [OI][pillar][判据] 名单口径自证行");
                    }
                }
                else
                {
                    
                    if (!_enableFailLogged)
                    {
                        _enableFailLogged = true;
                        L("[OI][pillar][enable] EnableDecision 已调用；但此刻**没有可用的判据**（" + whyAfter + "）"
                          + " ⇒ 当场不作判定（既不算成功也不算失败）。以随后的『已在=…』行与游戏里是否出卡为准");
                    }
                }
            }
            catch (Exception e)
            {
                if (_ensureCalls < 3) W("[OI][pillar][enable] 异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        



        private static void Observe(PatchContext ctx, string phase)
        {
            try
            {
                object flow = ctx.Instance;
                if (!Reflect.Usable(flow)) return;

                
                
                InspectOwnTables();

                int turn = Reflect.ToInt(Reflect.Prop(flow, "CurrentTurnNo"));
                if (turn != TargetTurnNo) return;                      
                int step = Reflect.ToInt(Reflect.Prop(flow, "CurrentStepNo"));

                
                
                
                if (string.Equals(phase, "evaluated", StringComparison.Ordinal))
                    EnsureEnabled(ctx, "postfix");

                
                
                string armWhy;
                ProbeCriteria.ArmVerdict arm = ReadArmProbe(flow, out armWhy);
                int st = ReadOwnDecisionState(true);
                string stepName = StepNameOf(flow, turn, step);

                
                
                
                
                int loadId = 0;
                try { loadId = CampaignGate.LoadId; } catch { loadId = 0; }
                string probeKey = phase + "|" + turn + "|" + step + "|" + arm + "|L" + loadId;
                int folded;
                if (_probeGuard.Should(probeKey, out folded))
                {
                    L(ProbeCriteria.ProbeLine(phase, turn, step, stepName,
                        arm, armWhy, "表=" + StateText(st) + "｜" + _ownStateWhy,
                        TargetStepNo, _firstFireStep, folded));
                }

                
                if (ProbeCriteria.IsFailure(arm)
                    && string.Equals(phase, "evaluated", StringComparison.Ordinal)
                    && step == TargetStepNo)
                {
                    int folded2;
                    if (_probeFailGuard.Should("warn|" + turn + "|" + step + "|" + armWhy, out folded2))
                        W("[OI][pillar][probe] ✘ turn=" + turn + " step=" + step
                          + " 处理完 fragments 后，游戏的名字表说它**没启用**（" + armWhy + "）"
                          + " ⇒ 两条通道都没成功（CI 未求值 ∧ C# 兜底未生效）⇒ 看同轮的 [OI][pillar][enable] 行"
                          + "｜★若游戏里**确实出现了**这张卡 ⇒ 本判据在该版本上不成立（不是功能坏了），把这行发回"
                          + ProbeCriteria.FoldedSuffix(folded2));
                }

                if (arm == ProbeCriteria.ArmVerdict.Armed && !_fireLogged)
                {
                    _fireLogged = true;
                    _firstFireStep = step;
                    L("[OI][pillar][fire] ★ 我们的决策已武装 via=" + (_enabledByUs ? "csharp(C# 兜底)" : "ci(条件指令)")
                      + " —— 落点 turn=" + turn + " step=" + step + "（" + stepName + "），"
                      + (step == TargetStepNo ? "正好是原版决策那一步 ⇒ 预期并排" : "不是原版决策那一步（期望 " + TargetStepNo + "）⇒ 会 sequential 或错屏")
                      + "；判据=" + armWhy);
                    L("[OI][pillar][fire] 面板当前展示的 step = " + step
                      + "（面板按 step 重建）；下一步是玩家点霍尔索德 token 时重建列表（CreateStoryFragmentButtons 0x0081A820）");
                    CheckC2Scope();
                }
            }
            catch (Exception e)
            {
                if (_loggedEvents < 3) { _loggedEvents++; W("[OI][pillar][probe] 观测异常（已吞）：" + e.GetType().Name + " — " + e.Message); }
            }
        }

        

        private static string StateText(int st)
        {
            if (st == StUnknown) return "读不到";
            if (st == StNotFound) return "表里没有";
            if (st == StFoundOff) return "在表里（StoryFragmentCondition 为空；★ 4.0.0 上不代表未武装）";
            return "StoryFragmentCondition 非空";
        }

        

















        private static ProbeCriteria.ArmVerdict ReadArmProbe(object flow, out string why)
        {
            why = "";
            try
            {
                if (!Reflect.Usable(flow))
                {
                    why = "GameFlowManager 实例不可用";
                    return ProbeCriteria.ArmVerdict.Unreadable;
                }

                object nd = Reflect.Prop(flow, "enabledNotDoneStoryFragmentsNames");
                object en = Reflect.Prop(flow, "enabledStoryFragmentsNames");
                object dn = Reflect.Prop(flow, "doneStoryFragmentsNames");
                object ds = Reflect.Prop(flow, "disabledStoryFragmentsNames");
                object al = Reflect.Prop(flow, "allStoryFragmentsNames");

                int ndN = Reflect.ListCount(nd);
                int enN = Reflect.ListCount(en);
                int dnN = Reflect.ListCount(dn);
                int dsN = Reflect.ListCount(ds);
                int alN = Reflect.ListCount(al);

                
                
                if (_rosterLogged == 0 && (ndN >= 0 || enN >= 0))
                {
                    _rosterLogged = 1;
                    L("[OI][pillar][判据] " + ProbeCriteria.RosterLine(alN, enN, dsN, dnN, ndN));
                }

                if (ndN < 0 || enN < 0)
                {
                    why = ProbeCriteria.WhyNoCount;
                    return ProbeCriteria.ArmVerdict.Unreadable;
                }

                bool inNd = ContainsName(nd, DecisionName);
                bool inEn = ContainsName(en, DecisionName);
                bool inDn = ContainsName(dn, DecisionName);
                bool inDs = ContainsName(ds, DecisionName);

                bool readable = ProbeCriteria.ListsReadable(ndN, enN, dnN, dsN);
                if (!readable) why = ProbeCriteria.WhyEmptyAll;
                else if (inDs) why = "游戏把它列进了 disabledStoryFragmentsNames（被显式禁用）";
                else if (inNd) why = "在 enabledNotDoneStoryFragmentsNames 里（启用且未完成）";
                else if (inEn || inDn) why = "在 enabled/done 名单里但不在待办名单里（做过或已启用过）";
                else why = "四张名字表都没有它（enabledNotDone=" + ndN + " enabled=" + enN
                          + " done=" + dnN + " disabled=" + dsN + "）";

                return ProbeCriteria.Verdict(readable, inNd, inEn, inDn, inDs);
            }
            catch (Exception e)
            {
                why = ProbeCriteria.WhyThrew + " " + e.GetType().Name + " — " + e.Message;
                return ProbeCriteria.ArmVerdict.Unreadable;
            }
        }

        
        private static bool ContainsName(object list, string name)
        {
            int n = Reflect.ListCount(list);
            if (n <= 0) return false;
            for (int i = 0; i < n; i++)
            {
                object x = ListItem(list, i);
                string s = Reflect.Str(x);
                if (!string.IsNullOrEmpty(s) && string.Equals(s, name, StringComparison.Ordinal)) return true;
            }
            return false;
        }

        















        private static int ReadOwnDecisionState(bool refresh)
        {
            if (!refresh && _ownState != StUnknown) return _ownState;
            try
            {
                if (_tEntityDataManager == null)
                {
                    _ownState = StUnknown;
                    _ownStateWhy = "EntityDataManager 类型没取到（Reflect.FindType 失败）";
                    return _ownState;
                }

                object d = _cachedDecision;
                if (d == null || !Reflect.Usable(d))
                {
                    object list = Reflect.Static(_tEntityDataManager, "DecisionsData");
                    if (list == null)
                    {
                        _ownState = StUnknown;
                        _ownStateWhy = "EntityDataManager.DecisionsData 反射返回 null";
                        return _ownState;
                    }
                    int n = Reflect.ListCount(list);
                    if (n < 0)
                    {
                        _ownState = StUnknown;
                        _ownStateWhy = "Reflect.ListCount(DecisionsData) 失败";
                        return _ownState;
                    }
                    if (n == 0)
                    {
                        
                        
                        _ownState = StUnknown;
                        _ownStateWhy = "DecisionsData 当前是 0 条（实体还没解析完？）";
                        return _ownState;
                    }
                    d = FindByName(list, DecisionName);
                    if (d == null)
                    {
                        _ownState = StNotFound;
                        _ownStateWhy = "DecisionsData 有 " + n + " 条，但没有一条 NameInDatabase == '" + DecisionName + "'";
                        return _ownState;
                    }
                    _cachedDecision = d;
                }

                string cond = Reflect.Str(Reflect.Prop(d, "StoryFragmentCondition"));
                _ownState = string.IsNullOrEmpty(cond) ? StFoundOff : StFoundOn;
                _ownStateWhy = "StoryFragmentCondition=" + (cond == null ? "(null)" : "'" + cond + "'");
                return _ownState;
            }
            catch (Exception e)
            {
                _ownState = StUnknown;
                _ownStateWhy = "反射异常 " + e.GetType().Name + " — " + e.Message;
                return _ownState;
            }
        }

        
        private static bool OwnDecisionDone()
        {
            try
            {
                object d = _cachedDecision;
                if (d == null || !Reflect.Usable(d)) return false;
                if (Reflect.ToBool(Reflect.Prop(d, "IsDone"))) return true;
                var sfp = Reflect.Prop(d, "StoryFragmentProperties");
                return sfp != null && Reflect.ToBool(Reflect.Prop(sfp, "IsDone"));
            }
            catch { return false; }
        }

        
        private static object ListItem(object list, int i)
        {
            if (list == null) return null;
            try
            {
                var ip = list.GetType().GetProperty("Item");
                if (ip == null) return null;
                return ip.GetValue(list, new object[] { i });
            }
            catch { return null; }
        }

        private static object FindByName(object list, string name)
        {
            try
            {
                int n = Reflect.ListCount(list);
                if (n <= 0) return null;
                for (int i = 0; i < n; i++)
                {
                    var x = ListItem(list, i);
                    if (x == null) continue;
                    if (string.Equals(Reflect.Str(Reflect.Prop(x, "NameInDatabase")), name, StringComparison.Ordinal)) return x;
                }
            }
            catch { }
            return null;
        }

        
        private static int CountByName(object list, string name)
        {
            if (list == null) return -1;
            try
            {
                int n = Reflect.ListCount(list);
                if (n < 0) return -1;
                int hit = 0;
                for (int i = 0; i < n; i++)
                {
                    var x = ListItem(list, i);
                    if (x == null) continue;
                    if (string.Equals(Reflect.Str(Reflect.Prop(x, "NameInDatabase")), name, StringComparison.Ordinal)) hit++;
                }
                return hit;
            }
            catch { return -2; }
        }

        





        private static void InspectOwnTables()
        {
            if (_inspectLogged) return;
            _inspectLogged = true;
            try
            {
                if (_tEntityDataManager == null) { W("[OI][pillar][probe][Q1] ⚠ EntityDataManager 类型没取到 ⇒ 无法直扫（仪器问题，不是数据问题）"); return; }

                object decF = Reflect.Static(_tEntityDataManager, "DecisionsData");
                object decA = Reflect.Static(_tEntityDataManager, "AllDecisionsData");
                object ciF = Reflect.Static(_tEntityDataManager, "ConditionalInstructionData");
                object ciA = Reflect.Static(_tEntityDataManager, "AllConditionalInstructionData");

                string decFs = CountByName(decF, DecisionName).ToString();
                string decAs = decA == null ? "tableNull" : CountByName(decA, DecisionName).ToString();
                string ciFs = CountByName(ciF, ConditionalName).ToString();
                string ciAs = ciA == null ? "tableNull" : CountByName(ciA, ConditionalName).ToString();

                L("[OI][pillar][probe][Q1] 按名直扫（访问器 = OurDecrees.ScanTable 同款：List.Item 索引器 + NameInDatabase）"
                  + " ｜ decision[" + DecisionName + "]: DecisionsData=" + decFs + " AllDecisionsData=" + decAs
                  + " ｜ conditional[" + ConditionalName + "]: ConditionalInstructionData=" + ciFs + " AllConditionalInstructionData=" + ciAs
                  + " ｜ 判据：filtered ≥ 1 即「确实在游戏读的那张表里」；-1=表读不到，-2=扫描异常（两者都**不是** 0）");
            }
            catch (Exception e)
            {
                W("[OI][pillar][probe][Q1] 直扫异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        
        private static string StepNameOf(object flow, int turn, int step)
        {
            try
            {
                if (_miStepName == null)
                {
                    _miStepName = flow.GetType().GetMethod("GetStepNameInDatabase",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                }
                if (_miStepName != null)
                {
                    var ps = _miStepName.GetParameters();
                    if (ps.Length == 2 && ps[0].ParameterType == typeof(int) && ps[1].ParameterType == typeof(int))
                    {
                        var r = _miStepName.Invoke(flow, new object[] { turn, step });
                        var s = r as string;
                        if (!string.IsNullOrEmpty(s)) return s;
                    }
                }
            }
            catch { }
            return "Sordland_Turn_" + turn + "_Step_" + step + "(合成)";
        }
    }
}
