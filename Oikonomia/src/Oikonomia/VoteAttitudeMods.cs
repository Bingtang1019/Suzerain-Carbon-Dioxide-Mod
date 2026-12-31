using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    




    internal struct AttitudeModInputs
    {
        
        
        internal int? Malenyevist;
        
        internal int? Capitalist;
        
        internal int? Sollist;
        
        internal int? Democratic;
        
        internal int? EconomyIndicator;
        
        internal int? CountryUnrest;
        
        
        internal int? Reformist;
        
        internal int? Dictator;
        
        internal int? Autocrat;
        
        internal int? ReformProposalOpen;
        
        internal int? Emergency;
        
        internal int? AutocratCourtVoteSuccess;
        
        internal int? ReformistIntention;
        
        internal int? DictatorIntention;
        
        internal int? AutocratIntention;
        
        
        internal int? VetoLimited;
        
        internal int? VetoLoophole;
        
        internal int? VetoRemoved;
        
        internal int? AmendmentNoCourt;
        
        internal int? Threshold15;
        
        internal int? Threshold8;
        
        internal int? Threshold3;
        
        internal int? DecreeStronger;
        
        internal int? DecreeWeaker;
        
        internal int? DecreeRemoved;
        
        internal int? JudgesImpeachmentPresident;
        
        internal int? HonoraryAbolished;
        
        internal int? HonoraryNoImmunity;
        
        internal int? TermLimits2;
        
        
        internal int? OrderAuthority;
        
        internal int? OrderSuspendedProtests;
        
        internal int? OrderDetention;
        
        
        internal int? OldGuardContent;
        
        internal int? AutocratSetUpMeeting;
        
        internal int? ExtendEmergencyTurn05;
        
        internal int? ExtendEmergencyTurn08;
        
        internal int? NfpDeal;
        
        internal int? PublicOpinion;
        internal int? BludishOpinion;
        internal int? ReformAssemblyVote;
        internal int? ReformCourtVote;
        internal int? OligarchAlly;
        internal int? OligarchEnemy;
        
        internal int TurnNo;

        internal static AttitudeModInputs Empty { get { return new AttitudeModInputs(); } }
    }

    
    internal struct AttitudeModCfg
    {
        
        internal bool Ideo;
        
        internal bool Econ;
        
        internal bool Unrest;
        
        internal bool Route;
        
        internal bool Clause;
        
        internal bool Inertia;
        
        internal bool SlopeClamp;

        internal static AttitudeModCfg Default
        {
            get
            {
                return new AttitudeModCfg
                {
                    Ideo = true, Econ = true, Unrest = true, Route = true, Clause = true,
                    Inertia = true, SlopeClamp = true,
                };
            }
        }

        internal static AttitudeModCfg Off { get { return new AttitudeModCfg(); } }
    }

    


    internal struct AttitudeRule
    {
        internal string Key;
        
        internal string VarA;
        
        internal string VarB;
        internal bool Mirrored;
        



        internal bool RouteGroup;
        
        internal int[] Assembly;
        
        internal int[] Court;
    }

    
    internal struct AttitudeModBreakdown
    {
        internal int[] Ideo;      
        internal int[] Econ;      
        internal int[] Unrest;    
        internal int[] Route;     
        internal int[] Clause;    
        internal int[] Sum;       
        internal double[] Raw;    
        
        internal int RouteKind;
        
        internal int Stage;
        
        internal int Emergency;
        
        internal bool RouteConflict;
        
        internal string HitKeys;
    }

    
    internal struct AttitudeModState
    {
        internal int[] EffIdeo;
        internal int[] EffStyle;
        internal int[] CourtEffIdeo;
        internal int[] CourtEffStyle;
        internal int PrevRoute;
        internal int PrevEmergency;
        internal int PrevDeal;
        internal int PrevStage;
        internal int TurnNo;

        internal bool HasValues
        {
            get
            {
                return EffIdeo != null && EffIdeo.Length == VoteAttitudeMods.CellCount
                    && EffStyle != null && EffStyle.Length == VoteAttitudeMods.CellCount
                    && CourtEffIdeo != null && CourtEffIdeo.Length == VoteAttitudeMods.BlocCount
                    && CourtEffStyle != null && CourtEffStyle.Length == VoteAttitudeMods.BlocCount;
            }
        }
    }

    
    internal struct AttitudeModEffective
    {
        internal int[] ParliamentClamped;
        internal int[] CourtClamped;
        internal int RouteKind;
        internal int Stage;
        internal int Emergency;
        internal bool RouteConflict;
        internal bool Shock;
    }

    




































    internal static class VoteAttitudeMods
    {
        
        
        

        
        internal const int CellCount = 11;
        
        internal const int BlocCount = 4;
        
        internal const int AssemblyClamp = 8;
        
        internal const int CourtClamp = 6;
        
        internal const double DraftScale = 0.5;

        
        internal const int MalHigh = 20;
        internal const int MalLow = -3;
        internal const int CapHigh = 6;
        internal const int CapLow = -8;
        internal const int SolHigh = 6;
        internal const int SolLow = -6;
        internal const int DemHigh = 8;
        internal const int DemLow = -8;
        
        internal const int EconGood = 1;
        
        internal const int EconBad = -1;
        
        internal const int EconCrisis = -2;
        
        internal const int UnrestHigh = 3;
        
        internal const int UnrestMinTurn = 2;

        
        
        internal const int IdeoSlopePerTurn = 2;
        
        internal const int StyleStepNormal = 1;
        
        internal const int StyleStepShock = 2;

        
        
        internal const int RouteNone = 0;
        
        internal const int RouteDemocratic = 1;
        
        internal const int RouteCentralist = 2;

        
        internal static string RouteText(int kind)
        {
            switch (kind)
            {
                case RouteCentralist: return "集权改宪";
                case RouteDemocratic: return "民主改宪";
                default: return "未定型";
            }
        }

        
        
        

        internal const string VarMalenyevist = "BaseGame.Malenyevist";
        internal const string VarCapitalist = "BaseGame.Capitalist";
        internal const string VarSollist = "BaseGame.Sollist";
        internal const string VarDemocratic = "BaseGame.Democratic";
        internal const string VarEconomyIndicator = "BaseGame.Economy_Indicator";
        internal const string VarCountryUnrest = "BaseGame.Country_Unrest";
        internal const string VarPublicOpinion = "BaseGame.Public_Opinion";
        internal const string VarBludishOpinion = "BaseGame.Bludish_Opinion";
        internal const string VarReformAssemblyVote = "BaseGame.Reform_Assembly_Vote";
        internal const string VarReformCourtVote = "BaseGame.Reform_Court_Vote";
        internal const string VarOligarchAlly = "BaseGame.Faction_Oligarchs_Ally";
        internal const string VarOligarchEnemy = "BaseGame.Faction_Oligarchs_Enemy";
        internal const string VarReformistPath = "BaseGame.Reform_Reformist_Path";
        internal const string VarDictatorPath = "BaseGame.Reform_Dictator_Path";
        internal const string VarAutocratPath = "BaseGame.Reform_Autocrat_Path";
        internal const string VarEmergency = "BaseGame.Policy_Law_EmergencyDecree";
        internal const string VarAutocratCourtVoteSuccess = "BaseGame.Reform_Autocrat_CourtVote_Success";
        internal const string VarReformProposalOpen = "BaseGame.ReformProposal_Open";
        internal const string VarReformistIntention = "BaseGame.Reform_Reformist_Intention";
        internal const string VarDictatorIntention = "BaseGame.Reform_Dictator_Intention";
        internal const string VarAutocratIntention = "BaseGame.Reform_Autocrat_Intention";
        
        internal const string VarPolicyVetoLimited = "BaseGame.Policy_Law_Veto_Limited";
        internal const string VarReformVetoLimited = "BaseGame.Reform_Law_Veto_Limited";
        internal const string VarPolicyVetoLoophole = "BaseGame.Policy_Law_Veto_Loophole";
        internal const string VarReformVetoLoophole = "BaseGame.Reform_Law_Veto_Loophole";
        internal const string VarPolicyVetoRemoved = "BaseGame.Policy_Law_Veto_Removed";
        internal const string VarReformVetoRemoved = "BaseGame.Reform_Law_Veto_Removed";
        internal const string VarPolicyAmendmentNoCourt = "BaseGame.Policy_Law_Amendment_NoCourt";
        internal const string VarReformAmendmentNoCourt = "BaseGame.Reform_Law_Amendment_NoCourt";
        internal const string VarPolicyThreshold15 = "BaseGame.Policy_Law_Threshold_15";
        internal const string VarReformThreshold15 = "BaseGame.Reform_Law_Threshold_15";
        internal const string VarPolicyThreshold8 = "BaseGame.Policy_Law_Threshold_8";
        internal const string VarReformThreshold8 = "BaseGame.Reform_Law_Threshold_8";
        internal const string VarPolicyThreshold3 = "BaseGame.Policy_Law_Threshold_3";
        internal const string VarReformThreshold3 = "BaseGame.Reform_Law_Threshold_3";
        internal const string VarPolicyDecreeStronger = "BaseGame.Policy_Law_Decree_Stronger";
        internal const string VarReformDecreeStronger = "BaseGame.Reform_Law_Decrees_Stronger";
        internal const string VarPolicyDecreeWeaker = "BaseGame.Policy_Law_Decree_Weaker";
        internal const string VarReformDecreeWeaker = "BaseGame.Reform_Law_Decrees_Weaker";
        internal const string VarPolicyDecreeRemoved = "BaseGame.Policy_Law_Decree_Removed";
        internal const string VarReformDecreeRemoved = "BaseGame.Reform_Law_Decrees_Removed";
        internal const string VarPolicyJudgesPresident = "BaseGame.Policy_Law_Judges_Impeachment_President";
        internal const string VarReformJudgesPresident = "BaseGame.Reform_Law_Judges_Impeachment_President";
        internal const string VarPolicyHonoraryAbolished = "BaseGame.Policy_Law_Honorary_Abolished";
        internal const string VarReformHonoraryAbolished = "BaseGame.Reform_Law_Honorary_Abolished";
        internal const string VarPolicyHonoraryNoImmunity = "BaseGame.Policy_Law_Honorary_NoImmunity";
        internal const string VarReformHonoraryNoImmunity = "BaseGame.Reform_Law_Honorary_NoImmunity";
        internal const string VarPolicyTermLimits2 = "BaseGame.Policy_Law_TermLimits_2";
        internal const string VarReformTermLimits2 = "BaseGame.Reform_Law_TermLimits_2";
        
        internal const string VarPolicyOrderAuthority = "BaseGame.Policy_Order_Authority";
        internal const string VarReformOrderAuthority = "BaseGame.Reform_EmergencyDecree_PoliceAuthority";
        internal const string VarPolicyOrderProtests = "BaseGame.Policy_Order_SuspendedProtests";
        internal const string VarReformOrderProtests = "BaseGame.Reform_EmergencyDecree_SuspendedProtests";
        internal const string VarPolicyOrderDetention = "BaseGame.Policy_Order_DetentionWithoutTrial";
        internal const string VarReformOrderDetention = "BaseGame.Reform_EmergencyDecree_DetentionWithoutTrial";
        
        internal const string VarOldGuardContent = "BaseGame.Faction_OldGuard_Content";
        internal const string VarAutocratSetUpMeeting = "BaseGame.Reform_Autocrat_SetUpMeeting";
        internal const string VarExtendT05 = "BaseGame.Decision_Turn05_AutocratEmergency_Extend";
        internal const string VarExtendT08 = "BaseGame.Decision_Turn08_ExtendEmergency_Extend";
        internal const string VarNfpDealA = "BaseGame.Autocrat_YoungSords_NFP_Deal";
        internal const string VarNfpDealB = "BaseGame.Reform_Alliance_NFP";

        



        internal static readonly string[] VarNames = new string[]
        {
            VarMalenyevist, VarCapitalist, VarSollist, VarDemocratic,
            VarEconomyIndicator, VarCountryUnrest,
            VarPublicOpinion, VarBludishOpinion,
            VarReformAssemblyVote, VarReformCourtVote,
            VarOligarchAlly, VarOligarchEnemy,
            VarReformistPath, VarDictatorPath, VarAutocratPath, VarEmergency,
            VarAutocratCourtVoteSuccess, VarReformProposalOpen,
            VarReformistIntention, VarDictatorIntention, VarAutocratIntention,
            VarPolicyVetoLimited, VarReformVetoLimited,
            VarPolicyVetoLoophole, VarReformVetoLoophole,
            VarPolicyVetoRemoved, VarReformVetoRemoved,
            VarPolicyAmendmentNoCourt, VarReformAmendmentNoCourt,
            VarPolicyThreshold15, VarReformThreshold15,
            VarPolicyThreshold8, VarReformThreshold8,
            VarPolicyThreshold3, VarReformThreshold3,
            VarPolicyDecreeStronger, VarReformDecreeStronger,
            VarPolicyDecreeWeaker, VarReformDecreeWeaker,
            VarPolicyDecreeRemoved, VarReformDecreeRemoved,
            VarPolicyJudgesPresident, VarReformJudgesPresident,
            VarPolicyHonoraryAbolished, VarReformHonoraryAbolished,
            VarPolicyHonoraryNoImmunity, VarReformHonoraryNoImmunity,
            VarPolicyTermLimits2, VarReformTermLimits2,
            VarPolicyOrderAuthority, VarReformOrderAuthority,
            VarPolicyOrderProtests, VarReformOrderProtests,
            VarPolicyOrderDetention, VarReformOrderDetention,
            VarOldGuardContent, VarAutocratSetUpMeeting,
            VarExtendT05, VarExtendT08,
            VarNfpDealA, VarNfpDealB,
        };

        

        internal static bool UseReformMirror(AttitudeModInputs i)
        {
            return i.ReformProposalOpen == 1;
        }

        
        
        
        

        internal static readonly int[][] IdeoAffinity = new int[][]
        {
            new int[] { -1,  1,  1, -1 },   
            new int[] {  0,  0,  0,  0 },   
            new int[] {  0,  0,  0,  0 },   
            new int[] {  1,  0, -1,  1 },   
            new int[] {  0,  1,  0,  0 },   
            new int[] { -1,  1,  1, -1 },   
            new int[] {  0,  1,  0,  0 },   
            new int[] {  0,  0, -1,  1 },   
            new int[] {  0,  0,  0,  0 },   
            new int[] {  1, -1, -1,  1 },   
            new int[] {  0,  0,  0,  0 },   
        };

        
        internal static readonly int[] EconGoodAff = new int[] { 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0 };
        
        internal static readonly int[] EconBadAff = new int[] { -1, -1, -1, 0, 0, 0, 0, 0, 0, 1, 0 };
        
        internal static readonly int[] UnrestHighAff = new int[] { -1, -1, 0, 0, -1, 0, 0, 0, 0, 1, 0 };
        
        internal static readonly int[] CourtEconGoodAff = new int[] { 0, 0, 1, 0 };
        
        internal static readonly int[] CourtEconBadAff = new int[] { 0, 0, -1, 0 };
        
        internal static readonly int[] CourtEconCrisisAff = new int[] { -1, 0, 0, 0 };
        
        internal static readonly int[] CourtUnrestAff = new int[] { 0, -1, 0, 0 };
        
        internal static readonly int[] CourtSollAff = new int[] { 2, 0, 0, -2 };
        internal static readonly int[] CourtDemAff = new int[] { -1, 0, 0, 2 };
        internal static readonly int[] CourtCapAff = new int[] { 0, 0, 1, 0 };

        
        
        
        
        
        

        
        internal const string RuleGroupRoute = "§1 路线/阶段/紧急";
        
        internal const string RuleGroupClause = "§2 条款";
        
        internal const string RuleGroupOrder = "§3 紧急措施/联动";

        internal static readonly AttitudeRule[] Rules = new AttitudeRule[]
        {
            
            Rule("路线·民主改宪", VarReformistPath, null, false,
                new int[] { -1,  1,  0,  2, -2, -3,  1,  3,  1,  2,  2 },
                new int[] { -2,  1,  0,  2 }, true),
            Rule("路线·独裁改宪", VarDictatorPath, null, false,
                new int[] {  2,  0,  1, -1,  2,  2, -2, -3,  0, -3, -3 },
                new int[] { -1, -1,  1, -3 }, true),
            Rule("路线·威权改宪", VarAutocratPath, null, false,
                new int[] {  2,  1,  1, -2,  2,  1, -1, -2,  0, -2, -2 },
                new int[] {  1,  0,  1, -2 }, true),
            
            Rule("阶段·草案期", VarReformProposalOpen, null, false,
                new int[] {  0,  0, -1,  0,  0, -1,  0, -1,  0,  0, -1 },
                new int[] {  0, -1,  0, -1 }, true),
            
            Rule("紧急·总闸", VarEmergency, null, false,
                new int[] {  3,  0,  1, -2,  3,  2, -2, -4, -1, -3, -4 },
                new int[] {  3, -1,  0, -4 }, true),
            
            Rule("结果·Autocrat法院投票成功", VarAutocratCourtVoteSuccess, null, false,
                new int[] {  1,  1,  1,  0,  1,  1, -1, -2,  0, -1, -2 },
                new int[] {  2,  2,  1, -2 }, true),

            
            RuleMirror("条款·否决权受限", VarPolicyVetoLimited, VarReformVetoLimited,
                new int[] { -1,  1,  0,  1, -1, -1,  1,  2,  1,  1,  1 },
                new int[] { -1,  1,  0,  1 }),
            RuleMirror("条款·否决权钻空子", VarPolicyVetoLoophole, VarReformVetoLoophole,
                new int[] {  1,  0,  1, -1,  1,  1, -1, -2,  0, -1, -1 },
                new int[] {  0, -1,  0, -2 }),
            RuleMirror("条款·否决权取消", VarPolicyVetoRemoved, VarReformVetoRemoved,
                new int[] { -2, -1, -1,  0, -2, -2,  0,  1, -1,  1,  1 },
                new int[] { -2, -2, -1,  0 }),
            RuleMirror("条款·取消最高院修宪投票", VarPolicyAmendmentNoCourt, VarReformAmendmentNoCourt,
                new int[] { -1, -1,  0,  0, -1, -1,  0, -1,  0,  0,  0 },
                new int[] { -3, -3, -1, -2 }),
            RuleMirror("条款·选举门槛15", VarPolicyThreshold15, VarReformThreshold15,
                new int[] {  2,  0,  1, -1,  2,  3, -2, -3, -1, -3, -4 },
                new int[] {  1,  0,  0, -2 }),
            RuleMirror("条款·选举门槛8", VarPolicyThreshold8, VarReformThreshold8,
                new int[] { -1,  0, -1,  1, -2, -3,  1,  2,  0,  2,  2 },
                new int[] { -1,  0,  0,  1 }),
            RuleMirror("条款·选举门槛3", VarPolicyThreshold3, VarReformThreshold3,
                new int[] { -2, -1, -2,  0, -3, -4,  1,  3,  0,  3,  4 },
                new int[] { -2, -1,  0,  2 }),
            RuleMirror("条款·总统令最高效力", VarPolicyDecreeStronger, VarReformDecreeStronger,
                new int[] {  2,  0,  1, -1,  1,  2, -2, -3, -1, -2, -2 },
                new int[] { -3, -2,  0, -4 }),
            RuleMirror("条款·总统令弱化", VarPolicyDecreeWeaker, VarReformDecreeWeaker,
                new int[] { -1,  1,  0,  1, -1, -1,  1,  2,  1,  1,  1 },
                new int[] {  1,  1,  0,  1 }),
            RuleMirror("条款·总统令取消", VarPolicyDecreeRemoved, VarReformDecreeRemoved,
                new int[] { -2,  0, -1,  1, -2, -2,  1,  2,  0,  2,  2 },
                new int[] {  2,  1,  0,  2 }),
            RuleMirror("条款·总统可任免法官", VarPolicyJudgesPresident, VarReformJudgesPresident,
                new int[] {  1, -1,  0, -1,  1,  1, -2, -3, -1, -2, -2 },
                new int[] { -4, -3, -1, -4 }),
            RuleMirror("条款·废除荣誉法", VarPolicyHonoraryAbolished, VarReformHonoraryAbolished,
                new int[] { -2,  0, -1,  1, -2, -2,  0,  2,  0,  1,  1 },
                new int[] { -3, -1,  0,  1 }),
            RuleMirror("条款·荣誉法无豁免", VarPolicyHonoraryNoImmunity, VarReformHonoraryNoImmunity,
                new int[] { -1,  0,  0,  1, -1, -1,  0,  1,  0,  1,  1 },
                new int[] { -2,  0,  0,  1 }),
            RuleMirror("条款·任期两届", VarPolicyTermLimits2, VarReformTermLimits2,
                new int[] {  0,  1, -1,  1,  0,  0,  0,  1,  0,  1,  1 },
                new int[] {  0,  1,  0,  1 }),

            
            RuleMirror("措施·警权", VarPolicyOrderAuthority, VarReformOrderAuthority,
                new int[] {  1,  1,  1,  0,  2,  2, -1, -2, -1, -2, -3 },
                new int[] { -2, -1,  0, -2 }),
            RuleMirror("措施·暂停抗议", VarPolicyOrderProtests, VarReformOrderProtests,
                new int[] {  1,  0,  0, -1,  1,  2, -2, -3, -1, -3, -4 },
                new int[] { -2, -2, -1, -3 }),
            RuleMirror("措施·无审判拘押", VarPolicyOrderDetention, VarReformOrderDetention,
                new int[] {  1, -1,  0, -2,  1,  2, -2, -4, -1, -3, -4 },
                new int[] { -3, -3, -1, -4 }),

            
            Rule("联动·守旧派满意", VarOldGuardContent, null, false,
                new int[] {  1,  0,  0,  0,  1,  0,  0,  0,  0,  0,  0 },
                new int[] {  1,  0,  0,  0 }),
            Rule("联动·与守旧派会谈", VarAutocratSetUpMeeting, null, false,
                new int[] {  1,  0,  0,  0,  1,  0,  0,  0,  0,  0,  0 },
                new int[] {  1,  0,  0,  0 }),

            
            Rule("续期·T5延长", VarExtendT05, null, false,
                new int[] {  0,  0,  0,  0,  0,  0,  0, -1,  0,  0, -1 },
                new int[] {  0,  0,  0,  0 }),
            Rule("续期·T8延长", VarExtendT08, null, false,
                new int[] {  0,  0,  0,  0,  0,  0,  0, -1,  0,  0, -1 },
                new int[] {  0,  0,  0,  0 }),
        };

        private static AttitudeRule Rule(string key, string varA, string varB, bool mirrored, int[] asm, int[] court,
            bool routeGroup = false)
        {
            return new AttitudeRule
            {
                Key = key, VarA = varA, VarB = varB, Mirrored = mirrored, Assembly = asm, Court = court,
                RouteGroup = routeGroup,
            };
        }

        private static AttitudeRule RuleMirror(string key, string policyVar, string reformVar, int[] asm, int[] court)
        {
            return Rule(key, policyVar, reformVar, true, asm, court);
        }

        
        
        

        
        internal static int Step(int? v, int hi, int lo)
        {
            if (!v.HasValue) return 0;
            if (v.Value >= hi) return 1;
            if (v.Value <= lo) return -1;
            return 0;
        }

        




        internal static int RouteOf(AttitudeModInputs i, out bool conflict)
        {
            bool dem = i.Reformist == 1;
            bool auto = i.Dictator == 1 || i.Autocrat == 1;
            
            
            conflict = dem && (auto || i.Emergency == 1);
            if (auto) return RouteCentralist;
            if (dem) return RouteDemocratic;
            if (i.AutocratIntention == 1 || i.DictatorIntention == 1) return RouteCentralist;
            if (i.ReformistIntention == 1) return RouteDemocratic;
            return RouteNone;
        }

        
        internal static int StageOf(AttitudeModInputs i)
        {
            return i.ReformProposalOpen == 1 ? 1 : 0;
        }

        
        internal static int EmergencyOf(AttitudeModInputs i)
        {
            return i.Emergency == 1 ? 1 : 0;
        }

        



        private static int RuleValue(AttitudeRule r, AttitudeModInputs i, out bool fromReform)
        {
            fromReform = r.Mirrored && UseReformMirror(i);
            int? v = GetVar(i, r.VarA);
            if (!v.HasValue) return -1;      
            return v.Value;
        }

        
        internal static int? MirrorPick(int? policyValue, int? reformValue, bool draft)
        {
            return draft ? reformValue : policyValue;
        }

        
        internal static int? GetVar(AttitudeModInputs i, string name)
        {
            switch (name)
            {
                case VarReformistPath: return i.Reformist;
                case VarDictatorPath: return i.Dictator;
                case VarAutocratPath: return i.Autocrat;
                case VarReformProposalOpen: return i.ReformProposalOpen;
                case VarEmergency: return i.Emergency;
                case VarAutocratCourtVoteSuccess: return i.AutocratCourtVoteSuccess;
                case VarPolicyVetoLimited: case VarReformVetoLimited: return i.VetoLimited;
                case VarPolicyVetoLoophole: case VarReformVetoLoophole: return i.VetoLoophole;
                case VarPolicyVetoRemoved: case VarReformVetoRemoved: return i.VetoRemoved;
                case VarPolicyAmendmentNoCourt: case VarReformAmendmentNoCourt: return i.AmendmentNoCourt;
                case VarPolicyThreshold15: case VarReformThreshold15: return i.Threshold15;
                case VarPolicyThreshold8: case VarReformThreshold8: return i.Threshold8;
                case VarPolicyThreshold3: case VarReformThreshold3: return i.Threshold3;
                case VarPolicyDecreeStronger: case VarReformDecreeStronger: return i.DecreeStronger;
                case VarPolicyDecreeWeaker: case VarReformDecreeWeaker: return i.DecreeWeaker;
                case VarPolicyDecreeRemoved: case VarReformDecreeRemoved: return i.DecreeRemoved;
                case VarPolicyJudgesPresident: case VarReformJudgesPresident: return i.JudgesImpeachmentPresident;
                case VarPolicyHonoraryAbolished: case VarReformHonoraryAbolished: return i.HonoraryAbolished;
                case VarPolicyHonoraryNoImmunity: case VarReformHonoraryNoImmunity: return i.HonoraryNoImmunity;
                case VarPolicyTermLimits2: case VarReformTermLimits2: return i.TermLimits2;
                case VarPolicyOrderAuthority: case VarReformOrderAuthority: return i.OrderAuthority;
                case VarPolicyOrderProtests: case VarReformOrderProtests: return i.OrderSuspendedProtests;
                case VarPolicyOrderDetention: case VarReformOrderDetention: return i.OrderDetention;
                case VarOldGuardContent: return i.OldGuardContent;
                case VarAutocratSetUpMeeting: return i.AutocratSetUpMeeting;
                case VarExtendT05: return i.ExtendEmergencyTurn05;
                case VarExtendT08: return i.ExtendEmergencyTurn08;
                default: return null;
            }
        }

        private static void AddDouble(double[] dst, int[] src, double scale)
        {
            if (dst == null || src == null) return;
            int n = dst.Length < src.Length ? dst.Length : src.Length;
            for (int k = 0; k < n; k++) dst[k] += src[k] * scale;
        }

        private static void AddInt(int[] dst, int[] src)
        {
            if (dst == null || src == null) return;
            int n = dst.Length < src.Length ? dst.Length : src.Length;
            for (int k = 0; k < n; k++) dst[k] += src[k];
        }

        private static int[] Zero(int n) { return new int[n]; }
        private static double[] ZeroD(int n) { return new double[n]; }

        
        internal static int ClampAssembly(int v)
        {
            if (v > AssemblyClamp) return AssemblyClamp;
            if (v < -AssemblyClamp) return -AssemblyClamp;
            return v;
        }

        
        internal static int ClampCourt(int v)
        {
            if (v > CourtClamp) return CourtClamp;
            if (v < -CourtClamp) return -CourtClamp;
            return v;
        }

        
        internal static AttitudeModBreakdown Parliament(AttitudeModInputs i, AttitudeModCfg c)
        {
            var b = new AttitudeModBreakdown();
            b.Ideo = Zero(CellCount);
            b.Econ = Zero(CellCount);
            b.Unrest = Zero(CellCount);
            b.Route = Zero(CellCount);
            b.Clause = Zero(CellCount);
            b.Sum = Zero(CellCount);
            b.Raw = ZeroD(CellCount);
            b.RouteKind = RouteOf(i, out b.RouteConflict);
            b.Stage = StageOf(i);
            b.Emergency = EmergencyOf(i);

            
            if (c.Ideo)
            {
                int sMal = Step(i.Malenyevist, MalHigh, MalLow);
                int sCap = Step(i.Capitalist, CapHigh, CapLow);
                int sSol = Step(i.Sollist, SolHigh, SolLow);
                int sDem = Step(i.Democratic, DemHigh, DemLow);
                for (int k = 0; k < CellCount; k++)
                {
                    int[] row = IdeoAffinity[k];
                    b.Ideo[k] = row[0] * sMal + row[1] * sCap + row[2] * sSol + row[3] * sDem;
                }
            }
            
            if (c.Econ && i.EconomyIndicator.HasValue)
            {
                if (i.EconomyIndicator.Value >= EconGood) AddInt(b.Econ, EconGoodAff);
                else if (i.EconomyIndicator.Value <= EconBad) AddInt(b.Econ, EconBadAff);
            }
            
            if (c.Unrest && i.CountryUnrest.HasValue
                && i.CountryUnrest.Value >= UnrestHigh && i.TurnNo >= UnrestMinTurn)
                AddInt(b.Unrest, UnrestHighAff);

            
            double[] route = ZeroD(CellCount), clause = ZeroD(CellCount);
            EvaluateRules(i, c, false, route, clause, out string hits);
            b.HitKeys = hits;
            for (int k = 0; k < CellCount; k++)
            {
                b.Route[k] = (int)Math.Round(route[k], MidpointRounding.AwayFromZero);
                b.Clause[k] = (int)Math.Round(clause[k], MidpointRounding.AwayFromZero);
                b.Raw[k] = b.Ideo[k] + b.Econ[k] + b.Unrest[k] + route[k] + clause[k];
                b.Sum[k] = ClampAssembly(RoundAway(b.Raw[k]));
            }
            return b;
        }

        
        internal static AttitudeModBreakdown Court(AttitudeModInputs i, AttitudeModCfg c)
        {
            var b = new AttitudeModBreakdown();
            b.Ideo = Zero(BlocCount);
            b.Econ = Zero(BlocCount);
            b.Unrest = Zero(BlocCount);
            b.Route = Zero(BlocCount);
            b.Clause = Zero(BlocCount);
            b.Sum = Zero(BlocCount);
            b.Raw = ZeroD(BlocCount);
            b.RouteKind = RouteOf(i, out b.RouteConflict);
            b.Stage = StageOf(i);
            b.Emergency = EmergencyOf(i);

            if (c.Ideo)
            {
                int sSol = Step(i.Sollist, SolHigh, SolLow);
                int sDem = Step(i.Democratic, DemHigh, DemLow);
                int sCap = Step(i.Capitalist, CapHigh, CapLow);
                for (int k = 0; k < BlocCount; k++)
                    b.Ideo[k] = CourtSollAff[k] * sSol + CourtDemAff[k] * sDem + CourtCapAff[k] * sCap;
            }
            if (c.Econ && i.EconomyIndicator.HasValue)
            {
                int ed = i.EconomyIndicator.Value;
                if (ed >= EconGood) AddInt(b.Econ, CourtEconGoodAff);
                else if (ed <= EconBad) AddInt(b.Econ, CourtEconBadAff);
                if (ed <= EconCrisis) AddInt(b.Econ, CourtEconCrisisAff);
            }
            if (c.Unrest && i.CountryUnrest.HasValue
                && i.CountryUnrest.Value >= UnrestHigh && i.TurnNo >= UnrestMinTurn)
                AddInt(b.Unrest, CourtUnrestAff);

            double[] route = ZeroD(BlocCount), clause = ZeroD(BlocCount);
            EvaluateRules(i, c, true, route, clause, out string hits);
            b.HitKeys = hits;
            for (int k = 0; k < BlocCount; k++)
            {
                b.Route[k] = (int)Math.Round(route[k], MidpointRounding.AwayFromZero);
                b.Clause[k] = (int)Math.Round(clause[k], MidpointRounding.AwayFromZero);
                b.Raw[k] = b.Ideo[k] + b.Econ[k] + b.Unrest[k] + route[k] + clause[k];
                b.Sum[k] = ClampCourt(RoundAway(b.Raw[k]));
            }
            return b;
        }

        




        private static void EvaluateRules(AttitudeModInputs i, AttitudeModCfg c, bool forCourt,
            double[] route, double[] clause, out string hits)
        {
            var sb = new System.Text.StringBuilder();
            for (int r = 0; r < Rules.Length; r++)
            {
                AttitudeRule rule = Rules[r];
                
                bool isRouteGroup = rule.RouteGroup;
                if (isRouteGroup && !c.Route) continue;
                if (!isRouteGroup && !c.Clause) continue;
                bool fromReform;
                int v = RuleValue(rule, i, out fromReform);
                if (v != 1) continue;                       
                double scale = fromReform ? DraftScale : 1.0;
                int[] vec = forCourt ? rule.Court : rule.Assembly;
                if (isRouteGroup) AddDouble(route, vec, scale);
                else AddDouble(clause, vec, scale);
                if (sb.Length > 0) sb.Append("+");
                sb.Append(rule.Key).Append(fromReform ? "(草案×0.5)" : "");
            }
            hits = sb.ToString();
        }

        








        internal const int RouteGroupRuleCount = 6;

        










        internal static int RoundHalfTowardZero(double v)
        {
            
            
            double a = Math.Abs(v);
            double fl = Math.Floor(a);
            double frac = a - fl;
            double mag = fl + (frac > 0.5 ? 1.0 : 0.0);
            int r = (int)mag;
            return v < 0 ? -r : r;
        }

        
        private static int RoundAway(double v)
        {
            return RoundHalfTowardZero(v);
        }

        
        
        

        







        internal static bool NeedsRecompute(int cachedTurn, int currentTurn, bool hasValues)
        {
            if (currentTurn < 1) return true;
            return !(hasValues && cachedTurn == currentTurn);
        }

        
        internal static int StepToward(int current, int target, int maxStep)
        {
            if (maxStep < 0) maxStep = 0;
            int d = target - current;
            if (d > maxStep) return current + maxStep;
            if (d < -maxStep) return current - maxStep;
            return target;
        }

        
        internal static bool IsShock(AttitudeModState prev, bool hasPrev, int route, int emergency, int deal, int stage)
        {
            if (!hasPrev) return false;
            return prev.PrevRoute != route || prev.PrevEmergency != emergency
                || prev.PrevDeal != deal || prev.PrevStage != stage;
        }

        
        internal static AttitudeModEffective Advance(AttitudeModBreakdown par, AttitudeModBreakdown court,
            AttitudeModState prev, bool hasPrev, AttitudeModCfg c, int emergency, int deal, int turnNo,
            out AttitudeModState next)
        {
            var e = new AttitudeModEffective();
            e.ParliamentClamped = Zero(CellCount);
            e.CourtClamped = Zero(BlocCount);
            e.RouteKind = par.RouteKind;
            e.Stage = par.Stage;
            e.Emergency = emergency;
            e.RouteConflict = par.RouteConflict || court.RouteConflict;

            next = new AttitudeModState();
            next.EffIdeo = Zero(CellCount);
            next.EffStyle = Zero(CellCount);
            next.CourtEffIdeo = Zero(BlocCount);
            next.CourtEffStyle = Zero(BlocCount);
            next.PrevRoute = par.RouteKind;
            next.PrevEmergency = emergency;
            next.PrevDeal = deal;
            next.PrevStage = par.Stage;
            next.TurnNo = turnNo;

            bool shock = IsShock(prev, hasPrev, par.RouteKind, emergency, deal, par.Stage);
            e.Shock = shock;

            int ideoStep = c.SlopeClamp ? IdeoSlopePerTurn : 9999;
            int styleStep = c.Inertia ? (shock ? StyleStepShock : StyleStepNormal) : 9999;

            for (int k = 0; k < CellCount; k++)
            {
                int ti = par.Ideo[k] + par.Econ[k] + par.Unrest[k];
                int ts = par.Route[k] + par.Clause[k];
                if (hasPrev)
                {
                    next.EffIdeo[k] = StepToward(prev.EffIdeo[k], ti, ideoStep);
                    next.EffStyle[k] = StepToward(prev.EffStyle[k], ts, styleStep);
                }
                else
                {
                    next.EffIdeo[k] = ti;
                    next.EffStyle[k] = ts;
                }
                e.ParliamentClamped[k] = ClampAssembly(next.EffIdeo[k] + next.EffStyle[k]);
            }
            for (int b = 0; b < BlocCount; b++)
            {
                int ti = court.Ideo[b] + court.Econ[b] + court.Unrest[b];
                int ts = court.Route[b] + court.Clause[b];
                if (hasPrev)
                {
                    next.CourtEffIdeo[b] = StepToward(prev.CourtEffIdeo[b], ti, ideoStep);
                    next.CourtEffStyle[b] = StepToward(prev.CourtEffStyle[b], ts, styleStep);
                }
                else
                {
                    next.CourtEffIdeo[b] = ti;
                    next.CourtEffStyle[b] = ts;
                }
                e.CourtClamped[b] = ClampCourt(next.CourtEffIdeo[b] + next.CourtEffStyle[b]);
            }
            return e;
        }

        
        internal static int ParliamentAttitude(int baseAtt, int mods, int bribe)
        {
            return VoteModelPlan.ClampAttitude(baseAtt + ClampAssembly(mods) + bribe);
        }

        
        internal static int CourtAttitude(int courtBase, int modifier, int dyn, int bribe)
        {
            return VoteModelPlan.ClampAttitude(courtBase + modifier + ClampCourt(dyn) + bribe);
        }

        

        internal static int[] ParliamentBribe(int?[] groupTiers)
        {
            var a = Zero(CellCount);
            for (int k = 0; k < CellCount; k++)
            {
                try
                {
                    if (k >= VoteUiData.Cells.Length) continue;
                    string g = VoteUiData.Cells[k].Group;
                    int gi = VoteBribePlan.IndexOf(g);
                    if (gi < 0 || groupTiers == null || gi >= groupTiers.Length) continue;
                    if (!groupTiers[gi].HasValue) continue;
                    int tier = groupTiers[gi].Value;
                    if (tier <= 0) continue;
                    if (!VoteUiData.GroupCovers(g, k)) continue;
                    a[k] = tier;
                }
                catch { a[k] = 0; }
            }
            return a;
        }

        
        internal static int[] ParliamentAttitudes(int[] baseAtt, int[] mods, int?[] groupTiers)
        {
            int[] bribe = ParliamentBribe(groupTiers);
            var att = Zero(CellCount);
            for (int k = 0; k < CellCount; k++)
            {
                int b = (baseAtt != null && k < baseAtt.Length) ? baseAtt[k] : 0;
                int m = (mods != null && k < mods.Length) ? mods[k] : 0;
                att[k] = ParliamentAttitude(b, m, bribe[k]);
            }
            return att;
        }

        
        
        

        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            int n = VoteModelPlan.AttitudeCount;
            if (n != 9) errs.Add("档数=" + n + "（人类 2026-12-26：**9 档** −4..+4）");
            int min = VoteModelPlan.AttitudeMin, max = VoteModelPlan.AttitudeMax;
            if (min != -4 || max != 4) errs.Add("态度值域被改了（" + min + ".." + max + "，应 −4..+4）");
            int cells = VoteUiData.CellCount, blocs = VoteModelPlan.CourtBloc4Count;
            if (cells != CellCount) errs.Add("议会格数=" + cells + "（应 " + CellCount + "）");
            if (blocs != BlocCount) errs.Add("法院仓数=" + blocs + "（应 " + BlocCount + "）");
            
            int asmClamp = AssemblyClamp, courtClamp = CourtClamp;
            if (asmClamp != 8) errs.Add("议会夹子=" + asmClamp + "（商定：±8）");
            if (courtClamp != 6) errs.Add("法院夹子=" + courtClamp + "（商定：±6）");

            
            
            
            {
                int rc = 0;
                for (int r = 0; r < Rules.Length; r++)
                {
                    string k = Rules[r].Key ?? "";
                    bool pref = k.StartsWith("路线·", StringComparison.Ordinal)
                        || k.StartsWith("阶段·", StringComparison.Ordinal)
                        || k.StartsWith("紧急·", StringComparison.Ordinal)
                        || k.StartsWith("结果·", StringComparison.Ordinal);
                    if (Rules[r].RouteGroup) rc++;
                    if (Rules[r].RouteGroup != pref)
                        errs.Add("规则[" + r + "]「" + k + "」的 RouteGroup=" + Rules[r].RouteGroup
                            + " 与键的 §1 前缀不一致（" + pref + "）");
                }
                if (rc != RouteGroupRuleCount)
                    errs.Add("RouteGroup=true 的规则数=" + rc + "（应 " + RouteGroupRuleCount + "）");
            }

            
            if (IdeoAffinity.Length != CellCount) errs.Add("IdeoAffinity 行数=" + IdeoAffinity.Length);
            else
            {
                for (int k = 0; k < CellCount; k++)
                {
                    if (IdeoAffinity[k] == null || IdeoAffinity[k].Length != 4)
                    { errs.Add("IdeoAffinity 第 " + k + " 行不是 4 列"); continue; }
                    for (int a = 0; a < 4; a++)
                        if (IdeoAffinity[k][a] < -1 || IdeoAffinity[k][a] > 1)
                            errs.Add("IdeoAffinity[" + k + "][" + a + "]=" + IdeoAffinity[k][a] + "（应 ∈ {−1,0,+1}）");
                    if (IdeoAffinity[k][0] != 0 && IdeoAffinity[k][0] == IdeoAffinity[k][2])
                        errs.Add("格 " + k + " 同时吃 Mal 与 Sol 的同向分（R6 规避被破坏）");
                }
                for (int ax = 0; ax < 4; ax++)
                {
                    int hit = 0;
                    for (int k = 0; k < CellCount; k++) if (IdeoAffinity[k][ax] != 0) hit++;
                    if (hit > 5) errs.Add("意识形态第 " + ax + " 轴动了 " + hit + " 个派系（> 5）");
                }
            }

            
            if (Rules.Length != 27) errs.Add("规则数=" + Rules.Length + "（应 27）");
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);
            for (int r = 0; r < Rules.Length; r++)
            {
                AttitudeRule rule = Rules[r];
                if (string.IsNullOrEmpty(rule.Key)) errs.Add("规则 " + r + " 的键为空");
                else if (!seenKeys.Add(rule.Key)) errs.Add("规则键重复：" + rule.Key);
                if (rule.Assembly == null || rule.Assembly.Length != CellCount)
                    errs.Add("规则「" + rule.Key + "」的 Assembly 长度="
                        + (rule.Assembly == null ? "null" : rule.Assembly.Length.ToString()) + "（应 " + CellCount + "）");
                if (rule.Court == null || rule.Court.Length != BlocCount)
                    errs.Add("规则「" + rule.Key + "」的 Court 长度="
                        + (rule.Court == null ? "null" : rule.Court.Length.ToString()) + "（应 " + BlocCount + "）");
                if (string.IsNullOrEmpty(rule.VarA)) errs.Add("规则「" + rule.Key + "」没有 VarA");
                if (rule.Mirrored && string.IsNullOrEmpty(rule.VarB))
                    errs.Add("规则「" + rule.Key + "」标了镜像但没有 VarB");
                
                if (!string.IsNullOrEmpty(rule.VarA) && Array.IndexOf(VarNames, rule.VarA) < 0)
                    errs.Add("规则「" + rule.Key + "」的 VarA 不在 VarNames：" + rule.VarA);
                if (!string.IsNullOrEmpty(rule.VarB) && Array.IndexOf(VarNames, rule.VarB) < 0)
                    errs.Add("规则「" + rule.Key + "」的 VarB 不在 VarNames：" + rule.VarB);
            }

            
            {
                var a = new AttitudeModInputs(); a.Dictator = 1; a.Reformist = 1;
                bool cf; int rt = RouteOf(a, out cf);
                if (rt != RouteCentralist) errs.Add("路线裁决不是 集权 > 民主");
                if (!cf) errs.Add("民主+集权 没有标 conflict");
                var b2 = new AttitudeModInputs(); b2.Autocrat = 1; b2.Emergency = 1;
                bool cf2; int rt2 = RouteOf(b2, out cf2);
                if (rt2 != RouteCentralist) errs.Add("威权+紧急 的路线档不是集权");
                if (cf2) errs.Add("威权+紧急 是原版正常组合，不该标 conflict");
                if (EmergencyOf(b2) != 1) errs.Add("EmergencyOf 没认出紧急状态");
                var c2 = new AttitudeModInputs(); c2.Reformist = 1; c2.ReformProposalOpen = 1;
                bool cf3;
                if (RouteOf(c2, out cf3) != RouteDemocratic) errs.Add("草案期不该改变路线档（阶段轴独立）");
                if (StageOf(c2) != 1) errs.Add("StageOf 没认出草案期");
                var d2 = new AttitudeModInputs();
                bool cf4;
                if (RouteOf(d2, out cf4) != RouteNone) errs.Add("全空时路线档不是未定型");
                if (StageOf(d2) != 0 || EmergencyOf(d2) != 0) errs.Add("全空时阶段/紧急不是 0");
            }

            
            {
                var draft = new AttitudeModInputs();
                draft.ReformProposalOpen = 1;
                draft.DecreeStronger = 1;         
                draft.VetoLimited = 1;
                
                AttitudeModBreakdown cd = Parliament(draft, AttitudeModCfg.Default);
                
                var eff = new AttitudeModInputs();
                eff.DecreeStronger = 1; eff.VetoLimited = 1;
                AttitudeModBreakdown ce = Parliament(eff, AttitudeModCfg.Default);
                int doll = -1, dpol = -1;
                for (int k = 0; k < CellCount; k++) { }
                
                doll = FindRule("条款·总统令最高效力").Assembly[0];
                dpol = doll;
                if (doll != 2) errs.Add("总统令最高效力 USP-C 应为 +2（商定表）");
                
                if (Math.Abs(cd.Raw[0] - ce.Raw[0] * 0.5) > 0.001 && ce.Raw[0] != 0)
                    errs.Add("草案期折算不是 0.5×（草案=" + cd.Raw[0] + " 生效=" + ce.Raw[0] + "）");
            }

            
            {
                var unk = new AttitudeModInputs(); unk.TurnNo = 5;
                AttitudeModBreakdown bp = Parliament(unk, AttitudeModCfg.Default);
                AttitudeModBreakdown bc = Court(unk, AttitudeModCfg.Default);
                for (int k = 0; k < CellCount; k++)
                    if (bp.Sum[k] != 0) errs.Add("全读不到时议会格 " + k + " 的 Σ=" + bp.Sum[k] + "（应 0）");
                for (int k = 0; k < BlocCount; k++)
                    if (bc.Sum[k] != 0) errs.Add("全读不到时法院仓 " + k + " 的 Σ=" + bc.Sum[k] + "（应 0）");
            }

            
            {
                var init = new AttitudeModInputs();
                init.Malenyevist = 0; init.Capitalist = 0; init.Sollist = 0; init.Democratic = 0;
                init.EconomyIndicator = 0; init.CountryUnrest = 3; init.TurnNo = 1;
                AttitudeModBreakdown bp = Parliament(init, AttitudeModCfg.Default);
                AttitudeModBreakdown bc = Court(init, AttitudeModCfg.Default);
                for (int k = 0; k < CellCount; k++)
                    if (bp.Sum[k] != 0) errs.Add("初值下议会格 " + k + " 的 Σ=" + bp.Sum[k] + "（应 0）");
                for (int k = 0; k < BlocCount; k++)
                    if (bc.Sum[k] != 0) errs.Add("初值下法院仓 " + k + " 的 Σ=" + bc.Sum[k] + "（应 0）");
            }

            
            if (ClampAssembly(99) != 8 || ClampAssembly(-99) != -8) errs.Add("ClampAssembly 不对（应 ±8）");
            if (ClampCourt(99) != 6 || ClampCourt(-99) != -6) errs.Add("ClampCourt 不对（应 ±6）");
            if (ParliamentAttitude(4, 99, 0) != 4) errs.Add("最终 +4 夹子失效");
            if (ParliamentAttitude(-4, -99, 0) != -4) errs.Add("最终 −4 夹子失效");
            if (CourtAttitude(-3, -1, 99, 0) != 2) errs.Add("法院 Σ 夹 ±6 失效（−3−1+6=2）");

            
            if (StepToward(0, 5, 1) != 1 || StepToward(0, -5, 2) != -2 || StepToward(3, 3, 1) != 3)
                errs.Add("StepToward 不对");

            
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                string why;
                for (int i = 0; i < VarNames.Length; i++)
                {
                    string v = VarNames[i];
                    if (string.IsNullOrEmpty(v)) { errs.Add("变量名第 " + i + " 项为空"); continue; }
                    if (!seen.Add(v)) errs.Add("变量名重复：" + v);
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(v, out why)))
                        errs.Add("变量名形态致命：" + v + " ⇒ " + why);
                    if (!v.StartsWith("BaseGame.", StringComparison.Ordinal))
                        errs.Add("变量名不是 BaseGame.* ：" + v);
                }
                if (VarNames.Length != 61)
                    errs.Add("本模块读的变量数=" + VarNames.Length + "（应 61）");
                
                if (seen.Contains("BaseGame.Policy_Law_Impeachment_Assembly"))
                    errs.Add("接入了死变量 Policy_Law_Impeachment_Assembly");
                if (seen.Contains("BaseGame.Policy_Order_ExpandedPolice"))
                    errs.Add("接入了 T2 治安反应 Policy_Order_ExpandedPolice（不是紧急三件套）");
            }

            
            {
                
                var c1 = new AttitudeModInputs(); c1.Reformist = 1; c1.ReformProposalOpen = 1;
                
                var c2 = new AttitudeModInputs(); c2.Dictator = 1;
                
                var c3 = new AttitudeModInputs();
                c3.Autocrat = 1; c3.Emergency = 1;
                c3.OrderAuthority = 1; c3.OrderSuspendedProtests = 1; c3.OrderDetention = 1;
                AttitudeModBreakdown b1 = Parliament(c1, AttitudeModCfg.Default);
                AttitudeModBreakdown b2 = Parliament(c2, AttitudeModCfg.Default);
                AttitudeModBreakdown b3 = Parliament(c3, AttitudeModCfg.Default);
                AttitudeModBreakdown b1c = Court(c1, AttitudeModCfg.Default);
                AttitudeModBreakdown b2c = Court(c2, AttitudeModCfg.Default);
                AttitudeModBreakdown b3c = Court(c3, AttitudeModCfg.Default);
                if (b1.Sum == null || b2.Sum == null || b3.Sum == null) errs.Add("验收组合算不出分项");
                if (b1c.Sum == null || b2c.Sum == null || b3c.Sum == null) errs.Add("验收组合（法院）算不出分项");
                else
                {
                    
                    bool anyHit = b3.HitKeys != null && b3.HitKeys.Length > 0
                        && b3.HitKeys.IndexOf("紧急·总闸", StringComparison.Ordinal) >= 0
                        && b3.HitKeys.IndexOf("措施·警权", StringComparison.Ordinal) >= 0;
                    if (!anyHit) errs.Add("验收组合③ 的命中规则里没有「紧急·总闸 / 措施·警权」：" + (b3.HitKeys ?? "null"));
                }
            }
            return errs;
        }

        private static AttitudeRule FindRule(string key)
        {
            for (int i = 0; i < Rules.Length; i++)
                if (string.Equals(Rules[i].Key, key, StringComparison.Ordinal)) return Rules[i];
            return new AttitudeRule { Assembly = new int[CellCount], Court = new int[BlocCount] };
        }
    }
}
