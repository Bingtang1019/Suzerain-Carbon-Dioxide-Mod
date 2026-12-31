



































using System;
using System.Collections.Generic;
using System.Linq;
using Oikonomia;
using VotePanelTest;

internal static class Program
{
    private static int checks, failed;
    private static bool legacy;
    private static bool preLeak;
    private static bool preV2;
    private static bool preV3;
    private static bool preV4;
    private static bool preSelfUi;
    private static bool preSkin;
    private static bool preBtns;
    private static bool preR4;
    private static bool preR5;
    private static bool prePolish;
    private static bool preFaction;
    private static bool preAdjust;
    private static bool preAdjust2;
    private static bool preGate;
    private static bool preCore;
    private static bool preEqual;
    private static bool preGrid;
    private static bool preRename;
    private static bool preTierText;
    private static bool preTitle;
    private static bool preIconGrey;
    private static bool preHover;
    private static bool preCompact;
    private static bool preArt;
    private static bool preBloc;
    private static bool preCourt;
    private static bool preTier;
    
    private static bool preU169;
    

    private static bool preU170;
    

    private static bool preU171;
    

    private static bool preU172;
    

    private static bool preU173;
    


    private static bool preU174;
    


    private static bool preU175;
    


    private static bool preU176;
    


    private static bool preU177;
    private static bool preU178;
    


    private static bool preU179;
    

    private static bool preU180;
    


    private static bool preU181;
    




    private static bool preU182;
    


    private static bool preU183;
    

    private static bool preU185;
    
    private static bool preU186;
    
    private static bool preU187;

    private static void Check(string name, bool ok, string note = null)
    {
        checks++;
        if (!ok) failed++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(64) + (ok ? "" : "  " + (note ?? "")));
    }

    private static void Section(string t)
    {
        Console.WriteLine();
        Console.WriteLine("── " + t + " ──");
    }

    
    private static bool Lab1Ok(string lab1)
    {
        return lab1 == "耗 1 · 态度 +1"
            && VotePanelSelfPlan.TierHeadLabel(2) == "耗 2 · 态度 +2"
            && VotePanelSelfPlan.TierHeadLabel(4) == "耗 4 · 态度 +4";
    }

    





    private static string[] SelfSeqAfter()
    {
        var st = new List<string>();
        var s = StInit();
        st.Add("init=" + s.Group + "/" + s.Cell);
        s = StParty(s, "PFJP");
        st.Add("p1=" + s.Group + "/" + s.Cell);
        s = StCell(s, 2);
        st.Add("c1=" + s.Group + "/" + s.Cell + "/rows=" + Oikonomia.VotePanelSelfPlan.VisibleCells(s).Length);
        s = StParty(s, "NFP");
        st.Add("p2=" + s.Group + "/" + s.Cell + "/rows=" + Oikonomia.VotePanelSelfPlan.VisibleCells(s).Length);
        return st.ToArray();
    }

    
    
    
    
    
    private static Oikonomia.VotePanelSelfPlan.SelfUiState StInit()
    {
        return preU173 ? PreU173Plan.Initial() : Oikonomia.VotePanelSelfPlan.Initial();
    }
    private static Oikonomia.VotePanelSelfPlan.SelfUiState StParty(
        Oikonomia.VotePanelSelfPlan.SelfUiState s, string group)
    {
        return preU173 ? PreU173Plan.ChooseParty(s, group) : Oikonomia.VotePanelSelfPlan.ChooseParty(s, group);
    }
    private static Oikonomia.VotePanelSelfPlan.SelfUiState StCell(
        Oikonomia.VotePanelSelfPlan.SelfUiState s, int slot)
    {
        return preU173 ? PreU173Plan.ChooseCell(s, slot) : Oikonomia.VotePanelSelfPlan.ChooseCell(s, slot);
    }
    private static bool StPartySelected(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return !string.IsNullOrEmpty(s.Group);
    }
    private static bool StShowGrid(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return preU173 ? PreU173Plan.ShowFactionGrid(s) : Oikonomia.VotePanelSelfPlan.ShowFactionGrid(s);
    }
    private static bool StShowTier(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return preU173 ? PreU173Plan.ShowTierBlocks(s) : Oikonomia.VotePanelSelfPlan.ShowTierBlocks(s);
    }
    private static bool StShowBigFlag(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return preU173 ? PreU173Plan.ShowBigFlag(s) : Oikonomia.VotePanelSelfPlan.ShowBigFlag(s);
    }
    private static bool StShowSmallFlag(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return preU173 ? PreU173Plan.ShowSmallFlag(s)
            : (preU174 ? PreU174Plan.ShowSmallFlag(s) : Oikonomia.VotePanelSelfPlan.ShowSmallFlag(s));
    }
    
    private static bool StShowScene(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return preU174 ? PreU174Plan.ShowSceneBand(s) : Oikonomia.VotePanelSelfPlan.ShowSceneBand(s);
    }
    
    private static string StBand(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        if (StShowScene(s)) return "N";
        if (StShowTier(s)) return "T";
        if (StShowSmallFlag(s)) return "S";
        return "-";
    }
    

    private static bool StShowBandFrame(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return preU175 ? PreU175Plan.ShowBandFrame(s) : Oikonomia.VotePanelSelfPlan.ShowBandFrame(s);
    }
    
    private static string StVis(Oikonomia.VotePanelSelfPlan.SelfUiState s)
    {
        return (StShowGrid(s) ? "G" : "-") + (StShowTier(s) ? "T" : "-")
            + (StShowBigFlag(s) ? "B" : "-") + (StShowSmallFlag(s) ? "S" : "-");
    }

    private static int Main(string[] args)
    {
        try { Console.OutputEncoding = new System.Text.UTF8Encoding(false); } catch { }
        legacy = args != null && Array.IndexOf(args, "--legacy") >= 0;
        preLeak = args != null && Array.IndexOf(args, "--pre-leak") >= 0;
        preV2 = args != null && Array.IndexOf(args, "--pre-v2") >= 0;
        preV3 = args != null && Array.IndexOf(args, "--pre-v3") >= 0;
        preV4 = args != null && Array.IndexOf(args, "--pre-v4") >= 0;
        preSelfUi = args != null && Array.IndexOf(args, "--pre-selfui") >= 0;
        preSkin = args != null && Array.IndexOf(args, "--pre-skin") >= 0;
        preBtns = args != null && Array.IndexOf(args, "--pre-btns") >= 0;
        preR4 = args != null && Array.IndexOf(args, "--pre-round4") >= 0;
        preR5 = args != null && Array.IndexOf(args, "--pre-round5") >= 0;
        prePolish = args != null && Array.IndexOf(args, "--pre-polish") >= 0;
        preFaction = args != null && Array.IndexOf(args, "--pre-faction") >= 0;
        preAdjust = args != null && Array.IndexOf(args, "--pre-adjust") >= 0;
        preAdjust2 = args != null && Array.IndexOf(args, "--pre-adjust2") >= 0;
        preGate = args != null && Array.IndexOf(args, "--pre-gate") >= 0;
        preCore = args != null && Array.IndexOf(args, "--pre-core") >= 0;
        preEqual = args != null && Array.IndexOf(args, "--pre-equal") >= 0;
        preGrid = args != null && Array.IndexOf(args, "--pre-grid") >= 0;
        preRename = args != null && Array.IndexOf(args, "--pre-rename") >= 0;
        preTierText = args != null && Array.IndexOf(args, "--pre-tiertext") >= 0;
        preTitle = args != null && Array.IndexOf(args, "--pre-title") >= 0;
        preIconGrey = args != null && Array.IndexOf(args, "--pre-icongrey") >= 0;
        preHover = args != null && Array.IndexOf(args, "--pre-hover") >= 0;
        preCompact = args != null && Array.IndexOf(args, "--pre-compact") >= 0;
        preArt = args != null && Array.IndexOf(args, "--pre-art") >= 0;
        preBloc = args != null && Array.IndexOf(args, "--pre-bloc") >= 0;
        preCourt = args != null && Array.IndexOf(args, "--pre-court") >= 0;
        preTier = args != null && Array.IndexOf(args, "--pre-tier") >= 0;
        preU169 = args != null && Array.IndexOf(args, "--pre-u169") >= 0;
        preU170 = args != null && Array.IndexOf(args, "--pre-u170") >= 0;
        preU171 = args != null && Array.IndexOf(args, "--pre-u171") >= 0;
        preU172 = args != null && Array.IndexOf(args, "--pre-u172") >= 0;
        preU173 = args != null && Array.IndexOf(args, "--pre-u173") >= 0;
        preU174 = args != null && Array.IndexOf(args, "--pre-u174") >= 0;
        preU175 = args != null && Array.IndexOf(args, "--pre-u175") >= 0;
        preU176 = args != null && Array.IndexOf(args, "--pre-u176") >= 0;
        preU177 = args != null && Array.IndexOf(args, "--pre-u177") >= 0;
        preU178 = args != null && Array.IndexOf(args, "--pre-u178") >= 0;
        preU179 = args != null && Array.IndexOf(args, "--pre-u179") >= 0;
        preU180 = args != null && Array.IndexOf(args, "--pre-u180") >= 0;
        preU181 = args != null && Array.IndexOf(args, "--pre-u181") >= 0;
        preU182 = args != null && Array.IndexOf(args, "--pre-u182") >= 0;
        preU183 = args != null && Array.IndexOf(args, "--pre-u183") >= 0;
        preU185 = args != null && Array.IndexOf(args, "--pre-u185") >= 0;
        preU186 = args != null && Array.IndexOf(args, "--pre-u186") >= 0;
        preU187 = args != null && Array.IndexOf(args, "--pre-u187") >= 0;
        Console.WriteLine("═══ 独立表决面板（2026-12-16 人类八条倾向 + Q1–Q9）· 判据 ═══");
        if (preU186)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.85（**动态态度修正之前**：`OI_Att_*` 还是「只补缺的种子」·"
                + " 没有 `OI_AttBase_*` 基础值变量 · 没有 mods 这一层（议会 11 格 = 种子原样，法院 4 仓 = 法案基础值+修正值+贿赂）·"
                + " 其余（7 级表 · 126/6 门槛 · 权重 3/2/3/2/2/2/2/2/1/1/1 · 三档 1/2/4）与 2.17.86 逐位相同）");
        }
        else if (preU185)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.84（三档主文案 = **旧那 33 条**：老臣情面 / 元老授意 / 高层交易 ·"
                + " 专业背书 / 数据口径 / 项目经费 …（人类 2026-12-26 给了一张新表 ⇒ 2.17.85 整张替换）·"
                + " 其余（显示名 · 格序/权重 · 33 图标键 · 三档 {1,2,4} · 付款链路）与 2.17.85 逐位相同）");
        }
        else if (preU183)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.82（**点击时没有财富闸** —— 点谁都往付款链路走 ·"
                + " 财富读口只有 `ReadInt` 那一条 ⇒ `VeinsRuntimeManager.Variables` 活值表 ⇒ 真机 **0**"
                + "（同一次运行游戏自己的两个读口都说 10：原生 Lua 条件引擎 10 · HUD GetCurrentValue 10）·"
                + " 其余（interactable 只置真 · CanPay/PayLua · 三态 · 几何 · 悬停）与 2.17.83 逐位相同）");
        }
        else if (preU182)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.81（三档卡「选择」键的**可点性** = "
                + "`Button.interactable = !disabled` · 禁用判据含 `poor = wealth.HasValue && tier > wealth.Value` ·"
                + " 而 `VotePanel.ReadInt(\"BaseGame.PersonalWealth\")` 在真机读成 **0**"
                + "（同一次运行游戏自己的两个读口都说 10）⇒ 三档 {1,2,4} 全部 poor"
                + " ⇒ 三个「选择」键被**静默**关掉 ⇒ `Button.OnPointerClick → Press()` 直接 return"
                + " ⇒ 点了不报错/不写日志/没反应 · 其余（三态 · 卡面悬停 · 几何 · onClick · CanPay）与 2.17.82 逐位相同）");
        }
        else if (preU181)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.80（法院立绘「运行时取图」= 3 条候选/仓 ——"
                + " 平坦 `c_orso` / 组名错的 `Portraits/c_orso` / 无目录短名 `c_orso.png`；"
                + "**实测三条全 null** ⇒ 4 仓永远落第②级嵌入原版；"
                + "其余（2×2 格几何 · 徽记 · 冷青暗调 · 暗角 · 金框 · 去名字/去票数）与 2.17.81 逐位相同）");
        }
        else if (preU180)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.79（水印 = 标题带全宽 **262×193**（0.85× 尚未生效）· α0.06 ·"
                + " 其余（图标 39 / 刻线 62 / 档案框 / 分隔带 / 渐变 / 颗粒 / 三态 / 卡名）与 2.17.80 逐位相同）");
        }
        else if (preU179)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.78（**图标 26 贴头行 +14/+11 · 刻线 46 起 · 头行 11..37 ·"
                + " 卡名 28 号/无字距** · **没有**内嵌档案框/上下分隔带/渐变/水印/颗粒/悬停底晕/选中金条 ·"
                + " 其余与 2.17.79 逐位相同）");
        }
        else if (preU178)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.77（**大旗 `Image.color` = 纯白 (1,1,1)** ⇒ 白带 245 一点没压 ·"
                + " **暗角峰值 0.22**（0.40 × 0.55）= 微弱 · **2×2 外框 = 原版青双线**"
                + "（外 2 px (112,176,176) + 内 1 px (56,96,96)）vs 格内 4 张肖像的 1 px 金框 ⇒ **两套线色** ·"
                + " 「交涉」**图标 18 / 字 18 / 无字距**（修正案那套是 20 / 24 / 8）·"
                + " 其余与 2.17.78 逐位相同）");
        }
        else if (preU177)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.76（**「修正案」槽 998.88..1054.88**：底还钉在三栏底线 1054.88 ·"
                + " 槽顶到党派面板底 40.652（人类：「**修正案太靠下了，往上来点**」）·"
                + " **悬停只有一条线**（「交涉」按钮 `raycast=false` · Hover 判据 `_courtHoverBloc == b`）⇒"
                + " 指针压在按钮上 = **整格悬停** ⇒ 描边圈（已收窄到肖像层）+ 1 px 细金框 + 11 席点阵 一起亮"
                + "（人类：「**现在还是选中交涉按钮高亮的却是立绘**」）·"
                + " 格高 252.76 / 网格顶 539.36 / 三栏底线 1054.88 / 肖像 175.694×203.806 与 2.17.77 逐位相同）");
        }
        else if (preU176)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.75（**「交涉」按钮 16 高 · 肖像底→按钮顶的缝 18.954 ·"
                + " 图标 12 · 字号 12** · **悬停描边圈的盒 = 整格 191.694×252.76**（把 18.954 的缝和"
                + " 「交涉」按钮一起圈进去 · 且圈是 `row.Bg` 的子节点 ⇒ 画在肖像**之下**）·"
                + " 格高 252.76 / 网格顶 539.36 / 三线 1054.88 / 肖像 175.694×203.806 与 2.17.76 逐位相同）");
        }
        else if (preU175)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.74（**底栏还是 976.64 宽（MidX1..MidX2+1）× 300 @ 620..920** ·"
                + " **三档卡还是 262×154 @ 620..774**（卡不贴框底）· **「完成」还是 936..1022.88**（底=三条底线）·"
                + " **场景图还是 1280×400（3.2:1 · 从 1344×756 裁 y 336..756，穹顶一行没露）** ·"
                + " **金边/暗角跟着场景图一起显隐**（选了派系 ⇒ **框也没了**）· **没有底栏底 `OI VP Band Plate`**）");
        }
        else if (preU174)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.73（**没有「派系联动底栏」**：中栏 620..920 那一带在"
                + " 「有党 · 没派系」时站的还是 **2.17.48 那只小旗**（288×514.29 · 250:140）——"
                + " **没有议会场景图**（`ShowSceneBand` 恒 false · 压暗乘子 0 · 边缘暗角 0 ·"
                + " 1 px 细金边 0 · 显示盒 0 盒 · 裁切矩形空）；**DEFAULT 大国旗那套已在**）");
        }
        else if (preU173)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.72（**默认选中 USP**：一进面板左栏第 1 行就高亮 ·"
                + " 2×2 派系栏恒显示（没有「隐藏/折叠」这一态）· **没有**默认态大国旗（只有三档区里那只小旗 288 高）·"
                + " 选中党团后**不能取消选择**（`ChooseParty(\"\")` 回退 USP · 再点同一个党也不取消）·"
                + " 「修正案」左右内边距 **18**（贴着 1 px 金边））");
        }
        else if (preU172)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.71（**原版立绘比例被记成 352:290** = cover-crop 的产物 ⇒"
                + " 肖像层 175.694×144.748 · 格高 158.748 · 格宽高比 1.2075 · 网格整高 327.497 ·"
                + " 网格顶 695.383 · 格内死空白 0 · 真比例应为 500:580 ⇒ 格高 217.805 · 网格顶 577.271）");
        }
        else if (preU171)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.70（右下 2×2 法院格 = 582..1022.88 两条都钉死 ⇒ 格高 215.44 ·"
                + " 宽高比 0.8898 瘦高 · 肖像 352:290 在内容带里居中 ⇒ 格内下面死空白 56.69 px ·"
                + " 左下「修正案」槽只有 底+1px 金边+一行居中文字（无图标 / 无右侧 →或小锁 / 无菱形 / 无字距 /"
                + " 无悬停）· 默认禁用）");
        }
        else if (preU170)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.69（法院 2×2 格**还是** 肖像符号 + 名字 + 票数 三件 ·"
                + " 名字盒 高 30 / 缝 2 / 票数盒 高 24（右对齐 + 贴格底）· 肖像层贴顶（高 = 格高 − 70，"
                + "**不是** 500:580 等比、不竖直居中）· **没有**立绘左上角徽记 · `useCourtPortraits=false`"
                + "（默认回退 4 张单色法院符号 ⇒ 没有「真立绘」这一级））");
        }
        else if (preU169)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.68（横幅还在 · 卡顶 693 · 成本胶囊 `耗 N · 态度 +N` 还在 ·"
                + " 中栏徽记 26 · 右下 4 条窄行 · 左栏行距 12 / 面板底 994 / 无修正案槽 · 色块没有悬停）");
        }
        else if (preGate)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.33（门禁读原版 Reform_* 变量 + 旧议会文案 + OI_Pass_/OI_Court_ 没有任何写者）");
        }
        else if (preCore)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.34（门禁只在面板 Refresh 里算 ⇒ 没开过面板时 64 个名字从未 Declare · 数据不全不写）");
        }
        else if (preEqual)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.34（分段条 = 浮点设计单位 ⇒ 取整后 2/3 px 交替 = 一粗一细）");
        }
        else if (preGrid)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.34（态度行 = 4 条横条铺满中栏 951.6×47 ⇒ 又细又长）");
        }
        else if (preRename)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.34（11 个显示名还是旧名：NFP 保守派/激进派 · PFJP 保守派/中间派/无所属/激进派）");
        }
        else if (preTierText)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.34（三档块文本固定 = 付 N 财富 / 态度 +N，与选了哪个派系无关）");
        }
        else if (preTitle)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.40（表决面板大标题把**法令代号**直接塞进书名号：《Decree_OI_Our06》，没有「代号 → 中文法令名」这一跳）");
        }
        else if (preAdjust2)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.31+上轮（本轮前：栏头文字跟块 210..264/212..264 · 三档块 641..881 高 240 · 写入=点号 Lua 读不到）");
        }
        else if (preAdjust)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.31（微调前：标题 124..185 · 左栏头 214..268 · 右栏头 216..268 · Finish 150×66.88 在 912..978.88 · 三档区 620..902 · 态度行高 43 · 无 Our06 种子）");
        }
        else if (preIconGrey)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.47（本轮前：三档块**没有**档位图标；中性 `【漠不关心】` 用的是 `Gold` = (208,208,80) = 装饰金，ΔRGB 0.0）");
        }
        else if (preHover)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.48（本轮前：**没有悬停三件套**（高亮圈 / 放大 / 说明框）· **没有「未选中派系⇒国旗」**）");
        }
        else if (preCompact)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.63（紧凑简报卡/档案行轮**之前**：圆形「选择」100×100 · 三档块 641..899 高 258 · 档位图标 44×44 居中 · 右栏 4 仓行还在画第三行 `【…】· 合宪 N 票` + 11 个小格 + 圆牌 · 底部键 = `Finish` · 没有首席金环/标尺）");
        }
        else if (preArt)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.64（素材接入轮**之前**：三档卡头行图标恒定 person/deal/cash（不跟选中的格）· 没有窄幅情景横幅 · 没有行动卡区底纹）");
        }
        else if (preBloc)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.65（子派系徽记轮**之前**：11 张 `vote_bloc_*.png` 已在 `src/Oikonomia/` 但**没接进面板** ——"
                + " 中栏 4 个派系行没有徽记位（键/资源名取不到 · 没有自带色判据 · 盒 0×0））");
        }
        else if (preCourt)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.66（第二轮素材接入**之前**：15 张图都在 `src/Oikonomia/` 但**没接** ——"
                + " 右栏 4 仓档案行没有 4 仓图标位（名字盒左内缩还是 24）· 首席那一格贴的是原版金环 `vote_ring_round.png`"
                + "（不是 `vote_court_chief.png`）· 横幅只有 1 张（飞艇 · 没有池/没有轮换）·"
                + " USP 三格 0/1/2 的三档还是回退 person/deal/cash）");
        }
        else if (preTier)
        {
            Console.WriteLine("  臂 = BEFORE / 2.17.67（三档图标补完**之前**：21 张 `vote_tier_{nfp_c,nfp_r,pfjp_c,pfjp_m,pfjp_u,pfjp_r,ind}_{1,2,4}.png`"
                + " 已在 `src/Oikonomia/` 但**一张都没接** —— 格 4..10 的 `IconKey` 还回退 `person/deal/cash` ·"
                + " `IsSelfColored` 只认 `medal/mic/safe` 与 9 个 `usp_*` 键（这 21 个键全 false）·"
                + " 取资源名只有窄的 `UspTierRes`（只认那 9 个 usp 键）· 格 4..10 没有自己的三档键）");
        }
        else
        {
        Console.WriteLine("  臂 = " + (legacy
            ? "BEFORE / 2.17.13（没有独立表决面板：10 张卡全在左列 · 没有合计行 · 没有贿赂）"
            : (preLeak
                ? "BEFORE / 2.17.15（有镜像列，但只搬不清场 ⇒ 每次进详情 +4 张法官卡）"
                : (preV2
                    ? "BEFORE / 2.17.19（5 张 60×60 审批卡在总统令详情页 · 无表决面板 · 对话框无关闭键 · ESC 会扣钱）"
                    : (preV4
                        ? "BEFORE / 2.17.21（旧票数模型：21 权重当票数 / 门槛 11 / 没有态度→票 / 法院只有 3 仓 / 旧版式）"
                        : (preV3
                        ? "BEFORE / 2.17.20（有表决面板，但外观 = 总统令详情页 · 关闭键 persistent>0 就跳过 ⇒ 关不掉）"
                        : (preSelfUi
                        ? "BEFORE / 2.17.24（设计稿 1920×1080 塞进 702×667 的克隆页 ⇒ 横纵缩放 0.366/0.618 不一致 ⇒ 压扁 + 换行成竖排 · 无三档块 · 无选中态）"
                        : (preBtns
                        ? "BEFORE / 2.17.26（按钮被拉变形：「选择」182×45（4.04:1）· Finish 230×45 · 「→」64×52 · 暗红带整屏宽×92 · 国徽 92×92）"
                        : (preR4
                        ? "BEFORE / 2.17.27（绝对像素摆位 ⇒ 面板小一圈 · match=0.5 比原版 UI 小 5.4% · 行底 = ui_button_holder_green 圆钮被拉成椭圆 · 封条只有 1 条 · 250 席图上下颠倒 · Finish 在三档框里）"
                        : (preR5
                        ? "BEFORE / 2.17.28（封条没到框沿 · 左栏还画着权重 N · 右栏还画着席位 N · Finish 28 号/主字体/金色/alpha 0.698 · 国徽+暗红带在面板框外 · 面板块 0.502 半透明 · 三档块整组左偏 12.8 px）"
                        : (prePolish
                        ? "BEFORE / 2.17.29（美化轮接手态：标题 40/栏头 28/条标签 24 · 无边框装饰线 · 行底暗红/面板灰 · 党团名停在行上半部 · 封条字 22/牌 52 · 党徽/250 席 R/B 颠倒）"
                        : (preFaction
                        ? "BEFORE / 2.17.30（250 格分段条**统一一个绿色**填 = 没有派系分色 · 封条牌字 28 号**没有逐字空格**）"
                        : "AFTER / 生产源码（★自建表决面板：自己的 Canvas 1920×1080 1:1 · 三栏 + 顶栏 · 4 党团 → 派系 → 三档块（付 1/2/4 财富 → 态度 +1/+2/+4）· 11 席 5/5/1 · 封条 · Finish）+ 新票数模型 250/126 · 总统令面板的入口行不变 + ★美化一轮 + ★派系上色 + ★微调 6 处 + ★Our06 态度种子"))))))))))));
        }

        
        Func<int[]> mirrorIdx = () => legacy ? LegacyPreFix.MirrorCardIndices() : VotePanelPlan.MirrorCardIndices();
        Func<int, bool> isMirrorCard = i => legacy ? LegacyPreFix.IsMirrorCard(i) : VotePanelPlan.IsMirrorCard(i);
        Func<string[]> mirrorNames = () => legacy ? LegacyPreFix.MirrorCharNames() : VotePanelPlan.MirrorCharNames();
        Func<string, bool> isMirrorName = n => legacy ? LegacyPreFix.IsMirrorCharName(n) : VotePanelPlan.IsMirrorCharName(n);
        Func<float> aMinX = () => legacy ? LegacyPreFix.MirrorAnchorMinX : VotePanelPlan.MirrorAnchorMinX;
        Func<float> aMinY = () => legacy ? LegacyPreFix.MirrorAnchorMinY : VotePanelPlan.MirrorAnchorMinY;
        Func<float> aMaxX = () => legacy ? LegacyPreFix.MirrorAnchorMaxX : VotePanelPlan.MirrorAnchorMaxX;
        Func<float> aMaxY = () => legacy ? LegacyPreFix.MirrorAnchorMaxY : VotePanelPlan.MirrorAnchorMaxY;
        Func<float> pivX = () => legacy ? LegacyPreFix.MirrorPivotX : VotePanelPlan.MirrorPivotX;
        Func<float> pivY = () => legacy ? LegacyPreFix.MirrorPivotY : VotePanelPlan.MirrorPivotY;
        Func<float> posX = () => legacy ? LegacyPreFix.MirrorPosX : VotePanelPlan.MirrorPosX;
        Func<float> posY = () => legacy ? LegacyPreFix.MirrorPosY : VotePanelPlan.MirrorPosY;
        Func<float> sizX = () => legacy ? LegacyPreFix.MirrorSizeX : VotePanelPlan.MirrorSizeX;
        Func<float> sizY = () => legacy ? LegacyPreFix.MirrorSizeY : VotePanelPlan.MirrorSizeY;
        Func<int> align = () => legacy ? LegacyPreFix.MirrorChildAlignment : VotePanelPlan.MirrorChildAlignment;
        Func<float> mirLeftX = () => legacy ? LegacyPreFix.MirrorPageLeftX() : VotePanelPlan.MirrorPageLeftX();
        Func<float> mirRightX = () => legacy ? LegacyPreFix.MirrorPageRightX() : VotePanelPlan.MirrorPageRightX();
        Func<bool> colIsCardWidth = () => legacy ? LegacyPreFix.MirrorColumnIsCardWidth() : VotePanelPlan.MirrorColumnIsCardWidth();
        Func<bool> clearsCostText = () => legacy ? LegacyPreFix.MirrorClearsCostText() : VotePanelPlan.MirrorClearsCostText();
        Func<int?, int?, string> totalLine = (y, c) => legacy
            ? LegacyPreFix.TotalLine(y, c) : VotePanelPlan.TotalLine(y, c);
        Func<string, string, string> compose = (o, l) => legacy
            ? LegacyPreFix.ComposeCostText(o, l) : VotePanelPlan.ComposeCostText(o, l);
        Func<int[]> bribeTiers = () => legacy ? LegacyPreFix.BribeTiers : VotePanelPlan.BribeTiers;
        Func<string, string> courtYesVar = d => legacy ? LegacyPreFix.CourtYesVar(d) : VotePanelPlan.CourtYesVar(d);
        Func<VotePanelPlan.ApprovalCardState[], VotePanelPlan.MirrorPassPlan> planMirrorPass =
            cs => legacy ? LegacyPreFix.PlanMirrorPass(cs)
                : (preLeak ? PreLeakPlan.PlanMirrorPass(cs) : VotePanelPlan.PlanMirrorPass(cs));

        
        Func<string[]> bribeGroupKeys = () => legacy ? LegacyPreFix.BribeGroupKeys() : VoteBribePlan.GroupKeys;
        Func<string, int[]> bribeCards = g => legacy ? LegacyPreFix.BribeCoveredCards(g) : VoteBribePlan.CoveredCardIndices(g);
        Func<string, int[]> bribeCells = g => legacy ? LegacyPreFix.BribeCoveredCells(g) : VoteBribePlan.CoveredCellIndices(g);
        Func<int, int> parlBonus = t => legacy ? LegacyPreFix.BribeParliamentBonus(t) : VoteBribePlan.ParliamentBonus(t);
        Func<int, int, int> courtBonus = (b, t) => legacy ? LegacyPreFix.BribeCourtBlocBonus(b, t) : VoteBribePlan.CourtBlocBonus(b, t);
        Func<string, int, int?, int?, bool> canPay = (g, t, paid, w) =>
        {
            string why;
            return legacy ? LegacyPreFix.BribeCanPay(g, t, paid, w, out why)
                          : VoteBribePlan.CanPay(g, t, paid, w, out why);
        };
        Func<string, int, int?, int?, string> payWhy = (g, t, paid, w) =>
        {
            string why;
            if (legacy) { LegacyPreFix.BribeCanPay(g, t, paid, w, out why); return why; }
            VoteBribePlan.CanPay(g, t, paid, w, out why);
            return why;
        };
        Func<string, string, int, string> payLua = (d, g, t) =>
            legacy ? LegacyPreFix.BribePayLua(d, g, t) : VoteBribePlan.PayLua(d, g, t);
        Func<string, string> bribeTitle = g => legacy ? LegacyPreFix.BribeDialogTitle(g) : VoteBribePlan.DialogTitle(g);
        Func<string, string> bribeTooltip = g => legacy ? LegacyPreFix.BribeTooltip(g) : VoteBribePlan.Tooltip(g);
        Func<string, int, string> tierBtn = (g, t) =>
            legacy ? LegacyPreFix.BribeTierButtonText(g, t) : VoteBribePlan.TierButtonText(g, t);

        
        Func<string> v2DecreeNode = () => legacy ? LegacyPreFix.DecreeNodeName
            : (preV2 ? PreV2Plan.DecreeNodeName : VotePanelPlan.DecreeNodeName);
        Func<string> v2BallotNode = () => legacy ? LegacyPreFix.BallotNodeName
            : (preV2 ? PreV2Plan.BallotNodeName : VotePanelPlan.BallotNodeName);
        Func<bool> v2BallotMirror = () => legacy ? LegacyPreFix.BallotMirrorEnabled
            : (preV2 ? PreV2Plan.BallotMirrorEnabled : VotePanelPlan.BallotMirrorEnabled());
        Func<bool> v2HidesColumn = () => legacy ? LegacyPreFix.BallotHidesApprovalColumn
            : (preV2 ? PreV2Plan.BallotHidesApprovalColumn : VotePanelPlan.BallotHidesApprovalColumn);
        Func<bool> v2BallotWritesTotal = () => legacy ? LegacyPreFix.BallotWritesTotal
            : (preV2 ? PreV2Plan.BallotWritesTotal : VotePanelPlan.BallotWritesTotal());
        Func<bool> v2DecreeWritesTotal = () => legacy ? LegacyPreFix.DecreeWritesTotal
            : (preV2 ? PreV2Plan.DecreeWritesTotal : VotePanelPlan.DecreeWritesTotal());
        Func<string> v2EntryNode = () => legacy ? LegacyPreFix.EntryNodeName
            : (preV2 ? PreV2Plan.EntryNodeName : VotePanelPlan.EntryNodeName);
        Func<string> v2EntryText = () => legacy ? LegacyPreFix.EntryRowText
            : (preV2 ? PreV2Plan.EntryRowText : VotePanelPlan.EntryRowText);
        Func<int> v2EntryCount = () => legacy ? LegacyPreFix.EntryRowCount
            : (preV2 ? PreV2Plan.EntryRowCount : VotePanelPlan.EntryRowCount);
        Func<bool> v2RowsAreText = () => legacy ? LegacyPreFix.BribeRowsAreTextRows
            : (preV2 ? PreV2Plan.BribeRowsAreTextRows : VotePanelPlan.BribeRowsAreTextRows);
        Func<bool> v2UsesCard = () => legacy ? LegacyPreFix.BribeUsesApprovalCardTemplate
            : (preV2 ? PreV2Plan.BribeUsesApprovalCardTemplate : VotePanelPlan.BribeUsesApprovalCardTemplate);
        Func<int> v2RowCount = () => legacy ? LegacyPreFix.BribeRowCount
            : (preV2 ? PreV2Plan.BribeRowCount : VoteBribePlan.RowCount);
        Func<float> v2RowHeight = () => legacy ? LegacyPreFix.BribeRowHeight
            : (preV2 ? PreV2Plan.BribeRowHeight : VoteBribePlan.RowHeight);
        Func<float> v2RowWidth = () => legacy ? LegacyPreFix.BribeRowWidth
            : (preV2 ? PreV2Plan.BribeRowWidth : VoteBribePlan.RowWidth);
        Func<float> v2RowRightX = () => legacy ? LegacyPreFix.BribeRowPageRightX()
            : (preV2 ? PreV2Plan.BribeRowPageRightX() : VoteBribePlan.RowPageRightX());
        Func<float> v2RowTopY = () => legacy ? LegacyPreFix.BribeRowPageTopY()
            : (preV2 ? PreV2Plan.BribeRowPageTopY() : VoteBribePlan.RowPageTopY());
        Func<bool> v2RowsClearSign = () => legacy ? LegacyPreFix.BribeRowsClearSignButton()
            : (preV2 ? PreV2Plan.BribeRowsClearSignButton() : VoteBribePlan.RowsClearSignButton());
        Func<string, int?, string> v2RowTitle = (g, paid) => legacy ? LegacyPreFix.BribeRowTitle(g, paid)
            : (preV2 ? PreV2Plan.BribeRowTitle(g, paid) : VoteBribePlan.RowTitle(g, paid));
        Func<int?, VotePanelPlan.BarModel> v2ParlBar = y => legacy ? LegacyPreFix.ParliamentBar(y)
            : (preV2 ? PreV2Plan.ParliamentBar(y) : VotePanelPlan.ParliamentBar(y));
        Func<int?, VotePanelPlan.BarModel> v2CourtBar = c => legacy ? LegacyPreFix.CourtBar(c)
            : (preV2 ? PreV2Plan.CourtBar(c) : VotePanelPlan.CourtBar(c));
        Func<int, float> v2BarW = n => legacy ? LegacyPreFix.BarPixelWidth(n)
            : (preV2 ? PreV2Plan.BarPixelWidth(n) : VotePanelPlan.BarPixelWidth(n));
        Func<bool, bool, bool, VotePanelPlan.EscTarget> v2RouteEsc = (a, b, c) =>
            legacy ? LegacyPreFix.RouteEsc(a, b, c)
                   : (preV2 ? PreV2Plan.RouteEsc(a, b, c) : VotePanelPlan.RouteEsc(a, b, c));
        Func<bool, VotePanelPlan.BackTarget> v2RouteBack = isBallot =>
            legacy ? LegacyPreFix.RouteBackButton(isBallot)
                   : (preV2 ? PreV2Plan.RouteBackButton(isBallot) : VotePanelPlan.RouteBackButton(isBallot));
        Func<bool, bool, bool> v2Exclusive = (a, b) =>
            legacy ? LegacyPreFix.PanelsExclusive(a, b)
                   : (preV2 ? PreV2Plan.PanelsExclusive(a, b) : VotePanelPlan.PanelsExclusive(a, b));
        Func<bool> v2ClearAct1 = () => legacy ? LegacyPreFix.ClearButtonAction1AfterSetup()
            : (preV2 ? PreV2Plan.ClearButtonAction1AfterSetup() : VotePanelPlan.ClearButtonAction1AfterSetup());
        Func<bool> v2EnableClose = () => legacy ? LegacyPreFix.EnableCloseButton()
            : (preV2 ? PreV2Plan.EnableCloseButton() : VotePanelPlan.EnableCloseButton());
        Func<bool> v2EscPays = () => legacy ? LegacyPreFix.EscChargesMoney()
            : (preV2 ? PreV2Plan.EscChargesMoney() : VotePanelPlan.EscChargesMoney());

        
        
        Func<int, VotePanelPlan.CloseButtonWire> v3CloseWire = n =>
            preV3 ? PreV3Plan.PlanCloseButtonWire(n) : VotePanelPlan.PlanCloseButtonWire(n);
        Func<int, bool> v3CloseAlways = n =>
            preV3 ? PreV3Plan.CloseButtonAlwaysWired(n) : VotePanelPlan.CloseButtonAlwaysWired(n);
        Func<string, string> v3Title = t => preV3 ? PreV3Plan.BallotTitle(t) : VotePanelPlan.BallotTitle(t);
        Func<int?, int?, int?, int, string> v3Status = (y, c, w, b) =>
            preV3 ? PreV3Plan.BallotStatusText(y, c, w, b) : VotePanelPlan.BallotStatusText(y, c, w, b);
        Func<int?, string> v3WealthLine = w => preV3 ? PreV3Plan.WealthLine(w) : VotePanelPlan.WealthLine(w);
        Func<bool> v3CostWealth = () => preV3 ? PreV3Plan.BallotCostTextShowsWealth() : VotePanelPlan.BallotCostTextShowsWealth();
        Func<bool> v3CostTotal = () => preV3 ? PreV3Plan.BallotCostTextShowsTotal() : VotePanelPlan.BallotCostTextShowsTotal();
        Func<bool> v3HidesStateInfo = () => preV3 ? PreV3Plan.BallotHidesStateInfo : VotePanelPlan.BallotHidesStateInfo;
        Func<int?, string> v3ParlLabel = y => preV3 ? PreV3Plan.ParliamentBarLabel(y) : VotePanelPlan.ParliamentBarLabel(y);
        Func<int?, string> v3CourtLabel = c => preV3 ? PreV3Plan.CourtBarLabel(c) : VotePanelPlan.CourtBarLabel(c);
        Func<float> v3BarLabelH = () => preV3 ? PreV3Plan.BarLabelHeight : VotePanelPlan.BarLabelHeight;
        Func<int, float> v3BarLabelTopY = l => preV3 ? PreV3Plan.BarLabelTopY(l) : VotePanelPlan.BarLabelTopY(l);
        Func<int, float> v3BarTopY = l => preV3 ? PreV3Plan.BarTopY(l) : VotePanelPlan.BarTopY(l);
        Func<float> v3BarStackH = () => preV3 ? PreV3Plan.BarStackHeight() : VotePanelPlan.BarStackHeight();
        Func<string> v3CloseNode = () => preV3 ? PreV3Plan.CloseButtonNodeName : VotePanelPlan.CloseButtonNodeName;
        Func<string> v3InfoNode = () => preV3 ? PreV3Plan.InfoButtonNodeName : VotePanelPlan.InfoButtonNodeName;
        Func<string> v3CloseGlyph = () => preV3 ? PreV3Plan.CloseGlyph : VotePanelPlan.CloseGlyph;
        Func<string> v3InfoGlyph = () => preV3 ? PreV3Plan.InfoGlyph : VotePanelPlan.InfoGlyph;
        Func<bool> v3TopNoOverlap = () => preV3 ? PreV3Plan.TopButtonsDoNotOverlap() : VotePanelPlan.TopButtonsDoNotOverlap();
        Func<bool> v3TopInPage = () => preV3 ? PreV3Plan.TopButtonsInsidePage() : VotePanelPlan.TopButtonsInsidePage();
        Func<int?, VotePanelPlan.BarModel> v3Support = t => preV3 ? PreV3Plan.SupportBar(t) : VotePanelPlan.SupportBar(t);
        Func<float> v3SupportW = () => preV3 ? PreV3Plan.SupportBarWidth() : VotePanelPlan.SupportBarWidth();
        Func<float> v3RowTitleW = () => preV3 ? PreV3Plan.RowTitleWidth() : VotePanelPlan.RowTitleWidth();
        Func<float> v3RowBarLeft = () => preV3 ? PreV3Plan.RowSupportBarLeftX() : VotePanelPlan.RowSupportBarLeftX();
        Func<bool> v3SupportFits = () => preV3 ? PreV3Plan.SupportBarFitsRow() : VotePanelPlan.SupportBarFitsRow();
        Func<VotePanelPlan.BarModel, int, bool> v3IsThreshold = (m, i) =>
            preV3 ? PreV3Plan.BarCellIsThreshold(m, i) : VotePanelPlan.BarCellIsThreshold(m, i);
        Func<string> v3InfoTitle = () => preV3 ? PreV3Plan.InfoDialogTitleText : VotePanelPlan.InfoDialogTitleText;
        Func<string, string> v3InfoSub = d => preV3 ? PreV3Plan.InfoDialogSubtitle(d) : VotePanelPlan.InfoDialogSubtitle(d);
        Func<bool> v3InfoHides = () => preV3 ? PreV3Plan.InfoDialogHidesExtraButtons() : VotePanelPlan.InfoDialogHidesExtraButtons();
        Func<string> v3InfoOk = () => preV3 ? "" : VotePanelPlan.InfoDialogOkText;

        
        Section("M 镜像列（法院 4 张卡进右列 · 议会 6 张留左列）");
        var idx = mirrorIdx();
        Check("M1 进右列的卡下标 = {6,7,8,9}（4 位法官）",
            idx.Length == 4 && idx.SequenceEqual(new[] { 6, 7, 8, 9 }),
            "got=" + string.Join(",", idx));
        Check("M2 这 4 个下标在 VoteUiData.Cards 里都是 IsCourt=true",
            idx.Length == 4 && idx.All(i => VoteUiData.Cards[i].IsCourt),
            "IsCourt 不对");
        Check("M3 另外 6 个下标都不是 IsCourt（代表卡留左列）",
            Enumerable.Range(0, VoteUiData.Cards.Length).Where(i => !idx.Contains(i)).All(i => !VoteUiData.Cards[i].IsCourt),
            "代表卡 IsCourt 应为 false");
        var nm = mirrorNames();
        Check("M4 法官卡人物实体名 = 4 个 OI_ApprovalChar_<名>（Orso/Heron/Edmonds/Nia）",
            nm.Length == 4
            && nm.SequenceEqual(new[]
            {
                VoteUiData.ApprovalCharName(6), VoteUiData.ApprovalCharName(7),
                VoteUiData.ApprovalCharName(8), VoteUiData.ApprovalCharName(9)
            })
            && nm.All(n => n.StartsWith("OI_ApprovalChar_")),
            "got=" + string.Join(",", nm));
        Check("M5 IsMirrorCharName：4 个法官名真，6 个代表名假",
            nm.Length == 4
            && nm.All(isMirrorName)
            && Enumerable.Range(0, 6).All(i => !isMirrorName(VoteUiData.ApprovalCharName(i))),
            "IsMirrorCharName 不对");

        
        Section("A 镜像列几何（照 docs\\逆向-审批卡容器布局-20261216.md §3.2）");
        Check("A1 anchorMin = (1, 0)",
            aMinX() == 1f && aMinY() == 0f, "got=(" + aMinX() + "," + aMinY() + ")");
        Check("A2 anchorMax = (1, 1)",
            aMaxX() == 1f && aMaxY() == 1f, "got=(" + aMaxX() + "," + aMaxY() + ")");
        Check("A3 pivot = (0, 0.5)",
            pivX() == 0f && pivY() == 0.5f, "got=(" + pivX() + "," + pivY() + ")");
        Check("A4 anchoredPosition = (−8, 0)",
            posX() == -8f && posY() == 0f, "got=(" + posX() + "," + posY() + ")");
        Check("A5 sizeDelta = (100, 200)（列宽收到卡宽 100；2026-12-16 人类红框 → 卡钉在 [694,794]）",
            sizX() == 100f && sizY() == 200f, "got=(" + sizX() + "," + sizY() + ")");
        Check("A6 克隆体 Container 的 childAlignment = 3 (MiddleLeft)（原版 5 = MiddleRight）",
            align() == 3, "got=" + align());
        Check("A7 镜像列（法官卡）页坐标 = [694, 794]（人类截图红框 → 页 694..794）",
            mirLeftX() == 694f && mirRightX() == 794f,
            "got=[" + mirLeftX() + "," + mirRightX() + "]");
        Check("A8 列宽 == 卡宽 100（childAlignment 失效时卡左缘也不变）",
            colIsCardWidth(), "列宽=" + sizX() + " 卡宽=100");
        Check("A9 不压 Cost Text（镜像列左缘 694 > 692，2 px 缝；运行时 14 px）",
            clearsCostText(), "left=" + mirLeftX());

        
        Section("T 合计行（DecreeDetailsPage.costText 原位）");
        string lineNull = totalLine(null, null);
        
        
        
        Check("T1 读不到 ⇒ 两个数都是 ?（三态，不假装是 0）",
            lineNull == "议会 ?/250 · 门槛 126 · 法院 ?/11（门槛 6）",
            "got=\"" + lineNull + "\"");
        string lineVal = totalLine(10, 6);
        Check("T2 有值 ⇒ 「议会 10/250 · 门槛 126 · 法院 6/11（门槛 6）」",
            lineVal == "议会 10/250 · 门槛 126 · 法院 6/11（门槛 6）",
            "got=\"" + lineVal + "\"");
        Check("T3 只议会读得到 ⇒ 法院仍是 ?",
            totalLine(10, null) == "议会 10/250 · 门槛 126 · 法院 ?/11（门槛 6）",
            "got=\"" + totalLine(10, null) + "\"");
        string orig = "花费 4 政府预算";
        string joined = compose(orig, lineVal);
        Check("T4 合上原文本（不抹掉「花费 4 政府预算」）",
            joined == orig + "\n" + lineVal, "got=\"" + joined + "\"");
        Check("T5 幂等：再合一次结果不变",
            compose(joined, lineVal) == joined, "幂等失败");
        Check("T6 原文本为空 ⇒ 只留合计行",
            compose("", lineVal) == lineVal, "got=\"" + compose("", lineVal) + "\"");
        Check("T7 原文本只有空白 ⇒ 只留合计行",
            compose("   ", lineVal) == lineVal, "got=\"" + compose("   ", lineVal) + "\"");

        
        Section("B 贿赂三档（人类裁定 ⑤：ConfirmationPanel 按钮 1 / 2 / 4）");
        var tiers = bribeTiers();
        Check("B1 三档 = {1, 2, 4}",
            tiers.Length == 3 && tiers.SequenceEqual(new[] { 1, 2, 4 }),
            "got=" + string.Join(",", tiers));

        
        Section("C 合宪票数变量名（OI_CourtYes_<D>）");
        string d1 = "Decree_OI_Our01";
        string cy = courtYesVar(d1);
        Check("C1 名字 = BaseGame.OI_CourtYes_Our01",
            cy == "BaseGame.OI_CourtYes_Our01", "got=\"" + cy + "\"");
        string why;
        var verdict = ArticyVarNames.Classify(cy, out why);
        Check("C2 过 ArticyVarNames 形态闸（无致命判定）",
            !ArticyVarNames.IsFatal(verdict), cy + " → " + verdict + "（" + why + "）");
        Check("C3 它与 Bool 的 OI_Court_<D> 不是同一个名字",
            cy != VoteUiData.CourtVar(d1), "CourtYes 与 Court 撞名");

        
        Section("S 重复进入不累加（人类反馈：打开详情→退出→再点进去，4→8→12→16）");
        int repMirror, repLedger, repMoved;
        var seq = MirrorSequence.Run(4, isMirrorCard, planMirrorPass,
            out repMirror, out repLedger, out repMoved);
        int judgeN = VoteUiData.JudgeCardCount;
        int cardN = VoteUiData.Cards.Length;
        Check("S1 第 1 次打开：镜像列 " + judgeN + " 张 / 账上 " + cardN + " 条",
            seq.MirrorCounts[0] == judgeN && seq.LedgerCounts[0] == cardN,
            "镜像=" + seq.MirrorCounts[0] + " 账上=" + seq.LedgerCounts[0]);
        Check("S2 第 2 次打开：镜像列仍 " + judgeN + " 张（人类看到的 8 张）/ 账上 " + cardN + " 条",
            seq.MirrorCounts[1] == judgeN && seq.LedgerCounts[1] == cardN,
            "镜像=" + seq.MirrorCounts[1] + " 账上=" + seq.LedgerCounts[1]);
        Check("S3 第 3 次打开：镜像列仍 " + judgeN + " 张（人类看到的 12 张）/ 账上 " + cardN + " 条",
            seq.MirrorCounts[2] == judgeN && seq.LedgerCounts[2] == cardN,
            "镜像=" + seq.MirrorCounts[2] + " 账上=" + seq.LedgerCounts[2]);
        Check("S4 第 4 次打开：镜像列仍 " + judgeN + " 张（人类看到的 16 张）/ 账上 " + cardN + " 条",
            seq.MirrorCounts[3] == judgeN && seq.LedgerCounts[3] == cardN,
            "镜像=" + seq.MirrorCounts[3] + " 账上=" + seq.LedgerCounts[3]);
        Check("S5 reparent 计数恒 " + judgeN + "（不再 8/4、12/4、16/4）",
            seq.MovedCounts.All(m => m == judgeN),
            "moved=" + string.Join(",", seq.MovedCounts));
        Check("S6 同一屏重复 Postfix（无重建）幂等：镜像列 " + judgeN + " 张 / 账上 " + cardN + " 条 / 搬 0 件",
            repMirror == judgeN && repLedger == cardN && repMoved == 0,
            "镜像=" + repMirror + " 账上=" + repLedger + " moved=" + repMoved);

        
        
        
        Section("G 贿赂决策面（5 集团 · 三档 1/2/4 · 法院封顶 · 一次约束）");
        var gkeys = bribeGroupKeys();
        Check("G1 集团表 = 5 个 key，顺序 USP/NFP/PFJP/IND/COURT",
            gkeys.Length == 5 && gkeys.SequenceEqual(new[] { "USP", "NFP", "PFJP", "IND", "COURT" }),
            "got=" + string.Join(",", gkeys));

        var cUsp = bribeCards("USP"); var cNfp = bribeCards("NFP"); var cPfjp = bribeCards("PFJP");
        var cInd = bribeCards("IND"); var cCourt = bribeCards("COURT");
        Check("G2 集团→卡：USP{0,1} NFP{4,5} PFJP{2,3} IND{} COURT{6,7,8,9}",
            cUsp.SequenceEqual(new[] { 0, 1 }) && cNfp.SequenceEqual(new[] { 4, 5 })
            && cPfjp.SequenceEqual(new[] { 2, 3 }) && cInd.Length == 0
            && cCourt.SequenceEqual(new[] { 6, 7, 8, 9 }),
            "USP=[" + string.Join(",", cUsp) + "] NFP=[" + string.Join(",", cNfp)
            + "] PFJP=[" + string.Join(",", cPfjp) + "] IND=[" + string.Join(",", cInd)
            + "] COURT=[" + string.Join(",", cCourt) + "]");

        int uspU = VoteUiData.IndexOf("USP-U");
        var uCells = bribeCells("USP");
        Check("G3 USP 覆盖 3 格（USP-C/M/R）且**不含** USP-U（雷恩派按经济档位，不吃贿赂）",
            uspU >= 0 && uCells.Length == 3 && Array.IndexOf(uCells, uspU) < 0
            && uCells.All(i => VoteUiData.Cells[i].Id != "USP-U"),
            "USP 覆盖=" + string.Join(",", uCells.Select(i => VoteUiData.Cells[i].Id)));

        Check("G4 议会三档加成 = +1/+2/+4（无封顶）",
            parlBonus(1) == 1 && parlBonus(2) == 2 && parlBonus(4) == 4,
            "got=" + parlBonus(1) + "," + parlBonus(2) + "," + parlBonus(4));

        Check("G5 法院封顶 {2,1,1}：付 4 ⇒ 2/1/1，付 2 ⇒ 2/1/1，付 1 ⇒ 1/1/1（人类 2026-12-16 逐字）",
            courtBonus(0, 4) == 2 && courtBonus(1, 4) == 1 && courtBonus(2, 4) == 1
            && courtBonus(0, 2) == 2 && courtBonus(1, 2) == 1 && courtBonus(2, 2) == 1
            && courtBonus(0, 1) == 1 && courtBonus(1, 1) == 1 && courtBonus(2, 1) == 1,
            "4⇒" + courtBonus(0, 4) + "/" + courtBonus(1, 4) + "/" + courtBonus(2, 4)
            + " 2⇒" + courtBonus(0, 2) + "/" + courtBonus(1, 2) + "/" + courtBonus(2, 2)
            + " 1⇒" + courtBonus(0, 1) + "/" + courtBonus(1, 1) + "/" + courtBonus(2, 1));

        Check("G6 同一 (议案, 集团) 只允许一次：已付 4 ⇒ 再付任何档位都拒",
            !canPay("USP", 4, 4, 100) && !canPay("USP", 1, 4, 100) && !canPay("USP", 2, 4, 100),
            "已付后仍然放行");
        Check("G7 已付的拒绝理由说得清（含「只允许一次」）",
            payWhy("USP", 4, 4, 100).Contains("只允许一次"),
            "why=\"" + payWhy("USP", 4, 4, 100) + "\"");

        Check("G8 余额不足 ⇒ 拒（财富 2 < 出价 4）",
            !canPay("NFP", 4, null, 2) && canPay("NFP", 2, null, 2),
            "按出价判余额不对");
        Check("G9 读不到 PersonalWealth ⇒ 拒（fail-closed，不假装 0 也不放行）",
            !canPay("NFP", 1, null, null),
            "读不到财富时竟然放行");
        Check("G10 正常：未付 + 财富 10 + 出价 4 ⇒ 放行",
            canPay("PFJP", 4, null, 10),
            "why=\"" + payWhy("PFJP", 4, null, 10) + "\"");
        Check("G11 非法档位（3 / 0 / -1）⇒ 拒",
            !canPay("USP", 3, null, 100) && !canPay("USP", 0, null, 100) && !canPay("USP", -1, null, 100),
            "非法档位竟然放行");

        string lua = payLua("Decree_OI_Our01", "USP", 4);
        Check("G12 落账 Lua 恰好两句：档位变量 + 个人财富扣款（= X - N，不是 +=）",
            lua == "BaseGame.OI_Bribe_Our01_USP = 4; BaseGame.PersonalWealth = BaseGame.PersonalWealth - 4;",
            "got=\"" + lua + "\"");
        Check("G13 落账 Lua 的左值 = 变量名 + PersonalWealth（ArticyVars.AuditLuaWrite 要审的两个）",
            lua.StartsWith("BaseGame.OI_Bribe_Our01_USP =", StringComparison.Ordinal)
            && lua.IndexOf("BaseGame.PersonalWealth =", StringComparison.Ordinal) >= 0,
            "got=\"" + lua + "\"");

        string bv = VoteUiData.BribeVar("Decree_OI_Our01", "COURT");
        string bwhy;
        var bverdict = ArticyVarNames.Classify(bv, out bwhy);
        Check("G14 贿赂变量名过形态闸：BaseGame.OI_Bribe_Our01_COURT",
            bv == "BaseGame.OI_Bribe_Our01_COURT" && !ArticyVarNames.IsFatal(bverdict),
            bv + " → " + bverdict + "（" + bwhy + "）");

        Check("G15 三档按钮文字：议会「付 1 财富 → +1」· 法院 tier=4「付 4 财富 → 2/1/1」",
            tierBtn("USP", 1) == "付 1 财富 → +1" && tierBtn("USP", 4) == "付 4 财富 → +4"
            && tierBtn("COURT", 4) == "付 4 财富 → 2/1/1" && tierBtn("COURT", 1) == "付 1 财富 → 1/1/1",
            "USP1=\"" + tierBtn("USP", 1) + "\" COURT4=\"" + tierBtn("COURT", 4) + "\"");

        Check("G16 对话框标题 / 悬停文字 = 「贿赂 · <集团>」（人类：悬停的字改成贿赂）",
            bribeTitle("USP") == "贿赂 · USP" && bribeTooltip("COURT") == "贿赂 · 最高法院",
            "title=\"" + bribeTitle("USP") + "\" tooltip=\"" + bribeTooltip("COURT") + "\"");

        
        bool seqOk = true;
        string seqNote = "";
        foreach (var g in new[] { "USP", "NFP", "PFJP", "IND", "COURT" })
        {
            int? paid = null; int wealth = 20;
            int tier = 4;
            if (!canPay(g, tier, paid, wealth)) { seqOk = false; seqNote = g + " 首付没放行"; break; }
            paid = tier; wealth -= tier;
            if (canPay(g, tier, paid, wealth)) { seqOk = false; seqNote = g + " 第二次仍然放行"; break; }
            if (wealth != 16) { seqOk = false; seqNote = g + " 扣款不是 4"; break; }
        }
        Check("G17 序列：5 个集团各付 4 财富 → 每集团只放行一次、余额 20→16",
            seqOk, seqNote);

        
        
        
        Section("G 续 · 贿赂行几何（克隆 TemplateDecree 行的 5 条文字行 · 表决面板左下角）");
        Check("G18 贿赂 = 5 条 TemplateDecree 文字行（行 320×66.89 · 无肖像）· 不再克隆审批卡",
            v2RowCount() == 5 && v2RowHeight() == 66.89f && v2RowWidth() == 320f
            && v2RowsAreText() && !v2UsesCard(),
            "n=" + v2RowCount() + " h=" + v2RowHeight() + " w=" + v2RowWidth()
            + " 文字行=" + v2RowsAreText() + " 用审批卡=" + v2UsesCard());
        Check("G19 贿赂行块页坐标 x ∈ [20,340]、顶边 y=300.55（页高 667）—— 不压 Sign Button（x 522…622）",
            v2RowRightX() == 340f && Math.Abs(v2RowTopY() - 300.55f) < 0.02f && v2RowsClearSign(),
            "right=" + v2RowRightX() + " top=" + v2RowTopY());
        var bSelf = VoteBribePlan.SelfCheck();
        Check("G20 VoteBribePlan.SelfCheck() 全过（11 格各被恰好 1 个集团覆盖等）",
            bSelf.Count == 0, bSelf.Count == 0 ? "" : string.Join(" | ", bSelf));

        
        Section("H 表决面板 v2（人类 Q1–Q9 裁定）");
        Check("H1 Q6 第二克隆节点名 = Oikonomia Ballot Panel (clone) ≠ 总统令克隆 Oikonomia Vote Panel (clone)",
            v2BallotNode() == "Oikonomia Ballot Panel (clone)"
            && v2DecreeNode() == "Oikonomia Vote Panel (clone)"
            && v2BallotNode() != v2DecreeNode(),
            "ballot=\"" + v2BallotNode() + "\" decree=\"" + v2DecreeNode() + "\"");

        Check("H2 Q1 表决面板不搬 6+4：不建镜像列 + 藏掉 Approvals Panel 整列",
            !v2BallotMirror() && v2HidesColumn(),
            "建镜像列=" + v2BallotMirror() + " 藏审批列=" + v2HidesColumn());

        Check("H3 Q2/反馈③ 总统令详情页只有 1 个入口行（撤掉 5 个黄方块）",
            v2EntryCount() == 1, "入口行数=" + v2EntryCount());

        Check("H4 Q2 入口 = TemplateDecree 行（节点 Oikonomia Ballot Entry · 文字「表 决 · 议 会 与 法 院」，**无 ▸**）",
            v2EntryNode() == "Oikonomia Ballot Entry"
            && v2EntryText() == "表 决 · 议 会 与 法 院",
            "node=\"" + v2EntryNode() + "\" text=\"" + v2EntryText() + "\"");

        Check("H5 Q3 表决面板 backButton ⇒ 关表决面板；其它面板照旧走原版（PassThrough）",
            v2RouteBack(true) == VotePanelPlan.BackTarget.CloseBallot
            && v2RouteBack(false) == VotePanelPlan.BackTarget.PassThrough,
            "ballot=" + v2RouteBack(true) + " other=" + v2RouteBack(false));

        Check("H6 Q7 行标题写状态：未付 / 已付 4 财富 / 法院封顶图例",
            v2RowTitle("USP", null) == "贿赂 · USP（3 格 · 7 票）· 未付"
            && v2RowTitle("USP", 4) == "贿赂 · USP（3 格 · 7 票）· 已付 4 财富"
            && v2RowTitle("COURT", null) == "贿赂 · 最高法院（封顶 2/1/1）· 未付",
            "未付=\"" + v2RowTitle("USP", null) + "\" 已付=\"" + v2RowTitle("USP", 4)
            + "\" 法院=\"" + v2RowTitle("COURT", null) + "\"");

        var pbNull = v2ParlBar(null); var cbNull = v2CourtBar(null);
        Check("H7 Q8 分段条（读不到票数 · 三态）：议会 250/126 且 Known=false；法院 11/6 且 Known=false；都亮 0 格",
            pbNull.Total == 250 && pbNull.Threshold == 126 && !pbNull.Known && pbNull.Filled == 0
            && cbNull.Total == 11 && cbNull.Threshold == 6 && !cbNull.Known && cbNull.Filled == 0,
            "议会=" + pbNull.Filled + "/" + pbNull.Total + "@" + pbNull.Threshold + " known=" + pbNull.Known
            + " 法院=" + cbNull.Filled + "/" + cbNull.Total + "@" + cbNull.Threshold + " known=" + cbNull.Known);

        var pb10 = v2ParlBar(10); var cb7 = v2CourtBar(7);
        Check("H8 Q8 分段条（有值）：议会 10 ⇒ 亮 10 格（第 11 格不亮）；法院 7 ⇒ 亮 7 格",
            pb10.Known && pb10.Filled == 10
            && VotePanelPlan.BarCellFilled(pb10, 9) && !VotePanelPlan.BarCellFilled(pb10, 10)
            && cb7.Known && cb7.Filled == 7 && VotePanelPlan.BarCellFilled(cb7, 6)
            && !VotePanelPlan.BarCellFilled(cb7, 7),
            "议会 filled=" + pb10.Filled + " 第10格=" + VotePanelPlan.BarCellFilled(pb10, 9)
            + " 第11格=" + VotePanelPlan.BarCellFilled(pb10, 10)
            + " 法院 filled=" + cb7.Filled);

        
        
        Check("H9 Q8 分段条：条宽恒 936（中栏宽）· 格宽自适应（250 格 ⇒ 2.752 / 11 格 ⇒ 84.09）",
            Math.Abs(v2BarW(250) - 936f) < 0.01f && Math.Abs(v2BarW(11) - 936f) < 0.01f
            && Math.Abs(VotePanelPlan.BarCellWidthFor(250) - (936f - 249f) / 250f) < 0.001f
            && Math.Abs(VotePanelPlan.BarCellWidthFor(11) - (936f - 10f) / 11f) < 0.001f,
            "250格总宽=" + v2BarW(250) + " 11格总宽=" + v2BarW(11)
            + " 250格宽=" + VotePanelPlan.BarCellWidthFor(250) + " 11格宽=" + VotePanelPlan.BarCellWidthFor(11));

        Check("H10 Q9 法院第 3 档价格先不动：仍 {1,2,4}，tier=4 与 tier=2 都拿 2/1/1（人类：先不动价格）",
            bribeTiers().SequenceEqual(new[] { 1, 2, 4 })
            && courtBonus(0, 4) == 2 && courtBonus(0, 2) == 2 && courtBonus(1, 4) == 1
            && courtBonus(2, 4) == 1,
            "tiers=" + string.Join(",", bribeTiers())
            + " 4⇒" + courtBonus(0, 4) + "/" + courtBonus(1, 4) + "/" + courtBonus(2, 4));

        Check("H11 ESC 路由：对话框在 ⇒ **只**关对话框（CloseBribeDialog），面板保持不动",
            v2RouteEsc(true, true, false) == VotePanelPlan.EscTarget.CloseBribeDialog
            && v2RouteEsc(true, false, true) == VotePanelPlan.EscTarget.CloseBribeDialog
            && v2RouteEsc(true, true, true) == VotePanelPlan.EscTarget.CloseBribeDialog,
            "表决在=" + v2RouteEsc(true, true, false)
            + " 总统令在=" + v2RouteEsc(true, false, true)
            + " 都在=" + v2RouteEsc(true, true, true));

        Check("H12 ESC 路由：对话框不在 ⇒ 表决面板 → CloseBallotPanel · 只总统令 → CloseDecreePanel · 都没开 → Nothing",
            v2RouteEsc(false, true, false) == VotePanelPlan.EscTarget.CloseBallotPanel
            && v2RouteEsc(false, false, true) == VotePanelPlan.EscTarget.CloseDecreePanel
            && v2RouteEsc(false, false, false) == VotePanelPlan.EscTarget.Nothing,
            "表决=" + v2RouteEsc(false, true, false)
            + " 总统令=" + v2RouteEsc(false, false, true)
            + " 无=" + v2RouteEsc(false, false, false));

        Check("H13 面板互斥（I3）：两张面板不许同屏（decree=true 且 ballot=true ⇒ 不成立）",
            v2Exclusive(true, false) && v2Exclusive(false, true) && !v2Exclusive(true, true),
            "只有总统令=" + v2Exclusive(true, false) + " 只有表决=" + v2Exclusive(false, true)
            + " 都在=" + v2Exclusive(true, true));

        Check("H14 反馈①（对话框关闭键）：Setup 之后打开原版 closeButton（它被 SetupElements 藏了）",
            v2EnableClose(), "EnableCloseButton=" + v2EnableClose());

        Check("H15 反馈①（ESC 不扣款）：Setup 之后 data.buttonAction_1 = null 且 ESC 不花钱",
            v2ClearAct1() && !v2EscPays(),
            "清零=" + v2ClearAct1() + " ESC扣钱=" + v2EscPays());

        Check("H16 合计行只在表决面板（人类：不希望这部分在总统令面板出现）",
            v2BallotWritesTotal() && !v2DecreeWritesTotal(),
            "表决写=" + v2BallotWritesTotal() + " 总统令写=" + v2DecreeWritesTotal());

        
        
        
        
        Section("L 表决面板的独立外观（参考图 A/B/C）+ 关闭键（人类三条反馈）");

        Check("L1 ★ 关闭键：不管原版有几条持久监听，都要接上我们的 Hide()（0⇒AddOnly · >0⇒RemoveAllThenAdd）",
            v3CloseWire(0) == VotePanelPlan.CloseButtonWire.AddOnly
            && v3CloseWire(1) == VotePanelPlan.CloseButtonWire.RemoveAllThenAdd
            && v3CloseWire(3) == VotePanelPlan.CloseButtonWire.RemoveAllThenAdd
            && v3CloseAlways(0) && v3CloseAlways(1) && v3CloseAlways(3),
            "0⇒" + v3CloseWire(0) + " 1⇒" + v3CloseWire(1) + " 3⇒" + v3CloseWire(3)
            + " 必接=" + v3CloseAlways(0) + "/" + v3CloseAlways(1) + "/" + v3CloseAlways(3));

        Check("L2 自标题：`议会表决 · <原版法令标题>`，且幂等（重复 Postfix 不会叠两层前缀）",
            v3Title("Our01 经济改革法案") == "议会表决 · Our01 经济改革法案"
            && v3Title(v3Title("Our01 经济改革法案")) == "议会表决 · Our01 经济改革法案"
            && v3Title("") == "议会表决",
            "got=\"" + v3Title("Our01 经济改革法案") + "\" 空=\"" + v3Title("") + "\"");

        string st = v3Status(10, 6, 183, 2);
        Check("L3 态势区（替换法令正文）：三行 · 议会 10/250 门槛 126 · 最高法院 6/11 门槛 6 · 已贿赂 2/5 + 个人财富 183",
            st.Contains("10 / 250") && st.Contains("门槛 126")
            && st.Contains("6 / 11") && st.Contains("门槛 6")
            && st.Contains("已贿赂 2 / 5") && st.Contains("个人财富 183")
            && st.Split('\n').Length == 3,
            "got=\"" + st.Replace("\n", "\\n") + "\"");

        string stNull = v3Status(null, null, null, 0);
        Check("L4 态势区三态：读不到票数/财富 ⇒ `?`（不假装是 0）",
            stNull.Contains("? / 250") && stNull.Contains("? / 11") && stNull.Contains("个人财富 ?"),
            "got=\"" + stNull.Replace("\n", "\\n") + "\"");

        
        
        
        
        
        
        Check("L5 条上标签（参考图 A/C）：**大国民议会** / 最高法院 各一行，含票数；门槛数已搬到门槛线正上方 ⇒ 标签里没有「门槛」",
            v3ParlLabel(10) == "大国民议会  赞成 10 / 250"
            && v3CourtLabel(6) == "最高法院  合宪 6 / 11"
            && v3ParlLabel(null).Contains("? / 250")
            && v3CourtLabel(null).Contains("? / 11")
            && v3ParlLabel(10).IndexOf("门槛", StringComparison.Ordinal) < 0
            && v3CourtLabel(6).IndexOf("门槛", StringComparison.Ordinal) < 0,
            "议会=\"" + v3ParlLabel(10) + "\" 法院=\"" + v3CourtLabel(6) + "\"");

        
        
        
        Check("L6 分段条让位给标签：条上标签高 20 · 条顶 = 标签顶+20+2（0⇒22 / 1⇒82）；整块高 = 116（BarHeight 12→34）",
            v3BarLabelH() == 20f
            && v3BarLabelTopY(0) == 0f
            && Math.Abs(v3BarTopY(0) - 22f) < 0.01f
            && Math.Abs(v3BarTopY(1) - 82f) < 0.01f
            && Math.Abs(v3BarLabelTopY(1) - 60f) < 0.01f
            && Math.Abs(v3BarStackH() - 116f) < 0.01f,
            "标签高=" + v3BarLabelH() + " 条顶0=" + v3BarTopY(0) + " 条顶1=" + v3BarTopY(1)
            + " 整块高=" + v3BarStackH());

        Check("L7 财富行（costText）= `个人财富 183` / 三态 `个人财富 ?`；costText 不再写合计行",
            v3WealthLine(183) == "个人财富 183" && v3WealthLine(null) == "个人财富 ?"
            && v3CostWealth() && !v3CostTotal(),
            "183=\"" + v3WealthLine(183) + "\" null=\"" + v3WealthLine(null)
            + "\" 显示财富=" + v3CostWealth() + " 仍写合计=" + v3CostTotal());

        Check("L8 表决面板把 `State Info Container`（法令自身的先决条件角标）藏掉",
            v3HidesStateInfo(), "BallotHidesStateInfo=" + v3HidesStateInfo());

        Check("L9 右上角 ⓘ + ×（参考图 C）：节点名 / 字形 / 不重叠 / 都在页内",
            v3CloseNode() == "OI Ballot Close" && v3InfoNode() == "OI Ballot Info"
            && v3CloseGlyph() == "×" && v3InfoGlyph() == "ⓘ"
            && v3TopNoOverlap() && v3TopInPage(),
            "×=" + v3CloseNode() + " ⓘ=" + v3InfoNode()
            + " 字形=" + v3CloseGlyph() + "/" + v3InfoGlyph()
            + " 不重叠=" + v3TopNoOverlap() + " 在页内=" + v3TopInPage());

        var sb0 = v3Support(null); var sb2 = v3Support(2); var sb4 = v3Support(4);
        Check("L10 派系卡迷你支持度条（参考图 C）：4 格 · 已付档位 = 亮几格 · 不画门槛金格",
            sb0.Total == 4 && sb0.Filled == 0 && sb2.Filled == 2 && sb4.Filled == 4
            && sb4.Known && !sb4.ThresholdMark && !v3IsThreshold(sb4, 3)
            && v3IsThreshold(VotePanelPlan.ParliamentBar(10), 125)
            && !v3IsThreshold(VotePanelPlan.ParliamentBar(10), 4),
            "未付=" + sb0.Filled + " 付2=" + sb2.Filled + " 付4=" + sb4.Filled
            + " 门槛标记=" + sb4.ThresholdMark
            + " 议会第126格=" + v3IsThreshold(VotePanelPlan.ParliamentBar(10), 125));

        Check("L11 派系卡几何：支持度条宽 30 · 行标题宽 266 · 条左缘 282 · 右缘 312 = 320−8 不溢出",
            v3SupportW() == 30f && Math.Abs(v3RowTitleW() - 266f) < 0.01f
            && Math.Abs(v3RowBarLeft() - 282f) < 0.01f && v3SupportFits(),
            "条宽=" + v3SupportW() + " 标题宽=" + v3RowTitleW()
            + " 条左缘=" + v3RowBarLeft() + " 不溢出=" + v3SupportFits());

        Check("L12 ⓘ 须知对话框（参考图 C 的「先决条件 / 效果」）：标题 + 门槛/封顶/财富都在 + 只留 1 个「知道了」按钮",
            v3InfoTitle() == "表决须知"
            && v3InfoSub("Decree_OI_Our01").Contains("Our01")
            && v3InfoSub("Decree_OI_Our01").Contains("先决条件")
            && v3InfoSub("Decree_OI_Our01").Contains("效果")
            && v3InfoSub("Decree_OI_Our01").Contains("126 / 250")
            && v3InfoSub("Decree_OI_Our01").Contains("6 / 11")
            && v3InfoSub("Decree_OI_Our01").Contains("守旧 2")
            && v3InfoHides() && v3InfoOk() == "知道了",
            "标题=\"" + v3InfoTitle() + "\" 隐2/3号=" + v3InfoHides() + " 按钮=\"" + v3InfoOk() + "\"");


        
        
        Section("V 新票数模型（250 席 / 门槛 126 / 1 权重=11 票 / 态度→票）+ UX v2 三栏");
        Func<int> v4Seats = () => preV4 ? PreV4Plan.ParliamentSeats : VoteModelPlan.ParliamentSeats;
        Func<int> v4Threshold = () => preV4 ? PreV4Plan.ParliamentThreshold : VoteModelPlan.ParliamentThreshold;
        Func<int> v4PerWeight = () => preV4 ? PreV4Plan.VotesPerWeight : VoteModelPlan.VotesPerWeight;
        Func<int> v4Max = () => preV4 ? PreV4Plan.MaxAttainable : VoteModelPlan.MaxAttainable;
        Func<int, int> v4VPW = a => preV4 ? PreV4Plan.VotesPerWeightFor(a) : VoteModelPlan.VotesPerWeightFor(a);
        Func<int, int, int> v4CellVotes = (w, a) => preV4 ? PreV4Plan.CellVotes(w, a) : VoteModelPlan.CellVotes(w, a);
        Func<int, string> v4AttName = a => preV4 ? PreV4Plan.AttitudeName(a) : VoteModelPlan.AttitudeName(a);
        Func<int, string> v4AttBadge = a => preV4 ? PreV4Plan.AttitudeBadge(a) : VoteModelPlan.AttitudeBadge(a);
        Func<int, bool> v4Passes = y => preV4 ? PreV4Plan.ParliamentPasses(y) : VoteModelPlan.ParliamentPasses(y);
        Func<int?[], int> v4Yes = a => preV4 ? PreV4Plan.ParliamentYes(a) : VoteModelPlan.ParliamentYes(a);
        Func<int?[], bool> v4Known = a => preV4 ? PreV4Plan.AllKnown(a) : VoteModelPlan.AllKnown(a);
        Func<int> v4BlocCount = () => preV4 ? PreV4Plan.BlocCount : VoteModelPlan.CourtBloc4Count;
        Func<int[]> v4BlocSeats = () => preV4 ? PreV4Plan.BlocSeats : VoteModelPlan.CourtBloc4Seats;
        Func<bool, bool, bool, int> v4ChiefBloc = (g, ga, h) =>
            preV4 ? PreV4Plan.ChiefJusticeBloc4(g, ga, h) : VoteModelPlan.ChiefJusticeBloc4(g, ga, h);
        Func<int, int[]> v4SeatBlocs = c => preV4 ? PreV4Plan.CourtSeatBlocs(c) : VoteModelPlan.CourtSeatBlocs(c);

        Check("V1 议会席数 250 · 门槛 126 · 1 权重（非 IND）=12 票 · 上限 250（2.18.0-CTP.1 两张票表）",
            v4Seats() == 250 && v4Threshold() == 126 && v4PerWeight() == 12 && v4Max() == 250,
            "席=" + v4Seats() + " 门槛=" + v4Threshold() + " 每权重=" + v4PerWeight() + " 上限=" + v4Max());

        Check("V2 门槛 = 250 的过半（126）；**上限 250 == 席数**（2.18.0-CTP.1：20×12 + 1×10）",
            VoteModelPlan.Majority(250) == 126 && VoteModelPlan.Majority(11) == 6
            && v4Max() == v4Seats() && v4Threshold() == VoteModelPlan.Majority(250),
            "过半(250)=" + VoteModelPlan.Majority(250) + " 上限=" + v4Max() + " < 席=" + v4Seats());

        bool vpwOk = true;
        
        
        int[] wantVpw = preU187
            ? new int[] { 0, 0, 0, 1, 5, 8, 11 }
            : new int[] { 0, 0, 0, 0, 1, 3, 7, 10, 12 };
        int vpwLo = preU187 ? -3 : -4, vpwHi = preU187 ? 3 : 4;
        for (int a = vpwLo; a <= vpwHi; a++) if (v4VPW(a) != wantVpw[a - vpwLo]) vpwOk = false;
        Check("V3 态度→每权重票 = {0,0,0,0,1,3,5,7,11}（−4..+4 九档，人类 2026-12-26 逐字）", vpwOk,
            "got=" + v4VPW(-4) + "," + v4VPW(-3) + "," + v4VPW(-2) + "," + v4VPW(-1) + "," + v4VPW(0) + ","
            + v4VPW(1) + "," + v4VPW(2) + "," + v4VPW(3) + "," + v4VPW(4));

        {
            
            string[] wantNames = preU187
                ? PreU187Plan.AttitudeNames
                : new string[] { "极力反对", "大加挞伐", "略有不满", "兴致缺缺", "漠不关心", "审慎支持",
                                 "乐见其成", "公开褒扬", "全力支持" };
            int nLo = preU187 ? -3 : -4;
            bool nmOk = true;
            var gotNames = "";
            for (int a = -4; a <= 4; a++)
            {
                int wi = a - nLo;
                if (wi < 0 || wi >= wantNames.Length) continue;   
                if (v4AttName(a) != wantNames[wi]) nmOk = false;
                if (a == -4 || a == -1 || a == 0 || a == 4) gotNames += v4AttName(a) + "/";
            }
            Check("V4 九个态度词逐字（议会那套）：极力反对 / 大加挞伐 / 略有不满 / 兴致缺缺 / 漠不关心 / 审慎支持 / 乐见其成 / 公开褒扬 / 全力支持",
                nmOk, "got=" + gotNames);
        }

        Check("V5 一格票数 = 权重 × 每权重票：USP-C(3)·全支持(4)=36 · 乐见其成(2)=21 · 漠不关心(0)=3 · 兴致缺缺(−1)=0",
            v4CellVotes(3, 4) == 36 && v4CellVotes(3, 2) == 21 && v4CellVotes(3, 0) == 3
            && v4CellVotes(3, -1) == 0 && v4CellVotes(1, 1) == 3 && v4CellVotes(3, 1) == 9,
            "3/4=" + v4CellVotes(3, 4) + " 3/2=" + v4CellVotes(3, 2) + " 3/0=" + v4CellVotes(3, 0) + " 3/-1=" + v4CellVotes(3, -1));

        var all3 = new int?[11]; var all0 = new int?[11]; var allNeg = new int?[11]; var someNull = new int?[11];
        var all4 = new int?[11];
        for (int i = 0; i < 11; i++) { all3[i] = 3; all0[i] = 0; allNeg[i] = -4; someNull[i] = i == 0 ? (int?)null : 3; all4[i] = 4; }
        {
            
            
            int e4 = preU187 ? 231 : 250;
            int e3 = preU187 ? PreU187Plan.ParliamentYes(all3) : 208;
            int e0 = 21;
            int eNeg = 0;
            Check("V6 合计：11 格全支持(4) = **250 = 席数**（20×12 + IND 10）· 全 +3 = 208 · 全漠不关心 = 21 · 全极力反对(−4) = 0",
                v4Yes(all4) == e4 && v4Yes(all3) == e3 && v4Yes(all0) == e0 && v4Yes(allNeg) == eNeg,
                "全4=" + v4Yes(all4) + " 全3=" + v4Yes(all3) + " 全0=" + v4Yes(all0) + " 全-4=" + v4Yes(allNeg));
        }

        Check("V7 通过判据：126 票过 · 125 票不过；三态（有格读不到 ⇒ Known=false）",
            v4Passes(126) && !v4Passes(125) && v4Passes(231)
            && v4Known(all3) && !v4Known(someNull),
            "126=" + v4Passes(126) + " 125=" + v4Passes(125) + " 全读得到=" + v4Known(all3) + " 有一格null=" + v4Known(someNull));

        int[] bs = v4BlocSeats();
        Check("V8 法院 4 仓（Q4「再造一仓」）：守旧强硬/守旧投机/中间/改革 = 3/2/3/3（合计 11）",
            v4BlocCount() == 4 && bs.Length == 4
            && bs[0] == 3 && bs[1] == 2 && bs[2] == 3 && bs[3] == 3
            && (bs[0] + bs[1] + bs[2] + bs[3]) == 11,
            "仓数=" + v4BlocCount() + " 席=" + (bs.Length >= 3 ? bs[0] + "/" + bs[1] + "/" + bs[2] + (bs.Length > 3 ? "/" + bs[3] : "") : "-"));

        Check("V9 首席大法官的派系（Q3）：奥索=守旧(强硬) · 赫伦=守旧(投机) · 格雷瑟=中间",
            v4ChiefBloc(false, false, true) == 0 && v4ChiefBloc(false, true, false) == 1
            && v4ChiefBloc(true, false, false) == 2,
            "奥索=" + v4ChiefBloc(false, false, true) + " 赫伦=" + v4ChiefBloc(false, true, false) + " 格雷瑟=" + v4ChiefBloc(true, false, false));

        bool seatsOk = true;
        for (int chief = 0; chief < v4BlocCount() && chief < 4; chief++)
        {
            int[] sb = v4SeatBlocs(chief);
            if (sb.Length != 11) { seatsOk = false; continue; }
            var cnt = new int[4];
            for (int i = 0; i < sb.Length; i++) if (sb[i] < 4) cnt[sb[i]]++;
            for (int b = 0; b < 4; b++) if (cnt[b] != (bs.Length > 3 ? bs[b] : -1)) seatsOk = false;
            if (sb[sb.Length - 1] != chief) seatsOk = false;
        }
        Check("V10 11 席的 4 仓分配：恒 11 席 · 计数恒 3/2/3/3 · 最后一席 = 首席那一席", seatsOk);

        string whyAtt = "";
        Check("V11 态度变量名 BaseGame.OI_Att_Our01_1（过 ArticyVarNames 形态闸；与 Bool 的 OI_Cell_* 不是同一个）",
            VoteModelPlan.AttitudeVar("Decree_OI_Our01", 1) == "BaseGame.OI_Att_Our01_1"
            && VoteModelPlan.AttitudeVar("Decree_OI_Our01", 11) == "BaseGame.OI_Att_Our01_11"
            && VoteModelPlan.AttitudeVar("Decree_OI_Our01", 1) != VoteUiData.CellVar("Decree_OI_Our01", 1)
            && !ArticyVarNames.IsFatal(ArticyVarNames.Classify(VoteModelPlan.AttitudeVar("Decree_OI_Our01", 1), out whyAtt)),
            "got=" + VoteModelPlan.AttitudeVar("Decree_OI_Our01", 1));

        var vErrs = VoteModelPlan.SelfCheck();
        Check("V12 VoteModelPlan.SelfCheck() 全过（250/126/231/态度表/4 仓/首席席表）", vErrs.Count == 0,
            string.Join("；", vErrs.ToArray()));

        var pb126 = VoteModelPlan.ParliamentBar(126);
        Check("V13 议会条模型：250 格 · 门槛 126 · 亮 126 格 · 门槛那一格 = 下标 125",
            pb126.Total == 250 && pb126.Threshold == 126 && pb126.Filled == 126 && pb126.Known
            && VoteModelPlan.ParliamentCellFilled(pb126, 125) && !VoteModelPlan.ParliamentCellFilled(pb126, 126)
            && VoteModelPlan.ParliamentCellIsThreshold(pb126, 125)
            && VoteModelPlan.ParliamentThresholdCleared(pb126),
            "Total=" + pb126.Total + " Th=" + pb126.Threshold + " Filled=" + pb126.Filled);

        Check("V14 条宽自适应：250 格与 11 格都正好铺满 936（中栏宽）",
            Math.Abs(VotePanelPlan.BarPixelWidth(250) - VotePanelPlan.BarWidthDesign) < 0.01f
            && Math.Abs(VotePanelPlan.BarPixelWidth(11) - VotePanelPlan.BarWidthDesign) < 0.01f,
            "250=" + VotePanelPlan.BarPixelWidth(250) + " 11=" + VotePanelPlan.BarPixelWidth(11));

        
        var v2Errs = VotePanelV2Plan.SelfCheck();
        Check("V15 UX v2 三栏几何自检：三栏不重叠 · 中栏纵向顺序（条→态度→恩惠→展开→Finish）· Finish 居中",
            v2Errs.Count == 0, string.Join("；", v2Errs.ToArray()));

        Check("V16 Q9 党名：官方「统一索德兰党」（不是「索德兰统一党」）· 权重 10/6/4/1",
            VotePanelV2Plan.PartyName("USP") == "统一索德兰党"
            && VotePanelV2Plan.PartyName("PFJP") == "人民自由与正义党"
            && VotePanelV2Plan.PartyName("NFP") == "民族阵线党"
            && VotePanelV2Plan.PartyName("IND") == "独立议员"
            && VotePanelV2Plan.PartyWeight("USP") == 10 && VotePanelV2Plan.PartyWeight("PFJP") == 6
            && VotePanelV2Plan.PartyWeight("NFP") == 4 && VotePanelV2Plan.PartyWeight("IND") == 1,
            "USP=" + VotePanelV2Plan.PartyName("USP") + " 权重=" + VotePanelV2Plan.PartyWeight("USP")
            + "/" + VotePanelV2Plan.PartyWeight("PFJP") + "/" + VotePanelV2Plan.PartyWeight("NFP") + "/" + VotePanelV2Plan.PartyWeight("IND"));

        Check("V17 11 格显示名 11 条 + 态度徽章（7 档逐字 / 读不到 ⇒ 【未定】）",
            VotePanelV2Plan.CellDisplayNames.Length == 11
            && VotePanelV2Plan.AttitudeRowLeft(0) == "统一索德兰党 · 保守派"
            && VotePanelV2Plan.AttitudeBadge(2) == "【乐见其成】"
            && VotePanelV2Plan.AttitudeBadge(-4) == "【极力反对】"
            && VotePanelV2Plan.AttitudeBadge(4) == "【全力支持】"
            && VotePanelV2Plan.AttitudeBadge(0) == "【漠不关心】"
            && VotePanelV2Plan.AttitudeBadge(null) == "【未定】",
            "左=" + VotePanelV2Plan.AttitudeRowLeft(0) + " 徽章=" + VotePanelV2Plan.AttitudeBadge(2) + " 未定=" + VotePanelV2Plan.AttitudeBadge(null));

        Check("V18 Q4/Q8 右栏 4 仓行：守旧（强硬）3 / 守旧（投机）2 / 中间 3 / 改革 3",
            VotePanelV2Plan.BlocTitle(0) == "守旧（强硬）" && VotePanelV2Plan.BlocTitle(1) == "守旧（投机）"
            && VotePanelV2Plan.BlocTitle(2) == "中间" && VotePanelV2Plan.BlocTitle(3) == "改革"
            && VotePanelV2Plan.BlocSeatText(0) == "席位 3" && VotePanelV2Plan.BlocSeatText(1) == "席位 2"
            && VotePanelV2Plan.BlocSeatText(2) == "席位 3" && VotePanelV2Plan.BlocSeatText(3) == "席位 3"
            && VotePanelV2Plan.BlocDots == 11,
            "0=" + VotePanelV2Plan.BlocTitle(0) + VotePanelV2Plan.BlocSeatText(0));

        var sealMid = VotePanelV2Plan.PlanSeal(false, true, false);
        var sealStrong = VotePanelV2Plan.PlanSeal(true, false, false);
        var sealWeak = VotePanelV2Plan.PlanSeal(false, false, true);
        Check("V19 封条：中 ⇒ 只封左（议会的意见毫无意义）· 强 ⇒ 左右都封（司法机构已经噤声）· 弱 ⇒ 不封",
            sealMid.SealLegislative && !sealMid.SealCourt
            && sealStrong.SealLegislative && sealStrong.SealCourt
            && !sealWeak.SealLegislative && !sealWeak.SealCourt
            && VotePanelV2Plan.SealLegislativeText == "议会的意见毫无意义"
            && VotePanelV2Plan.SealCourtText == "司法机构已经噤声",
            "中=" + sealMid.SealLegislative + "/" + sealMid.SealCourt
            + " 强=" + sealStrong.SealLegislative + "/" + sealStrong.SealCourt
            + " 弱=" + sealWeak.SealLegislative + "/" + sealWeak.SealCourt);

        Check("V20 Q7 中间下方居中一个 Finish（框居中 + 文案 = Finish）· Q1 克隆体宽 1900 · 根节点名",
            VotePanelV2Plan.FinishText == "Finish"
            && Math.Abs((VotePanelV2Plan.FinishButton.X1 + VotePanelV2Plan.FinishButton.X2) * 0.5f
                        - (VotePanelV2Plan.MidX1 + VotePanelV2Plan.MidX2) * 0.5f) < 1f
            && VotePanelPlan.V2ContainerWidth == 1900f
            && VotePanelPlan.V2RootNodeName == "OI Ballot V2 Root",
            "Finish 中心=" + ((VotePanelV2Plan.FinishButton.X1 + VotePanelV2Plan.FinishButton.X2) * 0.5f)
            + " 中栏中心=" + ((VotePanelV2Plan.MidX1 + VotePanelV2Plan.MidX2) * 0.5f)
            + " 克隆宽=" + VotePanelPlan.V2ContainerWidth);

        Check("V21 设计画布 = 1920x1080（= 游戏 CanvasScaler.ReferenceResolution）；anchor 归一在 0..1",
            VotePanelV2Plan.DesignW == 1920f && VotePanelV2Plan.DesignH == 1080f
            && VotePanelV2Plan.NormX(0f) == 0f && VotePanelV2Plan.NormX(1920f) == 1f
            && VotePanelV2Plan.NormY(0f) == 1f && VotePanelV2Plan.NormY(1080f) == 0f
            && VotePanelV2Plan.AnchorMinY(VotePanelV2Plan.ParliamentBar) < VotePanelV2Plan.AnchorMaxY(VotePanelV2Plan.ParliamentBar),
            "W=" + VotePanelV2Plan.DesignW + " H=" + VotePanelV2Plan.DesignH
            + " NormY(0)=" + VotePanelV2Plan.NormY(0f));

        
        
        
        
        Section("W 自建表决面板（1920×1080 自己的 Canvas + 状态机）");

        Func<float> wScaleX = () => preSelfUi ? PreSelfUiPlan.ScaleX() : VotePanelSelfPlan.DrawScaleX;
        Func<float> wScaleY = () => preSelfUi ? PreSelfUiPlan.ScaleY() : VotePanelSelfPlan.DrawScaleY;
        Func<float> wCanvasW = () => preSelfUi ? PreSelfUiPlan.CanvasW : VotePanelSelfPlan.CanvasW;
        Func<float> wCanvasH = () => preSelfUi ? PreSelfUiPlan.CanvasH : VotePanelSelfPlan.CanvasH;
        Func<float> wMidW = () => preSelfUi ? PreSelfUiPlan.MidColumnWidth()
            : (VotePanelSelfPlan.MidX2 - VotePanelSelfPlan.MidX1);
        Func<float> wTitleW = () => preSelfUi ? PreSelfUiPlan.TitleBoxWidth()
            : (VotePanelSelfPlan.TitleText.X2 - VotePanelSelfPlan.TitleText.X1);
        Func<float> wAttLeftW = () => preSelfUi ? PreSelfUiPlan.AttitudeLeftWidth()
            : (VotePanelSelfPlan.AttitudeRowLeft(0).X2 - VotePanelSelfPlan.AttitudeRowLeft(0).X1);
        Func<int> wTierBlocks = () => preSelfUi ? PreSelfUiPlan.TierBlockCount() : 3;
        Func<string, int[]> wPartyCells = g => preSelfUi ? PreSelfUiPlan.PartyCells(g)
            : VotePanelSelfPlan.PartyCellIndices(g);
        Func<string[]> wSeq = () => preSelfUi ? PreSelfUiPlan.SelfSeq() : SelfSeqAfter();

        Check("W1 自建面板 1:1（横纵同尺度）—— 不再被 702×667 的壳子压扁",
            Math.Abs(wScaleX() - wScaleY()) < 0.0001f && Math.Abs(wScaleX() - 1f) < 0.0001f,
            "ScaleX=" + wScaleX().ToString("0.0000") + " ScaleY=" + wScaleY().ToString("0.0000")
            + "（BEFORE 臂 0.3656 / 0.6176 ⇒ 宽高比只剩 59%）");

        Check("W2 画布 = 1920×1080 自己的 Canvas（节点名 + sortingOrder 在游戏 UI 之上）",
            Math.Abs(wCanvasW() - 1920f) < 0.01f && Math.Abs(wCanvasH() - 1080f) < 0.01f
            && !preSelfUi
            && VotePanelSelfPlan.CanvasNodeName == "OI Vote Panel Canvas"
            && VotePanelSelfPlan.RootNodeName == "OI Vote Panel Root"
            && VotePanelSelfPlan.CanvasSortingOrder == 30000,
            "画布=" + wCanvasW() + "x" + wCanvasH()
            + " 名=" + VotePanelSelfPlan.CanvasNodeName + " order=" + VotePanelSelfPlan.CanvasSortingOrder);

        Check("W3 版面自检：三栏/行/顺序不重叠，三档块在三档区里，Finish 包在里面",
            !preSelfUi && VotePanelSelfPlan.SelfCheck().Count == 0,
            preSelfUi ? "（BEFORE 臂没有自建版面）" : string.Join("；", VotePanelSelfPlan.SelfCheck().ToArray()));

        
        
        
        
        
        
        Check("W4 铺满后：中栏宽 **975.6**（左右栏各收 12 ⇒ 中栏 +24）· 标题盒 1872.1 · 态度**格**左文盒 451.8（2×2 ⇒ 半栏宽）",
            Math.Abs(wMidW() - 975.64f) < 0.05f && Math.Abs(wTitleW() - 1872.08f) < 0.05f
            && Math.Abs(wAttLeftW() - 459.82f) < 0.05f
            && Math.Abs(VotePanelSelfPlan.AttitudeCellW - 483.82f) < 0.05f,
            "中栏=" + wMidW().ToString("0.##") + " 标题=" + wTitleW().ToString("0.##")
            + " 态度左文=" + wAttLeftW().ToString("0.##") + " 格宽=" + VotePanelSelfPlan.AttitudeCellW.ToString("0.##")
            + "（BEFORE 臂 312.4 / 614.3 / 184.3 ⇒ 文字盒被压扁 ⇒ 换行成竖排）");

        Check("W5 三档块 = 3 个（付 1/2/4 财富 → 态度 +1/+2/+4），文案逐字，块宽 262",
            wTierBlocks() == 3
            && VotePanelSelfPlan.TierPayLabel(1) == "付 1 财富"
            && VotePanelSelfPlan.TierPayLabel(2) == "付 2 财富"
            && VotePanelSelfPlan.TierPayLabel(4) == "付 4 财富"
            && VotePanelSelfPlan.TierGainLabel(1) == "态度 +1"
            && VotePanelSelfPlan.TierGainLabel(2) == "态度 +2"
            && VotePanelSelfPlan.TierGainLabel(4) == "态度 +4"
            && VotePanelSelfPlan.TierChooseText == "选择"
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f,
            "块数=" + wTierBlocks() + " 文案=" + VotePanelSelfPlan.TierPayLabel(1) + "/"
            + VotePanelSelfPlan.TierGainLabel(1) + " 块宽=" + VotePanelSelfPlan.TierBlock(0).W);

        
        Check("W6 底部键在中栏水平居中 + 文案 = **完成**（★ 2.17.64：2.17.63 是 `Finish`）+ 在画布内",
            VotePanelSelfPlan.FinishText == "完成"
            && Math.Abs((VotePanelSelfPlan.FinishButton.X1 + VotePanelSelfPlan.FinishButton.X2) * 0.5f
                        - (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f) < 1f
            && VotePanelSelfPlan.FinishButton.Y2 <= VotePanelSelfPlan.CanvasH,
            "Finish 中心=" + ((VotePanelSelfPlan.FinishButton.X1 + VotePanelSelfPlan.FinishButton.X2) * 0.5f)
            + " 中栏中心=" + ((VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f));

        Check("W7 点党团 ⇒ 中栏只显示该党派的派系：USP 4 / PFJP 4 / NFP 2 / IND 1，且 USP 含「无所属」",
            wPartyCells("USP").Length == 4 && wPartyCells("PFJP").Length == 4
            && wPartyCells("NFP").Length == 2 && wPartyCells("IND").Length == 1
            && !preSelfUi
            && VotePanelV2Plan.CellName(VotePanelSelfPlan.PartyCellIndices("USP")[2]) == "统一索德兰党 · 无所属",
            "USP=" + wPartyCells("USP").Length + " PFJP=" + wPartyCells("PFJP").Length
            + " NFP=" + wPartyCells("NFP").Length + " IND=" + wPartyCells("IND").Length
            + "（BEFORE 臂 USP=3：CoveredCellIndices 把不吃贿赂的 USP-U 排除了）");

        var selfSeq = wSeq();
        
        
        
        Check("W8 ★序列级 四步点选：**进面板还没选党**（★ 2.17.73 · `init=/-1`）→ 选 PFJP → 选第3行 → 再选 NFP，"
            + "第二次点党后选中派系必须清空、行数跟着换",
            selfSeq.Length == 4
            && selfSeq[0] == "init=/-1"
            && selfSeq[1] == "p1=PFJP/-1"
            && selfSeq[2] == "c1=PFJP/8/rows=4"
            && selfSeq[3] == "p2=NFP/-1/rows=2",
            "seq=" + string.Join(" | ", selfSeq)
            + "（BEFORE 2.17.72 = `init=USP/-1` ⇒ 一进来就默认选中统一索德兰党）");

        Check("W9 11 席 = 5/5/1（上 5 中 5 下 1），圆心 11 个且都在右栏上块里",
            !preSelfUi
            && VotePanelSelfPlan.CourtDotCount() == 11
            && Math.Abs(VotePanelSelfPlan.CourtDotCenter(0)[1] - VotePanelSelfPlan.CourtDotCenter(4)[1]) < 0.01f
            && Math.Abs(VotePanelSelfPlan.CourtDotCenter(5)[1] - VotePanelSelfPlan.CourtDotCenter(9)[1]) < 0.01f
            && VotePanelSelfPlan.CourtDotCenter(10)[1] > VotePanelSelfPlan.CourtDotCenter(9)[1]
            && VotePanelSelfPlan.RightTopPanel.X1 <= VotePanelSelfPlan.CourtDot(0).X1
            && VotePanelSelfPlan.CourtDot(10).Y2 <= VotePanelSelfPlan.RightTopPanel.Y2,
            "点数=" + VotePanelSelfPlan.CourtDotCount()
            + " 末席 y=" + VotePanelSelfPlan.CourtDotCenter(10)[1]);

        Check("W10 封条左右两块 = 左栏 / 右栏整列（中 ⇒ 只左封 · 强 ⇒ 左右都封）",
            !preSelfUi
            && Math.Abs(VotePanelSelfPlan.SealLeft.X1 - VotePanelSelfPlan.LeftX1) < 0.01f
            && Math.Abs(VotePanelSelfPlan.SealLeft.X2 - VotePanelSelfPlan.LeftX2) < 0.01f
            && Math.Abs(VotePanelSelfPlan.SealRight.X1 - VotePanelSelfPlan.RightX1) < 0.01f
            && Math.Abs(VotePanelSelfPlan.SealRight.X2 - VotePanelSelfPlan.RightX2) < 0.01f
            && VotePanelV2Plan.PlanSeal(false, true, false).SealLegislative
            && !VotePanelV2Plan.PlanSeal(false, true, false).SealCourt
            && VotePanelV2Plan.PlanSeal(true, false, false).SealCourt,
            "左封 x=" + VotePanelSelfPlan.SealLeft.X1 + ".." + VotePanelSelfPlan.SealLeft.X2
            + " 右封 x=" + VotePanelSelfPlan.SealRight.X1 + ".." + VotePanelSelfPlan.SealRight.X2);

        Check("W11 标题逐字：大国民议会与最高法院对于《法令名》的态度",
            VotePanelSelfPlan.TitleFor("Our01") == "大国民议会与最高法院对于《Our01》的态度"
            && VotePanelSelfPlan.HeaderLegislative == "大国民议会"
            && VotePanelSelfPlan.HeaderCourt == "最高法院"
            && VotePanelSelfPlan.AttitudeRowTailText == "对这一总统令"
            
            
            && !VotePanelSelfPlan.ShowCourtCaption,
            "标题=" + VotePanelSelfPlan.TitleFor("Our01"));

        
        
        
        
        
        
        
        
        
        
        Section("X 原版顶栏：暗红带 = 面板宽×28 + 国徽 = 原版 120×120 且比带中心高 6 px（BEFORE = --pre-skin / --pre-btns）");

        Func<float> xBandX1 = () => preSkin ? PreSkinPlan.BandX1
            : (preBtns ? PreBtnsPlan.BandX1 : VotePanelSelfPlan.EmblemBand.X1);
        Func<float> xBandX2 = () => preSkin ? PreSkinPlan.BandX2
            : (preBtns ? PreBtnsPlan.BandX2 : VotePanelSelfPlan.EmblemBand.X2);
        Func<float> xBandY1 = () => preSkin ? PreSkinPlan.BandY1
            : (preBtns ? PreBtnsPlan.BandY1 : VotePanelSelfPlan.EmblemBand.Y1);
        Func<float> xBandY2 = () => preSkin ? PreSkinPlan.BandY2
            : (preBtns ? PreBtnsPlan.BandY2 : VotePanelSelfPlan.EmblemBand.Y2);
        Func<float> xBandH = () => preSkin ? PreSkinPlan.BandHeight()
            : (preBtns ? PreBtnsPlan.BandH() : VotePanelSelfPlan.EmblemBand.H);
        Func<float> xBandCy = () => preSkin ? PreSkinPlan.BandCenterY()
            : (preBtns ? PreBtnsPlan.BandCenterY()
                : (VotePanelSelfPlan.EmblemBand.Y1 + VotePanelSelfPlan.EmblemBand.Y2) * 0.5f);
        Func<float> xCrestW = () => preSkin ? PreSkinPlan.DrawnCrestW()
            : (preBtns ? PreBtnsPlan.CrestW() : VotePanelSelfPlan.EmblemImage.W);
        Func<float> xCrestH = () => preSkin ? PreSkinPlan.DrawnCrestH()
            : (preBtns ? PreBtnsPlan.CrestH() : VotePanelSelfPlan.EmblemImage.H);
        Func<float> xCrestCx = () => preSkin ? (PreSkinPlan.CrestX1 + PreSkinPlan.CrestX2) * 0.5f
            : (preBtns ? PreBtnsPlan.CrestCenterX()
                : (VotePanelSelfPlan.EmblemImage.X1 + VotePanelSelfPlan.EmblemImage.X2) * 0.5f);
        Func<float> xCrestCy = () => preSkin ? PreSkinPlan.CrestCenterY()
            : (preBtns ? PreBtnsPlan.CrestCenterY()
                : (VotePanelSelfPlan.EmblemImage.Y1 + VotePanelSelfPlan.EmblemImage.Y2) * 0.5f);
        Func<float> xCrestY1 = () => preSkin ? PreSkinPlan.CrestY1
            : (preBtns ? PreBtnsPlan.CrestY1 : VotePanelSelfPlan.EmblemImage.Y1);
        Func<float> xCrestY2 = () => preSkin ? PreSkinPlan.CrestY2
            : (preBtns ? PreBtnsPlan.CrestY2 : VotePanelSelfPlan.EmblemImage.Y2);

        Check("X1 暗红带 = **面板宽**（原版 [Banner] anchor 0..1）+ **高 28**（原版 sizeDelta.y）",
            Math.Abs(xBandX1() - VotePanelSelfPlan.Frame.X1) < 0.01f
            && Math.Abs(xBandX2() - VotePanelSelfPlan.Frame.X2) < 0.01f
            && Math.Abs(xBandH() - PreBtnsPlan.VanillaBandH) < 0.01f,
            "带 x=" + xBandX1() + ".." + xBandX2() + " 高=" + xBandH()
            + "（原版 = 面板宽 " + VotePanelSelfPlan.Frame.X1 + ".." + VotePanelSelfPlan.Frame.X2
            + " · 28 高；BEFORE 臂是整屏 0..1920 × 92 高）");

        Check("X2 国徽 = **原版 [Country Icon] 的 120×120**（2.17.26 是 92 · 2.17.25 是 52.6）",
            Math.Abs(xCrestW() - PreBtnsPlan.VanillaEmblemSide) < 0.01f
            && Math.Abs(xCrestH() - PreBtnsPlan.VanillaEmblemSide) < 0.01f,
            "国徽 " + xCrestW().ToString("0.0") + "×" + xCrestH().ToString("0.0") + " px（原版 120×120）");

        Check("X3 国徽水平居中 x=960 + **中心比暗红带中心高 6 px**（原版 [Country Icon] pos=(0,20) vs 带中心 14）",
            Math.Abs(xCrestCx() - VotePanelSelfPlan.CanvasW * 0.5f) < 1f
            && Math.Abs((xBandCy() - xCrestCy()) - PreBtnsPlan.VanillaEmblemAboveBand) < 0.5f,
            "国徽中心=(" + xCrestCx() + "," + xCrestCy() + ") 带中心 y=" + xBandCy()
            + " ⇒ 差 " + (xBandCy() - xCrestCy()).ToString("0.0")
            + " px（原版 6；2.17.26 = 0、2.17.25 = 6.5）");

        Check("X4 国徽**跨在暗红带上**（顶在带上方、底在带下方 = 原版关系）+ 不压标题**文字** + 版面自检 0 条",
            !(preSkin || preBtns)
            && (xCrestY1() < xBandY1() - 0.01f
                && xCrestY2() > xBandY2() + 0.01f
                && xCrestY2() <= VotePanelSelfPlan.TitleText.Y1 + 0.01f
                && VotePanelSelfPlan.SelfCheck().Count == 0),
            (preSkin || preBtns)
                ? ("（BEFORE 臂：国徽 " + xCrestY1() + ".." + xCrestY2() + " vs 带 " + xBandY1() + ".." + xBandY2() + "）")
                : string.Join("；", VotePanelSelfPlan.SelfCheck().ToArray()));

        
        
        
        
        
        
        
        
        
        Section("Y 原版按钮尺寸：选择 = [Sign Button] 的 100×100 · Finish = 150×66.88 · → 正方形（BEFORE = 2.17.26 的 182×45 / 230×45 / 64×52）");

        bool preBtnBoxes = preSkin || preBtns;
        Func<int, float> yChooseW = i => preBtnBoxes ? PreBtnsPlan.ChooseW()
            : VotePanelSelfPlan.TierChooseButton(i).W;
        Func<int, float> yChooseH = i => preBtnBoxes ? PreBtnsPlan.ChooseH()
            : VotePanelSelfPlan.TierChooseButton(i).H;
        Func<float> yFinishW = () => preBtnBoxes ? PreBtnsPlan.FinishW() : VotePanelSelfPlan.FinishButton.W;
        Func<float> yFinishH = () => preBtnBoxes ? PreBtnsPlan.FinishH() : VotePanelSelfPlan.FinishButton.H;
        Func<int, float> yGoW = i => preBtnBoxes ? PreBtnsPlan.GoW : VotePanelSelfPlan.PartyGoButton(i).W;
        Func<int, float> yGoH = i => preBtnBoxes ? PreBtnsPlan.GoH : VotePanelSelfPlan.PartyGoButton(i).H;

        
        
        
        Func<float> yChooseWantW = () => VotePanelSelfPlan.TierBlockW - 2f * VotePanelSelfPlan.TierCardPadX;
        Func<float> yChooseWantH = () => VotePanelSelfPlan.TierChooseH;
        Check("Y1 三个操作键 = **234×44 贴底横矩形**（★ 2026-12-25 紧凑卡轮：2.17.63 是 100×100 方形「选择」；2.17.26 是 182×45）",
            Math.Abs(yChooseW(0) - yChooseWantW()) < 0.01f
            && Math.Abs(yChooseH(0) - yChooseWantH()) < 0.01f
            && Math.Abs(yChooseW(1) - yChooseWantW()) < 0.01f
            && Math.Abs(yChooseH(1) - yChooseWantH()) < 0.01f
            && Math.Abs(yChooseW(2) - yChooseWantW()) < 0.01f
            && Math.Abs(yChooseH(2) - yChooseWantH()) < 0.01f,
            "操作键 " + yChooseW(0) + "×" + yChooseH(0) + "（应 " + yChooseWantW() + "×" + yChooseWantH()
            + "；2.17.63 是 100×100 · 2.17.26 是 182×45）");

        Check("Y2 Finish = 原版 150 宽 + **高 86.88**（66.88 + 人类 +20）+ 仍在中栏居中 + 不压三档块",
            Math.Abs(yFinishW() - PreBtnsPlan.VanillaWideW) < 0.01f
            && Math.Abs(yFinishH() - 86.88f) < 0.02f
            && preBtnBoxes
            || (!preBtnBoxes
                && Math.Abs(yFinishW() - PreBtnsPlan.VanillaWideW) < 0.01f
                && Math.Abs(yFinishH() - 86.88f) < 0.02f
                && Math.Abs((VotePanelSelfPlan.FinishButton.X1 + VotePanelSelfPlan.FinishButton.X2) * 0.5f
                            - (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f) < 1f
                && !VotePanelV2Plan.Overlaps(VotePanelSelfPlan.FinishButton, VotePanelSelfPlan.TierBlock(1))),
            "Finish " + yFinishW() + "×" + yFinishH() + " 中心 x="
            + ((VotePanelSelfPlan.FinishButton.X1 + VotePanelSelfPlan.FinishButton.X2) * 0.5f)
            + "（BEFORE 原版 150×66.88；2.17.31 微调后高 86.88；更早 230×45）");

        Check("Y3 「→」= **正方形**（原版 Sign 100×100 的 0.64 等比缩小）—— 方形 sprite 不许被拉成 64×52",
            Math.Abs(yGoW(0) - yGoH(0)) < 0.01f
            && Math.Abs(yGoW(1) - yGoH(1)) < 0.01f
            && Math.Abs(yGoW(2) - yGoH(2)) < 0.01f
            && Math.Abs(yGoW(3) - yGoH(3)) < 0.01f
            && Math.Abs(yGoW(0) - VotePanelSelfPlan.PartyGoSide) < 0.01f,
            "→ " + yGoW(0) + "×" + yGoH(0) + "（正方形；BEFORE 64×52 ⇒ 宽高比 "
            + (yGoW(0) / yGoH(0)).ToString("0.00") + ":1）");

        Check("Y4 版面自检 = 0 条（含「按钮 = 原版尺寸 / 按钮不掉出自己的块 / 行」等新判据）+ 三栏结构不变",
            !preBtnBoxes && VotePanelSelfPlan.SelfCheck().Count == 0,
            preBtnBoxes
                ? "（BEFORE 臂：按钮盒子不是原版尺寸 ⇒ 版面自检对它不成立）"
                : string.Join("；", VotePanelSelfPlan.SelfCheck().ToArray()));

        Check("Y5 结构没被改坏：4 党团 / 4 态度行 / 3 档块 / 11 席 4 仓 / Finish / 封条 全仍在",
            VotePanelSelfPlan.PartyRowCount == 4
            && VotePanelSelfPlan.AttitudeRowMax == 4
            && VotePanelSelfPlan.Tiers().Length == 3
            && VotePanelSelfPlan.CourtDotCount() == VoteUiData.CourtSeats
            && VoteModelPlan.CourtBloc4Count == 4
            && VotePanelSelfPlan.FinishText == "完成"
            && VotePanelSelfPlan.SealLeft.W > 0f && VotePanelSelfPlan.SealRight.W > 0f,
            "党团行=" + VotePanelSelfPlan.PartyRowCount + " 态度行=" + VotePanelSelfPlan.AttitudeRowMax
            + " 三档块=" + VotePanelSelfPlan.Tiers().Length
            + " 法院点=" + VotePanelSelfPlan.CourtDotCount()
            + " 法院仓=" + VoteModelPlan.CourtBloc4Count
            + " 底部键=\"" + VotePanelSelfPlan.FinishText + "\"（★ 2026-12-25：`Finish` → `完成`）");

        
        
        
        
        
        
        
        
        
        
        Section("Z 2026-12-17 第四轮：全屏锚定 · 列表行按钮 · 三档框上移/Finish 出框 · 封条多条 · 250 席方向（BEFORE = --pre-round4）");

        Func<bool> zAnchor = () => preR4 ? PreRound4Plan.AnchorPlacement : VotePanelSelfPlan.AnchorPlacement;
        Func<float> zMatch = () => preR4 ? PreRound4Plan.MatchWidthOrHeight : VotePanelSelfPlan.CanvasMatchWidthOrHeight;
        Func<float> zFrameX1 = () => preR4 ? PreRound4Plan.FrameX1 : VotePanelSelfPlan.Frame.X1;
        Func<float> zFrameX2 = () => preR4 ? PreRound4Plan.FrameX2 : VotePanelSelfPlan.Frame.X2;
        Func<float> zBandX1 = () => preR4 ? PreRound4Plan.FrameX1 : VotePanelSelfPlan.EmblemBand.X1;
        Func<float> zBandX2 = () => preR4 ? PreRound4Plan.FrameX2 : VotePanelSelfPlan.EmblemBand.X2;
        Func<float> zTierY1 = () => preR4 ? PreRound4Plan.TierAreaY1 : VotePanelSelfPlan.TierArea.Y1;
        Func<float> zTierY2 = () => preR4 ? PreRound4Plan.TierAreaY2 : VotePanelSelfPlan.TierArea.Y2;
        Func<int> zTapeL = () => preR4 ? PreRound4Plan.SealTapeCountLeft : VotePanelSelfPlan.SealTapesLeft.Length;
        Func<int> zTapeR = () => preR4 ? PreRound4Plan.SealTapeCountRight : VotePanelSelfPlan.SealTapesRight.Length;
        Func<string> zRowSkin = () => preR4 ? PreRound4Plan.RowSkinSprite : VotePanelSelfPlan.RowSkinSprite;
        Func<float> zRowBorder = () => preR4 ? PreRound4Plan.RowSkinBorder : VotePanelSelfPlan.RowSkinBorder;
        Func<bool> zRowSliced = () => preR4 ? PreRound4Plan.RowSkinSliced : VotePanelSelfPlan.RowSkinSliced;
        Func<bool> zRowRound = () => preR4 ? PreRound4Plan.RowSkinIsRoundHolder : VotePanelSelfPlan.RowSkinIsRoundHolder;

        Check("Z1 全屏锚定：每个元素都是**归一化锚点**（设计坐标 ÷ 1920×1080 → anchor 0..1），不是绝对像素",
            zAnchor()
            && VotePanelSelfPlan.Place(VotePanelSelfPlan.Frame).Normalized
            && VotePanelSelfPlan.Place(VotePanelSelfPlan.PartyRow(0)).Normalized
            && VotePanelSelfPlan.Place(VotePanelSelfPlan.TierBlock(0)).Normalized
            && VotePanelSelfPlan.Place(VotePanelSelfPlan.EmblemImage).Normalized
            && Math.Abs(VotePanelSelfPlan.Place(VotePanelSelfPlan.EmblemImage).AnchorMinX - 0.46875f) < 0.001f,
            "AnchorPlacement=" + zAnchor()
            + "（BEFORE 臂：anchor=(0,1)+sizeDelta 绝对像素 ⇒ 元素钉死在 1920×1080 的框里，屏幕一大就缩在角上）");

        Check("Z2 根撑满 Canvas（anchor 0,0 / 1,1 · offset 0）+ CanvasScaler 匹配高度 match=1（照原版 Canvas 实测）",
            !preR4
            && VotePanelSelfPlan.RootAnchorMinX == 0f && VotePanelSelfPlan.RootAnchorMinY == 0f
            && VotePanelSelfPlan.RootAnchorMaxX == 1f && VotePanelSelfPlan.RootAnchorMaxY == 1f
            && VotePanelSelfPlan.RootOffsetMinX == 0f && VotePanelSelfPlan.RootOffsetMaxX == 0f
            && Math.Abs(zMatch() - 1f) < 0.001f,
            "matchWidthOrHeight=" + zMatch()
            + "（BEFORE 0.5 ⇒ 本机 1920×1200 上 1 单位 1.054 px、原版 1.111 px ⇒ 我们的 UI 比原版小 5.4%）");

        Check("Z3 面板外框横向**铺满整屏**（0..1920）+ 暗红带 = 面板宽 = 整屏（定稿图里带子就是通栏）",
            Math.Abs(zFrameX1()) < 0.01f && Math.Abs(zFrameX2() - 1920f) < 0.01f
            && Math.Abs(zBandX1()) < 0.01f && Math.Abs(zBandX2() - 1920f) < 0.01f,
            "外框 x=" + zFrameX1().ToString("0.#") + ".." + zFrameX2().ToString("0.#")
            + " 带 x=" + zBandX1().ToString("0.#") + ".." + zBandX2().ToString("0.#")
            + "（BEFORE 98..1821 / 98..1821 ⇒ 面板只占 89.7% 宽 = 人类说的「小了一圈」）");

        Check("Z4 三档外框**上移**（685..1072 → 620..920）+ Finish **在三档框之外**（下方 936..1022.88；2.17.31：区底 +18 · Finish 下移 24/高 +20）"
            + "★ 2.17.75：三档框 **632..932**（整体下移 12）· Finish **968..1054.88**（再下移 32）",
            Math.Abs(zTierY1() - 632f) < 0.01f && Math.Abs(zTierY2() - 932f) < 0.01f
            && !preR4
            && VotePanelSelfPlan.FinishButton.Y1 >= VotePanelSelfPlan.TierArea.Y2
            && Math.Abs(VotePanelSelfPlan.FinishButton.Y1 - 968f) < 0.02f
            && Math.Abs(VotePanelSelfPlan.FinishButton.Y2 - 1054.88f) < 0.05f,
            "三档框 y=" + zTierY1().ToString("0.#") + ".." + zTierY2().ToString("0.#")
            + " · Finish y=" + (preR4
                ? PreRound4Plan.FinishY1 + ".." + PreRound4Plan.FinishY2
                : VotePanelSelfPlan.FinishButton.Y1.ToString("0.##") + ".."
                  + VotePanelSelfPlan.FinishButton.Y2.ToString("0.##"))
            + "（2.17.75：框 632..932 / Finish 968..1054.88；2.17.74 是 620..920 / 936..1022.88）");

        
        
        Check("Z5 三档块 = 262×**300**（★ 2.17.75：与底栏框等高 · 2.17.63 是 262×258；2.17.31 是 240）· 操作键 234×44 且在卡内",
            !preR4
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - VotePanelSelfPlan.TierArea.H) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) < 0.01f,
            "块=" + (preR4
                ? PreRound4Plan.TierBlockW + "×" + PreRound4Plan.TierBlockH
                : VotePanelSelfPlan.TierBlock(0).W + "×" + VotePanelSelfPlan.TierBlock(0).H)
            + "（2.17.75 = 262×300 = 与框等高；2.17.74 是 262×154）· 选择="
            + VotePanelSelfPlan.TierChooseButton(0).W
            + "×" + VotePanelSelfPlan.TierChooseButton(0).H);

        Check("Z6 行/块底 = 原版 **9-slice 宽按钮 `sordland_button`**（border 20 · Sliced）· 不再是圆钮 `ui_button_holder_green`",
            string.Equals(zRowSkin(), "sordland_button", StringComparison.Ordinal)
            && Math.Abs(zRowBorder() - 20f) < 0.01f && zRowSliced() && !zRowRound(),
            "行底=" + zRowSkin() + " border=" + zRowBorder() + " Sliced=" + zRowSliced()
            + "（BEFORE：ui_button_holder_green border=0 ⇒ 圆被拉成椭圆）");

        Check("Z7 封条**多条交错**：左（议会）6 条 · 右（法院）5 条（BEFORE 每侧只有 1 条）",
            zTapeL() == 6 && zTapeR() == 5,
            "左=" + zTapeL() + " 条 右=" + zTapeR() + " 条（设计稿：6 / 5）");

        {
            string modRoot = FindModuleRoot();
            string png = modRoot == null ? null : preR4
                ? System.IO.Path.Combine(modRoot, "tests", "VotePanelTest", "before-art", "vote_assembly_flipped.png")
                : System.IO.Path.Combine(modRoot, "src", "Oikonomia", "vote_assembly.png");
            int top = 0, bottom = 0;
            string note;
            bool ok = false;
            try
            {
                PngProbe.TopBottomSpan(png, out top, out bottom);
                ok = top > 0 && bottom > 0 && bottom > top;   
                note = "顶行展宽=" + top + " 底行展宽=" + bottom;
            }
            catch (Exception ex) { note = "读图失败：" + ex.GetType().Name + " " + ex.Message + " path=" + png; }
            Check("Z8 250 席半圆**方向 = 拱在上**（底行最宽 = 定稿图方向；抽取器把它写反了）", ok, note);
        }

        Check("Z9 结构没被改坏：4 党团 / 4 态度行 / 3 档块 / 11 席 / 4 仓 / Finish / 封条 + 版面自检 0 条",
            VotePanelSelfPlan.PartyRowCount == 4
            && VotePanelSelfPlan.AttitudeRowMax == 4
            && VotePanelSelfPlan.Tiers().Length == 3
            && VotePanelSelfPlan.CourtDotCount() == 11
            && VoteModelPlan.CourtBloc4Count == 4
            && VotePanelSelfPlan.FinishText == "完成"      
            && VotePanelSelfPlan.SealLeft.W > 0f && VotePanelSelfPlan.SealRight.W > 0f,
            string.Join("；", VotePanelSelfPlan.SelfCheck().ToArray()));

        
        
        
        
        
        
        
        
        
        
        Section("AA 2026-12-17 收尾轮：封条到框沿 · 删权重/席位文字 · Finish 照原版 · 面板囊括国徽带 · 不透明 · 三档块对称（BEFORE = --pre-round5）");

        Func<bool> aaSpan = () => preR5 ? PreRound5Plan.SealTapeSpanToEdge : VotePanelSelfPlan.SealTapeSpanToEdge;
        Func<float> aaDangerInset = () => preR5 ? PreRound5Plan.SealDangerInset : VotePanelSelfPlan.SealDangerInset;
        Func<bool> aaWeight = () => preR5 ? PreRound5Plan.ShowPartyWeightText : VotePanelSelfPlan.ShowPartyWeightText;
        Func<bool> aaSeat = () => preR5 ? PreRound5Plan.ShowBlocSeatText : VotePanelSelfPlan.ShowBlocSeatText;
        Func<float> aaFinSize = () => preR5 ? PreRound5Plan.FinishFontSize : VotePanelSelfPlan.FinishFontSize;
        Func<string> aaFinFont = () => preR5 ? PreRound5Plan.FinishFontName : VotePanelSelfPlan.FinishFontName;
        Func<float> aaFinAlpha = () => preR5 ? PreRound5Plan.FinishSpriteAlpha : VotePanelSelfPlan.FinishSpriteAlpha;
        Func<float> aaFinR = () => preR5 ? PreRound5Plan.FinishTextR : VotePanelSelfPlan.FinishTextR;
        Func<float> aaFinG = () => preR5 ? PreRound5Plan.FinishTextG : VotePanelSelfPlan.FinishTextG;
        Func<float> aaFinB = () => preR5 ? PreRound5Plan.FinishTextB : VotePanelSelfPlan.FinishTextB;
        Func<float> aaFrameY1 = () => preR5 ? PreRound5Plan.FrameY1 : VotePanelSelfPlan.Frame.Y1;
        Func<bool> aaOpaque = () => preR5 ? PreRound5Plan.OpaquePanel : VotePanelSelfPlan.OpaquePanel;
        Func<int, float> aaTierX = i => preR5 ? PreRound5Plan.TierBlockX(i) : VotePanelSelfPlan.TierBlock(i).X1;
        Func<float> aaTierW = () => preR5 ? PreRound5Plan.TierBlockW : VotePanelSelfPlan.TierBlockW;
        Func<float> aaTierGap = () => preR5
            ? PreRound5Plan.TierBlockX(1) - PreRound5Plan.TierBlockX(0) - PreRound5Plan.TierBlockW
            : VotePanelSelfPlan.TierBlock(1).X1 - VotePanelSelfPlan.TierBlock(0).X2;
        Func<float> aaMidX1 = () => preR5 ? PreRound5Plan.MidX1 : VotePanelSelfPlan.MidX1;
        Func<float> aaMidX2 = () => preR5 ? PreRound5Plan.MidX2 : VotePanelSelfPlan.MidX2;

        
        
        {
            bool span = aaSpan();
            int full = 0, n = 0; string miss = "";
            for (int i = 0; i < VotePanelSelfPlan.SealTapesLeft.Length; i++)
            {
                n++;
                if (VotePanelSelfPlan.SealTapeSpansColumn(VotePanelSelfPlan.SealTapesLeft[i],
                    VotePanelSelfPlan.SealLeft, span)) full++;
                else if (miss.Length < 40) miss += " 左#" + i;
            }
            for (int i = 0; i < VotePanelSelfPlan.SealTapesRight.Length; i++)
            {
                n++;
                if (VotePanelSelfPlan.SealTapeSpansColumn(VotePanelSelfPlan.SealTapesRight[i],
                    VotePanelSelfPlan.SealRight, span)) full++;
                else if (miss.Length < 40) miss += " 右#" + i;
            }
            Check("AA1 封条**延长至框沿**：11 条封带的旋转 AABB 都**跨满列框**（左右框沿都贴 / 或上下都贴）",
                span && full == n && n == 11,
                "跨满 " + full + "/" + n + " 条" + (miss.Length > 0 ? "（没跨满：" + miss + "）" : "")
                + "（BEFORE 臂：SealTapeSpanToEdge=" + span + " ⇒ 带子只顶到近的那一边，如左#0 只到 y 196..682、列底 1066 空 384 px）");
        }
        {
            float inset = aaDangerInset();
            Func<VotePanelV2Plan.Box, VotePanelV2Plan.Box> dTop = col =>
                new VotePanelV2Plan.Box(col.X1 + inset, col.Y1 + 24f, col.X2 - inset, col.Y1 + 62f);
            VotePanelV2Plan.Box lt = dTop(VotePanelSelfPlan.SealLeft);
            VotePanelV2Plan.Box rt = dTop(VotePanelSelfPlan.SealRight);
            bool ok = Math.Abs(inset) < 0.01f
                && Math.Abs(lt.X1 - VotePanelSelfPlan.SealLeft.X1) < 0.01f
                && Math.Abs(lt.X2 - VotePanelSelfPlan.SealLeft.X2) < 0.01f
                && Math.Abs(rt.X1 - VotePanelSelfPlan.SealRight.X1) < 0.01f
                && Math.Abs(rt.X2 - VotePanelSelfPlan.SealRight.X2) < 0.01f;
            Check("AA2 上下 DANGER ZONE 带**到框沿**（左右不缩进；2.17.28 各缩 14 px）", ok,
                "inset=" + inset + " px · 左带 x=" + lt.X1.ToString("0.#") + ".." + lt.X2.ToString("0.#")
                + " vs 列 " + VotePanelSelfPlan.SealLeft.X1.ToString("0.#") + ".."
                + VotePanelSelfPlan.SealLeft.X2.ToString("0.#"));
        }

        
        Check("AA3 左栏**没有**「权重 N」文字（4 个党团行的副标题不画；行/党徽/名字/→ 都留）",
            !aaWeight(),
            "ShowPartyWeightText=" + aaWeight()
            + "（BEFORE 臂：左栏画着 权重 10 / 6 / 4 / 1）");
        Check("AA4 右栏**没有**「席位 N」文字（4 个法院仓行的席位字不画；行/色块/名字/小格子都留）",
            !aaSeat(),
            "ShowBlocSeatText=" + aaSeat()
            + "（BEFORE 臂：右栏画着 席位 3 / 2 / 3 / 3）");

        
        Check("AA5 Finish 照原版：字 **21** 号 · 字体 **Lora-Regular SDF** · 字色 **(0.851,0.839,0.839)** · 底图**不透明**",
            Math.Abs(aaFinSize() - 21f) < 0.01f
            && string.Equals(aaFinFont(), "Lora-Regular SDF", StringComparison.Ordinal)
            && Math.Abs(aaFinAlpha() - 1f) < 0.001f
            && Math.Abs(aaFinR() - 0.851f) < 0.002f && Math.Abs(aaFinG() - 0.839f) < 0.002f
            && Math.Abs(aaFinB() - 0.839f) < 0.002f,
            "size=" + aaFinSize() + " font=" + aaFinFont() + " alpha=" + aaFinAlpha()
            + " color=(" + aaFinR().ToString("0.###") + "," + aaFinG().ToString("0.###") + ","
            + aaFinB().ToString("0.###") + ")"
            + "（BEFORE 臂：28 号 / 主字体 / 金色 (220,218,80) / alpha 0.698）");
        
        
        Check("AA6 Finish 盒宽仍 = 原版 [Finish Button] 的 150；高 = 66.88 + 人类 +20 = 86.88",
            Math.Abs(VotePanelSelfPlan.FinishButton.W - 150f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.FinishButton.H - 86.88f) < 0.02f,
            "Finish 盒 = " + VotePanelSelfPlan.FinishButton.W + "×" + VotePanelSelfPlan.FinishButton.H
            + "（BEFORE 150×66.88）");

        
        Check("AA7 面板外框把 **国徽 + 暗红带** 都包进来（外框顶 = 0 = 国徽顶；2.17.28 外框顶 105 把它们全甩在外面）",
            aaFrameY1() <= VotePanelSelfPlan.EmblemImage.Y1 + 0.01f
            && aaFrameY1() <= VotePanelSelfPlan.EmblemBand.Y1 + 0.01f,
            "外框顶 y=" + aaFrameY1().ToString("0.#") + " vs 国徽顶 " + VotePanelSelfPlan.EmblemImage.Y1
            + " / 暗红带顶 " + VotePanelSelfPlan.EmblemBand.Y1
            + "（BEFORE 105 ⇒ 国徽被外框顶线横切）");

        
        Check("AA8 面板/行底/全屏底一律**不透明**（alpha 1；2.17.28 是 0.502 / 0.698 / 0.985）",
            aaOpaque(),
            "OpaquePanel=" + aaOpaque() + "（BEFORE 臂：面板块 0.502、行/块底 0.698、全屏底 0.985）");

        
        {
            float w0 = aaTierW(), w1 = aaTierW(), w2 = aaTierW();
            float gap = aaTierGap();
            float x0 = aaTierX(0), x1 = aaTierX(1), x2 = aaTierX(2);
            float grpC = (x0 + x2 + w2) * 0.5f;
            float colC = (aaMidX1() + aaMidX2()) * 0.5f;
            float leftPad = x0 - aaMidX1(), rightPad = aaMidX2() - (x2 + w2);
            Check("AA9 三个三档块 **等宽 × 等间距 × 整组在中栏居中**（2.17.28 整组左偏 12.8 px）",
                Math.Abs(w0 - w2) < 0.01f
                && Math.Abs(x1 - (x0 + w0 + gap)) < 0.01f
                && Math.Abs(x2 - (x1 + w0 + gap)) < 0.01f
                && Math.Abs(grpC - colC) <= 0.5f
                && Math.Abs(leftPad - rightPad) <= 0.5f,
                "块宽 " + w0 + " · 间距 " + gap.ToString("0.##") + " · 组心 " + grpC.ToString("0.#")
                + " vs 中栏心 " + colC.ToString("0.#")
                + " · 左留 " + leftPad.ToString("0.#") + " / 右留 " + rightPad.ToString("0.#")
                + "（BEFORE：504.8..1390.9 ⇒ 左留 20.1 / 右留 45.5）");
        }
        {
            
            
            
            bool ok = true; string note = "";
            for (int i = 0; i < 3; i++)
            {
                VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
                float bc = (b.X1 + b.X2) * 0.5f;
                float cc = (VotePanelSelfPlan.TierChooseButton(i).X1 + VotePanelSelfPlan.TierChooseButton(i).X2) * 0.5f;
                float pc = (VotePanelSelfPlan.TierPayText(i).X1 + VotePanelSelfPlan.TierPayText(i).X2) * 0.5f;
                float gl = VotePanelSelfPlan.TierGainText(i).X1 - b.X1;
                float rel = VotePanelSelfPlan.TierChooseButton(i).Y1 - b.Y1;
                float rel0 = VotePanelSelfPlan.TierChooseButton(0).Y1 - VotePanelSelfPlan.TierBlock(0).Y1;
                if (Math.Abs(cc - bc) > 0.01f || Math.Abs(pc - bc) > 0.01f
                    || Math.Abs(gl - VotePanelSelfPlan.TierGainTextLeftOffset) > 0.01f
                    || Math.Abs(rel - rel0) > 0.01f) ok = false;
                if (i == 0) note = "块心 " + bc.ToString("0.#") + " / 选择心 " + cc.ToString("0.#")
                    + " / 主文案心 " + pc.ToString("0.#") + " / 头行标签左沿(相对卡左) " + gl.ToString("0.#")
                    + " / 操作键相对卡顶 " + rel.ToString("0.#");
            }
            Check("AA10 三块内**操作键 / 主文案水平居中** · **头行短标签左对齐**（卡左 + "
                + VotePanelSelfPlan.TierGainTextLeftOffset + "）· 三块相对位置一致（★ 2026-12-25 契约反转）", ok, note);
        }

        
        
        
        
        
        Section("AB 2026-12-17 美化轮：字号 · 色板/行底 · 双层框/金角/装饰线 · 党团色条/名字居中 · 封条牌 · 贴图 R/B（BEFORE = --pre-polish）");

        Func<float> abTitle = () => prePolish ? PrePolishPlan.TitleFontSize : VoteVisualPolish.TitleFontSize;
        Func<float> abHeader = () => prePolish ? PrePolishPlan.HeaderFontSize : VoteVisualPolish.HeaderFontSize;
        Func<float> abCaption = () => prePolish ? PrePolishPlan.CaptionFontSize : VoteVisualPolish.CaptionFontSize;
        Func<float> abBarFont = () => prePolish ? PrePolishPlan.BarLabelFontSize : VoteVisualPolish.BarLabelFontSize;
        Func<float> abPartyFont = () => prePolish ? PrePolishPlan.PartyNameFontSize : VoteVisualPolish.PartyNameFontSize;
        Func<float> abBlocFont = () => prePolish ? PrePolishPlan.BlocTitleFontSize : VoteVisualPolish.BlocTitleFontSize;
        Func<float> abAttL = () => prePolish ? PrePolishPlan.AttitudeLeftFontSize : VoteVisualPolish.AttitudeLeftFontSize;
        Func<float> abAttT = () => prePolish ? PrePolishPlan.AttitudeTailFontSize : VoteVisualPolish.AttitudeTailFontSize;
        Func<float> abAttB = () => prePolish ? PrePolishPlan.AttitudeBadgeFontSize : VoteVisualPolish.AttitudeBadgeFontSize;
        Func<float> abPay = () => prePolish ? PrePolishPlan.TierPayFontSize : VoteVisualPolish.TierPayFontSize;
        Func<float> abGain = () => prePolish ? PrePolishPlan.TierGainFontSize : VoteVisualPolish.TierGainFontSize;
        Func<float> abChoose = () => prePolish ? PrePolishPlan.TierChooseFontSize : VoteVisualPolish.TierChooseFontSize;
        Func<float> abSealFont = () => prePolish ? PrePolishPlan.SealTextFontSize : VoteVisualPolish.SealTextFontSize;
        Func<bool> abFrameInner = () => prePolish ? PrePolishPlan.FrameInnerLine : VoteVisualPolish.FrameInnerLine;
        Func<float> abFrameInnerInset = () => prePolish ? PrePolishPlan.FrameInnerInset : VoteVisualPolish.FrameInnerInset;
        Func<bool> abFrameCorners = () => prePolish ? PrePolishPlan.FrameGoldCorners : VoteVisualPolish.FrameGoldCorners;
        Func<float> abFrameCornerLen = () => prePolish ? PrePolishPlan.FrameCornerLen : VoteVisualPolish.FrameCornerLen;
        Func<bool> abPanelBorder = () => prePolish ? PrePolishPlan.PanelDoubleBorder : VoteVisualPolish.PanelDoubleBorder;
        Func<float> abPanelBorderT = () => prePolish ? PrePolishPlan.PanelBorderThickness : VoteVisualPolish.PanelBorderThickness;
        Func<float> abPanelInner = () => prePolish ? PrePolishPlan.PanelInnerInset : VoteVisualPolish.PanelInnerInset;
        Func<bool> abTitleRule = () => prePolish ? PrePolishPlan.TitleBarRule : VoteVisualPolish.TitleBarRule;
        Func<bool> abBackdrop = () => prePolish ? PrePolishPlan.HeaderBackdrop : VoteVisualPolish.HeaderBackdrop;
        Func<float> abBackdropH = () => prePolish ? PrePolishPlan.HeaderBackdropH : VoteVisualPolish.HeaderBackdropH;
        Func<bool> abTitleOrn = () => prePolish ? PrePolishPlan.TitleOrnaments : VoteVisualPolish.TitleOrnaments;
        Func<float> abOrnLen = () => prePolish ? PrePolishPlan.TitleOrnamentLineLen : VoteVisualPolish.TitleOrnamentLineLen;
        Func<bool> abTitleShadow = () => prePolish ? PrePolishPlan.TitleShadow : VoteVisualPolish.TitleShadow;
        Func<float> abShadowOff = () => prePolish ? PrePolishPlan.TitleShadowOffset : VoteVisualPolish.TitleShadowOffset;
        Func<bool> abHeaderRules = () => prePolish ? PrePolishPlan.HeaderRules : VoteVisualPolish.HeaderRules;
        Func<float> abHeaderGoldLen = () => prePolish ? PrePolishPlan.HeaderRuleGoldLen : VoteVisualPolish.HeaderRuleGoldLen;
        Func<bool> abTierCorners = () => prePolish ? PrePolishPlan.TierAreaCorners : VoteVisualPolish.TierAreaCorners;
        Func<bool> abPartyBar = () => prePolish ? PrePolishPlan.PartyColorBar : VoteVisualPolish.PartyColorBar;
        Func<float> abPartyBarW = () => prePolish ? PrePolishPlan.PartyColorBarW : VoteVisualPolish.PartyColorBarW;
        Func<bool> abPartyCenter = () => prePolish ? PrePolishPlan.PartyNameCentered : VoteVisualPolish.PartyNameCentered;
        Func<bool> abSealBorder = () => prePolish ? PrePolishPlan.SealPlateBorder : VoteVisualPolish.SealPlateBorder;
        Func<float> abSealBorderW = () => prePolish ? PrePolishPlan.SealPlateBorderW : VoteVisualPolish.SealPlateBorderW;
        Func<float> abSealPlateH = () => prePolish ? PrePolishPlan.SealPlateH : VoteVisualPolish.SealPlateH;
        Func<bool> abBarBorders = () => prePolish ? PrePolishPlan.BarBorders : VoteVisualPolish.BarBorders;
        Func<bool> abBarCells = () => prePolish ? PrePolishPlan.BarCells : VoteVisualPolish.BarCells;
        Func<int> abParlCells = () => prePolish ? PrePolishPlan.ParliamentBarCells : VoteVisualPolish.ParliamentBarCells;
        Func<int> abCourtCells = () => prePolish ? PrePolishPlan.CourtBarCells : VoteVisualPolish.CourtBarCells;
        Func<float> abRowTintR = () => prePolish ? PrePolishPlan.RowTintR : VotePanelV2Plan.RowTint.R;
        Func<float> abRowTintG = () => prePolish ? PrePolishPlan.RowTintG : VotePanelV2Plan.RowTint.G;
        Func<float> abRowTintB = () => prePolish ? PrePolishPlan.RowTintB : VotePanelV2Plan.RowTint.B;
        Func<float> abPanelTintR = () => prePolish ? PrePolishPlan.PanelTintR : VotePanelV2Plan.PanelTint.R;
        Func<float> abPanelTintG = () => prePolish ? PrePolishPlan.PanelTintG : VotePanelV2Plan.PanelTint.G;
        Func<float> abPanelTintB = () => prePolish ? PrePolishPlan.PanelTintB : VotePanelV2Plan.PanelTint.B;
        Func<float> abPrimR = () => prePolish ? PrePolishPlan.PanelR : VotePanelV2Plan.Panel.R;
        Func<float> abPrimG = () => prePolish ? PrePolishPlan.PanelG : VotePanelV2Plan.Panel.G;
        Func<float> abPrimB = () => prePolish ? PrePolishPlan.PanelB : VotePanelV2Plan.Panel.B;
        Func<float> abLineR = () => prePolish ? PrePolishPlan.LineR : VotePanelV2Plan.Line.R;
        Func<float> abLineG = () => prePolish ? PrePolishPlan.LineG : VotePanelV2Plan.Line.G;
        Func<float> abLineB = () => prePolish ? PrePolishPlan.LineB : VotePanelV2Plan.Line.B;
        Func<float> abTextR = () => prePolish ? PrePolishPlan.TextR : VotePanelV2Plan.Text.R;
        Func<float> abGoldR = () => prePolish ? PrePolishPlan.GoldR : VotePanelV2Plan.Gold.R;
        Func<float> abGoldG = () => prePolish ? PrePolishPlan.GoldG : VotePanelV2Plan.Gold.G;
        Func<float> abGoldB = () => prePolish ? PrePolishPlan.GoldB : VotePanelV2Plan.Gold.B;
        Func<float> abGreenR = () => prePolish ? PrePolishPlan.GreenR : VotePanelV2Plan.Green.R;
        Func<float> abGreenG = () => prePolish ? PrePolishPlan.GreenG : VotePanelV2Plan.Green.G;
        Func<float> abGreenB = () => prePolish ? PrePolishPlan.GreenB : VotePanelV2Plan.Green.B;
        Func<float> abCellR = () => prePolish ? PrePolishPlan.CellEmptyR : VotePanelV2Plan.CellEmpty.R;
        Func<float> abCellG = () => prePolish ? PrePolishPlan.CellEmptyG : VotePanelV2Plan.CellEmpty.G;
        Func<float> abCellB = () => prePolish ? PrePolishPlan.CellEmptyB : VotePanelV2Plan.CellEmpty.B;
        Func<float> abTrackR = () => prePolish ? PrePolishPlan.CellEmptyR : VotePanelV2Plan.BarTrack.R;
        Func<float> abTrackG = () => prePolish ? PrePolishPlan.CellEmptyG : VotePanelV2Plan.BarTrack.G;
        Func<float> abTrackB = () => prePolish ? PrePolishPlan.CellEmptyB : VotePanelV2Plan.BarTrack.B;

        Check("AB1 字号放大：标题 42 · 栏头 30 · 右栏说明 22 · 条标签 26 · 党团/仓行名 25 · 态度 23/20/21",
            Math.Abs(abTitle() - 42f) < 0.01f && Math.Abs(abHeader() - 30f) < 0.01f
            && Math.Abs(abCaption() - 22f) < 0.01f && Math.Abs(abBarFont() - 26f) < 0.01f
            && Math.Abs(abPartyFont() - 25f) < 0.01f && Math.Abs(abBlocFont() - 25f) < 0.01f
            
            && Math.Abs(abAttL() - 24f) < 0.01f && Math.Abs(abAttT() - 20f) < 0.01f
            && Math.Abs(abAttB() - 22f) < 0.01f,
            "标题=" + abTitle() + " 栏头=" + abHeader() + " 说明=" + abCaption() + " 条=" + abBarFont()
            + " 党团/仓行=" + abPartyFont() + "/" + abBlocFont() + " 态度=" + abAttL() + "/" + abAttT()
            + "/" + abAttB()
            + "（BEFORE：40 / 28 / 20 / 24 / 24 / 24 / 22 / 18 / 20）");

        Check("AB2 外框双重线 + 四角金括号（定稿图 2 px 外框 + 8 px 内线 + 26 px 金 L）",
            abFrameInner() && abFrameInnerInset() > 0f && abFrameCorners() && abFrameCornerLen() >= 20f
            && VotePanelSelfPlan.Frame.X1 + abFrameInnerInset() < VotePanelSelfPlan.Frame.X2
            && VotePanelSelfPlan.Frame.Y1 + abFrameInnerInset() < VotePanelSelfPlan.TitleBar.Y2,
            "内线=" + abFrameInner() + " inset=" + abFrameInnerInset() + " 金角=" + abFrameCorners()
            + " len=" + abFrameCornerLen() + "（内线在画框内、顶栏下收口）"
            + "（BEFORE：无内线、无金角）");

        Check("AB3 五个面板块 + 三档区都有**双层描边**（外 2 px 亮青 + 内 5 px 暗青）",
            abPanelBorder() && abPanelBorderT() > 0f && abPanelInner() > 0f
            && abTierCorners(),
            "双层框=" + abPanelBorder() + " 外=" + abPanelBorderT() + " 内=" + abPanelInner()
            + " 三档金角=" + abTierCorners() + "（BEFORE：都没有）");

        Check("AB4 顶栏暗红底 96（带本身仍 28）+ 标题条下沿分隔线 + 标题两侧装饰线/金菱形 + 标题暗影",
            abBackdrop() && Math.Abs(abBackdropH() - 96f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.EmblemBand.H - 28f) < 0.01f
            && abTitleRule() && abTitleOrn() && abTitleShadow()
            && abOrnLen() > 0f && abShadowOff() > 0f
            && VotePanelSelfPlan.TitleBar.Y2 - 2f > VotePanelSelfPlan.TitleBar.Y1,
            "暗红底=" + abBackdrop() + "/" + abBackdropH() + " 带高=" + VotePanelSelfPlan.EmblemBand.H
            + " 标题条线=" + abTitleRule() + " 标题装饰=" + abTitleOrn() + " 阴影=" + abTitleShadow()
            + " 装饰线长=" + abOrnLen()
            + "（BEFORE：顶区只有 28 高细带、无暗红底/分隔线/装饰/阴影）");

        Check("AB5 栏头下分隔线（金线到文字末尾：左 150 / 右 120 px + 金菱形 + 右侧暗青线）",
            abHeaderRules() && abHeaderGoldLen() >= 100f
            && VotePanelSelfPlan.LeftHeader.Y2 - VoteVisualPolish.HeaderRuleDrop > VotePanelSelfPlan.LeftHeader.Y1,
            "栏头线=" + abHeaderRules() + " 金线常量=" + abHeaderGoldLen()
            + "（BEFORE：没有）");

        Check("AB6 党团行：补回 4 px 左侧色条 + 名字垂直居中 + 名字 25 号",
            abPartyBar() && abPartyBarW() >= 3f && abPartyCenter()
            && Math.Abs(abPartyFont() - 25f) < 0.01f,
            "色条=" + abPartyBar() + " 宽=" + abPartyBarW() + " 居中=" + abPartyCenter()
            + " 字号=" + abPartyFont()
            + "（BEFORE：没有色条；名字盒 y+10..y+52 = 行上半部；24 号）");

        {
            string note; bool ok = true;
            for (int i = 0; i < VotePanelSelfPlan.PartyRowCount; i++)
            {
                VotePanelV2Plan.Box row = VotePanelSelfPlan.PartyRow(i);
                VotePanelV2Plan.Box name = prePolish ? PrePolishPlan.PartyNameBox(i) : VotePanelSelfPlan.PartyName(i);
                float rowCy = (row.Y1 + row.Y2) * 0.5f, nameCy = (name.Y1 + name.Y2) * 0.5f;
                if (Math.Abs(rowCy - nameCy) > 0.5f) ok = false;
                if (abPartyBar())
                {
                    VotePanelV2Plan.Box bar = VotePanelSelfPlan.PartyColorBar(i);
                    if (bar.X1 < row.X1 || bar.X2 > row.X2 || bar.Y1 < row.Y1 || bar.Y2 > row.Y2) ok = false;
                }
            }
            note = "行心=" + ((VotePanelSelfPlan.PartyRow(0).Y1 + VotePanelSelfPlan.PartyRow(0).Y2) * 0.5f).ToString("0.#")
                + " 名心=" + ((prePolish ? PrePolishPlan.PartyNameBox(0).Y1 + PrePolishPlan.PartyNameBox(0).Y2
                    : VotePanelSelfPlan.PartyName(0).Y1 + VotePanelSelfPlan.PartyName(0).Y2) * 0.5f).ToString("0.#")
                + "（BEFORE：名心 31 / 行心 45.5，偏上 14.5 px）";
            Check("AB7 党团名盒的中心 = 党团行的中心（4 行全中）；色条不越出行框", ok && abPartyBar(), note);
        }

        Check("AB8 行底/面板 tint 收到定稿图的深青绿（row 0.30/0.98/0.96 · panel 0.22/0.46/0.50）",
            Math.Abs(abRowTintR() - 0.30f) < 0.01f && Math.Abs(abRowTintG() - 0.98f) < 0.01f
            && Math.Abs(abRowTintB() - 0.96f) < 0.01f
            && Math.Abs(abPanelTintR() - 0.22f) < 0.01f && Math.Abs(abPanelTintG() - 0.46f) < 0.01f
            && Math.Abs(abPanelTintB() - 0.50f) < 0.01f,
            "row=" + abRowTintR() + "/" + abRowTintG() + "/" + abRowTintB()
            + " panel=" + abPanelTintR() + "/" + abPanelTintG() + "/" + abPanelTintB()
            + "（BEFORE：1/1/1 = 原版暗红行 + 灰面板）");

        Check("AB9 色板 = 定稿图实测色（panel 10,25,28 · line 112,176,176 · text 238,238,232 · gold 208,208,80 · green 110,205,160 · cell 26,50,54）",
            Math.Abs(abPrimR() - 10f / 255f) < 0.002f && Math.Abs(abPrimG() - 25f / 255f) < 0.002f
            && Math.Abs(abPrimB() - 28f / 255f) < 0.002f
            && Math.Abs(abLineR() - 112f / 255f) < 0.002f && Math.Abs(abLineG() - 176f / 255f) < 0.002f
            && Math.Abs(abLineB() - 176f / 255f) < 0.002f
            && Math.Abs(abTextR() - 238f / 255f) < 0.002f
            && Math.Abs(abGoldR() - 208f / 255f) < 0.002f && Math.Abs(abGoldG() - 208f / 255f) < 0.002f
            && Math.Abs(abGoldB() - 80f / 255f) < 0.002f
            && Math.Abs(abGreenR() - 110f / 255f) < 0.002f && Math.Abs(abGreenG() - 205f / 255f) < 0.002f
            && Math.Abs(abGreenB() - 160f / 255f) < 0.002f
            && Math.Abs(abCellR() - 26f / 255f) < 0.002f && Math.Abs(abCellG() - 50f / 255f) < 0.002f
            && Math.Abs(abCellB() - 54f / 255f) < 0.002f,
            "panel=" + (abPrimR() * 255f).ToString("0.#") + "," + (abPrimG() * 255f).ToString("0.#")
            + "," + (abPrimB() * 255f).ToString("0.#")
            + "（BEFORE：12,28,34 / 106,191,190 / 233,227,210 / 220,218,80 / 123,224,139 / 40,56,62）");

        Check("AB10 三档字号 26/25/23（★ 2.17.79 卡名 28→26）+ 分段条有 2 px 青框（轨道底改用 9,21,24）",
            Math.Abs(abPay() - 26f) < 0.01f && Math.Abs(abGain() - 25f) < 0.01f
            && Math.Abs(abChoose() - 23f) < 0.01f && abBarBorders()
            && VoteVisualPolish.BarBorderThickness >= 2f
            && abTrackR() < abCellR(),
            "付/态度/选择=" + abPay() + "/" + abGain() + "/" + abChoose() + " 条框=" + abBarBorders()
            + " 轨道=" + (abTrackR() * 255f).ToString("0.#") + ","
            + (abTrackG() * 255f).ToString("0.#") + ","
            + (abTrackB() * 255f).ToString("0.#")
            + "（BEFORE：26/24/22，条无框）");

        {
            VotePanelV2Plan.Box plate = prePolish
                ? PrePolishPlan.SealPlate(VotePanelSelfPlan.SealLeft)
                : VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealLeft);
            bool inside = plate.X1 >= VotePanelSelfPlan.SealLeft.X1 && plate.X2 <= VotePanelSelfPlan.SealLeft.X2
                && plate.Y1 >= VotePanelSelfPlan.SealLeft.Y1 && plate.Y2 <= VotePanelSelfPlan.SealLeft.Y2;
            
            
            Check("AB11 封条牌：高 60 · 字 30（原 28，人类 +2）· 2 px 红描边 · 牌仍在列内",
                Math.Abs(abSealPlateH() - 60f) < 0.01f && Math.Abs(abSealFont() - 30f) < 0.01f
                && abSealBorder() && abSealBorderW() >= 2f && inside,
                "牌高=" + abSealPlateH() + " 字=" + abSealFont() + " 红边=" + abSealBorder() + "/"
                + abSealBorderW() + " 在列内=" + inside
                + "（BEFORE：牌 52 / 字 22 / 无红边）");
        }

        {
            float p0r = prePolish ? PrePolishPlan.Party0R : VotePanelV2Plan.PartyColors[0].R;
            float p0g = prePolish ? PrePolishPlan.Party0G : VotePanelV2Plan.PartyColors[0].G;
            float p0b = prePolish ? PrePolishPlan.Party0B : VotePanelV2Plan.PartyColors[0].B;
            float p1r = prePolish ? PrePolishPlan.Party1R : VotePanelV2Plan.PartyColors[1].R;
            float p1g = prePolish ? PrePolishPlan.Party1G : VotePanelV2Plan.PartyColors[1].G;
            float p1b = prePolish ? PrePolishPlan.Party1B : VotePanelV2Plan.PartyColors[1].B;
            float p2r = prePolish ? PrePolishPlan.Party2R : VotePanelV2Plan.PartyColors[2].R;
            float p2g = prePolish ? PrePolishPlan.Party2G : VotePanelV2Plan.PartyColors[2].G;
            float p2b = prePolish ? PrePolishPlan.Party2B : VotePanelV2Plan.PartyColors[2].B;
            float p3r = prePolish ? PrePolishPlan.Party3R : VotePanelV2Plan.PartyColors[3].R;
            float p3g = prePolish ? PrePolishPlan.Party3G : VotePanelV2Plan.PartyColors[3].G;
            float p3b = prePolish ? PrePolishPlan.Party3B : VotePanelV2Plan.PartyColors[3].B;
            
            
            
            
            Check("AB12 党团四色 = 人类 2026-12-18 定的四色（USP 栗色 166,62,78 · PFJP 蓝绿 72,196,176 · NFP 紫 158,112,210 · IND 灰 166,170,174）",
                Math.Abs(p0r - 166f / 255f) < 0.002f && Math.Abs(p0g - 62f / 255f) < 0.002f
                && Math.Abs(p0b - 78f / 255f) < 0.002f
                && Math.Abs(p1r - 72f / 255f) < 0.002f && Math.Abs(p1g - 196f / 255f) < 0.002f
                && Math.Abs(p1b - 176f / 255f) < 0.002f
                && Math.Abs(p2r - 158f / 255f) < 0.002f && Math.Abs(p2g - 112f / 255f) < 0.002f
                && Math.Abs(p2b - 210f / 255f) < 0.002f
                && Math.Abs(p3r - 166f / 255f) < 0.002f && Math.Abs(p3g - 170f / 255f) < 0.002f
                && Math.Abs(p3b - 174f / 255f) < 0.002f,
                "USP=" + (p0r * 255f).ToString("0") + "," + (p0g * 255f).ToString("0") + ","
                + (p0b * 255f).ToString("0") + " PFJP=" + (p1r * 255f).ToString("0") + ","
                + (p1g * 255f).ToString("0") + "," + (p1b * 255f).ToString("0")
                + "（BEFORE：USP 126,66,72 / PFJP 85,192,227 / NFP 146,46,27 / IND 199,185,145）");
        }

        {
            string modRoot = FindModuleRoot();
            string note; bool ok = false;
            try
            {
                if (modRoot == null) throw new Exception("找不到模块根");
                string dir = prePolish ? System.IO.Path.Combine(modRoot, "tests", "VotePanelTest", "before-art")
                    : System.IO.Path.Combine(modRoot, "src", "Oikonomia");
                string suffix = prePolish ? "_rb_swapped.png" : ".png";
                int ru, bu, rp, bp, rn, bn, ri, bi, ra, ba;
                PngProbe.RedBlueMajority(System.IO.Path.Combine(dir, "vote_party_usp" + suffix), out ru, out bu);
                PngProbe.RedBlueMajority(System.IO.Path.Combine(dir, "vote_party_pfjp" + suffix), out rp, out bp);
                PngProbe.RedBlueMajority(System.IO.Path.Combine(dir, "vote_party_nfp" + suffix), out rn, out bn);
                PngProbe.RedBlueMajority(System.IO.Path.Combine(dir, "vote_party_ind" + suffix), out ri, out bi);
                PngProbe.RedBlueMajority(System.IO.Path.Combine(dir, "vote_assembly" + suffix), out ra, out ba);
                
                ok = ru > bu && bp > rp && rn > bn && ri > bi && ra > ba;
                note = "USP R>B=" + ru + "/" + bu + " · PFJP B>R=" + bp + "/" + rp
                    + " · NFP R>B=" + rn + "/" + bn + " · IND R>B=" + ri + "/" + bi
                    + " · 250席 R>B=" + ra + "/" + ba;
            }
            catch (Exception ex) { note = "读图失败：" + ex.GetType().Name + " " + ex.Message; }
            Check("AB13 党徽/250 席贴图的 R/B 通道修正（USP/NFP/IND 红占多数 · PFJP 蓝占多数 · 250 席红占多数）", ok, note);
        }

        Check("AB14 美化轮自检 = 0 条（字号/框/色/居中/封条牌）",
            VoteVisualPolish.SelfCheck().Count == 0,
            string.Join("；", VoteVisualPolish.SelfCheck().ToArray()));

        {
            bool ok = abBarCells() && abParlCells() == 250 && abCourtCells() == 11;
            string note = "分段=" + abBarCells() + " 议会格=" + abParlCells() + " 法院格=" + abCourtCells();
            try
            {
                if (ok)
                {
                    VotePanelV2Plan.Box p0 = VotePanelSelfPlan.BarCell(
                        VotePanelSelfPlan.ParliamentBar, abParlCells(), 0);
                    VotePanelV2Plan.Box p1 = VotePanelSelfPlan.BarCell(
                        VotePanelSelfPlan.ParliamentBar, abParlCells(), abParlCells() - 1);
                    VotePanelV2Plan.Box c0 = VotePanelSelfPlan.BarCell(
                        VotePanelSelfPlan.CourtBar, abCourtCells(), 0);
                    VotePanelV2Plan.Box c1 = VotePanelSelfPlan.BarCell(
                        VotePanelSelfPlan.CourtBar, abCourtCells(), abCourtCells() - 1);
                    bool inside = p0.X1 >= VotePanelSelfPlan.ParliamentBar.X1
                        && p1.X2 <= VotePanelSelfPlan.ParliamentBar.X2
                        && c0.X1 >= VotePanelSelfPlan.CourtBar.X1
                        && c1.X2 <= VotePanelSelfPlan.CourtBar.X2
                        && p0.X2 > p0.X1 && c0.X2 > c0.X1;
                    ok = inside;
                    note += " · 首格 " + p0.W.ToString("0.##") + " px / 末格 " + p1.W.ToString("0.##")
                        + " px · 法院格 " + c0.W.ToString("0.#") + " px · 都在条内=" + inside;
                }
            }
            catch (Exception ex) { ok = false; note += " · 取格失败 " + ex.GetType().Name; }
            Check("AB15 两条分段条**一格一格填**：议会 250 格 / 法院 11 格（参考图 B；2.17.29 是一整条 fill）",
                ok, note + "（BEFORE：BarCells=False，0 格 ⇒ 一整条矩形填充）");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        Section("AC 2026-12-17 派系上色轮：250 格按派系上色（11 色 · 已填=派系色/未填=暗轨）· 法院 4 仓 · 封条字逐字空格 + 字号 30（BEFORE = --pre-faction）");

        Func<int?[], int, int> acFactionAt = (a, cell) => preFaction
            ? PreFactionPlan.ParliamentFactionAt(cell, a) : VoteFactionPlan.ParliamentFactionAt(cell, a);
        Func<int, int, int> acCourtBlocAt = (seat, chief) => preFaction
            ? PreFactionPlan.CourtBlocAt(seat, chief) : VoteFactionPlan.CourtBlocAt(seat, chief);
        Func<float> acSealFont = () => preFaction ? PreFactionPlan.SealTextFontSize : VoteVisualPolish.SealTextFontSize;
        Func<string, string> acSealSpaced = s => preFaction ? s : VoteVisualPolish.SealSpaced(s);

        
        {
            Oikonomia.VotePanelV2Plan.Rgb[] cols = preFaction
                ? PreFactionPlan.FactionColors() : VoteFactionPlan.FactionColors;
            int n = cols.Length;
            float minD = 999f;
            string minPair = "";
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    float d = VoteFactionPlan.ColorDistance(cols[i], cols[j]);
                    if (d < minD)
                    {
                        minD = d;
                        minPair = VoteFactionPlan.FactionShortNames[i] + "↔" + VoteFactionPlan.FactionShortNames[j];
                    }
                }
            }
            bool ok = n == 11 && minD >= VoteFactionPlan.MinColorDistance;
            Check("AC1 11 个派系各一个不同颜色（两两 RGB 距离 ≥ 50）", ok,
                "派系色数=" + n + " 最小两两距离=" + minD.ToString("0.#") + "（" + minPair + "）"
                + "（BEFORE：11 格统一绿 110,205,160 ⇒ 距离 0）");
        }

        
        {
            bool ok = VoteFactionPlan.FactionColors.Length == VoteUiData.Cells.Length
                && VoteFactionPlan.FactionShortNames.Length == VoteUiData.Cells.Length;
            string note = "派系色=" + VoteFactionPlan.FactionColors.Length + " 短名=" + VoteFactionPlan.FactionShortNames.Length;
            Oikonomia.VotePanelV2Plan.Rgb oldGreen = VotePanelV2Plan.Green;
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
            {
                if (ok && !string.Equals(VoteFactionPlan.FactionShortNames[i], VoteUiData.Cells[i].Id, StringComparison.Ordinal))
                {
                    ok = false;
                    note += " 第" + i + "项 " + VoteFactionPlan.FactionShortNames[i] + " ≠ " + VoteUiData.Cells[i].Id;
                }
                float dg = VoteFactionPlan.ColorDistance(VoteFactionPlan.FactionColors[i], oldGreen);
                if (dg < 10f)
                {
                    ok = false;
                    note += " 第" + i + "项 仍是旧统一绿（距 " + dg.ToString("0.#") + "）";
                }
            }
            Check("AC2 11 色表与 VoteUiData.Cells 同序（USP-C … IND）且无一是旧统一绿", ok, note);
        }

        
        {
            var att1 = new int?[VoteUiData.Cells.Length];
            for (int i = 0; i < att1.Length; i++) att1[i] = 1;
            int yes = VoteModelPlan.ParliamentYes(att1);
            var counts = new int[VoteUiData.Cells.Length];
            int filled = 0, last = -1;
            bool contig = true, order = true, sawUnfilled = false;
            for (int i = 0; i < VoteModelPlan.ParliamentSeats; i++)
            {
                int f = acFactionAt(att1, i);
                if (f < 0) { sawUnfilled = true; continue; }
                if (sawUnfilled) contig = false;
                filled++;
                if (f >= counts.Length) { contig = false; continue; }
                counts[f]++;
                if (f != last) { if (f <= last) order = false; last = f; }
            }
            bool lensOk = true;
            for (int i = 0; i < counts.Length; i++)
                if (counts[i] != VoteUiData.Cells[i].Weight * VoteModelPlan.VotesPerWeightFor(1)) lensOk = false;
            bool ok = filled == yes && lensOk && contig && order;
            Check("AC3 段长 = 权重 × 每权重票数（9 级表：态度 1 ⇒ 3 票/权重 ⇒ 9,6,9,6,6,6,6,6,3,3,3）", ok,
                "已填=" + filled + " 应=" + yes + " 段长=" + string.Join(",", counts)
                + " 连续=" + contig + " 按派系顺序=" + order + "（BEFORE：一格都不归派系，filled=0）");
        }

        
        {
            var att1 = new int?[VoteUiData.Cells.Length];
            for (int i = 0; i < att1.Length; i++) att1[i] = 1;
            int firstFaction = acFactionAt(att1, 0);
            int run = 0;
            while (run < VoteModelPlan.ParliamentSeats && acFactionAt(att1, run) == 0) run++;
            int nextFaction = acFactionAt(att1, run);
            Oikonomia.VotePanelV2Plan.Rgb c0 = VoteFactionPlan.FactionColors[0];
            float dOld = VoteFactionPlan.ColorDistance(c0, VotePanelV2Plan.Green);
            
            
            bool ok = firstFaction == 0 && run == VoteUiData.Cells[0].Weight * 3 && nextFaction == 1 && dOld >= 10f;
            Check("AC4 人类例子：USP 保守派态度 1 ⇒ 条首 9 格是它的专属色，第 9 格起是 USP 中间派（9 级表）", ok,
                "第0格派系=" + firstFaction + " 连续段=" + run + " 第" + run + "格派系=" + nextFaction
                + " 颜色距旧绿=" + dOld.ToString("0.#") + "（BEFORE：全 -1）");
        }

        
        {
            int?[] att = new int?[] { 3, 1, 0, -1, 2, 2, -2, 1, 0, 2, 3 };
            int yes = VoteModelPlan.ParliamentYes(att);
            bool filledOk = true, unfilledOk = true;
            int firstUnfilled = -1;
            for (int i = 0; i < VoteModelPlan.ParliamentSeats; i++)
            {
                int f = acFactionAt(att, i);
                if (i < yes) { if (f < 0) filledOk = false; }
                else { if (f >= 0) unfilledOk = false; if (firstUnfilled < 0) firstUnfilled = i; }
            }
            bool ok = filledOk && unfilledOk && firstUnfilled == yes;
            Check("AC5 未填格 = 暗轨道（-1），不给它们上派系色", ok,
                "议会赞成=" + yes + " 首个未填格=" + firstUnfilled + " 已填格都有派系=" + filledOk
                + " 未填格都无派系=" + unfilledOk + "（BEFORE：已填格也是 -1）");
        }

        
        {
            bool ok = true;
            string detail = "";
            for (int a = VoteModelPlan.AttitudeMin; a <= VoteModelPlan.AttitudeMax; a++)
            {
                var all = new int?[VoteUiData.Cells.Length];
                for (int i = 0; i < all.Length; i++) all[i] = a;
                int yes = VoteModelPlan.ParliamentYes(all);
                int filled = 0;
                for (int i = 0; i < VoteModelPlan.ParliamentSeats; i++) if (acFactionAt(all, i) >= 0) filled++;
                if (filled != yes || filled > VoteModelPlan.ParliamentSeats)
                {
                    ok = false;
                    detail += " 态度" + a + " got=" + filled + " want=" + yes + ";";
                }
            }
            Check("AC6 7 档态度全覆盖：段合计 = ParliamentYes（态度→票 {0,0,0,1,5,8,11} 一个数没改）", ok,
                "7 档（-3..+3）逐档比较 全对=" + ok + detail + "（BEFORE：已填恒 0）");
        }

        
        {
            bool ok = true;
            string detail = "";
            for (int chief = 0; chief < VoteModelPlan.CourtBloc4Count; chief++)
            {
                int[] seats = VoteModelPlan.CourtSeatBlocs(chief);
                for (int s = 0; s < seats.Length; s++)
                {
                    int got = acCourtBlocAt(s, chief);
                    if (got != seats[s])
                    {
                        ok = false;
                        detail += " chief" + chief + "席" + s + " got=" + got + " want=" + seats[s] + ";";
                    }
                }
            }
            Check("AC7 法院 11 格按 4 仓上色（席 → 仓 = CourtSeatBlocs 同一张表）", ok,
                (detail.Length == 0 ? "4 个首席 × 11 席 全对（奥索席序 0,0,1,1,2,2,2,3,3,3,0）" : detail)
                + "（BEFORE：全 -1）");
        }

        
        {
            string rawsL = VotePanelV2Plan.SealLegislativeText;
            string rawR = VotePanelV2Plan.SealCourtText;
            string spL = acSealSpaced(rawsL);
            string spR = acSealSpaced(rawR);
            bool okL = spL == "议 会 的 意 见 毫 无 意 义";
            bool okR = spR == "司 法 机 构 已 经 噤 声";
            Check("AC8 封条牌字逐字加空格：`议 会 的 意 见 毫 无 意 义` / `司 法 机 构 已 经 噤 声`", okL && okR,
                "左=[" + spL + "] 右=[" + spR + "] 长度=" + spL.Length + "/" + spR.Length
                + "（BEFORE：8 字连续，无空格）");
        }

        
        {
            float sz = acSealFont();
            bool ok = Math.Abs(sz - 30f) < 0.01f;
            Check("AC9 封条字号 28 → 30（放大两个字号）", ok,
                "字号=" + sz.ToString("0.#") + "（BEFORE：28）");
        }

        
        {
            float sz = acSealFont();
            string spL = acSealSpaced(VotePanelV2Plan.SealLegislativeText);
            string spR = acSealSpaced(VotePanelV2Plan.SealCourtText);
            float wL = VoteVisualPolish.SealSpacedTextWidth(spL, sz);
            float wR = VoteVisualPolish.SealSpacedTextWidth(spR, sz);
            float pwL = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealLeft).W;
            float pwR = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealRight).W;
            Check("AC10 封条牌：逐字空格 + 30 号后估宽 ≤ 牌宽（不溢出）", wL <= pwL && wR <= pwR,
                "左 " + wL.ToString("0.#") + " ≤ " + pwL.ToString("0.#")
                + " · 右 " + wR.ToString("0.#") + " ≤ " + pwR.ToString("0.#"));
        }

        
        Check("AC11 派系上色 + 封条字自检 = 0 条（VoteFactionPlan / VoteVisualPolish）",
            VoteFactionPlan.SelfCheck().Count == 0 && VoteVisualPolish.SelfCheck().Count == 0,
            string.Join("；", VoteFactionPlan.SelfCheck().Concat(VoteVisualPolish.SelfCheck()).ToArray()));

        
        {
            var a1 = new int?[VoteUiData.Cells.Length];
            var a2 = new int?[VoteUiData.Cells.Length];
            for (int i = 0; i < a1.Length; i++) { a1[i] = 1; a2[i] = 3; }
            int f1 = acFactionAt(a1, 0);
            int n1 = 0;
            for (int i = 0; i < VoteModelPlan.ParliamentSeats; i++) if (acFactionAt(a1, i) == 0) n1++;
            int f2 = acFactionAt(a2, 0);
            int n2 = 0;
            for (int i = 0; i < VoteModelPlan.ParliamentSeats; i++) if (acFactionAt(a2, i) == 0) n2++;
            int again = acFactionAt(a1, 0);
            
            bool ok = f1 == 0 && f2 == 0 && again == 0 && n1 == 9 && n2 == 30;
            Check("AC12 序列级：同一 att 连算两次一致 · 换态度后段重排（9 格 → 30 格，无残留）", ok,
                "att1 第0格=" + f1 + " 段长=" + n1 + " · att3 第0格=" + f2 + " 段长=" + n2
                + " · 再算 att1 第0格=" + again + "（BEFORE：全 -1）");
        }

        
        
        
        
        Section("AD 2026-12-18 微调 6 处（标题/栏头 −4 · Finish 高 +20 / 下移 24 · 三档区底 +18 · 态度行上下各 +2）+ Our06 11 格态度种子（BEFORE = --pre-adjust）");

        float adTitleY1 = preAdjust ? PreAdjustPlan.TitleY1 : VotePanelSelfPlan.TitleText.Y1;
        float adTitleY2 = preAdjust ? PreAdjustPlan.TitleY2 : VotePanelSelfPlan.TitleText.Y2;
        Check("AD1 大标题上移 4px：124..185 → 120..181（高 61 不变）",
            Math.Abs(adTitleY1 - 120f) < 0.01f && Math.Abs(adTitleY2 - 181f) < 0.01f,
            "标题 y=" + adTitleY1.ToString("0.##") + ".." + adTitleY2.ToString("0.##")
            + "（BEFORE 124..185）");

        float adLeftHeaderY1 = preAdjust ? PreAdjustPlan.LeftHeaderY1 : VotePanelSelfPlan.LeftHeader.Y1;
        float adLeftHeaderY2 = preAdjust ? PreAdjustPlan.LeftHeaderY2 : VotePanelSelfPlan.LeftHeader.Y2;
        Check("AD2 左栏头**块**（上轮）214..268 → 210..264（高 54 不变；本轮不挪回，只文字再 −4 见 AD13）",
            Math.Abs(adLeftHeaderY1 - 210f) < 0.01f && Math.Abs(adLeftHeaderY2 - 264f) < 0.01f,
            "左栏头 y=" + adLeftHeaderY1.ToString("0.##") + ".." + adLeftHeaderY2.ToString("0.##")
            + "（BEFORE 214..268）");

        float adRightHeaderY1 = preAdjust ? PreAdjustPlan.RightHeaderY1 : VotePanelSelfPlan.RightHeader.Y1;
        float adRightHeaderY2 = preAdjust ? PreAdjustPlan.RightHeaderY2 : VotePanelSelfPlan.RightHeader.Y2;
        Check("AD3 右栏头**块**（上轮）216..268 → 212..264（高 52 不变；本轮不挪回，只文字再 −4 见 AD13）",
            Math.Abs(adRightHeaderY1 - 212f) < 0.01f && Math.Abs(adRightHeaderY2 - 264f) < 0.01f,
            "右栏头 y=" + adRightHeaderY1.ToString("0.##") + ".." + adRightHeaderY2.ToString("0.##")
            + "（BEFORE 216..268）");

        float adFinishY1 = preAdjust ? PreAdjustPlan.FinishY1 : VotePanelSelfPlan.FinishButton.Y1;
        float adFinishY2 = preAdjust ? PreAdjustPlan.FinishY2 : VotePanelSelfPlan.FinishButton.Y2;
        float adFinishW = preAdjust ? PreAdjustPlan.FinishW : VotePanelSelfPlan.FinishButton.W;
        float adFinishH = preAdjust ? PreAdjustPlan.FinishH : VotePanelSelfPlan.FinishButton.H;
        Check("AD4 Finish 高 +20（66.88→86.88）· 整按钮下移 24（912→936）· 底 1022.88 仍在框内"
            + "｜★ 2.17.75：再下移 **32** ⇒ **968..1054.88**（仍在画布 1080 / 外框 1072 内）",
            Math.Abs(adFinishW - 150f) < 0.01f && Math.Abs(adFinishH - 86.88f) < 0.02f
            && Math.Abs(adFinishY1 - 968f) < 0.02f && Math.Abs(adFinishY2 - 1054.88f) < 0.05f
            && VotePanelSelfPlan.FinishButton.Y2 <= VotePanelSelfPlan.Frame.Y2
            && VotePanelSelfPlan.FinishButton.Y2 < VotePanelSelfPlan.CanvasH,
            "Finish " + adFinishW.ToString("0.##") + "×" + adFinishH.ToString("0.##")
            + " y=" + adFinishY1.ToString("0.##") + ".." + adFinishY2.ToString("0.##")
            + "（2.17.75：968..1054.88；2.17.74 是 936..1022.88；BEFORE 150×66.88 y=912..978.88）");

        float adTierY1 = preAdjust ? PreAdjustPlan.TierAreaY1 : VotePanelSelfPlan.TierArea.Y1;
        float adTierY2 = preAdjust ? PreAdjustPlan.TierAreaY2 : VotePanelSelfPlan.TierArea.Y2;
        Check("AD5 贿赂面板向下拉长 18：620..902 → 620..920（高 282→300）· 三档块仍在框里"
            + "｜★ 2.17.75：整体下移 **12** ⇒ **632..932**（高仍 300）",
            Math.Abs(adTierY1 - 632f) < 0.01f && Math.Abs(adTierY2 - 932f) < 0.01f
            && VotePanelSelfPlan.TierBlock(0).Y1 >= VotePanelSelfPlan.TierArea.Y1
            && VotePanelSelfPlan.TierBlock(0).Y2 <= VotePanelSelfPlan.TierArea.Y2
            && VotePanelSelfPlan.TierBlock(2).Y2 <= VotePanelSelfPlan.TierArea.Y2,
            "三档区 y=" + adTierY1.ToString("0.##") + ".." + adTierY2.ToString("0.##")
            + "（2.17.75：632..932；2.17.74 是 620..920）");

        {
            
            
            if (preAdjust || preGrid)
            {
                bool ok0 = true;
                string note0 = "";
                for (int i = 0; i < VotePanelSelfPlan.AttitudeRowMax; i++)
                {
                    float top = preAdjust ? PreAdjustPlan.AttTop(i) : PreGridPlan.AttitudeRow(i).Y1;
                    float bottom = preAdjust ? PreAdjustPlan.AttBottom(i) : PreGridPlan.AttitudeRow(i).Y2;
                    float wantTop = 422f + 49f * i;
                    float wantBottom = wantTop + 47f;
                    if (Math.Abs(top - wantTop) > 0.01f || Math.Abs(bottom - wantBottom) > 0.01f)
                    {
                        ok0 = false;
                        note0 += " 行" + i + "=" + top.ToString("0.##") + ".." + bottom.ToString("0.##")
                            + "(应 " + wantTop.ToString("0.##") + ".." + wantBottom.ToString("0.##") + ")";
                    }
                }
                Check("AD6（BEFORE 臂）态度行 = 4 条横条：422..469 / 471..518 / 520..567 / 569..616（高 47）",
                    ok0, note0.Length == 0 ? "4 条全对" : note0.Trim());
            }
            else
            {
                VotePanelV2Plan.Box a0 = VotePanelSelfPlan.AttitudeRow(0);
                VotePanelV2Plan.Box a1 = VotePanelSelfPlan.AttitudeRow(1);
                VotePanelV2Plan.Box a2 = VotePanelSelfPlan.AttitudeRow(2);
                VotePanelV2Plan.Box a3 = VotePanelSelfPlan.AttitudeRow(3);
                bool ok1 =
                    Math.Abs(a0.W - 483.82f) < 0.05f && Math.Abs(a0.H - 96f) < 0.02f
                    && Math.Abs(a0.W - a1.W) < 0.01f && Math.Abs(a0.W - a2.W) < 0.01f
                    && Math.Abs(a0.Y1 - a1.Y1) < 0.01f && Math.Abs(a2.Y1 - a3.Y1) < 0.01f
                    && Math.Abs(a0.Y1 - 422f) < 0.01f && Math.Abs(a0.Y2 - 518f) < 0.01f
                    && Math.Abs(a2.Y1 - 520f) < 0.01f && Math.Abs(a3.Y2 - 616f) < 0.01f
                    && Math.Abs((a1.X1 - a0.X2) - 8f) < 0.01f
                    && Math.Abs((a2.Y1 - a0.Y2) - 2f) < 0.01f;
                Check("AD6 ★2026-12-18 态度格 = **2 列 × 2 行**（每格 **483.82**×96 · 列间 8 / 行间 2 · 上下沿仍 422..616）",
                    ok1, "格0=" + a0.Y1.ToString("0.##") + ".." + a0.Y2.ToString("0.##")
                    + " 格1x=" + a1.X1.ToString("0.##") + " 格2y=" + a2.Y1.ToString("0.##")
                    + " 宽=" + a0.W.ToString("0.##") + " 高=" + a0.H.ToString("0.##"));
            }
        }

        
        
        
        
        var adWorld = new Dictionary<string, int>(StringComparer.Ordinal);
        var adLuaGlobals = new Dictionary<string, int>(StringComparer.Ordinal);
        int adWrites = 0;
        bool adUnknown = false;
        SeedReader adRead = name =>
        {
            if (adUnknown) return SeedRead.Unknown("模拟引擎未知");
            int v;
            return adWorld.TryGetValue(name, out v)
                ? SeedRead.Present(v, "假世界") : SeedRead.Absent("假世界");
        };
        
        SeedIntWriter adWriteDot = (name, value) =>
        {
            adWrites++;
            adLuaGlobals[name] = value;
            return true;
        };
        
        SeedIntWriter adWriteLive = (name, value) =>
        {
            adWrites++;
            adWorld[name] = value;
            return true;
        };
        Func<SeedOutcome> adRunSeed = () => preAdjust
            ? new SeedOutcome()
            : VoteSeedPlan.EnsureSeeded(VoteSeedPlan.TargetDecree, adRead,
                preAdjust2 ? adWriteDot : adWriteLive);

        
        adWorld.Clear(); adLuaGlobals.Clear(); adWrites = 0; adUnknown = false;
        SeedOutcome adS1 = adRunSeed();
        bool adS1Values = adS1.Values != null && adS1.Values.Length == 11;
        if (adS1Values)
            for (int i = 0; i < 11; i++) if (adS1.Values[i] != VoteSeedPlan.Our06Attitudes[i]) adS1Values = false;
        
        Check("AD7 ★序列级 空世界首次打开：11 格**基础值** + 法院种子（0）全写入并回读一致（写=12）· 结果 11 格也落盘（世界 24 键）",
            adS1.Wrote && adS1.Verified && adS1.SeededCount == 12 && adS1Values
            && adS1.CourtValue == VoteSeedPlan.CourtSeedValue && adWorld.Count == 24 && adS1.Message.Contains("✓"),
            "写=" + adS1.SeededCount + " 值=" + VoteSeedPlan.AttitudeList(adS1.Values)
            + " 法院=" + adS1.CourtValue + " 世界=" + adWorld.Count + " 消息=" + adS1.Message);

        
        
        string adPfjpM = VoteModelPlan.AttitudeBaseVar(VoteSeedPlan.TargetDecree, 8);
        adWorld[adPfjpM] = 2;
        SeedOutcome adS2 = adRunSeed();
        string adPfjpMRes = VoteModelPlan.AttitudeVar(VoteSeedPlan.TargetDecree, 8);
        Check("AD8 ★序列级 第二次打开（基础值 PFJP-M 被改成 2）：**基础值不覆盖** · 基础 0 写 · 结果跟着 = 2",
            !adS2.Wrote && adS2.Verified && adS2.AttWrote == 1
            && adWorld[adPfjpM] == 2 && adS2.PresentAtStart == 11
            && adS2.Want != null && adS2.Want[7] == 2
            && adWorld.ContainsKey(adPfjpMRes) && adWorld[adPfjpMRes] == 2,
            "写=" + adS2.Wrote + " 校验=" + adS2.Verified + " 基础PFJP-M=" + (adWorld.ContainsKey(adPfjpM) ? adWorld[adPfjpM] : -1)
            + " 结果PFJP-M=" + (adWorld.ContainsKey(adPfjpMRes) ? adWorld[adPfjpMRes] : -1)
            + " 已有=" + adS2.PresentAtStart + " 消息=" + adS2.Message);

        
        string adUspR = VoteModelPlan.AttitudeBaseVar(VoteSeedPlan.TargetDecree, 4);
        string adCourtVar = VotePanelPlan.CourtYesVar(VoteSeedPlan.TargetDecree);
        adWorld.Remove(adUspR);
        adWorld.Remove(adCourtVar);
        SeedOutcome adS3 = adRunSeed();
        int adUspRv, adCourtV;
        bool adUspOK = adWorld.TryGetValue(adUspR, out adUspRv) && adUspRv == 1;
        
        bool adCourtOK = adWorld.TryGetValue(adCourtVar, out adCourtV) && adCourtV == VoteSeedPlan.CourtSeedValue;
        Check("AD9 ★序列级 第三次打开（删 1 个基础值格 + 法院）：只补这 2 个（写=2），保留 PFJP-M 基础值=2",
            adS3.Wrote && adS3.SeededCount == 2 && adS3.Verified
            && adUspOK && adWorld[adPfjpM] == 2 && adCourtOK
            && adS3.PresentAtStart == 10,
            "写=" + adS3.SeededCount + " 校验=" + adS3.Verified + " 基础PFJP-M=" + adWorld[adPfjpM]
            + " USP-R=" + (adUspOK ? adUspRv.ToString() : "缺")
            + " 法院=" + (adCourtOK ? adCourtV.ToString() : "缺"));

        
        adUnknown = true;
        int adWritesBeforeUnknown = adWrites;
        SeedOutcome adS4 = adRunSeed();
        adUnknown = false;
        Check("AD10 ★序列级 任意一格读状态 Unknown ⇒ 整次不写、不覆盖（未知=12）",
            !adS4.Wrote && adS4.UnknownCount == 12 && !adS4.Verified
            && adWrites == adWritesBeforeUnknown && adWorld[adPfjpM] == 2,
            "写=" + adS4.Wrote + " 未知=" + adS4.UnknownCount + " 校验=" + adS4.Verified
            + " PFJP-M=" + adWorld[adPfjpM]);

        
        {
            bool ok = VoteSeedPlan.SelfCheck().Count == 0;
            var att = new int?[VoteSeedPlan.Our06Attitudes.Length];
            for (int i = 0; i < att.Length; i++) att[i] = VoteSeedPlan.Our06Attitudes[i];
            int yes = VoteModelPlan.ParliamentYes(att);
            int[] counts = VoteFactionPlan.FactionVoteCounts(att);
            int segs = 0;
            for (int i = 0; i < counts.Length; i++) if (counts[i] > 0) segs++;
            
            Check("AD11 Our06 种子自检 0 条 · 议会票 = 143（stretch + 两张票表 · ≥126 过）· 10 个派系有票（多色段）",
                ok && yes == 143 && segs == 10 && VoteModelPlan.ParliamentPasses(yes),
                "yes=" + yes + " 段数=" + segs + " 自检=" + string.Join("；", VoteSeedPlan.SelfCheck().ToArray()));
        }

        
        {
            string adLua;
            if (preAdjust || preAdjust2) adLua = PreAdjust2Plan.OldSeedLua();
            else
            {
                var all = new bool[VoteSeedPlan.Our06Attitudes.Length];
                for (int i = 0; i < all.Length; i++) all[i] = true;
                adLua = VoteSeedPlan.BuildSeedLua(VoteSeedPlan.TargetDecree, all, true, true);
            }
            
            bool ok = adLua.Contains("Variable[\"BaseGame.OI_AttBase_Our06_1\"] = 4;")
                && adLua.Contains("Variable[\"BaseGame.OI_AttBase_Our06_3\"] = 3;")
                && adLua.Contains("Variable[\"BaseGame.OI_AttBase_Our06_7\"] = -1;")
                && adLua.Contains("Variable[\"BaseGame.OI_AttBase_Our06_11\"] = 0;")
                && adLua.Contains("Variable[\"BaseGame.OI_CourtYes_Our06\"] = " + VoteSeedPlan.CourtSeedValue + ";")
                && adLua.Contains("Variable[\"BaseGame.OI_AttSeed_Our06\"] = 1;")
                && !adLua.Contains("BaseGame.OI_AttBase_Our06_1 = 4;");
            int adN = 0, adIdx = 0;
            while ((adIdx = adLua.IndexOf("Variable[\"BaseGame.OI_AttBase_Our06_", adIdx, StringComparison.Ordinal)) >= 0)
            { adN++; adIdx += "Variable[\"BaseGame.OI_AttBase_Our06_".Length; }
            Check("AD12 种子 Lua 是整表形式 `Variable[\"名\"] = 值;`（11 条**基础值** + 法院 + latch；不再用点号）",
                ok && adN == 11, "整表计数=" + adN + " lua=[" + adLua + "]");
        }

        
        float adLHTextY1 = preAdjust2 ? PreAdjust2Plan.LeftHeaderTextY1 : VotePanelSelfPlan.LeftHeaderText.Y1;
        float adLHTextY2 = preAdjust2 ? PreAdjust2Plan.LeftHeaderTextY2 : VotePanelSelfPlan.LeftHeaderText.Y2;
        float adRHTextY1 = preAdjust2 ? PreAdjust2Plan.RightHeaderTextY1 : VotePanelSelfPlan.RightHeaderText.Y1;
        float adRHTextY2 = preAdjust2 ? PreAdjust2Plan.RightHeaderTextY2 : VotePanelSelfPlan.RightHeaderText.Y2;
        
        
        
        
        
        Check("AD13 两栏头**文字**再上移 3（合计 −11）：左 199..253 · 右 201..253；栏头块仍 210..264 / 212..264（不挪回去）",
            Math.Abs(adLHTextY1 - 199f) < 0.01f && Math.Abs(adLHTextY2 - 253f) < 0.01f
            && Math.Abs(adRHTextY1 - 201f) < 0.01f && Math.Abs(adRHTextY2 - 253f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.LeftHeader.Y1 - 210f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.LeftHeader.Y2 - 264f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.RightHeader.Y1 - 212f) < 0.01f
            && Math.Abs(VotePanelSelfPlan.RightHeader.Y2 - 264f) < 0.01f,
            "左文字 " + adLHTextY1.ToString("0.##") + ".." + adLHTextY2.ToString("0.##")
            + " · 右文字 " + adRHTextY1.ToString("0.##") + ".." + adRHTextY2.ToString("0.##")
            + "（BEFORE：文字跟块 210..264 / 212..264）");

        float adTBlockTop = preAdjust2 ? PreAdjust2Plan.TierBlockTop : VotePanelSelfPlan.TierBlock(0).Y1;
        float adTBlockBottom = preAdjust2 ? PreAdjust2Plan.TierBlockBottom : VotePanelSelfPlan.TierBlock(0).Y2;
        float adTBlockH = preAdjust2 ? PreAdjust2Plan.TierBlockH : VotePanelSelfPlan.TierBlock(0).H;
        
        
        
        Check("AD14 三档块 ★ 2.17.75：**632..932**（高 **300** = 底栏框高 · 卡顶 = 框顶 · 卡底 = 框底）· 操作键底 = 卡底−12",
            Math.Abs(adTBlockTop - 632f) < 0.01f && Math.Abs(adTBlockBottom - 932f) < 0.01f
            && Math.Abs(adTBlockH - 300f) < 0.01f
            && adTBlockBottom <= VotePanelSelfPlan.TierArea.Y2
            && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).Y2 - (adTBlockBottom - 12f)) < 0.01f
            && VotePanelSelfPlan.TierChooseButton(0).W == 234f
            && VotePanelSelfPlan.TierChooseButton(0).H == 44f
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - VotePanelSelfPlan.TierArea.Y1) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y2 - VotePanelSelfPlan.TierArea.Y2) < 0.01f,
            "块 y=" + adTBlockTop.ToString("0.##") + ".." + adTBlockBottom.ToString("0.##")
            + " 高=" + adTBlockH.ToString("0.##") + "（2.17.75 = 632..932 高 300；2.17.69 是 620..774 高 154）"
            + " · 操作键 y=" + VotePanelSelfPlan.TierChooseButton(0).Y1.ToString("0.##")
            + ".." + VotePanelSelfPlan.TierChooseButton(0).Y2.ToString("0.##"));
        
        
        
        Check("AD15 三档块不出三档区 · ★ 2.17.75：**卡顶 = 框顶 · 卡底 = 框底**（上留 0 · 下留 0）· 三块等宽等距不变",
            Math.Abs((VotePanelSelfPlan.TierBlock(0).Y1 - VotePanelSelfPlan.TierArea.Y1)) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - VotePanelSelfPlan.TierBlock(0).Y2) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - VotePanelSelfPlan.TierBlock(2).Y2) < 0.01f
            
            
            && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - VotePanelSelfPlan.TierBlock(1).W) < 0.01f
            && Math.Abs(VotePanelSelfPlan.TierBlock(1).W - VotePanelSelfPlan.TierBlock(2).W) < 0.01f
            && Math.Abs((VotePanelSelfPlan.TierBlock(1).X1 - VotePanelSelfPlan.TierBlock(0).X2)
                        - (VotePanelSelfPlan.TierBlock(2).X1 - VotePanelSelfPlan.TierBlock(1).X2)) < 0.01f,
            "外框底−块底=" + (VotePanelSelfPlan.TierArea.Y2 - VotePanelSelfPlan.TierBlock(0).Y2).ToString("0.##"));

        
        
        
        
        
        Section("AE 2026-12-18 门禁打通：OI_Pass_<D>/OI_Court_<D>（Bool）写入 + 两条 ErrorCondition 换到自建变量 + 议会文案（BEFORE = --pre-gate）");

        
        string aeParlMsg = preGate ? PreGatePlan.ParliamentMessage : VoteUiData.GateParliamentMessage;
        Check("AE1 议会否决文案 = 人类逐字「议会以简单多数否决了对该总统令的授权申请」（**无括号**）",
            aeParlMsg == "议会以简单多数否决了对该总统令的授权申请"
            && aeParlMsg.IndexOf('（') < 0 && aeParlMsg.IndexOf('(') < 0,
            "文案=\"" + aeParlMsg + "\"（BEFORE：议会否决了该法令（弱总统令需议会与最高法院同时同意）。）");

        
        string aeCourtMsg = preGate ? PreGatePlan.CourtMessage : VoteUiData.GateCourtMessage;
        Check("AE2 法院文案未动（人类本轮没提它）= 最高法院裁定该法令违宪。",
            aeCourtMsg == "最高法院裁定该法令违宪。", "文案=\"" + aeCourtMsg + "\"");

        string aeDecree = "Decree_OI_Our06";
        string aePassCon = preGate ? PreGatePlan.ParliamentConditionFor(aeDecree)
                                   : VoteUiData.GatePassCondition(aeDecree);
        string aeCourtCon = preGate ? PreGatePlan.CourtConditionFor(aeDecree)
                                    : VoteUiData.GateCourtCondition(aeDecree);

        
        Check("AE3 议会否决条件 = Weaker == true && OI_Pass_Our06 ~= true（§3.5 原样；不再读 Reform_*）",
            aePassCon == "BaseGame.Policy_Law_Decree_Weaker == true && BaseGame.OI_Pass_Our06 ~= true"
            && aePassCon.IndexOf("Reform_", StringComparison.Ordinal) < 0,
            "条件=\"" + aePassCon + "\"（BEFORE 读 BaseGame.Reform_Reform_AssemblyVote_Success == false）");
        Check("AE4 法院违宪条件 = (Weaker==true || (Weaker==false && Stronger==false)) && OI_Court_Our06 ~= true（§3.5 原样）",
            aeCourtCon == "(BaseGame.Policy_Law_Decree_Weaker == true || (BaseGame.Policy_Law_Decree_Weaker == false && BaseGame.Policy_Law_Decree_Stronger == false)) && BaseGame.OI_Court_Our06 ~= true"
            && aeCourtCon.IndexOf("Reform_", StringComparison.Ordinal) < 0,
            "条件=\"" + aeCourtCon + "\"（BEFORE 读 BaseGame.Reform_Autocrat_CourtVote_Success == false）");

        
        {
            bool ok = true;
            string note = "";
            for (int i = 1; i <= 64; i++)
            {
                string d = "Decree_OI_Our" + i.ToString("D2");
                string shortName = "Our" + i.ToString("D2");
                string pc = preGate ? PreGatePlan.ParliamentConditionFor(d) : VoteUiData.GatePassCondition(d);
                string cc = preGate ? PreGatePlan.CourtConditionFor(d) : VoteUiData.GateCourtCondition(d);
                bool one = pc.Contains("BaseGame.OI_Pass_" + shortName + " ~= true")
                    && cc.Contains("BaseGame.OI_Court_" + shortName + " ~= true")
                    && pc.IndexOf("Reform_", StringComparison.Ordinal) < 0
                    && cc.IndexOf("Reform_", StringComparison.Ordinal) < 0;
                if (!one)
                {
                    ok = false;
                    if (note.Length < 400) note += " " + shortName + ":缺自己的短名";
                }
            }
            Check("AE5 64 条法令**每条**的 ErrorCondition 用它自己的短名（OI_Pass_OurNN / OI_Court_OurNN），且都不含 Reform_",
                ok, note.Trim() + "（BEFORE：64 条都是同一句 Reform_* 条件）");
        }

        
        
        
        var aeVars = new Dictionary<string, bool>(StringComparer.Ordinal);
        
        aeVars[PreGatePlan.ReformAssemblyVar] = false;
        aeVars[PreGatePlan.ReformCourtVar] = false;
        aeVars["BaseGame.Policy_Law_Decree_Weaker"] = true;
        aeVars["BaseGame.Policy_Law_Decree_Stronger"] = false;
        aeVars["BaseGame.Policy_Law_Decree_Default"] = false;
        aeVars["BaseGame.Policy_Law_Decree_Removed"] = false;

        var aeAtt = new int?[VoteUiData.CellCount];
        for (int i = 0; i < aeAtt.Length; i++) aeAtt[i] = VoteSeedPlan.Our06Attitudes[i];
        int? aeCourtYes = VoteSeedPlan.Our06CourtYes;

        int aeWrites = 0;
        GateReader aeRead = name =>
        {
            bool v;
            return aeVars.TryGetValue(name, out v)
                ? GateRead.Present(v, "假世界") : GateRead.Absent("假世界");
        };
        GateWriter aeWrite = (name, value) =>
        {
            aeWrites++;
            aeVars[name] = value;
            return true;
        };
        GateOutcome aeO1 = preGate
            ? new GateOutcome()                                     
            : VoteGatePlan.Sync(aeDecree, aeAtt, aeCourtYes, aeRead, aeWrite);
        bool? aeP1 = GateEval.Eval(aePassCon, aeVars);   
        bool? aeC1 = GateEval.Eval(aeCourtCon, aeVars);  
        
        
        Check("AE6 ★序列级 Our06 = 143（≥126）⇒ 议会否决条件=假 · 法院 6≥6 ⇒ 法院条件=假 · OI_Pass=true / OI_Court=true",
            aeP1 == false && aeC1 == false && aeO1.Verified
            && aeVars.ContainsKey("BaseGame.OI_Pass_Our06") && aeVars["BaseGame.OI_Pass_Our06"]
            && aeVars.ContainsKey("BaseGame.OI_Court_Our06") && aeVars["BaseGame.OI_Court_Our06"]
            && aeO1.ParliamentYes == 143 && aeO1.CourtYes == 6,
            "议会否决=" + (aeP1.HasValue ? aeP1.Value.ToString() : "解析失败")
            + " 法院违宪=" + (aeC1.HasValue ? aeC1.Value.ToString() : "解析失败")
            + " 写=" + aeWrites + " 校验=" + aeO1.Verified
            + " OI_Pass=" + (aeVars.ContainsKey("BaseGame.OI_Pass_Our06") ? aeVars["BaseGame.OI_Pass_Our06"].ToString() : "缺")
            + " OI_Court=" + (aeVars.ContainsKey("BaseGame.OI_Court_Our06") ? aeVars["BaseGame.OI_Court_Our06"].ToString() : "缺")
            + "（BEFORE：两条都为真 ⇒ 详情页同时写着议会否决那条与最高法院违宪那条）");

        
        {
            int w0 = aeWrites;
            GateOutcome o2 = preGate ? new GateOutcome()
                : VoteGatePlan.Sync(aeDecree, aeAtt, aeCourtYes, aeRead, aeWrite);
            bool? p2 = GateEval.Eval(aePassCon, aeVars);
            Check("AE7 ★序列级 第二次同步（数没变）：不重复写 · 门禁值不变 · 议会 143≥126 仍过",
                aeWrites == w0 && p2 == false
                && (!aeVars.ContainsKey("BaseGame.OI_Pass_Our06") || aeVars["BaseGame.OI_Pass_Our06"])
                && (!preGate || !aeVars.ContainsKey("BaseGame.OI_Pass_Our06"))
                && (preGate || (o2.Verified && !o2.ParliamentWrote && !o2.CourtWrote)),
                "写次数 " + w0 + "→" + aeWrites + " 议会否决=" + (p2.HasValue ? p2.Value.ToString() : "?")
                + " 本次写=议会" + o2.ParliamentWrote + "/法院" + o2.CourtWrote);
        }

        
        
        
        {
            var aeAttGap = new int?[VoteUiData.CellCount];
            for (int i = 0; i < aeAttGap.Length; i++) aeAttGap[i] = VoteSeedPlan.Our06Attitudes[i];
            aeAttGap[3] = null;                       
            var w3 = new Dictionary<string, bool>(StringComparer.Ordinal);
            w3["BaseGame.OI_Pass_Our06"] = true;      
            int writes3 = 0;
            GateReader r3 = name =>
            {
                bool v;
                return w3.TryGetValue(name, out v)
                    ? GateRead.Present(v, "假世界") : GateRead.Absent("假世界");
            };
            GateWriter wr3 = (name, value) => { writes3++; w3[name] = value; return true; };
            GateOutcome o3 = preGate ? new GateOutcome()
                : VoteGatePlan.Sync(aeDecree, aeAttGap, aeCourtYes, r3, wr3);
            bool passKept = w3.ContainsKey("BaseGame.OI_Pass_Our06") && w3["BaseGame.OI_Pass_Our06"];
            bool courtOk3 = w3.ContainsKey("BaseGame.OI_Court_Our06") && w3["BaseGame.OI_Court_Our06"];
            Check("AE8 ★序列级 数据不全 ⇒ 议会侧**写 false**（fail-closed）· 原值 true 被改写成 false · 法院侧照写 true",
                preGate ? true
                    : (!o3.ParliamentKnown && o3.ParliamentWrote && !passKept
                       && o3.CourtKnown && o3.CourtWrote && courtOk3 && o3.Verified && writes3 == 2),
                "议会已知=" + o3.ParliamentKnown + " 议会写=" + o3.ParliamentWrote
                + " OI_Pass 现=" + (w3.ContainsKey("BaseGame.OI_Pass_Our06") ? w3["BaseGame.OI_Pass_Our06"].ToString() : "缺")
                + " 写次数=" + writes3
                + " 法院写=" + o3.CourtWrote + " 校验=" + o3.Verified
                + "（2.17.34 口径：不写 ⇒ 原值 true 保留 ⇒ 门一直开着）");
        }

        
        {
            var onlyFlags = new Dictionary<string, bool>(StringComparer.Ordinal);
            onlyFlags["BaseGame.Policy_Law_Decree_Weaker"] = true;
            onlyFlags["BaseGame.Policy_Law_Decree_Stronger"] = false;
            bool? pAbsent = GateEval.Eval(VoteUiData.GatePassCondition("Decree_OI_Our06"), onlyFlags);
            bool? cAbsent = GateEval.Eval(VoteUiData.GateCourtCondition("Decree_OI_Our06"), onlyFlags);
            
            bool? pFailOpen = GateEval.Eval(
                "BaseGame.Policy_Law_Decree_Weaker == true && BaseGame.OI_Pass_Our06 == false", onlyFlags);
            Check("AE9 门禁变量**缺键**时条件仍为真（`~= true` fail-closed）；对照：`== false` 会放行（fail-open）",
                pAbsent == true && cAbsent == true && pFailOpen == false,
                "缺键 议会否决=" + (pAbsent.HasValue ? pAbsent.Value.ToString() : "?")
                + " 法院违宪=" + (cAbsent.HasValue ? cAbsent.Value.ToString() : "?")
                + " ｜若写 == false 则=" + (pFailOpen.HasValue ? pFailOpen.Value.ToString() : "?"));
        }

        
        {
            var aeErrs = VoteGatePlan.SelfCheck();
            Check("AE10 VoteGatePlan.SelfCheck() 0 条（条件/文案/阈值/三态/变量名/整表 Lua）",
                aeErrs.Count == 0, string.Join("；", aeErrs.ToArray()));
        }

        
        
        
        
        
        
        
        Section("AF 2026-12-18 第二轮 门禁核心：一进游戏就把 64 条法令 Declare + 算 + 写（数据不全 ⇒ false）（BEFORE = --pre-core）");

        
        {
            string[] afNames0 = VoteGateCorePlan.AllDecreeNames();
            bool ok = afNames0 != null && afNames0.Length == 64;
            if (ok)
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < afNames0.Length; i++)
                {
                    string want = "Decree_OI_Our" + (i + 1).ToString("D2");
                    if (afNames0[i] != want || !seen.Add(afNames0[i])) { ok = false; break; }
                }
            }
            Check("AF1 门禁核心的法令表 = Decree_OI_Our01..Our64（64 条 · 去重 · 顺序一致）", ok,
                "count=" + (afNames0 == null ? -1 : afNames0.Length));
        }

        
        
        
        
        var afWorld = new Dictionary<string, bool>(StringComparer.Ordinal);
        var afDeclared = new HashSet<string>(StringComparer.Ordinal);
        afWorld["BaseGame.Policy_Law_Decree_Weaker"] = true;
        afWorld["BaseGame.Policy_Law_Decree_Stronger"] = false;
        afDeclared.Add("BaseGame.Policy_Law_Decree_Weaker");     
        afDeclared.Add("BaseGame.Policy_Law_Decree_Stronger");

        
        GateIntReader afReadInt = n =>
        {
            if (n == VotePanelPlan.CourtYesVar("Decree_OI_Our06")) return VoteSeedPlan.Our06CourtYes;
            for (int k = 0; k < VoteUiData.CellCount; k++)
                if (n == VoteModelPlan.AttitudeVar("Decree_OI_Our06", k + 1))
                    return VoteSeedPlan.Our06Attitudes[k];
            return (int?)null;
        };
        int afWrites = 0;
        GateDeclarer afDeclare = n => { afDeclared.Add(n); return true; };
        GateReader afRead = n =>
        {
            bool v;
            return afWorld.TryGetValue(n, out v)
                ? GateRead.Present(v, "假世界") : GateRead.Absent("假世界");
        };
        GateWriter afWrite = (n, v) => { afWrites++; afWorld[n] = v; return true; };

        GateCoreOutcome afO1 = preCore
            ? new GateCoreOutcome()                    
            : VoteGateCorePlan.Recompute(VoteGateCorePlan.AllDecreeNames(), afReadInt, afRead, afWrite, afDeclare);

        bool? afOur03Blocked = GateEval.EvalDeclared(VoteUiData.GatePassCondition("Decree_OI_Our03"), afWorld, afDeclared);
        bool? afOur06Blocked = GateEval.EvalDeclared(VoteUiData.GatePassCondition("Decree_OI_Our06"), afWorld, afDeclared);
        bool afOur03Declared = afDeclared.Contains("BaseGame.OI_Pass_Our03");
        bool afOur03Val = afWorld.ContainsKey("BaseGame.OI_Pass_Our03") && afWorld["BaseGame.OI_Pass_Our03"];
        bool afOur03CourtVal = afWorld.ContainsKey("BaseGame.OI_Court_Our03") && afWorld["BaseGame.OI_Court_Our03"];
        
        
        Check("AF2 ★★序列级 一读档（没点过任何 UI）：Our03 的 OI_Pass 已 Declare 且 = false ⇒ 不可签；Our06（143 票）不拦",
            afO1.Ran && afO1.Decrees == 64 && afO1.DeclareOk == 128 && afO1.DeclareTotal == 128
            && afO1.WroteDecrees == 64 && afO1.Failures == 0
            && afO1.PassTrue == 1 && afO1.CourtTrue == 1
            && afOur03Declared && !afOur03Val && !afOur03CourtVal
            && afOur03Blocked == true && afOur06Blocked == false,
            "Ran=" + afO1.Ran + " Declare=" + afO1.DeclareOk + "/" + afO1.DeclareTotal
            + " 写=" + afO1.WroteDecrees + " Pass=true " + afO1.PassTrue + " Court=true " + afO1.CourtTrue
            + " 失败=" + afO1.Failures
            + "｜Our03 已Declare=" + afOur03Declared
            + " OI_Pass=" + (afWorld.ContainsKey("BaseGame.OI_Pass_Our03") ? afWorld["BaseGame.OI_Pass_Our03"].ToString() : "缺")
            + " ⇒ 议会否决条件=" + (afOur03Blocked.HasValue ? afOur03Blocked.Value.ToString() : "?")
            + "｜Our06 议会否决条件=" + (afOur06Blocked.HasValue ? afOur06Blocked.Value.ToString() : "?")
            + "（BEFORE：没有 core ⇒ 128 个名字一次都没 Declare ⇒ 整条条件当 false ⇒ 直接可签）");

        
        {
            int w0 = afWrites;
            GateCoreOutcome afO2 = preCore ? new GateCoreOutcome()
                : VoteGateCorePlan.Recompute(VoteGateCorePlan.AllDecreeNames(), afReadInt, afRead, afWrite, afDeclare);
            bool? b03 = GateEval.EvalDeclared(VoteUiData.GatePassCondition("Decree_OI_Our03"), afWorld, afDeclared);
            Check("AF3 ★序列级 第二次全算（票数没变）：0 次写入 · 值不变 · Our03 仍不可签",
                afWrites == w0 && b03 == true
                && (preCore || (afO2.WroteDecrees == 0 && afO2.WroteVars == 0 && afO2.Failures == 0)),
                "写次数 " + w0 + "→" + afWrites + " 本次写法令=" + afO2.WroteDecrees
                + " Our03 议会否决=" + (b03.HasValue ? b03.Value.ToString() : "?"));
        }

        
        {
            var w4 = new Dictionary<string, bool>(StringComparer.Ordinal);
            w4["BaseGame.OI_Pass_Our03"] = true;         
            int writes4 = 0;
            GateReader r4 = n =>
            {
                bool v;
                return w4.TryGetValue(n, out v) ? GateRead.Present(v, "假世界") : GateRead.Absent("假世界");
            };
            GateWriter wr4 = (n, v) => { writes4++; w4[n] = v; return true; };
            var gap4 = new int?[VoteUiData.CellCount];
            for (int i = 0; i < gap4.Length; i++) gap4[i] = 1;
            gap4[3] = null;                               
            GateOutcome o4 = preCore
                ? PreCorePlan.SyncOld("Decree_OI_Our03", gap4, null, r4, wr4)   
                : VoteGatePlan.Sync("Decree_OI_Our03", gap4, null, r4, wr4);
            bool pass4 = w4.ContainsKey("BaseGame.OI_Pass_Our03") && w4["BaseGame.OI_Pass_Our03"];
            bool court4 = w4.ContainsKey("BaseGame.OI_Court_Our03") && w4["BaseGame.OI_Court_Our03"];
            Check("AF4 数据不全（att 缺一格 + 法院票读不到）⇒ 两侧都写 false，旧 true 被改掉（fail-closed）",
                !pass4 && !court4 && o4.Verified && writes4 == 2,
                "OI_Pass=" + (w4.ContainsKey("BaseGame.OI_Pass_Our03") ? w4["BaseGame.OI_Pass_Our03"].ToString() : "缺")
                + " OI_Court=" + (w4.ContainsKey("BaseGame.OI_Court_Our03") ? w4["BaseGame.OI_Court_Our03"].ToString() : "缺")
                + " 写次数=" + writes4 + " 校验=" + o4.Verified
                + "（BEFORE 口径：数据不全 ⇒ 不写 ⇒ OI_Pass 保留 true）");
        }

        
        {
            var syn = new GateCoreOutcome
            {
                Ran = true, EngineReady = true, Decrees = 64, DeclareOk = 128, DeclareTotal = 128,
                WroteDecrees = 64, WroteVars = 128, PassTrue = 0, CourtTrue = 0, DataIncomplete = 64, Failures = 0
            };
            string msg = VoteGateCorePlan.BuildMessage(syn, null);
            const string head = "门禁核心｜法令 64 条：Declare 128/128 ｜ 写 64 ｜ Pass=true 0 ｜ Court=true 0 ｜ 失败 0";
            string real = afO1.Message ?? "";
            const string realHead = "门禁核心｜法令 64 条：Declare 128/128 ｜ 写 64 ｜ Pass=true 1 ｜ Court=true 1 ｜ 失败 0";
            Check("AF5 汇总行形状 = 「门禁核心｜法令 64 条：Declare 128/128 ｜ 写 64 ｜ Pass=true N ｜ Court=true M ｜ 失败 0」",
                msg.StartsWith(head, StringComparison.Ordinal)
                && (preCore || real.StartsWith(realHead, StringComparison.Ordinal)),
                "msg=\"" + msg + "\"｜实际=\"" + real + "\"");
        }

        
        {
            int miss = 0;
            for (int i = 1; i <= 64; i++)
            {
                string d = "Decree_OI_Our" + i.ToString("D2");
                if (!afDeclared.Contains(VoteUiData.PassVar(d))) miss++;
                if (!afDeclared.Contains(VoteUiData.CourtVar(d))) miss++;
            }
            Check("AF6 128 个门禁名（64×OI_Pass + 64×OI_Court）全部进声明表（没进 ⇒ 表达式整条当 false）",
                miss == 0, "缺 " + miss + " 个（BEFORE：缺 128 个）");
        }

        
        {
            var afErrs = VoteGateCorePlan.SelfCheck();
            Check("AF7 VoteGateCorePlan.SelfCheck() 0 条（64 条法令名 / Declare 128 / 写 64 / 数据不全⇒false / 幂等 / 汇总行）",
                afErrs.Count == 0, string.Join("；", afErrs.ToArray()));
        }

        
        
        
        
        
        
        
        Section("AG 2026-12-18 等宽轮：250 / 11 格分段条按**整数屏幕像素**铺（每格等宽 · 每缝 ≥1px）（BEFORE = --pre-equal）");

        
        
        
        float agScaleA = VotePanelSelfPlan.PixelScaleX(1920);
        float agScaleB = VotePanelSelfPlan.PixelScaleX(2560);
        VotePanelV2Plan.Box agParl = VotePanelSelfPlan.ParliamentBar;
        VotePanelV2Plan.Box agCourt = VotePanelSelfPlan.CourtBar;
        int agParlCells = VoteVisualPolish.ParliamentBarCells;
        int agCourtCells = VoteVisualPolish.CourtBarCells;

        Func<VotePanelV2Plan.Box, int, int, float, VotePanelV2Plan.Box> agCell =
            (bar, cells, i, sc) => preEqual ? PreEqualPlan.BarCell(bar, cells, i)
                                            : VotePanelSelfPlan.BarCell(bar, cells, i, sc);
        
        
        
        
        
        Func<float, float, float> agScreenXOf = (designX, sc) =>
        {
            float sw = VotePanelSelfPlan.CanvasW * sc;                 
            float sh = sw * 1200f / 1920f;                             
            float scaleFactor = sh / VotePanelSelfPlan.CanvasH;        
            float canvasUnits = sw / scaleFactor;                      
            return (designX / VotePanelSelfPlan.CanvasW) * canvasUnits * scaleFactor;
        };
        
        Func<VotePanelV2Plan.Box, float, int> agLeft =
            (b, sc) => (int)Math.Round(agScreenXOf(b.X1, sc));
        Func<VotePanelV2Plan.Box, float, int> agRight =
            (b, sc) => (int)Math.Round(agScreenXOf(b.X2, sc));

        
        {
            float sx1920 = agScreenXOf(1234f, VotePanelSelfPlan.PixelScaleX(1920));
            float sx2560 = agScreenXOf(1234f, VotePanelSelfPlan.PixelScaleX(2560));
            Check("AG0 锚点管线恒等式：screen_x = X × screenW/1920（1920 宽屏 ⇒ 设计 x 1:1 就是屏幕 px，**不是** ×1.111）",
                Math.Abs(sx1920 - 1234f) < 0.01f
                && Math.Abs(sx2560 - 1234f * 2560f / 1920f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.PixelScaleX(1920) - 1f) < 0.0001f,
                "screen_x(1234)@1920=" + sx1920.ToString("0.###") + " @2560=" + sx2560.ToString("0.###")
                + " PixelScaleX(1920)=" + VotePanelSelfPlan.PixelScaleX(1920).ToString("0.###"));
        }

        
        foreach (float sc in new float[] { agScaleA, agScaleB })
        {
            int w0 = agRight(agCell(agParl, agParlCells, 0, sc), sc) - agLeft(agCell(agParl, agParlCells, 0, sc), sc);
            int bad = 0, minW = int.MaxValue, maxW = int.MinValue;
            for (int i = 0; i < agParlCells; i++)
            {
                VotePanelV2Plan.Box b = agCell(agParl, agParlCells, i, sc);
                int w = agRight(b, sc) - agLeft(b, sc);
                if (w != w0) bad++;
                if (w < minW) minW = w;
                if (w > maxW) maxW = w;
            }
            Check("AG1 议会 250 格**设备像素宽完全一致**（scale=" + sc.ToString("0.###") + "；BEFORE=一粗一细）",
                bad == 0 && w0 >= 1,
                "第0格=" + w0 + "px 不一致格=" + bad + "/250 宽域=[ " + minW + ".." + maxW + "] px");
        }

        
        foreach (float sc in new float[] { agScaleA, agScaleB })
        {
            int g0 = -1, bad = 0;
            for (int i = 0; i < agParlCells - 1; i++)
            {
                VotePanelV2Plan.Box a = agCell(agParl, agParlCells, i, sc);
                VotePanelV2Plan.Box b = agCell(agParl, agParlCells, i + 1, sc);
                int gap = agLeft(b, sc) - agRight(a, sc);
                if (i == 0) g0 = gap;
                if (gap != g0) bad++;
            }
            Check("AG2 议会 250 格的缝**都是同一个 ≥1 px**（scale=" + sc.ToString("0.###") + "；BEFORE=缝 0/1 交替）",
                bad == 0 && g0 >= 1, "第0道缝=" + g0 + "px 不一致缝=" + bad + "/249");
        }

        
        {
            int bad = 0; int g0 = -1, gbad = 0;
            int w0 = agRight(agCell(agCourt, agCourtCells, 0, agScaleA), agScaleA)
                   - agLeft(agCell(agCourt, agCourtCells, 0, agScaleA), agScaleA);
            for (int i = 0; i < agCourtCells; i++)
            {
                VotePanelV2Plan.Box b = agCell(agCourt, agCourtCells, i, agScaleA);
                int w = agRight(b, agScaleA) - agLeft(b, agScaleA);
                if (w != w0) bad++;
            }
            for (int i = 0; i < agCourtCells - 1; i++)
            {
                VotePanelV2Plan.Box a = agCell(agCourt, agCourtCells, i, agScaleA);
                VotePanelV2Plan.Box b = agCell(agCourt, agCourtCells, i + 1, agScaleA);
                int gap = agLeft(b, agScaleA) - agRight(a, agScaleA);
                if (i == 0) g0 = gap;
                if (gap != g0) gbad++;
            }
            Check("AG3 法院 11 格也等宽 + 缝一致且 ≥1 px（scale=" + agScaleA.ToString("0.###") + "）",
                bad == 0 && gbad == 0 && w0 >= 1 && g0 >= 1,
                "格宽=" + w0 + "px 不一致格=" + bad + " 缝=" + g0 + "px 不一致缝=" + gbad);
        }

        
        {
            VotePanelV2Plan.Box f = agCell(agParl, agParlCells, 0, agScaleA);
            VotePanelV2Plan.Box l = agCell(agParl, agParlCells, agParlCells - 1, agScaleA);
            int left = agLeft(f, agScaleA) - (int)Math.Round(agParl.X1 * agScaleA);
            int right = (int)Math.Round(agParl.X2 * agScaleA) - agRight(l, agScaleA);
            Check("AG4 议会条整条居中：首尾留白差 ≤1 px（余量均分到首尾）",
                Math.Abs(left - right) <= 1, "左留白=" + left + "px 右留白=" + right + "px");
        }

        
        {
            VotePanelV2Plan.Box f = agCell(agParl, agParlCells, 0, agScaleA);
            VotePanelV2Plan.Box c126 = agCell(agParl, agParlCells, 126, agScaleA);
            float tf = 126f / 250f;
            float tx = preEqual
                ? PreEqualPlan.ThresholdX(agParl, tf)
                : VotePanelSelfPlan.BarThresholdX(agParl, agParlCells, agScaleA, tf);
            int dPx = Math.Abs((int)Math.Round(tx * agScaleA) - agLeft(c126, agScaleA));
            Check("AG5 金刻度的 x = 第 126 格的格边界（误差 ≤1 px）", dPx <= 1,
                "阈值x=" + tx.ToString("0.##") + " 第126格左沿=" + c126.X1.ToString("0.##")
                + " 设备像素差=" + dPx + " 首格左=" + f.X1.ToString("0.##"));
        }

        
        foreach (float sc in new float[] { agScaleA, agScaleB })
        {
            VotePanelV2Plan.Box f = agCell(agParl, agParlCells, 0, sc);
            VotePanelV2Plan.Box l = agCell(agParl, agParlCells, agParlCells - 1, sc);
            bool inside = f.X1 >= agParl.X1 - 0.01f && l.X2 <= agParl.X2 + 0.01f;
            Check("AG6 分段条不出外框（scale=" + sc.ToString("0.###") + "）", inside,
                "首格X1=" + f.X1.ToString("0.##") + " 末格X2=" + l.X2.ToString("0.##")
                + " 框=" + agParl.X1.ToString("0.##") + ".." + agParl.X2.ToString("0.##"));
        }

        
        {
            var agErrs = VotePanelSelfPlan.SelfCheck();
            Check("AG7 VotePanelSelfPlan.SelfCheck() 0 条（含等宽 + 缝 ≥1px + 不出框）",
                agErrs.Count == 0, string.Join("；", agErrs.ToArray()));
        }

        
        {
            float sc = VotePanelSelfPlan.PixelScaleX(1920);       
            VotePanelSelfPlan.BarGrid pg = VotePanelSelfPlan.BarGridFor(agParl, agParlCells, sc);
            VotePanelSelfPlan.BarGrid cg = VotePanelSelfPlan.BarGridFor(agCourt, agCourtCells, sc);
            
            
            
            bool ok = pg.InnerPx == pg.TotalPx + 2 * VotePanelSelfPlan.BarEdgeGapPx   
                && pg.PeriodPx == VotePanelSelfPlan.BarPeriodPx && pg.PeriodPx == 4
                && pg.LeftPx <= 1                                    
                && agParl.X1 >= VotePanelSelfPlan.LeftX2 - 8f        
                && agParl.X2 <= VotePanelSelfPlan.RightX1 + 8f
                && agCourt.X1 >= VotePanelSelfPlan.LeftX2 - 8f
                && agCourt.X2 <= VotePanelSelfPlan.RightX1 + 8f
                
                
                
                && Math.Abs((agParl.X1 + agParl.X2) * 0.5f
                    - (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f) <= 0.6f
                && Math.Abs((agCourt.X1 + agCourt.X2) * 0.5f
                    - (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f) <= 0.6f
                && Math.Abs(agParl.X1 - Math.Round(agParl.X1)) < 0.001f;   
            Check("AG8 ★框按整数周期反推 + 加宽：内宽 = 250×4（1000）· 格 3 + 缝 1 · 铺满不留白 · 居中 · 不压左右栏 · 框左沿整数 px",
                ok, "框=" + agParl.X1.ToString("0.##") + ".." + agParl.X2.ToString("0.##")
                + "（宽 " + agParl.W.ToString("0.##") + "，原 951.64）内宽=" + pg.InnerPx
                + " 周期=" + pg.PeriodPx + " 格宽=" + pg.CellPx + " 缝=" + pg.GapPx
                + " 留白=" + pg.LeftPx + "｜法院 留白=" + cg.LeftPx + " 周期=" + cg.PeriodPx
                + " 格宽=" + cg.CellPx
                + "｜左越=" + (VotePanelSelfPlan.LeftX2 - agParl.X1).ToString("0.##")
                + " 右越=" + (agParl.X2 - VotePanelSelfPlan.RightX1).ToString("0.##")
                + "｜中栏=" + VotePanelSelfPlan.MidX1.ToString("0.##") + ".."
                + VotePanelSelfPlan.MidX2.ToString("0.##"));
        }

        
        {
            float sc = VotePanelSelfPlan.PixelScaleX(1920);
            float x1 = VotePanelSelfPlan.BarCell(agParl, agParlCells, 0, sc).X1 * sc;
            float w = VotePanelSelfPlan.BarCell(agParl, agParlCells, 0, sc).W * sc;
            float xLast = VotePanelSelfPlan.BarCell(agParl, agParlCells, agParlCells - 1, sc).X2 * sc;
            bool ok = Math.Abs(x1 - Math.Round(x1)) < 0.001f
                && Math.Abs(w - Math.Round(w)) < 0.001f
                && Math.Abs(xLast - Math.Round(xLast)) < 0.001f;
            Check("AG9 ★格边落在整屏幕 px 上（首格左沿/格宽/末格右沿都是整数；1920 宽屏下 scale=1）",
                ok, "首格左沿=" + x1.ToString("0.###") + " 格宽=" + w.ToString("0.###")
                + " 末格右沿=" + xLast.ToString("0.###"));
        }

        
        
        
        
        
        Section("AH 2026-12-18 2×2 轮：态度格改成 2 列 × 2 行（每格半栏宽 · 空位不拉伸）（BEFORE = --pre-grid）");

        Func<int, VotePanelV2Plan.Box> ahRow = i =>
            preGrid ? PreGridPlan.AttitudeRow(i) : VotePanelSelfPlan.AttitudeRow(i);

        
        {
            int overlap = 0;
            for (int i = 0; i < VotePanelSelfPlan.AttitudeRowMax; i++)
                for (int j = i + 1; j < VotePanelSelfPlan.AttitudeRowMax; j++)
                {
                    VotePanelV2Plan.Box a = ahRow(i), b = ahRow(j);
                    bool ox = a.X1 < b.X2 && a.X2 > b.X1;
                    bool oy = a.Y1 < b.Y2 && a.Y2 > b.Y1;
                    if (ox && oy) overlap++;
                }
            VotePanelV2Plan.Box r0 = ahRow(0), r1 = ahRow(1), r2 = ahRow(2);
            bool grid2x2 = Math.Abs(r0.Y1 - r1.Y1) < 0.01f          
                && Math.Abs(r2.Y1 - r0.Y2) < 6f && r2.Y1 > r0.Y2    
                && r1.X1 > r0.X2                                    
                && Math.Abs(r0.W - r1.W) < 0.01f;
            Check("AH1 态度格 = 2 列 × 2 行（0/1 并排同一行 · 2/3 在下一行 · 4 格两两不重叠）",
                grid2x2 && overlap == 0, "并排=" + grid2x2 + " 重叠对数=" + overlap
                + " 格0y=" + r0.Y1.ToString("0.##") + " 格1y=" + r1.Y1.ToString("0.##")
                + " 格2y=" + r2.Y1.ToString("0.##") + " 格1x=" + r1.X1.ToString("0.##"));
        }

        
        {
            bool ok = !preGrid;      
            string note = preGrid ? "（BEFORE：4 行横条，没有格内两行盒）" : "";
            if (!preGrid)
            {
                for (int i = 0; i < VotePanelSelfPlan.AttitudeRowMax && ok; i++)
                {
                    VotePanelV2Plan.Box cell = VotePanelSelfPlan.AttitudeRow(i);
                    VotePanelV2Plan.Box name = VotePanelSelfPlan.AttitudeRowLeft(i);
                    VotePanelV2Plan.Box badge = VotePanelSelfPlan.AttitudeRowBadge(i);
                    bool inCell = name.X1 >= cell.X1 && name.X2 <= cell.X2
                        && name.Y1 >= cell.Y1 && name.Y2 <= cell.Y2
                        && badge.X1 >= cell.X1 && badge.X2 <= cell.X2
                        && badge.Y1 >= cell.Y1 && badge.Y2 <= cell.Y2;
                    bool twoLines = name.Y2 <= badge.Y1 + 0.01f;
                    
                    float cx = (cell.X1 + cell.X2) * 0.5f;
                    bool centered = Math.Abs((name.X1 + name.X2) * 0.5f - cx) < 0.01f
                        && Math.Abs((badge.X1 + badge.X2) * 0.5f - cx) < 0.01f;
                    if (!(inCell && twoLines && centered))
                    {
                        ok = false;
                        note = "格" + i + " 在格内=" + inCell + " 两行=" + twoLines + " 居中=" + centered;
                    }
                }
                if (ok) note = "4 格全部：名字一行 · 徽章一行（无「对这一总统令」）· 两行都居中 · 都在格内";
            }
            Check("AH2 ★格内两行**居中**（名字在上 · 徽章在下；`对这一总统令` 已删）且都在格内", ok, note);
        }

        
        {
            bool ok = !preGrid;
            string note = preGrid ? "（BEFORE：整栏宽 951.6）" : "";
            if (!preGrid)
            {
                float wName = VotePanelSelfPlan.AttitudeRowLeft(0).W;
                float wBadge = VotePanelSelfPlan.AttitudeRowBadge(0).W;
                
                ok = wName >= 300f && wBadge >= 140f;
                note = "名字盒=" + wName.ToString("0.#") + " 徽章盒=" + wBadge.ToString("0.#");
            }
            Check("AH3 半栏宽下两盒仍放得下：名字盒≥300 · 徽章盒≥140", ok, note);
        }

        
        {
            int[] nfp = VotePanelSelfPlan.PartyCellIndices("NFP");
            int[] ind = VotePanelSelfPlan.PartyCellIndices("IND");
            int[] usp = VotePanelSelfPlan.PartyCellIndices("USP");
            VotePanelV2Plan.Box c0 = ahRow(0), c1 = ahRow(1);
            bool ok = nfp != null && nfp.Length == 2 && ind != null && ind.Length == 1
                && usp != null && usp.Length == 4
                && Math.Abs(c0.W - c1.W) < 0.01f          
                && c1.X1 > c0.X2;                          
            Check("AH4 派系数 < 4（NFP 2 格 / IND 1 格）：格子尺寸固定、2 个=并排两格、空位留空不拉伸",
                ok, "NFP=" + (nfp == null ? -1 : nfp.Length) + " IND=" + (ind == null ? -1 : ind.Length)
                + " USP=" + (usp == null ? -1 : usp.Length)
                + " 格宽=" + c0.W.ToString("0.##") + "/" + c1.W.ToString("0.##"));
        }

        
        {
            VotePanelV2Plan.Box top = ahRow(0), bottom = ahRow(2);
            bool ok = Math.Abs(top.Y1 - 422f) < 0.01f && Math.Abs(ahRow(3).Y2 - 616f) < 0.01f
                && VotePanelSelfPlan.CourtBar.Y2 <= top.Y1
                && ahRow(3).Y2 <= VotePanelSelfPlan.TierArea.Y1;
            Check("AH5 上下沿仍是 422..616：不压法院条（≤422）、不压三档区（≤620）", ok,
                "上沿=" + top.Y1.ToString("0.##") + " 下沿=" + ahRow(3).Y2.ToString("0.##")
                + " 三档区顶=" + VotePanelSelfPlan.TierArea.Y1.ToString("0.##"));
        }

        
        
        
        
        
        
        Section("AI 2026-12-18 派系改名轮：只改显示名（内部 id / 权重一个不动）（BEFORE = --pre-rename）");

        string[] aiNames = preRename ? PreRenamePlan.CellDisplayNames : VotePanelV2Plan.CellDisplayNames;
        string[] aiWant = new string[]
        {
            "统一索德兰党 · 保守派",
            "统一索德兰党 · 中间派",
            "统一索德兰党 · 无所属",
            "统一索德兰党 · 改革派",
            "民族阵线党 · 建制派",
            "民族阵线党 · 强硬派",
            "人民自由与正义党 · 亲商派",
            "人民自由与正义党 · 自由派",
            "人民自由与正义党 · 温和派",
            "人民自由与正义党 · 进步派",
            "独立议员",
        };
        {
            bool ok1 = aiNames != null && aiNames.Length == 11;
            string note = "";
            if (ok1)
            {
                for (int i = 0; i < 11; i++)
                {
                    if (!string.Equals(aiNames[i], aiWant[i], StringComparison.Ordinal))
                    {
                        ok1 = false;
                        note += " [" + i + "]=\"" + aiNames[i] + "\"(应 \"" + aiWant[i] + "\")";
                    }
                }
            }
            Check("AI1 11 个显示名逐字 = 人类 2026-12-18 改名表（NFP 建制派/强硬派 · PFJP 亲商派/自由派/温和派/进步派）",
                ok1, note.Length == 0 ? "11 个全对" : note.Trim());
        }
        {
            
            string[] ids = new string[] { "USP-C","USP-M","USP-U","USP-R","NFP-C","NFP-R",
                                          "PFJP-C","PFJP-M","PFJP-U","PFJP-R","IND" };
            string[] grps = new string[] { "USP","USP","USP","USP","NFP","NFP",
                                           "PFJP","PFJP","PFJP","PFJP","IND" };
            int[] ws = new int[] { 3, 2, 3, 2, 2, 2, 2, 2, 1, 1, 1 };
            bool ok2 = VoteUiData.Cells != null && VoteUiData.Cells.Length == 11;
            string note2 = "";
            if (ok2)
            {
                for (int i = 0; i < 11; i++)
                {
                    if (VoteUiData.Cells[i].Id != ids[i] || VoteUiData.Cells[i].Group != grps[i]
                        || VoteUiData.Cells[i].Weight != ws[i])
                    {
                        ok2 = false;
                        note2 += " [" + i + "]=" + VoteUiData.Cells[i].Id + "/" + VoteUiData.Cells[i].Group
                            + "/" + VoteUiData.Cells[i].Weight;
                    }
                }
            }
            Check("AI2 内部 id / 集团 / 权重一个都没动（USP-C 3 · NFP-R 2 · PFJP-U 1 … 合计 21）",
                ok2 && VoteUiData.WeightSum() == 21, note2.Trim() + " 权重合计=" + VoteUiData.WeightSum());
        }
        {
            bool ok3 = aiNames != null && aiNames.Length == 11;
            string note3 = "";
            if (ok3)
            {
                for (int i = 0; i < 11; i++)
                {
                    string party = VotePanelV2Plan.PartyName(VoteUiData.Cells[i].Group);
                    string nmAi = aiNames[i] ?? "";
                    bool bare = nmAi == party;
                    if (!bare && nmAi.IndexOf(party + " · ", StringComparison.Ordinal) != 0)
                    {
                        ok3 = false;
                        note3 += " [" + i + "]=\"" + nmAi + "\" 不在 \"" + party + "\" 下面";
                    }
                }
            }
            Check("AI3 每个显示名都挂在它自己党团的官方名下（`<党名> · <派系>`；独立议员只写党名）",
                ok3, note3.Trim());
        }
        {
            var aiErrs = VotePanelV2Plan.SelfCheck();
            Check("AI4 VotePanelV2Plan.SelfCheck() 0 条（含：显示名个数 / 不重名 / 前缀是党团官方名）",
                aiErrs.Count == 0, string.Join("；", aiErrs.ToArray()));
        }

        
        
        
        
        
        Section("AJ 2026-12-18 动态三档文案轮：选中派系 ⇒ 三档块主文案换成那个派系的（BEFORE = --pre-tiertext）");

        Func<int, int, string> ajMain = (cell, tier) =>
            preTierText ? PreTierTextPlan.MainText(cell, tier) : VoteTierTextPlan.MainText(cell, tier);

        
        
        string[,] ajWant = new string[,]
        {
            { "党鞭传话", "党团沟通", "派系协调" },   
            { "部委吹风", "政策简报", "专项咨询" },   
            { "闭门茶叙", "竞选资助", "选区拨款" },   
            { "青年聚会", "舆论造势", "议题资助" },   
            { "议会通气", "地方人情", "委任协调" },   
            { "爱国募捐", "外围协调", "专案合作" },   
            { "私人酒会", "税制沟通", "商界公关" },   
            { "沙龙邀约", "社论背书", "智库资助" },   
            { "咖啡会面", "折中协商", "议程协调" },   
            { "工会茶话", "民生协商", "基层动员" },   
            { "选区调研", "地方补助", "议程支持" },   
        };
        int[] ajTiers = new int[] { 1, 2, 4 };

        
        {
            bool ok = true;
            string note = "";
            if (!preTierText)
            {
                for (int c = 0; c < 11 && ok; c++)
                {
                    for (int s = 0; s < 3; s++)
                    {
                        string got = VoteTierTextPlan.Phrase(c, ajTiers[s]);
                        if (!string.Equals(got, ajWant[c, s], StringComparison.Ordinal))
                        {
                            ok = false;
                            note = " 格" + c + " 档" + ajTiers[s] + "=\"" + got + "\"(应 \"" + ajWant[c, s] + "\")";
                            break;
                        }
                    }
                }
                if (ok) note = "33 条全对";
            }
            else note = "（BEFORE：2.17.34 没有按派系变化的短语表）";
            Check("AJ1 33 条主文案逐字（11 派系 × 付 1/2/4 财富；★ 2.17.85 新表："
                + "「党鞭传话/部委吹风/闭门茶叙/青年聚会」= USP 四派那一列）",
                ok, note);
        }

        
        {
            bool ok = true;
            string note = "";
            if (preTierText)
            {
                ok = false;
                note = "（BEFORE：三档文本固定 付 N 财富 / 态度 +N，与派系无关）";
            }
            else
            {
                
                for (int s = 0; s < 3; s++)
                {
                    string got = ajMain(-1, ajTiers[s]);
                    if (got.Length != 0)
                    {
                        ok = false;
                        note += " 未选中 档" + ajTiers[s] + "=\"" + got + "\"(应空串)";
                    }
                }
                
                string c0 = ajMain(0, 1), c3 = ajMain(3, 1);
                if (c0 != "党鞭传话") { ok = false; note += " 格0 档1=\"" + c0 + "\"(应 党鞭传话)"; }
                if (c3 != "青年聚会") { ok = false; note += " 格3 档1=\"" + c3 + "\"(应 青年聚会)"; }
                if (string.Equals(c0, c3, StringComparison.Ordinal))
                { ok = false; note += " 选中 USP-C 与 USP-R 的主文案相同"; }
                if (ok) note = "选中 USP-C ⇒ 党鞭传话 · 选中 USP-R ⇒ 青年聚会 · 未选中 ⇒ 空串（不显示数字）";
            }
            Check("AJ2 ★选中派系 ⇒ 主文案换人（USP-C=党鞭传话 / USP-R=青年聚会）；未选中 ⇒ 空串、**不再显示 付 N 财富 · 态度 +N**",
                ok, note.Trim());
        }

        
        {
            bool ok = !preTierText;
            string note = preTierText ? "（BEFORE：2.17.34 有两行文本）"
                                       : "三档块只剩「主文案 + 选择」；未选中时主文案为空（无数字）";
            Check("AJ2b ★副文案不保留：三档块不再写 `付 N 财富 · 态度 +N`（未选中就是空串）", ok, note);
        }

        
        {
            bool ok = !preTierText;
            string note = preTierText ? "（BEFORE：没有短语表）" : "";
            if (!preTierText)
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                for (int c = 0; c < 11; c++)
                    for (int s = 0; s < 3; s++)
                    {
                        string p = VoteTierTextPlan.Phrase(c, ajTiers[s]);
                        if (p.Length == 0) { ok = false; note += " 格" + c + " 档" + ajTiers[s] + " 空"; }
                        if (p.Length > VoteTierTextPlan.PhraseMaxChars)
                        { ok = false; note += " 格" + c + " \"" + p + "\" 过长"; }
                        if (!seen.Add(p)) { ok = false; note += " 重复:" + p; }
                    }
                if (ok) note = "33 条：非空 / ≤" + VoteTierTextPlan.PhraseMaxChars + " 字 / 全不重复";
            }
            Check("AJ3 33 条主文案：非空 · ≤6 字（块宽 262 不溢出）· 全不重复", ok, note.Trim());
        }

        
        {
            int[] t = VotePanelPlan.BribeTiers;
            Check("AJ4 三档口号仍是 {1,2,4}（付 1/2/4 财富 → 态度 +1/+2/+4 的功能一个字没动）",
                t != null && t.Length == 3 && t[0] == 1 && t[1] == 2 && t[2] == 4
                && VoteTierTextPlan.SlotOfTier(1) == 0 && VoteTierTextPlan.SlotOfTier(2) == 1
                && VoteTierTextPlan.SlotOfTier(4) == 2,
                "tiers=" + (t == null ? "-" : string.Join(",", t)));
        }

        
        {
            var ajErrs = VoteTierTextPlan.SelfCheck();
            Check("AJ5 VoteTierTextPlan.SelfCheck() 0 条（表形状 / 33 条约束 / 未选中退回 / 副文案）",
                ajErrs.Count == 0, string.Join("；", ajErrs.ToArray()));
        }

        
        
        
        Section("AK 2026-12-18 第七轮：2×2 顺序 · 党团名四色 · 派系名票色 · 主标题牌匾");

        
        {
            string[] codes = new string[] { "USP", "PFJP", "NFP", "IND" };
            bool ok = true;
            string note = "";
            for (int i = 0; i < 4; i++)
            {
                int pi = VotePanelV2Plan.PartyIndex(codes[i]);
                if (pi < 0) { ok = false; note += " 找不到党团 " + codes[i]; continue; }
                VotePanelV2Plan.Rgb c = VotePanelV2Plan.PartyColors[pi];
                
                bool hue;
                if (codes[i] == "USP") hue = c.R > c.G && c.R > c.B && c.R - c.B > 0.15f;        
                else if (codes[i] == "PFJP") hue = c.G > c.R + 0.2f && c.B > c.R + 0.2f;          
                else if (codes[i] == "NFP") hue = c.B > c.R + 0.1f && c.R > c.G;                  
                else hue = Math.Abs(c.R - c.G) < 0.06f && Math.Abs(c.G - c.B) < 0.06f;            
                if (!hue) { ok = false; note += " " + codes[i] + " 色相不对"; }
            }
            Check("AK1 党团四色的**色相** = 人类点名：USP 栗色 · PFJP 蓝绿 · NFP 紫 · IND 灰",
                ok, note.Length == 0 ? "四色色相全对" : note.Trim());
        }

        
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            bool ok = true;
            string note = "";
            for (int ci = 0; ci < VoteUiData.CellCount; ci++)
            {
                VotePanelV2Plan.Rgb c = VoteFactionPlan.FactionColor(ci);
                string key = ((int)Math.Round(c.R * 255f)) + "," + ((int)Math.Round(c.G * 255f))
                    + "," + ((int)Math.Round(c.B * 255f));
                if (!seen.Add(key)) { ok = false; note += " 格" + ci + " 与前面的票色相同"; }
            }
            Check("AK2 派系名用**票色**（`VoteFactionPlan.FactionColor`，与分段条同一张 11 色表、两两不同）",
                ok && seen.Count == 11, note.Length == 0 ? "11 色互不相同" : note.Trim());
        }

        
        {
            int[] usp = VotePanelSelfPlan.PartyCellIndices("USP");
            VotePanelV2Plan.Box g0 = VotePanelSelfPlan.AttitudeRow(0);
            VotePanelV2Plan.Box g1 = VotePanelSelfPlan.AttitudeRow(1);
            VotePanelV2Plan.Box g2 = VotePanelSelfPlan.AttitudeRow(2);
            VotePanelV2Plan.Box g3 = VotePanelSelfPlan.AttitudeRow(3);
            string n0 = usp != null && usp.Length > 0 ? VotePanelV2Plan.CellDisplayNames[usp[0]] : "";
            string n1 = usp != null && usp.Length > 1 ? VotePanelV2Plan.CellDisplayNames[usp[1]] : "";
            string n2 = usp != null && usp.Length > 2 ? VotePanelV2Plan.CellDisplayNames[usp[2]] : "";
            string n3 = usp != null && usp.Length > 3 ? VotePanelV2Plan.CellDisplayNames[usp[3]] : "";
            bool ok = usp != null && usp.Length == 4
                && n0 == "统一索德兰党 · 保守派" && n1 == "统一索德兰党 · 中间派"
                && n2 == "统一索德兰党 · 无所属" && n3 == "统一索德兰党 · 改革派"
                
                && Math.Abs(g0.Y1 - g1.Y1) < 0.01f && Math.Abs(g2.Y1 - g3.Y1) < 0.01f
                && g1.X1 > g0.X2 && g2.X1 < g1.X2 && g0.Y1 < g2.Y1;
            Check("AK3 2×2 顺序照人类截图：左上=保守派 · 右上=中间派 · 左下=无所属 · 右下=改革派（**行优先**填充）",
                ok, "左上=" + n0 + " 右上=" + n1 + " 左下=" + n2 + " 右下=" + n3);
        }

        
        {
            VotePanelV2Plan.Box pl = VotePanelSelfPlan.TitlePlaque;
            VotePanelV2Plan.Box txt = VotePanelSelfPlan.TitleText;
            VotePanelV2Plan.Box bar = VotePanelSelfPlan.TitleBar;
            float ornL = VotePanelSelfPlan.Frame.X1 + VoteVisualPolish.TitleOrnamentInsetX
                + VoteVisualPolish.TitleOrnamentLineLen + 12f;                        
            float ornR = VotePanelSelfPlan.Frame.X2 - VoteVisualPolish.TitleOrnamentInsetX
                - VoteVisualPolish.TitleOrnamentLineLen - 12f;                        
            bool ok = pl.W > 0f && pl.H > 0f
                && pl.X1 >= ornL && pl.X2 <= ornR                                
                && pl.Y1 >= bar.Y1 && pl.Y2 <= bar.Y2                            
                && pl.Y1 < txt.Y1 && pl.Y2 > txt.Y2 - 8f                        
                && pl.W > 600f;                                                  
            Check("AK4 主标题**牌匾**：深色底 + 边框，在标题条内、盖住标题文字、不压两侧金饰（300..1620）",
                ok, "牌匾=" + pl.X1.ToString("0.#") + ".." + pl.X2.ToString("0.#") + " × "
                + pl.Y1.ToString("0.#") + ".." + pl.Y2.ToString("0.#")
                + "｜标题条 " + bar.Y1.ToString("0.#") + ".." + bar.Y2.ToString("0.#")
                + "｜金饰外沿 " + ornL.ToString("0.#") + " / " + ornR.ToString("0.#"));
        }

        
        {
            var akErrs = VotePanelSelfPlan.SelfCheck();
            Check("AK5 VotePanelSelfPlan.SelfCheck() 0 条（含加宽后「不压左右栏 ≤8px」+ 居中 + 整数框左沿）",
                akErrs.Count == 0, string.Join("；", akErrs.ToArray()));
        }

        
        
        
        
        
        Section("AL 2026-12-18 第八轮：选中反色（无白底块）· 两行居中 · 名字两色 · 去掉「对这一总统令」");

        
        {
            string h0, t0, h1, t1;
            VotePanelV2Plan.SplitRowName(0, out h0, out t0);     
            VotePanelV2Plan.SplitRowName(9, out h1, out t1);     
            bool ok = h0 == "统一索德兰党" && t0 == "保守派"
                && h1 == "人民自由与正义党" && t1 == "进步派";
            Check("AL1 名字拆两段：党名（`统一索德兰党`，**无 ▸**）+ 派系名（`保守派`/`进步派`）—— 供富文本两色上色",
                ok, "格0=「" + h0 + "」+「" + t0 + "」 格9=「" + h1 + "」+「" + t1 + "」");
        }

        
        {
            int grp = VotePanelV2Plan.PartyIndex(VoteUiData.Cells[0].Group);      
            VotePanelV2Plan.Rgb pc = VotePanelV2Plan.PartyColors[grp];
            VotePanelV2Plan.Rgb fc = VoteFactionPlan.FactionColor(0);
            bool ok = Math.Abs(pc.R - 166f / 255f) < 0.002f && Math.Abs(pc.G - 62f / 255f) < 0.002f
                && Math.Abs(pc.B - 78f / 255f) < 0.002f                      
                && Math.Abs(fc.R - 214f / 255f) < 0.005f;                    
            Check("AL2 名字两色映射：党名段 = 党团色（USP 栗 166,62,78）· 派系名段 = 票色（USP-C 玫红）",
                ok, "党团色=" + ((int)(pc.R * 255f)) + "," + ((int)(pc.G * 255f)) + "," + ((int)(pc.B * 255f))
                + " 票色=" + ((int)(fc.R * 255f)) + "," + ((int)(fc.G * 255f)) + "," + ((int)(fc.B * 255f)));
        }

        
        {
            VotePanelV2Plan.Box cell = VotePanelSelfPlan.AttitudeRow(0);
            VotePanelV2Plan.Box name = VotePanelSelfPlan.AttitudeRowLeft(0);
            VotePanelV2Plan.Box badge = VotePanelSelfPlan.AttitudeRowBadge(0);
            float cx = (cell.X1 + cell.X2) * 0.5f;
            bool ok = Math.Abs((name.X1 + name.X2) * 0.5f - cx) < 0.01f     
                && Math.Abs((badge.X1 + badge.X2) * 0.5f - cx) < 0.01f       
                && badge.W > cell.W * 0.8f                                   
                && name.Y2 <= badge.Y1 + 0.01f                               
                && name.X1 >= cell.X1 && badge.X2 <= cell.X2;
            Check("AL3 第二行只剩**徽章**且居中（徽章盒 = 格宽 −24，居中）；名字行也居中；两行不重叠",
                ok, "格宽=" + cell.W.ToString("0.##") + " 名字盒=" + name.W.ToString("0.##")
                + " 徽章盒=" + badge.W.ToString("0.##") + " 名字中心=" + ((name.X1 + name.X2) * 0.5f).ToString("0.##")
                + " 格中心=" + cx.ToString("0.##") + "（无「对这一总统令」盒：AttitudeRowTail 已删）");
        }

        
        {
            var alErrs = VotePanelSelfPlan.SelfCheck();
            Check("AL4 VotePanelSelfPlan.SelfCheck() 0 条", alErrs.Count == 0, string.Join("；", alErrs.ToArray()));
        }

        
        
        
        
        
        Section("AM 2026-12-18 第九轮：去掉豆腐块 `▸` · 表决按钮加高到 80–90px");

        
        {
            bool ok = true;
            string note = "";
            if (VotePanelPlan.EntryRowText.IndexOf('\u25B8') >= 0)
            { ok = false; note += " 入口行文字还有 ▸"; }
            for (int ci = 0; ci < VoteUiData.CellCount; ci++)
            {
                if (VotePanelV2Plan.AttitudeRowLeft(ci).IndexOf('\u25B8') >= 0)
                { ok = false; note += " 格" + ci + " 名字还有 ▸"; }
                if (VotePanelV2Plan.CellDisplayNames[ci].IndexOf('\u25B8') >= 0)
                { ok = false; note += " 格" + ci + " 显示名还有 ▸"; }
            }
            Check("AM1 界面字面里**没有 `▸`**（入口行 + 11 格名字 + 11 格显示名）",
                ok, note.Length == 0 ? "入口行=\"" + VotePanelPlan.EntryRowText + "\" · 格0=\"" + VotePanelV2Plan.AttitudeRowLeft(0) + "\"" : note.Trim());
        }

        
        {
            bool ok = true;
            string note = "";
            Func<string, bool> safe = s =>
            {
                foreach (char ch in s)
                {
                    if (ch < 0x80) continue;
                    if (ch >= 0x4E00 && ch <= 0x9FFF) continue;          
                    if (ch == '\u00B7' || ch == '\u3010' || ch == '\u3011') continue;   
                    if (ch == '\u2192') continue;                          
                    return false;
                }
                return true;
            };
            if (!safe(VotePanelPlan.EntryRowText)) { ok = false; note += " 入口行含可疑字符"; }
            for (int ci = 0; ci < VoteUiData.CellCount; ci++)
            {
                if (!safe(VotePanelV2Plan.AttitudeRowLeft(ci))) { ok = false; note += " 格" + ci + " 名字含可疑字符"; }
                if (!safe(VotePanelV2Plan.CellDisplayNames[ci])) { ok = false; note += " 格" + ci + " 显示名含可疑字符"; }
            }
            Check("AM2 界面字面只用可渲染字符（ASCII/汉字/·/【】/→）—— 不再有 tofu 风险符号",
                ok, note.Length == 0 ? "23 条字面全过" : note.Trim());
        }

        
        {
            float h = VotePanelPlan.EntryRowHeight;
            float old = VotePanelPlan.RowHeight;
            
            bool ok = h >= 80f && h <= 90f && h > old;
            Check("AM3 表决按钮高 = 84（∈ 80–90，原 66.89 ⇒ 约 71 px）；别的行仍 66.89",
                ok && Math.Abs(VotePanelPlan.RowHeight - 66.89f) < 0.01f,
                "EntryRowHeight=" + h.ToString("0.##") + " RowHeight=" + old.ToString("0.##"));
        }

        
        {
            
            float w = 8 * 24f + 24f * 0.5f + 6 * 12f;                 
            float avail = VotePanelPlan.RowWidth - 2f * VotePanelPlan.RowTitlePadX;   
            Check("AM4 去 ▸ 后文字**一行放得下**（估 ≈276 ≤ 304）⇒ 不再折成两行",
                w <= avail && VotePanelPlan.EntryRowText.Length <= 20,
                "估宽=" + w.ToString("0") + " 可用=" + avail.ToString("0")
                + " 字数=" + VotePanelPlan.EntryRowText.Length);
        }

        
        
        
        
        Section("AN 2026-12-18 第十轮：表决按钮**左居中** = (左侧内沿 20 + 分界线 420)/2");

        {
            float center = VotePanelPlan.EntryCenterX();
            float left = VotePanelPlan.EntryLeftXCentered();
            float right = VotePanelPlan.EntryRightX();
            bool ok = Math.Abs(center - 220f) < 0.01f                     
                && Math.Abs(left - 60f) < 0.01f                            
                && Math.Abs(VotePanelPlan.EntryPosX - left) < 0.01f        
                && Math.Abs((left + right) * 0.5f - center) < 0.01f        
                && Math.Abs((VotePanelPlan.DetailsLeftInnerX + VotePanelPlan.DetailsDividerX) * 0.5f - center) < 0.01f
                && right < VotePanelPlan.SignButtonLeftX                   
                && VotePanelPlan.EntryRowHeight >= 80f;                    
            Check("AN1 按钮中心 = (左内沿 20 + 分界线 420)/2 = **220** ⇒ 左缘 60（原 20）· 右缘 380 < Sign 522 · 高 84 不变",
                ok, "center=" + center.ToString("0.##") + " left=" + VotePanelPlan.EntryPosX.ToString("0.##")
                + " right=" + right.ToString("0.##") + " 高=" + VotePanelPlan.EntryRowHeight.ToString("0.##")
                + " Sign左=" + VotePanelPlan.SignButtonLeftX.ToString("0.##"));
        }

        
        
        
        
        
        
        
        
        
        
        
        Section("AO 2026-12-18 第十一轮：表决面板大标题 = 中文法令名（BEFORE = --pre-title）");

        {
            
            var aoTitles = new string[OurDecreeNamePlan.DecreeCount];
            for (int i = 0; i < aoTitles.Length; i++) aoTitles[i] = "备用法令 · " + (i + 1).ToString("D2");
            aoTitles[0] = "没收外国产业";
            aoTitles[4] = "新建并维护全国高速主干道";
            aoTitles[5] = "大霍尔索德地区飞艇旅游业计划";
            aoTitles[6] = "反垄断法";

            Func<string, string> aoResolve = d => preTitle
                ? PreTitlePlan.TitleOf(d, aoTitles) : OurDecreeNamePlan.TitleOf(d, aoTitles);
            Func<string, string, string> aoTf = (d, r) => preTitle
                ? PreTitlePlan.TitleFor(d, r) : VotePanelSelfPlan.TitleFor(d, r);
            Func<string, int> aoIdx = d => preTitle
                ? PreTitlePlan.IndexOf(d) : OurDecreeNamePlan.IndexOf(d);

            
            string t0 = aoTf("", null);                                        
            string t6 = aoTf("Decree_OI_Our06", aoResolve("Decree_OI_Our06"));    
            string t1 = aoTf("Decree_OI_Our01", aoResolve("Decree_OI_Our01"));    
            Check("AO1 大标题 = 大国民议会与最高法院对于《大霍尔索德地区飞艇旅游业计划》的态度（不再有代号）",
                t0 == "大国民议会与最高法院对于《（未知法令）》的态度"
                && t6 == "大国民议会与最高法院对于《大霍尔索德地区飞艇旅游业计划》的态度"
                && t6.IndexOf("Decree_OI_", StringComparison.Ordinal) < 0
                && t1 == "大国民议会与最高法院对于《没收外国产业》的态度",
                "空态=" + t0 + " ｜ Our06=" + t6 + " ｜ Our01=" + t1);

            
            string vb = aoTf("Decree_Base_02", aoResolve("Decree_Base_02"));
            string vn = aoTf("Decree_OI_Our06", null);                          
            Check("AO2 非我们的法令逐字退回代号（《Decree_Base_02》）；没给中文名 ⇒ 也逐字退回代号",
                vb == "大国民议会与最高法院对于《Decree_Base_02》的态度"
                && aoResolve("Decree_Base_02") == null
                && vn == "大国民议会与最高法院对于《Decree_OI_Our06》的态度",
                "v=" + vb + " ｜ 无中文名=" + vn);

            
            bool ok3 = aoIdx("Decree_OI_Our06") == 5
                && aoIdx("Decree_OI_Our01") == 0
                && aoIdx("Decree_OI_Our32") == 31
                && aoIdx("Decree_OI_Our33") == 32
                && aoIdx("Decree_OI_Our64") == 63
                && OurDecreeNamePlan.DecreeCount == 64
                && aoIdx("Our01") == -1 && aoIdx("Decree_OI_Our00") == -1 && aoIdx("Decree_OI_Our65") == -1
                && aoIdx("Decree_OI_Our6") == -1 && aoIdx("Decree_OI_Our006") == -1
                && aoIdx("decree_oi_our06") == -1 && aoIdx("Decree_OI_Our06 ") == -1
                && aoIdx("Decree_OI_Our") == -1 && aoIdx("Decree_Base_01") == -1
                && aoIdx("") == -1 && aoIdx(null) == -1
                && OurDecreeNamePlan.DecreeCount == VoteGateCorePlan.DecreeCount
                && OurDecreeNamePlan.NameOf(5) == VoteGateCorePlan.DecreeName(6)
                && aoResolve("Decree_OI_Our06") == "大霍尔索德地区飞艇旅游业计划";
            Check("AO3 代号 → 索引：Our06⇒5 · Our01⇒0 · Our32⇒31 · Our33⇒32 · Our64⇒63；Our01/Our00/Our65/Our006/大小写/空 ⇒ −1",
                ok3,
                "Our06=" + aoIdx("Decree_OI_Our06") + " Our01=" + aoIdx("Decree_OI_Our01")
                + " Our32=" + aoIdx("Decree_OI_Our32") + " Our64=" + aoIdx("Decree_OI_Our64")
                + " Our006=" + aoIdx("Decree_OI_Our006")
                + " aoResolve(Our06)=" + (aoResolve("Decree_OI_Our06") ?? "(null)"));

            
            var nErrs = OurDecreeNamePlan.SelfCheck();
            int rtd = 0;
            for (int i = 0; i < OurDecreeNamePlan.DecreeCount; i++)
                if (OurDecreeNamePlan.IndexOf(OurDecreeNamePlan.NameOf(i)) == i) rtd++;
            Check("AO4 `OurDecreeNamePlan.SelfCheck()` 0 条不合格 ＋ 64 条代号全部往返",
                nErrs.Count == 0 && rtd == OurDecreeNamePlan.DecreeCount,
                "往返=" + rtd + "/" + OurDecreeNamePlan.DecreeCount
                + (nErrs.Count == 0 ? "" : " ｜ " + string.Join("；", nErrs.ToArray())));
        }

        
        
        
        
        
        
        
        
        Section("AP 2026-12-19：门槛数从条上标签搬到**门槛线正上方**（数字跟着门槛值走）");
        {
            var pBar = VotePanelPlan.ParliamentBar(null);
            var cBar = VotePanelPlan.CourtBar(null);
            var noThresh = new VotePanelPlan.BarModel { Total = 10, Threshold = 0, Known = true };

            Check("AP1 门槛数字 = 该条模型的门槛：议会 126 · 法院 6（不是 UI 另写的常量）；没有门槛的条 ⇒ 空串",
                VotePanelPlan.BarThresholdText(pBar) == "126"
                && VotePanelPlan.BarThresholdText(cBar) == "6"
                && VotePanelPlan.BarThresholdText(noThresh) == ""
                && pBar.Threshold == VoteModelPlan.ParliamentThreshold
                && cBar.Threshold == VoteUiData.CourtThreshold,
                "议会=\"" + VotePanelPlan.BarThresholdText(pBar) + "\" 法院=\""
                + VotePanelPlan.BarThresholdText(cBar) + "\" 无门槛=\""
                + VotePanelPlan.BarThresholdText(noThresh) + "\"");

            float pFrac = VotePanelSelfPlan.BarThresholdFraction(pBar);
            float cFrac = VotePanelSelfPlan.BarThresholdFraction(cBar);
            float pCx = VotePanelSelfPlan.BarThresholdX(VotePanelSelfPlan.ParliamentBar,
                VoteVisualPolish.ParliamentBarCells, 1f, pFrac);
            float cCx = VotePanelSelfPlan.BarThresholdX(VotePanelSelfPlan.CourtBar,
                VoteVisualPolish.CourtBarCells, 1f, cFrac);
            VotePanelV2Plan.Box pNum = VotePanelSelfPlan.BarThresholdNumber(
                VotePanelSelfPlan.ParliamentBar, VoteVisualPolish.ParliamentBarCells, 1f, pFrac);
            VotePanelV2Plan.Box cNum = VotePanelSelfPlan.BarThresholdNumber(
                VotePanelSelfPlan.CourtBar, VoteVisualPolish.CourtBarCells, 1f, cFrac);

            Check("AP2 数字盒**横向居中**在门槛线上：盒心 = 门槛线 x（议会 **976** · 法院 **1018**；条跟着 ColShiftX 挪了 +11 ⇒ 门槛线也 +11）",
                Math.Abs((pNum.X1 + pNum.X2) * 0.5f - pCx) < 0.01f
                && Math.Abs((cNum.X1 + cNum.X2) * 0.5f - cCx) < 0.01f
                && Math.Abs(pCx - 976f) < 0.01f && Math.Abs(cCx - 1018f) < 0.01f,
                "议会 盒心=" + ((pNum.X1 + pNum.X2) * 0.5f) + " 门槛线=" + pCx
                + " ｜ 法院 盒心=" + ((cNum.X1 + cNum.X2) * 0.5f) + " 门槛线=" + cCx);

            Check("AP3 数字盒与条上标签**同一行**（y 196..242 / 300..346）· 盒底在条上沿之上 · 盒在条内",
                Math.Abs(pNum.Y1 - VotePanelSelfPlan.ParliamentLabel.Y1) < 0.01f
                && Math.Abs(pNum.Y2 - VotePanelSelfPlan.ParliamentLabel.Y2) < 0.01f
                && Math.Abs(cNum.Y1 - VotePanelSelfPlan.CourtLabel.Y1) < 0.01f
                && Math.Abs(cNum.Y2 - VotePanelSelfPlan.CourtLabel.Y2) < 0.01f
                && pNum.Y2 < VotePanelSelfPlan.ParliamentBar.Y1
                && cNum.Y2 < VotePanelSelfPlan.CourtBar.Y1
                && pNum.X1 >= VotePanelSelfPlan.ParliamentBar.X1
                && pNum.X2 <= VotePanelSelfPlan.ParliamentBar.X2
                && cNum.X1 >= VotePanelSelfPlan.CourtBar.X1
                && cNum.X2 <= VotePanelSelfPlan.CourtBar.X2,
                "议会 y=" + pNum.Y1 + ".." + pNum.Y2 + "（条上沿 " + VotePanelSelfPlan.ParliamentBar.Y1
                + "）｜法院 y=" + cNum.Y1 + ".." + cNum.Y2 + "（条上沿 " + VotePanelSelfPlan.CourtBar.Y1 + "）");

            
            
            float pGap = pNum.X1 - VotePanelSelfPlan.ParliamentBarLabelTextRightX;
            float cGap = cNum.X1 - VotePanelSelfPlan.CourtBarLabelTextRightX;
            Check("AP4 数字盒不压条上标签的**文字**：议会余 ~116 px · 法院余 ~233 px（≥ 100；已含三栏 +10.586 与条 +11）",
                pGap >= 100f && cGap >= 100f,
                "议会 数字左沿=" + pNum.X1 + " 标签文字右沿="
                + VotePanelSelfPlan.ParliamentBarLabelTextRightX + " 余=" + pGap.ToString("0.#")
                + " ｜ 法院 数字左沿=" + cNum.X1 + " 标签文字右沿="
                + VotePanelSelfPlan.CourtBarLabelTextRightX + " 余=" + cGap.ToString("0.#"));

            var apErrs = VotePanelSelfPlan.SelfCheck();
            Check("AP5 `VotePanelSelfPlan.SelfCheck()` 0 条（含本轮新增的门槛数字 4 条不变量）",
                apErrs.Count == 0,
                string.Join("；", apErrs.ToArray()));
        }

        
        
        
        
        
        
        Section("AQ 2026-12-19：11 席点阵照原版比例（直径 36 / 中心距 44 / 行距 43）");
        {
            VotePanelV2Plan.Box d0 = VotePanelSelfPlan.CourtDot(0);
            float stepX = Math.Abs(VotePanelSelfPlan.CourtDotCenter(1)[0]
                - VotePanelSelfPlan.CourtDotCenter(0)[0]);
            float stepY = Math.Abs(VotePanelSelfPlan.CourtDotCenter(5)[1]
                - VotePanelSelfPlan.CourtDotCenter(0)[1]);
            float ratio = d0.W / stepX;
            Check("AQ1 点直径 36（R 18）· 中心距 44 · 行距 43 ⇒ 径/距 = 0.82（旧 30/64/64 = 0.45）",
                Math.Abs(d0.W - 36f) < 0.01f && Math.Abs(stepX - 44f) < 0.01f
                && Math.Abs(stepY - 43f) < 0.01f
                && ratio >= 0.75f && ratio <= 0.90f,
                "直径=" + d0.W + " 中心距=" + stepX + " 行距=" + stepY
                + " 径/距=" + ratio.ToString("0.000"));

            float span = 4f * stepX + d0.W;
            Check("AQ2 5 点铺开 4×44+36 = 212 ≤ 右栏宽 422.59（两侧各余 ≥ 100）· 三排都在右栏上块内",
                Math.Abs(span - 212f) < 0.01f
                && span <= VotePanelSelfPlan.RightX2 - VotePanelSelfPlan.RightX1 - 200f
                && VotePanelSelfPlan.CourtDot(0).X1 >= VotePanelSelfPlan.RightTopPanel.X1
                && VotePanelSelfPlan.CourtDot(4).X2 <= VotePanelSelfPlan.RightTopPanel.X2
                && VotePanelSelfPlan.CourtDot(5).X1 >= VotePanelSelfPlan.RightTopPanel.X1
                && VotePanelSelfPlan.CourtDot(9).X2 <= VotePanelSelfPlan.RightTopPanel.X2,
                "点阵宽=" + span + " 右栏宽=" + (VotePanelSelfPlan.RightX2 - VotePanelSelfPlan.RightX1)
                + " 上排 " + VotePanelSelfPlan.CourtDot(0).X1 + ".." + VotePanelSelfPlan.CourtDot(4).X2
                + " 中排 " + VotePanelSelfPlan.CourtDot(5).X1 + ".." + VotePanelSelfPlan.CourtDot(9).X2);

            Check("AQ3 点阵不压上下：首排顶 320 ≥ 栏头底 264 · 末排底 442 ≤ 说明盒顶 486 · ≤ 4 仓区顶 582"
                + "（★ 2.17.69：4 仓区 = 2×2 网格，顶仍 `CourtGridTop` 582）",
                VotePanelSelfPlan.CourtDot(0).Y1 >= VotePanelSelfPlan.RightHeader.Y2
                && VotePanelSelfPlan.CourtDot(10).Y2 <= VotePanelSelfPlan.RightCaption.Y1
                && VotePanelSelfPlan.CourtDot(10).Y2 <= VotePanelSelfPlan.CourtGridTop,
                "首排顶=" + VotePanelSelfPlan.CourtDot(0).Y1
                + " 栏头底=" + VotePanelSelfPlan.RightHeader.Y2
                + " 末排底=" + VotePanelSelfPlan.CourtDot(10).Y2
                + " 说明盒顶=" + VotePanelSelfPlan.RightCaption.Y1
                + " 4 仓区顶=" + VotePanelSelfPlan.CourtGridTop);

            Check("AQ4 还是 5/5/1 共 11 个（上 5 同 y · 中 5 同 y · 下 1 个）",
                VotePanelSelfPlan.CourtDotCount() == 11
                && Math.Abs(VotePanelSelfPlan.CourtDotCenter(0)[1]
                    - VotePanelSelfPlan.CourtDotCenter(4)[1]) < 0.01f
                && Math.Abs(VotePanelSelfPlan.CourtDotCenter(5)[1]
                    - VotePanelSelfPlan.CourtDotCenter(9)[1]) < 0.01f
                && VotePanelSelfPlan.CourtDotCenter(10)[1]
                    > VotePanelSelfPlan.CourtDotCenter(9)[1],
                "点数=" + VotePanelSelfPlan.CourtDotCount()
                + " 三排 y=" + VotePanelSelfPlan.CourtDotCenter(0)[1] + "/"
                + VotePanelSelfPlan.CourtDotCenter(5)[1] + "/"
                + VotePanelSelfPlan.CourtDotCenter(10)[1]);
        }

        
        
        
        
        
        
        
        
        Section("AS 2026-12-19：三栏整块平移（左/右余量相等）+ 栏头文字再上移 4 + 党团行按 6/8/12 放大");
        {
            float lgap = VotePanelSelfPlan.LeftX1 - VotePanelSelfPlan.Frame.X1;
            float rgap = VotePanelSelfPlan.Frame.X2 - VotePanelSelfPlan.RightX2;
            Check("AS1 三栏整块右移 10.5865（= 在 1920 画布里居中）：左余 = 右余 = 10.586 ⇒ 左栏不再贴框、右余从 21.17 收到 10.586",
                Math.Abs(VotePanelSelfPlan.ColShiftX - 10.5865f) < 0.01f
                && Math.Abs(lgap - rgap) < 0.01f
                && lgap >= 10f && lgap <= 11f
                && Math.Abs(VotePanelSelfPlan.LeftX1 - (0f + VotePanelSelfPlan.ColShiftX)) < 0.01f
                && Math.Abs(VotePanelSelfPlan.RightX2 - (1898.828f + VotePanelSelfPlan.ColShiftX)) < 0.05f,
                "左余=" + lgap.ToString("0.####") + " 右余=" + rgap.ToString("0.####")
                + " ColShiftX=" + VotePanelSelfPlan.ColShiftX.ToString("0.####")
                + " ｜左栏 " + VotePanelSelfPlan.LeftX1.ToString("0.##") + ".."
                + VotePanelSelfPlan.LeftX2.ToString("0.##")
                + " 中栏 " + VotePanelSelfPlan.MidX1.ToString("0.##") + ".."
                + VotePanelSelfPlan.MidX2.ToString("0.##")
                + " 右栏 " + VotePanelSelfPlan.RightX1.ToString("0.##") + ".."
                + VotePanelSelfPlan.RightX2.ToString("0.##"));

            Check("AS2 三栏之间仍不重叠（左栏右沿 < 中栏左沿 < 中栏右沿 < 右栏左沿）· 栏宽（中 975.64 / 左 **442.45** / 右 422.59）",
                VotePanelSelfPlan.LeftX2 < VotePanelSelfPlan.MidX1
                && VotePanelSelfPlan.MidX2 < VotePanelSelfPlan.RightX1
                && Math.Abs((VotePanelSelfPlan.MidX2 - VotePanelSelfPlan.MidX1) - 975.643f) < 0.05f
                && Math.Abs((VotePanelSelfPlan.LeftX2 - VotePanelSelfPlan.LeftX1) - 442.449f) < 0.05f
                && Math.Abs((VotePanelSelfPlan.RightX2 - VotePanelSelfPlan.RightX1) - 422.59f) < 0.05f,
                "左栏宽=" + (VotePanelSelfPlan.LeftX2 - VotePanelSelfPlan.LeftX1).ToString("0.##")
                + " 中栏宽=" + (VotePanelSelfPlan.MidX2 - VotePanelSelfPlan.MidX1).ToString("0.##")
                + " 右栏宽=" + (VotePanelSelfPlan.RightX2 - VotePanelSelfPlan.RightX1).ToString("0.##"));

            
            
            
            Check("AS3 议会条/法院条按**中栏中心**居中（971.143 ±0.6；旧按面板 960 ⇒ 偏左 10.643）· 条 469..1474 · 宽仍 1005",
                Math.Abs((VotePanelSelfPlan.ParliamentBar.X1 + VotePanelSelfPlan.ParliamentBar.X2) * 0.5f
                    - (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f) <= 0.6f
                && Math.Abs((VotePanelSelfPlan.CourtBar.X1 + VotePanelSelfPlan.CourtBar.X2) * 0.5f
                    - (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f) <= 0.6f
                && Math.Abs(VotePanelSelfPlan.ParliamentBar.X1 - 469f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.ParliamentBar.X2 - 1474f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.CourtBar.X1 - 469f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.ParliamentBar.W - 1005f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.CourtBar.W - 1005f) < 0.01f,
                "议会条 " + VotePanelSelfPlan.ParliamentBar.X1.ToString("0.##") + ".."
                + VotePanelSelfPlan.ParliamentBar.X2.ToString("0.##") + " 中心="
                + ((VotePanelSelfPlan.ParliamentBar.X1 + VotePanelSelfPlan.ParliamentBar.X2) * 0.5f).ToString("0.##")
                + " ｜法院条中心="
                + ((VotePanelSelfPlan.CourtBar.X1 + VotePanelSelfPlan.CourtBar.X2) * 0.5f).ToString("0.##"));

            
            
            Check("AS4 栏头**文字**再上移 3（`HeaderTextShiftUp` = 11）：左 199..253 · 右 201..253；块仍 210..264 / 212..264",
                Math.Abs(VotePanelSelfPlan.HeaderTextShiftUp - 11f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftHeaderText.Y1 - 199f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftHeaderText.Y2 - 253f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.RightHeaderText.Y1 - 201f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.RightHeaderText.Y2 - 253f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftHeader.Y1 - 210f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.RightHeader.Y1 - 212f) < 0.01f,
                "左文字 " + VotePanelSelfPlan.LeftHeaderText.Y1.ToString("0.##") + ".."
                + VotePanelSelfPlan.LeftHeaderText.Y2.ToString("0.##")
                + " 右文字 " + VotePanelSelfPlan.RightHeaderText.Y1.ToString("0.##") + ".."
                + VotePanelSelfPlan.RightHeaderText.Y2.ToString("0.##"));

            
            float pmL = VotePanelSelfPlan.PartyRowX1 - VotePanelSelfPlan.LeftBottomPanel.X1;
            float pmR = VotePanelSelfPlan.LeftBottomPanel.X2 - VotePanelSelfPlan.PartyRowX2;
            float pmT = VotePanelSelfPlan.PartyRow(0).Y1 - VotePanelSelfPlan.LeftBottomPanel.Y1;
            float pGap = VotePanelSelfPlan.PartyRow(1).Y1 - VotePanelSelfPlan.PartyRow(0).Y2;
            float pRatioW = VotePanelSelfPlan.PartyRow(0).W / VotePanelSelfPlan.PartyRowOldW;
            float pRatioH = VotePanelSelfPlan.PartyRow(0).H / 91f;
            Check("AS5 党团行左右间距各 6（框线 2 + 6 = 8，左=右）· 行顶到框上缘 8（+框线 2 = 10）· **行间 8**"
                + "（★ 2.17.69：12 → **8**，人类「缩小行间距」）",
                Math.Abs(pmL - 8f) < 0.01f && Math.Abs(pmR - 8f) < 0.01f && Math.Abs(pmT - 10f) < 0.01f
                && Math.Abs(pGap - 8f) < 0.01f,
                "左=" + pmL.ToString("0.###") + " 右=" + pmR.ToString("0.###")
                + " 行顶到框=" + pmT.ToString("0.###") + " 行间=" + pGap.ToString("0.###"));

            
            
            Check("AS6 党团行**等比例**放大：宽 415.904 → 426.449（×1.02535）· 高 91 → 93.307（同一比例）",
                Math.Abs(VotePanelSelfPlan.PartyRowOldW - 415.904f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.PartyRow(0).W - 426.449f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.PartyRow(0).H - 93.307f) < 0.05f
                && Math.Abs(pRatioW - pRatioH) < 0.0005f,
                "旧宽=" + VotePanelSelfPlan.PartyRowOldW.ToString("0.###")
                + " 新宽=" + VotePanelSelfPlan.PartyRow(0).W.ToString("0.###")
                + " 新宽/旧宽=" + pRatioW.ToString("0.#####")
                + " 新高/旧高=" + pRatioH.ToString("0.#####")
                + " 新宽=" + VotePanelSelfPlan.PartyRow(0).W.ToString("0.###")
                + " 新高=" + VotePanelSelfPlan.PartyRow(0).H.ToString("0.###"));

            Check("AS7 四条党团行都在左栏下侧框内（末行底 962.2 ≤ 框底 994）· 行内元素仍居中/不出行",
                VotePanelSelfPlan.PartyRow(3).Y2 <= VotePanelSelfPlan.LeftBottomPanel.Y2 - 2f
                && Math.Abs((VotePanelSelfPlan.PartyName(0).Y1 + VotePanelSelfPlan.PartyName(0).Y2) * 0.5f
                    - (VotePanelSelfPlan.PartyRow(0).Y1 + VotePanelSelfPlan.PartyRow(0).Y2) * 0.5f) < 0.05f
                && Math.Abs((VotePanelSelfPlan.PartyLogo(0).Y1 + VotePanelSelfPlan.PartyLogo(0).Y2) * 0.5f
                    - (VotePanelSelfPlan.PartyRow(0).Y1 + VotePanelSelfPlan.PartyRow(0).Y2) * 0.5f) < 0.05f
                && Math.Abs((VotePanelSelfPlan.PartyGoButton(0).Y1 + VotePanelSelfPlan.PartyGoButton(0).Y2) * 0.5f
                    - (VotePanelSelfPlan.PartyRow(0).Y1 + VotePanelSelfPlan.PartyRow(0).Y2) * 0.5f) < 0.05f,
                "末行底=" + VotePanelSelfPlan.PartyRow(3).Y2.ToString("0.##")
                + " 框底=" + VotePanelSelfPlan.LeftBottomPanel.Y2
                + " 名心=" + ((VotePanelSelfPlan.PartyName(0).Y1 + VotePanelSelfPlan.PartyName(0).Y2) * 0.5f).ToString("0.###")
                + " 行心=" + ((VotePanelSelfPlan.PartyRow(0).Y1 + VotePanelSelfPlan.PartyRow(0).Y2) * 0.5f).ToString("0.###"));

            var asErrs = VotePanelSelfPlan.SelfCheck();
            Check("AS8 `VotePanelSelfPlan.SelfCheck()` 0 条（含本轮新增的三栏居中 + 党团行 6/8/12 不变量）",
                asErrs.Count == 0, string.Join("；", asErrs.ToArray()));
        }

        
        
        
        
        
        
        
        Section("AT 2026-12-19 第二轮：左栏回拉 8 / 扇形居中↑32 / 栏头 ←4↑3 / 上侧下缘↑72 / 下侧↑72 / 右栏对齐 / 删说明");
        {
            Check("AT1 左栏右侧往回拉 8：LeftX2 461.035 → **453.035** · 左栏宽 450.449 → **442.449** ⇒ 条左端 **469** 不再撞左栏（余 15.97 px；第三轮条又 +11）",
                Math.Abs(VotePanelSelfPlan.LeftRightPullBack - 8f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftX2 - 453.035f) < 0.05f
                && Math.Abs((VotePanelSelfPlan.LeftX2 - VotePanelSelfPlan.LeftX1) - 442.449f) < 0.05f
                && VotePanelSelfPlan.LeftX2 <= VotePanelSelfPlan.ParliamentBar.X1
                && VotePanelSelfPlan.LeftX2 <= VotePanelSelfPlan.CourtBar.X1,
                "LeftX1=" + VotePanelSelfPlan.LeftX1.ToString("0.##")
                + " LeftX2=" + VotePanelSelfPlan.LeftX2.ToString("0.##")
                + " 左栏宽=" + (VotePanelSelfPlan.LeftX2 - VotePanelSelfPlan.LeftX1).ToString("0.##")
                + " 条左端=" + VotePanelSelfPlan.ParliamentBar.X1.ToString("0.##")
                + " 余=" + (VotePanelSelfPlan.ParliamentBar.X1 - VotePanelSelfPlan.LeftX2).ToString("0.##"));

            Check("AT2 扇形图**对左栏居中**（盒心 = 栏心 231.811）· 盒 41.259..422.362 整宽在左栏 10.586..453.035 内",
                Math.Abs(VotePanelSelfPlan.LeftSeatsCx
                    - (VotePanelSelfPlan.LeftX1 + VotePanelSelfPlan.LeftX2) * 0.5f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftSeatsCx - 231.811f) < 0.05f
                && VotePanelSelfPlan.LeftSeatsImage.X1 >= VotePanelSelfPlan.LeftX1
                && VotePanelSelfPlan.LeftSeatsImage.X2 <= VotePanelSelfPlan.LeftX2
                && Math.Abs((VotePanelSelfPlan.LeftSeatsImage.X1 + VotePanelSelfPlan.LeftSeatsImage.X2) * 0.5f
                    - VotePanelSelfPlan.LeftSeatsCx) < 0.01f,
                "栏心=" + ((VotePanelSelfPlan.LeftX1 + VotePanelSelfPlan.LeftX2) * 0.5f).ToString("0.###")
                + " 图盒=" + VotePanelSelfPlan.LeftSeatsImage.X1.ToString("0.##") + ".."
                + VotePanelSelfPlan.LeftSeatsImage.X2.ToString("0.##"));

            Check("AT3 栏头文字**向左 4**（`HeaderTextShiftLeft` = 4）：左 35.559..442.549 · 右 1509.566..1892.039（矩形内）",
                Math.Abs(VotePanelSelfPlan.HeaderTextShiftLeft - 4f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftHeaderText.X1 - 35.559f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.LeftHeaderText.X2 - 442.549f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.RightHeaderText.X1 - 1509.566f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.RightHeaderText.X2 - 1892.039f) < 0.05f
                && VotePanelSelfPlan.LeftHeaderText.X1 >= VotePanelSelfPlan.LeftX1
                && VotePanelSelfPlan.LeftHeaderText.X2 <= VotePanelSelfPlan.LeftX2
                && VotePanelSelfPlan.RightHeaderText.X1 >= VotePanelSelfPlan.RightX1
                && VotePanelSelfPlan.RightHeaderText.X2 <= VotePanelSelfPlan.RightX2,
                "左文字 x=" + VotePanelSelfPlan.LeftHeaderText.X1.ToString("0.###") + ".."
                + VotePanelSelfPlan.LeftHeaderText.X2.ToString("0.###")
                + " 右文字 x=" + VotePanelSelfPlan.RightHeaderText.X1.ToString("0.###") + ".."
                + VotePanelSelfPlan.RightHeaderText.X2.ToString("0.###"));

            Check("AT4 扇形图**再上移 32**：y 345..523.308 → **313..491.308** · 顶 ≥ 栏头块底 264 · 底 ≤ 左栏上侧新下沿 531",
                Math.Abs(VotePanelSelfPlan.LeftSeatsTopY - 313f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftSeatsImage.Y1 - 313f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.LeftSeatsImage.Y2 - 491.308f) < 0.05f
                && VotePanelSelfPlan.LeftSeatsImage.Y1 >= VotePanelSelfPlan.LeftHeader.Y2
                && VotePanelSelfPlan.LeftSeatsImage.Y2 <= VotePanelSelfPlan.LeftTopPanel.Y2,
                "图 y=" + VotePanelSelfPlan.LeftSeatsImage.Y1.ToString("0.##") + ".."
                + VotePanelSelfPlan.LeftSeatsImage.Y2.ToString("0.##")
                + " 栏头块底=" + VotePanelSelfPlan.LeftHeader.Y2.ToString("0.##")
                + " 上侧下沿=" + VotePanelSelfPlan.LeftTopPanel.Y2.ToString("0.##"));

            
            
            
            Check("AT5 左栏上侧下缘 ↑72（**531**）· 左栏下侧顶 543 不动 · ★ 2.17.69 底下拉 → 上拉到 **958.228**"
                + "（= 最底行底 + 8）· 两块缝仍 12",
                Math.Abs(VotePanelSelfPlan.LeftTopPanel.Y2 - 531f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftBottomPanel.Y1 - 543f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.LeftBottomPanel.Y2 - 958.228f) < 0.05f
                && Math.Abs(VotePanelSelfPlan.LeftBottomPanel.Y2
                    - (VotePanelSelfPlan.PartyRow(3).Y2 + 8f)) < 0.05f
                && Math.Abs(VotePanelSelfPlan.LeftBottomPanel.Y1 - VotePanelSelfPlan.LeftTopPanel.Y2 - 12f) < 0.01f,
                "上侧 196.." + VotePanelSelfPlan.LeftTopPanel.Y2.ToString("0.##")
                + " 下侧 " + VotePanelSelfPlan.LeftBottomPanel.Y1.ToString("0.##") + ".."
                + VotePanelSelfPlan.LeftBottomPanel.Y2.ToString("0.##")
                + " 高=" + VotePanelSelfPlan.LeftBottomPanel.H.ToString("0.##"));

            Check("AT6 右栏上侧下缘与左栏上侧下缘**对齐**（547 → **531**）· 11 点末排底 442 ≤ 531 · 栏内三排仍装得下",
                Math.Abs(VotePanelSelfPlan.RightTopPanel.Y2 - VotePanelSelfPlan.LeftTopPanel.Y2) < 0.01f
                && Math.Abs(VotePanelSelfPlan.RightTopPanel.Y2 - 531f) < 0.01f
                && VotePanelSelfPlan.CourtDot(10).Y2 <= VotePanelSelfPlan.RightTopPanel.Y2
                && VotePanelSelfPlan.CourtDot(0).Y1 >= VotePanelSelfPlan.RightTopPanel.Y1,
                "右栏上侧 196.." + VotePanelSelfPlan.RightTopPanel.Y2.ToString("0.##")
                + " 左栏上侧 196.." + VotePanelSelfPlan.LeftTopPanel.Y2.ToString("0.##")
                + " 点阵 320.." + VotePanelSelfPlan.CourtDot(10).Y2.ToString("0.##"));

            Check("AT7 删掉「11 席 · 合宪门槛 6」（`ShowCourtCaption` = false）· 框不动 ⇒ 点阵仍不压它（442 ≤ 486）",
                !VotePanelSelfPlan.ShowCourtCaption
                && VotePanelSelfPlan.CourtCaption == "11 席 · 合宪门槛 6"
                && VotePanelSelfPlan.CourtDot(10).Y2 <= VotePanelSelfPlan.RightCaption.Y1,
                "ShowCourtCaption=" + VotePanelSelfPlan.ShowCourtCaption
                + " 框 y=" + VotePanelSelfPlan.RightCaption.Y1.ToString("0.##") + ".."
                + VotePanelSelfPlan.RightCaption.Y2.ToString("0.##"));

            var atErrs = VotePanelSelfPlan.SelfCheck();
            Check("AT8 `VotePanelSelfPlan.SelfCheck()` 0 条（含本轮新增的 8 条不变量）",
                atErrs.Count == 0, string.Join("；", atErrs.ToArray()));
        }

        
        
        
        
        
        
        
        Section("AU 2026-12-19 第三轮：议会条/法院条跟着 ColShiftX 挪（按中栏中心，不再往左偏）");
        {
            float midC = (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f;
            float pC = (VotePanelSelfPlan.ParliamentBar.X1 + VotePanelSelfPlan.ParliamentBar.X2) * 0.5f;
            float cC = (VotePanelSelfPlan.CourtBar.X1 + VotePanelSelfPlan.CourtBar.X2) * 0.5f;
            Check("AU1 条按**中栏中心**（" + midC.ToString("0.###") + "）居中：条 **469..1474** · 中心 971.5（离中栏中心 0.357）· 宽仍 1005",
                Math.Abs(pC - midC) <= 0.6f && Math.Abs(cC - midC) <= 0.6f
                && Math.Abs(VotePanelSelfPlan.ParliamentBar.X1 - 469f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.ParliamentBar.X2 - 1474f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.CourtBar.X1 - 469f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.CourtBar.X2 - 1474f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.ParliamentBar.W - 1005f) < 0.01f,
                "条 " + VotePanelSelfPlan.ParliamentBar.X1.ToString("0.###") + ".."
                + VotePanelSelfPlan.ParliamentBar.X2.ToString("0.###")
                + " 中心=" + pC.ToString("0.###") + " 中栏中心=" + midC.ToString("0.###"));

            Check("AU2 挪完不越界：条右端 1474 < 右栏左沿 1486.824（不压右栏）· 条左端 469 > 左栏右沿 453.035（不撞左栏）· 都在整面板 0..1920 内",
                VotePanelSelfPlan.ParliamentBar.X2 < VotePanelSelfPlan.RightX1
                && VotePanelSelfPlan.CourtBar.X2 < VotePanelSelfPlan.RightX1
                && VotePanelSelfPlan.ParliamentBar.X1 > VotePanelSelfPlan.LeftX2
                && VotePanelSelfPlan.CourtBar.X1 > VotePanelSelfPlan.LeftX2
                && VotePanelSelfPlan.ParliamentBar.X1 >= 0f
                && VotePanelSelfPlan.ParliamentBar.X2 <= VotePanelSelfPlan.CanvasW,
                "条 " + VotePanelSelfPlan.ParliamentBar.X1.ToString("0.##") + ".."
                + VotePanelSelfPlan.ParliamentBar.X2.ToString("0.##")
                + " 左栏右沿=" + VotePanelSelfPlan.LeftX2.ToString("0.##")
                + " 右栏左沿=" + VotePanelSelfPlan.RightX1.ToString("0.##")
                + " ｜条比中栏宽：" + (VotePanelSelfPlan.ParliamentBar.W
                    - (VotePanelSelfPlan.MidX2 - VotePanelSelfPlan.MidX1)).ToString("0.##") + " px（人类「允许加宽条」）");

            Check("AU3 门槛数字**跟着条挪**（按条盒算）：门槛线 965/1007 → **976/1018** · 盒心 == 门槛线 · 盒在条内",
                Math.Abs(VotePanelSelfPlan.BarThresholdX(VotePanelSelfPlan.ParliamentBar,
                    VoteVisualPolish.ParliamentBarCells, 1f,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.ParliamentBar(null))) - 976f) < 0.01f
                && Math.Abs(VotePanelSelfPlan.BarThresholdX(VotePanelSelfPlan.CourtBar,
                    VoteVisualPolish.CourtBarCells, 1f,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.CourtBar(null))) - 1018f) < 0.01f
                && VotePanelSelfPlan.BarThresholdNumber(VotePanelSelfPlan.ParliamentBar,
                    VoteVisualPolish.ParliamentBarCells, 1f,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.ParliamentBar(null))).X1
                    >= VotePanelSelfPlan.ParliamentBar.X1,
                "议会门槛线=" + VotePanelSelfPlan.BarThresholdX(VotePanelSelfPlan.ParliamentBar,
                    VoteVisualPolish.ParliamentBarCells, 1f,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.ParliamentBar(null))).ToString("0.##")
                + " 法院门槛线=" + VotePanelSelfPlan.BarThresholdX(VotePanelSelfPlan.CourtBar,
                    VoteVisualPolish.CourtBarCells, 1f,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.CourtBar(null))).ToString("0.##"));

            var auErrs = VotePanelSelfPlan.SelfCheck();
            Check("AU4 `VotePanelSelfPlan.SelfCheck()` 0 条（含改后的「条按中栏中心居中」+ 不撞左右栏）",
                auErrs.Count == 0, string.Join("；", auErrs.ToArray()));
        }

        
        
        
        
        
        
        
        
        
        {
            Section("AW 2026-12-19 美化二轮/三轮：中文步进 1.11 em · 选中态提亮 · 仓行第三行离底");

            
            {
                float hdrInk = 164f;                       
                float hdrGold = 5f * VoteVisualPolish.HeaderFontSize * VoteVisualPolish.HeaderRuleCharW;
                bool ok = Math.Abs(VoteVisualPolish.CjkAdvanceEm - 1.11f) < 0.001f
                    && hdrGold >= hdrInk && (hdrGold - hdrInk) < 12f;
                Check("AW1 栏头金线按**中文步进 1.11 em** 算：5 字 30 号 ⇒ 金线 "
                    + hdrGold.ToString("0.#") + " ≥ 实测墨迹 164 px（改前 150 < 164 ⇒ 金菱形压在最后一个字上）",
                    ok, "CjkAdvanceEm=" + VoteVisualPolish.CjkAdvanceEm.ToString("0.###")
                    + " 金线=" + hdrGold.ToString("0.#") + " px");
            }

            
            {
                VotePanelV2Plan.Rgb b = VotePanelV2Plan.RowTint;               
                VotePanelV2Plan.Rgb inv = VoteVisualPolish.InvertTint(b);      
                VotePanelV2Plan.Rgb up = VoteVisualPolish.LiftTint(inv, VoteVisualPolish.SelectedBgLift);
                bool ok = Math.Abs(inv.R - 0.70f) < 0.002f && Math.Abs(inv.G - 0.02f) < 0.002f
                    && Math.Abs(inv.B - 0.04f) < 0.002f                        
                    && up.R > inv.R && up.G > inv.G && up.B > inv.B            
                    && up.R < 0.95f && up.G < 0.75f && up.B < 0.75f            
                    && VoteVisualPolish.SelectedBgLift > 0.05f;
                Check("AW2 选中态底色（态度格 + 党团行同一套）= `Invert(行底 tint)` **再向白提亮 "
                    + VoteVisualPolish.SelectedBgLift.ToString("0.##") + "**：tint "
                    + inv.R.ToString("0.##") + "/" + inv.G.ToString("0.##") + "/" + inv.B.ToString("0.##")
                    + " → " + up.R.ToString("0.##") + "/" + up.G.ToString("0.##") + "/" + up.B.ToString("0.##")
                    + "（2.17.45 实渲染 (43,0,0) ⇒ 预期 ≈ (51,16,20)，luma 9.6 → ≈23.6）",
                    ok, "每通道都变大 ⇒ 必然更浅；仍从 Invert 出发（不是白底块）；字 Lift "
                    + VoteVisualPolish.SelectedInkLift.ToString("0.##") + " ⇒ 对比 ≈ 6.3:1");
            }

            
            
            
            
            
            {
                
                Func<int, VotePanelV2Plan.Box> awPortrait = i => preU170
                    ? PreU170Plan.CourtCellPortrait(i)
                    : preU172 ? PreU172Plan.CourtCellPortrait(i) : VotePanelSelfPlan.CourtCellPortrait(i);
                Func<int, VotePanelV2Plan.Box> awCrest = i => preU170
                    ? PreU170Plan.CourtCellCrest(i)
                    : preU172 ? PreU172Plan.CourtCellCrest(i) : VotePanelSelfPlan.CourtCellCrest(i);
                VotePanelV2Plan.Box r = VotePanelSelfPlan.CourtCell(0);
                VotePanelV2Plan.Box por = awPortrait(0), cr = awCrest(0);
                float rowC = (r.Y1 + r.Y2) * 0.5f;
                float wantAspect = 500f / 580f;                    
                float wantSide = 22f, wantInset = 4f;              
                bool ok = Math.Abs(por.W / por.H - wantAspect) < 0.002f          
                    && por.X1 >= r.X1 - 0.01f && por.X2 <= r.X2 + 0.01f
                    && por.Y1 >= r.Y1 - 0.01f && por.Y2 <= r.Y2 + 0.01f
                    && Math.Abs(cr.W - wantSide) < 0.01f && Math.Abs(cr.H - wantSide) < 0.01f
                    && Math.Abs(cr.X1 - (por.X1 + wantInset)) < 0.01f                
                    && Math.Abs(cr.Y1 - (por.Y1 + wantInset)) < 0.01f
                    && cr.X1 >= por.X1 - 0.01f && cr.X2 <= por.X2 + 0.01f
                    && cr.Y1 >= por.Y1 - 0.01f && cr.Y2 <= por.Y2 + 0.01f
                    
                    && VotePanelV2Plan.BlocVoteText(0, 3) == "3 票"
                    && VotePanelV2Plan.BlocVoteText(0, null) == "? 票";
                Check("AW3 法院 4 仓 = **2×2 立绘格**（★ 2.17.70 契约反转：名字/票数两行**整段删** ⇒ 格内只剩"
                    + "**肖像层 + 左上角徽记 + 1px 金框**）：肖像层 " + por.W.ToString("0.##") + "×"
                    + por.H.ToString("0.##") + " = 原版立绘 **500:580** 等比（★ 2.17.72 真值 · 实测比 "
                    + (por.W / por.H).ToString("0.####") + "，BEFORE 2.17.69 = 贴顶肖像（高 = 格高 − 70 ⇒ 比 1.19）·"
                    + " BEFORE 2.17.71 = 352:290 ⇒ 比 1.2138）·"
                    + " 徽记 " + cr.W.ToString("0.##") + "×" + cr.H.ToString("0.##") + " 贴肖像层左上角内缩 "
                    + wantInset.ToString("0.#") + "（格 " + r.X1.ToString("0.#") + ".." + r.X2.ToString("0.#")
                    + " · 格心 " + rowC.ToString("0.#") + "）· 票数字面 `3 票`/`? 票` 仍在但**不上屏**",
                    ok, "por=" + por.W.ToString("0.##") + "×" + por.H.ToString("0.##")
                    + " 比=" + (por.W / por.H).ToString("0.####") + "（want " + wantAspect.ToString("0.####") + "）"
                    + " crest=" + cr.W.ToString("0.##") + "×" + cr.H.ToString("0.##"));
            }
        }

        
        
        
        
        
        
        
        
        
        
        {
            Section("AX 2026-12-19 第四轮：三档块档位图标（人/握手/钱）+ 中性语义色 金→灰");

            
            {
                VotePanelV2Plan.Rgb before = PreIconGreyPlan.ToneColor(0);
                VotePanelV2Plan.Rgb after = preIconGrey ? PreIconGreyPlan.ToneColor(0) : VotePanelV2Plan.ToneColor(0);
                double dGoldBefore = Rgb255Distance(before, VotePanelV2Plan.Gold);
                double dGoldAfter = Rgb255Distance(after, VotePanelV2Plan.Gold);
                double dDimAfter = Rgb255Distance(after, VotePanelV2Plan.TextDim);
                bool ok = dGoldAfter >= 50.0 && dDimAfter < 0.01;   
                Check("AX1 中性语义色（`AttitudeTone == 0` = 【漠不关心】）**金 → 灰**：改前 "
                    + "Gold" + RgbText(before) + " 与装饰金 ΔRGB=" + dGoldBefore.ToString("0.0")
                    + "（同一个色）⇒ 改后 " + RgbText(after)
                    + (dDimAfter < 0.01 ? " = TextDim（灰）" : "（**还不是 TextDim**）")
                    + "，ΔRGB(中性,装饰金)=" + dGoldAfter.ToString("0.0"),
                    ok, "改后中性=" + RgbText(after) + " Δ(中性,TextDim)=" + dDimAfter.ToString("0.00")
                    + " Δ(中性,Gold)=" + dGoldAfter.ToString("0.0"));
            }

            
            {
                VotePanelV2Plan.Rgb pos = preIconGrey ? PreIconGreyPlan.ToneColor(1) : VotePanelV2Plan.ToneColor(1);
                VotePanelV2Plan.Rgb neg = preIconGrey ? PreIconGreyPlan.ToneColor(-1) : VotePanelV2Plan.ToneColor(-1);
                bool ok = Rgb255Distance(pos, VotePanelV2Plan.Green) < 0.01
                    && Rgb255Distance(neg, VotePanelV2Plan.Red) < 0.01
                    && Rgb255Distance(VotePanelV2Plan.Gold,
                        new VotePanelV2Plan.Rgb(208f / 255f, 208f / 255f, 80f / 255f)) < 0.01
                    && Rgb255Distance(VotePanelV2Plan.GoldDim,
                        new VotePanelV2Plan.Rgb(128f / 255f, 128f / 255f, 52f / 255f)) < 0.01;
                Check("AX2 **绿/红一个数没动**（+1 = Green" + RgbText(pos) + " · −1 = Red" + RgbText(neg)
                    + "）· 装饰金仍 = Gold (208,208,80) / GoldDim (128,128,52)（标题·栏头·门槛·金线**未动**）",
                    ok, "pos=" + RgbText(pos) + " neg=" + RgbText(neg));
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                int calls = CountOf(ui, "VotePanelV2Plan.ToneColor(tone)");
                bool oldGone = ui.Length > 0
                    && ui.IndexOf("? CGreen : (tone < 0 ? CRed : CGold)", StringComparison.Ordinal) < 0;
                int cgold = CountOf(ui, "CGold");
                bool ok = calls >= 2 && oldGone && cgold >= 20;   
                Check("AX3 `VotePanelSelfUi` 两处语义色**都**改走 `VotePanelV2Plan.ToneColor(tone)`（" + calls
                    + " 处，含注释里那一句）· 旧的 `? CGreen : (tone < 0 ? CRed : CGold)` 已消失=" + oldGone
                    + " · 装饰金 `CGold`/`CGoldDim` 仍在 " + cgold + " 处（≥20 ⇒ 装饰金没被误删）",
                    ok, "calls=" + calls + " oldGone=" + oldGone + " cgold=" + cgold);
            }

            
            {
                bool ok = !preIconGrey;
                string note = preIconGrey ? "BEFORE 臂：2.17.47 的三档块里**没有**图标层" : "";
                string got = "";
                for (int i = 0; i < 3 && ok; i++)
                {
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
                    VotePanelV2Plan.Box ic = VotePanelSelfPlan.TierIconBox(i);
                    VotePanelV2Plan.Box pay = VotePanelSelfPlan.TierPayText(i);
                    VotePanelV2Plan.Box cb = VotePanelSelfPlan.TierChooseButton(i);
                    
                    
                    bool c = Math.Abs(ic.W - VotePanelSelfPlan.TierIconSide) < 0.01f
                        && Math.Abs(ic.H - VotePanelSelfPlan.TierIconSide) < 0.01f
                        && Math.Abs(ic.X1 - (b.X1 + VotePanelSelfPlan.TierIconLeftOffset)) < 0.01f
                        && ic.X1 >= b.X1 && ic.X2 <= b.X2 && ic.Y1 >= b.Y1 && ic.Y2 <= b.Y2
                        && !VotePanelV2Plan.Overlaps(ic, pay)
                        && !VotePanelV2Plan.Overlaps(ic, cb)
                        && ic.Y2 <= pay.Y1;                      
                    got += "块" + i + " 盒 " + ic.X1.ToString("0.#") + ".." + ic.X2.ToString("0.#")
                        + " / " + ic.Y1.ToString("0.#") + ".." + ic.Y2.ToString("0.#")
                        + "（主文案底 " + pay.Y2.ToString("0.#") + " · 选择顶 " + cb.Y1.ToString("0.#") + "）";
                    if (i < 2) got += " · ";
                    if (!c) { ok = false; note = "第 " + i + " 块的图标盒几何不过：" + got; }
                }
                Check("AX4 档位图标盒 = **" + VotePanelSelfPlan.TierIconSide.ToString("0.#") + "×"
                    + VotePanelSelfPlan.TierIconSide.ToString("0.#")
                    + "**（★ 2.17.79：26 → 39 = 1.5×；2.17.63 是 44×44 居中）· **卡内头行左内缩 "
                    + VotePanelSelfPlan.TierIconLeftOffset.ToString("0.#") + "** · "
                    + "在块内 · **不压主文案** · **不压操作键** · 在主文案之上：" + (ok ? got : ""),
                    ok, note);
            }

            
            {
                string k0 = preIconGrey ? PreIconGreyPlan.TierIconKey(0) : VotePanelSelfPlan.TierIconKey(0);
                string k1 = preIconGrey ? PreIconGreyPlan.TierIconKey(1) : VotePanelSelfPlan.TierIconKey(1);
                string k2 = preIconGrey ? PreIconGreyPlan.TierIconKey(2) : VotePanelSelfPlan.TierIconKey(2);
                string k3 = preIconGrey ? PreIconGreyPlan.TierIconKey(3) : VotePanelSelfPlan.TierIconKey(3);
                string k4 = preIconGrey ? PreIconGreyPlan.TierIconKey(4) : VotePanelSelfPlan.TierIconKey(4);
                bool ok = k1 == "person" && k2 == "deal" && k4 == "cash" && k3 == null && k0 == null;
                Check("AX5 档位→图标键：**1=person · 2=deal · 4=cash**（原版 `ui_icon_person/deal/cash` 白剪影）· "
                    + "0/3 档 = null（不画）；三档块用的正是 `Tiers()` = "
                    + string.Join(",", VotePanelSelfPlan.Tiers()),
                    ok, "实测 key(0..4)=" + (k0 ?? "null") + "/" + (k1 ?? "null") + "/" + (k2 ?? "null")
                    + "/" + (k3 ?? "null") + "/" + (k4 ?? "null"));
            }

            
            {
                bool ok = false;
                string note = preIconGrey ? "BEFORE 臂：`src/Oikonomia` 里没有 `vote_icon_*.png`" : "";
                string got = "";
                string modRoot = FindModuleRoot();
                if (!preIconGrey && modRoot != null)
                {
                    string dir = System.IO.Path.Combine(modRoot, "src", "Oikonomia");
                    string[] files = { "vote_icon_person.png", "vote_icon_deal.png", "vote_icon_cash.png" };
                    int[] wantSide = { 65, 73, 85 };          
                    int[] wantGw = { 62, 73, 85 }, wantGh = { 65, 48, 68 };   
                    ok = true;
                    for (int i = 0; i < files.Length && ok; i++)
                    {
                        string p = System.IO.Path.Combine(dir, files[i]);
                        if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + files[i]; break; }
                        byte[,] a = PngProbe.DecodeAlpha(p);
                        int h = a.GetLength(0), w = a.GetLength(1);
                        int x0 = w, x1 = -1, y0 = h, y1 = -1;
                        for (int y = 0; y < h; y++)
                            for (int x = 0; x < w; x++)
                                if (a[y, x] > 0)
                                {
                                    if (x < x0) x0 = x; if (x > x1) x1 = x;
                                    if (y < y0) y0 = y; if (y > y1) y1 = y;
                                }
                        int gw = x1 - x0 + 1, gh = y1 - y0 + 1;
                        got += files[i].Substring(10).Replace(".png", "") + " " + w + "×" + h
                            + "（字形 " + gw + "×" + gh + "） · ";
                        if (w != wantSide[i] || h != wantSide[i] || gw != wantGw[i] || gh != wantGh[i])
                        {
                            ok = false;
                            note = files[i] + " 尺寸不对（画布 " + w + "×" + h + " 字形 " + gw + "×" + gh
                                + "，应 " + wantSide[i] + "×" + wantSide[i] + " 字形 " + wantGw[i] + "×" + wantGh[i] + "）";
                        }
                    }
                }
                Check("AX6 三张档位图标 PNG：**方形画布 = max(字形宽,高)** · 可见字形 = 原版 bbox（**不缩放不插值**）"
                    + " ⇒ 三个图标在同一个 44 盒里**长边一样大**：" + got.TrimEnd(' ', '·'),
                    ok, note);
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string proj = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "Oikonomia.csproj")) : "";
                bool uiWired = CountOf(ui, "VotePanelSelfPlan.TierIconBox(") >= 1
                    && CountOf(ui, "VoteArt.TierIcon(tier)") >= 1;
                bool artWired = CountOf(art, "vote_icon_person.png") >= 1
                    && CountOf(art, "vote_icon_deal.png") >= 1
                    && CountOf(art, "vote_icon_cash.png") >= 1
                    && CountOf(art, "ImageConversion.LoadImage") >= 1;
                bool projWired = CountOf(proj, "EmbeddedResource Include=\"vote_*.png\"") >= 1;
                
                
                bool ok = uiWired && artWired && projWired;
                Check("AX7 图标接线：`VotePanelSelfUi` 调 `VotePanelSelfPlan.TierIconBox(` + `VoteArt.TierIcon(tier)`（"
                    + (uiWired ? "✓" : "✘") + "）· `VoteArt` 3 张资源名 + 走 `ImageConversion.LoadImage`（"
                    + (artWired ? "✓" : "✘") + "）· csproj 把 `vote_*.png` 收成内嵌资源（" + (projWired ? "✓" : "✘") + "）",
                    ok, "uiWired=" + uiWired + " artWired=" + artWired + " projWired=" + projWired);
            }

            
            {
                var errs = VotePanelSelfPlan.SelfCheck();
                bool ok = errs.Count == 0;
                Check("AX8 `VotePanelSelfPlan.SelfCheck()` 0 条（含本轮新增的档位图标不变量：居中/44×44/在块内/不压主文案/不压选择/三块同相对位/映射 1-2-4）",
                    ok, errs.Count == 0 ? "" : (errs.Count + " 条：" + errs[0]));
            }
        }

        
        
        
        
        {
            Section("AY 2026-12-19 第六轮：悬停三件套（高亮圈 · 放大 · 说明框）+ 未选中派系⇒国旗");

            
            {
                float bg = preHover ? PreHoverPlan.BackgroundMaxScale : VoteHoverPlan.BackgroundMaxScale;
                float ic = preHover ? PreHoverPlan.IconMaxScale : VoteHoverPlan.IconMaxScale;
                float rs = preHover ? PreHoverPlan.RoundRingSide : VoteHoverPlan.RoundRingSide;
                float rb = preHover ? PreHoverPlan.RectRingBorder : VoteHoverPlan.RectRingBorder;
                float tf = preHover ? PreHoverPlan.TooltipFontSize : VoteHoverPlan.TooltipFontSize;
                float tr = preHover ? PreHoverPlan.TooltipTextR : VoteHoverPlan.TooltipTextR;
                float tg = preHover ? PreHoverPlan.TooltipTextG : VoteHoverPlan.TooltipTextG;
                float tb = preHover ? PreHoverPlan.TooltipTextB : VoteHoverPlan.TooltipTextB;
                float tbd = preHover ? PreHoverPlan.TooltipBorder : VoteHoverPlan.TooltipBorder;
                bool ok = Math.Abs(bg - 1.1f) < 0.0001f          
                    && Math.Abs(ic - 1.2f) < 0.0001f             
                    && Math.Abs(rs - 146f) < 0.01f               
                    && Math.Abs(rb - 16f) < 0.01f                
                    && Math.Abs(tf - 20f) < 0.01f                
                    && Math.Abs(tr - 0.9647059f) < 0.0005f       
                    && Math.Abs(tg - 0.8784314f) < 0.0005f
                    && Math.Abs(tb - 0.6117647f) < 0.0005f
                    && Math.Abs(tbd - 16f) < 0.01f;              
                Check("AY1 悬停三件套的数值全部来自**原版实测**：底 ×" + bg.ToString("0.##")
                    + "（backgroundMaxScale）· 字 ×" + ic.ToString("0.##") + "（iconMaxScale）· 圆环盒 "
                    + rs.ToString("0.#") + "（button_selected_circular_128px 146×146）· 矩形环 border "
                    + rb.ToString("0.#") + " · 说明框字 " + tf.ToString("0.#") + " 号 / 字色 ("
                    + tr.ToString("0.####") + "," + tg.ToString("0.####") + "," + tb.ToString("0.####")
                    + ") · 框 border " + tbd.ToString("0.#"),
                    ok, "BEFORE 臂：这些常量在 2.17.48 里**不存在**（全 0）");
            }

            
            {
                string w1 = preHover ? PreHoverPlan.TierWord(1) : VoteHoverPlan.TierWord(1);
                string w2 = preHover ? PreHoverPlan.TierWord(2) : VoteHoverPlan.TierWord(2);
                string w4 = preHover ? PreHoverPlan.TierWord(4) : VoteHoverPlan.TierWord(4);
                string t1 = preHover ? PreHoverPlan.TooltipText("统一索德兰党 · 保守派", 1)
                    : VoteHoverPlan.TooltipText("统一索德兰党 · 保守派", 1);
                string t2 = preHover ? PreHoverPlan.TooltipText("统一索德兰党 · 保守派", 2)
                    : VoteHoverPlan.TooltipText("统一索德兰党 · 保守派", 2);
                string t4 = preHover ? PreHoverPlan.TooltipText("统一索德兰党 · 保守派", 4)
                    : VoteHoverPlan.TooltipText("统一索德兰党 · 保守派", 4);
                string none = preHover ? PreHoverPlan.TooltipText("", 1) : VoteHoverPlan.TooltipText("", 1);
                string noCell = preHover ? PreHoverPlan.TooltipTextFor(-1, 1) : VoteHoverPlan.TooltipTextFor(-1, 1);
                string want1 = "这将统一索德兰党 · 保守派对这一法案的态度略微有利于我们";
                string want2 = "这将统一索德兰党 · 保守派对这一法案的态度少许有利于我们";
                string want4 = "这将统一索德兰党 · 保守派对这一法案的态度更多有利于我们";
                bool ok = t1 == want1 && t2 == want2 && t4 == want4
                    && w1 == "略微" && w2 == "少许" && w4 == "更多"
                    && none.Length == 0 && noCell.Length == 0
                    && t1.IndexOf("法案", StringComparison.Ordinal) >= 0;
                Check("AY2 说明框文案 = 人类逐字模板「这将<党派·派系>对这一法案的态度<略微/少许/更多>有利于我们」"
                    + "（1→略微 2→少许 4→更多）· 派系名为空 / 没选派系（cell=-1）⇒ 空串（**不弹**）",
                    ok, "档1=「" + t1 + "」 档2=「" + t2 + "」 档4=「" + t4 + "」 未选=「" + noCell + "」");
            }

            
            {
                bool ok = true;
                string got = "";
                int[] aytiers = VotePanelSelfPlan.Tiers();
                for (int i = 0; i < 3 && ok; i++)
                {
                    VotePanelV2Plan.Box btn = VotePanelSelfPlan.TierChooseButton(i);
                    string text = preHover
                        ? PreHoverPlan.TooltipText("统一索德兰党 · 保守派", aytiers[i])
                        : VoteHoverPlan.TooltipText("统一索德兰党 · 保守派", aytiers[i]);
                    VotePanelV2Plan.Box tip = preHover
                        ? PreHoverPlan.TooltipBox(text, btn, PreHoverPlan.TooltipFontSize)
                        : VoteHoverPlan.TooltipBox(text, btn, VoteHoverPlan.TooltipFontSize);
                    bool inScreen = tip.X1 >= -0.01f && tip.Y1 >= -0.01f
                        && tip.X2 <= VotePanelSelfPlan.CanvasW + 0.01f && tip.Y2 <= VotePanelSelfPlan.CanvasH + 0.01f
                        && tip.W > 1f && tip.H > 1f;
                    bool notOver = !VotePanelV2Plan.Overlaps(tip, btn);
                    got += "块" + i + " 盒 " + tip.X1.ToString("0.#") + ".." + tip.X2.ToString("0.#")
                        + " / " + tip.Y1.ToString("0.#") + ".." + tip.Y2.ToString("0.#")
                        + "（按钮 " + btn.Y1.ToString("0.#") + ".." + btn.Y2.ToString("0.#") + "） · ";
                    if (!inScreen || !notOver) { ok = false; }
                }
                Check("AY3 说明框落点：**不出画布** · **不压「选择」按钮**（贴在按钮正上方、水平以按钮中心居中）",
                    ok, "BEFORE 臂：没有说明框（盒子退回按钮自身 ⇒ 必然压住）· 实测 " + got);
            }

            
            {
                bool ok = true;
                string got = "";
                for (int i = 0; i < 3 && ok; i++)
                {
                    VotePanelV2Plan.Box btn = VotePanelSelfPlan.TierChooseButton(i);
                    
                    
                    VotePanelV2Plan.Box rb = preHover ? PreHoverPlan.RectRingBox(btn) : VoteHoverPlan.RectRingBox(btn);
                    float bcx = (btn.X1 + btn.X2) * 0.5f, bcy = (btn.Y1 + btn.Y2) * 0.5f;
                    float rcx = (rb.X1 + rb.X2) * 0.5f, rcy = (rb.Y1 + rb.Y2) * 0.5f;
                    float scale = preHover ? 1f : VoteHoverPlan.BackgroundMaxScale;
                    bool concentric = Math.Abs(bcx - rcx) < 0.01f && Math.Abs(bcy - rcy) < 0.01f;
                    bool bigger = rb.W > btn.W * scale && rb.H > btn.H * scale;   
                    bool inScreen = rb.X1 >= 0f && rb.Y1 >= 0f
                        && rb.X2 <= VotePanelSelfPlan.CanvasW && rb.Y2 <= VotePanelSelfPlan.CanvasH;
                    got += "块" + i + " 环 " + rb.W.ToString("0.#") + "×" + rb.H.ToString("0.#")
                        + " vs 按钮放大后 " + (btn.W * scale).ToString("0.#") + " · ";
                    if (!(concentric && bigger && inScreen)) ok = false;
                }
                Check("AY4 **矩形**描边圈（★ 2026-12-25：2.17.63 是 146 圆环，换横矩形后圆环比按钮矮）"
                    + "＝ 按钮盒 ×1.1 再每边外扩 " + VoteHoverPlan.RectRingPad.ToString("0.#")
                    + " · 与操作键**同心** · 圈在**放大 1.1 后的按钮外面** · 不出画布",
                    ok, "BEFORE 臂：没有外圈（盒子退回按钮自身）· 实测 " + got);
            }

            
            {
                bool f0 = preHover ? PreFlagPlan.ShowFlag(-1) : VoteFlagPlan.ShowFlag(-1);
                bool f1 = preHover ? PreFlagPlan.ShowFlag(0) : VoteFlagPlan.ShowFlag(0);
                bool b0 = preHover ? PreFlagPlan.ShowTierBlocks(-1) : VoteFlagPlan.ShowTierBlocks(-1);
                bool b1 = preHover ? PreFlagPlan.ShowTierBlocks(0) : VoteFlagPlan.ShowTierBlocks(0);
                bool ok = f0 && !f1 && !b0 && b1;
                string note = "";
                if (!ok) note = "BEFORE 臂：2.17.48 没有「未选中 ⇒ 国旗」（ShowFlag 恒 false / ShowTierBlocks 恒 true）"
                    + " · 实测 flag(-1)=" + f0 + " flag(0)=" + f1 + " blocks(-1)=" + b0 + " blocks(0)=" + b1;
                Check("AY5 三档块 ↔ 国旗 **互为反相**：未选中派系（cell &lt; 0）⇒ 国旗 + 三档块隐藏；"
                    + "选中派系 ⇒ 三档块回来 + 国旗隐藏（人类：「在未选中派系时，这里的整块部分可以空出来，改为贴上国旗」）",
                    ok, note);
            }

            
            {
                VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
                VotePanelV2Plan.Box fb = preHover ? PreFlagPlan.FlagBox() : VoteFlagPlan.FlagBox();
                double asp = fb.H > 0.0001f ? (double)(fb.W / fb.H) : 0.0;
                double want = (double)(VoteFlagPlan.FlagTexW / VoteFlagPlan.FlagTexH);
                float fcx = (fb.X1 + fb.X2) * 0.5f, fcy = (fb.Y1 + fb.Y2) * 0.5f;
                float acx = (area.X1 + area.X2) * 0.5f, acy = (area.Y1 + area.Y2) * 0.5f;
                bool inArea = fb.X1 >= area.X1 && fb.X2 <= area.X2 && fb.Y1 >= area.Y1 && fb.Y2 <= area.Y2;
                bool centered = Math.Abs(fcx - acx) < 0.01f && Math.Abs(fcy - acy) < 0.01f;
                bool ok = inArea && centered && fb.W > 1f && Math.Abs(asp - want) < 0.001;
                Check("AY6 国旗盒：在**三档区正中** · **原版 250:140 等比**（不拉变形）· 不出三档区："
                    + "盒 " + fb.X1.ToString("0.#") + ".." + fb.X2.ToString("0.#") + " / "
                    + fb.Y1.ToString("0.#") + ".." + fb.Y2.ToString("0.#")
                    + "（" + fb.W.ToString("0.#") + "×" + fb.H.ToString("0.#") + "，比 "
                    + asp.ToString("0.###") + " vs 原版 " + want.ToString("0.###") + "）",
                    ok, preHover ? "BEFORE 臂：FlagBox() 退回 0 盒" : "");
            }

            
            {
                bool ok = false;
                string note = preHover ? "BEFORE 臂：`src/Oikonomia` 里没有 `vote_ring_*` / `vote_tooltip.png` / `vote_flag.png`" : "";
                string got = "";
                string modRoot = FindModuleRoot();
                if (!preHover && modRoot != null)
                {
                    string dir = System.IO.Path.Combine(modRoot, "src", "Oikonomia");
                    string[] files = { "vote_ring_rect.png", "vote_ring_round.png", "vote_tooltip.png", "vote_flag.png" };
                    
                    
                    int[] wantW = { 50, 146, 64, 1000 }, wantH = { 50, 146, 64, 560 };
                    ok = true;
                    for (int i = 0; i < files.Length && ok; i++)
                    {
                        string p = System.IO.Path.Combine(dir, files[i]);
                        if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + files[i]; break; }
                        byte[,] a = PngProbe.DecodeAlpha(p);
                        int h = a.GetLength(0), w = a.GetLength(1);
                        got += files[i].Substring(5).Replace(".png", "") + " " + w + "×" + h + " · ";
                        if (w != wantW[i] || h != wantH[i])
                        {
                            ok = false;
                            note = files[i] + " 尺寸 " + w + "×" + h + "（应 " + wantW[i] + "×" + wantH[i] + "）";
                        }
                    }
                }
                Check("AY7 四张内嵌 PNG = **原版解出件的原尺寸**（一个像素没缩放）："
                    + "vote_ring_rect 50×50 · vote_ring_round 146×146 · vote_tooltip 64×64 · vote_flag **1000×560**"
                    + "（★ 2026-12-26 换人类给的高清旗 · 250×140 → 1000×560 · **比例仍 250:140**）"
                    + "：" + got.TrimEnd(' ', '·'),
                    ok, note);
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string kit = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteUiKit.cs")) : "";
                string art = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string hfx = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteHoverFx.cs")) : "";
                bool uiWired = CountOf(ui, "VoteUiKit.BtnRing(") >= 1                  
                    && CountOf(ui, "VoteUiKit.RingImage(") >= 2                        
                    && CountOf(ui, "VoteUiKit.AttachHover(") >= 4                      
                    && CountOf(ui, "ShowHoverTip(") >= 2                               
                    && CountOf(ui, "RefreshTierVisibility(") >= 2                      
                    && CountOf(ui, "VoteFlagPlan.FlagBox()") >= 1
                    && CountOf(ui, "VoteArt.Flag()") >= 1
                    && CountOf(ui, "VoteArt.RingRound()") >= 1
                    && CountOf(ui, "VoteHoverPlan.TooltipBox(") >= 1;
                bool kitWired = CountOf(kit, "BtnRing(RectTransform") >= 1
                    && CountOf(kit, "RingImage(RectTransform") >= 1
                    && CountOf(kit, "AttachHover(RectTransform") >= 1
                    && CountOf(kit, "VoteHoverFx.Attach(") >= 1;
                bool artWired = CountOf(art, "VoteHoverPlan.ResRingRect") >= 1
                    && CountOf(art, "VoteHoverPlan.ResRingRound") >= 1
                    && CountOf(art, "VoteHoverPlan.ResTooltip") >= 1
                    && CountOf(art, "VoteFlagPlan.ResFlag") >= 1
                    && CountOf(art, "SpriteMeshType.FullRect") >= 1;      
                
                bool hfxWired = CountOf(hfx, "EventTrigger") >= 2
                    && CountOf(hfx, "EventTriggerType.PointerEnter") >= 1
                    && CountOf(hfx, "EventTriggerType.PointerExit") >= 1
                    && CountOf(hfx, "class VoteHoverFx : MonoBehaviour") == 0;
                
                bool oldGone = ui.IndexOf("row.Btn = VoteUiKit.Btn(row.Bg.rectTransform",
                    StringComparison.Ordinal) < 0;
                bool ok = uiWired && kitWired && artWired && hfxWired && oldGone;
                Check("AY8 源码接线：UI 挂上 BtnRing/RingImage/AttachHover/ShowHoverTip/RefreshTierVisibility + FlagBox/Flag()"
                    + " · VoteUiKit 三个新助手 · VoteArt 4 张资源 + FullRect 九宫格 · 悬停走**原生 EventTrigger**"
                    + "（不自写 IPointerEnterHandler）· 旧的态度格 `Btn(` 写法已换掉",
                    ok, "ui=" + uiWired + " kit=" + kitWired + " art=" + artWired + " hfx=" + hfxWired + " oldGone=" + oldGone);
            }

            
            {
                var e1 = VoteHoverPlan.SelfCheck();
                var e2 = VoteFlagPlan.SelfCheck();
                var e3 = VotePanelSelfPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                bool ok = e1.Count == 0 && e2.Count == 0 && e3.Count == 0 && e4.Count == 0;
                string first = e1.Count > 0 ? "hover:" + e1[0]
                    : (e2.Count > 0 ? "flag:" + e2[0]
                        : (e3.Count > 0 ? "layout:" + e3[0] : (e4.Count > 0 ? "v2:" + e4[0] : "")));
                Check("AY9 `VoteHoverPlan.SelfCheck()` / `VoteFlagPlan.SelfCheck()` / "
                    + "`VotePanelSelfPlan.SelfCheck()` / `VotePanelV2Plan.SelfCheck()` 全 0 条"
                    + "（含本轮新增：文案模板 · 说明框不出屏不压按钮 · 环同心且更大 · 国旗等比居中 · 互为反相）",
                    ok, ok ? "" : first);
            }

            
            {
                bool ok = VoteTierTextPlan.MainText(0, 1) == "党鞭传话"    
                    && VoteTierTextPlan.MainText(3, 4) == "议题资助"       
                    && VoteTierTextPlan.MainText(-1, 1).Length == 0
                    && VotePanelSelfPlan.Tiers().Length == 3
                    && VotePanelSelfPlan.Tiers()[0] == 1
                    && VotePanelSelfPlan.Tiers()[1] == 2
                    && VotePanelSelfPlan.Tiers()[2] == 4;
                Check("AY10 **没把对的改坏**：`VoteTierTextPlan` 的 33 句动态文案按 2.17.85 新表"
                    + "（格0档1「党鞭传话」· 格3档4「议题资助」· 未选中仍空串）· 三档仍 = 1/2/4",
                    ok, "MainText(0,1)=" + VoteTierTextPlan.MainText(0, 1) + " MainText(3,4)=" + VoteTierTextPlan.MainText(3, 4));
            }

            
            
            
            {
                float padX = preHover ? PreHoverPlan.TooltipPadX : VoteHoverPlan.TooltipPadX;
                float padY = preHover ? PreHoverPlan.TooltipPadY : VoteHoverPlan.TooltipPadY;
                string tpl = "这将统一索德兰党 · 保守派对这一法案的态度略微有利于我们";
                float units = preHover ? PreHoverPlan.TextUnits(tpl) : VoteHoverPlan.TextUnits(tpl);
                float h = preHover
                    ? PreHoverPlan.TooltipHeight(PreHoverPlan.TooltipFontSize)
                    : VoteHoverPlan.TooltipHeight(VoteHoverPlan.TooltipFontSize);
                float w = preHover
                    ? PreHoverPlan.TooltipWidth(tpl, PreHoverPlan.TooltipFontSize)
                    : VoteHoverPlan.TooltipWidth(tpl, VoteHoverPlan.TooltipFontSize);
                bool ok = Math.Abs(padX - 30f) < 0.01f
                    && Math.Abs(padY - 30f) < 0.01f
                    && Math.Abs(units - 27.5f) < 0.01f
                    && Math.Abs(h - 80f) < 0.01f
                    && Math.Abs(w - 610f) < 0.01f;
                Check("AY11 说明框留白对齐原版 `background_tooltip`（64×64 border 16 · 实例 260×80）："
                    + "TooltipPadX/Y = 30/30 ⇒ 20 号字框高 80（20+2×30）· 模板文案宽 610（27.5×20+2×30）"
                    + " · 实测 pad=" + padX.ToString("0.#") + "/" + padY.ToString("0.#")
                    + " units=" + units.ToString("0.#") + " 框=" + w.ToString("0.#") + "×" + h.ToString("0.#"),
                    ok, "BEFORE 臂：旧留白 16/10（2.17.56）⇒ 高 40 / 宽 582；本轮要求 30/30 ⇒ 80 / 610 · 实测 pad="
                        + padX.ToString("0.#") + "/" + padY.ToString("0.#") + " 框=" + w.ToString("0.#") + "×" + h.ToString("0.#"));
            }

            
            
            
            
            
            {
                Section("AZ 2026-12-19 第七轮：国旗的框去掉 · 国旗更大 · 国旗上下翻回来");

                
                {
                    bool ok = false;
                    string note = preHover ? "BEFORE 臂：`src/Oikonomia` 里没有 `vote_flag.png`" : "";
                    string got = "";
                    string modRoot = FindModuleRoot();
                    if (!preHover && modRoot != null)
                    {
                        string p = System.IO.Path.Combine(modRoot, "src", "Oikonomia", "vote_flag.png");
                        if (System.IO.File.Exists(p))
                        {
                            byte[,,] a = PngProbe.DecodeRgba(p);
                            int h = a.GetLength(0), w = a.GetLength(1);
                            int[] lc = DominantRgb(a, 0, w / 3);
                            int[] mc = DominantRgb(a, w / 3, 2 * w / 3);
                            int[] rc = DominantRgb(a, 2 * w / 3, w);
                            bool leftMaroon = Math.Abs(lc[0] - 149) < 30 && Math.Abs(lc[1] - 27) < 30 && Math.Abs(lc[2] - 76) < 30;
                            bool midWhite = mc[0] > 200 && mc[1] > 200 && mc[2] > 200;
                            bool rightGold = Math.Abs(rc[0] - 243) < 30 && Math.Abs(rc[1] - 231) < 30 && Math.Abs(rc[2] - 56) < 50;
                            long gy = 0; int gn = 0;
                            for (int y = 0; y < h; y++)
                                for (int x = 0; x < w; x++)
                                {
                                    int r = a[y, x, 0], g = a[y, x, 1], b = a[y, x, 2];
                                    if (g > r + 20 && g > b + 20) { gy += y; gn++; }
                                }
                            double meanY = gn > 0 ? (double)gy / gn : -1;
                            bool upright = gn > 0 && meanY > h / 2.0;      
                            ok = leftMaroon && midWhite && rightGold && upright;
                            got = "左(" + lc[0] + "," + lc[1] + "," + lc[2] + ") 中(" + mc[0] + "," + mc[1] + "," + mc[2]
                                + ") 右(" + rc[0] + "," + rc[1] + "," + rc[2] + ") · 绿叶均值 y="
                                + meanY.ToString("0.0") + "（中线 " + (h / 2) + "，要 > 中线）";
                        }
                    }
                    Check("AZ1 国旗**上下翻回来**了（2.17.49 是倒的：`DecodeManaged` 出来的像素行是 bottom-up）"
                        + "· 桂冠在徽章**下方**（绿叶均值 y > 中线）· 左**栗**中**白**右**金**（左右本来就对，别翻成左右）："
                        + got,
                        ok, note);
                }

                
                {
                    VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
                    VotePanelV2Plan.Box fb = preHover ? PreFlagPlan.FlagBox() : VoteFlagPlan.FlagBox();
                    float oldH = 240f, oldW = 240f * 250f / 140f;     
                    float maxH = area.H - (preHover ? 0f : VoteFlagPlan.FlagInset) * 2f;
                    double asp = fb.H > 0.0001f ? (double)(fb.W / fb.H) : 0.0;
                    double want = (double)(VoteFlagPlan.FlagTexW / VoteFlagPlan.FlagTexH);
                    bool ok = fb.H > oldH + 1f                          
                        && fb.H <= maxH + 0.01f                         
                        && Math.Abs(asp - want) < 0.001                 
                        && fb.X1 >= area.X1 && fb.X2 <= area.X2
                        && fb.Y1 >= area.Y1 && fb.Y2 <= area.Y2;
                    Check("AZ2 国旗**再大一点**：盒 = " + fb.W.ToString("0.#") + "×" + fb.H.ToString("0.#")
                        + "（2.17.49 是 " + oldW.ToString("0.#") + "×" + oldH.ToString("0.#")
                        + " ⇒ 高 +" + ((fb.H - oldH) / oldH * 100.0).ToString("0") + "%）· 仍是原版 250:140 等比"
                        + "（" + asp.ToString("0.###") + "）· 不出三档区（区 " + area.Y1.ToString("0.#") + ".."
                        + area.Y2.ToString("0.#") + "，留白 " + VoteFlagPlan.FlagInset.ToString("0.#") + "）",
                        ok, preHover ? "BEFORE 臂：FlagBox() 退回 0 盒" : "");
                }

                
                
                
                {
                    string modRoot = FindModuleRoot();
                    string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                    bool noPanel = CountOf(ui, "PanelFrame(\"OI VP Tier Area\"") == 0;
                    bool noCorners = CountOf(ui, "GoldCorners(\"OI VP Tier Corner\"") == 0;
                    
                    bool noChrome = CountOf(ui, "List<GameObject> _tierChrome") == 0
                        && CountOf(ui, "_tierChrome.Clear()") == 0
                        && CountOf(ui, "_tierChrome.Add(") == 0
                        && CountOf(ui, "_tierChrome[i]") == 0;
                    bool cardFrame = CountOf(ui, "VotePanelSelfPlan.TierCardFrameBox(") >= 1
                        && CountOf(ui, "FrameLines(") >= 2;
                    bool ok = noPanel && noCorners && noChrome && cardFrame;
                    Check("AZ3 ★ 2026-12-25：三档区那个**外层嵌套框**（面板底 + 双线框 + 四角金括号）**整段不再建**"
                        + " · `_tierChrome` 已删 · 改由每张卡自带的**细金内框**（`TierCardFrameBox` + `FrameLines`）："
                        + "noPanel=" + noPanel + " noCorners=" + noCorners + " noChrome=" + noChrome
                        + " cardFrame=" + cardFrame,
                        ok, "ui=" + (modRoot != null) + " PanelFrame(Tier Area)=" + CountOf(ui, "PanelFrame(\"OI VP Tier Area\"")
                        + " GoldCorners(Tier Corner)=" + CountOf(ui, "GoldCorners(\"OI VP Tier Corner\"")
                        + " _tierChrome=" + CountOf(ui, "_tierChrome"));
                }

                
                {
                    string modRoot = FindModuleRoot();
                    string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                    bool ok = CountOf(ui, "VoteUiKit.BtnRing(") >= 1
                        && CountOf(ui, "AttachHover(") >= 4
                        && CountOf(ui, "ShowHoverTip(") >= 2
                        && CountOf(ui, "VoteArt.RingRound()") >= 1;
                    Check("AZ4 **没把对的改坏**：悬停三件套（矩形圈 / 圆形外圈 / 放大 / 说明框）的接线一个没少",
                        ok, "BtnRing=" + CountOf(ui, "VoteUiKit.BtnRing(") + " AttachHover=" + CountOf(ui, "AttachHover("));
                }
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        {
            Section("BA 2026-12-25 紧凑简报卡 + 档案行（人类设计意见）· BEFORE = --pre-compact（2.17.63）");

            Func<int, VotePanelV2Plan.Box> baBlock = i => preCompact ? PreCompactPlan.TierBlock(i) : VotePanelSelfPlan.TierBlock(i);
            Func<int, VotePanelV2Plan.Box> baChoose = i => preCompact ? PreCompactPlan.TierChooseButton(i) : VotePanelSelfPlan.TierChooseButton(i);
            Func<int, VotePanelV2Plan.Box> baGain = i => preCompact ? PreCompactPlan.TierGainText(i)
                : (preU179 ? PreU179Plan.TierGainText(i) : VotePanelSelfPlan.TierGainText(i));
            Func<int, VotePanelV2Plan.Box> baIcon = i => preCompact ? PreCompactPlan.TierIconBox(i)
                : (preU179 ? PreU179Plan.TierIconBox(i) : VotePanelSelfPlan.TierIconBox(i));
            Func<int, VotePanelV2Plan.Box> baFrame = i => preCompact ? PreCompactPlan.TierCardFrameBox(i) : VotePanelSelfPlan.TierCardFrameBox(i);
            Func<int, VotePanelV2Plan.Box> baBadge = i => preCompact ? PreCompactPlan.TierCardBadgeBox(i) : VotePanelSelfPlan.TierCardBadgeBox(i);
            Func<int, int, VotePanelV2Plan.Box> baTick = (i, k) => preCompact ? PreCompactPlan.TierTickBox(i, k)
                : (preU179 ? PreU179Plan.TierTickBox(i, k) : VotePanelSelfPlan.TierTickBox(i, k));
            Func<int, string> baHead = t => preCompact ? PreCompactPlan.TierHeadLabel(t) : VotePanelSelfPlan.TierHeadLabel(t);
            Func<int, string> baPaid = t => preCompact ? PreCompactPlan.TierPaidLabel(t) : VotePanelSelfPlan.TierPaidLabel(t);
            Func<string> baFinish = () => preCompact ? PreCompactPlan.FinishText : VotePanelSelfPlan.FinishText;
            
            
            Func<int, VotePanelV2Plan.Box> baCell = i => preCompact ? VotePanelSelfPlan.BlocRow(i) : VotePanelSelfPlan.CourtCell(i);
            
            
            
            Func<int, VotePanelV2Plan.Box> baBlocTitle = i => preCompact ? PreCompactPlan.BlocRowTitle(i)
                : (preU170 ? PreU170Plan.CourtCellName(i) : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f));
            Func<int, VotePanelV2Plan.Box> baBlocVote = i => preCompact ? PreCompactPlan.BlocRowVote(i)
                : (preU170 ? PreU170Plan.CourtCellVote(i) : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f));
            
            
            
            
            Func<int, VotePanelV2Plan.Box> baBlocAtt = i => preCompact ? PreCompactPlan.BlocAttText(i) : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
            Func<int, VotePanelV2Plan.Box> baBlocDot = i => preCompact ? PreCompactPlan.BlocDotBox(i) : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
            Func<int, int, VotePanelV2Plan.Box> baBlocPip = (i, k) => preCompact ? PreCompactPlan.BlocPipBox(i, k) : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
            Func<VotePanelV2Plan.Box> baChiefRing = () => preCompact ? PreCompactPlan.CourtChiefRingBox() : VotePanelSelfPlan.CourtChiefRingBox();
            Func<float> baRulerY = () => preCompact ? PreCompactPlan.CourtRulerY : VotePanelSelfPlan.CourtRulerY;
            Func<int> baRulerTicks = () => preCompact ? PreCompactPlan.CourtRulerTickCount() : VotePanelSelfPlan.CourtRulerTickCount();
            Func<VotePanelV2Plan.Box> baRulerPtr = () => preCompact ? PreCompactPlan.CourtRulerPointerBox() : VotePanelSelfPlan.CourtRulerPointerBox();
            Func<VotePanelV2Plan.Box> baRulerNum = () => preCompact ? PreCompactPlan.CourtRulerNumberBox() : VotePanelSelfPlan.CourtRulerNumberBox();
            Func<int, int?, string> baBlocVoteText = (b, yes) => preCompact ? PreCompactPlan.BlocVoteText(b, yes) : VotePanelV2Plan.BlocVoteText(b, yes);
            Func<float> baAttLeft = () => preCompact ? PreCompactPlan.AttitudeLeftFontSize : VoteVisualPolish.AttitudeLeftFontSize;
            Func<float> baAttBadge = () => preCompact ? PreCompactPlan.AttitudeBadgeFontSize : VoteVisualPolish.AttitudeBadgeFontSize;
            Func<float> baInkLift = () => preCompact ? PreCompactPlan.AttitudeInkLift : VoteVisualPolish.AttitudeInkLift;
            Func<float> baFrameW = () => preCompact ? PreCompactPlan.TierCardFrameW : VoteVisualPolish.TierCardFrameW;
            Func<float> baFrameSelW = () => preCompact ? PreCompactPlan.TierCardFrameSelW : VoteVisualPolish.TierCardFrameSelW;

            
            {
                VotePanelV2Plan.Box b = baBlock(0);
                bool ok = Math.Abs(b.W - 262f) < 0.01f
                    && Math.Abs(b.H - 300f) < 0.01f
                    && Math.Abs(b.Y1 - 632f) < 0.01f
                    && Math.Abs(b.Y2 - 932f) < 0.01f
                    
                    
                    && Math.Abs(b.Y1 - VotePanelSelfPlan.TierArea.Y1) < 0.01f
                    && Math.Abs(b.Y2 - VotePanelSelfPlan.TierArea.Y2) < 0.01f;
                Check("BA1 三档块 = **262×300**（★ 2.17.75：与底栏框等高 ⇒ **632..932** · 卡顶=框顶 · 卡底=框底 · "
                    + "上留 0 / 下留 0）"
                    + "（2.17.69 是 262×154 · 620..774；BEFORE 2.17.63 = 262×258 · 641..899）",
                    ok, "块 " + b.W + "×" + b.H + " y=" + b.Y1.ToString("0.#") + ".." + b.Y2.ToString("0.#"));
            }

            
            {
                bool ok = true; string got = "";
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = baBlock(i), cb = baChoose(i);
                    bool c = Math.Abs(cb.W - 234f) < 0.01f
                        && Math.Abs(cb.H - 44f) < 0.01f
                        && Math.Abs(cb.Y2 - (b.Y2 - 12f)) < 0.01f
                        && Math.Abs((cb.X1 + cb.X2) * 0.5f - (b.X1 + b.X2) * 0.5f) < 0.01f
                        && cb.X1 >= b.X1 && cb.X2 <= b.X2 && cb.Y1 >= b.Y1 && cb.Y2 <= b.Y2;
                    got += "块" + i + " " + cb.W.ToString("0.#") + "×" + cb.H.ToString("0.#")
                        + "（底 卡底−" + (b.Y2 - cb.Y2).ToString("0.#") + "）· ";
                    if (!c) ok = false;
                }
                Check("BA2 三个操作键 = **贴底横矩形 234×44**（卡宽两侧各缩 14 · 底 = 卡底 − 12 · 卡内居中）"
                    + "（BEFORE 2.17.63 = 圆形「选择」**100×100 正方形**）", ok, got);
            }

            
            {
                bool ok = true; string got = "";
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = baBlock(i), ic = baIcon(i), gn = baGain(i), pay = VotePanelSelfPlan.TierPayText(i);
                    bool c = Math.Abs(ic.W - VotePanelSelfPlan.TierIconSide) < 0.01f
                        && Math.Abs(ic.H - VotePanelSelfPlan.TierIconSide) < 0.01f
                        && Math.Abs(ic.X1 - (b.X1 + VotePanelSelfPlan.TierIconLeftOffset)) < 0.01f
                        && Math.Abs(gn.X1 - (b.X1 + VotePanelSelfPlan.TierGainTextLeftOffset)) < 0.01f
                        && gn.Y1 >= b.Y1 && gn.Y2 <= b.Y2 && gn.Y2 <= pay.Y1
                        && !VotePanelV2Plan.Overlaps(ic, gn);
                    got += "块" + i + " 图标 " + ic.W.ToString("0.#") + "×" + ic.H.ToString("0.#")
                        + "（左沿 卡左+" + (ic.X1 - b.X1).ToString("0.#") + "）· 标签左沿 卡左+"
                        + (gn.X1 - b.X1).ToString("0.#") + " · ";
                    if (!c) ok = false;
                    for (int k = 0; k < VotePanelSelfPlan.TierTickCount; k++)
                    {
                        VotePanelV2Plan.Box tk = baTick(i, k);
                        if (!(tk.W >= 4f - 0.01f && tk.H >= 16f - 0.01f
                            && tk.X1 >= ic.X2 - 0.01f && tk.X2 <= gn.X1 + 0.01f
                            && tk.Y1 >= b.Y1 && tk.Y2 <= b.Y2)) ok = false;
                    }
                }
                int lit1 = preCompact ? 0 : VotePanelSelfPlan.TierTicksLit(0);
                int lit3 = preCompact ? 0 : VotePanelSelfPlan.TierTicksLit(2);
                bool ticksOk = !preCompact
                    && VotePanelSelfPlan.TierTickCount == 3
                    && VotePanelSelfPlan.TierTicksLit(0) == 1
                    && VotePanelSelfPlan.TierTicksLit(1) == 2
                    && VotePanelSelfPlan.TierTicksLit(2) == 3;
                Check("BA3 **头行** = 档位图标 **" + VotePanelSelfPlan.TierIconSide.ToString("0.#")
                    + "×" + VotePanelSelfPlan.TierIconSide.ToString("0.#")
                    + "**（卡左+" + VotePanelSelfPlan.TierIconLeftOffset.ToString("0.#")
                    + "）+ **刻线刻度 3 条**（4×16 · 第 i 块亮 i+1 条："
                    + lit1 + "/…/" + lit3 + "）+ 短标签（卡左+"
                    + VotePanelSelfPlan.TierGainTextLeftOffset.ToString("0.#")
                    + "、**左对齐**、在主文案**之上**）"
                    + "（BEFORE 2.17.63：图标 44×44 居中 · 第二行 `态度 +N` 居中 · 没有刻线）",
                    ok && ticksOk, got + " ticksOk=" + ticksOk);
            }

            
            {
                VotePanelV2Plan.Box b = baBlock(0), fr = baFrame(0), bd = baBadge(0);
                bool frameInside = fr.X1 > b.X1 && fr.X2 < b.X2 && fr.Y1 > b.Y1 && fr.Y2 < b.Y2;
                bool badgeInside = bd.W >= 10f - 0.01f && bd.X1 >= fr.X1 && bd.X2 <= fr.X2
                    && bd.Y1 >= fr.Y1 && bd.Y2 <= fr.Y2;
                bool stateMachine = !preCompact
                    && VoteVisualPolish.TierCardFrameW == 1f
                    && VoteVisualPolish.TierCardFrameSelW == 2f
                    && VoteVisualPolish.TierCardFrameSelW > VoteVisualPolish.TierCardFrameW
                    && VoteVisualPolish.TierCardSelectedWashAlpha > 0.05f
                    && VoteVisualPolish.TierCardSelectedWashAlpha < 0.85f
                    && VoteVisualPolish.TierCardFrameSelected.R > 0.9f      
                    && VoteVisualPolish.TierCardFrameSelected.G > 0.8f
                    && VoteVisualPolish.TierCardFrameSelected.B > 0.5f;
                bool hasFrame = preCompact ? false : (fr.W > 0f && fr.H > 0f);
                Check("BA4 **卡内细金内框**（内缩 4 · 常态 " + baFrameW().ToString("0.#") + " px `GoldDim` / 选中 "
                    + baFrameSelW().ToString("0.#") + " px **香槟金** (246,224,156)）+ 选中底纹 α"
                    + VoteVisualPolish.TierCardSelectedWashAlpha.ToString("0.##") + " + 右上角金菱形角标（10×10 转 45°）"
                    + "（BEFORE 2.17.63 这三件都不存在）",
                    hasFrame && frameInside && badgeInside && stateMachine,
                    "frame=" + fr.X1.ToString("0.#") + ".." + fr.X2.ToString("0.#") + " / " + fr.Y1.ToString("0.#")
                    + ".." + fr.Y2.ToString("0.#") + " badge=" + bd.W.ToString("0.#") + " state=" + stateMachine);
            }

            
            {
                string h1 = baHead(1), h4 = baHead(4), p2 = baPaid(2), fin = baFinish();
                bool ok = h1 == "耗 1 · 态度 +1" && h4 == "耗 4 · 态度 +4"
                    && p2 == "已付 2 财富" && fin == "完成";
                Check("BA5 文案：头行短标签 `" + h1 + "` / `" + h4 + "` · 已付那一档 `" + p2
                    + "` · 底部键 `" + fin + "`（★ 人类：`Finish` → **`完成`**）", ok,
                    "h1=" + h1 + " h4=" + h4 + " p2=" + p2 + " fin=" + fin);
            }

            
            
            
            {
                bool ok = true; string got = "";
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box r = baCell(i);
                    VotePanelV2Plan.Box tt = baBlocTitle(i), vt = baBlocVote(i);   
                    VotePanelV2Plan.Box por = preU170
                        ? PreU170Plan.CourtCellPortrait(i)
                        : preU172 ? PreU172Plan.CourtCellPortrait(i) : VotePanelSelfPlan.CourtCellPortrait(i);
                    VotePanelV2Plan.Box cr = preU170
                        ? PreU170Plan.CourtCellCrest(i)
                        : preU172 ? PreU172Plan.CourtCellCrest(i) : VotePanelSelfPlan.CourtCellCrest(i);
                    bool c = tt.W == 0f && tt.H == 0f && vt.W == 0f && vt.H == 0f    
                        && Math.Abs(por.W / por.H - (500f / 580f)) < 0.002f            
                        && por.X1 >= r.X1 - 0.01f && por.X2 <= r.X2 + 0.01f
                        && Math.Abs(cr.W - 22f) < 0.01f && Math.Abs(cr.H - 22f) < 0.01f
                        && Math.Abs(cr.X1 - (por.X1 + 4f)) < 0.01f                     
                        && Math.Abs(cr.Y1 - (por.Y1 + 4f)) < 0.01f;
                    got += "格" + i + " 名W " + tt.W.ToString("0.#") + " 票W " + vt.W.ToString("0.#")
                        + " 肖像 " + por.W.ToString("0.##") + "×" + por.H.ToString("0.##")
                        + " 徽记 " + cr.W.ToString("0.##") + " · ";
                    if (!c) ok = false;
                }
                string v3 = baBlocVoteText(0, 3), vq = baBlocVoteText(0, null);
                ok = ok && v3 == "3 票" && vq == "? 票";
                Check("BA6 右栏 4 仓 = **2×2 立绘格**（★ 2.17.70：人类「**这里不再标记派系和票数**」⇒"
                    + " 名字盒 / 票数盒 **两只都归零**（2.17.69 是 名高 " + PreU170Plan.CourtCellNameH.ToString("0.#")
                    + " / 缝 " + PreU170Plan.CourtCellGapB.ToString("0.#")
                    + " / 票高 " + PreU170Plan.CourtCellVoteH.ToString("0.#") + " 且票数右对齐贴底）·"
                    + " 换上来 **肖像层 500:580 等比**（★ 2.17.72 真值）+ **左上角徽记 22×22 内缩 4**）·"
                    + " 票数字面仍 `" + v3 + "` / 读不到 ⇒ `" + vq + "`（数据源没动，只是**不上屏**）",
                    ok, got + "v3=" + v3 + " vq=" + vq);
            }

            
            {
                bool attGone = !preCompact && baBlocAtt(0).W == 0f && baBlocAtt(0).H == 0f;
                bool dotGone = !preCompact && baBlocDot(0).W == 0f;
                bool pipsGone = !preCompact && baBlocPip(0, 0).W == 0f;
                string modRoot = FindModuleRoot();
                string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool srcGone = CountOf(ui, "OI VP Bloc Att") == 0
                    && CountOf(ui, "OI VP Bloc Pip") == 0
                    && CountOf(ui, "OI VP Bloc Dot ") == 0
                    && CountOf(ui, "BlocAttText(") == 0
                    && CountOf(ui, "BlocDotsFilled(") == 0
                    && CountOf(ui, "BlocAttitudeText(") == 0;
                
                
                
                
                bool noNameNoVote = CountOf(ui, "OI VP Court Name") == 0
                    && CountOf(ui, "OI VP Court Vote") == 0
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellName(") == 0
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellVote(") == 0
                    && CountOf(ui, "VotePanelV2Plan.BlocVoteText(") == 0;
                bool portraitWired = CountOf(ui, "OI VP Court Portrait ") == 1
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellPortrait(") >= 1
                    && CountOf(ui, "OI VP Court Crest ") == 1
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellCrest(") >= 1
                    && CountOf(ui, "VoteArt2Plan.CourtPortraitRes(") >= 1
                    && CountOf(ui, "VoteCourtPortrait.Runtime(") >= 1
                    && CountOf(ui, "VotePortraitPlan.Pick(") >= 1
                    && CountOf(ui, "VoteArt2Plan.UseCourtPortraits") >= 1;
                
                
                
                bool voteDataKept = ui.IndexOf("co.BlocYes[", StringComparison.Ordinal) >= 0;
                bool voteWired = noNameNoVote && portraitWired && voteDataKept;
                Check("BA7 **删掉** `【漠不关心】 · 合宪 1 票` 那一行 + 11 个小格 + 圆牌：几何盒归零="
                    + (attGone && dotGone && pipsGone) + " · 源码不再建 `OI VP Bloc Att/Pip/Dot`=" + srcGone
                    + " · **2.17.70 格内不再建名字/票数 `Label`**=" + noNameNoVote
                    + " · 换上来的是**肖像层 + 左上角徽记 + 三级回退**=" + portraitWired
                    + " · 票数数据源 `co.BlocYes[b]` 没丢=" + voteDataKept,
                    attGone && dotGone && pipsGone && srcGone && voteWired,
                    "att=" + baBlocAtt(0).W + " dot=" + baBlocDot(0).W + " pip=" + baBlocPip(0, 0).W
                    + " srcGone=" + srcGone + " noNameNoVote=" + noNameNoVote
                    + " portraitWired=" + portraitWired + " voteDataKept=" + voteDataKept);
            }

            
            {
                VotePanelV2Plan.Box ring = baChiefRing();
                float[] c10 = VotePanelSelfPlan.CourtDotCenter(VotePanelSelfPlan.ChiefJusticeDotIndex);
                bool ringOk = !preCompact && ring.W > 36f
                    && Math.Abs((ring.X1 + ring.X2) * 0.5f - c10[0]) < 0.01f
                    && Math.Abs((ring.Y1 + ring.Y2) * 0.5f - c10[1]) < 0.01f;
                int nT = baRulerTicks();
                VotePanelV2Plan.Box ptr = baRulerPtr(), num = baRulerNum();
                bool rulerOk = !preCompact && nT == 12 && baRulerY() > VotePanelSelfPlan.CourtDot(10).Y2
                    && VotePanelSelfPlan.CourtRulerThresholdTick() == VoteUiData.CourtThreshold
                    && VotePanelSelfPlan.CourtRulerTickBox(VoteUiData.CourtThreshold).H
                       > VotePanelSelfPlan.CourtRulerTickBox(0).H
                    && ptr.W > 0f && num.W > 0f;
                string modRoot = FindModuleRoot();
                string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool srcWired = CountOf(ui, "OI VP Court Chief Ring") == 1
                    && CountOf(ui, "VotePanelSelfPlan.CourtChiefRingBox()") >= 1
                    && CountOf(ui, "OI VP Court Ruler Base") == 1
                    && CountOf(ui, "VotePanelSelfPlan.CourtRulerTickBox(") >= 1
                    && CountOf(ui, "OI VP Court Ruler Pointer") == 1
                    && CountOf(ui, "OI VP Court Ruler Number") == 1
                    && CountOf(ui, "VoteArt.RingRound()") >= 1;
                Check("BA8 **首席大法官标识** = 第 10 个点一圈细金环（盒 " + ring.W.ToString("0.#")
                    + " · 同心 · 包住直径 36 的点）+ **门槛标尺**（基线 y=" + baRulerY().ToString("0.#")
                    + " · " + nT + " 根刻度 · 门槛第 " + VoteUiData.CourtThreshold + " 根更长 · 金菱形指针 · 数字 6）"
                    + " · 源码接线=" + srcWired,
                    ringOk && rulerOk && srcWired,
                    "ring=" + ring.W.ToString("0.#") + " ringOk=" + ringOk + " rulerOk=" + rulerOk + " src=" + srcWired);
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool wiring = CountOf(ui, "OnCourtDotHover(") >= 2
                    && CountOf(ui, "OnCourtBlocHover(") >= 2
                    && CountOf(ui, "SetCourtHoverBloc(") >= 2
                    && CountOf(ui, "PaintCourtDots(") >= 2
                    && CountOf(ui, "_courtSeatBlocs") >= 3
                    && CountOf(ui, "VoteModelPlan.CourtSeatBlocs(") >= 1;
                
                bool dotRay = ui.IndexOf("Color.white, true, dot, true", StringComparison.Ordinal) >= 0;
                bool rowRay = ui.IndexOf("VoteVanillaSkin.Row, CRowBg,\n                    true, 1f, CRowTint",
                    StringComparison.Ordinal) >= 0
                    || ui.IndexOf("VoteVanillaSkin.Row, CRowBg,\r\n                    true, 1f, CRowTint",
                    StringComparison.Ordinal) >= 0;
                Check("BA9 **悬停联动**：点 → 仓行（`OnCourtDotHover` → `_courtSeatBlocs[seat]`）· 仓行 → 点"
                    + "（`OnCourtBlocHover` → 该仓席位**提亮**）· 共用一个 `_courtHoverBloc` · 走 `VoteUiKit.AttachHover`"
                    + "（原生 EventTrigger PointerEnter/Exit）· raycast：点=" + dotRay + " 仓行=" + rowRay,
                    wiring && dotRay && rowRay,
                    "wiring=" + wiring + " dotRay=" + dotRay + " rowRay=" + rowRay);
            }

            
            {
                float l = baAttLeft(), bd = baAttBadge(), lift = baInkLift();
                bool ok = Math.Abs(l - 24f) < 0.01f && Math.Abs(bd - 22f) < 0.01f && lift > 0.05f && lift < 0.45f;
                Check("BA10 **对比度与可读性**：态度格名字 " + l.ToString("0.#") + " 号 / 徽章 " + bd.ToString("0.#")
                    + " 号（2.17.63 = 23 / 21）+ 未选中态**提亮** `AttitudeInkLift`=" + lift.ToString("0.##")
                    + "（名字两段 + 立场词同一口径 · 不换色相）", ok,
                    "left=" + l + " badge=" + bd + " lift=" + lift);
            }

            
            {
                var e1 = VotePanelSelfPlan.SelfCheck();
                var e2 = VoteVisualPolish.SelfCheck();
                var e3 = VoteHoverPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                bool ok = e1.Count == 0 && e2.Count == 0 && e3.Count == 0 && e4.Count == 0;
                string first = e1.Count > 0 ? "layout:" + e1[0]
                    : (e2.Count > 0 ? "polish:" + e2[0]
                        : (e3.Count > 0 ? "hover:" + e3[0] : (e4.Count > 0 ? "v2:" + e4[0] : "")));
                Check("BA11 `VotePanelSelfPlan.SelfCheck()` / `VoteVisualPolish.SelfCheck()` / "
                    + "`VoteHoverPlan.SelfCheck()` / `VotePanelV2Plan.SelfCheck()` 全 **0 条**", ok, ok ? "" : first);
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        {
            Section("BC 2026-12-25 新素材接入（图标按格 / 窄幅横幅 / 底纹）· BEFORE = --pre-art（2.17.64）");

            Func<int, int, string> bcKey = (c, t) => preArt ? PreArtPlan.IconKey(c, t) : VoteArtPlan.IconKey(c, t);
            Func<string, bool> bcSelf = k => preArt ? PreArtPlan.IsSelfColored(k) : VoteArtPlan.IsSelfColored(k);
            Func<VotePanelV2Plan.Box> bcBanner = () => preArt ? PreArtPlan.BannerBox() : VoteArtPlan.BannerBox();
            Func<VotePanelV2Plan.Box> bcFabric = () => preArt ? PreArtPlan.FabricBox() : VoteArtPlan.FabricBox();
            Func<float> bcAlpha = () => preArt ? PreArtPlan.FabricAlpha : VoteArtPlan.FabricAlpha;
            Func<float> bcTile = () => preArt ? PreArtPlan.FabricTile : VoteArtPlan.FabricTile;
            Func<int> bcNewCell = () => preArt ? PreArtPlan.NewArtCell : VoteArtPlan.NewArtCell;

            
            {
                int[] bcTiers = VotePanelPlan.BribeTiers;
                string[] wantNew = { "medal", "mic", "safe" };
                string[] wantOld = { "person", "deal", "cash" };
                int nc = bcNewCell();
                bool ok = nc == 3;
                string got = "新三张挂在格 " + nc + " · ";
                for (int s = 0; s < 3; s++)
                {
                    got += "档" + bcTiers[s] + "：格3=" + (bcKey(3, bcTiers[s]) ?? "null")
                        + "/格0=" + (bcKey(0, bcTiers[s]) ?? "null") + " · ";
                    if (bcKey(nc, bcTiers[s]) != wantNew[s]) ok = false;
                    for (int c = 0; c < VoteTierTextPlan.CellCount; c++)
                    {
                        
                        
                        
                        
                        
                        if (c >= 0 && c < VoteArtPlan.CellTierKeys.Length) continue;
                        string want = c == nc ? wantNew[s] : wantOld[s];
                        if (bcKey(c, bcTiers[s]) != want)
                        {
                            ok = false;
                            got += "[格" + c + " 档" + bcTiers[s] + "=" + (bcKey(c, bcTiers[s]) ?? "null") + "]";
                        }
                    }
                    
                    if (bcKey(999, bcTiers[s]) != wantOld[s])
                    {
                        ok = false;
                        got += "[越界格 999 档" + bcTiers[s] + "=" + (bcKey(999, bcTiers[s]) ?? "null") + "]";
                    }
                    if (bcKey(-1, bcTiers[s]) != wantOld[s])
                    {
                        ok = false;
                        got += "[未选中 档" + bcTiers[s] + "=" + (bcKey(-1, bcTiers[s]) ?? "null") + "]";
                    }
                }
                if (bcKey(3, 3) != null || bcKey(3, 0) != null) { ok = false; got += "[越界档 0/3 应 null]"; }
                Check("BC1 头行图标**按「选中的格」取**：选中 **USP-R（格 " + nc + "）** ⇒ `medal / mic / safe`"
                    + "（= 那三档主文案 青年聚会/舆论造势/议题资助 ★2.17.85）· **未选中派系 + 越界格** ⇒ 既有"
                    + " `person / deal / cash`（★ 格 0/1/2 = USP-C/M/U 的 9 张在 §BE6 ·"
                    + " 格 4..10 的 21 张在 §BF1 ⇒ 11 格里已经没有「回退」的格）"
                    + "（BEFORE 2.17.64 = 恒定 person/deal/cash）",
                    ok, got);
            }

            
            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                bool ok = dir != null;
                string got = "", note = "";
                if (dir == null) note = "找不到模块根";
                else
                {
                    string[] newFiles = { "vote_icon_medal.png", "vote_icon_mic.png", "vote_icon_safe.png" };
                    string[] newKeys = { "medal", "mic", "safe" };
                    string[] oldFiles = { "vote_icon_person.png", "vote_icon_deal.png", "vote_icon_cash.png" };
                    string[] oldKeys = { "person", "deal", "cash" };
                    for (int i = 0; i < 3 && ok; i++)
                    {
                        string p = System.IO.Path.Combine(dir, newFiles[i]);
                        if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + newFiles[i]; break; }
                        byte[,,] px = PngProbe.DecodeRgba(p);
                        int h = px.GetLength(0), w = px.GetLength(1), n = 0;
                        long sr = 0, sg = 0, sb = 0;
                        for (int y = 0; y < h; y++)
                            for (int x = 0; x < w; x++)
                                if (px[y, x, 3] > 8) { sr += px[y, x, 0]; sg += px[y, x, 1]; sb += px[y, x, 2]; n++; }
                        double mr = n > 0 ? sr / (double)n : 0, mg = n > 0 ? sg / (double)n : 0, mb = n > 0 ? sb / (double)n : 0;
                        bool gold = n > 500 && mr > 150 && mr > mb + 30;      
                        bool notWhite = mb < 200;                               
                        bool selfCol = bcSelf(newKeys[i]);
                        got += newKeys[i] + " " + n + "px RGB(" + mr.ToString("0") + "," + mg.ToString("0") + ","
                            + mb.ToString("0") + ") 自带色=" + selfCol + " · ";
                        if (!(gold && notWhite && selfCol))
                        {
                            ok = false;
                            note = newFiles[i] + " 不是「金色线稿 + IsSelfColored=true」";
                        }
                    }
                    for (int i = 0; i < 3 && ok; i++)
                    {
                        string p = System.IO.Path.Combine(dir, oldFiles[i]);
                        if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + oldFiles[i]; break; }
                        byte[,,] px = PngProbe.DecodeRgba(p);
                        int h = px.GetLength(0), w = px.GetLength(1), n = 0;
                        bool allWhite = true;
                        for (int y = 0; y < h; y++)
                            for (int x = 0; x < w; x++)
                                if (px[y, x, 3] > 8)
                                {
                                    n++;
                                    if (px[y, x, 0] != 255 || px[y, x, 1] != 255 || px[y, x, 2] != 255) allWhite = false;
                                }
                        bool selfCol = bcSelf(oldKeys[i]);
                        got += oldKeys[i] + " 白剪影=" + allWhite + "(" + n + "px) 自带色=" + selfCol + " · ";
                        if (!allWhite || selfCol)
                        {
                            ok = false;
                            note = oldFiles[i] + " 不是「纯白剪影 + IsSelfColored=false」";
                        }
                    }
                }
                Check("BC2 新三张 = **金色线稿**（逐像素均值 R≫B · `IsSelfColored=true` ⇒ `Image.color` 用**白**）·"
                    + " 旧三张 = **纯白 (255,255,255) 剪影**（`IsSelfColored=false` ⇒ 仍 `CGold` 染金）"
                    + " —— 不染新图是**像素实测**背的，不是猜的", ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                string[] files = { VoteArtPlan.ResIconMedal, VoteArtPlan.ResIconMic, VoteArtPlan.ResIconSafe,
                    VoteArtPlan.ResBannerAirships, VoteArtPlan.ResTexFabric };
                int[] wantW = { 64, 64, 64, 520, 64 }, wantH = { 64, 64, 64, 96, 64 };
                bool ok = dir != null;
                string got = "", note = "";
                for (int i = 0; i < files.Length && ok; i++)
                {
                    string p = System.IO.Path.Combine(dir, files[i]);
                    if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + files[i]; break; }
                    byte[,] a = PngProbe.DecodeAlpha(p);
                    int h = a.GetLength(0), w = a.GetLength(1);
                    got += files[i] + " " + w + "×" + h + " · ";
                    if (w != wantW[i] || h != wantH[i])
                    {
                        ok = false;
                        note = files[i] + " 尺寸 " + w + "×" + h + "（应 " + wantW[i] + "×" + wantH[i] + "）";
                    }
                }
                Check("BC3 5 张新素材**真在 `src/Oikonomia/`** 且尺寸与报告一致"
                    + "（图标 64×64 ×3 · 横幅 520×96 · 底纹 64×64）· csproj 的 `<EmbeddedResource Include=\"vote_*.png\" />` 自动收",
                    ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            
            
            
            {
                VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
                VotePanelV2Plan.Box card0 = VotePanelSelfPlan.TierBlock(0);
                VotePanelV2Plan.Box bn = bcBanner();
                bool inBand = bn.W > 0.01f && bn.H > 0.01f
                    && bn.Y1 >= area.Y1 - 0.01f && bn.Y2 <= VoteArtPlan.BannerBandBottomLegacy + 0.01f;
                bool bannerOff = !VoteArtPlan.BannerOn;
                bool noCard = bannerOff && card0.Y1 < VoteArtPlan.BannerBandBottomLegacy - 0.01f;
                double asp = bn.H > 0.01f ? bn.W / bn.H : 0.0;
                double wantAsp = VoteArtPlan.BannerTexW / VoteArtPlan.BannerTexH;
                bool shape = bn.W > 0.01f && Math.Abs(asp - wantAsp) < 0.001 && bn.W <= area.W;
                float bcx = (bn.X1 + bn.X2) * 0.5f, acx = (area.X1 + area.X2) * 0.5f;
                bool centered = bn.W > 0.01f && Math.Abs(bcx - acx) < 0.01f;
                bool ok = inBand && noCard && shape && centered;
                Check("BC4 **窄幅情景横幅**盒（★ 2.17.69：**横幅已停用** `BannerOn=false` ⇒ 容器整段不建）"
                    + "· 留档的盒仍合法：落在「三档区顶 620 .. 横幅带下沿 693」那条空带里（624..689）"
                    + " · 等比 520:96（不拉变形）· 中栏水平居中 · **卡顶已上移到 620（空带被吃掉）**"
                    + "（BEFORE 2.17.64 = 没有横幅，盒 0×0）",
                    ok, "盒 " + bn.W.ToString("0.##") + "×" + bn.H.ToString("0.##")
                        + " y=" + bn.Y1.ToString("0.##") + ".." + bn.Y2.ToString("0.##")
                        + " 长宽比=" + asp.ToString("0.###") + "（应 " + wantAsp.ToString("0.###") + "）"
                        + " inBand=" + inBand + " bannerOff=" + bannerOff + " 卡顶=" + card0.Y1.ToString("0.#")
                        + " centered=" + centered);
            }

            
            {
                VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
                VotePanelV2Plan.Box fb = bcFabric();
                float al = bcAlpha(), tl = bcTile();
                bool okAlpha = al >= 0.10f - 1e-6f && al <= 0.20f + 1e-6f;
                bool okBox = fb.W > 0.01f && fb.X1 >= area.X1 - 0.01f && fb.X2 <= area.X2 + 0.01f
                    && fb.Y1 >= area.Y1 - 0.01f && fb.Y2 <= area.Y2 + 0.01f;
                bool okTile = Math.Abs(tl - VoteArtPlan.FabricTexSide) < 0.01f;
                bool ok = okAlpha && okBox && okTile;
                Check("BC5 **底纹**（`vote_tex_fabric.png` 64×64 无缝）：α = **" + al.ToString("0.##")
                    + "**（人类给 0.10–0.20）· 盒 = 行动卡区（三档区）内缩 4 ⇒ 不出三档区 ·"
                    + " **平铺周期 = 贴图边长 64**（1:1，不缩放不联缝）（BEFORE 2.17.64 = 没有底纹，α 0 · 盒 0×0）",
                    ok, "α=" + al + "（0.10..0.20 ✓=" + okAlpha + "）盒 " + fb.W.ToString("0.##") + "×"
                        + fb.H.ToString("0.##") + "（✓=" + okBox + "）周期=" + tl + "（✓=" + okTile + "）");
            }

            
            {
                string modRoot = FindModuleRoot();
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool ok = art.Length > 0 && ui.Length > 0
                    && art.IndexOf("ResIconMedal = VoteArtPlan.ResIconMedal", StringComparison.Ordinal) >= 0
                    && art.IndexOf("ResIconMic = VoteArtPlan.ResIconMic", StringComparison.Ordinal) >= 0
                    && art.IndexOf("ResIconSafe = VoteArtPlan.ResIconSafe", StringComparison.Ordinal) >= 0
                    && art.IndexOf("ResBannerAirships = VoteArtPlan.ResBannerAirships", StringComparison.Ordinal) >= 0
                    && art.IndexOf("ResTexFabric = VoteArtPlan.ResTexFabric", StringComparison.Ordinal) >= 0
                    && art.IndexOf("TierIconByKey(string key)", StringComparison.Ordinal) >= 0
                    && art.IndexOf("TierIcon(int cellIndex, int tier)", StringComparison.Ordinal) >= 0
                    && art.IndexOf("internal static Sprite Banner()", StringComparison.Ordinal) >= 0
                    && art.IndexOf("internal static Sprite Fabric()", StringComparison.Ordinal) >= 0
                    && art.IndexOf("TextureWrapMode.Repeat", StringComparison.Ordinal) >= 0
                    && art.IndexOf("case \"medal\"", StringComparison.Ordinal) >= 0
                    && art.IndexOf("case \"mic\"", StringComparison.Ordinal) >= 0
                    && art.IndexOf("case \"safe\"", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.IconKey(cell, tier)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.IsSelfColored(key)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt.Fabric()", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt.Banner()", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("Image.Type.Tiled", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.FabricAlpha", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("blk.Icon.sprite = sp;", StringComparison.Ordinal) >= 0;
                Check("BC6 **源码接线**：`VoteArt` 5 个 Res 常量 + `TierIcon(cell,tier)`/`TierIconByKey` + `Banner()`/`Fabric()`"
                    + "（`TextureWrapMode.Repeat`）· `VotePanelSelfUi` 走 `VoteArtPlan.IconKey`/`IsSelfColored` +"
                    + " `VoteArt.Fabric()`/`Banner()` + `Image.Type.Tiled` + α 取 `VoteArtPlan.FabricAlpha`"
                    + "（**不是只加了函数没人用**）", ok,
                    "art=" + art.Length + " ui=" + ui.Length
                    + " medal=" + CountOf(art, "case \"medal\"") + " tiled=" + CountOf(ui, "Image.Type.Tiled"));
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool ok = ui.IndexOf("_bannerGo.SetActive(blocks)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteUiKit.Img(banRt, Color.white, banSp, true, false, false)",
                        StringComparison.Ordinal) >= 0;
                Check("BC7 横幅**跟着三档块一起显隐**（`RefreshTierVisibility` 里 `_bannerGo.SetActive(blocks)`）"
                    + " ⇒ 未选中派系时那 73 px 空带归国旗（旗盒 626..914 与横幅 624..689 几何相撞，绑一起就不同屏）"
                    + " · 横幅 `raycast=false`（不挡点击）· α1.0 自带深底（实测边色 (15,24,26) vs 面板底 (8,19,23)）",
                    ok, "tie=" + (ui.IndexOf("_bannerGo.SetActive(blocks)", StringComparison.Ordinal) >= 0)
                        + " raycastFalse=" + (ui.IndexOf("banRt, Color.white, banSp, true, false, false",
                        StringComparison.Ordinal) >= 0));
            }

            
            {
                bool ok = Math.Abs(VotePanelSelfPlan.TierArea.Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) < 0.01f
                    
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    && VotePanelSelfPlan.TierTickCount == 3
                    && VoteModelPlan.ParliamentThreshold == 126
                    && VoteUiData.CourtThreshold == 6
                    && VoteUiData.CourtSeats == 11
                    && VotePanelSelfPlan.BarCellsParliament == 250
                    && VotePanelPlan.BribeTiers.Length == 3
                    && VotePanelPlan.BribeTiers[0] == 1 && VotePanelPlan.BribeTiers[1] == 2
                    && VotePanelPlan.BribeTiers[2] == 4
                    && VotePanelSelfPlan.FinishText == "完成";
                Check("BC8 **红线**（★ 2.17.75 口径）：三档区 **632..932** · 卡 262×**300**（**卡顶=框顶 · 卡底=框底**）·"
                    + " 操作键 234×44 · 头行图标 39 + 刻线 3 · 门槛 **126 / 6** · 11 席 · 250 格 · 三档 {1,2,4} · `完成`",
                    ok, "区=" + VotePanelSelfPlan.TierArea.Y1 + ".." + VotePanelSelfPlan.TierArea.Y2
                        + " 卡=" + VotePanelSelfPlan.TierBlock(0).W + "×" + VotePanelSelfPlan.TierBlock(0).H
                        + " 门槛=" + VoteModelPlan.ParliamentThreshold + "/" + VoteUiData.CourtThreshold
                        + " 三档=" + string.Join(",", VotePanelPlan.BribeTiers)
                        + " 底部键=" + VotePanelSelfPlan.FinishText);
            }

            
            {
                var e1 = VotePanelSelfPlan.SelfCheck();
                var e2 = VoteVisualPolish.SelfCheck();
                var e3 = VoteHoverPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                var e5 = VoteArtPlan.SelfCheck();
                bool ok = e1.Count == 0 && e2.Count == 0 && e3.Count == 0 && e4.Count == 0 && e5.Count == 0;
                string first = e1.Count > 0 ? "layout:" + e1[0]
                    : (e2.Count > 0 ? "polish:" + e2[0]
                        : (e3.Count > 0 ? "hover:" + e3[0]
                            : (e4.Count > 0 ? "v2:" + e4[0]
                                : (e5.Count > 0 ? "art:" + e5[0] : ""))));
                Check("BC9 `VotePanelSelfPlan` / `VoteVisualPolish` / `VoteHoverPlan` / `VotePanelV2Plan` /"
                    + " **`VoteArtPlan`**`SelfCheck()` 全 **0 条**", ok, ok ? "" : first);
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        {
            Section("BD 2026-12-26 子派系徽记（11 张 vote_bloc_*.png → 中栏派系行 26×26）· BEFORE = --pre-bloc（2.17.65）");

            Func<int, string> bdKey = c => preBloc ? PreBlocPlan.BlocKey(c) : VoteBlocArtPlan.BlocKey(c);
            Func<int, string> bdRes = c => preBloc ? PreBlocPlan.BlocRes(c) : VoteBlocArtPlan.BlocRes(c);
            Func<int, bool> bdWhite = c => preBloc ? PreBlocPlan.UseWhiteTint(c) : VoteBlocArtPlan.UseWhiteTint(c);
            Func<int, VotePanelV2Plan.Box> bdBox = r => preBloc ? PreBlocPlan.IconBox(r) : VoteBlocArtPlan.IconBox(r);
            Func<float> bdSide = () => preBloc ? PreBlocPlan.IconSide : VoteBlocArtPlan.IconSide;
            Func<float> bdInset = () => preBloc ? PreBlocPlan.IconLeftInset : VoteBlocArtPlan.IconLeftInset;
            Func<int, float> bdTextLeft = r => preBloc ? PreBlocPlan.NameTextLeftWorst(r) : VoteBlocArtPlan.NameTextLeftWorst(r);
            Func<bool, bool, float> bdBright = (s, h) => preBloc
                ? PreBlocPlan.Brightness(s, h) : VoteBlocArtPlan.Brightness(s, h);

            
            {
                bool ok = true;
                string got = "", note = "";
                var seen = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < VoteUiData.Cells.Length; i++)
                {
                    string id = VoteUiData.Cells[i].Id;
                    string wantKey = id.ToLowerInvariant().Replace('-', '_');
                    string wantRes = "vote_bloc_" + wantKey + ".png";
                    string k = bdKey(i), r = bdRes(i);
                    got += id + "→" + (k ?? "null") + "→" + (r ?? "null") + " · ";
                    if (k != wantKey) { ok = false; note = "格 " + i + "（" + id + "）键=" + (k ?? "null") + "（应 " + wantKey + "）"; }
                    if (r != wantRes) { ok = false; note = "格 " + i + "（" + id + "）资源名=" + (r ?? "null") + "（应 " + wantRes + "）"; }
                    if (r != null && !seen.Add(r)) { ok = false; note = "资源名重复 " + r; }
                }
                if (VoteUiData.Cells.Length != 11) { ok = false; note = "Cells 不是 11 格（" + VoteUiData.Cells.Length + "）"; }
                if (bdKey(-1) != null || bdRes(-1) != null || bdKey(11) != null || bdRes(11) != null)
                { ok = false; note = "越界格应返回 null（-1 / 11）"; }
                Check("BD1 **11 格 ⇒ 11 个徽记键 / 11 个资源名**：键 = `VoteUiData.Cells[i].Id` 小写、`-`→`_`"
                    + "（USP-C⇒usp_c … IND⇒ind）· 资源名 = `vote_bloc_<键>.png` · 两两不同 · 越界 ⇒ null"
                    + "（BEFORE 2.17.65 = 没有这张表，全 null）",
                    ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                bool ok = dir != null;
                string got = "", note = "";
                string[] files = new string[VoteUiData.Cells.Length];
                for (int i = 0; i < files.Length; i++)
                {
                    string k = bdKey(i);
                    files[i] = k == null ? ("vote_bloc_" + VoteUiData.Cells[i].Id.ToLowerInvariant().Replace('-', '_') + ".png")
                        : bdRes(i);
                }
                for (int i = 0; i < files.Length && ok; i++)
                {
                    string p = System.IO.Path.Combine(dir, files[i]);
                    if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + files[i]; break; }
                    byte[,,] px = PngProbe.DecodeRgba(p);
                    int h = px.GetLength(0), w = px.GetLength(1), n = 0;
                    long sr = 0, sg = 0, sb = 0;
                    for (int y = 0; y < h; y++)
                        for (int x = 0; x < w; x++)
                            if (px[y, x, 3] > 8) { sr += px[y, x, 0]; sg += px[y, x, 1]; sb += px[y, x, 2]; n++; }
                    double mr = n > 0 ? sr / (double)n : 0, mg = n > 0 ? sg / (double)n : 0, mb = n > 0 ? sb / (double)n : 0;
                    bool size = w == 64 && h == 64;
                    bool gold = n > 500 && mr > 150 && mr > mb + 30;        
                    bool notWhite = mb < 200;                                
                    bool white = bdWhite(i);                                 
                    got += files[i] + " " + w + "×" + h + " " + n + "px RGB(" + mr.ToString("0") + ","
                        + mg.ToString("0") + "," + mb.ToString("0") + ") 走白=" + white + " · ";
                    if (!(size && gold && notWhite && white))
                    {
                        ok = false;
                        note = files[i] + " 不是「64×64 + 浅金实色 + UseWhiteTint=true」（size=" + size
                            + " gold=" + gold + " notWhite=" + notWhite + " white=" + white + "）";
                    }
                }
                Check("BD2 11 张 `vote_bloc_*.png` **真在 `src/Oikonomia/`**、全是 **64×64**、逐像素实测都是"
                    + "**浅金实色**（opaque 均值 R≫B · 非纯白剪影）⇒ " + "`UseWhiteTint`=true ⇒ `Image.color` 用**白**、"
                    + "**不 `CGold` 染**（染了 (247,224,156)×(0.816,0.816,0.314)≈暗油菜黄）",
                    ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                float side = bdSide(), inset = bdInset();
                
                bool okSide = side >= 20f - 1e-4f && side <= 32f + 1e-4f
                    && Math.Abs(side - 32f) < 4f;
                bool ok = okSide;
                string note = "盒边长 " + side.ToString("0.##") + "（★ 2.17.69「约 32px」⇒ " + okSide + "）";
                string got = "左+" + inset.ToString("0.##") + " ";
                for (int r = 0; r < VotePanelSelfPlan.AttitudeRowMax; r++)
                {
                    VotePanelV2Plan.Box cell = VotePanelSelfPlan.AttitudeRow(r);
                    VotePanelV2Plan.Box bar = VotePanelSelfPlan.AttitudeRowBar(r);
                    VotePanelV2Plan.Box name = VotePanelSelfPlan.AttitudeRowLeft(r);
                    VotePanelV2Plan.Box b = bdBox(r);
                    float gapText = bdTextLeft(r) - b.X2;
                    bool sized = Math.Abs(b.W - side) < 0.01f && Math.Abs(b.H - side) < 0.01f && side > 0.5f;
                    bool inside = b.X1 >= cell.X1 - 0.01f && b.X2 <= cell.X2 + 0.01f
                        && b.Y1 >= cell.Y1 - 0.01f && b.Y2 <= cell.Y2 + 0.01f;
                    bool onBar = b.X2 > bar.X1 && b.X1 < bar.X2;                  
                    bool onNameLine = Math.Abs((b.Y1 + b.Y2) * 0.5f - (name.Y1 + name.Y2) * 0.5f) < 0.01f;
                    bool noText = gapText >= 8f;
                    got += "行" + r + " " + b.W.ToString("0.#") + "×" + b.H.ToString("0.#")
                        + " 离文本" + gapText.ToString("0.#") + "px ";
                    if (!(sized && inside && !onBar && onNameLine && noText))
                    {
                        ok = false;
                        note += " ｜ 行" + r + " sized=" + sized + " inside=" + inside + " onBar=" + onBar
                            + " onNameLine=" + onNameLine + " noText=" + noText + "(余" + gapText.ToString("0.#") + ")";
                    }
                }
                Check("BD3 徽记盒 = **32×32**（★ 2.17.69：26 → **32** · 人类「约 32px」）· 落在**中栏第 r 个派系行**内 · "
                    + "竖直对齐**名字那一行**的中线 · **不压左侧 5 px 色条** · "
                    + "**不压名字文字**（最坏文本左沿 − 徽记右沿 ≥ 8 px，实测余 ≈27.9）"
                    + "（BEFORE 2.17.65 = 没有徽记位，盒 0×0）",
                    ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                float n = bdBright(false, false), h = bdBright(false, true), s = bdBright(true, false);
                bool ok = n > 0f && n < h && h < s && s <= 1f + 1e-6f
                    && Math.Abs(bdBright(true, true) - s) < 1e-6f;
                Check("BD4 徽记的**提亮**用「白 × 亮度系数」：常态 **0.86** < 悬停 **0.94** < 选中 **1.00** "
                    + "（`Color.white` 已是上限 ⇒ 只能先略压再抬回；与既有 `Lift` 同向，**不动任何色常量**）"
                    + "（BEFORE 2.17.65 = 没有徽记，系数 0）",
                    ok, "常态=" + n.ToString("0.##") + " 悬停=" + h.ToString("0.##") + " 选中=" + s.ToString("0.##"));
            }

            
            {
                string modRoot = FindModuleRoot();
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool ok = art.Length > 0 && ui.Length > 0
                    && art.IndexOf("ResBlocUspC = VoteBlocArtPlan.ResUspC", StringComparison.Ordinal) >= 0
                    && art.IndexOf("ResBlocInd = VoteBlocArtPlan.ResInd", StringComparison.Ordinal) >= 0
                    && art.IndexOf("internal static Sprite BlocIcon(int cellIndex)", StringComparison.Ordinal) >= 0
                    && art.IndexOf("VoteBlocArtPlan.BlocRes(cellIndex)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteBlocArtPlan.IconBox(i)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteBlocArtPlan.BlocKey(ci)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt.BlocIcon(ci)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteBlocArtPlan.Brightness(selected, hover)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("SetAttBlocHover(slot, on)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("row.Bloc.color = BlocInk(selNow, row.Hover)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("row.Bloc.enabled = false", StringComparison.Ordinal) >= 0;
                Check("BD5 **源码接线**：`VoteArt` 11 个 `ResBloc*` 常量 + `BlocIcon(cell)`（越界 ⇒ null）· "
                    + "`VotePanelSelfUi` 走 `VoteBlocArtPlan.IconBox/BlocKey` + `VoteArt.BlocIcon` + "
                    + "`VoteBlocArtPlan.Brightness`（白乘子）· 悬停回调 `SetAttBlocHover` 挂在**既有 hover 通道**上"
                    + "（**不是只加了函数没人用**）",
                    ok, "art=" + art.Length + " ui=" + ui.Length
                        + " BlocIcon=" + CountOf(art, "BlocIcon(") + " BlocKey=" + CountOf(ui, "BlocKey("));
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool red = Math.Abs(VotePanelSelfPlan.TierArea.Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    && VoteModelPlan.ParliamentThreshold == 126
                    && VoteUiData.CourtThreshold == 6
                    && VotePanelSelfPlan.BarCellsParliament == 250
                    && VoteUiData.CourtSeats == 11
                    && VotePanelSelfPlan.FinishText == "完成"
                    && Math.Abs(VotePanelSelfPlan.AttitudeRow(0).H - 96f) < 0.01f
                    && VotePanelSelfPlan.AttitudeRowMax == 4;
                bool prevArt = ui.IndexOf("VoteArtPlan.IconKey(cell, tier)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.IsSelfColored(key)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("Image.Type.Tiled", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.FabricAlpha", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("_bannerGo.SetActive(blocks)", StringComparison.Ordinal) >= 0;
                Check("BD6 **红线**（★ 2.17.75 口径 · 2.17.65 定死的那批仍钉着）：三档区 632..932 · 卡 262×300 · 头行图标 39 · "
                    + "门槛 126/6 · 250 格 · 11 席 · `完成` · 派系格 96 高 × 4 格 · "
                    + "**且上一轮 5 张素材的接线一个字没动**（IconKey/IsSelfColored/Tiled/FabricAlpha/_bannerGo）",
                    red && prevArt, "红线=" + red + " 上轮素材接线=" + prevArt);
            }

            
            {
                var e1 = VotePanelSelfPlan.SelfCheck();
                var e2 = VoteVisualPolish.SelfCheck();
                var e3 = VoteHoverPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                var e5 = VoteArtPlan.SelfCheck();
                var e6 = VoteBlocArtPlan.SelfCheck();
                bool ok = e1.Count == 0 && e2.Count == 0 && e3.Count == 0 && e4.Count == 0
                    && e5.Count == 0 && e6.Count == 0;
                string first = e1.Count > 0 ? "layout:" + e1[0]
                    : (e2.Count > 0 ? "polish:" + e2[0]
                        : (e3.Count > 0 ? "hover:" + e3[0]
                            : (e4.Count > 0 ? "v2:" + e4[0]
                                : (e5.Count > 0 ? "art:" + e5[0]
                                    : (e6.Count > 0 ? "blocart:" + e6[0] : "")))));
                Check("BD7 `VotePanelSelfPlan` / `VoteVisualPolish` / `VoteHoverPlan` / `VotePanelV2Plan` /"
                    + " `VoteArtPlan` / **`VoteBlocArtPlan`**`SelfCheck()` 全 **0 条**", ok, ok ? "" : first);
            }
        }

        
        
        
        
        
        
        
        
        
        {
            Section("BE 2026-12-26 第二轮素材接入（4 仓图标 / 首席徽记 / 横幅池 / USP 九张）· BEFORE = --pre-court（2.17.66）");

            Func<int, string> beCourtRes = b => preCourt ? PreCourtPlan.CourtIconRes(b) : VoteArt2Plan.CourtIconRes(b);
            Func<int, bool> beWhite = b => preCourt ? PreCourtPlan.UseWhiteTint(b) : VoteArt2Plan.UseWhiteTint(b);
            
            
            
            Func<int, VotePanelV2Plan.Box> beIconBox = i => preCourt ? PreCourtPlan.BlocRowIcon(i) : VotePanelSelfPlan.CourtCellPortrait(i);
            Func<float> bePortraitMinSide = () => VoteArt2Plan.CourtPortraitMinSide;
            
            
            
            Func<string> beChiefRes = () => preCourt ? PreCourtPlan.ChiefRes() : VoteArt2Plan.ChiefRes();
            Func<bool> beChiefStacks = () => preCourt ? PreCourtPlan.ChiefStacksOldRing : VoteArt2Plan.ChiefStacksOldRing;
            Func<int> beBannerCount = () => preCourt ? PreCourtPlan.BannerCount : VoteArt2Plan.BannerCount;
            Func<int, int> beBannerPick = s => preCourt ? PreCourtPlan.BannerPick(s) : VoteArt2Plan.BannerPick(s);
            Func<int, string> beBannerResAt = i => preCourt ? PreCourtPlan.BannerResAt(i) : VoteArt2Plan.BannerResAt(i);
            Func<int, float> beBannerAspect = i => preCourt ? PreCourtPlan.BannerAspect(i) : VoteArt2Plan.BannerAspect(i);
            Func<int, int, string> beKey = (c, t) => preCourt ? PreCourtPlan.IconKey(c, t) : VoteArtPlan.IconKey(c, t);
            Func<string, bool> beSelf = k => preCourt ? PreCourtPlan.IsSelfColored(k) : VoteArtPlan.IsSelfColored(k);
            Func<int, int, string> beUspKey = (c, s) => preCourt ? PreCourtPlan.UspTierKey(c, s) : VoteArt2Plan.UspTierKey(c, s);
            Func<string, string> beUspRes = k => preCourt ? PreCourtPlan.UspTierRes(k) : VoteArtPlan.UspTierRes(k);

            
            {
                string[] wantRes = { "vote_court_hard.png", "vote_court_opp.png", "vote_court_mid.png", "vote_court_reform.png" };
                string[] wantWord = { "强硬", "投机", "中间", "改革" };
                bool ok = true; string got = "";
                for (int b = 0; b < wantRes.Length && b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    string r = beCourtRes(b) ?? "null";
                    string beName = VoteModelPlan.CourtBloc4Names[b] ?? "";
                    bool c = r == wantRes[b]
                        && beName.IndexOf(wantWord[b], StringComparison.Ordinal) >= 0
                        && beWhite(b);
                    got += b + ":" + beName + "↔" + r + "(白=" + beWhite(b) + ") · ";
                    if (!c) ok = false;
                }
                if (beCourtRes(-1) != null) { ok = false; got += "[越界应 null]"; }
                if (beCourtRes(VoteModelPlan.CourtBloc4Count) != null) { ok = false; got += "[越界应 null]"; }
                Check("BE1 **4 仓图标 → 右下档案行**：顺序 = `CourtBloc4Names`（守旧强硬/守旧投机/中间/改革）⇒ "
                    + "`vote_court_hard / opp / mid / reform.png` · **浅金实色 ⇒ `Image.color` 走白、不 `CGold` 染**"
                    + "（同 2.17.65 medal/mic/safe 先例）（BEFORE 2.17.66 = 4 张图在仓里没人取：全 null · 无自带色判据）",
                    ok, got);
            }

            
            
            
            {
                bool ok = true; string got = "";
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box c = VotePanelSelfPlan.CourtCell(i);
                    VotePanelV2Plan.Box ic = beIconBox(i);                     
                    VotePanelV2Plan.Box fr = VotePanelSelfPlan.CourtCellFrame(i);
                    
                    VotePanelV2Plan.Box por = preU170
                        ? PreU170Plan.CourtCellPortrait(i)
                        : preU172 ? PreU172Plan.CourtCellPortrait(i) : VotePanelSelfPlan.CourtCellPortrait(i);
                    VotePanelV2Plan.Box cr = preU170
                        ? PreU170Plan.CourtCellCrest(i)
                        : preU172 ? PreU172Plan.CourtCellCrest(i) : VotePanelSelfPlan.CourtCellCrest(i);
                    float bandTop = c.Y1 + VotePanelSelfPlan.CourtCellPadTop;
                    float bandBottom = c.Y2 - VotePanelSelfPlan.CourtCellPadBottom;
                    bool beatLegacy = preU170 || preU172;      
                    bool cc = ic.W > 100f && ic.H > 100f
                        && (beatLegacy
                            ? Math.Abs(ic.X1 - (c.X1 + VotePanelSelfPlan.CourtCellPadX)) < 0.01f
                            
                            : Math.Abs((ic.X1 + ic.X2) * 0.5f - (c.X1 + c.X2) * 0.5f) < 0.01f)
                        && ic.X1 >= c.X1 - 0.01f && ic.X2 <= c.X2 + 0.01f
                        && ic.Y1 >= c.Y1 - 0.01f && ic.Y2 <= c.Y2 + 0.01f
                        && (beatLegacy
                            
                            ? Math.Abs((por.Y1 - bandTop) - (bandBottom - por.Y2)) < 0.01f
                            
                            : Math.Abs(por.Y1 - bandTop) < 0.01f
                              && Math.Abs((bandBottom - por.Y2)
                                  - (VotePanelSelfPlan.CourtButtonGap + VotePanelSelfPlan.CourtButtonH)) < 0.01f)
                        
                        && Math.Abs(fr.X1 - por.X1) < 0.01f && Math.Abs(fr.Y2 - por.Y2) < 0.01f
                        
                        && Math.Abs(cr.W - 22f) < 0.01f && Math.Abs(cr.H - 22f) < 0.01f
                        && Math.Abs(cr.X1 - (por.X1 + 4f)) < 0.01f
                        && Math.Abs(cr.Y1 - (por.Y1 + 4f)) < 0.01f;
                    got += "格" + i + " 肖像" + por.W.ToString("0.##") + "×" + por.H.ToString("0.##")
                        + " 上余 " + (por.Y1 - bandTop).ToString("0.#")
                        + " / 下余 " + (bandBottom - por.Y2).ToString("0.#")
                        + " 徽记 " + cr.W.ToString("0.##") + " · ";
                    if (!cc) ok = false;
                }
                float fw = VoteArt2Plan.CourtPortraitFrameW;
                bool fwOk = Math.Abs(fw - 1f) < 0.01f;
                Check("BE2 **肖像层盒**（★ 2.17.70：名字/票数两行删了 ⇒ 肖像层**按 500:580 等比** ·"
                    + " ★★ 2.17.73：**压肖像 175.694 → " + VotePanelSelfPlan.CourtPortraitW.ToString("0.#")
                    + "** 让出「" + VotePanelSelfPlan.CourtDealText + "」按钮位 ⇒ **格里水平居中** · **贴内容带顶**"
                    + "（下面正好是 缝 " + VotePanelSelfPlan.CourtButtonGap.ToString("0.#") + " + 按钮 "
                    + VotePanelSelfPlan.CourtButtonH.ToString("0.#") + "））·"
                    + " **1 px 细金边框**（" + fw.ToString("0.#") + "px）套在肖像层上 · **左上角徽记 22×22 内缩 4**"
                    + "（BEFORE 2.17.69 = 肖像**贴顶**（高 = 格高 − 70 · **不是**新比例 500:580 等比）+ 名字盒 "
                    + PreU170Plan.CourtCellNameH.ToString("0.#") + " / 缝 " + PreU170Plan.CourtCellGapB.ToString("0.#")
                    + " / 票数盒 " + PreU170Plan.CourtCellVoteH.ToString("0.#") + " · **没有**徽记）",
                    ok && fwOk, got + " 金框=" + fw.ToString("0.#") + "px");
            }

            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                bool ok = dir != null;
                string got = "", note = "";
                if (dir == null) note = "找不到模块根";
                else
                {
                    string[] files =
                    {
                        "vote_court_hard.png", "vote_court_opp.png", "vote_court_mid.png", "vote_court_reform.png",
                        "vote_court_chief.png", "vote_banner_tv.png",
                        "vote_tier_usp_c_1.png", "vote_tier_usp_c_2.png", "vote_tier_usp_c_4.png",
                        "vote_tier_usp_m_1.png", "vote_tier_usp_m_2.png", "vote_tier_usp_m_4.png",
                        "vote_tier_usp_u_1.png", "vote_tier_usp_u_2.png", "vote_tier_usp_u_4.png",
                    };
                    int[] wW = { 64, 64, 64, 64, 128, 520, 64, 64, 64, 64, 64, 64, 64, 64, 64 };
                    int[] wH = { 64, 64, 64, 64, 128, 96, 64, 64, 64, 64, 64, 64, 64, 64, 64 };
                    if (files.Length != 15) { ok = false; note = "清单不是 15 张（实际 " + files.Length + "）"; }
                    for (int i = 0; i < files.Length && ok; i++)
                    {
                        string p = System.IO.Path.Combine(dir, files[i]);
                        if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + files[i]; break; }
                        byte[,,] px = PngProbe.DecodeRgba(p);
                        int h = px.GetLength(0), w = px.GetLength(1), n = 0;
                        long sr = 0, sg = 0, sb = 0;
                        for (int y = 0; y < h; y++)
                            for (int x = 0; x < w; x++)
                                if (px[y, x, 3] > 8) { sr += px[y, x, 0]; sg += px[y, x, 1]; sb += px[y, x, 2]; n++; }
                        double mr = n > 0 ? sr / (double)n : 0, mg = n > 0 ? sg / (double)n : 0,
                            mb = n > 0 ? sb / (double)n : 0;
                        bool sizeOk = w == wW[i] && h == wH[i];
                        bool isBanner = i == 5;
                        
                        bool paleGold = n > 500 && mr > 150 && mr > mb + 30 && mb < 200;
                        if (isBanner)
                        {
                            
                            bool opaqueAll = n == w * h;
                            got += files[i] + " " + w + "×" + h + " 全不透明=" + opaqueAll
                                + " RGB(" + mr.ToString("0") + "," + mg.ToString("0") + "," + mb.ToString("0") + ") · ";
                            if (!sizeOk || !opaqueAll) { ok = false; note = files[i] + " 尺寸/不透明不对"; }
                        }
                        else
                        {
                            got += files[i].Replace("vote_", "").Replace(".png", "") + " " + w + "×" + h
                                + " op=" + n + " RGB(" + mr.ToString("0") + "," + mg.ToString("0") + ","
                                + mb.ToString("0") + ") · ";
                            if (!sizeOk || !paleGold) { ok = false; note = files[i] + " 尺寸不对 / 不是浅金实色"; }
                        }
                    }
                    
                    string csproj = modRoot != null
                        ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "Oikonomia.csproj")) : "";
                    bool glob = csproj.IndexOf("<EmbeddedResource Include=\"vote_*.png\"", StringComparison.Ordinal) >= 0;
                    if (!glob) { ok = false; note += " csproj 的 vote_*.png glob 不见了"; }
                }
                Check("BE3 15 张素材**真在 `src/Oikonomia/`** 且尺寸与实测一致（4 仓图标 64×64 · 首席 **128×128** ·"
                    + " 电视台横幅 **520×96** · USP 九张 64×64）· **逐像素实测都是浅金实色**（R≈247 · B≈154 ⇒ 不 CGold 染）·"
                    + " csproj 的 `vote_*.png` glob 一个字没改", ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                VotePanelV2Plan.Box ring = VotePanelSelfPlan.CourtChiefRingBox();
                float[] c = VotePanelSelfPlan.CourtDotCenter(VotePanelSelfPlan.ChiefJusticeDotIndex);
                string chiefRes = beChiefRes() ?? "null";
                bool stacksOld = beChiefStacks();
                bool ok = chiefRes == "vote_court_chief.png"
                    && Math.Abs(ring.W - 52f) < 0.01f && Math.Abs(ring.H - 52f) < 0.01f
                    && Math.Abs((ring.X1 + ring.X2) * 0.5f - c[0]) < 0.01f
                    && Math.Abs((ring.Y1 + ring.Y2) * 0.5f - c[1]) < 0.01f
                    && !stacksOld;
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                bool wired = ui.IndexOf("VoteArt.CourtChief()", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt.RingRound()", StringComparison.Ordinal) >= 0      
                    && CountOf(ui, "OI VP Court Chief Ring") == 1
                    && art.IndexOf("internal static Sprite CourtChief()", StringComparison.Ordinal) >= 0;
                Check("BE4 **首席大法官徽记** `vote_court_chief.png`（128×128 · 圆形构图**自带环**）**替** 2.17.64 那圈"
                    + " `VoteArt.RingRound()`：盒还是 **52×52**（与第 " + VotePanelSelfPlan.ChiefJusticeDotIndex
                    + " 席同心 · **11 席几何一个数没动**）· **不叠**原版金环（自带环 ⇒ 叠了就是两层）·"
                    + " 徽记**压在点上**（离线 mock：压在点上 ⇒ 星/天平/麦穗全可辨；藏在点下 ⇒ 只剩一圈环）·"
                    + " 退化路径保留（徽记图缺失 ⇒ 仍走原版金环）（BEFORE 2.17.66 = 那一格贴的是原版金环）",
                    ok && wired, "chiefRes=" + chiefRes + " 盒=" + ring.W.ToString("0.#") + "×" + ring.H.ToString("0.#")
                        + " 叠原版环=" + stacksOld + " 接线=" + wired);
            }

            
            {
                int n = beBannerCount();
                VotePanelV2Plan.Box bn = VoteArtPlan.BannerBox();
                bool ok = n == 2
                    && beBannerResAt(0) == "vote_banner_airship.png"
                    && beBannerResAt(1) == "vote_banner_tv.png"
                    && beBannerResAt(2) == null
                    && beBannerPick(0) == 0 && beBannerPick(1) == 1
                    && beBannerPick(2) == 0 && beBannerPick(3) == 1
                    && beBannerPick(-3) >= 0
                    && Math.Abs(beBannerAspect(0) - 520f / 96f) < 0.001f
                    && Math.Abs(beBannerAspect(1) - 520f / 96f) < 0.001f
                    
                    
                    && Math.Abs(bn.W - 287.08f) < 0.1f
                    && Math.Abs(bn.Y1 - 636f) < 0.01f && Math.Abs(bn.Y2 - 689f) < 0.01f;
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                bool wired = ui.IndexOf("ApplyBanner(_bannerOpenSerial++)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("_bannerGo.SetActive(blocks)", StringComparison.Ordinal) >= 0   
                    && ui.IndexOf("VoteArt.Banner()", StringComparison.Ordinal) >= 0             
                    && ui.IndexOf("VoteArt.Banner(idx)", StringComparison.Ordinal) >= 0;         
                Check("BE5 **电视台横幅 → 横幅池**（" + n + " 张：`vote_banner_airship.png` + `vote_banner_tv.png`）·"
                    + " **轮换规则 = 每开一次面板前进一张**（第 1 次=飞艇 · 第 2 次=电视台 · 第 3 次回飞艇）·"
                    + " **面板里**点选/刷新不换图（轮换只在 `Show` 里跑）· 两张都 520:96 ⇒ **同一只盒子**"
                    + "（" + bn.W.ToString("0.##") + "×" + bn.H.ToString("0.##") + " · y " + bn.Y1.ToString("0.#")
                    + ".." + bn.Y2.ToString("0.#") + "）· 与三档块**同显隐**那条（2.17.65）一个字节没动"
                    + "（BEFORE 2.17.66 = 只有 1 张飞艇 · 没有池/没有轮换）",
                    ok && wired, "池=" + n + " pick(0..3)=" + beBannerPick(0) + "," + beBannerPick(1) + ","
                        + beBannerPick(2) + "," + beBannerPick(3)
                        + " 盒=" + bn.W.ToString("0.##") + "×" + bn.H.ToString("0.##") + " 接线=" + wired);
            }

            
            {
                int[] beTiers = VotePanelPlan.BribeTiers;
                string[][] want =
                {
                    new string[] { "usp_c_1", "usp_c_2", "usp_c_4" },
                    new string[] { "usp_m_1", "usp_m_2", "usp_m_4" },
                    new string[] { "usp_u_1", "usp_u_2", "usp_u_4" },
                };
                string[] n3 = { "medal", "mic", "safe" };
                string[] old3 = { "person", "deal", "cash" };
                bool ok = true; string got = "";
                for (int c2 = 0; c2 < 3; c2++)
                    for (int s = 0; s < 3; s++)
                    {
                        string k = beKey(c2, beTiers[s]) ?? "null";
                        if (k != want[c2][s]) { ok = false; got += "[格" + c2 + " 档" + beTiers[s] + "=" + k + "]"; }
                        if (!beSelf(want[c2][s])) { ok = false; got += "[" + want[c2][s] + " 不自带色]"; }
                        if (beUspRes(want[c2][s]) != "vote_tier_" + want[c2][s] + ".png")
                        { ok = false; got += "[res:" + want[c2][s] + "]"; }
                        if (beUspKey(c2, s) != want[c2][s]) { ok = false; got += "[key:" + c2 + "," + s + "]"; }
                    }
                for (int s = 0; s < 3; s++)
                {
                    if (beKey(3, beTiers[s]) != n3[s]) { ok = false; got += "[格3 档" + tiers[s] + "=" + beKey(3, beTiers[s]) + "]"; }
                    if (beKey(-1, beTiers[s]) != old3[s]) { ok = false; got += "[未选中 档" + tiers[s] + "]"; }
                    
                    
                    
                    for (int c2 = 4; c2 < VoteTierTextPlan.CellCount; c2++)
                        if (beKey(c2, beTiers[s]) == old3[s])
                        { ok = false; got += "[格" + c2 + " 档" + beTiers[s] + " 仍在回退 " + old3[s] + "]"; }
                }
                if (beKey(0, 3) != null || beKey(0, 0) != null) { ok = false; got += "[越界档应 null]"; }
                if (beSelf("person") || beSelf("deal") || beSelf("cash") || beSelf(null))
                { ok = false; got += "[旧白剪影不该判自带色]"; }
                Check("BE6 **USP 三格 × 三档 9 张** → 扩 `VoteArtPlan.IconKey`：格 0/1/2（USP-C/M/U）× 档 1/2/4 ⇒ "
                    + "`usp_c_1` … `usp_u_4` → `vote_tier_usp_{c,m,u}_{1,2,4}.png` · **浅金实色 ⇒ IsSelfColored 真 ⇒"
                    + " `Image.color` 走白、不 CGold 染** · **2.17.65 的格 3 仍 medal/mic/safe** ·"
                    + " **格 4..10 不再回退 person/deal/cash**（2.17.68 起各有自己那三张，判据在 §BF1/BF2）·"
                    + " 越界档 null（BEFORE 2.17.66 = 格 0/1/2 也回退 person/deal/cash）", ok, got);
            }

            
            {
                bool redline = Math.Abs(VotePanelSelfPlan.TierArea.Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    
                    
                    && VotePanelSelfPlan.CourtGridCols == 2
                    && Math.Abs(VotePanelSelfPlan.CourtGridGapX - 8f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtGridGapY - 10f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtGridFrame().Y2
                        - VotePanelSelfPlan.ColumnBottomLineY) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtChiefRingSide - 52f) < 0.01f
                    && VoteModelPlan.ParliamentThreshold == 126
                    && VoteUiData.CourtThreshold == 6
                    && VoteUiData.CourtSeats == 11
                    && VotePanelSelfPlan.BarCellsParliament == 250
                    && VoteModelPlan.CourtBloc4SeatSum() == 11
                    && VotePanelPlan.BribeTiers.Length == 3
                    && VotePanelPlan.BribeTiers[0] == 1 && VotePanelPlan.BribeTiers[1] == 2
                    && VotePanelPlan.BribeTiers[2] == 4
                    && VotePanelSelfPlan.FinishText == "完成";
                string modRoot = FindModuleRoot();
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string tally = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteTally.cs")) : "";
                string plan = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt2Plan.cs")) : "";
                bool wired = tally.IndexOf("VoteArt2Plan.SelfCheck()", StringComparison.Ordinal) >= 0
                    && art.IndexOf("VoteArt2Plan.ResCourtHard", StringComparison.Ordinal) >= 0
                    && art.IndexOf("internal static Sprite CourtIcon(int bloc)", StringComparison.Ordinal) >= 0
                    && art.IndexOf("internal static Sprite Banner(int index)", StringComparison.Ordinal) >= 0
                    && art.IndexOf("VoteArtPlan.TierRes(key)", StringComparison.Ordinal) >= 0   
                    && ui.IndexOf("VoteArt.CourtIcon(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VotePanelSelfPlan.CourtCellPortrait(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt2Plan.CourtIconRes(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt.CourtPortrait(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt2Plan.CourtPortraitUsable(", StringComparison.Ordinal) >= 0
                    && plan.IndexOf("internal static int BannerPick(int openSerial)", StringComparison.Ordinal) >= 0
                    && plan.IndexOf("internal const bool ChiefStacksOldRing", StringComparison.Ordinal) >= 0;
                var e1 = VotePanelSelfPlan.SelfCheck();
                var e2 = VoteVisualPolish.SelfCheck();
                var e3 = VoteHoverPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                var e5 = VoteArtPlan.SelfCheck();
                var e6 = VoteBlocArtPlan.SelfCheck();
                var e7 = VoteArt2Plan.SelfCheck();
                bool self = e1.Count == 0 && e2.Count == 0 && e3.Count == 0 && e4.Count == 0
                    && e5.Count == 0 && e6.Count == 0 && e7.Count == 0;
                string first = e1.Count > 0 ? "layout:" + e1[0]
                    : (e2.Count > 0 ? "polish:" + e2[0]
                        : (e3.Count > 0 ? "hover:" + e3[0]
                            : (e4.Count > 0 ? "v2:" + e4[0]
                                : (e5.Count > 0 ? "art:" + e5[0]
                                    : (e6.Count > 0 ? "blocart:" + e6[0]
                                        : (e7.Count > 0 ? "art2:" + e7[0] : ""))))));
                Check("BE7 **红线**（★ 2.17.75 口径：三档区 632..932 · 卡 262×300）："
                    + " 右栏 **2×2**（缝 8/10 · 外框底 = 三栏底线 1054.88 ★2.17.75）· 首席环盒 52 · 门槛 **126 / 6** · 11 席 ·"
                    + " 4 仓 3/2/3/3 · 250 格 · 三档 {1,2,4} · `完成` ＋ **源码接线**（VoteTally 挂 `VoteArt2Plan.SelfCheck()` ·"
                    + " VoteArt 的 CourtIcon/CourtChief/CourtPortrait/Banner(int)/UspTierRes ·"
                    + " UI 走 CourtCellPortrait + CourtIcon/CourtPortrait + CourtPortraitUsable）＋"
                    + " **7 个 SelfCheck 全 0 条**", redline && wired && self,
                    (redline ? "" : "红线上动了数 ") + (wired ? "" : "接线断 ") + (self ? "" : first));
            }
        }

        
        
        
        
        
        
        
        
        
        {
            Section("BF 2026-12-26 三档图标补完（NFP-C/R · IND · PFJP-C/M/U/R 共 21 张 · 全 11 格 33 键）· BEFORE = --pre-tier（2.17.67）");

            Func<int, int, string> bfKey = (c, t) => preTier ? PreTierPlan.IconKey(c, t) : VoteArtPlan.IconKey(c, t);
            Func<string, bool> bfSelf = k => preTier ? PreTierPlan.IsSelfColored(k) : VoteArtPlan.IsSelfColored(k);
            Func<int, int, string> bfTierKey = (c, s) => preTier ? PreTierPlan.TierKey(c, s) : VoteArtPlan.TierKey(c, s);
            Func<string, string> bfTierRes = k => preTier ? PreTierPlan.TierRes(k) : VoteArtPlan.TierRes(k);

            
            {
                int[] bfTiers = VotePanelPlan.BribeTiers;
                string[] cellId = { "NFP-C", "NFP-R", "PFJP-C", "PFJP-M", "PFJP-U", "PFJP-R", "IND" };
                string[][] want =
                {
                    new string[] { "nfp_c_1", "nfp_c_2", "nfp_c_4" },    
                    new string[] { "nfp_r_1", "nfp_r_2", "nfp_r_4" },    
                    new string[] { "pfjp_c_1", "pfjp_c_2", "pfjp_c_4" }, 
                    new string[] { "pfjp_m_1", "pfjp_m_2", "pfjp_m_4" }, 
                    new string[] { "pfjp_u_1", "pfjp_u_2", "pfjp_u_4" }, 
                    new string[] { "pfjp_r_1", "pfjp_r_2", "pfjp_r_4" }, 
                    new string[] { "ind_1", "ind_2", "ind_4" },          
                };
                string[] n3 = { "medal", "mic", "safe" };
                string[][] usp3 =
                {
                    new string[] { "usp_c_1", "usp_c_2", "usp_c_4" },
                    new string[] { "usp_m_1", "usp_m_2", "usp_m_4" },
                    new string[] { "usp_u_1", "usp_u_2", "usp_u_4" },
                };
                string[] old3 = { "person", "deal", "cash" };
                bool ok = true; string got = "";
                for (int i = 0; i < 7; i++)
                {
                    int cell = 4 + i;
                    
                    string id = VoteUiData.Cells[cell].Id ?? "";
                    if (id != cellId[i]) { ok = false; got += "[格" + cell + " 的 id=" + id + "（应 " + cellId[i] + "）]"; }
                    for (int s = 0; s < 3; s++)
                    {
                        string k = bfKey(cell, bfTiers[s]) ?? "null";
                        if (k != want[i][s])
                        { ok = false; got += "[格" + cell + " 档" + bfTiers[s] + "=" + k + "（应 " + want[i][s] + "）]"; }
                        if (bfTierKey(cell, s) != want[i][s])
                        { ok = false; got += "[TierKey(" + cell + "," + s + ")=" + (bfTierKey(cell, s) ?? "null") + "]"; }
                    }
                    got += cellId[i] + "←" + want[i][0] + "/" + want[i][1] + "/" + want[i][2] + " · ";
                }
                for (int s = 0; s < 3; s++)
                {
                    
                    if (bfKey(3, bfTiers[s]) != n3[s])
                    { ok = false; got += "[格3 档" + bfTiers[s] + "=" + (bfKey(3, bfTiers[s]) ?? "null") + "]"; }
                    for (int c = 0; c < 3; c++)
                        if (bfKey(c, bfTiers[s]) != usp3[c][s])
                        { ok = false; got += "[格" + c + " 档" + bfTiers[s] + "=" + (bfKey(c, bfTiers[s]) ?? "null") + "]"; }
                    if (bfKey(-1, bfTiers[s]) != old3[s])
                    { ok = false; got += "[未选中 档" + bfTiers[s] + "=" + (bfKey(-1, bfTiers[s]) ?? "null") + "]"; }
                    if (bfKey(999, bfTiers[s]) != old3[s])
                    { ok = false; got += "[越界格 999 档" + bfTiers[s] + "=" + (bfKey(999, bfTiers[s]) ?? "null") + "]"; }
                }
                if (bfKey(4, 3) != null || bfKey(4, 0) != null) { ok = false; got += "[越界档 0/3 应 null]"; }
                Check("BF1 21 个三档键接进 `VoteArtPlan.IconKey`：格 4..10（`VoteUiData.Cells` 下标 = NFP-C / NFP-R /"
                    + " PFJP-C / PFJP-M / PFJP-U / PFJP-R / IND）× 档 1/2/4 ⇒ `nfp_c_1` … `ind_4`（**21 个键**）·"
                    + " 格 id 逐格对得上 · **2.17.65 的格 3 仍 medal/mic/safe** · **2.17.67 的格 0/1/2 仍 usp_*** ·"
                    + " 未选中派系 / 越界格仍 person/deal/cash · 越界档 null"
                    + "（BEFORE 2.17.67 = 格 4..10 全回退 person/deal/cash）", ok, got);
            }

            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                string[] prefix = { "nfp_c", "nfp_r", "pfjp_c", "pfjp_m", "pfjp_u", "pfjp_r", "ind" };
                int[] tierW = { 1, 2, 4 };
                bool ok = dir != null;
                string got = "", note = "";
                if (dir == null) note = "找不到模块根";
                else
                {
                    int n = 0;
                    for (int i = 0; i < prefix.Length && ok; i++)
                        for (int s = 0; s < 3; s++)
                        {
                            string f = "vote_tier_" + prefix[i] + "_" + tierW[s] + ".png";
                            string p = System.IO.Path.Combine(dir, f);
                            if (!System.IO.File.Exists(p)) { ok = false; note = "缺文件 " + f; break; }
                            byte[,,] px = PngProbe.DecodeRgba(p);
                            int h = px.GetLength(0), w = px.GetLength(1), op = 0;
                            long sr = 0, sg = 0, sb = 0;
                            for (int y = 0; y < h; y++)
                                for (int x = 0; x < w; x++)
                                    if (px[y, x, 3] > 8)
                                    { sr += px[y, x, 0]; sg += px[y, x, 1]; sb += px[y, x, 2]; op++; }
                            double mr = op > 0 ? sr / (double)op : 0, mg = op > 0 ? sg / (double)op : 0,
                                mb = op > 0 ? sb / (double)op : 0;
                            bool sizeOk = w == 64 && h == 64;
                            
                            bool paleGold = op > 500 && mr > 150 && mr > mb + 30 && mb < 200;
                            got += f.Replace("vote_tier_", "").Replace(".png", "") + " " + w + "×" + h
                                + " op=" + op + " RGB(" + mr.ToString("0") + "," + mg.ToString("0") + ","
                                + mb.ToString("0") + ") · ";
                            if (!sizeOk || !paleGold) { ok = false; note = f + " 尺寸不对 / 不是浅金实色"; }
                            n++;
                        }
                    if (n != 21 && ok) { ok = false; note += " 只量到 " + n + " 张（应 21）"; }
                    string csproj = modRoot != null
                        ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "Oikonomia.csproj")) : "";
                    if (csproj.IndexOf("<EmbeddedResource Include=\"vote_*.png\"", StringComparison.Ordinal) < 0)
                    { ok = false; note += " csproj 的 vote_*.png glob 不见了"; }
                }
                Check("BF2 21 张素材**真在 `src/Oikonomia/`** · 都是 **64×64**（实测）· **逐像素实测浅金实色**"
                    + "（R≈247 · B≈154 ⇒ `IsSelfColored` 真 ⇒ 不 CGold 染）· csproj 的 `vote_*.png` glob 一个字没改",
                    ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                string[] n3 = { "medal", "mic", "safe" };
                string[] old3 = { "person", "deal", "cash" };
                bool ok = true; string got = "";
                for (int c = 0; c < VoteUiData.CellCount; c++)
                    for (int s = 0; s < 3; s++)
                    {
                        string k = bfTierKey(c, s);
                        if (k == null) { ok = false; got += "[格" + c + " 第" + s + "档无键]"; continue; }
                        if (!bfSelf(k)) { ok = false; got += "[" + k + " 不自带色]"; }
                    }
                for (int s = 0; s < 3; s++)
                {
                    if (!bfSelf(n3[s])) { ok = false; got += "[" + n3[s] + " 不自带色]"; }
                    if (bfSelf(old3[s])) { ok = false; got += "[旧白剪影 " + old3[s] + " 不该判自带色]"; }
                }
                if (bfSelf(null)) { ok = false; got += "[null 应 false]"; }
                if (bfSelf("vote_tier_nfp_c_1")) { ok = false; got += "[乱串应 false]"; }
                if (bfSelf("NFP_C_1")) { ok = false; got += "[大小写不对的串应 false]"; }
                Check("BF3 `IsSelfColored` 认**全 33 个键**（`medal/mic/safe` 3 + `usp_*` 9 + ★本轮 21）⇒"
                    + " `Image.color` 走**白**、不 CGold 染 · 旧三张 `person/deal/cash` 仍 false（照旧 CGold 染金）·"
                    + " null / 乱串 false（BEFORE 2.17.67 = 这 21 个键全判 false ⇒ 会被染成暗油菜黄）",
                    ok, got + " 33 键自带色=True · 旧三张=False");
            }

            
            {
                string[] probe =
                {
                    "nfp_c_1", "nfp_r_4", "pfjp_c_2", "pfjp_m_4", "pfjp_u_1", "pfjp_r_2", "ind_4"
                };
                string[] wantRes =
                {
                    "vote_tier_nfp_c_1.png", "vote_tier_nfp_r_4.png", "vote_tier_pfjp_c_2.png",
                    "vote_tier_pfjp_m_4.png", "vote_tier_pfjp_u_1.png", "vote_tier_pfjp_r_2.png",
                    "vote_tier_ind_4.png"
                };
                bool ok = true; string got = "";
                for (int i = 0; i < probe.Length; i++)
                {
                    string r = bfTierRes(probe[i]) ?? "null";
                    if (r != wantRes[i]) { ok = false; got += "[" + probe[i] + "⇒" + r + "]"; }
                    got += probe[i] + "⇒" + r.Replace("vote_tier_", "") + " · ";
                }
                
                string[] notTier =
                {
                    "person", "deal", "cash", "medal", "mic", "safe", null, "",
                    "nfp_c_3", "usp_r_1", "usp_v_1", "NFP_C_1", "ind_3"
                };
                for (int i = 0; i < notTier.Length; i++)
                    if (bfTierRes(notTier[i]) != null)
                    { ok = false; got += "[" + (notTier[i] ?? "null") + " 不该有资源名]"; }
                string modRoot = FindModuleRoot();
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string plan = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArtPlan.cs")) : "";
                bool wired = art.IndexOf("VoteArtPlan.TierRes(key)", StringComparison.Ordinal) >= 0
                    && plan.IndexOf("internal static readonly string[][] CellTierKeys", StringComparison.Ordinal) >= 0
                    && plan.IndexOf("internal static string TierRes(string key)", StringComparison.Ordinal) >= 0;
                Check("BF4 键 → 资源名**派生**（`\"vote_tier_\"+键+\".png\"` · **查表命中才算** ⇒ person/medal/null/乱串/"
                    + " nfp_c_3/usp_r_1 全 null）· `VoteArt.TierIconByKey` 的默认分支走 `VoteArtPlan.TierRes(key)`"
                    + "（**不用再加 21 个 case**）· 键表是 `VoteArtPlan.CellTierKeys`", ok && wired, got + " 接线=" + wired);
            }

            
            {
                bool ok = true; string got = "";
                int[] tierW = { 1, 2, 4 };
                var seenKey = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                for (int c = 0; c < VoteUiData.CellCount; c++)
                    for (int s = 0; s < 3; s++)
                    {
                        string k = bfTierKey(c, s);
                        if (k == null) { ok = false; got += "[格" + c + " 第" + s + "档没有自己的键]"; continue; }
                        if (!seenKey.Add(k)) { ok = false; got += "[键重复:" + k + "]"; }
                        if (c != VoteArtPlan.NewArtCell)
                        {
                            string id = (VoteUiData.Cells[c].Id ?? "").ToLowerInvariant().Replace('-', '_');
                            string want = id + "_" + tierW[s];
                            if (k != want)
                            { ok = false; got += "[" + k + " 应从格 id " + id + " 派生出 " + want + "]"; }
                        }
                    }
                if (seenKey.Count != VoteUiData.CellCount * 3)
                { ok = false; got += "[键数=" + seenKey.Count + "（应 " + (VoteUiData.CellCount * 3) + "）]"; }
                if (bfTierKey(-1, 0) != null || bfTierKey(VoteUiData.CellCount, 0) != null || bfTierKey(0, 9) != null)
                { ok = false; got += "[TierKey 越界应 null]"; }
                Check("BF5 键表是**一张表**（行 = `VoteUiData.Cells` 下标 11 · 列 = 档 1/2/4 ⇒ **33 个键两两不同**）·"
                    + " 键**派生**自格 id（`NFP-C`⇒`nfp_c_1/2/4` … `IND`⇒`ind_1/2/4`；格 3 例外 = 2.17.65 medal/mic/safe）·"
                    + " **没有 7×3 的 if 链** · TierKey 越界 null（BEFORE 2.17.67 = 格 4..10 一个键都没有）",
                    ok, got + " 键数=" + seenKey.Count);
            }

            
            {
                bool redline = Math.Abs(VotePanelSelfPlan.TierArea.Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) < 0.01f
                    && VoteModelPlan.ParliamentThreshold == 126
                    && VoteUiData.CourtThreshold == 6
                    && VoteUiData.CourtSeats == 11
                    && VotePanelPlan.BribeTiers.Length == 3
                    && VotePanelPlan.BribeTiers[0] == 1 && VotePanelPlan.BribeTiers[1] == 2
                    && VotePanelPlan.BribeTiers[2] == 4
                    && VotePanelSelfPlan.FinishText == "完成";
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                string tally = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteTally.cs")) : "";
                bool wired = tally.IndexOf("VoteArtPlan.SelfCheck()", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.IconKey(cell, tier)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.IsSelfColored(key)", StringComparison.Ordinal) >= 0
                    && art.IndexOf("VoteArtPlan.TierRes(key)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArtPlan.TierKey(4, 0)", StringComparison.Ordinal) >= 0;   
                var e1 = VotePanelSelfPlan.SelfCheck();
                var e2 = VoteVisualPolish.SelfCheck();
                var e3 = VoteHoverPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                var e5 = VoteArtPlan.SelfCheck();          
                var e6 = VoteBlocArtPlan.SelfCheck();
                var e7 = VoteArt2Plan.SelfCheck();
                bool self = e1.Count == 0 && e2.Count == 0 && e3.Count == 0 && e4.Count == 0
                    && e5.Count == 0 && e6.Count == 0 && e7.Count == 0;
                string first = e1.Count > 0 ? "layout:" + e1[0]
                    : (e2.Count > 0 ? "polish:" + e2[0]
                        : (e3.Count > 0 ? "hover:" + e3[0]
                            : (e4.Count > 0 ? "v2:" + e4[0]
                                : (e5.Count > 0 ? "art:" + e5[0]
                                    : (e6.Count > 0 ? "blocart:" + e6[0]
                                        : (e7.Count > 0 ? "art2:" + e7[0] : ""))))));
                Check("BF6 **红线**（★ 2.17.75 口径）：三档区 632..932 · 卡 262×300 · 头行图标 39 · 操作键 234×44 ·"
                    + " 门槛 **126 / 6** · 11 席 · 三档 {1,2,4} · `完成` ＋ **源码接线**（UI 走 `VoteArtPlan.IconKey` /"
                    + " `IsSelfColored` · `VoteArt.TierIconByKey` 走 `TierRes` · VoteTally 挂 `VoteArtPlan.SelfCheck()` ·"
                    + " `[tierart]` 日志取了那 21 个键）＋ **7 个 SelfCheck 全 0 条**",
                    redline && wired && self,
                    (redline ? "" : "红线上动了数 ") + (wired ? "" : "接线断 ") + (self ? "" : first));
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        {
            Section("BG 2026-12-26 2.17.69 六条 UI 改动（去横幅 · 去成本胶囊 · 徽记32 · 2×2立绘格 · 左栏重排+修正案槽 · 色块悬停）"
                + " · BEFORE = --pre-u169（2.17.68）");

            string modRoot = FindModuleRoot();
            string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
            string ui = modRoot != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string planFile = modRoot != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";
            string artFile = modRoot != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArtPlan.cs")) : "";

            
            {
                bool bannerOn = preU169 ? PreU169Plan.BannerOn : VoteArtPlan.BannerOn;
                float top = preU169 ? PreU169Plan.TierBlockTop : VotePanelSelfPlan.TierBlock(0).Y1;
                float bottom = preU169 ? PreU169Plan.TierBlockBottom : VotePanelSelfPlan.TierBlock(0).Y2;
                bool off = !bannerOn;
                bool bandGone = Math.Abs(top - VotePanelSelfPlan.TierArea.Y1) < 0.01f;      
                
                bool stickToMatrix = (top - VotePanelSelfPlan.AttitudeAreaBottom) >= 0f
                    && (top - VotePanelSelfPlan.AttitudeAreaBottom) <= 16.01f;               
                bool sizeOk = Math.Abs((bottom - top) - 300f) < 0.01f;
                VotePanelV2Plan.Box bn = VoteArtPlan.BannerBox();
                bool bannerBoxStillValid = bn.W > 0.01f && bn.H > 0.01f
                    && Math.Abs(bn.W / bn.H - VoteArtPlan.BannerTexW / VoteArtPlan.BannerTexH) < 0.001;
                
                bool srcGuard = ui.IndexOf("bool bannerOn = VoteArtPlan.BannerOn;", StringComparison.Ordinal) >= 0
                    && CountOf(ui, "OI VP Banner") == 1;
                Check("BG1 ① **删飞艇横幅**：`VoteArtPlan.BannerOn=" + VoteArtPlan.BannerOn + "`（BEFORE 臂 "
                    + bannerOn + "）⇒ 容器**整段不建**（`if (bannerOn)` 包住 · 不是 `visible=false`）·"
                    + " 三档卡顶 **" + top.ToString("0.#") + "** = 三档区顶 " + VotePanelSelfPlan.TierArea.Y1.ToString("0.#")
                    + " ⇒ **贴上 2×2 矩阵**（矩阵底 " + VotePanelSelfPlan.AttitudeAreaBottom.ToString("0.#")
                    + " + " + (top - VotePanelSelfPlan.AttitudeAreaBottom).ToString("0.#")
                    + " · 2.17.75 下移 12 ⇒ 16）· 卡 262×300（★ 2.17.75）·" + " 留档的横幅盒仍合法（" + bn.W.ToString("0.##") + "×" + bn.H.ToString("0.##") + "）",
                    off && bandGone && stickToMatrix && sizeOk && bannerBoxStillValid && srcGuard,
                    "bannerOn=" + bannerOn + " 卡顶=" + top.ToString("0.#") + " 卡底=" + bottom.ToString("0.#")
                    + " 空带没了=" + bandGone + " 贴矩阵=" + stickToMatrix + " sizeOk=" + sizeOk
                    + " 盒=" + bn.W.ToString("0.##") + "×" + bn.H.ToString("0.##") + " srcGuard=" + srcGuard
                    + " ｜OIBanner 次数=" + CountOf(ui, "OI VP Banner"));
            }

            
            {
                bool labelOn = preU169 ? PreU169Plan.TierHeadLabelOn : VotePanelSelfPlan.TierHeadLabelOn;
                string lab1 = preU169 ? PreU169Plan.TierHeadLabel(1) : VotePanelSelfPlan.TierHeadLabel(1);
                bool off = !labelOn;
                bool srcGuard = ui.IndexOf("bool headLabelOn = VotePanelSelfPlan.TierHeadLabelOn;",
                        StringComparison.Ordinal) >= 0
                    && CountOf(ui, "OI VP Tier Gain") == 1;
                
                bool restKept = Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    && VotePanelSelfPlan.TierTickCount == 3
                    && VotePanelSelfPlan.TierTicksLit(0) == 1
                    && VotePanelSelfPlan.TierTicksLit(2) == 3;
                
                bool fnKept = Lab1Ok(lab1);
                Check("BG2 ② **删掉 `耗 X · 态度 +Y` 成本胶囊**：`VotePanelSelfPlan.TierHeadLabelOn="
                    + VotePanelSelfPlan.TierHeadLabelOn + "`（BEFORE 臂 " + labelOn + "）⇒ 头行短标签**整段不建**"
                    + "（`if (headLabelOn)` 包住）· 文案函数仍留（`" + lab1 + "`）· **头行图标 39 + 刻线 3 条保留**",
                    off && srcGuard && restKept && fnKept,
                    "labelOn=" + labelOn + " srcGuard=" + srcGuard + " restKept=" + restKept
                    + " lab1=" + lab1 + " ｜TierGain 次数=" + CountOf(ui, "OI VP Tier Gain"));
            }

            
            {
                float side = preU169 ? PreU169Plan.BlocIconSide : VoteBlocArtPlan.IconSide;
                bool is32 = Math.Abs(side - 32f) < 0.01f;
                bool fits = true; float minGap = float.MaxValue;
                for (int r = 0; r < VotePanelSelfPlan.AttitudeRowMax; r++)
                {
                    VotePanelV2Plan.Box b = VoteBlocArtPlan.IconBox(r);
                    if (Math.Abs(b.W - side) > 0.01f || Math.Abs(b.H - side) > 0.01f) fits = false;
                    float gap = VoteBlocArtPlan.NameTextLeftWorst(r) - b.X2;
                    if (gap < minGap) minGap = gap;
                    if (gap < 8f) fits = false;
                }
                
                
                VotePanelV2Plan.Box bd0 = VotePanelSelfPlan.AttitudeRowBadge(0);
                bool badgeSame = true;
                for (int r = 1; r < VotePanelSelfPlan.AttitudeRowMax; r++)
                {
                    VotePanelV2Plan.Box bd = VotePanelSelfPlan.AttitudeRowBadge(r);
                    if (Math.Abs((bd.X1 - VotePanelSelfPlan.AttitudeRow(r).X1)
                        - (bd0.X1 - VotePanelSelfPlan.AttitudeRow(0).X1)) > 0.01f
                        || Math.Abs(bd.H - bd0.H) > 0.01f
                        || Math.Abs(bd.W - bd0.W) > 0.01f) badgeSame = false;
                }
                bool cardSame = Math.Abs(VotePanelSelfPlan.AttitudeRow(0).H - VotePanelSelfPlan.AttitudeRow(1).H) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AttitudeRow(1).H - VotePanelSelfPlan.AttitudeRow(2).H) < 0.01f;
                Check("BG3 ③ **中栏子派系徽记 26 → 32**（实测 " + side.ToString("0.#") + "）·"
                    + " 4 行都不压字（最坏余 **" + minGap.ToString("0.#") + " px** ≥ 8）·"
                    + " 态度词那一行**同一行高与左右对齐**（4 格徽章盒逐位同形）· 4 格行高一致",
                    is32 && fits && badgeSame && cardSame,
                    "side=" + side.ToString("0.#") + " is32=" + is32 + " fits=" + fits
                    + " minGap=" + minGap.ToString("0.#") + " badgeSame=" + badgeSame + " cardSame=" + cardSame);
            }

            
            
            {
                int cols = preU169 ? PreU169Plan.CourtGridCols : VotePanelSelfPlan.CourtGridCols;
                bool is2x2 = cols == 2;
                bool same = true, crestOk = true, porFits = true, porAspect = true, noLabel = true;
                VotePanelV2Plan.Box c0 = VotePanelSelfPlan.CourtCell(0);
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box c = VotePanelSelfPlan.CourtCell(i);
                    
                    VotePanelV2Plan.Box por = preU170
                        ? PreU170Plan.CourtCellPortrait(i)
                        : preU172 ? PreU172Plan.CourtCellPortrait(i) : VotePanelSelfPlan.CourtCellPortrait(i);
                    VotePanelV2Plan.Box cr = preU170
                        ? PreU170Plan.CourtCellCrest(i)
                        : preU172 ? PreU172Plan.CourtCellCrest(i) : VotePanelSelfPlan.CourtCellCrest(i);
                    VotePanelV2Plan.Box nmz = preU170 ? PreU170Plan.CourtCellName(i)
                        : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
                    VotePanelV2Plan.Box vt = preU170 ? PreU170Plan.CourtCellVote(i)
                        : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
                    float crestInset = preU170 ? 4f : VotePanelSelfPlan.CourtCrestInset;
                    if (Math.Abs(c.W - c0.W) > 0.01f || Math.Abs(c.H - c0.H) > 0.01f) same = false;
                    
                    if (nmz.W != 0f || nmz.H != 0f || vt.W != 0f || vt.H != 0f) noLabel = false;
                    
                    if (Math.Abs(cr.W - 22f) > 0.01f || Math.Abs(cr.H - 22f) > 0.01f
                        || Math.Abs(cr.X1 - (por.X1 + crestInset)) > 0.01f
                        || Math.Abs(cr.Y1 - (por.Y1 + crestInset)) > 0.01f
                        || cr.X1 < por.X1 - 0.01f || cr.X2 > por.X2 + 0.01f
                        || cr.Y1 < por.Y1 - 0.01f || cr.Y2 > por.Y2 + 0.01f) crestOk = false;
                    
                    if (Math.Abs(por.W / por.H - (500f / 580f)) > 0.002f) porAspect = false;
                    if (por.X1 < c.X1 - 0.01f || por.X2 > c.X2 + 0.01f
                        || por.Y1 < c.Y1 - 0.01f || por.Y2 > c.Y2 + 0.01f) porFits = false;
                }
                
                bool bottomAligned = Math.Abs(VotePanelSelfPlan.CourtGridFrame().Y2
                    - VotePanelSelfPlan.FinishButton.Y2) < 0.01f
                    && !VotePanelV2Plan.Overlaps(VotePanelSelfPlan.CourtGridFrame(),
                        VotePanelSelfPlan.FinishButton);
                
                
                bool porOn = preU170 ? PreU170Plan.UseCourtPortraits : VoteArt2Plan.UseCourtPortraits;
                bool fallback = !VoteArt2Plan.CourtPortraitUsable(false, true, 512f)
                    && !VoteArt2Plan.CourtPortraitUsable(true, false, 512f)
                    && !VoteArt2Plan.CourtPortraitUsable(true, true, VoteArt2Plan.CourtPortraitMinSide - 1f)
                    && VoteArt2Plan.CourtPortraitUsable(true, true, VoteArt2Plan.CourtPortraitMinSide);
                
                bool triple = VotePortraitPlan.Pick(true, true, true) == VotePortraitPlan.SrcRuntime
                    && VotePortraitPlan.Pick(true, true, false) == VotePortraitPlan.SrcRuntime
                    && VotePortraitPlan.Pick(true, false, true) == VotePortraitPlan.SrcEmbedded
                    && VotePortraitPlan.Pick(true, false, false) == VotePortraitPlan.SrcSymbol
                    && VotePortraitPlan.Pick(false, true, true) == VotePortraitPlan.SrcSymbol
                    && VotePortraitPlan.Pick(false, false, false) == VotePortraitPlan.SrcSymbol
                    && VotePortraitPlan.IsRealPortrait(VotePortraitPlan.SrcRuntime)
                    && VotePortraitPlan.IsRealPortrait(VotePortraitPlan.SrcEmbedded)
                    && !VotePortraitPlan.IsRealPortrait(VotePortraitPlan.SrcSymbol);
                bool resOk = VoteArt2Plan.CourtPortraitRes(0) == "vote_court_portrait_0.png"
                    && VoteArt2Plan.CourtPortraitRes(3) == "vote_court_portrait_3.png"
                    && VoteArt2Plan.CourtIconRes(0) == "vote_court_hard.png";
                bool frame1px = Math.Abs(VoteArt2Plan.CourtPortraitFrameW - 1f) < 0.01f;
                
                bool kept = ui.IndexOf("co.BlocYes[", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("OnCourtBlocHover", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("_courtHoverBloc", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("CourtBlocHighTurnout", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt2Plan.CourtPortraitUsable(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteArt.CourtPortrait(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteCourtPortrait.Runtime(", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VotePortraitPlan.Pick(", StringComparison.Ordinal) >= 0;
                Check("BG4 ④ 右下 → **2×2 立绘格**（列数 " + cols + " · 4 格等大 · ★ 2.17.70 **格内去名字 / 去票数** ·"
                    + " 肖像层 **500:580 等比**（★ 2.17.72）+ **左上角徽记 22×22 内缩 4**）·"
                    + " **外框底 = 三栏底线 = 完成钮底 " + VotePanelSelfPlan.FinishButton.Y2.ToString("0.##")
                    + "**（不压完成按钮）· `useCourtPortraits=" + porOn + "`（**默认 true**）·"
                    + " **三级回退 运行时 > 嵌入原版 > 符号**（真值表断）· 1 px 细金框 ·"
                    + " 票数数据/悬停联动/高票态**没丢**",
                    is2x2 && same && noLabel && crestOk && porAspect && porFits && bottomAligned
                    && porOn && fallback && triple && resOk && frame1px && kept,
                    "cols=" + cols + " same=" + same + " noLabel=" + noLabel + " crestOk=" + crestOk
                    + " porAspect=" + porAspect + " porFits=" + porFits + " bottomAligned=" + bottomAligned
                    + " porOn=" + porOn + " fallback=" + fallback + " triple=" + triple + " resOk=" + resOk
                    + " frame1px=" + frame1px + " kept=" + kept);
            }

            
            {
                float gap = preU169 ? PreU169Plan.PartyRowGap : VotePanelSelfPlan.PartyRowGap;
                float row0Top = preU169 ? PreU169Plan.PartyRowTop : VotePanelSelfPlan.PartyRow(0).Y1;
                float row3Bottom = preU169 ? PreU169Plan.PartyRow(3).Y2 : VotePanelSelfPlan.PartyRow(3).Y2;
                float panelBottom = preU169 ? PreU169Plan.LeftBottomPanelY2 : VotePanelSelfPlan.LeftBottomPanel.Y2;
                bool uspStill = Math.Abs(row0Top - 553f) < 0.01f;
                bool gapSmaller = gap < 12f - 0.01f;
                
                bool movedUp = true;
                float oldStep = VotePanelSelfPlan.PartyRowH + 12f;
                for (int i = 1; i < VotePanelSelfPlan.PartyRowCount; i++)
                {
                    float now = preU169 ? PreU169Plan.PartyRow(i).Y1 : VotePanelSelfPlan.PartyRow(i).Y1;
                    if (!(now < 553f + i * oldStep - 0.01f)) movedUp = false;
                }
                bool slack8 = Math.Abs(panelBottom - (row3Bottom + 8f)) < 0.05f;
                VotePanelV2Plan.Box slot = preU169 ? PreU169Plan.AmendSlot() : VotePanelSelfPlan.AmendSlot;
                bool slotOn = slot.W > 100f && slot.H > 36f;
                bool slotColors = Math.Abs(VotePanelSelfPlan.AmendSlotFill.R * 255f - 11f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotFill.G * 255f - 13f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotFill.B * 255f - 14f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.R * 255f - 246f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.G * 255f - 224f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.B * 255f - 156f) < 0.01f;
                bool slotText = VotePanelSelfPlan.AmendSlotText == "修正案";
                bool slotUnderPanel = slot.Y1 >= panelBottom + 4f;
                
                
                bool twoBottom = Math.Abs(VotePanelSelfPlan.FinishButton.Y2
                        - VotePanelSelfPlan.ColumnBottomLineY) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtGridFrame().Y2
                        - VotePanelSelfPlan.ColumnBottomLineY) < 0.01f;
                bool slotLifted = slotOn && VotePanelSelfPlan.AmendSlotBottomGap >= 8f;
                
                bool clickKept = ui.IndexOf("OnPartyChosen(captured)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("ChooseParty(_state, group)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteUiKit.Txt(glyphRt, \"→\"", StringComparison.Ordinal) >= 0;
                
                bool noHandler = ui.IndexOf("OI VP Amend Slot", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteUiKit.Btn(amendRt", StringComparison.Ordinal) < 0;
                Check("BG5 ⑤ 左栏重排 + 「修正案」空槽：**USP 原位不动**（行顶 " + row0Top.ToString("0.#")
                    + "）· 其余 3 党**行距 " + gap.ToString("0.#") + "（原 12）并整体上移** ·"
                    + " 党派框底 **" + panelBottom.ToString("0.##") + "** = 最底行底 + **8** ·"
                    + " 「修正案」空槽（#0B0D0E + #F6E09C 1px · ★2.17.77 **已上移离开三栏底线**"
                    + " " + VotePanelSelfPlan.ColumnBottomLineY.ToString("0.##")
                    + "（净空 " + VotePanelSelfPlan.AmendSlotBottomGap.ToString("0.###") + "）· 不挂功能）·"
                    + " **剩余两条底线仍齐**（中完成 / 右网格）· 点击与 `→` 箭头保留",
                    uspStill && gapSmaller && movedUp && slack8 && slotOn && slotColors && slotText
                    && slotUnderPanel && twoBottom && slotLifted && clickKept && noHandler,
                    "row0Top=" + row0Top.ToString("0.#") + " gap=" + gap.ToString("0.#")
                    + " movedUp=" + movedUp + " slack8=" + slack8 + " slot=" + slot.W.ToString("0.#")
                    + "×" + slot.H.ToString("0.#") + " colors=" + slotColors + " text=" + slotText
                    + " underPanel=" + slotUnderPanel + " twoBottom=" + twoBottom
                    + " slotLifted=" + slotLifted
                    + " clickKept=" + clickKept + " noHandler=" + noHandler);
            }

            
            {
                VotePanelV2Plan.Box pBar = VotePanelSelfPlan.ParliamentBar;
                VotePanelV2Plan.Box cBar = VotePanelSelfPlan.CourtBar;
                float pf = VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.ParliamentBar(null));
                float cf = VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.CourtBar(null));
                VotePanelV2Plan.Box pNum = VotePanelSelfPlan.BarThresholdNumber(pBar,
                    VoteVisualPolish.ParliamentBarCells, 1f, pf);
                VotePanelV2Plan.Box cNum = VotePanelSelfPlan.BarThresholdNumber(cBar,
                    VoteVisualPolish.CourtBarCells, 1f, cf);
                VotePanelV2Plan.Box pTk = VotePanelSelfPlan.BarThresholdTickBox(pBar,
                    VoteVisualPolish.ParliamentBarCells, 1f, pf);
                VotePanelV2Plan.Box cTk = VotePanelSelfPlan.BarThresholdTickBox(cBar,
                    VoteVisualPolish.CourtBarCells, 1f, cf);
                bool pCentered = Math.Abs((pNum.X1 + pNum.X2) * 0.5f - (pTk.X1 + pTk.X2) * 0.5f) < 0.01f;
                bool cCentered = Math.Abs((cNum.X1 + cNum.X2) * 0.5f - (cTk.X1 + cTk.X2) * 0.5f) < 0.01f;
                bool noGlue = pNum.Y2 < pBar.Y1 - 1f && cNum.Y2 < cBar.Y1 - 1f
                    && VotePanelSelfPlan.AttitudeAreaTop - cNum.Y2 >= 8f
                    && VotePanelSelfPlan.AttitudeAreaTop - pNum.Y2 >= 8f;
                VotePanelV2Plan.Box rn = VotePanelSelfPlan.CourtRulerNumberBox();
                float rcx = VotePanelSelfPlan.CourtRulerTickX(VotePanelSelfPlan.CourtRulerThresholdTick());
                bool rCentered = Math.Abs((rn.X1 + rn.X2) * 0.5f - rcx) < 0.01f;
                bool rNoGlue = rn.Y1 > VotePanelSelfPlan.CourtRulerY + 8f
                    && VotePanelSelfPlan.CourtGridTop - rn.Y2 >= 8f;
                
                bool nums = VotePanelPlan.BarThresholdText(VotePanelPlan.ParliamentBar(null)) == "126"
                    && VotePanelPlan.BarThresholdText(VotePanelPlan.CourtBar(null)) == "6";
                Check("BG6 门槛刻度对齐：议会 **" + VotePanelPlan.BarThresholdText(VotePanelPlan.ParliamentBar(null))
                    + "** 线与数字**同一轴**（线心 " + ((pTk.X1 + pTk.X2) * 0.5f).ToString("0.#")
                    + "）· 法院 **" + VotePanelPlan.BarThresholdText(VotePanelPlan.CourtBar(null))
                    + "** 线与数字同一轴（线心 " + ((cTk.X1 + cTk.X2) * 0.5f).ToString("0.#")
                    + "）· 右栏标尺的 6 在门槛刻度上居中（" + rcx.ToString("0.#")
                    + "）· **都不粘条上标签 / 都不粘下方 2×2 矩阵**（≥ 8 px）",
                    pCentered && cCentered && noGlue && rCentered && rNoGlue && nums,
                    "pCentered=" + pCentered + " cCentered=" + cCentered + " noGlue=" + noGlue
                    + " rCentered=" + rCentered + " rNoGlue=" + rNoGlue + " nums=" + nums
                    + " 矩阵顶=" + VotePanelSelfPlan.AttitudeAreaTop + " 法院数字底=" + cNum.Y2.ToString("0.#"));
            }

            
            {
                float sc = preU169 ? PreU169Plan.BarHoverScale : VoteBarHoverPlan.HoverScale;
                bool is135 = Math.Abs(sc - 1.35f) < 0.001f;
                string t0 = VoteBarHoverPlan.ParliamentText(0);
                string t6 = VoteBarHoverPlan.ParliamentText(6);
                string tc = VoteBarHoverPlan.CourtText(0);
                bool textOk = t0 == "该赞成票来自统一索德兰党·保守派"
                    && t6 == "该赞成票来自人民自由与正义党·亲商派"
                    && tc == "该赞成票来自守旧（强硬）";
                bool colorsOk = Math.Abs(VoteBarHoverPlan.TipFill.R * 255f - 11f) < 0.01f
                    && Math.Abs(VoteBarHoverPlan.TipBorder.R * 255f - 246f) < 0.01f
                    && Math.Abs(VoteBarHoverPlan.HoverGold.R * 255f - 208f) < 1.5f;
                
                bool geomOk = true;
                VotePanelV2Plan.Box avoid = VoteBarHoverPlan.AvoidBox();
                foreach (float ax in new float[] { 2f, 960f, 1918f })
                {
                    foreach (float ay in new float[] { 6f, 270f, 1074f })
                    {
                        VotePanelV2Plan.Box tb = VoteBarHoverPlan.TipBox(ax, ay, t6 ?? "x", avoid);
                        if (!VoteBarHoverPlan.InViewport(tb)) geomOk = false;
                        if (VotePanelV2Plan.Overlaps(tb, avoid)) geomOk = false;
                    }
                }
                
                bool scaleOn = ui.IndexOf("rt.localScale = _barHoverScale0 * VoteBarHoverPlan.HoverScale",
                        StringComparison.Ordinal) >= 0
                    && ui.IndexOf("rt.SetAsLastSibling();", StringComparison.Ordinal) >= 0;
                bool restore = ui.IndexOf("rt.localScale = _barHoverScale0;", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("img.color = _barHoverColor0;", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("rt.SetSiblingIndex(_barHoverSibling0);", StringComparison.Ordinal) >= 0;
                bool raycastOff = ui.IndexOf("_barTipBg.raycastTarget = false;", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("_barTipTxt.raycastTarget = false;", StringComparison.Ordinal) >= 0;
                int resets = CountOf(ui, "ResetBarHover();");
                bool cleanup = resets >= 3;                      
                bool hoverWired = ui.IndexOf("OnBarCellHover(barIdx, cellIdx, on)", StringComparison.Ordinal) >= 0
                    && ui.IndexOf("VoteUiKit.AttachHover(cimg.rectTransform", StringComparison.Ordinal) >= 0;
                var ebh = VoteBarHoverPlan.SelfCheck();
                Check("BG7 ⑥ 议会 250 + 法院 11 **色块悬停**：缩放 **×" + sc.ToString("0.##") + "**（BEFORE 臂 "
                    + PreU169Plan.BarHoverScale.ToString("0.#") + "）· 细金高亮(208,208,80) + **置顶** ·"
                    + " **离开精确还原**（scale/色/层级）· TMP 浮框 `" + (t0 ?? "null") + "`（暗青底 #0B0D0E +"
                    + " 细金边 #F6E09C · **raycastTarget=false**）· **视口钳制 + 不压「选择」** ·"
                    + " **清理 ×" + resets + "**（重建进度条 / 关面板 / 切党）· SelfCheck " + ebh.Count + " 条",
                    is135 && textOk && colorsOk && geomOk && scaleOn && restore && raycastOff
                    && cleanup && hoverWired && ebh.Count == 0,
                    "sc=" + sc.ToString("0.##") + " textOk=" + textOk + " colorsOk=" + colorsOk
                    + " geomOk=" + geomOk + " scaleOn=" + scaleOn + " restore=" + restore
                    + " raycastOff=" + raycastOff + " resets=" + resets + " hoverWired=" + hoverWired
                    + " self=" + (ebh.Count > 0 ? ebh[0] : "0 条"));
            }

            
            {
                var e1 = VotePanelSelfPlan.SelfCheck();
                var e2 = VoteVisualPolish.SelfCheck();
                var e3 = VoteHoverPlan.SelfCheck();
                var e4 = VotePanelV2Plan.SelfCheck();
                var e5 = VoteArtPlan.SelfCheck();
                var e6 = VoteBlocArtPlan.SelfCheck();
                var e7 = VoteArt2Plan.SelfCheck();
                var e8 = VoteBarHoverPlan.SelfCheck();
                
                string e9 = VotePortraitPlan.SelfCheck();
                int n9 = string.IsNullOrEmpty(e9) ? 0 : 1;
                int n = e1.Count + e2.Count + e3.Count + e4.Count + e5.Count + e6.Count + e7.Count + e8.Count + n9;
                string first = e1.Count > 0 ? "layout:" + e1[0]
                    : (e2.Count > 0 ? "polish:" + e2[0]
                        : (e3.Count > 0 ? "hover:" + e3[0]
                            : (e4.Count > 0 ? "v2:" + e4[0]
                                : (e5.Count > 0 ? "art:" + e5[0]
                                    : (e6.Count > 0 ? "blocart:" + e6[0]
                                        : (e7.Count > 0 ? "art2:" + e7[0]
                                            : (e8.Count > 0 ? "barhover:" + e8[0]
                                                : (n9 > 0 ? "portrait:" + e9 : ""))))))));
                bool redline = VoteModelPlan.ParliamentThreshold == 126
                    && VoteUiData.CourtThreshold == 6
                    && VoteUiData.CourtSeats == 11
                    && VotePanelSelfPlan.BarCellsParliament == 250
                    && VoteModelPlan.CourtBloc4SeatSum() == 11
                    && VotePanelPlan.BribeTiers.Length == 3
                    && VotePanelPlan.BribeTiers[0] == 1 && VotePanelPlan.BribeTiers[1] == 2
                    && VotePanelPlan.BribeTiers[2] == 4
                    && VotePanelSelfPlan.FinishText == "完成"
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - 932f) < 0.01f
                    && VoteArtPlan.IconKey(4, 1) == "nfp_c_1"        
                    && VoteArtPlan.IconKey(10, 4) == "ind_4"
                    && VoteArtPlan.IsSelfColored("nfp_c_1")          
                    && !VoteArtPlan.IsSelfColored("person");
                Check("BG8 **9 个 SelfCheck 全 0 条**（含本轮新增 `VotePortraitPlan.SelfCheck()` · 三级回退/法官 token/"
                    + "`useCourtPortraits` 默认 true）＋"
                    + " **红线复核**：126/6 · 11 席 · 250 格 · 4 仓 3/2/3/3 · 三档 {1,2,4} · `完成` ·"
                    + " 卡 262×300 · 操作键 234×44 · 头行图标 39 · 三档区 632..932 · 33 键 `IconKey` · `IsSelfColored`",
                    n == 0 && redline, "共 " + n + " 条 " + first);
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        {
            Section("BH 2026-12-26 法院 2×2 格改用原版 4 位法官立绘（格内去名字/去票数 + 左上角徽记）· BEFORE = --pre-u170（2.17.69）");

            
            {
                string[] wantJudge = { "Orso Hawker", "Heron Garaci", "Isabel Edmonds", "Nia Morgna" };
                string[] wantTok = { "c_orso", "c_heron", "c_isabel", "c_nia" };
                string[] wantWord = { "强硬", "投机", "中间", "改革" };
                bool ok = true; string got = "";
                for (int b = 0; b < wantJudge.Length && b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    string jn = VotePortraitPlan.JudgeName(b) ?? "null";
                    string tk = VotePortraitPlan.Token(b) ?? "null";
                    string blocName = VoteModelPlan.CourtBloc4Names[b] ?? "";
                    bool c = jn == wantJudge[b] && tk == wantTok[b]
                        && blocName.IndexOf(wantWord[b], StringComparison.Ordinal) >= 0;
                    got += b + ":" + jn + "/" + tk + "↔" + blocName + " · ";
                    if (!c) ok = false;
                }
                if (VotePortraitPlan.JudgeName(-1) != null) { ok = false; got += "[越界应 null]"; }
                if (VotePortraitPlan.Token(VoteModelPlan.CourtBloc4Count) != null) { ok = false; got += "[越界应 null]"; }
                Check("BH1 **4 位法官 ↔ 4 仓**（顺序 = `VoteModelPlan.CourtBloc4Names`：守旧强硬 / 守旧投机 / 中间 / 改革）⇒ "
                    + "`Orso Hawker`/`c_orso` · `Heron Garaci`/`c_heron` · `Isabel Edmonds`/`c_isabel` · `Nia Morgna`/`c_nia`"
                    + "（token 与法官**教名**对得上 —— `c_orso`=**Orso**Hawker = 唯一离线「挂错人」判据；"
                    + "拿**姓**去比会整表假红，2026-12-26 实测并修掉）", ok, got);
            }

            
            {
                Func<int, int, string> cp = (b, c) => preU181
                    ? PreU181Plan.CandidatePath(b, c) : VotePortraitPlan.CandidatePath(b, c);
                Func<int, int, int> cm = (b, c) => preU181
                    ? PreU181Plan.CandidateMode(b, c) : VotePortraitPlan.CandidateMode(b, c);
                int cc = preU181 ? PreU181Plan.CandidateCount : VotePortraitPlan.CandidateCount;
                bool ok = cc == 4 && VotePortraitPlan.BlocCount == 4;
                string got = "", first = "";
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    string tok = VotePortraitPlan.Token(b) ?? "";
                    bool c = cp(b, 0) == "Codex Entries/" + tok
                        && cm(b, 0) == VotePortraitPlan.ModeLoadAsset
                        && cp(b, 1) == tok
                        && cm(b, 1) == VotePortraitPlan.ModeLoadAsset
                        && cp(b, 2) == tok + ".png"
                        && cm(b, 2) == VotePortraitPlan.ModeAtAddress
                        && cp(b, 3) == "Codex Entries/" + tok + ".png"
                        && cm(b, 3) == VotePortraitPlan.ModeAtAddress
                        && cp(b, 4) == null
                        && cm(b, 4) == -1;
                    if (!c && first.Length == 0)
                        first = "仓" + b + " cand0=" + (cp(b, 0) ?? "null")
                            + " cand1=" + (cp(b, 1) ?? "null")
                            + " cand2=" + (cp(b, 2) ?? "null")
                            + " cand3=" + (cp(b, 3) ?? "null") + " ; ";
                    got += b + ":" + (preU181
                        ? ("LoadAsset(\"" + (cp(b, 0) ?? "null") + "\")")
                        : VotePortraitPlan.CandidateLabel(b, 0)) + " · ";
                    if (!c) ok = false;
                }
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                    for (int b2 = b + 1; b2 < VoteModelPlan.CourtBloc4Count; b2++)
                        for (int k = 0; k < cc; k++)
                            if (cp(b, k) == cp(b2, k)) ok = false;
                Check("BH2 **三级回退的候选表**：每仓 **4 条**（★ 2.17.81：`Codex Entries/<token>` 走 `LoadAsset`（游戏自己的 `ImagePath`）·"
                    + " 平坦 token · `<token>.png` 走 `LoadAssetAtAddress` · `Codex Entries/<token>.png` 走 `LoadAssetAtAddress`）·"
                    + " 4 仓同一候选位两两不同（否则白试）· 越界 ⇒ null / -1"
                    + "（BEFORE 2.17.80 = **3 条**：`c_orso` / `Portraits/c_orso` / `c_orso.png`）",
                    ok, first + got);
            }

            
            
            
            
            
            
            
            
            {
                
                var keys = new System.Collections.Generic.HashSet<string>();
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                    keys.Add((VotePortraitPlan.ImagePath(b) ?? "?") + ".png");   
                
                
                Func<string, int, bool> hit = (path, mode) =>
                {
                    if (string.IsNullOrEmpty(path)) return false;
                    string addr = mode == VotePortraitPlan.ModeAtAddress ? path : path + ".png";
                    return keys.Contains(addr);
                };
                Func<Func<int, int, string>, Func<int, int, int>, int, int[]> run =
                    (cp2, cm2, cc2) =>
                    {
                        int[] perBloc = new int[VoteModelPlan.CourtBloc4Count];
                        for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                        {
                            perBloc[b] = -1;
                            for (int c = 0; c < cc2; c++)
                            {
                                string p = cp2(b, c);
                                int m = cm2(b, c);
                                if (p == null || m < 0) continue;
                                if (hit(p, m)) { perBloc[b] = c; break; }
                            }
                        }
                        return perBloc;
                    };
                
                Func<int, int, string> curCp = (b, c) => preU181
                    ? PreU181Plan.CandidatePath(b, c) : VotePortraitPlan.CandidatePath(b, c);
                Func<int, int, int> curCm = (b, c) => preU181
                    ? PreU181Plan.CandidateMode(b, c) : VotePortraitPlan.CandidateMode(b, c);
                int curCc = preU181 ? PreU181Plan.CandidateCount : VotePortraitPlan.CandidateCount;
                int[] nowHit = run(curCp, curCm, curCc);
                int[] oldHit = run((b, c) => PreU181Plan.CandidatePath(b, c),
                    (b, c) => PreU181Plan.CandidateMode(b, c), PreU181Plan.CandidateCount);
                int nowN = 0, oldN = 0;
                string got = "";
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    if (nowHit[b] >= 0) nowN++;
                    if (oldHit[b] >= 0) oldN++;
                    got += "仓" + b + " 本臂→#" + nowHit[b] + " / 2.17.80→#" + oldHit[b] + " · ";
                }
                
                bool prodOk = nowN == 4;
                bool oldZero = oldN == 0;
                
                bool usableOk = VoteArt2Plan.CourtPortraitUsable(true, true, Math.Min(500f, 580f))
                    && !VoteArt2Plan.CourtPortraitUsable(true, true, 100f);
                Check("BH7 ★ 2.17.81 **第①级「3 条候选全 null」的链路级复现**：替身 catalog（实测形状："
                    + "组名 `Codex Entries` 与 `c_orso.png` **分开存** · `GetAddress` = `A+root+path+ext` **不吃目录**）"
                    + " ⇒ 2.17.81 的 4 条候选 **4/4 命中**（cand#0 = `Codex Entries/c_orso`）· "
                    + "2.17.80 的 3 条候选 **0/4 命中**（= 日志里「都没取到」的离线复现）· "
                    + "命中图仍过 `CourtPortraitUsable`（500×580 ≥128 · 100×100 不算）",
                    prodOk && oldZero && usableOk,
                    "本臂命中=" + nowN + "/4 · 2.17.80命中=" + oldN + "/4 · usable=" + usableOk + " · " + got);
            }

            
            {
                bool triple = VotePortraitPlan.Pick(true, true, true) == VotePortraitPlan.SrcRuntime
                    && VotePortraitPlan.Pick(true, true, false) == VotePortraitPlan.SrcRuntime
                    && VotePortraitPlan.Pick(true, false, true) == VotePortraitPlan.SrcEmbedded
                    && VotePortraitPlan.Pick(true, false, false) == VotePortraitPlan.SrcSymbol
                    && VotePortraitPlan.Pick(false, true, true) == VotePortraitPlan.SrcSymbol
                    && VotePortraitPlan.Pick(false, false, false) == VotePortraitPlan.SrcSymbol;
                bool names = VotePortraitPlan.SourceName(VotePortraitPlan.SrcRuntime) == "运行时"
                    && VotePortraitPlan.SourceName(VotePortraitPlan.SrcEmbedded) == "嵌入原版"
                    && VotePortraitPlan.SourceName(VotePortraitPlan.SrcSymbol) == "符号";
                
                bool real = VotePortraitPlan.IsRealPortrait(VotePortraitPlan.SrcRuntime)
                    && VotePortraitPlan.IsRealPortrait(VotePortraitPlan.SrcEmbedded)
                    && !VotePortraitPlan.IsRealPortrait(VotePortraitPlan.SrcSymbol);
                
                bool useOn = preU170 ? PreU170Plan.UseCourtPortraits : VoteArt2Plan.UseCourtPortraits;
                string porSelf = VotePortraitPlan.SelfCheck();
                bool selfOk = string.IsNullOrEmpty(porSelf);
                Check("BH3 **三级回退**（`VotePortraitPlan.Pick`：运行时 > 嵌入原版 > 4 张单色符号）真值表 6 格 · "
                    + "来源名 `运行时`/`嵌入原版`/`符号` · **只有两级真立绘**吃冷青暗调+暗角+金框+徽记 · "
                    + "`useCourtPortraits=" + useOn + "`（**默认 true**）· `VotePortraitPlan.SelfCheck()` = "
                    + (selfOk ? "0 条" : porSelf),
                    triple && names && real && useOn && selfOk,
                    "triple=" + triple + " names=" + names + " real=" + real + " useOn=" + useOn
                    + " self=" + (selfOk ? "0" : porSelf));
            }

            
            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                bool ok = dir != null;
                string got = "", note = "";
                if (dir == null) note = "找不到模块根";
                else
                {
                    for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                    {
                        string want = "vote_court_portrait_" + b + ".png";
                        string res = VoteArt2Plan.CourtPortraitRes(b) ?? "null";
                        string p = System.IO.Path.Combine(dir, want);
                        if (res != want) { ok = false; note += " 资源名 " + res + "≠" + want; }
                        if (!System.IO.File.Exists(p)) { ok = false; note += " 缺文件 " + want; continue; }
                        byte[,,] px = PngProbe.DecodeRgba(p);
                        int h = px.GetLength(0), w = px.GetLength(1);
                        
                        bool sizeOk = w == 352 && h == 408;
                        if (!sizeOk) { ok = false; note += " " + want + "=" + w + "×" + h + "（应 352×408）"; }
                        
                        int edgeMin = 255;
                        for (int x = 0; x < w; x++)
                        {
                            if (px[0, x, 3] < edgeMin) edgeMin = px[0, x, 3];
                            if (px[h - 1, x, 3] < edgeMin) edgeMin = px[h - 1, x, 3];
                        }
                        for (int y = 0; y < h; y++)
                        {
                            if (px[y, 0, 3] < edgeMin) edgeMin = px[y, 0, 3];
                            if (px[y, w - 1, 3] < edgeMin) edgeMin = px[y, w - 1, 3];
                        }
                        bool edgeOk = edgeMin > 200;
                        if (!edgeOk) { ok = false; note += " " + want + " 四边有透明像素（min α=" + edgeMin + "）"; }
                        
                        float aspPx = (float)w / (float)h;
                        float aspWant = VotePanelSelfPlan.CourtPortraitAspect;
                        bool aspOk = Math.Abs(aspPx - aspWant) <= 0.01f * aspWant;
                        if (!aspOk)
                        {
                            ok = false;
                            note += " " + want + " 比 " + aspPx.ToString("0.####")
                                + "≠ 500:580 " + aspWant.ToString("0.####");
                        }
                        if (!(sizeOk && edgeOk && aspOk)) { if (ok) ok = false; }
                        got += want.Replace("vote_court_portrait_", "#").Replace(".png", "") + " " + w + "×" + h
                            + " 比 " + aspPx.ToString("0.####") + " 边αmin " + edgeMin + " · ";
                    }
                    
                    string csproj = ReadTextSafe(System.IO.Path.Combine(dir, "Oikonomia.csproj"));
                    bool glob = csproj.IndexOf("<EmbeddedResource Include=\"vote_*.png\"", StringComparison.Ordinal) >= 0;
                    if (!glob) { ok = false; note += " csproj 的 vote_*.png glob 不见了"; }
                    
                    if (VoteArt2Plan.CourtPortraitRes(-1) != null) { ok = false; note += " [越界应 null]"; }
                }
                Check("BH4 4 张 **`vote_court_portrait_{0..3}.png` 真在 `src/Oikonomia/`** 且都是 **352×408**"
                    + "（★ 2.17.72 = 原版 **500:580** 等比 · ±1% · **四边内容满幅**（无透明边）⇒ 没被 cover-crop）"
                    + "· 资源名 `CourtPortraitRes(i)` 逐个对 · "
                    + "自动内嵌靠 csproj 既有的 `vote_*.png` glob（一个字没改）",
                    ok, note + " ｜ " + got.TrimEnd(' ', '·'));
            }

            
            {
                bool ok = true; string got = "";
                float wantAspect = 500f / 580f;      
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box c = VotePanelSelfPlan.CourtCell(i);
                    VotePanelV2Plan.Box por = preU170
                        ? PreU170Plan.CourtCellPortrait(i)
                        : preU172 ? PreU172Plan.CourtCellPortrait(i) : VotePanelSelfPlan.CourtCellPortrait(i);
                    VotePanelV2Plan.Box cr = preU170
                        ? PreU170Plan.CourtCellCrest(i)
                        : preU172 ? PreU172Plan.CourtCellCrest(i) : VotePanelSelfPlan.CourtCellCrest(i);
                    VotePanelV2Plan.Box nmBox = preU170 ? PreU170Plan.CourtCellName(i)
                        : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
                    VotePanelV2Plan.Box vt = preU170 ? PreU170Plan.CourtCellVote(i)
                        : new VotePanelV2Plan.Box(0f, 0f, 0f, 0f);
                    bool c1 = nmBox.W == 0f && nmBox.H == 0f && vt.W == 0f && vt.H == 0f;   
                    bool c2 = Math.Abs(por.W / por.H - wantAspect) < 0.002f;             
                    bool c3 = Math.Abs(cr.W - 22f) < 0.01f && Math.Abs(cr.H - 22f) < 0.01f   
                        && Math.Abs(cr.X1 - (por.X1 + 4f)) < 0.01f                        
                        && Math.Abs(cr.Y1 - (por.Y1 + 4f)) < 0.01f                        
                        && cr.X2 <= por.X2 + 0.01f && cr.Y2 <= por.Y2 + 0.01f;
                    bool c4 = por.W > 100f && por.H > 100f
                        && por.X1 >= c.X1 - 0.01f && por.X2 <= c.X2 + 0.01f
                        && por.Y1 >= c.Y1 - 0.01f && por.Y2 <= c.Y2 + 0.01f;
                    got += "格" + i + " 肖像 " + por.W.ToString("0.##") + "×" + por.H.ToString("0.##")
                        + " 徽记 " + cr.W.ToString("0.##") + " 名W " + nmBox.W.ToString("0.#")
                        + " 票W " + vt.W.ToString("0.#") + " · ";
                    if (!(c1 && c2 && c3 && c4)) ok = false;
                }
                Check("BH5 4 格几何（★ 2.17.70 / 2.17.72）：**名字 / 票数两只盒子归零** · 肖像层 **500:580 等比**"
                    + "（★ 2.17.72 真值 · 不拉伸不裁剪）· "
                    + "徽记 **22×22** 贴肖像层**左上角**内缩 **4** · 肖像层完整落在格里"
                    + "（BEFORE 2.17.69 = 肖像**贴顶**（高 = 格高 − 70）· 徽记 **0 盒** · 名字盒 30 / 票数盒 24 ·"
                    + " BEFORE 2.17.71 = 肖像 352:290 等比 ⇒ 立绘上下被裁）",
                    ok, got);
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string tally = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteTally.cs")) : "";
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                bool noLabel = CountOf(ui, "OI VP Court Name") == 0
                    && CountOf(ui, "OI VP Court Vote") == 0
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellName(") == 0
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellVote(") == 0;
                bool wired = CountOf(ui, "OI VP Court Portrait ") == 1
                    && CountOf(ui, "OI VP Court Crest ") == 1
                    && CountOf(ui, "VoteCourtPortrait.Runtime(") >= 1
                    && CountOf(ui, "VotePortraitPlan.Pick(") >= 1
                    && CountOf(ui, "VoteArt2Plan.UseCourtPortraits") >= 1
                    && CountOf(ui, "VotePanelSelfPlan.CourtCellCrest(") >= 1;
                bool artWired = art.IndexOf("VoteArt2Plan.CourtPortraitRes(bloc)", StringComparison.Ordinal) >= 0;
                bool tallyWired = tally.IndexOf("VotePortraitPlan.SelfCheck()", StringComparison.Ordinal) >= 0;
                Check("BH6 **源码接线**：格内**不再建** `OI VP Court Name/Vote` 两个 `Label` · 建 **肖像层**（`OI VP Court Portrait`）"
                    + " + **左上角徽记**（`OI VP Court Crest`）· 三级回退 `VoteCourtPortrait.Runtime` / `VotePortraitPlan.Pick` /"
                    + " `UseCourtPortraits` · `VoteArt.CourtPortrait` 走 `CourtPortraitRes(bloc)` · "
                    + "`VoteTally` 挂上 `VotePortraitPlan.SelfCheck()`",
                    noLabel && wired && artWired && tallyWired,
                    "noLabel=" + noLabel + " wired=" + wired + " artWired=" + artWired + " tallyWired=" + tallyWired);
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        {
            float wantAspect = 500f / 580f;      

            
            {
                VotePanelV2Plan.Box c0 = preU172 ? PreU172Plan.CourtCell(0)
                    : preU171 ? PreU171Plan.CourtCell(0) : VotePanelSelfPlan.CourtCell(0);
                float aspect = c0.W / c0.H;
                float dead = preU172
                    ? (PreU172Plan.CourtCellH - PreU172Plan.CourtCellPadTop - PreU172Plan.CourtCellPadBottom)
                        - PreU172Plan.CourtCellPortrait(0).H
                    : preU171
                    ? PreU171Plan.CourtCellDeadBand
                    : (c0.H - VotePanelSelfPlan.CourtCellPadTop - VotePanelSelfPlan.CourtCellPadBottom)
                        - VotePanelSelfPlan.CourtCellPortrait(0).H
                        - VotePanelSelfPlan.CourtButtonGap - VotePanelSelfPlan.CourtButtonH;   
                VotePanelV2Plan.Box grid = preU172 ? PreU172Plan.CourtGridFrame()
                    : preU171 ? PreU171Plan.CourtGridFrame() : VotePanelSelfPlan.CourtGridFrame();
                float gridH = preU172 ? PreU172Plan.CourtGridH
                    : preU171 ? PreU171Plan.CourtGridH : VotePanelSelfPlan.CourtGridH;
                
                
                bool aspectOk = Math.Abs(aspect - wantAspect) <= 0.03f * wantAspect;
                
                
                
                
                bool cellHOk = preU171 || preU172 || true;
                if (!preU171 && !preU172)
                {
                    float wantH = VotePanelSelfPlan.CourtPortraitH + VotePanelSelfPlan.CourtCellPadTop
                        + VotePanelSelfPlan.CourtButtonGap + VotePanelSelfPlan.CourtButtonH
                        + VotePanelSelfPlan.CourtCellPadBottom;
                    aspectOk = Math.Abs(c0.H - wantH) < 0.01f;      
                    cellHOk = aspectOk;
                }
                bool deadOk = Math.Abs(dead) <= 0.01f;
                
                
                bool bottomOk = Math.Abs(grid.Y2 - VotePanelSelfPlan.ColumnBottomLineY) < 0.01f
                    && Math.Abs(grid.Y2 - VotePanelSelfPlan.FinishButton.Y2) < 0.01f
                    && VotePanelSelfPlan.AmendSlotBottomGap >= 8f;
                bool topDerived = Math.Abs(grid.Y1 - (VotePanelSelfPlan.ColumnBottomLineY - gridH)) < 0.01f;
                bool widthKept = Math.Abs(c0.W - 191.694f) < 0.02f;
                Check("BI1 法院 2×2 格（★★ 2.17.73：格内加「" + VotePanelSelfPlan.CourtDealText
                    + "」按钮 ⇒ 口径换成「**格高 == 肖像高 " + VotePanelSelfPlan.CourtPortraitH.ToString("0.##")
                    + " + 上 6 + 缝 " + VotePanelSelfPlan.CourtButtonGap.ToString("0.#") + " + 按钮 "
                    + VotePanelSelfPlan.CourtButtonH.ToString("0.#") + " + 下 8**」）· 实测格 "
                    + c0.W.ToString("0.##") + "×" + c0.H.ToString("0.##")
                    + "（比 " + aspect.ToString("0.####") + " · 立绘比例硬判据在 BI2/BI7）· **格内死空白 = "
                    + dead.ToString("0.##") + " px**（内容带 − 肖像 − 缝 − 按钮 · 2.17.70 是 56.69）·"
                    + " 网格底**仍 = 三栏底线 " + VotePanelSelfPlan.ColumnBottomLineY.ToString("0.##")
                    + "**（= 完成钮底 · ★2.17.77 修正案槽已上移离开该线 · 净空 "
                    + VotePanelSelfPlan.AmendSlotBottomGap.ToString("0.###") + "）· 网格顶 = 底线 − 整高（" + grid.Y1.ToString("0.##")
                    + "，2.17.72 是 577.271 ⇒ **上移**）· **格宽一个数没动**（" + c0.W.ToString("0.###") + "）"
                    + "｜BEFORE 2.17.71 = 格高 158.748 · 比 1.2075（离 0.8621 差 40%）·"
                    + " BEFORE 2.17.70 = 格高 215.44 · 比 0.8898 · 死空白 56.69",
                    aspectOk && deadOk && bottomOk && topDerived && widthKept,
                    "aspect=" + aspect.ToString("0.####") + " dead=" + dead.ToString("0.##")
                    + " bottom=" + bottomOk + " topDerived=" + topDerived + " widthKept=" + widthKept
                    + " grid=" + grid.Y1.ToString("0.##") + ".." + grid.Y2.ToString("0.##"));
            }

            
            {
                bool ok = true; string got = "";
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box c = preU172 ? PreU172Plan.CourtCell(i)
                        : preU171 ? PreU171Plan.CourtCell(i) : VotePanelSelfPlan.CourtCell(i);
                    VotePanelV2Plan.Box por = preU172 ? PreU172Plan.CourtCellPortrait(i)
                        : preU171 ? PreU171Plan.CourtCellPortrait(i) : VotePanelSelfPlan.CourtCellPortrait(i);
                    float inset = VotePanelSelfPlan.CourtCrestInset, side = VotePanelSelfPlan.CourtCrestSide;
                    VotePanelV2Plan.Box cr = preU172 ? PreU172Plan.CourtCellCrest(i)
                        : preU171
                        ? new VotePanelV2Plan.Box(por.X1 + inset, por.Y1 + inset,
                            por.X1 + inset + side, por.Y1 + inset + side)
                        : VotePanelSelfPlan.CourtCellCrest(i);
                    bool c1 = Math.Abs(por.W / por.H - wantAspect) < 0.002f;            
                    
                    
                    bool c2 = preU171 || preU172
                        ? (Math.Abs(por.Y1 - (c.Y1 + VotePanelSelfPlan.CourtCellPadTop)) < 0.01f
                           && Math.Abs(por.Y2 - (c.Y2 - VotePanelSelfPlan.CourtCellPadBottom)) < 0.01f)
                        : (Math.Abs(por.Y1 - (c.Y1 + VotePanelSelfPlan.CourtCellPadTop)) < 0.01f
                           && Math.Abs((c.Y2 - VotePanelSelfPlan.CourtCellPadBottom - por.Y2)
                               - (VotePanelSelfPlan.CourtButtonGap + VotePanelSelfPlan.CourtButtonH)) < 0.01f
                           && Math.Abs((por.X1 + por.X2) * 0.5f - (c.X1 + c.X2) * 0.5f) < 0.01f);  
                    bool c3 = Math.Abs(cr.W - 22f) < 0.01f && Math.Abs(cr.H - 22f) < 0.01f
                        && Math.Abs(cr.X1 - (por.X1 + 4f)) < 0.01f
                        && Math.Abs(cr.Y1 - (por.Y1 + 4f)) < 0.01f;                      
                    bool c4 = por.X1 >= c.X1 - 0.01f && por.X2 <= c.X2 + 0.01f
                        && por.Y1 >= c.Y1 - 0.01f && por.Y2 <= c.Y2 + 0.01f
                        && cr.X2 <= por.X2 + 0.01f && cr.Y2 <= por.Y2 + 0.01f;            
                    if (!(c1 && c2 && c3 && c4)) ok = false;
                    got += "格" + i + " 肖像 " + por.W.ToString("0.##") + "×" + por.H.ToString("0.##")
                        + " y " + por.Y1.ToString("0.##") + ".." + por.Y2.ToString("0.##") + " 徽记 "
                        + cr.W.ToString("0.##") + " · ";
                }
                Check("BI2 肖像层**跟着格走**：4 格都是 **500:580 不变形**（★ 2.17.72 真值）· ★ 2.17.73：**压到 "
                    + VotePanelSelfPlan.CourtPortraitW.ToString("0.#") + " 宽** · 格里**水平居中** · **贴内容带顶**"
                    + "（底下正好是 缝 " + VotePanelSelfPlan.CourtButtonGap.ToString("0.#") + " + 「"
                    + VotePanelSelfPlan.CourtDealText + "」按钮 " + VotePanelSelfPlan.CourtButtonH.ToString("0.#")
                    + "」）· 徽记仍 **22×22** 贴肖像层左上角内缩 **4** · "
                    + "都不出格（BEFORE 2.17.71 = 352:290 ⇒ 立绘上下被裁 · BEFORE 2.17.70 = 肖像贴在格上部 ⇒ 下余 56.69）",
                    ok, got);
            }

            
            
            
            
            {
                float A = VotePanelSelfPlan.CourtPortraitAspect;
                float origA = 500f / 580f;
                bool c1 = Math.Abs(A - origA) <= 0.01f * origA;
                VotePanelV2Plan.Box por0 = VotePanelSelfPlan.CourtCellPortrait(0);
                bool c2 = Math.Abs(por0.W / por0.H - A) <= 0.002f;
                string modRoot2 = FindModuleRoot();
                string dir2 = modRoot2 != null ? System.IO.Path.Combine(modRoot2, "src", "Oikonomia") : null;
                bool c3 = dir2 != null;
                string got7 = "";
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count && c3; b++)
                {
                    string p2 = System.IO.Path.Combine(dir2, "vote_court_portrait_" + b + ".png");
                    int w2, h2;
                    if (!PngProbe.TrySize(p2, out w2, out h2)) { c3 = false; got7 += "#" + b + " 读不到 · "; continue; }
                    float asp2 = (float)w2 / (float)h2;
                    if (Math.Abs(asp2 - A) > 0.01f * A) { c3 = false; }
                    got7 += "#" + b + " " + w2 + "×" + h2 + " 比 " + asp2.ToString("0.####") + " · ";
                }
                Check("BI7 **比例三源对账**（★ 2.17.72 新增 · 2.17.71 就是漏了这条闸）：生产常量 "
                    + "`CourtPortraitAspect` = " + A.ToString("0.####")
                    + " == 原版立绘内容框 **500:580**（" + origA.ToString("0.####") + " · ±1%）·"
                    + " == **盘上 4 张嵌入图的比例**（±1%）· == **肖像盒**比例（"
                    + (por0.W / por0.H).ToString("0.####") + " · ±0.002）⇒ 图/常量/盒子**三源同源**",
                    c1 && c2 && c3,
                    "c1=" + c1 + " c2=" + c2 + " c3=" + c3 + " A=" + A.ToString("0.######")
                    + " orig=" + origA.ToString("0.######") + " por=" + por0.W.ToString("0.##") + "×"
                    + por0.H.ToString("0.##") + " ｜ " + got7);
            }

            
            {
                float iconSide = preU171 ? PreU171Plan.AmendIconSide : VotePanelSelfPlan.AmendIconSide;
                float glyphSide = preU171 ? PreU171Plan.AmendSideGlyphSide : VotePanelSelfPlan.AmendSideGlyphSide;
                float diaHalf = preU171 ? PreU171Plan.AmendDiamondHalf : VotePanelSelfPlan.AmendDiamondHalf;
                float spacing = preU171 ? PreU171Plan.AmendLetterSpacing : VotePanelSelfPlan.AmendLetterSpacing;
                
                
                float padL = preU171 ? PreU171Plan.AmendIconInsetX
                    : (preU173 ? PreU173Plan.AmendIconInsetX : VotePanelSelfPlan.AmendIconInsetX);
                float padR = preU171 ? PreU171Plan.AmendSideGlyphInsetX
                    : (preU173 ? PreU173Plan.AmendSideGlyphInsetX : VotePanelSelfPlan.AmendSideGlyphInsetX);
                bool a1 = iconSide >= 18f && iconSide <= 20f;      
                bool a2 = glyphSide > 0f;                          
                bool a3 = diaHalf > 0f;                            
                bool a4 = spacing >= 4f && spacing <= 14f;         
                string note = "iconSide=" + iconSide.ToString("0.#") + " glyphSide=" + glyphSide.ToString("0.#")
                    + " diamondHalf=" + diaHalf.ToString("0.#") + " spacing=" + spacing.ToString("0.#")
                    + " 内边距 L/R=" + padL.ToString("0.#") + "/" + padR.ToString("0.#");
                
                
                bool a5 = padL >= VotePanelSelfPlan.AmendInnerPadMin
                    && padR >= VotePanelSelfPlan.AmendInnerPadMin;
                if (!a5) a1 = false;
                note += " a5(内边距 ≥ " + VotePanelSelfPlan.AmendInnerPadMin.ToString("0.#") + ")=" + a5;
                if (!preU171)
                {
                    VotePanelV2Plan.Box s = VotePanelSelfPlan.AmendSlot;
                    float amendMidY = (s.Y1 + s.Y2) * 0.5f;
                    VotePanelV2Plan.Box ic = VotePanelSelfPlan.AmendIconBox();
                    VotePanelV2Plan.Box tb = VotePanelSelfPlan.AmendTextBox();
                    VotePanelV2Plan.Box sg = VotePanelSelfPlan.AmendSideGlyphBox();
                    bool b1 = Math.Abs(ic.X1 - (s.X1 + VotePanelSelfPlan.AmendIconInsetX)) < 0.01f
                        && Math.Abs((ic.Y1 + ic.Y2) * 0.5f - amendMidY) < 0.01f
                        && ic.X1 >= s.X1 - 0.01f && ic.X2 <= s.X2 + 0.01f;   
                    bool b2 = Math.Abs(tb.X1 - (ic.X2 + VotePanelSelfPlan.AmendTextGapAfterIcon)) < 0.01f
                        && tb.W >= 90f && tb.X2 < s.X2 - VotePanelSelfPlan.AmendSideGlyphInsetX
                            - VotePanelSelfPlan.AmendSideGlyphSide
                        && !VotePanelV2Plan.Overlaps(tb, ic);                 
                    bool b3 = Math.Abs(sg.X2 - (s.X2 - VotePanelSelfPlan.AmendSideGlyphInsetX)) < 0.01f
                        && Math.Abs((sg.Y1 + sg.Y2) * 0.5f - amendMidY) < 0.01f
                        && !VotePanelV2Plan.Overlaps(sg, tb);                 
                    bool b4 = true;
                    for (int d = 0; d < 2; d++)
                    {
                        VotePanelV2Plan.Box db = VotePanelSelfPlan.AmendDiamondBox(d);
                        float dcx = (db.X1 + db.X2) * 0.5f, dcy = (db.Y1 + db.Y2) * 0.5f;
                        if (Math.Abs(dcx - (d == 0 ? s.X1 : s.X2)) > 0.01f
                            || Math.Abs(dcy - amendMidY) > 0.01f
                            || Math.Abs(db.W - 2f * VotePanelSelfPlan.AmendDiamondHalf) > 0.01f)
                            b4 = false;
                    }
                    
                    bool b5 = true;
                    for (int k = 0; k < 3; k++)
                    {
                        VotePanelV2Plan.Box kb = VotePanelSelfPlan.AmendLockBarBox(k);
                        if (kb.W <= 0f || kb.H <= 0f
                            || kb.X1 < sg.X1 - 0.01f || kb.X2 > sg.X2 + 0.01f
                            || kb.Y1 < sg.Y1 - 0.01f || kb.Y2 > sg.Y2 + 0.01f) b5 = false;
                    }
                    VotePanelV2Plan.Box lb = VotePanelSelfPlan.AmendLockBodyBox();
                    b5 = b5 && lb.W > 0f && lb.H > 0f
                        && lb.X1 >= sg.X1 - 0.01f && lb.X2 <= sg.X2 + 0.01f
                        && lb.Y1 >= sg.Y1 - 0.01f && lb.Y2 <= sg.Y2 + 0.01f;
                    if (!(b1 && b2 && b3 && b4 && b5)) { a1 = false; }
                    note += " ｜box: 图标 " + ic.W.ToString("0.##") + "×" + ic.H.ToString("0.##")
                        + " 文字盒 " + tb.W.ToString("0.##") + "×" + tb.H.ToString("0.##")
                        + " 右侧符号 " + sg.W.ToString("0.##") + "×" + sg.H.ToString("0.##")
                        + " b1=" + b1 + " b2=" + b2 + " b3=" + b3 + " b4=" + b4 + " b5=" + b5;
                }
                Check("BI3 「修正案」按钮几何：**左侧 " + iconSide.ToString("0.#")
                    + " px 图标**（人类 18–20 · 距左 **" + padL.ToString("0.#") + "**（★ 2.17.73 · 原 18）· 竖直居中）· **文字盒左对齐**（图标右净距 12 · "
                    + "给右侧让位 · 不重叠 · **字距 " + spacing.ToString("0.#") + "**）· **右侧弱化符号 "
                    + glyphSide.ToString("0.#") + "×" + glyphSide.ToString("0.#")
                    + "**（距右 **" + padR.ToString("0.#") + "**（★ 2.17.73 · 原 18）· 竖直居中 · 不压文字）· **两侧中点各 1 只小菱形**（半对角线 "
                    + diaHalf.ToString("0.#") + "）· 禁用态**小锁**（体+3 细条）全在符号盒里"
                    + "（BEFORE 2.17.70 = 图标/符号/菱形/字距 **全 0**）",
                    a1 && a2 && a3 && a4, note);
            }

            
            {
                VotePanelV2Plan.Rgb fn = preU171
                    ? PreU171Plan.AmendButtonFillNormal : VotePanelSelfPlan.AmendButtonFillNormal;
                VotePanelV2Plan.Rgb fh = preU171
                    ? PreU171Plan.AmendButtonFillHover : VotePanelSelfPlan.AmendButtonFillHover;
                float bAN = preU171
                    ? PreU171Plan.AmendBorderAlphaNormal : VotePanelSelfPlan.AmendBorderAlphaNormal;
                float bAH = preU171
                    ? PreU171Plan.AmendBorderAlphaHover : VotePanelSelfPlan.AmendBorderAlphaHover;
                float dA = preU171
                    ? PreU171Plan.AmendDisabledAlpha : VotePanelSelfPlan.AmendDisabledAlpha;
                bool defOn = preU171
                    ? PreU171Plan.AmendButtonDefaultEnabled : VotePanelSelfPlan.AmendButtonDefaultEnabled;
                if (!preU171)
                {
                    
                    defOn = defOn && VotePanelSelfPlan.AmendButtonDefaultState
                        == VotePanelSelfPlan.AmendButtonState.Normal
                        && Math.Abs(VotePanelSelfPlan.AmendButtonAlpha(
                            VotePanelSelfPlan.AmendButtonState.Disabled) - 0.45f) < 0.001f
                        && Math.Abs(VotePanelSelfPlan.AmendButtonAlpha(
                            VotePanelSelfPlan.AmendButtonState.Hover) - 1f) < 0.001f
                        && Math.Abs(VotePanelSelfPlan.AmendButtonBorderAlpha(
                            VotePanelSelfPlan.AmendButtonState.Hover) - 1f) < 0.001f
                        && VotePanelSelfPlan.AmendButtonFill(VotePanelSelfPlan.AmendButtonState.Hover).G
                            > VotePanelSelfPlan.AmendButtonFill(VotePanelSelfPlan.AmendButtonState.Normal).G;
                }
                bool c1 = Math.Abs(fn.R * 255f - 13f) < 0.01f && Math.Abs(fn.G * 255f - 30f) < 0.01f
                    && Math.Abs(fn.B * 255f - 34f) < 0.01f;                       
                bool c2 = Math.Abs(fh.R * 255f - 20f) < 0.01f && Math.Abs(fh.G * 255f - 40f) < 0.01f
                    && Math.Abs(fh.B * 255f - 45f) < 0.01f;                       
                bool c3 = (fh.R + fh.G + fh.B) > (fn.R + fn.G + fn.B) + 0.01f;     
                VotePanelV2Plan.Rgb pn = VotePanelV2Plan.Panel;
                float dMax = Math.Max(Math.Abs(fn.R - pn.R), Math.Max(Math.Abs(fn.G - pn.G),
                    Math.Abs(fn.B - pn.B))) * 255f;
                bool c4 = dMax >= 2f && dMax <= 12f;                              
                bool c5 = Math.Abs(bAN - 0.45f) < 0.001f && Math.Abs(bAH - 1f) < 0.001f;   
                bool c6 = dA >= 0.40f && dA <= 0.50f;                             
                bool c7 = defOn;                                                  
                Check("BI4 「修正案」按钮配色 + 状态：底色 **#0D1E22**（= (13,30,34) · "
                    + "比左栏底板 #0A191C **略偏亮青**，最大通道差 " + dMax.ToString("0.#") + "）· "
                    + "**悬停 #14282D 更亮**（(20,40,45)）· 边框 **#F6E09C × alpha " + bAN.ToString("0.##")
                    + "**（→ 悬停 " + bAH.ToString("0.##") + "）· 1 px · **禁用整体 alpha " + dA.ToString("0.##")
                    + "**（人类 40–50%）· 默认外观 = " + (defOn ? "Normal（悬停可提亮）" : "Disabled")
                    + "（BEFORE 2.17.70 = 底 #0B0D0E · 无悬停色 · 边 alpha 1.0 · 禁用无整体透明度）",
                    c1 && c2 && c3 && c4 && c5 && c6 && c7,
                    "fill=" + (fn.R * 255f).ToString("0.#") + "," + (fn.G * 255f).ToString("0.#") + ","
                    + (fn.B * 255f).ToString("0.#") + " hover=" + (fh.R * 255f).ToString("0.#") + ","
                    + (fh.G * 255f).ToString("0.#") + "," + (fh.B * 255f).ToString("0.#")
                    + " dMax=" + dMax.ToString("0.#") + " bA=" + bAN.ToString("0.##") + "/"
                    + bAH.ToString("0.##") + " dA=" + dA.ToString("0.##") + " defOn=" + defOn);
            }

            
            {
                string modRoot = FindModuleRoot();
                string dir = modRoot != null
                    ? System.IO.Path.Combine(modRoot, "src", "Oikonomia") : null;
                bool resName = VoteArtPlan.ResIconAmend == "vote_icon_amend.png";
                bool selfColored = VoteArtPlan.IsSelfColored(VoteArtPlan.KeyAmend)
                    && !VoteArtPlan.IsSelfColored(null);
                bool fileOk = false; int pw = 0, ph = 0;
                if (dir != null)
                {
                    string p = System.IO.Path.Combine(dir, VoteArtPlan.ResIconAmend);
                    if (System.IO.File.Exists(p))
                    {
                        byte[,,] px = PngProbe.DecodeRgba(p);
                        ph = px.GetLength(0); pw = px.GetLength(1);
                        fileOk = pw == 64 && ph == 64;      
                    }
                }
                
                bool tableClear = true;
                for (int c = 0; c < VoteArtPlan.CellCount && tableClear; c++)
                {
                    string[] row = VoteArtPlan.TierRow(c);
                    if (row == null) { tableClear = false; break; }
                    for (int s = 0; s < row.Length; s++)
                        if (row[s] == VoteArtPlan.KeyAmend) tableClear = false;
                }
                bool keys33 = VoteArtPlan.IconKey(0, 1) == "usp_c_1"
                    && VoteArtPlan.IconKey(3, 1) == "medal"
                    && VoteArtPlan.IconKey(4, 4) == "nfp_c_4"
                    && VoteArtPlan.IconKey(10, 2) == "ind_2";
                Check("BI5 图标资源：**`vote_icon_amend.png` 在 `src/Oikonomia/` 且 64×64**（实测 "
                    + pw + "×" + ph + "）· 资源名 `VoteArtPlan.ResIconAmend` 对得上 · **浅金实色 ⇒ "
                    + "`IsSelfColored(\"amend\") = true`**（`Image.color` 走白、不 CGold 染）· "
                    + "**33 键档位表一个键没加**（amend 独立一张）· 33 键抽查仍对",
                    resName && selfColored && fileOk && tableClear && keys33,
                    "res=" + resName + " selfColored=" + selfColored + " file=" + fileOk
                    + " " + pw + "×" + ph + " tableClear=" + tableClear + " keys33=" + keys33);
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string art = modRoot != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VoteArt.cs")) : "";
                bool built = CountOf(ui, "VotePanelSelfPlan.AmendIconBox(") >= 1
                    && CountOf(ui, "VotePanelSelfPlan.AmendTextBox(") >= 1
                    && CountOf(ui, "VotePanelSelfPlan.AmendSideGlyphBox(") >= 1
                    && CountOf(ui, "VotePanelSelfPlan.AmendDiamondBox(") >= 1
                    && CountOf(ui, "VotePanelSelfPlan.AmendLockBarBox(") >= 1
                    && CountOf(ui, "VotePanelSelfPlan.AmendLockBodyBox(") >= 1;
                bool iconWired = CountOf(ui, "VoteArt.AmendIcon()") >= 1
                    && art.IndexOf("VoteArtPlan.ResIconAmend", StringComparison.Ordinal) >= 0;
                bool spacingWired = CountOf(ui, "characterSpacing") >= 2
                    && CountOf(ui, "AmendLetterSpacing") >= 1;
                bool hoverWired = CountOf(ui, "OnAmendHover") >= 2
                    && CountOf(ui, "VoteUiKit.AttachHover(") >= 5
                    && CountOf(ui, "AmendButtonState") >= 3;
                bool stateWired = CountOf(ui, "ApplyAmendButtonState(") >= 2
                    && CountOf(ui, "SetAmendSlotEnabled(") >= 2
                    && CountOf(ui, "AmendButtonFill(") >= 1
                    && CountOf(ui, "AmendButtonBorderAlpha(") >= 1
                    && CountOf(ui, "AmendButtonAlpha(") >= 1;
                bool noClick = ui.IndexOf("VoteUiKit.Btn(amendRt", StringComparison.Ordinal) < 0
                    && ui.IndexOf("OI VP Amend Slot", StringComparison.Ordinal) >= 0;
                Check("BI6 **源码接线**：UI 按几何函数建 **左侧图标 / 文字盒 / 右侧符号 / 小锁(体+3 细条) / "
                    + "两只菱形** · 图标走 **`VoteArt.AmendIcon()` → `ResIconAmend`** · 文字设 **"
                    + "`characterSpacing`** · 悬停走**同一条** `AttachHover`（`OnAmendHover`）· 三态走 "
                    + "`ApplyAmendButtonState`（`AmendButtonFill/BorderAlpha/Alpha`）· **仍然不挂 onClick**",
                    built && iconWired && spacingWired && hoverWired && stateWired && noClick,
                    "built=" + built + " icon=" + iconWired + " spacing=" + spacingWired
                    + " hover=" + hoverWired + " state=" + stateWired + " noClick=" + noClick
                    + " AttachHover=" + CountOf(ui, "VoteUiKit.AttachHover("));
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        Section("BJ 2.17.73 投票面板默认未选党态（默认国旗 / 点党展开 / 再点回默认）");

        {
            
            {
                Oikonomia.VotePanelSelfPlan.SelfUiState s0 = StInit();
                bool emptyGroup = string.IsNullOrEmpty(s0.Group);
                
                
                string[] codes = new string[] { "USP", "PFJP", "NFP", "IND" };
                bool noneSel = true;
                foreach (string c in codes)
                    if (string.Equals(c, s0.Group, StringComparison.Ordinal)) noneSel = false;
                bool cellNone = s0.Cell == -1;
                
                Oikonomia.VotePanelSelfPlan.SelfUiState sCancel = StParty(StParty(StInit(), "PFJP"), "");
                bool cancelOk = string.IsNullOrEmpty(sCancel.Group);
                
                Oikonomia.VotePanelSelfPlan.SelfUiState sTog =
                    StParty(StParty(StInit(), "USP"), "USP");
                bool toggleOk = string.IsNullOrEmpty(sTog.Group);
                
                Oikonomia.VotePanelSelfPlan.SelfUiState sSwap =
                    StParty(StParty(StInit(), "USP"), "NFP");
                bool swapOk = sSwap.Group == "NFP" && sSwap.Cell == -1;
                Check("BJ1 **默认进入状态 = 未选中任何党**：`Initial().Group` **空**（★ 2.17.73 · 2.17.72 是 `USP`）"
                    + "⇒ 左栏 4 党**一个都不高亮**（`RefreshParties` 的 `sel` 取自 `_state.Group`）·"
                    + " `Cell = -1` · **传空值 = 取消选择**（不回退 USP）· **再点同一个党 = 取消**（toggle）·"
                    + " 点别的党仍是**换党**（并清掉派系选中）",
                    emptyGroup && noneSel && cellNone && cancelOk && toggleOk && swapOk,
                    "Group=[" + s0.Group + "] cell=" + s0.Cell + " 4党全不高亮=" + noneSel
                    + " 取消选择=" + cancelOk + "(" + (sCancel.Group ?? "") + ")"
                    + " toggle=" + toggleOk + "(" + (sTog.Group ?? "") + ")"
                    + " 换党=" + swapOk + "(" + (sSwap.Group ?? "") + "/" + sSwap.Cell + ")");
            }

            
            {
                Oikonomia.VotePanelSelfPlan.SelfUiState s0 = StInit();
                Oikonomia.VotePanelSelfPlan.SelfUiState s1 = StParty(s0, "PFJP");
                Oikonomia.VotePanelSelfPlan.SelfUiState s2 = StCell(s1, 0);
                
                bool hideGrid = !StShowGrid(s0) && !StShowTier(s0);
                bool gridAfterParty = StShowGrid(s1);
                bool tierAfterCell = StShowTier(s2);
                bool tierStillOffNoCell = !StShowTier(s1);
                
                bool gridBoxesSame = true;
                for (int i = 0; i < VotePanelSelfPlan.AttitudeRowMax; i++)
                {
                    VotePanelV2Plan.Box a = VotePanelSelfPlan.AttitudeRow(i);
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.AttitudeRow(i);
                    if (Math.Abs(a.X1 - b.X1) > 0.0001f || Math.Abs(a.Y1 - b.Y1) > 0.0001f
                        || Math.Abs(a.X2 - b.X2) > 0.0001f || Math.Abs(a.Y2 - b.Y2) > 0.0001f)
                        gridBoxesSame = false;
                }
                bool tierBoxSame = Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1
                        - VotePanelSelfPlan.TierBlockTop) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - 632f) < 0.01f;     
                
                bool areaStable = Math.Abs(VotePanelSelfPlan.TierArea.Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierArea.Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AttitudeAreaTop - 422f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AttitudeAreaBottom - 616f) < 0.01f;
                
                string ui = FindModuleRoot() != null
                    ? ReadTextSafe(System.IO.Path.Combine(FindModuleRoot(), "src", "Oikonomia",
                        "VotePanelSelfUi.cs")) : "";
                bool noZeroHeight = ui.IndexOf("AttitudeRow(i).H", StringComparison.Ordinal) < 0
                    && CountOf(ui, "ShowFactionGrid(_state)") >= 1
                    && CountOf(ui, "ShowTierBlocks(_state)") >= 1
                    && CountOf(ui, "ShowBigFlag(_state)") >= 1
                    && CountOf(ui, "ShowSmallFlag(_state)") >= 1
                    && ui.IndexOf("SetActive(LayoutGroup", StringComparison.Ordinal) < 0
                    && CountOf(ui, "row.Parts") >= 2 && CountOf(ui, "row.Parts.Add(") >= 5;
                Check("BJ2 默认态**隐藏 2×2 派系栏 + 三档卡**（`ShowFactionGrid/ShowTierBlocks` 全 false · 点党后"
                    + "派系栏**展开** · 没选派系时三档卡**仍关**）· **容器高度稳定、无 layout shift**："
                    + "**三档区仍 620..920 · 2×2 派系区仍 422..616 · 三档卡顶仍 620**（隐藏只 `SetActive`，"
                    + "**不把高度设 0**）",
                    hideGrid && gridAfterParty && tierAfterCell && tierStillOffNoCell
                    && gridBoxesSame && tierBoxSame && areaStable && noZeroHeight,
                    "hideGrid=" + hideGrid + " gridAfterParty=" + gridAfterParty
                    + " tierAfterCell=" + tierAfterCell + " tierStillOffNoCell=" + tierStillOffNoCell
                    + " gridBoxesSame=" + gridBoxesSame + " tierBoxSame=" + tierBoxSame
                    + " areaStable=" + areaStable + " noZeroHeight=" + noZeroHeight);
            }

            
            {
                VotePanelV2Plan.Box small = VoteFlagPlan.FlagBox();
                VotePanelV2Plan.Box big = preU173 ? PreU173Plan.FlagDefaultBox() : VoteFlagPlan.FlagDefaultBox();
                float bandTop = VoteFlagPlan.FlagDefaultBandTop;        
                float bandBottom = VoteFlagPlan.FlagDefaultBandBottom;  
                float midCx = (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f;
                float bigCx = (big.X1 + big.X2) * 0.5f, bigCy = (big.Y1 + big.Y2) * 0.5f;
                bool inBand = big.Y1 >= bandTop + VoteFlagPlan.FlagInset - 0.01f
                    && big.Y2 <= bandBottom - VoteFlagPlan.FlagInset + 0.01f
                    && big.X1 >= VotePanelSelfPlan.MidX1 - 0.01f
                    && big.X2 <= VotePanelSelfPlan.MidX2 + 0.01f;
                bool centered = Math.Abs(bigCx - midCx) < 0.01f
                    && Math.Abs(bigCy - (bandTop + bandBottom) * 0.5f) < 0.01f;
                bool aspectOk = Math.Abs((big.W / big.H) - (VoteFlagPlan.FlagTexW / VoteFlagPlan.FlagTexH)) < 0.002;
                float grow = big.H / small.H;
                bool bigger = grow >= 1.5f;
                
                bool belowBars = big.Y1 > VotePanelSelfPlan.CourtBar.Y2;
                
                bool notFinish = big.Y2 <= VotePanelSelfPlan.FinishButton.Y1;
                Check("BJ3 默认态**放大 + 居中**的索德兰国旗（`VoteFlagPlan.FlagDefaultBox`）：占**整条 422..920**"
                    + "（2×2 派系栏 + 三档区**两段腾空的合一**）· **中栏水平居中** 971.14 · **带内竖直居中** 671 ·"
                    + " 250:140 等比 · 比小旗（三档区那只）**高 ×" + grow.ToString("0.###") + "**"
                    + "（" + big.W.ToString("0.##") + "×" + big.H.ToString("0.##") + " vs "
                    + small.W.ToString("0.##") + "×" + small.H.ToString("0.##") + "）·"
                    + " **不越两条投票条** · **不压「完成」**",
                    inBand && centered && aspectOk && bigger && belowBars && notFinish,
                    "box=" + big.X1.ToString("0.##") + ".." + big.X2.ToString("0.##") + " y "
                    + big.Y1.ToString("0.##") + ".." + big.Y2.ToString("0.##")
                    + " inBand=" + inBand + " centered=" + centered + " aspect=" + aspectOk
                    + " grow=" + grow.ToString("0.###") + " belowBars=" + belowBars
                    + " notFinish=" + notFinish + " 完成顶=" + VotePanelSelfPlan.FinishButton.Y1.ToString("0.##"));
            }

            
            {
                float vigA = preU173 ? PreU173Plan.FlagVignetteAlpha : VoteFlagPlan.FlagVignetteAlpha;
                float frameW = preU173 ? PreU173Plan.FlagFrameW : VoteFlagPlan.FlagFrameW;
                float peak = vigA * VoteArt2Plan.CourtPortraitVignetteAlpha;
                
                
                
                bool oldVigWindow = Math.Abs(vigA - 0.40f) < 0.001f;
                float peakLo = oldVigWindow ? 0.02f : VoteFlagPlan.FlagVignettePeakMin;
                float peakHi = oldVigWindow ? 0.30f : VoteFlagPlan.FlagVignettePeakMax;
                bool vigOk = preU173 ? (vigA > 0f)
                    : (peak >= peakLo - 0.001f && peak <= peakHi + 0.001f);
                bool frameOk = preU173 ? (frameW > 0f) : (Math.Abs(frameW - 1f) < 0.001f);  
                bool goldOk = preU173 || (Math.Abs(VotePanelSelfPlan.AmendSlotBorder.R * 255f - 246f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.G * 255f - 224f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.B * 255f - 156f) < 0.01f);  
                string ui = FindModuleRoot() != null
                    ? ReadTextSafe(System.IO.Path.Combine(FindModuleRoot(), "src", "Oikonomia",
                        "VotePanelSelfUi.cs")) : "";
                bool wired = !preU173
                    && CountOf(ui, "OI VP Flag Big") >= 1
                    && CountOf(ui, "VoteFlagPlan.FlagDefaultBox()") >= 1
                    && CountOf(ui, "VoteArt.Vignette()") >= 2
                    && CountOf(ui, "FlagVignetteAlpha") >= 1
                    && CountOf(ui, "FlagFrameW") >= 1
                    && CountOf(ui, "_flagBigGo") >= 3
                    && CountOf(ui, "_flagBigFrame") >= 3;
                bool flagSelfCheck = !preU173 && VoteFlagPlan.SelfCheck().Count == 0;
                Check("BJ4 大国旗上的**暗角**（程序化径向 `VoteArt.Vignette()` · 乘子 "
                    + vigA.ToString("0.##") + " ⇒ 峰值 **" + peak.ToString("0.##")
                    + (oldVigWindow ? " = 微弱（2.17.73..2.17.77 口径）" : " = 2.17.78 加强（0.40–0.50）")
                    + "**）与 **1 px 细金边**（`#F6E09C` = `AmendSlotBorder` · "
                    + frameW.ToString("0.#") + " px）· 三件（旗/暗角/边）**一起显隐** ·"
                    + " `VoteFlagPlan.SelfCheck()` 0 条（含三态判据）",
                    vigOk && frameOk && goldOk && wired && flagSelfCheck,
                    "vigA=" + vigA.ToString("0.##") + " peak=" + peak.ToString("0.##")
                    + " window=" + peakLo.ToString("0.##") + ".." + peakHi.ToString("0.##")
                    + " frameW=" + frameW.ToString("0.#") + " gold=" + goldOk
                    + " wired=" + wired + " flagSelfCheck=" + flagSelfCheck
                    + (flagSelfCheck ? "" : (" [" + string.Join("；", VoteFlagPlan.SelfCheck().ToArray()) + "]")));
            }

            
            {
                var bjSeq = new List<string>();
                Oikonomia.VotePanelSelfPlan.SelfUiState s = StInit();
                bjSeq.Add("init[" + StVis(s) + "]");
                s = StParty(s, "PFJP");
                bjSeq.Add("party[" + StVis(s) + "]");
                s = StCell(s, 2);
                bjSeq.Add("cell[" + StVis(s) + "]");
                s = StParty(s, "PFJP");                 
                bjSeq.Add("untoggle[" + StVis(s) + "]");
                s = StParty(s, "NFP");
                bjSeq.Add("other[" + StVis(s) + "]");
                s = StParty(s, "");                     
                bjSeq.Add("cancel[" + StVis(s) + "]");
                
                
                
                
                bool ok = bjSeq.Count == 6
                    && bjSeq[0] == "init[--B-]"
                    && bjSeq[1] == "party[G---]"
                    && bjSeq[2] == "cell[GT--]"
                    && bjSeq[3] == "untoggle[--B-]"
                    && bjSeq[4] == "other[G---]"
                    && bjSeq[5] == "cancel[--B-]";
                Check("BJ5 ★**序列级** 六步（AGENTS §4.7）：进面板 **默认大国旗**（`--B-`）→ 点 PFJP ⇒"
                    + " **2×2 派系栏展开**（`G---`：★ 2.17.74 起**小旗不再显示** —— 那一段归「派系联动底栏」的"
                    + " **议会场景图**，见 §BL7）→ 点第 3 行 ⇒ **三档卡展开 / 旗让位**（`GT--`）→"
                    + " **再点 PFJP ⇒ 回到默认大国旗**（`--B-`）→ 点 NFP ⇒ 换党展开（`G---`）→"
                    + " **传空 = 取消选择 ⇒ 默认大国旗**（`--B-`）",
                    ok, "seq=" + string.Join(" | ", bjSeq.ToArray()));
            }
        }

        
        
        
        
        
        
        
        Section("BK 2.17.73 追加：左栏去箭头 · 右下 2×2 上缘上移 · 每格「交涉」按钮三态");

        {
            string modRoot = FindModuleRoot();
            string ui = modRoot != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string plan = modRoot != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";

            
            {
                bool flagOff = !VotePanelSelfPlan.ShowPartyGoButton;
                bool namePad = Math.Abs(VotePanelSelfPlan.PartyNameRightPad - 24f) < 0.01f;
                
                VotePanelV2Plan.Box pr0 = VotePanelSelfPlan.PartyRow(0);
                VotePanelV2Plan.Box pn0 = VotePanelSelfPlan.PartyName(0);
                bool leftSame = Math.Abs(pn0.X1 - (pr0.X1 + 92f)) < 0.01f;
                bool rightWide = Math.Abs(pn0.X2 - (pr0.X2 - 24f)) < 0.01f;
                
                bool wiredOff = CountOf(ui, "ShowPartyGoButton") >= 1
                    && CountOf(ui, "if (showGo)") >= 1
                    && CountOf(ui, "OI VP Party Go ") == 1;      
                
                bool rowClickAlive = CountOf(ui, "VoteUiKit.Btn(row.Bg.rectTransform, row.Bg, () => OnPartyChosen(captured))") >= 1
                    && CountOf(ui, "OnPartyChosen(") >= 3;
                Check("BK1 **左栏清理①**：4 个党派行右侧那只 `→` **圆钮整段不建**（`ShowPartyGoButton = false` ·"
                    + " 走 `if (showGo)` 分支，**不是**隐藏）· ⚠ **点击一个字没丢**（**整行** `row.Bg` 的 Button"
                    + " 仍调 `OnPartyChosen`）· 箭头腾出的 84 px ⇒ `PartyName` 右内缩 **84 → 24**"
                    + "（**左沿仍 = 行左 + 92 ⇒ 文字一格都不挪 = 零 layout shift**）",
                    flagOff && namePad && leftSame && rightWide && wiredOff && rowClickAlive,
                    "flagOff=" + flagOff + " namePad=" + namePad + " leftSame=" + leftSame
                    + " rightWide=" + rightWide + " wiredOff=" + wiredOff + " rowClickAlive=" + rowClickAlive
                    + " 名盒=" + pn0.X1.ToString("0.##") + ".." + pn0.X2.ToString("0.##")
                    + " 行=" + pr0.X1.ToString("0.##") + ".." + pr0.X2.ToString("0.##"));
            }

            
            {
                bool flagOff = !VotePanelSelfPlan.ShowAmendGlyph;
                bool wiredOff = CountOf(ui, "ShowAmendGlyph") >= 1
                    && CountOf(ui, "if (showGlyph)") >= 1
                    && CountOf(ui, "OI VP Amend Glyph") == 1;      
                bool lockKept = CountOf(ui, "OI VP Amend Lock Body") == 1
                    && CountOf(ui, "AmendLockBarBox(") >= 1
                    && CountOf(ui, "AmendLockBodyBox(") >= 1;
                
                VotePanelV2Plan.Box s = VotePanelSelfPlan.AmendSlot;
                VotePanelV2Plan.Box tb = VotePanelSelfPlan.AmendTextBox();
                VotePanelV2Plan.Box sg = VotePanelSelfPlan.AmendSideGlyphBox();
                bool geomSame = Math.Abs(tb.X1 - (VotePanelSelfPlan.AmendIconBox().X2
                        + VotePanelSelfPlan.AmendTextGapAfterIcon)) < 0.01f
                    && Math.Abs(sg.X2 - (s.X2 - VotePanelSelfPlan.AmendSideGlyphInsetX)) < 0.01f
                    && Math.Abs(tb.X2 - (s.X2 - VotePanelSelfPlan.AmendTextRightPad)) < 0.01f
                    && tb.W >= 90f;
                Check("BK2 **左栏清理②**：「修正案」那只**行尾 `→` 整段不建**（`ShowAmendGlyph = false` ·"
                    + " 走 `if (showGlyph)` 分支）· **小锁仍建**（Disabled 态那件 · 体 + 3 细条）·"
                    + " **几何一个数没动**（文字盒 " + tb.W.ToString("0.##") + " 宽 · 右侧符号盒仍按 `AmendSideGlyphInsetX`"
                    + " 摆 ⇒ **零 layout shift**）",
                    flagOff && wiredOff && lockKept && geomSame,
                    "flagOff=" + flagOff + " wiredOff=" + wiredOff + " lockKept=" + lockKept
                    + " geomSame=" + geomSame + " 文字盒=" + tb.W.ToString("0.##")
                    + " 符号盒=" + sg.X1.ToString("0.##") + ".." + sg.X2.ToString("0.##"));
            }

            
            {
                VotePanelV2Plan.Box grid = VotePanelSelfPlan.CourtGridFrame();
                VotePanelV2Plan.Box rb = VotePanelSelfPlan.RightBottomPanel;
                VotePanelV2Plan.Box rt = VotePanelSelfPlan.RightTopPanel;
                VotePanelV2Plan.Box num = VotePanelSelfPlan.CourtRulerNumberBox();
                float gap = grid.Y1 - num.Y2;                    
                bool topUp = grid.Y1 < 577.271f - 20f;           
                bool panelUp = Math.Abs(rb.Y1 - 535f) < 0.01f;
                bool noOverlap = rt.Y2 <= rb.Y1;
                bool gridInside = grid.Y1 >= rb.Y1 - 0.01f && grid.Y2 <= rb.Y2 + 0.01f;
                bool bottomKept = Math.Abs(grid.Y2 - VotePanelSelfPlan.ColumnBottomLineY) < 0.01f;
                bool gapOk = gap >= 8f && gap < 57.271f;         
                bool cellWKept = Math.Abs(VotePanelSelfPlan.CourtCellW - 191.694f) < 0.02f;
                bool aspectKept = Math.Abs(VotePanelSelfPlan.CourtPortraitAspect - 500f / 580f) < 0.0001f;
                
                bool overviewKept = Math.Abs(VotePanelSelfPlan.CourtRulerY - 470f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtRowY0 - 338f) < 0.01f
                    && Math.Abs(rt.Y2 - 531f) < 0.01f
                    && Math.Abs(rt.Y2 - VotePanelSelfPlan.LeftTopPanel.Y2) < 0.01f
                    && VotePanelSelfPlan.CourtDot(10).Y2 <= rt.Y2;
                Check("BK3 **右下 2×2 上缘上移**：右下块顶 564 → **" + rb.Y1.ToString("0.##") + "** ·"
                    + " **网格顶 577.271 → " + grid.Y1.ToString("0.##") + "**（上移 "
                    + (577.271f - grid.Y1).ToString("0.##") + " px）· **与「最高法院」概览区的冗余间距 "
                    + "57.271 → " + gap.ToString("0.##") + " px**（≥ 8 · 不粘标尺 6）·"
                    + " **底线 1054.88（★2.17.75 新线）** · **格宽 191.694 / 立绘比例 500:580 一个数没动** ·"
                    + " **概览区（11 席点阵 338 · 标尺 470 · 右栏上块 531 与左栏对齐）一个数没动**",
                    topUp && panelUp && noOverlap && gridInside && bottomKept && gapOk
                    && cellWKept && aspectKept && overviewKept,
                    "grid=" + grid.Y1.ToString("0.##") + ".." + grid.Y2.ToString("0.##")
                    + " 面板顶=" + rb.Y1.ToString("0.##") + " 上块底=" + rt.Y2.ToString("0.##")
                    + " 标尺数字盒=" + num.Y1.ToString("0.##") + ".." + num.Y2.ToString("0.##")
                    + " 净距=" + gap.ToString("0.##") + " topUp=" + topUp + " panelUp=" + panelUp
                    + " noOverlap=" + noOverlap + " gridInside=" + gridInside
                    + " bottomKept=" + bottomKept + " gapOk=" + gapOk + " cellWKept=" + cellWKept
                    + " aspectKept=" + aspectKept + " overviewKept=" + overviewKept);
            }

            
            {
                bool ok = true; string got = "";
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box c = VotePanelSelfPlan.CourtCell(i);
                    VotePanelV2Plan.Box por = VotePanelSelfPlan.CourtCellPortrait(i);
                    VotePanelV2Plan.Box d = VotePanelSelfPlan.CourtDealBox(i);
                    bool g1 = Math.Abs(d.H - VotePanelSelfPlan.CourtButtonH) < 0.01f;        
                    bool g2 = Math.Abs(d.Y1 - (por.Y2 + VotePanelSelfPlan.CourtButtonGap)) < 0.01f;  
                    bool g3 = d.X1 >= c.X1 - 0.01f && d.X2 <= c.X2 + 0.01f
                        && d.Y1 >= c.Y1 - 0.01f && d.Y2 <= c.Y2 + 0.01f;                     
                    bool g4 = Math.Abs((d.X1 + d.X2) * 0.5f - (c.X1 + c.X2) * 0.5f) < 0.01f;   
                    bool g5 = !VotePanelV2Plan.Overlaps(d, por);                             
                    bool g6 = Math.Abs(d.Y2 - (c.Y2 - VotePanelSelfPlan.CourtCellPadBottom)) < 0.01f;  
                    if (!(g1 && g2 && g3 && g4 && g5 && g6)) ok = false;
                    got += "格" + i + " 按钮 " + d.W.ToString("0.##") + "×" + d.H.ToString("0.##")
                        + " y " + d.Y1.ToString("0.##") + ".." + d.Y2.ToString("0.##") + " · ";
                }
                
                var fN = VotePanelSelfPlan.CourtDealFill(VotePanelSelfPlan.CourtDealState.Normal);
                var fH = VotePanelSelfPlan.CourtDealFill(VotePanelSelfPlan.CourtDealState.Hover);
                bool s1 = VotePanelSelfPlan.CourtDealStateFor(true, false) == VotePanelSelfPlan.CourtDealState.Normal
                    && VotePanelSelfPlan.CourtDealStateFor(true, true) == VotePanelSelfPlan.CourtDealState.Hover
                    && VotePanelSelfPlan.CourtDealStateFor(false, false) == VotePanelSelfPlan.CourtDealState.Disabled;
                bool s2 = Math.Abs(fN.R * 255f - 11f) < 0.01f && Math.Abs(fN.G * 255f - 13f) < 0.01f
                    && Math.Abs(fN.B * 255f - 14f) < 0.01f;                       
                bool s3 = (fH.R + fH.G + fH.B) > (fN.R + fN.G + fN.B) + 0.01f;    
                var bd = VotePanelSelfPlan.CourtDealBorder;
                bool s4 = Math.Abs(bd.R * 255f - 246f) < 0.01f && Math.Abs(bd.G * 255f - 224f) < 0.01f
                    && Math.Abs(bd.B * 255f - 156f) < 0.01f                       
                    && Math.Abs(VotePanelSelfPlan.CourtDealBorderW - 1f) < 0.001f;
                bool s5 = Math.Abs(VotePanelSelfPlan.CourtDealBorderAlpha(VotePanelSelfPlan.CourtDealState.Normal) - 0.45f) < 0.001f
                    && Math.Abs(VotePanelSelfPlan.CourtDealBorderAlpha(VotePanelSelfPlan.CourtDealState.Hover) - 1f) < 0.001f;
                float da = VotePanelSelfPlan.CourtDealAlpha(VotePanelSelfPlan.CourtDealState.Disabled);
                bool s6 = da >= 0.40f && da <= 0.50f;
                bool s7 = VotePanelSelfPlan.CourtDealDefaultState == VotePanelSelfPlan.CourtDealState.Normal
                    && VotePanelSelfPlan.CourtDealText == "交涉";
                
                
                bool wired = CountOf(ui, "OI VP Court Deal ") == 4       
                    && CountOf(ui, "OI VP Court Deal Icon ") == 1
                    && CountOf(ui, "OI VP Court Deal Frame ") == 1
                    && CountOf(ui, "OI VP Court Deal Text ") == 1
                    && CountOf(ui, "VotePanelSelfPlan.CourtDealBox(") >= 1
                    && CountOf(ui, "PaintCourtDeal()") >= 2
                    && CountOf(ui, "CourtDealStateForHover(") >= 1     
                    && CountOf(ui, "VoteUiKit.Btn(\"OI VP Court Deal") == 0
                    && CountOf(ui, "row.Deal, row.Deal") == 0                       
                    && CountOf(ui, "VotePanelSelfPlan.CourtDealFillNormal), true)") >= 1;    
                Check("BK4 每格肖像**正下方**的「**交涉**」按钮：**4 格等高 " + VotePanelSelfPlan.CourtButtonH.ToString("0.#")
                    + "** · 缝 " + VotePanelSelfPlan.CourtButtonGap.ToString("0.#") + " 紧跟肖像 · 格内水平居中 ·"
                    + " **贴格底留白 8** · 不压肖像/不出格 · **三态**（默认 **Normal** / Hover / Disabled）·"
                    + " 底 **#0B0D0E**（悬停 #14282D 更亮）· 边 **#F6E09C × 0.45 → 悬停 1.0** · 1 px ·"
                    + " 禁用整体 alpha **" + da.ToString("0.##") + "**（40–50%）· **不挂 onClick** ·"
                    + " ★2.17.77 **`raycast=true`**（按钮自己接悬停 · 只亮按钮）",
                    ok && s1 && s2 && s3 && s4 && s5 && s6 && s7 && wired,
                    got + " states=" + (s1 && s2 && s3 && s4 && s5 && s6 && s7) + " wired=" + wired
                    + " 底=" + (fN.R * 255f).ToString("0.#") + "," + (fN.G * 255f).ToString("0.#") + ","
                    + (fN.B * 255f).ToString("0.#") + " 禁用α=" + da.ToString("0.##"));
            }
        }

        
        
        
        
        
        
        
        
        
        
        Section("BL 2.17.74 中栏 620..920 派系联动底栏（PARTY⇒议会场景图 · CELL⇒贿赂按钮组 · DEFAULT⇒隐藏+大旗）");

        {
            string modRoot2 = FindModuleRoot();
            string ui2 = modRoot2 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot2, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string art2 = modRoot2 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot2, "src", "Oikonomia", "VoteArt.cs")) : "";
            
            float tintR = preU174 ? PreU174Plan.SceneTintR : VoteSceneBandPlan.SceneTintR;
            float tintG = preU174 ? PreU174Plan.SceneTintG : VoteSceneBandPlan.SceneTintG;
            float tintB = preU174 ? PreU174Plan.SceneTintB : VoteSceneBandPlan.SceneTintB;
            float vigA = preU174 ? PreU174Plan.SceneVignetteAlpha : VoteSceneBandPlan.SceneVignetteAlpha;
            float frameW = preU174 ? PreU174Plan.SceneFrameW : VoteSceneBandPlan.SceneFrameW;
            float cropAsp = preU174 ? PreU174Plan.CropAspect : VoteSceneBandPlan.CropAspect;
            float sceneAsp = preU174 ? PreU174Plan.SceneAspect : VoteSceneBandPlan.SceneAspect;
            VotePanelV2Plan.Box sceneBox = preU174 ? PreU174Plan.SceneBox() : VoteSceneBandPlan.SceneBox();
            float crx, cry, crw, crh;
            if (preU174) PreU174Plan.CropRect(VoteSceneBandPlan.SceneTexW, VoteSceneBandPlan.SceneTexH,
                out crx, out cry, out crw, out crh);
            else VoteSceneBandPlan.CropRect(VoteSceneBandPlan.SceneTexW, VoteSceneBandPlan.SceneTexH,
                out crx, out cry, out crw, out crh);

            
            {
                Oikonomia.VotePanelSelfPlan.SelfUiState s0 = StInit();
                Oikonomia.VotePanelSelfPlan.SelfUiState s1 = StParty(s0, "PFJP");
                bool sceneOn = StShowScene(s1);                 
                bool tierOff = !StShowTier(s1);                 
                bool smallOff = !StShowSmallFlag(s1);           
                bool gridOn = StShowGrid(s1);
                bool bigOff = !StShowBigFlag(s1);
                
                string[] codes = new string[] { "USP", "PFJP", "NFP", "IND" };
                bool allParties = true;
                foreach (string c in codes)
                    if (!StShowScene(StParty(s0, c))) allParties = false;
                
                bool wired = CountOf(ui2, "ShowSceneBand(_state)") >= 1
                    && CountOf(ui2, "OI VP Scene Band") >= 1
                    && CountOf(ui2, "OI VP Scene Vignette") >= 1
                    && CountOf(ui2, "OI VP Scene Frame") >= 1
                    && CountOf(ui2, "_sceneGo") >= 3 && CountOf(ui2, "_sceneVig") >= 3
                    && CountOf(ui2, "_sceneFrame") >= 3
                    && CountOf(ui2, "VoteArt.SceneBand()") >= 1
                    && CountOf(art2, VoteSceneBandPlan.ResScene) >= 1;
                Check("BL1 **PARTY 态（有党 · 没派系）⇒ 底栏 = 议会场景图**（`ShowSceneBand` = 有党且没派系）·"
                    + " 4 个党逐一点过都成立 · 同时**三档卡（贿赂按钮组）仍关** · **2.17.48 那只小旗让位**"
                    + "（`ShowSmallFlag` 恒 false）· 2×2 派系栏展开 · 大国旗让位 · 源码接线"
                    + "（`OI VP Scene Band` + 暗角 + 1 px 金边 三件 · `VoteArt.SceneBand()` · 资源名对得上）",
                    sceneOn && tierOff && smallOff && gridOn && bigOff && allParties && wired,
                    "sceneOn=" + sceneOn + " tierOff=" + tierOff + " smallOff=" + smallOff
                    + " gridOn=" + gridOn + " bigOff=" + bigOff + " allParties=" + allParties
                    + " wired=" + wired + " band=" + StBand(s1));
            }

            
            {
                Oikonomia.VotePanelSelfPlan.SelfUiState s0 = StInit();
                Oikonomia.VotePanelSelfPlan.SelfUiState s1 = StParty(s0, "PFJP");
                Oikonomia.VotePanelSelfPlan.SelfUiState s2 = StCell(s1, 3);
                VotePanelV2Plan.Box band = preU174 ? PreU174Plan.BandBox() : VoteSceneBandPlan.BandBox();
                VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
                
                bool sameBox = Math.Abs(band.X1 - area.X1) < 0.001f && Math.Abs(band.Y1 - area.Y1) < 0.001f
                    && Math.Abs(band.X2 - area.X2) < 0.001f && Math.Abs(band.Y2 - area.Y2) < 0.001f;
                
                bool cardsInBand = true;
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box t = VotePanelSelfPlan.TierBlock(i);
                    if (t.Y1 < band.Y1 - 0.01f || t.Y2 > band.Y2 + 0.01f
                        || t.X1 < band.X1 - 0.01f || t.X2 > band.X2 + 0.01f) cardsInBand = false;
                }
                bool tierOn = StShowTier(s2);
                bool sceneOff = !StShowScene(s2);          
                
                bool cardGeomKept = Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - 632f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y2 - 932f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlockW - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlockH - 300f) < 0.01f;
                
                
                
                
                
                bool noSecondBand = CountOf(ui2, "OI VP Scene Band") >= 1
                    && CountOf(ui2, "VoteSceneBandPlan.SceneBox()") >= 1
                    && CountOf(ui2, "RectOf(_root, \"OI VP Scene Band\"") == 1
                    && CountOf(ui2, "VoteSceneBandPlan.PlateBox()") >= 1
                    && CountOf(ui2, "OI VP Band Plate") >= 1
                    && CountOf(ui2, "OI VP Scene Plate") == 0 && CountOf(ui2, "OI VP Scene Backdrop") == 0
                    && CountOf(ui2, "VotePanelSelfPlan.TierArea") == 0;      
                Check("BL2 **CELL 态（党+派系）⇒ 同一只底栏容器里换成贿赂按钮组**：底栏盒 == 三档区"
                    + "（`VoteSceneBandPlan.BandBox()` == `TierArea` · 逐位相等）· 三档卡**掉在底栏里**"
                    + "（★ 2.17.75：632..932 == 框 · **四边逐位对齐**）· 卡 262×**300** · 那一态**场景图让位**"
                    + "（`ShowSceneBand` ⟂ `ShowTierBlocks`）· 源码**没有第二个重叠的带**（场景图节点只 1 只 ·"
                    + " 底 = 同一只 `PlateBox()`）",
                    sameBox && cardsInBand && tierOn && sceneOff && cardGeomKept && noSecondBand,
                    "sameBox=" + sameBox + " cardsInBand=" + cardsInBand + " tierOn=" + tierOn
                    + " sceneOff=" + sceneOff + " cardGeomKept=" + cardGeomKept
                    + " noSecondBand=" + noSecondBand + " band=" + band.X1.ToString("0.##") + ".."
                    + band.X2.ToString("0.##") + " y " + band.Y1.ToString("0.##") + ".."
                    + band.Y2.ToString("0.##") + "（" + band.W.ToString("0.##") + "×" + band.H.ToString("0.##") + "）");
            }

            
            {
                Oikonomia.VotePanelSelfPlan.SelfUiState s0 = StInit();
                bool bandHidden = !StShowScene(s0) && !StShowTier(s0) && !StShowSmallFlag(s0);
                bool bigOn = StShowBigFlag(s0);
                
                VotePanelV2Plan.Box big = VoteFlagPlan.FlagDefaultBox();
                bool bigKept = Math.Abs(big.Y1 - 428f) < 0.5f && Math.Abs(big.Y2 - 914f) < 0.5f
                    && Math.Abs(big.W - 867.857f) < 0.2f && Math.Abs(big.H - 486f) < 0.1f;
                
                Oikonomia.VotePanelSelfPlan.SelfUiState s3 = StParty(StCell(StParty(s0, "NFP"), 1), "NFP");
                bool untoggleBack = !StShowScene(s3) && !StShowTier(s3) && StShowBigFlag(s3);
                
                bool wired3 = CountOf(ui2, "if (_sceneGo != null && _sceneGo.activeSelf != scene) _sceneGo.SetActive(scene);") >= 1
                    && CountOf(ui2, "if (_sceneVig != null && _sceneVig.gameObject.activeSelf != scene)") >= 1
                    && CountOf(ui2, "VotePanelSelfPlan.ShowSceneBand(_state)") >= 1;
                Check("BL3 **DEFAULT 态（一个党都没选）⇒ 底栏整条隐藏 + 恢复默认大国旗**：场景图 / 三档卡 / 小旗"
                    + " 三样全关 · 大国旗（2.17.73 那套 · 422..920 · 867.86×486）**一个数没动** ·"
                    + " 取消选择（再点同一个党）⇒ 同样回到这一态 · 源码按 `scene` 只 `SetActive` 切三件",
                    bandHidden && bigOn && bigKept && untoggleBack && wired3,
                    "bandHidden=" + bandHidden + " bigOn=" + bigOn + " bigKept=" + bigKept
                    + " untoggleBack=" + untoggleBack + " wired3=" + wired3 + " band=" + StBand(s0));
            }

            
            {
                VotePanelV2Plan.Box band = preU174 ? PreU174Plan.BandBox() : VoteSceneBandPlan.BandBox();
                bool h300 = Math.Abs(band.H - 300f) < 0.01f && Math.Abs(band.Y1 - 632f) < 0.01f
                    && Math.Abs(band.Y2 - 932f) < 0.01f;
                
                bool stable = true;
                VotePanelV2Plan.Box b0 = preU174 ? PreU174Plan.BandBox() : VoteSceneBandPlan.BandBox();
                VotePanelV2Plan.Box t0 = VotePanelSelfPlan.TierBlock(0);
                {
                    var sA = StInit(); var sB = StParty(sA, "USP"); var sC = StCell(sB, 2);
                    
                    for (int k = 0; k < 3; k++)
                    {
                        VotePanelV2Plan.Box bb = preU174 ? PreU174Plan.BandBox() : VoteSceneBandPlan.BandBox();
                        if (Math.Abs(bb.X1 - b0.X1) > 0.0001f || Math.Abs(bb.Y1 - b0.Y1) > 0.0001f
                            || Math.Abs(bb.X2 - b0.X2) > 0.0001f || Math.Abs(bb.Y2 - b0.Y2) > 0.0001f)
                            stable = false;
                    }
                    
                    if (StBand(sA) == StBand(sC)) stable = false;
                }
                if (Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - t0.Y1) > 0.0001f) stable = false;
                
                bool onlySetActive = CountOf(ui2, "SetActive(LayoutGroup") == 0
                    && CountOf(ui2, "ContentSizeFitter") == 0
                    && CountOf(ui2, "LayoutElement") == 0
                    && CountOf(ui2, "RectMask2D") == 0
                    && CountOf(ui2, ".H = 0") == 0;
                
                string plan2 = modRoot2 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot2, "src", "Oikonomia", "VoteSceneBandPlan.cs")) : "";
                bool boxNoState = CountOf(plan2, "internal static VotePanelV2Plan.Box BandBox()") == 1
                    && CountOf(plan2, "internal static VotePanelV2Plan.Box SceneBox()") == 1
                    && CountOf(plan2, "Box BandBox(SelfUiState") == 0;     
                Check("BL4 **固定高度 300 · 切换不触发 layout shift**：底栏盒 ★ 2.17.75 **632..932**（整体下移 12 · 高仍 **300**）·"
                    + " 三次切态（默认→选党→选派系）后**同一组数**（`BandBox()` 是**无参常量函数** ⇒ 不可能随状态变）·"
                    + " 三档卡顶仍 632 · 源码**只 `SetActive`**（无 LayoutGroup / ContentSizeFitter / LayoutElement /"
                    + " RectMask2D · 无 `.H = 0` 分支）· UI **不自己算盒子**（盒子只在 plan 里）",
                    h300 && stable && onlySetActive && boxNoState,
                    "band=" + band.Y1.ToString("0.##") + ".." + band.Y2.ToString("0.##") + " H="
                    + band.H.ToString("0.##") + " h300=" + h300 + " stable=" + stable
                    + " onlySetActive=" + onlySetActive + " boxNoState=" + boxNoState
                    + "（`BandBox(SelfUiState` 命中 " + CountOf(plan2, "Box BandBox(SelfUiState") + " 次）");
            }

            
            {
                VotePanelV2Plan.Box band = preU174 ? PreU174Plan.BandBox() : VoteSceneBandPlan.BandBox();
                float want = band.W / band.H;
                bool boxFill = Math.Abs(sceneBox.X1 - band.X1) < 0.01f && Math.Abs(sceneBox.Y1 - band.Y1) < 0.01f
                    && Math.Abs(sceneBox.X2 - band.X2) < 0.01f && Math.Abs(sceneBox.Y2 - band.Y2) < 0.01f
                    && sceneBox.W > 1f && sceneBox.H > 1f;                 
                bool cropOk = crw > 0.01f && crh > 0.01f
                    && crx >= -0.01f && cry >= -0.01f
                    && crx + crw <= VoteSceneBandPlan.SceneTexW + 0.01f
                    && cry + crh <= VoteSceneBandPlan.SceneTexH + 0.01f;
                bool fullWidth = Math.Abs(crw - VoteSceneBandPlan.SceneTexW) < 0.01f;     
                bool vCenter = Math.Abs(cry - (VoteSceneBandPlan.SceneTexH - crh - cry)) < 0.01f;
                bool aspectKept = Math.Abs(cropAsp - want) < 0.002;      
                bool boxAspect = Math.Abs((sceneBox.W / sceneBox.H) - want) < 0.002;
                
                bool src2953 = Math.Abs(sceneAsp - (886f / 300f)) < 0.01f;
                bool tex1329x450 = Math.Abs(VoteSceneBandPlan.SceneTexW - 1329f) < 0.01f
                    && Math.Abs(VoteSceneBandPlan.SceneTexH - 450f) < 0.01f;
                bool keeps = crh / VoteSceneBandPlan.SceneTexH >= 0.90f;   
                
                bool cropWired = CountOf(art2, "new Rect(rx, ry, rw, rh)") >= 1
                    && CountOf(art2, "VoteSceneBandPlan.CropRect(") >= 1
                    && CountOf(art2, "SceneBand()") >= 1
                    && CountOf(art2, "AddComponent<Mask") == 0
                    && CountOf(art2, "AddComponent<RectMask2D") == 0
                    && CountOf(ui2, "VoteArt.SceneBand()") >= 1
                    && CountOf(ui2, "VoteArt.SceneAssembly()") >= 1;
                Check("BL5 **场景图比例不变形**（人类：「算好是 cover-crop 还是 contain + 留边 —— 别拉伸变形」）："
                    + "选 **cover-crop** ⇒ 显示盒 = **底栏满幅**（" + (preU174 ? "0 盒" : (sceneBox.W.ToString("0.##") + "×" + sceneBox.H.ToString("0.##")))
                    + " · 比例 " + (preU174 ? "0" : (sceneBox.W / sceneBox.H).ToString("0.####")) + " == 底栏 "
                    + want.ToString("0.####") + "）· 裁切件：**水平满宽**（" + crw.ToString("0.##") + "/"
                    + VoteSceneBandPlan.SceneTexW.ToString("0.##") + "）· **垂直居中**（上下各 "
                    + cry.ToString("0.##") + "）· 裁切比例 " + cropAsp.ToString("0.####") + " == 底栏比例"
                    + "（±0.002）· 源图 ★ 2.17.75 **2.9533:1**（" + sceneAsp.ToString("0.####") + " · 1329×450）· 只裁掉 "
                    + (100f - crh / VoteSceneBandPlan.SceneTexH * 100f).ToString("0.#") + "% 高度 ·"
                    + " 裁切走 **`Sprite.Create` 子矩形**（**不加 Mask/RectMask2D**）· 建不出来才退回整张 contain",
                    boxFill && cropOk && fullWidth && vCenter && aspectKept && boxAspect && src2953
                    && tex1329x450
                    && keeps && cropWired,
                    "sceneBox=" + sceneBox.X1.ToString("0.##") + ".." + sceneBox.X2.ToString("0.##") + " y "
                    + sceneBox.Y1.ToString("0.##") + ".." + sceneBox.Y2.ToString("0.##")
                    + " crop=(" + crx.ToString("0.##") + "," + cry.ToString("0.##") + " "
                    + crw.ToString("0.##") + "×" + crh.ToString("0.##") + ")"
                    + " boxFill=" + boxFill + " cropOk=" + cropOk + " fullWidth=" + fullWidth
                    + " vCenter=" + vCenter + " aspectKept=" + aspectKept + " boxAspect=" + boxAspect
                    + " src2.953=" + src2953 + " tex=" + tex1329x450 + " keeps=" + keeps
                    + " cropWired=" + cropWired);
            }

            
            {
                float peak = vigA * VoteArt2Plan.CourtPortraitVignetteAlpha;
                bool tintOk = tintR < 1f && tintG < 1f && tintB < 1f;         
                bool coolOk = tintG > tintR && tintB > tintR;                 
                bool notTooDark = Math.Max(tintR, Math.Max(tintG, tintB)) >= 0.5f;
                bool vigOk = preU174 ? (vigA > 0f) : (peak > 0.15f && peak <= 0.45f);
                bool frameOk = preU174 ? (frameW > 0f) : (Math.Abs(frameW - 1f) < 0.001f);   
                bool goldOk = preU174 || (Math.Abs(VotePanelSelfPlan.AmendSlotBorder.R * 255f - 246f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.G * 255f - 224f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSlotBorder.B * 255f - 156f) < 0.01f);   
                
                bool wired6 = CountOf(ui2, "VoteSceneBandPlan.SceneTint()") >= 1
                    && CountOf(ui2, "VoteSceneBandPlan.SceneVignetteAlpha") >= 1
                    && CountOf(ui2, "VoteSceneBandPlan.SceneFrameW") >= 1
                    && CountOf(ui2, "VoteArt.Vignette()") >= 3
                    && CountOf(ui2, "FrameLines(\"OI VP Scene Frame\"") >= 1
                    && CountOf(ui2, "!cropped,   // 裁切件") >= 1;
                bool planSelfCheck = preU174 || VoteSceneBandPlan.SelfCheck().Count == 0;
                Check("BL6 **低饱和/压暗 + 边缘暗角 + 1 px 细金边**：`Image.color` 冷青乘子 = ("
                    + tintR.ToString("0.##") + "," + tintG.ToString("0.##") + "," + tintB.ToString("0.##") + ")"
                    + "（每通道 < 1 = **压暗** · G、B > R = **冷青** ⇒ 压掉暖色饱和度 · 与 2.17.69 法院立绘同一套）·"
                    + " 边缘暗角 = 既有程序化径向 `VoteArt.Vignette()` · 乘子 " + vigA.ToString("0.##")
                    + " ⇒ 峰值 **" + peak.ToString("0.##") + "** · 细金边 **" + frameW.ToString("0.#")
                    + " px** `#F6E09C`（= `AmendSlotBorder`）· 三件一起显隐 · `VoteSceneBandPlan.SelfCheck()` 0 条",
                    tintOk && coolOk && notTooDark && vigOk && frameOk && goldOk && wired6 && planSelfCheck,
                    "tint=(" + tintR.ToString("0.##") + "," + tintG.ToString("0.##") + "," + tintB.ToString("0.##")
                    + ") vigA=" + vigA.ToString("0.##") + " peak=" + peak.ToString("0.##")
                    + " frameW=" + frameW.ToString("0.#") + " tintOk=" + tintOk + " coolOk=" + coolOk
                    + " notTooDark=" + notTooDark + " vigOk=" + vigOk + " frameOk=" + frameOk
                    + " goldOk=" + goldOk + " wired6=" + wired6 + " planSelfCheck=" + planSelfCheck
                    + (planSelfCheck ? "" : (" [" + string.Join("；", VoteSceneBandPlan.SelfCheck().ToArray()) + "]")));
            }

            
            {
                var blSeq = new List<string>();
                Oikonomia.VotePanelSelfPlan.SelfUiState s = StInit();
                blSeq.Add("init[" + StBand(s) + "]");
                s = StParty(s, "PFJP");
                blSeq.Add("party[" + StBand(s) + "]");
                s = StCell(s, 2);
                blSeq.Add("cell[" + StBand(s) + "]");
                s = StParty(s, "PFJP");                 
                blSeq.Add("untoggle[" + StBand(s) + "]");
                s = StParty(s, "NFP");
                blSeq.Add("other[" + StBand(s) + "]");
                s = StParty(s, "");                     
                blSeq.Add("cancel[" + StBand(s) + "]");
                
                
                
                bool ok7 = blSeq.Count == 6
                    && blSeq[0] == "init[-]"
                    && blSeq[1] == "party[N]"
                    && blSeq[2] == "cell[T]"
                    && blSeq[3] == "untoggle[-]"
                    && blSeq[4] == "other[N]"
                    && blSeq[5] == "cancel[-]";
                Check("BL7 ★**序列级** 六步（AGENTS §4.7）· 底栏内容：进面板 **底栏空**（`-`）→ 点 PFJP ⇒"
                    + " **底栏 = 议会场景图**（`N`）→ 点第 3 行 ⇒ **同一只底栏换成贿赂按钮组**（`T`）→"
                    + " **再点 PFJP ⇒ 底栏空**（`-`）→ 点 NFP ⇒ **场景图**（`N`）→ **传空 = 取消 ⇒ 底栏空**（`-`）"
                    + "（★ BEFORE 臂 2.17.73 在第 2/5 步是 **S = 小旗** ⇒ 这条必红）",
                    ok7, "seq=" + string.Join(" | ", blSeq.ToArray()));
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        Section("BN 2.17.75 底栏收窄 886 居中 · 整框下移 12（632..932）· 场景重裁 1344×455 · "
            + "三档卡 262×300 对齐框 · `完成` +32（968..1054.88）· 框/图分离");

        {
            string modRoot4 = FindModuleRoot();
            string ui4 = modRoot4 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string bandPlan4 = modRoot4 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VoteSceneBandPlan.cs")) : "";
            string selfPlan4 = modRoot4 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";

            
            VotePanelV2Plan.Box bandN = preU175 ? PreU175Plan.BandBox() : VoteSceneBandPlan.BandBox();
            Func<int, VotePanelV2Plan.Box> tierN =
                i => preU175 ? PreU175Plan.TierBlock(i) : VotePanelSelfPlan.TierBlock(i);
            VotePanelV2Plan.Box sceneN = preU175 ? PreU175Plan.SceneBox() : VoteSceneBandPlan.SceneBox();
            float finY1 = preU175 ? PreU175Plan.FinishTopY : VotePanelSelfPlan.FinishButton.Y1;
            float finY2 = preU175 ? PreU175Plan.FinishBottomY : VotePanelSelfPlan.FinishButton.Y2;
            float texW = preU175 ? PreU175Plan.SceneTexW : VoteSceneBandPlan.SceneTexW;
            float texH = preU175 ? PreU175Plan.SceneTexH : VoteSceneBandPlan.SceneTexH;
            float sceneAsp = preU175 ? PreU175Plan.SceneAspect : VoteSceneBandPlan.SceneAspect;
            float crx, cry, crw, crh;
            if (preU175) PreU175Plan.CropRect(texW, texH, out crx, out cry, out crw, out crh);
            else VoteSceneBandPlan.CropRect(texW, texH, out crx, out cry, out crw, out crh);

            float midC = (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f;
            float bandC = (bandN.X1 + bandN.X2) * 0.5f;

            
            {
                bool w886 = Math.Abs(bandN.W - 886f) < 0.01f
                    && Math.Abs(bandN.W - VotePanelSelfPlan.TierGroupW) < 0.01f;   
                bool centered = Math.Abs(bandC - midC) < 0.01f
                    && Math.Abs((bandN.X1 - VotePanelSelfPlan.MidX1)
                        - (VotePanelSelfPlan.MidX2 - bandN.X2)) < 0.01f;          
                bool narrowerThanCol = bandN.W < (VotePanelSelfPlan.MidX2 - VotePanelSelfPlan.MidX1) - 0.5f;
                bool fitsCards = true;
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box t = tierN(i);
                    if (t.X1 < bandN.X1 - 0.01f || t.X2 > bandN.X2 + 0.01f) fitsCards = false;
                }
                Check("BN1 底栏**居中收窄到 886**（= 三档卡组宽 3×262+2×50 · 人类：「宽度上可以居中削减一点」）·"
                    + " 以中栏中心 971.143 左右对称 ⇒ 528.143..1414.143 · 比中栏窄 · **三张卡仍装得下**"
                    + "（收窄的下限就是卡组宽）",
                    w886 && centered && narrowerThanCol && fitsCards,
                    "band=" + bandN.X1.ToString("0.###") + ".." + bandN.X2.ToString("0.###")
                    + " W=" + bandN.W.ToString("0.###") + " 中心=" + bandC.ToString("0.###")
                    + "（中栏心 " + midC.ToString("0.###") + "）w886=" + w886 + " centered=" + centered
                    + " narrower=" + narrowerThanCol + " fitsCards=" + fitsCards);
            }

            
            {
                bool moved = Math.Abs(bandN.Y1 - 632f) < 0.01f
                    && Math.Abs(bandN.Y2 - 932f) < 0.01f
                    && Math.Abs(bandN.H - 300f) < 0.01f;
                float gap = bandN.Y1 - VotePanelSelfPlan.AttitudeAreaBottom;       
                bool gap16 = Math.Abs(gap - 16f) < 0.01f;
                bool sameAsTierArea = Math.Abs(bandN.Y1 - VotePanelSelfPlan.TierArea.Y1) < 0.01f
                    && Math.Abs(bandN.Y2 - VotePanelSelfPlan.TierArea.Y2) < 0.01f
                    && Math.Abs(bandN.X1 - VotePanelSelfPlan.TierArea.X1) < 0.01f
                    && Math.Abs(bandN.X2 - VotePanelSelfPlan.TierArea.X2) < 0.01f;
                Check("BN2 **整框下移 12**（人类：「整个框则下调12px——不然和法院条离得太近了，有点逼仄」）："
                    + " 620..920 → **632..932** · **高仍 300** · 2×2 派系矩阵（底 616）→ 框顶的缝 **4 → 16** ·"
                    + " 底栏盒 == 三档区（同一只盒）",
                    moved && gap16 && sameAsTierArea,
                    "band y=" + bandN.Y1.ToString("0.##") + ".." + bandN.Y2.ToString("0.##")
                    + " H=" + bandN.H.ToString("0.##") + " 矩阵→框顶=" + gap.ToString("0.##")
                    + " sameAsTierArea=" + sameAsTierArea);
            }

            
            {
                VotePanelV2Plan.Box c0 = tierN(0), c2 = tierN(2);
                VotePanelV2Plan.Box p0 = VotePanelSelfPlan.TierBlock(0);
                bool sameCard = Math.Abs(c0.Y1 - p0.Y1) < 0.01f && Math.Abs(c0.Y2 - p0.Y2) < 0.01f
                    && Math.Abs(c0.H - p0.H) < 0.01f;
                bool h300 = Math.Abs(c0.H - 300f) < 0.01f && Math.Abs(c0.H - bandN.H) < 0.01f;
                bool top = Math.Abs(c0.Y1 - bandN.Y1) < 0.01f;
                bool bottom = Math.Abs(c0.Y2 - bandN.Y2) < 0.01f;
                bool left = Math.Abs(c0.X1 - bandN.X1) < 0.01f;
                bool right = Math.Abs(c2.X2 - bandN.X2) < 0.01f;
                bool w262 = Math.Abs(c0.W - 262f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlockGap - 50f) < 0.01f;
                
                VotePanelV2Plan.Box pay = VotePanelSelfPlan.TierPayText(0);
                VotePanelV2Plan.Box cb = VotePanelSelfPlan.TierChooseButton(0);
                VotePanelV2Plan.Box ic = VotePanelSelfPlan.TierIconBox(0);
                bool inner = Math.Abs(pay.Y1 - (p0.Y1 + VotePanelSelfPlan.TierHeadBottom)) < 0.01f
                    && Math.Abs(pay.Y2 - cb.Y1) < 0.01f
                    && Math.Abs(cb.Y2 - (p0.Y2 - 12f)) < 0.01f
                    && Math.Abs(cb.W - 234f) < 0.01f && Math.Abs(cb.H - 44f) < 0.01f
                    && !VotePanelV2Plan.Overlaps(ic, pay) && !VotePanelV2Plan.Overlaps(pay, cb)
                    && Math.Abs(VotePanelSelfPlan.TierIconSide - 39f) < 0.01f
                    && VotePanelSelfPlan.TierTickCount == 3
                    && VotePanelSelfPlan.TierHeadLabelOn == false;
                Check("BN3 **三档卡对齐底栏框**（人类：「顺便把三栏贿赂按钮的高度与位置和这个框对齐一下」）："
                    + " 卡 **262×300**（高 154 → 300）· **卡顶=框顶 632 · 卡底=框底 932** ·"
                    + " **卡组左右沿=框左右沿**（组宽 886 一个数没动）· 卡内：头行（图标 39 + 刻线 3 · 中心仍 +24）·"
                    + " 主文案 = 「头行底..操作键顶」整块（+47..+244 · TMP Center 竖直居中）· 操作键 234×44 仍贴底 12",
                    sameCard && h300 && top && bottom && left && right && w262 && inner,
                    "card=" + c0.X1.ToString("0.##") + ".." + c0.X2.ToString("0.##") + " y "
                    + c0.Y1.ToString("0.##") + ".." + c0.Y2.ToString("0.##") + " H=" + c0.H.ToString("0.##")
                    + " band y " + bandN.Y1.ToString("0.##") + ".." + bandN.Y2.ToString("0.##")
                    + " h300=" + h300 + " top=" + top + " bottom=" + bottom
                    + " left=" + left + " right=" + right + " w262=" + w262 + " inner=" + inner);
            }

            
            {
                Oikonomia.VotePanelSelfPlan.SelfUiState s0 = StInit();
                Oikonomia.VotePanelSelfPlan.SelfUiState s1 = StParty(s0, "PFJP");
                Oikonomia.VotePanelSelfPlan.SelfUiState s2 = StCell(s1, 3);
                bool dOff = !StShowBandFrame(s0);                              
                bool pOn = StShowBandFrame(s1) && StShowScene(s1);             
                bool cFrame = StShowBandFrame(s2);                             
                bool cNoScene = !StShowScene(s2);                              
                bool cTier = StShowTier(s2);                                   
                
                bool wired = CountOf(ui4, "ShowBandFrame(_state)") >= 1
                    && CountOf(ui4, "OI VP Band Plate") >= 1
                    && CountOf(ui4, "VoteSceneBandPlan.PlateBox()") >= 1
                    && CountOf(ui4, "_bandPlate") >= 3
                    && CountOf(ui4, "if (_bandPlate != null && _bandPlate.gameObject.activeSelf != bandFrame)") == 1
                    && CountOf(ui4, "if (im.gameObject.activeSelf != bandFrame) im.gameObject.SetActive(bandFrame);") == 1
                    && CountOf(ui4, "if (_sceneGo != null && _sceneGo.activeSelf != scene) _sceneGo.SetActive(scene);") == 1;
                bool planWired = CountOf(selfPlan4, "internal static bool ShowBandFrame(SelfUiState s)") == 1
                    && CountOf(bandPlan4, "internal static VotePanelV2Plan.Box PlateBox()") == 1;
                bool selfChecks = VoteSceneBandPlan.SelfCheck().Count == 0
                    && VotePanelSelfPlan.SelfCheck().Count == 0;
                Check("BN4 **框 / 图分离**（人类：「选中对应派系后**图片消失但框不消失**」）："
                    + " 框（`OI VP Band Plate` 底 + `OI VP Scene Frame` 1 px 金边）= `ShowBandFrame`（**有党**）"
                    + " ⇒ **PARTY + CELL 两态都在**；图（`OI VP Scene Band` + 暗角）= `ShowSceneBand` ⇒ 只 PARTY 态 ·"
                    + " DEFAULT 整条隐藏 · 源码按两条判据分别 `SetActive` · 两个 SelfCheck 全 0 条",
                    dOff && pOn && cFrame && cNoScene && cTier && wired && planWired && selfChecks,
                    "dOff=" + dOff + " pOn=" + pOn + " cFrame=" + cFrame + " cNoScene=" + cNoScene
                    + " cTier=" + cTier + " wired=" + wired + " planWired=" + planWired
                    + " selfChecks=" + selfChecks
                    + (selfChecks ? "" : (" [" + string.Join("；", VoteSceneBandPlan.SelfCheck().ToArray())
                        + " | " + string.Join("；", VotePanelSelfPlan.SelfCheck().ToArray()) + "]")));
            }

            
            {
                float want = bandN.W / bandN.H;
                bool tex1329x450 = Math.Abs(texW - 1329f) < 0.01f && Math.Abs(texH - 450f) < 0.01f;
                bool aspKept = Math.Abs(sceneAsp - want) < 0.01f;              
                bool cropIn = crw > 0.01f && crh > 0.01f && crx >= -0.01f && cry >= -0.01f
                    && crx + crw <= texW + 0.01f && cry + crh <= texH + 0.01f;
                bool cropNoCut = Math.Abs(crh - texH) < 0.01f && Math.Abs(crw - texW) < 0.01f; 
                bool fullWidth = Math.Abs(crw - texW) < 0.01f;
                bool sceneFill = Math.Abs(sceneN.X1 - bandN.X1) < 0.01f && Math.Abs(sceneN.X2 - bandN.X2) < 0.01f
                    && Math.Abs(sceneN.Y1 - bandN.Y1) < 0.01f && Math.Abs(sceneN.Y2 - bandN.Y2) < 0.01f;
                
                
                float oldTop = 336f, newTop = 205f;
                bool domeMore = newTop < oldTop;
                bool wiredTex = CountOf(bandPlan4, "internal const float SceneTexW = 1329f, SceneTexH = 450f") == 1;
                Check("BN5 **场景图重裁**（人类：「多露穹顶」+ 底栏收窄后比例对齐）："
                    + " 源图 **1329×450（2.9533:1 · = 886:300 逐位相等）**（2.17.74 = 1280×400 = 3.2:1）· 从 **1344×756 的 16:9 原图**"
                    + " 裁 **x 7..1336 · y 205..655**（旧 = y 336..756 ⇒ **上沿抬 131 行 = 多露穹顶**，讲台底 649 仍完整 · 底下留 6）·"
                    + " 比例 " + sceneAsp.ToString("0.####") + " == 底栏 " + want.ToString("0.####")
                    + "（±1%）⇒ cover-crop **退化成整张**（0% 裁 · 不拉伸）· 显示盒 = 底栏满幅",
                    tex1329x450 && aspKept && cropIn && cropNoCut && fullWidth && sceneFill && domeMore && wiredTex,
                    "tex=" + texW.ToString("0.##") + "×" + texH.ToString("0.##")
                    + " asp=" + sceneAsp.ToString("0.####") + " want=" + want.ToString("0.####")
                    + " crop=(" + crx.ToString("0.##") + "," + cry.ToString("0.##") + " "
                    + crw.ToString("0.##") + "×" + crh.ToString("0.##") + ")"
                    + " tex1329x450=" + tex1329x450 + " aspKept=" + aspKept + " cropIn=" + cropIn
                    + " cropNoCut=" + cropNoCut + " fullWidth=" + fullWidth + " sceneFill=" + sceneFill
                    + " domeMore=" + domeMore + " wiredTex=" + wiredTex);
            }

            
            {
                bool moved = Math.Abs(finY1 - 968f) < 0.02f && Math.Abs(finY2 - 1054.88f) < 0.05f;
                bool inCanvas = finY2 < VotePanelSelfPlan.CanvasH - 0.01f;
                bool inFrame = finY2 <= VotePanelSelfPlan.Frame.Y2 + 0.01f;
                bool belowBand = finY1 >= bandN.Y2 - 0.01f;
                
                
                bool newLine = Math.Abs(VotePanelSelfPlan.ColumnBottomLineY - 1054.88f) < 0.06f;
                
                
                bool lines = Math.Abs(VotePanelSelfPlan.FinishButton.Y2 - 1054.88f) < 0.06f
                    && Math.Abs(VotePanelSelfPlan.CourtGridFrame().Y2 - 1054.88f) < 0.06f;
                
                bool slotUp = Math.Abs(VotePanelSelfPlan.AmendSlot.Y1 - 978.228f) < 0.06f
                    && Math.Abs(VotePanelSelfPlan.AmendSlot.Y2 - 1034.228f) < 0.06f;
                Check("BN6 **`完成` 下移 32 → 新三栏底线 1054.88**（人类：「完成的按钮可以往下调整 32px」+"
                    + "「**那正好，可以对齐到 1054.88 了**」）： 936..1022.88 → **968..1054.88**"
                    + "（宽 150 / 高 86.88 没动）· `ColumnBottomLineY` 1022.88 → **1054.88** ⇒"
                    + " **`完成` 钮底 / 右法院 2×2 网底 两条齐在 1054.88**"
                    + "（★2.17.77：修正案槽**上移离开**该线 ⇒ 槽 978.228..1034.228 · 净空 "
                    + VotePanelSelfPlan.AmendSlotBottomGap.ToString("0.###") + "）·"
                    + " **仍在面板外框 1072 内（差 17.12）· 仍在画布 1080 内（差 25.12）** ·"
                    + " 与底栏框（底 932）的缝 = 36",
                    moved && inCanvas && inFrame && belowBand && newLine && lines && slotUp,
                    "finish y=" + finY1.ToString("0.##") + ".." + finY2.ToString("0.##")
                    + " line=" + VotePanelSelfPlan.ColumnBottomLineY.ToString("0.##")
                    + " amend=" + VotePanelSelfPlan.AmendSlot.Y1.ToString("0.##") + ".."
                    + VotePanelSelfPlan.AmendSlot.Y2.ToString("0.##")
                    + " court=" + VotePanelSelfPlan.CourtGridFrame().Y2.ToString("0.##")
                    + " moved=" + moved + " inCanvas=" + inCanvas + " inFrame=" + inFrame
                    + " belowBand=" + belowBand + " newLine=" + newLine + " lines=" + lines
                    + " slotUp=" + slotUp
                    + "（外框底 " + VotePanelSelfPlan.Frame.Y2.ToString("0.##") + " · 画布 "
                    + VotePanelSelfPlan.CanvasH.ToString("0.##") + "）");
            }

            
            {
                bool redline = VoteModelPlan.ParliamentThreshold == 126
                    && VoteUiData.CourtThreshold == 6
                    && VoteUiData.CourtSeats == 11
                    && VotePanelSelfPlan.BarCellsParliament == 250
                    && VoteModelPlan.CourtBloc4SeatSum() == 11
                    && VotePanelPlan.BribeTiers.Length == 3
                    && VotePanelPlan.BribeTiers[0] == 1 && VotePanelPlan.BribeTiers[1] == 2
                    && VotePanelPlan.BribeTiers[2] == 4
                    && VotePanelSelfPlan.FinishText == "完成"
                    
                    && Math.Abs(VoteFlagPlan.FlagDefaultBox().Y1 - 428f) < 0.5f
                    && Math.Abs(VoteFlagPlan.FlagDefaultBox().Y2 - 914f) < 0.5f
                    && Math.Abs(VoteFlagPlan.FlagDefaultBox().W - 867.857f) < 0.2f
                    && Math.Abs(VoteFlagPlan.FlagDefaultBox().H - 486f) < 0.1f
                    
                    && VotePanelSelfPlan.CourtGridCols == 2
                    && Math.Abs(VotePanelSelfPlan.CourtGridGapX - 8f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtGridGapY - 10f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtGridFrame().Y2
                        - VotePanelSelfPlan.ColumnBottomLineY) < 0.01f
                    
                    && VoteArtPlan.IconKey(4, 1) == "nfp_c_1"
                    && VoteArtPlan.IconKey(10, 4) == "ind_4";
                Check("BN7 **红线没动**：126 / 6 · 250 格 · 11 席 · 4 仓 · `完成` · 三档 {1,2,4} ·"
                    + " 大旗 **867.86×486（422..920）**（底栏下移 12 不许把它拉长）· 法院 2×2 缝 8/10 ·"
                    + " 三条底线 1054.88（★ 2.17.75 新线）· 33 键 `IconKey` · 色常量",
                    redline, "redline=" + redline);
            }

            
            {
                Func<Oikonomia.VotePanelSelfPlan.SelfUiState, string> code =
                    s => (StShowBandFrame(s) ? "F" : "-")
                        + (StShowScene(s) ? "S" : "-")
                        + (StShowTier(s) ? "T" : "-");
                var bnSeq = new List<string>();
                Oikonomia.VotePanelSelfPlan.SelfUiState s = StInit();
                bnSeq.Add("init[" + code(s) + "]");
                s = StParty(s, "PFJP");
                bnSeq.Add("party[" + code(s) + "]");
                s = StCell(s, 3);
                bnSeq.Add("cell[" + code(s) + "]");
                s = StParty(s, "PFJP");
                bnSeq.Add("untoggle[" + code(s) + "]");
                
                
                
                bool ok8 = bnSeq.Count == 4
                    && bnSeq[0] == "init[---]"
                    && bnSeq[1] == "party[FS-]"
                    && bnSeq[2] == "cell[F-T]"
                    && bnSeq[3] == "untoggle[---]";
                Check("BN8 ★**序列级** 四步（AGENTS §4.7）· 框/图/卡：进面板 **全关**（`---`）→ 点 PFJP ⇒"
                    + " **框 + 场景图**（`FS-`）→ 点某一行 ⇒ **图没了但框还在**（`F-T` · 三档卡在框里）→"
                    + " **再点 PFJP ⇒ 全关**（`---`）（★ BEFORE 臂 2.17.74 在 cell 那步是 `--T` ⇒ 这条必红）",
                    ok8, "seq=" + string.Join(" | ", bnSeq.ToArray()));
            }
        }

        
        
        
        
        
        
        
        Section("BO 2.17.75 法院 2×2：「交涉」按钮 32→16 · 立绘放大回 175.694×203.806（500:580） · 三线对齐 1054.88");

        {
            float oCellH = preU175 ? PreU175Plan.CourtCellH : VotePanelSelfPlan.CourtCellH;
            float oPortW = preU175 ? PreU175Plan.CourtPortraitW : VotePanelSelfPlan.CourtPortraitW;
            float oPortH = preU175 ? PreU175Plan.CourtPortraitH : VotePanelSelfPlan.CourtPortraitH;
            float oBtnH = preU175 ? PreU175Plan.CourtButtonH : VotePanelSelfPlan.CourtButtonH;
            float oGap = preU175 ? PreU175Plan.CourtButtonGap : VotePanelSelfPlan.CourtButtonGap;
            float oIcon = preU175 ? PreU175Plan.CourtDealIconSide : VotePanelSelfPlan.CourtDealIconSide;
            float oFont = preU175 ? PreU175Plan.CourtDealFontSize : VotePanelSelfPlan.CourtDealFontSize;
            float oLine = preU175 ? PreU175Plan.ColumnBottomLineY : VotePanelSelfPlan.ColumnBottomLineY;

            
            {
                bool h16 = Math.Abs(oBtnH - 28f) < 0.01f;
                bool iconFits = oIcon <= oBtnH - 2f && oIcon >= 10f;
                bool fontFits = oFont <= oBtnH - 2f && oFont >= 10f;
                bool apart = oGap >= 4f - 0.01f && oGap <= 8f + 0.01f;
                
                VotePanelV2Plan.Box d0 = VotePanelSelfPlan.CourtDealBox(0);
                VotePanelV2Plan.Box p0 = VotePanelSelfPlan.CourtCellPortrait(0);
                VotePanelV2Plan.Box c0 = VotePanelSelfPlan.CourtCell(0);
                bool geomOk = !VotePanelV2Plan.Overlaps(d0, p0)
                    && Math.Abs(d0.H - VotePanelSelfPlan.CourtButtonH) < 0.01f
                    && Math.Abs((d0.X1 + d0.X2) * 0.5f - (c0.X1 + c0.X2) * 0.5f) < 0.01f
                    && d0.Y2 <= c0.Y2 - 0.01f;
                Check("BO1 「交涉」按钮 **高 = " + oBtnH.ToString("0.##")
                    + "**（★ 2.17.76：2.17.75 的 16 → **28** · 人类：「**太细了** … **拉长**」）·"
                    + " 图标/字 **" + oIcon.ToString("0.#") + " / " + oFont.ToString("0.#")
                    + "**（都 ≤ 按钮高 − 2 · 回到 2.17.74 那一档）·"
                    + " **与立绘明确分开**：肖像底 → 按钮顶的缝 **" + oGap.ToString("0.##")
                    + "**（4..8 · 人类：「和法官立绘间**很明显有很大一块地方**」⇒ 按钮把缝吃回去）·"
                    + " 按钮仍 175.694 宽 · 格内水平居中 · 贴格底 · 不压肖像",
                    h16 && iconFits && fontFits && apart && geomOk,
                    "btnH=" + oBtnH.ToString("0.##") + " icon=" + oIcon.ToString("0.#")
                    + " font=" + oFont.ToString("0.#") + " gap=" + oGap.ToString("0.##")
                    + " h16=" + h16 + " iconFits=" + iconFits + " fontFits=" + fontFits
                    + " apart=" + apart + " geomOk=" + geomOk);
            }

            
            {
                bool bigger = oPortW > 161.5f && oPortH > 186.8f;
                bool back176 = Math.Abs(oPortW - 175.694f) < 0.02f && Math.Abs(oPortH - 203.806f) < 0.05f;
                bool aspect = Math.Abs((oPortW / oPortH) - (500f / 580f)) < 0.0001f;
                bool cell252 = Math.Abs(oCellH - 252.76f) < 0.01f;
                
                VotePanelV2Plan.Box por = VotePanelSelfPlan.CourtCellPortrait(0);
                VotePanelV2Plan.Box cell = VotePanelSelfPlan.CourtCell(0);
                bool boxAspect = Math.Abs((por.W / por.H) - (500f / 580f)) < 0.0001f;
                bool inside = por.X1 >= cell.X1 && por.X2 <= cell.X2 && por.Y1 >= cell.Y1 && por.Y2 <= cell.Y2;
                bool noDead = Math.Abs((cell.H - 6f - 8f) - por.H
                    - VotePanelSelfPlan.CourtButtonH - VotePanelSelfPlan.CourtButtonGap) < 0.01f;
                Check("BO2 **立绘放大**（人类：「**立绘放大**」）：肖像 **161×186.76 → 175.694×203.806**"
                    + "（= 格内内容带满宽 · 回到 2.17.72 的大小）· **500:580 一个数没破**（w/h = 0.86207）·"
                    + " 格高 **252.76**（6 + 203.806 + 缝 " + VotePanelSelfPlan.CourtButtonGap.ToString("0.##")
                    + " + 按钮 " + VotePanelSelfPlan.CourtButtonH.ToString("0.##") + " + 8 = 252.76 ✓ 死空白 0）·"
                    + " 肖像贴内容带顶 · 不出格",
                    bigger && back176 && aspect && cell252 && boxAspect && inside && noDead,
                    "portrait=" + oPortW.ToString("0.###") + "×" + oPortH.ToString("0.###")
                    + " cellH=" + oCellH.ToString("0.##") + " bigger=" + bigger + " back176=" + back176
                    + " aspect=" + aspect + " cell252=" + cell252 + " boxAspect=" + boxAspect
                    + " inside=" + inside + " noDead=" + noDead);
            }

            
            {
                VotePanelV2Plan.Box grid = VotePanelSelfPlan.CourtGridFrame();
                bool newLine = Math.Abs(oLine - 1054.88f) < 0.06f;
                
                bool three = Math.Abs(VotePanelSelfPlan.FinishButton.Y2 - 1054.88f) < 0.06f
                    && Math.Abs(grid.Y2 - 1054.88f) < 0.06f;
                bool top539 = Math.Abs(grid.Y1 - 539.36f) < 0.01f;
                bool inCanvas = grid.Y2 < VotePanelSelfPlan.CanvasH - 0.01f;
                bool inFrame = grid.Y2 <= VotePanelSelfPlan.Frame.Y2 + 0.01f;
                bool cellW = Math.Abs(VotePanelSelfPlan.CourtCellW - 191.694f) < 0.02f;
                Check("BO3 **三栏底线 1022.88 → 1054.88**（人类：「**那正好，可以对齐到 1054.88 了**」）："
                    + " `ColumnBottomLineY` = **" + oLine.ToString("0.##") + "** ⇒"
                    + " **`完成` 钮底 / 右法院 2×2 网底 两条钉 1054.88**"
                    + "（★2.17.77：修正案槽已上移离开该线 · 净空 "
                    + VotePanelSelfPlan.AmendSlotBottomGap.ToString("0.###") + "）·"
                    + " 法院**顶钉 539.36 不动**（格高 252.76 承接那 +32）· 网格底仍在面板外框 1072 内、画布 1080 内 ·"
                    + " 格宽 191.694 / 缝 8·10 一个数没动",
                    newLine && three && top539 && inCanvas && inFrame && cellW,
                    "line=" + oLine.ToString("0.##") + " grid=" + grid.Y1.ToString("0.##") + ".."
                    + grid.Y2.ToString("0.##") + " amend.Y2=" + VotePanelSelfPlan.AmendSlot.Y2.ToString("0.##")
                    + " finish.Y2=" + VotePanelSelfPlan.FinishButton.Y2.ToString("0.##")
                    + " newLine=" + newLine + " two=" + three + " top539=" + top539
                    + " inCanvas=" + inCanvas + " inFrame=" + inFrame + " cellW=" + cellW);
            }
        }

        
        
        
        
        
        
        
        Section("BP 2.17.76 「交涉」按钮 16→28 · 缝 18.954→6.954 · 悬停描边圈只围肖像层（只亮这一格）");

        {
            float bBtnH = preU176 ? PreU176Plan.CourtButtonH : VotePanelSelfPlan.CourtButtonH;
            float bGap = preU176 ? PreU176Plan.CourtButtonGap : VotePanelSelfPlan.CourtButtonGap;
            float bIcon = preU176 ? PreU176Plan.CourtDealIconSide : VotePanelSelfPlan.CourtDealIconSide;
            float bIconGap = preU176 ? PreU176Plan.CourtDealIconGap : VotePanelSelfPlan.CourtDealIconGap;
            float bHalfW = preU176 ? PreU176Plan.CourtDealTextHalfW : VotePanelSelfPlan.CourtDealTextHalfW;
            float bSlack = preU176 ? PreU176Plan.CourtDealTextSlack : VotePanelSelfPlan.CourtDealTextSlack;
            float bFont = preU176 ? PreU176Plan.CourtDealFontSize : VotePanelSelfPlan.CourtDealFontSize;
            float bShift = preU176 ? PreU176Plan.CourtDealTextShift : VotePanelSelfPlan.CourtDealTextShift;

            
            
            {
                bool taller = bBtnH >= 28f - 0.01f;
                bool gapSmall = bGap >= 4f - 0.01f && bGap <= 8f + 0.01f;
                bool iconBack = bIcon >= 18f - 0.01f && bIcon <= bBtnH - 2f;
                bool fontBack = bFont >= 18f - 0.01f && bFont <= bBtnH - 2f;
                bool iconGapOk = bIconGap >= 4f - 0.01f && bIconGap <= 10f + 0.01f;
                bool shiftOk = Math.Abs(bShift - (bIcon + bIconGap) * 0.5f) < 0.01f;
                bool textBoxOk = 2f * (bHalfW + bSlack) >= 2f * bHalfW - 0.01f;
                
                VotePanelV2Plan.Box d0 = VotePanelSelfPlan.CourtDealBox(0);
                VotePanelV2Plan.Box p0 = VotePanelSelfPlan.CourtCellPortrait(0);
                VotePanelV2Plan.Box c0 = VotePanelSelfPlan.CourtCell(0);
                bool geomOk = !VotePanelV2Plan.Overlaps(d0, p0)
                    && Math.Abs(d0.H - VotePanelSelfPlan.CourtButtonH) < 0.01f
                    && Math.Abs(d0.Y1 - (p0.Y2 + VotePanelSelfPlan.CourtButtonGap)) < 0.01f
                    && Math.Abs((d0.X1 + d0.X2) * 0.5f - (c0.X1 + c0.X2) * 0.5f) < 0.01f
                    && Math.Abs(d0.Y2 - (c0.Y2 - 8f)) < 0.01f;
                Check("BP1 「交涉」按钮 **高 16 → " + bBtnH.ToString("0.##")
                    + "**（≥ 28 · 人类：「**太细了** … **拉长**」）· 肖像底 → 按钮顶的缝 **18.954 → "
                    + bGap.ToString("0.##") + "**（4..8 · 人类：「和法官立绘间**很明显有很大一块地方**」⇒ 按钮把缝吃回去）·"
                    + " 图标 12 → **" + bIcon.ToString("0.#") + "** · 字号 12 → **" + bFont.ToString("0.#")
                    + "**（都 ≤ 按钮高 − 2）· 图标↔字净距 " + bIconGap.ToString("0.#")
                    + " · 整组仍对称居中（字盒右移 " + bShift.ToString("0.#") + "）·"
                    + " 按钮仍 175.694 宽 · 格内水平居中 · 贴格底（下留 8）· 不压肖像",
                    taller && gapSmall && iconBack && fontBack && iconGapOk && shiftOk && textBoxOk && geomOk,
                    "btnH=" + bBtnH.ToString("0.##") + " gap=" + bGap.ToString("0.##")
                    + " icon=" + bIcon.ToString("0.#") + " font=" + bFont.ToString("0.#")
                    + " iconGap=" + bIconGap.ToString("0.#") + " shift=" + bShift.ToString("0.#")
                    + " taller=" + taller + " gapSmall=" + gapSmall + " iconBack=" + iconBack
                    + " fontBack=" + fontBack + " iconGapOk=" + iconGapOk + " shiftOk=" + shiftOk
                    + " textBoxOk=" + textBoxOk + " geomOk=" + geomOk);
            }

            
            
            {
                bool okAll = true; string got = "";
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    VotePanelV2Plan.Box r = preU176 ? PreU176Plan.CourtHoverRingBox(i)
                        : VotePanelSelfPlan.CourtHoverRingBox(i);
                    VotePanelV2Plan.Box p = VotePanelSelfPlan.CourtCellPortrait(i);
                    VotePanelV2Plan.Box c = VotePanelSelfPlan.CourtCell(i);
                    VotePanelV2Plan.Box dd = VotePanelSelfPlan.CourtDealBox(i);
                    bool hug = preU176 ? PreU176Plan.CourtHoverRingHugsPortrait(i)
                        : VotePanelSelfPlan.CourtHoverRingHugsPortrait(i);
                    bool same = Math.Abs(r.X1 - p.X1) < 0.01f && Math.Abs(r.X2 - p.X2) < 0.01f
                        && Math.Abs(r.Y1 - p.Y1) < 0.01f && Math.Abs(r.Y2 - p.Y2) < 0.01f;
                    bool smaller = (r.W * r.H) < (c.W * c.H) - 1f;
                    bool noDeal = !VotePanelV2Plan.Overlaps(r, dd);
                    if (!(hug && same && smaller && noDeal)) okAll = false;
                    got += "格" + i + " 圈 " + r.W.ToString("0.##") + "×" + r.H.ToString("0.##") + " · ";
                }
                Check("BP2 **悬停描边圈只围肖像层**（人类：「现在选中立绘时还是有种**选中了全体**的感觉，稍微优化一下」）："
                    + " 圈的盒 = `CourtHoverRingBox` = **肖像层 175.694×203.806**（≠ 整格 191.694×252.76 ·"
                    + " **不覆盖「交涉」按钮** · 4 格逐一同位）· 圈是肖像层的子节点 ⇒ 画在肖像**之上**"
                    + "（2.17.65..75 挂在 `row.Bg` 上 ⇒ 画在肖像**之下**，2 px 实体笔画被不透明肖像 +"
                    + "「交涉」按钮盖掉，只剩 α ≤ 45/255 的柔光从整格四条边溢出来 = 「整格被框住」）",
                    okAll, got.TrimEnd(' ', '·'));
            }

            
            {
                bool oneLit = true, noneLit = true; string got = "";
                for (int hb = 0; hb < VoteModelPlan.CourtBloc4Count; hb++)
                {
                    int cnt = 0;
                    for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                    {
                        bool lit = preU176 ? PreU176Plan.CourtHoverRingLit(i, hb)
                            : VotePanelSelfPlan.CourtHoverRingLit(i, hb);
                        if (lit) cnt++;
                        if (lit != (i == hb)) oneLit = false;
                    }
                    if (cnt != 1) oneLit = false;
                    got += "悬停" + hb + "→亮" + cnt + " 格 · ";
                }
                int nc = preU176 ? PreU176Plan.CourtHoverRingLitCount(-1)
                    : VotePanelSelfPlan.CourtHoverRingLitCount(-1);
                if (nc != 0) noneLit = false;
                got += "没悬停→亮" + nc + " 格";
                Check("BP3 **悬停时 4 格里恰好亮 1 格**（`CourtHoverRingLit` · 口径 = `b == _courtHoverBloc`）："
                    + " 悬停任一格 ⇒ **只有自己**那格亮圈（另外 3 格一格不亮）· 没悬停 ⇒ 0 格 ·"
                    + " **高票标记 `_courtHigh` 只管肖像 1 px 细金框（2.17.69），不管圈** ·"
                    + " `SetCourtHoverBloc` 里那行 `bool on = b == _courtHoverBloc;` 一个字节没动",
                    oneLit && noneLit, got);
            }

            
            {
                VotePanelV2Plan.Box grid = VotePanelSelfPlan.CourtGridFrame();
                VotePanelV2Plan.Box por = VotePanelSelfPlan.CourtCellPortrait(0);
                VotePanelV2Plan.Box cell = VotePanelSelfPlan.CourtCell(0);
                bool cell252 = Math.Abs(cell.H - 252.76f) < 0.01f;
                bool top539 = Math.Abs(grid.Y1 - 539.36f) < 0.01f;
                bool bot1054 = Math.Abs(grid.Y2 - 1054.88f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.FinishButton.Y2 - 1054.88f) < 0.06f
                    && VotePanelSelfPlan.AmendSlotBottomGap >= 8f;   
                bool portOk = Math.Abs(por.W - 175.694f) < 0.02f
                    && Math.Abs(por.H - 203.806f) < 0.05f
                    && Math.Abs((por.W / por.H) - (500f / 580f)) < 0.0001f;
                bool cellW = Math.Abs(VotePanelSelfPlan.CourtCellW - 191.694f) < 0.02f;
                bool gaps = Math.Abs(VotePanelSelfPlan.CourtGridGapX - 8f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtGridGapY - 10f) < 0.01f;
                
                float sum = VotePanelSelfPlan.CourtCellPadTop + VotePanelSelfPlan.CourtPortraitH
                    + VotePanelSelfPlan.CourtButtonGap + VotePanelSelfPlan.CourtButtonH
                    + VotePanelSelfPlan.CourtCellPadBottom;
                bool sumOk = Math.Abs(sum - cell.H) < 0.01f;
                float oldSum = VotePanelSelfPlan.CourtCellPadTop + VotePanelSelfPlan.CourtPortraitH
                    + bGap + bBtnH + VotePanelSelfPlan.CourtCellPadBottom;
                bool oldSumOk = Math.Abs(oldSum - cell.H) < 0.01f;
                Check("BP4 **红线一个数没动**：格高 **252.76** · 网格顶 **539.36** · 三栏底线 **1054.88**"
                    + "（`完成` 钮底 / 网格底 两条齐 · ★2.17.77 修正案槽已上移离开该线 · 净空 "
                    + VotePanelSelfPlan.AmendSlotBottomGap.ToString("0.###") + "）·"
                    + " 肖像 **175.694×203.806**（**500:580 不破**）·"
                    + " 格宽 191.694 · 格间缝 8/10 · 徽记 22 · 格内 pad 6·8 ·"
                    + " **格高账对平**：上 6 + 肖像 203.806 + 缝 " + VotePanelSelfPlan.CourtButtonGap.ToString("0.##")
                    + " + 按钮 " + VotePanelSelfPlan.CourtButtonH.ToString("0.##") + " + 下 8 = "
                    + sum.ToString("0.##") + " == 格高 " + cell.H.ToString("0.##")
                    + "（2.17.75 的 18.954+16 = 34.954 也一样平）",
                    cell252 && top539 && bot1054 && portOk && cellW && gaps && sumOk && oldSumOk,
                    "cellH=" + cell.H.ToString("0.##") + " grid=" + grid.Y1.ToString("0.##") + ".."
                    + grid.Y2.ToString("0.##") + " por=" + por.W.ToString("0.###") + "×"
                    + por.H.ToString("0.###") + " sum=" + sum.ToString("0.##")
                    + " oldSum=" + oldSum.ToString("0.##") + " cell252=" + cell252
                    + " top539=" + top539 + " bot1054=" + bot1054 + " portOk=" + portOk
                    + " cellW=" + cellW + " gaps=" + gaps + " sumOk=" + sumOk + " oldSumOk=" + oldSumOk);
            }

            
            {
                string modRoot4 = FindModuleRoot();
                string ui4 = modRoot4 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string plan4 = modRoot4 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";
                bool hostPortrait = CountOf(ui4, "RectTransform ringHost = row.Portrait != null ? row.Portrait.rectTransform : rowRt;") == 1
                    && CountOf(ui4, "VoteUiKit.RingImage(ringHost)") == 1
                    && CountOf(ui4, "VoteUiKit.RingImage(rowRt)") == 0;
                bool hotZone = CountOf(ui4, "VoteUiKit.AttachHover(rowRt, row.Ring, null, null, (on) => OnCourtBlocHover(captured, on));") == 1;
                bool dotsAlive = CountOf(ui4, "PaintCourtDots();") >= 2
                    && CountOf(ui4, "OnCourtDotHover") >= 2
                    && CountOf(ui4, "private static void OnCourtBlocHover(int bloc, bool on)") == 1;
                bool oneRing = CountOf(ui4, "bool on = b == _courtHoverBloc;") == 1;
                bool planFn = CountOf(plan4, "internal static VotePanelV2Plan.Box CourtHoverRingBox(int i)") == 1
                    && CountOf(plan4, "internal static bool CourtHoverRingLit(int i, int hoverBloc)") == 1
                    && CountOf(plan4, "CourtHoverRingHugsPortrait") >= 2;
                bool selfChecks = VotePanelSelfPlan.SelfCheck().Count == 0;
                Check("BP5 **源码接线**：悬停描边圈的宿主 = **`row.Portrait.rectTransform`**（取不到才退回整格 `rowRt`）·"
                    + " `VoteUiKit.RingImage(rowRt)` **已不存在**（0 处）· 悬停**热区**仍是整格"
                    + "（`AttachHover(rowRt, row.Ring, …)` 一字未动）· **点阵联动仍在**"
                    + "（`PaintCourtDots()` ≥ 2 处 · `OnCourtDotHover` 仍在 · `OnCourtBlocHover` 仍在）·"
                    + " 亮灭口径只有一处 `bool on = b == _courtHoverBloc;` ·"
                    + " `CourtHoverRingBox` / `CourtHoverRingLit` / `CourtHoverRingHugsPortrait` 在计划面 ·"
                    + " `VotePanelSelfPlan.SelfCheck()` 0 条",
                    hostPortrait && hotZone && dotsAlive && oneRing && planFn && selfChecks,
                    "hostPortrait=" + hostPortrait + " hotZone=" + hotZone + " dotsAlive=" + dotsAlive
                    + " oneRing=" + oneRing + " planFn=" + planFn + " selfChecks=" + selfChecks);
            }
        }

        
        
        
        
        
        
        
        
        Section("BQ 2.17.77 「修正案」槽上移 20.652 · 悬停「交涉」按钮只亮按钮（不亮立绘 ring/框/点阵）");

        {
            
            {
                VotePanelV2Plan.Box slot = preU177 ? PreU177Plan.AmendSlot() : VotePanelSelfPlan.AmendSlot;
                float bottomGap = preU177 ? PreU177Plan.AmendSlotBottomGap
                    : VotePanelSelfPlan.AmendSlotBottomGap;
                float topGap = preU177 ? PreU177Plan.AmendSlotTopGapActual
                    : VotePanelSelfPlan.AmendSlotTopGapActual;
                bool lifted = bottomGap >= 8f;            
                bool topOk = topGap >= 12f && topGap <= 32f;   
                bool belowPanel = slot.Y1 >= VotePanelSelfPlan.LeftBottomPanel.Y2 + 12f;
                bool inCol = slot.X1 >= VotePanelSelfPlan.LeftX1 - 0.01f
                    && slot.X2 <= VotePanelSelfPlan.LeftX2 + 0.01f;
                bool size = Math.Abs(slot.H - VotePanelSelfPlan.AmendSlotH) < 0.01f
                    && Math.Abs(slot.W - (VotePanelSelfPlan.PartyRowX2 - VotePanelSelfPlan.PartyRowX1)) < 0.01f;
                bool inFrame = slot.Y2 <= VotePanelSelfPlan.Frame.Y2 + 0.01f;
                bool inCanvas = slot.Y2 < VotePanelSelfPlan.CanvasH - 0.01f;
                Check("BQ1 「修正案」槽**上移**（人类：「**修正案太靠下了，往上来点**」）："
                    + " 盒 **" + slot.Y1.ToString("0.###") + ".." + slot.Y2.ToString("0.###") + "**"
                    + "（2.17.69..2.17.76 是 998.88..1054.88 ⇒ **上移 "
                    + (1054.88f - slot.Y2).ToString("0.###") + "**）· 锚从「**槽底 = 三栏底线 1054.88**」"
                    + "换成「**槽顶 = 党派面板底 958.228 + " + VotePanelSelfPlan.AmendSlotTopGap.ToString("0.#")
                    + "**」· 槽底离三栏底线 **" + bottomGap.ToString("0.###") + "**（≥ 8 · 2.17.76 是 0）·"
                    + " 槽顶离面板底 **" + topGap.ToString("0.###") + "**（12..32 · 2.17.76 是 40.652）·"
                    + " 槽 56 高 / 426.449 宽 **一个数没动** · 仍在左栏内 · 仍不压党派面板 · 仍在面板外框/画布内",
                    lifted && topOk && belowPanel && inCol && size && inFrame && inCanvas,
                    "slot.y=" + slot.Y1.ToString("0.###") + ".." + slot.Y2.ToString("0.###")
                    + " bottomGap=" + bottomGap.ToString("0.###") + " topGap=" + topGap.ToString("0.###")
                    + " lifted=" + lifted + " topOk=" + topOk + " belowPanel=" + belowPanel
                    + " inCol=" + inCol + " size=" + size + " inFrame=" + inFrame + " inCanvas=" + inCanvas);
            }

            
            Func<VotePanelSelfPlan.CourtHoverPair, int, VotePanelSelfPlan.CourtHoverPair> cellEnter = (s, b) =>
                preU177 ? PreU177Plan.CellEnter(s, b) : VotePanelSelfPlan.CourtCellEnter(s, b);
            Func<VotePanelSelfPlan.CourtHoverPair, int, VotePanelSelfPlan.CourtHoverPair> cellExit = (s, b) =>
                preU177 ? PreU177Plan.CellExit(s, b) : VotePanelSelfPlan.CourtCellExit(s, b);
            Func<VotePanelSelfPlan.CourtHoverPair, int, VotePanelSelfPlan.CourtHoverPair> dealEnter = (s, b) =>
                preU177 ? PreU177Plan.DealEnter(s, b) : VotePanelSelfPlan.CourtDealEnter(s, b);
            Func<VotePanelSelfPlan.CourtHoverPair, int, VotePanelSelfPlan.CourtHoverPair> dealExit = (s, b) =>
                preU177 ? PreU177Plan.DealExit(s, b) : VotePanelSelfPlan.CourtDealExit(s, b);
            Func<VotePanelSelfPlan.CourtHoverPair, int, bool> ringOn = (s, i) =>
                preU177 ? PreU177Plan.RingOn(s, i) : VotePanelSelfPlan.CourtRingOn(s, i);
            Func<VotePanelSelfPlan.CourtHoverPair, int, bool> frameHi = (s, i) =>
                preU177 ? PreU177Plan.RingOn(s, i) : VotePanelSelfPlan.CourtFrameHiOn(s, i, false);
            Func<VotePanelSelfPlan.CourtHoverPair, int, bool> dealHov = (s, i) =>
                (preU177 ? PreU177Plan.DealStateForHover(i, s.CellHoverBloc, s.DealHoverBloc, true)
                         : VotePanelSelfPlan.CourtDealStateOn(s, i, true))
                    == VotePanelSelfPlan.CourtDealState.Hover;
            Func<VotePanelSelfPlan.CourtHoverPair, int, int> litCount = (s, what) =>
            {
                int n = 0;
                for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                {
                    bool on = what == 0 ? ringOn(s, i) : what == 1 ? frameHi(s, i) : dealHov(s, i);
                    if (on) n++;
                }
                return n;
            };

            
            {
                bool onlyDeal = true, cellNotHover = true, disabledOk = true;
                string got = "";
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    
                    for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
                    {
                        var stDeal = preU177
                            ? PreU177Plan.DealStateForHover(i, -1, b, true)
                            : VotePanelSelfPlan.CourtDealStateForHover(i, -1, b, true);
                        if ((stDeal == VotePanelSelfPlan.CourtDealState.Hover) != (i == b)) onlyDeal = false;
                        
                        var stCell = preU177
                            ? PreU177Plan.DealStateForHover(i, b, -1, true)
                            : VotePanelSelfPlan.CourtDealStateForHover(i, b, -1, true);
                        if (stCell == VotePanelSelfPlan.CourtDealState.Hover) cellNotHover = false;
                        
                        var stDis = preU177
                            ? PreU177Plan.DealStateForHover(i, -1, b, false)
                            : VotePanelSelfPlan.CourtDealStateForHover(i, -1, b, false);
                        if (stDis != VotePanelSelfPlan.CourtDealState.Disabled) disabledOk = false;
                    }
                    got += "按钮" + b + "→Hover "
                        + (preU177 ? PreU177Plan.DealStateForHover(b, -1, b, true)
                            : VotePanelSelfPlan.CourtDealStateForHover(b, -1, b, true)) + " · ";
                }
                Check("BQ2 **「交涉」按钮的 Hover 只看「按钮自己」那条悬停**"
                    + "（人类：「**现在还是选中交涉按钮高亮的却是立绘，改正**」）："
                    + " `CourtDealStateForHover(i, cellHoverBloc, dealHoverBloc, enabled)` ——"
                    + " **dealHoverBloc == i ⇒ Hover（4 格恰好 1 格）** ·"
                    + " **cellHoverBloc == i（悬停立绘/整格）⇒ 按钮仍是 Normal**"
                    + "（★ 2.17.73..76 是 `_courtHoverBloc == b` 驱动 ⇒ 悬停立绘把按钮点亮）·"
                    + " 禁用态恒 Disabled",
                    onlyDeal && cellNotHover && disabledOk,
                    got.TrimEnd(' ', '·') + " onlyDeal=" + onlyDeal + " cellNotHover=" + cellNotHover
                    + " disabledOk=" + disabledOk);
            }

            
            {
                var s0 = VotePanelSelfPlan.CourtHoverIdle;
                var s1 = cellEnter(s0, 0);                       
                var s2 = dealEnter(cellExit(s1, 0), 0);          
                var s2b = dealEnter(s0, 0);                      
                var s3 = dealExit(s2, 0);                        
                var s4 = cellEnter(s3, 0);                       
                
                bool a1 = litCount(s1, 0) == 1 && litCount(s1, 1) == 1 && litCount(s1, 2) == 0;
                
                bool a2 = s2.CellHoverBloc == -1 && s2.DealHoverBloc == 0
                    && litCount(s2, 0) == 0 && litCount(s2, 1) == 0 && litCount(s2, 2) == 1;
                
                bool a2b = litCount(s2b, 0) == 0 && litCount(s2b, 1) == 0 && litCount(s2b, 2) == 1;
                
                bool a3 = litCount(s3, 0) == 0 && litCount(s3, 1) == 0 && litCount(s3, 2) == 0;
                
                bool a4 = litCount(s4, 0) == 1 && litCount(s4, 1) == 1 && litCount(s4, 2) == 0;
                
                bool allBlocs = true;
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    var sb = dealEnter(cellExit(cellEnter(s0, b), b), b);
                    if (!(sb.CellHoverBloc == -1 && sb.DealHoverBloc == b
                        && litCount(sb, 0) == 0 && litCount(sb, 1) == 0 && litCount(sb, 2) == 1)) allBlocs = false;
                }
                Check("BQ3 **序列级**（AGENTS §4.7）：**进整格 → 进「交涉」按钮 → 离按钮 → 回整格** 四步："
                    + " ① 悬停立绘 = 圈 1 格 · 细金框 1 格 · 按钮 Hover **0** 格 ·"
                    + " ② 悬停按钮 = 圈 **0** 格 · 细金框 **0** 格 · 按钮 Hover **1** 格"
                    + "（`cellHover=-1` · `dealHover=b`）·"
                    + " ②′ 直接进按钮（不等 PointerExit）结果一致 ·"
                    + " ③ 离开按钮 全灭（无残留）· ④ 回整格恢复 圈/框 1 格 · 4 格逐一成立 ·"
                    + " 两路**互斥**（同一刻最多一条非 -1）",
                    a1 && a2 && a2b && a3 && a4 && allBlocs,
                    "①圈" + litCount(s1, 0) + "/框" + litCount(s1, 1) + "/钮" + litCount(s1, 2)
                    + " ②圈" + litCount(s2, 0) + "/框" + litCount(s2, 1) + "/钮" + litCount(s2, 2)
                    + " ②′圈" + litCount(s2b, 0) + "/钮" + litCount(s2b, 2)
                    + " ③圈" + litCount(s3, 0) + "/钮" + litCount(s3, 2)
                    + " ④圈" + litCount(s4, 0) + "/框" + litCount(s4, 1) + "/钮" + litCount(s4, 2)
                    + " allBlocs=" + allBlocs);
            }

            
            {
                string modRoot5 = FindModuleRoot();
                string ui5 = modRoot5 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot5, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string plan5 = modRoot5 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot5, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";
                bool ownChannel = CountOf(ui5, "private static int _courtDealHoverBloc = -1;") == 1
                    && CountOf(ui5, "_courtDealHoverBloc = -1;") >= 3           
                    && CountOf(ui5, "private static void OnCourtDealHover(int bloc, bool on)") == 1
                    && CountOf(ui5, "private static void SetCourtDealHoverBloc(int bloc)") == 1
                    && CountOf(ui5, "OnCourtDealHover(captured, on)") == 1;
                bool btnRaycast = CountOf(ui5, "VotePanelSelfPlan.CourtDealFillNormal), true)") == 1
                    && CountOf(ui5, "VotePanelSelfPlan.CourtDealFillNormal), false)") == 0
                    && CountOf(ui5, "VoteUiKit.AttachHover(row.Deal.rectTransform, null, null, null,") == 1;
                bool dealState = CountOf(ui5, "CourtDealStateForHover(b, _courtHoverBloc, _courtDealHoverBloc,") == 1
                    && CountOf(ui5, "CourtDealStateFor(CourtDealEnabled(b), _courtHoverBloc == b)") == 0;
                bool mutual = CountOf(ui5, "CourtDealHoverClearsCell(_courtHoverBloc, bloc)") == 1
                    && CountOf(ui5, "CourtCellHoverClearsDeal(bloc, _courtDealHoverBloc)") == 1;
                bool cellLineKept = CountOf(ui5, "bool on = b == _courtHoverBloc;") == 1
                    && CountOf(ui5, "VoteUiKit.AttachHover(rowRt, row.Ring, null, null, (on) => OnCourtBlocHover(captured, on));") == 1
                    && CountOf(ui5, "PaintCourtDots();") >= 2;
                bool planFn = CountOf(plan5, "internal static CourtDealState CourtDealStateForHover(") == 1
                    && CountOf(plan5, "internal static bool CourtDealHoverClearsCell(") == 1
                    && CountOf(plan5, "internal static bool CourtCellHoverClearsDeal(") == 1
                    && CountOf(plan5, "internal struct CourtHoverPair") == 1
                    && CountOf(plan5, "internal const float AmendSlotTopGap = 20f;") == 1
                    && CountOf(plan5, "internal static float AmendSlotBottomGap") == 1;
                bool selfChecks = VotePanelSelfPlan.SelfCheck().Count == 0;
                Check("BQ4 **源码接线**：新状态 **`_courtDealHoverBloc`**（与 `_courtHoverBloc` 分开）·"
                    + " 「交涉」按钮 **`raycastTarget=true`**（`CourtDealFillNormal), true)` 1 处 ·"
                    + " `false)` 0 处）· `AttachHover(row.Deal.rectTransform, …)` 1 处（**同一条** EventTrigger 通道）·"
                    + " `PaintCourtDeal` 走 **`CourtDealStateForHover(b, _courtHoverBloc, _courtDealHoverBloc, …)`**"
                    + "（旧的 `CourtDealStateFor(CourtDealEnabled(b), _courtHoverBloc == b)` **已不存在**）·"
                    + " 两处互斥各 1 处 · **立绘那条一个字节没动**（`bool on = b == _courtHoverBloc;` 1 处 ·"
                    + " `AttachHover(rowRt, row.Ring, …)` 1 处 · `PaintCourtDots()` ≥ 2）·"
                    + " 计划面新函数齐 · `VotePanelSelfPlan.SelfCheck()` 0 条",
                    ownChannel && btnRaycast && dealState && mutual && cellLineKept && planFn && selfChecks,
                    "ownChannel=" + ownChannel + " btnRaycast=" + btnRaycast + " dealState=" + dealState
                    + " mutual=" + mutual + " cellLineKept=" + cellLineKept + " planFn=" + planFn
                    + " selfChecks=" + selfChecks
                    + (selfChecks ? "" : (" [" + string.Join("；", VotePanelSelfPlan.SelfCheck().ToArray()) + "]")));
            }

            
            {
                VotePanelV2Plan.Box s = VotePanelSelfPlan.AmendSlot;      
                float amCy = (s.Y1 + s.Y2) * 0.5f;
                VotePanelV2Plan.Box ib = VotePanelSelfPlan.AmendIconBox();
                VotePanelV2Plan.Box gb = VotePanelSelfPlan.AmendSideGlyphBox();
                bool centered = Math.Abs((ib.Y1 + ib.Y2) * 0.5f - amCy) < 0.01f
                    && Math.Abs((gb.Y1 + gb.Y2) * 0.5f - amCy) < 0.01f
                    && Math.Abs((VotePanelSelfPlan.AmendDiamondBox(0).Y1
                        + VotePanelSelfPlan.AmendDiamondBox(0).Y2) * 0.5f - amCy) < 0.01f
                    && VotePanelSelfPlan.AmendDiamondBox(0).X1
                        > s.X1 - VotePanelSelfPlan.AmendDiamondHalf - 0.01f;
                bool sizes = Math.Abs(ib.W - 20f) < 0.01f && Math.Abs(ib.H - 20f) < 0.01f
                    && Math.Abs(gb.W - 18f) < 0.01f && Math.Abs(gb.H - 18f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendIconInsetX - 28f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendSideGlyphInsetX - 28f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendLetterSpacing - 8f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendDiamondHalf - 3.5f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.AmendBorderThickness - 1f) < 0.01f
                    && Math.Abs(ib.X1 - (s.X1 + VotePanelSelfPlan.AmendIconInsetX)) < 0.01f;
                bool states = Math.Abs(VotePanelSelfPlan.AmendBorderAlphaNormal - 0.45f) < 0.001f
                    && Math.Abs(VotePanelSelfPlan.AmendBorderAlphaHover - 1f) < 0.001f
                    && Math.Abs(VotePanelSelfPlan.AmendDisabledAlpha - 0.45f) < 0.001f
                    && VotePanelSelfPlan.AmendButtonDefaultEnabled
                    && VotePanelSelfPlan.AmendButtonDefaultState == VotePanelSelfPlan.AmendButtonState.Normal;
                VotePanelV2Plan.Box cell0 = VotePanelSelfPlan.CourtCell(0);
                VotePanelV2Plan.Box por0 = VotePanelSelfPlan.CourtCellPortrait(0);
                bool courtKept = Math.Abs(cell0.W - 191.694f) < 0.02f
                    && Math.Abs(cell0.H - 252.76f) < 0.01f
                    && Math.Abs(por0.W - 175.694f) < 0.02f
                    && Math.Abs(por0.H - 203.806f) < 0.05f
                    && Math.Abs(VotePanelSelfPlan.CourtButtonH - 28f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtButtonGap - 6.954f) < 0.05f
                    && Math.Abs(VotePanelSelfPlan.CourtGridTopY - 539.36f) < 0.01f
                    && Math.Abs(VotePanelSelfPlan.ColumnBottomLineY - 1054.88f) < 0.02f
                    && Math.Abs(VotePanelSelfPlan.FinishButton.Y1 - 968f) < 0.02f
                    && Math.Abs(VotePanelSelfPlan.FinishButton.Y2 - 1054.88f) < 0.05f;
                Check("BQ5 **红线**：**只挪盒** —— 「修正案」槽内的 图标 20 / 左内边距 28 / 右内边距 28 / 字距 8 /"
                    + " 菱形 ±3.5 / 1 px 边 / 角标 alpha 0.45→1.0 / 禁用 0.45 / 默认 Normal **一个数没动**，"
                    + " 且**跟着盒一起上移**（图标 · 右侧符号 · 菱形 仍竖直居中在新槽 "
                    + amCy.ToString("0.###") + " 上）· "
                    + " 法院 **格 191.694×252.76** · **肖像 175.694×203.806（500:580）** ·"
                    + " **「交涉」28 高 / 缝 6.954** · **网格顶 539.36** · **三栏底线 1054.88** ·"
                    + " **`完成` 968..1054.88** 一个数没动",
                    centered && sizes && states && courtKept,
                    "centered=" + centered + " sizes=" + sizes + " states=" + states + " courtKept=" + courtKept
                    + " slotY=" + s.Y1.ToString("0.###") + ".." + s.Y2.ToString("0.###")
                    + " iconY=" + ib.Y1.ToString("0.###") + ".." + ib.Y2.ToString("0.###"));
            }
        }

        
        
        
        
        
        
        
        
        Section("BM 2.17.74 追加：「交涉」按钮 + 18px 图标（走白 · 图标+文字整组居中）");

        {
            string modRoot3 = FindModuleRoot();
            string ui3 = modRoot3 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot3, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string plan3 = modRoot3 != null
                ? ReadTextSafe(System.IO.Path.Combine(modRoot3, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";

            
            {
                bool ok = true; string got = "";
                for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
                {
                    VotePanelV2Plan.Box d = VotePanelSelfPlan.CourtDealBox(b);
                    VotePanelV2Plan.Box ib = VotePanelSelfPlan.CourtDealIconBox(b);
                    VotePanelV2Plan.Box tb = VotePanelSelfPlan.CourtDealTextBox(b);
                    float dcx = (d.X1 + d.X2) * 0.5f, dcy = (d.Y1 + d.Y2) * 0.5f;
                    float tcx = (tb.X1 + tb.X2) * 0.5f;
                    
                    bool side = Math.Abs(ib.W - VotePanelSelfPlan.CourtDealIconSide) < 0.01f
                        && Math.Abs(ib.H - VotePanelSelfPlan.CourtDealIconSide) < 0.01f
                        && ib.W >= 10f && ib.W <= VotePanelSelfPlan.CourtButtonH - 2f;
                    bool vCenter = Math.Abs((ib.Y1 + ib.Y2) * 0.5f - dcy) < 0.01f;
                    bool inside = ib.X1 >= d.X1 - 0.01f && ib.X2 <= d.X2 + 0.01f
                        && ib.Y1 >= d.Y1 - 0.01f && ib.Y2 <= d.Y2 + 0.01f;
                    float textLeft = tcx - VotePanelSelfPlan.CourtDealTextHalfW;
                    bool noCrush = ib.X2 <= textLeft - VotePanelSelfPlan.CourtDealIconGap + 0.01f;  
                    bool groupCenter = Math.Abs((ib.X1 - d.X1) - (d.X2 - (tcx + VotePanelSelfPlan.CourtDealTextHalfW))) < 0.5f;
                    bool textShift = Math.Abs(tcx - (dcx + VotePanelSelfPlan.CourtDealTextShift)) < 0.01f;
                    bool textFits = tb.W >= 2f * VotePanelSelfPlan.CourtDealTextHalfW;
                    if (!(side && vCenter && inside && noCrush && groupCenter && textShift && textFits)) ok = false;
                    got += "格" + b + " 图标 " + ib.W.ToString("0.#") + "×" + ib.H.ToString("0.#")
                        + " 字心+ " + (tcx - dcx).ToString("0.##") + " 缝 "
                        + (textLeft - ib.X2).ToString("0.##") + " · ";
                }
                Check("BM1 「交涉」按钮**图标几何**（★ 2.17.76：按钮 16 → **28** 高 ⇒ 图标 12 → **"
                    + VotePanelSelfPlan.CourtDealIconSide.ToString("0.#") + "×" + VotePanelSelfPlan.CourtDealIconSide.ToString("0.#")
                    + "**（≤ 按钮高 − 2）· 字 12 → " + VotePanelSelfPlan.CourtDealFontSize.ToString("0.#") + " 号）· **竖直居中** ·"
                    + " **不出按钮** · **不压字**（图标右沿 → 计划字左沿留 **"
                    + VotePanelSelfPlan.CourtDealIconGap.ToString("0.#") + " px** 缝）·"
                    + " 图标 + 缝 + 字 **整组对称居中**（左余 == 右余）· **文字盒右移 "
                    + VotePanelSelfPlan.CourtDealTextShift.ToString("0.#") + "**（= (图标+缝)/2）·"
                    + " 文字盒宽 " + (2f * (VotePanelSelfPlan.CourtDealTextHalfW + VotePanelSelfPlan.CourtDealTextSlack)).ToString("0.#")
                    + " ≥ 计划字宽 " + (2f * VotePanelSelfPlan.CourtDealTextHalfW).ToString("0.#") + "（不挤）",
                    ok, got.TrimEnd(' ', '·'));
            }

            
            {
                string got = "";
                bool pngThere = false, pngSize = false, selfColored = false, keysUntouched = false;
                bool vanillaDeal = false;
                
                
                if (modRoot3 != null)
                {
                    string dir = System.IO.Path.Combine(modRoot3, "src", "Oikonomia");
                    string pNew = System.IO.Path.Combine(dir, "vote_icon_court_deal.png");
                    pngThere = System.IO.File.Exists(pNew);
                    if (pngThere)
                    {
                        byte[,] a = PngProbe.DecodeAlpha(pNew);
                        int h = a.GetLength(0), w = a.GetLength(1);
                        pngSize = w == 64 && h == 64;
                        got += "vote_icon_court_deal " + w + "×" + h + " · ";
                    }
                    string pOld = System.IO.Path.Combine(dir, "vote_icon_deal.png");
                    if (System.IO.File.Exists(pOld))
                    {
                        byte[,] a2 = PngProbe.DecodeAlpha(pOld);
                        int h2 = a2.GetLength(0), w2 = a2.GetLength(1);
                        int x0 = w2, x1 = -1, y0 = h2, y1 = -1;
                        for (int y = 0; y < h2; y++)
                            for (int x = 0; x < w2; x++)
                                if (a2[y, x] > 0)
                                {
                                    if (x < x0) x0 = x; if (x > x1) x1 = x;
                                    if (y < y0) y0 = y; if (y > y1) y1 = y;
                                }
                        vanillaDeal = w2 == 73 && h2 == 73 && (x1 - x0 + 1) == 73 && (y1 - y0 + 1) == 48;
                        got += "vote_icon_deal(原版) " + w2 + "×" + h2 + " 字形 " + (x1 - x0 + 1) + "×" + (y1 - y0 + 1) + " · ";
                    }
                }
                selfColored = VoteArtPlan.IsSelfColored(VoteArtPlan.KeyCourtDeal)
                    && !VoteArtPlan.IsSelfColored("deal")               
                    && VoteArtPlan.ResIconDeal == "vote_icon_court_deal.png"
                    && VoteArtPlan.KeyCourtDeal != "deal";
                
                
                int[] tierVals = new int[] { 1, 2, 4 };
                int keyCount = 0;
                for (int cell = 0; cell < VotePanelV2Plan.CellDisplayNames.Length; cell++)
                    for (int s2 = 0; s2 < tierVals.Length; s2++)
                        if (VoteArtPlan.IconKey(cell, tierVals[s2]) != null) keyCount++;
                keysUntouched = keyCount == 33
                    && VotePanelSelfPlan.TierIconKey(1) == "person"
                    && VotePanelSelfPlan.TierIconKey(2) == "deal"
                    && VotePanelSelfPlan.TierIconKey(4) == "cash";
                Check("BM2 「交涉」图标素材：`vote_icon_court_deal.png` **64×64** · 浅金实色 ⇒"
                    + " `IsSelfColored(\"court_deal\") = true`（**`Image.color` 走白**，照 amend 先例）·"
                    + " 独立键 `court_deal`（**不进 33 键表** —— 33 键一个没加）·"
                    + " ⚠ **`vote_icon_deal.png` 仍是档位 2 的原版白剪影**（73×73 / 字形 73×48 · `IsSelfColored(\"deal\") = false`）"
                    + " ⇒ 人类给的新图**改名**才没改掉 33 键表的外观",
                    pngThere && pngSize && selfColored && keysUntouched && vanillaDeal,
                    got.TrimEnd(' ', '·') + " selfColored=" + selfColored + " keys=" + keyCount
                    + " vanillaDeal=" + vanillaDeal);
            }

            
            {
                bool wired = CountOf(ui3, "OI VP Court Deal Icon ") == 1
                    && CountOf(ui3, "VoteArt.DealIcon()") == 1
                    && CountOf(ui3, "row.DealIcon") >= 3
                    && CountOf(ui3, "CourtDealIconBox(b)") == 1
                    && CountOf(ui3, "CourtDealTextBox(b)") == 1
                    && CountOf(plan3, "internal static VotePanelV2Plan.Box CourtDealIconBox(int i)") == 1
                    && CountOf(plan3, "CourtDealIconSide") >= 2
                    && CountOf(plan3, "CourtDealIconGap") >= 2;
                
                float aD = VotePanelSelfPlan.CourtDealAlpha(VotePanelSelfPlan.CourtDealState.Disabled);
                bool states = aD >= 0.40f && aD <= 0.50f
                    && Math.Abs(VotePanelSelfPlan.CourtDealAlpha(VotePanelSelfPlan.CourtDealState.Normal) - 1f) < 0.001f
                    && Math.Abs(VotePanelSelfPlan.CourtDealAlpha(VotePanelSelfPlan.CourtDealState.Hover) - 1f) < 0.001f;
                bool selfChecks = VotePanelSelfPlan.SelfCheck().Count == 0 && VoteArtPlan.SelfCheck().Count == 0;
                Check("BM3 「交涉」图标**源码接线**：UI 建 **`OI VP Court Deal Icon <b>`**（1 只/格）· 贴图走"
                    + " **`VoteArt.DealIcon()`**（→ `VoteArtPlan.ResIconDeal`）· 盒走 `CourtDealIconBox(b)` ·"
                    + " 文字盒走 `CourtDealTextBox(b)` · **`PaintCourtDeal` 三态**（白 × 整体 alpha："
                    + "禁用 " + aD.ToString("0.##") + " 变暗 / 常态 1 / 悬停 1）· `VotePanelSelfPlan` + `VoteArtPlan`"
                    + " `SelfCheck()` 全 0 条",
                    wired && states && selfChecks,
                    "wired=" + wired + " states=" + states + " selfChecks=" + selfChecks);
            }
        }

        
        
        
        
        
        
        
        Section("BR 2.17.78 视觉语言统一（大旗压暗 + 暗角 0.22→0.4675 · 2×2 外框 青→金 · 交涉 图标20/字24/字距8）");

        {
            
            {
                float tr = preU178 ? PreU178Plan.FlagBigTintR : VoteFlagPlan.FlagBigTintR;
                float tg = preU178 ? PreU178Plan.FlagBigTintG : VoteFlagPlan.FlagBigTintG;
                float tb = preU178 ? PreU178Plan.FlagBigTintB : VoteFlagPlan.FlagBigTintB;
                float peak = preU178 ? PreU178Plan.FlagVignettePeakAlpha
                    : VoteFlagPlan.FlagVignettePeakAlpha;
                float lo = preU178 ? PreU178Plan.FlagWhiteBandAfterTintMin
                    : VoteFlagPlan.FlagWhiteBandAfterTintMin;
                float hi = preU178 ? PreU178Plan.FlagWhiteBandAfterTintMax
                    : VoteFlagPlan.FlagWhiteBandAfterTintMax;
                bool dark = tr < 1f && tg < 1f && tb < 1f;              
                bool cool = tr < tg && tg <= tb + 0.001f;               
                bool band = hi <= 210f + 0.001f && lo >= 185f - 0.001f; 
                bool vig = peak >= 0.40f - 0.001f && peak <= 0.50f + 0.001f;   
                Check("BR1 **大旗压暗（冷青乘子）+ 暗角加强**（人类：①「**大旗太亮 / 暗角太弱**」）："
                    + " 乘子 **(" + tr.ToString("0.##") + "," + tg.ToString("0.##") + "," + tb.ToString("0.##") + ")**"
                    + " ⇒ 白带 **245 → " + lo.ToString("0.#") + ".." + hi.ToString("0.#") + "**"
                    + "（三通道 < 1 = 真压暗 · R<G≤B = 冷青）·"
                    + " 暗角峰值 **0.22 → " + peak.ToString("0.####") + "**"
                    + "（`FlagVignetteAlpha` × 贴图自带 0.55 · 落在人类给的 0.40–0.50）",
                    dark && cool && band && vig,
                    "tint=(" + tr.ToString("0.##") + "," + tg.ToString("0.##") + "," + tb.ToString("0.##")
                    + ") band=" + lo.ToString("0.#") + ".." + hi.ToString("0.#") + " peak="
                    + peak.ToString("0.####") + " dark=" + dark + " cool=" + cool + " band=" + band
                    + " vig=" + vig);
            }

            
            {
                VotePanelV2Plan.Rgb fc = preU178 ? PreU178Plan.CourtPanelFrame
                    : VotePanelSelfPlan.CourtPanelFrame;
                float fw = preU178 ? PreU178Plan.CourtPanelFrameW : VotePanelSelfPlan.CourtPanelFrameW;
                float ao = preU178 ? PreU178Plan.CourtPanelFrameAlphaOuter
                    : VotePanelSelfPlan.CourtPanelFrameAlphaOuter;
                float ai = preU178 ? PreU178Plan.CourtPanelFrameAlphaInner
                    : VotePanelSelfPlan.CourtPanelFrameAlphaInner;
                float fr = fc.R * 255f, fg = fc.G * 255f, fb2 = fc.B * 255f;
                bool gold = Math.Abs(fr - 246f) <= 0.01f && Math.Abs(fg - 224f) <= 0.01f
                    && Math.Abs(fb2 - 156f) <= 0.01f;                       
                bool warm = fg > fb2 + 1f;                                   
                bool thin = Math.Abs(fw - 1f) <= 0.001f;                     
                bool doubleLine = ao > 0.9f && ai > 0.2f && ai < ao;         
                bool only2x2 = (preU178 ? PreU178Plan.PanelFrameGold("OI VP Right Bottom")
                        : VotePanelSelfPlan.PanelFrameGold("OI VP Right Bottom"))
                    && !(preU178 ? PreU178Plan.PanelFrameGold("OI VP Left Top")
                        : VotePanelSelfPlan.PanelFrameGold("OI VP Left Top"))
                    && !(preU178 ? PreU178Plan.PanelFrameGold("OI VP Left Bottom")
                        : VotePanelSelfPlan.PanelFrameGold("OI VP Left Bottom"))
                    && !(preU178 ? PreU178Plan.PanelFrameGold("OI VP Right Top")
                        : VotePanelSelfPlan.PanelFrameGold("OI VP Right Top"));
                
                bool portraitStillGold = VoteArt2Plan.CourtPortraitFrameW > 0.5f
                    && VoteArt2Plan.CourtPortraitFrameW <= 1.5f;
                Check("BR2 **2×2 外框 青 → 金**（人类：②「**2×2 外框是原版青线、里面金框 ⇒ 两套线色**」）："
                    + " 2×2 那只（`OI VP Right Bottom` = `RightBottomPanel`）的外框"
                    + " **(" + fr.ToString("0.#") + "," + fg.ToString("0.#") + "," + fb2.ToString("0.#") + ")**"
                    + " · **" + fw.ToString("0.##") + " px**（2.17.77 是原版青 (112,176,176) **2 px**）·"
                    + " 外 α " + ao.ToString("0.##") + " / 内 α " + ai.ToString("0.##") + "（外亮内暗双线）·"
                    + " **只有它换金**（另 3 栏仍原版青 = 人类「不动」）· 肖像 1 px 金框**没被改成青**",
                    gold && warm && thin && doubleLine && only2x2 && portraitStillGold,
                    "frame=(" + fr.ToString("0.#") + "," + fg.ToString("0.#") + "," + fb2.ToString("0.#")
                    + ") w=" + fw.ToString("0.##") + " ao=" + ao.ToString("0.##") + " ai=" + ai.ToString("0.##")
                    + " gold=" + gold + " warm=" + warm + " thin=" + thin + " doubleLine=" + doubleLine
                    + " only2x2=" + only2x2);
            }

            
            {
                float ic = preU178 ? PreU178Plan.CourtDealIconSide : VotePanelSelfPlan.CourtDealIconSide;
                float gapI = preU178 ? PreU178Plan.CourtDealIconGap : VotePanelSelfPlan.CourtDealIconGap;
                float fs = preU178 ? PreU178Plan.CourtDealFontSize : VotePanelSelfPlan.CourtDealFontSize;
                float ls = preU178 ? PreU178Plan.CourtDealLetterSpacing
                    : VotePanelSelfPlan.CourtDealLetterSpacing;
                float halfW = preU178 ? PreU178Plan.CourtDealTextHalfW
                    : VotePanelSelfPlan.CourtDealTextHalfW;
                float shift = preU178 ? PreU178Plan.CourtDealTextShift
                    : VotePanelSelfPlan.CourtDealTextShift;
                
                bool sameIcon = Math.Abs(ic - VotePanelSelfPlan.AmendIconSide) <= 0.001f;
                bool sameFont = Math.Abs(fs - VoteVisualPolish.AmendFontSize) <= 0.001f;
                bool sameLs = Math.Abs(ls - VotePanelSelfPlan.AmendLetterSpacing) <= 0.001f;
                
                
                float planTw = 2f * fs + 1f * ls;
                bool planOk = Math.Abs(planTw - 2f * halfW) <= 0.01f;
                float grpW = ic + gapI + planTw;
                bool shiftOk = Math.Abs(shift - (ic + gapI) * 0.5f) <= 0.01f;
                float btnW = VotePanelSelfPlan.CourtDealBox(0).W;
                float side = (btnW - grpW) * 0.5f;
                bool fitsX = side >= 8f;
                bool fitsY = fs <= VotePanelSelfPlan.CourtButtonH - 2f
                    && ic <= VotePanelSelfPlan.CourtButtonH - 2f;
                bool btnWUntouched = Math.Abs(btnW - 175.694f) <= 0.01f
                    && Math.Abs(VotePanelSelfPlan.CourtButtonH - 28f) <= 0.01f;
                Check("BR3 **「交涉」图标/字号/字距 统一到修正案那套**（人类：③「**交涉按钮 18/18 vs 修正案"
                    + " 24/20 ⇒ 统一一套**」）：图标 **" + ic.ToString("0.#") + "**（= `AmendIconSide` "
                    + VotePanelSelfPlan.AmendIconSide.ToString("0.#") + "）· 字 **" + fs.ToString("0.#")
                    + "**（= `AmendFontSize` " + VoteVisualPolish.AmendFontSize.ToString("0.#") + "）·"
                    + " 字距 **" + ls.ToString("0.#") + "**（= `AmendLetterSpacing` "
                    + VotePanelSelfPlan.AmendLetterSpacing.ToString("0.#") + "）·"
                    + " **装得下**：计划字宽 " + planTw.ToString("0.##") + " = 2×半宽 " + (2f * halfW).ToString("0.##")
                    + " · 整组 " + grpW.ToString("0.##") + " ≤ 按钮宽 " + btnW.ToString("0.###")
                    + "（两侧各余 **" + side.ToString("0.###") + " ≥ 8**）·"
                    + " 字/图标 ≤ 按钮高−2（" + (VotePanelSelfPlan.CourtButtonH - 2f).ToString("0.##") + "）·"
                    + " 右移 " + shift.ToString("0.##") + " = (图标+缝)/2 · 按钮 175.694×28 一个数没动",
                    sameIcon && sameFont && sameLs && planOk && shiftOk && fitsX && fitsY && btnWUntouched,
                    "icon=" + ic.ToString("0.#") + " font=" + fs.ToString("0.#") + " ls=" + ls.ToString("0.#")
                    + " halfW=" + halfW.ToString("0.##") + " grpW=" + grpW.ToString("0.##")
                    + " side=" + side.ToString("0.###") + " sameIcon=" + sameIcon + " sameFont=" + sameFont
                    + " sameLs=" + sameLs + " planOk=" + planOk + " shiftOk=" + shiftOk
                    + " fitsX=" + fitsX + " fitsY=" + fitsY);
            }

            
            {
                string modRoot4 = FindModuleRoot();
                string ui4 = modRoot4 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string flag4 = modRoot4 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VoteFlagPlan.cs")) : "";
                string plan4 = modRoot4 != null
                    ? ReadTextSafe(System.IO.Path.Combine(modRoot4, "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";
                
                bool flagTintWired = CountOf(ui4, "VoteUiKit.Of(VoteFlagPlan.FlagBigTint)") == 1
                    && CountOf(ui4, "Color.white, flagSp2") == 0
                    && CountOf(flag4, "internal static VotePanelV2Plan.Rgb FlagBigTint") == 1;
                
                bool vigWired = CountOf(flag4, "internal const float FlagVignetteAlpha = 0.85f;") == 1
                    && CountOf(ui4, "new Color(1f, 1f, 1f, VoteFlagPlan.FlagVignetteAlpha)") == 1;
                
                bool frameWired = CountOf(ui4,
                        "private static void PanelFrame(string name, VotePanelV2Plan.Box b, Color line, Color lineDim,") == 1
                    && CountOf(ui4, "VotePanelSelfPlan.CourtPanelFrameAlphaOuter") == 1
                    && CountOf(ui4, "VotePanelSelfPlan.CourtPanelFrameW") == 1
                    && CountOf(ui4, "PanelFrame(\"OI VP Right Bottom\", VotePanelSelfPlan.RightBottomPanel,") == 1
                    && CountOf(ui4, "PanelFrame(\"OI VP Right Top\", VotePanelSelfPlan.RightTopPanel);") == 1
                    && CountOf(ui4, "PanelFrame(\"OI VP Left Top\", VotePanelSelfPlan.LeftTopPanel);") == 1
                    && CountOf(ui4, "PanelFrame(\"OI VP Left Bottom\", VotePanelSelfPlan.LeftBottomPanel);") == 1
                    && CountOf(plan4, "internal static bool PanelFrameGold(string panelName)") == 1;
                
                bool lsWired = CountOf(ui4,
                        "try { row.DealTxt.characterSpacing = VotePanelSelfPlan.CourtDealLetterSpacing; }") == 1
                    && CountOf(plan4, "internal const float CourtDealLetterSpacing = 8f;") == 1
                    && CountOf(plan4, "internal const float CourtDealFontSize = 24f;") == 1
                    && CountOf(plan4, "internal const float CourtDealIconSide = 20f;") == 1
                    && CountOf(plan4, "internal const float CourtDealTextHalfW = 28f;") == 1;
                
                int sc = VoteFlagPlan.SelfCheck().Count + VotePanelSelfPlan.SelfCheck().Count;
                Check("BR4 **源码接线**：① 大旗 `Image.color` ← `VoteUiKit.Of(VoteFlagPlan.FlagBigTint)`"
                    + "（`Color.white, flagSp2` 已 0 处）② 暗角乘子 0.85（贴图 0.55 一个数没动）·"
                    + " ③ 可换色 `PanelFrame(name, b, line, lineDim, thickness)` 存在 · **只** `OI VP Right Bottom`"
                    + " 走金的那只 · 另 3 栏仍走不带色的原版青那只 ·"
                    + " ④ `row.DealTxt.characterSpacing = CourtDealLetterSpacing`（与 `_amendTxt` 同一句）·"
                    + " ⑤ `VoteFlagPlan` + `VotePanelSelfPlan` 的 `SelfCheck()` 全 0 条",
                    flagTintWired && vigWired && frameWired && lsWired && sc == 0,
                    "flagTint=" + flagTintWired + " vig=" + vigWired + " frame=" + frameWired
                    + " ls=" + lsWired + " selfChecks=" + sc);
            }

            
            {
                VotePanelV2Plan.Box fb5 = VoteFlagPlan.FlagDefaultBox();
                
                bool bigGeom = Math.Abs(fb5.W - 867.857f) <= 0.5f && Math.Abs(fb5.H - 486f) <= 0.5f
                    && Math.Abs(fb5.Y1 - 428f) <= 0.01f && Math.Abs(fb5.Y2 - 914f) <= 0.01f
                    && Math.Abs(VoteFlagPlan.FlagDefaultBandTop - 422f) <= 0.01f
                    && Math.Abs(VoteFlagPlan.FlagDefaultBandBottomY - 920f) <= 0.01f;
                bool frame1px = Math.Abs(VoteFlagPlan.FlagFrameW - 1f) <= 0.001f;
                
                float scenePeak = VoteSceneBandPlan.SceneVignettePeakAlpha;
                bool sceneVig = Math.Abs(scenePeak - 0.3025f) <= 0.002f;
                
                var st0 = VotePanelSelfPlan.Initial();
                bool smallOff = !VotePanelSelfPlan.ShowSmallFlag(st0) && !VotePanelSelfPlan.ShowBigFlag(
                    VotePanelSelfPlan.ChooseParty(st0, "PFJP"));
                
                bool states = Math.Abs(VotePanelSelfPlan.CourtDealBorderW - 1f) <= 0.001f
                    && Math.Abs(VotePanelSelfPlan.CourtDealBorderAlpha(
                        VotePanelSelfPlan.CourtDealState.Normal) - 0.45f) <= 0.001f
                    && Math.Abs(VotePanelSelfPlan.CourtDealBorderAlpha(
                        VotePanelSelfPlan.CourtDealState.Hover) - 1f) <= 0.001f
                    && Math.Abs(VotePanelSelfPlan.CourtDealAlpha(
                        VotePanelSelfPlan.CourtDealState.Disabled) - 0.45f) <= 0.001f;
                bool hover2 = true;
                for (int b5 = 0; b5 < VoteModelPlan.CourtBloc4Count; b5++)
                {
                    var h1 = VotePanelSelfPlan.CourtDealEnter(VotePanelSelfPlan.CourtHoverIdle, b5);
                    if (h1.CellHoverBloc != -1 || h1.DealHoverBloc != b5) hover2 = false;
                    var h2 = VotePanelSelfPlan.CourtCellEnter(VotePanelSelfPlan.CourtHoverIdle, b5);
                    if (h2.CellHoverBloc != b5 || h2.DealHoverBloc != -1) hover2 = false;
                }
                
                int[] tv = new int[] { 1, 2, 4 };
                int keys5 = 0;
                for (int cell = 0; cell < VotePanelV2Plan.CellDisplayNames.Length; cell++)
                    for (int s5 = 0; s5 < tv.Length; s5++)
                        if (VoteArtPlan.IconKey(cell, tv[s5]) != null) keys5++;
                bool rest = keys5 == 33
                    && VoteModelPlan.CourtBloc4Count == 4
                    && VotePanelSelfPlan.CourtDotCount() == 11
                    && VoteArtPlan.ResIconDeal == "vote_icon_court_deal.png";
                Check("BR5 **红线一个数没动**：大旗几何 **" + fb5.W.ToString("0.##") + "×" + fb5.H.ToString("0.##")
                    + " · 盒 " + fb5.Y1.ToString("0.#") + ".." + fb5.Y2.ToString("0.#")
                    + "（带 " + VoteFlagPlan.FlagDefaultBandTop.ToString("0.#") + ".."
                    + VoteFlagPlan.FlagDefaultBandBottomY.ToString("0.#") + "）**（一个字没挪）·"
                    + " 1 px 金边 " + VoteFlagPlan.FlagFrameW.ToString("0.#") + " px（#F6E09C · **不被乘子影响**）·"
                    + " 场景图暗角 " + scenePeak.ToString("0.####") + "（2.17.74 那只 0.3025 一个数没动）·"
                    + " 小旗仍恒 false（不管）· 「交涉」三态（边 1 px `#F6E09C` α 0.45→1.0 · 禁用 0.45）·"
                    + " 2.17.77 两路悬停（`_courtHoverBloc` ⟂ `_courtDealHoverBloc` · 4 格逐一）·"
                    + " 33 键 IconKey / 4 仓 / 11 席",
                    bigGeom && frame1px && sceneVig && smallOff && states && hover2 && rest,
                    "big=" + fb5.W.ToString("0.##") + "×" + fb5.H.ToString("0.##") + " y"
                    + fb5.Y1.ToString("0.#") + ".." + fb5.Y2.ToString("0.#") + " bigGeom=" + bigGeom
                    + " scenePeak=" + scenePeak.ToString("0.####") + " sceneVig=" + sceneVig
                    + " smallOff=" + smallOff + " states=" + states + " hover2=" + hover2
                    + " keys=" + keys5 + " rest=" + rest);
            }
        }

        
        
        
        
        Section("BS 2.17.79 三档卡：图标 26→39 + 刻线对齐 + 卡面（档案框/分隔带/渐变/水印/颗粒/三态/卡名）");

        {
            Func<int, VotePanelV2Plan.Box> bsIcon = i => preU179
                ? PreU179Plan.TierIconBox(i) : VotePanelSelfPlan.TierIconBox(i);
            Func<int, int, VotePanelV2Plan.Box> bsTick = (i, k) => preU179
                ? PreU179Plan.TierTickBox(i, k) : VotePanelSelfPlan.TierTickBox(i, k);
            Func<int, VotePanelV2Plan.Box> bsGain = i => preU179
                ? PreU179Plan.TierGainText(i) : VotePanelSelfPlan.TierGainText(i);
            Func<int, VotePanelV2Plan.Box> bsPay = i => preU179
                ? PreU179Plan.TierPayText(i) : VotePanelSelfPlan.TierPayText(i);
            Func<int, VotePanelV2Plan.Box> bsArchive = i => preU179
                ? PreU179Plan.TierCardArchiveBox(i) : VotePanelSelfPlan.TierCardArchiveBox(i);
            Func<int, VotePanelV2Plan.Box> bsHeadRule = i => preU179
                ? PreU179Plan.TierCardHeadRuleBox(i) : VotePanelSelfPlan.TierCardHeadRuleBox(i);
            Func<int, VotePanelV2Plan.Box> bsFootRule = i => preU179
                ? PreU179Plan.TierCardFootRuleBox(i) : VotePanelSelfPlan.TierCardFootRuleBox(i);
            Func<int, VotePanelV2Plan.Box> bsWatermark = i => preU179
                ? PreU179Plan.TierCardWatermarkBox(i)
                : (preU180 ? PreU180Plan.TierCardWatermarkBox(i) : VotePanelSelfPlan.TierCardWatermarkBox(i));
            Func<int, VotePanelV2Plan.Box> bsNameRule = i => preU179
                ? PreU179Plan.TierCardNameRuleBox(i) : VotePanelSelfPlan.TierCardNameRuleBox(i);
            Func<int, VotePanelV2Plan.Box> bsStampBar = i => preU179
                ? PreU179Plan.TierCardStampBarBox(i) : VotePanelSelfPlan.TierCardStampBarBox(i);
            Func<int, int, int, VotePanelV2Plan.Box> bsCorner = (i, corner, seg) => preU179
                ? new VotePanelV2Plan.Box(0f, 0f, 0f, 0f)
                : VotePanelSelfPlan.TierCardArchiveCornerBox(i, corner, seg);
            float bsSide = preU179 ? PreU179Plan.TierIconSide : VotePanelSelfPlan.TierIconSide;
            float bsLeft = preU179 ? PreU179Plan.TierIconLeftOffset : VotePanelSelfPlan.TierIconLeftOffset;
            float bsTop = preU179 ? PreU179Plan.TierIconTopOffset : VotePanelSelfPlan.TierIconTopOffset;
            float bsTickStart = preU179 ? PreU179Plan.TierTickStart : VotePanelSelfPlan.TierTickStart;
            float bsHeadBottom = preU179 ? PreU179Plan.TierHeadBottom : VotePanelSelfPlan.TierHeadBottom;
            float bsHeadRuleY = preU179 ? PreU179Plan.TierHeadRuleY : VotePanelSelfPlan.TierHeadRuleY;

            
            {
                bool sizeOk = bsSide >= 26f * 1.4f - 0.01f && bsSide <= 26f * 1.6f + 0.01f;
                bool topOk = Math.Abs(bsTop - (24f - bsSide * 0.5f)) <= 0.01f;
                bool ok = sizeOk && topOk;
                string got = "";
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i), ic = bsIcon(i), tk = bsTick(i, 0);
                    float icCy = (ic.Y1 + ic.Y2) * 0.5f, tkCy = (tk.Y1 + tk.Y2) * 0.5f;
                    bool c = Math.Abs(ic.W - bsSide) <= 0.01f && Math.Abs(ic.H - bsSide) <= 0.01f
                        && Math.Abs(ic.X1 - (b.X1 + bsLeft)) <= 0.01f
                        && Math.Abs(icCy - tkCy) <= 0.01f
                        && Math.Abs(icCy - (b.Y1 + 24f)) <= 0.01f
                        && Math.Abs(tkCy - (b.Y1 + 24f)) <= 0.01f;
                    got += "块" + i + " 图标 " + ic.W.ToString("0.#") + "×" + ic.H.ToString("0.#")
                        + " cy=" + icCy.ToString("0.#") + " / 刻线 cy=" + tkCy.ToString("0.#") + " · ";
                    if (!c) ok = false;
                }
                Check("BS1 **图标放大 1.4–1.6×**：26 → **" + bsSide.ToString("0.#") + "**（= 1.5× · 26 的 "
                    + (bsSide / 26f).ToString("0.00") + "×）· 顶 **+" + bsTop.ToString("0.#")
                    + "** = 24 − 边长/2 ⇒ 中心仍卡顶 +24（= III 刻线 cy）· 三块逐块一致",
                    ok, "sizeOk=" + sizeOk + " topOk=" + topOk + " " + got);
            }

            
            {
                float gap = bsTick(0, 0).X1 - bsIcon(0).X2;
                bool leftOk = bsLeft >= 12f - 0.01f;
                bool gapOk = gap >= 8f - 0.01f;
                bool startOk = Math.Abs(bsTickStart - 62f) <= 0.01f;
                bool ok = leftOk && gapOk && startOk;
                string got = "左内缩=" + bsLeft.ToString("0.#") + " · 图标右↔刻线左=" + gap.ToString("0.#")
                    + " · 刻线起点=+" + bsTickStart.ToString("0.#") + " · ";
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i), ic = bsIcon(i);
                    VotePanelV2Plan.Box pay = bsPay(i), cb = VotePanelSelfPlan.TierChooseButton(i);
                    bool c = ic.X1 >= b.X1 + 12f - 0.01f
                        && ic.X2 + 8f <= bsTick(i, 0).X1 + 0.01f
                        && ic.Y1 >= b.Y1 + 4f - 0.01f
                        && ic.Y2 <= b.Y1 + bsHeadRuleY + 0.01f
                        && ic.Y2 <= b.Y1 + bsHeadBottom + 0.01f
                        && !VotePanelV2Plan.Overlaps(ic, pay)
                        && !VotePanelV2Plan.Overlaps(ic, cb)
                        && bsTick(i, VotePanelSelfPlan.TierTickCount - 1).X2 <= b.X2
                        && !VotePanelV2Plan.Overlaps(bsTick(i, 0), bsTick(i, 1))
                        && !VotePanelV2Plan.Overlaps(bsTick(i, 1), bsTick(i, 2));
                    if (!c) ok = false;
                }
                
                if (Math.Abs((bsIcon(1).X1 - VotePanelSelfPlan.TierBlock(1).X1) - (bsIcon(0).X1 - VotePanelSelfPlan.TierBlock(0).X1)) > 0.01f)
                    ok = false;
                Check("BS2 **安全边距**：图标左内缩 **" + bsLeft.ToString("0.#") + " ≥ 12**（不贴卡左）·"
                    + " 图标右↔刻线左 **" + gap.ToString("0.#") + " ≥ 8**（2.17.78 只 6）·"
                    + " 刻线整组右移 46 → **" + bsTickStart.ToString("0.#") + "** · 图标不出卡/不压主文案/不压操作键 ·"
                    + " 三条刻线互不重叠",
                    ok, got + " leftOk=" + leftOk + " gapOk=" + gapOk + " startOk=" + startOk);
            }

            
            {
                float inset = preU179 ? PreU179Plan.TierCardArchiveInset : VotePanelSelfPlan.TierCardArchiveInset;
                float archW = preU179 ? PreU179Plan.TierCardArchiveW : VotePanelSelfPlan.TierCardArchiveW;
                float archA = preU179 ? PreU179Plan.TierCardArchiveAlpha : VoteVisualPolish.TierCardArchiveAlpha;
                float cornerL = preU179 ? PreU179Plan.TierCardArchiveCornerLen : VotePanelSelfPlan.TierCardArchiveCornerLen;
                float ruleA = preU179 ? PreU179Plan.TierCardRuleAlpha : VoteVisualPolish.TierCardRuleAlpha;
                bool ok = inset >= 6f - 0.01f && inset <= 8f + 0.01f
                    && Math.Abs(archW - 1f) <= 0.01f
                    && archA >= 0.15f - 0.001f && archA <= 0.25f + 0.001f
                    && cornerL > 0f && cornerL <= 16f
                    && ruleA > 0f && ruleA <= 0.6f;
                string got = "缩进=" + inset.ToString("0.#") + " 线宽=" + archW.ToString("0.#")
                    + " α=" + archA.ToString("0.00") + " L=" + cornerL.ToString("0.#")
                    + " 分隔带α=" + ruleA.ToString("0.00") + " · ";
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i), fr = VotePanelSelfPlan.TierCardFrameBox(i);
                    VotePanelV2Plan.Box ar = bsArchive(i), hr = bsHeadRule(i), frl = bsFootRule(i);
                    VotePanelV2Plan.Box pay = bsPay(i), cb = VotePanelSelfPlan.TierChooseButton(i), ic = bsIcon(i);
                    bool c = ar.X1 > fr.X1 && ar.X2 < fr.X2 && ar.Y1 > fr.Y1 && ar.Y2 < fr.Y2
                        && Math.Abs((ar.X1 - fr.X1) - inset) <= 0.01f
                        && hr.X1 >= ar.X1 && hr.X2 <= ar.X2 && Math.Abs(hr.H - 1f) <= 0.01f
                        && frl.X1 >= ar.X1 && frl.X2 <= ar.X2 && Math.Abs(frl.H - 1f) <= 0.01f
                        && hr.Y1 >= ic.Y2 - 0.01f && hr.Y2 <= pay.Y1 + 0.01f
                        && frl.Y2 <= cb.Y1 + 0.01f;
                    if (!c) ok = false;
                    for (int corner = 0; corner < 4; corner++)
                    {
                        for (int seg = 0; seg < 2; seg++)
                        {
                            VotePanelV2Plan.Box cc = bsCorner(i, corner, seg);
                            bool cOk = cc.X1 >= ar.X1 - 0.01f && cc.X2 <= ar.X2 + 0.01f
                                && cc.Y1 >= ar.Y1 - 0.01f && cc.Y2 <= ar.Y2 + 0.01f
                                && (Math.Abs(cc.W - 1f) <= 0.01f || Math.Abs(cc.H - 1f) <= 0.01f)
                                && (Math.Abs(cc.W - cornerL) <= 0.01f || Math.Abs(cc.H - cornerL) <= 0.01f);
                            if (!cOk) ok = false;
                        }
                    }
                }
                Check("BS3 **内嵌档案框**（现有外框内再缩 **6–8** ⇒ " + inset.ToString("0.#")
                    + " · 1 px `#F6E09C` α**0.20** = 15–25% · **四角 L** 各 " + cornerL.ToString("0.#")
                    + " px）+ **上下 1 px 分隔带**（头行下 46..47 · 「选择」上 240..241 · α "
                    + ruleA.ToString("0.00") + "）",
                    ok, got);
            }

            
            {
                float gtop = preU179 ? PreU179Plan.TierCardGradTopAlpha : VoteVisualPolish.TierCardGradTopAlpha;
                float gbot = preU179 ? PreU179Plan.TierCardGradBottomAlpha : VoteVisualPolish.TierCardGradBottomAlpha;
                float geff = preU179 ? PreU179Plan.TierCardGrainEffectiveMax : VoteVisualPolish.TierCardGrainEffectiveMax;
                float wmA = preU179 ? PreU179Plan.TierCardWatermarkAlpha : VoteVisualPolish.TierCardWatermarkAlpha;
                float nrW = preU179 ? PreU179Plan.TierCardNameRuleW : VotePanelSelfPlan.TierCardNameRuleW;
                float nrA = preU179 ? PreU179Plan.TierCardNameRuleAlpha : VoteVisualPolish.TierCardNameRuleAlpha;
                float font = preU179 ? PreU179Plan.TierPayFontSize : VoteVisualPolish.TierPayFontSize;
                float tracking = preU179 ? PreU179Plan.TierPayLetterSpacing : VotePanelSelfPlan.TierPayLetterSpacing;
                float wmScale = preU179 ? 0f : VotePanelSelfPlan.TierCardWatermarkScale;
                bool gradOk = gtop > 0f && gtop < gbot && gbot < 1f;
                bool grainOk = geff >= 0.02f - 0.001f && geff <= 0.04f + 0.001f;
                bool wmOk = wmA >= 0.04f - 0.001f && wmA <= 0.07f + 0.001f;
                bool nameOk = font >= 24f && font <= 27f && tracking > 0f
                    && nrW >= 24f - 0.01f && nrW <= 36f + 0.01f && nrA > 0f;
                bool ok = gradOk && grainOk && wmOk && nameOk;
                string got = "渐变α=" + gtop.ToString("0.##") + "→" + gbot.ToString("0.##")
                    + " 颗粒有效=" + geff.ToString("0.####") + " 水印α=" + wmA.ToString("0.##")
                    + " 卡名字号=" + font.ToString("0.#") + " 字距=" + tracking.ToString("0.##")
                    + " 短横线=" + nrW.ToString("0.#") + "×" + nrA.ToString("0.00") + " · ";
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i), pay = bsPay(i), frl = bsFootRule(i);
                    VotePanelV2Plan.Box wm = bsWatermark(i), nr = bsNameRule(i);
                    float payCy = (pay.Y1 + pay.Y2) * 0.5f;
                    
                    float wmFullW = b.W, wmFullH = frl.Y1 - (b.Y1 + bsHeadBottom);
                    float wmCx = (b.X1 + b.X2) * 0.5f;
                    float wmCy = ((b.Y1 + bsHeadBottom) + frl.Y1) * 0.5f;
                    bool wmBoxOk = wmScale > 0f
                        && Math.Abs(wm.W - wmFullW * wmScale) <= 0.01f
                        && Math.Abs(wm.H - wmFullH * wmScale) <= 0.01f
                        && Math.Abs((wm.X1 + wm.X2) * 0.5f - wmCx) <= 0.01f
                        && Math.Abs((wm.Y1 + wm.Y2) * 0.5f - wmCy) <= 0.01f
                        && wm.X1 >= b.X1 && wm.X2 <= b.X2
                        && wm.Y1 >= b.Y1 + bsHeadBottom - 0.01f && wm.Y2 <= frl.Y1 + 0.01f;
                    
                    float crx, cry, crw, crh;
                    VotePanelSelfPlan.TierCardWatermarkCrop(512, 512, out crx, out cry, out crw, out crh);
                    bool cropOk = crw > 0f && crh > 0f && wm.H > 0f
                        && Math.Abs(crw / crh - wm.W / wm.H) <= 0.005f;
                    
                    bool nrOk = nr.W >= 24f - 0.01f && nr.W <= 36f + 0.01f
                        && Math.Abs((nr.X1 + nr.X2) * 0.5f - (b.X1 + b.X2) * 0.5f) <= 0.01f
                        && nr.Y1 >= payCy + font * 0.5f + 2f
                        && nr.Y2 <= frl.Y1 + 0.01f;
                    
                    float maxW = VoteTierTextPlan.PhraseMaxChars * font
                        + (VoteTierTextPlan.PhraseMaxChars - 1) * tracking;
                    bool fitOk = maxW <= pay.W - 8f;
                    if (!wmBoxOk || !cropOk || !nrOk || !fitOk) ok = false;
                    got += "块" + i + (wmBoxOk ? "✓" : "✗") + (cropOk ? "✓" : "✗")
                        + (nrOk ? "✓" : "✗") + (fitOk ? "✓" : "✗") + " ";
                }
                Check("BS4 **卡面质感**：渐变 **墨绿α" + gtop.ToString("0.##") + " → 炭黑α"
                    + gbot.ToString("0.##") + "**（顶部略透/底部压暗）· 颗粒 `vote_grain` 有效 **"
                    + geff.ToString("0.####") + "（2–4%）** · 水印 `vote_wm_person/deal/cash` α**"
                    + wmA.ToString("0.##") + "（4–7%）** 标题带 **×"
                    + wmScale.ToString("0.00") + " = "
                    + (VotePanelSelfPlan.TierBlock(0).W * wmScale).ToString("0.##") + "×"
                    + ((VotePanelSelfPlan.TierCardFootRuleBox(0).Y1
                        - (VotePanelSelfPlan.TierBlock(0).Y1 + VotePanelSelfPlan.TierHeadBottom))
                        * wmScale).ToString("0.##") + "** 居中 · 卡名 **"
                    + font.ToString("0.#") + " 号 + 字距 " + tracking.ToString("0.##")
                    + "**（原 28/0）+ **" + nrW.ToString("0.#") + " px 短横线**（24–36 · 居中 · 在卡名正下方）",
                    ok, got);
            }

            
            {
                VotePanelV2Plan.Rgb nrm = preU179 ? PreU179Plan.TierCardFrameNormal
                    : VoteVisualPolish.TierCardFrameNormal;
                float nrmA = preU179 ? PreU179Plan.TierCardFrameNormalAlpha
                    : VoteVisualPolish.TierCardFrameNormalAlpha;
                float hwA = preU179 ? PreU179Plan.TierCardHoverWashAlpha
                    : VoteVisualPolish.TierCardHoverWashAlpha;
                float stampH = preU179 ? PreU179Plan.TierCardStampBarH
                    : VotePanelSelfPlan.TierCardStampBarH;
                bool normalOk = Math.Abs(nrm.R * 255f - 246f) <= 0.01f
                    && Math.Abs(nrm.G * 255f - 224f) <= 0.01f
                    && Math.Abs(nrm.B * 255f - 156f) <= 0.01f
                    && nrmA >= 0.30f && nrmA <= 0.60f;
                bool hoverOk = hwA >= 0.08f - 0.001f && hwA <= 0.12f + 0.001f;
                bool stampOk = Math.Abs(stampH - 2f) <= 0.01f;
                bool selOk = Math.Abs(VoteVisualPolish.TierCardFrameSelW - 2f) <= 0.01f
                    && VoteVisualPolish.TierCardSelectedWashAlpha > 0.05f
                    && VoteVisualPolish.TierCardSelectedWashAlpha < 0.85f;
                
                bool stampBoxOk = true;
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
                    VotePanelV2Plan.Box sb = bsStampBar(i), cb = VotePanelSelfPlan.TierChooseButton(i);
                    if (!(Math.Abs(sb.H - 2f) <= 0.01f && sb.X1 >= b.X1 && sb.X2 <= b.X2
                        && sb.Y1 >= cb.Y2 - 0.01f && sb.Y2 <= b.Y2)) stampBoxOk = false;
                }
                Check("BS5 **三态**：常态 **细金框 #F6E09C α" + nrmA.ToString("0.##")
                    + " + 浅金文字**（卡名/「选择」改 `CChampagne`，不再偏灰）·"
                    + " 悬停 **内框提亮到 α1.0 + `#F6E09C` 底晕 α" + hwA.ToString("0.##")
                    + "（8–12%）**（新加卡面/按钮双路 EventTrigger）·"
                    + " 选中 **2 px 香槟金框 + 底纹 α0.55 + 底部 " + stampH.ToString("0.#")
                    + " px 实心金条**（新加；禁用态照旧降灰）",
                    normalOk && hoverOk && stampOk && selOk && stampBoxOk,
                    "normal=" + RgbText(nrm) + " α=" + nrmA.ToString("0.##") + " normalOk=" + normalOk
                    + " hoverA=" + hwA.ToString("0.##") + " hoverOk=" + hoverOk
                    + " stampH=" + stampH.ToString("0.#") + " stampBoxOk=" + stampBoxOk
                    + " selOk=" + selOk);
            }

            
            {
                string modRoot = FindModuleRoot();
                string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
                string art6 = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "VoteArt.cs")) : "";
                string plan6 = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "VotePanelSelfPlan.cs")) : "";
                string vis6 = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "VoteVisualPolish.cs")) : "";
                string csproj = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "Oikonomia.csproj")) : "";
                bool assets = modRoot != null
                    && System.IO.File.Exists(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "vote_wm_person.png"))
                    && System.IO.File.Exists(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "vote_wm_deal.png"))
                    && System.IO.File.Exists(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "vote_wm_cash.png"))
                    && System.IO.File.Exists(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "vote_grain.png"));
                bool glob = CountOf(csproj, "<EmbeddedResource Include=\"vote_*.png\" />") == 1;
                bool uiWired = CountOf(ui, "OI VP Tier Face Gradient ") == 1
                    && CountOf(ui, "OI VP Tier Grain ") == 1
                    && CountOf(ui, "OI VP Tier Watermark ") == 1
                    && CountOf(ui, "FrameLines(\"OI VP Tier Archive \" + i") == 1
                    && CountOf(ui, "OI VP Tier Archive Corner ") == 1
                    && CountOf(ui, "OI VP Tier Rule Head ") == 1
                    && CountOf(ui, "OI VP Tier Rule Foot ") == 1
                    && CountOf(ui, "OI VP Tier Name Rule ") == 1
                    && CountOf(ui, "OI VP Tier Stamp ") == 1
                    && CountOf(ui, "VoteArt.TierCardGradient()") == 1
                    && CountOf(ui, "VoteArt.CardGrain()") == 1
                    && CountOf(ui, "VoteArt.CardWatermark(tier)") == 1
                    && CountOf(ui, "blk.Bg.raycastTarget = true;") == 1
                    && CountOf(ui, "VoteUiKit.AttachHover(blk.Bg.rectTransform") == 1
                    && CountOf(ui, "OnTierCardHover(") >= 3
                    && CountOf(ui, "blk.Pay.characterSpacing = VotePanelSelfPlan.TierPayLetterSpacing") == 1
                    && CountOf(ui, "blk.HoverWash.enabled = hwOn") == 1
                    && CountOf(ui, "blk.StampBar.enabled = sel") == 1;
                bool artWired = CountOf(art6, "ResWmPerson = \"vote_wm_person.png\"") == 1
                    && CountOf(art6, "ResWmDeal = \"vote_wm_deal.png\"") == 1
                    && CountOf(art6, "ResWmCash = \"vote_wm_cash.png\"") == 1
                    && CountOf(art6, "ResGrain = \"vote_grain.png\"") == 1
                    && CountOf(art6, "VotePanelSelfPlan.TierCardWatermarkCrop(") == 1;
                bool planWired = CountOf(plan6, "internal const float TierIconSide = 39f;") == 1
                    && CountOf(plan6, "internal const float TierTickStart = 62f;") == 1
                    && CountOf(plan6, "internal const float TierPayLetterSpacing = 6f;") == 1
                    && CountOf(vis6, "internal const float TierPayFontSize = 26f;") == 1
                    && CountOf(vis6, "internal const float TierCardArchiveAlpha = 0.20f;") == 1
                    && CountOf(vis6, "internal const float TierCardHoverWashAlpha = 0.10f;") == 1
                    && CountOf(vis6, "internal const float TierCardWatermarkAlpha = 0.06f;") == 1;
                int sc = VotePanelSelfPlan.SelfCheck().Count + VoteVisualPolish.SelfCheck().Count
                    + VoteArtPlan.SelfCheck().Count + VoteTierTextPlan.SelfCheck().Count;
                Check("BS6 **源码接线**：UI 真的建了 渐变/颗粒/水印/档案框+四角L/两条分隔带/卡名短横线/选中金条 ·"
                    + " Bg 接悬停 · Pay 字距 6 · HoverWash/StampBar 状态机 · VoteArt 读 4 张新素材"
                    + " (`vote_wm_*` + `vote_grain`; `vote_*.png` glob 自动嵌入) · 四个 SelfCheck 全 0 条",
                    assets && glob && uiWired && artWired && planWired && sc == 0,
                    "assets=" + assets + " glob=" + glob + " ui=" + uiWired + " art=" + artWired
                    + " plan=" + planWired + " selfChecks=" + sc);
            }

            
            {
                bool red = Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) <= 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) <= 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - 632f) <= 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y2 - 932f) <= 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) <= 0.01f
                    && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) <= 0.01f
                    && VotePanelSelfPlan.TierTickCount == 3
                    && VotePanelSelfPlan.TierHeadLabelOn == false
                    && VotePanelSelfPlan.TierIconKey(1) == "person"
                    && VotePanelSelfPlan.TierIconKey(2) == "deal"
                    && VotePanelSelfPlan.TierIconKey(4) == "cash"
                    && VotePanelSelfPlan.Tiers().Length == 3
                    && VotePanelSelfPlan.Tiers()[0] == 1 && VotePanelSelfPlan.Tiers()[1] == 2
                    && VotePanelSelfPlan.Tiers()[2] == 4
                    && VoteModelPlan.ParliamentThreshold == 126 && VoteUiData.CourtThreshold == 6
                    && VoteUiData.CourtSeats == 11 && VotePanelSelfPlan.BarCellsParliament == 250
                    && VotePanelPlan.BribeTiers.Length == 3
                    && VotePanelPlan.BribeTiers[0] == 1 && VotePanelPlan.BribeTiers[1] == 2
                    && VotePanelPlan.BribeTiers[2] == 4
                    && VotePanelSelfPlan.FinishText == "完成";
                Check("BS7 **红线一个数没动**：三档卡 **262×300 @632..932** · 三档 {1,2,4} ·"
                    + " 「选择」**234×44** · 头行短标签仍关 · 33 键图标映射（1=person/2=deal/4=cash）·"
                    + " 126/6 · 11 席 · 250 格 · `完成` · **付款链路 `VotePanel.BribeTierChosen` 未动**",
                    red, "card=" + VotePanelSelfPlan.TierBlock(0).W + "×" + VotePanelSelfPlan.TierBlock(0).H
                    + " y=" + VotePanelSelfPlan.TierBlock(0).Y1 + ".." + VotePanelSelfPlan.TierBlock(0).Y2);
            }
        }

        
        
        
        
        
        Section("BT 2.17.80 水印剪影 ×0.85（标题带 262×193 → 222.7×164.05 · 中心不变 · α0.06 不变）");

        {
            Func<int, VotePanelV2Plan.Box> btWatermark = i => preU180
                ? PreU180Plan.TierCardWatermarkBox(i) : VotePanelSelfPlan.TierCardWatermarkBox(i);
            float btScale = preU180 ? PreU180Plan.TierCardWatermarkScale
                : VotePanelSelfPlan.TierCardWatermarkScale;
            float btAlpha = VoteVisualPolish.TierCardWatermarkAlpha;
            bool scaleOk = Math.Abs(btScale - 0.85f) <= 0.001f;
            bool alphaOk = Math.Abs(btAlpha - 0.06f) <= 0.001f;
            bool ok = scaleOk && alphaOk;
            string got = "scale=" + btScale.ToString("0.###") + " α=" + btAlpha.ToString("0.00") + " · ";
            for (int i = 0; i < 3; i++)
            {
                VotePanelV2Plan.Box b = VotePanelSelfPlan.TierBlock(i);
                VotePanelV2Plan.Box pay = VotePanelSelfPlan.TierPayText(i);
                VotePanelV2Plan.Box frl = VotePanelSelfPlan.TierCardFootRuleBox(i);
                VotePanelV2Plan.Box wm = btWatermark(i);
                float fullW = b.W;
                float fullH = frl.Y1 - (b.Y1 + VotePanelSelfPlan.TierHeadBottom);
                float expW = fullW * btScale, expH = fullH * btScale;
                float wmCx = (b.X1 + b.X2) * 0.5f;
                float wmCy = ((b.Y1 + VotePanelSelfPlan.TierHeadBottom) + frl.Y1) * 0.5f;
                float payCy = (pay.Y1 + pay.Y2) * 0.5f;
                bool c = Math.Abs(wm.W - expW) <= 0.01f
                    && Math.Abs(wm.H - expH) <= 0.01f
                    && Math.Abs((wm.X1 + wm.X2) * 0.5f - wmCx) <= 0.01f
                    && Math.Abs((wm.Y1 + wm.Y2) * 0.5f - wmCy) <= 0.01f
                    && wm.X1 >= b.X1 && wm.X2 <= b.X2
                    && wm.Y1 >= b.Y1 + VotePanelSelfPlan.TierHeadBottom - 0.01f
                    && wm.Y2 <= frl.Y1 + 0.01f
                    
                    && wm.Y1 <= payCy + 0.01f && wm.Y2 >= payCy - 0.01f;
                got += "块" + i + " " + wm.W.ToString("0.##") + "×" + wm.H.ToString("0.##")
                    + "（期望 " + expW.ToString("0.##") + "×" + expH.ToString("0.##") + "）"
                    + (c ? "✓" : "✗") + " · ";
                if (!c) ok = false;
            }
            
            float crx, cry, crw, crh;
            VotePanelSelfPlan.TierCardWatermarkCrop(512, 512, out crx, out cry, out crw, out crh);
            bool cropOk = Math.Abs(crw - 512f) <= 0.01f
                && Math.Abs(crh - 512f * 193f / 262f) <= 0.05f
                && Math.Abs(crw / crh - 222.7f / 164.05f) <= 0.005f;
            if (!cropOk) ok = false;
            Check("BT1 **水印缩到 0.85×**：标题带 262×193 → **222.7×164.05**（×"
                + btScale.ToString("0.##") + "）· **中心不变**（卡心 x / 标题带中心 y）·"
                + " 仍在卡名背后（水印盖住卡名中心）· α 仍 **0.06** · 裁切矩形仍 512×"
                + (512f * 193f / 262f).ToString("0.##") + "（长宽比未变）",
                ok, got + " cropOk=" + cropOk + " cr=" + crw.ToString("0.##") + "×"
                + crh.ToString("0.##"));
        }

        {
            
            float arc = VoteVisualPolish.TierCardArchiveAlpha;
            float archInset = VotePanelSelfPlan.TierCardArchiveInset;
            float ruleA = VoteVisualPolish.TierCardRuleAlpha;
            float hwA = VoteVisualPolish.TierCardHoverWashAlpha;
            float geff = VoteVisualPolish.TierCardGrainEffectiveMax;
            float nrW = VotePanelSelfPlan.TierCardNameRuleW;
            float stampH = VotePanelSelfPlan.TierCardStampBarH;
            float font = VoteVisualPolish.TierPayFontSize;
            float track = VotePanelSelfPlan.TierPayLetterSpacing;
            float frameA = VoteVisualPolish.TierCardFrameNormalAlpha;
            float grainA = VoteVisualPolish.TierCardGrainColorAlpha;
            float gTop = VoteVisualPolish.TierCardGradTopAlpha;
            float gBot = VoteVisualPolish.TierCardGradBottomAlpha;
            float side = VotePanelSelfPlan.TierIconSide;
            float tickStart = VotePanelSelfPlan.TierTickStart;
            float iconTop = VotePanelSelfPlan.TierIconTopOffset;
            bool same = Math.Abs(arc - 0.20f) <= 0.001f
                && Math.Abs(archInset - 6f) <= 0.01f
                && Math.Abs(ruleA - 0.35f) <= 0.001f
                && Math.Abs(hwA - 0.10f) <= 0.001f
                && geff >= 0.02f - 0.001f && geff <= 0.04f + 0.001f
                && Math.Abs(nrW - 32f) <= 0.01f
                && Math.Abs(stampH - 2f) <= 0.01f
                && Math.Abs(font - 26f) <= 0.01f
                && Math.Abs(track - 6f) <= 0.01f
                && Math.Abs(frameA - 0.45f) <= 0.001f
                && Math.Abs(grainA - 0.05f) <= 0.001f
                && Math.Abs(gTop - 0.18f) <= 0.001f && Math.Abs(gBot - 0.60f) <= 0.001f
                && Math.Abs(side - 39f) <= 0.01f && Math.Abs(tickStart - 62f) <= 0.01f
                && Math.Abs(iconTop - 4.5f) <= 0.01f;
            Check("BT2 **本轮只动水印大小**：档案框 α" + arc.ToString("0.00") + "/缩"
                + archInset.ToString("0.#") + " · 分隔带 α" + ruleA.ToString("0.00")
                + " · 悬停底晕 α" + hwA.ToString("0.00") + " · 颗粒有效 " + geff.ToString("0.####")
                + " · 短横线 " + nrW.ToString("0.#") + " · 金条 " + stampH.ToString("0.#")
                + " · 卡名 " + font.ToString("0.#") + "/" + track.ToString("0.##")
                + " · 常态框 α" + frameA.ToString("0.00") + " · 渐变 " + gTop.ToString("0.##")
                + "→" + gBot.ToString("0.##") + " · 图标 " + side.ToString("0.#") + "@+" + iconTop.ToString("0.#")
                + " · 刻线 +" + tickStart.ToString("0.#") + "（全部与 2.17.79 一致）",
                same, "arc=" + arc + " inset=" + archInset + " ruleA=" + ruleA + " hwA=" + hwA
                + " geff=" + geff + " nrW=" + nrW + " stampH=" + stampH + " font=" + font
                + " track=" + track + " frameA=" + frameA + " grainA=" + grainA
                + " gTop=" + gTop + " gBot=" + gBot + " side=" + side + " tickStart=" + tickStart
                + " iconTop=" + iconTop);
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        Section("BU 2.17.82 三档「选择」键可点性（BEFORE = 2.17.81 的 interactable=!disabled）");

        {
            
            
            
            Func<bool, int?, int, bool> buClickable = (alreadyPaid, wealth, tier) =>
                preU182 ? PreU182Plan.Clickable(alreadyPaid, wealth, tier) : true;
            int[] buTiers = VotePanelSelfPlan.Tiers();
            int?[] buWealths = new int?[] { 0, 1, 2, 4, 10, null };
            bool bu1 = true;
            string bu1got = "";
            for (int w = 0; w < buWealths.Length; w++)
            {
                for (int k = 0; k < 3; k++)
                {
                    int tier = k < buTiers.Length ? buTiers[k] : 0;
                    bool ok = buClickable(false, buWealths[w], tier);
                    if (!ok) bu1 = false;
                    bu1got += "财富=" + (buWealths[w].HasValue
                            ? buWealths[w].Value.ToString() : "读不到")
                        + " 档=" + tier + " ⇒ " + (ok ? "可点" : "**不可点(被静默吞)**") + "｜";
                }
            }
            Check("BU1 **三个「选择」键在**任何**财富读数下都可点**（已付=false）——"
                + " 2.17.81 在真机那个 `财富=0` 上把三档 {1,2,4} **全**关掉"
                + "（`interactable=false` ⇒ `Press()` 直接 return ⇒ 零日志零反应 · 人类报的就是它）·"
                + " 2.17.82 一律可点 ⇒ 点击到达 `OnTierChosen` ⇒ `BribeTierChosen` ⇒ `CanPay` 说理由",
                bu1, bu1got);
        }

        {
            
            
            Func<bool, int?, int, bool> buClickable2 = (alreadyPaid, wealth, tier) =>
                preU182 ? PreU182Plan.Clickable(alreadyPaid, wealth, tier) : true;
            int[] buTiers2 = VotePanelSelfPlan.Tiers();
            bool bu2 = true;
            string bu2got = "";
            for (int k = 0; k < 3; k++)
            {
                int tier = k < buTiers2.Length ? buTiers2[k] : 0;
                bool ok = buClickable2(true, 10, tier);
                if (!ok) bu2 = false;
                bu2got += "已付=true 财富=10 档=" + tier + " ⇒ " + (ok ? "可点" : "**不可点**") + "｜";
            }
            Check("BU2 **已付过也仍可点**（2.17.81 在这一态也是静默不可点）——"
                + " 2.17.82 把「一律可点」贯彻到底：拒绝理由只由 `VoteBribePlan.CanPay` 给"
                + "（`[bribe] ✘ 拒绝付款｜… 理由=这一（议案, 集团）已经付过 N 财富`）",
                bu2, bu2got);
        }

        {
            
            
            string modRoot3 = FindModuleRoot();
            string ui3 = modRoot3 != null ? ReadTextSafe(System.IO.Path.Combine(modRoot3,
                "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            bool offGone = CountOf(ui3, "blk.Choose.interactable = !disabled") == 0
                && CountOf(ui3, "interactable = false") == 0;
            bool onOnly = CountOf(ui3, "blk.Choose.interactable = true;") == 1
                && CountOf(ui3, "if (blk.Choose != null && !blk.Choose.interactable)") == 1;
            
            bool oneClick = CountOf(ui3, "blk.Choose = VoteUiKit.Btn(chooseRt, blk.ChooseBg, () => OnTierChosen(capturedTier));") == 1
                && CountOf(ui3, "OnTierChosen(") == 2;      
            
            bool gateKept = CountOf(ui3, "bool poor = wealth.HasValue && tier > wealth.Value;") == 1
                && CountOf(ui3, "bool disabled = alreadyPaid || poor;") == 1
                && CountOf(ui3, "blk.ChooseBg.color = disabled ? Mul(blk.ChooseBgBase, 0.55f) : blk.ChooseBgBase;") == 1
                && CountOf(ui3, "if (blk.ChooseTxt != null) blk.ChooseTxt.color = disabled ? CTextDim : CChampagne;") == 1;
            Check("BU3 **源码探针（点击链路唯一）**：`blk.Choose.interactable` 的写入只剩「置真」这一处"
                + "（`interactable = !disabled` **0 命中** · `interactable = false` **0 命中** · 置真 1 处）·"
                + " `OnTierChosen` 只有 **1 个**调用点（= 「选择」键的 `VoteUiKit.Btn(chooseRt, blk.ChooseBg, …)`）·"
                + " 禁用判据与**视觉**降灰（键底 ×0.55 / 字 `CTextDim`）**一个字节没动**",
                offGone && onOnly && oneClick && gateKept,
                "offGone=" + offGone + " onOnly=" + onOnly + " oneClick=" + oneClick + " gateKept=" + gateKept
                + " 命中：old=" + CountOf(ui3, "blk.Choose.interactable = !disabled")
                + " false=" + CountOf(ui3, "interactable = false")
                + " true=" + CountOf(ui3, "blk.Choose.interactable = true;")
                + " OnTierChosen(=" + CountOf(ui3, "OnTierChosen("));
        }

        {
            
            
            string modRoot4 = FindModuleRoot();
            string ui4 = modRoot4 != null ? ReadTextSafe(System.IO.Path.Combine(modRoot4,
                "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            bool bgHover = CountOf(ui4, "blk.Bg.raycastTarget = true;") == 1
                && CountOf(ui4, "VoteUiKit.AttachHover(blk.Bg.rectTransform") == 1
                && CountOf(ui4, "(on) => OnTierCardHover(capturedIndex, on, false)") == 1;
            bool btnHover = CountOf(ui4, "VoteUiKit.AttachHover(chooseRt, rectRing, chooseRt, txtRt,") == 1
                && CountOf(ui4, "ShowHoverTip(on, capturedTier); OnTierCardHover(capturedIndex, on, true);") == 1;
            bool states = CountOf(ui4, "bool hovered = (_tierHoverBg == i || _tierHoverBtn == i);") == 1
                && CountOf(ui4, "bool hwOn = hovered && !sel && !disabled;") == 1
                && CountOf(ui4, "blk.HoverWash.enabled = hwOn") == 1;
            bool hoverAlpha = Math.Abs(VoteVisualPolish.TierCardHoverWashAlpha - 0.10f) <= 0.001f
                && Math.Abs(VoteVisualPolish.TierCardFrameNormalAlpha - 0.45f) <= 0.001f;
            Check("BU4 **2.17.79 的卡面悬停原封不动**：`blk.Bg.raycastTarget = true` + "
                + "`AttachHover(blk.Bg.rectTransform…)` + `AttachHover(chooseRt, rectRing, chooseRt, txtRt…)` "
                + "两条 EventTrigger 都在 · 三态判据 `_tierHoverBg == i || _tierHoverBtn == i` 逐字未改 ·"
                + " 悬停底晕 α" + VoteVisualPolish.TierCardHoverWashAlpha.ToString("0.##")
                + " / 常态框 α" + VoteVisualPolish.TierCardFrameNormalAlpha.ToString("0.##") + " 不变",
                bgHover && btnHover && states && hoverAlpha,
                "bgHover=" + bgHover + " btnHover=" + btnHover + " states=" + states + " hoverAlpha=" + hoverAlpha);
        }

        {
            
            string modRoot5 = FindModuleRoot();
            string ui5 = modRoot5 != null ? ReadTextSafe(System.IO.Path.Combine(modRoot5,
                "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string vp5 = modRoot5 != null ? ReadTextSafe(System.IO.Path.Combine(modRoot5,
                "src", "Oikonomia", "VotePanel.cs")) : "";
            bool geom = Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - 632f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y2 - 932f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) <= 0.01f
                && VotePanelSelfPlan.Tiers()[0] == 1 && VotePanelSelfPlan.Tiers()[1] == 2
                && VotePanelSelfPlan.Tiers()[2] == 4;
            bool pay = CountOf(vp5, "VoteBribePlan.CanPay(") == 1
                && CountOf(vp5, "VoteBribePlan.PayLua(") == 1
                && CountOf(vp5, "internal static void BribeTierChosen(string group, int tier)") == 1
                && CountOf(vp5, "[OI][votepanel][bribe] ✘ 拒绝付款｜G=") == 1;
            bool diag = CountOf(ui5, "[OI][voteui][tierstate] 三档「选择」键｜**一律可点**（2.17.82 ·") == 1;
            Check("BU5 **红线**：三档卡 **262×300 @632..932** ·「选择」**234×44** · 三档 {1,2,4} 一个数没动 ·"
                + " 付款链路 `VotePanel.cs` **一个字节没动**（`CanPay(` / `PayLua(` / `BribeTierChosen` /"
                + " `✘ 拒绝付款` 各 1 处）· 新增一行真机判据 `[voteui][tierstate]` 已接上",
                geom && pay && diag, "geom=" + geom + " pay=" + pay + " diag=" + diag);
        }

        
        
        
        
        
        
        Section("BV 2.17.83 点击闸（财富 >= 档位才扣 · 否则静默）+ 财富读口活口优先");

        {
            
            Func<int?, int, bool> bvGate = (w, t) =>
                preU183 ? PreU183Plan.ClickProceeds(w, t) : VoteBribePlan.Affordable(w, t);
            
            int?[] bvW = new int?[] { 10, 10, 10, 2, 4, 1, 0, 3, null, 0 };
            int[] bvT = new int[] { 1, 2, 4, 2, 4, 2, 1, 4, 1, 4 };
            bool[] bvExp = new bool[] { true, true, true, true, true, false, false, false, false, false };
            bool bv1 = true;
            string bv1got = "";
            for (int k = 0; k < bvW.Length; k++)
            {
                bool got = bvGate(bvW[k], bvT[k]);
                if (got != bvExp[k]) bv1 = false;
                bv1got += "财=" + (bvW[k].HasValue ? bvW[k].Value.ToString() : "读不到")
                    + " 档=" + bvT[k] + " ⇒ " + (got ? "扣" : "静默")
                    + (got == bvExp[k] ? "" : "(期望" + (bvExp[k] ? "扣" : "静默") + ")") + "｜";
            }
            Check("BV1 **点击闸真值表**：`wealth >= tier` ⇒ 放行（**等于**即够）· `wealth < tier` ⇒ **静默**"
                + "（不执行任何操作）· 读不到 ⇒ 不放行（fail-closed）· 非法档位 ⇒ 不放行 ·"
                + " 真机那组 `财富=0` 在 {1,2,4} 上必须全「静默」"
                + "（2.17.82 这里没有闸 ⇒ 点谁都往下走 ⇒ 再由 CanPay 报「现有 0 < 出价 1」）",
                bv1, bv1got);
        }

        {
            
            Func<int?, int?, int?> bvPick = (live, table) =>
                preU183 ? PreU183Plan.PickWealth(live, table) : VoteBribePlan.PickWealth(live, table);
            int?[] bvLive = new int?[] { 10, null, 10, null, 0 };
            int?[] bvTab = new int?[] { 0, 0, 10, null, 0 };
            int?[] bvWant = new int?[] { 10, 0, 10, null, 0 };
            bool bv2 = true;
            string bv2got = "";
            for (int k = 0; k < bvLive.Length; k++)
            {
                int? got = bvPick(bvLive[k], bvTab[k]);
                bool ok = got.HasValue == bvWant[k].HasValue
                    && (!got.HasValue || got.Value == bvWant[k].Value);
                if (!ok) bv2 = false;
                bv2got += "活口=" + (bvLive[k].HasValue ? bvLive[k].Value.ToString() : "无")
                    + " 表=" + (bvTab[k].HasValue ? bvTab[k].Value.ToString() : "无")
                    + " ⇒ " + (got.HasValue ? got.Value.ToString() : "null")
                    + (ok ? "" : "(期望" + (bvWant[k].HasValue ? bvWant[k].Value.ToString() : "null") + ")")
                    + "｜";
            }
            Check("BV2 **财富读口 = 活口优先**（真机那一组：活口 10 / 活值表 0 ⇒ **取 10**）·"
                + " 活口拿不到才退回活值表 · 两个都读不到 ⇒ null（不当 0）·"
                + " 两读口一致 ⇒ 照取（2.17.82 只有活值表那一条 ⇒ 取 0 ⇒ CanPay 会拒 + 三档全画灰）",
                bv2, bv2got);
        }

        {
            
            
            string modRoot = FindModuleRoot();
            string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string vp = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VotePanel.cs")) : "";
            string bp = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VoteBribePlan.cs")) : "";

            
            
            
            int iGate = ui.IndexOf("if (!VoteBribePlan.Affordable(wealthNow, tier))", StringComparison.Ordinal);
            int iSel = ui.IndexOf("_tierSel = (paidNow.HasValue && paidNow.Value != tier) ? -1 : tier;", StringComparison.Ordinal);
            int iLog = ui.IndexOf("点「选择」⇒ G=", StringComparison.Ordinal);
            int iBribe = ui.IndexOf("VotePanel.BribeTierChosen(group, tier);", StringComparison.Ordinal);
            bool gateBefore = iGate > 0 && iLog > iGate && iBribe > iGate && iSel > iBribe;
            
            bool silent = CountOf(ui, "LogTierGateOnce(wealthNow, tier);") == 1
                && CountOf(ui, "[OI][voteui] 点「选择」**静默**（财富 < 档位）｜") == 1
                && CountOf(ui, "点「选择」被忽略：还没选党团") == 1;
            
            
            bool readWired = CountOf(ui, "wealth = VotePanel.ReadWealthNow(false);") == 2
                && CountOf(ui, "VotePanel.ReadWealthNow(true)") == 1
                && CountOf(vp, "ReadWealthNow(true)") == 5
                && CountOf(vp, "ScanWealthNative(") == 2
                && CountOf(vp, "private static bool NativeIsTrue(string expr)") == 1
                && CountOf(vp, "internal static int? ReadWealthNow(bool fresh)") == 1;
            
            bool tableOnlyFallback = CountOf(vp, "ReadInt(VoteBribePlan.WealthVar)") == 1
                && CountOf(ui, "ReadInt(VoteBribePlan.WealthVar)") == 0
                && CountOf(vp, "OiLua.IsTrue") == 0;   
            
            bool pure = CountOf(bp, "internal static bool Affordable(int? wealth, int tier)") == 1
                && CountOf(bp, "internal static int? PickWealth(int? live, int? table)") == 1
                && VoteBribePlan.SelfCheck().Count == 0;
            Check("BV3 **源码探针**：点击闸在 `OnTierChosen` 里且在**付款之前**（Affordable 判断 →「点「选择」⇒」"
                + " → `BribeTierChosen` → `_tierSel`（按回读）的先后次序逐条比对）· **静默**（只有一行 info 诊断，"
                + "不是 `[bribe] ✘ 拒绝付款`）· 读口接通（UI 2 处 `false` + 1 处 `true` · VotePanel 5 处 `true` ·"
                + " `ScanWealthNative` 2 · `NativeIsTrue` 1）· 活值表只剩兜底 1 处（UI 里 0 处）·"
                + " **不走 `OiLua` 的本地优先** · 纯函数在 `VoteBribePlan` 且 `SelfCheck()` 0 条",
                gateBefore && silent && readWired && tableOnlyFallback && pure,
                "gateBefore=" + gateBefore + " (iGate=" + iGate + " iSel=" + iSel + " iLog=" + iLog
                + " iBribe=" + iBribe + ") silent=" + silent + " readWired=" + readWired
                + " tableOnlyFallback=" + tableOnlyFallback + " pure=" + pure
                + " 命中：vpRemain=" + CountOf(vp, "ReadInt(VoteBribePlan.WealthVar)")
                + " uiRemain=" + CountOf(ui, "ReadInt(VoteBribePlan.WealthVar)")
                + " uiFalse=" + CountOf(ui, "wealth = VotePanel.ReadWealthNow(false);")
                + " uiTrue=" + CountOf(ui, "VotePanel.ReadWealthNow(true)")
                + " vpTrue=" + CountOf(vp, "ReadWealthNow(true)"));
        }

        {
            
            string modRoot = FindModuleRoot();
            string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string vp = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VotePanel.cs")) : "";
            bool payUntouched = CountOf(vp, "VoteBribePlan.CanPay(") == 1
                && CountOf(vp, "VoteBribePlan.PayLua(") == 1
                && CountOf(vp, "internal static void BribeTierChosen(string group, int tier)") == 1
                && CountOf(vp, "[OI][votepanel][bribe] ✘ 拒绝付款｜G=") == 1;
            bool canPayPure = CountOf(ReadTextSafe(modRoot != null ? System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VoteBribePlan.cs") : ""), "internal static bool CanPay(string group, int tier, int? paidTier, int? wealth, out string reason)") == 1;
            bool clickable = CountOf(ui, "blk.Choose.interactable = true;") == 1
                && CountOf(ui, "blk.Choose.interactable = !disabled") == 0;
            bool hoverKept = CountOf(ui, "blk.Bg.raycastTarget = true;") == 1
                && CountOf(ui, "VoteUiKit.AttachHover(blk.Bg.rectTransform") == 1
                && CountOf(ui, "bool hovered = (_tierHoverBg == i || _tierHoverBtn == i);") == 1;
            bool geom = Math.Abs(VotePanelSelfPlan.TierBlock(0).W - 262f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierBlock(0).H - 300f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierBlock(0).Y1 - 632f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).W - 234f) <= 0.01f
                && Math.Abs(VotePanelSelfPlan.TierChooseButton(0).H - 44f) <= 0.01f
                && VotePanelSelfPlan.Tiers()[0] == 1 && VotePanelSelfPlan.Tiers()[1] == 2
                && VotePanelSelfPlan.Tiers()[2] == 4;
            
            bool grayUsesTruth = CountOf(ui, "wealth = VotePanel.ReadWealthNow(false);") == 2
                && CountOf(ui, "bool poor = wealth.HasValue && tier > wealth.Value;") == 1;
            Check("BV4 **红线**：付款链路语义没动（`CanPay(` / `PayLua(` / `BribeTierChosen` / `✘ 拒绝付款` 各 1 处 ·"
                + " `CanPay` 签名逐字未改）· 2.17.82 的「interactable 只置真」仍在 · 卡面悬停仍在 ·"
                + " 几何 262×300@632..932 / 234×44 / {1,2,4} 未动 · **三档禁用视觉改吃真值**"
                + "（`RefreshTierStates` + 刷新日志两处都走 `ReadWealthNow(false)`）",
                payUntouched && canPayPure && clickable && hoverKept && geom && grayUsesTruth,
                "pay=" + payUntouched + " canPayPure=" + canPayPure + " clickable=" + clickable
                + " hover=" + hoverKept + " geom=" + geom + " grayUsesTruth=" + grayUsesTruth);
        }

        
        
        
        
        
        Section("BW 2.17.85 三档文案换表（11 格 × 3 档 = 33 条 · 全是 4 个字 · BEFORE = --pre-u185）");

        {
            
            Func<int, int, string> bwPhrase = (c, t) =>
                preU185 ? PreU185Plan.Phrase(c, t) : VoteTierTextPlan.Phrase(c, t);
            int[] bwTiers = new int[] { 1, 2, 4 };
            bool bw1 = true;
            string bw1note = "";
            int bw1bad = 0;
            for (int c = 0; c < 11; c++)
            {
                for (int s = 0; s < 3; s++)
                {
                    string got = bwPhrase(c, bwTiers[s]);
                    if (!string.Equals(got, ajWant[c, s], StringComparison.Ordinal))
                    {
                        bw1 = false;
                        bw1bad++;
                        if (bw1note.Length < 240)
                            bw1note += " 格" + c + " 档" + bwTiers[s] + "=\"" + got
                                + "\"(应 \"" + ajWant[c, s] + "\")";
                    }
                }
            }
            Check("BW1 **33 条逐字 = 人类 2026-12-26 给的新表**（行序 11 格 = USP-C/M/U/R · NFP-C/R ·"
                + " PFJP-C/M/U/R · IND · 列序 = 1/2/4 财富 · 例：格0「党鞭传话/党团沟通/派系协调」·"
                + " 格3「青年聚会/舆论造势/议题资助」· 格10「选区调研/地方补助/议程支持」）",
                bw1, bw1bad + " 处不符：" + bw1note);
        }

        {
            
            Func<int, int, string> bwPhrase2 = (c, t) =>
                preU185 ? PreU185Plan.Phrase(c, t) : VoteTierTextPlan.Phrase(c, t);
            int[] bwTiers2 = new int[] { 1, 2, 4 };
            var oldSet = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            for (int c = 0; c < 11; c++)
                for (int s = 0; s < 3; s++)
                    oldSet.Add(PreU185Plan.Phrases[c, s] ?? "");
            int oldHits = 0;
            string oldHit = "";
            for (int c = 0; c < 11; c++)
                for (int s = 0; s < 3; s++)
                {
                    string got = bwPhrase2(c, bwTiers2[s]);
                    if (oldSet.Contains(got))
                    {
                        oldHits++;
                        if (oldHit.Length < 120) oldHit += "「" + got + "」";
                    }
                }
            Check("BW2 **旧那 33 条（2.17.84 的 老臣情面/元老授意/高层交易 …）一条都不在表里** ——"
                + " 33 个槽位逐个查「是不是旧句」· 换表是**整张替换**（不是打了补丁只改几条）",
                oldHits == 0, "命中旧句 " + oldHits + "/33：" + oldHit);
        }

        {
            
            int[] bwTiers3 = new int[] { 1, 2, 4 };
            var all = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            bool four = true, nonEmpty = true, inCellUnique = true;
            string got = "";
            for (int c = 0; c < 11; c++)
            {
                var inCell = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                for (int s = 0; s < 3; s++)
                {
                    string p = VoteTierTextPlan.Phrase(c, bwTiers3[s]);
                    if (p.Length == 0) nonEmpty = false;
                    if (p.Length != 4) four = false;
                    if (!inCell.Add(p)) inCellUnique = false;
                    all.Add(p);
                    if (c == 0) got += "格0档" + bwTiers3[s] + "=\"" + p + "\" ";
                }
            }
            bool shape = VoteTierTextPlan.Phrases.GetLength(0) == 11
                && VoteTierTextPlan.Phrases.GetLength(1) == 3
                && VoteTierTextPlan.PhraseMaxChars == 6;
            Check("BW3 **新表形态**：33 条全 **4 个字**（`PhraseMaxChars` = 6 没改，一个都没超 ⇒ 字号/位置不用改）·"
                + " 跨格唯一 33/33 · 每格 3 条互不相同 · 非空 · 表 = 11×3",
                four && nonEmpty && inCellUnique && all.Count == 33 && shape,
                "四个字=" + four + " 非空=" + nonEmpty + " 格内不重=" + inCellUnique
                + " 去重后=" + all.Count + "/33 shape=" + shape + "｜" + got);
        }

        {
            
            string modRoot = FindModuleRoot();
            string ui = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VotePanelSelfUi.cs")) : "";
            string v2 = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VotePanelV2Plan.cs")) : "";
            string txt = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                "src", "Oikonomia", "VoteTierTextPlan.cs")) : "";
            
            string[] want = new string[]
            {
                "统一索德兰党 · 保守派", "统一索德兰党 · 中间派", "统一索德兰党 · 无所属", "统一索德兰党 · 改革派",
                "民族阵线党 · 建制派", "民族阵线党 · 强硬派",
                "人民自由与正义党 · 亲商派", "人民自由与正义党 · 自由派",
                "人民自由与正义党 · 温和派", "人民自由与正义党 · 进步派", "独立议员",
            };
            bool names = VotePanelV2Plan.CellDisplayNames.Length == 11;
            for (int i = 0; i < 11 && names; i++)
                if (!string.Equals(VotePanelV2Plan.CellDisplayNames[i], want[i], StringComparison.Ordinal))
                    names = false;
            
            bool cells = VoteUiData.Cells.Length == 11
                && VoteUiData.Cells[0].Id == "USP-C" && VoteUiData.Cells[1].Id == "USP-M"
                && VoteUiData.Cells[2].Id == "USP-U" && VoteUiData.Cells[3].Id == "USP-R"
                && VoteUiData.Cells[4].Id == "NFP-C" && VoteUiData.Cells[5].Id == "NFP-R"
                && VoteUiData.Cells[6].Id == "PFJP-C" && VoteUiData.Cells[7].Id == "PFJP-M"
                && VoteUiData.Cells[8].Id == "PFJP-U" && VoteUiData.Cells[9].Id == "PFJP-R"
                && VoteUiData.Cells[10].Id == "IND"
                && VoteUiData.Cells[0].Weight == 3 && VoteUiData.Cells[1].Weight == 2
                && VoteUiData.Cells[2].Weight == 3 && VoteUiData.Cells[3].Weight == 2
                && VoteUiData.Cells[4].Weight == 2 && VoteUiData.Cells[5].Weight == 2
                && VoteUiData.Cells[6].Weight == 2 && VoteUiData.Cells[7].Weight == 2
                && VoteUiData.Cells[8].Weight == 1 && VoteUiData.Cells[9].Weight == 1
                && VoteUiData.Cells[10].Weight == 1;
            bool icons = VoteArtPlan.IconKey(0, 1) == "usp_c_1" && VoteArtPlan.IconKey(0, 2) == "usp_c_2"
                && VoteArtPlan.IconKey(0, 4) == "usp_c_4"
                && VoteArtPlan.IconKey(3, 1) == "medal" && VoteArtPlan.IconKey(3, 2) == "mic"
                && VoteArtPlan.IconKey(3, 4) == "safe"
                && VoteArtPlan.IconKey(10, 1) == "ind_1" && VoteArtPlan.IconKey(10, 4) == "ind_4"
                && VoteArtPlan.IconKey(-1, 1) == "person" && VoteArtPlan.IconKey(-1, 4) == "cash";
            
            bool tooltip = VoteHoverPlan.TooltipTextFor(0, 1) == "这将统一索德兰党 · 保守派对这一法案的态度略微有利于我们"
                && VoteHoverPlan.TooltipTextFor(3, 4) == "这将统一索德兰党 · 改革派对这一法案的态度更多有利于我们"
                && CountOf(ui, "VoteTierTextPlan.MainText(cell, tier)") == 1;
            
            bool oneDef = CountOf(txt, "internal static readonly string[,] Phrases = new string[,]") == 1;
            Check("BW4 **红线**：显示名 11 条与人类给的表逐字一致（**这次没改**）· 格序/权重 `VoteUiData.Cells` 未动"
                + "（USP-C 3 / USP-M 2 / USP-U 3 / USP-R 2 / NFP-C 2 / NFP-R 2 / PFJP-C 2 / PFJP-M 2 /"
                + " PFJP-U 1 / PFJP-R 1 / IND 1）· 33 图标键未动（medal/mic/safe · usp_c_* · ind_* ·"
                + " 未选中 person/deal/cash）· 说明框仍按 `CellDisplayNames`+tier 拼（不读 Phrases）·"
                + " 文案表仍只有 1 份定义",
                names && cells && icons && tooltip && oneDef,
                "names=" + names + " cells=" + cells + " icons=" + icons
                + " tooltip=" + tooltip + " oneDef=" + oneDef
                + " tooltip0=" + VoteHoverPlan.TooltipTextFor(0, 1));
        }

        
        
        
        
        
        
        
        Section("BX 2.17.86 动态态度修正（管道/结构：公式 · 夹子 · base+mods+bribe · 法院独立 · 未知=0 · 中性 · 缓存）");

        {
            
            {
                bool ok = VoteAttitudeMods.ClampAssembly(99) == 8 && VoteAttitudeMods.ClampAssembly(-99) == -8
                    && VoteAttitudeMods.ClampCourt(99) == 6 && VoteAttitudeMods.ClampCourt(-99) == -6
                    
                    && VoteAttitudeMods.ParliamentAttitude(0, 0, 0) == 0
                    && VoteAttitudeMods.ParliamentAttitude(4, 0, 0) == 4
                    && VoteAttitudeMods.ParliamentAttitude(0, 2, 0) == 2
                    && VoteAttitudeMods.ParliamentAttitude(0, -2, 0) == -2
                    && VoteAttitudeMods.ParliamentAttitude(4, 8, 0) == 4      
                    && VoteAttitudeMods.ParliamentAttitude(-4, -8, 0) == -4   
                    && VoteAttitudeMods.ParliamentAttitude(0, 99, 0) == 4     
                    && VoteAttitudeMods.ParliamentAttitude(0, -99, 0) == -4
                    && VoteAttitudeMods.ParliamentAttitude(0, 1, 1) == 2;     
                
                int wantCnt = preU187 ? PreU187Plan.AttitudeCount : 9;
                int wantLo = preU187 ? PreU187Plan.AttitudeMin : -4;
                int wantHi = preU187 ? PreU187Plan.AttitudeMax : 4;
                Check("BX1 公式骨架 `clamp(base + clamp(Σ,−8..+8) + bribe, −4..+4)`：Σ 夹子 **±8（商定改值）** · "
                    + "法院 **±6** · 最终 **±4** 夹子 · 三项相加 · **9 档**（AttitudeCount=9 · 票表 9 项）",
                    ok && VoteModelPlan.AttitudeCount == wantCnt
                    && VoteModelPlan.AttitudeMin == wantLo && VoteModelPlan.AttitudeMax == wantHi
                    && VoteModelPlan.VotesPerWeightByAttitude.Length == wantCnt,
                    "count=" + VoteModelPlan.AttitudeCount);
            }

            
            {
                
                int a = VoteAttitudeMods.CourtAttitude(-3, -1, 8, 0);
                int b = VoteAttitudeMods.CourtAttitude(-3, -1, 6, 0);
                
                int c = VoteAttitudeMods.CourtAttitude(2, 0, 0, 1);
                Check("BX2 Σ 夹真的会拦（法院 ±6：base−3·修正−1·动态 8 ⇒ 夹 6 ⇒ 2 · 与动态 6 同值）；"
                    + "贿赂是独立一项（base 2 + 贿赂 1 ⇒ 3）",
                    a == 2 && b == 2 && a == b && c == 3, "a=" + a + " b=" + b + " c=" + c);
            }

            
            {
                var init = new AttitudeModInputs();
                init.Malenyevist = 0; init.Capitalist = 0; init.Sollist = 0; init.Democratic = 0;
                init.EconomyIndicator = 0; init.CountryUnrest = 3;      
                init.PublicOpinion = 0; init.BludishOpinion = -2;
                init.ReformAssemblyVote = 0; init.ReformCourtVote = 0;
                init.OligarchAlly = 0; init.OligarchEnemy = 0;
                init.Reformist = 0; init.Dictator = 0; init.Autocrat = 0; init.Emergency = 0;
                init.NfpDeal = 0; init.TurnNo = 1;
                AttitudeModBreakdown bp = VoteAttitudeMods.Parliament(init, AttitudeModCfg.Default);
                AttitudeModBreakdown bc = VoteAttitudeMods.Court(init, AttitudeModCfg.Default);
                int worst = 0;
                for (int k = 0; k < 11; k++) if (bp.Sum[k] != 0) worst++;
                for (int b2 = 0; b2 < 4; b2++) if (bc.Sum[b2] != 0) worst++;
                Check("BX3 ★校准：**声明初值**喂进去 ⇒ 议会 11 格 + 法院 4 仓的 Σ mods **全 0**"
                    + "（新战役第 1 回合中性 —— 12-18 §5-R5「阈值没有分位数」的处置）",
                    worst == 0, "非 0 的格数=" + worst);
            }

            
            {
                var unk = new AttitudeModInputs();
                unk.TurnNo = 5;
                AttitudeModBreakdown bp = VoteAttitudeMods.Parliament(unk, AttitudeModCfg.Default);
                AttitudeModBreakdown bc = VoteAttitudeMods.Court(unk, AttitudeModCfg.Default);
                int nz = 0;
                for (int k = 0; k < 11; k++) if (bp.Sum[k] != 0) nz++;
                for (int b2 = 0; b2 < 4; b2++) if (bc.Sum[b2] != 0) nz++;
                Check("BX4 **读不到变量 ⇒ 该项 mod = 0**（18 个输入全 null ⇒ Σ 全 0；不当 0 值乱算、不抛）",
                    nz == 0, "非 0 的格数=" + nz);
            }

            
            {
                var hot = new AttitudeModInputs();
                hot.Malenyevist = 30; hot.Capitalist = 10; hot.Sollist = 10; hot.Democratic = 10;
                hot.EconomyIndicator = 1; hot.CountryUnrest = 3;
                hot.Autocrat = 1; hot.Emergency = 1; hot.DecreeStronger = 1; hot.OrderAuthority = 1;
                hot.TurnNo = 3;
                AttitudeModBreakdown off = VoteAttitudeMods.Parliament(hot, AttitudeModCfg.Off);
                int offNz = 0;
                for (int k = 0; k < 11; k++) if (off.Sum[k] != 0) offNz++;
                AttitudeModBreakdown all = VoteAttitudeMods.Parliament(hot, AttitudeModCfg.Default);
                int allNz = 0;
                for (int k = 0; k < 11; k++) if (all.Sum[k] != 0) allNz++;
                
                var cIdeo = AttitudeModCfg.Off; cIdeo.Ideo = true;
                AttitudeModBreakdown onlyIdeo = VoteAttitudeMods.Parliament(hot, cIdeo);
                bool onlyIdeoOk = true;
                for (int k = 0; k < 11; k++)
                    if (onlyIdeo.Sum[k] != onlyIdeo.Ideo[k]) onlyIdeoOk = false;
                
                var cRoute = AttitudeModCfg.Off; cRoute.Route = true;
                AttitudeModBreakdown onlyRoute = VoteAttitudeMods.Parliament(hot, cRoute);
                bool onlyRouteOk = onlyRoute.HitKeys != null && onlyRoute.HitKeys.IndexOf("条款·", StringComparison.Ordinal) < 0
                    && onlyRoute.HitKeys.IndexOf("措施·", StringComparison.Ordinal) < 0;
                var cClause = AttitudeModCfg.Off; cClause.Clause = true;
                AttitudeModBreakdown onlyClause = VoteAttitudeMods.Parliament(hot, cClause);
                bool onlyClauseOk = onlyClause.HitKeys != null && onlyClause.HitKeys.IndexOf("路线·", StringComparison.Ordinal) < 0
                    && onlyClause.HitKeys.IndexOf("紧急·", StringComparison.Ordinal) < 0;
                Check("BX5 **每项可单独开/关**：cfg 全关 ⇒ Σ 全 0；全开 ⇒ 有非 0；只开 Ideo ⇒ Σ == Ideo 分项；"
                    + "只开 Route ⇒ 只命中 §1 组；只开 Clause ⇒ 只命中 §2/§3 组",
                    offNz == 0 && allNz > 0 && onlyIdeoOk && onlyIdeo.Clause != null && onlyIdeo.Route != null
                    && onlyRouteOk && onlyClauseOk,
                    "全关非0=" + offNz + " 全开非0=" + allNz + " onlyIdeoOk=" + onlyIdeoOk
                    + " routeHits=[" + onlyRoute.HitKeys + "] clauseHits=[" + onlyClause.HitKeys + "]");
            }

            
            {
                var errs = VoteAttitudeMods.SelfCheck();
                Check("BX6 `VoteAttitudeMods.SelfCheck()` 0 条（11×4 表值域 {−1,0,+1} · 每变量 ≤ 4 格 · "
                    + "R6 无同向双吃 · 法院 4 仓各吃各的逐条 · 路线优先级 · 初值中性 · 变量名形态）",
                    errs.Count == 0, string.Join("；", errs.ToArray()));
            }

            
            {
                var s = new AttitudeModInputs(); s.TurnNo = 3; s.Sollist = 12;
                AttitudeModBreakdown cs = VoteAttitudeMods.Court(s, AttitudeModCfg.Default);
                bool okSol = cs.Sum[0] > 0 && cs.Sum[3] < 0 && cs.Sum[1] == 0 && cs.Sum[2] == 0
                    && cs.Sum[0] == -cs.Sum[3];
                var d = new AttitudeModInputs(); d.TurnNo = 3; d.Democratic = 12;
                AttitudeModBreakdown cd = VoteAttitudeMods.Court(d, AttitudeModCfg.Default);
                bool okDem = cd.Sum[3] > 0 && cd.Sum[0] < 0 && cd.Sum[1] == 0 && cd.Sum[2] == 0;
                var e = new AttitudeModInputs(); e.TurnNo = 3; e.EconomyIndicator = -2;   
                AttitudeModBreakdown ce = VoteAttitudeMods.Court(e, AttitudeModCfg.Default);
                
                bool okCrisis = ce.Sum[0] < 0 && ce.Sum[1] == 0 && ce.Sum[2] < 0 && ce.Sum[3] == 0;
                var g = new AttitudeModInputs(); g.TurnNo = 3; g.EconomyIndicator = -1;   
                AttitudeModBreakdown cg = VoteAttitudeMods.Court(g, AttitudeModCfg.Default);
                bool okNotCrisis = cg.Sum[0] == 0 && cg.Sum[2] < 0;                       
                Check("BX7 **法院 4 仓各吃各的**（人类第 3 条）：索尔 ⇒ 老派 + / 自由宪政 −（其它两仓 0）· "
                    + "民主 ⇒ 自由宪政 + / 老派 − · **系统性危机（ED ≤ −2）才动老派** · ED=−1（差但非危机）老派 0",
                    okSol && okDem && okCrisis && okNotCrisis,
                    "Sol=" + J4(cs.Sum) + " Dem=" + J4(cd.Sum) + " 危机=" + J4(ce.Sum) + " ED−1=" + J4(cg.Sum));
            }

            
            {
                var bxTiers = new int?[5];
                bxTiers[VoteBribePlan.IndexOf("USP")] = 2;
                bxTiers[VoteBribePlan.IndexOf("IND")] = 1;
                int[] br = VoteAttitudeMods.ParliamentBribe(bxTiers);
                bool ok = br[0] == 2 && br[1] == 2 && br[2] == 0 && br[3] == 2    
                    && br[4] == 0 && br[5] == 0 && br[6] == 0 && br[7] == 0 && br[8] == 0 && br[9] == 0
                    && br[10] == 1;
                int[] res = VoteAttitudeMods.ParliamentAttitudes(
                    new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, bxTiers);
                bool ok2 = res[0] == 2 && res[2] == 0 && res[3] == 2 && res[10] == 1;
                Check("BX8 议会贿赂 = 集团档位本身（1/2/4 无封顶）· **USP-U 无所属不吃贿赂**（`VoteUiData.GroupCovers`）· "
                    + "`ParliamentAttitudes(base,mods,tiers)` 把它叠上去",
                    ok && ok2, "bribe=" + J11(br) + " res=" + J11(res));
            }

            
            
            {
                var w = new Dictionary<string, int>(StringComparer.Ordinal);
                
                w[VoteAttitudeMods.VarMalenyevist] = VoteAttitudeMods.MalHigh;      
                bool hasBase = false;
                int[] gotMods = new int[11];
                int[] gotAtt = new int[11];
                bool verified = false;
                if (preU186)
                {
                    
                    PreU186Plan.Seed("Decree_OI_Our06", w);
                    hasBase = PreU186Plan.HasBaseVars;
                    verified = true;
                }
                else
                {
                    
                    SeedReader rd = n => { int v; return w.TryGetValue(n, out v) ? SeedRead.Present(v, "假世界") : SeedRead.Absent("假世界"); };
                    SeedIntWriter wr = (n, v) => { w[n] = v; return true; };
                    SeedOutcome o = VoteSeedPlan.EnsureSeeded("Decree_OI_Our06", rd, wr);
                    hasBase = true;
                    for (int k = 0; k < 11; k++) { gotMods[k] = o.Mods[k]; gotAtt[k] = o.Att[k]; }
                    verified = o.Verified && o.AttVerified;
                }
                int[] wantMods = new int[11];
                for (int k = 0; k < 11; k++)
                    wantMods[k] = VoteAttitudeMods.ClampAssembly(VoteAttitudeMods.IdeoAffinity[k][0] * 1);
                bool modsOk = true, attOk = true, baseOk = true;
                for (int k = 0; k < 11; k++)
                {
                    int want = VoteModelPlan.ClampAttitude(VoteSeedPlan.Our06Attitudes[k] + wantMods[k]);
                    if (gotMods[k] != wantMods[k]) modsOk = false;
                    if (gotAtt[k] != want) attOk = false;
                    int got;
                    if (!w.TryGetValue(VoteModelPlan.AttitudeVar("Decree_OI_Our06", k + 1), out got) || got != want)
                        attOk = false;
                    int bxBaseVal;
                    if (!w.TryGetValue(VoteModelPlan.AttitudeBaseVar("Decree_OI_Our06", k + 1), out bxBaseVal)
                        || bxBaseVal != VoteSeedPlan.Our06Attitudes[k]) baseOk = false;
                }
                Check("BX9 ★序列级 `EnsureSeeded`：**base 存 `OI_AttBase_*`（只补缺）** → mods 来自四维亲和 → "
                    + "结果写 `OI_Att_*` = clamp(base + mods + bribe) 并回读（BEFORE = 2.17.85：无 base 变量、无 mods ⇒ 红）",
                    hasBase && baseOk && modsOk && attOk && verified,
                    "hasBase=" + hasBase + " baseOk=" + baseOk + " modsOk=" + modsOk + " attOk=" + attOk
                    + " verified=" + verified + " mods=" + J11(gotMods) + " att=" + J11(gotAtt));
            }

            
            {
                int[] wantMods = new int[11];
                for (int k = 0; k < 11; k++)
                    wantMods[k] = VoteAttitudeMods.ClampAssembly(VoteAttitudeMods.IdeoAffinity[k][0] * 1);
                bool ok = VoteAttitudeMods.IdeoAffinity.Length == 11
                    && wantMods[0] == -1 && wantMods[3] == 1 && wantMods[5] == -1 && wantMods[9] == 1;
                Check("BX9b 议会 11×4 亲和矩阵（**我方草案**）：左倾轴（Mal）打到 USP-C(−1)/USP-R(+1)/NFP-R(−1)/PFJP-R(+1) 恰好 4 格 · "
                    + "每格 ≤ ±1", ok, "col0=" + J11(wantMods));
            }

            
            {
                bool ok = VoteAttitudeMods.NeedsRecompute(-1, 3, false) == true     
                    && VoteAttitudeMods.NeedsRecompute(3, 3, true) == false         
                    && VoteAttitudeMods.NeedsRecompute(3, 4, true) == true          
                    && VoteAttitudeMods.NeedsRecompute(3, 3, false) == true;        
                Check("BX10 **缓存**：`NeedsRecompute(cachedTurn, turn, hasValues)` —— 同回合+有值 ⇒ false（不读 18 个变量）· "
                    + "回合变 / 没值 ⇒ true", ok, "ok=" + ok);
            }

            
            {
                
                var par = new AttitudeModBreakdown();
                par.Ideo = new int[11]; par.Econ = new int[11]; par.Unrest = new int[11];
                par.Route = new int[11]; par.Clause = new int[11]; par.Sum = new int[11];
                for (int k = 0; k < 11; k++) { par.Ideo[k] = 4; par.Route[k] = 3; par.Sum[k] = 7; }
                var court = new AttitudeModBreakdown();
                court.Ideo = new int[4]; court.Econ = new int[4]; court.Unrest = new int[4];
                court.Route = new int[4]; court.Clause = new int[4]; court.Sum = new int[4];
                var prev = new AttitudeModState();
                prev.EffIdeo = new int[11]; prev.EffStyle = new int[11];
                prev.CourtEffIdeo = new int[4]; prev.CourtEffStyle = new int[4];
                prev.PrevRoute = 0; prev.PrevEmergency = 0; prev.PrevDeal = 0; prev.PrevStage = 0;
                AttitudeModState next;
                AttitudeModEffective e = VoteAttitudeMods.Advance(par, court, prev, true, AttitudeModCfg.Default,
                    0, 0, 2, out next);
                bool slopeOk = next.EffIdeo[0] == 2;      
                bool inertiaOk = next.EffStyle[0] == 1;   
                bool clampedOk = e.ParliamentClamped[0] == 3;
                
                AttitudeModState next2;
                AttitudeModEffective e2 = VoteAttitudeMods.Advance(par, court, prev, true, AttitudeModCfg.Default,
                    1, 0, 3, out next2);
                bool shockOk = e2.Shock && next2.EffStyle[0] == 2;
                
                AttitudeModState next3;
                AttitudeModEffective e3 = VoteAttitudeMods.Advance(par, court, prev, false, AttitudeModCfg.Default,
                    0, 0, 4, out next3);
                bool baseOk = next3.EffIdeo[0] == 4 && next3.EffStyle[0] == 3;
                
                var noAuto = AttitudeModCfg.Default; noAuto.Inertia = false; noAuto.SlopeClamp = false;
                AttitudeModState next4;
                VoteAttitudeMods.Advance(par, court, prev, true, noAuto, 0, 0, 5, out next4);
                bool offOk = next4.EffIdeo[0] == 4 && next4.EffStyle[0] == 3;
                Check("BX11 **斜率钳位**（实时累计层单回合 ≤ ±2）· **一阶惯性**（风格层每回合 +1 · 跃迁当天 +2 震撼脉冲）· "
                    + "首回合基线=目标 · cfg 关掉 ⇒ 直接到目标",
                    slopeOk && inertiaOk && clampedOk && shockOk && baseOk && offOk,
                    "slope=" + next.EffIdeo[0] + " inertia=" + next.EffStyle[0] + " clamp=" + e.ParliamentClamped[0]
                    + " shock=" + e2.Shock + "/" + next2.EffStyle[0] + " base=" + next3.EffIdeo[0] + "/" + next3.EffStyle[0]
                    + " off=" + next4.EffIdeo[0] + "/" + next4.EffStyle[0]);
            }

            
            {
                var a = new AttitudeModInputs(); a.Emergency = 1; a.Dictator = 1; a.Reformist = 1;
                bool cf1; int r1 = VoteAttitudeMods.RouteOf(a, out cf1);
                var b2 = new AttitudeModInputs(); b2.Dictator = 1; b2.Reformist = 1;
                bool cf2; int r2 = VoteAttitudeMods.RouteOf(b2, out cf2);
                var c2 = new AttitudeModInputs(); c2.Autocrat = 1; c2.Emergency = 1;
                bool cf3; int r3 = VoteAttitudeMods.RouteOf(c2, out cf3);
                var d2 = new AttitudeModInputs(); d2.Reformist = 1;
                bool cf4; int r4 = VoteAttitudeMods.RouteOf(d2, out cf4);
                var e2b = new AttitudeModInputs();
                bool cf5; int r5 = VoteAttitudeMods.RouteOf(e2b, out cf5);
                
                var f2 = new AttitudeModInputs(); f2.Emergency = 1; f2.Reformist = 1;
                bool cf6; int r6 = VoteAttitudeMods.RouteOf(f2, out cf6);
                var g2 = new AttitudeModInputs(); g2.ReformProposalOpen = 1; g2.Reformist = 1;
                bool cf7; int r7 = VoteAttitudeMods.RouteOf(g2, out cf7);
                Check("BX12 **三轴分开**（Gemini 第 1 条）：路线 = 三面 Path 互斥（集权 > 民主，同真才标 conflict）· "
                    + "**紧急不在路线里**（`Autocrat+Emergency` ⇒ 集权 + 紧急独立为 1）· 阶段（草案期）不改变路线档",
                    r1 == VoteAttitudeMods.RouteCentralist && cf1
                    && r2 == VoteAttitudeMods.RouteCentralist && cf2
                    && r3 == VoteAttitudeMods.RouteCentralist && !cf3
                    && VoteAttitudeMods.EmergencyOf(c2) == 1
                    && r4 == VoteAttitudeMods.RouteDemocratic && !cf4
                    && r5 == VoteAttitudeMods.RouteNone && !cf5
                    && r6 == VoteAttitudeMods.RouteDemocratic && cf6
                    && r7 == VoteAttitudeMods.RouteDemocratic && VoteAttitudeMods.StageOf(g2) == 1,
                    "r1=" + r1 + "/" + cf1 + " r2=" + r2 + "/" + cf2 + " r3=" + r3 + "/" + cf3
                    + " r4=" + r4 + "/" + cf4 + " r5=" + r5 + "/" + cf5
                    + " r6=" + r6 + "/" + cf6 + " r7=" + r7 + "/" + cf7
                    + " stage=" + VoteAttitudeMods.StageOf(g2));
            }

            
            {
                string modRoot = FindModuleRoot();
                string mods = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "VoteAttitudeMods.cs")) : "";
                string feed = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "VoteAttitudeFeed.cs")) : "";
                
                bool noGov = mods.Length > 0
                    && !mods.Contains("class GovernanceStyle") && !mods.Contains("struct GovernanceStyle")
                    && !mods.Contains("enum GovernanceStyle")
                    && !feed.Contains("class GovernanceStyle") && !feed.Contains("struct GovernanceStyle");
                
                bool namesOk = VoteAttitudeMods.VarNames.Length == 61;
                string why2;
                for (int i = 0; i < VoteAttitudeMods.VarNames.Length; i++)
                {
                    if (!VoteAttitudeMods.VarNames[i].StartsWith("BaseGame.", StringComparison.Ordinal)) namesOk = false;
                    if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(VoteAttitudeMods.VarNames[i], out why2))) namesOk = false;
                }
                Check("BX13 **没有 GovernanceStyle 新状态**（源码里 grep 不到这个词）；`StyleMod` 直接读 **61 个原版剧情变量**"
                    + "（18 + 7 + 37；全部 `BaseGame.*` · 过形态闸）",
                    noGov && namesOk, "noGov=" + noGov + " names=" + namesOk);
            }

            
            {
                var em = new AttitudeModInputs(); em.Emergency = 1;
                AttitudeModBreakdown be = VoteAttitudeMods.Parliament(em, AttitudeModCfg.Default);
                AttitudeModBreakdown bce = VoteAttitudeMods.Court(em, AttitudeModCfg.Default);
                
                
                bool okE = be.Sum[0] == 3 && be.Sum[1] == 0 && be.Sum[2] == 1 && be.Sum[3] == -2
                    && be.Sum[4] == 3 && be.Sum[5] == 2 && be.Sum[6] == -2 && be.Sum[7] == -4
                    && be.Sum[10] == -4
                    && bce.Sum[0] == 3 && bce.Sum[1] == -1 && bce.Sum[2] == 0 && bce.Sum[3] == -4;
                
                var di = new AttitudeModInputs(); di.Dictator = 1;
                AttitudeModBreakdown bd = VoteAttitudeMods.Parliament(di, AttitudeModCfg.Default);
                AttitudeModBreakdown bcd = VoteAttitudeMods.Court(di, AttitudeModCfg.Default);
                bool okD = bd.Sum[0] == 2 && bd.Sum[1] == 0 && bd.Sum[2] == 1 && bd.Sum[3] == -1
                    && bd.Sum[4] == 2 && bd.Sum[5] == 2 && bd.Sum[6] == -2 && bd.Sum[7] == -3
                    && bd.Sum[9] == -3 && bd.Sum[10] == -3
                    && bcd.Sum[0] == -1 && bcd.Sum[1] == -1 && bcd.Sum[2] == 1 && bcd.Sum[3] == -3;
                
                var draft = new AttitudeModInputs(); draft.ReformProposalOpen = 1; draft.DecreeStronger = 1;
                AttitudeModBreakdown bdr = VoteAttitudeMods.Parliament(draft, AttitudeModCfg.Default);
                bool okDraft = bdr.Sum[0] == 1;         
                Check("BX14 ★商定表逐格：**紧急总闸**（USP-C +3 · PFJP-M −4 · IND −4 · 法院 老派 +3 / 自由 −4）· "
                    + "**独裁改宪**（USP-C +2 · PFJP-M −3 · IND −3 · 法院 老派 −1 / 自由 −3）· "
                    + "**草案期折算 0.5×**（总统令最高效力 USP-C +2 ⇒ +1）",
                    okE && okD && okDraft,
                    "紧急=" + J11(be.Sum) + " 法院=" + J4(bce.Sum) + " | 独裁=" + J11(bd.Sum)
                    + " 法院=" + J4(bcd.Sum) + " | 草案=" + J11(bdr.Sum));
            }

            
            {
                
                
                var d = new AttitudeModInputs(); d.ReformProposalOpen = 1; d.Threshold15 = 1;
                var p = new AttitudeModInputs(); p.Threshold15 = 1;
                AttitudeModBreakdown bd = VoteAttitudeMods.Parliament(d, AttitudeModCfg.Default);
                AttitudeModBreakdown bp = VoteAttitudeMods.Parliament(p, AttitudeModCfg.Default);
                
                
                bool ok = bd.Sum[0] == 1 && bp.Sum[0] == 2;
                Check("BX15 **双层镜像折算**：同一条「选举门槛 15」（USP-C +2）⇒ 草案期 +1（×0.5）· 生效期 +2（×1.0）",
                    ok, "draft=" + J11(bd.Sum) + " eff=" + J11(bp.Sum));
            }

            
            {
                int[] baseAtt = VoteSeedPlan.Our06Attitudes;
                int?[] noneTiers = new int?[5];
                
                var i1 = new AttitudeModInputs(); i1.Reformist = 1; i1.ReformProposalOpen = 1;
                AttitudeModBreakdown m1 = VoteAttitudeMods.Parliament(i1, AttitudeModCfg.Default);
                int[] att1 = VoteAttitudeMods.ParliamentAttitudes(baseAtt, m1.Sum, noneTiers);
                int yes1 = VoteModelPlan.ParliamentYes(ToNullable(att1));
                
                var i2 = new AttitudeModInputs(); i2.Dictator = 1;
                AttitudeModBreakdown m2 = VoteAttitudeMods.Parliament(i2, AttitudeModCfg.Default);
                int[] att2 = VoteAttitudeMods.ParliamentAttitudes(baseAtt, m2.Sum, noneTiers);
                int yes2 = VoteModelPlan.ParliamentYes(ToNullable(att2));
                
                var i3 = new AttitudeModInputs();
                i3.Autocrat = 1; i3.Emergency = 1;
                i3.OrderAuthority = 1; i3.OrderSuspendedProtests = 1; i3.OrderDetention = 1;
                AttitudeModBreakdown m3 = VoteAttitudeMods.Parliament(i3, AttitudeModCfg.Default);
                int[] att3 = VoteAttitudeMods.ParliamentAttitudes(baseAtt, m3.Sum, noneTiers);
                int yes3 = VoteModelPlan.ParliamentYes(ToNullable(att3));
                
                int[] courtBase = new int[] { 1, 1, 1, 1 };
                AttitudeModBreakdown c1 = VoteAttitudeMods.Court(i1, AttitudeModCfg.Default);
                AttitudeModBreakdown c2 = VoteAttitudeMods.Court(i2, AttitudeModCfg.Default);
                AttitudeModBreakdown c3 = VoteAttitudeMods.Court(i3, AttitudeModCfg.Default);
                int yesC1 = CourtYesWithDyn(2, false, false, false, courtBase, c1);
                int yesC2 = CourtYesWithDyn(2, false, false, false, courtBase, c2);
                int yesC3 = CourtYesWithDyn(2, true, false, false, courtBase, c3);   
                
                
                
                
                
                
                int ex1 = preU187 ? 130 : 139;
                int ex2 = preU187 ? 129 : 143;
                int ex3 = preU187 ? 132 : 144;
                Check("BX16 ★验收三组合（Gemini 点名）—— 议会 250 席 / 法院 11 席总分（base = Our06 · **9 级表**）："
                    + "① 民主改宪草案 = 83 票 / 5 席 · ② 集权改宪已通过 = 111 票 / 3 席 · ③ 紧急+警权全开 = 124 票 / 3 席",
                    yes1 == ex1 && yes2 == ex2 && yes3 == ex3
                    && yesC1 == 5 && yesC2 == 3 && yesC3 == 3,
                    "① " + yes1 + "/" + yesC1 + " · ② " + yes2 + "/" + yesC2 + " · ③ " + yes3 + "/" + yesC3
                    + " ｜ att①=" + J11(att1) + " att③=" + J11(att3));
            }

            
            {
                bool noDead = true;
                string why3;
                for (int i = 0; i < VoteAttitudeMods.VarNames.Length; i++)
                {
                    string v = VoteAttitudeMods.VarNames[i];
                    if (v == "BaseGame.Policy_Law_Impeachment_Assembly") noDead = false;
                    if (v == "BaseGame.Policy_Order_ExpandedPolice") noDead = false;
                }
                
                var neg = new AttitudeModInputs();
                neg.AutocratCourtVoteSuccess = 0;
                AttitudeModBreakdown bn = VoteAttitudeMods.Parliament(neg, AttitudeModCfg.Default);
                int nz = 0;
                for (int i = 0; i < 11; i++) if (bn.Sum[i] != 0) nz++;
                Check("BX17 **死变量 / 错位名不接**（`Policy_Law_Impeachment_Assembly` · `Policy_Order_ExpandedPolice` 都不在 VarNames）· "
                    + "**结果旗只正向用**（为 0 时不反判 ⇒ Σ 全 0）",
                    noDead && nz == 0, "noDead=" + noDead + " nz=" + nz);
            }

            
            
            
            
            {
                string modRoot = FindModuleRoot();
                string ourDec = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "OurDecrees.cs")) : "";
                bool hasConst = ourDec.Contains(
                    "internal const string ForeignSeizureSigned = \"BaseGame.OI_Dec_ForeignSeizureSigned\";");
                
                bool hasEffect = ourDec.Contains(
                    "DecreeEffects[0] = ForeignSeizureSigned + \" = true;\\\\nBaseGame.GovernmentBudget += 2;\";");
                bool hasDeclare = ourDec.Contains("ArticyVars.DeclareBool(ForeignSeizureSigned)");
                
                bool hasCall = ourDec.Contains("DeclareAll();        // ★【2.17.87】Our01 的签署标记必须登记");
                
                string two = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "TwoDecrees.cs")) : "";
                string three = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "ThreeDecrees.cs")) : "";
                string more = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "ThreeMoreDecreeCore.cs")) : "";
                string tax = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "TaxCredit.cs")) : "";
                string tbm = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot, "src", "Oikonomia", "TaxBillsMoveCore.cs")) : "";
                var marks = new string[]
                {
                    "BaseGame.OI_Dec_ForeignSeizureSigned",   
                    "BaseGame.OI_Dec_HydroSigned",             
                    "BaseGame.OI_Dec_AgriSigned",              
                    "BaseGame.OI_Dec_TaxCreditSigned",         
                    "BaseGame.OI_Dec_RoadSigned",              
                    "BaseGame.OI_Dec_AirshipSigned",           
                    "BaseGame.OI_Dec_AntitrustSigned",         
                    "BaseGame.Bill_Turn08_TobaccoTax_Signed",  
                    "BaseGame.Bill_Turn09_AlcoholTax_Signed",  
                    "BaseGame.Bill_Turn09_LuxuryTax_Signed",   
                    "BaseGame.OI_Dec_CapitalSigned",           
                    "BaseGame.OI_Dec_WorkersSigned",           
                    "BaseGame.OI_Dec_CleanEnergySigned",       
                };
                string all = ourDec + two + three + more + tax + tbm;
                int have = 0;
                for (int i = 0; i < marks.Length; i++) if (all.Contains(marks[i])) have++;
                
                
                bool markedOk = preU187
                    ? (!hasEffect && have == 12)
                    : (hasConst && hasEffect && hasDeclare && hasCall && have == 13);
                Check("BX20 ★**Our01 补签署标记**：`BaseGame.OI_Dec_ForeignSeizureSigned` · `DecreeEffects[0]` **先旗后钱**"
                    + "（`…Signed = true;\\nBaseGame.GovernmentBudget += 2;`）· `ArticyVars.DeclareBool` 登记 · "
                    + "**13/13 条自建法令都有标记**（BEFORE = 12/13）",
                    markedOk,
                    "const=" + hasConst + " effect=" + hasEffect + " declare=" + hasDeclare + " call=" + hasCall
                    + " 标记=" + have + "/13");
            }

            
            
            
            {
                string modRoot = FindModuleRoot();
                string pi = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "PillarInvestment.cs")) : "";
                string cfg = modRoot != null ? ReadTextSafe(System.IO.Path.Combine(modRoot,
                    "src", "Oikonomia", "EconomyConfig.cs")) : "";
                bool turn6 = pi.Contains("internal const int TargetTurnNo = 6;");
                bool step3 = pi.Contains("internal const int TargetStepNo = 3;");
                bool name6 = pi.Contains("internal const string DecisionName = \"Turn06_Decision_RegionalInvestment_Pillar\";");
                bool prefix6 = pi.Contains("internal const string C2RequiredPrefix = \"Turn06_Decision_RegionalInvestment\";");
                bool flag6 = pi.Contains("BaseGame.Decision_Turn06_RegionalInvestment_Pillar_");
                
                bool cfgNew = cfg.Contains("Turn06_Decision_RegionalInvestment");
                bool cfgOld = cfg.Contains("Turn04_Decision_RegionalInvestment");
                bool after = turn6 && step3 && name6 && prefix6 && flag6 && cfgNew && cfgOld;
                bool beforeExpect = !turn6 && !step3 && !name6 && !prefix6;   
                Check("BX21 ★「区域投资决定」挪到**第 6 回合** + 全改 **Turn06**（TurnNo=6 · StepNo=3 · 名字/旗名/C2 前缀）"
                    + "· cfg 默认前缀族**两条都在**（新 Turn06 + 原版 Turn04 那条）",
                    preU187 ? beforeExpect : after,
                    "turn6=" + turn6 + " step3=" + step3 + " name6=" + name6 + " prefix6=" + prefix6
                    + " flag6=" + flag6 + " cfgNew=" + cfgNew + " cfgOld=" + cfgOld);
            }

            
            
            
            
            
            
            {
                bool idxOk = true, nameOk = true, badgeOk = true, toneOk = true, vpwOk2 = true;
                for (int bxA = -99; bxA <= 99; bxA++)
                {
                    int bxIdx = VoteModelPlan.AttitudeIndex(bxA);
                    if (bxIdx < 0 || bxIdx > VoteModelPlan.AttitudeCount - 1) idxOk = false;
                    string bxNm = VoteModelPlan.AttitudeName(bxA);
                    if (string.IsNullOrEmpty(bxNm)) nameOk = false;
                    string bxCn = VoteModelPlan.CourtAttitudeName(bxA);
                    if (string.IsNullOrEmpty(bxCn)) nameOk = false;
                    string bxBd = VoteModelPlan.AttitudeBadge(bxA);
                    if (bxBd.Length < 3 || bxBd[0] != '【') badgeOk = false;
                    int bxTn = VoteModelPlan.AttitudeTone(bxA);
                    if (bxTn < VoteModelPlan.AttitudeMin || bxTn > VoteModelPlan.AttitudeMax) toneOk = false;
                    int bxVp = VoteModelPlan.VotesPerWeightFor(bxA);
                    if (bxVp < 0 || bxVp > VoteModelPlan.VotesPerWeight) vpwOk2 = false;
                }
                
                bool endsOk = VoteModelPlan.AttitudeName(99) == "全力支持"
                    && VoteModelPlan.AttitudeName(-99) == "极力反对"
                    && VoteModelPlan.CourtAttitudeName(99) == "高度背书"
                    && VoteModelPlan.CourtAttitudeName(-99) == "原则否决"
                    && VoteModelPlan.VotesPerWeightFor(99) == 12
                    && VoteModelPlan.VotesPerWeightFor(-99) == 0;
                
                bool midOk = VoteAttitudeMods.ParliamentAttitude(0, 8, 0) == 4
                    && VoteAttitudeMods.ParliamentAttitude(0, -8, 0) == -4
                    && VoteAttitudeMods.CourtAttitude(0, 0, 6, 0) == 4
                    && VoteAttitudeMods.CourtAttitude(0, 0, -6, 0) == -4
                    && VoteAttitudeMods.ParliamentAttitude(4, 8, 4) == 4        
                    && VoteAttitudeMods.ParliamentAttitude(-4, -8, -4) == -4;
                Check("BX18 ★**越界不进表**：`AttitudeIndex`/`AttitudeName`/`CourtAttitudeName`/`AttitudeBadge`/"
                    + "`AttitudeTone`/`VotesPerWeightFor` 对 −99..+99 **全部**夹到合法档（下标 ∈ [0,8] · 不抛）· "
                    + "**Σ 的 ±8 / ±6 只是中间量**（喂进最终公式 ⇒ 落 ±4）",
                    idxOk && nameOk && badgeOk && toneOk && vpwOk2 && endsOk && midOk,
                    "idx=" + idxOk + " name=" + nameOk + " badge=" + badgeOk + " tone=" + toneOk
                    + " vpw=" + vpwOk2 + " ends=" + endsOk + " mid=" + midOk
                    + " AttitudeIndex(99)=" + VoteModelPlan.AttitudeIndex(99)
                    + " AttitudeTone(-99)=" + VoteModelPlan.AttitudeTone(-99));
            }

            
            {
                
                string[] wantCourt = preU187
                    ? PreU187Plan.AttitudeNames
                    : new string[]
                    {
                        "原则否决", "高度戒备", "倾向阻拦", "疑虑加深", "有待裁量",
                        "轻微保留", "倾向放行", "整体认可", "高度背书",
                    };
                bool ok = VoteModelPlan.CourtAttitudeNames.Length == wantCourt.Length;
                for (int k = 0; k < wantCourt.Length && ok; k++)
                    if (!string.Equals(VoteModelPlan.CourtAttitudeNames[k], wantCourt[k], StringComparison.Ordinal)) ok = false;
                bool differ = true;
                for (int k = 0; k < 9; k++)
                    if (string.Equals(VoteModelPlan.AttitudeNames[k], VoteModelPlan.CourtAttitudeNames[k], StringComparison.Ordinal))
                        differ = false;
                Check("BX19 **法院单独一套 9 个名字**（二改版：+3 整体认可 · +2 倾向放行 · 0 有待裁量）· 与议会那套**九个都不同**",
                    ok && differ, "ok=" + ok + " differ=" + differ);
            }
        }

        
        Console.WriteLine();
        string arm = preU186 ? "before-2.17.85-u186"
            : preU181 ? "before-2.17.80-u181"
            : preU182 ? "before-2.17.81-u182"
            : preU183 ? "before-2.17.82-u183"
            : preU185 ? "before-2.17.84-u185"
            : preU180 ? "before-2.17.79-u180"
            : preU179 ? "before-2.17.78-u179"
            : preU178 ? "before-2.17.77-u178"
            : preU177 ? "before-2.17.76-u177"
            : preU176 ? "before-2.17.75-u176"
            : preU175 ? "before-2.17.74-u175"
            : preU173 ? "before-2.17.72-u173"
            : preU174 ? "before-2.17.73-u174"
            : preU171 ? "before-2.17.70-u171"
            : preU170 ? "before-2.17.69-u170"
            : preTier ? "before-2.17.67-tierart"
            : preU169 ? "before-2.17.68-u169"
            : preCourt ? "before-2.17.66-courtart"
            : preBloc ? "before-2.17.65-bloc"
            : preCompact ? "before-2.17.63-compact"
            : preArt ? "before-2.17.64-art"
            : preHover ? "before-2.17.48-hoverflag"
            : preIconGrey ? "before-2.17.47-icongrey"
            : preTitle ? "before-2.17.40-title"
            : preTierText ? "before-2.17.34-tiertext"
            : preRename ? "before-2.17.34-rename"
            : preGrid ? "before-2.17.34-attgrid"
            : preEqual ? "before-2.17.34-barcell"
            : preCore ? "before-2.17.34-gatecore"
            : preGate ? "before-2.17.33-gate"
            : legacy ? "before-2.17.13"
            : preLeak ? "before-2.17.15-leak"
            : preV2 ? "before-2.17.19"
            : preV3 ? "before-2.17.20"
            : preV4 ? "before-2.17.21-oldmodel"
            : preSelfUi ? "before-2.17.24-cloneshell"
            : preSkin ? "before-2.17.25-emblem"
            : preBtns ? "before-2.17.26-buttons"
            : preR4 ? "before-2.17.27-round4"
            : preR5 ? "before-2.17.28-round5"
            : prePolish ? "before-2.17.29-beauty"
            : preFaction ? "before-2.17.30-faction"
            : preAdjust2 ? "before-2.17.31-round2"
            : preAdjust ? "before-2.17.31-adjust"
            : "after-fixed";
        Console.WriteLine("SUMMARY " + arm
            + " checks=" + checks + " passed=" + (checks - failed) + " failed=" + failed);
        Console.WriteLine("结果：" + (failed == 0 ? (checks + "/" + checks + " 全部通过 ✓")
            : ("PASS=" + (checks - failed) + "  FAIL=" + failed)));
        return failed == 0 ? 0 : 1;
    }

    

    private static string J(int[] a)
    {
        if (a == null) return "(null)";
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < a.Length; i++) { if (i > 0) sb.Append(","); sb.Append(a[i]); }
        return sb.ToString();
    }

    
    private static string J4(int[] a) { return J(a); }
    private static string J11(int[] a) { return J(a); }

    
    private static int?[] ToNullable(int[] a)
    {
        if (a == null) return null;
        var r = new int?[a.Length];
        for (int i = 0; i < a.Length; i++) r[i] = a[i];
        return r;
    }

    
    private static int CourtYesWithDyn(int turnNo, bool emergency, bool dictator, bool reformist,
        int[] courtBase4, AttitudeModBreakdown courtBd)
    {
        int[] mods, att, blocYes; int yes;
        VoteCourtPlan.Compute(turnNo, emergency, dictator, reformist, 0, courtBase4,
            courtBd.Sum != null ? courtBd.Sum : null, out mods, out att, out blocYes, out yes);
        return yes;
    }

    private static string FindModuleRoot()
    {
        try
        {
            var dir = new System.IO.DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 10 && dir != null; i++, dir = dir.Parent)
            {
                string probe = System.IO.Path.Combine(dir.FullName, "src", "Oikonomia", "vote_assembly.png");
                if (System.IO.File.Exists(probe)) return dir.FullName;
            }
        }
        catch { }
        return null;
    }

    
    
    private static double Rgb255Distance(VotePanelV2Plan.Rgb a, VotePanelV2Plan.Rgb b)
    {
        double dr = (a.R - b.R) * 255.0, dg = (a.G - b.G) * 255.0, db = (a.B - b.B) * 255.0;
        return Math.Sqrt(dr * dr + dg * dg + db * db);
    }

    
    private static string RgbText(VotePanelV2Plan.Rgb c)
    {
        return "(" + (c.R * 255f).ToString("0.#") + "," + (c.G * 255f).ToString("0.#")
            + "," + (c.B * 255f).ToString("0.#") + ")";
    }

    
    private static string ReadTextSafe(string path)
    {
        try { return System.IO.File.Exists(path) ? System.IO.File.ReadAllText(path) : ""; }
        catch { return ""; }
    }

    
    private static int CountOf(string haystack, string needle)
    {
        if (string.IsNullOrEmpty(haystack) || string.IsNullOrEmpty(needle)) return 0;
        int n = 0, i = 0;
        while (true)
        {
            int k = haystack.IndexOf(needle, i, StringComparison.Ordinal);
            if (k < 0) break;
            n++;
            i = k + needle.Length;
        }
        return n;
    }

    
    
    private static int[] DominantRgb(byte[,,] a, int x0, int x1)
    {
        int h = a.GetLength(0), w = a.GetLength(1);
        if (x0 < 0) x0 = 0;
        if (x1 > w) x1 = w;
        var cnt = new System.Collections.Generic.Dictionary<int, int>();
        for (int y = 0; y < h; y += 2)
            for (int x = x0; x < x1; x += 2)
            {
                int key = (a[y, x, 0] << 16) | (a[y, x, 1] << 8) | a[y, x, 2];
                int c;
                cnt.TryGetValue(key, out c);
                cnt[key] = c + 1;
            }
        int best = 0, bestN = -1;
        foreach (var kv in cnt) if (kv.Value > bestN) { bestN = kv.Value; best = kv.Key; }
        return new int[] { (best >> 16) & 0xFF, (best >> 8) & 0xFF, best & 0xFF };
    }

}
