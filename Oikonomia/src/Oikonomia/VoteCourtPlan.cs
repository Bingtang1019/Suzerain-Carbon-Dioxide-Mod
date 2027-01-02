using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Oikonomia
{
    
    internal delegate int? CourtIntReader(string variable);

    


    internal delegate bool CourtIntWriter(string variable, int value);

    
    internal struct CourtOutcome
    {
        
        internal bool Ran;
        
        internal bool Complete;
        internal int TurnNo;
        internal bool Emergency;
        internal bool Dictator;
        internal bool Reformist;
        
        internal int Bribe;
        internal bool BribeKnown;
        
        internal int[] Modifier;
        
        internal int[] CourtBase;
        
        internal bool CourtBaseKnown;
        
        internal int[] Att;
        


        internal int[] DynMod;
        
        internal bool DynKnown;
        
        internal int[] BlocYes;
        
        internal int Yes;
        
        internal bool Pass;
        
        internal int Wrote;
        
        internal bool Verified;
        internal string Message;
        



        internal bool? HeronConvinced;
        internal bool? IsabelConvinced;
        internal bool? NiaConvinced;
        
        internal bool? HawkerReplaced;
        
        internal bool SupportKnown;
    }

    







    internal struct CourtSupport
    {
        

        internal bool? Heron;
        

        internal bool? Isabel;
        
        internal bool? Nia;
        
        internal bool? HawkerReplaced;

        
        internal bool Known
        {
            get { return Heron.HasValue && Isabel.HasValue && Nia.HasValue && HawkerReplaced.HasValue; }
        }
    }

    



































































    internal static class VoteCourtPlan
    {
        
        
        

        
        internal const int BlocCount = 4;

        
        internal const int SecondTurnNo = 2;

        
        
        internal const int EmergencyOldGuardModifier = 2;
        
        internal const int EmergencyCentristModifier = 1;
        
        internal const int EmergencyReformistModifier = -2;
        
        internal const int NoEmergencyOldGuardModifier = -2;
        
        internal const int NoEmergencyOldGuardModifierTurn1 = 0;
        
        internal const int NoEmergencyCentristModifier = 0;
        
        internal const int ReformistDictatorModifier = -2;
        
        internal const int ReformistReformistModifier = 2;
        
        internal const int ReformistNoneModifier = 0;

        










        internal static readonly int[] CourtBribeCap4 = new int[] { 2, 0, 1, 1 };

        
        
        internal const string CourtAttVarPrefix = "BaseGame.OI_CourtAtt_";

        

















        internal const string CourtBaseVarPrefix = "BaseGame.OI_CourtBase_";

        





        internal const int CourtBaseMin = -3;
        
        internal const int CourtBaseMax = 3;

        
        internal static string AttVar(string decreeName, int bloc4)
        {
            return CourtAttVarPrefix + VoteUiData.ShortDecree(decreeName ?? "") + "_"
                 + (bloc4 + 1).ToString(CultureInfo.InvariantCulture);
        }

        



        internal static string CourtBaseVar(string decreeName, int bloc4)
        {
            return CourtBaseVarPrefix + VoteUiData.ShortDecree(decreeName ?? "") + "_"
                 + (bloc4 + 1).ToString(CultureInfo.InvariantCulture);
        }

        
        internal static string[] CourtBaseVars(string decreeName)
        {
            var a = new string[BlocCount];
            for (int b = 0; b < BlocCount; b++) a[b] = CourtBaseVar(decreeName, b);
            return a;
        }

        
        internal static string YesVar(string decreeName)
        {
            return VotePanelPlan.CourtYesVar(decreeName);
        }

        
        internal static string[] AllVars(string decreeName)
        {
            var a = new string[BlocCount + 1];
            for (int b = 0; b < BlocCount; b++) a[b] = AttVar(decreeName, b);
            a[BlocCount] = YesVar(decreeName);
            return a;
        }

        
        
        
        
        
        
        
        
        
        
        
        internal const string HeronConvincedVar = "BaseGame.Reform_Reform_Heron_Convinced";
        
        internal const string IsabelConvincedVar = "BaseGame.Reform_Reform_Isabel_Convinced";
        
        internal const string NiaConvincedVarA = "BaseGameIsolated.Turn07_A_Reformist_ConvinceCourt_NiaHub_A";
        
        internal const string NiaConvincedVarB = "BaseGameIsolated.Turn07_A_Reformist_ConvinceCourt_NiaHub_B";
        
        internal const string NiaConvincedVarC = "BaseGameIsolated.Turn07_A_Reformist_ConvinceCourt_NiaHub_C";
        
        internal const string HawkerInOfficeVar = "BaseGame.ChiefJustice_OrsoHawker";

        
        
        

        





        internal static int Modifier(int bloc4, int turnNo, bool emergency, bool dictator, bool reformist)
        {
            if (emergency)
            {
                
                
                switch (bloc4)
                {
                    case 0: return EmergencyOldGuardModifier;   
                    case 1: return EmergencyOldGuardModifier;   
                    case 2: return EmergencyCentristModifier;   
                    case 3: return EmergencyReformistModifier;  
                    default: return 0;
                }
            }
            switch (bloc4)
            {
                case 0:   
                case 1:   
                    return turnNo >= SecondTurnNo ? NoEmergencyOldGuardModifier : NoEmergencyOldGuardModifierTurn1;
                case 2:   
                    return NoEmergencyCentristModifier;
                case 3:   
                    
                    if (dictator) return ReformistDictatorModifier;
                    if (reformist) return ReformistReformistModifier;
                    return ReformistNoneModifier;
                default:
                    return 0;
            }
        }

        
        internal static int BribeBonus(int bloc4, int tier)
        {
            if (bloc4 < 0 || bloc4 >= CourtBribeCap4.Length) return 0;
            if (tier <= 0) return 0;
            int cap = CourtBribeCap4[bloc4];
            return tier < cap ? tier : cap;
        }

        
        
        

        
        internal const int SupportFloorAttitude = 1;

        
        internal const int HawkerReplacedBonus = 1;

        



        internal static bool SupportFlagOn(int bloc4, CourtSupport support)
        {
            switch (bloc4)
            {
                case 1: return support.Heron == true;     
                case 2: return support.Isabel == true;    
                case 3: return support.Nia == true;       
                default: return false;                    
            }
        }

        
        internal static int ApplySupportFloor(int bloc4, int attitude, CourtSupport support)
        {
            if (!SupportFlagOn(bloc4, support)) return attitude;
            return attitude < SupportFloorAttitude ? SupportFloorAttitude : attitude;
        }

        
        internal static int HawkerReplacedBonusFor(int bloc4, CourtSupport support)
        {
            if (bloc4 != 0) return 0;
            return support.HawkerReplaced == true ? HawkerReplacedBonus : 0;
        }

        
        internal static int CourtBaseOf(int[] courtBase4, int bloc4)
        {
            if (courtBase4 == null || bloc4 < 0 || bloc4 >= courtBase4.Length) return 0;
            return courtBase4[bloc4];
        }

        
        internal static int Attitude(int bloc4, int turnNo, bool emergency, bool dictator, bool reformist, int tier)
        {
            return Attitude(bloc4, turnNo, emergency, dictator, reformist, tier, null);
        }

        





        internal static int Attitude(int bloc4, int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            int[] courtBase4)
        {
            return Attitude(bloc4, turnNo, emergency, dictator, reformist, tier, courtBase4, null);
        }

        




        internal static int Attitude(int bloc4, int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            int[] courtBase4, int[] dynMod4)
        {
            return Attitude(bloc4, turnNo, emergency, dictator, reformist, tier, courtBase4, dynMod4,
                default(CourtSupport));
        }

        









        internal static int Attitude(int bloc4, int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            int[] courtBase4, int[] dynMod4, CourtSupport support)
        {
            int dyn = (dynMod4 != null && bloc4 >= 0 && bloc4 < dynMod4.Length) ? dynMod4[bloc4] : 0;
            int att = VoteModelPlan.ClampAttitude(
                Modifier(bloc4, turnNo, emergency, dictator, reformist)
                + CourtBaseOf(courtBase4, bloc4) + VoteAttitudeMods.ClampCourt(dyn) + BribeBonus(bloc4, tier)
                + HawkerReplacedBonusFor(bloc4, support));
            return ApplySupportFloor(bloc4, att, support);
        }

        




        internal static int BlocYesSeats(int bloc4, int attitude)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Seats.Length) return 0;
            int seats = VoteModelPlan.CourtBloc4Seats[bloc4];
            int a = VoteModelPlan.ClampAttitude(attitude);
            
            int yes = seats >= 3 ? a + 1 : a;
            if (yes < 0) yes = 0;
            if (yes > seats) yes = seats;
            return yes;
        }

        
        internal static int SeatSum()
        {
            int s = 0;
            for (int b = 0; b < VoteModelPlan.CourtBloc4Seats.Length; b++) s += VoteModelPlan.CourtBloc4Seats[b];
            return s;
        }

        
        internal static int CourtYes(int[] att4)
        {
            if (att4 == null) return 0;
            int n = Math.Min(att4.Length, BlocCount);
            int sum = 0;
            for (int b = 0; b < n; b++) sum += BlocYesSeats(b, att4[b]);
            return sum;
        }

        
        internal static bool CourtPasses(int yes)
        {
            return yes >= VoteUiData.CourtThreshold;
        }

        


        internal static void Compute(int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            out int[] modifiers, out int[] attitudes, out int[] blocYes, out int yes)
        {
            Compute(turnNo, emergency, dictator, reformist, tier, null,
                out modifiers, out attitudes, out blocYes, out yes);
        }

        




        internal static void Compute(int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            int[] courtBase4,
            out int[] modifiers, out int[] attitudes, out int[] blocYes, out int yes)
        {
            Compute(turnNo, emergency, dictator, reformist, tier, courtBase4, null,
                out modifiers, out attitudes, out blocYes, out yes);
        }

        




        internal static void Compute(int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            int[] courtBase4, int[] dynMod4,
            out int[] modifiers, out int[] attitudes, out int[] blocYes, out int yes)
        {
            Compute(turnNo, emergency, dictator, reformist, tier, courtBase4, dynMod4, default(CourtSupport),
                out modifiers, out attitudes, out blocYes, out yes);
        }

        




        internal static void Compute(int turnNo, bool emergency, bool dictator, bool reformist, int tier,
            int[] courtBase4, int[] dynMod4, CourtSupport support,
            out int[] modifiers, out int[] attitudes, out int[] blocYes, out int yes)
        {
            modifiers = new int[BlocCount];
            attitudes = new int[BlocCount];
            blocYes = new int[BlocCount];
            for (int b = 0; b < BlocCount; b++)
            {
                modifiers[b] = Modifier(b, turnNo, emergency, dictator, reformist);
                int dyn = (dynMod4 != null && b < dynMod4.Length) ? VoteAttitudeMods.ClampCourt(dynMod4[b]) : 0;
                int att = VoteModelPlan.ClampAttitude(
                    modifiers[b] + CourtBaseOf(courtBase4, b) + dyn + BribeBonus(b, tier)
                    + HawkerReplacedBonusFor(b, support));
                attitudes[b] = ApplySupportFloor(b, att, support);
                blocYes[b] = BlocYesSeats(b, attitudes[b]);
            }
            yes = 0;
            for (int b = 0; b < BlocCount; b++) yes += blocYes[b];
        }

        
        
        

        











        internal static CourtOutcome Sync(string decreeName, int turnNo,
            bool? emergency, bool? dictator, bool? reformist, int? bribeTier,
            CourtIntReader reader, CourtIntWriter writer, int[] precomputedDynMods = null,
            CourtSupport support = default(CourtSupport))
        {
            var o = new CourtOutcome();
            o.Modifier = new int[BlocCount];
            o.CourtBase = new int[BlocCount];
            o.Att = new int[BlocCount];
            o.BlocYes = new int[BlocCount];
            o.DynMod = new int[BlocCount];
            o.TurnNo = turnNo;
            o.Bribe = bribeTier.HasValue ? bribeTier.Value : 0;
            o.BribeKnown = bribeTier.HasValue;
            
            
            
            o.HeronConvinced = support.Heron;
            o.IsabelConvinced = support.Isabel;
            o.NiaConvinced = support.Nia;
            o.HawkerReplaced = support.HawkerReplaced;
            o.SupportKnown = support.Known;

            if (string.IsNullOrEmpty(decreeName))
            {
                o.Message = "最高法院计票｜法令名为空 ⇒ 不算";
                return o;
            }
            if (reader == null || writer == null)
            {
                o.Message = "最高法院计票｜D=" + VoteUiData.ShortDecree(decreeName) + " 读/写回调缺失 ⇒ 不算";
                return o;
            }
            o.Ran = true;

            if (turnNo < 1 || !emergency.HasValue || !dictator.HasValue || !reformist.HasValue)
            {
                o.Complete = false;
                o.Message = "最高法院计票｜D=" + VoteUiData.ShortDecree(decreeName)
                    + " 基础输入未知（回合=" + (turnNo < 1 ? "?" : turnNo.ToString(CultureInfo.InvariantCulture))
                    + " 紧急=" + FlagText(emergency)
                    + " 独裁=" + FlagText(dictator)
                    + " 民主=" + FlagText(reformist)
                    + "）⇒ 本次不写（不改动旧值）";
                return o;
            }
            o.Complete = true;
            o.Emergency = emergency.Value;
            o.Dictator = dictator.Value;
            o.Reformist = reformist.Value;

            
            
            
            bool courtBaseKnown = true;
            for (int b = 0; b < BlocCount; b++)
            {
                int? bv = SafeRead(reader, CourtBaseVar(decreeName, b));
                if (bv.HasValue) o.CourtBase[b] = bv.Value;
                else { o.CourtBase[b] = 0; courtBaseKnown = false; }
            }
            o.CourtBaseKnown = courtBaseKnown;

            
            
            int[] dynMods = new int[BlocCount];
            bool dynKnown = true;
            if (precomputedDynMods != null && precomputedDynMods.Length >= BlocCount)
            {
                for (int b = 0; b < BlocCount; b++) dynMods[b] = VoteAttitudeMods.ClampCourt(precomputedDynMods[b]);
            }
            else
            {
                AttitudeModInputs mi = ReadModInputs(reader, turnNo);
                AttitudeModBreakdown md = VoteAttitudeMods.Court(mi, AttitudeModCfg.Default);
                for (int b = 0; b < BlocCount; b++) dynMods[b] = VoteAttitudeMods.ClampCourt(md.Sum[b]);
                dynKnown = ModInputsKnown(mi);
            }
            o.DynMod = dynMods;
            o.DynKnown = dynKnown;

            int yes;
            int[] modifiers, att, blocYes;
            Compute(turnNo, o.Emergency, o.Dictator, o.Reformist, o.Bribe, o.CourtBase, dynMods, support,
                out modifiers, out att, out blocYes, out yes);
            o.Modifier = modifiers;
            o.Att = att;
            o.BlocYes = blocYes;
            o.Yes = yes;
            o.Pass = CourtPasses(yes);

            
            int wrote = 0;
            bool allOk = true;
            for (int b = 0; b < BlocCount; b++)
            {
                string name = AttVar(decreeName, b);
                int? cur = SafeRead(reader, name);
                if (!(cur.HasValue && cur.Value == o.Att[b]))
                {
                    if (SafeWrite(writer, name, o.Att[b])) wrote++;
                }
                int? back = SafeRead(reader, name);
                if (!back.HasValue || back.Value != o.Att[b]) allOk = false;
            }
            {
                string name = YesVar(decreeName);
                int? cur = SafeRead(reader, name);
                if (!(cur.HasValue && cur.Value == o.Yes))
                {
                    if (SafeWrite(writer, name, o.Yes)) wrote++;
                }
                int? back = SafeRead(reader, name);
                if (!back.HasValue || back.Value != o.Yes) allOk = false;
            }
            o.Wrote = wrote;
            o.Verified = allOk;
            o.Message = BuildMessage(decreeName, o);
            return o;
        }

        private static int? SafeRead(CourtIntReader reader, string name)
        {
            try { return reader(name); } catch { return null; }
        }

        


        private static AttitudeModInputs ReadModInputs(CourtIntReader reader, int turnNo)
        {
            var i = new AttitudeModInputs();
            i.TurnNo = turnNo;
            if (reader == null) return i;
            i.Malenyevist = SafeRead(reader, VoteAttitudeMods.VarMalenyevist);
            i.Capitalist = SafeRead(reader, VoteAttitudeMods.VarCapitalist);
            i.Sollist = SafeRead(reader, VoteAttitudeMods.VarSollist);
            i.Democratic = SafeRead(reader, VoteAttitudeMods.VarDemocratic);
            i.EconomyIndicator = SafeRead(reader, VoteAttitudeMods.VarEconomyIndicator);
            i.CountryUnrest = SafeRead(reader, VoteAttitudeMods.VarCountryUnrest);
            i.PublicOpinion = SafeRead(reader, VoteAttitudeMods.VarPublicOpinion);
            i.BludishOpinion = SafeRead(reader, VoteAttitudeMods.VarBludishOpinion);
            i.ReformAssemblyVote = SafeRead(reader, VoteAttitudeMods.VarReformAssemblyVote);
            i.ReformCourtVote = SafeRead(reader, VoteAttitudeMods.VarReformCourtVote);
            i.OligarchAlly = SafeRead(reader, VoteAttitudeMods.VarOligarchAlly);
            i.OligarchEnemy = SafeRead(reader, VoteAttitudeMods.VarOligarchEnemy);
            i.Reformist = SafeRead(reader, VoteAttitudeMods.VarReformistPath);
            i.Dictator = SafeRead(reader, VoteAttitudeMods.VarDictatorPath);
            i.Autocrat = SafeRead(reader, VoteAttitudeMods.VarAutocratPath);
            i.Emergency = SafeRead(reader, VoteAttitudeMods.VarEmergency);
            i.AutocratCourtVoteSuccess = SafeRead(reader, VoteAttitudeMods.VarAutocratCourtVoteSuccess);
            i.ReformProposalOpen = SafeRead(reader, VoteAttitudeMods.VarReformProposalOpen);
            i.ReformistIntention = SafeRead(reader, VoteAttitudeMods.VarReformistIntention);
            i.DictatorIntention = SafeRead(reader, VoteAttitudeMods.VarDictatorIntention);
            i.AutocratIntention = SafeRead(reader, VoteAttitudeMods.VarAutocratIntention);
            int? a = SafeRead(reader, VoteAttitudeMods.VarNfpDealA);
            int? b = SafeRead(reader, VoteAttitudeMods.VarNfpDealB);
            i.NfpDeal = (a == 1 || b == 1) ? (int?)1 : ((a == 0 && b == 0) ? (int?)0 : (int?)null);

            bool draft = i.ReformProposalOpen == 1;
            i.VetoLimited = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyVetoLimited, VoteAttitudeMods.VarReformVetoLimited);
            i.VetoLoophole = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyVetoLoophole, VoteAttitudeMods.VarReformVetoLoophole);
            i.VetoRemoved = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyVetoRemoved, VoteAttitudeMods.VarReformVetoRemoved);
            i.AmendmentNoCourt = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyAmendmentNoCourt, VoteAttitudeMods.VarReformAmendmentNoCourt);
            i.Threshold15 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyThreshold15, VoteAttitudeMods.VarReformThreshold15);
            i.Threshold8 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyThreshold8, VoteAttitudeMods.VarReformThreshold8);
            i.Threshold3 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyThreshold3, VoteAttitudeMods.VarReformThreshold3);
            i.DecreeStronger = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyDecreeStronger, VoteAttitudeMods.VarReformDecreeStronger);
            i.DecreeWeaker = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyDecreeWeaker, VoteAttitudeMods.VarReformDecreeWeaker);
            i.DecreeRemoved = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyDecreeRemoved, VoteAttitudeMods.VarReformDecreeRemoved);
            i.JudgesImpeachmentPresident = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyJudgesPresident, VoteAttitudeMods.VarReformJudgesPresident);
            i.HonoraryAbolished = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyHonoraryAbolished, VoteAttitudeMods.VarReformHonoraryAbolished);
            i.HonoraryNoImmunity = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyHonoraryNoImmunity, VoteAttitudeMods.VarReformHonoraryNoImmunity);
            i.TermLimits2 = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyTermLimits2, VoteAttitudeMods.VarReformTermLimits2);
            i.OrderAuthority = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyOrderAuthority, VoteAttitudeMods.VarReformOrderAuthority);
            i.OrderSuspendedProtests = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyOrderProtests, VoteAttitudeMods.VarReformOrderProtests);
            i.OrderDetention = MirrorRead(reader, draft, VoteAttitudeMods.VarPolicyOrderDetention, VoteAttitudeMods.VarReformOrderDetention);
            i.OldGuardContent = SafeRead(reader, VoteAttitudeMods.VarOldGuardContent);
            i.AutocratSetUpMeeting = SafeRead(reader, VoteAttitudeMods.VarAutocratSetUpMeeting);
            i.ExtendEmergencyTurn05 = SafeRead(reader, VoteAttitudeMods.VarExtendT05);
            i.ExtendEmergencyTurn08 = SafeRead(reader, VoteAttitudeMods.VarExtendT08);
            return i;
        }

        private static int? MirrorRead(CourtIntReader reader, bool draft, string policyVar, string reformVar)
        {
            return VoteAttitudeMods.MirrorPick(
                SafeRead(reader, policyVar), SafeRead(reader, reformVar), draft);
        }

        
        private static bool ModInputsKnown(AttitudeModInputs i)
        {
            return i.Malenyevist.HasValue && i.Capitalist.HasValue && i.Sollist.HasValue && i.Democratic.HasValue
                && i.EconomyIndicator.HasValue && i.CountryUnrest.HasValue
                && i.Reformist.HasValue && i.Dictator.HasValue && i.Autocrat.HasValue
                && i.Emergency.HasValue && i.ReformProposalOpen.HasValue;
        }

        private static bool SafeWrite(CourtIntWriter writer, string name, int value)
        {
            try { return writer(name, value); } catch { return false; }
        }

        private static string FlagText(bool? v)
        {
            return v.HasValue ? (v.Value ? "true" : "false") : "?";
        }

        private static string AttList(int[] a)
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

        private static string YesList(int[] a)
        {
            if (a == null) return "（无）";
            var sb = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append("/");
                sb.Append(a[i].ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        
        internal static string BuildMessage(string decreeName, CourtOutcome o)
        {
            var sb = new StringBuilder();
            sb.Append("最高法院计票｜D=").Append(VoteUiData.ShortDecree(decreeName ?? ""))
              .Append(" 回合=").Append(o.TurnNo.ToString(CultureInfo.InvariantCulture))
              .Append(" 紧急=").Append(o.Emergency ? "true" : "false")
              .Append(" 独裁=").Append(o.Dictator ? "true" : "false")
              .Append(" 民主=").Append(o.Reformist ? "true" : "false")
              .Append(" 贿赂=").Append(o.Bribe.ToString(CultureInfo.InvariantCulture))
              .Append(o.BribeKnown ? "" : "(读不到⇒按0)")
              .Append("｜法案基础=").Append(AttList(o.CourtBase))
              .Append(o.CourtBaseKnown ? "" : "(读不到⇒按0)")
              .Append(" 修正=").Append(AttList(o.Modifier))
              .Append(" 动态=").Append(AttList(o.DynMod))
              .Append(o.DynKnown ? "" : "(读不到⇒按0)")
              
              .Append("｜支持旗 heron=").Append(FlagText(o.HeronConvinced))
              .Append(" isabel=").Append(FlagText(o.IsabelConvinced))
              .Append(" nia=").Append(FlagText(o.NiaConvinced))
              .Append(" hawkerReplaced=").Append(FlagText(o.HawkerReplaced))
              .Append(o.SupportKnown ? "" : "(读不到⇒按false)")
              .Append(" 态度=").Append(AttList(o.Att))
              .Append(" 票=").Append(YesList(o.BlocYes))
              .Append(" ⇒ 合宪=").Append(o.Yes.ToString(CultureInfo.InvariantCulture))
              .Append('/').Append(SeatSum().ToString(CultureInfo.InvariantCulture))
              .Append(" 门槛 ").Append(VoteUiData.CourtThreshold.ToString(CultureInfo.InvariantCulture))
              .Append(o.Pass ? " ⇒ 合宪 ✓" : " ⇒ 违宪")
              .Append("｜写=").Append(o.Wrote.ToString(CultureInfo.InvariantCulture))
              .Append(" 回读=").Append(o.Verified ? "✓" : "✘");
            return sb.ToString();
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            string why;

            
            
            int blocCount = VoteModelPlan.CourtBloc4Count;
            if (blocCount != BlocCount)
                errs.Add("4 仓个数=" + blocCount + "（应 " + BlocCount + "）");
            if (VoteModelPlan.CourtBloc4Seats.Length != BlocCount)
                errs.Add("4 仓席数数组长=" + VoteModelPlan.CourtBloc4Seats.Length + "（应 " + BlocCount + "）");
            if (SeatSum() != VoteUiData.CourtSeats)
                errs.Add("4 仓合计=" + SeatSum() + "（应 " + VoteUiData.CourtSeats + "）");
            int courtThr = VoteUiData.CourtThreshold;
            if (courtThr != 6)
                errs.Add("法院门槛=" + courtThr + "（应 6，本轮不动）");

            
            {
                int[] att = new int[] { -2, -1, 0, 1, 2 };
                int[] want3 = new int[] { 0, 0, 1, 2, 3 };
                for (int i = 0; i < att.Length; i++)
                {
                    int got = BlocYesSeats(0, att[i]);      
                    if (got != want3[i])
                        errs.Add("3 席仓 态度 " + att[i] + " ⇒ 票=" + got + "（人类表：" + want3[i] + "）");
                    int got2 = BlocYesSeats(2, att[i]);     
                    if (got2 != want3[i])
                        errs.Add("中间 态度 " + att[i] + " ⇒ 票=" + got2 + "（人类表：" + want3[i] + "）");
                    int got3 = BlocYesSeats(3, att[i]);     
                    if (got3 != want3[i])
                        errs.Add("改革 态度 " + att[i] + " ⇒ 票=" + got3 + "（人类表：" + want3[i] + "）");
                }
                
                int[] want2 = new int[] { 0, 0, 0, 1, 2 };
                for (int i = 0; i < att.Length; i++)
                {
                    int got = BlocYesSeats(1, att[i]);
                    if (got != want2[i])
                        errs.Add("守旧（投机）态度 " + att[i] + " ⇒ 票=" + got + "（人类表：" + want2[i] + "）");
                }
                
                if (BlocYesSeats(0, -3) != 0) errs.Add("3 席仓 态度 −3 应为 0 票");
                if (BlocYesSeats(0, 3) != 3) errs.Add("3 席仓 态度 +3 应为满仓 3 票");
                if (BlocYesSeats(1, -3) != 0) errs.Add("2 席仓 态度 −3 应为 0 票");
                if (BlocYesSeats(1, 3) != 2) errs.Add("2 席仓 态度 +3 应为满仓 2 票");
                if (BlocYesSeats(-1, 2) != 0 || BlocYesSeats(99, 2) != 0)
                    errs.Add("越界仓号应返 0 票");
                if (BlocYesSeats(0, 99) != 3 || BlocYesSeats(0, -99) != 0)
                    errs.Add("越界态度应夹住（先夹 [−3,+3] 再夹 [0,席]）");
            }

            
            {
                int[] b1, a1, y1; int yes1;
                Compute(1, true, false, false, 0, out b1, out a1, out y1, out yes1);
                if (a1[0] != 2 || a1[1] != 2 || a1[2] != 1 || a1[3] != -2)
                    errs.Add("紧急状态⇒修正值=" + AttList(a1) + "（人类：2,2,1,−2）");
                if (y1[0] != 3 || y1[1] != 2 || y1[2] != 2 || y1[3] != 0)
                    errs.Add("紧急状态⇒票=" + YesList(y1) + "（人类：3/2/2/0）");
                if (yes1 != 7) errs.Add("紧急状态⇒合宪票=" + yes1 + "（人类：7）");
                if (!CourtPasses(yes1)) errs.Add("紧急状态 7 票应判合宪（门槛 6）");

                int[] b2, a2, y2; int yes2;
                Compute(2, false, false, false, 0, out b2, out a2, out y2, out yes2);
                if (a2[0] != -2 || a2[1] != -2 || a2[2] != 0 || a2[3] != 0)
                    errs.Add("无紧急(未改宪,第2回合)⇒修正值=" + AttList(a2) + "（人类：−2,−2,0,0）");
                if (yes2 != 2) errs.Add("无紧急(未改宪)⇒合宪票=" + yes2 + "（人类：2）");
                if (CourtPasses(yes2)) errs.Add("无紧急(未改宪) 2 票应判违宪");

                int[] b3, a3, y3; int yes3;
                Compute(2, false, false, true, 0, out b3, out a3, out y3, out yes3);
                if (yes3 != 4) errs.Add("无紧急(民主改宪)⇒合宪票=" + yes3 + "（人类：4）");
                if (a3[3] != 2) errs.Add("民主改宪⇒改革修正值=" + a3[3] + "（人类：+2）");

                int[] b4, a4, y4; int yes4;
                Compute(2, false, true, false, 0, out b4, out a4, out y4, out yes4);
                if (yes4 != 1) errs.Add("无紧急(独裁改宪)⇒合宪票=" + yes4 + "（人类：1）");
                if (a4[3] != -2) errs.Add("独裁改宪⇒改革修正值=" + a4[3] + "（人类：−2）");

                
                int[] b5, a5, y5; int yes5;
                Compute(1, false, false, false, 0, out b5, out a5, out y5, out yes5);
                if (a5[0] != 0 || a5[1] != 0) errs.Add("第 1 回合⇒守旧修正值=" + a5[0] + "," + a5[1] + "（人类：0,0）");
                if (yes5 != 3) errs.Add("第 1 回合(未改宪)⇒合宪票=" + yes5 + "（应为 1+0+1+1=3）");
                if (CourtPasses(yes5)) errs.Add("第 1 回合 3 票应判违宪");

                
                int[] b6, a6, y6; int yes6;
                Compute(8, true, false, true, 0, out b6, out a6, out y6, out yes6);
                if (a6[3] != -2) errs.Add("紧急状态+民主改宪⇒改革修正值=" + a6[3] + "（应仍为 −2）");
                if (yes6 != 7) errs.Add("紧急状态+民主改宪⇒合宪票=" + yes6 + "（应为 7）");
            }

            
            {
                if (CourtBribeCap4.Length != BlocCount)
                    errs.Add("4 仓贿赂封顶数组长=" + CourtBribeCap4.Length + "（应 " + BlocCount + "）");
                int sum = 0;
                for (int b = 0; b < CourtBribeCap4.Length; b++) sum += CourtBribeCap4[b];
                if (sum > 4) errs.Add("4 仓贿赂封顶合计=" + sum + "（人类：上限 +4）");
                
                if (CourtBribeCap4[0] + CourtBribeCap4[1] != VoteUiData.CourtBribeCap[0])
                    errs.Add("守旧两子仓封顶合计=" + (CourtBribeCap4[0] + CourtBribeCap4[1])
                        + "（应 = 3 仓口径的守旧封顶 " + VoteUiData.CourtBribeCap[0] + "）");
                if (CourtBribeCap4[2] != VoteUiData.CourtBribeCap[1])
                    errs.Add("中间封顶=" + CourtBribeCap4[2] + "（应 = " + VoteUiData.CourtBribeCap[1] + "）");
                if (CourtBribeCap4[3] != VoteUiData.CourtBribeCap[2])
                    errs.Add("改革封顶=" + CourtBribeCap4[3] + "（应 = " + VoteUiData.CourtBribeCap[2] + "）");
                int[] tiers = new int[] { 0, 1, 2, 4, -1 };
                for (int i = 0; i < tiers.Length; i++)
                    for (int b = 0; b < BlocCount; b++)
                    {
                        int got = BribeBonus(b, tiers[i]);
                        int want = tiers[i] <= 0 ? 0 : Math.Min(tiers[i], CourtBribeCap4[b]);
                        if (got != want) errs.Add("贿赂档 " + tiers[i] + " 仓 " + b + " 加成=" + got + "（应 " + want + "）");
                    }
                
                int[] bz, az, yz; int yesZ;
                Compute(2, false, false, true, 2, out bz, out az, out yz, out yesZ);
                if (yesZ != 6) errs.Add("无紧急+民主改宪+付2⇒合宪票=" + yesZ + "（本裁定下应 = 6 翻盘）");
                if (!CourtPasses(yesZ)) errs.Add("无紧急+民主改宪+付2 应判合宪（翻盘判据失效）");
                int[] bz4, az4, yz4; int yesZ4;
                Compute(2, false, false, true, 4, out bz4, out az4, out yz4, out yesZ4);
                if (yesZ4 != yesZ) errs.Add("付 4 与付 2 的票=" + yesZ4 + " vs " + yesZ + "（封顶内应相同）");
            }

            
            {
                string[] names = AllVars("Decree_OI_Our06");
                if (names.Length != BlocCount + 1) errs.Add("变量名数=" + names.Length + "（应 " + (BlocCount + 1) + "）");
                var seen = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < names.Length; i++)
                {
                    if (!seen.Add(names[i])) errs.Add("法院计票变量名重复：" + names[i]);
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(names[i], out why)))
                        errs.Add("法院计票变量名形态致命：" + names[i] + " ⇒ " + why);
                }
                if (AttVar("Decree_OI_Our06", 0) != "BaseGame.OI_CourtAtt_Our06_1")
                    errs.Add("4 仓态度变量名 =" + AttVar("Decree_OI_Our06", 0) + "（应 BaseGame.OI_CourtAtt_Our06_1）");
                if (AttVar("Decree_OI_Our06", 3) != "BaseGame.OI_CourtAtt_Our06_4")
                    errs.Add("4 仓态度变量名 =" + AttVar("Decree_OI_Our06", 3) + "（应 BaseGame.OI_CourtAtt_Our06_4）");
                if (YesVar("Decree_OI_Our06") != "BaseGame.OI_CourtYes_Our06")
                    errs.Add("合宪票变量名 =" + YesVar("Decree_OI_Our06") + "（应 BaseGame.OI_CourtYes_Our06）");
                if (string.Equals(YesVar("Decree_OI_Our06"), VoteUiData.CourtVar("Decree_OI_Our06"), StringComparison.Ordinal))
                    errs.Add("OI_CourtYes_* 与 OI_Court_* 撞名（一个是 Int、一个是 Bool）");
            }

            
            {
                var world = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd = n => { int v; return world.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr = (n, v) => { world[n] = v; return true; };

                
                CourtOutcome u = Sync("Decree_OI_Our06", 2, null, false, false, null, rd, wr);
                if (u.Complete) errs.Add("紧急旗读不到时 Complete 应 = false");
                if (u.Wrote != 0) errs.Add("未知基础输入时写了 " + u.Wrote + " 个变量（应 0）");
                if (world.Count != 0) errs.Add("未知基础输入时写了变量（世界里有 " + world.Count + " 个）");
                CourtOutcome u2 = Sync("Decree_OI_Our06", 0, false, false, false, null, rd, wr);
                if (u2.Complete) errs.Add("回合号 ≤ 0 时 Complete 应 = false");

                
                CourtOutcome o1 = Sync("Decree_OI_Our06", 5, true, false, false, 0, rd, wr);
                if (o1.Yes != 7) errs.Add("紧急状态 Sync⇒合宪票=" + o1.Yes + "（应 7）");
                if (!o1.Verified) errs.Add("紧急状态 Sync 回读不符");
                if (o1.Wrote != 5) errs.Add("首次应写 5 个变量，实写 " + o1.Wrote);
                int got;
                if (!world.TryGetValue("BaseGame.OI_CourtYes_Our06", out got) || got != 7)
                    errs.Add("写进去的 OI_CourtYes_Our06 ≠ 7：" + (world.TryGetValue("BaseGame.OI_CourtYes_Our06", out got) ? got.ToString() : "缺"));
                if (!world.TryGetValue("BaseGame.OI_CourtAtt_Our06_1", out got) || got != 2)
                    errs.Add("写进去的 OI_CourtAtt_Our06_1 ≠ 2");
                if (!world.TryGetValue("BaseGame.OI_CourtAtt_Our06_2", out got) || got != 2)
                    errs.Add("写进去的 OI_CourtAtt_Our06_2 ≠ 2");
                if (!world.TryGetValue("BaseGame.OI_CourtAtt_Our06_3", out got) || got != 1)
                    errs.Add("写进去的 OI_CourtAtt_Our06_3 ≠ 1");
                if (!world.TryGetValue("BaseGame.OI_CourtAtt_Our06_4", out got) || got != -2)
                    errs.Add("写进去的 OI_CourtAtt_Our06_4 ≠ −2");

                
                CourtOutcome o2 = Sync("Decree_OI_Our06", 5, true, false, false, 0, rd, wr);
                if (o2.Wrote != 0) errs.Add("同状态第二次应 0 写（幂等），实写 " + o2.Wrote);
                if (!o2.Verified) errs.Add("幂等那次回读不符");

                
                CourtOutcome o3 = Sync("Decree_OI_Our06", 5, false, false, false, 0, rd, wr);
                if (o3.Yes != 2) errs.Add("紧急状态结束后⇒合宪票=" + o3.Yes + "（应 2）");
                if (o3.Wrote != 5) errs.Add("状态变了应写 5 个变量，实写 " + o3.Wrote);
                if (world["BaseGame.OI_CourtYes_Our06"] != 2)
                    errs.Add("紧急状态结束后 OI_CourtYes_Our06 没被改成 2");

                
                CourtOutcome o4 = Sync("Decree_OI_Our06", 5, false, false, true, 2, rd, wr);
                if (o4.Yes <= 2) errs.Add("贿赂后合宪票=" + o4.Yes + "（应 > 2：贿赂必须有机械效果）");
                if (o4.Yes != 6) errs.Add("无紧急+民主改宪+付2⇒合宪票=" + o4.Yes + "（应 6）");
                if (!o4.Pass) errs.Add("付 2 后 6 票应判合宪");

                
                var world2 = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd2 = n => { int v; return world2.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr2 = (n, v) => false;
                CourtOutcome o5 = Sync("Decree_OI_Our06", 2, false, false, false, 0, rd2, wr2);
                if (o5.Verified) errs.Add("writer 恒失败时 Verified 必须 false");
            }

            
            
            
            
            
            
            
            
            
            
            {
                
                string[] bvars = CourtBaseVars("Decree_OI_Our01");
                if (bvars.Length != BlocCount)
                    errs.Add("法院法案基础值变量名数=" + bvars.Length + "（应 " + BlocCount + "）");
                var bseen = new HashSet<string>(StringComparer.Ordinal);
                for (int b = 0; b < bvars.Length; b++)
                {
                    if (!bseen.Add(bvars[b])) errs.Add("法院法案基础值变量名重复：" + bvars[b]);
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(bvars[b], out why)))
                        errs.Add("法院法案基础值变量名形态致命：" + bvars[b] + " ⇒ " + why);
                    if (string.Equals(bvars[b], AttVar("Decree_OI_Our01", b), StringComparison.Ordinal))
                        errs.Add("法院法案基础值变量名与 OI_CourtAtt_* 撞名：" + bvars[b]);
                }
                if (CourtBaseVar("Decree_OI_Our01", 0) != "BaseGame.OI_CourtBase_Our01_1")
                    errs.Add("法院法案基础值变量名 =" + CourtBaseVar("Decree_OI_Our01", 0)
                        + "（应 BaseGame.OI_CourtBase_Our01_1）");
                if (CourtBaseVar("Decree_OI_Our07", 3) != "BaseGame.OI_CourtBase_Our07_4")
                    errs.Add("法院法案基础值变量名 =" + CourtBaseVar("Decree_OI_Our07", 3)
                        + "（应 BaseGame.OI_CourtBase_Our07_4）");
                
                int courtBaseLo = CourtBaseMin, courtBaseHi = CourtBaseMax;
                
                if (courtBaseLo != -3 || courtBaseHi != 3)
                    errs.Add("法院法案基础值表域=" + courtBaseLo + ".." + courtBaseHi + "（stretch 后：−3..+3）");

                
                
                int[] bz, az, yz; int yesZ;
                Compute(2, false, false, false, 0, new int[] { 1, 1, 1, 2 }, out bz, out az, out yz, out yesZ);
                if (yesZ != 5) errs.Add("Our02 法案基础值⇒合宪票=" + yesZ + "（2026-12-24 二改后应 = 5）");
                if (az[0] != -1 || az[1] != -1 || az[2] != 1 || az[3] != 2)
                    errs.Add("Our02 法案基础值⇒态度=" + AttList(az) + "（应 −1,−1,1,2）");
                int[] b7, a7, y7; int yes7;
                Compute(2, false, false, false, 0, new int[] { 0, 0, 1, 2 }, out b7, out a7, out y7, out yes7);
                if (yes7 != 5) errs.Add("Our07 法案基础值⇒合宪票=" + yes7 + "（2026-12-24 二改后应 = 5）");
                int[] b1, a1z, y1z; int yes1z;
                Compute(2, false, false, false, 0, new int[] { 2, 2, 1, -2 }, out b1, out a1z, out y1z, out yes1z);
                if (yes1z != 3) errs.Add("Our01 法案基础值⇒合宪票=" + yes1z + "（2026-12-24 二改后应 = 3）");
                int[] b6, a6z, y6z; int yes6z;
                Compute(2, false, false, false, 0, new int[] { 1, 1, 1, 1 }, out b6, out a6z, out y6z, out yes6z);
                if (yes6z != 4) errs.Add("Our06 法案基础值⇒合宪票=" + yes6z + "（2026-12-24 二改后应 = 4）");

                
                
                
                int[] be2, ae2, ye2; int yesE2;
                Compute(5, true, false, false, 0, new int[] { 1, 1, 1, 2 }, out be2, out ae2, out ye2, out yesE2);
                if (yesE2 != 9) errs.Add("紧急状态 + Our02 法案基础值⇒合宪票=" + yesE2 + "（2026-12-24 二改后应 = 9）");
                int[] be7, ae7, ye7; int yesE7;
                Compute(5, true, false, false, 0, new int[] { 0, 0, 1, 2 }, out be7, out ae7, out ye7, out yesE7);
                if (yesE7 != 9) errs.Add("紧急状态 + Our07 法案基础值⇒合宪票=" + yesE7 + "（2026-12-24 二改后应 = 9）");

                
                int[] bn, an, yn; int yesN;
                Compute(2, false, false, false, 0, null, out bn, out an, out yn, out yesN);
                int[] bn0, an0, yn0; int yesN0;
                Compute(2, false, false, false, 0, out bn0, out an0, out yn0, out yesN0);
                if (yesN != yesN0 || an[0] != an0[0] || an[1] != an0[1] || an[2] != an0[2] || an[3] != an0[3])
                    errs.Add("courtBase=null 与 5 参重载不一致（应逐格相同）");

                
                var bw2 = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader brd = n => { int v; return bw2.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter bwr = (n, v) => { bw2[n] = v; return true; };
                bw2[CourtBaseVar("Decree_OI_Our02", 0)] = 1;
                bw2[CourtBaseVar("Decree_OI_Our02", 1)] = 1;
                bw2[CourtBaseVar("Decree_OI_Our02", 2)] = 1;
                bw2[CourtBaseVar("Decree_OI_Our02", 3)] = 2;
                CourtOutcome bos = Sync("Decree_OI_Our02", 2, false, false, false, 0, brd, bwr);
                if (bos.Yes != 5) errs.Add("Our02 走 Sync⇒合宪票=" + bos.Yes + "（2026-12-24 二改后应 = 5）");
                if (!bos.CourtBaseKnown) errs.Add("Our02 四个法案基础值变量都在 ⇒ CourtBaseKnown 应 = true");
                if (bos.Att[3] != 2) errs.Add("Our02 走 Sync⇒改革态度=" + bos.Att[3] + "（应 2）");
                if (bos.Wrote != 5) errs.Add("Our02 走 Sync⇒应写 5 个变量（4 态度 + 合宪票），实写 " + bos.Wrote);
                
                
                CourtOutcome bos6 = Sync("Decree_OI_Our06", 2, false, false, false, 0, brd, bwr);
                if (bos6.Yes != 2) errs.Add("Our06 走 Sync⇒合宪票=" + bos6.Yes + "（法案基础值按 0 时，修正 −2,−2,0,0 ⇒ 应 2）");
                if (bos6.CourtBaseKnown) errs.Add("Our06 法案基础值变量缺 ⇒ CourtBaseKnown 应 = false（按 0，且不拦写）");
            }

            
            
            
            
            
            {
                int[] base4 = new int[] { 1, 1, 1, 1 };   
                var none = default(CourtSupport);
                int[] b, a, y; int yes;

                
                Compute(2, false, false, false, 0, base4, null, out b, out a, out y, out yes);
                if (a[0] != -1 || a[1] != -1 || a[2] != 1 || a[3] != 1)
                    errs.Add("支持旗基线⇒态度=" + AttList(a) + "（应 −1,−1,1,1）");
                if (y[0] != 0 || y[1] != 0 || y[2] != 2 || y[3] != 2)
                    errs.Add("支持旗基线⇒票=" + YesList(y) + "（应 0/0/2/2）");
                if (yes != 4) errs.Add("支持旗基线⇒合宪票=" + yes + "（人类日志：4）");
                if (CourtPasses(yes)) errs.Add("基线 4 票应判违宪（门槛 6）");

                
                var all4 = new CourtSupport { Heron = true, Isabel = true, Nia = true, HawkerReplaced = true };
                Compute(2, false, false, false, 0, base4, null, all4, out b, out a, out y, out yes);
                if (a[0] != 0 || a[1] != 1 || a[2] != 1 || a[3] != 1)
                    errs.Add("三旗+霍克换掉⇒态度=" + AttList(a) + "（应 0,1,1,1）");
                if (y[0] != 1 || y[1] != 1 || y[2] != 2 || y[3] != 2)
                    errs.Add("三旗+霍克换掉⇒票=" + YesList(y) + "（应 1/1/2/2）");
                if (yes != 6) errs.Add("三旗+霍克换掉⇒合宪票=" + yes + "（应 6 = 门槛）");
                if (!CourtPasses(yes)) errs.Add("三旗+霍克换掉 6 票应判合宪");

                
                var threeOnly = new CourtSupport { Heron = true, Isabel = true, Nia = true };
                Compute(2, false, false, false, 0, base4, null, threeOnly, out b, out a, out y, out yes);
                if (yes != 5) errs.Add("只三面支持旗（霍克未换）⇒合宪票=" + yes + "（应 5）");
                if (CourtPasses(yes)) errs.Add("只三面支持旗 5 票应判违宪");
                var hawkerOnly = new CourtSupport { HawkerReplaced = true };
                Compute(2, false, false, false, 0, base4, null, hawkerOnly, out b, out a, out y, out yes);
                if (yes != 5) errs.Add("只霍克换掉（无支持旗）⇒合宪票=" + yes + "（应 5）");
                if (CourtPasses(yes)) errs.Add("只霍克换掉 5 票应判违宪");

                
                int[] base2 = new int[] { 1, 1, 0, 0 };
                Compute(2, false, false, false, 0, base2, null, none, out b, out a, out y, out yes);
                if (yes != 2) errs.Add("base {1,1,0,0} 无旗⇒合宪票=" + yes + "（应 2）");
                var sHeron = new CourtSupport { Heron = true };
                Compute(2, false, false, false, 0, base2, null, sHeron, out b, out a, out y, out yes);
                if (a[1] != 1 || y[1] != 1 || yes != 3)
                    errs.Add("只有赫伦旗⇒态度=" + AttList(a) + " 票=" + YesList(y) + " 合宪=" + yes + "（应 att[1]=1 · 票 1 · 3）");
                var sIsabel = new CourtSupport { Isabel = true };
                Compute(2, false, false, false, 0, base2, null, sIsabel, out b, out a, out y, out yes);
                if (a[2] != 1 || y[2] != 2 || yes != 3)
                    errs.Add("只有埃德蒙兹旗⇒态度=" + AttList(a) + " 票=" + YesList(y) + " 合宪=" + yes + "（应 att[2]=1 · 票 2 · 3）");
                var sNia = new CourtSupport { Nia = true };
                Compute(2, false, false, false, 0, base2, null, sNia, out b, out a, out y, out yes);
                if (a[3] != 1 || y[3] != 2 || yes != 3)
                    errs.Add("只有妮娅旗⇒态度=" + AttList(a) + " 票=" + YesList(y) + " 合宪=" + yes + "（应 att[3]=1 · 票 2 · 3）");
                Compute(2, false, false, false, 0, base2, null, hawkerOnly, out b, out a, out y, out yes);
                if (a[0] != 0 || y[0] != 1 || yes != 3)
                    errs.Add("只有霍克被换掉⇒态度=" + AttList(a) + " 票=" + YesList(y) + " 合宪=" + yes + "（应 att[0]=0 · 票 1 · 3）");
                
                Compute(2, false, false, false, 0, base2, null, none, out b, out a, out y, out yes);
                int a0none = a[0], a2none = a[2], a3none = a[3];
                Compute(2, false, false, false, 0, base2, null, sHeron, out b, out a, out y, out yes);
                if (a[0] != a0none || a[2] != a2none || a[3] != a3none)
                    errs.Add("赫伦旗动了别的仓：" + AttList(a) + "（其它三仓应保持 " + a0none + "," + a2none + "," + a3none + "）");

                
                var unk = new CourtSupport();   
                if (unk.Known) errs.Add("四面全 null 时 CourtSupport.Known 应 = false（R3：缺读数要能看出来）");
                Compute(2, false, false, false, 0, base4, null, unk, out b, out a, out y, out yes);
                if (yes != 4) errs.Add("支持旗全读不到⇒合宪票=" + yes + "（应 = 基线 4：null 按 false）");
                if (all4.Known != true) errs.Add("四面全给值时 CourtSupport.Known 应 = true");

                
                var w1 = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd1 = n => { int v; return w1.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr1 = (n, v) => { w1[n] = v; return true; };
                for (int k = 0; k < BlocCount; k++) w1[CourtBaseVar("Decree_OI_Our06", k)] = base4[k];
                CourtOutcome so0 = Sync("Decree_OI_Our06", 2, false, false, false, 0, rd1, wr1, null, unk);
                if (so0.Yes != 4) errs.Add("Sync 支持旗全读不到⇒合宪票=" + so0.Yes + "（应 4）");
                if (so0.SupportKnown) errs.Add("Sync 支持旗全读不到⇒SupportKnown 应 = false");
                
                
                var w2 = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd2 = n => { int v; return w2.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr2 = (n, v) => { w2[n] = v; return true; };
                for (int k = 0; k < BlocCount; k++) w2[CourtBaseVar("Decree_OI_Our06", k)] = base4[k];
                CourtOutcome so1 = Sync("Decree_OI_Our06", 2, false, false, false, 0, rd2, wr2, null, all4);
                if (so1.Yes != 6) errs.Add("Sync 三旗+霍克换掉⇒合宪票=" + so1.Yes + "（应 6）");
                if (!so1.Pass) errs.Add("Sync 三旗+霍克换掉 6 票应判合宪");
                if (!so1.SupportKnown) errs.Add("Sync 四面旗全读到⇒SupportKnown 应 = true");
                if (so1.Wrote != 5) errs.Add("Sync 三旗+霍克换掉（新世界）应写 5 个变量，实写 " + so1.Wrote);
                if (!so1.Verified) errs.Add("Sync 三旗+霍克换掉回读不符");
                int wroteYes;
                if (!w2.TryGetValue("BaseGame.OI_CourtYes_Our06", out wroteYes) || wroteYes != 6)
                    errs.Add("Sync 写进去的 OI_CourtYes_Our06 ≠ 6");
            }
            return errs;
        }
    }
}
