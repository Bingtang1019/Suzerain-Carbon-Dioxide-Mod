
























using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using Suzerain.Shared;

namespace Oikonomia.PagedDecision
{
    
    internal sealed class PagedDecisionPanelSpec
    {
        
        public string NameInDatabase;
        
        public string Id;
        
        public string Path;

        public string Title;
        public string Description;

        
        public List<string> Pages = new List<string>();

        public string PanelCounterText = "";
        public string PanelCounterVariable = "";
        public string PanelBarText = "";
        public string PanelBarVariable = "";
        
        public int PanelBarMin = PagedDecisionContract.PanelBarMinValue;
        
        public int PanelBarMax = PagedDecisionContract.PanelBarMaxValue;
        
        public bool PreventFinishOnNoChange = false;
        
        public string PagedDecisionPanelOnFinish = "";
        
        public string ConversationOnFinish = "";
    }

    
    internal sealed class CarouselChoicePageSpec
    {
        public string NameInDatabase;
        
        public string Id;
        public string Path;

        public string Title;
        



        public List<string> Options = new List<string>();
        




        public string ImagePath = "";
    }

    
    internal sealed class PagedDecisionBuildOptions
    {
        
        public string StoryPack = StoryPackPolicy.MainPack;

        







        public System.Collections.Generic.List<string> StoryPacks = null;

        public string DefaultPanelPath = "Sordland/Paged Decision Panels/OI Probe";
        public string DefaultPagePath = "Sordland/Paged Decision Panels/OI Probe/Probe";
    }

    
    internal static class PagedDecisionModel
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = false
        };

        
        
        

        
        internal static string BuildPanelItems(IEnumerable<PagedDecisionPanelSpec> specs, PagedDecisionBuildOptions opt)
        {
            var list = (specs ?? Enumerable.Empty<PagedDecisionPanelSpec>())
                .Where(s => s != null)
                .Select(s => ToPanelObject(s, opt))
                .ToArray();
            if (list.Length == 0) return "[]";
            return "[" + string.Join(",", list.Select(x => JsonSerializer.Serialize(x, JsonOptions))) + "]";
        }

        
        internal static string PanelElement(PagedDecisionPanelSpec s, PagedDecisionBuildOptions opt)
        {
            return JsonSerializer.Serialize(ToPanelObject(s, opt), JsonOptions);
        }

        
        internal static object ToPanelObject(PagedDecisionPanelSpec s, PagedDecisionBuildOptions opt)
        {
            if (s == null) throw new ArgumentNullException("s");
            var o = opt ?? new PagedDecisionBuildOptions();
            var name = s.NameInDatabase;
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("PagedDecisionModel: 面板条目 NameInDatabase 为空 —— 它是唯一业务键。");

            var packs = (o.StoryPacks != null && o.StoryPacks.Count > 0)
                ? new System.Collections.Generic.List<string>(
                      System.Linq.Enumerable.Where(o.StoryPacks, StoryPackPolicy.IsKnownPack))
                : StoryPackPolicy.BuildList(o.StoryPack);
            if (packs.Count == 0)
            {
                throw new InvalidOperationException(
                    "PagedDecisionModel: StoryPack='" + (o.StoryPack ?? "(null)") + "' 不在已知取值域 "
                    + string.Join("/", StoryPackPolicy.KnownPacks)
                    + " 内 => StoryPacks 会是空数组 => 每次读取都被 FilterByCurrentStoryPack 静默丢掉（硬约束③）。");
            }

            return new
            {
                Id = string.IsNullOrWhiteSpace(s.Id) ? PagedDecisionIds.ForPanel(name) : s.Id,
                Path = string.IsNullOrWhiteSpace(s.Path) ? o.DefaultPanelPath : s.Path,
                IsWIP = false,                       
                Notes = "",
                NameInDatabase = name,
                AppBundleProperties = new { StoryPacks = packs.ToArray() },
                PagedDecisionPanelProperties = new
                {
                    
                    Pages = (s.Pages ?? new List<string>()).Where(p => p != null).ToArray(),
                    Title = s.Title ?? "",
                    Description = s.Description ?? "",
                    PanelBarMax = s.PanelBarMax,
                    PanelBarMin = s.PanelBarMin,
                    PanelBarText = s.PanelBarText ?? "",
                    PanelBarVariable = s.PanelBarVariable ?? "",
                    PanelCounterText = s.PanelCounterText ?? "",
                    PanelCounterVariable = s.PanelCounterVariable ?? "",
                    PreventFinishOnNoChange = s.PreventFinishOnNoChange,
                    PagedDecisionPanelOnFinish = s.PagedDecisionPanelOnFinish ?? "",
                    ConversationOnFinish = s.ConversationOnFinish ?? ""
                }
            };
        }

        
        
        

        






        internal sealed class CarouselChoiceOptionSpec
        {
            public string Id;                 
            public string Path;
            public string NameInDatabase;
            public string Title;
            public string Condition = "";     
            public string Description = "";
            public string Instruction = "";   
            public int PanelBarIncrement;     
            public int PanelCounterIncrement; 
        }

        
        internal static string OptionElement(CarouselChoiceOptionSpec s, PagedDecisionBuildOptions opt)
        {
            return JsonSerializer.Serialize(ToOptionObject(s, opt), JsonOptions);
        }

        internal static string BuildOptionItems(IEnumerable<CarouselChoiceOptionSpec> specs, PagedDecisionBuildOptions opt)
        {
            var list = (specs ?? Enumerable.Empty<CarouselChoiceOptionSpec>())
                .Where(s => s != null)
                .Select(s => ToOptionObject(s, opt))
                .ToArray();
            if (list.Length == 0) return "[]";
            return "[" + string.Join(",", list.Select(x => JsonSerializer.Serialize(x, JsonOptions))) + "]";
        }

        
        internal static object ToOptionObject(CarouselChoiceOptionSpec s, PagedDecisionBuildOptions opt)
        {
            if (s == null) throw new ArgumentNullException("s");
            var o = opt ?? new PagedDecisionBuildOptions();
            var name = s.NameInDatabase;
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("PagedDecisionModel: 选项条目 NameInDatabase 为空。");

            var packs = (o.StoryPacks != null && o.StoryPacks.Count > 0)
                ? new System.Collections.Generic.List<string>(
                      System.Linq.Enumerable.Where(o.StoryPacks, StoryPackPolicy.IsKnownPack))
                : StoryPackPolicy.BuildList(o.StoryPack);
            if (packs.Count == 0)
            {
                throw new InvalidOperationException(
                    "PagedDecisionModel: StoryPack='" + (o.StoryPack ?? "(null)") + "' 不在已知取值域内"
                    + " => StoryPacks 会空（硬约束③）。");
            }

            return new
            {
                Id = string.IsNullOrWhiteSpace(s.Id) ? PagedDecisionIds.ForOption(name) : s.Id,
                Path = string.IsNullOrWhiteSpace(s.Path) ? o.DefaultPagePath : s.Path,
                IsWIP = false,
                Notes = "",
                NameInDatabase = name,
                AppBundleProperties = new { StoryPacks = packs.ToArray() },
                CarouselChoiceOptionProperties = new
                {
                    Title = s.Title ?? "",
                    Condition = s.Condition ?? "",
                    Description = s.Description ?? "",
                    Instruction = s.Instruction ?? "",
                    PanelBarIncrement = s.PanelBarIncrement,
                    PanelCounterIncrement = s.PanelCounterIncrement
                }
            };
        }

        internal static string BuildPageItems(IEnumerable<CarouselChoicePageSpec> specs, PagedDecisionBuildOptions opt)
        {
            var list = (specs ?? Enumerable.Empty<CarouselChoicePageSpec>())
                .Where(s => s != null)
                .Select(s => ToPageObject(s, opt))
                .ToArray();
            if (list.Length == 0) return "[]";
            return "[" + string.Join(",", list.Select(x => JsonSerializer.Serialize(x, JsonOptions))) + "]";
        }

        
        internal static string PageElement(CarouselChoicePageSpec s, PagedDecisionBuildOptions opt)
        {
            return JsonSerializer.Serialize(ToPageObject(s, opt), JsonOptions);
        }

        
        internal static object ToPageObject(CarouselChoicePageSpec s, PagedDecisionBuildOptions opt)
        {
            if (s == null) throw new ArgumentNullException("s");
            var o = opt ?? new PagedDecisionBuildOptions();
            var name = s.NameInDatabase;
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("PagedDecisionModel: 页面条目 NameInDatabase 为空 —— 它是唯一业务键。");

            var packs = (o.StoryPacks != null && o.StoryPacks.Count > 0)
                ? new System.Collections.Generic.List<string>(
                      System.Linq.Enumerable.Where(o.StoryPacks, StoryPackPolicy.IsKnownPack))
                : StoryPackPolicy.BuildList(o.StoryPack);
            if (packs.Count == 0)
            {
                throw new InvalidOperationException(
                    "PagedDecisionModel: StoryPack='" + (o.StoryPack ?? "(null)") + "' 不在已知取值域内"
                    + " => StoryPacks 会空（硬约束③）。");
            }

            return new
            {
                Id = string.IsNullOrWhiteSpace(s.Id) ? PagedDecisionIds.ForPage(name) : s.Id,
                Path = string.IsNullOrWhiteSpace(s.Path) ? o.DefaultPagePath : s.Path,
                IsWIP = false,
                Notes = "",
                NameInDatabase = name,
                AppBundleProperties = new { StoryPacks = packs.ToArray() },
                CarouselChoicePageProperties = new
                {
                    Title = s.Title ?? "",
                    Options = (s.Options ?? new List<string>()).Where(p => p != null).ToArray(),
                    ImagePath = s.ImagePath ?? ""
                }
            };
        }

        
        
        
        
        
        
        
        
        

        
        internal static string WrapDocument(string elementArrayJson)
        {
            var inner = string.IsNullOrWhiteSpace(elementArrayJson) ? "[]" : elementArrayJson.Trim();
            if (inner.Length < 2 || inner[0] != '[' || inner[inner.Length - 1] != ']')
            {
                throw new InvalidOperationException(
                    "PagedDecisionModel.WrapDocument: 入参必须是元素数组文本 \"[…]\"，实得 '"
                    + (inner.Length > 60 ? inner.Substring(0, 60) + "…" : inner) + "'。");
            }
            if (inner.Length >= 2 && inner[1] == '[')
            {
                throw new InvalidOperationException(
                    "PagedDecisionModel.WrapDocument: 入参本身已是嵌套数组（0.2.0 事故形态），拒绝包装。");
            }
            return "{\"items\":" + inner + "}";
        }

        
        internal static List<string> ObjectKeys(string json)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(json)) return result;
            using (var doc = JsonDocument.Parse(json))
            {
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return result;
                foreach (var p in doc.RootElement.EnumerateObject()) result.Add(p.Name);
            }
            return result;
        }
    }
}
