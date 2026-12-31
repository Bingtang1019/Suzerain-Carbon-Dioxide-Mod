




















using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Oikonomia;

internal static class Program
{
    private static int _pass, _fail, _skip;

    private static string FindOikonomiaSrc()
    {
        string d = AppContext.BaseDirectory;
        for (int i = 0; i < 12 && !string.IsNullOrEmpty(d); i++)
        {
            string cand = Path.Combine(d, "src", "Oikonomia");
            if (File.Exists(Path.Combine(cand, "Oikonomia.csproj"))) return cand + "\\";
            string p = Path.GetDirectoryName(d.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (string.IsNullOrEmpty(p) || p == d) break;
            d = p;
        }
        return Path.Combine("src", "Oikonomia") + "\\";
    }
    private static readonly List<string> _fails = new List<string>();

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else { _fail++; _fails.Add(label); }
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label
                          + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    private static void Skips(string label, string why)
    {
        _skip++;
        Console.WriteLine("  SKIP  " + label + "   [" + why + "]");
    }

    private static readonly string[] TopLevel = OurBillsCore.TopLevelKeys;

    private static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        
        if (args != null && args.Length > 0 && args[0] == "--print-json")
        {
            Console.WriteLine(OurBillsCore.BuildEntries());
            return 0;
        }
        if (args != null)
            for (int ai = 0; ai < args.Length; ai++)
                if (args[ai] == "--before") _before = true;      

        
        
        
        string raw = OurBillsCore.BuildEntries();
        Check(!string.IsNullOrEmpty(raw), "A0 BuildEntries 非空", "len=" + (raw == null ? -1 : raw.Length));

        JsonDocument doc = null;
        try { doc = JsonDocument.Parse(raw); } catch { }
        Check(doc != null, "A1 BuildEntries 是**合法 JSON**（能被解析）");
        if (doc == null)
        {
            Console.WriteLine("=== 结果：PASS=" + _pass + " FAIL=" + _fail + " ===");
            return 1;
        }

        using (doc)
        {
            var root = doc.RootElement;
            Check(root.ValueKind == JsonValueKind.Object, "A2 根是对象（不是数组 —— 条目本身）");

            var keys = new List<string>();
            foreach (var p in root.EnumerateObject()) keys.Add(p.Name);
            Check(keys.Count == 10, "A3 顶层键个数 == 10", "实际=" + keys.Count);
            Check(SameSet(keys, TopLevel), "A4 顶层键集合 == 现役 26 条的 10 键",
                  string.Join(",", keys));

            
            JsonElement bp;
            bool hasBp = root.TryGetProperty("BillProperties", out bp) && bp.ValueKind == JsonValueKind.Object;
            Check(hasBp, "A5 BillProperties 存在且是对象");
            if (hasBp)
            {
                var bpKeys = new List<string>();
                foreach (var p in bp.EnumerateObject()) bpKeys.Add(p.Name);
                Check(bpKeys.Count == 7, "A6 BillProperties 键个数 == 7（26/26 条全填满）", "实际=" + bpKeys.Count);
                Check(SameSet(bpKeys, OurBillsCore.BillPropertyKeys), "A7 BillProperties 键集合 == 7 键",
                      string.Join(",", bpKeys));
            }

            
            JsonElement sfp;
            bool hasSfp = root.TryGetProperty("StoryFragmentProperties", out sfp) && sfp.ValueKind == JsonValueKind.Object;
            Check(hasSfp, "A8 StoryFragmentProperties 存在（漏它 ⇒ get_IsEnabled 抛 NRE）");
            if (hasSfp)
            {
                var sKeys = new List<string>();
                foreach (var p in sfp.EnumerateObject()) sKeys.Add(p.Name);
                Check(sKeys.Count == 4, "A9 StoryFragmentProperties 键个数 == 4", "实际=" + sKeys.Count);
                Check(SameSet(sKeys, OurBillsCore.StoryFragmentPropertyKeys), "A10 4 键集合对",
                      string.Join(",", sKeys));

                Check(Str(sfp, "StoryFragmentCondition") == "", "A11 StoryFragmentCondition == \"\"（IL：空串 ⇒ IsEnabled 直接 true）",
                      Q(Str(sfp, "StoryFragmentCondition")));
                Check(sfp.TryGetProperty("IsDone", out var isDone) && isDone.ValueKind == JsonValueKind.False,
                      "A12 IsDone == false");
                Check(Str(sfp, "OnStoryFragmentEndInstruction") == "", "A13 OnStoryFragmentEndInstruction == \"\"");
                Check(Str(sfp, "OnStoryFragmentBeginInstruction") == "", "A14 OnStoryFragmentBeginInstruction == \"\"");
            }

            
            string id = Str(root, "Id");
            Check(id != null && id.Length == 18 && id.StartsWith("0x", StringComparison.Ordinal) && IsHex(id.Substring(2)),
                  "A15 Id 形如 0x + 16 hex（长度 18）", Q(id));
            Check(Str(root, "NameInDatabase") == OurBillsCore.BillName,
                  "A16 NameInDatabase == OurBillsCore.BillName（唯一查找键）", Q(Str(root, "NameInDatabase")));
            Check(raw.IndexOf(OurBillsCore.BillName, StringComparison.Ordinal) >= 0,
                  "A17 marker（BillName）出现在载荷原文里（VeinsInject 的幂等判据）");
            Check(root.TryGetProperty("IsWIP", out var isWip) && isWip.ValueKind == JsonValueKind.False,
                  "A18 IsWIP == false（26/26 都是 false）");
            Check(Str(root, "Notes") == "", "A19 Notes == \"\"（26/26 都是空串）");
            Check(Str(root, "Path") == "Sordland/Bills", "A20 Path == Sordland/Bills", Q(Str(root, "Path")));

            
            JsonElement sp;
            bool hasSp = root.TryGetProperty("StoryPacks", out sp) && sp.ValueKind == JsonValueKind.Array;
            Check(hasSp, "A21 StoryPacks 是**数组**（string[]；写成单串 = 静默被剧情包过滤器砍）");
            if (hasSp)
            {
                Check(sp.GetArrayLength() == 1 && sp[0].GetString() == "StoryPack_Main",
                      "A22 StoryPacks == [\"StoryPack_Main\"]");
            }

            
            JsonElement tp;
            Check(root.TryGetProperty("TagsProperties", out tp) && tp.ValueKind == JsonValueKind.Object
                  && Str(tp, "Tags") == "", "A23 TagsProperties.Tags == \"\"（26/26 都是空串）");

            
            JsonElement at;
            Check(root.TryGetProperty("AssignedTokenProperties", out at) && at.ValueKind == JsonValueKind.Object
                  && Str(at, "AssignedToken") == "Sordland_City_Holsord",
                  "A24 AssignedToken == Sordland_City_Holsord（抄现役 22 条的取值，别自己发明）");

            
            
            
            if (hasBp)
            {
                Check(Str(bp, "Title") == OurBillsCore.Title, "B1 Title 往返一致（含 〔〕 中文）",
                      Q(Str(bp, "Title")));
                Check(Str(bp, "HubTitle") == OurBillsCore.HubTitle, "B2 HubTitle 往返一致");
                Check(Str(bp, "HubDescription") == OurBillsCore.HubDescription, "B3 HubDescription 往返一致");
                Check(Str(bp, "Description") == OurBillsCore.Description,
                      "B4 Description 往返一致（含引号/换行 —— 转义写坏就会在这一条炸）",
                      "len=" + (Str(bp, "Description") ?? "").Length);
                Check(Str(bp, "SignVariables") == OurBillsCore.SignVariables,
                      "B5 SignVariables 往返一致（Lua 语句块，\\n 是**真换行**）");
                Check(Str(bp, "VetoVariables") == OurBillsCore.VetoVariables, "B6 VetoVariables 往返一致");
                Check(Str(bp, "IsVetoDisabledCondition") == "BaseGame.Policy_Law_Veto_Removed == true",
                      "B7 IsVetoDisabledCondition 抄现役 Sordland 的值");

                
                
                
                string sv = Str(bp, "SignVariables") ?? "";
                string vv = Str(bp, "VetoVariables") ?? "";
                string ds = Str(bp, "Description") ?? "";

                Check(sv.Contains(OurBillsCore.SignVariable + " = true;"),
                      "C1 SignVariables 写我们自己的已声明变量", OurBillsCore.SignVariable + " = true;");
                Check(vv.Contains(OurBillsCore.VetoVariable + " = true;"),
                      "C2 VetoVariables 写我们自己的已声明变量", OurBillsCore.VetoVariable + " = true;");
                Check(!ds.Contains("我已知晓") && !ds.Contains("Government Budget") && !sv.Contains("BaseGame.GovernmentBudget"),
                      "C3 正文**没有**效果标签（[ 我已知晓 ] 已按 2026-12-15 人类裁定删除），SignVariables 不扣预算");
                Check(!sv.Contains("Journal_") && !sv.Contains("News_") && !sv.Contains("Policy_Law_"),
                      "C4 SignVariables **不抄**原版那些 Journal_/News_/Policy_Law_ 旗标（配方 §5 R6：会顺带写别的系统）");
                Check(!vv.Contains("Journal_") && !vv.Contains("News_") && !vv.Contains("Policy_Law_"),
                      "C5 VetoVariables 同上");
                Check(OurBillsCore.OwnVariables.Length == 2
                      && OurBillsCore.OwnVariables[0] != OurBillsCore.OwnVariables[1],
                      "C6 我们只声明 2 个自造变量，且不重复");
                Check(OurBillsCore.OwnVariables[0].StartsWith("BaseGame.", StringComparison.Ordinal)
                      && OurBillsCore.OwnVariables[1].StartsWith("BaseGame.", StringComparison.Ordinal),
                      "C7 两个变量都是 BaseGame. 前缀（与 StoryPacks=[StoryPack_Main] 的变量集对应）");
            }
        }

        
        
        
        Check(OurBillsCore.ShouldEnable(0, 0, 0, 0) == false, "D1 (turn=0,step=0,cfg=0/0) ⇒ false（还没进游戏）");
        Check(OurBillsCore.ShouldEnable(-1, 2, 0, 0) == false, "D2 (turn=-1) ⇒ false");
        Check(OurBillsCore.ShouldEnable(4, -1, 0, 0) == false, "D3 (step=-1) ⇒ false");
        Check(OurBillsCore.ShouldEnable(1, 1, 0, 0) == true, "D4 cfg=0/0（任意） ⇒ 任何合法 turn/step 都 true");
        Check(OurBillsCore.ShouldEnable(9, 7, 0, 0) == true, "D5 cfg=0/0 对 (9,7) 也 true");
        Check(OurBillsCore.ShouldEnable(4, 2, 4, 0) == true, "D6 cfg TurnNo=4 ⇒ (4,2) true");
        Check(OurBillsCore.ShouldEnable(3, 2, 4, 0) == false, "D7 cfg TurnNo=4 ⇒ (3,2) false");
        Check(OurBillsCore.ShouldEnable(4, 2, 4, 2) == true, "D8 cfg TurnNo=4 StepNo=2 ⇒ (4,2) true");
        Check(OurBillsCore.ShouldEnable(4, 3, 4, 2) == false, "D9 cfg TurnNo=4 StepNo=2 ⇒ (4,3) false");
        Check(OurBillsCore.ShouldEnable(4, 2, 0, 2) == true, "D10 cfg TurnNo=0 StepNo=2 ⇒ (4,2) true");
        Check(OurBillsCore.ShouldEnable(4, 1, 0, 2) == false, "D11 cfg TurnNo=0 StepNo=2 ⇒ (4,1) false");
        Check(OurBillsCore.ShouldEnable(1, 1, 4, 2) == false, "D12 cfg=4/2 ⇒ (1,1) false（这是默认 0/0 之外唯一的『限制』路径）");

        
        
        
        string eOff = OurBillsCore.EnableLine(4, 2, 4, 2, false, true, null);
        Check(eOff.Contains("未使能（cfg 关闭）"), "E1 cfg 关 ⇒ 文案含「未使能（cfg 关闭）」", eOff);

        string eMis = OurBillsCore.EnableLine(3, 2, 4, 2, true, true, null);
        Check(eMis.Contains("未使能（不是目标回合/步"), "E2 不符 ⇒ 文案含「未使能（不是目标回合/步…）」", eMis);

        string eOk = OurBillsCore.EnableLine(4, 2, 4, 2, true, true, null);
        Check(eOk.Contains("turn=4") && eOk.Contains("step=2") && eOk.Contains("已调用 ✓")
              && eOk.Contains(OurBillsCore.BillName) && eOk.Contains("AddToCurrentStep"),
              "E3 命中 ⇒ 文案带 turn/step + AddToCurrentStep(名字) + 已调用 ✓", eOk);

        string eFail = OurBillsCore.EnableLine(4, 2, 4, 2, true, false, "boom");
        Check(eFail.Contains("调用失败 ✘") && eFail.Contains("boom"),
              "E4 调用失败 ⇒ 文案带「调用失败 ✘」+ 原因", eFail);

        
        
        
        string billTbl = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Desktop", "Suzerain", "archive", "_tmp_billrecipe", "live_BillData.json");
        if (File.Exists(billTbl))
        {
            string text = File.ReadAllText(billTbl);
            int n = CountOf(text, "\"NameInDatabase\"");
            Check(n >= 20, "F1 阳性对照：现役 BillData 表读到了", "NameInDatabase 出现 " + n + " 次");
            Check(text.IndexOf("\"" + OurBillsCore.BillId + "\"", StringComparison.Ordinal) < 0,
                  "F2 阴性：我们的 Id 不在现役 BillData 里（不撞车 ⇒ Localize key 不冲突）");
            Check(text.IndexOf("\"" + OurBillsCore.BillName + "\"", StringComparison.Ordinal) < 0,
                  "F3 阴性：我们的 NameInDatabase 不在现役 BillData 里（不撞车 ⇒ Find 不会取到别人）");
            Check(text.IndexOf("Sordland_City_Holsord", StringComparison.Ordinal) > 0,
                  "F4 阳性对照：AssignedToken 的取值确实出现在现役表里（抄的是真值）");
        }
        else
        {
            Skips("F1-F4 现役 BillData 对照", "文件不存在：" + billTbl);
        }

        string varsTbl = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Desktop", "Suzerain", "archive", "_tmp_billrecipe", "_Variables.lua.txt");
        if (File.Exists(varsTbl))
        {
            string text = File.ReadAllText(varsTbl);
            Check(text.IndexOf("\"BaseGame.GovernmentBudget\"", StringComparison.Ordinal) > 0,
                  "F5 阳性对照：_Variables 里确实有 BaseGame.GovernmentBudget（SignVariables 引用的是真变量）");
            Check(text.IndexOf("\"BaseGame.SignedBillCount\"", StringComparison.Ordinal) > 0,
                  "F6 阳性对照：_Variables 里确实有 BaseGame.SignedBillCount");
            Check(text.IndexOf("\"BaseGame.VetoedBillCount\"", StringComparison.Ordinal) > 0,
                  "F7 阳性对照：_Variables 里确实有 BaseGame.VetoedBillCount");
            Check(text.IndexOf("\"" + OurBillsCore.SignVariable + "\"", StringComparison.Ordinal) < 0,
                  "F8 阴性：我们的 Signed 变量**不在** _Variables 里 ⇒ ArticyVars.DeclareBool 是必须的");
            Check(text.IndexOf("\"" + OurBillsCore.VetoVariable + "\"", StringComparison.Ordinal) < 0,
                  "F9 阴性：我们的 Vetoed 变量**不在** _Variables 里 ⇒ 同上");
            Check(text.IndexOf("\"BaseGame.Policy_Law_Veto_Removed\"", StringComparison.Ordinal) > 0,
                  "F10 阳性对照：IsVetoDisabledCondition 引用的变量在 _Variables 里（不是编的）");
        }
        else
        {
            Skips("F5-F10 _Variables 对照", "文件不存在：" + varsTbl);
        }

        
        
        
        
        
        var g1 = new OurBillsCore.EnableGate();
        Check(g1.ShouldAct(4, 2, 0, 0, 1) == true, "G1 序列：首见 (turn=4,step=2,load=L1) ⇒ 动手");
        Check(g1.ShouldAct(4, 2, 0, 0, 1) == false, "G2 序列：同 (4,2,L1) 第二次 ⇒ 被闸吞掉（不重复调）");
        Check(g1.ShouldAct(4, 2, 0, 0, 1) == false, "G3 序列：同 key 第三次 ⇒ 仍然不动");
        Check(g1.ShouldAct(4, 3, 0, 0, 1) == true, "G4 序列：换步 (4,3,L1) ⇒ 动（新 key）");
        Check(g1.ShouldAct(4, 3, 0, 0, 1) == false, "G5 序列：同 (4,3,L1) 第二次 ⇒ 不动");
        Check(g1.ShouldAct(4, 3, 0, 0, 2) == true, "G6 序列：**读档**（loadId L1→L2）⇒ (4,3) 必须再动一次");
        Check(g1.ShouldAct(4, 3, 0, 0, 2) == false, "G7 序列：读档后同 key 第二次 ⇒ 又不动了");

        var g2 = new OurBillsCore.EnableGate();
        Check(g2.ShouldAct(3, 2, 4, 0, 1) == false, "G8 序列：cfg TurnNo=4 ⇒ (3,2) 不动");
        Check(g2.LastKey == null, "G9 未动手时 LastKey 仍为 null（不把拒绝记成『已动过』）");
        Check(g2.ShouldAct(4, 2, 4, 0, 1) == true, "G10 紧接着 (4,2) ⇒ 动（G8 的拒绝没有污染去重键）");
        Check(g2.LastKey == "4|2|L1", "G11 LastKey 形状 == turn|step|LloadId", g2.LastKey == null ? "<null>" : g2.LastKey);

        var g3 = new OurBillsCore.EnableGate();
        Check(g3.ShouldAct(0, 1, 0, 0, 0) == false, "G12 turn<=0 ⇒ 不动");
        Check(g3.ShouldAct(1, 0, 0, 0, 0) == false, "G13 step<=0 ⇒ 不动");
        Check(g3.ShouldAct(1, 1, 0, 0, 0) == true, "G14 之后 (1,1,L0) ⇒ 动（两次拒绝都没污染键）");

        var g4 = new OurBillsCore.EnableGate();
        Check(g4.VarsNeedRefresh(0) == true, "G15 变量自愈：首个 loadId=0 ⇒ 要刷新一次");
        Check(g4.VarsNeedRefresh(0) == false, "G16 同 loadId 再问 ⇒ 不刷（省反射）");
        Check(g4.VarsNeedRefresh(1) == true, "G17 **读档**（loadId 0→1）⇒ 必须再刷一次（LuaEngine 换了两张表）");
        Check(g4.VarsNeedRefresh(1) == false, "G18 读档后同 loadId 再问 ⇒ 不刷");

        var g5 = new OurBillsCore.EnableGate();
        Check(g5.ShouldAct(4, 2, 4, 2, 1) == true, "G19 cfg=4/2 命中 (4,2) ⇒ 动一次");
        Check(g5.ShouldAct(4, 2, 4, 2, 1) == false, "G20 同 key 不动");
        Check(g5.ShouldAct(5, 2, 4, 2, 1) == false, "G21 换回合但 cfg 写死 4 ⇒ 不动");

        
        Console.WriteLine();
        SectionListScan();
        SectionNoEnumerableCast();
        Console.WriteLine("  说明：本装置只证「载体（JSON）的形状 + 使能判据」；");
        Console.WriteLine("        游戏是否把它建成实体、AddToCurrentStep 是否让它出现在 token 面板上，");
        Console.WriteLine("        只能真机验证 —— 见 docs\\实现-运行期注入法案-20261215.md 的「人类一分钟判据」。");
        Console.WriteLine();
        Console.WriteLine("=== 结果：PASS=" + _pass + " FAIL=" + _fail + " SKIP=" + _skip + " ===");
        if (_fail > 0)
        {
            Console.WriteLine("失败项：");
            foreach (var f in _fails) Console.WriteLine("  - " + f);
            return 1;
        }
        return 0;
    }

    

    private static string Str(JsonElement obj, string name)
    {
        JsonElement v;
        if (!obj.TryGetProperty(name, out v)) return null;
        if (v.ValueKind == JsonValueKind.Null) return null;
        if (v.ValueKind == JsonValueKind.String) return v.GetString();
        return v.ToString();
    }

    private static bool SameSet(List<string> a, string[] b)
    {
        if (a == null || b == null) return false;
        if (a.Count != b.Length) return false;
        var sa = new HashSet<string>(a, StringComparer.Ordinal);
        var sb = new HashSet<string>(b, StringComparer.Ordinal);
        return sa.SetEquals(sb);
    }

    private static bool IsHex(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
            if (!hex) return false;
        }
        return true;
    }

    private static string Q(string s) { return s == null ? "<null>" : "\"" + s + "\""; }

    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    private sealed class FakeBill
    {
        public string NameInDatabase { get; set; }
        public FakeBill(string n) { NameInDatabase = n; }
    }

    
    private sealed class FakeIl2CppList
    {
        private readonly object[] _items;
        public FakeIl2CppList(params object[] items) { _items = items ?? new object[0]; }
        public int Count { get { return _items.Length; } }
        public object get_Item(int i) { return _items[i]; }
    }

    
    private sealed class OpaqueList { public int Count { get { return 5; } } }

    
    private static int Presence(object list, string name, bool oldWay)
    {
        if (list == null || string.IsNullOrEmpty(name)) return -1;
        if (oldWay)
        {
            var en = list as System.Collections.IEnumerable;
            if (en == null) return -1;                       
            foreach (object o in en)
            {
                if (o == null) continue;
                var b = o as FakeBill;
                if (b != null && string.Equals(b.NameInDatabase, name, StringComparison.Ordinal)) return 1;
            }
            return 0;
        }
        var items = Il2CppListScan.Items(list);
        if (items == null) return -1;
        for (int i = 0; i < items.Count; i++)
        {
            var b = items[i] as FakeBill;
            if (b != null && string.Equals(b.NameInDatabase, name, StringComparison.Ordinal)) return 1;
        }
        return 0;
    }

    private static void SectionListScan()
    {
        Console.WriteLine();
        Console.WriteLine("[H] ★ il2cpp List 的遍历形态（旧 `as IEnumerable` 恒 null ⇒ verify/probe 假警报）");

        var fake = new FakeIl2CppList(
            new FakeBill("Turn01_Bill_CampaignFinance"),
            new FakeBill("Turn08_Bill_TobaccoTax"),
            new FakeBill(OurBillsCore.BillName));

        
        Check(!(fake is System.Collections.IEnumerable),
              "H1 替身确实**不实现** IEnumerable（= 真机 il2cpp List 的形态）");
        Check(fake is System.Collections.ICollection == false,
              "H1b 也不实现 ICollection（只能靠 Count/get_Item）");

        
        Check(Presence(fake, "Turn01_Bill_CampaignFinance", _before) == 1,
              "H2 按名找得到原版法案（索引器扫描）",
              "presence(" + (_before ? "旧写法" : "新扫描") + ")=" + Presence(fake, "Turn01_Bill_CampaignFinance", _before));
        Check(Presence(fake, OurBillsCore.BillName, _before) == 1,
              "H3 ★ 按名找得到**我们那条**（= [bills][verify] 不该报「找不到」）",
              "presence=" + Presence(fake, OurBillsCore.BillName, _before));

        
        Check(Presence(new FakeIl2CppList(), OurBillsCore.BillName, _before) == 0,
              "H4 空表 ⇒ 0（扫过了、没有）");
        Check(Presence(new OpaqueList(), OurBillsCore.BillName, _before) == -1,
              "H5 怪对象（无索引器无 IEnumerable）⇒ −1（**不可枚举**，不许说成「找不到」）");

        
        var managed = new List<object> { new FakeBill("X"), new FakeBill(OurBillsCore.BillName) };
        Check(Presence(managed, OurBillsCore.BillName, false) == 1,
              "H6 托管 List（实现 IEnumerable）仍能被新扫描找到");
        Check(Il2CppListScan.Items(new OpaqueList()) == null,
              "H7 Il2CppListScan.Items 对不可枚举对象返回 **null**（而非空表）");

        
        var big = new List<object>();
        for (int i = 0; i < 27; i++) big.Add(new FakeBill("b" + i));
        var bigFake = new FakeIl2CppList(big.ToArray());
        var items = Il2CppListScan.Items(bigFake);
        Check(items != null && items.Count == 27,
              "H8 27 条的表扫出 27 条（真机 AllBillsData=27 的形态）",
              "got=" + (items == null ? -1 : items.Count));
    }

    













    private static void SectionNoEnumerableCast()
    {
        Console.WriteLine();
        Console.WriteLine("[J] ★ 源码文本断言：`as IEnumerable` 不许留在那 5 个文件的正文里（注释/字符串不算）");
        string root = FindOikonomiaSrc();
        string[] files = { "RegionEDT11.cs", "EntityUpdateBridge.cs", "IsRadioProbe.cs", "BenchHarness.cs", "EconomyPatches.cs" };
        for (int i = 0; i < files.Length; i++)
        {
            string p = root + files[i];
            if (!File.Exists(p)) { Skips("J" + (i + 1) + " " + files[i] + " 读不到", p); continue; }
            string code = StripCommentsAndStrings(File.ReadAllText(p));
            int casts = CountOf(code, "as IEnumerable") + CountOf(code, "as System.Collections.IEnumerable");
            Check(casts == 0,
                  "J" + (i + 1) + " " + files[i] + " 正文里**没有** `as IEnumerable` 转型",
                  "命中=" + casts);
            Check(code.IndexOf("Il2CppListScan.", StringComparison.Ordinal) >= 0,
                  "J" + (i + 1) + "b " + files[i] + " 走 `Il2CppListScan`（索引器 get_Item+Count 优先 ⇒ 对 il2cpp List 真的在扫）");
        }
        
        
        string nif = root + "NewsIndexFix.cs";
        if (File.Exists(nif))
        {
            string ncode = StripCommentsAndStrings(File.ReadAllText(nif));
            Check(ncode.IndexOf("GetMethod", StringComparison.Ordinal) >= 0,
                  "J6 阳性对照：剥离逻辑没把代码剥掉（NewsIndexFix 正文里读得到 `GetMethod`；"
                  + "而它的 `get_Item` 在字符串里 ⇒ 已被剥掉，这是预期）");
        }
        else Skips("J6 阳性对照", nif + " 读不到");
    }

    




    private static string StripCommentsAndStrings(string src)
    {
        if (string.IsNullOrEmpty(src)) return "";
        var sb = new System.Text.StringBuilder(src.Length);
        int i = 0, n = src.Length;
        while (i < n)
        {
            char c = src[i];
            if (c == '/' && i + 1 < n && src[i + 1] == '/')            
            {
                i += 2;
                while (i < n && src[i] != '\n') i++;
                continue;
            }
            if (c == '/' && i + 1 < n && src[i + 1] == '*')            
            {
                i += 2;
                while (i + 1 < n && !(src[i] == '*' && src[i + 1] == '/')) i++;
                i = Math.Min(n, i + 2);
                continue;
            }
            if (c == '@' && i + 1 < n && src[i + 1] == '"')            
            {
                i += 2;
                while (i < n)
                {
                    if (src[i] == '"')
                    {
                        if (i + 1 < n && src[i + 1] == '"') { i += 2; continue; }
                        i++; break;
                    }
                    i++;
                }
                continue;
            }
            if (c == '"' || c == '\'')                                  
            {
                char q = c; i++;
                while (i < n)
                {
                    if (src[i] == '\\') { i += 2; continue; }
                    if (src[i] == q) { i++; break; }
                    i++;
                }
                continue;
            }
            sb.Append(c);
            i++;
        }
        return sb.ToString();
    }

    private static int CountOf(string text, string needle)
    {
        int n = 0, i = 0;
        while (true)
        {
            i = text.IndexOf(needle, i, StringComparison.Ordinal);
            if (i < 0) break;
            n++; i += needle.Length;
        }
        return n;
    }

    
    private static bool _before;
}
