using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Oikonomia
{
    
    internal delegate int? GateIntReader(string variable);

    



    internal delegate bool GateDeclarer(string variable);

    
    internal struct GateCoreOutcome
    {
        
        internal bool Ran;
        
        internal bool EngineReady;
        
        internal int Decrees;
        
        internal int DeclareOk;
        
        internal int DeclareTotal;
        
        internal int WroteDecrees;
        
        internal int WroteVars;
        
        internal int PassTrue;
        
        internal int CourtTrue;
        
        internal int DataIncomplete;
        
        internal int Failures;
        internal string Message;
    }

    





























    internal static class VoteGateCorePlan
    {
        

        internal const int DecreeCount = 64;

        
        internal static string DecreeName(int oneBased)
        {
            return "Decree_OI_Our" + oneBased.ToString("D2", CultureInfo.InvariantCulture);
        }

        private static string[] _allNames;

        
        internal static string[] AllDecreeNames()
        {
            if (_allNames == null)
            {
                var a = new string[DecreeCount];
                for (int i = 0; i < DecreeCount; i++) a[i] = DecreeName(i + 1);
                _allNames = a;
            }
            return _allNames;
        }

        



        internal static GateCoreOutcome Recompute(string[] decreeNames,
            GateIntReader readInt, GateReader readBool, GateWriter writeBool, GateDeclarer declare)
        {
            var o = new GateCoreOutcome();
            o.Decrees = decreeNames == null ? 0 : decreeNames.Length;
            o.Message = BuildMessage(o, null);
            if (decreeNames == null || decreeNames.Length == 0)
            {
                o.Message = "门禁核心｜没有法令表 ⇒ 不动";
                return o;
            }
            if (readInt == null || readBool == null || writeBool == null)
            {
                o.Message = "门禁核心｜读/写回调缺失 ⇒ 不动";
                return o;
            }
            o.Ran = true;

            for (int i = 0; i < decreeNames.Length; i++)
            {
                string d = decreeNames[i];
                if (string.IsNullOrEmpty(d)) continue;

                string passVar = VoteUiData.PassVar(d);
                string courtVar = VoteUiData.CourtVar(d);

                
                o.DeclareTotal += 2;
                if (declare != null)
                {
                    bool a = false, b = false;
                    try { a = declare(passVar); } catch { a = false; }
                    try { b = declare(courtVar); } catch { b = false; }
                    if (a) o.DeclareOk++;
                    if (b) o.DeclareOk++;
                    if (a || b) o.EngineReady = true;
                }

                
                var att = new int?[VoteUiData.CellCount];
                for (int k = 0; k < att.Length; k++)
                {
                    int? v = null;
                    try { v = readInt(VoteModelPlan.AttitudeVar(d, k + 1)); } catch { v = null; }
                    att[k] = v;
                }
                int? courtYes = null;
                try { courtYes = readInt(VotePanelPlan.CourtYesVar(d)); } catch { courtYes = null; }

                
                GateOutcome one = VoteGatePlan.Sync(d, att, courtYes, readBool, writeBool);

                if (one.ParliamentWrote) o.WroteVars++;
                if (one.CourtWrote) o.WroteVars++;
                if (one.ParliamentWrote || one.CourtWrote) o.WroteDecrees++;
                if (one.ParliamentWant == true) o.PassTrue++;
                if (one.CourtWant == true) o.CourtTrue++;
                if (!one.ParliamentKnown || !one.CourtKnown) o.DataIncomplete++;
                if (!one.Verified) o.Failures++;
            }

            o.Message = BuildMessage(o, null);
            return o;
        }

        




        internal static string BuildMessage(GateCoreOutcome o, string trigger)
        {
            var sb = new StringBuilder();
            sb.Append("门禁核心｜法令 ").Append(o.Decrees.ToString(CultureInfo.InvariantCulture)).Append(" 条：")
              .Append("Declare ").Append(o.DeclareOk.ToString(CultureInfo.InvariantCulture))
              .Append('/').Append(o.DeclareTotal.ToString(CultureInfo.InvariantCulture))
              .Append(" ｜ 写 ").Append(o.WroteDecrees.ToString(CultureInfo.InvariantCulture))
              .Append(" ｜ Pass=true ").Append(o.PassTrue.ToString(CultureInfo.InvariantCulture))
              .Append(" ｜ Court=true ").Append(o.CourtTrue.ToString(CultureInfo.InvariantCulture))
              .Append(" ｜ 失败 ").Append(o.Failures.ToString(CultureInfo.InvariantCulture));
            if (o.DataIncomplete > 0)
                sb.Append(" ｜ 数据不全 ").Append(o.DataIncomplete.ToString(CultureInfo.InvariantCulture))
                  .Append("（已写 false，fail-closed）");
            if (!string.IsNullOrEmpty(trigger)) sb.Append(" ｜ 触发=").Append(trigger);
            return sb.ToString();
        }

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            string why;

            
            string[] names = AllDecreeNames();
            if (names.Length != DecreeCount) errs.Add("法令名数=" + names.Length + "（应 " + DecreeCount + "）");
            if (AllDecreeNames().Length != names.Length && errs.Count == 0) errs.Add("AllDecreeNames 两次长度不一致");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < names.Length; i++)
            {
                string d = names[i];
                string want = "Decree_OI_Our" + (i + 1).ToString("D2", CultureInfo.InvariantCulture);
                if (d != want) errs.Add("第 " + (i + 1) + " 条法令名=" + d + "（应 " + want + "）");
                if (!seen.Add(d)) errs.Add("法令名重复：" + d);
                string pv = VoteUiData.PassVar(d);
                string cv = VoteUiData.CourtVar(d);
                if (pv != "BaseGame.OI_Pass_Our" + (i + 1).ToString("D2", CultureInfo.InvariantCulture))
                    errs.Add("PassVar 形态不对：" + pv);
                if (cv != "BaseGame.OI_Court_Our" + (i + 1).ToString("D2", CultureInfo.InvariantCulture))
                    errs.Add("CourtVar 形态不对：" + cv);
                if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(pv, out why)))
                    errs.Add("门禁变量名形态致命：" + pv + " ⇒ " + why);
                if (ArticyVarNames.IsFatal(ArticyVarNames.Classify(cv, out why)))
                    errs.Add("门禁变量名形态致命：" + cv + " ⇒ " + why);
            }

            
            {
                int nDec = names.Length;
                var world = new Dictionary<string, bool>(StringComparer.Ordinal);
                var declared = new HashSet<string>(StringComparer.Ordinal);
                GateDeclarer dec = n => { declared.Add(n); return true; };
                GateReader rd = n =>
                {
                    bool v;
                    return world.TryGetValue(n, out v)
                        ? GateRead.Present(v, "自检") : GateRead.Absent("自检");
                };
                GateWriter wr = (n, v) => { world[n] = v; return true; };
                GateIntReader ri = n => (int?)null;          

                GateCoreOutcome e = Recompute(names, ri, rd, wr, dec);
                if (e.DeclareOk != nDec * 2) errs.Add("空世界 Declare=" + e.DeclareOk + "（应 " + (nDec * 2) + " = " + nDec + "×2）");
                if (declared.Count != nDec * 2) errs.Add("空世界真登记名=" + declared.Count + "（应 " + (nDec * 2) + "）");
                if (e.WroteDecrees != nDec) errs.Add("空世界 写法令=" + e.WroteDecrees + "（应 " + nDec + "）");
                if (e.PassTrue != 0 || e.CourtTrue != 0)
                    errs.Add("空世界 Pass=true " + e.PassTrue + " / Court=true " + e.CourtTrue + "（应全 0）");
                if (e.DataIncomplete != nDec) errs.Add("空世界 数据不全=" + e.DataIncomplete + "（应 " + nDec + "）");
                if (e.Failures != 0) errs.Add("空世界 失败=" + e.Failures + "（应 0）");
                if (world.Count != nDec * 2) errs.Add("空世界写真值数=" + world.Count + "（应 " + (nDec * 2) + "）");
                foreach (var kv in world)
                    if (kv.Value) { errs.Add("空世界有 true：" + kv.Key + "（数据不全必须写 false）"); break; }

                
                GateCoreOutcome e2 = Recompute(names, ri, rd, wr, dec);
                if (e2.WroteDecrees != 0 || e2.WroteVars != 0)
                    errs.Add("空世界第二次写法令=" + e2.WroteDecrees + "（应 0：幂等）");
            }

            
            {
                var world = new Dictionary<string, bool>(StringComparer.Ordinal);
                GateDeclarer dec = n => true;
                GateReader rd = n =>
                {
                    bool v;
                    return world.TryGetValue(n, out v)
                        ? GateRead.Present(v, "自检") : GateRead.Absent("自检");
                };
                GateWriter wr = (n, v) => { world[n] = v; return true; };
                GateIntReader ri = n =>
                {
                    if (n == VotePanelPlan.CourtYesVar("Decree_OI_Our06")) return 6;
                    for (int k = 0; k < VoteUiData.CellCount; k++)
                        if (n == VoteModelPlan.AttitudeVar("Decree_OI_Our06", k + 1))
                            return VoteSeedPlan.Our06Attitudes[k];
                    return (int?)null;
                };
                GateCoreOutcome e = Recompute(names, ri, rd, wr, dec);
                
                
                if (e.PassTrue != 1) errs.Add("一条数据齐 Pass=true " + e.PassTrue + "（应 1：stretch 后 Our06=143 ≥ 126）");
                if (e.CourtTrue != 1) errs.Add("一条数据齐 Court=true " + e.CourtTrue + "（应 1 = Our06）");
                bool p6, c6;
                world.TryGetValue("BaseGame.OI_Pass_Our06", out p6);
                world.TryGetValue("BaseGame.OI_Court_Our06", out c6);
                if (!p6) errs.Add("Our06 的 OI_Pass 应写 true（stretch 后 143 票 ≥ 126）");
                if (!c6) errs.Add("Our06 的 OI_Court 应写 true（6 票 ≥ 6）");
                bool p3;
                world.TryGetValue("BaseGame.OI_Pass_Our03", out p3);
                if (p3) errs.Add("Our03 没有数据 ⇒ OI_Pass 必须是 false");
            }

            
            {
                var o = new GateCoreOutcome
                {
                    Ran = true, EngineReady = true, Decrees = DecreeCount,
                    DeclareOk = DecreeCount * 2, DeclareTotal = DecreeCount * 2,
                    WroteDecrees = DecreeCount, WroteVars = DecreeCount * 2, PassTrue = 0, CourtTrue = 0,
                    DataIncomplete = DecreeCount, Failures = 0
                };
                string msg = BuildMessage(o, null);
                string head = "门禁核心｜法令 " + DecreeCount + " 条：Declare "
                    + (DecreeCount * 2) + "/" + (DecreeCount * 2) + " ｜ 写 " + DecreeCount
                    + " ｜ Pass=true 0 ｜ Court=true 0 ｜ 失败 0";
                if (msg.IndexOf(head, StringComparison.Ordinal) != 0)
                    errs.Add("汇总行前缀不对：\"" + msg + "\"");
            }
            return errs;
        }
    }
}
