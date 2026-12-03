





















using System;
using System.Collections.Generic;

namespace Oikonomia
{
    
    internal enum T1ScreenKind
    {
        None = 0,
        Stage1 = 1,
        Stage2 = 2,
    }

    
    internal sealed class T1Classify
    {
        public T1ScreenKind Kind = T1ScreenKind.None;
        
        public string Why = "";
        
        public int HitAt = -1;
        
        public string Token = "";

        
        
        
        
        
        
        public T1ScreenKind ContentKind = T1ScreenKind.None;
        
        public string ScopeWhy = "";
        
        public bool ScopeDenied;

        public bool IsStage1 { get { return Kind == T1ScreenKind.Stage1; } }
        public bool IsStage2 { get { return Kind == T1ScreenKind.Stage2; } }

        public string Describe()
        {
            string s = "判定=" + Kind + " 命中项=" + (HitAt < 0 ? "—" : HitAt.ToString())
                     + " 令牌=[" + (Token ?? "") + "] 依据=" + (Why ?? "");
            if (ScopeDenied && ContentKind != T1ScreenKind.None)
                s += " ｜★内容谓词=" + ContentKind + "（**场次否决，不动手**）";
            if (!string.IsNullOrEmpty(ScopeWhy)) s += " ｜场次=" + ScopeWhy;
            return s;
        }
    }

    














    internal sealed class T1Scope
    {
        
        public bool Resolved;
        
        public bool Known;
        
        public bool Ours;
        
        public int ConversationId = -1;
        
        public int VanillaAnchors;
        
        public int OurAnchors;
        
        public string Why = "";

        
        public bool Allows { get { return Resolved && Known && Ours; } }

        
        public static T1Scope NotResolved()
        {
            return new T1Scope { Resolved = false, Why = "未解析（内容谓词未命中 ⇒ 不做昂贵的锚点扫描）" };
        }

        public string Describe()
        {
            return "会话=" + (Known ? ConversationId.ToString() : "取不到")
                 + " 归属=" + (Ours ? "是T1那场" : "否")
                 + (Resolved ? "" : "（未解析）")
                 + (Resolved && Known ? " 锚点=" + VanillaAnchors + "原版/" + OurAnchors + "自造" : "")
                 + "｜" + (Why ?? "");
        }
    }

    
    internal sealed class T1Texts
    {
        public string BothLine = "";      
        public string OptionText = "";    
        public string Lileas = "";        
        public string Gus = "";           
        public string Symon = "";         
        public string Symon2 = "";        
        public string AskOption = "";     
        public string AskSimon = "";      
        public string AskSimonEcon = "";  
        public int AskSimonEconGap = 1;   
    }

    internal static class T1Flow
    {
        
        public const int ActorNarration = 10;
        
        public const int ActorPlayer = 5;
        public const int ActorLileas = 44;
        public const int ActorGus = 35;
        public const int ActorSymon = 51;

        
        public const string BuiltInStage1Probe = "我已决定实施";

        
        public const string AskSequence = "Continue()";

        
        public static string[] SplitTokens(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return new string[0];
            var parts = raw.Split(new[] { '|', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            var outp = new List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                var q = parts[i] == null ? "" : parts[i].Trim();
                if (q.Length > 0) outp.Add(q);
            }
            return outp.ToArray();
        }

        
        public static bool ContainsAnyToken(string text, string rawTokens, out string token)
        {
            token = "";
            if (string.IsNullOrEmpty(text)) return false;
            var toks = SplitTokens(rawTokens);
            for (int i = 0; i < toks.Length; i++)
            {
                if (text.IndexOf(toks[i], StringComparison.OrdinalIgnoreCase) >= 0) { token = toks[i]; return true; }
            }
            return false;
        }

        















        public static T1Classify ClassifyContent(string[] items, string stage1Tokens, string stage2Token, bool stage2Enabled)
        {
            var r = ContentCore(items, stage1Tokens, stage2Token, stage2Enabled);
            r.ContentKind = r.Kind;      
            return r;
        }

        
        private static T1Classify ContentCore(string[] items, string stage1Tokens, string stage2Token, bool stage2Enabled)
        {
            var r = new T1Classify();
            if (items == null || items.Length == 0) { r.Why = "屏幕上没有任何选项文本（items 为空）"; return r; }

            
            
            
            
            
            
            for (int i = 0; i < items.Length; i++)
            {
                string it = items[i];
                if (string.IsNullOrEmpty(it)) continue;
                string tk;
                if (ContainsAnyToken(it, stage1Tokens, out tk))
                {
                    r.Kind = T1ScreenKind.Stage1; r.HitAt = i; r.Token = tk;
                    r.Why = "任一选项文本含 [T1] TargetText 的令牌";
                    return r;
                }
            }
            
            string first = FirstNonEmpty(items);
            if (!string.IsNullOrEmpty(first) && first.IndexOf(BuiltInStage1Probe, StringComparison.Ordinal) >= 0)
            {
                r.Kind = T1ScreenKind.Stage1; r.HitAt = 0; r.Token = BuiltInStage1Probe;
                r.Why = "首项含内置判据「" + BuiltInStage1Probe + "」";
                return r;
            }

            
            if (stage2Enabled && !string.IsNullOrEmpty(stage2Token))
            {
                for (int i = 0; i < items.Length; i++)
                {
                    string it = items[i];
                    if (string.IsNullOrEmpty(it)) continue;
                    if (it.IndexOf(stage2Token, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        r.Kind = T1ScreenKind.Stage2; r.HitAt = i; r.Token = stage2Token;
                        r.Why = "任一选项文本含 [T1Ask] Token（且不是阶段一那一屏）";
                        return r;
                    }
                }
            }

            r.Why = "既不含阶段一令牌 / 也不含内置判据 / 也不含阶段二 Token"
                  + (stage2Enabled ? "" : "（阶段二 cfg 关闭）")
                  + "；首项=" + Short(first);
            return r;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        










        public static T1Scope ResolveScope(bool convKnown, int convId, int vanillaAnchors, int ourAnchors,
            bool credentialed, int entriesScanned)
        {
            var s = new T1Scope { Resolved = true, ConversationId = convKnown ? convId : -1 };
            s.VanillaAnchors = vanillaAnchors;
            s.OurAnchors = ourAnchors;

            
            if (!convKnown || convId < 0)
            {
                s.Known = false; s.Ours = false;
                s.Why = "★ fail-closed：取不到会话身份（第 0 项 option 的 destinationEntry.conversationID 读不到）"
                      + " ⇒ 不插入（★ 这不是 bug：宁可不插，也不能插错地方）";
                return s;
            }

            s.Known = true;

            
            if (credentialed)
            {
                s.Ours = true;
                s.Why = "凭证：本进程已在该会话成功注入过（conv=" + convId + " 已入账）⇒ 认";
                return s;
            }

            
            if (vanillaAnchors > 0)
            {
                s.Ours = true;
                s.Why = "锚点：该会话含 " + vanillaAnchors + " 条原版 T1 施工脚本节点"
                      + "（Title 含 AddTokenStatus + Progress_Railway/Highway，且 Articy Id 高段不是 0x4F49）"
                      + " ⇒ 认（扫了 " + entriesScanned + " 条）";
                return s;
            }

            
            if (ourAnchors > 0)
            {
                s.Ours = false;
                s.Why = "★ fail-closed：该会话只找到 " + ourAnchors + " 条**我方自造**的同形节点"
                      + "（Articy Id 高段 0x4F49）⇒ 不能自证（扫了 " + entriesScanned + " 条）";
                return s;
            }

            
            s.Ours = false;
            s.Why = "★ fail-closed：该会话内既无原版 T1 锚点、也无凭证（该会话 " + entriesScanned + " 条已扫过）"
                  + " ⇒ 不插入";
            return s;
        }

        









        public static T1Classify Gate(T1Classify content, T1Scope scope)
        {
            if (content == null)
                return new T1Classify { Why = "Gate 收到 null 的内容判定（内部调用错误）⇒ 不动手" };

            
            
            
            if (content.Kind == T1ScreenKind.None)
            {
                if (scope == null) content.ScopeWhy = "（未提供场次）";
                else content.ScopeWhy = scope.Resolved ? scope.Describe() : (scope.Why ?? "未解析");
                return content;
            }

            
            if (scope != null && scope.Allows)
            {
                content.ScopeWhy = scope.Describe();
                content.Why = (content.Why ?? "") + "｜场次成立（" + (scope.Why ?? "") + "）";
                return content;
            }

            
            var denied = new T1Classify();
            denied.Kind = T1ScreenKind.None;
            denied.ContentKind = content.Kind;
            denied.HitAt = content.HitAt;
            denied.Token = content.Token;
            denied.ScopeDenied = true;
            denied.ScopeWhy = scope == null ? "（未提供场次 ⇒ fail-closed）" : scope.Describe();
            denied.Why = "★ 内容谓词命中（" + content.Kind + "，第 " + content.HitAt + " 项，令牌=[" + (content.Token ?? "") + "]）"
                       + " 但**场次否决**：" + (scope == null ? "场次未提供 ⇒ fail-closed" : (scope.Why ?? ""));
            return denied;
        }

        



        public static T1Classify Classify(string[] items, string stage1Tokens, string stage2Token,
            bool stage2Enabled, T1Scope scope)
        {
            return Gate(ClassifyContent(items, stage1Tokens, stage2Token, stage2Enabled), scope);
        }

        
        public static string JoinSymon(string a, string b)
        {
            if (string.IsNullOrEmpty(b)) return a ?? "";
            if (string.IsNullOrEmpty(a)) return b;
            return a + "\n" + b;
        }

        










        public static InjectNodeSpec[] BuildChainSpecs(T1Texts t, out string symonJoined)
        {
            if (t == null) t = new T1Texts();
            symonJoined = JoinSymon(t.Symon, t.Symon2);
            var list = new List<InjectNodeSpec>(5);

            
            var player = InjectNodeSpec.Option(t.OptionText ?? "", t.OptionText ?? "", ActorPlayer, "玩家（选项）");
            player.ConversantId = ActorSymon;      
            player.Sequence = "";
            list.Add(player);

            
            
            if (!string.IsNullOrEmpty(t.BothLine))
            {
                var narr = InjectNodeSpec.Line(t.BothLine, ActorNarration, "旁白");
                narr.Sequence = "";
                list.Add(narr);
            }

            var e1 = InjectNodeSpec.Line(t.Lileas ?? "", ActorLileas, "莉亚斯");
            e1.Sequence = "";
            list.Add(e1);

            var e2 = InjectNodeSpec.Line(t.Gus ?? "", ActorGus, "格斯");
            e2.Sequence = "";
            list.Add(e2);

            if (!string.IsNullOrEmpty(symonJoined))
            {
                var e3 = InjectNodeSpec.Line(symonJoined, ActorSymon, "西蒙");
                e3.Sequence = "";
                list.Add(e3);
            }
            
            
            if (list.Count > 0) list[list.Count - 1].Script = "AddTokenStatus(\"Sordland_City_Holsord\", \"Progress_Railway\");";
            return list.ToArray();
        }

        




        public static InjectNodeSpec[] BuildAskSpecs(T1Texts t, bool econEducated)
        {
            if (t == null) t = new T1Texts();
            string baseText = t.AskSimon ?? "";
            int gap = t.AskSimonEconGap;
            if (gap < 0) gap = 0; if (gap > 3) gap = 3;
            string text = (econEducated && !string.IsNullOrEmpty(t.AskSimonEcon))
                ? (t.AskSimonEcon + "\n" + new string('\n', gap) + baseText)
                : baseText;

            
            var player = InjectNodeSpec.Option(t.AskOption ?? "", t.AskOption ?? "", ActorPlayer, "玩家（提问）");
            player.ConversantId = ActorSymon;
            player.Sequence = "";

            
            var s = InjectNodeSpec.Line(text, ActorSymon, "西蒙（回答）");
            s.Sequence = AskSequence;

            return new[] { player, s };
        }

        
        public static InjectNodeSpec BuildAskSpec(T1Texts t, bool econEducated)
        {
            var arr = BuildAskSpecs(t, econEducated);
            return arr[arr.Length - 1];
        }

        
        public static string DescribeAskCompose(T1Texts t, bool econEducated)
        {
            if (t == null) return "（无 cfg 快照）";
            int gap = t.AskSimonEconGap;
            if (gap < 0) gap = 0; if (gap > 3) gap = 3;
            return (econEducated && !string.IsNullOrEmpty(t.AskSimonEcon))
                ? "前置「" + Short(t.AskSimonEcon) + "」＋ " + gap + " 个空行 ＋ 原句"
                : "只用原句";
        }

        
        public const string EconEducatedVar = "BaseGame.Prologue_Studyplace_Lachaven_Economics";

        
        private static string FirstNonEmpty(string[] a)
        {
            if (a == null) return "";
            for (int i = 0; i < a.Length; i++) if (!string.IsNullOrEmpty(a[i])) return a[i];
            return "";
        }

        
        public static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "(空)";
            s = s.Replace('\n', ' ').Replace('\r', ' ').Trim();
            return s.Length <= 48 ? s : s.Substring(0, 48) + "…";
        }
    }
}
