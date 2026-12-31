using System;
using Suzerain.Shared;

namespace Oikonomia
{
    






























    internal static class OurDecreeUiPolicy
    {
        
        
        

        
        internal enum ButtonVerdict
        {
            
            Allow = 0,

            


            DenyUnknownPack = 1,

            
            DenyOtherPack = 2,

            
            DenyWrongPolarity = 3,

            




            DenyPriorOpposite = 4,
        }

        
        internal struct ButtonDecision
        {
            internal bool Allow;
            internal ButtonVerdict Verdict;
            internal string Reason;

            public override string ToString()
            {
                return (Allow ? "ALLOW" : "DENY") + "[" + Verdict + "]"
                     + (string.IsNullOrEmpty(Reason) ? "" : "：" + Reason);
            }
        }

        






















        internal static ButtonDecision DecideButton(CampaignKind kind, GateConfidence confidence,
                                                   CampaignMode mode, CampaignKind lastDefiniteKind)
        {
            
            if (kind == CampaignKind.Other)
                return Deny(ButtonVerdict.DenyOtherPack,
                    L10n.T("确定是别人的档（kind=Other：Side 故事 / 未发布 DLC）⇒ 不出按钮", "Definitely another pack's save (kind=Other: Side Story / unreleased DLC) => no button"));

            
            if (kind != CampaignKind.Unknown && WrongPolarity(kind, mode))
                return Deny(ButtonVerdict.DenyWrongPolarity,
                    L10n.T("极性不符（本模组=", "Polarity mismatch (this mod=") + mode + L10n.T("，当前档=", ", current save=") + kind + L10n.T("）⇒ 不出按钮", ") => no button"));

            
            if (kind == CampaignKind.Unknown)
                return Deny(ButtonVerdict.DenyUnknownPack,
                    L10n.T("档位还没确定（kind=Unknown，confidence=", "Pack not yet determined (kind=Unknown, confidence=") + confidence
                    + L10n.T("）⇒ 不出按钮（拿不准就不显示；**这不是**「确定是别人的档」）", ") => no button (when unsure, do not display; this is not \"definitely another pack's save\")"));

            
            if (confidence != GateConfidence.Definite
                && lastDefiniteKind != CampaignKind.Unknown
                && lastDefiniteKind != kind)
                return Deny(ButtonVerdict.DenyPriorOpposite,
                    L10n.T("本进程已确定过 ", "This process has already determined ") + lastDefiniteKind + L10n.T("，而本次只有 confidence=", ", while this time it is only confidence=") + confidence
                    + L10n.T(" 的读数（kind=", " reading (kind=") + kind + L10n.T("）⇒ 弱源可能滞后，不出按钮", ") => a weak source may lag; no button"));

            
            
            return new ButtonDecision
            {
                Allow = true,
                Verdict = ButtonVerdict.Allow,
                Reason = L10n.T("判据通过（与数据侧同一判据）：kind=", "Criterion passed (same criterion as the data side): kind=") + kind + L10n.T(" 落在 ", " falls in ") + mode
                       + "，confidence=" + confidence
                       + (confidence == GateConfidence.Definite ? "" : L10n.T("（Live 可接受：本进程没有相反的确定值）", "(Live is acceptable: this process holds no contrary definite value)")),
            };
        }

        

        internal static bool WrongPolarity(CampaignKind kind, CampaignMode mode)
        {
            if (mode == CampaignMode.BaseOnly) return kind == CampaignKind.Dlc;
            if (mode == CampaignMode.DlcOnly) return kind == CampaignKind.Base;
            return false;
        }

        






        internal static CampaignKind ObserveConfirmed(CampaignKind kind, GateConfidence confidence,
                                                      CampaignKind lastDefiniteKind)
        {
            if (confidence != GateConfidence.Definite) return lastDefiniteKind;
            if (kind == CampaignKind.Unknown) return lastDefiniteKind;   
            return kind;
        }

        
        
        

        
        internal enum OpenRoute
        {
            
            GameEntry = 0,

            
            CloneFallback = 1,
        }

        
        internal struct RouteDecision
        {
            internal OpenRoute Route;
            internal string DegradedReason;
            internal string Text;
            public override string ToString() { return Text; }
        }

        





        internal static RouteDecision DecideRoute(bool gameEntryUsable, string gameEntryWhy)
        {
            if (gameEntryUsable)
                return new RouteDecision
                {
                    Route = OpenRoute.GameEntry,
                    DegradedReason = null,
                    Text = L10n.T("走游戏自己的入口（ShowOneTimeDecreesPanel）", "Take the game's own entry point (ShowOneTimeDecreesPanel)"),
                };

            string why = string.IsNullOrEmpty(gameEntryWhy) ? L10n.T("（未给出原因）", "(no reason given)") : gameEntryWhy;
            return new RouteDecision
            {
                Route = OpenRoute.CloneFallback,
                DegradedReason = why,
                Text = L10n.T("游戏入口不可用 ⇒ 降级到克隆兜底｜降级原因：", "Game entry unavailable => falling back to the clone fallback | degraded reason: ") + why,
            };
        }

        
        
        

        
        internal struct PoisonScan
        {
            
            internal int Total;
            
            internal int NullProps;
            
            internal string FirstBadName;

            internal bool Clean { get { return Total >= 0 && NullProps == 0; } }
        }

        


        internal static string DescribePoisonScan(PoisonScan scan)
        {
            if (scan.Total < 0)
                return "毒条目扫描：DecreesData 读不到（仪器问题，不是数据问题）";
            if (scan.NullProps <= 0)
                return "";   
            return "毒条目扫描：DecreeProperties 为 null 的条目 " + scan.NullProps + " / " + scan.Total
                 + " 条（首条=" + (scan.FirstBadName ?? "<null>") + "）"
                 + " ⇒ Decrees.Listed 的谓词会抛 NRE，整条 Where 作废 ⇒ 面板必然 0 行";
        }

        





        internal static string DiagnoseListedFailure(string exType, string exMessage, PoisonScan scan)
        {
            string head = "面板打开抛异常：" + (string.IsNullOrEmpty(exType) ? "<无类型>" : exType)
                        + (string.IsNullOrEmpty(exMessage) ? "" : "：" + exMessage);
            if (scan.NullProps > 0)
                return head + "｜⇒ 命中已知病灶：DecreeProperties 为 null 的条目 " + scan.NullProps
                     + " / " + scan.Total + " 条（首条=" + (scan.FirstBadName ?? "<null>") + "）"
                     + " 毒死了 Decrees.Listed 的谓词（0x2185220）";
            if (scan.Total < 0)
                return head + "｜⇒ 无法归因：DecreesData 读不到（仪器问题）";
            return head + "｜⇒ 已排除已知病灶（" + scan.Total + " 条里没有 null DecreeProperties）"
                 + "，需看宿主侧异常栈";
        }

        




        internal static string DiagnoseEmptyRows(int rows, PoisonScan scan, string boundPanelName, string expectedPanelName)
        {
            string bind = string.Equals(boundPanelName, expectedPanelName, StringComparison.Ordinal)
                ? "已绑到我们的面板数据"
                : "**没绑到**我们的面板数据（bound=" + (boundPanelName ?? "<null>") + " 期望=" + expectedPanelName + "）";
            if (scan.NullProps > 0)
                return "行数=" + rows + "｜" + bind + "｜" + DescribePoisonScan(scan);
            return "行数=" + rows + "｜" + bind
                 + "｜DecreesData=" + scan.Total + " 条且无 null DecreeProperties"
                 + " ⇒ 只剩两种可能：`Decrees.Listed(我们的面板名)` 返回空（`AssignedDecreePanel` 逐字节不等？）"
                 + "，或它在 Where 里抛了异常（看宿主的 [Error] 日志）";
        }

        

        private static ButtonDecision Deny(ButtonVerdict v, string why)
        {
            return new ButtonDecision { Allow = false, Verdict = v, Reason = why };
        }
    }
}
