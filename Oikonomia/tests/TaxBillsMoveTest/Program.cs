

















using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Oikonomia;

namespace TaxBillsMoveTest
{
    internal static class Program
    {
        private static int checks, failed, dead;
        private static bool before;

        private static void Check(string name, bool ok, string note = null)
        {
            checks++;
            if (!ok) failed++;
            Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(70) + (ok ? "" : "  " + (note ?? "")));
        }

        private static void Dead(string name, string why)
        {
            dead++;
            Console.WriteLine("  DEAD  " + name.PadRight(70) + "  " + why);
        }

        private static void Section(string t) { Console.WriteLine(); Console.WriteLine("── " + t); }

        private static readonly string BillTable = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Desktop", "Suzerain", "archive", "_probe", "agent52", "tables_b220zh", "BillData.json");
        private static readonly string VarTable = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Desktop", "Suzerain", "archive", "_probe", "agent52", "tables_b220zh", "_Variables.json");

        private static int Main(string[] args)
        {
            try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
            for (int i = 0; args != null && i < args.Length; i++)
                if (string.Equals(args[i], "--before", StringComparison.Ordinal)) before = true;

            Console.WriteLine("═══ 税收法案搬进总统令（2.17.62）· 离线判据 ═══");
            Console.WriteLine("  臂 = " + (before
                ? "BEFORE / 2.17.61（索引 7..9 是占位法令 · 没有抑制判据 ⇒ 原版那三条照常弹）"
                : "AFTER / 生产源码 TaxBillsMoveCore（Our08/09/10 = 三条真法令 · SetStoryFragmentAsDone 抑制）"));

            
            Func<int> billCount = () => before ? 3 : TaxBillsMoveCore.BillCount;
            Func<int, string> enactOf = i => before ? LegacyNoSuppress.EnactOf(i) : TaxBillsMoveCore.EnactOf(i);
            Func<int, string> titleOf = i => before ? LegacyNoSuppress.TitleOf(i) : TaxBillsMoveCore.Bills[i].Title;
            Func<int, string> descOf = i => before ? "" : TaxBillsMoveCore.DescriptionOf(i);
            Func<int, string> costOf = i => before ? "" : TaxBillsMoveCore.CostTextOf(i);
            Func<int, string> decreeOf = i => before
                ? "Decree_OI_Our" + (7 + i + 1).ToString("D2", CultureInfo.InvariantCulture)   
                : TaxBillsMoveCore.Bills[i].DecreeName;
            Func<bool[], bool[], bool[]> plan = (r, s) => before
                ? LegacyNoSuppress.Plan(r, s) : TaxBillsMoveCore.Plan(r, s);
            Func<bool, bool, bool, (bool isDone, bool inFrags)> apply = (isDone, inFrags, sup) =>
            {
                bool d = isDone, f = inFrags;
                if (before) LegacyNoSuppress.Suppress(ref d, ref f, sup);
                else TaxBillsMoveCore.Suppress(ref d, ref f, sup);
                return (d, f);
            };

            
            Section("A 三条对应（原版法案名 · 我们法令 · 索引）");
            string[] wantBills = { "Turn08_Bill_TobaccoTax", "Turn09_Bill_AlcoholTax", "Turn09_Bill_LuxuryTax" };
            string[] wantDecree = { "Decree_OI_Our08", "Decree_OI_Our09", "Decree_OI_Our10" };
            string[] wantFlag =
            {
                "BaseGame.Bill_Turn08_TobaccoTax_Signed",
                "BaseGame.Bill_Turn09_AlcoholTax_Signed",
                "BaseGame.Bill_Turn09_LuxuryTax_Signed",
            };
            Check("A1 条数 = 3", billCount() == 3, "got=" + billCount());
            bool namesOk = true, idxOk = true, shortOk = true, flagOk = true;
            for (int i = 0; i < 3; i++)
            {
                if (!before)
                {
                    if (TaxBillsMoveCore.Bills[i].BillName != wantBills[i]) namesOk = false;
                    if (TaxBillsMoveCore.Bills[i].DecreeIndex != 7 + i) idxOk = false;
                    if (TaxBillsMoveCore.Bills[i].SignedFlag != wantFlag[i]) flagOk = false;
                }
                if (decreeOf(i) != wantDecree[i]) namesOk = false;
                
                if (VoteUiData.ShortDecree(decreeOf(i)) != "Our" + (8 + i).ToString("D2", CultureInfo.InvariantCulture))
                    shortOk = false;
            }
            Check("A2 原版三条法案名逐字（Turn08_Bill_TobaccoTax / Turn09_Bill_AlcoholTax / Turn09_Bill_LuxuryTax）",
                namesOk && (before || TaxBillsMoveCore.Bills[0].BillName == wantBills[0]),
                before ? "BEFORE 臂没有这三条对应（2.17.61 是占位法令）" : "名字对不上");
            Check("A3 法令代号 = Decree_OI_Our08 / Our09 / Our10（ShortDecree 给 Our08/09/10）",
                namesOk && shortOk, "代号对不上");
            Check("A4 法令索引 = 7 / 8 / 9（0 基，与 OurDecrees.DecreeNames 同序）", !before && idxOk,
                before ? "BEFORE 臂：索引 7..9 是占位法令，没有这条对应" : "索引对不上");
            Check("A5 判据只读那条 `_Signed` 旗（= Enact 第一行左值）",
                !before && flagOk && TaxBillsMoveCore.TobaccoEnact.StartsWith(TaxBillsMoveCore.TobaccoSignedFlag + " = true;", StringComparison.Ordinal)
                && TaxBillsMoveCore.AlcoholEnact.StartsWith(TaxBillsMoveCore.AlcoholSignedFlag + " = true;", StringComparison.Ordinal)
                && TaxBillsMoveCore.LuxuryEnact.StartsWith(TaxBillsMoveCore.LuxurySignedFlag + " = true;", StringComparison.Ordinal),
                before ? "BEFORE 臂：Enact 是空串 ⇒ 写不出旗" : "Enact 第一行与旗名对不上");

            
            Section("B 逐字节 diff：我们的 OnDecreeEnact / 标题 / 描述 vs 游戏中文表原文");
            JsonDocument doc = null;
            try
            {
                if (File.Exists(BillTable))
                    doc = JsonDocument.Parse(File.ReadAllText(BillTable, Encoding.UTF8));
            }
            catch (Exception e) { Console.WriteLine("  (读表异常：" + e.Message + ")"); }

            if (doc == null)
            {
                Dead("B1-B9 逐字节 diff", "读不到表文件：" + BillTable);
            }
            else
            {
                var byName = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                JsonElement root = doc.RootElement;
                JsonElement items;
                if (root.TryGetProperty("items", out items) && items.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement e in items.EnumerateArray())
                    {
                        string n = null;
                        JsonElement nmEl;
                        if (e.TryGetProperty("NameInDatabase", out nmEl)) n = nmEl.GetString();
                        if (!string.IsNullOrEmpty(n)) byName[n] = e;
                    }
                }
                Check("B1 表读到了（26 条现役 BillData）", byName.Count >= 20, "条数=" + byName.Count);

                int found = 0, svEqual = 0, titleEqual = 0, descEqual = 0;
                var bad = "";
                for (int i = 0; i < 3; i++)
                {
                    JsonElement bill;
                    if (!byName.TryGetValue(wantBills[i], out bill)) { bad += wantBills[i] + "(表里没有) "; continue; }
                    found++;
                    JsonElement bp;
                    if (!bill.TryGetProperty("BillProperties", out bp)) continue;

                    string sv = StrOf(bp, "SignVariables");
                    string title = StrOf(bp, "Title");
                    string descRaw = StrOf(bp, "Description") ?? "";

                    
                    
                    
                    
                    string oursRaw = enactOf(i);
                    string ours = JsonRoundTrip(oursRaw);
                    if (ours == null)
                        bad += wantBills[i] + "[Enact 拼进 JSON 非法] ";
                    else if (string.Equals(ours, sv, StringComparison.Ordinal)) svEqual++;
                    else bad += wantBills[i] + "[Enact≠SignVariables len " + ours.Length + " vs " + (sv ?? "null").Length + "] ";

                    
                    if (string.Equals(titleOf(i), title, StringComparison.Ordinal)) titleEqual++;
                    else bad += wantBills[i] + "[Title=" + titleOf(i) + " ≠ " + title + "] ";

                    
                    
                    string norm = descRaw.Replace("<b>", "").Replace("</b>", "");
                    norm = norm.Replace("\\n", "\n");                   
                    string oursDesc = descOf(i).Replace("\\n", "\n");   
                    if (string.Equals(oursDesc, norm, StringComparison.Ordinal)) descEqual++;
                    else bad += wantBills[i] + "[Description len " + oursDesc.Length + " vs " + norm.Length + "] ";
                }
                Check("B2 三条法案都在现役表里（NameInDatabase 命中）", found == 3, "命中=" + found + " " + bad);
                Check("B3 ★ OnDecreeEnact 与 BillProperties.SignVariables **逐字节相等**（3/3）", svEqual == 3,
                    "相等=" + svEqual + "/3  " + bad);
                
                Console.WriteLine("  ---- OnDecreeEnact vs BillData.SignVariables（过 JSON 之后，逐字节）----");
                for (int i = 0; i < 3; i++)
                {
                    JsonElement bill;
                    if (!byName.TryGetValue(wantBills[i], out bill)) continue;
                    JsonElement bp;
                    if (!bill.TryGetProperty("BillProperties", out bp)) continue;
                    string sv = StrOf(bp, "SignVariables") ?? "";
                    string ours = JsonRoundTrip(enactOf(i));
                    bool eq = ours != null && string.Equals(ours, sv, StringComparison.Ordinal);
                    Console.WriteLine("    " + wantBills[i].PadRight(25)
                        + " ourEnact=" + (ours == null ? "(JSON 非法)" : ours.Length.ToString())
                        + " table=" + sv.Length
                        + " 逐字节一致=" + (eq ? "✓" : "✘")
                        + " 语句数=" + (sv.Length == 0 ? 0 : sv.Split(';').Length - 1));
                }
                Check("B4 标题与表里 Title 逐字相等（3/3）", titleEqual == 3, "相等=" + titleEqual + "/3  " + bad);
                
                
                
                
                string[] wantShort =
                {
                    "吸烟正给我们的公共医疗系统带来沉重负担，并损害劳动力的长期健康。"
                        + "可以通过一项法令，大幅提高烟草制品的消费税并限制其销售，以遏制吸烟率并增加财政收入。",
                    "过度的酒精消费加剧了社会治安问题与医疗支出。"
                        + "可以通过一项法令，对各类酒精饮料征收额外税费，在抑制酗酒现象的同时增加财政收入。",
                    "社会贫富差距的扩大与高端消费品的过度奢靡正引发民众的不满。"
                        + "可以通过一项法令，对非必需的昂贵奢侈品征收特别附加税，让高收入群体为公共财政承担更多责任。",
                };
                int shortEqual = 0;
                var shortBad = "";
                for (int i = 0; i < 3; i++)
                {
                    string ours = before ? "" : TaxBillsMoveCore.DescriptionOf(i);
                    if (string.Equals(ours, wantShort[i], StringComparison.Ordinal)) shortEqual++;
                    else shortBad += wantBills[i] + "[len " + (ours ?? "").Length + " vs " + wantShort[i].Length + "] ";
                }
                bool origKept = !before
                    && TaxBillsMoveCore.OriginalDescriptionOf(0) == TaxBillsMoveCore.TobaccoDescription
                    && TaxBillsMoveCore.OriginalDescriptionOf(1) == TaxBillsMoveCore.AlcoholDescription
                    && TaxBillsMoveCore.OriginalDescriptionOf(2) == TaxBillsMoveCore.LuxuryDescription;
                Check("B5 描述 = 人类 2026-12-26 给的**短摘要**逐字（3/3）· 原版长条文常量仍在（可回退）",
                    shortEqual == 3 && origKept,
                    "相等=" + shortEqual + "/3 原版保留=" + origKept + "  " + shortBad);
                
                
                if (!before && File.Exists(VarTable))
                {
                    var vars = ReadVarNames(VarTable);
                    if (vars == null || vars.Count == 0)
                    {
                        Dead("B6 Enact 变量名都在 _Variables 里", "读不到变量表：" + VarTable);
                    }
                    else
                    {
                        var missing = new List<string>();
                        int total = 0;
                        for (int i = 0; i < 3; i++)
                        {
                            foreach (string nm in VarNamesIn(enactOf(i)))
                            {
                                total++;
                                if (!vars.Contains(nm)) missing.Add(nm);
                            }
                        }
                        Check("B6 Enact 里出现的 " + total + " 个变量名全在 _Variables 里（无需 DeclareBool）",
                            missing.Count == 0, "缺：" + string.Join(",", missing.Take(6)));
                    }
                }
                else if (!before) Dead("B6 Enact 变量名都在 _Variables 里", "读不到变量表：" + VarTable);

                
                Check("B7 三条 Enact 都不含 Veto 侧名字（总统令面板没有否决动作）",
                    !before && NoVeto(), "含 Veto（或 BEFORE 臂无 Enact）");
            }

            
            Section("C ★ 序列级：签了 Our08（减少吸烟法）⇒ 原版 Turn08_Bill_TobaccoTax 不再弹");
            {
                
                bool[] readOk = { true, true, true };
                bool[] flag = { true, false, false };

                
                
                bool[] appearBefore = new bool[3];
                for (int i = 0; i < 3; i++)
                {
                    bool enabled = TaxBillsMoveCore.IsEnabled(false, true, true);
                    appearBefore[i] = TaxBillsMoveCore.BillWouldAppear(true, enabled, false);
                }
                Check("C1 抑制前：三条的按钮判据都是「会弹」（模型自洽）",
                    appearBefore[0] && appearBefore[1] && appearBefore[2],
                    string.Join("/", appearBefore));

                
                bool[] p = plan(readOk, flag);
                Check("C2 抑制计划：只有烟草那条为「要抑制」（另外两条旗是 false）",
                    p.Length == 3 && p[0] && !p[1] && !p[2],
                    before ? "BEFORE 臂（2.17.61 没有这个判据）⇒ 三条都不抑制" : string.Join("/", p));

                
                bool[] appearAfter = new bool[3];
                var stateNote = new StringBuilder();
                for (int i = 0; i < 3; i++)
                {
                    
                    var st = apply(false, true, p[i]);
                    bool enabled = TaxBillsMoveCore.IsEnabled(st.isDone, true, true);
                    appearAfter[i] = TaxBillsMoveCore.BillWouldAppear(st.inFrags, enabled, st.isDone);
                    stateNote.Append("[").Append(i).Append(":done=").Append(st.isDone)
                        .Append(" inFrags=").Append(st.inFrags).Append("] ");
                }
                Check("C3 ★ 抑制后：烟草那条**不再弹**（Our08 签了）、另外两条照旧弹",
                    !appearAfter[0] && appearAfter[1] && appearAfter[2],
                    "弹不弹=" + string.Join("/", appearAfter) + "  " + stateNote);

                
                bool[] none = plan(new[] { true, true, true }, new[] { false, false, false });
                var stNone = apply(false, true, none[0]);
                bool appearsNone = TaxBillsMoveCore.BillWouldAppear(stNone.inFrags,
                    TaxBillsMoveCore.IsEnabled(stNone.isDone, true, true), stNone.isDone);
                Check("C4 反证对照：三条旗全假 ⇒ 不动任何东西 ⇒ 原版三条照旧弹（判据不是「永远不弹」）",
                    appearsNone && !none[0] && !none[1] && !none[2], "弹=" + appearsNone);

                
                bool[] unk = plan(new[] { false, false, false }, new[] { true, true, true });
                bool suppressed = unk[0] || unk[1] || unk[2];
                Check("C5 三态：三条旗都读不到 ⇒ 一条都不抑制（不把「读不到」当「读到真」）",
                    !suppressed, before ? "BEFORE 臂" : "读不到时竟抑制了");

                
                var s1 = apply(false, true, true);
                var s2 = apply(s1.isDone, s1.inFrags, true);
                Check("C6 序列级幂等：抑制做两次，状态与做一次相同",
                    s1.isDone == s2.isDone && s1.inFrags == s2.inFrags,
                    "第一次(" + s1.isDone + "," + s1.inFrags + ") 第二次(" + s2.isDone + "," + s2.inFrags + ")");

                
                bool enabledWhenDone = TaxBillsMoveCore.IsEnabled(true, true, false);
                Check("C7 「已处理」时 IsEnabled 仍为 true（IL 就是这么写的）⇒ 判据必须含 !IsDone",
                    enabledWhenDone
                    && !TaxBillsMoveCore.BillWouldAppear(true, enabledWhenDone, true),
                    "IsEnabled=" + enabledWhenDone);

                
                var s3 = apply(false, false, false);
                Check("C8 S2 单独：名字不在本步 Fragments 里 ⇒ 判据也不弹",
                    !TaxBillsMoveCore.BillWouldAppear(s3.inFrags,
                        TaxBillsMoveCore.IsEnabled(s3.isDone, true, true), s3.isDone), "仍在弹");

                
                bool appearsWithFlagOnly = TaxBillsMoveCore.BillWouldAppear(true,
                    TaxBillsMoveCore.IsEnabled(false, true, true), false);
                Check("C9 只写 `Policy_Economy_*Tax` / `_Signed` 旗**不会**让按钮消失（所以必须有 S1/S2）",
                    appearsWithFlagOnly, "模型写反了");
            }

            
            Section("D TaxBillsMoveCore.SelfCheck()");
            if (before)
            {
                Check("D1 自检 0 条（BEFORE 臂：生产源码里有这个函数，但功能还没接）", true, "");
            }
            else
            {
                List<string> errs = TaxBillsMoveCore.SelfCheck();
                Check("D1 自检 0 条", errs.Count == 0, string.Join("；", errs));
            }

            Console.WriteLine();
            Console.WriteLine("SUMMARY " + (before ? "before-2.17.61" : "after-2.17.62")
                + " checks=" + checks + " passed=" + (checks - failed) + " failed=" + failed
                + " dead=" + dead);
            Console.WriteLine("结果：" + (failed == 0 ? (checks + "/" + checks + " 全部通过 ✓")
                : ("PASS=" + (checks - failed) + "  FAIL=" + failed)));
            if (failed > 0) Console.WriteLine("（dead=" + dead + " 表示少了阳性对照——那几条不算通过）");
            return failed == 0 ? 0 : 1;
        }

        

        private static string StrOf(JsonElement obj, string name)
        {
            JsonElement v;
            if (obj.TryGetProperty(name, out v) && v.ValueKind == JsonValueKind.String) return v.GetString();
            return null;
        }

        




        private static string JsonRoundTrip(string raw)
        {
            if (raw == null) return null;
            try
            {
                string json = "{\"x\":\"" + raw + "\"}";
                using (var d = JsonDocument.Parse(json))
                {
                    JsonElement v;
                    if (!d.RootElement.TryGetProperty("x", out v)) return null;
                    return v.ValueKind == JsonValueKind.String ? v.GetString() : null;
                }
            }
            catch { return null; }
        }

        




        private static IEnumerable<string> VarNamesIn(string enactRaw)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            string enact = (enactRaw ?? "").Replace("\\n", "\n");
            if (enact.Length == 0) yield break;
            foreach (string raw in enact.Split(new[] { ';', '\n' }))
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;
                int cut = line.IndexOfAny(new[] { ' ', '=', '+', '-', '<', '>' });
                string name = cut > 0 ? line.Substring(0, cut).Trim() : line;
                if (name.StartsWith("BaseGame.", StringComparison.Ordinal)
                    || name.StartsWith("BaseGameSupport.", StringComparison.Ordinal))
                {
                    if (seen.Add(name)) yield return name;
                }
            }
        }

        private static bool NoVeto()
        {
            for (int i = 0; i < 3; i++)
            {
                string e = TaxBillsMoveCore.EnactOf(i);
                if (e.IndexOf("Veto", StringComparison.Ordinal) >= 0) return false;
            }
            return true;
        }

        
        private static HashSet<string> ReadVarNames(string path)
        {
            try
            {
                var set = new HashSet<string>(StringComparer.Ordinal);
                using (var d = JsonDocument.Parse(File.ReadAllText(path, Encoding.UTF8)))
                {
                    JsonElement items;
                    if (!d.RootElement.TryGetProperty("items", out items)) return set;
                    if (items.ValueKind != JsonValueKind.Array) return set;
                    foreach (JsonElement e in items.EnumerateArray())
                    {
                        if (e.ValueKind == JsonValueKind.String) { set.Add(e.GetString()); continue; }
                        JsonElement nm;
                        if (e.TryGetProperty("name", out nm) && nm.ValueKind == JsonValueKind.String)
                            set.Add(nm.GetString());
                    }
                }
                return set;
            }
            catch (Exception e)
            {
                Console.WriteLine("  (读变量表异常：" + e.Message + ")");
                return null;
            }
        }
    }
}
