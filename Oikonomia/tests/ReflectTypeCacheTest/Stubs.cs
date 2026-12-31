








using System;
using System.Reflection;

namespace HarmonyLib
{
    
    public static class AccessTools
    {
        private const BindingFlags Any =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        public static MethodInfo Method(Type type, string name)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            return type.GetMethod(name, Any);
        }

        public static PropertyInfo Property(Type type, string name)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            return type.GetProperty(name, Any);
        }

        public static FieldInfo Field(Type type, string name)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            return type.GetField(name, Any);
        }
    }
}

namespace Il2CppInterop.Runtime.InteropTypes
{
    
    public class Il2CppObjectBase
    {
        public IntPtr Pointer { get { return IntPtr.Zero; } }
    }
}
