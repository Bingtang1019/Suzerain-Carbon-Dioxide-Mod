using System;

namespace Oikonomia
{
    

























    internal static class ProbeCriteria
    {
        





        internal enum ArmVerdict
        {
            

            Unreadable = -1,

            
            NotArmed = 0,

            
            Armed = 1,

            

            Done = 2,
        }

        
        internal const string WhyFieldMissing = "GameFlowManager 上读不到名字表（enabledNotDoneStoryFragmentsNames / enabledStoryFragmentsNames）";
        internal const string WhyEmptyAll = "游戏的四张名字表此刻全是空的 ⇒ 判据还没就绪，不能据此说『没有』";
        internal const string WhyNoCount = "名字表的 Count 读不到（不是可枚举的 List<string>）";
        internal const string WhyThrew = "读取名字表时抛异常";

        










        internal static ArmVerdict Verdict(
            bool listsReadable, bool inEnabledNotDone, bool inEnabled, bool inDone, bool inDisabled)
        {
            if (!listsReadable) return ArmVerdict.Unreadable;
            if (inDisabled) return ArmVerdict.NotArmed;          
            if (inEnabledNotDone) return ArmVerdict.Armed;       
            if (inEnabled || inDone) return ArmVerdict.Done;     
            return ArmVerdict.NotArmed;                          
        }

        






        internal static bool ListsReadable(int enabledNotDoneN, int enabledN, int doneN, int disabledN)
        {
            if (enabledNotDoneN < 0 || enabledN < 0) return false;
            
            
            
            
            
            if (doneN < 0) doneN = 0;
            if (disabledN < 0) disabledN = 0;
            return (enabledNotDoneN + enabledN + doneN + disabledN) > 0;
        }

        
        internal static string ArmText(ArmVerdict v)
        {
            if (v == ArmVerdict.Armed) return "是";
            if (v == ArmVerdict.NotArmed) return "否";
            if (v == ArmVerdict.Done) return "已完成";
            return "读不到";
        }

        
        internal static bool IsFailure(ArmVerdict v) { return v == ArmVerdict.NotArmed; }

        
        internal static bool IsNormal(ArmVerdict v) { return v == ArmVerdict.Armed || v == ArmVerdict.Done; }

        





        internal static string RosterLine(int allN, int enabledN, int disabledN, int doneN, int enabledNotDoneN)
        {
            bool ok = ListsReadable(enabledNotDoneN, enabledN, doneN, disabledN);
            return "名单口径自证（阳性对照 + 分母）：all=" + N(allN)
                 + " enabled=" + N(enabledN)
                 + " disabled=" + N(disabledN)
                 + " done=" + N(doneN)
                 + " enabledNotDone=" + N(enabledNotDoneN)
                 + " ⇒ 判据=" + (ok ? "可用" : "不可用（这些数字全 0 或读不到 ⇒ 任何『不在名单里』都不算证据）");
        }

        private static string N(int n) { return n < 0 ? "读不到" : n.ToString(); }

        


        internal static string Explain(ArmVerdict v, string why)
        {
            if (v != ArmVerdict.Unreadable) return "";
            return "（" + (string.IsNullOrEmpty(why) ? "判据不可用" : why) + "）";
        }

        







        internal static string ProbeLine(
            string phase, int turn, int step, string stepName,
            ArmVerdict verdict, string why, string observation,
            int expectStep, int firstFireStep, int folded)
        {
            string s = "[OI][pillar][probe] " + phase
                     + " turn=" + turn + " step=" + step
                     + " stepName=" + stepName
                     + " 已在=" + ArmText(verdict)
                     + Explain(verdict, why)
                     + " 观察{" + observation + "}"
                     + " 期望step=" + expectStep + "(1基)";
            
            if (step != expectStep) s += "（非目标步，本行只作观测、不判）";
            if (IsNormal(verdict) && firstFireStep >= 0) s += " 首次落点=" + firstFireStep;
            return s + FoldedSuffix(folded);
        }

        
        
        

        





        internal static string PendingLoadLine(int loadId)
        {
            return "读档完成 ⇒ 已挂起待弹公告标记（load#" + loadId
                 + "；此刻本轮注入**尚未开始**，『本轮注入结果』还没产生 —— "
                 + "结果由随后的闸门判定点报出，本行不判）";
        }

        




        internal static string ConditionAText(string roundDescribe)
        {
            return "本轮注入判决（条件 A 的唯一依据）round{" + roundDescribe + "}";
        }

        
        
        

        




        internal sealed class RepeatGuard
        {
            private string _last;
            private int _suppressed;

            
            internal bool Should(string key, out int folded)
            {
                folded = _suppressed;
                if (string.Equals(_last, key, StringComparison.Ordinal))
                {
                    _suppressed++;
                    return false;
                }
                _last = key;
                _suppressed = 0;
                return true;
            }

            
            internal void Reset() { _last = null; _suppressed = 0; }

            
            internal int Suppressed { get { return _suppressed; } }
        }

        
        internal static string FoldedSuffix(int folded)
        {
            if (folded <= 0) return "";
            return "（同状态另有 " + folded + " 次重复已折叠）";
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal enum IsEnabledPlan
        {
            
            Read = 0,

            
            UnknownNeedsFlow = 1,
        }

        



        internal static bool NeedsGameFlow(int hiddenUntilTurnNo, int hiddenUntilStepNo)
        {
            return hiddenUntilTurnNo > 0 && hiddenUntilStepNo > 0;
        }

        
        internal const string WhyNeedsFlow =
            "有回合门控（HiddenUntilTurnNo>0 且 HiddenUntilStepNo>0）⇒ `get_IsEnabled` 会走 "
          + "`IsEnabledInFlow` 的 `GameFlowManager::get_CurrentTurnNo`（0x6FF10x）；"
          + "GameFlowManager 未就绪时游戏侧抛 NRE（实测：主菜单 / 未读档 load#0 时 121 条全抛）";

        






        internal static IsEnabledPlan PlanIsEnabledRead(int hiddenUntilTurnNo, int hiddenUntilStepNo,
                                                        bool gameFlowAvailable)
        {
            if (!NeedsGameFlow(hiddenUntilTurnNo, hiddenUntilStepNo)) return IsEnabledPlan.Read;
            return gameFlowAvailable ? IsEnabledPlan.Read : IsEnabledPlan.UnknownNeedsFlow;
        }

        

        internal static string UnknownIsEnabledText(int hiddenUntilTurnNo, int hiddenUntilStepNo)
        {
            return "未判定(turn=" + hiddenUntilTurnNo + " step=" + hiddenUntilStepNo
                 + "，需 GameFlowManager；**这不是 false**)";
        }

        








        internal static bool ListedMayThrow(int gatedEntriesInPanel, bool gameFlowAvailable)
        {
            return gatedEntriesInPanel > 0 && !gameFlowAvailable;
        }

        




        internal static string IsEnabledInFlowText(int hiddenUntilTurnNo, int hiddenUntilStepNo,
                                                   bool gameFlowAvailable)
        {
            if (!NeedsGameFlow(hiddenUntilTurnNo, hiddenUntilStepNo))
                return "true(推得：turn/step 皆<=0 ⇒ 前哨直接 return true)";
            return gameFlowAvailable
                ? "见 IsEnabled(同一趟已算过，不再重复调用)"
                : "未判定(GameFlowManager 未就绪，未调用)";
        }
    }
}
