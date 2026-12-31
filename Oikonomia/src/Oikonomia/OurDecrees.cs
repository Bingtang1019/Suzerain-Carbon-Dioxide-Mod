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
    














































    internal static class OurDecrees
    {
        internal const string PanelName = "Panel_OikonomiaDecrees";
        
        internal static string PanelTitle => L10n.T("总统令", "Presidential Decrees");

        







        internal const int MaxDecrees = 2;

        


        internal const int DecreeCount = 64;

        




        internal const int TaxCreditDecreeIndex = 3;

        



        internal const int AntitrustDecreeIndex = 6;

        


        internal const int AirshipDecreeIndex = 5;

        





        internal static string RoadDecreeTitle => L10n.T("新建并维护全国高速主干道", "Construct and Maintain National Highways");
        internal static string AirshipDecreeTitle => L10n.T("大霍尔索德地区飞艇旅游业计划", "Greater Holsord Regional Airship Tourism Program");
        internal static string AntitrustDecreeTitle => L10n.T("反垄断法", "Anti-Trust Measures");

        
        
        
        
        internal static string CapitalControlTitle => L10n.T("资本外流管制法", "Restrict Capital Outflow");
        internal static string WorkersCompTitle => L10n.T("工伤与失业保险扩面法", "Expand Workers' Compensation and Unemployment Insurance");
        internal static string CleanEnergyTitle => L10n.T("能源清洁与电网现代化法", "Clean Energy and Grid Modernization Drive");
        
        internal const int CapitalControlDecreeIndex = ThreeMoreDecreeCore.CapitalIndex;
        
        internal const int WorkersCompDecreeIndex = ThreeMoreDecreeCore.WorkersIndex;
        
        internal const int CleanEnergyDecreeIndex = ThreeMoreDecreeCore.CleanEnergyIndex;

        



        internal const string ForeignSeizureSigned = "BaseGame.OI_Dec_ForeignSeizureSigned";

        

        internal static void DeclareAll()
        {
            try { ArticyVars.DeclareBool(ForeignSeizureSigned); } catch { }
        }

        
        internal static readonly string[] DecreeNames = new string[DecreeCount];
        private static readonly string[] DecreeTitles;
        private static readonly string[] DecreeDescriptions;
        private static readonly string[] DecreeEffects;
        private static readonly string[] DecreeCosts;

        static OurDecrees()
        {
            DecreeTitles = new string[DecreeCount];
            DecreeDescriptions = new string[DecreeCount];
            DecreeEffects = new string[DecreeCount];
            DecreeCosts = new string[DecreeCount];
            RebuildDecreeTexts();
        }

        
        private static string _textsLang;

        






        private static void RebuildDecreeTexts()
        {
            _textsLang = L10n.Lang;
            for (int i = 0; i < DecreeCount; i++)
            {
                DecreeNames[i] = "Decree_OI_Our" + (i + 1).ToString("D2");
                if (i == 0)
                {
                    DecreeTitles[0] = L10n.T("没收外国产业", "Confiscation of Foreign Industry");
                    DecreeDescriptions[0] =
                        L10n.T("索德兰在国际上的敌人并不鲜见，他们通常贪婪而卑鄙的觊觎着索德兰的富足与丰饶，", "Sordland has no shortage of foreign enemies, who maliciously covet the great wealth of our republic. ")
                        + L10n.T("而试图通过合同代管、交叉持股、离岸信托、名义股东、代持协议等手段来控制我国的关键产业。", "Such enemies are actively attempting to control our key industries through contract custodianship, cross-shareholdings, shell trusts, front men, holding agreements, and other such schemes. ")
                        + L10n.T("可以通过一项法令，针对某些外国和国际组织的不友好行为，索德兰政府可以对不友好国家在索德兰的资产实施“临时管理”。", "A new decree would allow the government to place the assets of unfriendly states in Sordland under \"temporary administration\" in response to unfriendly conduct by certain foreign states and international organizations.");
                    DecreeCosts[0] = L10n.T("提供 2 政府预算", "Provides 2 Government Budget");
                    
            
            
            
            
            DecreeEffects[0] = ForeignSeizureSigned + " = true;\\nBaseGame.GovernmentBudget += 2;";
                }
                else if (i == 1)
                {
                    
                    
                    
                    DecreeTitles[1] = L10n.T("对索尔大坝进行现代化改造", "Modernize the Soll Dam");
                    DecreeDescriptions[1] =
                        L10n.T("索尔大坝在过去三十年以来作为全国最大的水力发电源。可以通过一项法令，要求过去曾承担此工程的", "The Soll Dam has served as the nation's largest source of hydroelectric power for the past thirty years. A decree could direct the firms that once undertook this project, ")
                        + L10n.T("索德兰国营建筑公司、索德兰电力公司和加松能源，或者通过对全国有对应资质的企业发起招标，", "the Sordish State Corporation, the Sordish Grid Corporation, and Gasom, or alternatively, a contractor chosen by open bidding from among all qualified enterprises in the country, ")
                        + L10n.T("对索尔大坝进行修缮工作并引入更先进的水力发电技术与相关机组。", "to carry out repair works on the Soll Dam, introducing more advanced hydroelectric technology and associated generating units in the process.");
                    DecreeCosts[1] = L10n.T("花费 2 政府预算", "Costs 2 Government Budget");
                    DecreeEffects[1] = TwoDecrees.HydroEnact;
                }
                else if (i == 2)
                {
                    
                    
                    
                    
                    DecreeTitles[2] = L10n.T("对经济作物种植发起大规模补贴计划", "Large-Scale Cash Crop Subsidies");
                    DecreeDescriptions[2] =
                        L10n.T("索德兰长期以来的农业禀赋被多年前迫在眉睫的粮食自给需求所忽视了。可以通过一项法令，", "Sordland's long-standing agricultural endowment has been neglected due to the pressing need for food self-sufficiency in the past. We could issue a decree ")
                        + L10n.T("对全国的种植业从事者加以对烟叶、棉花、花生等特定经济作物的系统性补贴来改善之，", "to remedy this by aiding Sordish farmers with a comprehensive subsidy program for specific cash crops such as tobacco, cotton and peanuts, ")
                        + L10n.T("这将通过发动各地高校农学院或农业相关专业在周边农村开设实践活动或修建实验田，", "implemented through mobilizing agricultural colleges and related departments at regional universities to run field courses or lay out experimental plots in the surrounding countryside, ")
                        + L10n.T("以及税收减免、设备采购、下游企业对接与政府兜底收购机制来得以实现。", "as well as through tax relief, equipment procurement, ties with processing industries and a government-backed guaranteed purchase program");
                    DecreeCosts[2] = L10n.T("花费 3 政府预算", "Costs 3 Government Budget");
                    DecreeEffects[2] = TwoDecrees.AgriEnact;
                }
                else if (i == 3)
                {
                    
                    
                    
                    
                    DecreeTitles[3] = L10n.T("定向投资税收抵免", "Targeted Investment Tax Credit");
                    DecreeDescriptions[3] =
                        L10n.T("长期以来，企业的投资回报率被税负和经济衰弱所拖累，对投资的悲观态度又反过来抑制经济增长。", "For a long time corporate investment returns have been dragged down by the tax burden and a weak economy, and pessimism toward investment has in turn held back economic growth. ")
                        + L10n.T("可以通过一项法令，对于乐意在相应白名单行业中加以投资的企业，给予最高达 35% 的", "A decree would seek to overturn the situation by granting enterprises willing to invest in the designated industries a targeted tax credit of up to 35%, ")
                        + L10n.T("定向税收抵免额度，以极大激活民间资本的活力。", "thereby spurring private investment.");
                    DecreeCosts[3] = L10n.T("花费 5 政府预算", "Costs 5 Government Budget");
                    DecreeEffects[3] = TaxCredit.Enact;
                }
                else if (i == 4)
                {
                    
                    
                    
                    
                    
                    
                    DecreeTitles[4] = RoadDecreeTitle;
                    DecreeDescriptions[4] =
                        L10n.T("索德兰的公路网仍停留在战后重建时期的骨架，且因在阿方索执政时期缺乏维护而致使物流能力逐年愈发低下，", "Sordland's road network is still little more than the skeletal network of the Soll era, and the lack of maintenance during the Alphonso administration has left its logistics capacity steadily worsening, ")
                        + L10n.T("群众也同样饱受此苦。可以通过一项法令，以大霍尔索德为起点新建多条高速主干道，", "a burden the public also bears. The administration could pass a decree to build several new main highways starting from Greater Holsord, ")
                        + L10n.T("并向路政部门追加养护经费以提振全国物流能力与群众舆论。", "and to increase maintenance funding for the road authorities, boosting national logistics capacity and improving public opinion.");
                    DecreeCosts[4] = L10n.T("花费 4 政府预算", "Costs 4 Government Budget");
                    DecreeEffects[4] = ThreeDecrees.RoadEnact;
                }
                else if (i == 5)
                {
                    
                    
                    
                    DecreeTitles[5] = AirshipDecreeTitle;
                    DecreeDescriptions[5] =
                        L10n.T("索德兰在战后重建时期曾从国外进口了近百艘飞艇以用于在道路残破的时期运送物资，", "During the post-war reconstruction, Sordland imported nearly a hundred airships from abroad to haul supplies in the years when the roads lay in ruins, ")
                        + L10n.T("但在那之后，其便随着飞机的问世而只能蒙尘于博物馆。", "but with the coming of the airplane they have been left to gather dust in museums ever since. ")
                        + L10n.T("可以通过一项法令，在大霍尔索德兴建两座系留塔与一座观景航站，", "We could issue a decree to construct two mooring towers and a scenic terminal in Greater Holsord, ")
                        + L10n.T("开辟环霍尔斯盆地与沿洛伦河谷的观光航线。", "to open sightseeing routes around the Holsord Basin and along the Lorren Valley, ")
                        + L10n.T("并就尚能使用的飞艇加以修缮与翻新，交由新建的一家国营飞艇航旅公司进行运营。", "and to repair and refurbish still usable airships, which would then be operated by a newly-established state-owned airship travel company.");
                    DecreeCosts[5] = L10n.T("花费 3 政府预算", "Costs 3 Government Budget");
                    DecreeEffects[5] = ThreeDecrees.AirshipEnact;
                }
                else if (i == 6)
                {
                    
                    
                    
                    
                    
                    
                    
                    DecreeTitles[6] = AntitrustDecreeTitle;
                    DecreeDescriptions[6] =
                        L10n.T("各类辛迪加、托拉斯或康采恩无时无刻不让中小企业在原料、运输与信贷上同时受制于人。", "Syndicates, trusts and concerns of every kind hold small and medium enterprises hostage in raw materials, transport and credit all at once. ")
                        + L10n.T("而贸易与商业监管措施之少，使不公平竞争几乎无从追究。", "And with so few measures regulating trade and commerce, unfair competition is all but impossible to prosecute. ")
                        + L10n.T("可以通过一项法令，授权司法部设立一个独立的竞争与反垄断检察署，", "A decree may be issued authorizing the Ministry of Justice to establish an independent Competition and Anti-Trust Prosecution Office, ")
                        + L10n.T("对滥用市场支配地位、掠夺性定价与交叉持股实施强制拆分，并对违法所得课以罚金。", "empowering the latter to break up firms that abuse market dominance, practice predatory pricing or hold cross-shareholdings, and to impose fines for unlawful gains.");
                    DecreeCosts[6] = L10n.T("花费 2 政府预算", "Costs 2 Government Budget");
                    DecreeEffects[6] = ThreeDecrees.AntitrustEnact;
                }
                else if (i >= TaxBillsMoveCore.FirstDecreeIndex
                         && i < TaxBillsMoveCore.FirstDecreeIndex + TaxBillsMoveCore.BillCount)
                {
                    
                    
                    
                    
                    
                    
                    
                    int t = i - TaxBillsMoveCore.FirstDecreeIndex;
                    DecreeTitles[i] = TaxBillsMoveCore.Bills[t].Title;
                    DecreeDescriptions[i] = TaxBillsMoveCore.DescriptionOf(t);
                    DecreeCosts[i] = TaxBillsMoveCore.CostTextOf(t);
                    DecreeEffects[i] = TaxBillsMoveCore.EnactOf(t);
                }
                else if (i == CapitalControlDecreeIndex)
                {
                    
                    
                    
                    
                    
                    
                    DecreeTitles[i] = CapitalControlTitle;
                    DecreeDescriptions[i] =
                        L10n.T("经济波动有可能引发大规模的资金外逃，进而导致外汇储备锐减与本币汇率承压。", "Economic volatility can set off large-scale capital flight, which in turn sharply drains our foreign exchange reserves and puts pressure on the exchange rate of the national currency. ")
                        + L10n.T("可以通过一项法令，通过事先对跨境大额转账与外币兑换实施临时性配额限制，", "We could avert such risks with a decree that imposes temporary limits, in advance, on large cross-border transfers and foreign currency exchange, ")
                        + L10n.T("以稳定金融秩序并保护国内银行体系的流动性。", "so as to stabilize the financial order and protect the liquidity of the domestic banking system.");
                    DecreeCosts[i] = "";
                    DecreeEffects[i] = ThreeMoreDecrees.CapitalEnact;
                }
                else if (i == WorkersCompDecreeIndex)
                {
                    
                    
                    DecreeTitles[i] = WorkersCompTitle;
                    DecreeDescriptions[i] =
                        L10n.T("由于经济衰退所导致的裁员潮与缺乏保障的作业环境，越来越多的工人失去基本收入来源。", "Because of the waves of layoffs brought on by the recession and unsafe working conditions, more and more workers are losing their basic source of income. ")
                        + L10n.T("可以通过一项法令，强制雇主为全职与临时工缴纳失业及工伤保险，以建立更稳固的社会安全网。", "A decree could be passed compelling employers to pay for unemployment and work-injury insurance for both full-time and temporary workers, thereby building a more solid social safety net.");
                    DecreeCosts[i] = L10n.T("花费 1 政府预算", "Costs 1 Government Budget");
                    DecreeEffects[i] = ThreeMoreDecrees.WorkersEnact;
                }
                else if (i == CleanEnergyDecreeIndex)
                {
                    
                    
                    
                    
                    DecreeTitles[i] = CleanEnergyTitle;
                    DecreeDescriptions[i] =
                        L10n.T("尽管目前全国电力供应尚属充足，但老化的主干输电网络已构成潜在的能源瓶颈，", "Although the national electricity supply is still adequate for now, the aging trunk transmission network has become a looming energy bottleneck, ")
                        + L10n.T("进而制约了未来工业扩张的抗风险能力。可以通过一项法令，通过全面翻新国家主干电网、", "which in turn undermines the resilience of future industrial expansion. An overhaul of the national trunk grid can be initiated by a decree, ")
                        + L10n.T("对电力基础设施加以增容改造并补充风电与光伏设施，以提升整体电网韧性并巩固长期能源安全。", "which would expand the capacity of the power infrastructure and add wind and solar facilities, to raise the resilience of the grid as a whole and bolster long-term energy security.");
                    DecreeCosts[i] = L10n.T("花费 2 政府预算", "Costs 2 Government Budget");
                    DecreeEffects[i] = ThreeMoreDecrees.CleanEnergyEnact;
                }
                else
                {
                    
                    
                    
                    
                    
                    DecreeTitles[i] = L10n.T("备用法令 · ", "Standby Decree · ") + (i + 1).ToString("D2");
                    DecreeDescriptions[i] = L10n.T("备用占位法令，暂无正文与效果。", "Standby placeholder decree, currently without text or effect.");
                    DecreeCosts[i] = "";
                    DecreeEffects[i] = "";
                }
            }
        }

        





        private static void EnsureDecreeTexts()
        {
            if (!string.Equals(_textsLang, L10n.Lang, StringComparison.Ordinal)) RebuildDecreeTexts();
        }

        








        internal static string TitleOf(string decreeName)
        {
            EnsureDecreeTexts();          
            return OurDecreeNamePlan.TitleOf(decreeName, DecreeTitles);
        }

        
























        private static bool HasApprovals(int decreeIndex)
        {
            return decreeIndex >= 0 && decreeIndex < DecreeCount;
        }

        
        private static int RealDecreeCount() { int n = 0; for (int i = 0; i < DecreeCount; i++) if (HasApprovals(i)) n++; return n; }

        




        private static int ScriptDecreeCount() { int n = 0; for (int i = 0; i < DecreeCount; i++) if (!string.IsNullOrEmpty(DecreeEffects[i])) n++; return n; }

        private static ManualLogSource _log;
        private static bool _loggedPanel, _loggedDecrees, _loggedRuntime;
        private static bool _loggedApprChars, _loggedApprs;
        
        private static bool _loggedGate;
        
        private static int _preFailCount;

        
        
        private static bool _loggedDecisions, _loggedConditional;
        
        private static bool _loggedRuntimeDecision, _loggedRuntimeConditional;

        
        
        private static bool _loggedPolicies;
        
        private static int _basePolicyItems = -1;
        private static int _addedPolicies;
        
        private static bool _loggedRuntimePolicies;

        
        
        
        private static Assembly _interopAsm;
        private static bool _loggedGameTypeMiss;
        
        private static bool _loggedCoexist;
        




        private static int _baseDecisionItems = -1;
        private static int _baseConditionalItems = -1;
        
        private static int _addedDecisions, _addedConditional;
        
        private static List<string> _staticContractErrors;

        
        
        internal const string ApprovalCharAssembly = "OI_ApprovalChar_Assembly";
        internal const string ApprovalCharCourt = "OI_ApprovalChar_SupremeCourt";

        
        private static string ApprovalEntityName(int decreeIndex, string institution)
        {
            return "OI_Approval_" + DecreeNames[decreeIndex] + "_" + institution;
        }

        




        private static Type FindGameType(string name)
        {
            try
            {
                if (_interopAsm != null)
                {
                    var t0 = Reflect.FindType(_interopAsm, name);
                    if (t0 != null) return t0;
                }
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        var t = a.GetType(name, false);
                        if (t != null) { _interopAsm = a; return t; }
                    }
                    catch { }
                }
            }
            catch { }
            if (!_loggedGameTypeMiss)
            {
                _loggedGameTypeMiss = true;
                try
                {
                    _log?.LogWarning("[OI][decree] 游戏类型查找失败：" + name
                        + "（★ 归因纪律：4.0.0 已**删除**该类型名 —— 这不是「interop 程序集未就绪」，"
                        + "程序集在 BepInEx\\interop 里齐全且四级回退已试过；"
                        + "Lua 助手请走 ArticyVars.HelperType()（{VeinsLuaHelper, ArticyLuaHelper}），"
                        + L10n.T("若那样仍失败才说明 VeinsLuaHelper 也不可用）", "if that also fails, it means VeinsLuaHelper is unavailable as well)"));
                }
                catch { }
            }
            return null;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwner = "Oikonomia.OurDecrees";

        




        private const int BusPrioInject = 120;

        
        private const int BusPrioRuntimeProbe = 100;

        
        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();
        private static bool _busConfigured;

        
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
                
                try { _log?.LogWarning("[OI][decree][bus] Configure 失败（订阅仍继续，但可能没有 [bus] 日志）："
                    + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }

        





        internal static void DisposeBusSubs()
        {
            for (int i = _busSubs.Count - 1; i >= 0; i--)
            { try { _busSubs[i].Dispose(); } catch { } }
            _busSubs.Clear();
        }

        
        private static object BusArg0(PatchContext ctx)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && a.Length > 0 ? a[0] : null; }
            catch { return null; }
        }

        
        
        
        
        
        
        
        
        
        
        
        

        private static bool _loggedGateBlocked;
        private static bool _loggedContractRefusal;
        private static bool _loggedNoDecisionContent, _loggedNoConditionalContent;
        private static bool _postLoadVerified;

        







        private static bool BaseOnlyGate()
        {
            bool blocked;
            try { blocked = !CampaignGate.DataInjectionAllowed(CampaignMode.BaseOnly); }
            catch { return false; }        
            if (blocked && !_loggedGateBlocked)
            {
                _loggedGateBlocked = true;
                try
                {
                    _log.LogInfo("[OI][decree][gate] 4.0.0 载荷闸门阻断：CampaignGate=" + CampaignGate.Describe()
                                 + " ⇒ 本次表装载不注入（7 个根全部跳过，与分析器无关）");
                }
                catch { }
            }
            return blocked;
        }

        
        private static string FirstNameOr(List<string> names, string fallback)
        {
            try
            {
                if (names != null)
                    for (int i = 0; i < names.Count; i++)
                        if (!string.IsNullOrEmpty(names[i])) return names[i];
            }
            catch { }
            return fallback;
        }

        





        private static string BuildDecisionEntries()
        {
            var errs = GetStaticContractErrors();
            if (errs != null && errs.Count > 0)
            {
                RefuseByContract(errs, "DecisionData");
                return null;
            }
            if (OurDecisions.DecisionCount == 0)
            {
                if (!_loggedNoDecisionContent)
                {
                    _loggedNoDecisionContent = true;
                    _log.LogInfo("[OI][decision][skip] 本轮无决策条目要注（决策内容全部来自 cfg 驱动的子模块，"
                                 + "当前全部关闭）⇒ 决策表零字节写入（不是失败）");
                }
                return null;
            }
            string payload = OurDecisions.BuildDecisionItems();
            if (!_loggedDecisions)
            {
                _loggedDecisions = true;
                _log.LogInfo("[OI][decision][payload] entries=" + OurDecisions.DecisionCount
                             + " head=" + (payload != null && payload.Length > 240 ? payload.Substring(0, 240) : payload));
            }
            return payload;
        }

        




        private static string BuildConditionalEntries()
        {
            var errs = GetStaticContractErrors();
            if (errs != null && errs.Count > 0)
            {
                RefuseByContract(errs, "ConditionalInstructionData");
                return null;
            }
            if (OurDecisions.ConditionalCount == 0)
            {
                if (!_loggedNoConditionalContent)
                {
                    _loggedNoConditionalContent = true;
                    _log.LogInfo("[OI][conditional][skip] 本轮无条件指令要注（内容全部来自 cfg 驱动的子模块，"
                                 + "当前全部关闭）⇒ 条件指令表零字节写入（不是失败）");
                }
                return null;
            }
            string payload = OurDecisions.BuildConditionalItems();
            if (!_loggedConditional)
            {
                _loggedConditional = true;
                _log.LogInfo("[OI][conditional][payload] entries=" + OurDecisions.ConditionalCount
                             + " head=" + (payload != null && payload.Length > 240 ? payload.Substring(0, 240) : payload));
            }
            return payload;
        }

        





        private static string BuildPolicyEntries()
        {
            if (!PillarPolicies.Injectable)
            {
                try { PillarPolicies.LogSkipReasonOnce(_log); } catch { }
                return null;
            }
            string payload = PillarPolicies.BuildItems();
            if (!_loggedPolicies)
            {
                _loggedPolicies = true;
                _log.LogInfo("[OI][pillar][policy][payload] entries=" + PillarPolicies.Rows.Length
                             + " marker=" + PillarPolicies.NamePrefix);
            }
            return payload;
        }

        
        private static void RefuseByContract(List<string> errs, string table)
        {
            if (_loggedContractRefusal) return;
            _loggedContractRefusal = true;
            try
            {
                _log.LogError("[OI][decision][contract] 拒绝注入 " + table
                    + "（决策表与条件指令表**同进同退**，政策表不受此闸影响）"
                    + " owner=OI errors=" + errs.Count
                    + " :: " + DecisionContract.Join(errs));
            }
            catch { }
        }

        private static void CaptureDecisionStats() { CaptureStats("DecisionData", ref _baseDecisionItems, ref _addedDecisions); }
        private static void CaptureConditionalStats() { CaptureStats("ConditionalInstructionData", ref _baseConditionalItems, ref _addedConditional); }
        private static void CapturePolicyStats() { CaptureStats("PolicyData", ref _basePolicyItems, ref _addedPolicies); }

        






        private static void CaptureStats(string table, ref int baseItems, ref int added)
        {
            try
            {
                int before, after, merged, already, gated;
                if (!VeinsInject.TryGetPayloadStats(table, out before, out after, out merged, out already, out gated))
                    return;
                if (before >= 0 && after >= before)
                {
                    baseItems = before;
                    added = after - before;
                }
            }
            catch { }
        }

        













        internal static OurDecreeUiPolicy.PoisonScan ScanPoisonedDecrees()
        {
            var scan = new OurDecreeUiPolicy.PoisonScan { Total = -1, NullProps = 0, FirstBadName = null };
            try
            {
                var edm = FindGameType("EntityDataManager");
                if (edm == null) return scan;                       
                object list = Reflect.Static(edm, "DecreesData");
                if (list == null) return scan;
                int n = CountMembers(list);
                if (n < 0) return scan;
                scan.Total = n;
                for (int i = 0; i < n; i++)
                {
                    object item = ItemAt(list, i);
                    
                    bool poison;
                    if (item == null) poison = true;
                    else poison = Reflect.Prop(item, "DecreeProperties") == null;
                    if (!poison) continue;
                    scan.NullProps++;
                    if (scan.FirstBadName == null)
                        scan.FirstBadName = item == null ? L10n.T("<null 条目>", "<null entry>") : DecreeNameOf(item);
                }
            }
            catch {  }
            return scan;
        }

        








        private static void PostLoadVerifyOnce()
        {
            if (_postLoadVerified) return;
            _postLoadVerified = true;
            Post_LoadData(null);
        }

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            _interopAsm = asm;   
            DeclareAll();        
            var t = Reflect.FindType(asm, "EntityDataManager");
            if (t == null) { miss++; _log.LogWarning("[OI][decree] EntityDataManager not found"); return; }
            var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
            if (m == null)
            {
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                miss++;
                
                
                
                VeinsInject.Register(BusOwner, "OneTimeDecreesPanelData", PanelName, BuildPanelJson,
                    null, BaseOnlyGate);
                VeinsInject.Register(BusOwner, "DecreeData", DecreeNames[0], BuildDecreesJson,
                    null, BaseOnlyGate);
                VeinsInject.Register(BusOwner, "DecreeApprovalCharacterData", ApprovalCharName(0), BuildApprovalCharsJson,
                    null, BaseOnlyGate);
                VeinsInject.Register(BusOwner, "DecreeApprovalData", "OI_Approval_" + DecreeNames[0] + "_1", BuildApprovalsJson,
                    null, BaseOnlyGate);

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                string decisionMarker = FirstNameOr(OurDecisions.DecisionNames(), OurDecisions.DecisionMarker);
                string conditionalMarker = FirstNameOr(OurDecisions.ConditionalNames(), OurDecisions.ConditionalMarker);

                VeinsInject.Register(BusOwner, "DecisionData", decisionMarker,
                    BuildDecisionEntries, CaptureDecisionStats, BaseOnlyGate);
                VeinsInject.Register(BusOwner, "ConditionalInstructionData", conditionalMarker,
                    BuildConditionalEntries, CaptureConditionalStats, BaseOnlyGate);
                VeinsInject.Register(BusOwner, "PolicyData", PillarPolicies.NamePrefix,
                    BuildPolicyEntries, CapturePolicyStats, BaseOnlyGate);

                
                
                
                
                
                
                
                
                
                
                VeinsInject.AddAfterDataReady(PostLoadVerifyOnce);

                _log.LogWarning("[OI][decree] LoadDataFromTextAssets 不存在（4.0.0）⇒ 改注册 VeinsInject 载荷"
                                + "（**7 张表**：OneTimeDecreesPanelData / DecreeData / DecreeApprovalCharacterData /"
                                + " DecreeApprovalData / DecisionData / ConditionalInstructionData / PolicyData，Route B）"
                                + "；决策表 marker=" + decisionMarker + "，条件指令表 marker=" + conditionalMarker
                                + "；闸门=CampaignGate.DataInjectionAllowed(BaseOnly)+决策契约校验+政策 Injectable"
                                + "；加载后自证=VeinsInject.AfterDataReady（旧 Post_LoadData 的等价物）");
                return;
            }
            try
            {
                EnsureBus();
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioInject, ctx => Pre_LoadData(BusArg0(ctx))));
                _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioRuntimeProbe, ctx => Post_LoadData(BusArg0(ctx))));
                ok++;
                _log.LogInfo("[OI][decree] mounted panel=" + PanelName + " decrees=" + DecreeNames.Length
                    + " real=" + RealDecreeCount() + " withScript=" + ScriptDecreeCount()
                    + " max=" + MaxDecrees);

                
                
                
                try
                {
                    int titleOk = 0;
                    var badNames = new StringBuilder();
                    for (int i = 0; i < DecreeNames.Length; i++)
                    {
                        string titleNow = TitleOf(DecreeNames[i]);
                        if (string.Equals(titleNow, DecreeTitles[i], StringComparison.Ordinal)
                            && !string.IsNullOrEmpty(titleNow))
                            titleOk++;
                        else
                        {
                            if (badNames.Length > 0) badNames.Append("，");
                            badNames.Append(DecreeNames[i]).Append("⇒").Append(titleNow ?? "(null)");
                        }
                    }
                    int probe = AirshipDecreeIndex;
                    _log.LogInfo("[OI][decree][title] 代号→中文名 " + titleOk + "/" + DecreeNames.Length + " 命中"
                        + "｜例：" + DecreeNames[probe] + " ⇒ " + (TitleOf(DecreeNames[probe]) ?? "(null)")
                        + (titleOk == DecreeNames.Length ? " ✓" : " ✘ 失配：" + badNames));
                }
                catch (Exception e2) { _log.LogWarning("[OI][decree][title] 自证异常（已吞）：" + e2.Message); }
            }
            catch (Exception e) { miss++; _log.LogWarning("[OI][decree] patch failed: " + e.Message); }
        }

        
















        private static void Pre_LoadData(object __0)
        {
            if (__0 == null) return;

            
            string stage = "gate";
            try
            {
                if (CampaignGate.BlockedFor(CampaignMode.BaseOnly))
                {
                    if (!_loggedGate)
                    {
                        _loggedGate = true;
                        
                        _log.LogInfo("[OI][decree][gate] owner=Oikonomia mode=BaseOnly kind=DLC => STOP（法令注入跳过）");
                    }
                    return;
                }

                stage = "builder=panel";
                string panelPayload = BuildPanelJson();
                if (!_loggedPanel) _log.LogInfo("[OI][decree][payload] " + (panelPayload.Length > 320 ? panelPayload.Substring(0, 320) : panelPayload));
                stage = "inject=panel";
                InjectRoot(__0, "OneTimeDecreesPanelDataJson", PanelName, panelPayload, ref _loggedPanel, "panel");

                stage = "builder=decrees";
                string decreesPayload = BuildDecreesJson();
                stage = "inject=decrees";
                InjectRoot(__0, "DecreesDataJson", DecreeNames[0], decreesPayload, ref _loggedDecrees, "decrees");

                
                
                stage = "builder=approvalChars";
                string apprCharsPayload = BuildApprovalCharsJson();
                stage = "inject=approvalChars";
                InjectRoot(__0, "DecreeApprovalCharacterDataJson", ApprovalCharName(0), apprCharsPayload, ref _loggedApprChars, "approvalChars");

                stage = "builder=approvals";
                string apprsPayload = BuildApprovalsJson();
                stage = "inject=approvals";
                InjectRoot(__0, "DecreeApprovalDataJson", "OI_Approval_" + DecreeNames[0] + "_1", apprsPayload, ref _loggedApprs, "approvals");

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                stage = "contract=decisions";
                var contractErrors = GetStaticContractErrors();
                if (contractErrors != null && contractErrors.Count > 0)
                {
                    
                    _log.LogError("[OI][decision][contract] 拒绝注入 DecisionsDataJson / ConditionalInstructionDataJson"
                        + " owner=OI errors=" + contractErrors.Count
                        + " :: " + DecisionContract.Join(contractErrors));
                }
                else
                {
                    
                    
                    
                    
                    
                    
                    
                    stage = "builder=decisions";
                    string decisionsPayload = OurDecisions.DecisionCount == 0 ? null : OurDecisions.BuildDecisionItems();
                    if (decisionsPayload == null)
                    {
                        if (!_loggedNoDecisionContent)
                        {
                            _loggedNoDecisionContent = true;
                            _log.LogInfo("[OI][decision][skip] 本轮无决策条目要注 ⇒ 决策表零字节写入（不是失败）");
                        }
                    }
                    else
                    {
                        stage = "inject=decisions";
                        InjectArrayRoot(__0, OurDecisions.DecisionsRoot, OurDecisions.DecisionMarker,
                            decisionsPayload, ref _loggedDecisions, "decision",
                            ref _baseDecisionItems, ref _addedDecisions);
                    }

                    stage = "builder=conditional";
                    string conditionalPayload = OurDecisions.ConditionalCount == 0 ? null : OurDecisions.BuildConditionalItems();
                    if (conditionalPayload == null)
                    {
                        if (!_loggedNoConditionalContent)
                        {
                            _loggedNoConditionalContent = true;
                            _log.LogInfo("[OI][conditional][skip] 本轮无条件指令要注 ⇒ 条件指令表零字节写入（不是失败）");
                        }
                    }
                    else
                    {
                        stage = "inject=conditional";
                        InjectArrayRoot(__0, OurDecisions.ConditionalRoot, OurDecisions.ConditionalMarker,
                            conditionalPayload, ref _loggedConditional, "conditional",
                            ref _baseConditionalItems, ref _addedConditional);
                    }
                }

                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                stage = "policies";
                if (PillarPolicies.Injectable)
                {
                    stage = "builder=policies";
                    string policiesPayload = PillarPolicies.BuildItems();
                    stage = "inject=policies";
                    InjectArrayRoot(__0, PillarPolicies.Root, PillarPolicies.Marker,
                        policiesPayload, ref _loggedPolicies, "policy",
                        ref _basePolicyItems, ref _addedPolicies);
                }
                else
                {
                    
                    PillarPolicies.LogSkipReasonOnce(_log);
                }
            }
            catch (Exception e)
            {
                
                
                
                try
                {
                    _preFailCount++;
                    if (_preFailCount == 1)
                    {
                        _log.LogWarning("[OI][decree][pre] stage=" + stage
                            + " 捕获异常（已吞，不阻断后续 prefix 与游戏加载）："
                            + e.GetType().Name + ": " + e.Message + " | " + e.StackTrace);
                    }
                    else
                    {
                        _log.LogWarning("[OI][decree][pre] stage=" + stage
                            + " 捕获异常（累计第 " + _preFailCount + " 次，已吞）："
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
                
                
                
                
                
                
                OurDecreePanel.OnDataReady();

                
                NormalizeChiefJustice();
                var edm = FindGameType("EntityDataManager");
                if (edm == null) return;

                object panels = Reflect.Static(edm, "OneTimeDecreesPanelData");
                int pn = Reflect.ListCount(panels);
                int pHit = CountMatches(panels, PanelName);

                object decrees = Reflect.Static(edm, "DecreesData");
                int dn = Reflect.ListCount(decrees);
                int dHit = CountMatches(decrees, DecreeNames[0]);

                if (!_loggedRuntime)
                {
                    _loggedRuntime = true;
                    _log.LogInfo("[OI][decree][runtime] panelList=" + pn + " ourPanel=" + pHit
                        + " | decreeList=" + dn + " ourDecrees=" + dHit);
                    
                    
                    
                    
                    ProbeRealDecrees(decrees);
                }

                
                VerifyDecisionsInRuntime(edm);

                
                VerifyPillarPoliciesInRuntime(edm);
            }
            catch (Exception e) { _log.LogWarning("[OI][decree][runtime] probe failed: " + e.Message); }
        }

        













        private static void VerifyPillarPoliciesInRuntime(object edm)
        {
            try
            {
                if (edm == null) return;
                if (_addedPolicies <= 0) return;                 
                if (_loggedRuntimePolicies) return;

                object list = Reflect.Static(edm, "PoliciesData");
                int total = Reflect.ListCount(list);
                var itemProp = list == null ? null : list.GetType().GetProperty("Item");

                var found = new Dictionary<string, object>(StringComparer.Ordinal);
                if (itemProp != null && total > 0)
                {
                    for (int i = 0; i < total; i++)
                    {
                        object item;
                        try { item = itemProp.GetValue(list, new object[] { i }); } catch { continue; }
                        var nm = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                        if (nm == null) continue;
                        if (nm.StartsWith(PillarPolicies.NamePrefix, StringComparison.Ordinal)) found[nm] = item;
                    }
                }

                _loggedRuntimePolicies = true;
                _log.LogInfo("[OI][pillar][policy][runtime] PoliciesData 条数=" + total
                    + "（过滤后口径；政策表无未过滤入口 ⇒ 无「基线+新增」判据）"
                    + " 本轮新增=" + _addedPolicies + " 按名前缀命中=" + found.Count);

                int bad = 0;
                for (int i = 0; i < PillarPolicies.Rows.Length; i++)
                {
                    var key = PillarPolicies.Rows[i].RegionKey;
                    var name = PillarPolicies.NameFor(key);
                    object item;
                    if (!found.TryGetValue(name, out item))
                    {
                        bad++;
                        _log.LogError("[OI][pillar][policy][runtime] ✘ " + name
                            + " 不在 PoliciesData 里 ⇒ 条目不会出现在 Overview（被 StoryPack 过滤 / IsWIP / JSON 坏？）");
                        continue;
                    }
                    var props = Reflect.Prop(item, "PolicyProperties");
                    var title = Reflect.Str(Reflect.Prop(props, "Title"));
                    var varName = Reflect.Str(Reflect.Prop(props, "IsEnabledVariable"));
                    var id = Reflect.Str(Reflect.Prop(item, "Id"));
                    var cat = Reflect.Prop(item, "OverviewCategory");
                    bool enabled = Reflect.ToInt(Reflect.Prop(item, "IsEnabled")) != 0;

                    bool titleOk = string.Equals(title, PillarPolicies.TitleFor(key), StringComparison.Ordinal);
                    bool idOk = true;   
                    string want;
                    try { want = PillarPolicies.IdFor(name); } catch { want = null; }
                    if (!string.IsNullOrEmpty(id) && want != null)
                        idOk = string.Equals(id, want, StringComparison.OrdinalIgnoreCase);
                    if (!titleOk || !idOk) bad++;

                    _log.LogInfo("[OI][pillar][policy][runtime] "
                        + (titleOk && idOk ? "✓ " : "✘ ") + name
                        + " Id=" + (id ?? "(null)") + "（期望 " + (want ?? "?") + (idOk ? "）" : " ✘）")
                        + " Title=" + (title ?? "(null)") + (titleOk ? "" : "（期望 " + PillarPolicies.TitleFor(key) + " ✘）")
                        + " 开关变量=" + (varName ?? "(null)")
                        + " 分类=" + (cat == null ? "(null)" : cat.ToString())
                        + " 此刻IsEnabled=" + enabled + "（玩家未点卡 ⇒ 期望 False）");
                }
                _log.LogInfo("[OI][pillar][policy][runtime] 判定：" + (bad == 0
                    ? "三条都进了表且 Title/Id 逐字对得上 ⇒ 点完该地区后 IsEnabled 转 true 就会出现在 Currently Active ✓"
                    : (bad + " 条不符 ⇒ 见上面 ✘ 行")));
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][pillar][policy][runtime] probe failed: " + e.GetType().Name + ": " + e.Message); }
                catch { }
            }
        }

        private static int CountMatches(object list, string needle)
        {
            try
            {
                int n = Reflect.ListCount(list);
                var itemProp = list == null ? null : list.GetType().GetProperty("Item");
                if (itemProp == null) return -1;
                int hit = 0;
                for (int i = 0; i < n; i++)
                {
                    object item = itemProp.GetValue(list, new object[] { i });
                    var name = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (name != null && name.IndexOf(needle, StringComparison.Ordinal) >= 0) hit++;
                }
                return hit;
            }
            catch { return -1; }
        }

        
        
        
        
        
        
        private static void ProbeRealDecrees(object decrees)
        {
            try
            {
                int n = Reflect.ListCount(decrees);
                var itemProp = decrees == null ? null : decrees.GetType().GetProperty("Item");
                if (itemProp == null)
                {
                    _log.LogWarning("[OI][decree][21313] 读不到 DecreesData 的元素访问器 —— 逐条回读跳过");
                    return;
                }

                var want = new Dictionary<string, int>(StringComparer.Ordinal);
                
                
                
                
                
                for (int i = 0; i < DecreeCount; i++)
                    if (HasApprovals(i)) want[DecreeNames[i]] = i;

                var found = new Dictionary<string, int>(StringComparer.Ordinal);
                for (int i = 0; i < n; i++)
                {
                    object item;
                    try { item = itemProp.GetValue(decrees, new object[] { i }); } catch { continue; }
                    var nm = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (nm == null || !want.ContainsKey(nm)) continue;

                    var props = Reflect.Prop(item, "DecreeProperties");
                    var title = Reflect.Str(Reflect.Prop(props, "Title"));
                    var cost = Reflect.Str(Reflect.Prop(props, "CostText"));
                    var enact = Reflect.Str(Reflect.Prop(props, "OnDecreeEnact")) ?? "";
                    int stmts = CountStatements(enact);
                    bool multiline = enact.IndexOf('\n') >= 0;
                    found[nm] = i;

                    _log.LogInfo("[OI][decree][21313] decree[" + want[nm] + "] name=" + nm
                        + " title=" + (title ?? "(null)") + " cost=" + (cost ?? "(null)")
                        + " enactStmts=" + stmts + " multiline=" + multiline + " enactLen=" + enact.Length
                        + " :: " + (enact.Length > 160 ? enact.Substring(0, 160) + "…" : enact));
                }
                foreach (var kv in want)
                    if (!found.ContainsKey(kv.Key))
                        _log.LogError("[OI][decree][21313] ★ 法令 " + kv.Value + " 未出现在 DecreesData：" + kv.Key
                            + " ⇒ 注入或解析失败，面板里看不到它");
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][decree][21313] ProbeRealDecrees 异常（已吞）：" + e.Message); } catch { }
            }
        }

        
        private static int CountStatements(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            int n = 0, i = 0;
            while ((i = s.IndexOf(';', i)) >= 0) { n++; i++; }
            return n == 0 ? 1 : n;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static void VerifyDecisionsInRuntime(object edm)
        {
            try
            {
                if (edm == null) return;

                
                object allDec = Reflect.Static(edm, "AllDecisionsData");
                object decFiltered = Reflect.Static(edm, "DecisionsData");
                object allCond = Reflect.Static(edm, "AllConditionalInstructionData");
                object condFiltered = Reflect.Static(edm, "ConditionalInstructionData");

                var decCheck = InspectTable(allDec, decFiltered, OurDecisions.DecisionMarker,
                                            _baseDecisionItems, _addedDecisions,
                                            "DecisionsDataJson", "decision");
                var condCheck = InspectTable(allCond, condFiltered, OurDecisions.ConditionalMarker,
                                             _baseConditionalItems, _addedConditional,
                                             "ConditionalInstructionDataJson", "conditional");

                if (!_loggedRuntimeDecision && decCheck.Touched)
                {
                    _loggedRuntimeDecision = true;
                    _log.LogInfo(decCheck.Line);
                }
                if (!_loggedRuntimeConditional && condCheck.Touched)
                {
                    _loggedRuntimeConditional = true;
                    _log.LogInfo(condCheck.Line);
                }

                
                if (!_loggedCoexist)
                {
                    _loggedCoexist = true;
                    var g3 = FullTableAssert(allDec, "DecisionsDataJson");
                    if (g3 != null) _log.LogError(g3);

                    var g3c = FullTableAssert(allCond, "ConditionalInstructionDataJson");
                    if (g3c != null) _log.LogError(g3c);

                    
                    
                    
                    _log.LogInfo("[COEXIST] OI:decisions=+" + _addedDecisions
                        + " cond=+" + _addedConditional
                        + " | tables=" + decCheck.TableLine() + " / " + condCheck.TableLine());
                }
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][decision][runtime] verify failed: " + e.GetType().Name + ": " + e.Message); }
                catch { }
            }
        }

        
        private sealed class TableCheck
        {
            public bool Touched;                  
            public bool AllNull, FilteredNull;    
            public int AllCount = -1, FilteredCount = -1;
            public int OursInAll, OursInFiltered; 
            public int NullId, NullPath, NullPacks, BadIdForm;
            public int BaseItems = -1, Added;
            public string TableName, Tag;

            





            public bool CountChecked { get { return BaseItems >= 0 && !AllNull; } }
            public bool CountOk { get { return !CountChecked || AllCount == BaseItems + Added; } }

            public bool FieldsOk { get { return NullId == 0 && NullPath == 0 && NullPacks == 0; } }

            




            public bool VisibleOk
            {
                get
                {
                    if (!FilteredNull && OursInFiltered == Added && Added > 0) return AllNull || OursInAll == OursInFiltered;
                    return false;
                }
            }

            public string Line
            {
                get
                {
                    return "[OI][" + Tag + "][runtime] table=" + TableName
                        + " allNull=" + AllNull + " n=" + AllCount
                        + " base=" + BaseItems + " ours=" + OursInAll
                        + " filteredNull=" + FilteredNull + " filtered=" + FilteredCount
                        + " oursFiltered=" + OursInFiltered
                        + " storyPacksOk=" + (OursInFiltered - NullPacks)
                        + " idOk=" + (OursInFiltered - NullId - BadIdForm)
                        + " countOk=" + (CountChecked ? CountOk.ToString() : "skip(no-unfiltered-list)")
                        + " fieldsOk=" + FieldsOk + " visibleOk=" + VisibleOk;
                }
            }
            public string TableLine()
            {
                return Tag + "(all=" + AllCount + " filtered=" + FilteredCount + " oursFiltered=" + OursInFiltered + ")";
            }
        }

        



        private static TableCheck InspectTable(object allList, object filteredList, string marker,
                                               int baseItems, int added, string tableName, string tag)
        {
            var c = new TableCheck();
            c.TableName = tableName;
            c.Tag = tag;
            c.BaseItems = baseItems;
            c.Added = added;
            c.Touched = added > 0;

            c.AllNull = allList == null;
            c.FilteredNull = filteredList == null;
            c.AllCount = c.AllNull ? -1 : Reflect.ListCount(allList);
            c.FilteredCount = c.FilteredNull ? -1 : Reflect.ListCount(filteredList);

            
            
            c.OursInFiltered = ScanTable(filteredList, marker, ref c.NullId, ref c.NullPath, ref c.NullPacks, ref c.BadIdForm);

            
            int d1 = 0, d2 = 0, d3 = 0, d4 = 0;
            c.OursInAll = c.AllNull ? 0 : ScanTable(allList, marker, ref d1, ref d2, ref d3, ref d4);
            return c;
        }

        










        private static object StoryPacksOf(object item)
        {
            if (item == null) return null;
            var root = Reflect.Prop(item, "StoryPacks");
            if (root != null) return root;
            var abp = Reflect.Prop(item, "AppBundleProperties");
            return abp == null ? null : Reflect.Prop(abp, "StoryPacks");
        }

        private static int ScanTable(object list, string marker,
                                     ref int nullId, ref int nullPath, ref int nullPacks, ref int badIdForm)
        {
            try
            {
                int n = Reflect.ListCount(list);
                if (n <= 0) return 0;
                var itemProp = list.GetType().GetProperty("Item");
                if (itemProp == null) return -1;

                int hit = 0;
                for (int i = 0; i < n; i++)
                {
                    object item;
                    try { item = itemProp.GetValue(list, new object[] { i }); }
                    catch { continue; }
                    if (item == null) continue;

                    var name = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (name == null || name.IndexOf(marker, StringComparison.Ordinal) < 0) continue;
                    hit++;

                    var id = Reflect.Str(Reflect.Prop(item, "Id"));
                    if (string.IsNullOrEmpty(id)) nullId++;
                    else if (!DecisionContract.IsValidId(id)) badIdForm++;

                    var path = Reflect.Str(Reflect.Prop(item, "Path"));
                    if (string.IsNullOrEmpty(path)) nullPath++;

                    
                    
                    
                    if (StoryPacksOf(item) == null || Reflect.ListCount(StoryPacksOf(item)) <= 0) nullPacks++;
                }
                return hit;
            }
            catch { return -1; }
        }

        







        private static string FullTableAssert(object list, string tableName)
        {
            try
            {
                int n = Reflect.ListCount(list);
                if (n <= 0) return null;
                var itemProp = list.GetType().GetProperty("Item");
                if (itemProp == null) return null;

                var ids = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var names = new Dictionary<string, string>(StringComparer.Ordinal);
                var problems = new List<string>();

                for (int i = 0; i < n; i++)
                {
                    object item;
                    try { item = itemProp.GetValue(list, new object[] { i }); }
                    catch { continue; }
                    if (item == null) continue;

                    var name = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    var id = Reflect.Str(Reflect.Prop(item, "Id"));
                    bool ours = name != null
                        && (name.IndexOf(OurDecisions.DecisionMarker, StringComparison.Ordinal) >= 0
                            || name.IndexOf(OurDecisions.ConditionalMarker, StringComparison.Ordinal) >= 0);

                    if (!string.IsNullOrEmpty(id))
                    {
                        string prev;
                        if (ids.TryGetValue(id, out prev))
                        {
                            if (ours || prev.IndexOf("OI_", StringComparison.Ordinal) >= 0
                                   || prev.IndexOf("TP_", StringComparison.Ordinal) >= 0)
                            {
                                problems.Add("G3-IdDup table=" + tableName + " id=" + id
                                    + " between '" + prev + "' and '" + (name ?? "(null)") + "'");
                            }
                        }
                        else ids[id] = name ?? "(null)";
                    }

                    if (!string.IsNullOrEmpty(name))
                    {
                        string prev;
                        if (names.TryGetValue(name, out prev))
                        {
                            if (ours)
                            {
                                problems.Add("G3-NameDup table=" + tableName + " name=" + name + " (ours)");
                            }
                        }
                        else names[name] = name;
                    }

                    if (ours)
                    {
                        if (string.IsNullOrEmpty(id) || !DecisionContract.IsValidId(id))
                            problems.Add("G3-BadId table=" + tableName + " name=" + name + " id=" + (id ?? "(null)"));
                        var packsG3 = StoryPacksOf(item);
                        if (packsG3 == null || Reflect.ListCount(packsG3) <= 0)
                            problems.Add("G3-NullStoryPacks table=" + tableName + " name=" + name
                                + " —— 每次读取都会被 FilterByCurrentStoryPack(68 调用点) 丢掉");
                    }
                }

                if (problems.Count == 0) return null;
                return "[OI][coexist][G3] table=" + tableName + " scanned=" + n
                    + " problems=" + problems.Count + " :: " + string.Join(" | ", problems.ToArray());
            }
            catch (Exception e)
            {
                return "[OI][coexist][G3] table=" + tableName + " scan failed: " + e.GetType().Name + ": " + e.Message;
            }
        }

        
        private sealed class InjectStats
        {
            
            public int BaseItems = -1;
            
            public int Added;
        }

        





        private static void InjectRoot(object host, string prop, string marker, string payload, ref bool logged, string tag)
        {
            InjectCore(host, prop, marker, "[" + payload + "]", ref logged, tag, null);
        }

        







        private static void InjectArrayRoot(object host, string prop, string marker, string payloadArray,
                                            ref bool logged, string tag,
                                            ref int baseItems, ref int addedCount)
        {
            var stats = new InjectStats();
            InjectCore(host, prop, marker, payloadArray, ref logged, tag, stats);
            baseItems = stats.BaseItems;
            addedCount = stats.Added;
        }

        















        private static void InjectCore(object host, string prop, string marker, string payloadArray,
                                       ref bool logged, string tag, InjectStats stats)
        {
            string json = null;
            try
            {
                json = Reflect.Str(Reflect.Prop(host, prop));

                
                if (string.IsNullOrEmpty(json))
                {
                    if (!logged) { logged = true; _log.LogWarning("[OI][decree][" + tag + "] root empty/missing: " + prop); }
                    return;
                }
                if (!RootJson.IsWellFormed(json))
                {
                    
                    if (!logged)
                    {
                        logged = true;
                        _log.LogWarning("[OI][decree][" + tag + "][skip] reason=input-corrupt"
                            + " root=" + prop + " owner=OI chars=" + json.Length);
                    }
                    return;
                }

                
                if (json.IndexOf(marker, StringComparison.Ordinal) >= 0)
                {
                    if (!logged)
                    {
                        logged = true;
                        _log.LogInfo("[OI][decree][" + tag + "][skip] reason=already-present marker=" + marker
                            + " root=" + prop);
                    }
                    return;
                }

                
                int expectedNew = RootJson.ItemCount(payloadArray);
                int before = RootJson.ItemCount(json);

                
                string outp = RootJson.AppendItems(json, payloadArray);

                
                if (!RootJson.IsWellFormed(outp))
                {
                    if (!logged)
                    {
                        logged = true;
                        _log.LogError("[OI][decree][" + tag + "][ROLLBACK] reason=output-corrupt"
                            + " root=" + prop + " owner=OI wrote=false");
                    }
                    return;
                }
                int after = RootJson.ItemCount(outp);
                if (after != before + expectedNew)
                {
                    if (!logged)
                    {
                        logged = true;
                        _log.LogError("[OI][decree][" + tag + "][ROLLBACK] reason=count-mismatch"
                            + " exp=+" + expectedNew + " got=+" + (after - before)
                            + " (base=" + before + " out=" + after + ") root=" + prop + " owner=OI wrote=false");
                    }
                    return;
                }

                Reflect.SetPropOrField(host, prop, outp);
                string back = Reflect.Str(Reflect.Prop(host, prop));

                
                bool readOk = back != null && back.IndexOf(marker, StringComparison.Ordinal) >= 0;
                int backCount = back == null ? -1 : RootJson.ItemCount(back);
                if (!readOk || backCount != before + expectedNew)
                {
                    if (!logged)
                    {
                        logged = true;
                        _log.LogError("[OI][decree][" + tag + "][verify-fail] root=" + prop + " owner=OI"
                            + " readback=" + readOk + " count=" + backCount + " exp=" + (before + expectedNew));
                    }
                }

                
                if (stats != null) { stats.BaseItems = before; stats.Added = expectedNew; }

                if (!logged)
                {
                    logged = true;
                    int added = back == null ? -1 : back.Length - json.Length;
                    int hits = back == null ? -1 : CountOf(back, marker);
                    _log.LogInfo("[OI][decree][" + tag + "] injected chars=" + added
                        + " (" + json.Length + " -> " + (back == null ? -1 : back.Length) + ")"
                        + " markerHits=" + hits
                        + " readback=" + readOk
                        + " items=" + before + "->" + backCount + " (+" + expectedNew + ")");
                }
            }
            catch (Exception e)
            {
                
                
                try
                {
                    if (!logged)
                    {
                        logged = true;
                        
                        _log.LogError("[OI][decree][" + tag + "][ROLLBACK] reason=exception root=" + prop
                            + " owner=OI wrote=false :: " + e.GetType().Name + ": " + e.Message);
                    }
                }
                catch { }
            }
        }

        







        private static List<string> GetStaticContractErrors()
        {
            if (_staticContractErrors != null) return _staticContractErrors;
            var errs = new List<string>();
            try
            {
                errs.AddRange(OurDecisions.Validate(null, null, null));
            }
            catch (Exception e)
            {
                errs.Add("contract-validate threw " + e.GetType().Name + ": " + e.Message);
            }
            _staticContractErrors = errs;
            return errs;
        }

        private static int CountOf(string haystack, string needle)
        {
            int n = 0, i = 0;
            while ((i = haystack.IndexOf(needle, i, StringComparison.Ordinal)) >= 0) { n++; i += needle.Length; }
            return n;
        }

        private static string BuildPanelJson()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"Id\":\"0x010000CA0000C101\",");
            sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel\",");
            sb.Append("\"IsWIP\":false,");
            
            
            sb.Append("\"Notes\":\"").Append(L10n.T("Oikonomia 自建总统令面板", "Oikonomia custom decree panel")).Append("\",");
            sb.Append("\"NameInDatabase\":\"").Append(PanelName).Append("\"");
            
            
            
            
            sb.Append(VeinsInject.StoryPackFragment("StoryPack_Main"));
            sb.Append(",\"OneTimeDecreesPanelProperties\":{");
            sb.Append("\"Title\":\"").Append(PanelTitle).Append("\",");
            sb.Append("\"Subtitle\":\"").Append(L10n.T("我若甘心做这事，就有赏赐；若不甘心做，也是托付(Oikonomia)给我的。", "For if I do this willingly, I have a reward; but if unwillingly, a dispensation (Oikonomia) is committed to me.")).Append("\",");
            sb.Append("\"ConversationOnFinish\":\"\",");
            sb.Append("\"MaxNumberOfEnactedDecrees\":").Append(MaxDecrees).Append(",");
            sb.Append("\"PagedDecisionPanelOnFinish\":\"\"");
            sb.Append("}}");
            return sb.ToString();
        }

        













        private static string ApprovalCharName(int idx)
        {
            return VoteUiData.ApprovalCharName(idx);
        }

        
        private static string BuildApprovalCharsJson()
        {
            return VoteUiData.ApprovalCharsJson(VeinsInject.StoryPackFragment("StoryPack_Main"));
        }

        




        private static string BuildApprovalsJson()
        {
            string sp = VeinsInject.StoryPackFragment("StoryPack_Main");
            var sb = new StringBuilder();
            int seq = 0;
            for (int i = 0; i < DecreeNames.Length; i++)
            {
                if (!HasApprovals(i)) continue;
                string one = VoteUiData.ApprovalsJson(DecreeNames[i], seq + 1, sp);
                if (seq > 0) sb.Append(',');
                sb.Append(one);
                seq += VoteUiData.CardCount;
            }
            return sb.ToString();
        }

        








        private static string JsonSafe(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            if (s.IndexOf('"') < 0 && s.IndexOf('\\') < 0) return s;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string BuildDecreesJson()
        {
            EnsureDecreeTexts();          
            var sb = new StringBuilder();
            for (int i = 0; i < DecreeNames.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append("{");
                sb.Append("\"Id\":\"0x010000CA0000C2").Append((i + 1).ToString("X2")).Append("\",");
                sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decrees\",");
                sb.Append("\"IsWIP\":false,");
                sb.Append("\"Notes\":\"").Append(L10n.T("Oikonomia 自建法令", "Oikonomia custom decrees")).Append("\",");
                sb.Append("\"NameInDatabase\":\"").Append(DecreeNames[i]).Append("\",");
                sb.Append("\"DecreeProperties\":{");
                sb.Append("\"Title\":\"").Append(JsonSafe(DecreeTitles[i])).Append("\",");
                sb.Append("\"CostText\":\"").Append(JsonSafe(DecreeCosts[i])).Append("\",");
                sb.Append("\"IsEnabled\":\"\",");
                sb.Append("\"IsEnacted\":false,");
                sb.Append("\"Description\":\"").Append(JsonSafe(DecreeDescriptions[i])).Append("\",");
                
                sb.Append("\"OnDecreeEnact\":\"").Append(DecreeEffects[i]).Append("\",");
                
                
                
                if (HasApprovals(i))
                {
                    sb.Append("\"DecreeApprovals\":[");
                    sb.Append(VoteUiData.DecreeApprovalNames(DecreeNames[i]));
                    sb.Append("],");
                }
                else sb.Append("\"DecreeApprovals\":[],");
                
                
                
                
                
                
                sb.Append("\"HiddenUntilStepNo\":")
                    .Append(OurDecreeNamePlan.HiddenUntilStepNo(i)).Append(",");
                
                
                
                
                
                
                
                
                
                sb.Append("\"HiddenUntilTurnNo\":")
                    .Append(OurDecreeNamePlan.HiddenUntilTurnNo(i)).Append(",");
                sb.Append("\"AssignedDecreePanel\":\"").Append(PanelName).Append("\",");
                sb.Append("\"DecreeCategoryString\":\"None\",");
                
                
                
                
                
                
                sb.Append("\"ErrorValidationDatas\":[");
                
                if (string.IsNullOrEmpty(DecreeEffects[i]))
                    sb.Append("{\"ErrorMessage\":\"").Append(L10n.T("【占位】此法令暂不可签署。", "[Placeholder] This decree cannot be signed for now.")).Append("\",\"ErrorCondition\":\"1 == 1\"},");
                
                
                
                
                
                
                
                
                
                
                if (i == VoteUiData.ProbeDecreeIndex)
                    sb.Append("{\"ErrorMessage\":\"").Append(VoteUiData.ProbeErrorMessage)
                      .Append("\",\"ErrorCondition\":\"").Append(VoteUiData.ProbeErrorCondition).Append("\"},");
                
                
                
                
                
                
                
                if (i == AntitrustDecreeIndex)
                    sb.Append("{\"ErrorMessage\":\"")
                      .Append(L10n.T("尚无公平贸易和竞争委员会（须先颁布原版『公平贸易和竞争委员会』总统令），"
                             + "本法的检察署无从依附。",
                             "No Fair Trade and Competition Commission exists yet (the base-game 'Fair Trade and Competition Commission' decree must be enacted first), "
                             + "so this Act's prosecution office would have nothing to attach to."))
                      .Append("\",")
                      .Append("\"ErrorCondition\":\"BaseGame.Reform_PresiPower_Weak_FairTradeCommission == false\"},");
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                sb.Append("{\"ErrorMessage\":\"").Append(VoteUiData.GateParliamentMessage).Append("\",")
                  .Append("\"ErrorCondition\":\"").Append(VoteUiData.GatePassCondition(DecreeNames[i])).Append("\"},");
                sb.Append("{\"ErrorMessage\":\"").Append(VoteUiData.GateCourtMessage).Append("\",")
                  .Append("\"ErrorCondition\":\"").Append(VoteUiData.GateCourtCondition(DecreeNames[i])).Append("\"}");
                sb.Append("],");
                sb.Append("\"IsNotificationActive\":false,");
                sb.Append("\"DecreeCounselCondition\":\"\",");
                sb.Append("\"DecreeCounselConversation\":\"\",");
                sb.Append("\"DecreeCounselConfirmationText\":\"\"");
                sb.Append("}");
                sb.Append(VeinsInject.StoryPackFragment("StoryPack_Main"));   
                sb.Append("}");
            }
            return sb.ToString();
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static object _scopeList;
        private static readonly System.Collections.ArrayList _scopeRemoved = new System.Collections.ArrayList();
        

        private static readonly System.Collections.ArrayList _scopeRemovedAt = new System.Collections.ArrayList();

        private static int CountMembers(object list)
        {
            try { var p = list.GetType().GetProperty("Count"); if (p != null) return Convert.ToInt32(p.GetValue(list, null)); } catch { }
            try { var m = list.GetType().GetMethod("get_Count"); if (m != null) return Convert.ToInt32(m.Invoke(list, null)); } catch { }
            return -1;
        }
        private static object ItemAt(object list, int i)
        {
            try { var m = list.GetType().GetMethod("get_Item"); if (m != null) return m.Invoke(list, new object[] { i }); } catch { }
            return null;
        }
        private static void RemoveAtMember(object list, int i)
        {
            try { var m = list.GetType().GetMethod("RemoveAt"); if (m != null) m.Invoke(list, new object[] { i }); } catch { }
        }
        private static void AppendMember(object list, object item)
        {
            try { var m = list.GetType().GetMethod("Add"); if (m != null) m.Invoke(list, new object[] { item }); } catch { }
        }
        
        private static void InsertMember(object list, int index, object item)
        {
            try
            {
                var m = list.GetType().GetMethod("Insert");
                if (m == null) { AppendMember(list, item); return; }
                int n = CountMembers(list);
                if (n < 0) { AppendMember(list, item); return; }
                if (index < 0) index = 0;
                if (index > n) index = n;
                m.Invoke(list, new object[] { index, item });
            }
            catch { try { AppendMember(list, item); } catch { } }
        }
        private static string DecreeNameOf(object item)
        {
            try { return Reflect.Str(Reflect.Prop(item, "NameInDatabase")); } catch { return null; }
        }
        









        internal static bool IsOurDecreeName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            var set = OurNameSet();
            if (set.Count > 0) return set.Contains(name);
            return name.StartsWith(DecreeNamePrefix, StringComparison.Ordinal);
        }

        
        private static HashSet<string> OurNameSet()
        {
            var s = _ourNameSet;
            if (s != null) return s;
            s = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < DecreeNames.Length; i++)
            {
                var n = DecreeNames[i];
                if (!string.IsNullOrEmpty(n)) s.Add(n);
            }
            _ourNameSet = s;
            return s;
        }
        private static HashSet<string> _ourNameSet;

        
        internal const string DecreeNamePrefix = "Decree_OI_";

        
        
        
        
        
        
        
        internal static int ScopeTotal { get; private set; }
        internal static int ScopeOurs { get; private set; }
        internal static int ScopeNulls { get; private set; }

        
        internal const string VanillaPanelName = "Panel_PresidentialDecrees";

        











        internal static string GateSummary()
        {
            try
            {
                var edm = FindGameType("EntityDataManager");
                if (edm == null) return L10n.T("门计数：EntityDataManager 类型未找到（-1）", "Gate count: EntityDataManager type not found (-1)");
                object list = Reflect.Static(edm, "DecreesData");
                if (list == null) return L10n.T("门计数：DecreesData=null（-1）", "Gate count: DecreesData=null (-1)");
                int total = CountMembers(list);
                if (total < 0) return L10n.T("门计数：DecreesData 读不到 Count（-1）", "Gate count: DecreesData Count unreadable (-1)");
                int ours = 0, oursOn = 0, van = 0, vanOn = 0, unread = 0;
                for (int i = 0; i < total; i++)
                {
                    object d = ItemAt(list, i);
                    if (d == null) continue;
                    object props = Reflect.Prop(d, "DecreeProperties");
                    if (props == null) continue;
                    string ap = Reflect.Str(Reflect.Prop(props, "AssignedDecreePanel"));
                    
                    
                    object raw = Reflect.Prop(d, "IsEnabled");
                    if (raw == null) unread++;
                    bool on = Reflect.ToBool(raw);
                    if (string.Equals(ap, PanelName, StringComparison.Ordinal)) { ours++; if (on) oursOn++; }
                    else if (string.Equals(ap, VanillaPanelName, StringComparison.Ordinal)) { van++; if (on) vanOn++; }
                }
                return "DecreesData=" + total
                    + L10n.T(" 我方命中=", " ours=") + ours + L10n.T(" 我方IsEnabled=true=", " oursIsEnabled=true=") + oursOn
                    + L10n.T(" ｜原版面板命中=", " | vanillaPanelHits=") + van + L10n.T(" 原版IsEnabled=true=", " vanillaIsEnabled=true=") + vanOn
                    + L10n.T(" ｜读不到(异常)=", " | unreadable(exception)=") + unread;
            }
            catch (Exception e) { return L10n.T("门计数异常：", "Gate count exception: ") + e.GetType().Name + " " + e.Message; }
        }

        
        internal static int BeginPanelScope()
        {
            DeclareAll();        
            EndPanelScope();
            ScopeTotal = -1; ScopeOurs = 0; ScopeNulls = 0;
            try
            {
                var edm = FindGameType("EntityDataManager");
                if (edm == null) { ScopeFail("EntityDataManager 类型未找到（程序集回退也失败）"); return -1; }
                object list = Reflect.Static(edm, "DecreesData");
                if (list == null) { ScopeFail("EntityDataManager.DecreesData 读到 null"); return -1; }
                int n = CountMembers(list);
                if (n < 0) { ScopeFail("DecreesData 的 Count 成员读不到"); return -1; }
                ScopeTotal = n;
                _scopeList = list;
                for (int i = n - 1; i >= 0; i--)
                {
                    object item = ItemAt(list, i);
                    
                    
                    if (item == null) { ScopeNulls++; continue; }
                    if (IsOurDecreeName(DecreeNameOf(item))) { ScopeOurs++; continue; }
                    _scopeRemoved.Add(item);
                    _scopeRemovedAt.Add(i);
                    RemoveAtMember(list, i);
                }
                return _scopeRemoved.Count;
            }
            catch (Exception e)
            {
                ScopeFail(e.GetType().Name + ": " + e.Message);
                EndPanelScope();
                return -1;
            }
        }

        
        private static void ScopeFail(string why)
        {
            try
            {
                if (_log != null) _log.LogWarning("[OI][decree][scope] 面板作用域收窄失败（不影响主流程，Setup 照常跑）：" + why);
            }
            catch { }
        }

        
        internal static void EndPanelScope()
        {
            try
            {
                if (_scopeList != null && _scopeRemoved.Count > 0)
                {
                    
                    
                    
                    
                    
                    for (int k = _scopeRemoved.Count - 1; k >= 0; k--)   
                    {
                        object o = _scopeRemoved[k];
                        int at = k < _scopeRemovedAt.Count ? (int)_scopeRemovedAt[k] : -1;
                        if (at >= 0) InsertMember(_scopeList, at, o);
                        else AppendMember(_scopeList, o);
                    }
                }
            }
            catch { }
            finally { _scopeRemoved.Clear(); _scopeRemovedAt.Clear(); _scopeList = null; }
        }

        
        
        
        
        
        
        
        internal const string CjHawker = "BaseGame.ChiefJustice_OrsoHawker";
        internal const string CjGrecer = "BaseGame.ChiefJustice_OvidGrecer";
        internal const string CjGaraci = "BaseGame.ChiefJustice_HeronGaraci";

        
        private static readonly HashSet<string> _cjFirstRead = new HashSet<string>(StringComparer.Ordinal);
        
        private static readonly HashSet<string> _cjMissLogged = new HashSet<string>(StringComparer.Ordinal);

        

















        private static bool VarTrue(string name)
        {
            try
            {
                bool v;
                string how;
                if (ArticyVars.TryReadBool(name, out v, out how))
                {
                    if (_cjFirstRead.Add(name))
                    {
                        try { _log?.LogInfo("[OI][decree][cj] ★ 首次读数 " + name + " = " + v + "（通道：" + how + "）"); }
                        catch { }
                    }
                    return v;
                }
                NoteReadMiss(name, how);
                return false;
            }
            catch (Exception e)
            {
                NoteReadMiss(name, "异常 " + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        




        private static void NoteReadMiss(string name, string why)
        {
            try
            {
                if (!_cjMissLogged.Add(name)) return;
                _log?.LogWarning("[OI][decree][cj] ⚠ 读不到 " + name + " = **未知**（不是 false）：" + why
                    + " ⇒ 本次无法判定大法官归一并跳过；若本局存在「弹劾后旧首席大法官仍在任」，"
                    + "批准卡的条件与标题会按**错误的大法官**渲染（这就是本修复要解决的原缺陷）");
            }
            catch { }
        }

        internal static void NormalizeChiefJustice()
        {
            try
            {
                bool haw = VarTrue(CjHawker);
                if (!haw) return;
                bool succ = VarTrue(CjGrecer) || VarTrue(CjGaraci);
                if (!succ) return;
                bool ok = ArticyVars.SetBool(CjHawker, false);
                try
                {
                    _log.LogInfo("[OI][decree][cj] 首席大法官出现双真（Hawker + " +
                        (VarTrue(CjGrecer) ? "Grecer" : "Garaci") + "）⇒ 已把 Hawker 置 false，写回=" + ok);
                }
                catch { }
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][decree][cj] 归一异常（已吞）：" + e.Message); } catch { }
            }
        }
    }
}
