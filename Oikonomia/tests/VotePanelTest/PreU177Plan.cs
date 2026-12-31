using System;

namespace Oikonomia
{
    

























    internal static class PreU177Plan
    {
        
        
        
        
        internal static VotePanelV2Plan.Box AmendSlot()
        {
            return new VotePanelV2Plan.Box(VotePanelSelfPlan.PartyRowX1,
                VotePanelSelfPlan.ColumnBottomLineY - VotePanelSelfPlan.AmendSlotH,
                VotePanelSelfPlan.PartyRowX2, VotePanelSelfPlan.ColumnBottomLineY);
        }
        
        internal static float AmendSlotBottomGap { get { return 0f; } }
        
        internal static float AmendSlotTopGapActual { get { return 40.652f; } }

        
        
        
        
        
        
        internal static VotePanelSelfPlan.CourtHoverPair CellEnter(
            VotePanelSelfPlan.CourtHoverPair s, int bloc)
        {
            VotePanelSelfPlan.CourtHoverPair n = s;
            n.CellHoverBloc = bloc;
            n.DealHoverBloc = -1;      
            return n;
        }
        
        internal static VotePanelSelfPlan.CourtHoverPair CellExit(
            VotePanelSelfPlan.CourtHoverPair s, int bloc)
        {
            VotePanelSelfPlan.CourtHoverPair n = s;
            if (n.CellHoverBloc == bloc) n.CellHoverBloc = -1;
            return n;
        }
        

        internal static VotePanelSelfPlan.CourtHoverPair DealEnter(
            VotePanelSelfPlan.CourtHoverPair s, int bloc)
        {
            VotePanelSelfPlan.CourtHoverPair n = s;
            n.CellHoverBloc = bloc;
            n.DealHoverBloc = -1;      
            return n;
        }
        
        internal static VotePanelSelfPlan.CourtHoverPair DealExit(
            VotePanelSelfPlan.CourtHoverPair s, int bloc)
        {
            VotePanelSelfPlan.CourtHoverPair n = s;
            if (n.CellHoverBloc == bloc) n.CellHoverBloc = -1;
            return n;
        }
        

        internal static VotePanelSelfPlan.CourtDealState DealStateForHover(int i, int cellHoverBloc,
            int dealHoverBloc, bool enabled)
        {
            return VotePanelSelfPlan.CourtDealStateFor(enabled, cellHoverBloc == i);
        }
        

        internal static bool RingOn(VotePanelSelfPlan.CourtHoverPair s, int i)
        {
            return i == s.CellHoverBloc;
        }
        
        internal static bool DealHoverKeepsCellHover(int bloc)
        {
            return true;
        }
    }
}
