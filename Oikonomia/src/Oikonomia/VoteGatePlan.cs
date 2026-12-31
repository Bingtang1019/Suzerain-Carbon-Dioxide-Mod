using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Oikonomia
{
    




    internal enum GateReadState
    {
        Unknown = 0,
        Absent = 1,
        Present = 2,
    }

    
    internal struct GateRead
    {
        internal GateReadState State;
        internal bool Value;
        internal string How;

        internal static GateRead Unknown(string how)
        {
            return new GateRead { State = GateReadState.Unknown, Value = false, How = how };
        }
        internal static GateRead Absent(string how)
        {
            return new GateRead { State = GateReadState.Absent, Value = false, How = how };
        }
        internal static GateRead Present(bool value, string how)
        {
            return new GateRead { State = GateReadState.Present, Value = value, How = how };
        }
    }

    
    internal delegate GateRead GateReader(string variable);

    



    internal delegate bool GateWriter(string variable, bool value);

    
    internal struct GateOutcome
    {
        
        internal bool Ran;
        
        internal bool ParliamentKnown;
        
        internal bool CourtKnown;
        
        internal int ParliamentYes;
        
        internal int CourtYes;
        
        internal int ParliamentThreshold;
        internal int CourtThreshold;
        



        internal bool? ParliamentWant;
        internal bool? CourtWant;
        
        internal bool ParliamentWrote;
        internal bool CourtWrote;
        
        internal GateReadState ParliamentBefore;
        internal GateReadState CourtBefore;
        
        internal bool? ParliamentBack;
        internal bool? CourtBack;
        
        internal bool Verified;
        
        internal string Message;
    }

    



























    internal static class VoteGatePlan
    {
        
        internal const int UnknownYes = -9000;

        
        internal static bool? ParliamentPass(int?[] att)
        {
            if (att == null || att.Length != VoteUiData.CellCount) return null;
            if (!VoteModelPlan.AllKnown(att)) return null;
            return VoteModelPlan.ParliamentYes(att) >= VoteModelPlan.ParliamentThreshold;
        }

        
        internal static bool? CourtPass(int? courtYes)
        {
            if (!courtYes.HasValue) return null;
            return courtYes.Value >= VoteUiData.CourtThreshold;
        }

        




        internal static string BoolAssignLua(string variable, bool value)
        {
            return "Variable[\"" + variable + "\"] = " + (value ? "true" : "false") + ";";
        }

        private static string BoolText(bool? v)
        {
            return v.HasValue ? (v.Value ? "true" : "false") : "?";
        }

        private static string StateText(GateReadState s)
        {
            switch (s)
            {
                case GateReadState.Present: return "存在";
                case GateReadState.Absent: return "缺键";
                default: return "未知";
            }
        }

        



        internal static GateOutcome Sync(string decreeName, int?[] att, int? courtYes,
            GateReader reader, GateWriter writer)
        {
            var o = new GateOutcome();
            o.ParliamentThreshold = VoteModelPlan.ParliamentThreshold;
            o.CourtThreshold = VoteUiData.CourtThreshold;
            o.ParliamentYes = UnknownYes;
            o.CourtYes = UnknownYes;
            o.ParliamentBefore = GateReadState.Unknown;
            o.CourtBefore = GateReadState.Unknown;

            if (string.IsNullOrEmpty(decreeName))
            {
                o.Message = "门禁结果｜法令名为空 ⇒ 不动";
                return o;
            }
            if (reader == null || writer == null)
            {
                o.Message = "门禁结果｜D=" + VoteUiData.ShortDecree(decreeName) + " 读/写回调缺失 ⇒ 不动";
                return o;
            }
            o.Ran = true;

            string passVar = VoteUiData.PassVar(decreeName);
            string courtVar = VoteUiData.CourtVar(decreeName);

            
            
            
            
            
            
            
            if (att != null && att.Length == VoteUiData.CellCount && VoteModelPlan.AllKnown(att))
            {
                o.ParliamentYes = VoteModelPlan.ParliamentYes(att);
                o.ParliamentKnown = true;
            }
            o.ParliamentWant = o.ParliamentKnown
                ? (bool?)(o.ParliamentYes >= o.ParliamentThreshold)
                : (bool?)false;

            if (courtYes.HasValue)
            {
                o.CourtYes = courtYes.Value;
                o.CourtKnown = true;
            }
            o.CourtWant = o.CourtKnown
                ? (bool?)(o.CourtYes >= o.CourtThreshold)
                : (bool?)false;

            
            GateRead pBefore = reader(passVar);
            o.ParliamentBefore = pBefore.State;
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

            
            GateRead cBefore = reader(courtVar);
            o.CourtBefore = cBefore.State;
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

            
            bool pOk = o.ParliamentBack == o.ParliamentWant;
            bool cOk = o.CourtBack == o.CourtWant;
            o.Verified = pOk && cOk;

            o.Message = BuildMessage(decreeName, o);
            return o;
        }

        
        internal static string BuildMessage(string decreeName, GateOutcome o)
        {
            string shortName = VoteUiData.ShortDecree(decreeName ?? "");
            var sb = new StringBuilder();
            sb.Append("门禁结果｜D=").Append(shortName).Append(' ');

            
            if (o.ParliamentKnown)
            {
                sb.Append("议会=").Append(o.ParliamentYes.ToString(CultureInfo.InvariantCulture))
                  .Append(o.ParliamentYes >= o.ParliamentThreshold ? "≥" : "<")
                  .Append(o.ParliamentThreshold.ToString(CultureInfo.InvariantCulture))
                  .Append(" ⇒ OI_Pass=").Append(BoolText(o.ParliamentWant))
                  .Append(" 回读=").Append(BoolText(o.ParliamentBack))
                  .Append(o.ParliamentBack == o.ParliamentWant ? " ✓" : " ✘");
            }
            else
            {
                
                sb.Append("议会=?（11 格态度未齐）⇒ OI_Pass=").Append(BoolText(o.ParliamentWant))
                  .Append("（数据不全 ⇒ false） 回读=").Append(BoolText(o.ParliamentBack))
                  .Append(o.ParliamentBack == o.ParliamentWant ? " ✓" : " ✘");
            }
            sb.Append('｜');

            
            if (o.CourtKnown)
            {
                sb.Append("法院=").Append(o.CourtYes.ToString(CultureInfo.InvariantCulture))
                  .Append(o.CourtYes >= o.CourtThreshold ? "≥" : "<")
                  .Append(o.CourtThreshold.ToString(CultureInfo.InvariantCulture))
                  .Append(" ⇒ OI_Court=").Append(BoolText(o.CourtWant))
                  .Append(" 回读=").Append(BoolText(o.CourtBack))
                  .Append(o.CourtBack == o.CourtWant ? " ✓" : " ✘");
            }
            else
            {
                sb.Append("法院=?（合宪票读不到）⇒ OI_Court=").Append(BoolText(o.CourtWant))
                  .Append("（数据不全 ⇒ false） 回读=").Append(BoolText(o.CourtBack))
                  .Append(o.CourtBack == o.CourtWant ? " ✓" : " ✘");
            }

            sb.Append("｜写=议会").Append(o.ParliamentWrote ? "1" : "0")
              .Append(" 法院").Append(o.CourtWrote ? "1" : "0")
              .Append("｜写前=议会").Append(StateText(o.ParliamentBefore))
              .Append(" 法院").Append(StateText(o.CourtBefore));
            return sb.ToString();
        }

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            string why;

            
            string pCon = VoteUiData.GatePassCondition("Decree_OI_Our06");
            string cCon = VoteUiData.GateCourtCondition("Decree_OI_Our06");
            if (pCon != "BaseGame.Policy_Law_Decree_Weaker == true && BaseGame.OI_Pass_Our06 ~= true")
                errs.Add("议会否决条件 ≠ §3.5 原样：\"" + pCon + "\"");
            if (cCon != "(BaseGame.Policy_Law_Decree_Weaker == true || (BaseGame.Policy_Law_Decree_Weaker == false && BaseGame.Policy_Law_Decree_Stronger == false)) && BaseGame.OI_Court_Our06 ~= true")
                errs.Add("法院违宪条件 ≠ §3.5 原样：\"" + cCon + "\"");
            if (cCon.IndexOf("BaseGame.", StringComparison.Ordinal) < 0) errs.Add("法院条件没有 BaseGame. 前缀");
            foreach (string con in new string[] { pCon, cCon })
            {
                if (con.IndexOf("Reform_", StringComparison.Ordinal) >= 0)
                    errs.Add("门禁条件仍在读原版 Reform_* 变量：" + con);
                if (con.EndsWith("== false", StringComparison.Ordinal))
                    errs.Add("门禁结果变量写成了 == false（会 fail-open）：" + con);
            }
            if (pCon.IndexOf("~= true", StringComparison.Ordinal) < 0) errs.Add("议会条件缺 ~= true（会 fail-open）");
            if (cCon.IndexOf("~= true", StringComparison.Ordinal) < 0) errs.Add("法院条件缺 ~= true（会 fail-open）");

            
            
            
            string pMsg = VoteUiData.GateParliamentMessage;
            string cMsg = VoteUiData.GateCourtMessage;
            
            if (pMsg != L10n.T("议会以简单多数否决了对该总统令的授权申请",
                                "The Assembly rejected the authorisation request for this decree by simple majority"))
                errs.Add("议会否决文案 ≠ 人类逐字：\"" + pMsg + "\"");
            if (pMsg.IndexOf('（') >= 0 || pMsg.IndexOf('(') >= 0)
                errs.Add("议会否决文案里还有括号（人类：不要加括号）");
            if (cMsg != L10n.T("最高法院裁定该法令违宪。", "The Supreme Court has ruled this decree unconstitutional."))
                errs.Add("法院文案被改动（人类本轮没提它）：\"" + cMsg + "\"");

            
            int pThr = VoteModelPlan.ParliamentThreshold;
            int cThr = VoteUiData.CourtThreshold;
            if (pThr != 126)
                errs.Add("议会门槛=" + pThr + "（应 126）");
            if (cThr != 6)
                errs.Add("法院门槛=" + cThr + "（应 6）");

            
            var att = new int?[VoteUiData.CellCount];
            for (int i = 0; i < att.Length; i++) att[i] = 0;
            if (ParliamentPass(att) != false) errs.Add("全 0 态度 应判未过线（false）（议会门槛 126）");
            for (int i = 0; i < att.Length; i++) att[i] = 3;
            if (ParliamentPass(att) != true) errs.Add("全 3 态度 应判过线（true）");
            att[3] = null;
            if (ParliamentPass(att) != null) errs.Add("有 null 态度时 ParliamentPass 必须返回 null（不许当 false）");
            if (CourtPass(null) != null) errs.Add("法院票数未知时 CourtPass 必须返回 null");
            if (CourtPass(5) != false) errs.Add("法院 5 票应判违宪（门槛 6）");
            if (CourtPass(6) != true) errs.Add("法院 6 票应判合宪（门槛 6）");

            
            string pv = VoteUiData.PassVar("Decree_OI_Our06");
            if (pv != "BaseGame.OI_Pass_Our06") errs.Add("PassVar=" + pv + "（应 BaseGame.OI_Pass_Our06）");
            string cv = VoteUiData.CourtVar("Decree_OI_Our06");
            if (cv != "BaseGame.OI_Court_Our06") errs.Add("CourtVar=" + cv + "（应 BaseGame.OI_Court_Our06）");
            if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(pv, out why)))
                errs.Add("门禁变量名形态致命：" + pv + " ⇒ " + why);
            if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(cv, out why)))
                errs.Add("门禁变量名形态致命：" + cv + " ⇒ " + why);
            if (string.Equals(pv, VotePanelPlan.CourtYesVar("Decree_OI_Our06"), StringComparison.Ordinal))
                errs.Add("OI_Pass_* 与 OI_CourtYes_* 撞名（一个是 Bool、一个是 Int）");

            
            if (BoolAssignLua(pv, true) != "Variable[\"BaseGame.OI_Pass_Our06\"] = true;")
                errs.Add("布尔赋值 Lua 不是整表形式：" + BoolAssignLua(pv, true));
            if (BoolAssignLua(cv, false) != "Variable[\"BaseGame.OI_Court_Our06\"] = false;")
                errs.Add("布尔赋值 Lua 不是整表形式：" + BoolAssignLua(cv, false));

            
            
            {
                var world = new Dictionary<string, bool>(StringComparer.Ordinal);
                world[pv] = true;                      
                world[cv] = true;
                GateReader rd = name =>
                {
                    bool v;
                    return world.TryGetValue(name, out v)
                        ? GateRead.Present(v, "自检") : GateRead.Absent("自检");
                };
                GateWriter wr = (name, value) => { world[name] = value; return true; };
                var gap = new int?[VoteUiData.CellCount];
                for (int i = 0; i < gap.Length; i++) gap[i] = 0;
                gap[3] = null;
                GateOutcome g = Sync("Decree_OI_Our06", gap, null, rd, wr);
                bool passNow;
                world.TryGetValue(pv, out passNow);
                bool courtNow;
                world.TryGetValue(cv, out courtNow);
                if (g.ParliamentWant.HasValue && g.ParliamentWant.Value)
                    errs.Add("11 格态度缺一格时 ParliamentWant 必须是 false（fail-closed）");
                if (g.CourtWant.HasValue && g.CourtWant.Value)
                    errs.Add("法院票读不到时 CourtWant 必须是 false（fail-closed）");
                if (passNow) errs.Add("数据不全时旧的 OI_Pass=true 没被改写成 false（仍是 fail-open）");
                if (courtNow) errs.Add("数据不全时旧的 OI_Court=true 没被改写成 false（仍是 fail-open）");
                if (!g.Verified) errs.Add("fail-closed 写完回读不一致（Verified=false）");
                if (g.ParliamentKnown) errs.Add("缺一格态度时 ParliamentKnown 应为 false");
                if (g.CourtKnown) errs.Add("法院票读不到时 CourtKnown 应为 false");
            }
            return errs;
        }
    }
}
