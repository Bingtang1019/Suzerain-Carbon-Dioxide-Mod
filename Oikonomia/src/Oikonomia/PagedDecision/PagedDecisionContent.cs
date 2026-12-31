























using System;
using System.Collections.Generic;
using Suzerain.Shared;

namespace Oikonomia.PagedDecision
{
    
    internal static class PagedDecisionContent
    {
        
        internal const string PanelName = PagedDecisionContract.PanelMarker + "DecisionProbe";
        internal const string PageName = PagedDecisionContract.PageMarker + "DecisionProbe";

        
        internal const string PanelPath = "Sordland/Paged Decision Panels/OI Probe";
        internal const string PagePath = "Sordland/Paged Decision Panels/OI Probe/Probe";

        
        
        
        internal static string PanelTitle { get { return ModDisplayName(); } }
        





        internal static string ModDisplayName()
        {
            try
            {
                var asm = typeof(PagedDecisionContent).Assembly;
                var attrs = asm.GetCustomAttributes(
                    typeof(System.Reflection.AssemblyProductAttribute), false);
                if (attrs != null && attrs.Length > 0)
                {
                    var prod = ((System.Reflection.AssemblyProductAttribute)attrs[0]).Product;
                    if (!string.IsNullOrWhiteSpace(prod)) return prod;
                }
                return asm.GetName().Name;
            }
            catch { return "Oikonomia"; }
        }

        




        internal static string ModShortName()
        {
            try
            {
                var n = typeof(PagedDecisionContent).Assembly.GetName().Name;
                return string.IsNullOrWhiteSpace(n) ? "Oikonomia" : n;
            }
            catch { return "Oikonomia"; }
        }

        






        internal static string PanelDescription()
        {
            return
                
                "您正在游玩的是" + ModDisplayName() + "模组——隶属于伊扎（Iza）大学开发组下的，由二氧化碳与蔗糖溶液所开发的Carbon-Dioxide_Mods整合包。" + "\n\n"
                + "出于单个决策模板所能表述的文本量有限，我们长话短说：" + "\n\n"
                
                
                
                
                + "当前模组版本为" + VersionInfo.PluginVersion + "，这是一个中间版本，不代表最终品质。该模组在《Suzerain》3.1.0.1.175上基于BepInEx6.0.0-be.788的IL2CPP环境所开发。"
                + "当前版本为" + RuntimeEnv.GameVersionOrFallback() + "，当前环境为" + RuntimeEnv.EnvNoteOrFallback() + "。" + "\n\n"
                + "新增文本为基于原版设定的个人扩展，不应当被视作原版设定本身。" + "\n\n"
                
                + ModShortName() + "（及其他 Carbon-Dioxide-Mod 整合包内的模组）完全免费且基于 GPLv3 协议所分发。如果您通过某种付费渠道所得到之，请质询对应个体，与开发者无关——如果您真的存有某种强烈的付费冲动，可将其用于个人生活方面，而不是从付费渠道购买本应免费分发的该模组。" + "\n\n"
                + "我们希望您能享受这个模组，就如我们制作它时一样。";
        }
        internal const string PageTitle = "关于本模组";

        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const string FabricatedImagePath = "OI/PagedDecision/announce";

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
                
        
        
        
        
        
        
        internal const string OptionNameAck = "Option_OI_Announce_Ack";
        internal const string OptionNameRead = "Option_OI_Announce_Read";

        internal static readonly string[] ProbeOptions =
        {
            OptionNameAck,
            OptionNameRead
        };

        internal static PagedDecisionBuildOptions BuildOptions()
        {
            return new PagedDecisionBuildOptions
            {
                StoryPack = StoryPackPolicy.MainPack,     
                DefaultPanelPath = PanelPath,
                DefaultPagePath = PagePath
            };
        }

        
        internal static List<PagedDecisionPanelSpec> Panels()
        {
            return new List<PagedDecisionPanelSpec>
            {
                new PagedDecisionPanelSpec
                {
                    NameInDatabase = PanelName,
                    Id = null,               
                    Path = PanelPath,
                    Title = PanelTitle,
                    Description = PanelDescription(),
                    Pages = new List<string> { PageName },
                    PanelCounterText = "",
                    PanelCounterVariable = "",
                    PanelBarText = "",
                    PanelBarVariable = "",
                    PanelBarMin = PagedDecisionContract.PanelBarMinValue,   
                    PanelBarMax = PagedDecisionContract.PanelBarMaxValue,   
                    PreventFinishOnNoChange = false,                         
                    PagedDecisionPanelOnFinish = "",                        
                    ConversationOnFinish = ""                               
                }
            };
        }

        
        internal static List<CarouselChoicePageSpec> Pages()
        {
            return new List<CarouselChoicePageSpec>
            {
                new CarouselChoicePageSpec
                {
                    NameInDatabase = PageName,
                    Id = null,               
                    Path = PagePath,
                    Title = PageTitle,
                    Options = new List<string>(ProbeOptions),
                    ImagePath = FabricatedImagePath
                }
            };
        }

        
        
        

        




        internal static List<string> Validate(ICollection<string> existingPanelNames,
                                             ICollection<string> existingPageNames,
                                             PagedDecisionBuildOptions opt)
        {
            var errs = new List<string>();
            var o = opt ?? BuildOptions();

            
            if (!PagedDecisionContract.MarkersAreDisjoint())
            {
                errs.Add("contract: PanelMarker '" + PagedDecisionContract.PanelMarker
                         + "' 与 PageMarker '" + PagedDecisionContract.PageMarker
                         + "' 互为子串或相等 —— 判重会把整根静默跳过（N3）");
            }

            
            if (string.IsNullOrWhiteSpace(o.StoryPack))
            {
                errs.Add("options: StoryPack 为空 => AppBundleProperties.StoryPacks 会是 null/空"
                         + " => FilterByCurrentStoryPack 的 lambda NRE（硬约束③）");
            }
            else if (StoryPackPolicy.BuildList(o.StoryPack).Count == 0)
            {
                errs.Add("options: StoryPack='" + o.StoryPack + "' 不在实测取值域 "
                         + string.Join("/", PagedDecisionContract.ObservedStoryPacks) + " 内（硬约束③）");
            }

            
            var panels = Panels();
            if (panels.Count == 0) errs.Add("panel: 内容为空");

            var panelNames = new HashSet<string>(StringComparer.Ordinal);
            var pageNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in Pages()) if (p != null && !string.IsNullOrEmpty(p.NameInDatabase)) pageNames.Add(p.NameInDatabase);

            foreach (var s in panels)
            {
                if (s == null) { errs.Add("panel: 有 null 条目"); continue; }

                errs.AddRange(PagedDecisionContract.CheckName(
                    s.NameInDatabase, PagedDecisionContract.PanelMarker, existingPanelNames, "panel"));

                
                if (string.IsNullOrWhiteSpace(s.Title))
                    errs.Add("panel[" + s.NameInDatabase + "]: Title 为空 —— Setup 会静默 continue，面板不出现");
                if (string.IsNullOrWhiteSpace(s.Description))
                    errs.Add("panel[" + s.NameInDatabase + "]: Description 为空（实测 19 条里 14 条非空；探针要求非空）");

                
                if (s.Pages == null || s.Pages.Count == 0)
                {
                    errs.Add("panel[" + s.NameInDatabase + "]: Pages 为空 —— 面板无页可轮播");
                }
                else
                {
                    if (Array.IndexOf(PagedDecisionContract.ObservedPageCounts, s.Pages.Count) < 0)
                    {
                        errs.Add("panel[" + s.NameInDatabase + "]: Pages 长度 " + s.Pages.Count
                                 + " 不在实测域 {" + string.Join(",", Array.ConvertAll(
                                     PagedDecisionContract.ObservedPageCounts, x => x.ToString())) + "} 内");
                    }
                    var seen = new HashSet<string>(StringComparer.Ordinal);
                    for (int i = 0; i < s.Pages.Count; i++)
                    {
                        var pg = s.Pages[i];
                        if (string.IsNullOrWhiteSpace(pg))
                            errs.Add("panel[" + s.NameInDatabase + "]: Pages[" + i + "] 为空串");
                        else if (!seen.Add(pg))
                            errs.Add("panel[" + s.NameInDatabase + "]: Pages[" + i + "]='" + pg + "' 重复");
                        else if (!pageNames.Contains(pg))
                            errs.Add("panel[" + s.NameInDatabase + "]: Pages[" + i + "]='" + pg
                                     + "' 不在本文件产出的页面集合里（跨表引用悬空 => 轮播到该页时查表失败）");
                    }
                }

                
                if (s.PanelBarMin != PagedDecisionContract.PanelBarMinValue)
                    errs.Add("panel[" + s.NameInDatabase + "]: PanelBarMin=" + s.PanelBarMin
                             + " != 实测 19/19 的 " + PagedDecisionContract.PanelBarMinValue);
                if (s.PanelBarMax != PagedDecisionContract.PanelBarMaxValue)
                    errs.Add("panel[" + s.NameInDatabase + "]: PanelBarMax=" + s.PanelBarMax
                             + " != 实测 19/19 的 " + PagedDecisionContract.PanelBarMaxValue);
                if (!string.IsNullOrEmpty(s.PagedDecisionPanelOnFinish))
                    errs.Add("panel[" + s.NameInDatabase + "]: PagedDecisionPanelOnFinish 非空 —— 实测 19/19 都是空串，"
                             + "写别的值是未证领域");
                if (!string.IsNullOrEmpty(s.ConversationOnFinish))
                    errs.Add("panel[" + s.NameInDatabase + "]: ConversationOnFinish 非空 —— 探针不挂触发器"
                             + "（实测 17/19 空串，另 2 条指向具体对话节点）");

                
                var id = string.IsNullOrWhiteSpace(s.Id) ? PagedDecisionIds.ForPanel(s.NameInDatabase) : s.Id;
                errs.AddRange(CheckId(id, false, "panel[" + s.NameInDatabase + "]"));
            }

            
            var pages = Pages();
            if (pages.Count == 0) errs.Add("page: 内容为空");

            foreach (var s in pages)
            {
                if (s == null) { errs.Add("page: 有 null 条目"); continue; }

                errs.AddRange(PagedDecisionContract.CheckName(
                    s.NameInDatabase, PagedDecisionContract.PageMarker, existingPageNames, "page"));

                if (string.IsNullOrWhiteSpace(s.Title))
                    errs.Add("page[" + s.NameInDatabase + "]: Title 为空 —— Setup 会静默 continue，页不出现");

                
                if (s.Options == null || s.Options.Count == 0)
                {
                    errs.Add("page[" + s.NameInDatabase + "]: Options 为空 —— 页面无按钮（实测 32 条无一为空）");
                }
                else
                {
                    if (Array.IndexOf(PagedDecisionContract.ObservedOptionCounts, s.Options.Count) < 0)
                    {
                        errs.Add("page[" + s.NameInDatabase + "]: Options 长度 " + s.Options.Count
                                 + " 不在实测域 {" + string.Join(",", Array.ConvertAll(
                                     PagedDecisionContract.ObservedOptionCounts, x => x.ToString()))
                                 + "} 内（1 个选项零先例）");
                    }
                    var seen = new HashSet<string>(StringComparer.Ordinal);
                    for (int i = 0; i < s.Options.Count; i++)
                    {
                        var nm = s.Options[i];
                        if (string.IsNullOrWhiteSpace(nm))
                            errs.Add("page[" + s.NameInDatabase + "]: Options[" + i + "] 为空串");
                        else if (!seen.Add(nm))
                            errs.Add("page[" + s.NameInDatabase + "]: Options[" + i + "]='" + nm + "' 重复");
                        else if (!nm.StartsWith("Option_", StringComparison.Ordinal))
                            errs.Add("page[" + s.NameInDatabase + "]: Options[" + i + "]='" + nm
                                     + "' 不以 'Option_' 开头 —— 实测 101/101 原版选项都是这个形态");
                    }
                }

                
                if (string.IsNullOrWhiteSpace(s.ImagePath))
                {
                    errs.Add("page[" + s.NameInDatabase + "]: ImagePath 为空 —— 本任务的全部意义就是给它一张图");
                }
                else
                {
                    var slash = s.ImagePath.LastIndexOf('/');
                    var last = slash >= 0 ? s.ImagePath.Substring(slash + 1) : s.ImagePath;
                    if (last.IndexOf('.') >= 0)
                        errs.Add("page[" + s.NameInDatabase + "]: ImagePath='" + s.ImagePath
                                 + "' 末段含 '.' —— 实测原版 4/4 都**不带文件后缀**（'Paged Decision Panel/hos' 等）");
                    if (s.ImagePath.IndexOf('\\') >= 0)
                        errs.Add("page[" + s.NameInDatabase + "]: ImagePath 含反斜杠 —— Addressables 路径用 '/'");
                }

                var id = string.IsNullOrWhiteSpace(s.Id) ? PagedDecisionIds.ForPage(s.NameInDatabase) : s.Id;
                errs.AddRange(CheckId(id, true, "page[" + s.NameInDatabase + "]"));
            }

            
            var allIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in panels)
            {
                var id = string.IsNullOrWhiteSpace(p.Id) ? PagedDecisionIds.ForPanel(p.NameInDatabase) : p.Id;
                if (allIds.ContainsKey(id))
                    errs.Add("ID4: Id '" + id + "' 与 '" + allIds[id] + "' 重复 —— 18 字符必须跨表唯一");
                else allIds[id] = "panel:" + p.NameInDatabase;
            }
            foreach (var p in pages)
            {
                var id = string.IsNullOrWhiteSpace(p.Id) ? PagedDecisionIds.ForPage(p.NameInDatabase) : p.Id;
                if (allIds.ContainsKey(id))
                    errs.Add("ID4: Id '" + id + "' 与 '" + allIds[id] + "' 重复 —— 18 字符必须跨表唯一");
                else allIds[id] = "page:" + p.NameInDatabase;
            }

            return errs;
        }

        private static List<string> CheckId(string id, bool isPageTable, string tag)
        {
            var errs = new List<string>();
            if (!DecisionContract.IsValidId(id))
                errs.Add(tag + ": ID1 违规 Id='" + id + "'（须 ^0x[0-9A-Fa-f]{16}$，长 18）");
            else
            {
                if (DecisionContract.ContainsModMarker(id))
                    errs.Add(tag + ": ID2 违规 Id 含 MOD 标记");
                if (!PagedDecisionContract.HasObservedPrefix(id, isPageTable))
                    errs.Add(tag + ": ID3 违规 高 8 位 '" + id.Substring(0, 10)
                             + "' 不在该表的实测白名单内");
            }
            return errs;
        }

        
        
        

        
        internal static string BuildPanelItems()
        {
            return PagedDecisionModel.BuildPanelItems(Panels(), BuildOptions());
        }

        

        internal static List<PagedDecisionModel.CarouselChoiceOptionSpec> Options()
        {
            return new List<PagedDecisionModel.CarouselChoiceOptionSpec>
            {
                new PagedDecisionModel.CarouselChoiceOptionSpec
                {
                    NameInDatabase = OptionNameAck,
                    Id = null,                       
                    Path = PagePath,
                    Title = "我已了解",
                    Condition = "",
                    Description = "",
                    Instruction = "",                
                    PanelBarIncrement = 0,
                    PanelCounterIncrement = 0
                },
                new PagedDecisionModel.CarouselChoiceOptionSpec
                {
                    NameInDatabase = OptionNameRead,
                    Id = null,
                    Path = PagePath,
                    Title = "继续游戏",
                    Condition = "",
                    Description = "",
                    Instruction = "",
                    PanelBarIncrement = 0,
                    PanelCounterIncrement = 0
                }
            };
        }

        
        internal static string BuildOptionItems()
        {
            return PagedDecisionModel.BuildOptionItems(Options(), BuildOptions());
        }

        internal static string BuildPageItems()
        {
            return PagedDecisionModel.BuildPageItems(Pages(), BuildOptions());
        }

        



        internal static string BuildPanelDocument()
        {
            return PagedDecisionModel.WrapDocument(BuildPanelItems());
        }

        
        internal static string BuildPageDocument()
        {
            return PagedDecisionModel.WrapDocument(BuildPageItems());
        }
    }
}
