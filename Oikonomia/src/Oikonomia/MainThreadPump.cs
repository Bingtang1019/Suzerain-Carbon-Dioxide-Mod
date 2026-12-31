


























using System;
using System.Reflection;

namespace Oikonomia
{
    
    internal static class MainThreadPump
    {
        




        internal static readonly string[] Candidates =
        {
            "GameManager",
            "PlayerInputHandler",
            "PixelCrushers.InputDeviceManager",
            "InputDeviceManager",
        };

        







        internal static bool TryFind(out Type pumpType, out MethodInfo update,
                                     out string fullName, out string why)
        {
            if (TryFindPass(out pumpType, out update, out fullName, out why)) return true;

            
            
            
            
            
            
            string firstWhy = why;
            try { Reflect.ResetCache(); } catch { }
            if (TryFindPass(out pumpType, out update, out fullName, out why))
            {
                try
                {
                    if (Reflect.Log != null)
                        Reflect.Log("[OI][pump] ★ 清类型缓存后重试**命中** " + fullName + ".Update"
                            + " —— 首轮是时间性 miss（首轮：" + firstWhy + "）");
                }
                catch { }
                return true;
            }

            pumpType = null; update = null; fullName = null;
            why = "（已清类型缓存重试过一次，仍未命中）" + why;
            return false;
        }

        
        private static bool TryFindPass(out Type pumpType, out MethodInfo update,
                                        out string fullName, out string why)
        {
            pumpType = null;
            update = null;
            fullName = null;

            var tried = new System.Text.StringBuilder();

            for (int i = 0; i < Candidates.Length; i++)
            {
                var name = Candidates[i];
                Type t = null;
                try { t = Reflect.FindType(null, name); }
                catch { t = null; }

                if (t == null)
                {
                    tried.Append(name).Append("(类型不存在) ");
                    continue;
                }

                MethodInfo m = null;
                try
                {
                    
                    var all = t.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                                           BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                    for (int k = 0; k < all.Length; k++)
                    {
                        var cand = all[k];
                        if (!string.Equals(cand.Name, "Update", StringComparison.Ordinal)) continue;
                        if (cand.GetParameters().Length != 0) continue;
                        if (cand.ReturnType != typeof(void)) continue;
                        m = cand;
                        break;
                    }
                }
                catch (Exception e)
                {
                    tried.Append(name).Append("(取方法抛:").Append(e.GetType().Name).Append(") ");
                    continue;
                }

                if (m == null)
                {
                    tried.Append(name).Append("(无无参 void Update) ");
                    continue;
                }

                pumpType = t;
                update = m;
                fullName = t.FullName ?? name;
                why = null;
                return true;
            }

            why = tried.Length == 0 ? "候选表为空" : tried.ToString().TrimEnd();
            return false;
        }
    }
}
