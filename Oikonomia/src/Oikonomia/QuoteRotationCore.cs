using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Oikonomia
{
    




    internal enum QuoteStatKind
    {
        
        Unknown = 0,
        
        Budget = 1,
        
        Wealth = 2,
    }

    



















    internal static class QuoteRotationCore
    {
        
        internal const int VariantCount = 3;

        

        








        internal static QuoteStatKind KindFromName(string nameInDatabase)
        {
            if (string.IsNullOrEmpty(nameInDatabase)) return QuoteStatKind.Unknown;
            if (IsBudgetName(nameInDatabase)) return QuoteStatKind.Budget;
            if (IsWealthName(nameInDatabase)) return QuoteStatKind.Wealth;
            return QuoteStatKind.Unknown;
        }

        
        internal static bool IsBudgetName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            if (name.IndexOf("Rizia", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            return name.IndexOf("GovernmentBudget", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("HUDStat_Budget", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        
        internal static bool IsWealthName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.IndexOf("PersonalWealth", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        

        











        internal static T PickFor<T>(QuoteStatKind owner, Func<T> budget, Func<T> wealth, T fallback)
        {
            switch (owner)
            {
                case QuoteStatKind.Budget:
                    return budget != null ? budget() : fallback;
                case QuoteStatKind.Wealth:
                    return wealth != null ? wealth() : fallback;
                default:
                    return fallback;   
            }
        }

        

        
        internal static int Normalize(int variant)
        {
            if (variant < 0 || variant >= VariantCount) return 0;
            return variant;
        }

        
        internal static int Advance(int variant)
        {
            return (Normalize(variant) + 1) % VariantCount;
        }

        

        









        internal static string BucketPrefix(QuoteStatKind owner)
        {
            switch (owner)
            {
                case QuoteStatKind.Budget: return "budget:";
                case QuoteStatKind.Wealth: return "wealth:";
                default: return "";
            }
        }

        internal static string AnimKey(string effectName, QuoteStatKind owner, string stable)
        {
            
            
            return BucketPrefix(owner) + (effectName ?? "") + "|" + (int)owner + "|" + (stable ?? "");
        }

        






        internal sealed class QuoteOwnerTexts
        {
            private string _budgetStyled = "";
            private string _budgetPlain = "";
            private string _wealthStyled = "";
            private string _wealthPlain = "";

            internal void SetStyled(QuoteStatKind owner, string styled)
            {
                if (owner == QuoteStatKind.Wealth) _wealthStyled = styled ?? ""; else _budgetStyled = styled ?? "";
            }

            internal void SetPlain(QuoteStatKind owner, string plain)
            {
                if (owner == QuoteStatKind.Wealth) _wealthPlain = plain ?? ""; else _budgetPlain = plain ?? "";
            }

            internal void Set(QuoteStatKind owner, string styled, string plain)
            {
                SetStyled(owner, styled);
                SetPlain(owner, plain);
            }

            internal string Styled(QuoteStatKind owner)
            {
                return owner == QuoteStatKind.Wealth ? _wealthStyled : _budgetStyled;
            }

            internal string Plain(QuoteStatKind owner)
            {
                return owner == QuoteStatKind.Wealth ? _wealthPlain : _budgetPlain;
            }

            
            internal void Clear()
            {
                _budgetStyled = _budgetPlain = _wealthStyled = _wealthPlain = "";
            }
        }

        








        internal static bool ShouldRestart(bool active, bool keyEqualsCurrent)
        {
            return !(active && keyEqualsCurrent);
        }

        

        
        internal static long CycleIndexOf(long tick, int cycle)
        {
            if (cycle <= 0) return 0;
            if (tick < 0) tick = 0;
            return tick / cycle;
        }

        
        internal static bool ShouldSwitch(long tick, int cycle, long previousCycleIndex)
        {
            return CycleIndexOf(tick, cycle) != previousCycleIndex;
        }
    }

    
    internal sealed class QuoteOwnerSlot
    {
        
        internal int Variant;

        internal QuoteOwnerSlot(int variant)
        {
            Variant = QuoteRotationCore.Normalize(variant);
        }
    }

    











    internal sealed class QuoteOwnerRegistry
    {
        
        private static readonly object NullKey = new object();

        private readonly Dictionary<object, QuoteOwnerSlot> _slots =
            new Dictionary<object, QuoteOwnerSlot>(4, ReferenceComparer.Instance);

        
        internal int Count { get { return _slots.Count; } }

        internal int VariantOf(object stat)
        {
            var slot = Find(stat);
            return slot == null ? 0 : slot.Variant;
        }

        
        internal void SetVariant(object stat, int variant)
        {
            var key = stat ?? NullKey;
            QuoteOwnerSlot slot;
            if (!_slots.TryGetValue(key, out slot))
            {
                slot = new QuoteOwnerSlot(variant);
                _slots[key] = slot;
                return;
            }
            slot.Variant = QuoteRotationCore.Normalize(variant);
        }

        
        internal void Forget(object stat)
        {
            var key = stat ?? NullKey;
            QuoteOwnerSlot slot;
            if (_slots.TryGetValue(key, out slot)) _slots.Remove(key);
        }

        private QuoteOwnerSlot Find(object stat)
        {
            QuoteOwnerSlot slot;
            return _slots.TryGetValue(stat ?? NullKey, out slot) ? slot : null;
        }

        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            internal static readonly ReferenceComparer Instance = new ReferenceComparer();

            public new bool Equals(object x, object y) { return ReferenceEquals(x, y); }

            public int GetHashCode(object obj) { return RuntimeHelpers.GetHashCode(obj); }
        }
    }
}
