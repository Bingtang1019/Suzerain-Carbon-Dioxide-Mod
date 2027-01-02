











using System;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail;

    private static void Check(string name, bool ok, string detail)
    {
        if (ok) { _pass++; Console.WriteLine("  [OK] " + name); }
        else { _fail++; Console.WriteLine("  [FAIL] " + name + "  << " + detail); }
    }

    
    private static CorruptionCore.Readings R(params string[] on)
    {
        var r = new CorruptionCore.Readings();
        if (on != null) for (int i = 0; i < on.Length; i++) r.Set(on[i], true);
        return r;
    }

    private static int Admin(CorruptionCore.Readings r, bool locked)
    {
        return CorruptionCore.ScoreAdmin(r, locked, null);
    }
    private static int Don(CorruptionCore.Readings r) { return CorruptionCore.ScoreDonation(r, null); }
    private static int Cap(CorruptionCore.Readings r) { return CorruptionCore.ScoreCapacity(r, null); }

    
    private const string TACKLED = CorruptionCore.SitCorruptionTackled;
    private const string TRIALS = CorruptionCore.SitAntiCorruptionTrials;
    private const string CAMPAIGN = CorruptionCore.SitAntiCorruptionCampaign;
    private const string FREEDOM = CorruptionCore.OrderFreedomAct;
    private const string EMERGENCY = CorruptionCore.FlagEmergency;
    private const string ACP = CorruptionCore.FlagACP;
    private const string SSP = CorruptionCore.FlagSSP;
    private const string DETENTION = CorruptionCore.OrderDetentionNoTrial;
    private const string AUTHORITY = CorruptionCore.OrderAuthority;
    private const string SUSPENDED = CorruptionCore.OrderSuspendedProtests;
    private const string EXPANDED = CorruptionCore.OrderExpandedPolice;
    private const string CROWD = CorruptionCore.OrderCrowdControl;
    private const string GENDARMERIE = CorruptionCore.OrderGendarmerie;
    private const string SECPRIV = CorruptionCore.OrderSecurityPrivileges;
    private const string SECACT = CorruptionCore.OrderSecurityAct;
    private const string STABILITY = CorruptionCore.LawStabilityDecree;
    private const string BANRY = CorruptionCore.LawBanRedYouth;
    private const string BANYS = CorruptionCore.LawBanYoungSords;
    private const string BANWPB = CorruptionCore.LawBanWPB;
    private const string BANBFP = CorruptionCore.LawBanBFP;
    private const string IMPEACH_REMOVED = CorruptionCore.LawImpeachmentRemoved;
    private const string JUDGES_PRES = CorruptionCore.ReformJudgesPresident;
    private const string OFFERBRIBE = CorruptionCore.DecHeronOfferBribe;
    private const string INVOpp = CorruptionCore.InvOpposition;

    private const string DONTBRIBE = CorruptionCore.DecLobbyingDontBribe;
    private const string BRIBE1 = CorruptionCore.DecLobbyingBribe;
    private const string BRIBE2 = CorruptionCore.DecLobbyingBribe2;
    private const string BRIBE3 = CorruptionCore.DecLobbyingBribe3;
    private const string SENDNIA = CorruptionCore.DecHeronSendNia;
    private const string IGNORE = CorruptionCore.DecHeronIgnore;
    private const string INV_OLIG = CorruptionCore.InvOligarchs;
    private const string INV_OLD = CorruptionCore.InvOldGuard;
    private const string ELECFUND = CorruptionCore.LawElectoralFundingReform;
    private const string PRISON = CorruptionCore.OrderPrivatePrisons;

    private const string LAW_ACP = CorruptionCore.LawAntiCorruptionPolice;
    private const string CP = CorruptionCore.OrderCommunityPolice;
    private const string INTERIOR_P = CorruptionCore.OrderIncreasedInteriorFunding;
    private const string INTERIOR_M = CorruptionCore.OrderDecreasedInteriorFunding;
    private const string JUSTICE_P = CorruptionCore.LawIncreasedJusticeFunding;
    private const string JUSTICE_M = CorruptionCore.LawDecreasedJusticeFunding;
    private const string IMPEACH_ASM = CorruptionCore.LawImpeachmentAssembly;
    private const string IMPEACH_HARDER = CorruptionCore.LawImpeachmentHarder;
    private const string JUDGES_ASM = CorruptionCore.ReformJudgesAssembly;

    private static readonly string[] Ssp9 = CorruptionCore.SspScandal;
    private static readonly string[] Olig4 = CorruptionCore.OligarchScandal;
    private static readonly string[] Priv3 = CorruptionCore.PrivatizationScandal;
    private static readonly string[] PartySingles = CorruptionCore.PartyScandalSingles;

    private static int Main()
    {
        Console.WriteLine("== CorruptionCore 纯核判据 ==");

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- A 真值表 --");
        int a, d, c;
        
        CorruptionCore.ApplyLocks(6, 6, 6, false, false, false, out a, out d, out c);
        Check("A1 (F,F,F) raw(6,6,6) ⇒ (6,6,5)（Capacity 封顶 5）", a == 6 && d == 6 && c == 5, a + "," + d + "," + c);
        CorruptionCore.ApplyLocks(1, 1, 1, false, false, false, out a, out d, out c);
        Check("A2 (F,F,F) raw(1,1,1) ⇒ (1,1,1)", a == 1 && d == 1 && c == 1, a + "," + d + "," + c);
        
        CorruptionCore.ApplyLocks(6, 6, 6, true, false, false, out a, out d, out c);
        Check("A3 (T,F,F) raw(6,6,6) ⇒ 锁 (3,4,4)", a == 3 && d == 4 && c == 4, a + "," + d + "," + c);
        CorruptionCore.ApplyLocks(1, 1, 1, true, false, false, out a, out d, out c);
        Check("A4 (T,F,F) raw(1,1,1) ⇒ 锁 (3,4,4)（锁=设定，不是维持）", a == 3 && d == 4 && c == 4, a + "," + d + "," + c);
        
        CorruptionCore.ApplyLocks(6, 6, 6, false, false, true, out a, out d, out c);
        Check("A5 (F,F,T) raw(6,6,6) ⇒ 锁 (3,4,4)", a == 3 && d == 4 && c == 4, a + "," + d + "," + c);
        CorruptionCore.ApplyLocks(1, 1, 1, false, false, true, out a, out d, out c);
        Check("A6 (F,F,T) raw(1,1,1) ⇒ 锁 (3,4,4)", a == 3 && d == 4 && c == 4, a + "," + d + "," + c);
        
        CorruptionCore.ApplyLocks(6, 6, 6, false, true, false, out a, out d, out c);
        Check("A7 (F,T,F) raw(6,6,6) ⇒ (6,6,6) 自由", a == 6 && d == 6 && c == 6, a + "," + d + "," + c);
        
        CorruptionCore.ApplyLocks(6, 6, 6, false, true, true, out a, out d, out c);
        Check("A8 (F,T,T) raw(6,6,6) ⇒ (5,5,5)（最高档锁死）", a == 5 && d == 5 && c == 5, a + "," + d + "," + c);
        CorruptionCore.ApplyLocks(4, 2, 3, false, true, true, out a, out d, out c);
        Check("A9 (F,T,T) raw(4,2,3) ⇒ (4,2,3)（不到 5 就不动）", a == 4 && d == 2 && c == 3, a + "," + d + "," + c);
        
        CorruptionCore.ApplyLocks(6, 6, 6, true, true, false, out a, out d, out c);
        Check("A10 (T,T,F) raw(6,6,6) ⇒ (5,5,5)（ACP 优先，SSP 锁不生效）", a == 5 && d == 5 && c == 5, a + "," + d + "," + c);
        CorruptionCore.ApplyLocks(6, 6, 6, true, true, true, out a, out d, out c);
        Check("A11 (T,T,T) raw(6,6,6) ⇒ (5,5,5)", a == 5 && d == 5 && c == 5, a + "," + d + "," + c);
        CorruptionCore.ApplyLocks(2, 2, 2, true, true, false, out a, out d, out c);
        Check("A12 (T,T,F) raw(2,2,2) ⇒ (2,2,2)（ACP 优先 ⇒ 不锁）", a == 2 && d == 2 && c == 2, a + "," + d + "," + c);

        
        CorruptionCore.ApplyLocks(0, 99, 9, false, true, false, out a, out d, out c);
        Check("A13 ApplyLocks 入参越界先 Clamp：raw(0,99,9) ⇒ (1,6,6)", a == 1 && d == 6 && c == 6, a + "," + d + "," + c);

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- B 阶梯 trials/tackled --");
        Check("B1 阶梯 0（都没）", CorruptionCore.Ladder(R()) == 0, CorruptionCore.Ladder(R()).ToString());
        Check("B2 阶梯 1（tackled）", CorruptionCore.Ladder(R(TACKLED)) == 1, CorruptionCore.Ladder(R(TACKLED)).ToString());
        Check("B3 阶梯 2（trials）", CorruptionCore.Ladder(R(TRIALS)) == 2, CorruptionCore.Ladder(R(TRIALS)).ToString());
        Check("B4 阶梯 2（tackled+trials）", CorruptionCore.Ladder(R(TACKLED, TRIALS)) == 2, CorruptionCore.Ladder(R(TACKLED, TRIALS)).ToString());
        Check("B5 Admin: 基准 3 → 阶梯 0/1/2 = 3/4/5",
            Admin(R(), false) == 3 && Admin(R(TACKLED), false) == 4 && Admin(R(TRIALS), false) == 5,
            Admin(R(), false) + "/" + Admin(R(TACKLED), false) + "/" + Admin(R(TRIALS), false));
        Check("B6 Capacity: 基准 1 → 阶梯 0/1/2 = 1/2/3",
            Cap(R()) == 1 && Cap(R(TACKLED)) == 2 && Cap(R(TRIALS)) == 3,
            Cap(R()) + "/" + Cap(R(TACKLED)) + "/" + Cap(R(TRIALS)));

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- C Admin --");
        Check("C1 Admin 基准 = 3", Admin(R(), false) == 3, Admin(R(), false).ToString());
        Check("C2 FreedomAct +1 ⇒ 4", Admin(R(FREEDOM), false) == 4, Admin(R(FREEDOM), false).ToString());
        Check("C3 EmergencyDecree −1 ⇒ 2", Admin(R(EMERGENCY), false) == 2, Admin(R(EMERGENCY), false).ToString());
        Check("C4 DetentionWithoutTrial −1 ⇒ 2", Admin(R(DETENTION), false) == 2, Admin(R(DETENTION), false).ToString());
        Check("C5 Authority −1 ⇒ 2", Admin(R(AUTHORITY), false) == 2, Admin(R(AUTHORITY), false).ToString());
        Check("C6 SuspendedProtests −1 ⇒ 2", Admin(R(SUSPENDED), false) == 2, Admin(R(SUSPENDED), false).ToString());
        Check("C7 ExpandedPolice −1 ⇒ 2", Admin(R(EXPANDED), false) == 2, Admin(R(EXPANDED), false).ToString());
        Check("C8 CrowdControlMeasures −1 ⇒ 2", Admin(R(CROWD), false) == 2, Admin(R(CROWD), false).ToString());
        Check("C9 Gendarmerie −1 ⇒ 2", Admin(R(GENDARMERIE), false) == 2, Admin(R(GENDARMERIE), false).ToString());
        Check("C10 SecurityPrivileges −1 ⇒ 2", Admin(R(SECPRIV), false) == 2, Admin(R(SECPRIV), false).ToString());
        Check("C11 SecurityAct −2 ⇒ 1", Admin(R(SECACT), false) == 1, Admin(R(SECACT), false).ToString());
        Check("C12 StabilityDecree −1 ⇒ 2", Admin(R(STABILITY), false) == 2, Admin(R(STABILITY), false).ToString());
        Check("C13 Impeachment_Removed −2 ⇒ 1", Admin(R(IMPEACH_REMOVED), false) == 1, Admin(R(IMPEACH_REMOVED), false).ToString());
        Check("C14 Judges_Impeachment_President −2 ⇒ 1", Admin(R(JUDGES_PRES), false) == 1, Admin(R(JUDGES_PRES), false).ToString());
        Check("C15 HeronMeeting_OfferBribe −1 ⇒ 2", Admin(R(OFFERBRIBE), false) == 2, Admin(R(OFFERBRIBE), false).ToString());
        Check("C16 Investigate_Opposition −2 ⇒ 1", Admin(R(INVOpp), false) == 1, Admin(R(INVOpp), false).ToString());
        Check("C17 SecretStatePolice −2 ⇒ 1（只作用 Raw）", Admin(R(SSP), false) == 1, Admin(R(SSP), false).ToString());
        
        Check("C18 禁党组 1 条 −1 ⇒ 2", Admin(R(BANRY), false) == 2, Admin(R(BANRY), false).ToString());
        Check("C19 禁党组 2 条 −2 ⇒ 1", Admin(R(BANRY, BANYS), false) == 1, Admin(R(BANRY, BANYS), false).ToString());
        Check("C20 禁党组 3 条仍 −2（封顶）⇒ 1", Admin(R(BANRY, BANYS, BANWPB), false) == 1, Admin(R(BANRY, BANYS, BANWPB), false).ToString());
        Check("C21 禁党组 4 条仍 −2（封顶）⇒ 1", Admin(R(BANRY, BANYS, BANWPB, BANBFP), false) == 1, Admin(R(BANRY, BANYS, BANWPB, BANBFP), false).ToString());
        
        Check("C22 Admin 上限 6（阶梯2+Freedom）", Admin(R(TRIALS, FREEDOM), false) == 6, Admin(R(TRIALS, FREEDOM), false).ToString());
        Check("C23 Admin 下限 1（一堆负向）",
            Admin(R(EMERGENCY, DETENTION, AUTHORITY, SUSPENDED, EXPANDED, CROWD, GENDARMERIE, SECPRIV, SECACT, STABILITY, IMPEACH_REMOVED, JUDGES_PRES, OFFERBRIBE, INVOpp, SSP), false) == 1,
            Admin(R(EMERGENCY, DETENTION, AUTHORITY, SUSPENDED, EXPANDED, CROWD, GENDARMERIE, SECPRIV, SECACT, STABILITY, IMPEACH_REMOVED, JUDGES_PRES, OFFERBRIBE, INVOpp, SSP), false).ToString());
        
        Check("C24 SSP 丑闻桶 1 条（非锁）⇒ 3−2=1", Admin(R(Ssp9[0]), false) == 1, Admin(R(Ssp9[0]), false).ToString());
        Check("C25 SSP 丑闻桶 9 条全开（非锁）仍 −2（整桶封顶）⇒ 1", Admin(R(Ssp9), false) == 1, Admin(R(Ssp9), false).ToString());
        Check("C26 SSP 丑闻桶 8 条（非锁）仍 −2 ⇒ 1", Admin(R(Ssp9[0], Ssp9[1], Ssp9[2], Ssp9[3], Ssp9[4], Ssp9[5], Ssp9[6], Ssp9[7]), false) == 1,
            Admin(R(Ssp9[0], Ssp9[1], Ssp9[2], Ssp9[3], Ssp9[4], Ssp9[5], Ssp9[6], Ssp9[7]), false).ToString());
        Check("C27 SSP 丑闻桶（锁定态）⇒ 不扣，仍 3", Admin(R(Ssp9), true) == 3, Admin(R(Ssp9), true).ToString());
        Check("C28 锁定态下其他负向仍算 Raw（Authority ⇒ 2）", Admin(R(AUTHORITY), true) == 2, Admin(R(AUTHORITY), true).ToString());

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- D Donation --");
        Check("D1 Donation 基准 = 2", Don(R()) == 2, Don(R()).ToString());
        Check("D2 DontBribe +1 ⇒ 3", Don(R(DONTBRIBE)) == 3, Don(R(DONTBRIBE)).ToString());
        Check("D3 SendNia +1 ⇒ 3", Don(R(SENDNIA)) == 3, Don(R(SENDNIA)).ToString());
        Check("D4 Ignore +1 ⇒ 3", Don(R(IGNORE)) == 3, Don(R(IGNORE)).ToString());
        Check("D5 SendNia+Ignore 只 +1 ⇒ 3", Don(R(SENDNIA, IGNORE)) == 3, Don(R(SENDNIA, IGNORE)).ToString());
        Check("D6 ACP && Investigate_Oligarchs +1 ⇒ 3", Don(R(ACP, INV_OLIG)) == 3, Don(R(ACP, INV_OLIG)).ToString());
        Check("D7 ACP 单独不加分 ⇒ 2", Don(R(ACP)) == 2, Don(R(ACP)).ToString());
        Check("D8 Investigate_Oligarchs 单独不加分 ⇒ 2", Don(R(INV_OLIG)) == 2, Don(R(INV_OLIG)).ToString());
        Check("D9 游说 Bribe −1 ⇒ 1", Don(R(BRIBE1)) == 1, Don(R(BRIBE1)).ToString());
        Check("D10 游说 Bribe2 −2 / Bribe3 −3 的相对权重",
            Don(R(DONTBRIBE, SENDNIA, BRIBE1)) == 3 &&      
            Don(R(DONTBRIBE, SENDNIA, BRIBE2)) == 2 &&      
            Don(R(DONTBRIBE, SENDNIA, BRIBE3)) == 1,        
            Don(R(DONTBRIBE, SENDNIA, BRIBE1)) + "/" + Don(R(DONTBRIBE, SENDNIA, BRIBE2)) + "/" + Don(R(DONTBRIBE, SENDNIA, BRIBE3)));
        Check("D11 OfferBribe −1 ⇒ 2−1=1（见 D12：与丑闻去重）", Don(R(DONTBRIBE, OFFERBRIBE)) == 2, Don(R(DONTBRIBE, OFFERBRIBE)).ToString());
        Check("D12 去重：OfferBribe + HeronGaraci_Bribe 只扣一次",
            Don(R(DONTBRIBE, OFFERBRIBE, CorruptionCore.ScandalHeronGaraciBribe)) == Don(R(DONTBRIBE, OFFERBRIBE)),
            Don(R(DONTBRIBE, OFFERBRIBE, CorruptionCore.ScandalHeronGaraciBribe)) + " vs " + Don(R(DONTBRIBE, OFFERBRIBE)));
        Check("D13 无 OfferBribe 时 HeronGaraci_Bribe 照扣 −1",
            Don(R(DONTBRIBE, CorruptionCore.ScandalHeronGaraciBribe)) == 2,
            Don(R(DONTBRIBE, CorruptionCore.ScandalHeronGaraciBribe)).ToString());
        Check("D14 ElectoralFundingReform −1 ⇒ 1", Don(R(ELECFUND)) == 1, Don(R(ELECFUND)).ToString());
        Check("D15 PrivatePrisons −1 ⇒ 1", Don(R(PRISON)) == 1, Don(R(PRISON)).ToString());
        
        var full = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS);
        full.SetSeverity(0);
        Check("D16 满格 6（DontBribe+SendNia+ACP&Oligarchs+trials&sev0）", Don(full) == 6, Don(full).ToString());
        {
            var r1 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, Olig4[0]); r1.SetSeverity(0);
            var r2 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, Olig4[0], Olig4[1]); r2.SetSeverity(0);
            var r3 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, Olig4[0], Olig4[1], Olig4[2]); r3.SetSeverity(0);
            var r4 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, Olig4[0], Olig4[1], Olig4[2], Olig4[3]); r4.SetSeverity(0);
            Check("D17 寡头桶 1/2/3/4 条 ⇒ 5/4/3/3（整桶封顶 −3）",
                Don(r1) == 5 && Don(r2) == 4 && Don(r3) == 3 && Don(r4) == 3,
                Don(r1) + "/" + Don(r2) + "/" + Don(r3) + "/" + Don(r4));
        }
        
        {
            var p1 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, PartySingles[0]); p1.SetSeverity(0);
            var p2 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, PartySingles[0], PartySingles[1]); p2.SetSeverity(0);
            var p3 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, PartySingles[0], PartySingles[1], PartySingles[2]); p3.SetSeverity(0);
            var p4 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, PartySingles[0], PartySingles[1], PartySingles[2], PartySingles[3]); p4.SetSeverity(0);
            Check("D18 献金桶 1..4 条 ⇒ 5/4/3/3（整桶封顶 −3）",
                Don(p1) == 5 && Don(p2) == 4 && Don(p3) == 3 && Don(p4) == 3,
                Don(p1) + "/" + Don(p2) + "/" + Don(p3) + "/" + Don(p4));
            var pv1 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, Priv3[0]); pv1.SetSeverity(0);
            var pv3 = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS, Priv3[0], Priv3[1], Priv3[2]); pv3.SetSeverity(0);
            Check("D19 私有化 3 条整组最多 −1（逐条 −1 ⇒ 5）",
                Don(pv1) == 5 && Don(pv3) == 5, Don(pv1) + "/" + Don(pv3));
            var mixed = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS,
                PartySingles[0], PartySingles[1], PartySingles[2], PartySingles[3],
                Priv3[0], Priv3[1], Priv3[2]); mixed.SetSeverity(0);
            Check("D20 献金桶混合（4 单体 + 3 私有化 = 5 计分）⇒ 封顶 −3：6−3=3", Don(mixed) == 3, Don(mixed).ToString());
            var allp = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS);
            for (int i = 0; i < PartySingles.Length; i++) allp.Set(PartySingles[i], true);
            for (int i = 0; i < Priv3.Length; i++) allp.Set(Priv3[i], true);
            allp.SetSeverity(0);
            Check("D21 献金桶 13 条全开仍封顶 −3 ⇒ 3", Don(allp) == 3, Don(allp).ToString());
        }
        Check("D22 Donation 下限 1（一堆负向）",
            Don(R(BRIBE3, OFFERBRIBE, ELECFUND, PRISON, Olig4[0], Olig4[1], Olig4[2], PartySingles[0], PartySingles[1], PartySingles[2])) == 1,
            Don(R(BRIBE3, OFFERBRIBE, ELECFUND, PRISON, Olig4[0], Olig4[1], Olig4[2], PartySingles[0], PartySingles[1], PartySingles[2])).ToString());
        Check("D23 Donation 上限 6", Don(full) == 6, Don(full).ToString());

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- E Capacity --");
        Check("E1 Capacity 基准 = 1", Cap(R()) == 1, Cap(R()).ToString());
        Check("E2 ACP(Order) +1 ⇒ 2", Cap(R(ACP)) == 2, Cap(R(ACP)).ToString());
        Check("E3 Law_AntiCorruptionPolice +1 ⇒ 2", Cap(R(LAW_ACP)) == 2, Cap(R(LAW_ACP)).ToString());
        Check("E4 Situation_AntiCorruptionCampaign +1 ⇒ 2", Cap(R(CAMPAIGN)) == 2, Cap(R(CAMPAIGN)).ToString());
        Check("E5 ACP 家族三合一**只计 1 次** ⇒ 2", Cap(R(ACP, LAW_ACP, CAMPAIGN)) == 2, Cap(R(ACP, LAW_ACP, CAMPAIGN)).ToString());
        Check("E6 CommunityPolice +1 ⇒ 2", Cap(R(CP)) == 2, Cap(R(CP)).ToString());
        Check("E7 IncreasedInteriorFunding +1 ⇒ 2", Cap(R(INTERIOR_P)) == 2, Cap(R(INTERIOR_P)).ToString());
        Check("E8 IncreasedJusticeFunding +1 ⇒ 2", Cap(R(JUSTICE_P)) == 2, Cap(R(JUSTICE_P)).ToString());
        Check("E9 FreedomAct +1 ⇒ 2", Cap(R(FREEDOM)) == 2, Cap(R(FREEDOM)).ToString());
        Check("E10 Impeachment_Assembly +1 ⇒ 2", Cap(R(IMPEACH_ASM)) == 2, Cap(R(IMPEACH_ASM)).ToString());
        Check("E11 Impeachment_Harder +1 ⇒ 2", Cap(R(IMPEACH_HARDER)) == 2, Cap(R(IMPEACH_HARDER)).ToString());
        Check("E12 Assembly+Harder 只 +1 ⇒ 2", Cap(R(IMPEACH_ASM, IMPEACH_HARDER)) == 2, Cap(R(IMPEACH_ASM, IMPEACH_HARDER)).ToString());
        Check("E13 Judges_Impeachment_Assembly +1 ⇒ 2", Cap(R(JUDGES_ASM)) == 2, Cap(R(JUDGES_ASM)).ToString());
        Check("E14 ACP && Investigate_OldGuard +1 ⇒ 3（ACP 那 1 分已计）", Cap(R(ACP, INV_OLD)) == 3, Cap(R(ACP, INV_OLD)).ToString());
        Check("E15 Investigate_OldGuard 单独 ⇒ 1", Cap(R(INV_OLD)) == 1, Cap(R(INV_OLD)).ToString());
        {
            var b = R(ACP, CP, TRIALS);   
            Check("E16 基准 5 格：DecreasedInteriorFunding −1 ⇒ 4", Cap(With(b, INTERIOR_M)) == 4, Cap(With(b, INTERIOR_M)).ToString());
            Check("E17 DecreasedJusticeFunding −1 ⇒ 4", Cap(With(b, JUSTICE_M)) == 4, Cap(With(b, JUSTICE_M)).ToString());
            Check("E18 Impeachment_Removed −1 ⇒ 4", Cap(With(b, IMPEACH_REMOVED)) == 4, Cap(With(b, IMPEACH_REMOVED)).ToString());
            Check("E19 Judges_Impeachment_President −1 ⇒ 4", Cap(With(b, JUDGES_PRES)) == 4, Cap(With(b, JUDGES_PRES)).ToString());
        }
        Check("E20 Capacity 上限 6", Cap(R(ACP, TRIALS, CP, INTERIOR_P, JUSTICE_P, FREEDOM, IMPEACH_ASM, JUDGES_ASM, INV_OLD)) == 6,
            Cap(R(ACP, TRIALS, CP, INTERIOR_P, JUSTICE_P, FREEDOM, IMPEACH_ASM, JUDGES_ASM, INV_OLD)).ToString());
        Check("E21 Capacity 下限 1", Cap(R(INTERIOR_M, JUSTICE_M, IMPEACH_REMOVED, JUDGES_PRES)) == 1,
            Cap(R(INTERIOR_M, JUSTICE_M, IMPEACH_REMOVED, JUDGES_PRES)).ToString());

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- F severity 边界 --");
        {
            var s0 = R(TRIALS); s0.SetSeverity(0);
            var s1 = R(TRIALS); s1.SetSeverity(1);
            var sNull = R(TRIALS); sNull.SetSeverity(null);
            var s3 = R(TRIALS); s3.SetSeverity(3);
            Check("F1 trials && severity==0 ⇒ Donation 2+1=3", Don(s0) == 3, Don(s0).ToString());
            Check("F2 trials && severity==1 ⇒ 无加分（2）", Don(s1) == 2, Don(s1).ToString());
            Check("F3 trials && severity==3 ⇒ 无加分（2）", Don(s3) == 2, Don(s3).ToString());
            Check("F4 trials && severity 读不到 ⇒ 无加分（2）", Don(sNull) == 2, Don(sNull).ToString());
            var noTrials = R(); noTrials.SetSeverity(0);
            Check("F5 severity==0 但没 trials ⇒ 无加分（2）", Don(noTrials) == 2, Don(noTrials).ToString());
        }

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- G 可达性（三条算例）--");
        {
            
            var ra = R(TRIALS, FREEDOM);
            var resA = CorruptionCore.Compute(ra, false, false, false);
            
            Check("G1 Admin 可达 6：raw=" + resA.RawAdmin + " eff=" + resA.Admin + "（capacity 1+2+1=4）",
                resA.RawAdmin == 6 && resA.Admin == 6 && resA.Donation == 2 && resA.Capacity == 4,
                resA.RawAdmin + "/" + resA.Admin + " d=" + resA.Donation + " c=" + resA.Capacity);

            
            var rd = R(DONTBRIBE, SENDNIA, ACP, INV_OLIG, TRIALS);
            rd.SetSeverity(0);
            var resD = CorruptionCore.Compute(rd, false, true, false);
            Check("G2 Donation 可达 6：raw=" + resD.RawDonation + " eff=" + resD.Donation,
                resD.RawDonation == 6 && resD.Donation == 6,
                resD.RawDonation + "/" + resD.Donation);

            
            var rc = R(ACP, TRIALS, CP, INTERIOR_P);
            var resC = CorruptionCore.Compute(rc, false, true, false);
            Check("G3 Capacity 可达 6：raw=" + resC.RawCapacity + " eff=" + resC.Capacity,
                resC.RawCapacity == 6 && resC.Capacity == 6,
                resC.RawCapacity + "/" + resC.Capacity);

            
            var resCap = CorruptionCore.Compute(rc, false, false, false);
            Check("G4 无 ACP ⇒ Capacity 封顶 5（eff=" + resCap.Capacity + "）",
                resCap.RawCapacity == 6 && resCap.Capacity == 5,
                resCap.RawCapacity + "/" + resCap.Capacity);

            
            var resLock = CorruptionCore.Compute(rc, true, false, false);
            Check("G5 SSP ⇒ 锁 (3,4,4)：eff=(" + resLock.Admin + "," + resLock.Donation + "," + resLock.Capacity + ")",
                resLock.Admin == 3 && resLock.Donation == 4 && resLock.Capacity == 4,
                resLock.Admin + "," + resLock.Donation + "," + resLock.Capacity);

            
            
            var resEm = CorruptionCore.Compute(R(ACP, TRIALS, CP, INTERIOR_P, FREEDOM), false, true, true);
            Check("G6 紧急+ACP ⇒ min(Raw,5)：(5,2,5)（raw 6,2,6）",
                resEm.Admin == 5 && resEm.Donation == 2 && resEm.Capacity == 5
                && resEm.RawAdmin == 6 && resEm.RawDonation == 2 && resEm.RawCapacity == 6,
                resEm.Admin + "," + resEm.Donation + "," + resEm.Capacity
                + " raw=" + resEm.RawAdmin + "," + resEm.RawDonation + "," + resEm.RawCapacity);

            
            var emp = CorruptionCore.Compute(new CorruptionCore.Readings(), false, false, false);
            Check("G7 空读数 ⇒ raw=(3,2,1) eff=(3,2,1)",
                emp.RawAdmin == 3 && emp.RawDonation == 2 && emp.RawCapacity == 1
                && emp.Admin == 3 && emp.Donation == 2 && emp.Capacity == 1,
                emp.RawAdmin + "," + emp.RawDonation + "," + emp.RawCapacity + " → " + emp.Admin + "," + emp.Donation + "," + emp.Capacity);

            
            Check("G8 breakdown 非空（admin trace 含 ladder）", resA.TraceAdmin != null && resA.TraceAdmin.Contains("ladder"),
                resA.TraceAdmin ?? "(null)");
            
            Check("G9 Compute.Locked 标记：SSP=true / ACP=true", resLock.Locked && !resD.Locked, resLock.Locked + "/" + resD.Locked);
        }

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- H 读数三态 --");
        {
            var r = new CorruptionCore.Readings();
            r.Set(CorruptionCore.OrderFreedomAct, true);
            r.Set(CorruptionCore.OrderAuthority, false);
            r.Set(CorruptionCore.OrderSecurityAct, null);
            r.SetSeverity(null);
            Check("H1 On(): true⇒true / false⇒false / null⇒false",
                r.On(CorruptionCore.OrderFreedomAct) && !r.On(CorruptionCore.OrderAuthority) && !r.On(CorruptionCore.OrderSecurityAct),
                "on()");
            Check("H2 Raw(): null 与 false 分得开",
                r.Raw(CorruptionCore.OrderSecurityAct) == null && r.Raw(CorruptionCore.OrderAuthority) == false,
                "raw()");
            Check("H3 UnknownCount = 2（含 severity）", r.UnknownCount == 2, r.UnknownCount.ToString());
            Check("H4 UnknownNames 含 OrderSecurityAct 与 Severity",
                Array.IndexOf(r.UnknownNames(), CorruptionCore.OrderSecurityAct) >= 0
                && Array.IndexOf(r.UnknownNames(), CorruptionCore.VarSeverity) >= 0,
                string.Join(",", r.UnknownNames()));
            
            var r2 = new CorruptionCore.Readings();
            r2.Set(CorruptionCore.OrderFreedomAct, null);
            Check("H5 读不到的自由法 ⇒ Admin 仍 3（不误加分）", Admin(r2, false) == 3, Admin(r2, false).ToString());
        }

        
        
        
        Console.WriteLine();
        Console.WriteLine("-- I 名字面与严重度 --");
        Check("I1 Admin 档名 1..6 逐字",
            CorruptionCore.TierName(0, 1) == "无孔不入" && CorruptionCore.TierName(0, 2) == "决疣溃痈"
            && CorruptionCore.TierName(0, 3) == "明推暗就" && CorruptionCore.TierName(0, 4) == "燕过留痕"
            && CorruptionCore.TierName(0, 5) == "癣疥之疾" && CorruptionCore.TierName(0, 6) == "弊绝风清", "admin");
        Check("I2 Donation 档名 1..6 逐字",
            CorruptionCore.TierName(1, 1) == "贪墨成风" && CorruptionCore.TierName(1, 2) == "政以贿成"
            && CorruptionCore.TierName(1, 3) == "因缘为市" && CorruptionCore.TierName(1, 4) == "假公济私"
            && CorruptionCore.TierName(1, 5) == "投桃报李" && CorruptionCore.TierName(1, 6) == "门无私谒", "donation");
        Check("I3 Capacity 档名 1..6 逐字",
            CorruptionCore.TierName(2, 1) == "千疮百孔" && CorruptionCore.TierName(2, 2) == "弊车羸马"
            && CorruptionCore.TierName(2, 3) == "浮光掠影" && CorruptionCore.TierName(2, 4) == "差强人意"
            && CorruptionCore.TierName(2, 5) == "粲然可观" && CorruptionCore.TierName(2, 6) == "洞隐烛微", "capacity");
        Check("I4 严重度：1-2 High · 3-4 Medium · 5-6 Low",
            CorruptionCore.SeverityOf(1) == "High" && CorruptionCore.SeverityOf(2) == "High"
            && CorruptionCore.SeverityOf(3) == "Medium" && CorruptionCore.SeverityOf(4) == "Medium"
            && CorruptionCore.SeverityOf(5) == "Low" && CorruptionCore.SeverityOf(6) == "Low", "severity");
        Check("I5 Clamp 1..6", CorruptionCore.Clamp(-3) == 1 && CorruptionCore.Clamp(0) == 1 && CorruptionCore.Clamp(4) == 4
            && CorruptionCore.Clamp(6) == 6 && CorruptionCore.Clamp(99) == 6, "clamp");
        {
            string[] names = CorruptionCore.AllBoolNames();
            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            int dup = 0, badPrefix = 0;
            for (int i = 0; i < names.Length; i++)
            {
                if (!seen.Add(names[i])) dup++;
                if (!names[i].StartsWith("BaseGame.", StringComparison.Ordinal)) badPrefix++;
            }
            Check("I6 AllBoolNames 共 69 个（实测口径）", names.Length == 69, names.Length.ToString());
            Check("I7 AllBoolNames 无重复 / 全部 BaseGame. 前缀", dup == 0 && badPrefix == 0, "dup=" + dup + " bad=" + badPrefix);
            Check("I8 判定旗与唯一数值锚确在清单里",
                Array.IndexOf(names, CorruptionCore.FlagSSP) >= 0 && Array.IndexOf(names, CorruptionCore.FlagACP) >= 0
                && Array.IndexOf(names, CorruptionCore.FlagEmergency) >= 0, "flags");
            Check("I9 VarSeverity 不在 bool 清单（它不是 bool）",
                Array.IndexOf(names, CorruptionCore.VarSeverity) < 0, "severity-not-bool");
            Check("I10 三桶条数：SSP 9 / 寡头 4 / 私有化 3 / 献金单体 10",
                Ssp9.Length == 9 && Olig4.Length == 4 && Priv3.Length == 3 && PartySingles.Length == 10,
                Ssp9.Length + "/" + Olig4.Length + "/" + Priv3.Length + "/" + PartySingles.Length);
            Check("I11 三桶无重叠且全在 bool 清单里", BucketsDisjointAndKnown(names), "buckets");
        }

        Console.WriteLine();
        Console.WriteLine("checks=" + (_pass + _fail) + " passed=" + _pass + " failed=" + _fail);
        Console.WriteLine("=== 结果：PASS=" + _pass + " FAIL=" + _fail + " ===");
        Console.WriteLine(_fail == 0 ? "RESULT: GREEN" : "RESULT: RED");
        return _fail == 0 ? 0 : 1;
    }

    
    
    private static CorruptionCore.Readings With(CorruptionCore.Readings src, string add)
    {
        var r = new CorruptionCore.Readings();
        r.Set(ACP, true); r.Set(CP, true); r.Set(TRIALS, true);
        r.Set(add, true);
        return r;
    }

    private static bool BucketsDisjointAndKnown(string[] names)
    {
        var seen = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        var all = new System.Collections.Generic.List<string>();
        all.AddRange(Ssp9); all.AddRange(Olig4); all.AddRange(Priv3); all.AddRange(PartySingles);
        for (int i = 0; i < all.Count; i++)
        {
            if (!seen.Add(all[i])) return false;                          
            if (Array.IndexOf(names, all[i]) < 0) return false;           
        }
        return all.Count == 26;
    }
}
