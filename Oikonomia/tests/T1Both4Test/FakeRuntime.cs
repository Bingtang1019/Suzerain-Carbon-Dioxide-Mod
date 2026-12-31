


















using System;
using System.Collections.Generic;

namespace Il2CppSystem.Collections.Generic
{
    



    public class List<T>
    {
        private readonly System.Collections.Generic.List<T> _inner = new System.Collections.Generic.List<T>();

        public void Add(T item) { _inner.Add(item); }
        public T get_Item(int index) { return _inner[index]; }
        
        public int Count { get { return _inner.Count; } }
        public void RemoveAt(int index) { _inner.RemoveAt(index); }
        public void Clear() { _inner.Clear(); }

        
        public System.Collections.Generic.List<T> Snapshot() { return new System.Collections.Generic.List<T>(_inner); }
    }
}



public struct Choice
{
    public string NodeId { get; set; }
    public string MenuText { get; set; }
    public int Index { get; set; }
}

public class FlowNodeData
{
    public struct FlowPosition { public float x; public float y; }

    public class FlowOutputPin
    {
        public Il2CppSystem.Collections.Generic.List<string> NextNodeIds { get; set; }
    }

    public string Id { get; set; }
    public string Parent { get; set; }
    public string Text { get; set; }
    public FlowPosition Position { get; set; }
    public Il2CppSystem.Collections.Generic.List<FlowOutputPin> OutputPins { get; set; }
}

public class FlowDialogueFragmentData : FlowNodeData
{
    public string MenuText { get; set; }
    public string Speaker { get; set; }
}









public class FlowNodeDataProxy : FlowNodeData
{
    public FlowNodeData Target;

    public T TryCast<T>() where T : class { return Target as T; }

    public T Cast<T>() where T : class
    {
        var t = Target as T;
        if (t == null) throw new InvalidCastException("proxy 不能转成 " + typeof(T).Name);
        return t;
    }
}

public class FlowInstructionData : FlowNodeData
{
    public string DisplayName { get; set; }
    public string Expression { get; set; }
}


public static class VeinsLua
{
    public static readonly Dictionary<string, bool> Vars = new Dictionary<string, bool>(StringComparer.Ordinal);

    public static void Reset() { Vars.Clear(); }

    public static bool Run(string expr)
    {
        if (string.IsNullOrEmpty(expr)) return false;
        int eq = expr.IndexOf('=');
        if (eq <= 0) return false;
        string key = expr.Substring(0, eq).Trim();
        string val = expr.Substring(eq + 1).Trim();
        if (key.Length == 0) return false;
        bool v;
        if (string.Equals(val, "true", StringComparison.OrdinalIgnoreCase)) v = true;
        else if (string.Equals(val, "false", StringComparison.OrdinalIgnoreCase)) v = false;
        else return false;
        bool old;
        Vars.TryGetValue(key, out old);
        Vars[key] = v;
        return true;
    }

    public static bool Get(string key)
    {
        bool v;
        return Vars.TryGetValue(key, out v) && v;
    }
}

public class FlowRunner
{
    
    public class GatheredChoices
    {
        public Il2CppSystem.Collections.Generic.List<Choice> Choices { get; set; }
        public Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<string>> InstructionPaths { get; set; }
        public Il2CppSystem.Collections.Generic.List<FlowNodeData.FlowPosition> _positions { get; set; }

        public int Count { get { return Choices == null ? 0 : Choices.Count; } }

        public GatheredChoices()
        {
            Choices = new Il2CppSystem.Collections.Generic.List<Choice>();
            InstructionPaths = new Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<string>>();
            _positions = new Il2CppSystem.Collections.Generic.List<FlowNodeData.FlowPosition>();
        }

        




        public virtual void Add(FlowDialogueFragmentData fragment, string label,
            Il2CppSystem.Collections.Generic.List<string> crossed)
        {
            if (fragment == null) throw new ArgumentNullException("fragment");
            var c = new Choice { NodeId = fragment.Id, MenuText = label, Index = Choices.Count };
            Choices.Add(c);
            InstructionPaths.Add(crossed);
            _positions.Add(fragment.Position);
        }
    }

    public GatheredChoices _pendingChoices { get; set; }
    public bool _isRunning { get; set; } = true;

    
    
    public int LastClick;
    public string LastClickWhy;

    










    public void ChooseOption(int index)
    {
        LastClick = 0; LastClickWhy = null;
        try
        {
            if (!_isRunning) { LastClick = 2; LastClickWhy = "_isRunning=false"; return; }
            if (_pendingChoices == null) { LastClick = 2; LastClickWhy = "_pendingChoices=null"; return; }
            if (index < 0) { LastClick = 1; LastClickWhy = "index<0（静默 ret）"; return; }
            var g = _pendingChoices;
            if (index >= g.Choices.Count) { LastClick = 1; LastClickWhy = "index>=Choices.Count（静默 ret）"; return; }

            Choice choice = g.Choices.get_Item(index);
            var paths = g.InstructionPaths.get_Item(index);     
            _ = g._positions.get_Item(index);                   

            _pendingChoices = null;                             

            
            
            UnresolvedCrossed.Clear();
            if (paths != null)
                for (int i = 0; i < paths.Count; i++)
                {
                    string id = paths.get_Item(i);
                    FlowNodeData n;
                    FlowNodeData raw = (VeinsRuntimeManager.AllNodes != null
                                        && VeinsRuntimeManager.AllNodes.TryGetValue(id ?? "", out n)) ? n : null;
                    
                    var proxy = raw as FlowNodeDataProxy;
                    if (proxy != null) raw = proxy.Target;
                    var instr = raw as FlowInstructionData;
                    if (instr == null) { UnresolvedCrossed.Add(id); continue; }
                    VeinsLua.Run(instr.Expression);
                }

            
            FlowNodeData node;
            AdvancedToNodeId = (VeinsRuntimeManager.AllNodes != null
                                && VeinsRuntimeManager.AllNodes.TryGetValue(choice.NodeId ?? "", out node))
                               ? choice.NodeId : null;
            LastClickWhy = "executed index=" + index + " nodeId=" + choice.NodeId;
        }
        catch (Exception e)
        {
            LastClick = 3;
            LastClickWhy = e.GetType().Name + ": " + e.Message;
        }
    }

    public string AdvancedToNodeId { get; private set; }

    
    public readonly System.Collections.Generic.List<string> UnresolvedCrossed = new System.Collections.Generic.List<string>();
}

public static class VeinsRuntimeManager
{
    public static FlowRunner _runner { get; set; }
    public static Dictionary<string, FlowNodeData> AllNodes { get; set; }

    public static void Reset()
    {
        _runner = null;
        AllNodes = new Dictionary<string, FlowNodeData>(StringComparer.Ordinal);
    }
}


public class ConversationHandler
{
    public Il2CppSystem.Collections.Generic.List<Choice> pendingResponses { get; set; }
    public bool responsesAreShown { get; set; }
    public virtual void OnConversationResponseMenu(Il2CppSystem.Collections.Generic.List<Choice> responses)
    {
        pendingResponses = responses;     
    }
}

public class NarrationConversationHandler
{
    public void OnConversationResponseMenu(Il2CppSystem.Collections.Generic.List<Choice> responses) { }
}

public class PrologueEpilogueConversationHandler
{
    public void OnConversationResponseMenu(Il2CppSystem.Collections.Generic.List<Choice> responses) { }
}

public class IConversationHandler
{
    public virtual void OnConversationResponseMenu(Il2CppSystem.Collections.Generic.List<Choice> responses) { }
}
