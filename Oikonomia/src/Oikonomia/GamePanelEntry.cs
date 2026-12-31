using System;
using System.Reflection;

namespace Oikonomia
{
    





























    internal static class GamePanelEntry
    {
        
        internal const string HostTypeName = "OneTimeDecreesPanel";

        
        internal const string MethodName = "ShowOneTimeDecreesPanel";

        
        internal enum RouteOutcome
        {
            
            Invoked = 0,

            
            HostNull = 1,

            

            MethodMissing = 2,

            
            Threw = 3,
        }

        
        internal struct Attempt
        {
            internal RouteOutcome Outcome;
            
            internal string HostType;
            
            internal string Visibility;
            
            internal string Diag;

            
            internal bool Invoked { get { return Outcome == RouteOutcome.Invoked; } }
        }

        





        internal static MethodInfo FindEntry(Type hostType, out string diag)
        {
            diag = null;
            if (hostType == null) { diag = "宿主类型为 null"; return null; }

            MethodInfo[] all;
            try { all = hostType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic); }
            catch (Exception e)
            {
                diag = "枚举 " + hostType.FullName + " 的方法失败：" + e.GetType().Name + " " + e.Message;
                return null;
            }

            MethodInfo byArity = null;
            int sameName = 0;
            for (int i = 0; i < all.Length; i++)
            {
                var m = all[i];
                if (m == null || !string.Equals(m.Name, MethodName, StringComparison.Ordinal)) continue;
                sameName++;
                ParameterInfo[] ps;
                try { ps = m.GetParameters(); } catch { continue; }
                if (ps.Length != 1) continue;
                if (ps[0].ParameterType != typeof(string)) continue;
                byArity = m;
                break;
            }

            if (byArity == null)
            {
                diag = hostType.FullName + " 上没有 " + MethodName + "(String)"
                     + "（同名重载=" + sameName + "，全部方法=" + all.Length + "）";
                return null;
            }
            diag = hostType.FullName + "." + MethodName + "(String)｜可见性=" + VisibilityOf(byArity);
            return byArity;
        }

        
        internal static string VisibilityOf(MethodInfo m)
        {
            if (m == null) return "<null>";
            try
            {
                if (m.IsPublic) return "public";
                if (m.IsPrivate) return "private";
                if (m.IsAssembly) return "internal";
                if (m.IsFamily) return "protected";
                if (m.IsFamilyOrAssembly) return "protected-internal";
                if (m.IsFamilyAndAssembly) return "private-protected";
                return "nonpublic";
            }
            catch { return "?"; }
        }

        







        internal static Attempt Show(object host, string panelName)
        {
            var at = new Attempt { HostType = "<null>", Visibility = "<null>", Diag = "" };

            if (host == null)
            {
                at.Outcome = RouteOutcome.HostNull;
                at.Diag = "宿主面板为 null（Panels.Instance.OneTimeDecreesPanel 还没就绪 / 已被销毁）";
                return at;
            }

            Type ht;
            try { ht = host.GetType(); }
            catch (Exception e)
            {
                at.Outcome = RouteOutcome.HostNull;
                at.Diag = "取宿主类型失败：" + e.GetType().Name + " " + e.Message;
                return at;
            }
            at.HostType = ht == null ? "<null>" : ht.FullName;

            string findDiag;
            MethodInfo m;
            try { m = FindEntry(ht, out findDiag); }
            catch (Exception e)
            {
                at.Outcome = RouteOutcome.MethodMissing;
                at.Diag = "查找入口抛异常：" + e.GetType().Name + " " + e.Message;
                return at;
            }
            if (m == null)
            {
                at.Outcome = RouteOutcome.MethodMissing;
                at.Diag = findDiag;
                return at;
            }
            at.Visibility = VisibilityOf(m);

            try
            {
                m.Invoke(host, new object[] { panelName });
                at.Outcome = RouteOutcome.Invoked;
                at.Diag = at.HostType + "." + MethodName + "(\"" + panelName + "\") 返回｜可见性=" + at.Visibility;
                return at;
            }
            catch (Exception e)
            {
                var inner = Unwrap(e);
                at.Outcome = RouteOutcome.Threw;
                at.Diag = at.HostType + "." + MethodName + "(\"" + panelName + "\") 抛 "
                        + inner.GetType().FullName + "：" + inner.Message
                        + (ReferenceEquals(inner, e) ? "" : "（外层 " + e.GetType().Name + "）");
                return at;
            }
        }

        
        internal static Exception Unwrap(Exception e)
        {
            var cur = e;
            for (int i = 0; i < 4 && cur != null; i++)
            {
                var tie = cur as TargetInvocationException;
                if (tie == null || tie.InnerException == null) break;
                cur = tie.InnerException;
            }
            return cur ?? e;
        }
    }
}
