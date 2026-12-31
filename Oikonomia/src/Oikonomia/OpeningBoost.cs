


















































using System;
using System.Text;

namespace Oikonomia
{
    
    internal enum OpeningTri
    {
        
        Unknown = 0,
        
        False = 1,
        
        True = 2,
    }

    
    internal struct OpeningReading
    {
        public OpeningTri DeyrPoor;
        public OpeningTri HolsordMiddle;
        public OpeningTri LachavenRich;

        public static OpeningReading Of(OpeningTri deyr, OpeningTri holsord, OpeningTri lachaven)
        {
            return new OpeningReading { DeyrPoor = deyr, HolsordMiddle = holsord, LachavenRich = lachaven };
        }

        public static OpeningReading All(OpeningTri v)
        {
            return Of(v, v, v);
        }

        
        public static readonly OpeningReading AllFalse = All(OpeningTri.False);
        
        public static readonly OpeningReading AllUnknown = All(OpeningTri.Unknown);

        
        public string Describe()
        {
            return "Deyr=" + (int)DeyrPoor + " Holsord=" + (int)HolsordMiddle + " Lachaven=" + (int)LachavenRich;
        }
    }

    



    internal enum OpeningTick
    {
        
        LuaInstruction = 0,
        
        SkipPrologueConfirm = 1,
        
        SettledProbe = 2,
    }

    






    internal enum OpeningPhase
    {
        
        Idle = 0,
        
        Unverified = 1,
        
        Watch = 2,
        
        Settled = 3,
    }

    
    internal enum WriteVerdict
    {
        
        Applied = 0,
        
        Unchanged = 1,
        
        Unreadable = 2,
    }

    
    internal sealed class OpeningPlan
    {
        public OpeningPhase PhaseBefore;
        public OpeningPhase PhaseAfter;

        
        public int Tier = OpeningBoost.TierNone;
        public string TierKey = "";

        public bool PayWealth;
        public int WealthDelta;
        public bool PayBudget;
        public int BudgetDelta;

        
        public bool Changed;
        
        public bool Talk;
        public string Note = "";

        
        public bool ViaCatchUp;

        public bool AnyPay { get { return PayWealth || PayBudget; } }
    }

    
    internal struct OpeningCfg
    {
        
        public int BudgetDelta;
        
        public bool CatchUpOn;

        public static OpeningCfg Of(int budgetDelta)
        {
            return new OpeningCfg { BudgetDelta = budgetDelta < 0 ? 0 : budgetDelta };
        }

        public static OpeningCfg Of(int budgetDelta, bool catchUpOn)
        {
            return new OpeningCfg { BudgetDelta = budgetDelta < 0 ? 0 : budgetDelta, CatchUpOn = catchUpOn };
        }
    }

    


    internal sealed class OpeningBoost
    {
        
        public const int TierUnknown = -1;
        public const int TierNone = 0;
        public const int TierDeyr = 1;
        public const int TierHolsord = 2;
        public const int TierLachaven = 3;

        public const string KeyDeyr = "Deyr_Poor";
        public const string KeyHolsord = "Holsord_Middle";
        public const string KeyLachaven = "Lachaven_Rich";

        
        public const int Unreadable = int.MinValue;

        
        private OpeningPhase _phase = OpeningPhase.Idle;

        
        private int _tierPaid;

        
        private int _owedBudget;

        private bool _paidWealth;
        private bool _paidBudget;

        
        private bool _catchUpDone;
        
        private bool _lastPayWasCatchUp;

        private int _quiet;

        
        public OpeningPhase Phase { get { return _phase; } }
        public bool PaidWealth { get { return _paidWealth; } }
        public bool PaidBudget { get { return _paidBudget; } }
        
        public int PaidTier { get { return _tierPaid; } }
        public string PaidReason { get { return _tierPaid == 0 ? "" : KeyOf(_tierPaid); } }
        
        public bool OwesWealth { get { return _tierPaid > 0 && !_paidWealth; } }
        
        public bool OwesBudget { get { return _tierPaid > 0 && _owedBudget > 0 && !_paidBudget; } }

        public string Describe()
        {
            return "phase=" + _phase + " 档位=" + (_tierPaid == 0 ? "（未定）" : KeyOf(_tierPaid))
                 + " 财富已发=" + _paidWealth + " 预算已发=" + _paidBudget
                 + " 预算额=" + _owedBudget + " 补发已锁=" + _catchUpDone
                 + (OwesWealth || OwesBudget ? " 欠账=有" : " 欠账=无");
        }

        

        
        public void Reset()
        {
            _phase = OpeningPhase.Idle;
            _tierPaid = 0;
            _owedBudget = 0;
            _paidWealth = false;
            _paidBudget = false;
            _catchUpDone = false;
            _lastPayWasCatchUp = false;
            _quiet = 0;
        }

        




        public void BeginLoad(string entry)
        {
            _phase = OpeningPhase.Idle;
            _tierPaid = 0;
            _owedBudget = 0;
            _paidWealth = false;
            _paidBudget = false;
            _lastPayWasCatchUp = false;
            _quiet = 0;
            
        }

        
        public void BeginNewCampaign()
        {
            BeginLoad(L10n.T("新战役", "New Campaign"));
        }

        

        
        public static int TierOf(OpeningReading r)
        {
            if (r.LachavenRich == OpeningTri.True) return TierLachaven;
            if (r.HolsordMiddle == OpeningTri.True) return TierHolsord;
            if (r.DeyrPoor == OpeningTri.True) return TierDeyr;
            if (r.LachavenRich == OpeningTri.Unknown
                || r.HolsordMiddle == OpeningTri.Unknown
                || r.DeyrPoor == OpeningTri.Unknown) return TierUnknown;
            return TierNone;
        }

        
        public static bool AllDefinitelyFalse(OpeningReading r)
        {
            return r.DeyrPoor == OpeningTri.False
                && r.HolsordMiddle == OpeningTri.False
                && r.LachavenRich == OpeningTri.False;
        }

        public static string KeyOf(int tier)
        {
            switch (tier)
            {
                case TierDeyr: return KeyDeyr;
                case TierHolsord: return KeyHolsord;
                case TierLachaven: return KeyLachaven;
                default: return "";
            }
        }

        
        public static int WealthDeltaOf(int tier)
        {
            switch (tier)
            {
                case TierDeyr: return 1;
                case TierHolsord: return 2;
                case TierLachaven: return 3;
                default: return 0;
            }
        }

        
        public static WriteVerdict VerdictOf(int before, int after)
        {
            if (before == Unreadable || after == Unreadable) return WriteVerdict.Unreadable;
            return after != before ? WriteVerdict.Applied : WriteVerdict.Unchanged;
        }

        public static string VerdictText(WriteVerdict v)
        {
            switch (v)
            {
                case WriteVerdict.Applied: return L10n.T("回读一致", "readback consistent");
                case WriteVerdict.Unchanged: return L10n.T("回读不一致（值没动）", "readback inconsistent (value unchanged)");
                default: return L10n.T("回读不到（三态 Unknown，判不出来）", "readback unavailable (three-state Unknown, cannot be determined)");
            }
        }

        public static string Num(int v)
        {
            return v == Unreadable ? L10n.T("未读到", "not read") : v.ToString();
        }

        
        public static string FormatWealthLog(int delta, string tierKey, int before, int after, bool callOk, WriteVerdict v)
        {
            var sb = new StringBuilder();
            sb.Append("★ R1 补发 +").Append(delta);
            if (!string.IsNullOrEmpty(tierKey)) sb.Append("（档位=").Append(tierKey).Append("）");
            sb.Append(" 前=").Append(Num(before));
            sb.Append(" 后=").Append(Num(after));
            sb.Append(" ok=").Append(callOk ? "True" : "False");
            sb.Append("｜").Append(VerdictText(v));
            return sb.ToString();
        }

        
        public static string FormatBudgetLog(int delta, string where, int before, int after, bool callOk, WriteVerdict v)
        {
            var sb = new StringBuilder();
            sb.Append("★ 开局政府预算 +").Append(delta);
            if (!string.IsNullOrEmpty(where)) sb.Append("（时机=").Append(where).Append("）");
            sb.Append(" 前=").Append(Num(before));
            sb.Append(" 后=").Append(Num(after));
            sb.Append(" ok=").Append(callOk ? "True" : "False");
            sb.Append("｜").Append(VerdictText(v));
            return sb.ToString();
        }

        

        




        public OpeningPlan Observe(OpeningReading r, OpeningCfg cfg, OpeningTick tick,
                                   string luaText, string source)
        {
            var p = new OpeningPlan();
            p.PhaseBefore = _phase;

            int tier = TierOf(r);
            p.Tier = tier;
            p.TierKey = KeyOf(tier);

            
            if (tier == TierUnknown)
            {
                
                _phase = OpeningPhase.Unverified;
                p.Talk = _quiet++ < 1;
                p.Note = L10n.T("读数不完整（", "incomplete reading (") + r.Describe() + L10n.T("）⇒ 判不出档位：不武装、不发放", ") => cannot determine the tier: no arming, no payout");
            }
            else if (tier == TierNone)
            {
                
                _phase = OpeningPhase.Watch;
            }
            else if (_phase == OpeningPhase.Watch)
            {
                
                _tierPaid = tier;
                _owedBudget = cfg.BudgetDelta;
                _phase = OpeningPhase.Settled;
                p.Changed = true;
                p.Talk = true;
                p.Note = L10n.T("见证出身翻转 ⇒ 定档=", "witnessed origin flip => tier set=") + p.TierKey
                       + L10n.T("（来自 ", " (from ") + SourceName(tick) + "）";
            }
            else if (_phase != OpeningPhase.Settled)
            {
                
                
                
                p.Talk = _quiet++ < 1;
                p.Note = L10n.T("档位已成立（", "tier already established (") + p.TierKey + L10n.T("）但本跳没见它从「全假」变真 ⇒ 不发放", ") but this tick did not see it turn from \"all false\" to true => no payout")
                       + L10n.T("（读档重复不重复加钱的代价；老档补发请开 [Wealth] OpeningCatchUp）", " (the price of ensuring a reload never pays twice; for old saves, enable [Wealth] OpeningCatchUp)");
            }

            
            if (_tierPaid > 0 && !_paidWealth)
            {
                p.PayWealth = true;
                p.WealthDelta = WealthDeltaOf(_tierPaid);
                _paidWealth = true;                 
                _lastPayWasCatchUp = false;
            }
            if (_tierPaid > 0 && _owedBudget > 0 && !_paidBudget)
            {
                p.PayBudget = true;
                p.BudgetDelta = _owedBudget;
                _paidBudget = true;
                _lastPayWasCatchUp = false;
            }

            
            if (p.AnyPay) return Finish(p, tick);
            if (tick != OpeningTick.SettledProbe) return Finish(p, tick);
            if (!cfg.CatchUpOn || _catchUpDone) return Finish(p, tick);
            if (_tierPaid > 0) return Finish(p, tick);      
            _catchUpDone = true;
            int d = WealthDeltaOf(tier);
            if (d > 0)
            {
                p.PayWealth = true;
                p.WealthDelta = d;
                p.ViaCatchUp = true;
                p.Changed = true;
                p.Talk = true;
                _paidWealth = true;
                _lastPayWasCatchUp = true;
                p.Note = L10n.T("旧存档补发 R1 +", "old-save catch-up R1 +") + d + L10n.T("（档位=", " (tier=") + p.TierKey + L10n.T("，每进程一次）", ", once per process)");
            }
            else if (tier == TierNone)
            {
                p.Talk = _quiet++ < 1;
                p.Note = L10n.T("旧存档补发：三档全假 ⇒ 序章未选，不需要补发（新战役那一笔会自动发）", "old-save catch-up: all three tiers false => prologue not chosen, no catch-up needed (the payment for a new campaign is issued automatically)");
            }
            return Finish(p, tick);
        }

        private OpeningPlan Finish(OpeningPlan p, OpeningTick tick)
        {
            p.PhaseAfter = _phase;
            return p;
        }

        private static string SourceName(OpeningTick tick)
        {
            switch (tick)
            {
                case OpeningTick.LuaInstruction: return L10n.T("Lua 语句后", "After Lua statement");
                case OpeningTick.SkipPrologueConfirm: return L10n.T("跳过序章确认", "Skip prologue confirmation");
                default: return L10n.T("落点探针", "settlement probe");
            }
        }

        

        




        public bool RevokeWealthIfNothingWritten(bool callOk, int before, int after)
        {
            if (!_paidWealth) return false;
            if (before == Unreadable || after == Unreadable) return false;
            if (after != before) return false;
            _paidWealth = false;
            if (_lastPayWasCatchUp)
            {
                _catchUpDone = false;        
                _lastPayWasCatchUp = false;
            }
            return true;
        }

        
        public bool RevokeBudgetIfNothingWritten(bool callOk, int before, int after)
        {
            if (!_paidBudget) return false;
            if (before == Unreadable || after == Unreadable) return false;
            if (after != before) return false;
            _paidBudget = false;
            return true;
        }
    }
}
