
































































using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using BepInEx.Logging;
using Suzerain.Shared;

namespace Oikonomia
{
    
    internal static class PillarPolicies
    {
        
        
        

        




        internal const string Root = "PoliciesDataJson";

        
        internal const string EntityPath = "Sordland/Policies";

        
        internal const string OverviewCategory = "Economy";

        



        internal const string PolicyHigh = "0x01000046";

        
        internal const string NamePrefix = "Economy_RegionalInvestment_Pillar_";

        
        
        

        





        internal sealed class PolicyRow
        {
            
            public string RegionKey;
        }

        





        internal static readonly PolicyRow[] Rows =
        {
            new PolicyRow { RegionKey = "GreaterHolsord" },
            new PolicyRow { RegionKey = "Nargis" },
            new PolicyRow { RegionKey = "Gelsland" },
        };

        
        internal static string NameFor(string regionKey) { return NamePrefix + regionKey; }

        




        internal static string VariableFor(string regionKey) { return "BaseGame.Policy_" + NameFor(regionKey); }

        




        internal static string TitleFor(string regionKey)
        {
            var label = Regions214.LabelFor(regionKey);
            return L10n.T("对" + label + "的投资", "Investment in " + label);
        }

        






        internal static string DescriptionFor(string regionKey)
        {
            switch (regionKey)
            {
                case "GreaterHolsord":
                    return L10n.T("为把大霍尔索德建成三大经济支柱地区中的核心工业与金融枢纽，一项针对该地区的重大投资计划已经启动，",
                                  "To establish Greater Holsord as the core industrial and financial hub among the three economic pillar regions, a major investment program has been launched for the area,")
                         + L10n.T("为当地企业和市政当局提供了大量资金。这一举措旨在以霍尔索德为支点带动周边产业，鼓励私人投资，",
                                  " providing substantial funding to local enterprises and municipal authorities. The measure aims to use Holsord as a fulcrum to drive surrounding industries, encourage private investment,")
                         + L10n.T("创造就业与商业机会，从而让增长辐射至全国其他地区。",
                                  " and create jobs and business opportunities, so that growth radiates to the rest of the country.");
                case "Nargis":
                    return L10n.T("为提振纳尔吉斯地区的经济，一项重大投资计划已经启动，为当地企业和市政当局提供了大量资金。",
                                  "To revive the economy of the Nargis region, a major investment program has been launched, providing substantial funding to local enterprises and municipal authorities.")
                         + L10n.T("该计划旨在改善当地的营商环境、吸引外部投资，并向有流动性问题的企业提供资金支持，",
                                  "The program aims to improve the local business environment, attract outside investment, and offer liquidity support to firms in difficulties,")
                         + L10n.T("从而让其产业优势能够协同周边地区，加快走出经济衰退。",
                                  " so that its industrial strengths can work with the surrounding regions and end the recession sooner.");
                case "Gelsland":
                    return L10n.T("为巩固盖尔斯兰作为三大经济支柱地区之一的地位，一项重大投资计划已经启动，为当地企业和市政当局提供了大量资金。",
                                  "To consolidate Gelsland's standing as one of the three economic pillar regions, a major investment program has been launched, providing substantial funding to local enterprises and municipal authorities.")
                         + L10n.T("这一举措旨在推动当地产业升级、鼓励创新与创业，并借由该地区的产出带动全国经济复苏。",
                                  "The measure aims to upgrade local industry, encourage innovation and entrepreneurship, and use the region's output to drive the national economic recovery.");
                default:
                    return "";
            }
        }

        
        internal static string Marker { get { return NameFor(Rows[0].RegionKey); } }

        
        
        

        




        internal static string IdFor(string nameInDatabase)
        {
            var sharedId = EntityIds.For("policy", nameInDatabase, 0);
            if (!DecisionContract.IsValidId(sharedId))
                throw new InvalidOperationException(
                    "PillarPolicies: EntityIds.For 返回了非 18 位 hex 的 Id '" + (sharedId ?? "(null)")
                    + "' —— 共享层契约被破坏，拒绝生成。");
            var id = PolicyHigh + sharedId.Substring(10);      
            if (!DecisionContract.IsValidId(id))
                throw new InvalidOperationException("PillarPolicies: 合成后的 Id '" + id + "' 不满足 ^0x[0-9A-Fa-f]{16}$。");
            if (DecisionContract.ContainsModMarker(id))
                throw new InvalidOperationException("PillarPolicies: Id '" + id + "' 含 MOD 标记。");
            return id;
        }

        
        
        

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   
            WriteIndented = false
        };

        
        internal static string Element(PolicyRow row)
        {
            if (row == null) throw new ArgumentNullException("row");
            var name = NameFor(row.RegionKey);
            
            
            
            var o = new
            {
                Id = IdFor(name),
                Path = EntityPath,
                IsWIP = false,                       
                Notes = "",
                NameInDatabase = name,
                TagsProperties = new { Tags = "" },
                PolicyProperties = new
                {
                    Title = TitleFor(row.RegionKey),
                    Description = DescriptionFor(row.RegionKey),
                    IsEnabledVariable = VariableFor(row.RegionKey),
                    IsNotificationActive = false
                },
                AppBundleProperties = new { StoryPacks = StoryPackPolicy.BuildMainList().ToArray() },
                OverviewCategoryProperties = new { OverviewCategoryString = OverviewCategory }
            };
            return JsonSerializer.Serialize(o, Options);
        }

        






        internal static string BuildItems()
        {
            if (!Injectable) return "[]";
            return BuildItemsCore();
        }

        
        internal static string BuildItemsCore()
        {
            var parts = new List<string>(Rows.Length);
            for (int i = 0; i < Rows.Length; i++) parts.Add(Element(Rows[i]));
            return "[" + string.Join(",", parts.ToArray()) + "]";
        }

        
        
        

        
        private static bool On { get { return EconomyConfig.PillarInvestmentOn; } }

        






        internal static bool Injectable
        {
            get
            {
                if (!On) return false;
                if (!PillarInvestment.EmitsPolicyFlag) return false;
                return SelfCheck().Count == 0;
            }
        }

        private static bool _loggedSkip;

        
        internal static void LogSkipReasonOnce(ManualLogSource log)
        {
            if (_loggedSkip || Injectable) return;
            _loggedSkip = true;
            if (log == null) return;
            if (!On)
            {
                log.LogWarning("[OI][pillar][policy] 关闭（cfg [NewRegions] PillarInvestment=false）⇒ 政策条目零字节");
                return;
            }
            if (!PillarInvestment.EmitsPolicyFlag)
            {
                log.LogWarning("[OI][pillar][policy] 关闭：当前 EmitFlags=" + PillarInvestment.EmitFlagsNow
                         + " 不写 Policy_ 旗标 ⇒ 条目即使注入也永远不亮（死内容）⇒ 不注入。"
                         + "改成 PolicyOnly（或 AllFour）即自动恢复");
                return;
            }
            var errs = SelfCheck();
            log.LogError("[OI][pillar][policy] ✘ 自证未过（" + errs.Count + " 条）⇒ 拒绝注入政策表: "
                      + string.Join(" | ", errs.ToArray()));
        }

        
        
        
        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (!On) return errs;                       

            const string tag = "pillar[policy]";

            
            if (Rows.Length != 3) errs.Add(tag + " P1 条目数=" + Rows.Length + "（期望 3）");
            var expectOrder = new[] { "GreaterHolsord", "Nargis", "Gelsland" };
            for (int i = 0; i < Rows.Length && i < 3; i++)
                if (!string.Equals(Rows[i].RegionKey, expectOrder[i], StringComparison.Ordinal))
                    errs.Add(tag + " P1 顺序错：Rows[" + i + "].RegionKey='" + Rows[i].RegionKey
                             + "'，人类文案顺序是 '" + expectOrder[i] + "'");

            
            for (int i = 0; i < Rows.Length; i++)
                if (Array.IndexOf(Regions214.RegionKeys, Rows[i].RegionKey) < 0)
                    errs.Add(tag + " P2 未知地区键 '" + Rows[i].RegionKey + "'（Regions214.RegionKeys="
                             + string.Join(",", Regions214.RegionKeys) + "）");

            if (errs.Count > 0) return errs;            

            for (int i = 0; i < Rows.Length; i++)
            {
                var key = Rows[i].RegionKey;
                var name = NameFor(key);

                
                var want = PillarInvestment.PolicyFlag(key);
                if (!string.Equals(VariableFor(key), want, StringComparison.Ordinal))
                    errs.Add(tag + " P3 「" + name + "」开关变量='" + VariableFor(key)
                             + "'，但选项指令要写的是 '" + want + "' ⇒ 条目永远不会亮（静默失效）");

                
                
                
                
                
                var t = TitleFor(key);
                var labZh = Regions214.LabelFor(key);
                if (t.IndexOf(labZh, StringComparison.Ordinal) < 0)
                    errs.Add(tag + " P4 标题错位：'" + t + "'（Regions214 里该键的标签是 '"
                             + labZh + "'）");
                
                if (L10n.Lang != "en" && t.IndexOf("地区", StringComparison.Ordinal) >= 0)
                    errs.Add(tag + " P4 标题不应含「地区」后缀（原版形态是「对阿格兰的投资」，不是「对…地区的投资」）：'" + t + "'");

                
                
                
                
                
                
                

                
                string id;
                try { id = IdFor(name); }
                catch (Exception ex) { errs.Add(tag + " P7 IdFor 抛异常：" + ex.Message); id = null; }
                if (id != null)
                {
                    if (!DecisionContract.IsValidId(id))
                        errs.Add(tag + " P7 Id='" + id + "' 不是 ^0x[0-9A-Fa-f]{16}$");
                    else if (!string.Equals(id.Substring(0, 10), PolicyHigh, StringComparison.OrdinalIgnoreCase))
                        errs.Add(tag + " P7 Id='" + id + "' 的高 8 位不是政策表实测前缀 " + PolicyHigh);
                    for (int j = 0; j < i; j++)
                        if (string.Equals(id, IdFor(NameFor(Rows[j].RegionKey)), StringComparison.OrdinalIgnoreCase))
                            errs.Add(tag + " P7 Id 重复：'" + id + "' 与 Rows[" + j + "] 相同");
                }

                
                var desc = DescriptionFor(key);
                if (string.IsNullOrEmpty(desc)) errs.Add(tag + " P8 「" + name + "」描述为空");
                if (desc.IndexOf('{') >= 0 || desc.IndexOf('}') >= 0)
                    errs.Add(tag + " P8 「" + name + "」描述含 `{`/`}` —— ToVariableFormatted 会当成 Lua 变量占位");
            }

            
            try
            {
                var items = BuildItemsCore();
                var n = RootJson.ItemCount(items);
                if (n != Rows.Length)
                    errs.Add(tag + " P9 ItemCount=" + n + "（期望 " + Rows.Length + "）");
                var root = "{\"items\":" + items + "}";
                if (!RootJson.IsWellFormed(root))
                    errs.Add(tag + " P9 产出的根 JSON 不是合法对象（AppendItems 会拒收）");
                if (RootJson.HasNestedPayload(items))
                    errs.Add(tag + " P9 产出是嵌套数组形态（0.2.0 事故形态，AppendItems 会抛）");
                
                var first = TitleFor(Rows[0].RegionKey);
                if (items.IndexOf(first, StringComparison.Ordinal) < 0)
                    errs.Add(tag + " P9 产出里找不到逐字中文标题 '" + first + "'（编码器把中文转义了？）");
            }
            catch (Exception ex) { errs.Add(tag + " P9 序列化抛异常：" + ex.GetType().Name + " — " + ex.Message); }

            return errs;
        }

        
















        internal static List<string> RegistrationIssues()
        {
            var bad = new List<string>();
            if (!On || !PillarInvestment.EmitsPolicyFlag) return bad;

            var emitted = PillarInvestment.EmittedFlagNames();
            for (int i = 0; i < Rows.Length; i++)
            {
                var key = Rows[i].RegionKey;
                if (emitted.IndexOf(VariableFor(key)) < 0)
                    bad.Add("P5「" + TitleFor(key) + "」的开关变量不在 EmittedFlagNames() 里");

                var row = Array.Find(PillarInvestment.Rows,
                                     r => string.Equals(r.RegionKey, key, StringComparison.Ordinal));
                if (row == null) { bad.Add("P6 在 PillarInvestment.Rows 里找不到地区键 '" + key + "'"); continue; }

                
                var instr = PillarInvestment.InstructionFor(row);
                var line = PillarInvestment.FlagStatement(VariableFor(key));
                if (instr == null || instr.IndexOf(line, StringComparison.Ordinal) < 0)
                    bad.Add("P6「" + TitleFor(key) + "」的选项指令里没有 '" + line
                            + "'（旗标行必须无条件写进指令；出现这句说明 EmitFlags/策略与政策表不一致）");
            }
            return bad;
        }
    }
}
