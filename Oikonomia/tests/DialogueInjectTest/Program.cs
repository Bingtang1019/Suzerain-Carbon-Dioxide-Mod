








using System;
using System.Collections.Generic;
using Oikonomia;              
using FakeDialogueSystem;     

namespace DialogueInjectTest
{
    internal static class Program
    {
        private const int ConvId = 8;                      
        private const string SymonLine = "谈判将于今年年中开始，您可以将合同授予您选择的公司。";
        private const string DecidedLine = "我已经决定了。";
        private const string Narration = "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。";
        private const string OptionText = "同时为两个项目拨款";
        private const string TemplateArticy = "0x010000000002EF00";

        private static int _pass, _fail;
        private static readonly List<string> _infos = new List<string>();
        private static readonly List<string> _warns = new List<string>();
        private static readonly List<string> _errors = new List<string>();

        private static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            DialogueInjector.LogInfo = m => _infos.Add(m ?? "");
            DialogueInjector.LogWarn = m => _warns.Add(m ?? "");
            DialogueInjector.LogError = m => _errors.Add(m ?? "");

            Console.WriteLine("=== 对话注入层 · 离线机械断言（DialogueInjector）===");
            Console.WriteLine();

            T1_SingleDb_AllFiveRules();
            T2_MultiDb_BothWritten_AndIdAligned();
            T3_SameScreen_Idempotent();
            T4_PositiveControl_UnwritableFields_MustFail();
            T5_GroupTemplate_NewNodeStillNotGroup();
            T6_NoDbHasConversation_MustFail();
            T7_LegacyShape_OnlyCurrent_NoEn();
            T8_T1FlowCore();
            T9_C2SelectCore();
            T10_T1PersistGuard();
            T11_T1ScopeConv();

            Console.WriteLine();
            Console.WriteLine("=== 结果：" + _pass + " 通过 / " + _fail + " 失败 ===");
            if (_fail > 0) Console.WriteLine("★ 有失败项 ⇒ 退出码 1");
            return _fail == 0 ? 0 : 1;
        }

        
        
        
        private static void T1_SingleDb_AllFiveRules()
        {
            Section("T1 单库注入：五条硬性规则 / 链接双向 / 接回点后移 / 模板未污染");
            Reset();
            var db = BuildDb(ConvId);
            Bind(db);
            var conv = db.GetConversation(ConvId);
            var template = conv.GetDialogueEntry(0);
            int fieldsBefore = template.fields.Count;
            string enBefore = DialogueInjector.EntryField(template, "en");
            string articyBefore = DialogueInjector.EntryField(template, "Articy Id");
            int origDestBefore = template.outgoingLinks[0].destinationDialogueID;

            var oc = DialogueInjector.Inject(ConvId, 0, template, Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t1chain");

            Check("T1 总判定 PASS", oc.Pass(), oc.Summary);
            Check("T1 主库建成 4 条", oc.NodesInPrimary == 4, "NodesInPrimary=" + oc.NodesInPrimary);
            Check("T1 只写了 1 套库", oc.DbWritten == 1, "DbWritten=" + oc.DbWritten);
            Check("T1 模板未被污染（outcome 标记）", oc.TemplateUntouched);
            Check("T1 无 Error 日志", _errors.Count == 0, _errors.Count == 0 ? "" : _errors[0]);

            var specs = Specs();
            for (int k = 0; k < 4; k++)
            {
                var node = (DialogueEntry)oc.Entries[k];
                string en = DialogueInjector.EntryField(node, "en");
                string menu = DialogueInjector.EntryField(node, "Menu Text en");
                string articy = DialogueInjector.EntryField(node, "Articy Id");

                
                Check("T1 #" + k + " 规则1 fields[en] 等于期望", en == specs[k].Text, "读到=[" + (en ?? "null") + "]");
                
                Check("T1 #" + k + " 规则3 isGroup=0", !node.isGroup, "isGroup=" + node.isGroup);
                
                Check("T1 #" + k + " 规则4 conversationID=" + ConvId, node.conversationID == ConvId, "读到=" + node.conversationID);
                
                Check("T1 #" + k + " 规则5a id 合法且唯一", node.id >= 0 && CountId(conv, node.id) == 1, "id=" + node.id);
                
                Check("T1 #" + k + " 规则5b ArticyId 非空且 ≠ 模板",
                    !string.IsNullOrEmpty(articy) && articy != TemplateArticy, "articy=[" + (articy ?? "null") + "]");
                
                Check("T1 #" + k + " 说话人 actor=" + specs[k].ActorId, node.ActorID == specs[k].ActorId, "读到=" + node.ActorID);
                
                Check("T1 #" + k + " conditionsString 已清空", string.IsNullOrEmpty(node.conditionsString), "[" + node.conditionsString + "]");

                
                if (specs[k].IsPlayerOption)
                    Check("T1 #" + k + " 规则2 选项有 Menu Text en=" + OptionText, menu == OptionText, "读到=[" + (menu ?? "null") + "]");
                else
                    Check("T1 #" + k + " 规则2 台词节点不写 Menu Text en", menu == null, "读到=[" + (menu ?? "null") + "]");

                
                var links = node.outgoingLinks;
                Check("T1 #" + k + " 出边恰好 1 条", links != null && links.Count == 1, "Count=" + (links == null ? -1 : links.Count));
                if (links != null && links.Count == 1)
                {
                    var l = links[0];
                    Check("T1 #" + k + " 出边 origin=自己(" + ConvId + "," + node.id + ")",
                        l.originConversationID == ConvId && l.originDialogueID == node.id,
                        "读到=(" + l.originConversationID + "," + l.originDialogueID + ")");
                    int wantDest = k < 3 ? ((DialogueEntry)oc.Entries[k + 1]).id : conv.GetDialogueEntry(2).id;   
                    Check("T1 #" + k + " 出边 destination=" + wantDest,
                        l.destinationConversationID == ConvId && l.destinationDialogueID == wantDest,
                        "读到=(" + l.destinationConversationID + "," + l.destinationDialogueID + ")");
                }
            }

            
            var lastLinks = ((DialogueEntry)oc.Entries[3]).outgoingLinks;
            Check("T1 接回点后移到「" + DecidedLine + "」之后",
                lastLinks != null && lastLinks.Count == 1 && lastLinks[0].destinationDialogueID == conv.GetDialogueEntry(2).id,
                "dest=" + (lastLinks != null && lastLinks.Count == 1 ? lastLinks[0].destinationDialogueID.ToString() : "?"));

            
            Check("T1 模板 en 未变", DialogueInjector.EntryField(template, "en") == enBefore);
            Check("T1 模板 fields 条数未变", template.fields.Count == fieldsBefore, fieldsBefore + " → " + template.fields.Count);
            Check("T1 模板 Articy Id 未变", DialogueInjector.EntryField(template, "Articy Id") == articyBefore);
            Check("T1 原图出边未变", template.outgoingLinks[0].destinationDialogueID == origDestBefore);
            Check("T1 会话条目数 = 原 4 + 新 4", conv.dialogueEntries.Count == 8, "实际=" + conv.dialogueEntries.Count);
            Check("T1 日志里有接回点走查", InfosContain("接回点走查"));
            Check("T1 日志里有断言行", InfosContain("[assert]"));
        }

        
        
        
        private static void T2_MultiDb_BothWritten_AndIdAligned()
        {
            Section("T2 两套库全写 + 跨库 id 对齐（指南 §2 的运行时等价）");
            Reset();
            var dbA = BuildDb(ConvId);
            var dbB = BuildDb(ConvId);          
            BindTwo(dbA, dbB);

            var oc = DialogueInjector.Inject(ConvId, 0, dbA.GetConversation(ConvId).GetDialogueEntry(0), Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t2");

            Check("T2 总判定 PASS", oc.Pass(), oc.Summary);
            Check("T2 识别出 2 套含该会话的库", oc.DbWithConv == 2, "DbWithConv=" + oc.DbWithConv);
            Check("T2 两套都写入", oc.DbWritten == 2, "DbWritten=" + oc.DbWritten);
            Check("T2 节点累计 8 条（4×2）", oc.NodesBuilt == 8 && oc.NodesExpected == 8,
                oc.NodesBuilt + "/" + oc.NodesExpected);

            var convA = dbA.GetConversation(ConvId);
            var convB = dbB.GetConversation(ConvId);
            Check("T2 库A 条目 4→8", convA.dialogueEntries.Count == 8, "实际=" + convA.dialogueEntries.Count);
            Check("T2 库B 条目 4→8", convB.dialogueEntries.Count == 8, "实际=" + convB.dialogueEntries.Count);

            
            bool aligned = true;
            for (int k = 0; k < 4; k++)
            {
                int ia = ((DialogueEntry)oc.Entries[k]).id;
                var eb = convB.GetDialogueEntry(ia);
                if (eb == null || DialogueInjector.EntryField(eb, "en") != Specs()[k].Text) aligned = false;
            }
            Check("T2 两库 id 序列一致且同 text 查得到", aligned);
            Check("T2 库B 节点也过断言", oc.AssertFail == 0, "AssertFail=" + oc.AssertFail);
        }

        
        
        
        private static void T3_SameScreen_Idempotent()
        {
            Section("T3 同屏幂等：重复调用不重复建节点（🟡-6）");
            Reset();
            var db = BuildDb(ConvId);
            Bind(db);
            var conv = db.GetConversation(ConvId);
            var template = conv.GetDialogueEntry(0);

            var first = DialogueInjector.Inject(ConvId, 0, template, Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t3");
            int after1 = conv.dialogueEntries.Count;
            var second = DialogueInjector.Inject(ConvId, 0, template, Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t3");
            int after2 = conv.dialogueEntries.Count;

            Check("T3 第 1 次 PASS", first.Pass());
            Check("T3 第 2 次命中缓存", second.Reused, "Reused=" + second.Reused);
            Check("T3 第 2 次没有新建节点", after1 == after2, after1 + " → " + after2);
            Check("T3 第 2 次复用同一批节点", second.Entry != null && second.Entry == first.Entry);
            Check("T3 日志里有 [cache]", InfosContain("[cache]"));
        }

        
        
        
        private static void T4_PositiveControl_UnwritableFields_MustFail()
        {
            Section("T4 阳性对照：fields 写不进 ⇒ 必须判负且打 Error（断言不能永远绿）");
            Reset();
            var db = BuildDb(ConvId);
            var conv = db.GetConversation(ConvId);
            conv.stripFields = true;                 
            Bind(db);

            var oc = DialogueInjector.Inject(ConvId, 0, conv.GetDialogueEntry(0), Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t4");

            Check("T4 总判定必须判负", !oc.Pass(), "Verdict=" + oc.Verdict());
            Check("T4 有 Error 日志", _errors.Count > 0, "errors=" + _errors.Count);
            Check("T4 Error 指向规则 1（en 写不进）", ErrorsContain("规则 1"), FirstError());
            Check("T4 断言失败数 > 0", oc.AssertFail > 0, "AssertFail=" + oc.AssertFail);
        }

        
        
        
        private static void T5_GroupTemplate_NewNodeStillNotGroup()
        {
            Section("T5 模板 isGroup=1 ⇒ 新节点仍必须是 isGroup=0（指南 §4.3）");
            Reset();
            var dbA = BuildDb(ConvId);
            var dbB = BuildDb(ConvId);
            dbA.GetConversation(ConvId).GetDialogueEntry(0).isGroup = true;   
            dbB.GetConversation(ConvId).GetDialogueEntry(0).isGroup = true;
            BindTwo(dbA, dbB);

            var oc = DialogueInjector.Inject(ConvId, 0, dbA.GetConversation(ConvId).GetDialogueEntry(0), Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t5");

            Check("T5 总判定 PASS（新节点被强写 isGroup=0）", oc.Pass(), oc.Summary);
            bool allNotGroup = true;
            var convB = dbB.GetConversation(ConvId);      
            for (int k = 0; k < 4; k++)
            {
                int id = ((DialogueEntry)oc.Entries[k]).id;
                var ea = dbA.GetConversation(ConvId).GetDialogueEntry(id);
                var eb = convB.GetDialogueEntry(id);
                if (ea == null || ea.isGroup) allNotGroup = false;
                if (eb == null || eb.isGroup) allNotGroup = false;
            }
            Check("T5 两库 8 条新节点 isGroup 全为 0", allNotGroup);
            Check("T5 日志里有模板 isGroup=1 的告警", WarnsContain("isGroup=1"));
        }

        
        
        
        private static void T6_NoDbHasConversation_MustFail()
        {
            Section("T6 无库含该会话 ⇒ 必须判负且打 Error（🔴-2 不许静默）");
            Reset();
            var db = BuildDb(99);            
            Bind(db);

            var oc = DialogueInjector.Inject(ConvId, 0, null, Specs(), InjectRejoin.InheritTemplateNext(), "t6");

            Check("T6 总判定必须判负", !oc.Pass(), "Verdict=" + oc.Verdict());
            Check("T6 Error 说明没有任何库含该会话", ErrorsContain("没有任何一套库含"), FirstError());
            Check("T6 一条节点都没建", oc.NodesBuilt == 0, "NodesBuilt=" + oc.NodesBuilt);
        }

        
        
        
        
        private static void T7_LegacyShape_OnlyCurrent_NoEn()
        {
            Section("T7 旧实现形态对照：只有 current* / 没有 en ⇒ 指南 §4.1 判必红");
            Reset();
            var db = BuildDb(ConvId);
            Bind(db);
            var conv = db.GetConversation(ConvId);
            var template = conv.GetDialogueEntry(0);

            
            var legacy = conv.AddNewDialogueEntry(template, "旧实现写的句子", 0, false);
            legacy.currentDialogueText = "旧实现写的句子";
            legacy.currentLocalizedDialogueText = "旧实现写的句子";
            legacy.currentMenuText = "旧实现写的句子";
            legacy.currentLocalizedMenuText = "旧实现写的句子";

            Check("T7 旧形态：currentDialogueText 有值（回读自证，看起来成功）",
                legacy.currentDialogueText == "旧实现写的句子");
            Check("T7 旧形态：fields[en] 为空 ⇒ 该句会被当空节点跳过（🔴-1）",
                string.IsNullOrEmpty(DialogueInjector.EntryField(legacy, "en")),
                "读到=[" + (DialogueInjector.EntryField(legacy, "en") ?? "null") + "]");
            Check("T7 旧形态：fields 里只有工厂写的 Dialogue Text",
                DialogueInjector.EntryField(legacy, "Dialogue Text") == "旧实现写的句子");

            
            var oc = DialogueInjector.Inject(ConvId, 0, template, Specs(),
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t7");
            Check("T7 换成注入层 ⇒ en 有了",
                oc.Pass() && !string.IsNullOrEmpty(DialogueInjector.EntryField(oc.Entry, "en")));
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static void T8_T1FlowCore()
        {
            Section("T8 T1 判定核：内容谓词（预筛）的优先级 / 阶段互斥 / 链规格 / 西蒙拼接（T1FlowCore）");

            
            var toks = T1Flow.SplitTokens("基础设施|H-3;railway,  ,高铁");
            Check("T8 令牌拆分 4 个（| ; , 与空白都吃）", toks.Length == 4, "实际=" + toks.Length);
            Check("T8 令牌拆分保留原顺序", toks.Length == 4 && toks[0] == "基础设施" && toks[3] == "高铁",
                string.Join("/", toks));
            Check("T8 空串 ⇒ 0 个令牌", T1Flow.SplitTokens("").Length == 0);

            
            var items1 = new[] { "真有意思。", "我想先看看基础设施这一块。", "先听铁路的。" };
            var c1 = T1Flow.ClassifyContent(items1, "基础设施", "先看看", true);
            Check("T8 阶段一：令牌命中 ⇒ Stage1", c1.Kind == T1ScreenKind.Stage1, c1.Describe());
            Check("T8 阶段一：命中下标 = 1（不是首项）", c1.HitAt == 1, "HitAt=" + c1.HitAt);

            
            var items2 = new[] { "我已决定实施这一计划。", "算了。" };
            var c2 = T1Flow.ClassifyContent(items2, "", "我已决定", true);
            Check("T8 阶段一：内置判据（首项含「我已决定实施」）⇒ Stage1",
                c2.Kind == T1ScreenKind.Stage1, c2.Describe());
            Check("T8 阶段一：内置判据的令牌被记录", c2.Token == T1Flow.BuiltInStage1Probe, "Token=" + c2.Token);

            
            var items3 = new[] { "H-3 高速公路项目。", "L-1 高铁项目。" };
            var c3 = T1Flow.ClassifyContent(items3, "基础设施", "H-3 高速公路项目。", true);
            Check("T8 阶段二：Token 命中 ⇒ Stage2", c3.Kind == T1ScreenKind.Stage2, c3.Describe());
            Check("T8 阶段二：命中下标 = 0", c3.HitAt == 0, "HitAt=" + c3.HitAt);

            
            var items4 = new[] { "我已决定实施两个项目。", "H-3 高速公路项目。" };
            var c4 = T1Flow.ClassifyContent(items4, "", "H-3 高速公路项目。", true);
            Check("T8 ★ 互斥：阶段一判据成立时**绝不**判成阶段二", c4.Kind == T1ScreenKind.Stage1, c4.Describe());

            
            var c5 = T1Flow.ClassifyContent(items3, "基础设施", "H-3 高速公路项目。", false);
            Check("T8 阶段二 cfg 关闭 ⇒ 判 None", c5.Kind == T1ScreenKind.None, c5.Describe());

            
            var c6 = T1Flow.ClassifyContent(items3, "基础设施", "", true);
            Check("T8 无令牌命中 ⇒ 判 None", c6.Kind == T1ScreenKind.None);
            Check("T8 None 必带原因串（日志可读）", !string.IsNullOrEmpty(c6.Why), "Why=[" + c6.Why + "]");
            var c7 = T1Flow.ClassifyContent(new string[0], "基础设施", "x", true);
            Check("T8 空 items ⇒ 判 None 且有原因", c7.Kind == T1ScreenKind.None && !string.IsNullOrEmpty(c7.Why));

            
            
            
            var denSc = T1Flow.ResolveScope(true, 99, 0, 0, false, 120);       
            var c8 = T1Flow.Classify(items1, "基础设施", "先看看", true, denSc);
            Check("T8 ★ 内容命中 + 场次不认 ⇒ 判 None（★ 不再插错对话：这是 2026-11-27 那次的形状）",
                c8.Kind == T1ScreenKind.None, c8.Describe());
            Check("T8 ★ 场次否决时仍保留内容明细（日志分得开「没匹配」与「被场次挡」）",
                c8.ContentKind == T1ScreenKind.Stage1 && c8.HitAt == 1 && c8.ScopeDenied,
                "ContentKind=" + c8.ContentKind + " HitAt=" + c8.HitAt + " ScopeDenied=" + c8.ScopeDenied);
            var okSc = T1Flow.ResolveScope(true, ConvId, 1, 0, false, 120);     
            var c9 = T1Flow.Classify(items1, "基础设施", "先看看", true, okSc);
            Check("T8 ★ 内容命中 + 场次认 ⇒ 仍判 Stage1（阳性对照：不许把该插的一起挡掉）",
                c9.Kind == T1ScreenKind.Stage1, c9.Describe());
            Check("T8 ★ 过闸门之后命中下标仍是 1（遍历全组这条行为没被回退成首项）",
                c9.HitAt == 1, "HitAt=" + c9.HitAt);

            
            var tx = new T1Texts
            {
                BothLine = "旁白句",
                OptionText = "同时拨款",
                Lileas = "莉亚斯句",
                Gus = "格斯句",
                Symon = "西蒙第一句",
                Symon2 = "西蒙第二句",
                AskOption = "能同时启动吗？",
                AskSimon = "西蒙回答",
                AskSimonEcon = "这很有魄力。",
                AskSimonEconGap = 1,
            };
            string symonJoined;
            var specs = T1Flow.BuildChainSpecs(tx, out symonJoined);
            Check("T8 链规格 5 条（玩家 + 旁白 + 莉亚斯 + 格斯 + 西蒙）", specs.Length == 5, "实际=" + specs.Length);
            Check("T8 链说话人 = 5/10/44/35/51（★ 链首必须是玩家 Actor=5）",
                specs.Length == 5 && specs[0].ActorId == T1Flow.ActorPlayer && specs[1].ActorId == T1Flow.ActorNarration
                && specs[2].ActorId == T1Flow.ActorLileas
                && specs[3].ActorId == T1Flow.ActorGus && specs[4].ActorId == T1Flow.ActorSymon);
            Check("T8 链首是**玩家选项节点**（en + Menu Text en）",
                specs[0].IsPlayerOption && specs[0].MenuText == "同时拨款", "MenuText=[" + specs[0].MenuText + "]");
            Check("T8 链首 Conversant = 西蒙（与原版 H-3 那一项同款 5/51）",
                specs[0].ConversantId == T1Flow.ActorSymon);
            Check("T8 链 1~4 是台词节点（**不写** Menu Text en，指南 §4.2 逆命题）",
                !specs[1].IsPlayerOption && specs[1].MenuText == null
                && !specs[2].IsPlayerOption && specs[2].MenuText == null
                && !specs[3].IsPlayerOption && specs[3].MenuText == null
                && !specs[4].IsPlayerOption && specs[4].MenuText == null);
            Check("T8 链正文逐条对得上 cfg",
                specs[0].Text == "同时拨款" && specs[1].Text == "旁白句"
                && specs[2].Text == "莉亚斯句" && specs[3].Text == "格斯句");
            Check("T8 西蒙两句用 \n 拼（旧实现同款）", specs[4].Text == "西蒙第一句\n西蒙第二句",
                "读到=" + (specs[4].Text ?? "null").Replace("\n", "\n"));
            Check("T8 ★ 链上 Sequence 全空（变量写入收敛到点击那一处）",
                specs[0].Sequence == "" && specs[1].Sequence == "" && specs[2].Sequence == ""
                && specs[3].Sequence == "" && specs[4].Sequence == "");

            
            var tx2 = new T1Texts { BothLine = "b", OptionText = "o", Lileas = "l", Gus = "g", Symon = "", Symon2 = "" };
            string joined2;
            var specs2 = T1Flow.BuildChainSpecs(tx2, out joined2);
            Check("T8 西蒙两句都空 ⇒ 只建 4 条（玩家+旁白+莉亚斯+格斯）", specs2.Length == 4, "实际=" + specs2.Length);
            Check("T8 西蒙第二句为空 ⇒ 只用第一句", T1Flow.JoinSymon("A", "") == "A");
            Check("T8 西蒙第一句为空 ⇒ 只用第二句", T1Flow.JoinSymon("", "B") == "B");

            
            var ask0 = T1Flow.BuildAskSpec(tx, false);
            Check("T8 阶段二无经济学 ⇒ 只用原句", ask0.Text == "西蒙回答", "读到=" + ask0.Text);
            var ask1 = T1Flow.BuildAskSpec(tx, true);
            Check("T8 阶段二有经济学 ⇒ 前置句 + 空行 + 原句",
                ask1.Text == "这很有魄力。\n\n西蒙回答", "读到=" + ask1.Text.Replace("\n", "\\n"));
            Check("T8 阶段二节点沿用 Continue()（旧路径行为不动）", ask1.Sequence == T1Flow.AskSequence);
            var txGap = new T1Texts { AskSimon = "S", AskSimonEcon = "E", AskSimonEconGap = 99 };
            Check("T8 SimonEconGap 上限夹到 3",
                T1Flow.BuildAskSpec(txGap, true).Text == "E\n\n\n\nS",
                "读到=" + T1Flow.BuildAskSpec(txGap, true).Text.Replace("\n", "\\n"));

            
            Reset();
            var db = BuildDb(ConvId);
            Bind(db);
            var conv = db.GetConversation(ConvId);
            var oc = DialogueInjector.Inject(ConvId, 0, conv.GetDialogueEntry(0), specs,
                InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t8chain");
            Check("T8 ★ 核产出的 5 条规格被注入层接受（总判定 PASS）", oc.Pass(), oc.Summary);
            Check("T8 集成：5 条节点每条 en 都写进 fields",
                oc.Entries.Count == 5
                && DialogueInjector.EntryField((DialogueEntry)oc.Entries[0], "en") == "同时拨款"
                && DialogueInjector.EntryField((DialogueEntry)oc.Entries[1], "en") == "旁白句"
                && DialogueInjector.EntryField((DialogueEntry)oc.Entries[4], "en") == "西蒙第一句\n西蒙第二句");
            Check("T8 集成：只有链首有 Menu Text en",
                DialogueInjector.EntryField((DialogueEntry)oc.Entries[0], "Menu Text en") == "同时拨款"
                && DialogueInjector.EntryField((DialogueEntry)oc.Entries[1], "Menu Text en") == null);
        }

        
        
        
        
        private static void T9_C2SelectCore()
        {
            Section("T9 C2 判定核：作用域 / 上下限夹紧 / 选择四态 / 确认文案（C2SelectCore）");

            const string Prefixes =
                "Turn06_Decision_Megaproject|Turn04_Decision_RegionalInvestment|Turn08_Decision_IndustrialExpansion|Turn01_Decision_InfrastructureProject";

            
            Check("T9 前缀拆分 4 个", C2Scope.SplitPrefixes(Prefixes).Length == 4,
                "实际=" + C2Scope.SplitPrefixes(Prefixes).Length);
            Check("T9 空前缀串 ⇒ 0 个", C2Scope.SplitPrefixes("").Length == 0);

            
            string fam;
            Check("T9 命中 Megaproject",
                C2Scope.Match("Turn06_Decision_Megaproject", Prefixes, out fam) && fam == "Turn06_Decision_Megaproject");
            Check("T9 命中带后缀的变体（RoR 新增项自动覆盖）",
                C2Scope.Match("Turn06_Decision_Megaproject_Arvory", Prefixes, out fam), "族=" + fam);
            Check("T9 忽略大小写",
                C2Scope.Match("turn04_decision_regionalinvestment", Prefixes, out fam), "族=" + fam);
            Check("T9 不命中 ⇒ false 且族为空",
                !C2Scope.Match("Turn02_Decision_Funeral", Prefixes, out fam) && fam == "");
            Check("T9 空身份 ⇒ false", !C2Scope.Match("", Prefixes, out fam));
            Check("T9 空前缀表 ⇒ false", !C2Scope.Match("Turn06_Decision_Megaproject", "", out fam));

            
            var l1 = C2Plan.Limits(4, 1, 9);
            Check("T9 4 项 / cfg 1..9 ⇒ 1..4", l1.Min == 1 && l1.Max == 4, l1.Describe());
            var l2 = C2Plan.Limits(9, 1, 9);
            Check("T9 9 项 / cfg 1..9 ⇒ 1..9", l2.Min == 1 && l2.Max == 9, l2.Describe());
            var l3 = C2Plan.Limits(2, 3, 9);
            Check("T9 ★ min 超过本页项数 ⇒ min 夹到 max", l3.Min == 2 && l3.Max == 2, l3.Describe());
            var l4 = C2Plan.Limits(0, 1, 9);
            Check("T9 0 项 ⇒ min=max=0（本页不做多选）", l4.Min == 0 && l4.Max == 0, l4.Describe());
            var l5 = C2Plan.Limits(5, 0, 0);
            Check("T9 cfg 非法（0/0）⇒ 回落默认 1..min(9,项数)", l5.Min == 1 && l5.Max == 5, l5.Describe());
            var l6 = C2Plan.Limits(5, 1, 200);
            Check("T9 cfg max 越界（200）⇒ 回落 9 再夹到项数", l6.Min == 1 && l6.Max == 5, l6.Describe());

            
            var sel = new C2Selection();
            sel.Reset(3, C2Plan.Limits(3, 1, 2));
            string why;
            Check("T9 选第 0 项 ⇒ ok", sel.TryPick(0, out why) == "ok", why);
            Check("T9 重复选第 0 项 ⇒ dup（幂等，不再执行指令）", sel.TryPick(0, out why) == "dup", why);
            Check("T9 选第 1 项 ⇒ ok", sel.TryPick(1, out why) == "ok", why);
            Check("T9 已达上限 2 ⇒ 第 2 项 full", sel.TryPick(2, out why) == "full", why);
            Check("T9 越界索引 ⇒ bad-index", sel.TryPick(9, out why) == "bad-index", why);
            Check("T9 负索引 ⇒ bad-index", sel.TryPick(-1, out why) == "bad-index", why);
            Check("T9 已选数 = 2", sel.Count == 2, "Count=" + sel.Count);
            Check("T9 Picked 顺序 = 0,1", sel.Picked.Count == 2 && sel.Picked[0] == 0 && sel.Picked[1] == 1);
            Check("T9 Describe 带分子分母", sel.Describe().Contains("已选=2/2"), sel.Describe());

            
            var sel2 = new C2Selection();
            sel2.Reset(4, C2Plan.Limits(4, 2, 9));
            sel2.TryPick(0, out why);
            Check("T9 只选 1 项 / 下限 2 ⇒ 不能确认", !sel2.CanConfirm(out why), why);
            Check("T9 不能确认的原因串非空", !string.IsNullOrEmpty(why), "why=[" + why + "]");
            sel2.TryPick(1, out why);
            Check("T9 选 2 项 / 下限 2 ⇒ 可以确认", sel2.CanConfirm(out why), why);

            
            Check("T9 ConfirmText 替换 {n}", sel2.ConfirmText("确认（已选 {n} 项）") == "确认（已选 2 项）",
                sel2.ConfirmText("确认（已选 {n} 项）"));
            Check("T9 ConfirmText 无 {n} ⇒ 末尾补计数",
                sel2.ConfirmText("确认上述选择") == "确认上述选择（已选 2 项）", sel2.ConfirmText("确认上述选择"));
            Check("T9 ConfirmText 空模板 ⇒ 有兜底文案",
                sel2.ConfirmText("") == "确认上述选择（已选 2 项）", sel2.ConfirmText(""));

            
            sel2.Reset(4, C2Plan.Limits(4, 1, 9));
            Check("T9 Reset 清空已选", sel2.Count == 0 && !sel2.Contains(0), sel2.Describe());
        }

        
        
        
        private static InjectNodeSpec[] Specs()
        {
            var s = new[]
            {
                InjectNodeSpec.Option(Narration, OptionText, 10, "旁白（我们的落点）"),
                InjectNodeSpec.Line("感谢上帝，我就知道你是个明白事理的人。", 44, "莉亚斯"),
                InjectNodeSpec.Line("这是个了不起的选择，总统先生。", 35, "格斯"),
                InjectNodeSpec.Line(SymonLine, 51, "西蒙"),
            };
            s[0].Sequence = "Variable[\"BaseGameSupport.Journal_Turn01_PickedHighway\"] = true;";
            return s;
        }

        
        private static DialogueDatabase BuildDb(int convId)
        {
            var db = new DialogueDatabase();
            var conv = new Conversation { id = convId };
            NewEntry(conv, 0, 44, "那么，您想先听哪个？", TemplateArticy).conditionsString = "Variable[\"SomeGate\"] == true";
            NewEntry(conv, 1, 51, SymonLine, "0x010000000002EF01");
            NewEntry(conv, 2, 5, DecidedLine, "0x010000000002EF9A");
            NewEntry(conv, 3, 44, "……", "0x010000000002EF03");
            LinkTo(conv, 0, 1);
            LinkTo(conv, 1, 2);
            LinkTo(conv, 2, 3);
            conv.nextId = 4;
            db.conversations.Add(conv);
            return db;
        }

        private static DialogueEntry NewEntry(Conversation conv, int id, int actor, string en, string articy)
        {
            var e = new DialogueEntry
            {
                id = id,
                conversationID = conv.id,
                ActorID = actor,
                ConversantID = 5,
                isGroup = false,
                isRoot = id == 0,
                conditionsString = "",
                Sequence = "",
            };
            e.fields.Add(new Field("Title", "", 0, ""));
            e.fields.Add(new Field("Actor", actor.ToString(), 5, "CustomFieldType_Actor"));
            e.fields.Add(new Field("Menu Text", "", 0, ""));
            e.fields.Add(new Field("Dialogue Text", "", 0, ""));
            e.fields.Add(new Field("Articy Id", articy, 0, ""));
            e.fields.Add(new Field("InputId", "0x" + (0x1000 + id).ToString("X16"), 0, ""));
            e.fields.Add(new Field("OutputId", "0x" + (0x2000 + id).ToString("X16"), 0, ""));
            e.fields.Add(new Field("en", en, 4, "CustomFieldType_Localization"));
            conv.AddDialogueEntry(e);
            return e;
        }

        private static void LinkTo(Conversation conv, int fromId, int toId)
        {
            var from = conv.GetDialogueEntry(fromId);
            from.outgoingLinks.Add(new Link
            {
                originConversationID = conv.id,
                originDialogueID = fromId,
                destinationConversationID = conv.id,
                destinationDialogueID = toId,
                isConnector = 0,
                priority = 2,
            });
        }

        private static void Bind(DialogueDatabase db)
        {
            DialogueManager.MasterDatabase = db;
            DialogueManager.DatabaseManager = new DatabaseManager
            {
                defaultDatabase = db,
                masterDatabase = db,
                loadedDatabases = new List<DialogueDatabase>(),
            };
            DialogueManager.conversationModel = new ConversationModel { m_database = db };
            DialogueManager.Instance = db;
        }

        private static void BindTwo(DialogueDatabase a, DialogueDatabase b)
        {
            DialogueManager.MasterDatabase = a;
            DialogueManager.DatabaseManager = new DatabaseManager
            {
                defaultDatabase = a,
                masterDatabase = a,
                loadedDatabases = new List<DialogueDatabase> { b },
            };
            DialogueManager.conversationModel = new ConversationModel { m_database = a };
            DialogueManager.Instance = a;
        }

        private static void Reset()
        {
            _infos.Clear(); _warns.Clear(); _errors.Clear();
            DialogueManager.MasterDatabase = null;
            DialogueManager.DatabaseManager = null;
            DialogueManager.conversationModel = null;
            DialogueManager.Instance = null;
            DialogueInjector.ClearCache();
            _infos.Clear();   
        }

        
        
        
        private static void Section(string title)
        {
            Console.WriteLine("── " + title);
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static void T10_T1PersistGuard()
        {
            Section("T10 决策落账前提核：没选过就不许写存档（★ 正向 + 阳性对照）");

            
            var neverChose = T1PersistGuard.Decide(playerChoseOurs: false, alreadyCommitted: false);
            Check("T10-1 玩家没选过 ⇒ 判定 = PlayerNeverChose", neverChose == T1CommitVerdict.PlayerNeverChose, "实得 " + neverChose);
            Check("T10-2 玩家没选过 ⇒ ShouldCommit = false（★ 落盘前缀跑完，决策变量仍为未写）",
                !T1PersistGuard.ShouldCommit(neverChose), "实得 ShouldCommit=true ⇒ 存档仍会被污染");

            
            
            
            Func<bool, bool, bool> oldUnconditional = (chose, committed) => !committed;
            Check("T10-3 阳性对照：旧无条件实现在同一输入下【会写】= true",
                oldUnconditional(false, false), "旧实现居然不写 ⇒ 对照失效，本套件无区分力");
            Check("T10-4 阳性对照：把 T10-2 的同一条断言套到旧实现上 ⇒ 必红（新旧结论相反）",
                oldUnconditional(false, false) != T1PersistGuard.ShouldCommit(neverChose),
                "若相等 ⇒ 说明守卫没接上，T10-2 是假绿");

            
            var chose = T1PersistGuard.Decide(playerChoseOurs: true, alreadyCommitted: false);
            Check("T10-5 玩家选过且未落账 ⇒ 判定 = Commit", chose == T1CommitVerdict.Commit, "实得 " + chose);
            Check("T10-6 玩家选过且未落账 ⇒ ShouldCommit = true（阳性对照：不许一刀切不写）",
                T1PersistGuard.ShouldCommit(chose));
            
            Check("T10-7 落账失败后重试：同一输入再判一次仍是 Commit（= 解释 E2 的兜底）",
                T1PersistGuard.ShouldCommit(T1PersistGuard.Decide(true, false)));

            
            var done = T1PersistGuard.Decide(playerChoseOurs: true, alreadyCommitted: true);
            Check("T10-8 已落账 ⇒ 判定 = AlreadyCommitted", done == T1CommitVerdict.AlreadyCommitted, "实得 " + done);
            Check("T10-9 已落账 ⇒ 不重复写", !T1PersistGuard.ShouldCommit(done));
            Check("T10-10 已落账且从没选过 ⇒ 也不写", !T1PersistGuard.ShouldCommit(T1PersistGuard.Decide(false, true)));

            
            string r1 = T1PersistGuard.Why(T1CommitVerdict.Commit);
            string r2 = T1PersistGuard.Why(T1CommitVerdict.AlreadyCommitted);
            string r3 = T1PersistGuard.Why(T1CommitVerdict.PlayerNeverChose);
            Check("T10-11 三种判定的理由文案互不相同（日志可判读）",
                r1 != r2 && r2 != r3 && r1 != r3, r1 + " / " + r2 + " / " + r3);
            Check("T10-12 理由文案非空",
                !string.IsNullOrEmpty(r1) && !string.IsNullOrEmpty(r2) && !string.IsNullOrEmpty(r3));
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static void T11_T1ScopeConv()
        {
            Section("T11 T1 场次维度：无关会话不触发 / 取不到身份即停 / 我们那场仍插入（T1FlowCore + 锚点扫描）");

            
            var sergeItems = new[] { "这是不可接受的。我们需要对这里的基础设施进行投资。", "我会注意的。" };

            
            var unknownId = T1Flow.ResolveScope(false, -1, 0, 0, false, 0);
            Check("T11-1 取不到会话身份 ⇒ Allows=false（★ fail-closed：宁可不插，也不插错地方）",
                !unknownId.Allows, unknownId.Describe());
            Check("T11-2 取不到会话身份 ⇒ 理由串写明 fail-closed 且可读",
                unknownId.Why.IndexOf("fail-closed", StringComparison.Ordinal) >= 0
                && unknownId.Why.IndexOf("会话身份", StringComparison.Ordinal) >= 0, unknownId.Why);
            var cUnknown = T1Flow.Classify(sergeItems, "基础设施", "", true, unknownId);
            Check("T11-3 取不到身份 ⇒ 内容命中也不动手（判 None，且留下内容明细）",
                cUnknown.Kind == T1ScreenKind.None && cUnknown.ContentKind == T1ScreenKind.Stage1,
                cUnknown.Describe());
            
            var cUnknownCtl = T1Flow.Classify(sergeItems, "基础设施", "", true,
                T1Flow.ResolveScope(true, 8, 1, 0, false, 120));
            Check("T11-4 阳性对照：同一句文本 + 认了的场次 ⇒ 判 Stage1（⇒ T11-3 的确是场次挡的）",
                cUnknownCtl.Kind == T1ScreenKind.Stage1, cUnknownCtl.Describe());

            
            Reset();
            const int SergeConv = 99;
            var dbSerge = new DialogueDatabase();
            var convSerge = new Conversation { id = SergeConv };
            
            NewEntry(convSerge, 0, 30, "Yes, sir. I will be more careful…", "0x0100000A00000001");
            NewEntry(convSerge, 1, 5, sergeItems[0], "0x0100000A00000002");
            NewEntry(convSerge, 2, 30, "Serge sighed.", "0x0100000A00000003");
            NewEntry(convSerge, 3, 10, "Serge sighed.", "0x0100000A00000004");
            LinkTo(convSerge, 1, 2);
            convSerge.nextId = 4;
            dbSerge.conversations.Add(convSerge);
            Bind(dbSerge);
            int vS, oS, nS, dS; string sampS;
            DialogueInjector.ScanT1Anchors(SergeConv, out vS, out oS, out nS, out dS, out sampS);
            Check("T11-5 锚点扫描：谢尔盖那场真的扫过（条目>0）但原版锚点 0 条",
                nS > 0 && vS == 0, "条目=" + nS + " 原版锚点=" + vS + " 库=" + dS);
            var scopeSerge = T1Flow.ResolveScope(true, SergeConv, vS, oS, false, nS);
            Check("T11-6 ★ 反例：无关会话 ⇒ Allows=false（**插到无关会话必须不触发**）",
                !scopeSerge.Allows, scopeSerge.Describe());
            var cSerge = T1Flow.Classify(sergeItems, "基础设施", "", true, scopeSerge);
            Check("T11-7 ★ 反例：谢尔盖那屏（含「基础设施」）⇒ 判 None（2026-11-27 的事故不再发生）",
                cSerge.Kind == T1ScreenKind.None, cSerge.Describe());
            Check("T11-8 ★ 反例的日志可判读：写出「内容谓词=Stage1」+「场次否决」两件事",
                cSerge.ScopeDenied && cSerge.ContentKind == T1ScreenKind.Stage1
                && cSerge.Why.IndexOf("场次否决", StringComparison.Ordinal) >= 0, cSerge.Why);

            
            
            Reset();
            var dbT1 = BuildDb(ConvId);
            var convT1 = dbT1.GetConversation(ConvId);
            var railNode = NewEntry(convT1, 9, 51,
                "", "0x010000670000059C");
            
            railNode.fields[0].value = "AddTokenStatus(\"Sordland_City_Holsord\", \"Progress_Railway\");";
            convT1.nextId = 10;
            Bind(dbT1);
            int vT, oT, nT, dT; string sampT;
            DialogueInjector.ScanT1Anchors(ConvId, out vT, out oT, out nT, out dT, out sampT);
            Check("T11-9 锚点扫描：我们那场扫到 1 条**原版**锚点、0 条自造（锚点条数按节点算，不是按库重复算）",
                vT == 1 && oT == 0, "条目=" + nT + " 原版锚点=" + vT + " 自造=" + oT + " 库=" + dT + "｜" + sampT);
            var scopeT1 = T1Flow.ResolveScope(true, ConvId, vT, oT, false, nT);
            Check("T11-10 ★ 阳性对照：我们那场 ⇒ Allows=true（靠锚点认，不靠文本猜）",
                scopeT1.Allows, scopeT1.Describe());
            var cT1 = T1Flow.Classify(new[] { "我已决定实施这一计划。", "再想想。" }, "基础设施", "", true, scopeT1);
            Check("T11-11 ★ 阳性对照：同一首项内容 ⇒ 判 Stage1（**不许把本该插入的一起挡掉**）",
                cT1.Kind == T1ScreenKind.Stage1, cT1.Describe());

            
            var tplT1 = convT1.GetDialogueEntry(0);
            var freshScope = T1Flow.ResolveScope(true, ConvId, 1, 0, false, nT);
            var ocT1 = freshScope.Allows
                ? DialogueInjector.Inject(ConvId, 0, tplT1, Specs(),
                    InjectRejoin.TextAnchorNext("谈判将于今年年中开始", 8), "t1chain")
                : null;
            Check("T11-12 ★ 阳性对照：场次通过之后，注入链仍然建成 4 条（闸门不碰注入语义）",
                ocT1 != null && ocT1.Pass() && ocT1.NodesInPrimary == 4,
                ocT1 == null ? "（场次没通过 ⇒ 没敢注入）" : ocT1.Summary);

            
            Reset();
            var dbFake = BuildDb(ConvId);
            var convFake = dbFake.GetConversation(ConvId);
            var ourTail = NewEntry(convFake, 11, 51, "", "0x4F49000000000001");     
            ourTail.fields[0].value = "AddTokenStatus(\"Sordland_City_Holsord\", \"Progress_Railway\");";
            convFake.nextId = 12;
            Bind(dbFake);
            int vF, oF, nF, dF; string sampF;
            DialogueInjector.ScanT1Anchors(ConvId, out vF, out oF, out nF, out dF, out sampF);
            Check("T11-13 锚点扫描：我方自造的同形节点被单独计数（不算原版锚点）",
                vF == 0 && oF == 1, "原版锚点=" + vF + " 自造=" + oF);
            var scopeFake = T1Flow.ResolveScope(true, ConvId, vF, oF, false, nF);
            Check("T11-14 ★ 只有自造锚点 ⇒ Allows=false（**不能自证**：否则一次插错就永久洗白那场）",
                !scopeFake.Allows && scopeFake.Why.IndexOf("0x4F49", StringComparison.Ordinal) >= 0,
                scopeFake.Describe());

            
            var scopeCred = T1Flow.ResolveScope(true, ConvId, 0, 0, true, 0);
            Check("T11-15 凭证 ⇒ Allows=true（注入成功后即认，第二屏起不必再扫）",
                scopeCred.Allows, scopeCred.Describe());
            
            Check("T11-16 阳性对照：同一会话去掉凭证且无锚点 ⇒ Allows=false（T11-15 的确是凭证起的作用）",
                !T1Flow.ResolveScope(true, ConvId, 0, 0, false, 0).Allows);

            
            var notResolved = T1Scope.NotResolved();
            Check("T11-17 未解析的场次 ⇒ Allows=false（省扫描不等于放行）", !notResolved.Allows);
            var cNoContent = T1Flow.Classify(new[] { "完全无关的一句。" }, "基础设施", "", true,
                T1Flow.ResolveScope(true, ConvId, 5, 0, false, 120));
            Check("T11-18 场次认了但内容不命中 ⇒ 仍判 None（不许因为场次对就乱插）",
                cNoContent.Kind == T1ScreenKind.None, cNoContent.Describe());

            
            var cStage2Denied = T1Flow.Classify(new[] { "H-3 高速公路项目。", "L-1 高铁项目。" },
                "基础设施", "H-3 高速公路项目。", true, T1Flow.ResolveScope(true, 99, 0, 0, false, 40));
            Check("T11-19 ★ 阶段二也一样被场次挡（两阶段共用同一道闸门）",
                cStage2Denied.Kind == T1ScreenKind.None && cStage2Denied.ContentKind == T1ScreenKind.Stage2,
                cStage2Denied.Describe());

            
            string d1 = cSerge.Describe();        
            string d2 = cNoContent.Describe();    
            Check("T11-20 三态日志可区分：场次否决的 Describe 含「场次否决」，未命中的不含",
                d1.IndexOf("场次否决", StringComparison.Ordinal) >= 0
                && d2.IndexOf("场次否决", StringComparison.Ordinal) < 0,
                "否决态=" + d1 + " ｜未命中态=" + d2);
        }


        private static void Check(string label, bool ok, string detail = "")
        {
            if (ok) { _pass++; Console.WriteLine("  ✔ " + label); }
            else
            {
                _fail++;
                Console.WriteLine("  ✘ " + label + (string.IsNullOrEmpty(detail) ? "" : "  ｜ " + detail));
            }
        }

        private static int CountId(Conversation conv, int id)
        {
            int n = 0;
            for (int i = 0; i < conv.dialogueEntries.Count; i++)
                if (conv.dialogueEntries[i].id == id) n++;
            return n;
        }

        private static bool InfosContain(string s)
        {
            for (int i = 0; i < _infos.Count; i++) if (_infos[i].IndexOf(s, StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        private static bool WarnsContain(string s)
        {
            for (int i = 0; i < _warns.Count; i++) if (_warns[i].IndexOf(s, StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        private static bool ErrorsContain(string s)
        {
            for (int i = 0; i < _errors.Count; i++) if (_errors[i].IndexOf(s, StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        private static string FirstError()
        {
            return _errors.Count == 0 ? "（无 Error）" : _errors[0];
        }
    }
}
