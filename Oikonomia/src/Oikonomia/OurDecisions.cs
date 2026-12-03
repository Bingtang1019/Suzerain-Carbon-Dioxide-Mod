using System;
using System.Collections.Generic;
using Suzerain.Shared;

namespace Oikonomia
{
    













































    internal static class OurDecisions
    {
        
        
        internal const string DecisionMarker = "OI_Decision_";
        internal const string ConditionalMarker = "OI_Conditional_";

        
        internal const string DecisionsRoot = "DecisionsDataJson";
        internal const string ConditionalRoot = "ConditionalInstructionDataJson";

        
        internal const string AssignedToken = "Sordland_City_Holsord";

        







        internal const string ConditionTurnGate = "BaseGameSetup.CurrentTurn >= 2";

        private static readonly DecisionBuildOptions BuildOptions = new DecisionBuildOptions
        {
            
            
            StoryPack = StoryPackPolicy.MainPack,
            DefaultDecisionPath = "Sordland/Decisions",
            DefaultConditionalPath = "Sordland/Conditional Instructions/Check Per Turn"
        };

        
        
        

        
        internal static List<DecisionSpec> Decisions()
        {
            var list = new List<DecisionSpec>();

            list.Add(new DecisionSpec
            {
                
                NameInDatabase = DecisionMarker + "ForeignAssetCustody",
                Path = "Sordland/Decisions",
                Title = "外国资产的临时管理",
                Description =
                    "临时管理令生效后，被冻结的外国产业需要有人代管。财政部与外交部分别递交了两份名单，"
                    + "口径完全不同：一份按行业评级，一份按资产规模。总统必须今天就决定用哪一份，"
                    + "否则第一批托管会在本周内停摆。",
                HubTitle = "外国资产的临时管理",
                HubDescription =
                    "临时管理令生效后，被冻结的外国产业需要有人代管；两份名单口径不同，必须择一。",
                
                StoryFragmentCondition = "",
                AssignedToken = AssignedToken,
                
                OnStoryFragmentBeginInstruction = "",
                OnStoryFragmentEndInstruction = "",
                Options = new List<DecisionOptionSpec>
                {
                    new DecisionOptionSpec
                    {
                        Text = "采用财政部的行业评级名单",
                        Condition = "",
                        
                        Instruction = ""
                    },
                    new DecisionOptionSpec
                    {
                        Text = "采用外交部的资产规模名单",
                        Condition = "",
                        Instruction = ""
                    }
                }
            });

            
            
            list.AddRange(PillarInvestment.Decisions());

            return list;
        }

        
        internal static List<ConditionalInstructionSpec> Conditionals()
        {
            var list = new List<ConditionalInstructionSpec>();

            list.Add(new ConditionalInstructionSpec
            {
                NameInDatabase = ConditionalMarker + "ForeignAssetCustody",
                Path = "Sordland/Conditional Instructions/Check Per Turn",
                
                Priority = 0,
                
                
                
                CheckPerTurn = true,
                CheckPerStep = false,
                
                CheckPerStoryFragment = false,
                CheckOnTurnNo = -1,
                CheckOnStepNo = -1,
                
                IsOneTime = false,
                Condition = ConditionTurnGate,
                
                Instruction = "EnableDecision(\"" + DecisionMarker + "ForeignAssetCustody\");"
            });

            
            list.AddRange(Regions214.BuildTierConditionals());

            
            list.AddRange(PillarInvestment.Conditionals());

            return list;
        }

        
        
        

        
        internal static int DecisionCount { get { return Decisions().Count; } }
        internal static int ConditionalCount { get { return Conditionals().Count; } }

        
        internal static List<string> InjectedNames()
        {
            var names = new List<string>();
            foreach (var d in Decisions()) names.Add(d.NameInDatabase);
            foreach (var c in Conditionals()) names.Add(c.NameInDatabase);
            return names;
        }

        




        internal static List<string> Validate(ICollection<string> knownDecisionNames,
                                             ICollection<string> knownConditionalNames,
                                             ICollection<string> knownTokens)
        {
            var errs = new List<string>();

            foreach (var d in Decisions())
            {
                
                errs.AddRange(DecisionContract.CheckName(d.NameInDatabase, ExpectedPrefixFor(d.NameInDatabase),
                                                         knownDecisionNames, "decision"));
                
                errs.AddRange(DecisionContract.CheckDecisionFields(
                    d.NameInDatabase, d.Title, d.Description, d.HubTitle, d.HubDescription,
                    d.AssignedToken, d.Options == null ? 0 : d.Options.Count));

                
                if (knownTokens != null && !string.IsNullOrEmpty(d.AssignedToken) && !knownTokens.Contains(d.AssignedToken))
                {
                    errs.Add("decision[" + d.NameInDatabase + "]: AssignedToken '" + d.AssignedToken
                             + "' 不在 MapTokensDataJson 里 ⇒ TokenManager::IsTokenEnabled 会挡掉 ⇒ 不弹。");
                }

                
                var id = string.IsNullOrWhiteSpace(d.Id)
                    ? EntityIds.For("decision", d.NameInDatabase, 0) : d.Id;
                if (!DecisionContract.IsValidId(id))
                    errs.Add("decision[" + d.NameInDatabase + "]: ID1 违规 Id='" + id + "'");
                if (DecisionContract.ContainsModMarker(id))
                    errs.Add("decision[" + d.NameInDatabase + "]: ID2 违规 Id 含 MOD 标记");
                if (!DecisionContract.HasObservedPrefix(id, false))
                    errs.Add("decision[" + d.NameInDatabase + "]: ID3 违规 高 8 位 '" + id.Substring(0, Math.Min(10, id.Length))
                             + "' 不在决策表实测白名单内");

                
                
                if (d.Options != null)
                {
                    for (int i = 0; i < d.Options.Count; i++)
                    {
                        var o = d.Options[i];
                        if (o == null) { errs.Add("decision[" + d.NameInDatabase + "]: Options[" + i + "] 为 null"); continue; }
                        if (string.IsNullOrEmpty(o.Text))
                            errs.Add("decision[" + d.NameInDatabase + "]: Options[" + i + "].Text 为空 —— "
                                     + "DecisionPanel.Setup 对空 Text 直接 continue（静默丢失选项）");
                    }
                }
            }

            foreach (var c in Conditionals())
            {
                errs.AddRange(DecisionContract.CheckName(c.NameInDatabase, ConditionalMarker,
                                                         knownConditionalNames, "conditional"));

                
                var report = DecisionContract.CheckConditionalFlags(
                    c.NameInDatabase, c.CheckPerTurn, c.CheckPerStep, c.CheckPerStoryFragment,
                    c.CheckOnTurnNo, c.CheckOnStepNo);
                errs.AddRange(report.Errors);

                
                var id = string.IsNullOrWhiteSpace(c.EntityId)
                    ? EntityIds.For("conditional", c.NameInDatabase, 0) : c.EntityId;
                if (!DecisionContract.IsValidId(id))
                    errs.Add("conditional[" + c.NameInDatabase + "]: ID1 违规 Id='" + id + "'");
                if (DecisionContract.ContainsModMarker(id))
                    errs.Add("conditional[" + c.NameInDatabase + "]: ID2 违规 Id 含 MOD 标记");
                if (!DecisionContract.HasObservedPrefix(id, true))
                    errs.Add("conditional[" + c.NameInDatabase + "]: ID3 违规 高 8 位 '" + id.Substring(0, Math.Min(10, id.Length))
                             + "' 不在条件指令表实测白名单内");

                
                
                
                
                
                
                
                
                
                
                if (c.Instruction != null
                    && c.Instruction.IndexOf("EnableDecision(", StringComparison.Ordinal) >= 0)
                {
                    
                    
                    bool hit = false;
                    foreach (var dn in Decisions())
                    {
                        if (!string.IsNullOrEmpty(dn.NameInDatabase)
                            && c.Instruction.IndexOf("\"" + dn.NameInDatabase + "\"", StringComparison.Ordinal) >= 0)
                        { hit = true; break; }
                    }
                    if (!hit)
                        errs.Add("conditional[" + c.NameInDatabase + "]: Instruction 调用了 EnableDecision，"
                                 + "但目标不是本文件产出的任何决策名（" + string.Join("/", Decisions().ConvertAll(
                                     x => x.NameInDatabase).ToArray()) + "）；"
                                 + "EnableDecision 找不到目标时会**静默 return**（IL 0x931B82 `je` 退出）⇒ 决策不出现");
                }
            }

            
            
            errs.AddRange(PillarInvestment.SelfCheck());

            return errs;
        }

        










        internal static string ExpectedPrefixFor(string nameInDatabase)
        {
            if (PillarInvestment.OwnsDecisionName(nameInDatabase)) return PillarInvestment.C2RequiredPrefix;
            return DecisionMarker;
        }

        
        
        

        
        internal static string BuildDecisionItems()
        {
            return DecisionModel.BuildDecisionItems(Decisions(), BuildOptions);
        }

        
        internal static string BuildConditionalItems()
        {
            return DecisionModel.BuildConditionalItems(Conditionals(), BuildOptions);
        }

        



        internal static List<IdRegistry.Entry> RegistryEntries()
        {
            var list = new List<IdRegistry.Entry>();
            foreach (var d in Decisions())
            {
                var id = string.IsNullOrWhiteSpace(d.Id) ? EntityIds.For("decision", d.NameInDatabase, 0) : d.Id;
                list.Add(new IdRegistry.Entry(id, "OI", "decision", d.NameInDatabase, "v3"));
            }
            foreach (var c in Conditionals())
            {
                var id = string.IsNullOrWhiteSpace(c.EntityId)
                    ? EntityIds.For("conditional", c.NameInDatabase, 0) : c.EntityId;
                list.Add(new IdRegistry.Entry(id, "OI", "conditional", c.NameInDatabase, "v3"));
            }
            return IdRegistry.Sorted(list);
        }
    }
}
