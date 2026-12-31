using System;
using System.Globalization;
using System.Text;
using BepInEx.Logging;

namespace Oikonomia
{
    
















    internal static class VoteAttitudeFeed
    {
        private static ManualLogSource _log;
        private static int _turn = -1;
        private static AttitudeModInputs _inputs;
        private static AttitudeModBreakdown _par;
        private static AttitudeModBreakdown _court;
        private static AttitudeModEffective _eff;
        private static AttitudeModState _state;
        private static bool _hasState;
        private static string _lastLine;
        private static int _readCount;          
        private static int _computeCount;       
        private static bool _unknownTurnWarned; 

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            Reset();
        }

        
        internal static void Reset()
        {
            _turn = -1;
            _inputs = new AttitudeModInputs();
            _par = new AttitudeModBreakdown();
            _court = new AttitudeModBreakdown();
            _eff = new AttitudeModEffective();
            _state = new AttitudeModState();
            _hasState = false;
            _lastLine = null;
            _readCount = 0;
            _computeCount = 0;
            _unknownTurnWarned = false;
        }

        
        internal static int ComputeCount { get { return _computeCount; } }
        internal static int ReadCount { get { return _readCount; } }
        
        internal static int CachedTurn { get { return _turn; } }

        
        
        

        
        internal static int[] ParliamentMods(int turnNo)
        {
            EnsureComputed(turnNo);
            return _eff.ParliamentClamped ?? new int[VoteAttitudeMods.CellCount];
        }

        
        internal static int[] CourtMods(int turnNo)
        {
            EnsureComputed(turnNo);
            return _eff.CourtClamped ?? new int[VoteAttitudeMods.BlocCount];
        }

        
        internal static AttitudeModBreakdown LastParliament { get { return _par; } }
        internal static AttitudeModBreakdown LastCourt { get { return _court; } }
        internal static AttitudeModEffective LastEffective { get { return _eff; } }

        private static void EnsureComputed(int turnNo)
        {
            
            if (!VoteAttitudeMods.NeedsRecompute(_turn, turnNo,
                    _eff.ParliamentClamped != null && _eff.CourtClamped != null))
                return;

            
            try
            {
                string[] names = VoteAttitudeMods.VarNames;
                for (int i = 0; i < names.Length; i++) ArticyVars.DeclareBool(names[i]);
            }
            catch { }

            AttitudeModCfg cfg = CurrentCfg();
            AttitudeModInputs inp = ReadInputs(turnNo);
            _readCount += 62;
            _computeCount++;
            _inputs = inp;
            _par = VoteAttitudeMods.Parliament(inp, cfg);
            _court = VoteAttitudeMods.Court(inp, cfg);
            int em = inp.Emergency == 1 ? 1 : 0;
            int deal = inp.NfpDeal == 1 ? 1 : 0;
            AttitudeModState next;
            _eff = VoteAttitudeMods.Advance(_par, _court, _state, _hasState, cfg, em, deal, turnNo, out next);
            _state = next;
            _hasState = true;
            
            
            
            
            
            
            _turn = turnNo >= 1 ? turnNo : -1;
            if (turnNo < 1 && !_unknownTurnWarned)
            {
                _unknownTurnWarned = true;
                try
                {
                    if (_log != null)
                        _log.LogWarning("[OI][vote][att] ★ 回合号读不到（GameFlow.CurrentTurnNo = "
                            + turnNo.ToString(CultureInfo.InvariantCulture)
                            + "）⇒ 动态修正缓存**不落 key**（每次重算，不会冻结）；"
                            + "但 `TurnNo ≥ " + VoteAttitudeMods.UnrestMinTurn
                            + "` 的动乱项因此不会生效 —— 若这条反复出现，请查 TurnNo 的读法。");
                }
                catch { }
            }
            LogOnce(turnNo, inp, cfg);
        }

        
        
        

        


        internal static AttitudeModInputs ReadInputs(int turnNo)
        {
            var i = new AttitudeModInputs();
            i.TurnNo = turnNo;
            i.Malenyevist = ReadNum(VoteAttitudeMods.VarMalenyevist);
            i.Capitalist = ReadNum(VoteAttitudeMods.VarCapitalist);
            i.Sollist = ReadNum(VoteAttitudeMods.VarSollist);
            i.Democratic = ReadNum(VoteAttitudeMods.VarDemocratic);
            i.EconomyIndicator = ReadNum(VoteAttitudeMods.VarEconomyIndicator);
            i.CountryUnrest = ReadNum(VoteAttitudeMods.VarCountryUnrest);
            i.PublicOpinion = ReadNum(VoteAttitudeMods.VarPublicOpinion);
            i.BludishOpinion = ReadNum(VoteAttitudeMods.VarBludishOpinion);
            i.ReformAssemblyVote = ReadNum(VoteAttitudeMods.VarReformAssemblyVote);
            i.ReformCourtVote = ReadNum(VoteAttitudeMods.VarReformCourtVote);
            i.OligarchAlly = ReadBool01(VoteAttitudeMods.VarOligarchAlly);
            i.OligarchEnemy = ReadBool01(VoteAttitudeMods.VarOligarchEnemy);
            i.Reformist = ReadBool01(VoteAttitudeMods.VarReformistPath);
            i.Dictator = ReadBool01(VoteAttitudeMods.VarDictatorPath);
            i.Autocrat = ReadBool01(VoteAttitudeMods.VarAutocratPath);
            i.Emergency = ReadBool01(VoteAttitudeMods.VarEmergency);
            i.AutocratCourtVoteSuccess = ReadBool01(VoteAttitudeMods.VarAutocratCourtVoteSuccess);
            i.ReformProposalOpen = ReadBool01(VoteAttitudeMods.VarReformProposalOpen);
            i.ReformistIntention = ReadBool01(VoteAttitudeMods.VarReformistIntention);
            i.DictatorIntention = ReadBool01(VoteAttitudeMods.VarDictatorIntention);
            i.AutocratIntention = ReadBool01(VoteAttitudeMods.VarAutocratIntention);
            int? a = ReadBool01(VoteAttitudeMods.VarNfpDealA);
            int? b = ReadBool01(VoteAttitudeMods.VarNfpDealB);
            i.NfpDeal = (a == 1 || b == 1) ? (int?)1 : ((a == 0 && b == 0) ? (int?)0 : (int?)null);

            
            bool draft = i.ReformProposalOpen == 1;
            i.VetoLimited = Mirror(draft, VoteAttitudeMods.VarPolicyVetoLimited, VoteAttitudeMods.VarReformVetoLimited);
            i.VetoLoophole = Mirror(draft, VoteAttitudeMods.VarPolicyVetoLoophole, VoteAttitudeMods.VarReformVetoLoophole);
            i.VetoRemoved = Mirror(draft, VoteAttitudeMods.VarPolicyVetoRemoved, VoteAttitudeMods.VarReformVetoRemoved);
            i.AmendmentNoCourt = Mirror(draft, VoteAttitudeMods.VarPolicyAmendmentNoCourt, VoteAttitudeMods.VarReformAmendmentNoCourt);
            i.Threshold15 = Mirror(draft, VoteAttitudeMods.VarPolicyThreshold15, VoteAttitudeMods.VarReformThreshold15);
            i.Threshold8 = Mirror(draft, VoteAttitudeMods.VarPolicyThreshold8, VoteAttitudeMods.VarReformThreshold8);
            i.Threshold3 = Mirror(draft, VoteAttitudeMods.VarPolicyThreshold3, VoteAttitudeMods.VarReformThreshold3);
            i.DecreeStronger = Mirror(draft, VoteAttitudeMods.VarPolicyDecreeStronger, VoteAttitudeMods.VarReformDecreeStronger);
            i.DecreeWeaker = Mirror(draft, VoteAttitudeMods.VarPolicyDecreeWeaker, VoteAttitudeMods.VarReformDecreeWeaker);
            i.DecreeRemoved = Mirror(draft, VoteAttitudeMods.VarPolicyDecreeRemoved, VoteAttitudeMods.VarReformDecreeRemoved);
            i.JudgesImpeachmentPresident = Mirror(draft, VoteAttitudeMods.VarPolicyJudgesPresident, VoteAttitudeMods.VarReformJudgesPresident);
            i.HonoraryAbolished = Mirror(draft, VoteAttitudeMods.VarPolicyHonoraryAbolished, VoteAttitudeMods.VarReformHonoraryAbolished);
            i.HonoraryNoImmunity = Mirror(draft, VoteAttitudeMods.VarPolicyHonoraryNoImmunity, VoteAttitudeMods.VarReformHonoraryNoImmunity);
            i.TermLimits2 = Mirror(draft, VoteAttitudeMods.VarPolicyTermLimits2, VoteAttitudeMods.VarReformTermLimits2);
            i.OrderAuthority = Mirror(draft, VoteAttitudeMods.VarPolicyOrderAuthority, VoteAttitudeMods.VarReformOrderAuthority);
            i.OrderSuspendedProtests = Mirror(draft, VoteAttitudeMods.VarPolicyOrderProtests, VoteAttitudeMods.VarReformOrderProtests);
            i.OrderDetention = Mirror(draft, VoteAttitudeMods.VarPolicyOrderDetention, VoteAttitudeMods.VarReformOrderDetention);
            
            i.OldGuardContent = ReadBool01(VoteAttitudeMods.VarOldGuardContent);
            i.AutocratSetUpMeeting = ReadBool01(VoteAttitudeMods.VarAutocratSetUpMeeting);
            i.ExtendEmergencyTurn05 = ReadBool01(VoteAttitudeMods.VarExtendT05);
            i.ExtendEmergencyTurn08 = ReadBool01(VoteAttitudeMods.VarExtendT08);
            return i;
        }

        
        private static int? Mirror(bool draft, string policyVar, string reformVar)
        {
            return ReadBool01(draft ? reformVar : policyVar);
        }

        




        internal static int? ReadIntOrBool(string name)
        {
            int? n = ReadNum(name);
            if (n.HasValue) return n;
            return ReadBool01(name);
        }

        
        private static int? ReadNum(string name)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (!ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how)) return null;
                int v;
                if (int.TryParse((raw ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                    return v;
                return null;
            }
            catch { return null; }
        }

        



        private static int? ReadBool01(string name)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (!ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how)) return null;
                string t = (raw ?? "").Trim();
                if (string.Equals(t, "true", StringComparison.OrdinalIgnoreCase)) return 1;
                if (string.Equals(t, "false", StringComparison.OrdinalIgnoreCase)) return 0;
                return null;
            }
            catch { return null; }
        }

        
        
        

        internal static AttitudeModCfg CurrentCfg()
        {
            var c = AttitudeModCfg.Default;
            try
            {
                c.Ideo = OIConfig.VoteAttModIdeo != null && OIConfig.VoteAttModIdeo.Value;
                c.Econ = OIConfig.VoteAttModEcon != null && OIConfig.VoteAttModEcon.Value;
                c.Unrest = OIConfig.VoteAttModUnrest != null && OIConfig.VoteAttModUnrest.Value;
                c.Route = OIConfig.VoteAttModRoute != null && OIConfig.VoteAttModRoute.Value;
                c.Clause = OIConfig.VoteAttModClause != null && OIConfig.VoteAttModClause.Value;
                c.Inertia = OIConfig.VoteAttModInertia != null && OIConfig.VoteAttModInertia.Value;
                c.SlopeClamp = OIConfig.VoteAttModSlopeClamp != null && OIConfig.VoteAttModSlopeClamp.Value;
            }
            catch { }
            return c;
        }

        
        
        

        private static string V(int? v)
        {
            return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "?";
        }

        private static string J(int[] a)
        {
            if (a == null) return "（无）";
            var sb = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(a[i].ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        private static void LogOnce(int turnNo, AttitudeModInputs i, AttitudeModCfg cfg)
        {
            if (_log == null) return;
            try
            {
                int missing = 0;
                if (!i.Malenyevist.HasValue) missing++;
                if (!i.Capitalist.HasValue) missing++;
                if (!i.Sollist.HasValue) missing++;
                if (!i.Democratic.HasValue) missing++;
                if (!i.EconomyIndicator.HasValue) missing++;
                if (!i.CountryUnrest.HasValue) missing++;
                if (!i.PublicOpinion.HasValue) missing++;
                if (!i.BludishOpinion.HasValue) missing++;
                if (!i.ReformAssemblyVote.HasValue) missing++;
                if (!i.ReformCourtVote.HasValue) missing++;
                if (!i.OligarchAlly.HasValue) missing++;
                if (!i.OligarchEnemy.HasValue) missing++;
                if (!i.Reformist.HasValue) missing++;
                if (!i.Dictator.HasValue) missing++;
                if (!i.Autocrat.HasValue) missing++;
                if (!i.Emergency.HasValue) missing++;
                if (!i.NfpDeal.HasValue) missing++;
                if (!i.ReformProposalOpen.HasValue) missing++;
                if (!i.AutocratCourtVoteSuccess.HasValue) missing++;
                if (!i.ReformistIntention.HasValue) missing++;
                if (!i.DictatorIntention.HasValue) missing++;
                if (!i.AutocratIntention.HasValue) missing++;
                if (!i.DecreeStronger.HasValue) missing++;
                if (!i.OrderAuthority.HasValue) missing++;

                var sb = new StringBuilder();
                sb.Append("[OI][vote][att] 动态修正｜回合=").Append(turnNo.ToString(CultureInfo.InvariantCulture))
                  .Append(" 路线=").Append(VoteAttitudeMods.RouteText(_eff.RouteKind))
                  .Append(_eff.RouteConflict ? "(互斥已裁决)" : "")
                  .Append(" 阶段=").Append(_eff.Stage == 1 ? "草案期(×0.5)" : "生效期(×1.0)")
                  .Append(" 紧急=").Append(_eff.Emergency == 1 ? "开" : "关")
                  .Append(_eff.Shock ? " ★跃迁脉冲" : "")
                  .Append("｜Mal=").Append(V(i.Malenyevist))
                  .Append(" Cap=").Append(V(i.Capitalist))
                  .Append(" Sol=").Append(V(i.Sollist))
                  .Append(" Dem=").Append(V(i.Democratic))
                  .Append(" ED=").Append(V(i.EconomyIndicator))
                  .Append(" 动乱=").Append(V(i.CountryUnrest))
                  .Append(" 路线旗=").Append(V(i.Reformist)).Append("/").Append(V(i.Dictator))
                  .Append("/").Append(V(i.Autocrat)).Append("/").Append(V(i.Emergency))
                  .Append(" 草案期=").Append(V(i.ReformProposalOpen))
                  .Append(" 意向=").Append(V(i.ReformistIntention)).Append("/").Append(V(i.DictatorIntention))
                  .Append("/").Append(V(i.AutocratIntention))
                  .Append(" 条款(当前层)=")
                  .Append(V(i.VetoLimited)).Append("/").Append(V(i.VetoLoophole)).Append("/").Append(V(i.VetoRemoved))
                  .Append("/").Append(V(i.AmendmentNoCourt)).Append("/").Append(V(i.Threshold15))
                  .Append("/").Append(V(i.Threshold8)).Append("/").Append(V(i.Threshold3))
                  .Append("/").Append(V(i.DecreeStronger)).Append("/").Append(V(i.DecreeWeaker))
                  .Append("/").Append(V(i.DecreeRemoved)).Append("/").Append(V(i.JudgesImpeachmentPresident))
                  .Append("/").Append(V(i.HonoraryAbolished)).Append("/").Append(V(i.HonoraryNoImmunity))
                  .Append("/").Append(V(i.TermLimits2))
                  .Append(" 措施=").Append(V(i.OrderAuthority)).Append("/").Append(V(i.OrderSuspendedProtests))
                  .Append("/").Append(V(i.OrderDetention))
                  .Append(" 联动=").Append(V(i.OldGuardContent)).Append("/").Append(V(i.AutocratSetUpMeeting))
                  .Append(" 续期=").Append(V(i.ExtendEmergencyTurn05)).Append("/").Append(V(i.ExtendEmergencyTurn08))
                  .Append(" 默契=").Append(V(i.NfpDeal))
                  
                  
                  
                  .Append("｜※未用(只读·不参与计算·贡献恒 0) 民意=").Append(V(i.PublicOpinion))
                  .Append(" 布尔德=").Append(V(i.BludishOpinion))
                  .Append(" 宪改票=").Append(V(i.ReformAssemblyVote)).Append("/").Append(V(i.ReformCourtVote))
                  .Append(" 寡头=").Append(V(i.OligarchAlly)).Append("/").Append(V(i.OligarchEnemy))
                  .Append("｜缺=").Append(missing.ToString(CultureInfo.InvariantCulture))
                  .Append("｜开关=").Append(cfg.Ideo ? "I" : "-").Append(cfg.Econ ? "E" : "-")
                  .Append(cfg.Unrest ? "U" : "-").Append(cfg.Route ? "R" : "-").Append(cfg.Clause ? "C" : "-")
                  .Append(cfg.Inertia ? "i" : "-").Append(cfg.SlopeClamp ? "s" : "-")
                  .Append("｜命中=").Append(_par.HitKeys ?? "")
                  .Append("｜议会Σ=").Append(J(_eff.ParliamentClamped))
                  .Append(" 法院Σ=").Append(J(_eff.CourtClamped))
                  .Append("｜算=").Append(_computeCount.ToString(CultureInfo.InvariantCulture))
                  .Append(" 读=").Append(_readCount.ToString(CultureInfo.InvariantCulture));
                string line = sb.ToString();
                if (!string.Equals(_lastLine, line, StringComparison.Ordinal))
                {
                    _lastLine = line;
                    _log.LogInfo(line);
                }
            }
            catch { }
        }
    }
}
