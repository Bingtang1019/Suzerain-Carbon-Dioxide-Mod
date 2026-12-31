using System;
using System.Collections.Generic;
using Oikonomia;



















partial class Program
{
    static void HudStatPickSuite()
    {
        Console.WriteLine("");
        Console.WriteLine("【⑱ 2.18.0-CTP.19 预算 HUD 统计实例的按需捕获（4.0.0 真机时序）】");

        
        True("⑱-1a 预算名 Sordland_HUDStat_GovernmentBudget ⇒ 预算",
            InGameDetailFormat.IsBudgetStatName("Sordland_HUDStat_GovernmentBudget"), "");
        True("⑱-1b 财富名 Sordland_HUDStat_PersonalWealth ⇒ 不是预算",
            !InGameDetailFormat.IsBudgetStatName("Sordland_HUDStat_PersonalWealth"), "");
        True("⑱-1c 里齐亚 Rizia_HUDStat_Budget ⇒ 不是（域边界归 TP）",
            !InGameDetailFormat.IsBudgetStatName("Rizia_HUDStat_Budget"), "");
        True("⑱-1d 空 / null ⇒ 不是预算（绝不乱认）",
            !InGameDetailFormat.IsBudgetStatName("") && !InGameDetailFormat.IsBudgetStatName(null), "");

        
        SameInt("⑱-2a 候选 [财富, 预算] ⇒ 下标 1",
            InGameDetailFormat.PickBudgetStatIndex(
                new List<string> { "Sordland_HUDStat_PersonalWealth", "Sordland_HUDStat_GovernmentBudget" }), 1);
        SameInt("⑱-2b 候选 [预算] ⇒ 下标 0",
            InGameDetailFormat.PickBudgetStatIndex(
                new List<string> { "Sordland_HUDStat_GovernmentBudget" }), 0);
        SameInt("⑱-2c 候选 [财富] ⇒ -1（不许乱指）",
            InGameDetailFormat.PickBudgetStatIndex(
                new List<string> { "Sordland_HUDStat_PersonalWealth" }), -1);
        SameInt("⑱-2d 空列表 / null ⇒ -1",
            InGameDetailFormat.PickBudgetStatIndex(new List<string>())
            + InGameDetailFormat.PickBudgetStatIndex(null), -2);

        
        
        
        
        var sceneNames = new List<string>
        {
            "Sordland_HUDStat_PersonalWealth",
            "Sordland_HUDStat_GovernmentBudget",
        };
        int idx;
        var src = InGameDetailFormat.PickBudgetStat(false, null, sceneNames, out idx);
        True("⑱-3a 4.0.0 时序：缓存无 / 面板无 / 场景有 ⇒ 必须走场景扫描",
            src == InGameDetailFormat.BudgetStatSource.Scene, "实际来源=" + src);
        SameInt("⑱-3b 且认的是场景列表里的预算那台（下标 1）", idx, 1);

        
        var panelHit = new List<string> { "Sordland_HUDStat_GovernmentBudget" };
        var panelSrc = InGameDetailFormat.PickBudgetStat(false, panelHit, sceneNames, out idx);
        True("⑱-4a 面板已命中 ⇒ 走 Panel（不必等场景）",
            panelSrc == InGameDetailFormat.BudgetStatSource.Panel, "实际来源=" + panelSrc);
        SameInt("⑱-4b 面板命中时下标取自**面板列表**（不是场景列表）", idx, 0);

        var cachedSrc = InGameDetailFormat.PickBudgetStat(true, panelHit, sceneNames, out idx);
        True("⑱-4c 缓存可用 ⇒ 直接用缓存（不重扫）",
            cachedSrc == InGameDetailFormat.BudgetStatSource.Cached, "实际来源=" + cachedSrc);
        SameInt("⑱-4d 缓存命中时下标 = -1（没有列表）", idx, -1);

        
        var noneSrc = InGameDetailFormat.PickBudgetStat(false, new List<string>(),
            new List<string> { "Sordland_HUDStat_PersonalWealth" }, out idx);
        True("⑱-5a 三级全不命中 ⇒ None（调用方照旧报 fail-loud）",
            noneSrc == InGameDetailFormat.BudgetStatSource.None, "实际来源=" + noneSrc);
        SameInt("⑱-5b 且下标 = -1", idx, -1);
    }
}
