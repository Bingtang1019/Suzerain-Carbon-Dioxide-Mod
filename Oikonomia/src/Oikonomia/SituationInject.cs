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
            



            public string TitleEn;
            public string EnabledVar;    
            public string Severity;      
            public string Description;   
            public string DescriptionEn; 
            
            public string OverviewCategory;
        }

        private static readonly SituationDef[] Defs = {
            new SituationDef {
                NameInDb   = "Economy_ModernHydroelectricTechnology",
                Title      = "现代水力发电技术",
                TitleEn    = "Modern Hydroelectric Technology",
                EnabledVar = "BaseGame.Situation_Economy_ModernHydroelectricTechnology",
                Severity   = "Low",
                Description =
                    "索尔大坝建成于三十多年前，并以索德兰共和国第二任总统 塔昆·索尔 为名，长期是全国最大的水力发电源。然而，随着设施老化，维护乏善，近些年效率已明显落后于国际相近规模水库的平均发电量。\n\n通过更换水轮机转轮、重做定子绕组、加装数字化励磁与远程调度系统，并在坝体下游增设一座小型调峰厂房。索尔大坝已重新成为全国电网的骨干电源。",
                    DescriptionEn = "The Soll Dam was completed more than thirty years ago and named after Tarquin Soll, the second President of the Republic of Sordland. For most of its life it has been served as the country's largest source of hydroelectric power. Yet with aging facilities and years of neglect, its output in recent years has clearly fallen behind the average generation of reservoirs of comparable size abroad.\n\nWith the replacement of the turbine runners, the rewinding of the stators, the installation of automatic excitation and centralized dispatch systems, and the addition of a small peak-shaving plant downstream, the Soll Dam has once again become a backbone power source of the national grid."
            },
            new SituationDef {
                NameInDb   = "Economy_DiverseAgriculture",
                Title      = "多样化农业",
                TitleEn    = "Diversified Agriculture",
                EnabledVar = "BaseGame.Situation_Economy_DiverseAgriculture",
                Severity   = "Low",
                Description =
                    "由于索德兰政府对于本国农业的明智投资，索德兰因历史遗留问题所导致的整体长期单一的作物结构正转向更有价值的经济作物。多种作物并行的种植结构让农村收入来源更分散，长期遭受忽视的农民群体正重新建立起对当前政府的信任。",
                    DescriptionEn = "Thanks to the Sordland government's wise investment in its own agriculture, Sordland is beginning to turn away from its historical reliance on a single staple crop, towards cash crops that are much more reliable. Mixed cropping now gives rural families more than one source of income, and communities long ignored by Holsord are slowly regaining trust in the government."
            },
            new SituationDef {
                NameInDb   = "Economy_SelfSufficiencyAgriculture",
                Title      = "自给导向农业",
                TitleEn    = "Self-Sufficient Agriculture",
                EnabledVar = "BaseGame.Situation_Economy_SelfSufficiencyAgriculture",
                Severity   = "Medium",
                Description =
                    "内战所致的凋敝、索德兰在国际上的孤立态度、工业化所需的原始积累……乃至于塔昆·索尔本人所代表的统一索德兰党长期对农民群体的忽视，共同导致了索德兰共和国的作物结构长期以来仅以粮食作物为主，仅有少数大地主略有能力对经济作物加以投资。由于埃尔瓦德·阿方索的财政保守政策与移民法规的放宽，种植结构高度单一的问题终于显现出其弊端：农村地区带给地方政府的财政负担逐年增长，青壮年持续外流。\n\n然而不可否认的是，这的确保证了索德兰在三十年间能够凭借本国的粮食喂饱本国的人民。",
                    DescriptionEn = "The ruin left by the civil war, Sordland's isolationist stance abroad, the capital drained from agriculture for industrialization, and even the long neglect of the rural communities by the governing USP--together these left the Republic of Sordland with a farming system based on staple grains alone for many years, with only a few large landowners putting meager investments in cash crops. Under Ewald Alphonso's fiscally conservative policies and the loosening of immigration rules, the drawbacks of a highly uniform planting structure have finally surfaced: the fiscal burden rural areas place on local governments grows year by year, while young workers leave for the cities.\n\nDespite these apparent drawbacks, few can deny that this did guarantee that for thirty years Sordland could feed its own people on its own grain."
            },
            new SituationDef {
                NameInDb   = "Economy_SordishAgriculturalExports",
                Title      = "受欢迎的索德兰特色农副产品",
                TitleEn    = "Popular Sordish Agricultural Specialities",
                EnabledVar = "BaseGame.Situation_Economy_SordishAgriculturalExports",
                Severity   = "Low",
                Description =
                    "贝吉亚的烟叶能同韦伦相媲美，棉纺原料大量出口到阿格诺利亚、瓦尔戈斯兰乃至于全球各地，甚至被偷偷走私到伦堡，连出口的花生油都在里齐亚王国变成了街头小吃：弗莱德瓦莱罗。索德兰的农业禀赋从未体现得如此淋漓尽致。",
                    DescriptionEn = "Bergia's tobacco leaf rivals that of Wehlen, while raw materials for cotton spinning are exported in volume to Agnolia, Valgsland and across the globe, with some even smuggled into Rumburg; even Sordish peanut oil has found its way into Rizian cuisine, where it features in a street food called Fledvalero. Sordland's agricultural bounty has never been on fuller display."
            },

            
            
            
            
            
            
            
            new SituationDef {
                NameInDb   = "Economy_IntegratedCircuitComputers",
                Title      = "集成电路计算机",
                TitleEn    = "Integrated Circuit Computers",
                EnabledVar = "BaseGame.Situation_Economy_IntegratedCircuitComputers",
                Severity   = "Low",
                Description =
                    "晶体管计算机技术固然成熟可靠，但对索德兰来说已经过时。高纯度硅、晶圆制造、封装测试……世界第一台指令集可兼容的通用计算机就在这里。\n\n显然，索德兰正将未来握至手中。",
                    DescriptionEn = "Transistor computer technology is certainly mature and reliable, but for Sordland it is already out of date. High-purity silicon, wafer fabrication, packaging and testing... the entire production chain is right here, turning out the world's first instruction-set-compatible general-purpose computer.\n\nClearly, Sordland is taking the future into its own hands."
            },
            new SituationDef {
                NameInDb   = "Economy_SordishAutomobilesWorldRenowned",
                Title      = "索德兰汽车享誉全球",
                TitleEn    = "World-Renowned Sordish Automobiles",
                EnabledVar = "BaseGame.Situation_Economy_SordishAutomobilesWorldRenowned",
                Severity   = "Low",
                Description =
                    "汽车工业的扩张让索德兰制造的整车第一次大规模驶出本国。莱斯皮亚与阿格诺利亚的经销商主动上门谈代理，连一向挑剔的康塔纳媒体也给了正面评价。\n\n索德兰的车型以结实、耐寒、维修便宜著称——它们跑在东梅尔科帕的碎石路上，也跑在韦伦的雪线之上。\n\n出口订单已经排到了两年以后。",
                    DescriptionEn = "The expansion of the automobile industry has, for the first time, managed to send Sordland-built vehicles onto the global market. Dealers abroad come knocking for distribution rights, and even Kyrutian reviewers, known for their notoriously nitpicking attitude, are giving rather positive reviews.\n\nSordish models are known for being sturdy, cold-resistant and cheap to repair; they can run on the gravel roads of East Merkopa, and also above the snow line in Wehlen.\n\nExport orders are now filled for the next two years, bringing hard currency and injecting a dose of confidence into Sordish industry."
            },
            new SituationDef {
                NameInDb   = "Economy_HighValueProcessedFoodExports",
                Title      = "高净值加工食品出口",
                TitleEn    = "High-Value Processed Food Exports",
                EnabledVar = "BaseGame.Situation_Economy_HighValueProcessedFoodExports",
                Severity   = "Low",
                Description =
                    "索德兰的加工食品工业正在国际上成为引人注目的明星产业。由扎贝拉底料汤、速冻斯瓦布里等构成的“电视晚餐”在远销海外、为国内带来巨额利润的同时，也输出了现代“索德兰式生活方式”的理念。\n\n受此影响，投资者也开始重视基础农业作为加工食品上游产业的重要意义，这或将为索德兰的广大农村带来新的机遇，让城乡居民的生活水平都能共同提升。",
                    DescriptionEn = "Sordland's processed food industry is becoming a rising star on the international stage. \"TV dinners\" made up of items such as Zabera soup base and quick-frozen Swabri are sold far overseas and bring large profits home, spreading the modern \"Sordish way of life\" in the process.\n\nIn response, investors have begun to take agriculture as an upstream industry worthy of investment; this may very well bring new opportunities to the countryside and raise living standards in town and country alike."
            },
            new SituationDef {
                NameInDb   = "Economy_VariableRotorHelicopters",
                Title      = "可变旋翼直升机",
                TitleEn    = "Variable-Rotor Helicopters",
                EnabledVar = "BaseGame.Situation_Economy_VariableRotorHelicopters",
                Severity   = "Low",
                Description =
                    "最近对航空动力与旋翼系统的投资明显提高了军事工业的制造水平。桨毂与旋翼叶片的加工精度更加稳定，配备的变距机构与主减速器也更加可靠耐用，这些变化让广大陆航飞行员与地面机务人员受益匪浅。此举有效缩小了国产直升机与进口机型之间的性能差距，使更多部队能够享受到一机多型带来的调度便利。随着高原与海上飞行包线的扩展，陆军的垂直投送能力与边境巡逻效率正稳步上升。",
                    DescriptionEn = "Recent investment in aero-propulsion and rotor systems has markedly raised the manufacturing standard of the military industry. Machining precision of rotor hubs and blades is more consistent, and the fitted pitch mechanisms and main gearboxes are more reliable and durable, which have greatly benefited army aviation pilots and ground maintenance crews alike. The move has effectively narrowed the performance gap between domestic helicopters and imported models, letting more units benefit from the deployment convenience of one platform with many variants. As the flight envelope extends to high-altitude and maritime operations, the Army's vertical-lift capacity and border patrol efficiency are steadily enhancing."
            },
            new SituationDef {
                NameInDb   = "Economy_ElectronicFuelInjection",
                Title      = "电控燃油喷射系统",
                TitleEn    = "Electronic Fuel Injection Systems",
                EnabledVar = "BaseGame.Situation_Economy_ElectronicFuelInjection",
                Severity   = "Low",
                Description =
                    "最近对本土汽车动力系统的投资明显提高了机械工业的制造水平。发动机舱内的运行更加平稳安静，配备的电子传感器与微型喷油嘴也更加精密高效，这些变化让广大长途司机和普通车主受益匪浅。此举有效缩小了国产汽车与进口车之间的性能差距，使更多人能够享受到平顺且强劲的驾驶体验。随着车辆燃烧效率的改善，全国的燃油消耗率与城市的空气清洁度正稳步上升。",
                    DescriptionEn = "Recent investment in domestic automotive power systems has markedly raised the manufacturing standard of the mechanical industry. Engine operation is smoother and quieter, while fitted electronic sensors and micro-injectors are more precise and efficient. These changes have greatly benefited long-haul drivers and ordinary car owners alike. The move has effectively narrowed the performance gap between domestic cars and imports, letting more people enjoy a smooth and powerful drive. As vehicles burn fuel more efficiently, the national fuel consumption rate and urban air cleanliness are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_ElectricVehicles",
                Title      = "电动汽车",
                TitleEn    = "Electric Vehicles",
                EnabledVar = "BaseGame.Situation_Economy_ElectricVehicles",
                Severity   = "Low",
                Description =
                    "在索德兰电子业与汽车制造业日新月异的发展下，企业间的竞争愈发激烈。电动汽车正是从中涌现并脱颖而出，为全国所关注的其中一支技术分支。\n\n他们宣称：这种新的交通工具里程稳定、异味极小、租赁成本可控制。尽管当前实际可用场所仍然非常有限，然而在其铺天盖地的广告中，人们仿佛也看到了“全面电气化”的未来。",
                    DescriptionEn = "With the rapid development of Sordland's electronics and automobile industries, competition among related firms keeps intensifying. Electric vehicles have emerged from this and stood out as one of the technological branches that has drawn national attention.\n\nTheir promoters claim that this new means of transport offers steady range, minimal odour and controllable rental costs. Despite new vehicles‘ very limited using areas today, in flood of related advertisements, people seem to glimpse a future of \"full electrification\"."
            },
            new SituationDef {
                NameInDb   = "Economy_CooledInfraredFocalPlaneArray",
                Title      = "制冷型红外焦平面阵列",
                TitleEn    = "Cooling Infrared Focal Plane Arrays",
                EnabledVar = "BaseGame.Situation_Economy_CooledInfraredFocalPlaneArray",
                Severity   = "Low",
                Description =
                    "最近对电子工业与光学器件的投资明显提高了红外探测领域的制造水平。探测器芯片的像元尺寸更加精细，配备的杜瓦瓶与微型制冷机也更加轻便可靠，这些变化让广大一线部队与电力巡检人员受益匪浅。此举有效缩小了国产热像设备与进口产品之间的成像差距，使更多单位能够享受到夜间与烟尘环境下持续观察的能力。随着读出电路与封装工艺的成熟，国产热像仪的良品率与使用寿命正稳步上升。",
                    DescriptionEn = "Recent investment in the electronics industry and optical components has markedly raised manufacturing standards in infrared detection. Detector chips now feature finer pixel pitch, and the fitted dewars and micro-coolers are lighter and more reliable. These changes have greatly benefited front-line units and power-line inspection crews alike. The move has effectively narrowed the imaging gap between domestic thermal equipment and imports, letting more units observe continuously at night and through smoke and dust. As readout circuits and packaging processes mature, domestic thermal imagers are seeing steady gains in yield and service life."
            },
            new SituationDef {
                NameInDb   = "Economy_InfraredImagingSights",
                Title      = "红外线成像瞄准系统",
                TitleEn    = "Infrared Imaging Sight Systems",
                EnabledVar = "BaseGame.Situation_Economy_InfraredImagingSights",
                Severity   = "Low",
                Description =
                    "最近对单兵夜视装备的投资明显提高了轻武器的作战效能。瞄准具的密封与减振更加可靠，配备的红外机芯与电源组件也更加轻便耐用，这些变化让广大步兵班与装甲车组受益匪浅。此举有效缩小了国产瞄准具与进口产品之间的重量差距，使更多一线单位能够享受到夜间先敌发现、先敌射击的优势。随着夜间训练课目的普及，部队的全天候作战能力与夜战生存率正稳步上升。",
                    DescriptionEn = "Recent investment in individual night-vision equipment has markedly raised the combat effectiveness of small arms. Sights are more reliable in sealing and vibration damping, and the fitted infrared cores and power packs are lighter and more durable. These changes have greatly benefited infantry squads and armoured vehicle crews alike. The move has effectively narrowed the weight gap between domestic sights and imports,allowing more front-line units to spot and engage the enemy first at night. With the widespread adoption of night training routines, the all-weather combat capability and night-fighting survivability of the armed forces are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_HydroponicAgriculture",
                Title      = "水培农业技术",
                TitleEn    = "Hydroponic Agriculture Technology",
                EnabledVar = "BaseGame.Situation_Economy_HydroponicAgriculture",
                Severity   = "Low",
                Description =
                    "最近针对水培农业技术的引进与投资显著提高了国家的农业生产效率。配备现代化营养液循环系统和气候控制设备的温室设施拔地而起，这些集约化、无土栽培的新型农场让缺乏传统耕地的地区受益匪浅。此举有效的加强了我国的粮食安全，使更多的人能够享受到农业发展的便利。随着农业生产条件的改善，农产品的全年稳定供应率正持续上升，并为国家的经济复苏注入了新的活力。",
                    DescriptionEn = "Recent investment in the introduction of hydroponic agriculture technology has markedly raised the country's agricultural productivity. Greenhouse facilities fitted with modern nutrient-circulation systems and climate control equipment are being rapidly deployed, and these intensive, soil-less farms have greatly benefited regions short of traditional farmland. The move has effectively strengthened the country's food security, granting broader access to the fruits of agricultural development. As farming conditions improve, the year-round stability of agricultural supply keeps rising, injecting new vitality into the country's economic recovery."
            },
            new SituationDef {
                NameInDb   = "Economy_TankEngine2100Horsepower",
                Title      = "2100马力坦克发动机",
                TitleEn    = "2100-Horsepower Tank Engine",
                EnabledVar = "BaseGame.Situation_Economy_TankEngine2100Horsepower",
                Severity   = "Low",
                Description =
                    "最近对动力机械与精密加工的投资明显提高了重型装备的制造水平。缸体与曲轴的铸造工艺更加成熟，配备的高压共轨与涡轮增压系统也更加精密高效，这些变化让广大装甲部队与维修保障单位受益匪浅。此举有效缩小了国产坦克与进口主战坦克之间的机动差距，使更多合成旅能够享受到更厚装甲与更强防护带来的生存优势。随着传动与散热系统的改善，陆军的重装突击能力与战场通过性正稳步上升。",
                    DescriptionEn = "Recent investment in power machinery and precision machining has markedly raised the manufacturing standard of heavy equipment. Casting processes for cylinder blocks and crankshafts are more mature, and the fitted high-pressure common-rail and turbocharging systems are more precise and efficient. These changes have greatly benefited armoured units and maintenance and support units alike. The move has effectively narrowed the mobility gap between domestic tanks and imported main battle tanks, letting more combined-arms brigades enjoy the survival advantage of thicker armour and stronger protection. As transmission and cooling systems improve, the Army's heavy-assault capability and battlefield mobility are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_AdvancedAttackHelicopters",
                Title      = "先进武装直升机",
                TitleEn    = "Advanced Attack Helicopters",
                EnabledVar = "BaseGame.Situation_Economy_AdvancedAttackHelicopters",
                Severity   = "Low",
                Description =
                    "最近的装备升级明显提高了武装部队的立体突击与反装甲能力。前线部队列装的新一代武装直升机拥有更加坚固的装甲防护，配备的先进火控系统与反坦克导弹也更加精准致命，这些变化让身处交火一线的地面机械化步兵受益匪浅。此举有效夺取了低空火力压制的优势，使更多士兵能够在高烈度冲突中获得及时且强大的近距离空中支援。随着陆空协同战术的日益成熟，我国军队的威慑力与前线官兵的作战士气正稳步上升。",
                    DescriptionEn = "The recent equipment upgrade has markedly raised the armed forces' three-dimensional assault and anti-armour capability. New-generation attack helicopters fielded by front-line units carry sturdier armour protection, and the fitted advanced fire-control systems and anti-tank missiles are more precise and lethal. These changes have greatly benefited the mechanised infantry on the ground at the front line of fire. The move has effectively seized the advantage of low-altitude fire suppression, letting more soldiers receive timely and powerful close air support in high-intensity conflict. As air-ground cooperation tactics mature, the armed forces' deterrent power and the fighting morale of front-line personnel are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_MechanizedAgriculture",
                Title      = "机械化农业",
                TitleEn    = "Mechanized Agriculture",
                EnabledVar = "BaseGame.Situation_Economy_MechanizedAgriculture",
                Severity   = "Low",
                Description =
                    "随着全国层面的自发机械化如火如荼，不仅加强了我国的农业安全与粮食安全，还促进了农村地区的整体经济发展和农业产出的增加，进而刺激经济，提高出口潜力。",
                    DescriptionEn = "Spontaneous mechanisation is in full swing across the country, and it has not only strengthened the country's agricultural and food security but also promoted the overall economic development of rural areas and an increase in agricultural output, thereby stimulating the economy and raising export potential."
            },
            new SituationDef {
                NameInDb   = "Economy_CheapQualityAgriculturalMachinery",
                Title      = "农用机械物美价廉",
                TitleEn    = "Quality Agricultural Machinery at Low Prices",
                EnabledVar = "BaseGame.Situation_Economy_CheapQualityAgriculturalMachinery",
                Severity   = "Low",
                Description =
                    "最近对农用机械制造与流通环节的优化明显提高了农业的生产效率。此举有效降低了农业生产的门槛与人工成本，使更多人能够享受到现代化农业技术带来的便利。随着农机普及程度的提高，全国农业的粮食综合产量和农民家庭的实际收入正稳步上升。",
                    DescriptionEn = "Recent optimisation of agricultural machinery manufacturing and distribution has markedly raised agricultural productivity. The move has effectively lowered the barriers and labour costs of farming, letting more people enjoy the convenience of modern agricultural technology. As farm machinery spreads, the country's overall grain output and the actual incomes of farm households are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_LogisticsStandardsEnviedByAttaches",
                Title      = "令外国武官艳羡的后勤标准",
                TitleEn    = "Logistics Standards Envied by Foreign Attachés",
                EnabledVar = "BaseGame.Situation_Economy_LogisticsStandardsEnviedByAttaches",
                Severity   = "Low",
                Description =
                    "最近对武装部队后勤体系的深度整合明显提高了军队的持续作战与保障能力。前线补给站与野战医院的物资储备更加充沛，配备的现代化运输调度系统也让军事物流网络运转得更为高效，甚至连驻索德兰的外国武官在观摩后也对其高度标准化的配给与响应速度艳羡不已。这些变化让身处边境前线的基层士兵受益匪浅。此举有效消除了长期困扰军方的物资短缺与腐败损耗问题，使更多将士能够及时获得高质量的装备维护、医疗救治与热食供应。随着后勤保障标准的全面升级，武装部队的士气、凝聚力以及整体战备完好率正稳步上升。",
                    DescriptionEn = "The recent deep integration of the armed forces' logistics system has markedly improved its sustained combat capability and logistical support. Front-line supply depots and field hospitals now hold fuller stocks, and the modern transport dispatch systems make the logistics network run more efficiently. Even foreign military attachés posted in Sordland, after observing it, envy its highly standardised provisioning and response speed. These changes have benefited the rank and file on the border front. The move has effectively ended the shortages and losses to corruption that long plagued the military, so that more officers and men receive timely, high-quality equipment maintenance, medical care and hot food. With logistics standards upgraded across the board, the armed forces' morale, cohesion and overall readiness are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_InternationalLogisticsOrders",
                Title      = "来自各国的后勤物资订单",
                TitleEn    = "Logistics Supply Orders from Abroad",
                EnabledVar = "BaseGame.Situation_Economy_InternationalLogisticsOrders",
                Severity   = "Low",
                Description =
                    "从铝箔真空的单兵作战军粮到军用机械化装备兼容模块，索德兰的后勤物资以其卓越的适配性与供应可靠性而得到了多国青睐。这在加强多边经贸合作的同时，也给国际上的不结盟或中立国家提供了去意识形态化的第四种选择。",
                    DescriptionEn = "From foil-vacuum-packed individual combat rations to compatibility modules for military mechanised equipment, Sordland's logistics supplies have won favour in many countries for the outstanding adaptability and supply reliability. While strengthening multilateral trade and economic cooperation, it also offers non-aligned or neutral countries a de-ideologised fourth choice."
            },
            new SituationDef {
                NameInDb   = "Economy_ProsperousConsumerElectronics",
                Title      = "繁荣的消费电子业",
                TitleEn    = "Prosperous Consumer Electronics",
                EnabledVar = "BaseGame.Situation_Economy_ProsperousConsumerElectronics",
                Severity   = "Low",
                Description =
                    "最近对电子制造与研发部门的投资明显提高了国家的工业现代化水平。本土工厂的自动化装配线更加高效，配备的精密仪器和半导体制造设备也更加完善，这些变化让广大城市居民和本土科技企业受益匪浅。此举有效降低了国家对进口电子产品的依赖，使更多家庭能够以亲民的价格享受到收音机、电视机等现代家用电器。随着本土科技产业链的日益成熟，索德兰的高附加值产品出口率与全社会的通讯信息化进程正稳步上升。",
                    DescriptionEn = "Recent investment in electronics manufacturing and R&D has markedly raised the country's level of industrial modernisation. Domestic factories have more efficient automated assembly lines, and the fitted precision instruments and semiconductor manufacturing equipment are more complete. These changes have greatly benefited urban residents and domestic tech enterprises alike. The move has effectively reduced the country's dependence on imported electronics, letting more households afford modern domestic appliances such as radios and televisions. As the domestic technology supply chain matures, Sordland's share of high-value-added exports and the spread of communications and information across society are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_SordishBrandedCars",
                Title      = "索德兰系汽车",
                TitleEn    = "Sordish-Branded Cars",
                EnabledVar = "BaseGame.Situation_Economy_SordishBrandedCars",
                Severity   = "Low",
                Description =
                    "最近对本土汽车制造业的扶持投资明显提升了国家的工业现代化水平。生产线得到了全面升级，本土化零部件的供应链也变得更加完善，这些变化让广大产业工人和购车家庭受益匪浅。此举创造大量就业岗位并有效的拉动了内需，使更多普通民众能够以可负担的价格拥有属于自己的现代交通工具。随着车辆耐用性和燃油效率的改善，国内的物流运输速度与民众的出行便利度正稳步上升。",
                    DescriptionEn = "Recent support investment in the domestic car industry has markedly raised the country's level of industrial modernisation. Production lines have been fully upgraded, and the supply chain for localised components has become more complete. These changes have greatly benefited industrial workers and car-buying households alike. The move has created many jobs and effectively boosted domestic demand, letting more ordinary people own a modern means of transport of their own at an affordable price. As vehicle durability and fuel efficiency improve, domestic logistics speeds and the public's convenience of travel are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_ShoppingBasketProgram",
                Title      = "菜篮子工程",
                TitleEn    = "Fresh Produce Expansion",
                EnabledVar = "BaseGame.Situation_Economy_ShoppingBasketProgram",
                Severity   = "Low",
                Description =
                    "随着经济的高速发展与农副产品产出量的爆炸性增长，市场生鲜供应更加充沛且多元。这些变化让城镇消费者和周边农户受益匪浅。此举有效平抑了通货膨胀带来的食品价格波动，使工薪家庭能够以合理的开销获得更丰富的营养，同时也盘活了农村的商品化农业。随着副食品供应体系的完善，城乡居民的生活质量与整体健康状况正稳步上升。",
                    DescriptionEn = "Rapid economic growth has led to a significant increase in farm and sideline output, making the market supply of fresh produce more abundant and diverse. These changes have greatly benefited town consumers and nearby farmers. The move has effectively stabilized food prices, allowing wage-earning families to access better nutrition at reasonable costs while boosting commercial agriculture in rural areas. As the supply system for non-staple foods improves, the quality of life and overall health of urban and rural residents are steadily rising."
            },
            new SituationDef {
                NameInDb   = "Economy_NarrowedUrbanRuralIncomeGap",
                Title      = "城乡收入差距缩小",
                TitleEn    = "Urban-Rural Income Gap Narrowed",
                EnabledVar = "BaseGame.Situation_Economy_NarrowedUrbanRuralIncomeGap",
                Severity   = "Low",
                Description =
                    "得益于显著的公共投资与乡村产业的快速发展，索德兰的城乡收入差距正在以前所未有的速度缩小。这不仅体现索德兰的社会正在变得更加公平稳定，同时也将进一步扩大内需、提升劳动力素质、减少城乡差距带来的扭曲从而优化资源配置，为未来经济的稳健增长奠定了良好的基础。",
                    DescriptionEn = "Thanks to substantial public investment and the rapid growth of rural industry, Sordland's urban-rural income gap is narrowing at an unprecedented pace. This not only means a shift to fairer and more stable Sordish society, but will also further expand domestic demand, raise labour force quality and reduce the distortions caused by the urban-rural gap, thereby optimising the allocation of resources. It lays a sound foundation for steady economic growth in the future."
            },
            new SituationDef {
                
                NameInDb   = "Economy_EveryoneArmedNoChaos",
                Title      = "人人有枪，他才不乱",
                TitleEn    = "Guns in Hand, No Chaos to Stand",
                EnabledVar = "BaseGame.Situation_Economy_EveryoneArmedNoChaos",
                Severity   = "Medium",
                Description =
                    "在法律方面解禁后，由于军事工业在产能上的扩张，索德兰持枪率在短时间内大大提升。尽管相关企业的高管声称这极大有利于打击先前不断抬头的犯罪率趋势，然而内政部所处理的过失杀人案件的增长幅度迅速压过了入室抢劫或盗窃的下降幅度。至少，这些企业的财报变得喜人，并随之带来经济增长的机会。",
                    DescriptionEn = "Since the legal restrictions were lifted, the expansion of military-industrial capacity has sharply raised Sordland's gun ownership rate in a short time. Although executives of related firms claim this will greatly help check the rising trend of crime, the growth in manslaughter cases handled by the Ministry of the Interior has quickly outstripped the fall in burglary or theft. At least, these firms' earnings reports have turned pleasing — and opportunities for economic growth come with it."
            },
            new SituationDef {
                NameInDb   = "Economy_Nargis_EconomicDownturn",
                Title      = "纳尔吉斯：门户以外",
                TitleEn    = "Nargis: Outside the Gate",
                EnabledVar = "BaseGame.Situation_Economy_Nargis_EconomicDownturn",
                Severity   = "High",
                Description =
                    "纳尔吉斯的首府拉查文是索德兰的经济中枢，它的港口和交易所内充斥着纸醉金迷的气息。然而除了拉查文以外的几乎所有地区则因交通闭塞、投资匮乏而贫困潦倒。停电频发、帮派横行，丰富的油气资源在缺乏安全环境的情况下被大企业无分国营私营而默契的共同无情剥削着，只留下千疮百孔的地貌和千疮百孔的人。",
                    DescriptionEn = "Lachaven, capital of Nargis, is Sordland's economic center; its port and exchange are thick with an air of decadent luxury. Yet almost every district outside Lachaven is destitute, cut off by poor transport and starved of investment. Blackouts are frequent and gangs run rampant; the abundant oil and gas, with no secure environment around them, are remorselessly stripped in tacit complicity by big firms, state-owned and private alike, leaving behind a scarred landscape and scarred people."
            },
            new SituationDef {
                NameInDb   = "Economy_Nargis_EconomicStabilisation",
                Title      = "纳尔吉斯：经济稳定",
                TitleEn    = "Nargis: Economic Stability",
                EnabledVar = "BaseGame.Situation_Economy_Nargis_EconomicStabilisation",
                Severity   = "Medium",
                Description =
                    "在政府的引导下，大量投资越过港口的边界，流向长期被忽视的西南部。然而，纳尔吉斯的经济依旧高度依赖港口贸易，急剧增加的工业人口给当地的基础设施和公共服务造成沉重压力，城乡之间的差距远非短期内可以弥合。",
                    DescriptionEn = "Under the government's guidance, a large volume of investment crosses the port's boundary and flows into the long-neglected southwestern region. Yet Nargis's economy remains highly dependent on port trade, and the rapidly growing industrial population puts heavy pressure on local infrastructure and public services. The gap between town and country is far from being bridged in the short term."
            },
            new SituationDef {
                NameInDb   = "Economy_Nargis_EconomicBoom",
                Title      = "纳尔吉斯：共赴繁荣",
                TitleEn    = "Nargis: Shared Prosperity",
                EnabledVar = "BaseGame.Situation_Economy_Nargis_EconomicBoom",
                Severity   = "Low",
                Description =
                    "由于政府对纳尔吉斯的投资，纳尔吉斯地区正因其无与伦比的经济稳定性而招致企业青睐。特色农业、能源业与旅游业构成了纳尔吉斯经济增长的多元支柱。",
                    DescriptionEn = "Thanks to government investment in Nargis, the region is attracting business interest on the strength of its unmatched economic stability. Speciality agriculture, energy and tourism form the diverse pillars of Nargis's economic growth."
            },
            new SituationDef {
                NameInDb   = "Economy_Gelsland_EconomicDownturn",
                Title      = "盖尔斯兰：生于硅尘天穹之下",
                TitleEn    = "Gelsland: Born Beneath a Sky of Silicon Dust",
                EnabledVar = "BaseGame.Situation_Economy_Gelsland_EconomicDownturn",
                Severity   = "High",
                Description =
                    "经济的长期停滞与衰退导致盖尔斯兰地区陷入了恶性循环，由于其本地的需求不足，导致其长期依赖于拉查文或霍尔索德等大城市消费其产品，而由于经济衰退，订单锐减导致本地企业资金链断裂，进而倒闭，日益减少的企业数量又反过来导致了索德兰经济的进一步衰退。大量学者和工程师被迫选择远赴康塔纳或阿卡西亚另谋出路。",
                    DescriptionEn = "Prolonged stagnation and recession have trapped Gelsland in a vicious circle. With insufficient local demand, it has long depended on cities such as Lachaven or Holsord to consume its products; and in the recession, collapsing orders break local firms' cash flow, and they close. The dwindling number of firms in turn deepens Sordland's recession. Many scholars and engineers are forced to seek a future in Contana or Arcasia."
            },
            new SituationDef {
                NameInDb   = "Economy_Gelsland_EconomicStabilisation",
                Title      = "盖尔斯兰：经济稳定",
                TitleEn    = "Gelsland: Economic Stability",
                EnabledVar = "BaseGame.Situation_Economy_Gelsland_EconomicStabilisation",
                Severity   = "Medium",
                Description =
                    "在政府的投资下，盖尔斯兰的本地企业正逐步恢复运作并勉力维持生产，然而在研发与创新的进度上仍然略显疲软，需要进一步的观察。",
                    DescriptionEn = "With government investment, Gelsland's local firms are gradually resuming operations and managing to keep production going; but progress in research and innovation remains somewhat weak and requires further observation."
            },
            new SituationDef {
                NameInDb   = "Economy_Gelsland_EconomicBoom",
                Title      = "盖尔斯兰：硅晶奇迹",
                TitleEn    = "Gelsland: The Silicon Miracle",
                EnabledVar = "BaseGame.Situation_Economy_Gelsland_EconomicBoom",
                Severity   = "Low",
                Description =
                    "国家的重点投入让盖尔斯兰成为消费电子企业与军事工业企业的天堂，从能放进口袋的录音收音一体机、计算机GUI界面到实验型光电信号基站，越来越多的民用技术被本地电子企业所发明，而后又被本地军工企业所吸纳。显而易见，盖尔斯兰已经走在了索德兰的科学最前沿。",
                    DescriptionEn = "Prioritised state investment has made Gelsland a paradise for consumer-electronics firms and military-industrial enterprises: from pocket-sized radio-recorder combos and computer GUI interfaces to experimental electro-optical signal stations, more and more civilian technologies are invented by local electronics firms and then taken up by local defence firms. Evidently, Gelsland is now at the very forefront of Sordish science."
            },
            new SituationDef {
                NameInDb   = "Economy_GreaterHolsord_EconomicDownturn",
                Title      = "大霍尔索德：暮气沉沉",
                TitleEn    = "Greater Holsord: Lethargy",
                EnabledVar = "BaseGame.Situation_Economy_GreaterHolsord_EconomicDownturn",
                Severity   = "High",
                Description =
                    "持续的投资不足使这台庞大的机器逐渐失速。陈旧的厂房和年久失修的基础设施拖累着建筑、物流和机械工程等支柱行业，失业和贫困在过于拥挤的街区里悄然蔓延。",
                    DescriptionEn = "Persistent underinvestment is slowing this vast machine. Outdated factories and long-neglected infrastructure drag on pillar industries such as construction, logistics, and mechanical engineering. Consequently, unemployment and poverty spread quietly through overcrowded districts."
            },
            new SituationDef {
                NameInDb   = "Economy_GreaterHolsord_EconomicStabilisation",
                Title      = "大霍尔索德：重整旗鼓",
                TitleEn    = "Greater Holsord: Regrouping",
                EnabledVar = "BaseGame.Situation_Economy_GreaterHolsord_EconomicStabilisation",
                Severity   = "Medium",
                Description =
                    "随着政府投资的注入，大霍尔索德的经济逐渐走出低谷。不过，人口的持续涌入加剧了住房紧张和交通拥堵。要重现往日的全面繁荣，大霍尔索德还需要更多的努力。",
                    DescriptionEn = "With government investment flowing in, Greater Holsord's economy is gradually climbing out of the trough. Yet the continued influx of people has worsened housing shortages and traffic congestion. Restoring the full prosperity of former days still needs more effort."
            },
            new SituationDef {
                NameInDb   = "Economy_GreaterHolsord_EconomicBoom",
                Title      = "大霍尔索德：蓄势待发",
                TitleEn    = "Greater Holsord: Gathering Momentum",
                EnabledVar = "BaseGame.Situation_Economy_GreaterHolsord_EconomicBoom",
                Severity   = "Low",
                Description =
                    "今日的大霍尔索德正在以崭新的面貌迎接新时代。作为索德兰政治、经济、文化和军事的交汇之地无时无刻不震撼着曾在过去造访过索德兰的旅人。从过去到未来，大霍尔索德始终引领着整个国家阔步前行。",
                    DescriptionEn = "Today's Greater Holsord greets a new era with a new face. As the meeting point of Sordland's politics, economy, culture and military, it never fails to astound travellers who visited Sordland in the past. From past to future, Greater Holsord has always led the whole nation striding forward."
            },
            new SituationDef {
                NameInDb   = "Economy_Sordland_SordlandMiracle",
                Title      = "索德兰经济奇迹",
                TitleEn    = "The Sordland Economic Miracle",
                EnabledVar = "BaseGame.Situation_Economy_Sordland_SordlandMiracle",
                Severity   = "Low",
                Description =
                    "索德兰正在经历前所未有的经济腾飞。工厂的机器昼夜不停，商店的橱窗琳琅满目，城市的天际线不断刷新，乡村的道路延伸到每个角落。社会各个阶层的生活水平都有显著提高：冰箱、洗衣机和电视机走进千家万户，时装、珠宝和高档家具不再是少数人的专属。曾经笼罩全国的经济衰退，如今只是过眼云烟。",
                    DescriptionEn = "Sordland is undergoing an unprecedented economic take-off. Factory machines run day and night, shop windows are full of goods, the city skyline keeps renewing itself, and country roads stretch to every corner. Living standards have risen markedly across every class of society: refrigerators, washing machines and televisions enter countless homes, and fashion, jewellery and fine furniture are no longer the preserve of the few. The recession that once hung over the whole country is now nothing but a passing cloud now."
            },

            
            
            
            
            
            
            
            
            
            new SituationDef {
                NameInDb   = "Economy_CapitalControls",
                Title      = "资本管制",
                TitleEn    = "Capital Controls",
                EnabledVar = ThreeMoreDecreeCore.SitCapitalControls,
                Severity   = "Medium",     
                Description =
                    "跨境大额转账与外币兑换须事先申请临时性配额，外汇储备的失血因此被摁住，本币汇率的压力随之缓解；代价是外贸结算变慢、外资进场意愿受挫。",
                    DescriptionEn = "Large cross-border transfers and foreign-currency exchange now require a temporary quota applied for in advance; the drain on foreign reserves is thus curbed, and pressure on the local currency's exchange rate eases. The price is slower settlement of foreign trade and reduced foreign investment appetite."
            },
            new SituationDef {
                NameInDb   = "Economy_ExpandedWorkersCompensation",
                Title      = "劳工保障网",
                TitleEn    = "Workers' Safety Net",
                EnabledVar = ThreeMoreDecreeCore.SitExpandedWorkersComp,
                Severity   = "Low",        
                Description =
                    "雇主被强制为全职与临时工缴纳失业及工伤保险，失去岗位的工人第一次有了可以依凭的收入来源，工厂里的伤残也不再只由工人一家承担。",
                    DescriptionEn = "Employers are compelled to pay unemployment and work-injury insurance for full-time and temporary workers alike. Consequently, workers who lose their posts have, for the first time, a source of income to fall back on, and injury in the factory is no longer borne by the worker's family alone."
            },
            new SituationDef {
                NameInDb   = "Economy_PowerGridModernization",
                Title      = "电力设施现代化",
                TitleEn    = "Power Grid Modernization",
                EnabledVar = ThreeMoreDecreeCore.SitPowerGridModernization,
                Severity   = "Low",        
                Description =
                    "国家主干输电网络全面翻新，变电站与配电容量的增容改造已完成，风电与光伏机组并网发电。只要再有一次调度失误才会出现的区域性停电，如今已不再被列入议事日程。",
                    DescriptionEn = "The national trunk transmission network has been fully refurbished, substation and distribution capacity upgrades are complete, and wind and solar units are feeding power into the grid. Regional blackouts that a single further dispatch error would have brought on are now no longer on the agenda."
            },
            new SituationDef {
                NameInDb   = "Economy_LarenDam_LowGeneration",
                Title      = "拉伦大坝：发电量低",
                TitleEn    = "Laren Dam: Low Generation",
                EnabledVar = ThreeMoreDecreeCore.SitLarenDamLow,
                Severity   = "High",       
                Description =
                    "拉伦大坝的年发电量长期低于设计值，机组效率已落后于同期投运的其它水电枢纽。它在电网中占的份额越小，进口燃料就越需要顶上这块缺口。",
                    DescriptionEn = "The Laren Dam's annual output has long fallen short of its design capacity, and its unit efficiency now trails that of other hydroelectric hubs commissioned in the same period. The smaller its share of the grid, the more imported fuel must be burned to cover the shortfall."
            },
            new SituationDef {
                NameInDb   = "Economy_SollDam_MediumGeneration",
                Title      = "索尔大坝：发电量中",
                TitleEn    = "Soll Dam: Medium Generation",
                EnabledVar = ThreeMoreDecreeCore.SitSollDamMedium,
                Severity   = "Medium",     
                Description =
                    "索尔大坝依旧是全国最大的水力发电源，每年的出力都足以支撑大霍尔索德与洛伦的工业用电。只是三十多年的运行、乏善可陈的维护，已让它的发电量滑落到中等水平。",
                    DescriptionEn = "The Soll Dam is still the country's largest source of hydroelectric power, whose output is enough to support the industrial power demand of Greater Holsord and Lorren every year. But more than thirty years of operation and lackluster maintenance have let its generation slip to a medium level."
            },
            new SituationDef {
                NameInDb   = "Economy_ValgenDam_MediumGeneration",
                Title      = "瓦尔根大坝：发电量中",
                TitleEn    = "Valgen Dam: Medium Generation",
                EnabledVar = ThreeMoreDecreeCore.SitValgenDamMedium,
                Severity   = "Medium",     
                Description =
                    "瓦尔根大坝承担着格鲁尼与贝吉亚两地的调峰任务，出力常年维持在中等区间。它的检修窗口一旦与上游来水错开，全国电网的余量就会立刻变薄。",
                    DescriptionEn = "The Valgen Dam carries the peak-shaving task for Gruni and Bergia, and its output maintains middle every year. Once its maintenance window misses the upstream inflow, the national grid's margin thins at once."
            },
            new SituationDef {
                NameInDb   = "Economy_PowerSupply_Restricted",
                Title      = "全国电力供应：限制",
                TitleEn    = "National Power Supply: Restricted",
                EnabledVar = ThreeMoreDecreeCore.SitPowerSupplyRestricted,
                Severity   = "High",       
                Description =
                    "全国电网的可用容量已低于安全余量，部分地区开始实施轮流限电，工业生产被迫在用电高峰期减产。工厂随即开始自备柴油发电机，进口燃料的开支压在了本就紧张的外汇上。",
                    DescriptionEn = "Available capacity on the national grid has dropped below the safety margin, some regions have begun rolling blackouts, and industrial production is forced to cut output at peak hours. Factories promptly start running their own diesel generators, and the cost of imported fuel weighs on already strained foreign exchange."
            },
            new SituationDef {
                NameInDb   = "Economy_PowerSupply_Adequate",
                Title      = "全国电力供应：充足",
                TitleEn    = "National Power Supply: Adequate",
                EnabledVar = ThreeMoreDecreeCore.SitPowerSupplyAdequate,
                Severity   = "Medium",     
                Description =
                    "全国的发电量足以覆盖当前的工业与民用需求，但在用电高峰与机组检修重叠的月份，调度余量所剩无几。主干输电网的老化让这份平衡显得格外脆弱。",
                    DescriptionEn = "The country's generation is enough to cover current industrial and domestic demand, but in months when peak demand overlaps with unit maintenance, little dispatch margin remains. Ageing of the trunk transmission grid makes this balance particularly fragile."
            },
            new SituationDef {
                NameInDb   = "Economy_PowerSupply_Surplus",
                Title      = "全国电力供应：溢出",
                TitleEn    = "National Power Supply: Surplus",
                EnabledVar = ThreeMoreDecreeCore.SitPowerSupplySurplus,
                Severity   = "Low",        
                Description =
                    "现代化的主干电网把新增的水电、风电与光伏机组全部纳入了输送体系，全国的可用容量已超出当前负荷，调度余量充足。工业扩张不必再为电力瓶颈让步，进口燃料的需求也随之回落。",
                    DescriptionEn = "The modernised trunk grid has integrated all the newly added hydro, wind and solar units into the transmission system; available capacity now exceeds current load, and dispatch margin is ample. Industrial expansion no longer has to give way to a power bottleneck, and demand for imported fuel falls accordingly."
            },
            
            
            
            
            
            
            
            new SituationDef {
                NameInDb   = "Law_Corruption_Admin_1",
                Title      = "行政系统腐败：无孔不入",
                TitleEn    = "Corruption in the Administration: Pervasive",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackAdmin, 1),
                Severity   = "High",
                OverviewCategory = "Law",
                Description =
                    "打印费、停车费甚至座椅费，这些未经法律允许，原则上也不可能被允许的公然索贿行为在事实上构成了多数中底层政府雇员的主要收入来源，这不但极大恶化了政府在国民眼中的公信力，还为走私、犯罪、颠覆分子乃至于恐怖分子得以逃脱法网而大开方便之门，进而威胁国家安全。",
                    DescriptionEn = "Printing fees, parking fees, even seat fees — these open solicitations for money are not permitted by law and in principle. Yet they are the main source of income for most lower- and mid-ranking civil servants. This erodes public trust in the government and opens the door for smugglers, criminals, subversives and even terrorists to evade the law, threatening national security in turn."
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Admin_2",
                Title      = "行政系统腐败：决疣溃痈",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackAdmin, 2),
                Severity   = "High",
                OverviewCategory = "Law",
                Description =
                    "在洛伦、贝吉亚乃至大霍尔索德的多数经办窗口，基层雇员虽多少顾忌明面查处，不再事事公开伸手，但借故拖延、反复退件与变相收费依然普遍。企业和市民大多已习惯将额外打点视作办事成本，部分海关与地方关卡的执法漏洞也持续被走私者利用，严重侵蚀税收与政府公信力。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Admin_3",
                Title      = "行政系统腐败：明推暗就",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackAdmin, 3),
                Severity   = "Medium",
                OverviewCategory = "Law",
                Description =
                    "大多数基层人员在公开场合会照章拒收钱物。但在实际的证照审批、税务核验与货检流程中，托熟人、塞小费与加急费仍是不成文的捷径。表面上行政秩序尚可维持，私下的寻租空间却依旧稳定存在，令普通民众对公平办事心存疑虑。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Admin_4",
                Title      = "行政系统腐败：燕过留痕",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackAdmin, 4),
                Severity   = "Medium",
                OverviewCategory = "Law",
                Description =
                    "随着收据核销、编号登记与窗口公示逐步推开，直接当面索贿的现象显著减少，更多的是转而通过虚报差旅、转包采购或私下收受节礼以获益。这类做法虽更隐蔽，却往往会在票据与往来账目中留下可供追查的线索。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Admin_5",
                Title      = "行政系统腐败：癣疥之疾",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackAdmin, 5),
                Severity   = "Low",
                OverviewCategory = "Law",
                Description =
                    "索德兰多数重要部门与市镇窗口已能严格依章履职，市民办理登记、纳税和许可手续普遍不再需要额外打点。偶发的吃拿卡要虽不免损害局部观感，却已不足以影响整体行政运作。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Admin_6",
                Title      = "行政系统腐败：弊绝风清",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackAdmin, 6),
                Severity   = "Low",
                OverviewCategory = "Law",
                Description =
                    "日常索贿和灰色收费已基本绝迹，跨境货运与商业注册均按规定流转。尽管官僚体系依然保留着繁琐的一面，但清廉可靠的日常行政正持续巩固市民对政府的信任。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Donation_1",
                Title      = "政治献金问题：贪墨成风",
                TitleEn    = "Political Donations: Embezzlement Rife",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackDonation, 1),
                Severity   = "High",
                OverviewCategory = "Law",
                Description =
                    "私人政治献金在索德兰实在不是什么罕见之物，豪车、别墅、奢侈品......几乎每个议员身上或家中多少都会有那么几样，这种现象太过于常见，以至于有时连本党党魁都需要通过一些小小的\"尊重\"来团结本党。长此以往，国民将彻底失去对于索德兰体制的容忍与信任。",
                    DescriptionEn = "Private political donations are hardly a rarity in Sordland: luxury cars, villas, fine goods... Almost every MP has a few of them on his person or at home. The practice is so common that sometimes even a party leader needs a small show of \"respect\" to hold his own party together. At this rate, citizens will lose all trust in the Sordish system and no longer tolerate its failings."
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Donation_2",
                Title      = "政治献金问题：政以贿成",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackDonation, 2),
                Severity   = "High",
                OverviewCategory = "Law",
                Description =
                    "大国民议会内的多数党团高度依赖金主资金支持。立法审议与内阁人事频繁受制于私下交易，普通选民的诉求正被边缘化，公众对代议体制的信任持续走低。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Donation_3",
                Title      = "政治献金问题：因缘为市",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackDonation, 3),
                Severity   = "Medium",
                OverviewCategory = "Law",
                Description =
                    "公开的豪车与房产馈赠已受到舆论忌惮，索德兰政坛转而依赖更合规的利益置换。大型企业通过合法渠道资助选战、党刊与地方活动，换取工程招标中的优先照顾。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Donation_4",
                Title      = "政治献金问题：假公济私",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackDonation, 4),
                Severity   = "Medium",
                OverviewCategory = "Law",
                Description =
                    "直接的现金献金在大国民议会内已基本绝迹。大额资金更多被包装为公益基金、顾问薪酬与政策研讨费用，少数议员则利用预算拨付、考察名额或地方配额悄然照顾旧日赞助者。只要不闹上头版或触及党纪底线，这类公私不分的偏袒往往被视作惯例而遭默许。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Donation_5",
                Title      = "政治献金问题：投桃报李",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackDonation, 5),
                Severity   = "Low",
                OverviewCategory = "Law",
                Description =
                    "各党竞选财务与献金来源已纳入申报，捐款上限和账目公开大幅压缩了暗箱空间。寡头仍会资助立场相近的议员开展宣讲或印制小册子，相关代表也会在听证会上代为发声，但大多限于公开的利益表达。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Donation_6",
                Title      = "政治献金问题：门无私谒",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackDonation, 6),
                Severity   = "Low",
                OverviewCategory = "Law",
                Description =
                    "索德兰已建立严格的政党财务与游说登记制度，议员的资产变化、外部酬金及竞选资金皆须定期向公众披露。无论是国内寡头，还是来自异国他乡的商业代表或代言人，均无法再以私人献金左右大国民议会议程。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Capacity_1",
                Title      = "反腐败能力：千疮百孔",
                TitleEn    = "Anti-Corruption Capacity: Riddled with Holes",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackCapacity, 1),
                Severity   = "High",
                OverviewCategory = "Law",
                Description =
                    "索德兰没有任何针对腐败的立法或监督机构，反腐败能力的缺失所致使的制度性失明又反过来导致腐败问题的日益猖獗，唯一能约束官僚、政府雇员与国营企业领导的是很勉强的党纪和他们自己的良心。",
                    DescriptionEn = "The country has no anti-corruption legislation and no oversight body to enforce it. This lack of anti-corruption capacity has bred a form of institutional blindness, which in turn allows corrupt practices to spread unchecked. The only restraints on bureaucrats, civil servants and the heads of state-owned enterprises are a strained party discipline and their own consciences."
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Capacity_2",
                Title      = "反腐败能力：弊车羸马",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackCapacity, 2),
                Severity   = "High",
                OverviewCategory = "Law",
                Description =
                    "索德兰虽已出台零星反腐条例并设临时稽查组，然而监察机关面对庞大人脉网络往往难以推进。现有监督框架名义上已经存在，却几乎没有实质威慑。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Capacity_3",
                Title      = "反腐败能力：浮光掠影",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackCapacity, 3),
                Severity   = "Medium",
                OverviewCategory = "Law",
                Description =
                    "相关部门已开始不时对官僚机构进行抽查，报纸上也不乏高调披露的贪渎案件。然而多数调查仍停留在账面比对与运动式整肃，往往只触及边缘人员，很少溯及高层决策链条。一旦舆论焦点转移，旧有的规避手法便会卷土重来，长期制度性纠偏依然缺位。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Capacity_4",
                Title      = "反腐败能力：差强人意",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackCapacity, 4),
                Severity   = "Medium",
                OverviewCategory = "Law",
                Description =
                    "索德兰已建立成型的反腐法规、审计复核与司法追责程序，对中下层官僚形成了切实约束。不过调查权限仍受政治考量与人手不足的限制，一旦牵涉高层派系或核心机构，追责往往难以为继。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Capacity_5",
                Title      = "反腐败能力：粲然可观",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackCapacity, 5),
                Severity   = "Low",
                OverviewCategory = "Law",
                Description =
                    "依托完备成文法、独立审计机构与专责侦查部门，索德兰的反腐体系已能稳定运转。权钱交易的违法成本明显上升，虽仍有少数领域待理顺，整体约束力已相当可靠。"
            },
            new SituationDef {
                NameInDb   = "Law_Corruption_Capacity_6",
                Title      = "反腐败能力：洞隐烛微",
                EnabledVar = CorruptionSituations.TierVar(CorruptionCore.TrackCapacity, 6),
                Severity   = "Low",
                OverviewCategory = "Law",
                Description =
                    "立法、审计、侦查与司法彼此制衡，索德兰的反腐体系已具备高度的专业水准与独立性。哪怕是层层嵌套的转包合同或经由他国中转的异常资金也难以避开跨部门联合稽核。公共财政与公职操守正受到稳定的制度保障。"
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

        
        
        internal const int IdxCapitalControls          = 34;
        internal const int IdxExpandedWorkersComp      = 35;
        internal const int IdxPowerGridModernization   = 36;
        internal const int IdxLarenDamLow              = 37;
        internal const int IdxSollDamMedium            = 38;
        internal const int IdxValgenDamMedium          = 39;
        internal const int IdxPowerSupplyRestricted    = 40;
        internal const int IdxPowerSupplyAdequate      = 41;
        internal const int IdxPowerSupplySurplus       = 42;
        
        
        
        internal const int IdxCorruptionAdmin1          = 43;
        internal const int IdxCorruptionAdmin2          = 44;
        internal const int IdxCorruptionAdmin3          = 45;
        internal const int IdxCorruptionAdmin4          = 46;
        internal const int IdxCorruptionAdmin5          = 47;
        internal const int IdxCorruptionAdmin6          = 48;
        internal const int IdxCorruptionDonation1       = 49;
        internal const int IdxCorruptionDonation2       = 50;
        internal const int IdxCorruptionDonation3       = 51;
        internal const int IdxCorruptionDonation4       = 52;
        internal const int IdxCorruptionDonation5       = 53;
        internal const int IdxCorruptionDonation6       = 54;
        internal const int IdxCorruptionCapacity1       = 55;
        internal const int IdxCorruptionCapacity2       = 56;
        internal const int IdxCorruptionCapacity3       = 57;
        internal const int IdxCorruptionCapacity4       = 58;
        internal const int IdxCorruptionCapacity5       = 59;
        internal const int IdxCorruptionCapacity6       = 60;

        
        internal const int FirstRegionDef = 24;
        
        internal const int RegionDefCount = 10;
        
        internal const int FirstAlwaysOnDef = 34;

        



        internal static bool DefActive(int i)
        {
            if (i < 0 || i >= Defs.Length) return false;
            if (i >= FirstRegionDef && i < FirstRegionDef + RegionDefCount)
            {
                try { return EconomyConfig.NewRegionsEnabledOn; } catch { return false; }
            }
            return true;
        }

        


        internal static int[] ActiveIndices()
        {
            var list = new List<int>(Defs.Length);
            for (int i = 0; i < Defs.Length; i++) if (DefActive(i)) list.Add(i);
            return list.ToArray();
        }

        
        internal static int ActiveCount
        {
            get { return ActiveIndices().Length; }
        }

        
        internal static int Count { get { return ActiveCount; } }

        

        internal static string EnabledVarAt(int i)
        {
            if (i < 0 || i >= Defs.Length || !DefActive(i)) return null;
            return Defs[i].EnabledVar;
        }

        
        internal static string TitleAt(int i)
        {
            
            
            
            
            if (i < 0 || i >= Defs.Length) return "?";
            return L10n.T(Defs[i].Title, Defs[i].TitleEn);
        }

        private static ManualLogSource _log;
        private static bool _loggedInject, _loggedSkip, _loggedProbe;
        
        private static bool _shapeWarnedProbe;
        private static int _baseItems = -1, _addedItems;

        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();
        private static bool _busConfigured;

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            var t = Reflect.FindType(asm, "EntityDataManager");
            if (t == null) { miss++; Warn("[OI][situation] EntityDataManager not found"); return; }
            var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
            if (m == null)
            {
                
                
                
                
                
                
                miss++;
                VeinsInject.Register(BusOwner, "SituationData",
                    Defs != null && Defs.Length > 0 ? Defs[0].NameInDb : null, BuildAllEntries,
                    null, () => CampaignGate.BlockedFor(CampaignMode.BaseOnly));
                
                
                
                
                
                VeinsInject.AddAfterDataReady(() => Post_LoadData(null));
                Warn("[OI][situation] LoadDataFromTextAssets 不存在（4.0.0）⇒ 改注册 VeinsInject 载荷 table=SituationData（Route B）"
                     + "；解析层自证改挂 VeinsInject.AfterDataReady（旧 Post_LoadData 的等价物）");
                Info("[OI][situation] 4.0.0 载荷自述：defs=" + ActiveCount + " marker="
                     + (Defs != null && Defs.Length > 0 ? Defs[0].NameInDb : "(null)"));
                return;
            }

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
                
                
                int[] act = ActiveIndices();
                for (int k = 1; k < act.Length; k++) sb.Append(",{").Append(BuildAny(act[k])).Append('}');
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

                
                
                
                
                
                
                
                
                
                var itemProp = list.GetType() == null ? null : list.GetType().GetProperty("Item");
                if (itemProp == null)
                {
                    if (!_shapeWarnedProbe)
                    {
                        _shapeWarnedProbe = true;
                        Warn("[OI][situation][runtime] 仪器不可用：SituationsData（类型="
                             + (list.GetType() == null ? "?" : list.GetType().Name)
                             + "，total=" + total + "）取不到 Item 属性 ⇒ **本次不判失败**"
                             + "（三态：读不到 ⇒ 不判失败）；下次数据就绪会再试。");
                    }
                    return;
                }

                int hit = 0;
                var missing = new StringBuilder();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                {
                    for (int i = 0; i < total; i++)
                    {
                        object item;
                        try { item = itemProp.GetValue(list, new object[] { i }); } catch { continue; }
                        var name = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                        if (!string.IsNullOrEmpty(name)) seen.Add(name);
                    }
                }
                int[] actProbe = ActiveIndices();
                for (int k = 0; k < actProbe.Length; k++)
                {
                    int i = actProbe[k];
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
            
            
            int idTail = i <= 42 ? (i + 1) : (i + 1 + 6);
            sb.Append("\"Id\":\"0x010000CA0000B1").Append(idTail.ToString("X2")).Append("\",");
            
            sb.Append("\"Path\":\"Sordland/Situations\",");
            sb.Append("\"IsWIP\":false,");                       
            sb.Append(L10n.T("\"Notes\":\"Oikonomia 新增局势词条\",", "\"Notes\":\"New Situation entries added by Oikonomia\","));
            sb.Append("\"NameInDatabase\":\"").Append(d.NameInDb).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"}");
            
            
            
            sb.Append(VeinsInject.StoryPackFragment("StoryPack_Main"));
            sb.Append(",\"SituationProperties\":{");
            sb.Append("\"Title\":\"").Append(Esc(L10n.T(d.Title, d.TitleEn))).Append("\",");
            sb.Append("\"Description\":\"").Append(Esc(L10n.T(d.Description, d.DescriptionEn))).Append("\",");
            
            
            sb.Append("\"IsEnabledVariable\":\"").Append(d.EnabledVar).Append("\",");
            sb.Append("\"IsNotificationActive\":false,");
            sb.Append("\"SituationSeverityString\":\"").Append(d.Severity).Append("\"");
            sb.Append("},");
            sb.Append("\"OverviewCategoryProperties\":{\"OverviewCategoryString\":\"").Append(d.OverviewCategory ?? "Economy").Append("\"}");
            return sb.ToString();
        }

        




        private static string BuildAllEntries()
        {
            int[] act = ActiveIndices();
            if (act.Length <= 0) return null;
            var sb = new StringBuilder();
            sb.Append('{').Append(BuildAny(act[0])).Append('}');
            for (int k = 1; k < act.Length; k++) sb.Append(",{").Append(BuildAny(act[k])).Append('}');
            return sb.ToString();
        }

        internal static string JoinNames()
        {
            var sb = new StringBuilder();
            int[] act = ActiveIndices();
            for (int k = 0; k < act.Length; k++) { if (k > 0) sb.Append(','); sb.Append(Defs[act[k]].NameInDb); }
            return sb.ToString();
        }

        
        internal static string[] Names
        {
            get
            {
                int[] act = ActiveIndices();
                var a = new string[act.Length];
                for (int k = 0; k < act.Length; k++) a[k] = Defs[act[k]].NameInDb;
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
