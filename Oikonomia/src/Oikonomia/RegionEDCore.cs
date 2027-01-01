




























































































using System;
using System.Collections.Generic;
using System.Text;
using Suzerain.Shared;

namespace Oikonomia
{
    
    internal static class RegionEDCore
    {
        
        
        

        
        internal const string EdRummland = "BaseGame.Economy_Rummland";
        
        internal const string EdDome = "BaseGame.Economy_Dome";
        
        internal const string InitLatch = "BaseGame.Agard_RummlandDomeEconomyInit";
        
        
        
        
        

        
        internal static readonly string[] IntVariables = { EdRummland, EdDome };

        
        internal static readonly string[] RegionKeys = { "Rummland", "Dome" };

        
        internal static readonly string[] TierKeys = { "WarDevastation", "EconomicStabilisation", "TranquilSeaHeart" };
        internal static readonly string[] DomeTierKeys = { "OilWellsIdle", "OilProductionStabilisation", "BlackGoldSurge" };

        internal static string[] TierKeysFor(int region) { return region == 0 ? TierKeys : DomeTierKeys; }
        internal static string[] TierKeysFor(string regionKey)
        {
            return string.Equals(regionKey, "Dome", StringComparison.Ordinal) ? DomeTierKeys : TierKeys;
        }

        
        internal static string SituationName(string regionKey, string tierKey)
        {
            return "Economy_" + regionKey + "_" + tierKey;
        }

        
        internal static string SituationVar(string regionKey, string tierKey)
        {
            return "BaseGame.Situation_" + SituationName(regionKey, tierKey);
        }

        



        internal const string DecisionVarPrefix = "BaseGame.Decision_Turn11_RummlandDomeReconstruction_";
        internal const string DecisionVarRummland = DecisionVarPrefix + "Rummland";
        internal const string DecisionVarDome = DecisionVarPrefix + "Dome";
        internal const string DecisionVarDontInvest = DecisionVarPrefix + "DontInvest";
        internal static readonly string[] DecisionVariables = { DecisionVarRummland, DecisionVarDome, DecisionVarDontInvest };

        
        internal const string PolicyVarPrefix = "BaseGame.Policy_Economy_RegionalInvestment_";
        internal const string PolicyVarRummland = PolicyVarPrefix + "Rummland";
        internal const string PolicyVarDome = PolicyVarPrefix + "Dome";
        internal static readonly string[] PolicyVariables = { PolicyVarRummland, PolicyVarDome };

        
        internal const string JournalVarPrefix = "BaseGameSupport.Journal_Turn11_Reconstruction_";
        internal const string JournalVarRummland = JournalVarPrefix + "Rummland";
        internal const string JournalVarDome = JournalVarPrefix + "Dome";
        internal static readonly string[] JournalVariables = { JournalVarRummland, JournalVarDome };

        
        internal static readonly string[] SituationVariables =
        {
            SituationVar("Rummland", TierKeys[0]), SituationVar("Rummland", TierKeys[1]), SituationVar("Rummland", TierKeys[2]),
            SituationVar("Dome", DomeTierKeys[0]), SituationVar("Dome", DomeTierKeys[1]), SituationVar("Dome", DomeTierKeys[2]),
        };

        





        internal static readonly string[] AllVariables = BuildAllVariables();

        private static string[] BuildAllVariables()
        {
            var l = new List<string>(17);
            l.Add(EdRummland);
            l.Add(EdDome);
            l.Add(InitLatch);
            l.AddRange(SituationVariables);
            l.AddRange(DecisionVariables);
            l.AddRange(PolicyVariables);
            l.AddRange(JournalVariables);
            return l.ToArray();
        }

        




        internal static readonly string[] AgardVariableList =
        {
            "BaseGame.Economy_Rummland",
            "BaseGame.Economy_Dome",
            "BaseGame.Agard_RummlandDomeEconomyInit",
            "BaseGame.Situation_Economy_Rummland_WarDevastation",
            "BaseGame.Situation_Economy_Rummland_EconomicStabilisation",
            "BaseGame.Situation_Economy_Rummland_TranquilSeaHeart",
            "BaseGame.Situation_Economy_Dome_OilWellsIdle",
            "BaseGame.Situation_Economy_Dome_OilProductionStabilisation",
            "BaseGame.Situation_Economy_Dome_BlackGoldSurge",
            "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Rummland",
            "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Dome",
            "BaseGame.Decision_Turn11_RummlandDomeReconstruction_DontInvest",
            "BaseGame.Policy_Economy_RegionalInvestment_Rummland",
            "BaseGame.Policy_Economy_RegionalInvestment_Dome",
            "BaseGameSupport.Journal_Turn11_Reconstruction_Rummland",
            "BaseGameSupport.Journal_Turn11_Reconstruction_Dome",
        };

        
        
        

        internal sealed class SituationDef
        {
            public string RegionKey;        
            public string TierKey;          
            public string TitleZh;          
            public string TitleEn;          
            public string Severity;         
            public string DescriptionZh;    
            public string DescriptionEn;    
            public string NameInDb { get { return SituationName(RegionKey, TierKey); } }
            public string EnabledVar { get { return SituationVar(RegionKey, TierKey); } }

            

            public string Title { get { return L10n.T(TitleZh, TitleEn); } }
            
            public string Description { get { return L10n.T(DescriptionZh, DescriptionEn); } }
        }

        
        internal static readonly SituationDef[] Situations =
        {
            new SituationDef
            {
                RegionKey = "Rummland", TierKey = TierKeys[0],
                TitleZh = "伦姆兰：百废待兴", TitleEn = "Rummland: Ruins to Rebuild",
                Severity = "High",
                DescriptionZh =
                    "由于在战争中遭受重创，诺尔堡的铁路枢纽与工业设施、克里姆斯拉德的河港和沿岸城镇都亟待修复。大量居民在战前经宁静海逃往桑堡，留下人口减少、生产停滞的城市与乡村。如今索德兰的军政人员正在接管，但资金、物资和熟练工人严重不足，地区经济百废待兴。",
                DescriptionEn =
                    "Having been devastated in the war, Norbourgh's railway junction and industrial facilities, and Crimsrad's river port and coastal towns, all urgently need repair. Many residents fled across the Tranquil Sea to Thornbourgh before the war, leaving depopulated towns and villages with production at a standstill. Sordish military and civilian officials are now taking over, but funds, supplies and skilled workers are in desperately short supply, and the regional economy has everything to rebuild.",
            },
            new SituationDef
            {
                RegionKey = "Rummland", TierKey = TierKeys[1],
                TitleZh = "伦姆兰：产能稳定", TitleEn = "Rummland: Output Stabilised",
                Severity = "Medium",
                DescriptionZh =
                    "在索德兰的接管与重建投入下，伦姆兰的铁路、河港和工厂逐步恢复运转，诺尔堡与克里姆斯拉德的基本生产与物资供应趋于稳定。作为战后被割让的新地区，这里仍要面对战争创伤、人口流失和熟练工人短缺，以伦堡人为主的社会也需要时间适应新的国家秩序；但地区产能已经稳住，具备了进一步发展的基础。",
                DescriptionEn =
                    "Under Sordland's takeover and reconstruction spending, Rummland's railways, river port and factories are coming back into operation, and basic production and supplies in Norbourgh and Crimsrad are stabilising. As a new region ceded after the war, it still faces war trauma, population loss and a shortage of skilled workers, and its largely Rumburgian society needs time to adjust to the new state order; but regional output has steadied, and the foundations for further development are in place.",
            },
            new SituationDef
            {
                RegionKey = "Rummland", TierKey = TierKeys[2],
                TitleZh = "伦姆兰：宁静海之心", TitleEn = "Rummland: Heart of the Tranquil Sea",
                Severity = "Low",
                DescriptionZh =
                    "伦姆兰已重新成为索德兰北部的工业与交通中心：诺尔堡的铁路连接着宁静海沿岸与南方各地，克里姆斯拉德的河港恢复了往日的活力，边境贸易也日渐兴旺。作为战后从伦堡割让而来的新领土，伦姆兰如今已成为索德兰面向宁静海的门户，地区经济欣欣向荣。",
                DescriptionEn =
                    "Rummland has become Sordland's northern industrial and transport hub once again: Norbourgh's railways link the Tranquil Sea coast with the south, Crimsrad's river port has regained its old vitality, and border trade is thriving. As new territory ceded by Rumburg after the war, Rummland is now Sordland's gateway to the Tranquil Sea, and its regional economy is flourishing.",
            },
            new SituationDef
            {
                RegionKey = "Dome", TierKey = DomeTierKeys[0],
                TitleZh = "多姆：油井蒙尘", TitleEn = "Dome: Oil Wells Under Dust",
                Severity = "High",
                DescriptionZh =
                    "多姆原为阿格诺利亚城市，20 世纪 20 年代被伦堡吞并；战后作为多姆地区的一部分转由索德兰控制。战争使多姆盆地的油田、炼油设施及通往港口的运输线路遭受严重破坏，曾经支撑伦堡工业经济的多姆油田产量骤降，油井与设备亟待修复。当地以阿格诺利亚人和伦堡人为主的居民仍在适应新的统治秩序，行政机构与技术人员尚未到位，地区经济陷入停滞。",
                DescriptionEn =
                    "Dome was originally an Agnolian city, annexed by Rumburg in the 1920s; after the war it passed to Sordland's control as part of the Dome region. The war badly damaged the oil wells, refining facilities and transport routes to the port in the Dome basin, and the Dome oil fields that once sustained Rumburg's industrial economy have collapsed in output; the wells and equipment urgently need repair. The local population, mainly Agnolian and Rumburgian, is still adjusting to the new order, the administration and technical staff are not yet in place, and the regional economy has stalled.",
            },
            new SituationDef
            {
                RegionKey = "Dome", TierKey = DomeTierKeys[1],
                TitleZh = "多姆：油脉复苏", TitleEn = "Dome: Oil Flowing Again",
                Severity = "Medium",
                DescriptionZh =
                    "在索德兰的接管和抢修下，多姆盆地的部分油井、炼油设备与铁路运输逐步恢复，多姆城重新成为地区行政与能源调度的中心，圣阿瑟尔和梅里敦之间的交通也日渐畅通。作为战后新并入的地区，多姆仍面临设备老化、技术人员短缺和战争创伤；油田尚未恢复全部产能，但地区经济已趋于稳定，为下一步发展打下基础。",
                DescriptionEn =
                    "Under Sordland's takeover and emergency repairs, some of the oil wells, refining equipment and rail transport in the Dome basin are gradually coming back, the city of Dome is once again the centre of regional administration and energy dispatch, and traffic between St. Athel and Merritown is improving. As a region newly incorporated after the war, Dome still faces ageing equipment, a shortage of technical staff and war trauma; the oil fields have not yet returned to full capacity, but the regional economy has stabilised, laying the groundwork for the next stage of development.",
            },
            new SituationDef
            {
                RegionKey = "Dome", TierKey = DomeTierKeys[2],
                TitleZh = "多姆：黑金奔涌", TitleEn = "Dome: Black Gold Surging",
                Severity = "Low",
                DescriptionZh =
                    "多姆盆地的油田与天然气设施全面恢复并扩大生产，石油、天然气及炼油产品经多姆的铁路与公路源源外运，带动圣阿瑟尔、梅里敦等周边城镇的运输、仓储与服务业发展。多姆作为多姆地区的首府和能源产业中心，已成为索德兰工业与能源供应的重要支柱，这座曾经被伦堡占有的城市正迎来新的繁荣。",
                DescriptionEn =
                    "The oil fields and natural gas facilities of the Dome basin have fully recovered and are expanding production; oil, natural gas and refined products flow out by rail and road from Dome, driving transport, warehousing and services in St. Athel, Merritown and other nearby towns. As the capital of the Dome region and its energy industry centre, Dome has become a key pillar of Sordland's industry and energy supply, and this city once held by Rumburg is entering a new prosperity.",
            },
        };

        
        internal const string SituationIdHigh = "0x010000CA0000B1";
        internal static string SituationIdFor(int i) { return SituationIdHigh + (0x2C + i).ToString("X2"); }

        
        internal static string BuildSituationObject(int i)
        {
            var d = Situations[i];
            var sb = new StringBuilder(640);
            sb.Append("\"Id\":\"").Append(SituationIdFor(i)).Append("\",");
            sb.Append("\"Path\":\"Sordland/Situations\",");
            sb.Append("\"IsWIP\":false,");                       
            sb.Append("\"Notes\":\"Oikonomia RegionED\",");
            sb.Append("\"NameInDatabase\":\"").Append(d.NameInDb).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"}");
            sb.Append(",\"StoryPacks\":[\"").Append(StoryPack).Append("\"]");
            sb.Append(",\"SituationProperties\":{");
            sb.Append("\"Title\":\"").Append(Esc(d.Title)).Append("\",");
            sb.Append("\"Description\":\"").Append(Esc(d.Description)).Append("\",");
            
            sb.Append("\"IsEnabledVariable\":\"").Append(d.EnabledVar).Append("\",");
            sb.Append("\"IsNotificationActive\":false,");
            sb.Append("\"SituationSeverityString\":\"").Append(d.Severity).Append("\"");
            sb.Append("},");
            sb.Append("\"OverviewCategoryProperties\":{\"OverviewCategoryString\":\"Economy\"}");
            return sb.ToString();
        }

        
        internal static string BuildSituationEntries()
        {
            if (Situations.Length == 0) return null;
            var sb = new StringBuilder(4096);
            for (int i = 0; i < Situations.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('{').Append(BuildSituationObject(i)).Append('}');
            }
            return sb.ToString();
        }

        
        internal static string SituationMarker { get { return Situations[0].NameInDb; } }

        
        
        

        
        internal const string WarWinGuard = "GameCondition.Turn11_SnO_RumburgWarWin == true";
        
        internal const string AgnoliaAlliance = "BaseGame.Agnolia_Alliance";
        
        internal const string NationalEconomy = "BaseGame.Economy";

        internal const int RecoveryGateMid = 4;     
        internal const int RecoveryGateHigh = 6;    

        internal const string ConditionalPath = "Sordland/Conditional Instructions/Check Per Turn";

        
        internal static string CondInit
        {
            get { return WarWinGuard + " && " + InitLatch + " == false"; }
        }

        
        internal static string CondGuardTiers
        {
            get { return WarWinGuard + " && " + InitLatch + " == true"; }
        }

        



        internal static string TierCondition(int region, int tier)
        {
            string ed = region == 0 ? EdRummland : EdDome;
            string guard = CondGuardTiers;
            if (region == 1) guard = guard + " && " + AgnoliaAlliance + " == false";
            switch (tier)
            {
                case 0:
                    return guard + " && (" + ed + " < 1 || " + NationalEconomy + " < " + RecoveryGateMid + ")";
                case 1:
                    return guard + " && " + ed + " >= 1 && " + NationalEconomy + " >= " + RecoveryGateMid
                           + " && (" + ed + " < 3 || " + NationalEconomy + " < " + RecoveryGateHigh + ")";
                default:
                    return guard + " && " + ed + " >= 3 && " + NationalEconomy + " >= " + RecoveryGateHigh;
            }
        }

        
        internal static string TierInstruction(int region, int onTier)
        {
            string rk = RegionKeys[region];
            var keys = TierKeysFor(rk);
            var sb = new StringBuilder(256);
            for (int t = 0; t < keys.Length; t++)
                sb.Append(SituationVar(rk, keys[t])).Append(" = ").Append(t == onTier ? "true" : "false").Append("; ");
            return sb.ToString().TrimEnd();
        }

        
        internal static string InitInstruction
        {
            get
            {
                return EdRummland + " = 0; " + EdDome + " = 0; " + InitLatch + " = true;";
            }
        }

        





        internal static readonly string[] ConditionalNames =
        {
            "OI_Conditional_RegionED_Init",
            "OI_Conditional_RegionED_Rummland_WarDevastation",
            "OI_Conditional_RegionED_Rummland_EconomicStabilisation",
            "OI_Conditional_RegionED_Rummland_TranquilSeaHeart",
            "OI_Conditional_RegionED_Dome_OilWellsIdle",
            "OI_Conditional_RegionED_Dome_OilProductionStabilisation",
            "OI_Conditional_RegionED_Dome_BlackGoldSurge",
        };

        
        internal static readonly int[] ConditionalPriorities = { 5, 10, 20, 30, 40, 50, 60 };

        
        internal static List<ConditionalInstructionSpec> Conditionals()
        {
            var list = new List<ConditionalInstructionSpec>(7);
            list.Add(MakeCi(0, CondInit, InitInstruction));
            list.Add(MakeCi(1, TierCondition(0, 0), TierInstruction(0, 0)));
            list.Add(MakeCi(2, TierCondition(0, 1), TierInstruction(0, 1)));
            list.Add(MakeCi(3, TierCondition(0, 2), TierInstruction(0, 2)));
            list.Add(MakeCi(4, TierCondition(1, 0), TierInstruction(1, 0)));
            list.Add(MakeCi(5, TierCondition(1, 1), TierInstruction(1, 1)));
            list.Add(MakeCi(6, TierCondition(1, 2), TierInstruction(1, 2)));
            return list;
        }

        private static ConditionalInstructionSpec MakeCi(int i, string condition, string instruction)
        {
            return new ConditionalInstructionSpec
            {
                NameInDatabase = ConditionalNames[i],
                Path = ConditionalPath,
                Priority = ConditionalPriorities[i],
                
                
                
                CheckPerTurn = true,
                CheckPerStep = true,
                CheckPerStoryFragment = false,
                CheckOnTurnNo = -1,
                CheckOnStepNo = -1,
                IsOneTime = false,
                Condition = condition,
                Instruction = instruction,
            };
        }

        
        internal static string ConditionalMarker { get { return ConditionalNames[0]; } }

        



        internal static readonly string[,] AgardConditionalRows =
        {
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == false",
                "BaseGame.Economy_Rummland = 0; BaseGame.Economy_Dome = 0; BaseGame.Agard_RummlandDomeEconomyInit = true;"
            },
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && (BaseGame.Economy_Rummland < 1 || BaseGame.Economy < 4)",
                "BaseGame.Situation_Economy_Rummland_WarDevastation = true; BaseGame.Situation_Economy_Rummland_EconomicStabilisation = false; BaseGame.Situation_Economy_Rummland_TranquilSeaHeart = false;"
            },
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Economy_Rummland >= 1 && BaseGame.Economy >= 4 && (BaseGame.Economy_Rummland < 3 || BaseGame.Economy < 6)",
                "BaseGame.Situation_Economy_Rummland_WarDevastation = false; BaseGame.Situation_Economy_Rummland_EconomicStabilisation = true; BaseGame.Situation_Economy_Rummland_TranquilSeaHeart = false;"
            },
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Economy_Rummland >= 3 && BaseGame.Economy >= 6",
                "BaseGame.Situation_Economy_Rummland_WarDevastation = false; BaseGame.Situation_Economy_Rummland_EconomicStabilisation = false; BaseGame.Situation_Economy_Rummland_TranquilSeaHeart = true;"
            },
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Agnolia_Alliance == false && (BaseGame.Economy_Dome < 1 || BaseGame.Economy < 4)",
                "BaseGame.Situation_Economy_Dome_OilWellsIdle = true; BaseGame.Situation_Economy_Dome_OilProductionStabilisation = false; BaseGame.Situation_Economy_Dome_BlackGoldSurge = false;"
            },
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Agnolia_Alliance == false && BaseGame.Economy_Dome >= 1 && BaseGame.Economy >= 4 && (BaseGame.Economy_Dome < 3 || BaseGame.Economy < 6)",
                "BaseGame.Situation_Economy_Dome_OilWellsIdle = false; BaseGame.Situation_Economy_Dome_OilProductionStabilisation = true; BaseGame.Situation_Economy_Dome_BlackGoldSurge = false;"
            },
            {
                "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Agnolia_Alliance == false && BaseGame.Economy_Dome >= 3 && BaseGame.Economy >= 6",
                "BaseGame.Situation_Economy_Dome_OilWellsIdle = false; BaseGame.Situation_Economy_Dome_OilProductionStabilisation = false; BaseGame.Situation_Economy_Dome_BlackGoldSurge = true;"
            },
            
            
        };

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static string BuildConditionalObject(int i)
        {
            return BuildConditionalObject(Conditionals()[i]);
        }

        internal static string BuildConditionalObject(ConditionalInstructionSpec c)
        {
            var sb = new StringBuilder(768);
            string id = string.IsNullOrWhiteSpace(c.EntityId)
                ? EntityIds.For("conditional", c.NameInDatabase, 0) : c.EntityId;
            sb.Append("\"Id\":\"").Append(id).Append("\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"").Append(NotesText).Append("\",");
            sb.Append("\"StoryPacks\":[\"").Append(StoryPack).Append("\"],");
            sb.Append("\"NameInDatabase\":\"").Append(c.NameInDatabase).Append("\",");
            sb.Append("\"ConditionalInstructionProperties\":{");
            sb.Append("\"IsDone\":false,");
            sb.Append("\"Priority\":").Append(c.Priority).Append(',');
            sb.Append("\"IsOneTime\":").Append(c.IsOneTime ? "true" : "false").Append(',');
            sb.Append("\"CheckPerStep\":").Append(c.CheckPerStep ? "true" : "false").Append(',');
            sb.Append("\"CheckPerTurn\":").Append(c.CheckPerTurn ? "true" : "false").Append(',');
            sb.Append("\"CheckOnStepNo\":").Append(c.CheckOnStepNo).Append(',');
            sb.Append("\"CheckOnTurnNo\":").Append(c.CheckOnTurnNo).Append(',');
            sb.Append("\"CheckPerStoryFragment\":").Append(c.CheckPerStoryFragment ? "true" : "false").Append(',');
            sb.Append("\"ConditionalInstructions\":[{");
            sb.Append("\"Condition\":\"").Append(Esc(c.Condition)).Append("\",");
            sb.Append("\"Instruction\":\"").Append(Esc(c.Instruction)).Append('"');
            sb.Append("}]},");
            sb.Append("\"Path\":\"").Append(Esc(string.IsNullOrEmpty(c.Path) ? ConditionalPath : c.Path)).Append('"');
            return sb.ToString();
        }

        
        internal static string BuildConditionalEntries()
        {
            var cs = Conditionals();
            if (cs.Count == 0) return null;
            var sb = new StringBuilder(6144);
            for (int i = 0; i < cs.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('{').Append(BuildConditionalObject(cs[i])).Append('}');
            }
            return sb.ToString();
        }

        
        
        
        internal sealed class PolicyDef
        {
            public string RegionKey;          
            public string TitleZh;            
            public string TitleEn;            
            public string DescriptionZh;      
            public string DescriptionEn;      
            public string NameInDb { get { return "Economy_RegionalInvestment_" + RegionKey; } }
            public string EnabledVar { get { return PolicyVarPrefix + RegionKey; } }
            
            public string Title { get { return L10n.T(TitleZh, TitleEn); } }
            
            public string Description { get { return L10n.T(DescriptionZh, DescriptionEn); } }
        }

        internal static readonly PolicyDef[] Policies =
        {
            new PolicyDef
            {
                RegionKey = "Rummland",
                TitleZh = "对伦姆兰的重建投资",
                TitleEn = "Reconstruction Investment in Rummland",
                DescriptionZh =
                    "为修复战争创伤、恢复伦姆兰地区的生产与民生，索德兰政府投入资金、设备与技术人员，重建诺尔堡的铁路与工业设施、克里姆斯拉德的河港和沿岸城镇，帮助新并入的伦姆兰重新运转起来。",
                DescriptionEn =
                    "To repair the scars of war and restore production and livelihoods in the Rummland region, the Sordland government is committing funds, equipment and technical staff to rebuild Norbourgh's railways and industrial facilities and Crimsrad's river port and coastal towns, helping the newly incorporated Rummland get back on its feet.",
            },
            new PolicyDef
            {
                RegionKey = "Dome",
                TitleZh = "对多姆的重建投资",
                TitleEn = "Reconstruction Investment in Dome",
                DescriptionZh =
                    "索德兰政府投入资金与技术人员，修复多姆盆地的油田、炼油设施及通往港口的运输线路，帮助多姆城、圣阿瑟尔与梅里敦恢复能源生产与地区经济。",
                DescriptionEn =
                    "The Sordland government is committing funds and technical staff to repair the oil wells, refining facilities and transport routes to the port in the Dome basin, helping the city of Dome, St. Athel and Merritown restore energy production and the regional economy.",
            },
        };

        
        internal const string PolicyHigh = "0x01000046";

        
        internal static string PolicyIdFor(string nameInDatabase)
        {
            var shared = EntityIds.For("policy", nameInDatabase, 0);
            if (!DecisionContract.IsValidId(shared))
                throw new InvalidOperationException("RegionED: EntityIds.For 返回了非法 Id '" + (shared ?? "(null)") + "'");
            var id = PolicyHigh + shared.Substring(10);
            if (!DecisionContract.IsValidId(id) || DecisionContract.ContainsModMarker(id))
                throw new InvalidOperationException("RegionED: 政策 Id '" + id + "' 不合法或含 MOD 标记");
            return id;
        }

        internal static string BuildPolicyObject(int i)
        {
            var d = Policies[i];
            var sb = new StringBuilder(640);
            sb.Append("\"Id\":\"").Append(PolicyIdFor(d.NameInDb)).Append("\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"").Append(NotesText).Append("\",");
            sb.Append("\"StoryPacks\":[\"").Append(StoryPack).Append("\"],");
            sb.Append("\"NameInDatabase\":\"").Append(d.NameInDb).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"},");
            sb.Append("\"PolicyProperties\":{");
            sb.Append("\"Title\":\"").Append(Esc(d.Title)).Append("\",");
            sb.Append("\"Description\":\"").Append(Esc(d.Description)).Append("\",");
            sb.Append("\"IsEnabledVariable\":\"").Append(d.EnabledVar).Append("\",");
            sb.Append("\"IsNotificationActive\":false");
            sb.Append("},");
            sb.Append("\"OverviewCategoryProperties\":{\"OverviewCategoryString\":\"Economy\"},");
            sb.Append("\"Path\":\"Sordland/Policies\"");
            return sb.ToString();
        }

        internal static string BuildPolicyEntries()
        {
            if (Policies.Length == 0) return null;
            var sb = new StringBuilder(2048);
            for (int i = 0; i < Policies.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('{').Append(BuildPolicyObject(i)).Append('}');
            }
            return sb.ToString();
        }

        internal static string PolicyMarker { get { return Policies[0].NameInDb; } }

        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const string JournalIdPrefix = "0x010000CA0000C3";
        internal const string JournalEntityPath = "Sordland/Journal Entries";
        
        internal static int JournalTurnNo = 11;
        internal const int JournalIndex = -1;

        internal static string JournalIdFor(int i) { return JournalIdPrefix + (i + 1).ToString("X2"); }

        internal static readonly string[] JournalNames =
        {
            "Turn11_Reconstruction_Rummland",
            "Turn11_Reconstruction_Dome",
        };

        

        internal static string[] JournalDescriptions
        {
            get
            {
                return new[]
                {
                    L10n.T("我批准了对伦姆兰地区的重建投资。",
                           "I approved the reconstruction investment in the Rummland region."),
                    L10n.T("我批准了对多姆地区的重建投资。",
                           "I approved the reconstruction investment in the Dome region."),
                };
            }
        }

        internal static string JournalEnabledVar(int i)
        {
            return JournalVarPrefix + (i == 0 ? "Rummland" : "Dome");
        }

        internal static string BuildJournalObject(int i)
        {
            var sb = new StringBuilder(384);
            sb.Append("\"Id\":\"").Append(JournalIdFor(i)).Append("\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"").Append(NotesText).Append("\",");
            sb.Append("\"StoryPacks\":[\"").Append(StoryPack).Append("\"],");
            sb.Append("\"NameInDatabase\":\"").Append(JournalNames[i]).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"},");
            sb.Append("\"JournalEntryProperties\":{");
            sb.Append("\"Index\":").Append(JournalIndex).Append(',');
            sb.Append("\"TurnNo\":").Append(JournalTurnNo).Append(',');
            sb.Append("\"Description\":\"").Append(Esc(JournalDescriptions[i])).Append("\",");
            
            sb.Append("\"IsEnabledVariable\":\"").Append(JournalEnabledVar(i)).Append("\",");
            sb.Append("\"IsNotificationActive\":false");
            sb.Append("},");
            sb.Append("\"Path\":\"").Append(JournalEntityPath).Append('"');
            return sb.ToString();
        }

        
        internal static string BuildJournalEntries()
        {
            if (JournalNames.Length == 0) return null;
            var sb = new StringBuilder(1024);
            for (int i = 0; i < JournalNames.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('{').Append(BuildJournalObject(i)).Append('}');
            }
            return sb.ToString();
        }

        internal static string JournalMarker { get { return JournalNames[0]; } }

        
        internal static List<string> JournalSelfCheck()
        {
            var errs = new List<string>();
            const string tag = "journal";
            if (JournalNames.Length != 2) errs.Add(tag + " J1 条数=" + JournalNames.Length + "（期望 2）");
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < JournalNames.Length; i++)
            {
                if (string.IsNullOrEmpty(JournalNames[i])) errs.Add(tag + " J2 名字[" + i + "] 为空");
                if (string.IsNullOrEmpty(JournalDescriptions[i])) errs.Add(tag + " J2 「" + JournalNames[i] + "」正文为空");
                string ev = JournalEnabledVar(i);
                if (!ev.StartsWith("BaseGameSupport.", StringComparison.Ordinal))
                    errs.Add(tag + " J3 「" + JournalNames[i] + "」开关变量不是 BaseGameSupport. 前缀（抄错就永不显示）");
                if (Array.IndexOf(AllVariables, ev) < 0)
                    errs.Add(tag + " J3 「" + JournalNames[i] + "」开关变量 " + ev + " 不在 16 个变量里");
                string id = JournalIdFor(i);
                if (!DecisionContract.IsValidId(id)) errs.Add(tag + " J4 Id='" + id + "' 不是 ^0x[0-9A-Fa-f]{16}$");
                if (DecisionContract.ContainsModMarker(id)) errs.Add(tag + " J4 Id='" + id + "' 含 MOD 标记");
                if (id.StartsWith("0x01C0DE", StringComparison.OrdinalIgnoreCase))
                    errs.Add(tag + " J4 Id='" + id + "' 落进 AGARD 的 0x01C0DE… 段（他们那两条已 cut）");
                if (!seen.Add(id)) errs.Add(tag + " J4 Id 重复：'" + id + "'");
            }
            try
            {
                string entries = BuildJournalEntries();
                string root = "{\"items\":[" + entries + "]}";
                if (!RootJson.IsWellFormed(root)) errs.Add(tag + " J5 载荷不是合法 JSON");
                else if (RootJson.ItemCount(root) != 2) errs.Add(tag + " J5 载荷条目数≠2");
                if (entries.IndexOf("AppBundleProperties", StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " J5 出现 AppBundleProperties（4.0.0 已删该类型）");
                if (entries.IndexOf("\"TurnNo\":" + JournalTurnNo, StringComparison.Ordinal) < 0) errs.Add(tag + " J5 缺 TurnNo=" + JournalTurnNo);
                if (entries.IndexOf("\"Index\":-1", StringComparison.Ordinal) < 0) errs.Add(tag + " J5 缺 Index=-1");
                if (entries.IndexOf("\"StoryPacks\":[\"" + StoryPack + "\"]", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " J5 缺顶层 StoryPacks");
            }
            catch (Exception e) { errs.Add(tag + " J5 载荷自检抛异常：" + e.GetType().Name + " — " + e.Message); }
            return errs;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const string DecisionName = "OI_Decision_Turn11_Reconstruction";
        internal const string DecisionPath = "Sordland/Decisions";
        internal const string AssignedToken = "Sordland_City_Holsord";

        

        internal static string DecisionTitle =>
            L10n.T("对伦姆兰和多姆的重建投资", "Reconstruction Investment in Rummland and Dome");
        internal static string DecisionHubTitle =>
            L10n.T("对伦姆兰和多姆的重建投资", "Reconstruction Investment in Rummland and Dome");
        internal static string DecisionHubDescription =>
            L10n.T("一项旨在重建伦姆兰与多姆地区的战后投资计划。",
                   "A post-war investment plan to rebuild the Rummland and Dome regions.");
        internal static string DecisionDescription =>
            L10n.T("战争结束后，新并入的伦姆兰与多姆地区百废待兴：诺尔堡的铁路与工业、克里姆斯拉德的河港，以及多姆盆地的油田与炼油设施都在战争中遭到破坏。政府提出了一项战后重建投资计划，可拨出资金、设备与技术人员，帮助其中一个地区恢复生产、安定民生。[-2 政府预算]",
                   "With the war over, the newly incorporated Rummland and Dome regions have everything to rebuild: Norbourgh's railways and industry, Crimsrad's river port, and the oil wells and refining facilities of the Dome basin were all damaged in the war. The government proposes a post-war reconstruction investment plan that would commit funds, equipment and technical staff to help one of the two regions restore production and secure livelihoods.[-2 Government Budget]");

        
        internal sealed class OptionDef
        {
            public string TextZh;      
            public string TextEn;      
            public string Condition;
            public string Instruction;
            
            public string Text { get { return L10n.T(TextZh, TextEn); } }
        }

        internal static readonly OptionDef[] DecisionOptions =
        {
            new OptionDef
            {
                TextZh = "伦姆兰重建 [-2 政府预算]",
                TextEn = "Rebuild Rummland [-2 Government Budget]",
                Condition = "",
                Instruction =
                    DecisionVarRummland + " = true;\n"
                    + PolicyVarRummland + " = true;\n"
                    + JournalVarRummland + " = true;\n"
                    + "BaseGame.GovernmentBudget -= 2;\n"
                    + "BaseGame.Public_Opinion += 1;\n"
                    + EdRummland + " += 1;",
            },
            new OptionDef
            {
                TextZh = "多姆油田重建 [-2 政府预算]",
                TextEn = "Rebuild Dome Oil Fields [-2 Government Budget]",
                Condition = AgnoliaAlliance + " == false",
                Instruction =
                    DecisionVarDome + " = true;\n"
                    + PolicyVarDome + " = true;\n"
                    + JournalVarDome + " = true;\n"
                    + "BaseGame.GovernmentBudget -= 2;\n"
                    + "BaseGame.Public_Opinion += 1;\n"
                    + EdDome + " += 1;",
            },
            new OptionDef
            {
                TextZh = "暂不投资",
                TextEn = "Do Not Invest",
                Condition = "",
                Instruction = DecisionVarDontInvest + " = true;",
            },
        };

        internal static string BuildDecisionObject()
        {
            var sb = new StringBuilder(2048);
            sb.Append("\"Id\":\"").Append(EntityIds.For("decision", DecisionName, 0)).Append("\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"").Append(NotesText).Append("\",");
            sb.Append("\"StoryPacks\":[\"").Append(StoryPack).Append("\"],");
            sb.Append("\"NameInDatabase\":\"").Append(DecisionName).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"},");
            sb.Append("\"DecisionProperties\":{");
            sb.Append("\"Title\":\"").Append(Esc(DecisionTitle)).Append("\",");
            sb.Append("\"Options\":[");
            for (int i = 0; i < DecisionOptions.Length; i++)
            {
                if (i > 0) sb.Append(',');
                var o = DecisionOptions[i];
                sb.Append("{\"Text\":\"").Append(Esc(o.Text)).Append("\",");
                sb.Append("\"Condition\":\"").Append(Esc(o.Condition)).Append("\",");
                sb.Append("\"Instruction\":\"").Append(Esc(o.Instruction)).Append("\"}");
            }
            sb.Append("],");
            sb.Append("\"HubTitle\":\"").Append(Esc(DecisionHubTitle)).Append("\",");
            sb.Append("\"Description\":\"").Append(Esc(DecisionDescription)).Append("\",");
            sb.Append("\"HubDescription\":\"").Append(Esc(DecisionHubDescription)).Append('"');
            sb.Append("},");
            sb.Append("\"AssignedTokenProperties\":{\"AssignedToken\":\"").Append(AssignedToken).Append("\"},");
            sb.Append("\"StoryFragmentProperties\":{\"IsDone\":false,\"StoryFragmentCondition\":\"\",");
            sb.Append("\"OnStoryFragmentEndInstruction\":\"\",\"OnStoryFragmentBeginInstruction\":\"\"},");
            sb.Append("\"Path\":\"").Append(DecisionPath).Append('"');
            return sb.ToString();
        }

        internal static string BuildDecisionEntries()
        {
            return "{" + BuildDecisionObject() + "}";
        }

        
        internal const string NotesText = "Oikonomia RegionED";

        
        
        

        




        internal static int TierIndexFor(int ed, bool midGate, bool highGate)
        {
            bool mid = ed >= 1 && midGate && !(ed >= 3 && highGate);
            bool high = ed >= 3 && highGate;
            return high ? 2 : (mid ? 1 : 0);
        }

        
        
        

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            const string tag = "regionED";

            
            if (AllVariables.Length != 16)
                errs.Add(tag + " N1 变量数=" + AllVariables.Length
                         + "（期望 16 —— 17 里去掉归 AGARD 的 DomeRegionActive）");
            
            if (Array.IndexOf(AllVariables, "BaseGame.Agard_DomeRegionActive") >= 0)
                errs.Add(tag + " N1b 变量清单里出现 BaseGame.Agard_DomeRegionActive —— "
                         + "那个变量与 4 条 Dome 百科的 gating **归 AGARD**（人类 2026-12-27 裁定），"
                         + " 我们不声明、不写、不注");
            if (AllVariables.Length != AgardVariableList.Length)
                errs.Add(tag + " N1 名单长度不一致：" + AllVariables.Length + " vs " + AgardVariableList.Length);
            for (int i = 0; i < AllVariables.Length && i < AgardVariableList.Length; i++)
                if (!string.Equals(AllVariables[i], AgardVariableList[i], StringComparison.Ordinal))
                    errs.Add(tag + " N1 变量[" + i + "]='" + AllVariables[i] + "' ≠ AGARD 权威名 '"
                             + AgardVariableList[i] + "'（沿用 AGARD 旧名是硬约束）");

            
            if (!string.Equals(DecisionVarRummland, "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Rummland", StringComparison.Ordinal)
                || !string.Equals(DecisionVarDome, "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Dome", StringComparison.Ordinal)
                || !string.Equals(DecisionVarDontInvest, "BaseGame.Decision_Turn11_RummlandDomeReconstruction_DontInvest", StringComparison.Ordinal))
                errs.Add(tag + " N2 决策布尔名不是对齐报告更正的 …RummlandDomeReconstruction_* 形态");
            if (AllVariables.Length > 0 && Array.IndexOf(AllVariables, "BaseGame.Decision_Turn11_Reconstruction_Rummland") >= 0)
                errs.Add(tag + " N2 出现方案 v2 的笔误名 Decision_Turn11_Reconstruction_Rummland（旧资料包 0 命中 ⇒ 写到不存在的变量上）");

            
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < AllVariables.Length; i++)
                if (!seen.Add(AllVariables[i]))
                    errs.Add(tag + " D1 变量名重复：'" + AllVariables[i] + "'");

            
            if (Situations.Length != 6) errs.Add(tag + " S1 Situation 条数=" + Situations.Length + "（期望 6）");
            var expectId = new[] { "0x010000CA0000B12C", "0x010000CA0000B12D", "0x010000CA0000B12E",
                                   "0x010000CA0000B12F", "0x010000CA0000B130", "0x010000CA0000B131" };
            var expectSev = new[] { "High", "Medium", "Low", "High", "Medium", "Low" };
            for (int i = 0; i < Situations.Length; i++)
            {
                var d = Situations[i];
                if (i < expectId.Length && !string.Equals(SituationIdFor(i), expectId[i], StringComparison.Ordinal))
                    errs.Add(tag + " S1 SituationId[" + i + "]='" + SituationIdFor(i) + "'（期望 " + expectId[i] + "）");
                if (i < expectSev.Length && !string.Equals(d.Severity, expectSev[i], StringComparison.Ordinal))
                    errs.Add(tag + " S1 严重度[" + i + "]='" + d.Severity + "'（期望 " + expectSev[i] + "）");
                if (string.IsNullOrEmpty(d.Title) || string.IsNullOrEmpty(d.Description))
                    errs.Add(tag + " S2 「" + d.NameInDb + "」标题/正文为空");
                if (Array.IndexOf(AllVariables, d.EnabledVar) < 0)
                    errs.Add(tag + " S3 「" + d.NameInDb + "」的 IsEnabledVariable='" + d.EnabledVar
                             + "' 不在 16 个变量里（写进去的旗标没人声明 ⇒ 词条永不显示）");
                if (!string.Equals(d.EnabledVar, "BaseGame.Situation_" + d.NameInDb, StringComparison.Ordinal))
                    errs.Add(tag + " S3 「" + d.NameInDb + "」的开关变量形态不是 BaseGame.Situation_<同名>");
                
                if (d.Description.IndexOf('{') >= 0 || d.Description.IndexOf('}') >= 0)
                    errs.Add(tag + " S4 「" + d.NameInDb + "」正文含 `{`/`}`（会被当成 Lua 变量占位）");
            }

            
            var cis = Conditionals();
            if (cis.Count != 7) errs.Add(tag + " C1 条件指令条数=" + cis.Count + "（期望 7 = AGARD 的 row 0..6）");
            var seenCi = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < cis.Count; i++)
            {
                var c = cis[i];
                if (!c.NameInDatabase.StartsWith("OI_Conditional_", StringComparison.Ordinal))
                    errs.Add(tag + " C1 条件指令名 '" + c.NameInDatabase + "' 不是 OI_Conditional_ 前缀（契约）");
                if (!seenCi.Add(c.NameInDatabase))
                    errs.Add(tag + " C1 条件指令名重复：'" + c.NameInDatabase + "'");
                if (string.IsNullOrEmpty(c.Condition))
                    errs.Add(tag + " C2 「" + c.NameInDatabase + "」条件是空串（那条永远不会命中）");
                if (string.IsNullOrEmpty(c.Instruction))
                    errs.Add(tag + " C2 「" + c.NameInDatabase + "」指令是空串");
                if (i > 0 && c.Priority <= cis[i - 1].Priority)
                    errs.Add(tag + " C3 Priority 必须严格升序（" + cis[i - 1].Priority + " → " + c.Priority
                             + "）—— 档位靠『后执行者胜出』");
                var rep = DecisionContract.CheckConditionalFlags(c.NameInDatabase, c.CheckPerTurn, c.CheckPerStep,
                    c.CheckPerStoryFragment, c.CheckOnTurnNo, c.CheckOnStepNo);
                errs.AddRange(rep.Errors);
            }

            
            for (int i = 0; i < 7 && i < cis.Count; i++)
            {
                if (i >= AgardConditionalRows.GetLength(0)) break;
                string wc = AgardConditionalRows[i, 0], wi = AgardConditionalRows[i, 1];
                if (!string.Equals(cis[i].Condition, wc, StringComparison.Ordinal))
                    errs.Add(tag + " C4 第 " + (i + 1) + " 条条件与 AGARD 原文不符：\n    我们： " + cis[i].Condition
                             + "\n    AGARD：" + wc);
                if (!string.Equals(cis[i].Instruction, wi, StringComparison.Ordinal))
                    errs.Add(tag + " C4 第 " + (i + 1) + " 条指令与 AGARD 原文不符：\n    我们： " + cis[i].Instruction
                             + "\n    AGARD：" + wi);
            }

            
            for (int i = 0; i < cis.Count; i++)
            {
                if (cis[i].Instruction.IndexOf("Agard_DomeRegionActive", StringComparison.Ordinal) >= 0
                    || cis[i].Condition.IndexOf("Agard_DomeRegionActive", StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " C6 「" + cis[i].NameInDatabase + "」写/读 Agard_DomeRegionActive —— "
                             + "那两行归 AGARD 的 Agard_RummlandDome_RegionalEconomy（我们不碰）");
            }

            
            for (int i = 0; i < cis.Count; i++)
            {
                string id = string.IsNullOrWhiteSpace(cis[i].EntityId)
                    ? EntityIds.For("conditional", cis[i].NameInDatabase, 0) : cis[i].EntityId;
                if (!DecisionContract.IsValidId(id))
                    errs.Add(tag + " C5 Id='" + id + "' 不是 ^0x[0-9A-Fa-f]{16}$");
                else if (!DecisionContract.HasObservedPrefix(id, true))
                    errs.Add(tag + " C5 Id='" + id + "' 高 8 位不在条件指令表实测白名单内");
            }

            
            for (int ed = 0; ed <= 4; ed++)
                for (int eco = 3; eco <= 7; eco++)
                {
                    bool midGate = eco >= RecoveryGateMid, highGate = eco >= RecoveryGateHigh;
                    int byCode = TierIndexFor(ed, midGate, highGate);
                    
                    bool low = ed < 1 || eco < RecoveryGateMid;
                    bool mid = ed >= 1 && eco >= RecoveryGateMid && (ed < 3 || eco < RecoveryGateHigh);
                    bool high = ed >= 3 && eco >= RecoveryGateHigh;
                    int byExpr = high ? 2 : (mid ? 1 : (low ? 0 : -1));
                    if (byCode != byExpr)
                        errs.Add(tag + " T1 档位算术与条件式不一致：ED=" + ed + " Economy=" + eco
                                 + " C#=" + byCode + " 表达式=" + byExpr);
                }

            
            try
            {
                
                var derrs = DecisionContract.CheckName(DecisionName, "OI_Decision_", null, "decision");
                errs.AddRange(derrs);
                var ferrs = DecisionContract.CheckDecisionFields(DecisionName, DecisionTitle, DecisionDescription,
                    DecisionHubTitle, DecisionHubDescription, AssignedToken, DecisionOptions.Length);
                errs.AddRange(ferrs);
                if (DecisionOptions.Length != 3)
                    errs.Add(tag + " D2 决策选项数=" + DecisionOptions.Length + "（期望 3：伦姆兰/多姆/不投）");
                if (DecisionOptions.Length == 3)
                {
                    if (!string.Equals(DecisionOptions[1].Condition, AgnoliaAlliance + " == false", StringComparison.Ordinal))
                        errs.Add(tag + " D2 多姆选项的 Condition 必须是 '" + AgnoliaAlliance + " == false'（a1 时不建按钮）");
                    
                    
                    
                    if (DecisionOptions[2].Condition.Length != 0)
                        errs.Add(tag + " D2 「不投」选项 Condition 应为空串（只有多姆选项带 a1 门），实际 '"
                                 + DecisionOptions[2].Condition + "'");
                    if (DecisionOptions[0].Condition.Length != 0)
                        errs.Add(tag + " D2 伦姆兰选项 Condition 应为空串");
                    if (DecisionOptions[0].Instruction.IndexOf(EdRummland + " += 1;", StringComparison.Ordinal) < 0)
                        errs.Add(tag + " D2 伦姆兰选项指令缺 '" + EdRummland + " += 1;'");
                    if (DecisionOptions[1].Instruction.IndexOf(EdDome + " += 1;", StringComparison.Ordinal) < 0)
                        errs.Add(tag + " D2 多姆选项指令缺 '" + EdDome + " += 1;'");
                    if (DecisionOptions[0].Instruction.IndexOf("BaseGame.GovernmentBudget -= 2;", StringComparison.Ordinal) < 0)
                        errs.Add(tag + " D2 伦姆兰选项指令缺 'GovernmentBudget -= 2;'");
                    if (DecisionOptions[0].Instruction.IndexOf("BaseGame.Public_Opinion += 1;", StringComparison.Ordinal) < 0)
                        errs.Add(tag + " D2 伦姆兰选项指令缺 'Public_Opinion += 1;'");
                }
                string djson = "{\"items\":[" + BuildDecisionEntries() + "]}";
                if (!RootJson.IsWellFormed(djson)) errs.Add(tag + " D3 决策载荷不是合法 JSON");
                if (RootJson.ItemCount(djson) != 1) errs.Add(tag + " D3 决策载荷条目数≠1");

                
                string did = EntityIds.For("decision", DecisionName, 0);
                if (!DecisionContract.IsValidId(did)) errs.Add(tag + " D4 决策 Id='" + did + "' 非法");
                else if (!DecisionContract.HasObservedPrefix(did, false))
                    errs.Add(tag + " D4 决策 Id 高 8 位不在决策表白名单内");

                
                if (Policies.Length != 2) errs.Add(tag + " P1 政策条数=" + Policies.Length + "（期望 2）");
                for (int i = 0; i < Policies.Length; i++)
                {
                    var pd = Policies[i];
                    if (!string.Equals(pd.EnabledVar, "BaseGame.Policy_" + pd.NameInDb, StringComparison.Ordinal))
                        errs.Add(tag + " P2 「" + pd.NameInDb + "」的开关变量不是 BaseGame.Policy_<同名>");
                    if (Array.IndexOf(AllVariables, pd.EnabledVar) < 0)
                        errs.Add(tag + " P2 「" + pd.NameInDb + "」的开关变量 " + pd.EnabledVar + " 不在 16 个变量里");
                    if (string.IsNullOrEmpty(pd.Title) || string.IsNullOrEmpty(pd.Description))
                        errs.Add(tag + " P3 「" + pd.NameInDb + "」标题/描述为空");
                    string pid = null;
                    try { pid = PolicyIdFor(pd.NameInDb); }
                    catch (Exception ex) { errs.Add(tag + " P4 PolicyIdFor 抛异常：" + ex.Message); }
                    if (pid != null && !pid.StartsWith(PolicyHigh, StringComparison.OrdinalIgnoreCase))
                        errs.Add(tag + " P4 政策 Id='" + pid + "' 高 8 位不是 " + PolicyHigh);
                }
                string pjson = "{\"items\":[" + BuildPolicyEntries() + "]}";
                if (!RootJson.IsWellFormed(pjson)) errs.Add(tag + " P5 政策载荷不是合法 JSON");
                if (RootJson.ItemCount(pjson) != 2) errs.Add(tag + " P5 政策载荷条目数≠2");

                
                string cjson = "{\"items\":[" + BuildConditionalEntries() + "]}";
                if (!RootJson.IsWellFormed(cjson)) errs.Add(tag + " C7 条件指令载荷不是合法 JSON");
                if (RootJson.ItemCount(cjson) != 7) errs.Add(tag + " C7 条件指令载荷条目数≠7");
                
                if (BuildConditionalEntries().IndexOf("\"StoryPacks\":[\"" + StoryPack + "\"]", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " C7 条件指令载荷缺顶层 StoryPacks（会被 FilterByCurrentStoryPack 静默丢掉）");
                if (BuildDecisionEntries().IndexOf("\"StoryPacks\":[\"" + StoryPack + "\"]", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " D3 决策载荷缺顶层 StoryPacks");
                if (BuildPolicyEntries().IndexOf("\"StoryPacks\":[\"" + StoryPack + "\"]", StringComparison.Ordinal) < 0)
                    errs.Add(tag + " P5 政策载荷缺顶层 StoryPacks");
            }
            catch (Exception e) { errs.Add(tag + " [阶段2] 载荷自检抛异常：" + e.GetType().Name + " — " + e.Message); }

            
            errs.AddRange(JournalSelfCheck());

            
            try
            {
                string entries = BuildSituationEntries();
                if (entries == null) errs.Add(tag + " J1 Situation 载荷为 null");
                else
                {
                    var root = "{\"items\":[" + entries + "]}";
                    if (!RootJson.IsWellFormed(root))
                        errs.Add(tag + " J1 Situation 载荷拼进 items 后不是合法 JSON");
                    int n = RootJson.ItemCount("[" + entries + "]");
                    if (n != 6) errs.Add(tag + " J1 Situation 载荷条目数=" + n + "（期望 6）");
                    
                    if (entries.IndexOf(Situations[0].Title, StringComparison.Ordinal) < 0)
                        errs.Add(tag + " J1 Situation 载荷里找不到逐字中文标题 '" + Situations[0].Title + "'");
                }
            }
            catch (Exception e) { errs.Add(tag + " J1 载荷自检抛异常：" + e.GetType().Name + " — " + e.Message); }

            return errs;
        }

        
        
        

        
        internal const string StoryPack = "StoryPack_Main";

        
        internal static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length + 32);
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
