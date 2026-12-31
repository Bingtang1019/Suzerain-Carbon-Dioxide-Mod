





















using System;
using System.Collections.Generic;


public interface IEntity { }


public sealed class VariableValue
{
    public object Value;
    public VariableValue(object v) { Value = v; }
    public object AsObject() { return Value; }
}


public sealed class LuaResult
{
    public bool IsNil { get; set; }
    public object value { get; set; }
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

    
    public string ConvertExpression(string expression) { return expression; }
}


public static class VeinsRuntimeManager
{
    
    public static LuaEngine Lua { get; set; }

    
    public static Dictionary<string, VariableValue> Variables { get; set; }

    public static bool IsLoaded { get; set; }
}


public static class VeinsLuaHelper
{
    public const string NreMsg = "Object reference not set to an instance of an object.";

    
    public static int IsTrueCalls, RunInstantCalls, RunCalls, RunStatementsCalls, GetVariableCalls, SetVariableCalls;
    public static readonly List<string> Shapes = new List<string>();

    public static void ClearCounters()
    {
        IsTrueCalls = RunInstantCalls = RunCalls = RunStatementsCalls = GetVariableCalls = SetVariableCalls = 0;
        Shapes.Clear();
    }

    
    private static void NeedEngine()
    {
        if (VeinsRuntimeManager.Lua == null) throw new NullReferenceException(NreMsg);
    }

    public static bool IsTrue(string condition)
    {
        IsTrueCalls++;
        NeedEngine();
        return FakeEngine.EvalCondition(condition);
    }

    
    public static void RunInstant(string instruction, IEntity source = null)
    {
        RunInstantCalls++;
        Shapes.Add("RunInstant|instr=" + (instruction ?? "(null)") + "|source=" + (source == null ? "(null)" : source.GetType().Name));
        NeedEngine();
        FakeEngine.ApplyInstruction(instruction);
    }

    public static void Run(string instruction, IEntity source = null)
    {
        RunCalls++;
        Shapes.Add("Run|instr=" + (instruction ?? "(null)") + "|source=" + (source == null ? "(null)" : source.GetType().Name));
        NeedEngine();
        FakeEngine.ApplyInstruction(instruction);
    }

    public static void RunStatements(string luaStatements)
    {
        RunStatementsCalls++;
        NeedEngine();
        FakeEngine.ApplyInstruction(luaStatements);
    }

    
    public static LuaResult GetVariable(string variable)
    {
        GetVariableCalls++;
        NeedEngine();
        var r = new LuaResult();
        VariableValue vv;
        if (VeinsRuntimeManager.Variables != null && VeinsRuntimeManager.Variables.TryGetValue(variable, out vv) && vv != null)
        {
            r.IsNil = false;
            r.value = vv.AsObject();
        }
        else
        {
            r.IsNil = true;
        }
        return r;
    }

    public static void SetVariable(string variable, object value)
    {
        SetVariableCalls++;
        NeedEngine();
        if (VeinsRuntimeManager.Variables != null)
            VeinsRuntimeManager.Variables[variable] = new VariableValue(value);
    }

    
    public static void TwoNoDefault(string a, string b) { Shapes.Add("TwoNoDefault|" + a + "|" + b); }
}


public static class FakeEngine
{
    private static readonly List<KeyValuePair<string, object>> GameVars = new List<KeyValuePair<string, object>>
    {
        new KeyValuePair<string, object>("BaseGame.Sordland_HUDStat_PersonalWealth_Max", 15),
        new KeyValuePair<string, object>("BaseGame.Economy", 3),
        new KeyValuePair<string, object>("BaseGame.GovBudget", false),
    };

    
    public static void ResetNotReady()
    {
        VeinsRuntimeManager.Lua = null;
        VeinsRuntimeManager.Variables = null;
        VeinsRuntimeManager.IsLoaded = false;
        VeinsLuaHelper.ClearCounters();
    }

    
    public static void ResetReady()
    {
        VeinsRuntimeManager.Variables = new Dictionary<string, VariableValue>(StringComparer.Ordinal);
        foreach (var kv in GameVars) VeinsRuntimeManager.Variables[kv.Key] = new VariableValue(kv.Value);
        VeinsRuntimeManager.IsLoaded = true;
        VeinsRuntimeManager.Lua = new LuaEngine();
        VeinsLuaHelper.ClearCounters();
    }

    public static void SetGameVar(string name, object value)
    {
        VeinsRuntimeManager.Variables[name] = new VariableValue(value);
    }

    public static bool? ReadBool(string name)
    {
        if (VeinsRuntimeManager.Variables == null) return null;
        VariableValue v;
        if (!VeinsRuntimeManager.Variables.TryGetValue(name, out v) || v == null) return null;
        return v.Value is bool b ? b : (bool?)null;
    }

    
    internal static void ApplyInstruction(string lua)
    {
        if (string.IsNullOrEmpty(lua)) return;
        foreach (var raw in lua.Split(';'))
        {
            var s = (raw ?? "").Trim();
            if (s.Length == 0) continue;
            int eq = s.IndexOf('=');
            if (eq <= 0) continue;
            if (s.Length > eq + 1 && s[eq + 1] == '=') continue;      
            string name = s.Substring(0, eq).Trim();
            string lit = s.Substring(eq + 1).Trim();
            VariableValue old;
            if (VeinsRuntimeManager.Variables == null
                || !VeinsRuntimeManager.Variables.TryGetValue(name, out old)) continue;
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

    
    internal static bool EvalCondition(string expr)
    {
        if (string.IsNullOrEmpty(expr)) return false;
        if (expr.IndexOf("&&", StringComparison.Ordinal) >= 0)
        {
            foreach (var part in expr.Split(new[] { "&&" }, StringSplitOptions.None))
                if (!EvalCondition(part.Trim())) return false;
            return true;
        }
        if (expr.IndexOf("||", StringComparison.Ordinal) >= 0)
        {
            foreach (var part in expr.Split(new[] { "||" }, StringSplitOptions.None))
                if (EvalCondition(part.Trim())) return true;
            return false;
        }
        int ge = expr.IndexOf(">=", StringComparison.Ordinal);
        if (ge > 0)
        {
            string name = expr.Substring(0, ge).Trim();
            int lit;
            if (!int.TryParse(expr.Substring(ge + 2).Trim(), out lit)) return false;
            VariableValue vv;
            if (VeinsRuntimeManager.Variables == null
                || !VeinsRuntimeManager.Variables.TryGetValue(name, out vv) || vv == null) return false;
            return vv.Value is int iv && iv >= lit;
        }
        int eq2 = expr.IndexOf("==", StringComparison.Ordinal);
        if (eq2 > 0)
        {
            string name = expr.Substring(0, eq2).Trim();
            string lit = expr.Substring(eq2 + 2).Trim();
            VariableValue vv;
            if (VeinsRuntimeManager.Variables == null
                || !VeinsRuntimeManager.Variables.TryGetValue(name, out vv) || vv == null) return false;
            if (string.Equals(lit, "true", StringComparison.OrdinalIgnoreCase)) return vv.Value is bool b1 && b1;
            if (string.Equals(lit, "false", StringComparison.OrdinalIgnoreCase)) return vv.Value is bool b2 && !b2;
            int litN;
            return int.TryParse(lit, out litN) && vv.Value is int iv2 && iv2 == litN;
        }
        
        {
            VariableValue vv;
            if (VeinsRuntimeManager.Variables == null
                || !VeinsRuntimeManager.Variables.TryGetValue(expr.Trim(), out vv) || vv == null) return false;
            return vv.Value is bool b && b;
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
