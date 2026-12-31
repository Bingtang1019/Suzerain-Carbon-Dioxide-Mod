using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    







    internal static class NewsInject
    {
        private const string Marker = "OI_News_Mtfc1953";

        












        internal const string IdPrefix = "0x010000CA0000E1";

        private static ManualLogSource _log;
        private static bool _logged;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwner = "Oikonomia.NewsInject";

        





        private const int BusPrioInject = 110;

        
        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();
        private static bool _busConfigured;

        
        private static void EnsureBus()
        {
            if (_busConfigured) return;
            try
            {
                PatchBus.Configure(null, line => { try { _log?.LogInfo(line); } catch { } });
                _busConfigured = true;
            }
            catch (Exception e)
            {
                
                try { _log?.LogWarning("[OI][news][bus] Configure 失败（订阅仍继续，但可能没有 [bus] 日志）："
                    + e.GetType().Name + " — " + e.Message); } catch { }
            }
        }

        





        internal static void DisposeBusSubs()
        {
            for (int i = _busSubs.Count - 1; i >= 0; i--)
            { try { _busSubs[i].Dispose(); } catch { } }
            _busSubs.Clear();
        }

        
        private static object BusArg0(PatchContext ctx)
        {
            try { var a = ctx == null ? null : ctx.Args; return a != null && a.Length > 0 ? a[0] : null; }
            catch { return null; }
        }

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            var t = Reflect.FindType(asm, "EntityDataManager");
            if (t == null) { miss++; _log.LogWarning("[OI][news] EntityDataManager not found"); return; }
            var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
            if (m == null)
            {
                
                
                
                
                miss++;
                VeinsInject.Register(BusOwner, "NewsData", Marker, BuildAllEntries);
                _log.LogWarning("[OI][news] LoadDataFromTextAssets 不存在（4.0.0）⇒ 改注册 VeinsInject 载荷 table=NewsData（Route B）");
                _log.LogInfo("[OI][news] 4.0.0 载荷自述：articles=" + NewsData.Titles.Length + " turn=" + NewsData.TurnNo
                             + " marker=" + Marker + "（应用时机 = VeinsDatabaseManager.IsLoaded 之后的钩点）");
                return;
            }
            try
            {
                EnsureBus();
                
                
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioInject, ctx => Pre_LoadData(BusArg0(ctx))));
                ok++;
                _log.LogInfo("[OI][news] mounted articles=" + NewsData.Titles.Length + " turn=" + NewsData.TurnNo);
            }
            catch (Exception e) { miss++; _log.LogWarning("[OI][news] patch failed: " + e.Message); }
        }

        private static void Pre_LoadData(object __0)
        {
            if (__0 == null) return;
            try
            {
                string json = Reflect.Str(Reflect.Prop(__0, "NewsDataJson"));
                if (string.IsNullOrEmpty(json)) return;

                if (json.IndexOf(Marker, StringComparison.Ordinal) >= 0)
                {
                    if (!_logged) { _logged = true; _log.LogInfo("[OI][news] already present, skip"); }
                    return;
                }

                var sb = new StringBuilder();
                for (int i = 0; i < NewsData.Titles.Length; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(BuildEntry(i));
                }

                var trimmed = json.TrimEnd();
                int close = trimmed.LastIndexOf(']');
                
                
                
                
                
                
                
                
                if (close < 0) return;
                int open = trimmed.LastIndexOf('[', close);
                if (open < 0) return;
                string inside = trimmed.Substring(open + 1, close - open - 1).Trim();
                string sep = inside.Length == 0 ? "" : ",";
                string patched = trimmed.Insert(close, sep + sb.ToString());

                Reflect.SetPropOrField(__0, "NewsDataJson", patched);
                string back = Reflect.Str(Reflect.Prop(__0, "NewsDataJson"));

                if (!_logged)
                {
                    _logged = true;
                    int added = back == null ? -1 : back.Length - json.Length;
                    _log.LogInfo("[OI][news] injected articles=" + NewsData.Titles.Length
                        + " addedChars=" + added + " (" + json.Length + " -> " + (back == null ? -1 : back.Length)
                        + " readback=" + (back != null && back.IndexOf(Marker, StringComparison.Ordinal) >= 0) + ")");
                }
            }
            catch (Exception e)
            {
                if (!_logged) { _logged = true; _log.LogWarning("[OI][news] inject failed: " + e.Message); }
            }
        }

        





        private static string BuildAllEntries()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < NewsData.Titles.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(BuildEntry(i));
            }
            return sb.ToString();
        }

        
        internal static string NewsInjectIdOf(int i)
        {
            return IdPrefix + (i + 1).ToString("X2");
        }

        private static string BuildEntry(int i)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"Id\":\"" + NewsInjectIdOf(i) + "\",");
            sb.Append("\"Path\":\"Sordland/News/Turn 1\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"\",");
            sb.Append("\"NameInDatabase\":\"" + Marker + "_" + (i + 1) + "\",");
            sb.Append("\"NewsProperties\":{");
            sb.Append("\"Index\":-1,");
            sb.Append("\"Title\":\"" + Esc(NewsData.Titles[i]) + "\",");
            sb.Append("\"IsRead\":false,");
            sb.Append("\"TurnNo\":" + NewsData.TurnNo + ",");
            sb.Append("\"Newspaper\":\"" + NewsData.Newspapers[i] + "\",");
            sb.Append("\"Description\":\"" + Esc(NewsData.Bodies[i]) + "\",");
            sb.Append("\"IsNotificationActive\":false");
            sb.Append("},");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"}");
            
            
            
            
            sb.Append(VeinsInject.StoryPackFragment("StoryPack_Main"));
            sb.Append("}");
            return sb.ToString();
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length + 16);
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
