using System;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace Oikonomia
{
    








    internal static class EconomyConfig
    {
        
        public static ConfigEntry<bool> Enabled;

        
        public static ConfigEntry<bool> EdEnabled;
        public static ConfigEntry<int> DangerDelta;     
        public static ConfigEntry<int> UnstableDelta;   
        public static ConfigEntry<int> StableDelta;     
        public static ConfigEntry<int> GrowingDelta;    
        public static ConfigEntry<int> VeryGoodDelta;   

        
        public static ConfigEntry<bool> RegionsEnabled;
        public static ConfigEntry<int> RegionStepDelta; 

        
        public static ConfigEntry<bool> TaxEnabled;
        public static ConfigEntry<int> TaxEfficientDelta;   
        public static ConfigEntry<int> TaxAvoidanceDelta;   
        public static ConfigEntry<int> TaxEvasionDelta;        
        public static ConfigEntry<string> FixedCostTerms;      
        public static ConfigEntry<string> PerTurnExtraConditions; 

        
        public static ConfigEntry<bool> TradeEnabled;
        public static ConfigEntry<int> TradeIncreasedDelta;   
        public static ConfigEntry<int> TradeRecoveredDelta;   
        public static ConfigEntry<int> TradeDecreasedDelta;   

        
        public static ConfigEntry<bool> TradeDealsEnabled;
        public static ConfigEntry<int> TradeDealBonus;

        
        public static ConfigEntry<bool> TourismEnabled;
        public static ConfigEntry<int> TourismGoodDelta;      
        public static ConfigEntry<int> TourismAverageDelta;   
        public static ConfigEntry<int> TourismBadDelta;       
        
        public static ConfigEntry<bool> GrowthEnabled;
        public static ConfigEntry<int> GrowthBonus;         

        public static ConfigEntry<bool> VerboseLog;
        
        public static ConfigEntry<bool> InGameDetail;
        
        public static ConfigEntry<bool> InGameDetailBackupSlot;
        
        public static ConfigEntry<bool> InGameDetailProducer;
        
        public static ConfigEntry<bool> IsRadioProbe;
        




        public static ConfigEntry<bool> PagedDecisionProbe;
        




        public static ConfigEntry<bool> PagedDecisionMarker;
        






        public static ConfigEntry<bool> PagedDecisionInjectEnabled;
        









        public static ConfigEntry<bool> PagedDecisionOpenProbe;

        

























        public static ConfigEntry<bool> SuppressCustomArt;

        
        public static ConfigEntry<bool> C2MultiSelect;
        
        public static ConfigEntry<string> C2Prefixes;
        
        public static ConfigEntry<int> C2MinChoices;
        public static ConfigEntry<int> C2MaxChoices;
        
        public static ConfigEntry<bool> Mega2Enabled;
        
        public static ConfigEntry<bool> Mega2ForceBuilt;
        
        public static ConfigEntry<string> C2Engine;
        
        public static ConfigEntry<string> C2ConfirmText;
        
        public static ConfigEntry<int> C2BudgetFloor;

        
        public static ConfigEntry<bool> T1Experiment;
        
        public static ConfigEntry<bool> T1Both;
        public static ConfigEntry<bool> T1HookMenu;
        public static ConfigEntry<bool> T1HookText;
        public static ConfigEntry<bool> T1HookClick;
        public static ConfigEntry<bool> T1HookAsk;
        public static ConfigEntry<bool> T1HookPrefix;
        public static ConfigEntry<string> T1TargetText;
        public static ConfigEntry<string> T1OptionText;

        public static ConfigEntry<string> T1BothLine;
        public static ConfigEntry<string> T1ChainLileas;
        public static ConfigEntry<string> T1ChainGus;
        public static ConfigEntry<string> T1ChainSymon;
        public static ConfigEntry<string> T1ChainSymon2;
        public static ConfigEntry<string> T1Diag;
        

        public static ConfigEntry<string> T1Engine;
        

        public static ConfigEntry<bool> T1QuoteOptions;

        public static ConfigEntry<bool> T1AskEnabled;
        public static ConfigEntry<string> T1AskToken;
        public static ConfigEntry<string> T1AskOption;
        public static ConfigEntry<string> T1AskSimon;
        

        public static ConfigEntry<string> T1AskSimonEcon;
        

        public static ConfigEntry<int> T1AskSimonEconGap;
        


        public static ConfigEntry<string> LogArchiveDir;
        


        public static ConfigEntry<bool> CompanyFix;
        

        public static ConfigEntry<bool> CompanyProbe;
        
        public static ConfigEntry<bool> MegaBonus;
        
        public static ConfigEntry<int> MegaStartEd;
        
        public static ConfigEntry<int> MegaBothEd;
        
        public static ConfigEntry<int> MegaRegionEd;
        
        public static ConfigEntry<bool> MegaGreenTransport;
        


        public static ConfigEntry<bool> T3Enabled;
        

        public static ConfigEntry<bool> T3ForceUnderhall;
        

        public static ConfigEntry<bool> T3Probe;
        



        public static ConfigEntry<bool> V2Push;
        
        public static ConfigEntry<int> V2MaxPerProject;
        
        public static ConfigEntry<int> V2MaxTotal;
        
        public static ConfigEntry<bool> ScreenDump;
        
        public static ConfigEntry<bool> BenchEnabled;
        public static ConfigEntry<string> BenchScriptFile;
        public static ConfigEntry<int> BenchMaxSteps;
        public static ConfigEntry<int> BenchStepTimeoutSec;
        public static ConfigEntry<string> BenchReportFile;
        



        public static ConfigEntry<bool> InGameDetailFrame;
        



        public static ConfigEntry<string> InGameDetailStyle;
        
        public static ConfigEntry<bool> QuotesEnabled;
        
        public static ConfigEntry<bool> QuotesShowWhenDetailEmpty;
        
        public static ConfigEntry<string> QuotesStyle;
        public static ConfigEntry<bool> QuotesAnimations;
        public static ConfigEntry<bool> QuotesProbe;
        
        public static ConfigEntry<string> QuotesForceEffect;
        
        public static ConfigEntry<int> QuotesTwCharFrames;
        
        public static ConfigEntry<int> QuotesTwHoldFrames;
        
        public static ConfigEntry<int> QuotesIndentPercent;
        





        public static ConfigEntry<bool> OligarchScandal;
        
        public static ConfigEntry<int> WealthMaxCap;
        
        public static ConfigEntry<bool> WealthOpeningCatchUp;
        
        public static ConfigEntry<int> WealthOpeningBudget;
        








        public static ConfigEntry<bool> NewRegionsEnabled;
        









        public static ConfigEntry<bool> PillarInvestment;
        











        public static ConfigEntry<bool> RegionEdOnTime;
        public static ConfigEntry<bool> WealthEnabled;
        
        public static ConfigEntry<float> WealthTooltipWidth;
        public static ConfigEntry<bool> WealthSeparateBox;
        public static ConfigEntry<bool> WealthProbe;
        public static ConfigEntry<bool> QuotesWealthLine;
        public static ConfigEntry<bool> QuotesLayoutProbe;
        
        public static ConfigEntry<int> QuotesHeightMode;
        public static ConfigEntry<string> QuotesProbeDir;

        private static ManualLogSource _log;

        
        public static bool IsRadioProbeOn { get { return On(IsRadioProbe); } }
        
        public static bool PagedDecisionProbeOn { get { return On(PagedDecisionProbe); } }
        
        public static bool PagedDecisionMarkerOn { get { return On(PagedDecisionMarker); } }
        
        public static bool PagedDecisionInjectOn { get { return On(PagedDecisionInjectEnabled); } }
        
        public static bool PagedDecisionOpenProbeOn { get { return On(PagedDecisionOpenProbe); } }
        
        public static bool SuppressCustomArtOn { get { return On(SuppressCustomArt); } }
        
        public static bool C2MultiSelectOn { get { return On(C2MultiSelect); } }
        
        public static bool Mega2On { get { return On(Mega2Enabled); } }
        
        public static bool Mega2ForceBuiltOn { get { return On(Mega2ForceBuilt); } }
        
        public static bool T1ExperimentOn { get { return On(T1Experiment); } }
        
        public static bool T1BothOn { get { return On(T1Both); } }
        public static bool T1HookMenuOn { get { return On(T1HookMenu); } }
        public static bool T1HookTextOn { get { return On(T1HookText); } }
        public static bool T1HookClickOn { get { return On(T1HookClick); } }
        public static bool T1HookAskOn { get { return On(T1HookAsk); } }
        public static bool T1HookPrefixOn { get { return On(T1HookPrefix); } }
        
        public static bool CompanyProbeOn { get { return On(CompanyProbe); } }
        
        public static bool MegaBonusOn { get { return On(MegaBonus); } }
        public static int MegaStartEdValue { get { try { return MegaStartEd == null ? 1 : MegaStartEd.Value; } catch { return 1; } } }
        public static int MegaBothEdValue { get { try { return MegaBothEd == null ? 3 : MegaBothEd.Value; } catch { return 3; } } }
        public static int MegaRegionEdValue { get { try { return MegaRegionEd == null ? 1 : MegaRegionEd.Value; } catch { return 1; } } }
        public static bool MegaGreenTransportValue { get { try { return MegaGreenTransport == null || MegaGreenTransport.Value; } catch { return false; } } }
        
        public static bool RegionEdOnTimeOn { get { return On(RegionEdOnTime); } }
        
        public static string T1EngineValue
        {
            get
            {
                try
                {
                    string v = Raw(T1Engine).Trim().ToLowerInvariant();
                    if (v == "legacy" || v == "old" || v == "v1") return "legacy";
                    return "v2";
                }
                catch { return "v2"; }
            }
        }
        
        public static bool T1EngineLegacy { get { return T1EngineValue == "legacy"; } }
        
        public static string C2EngineValue
        {
            get
            {
                try
                {
                    string v = Raw(C2Engine).Trim().ToLowerInvariant();
                    if (v == "legacy" || v == "old" || v == "paged") return "legacy";
                    if (v == "both" || v == "all") return "both";
                    return "decision";
                }
                catch { return "decision"; }
            }
        }
        
        public static string C2ConfirmTextValue
        {
            get
            {
                try
                {
                    string v = Raw(C2ConfirmText);
                    return string.IsNullOrEmpty(v) ? "确认上述选择（已选 {n} 项）" : v;
                }
                catch { return "确认上述选择（已选 {n} 项）"; }
            }
        }
        




        public static int C2BudgetFloorValue
        {
            get { try { return C2BudgetFloor == null ? -20 : C2BudgetFloor.Value; } catch { return -20; } }
        }
        public static bool T3ForceUnderhallOn { get { try { return T3ForceUnderhall != null && T3ForceUnderhall.Value; } catch { return false; } } }
        public static bool T3ProbeOn { get { try { return T3Probe != null && T3Probe.Value; } catch { return false; } } }

        public static void Init(ConfigFile cfg, ManualLogSource log)
        {
            _log = log;

            T1Both = cfg.Bind("T1", "Enabled", false,
                "T1 真补丁（2.10.0）。★【2.13.16 起默认 false】2026-11-27 玩家反馈：开启后在「和谢尔盖对话」中途插入了双项目选项，且 YOU 行与旁白行、格斯台词各重复一次。T1 长期默认关、从未被真机走通过，先关回去再查。原说明：Turn1 基建那段对话里追加一个「同时为两个项目拨款」选项，点击时本补丁执行那两句指令。"
                + "★【2026-11-29】「插进谢尔盖对话」那一条已按调查报告的定论修掉：判据补了**场次（会话）维度** —— "
                + "只在「本进程已注入过的那场对话」或「含原版 T1 施工脚本节点的那场对话」里动手；"
                + "取不到会话身份/不认那场一律**不插入**（fail-closed，日志 `[OI][t1][v2][scope]`）。"
                + "同一轮未修的还有「链只播一次」（另一条根因，见 docs 的排期）。"
                + "只做内存操作 + 日志、不改任何数据文件；false = 一个钩子都不挂（完全无副作用）。");
            T1HookMenu = cfg.Bind("T1", "HookMenu", true,
                "T1 逐钩子隔离：菜单 Postfix（OnConversationResponseMenu）。排查 UI 消失时可单独关。");
            T1HookText = cfg.Bind("T1", "HookText", true,
                "T1 逐钩子隔离：选项文本 Postfix（TemplateConversationResponse.SetLocalizableTexts）。");
            T1HookClick = cfg.Bind("T1", "HookClick", true,
                "T1 逐钩子隔离：点击拦截（OnResponseClick Prefix）。");
            T1HookAsk = cfg.Bind("T1", "HookAsk", true,
                "T1 逐钩子隔离：阶段二 Ask Prefix。");
            T1HookPrefix = cfg.Bind("T1", "HookPrefix", true,
                "T1 逐钩子隔离：两条 OnConversationResponseMenu Prefix（ref/CreateBefore）。");
            
            
            
            
            
            
            
            
            T1TargetText = cfg.Bind("T1", "TargetText", "",
                "阶段一作用域判据的**第 1 半**（内容特征串，`|` 分隔多个）。"
                + "多选一：本屏**任一**选项的文本含其中之一即算命中（★ 2.10.2 起遍历全组，**不是**只看首项）。"
                
                
                
                + "★ **第 2 半（硬性、无开关、fail-closed）＝场次闸门**：只有「本进程已在那一场对话里注入过」（凭证）"
                + "或「那一场含原版 T1 施工脚本节点」（`AddTokenStatus` + `Progress_Railway`/`Progress_Highway`）时才动手；"
                + "**取不到会话身份、或那一场不认 ⇒ 一律不插入**（宁可不插，也不插错地方），"
                + "原因写在日志 `[OI][t1][v2][scope]` 里（★ 那行不节流）。"
                + "⇒ 因此把本键填成很泛的词（如「基础设施」）不会再插错对话，但会多付一次会话内锚点扫描。"
                + "留空 = 不用本判据（仅靠内置探针串 `我已决定实施`，它只看首项；**同样**受场次闸门约束）。");
            T1OptionText = cfg.Bind("T1", "OptionText", "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。",
                "追加项的文案（★ 2.12.5.6 起默认写成 **玩家的一句完整宣言**，与游戏自己的选项同款句式；"
                + "改它不用重编译 ✓）。★ 若这句与 [T1] BothLine 相同，请把 BothLine 留空，否则同一句会播两遍。");

            
            
            
            
            
            
            
            
            T1BothLine = cfg.Bind("T1", "BothLine", "",
                "T1：第三项点击后先播的旁白。**默认留空 = 不播**；"
                + "⚠ 不要填成与 OptionText 相同的文字，否则同一句会出现两次。");
            T1ChainLileas = cfg.Bind("T1", "ChainLileas", "“感谢上帝，我就知道你是个明白事理的人。”",
                "T1：同时开工链——莉亚斯那句（★ 与单选版措辞不同 ✓；★ 2.10.50 起带弯引号 “ ” ✓ —— 与游戏自己的角色台词同款 ✓）");
            T1ChainGus = cfg.Bind("T1", "ChainGus", "“这是个了不起的选择，总统先生。”",
                "T1：同时开工链——格斯那句（★ 与单选版措辞不同 ✓；★ 2.10.50 起带弯引号 “ ” ✓）");
            T1ChainSymon = cfg.Bind("T1", "ChainSymon", "",
                "T1：同时开工链——西蒙第一句（★ 2.10.50 起带弯引号 “ ” ✓）");
            T1ChainSymon2 = cfg.Bind("T1", "ChainSymon2", "",
                "T1：同时开工链——西蒙第二句（★ 置空则只播第一句 ✓；★ 2.10.50 起带弯引号 “ ” ✓）");
            T1Diag = cfg.Bind("T1", "Diag", "false",
                "T1：诊断日志总开关（★ 默认 false ⇒ 排查期噪声静默 ✓；出问题时改 true ⇒ 37 行诊断全回来 ✓）");

            T1AskEnabled = cfg.Bind("T1Ask", "Enabled", true,
                "阶段二：在「那么，您想先听哪个？」那屏加一项（★ 2.10.46 起【默认启用】✓；"
                + "改 false ⇒ 一个钩子也不动手 ✓）。注意：已存在的旧 cfg 里若已有本行 = false ⇒ BepInEx 以文件为准 ✓，"
                + "要让新默认生效就把这一行改成 true（或整行删掉 ✓）。");
            T1AskToken = cfg.Bind("T1Ask", "Token", "H-3 高速公路项目。",
                "阶段二：作用域判据的**第 1 半**（内容特征串）—— 该屏【任意一项】的文本含此串就算命中（★ 不只看首项 ✗）。"
                + "★ **第 2 半（硬性、fail-closed）**：同样要过**场次闸门** —— 只有「本进程已注入过的那场」"
                + "或「含原版 T1 施工脚本节点的那场」才动手，取不到会话身份也一律不动手（日志 `[OI][t1][v2][scope]`）。"
                + "默认串 = 实测那一屏的首项（★ 实时日志：2 项菜单，首项=「H-3 高速公路项目。」✓）；"
                + "置空 ⇒ 永不触发 ✓。与阶段一的判据互斥（阶段一命中则阶段二一律不动手）✓。");
            T1AskOption = cfg.Bind("T1Ask", "Option", "如果我们设法追加预算，能否同时启动两个项目？",
                "阶段二：新增选项文本");
            T1AskSimon = cfg.Bind("T1Ask", "Simon", "“事实上，当然可以，但那样一来所付出的预算很可能将同我们所需的成果不匹配。”",
                "阶段二：点该选项后西蒙的回应（★ 2.10.50 起带【弯引号 “ ”】✓ —— 与游戏自己的数据同款 ✓："
                + "英文数据里就是 `“I have settled on a decision.”` ✓）。★ 引号属于文本本身 ✓ ⇒ 屏幕上所见即这里所写 ✓；"
                + "要改成别的形态 ⇒ 直接改这一行即可 ✓（改字不用重编译 ✓）");
            T1AskSimonEcon = cfg.Bind("T1Ask", "SimonEcon", "“这很有魄力。”",
                "阶段二：★ **学过经济学**时，西蒙【前置】多加的那一句 ✓（★ 用户原话：「如果学了经济学你说要考虑修两个，"
                + "西蒙会说这很有魄力」✓；★ 2.10.54 起【带句号】✓ —— 用户要求 ✓）。判据变量 = `BaseGame.Prologue_Studyplace_Lachaven_Economics` ✓"
                + "（★ 数据侧实测 ✓；同族另两个 = `…_Holsord_Law` ✓ / `…_Deyr_History` ✓）。"
                + "★ 行为 ✓：有经济学 ⇒ 这一句 ＋（按 `SimonEconGap` 个空行）＋ 原句 ✓；无 ⇒ 只用原句 ✓。"
                + "★ 置空 ⇒ 等于关掉这条 ✓（改字/关掉都不用重编译 ✓）");
            T1Engine = cfg.Bind("T1", "Engine", "v2",
                "★【2.12.5】T1 实现选择（★ 默认 v2 ✓）：★ `v2` = 单一确定路径（菜单 1 个 Postfix ＋ 点击 1 个 Prefix；"
                + "节点全由 DialogueInjector 按指南五规则建 ✓）；★ `legacy` = 回到 2.12.4 之前的四补丁实现 ✓ "
                + "（★ 旧代码一行没删 ✓ ⇒ 一改本行即回退，无需重编译 ✓）。");
            T1QuoteOptions = cfg.Bind("T1", "QuoteOptions", true,
                "★【2.12.5.1】给**菜单里我们新增的那两项**文案两端补引号（★ 默认 true ✓）——"
                + "游戏自己的选项原文就带引号（`\"H-3 高速公路项目。\"` 直引号）⇒ 不补的话我们那一项最扎眼。"
                + "★ 已经自带引号（直/弯/角/方）⇒ 不重复加 ✓；★ false ⇒ 原样显示 ✓。");
            T1AskSimonEconGap = cfg.Bind("T1Ask", "SimonEconGap", 1,
                "阶段二：`SimonEcon` 与原句之间插几个【空行】（★ 1 = 空一行 ✓ —— 用户要求「多一个换行」✓；"
                + "0 = 紧接 ✓；★ 上限 3 ✓ 超出按 3 处理 ✓）");
            LogArchiveDir = cfg.Bind("Diag", "LogArchiveDir", "",
                "★【2.10.59】退出时把 BepInEx 的 `LogOutput.log` 归档到这个目录 ✓（★ 留最近 12 份 ✓）——"
                + "★ 实测 BepInEx 每次启动【覆盖】日志 ✗ ⇒ ★ 不归档就丢 ✓；★ 置空 ⇒ 关掉归档 ✓。"
                + "★ 注 ✓：★ 归档写在**本仓目录**里 ✗（★ 不往游戏目录里写 ✓ 守住只读规矩 ✓）");
            CompanyFix = cfg.Bind("Company", "Enabled", false,
                "★【2.10.60】按项目返回公司旗 ⇒ ★ 修「两个巨构各选一家却被显示成同一家」✓（★ 默认 false ✗）。"
                + "★ 原理 ✓：★ 公司旗的写入走【对话系统内部 Lua VM】✗ ⇒ 抓不到写口 ✗ ⇒ "
                + "★ 改为在【条件求值读口】按项目自答 ✓：★ 命中「`Investment_Highway/Railway` × `Corporation_*`」"
                + "且【已记下该项目选的公司】⇒ ★ 由我们判真假 ✓；★ 其余情形一律放行真值 ✗（★ 不误伤 ✓）。"
                + "★ 归属来源 ✓：★ 0.35 秒心跳 ＋ 【当前对话节点在哪一簇】✓（★ 判不出簇 ⇒ 不记 ✗ ⇒ 不介入 ✓）。");
            CompanyProbe = cfg.Bind("Company", "Probe", false,
                "★【2.12.5】只读探针门禁（★ 默认 false ✓ · ★ **与 [T1] Enabled 完全无关** ✓）。"
                + "★ 背景 ✓：2.10.55 起这组读口探针（Lua.IsTrue / DialogueLua.GetVariable / GetQuestField / "
                + "OnConversationLine / UpdateResponses / QuestCondition.IsTrue / Lua.Run / SetVariable / "
                + "ConditionalInstructionHelper.Evaluate 等 11 处）**曾经挂在 [T1] Enabled 上** ✗ ⇒ "
                + "★ 历次 T1 A/B 实际翻转的是「T1 的 5 个补丁 ＋ 这 11 个探针」两层 ✗ ⇒ 全部归因失效 ✓。"
                + "★ 现在它只认本行 ✓：false ⇒ 一个读口补丁都不挂 ✓（零副作用 ✓）；"
                + "true ⇒ 只挂只读登记（★ 一律放行、绝不改返回值 ✗）。");
            MegaBonus = cfg.Bind("Mega", "Enabled", true,
                "★【2.14.0 合并】**第一巨构系统**总开关（★ 默认 false ✓）。"
                + "合并后本系统是**一个**入口（`FirstMegaTurn`），本行负责 ①②③ 三档："
                + "① 任一巨构开工 ⇒ 全国 ED 累计到 StartEd（默认 +1）；"
                + "② 两条同时开工 ⇒ 全国 ED 累计到 BothEd（默认 3 = 原版基础 +2 之外额外 +1）；"
                + "③ 两条都**完工（含迟到）** ⇒ 格鲁尼 / 贝吉亚 ED 各 +RegionEd，并把交通词条置为绿档。"
                + "★ 合并新语义：本行打开时，④「某条准时完工 ⇒ 沿线地区 ED +1」**也参与**"
                + "（它另有独立开关 [NewRegions] RegionEdOnTime，可单独开）。"
                + "★ 「完工」判据 = 每线 `Journal_Turn06_<X>Opening || Journal_Turn08_Late<X>Opening`"
                + "（分线旗，含迟到）；⛔ 不再用共用旗 `Turn06_InT_OnTime`（2 写者、0 复位者 ⇒ 迟到那条也 true）。"
                + "★ 写的是 **BaseGame.Economy**（全国 ED 本体，不是 Economy_HistoricalData 那个镜像）；"
                + "★ 每个档位各只发一次：**存档内闩**（`BaseGameSupport.OI_ED_InT_*`，跟着存档走）"
                + "+ 旁车 `…mega.json`（按战役隔离）+ 闩不可读就拒绝发放；"
                + "★ false ⇒ ①②③ 都不动（若 RegionEdOnTime 也 false，则整个系统不动、只打一行 gate 日志）。");
            MegaStartEd = cfg.Bind("Mega", "StartEd", 1,
                "★【2.12.6】单个巨构开工给多少 ED（默认 1）。"
                + "★【2.14.0】含义未变：这是「任一条开工」这一档的**累计目标值**。");
            MegaBothEd = cfg.Bind("Mega", "BothEd", 3,
                "★【2.12.6】两条**同时**开工时的合计加成（★ 默认 3 = 原版基础 +2 之外额外 +1）。"
                + "★【2.14.0】含义未变：这是「两条都开工」时的**累计目标值**（不是「再 +3」）；"
                + "若先只开工一条、之后才补第二条，系统会补上 BothEd-StartEd 的差额。");
            MegaRegionEd = cfg.Bind("Mega", "RegionEd", 1,
                "★【2.12.6】两条巨构均**完工（含迟到）**后，格鲁尼 / 贝吉亚各加多少 ED（默认 1）。"
                + "★【2.14.0】「完工」= 该线准时开通或迟开通（分线 Journal 旗），不再用共用旗。");
            MegaGreenTransport = cfg.Bind("Mega", "GreenTransport", true,
                "★【2.13.1】两条巨构都投时，交通连接档位由开通数量**确定性归算**："
                + "开通 1 条 ⇒ 黄（Average）；开通 2 条 ⇒ 绿（Improved，另两档清零）。"
                + "★ 起因：原版两条巨构互斥，各自只写自己那一档且 Improved 从不清零 ⇒ 先 H-3 后 L-1 会"
                + "「Improved=true 且 Average=true」双真，界面取黄 ⇒ 开通第二条反而退步。"
                + "false ⇒ 完全不碰交通词条（回到原版的顺序依赖行为）。"
                + "★ 只投了一条巨构时（原版玩法）本项**不插手**，原版「只有 H-3 ⇒ 绿」照旧。"
                + "★【2.14.0】本项是绿交通词条的**唯一写者**（`[Mega]` 的完工档不再自己写那三个档位变量）；"
                + "它的「开通」口径与「完工（含迟到）」完全一致：`Turn06 开通旗 || Turn08 迟开旗`。");
            T3Enabled = cfg.Bind("T3", "Enabled", false,
                "★【2.10.112】T3（第三回合）Gus/Tusk 公司差分：按 Underhall > Taurus > SSC 归并作答。"
                + "★ 默认 false。只在 T3 场景白名单（Turn03 + Gus/BusinessCouncil/Tusk）内介入；"
                + "条件必须只含一个公司旗且已记下归属。Gus 缺 Underhall 分支时只记录、不硬改。"
                + "★ 需同时开启 [Company] Enabled=true 才有归属记录。");
            T3ForceUnderhall = cfg.Bind("T3", "ForceUnderhall", false,
                "★【2.10.116】调试用：T3 强制按 Underhall 读取（默认 false）。"
                + "打开后忽略项目归属，Journal/Corporation 公司读取只让 Underhall 为真，"
                + "用于只读采集 Underhall 差分。★ 只改读取名，不写任何游戏变量。");
            T3Probe = cfg.Bind("T3", "Probe", false,
                "★【2.10.124-dev】一次性完整 T3 Graph Probe（默认 false）："
                + "收集 master/default/loaded/model 数据库清单、当前对话、全部 entry/link、"
                + "关键 Journal/Corporation 变量，写 _verify/artifacts/t3-probe-*.md。只读。");
            V2Push = cfg.Bind("V2", "Enabled", false,
                "★【2.10.61】版本 2「解锁式推进」⇒ ★ 修「选了一个巨构后，另一个永远没机会」✓（★ 默认 false ✗）。"
                + "★ 原理 ✓：★ 游戏数据里【本来就有】一条「读 `Listened_*` 旗再 `Jump to:` 回讲解」的循环 ✓"
                + "（★ F2 实测 ✓：节点 92–101 ✓）⇒ ★ 我们只在读口对 `…Listened_X == false` 答 false ✓ ⇒ "
                + "★ 引擎自己跳回讲解 ✓ ⇒ ★ 两个项目**依次**落地、互不覆盖 ✓。"
                + "★★ 立身之本 ✓：★ **只回答一个 bool** ✗ —— ★ **绝不写任何游戏变量** ✓；"
                + "★ 判不出 / 未命中 / 超限 ⇒ ★ **一律放行真值** ✓（★ 绝不错改 ✓）。");
            V2MaxPerProject = cfg.Bind("V2", "MaxPerProject", 1,
                "★【2.10.61】每个项目最多推进几次（★ 默认 1 ✓ —— ★ 防无限跳 ✗）");
            BenchEnabled = cfg.Bind("Bench", "Enabled", false,
                "★【2.10.62】自动化测试台 ⇒ ★ 脚本列出「依次选哪些项」✓ ⇒ ★ 插件调游戏自己的 OnResponseClick（等价于点它）✓ · "
                + "★ 支持 `stop <子串>`（★ 只跑到某一屏就停 ✓）与 `expect-flag <变量> <true|false>`（★ 自动出 PASS/FAIL ✓）· "
                + "★ 默认关 ✓ · ★ 步数/超时都有硬上限 ✓ · ★ 不改游戏变量 ✗");
            BenchScriptFile = cfg.Bind("Bench", "ScriptFile", "",
                "★【2.10.62】测试脚本路径 ✓（★ UTF-8 ✓ · ★ `#` 开头 = 注释 ✓）—— ★ **默认空 = 不用** ✗（★ 不留本机绝对路径 ✓）");
            BenchMaxSteps = cfg.Bind("Bench", "MaxSteps", 120, "★【2.10.62】步数硬上限 ✓（★ 防跑飞 ✓）");
            BenchStepTimeoutSec = cfg.Bind("Bench", "StepTimeoutSec", 30, "★【2.10.62】每步超时（秒）✓ ⇒ ★ 超时即出 FAIL ＋ 停 ✓");
            BenchReportFile = cfg.Bind("Bench", "ReportFile", "",
                "★【2.10.62】PASS/FAIL 报告落盘路径 ✓（★ 追加写 ✓ —— ★ 供无人值守 ✓）");
            ScreenDump = cfg.Bind("Diag", "ScreenDump", false,
                "★【2.10.62】屏幕转储 ✓：★ 每屏把「回应项 id ↔ 文本」写进日志 ✓ ⇒ ★ 供【离线抽取 ↔ 运行时真值】对撞 ✓（★ 只读 ✓ 默认关 ✓ 上限 400 行 ✓）");
            V2MaxTotal = cfg.Bind("V2", "MaxTotal", 4,
                "★【2.10.61】全局最多推进几次（★ 默认 4 ✓ —— ★ 防无限跳 ✗；★ 超限 ⇒ 放行真值 ＋ 醒目日志 ✓）");
            T1Experiment = cfg.Bind("T1Exp", "Enabled", false,
                "T1 最小实验（2.9.8）：对话菜单建好后追加一个测试项，点击只打一行日志。"
                + "**不执行任何指令、不改任何数据**；false = 一个钩子都不挂（完全无副作用 ✓）");
            C2MultiSelect = cfg.Bind("C2", "MultiSelect", true,
                "投资类决策页可多选（C2，2.9.4）：把目标决策页的 Min/MaxChoiceCount 放宽 ⇒ 玩家能多选/全选。"
                + "**只改内存、不写任何文件**；false = 一个钩子都不挂（完全无副作用 ✓）");
            C2Prefixes = cfg.Bind("C2", "Prefixes",
                "Turn06_Decision_Megaproject|Turn04_Decision_RegionalInvestment|Turn04_Decision_GruniRuralDevelopment|Turn08_Decision_IndustrialExpansion",
                "目标决策的**身份前缀族**（`|` 分隔）—— 按前缀匹配 ⇒ 不写死条目名 ⇒ RoR 新增项（如 …Megaproject_Arvory）自动覆盖 ✓");
            C2MinChoices = cfg.Bind("C2", "MinChoices", 1,
                "最少可选数（1 = 至少选一个；0 = 允许一个都不选，取决于游戏是否接受 ✓）");
            C2MaxChoices = cfg.Bind("C2", "MaxChoices", 9,
                "最多可选数（放宽到该值 ⇒ 可多选/全选；改这个数不用重编译 ✓）");
            C2Engine = cfg.Bind("C2", "Engine", "decision",
                "★【2.12.5】C2 挂点族选择（★ 默认 decision ✓）："
                + "★ `decision` = 挂 `DecisionPanel.Setup(DecisionData,bool)` ＋ 游戏自己的 `CreateDecisionOptionButton` "
                + "＋ `OnFinish` 拦截（★ 四个目标名是 DecisionData ⇒ 原来挂的分页族 `MultipleChoicePageProperties` 上根本没有这四个决策 ✓）；"
                + "★ `legacy` = 回到旧的三个分页族挂点（`SetupMultipleChoicePage` / `Setup` / `CreatePage`）✓；"
                + "★ `both` = 两族都挂（★ 只用于真机判定「这四个决策到底走哪一族」✓）。");
            C2ConfirmText = cfg.Bind("C2", "ConfirmText", "确认上述选择（已选 {n} 项）",
                "★【2.12.5】多选页上我们追加的「确认」按钮文案 ✓（`{n}` = 已选数 ✓；"
                + "★ 不含 `{n}` 时自动在末尾补「（已选 N 项）」✓ —— 文案被改坏也不会丢计数 ✓）");
            C2BudgetFloor = cfg.Bind("C2", "BudgetFloor", -20,
                "★【C2·预算闸】多选时「选后预算不得低于」的下限。★缺省 **-20**（人类 2026-11-27 裁定）；配 0 = 只拦扣成负数；配 1 = 至少留 1 点。"
                  
                  
                  + "★ 成本**不是**写死的：每次点击从该选项自己的 Instruction 解析 `GovernmentBudget -= n`；"
                  + "解析不到（没有预算语句）⇒ 成本记 0 一律放行；预算读不到 ⇒ 一律放行（绝不锁死玩家）。");

            Mega2Enabled = cfg.Bind("Mega2", "Enabled", true,
                "★【2.13.1】第二巨构多建筑：读口自愈（R-C）。玩家多选开工多个建筑时，"
                + "若某建筑的施工效果（Progress_*）没被挂到对应城市，就在存档时机补写一次。"
                + "★ 只补写**缺失**项（自带幂等闸：已挂的不会重复挂）；false = 不挂任何钩子（完全无副作用）。");

            Mega2ForceBuilt = cfg.Bind("Mega2", "ForceBuilt", false,
                "★【2.13.4】把被决策 Hub 落下的建筑**直接补成已建成态**，不走 4 回合施工。"
                + "适用场景：一局里已经有某个第二巨构建成了（它占掉了 Hub 的唯一出边），"
                + "其余同批选的建筑永远不会开工；开启后按原版完工块重放"
                + "（挂建成态城市效果 + 摘掉旧效果 + 置建造旗）。"
                + "★ 只在该存档里**已经存在至少一个已建成建筑**时才动手（N≥2 且已有完工者），"
                + "单建筑存档与新开局不会受影响；幂等。");

            IsRadioProbe = cfg.Bind("Probe", "IsRadioProbe", false,
                "只读探针（2.9.3）：在日志里打印决策页的 radio / 多选形状与选项集合，用于判断"
                + "「Turn 1/4/6/8 的决策页到底是单选还是多选」。**只写日志，不改变任何游戏行为**；"
                + "false = 一个钩子都不挂（探针完全停用）");

            
            
            
            
            
            
            
            PagedDecisionProbe = cfg.Bind("Probe", "PagedDecisionProbe", false,
                "★【2.13.12】只读探针（默认关）：在 `DecisionPanel.Setup` 的 Postfix 打印"
                + "字段↔偏移表、container/contentHolder 指向的节点、Content 的运行时 rect 高、"
                + "Canvas/CanvasScaler/ScalableCanvas 参数。**只写日志，不写字段、不建节点、不改状态、不写盘**；"
                + "false = 一个钩子都不挂（连总线都不配）。开启需**重启游戏**（挂载决策在启动时做出）；"
                + "改回 false 后 1 秒内静音（cfg 热重载），重启后连钩子都不存在。"
                + "判读表见 _handoff\\实现-分页决策观测探针-20261121.md §7");

            
            
            
            
            PagedDecisionMarker = cfg.Bind("Probe", "PagedDecisionMarker", false,
                "★【2.13.12】**写探针**（默认关）：在决策面板 `Setup` 前后插 3 个**零渲染** marker"
                + "（裸 GameObject，无 Renderer / 无 RectTransform ⇒ 不参与布局、肉眼不可见），"
                + "再开一个决策（或最小化→恢复）触发第 2 次 Setup，观察谁被销毁："
                + "A=插 Content（实验组）· B=插 +0x50 的容器（阴性候选）· C=插 Content 但由我方在 t2 销毁（仪器自证）。"
                + "**只 new/Destroy 自己造的 GameObject**（名字前缀 OI_PD_MARKER_），不写任何游戏字段/数据/存档；"
                + "实验在第 2 次 Setup 后自动清理 A/B 并再判一次存活。"
                + "false = 一个钩子都不挂（连总线都不配）。开启需**重启游戏**；判读表见 "
                + "_handoff\\实现-分页决策观测探针-20261121.md §9");
            
            
            
            PagedDecisionInjectEnabled = cfg.Bind("PagedDecision", "Inject", false,
                "★【2.13.12】（默认关）启用分页决策注入：向 PagedDecisionPanelsDataJson 与 "
                + "CarouselChoicePageDataJson 各追加 1 条自建条目（追加式、不修改任何原条目）。"
                + "开之前请先备份存档；关掉后已注入的条目在重启后不再出现。");
            
            PagedDecisionOpenProbe = cfg.Bind("PagedDecision", "OpenProbeOnLoad", false,
                "★【2.13.12】（默认关）注入成功后自动打开自建分页决策面板一次，用于验证整条链。"
                + "面板会立刻盖住屏幕，验完请改回 false。不改任何原版数据。");
            
            SuppressCustomArt = cfg.Bind("Codex", "SuppressCustomArt", true,
                "（默认 true）抑制自建图供给：true 时完全不安装 AssetLoader.LoadAsset 的泛型 detour，"
                + "自建词条配图/轮播配图不再由加载器供给。"
                + "原因：挂泛型 LoadAsset 会经 IL2CPP 泛型共享波及音频加载，导致全局无声；"
                + "开启本项会失去自建图但保住声音。改 false 恢复 2.13.x 旧行为（出图但可能无声）。");

            Enabled = cfg.Bind("Economy", "Enabled", true,
                "经济结算总开关（false = 四条机制全部停用，完全等同原版）");

            EdEnabled = cfg.Bind("Economy.ED", "Enabled", true,
                "ED 机制：按经济显示状态每回合调整预算（本条为主机制）");
            DangerDelta = cfg.Bind("Economy.ED", "DangerDelta", -2, "显示「危险」时每回合预算变化");
            UnstableDelta = cfg.Bind("Economy.ED", "UnstableDelta", -1, "显示「不稳定」时每回合预算变化");
            StableDelta = cfg.Bind("Economy.ED", "StableDelta", 0, "显示「稳定」时每回合预算变化");
            GrowingDelta = cfg.Bind("Economy.ED", "GrowingDelta", 1, "显示「增长」时每回合预算变化");
            VeryGoodDelta = cfg.Bind("Economy.ED", "VeryGoodDelta", 1, "显示「极快增长」时每回合预算变化（本体不出现，DLC 用）");

            RegionsEnabled = cfg.Bind("Economy.Regions", "Enabled", true,
                "地区三档词条：贝吉亚/格鲁尼/洛伦/阿格兰 升档或降档时调整预算");
            RegionStepDelta = cfg.Bind("Economy.Regions", "StepDelta", 1,
                "每升降一个档位的预算变化（按档数计：跨两档 = 该值 ×2）");

            TaxEnabled = cfg.Bind("Economy.Tax", "Enabled", true, "税务组：税务效率经济 + 避税");
            TaxEfficientDelta = cfg.Bind("Economy.Tax", "EfficientDelta", 1,
                "「税务效率经济」为真时每回合预算变化");
            TaxAvoidanceDelta = cfg.Bind("Economy.Tax", "AvoidanceDelta", -1,
                "「避税」由假变真时一次性预算变化（不重复触发；逃税按设计不产生减益）");
            TaxEvasionDelta = cfg.Bind("Economy.Tax", "EvasionDelta", -1, "逃税为真时**每回合**预算变化（2.4.0 由「无效果」恢复为每回合扣除）");
            FixedCostTerms = cfg.Bind("Economy.PerTurn", "FixedCosts", "BaseGame.Situation_Welfare_FreeMedicine=-1",
                "每回合固定成本词条。两种写法都支持："
                + "① 变量名=增量（多个用 | 或 ; 分隔，旧格式）；"
                + "② 变量名|显示名|增量|组名（第 4 段组名可省略；同组项的增量求和后只显示一行，用组名作文案）。"
                + "默认：免费处方药（FreeMedicine）每回合 -1，自动归入「额外福利支出」组。");
            PerTurnExtraConditions = cfg.Bind("Economy.PerTurn", "ExtraConditions", "",
                "额外「每回合条件词条」：格式 变量名|显示名|增量 或 变量名|显示名|增量|组名（第 4 段为组名，可省略），"
                + "多条用 ; 分隔。填在这里即可新增同类机制，**无需改代码**"
                + "（例：BaseGame.Situation_Order_Corruption|腐败|-1 或 "
                + "BaseGame.Situation_X|某福利|-1|额外福利支出）。");

            TradeEnabled = cfg.Bind("Economy.Trade", "Enabled", true,
                "贸易量三档：每回合按当前档位调整预算（增加 / 恢复 / 减少）");
            TradeIncreasedDelta = cfg.Bind("Economy.Trade", "IncreasedDelta", 2, "贸易量「增加」时每回合预算变化");
            TradeRecoveredDelta = cfg.Bind("Economy.Trade", "RecoveredDelta", 1, "贸易量「恢复」时每回合预算变化");
            TradeDecreasedDelta = cfg.Bind("Economy.Trade", "DecreasedDelta", 0, "贸易量「减少」时每回合预算变化");

            TradeDealsEnabled = cfg.Bind("Economy.TradeDeals", "Enabled", true,
                "贸易协议：每签订一份（首次生效）一次性加成");
            TradeDealBonus = cfg.Bind("Economy.TradeDeals", "BonusPerDeal", 1, "每份贸易协议的一次性预算变化");

            TourismEnabled = cfg.Bind("Economy.Tourism", "Enabled", true,
                "旅游业三档：每回合按当前档位调整预算（蓬勃发展 / 平均水平 / 严重衰退）");
            TourismGoodDelta = cfg.Bind("Economy.Tourism", "GoodDelta", 2, "旅游业「蓬勃发展」时每回合预算变化");
            TourismAverageDelta = cfg.Bind("Economy.Tourism", "AverageDelta", 1, "旅游业「平均水平」时每回合预算变化");
            TourismBadDelta = cfg.Bind("Economy.Tourism", "BadDelta", 0, "旅游业「严重衰退」时每回合预算变化");

            GrowthEnabled = cfg.Bind("Economy.Growth", "Enabled", true,
                "增长组：8 个增长类词条由假变真时各触发一次");
            GrowthBonus = cfg.Bind("Economy.Growth", "BonusPerTerm", 1,
                "每个增长词条由假变真时的一次性预算变化");

            VerboseLog = cfg.Bind("Economy", "VerboseLog", false,
                "输出每次结算的明细日志（含各机制分项）");

            InGameDetail = cfg.Bind("Economy", "InGameDetail", true,
                "游戏内预算加减明细：把每回合「为何加减」渲染进 HUD「政府预算」的 tooltip"
                + "（2.7.3 起追加到 statTooltipText —— 游戏悬停真正渲染的字段；游戏原文原样保留，"
                + "明细段用成对标记包住，重复注入幂等）。只对本体战役生效。"
                + "false = 完全不介入，行为等同 2.6.0（明细只写日志与文件桥）");

            InGameDetailBackupSlot = cfg.Bind("Economy", "InGameDetailBackupSlot", false,
                "同时把同一份明细写进备用槽 statTooltipModifierText（2.7.2 的旧路径，游戏实测不渲染它，"
                + "留着是给「万一某些界面读它」上保险）。"
                + "若悬停里明细出现了**两份**（说明该槽位某个界面也在渲染），把这一项设为 false 即可。");

            InGameDetailProducer = cfg.Bind("Economy", "InGameDetailProducer", true,
                "【2.7.4 路线①】把明细注入到**悬停渲染源的生产者** TemplateHUDStat.GetStatTooltipText() 的返回值里，"
                + "并挂一条重写看门狗（游戏每次改写主槽文本时即时补回明细）。"
                + "理由：2.7.2/2.7.3 都证明了「只写字段」会被游戏随后的重写冲掉（真机日志 #3 读到 51 字符）——"
                + "在生产者处注入，游戏自己拼出来的那串文本里就带着明细，谁渲染都跑不掉。"
                + "false = 退回 2.7.3 行为（只写字段，可能仍被冲掉）");

            InGameDetailFrame = cfg.Bind("Economy", "InGameDetailFrame", false,
                "【2.7.9 引入 · 2.8.0 起默认 false】把预算明细**画进一个文本框**"
                + "（在文本里画出 ASCII 边框/内边距/居中标题，每行显示宽度严格相等）。"
                + "【为什么默认关了】用户真机实测 2.7.9 的文本框架**散架**（「各条之间甚至不能构成一个框」）："
                + "① TMP 的 enableWordWrapping=true 时，框整行比纯文本宽 6~8 列（两根竖线 + 左右内边距 + 条目缩进），"
                + "一旦超出 tooltip 文本框宽就会在框内折行；② 游戏字体未必等宽，靠空格凑出来的列（边框/内边距/居中）会错位。"
                + "【作用范围】只对 Detailed 形态有效 —— Rizia 形态**没有框**，本开关在那边完全无效（写了也不会画框）。"
                + "true = 把 Detailed 形态画进文本框（2.7.9 的行为，代码原样保留，随时可开回来）。");

            QuotesEnabled = cfg.Bind("Economy.Quotes", "Enabled", true,
                "【2.11.0】政府预算 HUD tooltip 最下方追加 4×4 预算引文。默认**开**；"
                + "关闭时与 2.10.125 的 tooltip 文本逐字节相同。");

            QuotesShowWhenDetailEmpty = cfg.Bind("Economy.Quotes", "ShowWhenDetailEmpty", true,
                "明细为空（尚未预演）时仍显示引文；false = 退回只在有明细时显示。");

            QuotesAnimations = cfg.Bind("Economy.Quotes", "Animations", true,
                "引文文本动效总开关：打字机(Typewriter)/Subtle/Electric/Crt 四种效果按引文格自动分配；false = 稳定静态引文。");
            QuotesTwCharFrames = cfg.Bind("Economy.Quotes", "TypewriterCharFrames", 12,
                "打字机：每出/吞一个字用多少帧（1 帧 ≈ 16.67ms）。12 ≈ 5 字/秒；调小更快。范围 1..60。");
            QuotesTwHoldFrames = cfg.Bind("Economy.Quotes", "TypewriterHoldFrames", 90,
                "打字机：整轮停顿帧数（正向打完停一半、逆向开始前再停一半）。90 ≈ 1.5 秒；调小更快。范围 0..600。");
            OligarchScandal = cfg.Bind("Wealth", "OligarchScandal", false,
                "【2.12.1】R8 丑闻惩罚：未豁免时每回合 Severity+1 且民意−2（豁免集四条任一命中则不加不扣）。");
            NewRegionsEnabled = cfg.Bind("NewRegions", "Enabled", true,
                "【2.13.15】三个新地区的经济系统（纳尔吉斯 / 盖尔斯兰 / 大霍尔索德）。"
                + "默认 false：数值变量与 10 条词条已就位，但**尚无驱动源**，"
                + "开着会看到三条永不变的低档词条且无法改变。2.14.0 起默认 true。");

            
            PillarInvestment = cfg.Bind("NewRegions", "PillarInvestment", true,
                "【2.14.0】「区域投资决定」的镜像决策（三大经济支柱地区：大霍尔索德 / 纳尔吉斯 / 盖尔斯兰）。"
                + "默认 false = 完全不写：不注入决策、不注入条件指令、不挂探针钩子。"
                + "开启后在第 4 回合第 2 步（与原版区域投资决策同一屏）多出一张卡片，"
                + "选项扣 2 政府预算、给民意（大霍尔索德 +2 / 纳尔吉斯 +1 / 盖尔斯兰 +1）与 Economy_<地区> +1。"
                + "与原版那条决策互不影响（可同时做）。");

            
            
            
            RegionEdOnTime = cfg.Bind("NewRegions", "RegionEdOnTime", true,
                "【2.14.0 · 第一巨构系统（合并）· 沿线档】某条巨构**准时完工** ⇒ 该线**沿线**地区 ED 各 +1。"
                + "判据（分线、非共用旗）：Turn01_InT_Investment_<X> == true && "
                + "BaseGameSupport.Journal_Turn06_<X>Opening == true。"
                + "H-3 公路 ⇒ 阿格兰 + 纳尔吉斯；L-1 铁路 ⇒ 纳尔吉斯 + 大霍尔索德 + 盖尔斯兰。"
                + "不准时完工 ⇒ +0（不给）。每条线**只发一次**（存档内闩 + 旁车兜底 + 闩不可读就拒绝发放）。"
                + "默认 false；同时要求 [NewRegions] Enabled=true。"
                + "★【2.14.0 合并】本行是**本档独有的开关**：合并后它只管「沿线档」，"
                + "不再牵连全国 ED / 格鲁尼·贝吉亚 / 绿交通（那三档归 [Mega] Enabled）。"
                + "反过来，[Mega] Enabled=true 时本档**也参与**（开总开关就整套）。"
                + "两行都关 ⇒ 整个第一巨构系统不动，只打一行 [OI][mega][gate]。");

            WealthOpeningBudget = cfg.Bind("Wealth", "OpeningBudget", 8,
                "【2.12.6.31 / 2.14.0】开局政府预算增量（**2.14.0 起默认 8**；设 0 = 关）。与 R1 同一时机写入：57286e38620f81ea5df151995b8c5f005c4053d891cf4e4b540e8865 BaseGame.GovernmentBudget +N3002");
            WealthOpeningCatchUp = cfg.Bind("Wealth", "OpeningCatchUp", false,
                "【2.12.6.26】旧存档补发 R1 开局增量（默认 false）。★ 只对\"序章已过、但当年没拿到这笔\"的存档用；"
                + "新战役不需要它（Run 挂点会自动发）。开启后下一次触发（悬停 tooltip 或任意自动存档）补一次，补完即锁定。");
            WealthMaxCap = cfg.Bind("Wealth", "MaxCap", 200,
                "【2.12.3.5】个人财富上限（改写游戏变量 Sordland_HUDStat_PersonalWealth_Max）。默认 200。");
            WealthEnabled = cfg.Bind("Wealth", "Enabled", true,
                "【2.12.0.14】个人财富写入总开关。开（2.13.15 起默认）=按账本规则改 BaseGame.PersonalWealth；关=零写入。");
            WealthTooltipWidth = cfg.Bind("Wealth", "TooltipWidth", 378.35f,
                
                "【2.12.0.18】个人财富 tooltip 宽度（像素）。默认 **378.35**。");
            WealthSeparateBox = cfg.Bind("Wealth", "SeparateBox", false,
                "【2.12.0.6】个人财富明细写进原生备槽（新框）并激活它。默认 false=走主槽追加（与政府预算同一条路）。");
            WealthProbe = cfg.Bind("Wealth", "Probe", false,
                "【2.12.0·只读】每回合读开局档位(BaseGame.Prologue_Birthplace_*)与个人财富，跑账本并打日志；不写任何数值。");
            QuotesWealthLine = cfg.Bind("Economy.Quotes", "WealthLine", true,
                "【2.12.0】在预算 tooltip 里追加一行「个人财富 N（min–max）」，数值取自 BaseGame.PersonalWealth。");
            QuotesLayoutProbe = cfg.Bind("Economy.Quotes", "LayoutProbe", false,
                "【排查】只读布局探针：打印 tooltip rect / anchor / pivot / ContentSizeFitter / 祖先链，每 300ms 最多一条。");
            QuotesHeightMode = cfg.Bind("Economy.Quotes", "HeightMode", 0,
                "高度模式：0 = 不碰 ContentSizeFitter（推荐，高度交 Unity）；1 = 每帧强制写 sizeDelta.y=preferredHeight+16。用于 A/B 定位。");
            QuotesIndentPercent = cfg.Bind("Economy.Quotes", "QuoteIndentPercent", 8,
                "引文块统一左缩进（百分比 0..40）。引文看起来偏左就调大；8 = 约一个半角字宽。");
            QuotesForceEffect = cfg.Bind("Economy.Quotes", "ForceEffect", "",
                "【调试/演示】强制所有引文用同一种动效：Typewriter / Subtle / Electric / Crt；空 = 按 4×4 格子自动分配。"
                + "用于在任意格子上预览打字机，不影响引文选择逻辑。");
            QuotesProbe = cfg.Bind("Economy.Quotes", "Probe", false,
                "【排查】一次性动画探针：写详细报告到 ProbeDir；默认 false。");
            QuotesProbeDir = cfg.Bind("Economy.Quotes", "ProbeDir", "",
                "【排查】探针报告目录。空 = 插件目录下 _verify\\artifacts（相对、可移植）。"
                + "不要写机器本地绝对路径——默认值会被编译进 DLL，发布门禁 tools\\cfg-default-scan 会拦。");
            QuotesStyle = cfg.Bind("Economy.Quotes", "Style", "Attributed",
                "引文排版：Attributed = 正文 + ——作者，《出处》；Bare = 只显示正文。");

            InGameDetailStyle = cfg.Bind("Economy", "InGameDetailStyle", "Rizia",
                "【2.8.0 引入 · 2.9.0 修正为真机形态】明细形态。"
                + "Rizia（默认）= 逐字节照搬 Rizia 的真实形态（2.9.0 按真机探针实测返回值重做）："
                + "首行 Per Turn:，然后**按正负分两组** —— 正数组在前、负数组在后，每组组头是 (±该组合计) <u>Total:</u>，"
                + "组内明细按数值降序、用 <indent=5%> … </indent> 包住，每条形态为 <color=色>(±N)</color> 说明"
                + "（**颜色只包数值**，色值取统计实例的 tooltipPositiveColor/tooltipNegativeColor，"
                + "实测 #0ED10E / #D11111，读不到回退这两个常量）；零值条目不进任何一组。"
                + "没有框、没有标题、没有【未来】/【当前】段头、没有分隔线、没有小计、全串末尾无换行"
                + "（证据：docs/借鉴-里齐亚真实明细格式-样本.txt，本机探针实测归档）。"
                + "Detailed = 2.7.8 的形态（标题 + 两段段头 + 小计，可选文本框），与 2.7.8 **逐字节相同**，"
                + "既有黄金串与基线比对全部照旧。"
                + "其余任何取值（含大小写不同与拼写错误）都按 Rizia 处理 —— 配置写坏也只会退回 Rizia，"
                + "绝不会意外退回那个真机散架的带框形态。");
            
            
            BindFullRunProbe(cfg);

            
            MigrateCfgSchema(cfg);

            QuoteAnimProbe.Init(QuotesProbeOn, ProbePaths.Resolve(QuotesProbeDirValue));
        }

        









        private static void ApplySchema11(ConfigFile cfg, string path)
        {
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; int changed = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "Mega") continue;
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*(Enabled|GreenTransport)\s*=\s*)(false)(\s*)$");
                    if (!m.Success) continue;
                    lines[i] = m.Groups[1].Value + "true" + m.Groups[4].Value;
                    changed++;
                }
                if (changed == 0) { _log?.LogInfo("[OI][cfg] schema11：[Mega] 无可迁移项 ⇒ 不改"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema11：[Mega] " + changed + " 项已改为 true（第一巨构加成现在默认开启）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema11 失败：" + e.Message); }
        }

        









        private static void ApplySchema10(ConfigFile cfg, string path)
        {
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; int changed = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "NewRegions") continue;
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*(Enabled|PillarInvestment|RegionEdOnTime)\s*=\s*)(false)(\s*)$");
                    if (!m.Success) continue;
                    lines[i] = m.Groups[1].Value + "true" + m.Groups[4].Value;
                    changed++;
                }
                if (changed == 0)
                {
                    _log?.LogInfo("[OI][cfg] schema10：[NewRegions] 无可迁移项（已是 true 或缺键）⇒ 不改");
                    return;
                }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema10：[NewRegions] " + changed + " 项已改为 true（三地区系统现在默认开启）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema10 失败：" + e.Message); }
        }

        









        private static void ApplySchema9(ConfigFile cfg, string path)
        {
            const string OLD_DEFAULT = "基础设施";
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; bool changed = false;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "T1") continue;
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*TargetText\s*=\s*)(.*?)(\s*)$");
                    if (!m.Success) continue;
                    if (m.Groups[2].Value != OLD_DEFAULT) break;   
                    lines[i] = m.Groups[1].Value + m.Groups[3].Value;
                    changed = true; break;
                }
                if (!changed) { _log?.LogInfo("[OI][cfg] schema9：[T1] TargetText 不是旧默认值 ⇒ 不改"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema9：[T1] TargetText 「基础设施」⇒ 空串"
                    + "（任一匹配 + 较泛令牌 会把 H-3 选项插进不相干对话）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema9 失败：" + e.Message); }
        }

        









        private static void ApplySchema8(ConfigFile cfg, string path)
        {
            string[] KEYS = { "Enabled", "ShowWhenDetailEmpty" };
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; int changed = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "Economy.Quotes") continue;
                    foreach (var k in KEYS)
                    {
                        var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                            @"^(\s*" + System.Text.RegularExpressions.Regex.Escape(k) + @"\s*=\s*)(\S+)(\s*)$");
                        if (!m.Success) continue;
                        if (m.Groups[2].Value == "true") break;
                        lines[i] = m.Groups[1].Value + "true" + m.Groups[3].Value;
                        changed++; break;
                    }
                }
                if (changed == 0) { _log?.LogInfo("[OI][cfg] schema8：引文两项已是 true ⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema8：引文相关 " + changed + " 项已恢复为 true");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema8 失败：" + e.Message); }
        }

        












        private static void ApplySchema7(ConfigFile cfg, string path)
        {
            string[][] WANT = {
                new[] { "Mega", "Enabled" },
                new[] { "Mega", "GreenTransport" },
                new[] { "Wealth", "OligarchScandal" },
            };
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; int changed = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec == null) continue;
                    foreach (var w in WANT)
                    {
                        if (curSec != w[0]) continue;
                        var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                            @"^(\s*" + System.Text.RegularExpressions.Regex.Escape(w[1]) + @"\s*=\s*)(\S+)(\s*)$");
                        if (!m.Success) continue;
                        if (m.Groups[2].Value == "false") break;
                        lines[i] = m.Groups[1].Value + "false" + m.Groups[3].Value;
                        changed++; break;
                    }
                }
                if (changed == 0) { _log?.LogInfo("[OI][cfg] schema7：Mega/GreenTransport/OligarchScandal 已是关 ⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema7：" + changed + " 项已改回 false（Mega / GreenTransport / OligarchScandal）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema7 失败：" + e.Message); }
        }

        














        private static void ApplySchema6(ConfigFile cfg, string path)
        {
            string[] KEYS = { "Enabled", "ShowWhenDetailEmpty" };
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; int changed = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "Economy.Quotes") continue;
                    foreach (var k in KEYS)
                    {
                        var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                            @"^(\s*" + System.Text.RegularExpressions.Regex.Escape(k) + @"\s*=\s*)(\S+)(\s*)$");
                        if (!m.Success) continue;
                        if (m.Groups[2].Value == "false") break;
                        lines[i] = m.Groups[1].Value + "false" + m.Groups[3].Value;
                        changed++; break;
                    }
                }
                if (changed == 0) { _log?.LogInfo("[OI][cfg] schema6：引文已是关 ⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema6：引文相关 " + changed + " 项已改回 false");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema6 失败：" + e.Message); }
        }

        














        private static void ApplySchema5(ConfigFile cfg, string path)
        {
            string[] WANT = { "T1Exp", "Company", "V2", "T3" };
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; int changed = 0;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec == null || Array.IndexOf(WANT, curSec) < 0) continue;
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*Enabled\s*=\s*)(\S+)(\s*)$");
                    if (!m.Success) continue;
                    if (m.Groups[2].Value == "false") continue;
                    lines[i] = m.Groups[1].Value + "false" + m.Groups[3].Value;
                    changed++;
                }
                if (changed == 0) { _log?.LogInfo("[OI][cfg] schema5：四个实验性开关已全是关 ⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema5：已把 " + changed + " 个实验性开关改回 false"
                    + "（T1Exp / Company / V2 / T3）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema5 失败：" + e.Message); }
        }

        











        private static void ApplySchema4(ConfigFile cfg, string path)
        {
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; bool changed = false;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "T1") continue;
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*Enabled\s*=\s*)(\S+)(\s*)$");
                    if (!m.Success) continue;
                    if (m.Groups[2].Value == "false") break;
                    lines[i] = m.Groups[1].Value + "false" + m.Groups[3].Value;
                    changed = true; break;
                }
                if (!changed) { _log?.LogInfo("[OI][cfg] schema4：T1 已是关闭 ⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema4：已把 [T1] Enabled 改回 false"
                    + "（2026-11-27 玩家实测：开启后会在错误对话插入选项且台词重复）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema4 失败：" + e.Message); }
        }

        



















        private static void ApplySchema3(ConfigFile cfg, string path)
        {
            
            string[] FLIPS =
            {
                
                "Probe.FullRun|Enabled|false",
                "Probe.FullRun|SnapshotOnSave|false",
                "Probe.FullRun|SnapshotOnStep|false",
                "Probe.FullRun|IncludeInstruction|false",
                "Probe|IsRadioProbe|false",
                "Wealth|Probe|false",
                
                "Debug|FastForwardDelayedEffects|false",
                
                "T1|Enabled|true",
                "Company|Enabled|true",
                "Mega|Enabled|true",
                "T3|Enabled|true",
                "V2|Enabled|true",
                "T1Exp|Enabled|true",
                "C2|MultiSelect|true",
                "Mega2|Enabled|true",
                "Economy.Quotes|Enabled|true",
                "Wealth|Enabled|true",
                "Wealth|OligarchScandal|true",
                "OurDecrees|DebugOpen|true",
            };

            var bySec = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string[]>>();
            foreach (var spec in FLIPS)
            {
                var a = spec.Split('|');
                if (a.Length != 3) continue;
                System.Collections.Generic.List<string[]> l;
                if (!bySec.TryGetValue(a[0], out l)) { l = new System.Collections.Generic.List<string[]>(); bySec[a[0]] = l; }
                l.Add(new[] { a[1], a[2] });
            }

            string[] lines;
            try { lines = System.IO.File.ReadAllLines(path); }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema3 读不到 cfg：" + e.Message); return; }

            string curSec = null; int changed = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                string t = lines[i].Trim();
                if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                if (curSec == null) continue;
                System.Collections.Generic.List<string[]> want;
                if (!bySec.TryGetValue(curSec, out want)) continue;
                foreach (var kv in want)
                {
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*" + System.Text.RegularExpressions.Regex.Escape(kv[0]) + @"\s*=\s*)(\S+)(\s*)$");
                    if (!m.Success) continue;
                    if (m.Groups[2].Value == kv[1]) continue;
                    lines[i] = m.Groups[1].Value + kv[1] + m.Groups[3].Value;
                    changed++;
                    break;
                }
            }

            if (changed == 0) { _log?.LogInfo("[OI][cfg] schema3：探针/功能开关已是目标值 ⇒ 无需改动"); return; }
            try
            {
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema3：探针已关、功能已开，共改动 " + changed + " 项"
                    + "（原 cfg 已备份为 *.bak-cfgschema3）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema3 写回失败：" + e.Message); }
        }

        


















        private static void MigrateCfgSchema(ConfigFile cfg)
        {
            const int SCHEMA = 11;
            try
            {
                string path = null;
                try { if (cfg != null) path = cfg.ConfigFilePath; } catch { }
                if (string.IsNullOrEmpty(path)) { _log?.LogWarning("[OI][cfg] 拿不到 cfg 路径 ⇒ 跳过迁移"); return; }

                string marker = path + ".schema";
                int have = 0;
                try { if (System.IO.File.Exists(marker)) int.TryParse(System.IO.File.ReadAllText(marker).Trim(), out have); } catch { }
                if (have >= SCHEMA) return;

                int before = -1;
                try { if (WealthOpeningBudget != null) before = WealthOpeningBudget.Value; } catch { }

                
                try
                {
                    if (System.IO.File.Exists(path))
                    {
                        string bak = path + ".bak-cfgschema" + SCHEMA;
                        if (!System.IO.File.Exists(bak)) System.IO.File.Copy(path, bak, false);
                    }
                }
                catch (Exception eb) { _log?.LogWarning("[OI][cfg] 备份失败（继续）：" + eb.Message); }

                
                if (before == 0 && WealthOpeningBudget != null)
                {
                    WealthOpeningBudget.Value = 8;
                    _log?.LogInfo("[OI][cfg] ★ 迁移 cfg→schema" + SCHEMA + "：Wealth.OpeningBudget 0 → 8"
                        + "（原文件已备份为 *.bak-cfgschema" + SCHEMA + "）");
                }
                else
                {
                    _log?.LogInfo("[OI][cfg] 迁移 cfg→schema" + SCHEMA + "：OpeningBudget=" + before + " ⇒ 无需改动");
                }

                if (have < 3) ApplySchema3(cfg, path);
                
                if (have < 4) ApplySchema4(cfg, path);
                
                if (have < 5) ApplySchema5(cfg, path);
                
                if (have < 6) ApplySchema6(cfg, path);
                
                if (have < 7) ApplySchema7(cfg, path);
                
                if (have < 8) ApplySchema8(cfg, path);
                
                if (have < 9) ApplySchema9(cfg, path);
                
                if (have < 10) ApplySchema10(cfg, path);
                
                if (have < 11) ApplySchema11(cfg, path);

                try { System.IO.File.WriteAllText(marker, SCHEMA.ToString()); } catch { }
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] 迁移异常（已吞）：" + e.Message); }
        }

        
        
        
        public static ConfigEntry<bool> FullRunProbeEnabled;
        public static ConfigEntry<string> FullRunProbeDir;
        public static ConfigEntry<string> FullRunProbeFile;
        public static ConfigEntry<int> FullRunProbeMaxLines;
        public static ConfigEntry<int> FullRunProbeMaxPerType;
        public static ConfigEntry<int> FullRunProbeSuppressEvery;
        public static ConfigEntry<bool> FullRunProbeSnapshotOnSave;
        public static ConfigEntry<bool> FullRunProbeSnapshotOnStep;
        public static ConfigEntry<bool> FullRunProbeIncludeInstruction;
        public static ConfigEntry<bool> FullRunProbeConsole;

        private static void BindFullRunProbe(ConfigFile cfg)
        {
            FullRunProbeEnabled = cfg.Bind("Probe.FullRun", "Enabled", false,
                "全流程只读探针总开关。true = 挂只读钩子并追加写 JSONL（不修改任何游戏状态）；"
                + "false = 一个钩子都不挂、不写任何文件（完全等同没有本探针）。");
            FullRunProbeDir = cfg.Bind("Probe.FullRun", "Dir", "",
                "JSONL 目录。空 = 插件目录下的 _verify\\artifacts（相对、可移植）。"
                + "不要写机器本地绝对路径——默认值会被编译进 DLL，发布门禁会拦。");
            FullRunProbeFile = cfg.Bind("Probe.FullRun", "File", "fullrun.jsonl",
                "JSONL 文件名（追加写；按 session.start 分段）。");
            FullRunProbeMaxLines = cfg.Bind("Probe.FullRun", "MaxLines", 200000,
                "全局行数硬上限（含 probe.suppressed 行）。达到上限后不再写普通事件，"
                + "但会周期性写 probe.suppressed 报告各类型被丢多少行。");
            FullRunProbeMaxPerType = cfg.Bind("Probe.FullRun", "MaxPerType", 50000,
                "每种事件类型的行数上限；超出后累计到 probe.suppressed（绝不静默丢弃）。");
            FullRunProbeSuppressEvery = cfg.Bind("Probe.FullRun", "SuppressEvery", 100,
                "每累计丢弃多少行写一次 probe.suppressed（同时写各类型累计丢弃数）；"
                + "进程退出时再补一次。");
            FullRunProbeSnapshotOnSave = cfg.Bind("Probe.FullRun", "SnapshotOnSave", false,
                "每次存档（TurnSave / Autosave / ManualSave）写一条 state.snapshot。");
            FullRunProbeSnapshotOnStep = cfg.Bind("Probe.FullRun", "SnapshotOnStep", false,
                "每次回合边界（turn 变化）写一条 state.snapshot。");
            FullRunProbeIncludeInstruction = cfg.Bind("Probe.FullRun", "IncludeInstruction", false,
                "事件里是否附带 Instruction 原文（false = 只带稳定 hash，文件更小）。");
            FullRunProbeConsole = cfg.Bind("Probe.FullRun", "Console", false,
                "是否把每条探针事件也复制到 BepInEx 控制台（默认 false：JSONL 才是权威产物）。");
        }

        public static bool FullRunProbeOn
        {
            get { try { return FullRunProbeEnabled == null || FullRunProbeEnabled.Value; } catch { return false; } }
        }
        public static string FullRunProbeDirValue
        {
            get { try { return FullRunProbeDir == null ? "" : (FullRunProbeDir.Value ?? "").Trim(); } catch { return ""; } }
        }
        public static string FullRunProbeFileValue
        {
            get
            {
                try
                {
                    string v = FullRunProbeFile == null ? "fullrun.jsonl" : (FullRunProbeFile.Value ?? "fullrun.jsonl").Trim();
                    return v.Length == 0 ? "fullrun.jsonl" : v;
                }
                catch { return "fullrun.jsonl"; }
            }
        }
        public static int FullRunProbeMaxLinesValue
        {
            get { try { return FullRunProbeMaxLines == null ? 200000 : Math.Max(1000, FullRunProbeMaxLines.Value); } catch { return 200000; } }
        }
        public static int FullRunProbeMaxPerTypeValue
        {
            get
            {
                try
                {
                    int v = FullRunProbeMaxPerType == null ? 50000 : FullRunProbeMaxPerType.Value;
                    if (v < 100) v = 100;
                    int cap = FullRunProbeMaxLinesValue;
                    return v > cap ? cap : v;
                }
                catch { return 50000; }
            }
        }
        public static int FullRunProbeSuppressEveryValue
        {
            get { try { return FullRunProbeSuppressEvery == null ? 100 : Math.Max(1, FullRunProbeSuppressEvery.Value); } catch { return 100; } }
        }
        public static bool FullRunProbeSnapshotOnSaveOn
        {
            get { try { return FullRunProbeSnapshotOnSave == null || FullRunProbeSnapshotOnSave.Value; } catch { return true; } }
        }
        public static bool FullRunProbeSnapshotOnStepOn
        {
            get { try { return FullRunProbeSnapshotOnStep == null || FullRunProbeSnapshotOnStep.Value; } catch { return true; } }
        }
        public static bool FullRunProbeIncludeInstructionOn
        {
            get { try { return FullRunProbeIncludeInstruction == null || FullRunProbeIncludeInstruction.Value; } catch { return true; } }
        }
        public static bool FullRunProbeConsoleOn
        {
            get { try { return FullRunProbeConsole != null && FullRunProbeConsole.Value; } catch { return false; } }
        }

        
        public static bool EffectiveEnabled { get { return Bridge.OvEconomyEnabled ?? (Enabled != null && Enabled.Value); } }
        public static int EffDangerDelta { get { return Bridge.OvDangerDelta ?? Value(DangerDelta, -2); } }
        public static int EffUnstableDelta { get { return Bridge.OvUnstableDelta ?? Value(UnstableDelta, -1); } }
        public static int EffStableDelta { get { return Bridge.OvStableDelta ?? Value(StableDelta, 0); } }
        public static int EffGrowingDelta { get { return Bridge.OvGrowingDelta ?? Value(GrowingDelta, 1); } }
        public static int EffVeryGoodDelta { get { return Bridge.OvVeryGoodDelta ?? Value(VeryGoodDelta, 1); } }
        public static int EffRegionStepDelta { get { return Bridge.OvRegionStepDelta ?? Value(RegionStepDelta, 1); } }
        public static int EffTaxEfficientDelta { get { return Bridge.OvTaxEfficientDelta ?? Value(TaxEfficientDelta, 1); } }
        public static int EffTaxAvoidanceDelta { get { return Bridge.OvTaxAvoidanceDelta ?? Value(TaxAvoidanceDelta, -1); } }
        public static int EffTaxEvasionDelta { get { return Bridge.OvTaxEvasionDelta ?? Value(TaxEvasionDelta, -1); } }
        public static string FixedCostsRaw { get { return FixedCostTerms != null ? (FixedCostTerms.Value ?? "") : ""; } }
        
        public static string PerTurnExtraConditionsRaw { get { return PerTurnExtraConditions != null ? (PerTurnExtraConditions.Value ?? "") : ""; } }
        public static int EffGrowthBonus { get { return Bridge.OvGrowthBonus ?? Value(GrowthBonus, 1); } }

        private static int Value(ConfigEntry<int> e, int dflt) { return e != null ? e.Value : dflt; }
        private static bool On(ConfigEntry<bool> e) { return e != null && e.Value; }
        
        private static string Raw(ConfigEntry<string> e) { return e != null ? (e.Value ?? "") : ""; }

        public static bool EdOn { get { return On(EdEnabled); } }
        
        public static bool InGameDetailBackupSlotOn { get { return On(InGameDetailBackupSlot); } }
        
        public static bool InGameDetailProducerOn { get { return On(InGameDetailProducer); } }
        public static bool QuotesEnabledOn { get { return On(QuotesEnabled); } }
        public static bool QuotesShowWhenDetailEmptyOn { get { return On(QuotesShowWhenDetailEmpty); } }
        public static bool QuotesAnimationsOn { get { return On(QuotesAnimations); } }

        
        public static float WealthTooltipWidthOn
        {
            get { try { return WealthTooltipWidth == null ? 378.35f : WealthTooltipWidth.Value; } catch { return 378.35f; } }
        }

        
        public static bool OligarchScandalOn
        {
            get { try { return OligarchScandal != null && OligarchScandal.Value; } catch { return false; } }
        }

        

        public static bool NewRegionsEnabledOn
        {
            get { try { return NewRegionsEnabled != null && NewRegionsEnabled.Value; } catch { return false; } }
        }

        



        public static bool PillarInvestmentOn
        {
            get { try { return PillarInvestment != null && PillarInvestment.Value; } catch { return false; } }
        }

        public static int WealthOpeningBudgetOn
        {
            get { try { return WealthOpeningBudget == null ? 0 : WealthOpeningBudget.Value; } catch { return 0; } }
        }

        public static bool WealthOpeningCatchUpOn
        {
            get { try { return WealthOpeningCatchUp != null && WealthOpeningCatchUp.Value; } catch { return false; } }
        }

        public static int WealthMaxCapOn
        {
            get { try { return WealthMaxCap == null ? 200 : WealthMaxCap.Value; } catch { return 200; } }
        }

        
        public static bool WealthEnabledOn
        {
            get { try { return WealthEnabled != null && WealthEnabled.Value; } catch { return false; } }
        }

        
        public static bool WealthSeparateBoxOn
        {
            get { try { return WealthSeparateBox != null && WealthSeparateBox.Value; } catch { return false; } }
        }

        
        public static bool WealthProbeOn
        {
            get { try { return WealthProbe == null || WealthProbe.Value; } catch { return true; } }
        }

        
        public static bool QuotesWealthLineOn
        {
            get { try { return QuotesWealthLine == null || QuotesWealthLine.Value; } catch { return true; } }
        }

        public static bool QuoteLayoutProbeOn { get { try { return QuotesLayoutProbe != null && QuotesLayoutProbe.Value; } catch { return false; } } }

        
        public static int QuotesHeightModeOn
        {
            get { try { return QuotesHeightMode == null ? 0 : Math.Max(0, Math.Min(1, QuotesHeightMode.Value)); } catch { return 0; } }
        }

        
        public static double QuotesIndentPercentOn
        {
            get
            {
                try
                {
                    var e = QuotesIndentPercent;
                    int v = e == null ? 8 : e.Value;
                    if (v < 0) v = 0;
                    if (v > 40) v = 40;
                    return v;
                }
                catch { return 8; }
            }
        }

        
        public static int TypewriterCharFramesOn
        {
            get
            {
                try
                {
                    var e = QuotesTwCharFrames;
                    int v = e == null ? 12 : e.Value;
                    if (v < 1) v = 1;
                    if (v > 60) v = 60;
                    return v;
                }
                catch { return 12; }
            }
        }

        
        public static int TypewriterHoldFramesOn
        {
            get
            {
                try
                {
                    var e = QuotesTwHoldFrames;
                    int v = e == null ? 90 : e.Value;
                    if (v < 0) v = 0;
                    if (v > 600) v = 600;
                    return v;
                }
                catch { return 90; }
            }
        }

        
        public static QuoteEffect? QuotesForcedEffect()
        {
            try
            {
                var e = QuotesForceEffect;
                if (e == null || string.IsNullOrEmpty(e.Value)) return null;
                var v = e.Value.Trim();
                if (v.Equals("Typewriter", StringComparison.OrdinalIgnoreCase)) return QuoteEffect.Typewriter;
                if (v.Equals("Subtle", StringComparison.OrdinalIgnoreCase)) return QuoteEffect.Subtle;
                if (v.Equals("Electric", StringComparison.OrdinalIgnoreCase)) return QuoteEffect.Electric;
                if (v.Equals("Crt", StringComparison.OrdinalIgnoreCase)) return QuoteEffect.Crt;
                return null;
            }
            catch { return null; }
        }
        public static bool QuotesProbeOn { get { return On(QuotesProbe); } }
        public static string QuotesProbeDirValue
        {
            get { return QuotesProbeDir == null ? "" : (QuotesProbeDir.Value ?? "").Trim(); }
        }
        public static bool QuotesAttributedOn
        {
            get
            {
                try
                {
                    return QuotesStyle == null
                        || string.IsNullOrEmpty(QuotesStyle.Value)
                        || !string.Equals(QuotesStyle.Value.Trim(), "Bare", StringComparison.OrdinalIgnoreCase);
                }
                catch { return true; }
            }
        }
        
        public static bool InGameDetailFrameOn { get { return On(InGameDetailFrame); } }
        
        public static int InGameDetailStyleKind
        {
            get { return InGameDetailFormat.ParseStyle(InGameDetailStyle != null ? InGameDetailStyle.Value : null); }
        }
        
        public static string InGameDetailStyleRaw
        {
            get { return InGameDetailStyle != null ? (InGameDetailStyle.Value ?? "") : ""; }
        }
        public static bool RegionsOn { get { return On(RegionsEnabled); } }
        public static bool TaxOn { get { return On(TaxEnabled); } }
        public static bool GrowthOn { get { return On(GrowthEnabled); } }
        public static bool TourismOn { get { return On(TourismEnabled); } }
        public static bool TradeOn { get { return On(TradeEnabled); } }
        public static bool TradeDealsOn { get { return On(TradeDealsEnabled); } }
        public static int EffTradeIncreasedDelta { get { return Bridge.OvTradeIncreasedDelta ?? Value(TradeIncreasedDelta, 2); } }
        public static int EffTradeRecoveredDelta { get { return Bridge.OvTradeRecoveredDelta ?? Value(TradeRecoveredDelta, 1); } }
        public static int EffTradeDecreasedDelta { get { return Bridge.OvTradeDecreasedDelta ?? Value(TradeDecreasedDelta, 0); } }
        public static int EffTradeDealBonus { get { return Bridge.OvTradeDealBonus ?? Value(TradeDealBonus, 1); } }
        public static int EffTourismGoodDelta { get { return Bridge.OvTourismGoodDelta ?? Value(TourismGoodDelta, 2); } }
        public static int EffTourismAverageDelta { get { return Bridge.OvTourismAverageDelta ?? Value(TourismAverageDelta, 1); } }
        public static int EffTourismBadDelta { get { return Bridge.OvTourismBadDelta ?? Value(TourismBadDelta, 0); } }
        public static void LogValues(string reason)
        {
            try
            {
                _log.LogInfo("[OI] " + reason + "："
                    + "经济=" + Enabled.Value
                    + " | ED=" + EdEnabled.Value + "(" + DangerDelta.Value + "/" + UnstableDelta.Value
                        + "/" + StableDelta.Value + "/" + GrowingDelta.Value + ")"
                    + " | 地区=" + RegionsEnabled.Value + "(步长" + RegionStepDelta.Value + ")"
                    + " | 税务=" + TaxEnabled.Value + "(效率" + TaxEfficientDelta.Value + ",避税" + TaxAvoidanceDelta.Value + ")"
                    + " | 增长=" + GrowthEnabled.Value + "(+" + GrowthBonus.Value + ")"
                    + " | 旅游/贸易=" + TourismEnabled.Value + "/" + TradeEnabled.Value
                    + " | 明细=" + (InGameDetail != null && InGameDetail.Value)
                        + "（" + (InGameDetailStyleKind == InGameDetailFormat.StyleRizia ? "Rizia" : "Detailed")
                        + "，生产者=" + (InGameDetailProducerOn ? "开" : "关") + "）");
                if (VerboseLog == null || !VerboseLog.Value) return;
                _log.LogDebug("[OI] " + reason + "（详细）："
                    + "旅游=" + TourismGoodDelta.Value + "/" + TourismAverageDelta.Value + "/" + TourismBadDelta.Value
                    + " 贸易=" + TradeIncreasedDelta.Value + "/" + TradeRecoveredDelta.Value + "/" + TradeDecreasedDelta.Value
                    + " 协议=" + TradeDealsEnabled.Value + "(+" + TradeDealBonus.Value + ")"
                    + " | T1=" + (T1Both != null && T1Both.Value)
                        + " 判据=[" + Raw(T1TargetText) + "]"
                        + " 选项=[" + Raw(T1OptionText) + "]"
                        + " Diag=[" + Raw(T1Diag) + "]"
                    + " | T1Ask=" + (T1AskEnabled != null && T1AskEnabled.Value)
                    + " | T3=" + (T3Enabled != null && T3Enabled.Value));
            }
            catch { }
        }
    }
}
