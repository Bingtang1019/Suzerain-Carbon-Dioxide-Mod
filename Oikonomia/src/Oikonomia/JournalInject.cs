


































using System;
using System.Collections.Generic;
using System.Text;
using BepInEx.Logging;
using Suzerain.Shared;

namespace Oikonomia
{
    
    internal static class JournalInject
    {
        internal const string BusOwner = "Oikonomia.RegionED.Journal";

        private static ManualLogSource _log;
        private static bool _loggedInject, _loggedSkip, _loggedRuntime;
        
        private static bool _shapeWarned;

        internal static void Init(ManualLogSource log) { _log = log; }

        private static void Info(string s) { try { _log?.LogInfo(s); } catch { } }
        private static void Warn(string s) { try { _log?.LogWarning(s); } catch { } }

        
        
        

        
        
        internal const string Table = "JournalEntryData";
        internal static string Marker { get { return RegionEDCore.JournalMarker; } }
        
        
        

        internal static void Install(ManualLogSource log)
        {
            if (log != null) _log = log;
            try
            {
                if (!EconomyConfig.RegionEDOn || !EconomyConfig.RegionEDJournalOn)
                {
                    if (!_loggedSkip)
                    {
                        _loggedSkip = true;
                        Info("[OI][journal] 关闭（cfg [RegionED] Enabled / Journal=false）⇒ 日志表零字节");
                    }
                    return;
                }
                
                RegionEDCore.JournalTurnNo = EconomyConfig.ExtraTurnOn ? 12 : 11;
                var errs = RegionEDCore.JournalSelfCheck();
                if (errs.Count > 0)
                {
                    Warn("[OI][journal] ✘ 自检未过（" + errs.Count + " 条）⇒ 拒绝注入日志表："
                         + string.Join(" ｜ ", errs.ToArray()));
                    return;
                }
                VeinsInject.Register(BusOwner, Table, Marker, Build, null, null,
                    tableJson => Gate(tableJson));
                
                VeinsInject.AddAfterDataReady(VerifyRuntime);
                if (!_loggedInject)
                {
                    _loggedInject = true;
                    Info("[OI][journal] 注册载荷 table=" + Table + " entries=" + RegionEDCore.JournalNames.Length
                         + " marker=" + Marker + "｜名字=" + Names()
                         + "（★ 这张表 OI **从没注过** ⇒ 真机判据：日志里 `[OI][veins] 装载器索取过的表` 有没有 "
                         + Table + "）");
                }
            }
            catch (Exception e)
            {
                Warn("[OI][journal] 安装异常（已隔离）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        private static string Build()
        {
            if (!EconomyConfig.RegionEDOn || !EconomyConfig.RegionEDJournalOn) return null;
            if (!RegionEDGate.Allowed) return null;
            return RegionEDCore.BuildJournalEntries();
        }

        
        
        
        

        




        internal static void VerifyRuntime()
        {
            if (_loggedRuntime) return;
            try
            {
                if (!EconomyConfig.RegionEDOn || !EconomyConfig.RegionEDJournalOn) return;
                if (!RegionEDGate.Allowed) return;
                var edm = ArticyVars.ResolveType("EntityDataManager");
                if (edm == null) return;
                object list = Reflect.Static(edm, "JournalEntriesData");
                int total = Reflect.ListCount(list);
                if (total < 0) return;                     

                
                
                
                
                
                
                
                
                
                
                var itemProp = list.GetType() == null ? null : list.GetType().GetProperty("Item");
                if (itemProp == null)
                {
                    if (!_shapeWarned)
                    {
                        _shapeWarned = true;
                        Warn("[OI][journal][runtime] 仪器不可用：JournalEntriesData（类型="
                             + (list.GetType() == null ? "?" : list.GetType().Name)
                             + "，total=" + total + "）取不到 Item 属性 ⇒ **本次不判失败**"
                             + "（三态：读不到 ⇒ 不判失败）；下一次数就绪会再试。");
                    }
                    return;
                }
                _loggedRuntime = true;

                int hit = 0;
                var missing = new StringBuilder();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                {
                    for (int i = 0; i < total; i++)
                    {
                        object item;
                        try { item = itemProp.GetValue(list, new object[] { i }); } catch { continue; }
                        var nm = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                        if (!string.IsNullOrEmpty(nm)) seen.Add(nm);
                    }
                }
                var jnames = RegionEDCore.JournalNames;
                for (int i = 0; i < jnames.Length; i++)
                {
                    if (seen.Contains(jnames[i])) hit++;
                    else missing.Append(' ').Append(jnames[i]);
                }
                string line = "[OI][journal][runtime] table=JournalEntriesData total=" + total
                              + " ours=" + hit + "/" + jnames.Length;
                if (hit == jnames.Length) Info(line + "  ✔ " + jnames.Length + " 条全部进入解析表");
                else Warn(line + "  ✘ 未进入解析表：" + missing.ToString().Trim()
                          + "（判据链：GetJson(\"JournalEntryData\") 有没有被问 → [OI][veins] 的『装载器索取过的表』）");
            }
            catch (Exception e)
            {
                try { _log?.LogWarning("[OI][journal][runtime] probe failed: " + e.GetType().Name + ": " + e.Message); }
                catch { }
            }
        }

        
        private static bool Gate(string tableJson)
        {
            return RegionEDGate.PayloadBlocked(Table, tableJson);
        }

        internal static string Names()
        {
            var sb = new StringBuilder();
            var names = RegionEDCore.JournalNames;
            for (int i = 0; i < names.Length; i++) { if (i > 0) sb.Append(','); sb.Append(names[i]); }
            return sb.ToString();
        }
    }
}
