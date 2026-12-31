









































using System;
using System.Collections.Generic;
using System.Text;
using Oikonomia.PagedDecision;
using Suzerain.Shared;

namespace Oikonomia
{
    
    internal enum PdVerdict
    {
        
        Noop = 0,
        
        SkipRootNull,
        
        SkipCorrupt,
        
        SkipAlready,
        
        RollbackPayloadItemset,
        






        RollbackPayloadSyntax,
        
        RollbackOutput,
        
        RollbackCount,
        
        Write
    }

    
    internal sealed class PdPlan
    {
        internal string Prop = "";
        internal string Marker = "";
        internal string Tag = "";
        internal string Payload = "";

        
        internal int PayloadItems = -1;
        
        internal int IntendedItems = -1;
        
        internal bool ItemsetMatches;
        
        internal int BaseItems = -1;
        
        internal int OutItems = -1;
        
        internal int BackItems = -1;
        
        internal bool ReadbackOk;
        
        internal bool MarkerInPayload;
        
        internal bool MarkerVisible;
        
        internal bool PrefixPreserved;
        
        internal bool TrailingPreserved;

        internal PdVerdict Verdict = PdVerdict.Noop;
        
        internal string Output;
        
        internal string Reason = "";

        internal bool Wrote { get { return Verdict == PdVerdict.Write; } }
    }

    
    internal static class PagedDecisionInjectCore
    {
        
        internal const string PanelRoot = "PagedDecisionPanelsDataJson";
        internal const string PageRoot = "CarouselChoicePageDataJson";
        
        internal const string OptionRoot = "CarouselChoiceOptionDataJson";

        
        internal const string TagPanel = "pagedpanel";
        internal const string TagPage = "pagedpage";
        

        internal const string TagOption = "pagedoption";

        
        internal static string PanelName { get { return PagedDecisionContent.PanelName; } }
        internal static string PageName { get { return PagedDecisionContent.PageName; } }
        internal static string PanelMarker { get { return PagedDecisionContract.PanelMarker; } }
        internal static string PageMarker { get { return PagedDecisionContract.PageMarker; } }

        
        internal static string StoryPackNeedle
        {
            get { return "\"StoryPacks\":[\"" + StoryPackPolicy.MainPack + "\"]"; }
        }

        
        
        

        










        internal static List<string> ValidateContent()
        {
            var errs = new List<string>();

            
            try
            {
                var d2 = PagedDecisionContent.Validate(null, null, null);
                if (d2 != null) errs.AddRange(d2);
            }
            catch (Exception e)
            {
                errs.Add("validate-threw " + e.GetType().Name + ": " + e.Message);
            }

            
            try
            {
                string panelPayload = PagedDecisionContent.BuildPanelItems();
                string pagePayload = PagedDecisionContent.BuildPageItems();
                int nPanel = PagedDecisionContent.Panels() == null ? -1 : PagedDecisionContent.Panels().Count;
                int nPage = PagedDecisionContent.Pages() == null ? -1 : PagedDecisionContent.Pages().Count;

                if (nPanel <= 0) errs.Add("payload: 面板内容为空（n=" + nPanel + "）");
                if (nPage <= 0) errs.Add("payload: 页面内容为空（n=" + nPage + "）");

                int hitPanel = CountOf(panelPayload, StoryPackNeedle);
                int hitPage = CountOf(pagePayload, StoryPackNeedle);
                if (hitPanel != nPanel)
                    errs.Add("S5.3: 面板 payload 里 StoryPacks 命中 " + hitPanel + " 次，期望 " + nPanel
                             + " 次 ⇒ 有条目 StoryPacks 不是 [\"" + StoryPackPolicy.MainPack + "\"]（硬约束③）");
                if (hitPage != nPage)
                    errs.Add("S5.3: 页面 payload 里 StoryPacks 命中 " + hitPage + " 次，期望 " + nPage
                             + " 次 ⇒ 有条目 StoryPacks 不是 [\"" + StoryPackPolicy.MainPack + "\"]（硬约束③）");

                
                if (!StoryPackPolicy.IsKnownPack(StoryPackPolicy.MainPack))
                    errs.Add("S5.3: StoryPackPolicy.MainPack='" + StoryPackPolicy.MainPack + "' 不在已知取值域内");
                var packs = StoryPackPolicy.BuildList(StoryPackPolicy.MainPack);
                if (StoryPackPolicy.NeedsRepair(packs))
                    errs.Add("S5.3: BuildList(MainPack) 为空 ⇒ 注入出去会被 FilterByCurrentStoryPack 静默丢掉");
                if (!StoryPackPolicy.IsUsable(packs, StoryPackPolicy.MainPack))
                    errs.Add("S5.3: IsUsable(BuildList(MainPack), MainPack) == false");
            }
            catch (Exception e)
            {
                errs.Add("payload-selfcheck-threw " + e.GetType().Name + ": " + e.Message);
            }

            return errs;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        









        internal static PdPlan Decide(string prop, string marker, string tag,
                                      string payload, int intendedItems, string input)
        {
            var p = new PdPlan
            {
                Prop = prop ?? "",
                Marker = marker ?? "",
                Tag = tag ?? "",
                Payload = payload,
                IntendedItems = intendedItems
            };

            
            if (string.IsNullOrEmpty(payload) || payload.Trim().Length == 0)
            {
                p.Verdict = PdVerdict.Noop;
                p.Reason = "payload-empty";
                return p;
            }

            
            string synWhy;
            if (!PayloadSyntaxOk(payload, out synWhy))
            {
                p.Verdict = PdVerdict.RollbackPayloadSyntax;
                p.Reason = "payload-syntax(" + synWhy + ")";
                return p;
            }

            
            p.PayloadItems = RootJson.ItemCount(payload);
            p.ItemsetMatches = p.PayloadItems == intendedItems;
            if (!p.ItemsetMatches)
            {
                p.Verdict = PdVerdict.RollbackPayloadItemset;
                p.Reason = "payload-itemset-mismatch(exp=" + intendedItems + ",got=" + p.PayloadItems + ")";
                return p;
            }

            
            if (string.IsNullOrEmpty(input) || input.Trim().Length == 0)
            {
                p.Verdict = PdVerdict.SkipRootNull;
                p.Reason = "root-null";
                return p;
            }
            if (!RootJson.IsWellFormed(input))
            {
                
                p.Verdict = PdVerdict.SkipCorrupt;
                p.Reason = "input-corrupt";
                return p;
            }

            
            if (input.IndexOf(marker, StringComparison.Ordinal) >= 0)
            {
                p.Verdict = PdVerdict.SkipAlready;
                p.BaseItems = RootJson.ItemCount(input);
                p.Reason = "already-present";
                return p;
            }

            p.BaseItems = RootJson.ItemCount(input);

            
            string outp = RootJson.AppendItems(input, payload);

            
            if (!RootJson.IsWellFormed(outp))
            {
                p.Verdict = PdVerdict.RollbackOutput;
                p.Reason = "output-corrupt";
                return p;
            }
            p.OutItems = RootJson.ItemCount(outp);
            if (p.OutItems != p.BaseItems + p.PayloadItems)
            {
                p.Verdict = PdVerdict.RollbackCount;
                p.Reason = "count-mismatch(exp=+" + p.PayloadItems + ",got=+" + (p.OutItems - p.BaseItems) + ")";
                return p;
            }

            
            p.PrefixPreserved = PrefixPreserved(input, outp);
            p.TrailingPreserved = TrailingPreserved(input, outp);
            if (!p.PrefixPreserved || !p.TrailingPreserved)
            {
                
                p.Verdict = PdVerdict.RollbackOutput;
                p.Reason = "shape-changed(prefix=" + p.PrefixPreserved + ",trailing=" + p.TrailingPreserved + ")";
                return p;
            }

            p.Output = outp;
            p.Verdict = PdVerdict.Write;
            p.Reason = "ok";
            return p;
        }

        



        internal static PdPlan ConfirmReadback(PdPlan plan, string back)
        {
            if (plan == null) return null;
            if (plan.Verdict != PdVerdict.Write) return plan;

            
            
            
            
            plan.ReadbackOk = string.Equals(back, plan.Output, StringComparison.Ordinal)
                              && RootJson.IsWellFormed(back)
                              && RootJson.ItemCount(back) == plan.OutItems;
            plan.BackItems = string.IsNullOrEmpty(back) ? -1 : RootJson.ItemCount(back);

            
            
            plan.MarkerInPayload = plan.Payload != null
                                   && plan.Payload.IndexOf(plan.Marker, StringComparison.Ordinal) >= 0;
            plan.MarkerVisible = !plan.MarkerInPayload
                                 || (back != null && back.IndexOf(plan.Marker, StringComparison.Ordinal) >= 0);

            if (!plan.ReadbackOk || !plan.MarkerVisible)
            {
                plan.Verdict = plan.ReadbackOk ? PdVerdict.RollbackOutput : PdVerdict.RollbackCount;
                plan.Reason = "verify-fail(markerVisible=" + plan.MarkerVisible
                              + ",count=" + RootJson.ItemCount(back ?? "") + ",exp=" + plan.OutItems + ")";
            }
            return plan;
        }

        
        
        
        
        
        
        
        
        
        
        

        internal static bool PayloadSyntaxOk(string payload, out string why)
        {
            why = null;
            if (string.IsNullOrEmpty(payload)) { why = "empty"; return false; }

            int n = payload.Length;
            int i = 0;
            while (i < n && char.IsWhiteSpace(payload[i])) i++;
            if (i >= n || payload[i] != '[') { why = "no-open-bracket"; return false; }

            int obj = 0, arr = 0, elements = 0;
            bool inStr = false, esc = false;
            bool needElement = true;      

            for (; i < n; i++)
            {
                char c = payload[i];
                if (inStr)
                {
                    if (esc) esc = false;
                    else if (c == '\\') esc = true;
                    else if (c == '"') inStr = false;
                    continue;
                }
                if (c == '"') { inStr = true; continue; }
                if (char.IsWhiteSpace(c)) continue;

                bool topLevel = arr == 1 && obj == 0;

                if (c == '{')
                {
                    if (topLevel)
                    {
                        if (!needElement) { why = "missing-separator@" + i; return false; }
                        needElement = false;
                        elements++;
                    }
                    obj++;
                    continue;
                }
                if (c == '}') { obj--; if (obj < 0) { why = "unbalanced-close@" + i; return false; } continue; }
                if (c == '[') { arr++; continue; }
                if (c == ']') { arr--; if (arr < 0) { why = "unbalanced-square@" + i; return false; } continue; }
                if (c == ',')
                {
                    if (topLevel)
                    {
                        if (needElement) { why = "empty-element@" + i; return false; }
                        needElement = true;
                    }
                    continue;
                }
                if (topLevel) { why = "unexpected-top-level-char('" + c + "')@" + i; return false; }
            }

            if (obj != 0) { why = "unbalanced-objects(" + obj + ")"; return false; }
            if (arr != 0) { why = "unbalanced-arrays(" + arr + ")"; return false; }
            if (elements == 0) { why = "no-elements"; return false; }
            if (needElement) { why = "dangling-comma"; return false; }
            return true;
        }

        
        
        

        




        internal static bool PrefixPreserved(string input, string output)
        {
            if (input == null || output == null) return false;
            string trimmed = input.TrimEnd();
            if (trimmed.Length == 0) return false;

            
            
            
            
            int close = trimmed.LastIndexOf(']');
            if (close <= 0) return false;
            if (output.Length < close) return false;
            return string.CompareOrdinal(output, 0, input, 0, close) == 0;
        }

        


        internal static bool TrailingPreserved(string input, string output)
        {
            if (input == null || output == null) return false;
            string trimmed = input.TrimEnd();
            int tailStart = trimmed.Length;
            int tailLen = input.Length - tailStart;
            if (tailLen <= 0) return true;
            if (output.Length < tailLen) return false;
            return string.CompareOrdinal(output, output.Length - tailLen, input, tailStart, tailLen) == 0;
        }

        
        
        

        internal static string VerdictText(PdVerdict v)
        {
            switch (v)
            {
                case PdVerdict.Write: return "inject";
                case PdVerdict.Noop: return "noop";
                case PdVerdict.SkipRootNull: return "skip";
                case PdVerdict.SkipCorrupt: return "skip";
                case PdVerdict.SkipAlready: return "skip";
                default: return "ROLLBACK";
            }
        }

        internal static bool IsLoud(PdVerdict v)
        {
            
            
            return v != PdVerdict.Write && v != PdVerdict.Noop && v != PdVerdict.SkipRootNull;
        }

        internal static string LogLine(PdPlan p)
        {
            if (p == null) return "[OI][paged] plan=null";
            var sb = new StringBuilder(256);
            sb.Append("[OI][paged][").Append(p.Tag).Append(']');
            sb.Append(" root=").Append(p.Prop);
            sb.Append(" owner=OI");
            sb.Append(" verdict=").Append(VerdictText(p.Verdict));
            sb.Append(" reason=").Append(string.IsNullOrEmpty(p.Reason) ? "-" : p.Reason);

            if (p.Verdict == PdVerdict.Write)
            {
                sb.Append(" base=").Append(p.BaseItems);
                sb.Append(" +").Append(p.PayloadItems);
                sb.Append(" ->").Append(p.OutItems);
                sb.Append(" back=").Append(p.BackItems);
                sb.Append(" marker=").Append(p.Marker);
                sb.Append(" readback=").Append(p.ReadbackOk);
                sb.Append(" markerVisible=").Append(p.MarkerVisible);
                sb.Append(" prefixKept=").Append(p.PrefixPreserved);
                sb.Append(" trailingKept=").Append(p.TrailingPreserved);
                sb.Append(" ok=").Append(p.ReadbackOk && p.BackItems == p.OutItems
                                         && p.PrefixPreserved && p.TrailingPreserved
                                         && p.MarkerVisible);
            }
            else if (p.Verdict == PdVerdict.SkipAlready)
            {
                sb.Append(" items=").Append(p.BaseItems).Append(" marker=").Append(p.Marker).Append(" ok=true");
            }
            else
            {
                sb.Append(" wrote=false");
            }
            return sb.ToString();
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        internal static string OptionsAssumption(string pageName, string[] optionNames,
                                                 string optionRootJson, int optionTableItems)
        {
            var sb = new StringBuilder(320);
            sb.Append("[OI][paged][assume] page=").Append(pageName ?? "(null)");
            sb.Append(" optionTableItems=").Append(optionTableItems);
            int n = optionNames == null ? 0 : optionNames.Length;
            sb.Append(" options=").Append(n);

            int resolved = 0;
            if (optionNames != null)
            {
                for (int i = 0; i < optionNames.Length; i++)
                {
                    string name = optionNames[i];
                    int hits = string.IsNullOrEmpty(optionRootJson) || string.IsNullOrEmpty(name)
                        ? 0
                        : CountOf(optionRootJson, "\"" + name + "\"");
                    if (hits > 0) resolved++;
                    sb.Append(" | ").Append(name ?? "(null)").Append(" hits=").Append(hits);
                }
            }
            sb.Append(" | resolvedSTR=").Append(resolved).Append('/').Append(n);

            
            sb.Append(" || 假设：Options 的名字由**全局** CarouselChoiceOptionData 按名解析");
            sb.Append("；若面板出现但按钮不出现 ⇒ 先查这条假设（hits 全>0 而按钮缺 = 作用域假设不成立）");
            return sb.ToString();
        }

        



        internal static int CountOf(string haystack, string needle)
        {
            if (string.IsNullOrEmpty(haystack) || string.IsNullOrEmpty(needle)) return 0;
            int c = 0, i = 0;
            while ((i = haystack.IndexOf(needle, i, StringComparison.Ordinal)) >= 0)
            {
                c++;
                i += needle.Length;
            }
            return c;
        }
    }
}
