using System;
using System.Globalization;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    












    internal static class VoteSeed
    {
        private static ManualLogSource _log;
        private static bool _skipLogged;
        private static bool _courtBaseSkipLogged;

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _skipLogged = false;
            _courtBaseSkipLogged = false;
        }

        





        internal static int DeclareAll()
        {
            int ok = 0;
            try
            {
                string[] decrees = VoteSeedPlan.TargetDecrees();
                for (int d = 0; d < decrees.Length; d++)
                {
                    string[] names = VoteSeedPlan.AllDeclareNames(decrees[d]);
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (ArticyVars.DeclareBool(names[i])) ok++;
                    }
                }
            }
            catch (Exception e)
            {
                Warn("DeclareAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
            return ok;
        }

        



        internal static int EnsureAllTargets()
        {
            int ok = 0;
            try
            {
                string[] decrees = VoteSeedPlan.TargetDecrees();
                for (int d = 0; d < decrees.Length; d++)
                {
                    if (EnsureSeeded(decrees[d])) ok++;
                }
            }
            catch (Exception e)
            {
                Warn("EnsureAllTargets 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
            return ok;
        }

        






        internal static bool EnsureCourtBaseSeeded(string decreeName)
        {
            try
            {
                if (!VoteSeedPlan.IsTarget(decreeName)) return false;
                VoteSeedPlan.CourtBaseSeedOutcome o =
                    VoteSeedPlan.EnsureCourtBaseSeeded(decreeName, ReadState, WriteInt);
                bool readbackOk = true;
                var sb = new StringBuilder();
                string[] names = VoteSeedPlan.CourtBaseVars(decreeName);
                for (int b = 0; b < names.Length; b++)
                {
                    if (b > 0) sb.Append(",");
                    int? v = VotePanel.ReadInt(names[b]);
                    sb.Append(v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "?");
                    if (!v.HasValue || (o.Want != null && b < o.Want.Length && v.Value != o.Want[b]))
                        readbackOk = false;
                }
                bool verified = o.Verified && readbackOk;
                string line = "[OI][vote] 法院法案基础种子｜D=" + VoteUiData.ShortDecree(decreeName)
                    + " 4 仓=" + VoteSeedPlan.AttitudeList(o.Want)
                    + " 回读=" + sb
                    + (verified ? " ✓" : " ✘")
                    + "｜写=" + o.WroteCount.ToString(CultureInfo.InvariantCulture)
                    + " 保留=" + o.PresentAtStart.ToString(CultureInfo.InvariantCulture)
                    + " 未知=" + o.UnknownCount.ToString(CultureInfo.InvariantCulture)
                    + " 通道=ArticyVars.SetInt(逐值)"
                    + "｜" + (o.Wrote ? "首次/补缺播种"
                        : (o.UnknownCount > 0 ? "读状态未知 ⇒ 本次不写（下次再试）" : "已有全部值 ⇒ 跳过（不覆盖）"));
                if (o.Wrote || o.UnknownCount > 0 || !verified) _log.LogInfo(line);
                else if (!_courtBaseSkipLogged)
                {
                    _courtBaseSkipLogged = true;
                    _log.LogInfo(line);
                }
                if (!verified)
                    Warn("[OI][vote] 法院法案基础种子回读不符｜纯逻辑=" + o.Message
                        + "｜VotePanel.ReadInt 回读=" + sb
                        + "｜lua=\"" + (o.Lua ?? "") + "\"");
                return verified;
            }
            catch (Exception e)
            {
                Warn("EnsureCourtBaseSeeded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        



        internal static bool EnsureSeeded(string decreeName)
        {
            try
            {
                if (!VoteSeedPlan.IsTarget(decreeName)) return false;
                
                
                
                
                string[] own = VoteSeedPlan.AllDeclareNames(decreeName);
                for (int di = 0; di < own.Length; di++) ArticyVars.DeclareBool(own[di]);
                
                int turnNo = 0;
                try { turnNo = VoteCourt.ReadTurnNo(); } catch { }
                int[] mods = null;
                try { mods = VoteAttitudeFeed.ParliamentMods(turnNo); } catch { }
                SeedOutcome o = VoteSeedPlan.EnsureSeeded(decreeName, ReadState, WriteInt, turnNo, mods);
                bool baseReadbackOk = false;
                string baseReadback = ReadbackBase(decreeName, o.Want, out baseReadbackOk);
                bool attReadbackOk = false;
                string attReadback = ReadbackAttitudes(decreeName, o.Att, out attReadbackOk);
                string courtReadback;
                int? court = VotePanel.ReadInt(VoteSeedPlan.CourtVar(decreeName));
                courtReadback = court.HasValue ? court.Value.ToString(CultureInfo.InvariantCulture) : "?";
                bool verified = o.Verified && baseReadbackOk && court.HasValue && court.Value == o.CourtWant;
                bool attOk = o.AttVerified && attReadbackOk;

                string line = "[OI][vote] 态度种子｜D=" + VoteUiData.ShortDecree(decreeName)
                    + " 基础值=" + AttitudeText(o.Want) + " 回读=" + baseReadback
                    + (verified ? " ✓" : " ✘")
                    + "｜结果=" + AttitudeText(o.Att) + " 回读=" + attReadback
                    + (attOk ? " ✓" : " ✘")
                    + "｜mods=" + AttitudeText(o.Mods)
                    + " 贿赂=" + AttitudeText(o.Bribe)
                    + "｜法院=" + VoteSeedPlan.CourtText(o.CourtWant) + " 回读=" + courtReadback
                    + (court.HasValue && court.Value == o.CourtWant ? " ✓" : " ✘")
                    + "｜写=" + o.SeededCount.ToString(CultureInfo.InvariantCulture)
                    + " 结果写=" + o.AttWrote.ToString(CultureInfo.InvariantCulture)
                    + " 保留=" + o.PresentAtStart.ToString(CultureInfo.InvariantCulture)
                    + " 未知=" + o.UnknownCount.ToString(CultureInfo.InvariantCulture)
                    + " 通道=ArticyVars.SetInt(逐值)";
                string why;
                if (o.Wrote) why = "首次/补缺播种";
                else if (o.UnknownCount > 0) why = "读状态未知 ⇒ 本次不写（下次再试）";
                else why = "基础值已有 ⇒ 不覆盖（结果照常重算）";
                line += "｜" + why;

                if (o.Wrote || o.AttWrote > 0 || o.UnknownCount > 0 || !verified || !attOk)
                {
                    if (o.Wrote || o.UnknownCount > 0 || o.AttWrote > 0) _log.LogInfo(line);
                    else Warn(line);
                }
                else if (!_skipLogged)
                {
                    _skipLogged = true;
                    _log.LogInfo(line);
                }
                if (!verified || !attOk)
                    Warn("[OI][vote] 态度种子回读不符｜纯逻辑=" + o.Message
                        + "｜VotePanel.ReadInt 基础值=" + baseReadback
                        + " 结果=" + attReadback
                        + " 法院=" + courtReadback
                        + "｜lua=\"" + (o.Lua ?? "") + "\"");
                
                
                
                bool courtBaseOk = EnsureCourtBaseSeeded(decreeName);
                return verified && attOk && courtBaseOk;
            }
            catch (Exception e)
            {
                Warn("EnsureSeeded 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        
        private static string ReadbackBase(string decreeName, int[] want, out bool ok)
        {
            ok = true;
            var sb = new StringBuilder();
            string[] names = VoteSeedPlan.AttitudeBaseVars(decreeName);
            for (int i = 0; i < names.Length; i++)
            {
                if (i > 0) sb.Append(",");
                int? v = VotePanel.ReadInt(names[i]);
                if (v.HasValue) sb.Append(v.Value.ToString(CultureInfo.InvariantCulture));
                else sb.Append("?");
                if (!v.HasValue || (want != null && i < want.Length && v.Value != want[i])) ok = false;
            }
            return sb.ToString();
        }

        
        private static string ReadbackAttitudes(string decreeName, int[] want, out bool ok)
        {
            ok = true;
            var sb = new StringBuilder();
            string[] names = VoteSeedPlan.AttitudeVars(decreeName);
            for (int i = 0; i < names.Length; i++)
            {
                if (i > 0) sb.Append(",");
                int? v = VotePanel.ReadInt(names[i]);
                if (v.HasValue) sb.Append(v.Value.ToString(CultureInfo.InvariantCulture));
                else sb.Append("?");
                if (!v.HasValue || (want != null && i < want.Length && want[i] != VoteSeedPlan.MissingValue && v.Value != want[i]))
                    ok = false;
            }
            return sb.ToString();
        }


        private static SeedRead ReadState(string variable)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                bool got = ArticyVars.TryReadScalar(variable, out raw, out kind, out pres, out how);
                if (!got)
                {
                    if (pres == ArticyVars.Presence.Absent) return SeedRead.Absent(how);
                    return SeedRead.Unknown(how);
                }
                int v;
                if (int.TryParse((raw ?? "").Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out v))
                    return SeedRead.Present(v, how);
                return SeedRead.Unknown("非整数 kind=" + kind + " raw=" + raw + " how=" + how);
            }
            catch (Exception e)
            {
                return SeedRead.Unknown("ReadState 异常：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static bool WriteInt(string variable, int value)
        {
            try
            {
                if (string.IsNullOrEmpty(variable)) return false;
                return ArticyVars.SetInt(variable, value);
            }
            catch (Exception e)
            {
                Warn("WriteInt 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        
        private static string ReadbackText(string decreeName, int[] want, out bool ok)
        {
            ok = true;
            var sb = new StringBuilder();
            string[] names = VoteSeedPlan.AttitudeVars(decreeName);
            for (int i = 0; i < names.Length; i++)
            {
                if (i > 0) sb.Append(",");
                int? v = VotePanel.ReadInt(names[i]);
                if (v.HasValue) sb.Append(v.Value.ToString(CultureInfo.InvariantCulture));
                else sb.Append("?");
                if (!v.HasValue || (want != null && i < want.Length && v.Value != want[i])) ok = false;
            }
            return sb.ToString();
        }

        private static string AttitudeText(int[] values)
        {
            return VoteSeedPlan.AttitudeList(values);
        }

        private static void Warn(string msg)
        {
            try
            {
                if (_log != null) _log.LogWarning(msg);
            }
            catch { }
        }
    }
}
