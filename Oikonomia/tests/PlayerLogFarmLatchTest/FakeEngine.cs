


















using System;
using System.Collections.Generic;


public interface IEntity { }


public sealed class VariableValue
{
    public object Value;
    public VariableValue(object v) { Value = v; }
    public object AsObject() { return Value; }
    public string Type
    {
        get { return Value is bool ? "Bool" : (Value is int ? "Int" : "String"); }
    }
}


public sealed class LuaEngine
{
    
    
    public HashSet<string> _variableNames { get; set; }
    public Dictionary<string, string> _variableToLuaMap { get; set; }

    public LuaEngine()
    {
        _variableNames = new HashSet<string>(StringComparer.Ordinal);
        _variableToLuaMap = new Dictionary<string, string>(StringComparer.Ordinal);
    }

    
    public void BuildVariableNameCache(IEnumerable<string> names)
    {
        _variableNames = new HashSet<string>(StringComparer.Ordinal);
        _variableToLuaMap = new Dictionary<string, string>(StringComparer.Ordinal);
        if (names == null) return;
        foreach (var n in names)
        {
            if (string.IsNullOrEmpty(n)) continue;
            _variableNames.Add(n);
            _variableToLuaMap[n] = "Variable[\"" + n + "\"]";
        }
    }

    
    public string ConvertExpression(string expression)
    {
        if (string.IsNullOrEmpty(expression)) return expression;
        if (!FakeEngine.ConvertWorks) return expression;      
        string outp = expression;
        foreach (var kv in _variableToLuaMap)
            outp = outp.Replace(kv.Key, kv.Value);
        return outp;
    }
}


public static class VeinsRuntimeManager
{
    
    public static LuaEngine Lua { get; set; }

    
    public static Dictionary<string, VariableValue> Variables { get; set; }
    public static bool IsLoaded { get; set; }

    
    public static void SetBool(string name, bool value)
    {
        FakeEngine.Writes.Add("SetBool:" + name + "=" + (value ? "true" : "false"));
        Variables[name] = new VariableValue(value);
    }

    public static void SetInt(string name, int value)
    {
        FakeEngine.Writes.Add("SetInt:" + name + "=" + value);
        Variables[name] = new VariableValue(value);
    }
}


public static class VeinsLuaHelper
{
    
    public static bool IsTrue(string expr)
    {
        if (string.IsNullOrEmpty(expr)) return false;
        string v, lit;
        Oikonomia.LuaExpr.Op op;
        if (Oikonomia.LuaExpr.TryParse(expr, out v, out op, out lit))
        {
            string raw, how;
            if (!Oikonomia.ArticyVars.TryReadScalar(v, out raw, out how)) return false;
            bool r;
            return Oikonomia.LuaExpr.TryCompare(raw, op, lit, out r) && r;
        }
        string bare = expr.Trim();
        string rw, hw;
        if (Oikonomia.LuaExpr.IsIdentifier(bare) && Oikonomia.ArticyVars.TryReadScalar(bare, out rw, out hw))
            return string.Equals(rw, "true", StringComparison.OrdinalIgnoreCase);
        return false;
    }

    



    public static void RunInstant(string instruction, IEntity source) { FakeEngine.ApplyDotForm(instruction, "RunInstant"); }
    public static void Run(string instruction, IEntity source) { FakeEngine.ApplyDotForm(instruction, "Run"); }
    public static void RunStatements(string instruction) { FakeEngine.ApplyDotForm(instruction, "RunStatements"); }

    
    public static object GetVariable(string name)
    {
        VariableValue v;
        if (VeinsRuntimeManager.Variables != null && VeinsRuntimeManager.Variables.TryGetValue(name, out v))
            return v.AsObject();
        return null;
    }

    
    public static void SetVariable(string name, object value)
    {
        FakeEngine.Writes.Add("SetVariable:" + name);
        VariableValue old;
        if (VeinsRuntimeManager.Variables != null && VeinsRuntimeManager.Variables.TryGetValue(name, out old))
            VeinsRuntimeManager.Variables[name] = new VariableValue(value);
    }
}


public static class FakeEngine
{
    
    public static bool ConvertWorks = true;

    
    public static bool DotFormLandsForNewKeys = false;

    
    public static readonly List<string> Writes = new List<string>();

    
    private static readonly List<KeyValuePair<string, object>> GameVars = new List<KeyValuePair<string, object>>
    {
        new KeyValuePair<string, object>("BaseGame.Sordland_HUDStat_PersonalWealth_Max", 15),
        new KeyValuePair<string, object>("BaseGame.Situation_Order_Corruption", false),
    };

    
    public static void Reset(bool engineReady = true)
    {
        Writes.Clear();
        ConvertWorks = true;
        VeinsRuntimeManager.Variables = new Dictionary<string, VariableValue>(StringComparer.Ordinal);
        foreach (var kv in GameVars) VeinsRuntimeManager.Variables[kv.Key] = new VariableValue(kv.Value);
        VeinsRuntimeManager.IsLoaded = true;
        var eng = new LuaEngine();
        eng.BuildVariableNameCache(new string[0]);
        VeinsRuntimeManager.Lua = engineReady ? eng : null;
    }

    
    public static void MakeEngineReady()
    {
        var eng = new LuaEngine();
        eng.BuildVariableNameCache(new string[0]);
        VeinsRuntimeManager.Lua = eng;
    }

    
    public static void SetGameVar(string name, object value)
    {
        VeinsRuntimeManager.Variables[name] = new VariableValue(value);
    }

    public static bool? ReadBool(string name)
    {
        VariableValue v;
        if (VeinsRuntimeManager.Variables == null) return null;
        if (!VeinsRuntimeManager.Variables.TryGetValue(name, out v)) return null;
        if (v.Value is bool b) return b;
        return null;
    }

    
    internal static void ApplyDotForm(string lua, string channel)
    {
        if (string.IsNullOrEmpty(lua)) return;
        var stmts = lua.Split(';');
        foreach (var raw in stmts)
        {
            var s = (raw ?? "").Trim();
            if (s.Length == 0) continue;
            int eq = s.IndexOf('=');
            if (eq <= 0) continue;
            string name = s.Substring(0, eq).Trim();
            string lit = s.Substring(eq + 1).Trim();
            Writes.Add(channel + ":" + name + "=" + lit);
            bool exists = VeinsRuntimeManager.Variables != null
                          && VeinsRuntimeManager.Variables.ContainsKey(name);
            if (!exists && !DotFormLandsForNewKeys) continue;     
            object boxed;
            if (string.Equals(lit, "true", StringComparison.OrdinalIgnoreCase)) boxed = true;
            else if (string.Equals(lit, "false", StringComparison.OrdinalIgnoreCase)) boxed = false;
            else
            {
                int n;
                if (!int.TryParse(lit, out n)) continue;
                boxed = n;
            }
            VeinsRuntimeManager.Variables[name] = new VariableValue(boxed);
        }
    }
}

namespace HarmonyLib
{
    
    public static class AccessTools
    {
        public static System.Reflection.MethodInfo Method(Type t, string name) { return null; }
        public static System.Reflection.PropertyInfo Property(Type t, string name) { return null; }
        public static System.Reflection.FieldInfo Field(Type t, string name) { return null; }
    }
}

namespace BepInEx.Logging
{
    public class ManualLogSource
    {
        public readonly List<string> Lines = new List<string>();
        public void LogInfo(string s) { Lines.Add("I " + s); }
        public void LogWarning(string s) { Lines.Add("W " + s); }
        public void LogError(string s) { Lines.Add("E " + s); }
    }
}

namespace Il2CppInterop.Runtime.InteropTypes
{
    
    public class Il2CppObjectBase { public IntPtr Pointer { get { return IntPtr.Zero; } } }
}
