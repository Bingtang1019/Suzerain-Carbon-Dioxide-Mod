

























using System;
using System.Collections.Generic;
using Oikonomia;

namespace Mega2SequenceTest
{
    
    internal sealed class World
    {
        internal readonly string[] Cities = { "Sordland_City_Benfi", "Sordland_City_Conriat", "Sordland_City_Morna", "Sordland_City_Sarna" };
        internal readonly string[] Status =
        {
            "Progress_InternationalAirport", "Progress_IndustrialZone", "Progress_SeaPort", "Progress_AgriculturalZone"
        };
        internal readonly string[] Names = { "Benfi", "Conriat", "Morna", "Sarna" };

        internal Mega2Core.Tri[] Flags = { Mega2Core.Tri.False, Mega2Core.Tri.False, Mega2Core.Tri.False, Mega2Core.Tri.False };
        internal readonly List<string>[] Lists = new List<string>[4];
        internal readonly Dictionary<string, int> Pct = new Dictionary<string, int>(StringComparer.Ordinal);

        
        internal bool TokenManagerAlive;
        
        internal bool EntityReady;
        
        internal bool TokenDataReady;

        internal World()
        {
            for (int i = 0; i < 4; i++)
            {
                Lists[i] = new List<string>();
                Pct[Status[i]] = 0;
                TokenDataReady = true;
            }
        }

        internal bool Has(int i, string s) { return Lists[i].Contains(s); }
        internal int HitCount(int i, string s) { int c = 0; foreach (var x in Lists[i]) if (x == s) c++; return c; }
    }

    



    internal sealed class Runner
    {
        private readonly Mega2Core.Capabilities _caps;
        private readonly Mega2Core.Verdict _verdict;
        private bool _done;
        private int _lastMs = int.MinValue / 2;
        private int _lastN = int.MinValue, _lastM = int.MinValue;
        private readonly int _total = 4;

        internal string LastLine = "";
        internal string LastTally = "";
        internal int Attached;      
        internal int Completed;     
        internal int Wrote;         
        internal string LastVerdictText = "";

        internal Runner(Mega2Core.Inventory inv)
        {
            _caps = Mega2Core.Resolve(inv);
            _verdict = Mega2Core.Judge(_caps);
            LastVerdictText = _verdict.ToString() + " leg=" + _caps.PrimaryLeg
                            + " flags=" + _caps.FlagsReadable + " tokenData=" + _caps.TokenDataReadable;
        }

        
        internal bool Attempt(World w, int nowMs, int throttleMs)
        {
            if (!Mega2Core.ShouldAttempt(true, _done, nowMs, _lastMs, throttleMs)) return false;
            _lastMs = nowMs;
            SelfHeal(w, "tick");
            return true;
        }

        internal void SaveHook(World w, string where) { SelfHeal(w, where); }

        private void SelfHeal(World w, string where)
        {
            
            if (_verdict == Mega2Core.Verdict.HardGap) { _done = false; return; }   
            if (!w.TokenManagerAlive) return;

            
            int n = 0, unknown = 0;
            for (int i = 0; i < 4; i++)
            {
                if (w.Flags[i] == Mega2Core.Tri.True) n++;
                else if (w.Flags[i] == Mega2Core.Tri.Unknown) unknown++;
            }
            if (n == 0 && unknown == 0) return;

            
            bool siblingDone = false;
            for (int i = 0; i < 4; i++)
            {
                if (w.Flags[i] != Mega2Core.Tri.True) continue;
                if (w.Has(i, w.Status[i])) continue;
                if (w.Pct[w.Status[i]] > 0) { siblingDone = true; break; }
            }

            int attached = 0, completed = 0, wrote = 0, forced = 0, orphan = 0;
            for (int i = 0; i < 4; i++)
            {
                bool listKnown = w.TokenDataReady;
                bool has = listKnown && w.Has(i, w.Status[i]);
                int pct = w.EntityReady ? w.Pct[w.Status[i]] : 0;
                var act = Mega2Core.Decide(w.Flags[i], listKnown, has, pct, false, siblingDone);

                switch (act)
                {
                    case Mega2Core.Act.Attach:
                        
                        if (_caps.PrimaryLeg == Mega2Core.Legs.None) { }
                        else { w.Lists[i].Add(w.Status[i]); wrote++; attached++; }
                        break;
                    case Mega2Core.Act.RepairSchedule:
                        if (Mega2Core.CountsAttached(act)) attached++;
                        break;
                    case Mega2Core.Act.CompleteAttached:
                    case Mega2Core.Act.CompleteAbsent:
                        if (has) w.Lists[i].Remove(w.Status[i]);
                        w.Lists[i].Add("City_RapidGrowth");
                        w.Pct[w.Status[i]] = 100;
                        completed++; forced++;
                        break;
                    case Mega2Core.Act.MarkCompleted:
                        completed++;
                        break;
                    case Mega2Core.Act.Orphan:
                        orphan++;
                        break;
                }
            }

            Attached = attached; Completed = completed; Wrote = wrote;

            
            bool identity = Mega2Core.Identity(n, attached, completed, unknown);
            if (Mega2Core.ShouldSetDone(identity, n, _total)) _done = true;
            bool mismatch = !identity;

            
            bool refresh = Mega2Core.ShouldRefreshHud(wrote > 0, forced > 0, mismatch);
            if (!Mega2Core.ShouldLogSummary(wrote > 0, n, attached, _lastN, _lastM)) { LastLine = ""; return; }
            _lastN = n; _lastM = attached;

            int hubBuilt = attached - wrote;
            if (hubBuilt < 0) hubBuilt = 0;
            LastLine = Mega2Core.MultiSelectLine(n, hubBuilt, wrote, completed, 0)
                     + "｜refresh=" + refresh + "｜orphan=" + orphan;
        }

        internal void SetTally(int candidates, int success, int fail)
        {
            LastTally = Mega2Core.InstallTally(candidates, success, fail);
        }

        internal bool Done { get { return _done; } }
    }

    internal static class Program
    {
        private static int _checks, _passed, _failed;
        
        private static bool _before;

        private static void Check(string name, bool ok, string detail)
        {
            _checks++;
            if (ok) { _passed++; Console.WriteLine("  PASS  " + name + (detail.Length > 0 ? "   " + detail : "")); }
            else { _failed++; Console.WriteLine("  FAIL  " + name + "   <<< " + detail); }
        }

        private static int Main(string[] args)
        {
            try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }
            for (int i = 0; i < args.Length; i++)
                if (string.Equals(args[i], "--before", StringComparison.Ordinal)) _before = true;
            Console.WriteLine("Mega2SequenceTest —— 第二巨构多选「读口自愈」序列装置");
            Console.WriteLine("生产源码：src\\Oikonomia\\Mega2Core.cs（Link 编译，非副本）");
            Console.WriteLine("臂 = " + (_before
                ? "BEFORE（用例 3B 的旧记账：lu/aw 是失败数却被 good += ）"
                : "AFTER（生产 Mega2Core.InstallLedger：候选/成功/失败/跳过 四桶）"));
            Console.WriteLine("");

            var inv = Mega2Core.Inventory400();
            Console.WriteLine("[环境] 生产码自报的 4.0.0 类型清单：ArticyLuaHelper=" + inv.ArticyLuaHelper
                + " VeinsLuaHelper=" + inv.VeinsLuaHelper + " AddTokenStatus3=" + inv.AddTokenStatus3
                + " AddTokenStatusImmediately=" + inv.AddTokenStatusImmediately
                + " OnStatusAdded=" + inv.OnStatusAdded + " EntityUpdateCtor3=" + inv.EntityUpdateCtor3
                + " EntityUpdateSetters=" + inv.EntityUpdateSetters);
            Console.WriteLine("");

            
            Console.WriteLine("[用例 1] 解析策略：4.0.0 清单 ⇒ 读旗/写腿都必须还在");
            var caps = Mega2Core.Resolve(inv);
            var verdict = Mega2Core.Judge(caps);
            Console.WriteLine("         Resolve ⇒ flags=" + caps.FlagsReadable + " tokenData=" + caps.TokenDataReadable
                + " legs=" + caps.WriteLegs + " primary=" + caps.PrimaryLeg + " ⇒ Verdict=" + verdict);
            Check("1.1 读旗可用", caps.FlagsReadable, "flagsReadable=" + caps.FlagsReadable);
            Check("1.2 读列表可用", caps.TokenDataReadable, "tokenDataReadable=" + caps.TokenDataReadable);
            Check("1.3 至少一条写腿", caps.WriteLegs != Mega2Core.Legs.None, "legs=" + caps.WriteLegs);
            Check("1.4 总开关不是 HardGap", verdict != Mega2Core.Verdict.HardGap, "verdict=" + verdict);
            Check("1.5 总开关 = Ok", verdict == Mega2Core.Verdict.Ok, "verdict=" + verdict);
            Console.WriteLine("");

            
            Console.WriteLine("[用例 2] 序列：Awake(实体未就绪) → LoadSaveFile(就绪) → TurnSave");
            {
                var w = new World();
                var r = new Runner(inv);
                
                for (int i = 0; i < 4; i++) w.Flags[i] = Mega2Core.Tri.True;
                
                w.Lists[0].Add(w.Status[0]);
                w.Pct[w.Status[0]] = 0;

                
                w.TokenManagerAlive = true; w.EntityReady = false;
                r.SaveHook(w, "TokenManager.Awake");
                Console.WriteLine("         调用1 TokenManager.Awake ⇒ " + Show(w));

                
                w.EntityReady = true;
                r.SaveHook(w, "LoadSaveFile");
                Console.WriteLine("         调用2 LoadSaveFile      ⇒ " + Show(w));

                
                r.SaveHook(w, "TurnSave");
                Console.WriteLine("         调用3 TurnSave          ⇒ " + Show(w));

                int carrying = 0;
                for (int i = 0; i < 4; i++) if (w.Has(i, w.Status[i])) carrying++;
                Check("2.1 四个城市都挂上施工效果（地图应出现 4 个图标）", carrying == 4,
                      "carrying=" + carrying + "/4  " + Show(w));
                Check("2.2 本菲的施工效果只出现 1 次（幂等）", w.HitCount(0, w.Status[0]) == 1,
                      "hits=" + w.HitCount(0, w.Status[0]));
                Check("2.3 恒等式 N==M+K 成立（本轮无已建成、无读不到）", r.Attached + r.Completed == 4,
                      "M=" + r.Attached + " K=" + r.Completed);
                Check("2.4 全 4 项判定齐了才允许收工", r.Done, "done=" + r.Done);
                Console.WriteLine("         末次汇总：\"" + r.LastLine + "\"");
                Console.WriteLine("         解析自证：" + r.LastVerdictText);
                Console.WriteLine("");

                
                Console.WriteLine("[用例 4] 玩家可见反馈（玩家原话：「没有可视化反馈」）");
                var line = Mega2Core.MultiSelectLine(4, 1, 3, 0, 0);
                Console.WriteLine("         MultiSelectLine(已选4, Hub已建1, 本轮补建3, 已建成0, 未生效0)");
                Console.WriteLine("           ⇒ \"" + line + "\"");
                Check("4.1 这条通道非空", line != null && line.Length > 0, "len=" + (line == null ? -1 : line.Length));
                Check("4.2 说清「已选 4 项」", line != null && line.Contains("已选 4"), "\"" + line + "\"");
                Check("4.3 说清「已补建 3 项」（补建结果不许静默）", line != null && line.Contains("已补建 3"), "\"" + line + "\"");
                Console.WriteLine("");

                
                Console.WriteLine("[用例 5] 序列：3 条旗读不到时不许宣布收工");
                var w5 = new World();
                var r5 = new Runner(inv);
                w5.TokenManagerAlive = true; w5.EntityReady = true;
                w5.Flags[0] = Mega2Core.Tri.True;
                w5.Flags[1] = Mega2Core.Tri.Unknown;
                w5.Flags[2] = Mega2Core.Tri.Unknown;
                w5.Flags[3] = Mega2Core.Tri.Unknown;
                w5.Lists[0].Add(w5.Status[0]);          

                r5.SaveHook(w5, "TurnSave");
                Console.WriteLine("         调用1（3 旗读不到）⇒ done=" + r5.Done + "  " + Show(w5));
                Check("5.1 有旗读不到时 **不许** 收工", !r5.Done, "done=" + r5.Done);

                
                for (int i = 1; i < 4; i++) w5.Flags[i] = Mega2Core.Tri.True;
                bool ran = r5.Attempt(w5, 5000, 2000);
                Console.WriteLine("         调用2 Tick(+5s) 跑了=" + ran + " ⇒ " + Show(w5));
                int carrying5 = 0;
                for (int i = 0; i < 4; i++) if (w5.Has(i, w5.Status[i])) carrying5++;
                Check("5.2 运行中重试仍活着（未被提前掐死）", ran, "ran=" + ran);
                Check("5.3 后补的 3 个建筑真的补上了", carrying5 == 4, "carrying=" + carrying5 + "/4  " + Show(w5));
                Console.WriteLine("");
            }

            
            Console.WriteLine("[用例 3] 安装计数：真机「成功 4 / 候选 5（失败 0）」自相矛盾");
            {
                var r = new Runner(inv);
                
                r.SetTally(7, 4, 3);
                Console.WriteLine("         候选=7 成功=4 失败=3 ⇒ \"" + r.LastTally + "\"");
                Check("3.1 分母是真实候选数 7", r.LastTally.Contains("候选 7"), "\"" + r.LastTally + "\"");
                Check("3.2 失败数是 3（不是 0）", r.LastTally.Contains("失败 3"), "\"" + r.LastTally + "\"");
                Check("3.3 算术自洽 成功+失败==候选", Mega2Core.TallyConsistent(7, 4, 3), "4+3 vs 7");
                Check("3.4 阳性对照：谓词会说不一致", !Mega2Core.TallyConsistent(5, 4, 0), "4+0 vs 5 ⇒ 应为 false");
                Console.WriteLine("");
            }

            
            
            
            
            
            
            
            
            
            Console.WriteLine("[用例 3B] 安装记账：旧记账把 Lua×2 + Awake×1 的**成功**算丢了（玩家日志 285/286）");
            {
                
                Func<bool, int> P = ok => ok ? 0 : 1;
                
                bool[] allOk = new bool[] { true, true, true, true, true, true, true };

                int candidates, good, fail, skip;
                if (_before)
                {
                    int miss = 0, gone = 0;
                    for (int i = 0; i < 4; i++) { if (!allOk[i]) miss++; gone += P(allOk[i]); }
                    int goodOld = 4 - gone;
                    int lu = 0, luaFail = 0, luaCandidates = 0;
                    for (int i = 4; i < 6; i++)
                    {
                        luaCandidates++;
                        int before = miss;
                        lu += P(allOk[i]);
                        if (miss > before) luaFail++;
                    }
                    goodOld += lu;                       
                    int aw = P(allOk[6]);
                    goodOld += aw;                       
                    candidates = 4 + luaCandidates + 1;
                    good = goodOld;
                    fail = gone + luaFail + 0;
                    skip = 0;
                }
                else
                {
                    
                    var led = new Mega2Core.InstallLedger();
                    for (int i = 0; i < 4; i++) { led.Candidate(); led.Outcome(P(allOk[i])); }   
                    for (int i = 4; i < 6; i++) { led.Candidate(); led.Outcome(P(allOk[i])); }   
                    led.Candidate(); led.Outcome(P(allOk[6]));                                   
                    candidates = led.Candidates; good = led.Ok; fail = led.Failed; skip = led.Skipped;
                }

                string tally = Mega2Core.InstallTally(candidates, good, fail, skip);
                Console.WriteLine("         7 个挂点全挂上 ⇒ \"" + tally + "\"");
                Check("3B.1 候选 = 7（4 存档 + 2 Lua + 1 Awake）", candidates == 7, "candidates=" + candidates);
                Check("3B.2 成功 = 7（7 个全挂上 ⇒ 成功不许算成 4）", good == 7,
                      "good=" + good + (_before ? "  ← BEFORE：lu/aw 是**失败数**（全成功 ⇒ 0）⇒ 被加进 good 的是 0" : ""));
                Check("3B.3 成功+失败+跳过 == 候选", Mega2Core.TallyConsistent(candidates, good, fail, skip),
                      good + "+" + fail + "+" + skip + " vs " + candidates);
                Check("3B.4 失败 = 0（7 个都没失败）", fail == 0, "fail=" + fail);
                Console.WriteLine("");

                
                var l1 = new Mega2Core.InstallLedger();      
                for (int i = 0; i < 3; i++) { l1.Candidate(); l1.Outcome(0); }
                l1.Candidate(); l1.Skip();                   
                Check("3B.5 HealOnLoad=false ⇒ 落**跳过**（3+0+1==4）", l1.Balanced && l1.Candidates == 4 && l1.Ok == 3 && l1.Skipped == 1,
                      l1.Tally());
                Check("3B.6 计数字符串会写「跳过 1」", l1.Tally().Contains("跳过 1"), "\"" + l1.Tally() + "\"");

                var l2 = new Mega2Core.InstallLedger();      
                for (int i = 0; i < 4; i++) { l2.Candidate(); l2.Outcome(1); }
                Check("3B.7 缺 PersistenceManager ⇒ 4 个候选**全算失败**（不是 1 失败 + 3 白算成功）",
                      l2.Balanced && l2.Ok == 0 && l2.Failed == 4, l2.Tally());

                var l3 = new Mega2Core.InstallLedger();      
                for (int i = 0; i < 2; i++) { l3.Candidate(); l3.Outcome(1); }
                Check("3B.8 缺 Lua 助手 ⇒ 2 个候选全失败", l3.Balanced && l3.Failed == 2, l3.Tally());

                
                var l4 = new Mega2Core.InstallLedger();
                for (int i = 0; i < 4; i++) { l4.Candidate(); l4.Outcome(0); }
                for (int i = 0; i < 2; i++) { l4.Candidate(); l4.Outcome(1); }
                l4.Candidate(); l4.Skip();
                Check("3B.9 混合桶：成功4+失败2+跳过1 == 候选7", l4.Balanced && l4.Candidates == 7,
                      l4.Tally());

                
                Check("3B.10 阳性对照：旧行「成功 4 / 候选 7（失败 0）」仍判不一致",
                      !Mega2Core.TallyConsistent(7, 4, 0), "4+0+0 vs 7 ⇒ false");
                Console.WriteLine("");
            }

            
            Console.WriteLine("[用例 6] 阴性对照：决策函数确实会拒绝");
            Check("6.1 旗为假 + 未挂 ⇒ 不补",
                  Mega2Core.Decide(Mega2Core.Tri.False, true, false, 0, false, false) == Mega2Core.Act.SkipFlagFalse,
                  Mega2Core.Decide(Mega2Core.Tri.False, true, false, 0, false, false).ToString());
            Check("6.2 旗为真 + 读不到列表 ⇒ 拒绝盲写",
                  Mega2Core.Decide(Mega2Core.Tri.True, false, false, 0, false, false) == Mega2Core.Act.RefuseBlindWrite,
                  Mega2Core.Decide(Mega2Core.Tri.True, false, false, 0, false, false).ToString());
            Check("6.3 旗为真 + pct>0 且已摘除 ⇒ 判已建成，不回挂",
                  Mega2Core.Decide(Mega2Core.Tri.True, true, false, 75, false, false) == Mega2Core.Act.MarkCompleted,
                  Mega2Core.Decide(Mega2Core.Tri.True, true, false, 75, false, false).ToString());
            Check("6.4 旗为假却已挂着 ⇒ 记 orphan",
                  Mega2Core.Decide(Mega2Core.Tri.False, true, true, 0, false, false) == Mega2Core.Act.Orphan,
                  Mega2Core.Decide(Mega2Core.Tri.False, true, true, 0, false, false).ToString());
            Check("6.5 恒等式：有读不到 ⇒ 不成立",
                  !Mega2Core.Identity(1, 1, 0, 3), "Identity(1,1,0,unknown=3)");

            
            Check("6.6 forceOn=false + 同批已有建成 ⇒ 仍按排程修（旧行为）",
                  Mega2Core.Decide(Mega2Core.Tri.True, true, true, 25, false, true) == Mega2Core.Act.RepairSchedule,
                  Mega2Core.Decide(Mega2Core.Tri.True, true, true, 25, false, true).ToString());
            Check("6.7 forceOn=true + 同批已有建成 + 还挂着 ⇒ 立刻收尾（同步完工）",
                  Mega2Core.Decide(Mega2Core.Tri.True, true, true, 25, true, true) == Mega2Core.Act.CompleteAttached,
                  Mega2Core.Decide(Mega2Core.Tri.True, true, true, 25, true, true).ToString());
            Check("6.8 forceOn=true + 同批已有建成 + 从未开工 ⇒ 直接建成",
                  Mega2Core.Decide(Mega2Core.Tri.True, true, false, 0, true, true) == Mega2Core.Act.CompleteAbsent,
                  Mega2Core.Decide(Mega2Core.Tri.True, true, false, 0, true, true).ToString());
            Check("6.9 forceOn=true 但同批没有已建成者 ⇒ 不强制（单建筑/新开局零影响）",
                  Mega2Core.Decide(Mega2Core.Tri.True, true, true, 25, true, false) == Mega2Core.Act.RepairSchedule,
                  Mega2Core.Decide(Mega2Core.Tri.True, true, true, 25, true, false).ToString());
            Console.WriteLine("");

            
            
            
            
            
            Console.WriteLine("[用例 7] 挂点选择：按参数个数签名选，多候选拒绝猜");
            {
                string w0, w1, w2, w3, w4, w5;

                int p0 = Mega2Core.PickCandidate(new int[0], null, out w0);
                Check("7.1 没有同名方法 ⇒ 无候选（-1）", p0 == Mega2Core.PickNoCandidate, "pick=" + p0 + " why=" + w0);

                int p1 = Mega2Core.PickCandidate(new[] { 1 }, null, out w1);
                Check("7.2 唯一候选 ⇒ 用它（不看签名）", p1 == 0, "pick=" + p1 + " why=" + w1);

                int p2 = Mega2Core.PickCandidate(new[] { 1, 2 }, new[] { 2 }, out w2);
                Check("7.3 两个重载 + 给的参数个数只命中一个 ⇒ 选它",
                      p2 == 1, "pick=" + p2 + "（[1,2] 里挑 2 参那个）why=" + w2);

                int p3 = Mega2Core.PickCandidate(new[] { 1, 2 }, null, out w3);
                Check("7.4 两个重载 + 没给签名 ⇒ **拒绝猜**（-2）",
                      p3 == Mega2Core.PickAmbiguous, "pick=" + p3 + " why=" + w3);

                int p4 = Mega2Core.PickCandidate(new[] { 1, 2 }, new[] { 1, 2 }, out w4);
                Check("7.5 两个重载 + 签名两个都命中 ⇒ 仍**拒绝猜**（-2）",
                      p4 == Mega2Core.PickAmbiguous, "pick=" + p4 + " why=" + w4);

                int p5 = Mega2Core.PickCandidate(new[] { 0, 3 }, new[] { 1, 2 }, out w5);
                Check("7.6 两个重载 + 给的签名一个都不命中 ⇒ 拒绝猜（-2）",
                      p5 == Mega2Core.PickAmbiguous, "pick=" + p5 + " why=" + w5);

                
                Check("7.7 阳性对照：7.3 的谓词换个 arity 就不再命中",
                      Mega2Core.PickCandidate(new[] { 1, 2 }, new[] { 1 }, out w5) == 0, "pick=0（[1,2] 里挑 1 参）");
            }
            Console.WriteLine("");

            Console.WriteLine("───────────────────────────────────────────────");
            Console.WriteLine("checks=" + _checks + " passed=" + _passed + " failed=" + _failed);
            Console.WriteLine(_failed == 0 ? "RESULT: GREEN" : "RESULT: RED");
            return _failed == 0 ? 0 : 1;
        }

        private static string Show(World w)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 4; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(w.Names[i]).Append('=').Append(w.Has(i, w.Status[i]) ? "挂着" : "空");
            }
            return sb.ToString();
        }
    }
}
