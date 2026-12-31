using System;
using BepInEx.Logging;

namespace Oikonomia
{
    













    internal static class VoteTally
    {
        private static ManualLogSource _log;

        
        internal static void Install(ManualLogSource log)
        {
            _log = log;
            try
            {
                var errs = VoteUiData.SelfCheck();
                
                errs.AddRange(VoteModelPlan.SelfCheck());
                errs.AddRange(VotePanelV2Plan.SelfCheck());
                errs.AddRange(VoteBribePlan.SelfCheck());
                
                errs.AddRange(VoteFactionPlan.SelfCheck());
                
                
                
                
                
                errs.AddRange(VotePanelSelfPlan.SelfCheck());
                errs.AddRange(VoteCourtPlan.SelfCheck());
                errs.AddRange(VoteAttitudeMods.SelfCheck());
                errs.AddRange(VoteVisualPolish.SelfCheck());
                errs.AddRange(VoteHoverPlan.SelfCheck());
                errs.AddRange(VoteFlagPlan.SelfCheck());
                
                errs.AddRange(VoteSeedPlan.SelfCheck());
                
                errs.AddRange(VoteGatePlan.SelfCheck());
                
                errs.AddRange(VoteGateCorePlan.SelfCheck());
                
                errs.AddRange(VoteTierTextPlan.SelfCheck());
                
                
                errs.AddRange(OurDecreeNamePlan.SelfCheck());
                
                
                
                
                errs.AddRange(VoteArtPlan.SelfCheck());
                
                
                
                errs.AddRange(VoteBlocArtPlan.SelfCheck());
                
                
                
                
                
                
                
                errs.AddRange(VoteArt2Plan.SelfCheck());
                
                
                
                errs.AddRange(VoteBarHoverPlan.SelfCheck());
                
                
                
                errs.AddRange(VoteSceneBandPlan.SelfCheck());
                
                
                
                
                
                {
                    string porErr = VotePortraitPlan.SelfCheck();
                    if (!string.IsNullOrEmpty(porErr)) errs.Add("[portrait] " + porErr);
                }
                if (errs.Count == 0)
                    _log.LogInfo("[OI][vote] 自检通过：cells=" + VoteUiData.Cells.Length
                        + " 权重合计=" + VoteUiData.WeightSum() + "（门槛 " + VoteUiData.PassThreshold + "）"
                        + " 卡=" + VoteUiData.Cards.Length + "（代表 " + VoteUiData.RepCardCount
                        + " + 法官 " + VoteUiData.JudgeCardCount + "）"
                        + " 代表卡权重=" + VoteUiData.CardWeightSum()
                        + " 法院=" + VoteUiData.CourtSeats + " 席 / 门槛 " + VoteUiData.CourtThreshold
                        + " ｜★新模型：议会 " + VoteModelPlan.ParliamentSeats + " 席 / 门槛 "
                        + VoteModelPlan.ParliamentThreshold + " / 1 权重（非 IND）=" + VoteModelPlan.VotesPerWeight
                        + " 票 · IND=" + VoteModelPlan.IndVotesPerWeight + " 票 / 上限 " + VoteModelPlan.MaxAttainable
                        + " 态度[−4..+4]=" + VoteModelPlan.VotesPerWeightFor(-4) + ","
                        + VoteModelPlan.VotesPerWeightFor(-3) + "," + VoteModelPlan.VotesPerWeightFor(-2) + ","
                        + VoteModelPlan.VotesPerWeightFor(-1) + "," + VoteModelPlan.VotesPerWeightFor(0) + ","
                        + VoteModelPlan.VotesPerWeightFor(1) + "," + VoteModelPlan.VotesPerWeightFor(2) + ","
                        + VoteModelPlan.VotesPerWeightFor(3) + "," + VoteModelPlan.VotesPerWeightFor(4)
                        + " IND表=" + VoteModelPlan.IndVotesPerWeightByAttitude[4] + ","
                        + VoteModelPlan.IndVotesPerWeightByAttitude[5] + ","
                        + VoteModelPlan.IndVotesPerWeightByAttitude[6] + ","
                        + VoteModelPlan.IndVotesPerWeightByAttitude[7] + ","
                        + VoteModelPlan.IndVotesPerWeightByAttitude[8]
                        + " ｜法院 4 仓=" + VoteModelPlan.CourtBloc4Seats[0] + "/" + VoteModelPlan.CourtBloc4Seats[1]
                        + "/" + VoteModelPlan.CourtBloc4Seats[2] + "/" + VoteModelPlan.CourtBloc4Seats[3]
                        + " ｜v2 三栏 画布=" + VotePanelV2Plan.DesignW + "x" + VotePanelV2Plan.DesignH);
                else
                    _log.LogError("[OI][vote] ✘ 自检不合格：" + string.Join("；", errs.ToArray()));
            }
            catch (Exception e)
            {
                _log.LogError("[OI][vote] Install 异常：" + e.GetType().Name + ": " + e.Message);
            }
        }
    }
}
