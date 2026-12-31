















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

    



    public class Dictionary<TKey, TValue>
    {
        private readonly System.Collections.Generic.Dictionary<TKey, TValue> _d =
            new System.Collections.Generic.Dictionary<TKey, TValue>();

        public void Add(TKey key, TValue value)
        {
            if (_d.ContainsKey(key))
                throw new ArgumentException("An item with the same key has already been added. Key: " + key);
            _d.Add(key, value);
        }
        public bool ContainsKey(TKey key) { return _d.ContainsKey(key); }
        public TValue get_Item(TKey key) { return _d[key]; }
        public void set_Item(TKey key, TValue value) { _d[key] = value; }
        public bool Remove(TKey key) { return _d.Remove(key); }
        public int Count { get { return _d.Count; } }

        
        public System.Collections.Generic.Dictionary<TKey, TValue> Snapshot()
        {
            return new System.Collections.Generic.Dictionary<TKey, TValue>(_d);
        }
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
    public class FlowColor
    {
        public float r { get; set; }
        public float g { get; set; }
        public float b { get; set; }
    }

    
    public class FlowPosition
    {
        public float x { get; set; }
        public float y { get; set; }
    }

    public class FlowSize
    {
        public float w { get; set; }
        public float h { get; set; }
    }

    public class FlowOutputPin
    {
        public Il2CppSystem.Collections.Generic.List<string> NextNodeIds { get; set; }
    }

    public string Id { get; set; }
    public string Parent { get; set; }
    public float ZIndex { get; set; }
    public FlowColor Color { get; set; }
    public string Text { get; set; }
    public FlowPosition Position { get; set; }
    public FlowSize Size { get; set; }
    public Il2CppSystem.Collections.Generic.List<FlowOutputPin> OutputPins { get; set; }
    public bool IsStartNode { get; set; }
    public bool IsExitNode { get; set; }
}

public class FlowDialogueFragmentData : FlowNodeData
{
    public string MenuText { get; set; }
    public string StageDirections { get; set; }
    public string Speaker { get; set; }
}

public class FlowInstructionData : FlowNodeData
{
    public string DisplayName { get; set; }
    public string Expression { get; set; }
}


public static class VeinsLua
{
    
    public static readonly System.Collections.Generic.Dictionary<string, bool> Vars =
        new System.Collections.Generic.Dictionary<string, bool>(StringComparer.Ordinal);

    
    public static readonly System.Collections.Generic.List<string> Statements =
        new System.Collections.Generic.List<string>();

    
    public static readonly System.Collections.Generic.List<string> TokenStatusCalls =
        new System.Collections.Generic.List<string>();

    public static void Reset()
    {
        Vars.Clear();
        Statements.Clear();
        TokenStatusCalls.Clear();
    }

    
    public static void RunAll(string expr)
    {
        if (string.IsNullOrEmpty(expr)) return;
        var lines = expr.Replace("\r", "").Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            var s = lines[i].Trim();
            if (s.Length == 0) continue;
            if (s.StartsWith("//", StringComparison.Ordinal)) continue;
            if (s.EndsWith(";", StringComparison.Ordinal)) s = s.Substring(0, s.Length - 1).TrimEnd();
            if (s.Length == 0) continue;
            Statements.Add(s);
            RunOne(s);
        }
    }

    private static void RunOne(string s)
    {
        
        const string tok = "AddTokenStatus(";
        if (s.StartsWith(tok, StringComparison.Ordinal))
        {
            var close = s.LastIndexOf(')');
            var inner = close > 0 ? s.Substring(tok.Length, close - tok.Length) : "";
            var parts = inner.Split(',');
            if (parts.Length == 2)
            {
                TokenStatusCalls.Add(Unquote(parts[0]) + "|" + Unquote(parts[1]));
                return;
            }
        }
        
        int eq = s.IndexOf('=');
        if (eq > 0)
        {
            string key = s.Substring(0, eq).Trim();
            string val = s.Substring(eq + 1).Trim();
            if (key.Length == 0) return;
            if (string.Equals(val, "true", StringComparison.OrdinalIgnoreCase)) { Vars[key] = true; return; }
            if (string.Equals(val, "false", StringComparison.OrdinalIgnoreCase)) { Vars[key] = false; return; }
        }
        
    }

    private static string Unquote(string s)
    {
        s = s.Trim();
        if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"') return s.Substring(1, s.Length - 2);
        return s;
    }

    public static bool Get(string key)
    {
        bool v;
        return Vars.TryGetValue(key, out v) && v;
    }

    public static int CallsOf(string city, string status)
    {
        int n = 0;
        for (int i = 0; i < TokenStatusCalls.Count; i++)
            if (TokenStatusCalls[i] == city + "|" + status) n++;
        return n;
    }

    public static string FmtVars()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in Vars) { if (sb.Length > 0) sb.Append(", "); sb.Append(kv.Key).Append('=').Append(kv.Value); }
        return sb.Length == 0 ? "(空)" : sb.ToString();
    }

    public static string FmtTokenCalls()
    {
        return TokenStatusCalls.Count == 0 ? "[]" : "[" + string.Join(", ", TokenStatusCalls.ToArray()) + "]";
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
    





    public Il2CppSystem.Collections.Generic.Dictionary<string, FlowNodeData> _allNodes;

    
    public readonly System.Collections.Generic.List<string> ReverseLinksIds =
        new System.Collections.Generic.List<string>();

    




    public void AddReverseLinks(Il2CppSystem.Collections.Generic.List<FlowNodeData> newNodes)
    {
        if (newNodes == null) return;
        for (int i = 0; i < newNodes.Count; i++)
        {
            var n = newNodes.get_Item(i);
            ReverseLinksIds.Add(n == null ? "null" : n.Id);
        }
    }

    
    
    public int LastClick;
    public string LastClickWhy;
    public string AdvancedToNodeId { get; private set; }

    
    public readonly System.Collections.Generic.List<string> Walk = new System.Collections.Generic.List<string>();
    
    public readonly System.Collections.Generic.List<SpokenLine> Lines = new System.Collections.Generic.List<SpokenLine>();
    
    public readonly System.Collections.Generic.List<string> ExecutedInstructions = new System.Collections.Generic.List<string>();
    
    public string MenuReached;
    
    public readonly System.Collections.Generic.List<string> Missing = new System.Collections.Generic.List<string>();
    
    public readonly System.Collections.Generic.List<string> UnresolvedCrossed = new System.Collections.Generic.List<string>();

    public sealed class SpokenLine
    {
        public string NodeId;
        public string Speaker;
        public string Text;
    }

    








    public void ChooseOption(int index)
    {
        LastClick = 0; LastClickWhy = null;
        AdvancedToNodeId = null;
        Walk.Clear(); Lines.Clear(); ExecutedInstructions.Clear(); MenuReached = null;
        Missing.Clear(); UnresolvedCrossed.Clear();
        try
        {
            if (!_isRunning) { LastClick = 2; LastClickWhy = "_isRunning=false"; return; }
            if (_pendingChoices == null) { LastClick = 2; LastClickWhy = "_pendingChoices=null"; return; }
            if (index < 0) { LastClick = 1; LastClickWhy = "index<0（静默 ret）"; return; }
            var g = _pendingChoices;
            if (index >= g.Choices.Count) { LastClick = 1; LastClickWhy = "index>=Choices.Count（静默 ret）"; return; }

            Choice choice = g.Choices.get_Item(index);
            var paths = g.InstructionPaths.get_Item(index);     
            var pos = g._positions.get_Item(index);             

            _pendingChoices = null;                             

            if (paths != null)
            {
                for (int i = 0; i < paths.Count; i++)
                {
                    string id = paths.get_Item(i);
                    var instr = NodeOf(id) as FlowInstructionData;
                    if (instr == null) { UnresolvedCrossed.Add(id ?? "null"); continue; }
                    VeinsLua.RunAll(instr.Expression);
                }
            }

            var start = NodeOf(choice.NodeId);
            if (start == null)
            {
                Missing.Add(choice.NodeId ?? "null");
                LastClickWhy = "AllNodes 里没有 choice.NodeId=" + choice.NodeId;
                return;
            }
            AdvancedToNodeId = choice.NodeId;
            AdvanceTo(choice.NodeId);
            LastClickWhy = "executed index=" + index + " nodeId=" + choice.NodeId;
        }
        catch (Exception e)
        {
            LastClick = 3;
            LastClickWhy = e.GetType().Name + ": " + e.Message;
        }
    }

    private static FlowNodeData NodeOf(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (VeinsRuntimeManager.AllNodes == null) return null;
        if (!VeinsRuntimeManager.AllNodes.ContainsKey(id)) return null;
        return VeinsRuntimeManager.AllNodes.get_Item(id);
    }

    



    private void AdvanceTo(string startId)
    {
        string cur = startId;
        bool first = true;
        int guard = 0;
        while (!string.IsNullOrEmpty(cur) && guard++ < 64)
        {
            Walk.Add(cur);
            var node = NodeOf(cur);
            if (node == null) { Missing.Add(cur); return; }

            var frag = node as FlowDialogueFragmentData;
            if (frag != null)
            {
                if (!first && !string.IsNullOrEmpty(frag.MenuText)) { MenuReached = cur; return; }
                Lines.Add(new SpokenLine { NodeId = cur, Speaker = frag.Speaker, Text = frag.Text });
            }
            else
            {
                var instr = node as FlowInstructionData;
                if (instr != null)
                {
                    ExecutedInstructions.Add(cur);
                    VeinsLua.RunAll(instr.Expression);
                }
            }
            first = false;

            string next = NextOf(node);
            cur = next;
        }
    }

    private static string NextOf(FlowNodeData node)
    {
        if (node == null || node.OutputPins == null || node.OutputPins.Count == 0) return null;
        var pin = node.OutputPins.get_Item(0);
        if (pin == null || pin.NextNodeIds == null || pin.NextNodeIds.Count == 0) return null;
        return pin.NextNodeIds.get_Item(0);
    }
}

public static class VeinsRuntimeManager
{
    public static FlowRunner _runner { get; set; }
    public static Il2CppSystem.Collections.Generic.Dictionary<string, FlowNodeData> AllNodes { get; set; }

    public static void Reset()
    {
        _runner = null;
        AllNodes = new Il2CppSystem.Collections.Generic.Dictionary<string, FlowNodeData>();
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
