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
        internal const string PanelTitle = "总统令";
        internal const int MaxDecrees = 5;

        

        internal const int DecreeCount = 32;

        




        internal const int TaxCreditDecreeIndex = 3;

        

        private static readonly string[] PlaceholderTitles = {
            "新建并维护全国高速主干道",
            "大霍尔索德地区飞艇旅游业计划",
            "反垄断法"
        };

        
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
            for (int i = 0; i < DecreeCount; i++)
            {
                DecreeNames[i] = "Decree_OI_Our" + (i + 1).ToString("D2");
                if (i == 0)
                {
                    DecreeTitles[0] = "没收外国产业";
                    DecreeDescriptions[0] =
                        "索德兰在国际上的敌人并不鲜见，他们通常贪婪而卑鄙的觊觎着索德兰的富足与丰饶，"
                        + "而试图通过合同代管、交叉持股、离岸信托、名义股东、代持协议等手段来控制我国的关键产业。"
                        + "可以通过一项法令，针对某些外国和国际组织的不友好行为，索德兰政府可以对不友好国家在索德兰的资产实施“临时管理”。";
                    DecreeCosts[0] = "提供 2 政府预算";
                    DecreeEffects[0] = "BaseGame.GovernmentBudget += 2;";
                }
                else if (i == 1)
                {
                    
                    
                    
                    DecreeTitles[1] = "对索尔大坝进行现代化改造";
                    DecreeDescriptions[1] =
                        "索尔大坝在过去三十年以来作为全国最大的水力发电源。可以通过一项法令，要求过去曾承担此工程的"
                        + "索德兰国营建筑公司、索德兰电力公司和加松能源，或者通过对全国有对应资质的企业发起招标，"
                        + "对索尔大坝进行修缮工作并引入更先进的水力发电技术与相关机组。";
                    DecreeCosts[1] = "花费 2 政府预算";
                    DecreeEffects[1] = TwoDecrees.HydroEnact;
                }
                else if (i == 2)
                {
                    
                    
                    
                    
                    DecreeTitles[2] = "对经济作物种植发起大规模补贴计划";
                    DecreeDescriptions[2] =
                        "索德兰长期以来的农业禀赋被多年前迫在眉睫的粮食自给需求所忽视了。可以通过一项法令，"
                        + "对全国的种植业从事者加以对烟叶、棉花、花生等特定经济作物的系统性补贴来改善之，"
                        + "这将通过发动各地高校农学院或农业相关专业在周边农村开设实践活动或修建实验田，"
                        + "以及税收减免、设备采购、下游企业对接与政府兜底收购机制来得以实现。";
                    DecreeCosts[2] = "花费 3 政府预算";
                    DecreeEffects[2] = TwoDecrees.AgriEnact;
                }
                else if (i == 3)
                {
                    
                    
                    
                    
                    DecreeTitles[3] = "定向投资税收抵免";
                    DecreeDescriptions[3] =
                        "长期以来，企业的投资回报率被税负和经济衰弱所拖累，对投资的悲观态度又反过来抑制经济增长。"
                        + "可以通过一项法令，对于乐意在相应白名单行业中加以投资的企业，给予最高达 35% 的"
                        + "定向税收抵免额度，以极大激活民间资本的活力。";
                    DecreeCosts[3] = "花费 5 政府预算";
                    DecreeEffects[3] = TaxCredit.Enact;
                }
                else
                {
                    
                    
                    
                    DecreeTitles[i] = (i >= 4 && i <= 6)
                        ? PlaceholderTitles[i - 4]
                        : "备用法令 · " + (i + 1).ToString("D2");
                    DecreeDescriptions[i] = "备用占位法令，暂无正文与效果。";
                    DecreeCosts[i] = "";
                    DecreeEffects[i] = "";
                }
            }
        }

        








        private static bool HasApprovals(int decreeIndex) { return decreeIndex >= 0 && decreeIndex <= 3; }

        
        private static int RealDecreeCount() { int n = 0; for (int i = 0; i < DecreeCount; i++) if (HasApprovals(i)) n++; return n; }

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
                try { _log?.LogWarning("[OI][decree] 游戏类型查找失败：" + name + "（interop 程序集未就绪？）"); } catch { }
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

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            _interopAsm = asm;   
            var t = Reflect.FindType(asm, "EntityDataManager");
            if (t == null) { miss++; _log.LogWarning("[OI][decree] EntityDataManager not found"); return; }
            var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
            if (m == null) { miss++; _log.LogWarning("[OI][decree] LoadDataFromTextAssets not found"); return; }
            try
            {
                EnsureBus();
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioInject, ctx => Pre_LoadData(BusArg0(ctx))));
                _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioRuntimeProbe, ctx => Post_LoadData(BusArg0(ctx))));
                ok++;
                _log.LogInfo("[OI][decree] mounted panel=" + PanelName + " decrees=" + DecreeNames.Length
                    + " real=" + RealDecreeCount() + " max=" + MaxDecrees);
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
                    string decisionsPayload = OurDecisions.BuildDecisionItems();
                    stage = "inject=decisions";
                    InjectArrayRoot(__0, OurDecisions.DecisionsRoot, OurDecisions.DecisionMarker,
                        decisionsPayload, ref _loggedDecisions, "decision",
                        ref _baseDecisionItems, ref _addedDecisions);

                    stage = "builder=conditional";
                    string conditionalPayload = OurDecisions.BuildConditionalItems();
                    stage = "inject=conditional";
                    InjectArrayRoot(__0, OurDecisions.ConditionalRoot, OurDecisions.ConditionalMarker,
                        conditionalPayload, ref _loggedConditional, "conditional",
                        ref _baseConditionalItems, ref _addedConditional);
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
                for (int i = 0; i < DecreeCount; i++) if (HasApprovals(i)) want[DecreeNames[i]] = i;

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

                    
                    var abp = Reflect.Prop(item, "AppBundleProperties");
                    var packs = abp == null ? null : Reflect.Prop(abp, "StoryPacks");
                    if (packs == null || Reflect.ListCount(packs) <= 0) nullPacks++;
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
                        var abp = Reflect.Prop(item, "AppBundleProperties");
                        var packs = abp == null ? null : Reflect.Prop(abp, "StoryPacks");
                        if (packs == null || Reflect.ListCount(packs) <= 0)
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
            sb.Append("\"Notes\":\"Oikonomia 自建总统令面板\",");
            sb.Append("\"NameInDatabase\":\"").Append(PanelName).Append("\",");
            sb.Append("\"AppBundleProperties\":{\"StoryPacks\":[\"StoryPack_Main\"]},");
            sb.Append("\"OneTimeDecreesPanelProperties\":{");
            sb.Append("\"Title\":\"").Append(PanelTitle).Append("\",");
            sb.Append("\"Subtitle\":\"我若甘心做这事，就有赏赐；若不甘心做，也是托付(Oikonomia)给我的。\",");
            sb.Append("\"ConversationOnFinish\":\"\",");
            sb.Append("\"MaxNumberOfEnactedDecrees\":").Append(MaxDecrees).Append(",");
            sb.Append("\"PagedDecisionPanelOnFinish\":\"\"");
            sb.Append("}}");
            return sb.ToString();
        }

        





        private static readonly string[] Roster = {
            "Gloria Tory", "Albin Clavin", "Kesaro Kibener", "Frens Ricter",
            "Orso Hawker", "Isabel Edmonds", "Nia Morgna"
        };
        private static readonly string[] RosterTitles = {
            "USP 党鞭", "USP 党鞭", "NFP 党魁", "PFJP 党魁",
            "首席大法官", "最高法院 · 中间派", "最高法院 · 改革派"
        };
        
        private static readonly string[] RosterVisible = {
            "", "", "", "",
            "BaseGame.ChiefJustice_OrsoHawker == true",
            "", ""
        };
        
        private static readonly string[][] RosterConds = {
            new[]{ "BaseGame.Reform_VoteCount_USP_GloriasWing > 0", "BaseGame.Reform_VoteCount_USP_GloriasWing == 0" },
            new[]{ "BaseGame.Reform_VoteCount_USP_AlbinsWing > 0",  "BaseGame.Reform_VoteCount_USP_AlbinsWing == 0"  },
            new[]{ "BaseGame.Reform_VoteCount_NFP > 0",             "BaseGame.Reform_VoteCount_NFP == 0"             },
            new[]{ "BaseGame.Reform_VoteCount_PFJP_RictersWing > 0","BaseGame.Reform_VoteCount_PFJP_RictersWing == 0"},
            
            
            
            new[]{ "BaseGame.ChiefJustice_OrsoHawker == true && BaseGame.Policy_Law_Decree_Stronger == true",
                   "BaseGame.ChiefJustice_OrsoHawker == true && BaseGame.Policy_Law_Decree_Weaker == true" },
            
            new[]{ "BaseGame.Reform_Autocrat_CourtVote_Success == true", "BaseGame.Reform_Autocrat_CourtVote_Success == false" },
            
            new[]{ "BaseGame.Policy_Law_Decree_Weaker == true",     "BaseGame.Policy_Law_Decree_Stronger == true"    }
        };

        private static string ApprovalCharName(int idx)
        {
            return "OI_ApprovalChar_" + Roster[idx].Replace(" ", "");
        }

        private static string BuildApprovalCharsJson()
        {
            var sb = new StringBuilder();
            for (int idx = 0; idx < Roster.Length; idx++)
            {
                if (idx > 0) sb.Append(',');
                sb.Append("{");
                sb.Append("\"Id\":\"0x010000CA0000D1").Append((idx + 1).ToString("X2")).Append("\",");
                sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decree Approvals/").Append(idx + 1).Append("\",");
                sb.Append("\"IsWIP\":false,\"Notes\":\"Oikonomia 态度卡\",");
                sb.Append("\"NameInDatabase\":\"").Append(ApprovalCharName(idx)).Append("\",");
                sb.Append("\"AppBundleProperties\":{\"StoryPacks\":[\"StoryPack_Main\"]},");
                sb.Append("\"DecreeApprovalCharacterProperties\":{");
                sb.Append("\"Character\":\"").Append(Roster[idx]).Append("\",");
                
                
                
                
                
                sb.Append("\"Condition\":\"").Append(RosterVisible[idx]).Append("\",");
                sb.Append("\"CharacterTitleOverride\":\"").Append(RosterTitles[idx]).Append("\"");
                sb.Append("}}");
            }
            return sb.ToString();
        }

        



        private static string BuildApprovalsJson()
        {
            var sb = new StringBuilder();
            int seq = 0;
            for (int i = 0; i < DecreeNames.Length; i++)
            {
                if (!HasApprovals(i)) continue;
                for (int k = 0; k < Roster.Length; k++)
                {
                    seq++;
                    if (seq > 1) sb.Append(',');
                    sb.Append("{");
                    sb.Append("\"Id\":\"0x010000CA0000D2").Append(seq.ToString("X2")).Append("\",");
                    sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decree Approvals/").Append(k + 1).Append("\",");
                    sb.Append("\"IsWIP\":false,\"Notes\":\"Oikonomia 态度\",");
                    sb.Append("\"NameInDatabase\":\"").Append("OI_Approval_").Append(DecreeNames[i]).Append("_").Append(k + 1).Append("\",");
                    sb.Append("\"AppBundleProperties\":{\"StoryPacks\":[\"StoryPack_Main\"]},");
                    sb.Append("\"DecreeApprovalProperties\":{");
                    sb.Append("\"DecreeApprovalCharacter\":\"").Append(ApprovalCharName(k)).Append("\",");
                    sb.Append("\"DecreeApprovalConditions\":[");
                    sb.Append("{\"Approval\":1,\"Condition\":\"").Append(RosterConds[k][0]).Append("\"},");
                    sb.Append("{\"Approval\":-1,\"Condition\":\"").Append(RosterConds[k][1]).Append("\"},");
                    sb.Append("{\"Approval\":0,\"Condition\":\"\"}");
                    sb.Append("]}}");
                }
            }
            return sb.ToString();
        }

        private static string BuildDecreesJson()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < DecreeNames.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append("{");
                sb.Append("\"Id\":\"0x010000CA0000C2").Append((i + 1).ToString("X2")).Append("\",");
                sb.Append("\"Path\":\"Sordland/Oikonomia Decrees Panel/Decrees\",");
                sb.Append("\"IsWIP\":false,");
                sb.Append("\"Notes\":\"Oikonomia 自建法令\",");
                sb.Append("\"NameInDatabase\":\"").Append(DecreeNames[i]).Append("\",");
                sb.Append("\"DecreeProperties\":{");
                sb.Append("\"Title\":\"").Append(DecreeTitles[i]).Append("\",");
                sb.Append("\"CostText\":\"").Append(DecreeCosts[i]).Append("\",");
                sb.Append("\"IsEnabled\":\"\",");
                sb.Append("\"IsEnacted\":false,");
                sb.Append("\"Description\":\"").Append(DecreeDescriptions[i]).Append("\",");
                
                sb.Append("\"OnDecreeEnact\":\"").Append(DecreeEffects[i]).Append("\",");
                
                if (HasApprovals(i))
                {
                    sb.Append("\"DecreeApprovals\":[");
                    for (int k = 0; k < Roster.Length; k++)
                    {
                        if (k > 0) sb.Append(",");
                        sb.Append("\"OI_Approval_").Append(DecreeNames[i]).Append("_").Append(k + 1).Append("\"");
                    }
                    sb.Append("],");
                }
                else sb.Append("\"DecreeApprovals\":[],");
                
                
                
                
                sb.Append(i == TaxCreditDecreeIndex
                    ? "\"HiddenUntilStepNo\":1,"
                    : "\"HiddenUntilStepNo\":-1,");
                
                
                
                
                
                
                
                
                
                sb.Append(i == TaxCreditDecreeIndex
                    ? "\"HiddenUntilTurnNo\":8,"
                    : "\"HiddenUntilTurnNo\":-1,");
                sb.Append("\"AssignedDecreePanel\":\"").Append(PanelName).Append("\",");
                sb.Append("\"DecreeCategoryString\":\"None\",");
                
                
                
                
                
                
                sb.Append("\"ErrorValidationDatas\":[");
                
                if (string.IsNullOrEmpty(DecreeEffects[i]))
                    sb.Append("{\"ErrorMessage\":\"【占位】此法令暂不可签署。\",\"ErrorCondition\":\"1 == 1\"},");
                sb.Append("{\"ErrorMessage\":\"议会否决了该法令（弱总统令需议会与最高法院同时同意）。\",")
                  .Append("\"ErrorCondition\":\"BaseGame.Policy_Law_Decree_Weaker == true && BaseGame.Reform_Reform_AssemblyVote_Success == false\"},");
                sb.Append("{\"ErrorMessage\":\"最高法院裁定该法令违宪。\",")
                  .Append("\"ErrorCondition\":\"(BaseGame.Policy_Law_Decree_Weaker == true || (BaseGame.Policy_Law_Decree_Weaker == false && BaseGame.Policy_Law_Decree_Stronger == false)) && BaseGame.Reform_Autocrat_CourtVote_Success == false\"}");
                sb.Append("],");
                sb.Append("\"IsNotificationActive\":false,");
                sb.Append("\"DecreeCounselCondition\":\"\",");
                sb.Append("\"DecreeCounselConversation\":\"\",");
                sb.Append("\"DecreeCounselConfirmationText\":\"\"");
                sb.Append("},");
                sb.Append("\"AppBundleProperties\":{\"StoryPacks\":[\"StoryPack_Main\"]}");
                sb.Append("}");
            }
            return sb.ToString();
        }

        
        
        
        
        
        
        
        
        
        private static object _scopeList;
        private static readonly System.Collections.ArrayList _scopeRemoved = new System.Collections.ArrayList();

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
        private static string DecreeNameOf(object item)
        {
            try { return Reflect.Str(Reflect.Prop(item, "NameInDatabase")); } catch { return null; }
        }
        internal static bool IsOurDecreeName(string name)
        {
            return !string.IsNullOrEmpty(name) && name.StartsWith("Decree_OI_", StringComparison.Ordinal);
        }

        
        internal static int BeginPanelScope()
        {
            EndPanelScope();
            try
            {
                var edm = FindGameType("EntityDataManager");
                if (edm == null) return -1;
                object list = Reflect.Static(edm, "DecreesData");
                if (list == null) return -1;
                int n = CountMembers(list);
                if (n < 0) return -1;
                _scopeList = list;
                for (int i = n - 1; i >= 0; i--)
                {
                    object item = ItemAt(list, i);
                    if (item == null) continue;
                    if (IsOurDecreeName(DecreeNameOf(item))) continue;
                    _scopeRemoved.Add(item);
                    RemoveAtMember(list, i);
                }
                return _scopeRemoved.Count;
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][decree][scope] 收窄失败（不影响主流程）：" + e.Message); } catch { }
                EndPanelScope();
                return -1;
            }
        }

        
        internal static void EndPanelScope()
        {
            try
            {
                if (_scopeList != null && _scopeRemoved.Count > 0)
                    foreach (object o in _scopeRemoved) AppendMember(_scopeList, o);
            }
            catch { }
            finally { _scopeRemoved.Clear(); _scopeList = null; }
        }

        
        
        
        
        
        
        
        internal const string CjHawker = "BaseGame.ChiefJustice_OrsoHawker";
        internal const string CjGrecer = "BaseGame.ChiefJustice_OvidGrecer";
        internal const string CjGaraci = "BaseGame.ChiefJustice_HeronGaraci";

        private static bool VarTrue(string name)
        {
            try
            {
                var t = FindGameType("ArticyLuaHelper");
                if (t == null) return false;
                var m = Reflect.FindMethod(t, "IsTrue");
                if (m == null) return false;
                object r = m.Invoke(null, new object[] { name });
                return r is bool && (bool)r;
            }
            catch { return false; }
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
