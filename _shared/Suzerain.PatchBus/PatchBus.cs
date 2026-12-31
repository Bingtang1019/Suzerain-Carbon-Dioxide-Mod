using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace Suzerain.PatchBus
{
    































    public enum PatchScope
    {
        
        Any = 0
    }

    public enum PatchHook
    {
        Postfix = 0,
        PrefixReadOnly = 1,
        








        ControlPrefix = 2
    }

    















    public sealed class PatchBusApiMismatchException : InvalidOperationException
    {
        
        public int RequiredVersion { get; private set; }

        
        public int ActualVersion { get; private set; }

        
        public string Caller { get; private set; }

        
        internal PatchBusApiMismatchException(int requiredVersion, int actualVersion, string caller, string message)
            : base(message)
        {
            RequiredVersion = requiredVersion;
            ActualVersion = actualVersion;
            Caller = caller;
        }
    }

    



















    public sealed class PatchBusOwnerConflictException : InvalidOperationException
    {
        
        public MethodBase Target { get; private set; }

        
        public string HolderOwner { get; private set; }

        
        public int HolderSeq { get; private set; }

        
        public string RequesterOwner { get; private set; }

        
        public int RequesterSeq { get; private set; }

        
        public int RequesterPriority { get; private set; }

        
        public bool RequesterExclusive { get; private set; }

        
        public PatchHook Hook { get; private set; }

        
        internal PatchBusOwnerConflictException(MethodBase target, PatchHook hook,
            string holderOwner, int holderSeq, string requesterOwner, int requesterSeq,
            int requesterPriority, bool requesterExclusive, string message)
            : base(message)
        {
            Target = target;
            Hook = hook;
            HolderOwner = holderOwner;
            HolderSeq = holderSeq;
            RequesterOwner = requesterOwner;
            RequesterSeq = requesterSeq;
            RequesterPriority = requesterPriority;
            RequesterExclusive = requesterExclusive;
        }
    }

    public sealed class PatchContext
    {
        public object Instance;
        public object[] Args;
        public object Result;
        public string Owner;
        public PatchHook Hook;

        



        public bool Skip;
    }

    public sealed class PatchSubscription : IDisposable
    {
        internal readonly MethodBase Target;
        internal readonly string Owner;
        internal readonly PatchHook Hook;
        internal readonly int Priority;
        internal readonly Action<PatchContext> Callback;
        internal bool Disposed;

        





        internal int Seq;

        







        internal int VetoCount;

        











        internal bool ThrewWarned;

        internal PatchSubscription(MethodBase target, string owner, PatchHook hook,
            int priority, Action<PatchContext> callback)
        {
            Target = target;
            Owner = owner;
            Hook = hook;
            Priority = priority;
            Callback = callback;
        }

        public void Dispose()
        {
            if (Disposed) return;
            Disposed = true;
            PatchBus.Unsubscribe(this);
        }
    }

    












































    public static class PatchBus
    {
        


















        static PatchBus()
        {
            try { ClrjitGuard.Install(Emit); }
            catch (Exception e)
            {
                try { Emit("[patchbus][jitguard] install exception: " + e.GetType().Name + ": " + e.Message); }
                catch { }
            }
        }

        
        private const int MaxArity = 4;

        
        
        
        
        
        
        
        

        

























































        public const int ApiVersion = 4;

        




        public static int MaxArgsArity { get { return MaxArity; } }

        







        private struct Caps
        {
            public bool ReadArgs;
            public bool WriteArgs;
            public bool Veto;
            public bool WriteResult;
        }

        private static Caps CapsOf(PatchHook hook)
        {
            switch (hook)
            {
                case PatchHook.Postfix:
                    
                    
                    return new Caps { ReadArgs = true, WriteResult = true };

                case PatchHook.PrefixReadOnly:
                    
                    return new Caps { ReadArgs = true };

                case PatchHook.ControlPrefix:
                    return new Caps { ReadArgs = true, WriteArgs = true, Veto = true, WriteResult = true };

                default:
                    
                    
                    return new Caps();
            }
        }

        
        public static bool CanReadArgs(PatchHook hook) { return CapsOf(hook).ReadArgs; }

        
        public static bool CanWriteArgs(PatchHook hook) { return CapsOf(hook).WriteArgs; }

        
        public static bool CanVeto(PatchHook hook) { return CapsOf(hook).Veto; }

        




        public static bool CanWriteResult(PatchHook hook) { return CapsOf(hook).WriteResult; }

        


        public static string DescribeCapabilities(PatchHook hook)
        {
            var c = CapsOf(hook);
            string head = hook + "｜读参=" + YesNo(c.ReadArgs)
                + " 写参=" + YesNo(c.WriteArgs)
                + " veto=" + YesNo(c.Veto)
                + " 写Result=" + YesNo(c.WriteResult);
            switch (hook)
            {
                case PatchHook.ControlPrefix:
                    return head + " ｜ 唯一的可写槽位；写参受 arity ≤ " + MaxArity
                        + " 限制（超出在**订阅期**抛 NotSupportedException）；多 owner 合并规则见 README";
                case PatchHook.PrefixReadOnly:
                    return head + " ｜ 只读：写 Args / Skip / Result 一律丢弃（首次发生记一条一次性告警）";
                case PatchHook.Postfix:
                    return head + " ｜ 原方法已执行完 ⇒ 参数写回与 Skip 结构上无效（首次发生记一条一次性告警）；"
                        + "目标是 void 时写 Result 同样无效";
                default:
                    return head + " ｜ 未知槽位（不在分发路径上，任何能力都不成立）";
            }
        }

        

















        public static string DescribeTarget(MethodBase target) { return Describe(target); }

        private static string YesNo(bool b) { return b ? "是" : "否"; }

        
        public static bool SupportsApi(int minVersion) { return minVersion <= ApiVersion; }

        













        public static void RequireApi(int minVersion, string callerName = null)
        {
            if (minVersion <= ApiVersion) return;
            string who = string.IsNullOrEmpty(callerName) ? "unknown" : callerName;
            string msg = "[bus] api mismatch: 现载 ApiVersion=" + ApiVersion + " < 要求 " + minVersion
                + "（caller=" + who + "）⇒ 该插件要求的能力在本二进制上不存在。"
                + "处置：把 Suzerain.PatchBus.dll 换成支持 ApiVersion >= " + minVersion
                + " 的一代，并与插件同目录部署（见 README「代际与版本自检」）。";
            Emit(msg);
            throw new PatchBusApiMismatchException(minVersion, ApiVersion, who, msg);
        }

        
















        private sealed class WatchFlag
        {
            
            public volatile bool On = true;
        }

        private sealed class TargetState
        {
            public MethodBase Target;
            public Harmony Harmony;
            public MethodInfo Postfix;
            public MethodInfo PostfixWithResult;
            public MethodInfo Prefix;
            






            public Harmony PostfixHarmony;
            
            public Harmony PrefixHarmony;
            public readonly List<PatchSubscription> Subs = new List<PatchSubscription>();

            











            public bool Reclaimable;

            
            
            
            
            
            
            
            
            
            
            
            

            
            public string ControlExclusiveOwner;

            
            public int ControlExclusiveSeq;

            
            public int ControlExclusivePriority;

            
            
            
            
            
            
            
            
            
            
            public volatile PatchSubscription[] SnapPostfix = Empty;
            public volatile PatchSubscription[] SnapReadOnly = Empty;
            public volatile PatchSubscription[] SnapControl = Empty;
            
            public volatile bool HasControl;

            
            
            
            
            
            
            
            public readonly WatchFlag WatchReadOnly = new WatchFlag();
            public readonly WatchFlag WatchPostfix = new WatchFlag();
        }

        







        private struct CallCapture
        {
            public object Result;
            public bool ResultWritten;
            public bool Skip;
        }

        private static readonly object Gate = new object();
        private static readonly Dictionary<MethodBase, TargetState> States =
            new Dictionary<MethodBase, TargetState>();

        






        private static int _subSeq;
        











        private static volatile Dictionary<MethodBase, TargetState> StatesView =
            new Dictionary<MethodBase, TargetState>();

        
        private static void PublishStates()
        {
            StatesView = new Dictionary<MethodBase, TargetState>(States);
        }

        
        private static readonly PatchSubscription[] Empty = Array.Empty<PatchSubscription>();

        
        
        
        
        
        
        

        


























        private const int DefaultOnceKeysLimit = 4096;

        
        private static int _onceKeysLimit = DefaultOnceKeysLimit;

        



        private static volatile bool _onceKeysSaturated;

        
        private static readonly HashSet<string> OnceKeys = new HashSet<string>();

        














        private static readonly Dictionary<MethodBase, List<string>> OnceKeysByTarget =
            new Dictionary<MethodBase, List<string>>();

        
        
        
        
        
        private static volatile Action<string> _sink;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private sealed class OwnerSink
        {
            public string Prefix;
            public Action<string> Sink;
        }

        
        private static readonly List<OwnerSink> _ownerSinks = new List<OwnerSink>();

        






        private const int PreSinkBufferLimit = 256;

        
        private static readonly List<KeyValuePair<string, string>> _preSinkBuffer =
            new List<KeyValuePair<string, string>>();

        
        private static int _preSinkDropped;

        



        private static bool _preSinkClosed;

        
























        public static void Configure(Func<string> storyPackProvider, Action<string> logSink)
        {
            Action<string> superseded = null;
            List<KeyValuePair<string, string>> pending = null;
            bool providerIgnored = storyPackProvider != null;
            int dropped = 0;
            lock (Gate)
            {
                Action<string> old = _sink;
                _sink = logSink;
                if (logSink != null)
                {
                    if (!_preSinkClosed)
                    {
                        
                        
                        _preSinkClosed = true;
                        if (_preSinkBuffer.Count > 0)
                        {
                            pending = new List<KeyValuePair<string, string>>(_preSinkBuffer);
                            _preSinkBuffer.Clear();
                        }
                        dropped = _preSinkDropped;
                        _preSinkDropped = 0;
                    }
                    else if (old != null && !ReferenceEquals(old, logSink))
                    {
                        
                        superseded = old;
                    }
                }
            }
            if (pending != null)
            {
                for (int i = 0; i < pending.Count; i++)
                    EmitOwned(pending[i].Key, pending[i].Value);
                if (dropped > 0)
                {
                    Emit("[bus] 预注册缓冲溢出：首个默认 sink 注册前另有 " + dropped
                        + " 行被丢弃（上限 " + PreSinkBufferLimit
                        + " 行；保住最早的那批 = install/subscribe）");
                }
            }
            if (superseded != null)
            {
                try
                {
                    superseded("[bus] 默认 sink 被替换：本 sink 自此不再接收总线日志"
                        + "（新 sink 接管全部「无 owner 归属」的行；按 owner 注册的 sink 不受影响）。"
                        + " 要独占自己的 owner：AddLogSink(ownerPrefix, sink)");
                }
                catch { }
            }
            if (providerIgnored)
            {
                
                
                EmitOnce("providerNoConsumer",
                    "[bus] provider 已提供但本代（Api " + ApiVersion + "）无消费者 ⇒ 该委托永远不会被调用"
                    + "（scope 已收尾：PatchScope 只剩 Any）；请改传 null。"
                    + " scope 形参与本形参都只为不破坏既有调用点而保留。");
            }
        }

        





























        public static IDisposable AddLogSink(string ownerPrefix, Action<string> sink)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            if (string.IsNullOrEmpty(ownerPrefix) || ownerPrefix.Trim().Length == 0)
                throw new ArgumentException("ownerPrefix 不能为空（要收全部行请用 Configure 的默认 sink）",
                    nameof(ownerPrefix));
            var entry = new OwnerSink { Prefix = ownerPrefix, Sink = sink };
            lock (Gate) { _ownerSinks.Add(entry); }
            Emit("[bus] log sink + owner~" + ownerPrefix + "（该 owner 的行从此只投这个 sink）");
            return new LogSinkHandle(entry);
        }

        
        private sealed class LogSinkHandle : IDisposable
        {
            private OwnerSink _entry;

            internal LogSinkHandle(OwnerSink entry) { _entry = entry; }

            public void Dispose()
            {
                OwnerSink e = _entry;
                if (e == null) return;      
                _entry = null;
                lock (Gate) { _ownerSinks.Remove(e); }
            }
        }

        public static PatchSubscription SubscribePostfix(Harmony harmony, string owner,
            MethodBase target, PatchScope scope, int priority, Action<PatchContext> callback)
        {
            return Subscribe(harmony, owner, target, PatchHook.Postfix, scope, priority, callback);
        }

        public static PatchSubscription SubscribePrefixReadOnly(Harmony harmony, string owner,
            MethodBase target, PatchScope scope, int priority, Action<PatchContext> callback)
        {
            return Subscribe(harmony, owner, target, PatchHook.PrefixReadOnly, scope, priority, callback);
        }

        









        public static PatchSubscription SubscribeControlPrefix(Harmony harmony, string owner,
            MethodBase target, PatchScope scope, int priority, Action<PatchContext> callback)
        {
            return Subscribe(harmony, owner, target, PatchHook.ControlPrefix, scope, priority, callback, false);
        }

        































        public static PatchSubscription SubscribeControlPrefix(Harmony harmony, string owner,
            MethodBase target, PatchScope scope, int priority, Action<PatchContext> callback, bool exclusive)
        {
            return Subscribe(harmony, owner, target, PatchHook.ControlPrefix, scope, priority, callback, exclusive);
        }

        private static PatchSubscription Subscribe(Harmony harmony, string owner, MethodBase target,
            PatchHook hook, PatchScope scope, int priority, Action<PatchContext> callback,
            bool exclusive = false)
        {
            if (harmony == null) throw new ArgumentNullException(nameof(harmony));
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            owner = string.IsNullOrEmpty(owner) ? "unknown" : owner;

            
            
            
            
            
            
            if (scope != PatchScope.Any)
            {
                EmitOwned(owner, "[bus] scope rejected owner=" + owner + " scope=" + (int)scope
                    + " -> " + Describe(target)
                    + " ｜ 本代（Api " + ApiVersion + "）PatchScope 只有 Any（其余成员已删除）："
                    + "该值没有语义 ⇒ 拒绝订阅，未安装任何 detour、未登记订阅。"
                    + " 要按战役过滤请在回调里自己判断（判据用 CampaignGate 的已确定值）。");
                throw new ArgumentOutOfRangeException(nameof(scope), (int)scope,
                    "[bus] PatchScope 本代只有 Any（数值 0）；" + (int)scope
                    + " 没有语义。要在某个战役生效，请在回调里自己判断，不要依赖 scope 参数。");
            }

            lock (Gate)
            {
                TargetState st;
                bool created = false;
                if (!States.TryGetValue(target, out st))
                {
                    st = new TargetState { Target = target, Harmony = harmony };
                    States[target] = st;
                    PublishStates();          
                    created = true;
                }
                int seq = ++_subSeq;          
                bool grantedHere = false;     
                try
                {
                    int arity = SafeArity(target);

                    
                    
                    
                    
                    
                    
                    if (hook == PatchHook.ControlPrefix)
                    {
                        if (arity > MaxArity)
                        {
                            throw new NotSupportedException(
                                "[bus] ControlPrefix 需要参数写回通道，但 " + Describe(target) + " 的 arity="
                                + arity + " 超出上限 " + MaxArity + "（arity trampoline 只展开到 "
                                + MaxArity + "；要支持请扩展 PatchBus 的 PrefixDispatch/WithResult" + (MaxArity + 1) + "）。");
                        }

                        
                        
                        
                        
                        grantedHere = ArbitrateControlExclusive(st, target, owner, priority, exclusive, seq);
                    }

                    
                    if (hook == PatchHook.Postfix && st.Postfix == null && st.PostfixWithResult == null)
                    {
                        var mi = target as MethodInfo;
                        if (CanCloseResult(mi))
                        {
                            var open = OpenMethod(nameof(PostfixDispatchWithResult));
                            var closed = open.MakeGenericMethod(mi.ReturnType);
                            harmony.Patch(target, postfix: new HarmonyMethod(closed));
                            st.PostfixWithResult = closed;
                            st.PostfixHarmony = harmony;   
                            EmitOwned(owner, "[bus] install postfix(result) " + Describe(target));
                        }
                        else
                        {
                            var patchMethod = OpenMethod(nameof(PostfixDispatch));
                            harmony.Patch(target, postfix: new HarmonyMethod(patchMethod));
                            st.Postfix = patchMethod;
                            st.PostfixHarmony = harmony;   
                            EmitOwned(owner, "[bus] install postfix " + Describe(target));
                        }
                    }

                    
                    if ((hook == PatchHook.PrefixReadOnly || hook == PatchHook.ControlPrefix)
                        && st.Prefix == null)
                    {
                        var mi = target as MethodInfo;
                        bool withResult = CanCloseResult(mi);
                        string name = PrefixTrampolineName(withResult, arity);
                        var open = OpenMethod(name)
                            ?? throw new MissingMethodException("PatchBus prefix trampoline 未找到：" + name);
                        var patchMethod = withResult ? open.MakeGenericMethod(mi.ReturnType) : open;
                        harmony.Patch(target, prefix: new HarmonyMethod(patchMethod));
                        st.Prefix = patchMethod;
                        st.PrefixHarmony = harmony;    
                        
                        
                        
                        EmitOwned(owner, "[bus] install prefix(shared, first=" + hook + ") " + Describe(target));
                    }

                    
                    var sub = new PatchSubscription(target, owner, hook, priority, callback);
                    sub.Seq = seq;            
                    st.Subs.Add(sub);
                    st.Reclaimable = false;   
                    
                    
                    
                    
                    
                    var sorted = st.Subs.OrderBy(s => s.Priority).ToList();
                    st.Subs.Clear();
                    st.Subs.AddRange(sorted);
                    RebuildSnapshots(st);   
                    EmitOwned(owner, "[bus] subscribe " + owner + " " + hook + " p" + priority
                        + " scope=" + scope + " -> " + Describe(target));

                    
                    
                    
                    if (hook == PatchHook.ControlPrefix)
                    {
                        var ctl = st.Subs.Where(s => s.Hook == PatchHook.ControlPrefix && !s.Disposed)
                            .OrderBy(s => s.Priority).ToArray();
                        if (ctl.Length > 1)
                        {
                            var names = new string[ctl.Length];
                            for (int i = 0; i < ctl.Length; i++)
                                names[i] = ctl[i].Owner + "@p" + ctl[i].Priority;
                            EmitOwned(owner, "[bus] ControlPrefix multi-owner(" + ctl.Length + "): "
                                + string.Join(" / ", names) + " -> " + Describe(target)
                                + " ｜ veto=任一即 veto；Args/Result=priority 最大者胜；单 owner 行为不变");
                        }
                    }

                    return sub;
                }
                catch
                {
                    
                    
                    
                    
                    
                    
                    if (grantedHere && !HasLiveControlOf(st, owner))
                    {
                        st.ControlExclusiveOwner = null;
                        st.ControlExclusiveSeq = 0;
                        st.ControlExclusivePriority = 0;
                    }
                    
                    if (created && st.Subs.Count == 0
                        && st.Postfix == null && st.PostfixWithResult == null && st.Prefix == null)
                    {
                        States.Remove(target);
                        PublishStates();      
                    }
                    throw;
                }
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        















        private static bool ArbitrateControlExclusive(TargetState st, MethodBase target,
            string owner, int priority, bool exclusive, int seq)
        {
            string holder = st.ControlExclusiveOwner;
            
            if (holder == owner) return false;

            
            PatchSubscription earliestOther = null;
            for (int i = 0; i < st.Subs.Count; i++)
            {
                PatchSubscription s = st.Subs[i];
                if (s.Disposed || s.Hook != PatchHook.ControlPrefix) continue;
                if (s.Owner == owner) continue;
                if (earliestOther == null || s.Seq < earliestOther.Seq) earliestOther = s;
            }
            bool othersLive = earliestOther != null;

            
            if (holder != null)
            {
                DenyExclusive(target, owner, priority, exclusive, seq,
                    holder, st.ControlExclusiveSeq, st.ControlExclusivePriority,
                    "held", "");
            }
            
            if (exclusive && othersLive)
            {
                DenyExclusive(target, owner, priority, exclusive, seq,
                    earliestOther.Owner, earliestOther.Seq, earliestOther.Priority,
                    "others-present", "（该目标已有别的 owner 的活 ControlPrefix 订阅）");
            }
            
            if (!exclusive) return false;       

            st.ControlExclusiveOwner = owner;
            st.ControlExclusiveSeq = seq;
            st.ControlExclusivePriority = priority;
            EmitOwned(owner, "[bus] exclusive claim ControlPrefix owner=" + owner
                + " priority=" + priority + " seq=" + seq + " -> " + Describe(target)
                + " ｜ 此后该目标只接受该 owner 的 ControlPrefix（其它 owner 订阅会被明确拒绝）；"
                + "该 owner 全部退订后自动解除");
            return true;
        }

        








        private static void DenyExclusive(MethodBase target, string requester, int priority,
            bool exclusive, int seq, string holder, int holderSeq, int holderPriority,
            string reason, string note)
        {
            string line = "[bus] exclusive denied reason=" + reason
                + " holder=" + holder + " priority=" + holderPriority + " seq=" + holderSeq
                + " requester=" + requester + " priority=" + priority + " seq=" + seq
                + " exclusive=" + (exclusive ? "true" : "false")
                + " -> " + Describe(target)
                + " ｜ 后到者一律拒绝：本次未装任何 detour、未登记订阅"
                + (string.IsNullOrEmpty(note) ? "" : note);
            EmitOwned(requester, line);
            throw new PatchBusOwnerConflictException(target, PatchHook.ControlPrefix,
                holder, holderSeq, requester, seq, priority, exclusive,
                line + " ｜ 处置：①换一个目标；②改为非独占订阅（去掉 exclusive）；"
                + "③先让 holder 退订（它全部退订后独占自动解除）");
        }

        
        private static bool HasLiveControlOf(TargetState st, string owner)
        {
            for (int i = 0; i < st.Subs.Count; i++)
            {
                PatchSubscription s = st.Subs[i];
                if (!s.Disposed && s.Hook == PatchHook.ControlPrefix && s.Owner == owner) return true;
            }
            return false;
        }

        internal static void Unsubscribe(PatchSubscription sub)
        {
            if (sub == null) return;
            lock (Gate)
            {
                TargetState st;
                if (!States.TryGetValue(sub.Target, out st)) return;
                st.Subs.Remove(sub);
                RebuildSnapshots(st);   
                EmitOwned(sub.Owner, "[bus] unsubscribe " + sub.Owner + " -> " + Describe(sub.Target));
                
                
                
                
                
                if (st.ControlExclusiveOwner != null && sub.Hook == PatchHook.ControlPrefix
                    && sub.Owner == st.ControlExclusiveOwner && !HasLiveControlOf(st, sub.Owner))
                {
                    string releaser = st.ControlExclusiveOwner;
                    st.ControlExclusiveOwner = null;
                    st.ControlExclusiveSeq = 0;
                    st.ControlExclusivePriority = 0;
                    EmitOwned(releaser, "[bus] exclusive release ControlPrefix owner=" + releaser
                        + " -> " + Describe(sub.Target)
                        + " ｜ 该 owner 已无活的 ControlPrefix 订阅 ⇒ 独占解除，其它 owner 可以再订阅");
                }
                
                
                
                
                st.Reclaimable = !HasLiveSubs(st);
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private static bool HasLiveSubs(TargetState st)
        {
            for (int i = 0; i < st.Subs.Count; i++)
            {
                if (!st.Subs[i].Disposed) return true;
            }
            return false;
        }

        



















        public static int Sweep()
        {
            int reclaimed = 0;
            int kept = 0;
            var lines = new List<string>();
            lock (Gate)
            {
                List<MethodBase> gone = null;
                foreach (var kv in States)
                {
                    TargetState st = kv.Value;
                    if (HasLiveSubs(st)) continue;      
                    st.Reclaimable = true;
                    bool ok = true;
                    ok &= UnpatchSlot(st.PrefixHarmony, kv.Key, st.Prefix);
                    ok &= UnpatchSlot(st.PostfixHarmony, kv.Key, st.Postfix);
                    ok &= UnpatchSlot(st.PostfixHarmony, kv.Key, st.PostfixWithResult);
                    if (!ok)
                    {
                        kept++;
                        lines.Add("[bus] sweep keep " + Describe(kv.Key)
                            + "（已零活订阅，但 Unpatch 后仍能在 Harmony 里查到我们的补丁 ⇒ 留在 States；"
                            + "detour 继续存在，下次 Sweep 再试）");
                        continue;
                    }
                    st.Prefix = null;
                    st.Postfix = null;
                    st.PostfixWithResult = null;
                    st.PrefixHarmony = null;
                    st.PostfixHarmony = null;
                    PurgeOnceKeysFor(kv.Key);           
                    if (gone == null) gone = new List<MethodBase>();
                    gone.Add(kv.Key);
                    reclaimed++;
                    lines.Add("[bus] sweep unpatch " + Describe(kv.Key)
                        + "（零活订阅 ⇒ 已卸 detour 并从 States 移除；该目标名下的一次性 key 已清）");
                }
                if (gone != null)
                {
                    for (int i = 0; i < gone.Count; i++) States.Remove(gone[i]);
                    PublishStates();                    
                }
            }
            for (int i = 0; i < lines.Count; i++) Emit(lines[i]);
            if (reclaimed > 0 || kept > 0)
            {
                Emit("[bus] sweep done: reclaimed=" + reclaimed + " kept=" + kept
                    + "（reclaimed = 已卸 detour + 已移出 States；kept = 卸不掉、留在 States）");
            }
            return reclaimed;
        }

        









        private static bool UnpatchSlot(Harmony harmony, MethodBase target, MethodInfo patchMethod)
        {
            if (patchMethod == null) return true;          
            if (harmony == null) return false;             
            try
            {
                harmony.Unpatch(target, patchMethod);
                Patches info = Harmony.GetPatchInfo(target);   
                if (info == null) return true;
                if (ContainsPatch(info.Prefixes, patchMethod)) return false;
                if (ContainsPatch(info.Postfixes, patchMethod)) return false;
                return true;
            }
            catch
            {
                
                return false;
            }
        }

        private static bool ContainsPatch(System.Collections.Generic.IEnumerable<Patch> list, MethodInfo m)
        {
            if (list == null) return false;
            foreach (var p in list)
            {
                if (p != null && ReferenceEquals(p.PatchMethod, m)) return true;
            }
            return false;
        }

        
        
        

        














        private static void RebuildSnapshots(TargetState st)
        {
            st.SnapPostfix = BuildSnapshot(st.Subs, PatchHook.Postfix);
            st.SnapReadOnly = BuildSnapshot(st.Subs, PatchHook.PrefixReadOnly);
            st.SnapControl = BuildSnapshot(st.Subs, PatchHook.ControlPrefix);
            st.HasControl = st.SnapControl.Length > 0;
        }

        private static PatchSubscription[] BuildSnapshot(List<PatchSubscription> subs, PatchHook hook)
        {
            int n = 0;
            for (int i = 0; i < subs.Count; i++)
            {
                if (subs[i].Hook == hook && !subs[i].Disposed) n++;
            }
            if (n == 0) return Empty;

            var arr = new PatchSubscription[n];
            int k = 0;
            for (int i = 0; i < subs.Count; i++)
            {
                if (subs[i].Hook == hook && !subs[i].Disposed) arr[k++] = subs[i];
            }

            
            for (int i = 1; i < arr.Length; i++)
            {
                var key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j].Priority > key.Priority)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return arr;
        }

        public static string DumpMatrix()
        {
            lock (Gate)
            {
                var sb = new StringBuilder();
                
                
                sb.AppendLine("[bus] api=" + ApiVersion + " maxArgsArity=" + MaxArity);
                sb.AppendLine("[bus] targets=" + States.Count);
                foreach (var kv in States)
                {
                    var st = kv.Value;
                    
                    
                    
                    
                    var controls = st.Subs.Where(s => s.Hook == PatchHook.ControlPrefix && !s.Disposed)
                        .OrderBy(s => s.Priority).ToArray();
                    int arity = SafeArity(st.Target);
                    sb.AppendLine("  " + Describe(st.Target)
                        + " prefix=" + (st.Prefix == null ? "no" : "yes")
                        + " postfix=" + (st.Postfix != null ? "yes" : (st.PostfixWithResult != null ? "yes(result)" : "no"))
                        + " subs=" + st.Subs.Count
                        + " arity=" + arity
                        + " argsRW=" + (arity >= 1 && arity <= MaxArity ? "ref" : "no")
                        + " controlOwner=" + (controls.Length == 0 ? "-"
                            
                            
                            
                            
                            : string.Join(",", controls.Select(s => s.Owner))));
                    foreach (var s in st.Subs)
                        
                        
                        sb.AppendLine("    - " + s.Owner + " " + s.Hook
                            + " p" + s.Priority);
                }
                return sb.ToString();
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        

        




        private struct PrefixOutcome
        {
            public bool RunOriginal;
            public object[] WrittenArgs;
            public object Result;
            public bool ResultWritten;
        }

        
        
        
        
        

        




        private static PrefixOutcome RunPrefixStage(object instance, object[] args, object result,
            MethodBase target)
        {
            object current = result;
            object[] writtenArgs;
            bool resultWritten;
            bool runOriginal = RunPrefix(target, instance, args, ref current,
                out writtenArgs, out resultWritten);
            return new PrefixOutcome
            {
                RunOriginal = runOriginal,
                WrittenArgs = writtenArgs,
                Result = current,
                ResultWritten = resultWritten
            };
        }

        private static void PostfixDispatch(object __instance, object[] __args, MethodBase __originalMethod)
        {
            var none = default(CallCapture);
            Dispatch(PatchHook.Postfix, __originalMethod, __instance, __args, null, ref none, false);
        }

        



        private static void PostfixDispatchWithResult<T>(object __instance, object[] __args,
            MethodBase __originalMethod, ref T __result)
        {
            object result = __result;
            var capture = new CallCapture { Result = result };
            Dispatch(PatchHook.Postfix, __originalMethod, __instance, __args, result, ref capture, true);
            if (!capture.ResultWritten) return;
            if (capture.Result is T typed)
            {
                __result = typed;
            }
            else
            {
                EmitOnceFor(__originalMethod, "postfixResult:" + Describe(__originalMethod),
                    "[bus] __result 写回被拒绝（类型不符）on " + Describe(__originalMethod)
                    + "：写入值 " + TypeName(capture.Result) + " 不能赋给 " + typeof(T).Name);
            }
        }

        
        

        private static bool PrefixDispatch(object __instance, object[] __args, MethodBase __originalMethod)
        {
            return RunPrefixStage(__instance, __args, null, __originalMethod).RunOriginal;
        }

        private static bool PrefixDispatch1(object __instance, ref object __0, MethodBase __originalMethod)
        {
            var o = RunPrefixStage(__instance, new object[] { __0 }, null, __originalMethod);
            if (o.WrittenArgs != null) __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
            return o.RunOriginal;
        }

        private static bool PrefixDispatch2(object __instance, ref object __0, ref object __1,
            MethodBase __originalMethod)
        {
            var o = RunPrefixStage(__instance, new object[] { __0, __1 }, null, __originalMethod);
            if (o.WrittenArgs != null)
            {
                __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
                __1 = CoerceArg(__originalMethod, 1, o.WrittenArgs[1], __1);
            }
            return o.RunOriginal;
        }

        private static bool PrefixDispatch3(object __instance, ref object __0, ref object __1, ref object __2,
            MethodBase __originalMethod)
        {
            var o = RunPrefixStage(__instance, new object[] { __0, __1, __2 }, null, __originalMethod);
            if (o.WrittenArgs != null)
            {
                __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
                __1 = CoerceArg(__originalMethod, 1, o.WrittenArgs[1], __1);
                __2 = CoerceArg(__originalMethod, 2, o.WrittenArgs[2], __2);
            }
            return o.RunOriginal;
        }

        private static bool PrefixDispatch4(object __instance, ref object __0, ref object __1, ref object __2,
            ref object __3, MethodBase __originalMethod)
        {
            var o = RunPrefixStage(__instance, new object[] { __0, __1, __2, __3 }, null, __originalMethod);
            if (o.WrittenArgs != null)
            {
                __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
                __1 = CoerceArg(__originalMethod, 1, o.WrittenArgs[1], __1);
                __2 = CoerceArg(__originalMethod, 2, o.WrittenArgs[2], __2);
                __3 = CoerceArg(__originalMethod, 3, o.WrittenArgs[3], __3);
            }
            return o.RunOriginal;
        }

        
        
        

        private static bool PrefixDispatchWithResult<T>(object __instance, object[] __args,
            MethodBase __originalMethod, ref T __result)
        {
            var o = RunPrefixStage(__instance, __args, __result, __originalMethod);
            if (!o.RunOriginal) ApplyPrefixResult(__originalMethod, o.Result, o.ResultWritten, ref __result);
            return o.RunOriginal;
        }

        private static bool PrefixDispatchWithResult1<T>(object __instance, ref object __0,
            MethodBase __originalMethod, ref T __result)
        {
            var o = RunPrefixStage(__instance, new object[] { __0 }, __result, __originalMethod);
            if (o.WrittenArgs != null) __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
            if (!o.RunOriginal) ApplyPrefixResult(__originalMethod, o.Result, o.ResultWritten, ref __result);
            return o.RunOriginal;
        }

        private static bool PrefixDispatchWithResult2<T>(object __instance, ref object __0, ref object __1,
            MethodBase __originalMethod, ref T __result)
        {
            var o = RunPrefixStage(__instance, new object[] { __0, __1 }, __result, __originalMethod);
            if (o.WrittenArgs != null)
            {
                __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
                __1 = CoerceArg(__originalMethod, 1, o.WrittenArgs[1], __1);
            }
            if (!o.RunOriginal) ApplyPrefixResult(__originalMethod, o.Result, o.ResultWritten, ref __result);
            return o.RunOriginal;
        }

        private static bool PrefixDispatchWithResult3<T>(object __instance, ref object __0, ref object __1,
            ref object __2, MethodBase __originalMethod, ref T __result)
        {
            var o = RunPrefixStage(__instance, new object[] { __0, __1, __2 }, __result, __originalMethod);
            if (o.WrittenArgs != null)
            {
                __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
                __1 = CoerceArg(__originalMethod, 1, o.WrittenArgs[1], __1);
                __2 = CoerceArg(__originalMethod, 2, o.WrittenArgs[2], __2);
            }
            if (!o.RunOriginal) ApplyPrefixResult(__originalMethod, o.Result, o.ResultWritten, ref __result);
            return o.RunOriginal;
        }

        private static bool PrefixDispatchWithResult4<T>(object __instance, ref object __0, ref object __1,
            ref object __2, ref object __3, MethodBase __originalMethod, ref T __result)
        {
            var o = RunPrefixStage(__instance, new object[] { __0, __1, __2, __3 }, __result, __originalMethod);
            if (o.WrittenArgs != null)
            {
                __0 = CoerceArg(__originalMethod, 0, o.WrittenArgs[0], __0);
                __1 = CoerceArg(__originalMethod, 1, o.WrittenArgs[1], __1);
                __2 = CoerceArg(__originalMethod, 2, o.WrittenArgs[2], __2);
                __3 = CoerceArg(__originalMethod, 3, o.WrittenArgs[3], __3);
            }
            if (!o.RunOriginal) ApplyPrefixResult(__originalMethod, o.Result, o.ResultWritten, ref __result);
            return o.RunOriginal;
        }

        
        
        

        







        private static bool RunPrefix(MethodBase target, object instance, object[] args, ref object result,
            out object[] writtenArgs, out bool resultWritten)
        {
            writtenArgs = null;
            resultWritten = false;
            bool hasControl = HasControlSubscription(target);
            
            
            
            object[] controlArgs = hasControl
                ? (object[])(args ?? Array.Empty<object>()).Clone()
                : null;

            var none = default(CallCapture);
            Dispatch(PatchHook.PrefixReadOnly, target, instance, args, result, ref none, false);

            if (!hasControl) return true;

            var capture = new CallCapture { Result = result };
            Dispatch(PatchHook.ControlPrefix, target, instance, controlArgs, result, ref capture, true);
            if (capture.ResultWritten)
            {
                result = capture.Result;
                resultWritten = true;
            }
            writtenArgs = controlArgs;
            return !capture.Skip;
        }

        private static void ApplyPrefixResult<T>(MethodBase target, object result, bool resultWritten,
            ref T __result)
        {
            if (!resultWritten) return;
            if (result is T typed)
            {
                __result = typed;
            }
            else
            {
                EmitOnceFor(target, "prefixResult:" + Describe(target),
                    "[bus] prefix __result 写回被拒绝（类型不符）on " + Describe(target)
                    + "：写入值 " + TypeName(result) + " 不能赋给 " + typeof(T).Name);
            }
        }

        
        private static object CoerceArg(MethodBase target, int index, object value, object original)
        {
            try
            {
                var ps = target == null ? null : target.GetParameters();
                if (ps == null || index < 0 || index >= ps.Length) return original;
                var pt = ps[index].ParameterType;
                var under = Nullable.GetUnderlyingType(pt) ?? pt;
                if (value == null)
                {
                    if (under.IsValueType)
                    {
                        EmitOnceFor(target, "argNull:" + Describe(target) + ":" + index,
                            "[bus] 参数写回被拒绝（值类型不可为 null）#" + index + " on "
                            + Describe(target) + "：" + pt.Name);
                        return original;
                    }
                    return null;
                }
                if (!under.IsInstanceOfType(value))
                {
                    EmitOnceFor(target, "argType:" + Describe(target) + ":" + index,
                        "[bus] 参数写回被拒绝（类型不符）#" + index + " on " + Describe(target) + "："
                        + value.GetType().Name + " 不能赋给 " + pt.Name);
                    return original;
                }
                return value;
            }
            catch (Exception e)
            {
                EmitOnceFor(target, "argEx:" + Describe(target) + ":" + index,
                    "[bus] 参数写回异常 #" + index + " on " + Describe(target) + "：" + e.GetType().Name);
                return original;
            }
        }

        

















        private static void Dispatch(PatchHook hook, MethodBase target, object instance, object[] args,
            object result, ref CallCapture capture, bool collect)
        {
            PatchSubscription[] snapshot = Empty;
            WatchFlag watch = null;
            ArgWatch aw = default(ArgWatch);
            TargetState st;
            if (target != null && StatesView.TryGetValue(target, out st))
            {
                
                snapshot = hook == PatchHook.Postfix ? st.SnapPostfix
                    : (hook == PatchHook.PrefixReadOnly ? st.SnapReadOnly : st.SnapControl);
                
                
                
                
                
                watch = hook == PatchHook.PrefixReadOnly ? st.WatchReadOnly
                    : (hook == PatchHook.Postfix ? st.WatchPostfix : null);
            }
            
            
            
            if (snapshot.Length == 0) return;
            
            
            
            bool watching = watch != null && watch.On;
            if (watching) aw = ArgWatch.Capture(args);

            foreach (var sub in snapshot)
            {
                try
                {
                    var ctx = new PatchContext
                    {
                        Instance = instance,
                        Args = args,
                        Result = result,
                        Owner = sub.Owner,
                        Hook = sub.Hook,
                        Skip = false
                    };
                    sub.Callback(ctx);
                    
                    
                    if (watching)
                        watching = DiagnoseDiscardedWrites(hook, target, sub, aw, args, result, ctx, collect, watch);
                    if (collect)
                    {
                        
                        if (!ReferenceEquals(ctx.Result, result))
                        {
                            result = ctx.Result;
                            capture.Result = ctx.Result;
                            capture.ResultWritten = true;
                        }
                        if (ctx.Skip)
                        {
                            capture.Skip = true;
                            
                            
                            
                            NoteVeto(sub, target, snapshot.Length);
                        }
                    }
                }
                catch (Exception e)
                {
                    
                    
                    
                    
                    
                    if (!sub.ThrewWarned)
                    {
                        sub.ThrewWarned = true;
                        EmitOwned(sub.Owner, "[bus] subscriber " + sub.Owner + " threw " + e.GetType().Name
                            + " on " + Describe(sub.Target) + ": " + e.Message);
                    }
                }
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        




        private static void NoteVeto(PatchSubscription sub, MethodBase target, int ownersOnTarget)
        {
            int n = System.Threading.Interlocked.Increment(ref sub.VetoCount);
            
            if ((n & (n - 1)) != 0) return;
            EmitOwned(sub.Owner, "[bus] veto owner=" + sub.Owner
                + " priority=" + sub.Priority + " hook=" + sub.Hook + " n=" + n
                + " -> " + Describe(target)
                + " ｜ 本次调用跳过原方法（veto=任一为真；该目标现有 " + ownersOnTarget
                + " 个活的 ControlPrefix 订阅）"
                + (n > 1 ? "；同类 veto 已达 " + n + " 次，此后按 2 的幂重报" : ""));
        }

        










        private struct ArgWatch
        {
            
            public int Count;
            public object A0, A1, A2, A3;
            
            public object[] Deep;

            public static ArgWatch Capture(object[] args)
            {
                var w = new ArgWatch { Count = args == null ? -1 : args.Length };
                if (args == null) return w;
                if (args.Length <= MaxArity)
                {
                    if (args.Length > 0) w.A0 = args[0];
                    if (args.Length > 1) w.A1 = args[1];
                    if (args.Length > 2) w.A2 = args[2];
                    if (args.Length > 3) w.A3 = args[3];
                }
                else
                {
                    w.Deep = (object[])args.Clone();
                }
                return w;
            }

            
















            public string Diff(object[] ctxArgs, object[] original)
            {
                if (Count < 0) return null;
                if (!ReferenceEquals(ctxArgs, original))
                {
                    
                    
                    if (SameShallowContent(ctxArgs, original)) return null;
                    return "替换整个 Args 数组(" + (ctxArgs == null ? "null" : ctxArgs.Length + " 项") + ")";
                }
                if (original == null || original.Length == 0) return null;

                int hits = 0, first = -1;
                if (Deep != null)
                {
                    int n = Deep.Length < original.Length ? Deep.Length : original.Length;
                    for (int i = 0; i < n; i++)
                    {
                        if (ReferenceEquals(Deep[i], original[i])) continue;
                        hits++;
                        if (first < 0) first = i;
                    }
                }
                else
                {
                    int n = original.Length;
                    if (n > 0 && !ReferenceEquals(A0, original[0])) { hits++; first = 0; }
                    if (n > 1 && !ReferenceEquals(A1, original[1])) { hits++; if (first < 0) first = 1; }
                    if (n > 2 && !ReferenceEquals(A2, original[2])) { hits++; if (first < 0) first = 2; }
                    if (n > 3 && !ReferenceEquals(A3, original[3])) { hits++; if (first < 0) first = 3; }
                }
                if (hits == 0) return null;
                return hits == 1 ? "Args[" + first + "]" : "Args[共 " + hits + " 项，首个 #" + first + "]";
            }

            













            private static bool SameShallowContent(object[] a, object[] b)
            {
                if (ReferenceEquals(a, b)) return true;
                if (a == null || b == null) return false;                  
                if (a.Length != b.Length) return false;                    
                for (int i = 0; i < a.Length; i++)
                {
                    if (!ReferenceEquals(a[i], b[i])) return false;          
                }
                return true;
            }
        }

        
















        private static bool DiagnoseDiscardedWrites(PatchHook hook, MethodBase target, PatchSubscription sub,
            ArgWatch aw, object[] args, object entryResult, PatchContext ctx, bool resultWritable,
            WatchFlag watch)
        {
            var caps = CapsOf(hook);
            
            
            
            
            
            string argsHit = caps.WriteArgs ? null : aw.Diff(ctx.Args, args);
            bool skipHit = !caps.Veto && ctx.Skip;
            
            
            
            
            bool resultHit = !resultWritable && !ReferenceEquals(ctx.Result, entryResult);
            if (argsHit == null && !skipHit && !resultHit) return true;

            var sb = new StringBuilder();
            if (argsHit != null) sb.Append(argsHit);
            if (skipHit)
            {
                if (sb.Length > 0) sb.Append(", ");
                sb.Append("Skip=true");
            }
            if (resultHit)
            {
                if (sb.Length > 0) sb.Append(", ");
                
                
                
                
                sb.Append(caps.WriteResult
                    ? "Result（该目标无返回值/不可闭合 ⇒ 物理上写不回去）"
                    : "Result");
            }

            EmitOwned(sub.Owner, "[bus] 写回被丢弃（只读槽）owner=" + sub.Owner + " 槽位=" + hook + " -> " + Describe(target)
                + " ｜ 命中项：" + sb.ToString()
                + " ｜ 该槽位不支持这些写回（查 PatchBus.CanWriteArgs / CanVeto / CanWriteResult），写入被忽略"
                + " ｜ 行为不变：仍然丢弃；此（槽位 × 目标）只报这一次");

            
            
            watch.On = false;
            return false;
        }

        





        private static bool HasControlSubscription(MethodBase target)
        {
            if (target == null) return false;
            TargetState st;
            return StatesView.TryGetValue(target, out st) && st.HasControl;
        }

        
        
        

        private static MethodInfo OpenMethod(string name)
        {
            return typeof(PatchBus).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic);
        }

        




        private static string PrefixTrampolineName(bool withResult, int arity)
        {
            bool indexed = arity >= 1 && arity <= MaxArity;
            if (!withResult) return indexed ? "PrefixDispatch" + arity : nameof(PrefixDispatch);
            return indexed ? "PrefixDispatchWithResult" + arity : nameof(PrefixDispatchWithResult);
        }

        
        private static bool CanCloseResult(MethodInfo mi)
        {
            if (mi == null) return false;
            if (mi.ContainsGenericParameters) return false;
            var rt = mi.ReturnType;
            if (rt == null || rt == typeof(void)) return false;
            if (rt.IsByRef || rt.IsPointer || rt.ContainsGenericParameters) return false;
            return true;
        }

        private static int SafeArity(MethodBase target)
        {
            try { return target == null ? 0 : target.GetParameters().Length; }
            catch { return 0; }
        }

        
        
        
        

        

















        private static string Describe(MethodBase m)
        {
            if (m == null) return "<null>";
            string name;
            if (m.DeclaringType == null)
            {
                name = m.Name;
            }
            else
            {
                
                try { name = ShortTypeName(m.DeclaringType) + "." + m.Name; }
                catch { name = m.DeclaringType.Name + "." + m.Name; }
            }
            return name + "(" + DescribeParams(m) + ")";
        }

        


        private static string DescribeParams(MethodBase m)
        {
            try
            {
                var ps = m.GetParameters();
                if (ps == null || ps.Length == 0) return "";
                var sb = new StringBuilder();
                for (int i = 0; i < ps.Length; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append(ShortTypeName(ps[i].ParameterType));
                }
                return sb.ToString();
            }
            catch
            {
                return "?";
            }
        }

        
        private static string ShortTypeName(Type t)
        {
            if (t == null) return "?";
            if (t.IsByRef) return "ref " + ShortTypeName(t.GetElementType());
            if (t.IsArray) return ShortTypeName(t.GetElementType()) + "[]";
            if (t.IsGenericType)
            {
                string n = t.Name;
                int tick = n.IndexOf('`');
                if (tick >= 0) n = n.Substring(0, tick);
                var ga = t.GetGenericArguments();
                var sb = new StringBuilder(n);
                sb.Append("<");
                for (int i = 0; i < ga.Length; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append(ShortTypeName(ga[i]));
                }
                sb.Append(">");
                return sb.ToString();
            }
            return t.Name;
        }

        private static string TypeName(object value)
        {
            return value == null ? "<null>" : value.GetType().Name;
        }

        




        private static void Emit(string line) { EmitOwned(null, line); }

        










        internal static void EmitLine(string line) { Emit(line); }

        









        private static void EmitOwned(string owner, string line)
        {
            Action<string> target = null;
            bool buffered = false;
            lock (Gate)
            {
                OwnerSink best = null;
                if (owner != null && _ownerSinks.Count > 0)
                {
                    for (int i = 0; i < _ownerSinks.Count; i++)
                    {
                        OwnerSink s = _ownerSinks[i];
                        if (!OwnerPrefixMatches(s.Prefix, owner)) continue;
                        
                        if (best == null || s.Prefix.Length > best.Prefix.Length) best = s;
                    }
                }
                if (best != null)
                {
                    target = best.Sink;
                }
                else
                {
                    Action<string> def = _sink;
                    if (def != null)
                    {
                        target = def;
                    }
                    else if (!_preSinkClosed)
                    {
                        
                        
                        if (_preSinkBuffer.Count < PreSinkBufferLimit)
                            _preSinkBuffer.Add(new KeyValuePair<string, string>(owner, line));
                        else
                            _preSinkDropped++;
                        buffered = true;
                    }
                }
            }
            if (buffered || target == null) return;
            try { target(line); } catch { }
        }

        



        private static bool OwnerPrefixMatches(string prefix, string owner)
        {
            if (prefix == null || owner == null) return false;
            if (owner.Length < prefix.Length) return false;
            if (string.CompareOrdinal(owner, 0, prefix, 0, prefix.Length) != 0) return false;
            if (owner.Length == prefix.Length) return true;
            return owner[prefix.Length] == '.' || prefix[prefix.Length - 1] == '.';
        }

        












        private static void EmitOnce(string key, string line)
        {
            bool announceCap;
            int limit;
            if (!TryRegisterOnce(key, out announceCap, out limit)) return;
            Emit(line);
            if (announceCap) EmitOnceCapNotice(limit);
        }

        







        private static void EmitOnceFor(MethodBase target, string key, string line)
        {
            bool announceCap;
            int limit;
            if (!TryRegisterOnce(key, out announceCap, out limit)) return;
            if (target != null)
            {
                lock (Gate)
                {
                    List<string> keys;
                    if (!OnceKeysByTarget.TryGetValue(target, out keys))
                    {
                        keys = new List<string>();
                        OnceKeysByTarget[target] = keys;
                    }
                    if (!keys.Contains(key)) keys.Add(key);
                }
            }
            Emit(line);
            if (announceCap) EmitOnceCapNotice(limit);
        }

        



        private static bool TryRegisterOnce(string key, out bool announceCap, out int limit)
        {
            bool emit;
            announceCap = false;
            lock (Gate)
            {
                limit = _onceKeysLimit;
                if (OnceKeys.Contains(key))
                {
                    
                    emit = false;
                }
                else if (OnceKeys.Count < limit)
                {
                    
                    OnceKeys.Add(key);
                    emit = true;
                }
                else
                {
                    
                    emit = true;
                    if (!_onceKeysSaturated)
                    {
                        _onceKeysSaturated = true;
                        announceCap = true;
                    }
                }
            }
            return emit;
        }

        
        private static void EmitOnceCapNotice(int limit)
        {
            
            Emit("[bus] OnceKeys 达上限 " + limit + "，后续不再去重"
                + "（已登记的 key 仍按一次性处理；新 key 每次出现都会记一行）"
                + " ｜ 此说明只报这一次；要恢复去重请提高 OnceKeysLimit（反射写 "
                + "PatchBus._onceKeysLimit）或重启会话");
        }

        












        private static void PurgeOnceKeysFor(MethodBase target)
        {
            if (target == null) return;
            List<string> keys;
            if (!OnceKeysByTarget.TryGetValue(target, out keys)) return;
            for (int i = 0; i < keys.Count; i++) OnceKeys.Remove(keys[i]);
            OnceKeysByTarget.Remove(target);
        }
    }
}
