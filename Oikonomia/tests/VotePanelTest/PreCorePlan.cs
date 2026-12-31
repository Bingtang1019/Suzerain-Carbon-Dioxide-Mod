using System;
using Oikonomia;

namespace VotePanelTest
{
    












    internal static class PreCorePlan
    {
        
        internal const bool HasCore = false;

        
        internal const bool WritesFalseWhenIncomplete = false;

        



        internal static GateOutcome SyncOld(string decreeName, int?[] att, int? courtYes,
            GateReader reader, GateWriter writer)
        {
            var o = new GateOutcome();
            o.ParliamentThreshold = VoteModelPlan.ParliamentThreshold;
            o.CourtThreshold = VoteUiData.CourtThreshold;
            o.ParliamentYes = VoteGatePlan.UnknownYes;
            o.CourtYes = VoteGatePlan.UnknownYes;
            o.ParliamentBefore = GateReadState.Unknown;
            o.CourtBefore = GateReadState.Unknown;

            if (string.IsNullOrEmpty(decreeName))
            {
                o.Message = "门禁结果｜法令名为空 ⇒ 不动";
                return o;
            }
            if (reader == null || writer == null)
            {
                o.Message = "门禁结果｜读/写回调缺失 ⇒ 不动";
                return o;
            }
            o.Ran = true;

            string passVar = VoteUiData.PassVar(decreeName);
            string courtVar = VoteUiData.CourtVar(decreeName);

            
            if (att != null && att.Length == VoteUiData.CellCount && VoteModelPlan.AllKnown(att))
            {
                o.ParliamentYes = VoteModelPlan.ParliamentYes(att);
                o.ParliamentKnown = true;
                o.ParliamentWant = o.ParliamentYes >= o.ParliamentThreshold;
            }
            if (courtYes.HasValue)
            {
                o.CourtYes = courtYes.Value;
                o.CourtKnown = true;
                o.CourtWant = o.CourtYes >= o.CourtThreshold;
            }

            GateRead pBefore = reader(passVar);
            o.ParliamentBefore = pBefore.State;
            if (o.ParliamentKnown)
            {
                if (pBefore.State == GateReadState.Present && pBefore.Value == o.ParliamentWant.Value)
                {
                    o.ParliamentBack = pBefore.Value;
                }
                else
                {
                    o.ParliamentWrote = writer(passVar, o.ParliamentWant.Value);
                    GateRead back = reader(passVar);
                    o.ParliamentBack = back.State == GateReadState.Present ? (bool?)back.Value : null;
                }
            }
            else
            {
                o.ParliamentBack = pBefore.State == GateReadState.Present ? (bool?)pBefore.Value : null;
            }

            GateRead cBefore = reader(courtVar);
            o.CourtBefore = cBefore.State;
            if (o.CourtKnown)
            {
                if (cBefore.State == GateReadState.Present && cBefore.Value == o.CourtWant.Value)
                {
                    o.CourtBack = cBefore.Value;
                }
                else
                {
                    o.CourtWrote = writer(courtVar, o.CourtWant.Value);
                    GateRead back = reader(courtVar);
                    o.CourtBack = back.State == GateReadState.Present ? (bool?)back.Value : null;
                }
            }
            else
            {
                o.CourtBack = cBefore.State == GateReadState.Present ? (bool?)cBefore.Value : null;
            }

            bool pOk = !o.ParliamentKnown || o.ParliamentBack == o.ParliamentWant;
            bool cOk = !o.CourtKnown || o.CourtBack == o.CourtWant;
            o.Verified = (o.ParliamentKnown || o.CourtKnown) && pOk && cOk;

            o.Message = VoteGatePlan.BuildMessage(decreeName, o);
            return o;
        }
    }
}
