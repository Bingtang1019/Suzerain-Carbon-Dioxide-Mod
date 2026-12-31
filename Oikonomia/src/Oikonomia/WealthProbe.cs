using System;
using System.Globalization;
using BepInEx.Logging;

namespace Oikonomia
{
    











    internal static class WealthProbe
    {
        private const string FlagPoor = "BaseGame.Prologue_Birthplace_Deyr_Poor";
        private const string FlagMiddle = "BaseGame.Prologue_Birthplace_Holsord_Middle";
        private const string FlagRich = "BaseGame.Prologue_Birthplace_Lachaven_Rich";

        
        private const string R5Key = "BaseGame.Bill_Turn01_CampaignFinance_Signed";
        
        private const string TuskOutKey1 = "BaseGame.Turn07_Detained_WalterTusk";
        private const string TuskOutKey2 = "BaseGame.Turn09_A_Investigation_Oligarchs_Trial_Tusk";
        private const string TuskOutKey3 = "BaseGame.Turn09_A_Investigation_Oligarchs_Kill_Tusk";
        private const string TuskOutKey4 = "BaseGame.Turn09_A_Investigation_Oligarchs_ExtendTuskSentence";
        private const string TuskFled = "BaseGame.Turn07_Fled_WalterTusk";
        private const string KorontiFled = "BaseGame.Turn07_Fled_MarcelKoronti";
        private const string Extradited = "BaseGame.Oligarchs_Extradited";
        private const string KorontiOutKey1 = "BaseGame.Turn07_Detained_MarcelKoronti";
        private const string KorontiOutKey2 = "BaseGame.Turn09_A_MarcelArrested";
        private const string KorontiOutKey3 = "BaseGame.Killed_MarcelKoronti";
        private const string AvenOutKey = "BaseGame.Turn07_Detained_MikailAven";
        private const string R6a = "BaseGameSupport.Journal_Turn02_AcceptedTuskBailBribe";
        private const string R6b = "BaseGameSupport.Journal_Turn02_AcceptedTuskCompanyBribe";
        private const string R7a = "BaseGameSupport.Journal_Turn02_StruckDealWithMarcel";
        private const string R7Killed = "BaseGame.Killed_MarcelKoronti";
        private const string R9Tusk = "BaseGame.Turn07_GrantedShares_WalterTusk";
        private const string R9Marcel = "BaseGame.Turn07_GrantedShares_MarcelKoronti";
        private const string R9Split = "BaseGame.Turn07_GrantedShares_WalterAndMarcelEqually";
        
        
        
        
        private const string R10Key = "BaseGame.Situation_Order_CorruptionTackled";
        
        private const string R11Key = "BaseGameSupport.Journal_Turn05_GusInvestment_Winery";
        private const string R12Key = "BaseGame.Turn05_P_FCAnrica";
        private const string R12Cup = "BaseGameIsolated.FCAnrica_Wins";
        private const string R13Key = "BaseGame.Turn05_P_Underhall";
        private const string R13Second = "BaseGame.Decision_Turn06_2ndCompanyChoice_Underhall";
        


        private const string R16Key = "BaseGame.OI_Dec_AntitrustSigned";
        
        private const string Mega1Highway = "BaseGame.Turn01_InT_Investment_Highway";
        private const string Mega1Railway = "BaseGame.Turn01_InT_Investment_Railway";
        private static readonly string[] Mega2Keys = new[] {
            "BaseGame.Decision_Turn06_Megaproject_Benfi",
            "BaseGame.Decision_Turn06_Megaproject_Conriat",
            "BaseGame.Decision_Turn06_Megaproject_Morna",
            "BaseGame.Decision_Turn06_Megaproject_Sarna"
        };
        private const string VarWealth = "BaseGame.PersonalWealth";

        private static int _lastLoggedTurn = int.MinValue;
        private static int _appliedTurn = int.MinValue;

        











        internal const string VarAppliedTurn = "BaseGame.OI_WealthAppliedTurn";

        

        internal static void OnGameLoaded()
        {
            try { ArticyVars.DeclareBool(VarAppliedTurn); } catch { }
        }
        private static bool _turnSkippedLogged;

        


        internal static int ProbeOncePerTurn(
            int turn,
            Func<string, bool> isTrue,
            Func<string, int, int, int> readInt,
            ManualLogSource log)
        {
            if (turn == _lastLoggedTurn) return int.MinValue;
            _lastLoggedTurn = turn;

            try
            {
                bool poor = SafeIsTrue(isTrue, FlagPoor);
                bool middle = SafeIsTrue(isTrue, FlagMiddle);
                bool rich = SafeIsTrue(isTrue, FlagRich);
                int wealth = readInt(VarWealth, -40, 200);

                var b = PersonalWealthLedger.Birthplace.Unknown;
                int hits = (poor ? 1 : 0) + (middle ? 1 : 0) + (rich ? 1 : 0);
                if (hits == 1)
                {
                    if (poor) b = PersonalWealthLedger.Birthplace.Impoverished;
                    else if (middle) b = PersonalWealthLedger.Birthplace.Middle;
                    else b = PersonalWealthLedger.Birthplace.Wealthy;
                }

                
                bool isOpening = hits == 1 && (wealth == 1 || wealth == 2 || wealth == 3);
                var ctxW = BuildContext(isTrue);
                var result = PersonalWealthLedger.Compute(ctxW, isOpening);

                log.LogInfo("[OI][wealth] turn=" + turn
                    + " flags[poor=" + poor + ",middle=" + middle + ",rich=" + rich + "]"
                    + " hits=" + hits
                    + " wealth=" + (wealth == int.MinValue ? "未读到" : wealth.ToString(CultureInfo.InvariantCulture))
                    + "｜档位=" + b
                    + "｜开局=" + isOpening
                    + "｜本回合增量=" + result.Total
                    + "｜巨构[第一=" + ctxW.FirstMegaBuilt + " 第二=" + ctxW.SecondMegaBuilt
                    + " 第二交安德霍尔=" + ctxW.SecondMegaprojectUnderhall + "]"
                    + "｜明细=" + (result.DetailText().Length == 0 ? "（空）" : result.DetailText().Replace("\n", " / "))
                    + "｜只读，未写入");

                if (hits != 1)
                {
                    log.LogWarning("[OI][wealth] 开局档位未命中唯一档（hits=" + hits
                        + "）—— 可能是新局未到开局、或判定键与版本不符；本轮不做任何写入");
                    return int.MinValue;
                }
                return result.Total;
            }
            catch (Exception e)
            {
                log.LogWarning("[OI][wealth] 探针异常：" + e.Message);
                return int.MinValue;
            }
        }

        

        internal static void ApplyTurn(
            int turn,
            Func<string, bool> isTrue,
            Func<string, int, int, int> readInt,
            Func<string, bool> runInstruction,
            ManualLogSource log)
        {
            
            
            
            
            
            
            
            
            
            
            
            
            
            if (turn < 0)
            {
                if (!_turnSkippedLogged)
                {
                    _turnSkippedLogged = true;
                    try { log.LogInfo("[OI][wealth] 回合号未知（turn=-1）⇒ **本次不写**（等回合末的真回合号）"); } catch { }
                }
                return;
            }
            
            
            int appliedOnDisk = int.MinValue;
            
            
            
            try { appliedOnDisk = readInt(VarAppliedTurn, -5, 60); } catch { }
            if (appliedOnDisk == turn) return;          
            if (_appliedTurn == turn) return;           
            try
            {
                
                
                var b = PersonalWealthLedger.BirthplaceOf(
                    SafeIsTrue(isTrue, FlagPoor) ? "Option_Family_Impoverished"
                    : SafeIsTrue(isTrue, FlagMiddle) ? "Option_Family_Middle"
                    : SafeIsTrue(isTrue, FlagRich) ? "Option_Family_Wealthy" : null);
                var result = PersonalWealthLedger.Compute(
                    BuildContext(isTrue), false);
                if (result.Total == 0) { _appliedTurn = turn; return; }

                int before = readInt(VarWealth, -40, 200);
                string instr = result.Total > 0
                    ? "BaseGame.PersonalWealth = BaseGame.PersonalWealth + " + result.Total + ";"
                    : "BaseGame.PersonalWealth = BaseGame.PersonalWealth - " + (-result.Total) + ";";
                bool ok = runInstruction(instr);
                int after = readInt(VarWealth, -40, 200);
                _appliedTurn = turn;
                try { runInstruction(VarAppliedTurn + " = " + turn + ";"); } catch { }
                log.LogInfo("[OI][wealth] 写入 turn=" + turn + " 档位=" + b
                    + " 增量=" + result.Total + " 前=" + (before == int.MinValue ? "未读到" : before.ToString())
                    + " 后=" + (after == int.MinValue ? "未读到" : after.ToString())
                    + " ok=" + ok + "｜" + instr);
            }
            catch (Exception e) { log.LogWarning("[OI][wealth] 写入异常：" + e.Message); }
        }

        
        internal static PersonalWealthLedger.Context BuildContext(Func<string, bool> isTrue)
        {
            var ctx = new PersonalWealthLedger.Context();
            try
            {
                ctx.Birthplace = SafeIsTrue(isTrue, FlagPoor) ? PersonalWealthLedger.Birthplace.Impoverished
                    : SafeIsTrue(isTrue, FlagMiddle) ? PersonalWealthLedger.Birthplace.Middle
                    : SafeIsTrue(isTrue, FlagRich) ? PersonalWealthLedger.Birthplace.Wealthy
                    : PersonalWealthLedger.Birthplace.Unknown;
                ctx.CampaignFinanceSigned = SafeIsTrue(isTrue, R5Key);
                ctx.TuskBribed = SafeIsTrue(isTrue, R6a) || SafeIsTrue(isTrue, R6b);
                ctx.MarcelDeal = SafeIsTrue(isTrue, R7a);
                ctx.TuskOut = SafeIsTrue(isTrue, TuskOutKey1) || SafeIsTrue(isTrue, TuskOutKey2) || SafeIsTrue(isTrue, TuskOutKey3) || SafeIsTrue(isTrue, TuskOutKey4)
                    || SafeIsTrue(isTrue, TuskFled) || SafeIsTrue(isTrue, Extradited);
                ctx.KorontiOut = SafeIsTrue(isTrue, KorontiOutKey1) || SafeIsTrue(isTrue, KorontiOutKey2) || SafeIsTrue(isTrue, KorontiOutKey3)
                    || SafeIsTrue(isTrue, KorontiFled) || SafeIsTrue(isTrue, Extradited);
                ctx.AvenOut = SafeIsTrue(isTrue, AvenOutKey);
                ctx.MarcelKilled = SafeIsTrue(isTrue, R7Killed);
                ctx.SharesOwner = SafeIsTrue(isTrue, R9Split) ? PersonalWealthLedger.ShareSplit
                    : SafeIsTrue(isTrue, R9Marcel) ? PersonalWealthLedger.ShareMarcel
                    : SafeIsTrue(isTrue, R9Tusk) ? PersonalWealthLedger.ShareTusk
                    : PersonalWealthLedger.ShareNone;
                ctx.CorruptionUntackled = !SafeIsTrue(isTrue, R10Key);
                
                ctx.AntitrustEnacted = SafeIsTrue(isTrue, R16Key);
                ctx.WineryInvested = SafeIsTrue(isTrue, R11Key);
                ctx.AnricaInvested = SafeIsTrue(isTrue, R12Key);
                ctx.AnricaWonCup = SafeIsTrue(isTrue, R12Cup);
                ctx.UnderhallInvested = SafeIsTrue(isTrue, R13Key);
                ctx.SecondMegaprojectUnderhall = SafeIsTrue(isTrue, R13Second);
                
                int f = 0;
                if (SafeIsTrue(isTrue, Mega1Highway)) f++;
                if (SafeIsTrue(isTrue, Mega1Railway)) f++;
                ctx.FirstMegaBuilt = f;
                int g = 0;
                for (int i = 0; i < Mega2Keys.Length; i++) if (SafeIsTrue(isTrue, Mega2Keys[i])) g++;
                ctx.SecondMegaBuilt = g;
            }
            catch { }
            return ctx;
        }

        private static bool SafeIsTrue(Func<string, bool> isTrue, string key)
        {
            try { return isTrue != null && isTrue(key); } catch { return false; }
        }
    }
}
