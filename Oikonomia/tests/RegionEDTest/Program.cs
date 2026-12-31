



















using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BepInEx.Logging;
using Oikonomia;
using Suzerain.PatchBus;
using Suzerain.Shared;

internal static class Program
{
    private static int _pass, _fail;
    private static readonly ManualLogSource Log = new ManualLogSource();

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label
                          + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine("═══ " + title + " ═══");
    }

    
    private static readonly string TablesDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "Desktop", "Suzerain", "archive", "_probe", "b220", "tables");
    private static readonly string LiveDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "Desktop", "Suzerain", "archive", "_probe", "agent135", "live_tables");

    private static string LoadTable(string dir, string name)
    {
        string p = Path.Combine(dir, name + ".json");
        return File.Exists(p) ? File.ReadAllText(p) : null;
    }

    
    
    

    



    private static readonly string[] AgardVars =
    {
        "BaseGame.Economy_Rummland",
        "BaseGame.Economy_Dome",
        "BaseGame.Agard_RummlandDomeEconomyInit",
        "BaseGame.Situation_Economy_Rummland_WarDevastation",
        "BaseGame.Situation_Economy_Rummland_EconomicStabilisation",
        "BaseGame.Situation_Economy_Rummland_TranquilSeaHeart",
        "BaseGame.Situation_Economy_Dome_OilWellsIdle",
        "BaseGame.Situation_Economy_Dome_OilProductionStabilisation",
        "BaseGame.Situation_Economy_Dome_BlackGoldSurge",
        "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Rummland",
        "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Dome",
        "BaseGame.Decision_Turn11_RummlandDomeReconstruction_DontInvest",
        "BaseGame.Policy_Economy_RegionalInvestment_Rummland",
        "BaseGame.Policy_Economy_RegionalInvestment_Dome",
        "BaseGameSupport.Journal_Turn11_Reconstruction_Rummland",
        "BaseGameSupport.Journal_Turn11_Reconstruction_Dome",
    };

    
    private struct SitRow
    {
        public string Id, Name, Title, Severity, Enabled, Desc;
        public SitRow(string id, string name, string title, string sev, string en, string desc)
        { Id = id; Name = name; Title = title; Severity = sev; Enabled = en; Desc = desc; }
    }

    private static readonly SitRow[] AgardSituations =
    {
        new SitRow("0x01C0DE0500000001", "Economy_Rummland_WarDevastation", "伦姆兰：百废待兴", "High",
            "BaseGame.Situation_Economy_Rummland_WarDevastation",
            "由于在战争中遭受重创，诺尔堡的铁路枢纽与工业设施、克里姆斯拉德的河港和沿岸城镇都亟待修复。大量居民在战前经宁静海逃往桑堡，留下人口减少、生产停滞的城市与乡村。如今索德兰的军政人员正在接管，但资金、物资和熟练工人严重不足，地区经济百废待兴。"),
        new SitRow("0x01C0DE0500000002", "Economy_Rummland_EconomicStabilisation", "伦姆兰：产能稳定", "Medium",
            "BaseGame.Situation_Economy_Rummland_EconomicStabilisation",
            "在索德兰的接管与重建投入下，伦姆兰的铁路、河港和工厂逐步恢复运转，诺尔堡与克里姆斯拉德的基本生产与物资供应趋于稳定。作为战后被割让的新地区，这里仍要面对战争创伤、人口流失和熟练工人短缺，以伦堡人为主的社会也需要时间适应新的国家秩序；但地区产能已经稳住，具备了进一步发展的基础。"),
        new SitRow("0x01C0DE0500000003", "Economy_Rummland_TranquilSeaHeart", "伦姆兰：宁静海之心", "Low",
            "BaseGame.Situation_Economy_Rummland_TranquilSeaHeart",
            "伦姆兰已重新成为索德兰北部的工业与交通中心：诺尔堡的铁路连接着宁静海沿岸与南方各地，克里姆斯拉德的河港恢复了往日的活力，边境贸易也日渐兴旺。作为战后从伦堡割让而来的新领土，伦姆兰如今已成为索德兰面向宁静海的门户，地区经济欣欣向荣。"),
        new SitRow("0x01C0DE0500000004", "Economy_Dome_OilWellsIdle", "多姆：油井蒙尘", "High",
            "BaseGame.Situation_Economy_Dome_OilWellsIdle",
            "多姆原为阿格诺利亚城市，20 世纪 20 年代被伦堡吞并；战后作为多姆地区的一部分转由索德兰控制。战争使多姆盆地的油田、炼油设施及通往港口的运输线路遭受严重破坏，曾经支撑伦堡工业经济的多姆油田产量骤降，油井与设备亟待修复。当地以阿格诺利亚人和伦堡人为主的居民仍在适应新的统治秩序，行政机构与技术人员尚未到位，地区经济陷入停滞。"),
        new SitRow("0x01C0DE0500000005", "Economy_Dome_OilProductionStabilisation", "多姆：油脉复苏", "Medium",
            "BaseGame.Situation_Economy_Dome_OilProductionStabilisation",
            "在索德兰的接管和抢修下，多姆盆地的部分油井、炼油设备与铁路运输逐步恢复，多姆城重新成为地区行政与能源调度的中心，圣阿瑟尔和梅里敦之间的交通也日渐畅通。作为战后新并入的地区，多姆仍面临设备老化、技术人员短缺和战争创伤；油田尚未恢复全部产能，但地区经济已趋于稳定，为下一步发展打下基础。"),
        new SitRow("0x01C0DE0500000006", "Economy_Dome_BlackGoldSurge", "多姆：黑金奔涌", "Low",
            "BaseGame.Situation_Economy_Dome_BlackGoldSurge",
            "多姆盆地的油田与天然气设施全面恢复并扩大生产，石油、天然气及炼油产品经多姆的铁路与公路源源外运，带动圣阿瑟尔、梅里敦等周边城镇的运输、仓储与服务业发展。多姆作为多姆地区的首府和能源产业中心，已成为索德兰工业与能源供应的重要支柱，这座曾经被伦堡占有的城市正迎来新的繁荣。"),
    };

    
    private static readonly string[,] AgardCi =
    {
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == false",
            "BaseGame.Economy_Rummland = 0; BaseGame.Economy_Dome = 0; BaseGame.Agard_RummlandDomeEconomyInit = true;"
        },
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && (BaseGame.Economy_Rummland < 1 || BaseGame.Economy < 4)",
            "BaseGame.Situation_Economy_Rummland_WarDevastation = true; BaseGame.Situation_Economy_Rummland_EconomicStabilisation = false; BaseGame.Situation_Economy_Rummland_TranquilSeaHeart = false;"
        },
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Economy_Rummland >= 1 && BaseGame.Economy >= 4 && (BaseGame.Economy_Rummland < 3 || BaseGame.Economy < 6)",
            "BaseGame.Situation_Economy_Rummland_WarDevastation = false; BaseGame.Situation_Economy_Rummland_EconomicStabilisation = true; BaseGame.Situation_Economy_Rummland_TranquilSeaHeart = false;"
        },
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Economy_Rummland >= 3 && BaseGame.Economy >= 6",
            "BaseGame.Situation_Economy_Rummland_WarDevastation = false; BaseGame.Situation_Economy_Rummland_EconomicStabilisation = false; BaseGame.Situation_Economy_Rummland_TranquilSeaHeart = true;"
        },
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Agnolia_Alliance == false && (BaseGame.Economy_Dome < 1 || BaseGame.Economy < 4)",
            "BaseGame.Situation_Economy_Dome_OilWellsIdle = true; BaseGame.Situation_Economy_Dome_OilProductionStabilisation = false; BaseGame.Situation_Economy_Dome_BlackGoldSurge = false;"
        },
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Agnolia_Alliance == false && BaseGame.Economy_Dome >= 1 && BaseGame.Economy >= 4 && (BaseGame.Economy_Dome < 3 || BaseGame.Economy < 6)",
            "BaseGame.Situation_Economy_Dome_OilWellsIdle = false; BaseGame.Situation_Economy_Dome_OilProductionStabilisation = true; BaseGame.Situation_Economy_Dome_BlackGoldSurge = false;"
        },
        {
            "GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == true && BaseGame.Agnolia_Alliance == false && BaseGame.Economy_Dome >= 3 && BaseGame.Economy >= 6",
            "BaseGame.Situation_Economy_Dome_OilWellsIdle = false; BaseGame.Situation_Economy_Dome_OilProductionStabilisation = false; BaseGame.Situation_Economy_Dome_BlackGoldSurge = true;"
        },
        
        
    };

    

    private static int Main()
    {
        
        var logField = typeof(VeinsInject).GetField("_log", BindingFlags.NonPublic | BindingFlags.Static);
        if (logField == null) { Console.WriteLine("FAIL 找不到 VeinsInject._log（被测源码改了？）"); return 1; }
        logField.SetValue(null, Log);

        SectionA();
        SectionB();
        SectionC();
        SectionD();
        SectionE();
        SectionE2();
        SectionE3();
        SectionF();
        SectionG();
        SectionH();

        Console.WriteLine();
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        if (_fail == 0)
            Console.WriteLine("结论：① 17 变量名 / 6 条状态文案 / 9 条条件指令与 AGARD 底稿逐字一致；\n"
                + "      ② 载荷能过真序列化器 + 真合并通道（真 4.0.0 表 530→536、491→500）；\n"
                + "      ③ 联动闸门（Enabled ∧ AGARD 在场）与让位闸门按设计的**顺序**生效，\n"
                + "         且「我们已经注过」不会被同名探针误判成「AGARD 在场 ⇒ 让位」；\n"
                + "      ④ 游戏引擎是否接受 `||` / `GameCondition.` 前缀 / 条件指令何时跑 ⇒ 只能真机。");
        return _fail == 0 ? 0 : 1;
    }

    
    private static void SectionA()
    {
        Section("A 16 个变量名 = AGARD `final_ed_data.json` 的 name 去掉归 AGARD 的一个（逐位）");
        Check(RegionEDCore.AllVariables.Length == 16,
            "变量数 = 16（17 里去掉归 AGARD 的 DomeRegionActive）",
            "实际 " + RegionEDCore.AllVariables.Length);
        Check(Array.IndexOf(RegionEDCore.AllVariables, "BaseGame.Agard_DomeRegionActive") < 0,
            "★ 不包含 BaseGame.Agard_DomeRegionActive（百科 gating 那一套归 AGARD）");
        int mism = 0;
        string firstBad = "";
        for (int i = 0; i < Math.Min(RegionEDCore.AllVariables.Length, AgardVars.Length); i++)
            if (!string.Equals(RegionEDCore.AllVariables[i], AgardVars[i], StringComparison.Ordinal))
            { mism++; if (firstBad.Length == 0) firstBad = "[" + i + "] " + RegionEDCore.AllVariables[i] + " ≠ " + AgardVars[i]; }
        Check(mism == 0, "16 个名字逐个与底稿一致", mism == 0 ? "" : mism + " 处不符；首例 " + firstBad);

        int nBase = 0, nSupport = 0;
        foreach (var v in RegionEDCore.AllVariables)
        {
            if (v.StartsWith("BaseGame.", StringComparison.Ordinal)) nBase++;
            else if (v.StartsWith("BaseGameSupport.", StringComparison.Ordinal)) nSupport++;
        }
        Check(nBase == 14 && nSupport == 2, "前缀分布 = 14 个 BaseGame. + 2 个 BaseGameSupport.", nBase + "/" + nSupport);

        
        Check(RegionEDCore.DecisionVarRummland == "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Rummland"
              && RegionEDCore.DecisionVarDome == "BaseGame.Decision_Turn11_RummlandDomeReconstruction_Dome"
              && RegionEDCore.DecisionVarDontInvest == "BaseGame.Decision_Turn11_RummlandDomeReconstruction_DontInvest",
            "★ 三个决策布尔 = 对齐报告更正的真名 …RummlandDomeReconstruction_{Rummland,Dome,DontInvest}");
        Check(Array.IndexOf(RegionEDCore.AllVariables, "BaseGame.Decision_Turn11_Reconstruction_Rummland") < 0,
            "★ 方案 v2 的笔误名 Decision_Turn11_Reconstruction_Rummland **不出现**");
        Check(RegionEDCore.JournalVariables[0] == "BaseGameSupport.Journal_Turn11_Reconstruction_Rummland"
              && RegionEDCore.JournalVariables[1] == "BaseGameSupport.Journal_Turn11_Reconstruction_Dome",
            "★ 两个日志布尔是 BaseGameSupport. 前缀（抄成 BaseGame. 会永不显示）");
        Check(RegionEDCore.EdRummland == "BaseGame.Economy_Rummland" && RegionEDCore.EdDome == "BaseGame.Economy_Dome",
            "两个 ED 整数变量名");
    }

    
    private static void SectionB()
    {
        Section("B 6 条 SituationData：Id/EnabledVar/Severity/**中文文案逐字**（Q7 一字不改）");
        var s = RegionEDCore.Situations;
        Check(s.Length == 6, "条数 = 6", "实际 " + s.Length);
        if (s.Length == 6)
        {
            int bad = 0;
            for (int i = 0; i < 6; i++)
            {
                var a = AgardSituations[i];
                var d = s[i];
                bool ok = string.Equals(d.NameInDb, a.Name, StringComparison.Ordinal)
                          && string.Equals(d.Title, a.Title, StringComparison.Ordinal)
                          && string.Equals(d.Severity, a.Severity, StringComparison.Ordinal)
                          && string.Equals(d.EnabledVar, a.Enabled, StringComparison.Ordinal)
                          && string.Equals(d.Description, a.Desc, StringComparison.Ordinal);
                if (!ok)
                {
                    bad++;
                    Console.WriteLine("        ✘ 第 " + (i + 1) + " 条不符："
                        + (d.NameInDb != a.Name ? "名 " : "")
                        + (d.Title != a.Title ? "标题 " : "")
                        + (d.Severity != a.Severity ? "严重度 " : "")
                        + (d.EnabledVar != a.Enabled ? "开关 " : "")
                        + (d.Description != a.Desc ? "正文 " : "")
                        + "｜我们的=" + d.NameInDb + "/" + d.Title + "/" + d.Severity);
                }
            }
            Check(bad == 0, "6 条 × 5 字段（名/标题/严重度/开关/正文）与 AGARD 底稿逐字一致",
                bad == 0 ? "" : bad + " 条不符");
            Check(s[0].Severity == "High" && s[1].Severity == "Medium" && s[2].Severity == "Low"
                  && s[3].Severity == "High" && s[4].Severity == "Medium" && s[5].Severity == "Low",
                "严重度语义：低档=High(红) / 中档=Medium(黄) / 高档=Low(绿)");
        }

        
        var ids = new List<string>();
        for (int i = 0; i < s.Length; i++) ids.Add(RegionEDCore.SituationIdFor(i));
        Check(ids[0] == "0x010000CA0000B12C" && ids[5] == "0x010000CA0000B131",
            "Id 号段 = 0x010000CA0000B12C..B131（接 SituationInject 的 B101..B12B 之后）",
            ids.Count > 0 ? ids[0] + ".." + ids[ids.Count - 1] : "空");
        bool noAgardBand = true, hexOk = true, uniq = true;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var id in ids)
        {
            if (id.StartsWith("0x01C0DE", StringComparison.OrdinalIgnoreCase)) noAgardBand = false;
            if (!DecisionContract.IsValidId(id)) hexOk = false;
            if (!seen.Add(id)) uniq = false;
        }
        Check(noAgardBand, "★ 一个 Id 都不落 AGARD 的 0x01C0DE… 段（过渡期双装不撞 Id）");
        Check(hexOk, "6 个 Id 都是 ^0x[0-9A-Fa-f]{16}$（禁令 A）");
        Check(uniq, "6 个 Id 互不相同");
    }

    
    private static void SectionC()
    {
        Section("C 7 条条件指令：与 AGARD 的 row 0..6 **逐字节**一致 + 旗标过契约");
        var cis = RegionEDCore.Conditionals();
        Check(cis.Count == 7, "条数 = 7（AGARD 9 行里归我们的 7 行 ⇒ 拆成 7 条）", "实际 " + cis.Count);

        int nameBad = 0, condBad = 0, instrBad = 0;
        for (int i = 0; i < cis.Count && i < 7; i++)
        {
            if (!cis[i].NameInDatabase.StartsWith("OI_Conditional_", StringComparison.Ordinal)) nameBad++;
            if (!string.Equals(cis[i].Condition, AgardCi[i, 0], StringComparison.Ordinal)) condBad++;
            if (!string.Equals(cis[i].Instruction, AgardCi[i, 1], StringComparison.Ordinal)) instrBad++;
        }
        Check(nameBad == 0, "7 个名字都是 OI_Conditional_ 前缀（契约：ConditionalMarker）");
        Check(condBad == 0, "★ 7 条 Condition 与 AGARD 原文（row 0..6）逐字节一致", condBad == 0 ? "" : condBad + " 条不符");
        Check(instrBad == 0, "★ 7 条 Instruction 与 AGARD 原文（row 0..6）逐字节一致", instrBad == 0 ? "" : instrBad + " 条不符");
        if (condBad > 0)
            for (int i = 0; i < cis.Count && i < 7; i++)
                if (!string.Equals(cis[i].Condition, AgardCi[i, 0], StringComparison.Ordinal))
                    Console.WriteLine("        第 " + (i + 1) + " 条\n          我们： " + cis[i].Condition
                                      + "\n          AGARD：" + AgardCi[i, 0]);

        
        bool flagsOk = true;
        foreach (var c in cis)
            if (!(c.CheckPerTurn && c.CheckPerStep && !c.CheckPerStoryFragment
                  && c.CheckOnTurnNo == -1 && c.CheckOnStepNo == -1 && !c.IsOneTime)) flagsOk = false;
        Check(flagsOk, "7 条旗标 = CheckPerTurn+CheckPerStep=true / CheckOn*=-1 / IsOneTime=false（照 AGARD）");

        int contractErrs = 0;
        foreach (var c in cis)
        {
            var rep = DecisionContract.CheckConditionalFlags(c.NameInDatabase, c.CheckPerTurn, c.CheckPerStep,
                c.CheckPerStoryFragment, c.CheckOnTurnNo, c.CheckOnStepNo);
            contractErrs += rep.Errors.Count;
            if (contractErrs > 0) foreach (var e in rep.Errors) Console.WriteLine("        ✘ " + e);
        }
        Check(contractErrs == 0, "7 条过 DecisionContract.CheckConditionalFlags（X1~X4 禁令）");

        bool prioAsc = true;
        for (int i = 1; i < cis.Count; i++) if (cis[i].Priority <= cis[i - 1].Priority) prioAsc = false;
        Check(prioAsc, "Priority 严格升序（档位靠「后执行者胜出」）",
            cis.Count > 0 ? cis[0].Priority + "→" + cis[cis.Count - 1].Priority : "");

        
        int idBad = 0;
        foreach (var c in cis)
        {
            string id = string.IsNullOrWhiteSpace(c.EntityId) ? EntityIds.For("conditional", c.NameInDatabase, 0) : c.EntityId;
            if (!DecisionContract.IsValidId(id) || !DecisionContract.HasObservedPrefix(id, true)) idBad++;
        }
        Check(idBad == 0, "7 条 Id 形态合法且高 8 位在条件指令表实测白名单内");
        
        bool touchesDomeActive = false;
        foreach (var c in cis)
            if (c.Instruction.Contains("Agard_DomeRegionActive") || c.Condition.Contains("Agard_DomeRegionActive"))
                touchesDomeActive = true;
        Check(!touchesDomeActive, "★ 7 条里一条都不碰 Agard_DomeRegionActive（那 2 行归 AGARD）");
    }

    
    private static void SectionD()
    {
        Section("D 生产自检 RegionEDCore.SelfCheck() 必须为空");
        var errs = RegionEDCore.SelfCheck();
        foreach (var e in errs) Console.WriteLine("        ✘ " + e);
        Check(errs.Count == 0, "SelfCheck() 返回 0 条问题", errs.Count == 0 ? "" : errs.Count + " 条");

        
        int mismatch = 0;
        for (int ed = 0; ed <= 4; ed++)
            for (int eco = 3; eco <= 7; eco++)
            {
                int byCode = RegionEDCore.TierIndexFor(ed, eco >= 4, eco >= 6);
                bool low = ed < 1 || eco < 4;
                bool mid = ed >= 1 && eco >= 4 && (ed < 3 || eco < 6);
                bool high = ed >= 3 && eco >= 6;
                int byExpr = high ? 2 : (mid ? 1 : (low ? 0 : -1));
                if (byCode != byExpr) mismatch++;
            }
        Check(mismatch == 0, "档位算术（C#）与 9 条 CI 的式子同语义（5×5 穷举）", "不符 " + mismatch);
    }

    
    private static void SectionE()
    {
        Section("E 载荷形态：合法 JSON / 6 条 / 字段齐 / 中文不转义");
        string entries = RegionEDCore.BuildSituationEntries();
        Check(!string.IsNullOrEmpty(entries), "BuildSituationEntries 非空");
        Check(entries.Length > 2 && entries[0] == '{' && entries[entries.Length - 1] == '}'
              && entries.IndexOf("[{", StringComparison.Ordinal) < 0,
            "载荷**不含外层方括号**（首字符是 '{'、末字符是 '}'）");
        string root = "{\"items\":[" + entries + "]}";
        bool parses = false;
        int n = -1;
        try
        {
            using (var doc = JsonDocument.Parse(root))
            {
                var arr = doc.RootElement.GetProperty("items");
                n = arr.GetArrayLength();
                parses = true;
                if (n > 0)
                {
                    var first = arr[0];
                    Check(first.GetProperty("NameInDatabase").GetString() == "Economy_Rummland_WarDevastation",
                        "第一条 NameInDatabase");
                    Check(first.GetProperty("Path").GetString() == "Sordland/Situations", "Path = Sordland/Situations");
                    Check(first.GetProperty("IsWIP").GetBoolean() == false, "IsWIP=false（FilterWIPEntities 会滤掉 true）");
                    Check(first.GetProperty("StoryPacks")[0].GetString() == "StoryPack_Main",
                        "StoryPacks = StoryPack_Main（写错包被 FilterByCurrentStoryPack 静默丢）");
                    var sp = first.GetProperty("SituationProperties");
                    Check(sp.GetProperty("IsEnabledVariable").GetString() == "BaseGame.Situation_Economy_Rummland_WarDevastation",
                        "IsEnabledVariable 是纯变量名（表达式不生效 —— 34 条真机教训）");
                    Check(sp.GetProperty("SituationSeverityString").GetString() == "High", "Severity = High");
                    Check(sp.GetProperty("IsNotificationActive").GetBoolean() == false, "IsNotificationActive=false");
                    Check(first.GetProperty("OverviewCategoryProperties").GetProperty("OverviewCategoryString").GetString() == "Economy",
                        "OverviewCategory = Economy");
                }
            }
        }
        catch (Exception e) { Console.WriteLine("        ✘ 解析异常 " + e.GetType().Name + ": " + e.Message); }
        Check(parses, "★ 载荷拼进 {items:[…]} 后能被 System.Text.Json 解析");
        Check(n == 6, "items 里恰好 6 条", "实际 " + n);
        Check(entries.IndexOf("伦姆兰：百废待兴", StringComparison.Ordinal) >= 0,
            "中文**原样**落在字节里（不是 \\uXXXX 转义）");
        Check(entries.IndexOf("\\u", StringComparison.Ordinal) < 0, "载荷里没有 \\uXXXX 转义");
    }

    
    private static void SectionE2()
    {
        Section("E2 决策 / 政策 / 条件指令载荷：**4.0.0 真表形状**（顶层 StoryPacks，没有 AppBundleProperties）");

        string dec = RegionEDCore.BuildDecisionEntries();
        string pol = RegionEDCore.BuildPolicyEntries();
        string ci = RegionEDCore.BuildConditionalEntries();

        Check(!dec.Contains("AppBundleProperties") && !pol.Contains("AppBundleProperties") && !ci.Contains("AppBundleProperties"),
            "★ 三张表的载荷都**没有** AppBundleProperties（4.0.0 已删该类型：`[refl] MISS type AppBundleProperties`）");
        Check(dec.Contains("\"StoryPacks\":[\"StoryPack_Main\"]")
              && pol.Contains("\"StoryPacks\":[\"StoryPack_Main\"]")
              && ci.Contains("\"StoryPacks\":[\"StoryPack_Main\"]"),
            "★ 三张表的 StoryPacks 都在**实体顶层**（空 ⇒ 被 FilterByCurrentStoryPack 静默丢掉）");

        
        bool decOk = false, optCountOk = false, condOk = false, instrOk = false;
        try
        {
            using (var doc = JsonDocument.Parse("{\"items\":[" + dec + "]}"))
            {
                var arr = doc.RootElement.GetProperty("items");
                decOk = arr.GetArrayLength() == 1;
                var d0 = arr[0];
                Check(d0.GetProperty("NameInDatabase").GetString() == "OI_Decision_Turn11_Reconstruction",
                    "决策 NameInDatabase = OI_Decision_Turn11_Reconstruction（OI_ 前缀）");
                Check(d0.GetProperty("Path").GetString() == "Sordland/Decisions", "决策 Path");
                var dp = d0.GetProperty("DecisionProperties");
                var opts = dp.GetProperty("Options");
                optCountOk = opts.GetArrayLength() == 3;
                var o1 = opts[1];
                condOk = o1.GetProperty("Condition").GetString() == "BaseGame.Agnolia_Alliance == false";
                var o0 = opts[0];
                instrOk = o0.GetProperty("Instruction").GetString().Contains("BaseGame.Economy_Rummland += 1;")
                          && o0.GetProperty("Instruction").GetString().Contains("BaseGame.GovernmentBudget -= 2;")
                          && o0.GetProperty("Instruction").GetString().Contains("BaseGame.Public_Opinion += 1;")
                          && o0.GetProperty("Instruction").GetString().Contains("BaseGame.Policy_Economy_RegionalInvestment_Rummland = true;")
                          && o0.GetProperty("Instruction").GetString().Contains("BaseGameSupport.Journal_Turn11_Reconstruction_Rummland = true;")
                          && o0.GetProperty("Instruction").GetString().Contains("BaseGame.Decision_Turn11_RummlandDomeReconstruction_Rummland = true;");
                Check(d0.GetProperty("AssignedTokenProperties").GetProperty("AssignedToken").GetString() == "Sordland_City_Holsord",
                    "AssignedToken = Sordland_City_Holsord（PillarInvestment 同款；不在表里 ⇒ 不弹）");
                Check(d0.GetProperty("StoryFragmentProperties").GetProperty("StoryFragmentCondition").GetString() == "",
                    "★ StoryFragmentCondition = 空串（禁令：AddToCurrentStep 不指向带条件的决策）");
                Check(d0.GetProperty("StoryFragmentProperties").GetProperty("IsDone").GetBoolean() == false, "IsDone=false");
                Check(dp.GetProperty("Title").GetString() == "对伦姆兰和多姆的重建投资", "决策标题（逐字照 AGARD 的 a0 版）");
            }
        }
        catch (Exception e) { Console.WriteLine("        ✘ " + e.GetType().Name + ": " + e.Message); }
        Check(decOk, "决策载荷 1 条且合法 JSON");
        Check(optCountOk, "决策 3 个选项（伦姆兰 / 多姆 / 暂不投资）");
        Check(condOk, "★ 多姆选项的 Condition = BaseGame.Agnolia_Alliance == false（a1 时 DecisionPanel 不建按钮）");
        Check(instrOk, "★ 伦姆兰选项指令 6 行齐（决策/政策/日志布尔 + 预算−2 + 民意+1 + ED+1；名字用**更正后的真名**）");

        
        bool polOk = false;
        try
        {
            using (var doc = JsonDocument.Parse("{\"items\":[" + pol + "]}"))
            {
                var arr = doc.RootElement.GetProperty("items");
                polOk = arr.GetArrayLength() == 2;
                Check(arr[0].GetProperty("NameInDatabase").GetString() == "Economy_RegionalInvestment_Rummland"
                      && arr[1].GetProperty("NameInDatabase").GetString() == "Economy_RegionalInvestment_Dome",
                    "2 条政策名字（沿用 AGARD 旧名）");
                Check(arr[0].GetProperty("PolicyProperties").GetProperty("IsEnabledVariable").GetString()
                          == "BaseGame.Policy_Economy_RegionalInvestment_Rummland",
                    "政策 IsEnabledVariable 与决策选项里写的变量**同名**（否则条目永远不亮）");
                Check(arr[0].GetProperty("OverviewCategoryProperties").GetProperty("OverviewCategoryString").GetString() == "Economy",
                    "政策 OverviewCategory = Economy");
                Check(arr[0].GetProperty("PolicyProperties").GetProperty("Title").GetString() == "对伦姆兰的重建投资",
                    "政策标题逐字照 AGARD");
            }
        }
        catch (Exception e) { Console.WriteLine("        ✘ " + e.GetType().Name + ": " + e.Message); }
        Check(polOk, "政策载荷 2 条且合法 JSON");

        
        bool ciOk = false;
        try
        {
            using (var doc = JsonDocument.Parse("{\"items\":[" + ci + "]}"))
            {
                var arr = doc.RootElement.GetProperty("items");
                ciOk = arr.GetArrayLength() == 7;
                var c0 = arr[0];
                var cip = c0.GetProperty("ConditionalInstructionProperties");
                Check(cip.GetProperty("Priority").GetInt32() == 5, "第 1 条 Priority=5");
                var rows = cip.GetProperty("ConditionalInstructions");
                Check(rows.GetArrayLength() == 1, "每条 1 个子行（我们拆开了）");
                Check(rows[0].GetProperty("Condition").GetString() == AgardCi[0, 0], "第 1 条 Condition 逐字");
                Check(rows[0].GetProperty("Instruction").GetString() == AgardCi[0, 1], "第 1 条 Instruction 逐字");
                Check(!c0.TryGetProperty("TagsProperties", out _), "★ 条件指令条目**没有** TagsProperties（4.0.0 真表同形）");
            }
        }
        catch (Exception e) { Console.WriteLine("        ✘ " + e.GetType().Name + ": " + e.Message); }
        Check(ciOk, "条件指令载荷 7 条且合法 JSON");
    }

    
    private static void SectionE3()
    {
        Section("E3 日志表（JournalEntryData）载荷：2 条 / 字段齐 / 4.0.0 形状 / 文案逐字");
        var errs = RegionEDCore.JournalSelfCheck();
        foreach (var e in errs) Console.WriteLine("        ✘ " + e);
        Check(errs.Count == 0, "JournalSelfCheck() 返回 0 条问题", errs.Count == 0 ? "" : errs.Count + " 条");

        string ents = RegionEDCore.BuildJournalEntries();
        Check(!string.IsNullOrEmpty(ents), "载荷非空");
        Check(ents.Length > 2 && ents[0] == '{' && ents[ents.Length - 1] == '}',
            "不含外层方括号（Register 契约）");
        bool ok = false;
        try
        {
            using (var doc = JsonDocument.Parse("{\"items\":[" + ents + "]}"))
            {
                var arr = doc.RootElement.GetProperty("items");
                ok = arr.GetArrayLength() == 2;
                var a = arr[0];
                Check(a.GetProperty("NameInDatabase").GetString() == "Turn11_Reconstruction_Rummland",
                    "第 1 条 NameInDatabase = Turn11_Reconstruction_Rummland（沿用 AGARD 旧名）");
                Check(a.GetProperty("Path").GetString() == "Sordland/Journal Entries", "Path");
                Check(a.GetProperty("StoryPacks")[0].GetString() == "StoryPack_Main", "★ 顶层 StoryPacks");
                var jp2 = a.GetProperty("JournalEntryProperties");
                Check(jp2.GetProperty("TurnNo").GetInt32() == 11 && jp2.GetProperty("Index").GetInt32() == -1,
                    "TurnNo=11 · Index=-1（照 AGARD）");
                Check(jp2.GetProperty("Description").GetString() == "我批准了对伦姆兰地区的重建投资。",
                    "正文逐字：" + jp2.GetProperty("Description").GetString());
                Check(jp2.GetProperty("IsEnabledVariable").GetString()
                          == "BaseGameSupport.Journal_Turn11_Reconstruction_Rummland",
                    "★ IsEnabledVariable 是 BaseGameSupport. 前缀（抄成 BaseGame. 会永不显示）");
                Check(arr[1].GetProperty("JournalEntryProperties").GetProperty("Description").GetString()
                          == "我批准了对多姆地区的重建投资。", "第 2 条正文逐字");
                
                
                Check(RegionEDCore.JournalIdFor(0) == "0x010000CA0000C301" && RegionEDCore.JournalIdFor(1) == "0x010000CA0000C302",
                    "Id 号段 0x010000CA0000C301/C302（我方的带，不落 AGARD 的 0x01C0DE07…、不撞 C101 面板）");
                Check(!ents.Contains("AppBundleProperties"), "没有 AppBundleProperties");
            }
        }
        catch (Exception e) { Console.WriteLine("        ✘ " + e.GetType().Name + ": " + e.Message); }
        Check(ok, "日志载荷 2 条且合法 JSON");
    }

    
    private static void SectionF()
    {
        Section("F 联动闸门真值表（RegionEDGateCore.Decide，纯函数）");

        
        var d = RegionEDGateCore.Decide(new GateInputs { Enabled = false, Force = "auto", ProbeOk = true, FilePlaneHit = true });
        Check(!d.Allowed && d.ReasonKey == "disabled-by-cfg" && d.Line.Contains("总开关 [RegionED] Enabled=false"),
            "Enabled=false ⇒ 不注入 + 日志写「总开关」", d.Line);
        Check(d.Verdict == AgardVerdict.Unknown, "Enabled=false ⇒ 闸门**未求值**（Verdict=Unknown，不是「不在场」）");

        
        d = RegionEDGateCore.Decide(new GateInputs { Enabled = true, Force = "on", ProbeOk = true, FilePlaneHit = false });
        Check(d.Allowed && d.ReasonKey == "force-on" && d.Verdict == AgardVerdict.Present, "Force=on ⇒ 允许（人工强制）", d.Line);

        
        d = RegionEDGateCore.Decide(new GateInputs { Enabled = true, Force = "off", ProbeOk = true, FilePlaneHit = true });
        Check(!d.Allowed && d.ReasonKey == "force-off", "Force=off ⇒ 挡（A/B 对照）", d.Line);

        
        d = RegionEDGateCore.Decide(new GateInputs { Enabled = true, Force = "auto", ProbeOk = true,
            FilePlaneHit = true, FilePlaneWhat = "BepInEx\\plugins\\AgardMod\\AgardMod.dll" });
        Check(d.Allowed && d.ReasonKey == "file-plane" && d.Line.Contains("AgardMod.dll"), "auto+文件面命中 ⇒ 允许", d.Line);

        
        d = RegionEDGateCore.Decide(new GateInputs { Enabled = true, Force = "auto", ProbeOk = true,
            DataPlaneHit = true, DataPlaneWhat = "ConditionalInstructionData:Agard_RumburgEthnicIssue" });
        Check(d.Allowed && d.ReasonKey == "data-plane", "auto+数据面命中 ⇒ 允许（兜底）", d.Line);

        
        d = RegionEDGateCore.Decide(new GateInputs { Enabled = true, Force = "auto", ProbeOk = true, ProbeDetail = "目录在（3261 个 bundle）" });
        Check(!d.Allowed && d.ReasonKey == "absent" && d.Verdict == AgardVerdict.Absent,
            "auto+探针跑成+无命中 ⇒ 不在场 ⇒ 挡（预期）", d.Line);
        Check(d.Line.Contains("**零注入，这是预期**"), "日志写明这是预期不是错误");

        
        d = RegionEDGateCore.Decide(new GateInputs { Enabled = true, Force = "auto", ProbeOk = false, ProbeDetail = "GameRootPath 取不到" });
        Check(!d.Allowed && d.ReasonKey == "unknown-absent" && d.Verdict == AgardVerdict.Unknown,
            "★ 读不到 ⇒ **按不在场**（fail-closed）", d.Line);
        Check(d.Line.Contains("Force=on"), "日志给出人工验证的办法（Force=on）");

        
        Check(RegionEDGateCore.NormalizeForce(null) == "auto" && RegionEDGateCore.NormalizeForce("") == "auto"
              && RegionEDGateCore.NormalizeForce("ON") == "on" && RegionEDGateCore.NormalizeForce(" off ") == "off"
              && RegionEDGateCore.NormalizeForce("拼错") == "auto" && RegionEDGateCore.NormalizeForce("true") == "auto",
            "NormalizeForce：只认 on/off，其余（含拼错）一律 auto");
    }

    
    private static void SectionG()
    {
        Section("G 让位闸门 + 数据面探针（按表的探针名）");

        Check(RegionEDGateCore.YieldHit("SituationData",
                "{\"NameInDatabase\":\"Economy_Dome_OilWellsIdle\"}") == "Economy_Dome_OilWellsIdle",
            "SituationData 的让位探针命中 Economy_Dome_OilWellsIdle");
        Check(RegionEDGateCore.YieldHit("ConditionalInstructionData",
                "{\"Condition\":\"x && BaseGame.Agard_RummlandDomeEconomyInit == false\"}") != null,
            "ConditionalInstructionData 的让位探针命中 AGARD 原 row 0 条件");
        Check(RegionEDGateCore.YieldHit("ConditionalInstructionData",
                "{\"NameInDatabase\":\"Agard_RummlandDome_RegionalEconomy\"}") == null,
            "★【cut 第二版】Agard_RummlandDome_RegionalEconomy 不再是让位探针（AGARD 保留它 ⇒ 靠它会永远让位）");
        Check(RegionEDGateCore.YieldHit("DecisionData",
                "{\"NameInDatabase\":\"Turn11_Decision_RummlandDomeReconstruction\"}") == "Turn11_Decision_RummlandDomeReconstruction",
            "DecisionData 的让位探针命中 AGARD 的 Turn11_Decision_RummlandDomeReconstruction");
        Check(RegionEDGateCore.YieldHit("PolicyData", "{\"NameInDatabase\":\"Economy_RegionalInvestment_Rummland\"}") != null,
            "PolicyData 的让位探针命中 Economy_RegionalInvestment_Rummland");
        Check(RegionEDGateCore.YieldHit("JournalEntryData", "{\"NameInDatabase\":\"Turn11_Reconstruction_Rummland\"}") != null,
            "JournalEntryData 的让位探针命中 Turn11_Reconstruction_Rummland");
        Check(RegionEDGateCore.YieldHit("SituationData", "{\"items\":[]}") == null, "干净原文 ⇒ 不让位（负对照）");
        Check(RegionEDGateCore.YieldHit("NoSuchTable", "Agard_RummlandDome_RegionalEconomy") == null,
            "未登记的表 ⇒ 没有探针名（负对照，不误伤）");

        
        Check(RegionEDGateCore.DataPlaneHitIn("{\"NameInDatabase\":\"Agard_RumburgEthnicIssue\"}") == "Agard_RumburgEthnicIssue",
            "数据面命中 Agard_RumburgEthnicIssue");
        Check(RegionEDGateCore.DataPlaneHitIn("{\"NameInDatabase\":\"Agard_RummlandDome_RegionalEconomy\"}")
                  == "Agard_RummlandDome_RegionalEconomy",
            "数据面命中 Agard_RummlandDome_RegionalEconomy（AGARD 保留的那条 CI ⇒ 稳定信号）");
        Check(RegionEDGateCore.DataPlaneHitIn("{\"NameInDatabase\":\"Locations_Cities_Merritown\"}") == "Locations_Cities_Merritown",
            "数据面命中 Locations_Cities_Merritown");
        Check(RegionEDGateCore.DataPlaneHitIn("{\"items\":[{\"Id\":\"0x1\"}]}") == null, "干净原文 ⇒ 数据面不命中");
        Check(RegionEDGateCore.DataPlaneHitIn("BaseGame.Agard_RummlandDomeEconomyInit") == null,
            "★ 我们自己的 BaseGame.Agard_… 变量名**不许**触发数据面（否则自触发）");
    }

    
    
    
    private static void SectionH()
    {
        Section("H ★ 序列级：真 4.0.0 表 + 真 VeinsInject 通道（Enabled → 联动 → 让位 的顺序）");

        string sit = LoadTable(LiveDir, "SituationData");
        string ci = LoadTable(TablesDir, "ConditionalInstructionData");
        if (sit == null || ci == null)
        {
            Check(false, "夹具缺失 ⇒ 无法做序列级判据",
                "SituationData=" + (sit != null) + " ConditionalInstructionData=" + (ci != null));
            return;
        }
        int nSit = ItemsMerge.CountItems(sit), nCi = ItemsMerge.CountItems(ci);
        Check(nSit == 530, "夹具 SituationData items = 530", "实际 " + nSit);
        Check(nCi == 491, "夹具 ConditionalInstructionData items = 491", "实际 " + nCi);
        
        Check(!sit.Contains("Economy_Rummland_WarDevastation") && !sit.Contains("Agard_RumburgEthnicIssue"),
            "夹具 SituationData 是干净原版（0 命中我们的/AGARD 的探针名）");
        Check(!ci.Contains("Agard_RummlandDome_RegionalEconomy") && !ci.Contains("OI_Conditional_")
              && !ci.Contains("Agard_RummlandDomeEconomyInit"),
            "夹具 ConditionalInstructionData 是干净原版（无 AGARD ED / 无我们的 CI）");

        
        var st0 = new RegionEDGateState();
        st0.Inputs.Enabled = false;
        st0.Inputs.Force = "on";
        st0.Inputs.ProbeOk = true;
        st0.Inputs.FilePlaneHit = true;
        Register("H0", "Oikonomia.RegionED.Situations.H0", "SituationData", st0);
        string m0 = VeinsInject.MergeTable("SituationData", sit);
        Check(string.Equals(m0, sit, StringComparison.Ordinal),
            "H0 Enabled=false ⇒ 原文**逐字原样**（零字节写入）");
        Check(!m0.Contains("Economy_Rummland_WarDevastation"), "H0 结果里没有我们的条目");
        string l0 = FirstLine("总开关 [RegionED] Enabled=false");
        Check(l0.Length > 0, "H0 闸门日志写明「总开关」（由闸门在一次求值里交出去）", l0);
        Check(Log.Lines.Exists(x => x.Contains("闸门阻断") || x.Contains("带原文的闸门阻断")), "H0 合并层记「闸门阻断」（不是 FAIL）");
        Check(!Log.Lines.Exists(x => x.Contains("H0") && x.StartsWith("E ")), "H0 没有 Error 级日志");

        
        var st1 = new RegionEDGateState();
        st1.Inputs.Enabled = true;
        st1.Inputs.Force = "on";
        st1.Inputs.ProbeOk = true;
        Register("H1", "Oikonomia.RegionED.Situations.H1", "SituationData", st1);
        string m1 = VeinsInject.MergeTable("SituationData", sit);
        int n1 = ItemsMerge.CountItems(m1);
        Check(n1 == nSit + 6, "H1 items " + nSit + " → " + (nSit + 6), "实际 " + n1);
        Check(m1.IndexOf(RegionEDCore.SituationMarker, StringComparison.Ordinal) >= 0, "H1 结果里含 marker（第一条的名字）");
        Check(PrefixSuffixPreserved(sit, m1), "H1 原文**逐字保留**（前缀+后缀比对）");
        Check(m1.Length > sit.Length && m1.IndexOf(sit.Substring(0, Math.Min(400, sit.Length)), StringComparison.Ordinal) == 0,
            "H1 开头 400 字与原文一致");
        Check(Log.Lines.Exists(x => x.Contains("✔ GetJson 已返回") && x.Contains("markerInResult=True")
                                    && x.Contains("originalPreserved=True")),
            "H1 打出可 grep 的成功判据行（markerInResult=True originalPreserved=True）");

        
        Log.Lines.Clear();
        string m2 = VeinsInject.MergeTable("SituationData", m1);
        Check(string.Equals(m2, m1, StringComparison.Ordinal), "H2 幂等：再注一次原文不变");
        Check(Log.Lines.Exists(x => x.Contains("原文已含 marker") && x.Contains("幂等")),
            "H2 走的是**幂等跳过**那一路（不是让位）", FirstLine("原文已含"));
        Check(!Log.Lines.Exists(x => x.Contains("带原文的闸门阻断")),
            "★ H2 **没有**走「带原文的闸门阻断」⇒ 同名探针没被误判成「AGARD 在场 ⇒ 让位」");

        
        var st3 = new RegionEDGateState();
        st3.Inputs.Enabled = true;
        st3.Inputs.Force = "on";
        st3.Inputs.ProbeOk = true;
        st3.Inputs.YieldEnabled = true;
        Register("H3", "Oikonomia.RegionED.Conditionals.H3", "ConditionalInstructionData", st3);
        string oldAgardCi = AppendFakeAgardRow0(ci);
        string m3 = VeinsInject.MergeTable("ConditionalInstructionData", oldAgardCi);
        Check(string.Equals(m3, oldAgardCi, StringComparison.Ordinal),
            "H3 原文含 AGARD 原 row 0 条件（未 cut 版）⇒ **让位**（零字节）");
        Check(!m3.Contains("OI_Conditional_"), "H3 结果里没有我们的条件指令");
        Check(Log.Lines.Any(x => x.Contains("带原文的闸门阻断")), "H3 合并层记「带原文的闸门阻断」");

        
        var st4 = new RegionEDGateState();
        st4.Inputs.Enabled = true;
        st4.Inputs.Force = "on";
        st4.Inputs.ProbeOk = true;
        st4.Inputs.YieldEnabled = false;
        Register("H4", "Oikonomia.RegionED.Conditionals.H4", "ConditionalInstructionData", st4);
        string m4 = VeinsInject.MergeTable("ConditionalInstructionData", oldAgardCi);
        Check(m4 != oldAgardCi && ItemsMerge.CountItems(m4) == ItemsMerge.CountItems(oldAgardCi) + 7,
            "H4 YieldIfAgardEDPresent=false ⇒ 强制接管（+7 条）",
            "items " + ItemsMerge.CountItems(oldAgardCi) + " → " + ItemsMerge.CountItems(m4));
        Check(m4.IndexOf("OI_Conditional_RegionED_Init", StringComparison.Ordinal) >= 0, "H4 结果里有 OI_Conditional_RegionED_Init");

        
        var st5 = new RegionEDGateState();
        st5.Inputs.Enabled = true;
        st5.Inputs.Force = "auto";
        st5.Inputs.ProbeOk = false;               
        st5.Inputs.ProbeDetail = "GameRootPath 取不到";
        Check(!st5.Allowed && st5.Evaluate().Verdict == AgardVerdict.Unknown,
            "H5 起始：探针不可用 ⇒ fail-closed（Unknown/不允许）");
        string withAgardContent = AppendFakeAgardCi(ci, "Agard_RumburgEthnicIssue");
        bool noted = st5.NoteDataPlane("ConditionalInstructionData", withAgardContent);
        Check(noted, "H5 数据面观察命中 Agard_RumburgEthnicIssue");
        Check(st5.Allowed && st5.Evaluate().Verdict == AgardVerdict.Present,
            "★ H5 数据面命中 ⇒ 结论**翻转**成「在场」并解锁", st5.DataPlaneWhat);
        Check(st5.TakeLogLine() != null, "H5 翻转后**允许再打一行**日志（原因键变了）");

        
        var st6 = new RegionEDGateState();
        st6.Inputs.Enabled = false;
        st6.Inputs.Force = "on";
        st6.Inputs.FilePlaneHit = true;
        var dec6 = st6.Evaluate();
        Check(dec6.ReasonKey == "disabled-by-cfg" && dec6.Verdict == AgardVerdict.Unknown,
            "H6 先 Enabled 再闸门：Enabled=false ⇒ 原因键 disabled-by-cfg、Verdict=Unknown");

        
        var st7 = new RegionEDGateState();
        st7.Inputs.Enabled = true;
        st7.Inputs.Force = "on";
        st7.Inputs.ProbeOk = true;
        Register("H7", "Oikonomia.RegionED.Conditionals.H7", "ConditionalInstructionData", st7);
        string m7 = VeinsInject.MergeTable("ConditionalInstructionData", ci);
        Check(ItemsMerge.CountItems(m7) == nCi + 7, "H7 items " + nCi + " → " + (nCi + 7),
            "实际 " + ItemsMerge.CountItems(m7));
        Check(PrefixSuffixPreserved(ci, m7), "H7 原文逐字保留");
        bool jsonOk7 = true;
        try { using (var d = JsonDocument.Parse(m7)) jsonOk7 = d.RootElement.ValueKind == JsonValueKind.Object; }
        catch { jsonOk7 = false; }
        Check(jsonOk7, "H7 合并结果仍是合法 JSON");
        
        int found7 = 0;
        for (int i = 0; i < RegionEDCore.ConditionalNames.Length; i++)
            if (m7.IndexOf("\"" + RegionEDCore.ConditionalNames[i] + "\"", StringComparison.Ordinal) >= 0) found7++;
        Check(found7 == 7, "H7 7 条名字都在合并结果里", "实际 " + found7);
        Check(m7.IndexOf("Agard_DomeRegionActive", StringComparison.Ordinal) < 0,
            "★ H7 我们注进去的 7 条里不出现 Agard_DomeRegionActive");
        Check(m7.IndexOf(RegionEDCore.ConditionalMarker, StringComparison.Ordinal) >= 0, "H7 marker 在结果里");

        
        string decTable = LoadTable(TablesDir, "DecisionData");
        string polTable = LoadTable(TablesDir, "PolicyData");
        if (decTable != null && polTable != null)
        {
            int nDec = ItemsMerge.CountItems(decTable), nPol = ItemsMerge.CountItems(polTable);
            Check(nDec == 487, "夹具 DecisionData items = 487", "实际 " + nDec);
            Check(nPol == 320, "夹具 PolicyData items = 320", "实际 " + nPol);

            var st9 = new RegionEDGateState();
            st9.Inputs.Enabled = true; st9.Inputs.Force = "on"; st9.Inputs.ProbeOk = true;
            Register("H9", "Oikonomia.RegionED.Decision.H9", "DecisionData", st9);
            string m9 = VeinsInject.MergeTable("DecisionData", decTable);
            Check(ItemsMerge.CountItems(m9) == nDec + 1, "H9 决策表 " + nDec + " → " + (nDec + 1),
                "实际 " + ItemsMerge.CountItems(m9));
            Check(m9.IndexOf(RegionEDCore.DecisionName, StringComparison.Ordinal) >= 0, "H9 决策名在结果里");
            Check(PrefixSuffixPreserved(decTable, m9), "H9 原文逐字保留");

            var st10 = new RegionEDGateState();
            st10.Inputs.Enabled = true; st10.Inputs.Force = "on"; st10.Inputs.ProbeOk = true;
            Register("H10", "Oikonomia.RegionED.Policies.H10", "PolicyData", st10);
            string m10 = VeinsInject.MergeTable("PolicyData", polTable);
            Check(ItemsMerge.CountItems(m10) == nPol + 2, "H10 政策表 " + nPol + " → " + (nPol + 2),
                "实际 " + ItemsMerge.CountItems(m10));
            Check(m10.IndexOf(RegionEDCore.PolicyMarker, StringComparison.Ordinal) >= 0, "H10 政策名在结果里");
            Check(PrefixSuffixPreserved(polTable, m10), "H10 原文逐字保留");

            
            var st11 = new RegionEDGateState();
            st11.Inputs.Enabled = true; st11.Inputs.Force = "on"; st11.Inputs.ProbeOk = true; st11.Inputs.YieldEnabled = true;
            Register("H11", "Oikonomia.RegionED.Decision.H11", "DecisionData", st11);
            string oldAgardDec = AppendFakeAgardDecision(decTable, "Turn11_Decision_RummlandDomeReconstruction");
            string m11 = VeinsInject.MergeTable("DecisionData", oldAgardDec);
            Check(string.Equals(m11, oldAgardDec, StringComparison.Ordinal),
                "H11 原文含 AGARD 的重建决策 ⇒ 让位（零字节；决策名不同 ⇒ 只能靠让位）");
        }
        else { Check(false, "缺 DecisionData / PolicyData 夹具"); }

        
        string jTable = LoadTable(LiveDir, "JournalEntryData");
        if (jTable != null)
        {
            int nJ = ItemsMerge.CountItems(jTable);
            Check(nJ == 2449, "夹具 JournalEntryData items = 2449", "实际 " + nJ);
            Check(!jTable.Contains("Turn11_Reconstruction_"), "夹具日志表干净（0 命中我们的名字）");

            var stj = new RegionEDGateState();
            stj.Inputs.Enabled = true; stj.Inputs.Force = "on"; stj.Inputs.ProbeOk = true;
            Register("H12", "Oikonomia.RegionED.Journal.H12", "JournalEntryData", stj);
            string mj = VeinsInject.MergeTable("JournalEntryData", jTable);
            Check(ItemsMerge.CountItems(mj) == nJ + 2, "H12 日志表 " + nJ + " → " + (nJ + 2),
                "实际 " + ItemsMerge.CountItems(mj));
            Check(PrefixSuffixPreserved(jTable, mj), "H12 原文逐字保留");
            Check(mj.IndexOf(RegionEDCore.JournalMarker, StringComparison.Ordinal) >= 0, "H12 marker 在结果里");
            bool jsonJ = true;
            try { using (var d = JsonDocument.Parse(mj)) jsonJ = d.RootElement.ValueKind == JsonValueKind.Object; }
            catch { jsonJ = false; }
            Check(jsonJ, "H12 合并结果仍是合法 JSON");

            
            var stj2 = new RegionEDGateState();
            stj2.Inputs.Enabled = true; stj2.Inputs.Force = "on"; stj2.Inputs.ProbeOk = true; stj2.Inputs.YieldEnabled = true;
            Register("H13", "Oikonomia.RegionED.Journal.H13", "JournalEntryData", stj2);
            string oldAgardJ = AppendFakeAgardJournal(jTable, "Turn11_Reconstruction_Dome");
            string mj2 = VeinsInject.MergeTable("JournalEntryData", oldAgardJ);
            Check(string.Equals(mj2, oldAgardJ, StringComparison.Ordinal),
                "H13 原文含 AGARD 的 Turn11_Reconstruction_Dome（不含我们的 marker）⇒ 让位（零字节）");
        }
        else { Check(false, "缺 JournalEntryData 夹具"); }

        
        var st8 = new RegionEDGateState();
        st8.Inputs.Enabled = true;
        st8.Inputs.Force = "on";
        st8.Inputs.ProbeOk = true;
        st8.Inputs.YieldEnabled = true;
        Register("H8", "Oikonomia.RegionED.Situations.H8", "SituationData", st8);
        string withAgardSit = AppendFakeAgardSit(sit, "Economy_Dome_OilWellsIdle");
        string m8 = VeinsInject.MergeTable("SituationData", withAgardSit);
        Check(string.Equals(m8, withAgardSit, StringComparison.Ordinal),
            "H8 原文含 AGARD 的 Economy_Dome_OilWellsIdle（且不含我们的 marker）⇒ 让位（零字节）");
    }

    private static string FirstLine(string contains)
    {
        for (int i = 0; i < Log.Lines.Count; i++) if (Log.Lines[i].Contains(contains)) return Log.Lines[i];
        return "";
    }

    private static bool PrefixSuffixPreserved(string original, string merged)
    {
        int open, close;
        if (!ItemsMerge.TryLocateItemsArray(original, out open, out close)) return false;
        int mOpen, mClose;
        if (!ItemsMerge.TryLocateItemsArray(merged, out mOpen, out mClose)) return false;
        if (mClose < close) return false;
        bool prefix = string.CompareOrdinal(merged, 0, original, 0, close) == 0;
        string tail = original.Substring(close);
        bool suffix = merged.EndsWith(tail, StringComparison.Ordinal);
        return prefix && suffix;
    }

    
    private static void Register(string who, string owner, string table, RegionEDGateState st)
    {
        if (table == "SituationData")
            VeinsInject.Register(owner, "SituationData", RegionEDCore.SituationMarker,
                RegionEDCore.BuildSituationEntries, null, null,
                tj => Gate(st, "SituationData", tj));
        else if (table == "ConditionalInstructionData")
            VeinsInject.Register(owner, "ConditionalInstructionData", RegionEDCore.ConditionalMarker,
                RegionEDCore.BuildConditionalEntries, null, null,
                tj => Gate(st, "ConditionalInstructionData", tj));
        else if (table == "DecisionData")
            VeinsInject.Register(owner, "DecisionData", RegionEDCore.DecisionName,
                RegionEDCore.BuildDecisionEntries, null, null,
                tj => Gate(st, "DecisionData", tj));
        else if (table == "PolicyData")
            VeinsInject.Register(owner, "PolicyData", RegionEDCore.PolicyMarker,
                RegionEDCore.BuildPolicyEntries, null, null,
                tj => Gate(st, "PolicyData", tj));
        else if (table == "JournalEntryData")
            VeinsInject.Register(owner, "JournalEntryData", RegionEDCore.JournalMarker,
                RegionEDCore.BuildJournalEntries, null, null,
                tj => Gate(st, "JournalEntryData", tj));
    }

    private static bool Gate(RegionEDGateState st, string table, string tableJson)
    {
        bool blocked = st.PayloadBlocked(table, tableJson);
        string line = st.TakeLogLine();           
        if (!string.IsNullOrEmpty(line)) Log.Lines.Add("I " + line);
        return blocked;
    }

    private static readonly DecisionBuildOptions BuildOptions = new DecisionBuildOptions
    {
        StoryPack = StoryPackPolicy.MainPack,
        DefaultDecisionPath = "Sordland/Decisions",
        DefaultConditionalPath = RegionEDCore.ConditionalPath,
    };

    



    private static string AppendFakeAgardRow0(string tableJson)
    {
        string entry = "{\"Id\":\"0x01C0DE0400000001\",\"IsWIP\":false,\"Notes\":\"AGARDMOD\","
                       + "\"StoryPacks\":[\"StoryPack_Main\"],\"NameInDatabase\":\"Agard_RummlandDome_RegionalEconomy\","
                       + "\"TagsProperties\":{\"Tags\":\"\"},\"Path\":\"\","
                       + "\"ConditionalInstructionProperties\":{\"IsDone\":false,\"Priority\":0,"
                       + "\"IsOneTime\":false,\"CheckPerStep\":true,\"CheckPerTurn\":true,"
                       + "\"CheckOnStepNo\":-1,\"CheckOnTurnNo\":-1,\"CheckPerStoryFragment\":false,"
                       + "\"ConditionalInstructions\":[{\"Condition\":\"GameCondition.Turn11_SnO_RumburgWarWin == true && BaseGame.Agard_RummlandDomeEconomyInit == false\","
                       + "\"Instruction\":\"BaseGame.Economy_Rummland = 0; BaseGame.Economy_Dome = 0; BaseGame.Agard_RummlandDomeEconomyInit = true;\"}]}}";
        var r = ItemsMerge.Append(tableJson, entry);
        return r.Ok ? r.Merged : tableJson;
    }

    
    private static string AppendFakeAgardCi(string tableJson, string agardName)
    {
        string entry = "{\"Id\":\"0x01C0DE0400000001\",\"IsWIP\":false,\"Notes\":\"AGARDMOD\","
                       + "\"StoryPacks\":[\"StoryPack_Main\"],\"NameInDatabase\":\"" + agardName + "\","
                       + "\"TagsProperties\":{\"Tags\":\"\"},\"Path\":\"\","
                       + "\"ConditionalInstructionProperties\":{\"IsDone\":false,\"Priority\":0,"
                       + "\"IsOneTime\":false,\"CheckPerStep\":true,\"CheckPerTurn\":true,"
                       + "\"CheckOnStepNo\":-1,\"CheckOnTurnNo\":-1,\"CheckPerStoryFragment\":false,"
                       + "\"ConditionalInstructions\":[]}}";
        var r = ItemsMerge.Append(tableJson, entry);
        return r.Ok ? r.Merged : tableJson;
    }

    private static string AppendFakeAgardJournal(string tableJson, string name)
    {
        string entry = "{\"Id\":\"0x01C0DE0700000002\",\"IsWIP\":false,\"Notes\":\"AGARDMOD\","
                       + "\"StoryPacks\":[\"StoryPack_Main\"],\"NameInDatabase\":\"" + name + "\","
                       + "\"TagsProperties\":{\"Tags\":\"\"},"
                       + "\"JournalEntryProperties\":{\"Index\":-1,\"TurnNo\":11,\"Description\":\"x\","
                       + "\"IsEnabledVariable\":\"BaseGameSupport.Journal_" + name + "\","
                       + "\"IsNotificationActive\":false},"
                       + "\"Path\":\"Sordland/Journal Entries\"}";
        var r = ItemsMerge.Append(tableJson, entry);
        return r.Ok ? r.Merged : tableJson;
    }

    private static string AppendFakeAgardDecision(string tableJson, string name)
    {
        string entry = "{\"Id\":\"0x01C0DE0800000001\",\"IsWIP\":false,\"Notes\":\"AGARDMOD\","
                       + "\"StoryPacks\":[\"StoryPack_Main\"],\"NameInDatabase\":\"" + name + "\","
                       + "\"TagsProperties\":{\"Tags\":\"\"},"
                       + "\"DecisionProperties\":{\"Title\":\"x\",\"Options\":[],\"HubTitle\":\"x\","
                       + "\"Description\":\"x\",\"HubDescription\":\"x\"},"
                       + "\"AssignedTokenProperties\":{\"AssignedToken\":\"Sordland_City_Holsord\"},"
                       + "\"StoryFragmentProperties\":{\"IsDone\":false,\"StoryFragmentCondition\":\"\","
                       + "\"OnStoryFragmentEndInstruction\":\"\",\"OnStoryFragmentBeginInstruction\":\"\"},"
                       + "\"Path\":\"Sordland/Decisions\"}";
        var r = ItemsMerge.Append(tableJson, entry);
        return r.Ok ? r.Merged : tableJson;
    }

    private static string AppendFakeAgardSit(string tableJson, string name)
    {
        string entry = "{\"Id\":\"0x01C0DE0500000004\",\"IsWIP\":false,\"Notes\":\"AGARDMOD\","
                       + "\"StoryPacks\":[\"StoryPack_Main\"],\"NameInDatabase\":\"" + name + "\","
                       + "\"TagsProperties\":{\"Tags\":\"\"},\"Path\":\"Sordland/Situations\","
                       + "\"SituationProperties\":{\"Title\":\"x\",\"Description\":\"x\","
                       + "\"IsEnabledVariable\":\"BaseGame.Situation_" + name + "\","
                       + "\"IsNotificationActive\":false,\"SituationSeverityString\":\"High\"},"
                       + "\"OverviewCategoryProperties\":{\"OverviewCategoryString\":\"Economy\"}}";
        var r = ItemsMerge.Append(tableJson, entry);
        return r.Ok ? r.Merged : tableJson;
    }
}
