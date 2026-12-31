using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using Suzerain.Shared;

namespace Oikonomia
{
    













































































    internal static partial class EconomyPatches
    {
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwnerInGameDetail = "Oikonomia.InGameDetail";

        
        private const int BusPrioInGameDetailObserve = 100;

        





        private const int BusPrioInGameDetailAfterStatSetup = 610;

        
        private const int BusPrioInGameDetailResultWriter = 1000;

        



        private static string BusResultStr(PatchContext ctx)
        {
            try { return ctx == null ? null : ctx.Result as string; }
            catch { return null; }
        }

        
        
        private static bool _detailPathA;

        private static int _tooltipCallCount;      
        private static bool _observed;             
        private static string _lastTooltipText = "";

        
        private static bool _firstTooltipLogged;   
        private static bool _budgetAdoptLogged;    
        private static bool _statMissLogged;       
        private static bool _slotMissLogged;       
        private static bool _slotLogged;           
        private static readonly HashSet<string> _readBackLogged = new HashSet<string>(StringComparer.Ordinal); 
        private static bool _injectTargetLogged;   
        private static int _injectDetailLen = -1;  
        private static bool _hideLogged;           
        private static int _writeCount;            
        private static int _budgetSetupCount;      

        
        





        private static object _mainTmp;
        




        private static object _mainTmpStat;
        
        private static object _backupTmp;
        
        private static bool _producerHooked;
        
        private static bool _rewriteGuardHooked;
        
        private static bool _writing;
        private static int _producerInjectCount;
        private static int _reassertCount;
        private static bool _producerLogged;
        private static bool _reassertLogged;

        
        
        
        
        
        
        
        
        
        

        

        private static int _detailRev;
        private static string _cacheText;                 
        private static bool _cacheValid;
        private static InGameDetailFormat.DetailCacheKey _cacheKey;   
        private static int _composeRuns;                  
        private static int _composeHits;                  

        















        internal static void NoteTruncationForDisplay(string capName, int capValue, int written,
            int dropped, string reason, string fixHint)
        {
            
            InGameDetailFormat.NoteTruncation(capName, capValue, written, dropped, reason, fixHint);
            _detailRev++;   
        }

        





        internal static string DiagStatusLine()
        {
            
            
            int total = Suzerain.DiagKit.Diag.Count;
            int ok = Suzerain.DiagKit.Diag.OkCount;

            List<string> names = null;
            if (Suzerain.DiagKit.Diag.MissingCount + Suzerain.DiagKit.Diag.FailCount > 0)
            {
                var problems = Suzerain.DiagKit.Diag.Problems();
                if (problems != null)
                {
                    names = new List<string>(problems.Count);
                    for (int i = 0; i < problems.Count; i++) names.Add(problems[i].Name);
                }
            }

            return InGameDetailFormat.BuildDiagLine(total, ok, names);
        }

        
        private const int PerfProbeFires = 30;
        private static int _perfProbeLeft = PerfProbeFires;
        private static long _probeTicks, _fastTicks;      
        private static int _probeN, _fastN;
        private static int _wdFires, _wdNoop, _wdWrites;  
        
        private static string _lastDetailWritten;
        private static long _composeTicks;                
        private static int _producerCalls;                
        private static bool _perfReported;

        private static readonly List<InGameDetailFormat.Entry> _detailEntries =
            new List<InGameDetailFormat.Entry>();
        private static int _detailTotal;
        







        private static bool _hasSettle;
        








        private static bool _preview;

        
        private static string _detailMount = "未安装";

        












        private static readonly InGameDetailFormat.DetailMergeMemory _mainMerge =
            new InGameDetailFormat.DetailMergeMemory();

        



        private static object MergeKey(object fallback)
        {
            
            
            
            
            
            
            
            
            
            
            
            
            if (fallback == null) return _mainTmp;
            try
            {
                object slot = Reflect.Prop(fallback, "statTooltipText");
                if (slot != null) return slot;
            }
            catch { }
            return fallback;
        }

        
        private const string SlotKeyMain = "②主 statTooltipText";

        
        private const string SlotKeyBackup = "①备用 statTooltipModifierText";

        




        private static object _hudPanel;

        



        private static Type _hudStatType;
        private static int _sceneScanLogs;

        
        






        internal static void PublishDetail(int total, IList<InGameDetailFormat.Entry> entries)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                _detailTotal = total;
                _detailEntries.Clear();
                if (entries != null)
                {
                    for (int i = 0; i < entries.Count; i++) _detailEntries.Add(entries[i]);
                }
                _hasSettle = true;
                _preview = false;   
                _detailRev++;       

                
                
                ApplyDetailToBudgetStat();
            }
            catch (Exception e) { _log.LogWarning("[OI][ui] 明细搬运异常：" + e.Message); }
        }

        








        internal static void PublishPreview(int total, IList<InGameDetailFormat.Entry> entries, string where)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                _detailTotal = total;
                _detailEntries.Clear();
                if (entries != null)
                {
                    for (int i = 0; i < entries.Count; i++) _detailEntries.Add(entries[i]);
                }
                _hasSettle = true;    
                _preview = true;      
                _detailRev++;         

                if (EconomyConfig.VerboseLog != null && EconomyConfig.VerboseLog.Value)
                    _log.LogInfo("[OI][ui] 预演已更新（" + where + "）预计=" + total
                        + " 分项=" + _detailEntries.Count);

                ApplyDetailToBudgetStat();
            }
            catch (Exception e) { _log.LogWarning("[OI][ui] 预演搬运异常：" + e.Message); }
        }

        
        private static string ComposeDetail()
        {
            
            try
            {
                
                
                
                
                
                
                
                
                
                
                
                
                bool frame = EconomyConfig.InGameDetailFrameOn;
                int style = EconomyConfig.InGameDetailStyleKind;
                EnsureRiziaColors();
                return _preview
                    ? InGameDetailFormat.Compose(_detailEntries, _detailTotal, _hasSettle,
                        InGameDetailFormat.PreviewTitle, null, frame, style, _riziaPosHex, _riziaNegHex)
                    : InGameDetailFormat.Compose(_detailEntries, _detailTotal, _hasSettle, null, null, frame, style,
                        _riziaPosHex, _riziaNegHex);
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][ui] 明细文本生成异常：" + e.Message);
                return "";
            }
        }

        

        













        private static bool _quoteLayoutLogged;
        private static float _baseTooltipWidth = -1f;
        private static bool _quoteLockLogged;
        

        private static bool _quoteWidthMissLogged;
        private static bool _wrapLogged;
        
        private static bool _widthBasisLogged;
        private static bool _wealthLineLogged;
        private static int _wealthWidthLogs;
        private static string _wealthDetailText = "";
        private static int _wealthBoxLogs;
        private static int _wealthDiag;
        private static int _wealthBranchLogs;
        private static bool _wealthStatSeen;
        









        private static object _wealthStat;
        private static int _wealthHudRefreshLogs;
        private static bool _wealthAdoptLogged;
        private static int _heightFixLogged;

        
        private static int _budgetTextDump;
        private static string _budgetLastDumpText = null;
        
        
        private static readonly System.Collections.Generic.Dictionary<int, float> _lockedWidths
            = new System.Collections.Generic.Dictionary<int, float>();

        private static int WidthKey(object tmp)
        {
            try { return tmp == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(tmp); }
            catch { return 0; }
        }

        

        private static string _vanillaBase;
        private static string _wealthBase;

        
        private static void CaptureBaseTooltipWidth(object tmp)
        {
            try
            {
                var prt = TooltipRectOf(tmp);
                var size = prt == null ? null : Reflect.Prop(prt, "sizeDelta");
                if (size == null) return;
                float x = Convert.ToSingle(Reflect.Prop(size, "x"));
                if (x > 0f && _baseTooltipWidth <= 0f)
                {
                    _baseTooltipWidth = x;
                    _log.LogInfo("[OI][ui][quote] 固定 Tooltip 宽度=" + x + "（尚未引入引文）");
                }
            }
            catch { }
        }

        private static object TooltipRectOf(object tmp)
        {
            try
            {
                var rt = Reflect.Prop(tmp, "rectTransform");
                var parent = Reflect.Prop(rt, "parent");
                var go = Reflect.Prop(parent, "gameObject");
                var rtType = ResolveType("UnityEngine.RectTransform") ?? ResolveTypeSimple("RectTransform");
                return rtType == null || go == null ? null : GetComponentGeneric(go, rtType);
            }
            catch { return null; }
        }

        
        private static DateTime _lastLayoutProbeUtc = DateTime.MinValue;
        private static int _layoutProbeCount;

        private static void ProbeLayoutReadOnly(object tmp, string why)
        {
            try
            {
                if (!EconomyConfig.QuoteLayoutProbeOn) return;
                if ((DateTime.UtcNow - _lastLayoutProbeUtc).TotalMilliseconds < 300) return;
                _lastLayoutProbeUtc = DateTime.UtcNow;
                _layoutProbeCount++;

                object rt = Reflect.Prop(tmp, "rectTransform");
                _log.LogInfo("[OI][probe] #" + _layoutProbeCount + " why=" + why
                    + " align=" + Reflect.Str(Reflect.Prop(tmp, "alignment"))
                    + " renderedH=" + Reflect.Str(Reflect.Prop(tmp, "renderedHeight"))
                    + " preferredH=" + Reflect.Str(Reflect.Prop(tmp, "preferredHeight"))
                    + " fontSize=" + Reflect.Str(Reflect.Prop(tmp, "fontSize"))
                    + " enableAutoSizing=" + Reflect.Str(Reflect.Prop(tmp, "enableAutoSizing")));
                _log.LogInfo("[OI][probe]   tmpRect: anchorMin=" + Reflect.Str(Reflect.Prop(rt, "anchorMin"))
                    + " anchorMax=" + Reflect.Str(Reflect.Prop(rt, "anchorMax"))
                    + " pivot=" + Reflect.Str(Reflect.Prop(rt, "pivot"))
                    + " sizeDelta=" + Reflect.Str(Reflect.Prop(rt, "sizeDelta"))
                    + " rect=" + Reflect.Str(Reflect.Prop(rt, "rect")));

                Type imgType = ResolveType("UnityEngine.UI.Image") as Type;
                Type fitType = ResolveType("UnityEngine.UI.ContentSizeFitter") as Type;
                Type vlgType = ResolveType("UnityEngine.UI.VerticalLayoutGroup") as Type;
                Type leType = ResolveType("UnityEngine.UI.LayoutElement") as Type;

                object cur = rt;
                for (int d = 0; d < 6 && cur != null; d++)
                {
                    object cgo = Reflect.Prop(cur, "gameObject");
                    object fit = fitType == null || cgo == null ? null : GetComponentGeneric(cgo, fitType);
                    string fitInfo = "no";
                    if (fit != null)
                        fitInfo = "yes(h=" + Reflect.Str(Reflect.Prop(fit, "horizontalFit"))
                                + ",v=" + Reflect.Str(Reflect.Prop(fit, "verticalFit")) + ")";
                    _log.LogInfo("[OI][probe]   anc[" + d + "] name=" + Reflect.Str(Reflect.Prop(cur, "name"))
                        + " image=" + (imgType != null && cgo != null && GetComponentGeneric(cgo, imgType) != null ? "yes" : "no")
                        + " fitter=" + fitInfo
                        + " vlg=" + (vlgType != null && cgo != null && GetComponentGeneric(cgo, vlgType) != null ? "yes" : "no")
                        + " layoutElem=" + (leType != null && cgo != null && GetComponentGeneric(cgo, leType) != null ? "yes" : "no")
                        + " sizeDelta=" + Reflect.Str(Reflect.Prop(cur, "sizeDelta"))
                        + " rect=" + Reflect.Str(Reflect.Prop(cur, "rect")));
                    cur = Reflect.Prop(cur, "parent");
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][probe] 失败：" + e.Message); }
        }

        












        
        
        private static object _layoutReadyTmp;
        private static bool _layoutReady;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        private static object _pendingFixRt;
        private static float _pendingFixH;
        private static int _lateFixApplied;

        

        private static void ApplyPendingHeightFix()
        {
            try
            {
                object rt = _pendingFixRt;
                float want = _pendingFixH;
                if (rt == null || want <= 1f) return;
                var sz = Reflect.Prop(rt, "sizeDelta");
                if (sz == null) return;
                float x = Reflect.ToFloat(Reflect.Prop(sz, "x"));
                float h = Reflect.ToFloat(Reflect.Prop(sz, "y"));
                if (Math.Abs(h - want) < 1f) return;
                object sized = Activator.CreateInstance(sz.GetType(), new object[] { x, want });
                if (Reflect.SetPropOrField(rt, "sizeDelta", sized))
                {
                    _lateFixApplied++;
                    if (_lateFixApplied <= 8)
                        _log.LogInfo("[OI][ui][quote] 渲染前补高#" + _lateFixApplied
                            + "：" + h.ToString("0.0") + " → " + want.ToString("0.0"));
                }
            }
            catch { }
        }

        


        private static void EnsureTooltipHugsContent(object tmp)
        {
            try
            {
                Type imgType = ResolveUILoose("UnityEngine.UI.Image", "Image");
                Type fitType = ResolveUILoose("UnityEngine.UI.ContentSizeFitter", "ContentSizeFitter");
                Type vlgType = ResolveUILoose("UnityEngine.UI.VerticalLayoutGroup", "VerticalLayoutGroup");
                Type leType = ResolveUILoose("UnityEngine.UI.LayoutElement", "LayoutElement");

                float prefH = Reflect.ToFloat(Reflect.Prop(tmp, "preferredHeight"));
                if (prefH <= 1f) return;



                object rt = Reflect.Prop(tmp, "rectTransform");
                object cur = rt;
                for (int d = 0; d < 8 && cur != null; d++)
                {
                    object cgo = Reflect.Prop(cur, "gameObject");
                    object img = imgType == null || cgo == null ? null : GetComponentGeneric(cgo, imgType);
                    if (img == null) { cur = Reflect.Prop(cur, "parent"); continue; }

                    
                    object fit = fitType == null || cgo == null ? null : GetComponentGeneric(cgo, fitType);
                    string fitLog = "无CSF";
                    if (fit != null)
                    {
                        Reflect.SetPropOrField(fit, "horizontalFit", 0);   
                        Reflect.SetPropOrField(fit, "verticalFit", 1);     
                        fitLog = "CSF h=" + Reflect.Str(Reflect.Prop(fit, "horizontalFit"))
                               + ",v=" + Reflect.Str(Reflect.Prop(fit, "verticalFit"));
                    }
                    object vlg = vlgType == null || cgo == null ? null : GetComponentGeneric(cgo, vlgType);
                    string vlgLog = "无VLG";
                    if (vlg != null)
                    {
                        Reflect.SetPropOrField(vlg, "childControlHeight", true);
                        Reflect.SetPropOrField(vlg, "childForceExpandHeight", false);
                        vlgLog = "VLG control=" + Reflect.Str(Reflect.Prop(vlg, "childControlHeight"))
                               + ",expand=" + Reflect.Str(Reflect.Prop(vlg, "childForceExpandHeight"));
                    }

                    
                    object textGo = Reflect.Prop(rt, "gameObject");
                    object le = leType == null || textGo == null ? null : GetComponentGeneric(textGo, leType);
                    bool leAdded = false;
                    if (le == null && leType != null && textGo != null)
                    {
                        le = Reflect.Call1(textGo, "AddComponent", leType);
                        leAdded = le != null;
                    }
                    string leLog = "LayoutElement ✗";
                    if (le != null)
                    {
                        Reflect.SetPropOrField(le, "preferredHeight", prefH + 16f);
                        Reflect.SetPropOrField(le, "flexibleHeight", 0f);
                        leLog = "LayoutElement preferredH=" + Reflect.Str(Reflect.Prop(le, "preferredHeight"))
                              + (leAdded ? "（新建）" : "（已有）");
                    }

                    var sz = Reflect.Prop(cur, "sizeDelta");
                    float h = sz == null ? -1f : Reflect.ToFloat(Reflect.Prop(sz, "y"));
                    if (_heightFixLogged < 8)
                    {
                        _heightFixLogged++;
                        _log.LogInfo("[OI][ui][quote] 布局配置#" + _heightFixLogged
                            + " 背景=" + Reflect.Str(Reflect.Prop(cur, "name")) + "(d=" + d + ")"
                            + " 当前高=" + h.ToString("0.0") + " 内容首选高=" + prefH.ToString("0.0")
                            + "｜" + fitLog + "｜" + vlgLog + "｜" + leLog);
                    }

                    
                    
                    _pendingFixRt = cur;
                    _pendingFixH = prefH + 16f;
                    var szW = Reflect.Prop(cur, "sizeDelta");
                    if (szW != null)
                    {
                        float xW = Reflect.ToFloat(Reflect.Prop(szW, "x"));
                        object wantW = Activator.CreateInstance(szW.GetType(), new object[] { xW, prefH + 16f });
                        Reflect.SetPropOrField(cur, "sizeDelta", wantW);
                    }
                    var szAfter = Reflect.Prop(cur, "sizeDelta");
                    float hAfter = szAfter == null ? -1f : Reflect.ToFloat(Reflect.Prop(szAfter, "y"));
                    _log.LogInfo("[OI][ui][quote] 布局配置完成：背景高回读=" + hAfter.ToString("0.0")
                        + "（内容首选高=" + prefH.ToString("0.0") + "）");
                    return;
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] 布局配置失败：" + e.Message); }
        }

        private static bool ExpandVisibleBackgroundHeight(object tmp, float wantH, out string where)
        {
            where = "?";
            try
            {
                Type imgType = ResolveType("UnityEngine.UI.Image") as Type;
                Type rtType = ResolveType("UnityEngine.RectTransform");
                object rt = Reflect.Prop(tmp, "rectTransform");
                object cur = rt;
                for (int d = 0; d < 8 && cur != null; d++)
                {
                    object cgo = Reflect.Prop(cur, "gameObject");
                    object img = imgType == null || cgo == null ? null : GetComponentGeneric(cgo, imgType);
                    if (img != null)
                    {
                        
                        
                        Type fitType = ResolveType("UnityEngine.UI.ContentSizeFitter") as Type;
                        object fit = fitType == null || cgo == null ? null : GetComponentGeneric(cgo, fitType);
                        string fitBefore = "no";
                        if (fit != null)
                        {
                            fitBefore = "h=" + Reflect.Str(Reflect.Prop(fit, "horizontalFit"))
                                      + ",v=" + Reflect.Str(Reflect.Prop(fit, "verticalFit"));
                            Reflect.SetPropOrField(fit, "horizontalFit", 0);
                            Reflect.SetPropOrField(fit, "verticalFit", 0);
                        }
                        var sz = Reflect.Prop(cur, "sizeDelta");
                        if (sz == null) continue;
                        float x = Reflect.ToFloat(Reflect.Prop(sz, "x"));
                        object want = Activator.CreateInstance(sz.GetType(), new object[] { x, wantH });
                        bool ok = Reflect.SetPropOrField(cur, "sizeDelta", want);
                        var back = Reflect.Prop(cur, "sizeDelta");
                        float hy = back == null ? -1f : Reflect.ToFloat(Reflect.Prop(back, "y"));
                        where = Reflect.Str(Reflect.Prop(cur, "name")) + " d=" + d
                            + " fitter[" + fitBefore + "→0,0]" + " 写=" + ok
                            + " 回读高=" + hy.ToString("0.0");
                        return ok && Math.Abs(hy - wantH) < 1f;
                    }
                    cur = Reflect.Prop(cur, "parent");
                }
                where = "未找到带 Image 的祖先";
                return false;
            }
            catch (Exception e) { where = "异常:" + e.Message; return false; }
        }

        
        
        
        
        private static readonly Dictionary<string, Type> _uiTypeCache = new Dictionary<string, Type>(StringComparer.Ordinal);

        private static Type ResolveUILoose(string full, string simple)
        {
            string key = full + "|" + simple;
            Type hit;
            if (_uiTypeCache.TryGetValue(key, out hit) && hit != null) return hit;
            Type t = ResolveType(full);
            string how = t == null ? "" : "全名";
            if (t == null && !string.IsNullOrEmpty(simple))
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        foreach (var ty in a.GetTypes())
                        {
                            if (ty != null && ty.Name == simple) { t = ty; how = "简单名@" + a.GetName().Name; break; }
                        }
                    }
                    catch { }
                    if (t != null) break;
                }
            }
            _uiTypeCache[key] = t;
            _log.LogInfo("[OI][type] " + full + " ⇒ " + (t == null ? "未解析 ✗" : how + " = " + t.FullName));
            return t;
        }

        




        private static void LockQuoteWidth(object tmp, string fullText = null)
        {
            try
            {
                var prt = TooltipRectOf(tmp);
                if (prt == null) { FailOnce(ref _quoteWidthMissLogged, "tooltip RectTransform", "[OI][ui][quote] ✘ 宽度锁定跳过：找不到 tooltip 的 RectTransform（父物体链断了）"); return; }
                var size = Reflect.Prop(prt, "sizeDelta");
                if (size == null) { FailOnce(ref _quoteWidthMissLogged, "tooltip sizeDelta", "[OI][ui][quote] ✘ 宽度锁定跳过：RectTransform 上没有 sizeDelta"); return; }
                
                
                EnableTooltipWrap(tmp);
                string composed = fullText ?? ComposeBudgetBlocks();
                
                float x = _baseTooltipWidth > 0f ? _baseTooltipWidth : Convert.ToSingle(Reflect.Prop(size, "x"));
                
                
                float y = Convert.ToSingle(Reflect.Prop(size, "y"));
                try
                {
                    string fullTextForHeight = composed;
                    var prefY = string.IsNullOrEmpty(fullTextForHeight) ? null : Reflect.Call1(tmp, "GetPreferredValues", fullTextForHeight);
                    if (prefY != null)
                    {
                        float ph = Convert.ToSingle(Reflect.Prop(prefY, "y"));
                        if (ph > 0f) y = ph + 16f;
                    }
                }
                catch { }
                
                
                
                
                
                
                
                
                
                
                string basis = string.IsNullOrEmpty(composed) ? ComposeDetailCached() : composed;
                
                
                int wk = WidthKey(tmp);
                wk = unchecked(wk * 397 ^ (basis == null ? 0 : basis.Length));
                float lockedW;
                if (_lockedWidths.TryGetValue(wk, out lockedW) && lockedW > 0f)
                {
                    x = lockedW;
                }
                else
                {
                    float computed = 0f;
                    try
                    {
                        var pref = Reflect.Call1(tmp, "GetPreferredValues", basis);
                        if (pref != null)
                        {
                            float pw = Convert.ToSingle(Reflect.Prop(pref, "x"));
                            if (pw > 0f) computed = (pw + 24f) * 1.40f;   
                        }
                    }
                    catch { }
                    float cfgMax = EconomyConfig.WealthTooltipWidthOn;
                    if (computed > 0f && cfgMax > 0f) x = Math.Min(computed, cfgMax);
                    else if (computed > 0f) x = computed;
                    else if (cfgMax > 0f) x = cfgMax;      
                    if (x > 0f) _lockedWidths[wk] = x;
                    if (!_widthBasisLogged)
                    {
                        _widthBasisLogged = true;
                        _log.LogInfo("[OI][ui][quote] 宽度来源：现算=" + computed.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                            + " 上限(cfg)=" + cfgMax.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                            + " ⇒ 采用=" + x.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
                    }
                }
                var go = Reflect.Prop(prt, "gameObject");
                var fitType = ResolveType("UnityEngine.UI.ContentSizeFitter");
                var fit = fitType == null || go == null ? null : GetComponentGeneric(go, fitType);
                bool fitOk = false;
                if (fit != null) fitOk = Reflect.SetPropOrField(fit, "horizontalFit", 0);   
                object locked = Activator.CreateInstance(size.GetType(), new object[] { x, y });
                bool wrote = Reflect.SetPropOrField(prt, "sizeDelta", locked);
                if (!wrote)
                {
                    FailOnce(ref _quoteWidthMissLogged, "tooltip sizeDelta 写入",
                        "[OI][ui][quote] ✘ 宽度锁定失败：写入 sizeDelta 返回 false（x=" + x + " y=" + y + "）⇒ 引文长行会溢出");
                }
                else if (!_quoteLockLogged)
                {
                    _quoteLockLogged = true;
                    _log.LogInfo("[OI][ui][quote] Tooltip 宽度锁定=" + x + "，高度保留=" + y
                        + "（2.11.5 行为）｜ ContentSizeFitter.horizontalFit 已解除=" + fitOk
                        + (fit == null ? "（没有 ContentSizeFitter）" : ""));
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] 宽度锁定失败：" + e.Message); }
        }

        





        private static void EnableTooltipWrap(object tmp)
        {
            try
            {
                if (tmp == null) return;
                object cur = Reflect.Prop(tmp, "enableWordWrapping");
                if (cur != null)
                {
                    
                    
                    bool already = false;
                    try { already = Convert.ToBoolean(cur); } catch { }
                    if (already)
                    {
                        if (!_wrapLogged) { _wrapLogged = true; _log.LogInfo("[OI][ui][quote] 换行：本来就是开的（enableWordWrapping=true），无需设置"); }
                        return;
                    }
                    bool ok = Reflect.SetPropOrField(tmp, "enableWordWrapping", true);
                    if (!_wrapLogged)
                    {
                        _wrapLogged = true;
                        if (ok) _log.LogInfo("[OI][ui][quote] ✓ 已开启 tooltip 自动换行（enableWordWrapping=true）");
                        else _log.LogWarning("[OI][ui][quote] ✘ 自动换行设置失败（enableWordWrapping 写不进去）⇒ 长行仍可能溢出");
                    }
                    return;
                }
                bool ok2 = Reflect.SetPropOrField(tmp, "textWrappingMode", 1);
                if (!_wrapLogged)
                {
                    _wrapLogged = true;
                    if (ok2) _log.LogInfo("[OI][ui][quote] ✓ 已开启 tooltip 自动换行（textWrappingMode=Normal）");
                    else _log.LogWarning("[OI][ui][quote] ✘ 自动换行设置失败（没有 enableWordWrapping，textWrappingMode 也写不进去）");
                }
            }
            catch { }
        }

        



        private static bool TmpActive(object tmp)
        {
            try { return Reflect.ToBool(Reflect.Prop(Reflect.Prop(tmp, "gameObject"), "activeInHierarchy")); }
            catch { return false; }
        }

        


        private static object FindVisibleQuoteTmp(object hidden, string styled = null, string plain = null)
        {
            try
            {
                if (styled == null) styled = _lastQuoteStyled;
                if (plain == null) plain = _lastQuotePlain;
                var tmpType = ResolveType("TMPro.TextMeshProUGUI");
                if (tmpType == null || hidden == null) return null;
                object tr = Reflect.Prop(hidden, "transform");
                object root = Reflect.Prop(tr, "root");
                foreach (var r in new[] { root, tr, hidden })
                {
                    if (r == null) continue;
                    object go = Reflect.Prop(r, "gameObject");
                    Array comps = ComponentsInChildren(go, tmpType);
                    if (comps == null) comps = ComponentsInChildren(r, tmpType);
                    QuoteAnimProbe.Line("components in children: " + (comps == null ? "null" : comps.Length.ToString()));
                    if (comps == null) continue;
                    foreach (var c in comps)
                    {
                        if (c == null) continue;
                        string t = Reflect.Str(Reflect.Prop(c, "text")) ?? "";
                        bool active = TmpActive(c);
                        bool hasQuote = !string.IsNullOrEmpty(styled)
                            && t.IndexOf(styled, StringComparison.Ordinal) >= 0;
                        QuoteAnimProbe.Line("tmp candidate name=" + Reflect.Str(Reflect.Prop(c, "name"))
                            + " active=" + active + " len=" + t.Length + " hash=" + QuoteAnimProbe.Hash(t)
                            + " hasQuote=" + hasQuote + " head=" + QuoteAnimProbe.Clip(t, 70));
                        if (active && (hasQuote || t.IndexOf(plain ?? "", StringComparison.Ordinal) >= 0))
                            return c;
                    }
                }

                
                var hit = WalkVisibleTmp(root ?? tr, tmpType, 0, 0, styled, plain);
                if (hit != null) return hit;

                
                var resources = ResolveType("UnityEngine.Resources");
                var findAll = resources == null ? null : resources.GetMethod("FindObjectsOfTypeAll",
                    BindingFlags.Static | BindingFlags.Public, null, new[] { typeof(Type) }, null);
                var all = findAll == null ? null : findAll.Invoke(null, new object[] { tmpType }) as Array;
                QuoteAnimProbe.Line("FindObjectsOfTypeAll: " + (all == null ? "null" : all.Length.ToString()));
                if (all != null)
                {
                    foreach (var c in all)
                    {
                        if (c == null) continue;
                        string t = Reflect.Str(Reflect.Prop(c, "text")) ?? "";
                        bool active = TmpActive(c);
                        bool hasQuote = !string.IsNullOrEmpty(styled)
                            && t.IndexOf(styled, StringComparison.Ordinal) >= 0;
                        QuoteAnimProbe.Line("global tmp name=" + Reflect.Str(Reflect.Prop(c, "name"))
                            + " active=" + active + " len=" + t.Length + " hasQuote=" + hasQuote);
                        if (active && (hasQuote || t.IndexOf(plain ?? "", StringComparison.Ordinal) >= 0))
                            return c;
                    }
                }
            }
            catch (Exception e) { QuoteAnimProbe.Line("find visible tmp failed: " + e.Message); }
            return null;
        }

        private static object WalkVisibleTmp(object tr, Type tmpType, int depth, int nodes,
            string styled = null, string plain = null)
        {
            if (tr == null || tmpType == null || depth > 8 || nodes > 1600) return null;
            try
            {
                if (styled == null) styled = _lastQuoteStyled;
                if (plain == null) plain = _lastQuotePlain;
                object go = Reflect.Prop(tr, "gameObject");
                object c = GetComponentGeneric(go, tmpType);
                if (c != null)
                {
                    string t = Reflect.Str(Reflect.Prop(c, "text")) ?? "";
                    bool active = TmpActive(c);
                    bool hasQuote = !string.IsNullOrEmpty(styled)
                        && t.IndexOf(styled, StringComparison.Ordinal) >= 0;
                    QuoteAnimProbe.Line("walk tmp name=" + Reflect.Str(Reflect.Prop(tr, "name"))
                        + " active=" + active + " len=" + t.Length + " hasQuote=" + hasQuote);
                    if (active && (hasQuote || t.IndexOf(plain ?? "", StringComparison.Ordinal) >= 0))
                        return c;
                }
                int n = Reflect.ToInt(Reflect.Prop(tr, "childCount"));
                for (int i = 0; i < n && i < 80; i++)
                {
                    object ch = Reflect.Call1(tr, "GetChild", i);
                    var hit = WalkVisibleTmp(ch, tmpType, depth + 1, nodes + i + 1, styled, plain);
                    if (hit != null) return hit;
                }
            }
            catch { }
            return null;
        }

        private static Array ComponentsInChildren(object obj, Type type)
        {
            if (obj == null || type == null) return null;
            foreach (var m in obj.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (m.Name != "GetComponentsInChildren") continue;
                var ps = m.GetParameters();
                if (ps.Length != 2 || ps[0].ParameterType != typeof(Type) || ps[1].ParameterType != typeof(bool)) continue;
                return m.Invoke(obj, new object[] { type, true }) as Array;
            }
            return null;
        }

        



        private static void StartQuoteAnimation(object tmp, object ownerStat)
        {
            if (!EconomyConfig.QuotesAnimationsOn) return;
            try
            {
                
                
                var ownerKind = ResolveOwnerKind(ownerStat);
                
                
                if (ownerKind == QuoteStatKind.Unknown) return;
                string stable = StyledFor(ownerKind);
                string plainNow = PlainFor(ownerKind);
                if (string.IsNullOrEmpty(stable) || string.IsNullOrEmpty(plainNow)) return;
                if (_quoteTransitionActive) return;
                var visible = FindVisibleQuoteTmp(tmp, stable, plainNow);
                if (visible != null) tmp = visible;
                string full = Reflect.Str(Reflect.Prop(tmp, "text")) ?? "";
                if (full.IndexOf(stable, StringComparison.Ordinal) < 0) return;
                
                
                
                
                
                string key = QuoteRotationCore.AnimKey(QuoteAnimation.Name(EffectFor(ownerKind)), ownerKind, stable);
                
                
                
                if (!QuoteRotationCore.ShouldRestart(_quoteAnimActive, string.Equals(key, _quoteAnimKey)))
                    return;

                StopQuoteAnimation();
                lock (_quoteAnimLock)
                {
                    _quoteAnimTmp = tmp;
                    _quoteAnimFull = full;
                    _quoteAnimStable = stable;
                    _quoteAnimPlain = plainNow;                        
                    _quoteAnimKey = key;
                    _quoteAnimOwner = ownerStat;                              
                    _quoteAnimOwnerKind = ownerKind;
                    
                    _quoteVariant = QuoteRotationCore.Normalize(_quoteOwners.VariantOf(ownerStat));
                    _quoteAnimFrame = 0; _quoteAnimStep = 0;
                    _quoteAnimEffect = EffectFor(ownerKind);                  
                    _quoteAnimTotal = QuoteAnimation.FrameCount(_quoteAnimEffect);
                    _twPhaseStartUtc = DateTime.UtcNow;                       
                    _twLastShown = -1;
                    _twLastCursor = true;
                    _twCycleIndex = 0;
                    _quoteAnimActive = true;
                    _quoteAnimNext = DateTime.UtcNow.AddMilliseconds(60);
                    _quoteAnimStarts++;
                    _quoteTickFrame = 0;
                    _quoteSwitchCount = 0;
                    EnsureQuoteTicker();
                    _log.LogInfo("[OI][ui][quote] anim=" + QuoteAnimation.Name(_quoteAnimEffect)
                        + " frames=" + _quoteAnimTotal + " start#" + _quoteAnimStarts);
                    QuoteAnimProbe.Line("start#" + _quoteAnimStarts + " effect=" + QuoteAnimation.Name(_quoteAnimEffect)
                        + " frames=" + _quoteAnimTotal + " fullLen=" + full.Length
                        + " fullHash=" + QuoteAnimProbe.Hash(full) + " stableLen=" + stable.Length
                        + " stableHash=" + QuoteAnimProbe.Hash(stable));
                    ProbeTmpState(tmp, "start");
                    try
                    {
                        if (Reflect.SetPropOrField(tmp, "richText", true))
                            QuoteAnimProbe.Line("richText 已设为 true");
                    }
                    catch { }
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] 动画启动失败：" + e.Message); }
        }

        
        private static void EnsureQuoteTicker()
        {
            if (_quoteTickerHooked) return;
            try
            {
                var app = ResolveType("UnityEngine.Application") ?? ResolveTypeSimple("Application");
                var ev = app == null ? null : app.GetEvent("onBeforeRender", BindingFlags.Static | BindingFlags.Public);
                var mi = typeof(EconomyPatches).GetMethod("OnQuoteBeforeRender",
                    BindingFlags.Static | BindingFlags.NonPublic);
                QuoteAnimProbe.Line("ticker candidates: Application=" + (app == null ? "null" : app.FullName)
                    + " onBeforeRender=" + (ev == null ? "null" : ev.EventHandlerType.Name));
                if (ev != null && ev.EventHandlerType != null && mi != null)
                {
                    var del = Delegate.CreateDelegate(ev.EventHandlerType, mi);
                    ev.AddEventHandler(null, del);
                    _quoteTickerHooked = true;
                    _log.LogInfo("[OI][ui][quote] ticker=Application.onBeforeRender（10帧/动效，150帧/换条）");
                    QuoteAnimProbe.Line("ticker hooked=Application.onBeforeRender");
                    return;
                }
                _log.LogWarning("[OI][ui][quote] ticker: Application.onBeforeRender 不可用，改用 EventSystem.Update");
                QuoteAnimProbe.Line("ticker fallback: Application.onBeforeRender unavailable");
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] ticker Application 失败：" + e.Message); }

            
            try
            {
                var es = ResolveType("UnityEngine.EventSystems.EventSystem") ?? ResolveTypeSimple("EventSystem");
                var update = es == null ? null : es.GetMethod("Update",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                QuoteAnimProbe.Line("ticker candidates: EventSystem=" + (es == null ? "null" : es.FullName)
                    + " Update=" + (update == null ? "null" : "found"));
                ProbeTickerCandidates(es);
                if (update == null)
                {
                    _log.LogWarning("[OI][ui][quote] ticker: 找不到 EventSystem.Update");
                    return;
                }
                
                
                
                
                var h = new Harmony("com.dell.suzerain.oikonomia.quote.ticker");
                BusPost(h, BusOwnerInGameDetail, update, BusPrioInGameDetailObserve,
                    ctx => Post_QuoteFrameTick());
                _quoteTickerHooked = true;
                _log.LogInfo("[OI][ui][quote] ticker=EventSystem.Update（10帧/动效，150帧/换条）");
                QuoteAnimProbe.Line("ticker hooked=EventSystem.Update");
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][ui][quote] ticker EventSystem 失败：" + e.Message);
                QuoteAnimProbe.Line("ticker EventSystem failed: " + e.Message);
            }
        }

        private static bool _lateHookTried;

        




        private static void EnsureLateLayoutHook()
        {
            if (_lateHookTried) return;
            _lateHookTried = true;
            try
            {
                var t = ResolveUILoose("TMPro.TextMeshProUGUI", "TextMeshProUGUI");
                var m = t == null ? null : t.GetMethod("OnPreRenderCanvas",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (m == null)
                {
                    _log.LogWarning("[OI][ui][quote] 渲染前补高：找不到 OnPreRenderCanvas");
                    return;
                }
                
                
                
                
                
                
                
                
                var h = new Harmony("com.dell.suzerain.oikonomia.quote.latefix");
                BusPost(h, BusOwnerInGameDetail, m, BusPrioInGameDetailObserve,
                    ctx => Post_ApplyPendingHeight());
                _log.LogInfo("[OI][ui][quote] 渲染前补高已挂载：" + t.FullName + ".OnPreRenderCanvas");
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] 渲染前补高挂载失败：" + e.Message); }
        }

        private static void Post_ApplyPendingHeight()
        {
            ApplyPendingHeightFix();
        }

        private static void Post_QuoteFrameTick()
        {
            QuoteAnimProbe.Line("EventSystem.Update postfix fired");
            OnQuoteBeforeRender();
        }

        private static void ProbeTmpState(object tmp, string tag)
        {
            try
            {
                string text = Reflect.Str(Reflect.Prop(tmp, "text"));
                string parsed = Reflect.Str(Reflect.Call0(tmp, "GetParsedText"));
                object info = Reflect.Prop(tmp, "textInfo");
                QuoteAnimProbe.Line(tag + " TMP textLen=" + (text == null ? -1 : text.Length)
                    + " textHash=" + QuoteAnimProbe.Hash(text)
                    + " enabled=" + Reflect.Str(Reflect.Prop(tmp, "enabled"))
                    + " activeInHierarchy=" + Reflect.Str(Reflect.Prop(Reflect.Prop(tmp, "gameObject"), "activeInHierarchy"))
                    + " richText=" + Reflect.Str(Reflect.Prop(tmp, "richText"))
                    + " alpha=" + Reflect.Str(Reflect.Prop(tmp, "alpha"))
                    + " fontSize=" + Reflect.Str(Reflect.Prop(tmp, "fontSize"))
                    + " maxVisibleCharacters=" + Reflect.Str(Reflect.Prop(tmp, "maxVisibleCharacters"))
                    + " overflowMode=" + Reflect.Str(Reflect.Prop(tmp, "overflowMode"))
                    + " enableAutoSizing=" + Reflect.Str(Reflect.Prop(tmp, "enableAutoSizing"))
                    + " charCount=" + Reflect.Str(Reflect.Prop(info, "characterCount"))
                    + " lineCount=" + Reflect.Str(Reflect.Prop(info, "lineCount"))
                    + " parsedLen=" + (parsed == null ? -1 : parsed.Length)
                    + " parsedTail=" + QuoteAnimProbe.Clip(parsed == null ? null : parsed.Substring(Math.Max(0, parsed.Length - 80)), 100));
            }
            catch (Exception e) { QuoteAnimProbe.Line(tag + " TMP probe failed: " + e.Message); }
        }

        private static void ProbeTickerCandidates(Type es)
        {
            try
            {
                if (es == null) return;
                foreach (var m in es.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (m.Name == "Update" || m.Name == "LateUpdate" || m.Name == "Process")
                        QuoteAnimProbe.Line("candidate method: " + es.Name + "." + m.Name + "("
                            + m.GetParameters().Length + " params)");
                }
                var cur = es.GetProperty("current", BindingFlags.Static | BindingFlags.Public);
                var inst = cur == null ? null : cur.GetValue(null);
                QuoteAnimProbe.Line("EventSystem.current=" + (inst == null ? "null" : inst.GetType().FullName));
            }
            catch (Exception e) { QuoteAnimProbe.Line("candidate probe failed: " + e.Message); }
        }

        private static void OnQuoteBeforeRender()
        {
            try
            {
                if (!_quoteTickSeen)
                {
                    _quoteTickSeen = true;
                    _log.LogInfo("[OI][ui][quote] tick=first EventSystem frame");
                }
                _quoteTickCallbackCount++;
                if (_quoteTickCallbackCount <= 3)
                    QuoteAnimProbe.Line("tick callback#" + _quoteTickCallbackCount
                        + " active=" + _quoteAnimActive + " frame=" + _quoteTickFrame);
                if (_quoteTransitionActive)
                {
                    AdvanceQuoteTransition();
                    return;
                }
                if (!_quoteAnimActive) return;
                
                if (_quoteAnimEffect == QuoteEffect.Typewriter)
                {
                    AdvanceTypewriterTick();
                    return;
                }
                _quoteTickFrame++;
                bool bodyStep = QuoteAnimation.BodyAdvanceAt(_quoteTickFrame);
                if (_quoteTickFrame < 3 || bodyStep)
                    QuoteAnimProbe.Line("tick frame=" + _quoteTickFrame + " effectFrame="
                        + _quoteAnimFrame + "/" + _quoteAnimTotal + " active=" + _quoteAnimActive);
                if (bodyStep)
                {
                    _log.LogInfo("[OI][ui][quote] tick frame=" + _quoteTickFrame
                        + " effectFrame=" + _quoteAnimFrame + "/" + _quoteAnimTotal);
                    AdvanceQuoteAnimationStep();
                }
                
                if (QuoteAnimation.BodySwitchAt(_quoteTickFrame))
                    AdvanceQuoteVariant();
            }
            catch { StopQuoteAnimation(); }
        }

        
        
        
        private static int _twLastShown = -1;
        private static bool _twLastCursor = true;
        private static long _twCycleIndex;
        




        private static DateTime _twPhaseStartUtc;

        private static void AdvanceTypewriterTick()
        {
            try
            {
                string full, stable, plain;
                int tick;
                object tmp;
                lock (_quoteAnimLock)
                {
                    if (!_quoteAnimActive) return;
                    full = _quoteAnimFull;
                    stable = _quoteAnimStable;
                    
                    
                    
                    plain = _quoteAnimPlain ?? PlainFor(_quoteAnimOwnerKind);
                    tmp = _quoteAnimTmp;
                    
                    tick = (int)((DateTime.UtcNow - _twPhaseStartUtc).TotalMilliseconds / (1000.0 / 60.0));
                }
                if (tmp == null || string.IsNullOrEmpty(plain) || string.IsNullOrEmpty(stable))
                {
                    StopQuoteAnimation();
                    return;
                }


                int cf = EconomyConfig.TypewriterCharFramesOn;                       
                int hf = EconomyConfig.TypewriterHoldFramesOn;                       
                
                
                
                int typeLen = plain.Length;
                int phase = QuoteAnimation.TypewriterPhaseFrames(typeLen, cf, hf);   
                int cycle = phase * 2;
                int t = tick % cycle;
                
                
                
                long cycleIndex = QuoteRotationCore.CycleIndexOf(tick, cycle);
                if (QuoteRotationCore.ShouldSwitch(tick, cycle, _twCycleIndex))
                {
                    _twCycleIndex = cycleIndex;
                    NextQuoteVariantDirect();
                    return;
                }

                bool reverse = t >= phase;
                int inPhase = reverse ? t - phase : t;
                int shown = QuoteAnimation.TypewriterShown(typeLen, t, cf, hf);

                
                bool holding = shown >= typeLen && t < phase;
                int typeFrames = typeLen * cf;
                int holdTick = t - typeFrames;
                bool cursorOn = !holding || QuoteAnimation.TypewriterCursorBlink(holdTick);
                
                
                if (shown == _twLastShown && cursorOn == _twLastCursor && tick > 1) return;
                
                
                
                
                
                
                double indentPct2 = EconomyConfig.QuotesIndentPercentOn;
                string rendered = holding
                    ? QuoteAnimation.LeftBlock(QuoteAnimation.TypewriterFrame(plain, shown, true), indentPct2)
                    : QuoteAnimation.LeftBlock(QuoteAnimation.TypewriterFrame(plain, shown, cursorOn), indentPct2);
                
                string text = (holding && !cursorOn) ? full : full.Replace(stable, rendered);
                if (WriteQuoteFrame(tmp, text))
                {
                    _twLastShown = shown;
                    _twLastCursor = cursorOn;
                    if (shown == 0 || shown == plain.Length || inPhase % 60 == 0 || _twLogCount < 6)
                    {
                        _twLogCount++;
                        _log.LogInfo("[OI][ui][quote] tw " + (reverse ? "back" : "fwd")
                            + " t=" + inPhase + "/" + phase + " shown=" + shown + "/" + plain.Length);
                    }
                }
            }
            catch { StopQuoteAnimation(); }
        }

        private static int _twLogCount;
        
        
        
        
        
        
        
        
        private static int _quoteNextDiagCount;
        private const int QuoteNextDiagCap = 20;

        
        private static void LogQuoteNextMiss(string why)
        {
            if (_quoteNextDiagCount >= QuoteNextDiagCap) return;
            _quoteNextDiagCount++;
            _log.LogInfo("[OI][ui][quote] next✘ " + why
                + "  #" + _quoteNextDiagCount + "/" + QuoteNextDiagCap
                + (QuoteRotationProbeOn
                    ? "  归属=本次动画自己的(_quoteAnimOwner) main(全局最后写入者)="
                        + (StatNameOf(_mainTmpStat) ?? "(未取到)")
                    : ""));
        }

        
        private static bool QuoteRotationProbeOn { get { return QuoteAnimProbe.Enabled; } }

        





        private static QuoteStatKind ResolveOwnerKind(object stat)
        {
            if (stat == null) return QuoteStatKind.Unknown;
            if (_budgetStat != null && ReferenceEquals(stat, _budgetStat)) return QuoteStatKind.Budget;
            try
            {
                var kind = QuoteRotationCore.KindFromName(StatNameOf(stat));
                if (kind != QuoteStatKind.Unknown) return kind;
            }
            catch { }
            return QuoteStatKind.Unknown;
        }

        
        private static void NextQuoteVariantDirect()
        {
            try
            {
                object tmp;
                object owner;
                QuoteStatKind ownerKind;
                lock (_quoteAnimLock)
                {
                    tmp = _quoteAnimTmp;
                    owner = _quoteAnimOwner;
                    ownerKind = _quoteAnimOwnerKind;
                }
                if (tmp == null)
                {
                    
                    LogQuoteNextMiss("tmp==null");
                    StopQuoteAnimation();
                    return;
                }
                
                
                
                
                
                
                if (owner != null && !ReferenceEquals(owner, _budgetStat))
                {
                    
                    LogQuoteNextMiss("owner≠budget  animOwner="
                        + (StatNameOf(owner) ?? "(未取到)")
                        + " budget=" + (StatNameOf(_budgetStat) ?? "(未取到)")
                        + " same=" + ReferenceEquals(owner, _budgetStat)
                        + " budgetNull=" + (_budgetStat == null)
                        + " kind=" + ownerKind);
                    StopQuoteAnimation();
                    return;
                }
                _quoteVariant = QuoteRotationCore.Advance(_quoteVariant);
                _quoteCacheKey = "";
                _quoteCacheText = "";
                _quoteNextRead = DateTime.MinValue;
                
                
                
                
                string nextFull = ComposeBlocksForOwner(ownerKind);
                string nextStable = StyledFor(ownerKind);
                if (!string.IsNullOrEmpty(_quoteAnimFull) && !string.IsNullOrEmpty(_quoteAnimStable)
                    && !string.IsNullOrEmpty(nextStable))
                {
                    string swapped = _quoteAnimFull.Replace(_quoteAnimStable, nextStable);
                    if (!string.IsNullOrEmpty(swapped)) nextFull = swapped;
                }
                if (string.IsNullOrEmpty(nextFull) || string.IsNullOrEmpty(nextStable))
                {
                    
                    
                    
                    LogQuoteNextMiss("empty  nextFull="
                        + (nextFull == null ? -1 : nextFull.Length)
                        + " nextStable=" + (nextStable == null ? -1 : nextStable.Length)
                        + " kind=" + ownerKind);
                    StopQuoteAnimation();
                    return;
                }
                WriteQuoteFrame(tmp, nextFull);
                lock (_quoteAnimLock)
                {
                    _quoteAnimFull = nextFull;
                    _quoteAnimStable = nextStable;
                    _quoteAnimPlain = PlainFor(ownerKind);          
                    _quoteAnimEffect = EffectFor(ownerKind);
                    _quoteAnimTotal = QuoteAnimation.FrameCount(_quoteAnimEffect);
                    _quoteAnimFrame = 0; _quoteAnimStep = 0;
                    _quoteTickFrame = 0;
                    _twPhaseStartUtc = DateTime.UtcNow;
                    _twLastShown = -1;
                    _twLastCursor = true;
                    _twCycleIndex = 0;
                    _quoteAnimKey = QuoteRotationCore.AnimKey(
                        QuoteAnimation.Name(_quoteAnimEffect), ownerKind, nextStable);
                }
                _log.LogInfo("[OI][ui][quote] tw next variant=" + _quoteVariant
                    + " effect=" + QuoteAnimation.Name(_quoteAnimEffect)
                    + " owner=" + ownerKind);
            }
            catch { StopQuoteAnimation(); }
        }

        



        private static string ComposeBlocksForOwner(QuoteStatKind owner)
        {
            return QuoteRotationCore.PickFor(owner, _composeBudgetBlocksFn, _composeWealthBlocksFn, "");
        }
        











        private static void AdvanceQuoteAnimationStep()
        {
            string full, stable, plain;
            int total, next, step;
            QuoteEffect effect;
            object tmp;
            lock (_quoteAnimLock)
            {
                if (!_quoteAnimActive) return;
                full = _quoteAnimFull;
                stable = _quoteAnimStable;
                plain = _quoteAnimPlain ?? PlainFor(_quoteAnimOwnerKind);
                effect = _quoteAnimEffect;
                total = _quoteAnimTotal;
                tmp = _quoteAnimTmp;
                step = _quoteAnimStep + 1;
                if (_quoteAnimFrame >= total) return;                       
                next = QuoteAnimation.FrameForStep(effect, step, total);     
            }
            if (tmp == null) { StopQuoteAnimation(); return; }
            if (next > total) return;

            bool closing = QuoteAnimation.IsClosingStep(effect, step, total);   
            string frame = closing ? stable : QuoteAnimation.Frame(plain, effect, next, total);
            string text = closing ? full : full.Replace(stable, frame);

            QuoteAnimProbe.Line("step candidate " + next + "/" + total + " step=" + step + " effect="
                + QuoteAnimation.Name(effect) + (closing ? " [closing]" : "")
                + " outLen=" + text.Length + " outHash=" + QuoteAnimProbe.Hash(text)
                + " head=" + QuoteAnimProbe.Clip(text, 100));

            if (closing)
            {
                
                WriteQuoteFrame(tmp, text);
                lock (_quoteAnimLock) { _quoteAnimFrame = next; _quoteAnimStep = step; }
                _log.LogInfo("[OI][ui][quote] step closing frame=" + next + "/" + total + " step=" + step
                    + " effect=" + QuoteAnimation.Name(effect));
                return;
            }

            if (!string.Equals(text, full, StringComparison.Ordinal) && WriteQuoteFrame(tmp, text))
            {
                lock (_quoteAnimLock) { _quoteAnimFrame = next; _quoteAnimStep = step; }
                _log.LogInfo("[OI][ui][quote] step frame=" + next + "/" + total + " step=" + step
                    + " effect=" + QuoteAnimation.Name(effect));
            }
            else
            {
                
                lock (_quoteAnimLock) { _quoteAnimStep = step; }
            }
        }

        
        private static void AdvanceQuoteVariant()
        {
            try
            {
                if (!_quoteAnimActive || _quoteTransitionActive) return;
                string oldStable, full;
                object tmp;
                lock (_quoteAnimLock)
                {
                    oldStable = _quoteAnimStable;
                    full = _quoteAnimFull;
                    tmp = _quoteAnimTmp;
                }
                if (tmp == null || string.IsNullOrEmpty(oldStable) || string.IsNullOrEmpty(full))
                {
                    StopQuoteAnimation();
                    return;
                }
                _quoteSwitchCount++;
                _quoteTransitionActive = true;
                _quoteTransitionFrame = 0;
                _quoteTransitionOldFull = full;
                _quoteTransitionOldStable = oldStable;
                _quoteTransitionOldPlain = _quoteAnimPlain ?? PlainFor(_quoteAnimOwnerKind);
                _quoteTransitionEffect = EffectFor(_quoteAnimOwnerKind);
                _quoteTransitionTmp = tmp;
                _quoteTransitionPendingVariant = (_quoteVariant + 1) % 3;
                _quoteAnimActive = false;
                WriteQuoteFrame(tmp, full.Replace(oldStable, TransitionText(0)));
                _log.LogInfo("[OI][ui][quote] transition=" + TransitionName() + " 30f");
            }
            catch { StopQuoteAnimation(); }
        }

        private static string TransitionName()
        {
            switch (_quoteTransitionEffect)
            {
                case QuoteEffect.Crt:
                case QuoteEffect.Electric:
                    return "Signal Interruption";
                case QuoteEffect.Subtle:
                    return "Subtle Breath";
                default:
                    return "Typewriter Hand-off";
            }
        }

        private static string TransitionText(int frame)
        {
            if (_quoteTransitionEffect == QuoteEffect.Typewriter)
                return QuoteAnimation.TypewriterTransition(_quoteTransitionOldPlain, frame);
            if (_quoteTransitionEffect == QuoteEffect.Subtle)
                return QuoteAnimation.SubtleTransition(_quoteTransitionOldPlain, frame);
            return QuoteAnimation.SignalTransition(frame);
        }

        private static void AdvanceQuoteTransition()
        {
            try
            {
                _quoteTransitionFrame++;
                bool signal = _quoteTransitionEffect == QuoteEffect.Crt || _quoteTransitionEffect == QuoteEffect.Electric;
                bool invisible = signal && (_quoteTransitionFrame % 5 == 0);
                string marker = TransitionText(_quoteTransitionFrame);
                string text = _quoteTransitionOldFull.Replace(_quoteTransitionOldStable, marker);
                WriteQuoteFrame(_quoteTransitionTmp, text);
                QuoteAnimProbe.Line("transition frame=" + _quoteTransitionFrame
                    + " kind=" + TransitionName() + " invisiblePlaceholder=" + invisible);
                if (_quoteTransitionFrame >= 30) FinishQuoteTransition();
            }
            catch { StopQuoteAnimation(); }
        }

        private static void FinishQuoteTransition()
        {
            try
            {
                _quoteVariant = _quoteTransitionPendingVariant;
                _quoteCacheKey = "";
                _quoteCacheText = "";
                _quoteNextRead = DateTime.MinValue;
                string nextBlocks = ComposeBlocksForOwner(_quoteAnimOwnerKind);
                string nextStable = StyledFor(_quoteAnimOwnerKind);
                if (string.IsNullOrEmpty(nextBlocks) || string.IsNullOrEmpty(nextStable) || _quoteTransitionTmp == null)
                {
                    StopQuoteAnimation();
                    return;
                }
                string nextFull = _quoteTransitionOldFull.Replace(_quoteTransitionOldStable, nextStable);
                if (string.Equals(nextFull, _quoteTransitionOldFull, StringComparison.Ordinal))
                {
                    StopQuoteAnimation();
                    return;
                }
                WriteQuoteFrame(_quoteTransitionTmp, nextFull);
                lock (_quoteAnimLock)
                {
                    _quoteAnimFull = nextFull;
                    _quoteAnimStable = nextStable;
                    _quoteAnimTmp = _quoteTransitionTmp;
                    _quoteAnimFrame = 0; _quoteAnimStep = 0;
                    _quoteAnimEffect = EffectFor(_quoteAnimOwnerKind);        
                    _quoteAnimTotal = QuoteAnimation.FrameCount(_quoteAnimEffect);
                    _quoteAnimActive = true;
                    _quoteTickFrame = 0;
                }
                _quoteTransitionActive = false;
                _quoteTransitionFrame = 0;
                _log.LogInfo("[OI][ui][quote] variant=" + _quoteVariant + " effect="
                    + QuoteAnimation.Name(_quoteAnimEffect) + " after transition");
            }
            catch { StopQuoteAnimation(); }
        }

        
        private static void AdvanceQuoteAnimation()
        {
            try
            {
                if (!_quoteAnimActive || DateTime.UtcNow < _quoteAnimNext) return;
                string full, stable, plain;
                int total, next;
                QuoteEffect effect;
                object tmp;
                lock (_quoteAnimLock)
                {
                    if (!_quoteAnimActive || DateTime.UtcNow < _quoteAnimNext) return;
                    _quoteAnimNext = DateTime.UtcNow.AddMilliseconds(60);
                    full = _quoteAnimFull;
                    stable = _quoteAnimStable;
                    plain = _quoteAnimPlain ?? PlainFor(_quoteAnimOwnerKind);
                    effect = _quoteAnimEffect;
                    total = _quoteAnimTotal;
                    tmp = _quoteAnimTmp;
                    next = _quoteAnimFrame + 1;
                }
                if (tmp == null) { StopQuoteAnimation(); return; }
                if (next >= total)
                {
                    WriteQuoteFrame(tmp, full);
                    
                    _quoteVariant = (_quoteVariant + 1) % 3;
                    _quoteCacheKey = "";
                    _quoteCacheText = "";
                    _quoteNextRead = DateTime.MinValue;
                    string nextBlocks = ComposeBlocksForOwner(_quoteAnimOwnerKind);
                    string nextStable = StyledFor(_quoteAnimOwnerKind);
                    if (string.IsNullOrEmpty(nextBlocks) || string.IsNullOrEmpty(nextStable))
                    {
                        StopQuoteAnimation();
                        return;
                    }
                    string nextFull = full.Replace(stable, nextStable);
                    if (string.Equals(nextFull, full, StringComparison.Ordinal))
                    {
                        StopQuoteAnimation();
                        return;
                    }
                    WriteQuoteFrame(tmp, nextFull);
                    lock (_quoteAnimLock)
                    {
                        _quoteAnimFull = nextFull;
                        _quoteAnimStable = nextStable;
                        _quoteAnimFrame = 0; _quoteAnimStep = 0;
                        _quoteAnimEffect = EffectFor(_quoteAnimOwnerKind);   
                        _quoteAnimTotal = QuoteAnimation.FrameCount(_quoteAnimEffect);
                        _quoteAnimNext = DateTime.UtcNow.AddMilliseconds(60);
                        _quoteAnimKey = QuoteAnimation.Name(_quoteAnimEffect) + "|" + nextStable;
                        _quoteAnimActive = true;
                    }
                    _log.LogInfo("[OI][ui][quote] anim=next variant=" + _quoteVariant
                        + " effect=" + QuoteAnimation.Name(_quoteAnimEffect));
                    return;
                }
                string frame = QuoteAnimation.Frame(plain, effect, next, total);
                string text = full.Replace(stable, frame);
                if (string.Equals(text, full, StringComparison.Ordinal) || !WriteQuoteFrame(tmp, text))
                    StopQuoteAnimation();
                else
                    lock (_quoteAnimLock) { _quoteAnimFrame = next; }
            }
            catch { StopQuoteAnimation(); }
        }


        
        
        
        
        private static string _twIndentKey;
        private static double _twIndentPct;

        private static double MeasureCenteredIndent(object tmp, string plainLine, string blockText)
        {
            try
            {
                if (tmp == null || string.IsNullOrEmpty(blockText)) return 0;
                string key = blockText.Length + "|" + blockText.GetHashCode() + "|" + plainLine;
                if (string.Equals(key, _twIndentKey, StringComparison.Ordinal)) return _twIndentPct;

                var v2 = Reflect.Call1(tmp, "GetPreferredValues", blockText);
                var rect = Reflect.Prop(tmp, "rectTransform");
                var r2 = rect == null ? null : Reflect.Prop(rect, "rect");
                if (v2 == null || r2 == null) return 0;
                float blockW = Reflect.ToFloat(Reflect.Prop(v2, "x"));
                float areaW = Reflect.ToFloat(Reflect.Prop(r2, "width"));
                if (areaW <= 1f || blockW <= 1f) return 0;
                double margin = (areaW - blockW) / 2.0;
                if (margin < 0) margin = 0;
                double pct = margin / areaW * 100.0;
                _twIndentKey = key;
                _twIndentPct = pct;
                return pct;
            }
            catch { return 0; }
        }

        private static bool WriteQuoteFrame(object tmp, string text)
        {
            QuoteAnimProbe.Line("write out len=" + (text == null ? -1 : text.Length)
                + " hash=" + QuoteAnimProbe.Hash(text)
                + " head=" + QuoteAnimProbe.Clip(text, 80)
                + " tail=" + QuoteAnimProbe.Clip(text == null ? null : text.Substring(Math.Max(0, text.Length - 140)), 180));
            _writing = true;
            try
            {
                bool ok = Reflect.SetPropOrField(tmp, "text", text);
                string back = Reflect.Str(Reflect.Prop(tmp, "text"));
                string parsed = Reflect.Str(Reflect.Call0(tmp, "GetParsedText"));
                QuoteAnimProbe.Line("write result ok=" + ok + " backLen=" + (back == null ? -1 : back.Length)
                    + " backHash=" + QuoteAnimProbe.Hash(back)
                    + " parsedLen=" + (parsed == null ? -1 : parsed.Length)
                    + " parsedTail=" + QuoteAnimProbe.Clip(parsed == null ? null : parsed.Substring(Math.Max(0, parsed.Length - 80)), 100));
                _probeWriteCount++;
                if (QuoteAnimProbe.Enabled && _probeWriteCount <= 12) ProbeTmpState(tmp, "after-write#" + _probeWriteCount);
                return ok;
            }
            catch (Exception e)
            {
                QuoteAnimProbe.Line("write exception: " + e.Message);
                return false;
            }
            finally { _writing = false; }
        }

        private static void StopQuoteAnimation()
        {
            if (QuoteAnimProbe.Enabled)
            {
                try
                {
                    var caller = new System.Diagnostics.StackTrace(1, false).GetFrame(0);
                    QuoteAnimProbe.Line("stop caller=" + (caller == null ? "?" : caller.GetMethod().Name)
                        + " active=" + _quoteAnimActive + " frame=" + _quoteTickFrame
                        + " variant=" + _quoteVariant);
                }
                catch { }
            }
            _quoteTransitionActive = false;
            _quoteTransitionFrame = 0;
            
            
            try { _quoteOwners.SetVariant(_quoteAnimOwner, QuoteRotationCore.Normalize(_quoteVariant)); }
            catch { }
            lock (_quoteAnimLock)
            {
                _quoteAnimActive = false;
            }
        }

        
        private static void ProbeQuoteLayout(object mainSlot, string text)
        {
            if (_quoteLayoutLogged) return;
            _quoteLayoutLogged = true;
            try
            {
                _log.LogInfo("[OI][ui][quote] layout: tmp=" + mainSlot.GetType().Name
                    + " textLen=" + (text == null ? -1 : text.Length)
                    + " maxVisibleCharacters=" + Reflect.Str(Reflect.Prop(mainSlot, "maxVisibleCharacters"))
                    + " overflowMode=" + Reflect.Str(Reflect.Prop(mainSlot, "overflowMode"))
                    + " enableAutoSizing=" + Reflect.Str(Reflect.Prop(mainSlot, "enableAutoSizing"))
                    + " fontSize=" + Reflect.Str(Reflect.Prop(mainSlot, "fontSize")));
                object rt = Reflect.Prop(mainSlot, "rectTransform");
                object parent = Reflect.Prop(rt, "parent");
                object go = Reflect.Prop(parent, "gameObject");
                object prt = null;
                var rtType = ResolveType("UnityEngine.RectTransform") ?? ResolveTypeSimple("RectTransform");
                try { if (rtType != null && go != null) prt = GetComponentGeneric(go, rtType); } catch { }
                if (prt == null) { try { if (rtType != null && go != null) prt = Reflect.Call1(go, "GetComponent", rtType); } catch { } }
                if (prt == null) { try { if (go != null) prt = Reflect.Call1(go, "GetComponentByName", "RectTransform"); } catch { } }
                if (prt == null) { try { if (parent != null) prt = Reflect.Call1(parent, "GetComponentByName", "RectTransform"); } catch { } }
                if (prt == null) { try { if (rtType != null && parent != null) prt = Reflect.Call1(parent, "GetComponent", rtType); } catch { } }
                _log.LogInfo("[OI][ui][quote] layout parent: type=" + (parent == null ? "null" : parent.GetType().Name)
                    + " name=" + Reflect.Str(Reflect.Prop(parent, "name"))
                    + " go=" + (go == null ? "null" : go.GetType().Name)
                    + " rt=" + (prt == null ? "null" : prt.GetType().Name)
                    + " sizeDelta=" + (prt == null ? "" : Reflect.Str(Reflect.Prop(prt, "sizeDelta")))
                    + " rect=" + (prt == null ? "" : Reflect.Str(Reflect.Prop(prt, "rect"))));
                
                Type imgType = ResolveType("UnityEngine.UI.Image") as Type;
                object cur = parent;
                bool expanded = false;
                for (int d = 0; d < 8 && cur != null; d++)
                {
                    object cgo = Reflect.Prop(cur, "gameObject");
                    object crt = GetComponentGeneric(cgo, rtType);
                    object img = imgType == null ? null : GetComponentGeneric(cgo, imgType);
                    string sz = crt == null ? "" : Reflect.Str(Reflect.Prop(crt, "sizeDelta"));
                    _log.LogInfo("[OI][ui][quote] ancestor[" + d + "]: name=" + Reflect.Str(Reflect.Prop(cur, "name"))
                        + " rt=" + (crt == null ? "null" : crt.GetType().Name)
                        + " image=" + (img == null ? "no" : "yes")
                        + " sizeDelta=" + sz);
                    if (!expanded && img != null && crt != null)
                    {
                        object size = Reflect.Prop(crt, "sizeDelta");
                        float w = size == null ? 0 : Convert.ToSingle(Reflect.Prop(size, "x"));
                        if (w >= 100f) { TryExpandTooltip(crt); expanded = true; }
                    }
                    cur = Reflect.Prop(cur, "parent");
                }

                
                int childCount = Reflect.ToInt(Reflect.Prop(parent, "childCount"));
                for (int i = 0; i < childCount; i++)
                {
                    object ch = Reflect.Call1(parent, "GetChild", i);
                    if (ch == null) continue;
                    object cgo = Reflect.Prop(ch, "gameObject");
                    object crt = GetComponentGeneric(cgo, rtType);
                    object img = imgType == null ? null : GetComponentGeneric(cgo, imgType);
                    object sz = crt == null ? null : Reflect.Prop(crt, "sizeDelta");
                    float w = sz == null ? 0 : Convert.ToSingle(Reflect.Prop(sz, "x"));
                    _log.LogInfo("[OI][ui][quote] child[" + i + "]: name=" + Reflect.Str(Reflect.Prop(ch, "name"))
                        + " image=" + (img == null ? "no" : "yes")
                        + " sizeDelta=" + (sz == null ? "" : Reflect.Str(sz))
                        + " rect=" + (crt == null ? "" : Reflect.Str(Reflect.Prop(crt, "rect"))));
                    if (img != null && crt != null && w >= 100f)
                    {
                        TryExpandTooltip(crt);
                        _log.LogInfo("[OI][ui][quote] child[" + i + "] 作为背景容器加高");
                    }
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] layout 诊断失败：" + e.Message); }
        }

        
        private static object GetComponentGeneric(object go, Type compType)
        {
            try
            {
                foreach (var m in go.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (m.Name != "GetComponent" || !m.IsGenericMethodDefinition) continue;
                    if (m.GetGenericArguments().Length != 1) continue;
                    return m.MakeGenericMethod(compType).Invoke(go, null);
                }
            }
            catch { }
            return null;
        }

        
        private static void TryExpandTooltip(object prt)
        {
            try
            {
                object size = Reflect.Prop(prt, "sizeDelta");
                if (size == null) return;
                float x = Convert.ToSingle(Reflect.Prop(size, "x"));
                float y = Convert.ToSingle(Reflect.Prop(size, "y"));
                object grew = Activator.CreateInstance(size.GetType(), new object[] { x, y + 64f });
                if (Reflect.SetPropOrField(prt, "sizeDelta", grew))
                    _log.LogInfo("[OI][ui][quote] Tooltip 高度 +64：sizeDelta " + x + "x" + y + " → " + x + "x" + (y + 64f));
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] Tooltip 加高失败：" + e.Message); }
        }

        private static string _quoteCacheKey;
        private static string _quoteCacheText;
        private static int _quoteLogCount;
        private static DateTime _quoteNextRead = DateTime.MinValue;

        
        
        
        
        
        private static readonly QuoteRotationCore.QuoteOwnerTexts _quoteTexts =
            new QuoteRotationCore.QuoteOwnerTexts();

        private static string _lastQuotePlain
        {
            get { return _quoteTexts.Plain(QuoteStatKind.Budget); }
            set { _quoteTexts.SetPlain(QuoteStatKind.Budget, value); }
        }
        private static string _lastQuoteStyled
        {
            get { return _quoteTexts.Styled(QuoteStatKind.Budget); }
            set { _quoteTexts.SetStyled(QuoteStatKind.Budget, value); }
        }
        
        private static string _lastWealthStyled
        {
            get { return _quoteTexts.Styled(QuoteStatKind.Wealth); }
            set { _quoteTexts.SetStyled(QuoteStatKind.Wealth, value); }
        }
        
        private static string _lastWealthPlain
        {
            get { return _quoteTexts.Plain(QuoteStatKind.Wealth); }
            set { _quoteTexts.SetPlain(QuoteStatKind.Wealth, value); }
        }

        
        private static string StyledFor(QuoteStatKind owner)
        {
            return owner == QuoteStatKind.Wealth ? _lastWealthStyled : _lastQuoteStyled;
        }

        
        private static string PlainFor(QuoteStatKind owner)
        {
            return owner == QuoteStatKind.Wealth ? _lastWealthPlain : _lastQuotePlain;
        }

        
        private static QuoteEffect EffectFor(QuoteStatKind owner)
        {
            return owner == QuoteStatKind.Wealth ? _lastWealthEffect : _lastQuoteEffect;
        }

        private static QuoteEffect _lastQuoteEffect = QuoteEffect.Typewriter;
        
        private static QuoteEffect _lastWealthEffect = QuoteEffect.LedgerReveal;
        





        private static QuoteEffect _quoteAnimEffect = QuoteEffect.Typewriter;
        private static string _quoteBaseKey = "";
        
        private static string _quotePinCell = "";
        private static DateTime _quotePinAt = DateTime.MinValue;
        



        private static bool _detailReadyAtPin;
        
        private static int _quotePinReasonLogCount;
        private static int _quotePinTurn = int.MinValue;
        private static int _quoteVariant;

        
        
        
        
        
        
        
        
        
        private static object _quoteAnimOwner;                        
        private static QuoteStatKind _quoteAnimOwnerKind = QuoteStatKind.Unknown;  
        private static string _quoteAnimPlain;                        
        private static readonly QuoteOwnerRegistry _quoteOwners = new QuoteOwnerRegistry();  
        
        private static readonly Func<string> _composeBudgetBlocksFn = ComposeBudgetBlocks;
        private static readonly Func<string> _composeWealthBlocksFn = ComposeWealthBlocks;

        private static DateTime _quoteAnimNext = DateTime.MinValue;

        private static readonly object _quoteAnimLock = new object();
        private static object _quoteAnimTmp;
        private static string _quoteAnimFull;
        private static string _quoteAnimStable;
        private static string _quoteAnimKey;
        private static int _quoteAnimFrame;
        


        private static int _quoteAnimStep;
        private static int _quoteAnimTotal;
        private static bool _quoteAnimActive;
        private static int _quoteAnimStarts;
        private static bool _quoteTransitionActive;
        private static int _quoteTransitionFrame;
        private static string _quoteTransitionOldFull;
        private static string _quoteTransitionOldStable;
        private static string _quoteTransitionOldPlain;
        private static QuoteEffect _quoteTransitionEffect;
        private static object _quoteTransitionTmp;
        private static int _quoteTransitionPendingVariant;
        private static bool _quoteTickerHooked;
        private static bool _quoteTickSeen;
        private static int _quoteTickCallbackCount;
        private static int _probeSetTextCount;
        private static int _probeWriteCount;
        private static int _quoteTickFrame;
        private static int _quoteSwitchCount;

        



        private static List<string> ActiveEmergencyTags()
        {
            var tags = new List<string>();
            try
            {
                bool emergency = IsTrue("BaseGame.Policy_Law_EmergencyDecree");
                bool arcasia = IsTrue("BaseGame.Reform_EmergencyDecree_Embargo_Arcasia");
                bool contana = IsTrue("BaseGame.Reform_EmergencyDecree_Embargo_UC");
                bool monarchy = IsTrue("BaseGame.Reform_EmergencyDecree_Embargo_Rumburg");
                tags = EmergencyQuoteSelector.BuildTags(emergency, arcasia, contana, monarchy);
            }
            catch { }
            return tags;
        }

        
        private static string ComposeBudgetQuoteCached()
        {
            try
            {
                
                if (DateTime.UtcNow < _quoteNextRead) return _quoteCacheText ?? "";
                _quoteNextRead = DateTime.UtcNow.AddMilliseconds(750);

                
                
                
                
                
                int min = ReadIntVar("BaseGame.Sordland_HUDStat_GovernmentBudget_Min", -40, 120);
                int max = ReadIntVar("BaseGame.Sordland_HUDStat_GovernmentBudget_Max", -40, 120);
                if (min == int.MinValue) min = -20;
                if (max == int.MinValue || max <= min) max = 30;
                int budget = ReadIntVar("BaseGame.GovernmentBudget", -40, 120);
                if (budget == int.MinValue) budget = min;
                int turn = PreviewTurn();

                var activeTags = ActiveEmergencyTags();
                var emergency = EmergencyQuoteSelector.Select(activeTags);
                string emergencyId = emergency == null ? "" : emergency.Id;
                
                
                
                
                
                
                double ratioNow = BudgetQuoteMatrix.Ratio(budget, min, max);
                string xBandNow = BudgetQuoteMatrix.XBand(ratioNow);
                string yBandNow = BudgetQuoteMatrix.YBand(_detailTotal);
                
                if (turn != _quotePinTurn)
                {
                    _quotePinTurn = turn;
                    _quotePinCell = "";
                }
                string liveCell = xBandNow + "_" + yBandNow;
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                
                bool detailReady = _detailRev > 0;
                bool pinWasPlaceholder = !_detailReadyAtPin;
                bool bandChanged = !string.IsNullOrEmpty(_quotePinCell)
                                   && !string.Equals(_quotePinCell, liveCell, StringComparison.Ordinal);
                if (string.IsNullOrEmpty(_quotePinCell)
                    || (DateTime.UtcNow - _quotePinAt).TotalSeconds > 30
                    || (detailReady && pinWasPlaceholder)          
                    || (detailReady && bandChanged))               
                {
                    
                    
                    if (_quotePinReasonLogCount < 20
                        && (_detailReadyAtPin != detailReady || bandChanged))
                    {
                        _quotePinReasonLogCount++;
                        _log.LogInfo("[OI][ui][quote][pin] 换格原因="
                            + (!detailReady ? "首次（明细未就绪，占位格不可信）"
                               : pinWasPlaceholder ? "明细由占位→真实"
                               : bandChanged ? "真实值跨档"
                               : "30 秒锁过期")
                            + " old=" + (_quotePinCell ?? "(空)")
                            + " new=" + liveCell
                            + " detailTotal=" + _detailTotal
                            + " detailRev=" + _detailRev
                            + " yBandNow=" + yBandNow
                            + " turn=" + turn);
                    }
                    _quotePinCell = liveCell;
                    _quotePinAt = DateTime.UtcNow;
                    _detailReadyAtPin = detailReady;
                }
                int cut = _quotePinCell.IndexOf('_');
                string pinX = cut > 0 ? _quotePinCell.Substring(0, cut) : xBandNow;
                string pinY = cut > 0 ? _quotePinCell.Substring(cut + 1) : yBandNow;
                string cellKey = _quotePinCell + "|" + turn + "|" + emergencyId;
                
                
                
                if (!string.Equals(cellKey, _quoteBaseKey, StringComparison.Ordinal))
                {
                    _quoteBaseKey = cellKey;
                }
                
                string baseKey = cellKey + "|rev" + _detailRev;
                string key = baseKey + "|" + _quoteVariant;
                if (string.Equals(key, _quoteCacheKey, StringComparison.Ordinal)) return _quoteCacheText;

                string xBand = pinX;
                string yBand = pinY;
                BudgetQuote q;
                if (emergency != null)
                {
                    q = EmergencyQuoteSelector.Pick(emergency, _quoteVariant);
                    _lastQuoteEffect = QuoteEffect.Crt; 
                }
                else
                {
                    q = BudgetQuoteMatrix.SelectCell(xBand, yBand, turn, _quoteVariant);
                    _lastQuoteEffect = QuoteAnimation.ForCell(
                        BudgetQuoteMatrix.XIndex(xBand), BudgetQuoteMatrix.YIndex(yBand));
                    
                    var forced = EconomyConfig.QuotesForcedEffect();
                    if (forced.HasValue) _lastQuoteEffect = forced.Value;
                }
                
                string text = BudgetQuoteMatrix.Compose(q, EconomyConfig.QuotesAttributedOn) + " ";
                _quoteCacheKey = key;
                _quoteCacheText = text;
                _lastQuotePlain = text;
                if (_quoteLogCount < 20 && !string.IsNullOrEmpty(text))
                {
                    _quoteLogCount++;
                    _log.LogInfo("[OI][ui][quote] cell=" + xBand + "_" + yBand
                        + " effect=" + QuoteAnimation.Name(_quoteAnimEffect)
                        + (emergency == null ? "" : " emergency=" + emergency.Id
                            + " tags=" + EmergencyQuoteSelector.TagList(activeTags))
                        + " budget=" + budget + "/[" + min + "," + max + "]"
                        + " delta=" + _detailTotal + " turn=" + turn);
                }
                return text;
            }
            catch { return ""; }
        }

        private static string ComposeDetailCached()
        {
            EnsureRiziaColors();

            var key = new InGameDetailFormat.DetailCacheKey();
            key.Rev = _detailRev;
            key.Style = EconomyConfig.InGameDetailStyleKind;
            key.Frame = EconomyConfig.InGameDetailFrameOn;
            key.Preview = _preview;
            key.HasSettle = _hasSettle;
            key.PosHex = _riziaPosHex;
            key.NegHex = _riziaNegHex;
            key.Tier = EconomyPatches.CurrentIndicatorTierForCache();   
            
            try { key.TourismTier = EconomyConfig.TourismOn ? ReadTourismTier() : -1; } catch { key.TourismTier = -1; }

            if (_cacheValid && _cacheKey.Matches(key))
            {
                _composeHits++;
                return _cacheText;
            }

            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            var text = ComposeDetail();
            _composeTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;

            _cacheText = text;
            _cacheValid = true;
            _cacheKey = key;
            _composeRuns++;
            return text;
        }

        
        private const string QuoteBlockGap = "\n\n";

        




        private static string ComposeBudgetBlocks()
        {
            var detail = ComposeDetailCached();
            if (!EconomyConfig.QuotesEnabledOn) return detail;
            var quote = ComposeBudgetQuoteCached();
            if (string.IsNullOrEmpty(quote)) return detail;
            if (detail.Length == 0 && !EconomyConfig.QuotesShowWhenDetailEmptyOn) return detail;
            
            string plain = quote;
            quote = QuoteAnimation.Stable(plain);
            
            _lastQuoteStyled = quote;
            
            
            
            string emitted = QuoteFrameOrStable(plain, quote);
            return detail.Length == 0 ? emitted : detail + QuoteBlockGap + emitted;
        }

        



        private static string QuoteFrameOrStable(string plain, string styledStable)
        {
            try
            {
                if (!_quoteAnimActive || _quoteTransitionActive) return styledStable;
                int frame, total;
                QuoteEffect effect;
                lock (_quoteAnimLock)
                {
                    frame = _quoteAnimFrame;
                    total = _quoteAnimTotal;
                    effect = _quoteAnimEffect;
                }
                if (frame <= 0 || total <= 1 || frame >= total) return styledStable;
                string rendered = QuoteAnimation.Frame(plain, effect, frame, total);
                if (string.IsNullOrEmpty(rendered)) return styledStable;
                _quoteComposeFrameCount++;
                if (_quoteComposeFrameCount % 200 == 1)
                {
                    _log.LogInfo("[OI][ui][quote] compose-frame=" + frame + "/" + total
                        + " effect=" + QuoteAnimation.Name(effect)
                        + "（说明 tooltip 重问时给出的就是当前帧，不是整句）");
                }
                return rendered;
            }
            catch { return styledStable; }
        }

        private static int _quoteComposeFrameCount;   

        
        private static string PerfUs(long ticks, int n)
        {
            if (n <= 0) return "n/a";
            double us = ticks * 1000000.0 / System.Diagnostics.Stopwatch.Frequency / n;
            return us.ToString("F1", CultureInfo.InvariantCulture) + "µs";
        }

        



        private static void PerfLog(string tag)
        {
            try
            {
                _log.LogInfo("[OI][ui][perf] " + tag
                    + "｜主槽 set_text 命中=" + _wdFires
                    + "（早退 " + _wdNoop + " / 真补写 " + _wdWrites + "）"
                    + "｜旧路径 " + PerfUs(_probeTicks, _probeN) + "×" + _probeN
                    + "｜新路径 " + PerfUs(_fastTicks, _fastN) + "×" + _fastN
                    + "｜明细重算 " + _composeRuns + " 次 共 " + PerfUs(_composeTicks, _composeRuns)
                    + "（缓存命中 " + _composeHits + "）"
                    + "｜生产者进入 " + _producerCalls);
            }
            catch { }
        }

        
        
        private static string _riziaPosHex;
        private static string _riziaNegHex;
        
        private static object _riziaColorOwner;

        









        private static void EnsureRiziaColors()
        {
            var st = _budgetStat;
            if (ReferenceEquals(_riziaColorOwner, st) && _riziaPosHex != null && _riziaNegHex != null) return;
            _riziaColorOwner = st;
            try
            {
                if (!Reflect.Usable(st)) return;
                var pos = ColorToHex(Reflect.Prop(st, "tooltipPositiveColor"));
                var neg = ColorToHex(Reflect.Prop(st, "tooltipNegativeColor"));
                if (pos != null) _riziaPosHex = pos;
                if (neg != null) _riziaNegHex = neg;
                if (pos != null || neg != null)
                {
                    _log.LogInfo("[OI][ui] Rizia 形态取色：正=" + (pos ?? "(读不到，回退实测常量)")
                        + " 负=" + (neg ?? "(读不到，回退实测常量)")
                        + " 来源=统计实例 tooltipPositiveColor/tooltipNegativeColor");
                }
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][ui] Rizia 取色异常（回退实测常量）：" + e.Message);
            }
        }

        
        private static string ColorToHex(object color)
        {
            if (color == null) return null;
            try
            {
                var r = Reflect.Prop(color, "r");
                var g = Reflect.Prop(color, "g");
                var b = Reflect.Prop(color, "b");
                if (r == null || g == null || b == null) return null;
                return InGameDetailFormat.RgbaToHex(
                    Convert.ToDouble(r, CultureInfo.InvariantCulture),
                    Convert.ToDouble(g, CultureInfo.InvariantCulture),
                    Convert.ToDouble(b, CultureInfo.InvariantCulture));
            }
            catch { return null; }
        }

        
        







        private static void Post_TooltipModifier(object __instance, object __0, ref string __result)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                
                _tooltipCallCount++;
                var statName = StatNameOf(__instance);
                var dataName = Reflect.Str(Reflect.Prop(__0, "NameInDatabase"));
                var isBudget = IsBudgetStat(__instance, __0, statName);

                if (!_firstTooltipLogged)
                {
                    _firstTooltipLogged = true;
                    _log.LogInfo("[OI][ui] A 首次被调用（自观测）：统计=" + Describe(statName)
                        + " HUDStatData.NameInDatabase=" + Describe(dataName)
                        + " 判为预算=" + isBudget
                        + " 调用序号=" + _tooltipCallCount
                        + " 已捕获预算实例=" + (_budgetStat != null));
                }

                
                if (EconomyConfig.InGameDetail == null || !EconomyConfig.InGameDetail.Value) return;

                
                if (!isBudget) return;

                
                AdoptBudgetStat(__instance, statName, "tooltip调用");

                ObserveOnce(__instance, __0, statName, __result);

                
                
                
                
                EconomyPatches.ApplyWealthNow("首次悬停");
                RefreshDetailPreview("tooltip调用");

                var text = ComposeBudgetBlocks();   
                if (text.Length == 0) return;      

                __result = text;
                _lastTooltipText = text;

                if (EconomyConfig.VerboseLog != null && EconomyConfig.VerboseLog.Value)
                    _log.LogInfo("[OI][ui] 明细已注入（A）len=" + text.Length + " stat=" + statName);
            }
            catch { }   
        }

        




        private static void Post_StatSetupData(object __instance, object __0)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                _budgetSetupCount++;
                var dataName = Reflect.Str(Reflect.Prop(__0, "NameInDatabase"));
                var isBudget = IsBudgetStat(__instance, __0, StatNameOf(__instance));

                
                if (_budgetSetupCount == 1 || isBudget)
                {
                    _log.LogInfo("[OI][ui] Setup(HUDStatData) 观测：序号=" + _budgetSetupCount
                        + " NameInDatabase=" + Describe(dataName)
                        + " 判为预算=" + isBudget
                        + " 已捕获预算实例=" + (_budgetStat != null));
                }

                if (!isBudget) return;

                AdoptBudgetStat(__instance, dataName, "Setup");
                
                
                
                EconomyPatches.ApplyWealthNow("HUD Setup(HUDStatData)");
                
                
                CaptureBaseTooltipWidth(Reflect.Prop(__instance, "statTooltipText"));
                
                RefreshDetailPreview("HUD Setup(HUDStatData)");
            }
            catch { }
        }

        




        private static void AdoptBudgetStat(object instance, string statName, string how)
        {
            try
            {
                if (instance == null || !Reflect.Usable(instance)) return;
                
                
                
                
                
                if (IsWealthName(statName) || IsWealthName(StatNameOf(instance)))
                {
                    if (_wealthStat == null || !Reflect.Usable(_wealthStat))
                    {
                        
                        
                        
                        
                        
                        try { if (_wealthStat != null) _quoteOwners.Forget(_wealthStat); } catch { }
                        _wealthStat = instance;
                        if (!_wealthAdoptLogged)
                        {
                            _wealthAdoptLogged = true;
                            _log.LogInfo("[OI][ui] 已捕获**财富** HUD 统计实例：stat=" + Describe(statName)
                                + " 来源=" + how + "（用于写后刷新显示）");
                        }
                    }
                    return;
                }
                if (_budgetStat != null && Reflect.Usable(_budgetStat)) return;

                
                try { if (_budgetStat != null) _quoteOwners.Forget(_budgetStat); } catch { }
                _budgetStat = instance;
                if (!_budgetAdoptLogged)
                {
                    _budgetAdoptLogged = true;
                    _log.LogInfo("[OI][ui] 已（补）捕获预算 HUD 统计实例：stat=" + Describe(statName)
                        + " 来源=" + how);
                }
            }
            catch { }
        }

        






        private static void Post_StatSetupNoArg(object __instance)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                if (EconomyConfig.InGameDetail == null || !EconomyConfig.InGameDetail.Value) return;
                if (__instance == null || !ReferenceEquals(__instance, _budgetStat)) return;

                var name = StatNameOf(__instance);
                ObserveOnce(__instance, name != null ? Reflect.Prop(__instance, "currentHUDStatData") : null, name, null);

                
                
                RefreshDetailPreview("HUD Setup()");
            }
            catch { }
        }

        






















        internal static string RefreshWealthHud(string why)
        {
            try
            {
                var stat = _wealthStat;
                if (stat == null) return "（财富 HUD 未捕获，未刷新）";
                if (!Reflect.Usable(stat)) { _wealthStat = null; return "（财富 HUD 引用失效，未刷新）"; }

                int varBefore = ReadIntVar("BaseGame.PersonalWealth", -40, 200);
                int shownBefore = Reflect.ToInt(Reflect.Call0(stat, "GetCurrentValue"));

                var t = stat.GetType();
                var setup = t.GetMethod("Setup", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                if (setup == null) return "（财富 stat 无参 Setup 不存在）";
                setup.Invoke(stat, null);

                
                try { ApplyDetailToStat(stat, ComposeWealthBlocks()); } catch { }

                int shownAfter = Reflect.ToInt(Reflect.Call0(stat, "GetCurrentValue"));
                int varAfter = ReadIntVar("BaseGame.PersonalWealth", -40, 200);

                if (_wealthHudRefreshLogs < 12)
                {
                    _wealthHudRefreshLogs++;
                    _log.LogInfo("[OI][wealth][hud] 刷新（" + (why ?? "写入后") + "）@"
                        + System.DateTime.Now.ToString("HH:mm:ss.fff")
                        + " ｜ GetCurrentValue=" + shownBefore + " → " + shownAfter
                        + " ｜ 变量=" + (varBefore == int.MinValue ? "未读到" : varBefore.ToString())
                        + " → " + (varAfter == int.MinValue ? "未读到" : varAfter.ToString())
                        + " ｜ 显示=变量? " + (shownAfter == varAfter ? "一致 ✓" : "不一致 ✗"));
                }
                return "，财富 HUD 已刷新为 " + shownAfter;
            }
            catch (Exception e)
            {
                return "（财富 HUD 刷新异常：" + e.GetType().Name + "）";
            }
        }

        private static void ApplyDetailToBudgetStat()
        {
            ApplyDetailToStat(null, null);
        }

        

        private static void ApplyDetailToStat(object statOverride, string textOverride)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                if (EconomyConfig.InGameDetail == null || !EconomyConfig.InGameDetail.Value) return;

                var text = textOverride ?? ComposeBudgetBlocks();
                if (string.IsNullOrEmpty(text)) return;   

                
                
                
                if (statOverride == null && !_hasSettle) { ProbeSlotsOnce(ResolveBudgetStat()); return; }

                var stat = statOverride ?? ResolveBudgetStat();
                if (stat == null)
                {
                    
                    
                    FailOnce(ref _statMissLogged, "本体预算 HUD 统计实例",
                        "未捕获到 Sordland_HUDStat_GovernmentBudget 的 TemplateHUDStat 实例（三级均未命中："
                        + "缓存 / HUDPanel.instantiatedHUDStats / 场景扫描 FindObjectsOfType），明细无法写入");
                    return;
                }

                
                EnsureModifierVisible(stat, StatNameOf(stat));

                
                var backupSlot = Reflect.Prop(stat, "statTooltipModifierText");
                var mainSlot = Reflect.Prop(stat, "statTooltipText");
                var backupSlotOk = Reflect.Usable(backupSlot);
                var mainSlotOk = Reflect.Usable(mainSlot);
                ProbeSlotsOnce(stat, backupSlot, mainSlot, backupSlotOk, mainSlotOk);
                LogInjectTargetOnce(mainSlotOk, backupSlotOk);

                
                
                if (mainSlotOk) { _mainTmp = mainSlot; _mainTmpStat = stat; }
                if (backupSlotOk) _backupTmp = backupSlot;

                
                var main = new AppendResult();
                
                
                string mainBasis = (statOverride == null) ? _vanillaBase : _wealthBase;   
                bool mainWritten = mainSlotOk && AppendToMainSlot(mainSlot, text, out main, mainBasis);
                if (mainWritten)
                {
                    
                    
                    
                    
                    
                    EnableTooltipWrap(mainSlot);
                    LockQuoteWidth(mainSlot, text);
                    
                    if (statOverride == null)
                    {
                        if (EconomyConfig.QuotesEnabledOn) StartQuoteAnimation(mainSlot, stat);
                    }
                    else
                    {
                        if (EconomyConfig.WealthQuotesEnabledOn)
                        {
                            
                            StartQuoteAnimation(mainSlot, stat);
                        }
                    }
                }

                
                bool backupWritten = backupSlotOk && EconomyConfig.InGameDetailBackupSlotOn
                                     && WriteBackupSlot(backupSlot, text);

                if (!mainWritten && !backupWritten)
                {
                    FailOnce(ref _slotMissLogged, "本体 HUD 预算明细槽位",
                        "statTooltipText 与 statTooltipModifierText 均不可用（字段不存在或为 null）—— 本体 HUD 无可用明细槽位");
                    return;
                }

                _lastTooltipText = text;
                _writeCount++;
                LogInjection(stat, text, main, mainWritten, mainSlotOk, backupWritten, backupSlotOk);
            }
            catch (Exception e) { _log.LogWarning("[OI][ui] 路径 B 写入异常：" + e.Message); }
        }

        













        private static object ResolveBudgetStat()
        {
            try
            {
                var stat = _budgetStat;
                if (stat != null && Reflect.Usable(stat)) return stat;

                
                var panelCand = new List<object>();
                var panelNames = new List<string>();
                CollectPanelStatCandidates(panelCand, panelNames);

                
                var sceneCand = new List<object>();
                var sceneNames = new List<string>();
                if (InGameDetailFormat.PickBudgetStatIndex(panelNames) < 0)
                    CollectSceneStatCandidates(sceneCand, sceneNames);

                int idx;
                var src = InGameDetailFormat.PickBudgetStat(false, panelNames, sceneNames, out idx);
                object picked = null;
                if (src == InGameDetailFormat.BudgetStatSource.Panel
                    && idx >= 0 && idx < panelCand.Count) picked = panelCand[idx];
                else if (src == InGameDetailFormat.BudgetStatSource.Scene
                    && idx >= 0 && idx < sceneCand.Count) picked = sceneCand[idx];
                if (picked == null) return null;

                _budgetStat = picked;
                if (!_budgetAdoptLogged)
                {
                    _budgetAdoptLogged = true;
                    bool fromPanel = src == InGameDetailFormat.BudgetStatSource.Panel;
                    _log.LogInfo("[OI][ui] 已（补）捕获预算 HUD 统计实例：stat="
                        + Describe(fromPanel ? panelNames[idx] : sceneNames[idx])
                        + " 来源=" + (fromPanel
                            ? "HUDPanel.instantiatedHUDStats[" + idx + "]"
                            : "场景扫描[" + idx + "]"));
                }
                return picked;
            }
            catch (Exception e) { _log.LogWarning("[OI][ui] 定位预算统计异常：" + e.Message); }
            return null;
        }

        












        private static void CollectSceneStatCandidates(List<object> instances, List<string> names)
        {
            try
            {
                if (_hudStatType == null) _hudStatType = Reflect.FindType(null, "TemplateHUDStat");
                var t = _hudStatType;
                if (t == null)
                {
                    WarnSceneScanOnce("类型解析", new Exception("Reflect.FindType(null, \"TemplateHUDStat\") 返回 null"));
                    return;
                }

                Il2CppSystem.Type il2 = null;
                try { il2 = Il2CppInterop.Runtime.Il2CppType.From(t); }
                catch (Exception e) { WarnSceneScanOnce("Il2CppType.From(TemplateHUDStat)", e); }
                if (il2 == null) return;

                string how = "FindObjectsOfType";
                try
                {
                    var arr = UnityEngine.Object.FindObjectsOfType(il2);
                    AddSceneStatCandidates(arr, instances, names);
                }
                catch (Exception e) { WarnSceneScanOnce("FindObjectsOfType", e); }

                if (instances.Count == 0)
                {
                    how = "FindObjectsOfTypeAll";
                    try
                    {
                        var all = UnityEngine.Resources.FindObjectsOfTypeAll(il2);
                        AddSceneStatCandidates(all, instances, names);
                    }
                    catch (Exception e) { WarnSceneScanOnce("Resources.FindObjectsOfTypeAll", e); }
                }

                if (_sceneScanLogs < 6)
                {
                    _sceneScanLogs++;
                    var sb = new StringBuilder();
                    for (int i = 0; i < names.Count && i < 8; i++)
                    {
                        if (i > 0) sb.Append(", ");
                        sb.Append(string.IsNullOrEmpty(names[i]) ? "(无名)" : names[i]);
                    }
                    _log.LogInfo("[OI][ui] 场景扫描 TemplateHUDStat（" + how + "）：" + instances.Count + " 个"
                        + (names.Count > 0 ? " [" + sb + "]" : ""));
                }
            }
            catch (Exception e) { WarnSceneScanOnce("场景扫描", e); }
        }

        
        private static void AddSceneStatCandidates(
            Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<UnityEngine.Object> arr,
            List<object> instances, List<string> names)
        {
            if (arr == null) return;
            int n;
            try { n = arr.Length; } catch { return; }
            for (int i = 0; i < n; i++)
            {
                object o;
                try { o = arr[i]; } catch { continue; }
                if (o == null || !Reflect.Usable(o)) continue;
                instances.Add(o);
                names.Add(StatNameOf(o) ?? "");
            }
        }

        
        private static void WarnSceneScanOnce(string what, Exception e)
        {
            if (_sceneScanLogs >= 6) return;
            _sceneScanLogs++;
            try
            {
                _log.LogWarning("[OI][ui] 场景扫描 " + what + " 异常："
                    + e.GetType().Name + "：" + e.Message);
            }
            catch { }
        }

        
        private static void CollectPanelStatCandidates(List<object> instances, List<string> names)
        {
            try
            {
                var list = _hudPanel == null ? null : Reflect.Call0(_hudPanel, "get_instantiatedHUDStats");
                var count = Reflect.ListCount(list);
                if (count <= 0) return;

                var items = list as System.Collections.IList;
                for (int i = 0; i < count; i++)
                {
                    object s;
                    try
                    {
                        
                        s = items != null ? items[i] : Reflect.Call1(list, "get_Item", i);
                    }
                    catch { continue; }
                    if (!Reflect.Usable(s)) continue;

                    instances.Add(s);
                    names.Add(Reflect.Str(Reflect.Prop(Reflect.Prop(s, "currentHUDStatData"), "NameInDatabase")) ?? "");
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][ui] 读 HUDPanel.instantiatedHUDStats 异常：" + e.Message); }
        }

        




        private struct AppendResult
        {
            public bool Ok;          
            public bool Same;        
            public bool Fingerprint; 
            public int OrigLen;      
            public int KeepLen;      
            public int SegLen;       
            public int MergedLen;    
            public int BackLen;      
        }

        








        private static bool AppendToMainSlot(object tmp, string detail, out AppendResult res, string basisOverride = null)
        {
            res = new AppendResult();

            var orig = Reflect.Str(Reflect.Prop(tmp, "text")) ?? "";
            res.OrigLen = orig.Length;

            bool fingerprint;
            
            
            string basis = basisOverride ?? orig;
            var merged = _mainMerge.Merge(MergeKey(tmp), basis, detail, out fingerprint);
            res.Fingerprint = fingerprint;
            res.KeepLen = _mainMerge.LastBase == null ? 0 : _mainMerge.LastBase.Length;
            res.SegLen = merged.Length - res.KeepLen;
            res.MergedLen = merged.Length;

            if (string.Equals(merged, orig, StringComparison.Ordinal))
            {
                
                res.BackLen = orig.Length;
                res.Same = true;
                res.Ok = true;
                return true;
            }

            
            
            _writing = true;
            try
            {
                if (!Reflect.SetPropOrField(tmp, "text", merged)) return false;
            }
            finally { _writing = false; }

            var back = Reflect.Str(Reflect.Prop(tmp, "text"));
            res.BackLen = back == null ? -1 : back.Length;
            res.Same = string.Equals(merged, back, StringComparison.Ordinal);
            res.Ok = true;

            LogReadBack(SlotKeyMain,
                "主 statTooltipText（只追加，游戏原文保留 "
                + (res.KeepLen == 0 ? "无（原文是空串）" : res.KeepLen + " 字符") + "）",
                Describe(orig), merged, back);
            return true;
        }

        






        private static bool WriteBackupSlot(object tmp, string text)        {
            var before = Describe(Reflect.Str(Reflect.Prop(tmp, "text")));
            if (!Reflect.SetPropOrField(tmp, "text", text)) return false;

            var back = Reflect.Str(Reflect.Prop(tmp, "text"));
            LogReadBack(SlotKeyBackup, "备用 statTooltipModifierText（整体覆盖）", before, text, back);
            return true;
        }

        






        private static void LogInjectTargetOnce(bool mainOk, bool backupOk)
        {
            if (_injectTargetLogged) return;
            _injectTargetLogged = true;
            _log.LogInfo("[OI][ui] 明细注入目标=statTooltipText（主 · 悬停真正渲染的就是它 · 只追加不覆盖）"
                + " + statTooltipModifierText（备用 · 整体覆盖写）"
                + " ｜ 本次槽位可用性：主=" + (mainOk ? "可用" : "不可用")
                + " 备=" + (backupOk ? "可用" : "不可用"));
            
            
            
            
            
            try
            {
                _log.LogInfo("[OI][ui] 配置指纹：[Economy.Quotes] Enabled=" + EconomyConfig.QuotesEnabledOn
                    + " ｜ [Wealth] TooltipWidth=" + EconomyConfig.WealthTooltipWidthOn.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                    + (EconomyConfig.WealthTooltipWidthOn > 0f ? "（>0 ⇒ 自动宽度分支不执行）" : "（≤0 ⇒ 自动宽度生效）")
                    + " ｜ 备用槽开关=" + EconomyConfig.InGameDetailBackupSlotOn);
            }
            catch { }
        }

        







        private static void LogInjection(object stat, string detail, AppendResult main,
            bool mainWritten, bool mainSlotOk, bool backupWritten, bool backupSlotOk)
        {
            var contentChanged = detail.Length != _injectDetailLen;
            _injectDetailLen = detail.Length;

            _log.LogInfo("[OI][ui] 明细注入 #" + _writeCount
                + "：目标=statTooltipText（主）"
                + " 追加段长度=" + (mainSlotOk ? main.SegLen : -1)
                + " 回读一致=" + (mainSlotOk && mainWritten ? main.Same.ToString() : "（未写）")
                + " 目标原文长度=" + (mainSlotOk ? main.OrigLen : -1)
                + (mainSlotOk ? "（其中游戏原文 " + main.KeepLen + " 字符已保留）" : "")
                + " 合并后长度=" + (mainSlotOk ? main.MergedLen : -1)
                + (main.Fingerprint ? " 幂等：内存指纹命中（从记下的原文重拼，无标记）" : " 首次写入/游戏原文已重写")
                + (contentChanged ? " 明细正文已变" : " 明细正文与上次相同")
                + " ｜ 备用槽=" + (backupSlotOk ? (backupWritten ? "已写" : "写失败") : "不可用")
                + " ｜ stat=" + Describe(StatNameOf(stat)));
        }

        







        private static void ProbeSlotsOnce(object stat)
        {
            if (_slotLogged) return;
            try
            {
                if (stat == null) return;    
                var backup = Reflect.Prop(stat, "statTooltipModifierText");
                var main = Reflect.Prop(stat, "statTooltipText");
                ProbeSlotsOnce(stat, backup, main, Reflect.Usable(backup), Reflect.Usable(main));
            }
            catch { }
        }

        
        private static void ProbeSlotsOnce(object stat, object backup, object main, bool backupOk, bool mainOk)
        {
            if (_slotLogged) return;
            _slotLogged = true;
            try
            {
                var mainOrig = mainOk ? Reflect.Str(Reflect.Prop(main, "text")) : null;
                var backupOrig = backupOk ? Reflect.Str(Reflect.Prop(backup, "text")) : null;

                _log.LogInfo("[OI][ui] 明细槽位探明：统计=" + Describe(StatNameOf(stat))
                    + " | statTooltipText=" + (mainOk ? "找到" : "未找到/null")
                    + "【主 · 悬停真渲染】原文长度=" + (mainOrig == null ? -1 : mainOrig.Length)
                    + " 原文本=" + Describe(mainOrig)
                    + " | statTooltipModifierText=" + (backupOk ? "找到" : "未找到/null")
                    + "【备用 · 2.7.2 写了却看不见】原文长度=" + (backupOrig == null ? -1 : backupOrig.Length)
                    + " 原文本=" + Describe(backupOrig));
            }
            catch { }
        }

        


        private static void LogReadBack(string slotKey, string slot, string before, string wrote, string back)
        {
            if (!_readBackLogged.Add(slotKey)) return;
            var same = string.Equals(wrote, back, StringComparison.Ordinal);
            _log.LogInfo("[OI][ui] 明细写入回读：" + slot
                + " 原文本=" + before
                + " 写入长度=" + (wrote == null ? -1 : wrote.Length)
                + " 回读长度=" + (back == null ? -1 : back.Length)
                + " 一致=" + same);
            if (!same)
                _log.LogWarning("[OI][ui] 明细写入回读不一致 —— TMP 可能未接受该文本（槽位=" + slot + "）");
        }

        
        private static void FailOnce(ref bool flag, string name, string why)
        {
            if (flag) return;
            flag = true;
            try { Suzerain.DiagKit.Diag.Fail(name, why); } catch { }
            _log.LogWarning("[OI][ui] " + name + "：" + why);
        }

        
        







        private static void EnsureModifierVisible(object stat, string statName)
        {
            try
            {
                if (stat == null || !Reflect.Usable(stat)) return;
                var cur = Reflect.Prop(stat, "hideModifier");

                if (!_hideLogged)
                {
                    _hideLogged = true;
                    _log.LogInfo("[OI][ui] hideModifier 原值="
                        + (cur == null ? "(字段未取到)" : cur.ToString())
                        + "（目标 false）stat=" + Describe(statName));
                }

                if (cur == null) return;                      

                if (Reflect.ToBool(cur))
                {
                    if (Reflect.SetPropOrField(stat, "hideModifier", false))
                    {
                        var back = Reflect.Prop(stat, "hideModifier");
                        _log.LogInfo("[OI][ui] 预算明细区原为隐藏（hideModifier：true → "
                            + (back == null ? "?" : back.ToString()) + "）stat=" + Describe(statName));
                        if (Reflect.ToBool(back))
                            _log.LogWarning("[OI][ui] hideModifier 置 false 后回读仍为 true —— 明细可能不可见 stat=" + Describe(statName));
                    }
                    else
                        _log.LogWarning("[OI][ui] hideModifier 原为 true，但写入失败 —— 明细可能不可见 stat=" + Describe(statName));
                }
            }
            catch { }
        }

        
        






        private static bool IsWealthName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.IndexOf("PersonalWealth", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsWealthStat(object instance, object statData, string statName)
        {
            try
            {
                if (IsWealthName(statName)) return true;
                var n = Reflect.Str(Reflect.Prop(statData, "NameInDatabase"));
                if (IsWealthName(n)) return true;
            }
            catch { }
            return false;
        }

        







        private static string ComposeWealthBlocks()
        {
            try
            {
                int min = ReadIntVar("BaseGame.Sordland_HUDStat_PersonalWealth_Min", -40, 120);
                int max = ReadIntVar("BaseGame.Sordland_HUDStat_PersonalWealth_Max", -40, 120);
                int val = ReadIntVar("BaseGame.PersonalWealth", -40, 120);
                if (min == int.MinValue) min = 0;
                if (max == int.MinValue || max <= min) max = 15;
                bool valKnown = val != int.MinValue;
                if (!valKnown) val = min;

                
                
                
                var ctx = WealthProbe.BuildContext(IsTrue);
                var b = ctx.Birthplace;
                var ledger = PersonalWealthLedger.Compute(ctx, false);   

                var entries = new List<InGameDetailFormat.Entry>();
                for (int i = 0; i < ledger.Entries.Count; i++)
                {
                    var e = ledger.Entries[i];
                    entries.Add(new InGameDetailFormat.Entry(e.Label, e.Delta,
                        InGameDetailFormat.KindPerTurn, null));
                }

                string detail = "";
                if (entries.Count > 0)
                {
                    
                    
                    
                    detail = InGameDetailFormat.Compose(entries, ledger.Total, true,
                        L10n.T("于马伦宫下的冰山暗角", "The tip of the iceberg beneath Maroon Palace"),
                        null, false, InGameDetailFormat.StyleRizia);
                }

                string line = "个人财富 " + val + "（" + min + "–" + max + "）";
                
                
                
                
                string quote = EconomyConfig.WealthQuotesEnabledOn
                    ? PersonalWealthQuote.Render(val, ledger.Total, EconomyConfig.WealthMaxCapOn, PreviewTurn(), _quoteVariant)
                    : "";
                
                
                
                
                
                if (!string.IsNullOrEmpty(quote))
                {
                    
                    _lastWealthStyled = quote;
                    _lastWealthPlain = PersonalWealthQuote.TextFor(
                        PersonalWealthQuote.LevelNow(val, EconomyConfig.WealthMaxCapOn),
                        PersonalWealthQuote.TrendNow(ledger.Total), PreviewTurn(), _quoteVariant);
                }
                
                _lastWealthEffect = PersonalWealthQuote.EffectFor(PersonalWealthQuote.LevelNow(val, EconomyConfig.WealthMaxCapOn),
                    PersonalWealthQuote.TrendNow(ledger.Total));

                
                
                
                var box = new System.Text.StringBuilder();
                if (!string.IsNullOrEmpty(detail)) box.Append(detail);
                if (!string.IsNullOrEmpty(quote))
                {
                    if (box.Length > 0) box.Append("\n\n");
                    box.Append(quote);
                }
                _wealthDetailText = box.ToString();

                
                var sb = new System.Text.StringBuilder();
                if (!EconomyConfig.WealthSeparateBoxOn)
                {
                    
                    
                    
                    
                    if (!string.IsNullOrEmpty(detail)) sb.Append(detail);
                    if (!string.IsNullOrEmpty(quote))
                    {
                        if (sb.Length > 0) sb.Append("\n\n");
                        sb.Append(quote);
                    }
                }

                if (!_wealthLineLogged)
                {
                    _wealthLineLogged = true;
                    _log.LogInfo("[OI][ui][quote] 个人财富块：" + line
                        + "｜档位=" + b + "｜每回合=" + ledger.Total
                        + "｜明细条数=" + ledger.Entries.Count
                        + "｜判词=" + (string.IsNullOrEmpty(quote) ? "无" : "有"));
                }
                return sb.ToString();
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][ui][quote] 个人财富块失败：" + e.Message);
                return "";
            }
        }

        









        private static void LockWealthWidthToBudget(object tmp)
        {
            
            
            try
            {
                var rt = tmp == null ? null : Reflect.Prop(tmp, "rectTransform");
                if (rt == null) { LogWidthOnce("宽度设置跳过：tmp 无 rectTransform"); return; }

                float want = EconomyConfig.WealthTooltipWidthOn;
                if (want < 50f) want = 364.84f;

                object cur = rt;
                string chain = "";
                object target = null;
                for (int d = 0; d < 6 && cur != null; d++)
                {
                    cur = Reflect.Prop(cur, "parent");
                    if (cur == null) break;
                    var rect = Reflect.Prop(cur, "rect");
                    float w = rect == null ? 0f : Reflect.ToFloat(Reflect.Prop(rect, "width"));
                    string name = Reflect.Str(Reflect.Prop(cur, "name"));
                    chain += " [" + d + "]" + name + "=" + w.ToString("0");
                    
                    if (target == null && w > want * 1.5f) target = cur;
                }

                if (target == null)
                {
                    
                    target = Reflect.Prop(rt, "parent");
                }
                if (target == null) { LogWidthOnce("宽度设置跳过：找不到目标矩形" + chain); return; }

                var size = Reflect.Prop(target, "sizeDelta");
                if (size == null) { LogWidthOnce("宽度设置跳过：目标无 sizeDelta" + chain); return; }
                float x = Reflect.ToFloat(Reflect.Prop(size, "x"));
                float y = Reflect.ToFloat(Reflect.Prop(size, "y"));
                object sized = Activator.CreateInstance(size.GetType(), new object[] { want, y });
                bool ok = Reflect.SetPropOrField(target, "sizeDelta", sized);

                if (_wealthWidthLogs < 6)
                {
                    _wealthWidthLogs++;
                    _log.LogInfo("[OI][ui][quote] 财富宽度写 " + want.ToString("0.0")
                        + " 到 [" + Reflect.Str(Reflect.Prop(target, "name")) + "]"
                        + " 原宽=" + x.ToString("0.0") + " 高=" + y.ToString("0.0") + " 写入=" + ok
                        + "｜祖先链:" + chain);
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][ui][quote] 财富宽度设置失败：" + e.Message); }
        }

        
        private static float BudgetTooltipWidthNow()
        {
            try
            {
                var b = _budgetStat;
                if (b == null || !Reflect.Usable(b)) return 0f;
                var prt = TooltipRectOf(b);
                var size = prt == null ? null : Reflect.Prop(prt, "sizeDelta");
                float w = size == null ? 0f : Reflect.ToFloat(Reflect.Prop(size, "x"));
                return w > 1f ? w : 0f;
            }
            catch { return 0f; }
        }

        private static void LogWidthOnce(string msg)
        {
            if (_wealthWidthLogs >= 5) return;
            _wealthWidthLogs++;
            _log.LogWarning("[OI][ui][quote] " + msg);
        }

        
        private static float ComputeBudgetTooltipWidth(object fallbackStat)
        {
            try
            {
                var detailOnly = ComposeDetailCached();
                var measureOn = _mainTmp ?? Reflect.Prop(fallbackStat, "statTooltipText");
                if (measureOn == null || string.IsNullOrEmpty(detailOnly)) return 0f;
                var pref = Reflect.Call1(measureOn, "GetPreferredValues", detailOnly);
                if (pref == null) return 0f;
                float pw = Reflect.ToFloat(Reflect.Prop(pref, "x"));
                if (pw <= 0f) return 0f;
                float w = (pw + 24f) * 1.40f;   
                _baseTooltipWidth = w;
                _log.LogInfo("[OI][ui][quote] 预算宽度基准（现算）：明细首选宽=" + pw.ToString("0.0")
                    + " → " + w.ToString("0.0"));
                return w;
            }
            catch { return 0f; }
        }

        




        private static void ApplyWealthDetailBox(object stat)
        {
            try
            {
                if (!EconomyConfig.WealthSeparateBoxOn) return;
                string detail = _wealthDetailText;
                if (string.IsNullOrEmpty(detail)) return;
                var box = Reflect.Prop(stat, "statTooltipModifierText");
                if (!Reflect.Usable(box)) { LogBoxOnce("备槽不可用，跳过新框"); return; }

                var go = Reflect.Prop(box, "gameObject");
                bool before = Reflect.ToBool(Reflect.Prop(go, "activeSelf"));
                
                if (!before) Reflect.Call1(go, "SetActive", true);
                bool after = Reflect.ToBool(Reflect.Prop(go, "activeSelf"));

                
                var rt = Reflect.Prop(box, "rectTransform");
                var sz = Reflect.Prop(rt, "sizeDelta");
                float w = sz == null ? 288.59f : Reflect.ToFloat(Reflect.Prop(sz, "x"));
                float h = sz == null ? 90.64f : Reflect.ToFloat(Reflect.Prop(sz, "y"));
                int lines = detail.Split((char)10).Length;
                float wantH = Math.Max(h, 24f * lines + 16f);
                if (sz != null)
                {
                    object sized = Activator.CreateInstance(sz.GetType(), new object[] { w, wantH });
                    Reflect.SetPropOrField(rt, "sizeDelta", sized);
                }

                
                try
                {
                    Type vecType = null;
                    var rtMain = Reflect.Prop(stat, "statTooltipText");
                    var rtMainRect = rtMain == null ? null : Reflect.Prop(rtMain, "rectTransform");
                    float mainW = rtMainRect == null ? 0f : Reflect.ToFloat(Reflect.Prop(Reflect.Prop(rtMainRect, "rect"), "width"));
                    float mainH = Reflect.ToFloat(Reflect.Prop(Reflect.Prop(rtMainRect, "rect"), "height"));
                    if (mainH <= 1f) mainH = Reflect.ToFloat(Reflect.Prop(stat, "statTooltipText") == null ? null : Reflect.Prop(Reflect.Prop(stat, "statTooltipText"), "preferredHeight"));
                    if (mainW <= 1f) mainW = 288.59f;
                    if (mainH <= 1f) mainH = 30f;
                    
                    vecType = rtMainRect == null ? null : Reflect.Prop(rtMainRect, "anchorMin").GetType();
                    if (vecType != null)
                    {
                        object anchor = Activator.CreateInstance(vecType, new object[] { 0f, 1f });      
                        Reflect.SetPropOrField(rt, "anchorMin", anchor);
                        Reflect.SetPropOrField(rt, "anchorMax", anchor);
                        Reflect.SetPropOrField(rt, "pivot", anchor);
                        object pos = Activator.CreateInstance(vecType, new object[] { 0f, -(mainH + 8f) });
                        Reflect.SetPropOrField(rt, "anchoredPosition", pos);
                    }
                    if (_wealthBoxLogs <= 5)
                    {
                        _wealthBoxLogs++;
                        _log.LogInfo("[OI][ui][quote] 新框定位：mainW=" + mainW.ToString("0.0")
                            + " mainH=" + mainH.ToString("0.0")
                            + " → anchored(0," + (-(mainH + 8f)).ToString("0.0") + ")"
                            + " 现anchored=" + Reflect.Str(Reflect.Prop(rt, "anchoredPosition"))
                            + " rect=" + Reflect.Str(Reflect.Prop(rt, "rect")));
                    }
                }
                catch (Exception e2) { LogBoxOnce("新框定位失败：" + e2.Message); }
                bool wrote = Reflect.SetPropOrField(box, "text", detail);
                if (_wealthBoxLogs < 5)
                {
                    _wealthBoxLogs++;
                    _log.LogInfo("[OI][ui][quote] 财富明细新框：activeSelf " + before + "→" + after
                        + "｜写入=" + wrote + "｜长度=" + detail.Length
                        + "｜行数=" + lines + "｜sizeDelta=(" + w.ToString("0.0") + "," + wantH.ToString("0.0") + ")"
                        + "｜prefH=" + Reflect.Str(Reflect.Prop(box, "preferredHeight")));
                }
            }
            catch (Exception e) { LogBoxOnce("财富明细新框异常：" + e.Message); }
        }

        private static void LogBoxOnce(string msg)
        {
            if (_wealthBoxLogs >= 5) return;
            _wealthBoxLogs++;
            _log.LogWarning("[OI][ui][quote] " + msg);
        }

        
        private static PersonalWealthLedger.Birthplace WealthBirthplace()
        {
            try
            {
                bool poor = IsTrue("BaseGame.Prologue_Birthplace_Deyr_Poor");
                bool middle = IsTrue("BaseGame.Prologue_Birthplace_Holsord_Middle");
                bool rich = IsTrue("BaseGame.Prologue_Birthplace_Lachaven_Rich");
                int hits = (poor ? 1 : 0) + (middle ? 1 : 0) + (rich ? 1 : 0);
                if (hits != 1) return PersonalWealthLedger.Birthplace.Unknown;
                if (poor) return PersonalWealthLedger.Birthplace.Impoverished;
                if (middle) return PersonalWealthLedger.Birthplace.Middle;
                return PersonalWealthLedger.Birthplace.Wealthy;
            }
            catch { return PersonalWealthLedger.Birthplace.Unknown; }
        }

        private static bool IsBudgetStat(object instance, object statData, string statName)
        {
            try
            {
                if (instance != null && _budgetStat != null && ReferenceEquals(instance, _budgetStat)) return true;

                if (IsBudgetName(statName)) return true;

                var n = Reflect.Str(Reflect.Prop(statData, "NameInDatabase"));
                if (IsBudgetName(n)) return true;
            }
            catch { }
            return false;
        }

        



        private static bool IsBudgetName(string name)
        {
            
            
            
            return InGameDetailFormat.IsBudgetStatName(name);
        }

        



        private static string StatNameOf(object instance)
        {
            try
            {
                var data = Reflect.Prop(instance, "currentHUDStatData");
                var n = Reflect.Str(Reflect.Prop(data, "NameInDatabase"));
                if (!string.IsNullOrEmpty(n)) return n;
            }
            catch { }
            return null;
        }

        
        





        private static void ObserveOnce(object stat, object statData, string statName, string incoming)
        {
            if (_observed) return;
            _observed = true;   
            try
            {
                var hide = Reflect.Prop(stat, "hideModifier");
                var tmp = Reflect.Prop(stat, "statTooltipModifierText");
                var orig = tmp == null ? null : Reflect.Str(Reflect.Prop(tmp, "text"));
                var dataName = statData == null ? null : Reflect.Str(Reflect.Prop(statData, "NameInDatabase"));

                _log.LogInfo("[OI][ui] 明细槽位自观测（仅一次）："
                    + " stat=" + (statName ?? "(未取到)")
                    + " | HUDStatData.NameInDatabase=" + (dataName ?? "(未取到)")
                    + " | hideModifier原值=" + (hide == null ? "(字段未取到)" : hide.ToString())
                    + " | statTooltipModifierText原文本=" + Describe(orig)
                    + " | 原 result=" + Describe(incoming)
                    + " | GetTooltipModifierTextString调用次数=" + _tooltipCallCount
                    
                    
                    
                    
                    + " | ★TMP对齐=" + (tmp == null ? "(tmp未取到)" : (Reflect.Str(Reflect.Prop(tmp, "alignment")) ?? "(alignment未取到)"))
                    + " | fontSize=" + (tmp == null ? "?" : (Reflect.Str(Reflect.Prop(tmp, "fontSize")) ?? "?"))
                    + " | enableWordWrapping=" + (tmp == null ? "?" : (Reflect.Str(Reflect.Prop(tmp, "enableWordWrapping")) ?? "?"))
                    + " | richText=" + (tmp == null ? "?" : (Reflect.Str(Reflect.Prop(tmp, "richText")) ?? "?")));
            }
            catch (Exception e)
            {
                try { _log.LogWarning("[OI][ui] 自观测失败：" + e.Message); } catch { }
            }
        }

        
        private static string Describe(string s)
        {
            if (s == null) return "(null)";
            if (s.Length == 0) return "(空串)";
            var one = s.Replace("\r", "\\r").Replace("\n", "\\n");
            return "\"" + (one.Length > 120 ? one.Substring(0, 120) + "…(" + one.Length + "字符)" : one) + "\"";
        }

        
        



        private static void InstallInGameDetail(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            
            
            
            EnsurePatchBus();

            var statType = Reflect.FindType(asm, "TemplateHUDStat");
            var dataType = Reflect.FindType(asm, "HUDStatData");
            if (statType == null || dataType == null)
            {
                miss++;
                Suzerain.DiagKit.Diag.Missing("TemplateHUDStat/HUDStatData（游戏内明细）", "类型缺失，明细只能留在日志与文件桥");
                _log.LogWarning("[OI][ui] 未找到 TemplateHUDStat/HUDStatData，游戏内预算明细不可用");
                _detailMount = "无（类型缺失）";
                return;
            }

            
            MethodInfo tip = null;
            try { tip = AccessTools.Method(statType, "GetTooltipModifierTextString", new[] { dataType }); }
            catch { }

            if (tip != null)
            {
                try
                {
                    
                    
                    
                    
                    
                    BusPost(harmony, BusOwnerInGameDetail, tip, BusPrioInGameDetailResultWriter, ctx =>
                    {
                        string cur = BusResultStr(ctx);  
                        string next = cur;
                        Post_TooltipModifier(ctx.Instance, BusArg(ctx, 0), ref next);
                        if (!ReferenceEquals(next, cur)) ctx.Result = next;
                    });
                    _detailPathA = true;
                    ok++;
                    Suzerain.DiagKit.Diag.Ok("TemplateHUDStat.GetTooltipModifierTextString(HUDStatData)");
                }
                catch (Exception e)
                {
                    
                    miss++;
                    _detailPathA = false;
                    Suzerain.DiagKit.Diag.Missing("TemplateHUDStat.GetTooltipModifierTextString(HUDStatData)",
                        "Postfix 挂载失败，已回退到路径 B（直接写 statTooltipModifierText）");
                    _log.LogWarning("[OI][ui] 路径 A 挂载失败，回退路径 B：" + e.Message);
                }
            }
            else
            {
                miss++;
                _detailPathA = false;
                Suzerain.DiagKit.Diag.Missing("TemplateHUDStat.GetTooltipModifierTextString(HUDStatData)",
                    "方法或签名不符，已回退到路径 B（直接写 statTooltipModifierText）");
                _log.LogWarning("[OI][ui] 未找到 GetTooltipModifierTextString(HUDStatData)，回退路径 B");
            }

            
            try
            {
                var setupNoArg = statType.GetMethod("Setup", BindingFlags.Public | BindingFlags.Instance,
                    null, Type.EmptyTypes, null);
                if (setupNoArg != null)
                {
                    
                    BusPost(harmony, BusOwnerInGameDetail, setupNoArg, BusPrioInGameDetailObserve,
                        ctx => Post_StatSetupNoArg(ctx.Instance));
                    ok++;
                    Suzerain.DiagKit.Diag.Ok("TemplateHUDStat.Setup()");
                }
                else
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("TemplateHUDStat.Setup()", "无参 Setup 不存在，路径 B 刷新可能被覆盖");
                }
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("TemplateHUDStat.Setup()", e.Message);
            }

            
            
            
            try
            {
                var setupData = AccessTools.Method(statType, "Setup", new[] { dataType });
                if (setupData != null)
                {
                    
                    
                    BusPost(harmony, BusOwnerInGameDetail, setupData, BusPrioInGameDetailAfterStatSetup,
                        ctx => Post_StatSetupData(ctx.Instance, BusArg(ctx, 0)));
                    ok++;
                    Suzerain.DiagKit.Diag.Ok("TemplateHUDStat.Setup(HUDStatData)（明细观测）");
                }
                else
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("TemplateHUDStat.Setup(HUDStatData)（明细观测）",
                        "签名不符，无法观测统计实例捕获时机");
                }
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("TemplateHUDStat.Setup(HUDStatData)（明细观测）", e.Message);
            }

            
            try
            {
                var panelType = Reflect.FindType(asm, "HUDPanel");
                var showMethod = panelType == null
                    ? null
                    : panelType.GetMethod("Show", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                if (showMethod != null)
                {
                    
                    BusPost(harmony, BusOwnerInGameDetail, showMethod, BusPrioInGameDetailObserve,
                        ctx => Post_HudPanelShow(ctx.Instance));
                    ok++;
                    Suzerain.DiagKit.Diag.Ok("HUDPanel.Show()（预算统计兜底定位）");
                }
                else
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("HUDPanel.Show()（预算统计兜底定位）", "方法缺失，B 路径的自愈定位不可用");
                }
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("HUDPanel.Show()（预算统计兜底定位）", e.Message);
            }

            
            
            try
            {
                var loc = statType.GetMethod("SetLocalizableTexts", BindingFlags.Public | BindingFlags.Instance,
                    null, Type.EmptyTypes, null);
                if (loc != null)
                {
                    
                    BusPost(harmony, BusOwnerInGameDetail, loc, BusPrioInGameDetailObserve,
                        ctx => Post_SetLocalizableTexts(ctx.Instance));
                    ok++;
                    Suzerain.DiagKit.Diag.Ok("TemplateHUDStat.SetLocalizableTexts()（切语言后补写）");
                }
                else
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("TemplateHUDStat.SetLocalizableTexts()（切语言后补写）",
                        "方法缺失：切语言后明细可能被本地化重写掉，下次结算/刷新会补回");
                }
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("TemplateHUDStat.SetLocalizableTexts()（切语言后补写）", e.Message);
            }

            
            
            
            try
            {
                var getter = statType.GetMethod("GetStatTooltipText",
                    BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null)
                    ?? statType.GetMethod("GetStatTooltipText",
                    BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                if (getter != null)
                {
                    
                    
                    
                    
                    
                    
                    
                    BusPost(harmony, BusOwnerInGameDetail, getter, BusPrioInGameDetailResultWriter, ctx =>
                    {
                        string cur = BusResultStr(ctx);  
                        string next = cur;
                        Post_GetStatTooltipText(ctx.Instance, ref next);
                        if (!ReferenceEquals(next, cur)) ctx.Result = next;
                    });
                    
                    
                    try
                    {
                        var pi = Harmony.GetPatchInfo(getter);
                        if (pi != null)
                        {
                            foreach (var p in pi.Postfixes)
                                _log.LogDebug("[OI][ui] 同目标 Postfix：owner=" + p.owner
                                    + " priority=" + p.priority + " method=" + p.PatchMethod.Name);
                        }
                    }
                    catch { }
                    _producerHooked = true;
                    ok++;
                    Suzerain.DiagKit.Diag.Ok("TemplateHUDStat.GetStatTooltipText()（悬停渲染源 · 明细在生产者处注入）");
                }
                else
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("TemplateHUDStat.GetStatTooltipText()",
                        "方法缺失：明细只能走「写槽位」老路，仍可能被游戏的重写冲掉");
                    _log.LogWarning("[OI][ui] 未找到 GetStatTooltipText() —— 路线①-A 不可用，退回只写槽位");
                }
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("TemplateHUDStat.GetStatTooltipText()", e.Message);
            }

            
            
            try
            {
                var tmpType = FindTmpTextType();
                MethodInfo setter = null;
                if (tmpType != null)
                {
                    foreach (var m in tmpType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                    {
                        if (m.Name != "set_text") continue;
                        var ps = m.GetParameters();
                        if (ps.Length == 1 && ps[0].ParameterType == typeof(string)) { setter = m; break; }
                    }
                    if (setter == null)
                    {
                        var prop = tmpType.GetProperty("text",
                            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (prop != null) setter = prop.GetSetMethod(true);
                    }
                }

                if (setter != null)
                {
                    
                    
                    
                    BusPost(harmony, BusOwnerInGameDetail, setter, BusPrioInGameDetailObserve,
                        ctx => Post_TmpTextAssigned(ctx.Instance, BusArg(ctx, 0)));
                    _rewriteGuardHooked = true;
                    ok++;
                    Suzerain.DiagKit.Diag.Ok(setter.DeclaringType.Name + ".set_text（重写看门狗：被改回即即时补回明细）");
                }
                else
                {
                    miss++;
                    Suzerain.DiagKit.Diag.Missing("TMPro.TextMeshProUGUI.set_text（重写看门狗）",
                        tmpType == null
                            ? "未加载到 Unity.TextMeshPro —— 主槽被游戏重写后只能等下一次刷新才补回"
                            : "set_text 签名不符 —— 同上");
                    _log.LogWarning("[OI][ui] 重写看门狗不可用（TMP set_text 未挂上）—— 主槽被重写后靠下次刷新补回");
                }
            }
            catch (Exception e)
            {
                miss++;
                Suzerain.DiagKit.Diag.Fail("TMPro.TextMeshProUGUI.set_text（重写看门狗）", e.Message);
            }

            
            _detailMount = (_detailPathA ? "B+A" : "B（仅主槽）")
                + "｜生产者=" + (_producerHooked ? "开" : "未挂")
                + " 看门狗=" + (_rewriteGuardHooked ? "开" : "未挂")
                + " 形态=" + (EconomyConfig.InGameDetailStyleKind == InGameDetailFormat.StyleRizia ? "Rizia" : "Detailed");
            if (EconomyConfig.InGameDetailStyleKind == InGameDetailFormat.StyleRizia
                && EconomyConfig.InGameDetailFrameOn)
            {
                
                _log.LogInfo("[OI][ui] [Economy] InGameDetailFrame=true 在 Rizia 形态下**无效**"
                    + "（Rizia 实测无框，本形态不会画任何框线）；要文本框请把 InGameDetailStyle 设为 Detailed");
            }
            _log.LogInfo("[OI][ui] 预算明细渲染：已选路径 " + _detailMount
                + (EconomyConfig.InGameDetail != null && EconomyConfig.InGameDetail.Value ? "（开关开）" : "（开关关，不介入）"));
        }

        






        private static Type FindTmpTextType()
        {
            foreach (var n in new[] { "Unity.TextMeshPro", "UnityEngine.TextMeshPro" })
            {
                try
                {
                    var a = Assembly.Load(n);
                    var t = a == null ? null : a.GetType("TMPro.TextMeshProUGUI");
                    if (t != null) return t;
                }
                catch { }
            }
            try
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        var t = a.GetType("TMPro.TextMeshProUGUI") ?? a.GetType("TMPro.TMP_Text");
                        if (t != null) return t;
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        



        private static void Post_HudPanelShow(object __instance)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                if (__instance == null || !Reflect.Usable(__instance)) return;
                var first = _hudPanel == null;
                _hudPanel = __instance;
                if (first)
                    _log.LogInfo("[OI][ui] 已记录 HUDPanel 实例（供预算统计兜底定位）");
            }
            catch { }
        }

        





        private static void Post_SetLocalizableTexts(object __instance)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                if (__instance == null || !ReferenceEquals(__instance, _budgetStat)) return;
                
                RefreshDetailPreview("切语言/重新本地化后");
            }
            catch { }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        













        private static void Post_GetStatTooltipText(object __instance, ref string __result)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            try
            {
                if (EconomyConfig.InGameDetail == null || !EconomyConfig.InGameDetail.Value) return;
                if (!EconomyConfig.InGameDetailProducerOn) return;

                
                bool budget = __instance != null && _budgetStat != null && ReferenceEquals(__instance, _budgetStat);
                string statName = null;
                if (!budget)
                {
                    statName = StatNameOf(__instance);
                    budget = IsBudgetStat(__instance, null, statName);
                }
                
                
                if (!_wealthStatSeen && __result != null
                    && __result.Length == 49
                    && __result.StartsWith("个人财富", StringComparison.Ordinal))
                {
                    _wealthStatSeen = true;
                    _log.LogInfo("[OI][probe] 个人财富 stat 正在渲染（len=49）→ " + __result);
                }
                
                bool wealth = !budget && IsWealthStat(__instance, null, statName);
                if (!budget && !wealth) return;
                if (statName == null) statName = StatNameOf(__instance);
                AdoptBudgetStat(__instance, statName, "GetStatTooltipText");
                AdoptTooltipTmps(__instance);

                _producerCalls++;                                   
                
                if (_wealthBranchLogs < 6)
                {
                    _wealthBranchLogs++;
                    _log.LogInfo("[OI][wealth][branch] budget=" + budget + " wealth=" + wealth
                        + " stat=" + Describe(statName)
                        + " budgetStatIsSelf=" + ReferenceEquals(__instance, _budgetStat));
                }
                var text = budget ? ComposeBudgetBlocks() : ComposeWealthBlocks();
                
                
                if (budget && _budgetTextDump < 6
                    && !string.Equals(text, _budgetLastDumpText, StringComparison.Ordinal))
                {
                    _budgetTextDump++;
                    _budgetLastDumpText = text;
                    _log.LogInfo("[OI][ui][dump] 预算文本#" + _budgetTextDump + " len=" + text.Length + " >>> "
                        + text.Replace("\n", " <NL> "));
                }
                
                
                if (!budget)
                {
                    if (!string.IsNullOrEmpty(text)) ApplyDetailToStat(__instance, text);
                    if (text.Length == 0) return;
                }
                if (text.Length == 0) return;              

                var before = __result;
                if (!budget && !string.IsNullOrEmpty(before) && before.IndexOf("<size=18><i>", StringComparison.Ordinal) < 0) { _wealthBase = before; }   
                
                
                
                if (budget && !string.IsNullOrEmpty(before)
                    && before.IndexOf("<size=18><i>", StringComparison.Ordinal) < 0
                    && before.IndexOf(InGameDetailFormat.PreviewTitleZh, StringComparison.Ordinal) < 0
                    && before.IndexOf(InGameDetailFormat.PreviewTitleEn, StringComparison.Ordinal) < 0)
                {
                    _vanillaBase = before;
                }
                bool fingerprint;
                var merged = _mainMerge.Merge(MergeKey(__instance), before, text, out fingerprint);
                if (!budget && _wealthDiag < 6)
                {
                    _wealthDiag++;
                    _log.LogInfo("[OI][wealth][merge] before=" + (before == null ? -1 : before.Length)
                        + " text=" + text.Length + " merged=" + (merged == null ? -1 : merged.Length)
                        + " equalBefore=" + string.Equals(merged, before, StringComparison.Ordinal)
                        + " keyEqMain=" + ReferenceEquals(MergeKey(__instance), _mainTmp));
                }
                if (string.Equals(merged, before, StringComparison.Ordinal)) return;   
                __result = merged;

                _producerInjectCount++;
                if (!_producerLogged || _producerInjectCount % 50 == 0)
                {
                    _producerLogged = true;
                    _log.LogInfo("[OI][ui] 生产者注入 #" + _producerInjectCount
                        + "：GetStatTooltipText 返回 " + (before == null ? -1 : before.Length)
                        + " → " + merged.Length + " 字符（明细 " + text.Length + " 字符）"
                        + " 内存指纹命中=" + fingerprint
                        + " stat=" + Describe(statName));
                }
            }
            catch { }   
        }

        












        private static void Post_TmpTextAssigned(object __instance, object __0)
        {
            if (CampaignGate.BlockedFor(CampaignMode.BaseOnly)) return;
            if (__instance == null) return;
            if (QuoteAnimProbe.Enabled)
            {
                _probeSetTextCount++;
                if (_probeSetTextCount <= 5 || _probeSetTextCount % 100 == 0)
                {
                    string curProbe = Reflect.Str(Reflect.Prop(__instance, "text"));
                    QuoteAnimProbe.Line("set_text#" + _probeSetTextCount + " len="
                        + (curProbe == null ? -1 : curProbe.Length) + " hash=" + QuoteAnimProbe.Hash(curProbe)
                        + " writing=" + _writing + " active=" + _quoteAnimActive);
                }
            }
            if (!ReferenceEquals(__instance, _mainTmp)) return;      
            if (_writing) return;                                    
            if (EconomyConfig.InGameDetail == null || !EconomyConfig.InGameDetail.Value) return;
            if (!EconomyConfig.InGameDetailProducerOn) return;
            
            
            
            if (EconomyConfig.QuotesEnabledOn)
            {
                if (!_quoteTickerHooked) AdvanceQuoteAnimation(); 
                return;
            }

            bool probe = _perfProbeLeft > 0;                         
            if (probe) _perfProbeLeft--;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            _wdFires++;
            try
            {
                
                
                
                string cur = probe ? null : Reflect.Str(__0);
                if (cur == null) cur = Reflect.Str(Reflect.Prop(__instance, "text"));
                if (cur == null) return;

                
                
                string text;
                if (probe)
                {
                    long c0 = System.Diagnostics.Stopwatch.GetTimestamp();
                    text = ComposeDetail();
                    _composeTicks += System.Diagnostics.Stopwatch.GetTimestamp() - c0;
                    _composeRuns++;
                }
                else
                {
                    
                    
                    
                    
                    
                    
                    bool ownerIsBudget = _mainTmpStat == null || ReferenceEquals(_mainTmpStat, _budgetStat);
                    text = ownerIsBudget ? ComposeBudgetBlocks() : ComposeWealthBlocks();
                }
                if (text.Length == 0) return;

                
                
                
                
                if (!probe
                    && ReferenceEquals(_mainMerge.Owner, __instance)
                    && string.Equals(cur, _mainMerge.LastMerged, StringComparison.Ordinal)
                    && string.Equals(text, _lastDetailWritten, StringComparison.Ordinal))
                {
                    _wdNoop++;
                    return;
                }

                bool fingerprint;
                var merged = _mainMerge.Merge(MergeKey(__instance), cur, text, out fingerprint);
                _lastDetailWritten = text;

                
                if (string.Equals(merged, cur, StringComparison.Ordinal)) { _wdNoop++; return; }

                _writing = true;
                try
                {
                    if (!Reflect.SetPropOrField(__instance, "text", merged)) return;
                }
                finally { _writing = false; }

                var back = Reflect.Str(Reflect.Prop(__instance, "text"));
                _reassertCount++;
                _wdWrites++;
                if (!_reassertLogged || _reassertCount % 25 == 0)
                {
                    _reassertLogged = true;
                    _log.LogInfo("[OI][ui] 重写看门狗 #" + _reassertCount
                        + "：主 statTooltipText 被改成 " + cur.Length + " 字符（不含我方明细，内存指纹命中=" + fingerprint + "）"
                        + " → 即时补回 " + merged.Length + " 字符，回读一致="
                        + string.Equals(merged, back, StringComparison.Ordinal)
                        + " ｜ 原文=" + Describe(cur)
                        + " stat=" + Describe(StatNameOf(_budgetStat)));
                }
            }
            catch { }
            finally
            {
                
                long dt = System.Diagnostics.Stopwatch.GetTimestamp() - t0;
                if (probe) { _probeTicks += dt; _probeN++; } else { _fastTicks += dt; _fastN++; }

                if (probe && _perfProbeLeft == 0 && !_perfReported)
                {
                    _perfReported = true;
                    PerfLog("A/B 探针完成（同一段悬停：前 " + PerfProbeFires + " 次=旧路径，之后=新路径）");
                }
                else if (!probe && _wdFires % 200 == 0)
                {
                    PerfLog("稳态 #" + _wdFires);
                }
            }
        }

        



        private static void AdoptTooltipTmps(object stat)
        {
            try
            {
                if (stat == null || !Reflect.Usable(stat)) return;
                var main = Reflect.Prop(stat, "statTooltipText");
                if (Reflect.Usable(main)) { _mainTmp = main; _mainTmpStat = stat; }
                var backup = Reflect.Prop(stat, "statTooltipModifierText");
                if (Reflect.Usable(backup)) _backupTmp = backup;
            }
            catch { }
        }
    }
}
