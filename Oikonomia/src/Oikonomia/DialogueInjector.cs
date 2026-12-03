




























using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Oikonomia
{
    
    
    
    



    internal sealed class InjectNodeSpec
    {
        
        public string Text = "";

        







        public string MenuText;

        
        public int ActorId = 5;

        
        public int ConversantId = 5;

        
        public string Sequence = "";
        


        public string Script = "";

        
        public bool IsPlayerOption;

        
        public string Label = "";

        public InjectNodeSpec() { }

        public InjectNodeSpec(string text, int actorId)
        {
            Text = text; ActorId = actorId;
        }

        
        public static InjectNodeSpec Line(string text, int actorId, string label)
        {
            var s = new InjectNodeSpec(text, actorId);
            s.Label = label;
            s.Sequence = "";
            return s;
        }

        
        public static InjectNodeSpec Option(string text, string menuText, int actorId, string label)
        {
            var s = new InjectNodeSpec(text, actorId);
            s.MenuText = menuText;
            s.IsPlayerOption = true;
            s.Label = label;
            s.Sequence = "";
            return s;
        }
    }

    
    
    
    internal enum InjectRejoinKind
    {
        
        None = 0,
        
        FixedId = 1,
        
        TextAnchorNode = 2,
        
        TextAnchorNext = 3,
        
        InheritTemplateNext = 4,
    }

    
    internal sealed class InjectRejoin
    {
        public InjectRejoinKind Kind = InjectRejoinKind.InheritTemplateNext;
        public int ConvId = -1;
        public int EntryId = -1;
        public string AnchorText;
        public int MaxHops = 8;

        public static InjectRejoin None()
        {
            return new InjectRejoin { Kind = InjectRejoinKind.None };
        }

        public static InjectRejoin Fixed(int convId, int entryId)
        {
            return new InjectRejoin { Kind = InjectRejoinKind.FixedId, ConvId = convId, EntryId = entryId };
        }

        public static InjectRejoin TextAnchorNode(string anchor, int maxHops)
        {
            return new InjectRejoin { Kind = InjectRejoinKind.TextAnchorNode, AnchorText = anchor, MaxHops = maxHops <= 0 ? 8 : maxHops };
        }

        public static InjectRejoin TextAnchorNext(string anchor, int maxHops)
        {
            return new InjectRejoin { Kind = InjectRejoinKind.TextAnchorNext, AnchorText = anchor, MaxHops = maxHops <= 0 ? 8 : maxHops };
        }

        public static InjectRejoin InheritTemplateNext()
        {
            return new InjectRejoin { Kind = InjectRejoinKind.InheritTemplateNext };
        }

        public string Describe()
        {
            switch (Kind)
            {
                case InjectRejoinKind.None: return "None（链尾清空出边）";
                case InjectRejoinKind.FixedId: return "FixedId(" + ConvId + "," + EntryId + ")";
                case InjectRejoinKind.TextAnchorNode: return "TextAnchorNode(\"" + AnchorText + "\")";
                case InjectRejoinKind.TextAnchorNext: return "TextAnchorNext(\"" + AnchorText + "\")·最多 " + MaxHops + " 跳";
                default: return "InheritTemplateNext（沿用模板原下一跳）";
            }
        }

        
        public string Signature()
        {
            return Kind + "|" + ConvId + "|" + EntryId + "|" + (AnchorText ?? "") + "|" + MaxHops;
        }
    }

    
    
    
    
    internal sealed class InjectDbCandidate
    {
        public object Db;
        public string Label = "?";
        public bool HasConv;
        public bool SameAsPrevious;   
    }

    
    internal sealed class InjectOutcome
    {
        public bool Ok;
        public bool Reused;            
        public string Tag = "";
        public object Entry;           
        public object PrimaryDb;
        public string PrimaryLabel = "none";

        public int DbCandidates;       
        public int DbDistinct;         
        public int DbWithConv;         
        public int DbWritten;          

        public int NodesBuilt;         
        public int NodesInPrimary;     
        public int NodesExpected;      
        public int NodesFailed;
        public int LinksWired;
        public int LinksFailed;
        public int AssertOk;
        public int AssertFail;

        public bool TemplateUntouched = true;
        public string Summary = "";
        public readonly List<object> Entries = new List<object>();

        
        public bool Pass()
        {
            return Ok && AssertFail == 0 && NodesFailed == 0 && LinksFailed == 0
                   && TemplateUntouched && DbWritten > 0 && Entry != null
                   && NodesExpected > 0 && NodesBuilt == NodesExpected;
        }

        public string Verdict()
        {
            return Pass() ? "PASS" : "FAIL";
        }
    }

    
    
    
    



    internal static class DialogueInjector
    {
        
        internal static Action<string> LogInfo = delegate { };
        internal static Action<string> LogWarn = delegate { };
        internal static Action<string> LogError = delegate { };

        









        internal static bool WriteCurrentCompat = false;

        
        internal const string P = "[OI][inj]";

        
        internal const string FieldEn = "en";                 
        internal const string FieldMenuEn = "Menu Text en";   
        internal const string FieldArticyId = "Articy Id";
        internal const string FieldInputId = "InputId";
        internal const string FieldOutputId = "OutputId";

        
        private const long ArticyHighBits = 0x4F49000000000000L;

        private static long _articySeq;   

        
        
        private sealed class CacheSlot
        {
            public string Key;
            public object Db;
            public object[] Entries;
        }

        private static CacheSlot _cache;

        private static void Info(string msg) { try { LogInfo(msg); } catch { } }
        private static void Warn(string msg) { try { LogWarn(msg); } catch { } }
        private static void Fail(string msg) { try { LogError(msg); } catch { } }

        
        
        
        













        internal static InjectOutcome Inject(
            int convId,
            int templateEntryId,
            object templateEntryFallback,
            InjectNodeSpec[] specs,
            InjectRejoin rejoin,
            string tag)
        {
            var oc = new InjectOutcome { Tag = tag ?? "?", Ok = false };
            try
            {
                if (specs == null || specs.Length == 0)
                {
                    Fail(P + "[" + tag + "] 规格为空 ⇒ 什么都不做");
                    oc.Summary = "规格为空";
                    return oc;
                }
                if (rejoin == null) rejoin = InjectRejoin.InheritTemplateNext();

                Info(P + "[begin] tag=" + tag + " conv=" + convId + " 模板条目=(conv=" + convId + ", id=" + templateEntryId + ")"
                     + " 计划节点=" + specs.Length + " 接回=" + rejoin.Describe());

                
                var cands = DatabaseCandidates(convId);
                oc.DbCandidates = cands.Count;
                for (int i = 0; i < cands.Count; i++)
                {
                    Info(P + "[db] 候选 " + (i + 1) + "/" + cands.Count + " ⇒ " + cands[i].Label
                         + " ｜ " + (cands[i].HasConv ? "含会话 ✓" : "不含会话 ✗")
                         + (cands[i].SameAsPrevious ? "（与前面同一对象 ⇒ 去重）" : ""));
                }
                oc.DbDistinct = 0;
                for (int i = 0; i < cands.Count; i++) if (!cands[i].SameAsPrevious) oc.DbDistinct++;

                
                var targets = new List<InjectDbCandidate>();
                for (int i = 0; i < cands.Count; i++)
                {
                    if (cands[i].SameAsPrevious) continue;
                    if (!cands[i].HasConv) continue;
                    targets.Add(cands[i]);
                }
                oc.DbWithConv = targets.Count;
                Info(P + "[db] 汇总：候选入口 " + oc.DbCandidates + " 个 ⇒ 去重后 " + oc.DbDistinct + " 套 ⇒ 含 conv=" + convId
                     + " 的 " + targets.Count + " 套 ⇒ 逐套写入（★ 指南 §2「四套全写」的运行时等价：分辨不出游戏读哪一套就都写）");
                if (targets.Count == 0)
                {
                    
                    Fail(P + "[" + tag + "] ✘✘ 没有任何一套库含 conv=" + convId
                         + " ⇒ 本次注入全部跳过。真机表现 = 选项出现、点击后我们的台词一句都不播（核查报告 🔴-2）。"
                         + " 排障：看上面 [db] 候选行里哪一套是「含会话 ✓」。");
                    oc.Summary = "无库含该会话";
                    return oc;
                }
                oc.PrimaryDb = targets[0].Db;
                oc.PrimaryLabel = targets[0].Label;

                
                string cacheKey = BuildCacheKey(tag, convId, templateEntryId, specs, rejoin);
                if (TryReuse(cacheKey, targets[0].Db, convId, specs.Length, oc)) return oc;

                
                int[] prescribedIds = null;   
                for (int ti = 0; ti < targets.Count; ti++)
                {
                    bool isPrimary = ti == 0;
                    var built = InjectIntoOne(targets[ti], convId, templateEntryId,
                        isPrimary ? templateEntryFallback : null, specs, rejoin, tag,
                        prescribedIds, oc);
                    if (built == null || built.Length == 0) continue;

                    oc.DbWritten++;
                    oc.NodesBuilt += built.Length;
                    oc.NodesExpected += specs.Length;
                    if (isPrimary)
                    {
                        oc.NodesInPrimary = built.Length;
                        for (int k = 0; k < built.Length; k++) oc.Entries.Add(built[k]);
                        oc.Entry = built[0];
                        
                        prescribedIds = new int[built.Length];
                        for (int k = 0; k < built.Length; k++)
                            prescribedIds[k] = ToInt(Read(built[k], "id"), -1);
                        if (targets.Count > 1)
                            Info(P + "[id] 主库节点 id 序列=[" + Join(prescribedIds) + "] ⇒ 后续库按同一组 id 对齐（跨库链接才指得动）");
                    }
                }

                
                oc.Ok = oc.DbWritten > 0 && oc.Entry != null && oc.NodesFailed == 0;
                ProbeMetadataLayer();   

                oc.Summary = "库 " + oc.DbWritten + "/" + oc.DbWithConv + " 套 · 节点 " + oc.NodesBuilt + "/" + oc.NodesExpected
                             + " · 链接 " + oc.LinksWired + " · 断言 ✓" + oc.AssertOk + " / ✘" + oc.AssertFail
                             + " · 模板" + (oc.TemplateUntouched ? "未污染 ✓" : "被污染 ✘");
                string line = P + "[end] tag=" + tag + " ⇒ " + oc.Summary + " · 总判定 " + oc.Verdict();

                if (oc.Pass())
                {
                    Info(line);
                    
                    _cache = new CacheSlot { Key = cacheKey, Db = oc.PrimaryDb, Entries = oc.Entries.ToArray() };
                }
                else
                {
                    Fail(line + " ｜ ★ 判定 FAIL 时**不要**相信「已注入」 —— 逐条看上面的 ✘ 行");
                }
                return oc;
            }
            catch (Exception e)
            {
                Fail(P + "[" + tag + "] 注入异常（已吞，游戏侧不受影响）：" + e.GetType().Name + " — " + e.Message);
                oc.Summary = "异常 " + e.GetType().Name;
                return oc;
            }
        }

        
        private static object[] InjectIntoOne(
            InjectDbCandidate target, int convId, int templateEntryId,
            object templateEntryFallback, InjectNodeSpec[] specs, InjectRejoin rejoin,
            string tag, int[] prescribedIds, InjectOutcome oc)
        {
            string where = "[" + tag + "][" + (target.Label ?? "?") + "]";
            try
            {
                object db = target.Db;
                object conv = GetConversation(db, convId);
                if (conv == null)
                {
                    Fail(P + where + " ✘ 会话取不到（GetConversation(" + convId + ") = null）");
                    return null;
                }

                
                object template = LookupEntry(db, convId, templateEntryId);
                string tplHow = "库内查表 ✓";
                if (template == null)
                {
                    template = templateEntryFallback;
                    tplHow = "库内查不到 ⇒ 用调用点给的模板对象";
                }
                if (template == null)
                {
                    Fail(P + where + " ✘ 模板条目取不到（库内查表与调用点兜底都失败）⇒ 无法建节点");
                    return null;
                }

                string tplEn = EntryField(template, FieldEn);
                string tplArticy = EntryField(template, FieldArticyId);
                int tplId = ToInt(Read(template, "id"), -1);
                bool tplGroup = ToBool(Read(template, "isGroup", "IsGroup"));
                int tplFields = Count(Read(template, "fields"));
                Info(P + where + " 模板：id=" + tplId + "（" + tplHow + "）actor=" + ToInt(Read(template, "ActorID"), -1)
                     + " isGroup=" + (tplGroup ? 1 : 0) + " en=" + DescribeText(tplEn)
                     + " articy=" + (string.IsNullOrEmpty(tplArticy) ? "-" : tplArticy)
                     + " fields=" + tplFields + " 条 ｜ 原出边=" + Count(Read(template, "outgoingLinks")) + " 条");
                if (tplGroup)
                {
                    
                    Warn(P + where + " ⚠ 模板条目 isGroup=1（指南 §4.3 的雷）⇒ 已强写新节点 isGroup=0；"
                        + "若断言报「模板 en 为空」请换模板");
                }

                
                object[] built = new object[specs.Length];
                for (int k = 0; k < specs.Length; k++)
                {
                    int wantId = prescribedIds != null && k < prescribedIds.Length ? prescribedIds[k] : -1;
                    object node = BuildNode(db, conv, template, specs[k], convId, wantId, where + "#" + k, tag);
                    if (node == null)
                    {
                        oc.NodesFailed++;
                        Fail(P + where + " ✘ 第 " + k + " 条（" + SafeLabel(specs[k]) + "）没建出来 ⇒ 本库注入中止"
                             + "（已建出的节点没有入边 ⇒ 不影响原流程）");
                        return null;
                    }
                    built[k] = node;
                }

                
                int rjConv, rjId;
                ResolveRejoin(db, convId, template, rejoin, where, out rjConv, out rjId);

                for (int k = 0; k < built.Length; k++)
                {
                    bool last = k == built.Length - 1;
                    if (!last)
                    {
                        int dConv = ToInt(Read(built[k + 1], "conversationID"), convId);
                        int dId = ToInt(Read(built[k + 1], "id"), -1);
                        if (WireOutgoing(built[k], template, dConv, dId, where + "#" + k + "→#" + (k + 1), oc))
                            oc.LinksWired++;
                        else oc.LinksFailed++;
                    }
                    else
                    {
                        if (rejoin.Kind == InjectRejoinKind.None)
                        {
                            if (ClearOutgoing(built[k], where + "#" + k)) oc.LinksWired++;
                            else oc.LinksFailed++;
                        }
                        else if (rjId >= 0)
                        {
                            if (WireOutgoing(built[k], template, rjConv, rjId, where + "#" + k + "→接回点", oc))
                                oc.LinksWired++;
                            else oc.LinksFailed++;
                        }
                        else
                        {
                            
                            Warn(P + where + " ⚠ 接回点未解析出来 ⇒ 链尾沿用模板原下一跳（★ 可能重复播放原版结尾）");
                            object links = CloneLinks(built[k], template);
                            if (links != null && Write(built[k], links, "outgoingLinks")) oc.LinksWired++;
                            else oc.LinksFailed++;
                        }
                    }
                }

                
                for (int k = 0; k < built.Length; k++)
                    AssertNode(built[k], template, tplArticy, convId, specs[k], where + "#" + k, oc);
                AssertChain(built, convId, where, oc);
                AssertTemplateUntouched(template, tplEn, tplFields, tplArticy, where, oc);

                return built;
            }
            catch (Exception e)
            {
                Fail(P + where + " ✘ 单库注入异常（已吞）：" + e.GetType().Name + " — " + e.Message);
                return null;
            }
        }

        
        
        
        
        private static object BuildNode(
            object db, object conv, object template, InjectNodeSpec spec,
            int convId, int wantId, string where, string tag)
        {
            object node = null;
            string how = "none";

            
            
            if (wantId < 0)
            {
                node = AddViaFactory(conv, template, spec, ref how);
            }
            
            if (node == null && wantId >= 0)
            {
                node = AddWithPrescribedId(conv, template, spec, wantId, ref how);
                if (node == null)
                {
                    Warn(P + where + " 指定的 id=" + wantId + " 建不出来 ⇒ 退回工厂分配（★ 跨库 id 可能对不齐）");
                    node = AddViaFactory(conv, template, spec, ref how);
                }
            }
            if (node == null)
            {
                Fail(P + where + " ✘ 节点登记失败：AddNewDialogueEntry / 拷贝构造 + AddDialogueEntry 两条都没成");
                return null;
            }

            
            if (!EnsureOwnFields(node, template, where)) return null;

            Info(P + where + " 登记方式=" + how + " ｜ id=" + ToInt(Read(node, "id"), -1));

            
            NormalizeNode(node, convId, spec, where);

            
            AssignIdentity(conv, node, template, convId, where);

            
            WriteNodeText(node, spec, where);

            return node;
        }

        
        private static object AddViaFactory(object conv, object template, InjectNodeSpec spec, ref string how)
        {
            try
            {
                MethodInfo chosen = null; int argc = 0;
                foreach (var m in conv.GetType().GetMethods(AnyI))
                {
                    if (m.Name != "AddNewDialogueEntry") continue;
                    int n = m.GetParameters().Length;
                    if (n == 4 || n == 5) { chosen = m; argc = n; break; }
                }
                if (chosen == null) { how = "（无 AddNewDialogueEntry(4/5 参)）"; return null; }

                object[] args = argc == 4
                    ? new object[] { template, spec.Text, spec.ActorId, spec.IsPlayerOption }
                    : new object[] { template, spec.Text, spec.ActorId, spec.ConversantId, spec.IsPlayerOption };

                object r = chosen.Invoke(conv, args);
                how = "Conversation.AddNewDialogueEntry(" + argc + " 参) ✓（游戏分配 id）";
                return r;
            }
            catch (Exception e)
            {
                how = "AddNewDialogueEntry 抛 " + e.GetType().Name;
                Fail(P + " ✘ AddNewDialogueEntry 异常：" + e.GetType().Name + " — " + e.Message);
                return null;
            }
        }

        
        private static object AddWithPrescribedId(object conv, object template, InjectNodeSpec spec, int wantId, ref string how)
        {
            object node = CloneEntry(template);
            if (node == null) { how = "（拷贝构造不可用）"; return null; }
            if (!Write(node, wantId, "id")) { how = "（id 写不进）"; return null; }
            object cid = Read(template, "conversationID");
            if (cid != null) Write(node, cid, "conversationID");

            try
            {
                MethodInfo add = null;
                foreach (var m in conv.GetType().GetMethods(AnyI))
                {
                    if (m.Name == "AddDialogueEntry" && m.GetParameters().Length == 1) { add = m; break; }
                }
                if (add == null) { how = "（无 AddDialogueEntry）"; return null; }
                add.Invoke(conv, new object[] { node });
                how = "拷贝构造 + AddDialogueEntry（指定 id=" + wantId + "）✓";
                return node;
            }
            catch (Exception e)
            {
                how = "AddDialogueEntry 抛 " + e.GetType().Name;
                return null;
            }
        }

        
        private static object CloneEntry(object template)
        {
            if (template == null) return null;
            try
            {
                var t = template.GetType();
                var ctor = t.GetConstructor(new[] { t });
                if (ctor != null) return ctor.Invoke(new object[] { template });
                return Activator.CreateInstance(t);
            }
            catch { return null; }
        }

        







        private static bool EnsureOwnFields(object node, object template, string where)
        {
            try
            {
                object nf = Read(node, "fields");
                if (nf == null) return true;                       
                object tf = template == null ? null : Read(template, "fields");
                if (tf == null || !SameNative(nf, tf)) return true; 

                object nl = NewListLike(nf);
                if (nl == null)
                {
                    Fail(P + where + " ✘ fields 与模板共享且新建不出列表 ⇒ 写字段会污染原条目（指南 §5）");
                    return false;
                }
                int n = Count(nf);
                for (int i = 0; i < n; i++)
                {
                    object f = ListAt(nf, i);
                    object fc = f == null ? null : CloneFieldValue(f);
                    if (fc != null) ListAdd(nl, fc);
                }
                if (!Write(node, nl, "fields"))
                {
                    Fail(P + where + " ✘ fields 与模板共享且换不掉 ⇒ 写字段会污染原条目（指南 §5）");
                    return false;
                }
                object rb = Read(node, "fields");
                if (SameNative(rb, tf))
                {
                    Fail(P + where + " ✘ fields 换过之后仍与模板同一对象 ⇒ 放弃写入，免得污染原条目");
                    return false;
                }
                Info(P + where + " fields 与模板**共享** ⇒ 已换成独立深拷贝（" + Count(rb) + " 条）✓ 原条目不会被动到");
                return true;
            }
            catch (Exception e)
            {
                Warn(P + where + " fields 自持检查异常（已吞）：" + e.GetType().Name);
                return true;
            }
        }

        



        private static void NormalizeNode(object node, int convId, InjectNodeSpec spec, string where)
        {
            
            if (!WriteSmart(node, 0, "isGroup", "IsGroup"))
                Fail(P + where + " ✘ 规则 3 写不进 isGroup=0（指南 §4.3 ⇒ 若模板是 group，台词会消失、子节点连播）");
            
            WriteSmart(node, 0, "isRoot", "IsRoot");

            
            if (!Write(node, convId, "conversationID"))
                Fail(P + where + " ✘ 规则 4 写不进 conversationID=" + convId);

            
            Write(node, spec.ActorId, "ActorID");
            Write(node, spec.ConversantId, "ConversantID");

            
            string cond = Str(Read(node, "conditionsString"));
            if (!string.IsNullOrEmpty(cond))
            {
                Write(node, "", "conditionsString");
                string rb = Str(Read(node, "conditionsString"));
                if (!string.IsNullOrEmpty(rb))
                    Fail(P + where + " ✘ 继承来的 conditionsString 清不掉（读到=\"" + Short(rb) + "\"）⇒ 这条可能被条件判掉、直接不播");
                else
                    Info(P + where + " 已清空继承条件（原=\"" + Short(cond) + "\"）✓");
            }

            
            string seq = spec.Sequence ?? "";
            Write(node, seq, "Sequence");
            Write(node, seq, "currentSequence");   

            
            
            
            string scr = spec.Script ?? "";
            string whyScr;
            bool okScr = SetEntryField(node, "Title", scr, out whyScr);
            string backScr = EntryField(node, "Title");
            if (string.IsNullOrEmpty(scr))
            {
                if (!string.IsNullOrEmpty(backScr))
                    Warn(P + where + " ⚠ Title 清空失败（回读=\"" + Short(backScr) + "\"）⇒ 可能继承模板脚本而重复执行");
            }
            else
            {
                Info(P + where + " 脚本位 Title：写入=" + okScr + " 回读=\"" + Short(backScr) + "\""
                    + (backScr == scr ? " ✓" : " ✘（★ P1 探针：回读为空/不符 ⇒ Title 可能是原生成员而非 fields）")
                    + (string.IsNullOrEmpty(whyScr) ? "" : "｜" + whyScr));
            }

            
            string usr = Str(Read(node, "userScript"));
            if (!string.IsNullOrEmpty(usr))
                Warn(P + where + " ⚠ 新节点继承了模板的 userScript=\"" + Short(usr) + "\"（本层未清）⇒ 真机若见重复效果请查这里");
        }

        



        private static void AssignIdentity(object conv, object node, object template, int convId, string where)
        {
            
            int id = ToInt(Read(node, "id"), -1);
            var ids = AllIds(conv);
            ids.Remove(id);                                   
            if (id < 0 || ids.Contains(id))
            {
                int newId = MaxId(conv) + 1;
                Warn(P + where + " ⚠ id=" + id + " 不合法或与已有条目撞车 ⇒ 改写为 " + newId
                     + "（★ 若该库有按 id 的查表，改写后可能取不到 —— 见断言）");
                if (Write(node, newId, "id")) id = newId;
            }

            string tplArticy = EntryField(template, FieldArticyId);
            var used = AllFieldValues(conv, FieldArticyId);

            
            string articy = NewUniqueHex(used);
            if (!SetEntryField(node, FieldArticyId, articy, out string whyA))
                Fail(P + where + " ✘ 规则 5 写不进 Articy Id：" + whyA);
            else used.Add(articy);

            
            string inId = NewUniqueHex(used); used.Add(inId);
            if (!SetEntryField(node, FieldInputId, inId, out string whyIn))
                Warn(P + where + " 写 InputId 未成功（" + whyIn + "）⇒ 若字段不存在属正常，不阻断");
            string outId = NewUniqueHex(used); used.Add(outId);
            if (!SetEntryField(node, FieldOutputId, outId, out string whyOut))
                Warn(P + where + " 写 OutputId 未成功（" + whyOut + "）⇒ 若字段不存在属正常，不阻断");

            Info(P + where + " 身份：id=" + id + " articy=" + articy
                 + "（模板=" + (string.IsNullOrEmpty(tplArticy) ? "空" : tplArticy) + "）input=" + inId + " output=" + outId);
        }

        
        private static void WriteNodeText(object node, InjectNodeSpec spec, string where)
        {
            string text = spec.Text ?? "";

            
            bool okEn = SetEntryField(node, FieldEn, text, out string whyEn);
            if (!okEn)
            {
                Fail(P + where + " ✘✘ 规则 1 失败：fields[\"" + FieldEn + "\"] 写不进（" + whyEn + "）"
                     + " ⇒ 指南 §4.1：这句完全不显示、且会被当空节点跳过、后面的顺序也乱。");
            }

            
            bool isOption = spec.MenuText != null || spec.IsPlayerOption;
            string menuCompat = spec.MenuText ?? text;
            if (isOption)
            {
                bool okMenu = SetEntryField(node, FieldMenuEn, menuCompat, out string whyMenu);
                if (!okMenu)
                    Fail(P + where + " ✘✘ 规则 2 失败：fields[\"" + FieldMenuEn + "\"] 写不进（" + whyMenu + "）"
                         + " ⇒ 指南 §4.2：引擎不把它当选项，而是当普通台词按顺序播下去。");
            }

            
            
            
            
            if (WriteCurrentCompat)
            {
                Write(node, text, "currentDialogueText");
                Write(node, text, "currentLocalizedDialogueText");
                Write(node, menuCompat, "currentMenuText");
                Write(node, menuCompat, "currentLocalizedMenuText");
            }

            Info(P + where + " 文本：en=" + DescribeText(text)
                 + " ｜ menu=" + (isOption ? DescribeText(menuCompat) : "—（台词节点，按指南 §4.2 的逆命题**不写**）")
                 + " ｜ current* 四写=" + (WriteCurrentCompat ? "已执行（兼容开关=true）" : "**未执行**（默认关，判据只看 fields 回读）"));
        }

        
        
        
        








        private static bool WireOutgoing(object owner, object template, int dConv, int dId, string where, InjectOutcome oc)
        {
            try
            {
                if (dId < 0 || dConv < 0)
                {
                    Fail(P + "[" + where + "] ✘ 目标不合法（conv=" + dConv + ", id=" + dId + "）⇒ 链接未接");
                    return false;
                }
                object links = CloneLinks(owner, template);
                if (links == null)
                {
                    Fail(P + "[" + where + "] ✘ 造不出出边列表（CopyLinks 与新建都失败）⇒ 这条节点之后剧情会断");
                    return false;
                }
                
                int n = Count(links);
                for (int i = n - 1; i >= 1; i--) ListRemoveAt(links, i);
                if (Count(links) == 0 && !ListAdd(links, NewLinkLike(links)))
                {
                    Fail(P + "[" + where + "] ✘ 出边列表为空且补不出链接对象 ⇒ 链接未接");
                    return false;
                }
                object link = ListAt(links, 0);
                if (link == null)
                {
                    Fail(P + "[" + where + "] ✘ 出边列表第 0 条取不到 ⇒ 链接未接");
                    return false;
                }

                int oConv = ToInt(Read(owner, "conversationID"), -1);
                int oId = ToInt(Read(owner, "id"), -1);
                
                Write(link, oConv, "originConversationID");
                Write(link, oId, "originDialogueID");
                Write(link, dConv, "destinationConversationID");
                Write(link, dId, "destinationDialogueID");

                bool okSet = Write(owner, links, "outgoingLinks");

                
                object rbLinks = Read(owner, "outgoingLinks");
                object rbLink = rbLinks == null ? null : ListAt(rbLinks, 0);
                int rOC = rbLink == null ? int.MinValue : ToInt(Read(rbLink, "originConversationID"), int.MinValue);
                int rOI = rbLink == null ? int.MinValue : ToInt(Read(rbLink, "originDialogueID"), int.MinValue);
                int rDC = rbLink == null ? int.MinValue : ToInt(Read(rbLink, "destinationConversationID"), int.MinValue);
                int rDI = rbLink == null ? int.MinValue : ToInt(Read(rbLink, "destinationDialogueID"), int.MinValue);
                int rbCount = Count(rbLinks);

                bool pass = okSet && rbCount == 1 && rOC == oConv && rOI == oId && rDC == dConv && rDI == dId;
                string detail = "origin=(" + rOC + "," + rOI + ") dest=(" + rDC + "," + rDI + ") 出边数=" + rbCount;
                if (pass)
                {
                    oc.AssertOk++;
                    Info(P + "[" + where + "] 链接 ✓ 期望 origin=(" + oConv + "," + oId + ") dest=(" + dConv + "," + dId + ") ⇒ " + detail);
                    return true;
                }
                oc.AssertFail++;
                Fail(P + "[" + where + "] ✘ 链接回读不符：期望 origin=(" + oConv + "," + oId + ") dest=(" + dConv + ","
                     + dId + ") ⇒ " + detail + "（指南 §4.4：origin/destination 的会话号都必须是目标会话 id）");
                return false;
            }
            catch (Exception e)
            {
                Fail(P + "[" + where + "] ✘ 接链接异常：" + e.GetType().Name + " — " + e.Message);
                return false;
            }
        }

        
        private static bool ClearOutgoing(object owner, string where)
        {
            try
            {
                object links = Read(owner, "outgoingLinks");
                if (links == null) return true;
                int n = Count(links);
                for (int i = n - 1; i >= 0; i--) ListRemoveAt(links, i);
                int rb = Count(Read(owner, "outgoingLinks"));
                if (rb == 0) { Info(P + "[" + where + "] 出边已清空（接回=None）✓"); return true; }
                Fail(P + "[" + where + "] ✘ 出边清不空（还剩 " + rb + " 条）");
                return false;
            }
            catch (Exception e)
            {
                Fail(P + "[" + where + "] ✘ 清出边异常：" + e.GetType().Name);
                return false;
            }
        }

        



        private static object CloneLinks(object owner, object template)
        {
            try
            {
                object tplLinks = template == null ? null : Read(template, "outgoingLinks");
                var copyM = FindMethodLikely(owner, "CopyLinks", 1);
                if (copyM != null && tplLinks != null)
                {
                    try
                    {
                        object r = copyM.Invoke(owner, new object[] { tplLinks });
                        if (r != null) return r;
                    }
                    catch { }
                }
                
                if (tplLinks != null)
                {
                    object nl = NewListLike(tplLinks);
                    if (nl != null)
                    {
                        object sample = ListAt(tplLinks, 0);
                        object fresh = sample != null ? CloneLink(sample) : NewLinkLike(tplLinks);
                        if (fresh != null) ListAdd(nl, fresh);
                        return nl;
                    }
                }
                return null;
            }
            catch { return null; }
        }

        
        private static object CloneLink(object sample)
        {
            try
            {
                var t = sample.GetType();
                var ctor = t.GetConstructor(new[] { t });
                if (ctor != null) return ctor.Invoke(new object[] { sample });
                object clone = Activator.CreateInstance(t);
                if (clone == null) return null;
                CopyMember(sample, clone, "originConversationID");
                CopyMember(sample, clone, "originDialogueID");
                CopyMember(sample, clone, "destinationConversationID");
                CopyMember(sample, clone, "destinationDialogueID");
                CopyMember(sample, clone, "isConnector");
                CopyMember(sample, clone, "priority");
                return clone;
            }
            catch { return null; }
        }

        private static void CopyMember(object from, object to, string name)
        {
            try { object v = Read(from, name); if (v != null) Write(to, v, name); } catch { }
        }

        private static object NewLinkLike(object list)
        {
            try
            {
                Type elem = ElementType(list);
                if (elem == null) return null;
                var ctor = elem.GetConstructor(Type.EmptyTypes);
                return ctor != null ? ctor.Invoke(null) : Activator.CreateInstance(elem);
            }
            catch { return null; }
        }

        
        
        
        
        private static void ResolveRejoin(
            object db, int convId, object template, InjectRejoin rejoin,
            string where, out int conv, out int id)
        {
            conv = convId; id = -1;
            try
            {
                if (rejoin == null) return;
                switch (rejoin.Kind)
                {
                    case InjectRejoinKind.None:
                        return;

                    case InjectRejoinKind.FixedId:
                        conv = rejoin.ConvId; id = rejoin.EntryId;
                        Info(P + where + " 接回点 = FixedId(" + conv + "," + id + ")");
                        return;

                    case InjectRejoinKind.InheritTemplateNext:
                        {
                            object links = template == null ? null : Read(template, "outgoingLinks");
                            object l0 = links == null ? null : ListAt(links, 0);
                            if (l0 != null)
                            {
                                conv = ToInt(Read(l0, "destinationConversationID"), convId);
                                id = ToInt(Read(l0, "destinationDialogueID"), -1);
                            }
                            Info(P + where + " 接回点 = 模板原下一跳(" + conv + "," + id + ")");
                            return;
                        }

                    case InjectRejoinKind.TextAnchorNode:
                    case InjectRejoinKind.TextAnchorNext:
                        {
                            
                            object links = template == null ? null : Read(template, "outgoingLinks");
                            object l0 = links == null ? null : ListAt(links, 0);
                            if (l0 == null)
                            {
                                Fail(P + where + " ✘ 文本锚点接回失败：模板没有出边 ⇒ 无起点可走");
                                return;
                            }
                            int startConv = ToInt(Read(l0, "destinationConversationID"), convId);
                            int startId = ToInt(Read(l0, "destinationDialogueID"), -1);
                            object cur = LookupEntry(db, startConv, startId);
                            if (cur == null)
                            {
                                Fail(P + where + " ✘ 文本锚点接回失败：起点(" + startConv + "," + startId + ") 查不到");
                                return;
                            }
                            object anchor = null;
                            var trail = new StringBuilder();
                            for (int h = 0; h < rejoin.MaxHops && cur != null; h++)
                            {
                                string tx = NodeText(cur);
                                trail.Append("[").Append(h).Append("]id=").Append(ToInt(Read(cur, "id"), -1))
                                     .Append(" actor=").Append(ToInt(Read(cur, "ActorID"), -1))
                                     .Append(" \"").Append(Short(tx)).Append("\" ｜ ");
                                if (!string.IsNullOrEmpty(tx) && tx.IndexOf(rejoin.AnchorText ?? "", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    anchor = cur;
                                    break;
                                }
                                object lk = Read(cur, "outgoingLinks");
                                object n0 = lk == null ? null : ListAt(lk, 0);
                                if (n0 == null) break;
                                cur = LookupEntry(db,
                                    ToInt(Read(n0, "destinationConversationID"), startConv),
                                    ToInt(Read(n0, "destinationDialogueID"), -1));
                            }
                            Info(P + where + " 接回点走查：" + trail.ToString());
                            if (anchor == null)
                            {
                                Fail(P + where + " ✘ 未在 " + rejoin.MaxHops + " 跳内找到锚点「" + rejoin.AnchorText
                                     + "」⇒ 链尾将沿用模板原下一跳（★ 可能重复播放原版结尾）");
                                return;
                            }

                            if (rejoin.Kind == InjectRejoinKind.TextAnchorNode)
                            {
                                conv = ToInt(Read(anchor, "conversationID"), convId);
                                id = ToInt(Read(anchor, "id"), -1);
                                Info(P + where + " 接回点 = 锚点节点(" + conv + "," + id + ") \"" + Short(NodeText(anchor)) + "\"");
                            }
                            else
                            {
                                object lk = Read(anchor, "outgoingLinks");
                                object n0 = lk == null ? null : ListAt(lk, 0);
                                if (n0 == null)
                                {
                                    Fail(P + where + " ✘ 锚点节点没有下一跳 ⇒ 无法接到锚点之后（改用锚点自身）");
                                    conv = ToInt(Read(anchor, "conversationID"), convId);
                                    id = ToInt(Read(anchor, "id"), -1);
                                    return;
                                }
                                conv = ToInt(Read(n0, "destinationConversationID"), convId);
                                id = ToInt(Read(n0, "destinationDialogueID"), -1);
                                object nxt = LookupEntry(db, conv, id);
                                Info(P + where + " 接回点 = 锚点之后(" + conv + "," + id + ") \"" + Short(NodeText(nxt)) + "\"");
                            }
                            return;
                        }
                }
            }
            catch (Exception e)
            {
                Fail(P + where + " ✘ 解析接回点异常：" + e.GetType().Name + " — " + e.Message);
            }
        }

        
        
        
        
        private static void AssertNode(object node, object template, string tplArticy, int convId, InjectNodeSpec spec, string where, InjectOutcome oc)
        {
            if (node == null) return;
            if (spec == null) spec = new InjectNodeSpec();
            int id = ToInt(Read(node, "id"), -1);
            string head = P + where + " [assert] id=" + id + "（" + SafeLabel(spec) + "）";

            var bad = new List<string>();
            var okList = new List<string>();

            
            string en = EntryField(node, FieldEn);
            if (!string.IsNullOrEmpty(en))
            {
                oc.AssertOk++;
                okList.Add("规则1 en ✓(" + en.Length + "字)");
                if (spec.Text != null && !string.Equals(en, spec.Text, StringComparison.Ordinal))
                    Warn(head + " ⚠ 规则 1 回读与期望不完全一致（读到=" + DescribeText(en) + " 期望=" + DescribeText(spec.Text) + "）");
            }
            else
            {
                oc.AssertFail++;
                bad.Add("规则1 ✘ fields[\"" + FieldEn + "\"] 为空（指南 §4.1：这句完全不显示、且被当空节点跳过、后面的顺序也乱）"
                        + " ｜ 该节点现有字段=[" + FieldTitles(node) + "]");
            }

            
            if (spec.MenuText != null || spec.IsPlayerOption)
            {
                string menu = EntryField(node, FieldMenuEn);
                if (!string.IsNullOrEmpty(menu)) { oc.AssertOk++; okList.Add("规则2 MenuText ✓(" + menu.Length + "字)"); }
                else { oc.AssertFail++; bad.Add("规则2 ✘ fields[\"" + FieldMenuEn + "\"] 为空（指南 §4.2：引擎不把它当选项，会当普通台词自动播一遍）"); }
            }
            else okList.Add("规则2 —（台词节点，不写 Menu Text en）");

            
            object isGroup = Read(node, "isGroup", "IsGroup");
            if (isGroup == null)
            {
                Warn(head + " ⚠ 规则 3 无法回读 isGroup（成员不存在）⇒ 该项记为「待真机验证」");
                okList.Add("规则3 ?（isGroup 读不到）");
            }
            else if (ToBool(isGroup))
            {
                oc.AssertFail++;
                bad.Add("规则3 ✘ isGroup=1（指南 §4.3：引擎会跳过 group 节点的台词，直接播子节点 ⇒ 台词消失、后面连播）");
            }
            else { oc.AssertOk++; okList.Add("规则3 isGroup=0 ✓"); }

            
            int cid = ToInt(Read(node, "conversationID"), int.MinValue);
            if (cid == convId) { oc.AssertOk++; okList.Add("规则4 conversationID=" + convId + " ✓"); }
            else
            {
                oc.AssertFail++;
                bad.Add("规则4 ✘ conversationID=" + (cid == int.MinValue ? "读不到" : cid.ToString()) + "，应为 " + convId
                        + "（指南 §4.4：借模板跨会话时最容易忘，症状是「改完进游戏崩溃」）");
            }

            
            if (id >= 0) { oc.AssertOk++; okList.Add("规则5a id=" + id + " ✓"); }
            else { oc.AssertFail++; bad.Add("规则5a ✘ id 读不到/非法（-1）"); }

            
            string articy = EntryField(node, FieldArticyId);
            if (string.IsNullOrEmpty(articy))
            {
                oc.AssertFail++;
                bad.Add("规则5b ✘ Articy Id 为空（指南 §4.5：三根 Id 每根都要新的）");
            }
            else if (!string.IsNullOrEmpty(tplArticy) && string.Equals(articy.Trim(), tplArticy.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                oc.AssertFail++;
                bad.Add("规则5b ✘ Articy Id 与模板相同（" + articy + "）⇒ 撞车（指南 §4.5「照抄会撞车」）");
            }
            else { oc.AssertOk++; okList.Add("规则5b articy=" + articy + " ≠模板 ✓"); }

            
            int actor = ToInt(Read(node, "ActorID"), int.MinValue);
            if (actor == spec.ActorId) { oc.AssertOk++; okList.Add("actor=" + actor + " ✓"); }
            else
            {
                oc.AssertFail++;
                bad.Add("说话人 ✘ ActorID=" + (actor == int.MinValue ? "读不到" : actor.ToString()) + "，应为 " + spec.ActorId
                        + "（核查报告 🟡-1：从模板继承 ⇒ 画面上挂着模板那个角色的名字/肖像）");
            }

            if (bad.Count == 0) Info(head + " ✔ " + string.Join(" ｜ ", okList.ToArray()));
            else Fail(head + " ✘ " + string.Join(" ｜ ", bad.ToArray()) + " ｜ 已通过项：" + string.Join(" ｜ ", okList.ToArray()));
        }

        
        private static void AssertChain(object[] built, int convId, string where, InjectOutcome oc)
        {
            try
            {
                for (int k = 0; k < built.Length; k++)
                {
                    object node = built[k];
                    int id = ToInt(Read(node, "id"), -1);
                    object links = Read(node, "outgoingLinks");
                    int n = Count(links);
                    var sb = new StringBuilder();
                    for (int i = 0; i < n; i++)
                    {
                        object lk = ListAt(links, i);
                        int oC = ToInt(Read(lk, "originConversationID"), -1);
                        int oI = ToInt(Read(lk, "originDialogueID"), -1);
                        int dC = ToInt(Read(lk, "destinationConversationID"), -1);
                        int dI = ToInt(Read(lk, "destinationDialogueID"), -1);
                        sb.Append(i == 0 ? "" : " ; ").Append("(").Append(oC).Append(",").Append(oI).Append(")→(")
                          .Append(dC).Append(",").Append(dI).Append(")");
                        if (oC != convId || oI != id)
                        {
                            oc.AssertFail++;
                            Fail(P + where + " [assert] ✘ 链上第 " + k + " 条出边 " + i + " 的 origin=(" + oC + "," + oI
                                 + ") 不等于它自己 (" + convId + "," + id + ") ⇒ 归属簿记错（核查报告 🟡-3）");
                        }
                    }
                    Info(P + where + " [chain] #" + k + " id=" + id + " 出边 " + n + " 条：" + (n == 0 ? "（无）" : sb.ToString()));
                }
            }
            catch (Exception e)
            {
                Warn(P + where + " 链断言异常（已吞）：" + e.GetType().Name);
            }
        }

        
        private static void AssertTemplateUntouched(object template, string tplEn, int tplFields, string tplArticy, string where, InjectOutcome oc)
        {
            try
            {
                if (template == null) return;
                string enNow = EntryField(template, FieldEn);
                int fNow = Count(Read(template, "fields"));
                string artNow = EntryField(template, FieldArticyId);
                bool sameEn = string.Equals(enNow, tplEn, StringComparison.Ordinal);
                bool sameCount = fNow == tplFields;
                bool sameArt = string.Equals(artNow, tplArticy, StringComparison.Ordinal);
                if (sameEn && sameCount && sameArt)
                {
                    Info(P + where + " [assert] ✔ 模板未被污染（en 未变 · fields " + fNow + " 条未变 · articy 未变）");
                    return;
                }
                oc.TemplateUntouched = false;
                oc.AssertFail++;
                Fail(P + where + " [assert] ✘✘ 模板被污染了！en " + (sameEn ? "未变" : "变了（" + DescribeText(tplEn) + " → " + DescribeText(enNow) + "）")
                     + " · fields " + tplFields + "→" + fNow + " 条 · articy " + (sameArt ? "未变" : "变了")
                     + " ⇒ 拷贝构造是**浅拷贝**（fields 列表共享），原版剧情会被改写。");
            }
            catch (Exception e) { Warn(P + where + " 模板污染检查异常：" + e.GetType().Name); }
        }

        
        
        
        








        internal static List<InjectDbCandidate> DatabaseCandidates(int convId)
        {
            var raw = new List<InjectDbCandidate>();
            try
            {
                var dmT = ResolveType("PixelCrushers.DialogueSystem.DialogueManager") ?? ResolveTypeSimple("DialogueManager");

                
                if (dmT != null)
                {
                    object first = ReadStatic(dmT, "MasterDatabase", "masterDatabase");
                    AddRaw(raw, first, "DialogueManager.MasterDatabase(static)");
                    
                    if (first == null)
                    {
                        CallStaticNoArg(dmT, "PreloadMasterDatabase");
                        AddRaw(raw, ReadStatic(dmT, "MasterDatabase", "masterDatabase"), "PreloadMasterDatabase() 之后");
                    }
                    
                    CollectFromManager(raw, ReadStatic(dmT, "DatabaseManager", "databaseManager"), "DialogueManager.DatabaseManager");
                    
                    CollectFromManager(raw, ReadStatic(dmT, "Instance", "instance"), "DialogueManager.Instance");
                    
                    object model = ReadStatic(dmT, "conversationModel");
                    if (model != null)
                        AddRaw(raw, Read(model, "m_database", "database", "masterDatabase"), "DialogueManager.conversationModel.m_database");
                }

                
                var cT = ResolveType("PixelCrushers.DialogueSystem.DialogueSystemController") ?? ResolveTypeSimple("DialogueSystemController");
                if (cT != null)
                {
                    object ci = ReadStatic(cT, "m_instance", "Instance", "instance");
                    if (ci != null)
                    {
                        object dm2 = null;
                        try
                        {
                            var g = FindMethodExact(ci, "get_databaseManager", 0);
                            if (g != null) dm2 = g.Invoke(ci, null);
                        }
                        catch { }
                        if (dm2 != null) CollectFromManager(raw, dm2, "控制器.databaseManager");
                        CollectFromManager(raw, ci, "控制器.m_instance");
                    }
                }

                
                object sampleDb = null;
                for (int i = 0; i < raw.Count && sampleDb == null; i++) if (raw[i].Db != null) sampleDb = raw[i].Db;
                var dbT = sampleDb != null
                    ? sampleDb.GetType()
                    : (ResolveType("PixelCrushers.DialogueSystem.DialogueDatabase") ?? ResolveTypeSimple("DialogueDatabase"));
                if (dbT != null)
                    foreach (var o in FindAllOfType(dbT)) AddRaw(raw, o, "FindObjectsOfType(" + dbT.Name + ")");
            }
            catch (Exception e)
            {
                Warn(P + "[db] 候选解析异常（已吞）：" + e.GetType().Name + " — " + e.Message);
            }

            
            var result = new List<InjectDbCandidate>();
            for (int i = 0; i < raw.Count; i++)
            {
                object db = raw[i].Db;
                if (db == null) continue;
                bool dup = false;
                for (int j = 0; j < result.Count; j++)
                {
                    if (SameNative(result[j].Db, db)) { dup = true; break; }
                }
                var c = new InjectDbCandidate { Db = db, Label = raw[i].Label, SameAsPrevious = dup };
                if (!dup) c.HasConv = GetConversation(db, convId) != null;
                result.Add(c);
            }
            return result;
        }

        private static void CollectFromManager(List<InjectDbCandidate> raw, object mgr, string prefix)
        {
            if (mgr == null) return;
            AddRaw(raw, Read(mgr, "defaultDatabase", "DefaultDatabase"), prefix + ".defaultDatabase");
            AddRaw(raw, Read(mgr, "database", "Database"), prefix + ".database");
            AddRaw(raw, Read(mgr, "masterDatabase", "MasterDatabase"), prefix + ".masterDatabase");
            AddRaw(raw, Read(mgr, "initialDatabase", "InitialDatabase"), prefix + ".initialDatabase");
            object loaded = Read(mgr, "loadedDatabases", "LoadedDatabases");
            int n = Count(loaded);
            for (int i = 0; i < n && i < 32; i++)
                AddRaw(raw, ListAt(loaded, i), prefix + ".loadedDatabases[" + i + "]");
        }

        private static void AddRaw(List<InjectDbCandidate> raw, object db, string label)
        {
            if (db == null || !IsAlive(db)) return;
            if (!HasMethod(db, "GetConversation")) return;   
            raw.Add(new InjectDbCandidate { Db = db, Label = label });
        }

        
        
        
        private static bool _metaProbed;

        












        private static void ProbeMetadataLayer()
        {
            if (_metaProbed) return;
            _metaProbed = true;
            try
            {
                var hits = new List<string>();
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type[] types;
                    try { types = asm.GetTypes(); }
                    catch (ReflectionTypeLoadException e) { types = e.Types; }
                    catch { continue; }
                    if (types == null) continue;
                    for (int i = 0; i < types.Length && hits.Count < 8; i++)
                    {
                        var t = types[i];
                        if (t == null) continue;
                        
                        string n = t.Name;
                        if (n.IndexOf("Entity", StringComparison.OrdinalIgnoreCase) < 0
                            && n.IndexOf("Conversation", StringComparison.OrdinalIgnoreCase) < 0) continue;
                        try
                        {
                            var ms = t.GetMember("ConversationsDataJson",
                                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                            if (ms != null && ms.Length > 0) hits.Add(t.FullName);
                        }
                        catch { }
                    }
                }
                if (hits.Count == 0)
                {
                    Info(P + "[meta] 未发现「实体元数据」类型（ConversationsDataJson）⇒ 本层按设计不写元数据"
                         + "（★ 待真机验证：若某天要在会话里**新增会话/实体**，这里就是缺口）。");
                }
                else
                {
                    Info(P + "[meta] 发现实体元数据承载类型 " + hits.Count + " 个：" + string.Join(" ｜ ", hits.ToArray())
                         + " ⇒ 本层只加节点、不加实体 ⇒ **不写**（理由同上）。");
                }
            }
            catch (Exception e)
            {
                Warn(P + "[meta] 元数据探测异常（已吞）：" + e.GetType().Name);
            }
        }

        
        
        
        
        internal static string EntryField(object entry, string title)
        {
            try
            {
                object fs = Read(entry, "fields");
                int n = Count(fs);
                for (int i = 0; i < n; i++)
                {
                    object f = ListAt(fs, i);
                    if (f == null) continue;
                    string t = Str(Read(f, "title", "Title"));
                    if (!string.Equals(t, title, StringComparison.OrdinalIgnoreCase)) continue;
                    return Str(Read(f, "value", "Value"));
                }
            }
            catch { }
            return null;
        }

        






        internal static bool SetEntryField(object entry, string title, string value, out string why)
        {
            why = "";
            try
            {
                if (entry == null) { why = "节点为 null"; return false; }
                object fs = Read(entry, "fields");
                if (fs == null) { why = "fields 成员取不到"; return false; }

                
                int n = Count(fs);
                for (int i = 0; i < n; i++)
                {
                    object f = ListAt(fs, i);
                    if (f == null) continue;
                    string t = Str(Read(f, "title", "Title"));
                    if (!string.Equals(t, title, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!Write(f, value, "value", "Value"))
                    {
                        why = "字段 \"" + title + "\" 存在但 value 写不进（可能是只读属性且无同名字段）";
                        return false;
                    }
                    string rb0 = Str(Read(f, "value", "Value"));
                    if (string.Equals(rb0, value, StringComparison.Ordinal)) return true;
                    why = "字段 \"" + title + "\" 写后回读不一致（读到=\"" + Short(rb0) + "\"）";
                    return false;
                }

                
                object proto = PickFieldTemplate(fs);
                object nf = proto != null ? CloneFieldValue(proto) : NewFieldLike(fs);
                if (nf == null) { why = "fields 里没有可克隆的字段样板、也建不出新 Field 实例"; return false; }
                Write(nf, title, "title", "Title");
                Write(nf, value, "value", "Value");
                Write(nf, 0, "type", "Type");            
                Write(nf, "", "typeString", "TypeString");
                if (!ListAdd(fs, nf)) { why = "fields.Add() 失败"; return false; }

                
                string rb = EntryField(entry, title);
                if (string.Equals(rb, value, StringComparison.Ordinal)) return true;
                why = "新字段 \"" + title + "\" 加进去了但回读不一致（读到=\"" + Short(rb) + "\"）";
                return false;
            }
            catch (Exception e)
            {
                why = "异常 " + e.GetType().Name + "：" + e.Message;
                return false;
            }
        }

        
        private static object PickFieldTemplate(object fields)
        {
            try
            {
                int n = Count(fields);
                object fallback = null;
                for (int i = 0; i < n; i++)
                {
                    object f = ListAt(fields, i);
                    if (f == null) continue;
                    if (fallback == null) fallback = f;
                    string t = Str(Read(f, "title", "Title"));
                    if (string.Equals(t, FieldArticyId, StringComparison.OrdinalIgnoreCase)) return f;
                    if (string.Equals(t, "Dialogue Text", StringComparison.OrdinalIgnoreCase)) return f;
                }
                return fallback;
            }
            catch { return null; }
        }

        private static object CloneFieldValue(object sample)
        {
            try
            {
                var t = sample.GetType();
                var ctor = t.GetConstructor(new[] { t });
                if (ctor != null) return ctor.Invoke(new object[] { sample });
                object o = Activator.CreateInstance(t);
                if (o == null) return null;
                CopyMember(sample, o, "title");
                CopyMember(sample, o, "value");
                CopyMember(sample, o, "type");
                CopyMember(sample, o, "typeString");
                return o;
            }
            catch { return null; }
        }

        private static object NewFieldLike(object fields)
        {
            try
            {
                Type elem = ElementType(fields);
                if (elem == null) return null;
                var ctor = elem.GetConstructor(Type.EmptyTypes);
                return ctor != null ? ctor.Invoke(null) : Activator.CreateInstance(elem);
            }
            catch { return null; }
        }

        
        private static string FieldTitles(object entry)
        {
            try
            {
                object fs = Read(entry, "fields");
                int n = Count(fs);
                var sb = new StringBuilder();
                for (int i = 0; i < n && i < 24; i++)
                {
                    object f = ListAt(fs, i);
                    if (f == null) continue;
                    if (sb.Length > 0) sb.Append(",");
                    sb.Append(Str(Read(f, "title", "Title")));
                }
                return sb.Length == 0 ? "（空）" : sb.ToString();
            }
            catch { return "（读不到）"; }
        }

        private static HashSet<string> AllFieldValues(object conv, string title)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                object list = Read(conv, "dialogueEntries");
                int n = Count(list);
                for (int i = 0; i < n; i++)
                {
                    string v = EntryField(ListAt(list, i), title);
                    if (!string.IsNullOrEmpty(v)) set.Add(v.Trim());
                }
            }
            catch { }
            return set;
        }

        private static string NewUniqueHex(HashSet<string> used)
        {
            for (int guard = 0; guard < 10000; guard++)
            {
                long v = unchecked(ArticyHighBits | (++_articySeq & 0x0000FFFFFFFFFFFFL));
                string s = "0x" + v.ToString("X16");
                if (used == null || !used.Contains(s)) return s;
            }
            return "0x" + unchecked(ArticyHighBits | (++_articySeq & 0x0000FFFFFFFFFFFFL)).ToString("X16");
        }

        
        
        
        
        
        
        
        

        






        internal static bool IsOurArticyId(string articyId)
        {
            if (string.IsNullOrEmpty(articyId)) return false;
            string s = articyId.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
            if (s.Length != 16) return false;
            long v;
            if (!long.TryParse(s, System.Globalization.NumberStyles.HexNumber,
                    System.Globalization.CultureInfo.InvariantCulture, out v)) return false;
            return (v & unchecked((long)0xFFFF000000000000UL)) == ArticyHighBits;
        }

        
        private static bool IsT1AnchorTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) return false;
            if (title.IndexOf("AddTokenStatus", StringComparison.Ordinal) < 0) return false;   
            return title.IndexOf("Progress_Railway", StringComparison.Ordinal) >= 0
                || title.IndexOf("Progress_Highway", StringComparison.Ordinal) >= 0;
        }

        



















        internal static void ScanT1Anchors(int convId, out int vanilla, out int ours,
            out int entriesScanned, out int dbsScanned, out string sample)
        {
            vanilla = 0; ours = 0; entriesScanned = 0; dbsScanned = 0; sample = "";
            if (convId < 0) return;
            try
            {
                var cands = DatabaseCandidates(convId);
                if (cands == null) return;
                var seen = new HashSet<string>(StringComparer.Ordinal);   
                var seenEntries = new HashSet<string>(StringComparer.Ordinal);   
                foreach (var c in cands)
                {
                    object db = c == null ? null : c.Db;
                    object conv = GetConversation(db, convId);
                    if (conv == null) continue;
                    dbsScanned++;
                    object list = Read(conv, "dialogueEntries");
                    int n = Count(list);
                    for (int i = 0; i < n; i++)
                    {
                        object e = ListAt(list, i);
                        if (e == null) continue;
                        
                        seenEntries.Add(ToInt(Read(e, "id"), -1).ToString());
                        string t = EntryField(e, "Title");
                        if (!IsT1AnchorTitle(t)) continue;
                        string id = ToInt(Read(e, "id"), -1).ToString();
                        string art = EntryField(e, FieldArticyId) ?? "";
                        if (!seen.Add(id + "|" + art)) continue;          
                        if (IsOurArticyId(art)) { ours++; }
                        else
                        {
                            vanilla++;
                            if (sample.Length == 0)
                                sample = "id=" + id + " articy=" + (art.Length == 0 ? "(空)" : art)
                                       + " title=\"" + Short(t) + "\"";
                        }
                    }
                }
                entriesScanned = seenEntries.Count;
                Info(P + "[scope] 会话 " + convId + " 锚点扫描：条目 " + entriesScanned + " 条 / 库 " + dbsScanned
                    + " 套 ⇒ 原版锚点 " + vanilla + " 条、我方自造 " + ours + " 条"
                    + (sample.Length == 0 ? "" : "｜例：" + sample));
            }
            catch (Exception e)
            {
                Info(P + "[scope] ✘ 锚点扫描异常（按 0 条算 ⇒ 走 fail-closed）：" + e.GetType().Name + " — " + Short(e.Message));
            }
        }

        







        internal static int FindEntryByTitleContains(int convId, string a, string b)
        {
            try
            {
                var cands = DatabaseCandidates(convId);
                if (cands == null) return -1;
                foreach (var c in cands)
                {
                    object db = c == null ? null : c.Db;
                    object conv = GetConversation(db, convId);
                    if (conv == null) continue;
                    object list = Read(conv, "dialogueEntries");
                    int n = Count(list);
                    for (int i = 0; i < n; i++)
                    {
                        object e = ListAt(list, i);
                        if (e == null) continue;
                        string t = EntryField(e, "Title");
                        if (string.IsNullOrEmpty(t)) continue;
                        if (t.IndexOf(a, StringComparison.Ordinal) < 0) continue;
                        if (b != null && t.IndexOf(b, StringComparison.Ordinal) < 0) continue;
                        return ToInt(Read(e, "id"), -1);
                    }
                }
            }
            catch { }
            return -1;
        }

        






        internal static int AppendScriptToRailNode(int convId, string a, string b, string extra, out string how)
        {
            how = "";
            try
            {
                var cands = DatabaseCandidates(convId);
                if (cands == null) { how = "无库候选"; return -1; }
                foreach (var c in cands)
                {
                    object db = c == null ? null : c.Db;
                    object conv = GetConversation(db, convId);
                    if (conv == null) continue;
                    object list = Read(conv, "dialogueEntries");
                    int n = Count(list);
                    for (int i = 0; i < n; i++)
                    {
                        object e = ListAt(list, i);
                        if (e == null) continue;
                        string t = EntryField(e, "Title");
                        if (string.IsNullOrEmpty(t)) continue;
                        if (t.IndexOf(a, StringComparison.Ordinal) < 0) continue;
                        if (b != null && t.IndexOf(b, StringComparison.Ordinal) < 0) continue;

                        int id = ToInt(Read(e, "id"), -1);
                        if (extra != null && t.IndexOf(extra, StringComparison.Ordinal) < 0)
                        {
                            string why;
                            bool ok = SetEntryField(e, "Title", t + " " + extra, out why);
                            string back = EntryField(e, "Title");
                            how = "追加=" + ok + " 回读含=" + (back != null && back.IndexOf(extra, StringComparison.Ordinal) >= 0)
                                  + (string.IsNullOrEmpty(why) ? "" : "｜" + why);
                        }
                        else how = "已含，无需追加";
                        return id;
                    }
                }
                how = "会话里没找到该 script 节点";
            }
            catch (Exception ex) { how = ex.GetType().Name; }
            return -1;
        }

        





        internal static bool RewireFirstLink(int convId, int srcId, int destId, out string how)
        {
            how = "";
            try
            {
                var cands = DatabaseCandidates(convId);
                if (cands == null) { how = "无库候选"; return false; }
                foreach (var c in cands)
                {
                    object db = c == null ? null : c.Db;
                    object conv = GetConversation(db, convId);
                    if (conv == null) continue;
                    object src = LookupEntry(db, convId, srcId);
                    if (src == null) continue;
                    object links = Read(src, "outgoingLinks");
                    int n = Count(links);
                    if (n <= 0) { how = "src 没有出边"; return false; }
                    object l0 = ListAt(links, 0);
                    if (l0 == null) { how = "出边[0] 读不到"; return false; }
                    bool a = Write(l0, convId, "destinationConversationID");
                    bool b = Write(l0, destId, "destinationDialogueID");
                    int backConv = ToInt(Read(l0, "destinationConversationID"), -1);
                    int backId = ToInt(Read(l0, "destinationDialogueID"), -1);
                    how = "写 conv=" + a + " id=" + b + " ｜ 回读=(" + backConv + "," + backId + ")";
                    return backConv == convId && backId == destId;
                }
                how = "库里找不到 src 条目";
            }
            catch (Exception e) { how = e.GetType().Name + " — " + e.Message; }
            return false;
        }

        internal static object GetConversation(object db, int convId)
        {
            if (db == null) return null;
            try
            {
                var m = FindMethodExact(db, "GetConversation", 1);
                if (m != null)
                {
                    object r = m.Invoke(db, new object[] { convId });
                    if (r != null) return r;
                }
            }
            catch { }
            
            try
            {
                object cs = Read(db, "conversations", "Conversations");
                int n = Count(cs);
                for (int i = 0; i < n; i++)
                {
                    object c = ListAt(cs, i);
                    if (c == null) continue;
                    if (ToInt(Read(c, "id", "ID"), int.MinValue) == convId) return c;
                }
            }
            catch { }
            return null;
        }

        internal static object LookupEntry(object db, int convId, int entryId)
        {
            if (entryId < 0) return null;
            try
            {
                var conv = GetConversation(db, convId);
                if (conv != null)
                {
                    var g = FindMethodExact(conv, "GetDialogueEntry", 1);
                    if (g != null)
                    {
                        object r = g.Invoke(conv, new object[] { entryId });
                        if (r != null) return r;
                    }
                    object list = Read(conv, "dialogueEntries");
                    int n = Count(list);
                    for (int i = 0; i < n; i++)
                    {
                        object e = ListAt(list, i);
                        if (e == null) continue;
                        if (ToInt(Read(e, "id"), int.MinValue) == entryId) return e;
                    }
                }
            }
            catch { }
            try
            {
                var g2 = FindMethodExact(db, "GetDialogueEntry", 2);
                if (g2 != null)
                {
                    object r = g2.Invoke(db, new object[] { convId, entryId });
                    if (r != null) return r;
                }
            }
            catch { }
            return null;
        }

        
        internal static string NodeText(object entry)
        {
            string en = EntryField(entry, FieldEn);
            if (!string.IsNullOrEmpty(en)) return en;
            string t = Str(Read(entry, "currentDialogueText"));
            if (!string.IsNullOrEmpty(t)) return t;
            return Str(Read(entry, "currentMenuText"));
        }

        private static HashSet<int> AllIds(object conv)
        {
            var set = new HashSet<int>();
            try
            {
                object list = Read(conv, "dialogueEntries");
                int n = Count(list);
                for (int i = 0; i < n; i++)
                {
                    int id = ToInt(Read(ListAt(list, i), "id"), -1);
                    if (id >= 0) set.Add(id);
                }
            }
            catch { }
            return set;
        }

        private static int MaxId(object conv)
        {
            int max = -1;
            try
            {
                object list = Read(conv, "dialogueEntries");
                int n = Count(list);
                for (int i = 0; i < n; i++)
                {
                    int id = ToInt(Read(ListAt(list, i), "id"), -1);
                    if (id > max) max = id;
                }
            }
            catch { }
            return max;
        }

        
        
        
        private static string BuildCacheKey(string tag, int convId, int tplId, InjectNodeSpec[] specs, InjectRejoin rejoin)
        {
            var sb = new StringBuilder();
            sb.Append(tag).Append("|").Append(convId).Append("|").Append(tplId).Append("|").Append(rejoin.Signature()).Append("|");
            for (int i = 0; i < specs.Length; i++)
            {
                var s = specs[i];
                sb.Append(s.ActorId).Append(":").Append(s.ConversantId).Append(":")
                  .Append(s.Text == null ? "" : s.Text.Length.ToString()).Append(":")
                  .Append(s.MenuText == null ? "null" : s.MenuText.Length.ToString()).Append(":")
                  .Append(s.Sequence == null ? "" : s.Sequence.Length.ToString()).Append(";");
            }
            return sb.ToString();
        }

        private static bool TryReuse(string key, object primaryDb, int convId, int expectedNodes, InjectOutcome oc)
        {
            try
            {
                var c = _cache;
                if (c == null || c.Key != key || c.Entries == null || c.Entries.Length == 0) return false;
                if (!SameNative(c.Db, primaryDb)) return false;   
                foreach (var e in c.Entries)
                {
                    if (!IsAlive(e)) return false;
                    if (ToInt(Read(e, "conversationID"), -1) != convId) return false;
                }
                oc.Reused = true;
                oc.Ok = true;
                oc.PrimaryDb = primaryDb;
                oc.Entries.Clear();
                oc.Entries.AddRange(c.Entries);
                oc.Entry = c.Entries[0];
                oc.NodesBuilt = c.Entries.Length;
                oc.NodesExpected = c.Entries.Length;
                oc.NodesInPrimary = c.Entries.Length;
                oc.DbWritten = 1;
                oc.DbWithConv = 1;
                Info(P + "[" + oc.Tag + "] [cache] 本屏已注入过 ⇒ **复用** " + c.Entries.Length
                     + " 条节点（id=" + JoinIds(c.Entries) + "）· 不重复建（核查报告 🟡-6 的条目膨胀就此堵住）");
                return true;
            }
            catch { return false; }
        }

        private static string JoinIds(object[] entries)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < entries.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(ToInt(Read(entries[i], "id"), -1));
            }
            return sb.ToString();
        }

        
        
        
        private const BindingFlags AnyI = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const BindingFlags AnyS = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        internal static object Read(object obj, params string[] names)
        {
            if (obj == null) return null;
            var t = obj as Type;
            if (t != null) return ReadStatic(t, names);      
            for (int i = 0; i < names.Length; i++)
            {
                string n = names[i];
                if (string.IsNullOrEmpty(n)) continue;
                try
                {
                    var ty = obj.GetType();
                    var p = ty.GetProperty(n, AnyI);
                    if (p != null && p.CanRead && p.GetIndexParameters().Length == 0) return p.GetValue(obj, null);
                    var f = ty.GetField(n, AnyI);
                    if (f != null) return f.GetValue(obj);
                    var m = ty.GetMethod("get_" + n, AnyI, null, Type.EmptyTypes, null);
                    if (m != null) return m.Invoke(obj, null);
                }
                catch { }
            }
            return null;
        }

        internal static object ReadStatic(Type t, params string[] names)
        {
            if (t == null) return null;
            for (int i = 0; i < names.Length; i++)
            {
                string n = names[i];
                if (string.IsNullOrEmpty(n)) continue;
                try
                {
                    var p = t.GetProperty(n, AnyS);
                    if (p != null && p.CanRead) return p.GetValue(null, null);
                    var f = t.GetField(n, AnyS);
                    if (f != null) return f.GetValue(null);
                    var m = t.GetMethod("get_" + n, AnyS, null, Type.EmptyTypes, null);
                    if (m != null) return m.Invoke(null, null);
                }
                catch { }
            }
            return null;
        }

        
        internal static bool Write(object obj, object value, params string[] names)
        {
            if (obj == null) return false;
            for (int i = 0; i < names.Length; i++)
            {
                string n = names[i];
                if (string.IsNullOrEmpty(n)) continue;
                try
                {
                    var ty = obj.GetType();
                    var p = ty.GetProperty(n, AnyI);
                    if (p != null && p.CanWrite) { p.SetValue(obj, Coerce(p.PropertyType, value), null); return true; }
                    var f = ty.GetField(n, AnyI);
                    if (f != null) { f.SetValue(obj, Coerce(f.FieldType, value)); return true; }
                }
                catch { }
            }
            return false;
        }

        
        private static bool WriteSmart(object obj, int value, params string[] names)
        {
            if (obj == null) return false;
            for (int i = 0; i < names.Length; i++)
            {
                string n = names[i];
                if (string.IsNullOrEmpty(n)) continue;
                try
                {
                    var ty = obj.GetType();
                    var p = ty.GetProperty(n, AnyI);
                    if (p != null && p.CanWrite) { p.SetValue(obj, Coerce(p.PropertyType, value), null); return true; }
                    var f = ty.GetField(n, AnyI);
                    if (f != null) { f.SetValue(obj, Coerce(f.FieldType, value)); return true; }
                }
                catch { }
            }
            return false;
        }

        private static object Coerce(Type t, object v)
        {
            if (t == null || v == null) return v;
            try
            {
                if (t.IsInstanceOfType(v)) return v;
                if (t == typeof(bool))
                {
                    if (v is int) return ((int)v) != 0;
                    if (v is string) return ((string)v) == "1" || string.Equals((string)v, "true", StringComparison.OrdinalIgnoreCase);
                    return Convert.ToBoolean(v);
                }
                if (t == typeof(int)) return Convert.ToInt32(v);
                if (t == typeof(string)) return Convert.ToString(v);
                if (t == typeof(long)) return Convert.ToInt64(v);
                return Convert.ChangeType(v, t);
            }
            catch { return v; }
        }

        internal static MethodInfo FindMethod(object obj, string name)
        {
            if (obj == null) return null;
            try
            {
                foreach (var m in obj.GetType().GetMethods(AnyI))
                    if (m.Name == name) return m;
            }
            catch { }
            return null;
        }

        private static MethodInfo FindMethodLikely(object obj, string name, int argc)
        {
            if (obj == null) return null;
            try
            {
                foreach (var m in obj.GetType().GetMethods(AnyI))
                    if (m.Name == name && m.GetParameters().Length == argc) return m;
            }
            catch { }
            return null;
        }

        private static MethodInfo FindMethodExact(object obj, string name, int argc)
        {
            return FindMethodLikely(obj, name, argc);
        }

        private static bool HasMethod(object obj, string name)
        {
            return FindMethod(obj, name) != null;
        }

        private static object CallStaticNoArg(Type t, string name)
        {
            if (t == null) return null;
            try
            {
                var m = t.GetMethod(name, AnyS, null, Type.EmptyTypes, null);
                return m == null ? null : m.Invoke(null, null);
            }
            catch { return null; }
        }

        
        internal static bool IsAlive(object obj)
        {
            if (obj == null) return false;
            try
            {
                var p = obj.GetType().GetProperty("Pointer", AnyI);
                if (p != null && p.PropertyType == typeof(IntPtr))
                {
                    var v = (IntPtr)p.GetValue(obj, null);
                    return v != IntPtr.Zero;
                }
            }
            catch { return false; }
            return true;
        }

        
        internal static bool SameNative(object a, object b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null) return false;
            try
            {
                if (a.GetType() != b.GetType()) return false;
                var p = a.GetType().GetProperty("Pointer", AnyI);
                if (p == null || p.PropertyType != typeof(IntPtr)) return false;
                var pa = (IntPtr)p.GetValue(a, null);
                var pb = (IntPtr)p.GetValue(b, null);
                return pa != IntPtr.Zero && pa == pb;
            }
            catch { return false; }
        }

        private static IEnumerable<object> FindAllOfType(Type t)
        {
            var list = new List<object>();
            try
            {
                var uoT = ResolveType("UnityEngine.Object") ?? ResolveTypeSimple("Object");
                if (uoT != null)
                {
                    var m = uoT.GetMethod("FindObjectsOfType", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                    if (m != null)
                    {
                        var arr = m.Invoke(null, new object[] { t }) as Array;
                        if (arr != null) foreach (var o in arr) if (o != null) list.Add(o);
                    }
                    if (list.Count == 0)
                    {
                        var m2 = uoT.GetMethod("FindObjectsOfTypeAll", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
                        if (m2 != null)
                        {
                            var arr = m2.Invoke(null, new object[] { t }) as Array;
                            if (arr != null) foreach (var o in arr) if (o != null) list.Add(o);
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        
        internal static int Count(object list)
        {
            if (list == null) return -1;
            try
            {
                object v = Read(list, "Count", "Length");
                if (v != null) return ToInt(v, -1);
                var c = list as ICollection;
                if (c != null) return c.Count;
            }
            catch { }
            return -1;
        }

        internal static object ListAt(object list, int i)
        {
            if (list == null || i < 0) return null;
            try
            {
                var ty = list.GetType();
                var m = ty.GetMethod("get_Item", AnyI, null, new[] { typeof(int) }, null);
                if (m != null) return m.Invoke(list, new object[] { i });
                var p = ty.GetProperty("Item", AnyI);
                if (p != null && p.GetIndexParameters().Length == 1) return p.GetValue(list, new object[] { i });
            }
            catch { }
            return null;
        }

        internal static bool ListAdd(object list, object item)
        {
            if (list == null || item == null) return false;
            try
            {
                var m = FindMethodLikely(list, "Add", 1);
                if (m != null) { m.Invoke(list, new object[] { item }); return true; }
            }
            catch { }
            return false;
        }

        private static bool ListRemoveAt(object list, int i)
        {
            if (list == null || i < 0) return false;
            try
            {
                var m = FindMethodLikely(list, "RemoveAt", 1);
                if (m != null) { m.Invoke(list, new object[] { i }); return true; }
            }
            catch { }
            return false;
        }

        private static object NewListLike(object sample)
        {
            try
            {
                if (sample == null) return null;
                var ctor = sample.GetType().GetConstructor(Type.EmptyTypes);
                return ctor != null ? ctor.Invoke(null) : Activator.CreateInstance(sample.GetType());
            }
            catch { return null; }
        }

        private static Type ElementType(object list)
        {
            try
            {
                if (list == null) return null;
                var t = list.GetType();
                var ga = t.GetGenericArguments();
                if (ga != null && ga.Length == 1) return ga[0];
                var item = t.GetProperty("Item", AnyI);
                if (item != null && item.GetIndexParameters().Length == 1) return item.PropertyType;
            }
            catch { }
            return null;
        }

        
        internal static Type ResolveType(string fullName)
        {
            try
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try { var t = a.GetType(fullName); if (t != null) return t; } catch { }
                }
            }
            catch { }
            return null;
        }

        internal static Type ResolveTypeSimple(string simpleName)
        {
            try
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type[] types;
                    try { types = a.GetTypes(); }
                    catch (ReflectionTypeLoadException e) { types = e.Types; }
                    catch { continue; }
                    if (types == null) continue;
                    for (int i = 0; i < types.Length; i++)
                    {
                        var t = types[i];
                        if (t != null && t.Name == simpleName) return t;
                    }
                }
            }
            catch { }
            return null;
        }

        
        internal static int ToInt(object o, int dflt)
        {
            try
            {
                if (o == null) return dflt;
                if (o is int) return (int)o;
                return Convert.ToInt32(o);
            }
            catch { return dflt; }
        }

        internal static bool ToBool(object o)
        {
            try
            {
                if (o == null) return false;
                if (o is bool) return (bool)o;
                if (o is int) return ((int)o) != 0;
                return Convert.ToBoolean(o);
            }
            catch { return false; }
        }

        internal static string Str(object o)
        {
            try { return o == null ? null : o.ToString(); } catch { return null; }
        }

        internal static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\r", "").Replace("\n", "⏎");
            return s.Length <= 40 ? s : s.Substring(0, 40) + "…";
        }

        private static string DescribeText(string s)
        {
            if (string.IsNullOrEmpty(s)) return "（空 ✘）";
            return "\"" + Short(s) + "\"（" + s.Length + " 字）";
        }

        private static string SafeLabel(InjectNodeSpec s)
        {
            if (s == null) return "?";
            return string.IsNullOrEmpty(s.Label) ? ("actor" + s.ActorId) : s.Label;
        }

        private static string Join(int[] a)
        {
            if (a == null || a.Length == 0) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(a[i]);
            }
            return sb.ToString();
        }

        
        internal static void ClearCache()
        {
            _cache = null;
            Info(P + "[cache] 已清空（读档 / 切库后缓存必须作废，否则会拿到旧库的死对象）");
        }

        
        internal static bool HasCache { get { return _cache != null; } }
    }
}
