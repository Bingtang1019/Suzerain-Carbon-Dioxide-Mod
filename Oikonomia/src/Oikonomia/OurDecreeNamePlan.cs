using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    
















    internal static class OurDecreeNamePlan
    {
        
        internal const string NamePrefix = "Decree_OI_Our";

        


        internal const int DecreeCount = 64;

        
        internal static string NameOf(int index0)
        {
            return NamePrefix + (index0 + 1).ToString("D2", CultureInfo.InvariantCulture);
        }

        
        
        
        
        
        
        
        
        
        
        

        internal const int TaxCreditSlotIndex = 3;
        
        internal const int NewSlotFirstIndex = 32;
        
        internal const int NewSlotTierSize = 8;
        
        internal const int NewSlotTierFirstTurn = 2;
        
        internal const int NewSlotTierTurnStep = 2;

        
        internal static int HiddenUntilTurnNo(int index0)
        {
            if (index0 == TaxCreditSlotIndex) return 8;   
            if (index0 >= NewSlotFirstIndex && index0 < DecreeCount)
                return NewSlotTierFirstTurn
                    + ((index0 - NewSlotFirstIndex) / NewSlotTierSize) * NewSlotTierTurnStep;
            return -1;                                    
        }

        
        internal static int HiddenUntilStepNo(int index0)
        {
            return HiddenUntilTurnNo(index0) > 0 ? 1 : -1;
        }

        





        internal static int IndexOf(string decreeName)
        {
            if (string.IsNullOrEmpty(decreeName)) return -1;
            if (!decreeName.StartsWith(NamePrefix, StringComparison.Ordinal)) return -1;
            string tail = decreeName.Substring(NamePrefix.Length);
            if (tail.Length != 2) return -1;
            for (int k = 0; k < tail.Length; k++)
                if (tail[k] < '0' || tail[k] > '9') return -1;
            int oneBased;
            if (!int.TryParse(tail, NumberStyles.None, CultureInfo.InvariantCulture, out oneBased)) return -1;
            if (oneBased < 1 || oneBased > DecreeCount) return -1;
            
            
            if (!string.Equals(NameOf(oneBased - 1), decreeName, StringComparison.Ordinal)) return -1;
            return oneBased - 1;
        }

        



        internal static string TitleOf(string decreeName, string[] titles)
        {
            int i = IndexOf(decreeName);
            if (i < 0 || titles == null || i >= titles.Length) return null;
            string t = titles[i];
            return string.IsNullOrEmpty(t) ? null : t;
        }

        



        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            
            
            int gateCount = VoteGateCorePlan.AllDecreeNames().Length;
            if (DecreeCount != gateCount)
                errs.Add("OurDecreeNamePlan.DecreeCount=" + DecreeCount
                    + "（VoteGateCorePlan.AllDecreeNames().Length=" + gateCount + "）");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < DecreeCount; i++)
            {
                string n = NameOf(i);
                if (!string.Equals(n, VoteGateCorePlan.DecreeName(i + 1), StringComparison.Ordinal))
                    errs.Add("第 " + (i + 1) + " 条代号=" + n + "（门禁核心=" + VoteGateCorePlan.DecreeName(i + 1) + "）");
                if (!seen.Add(n)) errs.Add("代号重复：" + n);
                if (IndexOf(n) != i) errs.Add("往返失败：" + n + " ⇒ " + IndexOf(n) + "（应 " + i + "）");
                if (!string.Equals(VoteUiData.ShortDecree(n), "Our" + (i + 1).ToString("D2", CultureInfo.InvariantCulture),
                        StringComparison.Ordinal))
                    errs.Add("短名形态不对：" + n + " ⇒ " + VoteUiData.ShortDecree(n));
            }

            
            string[] reject =
            {
                null, "", "Our01", "Decree_OI_Our", "Decree_OI_Our0", "Decree_OI_Our006",
                "Decree_OI_Our00", "Decree_OI_Our65", "Decree_OI_OurXX", "Decree_OI_Our 6",
                "decree_oi_our06", "Decree_OI_Our06 ", " Decree_OI_Our06", "Decree_Base_01",
                "Decree_OI_Our06_x", "xDecree_OI_Our06",
            };
            for (int k = 0; k < reject.Length; k++)
                if (IndexOf(reject[k]) != -1)
                    errs.Add("拒绝表第 " + k + " 项被误认：" + (reject[k] ?? "(null)") + " ⇒ " + IndexOf(reject[k]));

            
            var fake = new string[DecreeCount];
            for (int i = 0; i < fake.Length; i++) fake[i] = "T" + i;
            if (!string.Equals(TitleOf(NameOf(5), fake), "T5", StringComparison.Ordinal))
                errs.Add("TitleOf(Our06)=" + (TitleOf(NameOf(5), fake) ?? "(null)") + "（应 T5）");
            if (TitleOf("Decree_Base_01", fake) != null) errs.Add("TitleOf(原版法令) 应为 null");
            if (TitleOf(NameOf(0), null) != null) errs.Add("TitleOf(null 表) 应为 null");
            var short_ = new string[DecreeCount - 1];
            for (int i = 0; i < short_.Length; i++) short_[i] = "S" + i;
            if (TitleOf(NameOf(DecreeCount - 1), short_) != null) errs.Add("TitleOf(表比索引短) 应为 null");
            var holey = new string[DecreeCount];
            for (int i = 0; i < holey.Length; i++) holey[i] = "H" + i;
            holey[3] = "";
            if (TitleOf(NameOf(3), holey) != null) errs.Add("TitleOf(空标题) 应为 null（不许显示空书名号）");

            
            {
                if (HiddenUntilTurnNo(TaxCreditSlotIndex) != 8)
                    errs.Add("税收抵免槽 HiddenUntilTurnNo=" + HiddenUntilTurnNo(TaxCreditSlotIndex) + "（应 8）");
                if (HiddenUntilStepNo(TaxCreditSlotIndex) != 1)
                    errs.Add("税收抵免槽 HiddenUntilStepNo=" + HiddenUntilStepNo(TaxCreditSlotIndex) + "（应 1）");
                for (int i = 0; i < DecreeCount; i++)
                {
                    int t = HiddenUntilTurnNo(i);
                    int s = HiddenUntilStepNo(i);
                    if (t > 0 && s <= 0)
                        errs.Add("第 " + (i + 1) + " 条 HiddenUntilTurnNo=" + t + " 但 StepNo=" + s + "（门控不生效）");
                    if (t <= 0 && s > 0)
                        errs.Add("第 " + (i + 1) + " 条 StepNo=" + s + " 但 HiddenUntilTurnNo=" + t);
                    if (i < NewSlotFirstIndex && i != TaxCreditSlotIndex && t != -1)
                        errs.Add("旧槽第 " + (i + 1) + " 条 HiddenUntilTurnNo=" + t + "（应 −1：既有可见性不许动）");
                }
                for (int tier = 0; tier < 4; tier++)
                {
                    int first = NewSlotFirstIndex + tier * NewSlotTierSize;
                    int last = first + NewSlotTierSize - 1;
                    int want = NewSlotTierFirstTurn + tier * NewSlotTierTurnStep;
                    if (HiddenUntilTurnNo(first) != want)
                        errs.Add("新槽第 " + (first + 1) + " 条 HiddenUntilTurnNo=" + HiddenUntilTurnNo(first) + "（应 " + want + "）");
                    if (HiddenUntilTurnNo(last) != want)
                        errs.Add("新槽第 " + (last + 1) + " 条 HiddenUntilTurnNo=" + HiddenUntilTurnNo(last) + "（应 " + want + "）");
                }
            }

            return errs;
        }
    }
}
