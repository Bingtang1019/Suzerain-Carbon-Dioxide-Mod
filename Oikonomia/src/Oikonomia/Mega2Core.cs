























using System;

namespace Oikonomia
{
    
    internal static class Mega2Core
    {
        
        
        
        
        internal enum Tri
        {
            
            False = 0,
            
            True = 1,
            
            Unknown = 2
        }

        
        
        
        




        internal struct Inventory
        {
            
            public bool ArticyLuaHelper;
            
            public bool VeinsLuaHelper;
            
            public bool GetTokenDataByName;
            
            public bool TokenStatusEffectsData;
            
            public bool AddTokenStatus3;
            
            public bool AddTokenStatusImmediately;
            
            public bool OnStatusAdded;
            
            public bool ScheduleProgress;
            
            public bool RemoveTokenStatusMap;
            
            public bool EntityUpdateCtor3;
            
            public bool EntityUpdateSetters;
            
            public bool ApplyEntityUpdates;
        }

        
        [Flags]
        internal enum Legs
        {
            None = 0,
            
            NativeImmediate = 1,
            
            ObjectAdd = 2,
            
            EntityUpdate = 4
        }

        
        internal struct Capabilities
        {
            
            public bool FlagsReadable;
            
            public bool TokenDataReadable;
            
            public bool EffectTable;
            
            public bool ScheduleProgress;
            
            public bool RemoveStatus;
            
            public Legs WriteLegs;

            
            internal Legs PrimaryLeg
            {
                get
                {
                    if ((WriteLegs & Legs.NativeImmediate) != 0) return Legs.NativeImmediate;
                    if ((WriteLegs & Legs.ObjectAdd) != 0) return Legs.ObjectAdd;
                    if ((WriteLegs & Legs.EntityUpdate) != 0) return Legs.EntityUpdate;
                    return Legs.None;
                }
            }
        }

        
        internal enum Verdict
        {
            
            Ok = 0,
            
            HardGap = 1,
            
            NoWriteLeg = 2
        }

        
        
        
        




        internal static Capabilities Resolve(Inventory inv)
        {
            var c = new Capabilities();

            
            
            
            
            
            c.FlagsReadable = inv.VeinsLuaHelper || inv.ArticyLuaHelper;

            
            
            c.TokenDataReadable = inv.GetTokenDataByName;

            
            c.EffectTable = inv.TokenStatusEffectsData;
            c.ScheduleProgress = inv.ScheduleProgress;
            c.RemoveStatus = inv.RemoveTokenStatusMap;

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            if (inv.AddTokenStatusImmediately) c.WriteLegs |= Legs.NativeImmediate;
            if (inv.AddTokenStatus3) c.WriteLegs |= Legs.NativeImmediate;   

            
            
            
            if (inv.OnStatusAdded) c.WriteLegs |= Legs.ObjectAdd;

            
            
            
            if (inv.ApplyEntityUpdates && (inv.EntityUpdateCtor3 || inv.EntityUpdateSetters))
                c.WriteLegs |= Legs.EntityUpdate;

            return c;
        }

        
        internal static Verdict Judge(Capabilities c)
        {
            if (!c.FlagsReadable || !c.TokenDataReadable) return Verdict.HardGap;
            if (c.WriteLegs == Legs.None) return Verdict.NoWriteLeg;
            return Verdict.Ok;
        }

        
        internal static Inventory Inventory400()
        {
            var inv = new Inventory();
            inv.ArticyLuaHelper = false;         
            inv.VeinsLuaHelper = true;           
            inv.GetTokenDataByName = true;       
            inv.TokenStatusEffectsData = true;   
            inv.AddTokenStatus3 = false;         
            inv.AddTokenStatusImmediately = true;
            inv.OnStatusAdded = true;            
            inv.ScheduleProgress = true;         
            inv.RemoveTokenStatusMap = false;    
            inv.EntityUpdateCtor3 = false;       
            inv.EntityUpdateSetters = true;      
            inv.ApplyEntityUpdates = true;       
            return inv;
        }

        
        
        
        
        internal enum Act
        {
            
            SkipFlagFalse = 0,
            
            NoOp = 1,
            
            RepairSchedule = 2,
            
            CompleteAttached = 3,
            
            CompleteAbsent = 4,
            
            MarkCompleted = 5,
            
            RefuseBlindWrite = 6,
            
            Attach = 7,
            
            Orphan = 8,
            
            SkipUnknown = 9
        }

        









        internal static Act Decide(Tri flag, bool listKnown, bool hasStatus, int effectPct,
                                   bool forceOn, bool siblingDone)
        {
            
            
            if (flag == Tri.Unknown) return Act.SkipUnknown;

            if (hasStatus)
            {
                if (flag == Tri.True)
                {
                    
                    if (forceOn && siblingDone) return Act.CompleteAttached;
                    return Act.RepairSchedule;      
                }
                return Act.Orphan;                  
            }

            
            if (flag != Tri.True) return Act.SkipFlagFalse;

            
            
            
            
            
            
            
            if (!listKnown) return Act.RefuseBlindWrite;

            
            if (forceOn && siblingDone) return Act.CompleteAbsent;

            
            if (effectPct > 0) return Act.MarkCompleted;

            return Act.Attach;
        }

        
        internal static bool IsWrite(Act a) { return a == Act.Attach; }

        
        internal static bool CountsAttached(Act a) { return a == Act.Attach || a == Act.RepairSchedule; }

        
        internal static bool CountsCompleted(Act a)
        {
            return a == Act.CompleteAttached || a == Act.CompleteAbsent || a == Act.MarkCompleted;
        }

        
        internal static bool CountsForced(Act a) { return a == Act.CompleteAttached || a == Act.CompleteAbsent; }

        
        
        
        






        internal static bool Identity(int n, int m, int k, int unknown)
        {
            if (unknown != 0) return false;
            return m + k == n;
        }

        











        internal static bool ShouldSetDone(bool identity, int n, int total)
        {
            return identity && total > 0 && n >= total;
        }

        
        internal static bool ShouldAttempt(bool enabled, bool done, int nowMs, int lastMs, int throttleMs)
        {
            if (!enabled || done) return false;
            return unchecked(nowMs - lastMs) >= throttleMs;
        }

        
        
        
        
        
        
        
        
        

        
        internal const int PickNoCandidate = -1;
        
        internal const int PickAmbiguous = -2;

        










        internal static int PickCandidate(int[] candParamCounts, int[] arities, out string why)
        {
            why = "";
            if (candParamCounts == null || candParamCounts.Length == 0) { why = "没有任何同名方法"; return PickNoCandidate; }
            if (candParamCounts.Length == 1)
            {
                if (arities != null && arities.Length > 0
                    && Array.IndexOf(arities, candParamCounts[0]) < 0)
                    why = "唯一候选的参数个数=" + candParamCounts[0] + " 不在期望集合里（仍按它挂，请核对）";
                return 0;
            }
            if (arities == null || arities.Length == 0)
            {
                why = "有 " + candParamCounts.Length + " 个同名重载且调用点没给参数个数签名 ⇒ **拒绝猜**";
                return PickAmbiguous;
            }
            int hit = -1, hits = 0;
            for (int i = 0; i < candParamCounts.Length; i++)
            {
                if (Array.IndexOf(arities, candParamCounts[i]) < 0) continue;
                hits++;
                if (hit < 0) hit = i;
            }
            if (hits == 1) { why = "按参数个数唯一确定（下标 " + hit + "）"; return hit; }
            if (hits == 0)
            {
                why = "有 " + candParamCounts.Length + " 个同名重载，参数个数都不在期望集合里 ⇒ **拒绝猜**";
                return PickAmbiguous;
            }
            why = "有 " + candParamCounts.Length + " 个同名重载，按参数个数筛完仍剩 " + hits + " 个 ⇒ **拒绝猜**";
            return PickAmbiguous;
        }

        
        internal static bool ShouldLogSummary(bool wrote, int n, int m, int lastN, int lastM)
        {
            return !(!wrote && n == lastN && m == lastM);
        }

        




        internal static bool ShouldRefreshHud(bool wrote, bool forced, bool mismatch)
        {
            return wrote || forced || mismatch;
        }

        
        
        
        
















        internal static string InstallTally(int candidates, int success, int fail, int skip = 0)
        {
            return "成功 " + success + " / 候选 " + candidates
                 + "（失败 " + fail + (skip > 0 ? " · 跳过 " + skip : "") + "）";
        }

        
        internal static bool TallyConsistent(int candidates, int success, int fail, int skip = 0)
        {
            return success + fail + skip == candidates;
        }

        







        internal sealed class InstallLedger
        {
            
            internal int Candidates;
            
            internal int Ok;
            
            internal int Failed;
            
            internal int Skipped;

            
            internal void Candidate() { Candidates++; }

            
            internal void Outcome(int patchEntryReturn)
            {
                if (patchEntryReturn == 0) Ok++; else Failed++;
            }

            
            internal void Skip() { Skipped++; }

            
            internal bool Balanced { get { return Ok + Failed + Skipped == Candidates; } }

            
            internal string Tally() { return InstallTally(Candidates, Ok, Failed, Skipped); }
        }

        
        internal static bool InstalledOk(int success) { return success > 0; }

        
        
        
        











        internal static string MultiSelectLine(int selected, int hubBuilt, int healed, int completed, int failed)
        {
            if (selected <= 0) return "";
            var sb = new System.Text.StringBuilder(96);
            sb.Append("本次多选：已选 ").Append(selected).Append(" 项");
            sb.Append(" ｜ 决策 Hub 已开工 ").Append(hubBuilt < 0 ? 0 : hubBuilt).Append(" 项");
            if (healed > 0 || failed > 0)
                sb.Append(" ｜ 已补建 ").Append(healed).Append(" 项")
                  .Append("（其余受决策 Hub 单出边限制，已逐城补挂施工效果）");
            else if (hubBuilt >= selected)
                sb.Append(" ｜ 全部已开工，无需补建");
            else
                sb.Append(" ｜ 本轮无需补建");
            if (completed > 0) sb.Append(" ｜ 判定已建成 ").Append(completed).Append(" 项");
            if (failed > 0) sb.Append(" ｜ ⚠ 补写未生效 ").Append(failed).Append(" 项（详见日志）");
            return sb.ToString();
        }
    }
}
