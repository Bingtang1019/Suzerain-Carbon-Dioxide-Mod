using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using Suzerain.Shared;

namespace Oikonomia
{
    


























    internal static class SituationInject
    {
        
        internal const string Root = "SituationsDataJson";

        internal const string BusOwner = "Oikonomia.SituationInject";

        

        private const int BusPrioInject = 130;

        
        private const int BusPrioProbe = 110;

        

        
        private sealed class SituationDef
        {
            public string NameInDb;      
            public string Title;         
            public string EnabledVar;    
            public string Severity;      
            public string Description;   
        }

        private static readonly SituationDef[] Defs = {
            new SituationDef {
                NameInDb   = "Economy_ModernHydroelectricTechnology",
                Title      = "现代水力发电技术",
                EnabledVar = "BaseGame.Situation_Economy_ModernHydroelectricTechnology",
                Severity   = "Low",
                Description =
                    "索尔大坝建成于三十多年前，并以索德兰共和国第二任总统 塔昆·索尔 为名，长期是全国最大的水力发电源。然而，随着设施老化，维护乏善，近些年效率已明显落后于国际相近规模水库的平均发电量。\n\n通过更换水轮机转轮、重做定子绕组、加装数字化励磁与远程调度系统，并在坝体下游增设一座小型调峰厂房。索尔大坝已重新成为全国电网的骨干电源。"
            },
            new SituationDef {
                NameInDb   = "Economy_DiverseAgriculture",
                Title      = "多样化农业",
                EnabledVar = "BaseGame.Situation_Economy_DiverseAgriculture",
                Severity   = "Low",
                Description =
                    "由于索德兰政府对于本国农业的明智投资，索德兰因历史遗留问题所导致的整体长期单一的作物结构正转向更有价值的经济作物。多种作物并行的种植结构让农村收入来源更分散，长期遭受忽视的农民群体正重新建立起对当前政府的信任。"
            },
            new SituationDef {
                NameInDb   = "Economy_SelfSufficiencyAgriculture",
                Title      = "自给导向农业",
                EnabledVar = "BaseGame.Situation_Economy_SelfSufficiencyAgriculture",
                Severity   = "Medium",
                Description =
                    "内战所致的凋敝、索德兰在国际上的孤立态度、工业化所需的原始积累……乃至于塔昆·索尔本人所代表的统一索德兰党长期对农民群体的忽视，共同导致了索德兰共和国的作物结构长期以来仅以粮食作物为主，仅有少数大地主略有能力对经济作物加以投资。由于埃尔瓦德·阿方索的财政保守政策与移民法规的放宽，种植结构高度单一的问题终于显现出其弊端：农村地区带给地方政府的财政负担逐年增长，青壮年持续外流。\n\n然而不可否认的是，这的确保证了索德兰在三十年间能够凭借本国的粮食喂饱本国的人民。"
            },
            new SituationDef {
                NameInDb   = "Economy_SordishAgriculturalExports",
                Title      = "受欢迎的索德兰特色农副产品",
                EnabledVar = "BaseGame.Situation_Economy_SordishAgriculturalExports",
                Severity   = "Low",
                Description =
                    "贝吉亚的烟叶能同韦伦相媲美，棉纺原料大量出口到阿格诺利亚、瓦尔戈斯兰乃至于全球各地，甚至被偷偷走私到伦堡，连出口的花生油都在里齐亚王国变成了街头小吃：弗莱德瓦莱罗。索德兰的农业禀赋从未体现得如此淋漓尽致。"
            },

            
            
            
            
            
            
            
            new SituationDef {
                NameInDb   = "Economy_IntegratedCircuitComputers",
                Title      = "集成电路计算机",
                EnabledVar = "BaseGame.Situation_Economy_IntegratedCircuitComputers",
                Severity   = "Low",
                Description =
                    "晶体管计算机技术固然成熟可靠，但对索德兰来说已经过时。高纯度硅、晶圆制造、封装测试……世界第一台指令集可兼容的通用计算机就在这里。\n\n显然，索德兰正将未来握至手中。"
            },
            new SituationDef {
                NameInDb   = "Economy_SordishAutomobilesWorldRenowned",
                Title      = "索德兰汽车享誉全球",
                EnabledVar = "BaseGame.Situation_Economy_SordishAutomobilesWorldRenowned",
                Severity   = "Low",
                Description =
                    "汽车工业的扩张让索德兰制造的整车第一次大规模驶出本国。莱斯皮亚与阿格诺利亚的经销商主动上门谈代理，连一向挑剔的康塔纳媒体也给了正面评价。\n\n索德兰的车型以结实、耐寒、维修便宜著称——它们跑在东梅尔科帕的碎石路上，也跑在韦伦的雪线之上。\n\n出口订单已经排到了两年以后。"
            },
            new SituationDef {
                NameInDb   = "Economy_HighValueProcessedFoodExports",
                Title      = "高净值加工食品出口",
                EnabledVar = "BaseGame.Situation_Economy_HighValueProcessedFoodExports",
                Severity   = "Low",
                Description =
                    "索德兰的加工食品工业正在国际上成为引人注目的明星产业。由扎贝拉底料汤、速冻斯瓦布里等构成的“电视晚餐”在远销海外、为国内带来巨额利润的同时，也输出了现代“索德兰式生活方式”的理念。\n\n受此影响，投资者也开始重视基础农业作为加工食品上游产业的重要意义，这或将为索德兰的广大农村带来新的机遇，让城乡居民的生活水平都能共同提升。"
            },
            new SituationDef {
                NameInDb   = "Economy_VariableRotorHelicopters",
                Title      = "可变旋翼直升机",
                EnabledVar = "BaseGame.Situation_Economy_VariableRotorHelicopters",
                Severity   = "Low",
                Description =
                    "最近对航空动力与旋翼系统的投资明显提高了军事工业的制造水平。桨毂与旋翼叶片的加工精度更加稳定，配备的变距机构与主减速器也更加可靠耐用，这些变化让广大陆航飞行员与地面机务人员受益匪浅。此举有效缩小了国产直升机与进口机型之间的性能差距，使更多部队能够享受到一机多型带来的调度便利。随着高原与海上飞行包线的扩展，陆军的垂直投送能力与边境巡逻效率正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_ElectronicFuelInjection",
                Title      = "电控燃油喷射系统",
                EnabledVar = "BaseGame.Situation_Economy_ElectronicFuelInjection",
                Severity   = "Low",
                Description =
                    "最近对本土汽车动力系统的投资明显提高了机械工业的制造水平。发动机舱内的运行更加平稳安静，配备的电子传感器与微型喷油嘴也更加精密高效，这些变化让广大长途司机和普通车主受益匪浅。此举有效缩小了国产汽车与进口车之间的性能差距，使更多人能够享受到平顺且强劲的驾驶体验。随着车辆燃烧效率的改善，全国的燃油消耗率与城市的空气清洁度正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_ElectricVehicles",
                Title      = "电动汽车",
                EnabledVar = "BaseGame.Situation_Economy_ElectricVehicles",
                Severity   = "Low",
                Description =
                    "在索德兰电子业与汽车制造业日新月异的发展下，企业间的竞争愈发激烈。电动汽车正是从中涌现并脱颖而出，为全国所关注的其中一支技术分支。\n\n他们宣称：这种新的交通工具里程稳定、异味极小、租赁成本可控制。尽管当前实际可用场所仍然非常有限，然而在其铺天盖地的广告中，人们仿佛也看到了“全面电气化”的未来。"
            },
            new SituationDef {
                NameInDb   = "Economy_CooledInfraredFocalPlaneArray",
                Title      = "制冷型红外焦平面阵列",
                EnabledVar = "BaseGame.Situation_Economy_CooledInfraredFocalPlaneArray",
                Severity   = "Low",
                Description =
                    "最近对电子工业与光学器件的投资明显提高了红外探测领域的制造水平。探测器芯片的像元尺寸更加精细，配备的杜瓦瓶与微型制冷机也更加轻便可靠，这些变化让广大一线部队与电力巡检人员受益匪浅。此举有效缩小了国产热像设备与进口产品之间的成像差距，使更多单位能够享受到夜间与烟尘环境下持续观察的能力。随着读出电路与封装工艺的成熟，国产热像仪的良品率与使用寿命正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_InfraredImagingSights",
                Title      = "红外线成像瞄准系统",
                EnabledVar = "BaseGame.Situation_Economy_InfraredImagingSights",
                Severity   = "Low",
                Description =
                    "最近对单兵夜视装备的投资明显提高了轻武器的作战效能。瞄准具的密封与减振更加可靠，配备的红外机芯与电源组件也更加轻便耐用，这些变化让广大步兵班与装甲车组受益匪浅。此举有效缩小了国产瞄准具与进口产品之间的重量差距，使更多一线单位能够享受到夜间先敌发现、先敌射击的优势。随着夜间训练课目的普及，部队的全天候作战能力与夜战生存率正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_HydroponicAgriculture",
                Title      = "水培农业技术",
                EnabledVar = "BaseGame.Situation_Economy_HydroponicAgriculture",
                Severity   = "Low",
                Description =
                    "最近针对水培农业技术的引进与投资显著提高了国家的农业生产效率。配备现代化营养液循环系统和气候控制设备的温室设施拔地而起，这些集约化、无土栽培的新型农场让缺乏传统耕地的地区受益匪浅。此举有效的加强了我国的粮食安全，使更多的人能够享受到农业发展的便利。随着农业生产条件的改善，农产品的全年稳定供应率正持续上升，并为国家的经济复苏注入了新的活力。"
            },
            new SituationDef {
                NameInDb   = "Economy_TankEngine2100Horsepower",
                Title      = "2100马力坦克发动机",
                EnabledVar = "BaseGame.Situation_Economy_TankEngine2100Horsepower",
                Severity   = "Low",
                Description =
                    "最近对动力机械与精密加工的投资明显提高了重型装备的制造水平。缸体与曲轴的铸造工艺更加成熟，配备的高压共轨与涡轮增压系统也更加精密高效，这些变化让广大装甲部队与维修保障单位受益匪浅。此举有效缩小了国产坦克与进口主战坦克之间的机动差距，使更多合成旅能够享受到更厚装甲与更强防护带来的生存优势。随着传动与散热系统的改善，陆军的重装突击能力与战场通过性正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_AdvancedAttackHelicopters",
                Title      = "先进武装直升机",
                EnabledVar = "BaseGame.Situation_Economy_AdvancedAttackHelicopters",
                Severity   = "Low",
                Description =
                    "最近的装备升级明显提高了武装部队的立体突击与反装甲能力。前线部队列装的新一代武装直升机拥有更加坚固的装甲防护，配备的先进火控系统与反坦克导弹也更加精准致命，这些变化让身处交火一线的地面机械化步兵受益匪浅。此举有效夺取了低空火力压制的优势，使更多士兵能够在高烈度冲突中获得及时且强大的近距离空中支援。随着陆空协同战术的日益成熟，我国军队的威慑力与前线官兵的作战士气正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_MechanizedAgriculture",
                Title      = "机械化农业",
                EnabledVar = "BaseGame.Situation_Economy_MechanizedAgriculture",
                Severity   = "Low",
                Description =
                    "随着全国层面的自发机械化如火如荼，不仅加强了我国的农业安全与粮食安全，还促进了农村地区的整体经济发展和农业产出的增加，进而刺激经济，提高出口潜力。"
            },
            new SituationDef {
                NameInDb   = "Economy_CheapQualityAgriculturalMachinery",
                Title      = "农用机械物美价廉",
                EnabledVar = "BaseGame.Situation_Economy_CheapQualityAgriculturalMachinery",
                Severity   = "Low",
                Description =
                    "最近对农用机械制造与流通环节的优化明显提高了农业的生产效率。此举有效降低了农业生产的门槛与人工成本，使更多人能够享受到现代化农业技术带来的便利。随着农机普及程度的提高，全国农业的粮食综合产量和农民家庭的实际收入正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_LogisticsStandardsEnviedByAttaches",
                Title      = "令外国武官艳羡的后勤标准",
                EnabledVar = "BaseGame.Situation_Economy_LogisticsStandardsEnviedByAttaches",
                Severity   = "Low",
                Description =
                    "最近对武装部队后勤体系的深度整合明显提高了军队的持续作战与保障能力。前线补给站与野战医院的物资储备更加充沛，配备的现代化运输调度系统也让军事物流网络运转得更为高效，甚至连驻索德兰的外国武官在观摩后也对其高度标准化的配给与响应速度艳羡不已。这些变化让身处边境前线的基层士兵受益匪浅。此举有效消除了长期困扰军方的物资短缺与腐败损耗问题，使更多将士能够及时获得高质量的装备维护、医疗救治与热食供应。随着后勤保障标准的全面升级，武装部队的士气、凝聚力以及整体战备完好率正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_InternationalLogisticsOrders",
                Title      = "来自各国的后勤物资订单",
                EnabledVar = "BaseGame.Situation_Economy_InternationalLogisticsOrders",
                Severity   = "Low",
                Description =
                    "从铝箔真空的单兵作战军粮到军用机械化装备兼容模块，索德兰的后勤物资以其卓越的适配性与供应可靠性而得到了多国青睐。这在加强多边经贸合作的同时，也给国际上的不结盟或中立国家提供了去意识形态化的第四种选择。"
            },
            new SituationDef {
                NameInDb   = "Economy_ProsperousConsumerElectronics",
                Title      = "繁荣的消费电子业",
                EnabledVar = "BaseGame.Situation_Economy_ProsperousConsumerElectronics",
                Severity   = "Low",
                Description =
                    "最近对电子制造与研发部门的投资明显提高了国家的工业现代化水平。本土工厂的自动化装配线更加高效，配备的精密仪器和半导体制造设备也更加完善，这些变化让广大城市居民和本土科技企业受益匪浅。此举有效降低了国家对进口电子产品的依赖，使更多家庭能够以亲民的价格享受到收音机、电视机等现代家用电器。随着本土科技产业链的日益成熟，索德兰的高附加值产品出口率与全社会的通讯信息化进程正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_SordishBrandedCars",
                Title      = "索德兰系汽车",
                EnabledVar = "BaseGame.Situation_Economy_SordishBrandedCars",
                Severity   = "Low",
                Description =
                    "最近对本土汽车制造业的扶持投资明显提升了国家的工业现代化水平。生产线得到了全面升级，本土化零部件的供应链也变得更加完善，这些变化让广大产业工人和购车家庭受益匪浅。此举创造大量就业岗位并有效的拉动了内需，使更多普通民众能够以可负担的价格拥有属于自己的现代交通工具。随着车辆耐用性和燃油效率的改善，国内的物流运输速度与民众的出行便利度正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_ShoppingBasketProgram",
                Title      = "菜篮子工程",
                EnabledVar = "BaseGame.Situation_Economy_ShoppingBasketProgram",
                Severity   = "Low",
                Description =
                    "随着经济的高速发展与农副产品产出量的爆炸性增长，市场生鲜供应更加充沛且多元。这些变化让城镇消费者和周边农户受益匪浅。此举有效平抑了通货膨胀带来的食品价格波动，使工薪家庭能够以合理的开销获得更丰富的营养，同时也盘活了农村的商品化农业。随着副食品供应体系的完善，城乡居民的生活质量与整体健康状况正稳步上升。"
            },
            new SituationDef {
                NameInDb   = "Economy_NarrowedUrbanRuralIncomeGap",
                Title      = "城乡收入差距缩小",
                EnabledVar = "BaseGame.Situation_Economy_NarrowedUrbanRuralIncomeGap",
                Severity   = "Low",
                Description =
                    "得益于显著的公共投资与乡村产业的快速发展，索德兰的城乡收入差距正在以前所未有的速度缩小。这不仅体现索德兰的社会正在变得更加公平稳定，同时也将进一步扩大内需、提升劳动力素质、减少城乡差距带来的扭曲从而优化资源配置，为未来经济的稳健增长奠定了良好的基础。"
            },
            new SituationDef {
                
                NameInDb   = "Economy_EveryoneArmedNoChaos",
                Title      = "人人有枪，他才不乱",
                EnabledVar = "BaseGame.Situation_Economy_EveryoneArmedNoChaos",
                Severity   = "Medium",
                Description =
                    "在法律方面解禁后，由于军事工业在产能上的扩张，索德兰持枪率在短时间内大大提升。尽管相关企业的高管声称这极大有利于打击先前不断抬头的犯罪率趋势，然而内政部所处理的过失杀人案件的增长幅度迅速压过了入室抢劫或盗窃的下降幅度。至少，这些企业的财报变得喜人，并随之带来经济增长的机会。"
            },
            new SituationDef {
                NameInDb   = "Economy_Nargis_EconomicDownturn",
                Title      = "纳尔吉斯：门户以外",
                EnabledVar = "BaseGame.Situation_Economy_Nargis_EconomicDownturn",
                Severity   = "High",
                Description =
                    "纳尔吉斯的首府拉查文是索德兰的经济中枢，它的港口和交易所内充斥着纸醉金迷的气息。然而除了拉查文以外的几乎所有地区则因交通闭塞、投资匮乏而贫困潦倒。停电频发、帮派横行，丰富的油气资源在缺乏安全环境的情况下被大企业无分国营私营而默契的共同无情剥削着，只留下千疮百孔的地貌和千疮百孔的人。"
            },
            new SituationDef {
                NameInDb   = "Economy_Nargis_EconomicStabilisation",
                Title      = "纳尔吉斯：经济稳定",
                EnabledVar = "BaseGame.Situation_Economy_Nargis_EconomicStabilisation",
                Severity   = "Medium",
                Description =
                    "在政府的引导下，大量投资越过港口的边界，流向长期被忽视的西南部。然而，纳尔吉斯的经济依旧高度依赖港口贸易，急剧增加的工业人口给当地的基础设施和公共服务造成沉重压力，城乡之间的差距远非短期内可以弥合。"
            },
            new SituationDef {
                NameInDb   = "Economy_Nargis_EconomicBoom",
                Title      = "纳尔吉斯：共赴繁荣",
                EnabledVar = "BaseGame.Situation_Economy_Nargis_EconomicBoom",
                Severity   = "Low",
                Description =
                    "由于政府对纳尔吉斯的投资，纳尔吉斯地区正因其无与伦比的经济稳定性而招致企业青睐。特色农业、能源业与旅游业构成了纳尔吉斯经济增长的多元支柱。"
            },
            new SituationDef {
                NameInDb   = "Economy_Gelsland_EconomicDownturn",
                Title      = "盖尔斯兰：生于硅尘天穹之下",
                EnabledVar = "BaseGame.Situation_Economy_Gelsland_EconomicDownturn",
                Severity   = "High",
                Description =
                    "经济的长期停滞与衰退导致盖尔斯兰地区陷入了恶性循环，由于其本地的需求不足，导致其长期依赖于拉查文或霍尔索德等大城市消费其产品，而由于经济衰退，订单锐减导致本地企业资金链断裂，进而倒闭，日益减少的企业数量又反过来导致了索德兰经济的进一步衰退。大量学者和工程师被迫选择远赴康塔纳或阿卡西亚另谋出路。"
            },
            new SituationDef {
                NameInDb   = "Economy_Gelsland_EconomicStabilisation",
                Title      = "盖尔斯兰：经济稳定",
                EnabledVar = "BaseGame.Situation_Economy_Gelsland_EconomicStabilisation",
                Severity   = "Medium",
                Description =
                    "在政府的投资下，盖尔斯兰的本地企业正逐步恢复运作并勉力维持生产，然而在研发与创新的进度上仍然略显疲软，需要进一步的观察。"
            },
            new SituationDef {
                NameInDb   = "Economy_Gelsland_EconomicBoom",
                Title      = "盖尔斯兰：硅晶奇迹",
                EnabledVar = "BaseGame.Situation_Economy_Gelsland_EconomicBoom",
                Severity   = "Low",
                Description =
                    "国家的重点投入让盖尔斯兰成为消费电子企业与军事工业企业的天堂，从能放进口袋的录音收音一体机、计算机GUI界面到实验型光电信号基站，越来越多的民用技术被本地电子企业所发明，而后又被本地军工企业所吸纳。显而易见，盖尔斯兰已经走在了索德兰的科学最前沿。"
            },
            new SituationDef {
                NameInDb   = "Economy_GreaterHolsord_EconomicDownturn",
                Title      = "大霍尔索德：暮气沉沉",
                EnabledVar = "BaseGame.Situation_Economy_GreaterHolsord_EconomicDownturn",
                Severity   = "High",
                Description =
                    "持续的投资不足使这台庞大的机器逐渐失速。陈旧的厂房和年久失修的基础设施拖累着建筑、物流和机械工程等支柱行业，失业和贫困在过于拥挤的街区里悄然蔓延。"
            },
            new SituationDef {
                NameInDb   = "Economy_GreaterHolsord_EconomicStabilisation",
                Title      = "大霍尔索德：重整旗鼓",
                EnabledVar = "BaseGame.Situation_Economy_GreaterHolsord_EconomicStabilisation",
                Severity   = "Medium",
                Description =
                    "随着政府投资的注入，大霍尔索德的经济逐渐走出低谷。不过，人口的持续涌入加剧了住房紧张和交通拥堵。要重现往日的全面繁荣，大霍尔索德还需要更多的努力。"
            },
            new SituationDef {
                NameInDb   = "Economy_GreaterHolsord_EconomicBoom",
                Title      = "大霍尔索德：蓄势待发",
                EnabledVar = "BaseGame.Situation_Economy_GreaterHolsord_EconomicBoom",
                Severity   = "Low",
                Description =
                    "今日的大霍尔索德正在以崭新的面貌迎接新时代。作为索德兰政治、经济、文化和军事的交汇之地无时无刻不震撼着曾在过去造访过索德兰的旅人。从过去到未来，大霍尔索德始终引领着整个国家阔步前行。"
            },
            new SituationDef {
                NameInDb   = "Economy_Sordland_SordlandMiracle",
                Title      = "索德兰经济奇迹",
                EnabledVar = "BaseGame.Situation_Economy_Sordland_SordlandMiracle",
                Severity   = "Low",
                Description =
                    "索德兰正在经历前所未有的经济腾飞。工厂的机器昼夜不停，商店的橱窗琳琅满目，城市的天际线不断刷新，乡村的道路延伸到每个角落。社会各个阶层的生活水平都有显著提高：冰箱、洗衣机和电视机走进千家万户，时装、珠宝和高档家具不再是少数人的专属。曾经笼罩全国的经济衰退，如今只是过眼云烟。"
            },
        };

        
        
        
        
        
        
        
        
        internal const int IdxHydro                    = 0;   
        internal const int IdxDiverseAgriculture       = 1;   
        internal const int IdxSelfSufficiency          = 2;   
        internal const int IdxAgriculturalExports      = 3;   
        internal const int IdxCircuitComputers         = 4;   
        internal const int IdxAutomobilesWorldwide     = 5;   
        internal const int IdxProcessedFoodExports     = 6;   
        internal const int IdxVariableRotorHelicopters = 7;   
        internal const int IdxFuelInjection            = 8;   
        internal const int IdxElectricVehicles         = 9;   
        internal const int IdxInfraredFocalPlane       = 10;  
        internal const int IdxInfraredSights           = 11;  
        internal const int IdxHydroponics              = 12;  
        internal const int IdxTankEngine               = 13;  
        internal const int IdxAttackHelicopters        = 14;  
        internal const int IdxMechanizedFarming        = 15;  
        internal const int IdxCheapFarmMachinery       = 16;  
        internal const int IdxLogisticsStandards       = 17;  
        internal const int IdxLogisticsOrders          = 18;  
        internal const int IdxConsumerElectronics      = 19;  
        internal const int IdxBrandedCars              = 20;  
        internal const int IdxShoppingBasket           = 21;  
        internal const int IdxIncomeGapNarrowed        = 22;  
        internal const int IdxEveryoneArmed            = 23;  

        
        
        
        
        internal const int IdxNargisLow                = 24;
        internal const int IdxNargisMid                = 25;
        internal const int IdxNargisHigh               = 26;
        internal const int IdxGelslandLow              = 27;
        internal const int IdxGelslandMid              = 28;
        internal const int IdxGelslandHigh             = 29;
        internal const int IdxGreaterHolsordLow        = 30;
        internal const int IdxGreaterHolsordMid        = 31;
        internal const int IdxGreaterHolsordHigh       = 32;
        internal const int IdxSordlandMiracle          = 33;

        
        internal const int FirstRegionDef = 24;

        
        internal static int ActiveCount
        {
            get
            {
                try { return EconomyConfig.NewRegionsEnabledOn ? Defs.Length : FirstRegionDef; }
                catch { return FirstRegionDef; }
            }
        }

        
        internal static int Count { get { return ActiveCount; } }

        

        internal static string EnabledVarAt(int i)
        {
            if (i < 0 || i >= ActiveCount) return null;
            return Defs[i].EnabledVar;
        }

        
        internal static string TitleAt(int i)
        {
            if (i < 0 || i >= ActiveCount) return "?";
            return Defs[i].Title;
        }

        private static ManualLogSource _log;
        private static bool _loggedInject, _loggedSkip, _loggedProbe;
        private static int _baseItems = -1, _addedItems;

        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();
        private static bool _busConfigured;

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            var t = Reflect.FindType(asm, "EntityDataManager");
            if (t == null) { miss++; Warn("[OI][situation] EntityDataManager not found"); return; }
            var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
            if (m == null) { miss++; Warn("[OI][situation] LoadDataFromTextAssets not found"); return; }

            try
            {
                EnsureBus();
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioInject, ctx => Pre_LoadData(BusArg0(ctx))));
                _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioProbe, ctx => Post_LoadData(BusArg0(ctx))));
                ok++;
                Info("[OI][situation] mounted root=" + Root + " defs=" + ActiveCount);
            }
            catch (Exception e)
            {
                miss++;
                Warn("[OI][situation] patch failed: " + e.Message);
            }
        }

        internal static void DisposeBusSubs()
        {
            for (int i = _busSubs.Count - 1; i >= 0; i--)
            { try { _busSubs[i].Dispose(); } catch { } }
            _busSubs.Clear();
        }

        private static void EnsureBus()
        {
            if (_busConfigured) return;
            try
            {
                PatchBus.Configure(null, line => { try { _log?.LogInfo(line); } catch { } });
                _busConfigured = true;
            }
            catch (Exception e)
            {
                try { _log?.LogWarning("[OI][situation][bus] Configure 失败（订阅仍继续）："
                    + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }

        private static object BusArg0(PatchContext ctx)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && a.Length > 0 ? a[0] : null; }
            catch { return null; }
        }

        
        
        
        private static void Pre_LoadData(object __0)
        {
            if (__0 == null) return;
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;

                string json = Reflect.Str(Reflect.Prop(__0, Root));
                if (string.IsNullOrEmpty(json))
                {
                    if (!_loggedSkip) { _loggedSkip = true; Warn("[OI][situation][skip] root empty/missing: " + Root); }
                    return;
                }
                if (!RootJson.IsWellFormed(json))
                {
                    if (!_loggedSkip) { _loggedSkip = true; Warn("[OI][situation][skip] reason=input-corrupt root=" + Root + " chars=" + json.Length); }
                    return;
                }
                if (json.IndexOf(Defs[0].NameInDb, StringComparison.Ordinal) >= 0)
                {
                    if (!_loggedInject) { _loggedInject = true; Info("[OI][situation][skip] reason=already-present marker=" + Defs[0].NameInDb); }
                    return;
                }

                string payload = "[{" + BuildAny(0) + "}";
                var sb = new StringBuilder(payload);
                
                for (int i = 1; i < ActiveCount; i++) sb.Append(",{").Append(BuildAny(i)).Append('}');
                sb.Append(']');
                payload = sb.ToString();

                int expectedNew = RootJson.ItemCount(payload);
                int before = RootJson.ItemCount(json);

                string outp = RootJson.AppendItems(json, payload);

                if (!RootJson.IsWellFormed(outp))
                {
                    Error("[OI][situation][ROLLBACK] reason=output-corrupt root=" + Root + " wrote=false");
                    return;
                }
                int after = RootJson.ItemCount(outp);
                if (after != before + expectedNew)
                {
                    Error("[OI][situation][ROLLBACK] reason=count-mismatch exp=+" + expectedNew
                        + " got=+" + (after - before) + " (base=" + before + " out=" + after + ") wrote=false");
                    return;
                }

                Reflect.SetPropOrField(__0, Root, outp);
                string back = Reflect.Str(Reflect.Prop(__0, Root));
                bool readOk = back != null && back.IndexOf(Defs[0].NameInDb, StringComparison.Ordinal) >= 0;
                int backCount = back == null ? -1 : RootJson.ItemCount(back);

                _baseItems = before;
                _addedItems = expectedNew;

                if (!readOk || backCount != before + expectedNew)
                {
                    Error("[OI][situation][verify-fail] readback=" + readOk + " count=" + backCount
                        + " exp=" + (before + expectedNew) + " root=" + Root);
                    return;
                }

                if (!_loggedInject)
                {
                    _loggedInject = true;
                    Info("[OI][situation] injected items=" + before + "->" + backCount + " (+" + expectedNew + ")"
                        + " names=" + JoinNames() + " readback=" + readOk);
                }
            }
            catch (Exception e)
            {
                
                try
                {
                    if (!_loggedSkip)
                    {
                        _loggedSkip = true;
                        Warn("[OI][situation][pre] 捕获异常（已吞，不阻断后续订阅与游戏加载）："
                            + e.GetType().Name + ": " + e.Message);
                    }
                }
                catch { }
            }
        }

        
        
        
        private static void Post_LoadData(object __0)
        {
            try
            {
                if (_loggedProbe) return;
                var edm = ArticyVars.ResolveType("EntityDataManager");
                if (edm == null) return;

                object list = Reflect.Static(edm, "SituationsData");   
                int total = Reflect.ListCount(list);
                if (total < 0) return;

                int hit = 0;
                var missing = new StringBuilder();
                var itemProp = list.GetType().GetProperty("Item");
                var seen = new HashSet<string>(StringComparer.Ordinal);
                if (itemProp != null)
                {
                    for (int i = 0; i < total; i++)
                    {
                        object item;
                        try { item = itemProp.GetValue(list, new object[] { i }); } catch { continue; }
                        var name = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                        if (!string.IsNullOrEmpty(name)) seen.Add(name);
                    }
                }
                for (int i = 0; i < ActiveCount; i++)
                {
                    if (seen.Contains(Defs[i].NameInDb)) hit++;
                    else missing.Append(' ').Append(Defs[i].NameInDb);
                }

                _loggedProbe = true;
                string line = "[OI][situation][runtime] table=SituationsData total=" + total
                    + " ours=" + hit + "/" + ActiveCount + " base=" + _baseItems + " added=" + _addedItems;
                if (hit == ActiveCount) Info(line + "  ✔ " + ActiveCount + " 条全部进入解析表");
                else Warn(line + "  ✘ 未进入解析表：" + missing.ToString().Trim());
            }
            catch (Exception e)
            {
                try { _log?.LogWarning("[OI][situation][runtime] probe failed: " + e.Message); } catch { }
            }
        }

        
        
        

        
        private static string BuildAny(int i)
        {
            var d = Defs[i];
            var sb = new StringBuilder(512);
            sb.Append("\"Id\":\"0x010000CA0000B1").Append((i + 1).ToString("X2")).Append("\",");
            
            sb.Append("\"Path\":\"Sordland/Situations\",");
            sb.Append("\"IsWIP\":false,");                       
            sb.Append("\"Notes\":\"Oikonomia 新增局势词条\",");
            sb.Append("\"NameInDatabase\":\"").Append(d.NameInDb).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"},");
            
            sb.Append("\"AppBundleProperties\":{\"StoryPacks\":[\"StoryPack_Main\"]},");
            sb.Append("\"SituationProperties\":{");
            sb.Append("\"Title\":\"").Append(Esc(d.Title)).Append("\",");
            sb.Append("\"Description\":\"").Append(Esc(d.Description)).Append("\",");
            
            
            sb.Append("\"IsEnabledVariable\":\"").Append(d.EnabledVar).Append("\",");
            sb.Append("\"IsNotificationActive\":false,");
            sb.Append("\"SituationSeverityString\":\"").Append(d.Severity).Append("\"");
            sb.Append("},");
            sb.Append("\"OverviewCategoryProperties\":{\"OverviewCategoryString\":\"Economy\"}");
            return sb.ToString();
        }

        internal static string JoinNames()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < ActiveCount; i++) { if (i > 0) sb.Append(','); sb.Append(Defs[i].NameInDb); }
            return sb.ToString();
        }

        
        internal static string[] Names
        {
            get
            {
                int n = ActiveCount;
                var a = new string[n];
                for (int i = 0; i < n; i++) a[i] = Defs[i].NameInDb;
                return a;
            }
        }

        
        internal static string SeverityOf(int i) { return Defs[i].Severity; }

        private static string Esc(string s)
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

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }
        private static void Error(string s) { try { _log?.LogError(s); } catch { } }
    }
}
