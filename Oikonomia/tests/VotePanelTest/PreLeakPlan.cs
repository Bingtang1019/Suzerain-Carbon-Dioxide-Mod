using System.Collections.Generic;
using Oikonomia;

namespace VotePanelTest
{
    



















    internal static class PreLeakPlan
    {
        internal static VotePanelPlan.MirrorPassPlan PlanMirrorPass(VotePanelPlan.ApprovalCardState[] cards)
        {
            var move = new List<int>();
            if (cards != null)
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    if (!cards[i].Alive) continue;
                    if (!cards[i].Judge) continue;
                    
                    
                    move.Add(i);
                }
            }
            return new VotePanelPlan.MirrorPassPlan { Evict = new int[0], Move = move.ToArray() };
        }
    }
}
