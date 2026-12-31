using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using BepInEx.Logging;

namespace Oikonomia
{
    








    internal static class Bridge
    {
        public const int ApiVersion = 2;

        private static ManualLogSource _log;
        private static Timer _poll;
        private static string _lastRaw;
        private static DateTime _lastStateWriteUtc = DateTime.MinValue;

        public static string Dir
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Oikonomia");
            }
        }

        public static string StatePath { get { return Path.Combine(Dir, "Oikonomia.state.json"); } }
        public static string OverridePath { get { return Path.Combine(Dir, "Oikonomia.override.json"); } }
        







        public static string LastReadError { get { return _ov.ReadError ?? ""; } }

        







        public static string LastWriteError { get; private set; }

        
        
        
        
        

        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string SourceFile = "file";
        
        internal const string SourcePipe = "pipe";

        
        private sealed class OvState
        {
            internal string Source = "";
            internal string Outcome;          
            internal string ReadError = "";
            internal bool Has;
            internal bool? Enabled, HidePageCounter, HideSubtitle, EconomyEnabled, DynamicLimit;
            internal int? MaxDecrees;
            internal int? DangerDelta, UnstableDelta, StableDelta, GrowingDelta, VeryGoodDelta;
            internal int? RegionStepDelta, TaxEfficientDelta, TaxAvoidanceDelta, TaxEvasionDelta;
            internal int? LimitBase, GrowthBonus;
            internal int? TourismGoodDelta, TourismAverageDelta, TourismBadDelta;
            internal int? TradeIncreasedDelta, TradeRecoveredDelta, TradeDecreasedDelta, TradeDealBonus;

            
            internal static readonly OvState Empty = new OvState();
        }

        
        private static volatile OvState _ov = OvState.Empty;

        
        public static string LastOutcome { get { return _ov.Outcome; } }

        
        public static string OverrideSource { get { return _ov.Source ?? ""; } }

        
        public static bool HasOverride { get { return _ov.Has; } }
        public static bool? OvEnabled { get { return _ov.Enabled; } }
        public static int? OvMaxDecrees { get { return _ov.MaxDecrees; } }
        public static bool? OvHideCounter { get { return _ov.HidePageCounter; } }
        public static bool? OvHideSubtitle { get { return _ov.HideSubtitle; } }
        
        public static bool? OvEconomyEnabled { get { return _ov.EconomyEnabled; } }
        public static int? OvDangerDelta { get { return _ov.DangerDelta; } }
        public static int? OvUnstableDelta { get { return _ov.UnstableDelta; } }
        public static int? OvStableDelta { get { return _ov.StableDelta; } }
        public static int? OvGrowingDelta { get { return _ov.GrowingDelta; } }
        public static int? OvVeryGoodDelta { get { return _ov.VeryGoodDelta; } }
        public static int? OvRegionStepDelta { get { return _ov.RegionStepDelta; } }
        public static int? OvTaxEfficientDelta { get { return _ov.TaxEfficientDelta; } }
        public static int? OvTaxAvoidanceDelta { get { return _ov.TaxAvoidanceDelta; } }
        public static int? OvTaxEvasionDelta { get { return _ov.TaxEvasionDelta; } }
        public static int? OvLimitBase { get { return _ov.LimitBase; } }   
        public static bool? OvDynamicLimit { get { return _ov.DynamicLimit; } }   
        public static int? OvGrowthBonus { get { return _ov.GrowthBonus; } }
        public static int? OvTourismGoodDelta { get { return _ov.TourismGoodDelta; } }
        public static int? OvTourismAverageDelta { get { return _ov.TourismAverageDelta; } }
        public static int? OvTourismBadDelta { get { return _ov.TourismBadDelta; } }
        public static int? OvTradeIncreasedDelta { get { return _ov.TradeIncreasedDelta; } }
        public static int? OvTradeRecoveredDelta { get { return _ov.TradeRecoveredDelta; } }
        public static int? OvTradeDecreasedDelta { get { return _ov.TradeDecreasedDelta; } }
        public static int? OvTradeDealBonus { get { return _ov.TradeDealBonus; } }

        public static void Stop()
        {
            try { _poll?.Dispose(); } catch { }
            try { BridgePipe.Stop(); } catch { }
        }

        public static void Init(ManualLogSource log)
        {
            _log = log;
            _ov = OvState.Empty;          
            LastWriteError = "";
            try
            {
                Directory.CreateDirectory(Dir);
                
                
                
                if (ReadOverride()) _log.LogInfo("[OI][bridge] " + DescribeOverride());
                _poll = new Timer(_ => Poll(), null, 1000, 1000);
                BridgePipe.Start(_log);
                _log.LogInfo("[OI][bridge] 文件桥目录：" + Dir + "；命名管道=" + BridgePipe.PipeName);
            }
            catch (Exception e)
            {
                _ov = new OvState { Outcome = BridgeOutcome.ReadFailed, ReadError = e.Message ?? "" };
                try { _log.LogWarning("[OI][bridge] 初始化失败（不影响模组本体）：" + e.Message); } catch { }
            }
        }

        private static void Poll()
        {
            try
            {
                
                
                
                
                if (ReadOverride())
                    _log.LogInfo("[OI][bridge] " + DescribeOverride());
            }
            catch { }   
        }

        














        private static bool ReadOverride()
        {
            
            var prev = _ov;
            var prevRaw = _lastRaw;

            try
            {
                if (!File.Exists(OverridePath))
                {
                    _lastRaw = null;
                    
                    if (string.Equals(prev.Source, SourcePipe, StringComparison.Ordinal)) return false;

                    var absent = new OvState { Outcome = BridgeOutcome.Absent };
                    _ov = absent;                              
                    return !string.Equals(prev.Outcome, absent.Outcome, StringComparison.Ordinal) || prev.Has;
                }
                var raw = File.ReadAllText(OverridePath, Encoding.UTF8);
                _lastRaw = raw;
                ApplyOverrideJson(raw, SourceFile);
                var now = _ov;
                return !string.Equals(prev.Outcome, now.Outcome, StringComparison.Ordinal)
                    || _lastRaw != prevRaw
                    || prev.Has != now.Has
                    || !string.Equals(prev.Source, now.Source, StringComparison.Ordinal);
            }
            catch (Exception ex)
            {
                _lastRaw = null;   
                _ov = new OvState
                {
                    Outcome = BridgeOutcome.ReadFailed,
                    ReadError = ex.Message ?? ""
                };
                return true;       
            }
        }

        





        internal static void ApplyOverrideJson(string raw)
        {
            ApplyOverrideJson(raw, SourceFile);
        }

        





        internal static void ApplyOverrideJson(string raw, string source)
        {
            var s = new OvState { Source = source ?? "" };

            
            var ver = ReadInt(raw, "apiVersion", ApiVersion);
            if (ver > ApiVersion)
            {
                s.Outcome = BridgeOutcome.VersionUnsupported;   
                _ov = s;
                _log.LogWarning("[OI][bridge] override 的 apiVersion=" + ver + " 高于本模组支持的 " + ApiVersion + "，已忽略。");
                return;
            }

            s.Has = true;
            var e = ReadBool(raw, "enabled", true);
            if (e.HasValue) s.Enabled = e.Value;
            var m = ReadInt(raw, "maxDecrees", 0);
            if (m > 0) s.MaxDecrees = m;
            var hc = ReadBool(raw, "hidePageCounter", false);
            if (hc.HasValue) s.HidePageCounter = hc.Value;
            var hs = ReadBool(raw, "hideSubtitle", false);
            if (hs.HasValue) s.HideSubtitle = hs.Value;

            
            var ee = ReadBool(raw, "economyEnabled", false);
            if (ee.HasValue) s.EconomyEnabled = ee.Value;
            s.DangerDelta = ReadNullableInt(raw, "dangerDelta");
            s.UnstableDelta = ReadNullableInt(raw, "unstableDelta");
            s.StableDelta = ReadNullableInt(raw, "stableDelta");
            s.GrowingDelta = ReadNullableInt(raw, "growingDelta");
            s.VeryGoodDelta = ReadNullableInt(raw, "veryGoodDelta");
            s.RegionStepDelta = ReadNullableInt(raw, "regionStepDelta");
            s.TaxEfficientDelta = ReadNullableInt(raw, "taxEfficientDelta");
            s.TaxAvoidanceDelta = ReadNullableInt(raw, "taxAvoidanceDelta");
            s.TaxEvasionDelta = ReadNullableInt(raw, "taxEvasionDelta");
            s.LimitBase = ReadNullableInt(raw, "limitBase");
            s.DynamicLimit = ReadBool(raw, "dynamicLimit", false);
            s.GrowthBonus = ReadNullableInt(raw, "growthBonus");
            s.TourismGoodDelta = ReadNullableInt(raw, "tourismGoodDelta");
            s.TourismAverageDelta = ReadNullableInt(raw, "tourismAverageDelta");
            s.TourismBadDelta = ReadNullableInt(raw, "tourismBadDelta");
            s.TradeIncreasedDelta = ReadNullableInt(raw, "tradeIncreasedDelta");
            s.TradeRecoveredDelta = ReadNullableInt(raw, "tradeRecoveredDelta");
            s.TradeDecreasedDelta = ReadNullableInt(raw, "tradeDecreasedDelta");
            s.TradeDealBonus = ReadNullableInt(raw, "tradeDealBonus");

            s.Outcome = BridgeOutcome.Applied;
            _ov = s;      
        }

        public static string DescribeOverride()
        {
            var s = _ov;   
            if (!s.Has)
            {
                
                var line = BridgeOutcome.Describe(s.Outcome, OverridePath, s.ReadError);
                if (line != null) return line;
                return "未发现 override 文件（路径：" + OverridePath + "），使用 cfg 配置。";
            }
            return "已应用修改器设置（来源=" + (string.IsNullOrEmpty(s.Source) ? "?" : s.Source) + "）：Enabled=" + (s.Enabled.HasValue ? s.Enabled.Value.ToString() : "(cfg)")
                + ", MaxDecrees=" + (s.MaxDecrees.HasValue ? s.MaxDecrees.Value.ToString() : "(cfg)")
                + ", HidePageCounter=" + (s.HidePageCounter.HasValue ? s.HidePageCounter.Value.ToString() : "(cfg)")
                + ", HideSubtitle=" + (s.HideSubtitle.HasValue ? s.HideSubtitle.Value.ToString() : "(cfg)")
                + " ｜ 经济=" + (s.EconomyEnabled.HasValue ? s.EconomyEnabled.Value.ToString() : "(cfg)")
                + " ED[" + NullInt(s.DangerDelta) + "/" + NullInt(s.UnstableDelta) + "/" + NullInt(s.StableDelta)
                + "/" + NullInt(s.GrowingDelta) + "/" + NullInt(s.VeryGoodDelta) + "]"
                + " 地区步长=" + NullInt(s.RegionStepDelta)
                + " 税务[" + NullInt(s.TaxEfficientDelta) + "/" + NullInt(s.TaxAvoidanceDelta) + "]"
                + " 增长=" + NullInt(s.GrowthBonus);
        }

        
        private static string _ecoEdState = "";
        private static string _ecoRegions = "";
        private static bool _ecoTaxEff, _ecoTaxAvoid;
        private static int _ecoGrowthActive = -1;
        private static int _ecoLastTurn = -1, _ecoLastTotal, _ecoBudget = int.MinValue;
        private static string _ecoLastDetail = "";

        public static void SetEconomyState(string edState, string regions, bool taxEff, bool taxAvoid,
                                           int growthActive, int lastTurn, int lastTotal, string lastDetail, int budget)
        {
            try
            {
                _ecoEdState = edState ?? "";
                _ecoRegions = regions ?? "";
                _ecoTaxEff = taxEff;
                _ecoTaxAvoid = taxAvoid;
                _ecoGrowthActive = growthActive;
                _ecoLastTurn = lastTurn;
                _ecoLastTotal = lastTotal;
                _ecoLastDetail = lastDetail ?? "";
                _ecoBudget = budget;
            }
            catch { }
        }

        

        private static int _decreeLimit = -1;
        private static string _decreeLimitDetail = "";

        
        public static void SetDecreeLimit(int value, string detail)
        {
            try { _decreeLimit = value; _decreeLimitDetail = detail ?? ""; } catch { }
        }
        private static string _lastPanelName = "";
        private static int _lastEnacted;

        public static void WriteState(string reason, string panelName, int enactedCount)
        {
            try
            {
                
                if (!string.IsNullOrEmpty(panelName)) _lastPanelName = panelName;
                if (enactedCount >= 0) _lastEnacted = enactedCount;
                panelName = _lastPanelName;
                enactedCount = _lastEnacted;
                
                var now = DateTime.UtcNow;
                if ((now - _lastStateWriteUtc).TotalMilliseconds < 900) return;
                _lastStateWriteUtc = now;

                string json = BuildStateJson(reason, panelName, enactedCount);
                var tmp = StatePath + ".tmp";
                File.WriteAllText(tmp, json, new UTF8Encoding(false));
                File.Copy(tmp, StatePath, true);
                File.Delete(tmp);
            }
            catch (Exception e) { LastWriteError = e.Message; }
        }

        
        internal static string BuildStateForPipe()
        {
            return BuildStateJson("pipe", _lastPanelName, _lastEnacted);
        }

        private static string BuildStateJson(string reason, string panelName, int enactedCount)
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"apiVersion\": " + ApiVersion + ",");
            sb.AppendLine("  \"name\": \"Oikonomia\",");
            sb.AppendLine("  \"modVersion\": \"" + Plugin.PluginVersion + "\",");
            sb.AppendLine("  \"pid\": " + System.Diagnostics.Process.GetCurrentProcess().Id + ",");
            sb.AppendLine("  \"updatedAt\": \"" + DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture) + "\",");
            sb.AppendLine("  \"reason\": \"" + Escape(reason) + "\",");
            sb.AppendLine("  \"enabled\": " + Bool(OIConfig.EffectiveEnabled) + ",");
            sb.AppendLine("  \"maxDecrees\": " + OIConfig.EffectiveMax + ",");
            sb.AppendLine("  \"hidePageCounter\": " + Bool(OIConfig.EffectiveHideCounter) + ",");
            sb.AppendLine("  \"hideSubtitle\": " + Bool(OIConfig.EffectiveHideSubtitle) + ",");
            sb.AppendLine("  \"source\": \"" + (HasOverride ? "override" : "config") + "\",");
            sb.AppendLine("  \"panelName\": \"" + Escape(panelName ?? "") + "\",");
            sb.AppendLine("  \"enactedCount\": " + enactedCount + ",");
            sb.AppendLine("  \"economyEnabled\": " + Bool(EconomyConfig.EffectiveEnabled) + ",");
            sb.AppendLine("  \"economyState\": \"" + Escape(_ecoEdState) + "\",");
            sb.AppendLine("  \"regionTiers\": \"" + Escape(_ecoRegions) + "\",");
            sb.AppendLine("  \"taxEfficient\": " + Bool(_ecoTaxEff) + ",");
            sb.AppendLine("  \"taxAvoidance\": " + Bool(_ecoTaxAvoid) + ",");
            sb.AppendLine("  \"growthActive\": " + _ecoGrowthActive + ",");
            sb.AppendLine("  \"lastSettleTurn\": " + _ecoLastTurn + ",");
            sb.AppendLine("  \"lastSettleTotal\": " + _ecoLastTotal + ",");
            sb.AppendLine("  \"lastSettleDetail\": \"" + Escape(_ecoLastDetail) + "\",");
            sb.AppendLine("  \"budget\": " + (_ecoBudget == int.MinValue ? "null" : _ecoBudget.ToString(CultureInfo.InvariantCulture)));
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string Bool(bool b) { return b ? "true" : "false"; }

        private static string Escape(string s)
        {
            return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static bool? ReadBool(string raw, string key, bool dfltUnused)
        {
            var m = Regex.Match(raw, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(true|false)", RegexOptions.IgnoreCase);
            if (!m.Success) return null;
            return m.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private static string NullInt(int? v) { return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "(cfg)"; }

        
        private static int? ReadNullableInt(string raw, string key)
        {
            var m = Regex.Match(raw, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(-?\\d+)");
            if (!m.Success) return null;
            int v;
            return int.TryParse(m.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? (int?)v : null;
        }

        private static int ReadInt(string raw, string key, int dflt)
        {
            var m = Regex.Match(raw, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(-?\\d+)");
            if (!m.Success) return dflt;
            int v;
            return int.TryParse(m.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : dflt;
        }
    }
}
