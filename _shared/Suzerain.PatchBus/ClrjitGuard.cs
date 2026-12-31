using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Suzerain.PatchBus
{
    















































    internal static class ClrjitGuard
    {
        
        private const uint PAGE_READWRITE = 0x04;

        
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr d_getJit();

        
        
        

        




        internal static void Install(Action<string> log)
        {
            Install(log, null);
        }

        






        internal static void Install(Action<string> log, string myClrDirOverride)
        {
            string picked = "none";
            string aStatus = "skip";
            bool bRan = false;

            try
            {
                string myClrDir = string.IsNullOrEmpty(myClrDirOverride) ? GetMyClrDir() : myClrDirOverride;
                string myClrjitPath = string.IsNullOrEmpty(myClrDir) ? null
                    : Path.Combine(myClrDir, "clrjit.dll");
                if (!string.IsNullOrEmpty(myClrjitPath)) picked = myClrjitPath;

                
                try { TryPatchGetJit(myClrjitPath, out aStatus); }
                catch (Exception e) { aStatus = "exception:" + e.GetType().Name + ": " + e.Message; }

                
                bRan = TryRestoreForeignClrjit(myClrDir, log, picked);
            }
            catch (Exception e)
            {
                
                try { log?.Invoke("[patchbus][jitguard] pickedClrjit=" + picked + " vtable0=none orig=none restored=False a=" + aStatus + " b=exception:" + e.GetType().Name + ": " + e.Message); }
                catch { }
                return;
            }

            if (!bRan)
            {
                
                
                try { log?.Invoke("[patchbus][jitguard] pickedClrjit=" + picked + " vtable0=none orig=none restored=False a=" + aStatus + " b=skip"); }
                catch { }
            }
        }

        
        
        

        





        private static string GetMyClrDir()
        {
            try
            {
                string loc = typeof(object).Assembly.Location;
                if (!string.IsNullOrEmpty(loc)) return Path.GetDirectoryName(loc);
            }
            catch { }
            return null;
        }

        
        private static void TryPatchGetJit(string myClrjitPath, out string status)
        {
            status = "skip";
            try
            {
                Assembly asm = FindMonoModRuntimeDetour();
                if (asm == null) { status = "skip:monomod-not-loaded"; return; }

                Type tPlat = asm.GetType("MonoMod.RuntimeDetour.Platforms.DetourRuntimeNETCorePlatform", false);
                if (tPlat == null) { status = "skip:platform-type-missing"; return; }

                FieldInfo fGetJit = tPlat.GetField("getJit", BindingFlags.Static | BindingFlags.NonPublic);
                FieldInfo fIsNet5 = tPlat.GetField("isNet5Jit", BindingFlags.Static | BindingFlags.NonPublic);
                Type tDelegate = tPlat.GetNestedType("d_getJit", BindingFlags.NonPublic);
                if (fGetJit == null || fIsNet5 == null || tDelegate == null)
                {
                    status = "skip:fields-missing(getJit=" + (fGetJit != null)
                        + ",isNet5Jit=" + (fIsNet5 != null)
                        + ",d_getJit=" + (tDelegate != null) + ")";
                    return;
                }

                if (string.IsNullOrEmpty(myClrjitPath) || !File.Exists(myClrjitPath))
                {
                    status = "skip:clrjit-not-found(" + (myClrjitPath ?? "<null>") + ")";
                    return;
                }

                
                
                IntPtr h = NativeLibrary.Load(myClrjitPath);
                IntPtr pGetJit = NativeLibrary.GetExport(h, "getJit");
                if (pGetJit == IntPtr.Zero) { status = "skip:getJit-export-missing"; return; }

                
                Delegate d = Marshal.GetDelegateForFunctionPointer(pGetJit, tDelegate);
                fGetJit.SetValue(null, d);
                
                fIsNet5.SetValue(null, true);
                status = "ok";
            }
            catch (Exception e)
            {
                status = "exception:" + e.GetType().Name + ": " + e.Message;
            }
        }

        
        private static Assembly FindMonoModRuntimeDetour()
        {
            try
            {
                return AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a =>
                {
                    try { return a.GetName().Name == "MonoMod.RuntimeDetour"; }
                    catch { return false; }
                });
            }
            catch { return null; }
        }

        
        
        

        






        private static bool TryRestoreForeignClrjit(string myClrDir, Action<string> log, string picked)
        {
            bool emitted = false;
            try
            {
                Assembly asm = FindMonoModRuntimeDetour();
                if (asm == null)
                {
                    Emit(log, picked, "none", "none", false, "reason=monomod-assembly-not-loaded");
                    return true;
                }

                Type tHelp = asm.GetType("MonoMod.RuntimeDetour.DetourHelper", false);
                if (tHelp == null)
                {
                    Emit(log, picked, "none", "none", false, "reason=DetourHelper-type-missing");
                    return true;
                }

                FieldInfo fRuntime = tHelp.GetField("_Runtime", BindingFlags.Static | BindingFlags.NonPublic);
                if (fRuntime == null)
                {
                    Emit(log, picked, "none", "none", false, "reason=_Runtime-field-missing");
                    return true;
                }

                object rt = fRuntime.GetValue(null);
                if (rt == null)
                {
                    Emit(log, picked, "none", "none", false, "reason=_Runtime-null");
                    return true;
                }

                if (string.IsNullOrEmpty(myClrDir))
                {
                    
                    Emit(log, picked, "none", "none", false, "reason=my-clr-dir-unknown");
                    return true;
                }

                FieldInfo fOrig = FindInstanceField(rt.GetType(), "real_compileMethodPtr");
                IntPtr orig = IntPtr.Zero;
                bool haveOrig = false;
                if (fOrig != null)
                {
                    try
                    {
                        object v = fOrig.GetValue(rt);
                        if (v is IntPtr) { orig = (IntPtr)v; haveOrig = true; }
                    }
                    catch { }
                }

                if (!haveOrig)
                {
                    
                    
                    Emit(log, picked, "none", "none", false,
                        "module=none reason=real_compileMethodPtr-missing runtimeType=" + rt.GetType().Name);
                    return true;
                }

                foreach (ProcessModule m in Process.GetCurrentProcess().Modules)
                {
                    if (!IsClrjitModule(m)) continue;

                    string modDir = null;
                    try { modDir = Path.GetDirectoryName(m.FileName); } catch { }
                    
                    if (SameDirectory(modDir, myClrDir)) continue;

                    long lo = 0, hi = 0;
                    try
                    {
                        lo = m.BaseAddress.ToInt64();
                        hi = lo + m.ModuleMemorySize;
                    }
                    catch { }

                    if (lo == 0 || hi <= lo)
                    {
                        Emit(log, picked, "none", "0x" + orig.ToInt64().ToString("X"), false,
                            "module=" + m.FileName + " reason=no-module-range");
                        emitted = true;
                        continue;
                    }

                    IntPtr cur = IntPtr.Zero;
                    bool read = TryReadJitVtable0(m, out cur, out string why);
                    if (!read)
                    {
                        Emit(log, picked, "none", "0x" + orig.ToInt64().ToString("X"), false,
                            "module=" + m.FileName + " reason=" + why);
                        emitted = true;
                        continue;
                    }

                    bool curInside = IsInside(cur, lo, hi);
                    bool origInside = IsInside(orig, lo, hi);
                    string hexCur = "0x" + cur.ToInt64().ToString("X");
                    string hexOrig = "0x" + orig.ToInt64().ToString("X");

                    if (!curInside && origInside)
                    {
                        bool restored = TryWriteVtable0(m, orig, out string fail);
                        Emit(log, picked, hexCur, hexOrig, restored,
                            "module=" + m.FileName + (restored
                                ? " reason=hooked-foreign-jit" + (string.IsNullOrEmpty(fail) ? "" : " warn=" + fail)
                                : " reason=write-failed:" + fail));
                        emitted = true;
                    }
                    else
                    {
                        
                        Emit(log, picked, hexCur, hexOrig, false,
                            "module=" + m.FileName + " curInside=" + curInside + " origInside=" + origInside
                            + " reason=" + (curInside ? "current-inside-image" : "orig-not-inside-image"));
                        emitted = true;
                    }
                }
                if (!emitted)
                {
                    
                    Emit(log, picked, "none", "0x" + orig.ToInt64().ToString("X"), false,
                        "reason=no-foreign-clrjit-module");
                    emitted = true;
                }
            }
            catch (Exception e)
            {
                
                Emit(log, picked, "none", "none", false, "reason=b-exception:" + e.GetType().Name + ": " + e.Message);
                return true;
            }
            return emitted;
        }

        








        private static bool TryReadJitVtable0(ProcessModule m, out IntPtr cur, out string why)
        {
            cur = IntPtr.Zero;
            why = "";
            try
            {
                
                
                IntPtr h = NativeLibrary.Load(m.FileName);
                IntPtr pGetJit = NativeLibrary.GetExport(h, "getJit");
                if (pGetJit == IntPtr.Zero) { why = "getJit-export-missing"; return false; }

                d_getJit getJit = Marshal.GetDelegateForFunctionPointer<d_getJit>(pGetJit);
                IntPtr jit = getJit();
                if (jit == IntPtr.Zero) { why = "getJit()=null"; return false; }

                IntPtr vt = Marshal.ReadIntPtr(jit);
                if (vt == IntPtr.Zero) { why = "vtable=null"; return false; }

                cur = Marshal.ReadIntPtr(vt);
                return true;
            }
            catch (Exception e)
            {
                why = "read-exception:" + e.GetType().Name + ": " + e.Message;
                return false;
            }
        }

        
        private static bool TryWriteVtable0(ProcessModule m, IntPtr orig, out string fail)
        {
            fail = "";
            try
            {
                IntPtr h = NativeLibrary.Load(m.FileName);
                IntPtr pGetJit = NativeLibrary.GetExport(h, "getJit");
                if (pGetJit == IntPtr.Zero) { fail = "getJit-export-missing"; return false; }
                d_getJit getJit = Marshal.GetDelegateForFunctionPointer<d_getJit>(pGetJit);
                IntPtr jit = getJit();
                if (jit == IntPtr.Zero) { fail = "getJit()=null"; return false; }
                IntPtr vt = Marshal.ReadIntPtr(jit);
                if (vt == IntPtr.Zero) { fail = "vtable=null"; return false; }

                uint oldProtect;
                if (!VirtualProtect(vt, (IntPtr)IntPtr.Size, PAGE_READWRITE, out oldProtect))
                {
                    fail = "VirtualProtect-rw-failed(err=" + Marshal.GetLastWin32Error() + ")";
                    return false;
                }

                Marshal.WriteIntPtr(vt, orig);

                uint ignored;
                if (!VirtualProtect(vt, (IntPtr)IntPtr.Size, oldProtect, out ignored))
                {
                    
                    fail = "VirtualProtect-restore-failed(err=" + Marshal.GetLastWin32Error() + ")";
                }
                return true;
            }
            catch (Exception e)
            {
                fail = "write-exception:" + e.GetType().Name + ": " + e.Message;
                return false;
            }
        }

        
        
        

        private static void Emit(Action<string> log, string picked, string vtable0, string orig,
            bool restored, string detail)
        {
            try
            {
                log?.Invoke("[patchbus][jitguard] pickedClrjit=" + picked
                    + " vtable0=" + vtable0 + " orig=" + orig + " restored=" + restored
                    + (string.IsNullOrEmpty(detail) ? "" : " " + detail));
            }
            catch { }
        }

        
        private static bool IsClrjitModule(ProcessModule m)
        {
            try
            {
                string name = Path.GetFileNameWithoutExtension(m.FileName);
                return !string.IsNullOrEmpty(name)
                    && name.EndsWith("clrjit", StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        private static bool IsInside(IntPtr p, long lo, long hi)
        {
            long v = p.ToInt64();
            return v >= lo && v < hi;
        }

        private static bool SameDirectory(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            try
            {
                string fa = Path.GetFullPath(a).TrimEnd('\\', '/');
                string fb = Path.GetFullPath(b).TrimEnd('\\', '/');
                return string.Equals(fa, fb, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return string.Equals(a.TrimEnd('\\', '/'), b.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
            }
        }

        private static FieldInfo FindInstanceField(Type t, string name)
        {
            for (Type cur = t; cur != null; cur = cur.BaseType)
            {
                FieldInfo f = cur.GetField(name,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (f != null) return f;
            }
            return null;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualProtect(IntPtr lpAddress, IntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);
    }
}
