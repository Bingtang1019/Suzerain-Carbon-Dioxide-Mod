using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Logging;
using Oikonomia;

namespace PlayerLogFarmLatchTest
{
    






























    internal static class Program
    {
        private static ManualLogSource _log;
        private static int _pass, _fail;
        private static readonly StringBuilder Rep = new StringBuilder();

        private static readonly string[] EarlySeven =
        {
            "BaseGame.OI_Dec_ForeignSeizureSigned",
            "BaseGame.Policy_Economy_RegionalInvestment_Pillar_GreaterHolsord",
            "BaseGame.Policy_Economy_RegionalInvestment_Pillar_Nargis",
            "BaseGame.Policy_Economy_RegionalInvestment_Pillar_Gelsland",
            "BaseGame.Decision_Turn06_RegionalInvestment_Pillar_DontInvest",
            "BaseGame.Bill_OI_Placeholder_Signed",
            "BaseGame.Bill_OI_Placeholder_Vetoed",
        };

        private static int Main()
        {
            try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
            _log = new ManualLogSource();
            
            ArticyVars.Init(typeof(ArticyVars).Assembly, _log);
            OiLua.Init(_log);
            FarmingMode.Init(_log);
            EconRuleLatches.Init(_log);

            ScenarioC_DeclareRetry();
            ScenarioA_FarmSeed();
            ScenarioB_EconLatch();

            Console.WriteLine(Rep.ToString());
            Console.WriteLine("CHECKS total=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
            Console.WriteLine("VERDICT " + (_fail == 0 ? "GREEN" : "RED"));
            return _fail == 0 ? 0 : 1;
        }

        
        
        
        private static void ScenarioC_DeclareRetry()
        {
            Section("C 早期声明表未就绪（7 个开局名字）⇒ 补登记");
            FakeEngine.Reset(engineReady: true);
            FakeEngine.ConvertWorks = false;      
            _log.Lines.Clear();

            for (int i = 0; i < EarlySeven.Length; i++) ArticyVars.DeclareBool(EarlySeven[i]);
            
            for (int i = 0; i < 18; i++) ArticyVars.DeclareBool("BaseGame.OI_Test_Decl" + i.ToString("00"));

            int badCount = 0;
            for (int i = 0; i < _log.Lines.Count; i++)
                if (_log.Lines[i].Contains("引擎侧=✘（仅本地台账）")) badCount++;
            Check("C1 25 个名字此刻全判成「仅本地台账」（✘ 行 " + badCount + "/25）", badCount == 25,
                "实际 ✘ 行=" + badCount);

            string sumBefore = LastSummary();
            Check("C2 summary 把「仅本地台账」当**当前值**报（此时确实全是待补）",
                sumBefore != null && sumBefore.Contains("仅本地台账=25"),
                sumBefore ?? "(没有 summary 行)");

            
            FakeEngine.ConvertWorks = true;
            _log.Lines.Clear();
            ArticyVars.DeclareBool("BaseGame.OI_TestDrainTrigger");

            bool asked;
            int inTable = 0;
            for (int i = 0; i < EarlySeven.Length; i++)
                if (ArticyVars.InEngineNameTable(EarlySeven[i], out asked) && asked) inTable++;
            Check("C3 ★ 引擎恢复后，此前欠的 7 个名字被**下一次 DeclareBool** 补登记进 LuaEngine._variableNames（" + inTable + "/7）",
                inTable == EarlySeven.Length, "在表里=" + inTable + "/7 ｜日志尾=" + LogTail(4));

            bool backfillLogged = false;
            for (int i = 0; i < _log.Lines.Count; i++)
                if (_log.Lines[i].Contains("补登记")) { backfillLogged = true; break; }
            Check("C4 ★ 日志里有「补登记 k 个」的回执（✘ 不能是终态；要能一眼看出债还了）", backfillLogged,
                backfillLogged ? "" : "日志里没有任何「补登记」行");

            
            for (int i = 0; i < 24; i++) ArticyVars.DeclareBool("BaseGame.OI_Test_Decl2_" + i.ToString("00"));
            string sumAfter = LastSummary();
            Check("C5 ★ summary 分开报「历史累计」与「**当前**待补」（债清后当前待补=0）",
                sumAfter != null && sumAfter.Contains("当前待补=0"),
                sumAfter ?? "(没有 summary 行)");
        }

        
        
        
        private static void ScenarioA_FarmSeed()
        {
            Section("A 农业首次播种（自给=true / 多样=false / 闸=true）");
            FakeEngine.Reset(engineReady: true);
            _log.Lines.Clear();
            FarmingMode.Declare();

            
            bool ranGameVar = OiLua.RunInstant("BaseGame.Sordland_HUDStat_PersonalWealth_Max = 200;");
            int? wealth = null;
            if (VeinsRuntimeManager.Variables.ContainsKey("BaseGame.Sordland_HUDStat_PersonalWealth_Max"))
            {
                var v = VeinsRuntimeManager.Variables["BaseGame.Sordland_HUDStat_PersonalWealth_Max"].Value;
                if (v is int iv) wealth = iv;
            }
            Check("A1 对照：点号形态写**原版**变量 ⇒ 落地（真机 wealth 行 ok=True 回读=200）",
                ranGameVar && wealth == 200, "ran=" + ranGameVar + " 回读=" + (wealth.HasValue ? wealth.Value.ToString() : "null"));

            _log.Lines.Clear();
            FarmingMode.Seed("读档/新战役");

            bool? self = FakeEngine.ReadBool(FarmingMode.SelfSuff);
            bool? div = FakeEngine.ReadBool(FarmingMode.Diverse);
            bool? latch = FakeEngine.ReadBool(FarmingMode.SeedLatch);
            Check("A2 ★ 播种后三枚都**真的在活值表里**：自给=true 多样=false 闸=true",
                self == true && div == false && latch == true,
                "自给=" + T(self) + " 多样=" + T(div) + " 闸=" + T(latch));

            string seedLine = LastLine("[farm] 首次播种");
            Check("A3 ★ 播种日志判据 = 不变量=OK（不是 VIOLATED）",
                seedLine != null && seedLine.Contains("不变量=OK"),
                seedLine ?? "(没有播种行)");

            
            _log.Lines.Clear();
            FarmingMode.Seed("读档/新战役");
            bool skipped = false;
            for (int i = 0; i < _log.Lines.Count; i++)
                if (_log.Lines[i].Contains("播种闩=真")) { skipped = true; break; }
            Check("A4 幂等：闸已真 ⇒ 第二次 Seed 跳过（不重播）", skipped,
                skipped ? "" : "第二次 Seed 没有跳过");
        }

        
        
        
        private static void ScenarioB_EconLatch()
        {
            Section("B 起算闩置真（腐敗条：触发变量=真 ⇒ 闩置真）");
            FakeEngine.Reset(engineReady: true);
            EconRuleLatches.DeclareAll();
            FakeEngine.SetGameVar(EconRules.Corruption, true);   
            _log.Lines.Clear();

            EconRuleLatches.ObserveAfterSettle(1);

            bool? latch = FakeEngine.ReadBool(EconRules.LatchCorruption);
            Check("B1 ★ 闩 BaseGame.OI_CorruptionOn 真的在活值表里且为真", latch == true,
                "回读=" + T(latch));

            string line = LastLine("[econrules][latch] ★ 起算闩置真");
            Check("B2 ★ 日志判据 = 回读 1/1（不是「回读 0/1」）",
                line != null && line.Contains("回读 1/1"),
                line ?? "(没有置闸行)");

            
            int writesBefore = FakeEngine.Writes.Count;
            _log.Lines.Clear();
            EconRuleLatches.ObserveAfterSettle(2);
            int writesAfter = FakeEngine.Writes.Count;
            Check("B3 幂等：闩已真 ⇒ 下一回合边界不再写（不会每回合空转）",
                writesAfter == writesBefore, "新增写=" + (writesAfter - writesBefore));
        }

        
        private static string T(bool? v) { return v.HasValue ? (v.Value ? "真" : "假") : "空(不存在)"; }

        private static string LogTail(int n)
        {
            var sb = new StringBuilder();
            for (int i = Math.Max(0, _log.Lines.Count - n); i < _log.Lines.Count; i++)
            {
                if (sb.Length > 0) sb.Append(" >> ");
                sb.Append(_log.Lines[i]);
            }
            return sb.ToString();
        }

        private static string LastLine(string needle)
        {
            for (int i = _log.Lines.Count - 1; i >= 0; i--)
                if (_log.Lines[i].Contains(needle)) return _log.Lines[i];
            return null;
        }

        private static string LastSummary()
        {
            return LastLine("[OI][vars][summary]");
        }

        private static void Section(string s)
        {
            Rep.AppendLine();
            Rep.AppendLine("── " + s + " ──");
        }

        private static void Check(string name, bool ok, string detail)
        {
            if (ok) _pass++; else _fail++;
            string line = (ok ? "  [PASS] " : "  [FAIL] ") + name + (string.IsNullOrEmpty(detail) ? "" : "  ⟵ " + detail);
            Rep.AppendLine(line);
            Console.WriteLine(line);
        }
    }
}
