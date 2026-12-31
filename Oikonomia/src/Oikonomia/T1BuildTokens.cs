














using System;
using System.Reflection;

namespace Oikonomia
{
    internal static partial class EconomyPatches
    {
        
        private static int _t1v2LogLines;            
        private const int T1v2LogCap = 120;
        private static bool _t1v2LogCapNotified;
        private static int _t1v2LogDropped;
        private static int _t1v2LogDropReportNext = 500;

        private static int _t1v2KeyLogLines;         
        private const int T1v2KeyLogCap = 600;
        private static bool _t1v2KeyCapNotified;
        private static int _t1v2KeyDropped;
        private static int _t1v2KeyDropReportNext = 500;

        





        private static bool IsKeyLog(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return false;
            return msg.IndexOf("[v2][decision]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][vars]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][swap]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][stage1]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][stage2]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][build]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][rejoin]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][scope]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[v2][install]", StringComparison.Ordinal) >= 0
                || msg.IndexOf("[记账]", StringComparison.Ordinal) >= 0;   
        }

        

        





        
        
        
        
        
        private static bool _t1v2PendingBoth;
        
        private static bool _t1v2BuildEnsured;
        
        private static int _t1v2BuildFail;

        





        internal static void EnsureBuildTokens(int turn)
        {
            try
            {
                if (_t1v2BuildEnsured) return;
                if (!EconomyConfig.T1BothOn) return;
                if (!IsTrue("BaseGame.Turn01_InT_Investment_Highway")) return;
                if (!IsTrue("BaseGame.Turn01_InT_Investment_Railway")) return;
                
                
                
                
                


                
                

                
                
                
                
                
                
                
                bool okE = ApplyBuildEntityUpdates(turn);
                if (!okE)
                {
                    _t1v2BuildFail++;
                    if (_t1v2BuildFail <= 5 || _t1v2BuildFail % 20 == 0)
                        Err("[OI][t1][v2][build] ✘✘ 每回合自检**失败**（第 " + _t1v2BuildFail
                            + " 次）⇒ 两条施工效果一条都没挂上；**闸门不落**，下回合重试（turn=" + turn + "）");
                    return;
                }
                _t1v2BuildEnsured = true;
                Info("[OI][t1][v2][build] 每回合自检：两条开工旗都为真 ⇒ 施工改走实体更新管道 ok=True"
                    + "（turn=" + turn + "）");
            }
            catch (Exception e) { Err("[OI][t1][v2][build] ✘ 自检异常：" + e.GetType().Name); }
        }

        





        private static bool ApplyBuildEntityUpdates(int turn)
        {
            try
            {
                var euT = ResolveTypeSimple("EntityUpdate");
                if (euT == null) { Err("[OI][t1][v2][build] ✘✘ 找不到 EntityUpdate 类型"); return false; }
                var helperT = ResolveTypeSimple("EntityHelper");
                if (helperT == null) { Err("[OI][t1][v2][build] ✘✘ 找不到 EntityHelper 类型"); return false; }

                MethodInfo apply = null;
                foreach (var m in helperT.GetMethods(BindingFlags.Public | BindingFlags.Static))
                {
                    if (m == null || m.Name != "ApplyEntityUpdates" || m.GetParameters().Length != 1) continue;
                    apply = m; break;
                }
                if (apply == null) { Err("[OI][t1][v2][build] ✘✘ 找不到 EntityHelper.ApplyEntityUpdates(1 参数)"); return false; }

                var ctor = euT.GetConstructor(new[] { typeof(string), typeof(string), typeof(string) });
                if (ctor == null) { Err("[OI][t1][v2][build] ✘✘ EntityUpdate 没有 (string,string,string) 构造"); return false; }

                var listT = apply.GetParameters()[0].ParameterType;
                object list = Activator.CreateInstance(listT);
                if (list == null) { Err("[OI][t1][v2][build] ✘✘ 造不出 " + listT.Name); return false; }
                var addM = listT.GetMethod("Add");
                if (addM == null) { Err("[OI][t1][v2][build] ✘✘ " + listT.Name + " 没有 Add"); return false; }

                object o1 = ctor.Invoke(new object[] { "Sordland_City_Lachaven", "StatusEffect_4", "Progress_Highway" });
                object o2 = ctor.Invoke(new object[] { "Sordland_City_Holsord", "StatusEffect_5", "Progress_Railway" });
                addM.Invoke(list, new[] { o1 });
                addM.Invoke(list, new[] { o2 });

                apply.Invoke(null, new[] { list });
                Info("[OI][t1][v2][build] ★ ApplyEntityUpdates 已调：Lachaven/StatusEffect_4=Progress_Highway ｜ "
                    + "Holsord/StatusEffect_5=Progress_Railway（turn=" + turn + "）");
                return true;
            }
            catch (Exception e)
            {
                Err("[OI][t1][v2][build] ✘✘ ApplyEntityUpdates 失败：" + e.GetType().Name + " — " + Short(e.Message));
                return false;
            }
        }

        
        internal static void FlushPendingBoth(int turn)
        {
            if (!_t1v2PendingBoth) return;
            _t1v2PendingBoth = false;
            Info("[OI][t1][v2][vars] ★ 本轮结算：补写「两条都开工」4 个变量（turn=" + turn
                + "｜点击时记意向、此处落盘 ⇒ 不会被轮末批量写覆盖）");
            try { WriteBothStartedV2(); }
            catch (Exception e) { Err("[OI][t1][v2][vars] ✘✘ 补写异常：" + e.GetType().Name); }
        }

        private static void WriteBothStartedV2()
        {
            string[] vars =
            {
                "BaseGame.Turn01_InT_Investment_Highway",
                "BaseGame.Turn01_InT_Investment_Railway",
                "BaseGameSupport.Journal_Turn01_PickedHighway",
                "BaseGameSupport.Journal_Turn01_PickedRailway",
            };
            int okN = 0;
            for (int i = 0; i < vars.Length; i++)
            {
                string lua = "Variable[\"" + vars[i] + "\"] = true;";
                bool ran = RunInstant(lua);
                bool back = false;
                try { back = IsTrue(vars[i] + " == true"); } catch { back = false; }
                if (back) okN++;
                string line = "[OI][t1][v2][vars] " + vars[i] + "：写入=" + (ran ? "ok" : "失败") + " 回读=" + (back ? "true ✓" : "false ✘");
                if (back) Info(line); else Err(line + "（★ 该变量没写成 ⇒ 「两条都算开工」不成立）");
            }
            Info("[OI][t1][v2][vars] ★ 汇总：" + okN + "/" + vars.Length + " 个变量回读为 true"
                + (okN == vars.Length ? " ⇒ 两条都算开工 ✓" : " ⇒ ✘✘ 未全绿，见上面逐条 ✘ 行"));

            
            
            
            
            
            
            
            
            bool p1 = RunInstant("Variable[\"BaseGame.Policy_Economy_HighwayProject\"] = true;");
            bool p2 = RunInstant("Variable[\"BaseGame.Policy_Economy_RailwayProject\"] = true;");
            bool b1 = false, b2 = false;
            try { b1 = IsTrue("BaseGame.Policy_Economy_HighwayProject"); } catch { }
            try { b2 = IsTrue("BaseGame.Policy_Economy_RailwayProject"); } catch { }
            Info("[OI][t1][v2][build] 政策旗 Highway=" + (b1 ? "true ✓" : "false ✘") + "(写" + p1 + ")"
                + " Railway=" + (b2 ? "true ✓" : "false ✘") + "(写" + p2 + ")");

            bool t1 = RunInstant("AddTokenStatus(\"Sordland_City_Lachaven\", \"Progress_Highway\");");
            bool t2 = RunInstant("AddTokenStatus(\"Sordland_City_Holsord\", \"Progress_Railway\");");
            Info("[OI][t1][v2][build] 施工挂载：Lachaven+Progress_Highway 调用=" + t1
                + " ｜ Holsord+Progress_Railway 调用=" + t2
                + "（★ 到「城市 Token」面板确认两条进度条都在）");
        }

        
        
        private static void Info(string msg)
        {
            try
            {
                if (IsKeyLog(msg))
                {
                    EmitCapped("判据行", msg, T1v2KeyLogCap,
                        ref _t1v2KeyLogLines, ref _t1v2KeyCapNotified, ref _t1v2KeyDropped, ref _t1v2KeyDropReportNext);
                    return;
                }
                EmitCapped("高频行（screen/click/menu）", msg, T1v2LogCap,
                    ref _t1v2LogLines, ref _t1v2LogCapNotified, ref _t1v2LogDropped, ref _t1v2LogDropReportNext);
            }
            catch { }
        }

        





        private static void EmitCapped(string tag, string msg, int cap,
            ref int used, ref bool notified, ref int dropped, ref int reportNext)
        {
            if (used >= cap)
            {
                dropped++;
                if (!notified)
                {
                    notified = true;
                    _log.LogWarning("[OI][t1][v2][throttle] ★ " + tag + " 已达上限 " + cap
                        + " ⇒ 后续同类不再记录（★ 这不等于「没发生」：丢弃量会按 500/1000/2000… 逐级报数）");
                    return;
                }
                if (dropped >= reportNext)
                {
                    int n = dropped;
                    reportNext *= 2;
                    _log.LogWarning("[OI][t1][v2][throttle] " + tag + " 已累计丢弃 " + n + " 条（上限 " + cap + "）");
                }
                return;
            }
            used++;
            _log.LogInfo(msg);
        }

        private static void Err(string msg)
        {
            
            
            
            try { _log.LogError(msg); }
            catch { }
        }
    }
}
