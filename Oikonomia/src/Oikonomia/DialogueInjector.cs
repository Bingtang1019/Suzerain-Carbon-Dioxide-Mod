













using System;
using System.Reflection;

namespace Oikonomia
{
    internal static class DialogueInjector
    {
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
    }
}
