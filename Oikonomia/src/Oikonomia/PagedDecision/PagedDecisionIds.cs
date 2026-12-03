





















using System;
using Suzerain.Shared;

namespace Oikonomia.PagedDecision
{
    


    internal static class PagedDecisionIds
    {
        
        internal const string PanelHigh = PagedDecisionContract.ChosenHigh;

        
        internal const string PageHigh = PagedDecisionContract.ChosenHigh;

        
        internal static string ForPanel(string nameInDatabase)
        {
            return Compose(PanelHigh, EntityIds.For("pagedpanel", nameInDatabase, 0), nameInDatabase, "pagedpanel");
        }

        
        internal static string ForPage(string nameInDatabase)
        {
            return Compose(PageHigh, EntityIds.For("pagedpage", nameInDatabase, 0), nameInDatabase, "pagedpage");
        }

        
        internal static string ForOption(string nameInDatabase)
        {
            return Compose(PageHigh, EntityIds.For("pagedoption", nameInDatabase, 0), nameInDatabase, "pagedoption");
        }

        


        private static string Compose(string high, string sharedId, string nameInDatabase, string kindForLog)
        {
            
            if (!DecisionContract.IsValidId(sharedId))
            {
                throw new InvalidOperationException(
                    "PagedDecisionIds[" + kindForLog + "/" + (nameInDatabase ?? "?") + "]: EntityIds.For 返回了非 18 位 "
                    + "hex 的 Id '" + (sharedId ?? "(null)") + "' —— 共享层契约被破坏，拒绝生成。");
            }

            var low8 = sharedId.Substring(10);           
            var id = high + low8;

            if (!DecisionContract.IsValidId(id))
            {
                throw new InvalidOperationException(
                    "PagedDecisionIds[" + kindForLog + "/" + (nameInDatabase ?? "?") + "]: 合成后的 Id '" + id
                    + "' 不满足 ID1（^0x[0-9A-Fa-f]{16}$）。");
            }
            if (!PagedDecisionContract.HasObservedPrefix(id, isPageTable: kindForLog == "pagedpage"))
            {
                throw new InvalidOperationException(
                    "PagedDecisionIds[" + kindForLog + "/" + (nameInDatabase ?? "?") + "]: 高 8 位 '" + high
                    + "' 不在该表的实测白名单内（ID3）。");
            }
            if (DecisionContract.ContainsModMarker(id))
            {
                throw new InvalidOperationException(
                    "PagedDecisionIds[" + kindForLog + "/" + (nameInDatabase ?? "?") + "]: Id 含 MOD 标记（ID2）。");
            }
            return id;
        }
    }
}
