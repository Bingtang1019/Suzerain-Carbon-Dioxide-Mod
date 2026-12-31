





















using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using Suzerain.PatchBus;

namespace T1Both4Test
{
    internal static class Program
    {
        
        private const string DlgId = "0x010000000002ED5C";        
        private const string DecId = "0x01000004000090F5";        
        private const string HwCand = "0x010000000002EE9B";       
        private const string RwCand = "0x010000000002EEA3";       
        private const string HwInstr = "0x01000006000B474A";      
        private const string RwInstr = "0x010000000002EF35";      
        private const string HwExpr = "BaseGame.Turn01_InT_Investment_Highway = true";
        private const string RwExpr = "BaseGame.Turn01_InT_Investment_Railway = true";
        
        private const string RejoinNode = "0x010000000002EF03";
        
        
        
        private const string LookOffNode = "0x01000069000001CF";
        private const string HwFlag = "BaseGame.Turn01_InT_Investment_Highway";
        private const string RwFlag = "BaseGame.Turn01_InT_Investment_Railway";
        private const string Label = "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。";
        




        private const string HeadMode = "head";

        private static int _pass, _fail;
        private static readonly StringBuilder R = new StringBuilder();
        private static readonly ManualLogSource Log = new ManualLogSource();

        private static int Main(string[] args)
        {
            string mode = ParseMode(args);
            Console.OutputEncoding = new UTF8Encoding(false);

            R.AppendLine("═══ T1 双选 · 4.0.0 运行时序列装置 ═══");
            R.AppendLine("  参数（原样）: [" + string.Join(", ", args) + "]  ⇒ 本次 mode=" + mode);
            R.AppendLine("  被测源码    : src/Oikonomia/T1Both4Core.cs + T1Both4.cs + T1HandlerDiag.cs（Compile Include，非副本）");
            R.AppendLine("  替身        : tests/T1Both4Test/FakeRuntime.cs（按 interop 元数据捏的 4.0.0 形状）");
            R.AppendLine();

            
            R.AppendLine("P 安装自证");
            Log.Lines.Clear();
            PatchBus.Reset();
            bool installed = (mode == HeadMode) ? false : Install(mode, true);
            if (mode == HeadMode)
                R.AppendLine("    · HEAD 态：本跑**故意不安装**任何钩子（等价于 3.x 注入层在 4.0.0 上什么都挂不上）");
            else
                Check("P1.开关=true ⇒ 装上", installed && Oikonomia.T1Both4.Installed, "Installed=" + Oikonomia.T1Both4.Installed);
            if (mode != HeadMode)
                Check("P2.三个具体 handler 各订阅 1 条（共 3 条）", PatchBus.Subs.Count == 3, "subs=" + PatchBus.Subs.Count);
            var sub = PatchBus.Subs.Count > 0 ? PatchBus.Subs[0] : null;
            string targetType = sub == null || sub.Target == null ? "null" : sub.Target.DeclaringType.Name;
            if (mode != HeadMode)
            {
                var subscribedTypes = new List<string>();
                for (int i = 0; i < PatchBus.Subs.Count; i++)
                    subscribedTypes.Add(PatchBus.Subs[i].Target.DeclaringType.Name);
                bool allThree = subscribedTypes.Contains("ConversationHandler")
                                && subscribedTypes.Contains("NarrationConversationHandler")
                                && subscribedTypes.Contains("PrologueEpilogueConversationHandler")
                                && !subscribedTypes.Contains("IConversationHandler");
                Check("P3.补丁目标是三个具体类，且**从不** IConversationHandler（接口代理）",
                      allThree, "订阅目标=" + string.Join(" / ", subscribedTypes.ToArray()));
            }
            if (mode != HeadMode)
            {
                bool allSig = PatchBus.Subs.Count == 3;
                for (int i = 0; i < PatchBus.Subs.Count; i++)
                {
                    var tm = PatchBus.Subs[i].Target;
                    if (tm == null || tm.Name != "OnConversationResponseMenu"
                        || tm.GetParameters().Length != 1
                        || !tm.GetParameters()[0].ParameterType.IsGenericType
                        || tm.GetParameters()[0].ParameterType.GetGenericArguments()[0].Name != "Choice") allSig = false;
                }
                Check("P4.三条订阅的目标都是 OnConversationResponseMenu(List<Choice>)",
                      allSig, sub == null ? "null" : sub.Target.Name + "(" + string.Join(",", ParamNames(sub.Target)) + ")");
            }
            if (mode != HeadMode)
            {
                bool ownerAndPrio = PatchBus.Subs.Count == 3;
                for (int i = 0; i < PatchBus.Subs.Count; i++)
                {
                    var r = PatchBus.Subs[i];
                    string tn = r.Target == null || r.Target.DeclaringType == null ? "" : r.Target.DeclaringType.Name;
                    
                    if (tn.Length == 0 || r.Owner == null || r.Owner.IndexOf(tn, StringComparison.Ordinal) < 0
                        || r.Priority != 600) ownerAndPrio = false;
                }
                Check("P6.三条订阅的 owner 都带类型名，且 priority 一律 600", ownerAndPrio, "owner/prio=" + OwnerPrioFmt());
            }
            Check("P5.同名方法在本替身里确有 4 个（复刻真机的同名陷阱）",
                  CountSameName("OnConversationResponseMenu") == 4,
                  "同名实现=" + CountSameName("OnConversationResponseMenu") + "（ConversationHandler / NarrationConversationHandler / PrologueEpilogueConversationHandler / IConversationHandler）");
            R.AppendLine("    · 安装日志：" + OneLine(Log.Find("[t1v4][install]")));
            R.AppendLine();

            
            R.AppendLine("A 契约：候选表里真的多一条，点它两个项目都开工");
            var f = BuildT1Menu();
            Log.Lines.Clear();
            Dispatch(sub, f.Handler, f.Responses);

            int c1 = f.G.Choices.Count, p1 = f.G.InstructionPaths.Count, s1 = f.G._positions.Count;
            R.AppendLine("    · 注入后表长：Choices=" + c1 + " InstructionPaths=" + p1 + " _positions=" + s1);
            R.AppendLine("    · 注入日志  ：" + OneLine(Log.Find("[t1v4][inject]")));

            Check("A1.引擎候选表 Choices 2 → 3", c1 == 3, "Choices=" + c1);
            Check("A2.平行表 InstructionPaths 同步到 3", p1 == 3, "InstructionPaths=" + p1);
            Check("A3.平行表 _positions 同步到 3", s1 == 3, "_positions=" + s1);

            string[] crossed = SafeCrossed(f.G, 2);
            R.AppendLine("    · 第三项的 crossed（= 点击时会被执行的指令 id）：" + Fmt(crossed));
            Check("A4.第三项的 instruction 同时含两个 id（公路 + 铁路）",
                  Contains(crossed, HwInstr) && Contains(crossed, RwInstr), Fmt(crossed));

            string lastId = null, lastText = null;
            int lastIndex = -1;
            if (c1 > 0)
            {
                var last = f.G.Choices.get_Item(c1 - 1);
                lastId = last.NodeId; lastText = last.MenuText; lastIndex = last.Index;
            }
            
            
            
            Check("A5.第三项 = 我们自己造的候选节点（不再复用 H-3/L-1）+ 配置文案 + Index=2",
                  lastId == Oikonomia.T1Narrative4.CandidateId && lastId != HwCand && lastText == Label && lastIndex == 2,
                  "NodeId=" + lastId + " Index=" + lastIndex + " MenuText=\"" + lastText + "\"");

            
            f.Runner.ChooseOption(2);
            R.AppendLine("    · 点击 index=2 ⇒ LastClick=" + f.Runner.LastClick
                         + "（" + (f.Runner.LastClickWhy ?? "?") + "）"
                         + "｜推进到节点=" + (f.Runner.AdvancedToNodeId ?? "null"));
            R.AppendLine("    · Lua 变量：Highway=" + VeinsLua.Get(HwFlag) + " Railway=" + VeinsLua.Get(RwFlag));
            Check("A6.点击不被越界闸拦下（LastClick=0）", f.Runner.LastClick == 0,
                  "LastClick=" + f.Runner.LastClick + "（1=静默 ret，3=抛异常）");
            Check("A7.两个项目**都**开工（两个 flag 同时 true）",
                  VeinsLua.Get(HwFlag) && VeinsLua.Get(RwFlag),
                  "Highway=" + VeinsLua.Get(HwFlag) + " Railway=" + VeinsLua.Get(RwFlag));
            Check("A8.点击后 _pendingChoices == null（证明过了 ChooseOption 全部闸门）",
                  f.Runner._pendingChoices == null, "_pendingChoices=" + (f.Runner._pendingChoices == null ? "null" : "非 null"));
            R.AppendLine();

            
            if (mode == Oikonomia.T14.EngineMode)
            {
                R.AppendLine("G 安全网（engine 模式专有）");
                int g1before = 0;

                
                var f1 = BuildT1Menu(); Log.Lines.Clear();
                Dispatch(sub, f1.Handler, f1.Responses);
                g1before = f1.G.Choices.Count;
                Dispatch(sub, f1.Handler, f1.Responses);
                Check("G1.同一张表连调两次 ⇒ 仍是 3 条（幂等，不用静态 bool）",
                      g1before == 3 && f1.G.Choices.Count == 3,
                      "第一次=" + g1before + " 第二次=" + f1.G.Choices.Count + "｜日志=" + OneLine(Log.Find("ALREADY")));

                
                var f2 = BuildMenu(new[] { "0x0100000000AAAAAA", "0x0100000000BBBBBB" },
                                   new[] { "选项甲", "选项乙" });
                Log.Lines.Clear();
                Dispatch(sub, f2.Handler, f2.Responses);
                Check("G2.不是那一屏 ⇒ 一条都不加（精确 id 白名单，不认文本）",
                      f2.G.Choices.Count == 2, "Choices=" + f2.G.Choices.Count + "｜日志=" + OneLine(Log.Find("NOT-OURS")));

                
                var f3 = BuildT1Menu();
                var copy = new Il2CppSystem.Collections.Generic.List<Choice>();
                copy.Add(f3.G.Choices.get_Item(0)); copy.Add(f3.G.Choices.get_Item(1));
                Log.Lines.Clear();
                Dispatch(sub, f3.Handler, copy);
                Check("G3.传进来的列表与 _pendingChoices.Choices 不是同一对象 ⇒ 拒绝注入",
                      f3.G.Choices.Count == 2 && Log.Has("不是同一对象"),
                      "引擎 Choices=" + f3.G.Choices.Count + "｜日志=" + OneLine(Log.Find("不是同一对象")));

                
                var f4 = BuildT1Menu();
                f4.G.InstructionPaths.RemoveAt(1);          
                Log.Lines.Clear();
                Dispatch(sub, f4.Handler, f4.Responses);
                Check("G4.平行表不等长（2/1/2）⇒ 拒绝（插入必然破坏 I2 不变量）",
                      f4.G.Choices.Count == 2 && Log.Has("平行表不等长"),
                      "Choices=" + f4.G.Choices.Count + "｜日志=" + OneLine(Log.Find("平行表")));

                
                var f5 = BuildT1Menu(omitNode: RwInstr);
                Log.Lines.Clear();
                Dispatch(sub, f5.Handler, f5.Responses);
                Check("G5.拿不到铁路指令节点 ⇒ 拒绝注入（Unknown 纪律，不猜 id）",
                      f5.G.Choices.Count == 2 && Log.Has("两条指令 id 未通过校验"),
                      "Choices=" + f5.G.Choices.Count + "｜日志=" + OneLine(Log.Find("两条指令 id")));

                
                var f6 = BuildT1Menu(halfBroken: true);
                Log.Lines.Clear();
                Dispatch(sub, f6.Handler, f6.Responses);
                Check("G6.Add 半途失败（只写了 Choices）⇒ 回滚到 2/2/2，不留半截",
                      f6.G.Choices.Count == 2 && f6.G.InstructionPaths.Count == 2 && f6.G._positions.Count == 2,
                      "Choices=" + f6.G.Choices.Count + "/" + f6.G.InstructionPaths.Count + "/" + f6.G._positions.Count
                      + "｜日志=" + OneLine(Log.Find("已回滚")));

                
                var f7 = BuildT1Menu();
                Log.Lines.Clear();
                Dispatch(sub, f7.Handler, f7.Responses);
                Check("G7.读档回到同一屏（全新 _pendingChoices）⇒ 仍然注入（无跨存档残留）",
                      f7.G.Choices.Count == 3, "Choices=" + f7.G.Choices.Count);

                
                var f9 = BuildT1Menu(proxyValues: true);
                Log.Lines.Clear();
                Dispatch(sub, f9.Handler, f9.Responses);
                f9.Runner.ChooseOption(2);
                Check("G9.AllNodes 返回基类代理时仍然注入成功并点得动（TryCast/Cast 路径）",
                      f9.G.Choices.Count == 3 && f9.G.InstructionPaths.Count == 3
                      && f9.Runner.LastClick == 0 && VeinsLua.Get(HwFlag) && VeinsLua.Get(RwFlag),
                      "Choices=" + f9.G.Choices.Count + " paths=" + f9.G.InstructionPaths.Count
                      + " LastClick=" + f9.Runner.LastClick
                      + " HW=" + VeinsLua.Get(HwFlag) + " RW=" + VeinsLua.Get(RwFlag));

                
                var f10 = BuildT1Menu(proxyValues: true, dropProxyTarget: RwInstr);
                Log.Lines.Clear();
                Dispatch(sub, f10.Handler, f10.Responses);
                Check("G10.代理转不出 FlowInstructionData ⇒ 拒绝注入（不猜 id）",
                      f10.G.Choices.Count == 2 && Log.Has("两条指令 id 未通过校验"),
                      "Choices=" + f10.G.Choices.Count + "｜日志=" + OneLine(Log.Find("两条指令 id")));

                
                var f11 = BuildT1Menu(parentOverride: "0x0100000000FFFFFF");
                Log.Lines.Clear();
                Dispatch(sub, f11.Handler, f11.Responses);
                Check("G11.Parent 不是场次 InT_Infrastructure ⇒ 拒绝注入（不止认候选 id）",
                      f11.G.Choices.Count == 2 && Log.Has("不是场次"),
                      "Choices=" + f11.G.Choices.Count + "｜日志=" + OneLine(Log.Find("不是场次")));

                
                PatchBus.Reset();
                Log.Lines.Clear();
                bool inst2 = Install("engine", false);
                Check("G8.开关=false ⇒ 一个钩子都不挂，但日志说清「置 true 即启用」",
                      !inst2 && PatchBus.Subs.Count == 0 && Log.Has("置 true 即启用"),
                      "Installed=" + inst2 + "｜subs=" + PatchBus.Subs.Count + "｜日志=" + OneLine(Log.Find("置 true 即启用")));

                
                
                
                
                
                R.AppendLine("E 诊断：三个具体 handler 各挂一条只读 prefix，首行带类型名（与 T1 的闸门无关）");
                Oikonomia.T1HandlerDiag.Uninstall();
                Oikonomia.T1HandlerDiag.ResetSeen();
                PatchBus.Reset();
                Log.Lines.Clear();
                Oikonomia.T1HandlerDiag.Install(new HarmonyLib.Harmony("T1Both4TestDiag"),
                                                typeof(Oikonomia.T1HandlerDiag).Assembly, Log);
                var diagTypes = new List<string>();
                bool diagPrioOk = PatchBus.Subs.Count == 3;
                for (int i = 0; i < PatchBus.Subs.Count; i++)
                {
                    var r = PatchBus.Subs[i];
                    string tn = r.Target == null || r.Target.DeclaringType == null ? "" : r.Target.DeclaringType.Name;
                    diagTypes.Add(tn);
                    if (r.Priority != 550 || r.Owner == null
                        || r.Owner.IndexOf("Oikonomia.T1Diag", StringComparison.Ordinal) < 0
                        || tn.Length == 0 || r.Owner.IndexOf(tn, StringComparison.Ordinal) < 0) diagPrioOk = false;
                }
                Check("E1.诊断在三个具体类各订阅 1 条（p550 · owner 带类型名 · 不含 IConversationHandler）",
                      diagPrioOk
                      && diagTypes.Contains("ConversationHandler")
                      && diagTypes.Contains("NarrationConversationHandler")
                      && diagTypes.Contains("PrologueEpilogueConversationHandler")
                      && !diagTypes.Contains("IConversationHandler"),
                      "subs=" + PatchBus.Subs.Count + " 目标=" + string.Join(" / ", diagTypes.ToArray()) + " p550=" + diagPrioOk);

                
                
                
                
                var fD = BuildT1Menu();
                Log.Lines.Clear();
                var dC = FindSub("ConversationHandler");
                var dN = FindSub("NarrationConversationHandler");
                var dP = FindSub("PrologueEpilogueConversationHandler");
                Dispatch(dC, fD.Handler, fD.Responses);
                Dispatch(dC, fD.Handler, fD.Responses);
                Dispatch(dN, new NarrationConversationHandler(), fD.Responses);
                Dispatch(dN, new NarrationConversationHandler(), fD.Responses);
                Dispatch(dP, new PrologueEpilogueConversationHandler(), fD.Responses);
                Dispatch(dP, new PrologueEpilogueConversationHandler(), fD.Responses);
                Check("E2.白名单命中 ⇒ **每次**都打（三个类型各连调两次 ⇒ 各 2 行）",
                      CountLines("handler=ConversationHandler") == 2
                      && CountLines("handler=NarrationConversationHandler") == 2
                      && CountLines("handler=PrologueEpilogueConversationHandler") == 2,
                      "行数=" + CountLines("handler=ConversationHandler") + "/"
                      + CountLines("handler=NarrationConversationHandler") + "/"
                      + CountLines("handler=PrologueEpilogueConversationHandler"));
                
                
                var fOther = BuildMenu(
                    new[] { "0x0100000600048E09", "0x0100000600048E01", "0x0100000600048E1C" },
                    new[] { "“What urgent matter?”", "“Very well. Let's wait.”", "“That's a couple of minutes less of Lileas. Great.”" });
                Oikonomia.T1HandlerDiag.ResetSeen();
                Log.Lines.Clear();
                Dispatch(dC, fOther.Handler, fOther.Responses);
                Dispatch(dC, fOther.Handler, fOther.Responses);
                Check("E2b.非本屏菜单连调两次 ⇒ 仍只 1 行（每类型首次去重仍在，不刷屏）",
                      CountLines("handler=ConversationHandler") == 1 && CountLines("T1白名单=否") == 1,
                      "行数=" + CountLines("handler=ConversationHandler") + " 白名单=否 行数=" + CountLines("T1白名单=否")
                      + "｜日志=" + OneLine(Log.Find("[t1diag] handler=")));
                
                Log.Lines.Clear();
                Dispatch(dC, fD.Handler, fD.Responses);
                Dispatch(dC, fD.Handler, fD.Responses);
                Check("E3.白名单命中 ⇒ 两次都打出「T1白名单=是」（判据行不再被首行去重吞掉）",
                      CountLines("T1白名单=是") == 2
                      && Log.Has("ids=[0x010000000002EE9B, 0x010000000002EEA3]"),
                      "白名单=是 行数=" + CountLines("T1白名单=是")
                      + "｜日志=" + OneLine(Log.Find("[t1diag] handler=")));

                
                Check("E4.诊断不写任何东西：候选/平行表仍是 2/2/2",
                      fD.G.Choices.Count == 2 && fD.G.InstructionPaths.Count == 2 && fD.G._positions.Count == 2,
                      "Choices=" + fD.G.Choices.Count + "/" + fD.G.InstructionPaths.Count + "/" + fD.G._positions.Count);

                
                Oikonomia.T1HandlerDiag.ResetSeen();
                bool diagThrew = false;
                try { Dispatch(dC, null, null); } catch { diagThrew = true; }
                Check("E5.诊断回调拿到 null 实参也不抛（异常已吞）", !diagThrew, "threw=" + diagThrew);

                
                PatchBus.Reset();
                Log.Lines.Clear();
                Oikonomia.T1HandlerDiag.Uninstall();
                Oikonomia.T1Both4.Uninstall();
                bool instE = Install("engine", true);
                var fN = BuildT1Menu();
                Dispatch(FindSub("NarrationConversationHandler"), new NarrationConversationHandler(), fN.Responses);
                Check("E6.NarrationConversationHandler 收到 T1 屏 ⇒ 三张平行表 3/3/3（旧实现这里什么都不会发生）",
                      instE && fN.G.Choices.Count == 3 && fN.G.InstructionPaths.Count == 3 && fN.G._positions.Count == 3,
                      "Choices=" + fN.G.Choices.Count + "/" + fN.G.InstructionPaths.Count + "/" + fN.G._positions.Count
                      + "｜日志=" + OneLine(Log.Find("[t1v4][inject]")));
                Check("E7.日志 type=NarrationConversationHandler（一眼看出是哪个类）",
                      Log.Has("type=NarrationConversationHandler"), "日志=" + OneLine(Log.Find("[t1v4][menu]")));

                
                var fP2 = BuildT1Menu();
                Dispatch(FindSub("PrologueEpilogueConversationHandler"), new PrologueEpilogueConversationHandler(), fP2.Responses);
                Check("E8.PrologueEpilogueConversationHandler 收到 T1 屏 ⇒ 三张平行表 3/3/3",
                      fP2.G.Choices.Count == 3 && fP2.G.InstructionPaths.Count == 3 && fP2.G._positions.Count == 3,
                      "Choices=" + fP2.G.Choices.Count + "/" + fP2.G.InstructionPaths.Count + "/" + fP2.G._positions.Count);

                
                var fX = BuildT1Menu();
                Log.Lines.Clear();
                Dispatch(FindSub("ConversationHandler"), fX.Handler, fX.Responses);
                int afterFirst = fX.G.Choices.Count;
                Dispatch(FindSub("NarrationConversationHandler"), new NarrationConversationHandler(), fX.Responses);
                Check("E9.同一屏被两个 handler 连着调到 ⇒ 仍然只有 3 条（幂等闸挡住重复注入）",
                      afterFirst == 3 && fX.G.Choices.Count == 3
                      && fX.G.InstructionPaths.Count == 3 && fX.G._positions.Count == 3,
                      "第一次=" + afterFirst + " 第二次=" + fX.G.Choices.Count + "｜日志=" + OneLine(Log.Find("ALREADY")));

                
                var fG = BuildT1Menu();
                Log.Lines.Clear();
                Oikonomia.T1Both4.TryInject(fG.Responses, fG.Handler, "IConversationHandler");
                Check("E10.IConversationHandler 进 HandlerType 闸门 ⇒ 拒绝（只允许三个具体类）",
                      fG.G.Choices.Count == 2 && Log.Has("只允许"),
                      "Choices=" + fG.G.Choices.Count + "｜日志=" + OneLine(Log.Find("只允许")));
                R.AppendLine();
            }
            else
            {
                R.AppendLine("G 安全网：本跑是 " + mode + " 模式（" + (mode == HeadMode ? "HEAD 态没有任何钩子" : "历史路线 C **刻意**没有这些闸门") + "）⇒ 跳过。");
                R.AppendLine();
            }

            
            Console.WriteLine(R.ToString());
            bool ok = _fail == 0;
            Console.WriteLine("  说明：本装置只证明「生产源码在 4.0.0 形状的候选表上行为正确」。");
            Console.WriteLine("        真机上的渲染行数 / 实际调用者 / Lua 落值 ⇒ 见报告 §7 的人类一分钟判据。");
            Console.WriteLine("═══ 结果：" + (ok ? _pass + "/" + (_pass + _fail) + " 全部通过 ✓" : (_pass + "/" + (_pass + _fail) + " ✘（fail=" + _fail + "）"))
                              + " ═══");
            Console.WriteLine("=== SUMMARY pass=" + _pass + " fail=" + _fail + " mode=" + mode + " ===");
            return ok ? 0 : 1;
        }

        
        
        

        private static string ParseMode(string[] args)
        {
            if (args != null)
                foreach (var a in args)
                {
                    var s = (a ?? "").Trim().ToLowerInvariant();
                    if (s == Oikonomia.T14.UiMode) return Oikonomia.T14.UiMode;
                    if (s == Oikonomia.T14.EngineMode) return Oikonomia.T14.EngineMode;
                    if (s == HeadMode) return HeadMode;
                }
            return Oikonomia.T14.EngineMode;   
        }

        private static bool Install(string mode, bool enabled)
        {
            var h = new HarmonyLib.Harmony("T1Both4Test");
            Oikonomia.T1Both4.Uninstall();
            Oikonomia.T1Both4.Install(h, typeof(Oikonomia.T1Both4).Assembly, Log,
                                      () => enabled, () => Label, () => mode);
            return Oikonomia.T1Both4.Installed;
        }

        private sealed class Fixture
        {
            public FlowRunner Runner;
            public FlowRunner.GatheredChoices G;
            public ConversationHandler Handler;
            public Il2CppSystem.Collections.Generic.List<Choice> Responses;
        }

        
        private static Fixture BuildT1Menu(string omitNode = null, bool halfBroken = false,
            bool proxyValues = false, string dropProxyTarget = null, string parentOverride = null)
            => BuildMenu(new[] { HwCand, RwCand }, new[] { "我已决定实施 H-3 公路项目，以改善贫困地区的基础设施。",
                                                          "我已决定实施 L-1 高铁项目，以改善我们最具生产力的城市之间的连接。" },
                         omitNode, halfBroken, proxyValues, dropProxyTarget, parentOverride);

        private static Fixture BuildMenu(string[] candidateIds, string[] menuTexts,
            string omitNode = null, bool halfBroken = false,
            bool proxyValues = false, string dropProxyTarget = null, string parentOverride = null)
        {
            VeinsRuntimeManager.Reset();
            VeinsLua.Reset();

            
            var frags = new FlowDialogueFragmentData[candidateIds.Length];
            for (int i = 0; i < candidateIds.Length; i++)
            {
                string instr = candidateIds[i] == RwCand ? RwInstr : HwInstr;
                frags[i] = new FlowDialogueFragmentData
                {
                    Id = candidateIds[i],
                    Parent = parentOverride ?? DlgId,
                    Text = menuTexts[i],
                    MenuText = menuTexts[i],
                    Position = new FlowNodeData.FlowPosition { x = 25000f + i * 4f, y = 1500f + i * 430f },
                    OutputPins = Pins(instr),
                };
            }
            var hwInstr = new FlowInstructionData { Id = HwInstr, Parent = DlgId, Expression = HwExpr, DisplayName = HwExpr };
            var rwInstr = new FlowInstructionData { Id = RwInstr, Parent = DlgId, Expression = RwExpr, DisplayName = RwExpr };
            
            
            
            var merge = new FlowDialogueFragmentData
            {
                Id = RejoinNode, Parent = DlgId,
                Text = "\"谈判将于今年年中开始。您可以将合同授予您选择的公司。\"",
                MenuText = "",
                Position = new FlowNodeData.FlowPosition { x = 27951f, y = 1750f },
                OutputPins = Pins("0x010000000002EEEC"),
            };
            
            var lookOff = new FlowInstructionData
            {
                Id = LookOffNode, Parent = DlgId,
                Expression = "LookAtModeOff();", DisplayName = "LookAtModeOff();",
                Position = new FlowNodeData.FlowPosition { x = 27650f, y = 1725f },
                OutputPins = Pins(RejoinNode),
            };

            var all = new Dictionary<string, FlowNodeData>(StringComparer.Ordinal);
            void Put(FlowNodeData n)
            {
                if (n.Id == omitNode) return;
                if (!proxyValues) { all[n.Id] = n; return; }
                
                all[n.Id] = new FlowNodeDataProxy
                {
                    Id = n.Id,
                    Target = (n.Id == dropProxyTarget) ? null : n,
                };
            }
            for (int i = 0; i < frags.Length; i++) Put(frags[i]);
            Put(hwInstr); Put(rwInstr); Put(lookOff); Put(merge);
            VeinsRuntimeManager.AllNodes = all;

            
            var g = new FlowRunner.GatheredChoices();
            var runner = new FlowRunner { _pendingChoices = g, _isRunning = true };
            VeinsRuntimeManager._runner = runner;

            for (int i = 0; i < frags.Length; i++)
            {
                string instr = candidateIds[i] == RwCand ? RwInstr : HwInstr;
                var crossed = new Il2CppSystem.Collections.Generic.List<string>();
                if (all.ContainsKey(instr)) crossed.Add(instr);
                g.Add(frags[i], frags[i].MenuText, crossed);
            }

            if (halfBroken)
            {
                
                
                var hb = new HalfBrokenGatheredChoices();
                hb.Seed(g);
                runner._pendingChoices = hb;
                g = hb;
            }

            return new Fixture
            {
                Runner = runner,
                G = g,
                Handler = new ConversationHandler(),
                Responses = g.Choices,      
            };
        }

        private static Il2CppSystem.Collections.Generic.List<FlowNodeData.FlowOutputPin> Pins(string nextId)
        {
            var next = new Il2CppSystem.Collections.Generic.List<string>();
            next.Add(nextId);
            var pin = new FlowNodeData.FlowOutputPin { NextNodeIds = next };
            var pins = new Il2CppSystem.Collections.Generic.List<FlowNodeData.FlowOutputPin>();
            pins.Add(pin);
            return pins;
        }

        
        private static void Dispatch(PatchBus.Rec sub, object handler, object responses)
        {
            if (sub == null || sub.Callback == null)
            {
                R.AppendLine("    · ⚠ 没有任何订阅可派发（HEAD 态：4.0.0 上一个钩子都没挂上）⇒ 引擎侧一行都不会变");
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

        
        private static int CountLines(string needle)
        {
            int n = 0;
            foreach (var l in Log.Lines)
                if (l != null && l.IndexOf(needle, StringComparison.Ordinal) >= 0) n++;
            return n;
        }

        
        private static string OwnerPrioFmt()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < PatchBus.Subs.Count; i++)
            {
                if (i > 0) sb.Append("｜");
                sb.Append(PatchBus.Subs[i].Owner).Append("@p").Append(PatchBus.Subs[i].Priority);
            }
            return sb.Length == 0 ? "(无订阅)" : sb.ToString();
        }

        
        private sealed class HalfBrokenGatheredChoices : FlowRunner.GatheredChoices
        {
            
            public void Seed(FlowRunner.GatheredChoices src)
            {
                foreach (var c in src.Choices.Snapshot()) Choices.Add(c);
                foreach (var p in src.InstructionPaths.Snapshot()) InstructionPaths.Add(p);
                foreach (var pos in src._positions.Snapshot()) _positions.Add(pos);
            }

            public override void Add(FlowDialogueFragmentData fragment, string label,
                Il2CppSystem.Collections.Generic.List<string> crossed)
            {
                Choices.Add(new Choice { NodeId = fragment.Id, MenuText = label, Index = Choices.Count });
                
            }
        }

        
        private static void Check(string name, bool ok, string detail)
        {
            if (ok) { _pass++; R.AppendLine("  [PASS] " + name + "｜" + detail); }
            else { _fail++; R.AppendLine("  [FAIL] " + name + "｜" + detail); }
        }

        private static string[] SafeCrossed(FlowRunner.GatheredChoices g, int index)
        {
            try
            {
                var l = g.InstructionPaths.get_Item(index);
                if (l == null) return null;
                var outp = new string[l.Count];
                for (int i = 0; i < l.Count; i++) outp[i] = l.get_Item(i);
                return outp;
            }
            catch { return null; }
        }

        private static bool Contains(string[] arr, string v)
        {
            if (arr == null) return false;
            foreach (var s in arr) if (string.Equals(s, v, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static string Fmt(string[] arr)
            => arr == null ? "(取不到)" : "[" + string.Join(", ", arr) + "]";

        private static string OneLine(string s)
            => s == null ? "（没有这一行）" : (s.Length > 220 ? s.Substring(0, 220) + "…" : s);

        private static string[] ParamNames(MethodBase m)
        {
            var ps = m.GetParameters();
            var outp = new string[ps.Length];
            for (int i = 0; i < ps.Length; i++) outp[i] = ps[i].ParameterType.Name;
            return outp;
        }

        private static int CountSameName(string name)
        {
            int n = 0;
            foreach (var t in new[] { typeof(ConversationHandler), typeof(NarrationConversationHandler),
                                      typeof(PrologueEpilogueConversationHandler), typeof(IConversationHandler) })
                foreach (var m in t.GetMethods())
                    if (m.Name == name) n++;
            return n;
        }
    }
}
