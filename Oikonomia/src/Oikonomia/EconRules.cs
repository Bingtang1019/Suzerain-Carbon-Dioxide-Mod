using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Oikonomia
{
    






    internal sealed class EconLatchSpec
    {
        
        internal string Var;
        
        internal string Latch;
        
        internal string Why;

        internal EconLatchSpec(string var, string latch, string why)
        {
            Var = var; Latch = latch; Why = why;
        }
    }

    





    internal struct EconCfgRule
    {
        
        internal string Var;
        
        internal string Label;
        
        internal int Delta;
        
        internal string Group;
    }

    
    internal sealed class EconTierRule
    {
        
        internal string Id;
        
        internal string Label;
        
        internal string Group;
        
        internal int Delta;
        
        internal string Flag;
        
        internal int TierGroup;

        internal EconTierRule(string id, string label, int delta, string flag, int tierGroup)
        {
            Id = id; Label = label; Group = ""; Delta = delta; Flag = flag; TierGroup = tierGroup;
        }
    }

    



























































    internal static class EconRules
    {
        
        
        
        
        internal const string IndicatorVar = "BaseGame.Economy_Indicator";

        
        internal const int TierGroupDanger = 0;
        
        internal const int TierGroupUnstable = 1;
        
        internal const int TierGroupStable = 2;
        
        internal const int TierGroupGrowing = 3;
        
        internal const int TierGroupUnknown = -1;

        
        
        internal const string BandCondGrowing  = IndicatorVar + " >= 1";
        internal const string BandCondStable   = IndicatorVar + " == 0";
        internal const string BandCondUnstable = IndicatorVar + " == -1";
        internal const string BandCondDanger   = IndicatorVar + " <= -2";

        



        internal static int TierGroupOfIndicatorTier(int indicatorTier)
        {
            if (indicatorTier < 0) return TierGroupUnknown;
            return indicatorTier >= TierGroupGrowing ? TierGroupGrowing : indicatorTier;
        }

        



        internal static int ReadTierGroup(Func<string, bool> isTrue)
        {
            if (isTrue == null) return TierGroupUnknown;
            if (isTrue(BandCondGrowing))  return TierGroupGrowing;
            if (isTrue(BandCondStable))   return TierGroupStable;
            if (isTrue(BandCondUnstable)) return TierGroupUnstable;
            if (isTrue(BandCondDanger))   return TierGroupDanger;
            return TierGroupUnknown;
        }

        
        internal static string TierGroupName(int g)
        {
            switch (g)
            {
                case TierGroupDanger:   return "危险";
                case TierGroupUnstable: return "不稳定";
                case TierGroupStable:   return "稳定";
                case TierGroupGrowing:  return "增长";
                default:                return "未知";
            }
        }

        
        
        
        
        internal const string Vat = "BaseGame.Reform_PresiPower_Default_EnactVAT";
        
        internal const string TobaccoTax = "BaseGame.Policy_Economy_TobaccoTax";
        
        internal const string AlcoholTax = "BaseGame.Policy_Economy_AlcoholTax";
        
        internal const string LuxuryTax = "BaseGame.Policy_Economy_LuxuryTax";
        
        internal const string WorkersRights = "BaseGame.Policy_Law_WorkersRightsReform";
        
        internal const string ChildrenBenefits = "BaseGame.Policy_Welfare_ChildrenBenefits";
        
        internal const string EqualAbility = "BaseGame.Policy_Welfare_EqualAbilityBill";
        
        internal const string FreeTransport = "BaseGame.Policy_Welfare_FreeTransportation";

        
        internal const string SmallBusinessGrowth = "BaseGame.Situation_Economy_SmallBusiness_Growth";
        
        internal const string LargeBusinessJobs = "BaseGame.Situation_Economy_LargeBusiness_CreateJobs";
        
        internal const string IncreasedTaxSME = "BaseGame.Policy_Economy_IncreasedTaxSME";
        
        internal const string IncreasedTaxCorps = "BaseGame.Policy_Economy_IncreasedTaxCorps";

        
        
        
        
        
        internal const string Corruption = "BaseGame.Situation_Order_Corruption";
        
        internal const string FtzLespia = "BaseGame.Situation_Diplomacy_FTZLespia";
        
        internal const string FtzValgsland = "BaseGame.Situation_Diplomacy_FTZValgsland";

        
        
        
        
        internal const string GroupWelfare = InGameDetailFormat.GroupExtraWelfare;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const string RoadUpkeepLatch = "BaseGame.OI_Dec_RoadUpkeepOn";
        
        internal const string AirshipRevenueLatch = "BaseGame.OI_Dec_AirshipRevenueOn";
        
        internal const string AntitrustFineLatch = "BaseGame.OI_Dec_AntitrustFineOn";

        



        internal const string RoadUpkeepTrigger = "BaseGame.OI_Dec_RoadStep3";
        
        internal const string AirshipRevenueTrigger = "BaseGame.OI_Dec_AirshipStep2";
        
        internal const string AntitrustFineTrigger = "BaseGame.OI_Dec_AntitrustStep2";

        
        internal static string LabelRoadUpkeep => L10n.T("全国高速主干道养护", "National Highway Upkeep");
        
        internal static string LabelAirshipRevenue => L10n.T("大霍尔索德飞艇旅游收入", "Greater Holsord Airship Tourism Revenue");
        
        internal static string LabelAntitrustFine => L10n.T("反垄断罚金与和解金", "Anti-Trust Fines and Settlements");

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        




        internal static string DefaultExtraConditions
        {
            get
            {
                return string.Join("; ", new[]
                {
                    Vat            + "|" + L10n.T("增值税", "VAT") + "|2",
                    TobaccoTax     + "|" + L10n.T("烟草税", "Tobacco Tax") + "|1",
                    AlcoholTax     + "|" + L10n.T("酒精税", "Alcohol Tax") + "|1",
                    LuxuryTax      + "|" + L10n.T("奢侈税", "Luxury Tax") + "|1",
                    Corruption     + "|" + L10n.T("腐败", "Corruption") + "|-1",
                    WorkersRights  + "|" + L10n.T("工人权利", "Workers' Rights") + "|-1|" + GroupWelfare,
                    ChildrenBenefits + "|" + L10n.T("儿童福利", "Child Benefits") + "|-1|" + GroupWelfare,
                    EqualAbility   + "|" + L10n.T("平等能力法", "Equal Ability Act") + "|-1|" + GroupWelfare,
                    FreeTransport  + "|" + L10n.T("公民流动法", "Freedom of Movement Act") + "|-2|" + GroupWelfare,
                    
                    
                    RoadUpkeepLatch    + "|" + LabelRoadUpkeep     + "|-1",
                    AirshipRevenueLatch + "|" + LabelAirshipRevenue + "|1",
                    AntitrustFineLatch  + "|" + LabelAntitrustFine  + "|1"
                });
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        internal const string LatchVat = "BaseGame.OI_TaxOn_VAT";
        internal const string LatchTobacco = "BaseGame.OI_TaxOn_Tobacco";
        internal const string LatchAlcohol = "BaseGame.OI_TaxOn_Alcohol";
        internal const string LatchLuxury = "BaseGame.OI_TaxOn_Luxury";
        internal const string LatchWorkers = "BaseGame.OI_TaxOn_Workers";
        internal const string LatchChildren = "BaseGame.OI_WelfareOn_Children";
        internal const string LatchEqualAbility = "BaseGame.OI_WelfareOn_EqualAbility";
        internal const string LatchFreeTransport = "BaseGame.OI_WelfareOn_FreeTransport";
        internal const string LatchTaxBreakSME = "BaseGame.OI_TaxBreakOn_SME";
        internal const string LatchTaxBreakLarge = "BaseGame.OI_TaxBreakOn_Large";
        internal const string LatchTaxHikeSME = "BaseGame.OI_TaxHikeOn_SME";
        internal const string LatchTaxHikeLarge = "BaseGame.OI_TaxHikeOn_Large";
        internal const string LatchCorruption = "BaseGame.OI_CorruptionOn";
        internal const string LatchFtzLespia = "BaseGame.OI_FtzOn_Lespia";
        internal const string LatchFtzValgsland = "BaseGame.OI_FtzOn_Valgsland";

        internal static readonly EconLatchSpec[] Latches =
        {
            new EconLatchSpec(Vat,             LatchVat,            "A.增值税"),
            new EconLatchSpec(TobaccoTax,      LatchTobacco,        "A.烟草税"),
            new EconLatchSpec(AlcoholTax,      LatchAlcohol,        "A.酒精税"),
            new EconLatchSpec(LuxuryTax,       LatchLuxury,         "A.奢侈税"),
            new EconLatchSpec(WorkersRights,   LatchWorkers,        "A.工人权利"),
            new EconLatchSpec(ChildrenBenefits,LatchChildren,       "A2.儿童福利"),
            new EconLatchSpec(EqualAbility,    LatchEqualAbility,   "A2.平等能力法"),
            new EconLatchSpec(FreeTransport,   LatchFreeTransport,  "A2.公民流动法"),
            new EconLatchSpec(SmallBusinessGrowth, LatchTaxBreakSME,   "B.小企业减税"),
            new EconLatchSpec(LargeBusinessJobs,   LatchTaxBreakLarge, "B.大企业减税"),
            new EconLatchSpec(IncreasedTaxSME,     LatchTaxHikeSME,    "C.中小企业加税"),
            new EconLatchSpec(IncreasedTaxCorps,   LatchTaxHikeLarge,  "C.大企业加税"),
            new EconLatchSpec(Corruption,          LatchCorruption,    "D2.腐败"),
            new EconLatchSpec(FtzLespia,           LatchFtzLespia,     "E2.莱斯皮亚自贸区"),
            new EconLatchSpec(FtzValgsland,        LatchFtzValgsland,  "E2.瓦尔戈斯兰自贸区"),
            
            new EconLatchSpec(RoadUpkeepTrigger,      RoadUpkeepLatch,     "F.高速养护"),
            new EconLatchSpec(AirshipRevenueTrigger,  AirshipRevenueLatch, "F.飞艇收入"),
            new EconLatchSpec(AntitrustFineTrigger,   AntitrustFineLatch,  "F.反垄断罚金")
        };

        
        internal static string[] LatchNames()
        {
            var a = new string[Latches.Length];
            for (int i = 0; i < Latches.Length; i++) a[i] = Latches[i].Latch;
            return a;
        }

        
        internal static string LatchOf(string varName)
        {
            if (string.IsNullOrEmpty(varName)) return null;
            for (int i = 0; i < Latches.Length; i++)
                if (string.Equals(Latches[i].Var, varName, StringComparison.Ordinal))
                    return Latches[i].Latch;
            return null;
        }

        




        internal static bool LatchAllows(string varName, Func<string, bool> isTrue)
        {
            string latch = LatchOf(varName);
            if (string.IsNullOrEmpty(latch)) return true;
            return isTrue != null && isTrue(latch);
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static string LabelSmallBiz => L10n.T("小企业成长", "Small Business Growth");
        internal static string LabelLargeBiz => L10n.T("大企业创造就业", "Large Business Job Creation");
        internal static string LabelHikeSME => L10n.T("中小企业加税", "SME Tax Increase");
        internal static string LabelHikeCorps => L10n.T("大企业加税", "Large Business Tax Increase");
        internal static string LabelFtzLespia => L10n.T("莱斯皮亚自由贸易区", "Lespia Free Trade Zone");
        internal static string LabelFtzValgsland => L10n.T("瓦尔戈斯兰自由贸易区", "Valgsland Free Trade Zone");

        private static EconTierRule[] _tieredRaw;
        private static string _tieredLang;

        

        internal static EconTierRule[] Tiered
        {
            get
            {
                if (_tieredRaw == null || !string.Equals(_tieredLang, L10n.Lang, StringComparison.Ordinal))
                {
                    _tieredRaw = BuildTiered();
                    _tieredLang = L10n.Lang;
                }
                return _tieredRaw;
            }
        }

        private static EconTierRule[] BuildTiered()
        {
            return new[]
            {
            
            
            new EconTierRule("OI_Econ_SmallBiz_Growing", LabelSmallBiz, +2, SmallBusinessGrowth, TierGroupGrowing),
            new EconTierRule("OI_Econ_SmallBiz_Stable",  LabelSmallBiz, +1, SmallBusinessGrowth, TierGroupStable),
            new EconTierRule("OI_Econ_LargeBiz_Growing", LabelLargeBiz, +2, LargeBusinessJobs,   TierGroupGrowing),
            new EconTierRule("OI_Econ_LargeBiz_Stable",  LabelLargeBiz, +1, LargeBusinessJobs,   TierGroupStable),
            
            new EconTierRule("OI_Econ_HikeSME_Stable",   LabelHikeSME,   -1, IncreasedTaxSME,   TierGroupStable),
            new EconTierRule("OI_Econ_HikeSME_Unstable", LabelHikeSME,   -2, IncreasedTaxSME,   TierGroupUnstable),
            new EconTierRule("OI_Econ_HikeSME_Danger",   LabelHikeSME,   -3, IncreasedTaxSME,   TierGroupDanger),
            new EconTierRule("OI_Econ_HikeCorps_Stable", LabelHikeCorps, -1, IncreasedTaxCorps, TierGroupStable),
            new EconTierRule("OI_Econ_HikeCorps_Unstable", LabelHikeCorps, -2, IncreasedTaxCorps, TierGroupUnstable),
            new EconTierRule("OI_Econ_HikeCorps_Danger", LabelHikeCorps, -3, IncreasedTaxCorps, TierGroupDanger),
            
            new EconTierRule("OI_Econ_FtzLespia_Unstable",    LabelFtzLespia,    +1, FtzLespia,    TierGroupUnstable),
            new EconTierRule("OI_Econ_FtzLespia_Stable",      LabelFtzLespia,    +2, FtzLespia,    TierGroupStable),
            new EconTierRule("OI_Econ_FtzLespia_Growing",     LabelFtzLespia,    +3, FtzLespia,    TierGroupGrowing),
            new EconTierRule("OI_Econ_FtzValgsland_Unstable", LabelFtzValgsland, +1, FtzValgsland, TierGroupUnstable),
            new EconTierRule("OI_Econ_FtzValgsland_Stable",   LabelFtzValgsland, +2, FtzValgsland, TierGroupStable),
            new EconTierRule("OI_Econ_FtzValgsland_Growing",  LabelFtzValgsland, +3, FtzValgsland, TierGroupGrowing)
            };
        }

        







        internal static List<PerTurnRule> TieredRules(Func<string, bool> isTrue, bool preview)
        {
            var list = new List<PerTurnRule>();
            if (isTrue == null) return list;

            int tierGroup = ReadTierGroup(isTrue);
            if (tierGroup == TierGroupUnknown) return list;

            for (int i = 0; i < Tiered.Length; i++)
            {
                var def = Tiered[i];
                if (def == null || def.Delta == 0) continue;
                if (def.TierGroup != tierGroup) continue;          
                if (!isTrue(def.Flag)) continue;                    
                if (!preview && !LatchAllows(def.Flag, isTrue)) continue;  

                var r = new PerTurnRule();
                r.Label = def.Label;
                r.Delta = def.Delta;
                r.Group = def.Group;
                list.Add(r);
            }
            return list;
        }

        
        internal static string[] TieredIds()
        {
            var a = new string[Tiered.Length];
            for (int i = 0; i < Tiered.Length; i++) a[i] = Tiered[i].Id;
            return a;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static readonly string[] OneTimeExcludedVars =
        {
            SmallBusinessGrowth,
            LargeBusinessJobs,
            FtzLespia,
            FtzValgsland
        };

        



        internal static bool IsOneTimeExcluded(string varName)
        {
            if (string.IsNullOrEmpty(varName)) return false;
            for (int i = 0; i < OneTimeExcludedVars.Length; i++)
                if (string.Equals(OneTimeExcludedVars[i], varName, StringComparison.Ordinal)) return true;
            return false;
        }

        
        
        
        







        internal static List<EconCfgRule> ParseCfg(string raw)
        {
            var list = new List<EconCfgRule>();
            if (string.IsNullOrEmpty(raw)) return list;

            var parts = raw.Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            for (int p = 0; p < parts.Length; p++)
            {
                var seg = parts[p].Trim();
                if (seg.Length == 0 || seg.StartsWith("#", StringComparison.Ordinal)) continue;
                var f = seg.Split('|');
                if (f.Length < 3) continue;

                var varName = f[0].Trim();
                var label = f[1].Trim();
                int delta;
                if (varName.Length == 0 || !int.TryParse(f[2].Trim(), NumberStyles.Integer,
                                                         CultureInfo.InvariantCulture, out delta)) continue;

                var shown = label.Length > 0 ? label : varName;
                var group = f.Length >= 4 ? f[3].Trim() : "";

                var r = new EconCfgRule();
                r.Var = varName;
                r.Label = shown;
                r.Delta = delta;
                r.Group = group.Length > 0 ? group : KnownGroupForLabel(shown);
                list.Add(r);
            }
            return list;
        }

        



        internal static string KnownGroupForLabel(string label)
        {
            if (string.IsNullOrEmpty(label)) return "";
            if (string.Equals(label, "免费处方药", StringComparison.Ordinal)
                || string.Equals(label, "福利支出", StringComparison.Ordinal)) return GroupWelfare;
            return "";
        }

        
        
        
        















        internal static List<PerTurnRule> Compose(IList<PerTurnRule> legacy, IList<EconCfgRule> cfg,
                                                 Func<string, bool> isTrue, bool preview,
                                                 ICollection<string> legacyVarIds = null)
        {
            var list = new List<PerTurnRule>();
            if (legacy != null)
                for (int i = 0; i < legacy.Count; i++) list.Add(legacy[i]);

            if (cfg != null)
            {
                for (int i = 0; i < cfg.Count; i++)
                {
                    var c = cfg[i];
                    if (c.Delta == 0) continue;
                    if (string.IsNullOrEmpty(c.Var)) continue;
                    
                    if (legacyVarIds != null && legacyVarIds.Contains(c.Var)) continue;
                    if (isTrue == null || !isTrue(c.Var)) continue;
                    
                    if (!preview && !LatchAllows(c.Var, isTrue)) continue;

                    var r = new PerTurnRule();
                    r.Label = c.Label;
                    r.Delta = c.Delta;
                    r.Group = string.IsNullOrEmpty(c.Group) ? KnownGroupForLabel(c.Label) : c.Group;
                    list.Add(r);
                }
            }

            list.AddRange(TieredRules(isTrue, preview));
            return list;
        }

        






        internal static string[] LatchesToTurnOn(Func<string, bool> isTrue)
        {
            if (isTrue == null) return new string[0];
            var add = new List<string>();
            for (int i = 0; i < Latches.Length; i++)
            {
                var s = Latches[i];
                if (s == null || string.IsNullOrEmpty(s.Latch)) continue;
                if (!isTrue(s.Var)) continue;       
                if (isTrue(s.Latch)) continue;      
                if (add.Contains(s.Latch)) continue;
                add.Add(s.Latch);
            }
            return add.ToArray();
        }

        
        internal static string Describe()
        {
            var sb = new StringBuilder();
            sb.Append("cfg ").Append(ParseCfg(DefaultExtraConditions).Count).Append(" 条");
            sb.Append(" · 档位 ").Append(Tiered.Length).Append(" 条");
            sb.Append(" · 起算闩 ").Append(Latches.Length).Append(" 个");
            sb.Append(" · 一次性排除 ").Append(OneTimeExcludedVars.Length).Append(" 条");

            sb.Append(" ｜");
            var cfg = ParseCfg(DefaultExtraConditions);
            for (int i = 0; i < cfg.Count; i++)
            {
                if (i > 0) sb.Append(" ");
                sb.Append(cfg[i].Label).Append(cfg[i].Delta >= 0 ? "+" : "").Append(cfg[i].Delta);
                if (!string.IsNullOrEmpty(cfg[i].Group)) sb.Append("〔").Append(cfg[i].Group).Append("〕");
            }
            sb.Append(" ｜ ");
            for (int i = 0; i < Tiered.Length; i++)
            {
                if (i > 0) sb.Append(" ");
                sb.Append(Tiered[i].Label).Append("/").Append(TierGroupName(Tiered[i].TierGroup))
                  .Append(Tiered[i].Delta >= 0 ? "+" : "").Append(Tiered[i].Delta);
            }
            return sb.ToString();
        }
    }
}
