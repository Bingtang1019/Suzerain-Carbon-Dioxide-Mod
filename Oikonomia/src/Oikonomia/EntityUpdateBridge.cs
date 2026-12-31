using System;
using System.Collections;
using System.Reflection;

namespace Oikonomia
{
    


























    internal static class EntityUpdateBridge
    {
        
        internal sealed class Result
        {
            public bool Ok;
            
            public string LegacyAttempt = "not-tried";
            
            public string VrmLookup = "not-tried";
            
            public string TrackLookup = "not-tried";
            public bool TrackIsStatic;
            
            public string Api = "none";
            
            public string CallResult = "-";
            
            public int ReadBackBefore = -1;
            
            public int ReadBackAfter = -1;
            
            public bool KeyPresent;
            
            public string Detail = "";

            




            public string Line
            {
                get
                {
                    string dt = "-";
                    if (ReadBackBefore >= 0 && ReadBackAfter >= 0)
                    {
                        int d = ReadBackAfter - ReadBackBefore;
                        dt = d >= 0 ? "+" + d : d.ToString();
                    }
                    string rb = ReadBackAfter < 0
                        ? "读不回来（GetEntityUpdates 不可用）"
                        : ReadBackAfter + " 条（Δ=" + dt + "｜本键=" + (KeyPresent ? "在" : "不在") + "）";
                    return "AddEntityUpdate=" + LegacyAttempt
                        + " → VeinsRuntimeManager=" + VrmLookup
                        + " → TrackEntityUpdate=" + TrackLookup
                        + " → 调用返回=" + CallResult
                        + " → 回读=" + rb
                        + " ｜ 走=" + Api;
                }
            }
        }

        private const BindingFlags AnyMember =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        
        
        

        





        internal static Result Write(string nameInDatabase, string fieldName, string fieldValue, object hintInstance = null)
        {
            var r = new Result();
            try
            {
                
                Type vrmT = null;
                Type pmT = null;
                try { vrmT = Reflect.FindType(null, "VeinsRuntimeManager"); } catch { }
                try { pmT = Reflect.FindType(null, "PersistenceManager"); } catch { }
                r.VrmLookup = vrmT == null ? "missing" : "found";

                
                int beforeCount;
                bool beforeKey;
                ReadBack(vrmT, nameInDatabase, fieldName, fieldValue, out beforeCount, out beforeKey);
                r.ReadBackBefore = beforeCount;

                
                if (TryLegacy(pmT, hintInstance, nameInDatabase, fieldName, fieldValue, r))
                {
                    r.Ok = true;
                }
                else
                {
                    
                    if (vrmT == null)
                    {
                        r.Detail += "找不到 VeinsRuntimeManager 类型（时机太早/程序集未加载？）；";
                    }
                    else
                    {
                        MethodInfo m = null;
                        try { m = Reflect.FindMethod(vrmT, "TrackEntityUpdate", 3); } catch { }
                        int arity = -1;
                        try { if (m != null) arity = m.GetParameters().Length; } catch { arity = -2; }

                        if (m == null) r.TrackLookup = "missing";
                        else if (arity == 3) r.TrackLookup = "found(arity 3)";
                        else r.TrackLookup = "signature-changed(arity " + arity + ")";

                        if (m == null)
                        {
                            r.Detail += "找不到 TrackEntityUpdate；";
                        }
                        else
                        {
                            r.TrackIsStatic = m.IsStatic;
                            object inst = null;
                            if (!m.IsStatic)
                            {
                                
                                
                                inst = FindPersistInstance(vrmT, hintInstance);
                                if (inst == null) r.Detail += "TrackEntityUpdate 非 static 且拿不到实例；";
                            }
                            if (m.IsStatic || inst != null)
                            {
                                try
                                {
                                    m.Invoke(m.IsStatic ? null : inst,
                                        new object[] { nameInDatabase, fieldName, fieldValue });
                                    r.Api = "TrackEntityUpdate";
                                    r.CallResult = "void-ok";
                                    r.Ok = true;
                                }
                                catch (Exception e)
                                {
                                    r.CallResult = "threw:" + e.GetType().Name;
                                    r.Detail += "TrackEntityUpdate 调用抛 " + e.GetType().Name
                                        + "：" + Short(e.Message) + "；";
                                }
                            }
                        }
                    }
                }

                
                int afterCount;
                bool afterKey;
                ReadBack(vrmT, nameInDatabase, fieldName, fieldValue, out afterCount, out afterKey);
                r.ReadBackAfter = afterCount;
                r.KeyPresent = afterKey;
            }
            catch (Exception e)
            {
                r.Detail += "桥异常 " + e.GetType().Name + "：" + Short(e.Message) + "；";
            }
            return r;
        }

        
        
        

        
        internal static int ReadBackCount()
        {
            try
            {
                Type vrmT = Reflect.FindType(null, "VeinsRuntimeManager");
                int n;
                bool k;
                ReadBack(vrmT, null, null, null, out n, out k);
                return n;
            }
            catch { return -1; }
        }

        
        internal static string DescribeChannel()
        {
            string s;
            try
            {
                var vrmT = Reflect.FindType(null, "VeinsRuntimeManager");
                s = "VeinsRuntimeManager=" + (vrmT == null ? "missing" : "found");
                if (vrmT == null) return s;
                var m = Reflect.FindMethod(vrmT, "TrackEntityUpdate", 3);
                int arity = -1;
                try { if (m != null) arity = m.GetParameters().Length; } catch { }
                s += " → TrackEntityUpdate=" + (m == null ? "missing" : "found(arity " + arity + ")");
                if (m != null) s += "(static=" + m.IsStatic + ")";
                return s;
            }
            catch (Exception e) { return "探针异常 " + e.GetType().Name; }
        }

        
        
        

        private static bool TryLegacy(Type pmT, object hint, string a, string b, string c, Result r)
        {
            if (pmT == null) { r.LegacyAttempt = "missing(type)"; return false; }

            MethodInfo m = null;
            try
            {
                m = pmT.GetMethod("AddEntityUpdate", AnyMember, null,
                    new[] { typeof(string), typeof(string), typeof(string) }, null);
            }
            catch { }
            if (m == null) { r.LegacyAttempt = "missing"; return false; }
            r.LegacyAttempt = "found";

            object inst = null;
            if (!m.IsStatic)
            {
                inst = FindPersistInstance(pmT, hint);
                if (inst == null)
                {
                    r.Detail += "旧路找到 AddEntityUpdate 但拿不到 PersistenceManager 实例；";
                    return false;
                }
            }

            try
            {
                m.Invoke(m.IsStatic ? null : inst, new object[] { a, b, c });
                r.Api = "AddEntityUpdate";
                r.CallResult = "void-ok";
                return true;
            }
            catch (Exception e)
            {
                r.CallResult = "threw:" + e.GetType().Name;
                r.Detail += "旧路调用抛 " + e.GetType().Name + "：" + Short(e.Message) + "；";
                return false;
            }
        }

        
        
        

        private static object FindPersistInstance(Type pmT, object hint)
        {
            try
            {
                if (hint != null)
                {
                    try { if (pmT.IsInstanceOfType(hint)) return hint; } catch { }
                }
                var pi = pmT.GetProperty("Instance", AnyMember);
                if (pi != null) { try { var v = pi.GetValue(null); if (v != null) return v; } catch { } }
                pi = pmT.GetProperty("instance", AnyMember);
                if (pi != null) { try { var v = pi.GetValue(null); if (v != null) return v; } catch { } }
                var fi = pmT.GetField("instance", AnyMember);
                if (fi != null) { try { var v = fi.GetValue(null); if (v != null) return v; } catch { } }
                fi = pmT.GetField("_instance", AnyMember);
                if (fi != null) { try { var v = fi.GetValue(null); if (v != null) return v; } catch { } }
                return FindSceneComponent(pmT);
            }
            catch { return null; }
        }

        
        private static object FindSceneComponent(Type t)
        {
            if (t == null) return null;
            try
            {
                Type uoT = null;
                try { uoT = Reflect.FindType(null, "UnityEngine.Object"); } catch { }
                if (uoT == null) { try { uoT = Reflect.FindType(null, "Object"); } catch { } }
                if (uoT == null) return null;

                string[] names = { "FindObjectOfType", "FindObjectsOfType", "FindObjectsOfTypeAll" };
                for (int i = 0; i < names.Length; i++)
                {
                    try
                    {
                        var m = uoT.GetMethod(names[i], BindingFlags.Public | BindingFlags.Static,
                            null, new[] { typeof(Type) }, null);
                        if (m == null) continue;
                        var v = m.Invoke(null, new object[] { t });
                        if (v == null) continue;
                        var arr = v as Array;
                        if (arr != null)
                        {
                            for (int k = 0; k < arr.Length; k++) if (arr.GetValue(k) != null) return arr.GetValue(k);
                        }
                        else return v;
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        
        
        

        





        private static void ReadBack(Type vrmT, string a, string b, string c,
            out int count, out bool hasKey)
        {
            count = -1; hasKey = false;
            try
            {
                if (vrmT == null) return;
                var get = Reflect.FindMethod(vrmT, "GetEntityUpdates", 0);
                if (get == null) return;
                var list = get.Invoke(null, null);
                if (list == null) { count = 0; return; }

                count = CountOf(list);
                if (a == null) return;                       
                hasKey = ContainsKey(list, count, a, b, c);
            }
            catch { }
        }

        private static int CountOf(object list)
        {
            if (list == null) return -1;
            try { var c = list as ICollection; if (c != null) return c.Count; } catch { }
            try
            {
                var t = list.GetType();
                var p = t.GetProperty("Count", AnyMember);
                if (p != null && p.PropertyType == typeof(int)) return (int)p.GetValue(list);
                var m = t.GetMethod("get_Count", AnyMember, null, Type.EmptyTypes, null);
                if (m != null) return Convert.ToInt32(m.Invoke(list, null));
            }
            catch { }
            return -1;
        }

        private static bool ContainsKey(object list, int count, string a, string b, string c)
        {
            
            
            
            
            
            
            
            try
            {
                var items = Il2CppListScan.Items(list);
                if (items != null)
                {
                    int n = Math.Min(items.Count, 20000);    
                    for (int i = 0; i < n; i++)
                        if (ItemMatches(items[i], a, b, c)) return true;
                    return false;
                }
            }
            catch { }
            
            try
            {
                if (count <= 0) return false;
                var t = list.GetType();
                var idx = t.GetProperty("Item", new[] { typeof(int) }) ?? t.GetProperty("Item", AnyMember);
                if (idx == null) return false;
                for (int i = 0; i < count && i < 20000; i++)
                {
                    object it = null;
                    try { it = idx.GetValue(list, new object[] { i }); } catch { return false; }
                    if (ItemMatches(it, a, b, c)) return true;
                }
            }
            catch { }
            return false;
        }

        private static bool ItemMatches(object item, string a, string b, string c)
        {
            if (item == null) return false;
            try
            {
                
                
                return Eq(Reflect.Prop(item, "nameInDatabase"), a)
                    && Eq(Reflect.Prop(item, "fieldName"), b)
                    && Eq(Reflect.Prop(item, "fieldValue"), c);
            }
            catch { return false; }
        }

        private static bool Eq(object v, string expect)
        {
            var s = v as string;
            if (s != null) return string.Equals(s, expect, StringComparison.Ordinal);
            return v != null && string.Equals(Convert.ToString(v), expect, StringComparison.Ordinal);
        }

        private static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= 160 ? s : s.Substring(0, 160) + "…";
        }
    }
}
