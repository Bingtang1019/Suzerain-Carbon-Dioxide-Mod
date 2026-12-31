using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    






    internal static class CodexInject
    {
        private const string NameInDb = "Organisations_InterGovernmental_MTFC";
        private const string NameInDb2 = "History_Misc_MTFCBF1951S7";
        
        
        
        
        private static string Title => L10n.T("金融互信委员会",
            "Alliance of Nations Mutual Trust Finance Commission");

        
        private static string Description => CodexData.Desc1;

        private static string Description2 => CodexData.Desc2;

        private static ManualLogSource _log;
        private static bool _logged;

        
        
        
        
        
        
        
        

        
        internal const string BusOwner = "Oikonomia.CodexInject";

        
        private const int BusPrioInject = 100;

        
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
                try { _log?.LogWarning("[OI][codex][bus] Configure 失败（订阅仍继续，但可能没有 [bus] 日志）："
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
            if (t == null) { miss++; _log.LogWarning("[OI][codex] EntityDataManager not found"); return; }
            var m = Reflect.FindMethod(t, "LoadDataFromTextAssets");
            if (m == null)
            {
                
                
                
                
                miss++;
                VeinsInject.Register(BusOwner, "CodexEntryData", NameInDb, BuildAllEntries);
                _log.LogWarning("[OI][codex] LoadDataFromTextAssets 不存在（4.0.0）⇒ 改注册 VeinsInject 载荷 table=CodexEntryData（Route B）");
                _log.LogInfo("[OI][codex] 4.0.0 载荷自述：entries=2 names=" + NameInDb + "," + NameInDb2);
                return;
            }

            try
            {
                EnsureBus();
                
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, m, PatchScope.Any,
                    BusPrioInject, ctx => Pre_LoadData(BusArg0(ctx))));
                ok++;
                _log.LogInfo("[OI][codex] mounted EntityDataManager.LoadDataFromTextAssets");
            }
            catch (Exception e)
            {
                miss++;
                _log.LogWarning("[OI][codex] patch failed: " + e.Message);
            }
        }

        



        private static void Pre_LoadData(object __0)
        {
            if (__0 == null) return;
            try
            {
                string json = Reflect.Str(Reflect.Prop(__0, "CodexEntriesDataJson"));
                if (string.IsNullOrEmpty(json)) return;

                if (json.IndexOf(NameInDb, StringComparison.Ordinal) >= 0)
                {
                    if (!_logged) { _logged = true; _log.LogInfo("[OI][codex] already present, skip"); }
                    return;
                }

                var trimmed = json.TrimEnd();
                int close = trimmed.LastIndexOf(']');           
                
                
                
                
                
                if (close < 0) return;
                int open = trimmed.LastIndexOf('[', close);
                if (open < 0) return;

                string inside = trimmed.Substring(open + 1, close - open - 1).Trim();
                string sep = inside.Length == 0 ? "" : ",";
                string patched = trimmed.Insert(close, sep + BuildEntryJson() + "," + BuildEntryJson2());

                Reflect.SetPropOrField(__0, "CodexEntriesDataJson", patched);
                string back = Reflect.Str(Reflect.Prop(__0, "CodexEntriesDataJson"));

                if (!_logged)
                {
                    _logged = true;
                    _log.LogInfo("[OI][codex] injected entries=2 names=" + NameInDb + "," + NameInDb2 + " (" + json.Length + " -> "
                        + (back == null ? -1 : back.Length) + " readback="
                        + (back != null && back.IndexOf(NameInDb, StringComparison.Ordinal) >= 0) + ")");
                }
            }
            catch (Exception e)
            {
                if (!_logged) { _logged = true; _log.LogWarning("[OI][codex] inject failed: " + e.Message); }
            }
        }

        
        private static string BuildAllEntries()
        {
            return BuildEntryJson() + "," + BuildEntryJson2();
        }

        private static string BuildEntryJson()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"Id\":\"0x010000CA0000A101\",");
            sb.Append("\"Path\":\"Shared/Shared Codex Entries/Organizations\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"\",");
            sb.Append("\"NameInDatabase\":\"" + NameInDb + "\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"}");
            
            sb.Append(VeinsInject.StoryPackFragment("StoryPack_Main"));
            sb.Append(",\"CodexEntryProperties\":{");
            sb.Append("\"Title\":\"" + Esc(Title) + "\",");
            sb.Append("\"Topic\":\"CodexTopic_Organisations_InterGovernmental\",");
            sb.Append("\"Category\":\"CodexCategory_Organisations\",");
            sb.Append("\"Keywords\":[\"" + L10n.T("金融互信委员会",
                "Alliance of Nations Mutual Trust Finance Commission") + "\",\"MTFC\"],");
            sb.Append("\"ImagePath\":\"Codex Entries/c_mtfc\",");
            sb.Append("\"Description\":\"" + Esc(Description) + "\",");
            sb.Append("\"IsNotificationActive\":false");
            sb.Append("}}");
            return sb.ToString();
        }

        private static string BuildEntryJson2()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"Id\":\"0x010000CA0000A102\",");
            sb.Append("\"Path\":\"Sordland/Codex Entries/History\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"\",");
            sb.Append("\"NameInDatabase\":\"" + NameInDb2 + "\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"}");
            
            sb.Append(VeinsInject.StoryPackFragment("StoryPack_Main"));
            sb.Append(",\"CodexEntryProperties\":{");
            sb.Append("\"Title\":\"" + L10n.T("MTFC-BF-1951-S-7决议", "Resolution MTFC-BF-1951-S-7") + "\",");
            sb.Append("\"Topic\":\"CodexTopic_History_MiscHistory\",");
            sb.Append("\"Category\":\"CodexCategory_History\",");
            sb.Append("\"Keywords\":[\"MTFC-BF-1951-S-7\"],");
            sb.Append("\"ImagePath\":\"\",");
            sb.Append("\"Description\":\"" + Esc(Description2) + "\",");
            sb.Append("\"IsNotificationActive\":false");
            sb.Append("}}");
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
