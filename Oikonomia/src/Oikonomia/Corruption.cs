




















using System;
using System.Collections.Generic;
using BepInEx.Logging;

namespace Oikonomia
{
    internal static class Corruption
    {
        
        internal const string VarAdmin = "BaseGame.OI_Corrupt_Admin";
        internal const string VarDonation = "BaseGame.OI_Corrupt_Donation";
        internal const string VarCapacity = "BaseGame.OI_Corrupt_Capacity";

        
        internal static readonly string[] EffVars = { VarAdmin, VarDonation, VarCapacity };

        private static ManualLogSource _log;
        private static string _lastSig;

        internal static void Init(ManualLogSource log) { _log = log; }

        
        
        

        internal static void OnAfterDataReady() { Recompute("数据就绪", true); }
        internal static void OnGameLoaded() { Recompute("读档", true); }
        internal static void OnTurn(int turn) { Recompute("回合 " + turn, false); }

        



        internal static void Recompute(string where, bool force)
        {
            try
            {
                if (!EconomyConfig.CorruptionOn) return;   

                EnsureDeclared();

                
                var rd = new CorruptionCore.Readings();
                string[] names = CorruptionCore.AllBoolNames();
                int unknown = 0;
                for (int i = 0; i < names.Length; i++)
                {
                    bool? v = ReadBool(names[i]);
                    if (v == null) unknown++;
                    rd.Set(names[i], v);
                }
                int? sev = ReadInt(CorruptionCore.VarSeverity);
                rd.SetSeverity(sev);

                bool ssp = rd.On(CorruptionCore.FlagSSP);
                bool acp = rd.On(CorruptionCore.FlagACP);
                bool em = rd.On(CorruptionCore.FlagEmergency);

                
                var res = CorruptionCore.Compute(rd, ssp, acp, em);

                
                int wrote = 0, failed = 0;
                WriteInt(VarAdmin, res.Admin, ref wrote, ref failed);
                WriteInt(VarDonation, res.Donation, ref wrote, ref failed);
                WriteInt(VarCapacity, res.Capacity, ref wrote, ref failed);

                int tiers = 0;
                int effAdmin = res.Admin, effDonation = res.Donation, effCapacity = res.Capacity;
                tiers += WriteTiers(CorruptionCore.TrackAdmin, effAdmin, ref wrote, ref failed);
                tiers += WriteTiers(CorruptionCore.TrackDonation, effDonation, ref wrote, ref failed);
                tiers += WriteTiers(CorruptionCore.TrackCapacity, effCapacity, ref wrote, ref failed);

                
                string sig = where + "|" + CorruptionCore.RawText(res) + "|" + CorruptionCore.EffText(res)
                    + "|" + (ssp ? 1 : 0) + (acp ? 1 : 0) + (em ? 1 : 0) + "|u" + unknown;
                if (force || sig != _lastSig)
                {
                    _lastSig = sig;
                    Log(res, ssp, acp, em, unknown, rd, where);
                }
                if (failed > 0 && _log != null)
                {
                    _log.LogWarning("[OI][corruption] " + where + "：写入失败 " + failed + " 个"
                        + "（成功 " + wrote + " 个；档位布尔 " + tiers + "/18 已对齐）");
                }
            }
            catch (Exception e)
            {
                if (_log != null)
                    _log.LogWarning("[OI][corruption] Recompute 异常（已吞）@" + where + "："
                        + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        private static void Log(CorruptionCore.Result res, bool ssp, bool acp, bool em,
            int unknown, CorruptionCore.Readings rd, string where)
        {
            if (_log == null) return;

            
            _log.LogInfo("[OI][corruption] raw=" + CorruptionCore.RawText(res)
                + " eff=" + CorruptionCore.EffText(res)
                + " flags ssp=" + Bool(ssp) + " acp=" + Bool(acp) + " em=" + Bool(em));

            
            _log.LogInfo("[OI][corruption] tier "
                + "admin=" + res.Admin + "(" + CorruptionCore.TierName(CorruptionCore.TrackAdmin, res.Admin) + ") "
                + "donation=" + res.Donation + "(" + CorruptionCore.TierName(CorruptionCore.TrackDonation, res.Donation) + ") "
                + "capacity=" + res.Capacity + "(" + CorruptionCore.TierName(CorruptionCore.TrackCapacity, res.Capacity) + ")");

            
            string breakdown = "[OI][corruption] breakdown"
                + " admin=[base" + res.RawAdmin + (res.TraceAdmin.Length > 0 ? " " + res.TraceAdmin : "") + "]"
                + " donation=[base" + res.RawDonation + (res.TraceDonation.Length > 0 ? " " + res.TraceDonation : "") + "]"
                + " capacity=[base" + res.RawCapacity + (res.TraceCapacity.Length > 0 ? " " + res.TraceCapacity : "") + "]"
                + " locked=" + Bool(res.Locked)
                + " unknown=" + unknown + "/" + rd.Count
                + " @" + where;

            if (unknown <= 0) { _log.LogInfo(breakdown); return; }

            string[] un = rd.UnknownNames();
            bool all = rd.Count > 0 && unknown >= rd.Count;
            _log.LogWarning(breakdown
                + (all ? " ⚠ 全部读数都读不到（退化为基准 + 全 false 计）" : " ⚠ 以下读数读不到（按不生效计，**不是 false**）")
                + (un.Length > 0 ? "：" + string.Join(", ", un) : ""));
        }

        private static string Bool(bool b) { return b ? "true" : "false"; }

        
        
        

        private static void EnsureDeclared()
        {
            for (int i = 0; i < EffVars.Length; i++) Declare(EffVars[i]);
            int tierN = 0;
            for (int t = 0; t < 3; t++)
            {
                for (int k = CorruptionCore.MinTier; k <= CorruptionCore.MaxTier; k++)
                {
                    Declare(CorruptionSituations.TierVar(t, k));
                    tierN++;
                }
            }
        }

        private static void Declare(string name)
        {
            try { ArticyVars.DeclareBool(name); } catch { }
        }

        
        
        

        
        private static bool? ReadBool(string name)
        {
            try
            {
                bool v; string how;
                if (ArticyVars.TryReadBool(name, out v, out how)) return v;
                return null;
            }
            catch { return null; }
        }

        
        private static int? ReadInt(string name)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (!ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how)) return null;
                int n;
                if (raw != null && int.TryParse(raw.Trim(), out n)) return n;
                return null;
            }
            catch { return null; }
        }

        
        private static void WriteInt(string name, int want, ref int wrote, ref int failed)
        {
            try
            {
                int? cur = ReadInt(name);
                if (cur.HasValue && cur.Value == want) return;
                if (ArticyVars.SetInt(name, want)) wrote++; else failed++;
            }
            catch { failed++; }
        }

        
        private static int WriteTiers(int track, int eff, ref int wrote, ref int failed)
        {
            int ok = 0;
            for (int k = CorruptionCore.MinTier; k <= CorruptionCore.MaxTier; k++)
            {
                string name = CorruptionSituations.TierVar(track, k);
                bool want = k == eff;
                try
                {
                    bool? cur = ReadBool(name);
                    if (cur.HasValue && cur.Value == want) { ok++; continue; }
                    if (ArticyVars.SetBoolVerified(name, want)) { wrote++; ok++; }
                    else failed++;
                }
                catch { failed++; }
            }
            return ok;
        }

        
        
        

        
        internal static int[] ReadEffectiveNow()
        {
            var a = new int[3];
            for (int i = 0; i < EffVars.Length; i++)
            {
                int? v = ReadInt(EffVars[i]);
                a[i] = v.HasValue ? v.Value : 0;
            }
            return a;
        }
    }
}
