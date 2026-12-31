





































using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        
        
        private static readonly FirstMegaCore.Line[] FmLines = FirstMegaCore.Lines;
        private const int FmNirEdLo = FirstMegaCore.NirEdLo;
        private const int FmNirEdHi = FirstMegaCore.NirEdHi;
        private const int FmOldRegLo = FirstMegaCore.OldRegLo;
        private const int FmOldRegHi = FirstMegaCore.OldRegHi;
        private const int FmNewRegLo = FirstMegaCore.NewRegLo;
        private const int FmNewRegHi = FirstMegaCore.NewRegHi;
        private const int FmRegionAdd = FirstMegaCore.RegionAdd;
        private const bool FmAlsoBackfillOldSaves = FirstMegaCore.AlsoBackfillOldSaves;

        






        private const bool FmMegaImpliesRegion = true;

        
        
        
        private static bool _fmGateLogged;
        private static bool _fmAudited;
        private static bool _fmStartLogged;          
        private static bool _fmDeclFailLogged;
        private static HashSet<string> _fmNameWaitLogged;   
        private static bool _fmIoWarned;
        private static int[] _fmNote;                
        private static bool[] _fmSawNotYet;          

        private static bool _fmSideLoaded;
        private static int _fmSideHash;
        private static bool _fmSideStart;            
        private static bool _fmSideBothStart;        
        private static bool _fmSideDone;             
        private static bool _fmSideH3;               
        private static bool _fmSideL1;               
        private static bool _fmSideWarned;

        private const int FmNoteStart = 100;         
        private const int FmNoteDone = 101;

        
        private static string FmSidePath
        {
            get
            {
                try
                {
                    string snap = SnapshotPath;
                    string dir = Path.GetDirectoryName(snap);
                    string name = Path.GetFileName(snap) + ".mega.json";
                    return string.IsNullOrEmpty(dir) ? name : Path.Combine(dir, name);
                }
                catch { return "oik-mega.json"; }
            }
        }

        
        private static string FmLegacyRegionSidePath
        {
            get
            {
                try
                {
                    return Path.Combine(
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                     "Oikonomia"),
                        "int-mega-region-ed.json");
                }
                catch { return "oik-int-mega-region-ed.json"; }
            }
        }

        
        
        
        



        internal static void FirstMegaTurn(int turn)
        {
            try
            {
                if (Blocked) return;                    

                bool mega, region;
                if (!FmGate(out mega, out region)) return;

                
                if (!FmIoReady()) return;

                FmEnsureDeclared(region);

                if (mega)
                {
                    FmStartEd(turn);                    
                    FmDone(turn);                       
                }
                if (region)
                {
                    for (int i = 0; i < FmLines.Length; i++) FmRegion(FmLines[i], i, turn);   
                }

                FmReflushLatches();                     

                if (mega)
                {
                    
                    
                    try { MegaSyncTransportTier("turn"); } catch { }
                }
            }
            catch (Exception e)
            {
                _log.LogError("[OI][mega][fail] ✘✘ 第一巨构系统异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }
        }

        
        
        
        









        private static bool FmGate(out bool mega, out bool region)
        {
            mega = EconomyConfig.MegaBonusOn;
            bool regionSwitch = EconomyConfig.RegionEdOnTimeOn;
            
            
            
            region = regionSwitch || (mega && FmMegaImpliesRegion);

            if (!mega && !regionSwitch)
            {
                if (!_fmGateLogged)
                {
                    _fmGateLogged = true;
                    _log.LogInfo("[OI][mega][gate] [Mega] Enabled=false 且 [NewRegions] RegionEdOnTime=false"
                        + " ⇒ 第一巨构系统不参与（此行只打一次）");
                }
                return false;
            }

            if (region && !EconomyConfig.NewRegionsEnabledOn)
            {
                region = false;
                if (!_fmGateLogged)
                    _log.LogInfo("[OI][mega][gate] ⚠ [NewRegions] Enabled=false ⇒ 三新地区变量不存在"
                        + " ⇒ **只关沿线档（⑤）**，其余档照常（合并前是整功能一起关）");
            }

            if (!_fmGateLogged)
            {
                _fmGateLogged = true;
                _log.LogInfo("[OI][mega][gate] ★ 第一巨构系统（合并版）｜[Mega] Enabled=" + mega
                    + " 沿线档(RegionEdOnTime||Mega)=" + region
                    + "｜StartEd=" + EconomyConfig.MegaStartEdValue
                    + " BothEd=" + EconomyConfig.MegaBothEdValue
                    + " RegionEd=" + EconomyConfig.MegaRegionEdValue
                    + " GreenTransport=" + EconomyConfig.MegaGreenTransportValue
                    + " 老档补发=" + FmAlsoBackfillOldSaves);
                
                
                if (region)
                {
                    var sbg = new StringBuilder();
                    for (int i = 0; i < FmLines.Length; i++)
                    {
                        var ln = FmLines[i];
                        sbg.Append("｜").Append(ln.Label).Append("：判据=").Append(ln.Invest)
                           .Append(" && ").Append(ln.OnTime)
                           .Append(" 闩=").Append(ln.RegionLatch).Append(" 目标=");
                        for (int k = 0; k < ln.RegionVars.Length; k++)
                        {
                            if (k > 0) sbg.Append('+');
                            sbg.Append(ln.RegionLabels[k]);
                        }
                    }
                    _log.LogInfo("[OI][megared][gate] Enabled=true 加成=+" + FmRegionAdd
                        + " 老档补发=" + FmAlsoBackfillOldSaves + sbg
                        + "（★ 合并后本档只管沿线；全国ED/格鲁尼·贝吉亚/绿交通归 [Mega] Enabled）");
                }
                for (int i = 0; i < FmLines.Length; i++)
                {
                    var ln = FmLines[i];
                    _log.LogInfo("[OI][mega][gate] 判据 " + ln.Label
                        + "｜开工=" + ln.Invest
                        + "｜完工(含迟到)=" + FirstMegaCore.OpenedCriterion(ln)
                        + "｜准时=" + FirstMegaCore.OnTimeCriterion(ln)
                        + "｜沿线=" + string.Join("+", ln.RegionLabels) + "（各 +" + FmRegionAdd + "）"
                        + "｜闩=" + ln.RegionLatch);
                }
                _log.LogInfo("[OI][mega][gate] 全局闩｜开工=" + FirstMegaCore.LatchStart
                    + " 双线=" + FirstMegaCore.LatchBothStart + " 完工=" + FirstMegaCore.LatchDone);
                FmAudit();
            }
            return mega || region;
        }

        
        private static void FmAudit()
        {
            if (_fmAudited) return;
            _fmAudited = true;
            try
            {
                var errs = FirstMegaCore.SelfCheck();
                if (errs.Count == 0)
                {
                    _log.LogInfo("[OI][mega][audit] 内核自检 S1–S7 全过 ✓（归属表 / 准时旗分线 / 迟开旗在位 /"
                        + " 共用旗未进判据 / 闩唯一 / 终态 Lua 形态 / 值+闩同批）");
                }
                else
                {
                    for (int i = 0; i < errs.Count; i++)
                        _log.LogError("[OI][mega][audit] ✘ " + errs[i]);
                    _log.LogError("[OI][mega][audit] ✘✘ 内核自检失败 " + errs.Count + " 条 ⇒ 请把上面几行发回");
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][mega][audit] 自检异常：" + e.Message); }
        }

        
        private static bool FmIoReady()
        {
            if (_isTrue != null && _runInstant != null) return true;
            if (!_fmIoWarned)
            {
                _fmIoWarned = true;
                _log.LogError("[OI][mega][fail] ✘✘ Lua 句柄未就绪（ArticyLuaHelper.IsTrue / RunInstant = null）"
                    + " ⇒ 本次**一个都不写**（否则闩读不出来 ⇒ 会重复发）。请把本行发给开发者。");
            }
            return false;
        }

        
        
        
        
        
        private static void FmEnsureDeclared(bool region)
        {
            
            FmEnsureName(FirstMegaCore.LatchStart);
            FmEnsureName(FirstMegaCore.LatchBothStart);
            FmEnsureName(FirstMegaCore.LatchDone);
            for (int i = 0; i < FmLines.Length; i++)
            {
                var ln = FmLines[i];
                FmEnsureName(ln.RegionLatch);
                
                
                FmEnsureName(ln.OnTime);
                FmEnsureName(ln.LateOpen);
                if (region)
                    for (int k = 0; k < ln.RegionVars.Length; k++) FmEnsureName(ln.RegionVars[k]);
            }
        }

        

















        private static bool FmEnsureName(string name)
        {
            FirstMegaCore.NameEnsure r;
            bool ok = FirstMegaCore.EnsureName(FmNameTable, name, out r);   
            if (!ok && r.Gate == FirstMegaCore.NameGate.NeedDeclare)
                FmNameWait(name, r.Declared, r.RecheckAsked, r.RecheckInTable);
            return ok;
        }

        
        private sealed class FmNameTableAdapter : FirstMegaCore.INameTable
        {
            public bool InEngineNameTable(string name, out bool asked)
            { return ArticyVars.InEngineNameTable(name, out asked); }
            public bool TryIsDeclared(string name, out bool declared)
            { return ArticyVars.TryIsDeclared(name, out declared); }
            public bool DeclareBool(string name)
            { return ArticyVars.DeclareBool(name); }
        }
        private static readonly FirstMegaCore.INameTable FmNameTable = new FmNameTableAdapter();

        
        private static bool? FmReadBool(string name)
        {
            if (!FmEnsureName(name)) return null;
            return IsTrue(name + " == true");
        }

        
        
        
        private static void FmStartEd(int turn)
        {
            bool hw = IsTrue(FirstMegaCore.InvHighway);
            bool rw = IsTrue(FirstMegaCore.InvRailway);
            bool any = hw || rw;
            bool both = hw && rw;

            int startEd = EconomyConfig.MegaStartEdValue;
            int bothEd = EconomyConfig.MegaBothEdValue;

            if (!any)
            {
                FmNote(FmNoteStart, turn, 1, "开工档：两条都没开工 ⇒ 不发（" + FirstMegaCore.InvHighway + " / "
                    + FirstMegaCore.InvRailway + "）");
                return;
            }

            
            bool? startLatched = FmReadBool(FirstMegaCore.LatchStart);
            if (startLatched == null) { FmDeclFail(FirstMegaCore.LatchStart); return; }
            bool? bothLatched = FmReadBool(FirstMegaCore.LatchBothStart);
            if (bothLatched == null) { FmDeclFail(FirstMegaCore.LatchBothStart); return; }

            var plan = FirstMegaCore.PlanStartEd(any, both,
                startLatched.Value || _fmSideStart,
                bothLatched.Value || _fmSideBothStart,
                startEd, bothEd);

            
            if (plan.Start == FirstMegaCore.EdStep.GrantStart)
            {
                if (!FmGrantNirEd(plan.StartAdd, FirstMegaCore.LatchStart, turn,
                        (both ? "两条同时开工" : (hw ? "H-3 公路开工" : "L-1 铁路开工")), "开工档"))
                    return;                              
                _fmSideStart = true;
                FmSideSave();
                _fmStartLogged = true;
            }
            else if (plan.Start == FirstMegaCore.EdStep.MarkOnly)
            {
                FmNote(FmNoteStart, turn, 3, "开工档：加成 <= 0（StartEd=" + startEd + "）⇒ 只落闩不写数值"
                    + "｜闩回读=" + FmMarkLatch(FirstMegaCore.LatchStart));
                _fmSideStart = true;
                FmSideSave();
            }
            else if (!_fmStartLogged && turn >= 0 && plan.BothStep == FirstMegaCore.EdStep.None)
            {
                _fmStartLogged = true;
                FmNote(FmNoteStart, turn, 2, "开工档：已发过（存档内闩=" + startLatched.Value
                    + " 旁车=" + _fmSideStart + "）⇒ 不重复加｜" + FirstMegaCore.NirEd + "=" + FmReadNirEd());
            }

            
            if (plan.BothStep == FirstMegaCore.EdStep.GrantBothTopUp)
            {
                if (FmGrantNirEd(plan.BothAdd, FirstMegaCore.LatchBothStart, turn,
                        "两条同时开工（累计补到 " + bothEd + "）", "双线补齐档"))
                {
                    _fmSideBothStart = true;
                    FmSideSave();
                }
            }
            else if (plan.BothStep == FirstMegaCore.EdStep.MarkOnly)
            {
                FmNote(FmNoteStart, turn, 4, "双线补齐档：差额 <= 0（BothEd=" + bothEd + " StartEd=" + startEd
                    + "）⇒ 只落闩不写数值｜闩回读=" + FmMarkLatch(FirstMegaCore.LatchBothStart));
                _fmSideBothStart = true;
                FmSideSave();
            }
        }

        
        private static bool FmGrantNirEd(int add, string latch, int turn, string why, string what)
        {
            if (add <= 0)
            {
                
                bool okMark = FmMarkLatch(latch);
                FmNote(FmNoteStart, turn, 3, what + "：加成 <= 0（add=" + add + "）⇒ 只落闩不写数值"
                    + "｜闩回读=" + okMark);
                return okMark;
            }

            int before = ReadIntVar(FirstMegaCore.NirEd, FmNirEdLo, FmNirEdHi);
            if (before == int.MinValue)
            {
                _log.LogError("[OI][mega][fail] ✘✘ " + what + "**没发出去**：读不到 " + FirstMegaCore.NirEd
                    + "（在 [" + FmNirEdLo + "," + FmNirEdHi + "] 内扫不到任何取值）⇒ 不打闩，下回合重试");
                return false;
            }

            int want = before + add;
            string chunk = FirstMegaCore.NirEdInstr(before, add, latch);
            bool ok = RunInstant(chunk);
            int after = ReadIntVar(FirstMegaCore.NirEd, FmNirEdLo, FmNirEdHi);
            bool latchBack = IsTrue(latch + " == true");

            if (after != want || !latchBack)
            {
                _log.LogError("[OI][mega][fail] ✘✘ " + what + "**没生效**（未打闩，下回合重试）｜"
                    + FirstMegaCore.NirEd + " " + before + " → "
                    + (after == int.MinValue ? "读不到" : after.ToString(CultureInfo.InvariantCulture))
                    + "（期望 " + want + "）｜闩回读=" + latchBack + "｜RunInstant=" + ok
                    + "｜指令串=\"" + chunk + "\"");
                return false;
            }

            _log.LogInfo("[OI][mega][start] ★ " + what + "已发：" + why + " ⇒ " + FirstMegaCore.NirEd
                + " +" + add + "｜" + before + " → " + after + " ✓"
                + "｜曲线末位=" + FmHistTail()
                + "｜闩=" + latch + " 回读=true ✓｜通道=RunInstant 整串终态 Lua｜turn=" + turn);
            return true;
        }

        private static string FmReadNirEd()
        {
            int v = ReadIntVar(FirstMegaCore.NirEd, FmNirEdLo, FmNirEdHi);
            return v == int.MinValue ? "读不到" : v.ToString(CultureInfo.InvariantCulture);
        }

        
        private static bool FmMarkLatch(string latch)
        {
            if (!FmEnsureName(latch)) { FmDeclFail(latch); return false; }
            string chunk = FirstMegaCore.BoolInstr(latch, true);
            RunInstant(chunk);
            return IsTrue(latch + " == true");
        }

        
        
        
        
        private static void FmDone(int turn)
        {
            var h3 = FmLines[0];
            var l1 = FmLines[1];

            bool bothInvest = IsTrue(h3.Invest) && IsTrue(l1.Invest);
            if (!bothInvest)
            {
                FmNote(FmNoteDone, turn, 1, "完工档：不是两条都开工 ⇒ 不判（" + h3.Invest + " / " + l1.Invest + "）");
                return;
            }

            bool openedH = FirstMegaCore.IsOpened(h3, IsTrue);
            bool openedL = FirstMegaCore.IsOpened(l1, IsTrue);
            bool opened = openedH && openedL;

            if (!opened)
            {
                FmNote(FmNoteDone, turn, 2, "完工档：不是两条都完工 ⇒ 不发 +0"
                    + "｜" + h3.Label + " 已完工=" + openedH + "（准时=" + IsTrue(h3.OnTime)
                    + " 迟开=" + IsTrue(h3.LateOpen) + " 迟开启用=" + IsTrue(h3.LateEnable) + "）"
                    + "｜" + l1.Label + " 已完工=" + openedL + "（准时=" + IsTrue(l1.OnTime)
                    + " 迟开=" + IsTrue(l1.LateOpen) + " 迟开启用=" + IsTrue(l1.LateEnable) + "）"
                    + "｜共用旗(禁用，仅对照) " + FirstMegaCore.SharedOnTime + "=" + IsTrue(FirstMegaCore.SharedOnTime));
                return;
            }

            
            if (!IsTrue(h3.Proj) || !IsTrue(l1.Proj))
            {
                _log.LogWarning("[OI][mega][done] ⚠ 旁证不吻合：分线 Journal 旗说两条都已完工，但原版"
                    + " '" + h3.Proj + "'=" + IsTrue(h3.Proj) + " / '" + l1.Proj + "'=" + IsTrue(l1.Proj)
                    + " ⇒ 分线判据可能不成立，请把本行发回（本行**不影响**发放逻辑，只报警）");
            }

            bool? doneLatched = FmReadBool(FirstMegaCore.LatchDone);
            if (doneLatched == null) { FmDeclFail(FirstMegaCore.LatchDone); return; }
            if (doneLatched.Value || _fmSideDone)
            {
                FmNote(FmNoteDone, turn, 3, "完工档：已发过（存档内闩=" + (doneLatched.Value ? "true" : "false")
                    + " 旁车=" + _fmSideDone + "）⇒ 不重复加");
                return;
            }

            int add = EconomyConfig.MegaRegionEdValue;
            int gruni = ReadIntVar(FirstMegaCore.EdGruni, FmOldRegLo, FmOldRegHi);
            int bergia = ReadIntVar(FirstMegaCore.EdBergia, FmOldRegLo, FmOldRegHi);
            if (gruni == int.MinValue || bergia == int.MinValue)
            {
                _log.LogError("[OI][mega][fail] ✘✘ 完工档**没发出去**（地区 ED 读不到，一个都没写）"
                    + "｜格鲁尼=" + (gruni == int.MinValue ? "读不到" : gruni.ToString())
                    + "｜贝吉亚=" + (bergia == int.MinValue ? "读不到" : bergia.ToString())
                    + " ⇒ 不打闩，下回合重试");
                return;
            }

            string chunk = FirstMegaCore.DoneInstr(gruni, bergia, add, FirstMegaCore.LatchDone);
            bool ok = RunInstant(chunk);
            int gBack = ReadIntVar(FirstMegaCore.EdGruni, FmOldRegLo, FmOldRegHi);
            int bBack = ReadIntVar(FirstMegaCore.EdBergia, FmOldRegLo, FmOldRegHi);
            bool latchBack = IsTrue(FirstMegaCore.LatchDone + " == true");
            bool hit = gBack == gruni + add && bBack == bergia + add && latchBack;

            if (!hit)
            {
                _log.LogError("[OI][mega][fail] ✘✘ 完工档**没生效**（未打闩，下回合重试）"
                    + "｜格鲁尼 " + gruni + " → " + (gBack == int.MinValue ? "读不到" : gBack.ToString())
                    + "（期望 " + (gruni + add) + "）"
                    + "｜贝吉亚 " + bergia + " → " + (bBack == int.MinValue ? "读不到" : bBack.ToString())
                    + "（期望 " + (bergia + add) + "）"
                    + "｜闩回读=" + latchBack + "｜RunInstant=" + ok + "｜指令串=\"" + chunk + "\"");
                return;
            }

            _fmSideDone = true;
            FmSideSave();
            _log.LogInfo("[OI][mega][done] ★ 两条第一巨构均完工（含迟到）⇒ 地区奖励已发"
                + "｜格鲁尼 " + gruni + " → " + gBack + " ✓"
                + "｜贝吉亚 " + bergia + " → " + bBack + " ✓"
                + "｜闩=" + FirstMegaCore.LatchDone + " 回读=true ✓（下一次及之后都不会再加）"
                + "｜判据=" + FirstMegaCore.OpenedCriterion(h3) + " && " + FirstMegaCore.OpenedCriterion(l1)
                + "（⛔ 未用共用旗 " + FirstMegaCore.SharedOnTime + "）"
                + "｜通道=RunInstant 整串终态 Lua｜turn=" + turn);
        }

        
        
        
        
        private static void FmRegion(FirstMegaCore.Line ln, int idx, int turn)
        {
            
            bool? latched = FmReadBool(ln.RegionLatch);
            if (latched == null) { FmDeclFail(ln.RegionLatch); return; }

            bool fromSide = FmSideHasLine(ln.Key);

            
            if (latched.Value || fromSide)
            {
                FmRegionNote(idx, turn, 1, ln.Label + "沿线档：已发过（存档内闩=" + (latched.Value ? "true" : "false")
                    + " 旁车=" + fromSide + "）⇒ 不重复加");
                return;
            }

            if (!IsTrue(ln.Invest))
            {
                FmRegionNote(idx, turn, 2, ln.Label + "沿线档：未开工 ⇒ 不判（判据前置为 " + ln.Invest + "）");
                return;
            }

            if (!IsTrue(ln.OnTime))
            {
                if (_fmSawNotYet == null || _fmSawNotYet.Length != FmLines.Length)
                    _fmSawNotYet = new bool[FmLines.Length];
                _fmSawNotYet[idx] = true;

                FmRegionNote(idx, turn, 3, ln.Label + "沿线档：已开工但**未准时完工** ⇒ 本档发 +0"
                    + "（判据 " + FirstMegaCore.OnTimeCriterion(ln) + "=false"
                    + "｜迟开旗 " + ln.LateOpen + "=" + IsTrue(ln.LateOpen)
                    + "｜迟开启用 " + ln.LateEnable + "=" + IsTrue(ln.LateEnable) + "）");
                return;
            }

            if (!FmAlsoBackfillOldSaves && (_fmSawNotYet == null || idx >= _fmSawNotYet.Length || !_fmSawNotYet[idx]))
            {
                FmRegionNote(idx, turn, 4, ln.Label + "沿线档：已准时完工但本进程没见过它的『未完工』阶段 ⇒"
                    + " 按 AlsoBackfillOldSaves=false 视为老存档，**不补发**");
                return;
            }

            FmGrantRegion(ln, turn);
        }

        



        private static void FmGrantRegion(FirstMegaCore.Line ln, int turn)
        {
            int n = ln.RegionVars.Length;

            
            var cur = new int[n];
            var bad = new StringBuilder();
            for (int k = 0; k < n; k++)
            {
                bool isNew = ln.RegionVars[k] != FirstMegaCore.EdAgnland;   
                cur[k] = ReadIntVar(ln.RegionVars[k],
                    isNew ? FmNewRegLo : FmOldRegLo,
                    isNew ? FmNewRegHi : FmOldRegHi);
                if (cur[k] == int.MinValue)
                    bad.Append("｜").Append(ln.RegionLabels[k]).Append("=读不到 ✘");
            }
            if (bad.Length > 0)
            {
                _log.LogError("[OI][megared][fail] ✘✘ " + ln.Label + " 建成奖励**没发出去**（地区 ED 读不到，"
                    + "一个都没写）：" + bad + " ⇒ 不打闩，下回合重试");
                return;
            }

            
            string instr = FirstMegaCore.RegionGrantInstr(ln, cur);
            bool ok = RunInstant(instr);

            var sb = new StringBuilder();
            bool allOk = true;
            for (int k = 0; k < n; k++)
            {
                bool isNew = ln.RegionVars[k] != FirstMegaCore.EdAgnland;
                int want = cur[k] + FmRegionAdd;
                int back = ReadIntVar(ln.RegionVars[k],
                    isNew ? FmNewRegLo : FmOldRegLo,
                    isNew ? FmNewRegHi : FmOldRegHi);
                bool hit = back == want;
                if (!hit) allOk = false;
                sb.Append("｜").Append(ln.RegionLabels[k]).Append(' ')
                  .Append(cur[k].ToString(CultureInfo.InvariantCulture)).Append(" → ")
                  .Append(back == int.MinValue ? "?" : back.ToString(CultureInfo.InvariantCulture))
                  .Append(hit ? " ✓" : " ✘");
            }
            bool latchBack = IsTrue(ln.RegionLatch + " == true");
            if (!latchBack) allOk = false;

            if (!allOk)
            {
                _log.LogError("[OI][megared][fail] ✘✘ " + ln.Label + " 建成奖励**没生效**（未打闩，下回合重试）"
                    + sb + "｜闩回读=" + latchBack + "｜RunInstant=" + ok
                    + "｜指令串=\"" + instr + "\"");
                return;
            }

            
            FmSideSetLine(ln.Key, true);
            _log.LogInfo("[OI][megared][grant] ★ " + ln.Label + " **建成（准时完工）** ⇒ 沿线地区 ED +"
                + FmRegionAdd + sb
                + "｜闩=" + ln.RegionLatch + " 回读=true ✓（下一次及之后都不会再加）"
                + "｜判据=" + FirstMegaCore.OnTimeCriterion(ln)
                + "｜通道=RunInstant 整串终态 Lua｜turn=" + turn);
        }

        
        private static void FmReflushLatches()
        {
            try
            {
                if (IsTrue(FirstMegaCore.LatchStart + " == true"))
                    RunInstant(FirstMegaCore.BoolInstr(FirstMegaCore.LatchStart, true));
                if (IsTrue(FirstMegaCore.LatchBothStart + " == true"))
                    RunInstant(FirstMegaCore.BoolInstr(FirstMegaCore.LatchBothStart, true));
                if (IsTrue(FirstMegaCore.LatchDone + " == true"))
                    RunInstant(FirstMegaCore.BoolInstr(FirstMegaCore.LatchDone, true));
                for (int i = 0; i < FmLines.Length; i++)
                {
                    var ln = FmLines[i];
                    if (!IsTrue(ln.RegionLatch + " == true")) continue;
                    RunInstant(FirstMegaCore.BoolInstr(ln.RegionLatch, true));
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][megared][fail] 闩回写异常：" + e.Message); }
        }

        
        
        
        private static void FmNote(int idx, int turn, int code, string msg)
        {
            FmNoteTag("mega", idx, turn, code, msg);
        }

        



        private static void FmRegionNote(int idx, int turn, int code, string msg)
        {
            FmNoteTag("megared", idx, turn, code, msg);
        }

        private static void FmNoteTag(string family, int idx, int turn, int code, string msg)
        {
            if (_fmNote == null || _fmNote.Length < FmLines.Length + 2) _fmNote = new int[FmLines.Length + 2];
            if (idx < 0 || idx >= _fmNote.Length) return;
            int stamp = turn * 10 + code;
            if (_fmNote[idx] == stamp) return;
            _fmNote[idx] = stamp;
            _log.LogInfo("[OI][" + family + "][scan] " + msg + "（turn=" + turn + "）");
        }

        private static void FmDeclFail(string name)
        {
            if (_fmDeclFailLogged) return;
            _fmDeclFailLogged = true;
            _log.LogError("[OI][mega][fail] ✘✘ 闩名登记失败（" + name + "）⇒ **本次拒绝发放**"
                + "（未登记时 IsTrue 恒 false ⇒ 会重复发）。**下一回合会先补登记再试**。请把本行发给开发者。");
        }

        





        private static void FmNameWait(string name, bool declared, bool recheckAsked, bool recheckInTable)
        {
            try
            {
                if (name == null) name = "（null）";
                if (_fmNameWaitLogged == null) _fmNameWaitLogged = new HashSet<string>(StringComparer.Ordinal);
                if (!_fmNameWaitLogged.Add(name)) return;
                if (_fmNameWaitLogged.Count > 64) _fmNameWaitLogged.Clear();   
                _log.LogWarning("[OI][mega][wait] ⚠ 闩名**暂不可用**（" + name + "）⇒ 本回合不发、下回合重试"
                    + "｜DeclareBool=" + declared + "｜复查活表：问得到=" + recheckAsked + " 在表里=" + recheckInTable
                    + (declared
                        ? "（DeclareBool 的返回值口径是「可以写这个名字」，**不是**「已进引擎表」⇒ 只认复查）"
                        : "（DeclareBool 本身返回 false ⇒ 真的登记失败）"));
            }
            catch { }
        }

        
        private static string FmHistTail()
        {
            try
            {
                string raw = ReadStringVar(FirstMegaCore.NirEdHist);
                if (string.IsNullOrEmpty(raw)) return "读不到";
                if (raw.Length <= 12) return raw;
                return "…" + raw.Substring(raw.Length - 12);
            }
            catch { return "读异常"; }
        }

        
        private static MethodInfo _fmGetVar;
        private static bool _fmGetVarProbed;

        
        private static string ReadStringVar(string name)
        {
            try
            {
                if (!_fmGetVarProbed)
                {
                    _fmGetVarProbed = true;
                    var t = ResolveTypeSimple("DialogueLua");
                    if (t != null)
                        _fmGetVar = t.GetMethod("GetVariable", BindingFlags.Public | BindingFlags.Static,
                            null, new[] { typeof(string) }, null);
                }
                if (_fmGetVar == null) return null;
                object o = _fmGetVar.Invoke(null, new object[] { name });
                if (o == null) return null;
                var v = Reflect.Prop(o, "Value") ?? Reflect.Prop(o, "value");
                return v != null ? Convert.ToString(v) : Convert.ToString(o);
            }
            catch { return null; }
        }

        
        
        
        
        
        
        private static bool FmSideHasLine(string key)
        {
            FmSideLoad();
            return key == "H3" ? _fmSideH3 : _fmSideL1;
        }

        private static void FmSideSetLine(string key, bool value)
        {
            FmSideLoad();
            if (key == "H3") _fmSideH3 = value; else _fmSideL1 = value;
            FmSideSave();
        }

        











        internal static void FirstMegaForgetMemory()
        {
            _fmSideLoaded = false;
            _fmSideHash = 0;
            _fmSideStart = false;
            _fmSideBothStart = false;
            _fmSideDone = false;
            _fmSideH3 = false;
            _fmSideL1 = false;
            _fmSideWarned = false;
            _fmNote = null;           
            _fmSawNotYet = null;
        }

        private static void FmSideLoad()
        {
            if (_fmSideLoaded) return;
            _fmSideLoaded = true;
            _fmSideHash = CampaignHash();
            _fmSideStart = false;
            _fmSideBothStart = false;
            _fmSideDone = false;
            _fmSideH3 = false;
            _fmSideL1 = false;

            
            try
            {
                string p = FmSidePath;
                if (File.Exists(p))
                {
                    string raw = File.ReadAllText(p, Encoding.UTF8);
                    int h = ParseInt(raw, "hash", 0);
                    if (h != _fmSideHash)
                    {
                        if (!_fmSideWarned)
                        {
                            _fmSideWarned = true;
                            _log.LogInfo("[OI][mega] 旁车属于别的战役（hash " + h + " ≠ " + _fmSideHash
                                + "）⇒ 视为全新（主闩仍是存档内布尔）");
                        }
                    }
                    else
                    {
                        _fmSideStart = ParseBool(raw, "start", false);
                        _fmSideBothStart = ParseBool(raw, "bothStart", false);
                        _fmSideDone = ParseBool(raw, "done", false);
                        _fmSideH3 = ParseBool(raw, "h3", false);
                        _fmSideL1 = ParseBool(raw, "l1", false);
                        _log.LogInfo("[OI][mega] 已载入旁车：开工=" + _fmSideStart + " 双线=" + _fmSideBothStart
                            + " 完工=" + _fmSideDone + " H3=" + _fmSideH3 + " L1=" + _fmSideL1);
                    }
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][mega] 旁车载入失败（按全新处理）：" + e.Message); }

            
            if (_fmSideH3 && _fmSideL1) return;
            try
            {
                string lp = FmLegacyRegionSidePath;
                if (!File.Exists(lp)) return;
                string raw = File.ReadAllText(lp, Encoding.UTF8);
                int h = ParseInt(raw, "hash", 0);
                if (h != _fmSideHash) return;
                bool h3 = ParseBool(raw, "h3", false);
                bool l1 = ParseBool(raw, "l1", false);
                if (h3 && !_fmSideH3) { _fmSideH3 = true; _log.LogInfo("[OI][mega] 已折入旧旁车 int-mega-region-ed.json：h3=true"); }
                if (l1 && !_fmSideL1) { _fmSideL1 = true; _log.LogInfo("[OI][mega] 已折入旧旁车 int-mega-region-ed.json：l1=true"); }
            }
            catch (Exception e) { _log.LogWarning("[OI][mega] 旧旁车折入失败（忽略）：" + e.Message); }
        }

        private static void FmSideSave()
        {
            try
            {
                string p = FmSidePath;
                string dir = Path.GetDirectoryName(p);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                string raw = "{\"hash\":" + _fmSideHash
                           + ",\"start\":" + (_fmSideStart ? "true" : "false")
                           + ",\"bothStart\":" + (_fmSideBothStart ? "true" : "false")
                           + ",\"done\":" + (_fmSideDone ? "true" : "false")
                           + ",\"h3\":" + (_fmSideH3 ? "true" : "false")
                           + ",\"l1\":" + (_fmSideL1 ? "true" : "false") + "}";
                string tmp = p + ".tmp";
                File.WriteAllText(tmp, raw, new UTF8Encoding(false));
                if (File.Exists(p)) File.Delete(p);
                File.Move(tmp, p);
            }
            catch (Exception e) { _log.LogWarning("[OI][mega] 旁车写入失败：" + e.Message); }
        }

        
        
        
        
        internal static void FirstMegaDump(string why)
        {
            try
            {
                if (!EconomyConfig.MegaBonusOn && !EconomyConfig.RegionEdOnTimeOn) return;
                var sb = new StringBuilder("[OI][mega][dump] " + why);
                sb.Append("｜开工档 闩=").Append(IsTrue(FirstMegaCore.LatchStart + " == true"))
                  .Append(" 双线闩=").Append(IsTrue(FirstMegaCore.LatchBothStart + " == true"))
                  .Append(" 全国ED=").Append(FmReadNirEd());
                sb.Append("｜完工档 闩=").Append(IsTrue(FirstMegaCore.LatchDone + " == true"))
                  .Append(" 格鲁尼=").Append(TwoDecrees.ShowInt(FirstMegaCore.EdGruni, FmOldRegLo, FmOldRegHi))
                  .Append(" 贝吉亚=").Append(TwoDecrees.ShowInt(FirstMegaCore.EdBergia, FmOldRegLo, FmOldRegHi));
                for (int i = 0; i < FmLines.Length; i++)
                {
                    var ln = FmLines[i];
                    sb.Append("｜").Append(ln.Key)
                      .Append(" 开工=").Append(IsTrue(ln.Invest))
                      .Append(" 准时=").Append(IsTrue(ln.OnTime))
                      .Append(" 迟开=").Append(IsTrue(ln.LateOpen))
                      .Append(" 迟启=").Append(IsTrue(ln.LateEnable))
                      .Append(" 旁证=").Append(IsTrue(ln.Proj))
                      .Append(" 闩=").Append(IsTrue(ln.RegionLatch + " == true"))
                      .Append(" 旁车=").Append(FmSideHasLine(ln.Key))
                      .Append(" 目标=");
                    for (int k = 0; k < ln.RegionVars.Length; k++)
                    {
                        if (k > 0) sb.Append('/');
                        bool isNew = ln.RegionVars[k] != FirstMegaCore.EdAgnland;
                        sb.Append(ln.RegionLabels[k]).Append('=')
                          .Append(TwoDecrees.ShowInt(ln.RegionVars[k],
                              isNew ? FmNewRegLo : FmOldRegLo, isNew ? FmNewRegHi : FmOldRegHi));
                    }
                }
                _log.LogInfo(sb.ToString());
            }
            catch (Exception e) { _log.LogWarning("[OI][mega][dump] 异常：" + e.Message); }
        }
    }
}
