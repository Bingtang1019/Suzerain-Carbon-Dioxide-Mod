































using System;
using System.Collections.Generic;
using Suzerain.Shared;

namespace Oikonomia.PagedDecision
{
    


    internal static class PagedDecisionContract
    {
        
        
        

        



        internal static readonly string[] PanelEntryKeys =
        {
            "Id", "Path", "IsWIP", "Notes", "NameInDatabase",
            "AppBundleProperties", "PagedDecisionPanelProperties"
        };

        



        internal static readonly string[] PanelPropsKeys =
        {
            "Pages", "Title", "Description",
            "PanelBarMax", "PanelBarMin", "PanelBarText", "PanelBarVariable",
            "PanelCounterText", "PanelCounterVariable",
            "PreventFinishOnNoChange", "PagedDecisionPanelOnFinish", "ConversationOnFinish"
        };

        



        internal static readonly string[] PageEntryKeys =
        {
            "Id", "Path", "IsWIP", "Notes", "NameInDatabase",
            "AppBundleProperties", "CarouselChoicePageProperties"
        };

        
        internal static readonly string[] PagePropsKeys = { "Title", "Options", "ImagePath" };

        
        internal static readonly string[] AppBundleKeys = { "StoryPacks" };

        internal const int PanelEntryKeyCount = 7;
        internal const int PanelPropsKeyCount = 12;
        internal const int PageEntryKeyCount = 7;
        internal const int PagePropsKeyCount = 3;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal static readonly string[] ObservedPanelPrefixes =
        {
            "0x01000052",   
            "0x01000067",   
            "0x01000051",   
            "0x0100006A",   
            "0x0100005D",   
            "0x0100009A",   
            "0x0100008E",   
            "0x01000065"    
        };

        



        internal static readonly string[] ObservedPagePrefixes =
        {
            "0x010000C5",   
            "0x01000067",   
            "0x0100006A",   
            "0x010000C7",   
            "0x0100008E",   
            "0x0100005D"    
        };

        



        internal const string ChosenHigh = "0x01000067";

        
        internal static bool HasObservedPrefix(string id, bool isPageTable)
        {
            if (!DecisionContract.IsValidId(id)) return false;
            var high = id.Substring(0, 10);   
            var list = isPageTable ? ObservedPagePrefixes : ObservedPanelPrefixes;
            for (int i = 0; i < list.Length; i++)
            {
                if (string.Equals(list[i], high, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        
        
        

        
        internal static readonly string[] ObservedStoryPacks =
        {
            StoryPackPolicy.MainPack, StoryPackPolicy.RiziaPack
        };

        



        internal const int PanelBarMinValue = -10;
        internal const int PanelBarMaxValue = 10;

        
        internal static readonly int[] ObservedPageCounts = { 1, 2, 3, 4, 5, 8, 9, 14 };

        
        internal static readonly int[] ObservedOptionCounts = { 2, 3, 4, 5 };

        
        
        

        
        internal const string PanelMarker = "OI_PagedPanel_";

        
        internal const string PageMarker = "OI_PagedPage_";

        



        internal const string ForbiddenSubstringEconomyIndicator = "Calculation_Economy_Indicator";

        
        internal static readonly string[] ForbiddenNamePrefixes = { "_War_", "OP_Tutorial_", "WIP_", "MOD_" };

        



        internal static bool MarkersAreDisjoint()
        {
            return PanelMarker.IndexOf(PageMarker, StringComparison.Ordinal) < 0
                && PageMarker.IndexOf(PanelMarker, StringComparison.Ordinal) < 0
                && !string.Equals(PanelMarker, PageMarker, StringComparison.Ordinal);
        }

        




        internal static List<string> CheckName(string nameInDatabase, string expectedMarker,
                                              ICollection<string> existingNames, string tagForLog)
        {
            var errs = new List<string>();
            if (string.IsNullOrEmpty(nameInDatabase))
            {
                errs.Add(tagForLog + ": NameInDatabase 为空 —— 它是唯一的业务键（ShowPagedDecisionsPanel 按名查表）");
                return errs;
            }
            if (!nameInDatabase.StartsWith(expectedMarker, StringComparison.Ordinal))
            {
                errs.Add(tagForLog + ": NameInDatabase 未以 '" + expectedMarker + "' 开头（N1 归属前缀）");
            }
            if (nameInDatabase.IndexOf(ForbiddenSubstringEconomyIndicator, StringComparison.Ordinal) >= 0)
            {
                errs.Add(tagForLog + ": NameInDatabase 含 '" + ForbiddenSubstringEconomyIndicator
                         + "' —— OI 的 Post_EvalData 会按 IndexOf 命中并触发结算（N2）");
            }
            for (int i = 0; i < ForbiddenNamePrefixes.Length; i++)
            {
                if (nameInDatabase.StartsWith(ForbiddenNamePrefixes[i], StringComparison.Ordinal))
                {
                    errs.Add(tagForLog + ": NameInDatabase 以 '" + ForbiddenNamePrefixes[i] + "' 开头（N8）");
                }
            }
            if (nameInDatabase.IndexOf("WIP_", StringComparison.Ordinal) >= 0)
            {
                errs.Add(tagForLog + ": NameInDatabase 含 'WIP_' —— FilterWIPEntities 会滤掉（N8）");
            }
            if (existingNames != null && existingNames.Contains(nameInDatabase))
            {
                errs.Add(tagForLog + ": NameInDatabase 与表内既有名字重复（N6/N7）");
            }
            return errs;
        }

        
        
        

        



        internal static string CheckKeySet(ICollection<string> actual, string[] expected, string tagForLog)
        {
            if (actual == null) return tagForLog + ": 键集为 null";
            if (actual.Count != expected.Length)
            {
                return tagForLog + ": 键数 " + actual.Count + " != 期望 " + expected.Length
                     + "（实得 " + string.Join(",", new List<string>(actual).ToArray()) + "）";
            }
            var set = new HashSet<string>(actual, StringComparer.Ordinal);
            for (int i = 0; i < expected.Length; i++)
            {
                if (!set.Contains(expected[i]))
                    return tagForLog + ": 缺键 '" + expected[i] + "'";
            }
            return "";
        }
    }
}
