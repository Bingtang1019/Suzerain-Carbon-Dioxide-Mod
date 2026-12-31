using System;
using System.IO;
using System.Threading;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace Oikonomia
{
    



    internal static class OIConfig
    {
        private static ConfigFile _cfg;
        private static ManualLogSource _log;
        private static Timer _watch;
        private static DateTime _lastWriteUtc;

        
        public static ConfigEntry<bool> Enabled;

        
        public static ConfigEntry<int> MaxDecrees;

        
        public static ConfigEntry<string> AffectedPanels;

        
        public static ConfigEntry<bool> HidePageCounter;

        
        public static ConfigEntry<bool> HideSubtitle;

        
        public static ConfigEntry<bool> VerboseLog;

        



        public static ConfigEntry<string> Language;

        
        public static ConfigEntry<bool> OurDebugOpen;

        











        public static ConfigEntry<bool> FastForwardDelayedEffects;
        private static bool _ourDebugOpenPrev;

        
        public static ConfigEntry<bool> DynamicLimit;
        public static ConfigEntry<int> LimitBase;
        public static ConfigEntry<int> MinistryBonus;
        public static ConfigEntry<int> MinistryFullSetBonus;
        public static ConfigEntry<int> EconomyBonus;
        public static ConfigEntry<int> EconomyBonusTurn;
        public static ConfigEntry<int> ConstitutionBonus;
        public static ConfigEntry<int> ConstitutionVoteThreshold;
        public static ConfigEntry<int> EmergencyBonus;
        public static ConfigEntry<int> CrisisPenalty;
        public static ConfigEntry<int> CorruptionPenalty;
        public static ConfigEntry<int> UnrestPenalty;
        public static ConfigEntry<int> RevoltPenalty;
        public static ConfigEntry<int> LimitFloor;
        
        public static ConfigEntry<string> VarMinistryBudget, VarEconomyGood, VarConstitutionVote,
            VarConstitutionPassed, VarEmergency, VarCrisis, VarCorruption, VarProtests, VarRevolt;

        
        
        
        
        
        
        
        public static ConfigEntry<bool> OwnDynamicLimit;     
        public static ConfigEntry<int> OwnStaticMax;         
        public static ConfigEntry<int> OwnLimitBase;         
        public static ConfigEntry<int> OwnLimitFloor;        
        public static ConfigEntry<int> OwnEconomyDangerDelta;   
        public static ConfigEntry<int> OwnEconomyUnstableDelta; 
        public static ConfigEntry<int> OwnEconomyStableDelta;   
        public static ConfigEntry<int> OwnEconomyGrowingDelta;  
        public static ConfigEntry<int> OwnEconomyBonusTurn;     
        public static ConfigEntry<bool> OwnPerTurn;             
        public static ConfigEntry<string> OwnVarEconomyDanger, OwnVarEconomyUnstable,
            OwnVarEconomyStable, OwnVarEconomyGrowing;

        
        
        public static ConfigEntry<bool> VoteAttModIdeo, VoteAttModEcon, VoteAttModUnrest,
            VoteAttModRoute, VoteAttModClause, VoteAttModInertia, VoteAttModSlopeClamp;

        public static void Init(ConfigFile cfg, ManualLogSource log)
        {
            _cfg = cfg;
            _log = log;

            Enabled = cfg.Bind("General", "Enabled", true,
                "总开关。关闭后行为完全等同原版（同时恢复被隐藏的 UI 元素）。");
            MaxDecrees = cfg.Bind("General", "MaxDecrees", 500,
                "总统令上限。0 = 不修改（原版 3）；默认 500。注意：数值越大，签署时原生循环开销越高"
                + "（实测 Max=20 约 0.2 秒、10000 约 1.6 秒、21 亿约 6 秒），500 几乎无感。");
            AffectedPanels = cfg.Bind("General", "AffectedPanels", "*",
                "生效面板（名称子串，逗号分隔）。默认 * = 全部一次性面板（总统令 + 法案）。");
            HidePageCounter = cfg.Bind("UI", "HidePageCounter", true,
                "隐藏底部的页码点位（原生会按上限创建点位）。");
            HideSubtitle = cfg.Bind("UI", "HideSubtitle", true,
                "隐藏面板副标题（原版文案写死'最多 3 个'，与本模组行为不符）。");
            VerboseLog = cfg.Bind("General", "VerboseLog", false, "输出详细日志（排查用）。");

            
            
            
            Language = cfg.Bind("General", "Language", "zh",
                "界面语言：zh | en（默认 zh）。英文请用「英文默认包」，或把这里改成 en。"
                + "auto 已移除：不再跟随游戏语言；任何无法识别的值（含旧值 auto）一律按默认 zh 处理。"
                + "改动会热重载（约 1 秒内生效并打一行 [OI][i18n] 日志），不需要重启游戏。");

            
            
            FastForwardDelayedEffects = cfg.Bind("Debug", "FastForwardDelayedEffects", false,
                "【调试】签署 2.13.13 两条新法令 / 2.13.14「定向投资税收抵免」时，立刻应用全部延迟效果"
                + "（T+1/T+2/T+3 的地区/全国 ed 与全部局势词条），"
                + "并把对应的 _Step 闩一并置真（之后正常回合路径因为闩已真而不会重复给）；"
                + "同时把每回合收支的起算闩置真（−2 / +1 与 −n 从下一个回合边界起入账）。"
                + "★ 只更改调试节奏：开成 true 会让玩家白拿全部延迟收益，且**没有任何表现异常**，"
                + "所以启动时会打一条 Warning 提醒。正式游玩请保持 false。");

            OurDebugOpen = cfg.Bind("OurDecrees", "DebugOpen", false,
                "【调试】置 true 并保存 = 立刻打开自建总统令面板（只触发一次；改回 false 再置 true 可再触发）。"
                + "改动会热重载，不需要重启游戏。");

            DynamicLimit = cfg.Bind("Decrees", "DynamicLimit", true,
                "动态上限（行政能力）：按「基数 + 部门预算 + 经济/宪法/紧急 − 危机/腐败/抗议/起义」计算，下限 2、上限不限。"
                + "关闭则使用 General.MaxDecrees 的固定值。");
            LimitBase = cfg.Bind("Decrees", "Base", 4, "可签署数量基数（原版 3；本模组默认 4）。");
            MinistryBonus = cfg.Bind("Decrees", "MinistryBonus", 1, "每增加一个部门的预算：+N。");
            MinistryFullSetBonus = cfg.Bind("Decrees", "MinistryFullSetBonus", 2, "四个部门预算**全部**增加时，在上述基础上额外 +N（规则：四部门全加 = +4 再额外 +2）。");
            EconomyBonus = cfg.Bind("Decrees", "EconomyBonus", 1, "经济状态为「增长」时：+N。");
            EconomyBonusTurn = cfg.Bind("Decrees", "EconomyBonusTurn", 8, "经济加成生效的最小回合（T8）；0 = 不限制。");
            ConstitutionBonus = cfg.Bind("Decrees", "ConstitutionBonus", 1, "宪法改革以达标票数通过议会：+N。");
            ConstitutionVoteThreshold = cfg.Bind("Decrees", "ConstitutionVoteThreshold", 225, "宪法通过所需票数门槛（默认 225）。");
            EmergencyBonus = cfg.Bind("Decrees", "EmergencyBonus", 2, "开启紧急状态：+N。");
            CrisisPenalty = cfg.Bind("Decrees", "CrisisPenalty", -2, "触发任一危机：N（负数为扣减）。");
            CorruptionPenalty = cfg.Bind("Decrees", "CorruptionPenalty", -1, "存在「腐败」词条时：N（负数为扣减）。");
            UnrestPenalty = cfg.Bind("Decrees", "UnrestPenalty", -1, "仍有「全国范围的和平抗议」：N。");
            RevoltPenalty = cfg.Bind("Decrees", "RevoltPenalty", -2, "仍有「全国起义（武斗）」：N。");
            LimitFloor = cfg.Bind("Decrees", "Floor", 2, "可签署数量下限（避免被扣到 0）。");

            VarMinistryBudget = cfg.Bind("Decrees.Vars", "MinistryBudget",
                "BaseGame.Turn03_EnT_Military_Budget_Increase|BaseGame.Turn03_EnT_LawEnforcement_Budget_Increase|"
                + "BaseGame.Turn03_EnT_Healthcare_Budget_Increase|BaseGame.Turn03_EnT_Education_Budget_Increase",
                "四个部门的「预算增加」标志（任一为 true 记 1 个部门）。");
            VarEconomyGood = cfg.Bind("Decrees.Vars", "EconomyGood",
                "BaseGame.Economy_Indicator == 1|BaseGame.Economy_Indicator == 2",
                "经济状态为「增长」的判定条件（Articy 表达式，任一成立即算）。");
            VarConstitutionVote = cfg.Bind("Decrees.Vars", "ConstitutionVote", "BaseGame.Reform_Assembly_Vote",
                "宪法改革议会票数变量（数值型，与 ConstitudeVoteThreshold 比较）。");
            VarConstitutionPassed = cfg.Bind("Decrees.Vars", "ConstitutionPassed", "BaseGame.Reform_Reform_AssemblyVote_Success",
                "宪法改革是否通过（true/false 变量；留空则只看票数）。");
            VarEmergency = cfg.Bind("Decrees.Vars", "Emergency", "BaseGame.Policy_Law_EmergencyDecree",
                "紧急状态是否生效（可用 | 列多个，任一为 true 即算）。");
            VarCrisis = cfg.Bind("Decrees.Vars", "Crisis",
                "BaseGame.Situation_Economy_GlobalTradeWar|BaseGame.Situation_Economy_MarketsCrash|"
                + "BaseGame.Situation_Economy_DebtCrisis|BaseGame.Faction_USP_Obstructionist",
                "危机词条（任一为 true 即 −2）。前三项为已确认的本体词条；"
                + "「党内沟通断绝」本体无同名变量，暂用 Faction_USP_Obstructionist（党内阻挠）代理，若不准请改此项。");
            VarCorruption = cfg.Bind("Decrees.Vars", "Corruption", "BaseGame.Situation_Order_Corruption",
                "「腐败」词条判定变量（2.5.0 新增；已核实真实存档中存在且可为 true）。");
            VarProtests = cfg.Bind("Decrees.Vars", "Protests", "BaseGame.Situation_Order_Nationwide_Protests", "和平抗议词条。");
            VarRevolt = cfg.Bind("Decrees.Vars", "Revolt", "BaseGame.Situation_Order_Nationwide_Revolt", "武斗/起义词条。");

            
            
            
            
            
            
            OwnDynamicLimit = cfg.Bind("DecreesOwn", "DynamicLimit", true,
                "自建总统令名额动态计算（按人类 2026-12-25 规则：下限 1 · 基础 2 · 经济三档）。"
                + "关闭则用 DecreesOwn.StaticMax。**只影响自建面板 Panel_OikonomiaDecrees，原版面板不受影响。**");
            OwnStaticMax = cfg.Bind("DecreesOwn", "StaticMax", 2,
                "DecreesOwn.DynamicLimit=false 时自建法令的固定上限（缺省 2 = 人类的基础值）。");
            OwnLimitBase = cfg.Bind("DecreesOwn", "Base", 2, "自建法令名额基础值（人类 2026-12-25：**2**）。");
            OwnLimitFloor = cfg.Bind("DecreesOwn", "Floor", 1, "自建法令名额下限（人类 2026-12-25：**1**）。");
            OwnEconomyDangerDelta = cfg.Bind("DecreesOwn", "EconomyDangerDelta", -1,
                "经济为「危险」时：N（人类：−1；判定 BaseGame.Economy_Indicator <= -2）。");
            OwnEconomyUnstableDelta = cfg.Bind("DecreesOwn", "EconomyUnstableDelta", 0,
                "经济为「不稳定」时：N（★人类未提这一档，缺省 0 = 不扣不加；要改在此）。");
            OwnEconomyStableDelta = cfg.Bind("DecreesOwn", "EconomyStableDelta", 1,
                "经济为「稳定」时：N（人类：+1；判定 == 0）。");
            OwnEconomyGrowingDelta = cfg.Bind("DecreesOwn", "EconomyGrowingDelta", 2,
                "经济为「增长」时：N（人类：+2；判定 >= 1，含「极快增长」）。");
            OwnEconomyBonusTurn = cfg.Bind("DecreesOwn", "EconomyBonusTurn", 0,
                "自建名额的经济档生效的最小回合；0 = 不限制（缺省 0 —— 人类三档规则没有 T8 门槛；"
                + "若要沿用原版那条的 T8 门槛，写 8）。");
            OwnPerTurn = cfg.Bind("DecreesOwn", "PerTurn", true,
                "★自建名额 = **每回合**可签署值（人类 2026-12-25）。开 ⇒ 本回合签满后再开面板仍被挡住，"
                + "回合推进后才恢复；关 ⇒ 退回原版「每次打开面板重置」的语义。");
            OwnVarEconomyDanger = cfg.Bind("DecreesOwn.Vars", "EconomyDanger",
                "BaseGame.Economy_Indicator <= -2", "经济「危险」档判定条件。");
            OwnVarEconomyUnstable = cfg.Bind("DecreesOwn.Vars", "EconomyUnstable",
                "BaseGame.Economy_Indicator == -1", "经济「不稳定」档判定条件。");
            OwnVarEconomyStable = cfg.Bind("DecreesOwn.Vars", "EconomyStable",
                "BaseGame.Economy_Indicator == 0", "经济「稳定」档判定条件。");
            OwnVarEconomyGrowing = cfg.Bind("DecreesOwn.Vars", "EconomyGrowing",
                "BaseGame.Economy_Indicator >= 1", "经济「增长」档判定条件（含「极快增长」）。");

            
            VoteAttModIdeo = cfg.Bind("Vote.AttitudeMod", "Ideo", true,
                "四维意识形态点积（Malenyevist / Capitalist / Sollist / Democratic）——★ 这一层的阈值/矩阵是我方草案。");
            VoteAttModEcon = cfg.Bind("Vote.AttitudeMod", "Econ", true,
                "经济档（Economy_Indicator）。");
            VoteAttModUnrest = cfg.Bind("Vote.AttitudeMod", "Unrest", true,
                "动乱（Country_Unrest ≥ 3 且回合 ≥ 2）。⚠ 该变量声明初值 = 3（值域上界）⇒ 若新战役开局就是 3，"
                + "这一项会在第 2 回合起生效；怀疑「开局就掉票」时 **先关这一项** 再看。");
            VoteAttModRoute = cfg.Bind("Vote.AttitudeMod", "Route", true,
                "**路线轴 / 阶段轴 / 紧急总闸**（人类与 Gemini 2026-12-26 商定表 §1）："
                + "Reform_Reformist_Path / _Dictator_Path / _Autocrat_Path · ReformProposal_Open · "
                + "Policy_Law_EmergencyDecree · Reform_Autocrat_CourtVote_Success。");
            VoteAttModClause = cfg.Bind("Vote.AttitudeMod", "Clause", true,
                "**条款 / 集权信号 / 紧急措施 / 联动旗 / 续期**（商定表 §2·§3）："
                + "双层镜像（草案期 Reform_*×0.5 / 镜像后 Policy_*×1.0）· Policy_Order_* 三条措施 · "
                + "OldGuard_Content / Autocrat_SetUpMeeting · Turn05/Turn08 延长紧急状态。");
            VoteAttModInertia = cfg.Bind("Vote.AttitudeMod", "Inertia", true,
                "剧情跃迁防抖（一阶惯性：风格层每回合向目标靠拢 1，跃迁当天 2）。");
            VoteAttModSlopeClamp = cfg.Bind("Vote.AttitudeMod", "SlopeClamp", true,
                "斜率钳位（实时累计层单回合变动 ≤ ±2）。");

            
            
            
            
            
            
            
            StartWatch();
        }

        
        public static bool IsPanelAffected(string panelName)
        {
            var filter = AffectedPanels == null ? "*" : (AffectedPanels.Value ?? "*");
            filter = filter.Trim();
            if (filter.Length == 0 || filter == "*") return true;
            if (string.IsNullOrEmpty(panelName)) return false;
            foreach (var part in filter.Split(','))
            {
                var token = part.Trim();
                if (token.Length == 0) continue;
                if (panelName.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        
        public static bool ShouldApply
        {
            get { return EffectiveEnabled && EffectiveMax > 0; }
        }

        

        public static bool EffectiveEnabled
        {
            get
            {
                try
                {
                    if (Bridge.HasOverride && Bridge.OvEnabled.HasValue) return Bridge.OvEnabled.Value;
                    return Enabled != null && Enabled.Value;
                }
                catch { return false; }
            }
        }

        public static int EffectiveMax
        {
            get
            {
                try
                {
                    if (Bridge.HasOverride && Bridge.OvMaxDecrees.HasValue) return Bridge.OvMaxDecrees.Value;
                    return MaxDecrees == null ? 0 : MaxDecrees.Value;
                }
                catch { return 0; }
            }
        }

        public static bool EffectiveHideCounter
        {
            get
            {
                try
                {
                    if (Bridge.HasOverride && Bridge.OvHideCounter.HasValue) return Bridge.OvHideCounter.Value;
                    return HidePageCounter != null && HidePageCounter.Value;
                }
                catch { return false; }
            }
        }

        public static bool EffectiveHideSubtitle
        {
            get
            {
                try
                {
                    if (Bridge.HasOverride && Bridge.OvHideSubtitle.HasValue) return Bridge.OvHideSubtitle.Value;
                    return HideSubtitle != null && HideSubtitle.Value;
                }
                catch { return false; }
            }
        }

        
        public static bool EffectiveDynamicLimit
        {
            get
            {
                try
                {
                    if (Bridge.HasOverride && Bridge.OvDynamicLimit.HasValue) return Bridge.OvDynamicLimit.Value;
                    return DynamicLimit != null && DynamicLimit.Value;
                }
                catch { return false; }
            }
        }

        public static int TargetValue
        {
            get
            {
                try
                {
                    
                    
                    
                    
                    if (EffectiveDynamicLimit && DecreeLimit.Cached > 0) return DecreeLimit.Cached;
                }
                catch { }
                return EffectiveMax;
            }
        }

        


        public static bool EffectiveOwnDynamicLimit
        {
            get
            {
                try { return OwnDynamicLimit != null && OwnDynamicLimit.Value; }
                catch { return false; }
            }
        }

        

        public static int OwnTargetValue
        {
            get
            {
                try
                {
                    if (EffectiveOwnDynamicLimit && DecreeLimit.OwnCached > 0) return DecreeLimit.OwnCached;
                }
                catch { }
                try { return OwnStaticMax == null ? 2 : OwnStaticMax.Value; }
                catch { return 2; }
            }
        }

        private static void StartWatch()
        {
            try
            {
                var path = _cfg != null ? _cfg.ConfigFilePath : null;
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
                _lastWriteUtc = File.GetLastWriteTimeUtc(path);
                
                
                
                
                
                
                
                
                
                
                
                try { _ourDebugOpenPrev = OurDebugOpen != null && OurDebugOpen.Value; }
                catch { _ourDebugOpenPrev = false; }
                _watch = new Timer(_ => Poll(path), null, 1000, 1000);
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI] 配置热重载监听启动失败：" + e.Message); } catch { }
            }
        }

        private static void Poll(string path)
        {
            try
            {
                if (!File.Exists(path)) return;
                var t = File.GetLastWriteTimeUtc(path);
                if (t == _lastWriteUtc) return;
                _lastWriteUtc = t;
                _cfg.Reload();
                LogValues("配置已热重载");
                
                
                
                try { RefreshLanguage(); } catch { }

                
                
                bool open = OurDebugOpen != null && OurDebugOpen.Value;
                if (open && !_ourDebugOpenPrev)
                {
                    OurDecreePanel.RequestOpen = true;
                    if (_log != null) _log.LogInfo("[OI][ourdecree] cfg 请求打开自建面板（主线程将在一帧内处理）");
                }
                _ourDebugOpenPrev = open;
            }
            catch { }
        }

        





        public static void LogDebugFacts(string tag)
        {
            try
            {
                bool ff = FastForwardDelayedEffects != null && FastForwardDelayedEffects.Value;
                if (ff)
                {
                    _log.LogWarning("[OI][cfg][warn] 调试开关 FastForwardDelayedEffects=true —— 正式游玩请关闭"
                        + "（签署即应用全部延迟效果：玩家会白拿 T+1/T+2/T+3 的全部 ed 收益，且无任何异常表现）");
                }
                else
                {
                    _log.LogInfo(tag + " 调试开关 FastForwardDelayedEffects=false（正常：延迟效果按回合推进）");
                }
            }
            catch { }
        }

        
        
        
        
        
        
        
        
        
        

        
        private static string RawLanguage()
        {
            try { return Language == null ? null : Language.Value; }
            catch { return null; }
        }

        





        public static void RefreshLanguage()
        {
            try
            {
                L10n.Resolve(RawLanguage(), line =>
                {
                    try { if (_log != null) _log.LogInfo(line); } catch { }
                });
            }
            catch (Exception e)
            {
                try { if (_log != null) _log.LogWarning("[OI][i18n] 解析失败（已忽略，保持现状）：" + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }

        
        private static string SignTxt(int v)
        {
            return v > 0 ? ("+" + v) : v.ToString();
        }

        public static void LogValues(string reason)
        {
            try
            {
                _log.LogInfo("[OI] " + reason + "："
                    + "Enabled=" + Enabled.Value
                    + ", MaxDecrees=" + MaxDecrees.Value
                    + ", AffectedPanels=" + AffectedPanels.Value
                    + ", HidePageCounter=" + HidePageCounter.Value
                    + ", HideSubtitle=" + HideSubtitle.Value
                    + ", Language=" + (Language == null ? "<null>" : Language.Value));
                _log.LogInfo("[OI] 动态上限=" + (DynamicLimit != null && DynamicLimit.Value ? ("开（基数 " + LimitBase.Value + "，下限 " + LimitFloor.Value + "）") : "关")
                    + (DecreeLimit.Cached > 0 ? ("，当前值 " + DecreeLimit.Cached) : ""));
                _log.LogInfo("[OI][limit][own] 自建总统令独立名额="
                    + (OwnDynamicLimit != null && OwnDynamicLimit.Value
                        ? ("开（基础 " + OwnLimitBase.Value + "，下限 " + OwnLimitFloor.Value
                           + "，经济 危险" + SignTxt(OwnEconomyDangerDelta.Value)
                           + "/不稳定" + SignTxt(OwnEconomyUnstableDelta.Value)
                           + "/稳定" + SignTxt(OwnEconomyStableDelta.Value)
                           + "/增长" + SignTxt(OwnEconomyGrowingDelta.Value)
                           + "，每回合=" + (OwnPerTurn != null && OwnPerTurn.Value ? "开" : "关") + "）")
                        : ("关（StaticMax " + (OwnStaticMax == null ? 0 : OwnStaticMax.Value) + "）"))
                    + (DecreeLimit.OwnCached > 0 ? ("，当前值 " + DecreeLimit.OwnCached) : ""));
                LogDebugFacts("[OI] " + reason);
                EconomyConfig.LogValues(reason + "（经济）");
            }
            catch (Exception e)
            {
                
                try { _log?.LogWarning("[OI] 配置自述打不出来（已忽略）：" + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }
    }
}
