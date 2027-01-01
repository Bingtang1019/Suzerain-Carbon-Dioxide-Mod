
















using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    internal static class ExtraTurn
    {
        internal const string BusOwner = "Oikonomia.ExtraTurn";
        private const int BusPrio = 1300;

        private static ManualLogSource _log;
        private static bool _installed;
        private static Type _tVeinsRuntime;
        private static Type _tVeinsDb;
        private static Type _tFlowMgr;
        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();

        private static bool _loggedOff;
        private static string _lastNote;
        private static int _lastInsertedIndex = -1;

        private static void L(string s) { try { if (_log != null) _log.LogInfo(s); } catch { } }
        private static void W(string s) { try { if (_log != null) _log.LogWarning(s); } catch { } }
        private static void E(string s) { try { if (_log != null) _log.LogError(s); } catch { } }

        private static void LOnce(string key, string s)
        {
            if (string.Equals(key, _lastNote, StringComparison.Ordinal)) return;
            _lastNote = key;
            L(s);
        }

        internal static void InstallExtraTurn(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            if (_installed) return;
            _installed = true;
            try
            {
                if (_log == null) { try { _log = Logger.CreateLogSource("Oikonomia.ExtraTurn"); } catch { } }
                if (!EconomyConfig.ExtraTurnOn)
                {
                    miss++;
                    if (!_loggedOff) { _loggedOff = true; L("[OI][xturn] 关闭（cfg [ExtraTurn] Enabled=false）⇒ 不插 turn、不挂钩子"); }
                    return;
                }
                if (harmony == null) { miss++; W("[OI][xturn] ✘ harmony=null ⇒ 不挂钩子"); return; }

                _tVeinsRuntime = Reflect.FindType(asm, "VeinsRuntimeManager");
                _tVeinsDb      = Reflect.FindType(asm, "VeinsDatabaseManager");
                _tFlowMgr      = Reflect.FindType(asm, "GameFlowManager");
                if (_tVeinsRuntime == null || _tFlowMgr == null)
                {
                    miss++;
                    W("[OI][xturn] ✘ 反射不到 VeinsRuntimeManager=" + (_tVeinsRuntime != null)
                      + " GameFlowManager=" + (_tFlowMgr != null) + " ⇒ 不挂钩子（不插 turn）");
                    return;
                }

                int hooked = 0;
                MethodInfo mInit = Reflect.FindMethod(_tFlowMgr, "InitializeTurnData", 0);
                if (mInit != null)
                {
                    _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, mInit, PatchScope.Any,
                        BusPrio, ctx => Ensure("InitializeTurnData")));
                    hooked++;
                }
                else W("[OI][xturn] ⚠ 反射不到 GameFlowManager.InitializeTurnData ⇒ 少一个重插点");

                MethodInfo mLoadRt = _tVeinsDb != null ? Reflect.FindMethod(_tVeinsDb, "LoadRuntimeData") : null;
                if (mLoadRt != null)
                {
                    _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, mLoadRt, PatchScope.Any,
                        BusPrio, ctx => Ensure("LoadRuntimeData")));
                    hooked++;
                }
                else W("[OI][xturn] ⚠ 反射不到 VeinsDatabaseManager.LoadRuntimeData ⇒ 少一个重插点");

                if (hooked == 0) { miss++; E("[OI][xturn] ✘ 一个重插点都没挂上 ⇒ 不会插 turn"); return; }

                ok++;
                L("[OI][xturn][install] ✓ 钩子 " + hooked + "/2（InitializeTurnData=Prefix · LoadRuntimeData=Postfix）"
                  + "｜speech=" + ExtraTurnCore.SpeechFragment + "｜找含 " + ExtraTurnCore.EndingPrefix + "* 的 turn 下标");
                Ensure("Install");
            }
            catch (Exception e)
            {
                miss++;
                try { W("[OI][xturn] 安装异常（已隔离）：" + e.GetType().Name + ": " + e.Message); } catch { }
            }
        }

        private static object GetItem(object list, int i)
        {
            var mi = Il2CppListScan.IntIndexer(list);
            if (mi == null) return null;
            try { return mi.Invoke(list, new object[] { i }); } catch { return null; }
        }

        
        private static string[][] ReadTurnFragments(object turns)
        {
            int tc = Reflect.ListCount(turns);
            if (tc < 0) return null;
            var outArr = new string[tc][];
            for (int i = 0; i < tc; i++)
            {
                var names = new List<string>();
                object t = GetItem(turns, i);
                object steps = t != null ? Reflect.Prop(t, "Steps") : null;
                int sc = Reflect.ListCount(steps);
                for (int s = 0; s < sc; s++)
                {
                    object st = GetItem(steps, s);
                    object fr = st != null ? Reflect.Prop(st, "Fragments") : null;
                    if (fr == null) continue;
                    var items = Il2CppListScan.Items(fr);
                    if (items == null) continue;
                    for (int k = 0; k < items.Count; k++)
                    {
                        string nm = Reflect.Str(items[k]);
                        if (!string.IsNullOrEmpty(nm)) names.Add(nm);
                    }
                }
                outArr[i] = names.ToArray();
            }
            return outArr;
        }

        private static object FindMainFlow(object flows)
        {
            int n = Reflect.ListCount(flows);
            if (n <= 0) return null;
            for (int i = 0; i < n; i++)
            {
                object gf = GetItem(flows, i);
                if (gf == null) continue;
                string pack = Reflect.Str(Reflect.Prop(gf, "StoryPack"));
                if (string.Equals(pack, ExtraTurnCore.StoryPackMain, StringComparison.Ordinal)) return gf;
            }
            return null;
        }

        private static void Ensure(string where)
        {
            try
            {
                if (!EconomyConfig.ExtraTurnOn) return;
                if (_tVeinsRuntime == null) return;

                object flows = Reflect.Static(_tVeinsRuntime, "GameFlows", "_gameFlows");
                if (!Reflect.Usable(flows))
                {
                    LOnce("noflows", "[OI][xturn] ⚠ where=" + where + " 拿不到 GameFlows（数据还没装完）⇒ 本次跳过");
                    return;
                }
                object gf = FindMainFlow(flows);
                if (gf == null)
                {
                    LOnce("nomain", "[OI][xturn] ⚠ where=" + where + " 找不到 StoryPack=" + ExtraTurnCore.StoryPackMain + " ⇒ 本次不插");
                    return;
                }
                object turns = Reflect.Prop(gf, "Turns");
                int tc = Reflect.ListCount(turns);
                if (turns == null || tc <= 0)
                {
                    LOnce("noturns", "[OI][xturn] ⚠ where=" + where + " Turns 读不到（Count=" + tc + "）⇒ 本次不插");
                    return;
                }
                string[][] frags = ReadTurnFragments(turns);
                if (frags == null)
                {
                    LOnce("nofrags", "[OI][xturn] ⚠ where=" + where + " Turns 的 fragments 读不到 ⇒ 本次不插");
                    return;
                }

                int idx;
                int verdict = ExtraTurnCore.Decide(frags, out idx);
                if (verdict == 1)
                {
                    _lastInsertedIndex = idx + 1;
                    LOnce("already" + idx, "[OI][xturn] where=" + where + " 已拆过：结局 T" + (idx + 1)
                          + " · 演说 T" + (idx + 2) + "（Turns[" + (idx + 1) + "]）｜Count=" + tc);
                    return;
                }
                if (verdict < 0)
                {
                    LOnce("noend", "[OI][xturn] ⚠ where=" + where + " Turns（Count=" + tc
                          + "）里找不到 结局/演说 的 turn ⇒ 不拆");
                    return;
                }

                
                object endingTurn = GetItem(turns, idx);
                if (endingTurn == null) { W("[OI][xturn] ✘ ending turn 是 null ⇒ 不拆"); return; }
                object endingSteps = Reflect.Prop(endingTurn, "Steps");
                int sc = Reflect.ListCount(endingSteps);
                int speechStepIdx = -1;
                for (int s = 0; s < sc; s++)
                {
                    object st = GetItem(endingSteps, s);
                    object fr = st != null ? Reflect.Prop(st, "Fragments") : null;
                    var items = fr != null ? Il2CppListScan.Items(fr) : null;
                    if (items == null) continue;
                    for (int k = 0; k < items.Count; k++)
                    {
                        if (string.Equals(Reflect.Str(items[k]), ExtraTurnCore.SpeechFragment, StringComparison.Ordinal))
                        { speechStepIdx = s; break; }
                    }
                    if (speechStepIdx >= 0) break;
                }
                if (speechStepIdx < 0)
                {
                    W("[OI][xturn] ✘ 结局 turn 的 Steps 里找不到含 " + ExtraTurnCore.SpeechFragment + " 的步 ⇒ 不拆");
                    return;
                }
                object speechStep = GetItem(endingSteps, speechStepIdx);

                object newStep = Activator.CreateInstance(speechStep.GetType());
                object srcFrags = Reflect.Prop(speechStep, "Fragments");
                object newFrags = Activator.CreateInstance(srcFrags.GetType());
                var frItems = Il2CppListScan.Items(srcFrags);
                if (frItems != null)
                    for (int k = 0; k < frItems.Count; k++) Reflect.ListAdd(newFrags, Reflect.Str(frItems[k]));
                Reflect.SetPropOrField(newStep, "OnStepStartInstruction", Reflect.Str(Reflect.Prop(speechStep, "OnStepStartInstruction")));
                Reflect.SetPropOrField(newStep, "Fragments", newFrags);

                object newTurn = Activator.CreateInstance(endingTurn.GetType());
                Reflect.SetPropOrField(newTurn, "TransitionTitle", Reflect.Str(Reflect.Prop(endingTurn, "TransitionTitle")));
                Reflect.SetPropOrField(newTurn, "TransitionImage", Reflect.Str(Reflect.Prop(endingTurn, "TransitionImage")));
                Reflect.SetPropOrField(newTurn, "Condition", "");
                Reflect.SetPropOrField(newTurn, "OnTurnStartInstruction", "");
                object newSteps = Activator.CreateInstance(endingSteps.GetType());
                string addErr = Reflect.ListAdd(newSteps, newStep);
                if (addErr != null) W("[OI][xturn] ⚠ ListAdd(Steps)：" + addErr);
                Reflect.SetPropOrField(newTurn, "Steps", newSteps);

                MethodInfo miRemoveAt = null, miInsert = null;
                try
                {
                    foreach (var m in endingSteps.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
                    {
                        if (m.Name == "RemoveAt")
                        {
                            var ps = m.GetParameters();
                            if (ps.Length == 1 && ps[0].ParameterType == typeof(int)) miRemoveAt = m;
                        }
                    }
                    foreach (var m in turns.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
                    {
                        if (m.Name != "Insert") continue;
                        var ps = m.GetParameters();
                        if (ps.Length == 2 && ps[0].ParameterType == typeof(int)) { miInsert = m; break; }
                    }
                }
                catch { }
                if (miRemoveAt == null) { W("[OI][xturn] ✘ Steps 上没有 RemoveAt(int) ⇒ 不拆"); return; }
                if (miInsert == null) { W("[OI][xturn] ✘ Turns 上没有 Insert(int,T) ⇒ 不拆"); return; }

                miRemoveAt.Invoke(endingSteps, new object[] { speechStepIdx });
                miInsert.Invoke(turns, new object[] { idx + 1, newTurn });

                int tc2 = Reflect.ListCount(turns);
                string[][] frags2 = ReadTurnFragments(turns);
                int sp2 = frags2 != null ? ExtraTurnCore.FindSpeechTurn(frags2) : -1;
                int e2 = frags2 != null ? ExtraTurnCore.FindEndingTurn(frags2) : -1;
                if (sp2 != idx + 1 || e2 != idx || tc2 != tc + 1)
                {
                    E("[OI][xturn] ✘ 拆分回读不一致（期望 ending=" + idx + " speech=" + (idx + 1)
                      + " Count=" + (tc + 1) + "，实际 ending=" + e2 + " speech=" + sp2 + " Count=" + tc2 + "）");
                    return;
                }

                _lastInsertedIndex = idx + 1;
                L("[OI][xturn] ★ 拆分成功：where=" + where + " ｜Turns.Count " + tc + "→" + tc2
                  + "｜结局 turn T" + (idx + 1) + " 保留原 step1（7 个 Turn_Endings_*）"
                  + "｜原 step" + (speechStepIdx + 1) + "（含 " + ExtraTurnCore.SpeechFragment + "）→ 新的 T" + (idx + 2)
                  + "（Turns[" + (idx + 1) + "]）");

                try { RegionEDCore.JournalTurnNo = ExtraTurnCore.SpeechTurnNoAfterSplit(idx); } catch { }
            }
            catch (Exception e)
            {
                try { W("[OI][xturn] Ensure 异常（已吞，游戏不受影响）：" + e.GetType().Name + ": " + e.Message); } catch { }
            }
        }

        internal static string Describe()
        {
            return "ExtraTurn=" + (EconomyConfig.ExtraTurnOn ? "on" : "off")
                 + "｜lastIndex=" + _lastInsertedIndex
                 + "｜speech=" + ExtraTurnCore.SpeechFragment;
        }
    }
}
