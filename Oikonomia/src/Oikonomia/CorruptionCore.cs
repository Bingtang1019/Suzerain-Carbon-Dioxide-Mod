























using System;
using System.Collections.Generic;

namespace Oikonomia
{
    internal static class CorruptionCore
    {
        
        
        

        internal const int TrackAdmin = 0;
        internal const int TrackDonation = 1;
        internal const int TrackCapacity = 2;

        internal const int MinTier = 1;
        internal const int MaxTier = 6;

        internal const int BaseAdmin = 3;       
        internal const int BaseDonation = 2;    
        internal const int BaseCapacity = 1;    

        
        internal const int LockAdmin = 3;       
        internal const int LockDonation = 4;    
        internal const int LockCapacity = 4;    
        internal const int CapTier = 5;         

        
        internal static readonly string[] AdminNames =
            { "无孔不入", "决疣溃痈", "明推暗就", "燕过留痕", "癣疥之疾", "弊绝风清" };
        internal static readonly string[] DonationNames =
            { "贪墨成风", "政以贿成", "因缘为市", "假公济私", "投桃报李", "门无私谒" };
        internal static readonly string[] CapacityNames =
            { "千疮百孔", "弊车羸马", "浮光掠影", "差强人意", "粲然可观", "洞隐烛微" };

        
        
        

        
        internal const string FlagACP = "BaseGame.Policy_Order_AntiCorruptionPolice";
        internal const string FlagSSP = "BaseGame.Policy_Order_SecretStatePolice";
        internal const string FlagEmergency = "BaseGame.Policy_Law_EmergencyDecree";

        
        internal const string SitCorruptionTackled = "BaseGame.Situation_Order_CorruptionTackled";
        internal const string SitAntiCorruptionTrials = "BaseGame.Situation_Order_AntiCorruptionTrials";
        internal const string SitAntiCorruptionCampaign = "BaseGame.Situation_Law_AntiCorruptionCampaign";

        
        internal const string OrderFreedomAct = "BaseGame.Policy_Order_FreedomAct";
        internal const string OrderDetentionNoTrial = "BaseGame.Policy_Order_DetentionWithoutTrial";
        internal const string OrderAuthority = "BaseGame.Policy_Order_Authority";
        internal const string OrderSuspendedProtests = "BaseGame.Policy_Order_SuspendedProtests";
        internal const string OrderExpandedPolice = "BaseGame.Policy_Order_ExpandedPolice";
        internal const string OrderCrowdControl = "BaseGame.Policy_Order_CrowdControlMeasures";
        internal const string OrderGendarmerie = "BaseGame.Policy_Order_Gendarmerie";
        internal const string OrderSecurityPrivileges = "BaseGame.Policy_Order_SecurityPrivileges";
        internal const string OrderSecurityAct = "BaseGame.Policy_Order_SecurityAct";
        internal const string LawStabilityDecree = "BaseGame.Policy_Law_StabilityDecree";
        internal const string LawBanRedYouth = "BaseGame.Policy_Law_Ban_RedYouth";
        internal const string LawBanYoungSords = "BaseGame.Policy_Law_Ban_YoungSords";
        internal const string LawBanWPB = "BaseGame.Policy_Law_Ban_WPB";
        internal const string LawBanBFP = "BaseGame.Policy_Law_Ban_BFP";
        internal const string LawImpeachmentRemoved = "BaseGame.Policy_Law_Impeachment_Removed";
        internal const string ReformJudgesPresident = "BaseGame.Reform_Law_Judges_Impeachment_President";
        internal const string DecHeronOfferBribe = "BaseGame.Decision_Turn07_HeronMeeting_OfferBribe";
        internal const string InvOpposition = "BaseGame.Turn05_SnO_Investigate_Opposition";

        
        internal const string DecLobbyingDontBribe = "BaseGame.Decision_Turn06_Lobbying_DontBribe";
        internal const string DecLobbyingBribe = "BaseGame.Decision_Turn06_Lobbying_Bribe";
        internal const string DecLobbyingBribe2 = "BaseGame.Decision_Turn06_Lobbying_Bribe2";
        internal const string DecLobbyingBribe3 = "BaseGame.Decision_Turn06_Lobbying_Bribe3";
        internal const string DecHeronSendNia = "BaseGame.Decision_Turn07_HeronMeeting_SendNia";
        internal const string DecHeronIgnore = "BaseGame.Decision_Turn07_HeronMeeting_Ignore";
        internal const string InvOligarchs = "BaseGame.Turn05_SnO_Investigate_Oligarchs";
        internal const string LawElectoralFundingReform = "BaseGame.Policy_Law_ElectoralFundingReform";
        internal const string OrderPrivatePrisons = "BaseGame.Policy_Order_PrivatePrisons";

        
        internal const string LawAntiCorruptionPolice = "BaseGame.Policy_Law_AntiCorruptionPolice";
        internal const string OrderCommunityPolice = "BaseGame.Policy_Order_CommunityPolice";
        internal const string OrderIncreasedInteriorFunding = "BaseGame.Policy_Order_IncreasedInteriorFunding";
        internal const string OrderDecreasedInteriorFunding = "BaseGame.Policy_Order_DecreasedInteriorFunding";
        internal const string LawIncreasedJusticeFunding = "BaseGame.Policy_Law_IncreasedJusticeFunding";
        internal const string LawDecreasedJusticeFunding = "BaseGame.Policy_Law_DecreasedJusticeFunding";
        internal const string LawImpeachmentAssembly = "BaseGame.Policy_Law_Impeachment_Assembly";
        internal const string LawImpeachmentHarder = "BaseGame.Policy_Law_Impeachment_Harder";
        internal const string ReformJudgesAssembly = "BaseGame.Reform_Law_Judges_Impeachment_Assembly";
        internal const string InvOldGuard = "BaseGame.Turn05_SnO_Investigate_OldGuard";

        
        internal const string VarSeverity = "BaseGame.LeakedScandals_Severity";

        

        
        internal static readonly string[] SspScandal = {
            "BaseGame.LeakedScandal_SecretState_DetainFrensRicter",
            "BaseGame.LeakedScandal_SecretState_DetainKesaroKibener",
            "BaseGame.LeakedScandal_SecretState_DetainLiviaSuno",
            "BaseGame.LeakedScandal_SecretState_DetainPetrVectern",
            "BaseGame.LeakedScandal_SecretState_KillFrensRicter",
            "BaseGame.LeakedScandal_SecretState_KillKesaroKibener",
            "BaseGame.LeakedScandal_SecretState_KillLiviaSuno",
            "BaseGame.LeakedScandal_SecretState_KillOrsoHawker",
            "BaseGame.LeakedScandal_SecretState_KillPetrVectern",
        };

        
        internal static readonly string[] OligarchScandal = {
            "BaseGame.LeakedScandal_GusManger_UnderhallCollusion",
            "BaseGame.LeakedScandal_MarcelKoronti_MediaDeal",
            "BaseGame.LeakedScandal_MarcelKoronti_TipOffInvestigation",
            "BaseGame.LeakedScandal_WalterTusk_TaxCutLargeCorp",
        };

        
        internal static readonly string[] PrivatizationScandal = {
            "BaseGame.LeakedScandal_PrivatizationShares_Both",
            "BaseGame.LeakedScandal_PrivatizationShares_MarcelKoronti",
            "BaseGame.LeakedScandal_PrivatizationShares_WalterTusk",
        };

        

        internal static readonly string[] PartyScandalSingles = {
            "BaseGame.LeakedScandal_AlbinClavin_Bribe",
            "BaseGame.LeakedScandal_AlbinClavin_BribeSelectedVP",
            "BaseGame.LeakedScandal_Franc_StateUniversity",
            "BaseGame.LeakedScandal_FrensRicter_Bribe",
            "BaseGame.LeakedScandal_FrensRicter_TaurusBribe",
            "BaseGame.LeakedScandal_HiddenFunding_RedYouth",
            "BaseGame.LeakedScandal_HiddenFunding_YoungSords",
            "BaseGame.LeakedScandal_WalterTusk_BailOutBusinesses",
            "BaseGame.LeakedScandal_WalterTusk_UnderhallBribe",
            "BaseGame.LeakedScandal_HeronGaraci_Bribe",
        };

        internal const string ScandalHeronGaraciBribe = "BaseGame.LeakedScandal_HeronGaraci_Bribe";

        
        internal static readonly string[] BanGroup = {
            LawBanRedYouth, LawBanYoungSords, LawBanWPB, LawBanBFP,
        };

        
        internal const int CapOligarchBucket = 3;   
        internal const int CapPartyBucket = 3;      
        internal const int CapSspBucket = 2;        
        internal const int CapBanGroup = 2;         

        
        
        

        




        internal sealed class Readings
        {
            private readonly Dictionary<string, bool?> _vals =
                new Dictionary<string, bool?>(StringComparer.Ordinal);
            private bool _sevSeen;
            private int? _sev;

            
            internal void Set(string name, bool? value)
            {
                if (!string.IsNullOrEmpty(name)) _vals[name] = value;
            }

            
            internal void SetSeverity(int? value) { _sev = value; _sevSeen = true; }

            
            internal bool On(string name)
            {
                bool? v;
                return _vals.TryGetValue(name, out v) && v == true;
            }

            
            internal bool? Raw(string name)
            {
                bool? v;
                return _vals.TryGetValue(name, out v) ? v : null;
            }

            
            internal int? Severity { get { return _sevSeen ? _sev : null; } }

            
            internal int UnknownCount
            {
                get
                {
                    int n = 0;
                    foreach (var kv in _vals) if (kv.Value == null) n++;
                    if (_sevSeen && _sev == null) n++;
                    return n;
                }
            }

            
            internal string[] UnknownNames()
            {
                var list = new List<string>();
                foreach (var kv in _vals) if (kv.Value == null) list.Add(kv.Key);
                if (_sevSeen && _sev == null) list.Add(VarSeverity);
                list.Sort(StringComparer.Ordinal);
                return list.ToArray();
            }

            
            internal int Count
            {
                get { return _vals.Count + (_sevSeen ? 1 : 0); }
            }
        }

        
        internal static string[] AllBoolNames()
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var list = new List<string>();
            Action<string> add = delegate(string n)
            {
                if (!string.IsNullOrEmpty(n) && seen.Add(n)) list.Add(n);
            };

            add(FlagACP); add(FlagSSP); add(FlagEmergency);
            add(SitCorruptionTackled); add(SitAntiCorruptionTrials); add(SitAntiCorruptionCampaign);

            
            add(OrderFreedomAct); add(OrderDetentionNoTrial); add(OrderAuthority);
            add(OrderSuspendedProtests); add(OrderExpandedPolice); add(OrderCrowdControl);
            add(OrderGendarmerie); add(OrderSecurityPrivileges); add(OrderSecurityAct);
            add(LawStabilityDecree); add(LawBanRedYouth); add(LawBanYoungSords);
            add(LawBanWPB); add(LawBanBFP);
            add(LawImpeachmentRemoved); add(ReformJudgesPresident);
            add(DecHeronOfferBribe); add(InvOpposition);

            
            add(DecLobbyingDontBribe); add(DecLobbyingBribe); add(DecLobbyingBribe2);
            add(DecLobbyingBribe3); add(DecHeronSendNia); add(DecHeronIgnore);
            add(InvOligarchs); add(LawElectoralFundingReform); add(OrderPrivatePrisons);

            
            add(LawAntiCorruptionPolice); add(OrderCommunityPolice);
            add(OrderIncreasedInteriorFunding); add(OrderDecreasedInteriorFunding);
            add(LawIncreasedJusticeFunding); add(LawDecreasedJusticeFunding);
            add(LawImpeachmentAssembly); add(LawImpeachmentHarder);
            add(ReformJudgesAssembly); add(InvOldGuard);

            
            for (int i = 0; i < SspScandal.Length; i++) add(SspScandal[i]);
            for (int i = 0; i < OligarchScandal.Length; i++) add(OligarchScandal[i]);
            for (int i = 0; i < PrivatizationScandal.Length; i++) add(PrivatizationScandal[i]);
            for (int i = 0; i < PartyScandalSingles.Length; i++) add(PartyScandalSingles[i]);

            return list.ToArray();
        }

        
        
        

        
        internal static int Clamp(int v)
        {
            return v < MinTier ? MinTier : (v > MaxTier ? MaxTier : v);
        }

        
        internal static string TrackName(int track)
        {
            switch (track)
            {
                case TrackAdmin: return "admin";
                case TrackDonation: return "donation";
                case TrackCapacity: return "capacity";
            }
            return "?";
        }

        
        internal static string TierName(int track, int tier)
        {
            string[] a = track == TrackAdmin ? AdminNames
                       : track == TrackDonation ? DonationNames
                       : track == TrackCapacity ? CapacityNames : null;
            if (a == null || tier < MinTier || tier > MaxTier) return "?";
            return a[tier - 1];
        }

        
        internal static string SeverityOf(int tier)
        {
            if (tier <= 2) return "High";
            if (tier <= 4) return "Medium";
            return "Low";
        }

        private static void Trace(List<string> t, string label, int delta)
        {
            if (t == null || delta == 0) return;
            t.Add(label + (delta > 0 ? "+" : "") + delta.ToString());
        }

        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal static bool IsLocked(bool hasSSP, bool hasACP, bool isEmergency)
        {
            if (hasACP) return false;
            return hasSSP || isEmergency;
        }

        
        internal static bool IsCapped5(bool hasSSP, bool hasACP, bool isEmergency)
        {
            if (hasSSP && hasACP) return true;          
            if (hasSSP) return false;                   
            if (isEmergency && !hasACP) return false;   
            if (isEmergency) return true;               
            return false;                               
        }

        


        internal static void ApplyLocks(int rawAdmin, int rawDonation, int rawCapacity,
            bool hasSSP, bool hasACP, bool isEmergency,
            out int admin, out int donation, out int capacity)
        {
            int ra = Clamp(rawAdmin), rd = Clamp(rawDonation), rc = Clamp(rawCapacity);

            if (hasSSP && hasACP)                      
            {
                admin = Math.Min(ra, CapTier);
                donation = Math.Min(rd, CapTier);
                capacity = Math.Min(rc, CapTier);
            }
            else if (hasSSP)                            
            {
                admin = LockAdmin; donation = LockDonation; capacity = LockCapacity;
            }
            else if (isEmergency && !hasACP)            
            {
                admin = LockAdmin; donation = LockDonation; capacity = LockCapacity;
            }
            else if (isEmergency)                       
            {
                admin = Math.Min(ra, CapTier);
                donation = Math.Min(rd, CapTier);
                capacity = Math.Min(rc, CapTier);
            }
            else if (hasACP)                            
            {
                admin = ra; donation = rd; capacity = rc;
            }
            else                                        
            {
                admin = ra;
                donation = rd;
                capacity = Math.Min(rc, CapTier);
            }

            admin = Clamp(admin);
            donation = Clamp(donation);
            capacity = Clamp(capacity);
        }

        
        
        

        
        internal static int Ladder(Readings r)
        {
            if (r.On(SitAntiCorruptionTrials)) return 2;
            if (r.On(SitCorruptionTackled)) return 1;
            return 0;
        }

        
        internal static bool SspScandalTriggered(Readings r)
        {
            for (int i = 0; i < SspScandal.Length; i++) if (r.On(SspScandal[i])) return true;
            return false;
        }

        
        internal static int OligarchScandalCount(Readings r)
        {
            int n = 0;
            for (int i = 0; i < OligarchScandal.Length; i++) if (r.On(OligarchScandal[i])) n++;
            return n;
        }

        





        internal static int PartyScandalCount(Readings r)
        {
            int n = 0;
            bool offerBribe = r.On(DecHeronOfferBribe);
            for (int i = 0; i < PartyScandalSingles.Length; i++)
            {
                string name = PartyScandalSingles[i];
                if (!r.On(name)) continue;
                if (name == ScandalHeronGaraciBribe && offerBribe) continue;   
                n++;
            }
            for (int i = 0; i < PrivatizationScandal.Length; i++)
            {
                if (r.On(PrivatizationScandal[i])) { n++; break; }              
            }
            return n;
        }

        



        internal static int ScoreAdmin(Readings r, bool locked, List<string> trace)
        {
            int s = BaseAdmin;

            int ladder = Ladder(r);
            if (ladder > 0) { s += ladder; Trace(trace, "ladder", ladder); }

            if (r.On(OrderFreedomAct)) { s += 1; Trace(trace, "freedomact", 1); }

            
            if (r.On(FlagEmergency)) { s -= 1; Trace(trace, "emergency", -1); }
            if (r.On(OrderDetentionNoTrial)) { s -= 1; Trace(trace, "detention", -1); }
            if (r.On(OrderAuthority)) { s -= 1; Trace(trace, "authority", -1); }
            if (r.On(OrderSuspendedProtests)) { s -= 1; Trace(trace, "suspendedprotests", -1); }
            if (r.On(OrderExpandedPolice)) { s -= 1; Trace(trace, "expandedpolice", -1); }
            if (r.On(OrderCrowdControl)) { s -= 1; Trace(trace, "crowdcontrol", -1); }
            if (r.On(OrderGendarmerie)) { s -= 1; Trace(trace, "gendarmerie", -1); }
            if (r.On(OrderSecurityPrivileges)) { s -= 1; Trace(trace, "securityprivileges", -1); }
            if (r.On(OrderSecurityAct)) { s -= 2; Trace(trace, "securityact", -2); }
            if (r.On(LawStabilityDecree)) { s -= 1; Trace(trace, "stabilitydecree", -1); }

            
            int ban = 0;
            for (int i = 0; i < BanGroup.Length; i++) if (r.On(BanGroup[i])) ban++;
            if (ban > CapBanGroup) ban = CapBanGroup;
            if (ban > 0) { s -= ban; Trace(trace, "bans", -ban); }

            if (r.On(LawImpeachmentRemoved)) { s -= 2; Trace(trace, "impeachremoved", -2); }
            if (r.On(ReformJudgesPresident)) { s -= 2; Trace(trace, "judgespresident", -2); }
            if (r.On(DecHeronOfferBribe)) { s -= 1; Trace(trace, "offerbribe", -1); }
            if (r.On(InvOpposition)) { s -= 2; Trace(trace, "investigate_opposition", -2); }

            
            if (r.On(FlagSSP)) { s -= 2; Trace(trace, "ssp", -2); }

            
            if (!locked && SspScandalTriggered(r)) { s -= CapSspBucket; Trace(trace, "ssp_scandal", -CapSspBucket); }

            return Clamp(s);
        }

        
        internal static int ScoreDonation(Readings r, List<string> trace)
        {
            int s = BaseDonation;

            
            if (r.On(DecLobbyingDontBribe)) { s += 1; Trace(trace, "dontbribe", 1); }
            if (r.On(DecHeronSendNia) || r.On(DecHeronIgnore)) { s += 1; Trace(trace, "heron_no_bribe", 1); }
            if (r.On(FlagACP) && r.On(InvOligarchs)) { s += 1; Trace(trace, "acp+oligarchs", 1); }

            int? sev = r.Severity;
            if (r.On(SitAntiCorruptionTrials) && sev.HasValue && sev.Value == 0)
            { s += 1; Trace(trace, "trials+clean", 1); }

            
            if (r.On(DecLobbyingBribe)) { s -= 1; Trace(trace, "lobby1", -1); }
            if (r.On(DecLobbyingBribe2)) { s -= 2; Trace(trace, "lobby2", -2); }
            if (r.On(DecLobbyingBribe3)) { s -= 3; Trace(trace, "lobby3", -3); }

            
            if (r.On(DecHeronOfferBribe)) { s -= 1; Trace(trace, "offerbribe", -1); }

            if (r.On(LawElectoralFundingReform)) { s -= 1; Trace(trace, "electoralfunding", -1); }
            if (r.On(OrderPrivatePrisons)) { s -= 1; Trace(trace, "privateprisons", -1); }

            
            int olig = OligarchScandalCount(r);
            if (olig > CapOligarchBucket) olig = CapOligarchBucket;
            if (olig > 0) { s -= olig; Trace(trace, "oligarch_scandal", -olig); }

            
            int party = PartyScandalCount(r);
            if (party > CapPartyBucket) party = CapPartyBucket;
            if (party > 0) { s -= party; Trace(trace, "party_scandal", -party); }

            return Clamp(s);
        }

        
        internal static int ScoreCapacity(Readings r, List<string> trace)
        {
            int s = BaseCapacity;

            
            if (r.On(FlagACP) || r.On(LawAntiCorruptionPolice) || r.On(SitAntiCorruptionCampaign))
            { s += 1; Trace(trace, "acp_family", 1); }

            int ladder = Ladder(r);
            if (ladder > 0) { s += ladder; Trace(trace, "ladder", ladder); }

            if (r.On(OrderCommunityPolice)) { s += 1; Trace(trace, "communitypolice", 1); }
            if (r.On(OrderIncreasedInteriorFunding)) { s += 1; Trace(trace, "interior_funding+", 1); }
            if (r.On(LawIncreasedJusticeFunding)) { s += 1; Trace(trace, "justice_funding+", 1); }
            if (r.On(OrderFreedomAct)) { s += 1; Trace(trace, "freedomact", 1); }

            if (r.On(LawImpeachmentAssembly) || r.On(LawImpeachmentHarder))
            { s += 1; Trace(trace, "impeachment_reform", 1); }

            if (r.On(ReformJudgesAssembly)) { s += 1; Trace(trace, "judges_assembly", 1); }
            if (r.On(FlagACP) && r.On(InvOldGuard)) { s += 1; Trace(trace, "acp+oldguard", 1); }

            
            if (r.On(OrderDecreasedInteriorFunding)) { s -= 1; Trace(trace, "interior_funding-", -1); }
            if (r.On(LawDecreasedJusticeFunding)) { s -= 1; Trace(trace, "justice_funding-", -1); }
            if (r.On(LawImpeachmentRemoved)) { s -= 1; Trace(trace, "impeachremoved", -1); }
            if (r.On(ReformJudgesPresident)) { s -= 1; Trace(trace, "judgespresident", -1); }

            return Clamp(s);
        }

        
        
        

        internal sealed class Result
        {
            internal int RawAdmin, RawDonation, RawCapacity;
            internal int Admin, Donation, Capacity;            
            internal bool HasSSP, HasACP, IsEmergency;
            internal bool Locked;
            internal string TraceAdmin, TraceDonation, TraceCapacity;
        }

        
        internal static Result Compute(Readings r, bool hasSSP, bool hasACP, bool isEmergency)
        {
            if (r == null) throw new ArgumentNullException("r");
            var res = new Result
            {
                HasSSP = hasSSP,
                HasACP = hasACP,
                IsEmergency = isEmergency,
                Locked = IsLocked(hasSSP, hasACP, isEmergency),
            };

            var ta = new List<string>();
            var td = new List<string>();
            var tc = new List<string>();

            res.RawAdmin = ScoreAdmin(r, res.Locked, ta);
            res.RawDonation = ScoreDonation(r, td);
            res.RawCapacity = ScoreCapacity(r, tc);

            int a, d, c;
            ApplyLocks(res.RawAdmin, res.RawDonation, res.RawCapacity, hasSSP, hasACP, isEmergency, out a, out d, out c);
            res.Admin = a; res.Donation = d; res.Capacity = c;

            res.TraceAdmin = string.Join(",", ta.ToArray());
            res.TraceDonation = string.Join(",", td.ToArray());
            res.TraceCapacity = string.Join(",", tc.ToArray());
            return res;
        }

        
        internal static string RawText(Result res)
        {
            return "(" + res.RawAdmin + "," + res.RawDonation + "," + res.RawCapacity + ")";
        }

        
        internal static string EffText(Result res)
        {
            return "(" + res.Admin + "," + res.Donation + "," + res.Capacity + ")";
        }
    }
}
