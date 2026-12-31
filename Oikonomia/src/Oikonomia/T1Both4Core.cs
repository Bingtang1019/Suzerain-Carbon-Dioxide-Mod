




























using System;
using System.Collections.Generic;

namespace Oikonomia
{
    
    internal enum T14Verdict
    {
        
        Refused = 0,
        
        NotOurs = 1,
        
        AlreadyInjected = 2,
        
        Inject = 3,
    }

    







    internal enum T14Screen
    {
        
        None = 0,
        
        BothProjects = 1,
        
        AskBudget = 2,
    }

    



    internal sealed class T14Env
    {
        
        public bool Enabled;
        



        public bool AskEnabled = true;
        



        public string AskEconWhy;
        
        public string Mode;
        
        public string HandlerType;
        
        public string[] NodeIds;
        
        public string[] MenuTexts;
        
        public int ChoicesCount = -1;
        
        public int PathsCount = -1;
        
        public int PositionsCount = -1;
        
        public bool EngineListPresent;
        
        public string EngineWhy;
        
        public bool SameListAsEngine;
        
        public string ReuseParentId;
        



        public bool NarrativeReady;
        
        public string NarrativeWhy;
        




        public string OptionNodeId;
        
        public string[] Crossed;
        
        public string CrossedWhy;
        
        public string Label;
    }

    
    internal sealed class T14Plan
    {
        public T14Verdict Verdict = T14Verdict.Refused;
        
        public T14Screen Screen = T14Screen.None;
        public string Why = "";
        
        public string Mode = T14.EngineMode;
        public string Label = "";
        public string OptionNodeId = "";
        
        public string Key = "";
        public string[] Crossed = new string[0];
        public int ChoicesBefore = -1, PathsBefore = -1, PositionsBefore = -1;

        public bool IsInject { get { return Verdict == T14Verdict.Inject; } }
        public bool IsUiMode { get { return Mode == T14.UiMode; } }
    }

    
    internal sealed class T14Post
    {
        
        public bool Keep;
        
        public bool Rollback;
        
        public int TargetCount = -1;
        public string Why = "";
    }

    
    internal static class T14
    {
        
        
        
        
        public const string DecisionDialogue = "0x010000000002ED5C";
        
        public const string DecisionNode = "0x01000004000090F5";
        
        public const string HighwayCandidate = "0x010000000002EE9B";
        
        public const string RailwayCandidate = "0x010000000002EEA3";
        





        public const string AskCandidateA = "0x010000000002EE14";
        
        public const string AskCandidateB = "0x010000000002EE2A";
        





        public const string HighwayInstruction = "0x01000006000B474A";
        
        public const string RailwayInstruction = "0x010000000002EF35";

        
        public const string HighwayFlag = "Turn01_InT_Investment_Highway";
        public const string RailwayFlag = "Turn01_InT_Investment_Railway";

        
        
        public const string EngineMode = "engine";
        





        public const string UiMode = "ui";
        









        public static readonly string[] HandlerTypeNames = new[]
        {
            "ConversationHandler",
            "NarrationConversationHandler",
            "PrologueEpilogueConversationHandler",
        };
        
        public const string HandlerTypeName = "ConversationHandler";

        
        public static bool IsAllowedHandlerType(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            for (int i = 0; i < HandlerTypeNames.Length; i++)
                if (string.Equals(HandlerTypeNames[i], name, StringComparison.Ordinal)) return true;
            return false;
        }

        
        public const int MenuLogCap = 20;

        
        
        

        
        public static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Trim().ToLowerInvariant();
        }

        
        public static bool SameId(string a, string b)
        {
            return string.Equals(Normalize(a), Normalize(b), StringComparison.Ordinal);
        }

        




        public static string KeyOf(string[] ids)
        {
            if (ids == null || ids.Length == 0) return "";
            var copy = new string[ids.Length];
            for (int i = 0; i < ids.Length; i++) copy[i] = Normalize(ids[i]);
            Array.Sort(copy, StringComparer.Ordinal);
            return string.Join("|", copy);
        }

        
        public static int IndexOfId(string[] ids, string target)
        {
            if (ids == null || ids.Length == 0) return -1;
            for (int i = 0; i < ids.Length; i++) if (SameId(ids[i], target)) return i;
            return -1;
        }

        






        public static bool QuickWhitelist(string[] ids)
        {
            return ScreenOf(ids) != T14Screen.None;
        }

        




        public static T14Screen ScreenOf(string[] ids)
        {
            if (ids == null || ids.Length < 2) return T14Screen.None;
            if (string.IsNullOrEmpty(ids[0]) || string.IsNullOrEmpty(ids[1])) return T14Screen.None;
            var firstTwo = new[] { ids[0], ids[1] };
            if (IsPair(firstTwo, HighwayCandidate, RailwayCandidate)) return T14Screen.BothProjects;
            if (IsPair(firstTwo, AskCandidateA, AskCandidateB)) return T14Screen.AskBudget;
            return T14Screen.None;
        }

        
        private static bool IsPair(string[] ids, string a, string b)
        {
            int i = IndexOfId(ids, a);
            int j = IndexOfId(ids, b);
            return i >= 0 && j >= 0 && i != j;
        }

        
        public static string NormalizeMode(string raw)
        {
            var s = Normalize(raw);
            if (s == EngineMode) return EngineMode;
            if (s == UiMode) return UiMode;
            return null;
        }

        
        
        

        




        public static T14Plan Decide(T14Env env)
        {
            var plan = new T14Plan();
            if (env == null) { plan.Why = "env=null"; return plan; }

            
            if (!env.Enabled)
            {
                plan.Why = "开关关闭（[T1] Enabled=false）⇒ 零副作用";
                return plan;
            }
            
            var mode = NormalizeMode(env.Mode);
            if (mode == null)
            {
                plan.Why = "未知 [T1] Mode400=\"" + (env.Mode ?? "") + "\"（只认 engine|ui）⇒ 拒绝，不猜";
                return plan;
            }
            plan.Mode = mode;

            
            if (!IsAllowedHandlerType(env.HandlerType))
            {
                plan.Why = "补丁目标类型=\"" + (env.HandlerType ?? "") + "\"（只允许 "
                           + string.Join(" / ", HandlerTypeNames) + "；IConversationHandler 是接口代理，不挂）";
                return plan;
            }

            
            
            int n = env.NodeIds == null ? 0 : env.NodeIds.Length;
            if (n < 2)
            {
                plan.Verdict = T14Verdict.NotOurs;
                plan.Why = "候选数=" + n + "（本屏原版恰好 2 项）";
                return plan;
            }
            if (string.IsNullOrEmpty(env.NodeIds[0]) || string.IsNullOrEmpty(env.NodeIds[1]))
            {
                plan.Why = "前两项里有 NodeId 读不到（null/空）⇒ 不注入（不猜）";
                return plan;
            }
            var firstTwo = new[] { env.NodeIds[0], env.NodeIds[1] };
            plan.Key = KeyOf(firstTwo);
            
            T14Screen screen = ScreenOf(firstTwo);
            if (screen == T14Screen.None)
            {
                plan.Verdict = T14Verdict.NotOurs;
                plan.Why = "id 集合不匹配：observed=" + FmtIds(firstTwo)
                           + "（白名单 = 阶段一{" + HighwayCandidate + "," + RailwayCandidate + "}"
                           + " / 阶段二{" + AskCandidateA + "," + AskCandidateB + "}）";
                return plan;
            }
            plan.Screen = screen;
            
            if (screen == T14Screen.AskBudget && !env.AskEnabled)
            {
                plan.Why = "阶段二开关关闭（[T1Ask] Enabled=false）⇒ 这一屏不追加"
                           + "（阶段一那一屏不受影响）";
                return plan;
            }

            
            string label = env.Label == null ? "" : env.Label.Trim();
            if (label.Length == 0)
            {
                plan.Why = "[T1] OptionText 为空 ⇒ 不注入（空行比不加更糟）";
                return plan;
            }
            plan.Label = label;

            
            
            
            if (env.ChoicesCount == 3)
            {
                string lastId = env.NodeIds.Length > 2 ? env.NodeIds[2] : null;
                string lastText = (env.MenuTexts != null && env.MenuTexts.Length > 2) ? env.MenuTexts[2] : null;
                bool lastIsOurs = SameId(lastId, env.OptionNodeId)
                                  && string.Equals(lastText, label, StringComparison.Ordinal);
                if (lastIsOurs)
                {
                    plan.Verdict = T14Verdict.AlreadyInjected;
                    plan.Why = "同一张表已加过（key=" + plan.Key + "，count=3，末项 NodeId/文案一致）⇒ 幂等跳过";
                    return plan;
                }
                plan.Why = "候选数=3 但末项不是我们加的（NodeId=\"" + (lastId ?? "null")
                           + "\" 文案=\"" + (lastText ?? "null") + "\"）⇒ 拒绝（不叠第二层）";
                return plan;
            }
            if (env.ChoicesCount != 2)
            {
                plan.Why = "候选数=" + env.ChoicesCount + "（读不到或不是 2）⇒ 拒绝";
                return plan;
            }

            plan.Label = label;
            plan.OptionNodeId = env.OptionNodeId;

            
            if (mode == UiMode)
            {
                if (string.IsNullOrEmpty(env.OptionNodeId))
                {
                    plan.Why = "ui 模式需要第三项的节点 id（读不到）";
                    return plan;
                }
                plan.Verdict = T14Verdict.Inject;
                plan.ChoicesBefore = env.ChoicesCount;
                plan.PathsBefore = env.PathsCount;
                plan.PositionsBefore = env.PositionsCount;
                plan.Why = "ui 模式（历史路线 C）：只往传进来的 List<Choice> 追加一项 —— **复现用，正常游戏不要用**";
                return plan;
            }

            
            if (!env.EngineListPresent)
            {
                plan.Why = "拿不到 FlowRunner._pendingChoices：" + (env.EngineWhy ?? "原因未知") + " ⇒ 不注入（不猜）";
                return plan;
            }
            if (!env.SameListAsEngine)
            {
                
                plan.Why = "传进来的 List<Choice> 与 _pendingChoices.Choices 不是同一对象"
                           + " ⇒ 只改 UI 会 soft-lock，拒绝注入";
                return plan;
            }
            if (env.PathsCount != 2 || env.PositionsCount != 2)
            {
                plan.Why = "平行表不等长：Choices=2 但 InstructionPaths=" + env.PathsCount
                           + " / _positions=" + env.PositionsCount + " ⇒ 拒绝（插入会立刻破坏 I2 不变量）";
                return plan;
            }

            
            if (!env.NarrativeReady)
            {
                plan.Why = "造不出我们自己的叙事节点：" + (env.NarrativeWhy ?? "原因未知")
                           + " ⇒ 不注入（**不**回退到复用原版候选：那条路只会再犯「只走 H-3 分支」）";
                return plan;
            }
            if (string.IsNullOrEmpty(env.OptionNodeId))
            {
                plan.Why = "第三项的节点 id 为空（"
                           + (screen == T14Screen.AskBudget ? "T1Ask4.OptionId" : "T1Narrative4.CandidateId")
                           + " 没接上）⇒ 不注入";
                return plan;
            }
            
            
            
            if (screen == T14Screen.BothProjects)
            {
                if (env.Crossed == null || env.Crossed.Length != 2
                    || string.IsNullOrEmpty(env.Crossed[0]) || string.IsNullOrEmpty(env.Crossed[1]))
                {
                    plan.Why = "两条指令 id 未通过校验：" + (env.CrossedWhy ?? "原因未知") + " ⇒ 不注入（不猜 id）";
                    return plan;
                }
            }
            
            
            
            if (!string.IsNullOrEmpty(env.ReuseParentId) && !SameId(env.ReuseParentId, DecisionDialogue))
            {
                plan.Why = "原版候选节点的 Parent=\"" + env.ReuseParentId + "\" 不是场次 " + DecisionDialogue
                           + " ⇒ 拒绝（候选 id 相同但场次不同，说明数据被改过）";
                return plan;
            }

            plan.Crossed = (screen == T14Screen.BothProjects)
                ? new[] { env.Crossed[0], env.Crossed[1] }
                : new string[0];
            plan.Verdict = T14Verdict.Inject;
            plan.ChoicesBefore = env.ChoicesCount;
            plan.PathsBefore = env.PathsCount;
            plan.PositionsBefore = env.PositionsCount;
            string tail = screen == T14Screen.AskBudget
                ? (env.AskEconWhy ?? "")
                : (env.CrossedWhy ?? "");
            plan.Why = "白名单命中（" + (screen == T14Screen.AskBudget ? "阶段二：先听哪个屏" : "阶段一：决策屏")
                       + "）key=" + plan.Key + "｜平行表 2/2/2｜第三项节点=" + plan.OptionNodeId
                       + "（我们自己造的候选，B 方案）｜crossed=" + FmtIds(plan.Crossed)
                       + "｜" + tail;
            return plan;
        }

        
        
        

        







        public static T14Post Postcheck(
            int choicesBefore, int pathsBefore, int positionsBefore,
            int choicesAfter, int pathsAfter, int positionsAfter,
            string newNodeId, string newMenuText,
            string expectNodeId, string expectLabel)
        {
            var post = new T14Post();
            int want = choicesBefore + 1;
            if (choicesBefore < 0) { post.Why = "before 条数未知（" + choicesBefore + "）⇒ 无法验收"; post.Rollback = true; return post; }

            if (choicesAfter != want)
            {
                post.Rollback = true; post.TargetCount = choicesBefore;
                post.Why = "Choices=" + choicesAfter + "（期望 " + want + "）";
                return post;
            }
            if (pathsAfter != want || positionsAfter != want)
            {
                post.Rollback = true; post.TargetCount = choicesBefore;
                post.Why = "平行表没跟上：InstructionPaths=" + pathsAfter + " _positions=" + positionsAfter
                           + "（都应为 " + want + "）⇒ 破坏 I2 不变量，回滚";
                return post;
            }
            if (!SameId(newNodeId, expectNodeId))
            {
                post.Rollback = true; post.TargetCount = choicesBefore;
                post.Why = "新项 NodeId=\"" + (newNodeId ?? "null") + "\"（期望 \"" + expectNodeId + "\"）⇒ 回滚";
                return post;
            }
            if (!string.Equals(newMenuText, expectLabel, StringComparison.Ordinal))
            {
                post.Rollback = true; post.TargetCount = choicesBefore;
                post.Why = "新项 MenuText=\"" + (newMenuText ?? "null") + "\"（期望 \"" + expectLabel + "\"）⇒ 回滚";
                return post;
            }
            post.Keep = true;
            post.TargetCount = want;
            post.Why = "三张平行表 " + choicesBefore + "/" + pathsBefore + "/" + positionsBefore
                       + " → " + choicesAfter + "/" + pathsAfter + "/" + positionsAfter + "，新项 NodeId/文案一致";
            return post;
        }

        
        
        

        
        public static string FmtIds(string[] ids)
        {
            if (ids == null) return "(null)";
            if (ids.Length == 0) return "[]";
            var parts = new string[ids.Length];
            for (int i = 0; i < ids.Length; i++) parts[i] = string.IsNullOrEmpty(ids[i]) ? "(空)" : ids[i];
            return "[" + string.Join(", ", parts) + "]";
        }

        
        public static string VerdictTag(T14Verdict v)
        {
            switch (v)
            {
                case T14Verdict.Inject: return "INJECT";
                case T14Verdict.AlreadyInjected: return "ALREADY";
                case T14Verdict.NotOurs: return "NOT-OURS";
                default: return "REFUSED";
            }
        }
    }
}
