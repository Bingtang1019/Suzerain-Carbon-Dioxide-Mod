


















using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using Suzerain.PatchBus;

namespace T1BothRewriteTest
{
    internal static class Program
    {
        
        private const string DlgId = "0x010000000002ED5C";        
        private const string DecId = "0x01000004000090F5";        
        private const string HwCand = "0x010000000002EE9B";       
        private const string RwCand = "0x010000000002EEA3";       
        private const string HwInstr = "0x01000006000B474A";      
        private const string RwInstr = "0x010000000002EF35";      
        private const string LookHw = "0x01000069000001D9";       
        private const string LookRw = "0x01000069000001DD";       
        private const string JnlHw = "0x0100000600035043";        
        private const string JnlRw = "0x0100000600035047";        
        private const string LineHw = "0x010000000002F2CA";       
        private const string LineRw = "0x010000000002F2D1";       
        private const string TokHw = "0x0100006700000598";        
        private const string TokRw = "0x010000670000059C";        
        private const string LookOff = "0x01000069000001CF";      
        private const string Merge = "0x010000000002EF03";        
        private const string Merge2 = "0x010000000002EEEC";       
        private const string EndA = "0x010000000002EEF3";         
        private const string EndB = "0x010000000002EEFB";         

        
        private const string SpNarrator = "0x010000000000097D";   
        private const string SpLileas = "0x01000000000007C1";     
        private const string SpGus = "0x0100000000003A09";        
        private const string SpSymon = "0x0100000000000376";      
        private const string SpPlayer = "0x0100000000000593";     

        
        private const string InvHw = "BaseGame.Turn01_InT_Investment_Highway";
        private const string InvRw = "BaseGame.Turn01_InT_Investment_Railway";
        private const string JnlHwVar = "BaseGameSupport.Journal_Turn01_PickedHighway";
        private const string JnlRwVar = "BaseGameSupport.Journal_Turn01_PickedRailway";

        private const string CityLachaven = "Sordland_City_Lachaven";
        private const string CityHolsord = "Sordland_City_Holsord";
        private const string EffHw = "Progress_Highway";
        private const string EffRw = "Progress_Railway";

        
        private const string NarrCand = "0x0100000B0000A001";
        private const string NarrEff = "0x0100000B0000A002";
        private const string NarrLileas = "0x0100000B0000A003";
        private const string NarrGus = "0x0100000B0000A004";

        private const string Label = "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。";
        private const string HwCandText = "我已决定实施 H-3 公路项目，以改善贫困地区的基础设施。";
        private const string RwCandText = "我已决定实施 L-1 高铁项目，以改善我们最具生产力的城市之间的连接。";
        private const string LineHwText = "\"感谢上帝，我就知道你会明白事理的。\"";
        private const string LineRwText = "\"正确的选择，总统先生。\"";
        private const string MergeText = "\"谈判将于今年年中开始。您可以将合同授予您选择的公司。\"";
        private const string Merge2Text = "\"我们估计，如果每一步都能顺利进行，工程将在两年内完成。\"";

        private static int _pass, _fail;
        private static readonly StringBuilder R = new StringBuilder();
        private static readonly ManualLogSource Log = new ManualLogSource();

        private static int Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);

            R.AppendLine("═══ T1 双选 · B 方案（运行期自造叙事节点）序列装置 ═══");
            R.AppendLine("  参数（原样）: [" + string.Join(", ", args) + "]");
            R.AppendLine("  被测源码    : src/Oikonomia/T1Both4Core.cs + T1Both4.cs（Compile Include，非副本）");
            R.AppendLine("  替身        : tests/T1BothRewriteTest/Fakes.cs（按 interop 元数据捏的 4.0.0 形状，走图）");
            R.AppendLine();

            
            R.AppendLine("P 安装自证");
            Log.Lines.Clear();
            PatchBus.Reset();
            bool installed = Install(true);
            Check("P1.开关=true ⇒ 装上", installed && Oikonomia.T1Both4.Installed,
                  "Installed=" + Oikonomia.T1Both4.Installed + "｜subs=" + PatchBus.Subs.Count);
            Check("P2.三个具体 handler 各订阅 1 条（共 3 条）", PatchBus.Subs.Count == 3, "subs=" + PatchBus.Subs.Count);
            R.AppendLine("    · 安装日志：" + OneLine(Log.Find("[t1v4][install]")));
            R.AppendLine();

            var sub = FindSub("ConversationHandler");

            
            R.AppendLine("A 注入面：第三项是什么");
            var f = BuildT1Menu();
            Log.Lines.Clear();
            int nodesBefore = NodeCount();
            Dispatch(sub, f.Handler, f.Responses);

            int c1 = f.G.Choices.Count, p1 = f.G.InstructionPaths.Count, s1 = f.G._positions.Count;
            R.AppendLine("    · 注入后表长：Choices=" + c1 + " InstructionPaths=" + p1 + " _positions=" + s1
                         + "｜AllNodes " + nodesBefore + " → " + NodeCount());
            R.AppendLine("    · 注入日志  ：" + OneLine(Log.Find("[t1v4][inject]")));

            Check("A1.候选表 2 → 3", c1 == 3, "Choices=" + c1);
            Check("A2.两张平行表同步到 3", p1 == 3 && s1 == 3, "InstructionPaths=" + p1 + " _positions=" + s1);

            string thirdId = null, thirdText = null;
            int thirdIndex = -1;
            if (c1 > 0)
            {
                var last = f.G.Choices.get_Item(c1 - 1);
                thirdId = last.NodeId; thirdText = last.MenuText; thirdIndex = last.Index;
            }
            Check("A3.第三项的 NodeId 不再复用 H-3/L-1 候选（复用就是「只走 H-3 分支」的根因）",
                  thirdId != HwCand && thirdId != RwCand && !string.IsNullOrEmpty(thirdId),
                  "NodeId=" + (thirdId ?? "null"));
            Check("A4.第三项文案 + Index=2",
                  thirdText == Label && thirdIndex == 2,
                  "MenuText=\"" + (thirdText ?? "null") + "\" Index=" + thirdIndex);

            var thirdNode = Node(thirdId) as FlowDialogueFragmentData;
            Check("A5.第三项的 NodeId 在 AllNodes 里注册成 FlowDialogueFragmentData",
                  thirdNode != null,
                  thirdId == null ? "null" : (thirdId + "（" + TypeName(Node(thirdId)) + "）"));
            Check("A6.注入顺带往 AllNodes 插了新节点（我们自己的叙事）",
                  NodeCount() - nodesBefore >= 4,
                  "AllNodes +" + (NodeCount() - nodesBefore) + "（期望 ≥4：候选 + 指令 + 两个说话人）");
            R.AppendLine();

            
            R.AppendLine("B 点第三项：两条旗 + 两条 AddTokenStatus + 我们自己的叙事 + 汇合回原剧情");
            f.Runner.ChooseOption(2);
            R.AppendLine("    · LastClick=" + f.Runner.LastClick + "（" + (f.Runner.LastClickWhy ?? "?") + "）");
            R.AppendLine("    · 走过的节点：" + string.Join(" → ", f.Runner.Walk.ToArray()));
            R.AppendLine("    · 播出的台词：");
            for (int i = 0; i < f.Runner.Lines.Count; i++)
            {
                var l = f.Runner.Lines[i];
                R.AppendLine("        [" + i + "] node=" + l.NodeId + " speaker=" + l.Speaker
                             + " text=" + OneLine(l.Text));
            }
            R.AppendLine("    · 执行过的指令节点：" + string.Join(", ", f.Runner.ExecutedInstructions.ToArray()));
            R.AppendLine("    · 变量：" + VeinsLua.FmtVars());
            R.AppendLine("    · AddTokenStatus 调用：" + VeinsLua.FmtTokenCalls());
            R.AppendLine("    · 撞到的下一个菜单节点：" + (f.Runner.MenuReached ?? "null"));
            R.AppendLine("    · AllNodes 缺失节点：" + string.Join(", ", f.Runner.Missing.ToArray()));

            Check("B1.点击过了 ChooseOption 的全部闸门（LastClick=0）", f.Runner.LastClick == 0,
                  "LastClick=" + f.Runner.LastClick + "｜" + (f.Runner.LastClickWhy ?? "?"));
            Check("B2.点击后 _pendingChoices == null", f.Runner._pendingChoices == null,
                  "_pendingChoices=" + (f.Runner._pendingChoices == null ? "null" : "非 null"));
            Check("B3.点击时没有未解析的 crossed id", f.Runner.UnresolvedCrossed.Count == 0,
                  "UnresolvedCrossed=" + string.Join(", ", f.Runner.UnresolvedCrossed.ToArray()));
            Check("B4.走图全程没有「节点不存在」（新节点真的进图了）", f.Runner.Missing.Count == 0,
                  "Missing=" + string.Join(", ", f.Runner.Missing.ToArray()));

            
            string fx;
            string fxId = FindInstWithBoth(f.Runner, out fx);
            Check("B5.走图里有一条指令节点的 Expression 同时含两条开工旗",
                  fxId != null && fx != null
                  && fx.IndexOf(InvHw, StringComparison.Ordinal) >= 0
                  && fx.IndexOf(InvRw, StringComparison.Ordinal) >= 0,
                  fxId == null ? "（没有任何指令节点同时含两条旗）" : ("node=" + fxId + " expr=" + OneLine(fx)));
            Check("B6.同一条 Expression 含两条 AddTokenStatus（两个项目都真的开工）",
                  fxId != null && fx != null
                  && fx.IndexOf("AddTokenStatus(\"" + CityLachaven + "\", \"" + EffHw + "\")", StringComparison.Ordinal) >= 0
                  && fx.IndexOf("AddTokenStatus(\"" + CityHolsord + "\", \"" + EffRw + "\")", StringComparison.Ordinal) >= 0,
                  fxId == null ? "（同上）" : OneLine(fx));

            Check("B7.跑完之后两条开工旗都 true",
                  VeinsLua.Get(InvHw) && VeinsLua.Get(InvRw),
                  "Highway=" + VeinsLua.Get(InvHw) + " Railway=" + VeinsLua.Get(InvRw));
            Check("B8.跑完之后两条 Journal 旗都 true（3.x 的「两条都算开工」语义）",
                  VeinsLua.Get(JnlHwVar) && VeinsLua.Get(JnlRwVar),
                  "PickedHighway=" + VeinsLua.Get(JnlHwVar) + " PickedRailway=" + VeinsLua.Get(JnlRwVar));
            Check("B9.两座城市各挂一条施工状态（各 1 次，不重复）",
                  VeinsLua.CallsOf(CityLachaven, EffHw) == 1 && VeinsLua.CallsOf(CityHolsord, EffRw) == 1,
                  VeinsLua.FmtTokenCalls());

            
            var ln = f.Runner.Lines;
            Check("B10.旁白在前：第 1 行是旁白（不是 H-3 候选那句、也不是莉亚斯）",
                  ln.Count > 0 && ln[0].Speaker == SpNarrator && !string.IsNullOrEmpty(ln[0].Text)
                  && ln[0].Text != LineHwText && ln[0].Text != MergeText,
                  ln.Count == 0 ? "没有任何台词" : ("speaker=" + ln[0].Speaker + " text=" + OneLine(ln[0].Text)));
            Check("B11.莉亚斯第 2 个说话人，且台词不是原版 H-3 分支那句（叙事是我们自己的）",
                  ln.Count > 1 && ln[1].Speaker == SpLileas && ln[1].Text != LineHwText
                  && ln[1].Text != RwCandText,
                  ln.Count > 1 ? ("speaker=" + ln[1].Speaker + " text=" + OneLine(ln[1].Text)) : "台词不足");
            Check("B12.格斯第 3 个说话人",
                  ln.Count > 2 && ln[2].Speaker == SpGus && !string.IsNullOrEmpty(ln[2].Text),
                  ln.Count > 2 ? ("speaker=" + ln[2].Speaker + " text=" + OneLine(ln[2].Text)) : "台词不足");
            Check("B13.西蒙第 4 个说话人，且节点就是汇合点 0x…2EF03",
                  ln.Count > 3 && ln[3].Speaker == SpSymon && ln[3].NodeId == Merge && ln[3].Text == MergeText,
                  ln.Count > 3 ? ("node=" + ln[3].NodeId + " speaker=" + ln[3].Speaker + " text=" + OneLine(ln[3].Text)) : "台词不足");
            Check("B14.汇合之后原版继续（0x…2EEEC 西蒙第二句）",
                  ln.Count > 4 && ln[4].NodeId == Merge2 && ln[4].Text == Merge2Text,
                  ln.Count > 4 ? ("node=" + ln[4].NodeId + " text=" + OneLine(ln[4].Text)) : "台词不足");
            Check("B15.叙事总长恰好 5 行，之后撞到原版下一屏菜单",
                  ln.Count == 5 && (f.Runner.MenuReached == EndA || f.Runner.MenuReached == EndB),
                  "lines=" + ln.Count + " MenuReached=" + (f.Runner.MenuReached ?? "null"));

            bool hasHwBranch = false, hasRwBranch = false;
            foreach (var l in ln)
            {
                if (l.NodeId == LineHw) hasHwBranch = true;
                if (l.NodeId == LineRw) hasRwBranch = true;
            }
            Check("B16.第三项的路上不出现 H-3/L-1 分支自己的台词节点（2F2CA / 2F2D1）",
                  !hasHwBranch && !hasRwBranch,
                  "LineHw=" + hasHwBranch + " LineRw=" + hasRwBranch);

            
            
            
            var wk = f.Runner.Walk;
            int iNarrGus = wk.IndexOf(NarrGus), iLookOff = wk.IndexOf(LookOff), iMerge = wk.IndexOf(Merge);
            Check("S1a.走图顺序含原版关镜头节点 1CF：…A004 → 1CF → 2EF03（不再从格斯直奔汇合）",
                  iNarrGus >= 0 && iLookOff == iNarrGus + 1 && iMerge == iLookOff + 1,
                  "Gus=" + iNarrGus + " LookOff=" + iLookOff + " Merge=" + iMerge
                  + "｜Walk=" + string.Join(" → ", wk.ToArray()));
            bool lookOffRan = false;
            for (int i = 0; i < VeinsLua.Statements.Count; i++)
                if (VeinsLua.Statements[i].StartsWith("LookAtModeOff", StringComparison.Ordinal)) lookOffRan = true;
            Check("S1b.走图里真的执行了 LookAtModeOff()（点的这一条路把 look-at 模式关掉）",
                  lookOffRan,
                  "Statements=[" + string.Join(", ", VeinsLua.Statements.ToArray()) + "]");
            R.AppendLine();

            
            R.AppendLine("D 安全网");

            
            var f1 = BuildT1Menu(); Log.Lines.Clear();
            Dispatch(sub, f1.Handler, f1.Responses);
            int n1 = NodeCount();
            Dispatch(sub, f1.Handler, f1.Responses);
            Check("D1.同一张表连调两次 ⇒ 仍是 3 条，AllNodes 也不再重复插节点",
                  f1.G.Choices.Count == 3 && NodeCount() == n1,
                  "Choices=" + f1.G.Choices.Count + "｜AllNodes " + n1 + " → " + NodeCount()
                  + "｜日志=" + OneLine(Log.Find("ALREADY")));

            
            var f2 = BuildMenu(new[] { "0x0100000000AAAAAA", "0x0100000000BBBBBB" },
                               new[] { "选项甲", "选项乙" });
            Log.Lines.Clear();
            int n2 = NodeCount();
            Dispatch(sub, f2.Handler, f2.Responses);
            Check("D2.不是那一屏 ⇒ 一条都不加，AllNodes 也不动（精确 id 白名单）",
                  f2.G.Choices.Count == 2 && NodeCount() == n2,
                  "Choices=" + f2.G.Choices.Count + "｜AllNodes " + n2 + " → " + NodeCount()
                  + "｜日志=" + OneLine(Log.Find("NOT-OURS")));

            
            BuildT1Menu();                                        
            BuildGraph();                                         
            var f3 = BuildT1MenuOnExistingGraph();
            Log.Lines.Clear();
            Dispatch(sub, f3.Handler, f3.Responses);
            f3.Runner.ChooseOption(2);
            Check("D3.AllNodes 被重建后重新进同一屏 ⇒ 新节点重新注册、第三项照样能走完",
                  f3.G.Choices.Count == 3 && f3.Runner.LastClick == 0
                  && VeinsLua.Get(InvHw) && VeinsLua.Get(InvRw)
                  && VeinsLua.CallsOf(CityLachaven, EffHw) == 1 && VeinsLua.CallsOf(CityHolsord, EffRw) == 1,
                  "Choices=" + f3.G.Choices.Count + " LastClick=" + f3.Runner.LastClick
                  + " HW=" + VeinsLua.Get(InvHw) + " RW=" + VeinsLua.Get(InvRw)
                  + " tokens=" + VeinsLua.FmtTokenCalls());

            
            var f4 = BuildT1Menu(); Log.Lines.Clear();
            Dispatch(sub, f4.Handler, f4.Responses);
            f4.Runner.ChooseOption(0);
            Check("D4.点第 1 项（H-3）⇒ 原版分支照旧：只挂 Lachaven、只走 2F2CA 那句",
                  f4.Runner.LastClick == 0
                  && VeinsLua.Get(InvHw) && !VeinsLua.Get(InvRw)
                  && VeinsLua.CallsOf(CityLachaven, EffHw) == 1 && VeinsLua.CallsOf(CityHolsord, EffRw) == 0
                  && f4.Runner.Lines.Count > 1 && f4.Runner.Lines[1].NodeId == LineHw
                  && f4.Runner.Lines[1].Text == LineHwText,
                  "LastClick=" + f4.Runner.LastClick + " HW=" + VeinsLua.Get(InvHw) + " RW=" + VeinsLua.Get(InvRw)
                  + " tokens=" + VeinsLua.FmtTokenCalls()
                  + "｜line1=" + (f4.Runner.Lines.Count > 1 ? f4.Runner.Lines[1].NodeId : "?"));

            var f4b = BuildT1Menu(); Log.Lines.Clear();
            Dispatch(sub, f4b.Handler, f4b.Responses);
            f4b.Runner.ChooseOption(1);
            Check("D5.点第 2 项（L-1）⇒ 原版分支照旧：只挂 Holsord、只走 2F2D1 那句",
                  f4b.Runner.LastClick == 0
                  && !VeinsLua.Get(InvHw) && VeinsLua.Get(InvRw)
                  && VeinsLua.CallsOf(CityHolsord, EffRw) == 1
                  && VeinsLua.CallsOf(CityLachaven, EffHw) == 0
                  && f4b.Runner.Lines.Count > 1 && f4b.Runner.Lines[1].NodeId == LineRw
                  && f4b.Runner.Lines[1].Text == LineRwText,
                  "LastClick=" + f4b.Runner.LastClick + " HW=" + VeinsLua.Get(InvHw) + " RW=" + VeinsLua.Get(InvRw)
                  + " tokens=" + VeinsLua.FmtTokenCalls()
                  + "｜line1=" + (f4b.Runner.Lines.Count > 1 ? f4b.Runner.Lines[1].NodeId : "?"));

            
            PatchBus.Reset();
            Log.Lines.Clear();
            bool inst2 = Install(false);
            var f6 = BuildT1Menu();
            int n6 = NodeCount();
            Oikonomia.T1Both4.TryInject(f6.Responses, f6.Handler, "ConversationHandler");
            Check("D6.开关=false ⇒ 一个钩子都不挂 + 日志说清「置 true 即启用」+ 一条都不写、AllNodes 不动",
                  !inst2 && PatchBus.Subs.Count == 0 && Log.Has("置 true 即启用")
                  && f6.G.Choices.Count == 2 && NodeCount() == n6,
                  "Installed=" + inst2 + "｜subs=" + PatchBus.Subs.Count + "｜Choices=" + f6.G.Choices.Count
                  + "｜AllNodes=" + NodeCount() + "/" + n6 + "｜日志=" + OneLine(Log.Find("置 true 即启用")));

            
            R.AppendLine();
            R.AppendLine("S 复核补漏（S2 _reverseLinks / S3 _allNodes 同一对象）");

            
            PatchBus.Reset();
            Log.Lines.Clear();
            Install(true);
            PatchBus.Rec subS = FindSub("ConversationHandler");

            
            var fs1 = BuildT1Menu();
            Log.Lines.Clear();
            Dispatch(subS, fs1.Handler, fs1.Responses);
            bool revOk = fs1.Runner.ReverseLinksIds.Count == 4;
            for (int i = 0; i < fs1.Runner.ReverseLinksIds.Count; i++)
                if (!fs1.Runner.ReverseLinksIds[i].StartsWith("0x0100000B0000A", StringComparison.Ordinal)) revOk = false;
            Check("S2.补了 FlowRunner._reverseLinks：AddReverseLinks 收到 4 个新节点（4 个 id 都在）",
                  revOk,
                  "ids=[" + string.Join(",", fs1.Runner.ReverseLinksIds.ToArray()) + "]"
                  + "｜日志=" + OneLine(Log.Find("reverseLinks")));
            Check("S3a.两表同一对象 ⇒ 日志写 AllNodes sameObject=True",
                  Log.Has("AllNodes sameObject=True"),
                  "日志=" + OneLine(Log.Find("sameObject=")));

            
            var fs2 = BuildT1Menu();
            fs2.Runner._allNodes = new Il2CppSystem.Collections.Generic.Dictionary<string, FlowNodeData>();
            Log.Lines.Clear();
            Dispatch(subS, fs2.Handler, fs2.Responses);
            Check("S3b._allNodes 是另一张表 ⇒ 日志写 AllNodes sameObject=False（不误报 True）",
                  Log.Has("AllNodes sameObject=False"),
                  "日志=" + OneLine(Log.Find("sameObject=")));

            
            var fs3 = BuildT1Menu();
            fs3.Runner._allNodes = null;
            Log.Lines.Clear();
            Dispatch(subS, fs3.Handler, fs3.Responses);
            Check("S3c._allNodes 读不到 ⇒ 日志写 AllNodes sameObject=?；行为不变（仍注入 3 条、4 个节点都在）",
                  Log.Has("AllNodes sameObject=?") && fs3.G.Choices.Count == 3 && NodeCount() >= 4,
                  "Choices=" + fs3.G.Choices.Count + "｜AllNodes=" + NodeCount()
                  + "｜日志=" + OneLine(Log.Find("sameObject=")));

            
            Console.WriteLine(R.ToString());
            bool ok = _fail == 0;
            Console.WriteLine("  说明：本装置只证明「生产源码在 4.0.0 形状的图上行为正确」。");
            Console.WriteLine("        真机上的渲染行数 / 实际调用者 / Lua 落值 ⇒ 见报告的人类一分钟判据。");
            Console.WriteLine("═══ 结果：" + (ok ? _pass + "/" + (_pass + _fail) + " 全部通过 ✓"
                                              : (_pass + "/" + (_pass + _fail) + " ✘（fail=" + _fail + "）")) + " ═══");
            Console.WriteLine("=== SUMMARY pass=" + _pass + " fail=" + _fail + " ===");
            return ok ? 0 : 1;
        }

        
        
        

        private static bool Install(bool enabled)
        {
            var h = new HarmonyLib.Harmony("T1BothRewriteTest");
            Oikonomia.T1Both4.Uninstall();
            Oikonomia.T1Both4.Install(h, typeof(Oikonomia.T1Both4).Assembly, Log,
                                      () => enabled, () => Label, () => Oikonomia.T14.EngineMode);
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

        private static string TypeName(object o)
        {
            return o == null ? "null" : o.GetType().Name;
        }

        
        private static string FindInstWithBoth(FlowRunner runner, out string expr)
        {
            expr = null;
            for (int i = 0; i < runner.ExecutedInstructions.Count; i++)
            {
                string id = runner.ExecutedInstructions[i];
                var n = Node(id) as FlowInstructionData;
                if (n == null) continue;
                if (n.Expression != null
                    && n.Expression.IndexOf(InvHw, StringComparison.Ordinal) >= 0
                    && n.Expression.IndexOf(InvRw, StringComparison.Ordinal) >= 0)
                { expr = n.Expression; return id; }
            }
            return null;
        }

        




        private static void BuildGraph()
        {
            VeinsRuntimeManager.Reset();
            VeinsLua.Reset();
            var all = VeinsRuntimeManager.AllNodes;

            Put(all, Frag(DecId, "\"很好。总统先生，您的最终选择是什么？\"", "", SpSymon, DlgId, new[] { HwCand, RwCand }));
            Put(all, Frag(HwCand, "\"" + HwCandText + "\"", "\"" + HwCandText + "\"", SpPlayer, DlgId, new[] { HwInstr }));
            Put(all, Frag(RwCand, "\"" + RwCandText + "\"", "\"" + RwCandText + "\"", SpPlayer, DlgId, new[] { RwInstr }));

            Put(all, Inst(HwInstr, InvHw + " = true", DlgId, new[] { LookHw }));
            Put(all, Inst(LookHw, "LookAt(\"Sordland_City_Arvory\");", DlgId, new[] { JnlHw }));
            Put(all, Inst(JnlHw, JnlHwVar + " = true", DlgId, new[] { LineHw }));
            Put(all, Frag(LineHw, LineHwText, "", SpLileas, DlgId, new[] { TokHw }));
            Put(all, Inst(TokHw, "AddTokenStatus(\"" + CityLachaven + "\", \"" + EffHw + "\");", DlgId, new[] { LookOff }));
            Put(all, Inst(LookOff, "LookAtModeOff();", DlgId, new[] { Merge }));

            Put(all, Inst(RwInstr, InvRw + " = true", DlgId, new[] { LookRw }));
            Put(all, Inst(LookRw, "LookAt(\"Sordland_City_Holsord\");", DlgId, new[] { JnlRw }));
            Put(all, Inst(JnlRw, JnlRwVar + " = true", DlgId, new[] { LineRw }));
            Put(all, Frag(LineRw, LineRwText, "", SpGus, DlgId, new[] { TokRw }));
            Put(all, Inst(TokRw, "AddTokenStatus(\"" + CityHolsord + "\", \"" + EffRw + "\");", DlgId, new[] { LookOff }));

            Put(all, Frag(Merge, MergeText, "", SpSymon, DlgId, new[] { Merge2 }));
            Put(all, Frag(Merge2, Merge2Text, "", SpSymon, DlgId, new[] { EndA, EndB }));
            Put(all, Frag(EndA, "\"感谢大家的贡献和想法。祝你们度过愉快的一天。\"", "\"感谢大家的贡献和想法。\"", SpGus, DlgId, new string[0]));
            Put(all, Frag(EndB, "\"好的。还有别的吗？\"", "\"好的。还有别的吗？\"", SpSymon, DlgId, new string[0]));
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
                Id = id,
                Parent = parent,
                Text = text,
                MenuText = menuText,
                Speaker = speaker,
                Position = new FlowNodeData.FlowPosition { x = 25000f, y = 1500f },
                Size = new FlowNodeData.FlowSize { w = 225f, h = 200f },
                ZIndex = 2f,
                OutputPins = Pins(next),
            };
        }

        private static FlowInstructionData Inst(string id, string expr, string parent, string[] next)
        {
            return new FlowInstructionData
            {
                Id = id,
                Parent = parent,
                Expression = expr,
                DisplayName = expr,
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

        
        private static Fixture BuildT1Menu()
        {
            BuildGraph();
            return BuildT1MenuOnExistingGraph();
        }

        
        private static Fixture BuildT1MenuOnExistingGraph()
        {
            var all = VeinsRuntimeManager.AllNodes;
            var hw = (FlowDialogueFragmentData)all.get_Item(HwCand);
            var rw = (FlowDialogueFragmentData)all.get_Item(RwCand);

            var g = new FlowRunner.GatheredChoices();
            var runner = new FlowRunner { _pendingChoices = g, _isRunning = true };
            
            
            runner._allNodes = all;
            VeinsRuntimeManager._runner = runner;

            g.Add(hw, hw.MenuText, new Il2CppSystem.Collections.Generic.List<string>());
            g.Add(rw, rw.MenuText, new Il2CppSystem.Collections.Generic.List<string>());

            return new Fixture
            {
                Runner = runner,
                G = g,
                Handler = new ConversationHandler(),
                Responses = g.Choices,      
            };
        }

        
        private static Fixture BuildMenu(string[] candidateIds, string[] candidateTexts)
        {
            BuildGraph();
            var g = new FlowRunner.GatheredChoices();
            var runner = new FlowRunner { _pendingChoices = g, _isRunning = true };
            VeinsRuntimeManager._runner = runner;
            for (int i = 0; i < candidateIds.Length; i++)
            {
                var frag = new FlowDialogueFragmentData
                {
                    Id = candidateIds[i],
                    Parent = DlgId,
                    Text = candidateTexts[i],
                    MenuText = candidateTexts[i],
                    Speaker = SpPlayer,
                    Position = new FlowNodeData.FlowPosition { x = 0f, y = 0f },
                };
                g.Add(frag, candidateTexts[i], new Il2CppSystem.Collections.Generic.List<string>());
            }
            return new Fixture
            {
                Runner = runner,
                G = g,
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
