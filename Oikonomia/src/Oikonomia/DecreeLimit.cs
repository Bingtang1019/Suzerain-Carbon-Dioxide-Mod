using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    

















    internal static class DecreeLimit
    {
        private static ManualLogSource _log;
        private static MethodInfo _isTrue;

        private static int _cached = -1;
        private static string _cachedDetail = "（尚未计算）";

        public static int Cached { get { return _cached; } }
        public static string CachedDetail { get { return _cachedDetail; } }

        
        
        
        
        
        
        
        
        
        

        private static int _ownCached = -1;
        private static string _ownCachedDetail = "（尚未计算）";

        
        private static int _ownTurnNo = int.MinValue;
        
        private static int _ownSigned;

        public static int OwnCached { get { return _ownCached; } }
        public static string OwnCachedDetail { get { return _ownCachedDetail; } }
        public static int OwnSigned { get { return _ownSigned; } }
        public static int OwnTurnNo { get { return _ownTurnNo; } }

        public static void Init(Assembly asm, ManualLogSource log)
        {
            _log = log;
            try
            {
                
                
                
                
                
                var t = ArticyVars.HelperType();
                if (t != null) _isTrue = Reflect.FindMethod(t, "IsTrue");
                if (_isTrue == null)
                {
                    Suzerain.DiagKit.Diag.Missing("VeinsLuaHelper/ArticyLuaHelper.IsTrue（动态上限读变量）");
                    log.LogWarning("[OI][limit] 未找到 VeinsLuaHelper.IsTrue —— 动态上限将退回静态值。");
                }
                else
                {
                    Suzerain.DiagKit.Diag.Ok(t.Name + ".IsTrue（动态上限读变量）");
                    log.LogInfo("[OI][limit] IsTrue @" + t.Name + "（" + SafeAsm(t) + "）");
                }
            }
            catch (Exception e) { try { log.LogWarning("[OI][limit] 初始化失败：" + e.Message); } catch { } }
        }

        private static string SafeAsm(Type t) { try { return t.Assembly.GetName().Name; } catch { return "?"; } }

        

        



        public static int ComputeCore(
            int baseValue,
            int ministryCount, int ministryBonus, int ministryTotal, int ministryFullBonus,
            bool economyGood, int economyBonus,
            bool constitutionPassed, int constitutionBonus,
            bool emergency, int emergencyBonus,
            bool anyCrisis, int crisisPenalty,
            bool corruption, int corruptionPenalty,
            bool protests, int unrestPenalty,
            bool revolt, int revoltPenalty,
            int floor, out string detail)
        {
            return DecreeLimitCore.Compute(baseValue, ministryCount, ministryBonus, ministryTotal, ministryFullBonus, economyGood, economyBonus,
                constitutionPassed, constitutionBonus, emergency, emergencyBonus, anyCrisis, crisisPenalty,
                corruption, corruptionPenalty,
                protests, unrestPenalty, revolt, revoltPenalty, floor, out detail);
        }
        

        
        public static bool Recompute()
        {
            try
            {
                if (!OIConfig.EffectiveDynamicLimit) { _cached = -1; _cachedDetail = "（动态上限已关闭）"; return false; }

                
                int depts = 0;
                var deptVars = SplitList(OIConfig.VarMinistryBudget.Value);
                foreach (var v in deptVars) if (IsTrue(v)) depts++;

                
                bool economyGood = false;
                if (OIConfig.EconomyBonusTurn.Value <= 0 || CurrentTurnNo() >= OIConfig.EconomyBonusTurn.Value)
                {
                    foreach (var v in SplitList(OIConfig.VarEconomyGood.Value)) if (IsTrue(v)) { economyGood = true; break; }
                }

                
                bool constPassed = IsTrue(OIConfig.VarConstitutionVote.Value + " >= " + OIConfig.ConstitutionVoteThreshold.Value);
                if (constPassed && !string.IsNullOrEmpty(OIConfig.VarConstitutionPassed.Value))
                    constPassed = IsTrue(OIConfig.VarConstitutionPassed.Value);

                
                bool emergency = false;
                foreach (var v in SplitList(OIConfig.VarEmergency.Value)) if (IsTrue(v)) { emergency = true; break; }

                
                bool crisis = false;
                foreach (var v in SplitList(OIConfig.VarCrisis.Value)) if (IsTrue(v)) { crisis = true; break; }

                
                bool corruption = IsTrue(OIConfig.VarCorruption.Value);

                
                bool protests = IsTrue(OIConfig.VarProtests.Value);
                bool revolt = IsTrue(OIConfig.VarRevolt.Value);

                string detail;
                int val = ComputeCore(
                    EffectiveBase,
                    depts, OIConfig.MinistryBonus.Value, deptVars.Count, OIConfig.MinistryFullSetBonus.Value,
                    economyGood, OIConfig.EconomyBonus.Value,
                    constPassed, OIConfig.ConstitutionBonus.Value,
                    emergency, OIConfig.EmergencyBonus.Value,
                    crisis, OIConfig.CrisisPenalty.Value,
                    corruption, OIConfig.CorruptionPenalty.Value,
                    protests, OIConfig.UnrestPenalty.Value,
                    revolt, OIConfig.RevoltPenalty.Value,
                    OIConfig.LimitFloor.Value, out detail);

                _cached = val;
                _cachedDetail = detail + "   [部门 " + depts + "/" + deptVars.Count + " · 经济 " + (economyGood ? "增长" : "非增长")
                    + " · 宪法 " + (constPassed ? "通过" : "未通过") + " · 紧急 " + (emergency ? "是" : "否")
                    + " · 危机 " + (crisis ? "是" : "否") + " · 腐败 " + (corruption ? "是" : "否")
                    + " · 抗议 " + (protests ? "是" : "否")
                    + " · 起义 " + (revolt ? "是" : "否") + "]";
                return true;
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][limit] 上限计算失败（退回静态值）：" + e.Message); } catch { }
                _cached = -1;
                _cachedDetail = "（计算异常，已退回静态值）";
                return false;
            }
        }

        
        
        

        




        public static bool RecomputeOwn()
        {
            try
            {
                if (!OIConfig.EffectiveOwnDynamicLimit)
                {
                    _ownCached = -1;
                    _ownCachedDetail = "（自建名额动态计算已关闭 ⇒ 用 DecreesOwn.StaticMax）";
                    return false;
                }

                
                int depts = 0;
                var deptVars = SplitList(OIConfig.VarMinistryBudget.Value);
                foreach (var v in deptVars) if (IsTrue(v)) depts++;

                
                int tier = ReadOwnEconomyTier();

                
                bool constPassed = IsTrue(OIConfig.VarConstitutionVote.Value + " >= " + OIConfig.ConstitutionVoteThreshold.Value);
                if (constPassed && !string.IsNullOrEmpty(OIConfig.VarConstitutionPassed.Value))
                    constPassed = IsTrue(OIConfig.VarConstitutionPassed.Value);

                
                bool emergency = false;
                foreach (var v in SplitList(OIConfig.VarEmergency.Value)) if (IsTrue(v)) { emergency = true; break; }

                
                bool crisis = false;
                foreach (var v in SplitList(OIConfig.VarCrisis.Value)) if (IsTrue(v)) { crisis = true; break; }

                
                bool corruption = IsTrue(OIConfig.VarCorruption.Value);
                bool protests = IsTrue(OIConfig.VarProtests.Value);
                bool revolt = IsTrue(OIConfig.VarRevolt.Value);

                string detail;
                int val = OwnDecreeLimitCore.Compute(
                    OIConfig.OwnLimitBase.Value,
                    depts, OIConfig.MinistryBonus.Value, deptVars.Count, OIConfig.MinistryFullSetBonus.Value,
                    tier,
                    OIConfig.OwnEconomyDangerDelta.Value, OIConfig.OwnEconomyUnstableDelta.Value,
                    OIConfig.OwnEconomyStableDelta.Value, OIConfig.OwnEconomyGrowingDelta.Value,
                    constPassed, OIConfig.ConstitutionBonus.Value,
                    emergency, OIConfig.EmergencyBonus.Value,
                    crisis, OIConfig.CrisisPenalty.Value,
                    corruption, OIConfig.CorruptionPenalty.Value,
                    protests, OIConfig.UnrestPenalty.Value,
                    revolt, OIConfig.RevoltPenalty.Value,
                    OIConfig.OwnLimitFloor.Value, out detail);

                _ownCached = val;
                _ownCachedDetail = detail + "   [部门 " + depts + "/" + deptVars.Count
                    + " · 经济 " + OwnDecreeLimitCore.TierName(tier)
                    + " · 宪法 " + (constPassed ? "通过" : "未通过") + " · 紧急 " + (emergency ? "是" : "否")
                    + " · 危机 " + (crisis ? "是" : "否") + " · 腐败 " + (corruption ? "是" : "否")
                    + " · 抗议 " + (protests ? "是" : "否")
                    + " · 起义 " + (revolt ? "是" : "否") + "]";
                return true;
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][limit][own] 自建名额计算失败（退回静态值）：" + e.Message); } catch { }
                _ownCached = -1;
                _ownCachedDetail = "（计算异常，已退回静态值）";
                return false;
            }
        }

        

        private static int ReadOwnEconomyTier()
        {
            try
            {
                if (OIConfig.OwnEconomyBonusTurn.Value > 0
                    && CurrentTurnNo() < OIConfig.OwnEconomyBonusTurn.Value)
                    return OwnDecreeLimitCore.TierUnknown;   
                if (IsTrue(OIConfig.OwnVarEconomyGrowing.Value)) return OwnDecreeLimitCore.TierGrowing;
                if (IsTrue(OIConfig.OwnVarEconomyStable.Value)) return OwnDecreeLimitCore.TierStable;
                if (IsTrue(OIConfig.OwnVarEconomyUnstable.Value)) return OwnDecreeLimitCore.TierUnstable;
                if (IsTrue(OIConfig.OwnVarEconomyDanger.Value)) return OwnDecreeLimitCore.TierDanger;
            }
            catch { }
            return OwnDecreeLimitCore.TierUnknown;
        }

        
        
        
        
        
        
        
        
        
        
        

        
        public static int SyncOwnTurn()
        {
            try
            {
                int turn = CurrentTurnNo();
                int signed = OwnDecreeLimitCore.SignedThisTurn(_ownTurnNo, _ownSigned, turn);
                if (turn >= 0)
                {
                    _ownTurnNo = turn;
                    if (signed != _ownSigned)
                    {
                        try { _log?.LogInfo("[OI][limit][own] 回合推进 ⇒ 本回合已签归零（T" + turn + "，原 " + _ownSigned + "）"); } catch { }
                        _ownSigned = signed;
                    }
                }
                else if (signed != _ownSigned)
                {
                    _ownSigned = signed;   
                }
                return _ownSigned;
            }
            catch { return _ownSigned; }
        }

        
        public static void NoteOwnSigned(int count)
        {
            try
            {
                if (count < 0) count = 0;
                int turn = CurrentTurnNo();
                if (turn >= 0) _ownTurnNo = turn;
                _ownSigned = count;
                try
                {
                    _log?.LogInfo("[OI][limit][own] 本回合已签 = " + _ownSigned
                        + " / 上限 " + OIConfig.OwnTargetValue + "（T" + (turn >= 0 ? turn.ToString() : "?") + "）");
                }
                catch { }
            }
            catch { }
        }

        
        public static void ResetOwnState(string why)
        {
            try
            {
                int oldTurn = _ownTurnNo, oldSigned = _ownSigned;
                _ownTurnNo = int.MinValue;
                _ownSigned = 0;
                if (oldTurn != int.MinValue || oldSigned != 0)
                {
                    try { _log?.LogInfo("[OI][limit][own] " + why + " ⇒ 每回合记账已清（原 T" + oldTurn + " 已签 " + oldSigned + "）"); } catch { }
                }
            }
            catch { }
        }

        
        public static bool OwnQuotaExhausted(out int signed, out int limit)
        {
            signed = SyncOwnTurn();
            limit = OIConfig.OwnTargetValue;
            return OwnDecreeLimitCore.QuotaExhausted(signed, limit);
        }

        
        public static int EffectiveBase
        {
            get
            {
                try
                {
                    if (Bridge.HasOverride && Bridge.OvLimitBase.HasValue) return Bridge.OvLimitBase.Value;
                    return OIConfig.LimitBase.Value;
                }
                catch { return OIConfig.LimitBase.Value; }
            }
        }

        



















        private static int CurrentTurnNo()
        {
            int flowTurn = -1, saveTurn = -1;
            try
            {
                object flow = EconomyPatches.FlowInstanceForLimit;
                
                if (flow == null) flow = EconomyPatches.FlowInstanceFallback;
                if (flow != null)
                {
                    var v = Reflect.Prop(flow, "CurrentTurnNo");
                    if (v == null) v = Reflect.Prop(flow, "currentTurnNo");
                    if (v != null) flowTurn = Reflect.ToInt(v);
                }
            }
            catch { }
            try { saveTurn = EconomyPatches.SaveTurnNoForLimit; } catch { }
            return OwnDecreeLimitCore.ResolveTurnNo(flowTurn, saveTurn);
        }

        private static List<string> SplitList(string s)
        {
            var list = new List<string>();
            if (string.IsNullOrEmpty(s)) return list;
            foreach (var part in s.Split(new[] { '|', ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var t = part.Trim();
                if (t.Length > 0) list.Add(t);
            }
            return list;
        }

        private static bool IsTrue(string cond)
        {
            try
            {
                if (_isTrue == null || string.IsNullOrEmpty(cond)) return false;
                var r = _isTrue.Invoke(null, new object[] { cond });
                return r is bool b && b;
            }
            catch { return false; }
        }
    }
}
