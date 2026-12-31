

















































using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Oikonomia
{
    
    internal struct TaxBillMoveDef
    {
        
        internal string BillName;
        
        internal string SignedFlag;
        
        internal string DecreeName;
        
        internal int DecreeIndex;
        
        internal string TitleZh;
        
        internal string TitleEn;
        


        internal string Title => L10n.T(TitleZh, TitleEn);
    }

    



    internal static class TaxBillsMoveCore
    {
        
        
        

        
        internal const int BillCount = 3;

        
        internal const int FirstDecreeIndex = 7;

        

        internal const string TobaccoDecreeName = "Decree_OI_Our08";
        internal const string AlcoholDecreeName = "Decree_OI_Our09";
        internal const string LuxuryDecreeName = "Decree_OI_Our10";

        
        
        

        internal const string TobaccoBillName = "Turn08_Bill_TobaccoTax";
        internal const string AlcoholBillName = "Turn09_Bill_AlcoholTax";
        internal const string LuxuryBillName = "Turn09_Bill_LuxuryTax";

        
        internal const string TobaccoSignedFlag = "BaseGame.Bill_Turn08_TobaccoTax_Signed";
        internal const string AlcoholSignedFlag = "BaseGame.Bill_Turn09_AlcoholTax_Signed";
        internal const string LuxurySignedFlag = "BaseGame.Bill_Turn09_LuxuryTax_Signed";

        
        
        

        
        internal static string TobaccoTitle => L10n.T(
            "减少吸烟法",
            "Less Smoke Bill");
        internal static string AlcoholTitle => L10n.T(
            "酒精税法",
            "Alcohol Tax Act");
        internal static string LuxuryTitle => L10n.T(
            "公平奢侈品税法",
            "Fair Luxury Tax Act");

        

        internal static string TobaccoCostText => L10n.T(
            "提供 1 政府预算",
            "Provides 1 Government Budget");
        internal static string AlcoholCostText => L10n.T(
            "提供 1 政府预算",
            "Provides 1 Government Budget");
        internal static string LuxuryCostText => L10n.T(
            "提供 2 政府预算",
            "Provides 2 Government Budget");

        
        
        
        
        
        
        
        
        
        
        

        internal static string TobaccoDescription => L10n.T(
            "议会通过了对 1944 年税收法的修正案，以增加税收并减少普通民众过量的烟草消费。\\n\\n第一节对所有烟草包装征收 10% 的税，而对在国内销售的所有烟草产品征收的税将增加到 30%。\\n\\n第二节将保护本地工业，如果产品出口到其他国家，将给予全额免税。[+1 政府预算]",
            "The assembly passes an amendment to the Tax Bill of 1944 in order to increase tax revenue and reduce the excessive amount of tobacco consumption in the general populace.\\n\\nSection I of the T.B of '44 which had imposed a 10% tax on all tobacco packages, will be increased to 30% on all tobacco products sold in the country.\\n\\nSection II will protect local industries by giving them a full tax exemption if the products are destined for export to other countries.[+1 Government Budget]");

        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static string TobaccoShortDescription => L10n.T(
            "吸烟正给我们的公共医疗系统带来沉重负担，并损害劳动力的长期健康。可以通过一项法令，大幅提高烟草制品的消费税并限制其销售，以遏制吸烟率并增加财政收入。",
            "Smoking is placing a heavy burden on our public healthcare system and harming the long-term health of the workforce.A decree could sharply raise excise duties on tobacco products and restrict their sale, curbing smoking rates and increasing fiscal revenue.");
        internal static string AlcoholShortDescription => L10n.T(
            "过度的酒精消费加剧了社会治安问题与医疗支出。可以通过一项法令，对各类酒精饮料征收额外税费，在抑制酗酒现象的同时增加财政收入。",
            "Excessive alcohol consumption worsens public order problems and drives up medical spending.A decree could impose additional duties on all kinds of alcoholic beverages, curbing heavy drinking while increasing fiscal revenue.");
        internal static string LuxuryShortDescription => L10n.T(
            "社会贫富差距的扩大与高端消费品的过度奢靡正引发民众的不满。可以通过一项法令，对非必需的昂贵奢侈品征收特别附加税，让高收入群体为公共财政承担更多责任。",
            "The widening wealth gap and the excessive extravagance of high-end consumer goods are fuelling public discontent.A decree could levy a special surtax on non-essential luxury goods, making high-income groups bear more of the burden of public finances.");

        internal static string AlcoholDescription => L10n.T(
            "大国民议会提出《酒精税法案》，作为遏制过度饮酒与增加税收的双重措施。\\n\\n第一节规定，对国内销售的所有酒类产品征收 20% 的税。这项措施不仅能通过提高酒类饮料的成本来遏制过度饮酒，还能为政府建立稳定的收入来源。\\n\\n第二节规定，本地生产并用于出口的酒类产品免征上述税收，从而扶持国内产业。这项规定旨在增强本地生产商在国际市场上的竞争力，同时保持减少国内酒精消费的目标。\\n\\n第三节规定，对来自目前尚未对酒类相关商品实施任何贸易管制的国家的外国酒类产品征收 25% 的进口税。该政策旨在为国内生产商营造公平的竞争环境，并增加整体税收收入。[+1 政府预算]",
            "The Grand National Assembly introduces the Alcohol Tax Act (A.T.A.) as a dual measure to curb excessive alcohol consumption and boost tax revenues.\\n\\nSection I of the A.T.A. mandates a 20% tax on all alcohol products sold within the country. This measure serves not only as a deterrent to excessive alcohol consumption by raising the cost of alcoholic beverages but also establishes a consistent source of government revenue.\\n\\nSection II of the A.T.A. promotes domestic industry by making local alcohol production destined for export exempt from the aforementioned taxation. This provision seeks to bolster the competitiveness of local producers in the international market while maintaining the aim of reducing domestic alcohol consumption.\\n\\nSection III of the A.T.A. applies a 25% import tax on foreign alcohol products imported from countries that do not currently have any trade regulations imposed on alcohol-related goods. This policy aims to level the playing field for domestic producers and increase the overall tax revenue.[+1 Government Budget]");

        internal static string LuxuryDescription => L10n.T(
            "为提升税收制度的公平性并增加税收，大国民议会提出《公平奢侈品税法案》。该法案提议对 1949 年《税法》第六部分作出修订。\\n\\n第一节规定，对经济部归类的奢侈品征收 15% 的税率。本法所指的奢侈品包括但不限于珠宝、皮草、跑车、游艇和私人飞机。开征这项税收旨在确保有能力购买此类物品的人按比例为国家财政收入作出贡献。\\n\\n第二节规定征收 10% 的遗产税，适用于购买、出售和财产转让的情形，尤其是在继承的情况下。这项措施旨在促进税收制度的公平，确保重大财富转移适当充实国家财政收入，同时遏制通过继承进行的大规模财富积累。[+2 政府预算]",
            "In an endeavor to enhance the equity of the taxation system and augment tax revenues, the Grand National Assembly introduces the Fair Luxury Tax Act (F.L.T.A.). This act proposes an amendment to Section VI of the Tax Code of 1949.\\n\\nSection I of the F.L.T.A. determines a 15% tax rate on luxury goods, as categorized by the Ministry of Economy. The definition of luxury goods under this act includes, but is not limited to, jewelry, furs, sports cars, yachts, and private planes. The implementation of this tax is intended to ensure that those with the means to purchase such items contribute proportionally to the state's revenue.\\n\\nSection II of the F.L.T.A. establishes a 10% estate tax applicable in situations of purchase, sale, and property transfer, particularly in cases of inheritance. This measure seeks to promote fairness in the tax system, ensuring that significant wealth transfers contribute appropriately to the state's revenue, while also deterring large-scale wealth accumulation through inheritance.[+2 Government Budget]");

        
        
        
        
        
        

        internal const string TobaccoEnact =
            "BaseGame.Bill_Turn08_TobaccoTax_Signed = true;\\n"
            + "BaseGameSupport.Journal_Turn08_LessSmoke_Signed = true;\\n"
            + "BaseGameSupport.News_Turn08_HP_Tobaco_Tax_Signed = true;\\n"
            + "BaseGameSupport.News_Turn08_LT_Tobaco_Tax_Signed = true;\\n"
            + "BaseGame.Policy_Economy_TobaccoTax = true;\\n"
            + "BaseGame.Situation_Welfare_TobaccoConsumptionReduced = true;\\n"
            + "BaseGame.GovernmentBudget += 1;\\n"
            + "BaseGame.Economy -= 1;\\n"
            + "BaseGame.Public_Opinion -= 3;\\n"
            + "BaseGame.Capitalist -= 1;\\n"
            + "BaseGame.SignedBillCount += 1;";

        internal const string AlcoholEnact =
            "BaseGame.Bill_Turn09_AlcoholTax_Signed = true;\\n"
            + "BaseGameSupport.Journal_Turn09_AlcoholTax_Signed = true;\\n"
            + "BaseGameSupport.News_Turn09_HP_AlcoholTax_Signed = true;\\n"
            + "BaseGame.Policy_Economy_AlcoholTax = true;\\n"
            + "BaseGame.Situation_Welfare_AlcoholConsumptionReduced = true;\\n"
            + "BaseGame.GovernmentBudget += 1;\\n"
            + "BaseGame.Economy -= 1;\\n"
            + "BaseGame.Public_Opinion -= 2;\\n"
            + "BaseGame.Capitalist -= 1;\\n"
            + "BaseGame.SignedBillCount += 1;";

        internal const string LuxuryEnact =
            "BaseGame.Bill_Turn09_LuxuryTax_Signed = true;\\n"
            + "BaseGame.Policy_Economy_LuxuryTax = true;\\n"
            + "BaseGame.Situation_Economy_LuxuryPriceIncreased = true;\\n"
            + "BaseGameSupport.Journal_Turn09_LuxuryTax_Signed = true;\\n"
            + "BaseGameSupport.News_Turn09_HP_LuxuryTax_Passed = true;\\n"
            + "BaseGame.GovernmentBudget += 2;\\n"
            + "BaseGame.Economy -= 2;\\n"
            + "BaseGame.Public_Opinion -= 2;\\n"
            + "BaseGame.Malenyevist += 2;\\n"
            + "BaseGame.Capitalist -= 2;\\n"
            + "BaseGame.SignedBillCount += 1;";

        
        
        

        internal static readonly TaxBillMoveDef[] Bills = new TaxBillMoveDef[]
        {
            new TaxBillMoveDef
            {
                BillName = TobaccoBillName,
                SignedFlag = TobaccoSignedFlag,
                DecreeName = TobaccoDecreeName,
                DecreeIndex = FirstDecreeIndex,
                TitleZh = "减少吸烟法",
                TitleEn = "Less Smoke Bill",
            },
            new TaxBillMoveDef
            {
                BillName = AlcoholBillName,
                SignedFlag = AlcoholSignedFlag,
                DecreeName = AlcoholDecreeName,
                DecreeIndex = FirstDecreeIndex + 1,
                TitleZh = "酒精税法",
                TitleEn = "Alcohol Tax Act",
            },
            new TaxBillMoveDef
            {
                BillName = LuxuryBillName,
                SignedFlag = LuxurySignedFlag,
                DecreeName = LuxuryDecreeName,
                DecreeIndex = FirstDecreeIndex + 2,
                TitleZh = "公平奢侈品税法",
                TitleEn = "Fair Luxury Tax Act",
            },
        };

        
        internal static string EnactOf(int i)
        {
            switch (i)
            {
                case 0: return TobaccoEnact;
                case 1: return AlcoholEnact;
                case 2: return LuxuryEnact;
                default: return "";
            }
        }

        
        internal static string DescriptionOf(int i)
        {
            switch (i)
            {
                
                
                case 0: return TobaccoShortDescription;
                case 1: return AlcoholShortDescription;
                case 2: return LuxuryShortDescription;
                default: return "";
            }
        }

        
        internal static string OriginalDescriptionOf(int i)
        {
            switch (i)
            {
                case 0: return TobaccoDescription;
                case 1: return AlcoholDescription;
                case 2: return LuxuryDescription;
                default: return "";
            }
        }

        
        internal static string CostTextOf(int i)
        {
            switch (i)
            {
                case 0: return TobaccoCostText;
                case 1: return AlcoholCostText;
                case 2: return LuxuryCostText;
                default: return "";
            }
        }

        
        internal static int BillIndexOfDecreeIndex(int decreeIndex)
        {
            for (int i = 0; i < Bills.Length; i++)
                if (Bills[i].DecreeIndex == decreeIndex) return i;
            return -1;
        }

        
        internal static int BillIndexOfDecreeName(string decreeName)
        {
            if (string.IsNullOrEmpty(decreeName)) return -1;
            for (int i = 0; i < Bills.Length; i++)
                if (string.Equals(Bills[i].DecreeName, decreeName, StringComparison.Ordinal)) return i;
            return -1;
        }

        
        
        

        




        internal static bool ShouldSuppress(bool readOk, bool signedFlag)
        {
            return readOk && signedFlag;
        }

        







        internal static bool IsEnabled(bool isDone, bool hasCondition, bool conditionTrue)
        {
            return isDone || !hasCondition || conditionTrue;
        }

        




        internal static bool BillWouldAppear(bool inCurrentStepFragments, bool isEnabled, bool isDone)
        {
            return inCurrentStepFragments && isEnabled && !isDone;
        }

        



        internal static void Suppress(ref bool isDone, ref bool inCurrentStepFragments, bool suppress)
        {
            if (!suppress) return;
            isDone = true;            
            inCurrentStepFragments = false;   
        }

        



        internal static bool[] Plan(bool[] readOk, bool[] signedFlag)
        {
            var plan = new bool[BillCount];
            if (readOk == null || signedFlag == null) return plan;
            int n = Math.Min(BillCount, Math.Min(readOk.Length, signedFlag.Length));
            for (int i = 0; i < n; i++) plan[i] = ShouldSuppress(readOk[i], signedFlag[i]);
            return plan;
        }

        
        internal static string Describe(int i, bool readOk, bool signedFlag, bool suppress)
        {
            if (i < 0 || i >= Bills.Length) return "(越界)";
            var sb = new StringBuilder();
            sb.Append("bill=").Append(Bills[i].BillName)
              .Append(" decree=").Append(Bills[i].DecreeName)
              .Append(" flag=").Append(Bills[i].SignedFlag)
              .Append(" 读=").Append(readOk ? (signedFlag ? "真" : "假") : "读不到")
              .Append(" 抑制=").Append(suppress ? "是" : "否");
            return sb.ToString();
        }

        
        internal static string BillNamesCsv()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Bills.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(Bills[i].BillName);
            }
            return sb.ToString();
        }

        
        
        

        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (Bills.Length != BillCount)
                errs.Add("条数=" + Bills.Length + "（应 " + BillCount + "）");

            var billSeen = new HashSet<string>(StringComparer.Ordinal);
            var flagSeen = new HashSet<string>(StringComparer.Ordinal);
            var decreeSeen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < Bills.Length; i++)
            {
                TaxBillMoveDef d = Bills[i];
                if (string.IsNullOrEmpty(d.BillName)) errs.Add("第 " + (i + 1) + " 条 BillName 为空");
                if (string.IsNullOrEmpty(d.SignedFlag)) errs.Add("第 " + (i + 1) + " 条 SignedFlag 为空");
                if (string.IsNullOrEmpty(d.Title)) errs.Add("第 " + (i + 1) + " 条 Title 为空");
                if (!billSeen.Add(d.BillName ?? "")) errs.Add("BillName 重复：" + d.BillName);
                if (!flagSeen.Add(d.SignedFlag ?? "")) errs.Add("SignedFlag 重复：" + d.SignedFlag);
                if (!decreeSeen.Add(d.DecreeName ?? "")) errs.Add("DecreeName 重复：" + d.DecreeName);
                if (d.DecreeIndex != FirstDecreeIndex + i)
                    errs.Add("第 " + (i + 1) + " 条索引=" + d.DecreeIndex + "（应 " + (FirstDecreeIndex + i) + "）");
                
                string wantName = "Decree_OI_Our" + (d.DecreeIndex + 1).ToString("D2", CultureInfo.InvariantCulture);
                if (!string.Equals(d.DecreeName, wantName, StringComparison.Ordinal))
                    errs.Add("第 " + (i + 1) + " 条代号=" + d.DecreeName + "（按索引拼出来应是 " + wantName + "）");
                
                string enact = EnactOf(i);
                string expectFirst = d.SignedFlag + " = true;";
                if (enact.Length == 0 || !enact.StartsWith(expectFirst, StringComparison.Ordinal))
                    errs.Add("第 " + (i + 1) + " 条 Enact 第一行不是 [" + expectFirst + "]："
                        + (enact.Length > 60 ? enact.Substring(0, 60) : enact));
                
                int budget = BudgetDeltaOf(enact);
                string wantCost = "提供 " + budget.ToString(CultureInfo.InvariantCulture) + " 政府预算";
                if (!string.Equals(CostTextOf(i), wantCost, StringComparison.Ordinal))
                    errs.Add("第 " + (i + 1) + " 条费用文案=" + CostTextOf(i) + "（Enact 的预算增量 " + budget
                        + " ⇒ 应 " + wantCost + "）");
                if (budget <= 0) errs.Add("第 " + (i + 1) + " 条预算增量=" + budget + "（这三条都是给预算的）");
                
                if (enact.IndexOf("Veto", StringComparison.Ordinal) >= 0)
                    errs.Add("第 " + (i + 1) + " 条 Enact 含 Veto（总统令面板没有否决动作，只搬 SignVariables）");
                
                
                
                string desc = DescriptionOf(i);
                if (desc.IndexOf('\n') >= 0)
                    errs.Add("第 " + (i + 1) + " 条描述含**真换行** ⇒ 直接拼进 JSON 会把 json 拆坏（应写 \\n 转义）");
                if (desc.IndexOf('"') >= 0)
                    errs.Add("第 " + (i + 1) + " 条描述含 ASCII 双引号 ⇒ 直接拼进 JSON 会把 json 拆坏");
                if (desc.IndexOf("\\n", StringComparison.Ordinal) < 0)
                {
                    
                    
                    
                    
                }
                if (desc.IndexOf("<b>", StringComparison.Ordinal) >= 0
                    || desc.IndexOf("</b>", StringComparison.Ordinal) >= 0)
                    errs.Add("第 " + (i + 1) + " 条描述里还有 <b> 标签（原版法令描述 0 次出现 ⇒ 已裁定去掉）");
                if (enact.IndexOf('\n') >= 0)
                    errs.Add("第 " + (i + 1) + " 条 Enact 含**真换行** ⇒ JSON 会被拆坏（应写 \\n 转义）");
                if (enact.IndexOf('"') >= 0)
                    errs.Add("第 " + (i + 1) + " 条 Enact 含 ASCII 双引号 ⇒ JSON 会被拆坏");
                if (d.Title.IndexOf('"') >= 0 || d.Title.IndexOf('\n') >= 0)
                    errs.Add("第 " + (i + 1) + " 条标题含双引号/真换行 ⇒ JSON 会被拆坏");
                if (CostTextOf(i).IndexOf('"') >= 0 || CostTextOf(i).IndexOf('\n') >= 0)
                    errs.Add("第 " + (i + 1) + " 条费用文案含双引号/真换行 ⇒ JSON 会被拆坏");
            }

            
            for (int i = 0; i < BillCount; i++)
            {
                int idx = FirstDecreeIndex + i;
                if (BillIndexOfDecreeIndex(idx) != i)
                    errs.Add("BillIndexOfDecreeIndex(" + idx + ")=" + BillIndexOfDecreeIndex(idx) + "（应 " + i + "）");
                if (BillIndexOfDecreeName(Bills[i].DecreeName) != i)
                    errs.Add("BillIndexOfDecreeName(" + Bills[i].DecreeName + ")="
                        + BillIndexOfDecreeName(Bills[i].DecreeName) + "（应 " + i + "）");
            }
            if (BillIndexOfDecreeIndex(6) != -1) errs.Add("索引 6 被当成了税收法案");
            if (BillIndexOfDecreeIndex(10) != -1) errs.Add("索引 10 被当成了税收法案");
            if (BillIndexOfDecreeName("Decree_OI_Our07") != -1) errs.Add("Our07 被当成了税收法案");
            if (BillIndexOfDecreeName(null) != -1) errs.Add("null 代号被当成了税收法案");

            
            
            if (ShouldSuppress(false, true)) errs.Add("ShouldSuppress(读不到, 真) 竟为 true（读不到必须不抑制）");
            if (ShouldSuppress(false, false)) errs.Add("ShouldSuppress(读不到, 假) 竟为 true");
            if (ShouldSuppress(true, false)) errs.Add("ShouldSuppress(读到假, …) 竟为 true");
            if (!ShouldSuppress(true, true)) errs.Add("ShouldSuppress(读到真, 真) 竟为 false");
            
            bool appearBefore = BillWouldAppear(true, IsEnabled(false, true, true), false);
            if (!appearBefore) errs.Add("抑制前判据应说「按钮在」（模型写反了）");
            
            bool appearAfter = BillWouldAppear(true, IsEnabled(true, true, true), true);
            if (appearAfter) errs.Add("抑制后判据应说「按钮不在」（模型写反了）");
            
            bool appearAfterS2 = BillWouldAppear(false, IsEnabled(false, true, true), false);
            if (appearAfterS2) errs.Add("摘名之后判据应说「按钮不在」");
            
            if (!IsEnabled(true, true, false))
                errs.Add("IsEnabled(IsDone=true, 条件为假) 应为 true（IL 就是这么写的）");
            if (!IsEnabled(false, false, false))
                errs.Add("IsEnabled(空条件) 应为 true（IL：IsNullOrEmpty ⇒ return true）");
            
            bool d0 = false, f0 = true;
            Suppress(ref d0, ref f0, true);
            if (!d0 || f0) errs.Add("Suppress(true) 之后应为 IsDone=真 / Fragments 无此名");
            bool d1 = false, f1 = true;
            Suppress(ref d1, ref f1, false);
            if (d1 || !f1) errs.Add("Suppress(false) 不该动任何东西");
            
            bool d2 = false, f2 = true;
            Suppress(ref d2, ref f2, true);
            bool d2b = d2, f2b = f2;
            Suppress(ref d2, ref f2, true);
            if (d2 != d2b || f2 != f2b) errs.Add("Suppress 不幂等");
            
            bool[] plan = Plan(new[] { true, true, false }, new[] { true, false, true });
            if (plan.Length != BillCount) errs.Add("Plan 返回长度=" + plan.Length + "（应 " + BillCount + "）");
            else if (!(plan[0] && !plan[1] && !plan[2]))
                errs.Add("Plan 三态混合结果不对：" + (plan[0] ? "T" : "F") + (plan[1] ? "T" : "F")
                    + (plan[2] ? "T" : "F") + "（应 TFF）");
            bool[] planNull = Plan(null, null);
            if (planNull.Length != BillCount) errs.Add("Plan(null) 返回长度=" + planNull.Length);
            for (int i = 0; i < planNull.Length; i++)
                if (planNull[i]) errs.Add("Plan(null) 第 " + (i + 1) + " 条竟为 true");

            return errs;
        }

        
        internal static int BudgetDeltaOf(string enact)
        {
            const string key = "BaseGame.GovernmentBudget +=";
            if (string.IsNullOrEmpty(enact)) return 0;
            int i = enact.IndexOf(key, StringComparison.Ordinal);
            if (i < 0) return 0;
            i += key.Length;
            while (i < enact.Length && (enact[i] == ' ' || enact[i] == '\t')) i++;
            int start = i;
            while (i < enact.Length && enact[i] >= '0' && enact[i] <= '9') i++;
            if (i == start) return 0;
            int v;
            return int.TryParse(enact.Substring(start, i - start), NumberStyles.None,
                CultureInfo.InvariantCulture, out v) ? v : 0;
        }
    }
}
