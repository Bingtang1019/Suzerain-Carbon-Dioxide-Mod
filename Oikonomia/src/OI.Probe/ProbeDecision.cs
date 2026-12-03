using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace Oikonomia.Probe
{
    






















    internal static class ProbeDecision
    {
        private const BindingFlags All = BindingFlags.Static | BindingFlags.Instance
                                       | BindingFlags.Public | BindingFlags.NonPublic;

        
        
        

        
        private static ProbeDecisionCfg _cfg = new ProbeDecisionCfg();

        
        private static bool P1 { get { return _cfg.P1; } }
        private static bool P1B { get { return _cfg.P1B; } }
        private static bool P2 { get { return _cfg.P2; } }
        private static bool P3 { get { return _cfg.P3; } }
        private static bool P4 { get { return _cfg.P4; } }
        private static bool P4C { get { return _cfg.P4C; } }
        private static bool P4D { get { return _cfg.P4D; } }
        private static bool P4E { get { return _cfg.P4E; } }
        private static bool P5 { get { return _cfg.P5; } }
        private static bool P5B { get { return _cfg.P5B; } }
        private static string P2Marker { get { return _cfg.P2Marker; } }
        private static int P3Turn { get { return _cfg.P3Turn; } }
        private static int P3Step { get { return _cfg.P3Step; } }
        private static int P3Priority { get { return _cfg.P3Priority; } }

        
        private const string P3Name = "OI_Probe_P3_ConditionalInstruction";

        
        private const string P3Id = "0x010000CA0000A9F1";

        
        
        

        private static Type _edmType, _gfmType, _panelType, _decisionType, _luaType;

        


        private static object _lastTextAssets;

        private static int _p1Calls, _p5AllReads, _p5Hits, _ldftaCalls;
        private static string _lastTickKey = "";

        
        private static int _mountOk, _mountRefused, _mountFailed, _mountMissing;

        
        
        

        



        public static void Install(Harmony owner, Assembly asm)
        {
            LoadCfg();

            
            if (_cfg.AllOff)
            {
                ProbeLog.Line("[DP] 五个决策探针全部关闭（默认），不挂任何钩子");
                ProbeStatus.Record("dp", "skipped", "决策探针", "全部 probe* 开关为 false（默认）");
                return;
            }

            if (owner == null)
            {
                ProbeLog.Error("[DP] Install 收到 null Harmony ⇒ 不挂（这行本身即结论）");
                return;
            }

            try
            {
                _edmType = Reflect.FindType(asm, "EntityDataManager");
                _gfmType = Reflect.FindType(asm, "GameFlowManager");
                _panelType = Reflect.FindType(asm, "DecisionPanel");
                _decisionType = Reflect.FindType(asm, "DecisionData");
                _luaType = Reflect.FindType(asm, "ArticyLuaHelper");
            }
            catch (Exception e) { Err("Install/FindType", e); }

            var self = typeof(ProbeDecision);
            ProbeLog.Mark("[DP] 决策探针挂载：" + _cfg.Summary());
            ProbeLog.Line("[DP] 类型：EntityDataManager=" + (_edmType != null)
                          + " GameFlowManager=" + (_gfmType != null)
                          + " DecisionPanel=" + (_panelType != null)
                          + " DecisionData=" + (_decisionType != null)
                          + " ArticyLuaHelper=" + (_luaType != null));

            
            
            
            
            if (P1 || P5)
                Mount(Hp(owner, P1 ? "p1" : "p5"), FindArity(_edmType, "Initialize", 2),
                      self.GetMethod("Pre_Initialize", All), null,
                      "EntityDataManager.Initialize(Scene,EntityTextAssets)", "0x0084D840");

            
            
            
            
            
            
            if (P1 || P2 || P3)
                Mount(Hp(owner, P1 ? "p1" : (P2 ? "p2" : "p3")), Find(_edmType, "FilterWIPEntities"), null,
                      self.GetMethod("Post_FilterWIP", All),
                      "EntityDataManager.FilterWIPEntities", "0x00845780");

            
            if (P1B)
                Mount(Hp(owner, "p1b"), FindArity(_edmType, "LoadDataFromTextAssets", 1),
                      self.GetMethod("Pre_LdftaCount", All), null,
                      "EntityDataManager.LoadDataFromTextAssets(Prefix)", "0x0084DEE0");

            
            
            
            
            if (P2 || P3)
                Mount(Hp(owner, P2 ? "p2" : "p3"), FindArity(_edmType, "LoadDataFromTextAssets", 1),
                      self.GetMethod("Pre_LoadData", All), null,
                      "EntityDataManager.LoadDataFromTextAssets(Prefix)", "0x0084DEE0");

            
            if (P4)
            {
                var h4 = Hp(owner, "p4");
                Mount(h4, Find(_gfmType, "EnableDecision", typeof(string)),
                      null, self.GetMethod("Post_EnableDecision", All),
                      "GameFlowManager.EnableDecision(String)", "0x00931A40");
                Mount(h4, Find(_gfmType, "TryProcessDecision", typeof(string)),
                      null, self.GetMethod("Post_TryProcessDecision", All),
                      "GameFlowManager.TryProcessDecision(String)", "0x009356F0");
            }

            
            if (P4C)
                Mount(Hp(owner, "p4c"), Find(_gfmType, "EvaluateCurrentStep"),
                      null, self.GetMethod("Post_EvaluateCurrentStep", All),
                      "GameFlowManager.EvaluateCurrentStep()", "0x00932BF0");
            if (P4D)
            {
                var setup = Find(_panelType, "Setup", _decisionType, typeof(bool))
                            ?? FindArity(_panelType, "Setup", 2);
                Mount(Hp(owner, "p4d"), setup, null, self.GetMethod("Post_PanelSetup", All),
                      "DecisionPanel.Setup(DecisionData,Boolean)", "0x009B2680");
            }

            
            if (P4E)
                Mount(Hp(owner, "p4e"), Find(_luaType, "Run", typeof(string)), null,
                      self.GetMethod("Post_LuaRun", All), "ArticyLuaHelper.Run(String)", "0x0071AE00");

            
            if (P5B)
            {
                Type ta = null;
                try
                {
                    ta = SafeResolve.FindTypePreferred("UnityEngine.TextAsset",
                        new[] { "UnityEngine.CoreModule", "UnityEngine" });
                }
                catch (Exception e) { Err("P5b/FindType", e); }
                var getter = ta == null ? null : AccessTools.PropertyGetter(ta, "text");
                Mount(Hp(owner, "p5b"), getter, null, self.GetMethod("Post_TextAssetText", All),
                      "UnityEngine.TextAsset.get_text", "0x02EED1B0");
            }

            ProbeLog.Mark("[DP][mount] 本次挂载结果：ok=" + _mountOk + " refused=" + _mountRefused
                          + " failed=" + _mountFailed + " missing=" + _mountMissing);
        }

        
        
        

        
        private static void Post_FilterWIP()
        {
            try
            {
                if (!(P1 || P2 || P3)) return;          
                if (P1) BodyP1();
                if (P2) VerifyP2();
                if (P3) VerifyP3();
            }
            catch (Exception e) { Err("FilterWIP", e); }
            finally { _lastTextAssets = null; }         
        }

        private static void BodyP1()
        {
            _p1Calls++;
            object gf = Stat(_edmType, "GameFlowData");                       
            object ci = Stat(_edmType, "ConditionalInstructionData");         
            object news = Stat(_edmType, "NewsData");                         

            ProbeLog.Mark("[DP-P1] mount=FilterWIPEntities call#" + _p1Calls
                + " GameFlowData=" + D(gf) + " ConditionalInstructionData=" + D(ci)
                + " NewsData=" + D(news) + " jsonHead=" + Head(JsonOf("GameFlowDataJson"), 48));

            int n = Cnt(gf);
            for (int i = 0; i < n && i < 8; i++)
            {
                object f = At(gf, i);
                object turns = Prop(f, "Turns");                 
                int tn = Cnt(turns);
                object t0 = tn > 0 ? At(turns, 0) : null;        
                object steps = t0 == null ? null : Prop(t0, "Steps");
                int sn = Cnt(steps);
                object s0 = sn > 0 ? At(steps, 0) : null;        
                ProbeLog.Line("[DP-P1] flow[" + i + "]"
                    + " id=" + Q(Str(Prop(f, "id")))
                    + " StoryPack=" + Q(Str(Prop(f, "StoryPack")))
                    + " Path=" + Q(Str(Prop(f, "Path")))
                    + " turns=" + tn + " steps(turn0)=" + sn
                    + " frags(step0)=" + CntAny(s0 == null ? null : Prop(s0, "Fragments")));
            }
        }

        
        
        

        



        private static void Pre_Initialize(object __1)
        {
            if (!(P1 || P5)) return;                    
            try
            {
                if (P5 && __1 != null) BodyP5a(__1);              
                _lastTextAssets = (P1 || P2 || P3) ? __1 : null;  
            }
            catch (Exception e) { Err("P5a/Init", e); }
        }

        
        
        

        
        private static void Pre_LdftaCount(object __0)
        {
            if (!P1B) return;                           
            try
            {
                ProbeLog.Line("[DP-P1b] LoadDataFromTextAssets call#" + (++_ldftaCalls)
                              + " host=" + (__0 == null ? "null" : "ok"));
            }
            catch { }
        }

        
        private static void Pre_LoadData(object __0)
        {
            if (!(P2 || P3)) return;                    
            _lastTextAssets = __0;
            try { if (P2 && __0 != null) BodyP2Write(__0); } catch (Exception e) { Err("P2", e); }
            try { if (P3 && __0 != null) BodyP3Write(__0); } catch (Exception e) { Err("P3", e); }
        }

        private static void BodyP2Write(object host)
        {
            string json = JsonOf("NewsDataJson");
            if (string.IsNullOrEmpty(json))
            { ProbeLog.Error("[DP-P2] NewsDataJson 为空 ⇒ INVALID（不是 FAILED）"); return; }
            if (json.IndexOf(P2Marker, StringComparison.Ordinal) >= 0)
            { ProbeLog.Line("[DP-P2] 哨兵已在，跳过（幂等）"); return; }

            int a = TitleTailForPack(json, "StoryPack_Main");
            int b = TitleTailForPack(json, "StoryPack_Rizia");
            if (a < 0 && b < 0)
            { ProbeLog.Error("[DP-P2] 找不到可标记的 Title 值尾部 ⇒ INVALID（定位器假设失效）"); return; }

            
            int[] pos = (a >= 0 && b >= 0)
                ? (a == b ? new[] { a } : (a > b ? new[] { a, b } : new[] { b, a }))
                : (a >= 0 ? new[] { a } : new[] { b });
            var sb = new StringBuilder(json, json.Length + P2Marker.Length * pos.Length + 16);
            for (int k = 0; k < pos.Length; k++) sb.Insert(pos[k], P2Marker);   
            string patched = sb.ToString();

            bool ok = Set(host, "NewsDataJson", patched);
            string back = JsonOf("NewsDataJson");
            ProbeLog.Mark("[DP-P2] write ok=" + ok
                + " chars=" + json.Length + "->" + (back == null ? -1 : back.Length)
                + " markerHits=" + CountOf(back, P2Marker)
                + " atM=" + (a >= 0) + " atR=" + (b >= 0) + " head=" + Head(json, 44));
        }

        private static void VerifyP2()
        {
            object news = Stat(_edmType, "NewsData");
            int n = Cnt(news), hits = 0;
            var sb = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                object it = At(news, i);
                object props = Prop(it, "NewsProperties");
                string title = props == null ? null : Str(Prop(props, "Title"));
                if (title == null || title.IndexOf(P2Marker, StringComparison.Ordinal) < 0) continue;
                hits++;
                if (hits <= 4)
                    sb.Append(" {").Append(i).Append(':').Append(Str(Prop(it, "NameInDatabase")))
                      .Append("/turn=").Append(Iv(it, "TurnNo")).Append('}');
            }
            ProbeLog.Mark("[DP-P2] verify newsFiltered=" + n + " markerHits=" + hits
                + " at=" + (sb.Length == 0 ? "-" : sb.ToString()));
        }

        private static void BodyP3Write(object host)
        {
            string json = JsonOf("ConditionalInstructionDataJson");
            if (string.IsNullOrEmpty(json))
            { ProbeLog.Error("[DP-P3] CI 根为空 ⇒ INVALID"); return; }
            if (json.IndexOf(P3Name, StringComparison.Ordinal) >= 0)
            { ProbeLog.Line("[DP-P3] 已存在，跳过（幂等）"); return; }

            string why;
            string patched = AppendItem(json, P3Payload(), out why);
            if (why != null) { ProbeLog.Error("[DP-P3] 插入失败：" + why + " ⇒ INVALID"); return; }

            bool ok = Set(host, "ConditionalInstructionDataJson", patched);
            string back = JsonOf("ConditionalInstructionDataJson");
            ProbeLog.Mark("[DP-P3] write ok=" + ok
                + " chars=" + json.Length + "->" + (back == null ? -1 : back.Length)
                + " markerHits=" + CountOf(back, P3Name)
                + " turn=" + P3Turn + " step=" + P3Step + " prio=" + P3Priority
                + " head=" + Head(json, 44));
        }

        private static void VerifyP3()
        {
            object ci = Stat(_edmType, "ConditionalInstructionData");
            int n = Cnt(ci), hits = 0, idx = -1;
            string detail = "-";
            for (int i = 0; i < n; i++)
            {
                object it = At(ci, i);
                if (Str(Prop(it, "NameInDatabase")) != P3Name) continue;
                hits++; idx = i;
                object props = Prop(it, "ConditionalInstructionProperties");
                detail = "turn=" + Iv(it, "CheckOnTurnNo") + " step=" + Iv(it, "CheckOnStepNo")
                       + " prio=" + Iv(it, "Priority") + " isDone=" + Bv(it, "IsDone")
                       + " instr#=" + Cnt(props == null ? null : Prop(props, "ConditionalInstructions"));
            }
            ProbeLog.Mark("[DP-P3] verify ciNull=" + (ci == null) + " ciFiltered=" + n
                + " markerHits=" + hits + " idx=" + idx + " " + detail);
        }

        








        private static string P3Payload()
        {
            bool live = P3Turn >= 1 && P3Step >= 1;      
            return "{"
                + "\"Id\":\"" + P3Id + "\","
                + "\"Path\":\"Sordland/Conditional Instructions/Probe\","
                + "\"IsWIP\":false,\"Notes\":\"OI probe P3\","
                + "\"NameInDatabase\":\"" + P3Name + "\","
                + "\"AppBundleProperties\":{\"StoryPacks\":[\"StoryPack_Main\",\"StoryPack_Rizia\"]},"
                + "\"ConditionalInstructionProperties\":{"
                  + "\"IsDone\":false,\"Priority\":" + P3Priority + ",\"IsOneTime\":true,"
                  + "\"CheckPerTurn\":false,\"CheckPerStep\":false,\"CheckPerStoryFragment\":false,"
                  + "\"CheckOnTurnNo\":" + P3Turn + ",\"CheckOnStepNo\":" + P3Step + ","
                  + "\"ConditionalInstructions\":[{"
                    + "\"Condition\":\"" + (live ? "true" : "") + "\","
                    + "\"Instruction\":\""
                      + (live ? "EnableDecision(\\\"Floating_Decision_ReligiousRevenues\\\");" : "")
                    + "\""
                  + "}]"
                + "}}";
        }

        
        
        

        
        private static void Post_EnableDecision(object __instance, string __0)
        {
            if (!P4) return;                            
            try
            {
                ProbeLog.Mark("[DP-P4] ARM name=" + Q(__0)
                    + " turn=" + Iv(__instance, "currentTurnNo") + " step=" + Iv(__instance, "currentStepNo")
                    + " armed=" + Armed(__instance)
                    + " done=" + Cnt(Prop(__instance, "doneStoryFragmentsNames")));
            }
            catch (Exception e) { Err("P4a", e); }
        }

        
        private static void Post_TryProcessDecision(object __instance, string __0, bool __result)
        {
            if (!P4) return;                            
            try
            {
                ProbeLog.Mark("[DP-P4] PROCESS name=" + Q(__0) + " result=" + __result
                    + " turn=" + Iv(__instance, "currentTurnNo") + " step=" + Iv(__instance, "currentStepNo")
                    + " armed=" + Armed(__instance));
            }
            catch (Exception e) { Err("P4b", e); }
        }

        



        private static void Post_EvaluateCurrentStep(object __instance)
        {
            if (!P4C) return;                           
            try
            {
                int t = Iv(__instance, "currentTurnNo"), s = Iv(__instance, "currentStepNo");
                int armed = Cnt(Prop(__instance, "enabledNotDoneStoryFragmentsNames"));
                string key = t + ":" + s + ":" + armed;
                if (key == _lastTickKey) return;        
                _lastTickKey = key;
                ProbeLog.Mark("[DP-P4] TICK turn=" + t + " step=" + s + " armed=" + Armed(__instance)
                    + " active=" + Bv(__instance, "isStoryFragmentActive"));
            }
            catch (Exception e) { Err("P4c", e); }
        }

        


        private static void Post_PanelSetup(object __0)
        {
            if (!P4D) return;                           
            try
            {
                object props = Prop(__0, "DecisionProperties");
                ProbeLog.Mark("[DP-P4] PANEL decision=" + Q(Str(Prop(__0, "NameInDatabase")))
                    + " title=" + Q(Str(props == null ? null : Prop(props, "Title")))
                    + " options=" + Cnt(props == null ? null : Prop(props, "Options")));
            }
            catch (Exception e) { Err("P4d", e); }
        }

        

        private static void Post_LuaRun(string __0)
        {
            if (!P4E) return;                           
            try
            {
                if (__0 == null) return;
                if (__0.IndexOf("EnableDecision", StringComparison.Ordinal) < 0
                    && __0.IndexOf("EvaluateConditionalInstruction", StringComparison.Ordinal) < 0) return;
                ProbeLog.Line("[DP-P4e] Run lua=" + Q(Head(__0, 120)));
            }
            catch { }
        }

        private static string Armed(object inst)
        {
            object l = Prop(inst, "enabledNotDoneStoryFragmentsNames");
            int n = Cnt(l);
            if (n <= 0) return "0[]";
            var sb = new StringBuilder();
            sb.Append(n).Append('[');
            for (int i = 0; i < n && i < 8; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(Str(At(l, i)));
            }
            if (n > 8) sb.Append(",…");
            return sb.Append(']').ToString();
        }

        
        
        

        


        private static void BodyP5a(object host)
        {
            object ta = Prop(host, "gameFlowData");
            ProbeLog.Mark("[DP-P5a] gameFlowData asset="
                + (ta == null ? "(null)" : Q(Str(Prop(ta, "name"))))
                + " jsonLen=" + Len(JsonOf("GameFlowDataJson")));
        }

        


        private static void Post_TextAssetText(object __instance, ref string __result)
        {
            if (!P5B) return;                           
            try
            {
                _p5AllReads++;                          
                string nm = Str(Prop(__instance, "name"));
                bool looks = (nm != null && nm.IndexOf("GameFlow", StringComparison.OrdinalIgnoreCase) >= 0)
                          || (__result != null
                              && __result.IndexOf("\"Turns\"", StringComparison.Ordinal) >= 0
                              && __result.IndexOf("\"Fragments\"", StringComparison.Ordinal) >= 0);
                if (!looks || _p5Hits >= 16) return;    
                _p5Hits++;
                ProbeLog.Mark("[DP-P5b] get_text name=" + Q(nm) + " len=" + Len(__result)
                    + " sha8=" + Sha8(__result) + " all=" + _p5AllReads);
            }
            catch { }
        }

        
        
        

        
        private static MethodInfo Find(Type t, string name, params Type[] args)
        {
            if (t == null) return null;
            try
            {
                if (args == null || args.Length == 0)
                {
                    var m0 = t.GetMethod(name, All, null, Type.EmptyTypes, null);
                    return m0 ?? AccessTools.Method(t, name);
                }
                var m = t.GetMethod(name, All, null, args, null);
                if (m != null) return m;
                
                foreach (var cand in t.GetMethods(All))
                    if (cand.Name == name && cand.GetParameters().Length == args.Length) return cand;
                return null;
            }
            catch { return null; }
        }

        

        private static MethodInfo FindArity(Type t, string name, int arity)
        {
            if (t == null) return null;
            try
            {
                foreach (var m in t.GetMethods(All))
                    if (m.Name == name && m.GetParameters().Length == arity) return m;
            }
            catch { }
            return null;
        }

        







        private static Harmony Hp(Harmony root, string probe)
        {
            var id = (root == null ? "com.dell.suzerain.oikonomia.probe.dp" : root.Id) + "." + probe;
            var h = new Harmony(id);
            try { ProbeTier.Register(id, h); } catch (Exception e) { Err("Hp/Register", e); }
            return h;
        }

        



        private static void Mount(Harmony h, MethodInfo target, MethodInfo prefix, MethodInfo postfix,
            string label, string rva)
        {
            if (target == null)
            {
                _mountMissing++;
                ProbeLog.Error("[DP][mount] ✗ " + label + " 方法不存在（这行本身即结论）");
                ProbeStatus.Record("dp:" + label, "missing", label, "方法不存在");
                return;
            }
            if (h == null)
            {
                _mountFailed++;
                ProbeLog.Error("[DP][mount] ✗ " + label + " 没有可用 Harmony 实例（内部错误）");
                ProbeStatus.Record("dp:" + label, "failed", label, "Harmony 实例为 null");
                return;
            }
            string refusal = null;
            try { refusal = SafeResolve.PatchRefusal(target); }
            catch (Exception e) { refusal = "体检异常：" + e.GetType().Name; }
            if (refusal != null)
            {
                _mountRefused++;
                ProbeLog.Mark("[DP][mount] · " + label + " 未挂（闸门）：" + refusal);
                ProbeStatus.Record("dp:" + label, "skipped", label, refusal);
                return;
            }
            try
            {
                h.Patch(target,
                    prefix == null ? null : new HarmonyMethod(prefix),
                    postfix == null ? null : new HarmonyMethod(postfix));
                _mountOk++;
                ProbeLog.Mark("[DP][mount] ✓ " + label + "  rva=" + rva + "  owner=" + h.Id);
                ProbeStatus.Record("dp:" + label, "mounted", label, "rva=" + rva + " owner=" + h.Id);
            }
            catch (Exception e)
            {
                _mountFailed++;
                ProbeLog.Error("[DP][mount] ✗ " + label + " 挂载失败：" + e.GetType().Name + " : " + e.Message);
                ProbeStatus.Record("dp:" + label, "failed", label, e.GetType().Name + " : " + e.Message);
            }
        }

        
        private static void LoadCfg()
        {
            try
            {
                var path = System.IO.Path.Combine(ProbeLog.Dir, "oi-probe.json");
                _cfg = ProbeDecisionCfg.Load(path);
            }
            catch (Exception e)
            {
                _cfg = new ProbeDecisionCfg();          
                Err("LoadCfg", e);
            }
        }

        

        
        private static object Stat(Type t, string name)
        {
            if (t == null) return null;
            try
            {
                var p = t.GetProperty(name, All);
                if (p != null && p.CanRead) return p.GetValue(null);
                var f = t.GetField(name, All);
                if (f != null) return f.GetValue(null);
            }
            catch { }
            return null;
        }

        
        private static object Prop(object o, string name)
        {
            if (!Reflect.Usable(o)) return null;
            try
            {
                var t = o.GetType();
                var p = AccessTools.Property(t, name);
                if (p != null && p.CanRead) return p.GetValue(o);
                var m = AccessTools.Method(t, "get_" + name);
                return m == null ? null : m.Invoke(o, null);
            }
            catch { return null; }
        }

        private static object At(object list, int i)
        {
            if (list == null) return null;
            try
            {
                var p = AccessTools.Property(list.GetType(), "Item");
                return p == null ? null : p.GetValue(list, new object[] { i });
            }
            catch { return null; }
        }

        private static int Cnt(object list) { return Reflect.ListCount(list); }

        private static int CntAny(object coll)
        {
            if (coll == null) return -1;
            var arr = coll as Array;
            if (arr != null) return arr.Length;
            int n = Reflect.ListCount(coll);
            if (n >= 0) return n;
            var c = coll as ICollection;
            return c == null ? -1 : c.Count;
        }

        private static int Iv(object o, string name)
        {
            try { var v = Prop(o, name); return v == null ? -1 : Convert.ToInt32(v, CultureInfo.InvariantCulture); }
            catch { return -1; }
        }

        private static bool Bv(object o, string name)
        {
            try { var v = Prop(o, name); return v != null && Convert.ToBoolean(v); } catch { return false; }
        }

        private static string Str(object o) { return Reflect.Str(o); }

        private static bool Set(object host, string field, string value)
        {
            try { return Reflect.SetPropOrField(host, field, value); } catch { return false; }
        }

        private static string JsonOf(string field)
        {
            return _lastTextAssets == null ? null : Str(Prop(_lastTextAssets, field));
        }

        

        private static void Err(string who, Exception e)
        {
            try
            {
                ProbeLog.Error("[DP][" + who + "] 异常（已吞掉，不影响游戏与其它探针）："
                               + e.GetType().Name + " : " + e.Message);
            }
            catch { }
        }

        private static string Q(string s) { return s == null ? "(null)" : "\"" + s + "\""; }
        private static int Len(string s) { return s == null ? -1 : s.Length; }
        private static string D(object list) { return list == null ? "null" : "count=" + Cnt(list); }

        private static string Head(string s, int n)
        {
            if (s == null) return "(null)";
            var x = s.Replace("\r", " ").Replace("\n", " ").Trim();
            return x.Length <= n ? x : x.Substring(0, n) + "…";
        }

        private static int CountOf(string hay, string needle)
        {
            if (string.IsNullOrEmpty(hay) || string.IsNullOrEmpty(needle)) return 0;
            int c = 0, i = 0;
            while ((i = hay.IndexOf(needle, i, StringComparison.Ordinal)) >= 0) { c++; i += needle.Length; }
            return c;
        }

        private static string Sha8(string s)
        {
            try
            {
                using (var sha = System.Security.Cryptography.SHA256.Create())
                {
                    var b = sha.ComputeHash(Encoding.UTF8.GetBytes(s ?? ""));
                    var sb = new StringBuilder(8);
                    for (int i = 0; i < 4; i++) sb.Append(b[i].ToString("x2", CultureInfo.InvariantCulture));
                    return sb.ToString();
                }
            }
            catch { return "?"; }
        }

        

        






        private static int TitleTailForPack(string json, string pack)
        {
            try
            {
                int pk = json.IndexOf("\"" + pack + "\"", StringComparison.Ordinal);
                if (pk < 0) return -1;
                int nm = json.LastIndexOf("\"NameInDatabase\"", pk, StringComparison.Ordinal);
                if (nm < 0) return -1;
                int t = json.IndexOf("\"Title\":\"", nm, StringComparison.Ordinal);
                if (t < 0 || t > pk) return -1;                 
                int i = t + "\"Title\":\"".Length;
                while (i < json.Length)
                {
                    char c = json[i];
                    if (c == '\\') { i += 2; continue; }         
                    if (c == '"') return i;                      
                    i++;
                }
            }
            catch { }
            return -1;
        }

        




        private static string AppendItem(string raw, string oneItemJson, out string why)
        {
            why = null;
            if (string.IsNullOrEmpty(raw)) { why = "raw 为空"; return raw; }
            var t = raw.TrimEnd();
            int close = t.LastIndexOf(']');
            if (close < 0) { why = "找不到 ']'"; return raw; }
            int open = t.LastIndexOf('[', close);
            if (open < 0) { why = "找不到 '['"; return raw; }
            string inside = t.Substring(open + 1, close - open - 1).Trim();
            string sep = inside.Length == 0 ? "" : ",";
            return t.Insert(close, sep + oneItemJson);
        }
    }
}
