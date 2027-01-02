using System;
using System.Globalization;
using BepInEx.Logging;

namespace Oikonomia
{
    






























    internal static class VoteCourt
    {
        private static ManualLogSource _log;
        private static string _lastSummary;
        private static string _lastOne;

        
        internal const string EmergencyVar = "BaseGame.Policy_Law_EmergencyDecree";
        
        internal const string DictatorVar = "BaseGame.Reform_Dictator_Path";
        
        internal const string ReformistVar = "BaseGame.Reform_Reformist_Path";

        
        
        
        
        

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _lastSummary = null;
            _lastOne = null;
        }

        
        
        

        
        internal static CourtOutcome Recompute(string decreeName)
        {
            var o = new CourtOutcome();
            try
            {
                if (string.IsNullOrEmpty(decreeName)) return o;
                DeclareNames(decreeName);
                int turnNo = ReadTurnNo();
                
                int[] dynMods = new int[0];
                try { dynMods = VoteAttitudeFeed.CourtMods(turnNo); } catch { }
                o = VoteCourtPlan.Sync(decreeName, turnNo,
                    ReadBoolTri(EmergencyVar), ReadBoolTri(DictatorVar), ReadBoolTri(ReformistVar),
                    ReadBribe(decreeName), ReadInt, WriteInt, dynMods, ReadSupport());
                string line = "[OI][vote][court] " + o.Message;
                if (!o.Verified && o.Complete)
                {
                    _lastSummary = null;
                    Warn(line + "｜✘ 写后回读不符（看上面的 [OI][vars] 整数写入通道）");
                }
                else if (o.Wrote > 0 || !string.Equals(_lastOne, line, StringComparison.Ordinal))
                {
                    
                    _lastOne = line;
                    Info(line);
                }
            }
            catch (Exception e)
            {
                Warn("[OI][vote][court] Recompute 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
            return o;
        }

        
        internal static void RecomputeAll(string trigger)
        {
            try
            {
                string[] names = VoteGateCorePlan.AllDecreeNames();
                int pass = 0, wrote = 0, bad = 0, skipped = 0, yesFirst = -1, turn = -1;
                bool emergency = false, dictator = false, reformist = false;
                bool inputsKnown = false;
                int bribe0 = 0;

                int turnNo = ReadTurnNo();
                bool? em = ReadBoolTri(EmergencyVar);
                bool? di = ReadBoolTri(DictatorVar);
                bool? re = ReadBoolTri(ReformistVar);
                inputsKnown = turnNo >= 1 && em.HasValue && di.HasValue && re.HasValue;
                turn = turnNo;
                emergency = em == true;
                dictator = di == true;
                reformist = re == true;

                
                int[] dynMods = new int[0];
                try { dynMods = VoteAttitudeFeed.CourtMods(turnNo); } catch { }

                
                CourtSupport sup = ReadSupport();

                for (int i = 0; i < names.Length; i++)
                {
                    string d = names[i];
                    if (string.IsNullOrEmpty(d)) continue;
                    DeclareNames(d);
                    CourtOutcome o = VoteCourtPlan.Sync(d, turnNo, em, di, re,
                        ReadBribe(d), ReadInt, WriteInt, dynMods, sup);
                    if (!o.Complete) { skipped++; continue; }
                    if (o.Pass) pass++;
                    wrote += o.Wrote;
                    if (!o.Verified) bad++;
                    if (i == 0) { yesFirst = o.Yes; bribe0 = o.Bribe; }
                }

                string line = "[OI][vote][court] 法院计票｜法令 " + names.Length.ToString(CultureInfo.InvariantCulture) + " 条"
                    + "｜回合=" + (turn < 1 ? "?" : turn.ToString(CultureInfo.InvariantCulture))
                    + " 紧急=" + (em.HasValue ? (em.Value ? "true" : "false") : "?")
                    + " 独裁=" + (di.HasValue ? (di.Value ? "true" : "false") : "?")
                    + " 民主=" + (re.HasValue ? (re.Value ? "true" : "false") : "?")
                    
                    + "｜支持旗 heron=" + FlagText(sup.Heron)
                    + " isabel=" + FlagText(sup.Isabel)
                    + " nia=" + FlagText(sup.Nia)
                    + " hawkerReplaced=" + FlagText(sup.HawkerReplaced)
                    + (sup.Known ? "" : "(读不到⇒按false)")
                    + "｜首条合宪=" + (yesFirst < 0 ? "?" : yesFirst.ToString(CultureInfo.InvariantCulture))
                    + "/" + VoteUiData.CourtSeats.ToString(CultureInfo.InvariantCulture)
                    + "（贿赂=" + bribe0.ToString(CultureInfo.InvariantCulture) + "）"
                    + "｜合宪 " + pass.ToString(CultureInfo.InvariantCulture) + " 条"
                    + "｜写 " + wrote.ToString(CultureInfo.InvariantCulture) + " 个变量"
                    + "｜回读不符 " + bad.ToString(CultureInfo.InvariantCulture)
                    + "｜跳过 " + skipped.ToString(CultureInfo.InvariantCulture)
                    + "｜输入" + (inputsKnown ? "齐" : "未知（本次不写）")
                    + "｜触发=" + (trigger ?? "");
                if (bad > 0 || !inputsKnown)
                {
                    _lastSummary = null;
                    Warn(line);
                }
                else if (!string.Equals(_lastSummary, line, StringComparison.Ordinal))
                {
                    _lastSummary = line;
                    Info(line);
                }
            }
            catch (Exception e)
            {
                Warn("[OI][vote][court] RecomputeAll 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        
        

        private static int? ReadInt(string variable)
        {
            
            
            
            try { return VoteAttitudeFeed.ReadIntOrBool(variable); } catch { return null; }
        }

        private static bool WriteInt(string variable, int value)
        {
            try { return ArticyVars.SetInt(variable, value); } catch { return false; }
        }

        
        private static int? ReadBribe(string decreeName)
        {
            try { return VotePanel.ReadInt(VoteUiData.BribeVar(decreeName, VoteBribePlan.GroupCourt)); }
            catch { return null; }
        }

        





        private static void DeclareNames(string decreeName)
        {
            try
            {
                string[] names = VoteCourtPlan.AllVars(decreeName);
                for (int i = 0; i < names.Length; i++) ArticyVars.DeclareBool(names[i]);
                
                
                if (VoteSeedPlan.IsTarget(decreeName))
                {
                    string[] courtBase = VoteCourtPlan.CourtBaseVars(decreeName);
                    for (int i = 0; i < courtBase.Length; i++) ArticyVars.DeclareBool(courtBase[i]);
                }
            }
            catch (Exception e)
            {
                Warn("[OI][vote][court] DeclareNames 异常（已吞）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        




        private static bool? ReadBoolTri(string name)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how))
                {
                    string t = (raw ?? "").Trim();
                    if (string.Equals(t, "true", StringComparison.OrdinalIgnoreCase)) return true;
                    if (string.Equals(t, "false", StringComparison.OrdinalIgnoreCase)) return false;
                    
                    return null;
                }
                if (pres == ArticyVars.Presence.Absent) return false;
                return null;
            }
            catch { return null; }
        }

        










        private static CourtSupport ReadSupport()
        {
            var s = new CourtSupport();
            s.Heron = ReadBoolTri(VoteCourtPlan.HeronConvincedVar);
            s.Isabel = ReadBoolTri(VoteCourtPlan.IsabelConvincedVar);
            s.Nia = OrTri(ReadBoolTri(VoteCourtPlan.NiaConvincedVarA),
                ReadBoolTri(VoteCourtPlan.NiaConvincedVarB),
                ReadBoolTri(VoteCourtPlan.NiaConvincedVarC));
            bool? hawker = ReadBoolTri(VoteCourtPlan.HawkerInOfficeVar);
            
            s.HawkerReplaced = hawker.HasValue ? (bool?)(!hawker.Value) : null;
            return s;
        }

        
        private static bool? OrTri(bool? a, bool? b, bool? c)
        {
            if (a == true || b == true || c == true) return true;
            if (a == false && b == false && c == false) return false;
            return null;
        }

        
        private static string FlagText(bool? v)
        {
            return v.HasValue ? (v.Value ? "true" : "false") : "?";
        }

        





        internal static int ReadTurnNo()
        {
            try
            {
                Type t = Reflect.FindType("GameFlow");
                if (t == null) return 0;
                string why;
                object v = Reflect.GetStatic(t, "CurrentTurnNo", out why);
                if (v != null) return Reflect.ToInt(v);
                object f = Reflect.GetStatic(t, "currentTurnNo", out why);
                if (f != null) return Reflect.ToInt(f);
            }
            catch { }
            return 0;
        }

        private static void Info(string s)
        {
            try { if (_log != null) _log.LogInfo(s); } catch { }
        }

        private static void Warn(string s)
        {
            try { if (_log != null) _log.LogWarning(s); } catch { }
        }
    }
}
