




















using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using Suzerain.PatchBus;

namespace T1AskTest
{
    internal static class Program
    {
        
        private const string DlgId = "0x010000000002ED5C";          

        
        private const string AskA = "0x010000000002EE14";           
        private const string AskB = "0x010000000002EE2A";           
        private const string AskADown = "0x010000000002EE1C";       
        private const string AskBDown = "0x010000000002EE23";       
        private const string Decided = "0x010000000002EF9A";        
        private const string DecidedNext = "0x01000069000001D3";    

        
        private const string HwCand = "0x010000000002EE9B";
        private const string RwCand = "0x010000000002EEA3";
        private const string HwInstr = "0x01000006000B474A";
        private const string RwInstr = "0x010000000002EF35";
        private const string LookOff = "0x01000069000001CF";
        private const string Merge = "0x010000000002EF03";
        private const string Merge2 = "0x010000000002EEEC";

        
        private const string A001 = "0x0100000B0000A001";
        private const string A002 = "0x0100000B0000A002";
        private const string A003 = "0x0100000B0000A003";
        private const string A004 = "0x0100000B0000A004";
        private const string AskOptNode = "0x0100000B0000A005";
        private const string AskSimonNode = "0x0100000B0000A006";

        
        private const string SpPlayer = "0x0100000000000593";
        private const string SpSymon = "0x0100000000000376";
        private const string SpNarrator = "0x010000000000097D";

        
        private const string InvHw = "BaseGame.Turn01_InT_Investment_Highway";
        private const string InvRw = "BaseGame.Turn01_InT_Investment_Railway";
        private const string CityLachaven = "Sordland_City_Lachaven";
        private const string CityHolsord = "Sordland_City_Holsord";
        private const string EffHw = "Progress_Highway";
        private const string EffRw = "Progress_Railway";

        
        private const string AskOptionText = "如果我们设法追加预算，能否同时启动两个项目？";
        private const string AskSimonText = "\"事实上，当然可以，但那样一来所付出的预算很可能将同我们所需的成果不匹配。\"";
        private const string AskSimonEconText = "\"这很有魄力。\"";
        private const string AskOptionTextEn = "If we were to find the additional budget, could both projects be launched at once?";
        private const string AskSimonTextEn = "“In fact, yes, of course. But the budget we would commit would very likely not match the results we need.”";

        
        private const string Stage1Label = "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。";

        private const string AskAText = "H-3 高速公路项目。";
        private const string AskBText = "L-1 高速铁路项目。";
        private const string DecidedText = "\"我已经决定了。\"";
        private const string MergeText = "\"谈判将于今年年中开始。您可以将合同授予您选择的公司。\"";
        private const string Merge2Text = "\"我们估计，如果每一步都能顺利进行，工程将在两年内完成。\"";
        private const string HwCandText = "\"我已决定实施 H-3 公路项目，以改善贫困地区的基础设施。\"";
        private const string RwCandText = "\"我已决定实施 L-1 高铁项目，以改善我们最具生产力的城市之间的连接。\"";

        private static int _pass, _fail;
        private static readonly StringBuilder R = new StringBuilder();
        private static readonly ManualLogSource Log = new ManualLogSource();

        private static int Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            Oikonomia.L10n.Lang = "zh";                 

            R.AppendLine("═══ T1 阶段二（追加预算提问）· 序列装置 ═══");
            R.AppendLine("  参数（原样）: [" + string.Join(", ", args) + "]");
            R.AppendLine("  被测源码    : T1Both4Core.cs + T1Both4.cs + T1Narrative4Core.cs（Compile Include，非副本）");
            R.AppendLine("  替身        : T1BothRewriteTest/Fakes.cs（4.0.0 形状，真的走图）+ T1Both4Test/Stubs.cs");
            R.AppendLine("  安装器形态  : " + (InstallArity() == 6 ? "6 参（**阶段二恢复之前**：除了 [T1] 那三个什么都没有）"
                                                              : "12 参（含 [T1Ask] 六个委托）"));
            R.AppendLine();

            
            R.AppendLine("P 装置自证");
            PatchBus.Reset(); Log.Lines.Clear();
            bool installed = Install(true);
            Check("P1.开关=true ⇒ 装上 + 三个具体 handler 各订一条（共 3 条）",
                  installed && Oikonomia.T1Both4.Installed && PatchBus.Subs.Count == 3,
                  "Installed=" + Oikonomia.T1Both4.Installed + "｜subs=" + PatchBus.Subs.Count);
            var sub = FindSub("ConversationHandler");

            
            R.AppendLine();
            R.AppendLine("A 阶段二（「先听哪个」屏）：屏上多一项 + 新节点");
            var f = BuildAskMenu(); Log.Lines.Clear();
            int nodesBefore = NodeCount();
            Dispatch(sub, f.Handler, f.Responses);

            int c1 = f.G.Choices.Count, p1 = f.G.InstructionPaths.Count, s1 = f.G._positions.Count;
            R.AppendLine("    · 注入后表长：Choices=" + c1 + " InstructionPaths=" + p1 + " _positions=" + s1
                         + "｜AllNodes " + nodesBefore + " → " + NodeCount());
            R.AppendLine("    · 注入日志  ：" + OneLine(Log.Find("[t1v4][inject]")));
            R.AppendLine("    · 节点日志  ：" + OneLine(Log.Find("[t1v4][narr]")));

            Check("A1.屏上 2 → **3** 项（第三项就是那个提问）", c1 == 3, "Choices=" + c1);
            Check("A2.两张平行表同步到 3（不破坏 I2 不变量）", p1 == 3 && s1 == 3,
                  "InstructionPaths=" + p1 + " _positions=" + s1);

            string thirdId = null, thirdText = null; int thirdIndex = -1;
            if (c1 > 0) { var last = f.G.Choices.get_Item(c1 - 1); thirdId = last.NodeId; thirdText = last.MenuText; thirdIndex = last.Index; }
            Check("A3.第三项 NodeId = 我们造的提问节点 0x…A005（既不是阶段一的 A001、也不是原版那两项）",
                  thirdId == AskOptNode && thirdId != A001 && thirdId != AskA && thirdId != AskB,
                  "NodeId=" + (thirdId ?? "null"));
            Check("A4.第三项文案 = [T1Ask] Option 默认值 + Index=2",
                  thirdText == AskOptionText && thirdIndex == 2,
                  "MenuText=\"" + (thirdText ?? "null") + "\" Index=" + thirdIndex);

            var optNode = Node(AskOptNode) as FlowDialogueFragmentData;
            var simonNode = Node(AskSimonNode) as FlowDialogueFragmentData;
            Check("A5.AllNodes 里多了 **2** 个新节点（A005 + A006），都是 FlowDialogueFragmentData",
                  optNode != null && simonNode != null && NodeCount() - nodesBefore == 2,
                  "AllNodes +" + (NodeCount() - nodesBefore)
                  + "｜A005=" + (optNode == null ? "null" : "有") + " A006=" + (simonNode == null ? "null" : "有"));
            Check("A6.提问节点说话人=玩家 0x…0593，Text 是带引号的提问句",
                  optNode != null && optNode.Speaker == SpPlayer
                  && optNode.Text == "\"" + AskOptionText + "\"",
                  optNode == null ? "节点不存在" : ("speaker=" + optNode.Speaker + " text=" + OneLine(optNode.Text)));
            Check("A7.西蒙节点说话人=0x…0376，Text = [T1Ask] Simon 默认值（非经济档 ⇒ 只用原句）",
                  simonNode != null && simonNode.Speaker == SpSymon && simonNode.Text == AskSimonText,
                  simonNode == null ? "节点不存在" : ("speaker=" + simonNode.Speaker + " text=" + OneLine(simonNode.Text)));
            Check("A8.链闭合：A005 → A006 → **原版**「我已经决定了。」0x…2EF9A",
                  FirstNext(optNode) == AskSimonNode && FirstNext(simonNode) == Decided,
                  "A005.Next=" + FirstNext(optNode) + "  A006.Next=" + FirstNext(simonNode));
            Check("A9.日志有阶段二那一行（`[t1v4][narr] ✔ 阶段二`）",
                  Log.Has("[t1v4][narr] ✔ 阶段二"), "日志=" + OneLine(Log.Find("[t1v4][narr]")));
            Check("A10.补了反向索引：AddReverseLinks 收到这两个新节点",
                  f.Runner.ReverseLinksIds.Count == 2
                  && f.Runner.ReverseLinksIds.Contains(AskOptNode) && f.Runner.ReverseLinksIds.Contains(AskSimonNode),
                  "ids=[" + string.Join(",", f.Runner.ReverseLinksIds.ToArray()) + "]");

            
            R.AppendLine();
            R.AppendLine("B 点第三项：玩家提问 → 西蒙答一句 → 原版「我已经决定了。」（不写任何变量）");
            f.Runner.ChooseOption(2);
            R.AppendLine("    · LastClick=" + f.Runner.LastClick + "（" + (f.Runner.LastClickWhy ?? "?") + "）");
            R.AppendLine("    · 走过的节点：" + string.Join(" → ", f.Runner.Walk.ToArray()));
            for (int i = 0; i < f.Runner.Lines.Count; i++)
            {
                var l = f.Runner.Lines[i];
                R.AppendLine("        [" + i + "] node=" + l.NodeId + " speaker=" + l.Speaker + " text=" + OneLine(l.Text));
            }
            R.AppendLine("    · 变量：" + VeinsLua.FmtVars() + "｜AddTokenStatus：" + VeinsLua.FmtTokenCalls());
            R.AppendLine("    · 撞到的下一个菜单节点：" + (f.Runner.MenuReached ?? "null"));

            Check("B1.点击过了 ChooseOption 的全部闸门（LastClick=0）", f.Runner.LastClick == 0,
                  "LastClick=" + f.Runner.LastClick + "｜" + (f.Runner.LastClickWhy ?? "?"));
            Check("B2.点击时没有未解析的 crossed id", f.Runner.UnresolvedCrossed.Count == 0,
                  "UnresolvedCrossed=" + string.Join(", ", f.Runner.UnresolvedCrossed.ToArray()));
            Check("B3.走图全程没有「节点不存在」（两个新节点真的进图了）", f.Runner.Missing.Count == 0,
                  "Missing=" + string.Join(", ", f.Runner.Missing.ToArray()));
            Check("B4.crossed 是**空表**（阶段二只问一句：不写投资旗/Journal 旗）",
                  f.G.InstructionPaths.Count == 3 && f.G.InstructionPaths.get_Item(2).Count == 0,
                  "crossed.Count=" + (f.G.InstructionPaths.Count > 2 ? f.G.InstructionPaths.get_Item(2).Count : -1));

            var ln = f.Runner.Lines;
            Check("B5.第 1 行 = 玩家问的那句（A005）",
                  ln.Count > 0 && ln[0].NodeId == AskOptNode && ln[0].Speaker == SpPlayer
                  && ln[0].Text == "\"" + AskOptionText + "\"",
                  ln.Count == 0 ? "没有任何台词" : ("node=" + ln[0].NodeId + " speaker=" + ln[0].Speaker + " text=" + OneLine(ln[0].Text)));
            Check("B6.第 2 行 = **西蒙**的回答（A006，说话人 0x…0376）",
                  ln.Count > 1 && ln[1].NodeId == AskSimonNode && ln[1].Speaker == SpSymon
                  && ln[1].Text == AskSimonText,
                  ln.Count > 1 ? ("node=" + ln[1].NodeId + " speaker=" + ln[1].Speaker + " text=" + OneLine(ln[1].Text)) : "台词不足");
            Check("B7.直接落到原版「我已经决定了。」0x…2EF9A（不再去听优点那几步）",
                  f.Runner.MenuReached == Decided,
                  "MenuReached=" + (f.Runner.MenuReached ?? "null"));
            Check("B8.走图 = [A005, A006, 2EF9A]（没有夹别的节点）",
                  f.Runner.Walk.Count == 3 && f.Runner.Walk[0] == AskOptNode
                  && f.Runner.Walk[1] == AskSimonNode && f.Runner.Walk[2] == Decided,
                  "Walk=" + string.Join(" → ", f.Runner.Walk.ToArray()));
            Check("B9.什么变量都没写（投资旗/Journal 旗都没有）+ 没有 AddTokenStatus",
                  VeinsLua.Vars.Count == 0 && VeinsLua.TokenStatusCalls.Count == 0
                  && !VeinsLua.Get(InvHw) && !VeinsLua.Get(InvRw),
                  "vars={" + VeinsLua.FmtVars() + "} tokens=" + VeinsLua.FmtTokenCalls());

            
            R.AppendLine();
            R.AppendLine("C 幂等 / 读档重进");
            var f1 = BuildAskMenu(); Log.Lines.Clear();
            Dispatch(sub, f1.Handler, f1.Responses);
            int n1 = NodeCount();
            Dispatch(sub, f1.Handler, f1.Responses);
            Check("C1.同一张表连调两次 ⇒ 仍是 3 条，AllNodes 也不再重复插节点",
                  f1.G.Choices.Count == 3 && NodeCount() == n1,
                  "Choices=" + f1.G.Choices.Count + "｜AllNodes " + n1 + " → " + NodeCount()
                  + "｜日志=" + OneLine(Log.Find("ALREADY")));

            BuildAskMenu();                 
            BuildGraph();                   
            var f3 = BuildAskMenuOnExistingGraph(); Log.Lines.Clear();
            Dispatch(sub, f3.Handler, f3.Responses);
            f3.Runner.ChooseOption(2);
            Check("C2.AllNodes 被重建后重新进那一屏 ⇒ 新节点重新注册、第三项照样能走完",
                  f3.G.Choices.Count == 3 && f3.Runner.LastClick == 0 && f3.Runner.MenuReached == Decided
                  && Node(AskOptNode) != null && Node(AskSimonNode) != null,
                  "Choices=" + f3.G.Choices.Count + " LastClick=" + f3.Runner.LastClick
                  + " MenuReached=" + (f3.Runner.MenuReached ?? "null"));

            
            R.AppendLine();
            R.AppendLine("D fail-closed（造不出来 ⇒ 不追加）与 cfg");

            
            BuildGraph();
            VeinsRuntimeManager.AllNodes.Remove(Decided);
            var fD1 = BuildAskMenuOnExistingGraph(); Log.Lines.Clear();
            int nD1 = NodeCount();
            Dispatch(sub, fD1.Handler, fD1.Responses);
            Check("D1.接回节点 2EF9A 不在 AllNodes ⇒ 不追加（仍 2 项）、一个新节点都不插、日志写明放弃",
                  fD1.G.Choices.Count == 2 && NodeCount() == nD1 && Log.Has("放弃写入"),
                  "Choices=" + fD1.G.Choices.Count + "｜AllNodes " + nD1 + " → " + NodeCount()
                  + "｜日志=" + OneLine(Log.Find("放弃写入")));

            
            Install(true, askEnabled: false);
            var fD2 = BuildAskMenu(); Log.Lines.Clear();
            int nD2 = NodeCount();
            Dispatch(sub, fD2.Handler, fD2.Responses);
            bool askOff = fD2.G.Choices.Count == 2 && NodeCount() == nD2;
            var fD2b = BuildStage1Menu(); Log.Lines.Clear();
            Dispatch(sub, fD2b.Handler, fD2b.Responses);
            Check("D2.[T1Ask] Enabled=false ⇒ 阶段二不追加（零副作用）；阶段一那一屏**照常** 3 项",
                  askOff && fD2b.G.Choices.Count == 3,
                  "阶段二 Choices=" + fD2.G.Choices.Count + "｜阶段一 Choices=" + fD2b.G.Choices.Count
                  + "｜日志=" + OneLine(Log.Find("T1Ask")));

            
            Install(true, askSimon: "");
            var fD3 = BuildAskMenu(); Log.Lines.Clear();
            int nD3 = NodeCount();
            Dispatch(sub, fD3.Handler, fD3.Responses);
            Check("D3.[T1Ask] Simon 为空 ⇒ 不追加（仍 2 项）、不留半截节点",
                  fD3.G.Choices.Count == 2 && NodeCount() == nD3 && Log.Has("放弃写入"),
                  "Choices=" + fD3.G.Choices.Count + "｜AllNodes " + nD3 + " → " + NodeCount()
                  + "｜日志=" + OneLine(Log.Find("放弃写入")));

            
            Install(true, askEconomy: true, askGap: 1);
            var fD4 = BuildAskMenu(); Log.Lines.Clear();
            Dispatch(sub, fD4.Handler, fD4.Responses);
            var simonD4 = Node(AskSimonNode) as FlowDialogueFragmentData;
            string wantEcon1 = AskSimonEconText + "\n\n" + AskSimonText;
            Check("D4.学过经济学（gap=1）⇒ 西蒙那句 = SimonEcon + 1 个空行 + 原句（3.x 同一拼法）",
                  simonD4 != null && simonD4.Text == wantEcon1,
                  simonD4 == null ? "节点不存在" : ("len=" + simonD4.Text.Length + " text=" + OneLine(simonD4.Text)));
            Check("D4b.日志说明了为什么这句不一样（`经济学 …=true` / 前置…空行…）",
                  Log.Has("经济学") && Log.Has("前置"), "日志=" + OneLine(Log.Find("经济学")));

            
            Install(true, askEconomy: true, askGap: 9);
            var fD5 = BuildAskMenu(); Dispatch(sub, fD5.Handler, fD5.Responses);
            var simonD5 = Node(AskSimonNode) as FlowDialogueFragmentData;
            Check("D5.SimonEconGap=9 ⇒ 钳到 3（SimonEcon + 1 换行 + 3 空行 + 原句）",
                  simonD5 != null && simonD5.Text == AskSimonEconText + "\n" + "\n\n\n" + AskSimonText,
                  simonD5 == null ? "节点不存在" : OneLine(simonD5.Text));

            Install(true, askEconomy: true, askGap: 0);
            var fD6 = BuildAskMenu(); Dispatch(sub, fD6.Handler, fD6.Responses);
            var simonD6 = Node(AskSimonNode) as FlowDialogueFragmentData;
            Check("D6.SimonEconGap=0 ⇒ 不垫空行（SimonEcon + 1 换行 + 原句）",
                  simonD6 != null && simonD6.Text == AskSimonEconText + "\n" + AskSimonText,
                  simonD6 == null ? "节点不存在" : OneLine(simonD6.Text));

            
            Install(true, askOption: "能不能两个都上？", askSimon: "可以，但钱不够。");
            var fD7 = BuildAskMenu(); Dispatch(sub, fD7.Handler, fD7.Responses);
            var optD7 = Node(AskOptNode) as FlowDialogueFragmentData;
            var simonD7 = Node(AskSimonNode) as FlowDialogueFragmentData;
            Check("D7.自定义 [T1Ask] Option/Simon ⇒ 原样采用（菜单=原句；玩家台词=加引号的对白；西蒙=原句）",
                  fD7.G.Choices.Count == 3 && fD7.G.Choices.get_Item(2).MenuText == "能不能两个都上？"
                  && optD7 != null && optD7.Text == "\"能不能两个都上？\""
                  && simonD7 != null && simonD7.Text == "可以，但钱不够。",
                  "menu=\"" + (fD7.G.Choices.Count > 2 ? fD7.G.Choices.get_Item(2).MenuText : "null") + "\"");

            
            R.AppendLine();
            R.AppendLine("E 阶段一（决策屏）不回归");
            Install(true);
            var fE = BuildStage1Menu(); Log.Lines.Clear();
            Dispatch(sub, fE.Handler, fE.Responses);
            Check("E1.阶段一那一屏照旧 2 → 3 项，第三项 NodeId = 0x…A001（阶段一自己的候选）",
                  fE.G.Choices.Count == 3 && fE.G.Choices.get_Item(2).NodeId == A001,
                  "Choices=" + fE.G.Choices.Count
                  + " 第三项=" + (fE.G.Choices.Count > 2 ? fE.G.Choices.get_Item(2).NodeId : "null"));
            Check("E2.阶段一的 crossed 仍是两条指令 id（派生成功）",
                  fE.G.InstructionPaths.Count == 3 && fE.G.InstructionPaths.get_Item(2).Count == 2,
                  "crossed=" + fE.G.InstructionPaths.get_Item(2).Count);
            fE.Runner.ChooseOption(2);
            Check("E3.阶段一点第三项：两条开工旗 true + 两座城市各挂一条施工状态",
                  fE.Runner.LastClick == 0 && VeinsLua.Get(InvHw) && VeinsLua.Get(InvRw)
                  && VeinsLua.CallsOf(CityLachaven, EffHw) == 1 && VeinsLua.CallsOf(CityHolsord, EffRw) == 1,
                  "LastClick=" + fE.Runner.LastClick + " HW=" + VeinsLua.Get(InvHw) + " RW=" + VeinsLua.Get(InvRw)
                  + " tokens=" + VeinsLua.FmtTokenCalls());
            Check("E4.阶段一叙事照旧从旁白开始（0x…A001）且汇合回原版 2EF03 / 2EEEC",
                  fE.Runner.Lines.Count >= 3 && fE.Runner.Lines[0].NodeId == A001
                  && fE.Runner.Lines[0].Speaker == SpNarrator
                  && fE.Runner.Lines[1].NodeId == A003 && fE.Runner.Lines[2].NodeId == A004,
                  "lines=" + fE.Runner.Lines.Count);
            Check("E5.阶段一那一屏没有被塞进阶段二的节点（A005/A006 不在 AllNodes）",
                  Node(AskOptNode) == null && Node(AskSimonNode) == null,
                  "A005=" + (Node(AskOptNode) == null ? "无" : "有") + " A006=" + (Node(AskSimonNode) == null ? "无" : "有"));

            
            var fF = BuildMenu(new[] { "0x0100000000AAAAAA", "0x0100000000BBBBBB" }, new[] { "选项甲", "选项乙" });
            Log.Lines.Clear();
            int nF = NodeCount();
            Dispatch(sub, fF.Handler, fF.Responses);
            Check("F1.不是那一屏 ⇒ 一条都不加，AllNodes 不动（精确 id 白名单）",
                  fF.G.Choices.Count == 2 && NodeCount() == nF,
                  "Choices=" + fF.G.Choices.Count + "｜AllNodes " + nF + " → " + NodeCount());

            
            R.AppendLine();
            R.AppendLine("G 文案本地化（L10n.T）");
            Oikonomia.L10n.Lang = "en";
            Install(true);
            var fG = BuildAskMenu(); Dispatch(sub, fG.Handler, fG.Responses);
            string menuEn = fG.G.Choices.Count > 2 ? fG.G.Choices.get_Item(2).MenuText : null;
            var simonG = Node(AskSimonNode) as FlowDialogueFragmentData;
            Check("G1.Lang=en ⇒ 默认文案出英文（菜单 + 西蒙句）",
                  menuEn == AskOptionTextEn && simonG != null && simonG.Text == AskSimonTextEn,
                  "menu=" + OneLine(menuEn) + "｜simon=" + OneLine(simonG == null ? null : simonG.Text));
            Install(true, askOption: "自定义提问", askSimon: "自定义回答");
            var fG2 = BuildAskMenu(); Dispatch(sub, fG2.Handler, fG2.Responses);
            Check("G2.Lang=en 但玩家自定义了文案 ⇒ **原样放行**（不替玩家翻译）",
                  fG2.G.Choices.Count == 3 && fG2.G.Choices.get_Item(2).MenuText == "自定义提问"
                  && Node(AskSimonNode) != null && ((FlowDialogueFragmentData)Node(AskSimonNode)).Text == "自定义回答",
                  "menu=" + OneLine(fG2.G.Choices.Count > 2 ? fG2.G.Choices.get_Item(2).MenuText : null));
            Oikonomia.L10n.Lang = "zh";

            
            Console.WriteLine(R.ToString());
            bool ok = _fail == 0;
            Console.WriteLine("  说明：本装置只证明「生产源码在 4.0.0 形状的图上行为正确」。");
            Console.WriteLine("        真机上的渲染行数 / 实际调用者 / Lua 落值 ⇒ 见报告的人类一分钟判据。");
            Console.WriteLine("═══ 结果：" + (ok ? _pass + "/" + (_pass + _fail) + " 全部通过 ✓"
                                              : (_pass + "/" + (_pass + _fail) + " ✘（fail=" + _fail + "）")) + " ═══");
            Console.WriteLine("=== SUMMARY pass=" + _pass + " fail=" + _fail + " ===");
            return ok ? 0 : 1;
        }

        
        
        

        
        private static int InstallArity()
        {
            foreach (var m in typeof(Oikonomia.T1Both4).GetMethods(
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (m.Name != "Install") continue;
                int n = m.GetParameters().Length;
                if (n == 6) return 6;
                if (n == 12) return 12;
            }
            return -1;
        }

        



        private static bool Install(bool enabled, bool askEnabled = true, string askOption = null,
            string askSimon = null, string askSimonEcon = null, int askGap = 1, bool askEconomy = false)
        {
            var h = new HarmonyLib.Harmony("T1AskTest");
            Oikonomia.T1Both4.Uninstall();
            var t = typeof(Oikonomia.T1Both4);
            MethodInfo m6 = null, m12 = null;
            foreach (var mm in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (mm.Name != "Install") continue;
                int n = mm.GetParameters().Length;
                if (n == 6) m6 = mm;
                else if (n == 12) m12 = mm;
            }
            if (m12 != null)
            {
                m12.Invoke(null, new object[]
                {
                    h, t.Assembly, Log,
                    (Func<bool>)(() => enabled),
                    (Func<string>)(() => Stage1Label),
                    (Func<string>)(() => Oikonomia.T14.EngineMode),
                    (Func<bool>)(() => askEnabled),
                    (Func<string>)(() => askOption ?? AskOptionText),
                    (Func<string>)(() => askSimon ?? AskSimonText),
                    (Func<string>)(() => askSimonEcon ?? AskSimonEconText),
                    (Func<int>)(() => askGap),
                    (Func<bool>)(() => askEconomy),
                });
            }
            else if (m6 != null)
            {
                m6.Invoke(null, new object[]
                {
                    h, t.Assembly, Log,
                    (Func<bool>)(() => enabled),
                    (Func<string>)(() => Stage1Label),
                    (Func<string>)(() => Oikonomia.T14.EngineMode),
                });
            }
            return Oikonomia.T1Both4.Installed;
        }

        private sealed class Fixture
        {
            public FlowRunner Runner;
            public FlowRunner.GatheredChoices G;
            public ConversationHandler Handler;
            public Il2CppSystem.Collections.Generic.List<Choice> Responses;
        }

        private static FlowNodeData Node(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var all = VeinsRuntimeManager.AllNodes;
            if (all == null || !all.ContainsKey(id)) return null;
            return all.get_Item(id);
        }

        private static int NodeCount()
        {
            var all = VeinsRuntimeManager.AllNodes;
            return all == null ? -1 : all.Count;
        }

        private static string FirstNext(FlowNodeData n)
        {
            if (n == null || n.OutputPins == null || n.OutputPins.Count == 0) return null;
            var pin = n.OutputPins.get_Item(0);
            if (pin == null || pin.NextNodeIds == null || pin.NextNodeIds.Count == 0) return null;
            return pin.NextNodeIds.get_Item(0);
        }

        



        private static void BuildGraph()
        {
            VeinsRuntimeManager.Reset();
            VeinsLua.Reset();
            var all = VeinsRuntimeManager.AllNodes;

            
            Put(all, Frag(AskA, "\"" + AskAText + "\"", "\"" + AskAText + "\"", SpPlayer, DlgId, new[] { AskADown }));
            Put(all, Frag(AskB, "\"" + AskBText + "\"", "\"" + AskBText + "\"", SpPlayer, DlgId, new[] { AskBDown }));
            Put(all, Frag(AskADown, "\"H-3 项目旨在改善阿格兰地区的公路网。\"", "", SpSymon, DlgId, new string[0]));
            Put(all, Frag(AskBDown, "\"您的前任阿方索未能兑现这一竞选承诺。\"", "", SpSymon, DlgId, new string[0]));

            
            Put(all, Frag(Decided, DecidedText, DecidedText, SpPlayer, DlgId, new[] { DecidedNext }));
            Put(all, Inst(DecidedNext, "LookAt(\"Sordland_City_Lachaven\");", DlgId, new string[0]));

            
            Put(all, Frag(HwCand, HwCandText, HwCandText, SpPlayer, DlgId, new[] { HwInstr }));
            Put(all, Frag(RwCand, RwCandText, RwCandText, SpPlayer, DlgId, new[] { RwInstr }));
            Put(all, Inst(HwInstr, InvHw + " = true", DlgId, new[] { LookOff }));
            Put(all, Inst(RwInstr, InvRw + " = true", DlgId, new[] { LookOff }));
            Put(all, Inst(LookOff, "LookAtModeOff();", DlgId, new[] { Merge }));
            Put(all, Frag(Merge, MergeText, "", SpSymon, DlgId, new[] { Merge2 }));
            Put(all, Frag(Merge2, Merge2Text, "", SpSymon, DlgId, new string[0]));
        }

        private static void Put(Il2CppSystem.Collections.Generic.Dictionary<string, FlowNodeData> all, FlowNodeData n)
        {
            if (all.ContainsKey(n.Id)) all.set_Item(n.Id, n);
            else all.Add(n.Id, n);
        }

        private static FlowDialogueFragmentData Frag(string id, string text, string menuText, string speaker,
            string parent, string[] next)
        {
            return new FlowDialogueFragmentData
            {
                Id = id, Parent = parent, Text = text, MenuText = menuText, Speaker = speaker,
                Position = new FlowNodeData.FlowPosition { x = 19000f, y = 1700f },
                Size = new FlowNodeData.FlowSize { w = 225f, h = 200f },
                ZIndex = 2f,
                OutputPins = Pins(next),
            };
        }

        private static FlowInstructionData Inst(string id, string expr, string parent, string[] next)
        {
            return new FlowInstructionData
            {
                Id = id, Parent = parent, Expression = expr, DisplayName = expr,
                Position = new FlowNodeData.FlowPosition { x = 26000f, y = 1500f },
                Size = new FlowNodeData.FlowSize { w = 225f, h = 100f },
                ZIndex = 214f,
                OutputPins = Pins(next),
            };
        }

        private static Il2CppSystem.Collections.Generic.List<FlowNodeData.FlowOutputPin> Pins(string[] nextIds)
        {
            var next = new Il2CppSystem.Collections.Generic.List<string>();
            if (nextIds != null) for (int i = 0; i < nextIds.Length; i++) next.Add(nextIds[i]);
            var pin = new FlowNodeData.FlowOutputPin { NextNodeIds = next };
            var pins = new Il2CppSystem.Collections.Generic.List<FlowNodeData.FlowOutputPin>();
            pins.Add(pin);
            return pins;
        }

        

        
        private static Fixture BuildAskMenu()
        {
            BuildGraph();
            return BuildAskMenuOnExistingGraph();
        }

        private static Fixture BuildAskMenuOnExistingGraph()
        {
            return BuildMenuOnExistingGraph(new[] { AskA, AskB });
        }

        
        private static Fixture BuildStage1Menu()
        {
            BuildGraph();
            return BuildMenuOnExistingGraph(new[] { HwCand, RwCand });
        }

        private static Fixture BuildMenuOnExistingGraph(string[] candidateIds)
        {
            var all = VeinsRuntimeManager.AllNodes;
            var g = new FlowRunner.GatheredChoices();
            var runner = new FlowRunner { _pendingChoices = g, _isRunning = true };
            runner._allNodes = all;                      
            VeinsRuntimeManager._runner = runner;
            for (int i = 0; i < candidateIds.Length; i++)
            {
                var frag = (FlowDialogueFragmentData)all.get_Item(candidateIds[i]);
                g.Add(frag, frag.MenuText, new Il2CppSystem.Collections.Generic.List<string>());
            }
            return new Fixture
            {
                Runner = runner, G = g,
                Handler = new ConversationHandler(),
                Responses = g.Choices,                    
            };
        }

        
        private static Fixture BuildMenu(string[] candidateIds, string[] candidateTexts)
        {
            BuildGraph();
            var g = new FlowRunner.GatheredChoices();
            var runner = new FlowRunner { _pendingChoices = g, _isRunning = true };
            runner._allNodes = VeinsRuntimeManager.AllNodes;
            VeinsRuntimeManager._runner = runner;
            for (int i = 0; i < candidateIds.Length; i++)
            {
                var frag = new FlowDialogueFragmentData
                {
                    Id = candidateIds[i], Parent = DlgId, Text = candidateTexts[i], MenuText = candidateTexts[i],
                    Speaker = SpPlayer, Position = new FlowNodeData.FlowPosition { x = 0f, y = 0f },
                };
                g.Add(frag, candidateTexts[i], new Il2CppSystem.Collections.Generic.List<string>());
            }
            return new Fixture
            {
                Runner = runner, G = g,
                Handler = new ConversationHandler(),
                Responses = g.Choices,
            };
        }

        
        private static void Dispatch(PatchBus.Rec sub, object handler, object responses)
        {
            if (sub == null || sub.Callback == null)
            {
                R.AppendLine("    · ⚠ 没有任何订阅可派发（钩子没挂上）⇒ 引擎侧一行都不会变");
                return;
            }
            var ctx = new PatchContext { Instance = handler, Args = new object[] { responses }, Result = null };
            sub.Callback(ctx);
        }

        private static PatchBus.Rec FindSub(string typeName)
        {
            for (int i = 0; i < PatchBus.Subs.Count; i++)
            {
                var r = PatchBus.Subs[i];
                if (r.Target != null && r.Target.DeclaringType != null
                    && r.Target.DeclaringType.Name == typeName) return r;
            }
            return null;
        }

        
        private static void Check(string name, bool ok, string detail)
        {
            if (ok) { _pass++; R.AppendLine("  [PASS] " + name + "｜" + detail); }
            else { _fail++; R.AppendLine("  [FAIL] " + name + "｜" + detail); }
        }

        private static string OneLine(string s)
            => s == null ? "（没有）" : (s.Length > 240 ? s.Substring(0, 240) + "…" : s);
    }
}
