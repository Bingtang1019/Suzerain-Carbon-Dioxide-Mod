using System;
using System.Collections.Generic;
using Oikonomia;

namespace VotePanelTest
{
    
























    internal static class MirrorSequence
    {
        internal sealed class Card
        {
            internal bool Judge;      
            internal bool InMirror;   
            internal bool Alive;      
        }

        internal sealed class Snapshot
        {
            internal int[] MirrorCounts;   
            internal int[] MovedCounts;    
            internal int[] LedgerCounts;   
        }

        





        internal static Snapshot Run(
            int opens,
            Func<int, bool> isJudgeCard,
            Func<VotePanelPlan.ApprovalCardState[], VotePanelPlan.MirrorPassPlan> planner,
            out int repeatMirror, out int repeatLedger, out int repeatMoved)
        {
            var ledger = new List<Card>();
            var mirrorCounts = new List<int>();
            var movedCounts = new List<int>();
            var ledgerCounts = new List<int>();
            int cardCount = VoteUiData.Cards.Length;

            for (int round = 0; round < opens; round++)
            {
                
                ledger.RemoveAll(c => c.Alive && !c.InMirror);

                
                for (int i = 0; i < cardCount; i++)
                    ledger.Add(new Card { Judge = isJudgeCard(i), InMirror = false, Alive = true });

                int moved = PostProcess(ledger, planner);

                int mirror = 0;
                for (int i = 0; i < ledger.Count; i++) if (ledger[i].Alive && ledger[i].InMirror) mirror++;
                mirrorCounts.Add(mirror);
                movedCounts.Add(moved);
                ledgerCounts.Add(ledger.Count);
            }

            
            repeatMoved = PostProcess(ledger, planner);
            repeatMirror = 0;
            for (int i = 0; i < ledger.Count; i++) if (ledger[i].Alive && ledger[i].InMirror) repeatMirror++;
            repeatLedger = ledger.Count;

            return new Snapshot
            {
                MirrorCounts = mirrorCounts.ToArray(),
                MovedCounts = movedCounts.ToArray(),
                LedgerCounts = ledgerCounts.ToArray()
            };
        }

        
        private static int PostProcess(
            List<Card> ledger,
            Func<VotePanelPlan.ApprovalCardState[], VotePanelPlan.MirrorPassPlan> planner)
        {
            var snap = ledger.ToArray();
            var probes = new VotePanelPlan.ApprovalCardState[snap.Length];
            for (int i = 0; i < snap.Length; i++)
            {
                probes[i].Alive = snap[i].Alive;
                probes[i].Judge = snap[i].Judge;
                probes[i].InMirror = snap[i].InMirror;
            }

            var plan = planner(probes);

            
            for (int k = 0; k < plan.Evict.Length; k++)
            {
                int i = plan.Evict[k];
                if (i < 0 || i >= snap.Length) continue;
                snap[i].Alive = false;
            }
            ledger.RemoveAll(c => !c.Alive);

            
            int moved = 0;
            for (int k = 0; k < plan.Move.Length; k++)
            {
                int i = plan.Move[k];
                if (i < 0 || i >= snap.Length) continue;
                if (!snap[i].Alive) continue;
                if (snap[i].InMirror) { moved++; continue; }   
                snap[i].InMirror = true;
                moved++;
            }
            return moved;
        }
    }
}
