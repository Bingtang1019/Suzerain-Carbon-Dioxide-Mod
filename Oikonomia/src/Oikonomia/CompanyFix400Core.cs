using System;

namespace Oikonomia
{
    




    internal enum CompanyFix400Verdict
    {
        
        NoCondition = 0,
        
        SwitchOff,
        
        GateUnknown,
        
        SingleLine,
        
        PolicyPass,
        
        Answered,
    }

    

















    internal static class CompanyFix400Core
    {
        
        internal const string VarHighway = "BaseGame.Turn01_InT_Investment_Highway";
        internal const string VarRailway = "BaseGame.Turn01_InT_Investment_Railway";

        
        internal const string VarSsc = "BaseGame.Turn02_InT_Corporation_SordishState";
        internal const string VarTaurus = "BaseGame.Turn02_InT_Corporation_TaurusHolding";
        internal const string VarUnderhall = "BaseGame.Turn02_InT_Corporation_UnderhallConstruction";

        
        internal static readonly string[] CompanyVars = new string[] { VarSsc, VarTaurus, VarUnderhall };

        
        
        internal const string ParentHighway = "0x010000000000ADC5";
        
        internal const string ParentRailway = "0x010000000000ADD5";

        internal const string ClusterH3 = "H-3";
        internal const string ClusterL1 = "L-1";

        
        
        

        











        internal static CompanyFix400Verdict Decide(
            string cond, bool companyOn, bool flagsReadable, bool highwayOn, bool railwayOn,
            string h3Company, string l1Company,
            out bool result, out string project, out string wanted, out string got, out string why)
        {
            result = false;
            project = null;
            wanted = null;
            got = null;
            why = null;

            if (cond == null) { why = "条件串为空"; return CompanyFix400Verdict.NoCondition; }
            if (!companyOn) { why = "[Company] Enabled=false"; return CompanyFix400Verdict.SwitchOff; }
            if (!flagsReadable)
            {
                why = "两条项目旗读不到（引擎未就绪 / 活值表未装载）⇒ 读不到 ≠ false ⇒ 保守放行";
                return CompanyFix400Verdict.GateUnknown;
            }
            if (!(highwayOn && railwayOn))
            {
                why = "不是双线都开工（Highway=" + (highwayOn ? "true" : "false")
                       + " Railway=" + (railwayOn ? "true" : "false") + "）⇒ 不改行为";
                return CompanyFix400Verdict.SingleLine;
            }

            bool answer;
            string proj, want, g;
            CompanyPerProjectVerdict v = CompanyPerProjectPolicy.Decide(
                cond, companyOn, h3Company, l1Company, out answer, out proj, out want, out g);
            project = proj;
            wanted = want;
            got = g;
            if (v != CompanyPerProjectVerdict.Answered)
            {
                why = "判定核放行（" + v + "）";
                return CompanyFix400Verdict.PolicyPass;
            }

            result = answer;
            why = "按项目自答：项目=" + (proj ?? "?") + " 条件要=" + (g ?? "?")
                  + " 该项目选的是=" + (want ?? "?") + " ⇒ " + (answer ? "真" : "假");
            return CompanyFix400Verdict.Answered;
        }

        
        
        

        




        internal static string ClusterOfParent(string parentId)
        {
            if (string.IsNullOrEmpty(parentId)) return null;
            if (string.Equals(parentId, ParentHighway, StringComparison.OrdinalIgnoreCase)) return ClusterH3;
            if (string.Equals(parentId, ParentRailway, StringComparison.OrdinalIgnoreCase)) return ClusterL1;
            return null;
        }

        






        internal static string ClusterOfNode(string nodeId, Func<string, string> parentOf)
        {
            if (string.IsNullOrEmpty(nodeId)) return null;
            string cluster;
            if (CompanyNodeMap.TryGet(nodeId, out cluster)) return cluster;
            if (parentOf == null) return null;
            string parent = null;
            try { parent = parentOf(nodeId); } catch { }
            return ClusterOfParent(parent);
        }

        
        
        

        



        internal static bool TryParseFlag(string raw, out bool value)
        {
            value = false;
            if (string.IsNullOrEmpty(raw)) return false;
            string s = raw.Trim();
            if (string.Equals(s, "true", StringComparison.OrdinalIgnoreCase)) { value = true; return true; }
            if (string.Equals(s, "false", StringComparison.OrdinalIgnoreCase)) { value = false; return true; }
            return false;
        }

        




        internal static string RisingCompany(
            bool prevSsc, bool prevTaurus, bool prevUnderhall,
            bool ssc, bool taurus, bool underhall)
        {
            int n = 0;
            string who = null;
            if (!prevSsc && ssc) { n++; who = CompanyPerProjectPolicy.Ssc; }
            if (!prevTaurus && taurus) { n++; who = CompanyPerProjectPolicy.Taurus; }
            if (!prevUnderhall && underhall) { n++; who = CompanyPerProjectPolicy.Underhall; }
            return n == 1 ? who : null;
        }

        



        internal static bool TryAttribute(ref string h3Company, ref string l1Company,
                                          string cluster, string company, out string why)
        {
            why = null;
            if (string.IsNullOrEmpty(company)) { why = "公司判不出（旗的上升沿不唯一）"; return false; }
            if (string.IsNullOrEmpty(cluster)) { why = "簇判不出（当前节点不在两个合同会话里）"; return false; }
            if (string.Equals(cluster, ClusterH3, StringComparison.Ordinal))
            {
                h3Company = company;
                why = ClusterH3 + " 选的是 " + company;
                return true;
            }
            if (string.Equals(cluster, ClusterL1, StringComparison.Ordinal))
            {
                l1Company = company;
                why = ClusterL1 + " 选的是 " + company;
                return true;
            }
            why = "簇不认识：\"" + cluster + "\"";
            return false;
        }
    }
}
