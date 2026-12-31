using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace Oikonomia
{
    






















































    internal static class DecreeIsEnabledProbe
    {
        private const string Tag = "[OI][probe][lua]";

        private static ManualLogSource _log;

        
        private static string _lastSig;
        
        private static int _emits;
        private const int MaxEmits = 12;

        
        
        
        
        
        
        
        
        
        

        
        private static bool _snapshotDone;
        
        private static bool _snapshotHooked;
        
        private static int _snapshotAttempts;
        
        private static int _snapshotRetryIn;
        
        private static int _snapshotLastCount = -1;

        
        internal const int SnapshotMaxAttempts = 3;
        
        internal const int SnapshotRetryFrames = 30;

        
        internal const string SnapshotHead = "=== 装载后一次性快照 ===";

        






        internal static void Init(ManualLogSource log)
        {
            _log = log;
            HookAfterDataReady();
        }

        


















        private static void HookAfterDataReady()
        {
            if (_snapshotHooked) return;
            _snapshotHooked = true;
            try
            {
                VeinsInject.AddAfterDataReady(OnDataReadySnapshot);
            }
            catch (Exception e)
            {
                
                try
                {
                    _log?.LogWarning(Tag + " ⚠ 装载后快照订阅失败（面板路径仍可用）："
                                     + e.GetType().Name + ": " + e.Message);
                }
                catch { }
            }
        }

        





        private static void OnDataReadySnapshot()
        {
            try
            {
                if (_snapshotDone) return;
                if (!EconomyConfig.LuaEvalProbeOn) return;
                TakeSnapshot("VeinsInject.AfterDataReady");
            }
            catch (Exception e)
            {
                try { _log?.LogWarning(Tag + " ⚠ 装载后快照异常（仪器问题，不影响功能）：" + e.GetType().Name + ": " + e.Message); } catch { }
            }
        }

        








        internal static void Tick()
        {
            try
            {
                if (_snapshotDone) return;
                if (_snapshotRetryIn <= 0) return;
                if (!EconomyConfig.LuaEvalProbeOn) { _snapshotRetryIn = 0; return; }
                if (--_snapshotRetryIn > 0) return;
                TakeSnapshot("逐帧泵重试");
            }
            catch (Exception e)
            {
                _snapshotRetryIn = 0;
                try { _log?.LogWarning(Tag + " ⚠ 快照重试异常（已停止重试，不影响功能）：" + e.GetType().Name); } catch { }
            }
        }

        





        private static void TakeSnapshot(string trigger)
        {
            int count = DecreesCountFast();
            _snapshotLastCount = count;

            if (count <= 0)
            {
                if (_snapshotAttempts < SnapshotMaxAttempts) _snapshotAttempts++;

                if (_snapshotAttempts < SnapshotMaxAttempts)
                {
                    _snapshotRetryIn = SnapshotRetryFrames;
                    Info(SnapshotHead + " 待命（触发=" + trigger + "）：DecreesData="
                         + (count < 0 ? "读不到" : count + " 条")
                         + "（**此刻还没装载**，不是「没东西」）⇒ 保留重试机会：第 "
                         + _snapshotAttempts + "/" + SnapshotMaxAttempts + " 次，隔 "
                         + SnapshotRetryFrames + " 帧再试");
                    return;
                }

                
                _snapshotDone = true;
                Info(SnapshotHead + " 未成（触发=" + trigger + "）：DecreesData="
                     + (count < 0 ? "读不到（反射失败）" : "0 条")
                     + "，已试 " + _snapshotAttempts + " 次（含 " + SnapshotRetryFrames + " 帧间隔重试）"
                     + " ⇒ **本探针不对「有没有法令」下任何结论**（此刻还没装载）；"
                     + "等下一次装载或开面板时再判（面板路径不受影响）");
                return;
            }

            
            _snapshotDone = true;
            _snapshotRetryIn = 0;
            Info(SnapshotHead + "（触发=" + trigger
                 + " ｜ DecreesData=" + count + " 条 ｜ 面板=null（本次没开面板，H/I 会自述跳过）"
                 + " ⇒ 本行之后是 A–L 全组，**K/L 不依赖面板**）");
            RunAll(null);
        }

        




        private static int DecreesCountFast()
        {
            try
            {
                var edm = Reflect.FindType("EntityDataManager");
                if (edm == null) return -1;
                object list = Reflect.Static(edm, "DecreesData");
                if (list == null) return -1;
                return CountMembers(list);
            }
            catch { return -1; }
        }

        




        internal static void OnPanelSetup(string gateSummary, object panel, int rows)
        {
            try
            {
                if (!EconomyConfig.LuaEvalProbeOn) return;
                if (_emits >= MaxEmits) return;
                string sig = (gateSummary ?? "") + "|" + rows;
                if (sig == _lastSig) return;      
                _lastSig = sig;
                _emits++;
                Info("首行（这是判读的锚）：行数(instantiatedDecrees)=" + rows
                     + " ｜" + gateSummary
                     + "   ← 若 K=32 而行数=0 ⇒ 过滤后交到 Setup 之前就断了；若 K=0 ⇒ Decrees.Listed 本身就空");
                RunAll(panel);
            }
            catch (Exception e)
            {
                try { _log?.LogWarning(Tag + " ⚠ 探针自身异常（这是仪器问题，不是功能问题）：" + e.GetType().Name + ": " + e.Message); } catch { }
            }
        }

        
        
        

        private static void RunAll(object panel)
        {
            Type luaType = null;
            try { luaType = Reflect.FindType("VeinsLuaHelper"); } catch { }

            LuaHelperPresence(luaType);   
            HardCoded(luaType);           
            Variables(luaType);           
            Decrees();                    
            PanelAndListed(panel);        
        }

        
        private static void LuaHelperPresence(Type luaType)
        {
            try
            {
                string helper = luaType == null ? "✘ 类型未找到（VeinsLuaHelper）" : luaType.FullName;
                string mgr = "✘ 类型未找到（VeinsRuntimeManager）";
                object lua = null;
                try
                {
                    var tMgr = Reflect.FindType("VeinsRuntimeManager");
                    if (tMgr != null)
                    {
                        lua = Reflect.Static(tMgr, "Lua");
                        mgr = tMgr.FullName + ".Lua = " + Describe(lua);
                    }
                }
                catch (Exception e) { mgr = "读 VeinsRuntimeManager.Lua 异常：" + e.GetType().Name; }
                Info("A 引擎存在性：LuaHelper=" + helper + " ｜" + mgr);
            }
            catch (Exception e) { Info("A ⚠ 读不到（仪器问题）：" + e.GetType().Name); }
        }

        
        private static void HardCoded(Type luaType)
        {
            Info("B 硬编码真值：IsTrue(\"1 == 1\") = " + CallIsTrue(luaType, "1 == 1") + "   ← 必须 true，否则引擎坏");
            Info("C 硬编码假值：IsTrue(\"1 == 2\") = " + CallIsTrue(luaType, "1 == 2") + "   ← 必须 false");
        }

        
        private static void Variables(Type luaType)
        {
            
            
            Info("D 内置变量：GetVariable(\"BaseGame.Policy_Welfare_HealthPrivatization\") = "
                 + CallGetVariable(luaType, "BaseGame.Policy_Welfare_HealthPrivatization")
                 + "   ← nil ⇒ 引擎变量表没建好 / 名字换算失败");
            
            Info("E 我们的变量：GetVariable(\"BaseGame.OI_AgriModeSeeded\") = "
                 + CallGetVariable(luaType, "BaseGame.OI_AgriModeSeeded"));
        }

        
        private static void Decrees()
        {
            object list = null;
            try
            {
                var edm = Reflect.FindType("EntityDataManager");
                if (edm == null) { Info("F ⚠ EntityDataManager 类型未找到（仪器问题）"); return; }
                list = Reflect.Static(edm, "DecreesData");
            }
            catch (Exception e) { Info("F ⚠ 读 DecreesData 异常（仪器问题）：" + e.GetType().Name); return; }
            if (list == null) { Info("F ⚠ DecreesData=null（仪器问题）"); return; }

            int total = CountMembers(list);
            if (total < 0) { Info("F ⚠ DecreesData 读不到 Count（仪器问题）"); return; }

            
            
            
            
            
            
            
            
            
            bool flowUp = FlowAvailable();

            int firstPrinted = 0, ours = 0, van = 0, oursOn = 0, vanOn = 0;
            int flowGated = 0, oursUnknown = 0, vanUnknown = 0, gatedUnread = 0;
            var extra = new List<string>();   
            var gatedSample = new List<string>();

            for (int i = 0; i < total; i++)
            {
                object d = ItemAt(list, i);
                if (d == null) continue;
                object props = Reflect.Prop(d, "DecreeProperties");
                if (props == null) continue;

                string name = S(Reflect.Prop(d, "NameInDatabase"));
                string panel = S(Reflect.Prop(props, "AssignedDecreePanel"));
                string expr = S(Reflect.Prop(props, "IsEnabled"));        
                int turn = Reflect.ToInt(Reflect.Prop(props, "HiddenUntilTurnNo"));
                int step = Reflect.ToInt(Reflect.Prop(props, "HiddenUntilStepNo"));

                
                var plan = ProbeCriteria.PlanIsEnabledRead(turn, step, flowUp);
                bool gated = ProbeCriteria.NeedsGameFlow(turn, step);
                if (gated)
                {
                    flowGated++;
                    if (gatedSample.Count < 3)
                        gatedSample.Add(name + "(turn=" + turn + " step=" + step + " panel=" + panel + ")");
                }

                
                string tri; string typeName; bool on;
                bool known;
                if (plan == ProbeCriteria.IsEnabledPlan.UnknownNeedsFlow)
                {
                    
                    tri = ProbeCriteria.UnknownIsEnabledText(turn, step);
                    typeName = "未读取";
                    on = false;
                    known = false;
                    gatedUnread++;
                }
                else
                {
                    on = ReadIsEnabledTri(d, out tri, out typeName);
                    known = !string.Equals(tri, "读不到", StringComparison.Ordinal) && tri != null
                            && !tri.StartsWith("非bool", StringComparison.Ordinal);
                }

                bool isOurs = string.Equals(panel, OurDecrees.PanelName, StringComparison.Ordinal);
                bool isVan = string.Equals(panel, OurDecrees.VanillaPanelName, StringComparison.Ordinal);
                if (isOurs) { ours++; if (!known) oursUnknown++; else if (on) oursOn++; }
                else if (isVan) { van++; if (!known) vanUnknown++; else if (on) vanOn++; }

                
                if (firstPrinted == 0)
                {
                    firstPrinted = 1;
                    Info("F 法令0：NameInDatabase=" + name
                         + " IsEnabledVar=\"" + Trim(expr) + "\""
                         + " IsEnabled=" + tri + "(rawType=" + typeName + ")"
                         + " IsEnabledInFlow=" + ProbeCriteria.IsEnabledInFlowText(turn, step, flowUp)
                         + " hiddenTurn=" + turn + " hiddenStep=" + step
                         + " panel=" + panel);
                }

                
                if ((isVan || isOurs) && extra.Count < 24)
                    extra.Add("   " + (isOurs ? "OI " : "VAN") + " " + name
                              + " expr=\"" + Trim(expr) + "\""
                              + " IsEnabled=" + tri + " rawType=" + typeName
                              + " flow=" + ProbeCriteria.IsEnabledInFlowText(turn, step, flowUp)
                              + " turn=" + turn + " step=" + step);
            }

            
            if (flowGated > 0)
            {
                Info("F·门控 DecreesData 里 HiddenUntilTurnNo>0 且 HiddenUntilStepNo>0 = " + flowGated
                     + " 条" + (flowUp
                        ? "｜GameFlowManager 已就绪 ⇒ **全部真读**"
                        : "｜GameFlowManager **未就绪** ⇒ 本次未读 " + gatedUnread
                          + " 条，报「未判定」（**不是 false**）"))
                ;
                Info("F·门控 依据：" + ProbeCriteria.WhyNeedsFlow);
                Info("F·门控 恢复条件：拿到 GameFlowManager 实例（`EconomyPatches.FlowInstanceFallback != null`，"
                     + "进程内第一次回合末 EndTurn 之后即可）⇒ 下一趟快照自动改为逐条真读。"
                     + "首几条=" + string.Join(" ", gatedSample.ToArray()));
            }

            Info("G 汇总：DecreesData=" + total
                 + " 我方=" + ours + " 我方true=" + oursOn
                 + (oursUnknown > 0 ? " 我方未判定=" + oursUnknown : "")
                 + " ｜原版面板=" + van + " 原版true=" + vanOn
                 + (vanUnknown > 0 ? " 原版未判定=" + vanUnknown : "")
                 + "   ← 静态预期：我方true=32、原版true≈15（15 条空串；另 4 条真表达式取决于 D 组变量）"
                 + (oursUnknown > 0 || vanUnknown > 0
                    ? "｜⚠ 有「未判定」时 true 的分母变小，**不许**把它读成缺数据或 false"
                    : ""));
            foreach (string line in extra) Info("G" + line);
            if (extra.Count >= 24) Info("G …（逐条清单已到 24 行上限，其余省略；这是限流不是缺失）");
        }

        






        private static bool FlowAvailable()
        {
            try { return EconomyPatches.FlowInstanceFallback != null; } catch { return false; }
        }

        


        private static int CountGatedInPanel(object list, string panelName)
        {
            try
            {
                int n = CountMembers(list);
                if (n < 0) return 0;
                int gated = 0;
                for (int i = 0; i < n; i++)
                {
                    object d = ItemAt(list, i);
                    if (d == null) continue;
                    object props = Reflect.Prop(d, "DecreeProperties");
                    if (props == null) continue;
                    string panel = S(Reflect.Prop(props, "AssignedDecreePanel"));
                    if (!string.Equals(panel, panelName, StringComparison.Ordinal)) continue;
                    if (ProbeCriteria.NeedsGameFlow(Reflect.ToInt(Reflect.Prop(props, "HiddenUntilTurnNo")),
                                                    Reflect.ToInt(Reflect.Prop(props, "HiddenUntilStepNo"))))
                        gated++;
                }
                return gated;
            }
            catch { return 0; }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        private static void PanelAndListed(object panel)
        {
            
            
            
            
            if (panel == null)
                Info("H/I 跳过：面板对象=null（本次**没开面板**，不是「面板里没东西」）"
                     + " ⇒ J/K/L 不依赖面板，照常跑");

            
            try
            {
                object page = panel == null ? null : Reflect.Prop(panel, "decreeListPage");
                if (panel == null) {  }
                else if (page == null) Info("H DecreeListPage：字段 decreeListPage = null（仪器：面板没绑定列表页）");
                else
                {
                    object inst = Reflect.Prop(page, "instantiatedDecrees");
                    Info("H DecreeListPage：" + page.GetType().FullName
                         + "  instantiatedDecrees=" + (inst == null ? "字段不存在/为 null" : DescribeCount(inst))
                         + "   ← 0 = 一条行都没建");
                }
            }
            catch (Exception e) { Info("H ⚠ 读不到（仪器问题）：" + e.GetType().Name); }

            
            try
            {
                object d0 = panel == null ? null : Reflect.Prop(panel, "currentOneTimeDecreesPanelData");
                if (panel == null) {  }
                else
                {
                    string nm = d0 == null ? "NULL" : S(Reflect.Prop(d0, "NameInDatabase"));
                    Info("I OneTimeDecreesPanel：currentOneTimeDecreesPanelData=" + (d0 == null ? "NULL" : nm)
                         + "  ｜我方常量=" + OurDecrees.PanelName + " 逐字节相等="
                         + string.Equals(nm, OurDecrees.PanelName, StringComparison.Ordinal));
                }
            }
            catch (Exception e) { Info("I ⚠ 读不到（仪器问题）：" + e.GetType().Name); }

            
            try
            {
                object list = null;
                var edm = Reflect.FindType("EntityDataManager");
                if (edm != null) list = Reflect.Static(edm, "DecreesData");
                int n = list == null ? -1 : CountMembers(list);
                for (int i = 0; i < 3 && i < n; i++)
                {
                    object d = ItemAt(list, i);
                    if (d == null) continue;
                    object pr = Reflect.Prop(d, "DecreeProperties");
                    Info("J DecreeData[" + i + "]：" + S(Reflect.Prop(d, "NameInDatabase"))
                         + " IsEnacted=" + CallBool0(d, "get_IsEnacted")
                         + " IsWIP=" + S(Reflect.Prop(d, "IsWIP"))
                         + " IsValid=" + CallBool0(d, "get_IsValid")
                         + " AssignedDecreePanel=" + (pr == null ? "?" : S(Reflect.Prop(pr, "AssignedDecreePanel"))));
                }
            }
            catch (Exception e) { Info("J ⚠ 读不到（仪器问题）：" + e.GetType().Name); }

            
            ListedCount("K", OurDecrees.PanelName, "我方面板");
            ListedCount("L", OurDecrees.VanillaPanelName, "原版索德兰面板（阳性对照）");
        }

        



        private static void ListedCount(string tag, string panelName, string who)
        {
            try
            {
                var t = Reflect.FindType("Decrees");
                if (t == null) { Info(tag + " ⚠ Decrees 类型未找到（Suzerain.Runtime）—— 仪器问题"); return; }

                
                
                
                
                
                int gatedInPanel = 0;
                try
                {
                    var edm0 = Reflect.FindType("EntityDataManager");
                    object list0 = edm0 == null ? null : Reflect.Static(edm0, "DecreesData");
                    if (list0 != null) gatedInPanel = CountGatedInPanel(list0, panelName);
                }
                catch { }

                if (ProbeCriteria.ListedMayThrow(gatedInPanel, FlowAvailable()))
                {
                    Info(tag + " 未调用 Decrees.Listed(\"" + panelName + "\")（" + who + "）："
                         + "该面板有 " + gatedInPanel + " 条门控条目，而 GameFlowManager 未就绪 ⇒ "
                         + "谓词会在 `d.IsEnabled` 抛 NRE 并把该条静默丢弃（真机实测：我方面板 32 条 ⇒ Listed 回 31 条）"
                         + " ⇒ **本行是「未判定」，不是「没有条目」**；"
                         + "依据与恢复条件见上面 F·门控 两行（EndTurn 后本行自动改回真调用）");
                    return;
                }

                object r; string why;
                if (!Reflect.TryInvokeStatic(t, "Listed", new object[] { panelName }, out r, out why))
                { Info(tag + " Decrees.Listed(\"" + panelName + "\") 调用失败：" + Trim(why) + "（" + who + "）"); return; }
                Info(tag + " Decrees.Listed(\"" + panelName + "\") = " + DescribeCount(r)
                     + "（" + who + "）   ← 这才是喂给 DecreeListPage::Setup 的列表长度"
                     + (gatedInPanel > 0 ? "｜注：该面板另有 " + gatedInPanel + " 条门控条目（本趟 GameFlowManager 已就绪）" : ""));
            }
            catch (Exception e)
            { Info(tag + " ⚠ Decrees.Listed 异常（仪器问题）：" + e.GetType().Name + ": " + e.Message); }
        }

        private static string DescribeCount(object coll)
        {
            if (coll == null) return "null";
            int n = CountMembers(coll);
            return (n < 0 ? "读不到 Count" : n.ToString()) + " 条（" + coll.GetType().Name + "）";
        }

        
        
        

        




        private static bool ReadIsEnabledTri(object d, out string tri, out string typeName)
        {
            tri = "读不到"; typeName = "?";
            try
            {
                var t = d.GetType();
                var p = AccessTools.Property(t, "IsEnabled");
                if (p == null || !p.CanRead) { tri = "读不到"; typeName = "属性缺失"; return false; }

                object raw;
                try { raw = p.GetValue(d); }
                catch (Exception e)
                {
                    var inner = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
                    tri = "读不到"; typeName = "getter 抛出 " + inner.GetType().Name;
                    return false;
                }

                if (raw == null) { tri = "读不到"; typeName = "null"; return false; }
                typeName = raw.GetType().FullName;
                if (raw is bool b) { tri = b ? "true" : "false"; return b; }

                
                tri = "非bool(" + SafeToString(raw) + ")";
                return false;
            }
            catch (Exception e) { tri = "读不到"; typeName = "探针异常 " + e.GetType().Name; return false; }
        }

        private static string CallIsTrue(Type luaType, string expr)
        {
            if (luaType == null) return "类型未找到";
            try
            {
                object r; string why;
                if (!Reflect.TryInvokeStatic(luaType, "IsTrue", new object[] { expr }, out r, out why))
                    return "调用失败(" + Trim(why) + ")";
                return Describe(r);
            }
            catch (Exception e) { return "异常(" + e.GetType().Name + ")"; }
        }

        private static string CallGetVariable(Type luaType, string name)
        {
            if (luaType == null) return "类型未找到";
            try
            {
                object r; string why;
                if (!Reflect.TryInvokeStatic(luaType, "GetVariable", new object[] { name }, out r, out why))
                    return "调用失败(" + Trim(why) + ")";
                return Describe(r);
            }
            catch (Exception e) { return "异常(" + e.GetType().Name + ")"; }
        }

        
        private static string CallBool0(object obj, string name)
        {
            try
            {
                var t = obj.GetType();
                var m = t.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                    null, Type.EmptyTypes, null);
                if (m == null) return "方法缺失";
                object r = m.Invoke(obj, null);
                if (r is bool b) return b ? "true" : "false";
                return r == null ? "null" : "非bool(" + r.GetType().Name + ")";
            }
            catch (Exception e)
            {
                var inner = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
                return "抛出" + inner.GetType().Name;
            }
        }

        private static string Describe(object o)
        {
            if (o == null) return "null";
            try { return SafeToString(o) + "(" + o.GetType().Name + ")"; }
            catch { return "?"; }
        }

        private static string SafeToString(object o)
        {
            try { return o.ToString(); } catch { return "?"; }
        }

        private static string S(object o) { try { return o == null ? "" : o.ToString(); } catch { return ""; } }

        private static string Trim(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= 96 ? s : s.Substring(0, 96) + "…";
        }

        private static int CountMembers(object list)
        {
            try { var p = list.GetType().GetProperty("Count"); if (p != null) return Convert.ToInt32(p.GetValue(list, null)); } catch { }
            try { var m = list.GetType().GetMethod("get_Count"); if (m != null) return Convert.ToInt32(m.Invoke(list, null)); } catch { }
            return -1;
        }

        private static object ItemAt(object list, int i)
        {
            try { var m = list.GetType().GetMethod("get_Item"); if (m != null) return m.Invoke(list, new object[] { i }); } catch { }
            return null;
        }

        private static void Info(string s)
        {
            try { _log?.LogInfo(Tag + " " + s); } catch { }
        }
    }
}
