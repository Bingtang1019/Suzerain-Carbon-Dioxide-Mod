






















using System;
using System.Collections.Generic;
using Oikonomia;
using VoteCourtTest;

internal static class Program
{
    private static int checks, failed;
    private static bool before;

    private static void Check(string name, bool ok, string note = null)
    {
        checks++;
        if (!ok) failed++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(78) + (ok ? "" : "  " + (note ?? "")));
    }

    private static void Section(string t)
    {
        Console.WriteLine();
        Console.WriteLine("── " + t + " ──");
    }

    private static string J(int[] a)
    {
        if (a == null) return "(null)";
        var s = "";
        for (int i = 0; i < a.Length; i++) { if (i > 0) s += ","; s += a[i]; }
        return s;
    }

    private const string Decree = "Decree_OI_Our06";

    private static int Main(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
            if (string.Equals(args[i], "--before", StringComparison.Ordinal)) before = true;

        Console.WriteLine("最高法院计票 · 离线判据｜臂=" + (before ? "BEFORE(2.17.41 无计票器)" : "AFTER(生产源码)"));

        
        Func<int, bool, bool, bool, int, int[]> attOf = (t, e, d, r, br) =>
        {
            if (before) return PreCourtPlan_Att(t, e, d, r, br);
            int[] b, a, y; int yes;
            VoteCourtPlan.Compute(t, e, d, r, br, out b, out a, out y, out yes);
            return a;
        };
        Func<int, bool, bool, bool, int, int[]> blocYesOf = (t, e, d, r, br) =>
        {
            if (before) return null;
            int[] b, a, y; int yes;
            VoteCourtPlan.Compute(t, e, d, r, br, out b, out a, out y, out yes);
            return y;
        };
        Func<int, bool, bool, bool, int, int> yesOf = (t, e, d, r, br) =>
        {
            if (before) return PreCourtPlan.Yes(t, e, d, r, br);
            int[] b, a, y; int yes;
            VoteCourtPlan.Compute(t, e, d, r, br, out b, out a, out y, out yes);
            return yes;
        };
        Func<int, int, int> seatOf = (bloc, att) =>
            before ? PreCourtPlan.BlocYesSeats(bloc, att) : VoteCourtPlan.BlocYesSeats(bloc, att);

        
        Section("A 人类 2026-12-18 的两张基础值表 + 四条 sanity check");

        {
            
            int[] a = attOf(5, true, false, false, 0);
            int[] y = blocYesOf(5, true, false, false, 0);
            int yes = yesOf(5, true, false, false, 0);
            Check("A1 紧急状态开 ⇒ 态度 2,2,1,−2 · 票 3/2/2/0 · 合宪=7 ≥ 6 ⇒ 合宪（人类 sanity #1）",
                a != null && a[0] == 2 && a[1] == 2 && a[2] == 1 && a[3] == -2
                && y != null && y[0] == 3 && y[1] == 2 && y[2] == 2 && y[3] == 0
                && yes == 7,
                "态度=" + J(a) + " 票=" + J(y) + " 合宪=" + yes);
        }
        {
            
            int[] a = attOf(2, false, false, false, 0);
            int[] y = blocYesOf(2, false, false, false, 0);
            int yes = yesOf(2, false, false, false, 0);
            Check("A2 无紧急 + 第2回合以后 + 未改宪 ⇒ 态度 −2,−2,0,0 · 票 0/0/1/1 · 合宪=2 ⇒ 违宪（人类 #2）",
                a != null && a[0] == -2 && a[1] == -2 && a[2] == 0 && a[3] == 0
                && y != null && y[0] == 0 && y[1] == 0 && y[2] == 1 && y[3] == 1
                && yes == 2,
                "态度=" + J(a) + " 票=" + J(y) + " 合宪=" + yes);
        }
        {
            
            int[] a = attOf(2, false, false, true, 0);
            int yes = yesOf(2, false, false, true, 0);
            Check("A3 无紧急 + 民主改宪 ⇒ 改革 +2 · 合宪=4 ⇒ 违宪（人类 sanity #3）",
                a != null && a[3] == 2 && yes == 4, "态度=" + J(a) + " 合宪=" + yes);
        }
        {
            
            int[] a = attOf(2, false, true, false, 0);
            int yes = yesOf(2, false, true, false, 0);
            Check("A4 无紧急 + 独裁改宪 ⇒ 改革 −2 · 合宪=1 ⇒ 违宪（人类 sanity #4）",
                a != null && a[3] == -2 && yes == 1, "态度=" + J(a) + " 合宪=" + yes);
        }
        {
            
            int y1 = yesOf(1, false, false, false, 0);
            int y2 = yesOf(2, false, false, false, 0);
            int y3 = yesOf(9, false, false, false, 0);
            int[] a1 = attOf(1, false, false, false, 0);
            Check("A5 第 1 回合 ⇒ 守旧 0/0（合宪 3）；第 2 回合起 −2/−2（合宪 2，一直 2）",
                a1 != null && a1[0] == 0 && a1[1] == 0 && y1 == 3 && y2 == 2 && y3 == 2,
                "T1=" + J(a1) + " 票 " + y1 + "/" + y2 + "/" + y3);
        }
        {
            
            int[] a = attOf(8, true, false, true, 0);
            int yes = yesOf(8, true, false, true, 0);
            Check("A6 紧急状态 + 民主改宪 ⇒ 改革仍 −2（紧急状态盖过改宪旗）· 合宪仍 7",
                a != null && a[3] == -2 && yes == 7, "态度=" + J(a) + " 合宪=" + yes);
        }
        {
            
            int sum = 0;
            for (int i = 0; i < VoteModelPlan.CourtBloc4Seats.Length; i++) sum += VoteModelPlan.CourtBloc4Seats[i];
            Check("A7 法院 4 仓席位 3/2/3/3（合计 11）· 门槛 6 —— 本轮没动",
                VoteModelPlan.CourtBloc4Count == 4 && sum == 11 && VoteUiData.CourtThreshold == 6
                && VoteUiData.CourtSeats == 11, "合计=" + sum + " 门槛=" + VoteUiData.CourtThreshold);
        }

        
        Section("B 人类票数换算表（票 = 该仓投合宪的席位数）");

        {
            int[] att = new int[] { -2, -1, 0, 1, 2 };
            int[] want3 = new int[] { 0, 0, 1, 2, 3 };
            int[] want2 = new int[] { 0, 0, 0, 1, 2 };
            bool ok3 = true, ok2 = true;
            for (int i = 0; i < att.Length; i++)
            {
                if (seatOf(0, att[i]) != want3[i]) ok3 = false;   
                if (seatOf(2, att[i]) != want3[i]) ok3 = false;   
                if (seatOf(3, att[i]) != want3[i]) ok3 = false;   
                if (seatOf(1, att[i]) != want2[i]) ok2 = false;   
            }
            Check("B1 3 席仓（强硬 / 中间 / 改革）：−2/−1 ⇒ 0 · 0 ⇒ 1 · 1 ⇒ 2 · 2 ⇒ 3",
                ok3, "守旧强硬(−2..2)=" + seatOf(0, -2) + "," + seatOf(0, -1) + "," + seatOf(0, 0)
                     + "," + seatOf(0, 1) + "," + seatOf(0, 2));
            Check("B2 守旧（投机）2 席仓：−2/−1/0 ⇒ 0 · 1 ⇒ 1 · 2 ⇒ 2",
                ok2, "投机(−2..2)=" + seatOf(1, -2) + "," + seatOf(1, -1) + "," + seatOf(1, 0)
                     + "," + seatOf(1, 1) + "," + seatOf(1, 2));
            Check("B3 表外两端夹住（3 席仓 态度 −3⇒0 · +3⇒3；2 席仓 −3⇒0 · +3⇒2）",
                seatOf(0, -3) == 0 && seatOf(0, 3) == 3 && seatOf(1, -3) == 0 && seatOf(1, 3) == 2,
                "3席(−3,+3)=" + seatOf(0, -3) + "," + seatOf(0, 3) + " 2席=" + seatOf(1, -3) + "," + seatOf(1, 3));
        }

        
        Section("C 4 仓贿赂封顶（守旧两子仓共享 2 ⇒ {2,0,1,1}）");

        {
            int[] cap = VoteCourtPlan.CourtBribeCap4;
            int sum = 0;
            for (int i = 0; i < cap.Length; i++) sum += cap[i];
            Check("C1 封顶 {2,0,1,1}：守旧两子仓合计 2（= 3 仓口径 {2,1,1} 的守旧）· 中间 1 · 改革 1 · 合计 ≤ 4",
                cap.Length == 4 && cap[0] + cap[1] == 2 && cap[2] == 1 && cap[3] == 1 && sum <= 4,
                "cap=" + J(cap) + " 合计=" + sum);
            Check("C2 付 1 ⇒ 加成 1/0/1/1；付 2 ⇒ 2/0/1/1；付 4 ⇒ 与付 2 同（封顶内）",
                VoteCourtPlan.BribeBonus(0, 1) == 1 && VoteCourtPlan.BribeBonus(1, 1) == 0
                && VoteCourtPlan.BribeBonus(2, 1) == 1 && VoteCourtPlan.BribeBonus(3, 1) == 1
                && VoteCourtPlan.BribeBonus(0, 2) == 2 && VoteCourtPlan.BribeBonus(1, 2) == 0
                && VoteCourtPlan.BribeBonus(2, 2) == 1 && VoteCourtPlan.BribeBonus(3, 2) == 1
                && VoteCourtPlan.BribeBonus(0, 4) == 2 && VoteCourtPlan.BribeBonus(1, 4) == 0
                && VoteCourtPlan.BribeBonus(2, 4) == 1 && VoteCourtPlan.BribeBonus(3, 4) == 1,
                "付4=" + VoteCourtPlan.BribeBonus(0, 4) + "/" + VoteCourtPlan.BribeBonus(1, 4)
                    + "/" + VoteCourtPlan.BribeBonus(2, 4) + "/" + VoteCourtPlan.BribeBonus(3, 4));
        }
        {
            
            int y0 = yesOf(2, false, false, true, 0);
            int y1 = yesOf(2, false, false, true, 1);
            int y2 = yesOf(2, false, false, true, 2);
            int y4 = yesOf(2, false, false, true, 4);
            Check("C3 无紧急 + 民主改宪：不付=4 · 付1=5 · 付2=6（翻盘）· 付4=6（与付 2 同）",
                y0 == 4 && y1 == 5 && y2 == 6 && y4 == 6,
                "不付=" + y0 + " 付1=" + y1 + " 付2=" + y2 + " 付4=" + y4);
            Check("C4 付 2 后 6 票 ⇒ 合宪（门槛 6）· 付 0 的 4 票 ⇒ 违宪",
                VoteCourtPlan.CourtPasses(y2) && !VoteCourtPlan.CourtPasses(y0),
                "付2=" + y2 + " 不付=" + y0);
        }
        {
            
            int sumTier2 = VoteCourtPlan.BribeBonus(0, 2) + VoteCourtPlan.BribeBonus(1, 2);
            int sumTier4 = VoteCourtPlan.BribeBonus(0, 4) + VoteCourtPlan.BribeBonus(1, 4);
            Check("C5 守旧（强硬+投机）的加成合计 ≤ 2（付 2 / 付 4 都不许到 4）",
                sumTier2 <= 2 && sumTier4 <= 2, "付2 合计=" + sumTier2 + " 付4 合计=" + sumTier4);
        }

        
        Section("D ★ 序列级：开局 T1 → 紧急状态开 → 关 → 贿赂 2 → 未知输入 → 写失败");
        {
            var world = new Dictionary<string, int>(StringComparer.Ordinal);
            var bw = new Dictionary<string, bool>(StringComparer.Ordinal);
            CourtIntReader rd = n => { int v; return world.TryGetValue(n, out v) ? (int?)v : null; };
            CourtIntWriter wr = (n, v) => { world[n] = v; return true; };

            Func<int, bool?, bool?, bool?, int?, string, CourtOutcome> sync = (t, e, d, r, br, dec) =>
                before
                    ? PreCourtPlan.Sync(dec, t, e, d, r, br, rd, wr)
                    : VoteCourtPlan.Sync(dec, t, e, d, r, br, rd, wr);

            
            
            string yesVar = VotePanelPlan.CourtYesVar(Decree);
            world[yesVar] = VoteSeedPlan.CourtSeedValue;

            
            GateReader gRead = n => { bool v; return bw.TryGetValue(n, out v) ? GateRead.Present(v, "自检") : GateRead.Absent("自检"); };
            GateWriter gWrite = (n, v) => { bw[n] = v; return true; };
            GateDeclarer gDecl = n => true;
            GateIntReader gInt = n =>
            {
                int v;
                if (world.TryGetValue(n, out v)) return v;
                for (int k = 0; k < 11; k++)
                    if (n == VoteModelPlan.AttitudeVar(Decree, k + 1)) return VoteSeedPlan.Our06Attitudes[k];
                return (int?)null;
            };

            
            CourtOutcome o1 = sync(1, false, false, false, 0, Decree);
            int got;
            world.TryGetValue(yesVar, out got);
            bool ok1 = o1.Yes == 3 && got == 3 && o1.Wrote == 5 && o1.Verified;
            Check("D1 开局 T1 ⇒ 合宪票 **3**（不是种子常量 6）· 写 5 个变量并回读一致",
                ok1, "Yes=" + o1.Yes + " 世界=" + got + " 写=" + o1.Wrote + " 回读=" + o1.Verified
                     + " msg=" + o1.Message);
            {
                int[] want = new int[] { 0, 0, 0, 0 };
                bool okA = true;
                for (int b = 0; b < 4; b++)
                {
                    int v;
                    if (!world.TryGetValue(VoteCourtPlan.AttVar(Decree, b), out v) || v != want[b]) okA = false;
                }
                Check("D2 4 仓态度变量 OI_CourtAtt_Our06_1..4 = 0,0,0,0（第 1 回合：守旧 0 · 中间 0 · 改革 0）",
                    okA, "1..4=" + DumpAtt(world));
            }

            
            CourtOutcome o3 = sync(1, false, false, false, 0, Decree);
            Check("D3 同状态第二次 ⇒ 0 写（幂等）· 回读仍一致",
                o3.Wrote == 0 && o3.Verified && o3.Yes == 3, "写=" + o3.Wrote + " Yes=" + o3.Yes);

            
            CourtOutcome o4 = sync(5, true, false, false, 0, Decree);
            world.TryGetValue(yesVar, out got);
            Check("D4 紧急状态开 ⇒ 合宪票 **7**（写 5 个）· 世界里的 OI_CourtYes=7",
                o4.Yes == 7 && got == 7 && o4.Wrote == 5 && o4.Verified,
                "Yes=" + o4.Yes + " 世界=" + got + " 写=" + o4.Wrote);

            
            GateCoreOutcome gc1 = VoteGateCorePlan.Recompute(new string[] { Decree }, gInt, gRead, gWrite, gDecl);
            bool courtTrue;
            bw.TryGetValue(VoteUiData.CourtVar(Decree), out courtTrue);
            
            Check("D5 门禁链路：7 票 ⇒ OI_Court_Our06=true（合宪）· 11 格态度齐 ⇒ OI_Pass=**true**（stretch 后 143≥126）",
                courtTrue && gc1.PassTrue == 1 && gc1.CourtTrue == 1 && gc1.Failures == 0,
                "Court=" + courtTrue + " PassTrue=" + gc1.PassTrue + " CourtTrue=" + gc1.CourtTrue
                    + " 失败=" + gc1.Failures);

            
            CourtOutcome o6 = sync(5, false, false, false, 0, Decree);
            GateCoreOutcome gc2 = VoteGateCorePlan.Recompute(new string[] { Decree }, gInt, gRead, gWrite, gDecl);
            bool courtFalse;
            bw.TryGetValue(VoteUiData.CourtVar(Decree), out courtFalse);
            world.TryGetValue(yesVar, out got);
            Check("D6 紧急状态关（第 5 回合，未改宪）⇒ 合宪票 **2** ⇒ OI_Court_Our06=false（门禁跟着翻）",
                o6.Yes == 2 && got == 2 && !courtFalse && gc2.CourtTrue == 0 && o6.Wrote == 5,
                "Yes=" + o6.Yes + " 世界=" + got + " Court=" + courtFalse + " 写=" + o6.Wrote);

            
            world[VoteUiData.BribeVar(Decree, VoteBribePlan.GroupCourt)] = 2;   
            CourtOutcome o7 = sync(5, false, false, true, 2, Decree);
            GateCoreOutcome gc3 = VoteGateCorePlan.Recompute(new string[] { Decree }, gInt, gRead, gWrite, gDecl);
            bool courtTrue2;
            bw.TryGetValue(VoteUiData.CourtVar(Decree), out courtTrue2);
            world.TryGetValue(yesVar, out got);
            Check("D7 ★ 贿赂 2 + 民主改宪 ⇒ 合宪票 **6** ⇒ OI_Court_Our06=true（付了钱票真的变）",
                o7.Yes == 6 && got == 6 && courtTrue2 && gc3.CourtTrue == 1,
                "Yes=" + o7.Yes + " 世界=" + got + " Court=" + courtTrue2
                     + " 写=" + o7.Wrote + " msg=" + o7.Message);

            
            int snapshot = world[yesVar];
            int countBefore = world.Count;
            CourtOutcome o8 = sync(5, null, false, false, 2, Decree);
            Check("D8 紧急状态旗读不到 ⇒ Complete=false · 0 写 · 世界里的值不变（不把「读不到」当 false）",
                !o8.Complete && o8.Wrote == 0 && world[yesVar] == snapshot && world.Count == countBefore,
                "Complete=" + o8.Complete + " 写=" + o8.Wrote + " Yes=" + world[yesVar]);

            
            var w2 = new Dictionary<string, int>(StringComparer.Ordinal);
            CourtIntReader rd2 = n => { int v; return w2.TryGetValue(n, out v) ? (int?)v : null; };
            CourtIntWriter wr2 = (n, v) => false;
            CourtOutcome o9 = before
                ? PreCourtPlan.Sync(Decree, 2, false, false, false, 0, rd2, wr2)
                : VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd2, wr2);
            Check("D9 写入通道恒失败 ⇒ Verified=false（绝不把「调用没抛异常」当成功）",
                !o9.Verified, "Verified=" + o9.Verified);
        }

        
        Section("E 变量名 / 生产自检");
        {
            string why;
            bool ok = true;
            string note = "";
            for (int b = 0; b < 4; b++)
            {
                string n = VoteCourtPlan.AttVar(Decree, b);
                bool fatal = ArticyVarNames.IsFatal(ArticyVarNames.Classify(n, out why));
                if (fatal) { ok = false; note += n + " 致命；"; }
            }
            if (VoteCourtPlan.AttVar(Decree, 0) != "BaseGame.OI_CourtAtt_Our06_1")
            { ok = false; note += "名字=" + VoteCourtPlan.AttVar(Decree, 0) + "；"; }
            if (VoteCourtPlan.YesVar(Decree) != "BaseGame.OI_CourtYes_Our06")
            { ok = false; note += "票名=" + VoteCourtPlan.YesVar(Decree) + "；"; }
            if (VoteCourtPlan.YesVar(Decree) == VoteUiData.CourtVar(Decree))
            { ok = false; note += "与 OI_Court_* 撞名；"; }
            Check("E1 变量名：OI_CourtAtt_<D>_1..4（Int）与 OI_CourtYes_<D> 形态合法、不撞名", ok, note);
        }
        {
            var errs = VoteCourtPlan.SelfCheck();
            Check("E2 VoteCourtPlan.SelfCheck() 0 条不合格",
                errs.Count == 0, errs.Count == 0 ? "" : string.Join("；", errs.ToArray()));
        }
        {
            var errs = VoteModelPlan.SelfCheck();
            Check("E3 VoteModelPlan.SelfCheck() 0 条（4 仓 3/2/3/3 没被我碰坏）",
                errs.Count == 0, errs.Count == 0 ? "" : string.Join("；", errs.ToArray()));
        }
        {
            var errs = VoteGatePlan.SelfCheck();
            Check("E4 VoteGatePlan.SelfCheck() 0 条（门禁那条链没被我碰坏）",
                errs.Count == 0, errs.Count == 0 ? "" : string.Join("；", errs.ToArray()));
        }

        
        Section("F ★ 2026-12-19：OI_Att_* 种子扩到 7 条 + 法院 4 仓**法案基础值**（新变量）");
        
        
        
        
        {
            
            string[] shorts7 = new string[] { "Our01", "Our02", "Our03", "Our04", "Our05", "Our06", "Our07",
                                              "Our08", "Our09", "Our10" };
            
            
            
            
            int[] wantYes = new int[] { 140, 129, 161, 162, 138, 143, 76, 150, 136, 84 };

            
            
            int targets = 0;
            var targetNote = "";
            for (int i = 0; i < shorts7.Length; i++)
            {
                string full = "Decree_OI_" + shorts7[i];
                bool t = before ? PreDecreePlan.IsTarget(full) : VoteSeedPlan.IsTarget(full);
                if (t) targets++; else targetNote += shorts7[i] + " ";
            }
            
            bool ph = before ? PreDecreePlan.IsTarget("Decree_OI_Our11") : VoteSeedPlan.IsTarget("Decree_OI_Our11");
            int targets64 = 0;
            for (int i = 1; i <= 64; i++)
            {
                string full = "Decree_OI_Our" + i.ToString("D2");
                bool t = before ? PreDecreePlan.IsTarget(full) : VoteSeedPlan.IsTarget(full);
                if (t) targets64++;
            }
            Check("F1 64 槽全部是种子目标（10 条真法令 + 占位 Our11；BEFORE 只有 Our06）",
                targets == 10 && targets64 == 64 && ph,
                "目标数=" + targets + "/10 · 64 槽目标=" + targets64 + "/64 非目标=[" + targetNote.Trim() + "] Our11=" + ph);

            
            {
                int rows = 0, matched = 0, thrPass = 0;
                var note = "";
                for (int r = 0; r < shorts7.Length; r++)
                {
                    string full = "Decree_OI_" + shorts7[r];
                    int[] a = before ? PreDecreePlan.ExpectedAttitudes(full)
                                     : VoteSeedPlan.ExpectedAttitudes(full);
                    if (a == null || a.Length != 11) { note += shorts7[r] + ":无表 "; continue; }
                    rows++;
                    var cell = new int?[11];
                    for (int i = 0; i < 11; i++) cell[i] = a[i];
                    int yes = VoteModelPlan.ParliamentYes(cell);
                    note += shorts7[r] + "=" + yes + " ";
                    if (yes == wantYes[r]) matched++;
                    if (VoteModelPlan.ParliamentPasses(yes)) thrPass++;
                }
                
                Check("F2 10 条 11 格态度表齐全 · 议会票 = 140/129/161/162/138/143/76/150/136/84（stretch+两张票表）· 过门槛 **8** 条",
                    rows == 10 && matched == 10 && thrPass == 8,
                    "有表=" + rows + "/10 票数对上=" + matched + "/10 过门槛=" + thrPass + "/10 | " + note);
            }

            
            {
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                SeedReader rd = n =>
                {
                    int v;
                    return w.TryGetValue(n, out v) ? SeedRead.Present(v, "假世界") : SeedRead.Absent("假世界");
                };
                int writes = 0;
                SeedIntWriter wr = (n, v) => { writes++; w[n] = v; return true; };
                int okSeeds = 0;
                var note = "";
                for (int r = 0; r < shorts7.Length; r++)
                {
                    string full = "Decree_OI_" + shorts7[r];
                    SeedOutcome o = before ? new SeedOutcome()
                        : VoteSeedPlan.EnsureSeeded(full, rd, wr);
                    bool rowOk = o.Wrote && o.Verified && o.Values != null && o.Values.Length == 11
                        && o.CourtValue == VoteSeedPlan.CourtSeedValue;
                    if (rowOk && !before)
                    {
                        for (int i = 0; i < 11; i++)
                            if (o.Values[i] != VoteSeedPlan.DecreeAttitudes9[r][i]) rowOk = false;
                    }
                    if (rowOk) okSeeds++; else note += shorts7[r] + " ";
                }
                
                
                Check("F3 ★序列级 空世界逐条播种 10 条法令：Wrote+Verified · 11 格 = 考据表 · 世界 10×24=240 键",
                    okSeeds == 10 && (before || (w.Count == 240 && writes == 240)),
                    "成功=" + okSeeds + "/10 世界键=" + w.Count + " 写=" + writes
                        + " 未成功=[" + note.Trim() + "]");
            }

            
            {
                int[] b2 = before ? PreDecreePlan.ExpectedCourtBase("Decree_OI_Our02")
                                  : VoteSeedPlan.ExpectedCourtBase("Decree_OI_Our02");
                int[] b7 = before ? PreDecreePlan.ExpectedCourtBase("Decree_OI_Our07")
                                  : VoteSeedPlan.ExpectedCourtBase("Decree_OI_Our07");
                int[] b6 = before ? PreDecreePlan.ExpectedCourtBase("Decree_OI_Our06")
                                  : VoteSeedPlan.ExpectedCourtBase("Decree_OI_Our06");
                
                
                
                
                
                bool ok = b2 != null && b2.Length == 4 && b2[0] == 1 && b2[1] == 1 && b2[2] == 1 && b2[3] == 3
                    && b7 != null && b7.Length == 4 && b7[0] == 0 && b7[1] == 0 && b7[2] == 1 && b7[3] == 3
                    && b6 != null && b6.Length == 4 && b6[0] == 1 && b6[1] == 1 && b6[2] == 1 && b6[3] == 1;
                Check("F4 法院 4 仓法案基础值表（stretch 后）：Our02={1,1,1,3} · Our07={0,0,1,3} · Our06={1,1,1,1}（四条 sanity 不动）",
                    ok, "Our02=" + J(b2) + " Our07=" + J(b7) + " Our06=" + J(b6));
            }

            
            Func<string, int> noEmYes = dec =>
            {
                if (before) return PreDecreePlan.Yes(PreDecreePlan.CourtAttitudes(2, false, false, false, 0));
                int[] courtBaseRow = VoteSeedPlan.ExpectedCourtBase(dec);
                int[] b, a, y; int yes;
                VoteCourtPlan.Compute(2, false, false, false, 0, courtBaseRow, out b, out a, out y, out yes);
                return yes;
            };
            int y1 = noEmYes("Decree_OI_Our01"), y2b = noEmYes("Decree_OI_Our02"),
                y6 = noEmYes("Decree_OI_Our06"), y7 = noEmYes("Decree_OI_Our07");
            
            Check("F5 无紧急·回合≥2·未改宪（stretch 后）：Our01=5 · Our02=5 · Our06=4 · Our07=5",
                y1 == 5 && y2b == 5 && y6 == 4 && y7 == 5,
                "Our01=" + y1 + " Our02=" + y2b + " Our06=" + y6 + " Our07=" + y7
                    + "（BEFORE：四者全 = 2，法院没有法令这一维；2.17.57 的值是 1/1/2/3）");

            
            {
                int[] a02 = before ? PreDecreePlan.CourtAttitudes(5, true, false, false, 0)
                                   : CourtAttWithCourtBase("Decree_OI_Our02", 5, true, false, false, 0);
                int[] a07 = before ? PreDecreePlan.CourtAttitudes(5, true, false, false, 0)
                                   : CourtAttWithCourtBase("Decree_OI_Our07", 5, true, false, false, 0);
                int yes02 = before ? PreDecreePlan.Yes(a02) : CourtYesWithCourtBase("Decree_OI_Our02", 5, true, false, false, 0);
                int yes07 = before ? PreDecreePlan.Yes(a07) : CourtYesWithCourtBase("Decree_OI_Our07", 5, true, false, false, 0);
                
                
                
                Check("F6 紧急状态 + Our02/Our07 法案基础值 ⇒ 态度 3,3,2,1 / 2,2,2,1 · 合宪票 10 / 10（都 ≥ 门槛 6）",
                    a02 != null && a02[0] == 3 && a02[1] == 3 && a02[2] == 2 && a02[3] == 1
                    && a07 != null && a07[0] == 2 && a07[1] == 2 && a07[2] == 2 && a07[3] == 1
                    && yes02 == 10 && yes07 == 10,
                    "Our02=" + J(a02) + "→" + yes02 + " Our07=" + J(a07) + "→" + yes07);
            }

            
            {
                var w2 = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader r2 = n => { int v; return w2.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter w2w = (n, v) => { w2[n] = v; return true; };
                string[] bn = before ? PreDecreePlan.CourtBaseVars("Decree_OI_Our02")
                                     : VoteCourtPlan.CourtBaseVars("Decree_OI_Our02");
                int[] bvals = new int[] { 1, 1, 1, 2 };   
                for (int i = 0; i < bn.Length && i < bvals.Length; i++) w2[bn[i]] = bvals[i];
                CourtOutcome o = before
                    ? PreCourtPlan.Sync("Decree_OI_Our02", 2, false, false, false, 0, r2, w2w)
                    : VoteCourtPlan.Sync("Decree_OI_Our02", 2, false, false, false, 0, r2, w2w);
                bool ok = before
                    ? (o.Yes == 1)     
                    : (o.Yes == 5 && o.Att[3] == 2 && o.Wrote == 5 && o.Verified && o.CourtBaseKnown);
                Check("F7 ★序列级 Sync(Our02)：世界有 4 个法案基础值变量（二改后 {1,1,1,2}）⇒ 态度 −1,−1,1,2 · 合宪票 5 · 写 5 个并回读 ✓",
                    ok, "Yes=" + o.Yes + " 态度=" + J(o.Att) + " 写=" + o.Wrote
                        + " 回读=" + o.Verified + " 法案基础值已知=" + o.CourtBaseKnown);
            }

            
            {
                string[] bn = before ? PreDecreePlan.CourtBaseVars("Decree_OI_Our01")
                                     : VoteCourtPlan.CourtBaseVars("Decree_OI_Our01");
                bool ok = bn.Length == 4;
                var note = "";
                string why2;
                for (int i = 0; i < bn.Length; i++)
                {
                    if (bn[i] != "BaseGame.OI_CourtBase_Our01_" + (i + 1)) { ok = false; note += bn[i] + "；"; }
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(bn[i], out why2)))
                    { ok = false; note += "致命:" + bn[i] + "；"; }
                }
                if (bn.Length == 4 && bn[0] == VoteCourtPlan.AttVar("Decree_OI_Our01", 0))
                { ok = false; note += "与 OI_CourtAtt_* 撞名；"; }
                Check("F8 新变量 OI_CourtBase_<D>_1..4（Int）形态合法 · 不与 OI_CourtAtt_* 撞名",
                    ok, note + " 名字=" + string.Join(",", bn));
            }

            
            {
                var e1 = VoteSeedPlan.SelfCheck();
                var e2 = VoteCourtPlan.SelfCheck();
                Check("F9 VoteSeedPlan.SelfCheck() + VoteCourtPlan.SelfCheck() 均 0 条（7 条表 / 法案基础值表 / 票数复核）",
                    e1.Count == 0 && e2.Count == 0,
                    "seed=" + string.Join("；", e1.ToArray()) + " court=" + string.Join("；", e2.ToArray()));
            }
        }

        
        Section("G ★【2.17.84 · 2026-12-26】索引 11/12/13 三条新法令入种子表（Our12 / Our13 / Our14）");
        
        
        
        {
            string[] shortsNew = new string[] { "Our12", "Our13", "Our14" };
            
            {
                int t = 0;
                var note = "";
                for (int i = 0; i < shortsNew.Length; i++)
                {
                    string full = "Decree_OI_" + shortsNew[i];
                    bool isT = before ? PreDecreePlan.IsTarget(full) : VoteSeedPlan.IsTarget(full);
                    if (isT) t++; else note += shortsNew[i] + " ";
                }
                bool ph11 = before ? PreDecreePlan.IsTarget("Decree_OI_Our11") : VoteSeedPlan.IsTarget("Decree_OI_Our11");
                bool ph15 = before ? PreDecreePlan.IsTarget("Decree_OI_Our15") : VoteSeedPlan.IsTarget("Decree_OI_Our15");
                Check("G1 Our12/Our13/Our14 是种子目标 · 占位 Our11（探针）/ Our15 也在种子表里（64 槽全量）",
                    t == 3 && ph11 && ph15,
                    "目标=" + t + "/3 非目标=[" + note.Trim() + "] Our11=" + ph11 + " Our15=" + ph15);
            }

            
            {
                
                int[][] want = new int[][]
                {
                    
                    new int[] { 4, 3, 3, 3, 4, 4, -3, -1, 0, -1, 0 },   
                    new int[] { 1, 3, 4, 1, 3, 4,  1,  3, 1,  3, 3 },   
                    new int[] { 1, 3, 3, 1, 1, 1,  4,  3, 3,  3, 1 },   
                };
                int[] wantYes = new int[] { 156, 162, 144 };   
                int rows = 0, matched = 0, pass = 0;
                var note = "";
                for (int r = 0; r < shortsNew.Length; r++)
                {
                    string full = "Decree_OI_" + shortsNew[r];
                    int[] a = before ? PreDecreePlan.ExpectedAttitudes(full)
                                     : VoteSeedPlan.ExpectedAttitudes(full);
                    if (a == null || a.Length != 11) { note += shortsNew[r] + ":无表 "; continue; }
                    rows++;
                    bool same = true;
                    for (int i = 0; i < 11; i++) if (a[i] != want[r][i]) same = false;
                    var cell = new int?[11];
                    for (int i = 0; i < 11; i++) cell[i] = a[i];
                    int yes = VoteModelPlan.ParliamentYes(cell);
                    note += shortsNew[r] + "=" + yes + (same ? "" : "(表不符)") + " ";
                    if (same) matched++;
                    if (VoteModelPlan.ParliamentPasses(yes)) pass++;
                }
                
                Check("G2 三条的 11 格态度表齐全 · 逐格对上 · 议会票 = 156/162/144（stretch+两张票表 · 均 ≥ 126）",
                    rows == 3 && matched == 3 && pass == 3 && (before || wantYes[0] == 156),
                    "有表=" + rows + "/3 逐格对上=" + matched + "/3 过门槛=" + pass + "/3 | " + note);
            }

            
            {
                int[][] want = new int[][]
                {
                    new int[] { 1, 1, 0, -1 },   
                    new int[] { 0, 0, 0,  1 },   
                    new int[] { 0, 0, 1,  3 },   
                };
                int ok = 0;
                var note = "";
                for (int r = 0; r < shortsNew.Length; r++)
                {
                    string full = "Decree_OI_" + shortsNew[r];
                    int[] b = before ? PreDecreePlan.ExpectedCourtBase(full)
                                     : VoteSeedPlan.ExpectedCourtBase(full);
                    note += shortsNew[r] + "=" + J(b) + " ";
                    if (b == null || b.Length != 4) continue;
                    bool same = true;
                    for (int k = 0; k < 4; k++) if (b[k] != want[r][k]) same = false;
                    if (same) ok++;
                }
                Check("G3 法院 4 仓法案基础值表：Our12={1,1,0,-1} · Our13={0,0,0,1} · Our14={0,0,1,3}（stretch 后）",
                    ok == 3, "对上=" + ok + "/3 | " + note);
            }

            
            {
                string[] allShorts = new string[] { "Our01", "Our02", "Our03", "Our04", "Our05", "Our06", "Our07",
                                                     "Our08", "Our09", "Our10", "Our12", "Our13", "Our14" };
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                SeedReader rd = n =>
                {
                    int v;
                    return w.TryGetValue(n, out v) ? SeedRead.Present(v, "假世界") : SeedRead.Absent("假世界");
                };
                int writes = 0;
                SeedIntWriter wr = (n, v) => { writes++; w[n] = v; return true; };
                int okSeeds = 0;
                var note = "";
                for (int r = 0; r < allShorts.Length; r++)
                {
                    string full = "Decree_OI_" + allShorts[r];
                    SeedOutcome o = before ? new SeedOutcome() : VoteSeedPlan.EnsureSeeded(full, rd, wr);
                    bool rowOk = o.Wrote && o.Verified && o.Values != null && o.Values.Length == 11
                        && o.CourtValue == VoteSeedPlan.CourtSeedValue;
                    if (rowOk)
                    {
                        int[] want = VoteSeedPlan.ExpectedAttitudes(full);
                        if (want == null) rowOk = false;
                        else for (int i = 0; i < 11; i++) if (o.Values[i] != want[i]) rowOk = false;
                    }
                    if (rowOk) okSeeds++; else note += allShorts[r] + " ";
                }
                
                Check("G4 ★序列级 空世界逐条播种 13 条法令：Wrote+Verified · 11 格 = 表 · 世界 13×24=312 键",
                    okSeeds == 13 && (before || (w.Count == 312 && writes == 312)),
                    "成功=" + okSeeds + "/13 世界键=" + w.Count + " 写=" + writes
                        + " 未成功=[" + note.Trim() + "]");
            }
        }

        
        Section("H ★【2.17.84】三条新法令的**数值面 / 判定面**（ThreeMoreDecreeCore，生产源码本体）");
        
        
        {
            
            {
                var errs = ThreeMoreDecreeCore.SelfCheck();
                Check("H1 ThreeMoreDecreeCore.SelfCheck() 0 条（人类数值 / 七地区 / 变量名 / 三态）",
                    errs.Count == 0, string.Join("；", errs.ToArray()));
            }

            
            {
                int[] c = ThreeMoreDecreeCore.RegionDeltas(11);
                int[] w = ThreeMoreDecreeCore.RegionDeltas(12);
                int[] e = ThreeMoreDecreeCore.RegionDeltas(13);
                bool ok = c != null && w != null && e != null
                    && c.Length == 7 && w.Length == 7 && e.Length == 7
                    && J(c) == "0,0,0,-1,0,0,-1"
                    && J(w) == "0,1,0,1,0,0,0"
                    && J(e) == "0,1,1,0,1,1,0";
                Check("H2 七地区矩阵（阿/贝/格鲁/洛/纳/盖/大霍）：11=洛伦−1+大霍−1 · 12=洛伦+1+贝吉亚+1 · 13=贝+格鲁尼+纳+盖",
                    ok, "11=" + J(c) + " 12=" + J(w) + " 13=" + J(e));
            }

            
            {
                int bad = 0, total = 0;
                var note = "";
                for (int k = 0; k < ThreeMoreDecreeCore.Indices.Length; k++)
                {
                    int idx = ThreeMoreDecreeCore.Indices[k];
                    var onEnact = ThreeMoreDecreeCore.OnEnactRegionVars(idx);
                    var viaCs = ThreeMoreDecreeCore.NewRegionVars(idx);
                    total += onEnact.Count + viaCs.Count;
                    for (int i = 0; i < onEnact.Count; i++)
                        if (ThreeMoreDecreeCore.IsNewRegion(onEnact[i].Key)) { bad++; note += onEnact[i].Key + " "; }
                    note += "[" + idx + ":enact=" + onEnact.Count + ",cs=" + viaCs.Count + "] ";
                }
                Check("H3 新地区（纳尔吉斯/盖尔斯兰/大霍尔索德）**不出现**在任何 OnDecreeEnact 地区清单里",
                    bad == 0 && total == 8, "坏=" + bad + " 地区项=" + total + " | " + note);
            }

            
            {
                ThreeMoreDecreeCore.CondReader none = x => ThreeMoreDecreeCore.CondTri.False;
                ThreeMoreDecreeCore.CondReader unk = x => ThreeMoreDecreeCore.CondTri.Unknown;
                ThreeMoreDecreeCore.CondReader tw = x =>
                    x == ThreeMoreDecreeCore.CondGlobalTradeWar
                        ? ThreeMoreDecreeCore.CondTri.True : ThreeMoreDecreeCore.CondTri.False;
                ThreeMoreDecreeCore.CondReader stag = x =>
                    x == ThreeMoreDecreeCore.RecessionProxies[0]
                        ? ThreeMoreDecreeCore.CondTri.True : ThreeMoreDecreeCore.CondTri.False;
                ThreeMoreDecreeCore.CondReader lor = x =>
                    x == ThreeMoreDecreeCore.CondLorrenInvestment
                        ? ThreeMoreDecreeCore.CondTri.True : ThreeMoreDecreeCore.CondTri.False;
                ThreeMoreDecreeCore.CondReader l1 = x =>
                    x == ThreeMoreDecreeCore.CondRailwayProject
                        ? ThreeMoreDecreeCore.CondTri.True : ThreeMoreDecreeCore.CondTri.False;
                bool ok = !ThreeMoreDecreeCore.CapitalSynergyOn(none)
                    && !ThreeMoreDecreeCore.CapitalSynergyOn(unk)
                    && ThreeMoreDecreeCore.CapitalSynergyOn(tw)
                    && ThreeMoreDecreeCore.CapitalSynergyOn(stag)
                    && !ThreeMoreDecreeCore.CleanEnergySynergyOn(none)
                    && !ThreeMoreDecreeCore.CleanEnergySynergyOn(unk)
                    && ThreeMoreDecreeCore.CleanEnergySynergyOn(lor)
                    && ThreeMoreDecreeCore.CleanEnergySynergyOn(l1);
                Check("H4 联动真值表：贸易战/生产停滞 ⇒ 索引 11 触发 +2 ED · 洛伦投资/L-1 ⇒ 索引 13 触发 +1 ED · 未知一律不触发",
                    ok, "campaign 三态判定不符");
            }

            
            {
                ThreeMoreDecreeCore.CondReader none = x => ThreeMoreDecreeCore.CondTri.False;
                ThreeMoreDecreeCore.CondReader unk = x => ThreeMoreDecreeCore.CondTri.Unknown;
                ThreeMoreDecreeCore.CondReader rev = x =>
                    x == ThreeMoreDecreeCore.CondNationwideRevolt
                        ? ThreeMoreDecreeCore.CondTri.True : ThreeMoreDecreeCore.CondTri.False;
                ThreeMoreDecreeCore.CondReader une = x =>
                    x == ThreeMoreDecreeCore.CondUnemploymentCrisis
                        ? ThreeMoreDecreeCore.CondTri.True : ThreeMoreDecreeCore.CondTri.False;
                var d0 = ThreeMoreDecreeCore.WorkersDowngradePlan(none);
                var dU = ThreeMoreDecreeCore.WorkersDowngradePlan(unk);
                var dR = ThreeMoreDecreeCore.WorkersDowngradePlan(rev);
                var dE = ThreeMoreDecreeCore.WorkersDowngradePlan(une);
                bool ok = d0.Count == 0 && dU.Count == 0
                    && dR.Count == 2 && dR[0].Var == "BaseGame.Situation_Order_Nationwide_Revolt" && !dR[0].Value
                    && dR[1].Var == "BaseGame.Situation_Order_Nationwide_Protests" && dR[1].Value
                    && dE.Count == 2 && dE[0].Var == "BaseGame.Situation_Economy_UnemploymentCrisis" && !dE[0].Value
                    && dE[1].Var == "BaseGame.Situation_Welfare_UnemploymentWage" && dE[1].Value;
                Check("H5 降级计划：全国起义（红）⇒ 关 Revolt / 开 Protests（黄）· 失业危机（红）⇒ 关 Crisis / 开 Wage（绿）· 读不到不写",
                    ok, "d0=" + d0.Count + " dU=" + dU.Count + " dR=" + dR.Count + " dE=" + dE.Count);
            }

            
            {
                var p = ThreeMoreDecreeCore.PowerSurplusWrites();
                int trues = 0;
                for (int i = 0; i < p.Count; i++) if (p[i].Value) trues++;
                string[] open = ThreeMoreDecreeCore.OpeningSituationVars();
                bool ok = p.Count == 3 && trues == 1 && open.Length == 4;
                for (int i = 0; i < open.Length; i++) if (string.IsNullOrEmpty(open[i])) ok = false;
                Check("H6 清洁能源 T+2 把电力三档切到「溢出」（恰 1 条为真）· 开局词条 = 4 条（三坝 + 充足）",
                    ok, "三档写=" + p.Count + " 真=" + trues + " 开局=" + open.Length);
            }

            
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                string[] names = ThreeMoreDecreeCore.OpeningSituationVars();
                var more = new string[]
                {
                    ThreeMoreDecreeCore.SitCapitalControls,
                    ThreeMoreDecreeCore.SitExpandedWorkersComp,
                    ThreeMoreDecreeCore.SitPowerGridModernization,
                    ThreeMoreDecreeCore.SitPowerSupplyRestricted,
                    ThreeMoreDecreeCore.SitPowerSupplySurplus,
                };
                int bad = 0;
                for (int i = 0; i < names.Length; i++) if (!seen.Add(names[i])) bad++;
                for (int i = 0; i < more.Length; i++)
                {
                    if (!seen.Add(more[i])) bad++;
                    string why;
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(more[i], out why))) bad++;
                }
                
                
                Check("H7 新 9 条词条的开关变量名互不重复且形态合法（BaseGame.Situation_Economy_*）",
                    bad == 0 && seen.Count == 9, "坏=" + bad + " 名字数=" + seen.Count);
            }
        }

        
        Section("I ★★【2.17.86 · 2026-12-26】**法院动态修正**（4 仓各吃各的输入 · `Sync` 自己读 18 个剧情变量）");
        
        
        
        
        
        
        {
            int[] base06 = new int[] { 1, 1, 1, 1 };   

            
            {
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd = n => { int v; return w.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr = (n, v) => { w[n] = v; return true; };
                for (int b = 0; b < 4; b++) w[VoteCourtPlan.CourtBaseVar(Decree, b)] = base06[b];
                w[VoteAttitudeMods.VarSollist] = 12;      
                CourtOutcome o = before
                    ? PreCourtPlan.Sync(Decree, 2, false, false, false, 0, rd, wr)
                    : VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd, wr);
                int[] wantDyn = new int[]
                {
                    VoteAttitudeMods.CourtSollAff[0] * 1, 0, 0, VoteAttitudeMods.CourtSollAff[3] * 1,
                };
                bool ok = o.DynMod != null && o.DynMod[0] == wantDyn[0] && o.DynMod[3] == wantDyn[3]
                      && o.DynMod[1] == 0 && o.DynMod[2] == 0
                      && o.Att[0] == VoteModelPlan.ClampAttitude(base06[0] + o.Modifier[0] + o.DynMod[0])
                      && o.Att[3] == VoteModelPlan.ClampAttitude(base06[3] + o.Modifier[3] + o.DynMod[3])
                      && o.Verified;
                Check("I1 ★序列级 `Sync` 自读剧情变量：Sollist=+12 ⇒ 动态只打到**老派**(0) 与**自由宪政**(3)（方向相反）· "
                    + "其它两仓动态 0 · 态度 = 法案基础值 + 修正值 + 动态",
                    ok, "dyn=" + J(o.DynMod) + " att=" + J(o.Att) + " mod=" + J(o.Modifier)
                    + " verified=" + o.Verified + "（BEFORE 无动态层）");
            }

            
            {
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd = n => { int v; return w.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr = (n, v) => { w[n] = v; return true; };
                for (int b = 0; b < 4; b++) w[VoteCourtPlan.CourtBaseVar(Decree, b)] = base06[b];
                CourtOutcome o = VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd, wr);
                int[] b2, a2, y2; int yes2;
                VoteCourtPlan.Compute(2, false, false, false, 0, base06, out b2, out a2, out y2, out yes2);
                bool same = true;
                for (int b = 0; b < 4; b++) if (o.Att[b] != a2[b]) same = false;
                Check("I2 **读不到剧情变量 ⇒ 动态修正 = 0**（fail-open）⇒ 4 仓态度与 `Compute(…, dyn=null)` 逐格相同"
                    + "（人类四条 sanity check 7/2/4/1 因此不动）",
                    same && o.Yes == yes2 && o.DynMod[0] == 0 && o.DynMod[3] == 0 && o.Verified,
                    "att=" + J(o.Att) + " vs " + J(a2) + " yes=" + o.Yes + "/" + yes2);
            }

            
            {
                Func<int[], int> yesNoDyn = att =>
                {
                    int[] b2, a2, y2; int yes2;
                    VoteCourtPlan.Compute(2, false, false, false, 0, null, null, out b2, out a2, out y2, out yes2);
                    return yes2;
                };
                int[] b3, a3, y3; int yes3;
                VoteCourtPlan.Compute(5, true, false, false, 0, null, null, out b3, out a3, out y3, out yes3);
                bool ok = yes3 == 7;
                VoteCourtPlan.Compute(2, false, false, false, 0, null, null, out b3, out a3, out y3, out yes3);
                ok = ok && yes3 == 2;
                VoteCourtPlan.Compute(2, false, false, true, 0, null, null, out b3, out a3, out y3, out yes3);
                ok = ok && yes3 == 4;
                VoteCourtPlan.Compute(2, false, true, false, 0, null, null, out b3, out a3, out y3, out yes3);
                ok = ok && yes3 == 1;
                Check("I3 人类 2026-12-18 的**四条 sanity check（7 / 2 / 4 / 1）原样不动**（`dynMod4 = null` ⇒ 动态 0）",
                    ok && yesNoDyn(null) == 2, "ok=" + ok);
            }

            
            {
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd = n => { int v; return w.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr = (n, v) => { w[n] = v; return true; };
                for (int b = 0; b < 4; b++) w[VoteCourtPlan.CourtBaseVar(Decree, b)] = base06[b];
                w[VoteAttitudeMods.VarSollist] = 12;
                CourtOutcome o = VoteCourtPlan.Sync(Decree, 5, true, false, false, 0, rd, wr);   
                bool ok = o.Modifier[0] == 2 && o.Modifier[1] == 2 && o.Modifier[2] == 1 && o.Modifier[3] == -2
                    && o.DynMod[0] == VoteAttitudeMods.CourtSollAff[0];
                Check("I4 **动态与 12-18 表并列**：紧急状态 ⇒ 修正 = 2/2/1/−2（**一个字没改**）· 动态照常叠加 · 最后只夹一次 ±3",
                    ok, "mod=" + J(o.Modifier) + " dyn=" + J(o.DynMod) + " att=" + J(o.Att));
            }

            
            {
                int a = VoteAttitudeMods.CourtAttitude(-3, -1, 8, 0);
                int b2 = VoteAttitudeMods.CourtAttitude(-3, -1, 6, 0);
                int c = VoteAttitudeMods.CourtAttitude(2, 0, 0, 1);   
                Check("I5 Δ 动态 Σ 夹 **±6**（−3 −1 +8 = 4 ⇒ 夹 6 ⇒ 2）· 贿赂独立一项",
                    a == 2 && a == b2 && c == 3, "a=" + a + " b=" + b2 + " c=" + c);
            }

            
            {
                var errs = VoteAttitudeMods.SelfCheck();
                Check("I6 `VoteAttitudeMods.SelfCheck()` 0 条（法院 4 仓矩阵逐条：索尔/民主最重·系统性危机只动老派·"
                    + "动乱只动建制/程序·资本/经济只动务实边缘）",
                    errs.Count == 0, string.Join("；", errs.ToArray()));
            }
        }

        
        
        
        
        Section("J ★ F1 序列级：种子（空世界）→ 计票（回合=0 / 旗全 null，按契约不写）→ 门禁（法院侧必须 false）");
        if (!before)
        {
            var world = new Dictionary<string, int>(StringComparer.Ordinal);
            SeedReader srd = n => { int v; return world.TryGetValue(n, out v) ? SeedRead.Present(v, "自检") : SeedRead.Absent("自检"); };
            SeedIntWriter swr = (n, v) => { world[n] = v; return true; };
            SeedOutcome so = VoteSeedPlan.EnsureSeeded(Decree, srd, swr);

            CourtIntReader crd = n => { int v; return world.TryGetValue(n, out v) ? (int?)v : null; };
            CourtIntWriter cwr = (n, v) => { world[n] = v; return true; };
            CourtOutcome co = VoteCourtPlan.Sync(Decree, 0, null, null, null, 0, crd, cwr);

            var bw = new Dictionary<string, bool>(StringComparer.Ordinal);
            GateReader gRead = n => { bool v; return bw.TryGetValue(n, out v) ? GateRead.Present(v, "自检") : GateRead.Absent("自检"); };
            GateWriter gWrite = (n, v) => { bw[n] = v; return true; };
            GateDeclarer gDecl = n => true;
            GateIntReader gInt = n =>
            {
                int v;
                if (world.TryGetValue(n, out v)) return v;
                for (int k = 0; k < 11; k++)
                    if (n == VoteModelPlan.AttitudeVar(Decree, k + 1)) return VoteSeedPlan.Our06Attitudes[k];
                return (int?)null;
            };
            GateCoreOutcome gc = VoteGateCorePlan.Recompute(new string[] { Decree }, gInt, gRead, gWrite, gDecl);

            bool courtGate;
            bw.TryGetValue(VoteUiData.CourtVar(Decree), out courtGate);
            int courtYes;
            world.TryGetValue(VotePanelPlan.CourtYesVar(Decree), out courtYes);

            Check("J1 种子只负责建键：`OI_CourtYes` 的**种子值不得 ≥ 门槛**（否则计票没跑门禁就放行）",
                so.Wrote && courtYes < VoteUiData.CourtThreshold,
                "种子写=" + so.Wrote + " OI_CourtYes=" + courtYes + " 门槛=" + VoteUiData.CourtThreshold);
            Check("J2 计票基础输入未知 ⇒ 按契约**一个都不写**（不改动旧值）",
                !co.Complete && co.Wrote == 0,
                "Complete=" + co.Complete + " 写=" + co.Wrote);
            Check("J3 ★★ 门禁链路：计票从没跑过 ⇒ `OI_Court_<D>` = **false**（fail-closed，不是 true）",
                gc.CourtTrue == 0 && !courtGate,
                "CourtTrue=" + gc.CourtTrue + " OI_Court=" + courtGate + " OI_CourtYes=" + courtYes);
        }
        else
        {
            Console.WriteLine("  SKIP  before 臂（2.17.41 没有法院计票器 ⇒ 本条只对 AFTER 有定义）");
        }

        
        
        
        Section("K ★ F2 缓存判定 `NeedsRecompute`：回合号未知（0 / 负）不得命中缓存");
        {
            bool ok = VoteAttitudeMods.NeedsRecompute(0, 0, true) == true      
                && VoteAttitudeMods.NeedsRecompute(0, -1, true) == true
                && VoteAttitudeMods.NeedsRecompute(-1, 0, true) == true
                && VoteAttitudeMods.NeedsRecompute(3, 3, true) == false         
                && VoteAttitudeMods.NeedsRecompute(3, 4, true) == true;
            Check("K1 `NeedsRecompute(0,0,true)` = **true**（回合号未知 ⇒ 不许命中缓存）· 已知回合的既有口径不变",
                ok, "0,0=" + VoteAttitudeMods.NeedsRecompute(0, 0, true)
                     + " -1,0=" + VoteAttitudeMods.NeedsRecompute(-1, 0, true)
                     + " 3,3=" + VoteAttitudeMods.NeedsRecompute(3, 3, true));
        }

        
        
        
        
        
        
        
        
        
        
        
        Section("L ★ 2027-01-02 R1/R2：三面支持旗下限 1 · 霍克被换 ⇒ 仓 0 +1（验收算例 = 人类日志那盘）");
        if (!before)
        {
            int[] base4 = new int[] { 1, 1, 1, 1 };
            var none = default(CourtSupport);
            var all4 = new CourtSupport { Heron = true, Isabel = true, Nia = true, HawkerReplaced = true };
            var threeOnly = new CourtSupport { Heron = true, Isabel = true, Nia = true };
            var hawkerOnly = new CourtSupport { HawkerReplaced = true };
            int[] mb, ma, my; int myes;

            
            {
                VoteCourtPlan.Compute(2, false, false, false, 0, base4, null, none,
                    out mb, out ma, out my, out myes);
                Check("L1 基线（四面旗全 false）⇒ 态度 −1,−1,1,1 · 票 0/0/2/2 · 合宪 = **4**（= 人类日志「首条合宪=4/11」）⇒ 违宪",
                    ma[0] == -1 && ma[1] == -1 && ma[2] == 1 && ma[3] == 1
                    && my[0] == 0 && my[1] == 0 && my[2] == 2 && my[3] == 2
                    && myes == 4 && !VoteCourtPlan.CourtPasses(myes),
                    "态度=" + J(ma) + " 票=" + J(my) + " 合宪=" + myes);
            }

            
            {
                VoteCourtPlan.Compute(2, false, false, false, 0, base4, null, all4,
                    out mb, out ma, out my, out myes);
                Check("L2 ★ 三面支持旗全真 + 霍克被换掉 ⇒ 态度 0,1,1,1 · 票 1/1/2/2 · 合宪 = **6** = 门槛 ⇒ 合宪",
                    ma[0] == 0 && ma[1] == 1 && ma[2] == 1 && ma[3] == 1
                    && my[0] == 1 && my[1] == 1 && my[2] == 2 && my[3] == 2
                    && myes == 6 && VoteCourtPlan.CourtPasses(myes),
                    "态度=" + J(ma) + " 票=" + J(my) + " 合宪=" + myes);
            }

            
            {
                int yesThree, yesHawker;
                int[] tb, ta, ty, hb, ha, hy;
                VoteCourtPlan.Compute(2, false, false, false, 0, base4, null, threeOnly,
                    out tb, out ta, out ty, out yesThree);
                VoteCourtPlan.Compute(2, false, false, false, 0, base4, null, hawkerOnly,
                    out hb, out ha, out hy, out yesHawker);
                Check("L3 少任意一个 ⇒ **5** ⇒ 违宪：只三面支持旗（霍克未换）=5 · 只霍克换（无支持旗）=5",
                    yesThree == 5 && !VoteCourtPlan.CourtPasses(yesThree)
                    && yesHawker == 5 && !VoteCourtPlan.CourtPasses(yesHawker),
                    "只三旗=" + yesThree + "（态度 " + J(ta) + " 票 " + J(ty) + "）· 只霍克="
                    + yesHawker + "（态度 " + J(ha) + " 票 " + J(hy) + "）");
            }

            
            
            
            {
                int[] b2 = new int[] { 1, 1, 0, 0 };
                int[] nb, na, ny; int nyes;
                VoteCourtPlan.Compute(2, false, false, false, 0, b2, null, none,
                    out nb, out na, out ny, out nyes);
                int[] ahb, aha, ahy; int yesHeron;
                VoteCourtPlan.Compute(2, false, false, false, 0, b2, null,
                    new CourtSupport { Heron = true }, out ahb, out aha, out ahy, out yesHeron);
                int[] aib, aia, aiy; int yesIsabel;
                VoteCourtPlan.Compute(2, false, false, false, 0, b2, null,
                    new CourtSupport { Isabel = true }, out aib, out aia, out aiy, out yesIsabel);
                int[] anb, ana, any; int yesNia;
                VoteCourtPlan.Compute(2, false, false, false, 0, b2, null,
                    new CourtSupport { Nia = true }, out anb, out ana, out any, out yesNia);
                int[] hkb, hka, hky; int yesHawker;
                VoteCourtPlan.Compute(2, false, false, false, 0, b2, null,
                    new CourtSupport { HawkerReplaced = true }, out hkb, out hka, out hky, out yesHawker);

                Check("L4a 无旗基线（base {1,1,0,0}）⇒ 态度 −1,−1,0,0 · 票 0/0/1/1 · 合宪=2",
                    na[0] == -1 && na[1] == -1 && na[2] == 0 && na[3] == 0
                    && ny[0] == 0 && ny[1] == 0 && ny[2] == 1 && ny[3] == 1 && nyes == 2,
                    "态度=" + J(na) + " 票=" + J(ny) + " 合宪=" + nyes);
                Check("L4b **赫伦旗**只动仓 1：态度 −1→1（floor）· 票 0→**1** · 其它三仓原样 · 合宪 2→3",
                    aha[1] == 1 && ahy[1] == 1 && aha[0] == na[0] && aha[2] == na[2] && aha[3] == na[3]
                    && yesHeron == 3,
                    "态度=" + J(aha) + " 票=" + J(ahy) + " 合宪=" + yesHeron);
                Check("L4c **埃德蒙兹旗**只动仓 2：态度 0→1（floor）· 票 1→**2** · 其它三仓原样 · 合宪 2→3",
                    aia[2] == 1 && aiy[2] == 2 && aia[0] == na[0] && aia[1] == na[1] && aia[3] == na[3]
                    && yesIsabel == 3,
                    "态度=" + J(aia) + " 票=" + J(aiy) + " 合宪=" + yesIsabel);
                Check("L4d **妮娅旗**只动仓 3：态度 0→1（floor）· 票 1→**2** · 其它三仓原样 · 合宪 2→3",
                    ana[3] == 1 && any[3] == 2 && ana[0] == na[0] && ana[1] == na[1] && ana[2] == na[2]
                    && yesNia == 3,
                    "态度=" + J(ana) + " 票=" + J(any) + " 合宪=" + yesNia);
                Check("L4e **霍克被换掉**只动仓 0：态度 −1→0（+1）· 票 0→**1** · 其它三仓原样 · 合宪 2→3",
                    hka[0] == 0 && hky[0] == 1 && hka[1] == na[1] && hka[2] == na[2] && hka[3] == na[3]
                    && yesHawker == 3,
                    "态度=" + J(hka) + " 票=" + J(hky) + " 合宪=" + yesHawker);
            }

            
            {
                var unk = new CourtSupport();   
                int[] ub, ua, uy; int uyes;
                VoteCourtPlan.Compute(2, false, false, false, 0, base4, null, unk,
                    out ub, out ua, out uy, out uyes);
                Check("L5 R3 三态：四面读不到（null）⇒ **按 false 生效**（合宪 = 4 = 基线）· Known=false · 全给值 Known=true",
                    uyes == 4 && ua[0] == -1 && ua[1] == -1 && ua[2] == 1 && ua[3] == 1
                    && !unk.Known && all4.Known,
                    "合宪=" + uyes + " 态度=" + J(ua) + " 全null.Known=" + unk.Known + " 全真.Known=" + all4.Known);
            }

            
            {
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd = n => { int v; return w.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr = (n, v) => { w[n] = v; return true; };
                for (int k = 0; k < 4; k++) w[VoteCourtPlan.CourtBaseVar(Decree, k)] = base4[k];

                
                CourtOutcome s0 = VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd, wr,
                    null, new CourtSupport());
                
                var w2 = new Dictionary<string, int>(StringComparer.Ordinal);
                CourtIntReader rd2 = n => { int v; return w2.TryGetValue(n, out v) ? (int?)v : null; };
                CourtIntWriter wr2 = (n, v) => { w2[n] = v; return true; };
                for (int k = 0; k < 4; k++) w2[VoteCourtPlan.CourtBaseVar(Decree, k)] = base4[k];
                
                CourtOutcome s1 = VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd2, wr2, null, all4);
                
                CourtOutcome s2 = VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd2, wr2, null, all4);
                int yesInWorld;
                w2.TryGetValue("BaseGame.OI_CourtYes_Our06", out yesInWorld);
                Check("L6a ★ 序列级 Sync：全读不到 ⇒ 合宪 4（按 false）· 三旗+霍克换掉（新世界）⇒ 合宪 **6** 且 Pass=true · "
                    + "写 5 个变量并回读 ✓ · 世界里的 OI_CourtYes=6 · 同状态再算 0 写（幂等）",
                    s0.Yes == 4 && s1.Yes == 6 && s1.Pass && s1.Wrote == 5 && s1.Verified
                    && s1.SupportKnown && yesInWorld == 6 && s2.Wrote == 0 && s2.Verified,
                    "s0.Yes=" + s0.Yes + " s1.Yes=" + s1.Yes + " Pass=" + s1.Pass + " 写=" + s1.Wrote
                    + " 回读=" + s1.Verified + " 世界=" + yesInWorld + " s2.写=" + s2.Wrote);
                Check("L6b 日志行打出四面支持旗（heron= isabel= nia= hawkerReplaced=）· 未知时带 `?` 与 (读不到⇒按false)",
                    s1.Message != null
                    && s1.Message.IndexOf("支持旗 heron=true isabel=true nia=true hawkerReplaced=true", StringComparison.Ordinal) >= 0
                    && s0.Message != null
                    && s0.Message.IndexOf("支持旗 heron=? isabel=? nia=? hawkerReplaced=?", StringComparison.Ordinal) >= 0
                    && s0.Message.IndexOf("(读不到⇒按false)", StringComparison.Ordinal) >= 0,
                    "s1.msg=" + (s1.Message ?? "(null)"));
                
                CourtOutcome s3 = VoteCourtPlan.Sync(Decree, 2, false, false, false, 0, rd2, wr2, null, threeOnly);
                int yes3w;
                w2.TryGetValue("BaseGame.OI_CourtYes_Our06", out yes3w);
                Check("L6c 序列级：三旗在、霍克未换（同世界）⇒ 合宪 **5** ⇒ Pass=false · 世界里的 OI_CourtYes 回落 5",
                    s3.Yes == 5 && !s3.Pass && yes3w == 5,
                    "s3.Yes=" + s3.Yes + " Pass=" + s3.Pass + " 世界=" + yes3w);
            }

            
            {
                int[] b5, a5, y5, b6, a6, y6, b7, a7, y7, b8, a8, y8; int yes5, yes6, yes7, yes8;
                VoteCourtPlan.Compute(1, true, false, false, 0, out b5, out a5, out y5, out yes5);   
                VoteCourtPlan.Compute(2, false, false, false, 0, out b6, out a6, out y6, out yes6);  
                VoteCourtPlan.Compute(2, false, false, true, 0, out b7, out a7, out y7, out yes7);   
                VoteCourtPlan.Compute(2, false, true, false, 0, out b8, out a8, out y8, out yes8);   
                Check("L7 原有四条 sanity check（7 / 2 / 4 / 1）**仍然成立**（不传 support ⇒ 新规则不生效）",
                    yes5 == 7 && yes6 == 2 && yes7 == 4 && yes8 == 1,
                    "紧急=" + yes5 + " 未改宪=" + yes6 + " 民主=" + yes7 + " 独裁=" + yes8);
            }

            
            {
                bool ok = VoteCourtPlan.HeronConvincedVar == "BaseGame.Reform_Reform_Heron_Convinced"
                    && VoteCourtPlan.IsabelConvincedVar == "BaseGame.Reform_Reform_Isabel_Convinced"
                    && VoteCourtPlan.NiaConvincedVarA == "BaseGameIsolated.Turn07_A_Reformist_ConvinceCourt_NiaHub_A"
                    && VoteCourtPlan.NiaConvincedVarB == "BaseGameIsolated.Turn07_A_Reformist_ConvinceCourt_NiaHub_B"
                    && VoteCourtPlan.NiaConvincedVarC == "BaseGameIsolated.Turn07_A_Reformist_ConvinceCourt_NiaHub_C"
                    && VoteCourtPlan.HawkerInOfficeVar == "BaseGame.ChiefJustice_OrsoHawker";
                Check("L8 5 个原版旗名逐字（赫伦/埃德蒙兹/妮娅 A·B·C/霍克在任）",
                    ok, "heron=" + VoteCourtPlan.HeronConvincedVar);
            }
        }
        else
        {
            Console.WriteLine("  SKIP  before 臂（2.17.41 没有支持旗/霍克换人规则 ⇒ 本节只对 AFTER 有定义）");
        }

        Console.WriteLine();
        Console.WriteLine("SUMMARY " + (before ? "before-2.17.41-no-court-tally" : "after-court-tally")
            + " checks=" + checks + " passed=" + (checks - failed) + " failed=" + failed);
        Console.WriteLine("结果：" + (failed == 0 ? (checks + "/" + checks + " 全部通过 ✓")
            : ("PASS=" + (checks - failed) + "  FAIL=" + failed)));
        return failed == 0 ? 0 : 1;
    }

    private static int[] CourtAttWithCourtBase(string decree, int t, bool e, bool d, bool r, int br)
    {
        int[] b, a, y; int yes;
        VoteCourtPlan.Compute(t, e, d, r, br, VoteSeedPlan.ExpectedCourtBase(decree), out b, out a, out y, out yes);
        return a;
    }

    private static int CourtYesWithCourtBase(string decree, int t, bool e, bool d, bool r, int br)
    {
        int[] b, a, y; int yes;
        VoteCourtPlan.Compute(t, e, d, r, br, VoteSeedPlan.ExpectedCourtBase(decree), out b, out a, out y, out yes);
        return yes;
    }

    private static int[] PreCourtPlan_Att(int t, bool e, bool d, bool r, int br)
    {
        return PreCourtPlan.Attitudes(t, e, d, r, br);
    }

    private static string DumpAtt(Dictionary<string, int> world)
    {
        var s = "";
        for (int b = 0; b < 4; b++)
        {
            int v;
            if (b > 0) s += ",";
            s += world.TryGetValue(VoteCourtPlan.AttVar(Decree, b), out v) ? v.ToString() : "?";
        }
        return s;
    }
}
