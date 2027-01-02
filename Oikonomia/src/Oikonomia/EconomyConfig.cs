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
        










        public static ConfigEntry<bool> LuaEval;
        






        public static ConfigEntry<bool> PagedDecisionInjectEnabled;
        









        public static ConfigEntry<bool> PagedDecisionOpenProbe;

        

























        public static ConfigEntry<bool> SuppressCustomArt;

        
        public static ConfigEntry<bool> C2MultiSelect;
        
        public static ConfigEntry<string> C2Prefixes;
        
        public static ConfigEntry<int> C2MinChoices;
        public static ConfigEntry<int> C2MaxChoices;
        
        public static ConfigEntry<bool> Mega2Enabled;
        
        public static ConfigEntry<bool> Mega2ForceBuilt;
        public static ConfigEntry<bool> Mega2SyncBuilt;
        public static ConfigEntry<bool> ExtraTurnEnabled;
        
        public static ConfigEntry<bool> EndingTitleEnabled;
        
        public static ConfigEntry<bool> CorruptionEnabled;
        
        public static ConfigEntry<string> C2Engine;
        
        public static ConfigEntry<string> C2ConfirmText;
        
        public static ConfigEntry<int> C2BudgetFloor;
        


        public static ConfigEntry<bool> C2Deselect;

        
        








        public static ConfigEntry<bool> BillsEnabled;
        




        public static ConfigEntry<int> BillsTurnNo;
        



        public static ConfigEntry<int> BillsStepNo;

        
        











        public static ConfigEntry<bool> TaxMoveEnabled;

        
        public static ConfigEntry<bool> T1Both;
        public static ConfigEntry<string> T1OptionText;

        





        public static ConfigEntry<string> T1Mode400;

        






        public static ConfigEntry<bool> T1AskEnabled;
        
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
        
        public static ConfigEntry<bool> QuotesWealthEnabled;
        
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
        








        public static ConfigEntry<bool> LawRegionBonus;

        
        
        
        
        

        





        public static ConfigEntry<bool> RegionEDEnabled;

        




        public static ConfigEntry<string> RegionEDForce;

        





        public static ConfigEntry<bool> RegionEDYield;

        



        public static ConfigEntry<bool> RegionEDJournal;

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
        
        public static bool LuaEvalProbeOn { get { return On(LuaEval); } }
        
        public static bool PagedDecisionInjectOn { get { return On(PagedDecisionInjectEnabled); } }
        
        public static bool PagedDecisionOpenProbeOn { get { return On(PagedDecisionOpenProbe); } }
        
        public static bool SuppressCustomArtOn { get { return On(SuppressCustomArt); } }
        
        public static bool C2MultiSelectOn { get { return On(C2MultiSelect); } }
        

        public static bool Mega2On { get { return On(Mega2Enabled); } }
        
        public static bool Mega2ForceBuiltOn { get { return On(Mega2ForceBuilt); } }
        
        public static bool Mega2SyncBuiltOn { get { return On(Mega2SyncBuilt); } }
        
        public static bool ExtraTurnOn { get { return On(ExtraTurnEnabled); } }
        
        public static bool EndingTitleOn { get { return On(EndingTitleEnabled); } }
        

        public static bool CorruptionOn { get { return On(CorruptionEnabled); } }
        
        public static bool T1BothOn { get { return On(T1Both); } }
        




        public static bool T1AskOn
        {
            get { try { return T1AskEnabled == null || T1AskEnabled.Value; } catch { return true; } }
        }
        public static string T1AskOptionValue
        {
            get { try { return T1AskOption == null ? "" : (T1AskOption.Value ?? ""); } catch { return ""; } }
        }
        public static string T1AskSimonValue
        {
            get { try { return T1AskSimon == null ? "" : (T1AskSimon.Value ?? ""); } catch { return ""; } }
        }
        public static string T1AskSimonEconValue
        {
            get { try { return T1AskSimonEcon == null ? "" : (T1AskSimonEcon.Value ?? ""); } catch { return ""; } }
        }
        public static int T1AskSimonEconGapValue
        {
            get { try { return T1AskSimonEconGap == null ? 1 : T1AskSimonEconGap.Value; } catch { return 1; } }
        }
        
        public static bool CompanyProbeOn { get { return On(CompanyProbe); } }
        
        public static bool MegaBonusOn { get { return On(MegaBonus); } }
        public static int MegaStartEdValue { get { try { return MegaStartEd == null ? 1 : MegaStartEd.Value; } catch { return 1; } } }
        public static int MegaBothEdValue { get { try { return MegaBothEd == null ? 3 : MegaBothEd.Value; } catch { return 3; } } }
        public static int MegaRegionEdValue { get { try { return MegaRegionEd == null ? 1 : MegaRegionEd.Value; } catch { return 1; } } }
        public static bool MegaGreenTransportValue { get { try { return MegaGreenTransport == null || MegaGreenTransport.Value; } catch { return false; } } }
        
        public static bool RegionEdOnTimeOn { get { return On(RegionEdOnTime); } }
        



        public static bool LawRegionBonusOn
        {
            get { try { return LawRegionBonus != null && LawRegionBonus.Value; } catch { return false; } }
        }

        



        public static string T1Mode400Value
        {
            get
            {
                try { return Raw(T1Mode400).Trim().ToLowerInvariant(); }
                catch { return ""; }
            }
        }
        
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
        




        public static bool C2DeselectOn { get { return On(C2Deselect); } }

        
        
        public static bool BillsOn { get { return On(BillsEnabled); } }
        
        public static int BillsTurnNoValue { get { try { return BillsTurnNo == null ? 0 : BillsTurnNo.Value; } catch { return 0; } } }
        
        public static int BillsStepNoValue { get { try { return BillsStepNo == null ? 0 : BillsStepNo.Value; } catch { return 0; } } }
        
        public static bool TaxMoveOn { get { return On(TaxMoveEnabled); } }
        public static bool T3ForceUnderhallOn { get { try { return T3ForceUnderhall != null && T3ForceUnderhall.Value; } catch { return false; } } }
        public static bool T3ProbeOn { get { try { return T3Probe != null && T3Probe.Value; } catch { return false; } } }

        public static void Init(ConfigFile cfg, ManualLogSource log)
        {
            _log = log;

            T1Both = cfg.Bind("T1", "Enabled", true,
                "T1 真补丁（2.10.0）。★【2026-12-25 实测】当前默认 **true**（2.15.0-CTP.7 起由 false 改回 true，git 181f377）；历史上 2.13.16 那段「默认 false」的描述已过期。2026-11-27 玩家反馈：开启后在「和谢尔盖对话」中途插入了双项目选项，且 YOU 行与旁白行、格斯台词各重复一次。T1 曾在 2.13.16–2.15.0 长期默认关、且**3.x 注入层从未在 4.0.0 真机走通**（4.0.0 走 T1Both4）；这句是历史记录、**不是现状**。原说明：Turn1 基建那段对话里追加一个「同时为两个项目拨款」选项，点击时本补丁执行那两句指令。"
                + "★【2026-11-29】「插进谢尔盖对话」那一条已按调查报告的定论修掉：判据补了**场次（会话）维度** —— "
                + "只在「本进程已注入过的那场对话」或「含原版 T1 施工脚本节点的那场对话」里动手；"
                + "取不到会话身份/不认那场一律**不插入**（fail-closed，日志 `[OI][t1][v2][scope]`）。"
                + "同一轮未修的还有「链只播一次」（另一条根因，见 docs 的排期）。"
                + "只做内存操作 + 日志、不改任何数据文件；false = 一个钩子都不挂（完全无副作用）。");
            T1OptionText = cfg.Bind("T1", "OptionText", "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。",
                "追加项的文案（★ 2.12.5.6 起默认写成 **玩家的一句完整宣言**，与游戏自己的选项同款句式；"
                + "改它不用重编译 ✓）。★【2.17.60】[T1] 的 3.x-only 键（Hook*/TargetText/BothLine/Chain*/Diag/Engine/QuoteOptions）已不再 Bind"
                + "（旧 cfg 里的键被 BepInEx 忽略，不报错）；★【2026-12-31 · CTP.20】`[T1Ask]*` **重新 Bind**（阶段二恢复，见下面那组）。"
                + "★【2026-12-14 · 4.0.0】4.0.0 上这一项由 `GatheredChoices.Add(fragment, **本串**, crossed)` 写入，"
                + "即它是引擎侧候选表里的 `Choice.MenuText`（不再走 3.x 的 DialogueInjector 建节点路线）。");

            
            
            
            
            
            
            T1Mode400 = cfg.Bind("T1", "Mode400", "engine",
                "T1 在 4.0.0 上的写入面：engine（默认，引擎侧候选表 `GatheredChoices.Add` —— 唯一不会 soft-lock 的路）"
                + " / ui（历史路线 C：只往 UI 那份 List<Choice> 追加）。"
                + "⚠⚠ ui 是**已知的 soft-lock**（点了没反应、也退不出去），只用于复现原 bug 做 A/B；"
                + "正常游戏不要用。写错的值 ⇒ 注入被拒绝（日志 `[OI][t1v4][menu] REFUSED`），不会静默降级成 engine。");

            
            
            
            
            
            
            
            
            
            T1AskEnabled = cfg.Bind("T1Ask", "Enabled", true,
                "★【2026-12-31 · CTP.20 · T1 阶段二】**「先听哪个」屏的追加预算提问**开关（默认 **true**）。"
                + "true ⇒ 在那一屏（原版两项：H-3 高速公路项目。/ L-1 高速铁路项目。）追加第三项「追加预算提问」"
                + "（文案见 [T1Ask] Option）；点它 ⇒ 西蒙答一句（[T1Ask] Simon）⇒ 直接到原版「我已经决定了。」。"
                + "★ 阶段二**不写任何变量**（只问一句，不改投资旗）。"
                + "false ⇒ 那一屏**不追加**（零副作用；阶段一那一屏不受影响）。"
                + "★ 另：`[T1] Enabled=false` 时阶段一与阶段二**都停**（安装器早退）。"
                + "★ 2.17.60–2.18.0-CTP.19 这段期间本组曾不再 Bind（阶段二在 4.0.0 上缺失）—— 现已按 4.0.0 形态恢复。");
            T1AskOption = cfg.Bind("T1Ask", "Option", "如果我们设法追加预算，能否同时启动两个项目？",
                "★【T1 阶段二】第三项的文案（= 菜单里那一行 + 玩家说出来的那句；默认值 = `T1Ask4.OptionTextZh`，"
                + "改它不用重编译）。点它不会立刻生效于已经开始的那一屏（下次进那一屏/重载后生效）。");
            T1AskSimon = cfg.Bind("T1Ask", "Simon", "\"事实上，当然可以，但那样一来所付出的预算很可能将同我们所需的成果不匹配。\"",
                "★【T1 阶段二】西蒙的回答（默认值 = `T1Ask4.SimonTextZh`；**角色台词带引号**，中文直引号/英文弯引号）。"
                + "置空 ⇒ 没有台词可播 ⇒ 那一屏**不追加**（宁可不加，也不留一个点了没反应的选项）。");
            T1AskSimonEcon = cfg.Bind("T1Ask", "SimonEcon", "\"这很有魄力。\"",
                "★【T1 阶段二】学过经济学（`BaseGame.Prologue_Studyplace_Lachaven_Economics` 为真）时，"
                + "**加在前面**的那一句（默认 = `T1Ask4.SimonEconTextZh`）。置空 ⇒ 只用 [T1Ask] Simon 原句。");
            T1AskSimonEconGap = cfg.Bind("T1Ask", "SimonEconGap", 1,
                "★【T1 阶段二】`[T1Ask] SimonEcon` 那一句后面垫几个空行再接原句（0..3，默认 **1**；超范围按 0/3 钳）。"
                + "合成形态 = `SimonEcon + \"\\n\" + 空行×gap + Simon`（与 3.x 逐字同规）。");

            LogArchiveDir = cfg.Bind("Diag", "LogArchiveDir", "",
                "★【2.10.59】退出时把 BepInEx 的 `LogOutput.log` 归档到这个目录 ✓（★ 留最近 12 份 ✓）——"
                + "★ 实测 BepInEx 每次启动【覆盖】日志 ✗ ⇒ ★ 不归档就丢 ✓；★ 置空 ⇒ 关掉归档 ✓。"
                + "★ 注 ✓：★ 归档写在**本仓目录**里 ✗（★ 不往游戏目录里写 ✓ 守住只读规矩 ✓）");
            CompanyFix = cfg.Bind("Company", "Enabled", CompanyPerProjectPolicy.DefaultEnabled,
                "★【2.10.60 / 2026-12-31 · bug⑤】**按项目回答公司旗** ⇒ 修「两个巨构各选一家却被显示成同一家 / L-1 弹 SSC 差分」✓。"
                + "★ 默认 **true**（2026-12-31 从 false 改成 true；缺省值本体 = CompanyPerProjectPolicy.DefaultEnabled，"
                + "老 cfg 里的 false 由 schema13 迁移顶回 true；详见 docs\\修-bug5-公司串台-开Company-20261231.md）。"
                + "★ 原理 ✓：★ 公司旗的写入走【对话系统内部 Lua VM】✗ ⇒ 抓不到写口 ✗ ⇒ "
                + "★ 改为在【条件求值读口】按项目自答 ✓：★ 命中「`Investment_Highway/Railway` × `Corporation_*`」"
                + "且【已记下该项目选的公司】⇒ ★ 由我们判真假 ✓；★ 其余情形一律放行真值 ✗（★ 不误伤 ✓）。"
                + "★ 归属来源 ✓：★ 0.35 秒心跳 ＋ 【当前对话节点在哪一簇】✓（★ 判不出簇 ⇒ 不记 ✗ ⇒ 不介入 ✓）。"
                + "★ ⚠ 4.0.0 已知缺口：这条读口挂在旧 `Lua.IsTrue` 上（4.0.0 只有 VeinsLuaHelper），"
                + "且安装受 [Company] Probe 门禁 ⇒ 本键只开「归属记录 + 菜单钩子」，**4.0.0 上还够不到自答**（见报告 §未定）。");
            CompanyProbe = cfg.Bind("Company", "Probe", false,
                "★【2.12.5】只读探针门禁（★ 默认 false ✓ · ★ **与 [T1] Enabled 完全无关** ✓）。"
                + "★ 背景 ✓：2.10.55 起这组读口探针（Lua.IsTrue / DialogueLua.GetVariable / GetQuestField / "
                + "OnConversationLine / UpdateResponses / QuestCondition.IsTrue / Lua.Run / SetVariable / "
                + "ConditionalInstructionHelper.Evaluate 等 11 处）**曾经挂在 [T1] Enabled 上** ✗ ⇒ "
                + "★ 历次 T1 A/B 实际翻转的是「T1 的 5 个补丁 ＋ 这 11 个探针」两层 ✗ ⇒ 全部归因失效 ✓。"
                + "★ 现在它只认本行 ✓：false ⇒ 一个读口补丁都不挂 ✓（零副作用 ✓）；"
                + "true ⇒ 只挂只读登记（★ 一律放行、绝不改返回值 ✗）。");
            MegaBonus = cfg.Bind("Mega", "Enabled", true,
                "★【2.14.0 合并】**第一巨构系统**总开关（★ 默认 **true** ✓）。"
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
            C2MultiSelect = cfg.Bind("C2", "MultiSelect", true,
                "投资类决策页可多选（C2，2.9.4）：把目标决策页的 Min/MaxChoiceCount 放宽 ⇒ 玩家能多选/全选。"
                + "**只改内存、不写任何文件**；false = 一个钩子都不挂（完全无副作用 ✓）");
            C2Prefixes = cfg.Bind("C2", "Prefixes",
                "Turn06_Decision_Megaproject|Turn04_Decision_RegionalInvestment|Turn06_Decision_RegionalInvestment|Turn04_Decision_GruniRuralDevelopment|Turn08_Decision_IndustrialExpansion",
                "目标决策的**身份前缀族**（`|` 分隔）—— 按前缀匹配 ⇒ 不写死条目名 ⇒ RoR 新增项（如 …Megaproject_Arvory）自动覆盖 ✓"
                + "｜★ 2.18.0-CTP.1（人类选 B）：自建「区域投资决定」挪到**第 6 回合**并改名 ⇒ 前缀加了 `Turn06_Decision_RegionalInvestment`；"
                + "**旧串 `Turn04_Decision_RegionalInvestment` 仍留着**（原版那条仍在用，且旧 cfg 也认）");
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
            C2Deselect = cfg.Bind("C2", "Deselect", true,
                "★【2.17.4】C2：**再点一次已选项 = 取消**（toggle off）。"
                + "取消时会把该选项的 Instruction **反向执行一次**（`-= 2` ⇒ `+= 2`、`= true` ⇒ `= false`），"
                + "并回读验证真的撤回去了 ⇒ 「预算扣了却不算你选了」这种错账不会出现。"
                + "★ 撤回不了的那种选项（Instruction 里有绝对赋值 `X = 5` / `*=` / 函数调用）⇒ **拒绝取消**"
                + "（日志 `[OI][c2][undo] ⚠ … 不可取消`），不会只摘勾不撤账。"
                + "配 false = 回到 2.17.3 的幂等语义（再点已选项 = 什么都不做 + 告警）。");

            
            
            
            
            
            
            BillsEnabled = cfg.Bind("Bills", "Enabled", true,
                "★【2026-12-15】运行期注入一条**新法案**（不改 bundle）。"
                + "开启后：往 BillData 表追加 1 条（NameInDatabase=Bill_OI_Placeholder，Id=0x010000FF0000B001）"
                + "+ 用 ArticyVars 声明 2 个自造布尔（BaseGame.Bill_OI_Placeholder_Signed / _Vetoed）"
                + "+ 挂 GameFlow.EvaluateCurrentStep 的 prefix/postfix，在目标回合/步把它塞进**当前 step**"
                + "（= 原版 _GameFlow 里 Fragments[] 那个开关的**运行期等价物**）。"
                + "★ 文案（Title/Description/HubTitle/HubDescription）与效果（SignVariables/VetoVariables）"
                + "目前都是**占位** —— 人类还没给正式内容。"
                + "★ 默认 **true**（★ 2.18.0-CTP.9 订正：此前这里写「默认 false」，与 `cfg.Bind` 实参不符；"
                + "当前实参就是 true，所以这条占位法案默认注入）。"
                + "false = 不注册载荷、不声明变量、不挂任何钩子（零字节）。");
            BillsTurnNo = cfg.Bind("Bills", "TurnNo", 1,
                "★【2026-12-15】法案出现在**哪一回合**（1 基；**0 = 任意回合**，缺省 0）。"
                + "与 GameFlow.CurrentTurnNo 逐字比较（IL 实证该值是 1 基：EndStep 里 set_CurrentStepNo(index+2)、"
                + "字段写回 index+1；ApplyStepEntityUpdates 对 TryParseStepName 的结果都先 sub 1 再当下标）。"
                + "★ 默认 0 = 你在哪个存档开这个开关，法案就在那一步出现（不限制 ⇒ 不会「开了看不到」）。");
            BillsStepNo = cfg.Bind("Bills", "StepNo", 0,
                "★【2026-12-15】法案出现在该回合的**哪一步**（1 基；**0 = 任意步**，缺省 0）。"
                + "与 GameFlow.CurrentStepNo 比较。想让它和原版某条法案同屏（例：Turn09 的 BanProstitution 在第 2 步）"
                + "就填 2。");

            
            
            
            TaxMoveEnabled = cfg.Bind("TaxMove", "Enabled", true,
                "★【2.17.62】「签了我们的总统令 ⇒ 原版那条税收法案不再弹」（人类 2026-12-25 裁定 · 默认 **true**）。"
                + "机制：挂 GameFlow.EvaluateCurrentStep 的 Prefix —— 三个旗 "
                + "(BaseGame.Bill_Turn08_TobaccoTax_Signed / Bill_Turn09_AlcoholTax_Signed / "
                + "Bill_Turn09_LuxuryTax_Signed) 哪个为真，就把对应那条原版法案标成 "
                + "StoryFragmentProperties.IsDone = true（走原版自己的 GameFlow.SetStoryFragmentAsDone）"
                + "并从 currentStep.Fragments 摘名（第二保险）。"
                + "⇒ Turn 8 Step 15 不会再出现《减少吸烟法》按钮，Turn 9 Step 6 不会再出现"
                + "《酒精税法》《公平奢侈品税法》。"
                + "★ 三态：旗读不到 ⇒ 不抑制（fail-open，按钮还在，日志有判据行）。"
                + "★ 只读那三个 `_Signed` 旗；**不碰** Faction_USP_Obstructionist（29 处在用它）"
                + "也**不静默改** Enable_TobaccoTaxBill。"
                + "置 false = 一个钩子都不挂（零字节），行为退回 2.17.61。");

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

                        Mega2SyncBuilt = cfg.Bind("Mega2", "SyncBuilt", true,
                "★【CTP.35】第二巨构「同步完工」（缺省 **true**）：同批（Turn06 多选）里已有**一个**建筑建成"
                + "（通常是游戏自己走的那条流程，例：本菲机场）⇒ 其余仍挂着施工效果的立刻收尾成已建成，"
                + "与它同一时刻完工。这样下一次经济结算（地区三档）能同时看见全部，不会因「晚一回合」漏掉。"
                + "★ 只在同批已有建成者时才动手（单建筑存档/新开局零影响）；幂等。false = 退回旧行为（各按 4 回合排程）。");

            ExtraTurnEnabled = cfg.Bind("ExtraTurn", "Enabled", true,
                "★【CTP.37】延长一个回合（方案 A：运行期 in-memory 拆回合）。原版 T11 有两步："
                + "step1 = 7 个 Turn_Endings_*（结局对话）· step2 = ElectionSpeech（选举演说）。"
                + "本开关把 **step2 那一整步克隆到新的下一回合（T12）**，原 T11 只保留 step1 ⇒ Turns.Count 11→12，"
                + "结局对话仍在 T11、选举演说到 T12。每次读档/进场景后重拆（LoadRuntimeData Postfix + "
                + "InitializeTurnData Prefix）；幂等（演说 turn == 结局 turn+1 即已拆）。false = 不拆（零副作用）。");

            EndingTitleEnabled = cfg.Bind("EndingTitle", "Enabled", true,
                "★【2.18.1-CTP.1】结局称号（Ending Title）。结局屏那句 History will remember you as ... <TITLE> "
                + "原版只按政治罗盘坐标给 16 种称号；本开关在**命中我们的经济记录规则**时把它换成我们的文本"
                + "（写 BaseGame.Summary_Title + 覆写 compassSubtitle 的 TMP 文本）。"
                + "规则 first-match，按序 P0..P6（P0 全条件 / P1 经济奇迹局势 / P2 六大巨构全建成 / "
                + "P3 经济指标 ≥2 / P4 14 条贸易协议 ≥10 真 / P5 预算 ≤−10 / P6 预算 ≥0 且指标 ≥1）；"
                + "都不中或变量读不到 ⇒ 一个字节都不动（原版 16 条照旧）。挂点 = CompassPanel.SetupCompass Postfix。"
                + "false = 不挂钩子（零副作用）。");

            CorruptionEnabled = cfg.Bind("Corruption", "Enabled", true,
                "★【2.18.1-CTP.1】腐败与反腐败 ·「三轨六档」（第 A+B 层）。三轨 = 行政系统腐败 / 政治献金问题 / "
                + "反腐败能力，各 6 档（档 1 = 最糟 … 档 6 = 最好）。**双层数值**："
                + "Raw = Clamp01..06(开局基准 + Σ 当前生效推手)（基准 Admin=3 明推暗就 · Donation=2 政以贿成 · "
                + "Capacity=1 千疮百孔；每回合/读档从原版 BaseGame.* 布尔**重算**，不累加、不用时钟）；"
                + "Effective = ApplyLocks(Raw, hasSSP=Policy_Order_SecretStatePolice, "
                + "hasACP=Policy_Order_AntiCorruptionPolice, isEmergency=Policy_Law_EmergencyDecree)。"
                + "**锁表**：SSP（或紧急状态、无 ACP）⇒ 三轨锁 3/4/4（明推暗就·假公济私·差强人意）；"
                + "ACP ⇒ 解除限制（六档全可走）；紧急+ACP ⇒ 三轨 min(Raw,5)（最高档 6 锁死）；"
                + "无任何旗 ⇒ Capacity 也封顶 5。Effective 写进 BaseGame.OI_Corrupt_{Admin,Donation,Capacity}（Integer），"
                + "并把 **18 个档位布尔** BaseGame.OI_Corrupt_*_{1..6} 按 Effective 置真（每轨恰好一个为真）⇒ "
                + "驱动 18 条局势词条（SituationInject Defs 索引 43..60）。"
                + "false = 什么都不写（不声明、不算、不写变量、不打日志）。");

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
            
            
            
            
            
            LuaEval = cfg.Bind("Probe", "LuaEval", false,
                "★【2026-12-11】**诊断探针**（默认关）：每次**开自建法令面板**时打 A–G 七组 —— "
                + "A 引擎存在性(VeinsLuaHelper / VeinsRuntimeManager.Lua) · "
                + "B IsTrue(\"1 == 1\") 期望 true（引擎坏则不是 true）· "
                + "C IsTrue(\"1 == 2\") 期望 false（仪器自证）· "
                + "D GetVariable(\"BaseGame.Policy_Welfare_HealthPrivatization\")（原版 2 条法令逐字引用它）· "
                + "E GetVariable(\"BaseGame.OI_AgriModeSeeded\")（我方变量）· "
                + "F 首条法令全字段（含 IsEnabled 的 raw 运行时类型 + IsEnabledInFlow + hiddenTurn/Step）· "
                + "G 原版 19 条 + 我方各一行（expr 原文 / IsEnabled 三态 / rawType / flow / turn / step）。"
                + "**只读**：不写字段、不调 SetVariable、不起线程或计时器；限流=状态指纹去重 + 硬上限 12 次。 "
                + "静态预期（4.0.0 机器码还原）：我方空串+(-1,-1) ⇒ true ×32；原版 15 条空串 ⇒ true。 "
                + "读到原版 true=0 ⇒ 病在读数，不在游戏。判读见 archive\\_probe\\diag-isEnabled\\report.md");
            
            
            
            
            PagedDecisionInjectEnabled = cfg.Bind("PagedDecision", "Inject", true,
                "启用分页决策注入：向 PagedDecisionPanelsDataJson 与 "
                + "CarouselChoicePageDataJson 各追加 1 条自建条目（追加式、不修改任何原条目）。"
                + "（2026-12-10 起默认 true）关掉后已注入的条目在重启后不再出现。");
            
            
            
            PagedDecisionOpenProbe = cfg.Bind("PagedDecision", "OpenProbeOnLoad", true,
                "注入成功后自动打开自建分页决策面板一次（每次启动都弹）。"
                + "（2026-12-10 起默认 true）false = 只注入不弹；不改任何原版数据。");
            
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
            
            
            LawRegionBonus = cfg.Bind("Economy.Regions", "LawRegionBonus", true,
                "【2.18.0】《旅游及文化保护法》签署生效后，给**我方三个自建地区**（纳尔吉斯 / 盖尔斯兰 / 大霍尔索德）"
                + "经济各 +1（原版这条法案只给了原版地区格鲁尼 +1）。"
                + "判据 = 政策生效态 BaseGame.Policy_Economy_TourismAct（不是签署标志）；"
                + "每档**只发一次**（持久化标记 BaseGame.OI_TourismLawRegionBonus，读档不会重复发）；"
                + "读不到判据/标记时**一律不发**（宁可不发，不可重复发）。"
                + "默认 true = 关掉它就没有这条奖励。同时要求 [NewRegions] Enabled=true。");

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
            PerTurnExtraConditions = cfg.Bind("Economy.PerTurn", "ExtraConditions", EconRules.DefaultExtraConditions,
                "额外「每回合条件词条」：格式 变量名|显示名|增量 或 变量名|显示名|增量|组名（第 4 段为组名，可省略），"
                + "多条用 ; 分隔。填在这里即可新增同类机制，**无需改代码**"
                + "（例：BaseGame.Situation_Order_Corruption|腐败|-1 或 "
                + "BaseGame.Situation_X|某福利|-1|额外福利支出）。"
                + "★【2.17.0】默认值 = 经济规则扩展的八条（五条税 + 三条福利政策，"
                + "★【2026-12-15】再加 **腐败 −1** 一条，共 9 条，"
                + "见 EconRules.DefaultExtraConditions）。它们各自的**起算闩**在代码里按变量名挂钩"
                + "（次回合起算，签署当回合不给）；cfg 仍是「显示名 / 增量 / 组名」的唯一真源，"
                + "改增量或改组名都安全，删行则那一条不再每回合结算。");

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

            
            
            
            
            QuotesWealthEnabled = cfg.Bind("Economy.Quotes", "WealthEnabled", true,
                "★【2.18.0-CTP.2】个人财富引文块（4×4 财富引文 + 4 个轻量动效）。默认 **true**（跟主开关一起开）；"
                + "false = 只关财富引文，预算引文照旧。⚠ 旧版本里 `[Economy.Quotes] Enabled` **不**管财富引文 —— "
                + "现在改成 `Enabled && WealthEnabled` 同时生效。");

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
                + "★ 当前默认 **true**（2.14.0 起由 false 改为 true）：数值变量与 10 条词条已就位。"
                + "（历史：2.13.15 刚上线时默认 false —— 当时尚无驱动源，开着会看到三条永不变的低档词条。）");

            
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
                + "★ 当前默认 **true**；同时要求 [NewRegions] Enabled=true。"
                + "★【2.14.0 合并】本行是**本档独有的开关**：合并后它只管「沿线档」，"
                + "不再牵连全国 ED / 格鲁尼·贝吉亚 / 绿交通（那三档归 [Mega] Enabled）。"
                + "反过来，[Mega] Enabled=true 时本档**也参与**（开总开关就整套）。"
                + "两行都关 ⇒ 整个第一巨构系统不动，只打一行 [OI][mega][gate]。");

            
            RegionEDEnabled = cfg.Bind("RegionED", "Enabled", false,
                "【2.18.0-CTP.8】伦姆兰 / 多姆「地区经济发展（ED）」总开关。**默认 false** = 完全不写："
                + "不注入 6 条经济状态 / 7 条条件指令 / 1 条 T11 重建决策 / 2 条政策 / 2 条日志（**不碰百科**）。"
                + "★ 条数按 cut 第二版的定稿：CI 是 7 条（不是 9 条）、百科门控 0 条（原写 9/7 是旧稿）。"
                + "★ 这是**联动功能**：还要**同时装了 AGARD 模组**才解锁（AGARD 提供伦姆兰/多姆的城市与百科设定；"
                + "ED 机制由 Oikonomia 提供）。只装 Oikonomia ⇒ 整套不出现（`[OI][regionED][gate]` 会写清原因）。");

            RegionEDForce = cfg.Bind("RegionED", "Force", "auto",
                "【2.18.0-CTP.8】联动闸门人工覆盖：auto（默认，按文件面 AgardMod.dll + 数据面兜底判）"
                + " / on（强制当 AGARD 在场 —— 本机没装 AGARD 时验证 ED 本体用）"
                + " / off（强制不在场 —— A/B 对照用）。认不出的取值一律按 auto。");

            RegionEDYield = cfg.Bind("RegionED", "YieldIfAgardEDPresent", true,
                "【2.18.0-CTP.8】让位闸门（默认 true）：玩家装的是**还没 cut 的旧版 AGARD** 时，"
                + "若我们正要注的那张表原文里已有 AGARD 的 ED 条目 ⇒ 本轮**让位**（不注），"
                + "避免同名实体两份（6 状态 / 2 政策 / 2 日志）。现版 AGARD 实测**仍带 ED** ⇒ 这是稳态必需。"
                + "要强制接管就设 false。");

            RegionEDJournal = cfg.Bind("RegionED", "Journal", true,
                "【2.18.0-CTP.8】2 条日志（`JournalEntryData`：「我批准了对伦姆兰/多姆地区的重建投资。」）要不要注。"
                + "默认 true（仅在 [RegionED] Enabled=true ∧ 联动闸门成立时生效）。"
                + "★ 这张表 OI **从没注过** —— 真机判据看 [OI][veins] 的『装载器索取过的表』里有没有 JournalEntryData。");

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

        












        private static void ApplySchema13(ConfigFile cfg, string path)
        {
            try
            {
                var lines = System.IO.File.ReadAllLines(path);
                string curSec = null; bool changed = false;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.StartsWith("[") && t.EndsWith("]")) { curSec = t.Substring(1, t.Length - 2); continue; }
                    if (curSec != "Company") continue;
                    var m = System.Text.RegularExpressions.Regex.Match(lines[i],
                        @"^(\s*Enabled\s*=\s*)(false)(\s*)$");
                    if (!m.Success) continue;
                    lines[i] = m.Groups[1].Value + "true" + m.Groups[3].Value;
                    changed = true; break;
                }
                if (!changed) { _log?.LogInfo("[OI][cfg] schema13：[Company] Enabled 已是 true（或没有这一项）⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema13：[Company] Enabled false ⇒ true（按项目回答公司旗；"
                    + "代码默认已是 true，但老 cfg 里的 false 不会被 BepInEx 覆盖）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema13 失败：" + e.Message); }
        }

        



















        private static void ApplySchema12(ConfigFile cfg, string path)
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
                        @"^(\s*Enabled\s*=\s*)(false)(\s*)$");
                    if (!m.Success) continue;
                    lines[i] = m.Groups[1].Value + "true" + m.Groups[3].Value;
                    changed = true; break;
                }
                if (!changed) { _log?.LogInfo("[OI][cfg] schema12：[T1] Enabled 已是 true（或没有这一项）⇒ 无需改动"); return; }
                System.IO.File.WriteAllLines(path, lines);
                try { cfg.Reload(); } catch { }
                _log?.LogInfo("[OI][cfg] ★ schema12：把 [T1] Enabled 改回 true"
                    + "（CTP.7 起代码默认已是 true，但老 cfg 里的 false 不会被 BepInEx 覆盖 ⇒ 4.0.0 的 T1 双选一直没启用）");
            }
            catch (Exception e) { _log?.LogWarning("[OI][cfg] schema12 失败：" + e.Message); }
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
            const int SCHEMA = 13;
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

                
                
                
                
                
                if (have < 1 && before == 0 && WealthOpeningBudget != null)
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
                
                
                if (have < 12) ApplySchema12(cfg, path);
                
                
                if (have < 13) ApplySchema13(cfg, path);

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
        
        public static bool WealthEnabledFlag { get { return On(QuotesWealthEnabled); } }
        
        public static bool WealthQuotesEnabledOn { get { return QuotesEnabledOn && On(QuotesWealthEnabled); } }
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

        



        public static bool RegionEDOn
        {
            get { try { return RegionEDEnabled != null && RegionEDEnabled.Value; } catch { return false; } }
        }

        
        public static string RegionEDForceValue
        {
            get { try { return RegionEDForce == null ? "auto" : (RegionEDForce.Value ?? "auto"); } catch { return "auto"; } }
        }

        
        public static bool RegionEDJournalOn
        {
            get { try { return RegionEDJournal == null || RegionEDJournal.Value; } catch { return true; } }
        }

        
        public static bool RegionEDYieldOn
        {
            get { try { return RegionEDYield == null || RegionEDYield.Value; } catch { return true; } }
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
                        + " 选项=[" + Raw(T1OptionText) + "]"
                    + " | T3=" + (T3Enabled != null && T3Enabled.Value));
            }
            catch (Exception e)
            {
                
                
                try { _log?.LogWarning("[OI] 配置自述（经济）打不出来（已忽略）：" + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }
    }
}