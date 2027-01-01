
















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
                  + "｜marker=" + ExtraTurnCore.Marker + "｜找含 " + ExtraTurnCore.EndingPrefix + "* 的 turn 下标");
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
                    _lastInsertedIndex = idx;
                    LOnce("already" + idx, "[OI][xturn] where=" + where + " 已插过（marker@Turns[" + idx + "]）｜Count=" + tc
                          + "｜结局 turn 现在是 " + (idx + 2));
                    return;
                }
                if (verdict < 0)
                {
                    LOnce("noend", "[OI][xturn] ⚠ where=" + where + " Turns（Count=" + tc + "）里找不到含 "
                          + ExtraTurnCore.EndingPrefix + "* 的 turn ⇒ 不插");
                    return;
                }

                object endingTurn = GetItem(turns, idx);
                if (endingTurn == null) { W("[OI][xturn] ✘ ending turn 是 null ⇒ 不插"); return; }
                object newTurn = Activator.CreateInstance(endingTurn.GetType());
                if (newTurn == null) { W("[OI][xturn] ✘ TurnEntry 造不出来 ⇒ 不插"); return; }

                Reflect.SetPropOrField(newTurn, "TransitionTitle", Reflect.Str(Reflect.Prop(endingTurn, "TransitionTitle")));
                Reflect.SetPropOrField(newTurn, "TransitionImage", Reflect.Str(Reflect.Prop(endingTurn, "TransitionImage")));
                Reflect.SetPropOrField(newTurn, "Condition", "");
                Reflect.SetPropOrField(newTurn, "OnTurnStartInstruction", "");

                object srcStep = GetItem(Reflect.Prop(endingTurn, "Steps"), 0);
                if (srcStep == null)
                {
                    object t0 = GetItem(turns, 0);
                    object s0 = t0 != null ? Reflect.Prop(t0, "Steps") : null;
                    srcStep = s0 != null ? GetItem(s0, 0) : null;
                }
                if (srcStep == null) { W("[OI][xturn] ✘ 找不到可当模板的 StepEntry ⇒ 不插"); return; }

                object newStep = Activator.CreateInstance(srcStep.GetType());
                object srcFrags = Reflect.Prop(srcStep, "Fragments");
                object newFrags = Activator.CreateInstance(srcFrags.GetType());
                string addErr = Reflect.ListAdd(newFrags, ExtraTurnCore.Marker);
                if (addErr != null) W("[OI][xturn] ⚠ ListAdd(Fragments)：" + addErr);
                Reflect.SetPropOrField(newStep, "OnStepStartInstruction", "");
                Reflect.SetPropOrField(newStep, "Fragments", newFrags);

                object newSteps = Activator.CreateInstance(Reflect.Prop(endingTurn, "Steps").GetType());
                string addErr2 = Reflect.ListAdd(newSteps, newStep);
                if (addErr2 != null) W("[OI][xturn] ⚠ ListAdd(Steps)：" + addErr2);
                Reflect.SetPropOrField(newTurn, "Steps", newSteps);

                MethodInfo miInsert = null;
                try
                {
                    foreach (var m in turns.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
                    {
                        if (m.Name != "Insert") continue;
                        var ps = m.GetParameters();
                        if (ps.Length == 2 && ps[0].ParameterType == typeof(int)) { miInsert = m; break; }
                    }
                }
                catch { }
                if (miInsert == null) { W("[OI][xturn] ✘ Turns 上没有 Insert(int,T) ⇒ 不插"); return; }
                miInsert.Invoke(turns, new object[] { idx, newTurn });

                int tc2 = Reflect.ListCount(turns);
                string[][] frags2 = ReadTurnFragments(turns);
                int m2 = frags2 != null ? ExtraTurnCore.FindMarkerTurn(frags2) : -1;
                if (m2 != idx || tc2 != tc + 1)
                {
                    E("[OI][xturn] ✘ 插入回读不一致（期望 idx=" + idx + " Count=" + (tc + 1)
                      + "，实际 marker@" + m2 + " Count=" + tc2 + "）");
                    return;
                }

                _lastInsertedIndex = idx;
                L("[OI][xturn] ★ 插入成功：where=" + where + " 下标=" + idx
                  + "｜Turns.Count " + tc + "→" + tc2
                  + "｜原结局 turn " + (idx + 1) + " → " + (idx + 2) + "（选举演说随之到 T" + (idx + 2) + "）"
                  + "｜新 step 的 Fragments=[" + ExtraTurnCore.Marker + "]");

                try { RegionEDCore.JournalTurnNo = ExtraTurnCore.EndingTurnNoAfterInsert(idx); } catch { }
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
                 + "｜marker=" + ExtraTurnCore.Marker;
        }
    }
}
