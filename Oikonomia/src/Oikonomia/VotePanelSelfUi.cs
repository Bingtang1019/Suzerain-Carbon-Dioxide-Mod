using System;
using System.Collections.Generic;
using System.Globalization;
using BepInEx.Logging;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oikonomia
{
    


















    internal static class VotePanelSelfUi
    {
        private static ManualLogSource _log;
        private static int _warned;

        
        private static GameObject _canvasGo;
        private static Transform _root;
        private static TMP_FontAsset _font;
        private static string _decree;
        private static VotePanelSelfPlan.SelfUiState _state = VotePanelSelfPlan.Initial();
        





        private static int _tierSel = -1;
        


        private static int _tierHoverBg = -1;
        
        private static int _tierHoverBtn = -1;
        
        private static string _tierStateSig;
        private static int _tierStateLogs;
        
        private static string _tierGateSig;
        private static int _tierGateLogs;
        private static bool _built;
        private static bool _refreshLogged;
        private static bool _skinOk;

        
        private sealed class PartyRow
        {
            internal Image Bg;
            internal Image Bar;
            internal Image Logo;
            internal TextMeshProUGUI Name;
            internal TextMeshProUGUI Weight;
            internal Button Go;
            internal Image GoBg;
        }

        private sealed class AttRow
        {
            internal Image Bg;
            internal Image Bar;
            
            internal TextMeshProUGUI Left;
            
            internal TextMeshProUGUI Badge;
            internal Button Btn;
            



            internal Image Bloc;
            

            internal string BlocKey;
            

            internal int Cell = -1;
            
            internal bool Hover;
            





            internal readonly List<GameObject> Parts = new List<GameObject>();
        }

        private sealed class TierBlock
        {
            internal Image Bg;
            internal TextMeshProUGUI Pay;
            internal TextMeshProUGUI Gain;
            


            internal Image Icon;
            

            internal string IconKey;
            
            internal readonly List<Image> FrameThin = new List<Image>();
            
            internal readonly List<Image> FrameThick = new List<Image>();
            
            internal Image Wash;
            
            internal Image Badge;
            
            internal Image HoverWash;
            
            internal Image StampBar;
            
            internal readonly List<Image> Ticks = new List<Image>();
            internal Image ChooseBg;
            
            internal Color ChooseBgBase = Color.white;
            internal TextMeshProUGUI ChooseTxt;
            internal Button Choose;
            


            internal readonly List<GameObject> Parts = new List<GameObject>();
        }

        private sealed class BlocRow
        {
            
            internal Image Bg;
            





            internal Image Portrait;
            
            internal Image Vignette;
            
            internal readonly List<Image> Frame = new List<Image>();
            
            internal bool PortraitIsReal;
            




            internal Image Crest;
            
            internal int PortraitSource;
            
            internal Image Ring;
            





            internal Image Deal;
            
            internal TextMeshProUGUI DealTxt;
            

            internal Image DealIcon;
            
            internal readonly List<Image> DealFrame = new List<Image>();
        }

        private static readonly List<PartyRow> _parties = new List<PartyRow>();
        private static readonly List<AttRow> _attRows = new List<AttRow>();
        private static readonly List<TierBlock> _tiers = new List<TierBlock>();
        private static readonly List<BlocRow> _blocs = new List<BlocRow>();
        private static readonly List<Image> _courtDots = new List<Image>();
        
        private static readonly List<RectTransform> _courtDotRts = new List<RectTransform>();
        
        private static int[] _courtSeatBlocs = new int[0];
        

        private static int _courtHoverBloc = -1;
        




        private static int _courtDealHoverBloc = -1;
        private static readonly List<TextMeshProUGUI> _barLabels = new List<TextMeshProUGUI>();
        
        private static readonly List<TextMeshProUGUI> _barThresholdLabels = new List<TextMeshProUGUI>();
        private static readonly List<List<Image>> _barCells = new List<List<Image>>();
        private static readonly List<Color> _barFillColors = new List<Color>();
        private static readonly List<RectTransform> _barTicks = new List<RectTransform>();
        private static TextMeshProUGUI _title;
        private static TextMeshProUGUI _titleShadow;
        private static Transform _sealRoot, _sealLeft, _sealRight;
        private static VotePanelV2Plan.Box _parlBarBox, _courtBarBox;
        
        private static float _pixelScale = 1f;

        
        
        
        
        private static readonly Color CBg = VoteUiKit.Of(VotePanelV2Plan.BgDark,
            VotePanelSelfPlan.OpaquePanel ? 1f : VotePanelSelfPlan.LegacyBackdropAlpha);
        private static readonly Color CPanel = VoteUiKit.Of(VotePanelV2Plan.Panel);
        private static readonly Color CLine = VoteUiKit.Of(VotePanelV2Plan.Line);
        private static readonly Color CLineDim = VoteUiKit.Of(VotePanelV2Plan.LineDim);
        private static readonly Color CText = VoteUiKit.Of(VotePanelV2Plan.Text);
        private static readonly Color CTextDim = VoteUiKit.Of(VotePanelV2Plan.TextDim);
        private static readonly Color CGold = VoteUiKit.Of(VotePanelV2Plan.Gold);
        private static readonly Color CGoldDim = VoteUiKit.Of(VotePanelV2Plan.GoldDim);
        private static readonly Color CGreen = VoteUiKit.Of(VotePanelV2Plan.Green);
        
        
        
        
        
        
        private static readonly Color CBarTrack = VoteUiKit.Of(VotePanelV2Plan.BarTrack);
        private static readonly Color CSealText = VoteUiKit.Of(VotePanelV2Plan.SealText);
        private static readonly Color CSealBorder = VoteUiKit.Of(VotePanelV2Plan.SealBorder);
        private static readonly Color CRowBg = VoteUiKit.Rgb(19, 41, 45);
        
        private static readonly Color CPlaque = VoteUiKit.Rgb(7, 16, 18);
        private static readonly Color CRowBgAlt = VoteUiKit.Rgb(17, 36, 40);
        private static readonly Color CRowBgSel = VoteUiKit.Rgb(30, 62, 66);
        private static readonly Color CBand = VoteUiKit.Of(VotePanelV2Plan.BandBackdrop);
        private static readonly Color CGoldBg = VoteUiKit.Rgb(58, 44, 20);
        private static readonly Color CGoldBgHi = VoteUiKit.Rgb(95, 74, 30);
        




        private static readonly Color CChampagne = VoteUiKit.Of(VoteVisualPolish.TierCardFrameSelected);
        
        private static readonly Color CWash = VoteUiKit.Of(VoteVisualPolish.TierCardSelectedWash,
            VoteVisualPolish.TierCardSelectedWashAlpha);
        
        private static readonly Color CCardFrameNormal = VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder,
            VoteVisualPolish.TierCardFrameNormalAlpha);
        private static readonly Color CCardArchive = VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder,
            VoteVisualPolish.TierCardArchiveAlpha);
        private static readonly Color CCardRule = VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder,
            VoteVisualPolish.TierCardRuleAlpha);
        private static readonly Color CCardHoverWash = VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder,
            VoteVisualPolish.TierCardHoverWashAlpha);
        private static readonly Color CCardNameRule = VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder,
            VoteVisualPolish.TierCardNameRuleAlpha);
        
        private static readonly Color CCardWatermark = new Color(1f, 1f, 1f,
            VoteVisualPolish.TierCardWatermarkAlpha);
        
        private static readonly Color CCardGrain = new Color(1f, 1f, 1f,
            VoteVisualPolish.TierCardGrainColorAlpha);
        private static readonly Color CVeil = new Color(0.02f, 0.05f, 0.06f, 0.80f);
        



        private static readonly Color CRowTint = VoteUiKit.Of(VotePanelV2Plan.RowTint);
        private static readonly Color CPanelTint = VoteUiKit.Of(VotePanelV2Plan.PanelTint);

        private static readonly TextAlignmentOptions ALeft = TextAlignmentOptions.Left;
        private static readonly TextAlignmentOptions ACenter = TextAlignmentOptions.Center;
        

        
        
        
        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _warned = 0;
            _built = false;
            _canvasGo = null;
            _root = null;
            _font = null;
            _decree = null;
            _state = VotePanelSelfPlan.Initial();
            _tierSel = -1;
            _chiefLast = -1;       
            _tierHoverBg = -1;
            _tierHoverBtn = -1;
            _courtHoverBloc = -1;
            _courtDealHoverBloc = -1;
            _courtSeatBlocs = new int[0];
            _refreshLogged = false;
            _factionLogged = false;
            _thresholdLogged = false;
            
            
            _hoverTipRt = null;
            _hoverTipBg = null;
            _hoverTipText = null;
            _hoverTipShown = 0;
            _flagImg = null;
            _flagGo = null;
            try { VoteSeed.Install(log); } catch { }
            try { VoteCourt.Install(log); } catch { }
            try { VoteGate.Install(log); } catch { }
            
            try { VoteAttitudeFeed.Install(log); } catch { }
            
            
            try { VoteGateCore.Install(log); } catch { }
        }

        
        internal static bool IsOpen
        {
            get
            {
                try { return _canvasGo != null && _canvasGo.activeSelf; }
                catch { return false; }
            }
        }

        
        internal static bool Show(string decreeName)
        {
            try
            {
                if (string.IsNullOrEmpty(decreeName)) { Warn("Show: 法令名为空 ⇒ 不显示"); return false; }
                
                if (!string.Equals(_decree, decreeName, StringComparison.Ordinal))
                {
                    _state = VotePanelSelfPlan.Initial();
                    _tierSel = -1;   
                    ResetTierHover();   
                }
                _decree = decreeName;
                if (!EnsureBuilt()) return false;
                try { if (_canvasGo != null && !_canvasGo.activeSelf) _canvasGo.SetActive(true); }
                catch { }
                
                
                
                try { ApplyBanner(_bannerOpenSerial++); } catch { }
                
                
                try { VoteSeed.EnsureSeeded(decreeName); } catch { }
                Refresh();
                return IsOpen;
            }
            catch (Exception e)
            {
                Warn("Show 异常（已吞）: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        
        internal static void Hide()
        {
            try
            {
                
                ResetBarHover();
                ResetTierHover();
                if (_canvasGo != null && _canvasGo.activeSelf) _canvasGo.SetActive(false);
            }
            catch (Exception e) { Warn("Hide 异常: " + e.Message); }
        }

        private static void Warn(string msg)
        {
            try
            {
                if (_warned++ < 30 && _log != null) _log.LogWarning("[OI][voteui] " + msg);
            }
            catch { }
        }

        
        
        
        private static bool EnsureBuilt()
        {
            if (_built && _root != null) return true;
            try
            {
                _font = ResolveFont();
                
                try { VoteHoverFx.Clear(); } catch { }

                Canvas canvas; CanvasScaler scaler;
                _canvasGo = VoteUiKit.CreateCanvas(VotePanelSelfPlan.CanvasNodeName,
                    VotePanelSelfPlan.CanvasSortingOrder, out canvas, out scaler);
                if (_canvasGo == null) { Warn("EnsureBuilt：Canvas 没造出来 ⇒ 自建面板不可用"); return false; }

                _root = VoteUiKit.Stretch(VotePanelSelfPlan.RootNodeName, _canvasGo.transform);
                if (_root == null) { Warn("EnsureBuilt：根节点没造出来"); return false; }

                
                
                try
                {
                    _skinOk = VoteVanillaSkin.Harvest(VotePanel.VanillaCloneRoot(), VotePanel.VanillaPanelObject());
                }
                catch (Exception se)
                {
                    Warn("抓原版素材异常（已吞）: " + se.GetType().Name + " " + se.Message);
                }

                BuildBackground();
                BuildTop();
                BuildLeft();
                BuildMiddle();
                BuildRight();
                
                BuildFrame();
                BuildSeal();
                
                BuildHoverTip();

                _built = true;
                _log.LogInfo("[OI][voteui] 自建表决面板已建｜Canvas=" + VotePanelSelfPlan.CanvasNodeName
                    + "(" + (canvas != null ? canvas.renderMode.ToString() : "无Canvas") + " order="
                    + VotePanelSelfPlan.CanvasSortingOrder + ")"
                    + " 根=在位 参考分辨率=" + VotePanelSelfPlan.CanvasW + "x" + VotePanelSelfPlan.CanvasH
                    + " 党团行=" + _parties.Count + " 态度行=" + _attRows.Count
                    + " 三档块=" + _tiers.Count + " 法院点=" + _courtDots.Count
                    + " 法院仓行=" + _blocs.Count
                    + " 字体=" + (_font != null ? _font.name : "✘ 未取到")
                    + " 贴图=" + VoteArt.LoadedCount()
                    + " 原版素材=" + (_skinOk
                        ? ("已穿 " + VoteVanillaSkin.OkCount() + "/" + VoteVanillaSkin.SlotCount())
                        : "✘ 未取到（退回平涂色）")
                    + " 标题字="
                    + (VoteVanillaSkin.TitleFont != null ? VoteVanillaSkin.TitleFont.name : "同主字体"));
                _log.LogInfo("[OI][voteui][beauty] 美化参数｜标题=" + VoteVisualPolish.TitleFontSize.ToString("0.#", CultureInfo.InvariantCulture)
                    + " 栏头=" + VoteVisualPolish.HeaderFontSize.ToString("0.#", CultureInfo.InvariantCulture)
                    + " 行tint=(" + VotePanelV2Plan.RowTint.R.ToString("0.00", CultureInfo.InvariantCulture) + ","
                    + VotePanelV2Plan.RowTint.G.ToString("0.00", CultureInfo.InvariantCulture) + ","
                    + VotePanelV2Plan.RowTint.B.ToString("0.00", CultureInfo.InvariantCulture) + ")"
                    + " 面板tint=(" + VotePanelV2Plan.PanelTint.R.ToString("0.00", CultureInfo.InvariantCulture) + ","
                    + VotePanelV2Plan.PanelTint.G.ToString("0.00", CultureInfo.InvariantCulture) + ","
                    + VotePanelV2Plan.PanelTint.B.ToString("0.00", CultureInfo.InvariantCulture) + ")"
                    + " 红底=" + VoteVisualPolish.HeaderBackdropH.ToString("0.#", CultureInfo.InvariantCulture)
                    + " 面板双框=" + VoteVisualPolish.PanelBorderThickness.ToString("0.#", CultureInfo.InvariantCulture)
                    + "/" + VoteVisualPolish.PanelInnerInset.ToString("0.#", CultureInfo.InvariantCulture)
                    + " 外框内线=" + VoteVisualPolish.FrameInnerInset.ToString("0.#", CultureInfo.InvariantCulture)
                    + " 金角=" + VoteVisualPolish.FrameCornerLen.ToString("0.#", CultureInfo.InvariantCulture)
                    + " 封条牌=" + VoteVisualPolish.SealPlateH.ToString("0.#", CultureInfo.InvariantCulture)
                    + "/" + VoteVisualPolish.SealTextFontSize.ToString("0.#", CultureInfo.InvariantCulture)
                    + "/" + VoteVisualPolish.SealPlateBorderW.ToString("0.#", CultureInfo.InvariantCulture));
                
                
                {
                    VotePanelV2Plan.Box b0 = VotePanelSelfPlan.TierBlock(0);
                    VotePanelV2Plan.Box cb0 = VotePanelSelfPlan.TierChooseButton(0);
                    VotePanelV2Plan.Box fr0 = VotePanelSelfPlan.TierCardFrameBox(0);
                    VotePanelV2Plan.Box cc0 = VotePanelSelfPlan.CourtCell(0);
                    VotePanelV2Plan.Box cn0 = VotePanelSelfPlan.CourtCellCrest(0);     
                    _log.LogInfo("[OI][voteui][compact] 紧凑简报卡｜卡="
                        + b0.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                        + b0.H.ToString("0.#", CultureInfo.InvariantCulture) + " y="
                        + b0.Y1.ToString("0.#", CultureInfo.InvariantCulture) + ".."
                        + b0.Y2.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 操作键=" + cb0.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                        + cb0.H.ToString("0.#", CultureInfo.InvariantCulture) + "(贴底−"
                        + VotePanelSelfPlan.TierChooseBottomInset.ToString("0.#", CultureInfo.InvariantCulture) + ")"
                        + " 细金内框=" + fr0.X1.ToString("0.#", CultureInfo.InvariantCulture) + ".."
                        + fr0.X2.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 线宽=" + VoteVisualPolish.TierCardFrameW.ToString("0.#", CultureInfo.InvariantCulture)
                        + "px/选中" + VoteVisualPolish.TierCardFrameSelW.ToString("0.#", CultureInfo.InvariantCulture)
                        + "px 香槟金=(" + VoteVisualPolish.TierCardFrameSelected.R.ToString("0.000", CultureInfo.InvariantCulture)
                        + "," + VoteVisualPolish.TierCardFrameSelected.G.ToString("0.000", CultureInfo.InvariantCulture)
                        + "," + VoteVisualPolish.TierCardFrameSelected.B.ToString("0.000", CultureInfo.InvariantCulture)
                        + ") 底纹α=" + VoteVisualPolish.TierCardSelectedWashAlpha.ToString("0.##", CultureInfo.InvariantCulture)
                        + "｜头行=图标" + VotePanelSelfPlan.TierIconSide.ToString("0.#", CultureInfo.InvariantCulture)
                        + "(左+" + VotePanelSelfPlan.TierIconLeftOffset.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 中心y=+" + VotePanelSelfPlan.TierTickCyOffset.ToString("0.#", CultureInfo.InvariantCulture)
                        + ")+刻线" + VotePanelSelfPlan.TierTickCount + "条(起点+"
                        + VotePanelSelfPlan.TierTickStart.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 缝" + (VotePanelSelfPlan.TierTickStart - (VotePanelSelfPlan.TierIconLeftOffset
                            + VotePanelSelfPlan.TierIconSide)).ToString("0.#", CultureInfo.InvariantCulture) + ")"
                        + " 短标签=" + (VotePanelSelfPlan.TierHeadLabelOn ? "开" : "**已停用(2.17.69 删 `耗 X · 态度 +Y`)**")
                        + "｜法院 2×2 格=" + cc0.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                        + cc0.H.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 徽记=" + cn0.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                        + cn0.H.ToString("0.#", CultureInfo.InvariantCulture)
                        + "（**格内不写派系名/票数** —— 2.17.70 删）"
                        + " 徽记盒=" + cn0.X1.ToString("0.#", CultureInfo.InvariantCulture) + "," 
                        + cn0.Y1.ToString("0.#", CultureInfo.InvariantCulture)
                        + "｜首席金环 盒=" + VotePanelSelfPlan.CourtChiefRingSide.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 第" + VotePanelSelfPlan.ChiefJusticeDotIndex + "席 标尺 y="
                        + VotePanelSelfPlan.CourtRulerY.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 刻度=" + VotePanelSelfPlan.CourtRulerTickCount() + "根 门槛第"
                        + VotePanelSelfPlan.CourtRulerThresholdTick() + "根"
                        + "｜底部键=\"" + VotePanelSelfPlan.FinishText + "\""
                        + "｜外框=不画(0 个节点)");
                    
                    _log.LogInfo("[OI][voteui][tierface] 卡面（2.17.79）｜"
                        + "内嵌档案框=外框内再缩" + VotePanelSelfPlan.TierCardArchiveInset.ToString("0.#", CultureInfo.InvariantCulture)
                        + "px·1px·α" + VoteVisualPolish.TierCardArchiveAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + "·四角L " + VotePanelSelfPlan.TierCardArchiveCornerLen.ToString("0.#", CultureInfo.InvariantCulture) + "px"
                        + "｜分隔带=1px@" + (VotePanelSelfPlan.TierHeadRuleY).ToString("0.#", CultureInfo.InvariantCulture)
                        + "/" + (VotePanelSelfPlan.TierChooseButton(0).Y1 - VotePanelSelfPlan.TierFootRuleGap - VotePanelSelfPlan.TierBlock(0).Y1).ToString("0.#", CultureInfo.InvariantCulture)
                        + " α" + VoteVisualPolish.TierCardRuleAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + "｜渐变=墨绿α" + VoteVisualPolish.TierCardGradTopAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + "→炭黑α" + VoteVisualPolish.TierCardGradBottomAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + "（程序化 2×64 · 卡内缩 " + VotePanelSelfPlan.TierCardFaceInset.ToString("0.#", CultureInfo.InvariantCulture) + "）"
                        + "｜水印=vote_wm_person/deal/cash（512² · 标题带 × "
                        + VotePanelSelfPlan.TierCardWatermarkScale.ToString("0.00", CultureInfo.InvariantCulture)
                        + " = " + VotePanelSelfPlan.TierCardWatermarkBox(0).W.ToString("0.##", CultureInfo.InvariantCulture)
                        + "×" + VotePanelSelfPlan.TierCardWatermarkBox(0).H.ToString("0.##", CultureInfo.InvariantCulture)
                        + " · 居中 · 白×α"
                        + VoteVisualPolish.TierCardWatermarkAlpha.ToString("0.00", CultureInfo.InvariantCulture) + " 不乘色）"
                        + "｜颗粒=vote_grain（Tiled · 白×α" + VoteVisualPolish.TierCardGrainColorAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + " ×195/255 = " + VoteVisualPolish.TierCardGrainEffectiveMax.ToString("0.0000", CultureInfo.InvariantCulture) + "）"
                        + "｜三态=常态框α" + VoteVisualPolish.TierCardFrameNormalAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + " / 悬停提亮α1.0 + 底晕α" + VoteVisualPolish.TierCardHoverWashAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + " / 选中 2px框 + 底纹α" + VoteVisualPolish.TierCardSelectedWashAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + " + 底金条" + VotePanelSelfPlan.TierCardStampBarH.ToString("0.#", CultureInfo.InvariantCulture) + "px"
                        + "｜卡名=字号" + VoteVisualPolish.TierPayFontSize.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 字距" + VotePanelSelfPlan.TierPayLetterSpacing.ToString("0.#", CultureInfo.InvariantCulture)
                        + " 短横线" + VotePanelSelfPlan.TierCardNameRuleW.ToString("0.#", CultureInfo.InvariantCulture)
                        + "px α" + VoteVisualPolish.TierCardNameRuleAlpha.ToString("0.00", CultureInfo.InvariantCulture)
                        + "｜色=字/框/线均 #F6E09C（色常量未改）");
                    
                    {
                        VotePanelV2Plan.Box bn = VoteArtPlan.BannerBox();
                        VotePanelV2Plan.Box fb2 = VoteArtPlan.FabricBox();
                        _log.LogInfo("[OI][voteui][newart] 新素材接入｜图标 按格取（选中格="
                            + VoteArtPlan.NewArtCell + " ⇒ " + string.Join("/", VoteArtPlan.NewArtKeys)
                            + "；其它格/未选中 ⇒ " + string.Join("/", VoteArtPlan.DefaultKeys)
                            + "）· 新三张=金线稿(不染金) 旧三张=白剪影(CGold)"
                            + "｜横幅=" + bn.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                            + bn.H.ToString("0.#", CultureInfo.InvariantCulture)
                            + " y=" + bn.Y1.ToString("0.#", CultureInfo.InvariantCulture) + ".."
                            + bn.Y2.ToString("0.#", CultureInfo.InvariantCulture)
                            + "(卡上那条空带·α1.0 自带深底·跟三档块同显隐)"
                            + "｜底纹=Tiled 周期" + VoteArtPlan.FabricTile.ToString("0.#", CultureInfo.InvariantCulture)
                            + " 盒=" + fb2.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                            + fb2.H.ToString("0.#", CultureInfo.InvariantCulture)
                            + " α=" + VoteArtPlan.FabricAlpha.ToString("0.##", CultureInfo.InvariantCulture));
                    }
                    
                    {
                        VotePanelV2Plan.Box bx = VoteBlocArtPlan.IconBox(0);
                        VotePanelV2Plan.Box c0 = VotePanelSelfPlan.AttitudeRow(0);
                        _log.LogInfo("[OI][voteui][blocart] 子派系徽记｜"
                            + VoteBlocArtPlan.CellCount + " 张 vote_bloc_*.png（64×64 · 浅金实色 RGB≈247,224,156 ⇒"
                            + " Image.color 走**白**，不 CGold 染）｜挂**中栏 4 个派系行**（名字行左侧）"
                            + " 盒=" + bx.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                            + bx.H.ToString("0.#", CultureInfo.InvariantCulture)
                            + " 左+" + VoteBlocArtPlan.IconLeftInset.ToString("0.#", CultureInfo.InvariantCulture)
                            + " 距行左缘=" + (bx.X1 - c0.X1).ToString("0.#", CultureInfo.InvariantCulture)
                            + " 离最坏名字文本=" + (VoteBlocArtPlan.NameTextLeftWorst(0) - bx.X2)
                                .ToString("0.#", CultureInfo.InvariantCulture) + "px"
                            + "｜亮度 常态/悬停/选中="
                            + VoteBlocArtPlan.NormalBrightness.ToString("0.##", CultureInfo.InvariantCulture) + "/"
                            + VoteBlocArtPlan.HoverBrightness.ToString("0.##", CultureInfo.InvariantCulture) + "/"
                            + VoteBlocArtPlan.SelBrightness.ToString("0.##", CultureInfo.InvariantCulture)
                            + "（白乘子）｜键="
                            + string.Join(",", new string[]
                            {
                                VoteBlocArtPlan.BlocKey(0), VoteBlocArtPlan.BlocKey(1),
                                VoteBlocArtPlan.BlocKey(2), VoteBlocArtPlan.BlocKey(3),
                                VoteBlocArtPlan.BlocKey(4), VoteBlocArtPlan.BlocKey(5),
                                VoteBlocArtPlan.BlocKey(6), VoteBlocArtPlan.BlocKey(7),
                                VoteBlocArtPlan.BlocKey(8), VoteBlocArtPlan.BlocKey(9),
                                VoteBlocArtPlan.BlocKey(10)
                            }));
                    }
                    
                    
                    
                    {
                        VotePanelV2Plan.Box por = VotePanelSelfPlan.CourtCellPortrait(0);
                        VotePanelV2Plan.Box cr = VotePanelSelfPlan.CourtCellCrest(0);
                        VotePanelV2Plan.Box gf = VotePanelSelfPlan.CourtGridFrame();
                        _log.LogInfo("[OI][voteui][courtart] 第二轮素材 15 张｜"
                            + "① 法院 4 仓肖像层 **三级回退**（useCourtPortraits="
                            + VoteArt2Plan.UseCourtPortraits + "）：① 运行时按名字问游戏要 "
                            + string.Join("/", VotePortraitPlan.AssetTokens) + "（" + VotePortraitPlan.CandidateCount
                            + " 条候选/仓）② 嵌入原版 vote_court_portrait_{0..3}.png ③ 4 张单色法院符号 "
                            + "vote_court_{hard,opp,mid,reform}.png（浅金实色 ⇒ 色走**白**）"
                            + "｜2×2 网格=" + gf.X1.ToString("0.#", CultureInfo.InvariantCulture) + ".."
                            + gf.X2.ToString("0.#", CultureInfo.InvariantCulture) + " y "
                            + gf.Y1.ToString("0.#", CultureInfo.InvariantCulture) + ".."
                            + gf.Y2.ToString("0.#", CultureInfo.InvariantCulture)
                            + "（外框底 = 三栏底线 " + VotePanelSelfPlan.ColumnBottomLineY.ToString("0.##", CultureInfo.InvariantCulture) + "）"
                            + " 格=" + VotePanelSelfPlan.CourtCellW.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                            + VotePanelSelfPlan.CourtCellH.ToString("0.##", CultureInfo.InvariantCulture)
                            + " 缝=" + VotePanelSelfPlan.CourtGridGapX.ToString("0.#", CultureInfo.InvariantCulture) + "/"
                            + VotePanelSelfPlan.CourtGridGapY.ToString("0.#", CultureInfo.InvariantCulture)
                            + "｜肖像盒=" + por.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                            + por.H.ToString("0.##", CultureInfo.InvariantCulture)
                            + "（等比 500:580 · 格内竖直居中）"
                            + " 金框=" + VoteArt2Plan.CourtPortraitFrameW.ToString("0.#", CultureInfo.InvariantCulture) + "px"
                            + " 冷青暗调=(" + VoteArt2Plan.CourtPortraitTintR.ToString("0.##", CultureInfo.InvariantCulture) + ","
                            + VoteArt2Plan.CourtPortraitTintG.ToString("0.##", CultureInfo.InvariantCulture) + ","
                            + VoteArt2Plan.CourtPortraitTintB.ToString("0.##", CultureInfo.InvariantCulture)
                            + ") 暗角α=" + VoteArt2Plan.CourtPortraitVignetteAlpha.ToString("0.##", CultureInfo.InvariantCulture)
                            + "（**只作用于真立绘**：运行时/嵌入原版；符号走白、不压暗）"
                            + "｜**格内不写派系名/票数**（2.17.70 删）· 左**上角徽记**="
                            + cr.W.ToString("0.#", CultureInfo.InvariantCulture) + "×"
                            + cr.H.ToString("0.#", CultureInfo.InvariantCulture)
                            + " 内缩=" + VotePanelSelfPlan.CourtCrestInset.ToString("0.#", CultureInfo.InvariantCulture)
                            + "（" + VoteArt2Plan.CourtIconRes(0) + " 等 4 张 · 色走白）"
                            + "｜② 首席徽记 " + VoteArt2Plan.ChiefRes()
                            + "（128×128 自带环）盒=" + VotePanelSelfPlan.CourtChiefRingSide.ToString("0.#", CultureInfo.InvariantCulture)
                            + "×" + VotePanelSelfPlan.CourtChiefRingSide.ToString("0.#", CultureInfo.InvariantCulture)
                            + " 原版金环叠=" + VoteArt2Plan.ChiefStacksOldRing
                            + "｜③ 横幅池 " + VoteArt2Plan.BannerCount + " 张 ["
                            + string.Join("/", VoteArt2Plan.BannerRes) + "] 轮换=每开一次面板前进一张"
                            + "（第1次=0 飞艇 · 第2次=1 电视台）｜④ USP 三格三档 9 张 键="
                            + string.Join(",", VoteArt2Plan.UspTierKey(0, 0), VoteArt2Plan.UspTierKey(0, 1),
                                VoteArt2Plan.UspTierKey(0, 2), VoteArt2Plan.UspTierKey(1, 0),
                                VoteArt2Plan.UspTierKey(1, 1), VoteArt2Plan.UspTierKey(1, 2),
                                VoteArt2Plan.UspTierKey(2, 0), VoteArt2Plan.UspTierKey(2, 1),
                                VoteArt2Plan.UspTierKey(2, 2))
                            + "（格 3 仍 medal/mic/safe）");
                    }
                    
                    {
                        _log.LogInfo("[OI][voteui][tierart] 三档图标补完｜全 11 格 × 3 档 = "
                            + (VoteArtPlan.CellCount * VoteArtPlan.SlotCount) + " 个键齐"
                            + "（**一张表** `VoteArtPlan.CellTierKeys` · 行 = VoteUiData.Cells 下标 · 列 = 档 1/2/4）"
                            + "｜格 0/1/2 = usp_*（2.17.67 保住）· 格 3 = medal/mic/safe（2.17.65 保住）"
                            + "｜**格 4..10（NFP-C/NFP-R/PFJP-C/PFJP-M/PFJP-U/PFJP-R/IND）本轮 21 张 = "
                            + string.Join(",", new string[]
                            {
                                VoteArtPlan.TierKey(4, 0), VoteArtPlan.TierKey(4, 1), VoteArtPlan.TierKey(4, 2),
                                VoteArtPlan.TierKey(5, 0), VoteArtPlan.TierKey(5, 1), VoteArtPlan.TierKey(5, 2),
                                VoteArtPlan.TierKey(6, 0), VoteArtPlan.TierKey(6, 1), VoteArtPlan.TierKey(6, 2),
                                VoteArtPlan.TierKey(7, 0), VoteArtPlan.TierKey(7, 1), VoteArtPlan.TierKey(7, 2),
                                VoteArtPlan.TierKey(8, 0), VoteArtPlan.TierKey(8, 1), VoteArtPlan.TierKey(8, 2),
                                VoteArtPlan.TierKey(9, 0), VoteArtPlan.TierKey(9, 1), VoteArtPlan.TierKey(9, 2),
                                VoteArtPlan.TierKey(10, 0), VoteArtPlan.TierKey(10, 1), VoteArtPlan.TierKey(10, 2),
                            })
                            + "｜资源名 = \"vote_tier_\"+键+\".png\"（派生 · 查表命中才算）"
                            + "｜21 张**浅金实色**（RGB≈247,223,154）⇒ IsSelfColored 真 ⇒ Image.color 走**白**、不 CGold 染"
                            + "｜未选中派系 / 越界格 ⇒ 既有 person/deal/cash");
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                Warn("EnsureBuilt 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        



        private static TMP_FontAsset ResolveFont()
        {
            try
            {
                var f = TMP_Settings.defaultFontAsset;
                if (f != null) return f;
                Warn("TMP_Settings.defaultFontAsset 为空 ⇒ 改从原版 TMP 组件抓字体");
            }
            catch (Exception e) { Warn("读 TMP_Settings.defaultFontAsset 失败：" + e.Message); }
            try
            {
                object src = VotePanel.FontSource();
                var fa = src == null ? null : Reflect.Prop(src, "font") as TMP_FontAsset;
                if (fa != null)
                {
                    _log.LogInfo("[OI][voteui] 字体取自原版 TMP 组件：" + fa.name);
                    return fa;
                }
            }
            catch (Exception e2) { Warn("从原版 TMP 抓字体失败：" + e2.Message); }
            Warn("✘ 中文字体一个都没拿到 —— 面板文字会不显示（见报告「未确定」）");
            return null;
        }

        
        







        private static RectTransform RectOf(Transform parent, string name, VotePanelV2Plan.Box b)
        {
            return VoteUiKit.AnchorRect(name, parent, b, VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH);
        }

        private static Image Block(Transform parent, string name, VotePanelV2Plan.Box b, Color c,
            bool raycast = false, Sprite sprite = null, bool preserveAspect = false)
        {
            var rt = RectOf(parent, name, b);
            if (rt == null) return null;
            return VoteUiKit.Img(rt, c, sprite, preserveAspect, raycast);
        }

        





        private static Image ArtBlock(Transform parent, string name, VotePanelV2Plan.Box b,
            VoteVanillaSkin.Slot slot, Color fallback, bool raycast = false, float tint = 1f,
            Color? multiply = null)
        {
            var rt = RectOf(parent, name, b);
            if (rt == null) return null;
            if (slot != null && slot.Ok)
            {
                Color c = Solid(Mul(slot.Color, tint));
                
                if (multiply.HasValue) c = Mul(c, multiply.Value);
                return VoteUiKit.Img(rt, c, slot.Sprite, false, raycast, true);
            }
            return VoteUiKit.Img(rt, fallback, null, false, raycast);
        }

        





        private static Color Solid(Color c)
        {
            bool opq = VotePanelSelfPlan.OpaquePanel;
            return opq ? VoteVanillaSkin.Opaque(c) : c;
        }

        
        private static Color Mul(Color c, float k)
        {
            return new Color(c.r * k, c.g * k, c.b * k, c.a);
        }

        
        private static Color Mul(Color c, Color k)
        {
            return new Color(c.r * k.r, c.g * k.g, c.b * k.b, c.a * k.a);
        }

        
        private static Color Tint(VoteVanillaSkin.Slot slot, float k, Color fallback)
        {
            if (slot != null && slot.Ok) return Solid(Mul(Mul(slot.Color, k), CRowTint));
            return fallback;
        }

        
        private static void HLine(Transform parent, string name, float x1, float x2, float y,
            float thick, Color c)
        {
            if (x2 <= x1) return;
            Block(parent, name, new VotePanelV2Plan.Box(x1, y, x2, y + thick), c);
        }

        private static void VLine(Transform parent, string name, float x, float y1, float y2,
            float thick, Color c)
        {
            if (y2 <= y1) return;
            Block(parent, name, new VotePanelV2Plan.Box(x, y1, x + thick, y2), c);
        }

        




        private static List<Image> FrameLines(string name, VotePanelV2Plan.Box b, float thick, Color c)
        {
            var l = new List<Image>(4);
            if (thick <= 0f) return l;
            l.Add(Block(_root, name + " Top", new VotePanelV2Plan.Box(b.X1, b.Y1, b.X2, b.Y1 + thick), c));
            l.Add(Block(_root, name + " Bottom", new VotePanelV2Plan.Box(b.X1, b.Y2 - thick, b.X2, b.Y2), c));
            l.Add(Block(_root, name + " Left", new VotePanelV2Plan.Box(b.X1, b.Y1, b.X1 + thick, b.Y2), c));
            l.Add(Block(_root, name + " Right", new VotePanelV2Plan.Box(b.X2 - thick, b.Y1, b.X2, b.Y2), c));
            return l;
        }

        
        private static void Diamond(Transform parent, string name, float cx, float cy,
            float size, Color c)
        {
            var rt = RectOf(parent, name, new VotePanelV2Plan.Box(cx - size, cy - size,
                cx + size, cy + size));
            if (rt == null) return;
            VoteUiKit.Img(rt, c);
            VoteUiKit.RotateZ(rt, 45f);
        }

        




        private static void PanelFrame(string name, VotePanelV2Plan.Box b)
        {
            PanelFrame(name, b, CLine, CLineDim, VoteVisualPolish.PanelBorderThickness);
        }

        






        private static void PanelFrame(string name, VotePanelV2Plan.Box b, Color line, Color lineDim,
            float thickness)
        {
            bool on = VoteVisualPolish.PanelDoubleBorder;
            if (!on) return;
            float t = thickness;
            float i = VoteVisualPolish.PanelInnerInset;
            HLine(_root, name + " Border Top", b.X1, b.X2, b.Y1, t, line);
            HLine(_root, name + " Border Bottom", b.X1, b.X2, b.Y2 - t, t, line);
            VLine(_root, name + " Border Left", b.X1, b.Y1, b.Y2, t, line);
            VLine(_root, name + " Border Right", b.X2 - t, b.Y1, b.Y2, t, line);
            HLine(_root, name + " Inner Top", b.X1 + i, b.X2 - i, b.Y1 + i, 1f, lineDim);
            HLine(_root, name + " Inner Bottom", b.X1 + i, b.X2 - i, b.Y2 - i - 1f, 1f, lineDim);
            VLine(_root, name + " Inner Left", b.X1 + i, b.Y1 + i, b.Y2 - i, 1f, lineDim);
            VLine(_root, name + " Inner Right", b.X2 - i - 1f, b.Y1 + i, b.Y2 - i, 1f, lineDim);
        }

        
        private static void GoldCorners(string name, VotePanelV2Plan.Box b, float len, float thick,
            Color c)
        {
            if (len <= 0f || thick <= 0f) return;
            HLine(_root, name + " TL H", b.X1, b.X1 + len, b.Y1, thick, c);
            VLine(_root, name + " TL V", b.X1, b.Y1, b.Y1 + len, thick, c);
            HLine(_root, name + " TR H", b.X2 - len, b.X2, b.Y1, thick, c);
            VLine(_root, name + " TR V", b.X2 - thick, b.Y1, b.Y1 + len, thick, c);
            HLine(_root, name + " BL H", b.X1, b.X1 + len, b.Y2 - thick, thick, c);
            VLine(_root, name + " BL V", b.X1, b.Y2 - len, b.Y2, thick, c);
            HLine(_root, name + " BR H", b.X2 - len, b.X2, b.Y2 - thick, thick, c);
            VLine(_root, name + " BR V", b.X2 - thick, b.Y2 - len, b.Y2, thick, c);
        }

        




        private static void HeaderRule(string tag, VotePanelV2Plan.Box panel, VotePanelV2Plan.Box header,
            string label)
        {
            bool on = VoteVisualPolish.HeaderRules;
            if (!on) return;
            float y = header.Y2 - VoteVisualPolish.HeaderRuleDrop;
            float x1 = header.X1;
            float x2 = panel.X2 - 18f;
            
            
            
            
            float gl = string.IsNullOrEmpty(label)
                ? VoteVisualPolish.HeaderRuleGoldLen
                : label.Length * VoteVisualPolish.HeaderFontSize * VoteVisualPolish.HeaderRuleCharW;
            gl = Math.Min(gl, Math.Max(40f, x2 - x1 - 30f));
            HLine(_root, "OI VP " + tag + " Header Rule Gold", x1, x1 + gl, y, 2f, CGold);
            float dx = x1 + gl + 10f;
            Diamond(_root, "OI VP " + tag + " Header Rule Diamond", dx, y + 1f, 4.5f, CGold);
            HLine(_root, "OI VP " + tag + " Header Rule Dim", dx + 10f, x2, y, 1f, CLineDim);
        }

        private static TextMeshProUGUI Label(Transform parent, string name, VotePanelV2Plan.Box b,
            string text, float size, Color c, TextAlignmentOptions align, TMP_FontAsset font = null)
        {
            var rt = RectOf(parent, name, b);
            if (rt == null) return null;
            return VoteUiKit.Txt(rt, text, size, c, align, font ?? _font);
        }

        private static Button MakeButton(Transform parent, string name, VotePanelV2Plan.Box b, Color bg,
            Color fg, string text, float size, Action onClick)
        {
            var rt = RectOf(parent, name, b);
            if (rt == null) return null;
            var img = VoteUiKit.Img(rt, bg, null, false, true);
            if (img == null) return null;
            var btn = VoteUiKit.Btn(rt, img, onClick);
            if (!string.IsNullOrEmpty(text))
            {
                var txtRt = VoteUiKit.Stretch("Text", rt);
                if (txtRt != null) VoteUiKit.Txt(txtRt, text, size, fg, ACenter, _font);
            }
            return btn;
        }

        









        private static Image ArtButtonImage(RectTransform rt, VoteVanillaSkin.Slot slot,
            Color fallback, bool exactVanillaBox)
        {
            if (rt == null) return null;
            if (slot != null && slot.Ok)
            {
                
                
                bool keep = exactVanillaBox ? slot.PreserveAspect : true;
                
                
                var img = VoteUiKit.Img(rt, Solid(slot.Color), slot.Sprite, keep, true, false);
                if (img != null && exactVanillaBox)
                    VoteUiKit.MirrorType(rt, img, slot.Sprite, slot.ImageType);
                return img;
            }
            return VoteUiKit.Img(rt, fallback, null, false, true);
        }

        




        private static Button MakeArtButton(Transform parent, string name, VotePanelV2Plan.Box b,
            VoteVanillaSkin.Slot primary, VoteVanillaSkin.Slot secondary, Color fallbackBg, Color fg,
            string text, float size, Action onClick, TMP_FontAsset font = null)
        {
            VoteVanillaSkin.Slot use = (primary != null && primary.Ok) ? primary
                : ((secondary != null && secondary.Ok) ? secondary : null);
            var rt = RectOf(parent, name, b);
            if (rt == null) return null;
            
            
            bool exact = use != null && ReferenceEquals(use, primary);
            var img = ArtButtonImage(rt, use, fallbackBg, exact);
            if (img == null) return null;
            var btn = VoteUiKit.Btn(rt, img, onClick);
            if (!string.IsNullOrEmpty(text))
            {
                var txtRt = VoteUiKit.Stretch("Text", rt);
                if (txtRt != null) VoteUiKit.Txt(txtRt, text, size, fg, ACenter, font ?? _font);
            }
            return btn;
        }
        
        private static void BuildBackground()
        {
            
            Block(_root, "OI VP BG", new VotePanelV2Plan.Box(0f, 0f, VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH),
                CBg, true);
        }

        
        
        
        private static RectTransform _hoverTipRt;
        private static Image _hoverTipBg;
        private static TextMeshProUGUI _hoverTipText;
        private static int _hoverTipShown;
        
        private static Image _flagImg;
        private static GameObject _flagGo;
        




        private static Image _flagBigImg;
        private static GameObject _flagBigGo;
        
        private static Image _flagBigVig;
        
        private static readonly List<Image> _flagBigFrame = new List<Image>();
        






        private static Image _sceneImg;
        private static GameObject _sceneGo;
        
        private static Image _sceneVig;
        


        private static readonly List<Image> _sceneFrame = new List<Image>();
        


        private static Image _bandPlate;
        
        private static Image _tierFabric;
        
        private static Image _bannerImg;
        
        private static GameObject _bannerGo;
        




        private static int _bannerOpenSerial;
        
        private static int _bannerIdx = -1;
        
        private static int _bannerLogged;
        
        
        
        

        
















        private static void RefreshTierVisibility()
        {
            try
            {
                bool grid = VotePanelSelfPlan.ShowFactionGrid(_state);     
                bool blocks = VotePanelSelfPlan.ShowTierBlocks(_state);    
                bool bigFlag = VotePanelSelfPlan.ShowBigFlag(_state);      
                bool smallFlag = VotePanelSelfPlan.ShowSmallFlag(_state);  
                bool scene = VotePanelSelfPlan.ShowSceneBand(_state);      
                bool bandFrame = VotePanelSelfPlan.ShowBandFrame(_state);  

                
                
                
                
                int visibleCells = 0;
                try { visibleCells = VotePanelSelfPlan.VisibleCells(_state).Length; } catch { }
                for (int r = 0; r < _attRows.Count; r++)
                {
                    var row = _attRows[r];
                    bool rowOn = grid && r < visibleCells;
                    for (int k = 0; k < row.Parts.Count; k++)
                    {
                        var go = row.Parts[k];
                        if (go == null) continue;
                        if (go.activeSelf != rowOn) go.SetActive(rowOn);
                    }
                }
                
                for (int i = 0; i < _tiers.Count; i++)
                {
                    var parts = _tiers[i].Parts;
                    for (int k = 0; k < parts.Count; k++)
                    {
                        var go = parts[k];
                        if (go == null) continue;
                        if (go.activeSelf != blocks) go.SetActive(blocks);
                    }
                }
                
                if (_flagGo != null && _flagGo.activeSelf != smallFlag) _flagGo.SetActive(smallFlag);
                
                if (_flagBigGo != null && _flagBigGo.activeSelf != bigFlag) _flagBigGo.SetActive(bigFlag);
                if (_flagBigVig != null && _flagBigVig.gameObject.activeSelf != bigFlag)
                    _flagBigVig.gameObject.SetActive(bigFlag);
                for (int k = 0; k < _flagBigFrame.Count; k++)
                {
                    var im = _flagBigFrame[k];
                    if (im == null) continue;
                    if (im.gameObject.activeSelf != bigFlag) im.gameObject.SetActive(bigFlag);
                }
                
                
                if (_bannerGo != null && _bannerGo.activeSelf != blocks) _bannerGo.SetActive(blocks);
                
                
                if (_tierFabric != null && _tierFabric.gameObject.activeSelf != blocks)
                    _tierFabric.gameObject.SetActive(blocks);
                
                
                
                
                
                
                
                
                
                if (_bandPlate != null && _bandPlate.gameObject.activeSelf != bandFrame)
                    _bandPlate.gameObject.SetActive(bandFrame);
                if (_sceneGo != null && _sceneGo.activeSelf != scene) _sceneGo.SetActive(scene);
                if (_sceneVig != null && _sceneVig.gameObject.activeSelf != scene)
                    _sceneVig.gameObject.SetActive(scene);
                for (int k = 0; k < _sceneFrame.Count; k++)
                {
                    var im = _sceneFrame[k];
                    if (im == null) continue;
                    if (im.gameObject.activeSelf != bandFrame) im.gameObject.SetActive(bandFrame);
                }
                
                
                
                
                
                
                if (!blocks)
                {
                    ShowHoverTip(false, 0);
                    ResetTierHover();
                    try { VoteHoverFx.ResetAll(); } catch { }
                }
            }
            catch (Exception e) { Warn("RefreshTierVisibility 异常（已吞）：" + e.GetType().Name + " " + e.Message); }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        private static void ApplyBanner(int openSerial)
        {
            try
            {
                if (_bannerImg == null) return;
                int idx = VoteArt2Plan.BannerPick(openSerial);
                Sprite sp = VoteArt.Banner(idx);
                if (sp == null && idx >= 0)
                {
                    
                    int other = VoteArt2Plan.BannerOther(idx);
                    if (other >= 0) { sp = VoteArt.Banner(other); if (sp != null) idx = other; }
                }
                if (sp == null) return;                 
                if (_bannerImg.sprite != sp) _bannerImg.sprite = sp;
                _bannerIdx = idx;
                if (_bannerLogged++ < 3)
                    _log.LogInfo("[OI][voteui][courtart] 横幅轮换｜第 " + (openSerial + 1) + " 次开面板 ⇒ 池内第 "
                        + idx + " 张（" + VoteArt2Plan.BannerResAt(idx) + "）｜池="
                        + string.Join("/", VoteArt2Plan.BannerRes)
                        + "｜盒=同一只（" + VotePanelSelfPlan.CanvasW.ToString("0", CultureInfo.InvariantCulture)
                        + "×" + VotePanelSelfPlan.CanvasH.ToString("0", CultureInfo.InvariantCulture)
                        + " 参考下 352.08×65 · 等比 520:96 · 中栏居中）｜与三档块同显隐=照旧");
            }
            catch (Exception e) { Warn("ApplyBanner 异常（已吞）：" + e.GetType().Name + " " + e.Message); }
        }

        



        private static void AddHoverRing(Button b)
        {
            if (b == null) return;
            RectTransform rt = null;
            try { rt = b.transform as RectTransform; } catch { }
            if (rt == null) return;
            var ring = VoteUiKit.RingImage(rt);
            if (ring == null) return;
            VoteUiKit.AttachHover(rt, ring, null, null, null);
        }

        





        private static void BuildHoverTip()
        {
            try
            {
                
                var box = VoteHoverPlan.TooltipBox(L10n.T("这将", "This will"), VotePanelSelfPlan.TierChooseButton(0),
                    VoteHoverPlan.TooltipFontSize);
                _hoverTipRt = RectOf(_root, "OI VP Hover Tip", box);
                if (_hoverTipRt == null) { Warn("BuildHoverTip：说明框节点没造出来"); return; }

                Sprite sp = VoteArt.TooltipBg();
                _hoverTipBg = VoteUiKit.Img(_hoverTipRt, Color.white, sp, false, false, sp != null);
                if (_hoverTipBg == null) { Warn("BuildHoverTip：说明框底 Image 没挂上"); return; }
                if (sp == null)
                {
                    
                    _hoverTipBg.color = new Color(0.031f, 0.024f, 0.020f, 1f);
                    _log.LogWarning("[OI][voteui] 说明框贴图取不到（" + VoteHoverPlan.ResTooltip + "）⇒ 退回纯色底（无金边）");
                }
                _hoverTipBg.raycastTarget = false;

                var txtRt = VoteUiKit.Stretch("Text", _hoverTipRt);
                if (txtRt == null) { Warn("BuildHoverTip：说明框文字节点没造出来"); return; }
                
                
                try
                {
                    txtRt.offsetMin = new Vector2(VoteHoverPlan.TooltipPadX, VoteHoverPlan.TooltipPadY);
                    txtRt.offsetMax = new Vector2(-VoteHoverPlan.TooltipPadX, -VoteHoverPlan.TooltipPadY);
                }
                catch { }
                _hoverTipText = VoteUiKit.Txt(txtRt, "", VoteHoverPlan.TooltipFontSize,
                    new Color(VoteHoverPlan.TooltipTextR, VoteHoverPlan.TooltipTextG, VoteHoverPlan.TooltipTextB, 1f),
                    ACenter, _font);
                if (_hoverTipText == null) { Warn("BuildHoverTip：说明框文字没挂上 TMP"); return; }

                _hoverTipRt.gameObject.SetActive(false);
                _log.LogInfo("[OI][voteui][hover] 说明框已建｜字号="
                    + VoteHoverPlan.TooltipFontSize.ToString("0.##", CultureInfo.InvariantCulture)
                    + " 字色=(" + VoteHoverPlan.TooltipTextR.ToString("0.000", CultureInfo.InvariantCulture) + ","
                    + VoteHoverPlan.TooltipTextG.ToString("0.000", CultureInfo.InvariantCulture) + ","
                    + VoteHoverPlan.TooltipTextB.ToString("0.000", CultureInfo.InvariantCulture) + ",1)"
                    + " 底=" + (sp != null ? "原版 background_tooltip（九宫格 border 16）" : "✘ 无贴图"));
            }
            catch (Exception e) { Warn("BuildHoverTip 异常（已吞）：" + e.GetType().Name + " " + e.Message); }
        }

        




        private static void ShowHoverTip(bool on, int tier)
        {
            try
            {
                if (_hoverTipRt == null) return;
                if (!on)
                {
                    if (_hoverTipRt.gameObject.activeSelf) _hoverTipRt.gameObject.SetActive(false);
                    return;
                }
                if (_hoverTipText == null) return;
                string text = VoteHoverPlan.TooltipTextFor(_state.Cell, tier);
                if (text.Length == 0)
                {
                    if (_hoverTipShown++ < 3)
                        _log.LogInfo("[OI][voteui][hover] 说明框不弹｜派系格里还没选（cell=" + _state.Cell
                            + "）档位=" + tier);
                    return;
                }
                int bi = TierBlockIndex(tier);
                var box = VoteHoverPlan.TooltipBox(text, VotePanelSelfPlan.TierChooseButton(bi),
                    VoteHoverPlan.TooltipFontSize);
                VoteUiKit.ApplyAnchors(_hoverTipRt, box, VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH);
                _hoverTipText.text = text;
                _hoverTipRt.gameObject.SetActive(true);
                try { _hoverTipRt.SetAsLastSibling(); } catch { }
                if (_hoverTipShown++ < 3)
                    _log.LogInfo("[OI][voteui][hover] 说明框弹｜「" + text + "」盒 x " + box.X1.ToString("0.#", CultureInfo.InvariantCulture)
                        + ".." + box.X2.ToString("0.#", CultureInfo.InvariantCulture)
                        + " y " + box.Y1.ToString("0.#", CultureInfo.InvariantCulture)
                        + ".." + box.Y2.ToString("0.#", CultureInfo.InvariantCulture));
            }
            catch (Exception e) { Warn("ShowHoverTip 异常（已吞）：" + e.GetType().Name + " " + e.Message); }
        }

        
        private static int TierBlockIndex(int tier)
        {
            int[] t = VotePanelSelfPlan.Tiers();
            for (int i = 0; i < t.Length; i++) if (t[i] == tier) return i;
            return 0;
        }

        




        private static void BuildFrame()
        {
            var f = VotePanelSelfPlan.Frame;
            ArtBlock(_root, "OI VP Frame Top", new VotePanelV2Plan.Box(f.X1, f.Y1, f.X2, f.Y1 + 2f),
                VoteVanillaSkin.Separator, CLine);
            ArtBlock(_root, "OI VP Frame Bottom", new VotePanelV2Plan.Box(f.X1, f.Y2 - 2f, f.X2, f.Y2),
                VoteVanillaSkin.Separator, CLine);
            Block(_root, "OI VP Frame Left", new VotePanelV2Plan.Box(f.X1, f.Y1, f.X1 + 2f, f.Y2), CLine);
            Block(_root, "OI VP Frame Right", new VotePanelV2Plan.Box(f.X2 - 2f, f.Y1, f.X2, f.Y2), CLine);

            
            
            
            bool inner = VoteVisualPolish.FrameInnerLine;
            if (inner)
            {
                float i = VoteVisualPolish.FrameInnerInset;
                float top = f.Y1 + i;
                float left = f.X1 + i, right = f.X2 - i;
                HLine(_root, "OI VP Frame Inner Top", left, right, top, 1f, CLineDim);
                float headerBottom = VotePanelSelfPlan.TitleBar.Y2;
                VLine(_root, "OI VP Frame Inner Left", left, top, headerBottom, 1f, CLineDim);
                VLine(_root, "OI VP Frame Inner Right", right - 1f, top, headerBottom, 1f, CLineDim);
                
                HLine(_root, "OI VP Frame Inner Bottom", left, right, f.Y2 - 5f, 1f, CLineDim);
            }
            bool corners = VoteVisualPolish.FrameGoldCorners;
            if (corners)
                GoldCorners("OI VP Frame Corner", f, VoteVisualPolish.FrameCornerLen,
                    VoteVisualPolish.FrameCornerThickness, CGoldDim);
        }

        private static void BuildTop()
        {
            
            
            ArtBlock(_root, "OI VP Title Bar", VotePanelSelfPlan.TitleBar, VoteVanillaSkin.Panel, CPanel,
                false, 1f, CPanelTint);

            
            bool titleRule = VoteVisualPolish.TitleBarRule;
            if (titleRule)
            {
                HLine(_root, "OI VP Title Bar Rule", VotePanelSelfPlan.TitleBar.X1,
                    VotePanelSelfPlan.TitleBar.X2, VotePanelSelfPlan.TitleBar.Y2 - 2f, 2f, CLine);
                HLine(_root, "OI VP Title Bar Inner Rule", VotePanelSelfPlan.TitleBar.X1,
                    VotePanelSelfPlan.TitleBar.X2, VotePanelSelfPlan.TitleBar.Y2 - 8f, 1f, CLineDim);
            }

            
            
            
            bool backdrop = VoteVisualPolish.HeaderBackdrop;
            if (backdrop)
                Block(_root, "OI VP Title Backdrop",
                    new VotePanelV2Plan.Box(VotePanelSelfPlan.TitleBar.X1, VotePanelSelfPlan.TitleBar.Y1,
                        VotePanelSelfPlan.TitleBar.X2,
                        VotePanelSelfPlan.TitleBar.Y1 + VoteVisualPolish.HeaderBackdropH),
                    CBand);

            
            
            
            
            
            Sprite band = VoteArt.Band();
            if (band != null)
                Block(_root, "OI VP Emblem Band", VotePanelSelfPlan.EmblemBand, Color.white, false, band, false);
            else
            {
                Warn("暗红带贴图缺失（vote_band.png）⇒ 退回纯色");
                Block(_root, "OI VP Emblem Band", VotePanelSelfPlan.EmblemBand, CBand, false);
            }

            
            
            
            {
                VotePanelV2Plan.Box pb = VotePanelSelfPlan.TitlePlaque;
                Block(_root, "OI VP Title Plaque", pb, CPlaque);
                const float pt = 2f, pi = 3f;
                HLine(_root, "OI VP Title Plaque Top", pb.X1, pb.X2, pb.Y1, pt, CLine);
                HLine(_root, "OI VP Title Plaque Bottom", pb.X1, pb.X2, pb.Y2 - pt, pt, CLine);
                VLine(_root, "OI VP Title Plaque Left", pb.X1, pb.Y1, pb.Y2, pt, CLine);
                VLine(_root, "OI VP Title Plaque Right", pb.X2 - pt, pb.Y1, pb.Y2, pt, CLine);
                HLine(_root, "OI VP Title Plaque Inner Top", pb.X1 + pi, pb.X2 - pi, pb.Y1 + pi, 1f, CLineDim);
                HLine(_root, "OI VP Title Plaque Inner Bottom", pb.X1 + pi, pb.X2 - pi, pb.Y2 - pi - 1f, 1f, CLineDim);
                VLine(_root, "OI VP Title Plaque Inner Left", pb.X1 + pi, pb.Y1 + pi, pb.Y2 - pi, 1f, CLineDim);
                VLine(_root, "OI VP Title Plaque Inner Right", pb.X2 - pi - 1f, pb.Y1 + pi, pb.Y2 - pi, 1f, CLineDim);
            }

            
            
            bool ornaments = VoteVisualPolish.TitleOrnaments;
            if (ornaments)
            {
                float y = (VotePanelSelfPlan.TitleText.Y1 + VotePanelSelfPlan.TitleText.Y2) * 0.5f;
                float inset = VoteVisualPolish.TitleOrnamentInsetX;
                float len = VoteVisualPolish.TitleOrnamentLineLen;
                float lx1 = VotePanelSelfPlan.Frame.X1 + inset;
                float lx2 = lx1 + len;
                float rx2 = VotePanelSelfPlan.Frame.X2 - inset;
                float rx1 = rx2 - len;
                HLine(_root, "OI VP Title Ornament Left", lx1, lx2, y - 1f, 2f, CGoldDim);
                HLine(_root, "OI VP Title Ornament Right", rx1, rx2, y - 1f, 2f, CGoldDim);
                Diamond(_root, "OI VP Title Diamond Left", lx2 + 12f, y, 5f, CGold);
                Diamond(_root, "OI VP Title Diamond Right", rx1 - 12f, y, 5f, CGold);
            }

            
            
            bool shadow = VoteVisualPolish.TitleShadow;
            if (shadow)
            {
                float o = VoteVisualPolish.TitleShadowOffset;
                var tb = VotePanelSelfPlan.TitleText;
                _titleShadow = Label(_root, "OI VP Title Shadow",
                    new VotePanelV2Plan.Box(tb.X1 + o, tb.Y1 + o, tb.X2 + o, tb.Y2 + o),
                    VotePanelSelfPlan.TitleFor(""), VoteVisualPolish.TitleFontSize,
                    new Color(0f, 0f, 0f, 0.65f), ACenter, VoteVanillaSkin.TitleFont);
            }
            _title = Label(_root, "OI VP Title", VotePanelSelfPlan.TitleText, VotePanelSelfPlan.TitleFor(""),
                VoteVisualPolish.TitleFontSize, CGold, ACenter, VoteVanillaSkin.TitleFont);

            
            
            
            
            
            Sprite crest = VoteArt.Crest();
            
            bool emblemKeep = VoteVanillaSkin.VanillaEmblemPreserveAspect ?? true;
            if (crest != null)
                Block(_root, "OI VP Emblem", VotePanelSelfPlan.EmblemImage, Color.white, false, crest, emblemKeep);
            else
            {
                
                Sprite emblem = VoteArt.Emblem();
                if (emblem != null)
                    Block(_root, "OI VP Emblem", VotePanelSelfPlan.EmblemImage, Color.white, false, emblem, emblemKeep);
                else Warn("国徽贴图缺失（vote_crest.png / vote_emblem.png）");
            }
        }

        
        private static void BuildLeft()
        {
            ArtBlock(_root, "OI VP Left Top", VotePanelSelfPlan.LeftTopPanel, VoteVanillaSkin.Panel, CPanel,
                false, 1f, CPanelTint);
            ArtBlock(_root, "OI VP Left Bottom", VotePanelSelfPlan.LeftBottomPanel, VoteVanillaSkin.Panel, CPanel,
                false, 1f, CPanelTint);
            PanelFrame("OI VP Left Top", VotePanelSelfPlan.LeftTopPanel);
            PanelFrame("OI VP Left Bottom", VotePanelSelfPlan.LeftBottomPanel);

            
            Label(_root, "OI VP Left Header", VotePanelSelfPlan.LeftHeaderText,
                VotePanelSelfPlan.HeaderLegislative, VoteVisualPolish.HeaderFontSize, CGold, ALeft,
                VoteVanillaSkin.TitleFont);
            HeaderRule("Left", VotePanelSelfPlan.LeftTopPanel, VotePanelSelfPlan.LeftHeader,
                VotePanelSelfPlan.HeaderLegislative);

            Sprite asm = VoteArt.Assembly();
            if (asm != null)
                Block(_root, "OI VP Assembly 250", VotePanelSelfPlan.LeftSeatsImage, Color.white, false, asm, true);
            else Warn("250 席贴图缺失（vote_assembly.png）");

            _parties.Clear();
            for (int i = 0; i < VotePanelSelfPlan.PartyRowCount; i++)
            {
                string code = VotePanelV2Plan.PartyCodesNames[i, 0];
                var row = new PartyRow();
                
                
                
                row.Bg = ArtBlock(_root, "OI VP Party BG " + code, VotePanelSelfPlan.PartyRow(i),
                    VoteVanillaSkin.Row, CRowBg, true, 1f, CRowTint);
                
                
                
                bool colorBar = VoteVisualPolish.PartyColorBar;
                if (colorBar)
                {
                    int pidx = VotePanelV2Plan.PartyIndex(code);
                    Color pc = pidx >= 0 ? VoteUiKit.Of(VotePanelV2Plan.PartyColors[pidx]) : CLineDim;
                    row.Bar = Block(_root, "OI VP Party Bar " + code,
                        VotePanelSelfPlan.PartyColorBar(i), pc);
                }

                Sprite logo = VoteArt.PartyLogo(code);
                if (logo != null)
                    row.Logo = Block(_root, "OI VP Party Logo " + code, VotePanelSelfPlan.PartyLogo(i),
                        Color.white, false, logo, true);

                row.Name = Label(_root, "OI VP Party Name " + code, VotePanelSelfPlan.PartyName(i),
                    VotePanelV2Plan.PartyName(code), VoteVisualPolish.PartyNameFontSize, CText, ALeft);
                
                
                {
                    int namePidx = VotePanelV2Plan.PartyIndex(code);
                    if (row.Name != null && namePidx >= 0)
                        row.Name.color = VoteUiKit.Of(VotePanelV2Plan.PartyColors[namePidx]);
                }
                
                
                
                bool showWeight = VotePanelSelfPlan.ShowPartyWeightText;
                if (showWeight)
                    row.Weight = Label(_root, "OI VP Party Weight " + code, VotePanelSelfPlan.PartyWeight(i),
                        VotePanelV2Plan.PartyRowSub(code), 18f, CTextDim, ALeft);

                string captured = code;
                
                
                
                
                bool showGo = VotePanelSelfPlan.ShowPartyGoButton;      
                RectTransform goRt = null;
                if (showGo)
                {
                    goRt = RectOf(_root, "OI VP Party Go " + code, VotePanelSelfPlan.PartyGoButton(i));
                    if (goRt != null)
                    {
                        
                        
                        row.GoBg = ArtButtonImage(goRt, VoteVanillaSkin.BtnSign, CLineDim, false);
                        var glyphRt = VoteUiKit.Stretch("Glyph", goRt);
                        if (glyphRt != null) VoteUiKit.Txt(glyphRt, "→", 26f, CGold, ACenter, _font);
                        row.Go = VoteUiKit.Btn(goRt, row.GoBg, () => OnPartyChosen(captured));
                    }
                }
                
                if (row.Bg != null)
                {
                    VoteUiKit.Btn(row.Bg.rectTransform, row.Bg, () => OnPartyChosen(captured));
                    
                    
                    
                    
                    var rowRing = VoteUiKit.RingImage(row.Bg.rectTransform);
                    if (rowRing != null)
                    {
                        VoteUiKit.AttachHover(row.Bg.rectTransform, rowRing, null, null, null);
                        if (goRt != null) VoteUiKit.AttachHover(goRt, rowRing, null, null, null);
                    }
                }
                _parties.Add(row);
            }

            
            
            
            
            
            
            
            
            
            
            {
                
                
                
                
                
                
                VotePanelV2Plan.Box ab = VotePanelSelfPlan.AmendSlot;
                Color fill = VoteUiKit.Of(VotePanelSelfPlan.AmendButtonFillNormal);
                Color edge = VoteUiKit.Of(VotePanelSelfPlan.AmendButtonBorder,
                    VotePanelSelfPlan.AmendBorderAlphaNormal);
                _amendBg = Block(_root, "OI VP Amend Slot", ab, fill, true);
                _amendFrame = FrameLines("OI VP Amend Slot Frame", ab,
                    VotePanelSelfPlan.AmendBorderThickness, edge);

                
                VotePanelV2Plan.Box ib = VotePanelSelfPlan.AmendIconBox();
                var amendIconRt = RectOf(_root, "OI VP Amend Icon", ib);
                if (amendIconRt != null)
                {
                    _amendIcon = VoteUiKit.Img(amendIconRt, Color.white, VoteArt.AmendIcon(), true, false);
                    if (_amendIcon == null || _amendIcon.sprite == null)
                        Warn("「" + VotePanelSelfPlan.AmendSlotText
                            + "」左侧图标取不到（" + VoteArtPlan.ResIconAmend + "）⇒ 按钮照建、只是没有图标");
                }

                
                VotePanelV2Plan.Box tb = VotePanelSelfPlan.AmendTextBox();
                var amendTxtRt = RectOf(_root, "OI VP Amend Text", tb);
                _amendTxt = VoteUiKit.Txt(amendTxtRt, VotePanelSelfPlan.AmendSlotText,
                    VoteVisualPolish.AmendFontSize, CChampagne, ALeft, _font);
                if (_amendTxt != null)
                {
                    try { _amendTxt.characterSpacing = VotePanelSelfPlan.AmendLetterSpacing; }
                    catch (Exception e) { Warn("修正案字距设置失败（已吞）: " + e.Message); }
                }

                
                
                
                
                VotePanelV2Plan.Box sb = VotePanelSelfPlan.AmendSideGlyphBox();
                bool showGlyph = VotePanelSelfPlan.ShowAmendGlyph;      
                _amendGlyph = null;
                if (showGlyph)
                {
                    var amendGlyphRt = RectOf(_root, "OI VP Amend Glyph", sb);
                    _amendGlyph = VoteUiKit.Txt(amendGlyphRt, VotePanelSelfPlan.AmendGlyphArrow,
                        VotePanelSelfPlan.AmendGlyphFontSize, CGoldDim, ACenter, _font);
                }
                _amendLock = new List<Image>(4);
                _amendLock.Add(Block(_root, "OI VP Amend Lock Body",
                    VotePanelSelfPlan.AmendLockBodyBox(), CGoldDim));
                for (int k = 0; k < 3; k++)
                    _amendLock.Add(Block(_root, "OI VP Amend Lock Bar " + k,
                        VotePanelSelfPlan.AmendLockBarBox(k), CGoldDim));

                
                _amendDiamonds = new List<Image>(2);
                for (int d = 0; d < 2; d++)
                {
                    VotePanelV2Plan.Box db = VotePanelSelfPlan.AmendDiamondBox(d);
                    var dRt = RectOf(_root, "OI VP Amend Diamond " + d, db);
                    var dImg = dRt != null ? VoteUiKit.Img(dRt, edge) : null;
                    if (dRt != null) VoteUiKit.RotateZ(dRt, 45f);
                    _amendDiamonds.Add(dImg);
                }

                
                
                if (_amendBg != null)
                    VoteUiKit.AttachHover(_amendBg.rectTransform, null, null, null, OnAmendHover);

                _amendEnabled = VotePanelSelfPlan.AmendButtonDefaultEnabled;
                ApplyAmendButtonState(_amendEnabled ? VotePanelSelfPlan.AmendButtonState.Normal
                    : VotePanelSelfPlan.AmendButtonState.Disabled);
                _log.LogInfo("[OI][voteui] 左栏「" + VotePanelSelfPlan.AmendSlotText + "」按钮已建"
                    + "（**预留槽 · 不挂 onClick**）"
                    + "｜盒=" + ab.X1.ToString("0.#") + ".." + ab.X2.ToString("0.#")
                    + " y " + ab.Y1.ToString("0.#") + ".." + ab.Y2.ToString("0.#")
                    + "（" + ab.W.ToString("0.#") + "×" + ab.H.ToString("0.#") + "）"
                    + "｜图标=" + VoteArtPlan.ResIconAmend + " " + VotePanelSelfPlan.AmendIconSide.ToString("0.#") + "px"
                    + "｜文字=" + VoteVisualPolish.AmendFontSize.ToString("0.#") + " 号 · 字距 "
                    + VotePanelSelfPlan.AmendLetterSpacing.ToString("0.#")
                    + "｜右侧=" + VotePanelSelfPlan.AmendGlyphArrow + "/小锁"
                    + "｜底色=#" + ((int)(VotePanelSelfPlan.AmendButtonFillNormal.R * 255f)).ToString("X2")
                    + ((int)(VotePanelSelfPlan.AmendButtonFillNormal.G * 255f)).ToString("X2")
                    + ((int)(VotePanelSelfPlan.AmendButtonFillNormal.B * 255f)).ToString("X2")
                    + " 边=#F6E09C " + VotePanelSelfPlan.AmendBorderThickness.ToString("0.#") + "px × alpha "
                    + VotePanelSelfPlan.AmendBorderAlphaNormal.ToString("0.##")
                    + "｜菱形 2 · 禁用 alpha " + VotePanelSelfPlan.AmendDisabledAlpha.ToString("0.##")
                    + "｜默认态=" + (_amendEnabled ? "Normal（悬停可提亮）" : "Disabled")
                    + "｜槽顶=" + ab.Y1.ToString("0.##") + "（= 党派面板底 + "
                    + VotePanelSelfPlan.AmendSlotTopGap.ToString("0.#") + "）"
                    + "｜槽底=" + ab.Y2.ToString("0.##")
                    + "（★ 2.17.77：离三栏底线 " + VotePanelSelfPlan.ColumnBottomLineY.ToString("0.##")
                    + " 还有 " + VotePanelSelfPlan.AmendSlotBottomGap.ToString("0.###")
                    + " —— 人类「**修正案太靠下了，往上来点**」）");
            }
        }

        



        private static Image _amendBg;
        private static TextMeshProUGUI _amendTxt;
        private static List<Image> _amendFrame;
        private static Image _amendIcon;
        private static TextMeshProUGUI _amendGlyph;
        private static List<Image> _amendLock;
        private static List<Image> _amendDiamonds;
        
        private static bool _amendEnabled;

        




        private static void SetAmendSlotEnabled(bool on)
        {
            _amendEnabled = on;
            ApplyAmendButtonState(on ? VotePanelSelfPlan.AmendButtonState.Normal
                : VotePanelSelfPlan.AmendButtonState.Disabled);
        }

        


        private static void OnAmendHover(bool on)
        {
            if (!_amendEnabled) return;
            ApplyAmendButtonState(on ? VotePanelSelfPlan.AmendButtonState.Hover
                : VotePanelSelfPlan.AmendButtonState.Normal);
        }

        





        private static void ApplyAmendButtonState(VotePanelSelfPlan.AmendButtonState st)
        {
            try
            {
                float a = VotePanelSelfPlan.AmendButtonAlpha(st);
                bool enabled = st != VotePanelSelfPlan.AmendButtonState.Disabled;
                if (_amendBg != null)
                {
                    _amendBg.color = VoteUiKit.Of(VotePanelSelfPlan.AmendButtonFill(st), a);
                    _amendBg.raycastTarget = enabled;      
                }
                Color bd = VoteUiKit.Of(VotePanelSelfPlan.AmendButtonBorder,
                    VotePanelSelfPlan.AmendButtonBorderAlpha(st) * a);
                if (_amendFrame != null)
                    for (int i = 0; i < _amendFrame.Count; i++)
                        if (_amendFrame[i] != null) _amendFrame[i].color = bd;
                if (_amendDiamonds != null)
                    for (int i = 0; i < _amendDiamonds.Count; i++)
                        if (_amendDiamonds[i] != null) _amendDiamonds[i].color = bd;
                Color ink = CChampagne; ink.a = a;
                if (_amendTxt != null) _amendTxt.color = ink;
                Color ico = Color.white; ico.a = a;
                if (_amendIcon != null) _amendIcon.color = ico;
                Color dim = CGoldDim; dim.a = a;
                if (_amendGlyph != null)
                {
                    _amendGlyph.color = dim;
                    _amendGlyph.enabled = enabled;     
                }
                if (_amendLock != null)
                    for (int i = 0; i < _amendLock.Count; i++)
                    {
                        if (_amendLock[i] == null) continue;
                        _amendLock[i].color = dim;
                        _amendLock[i].enabled = !enabled;   
                    }
            }
            catch (Exception e)
            {
                Warn("ApplyAmendButtonState 异常（已吞）: " + e.GetType().Name + " " + e.Message);
            }
        }

        
        private static void BuildMiddle()
        {
            _barLabels.Clear();
            _barLabels.Add(Label(_root, "OI VP Label Parliament", VotePanelSelfPlan.ParliamentLabel,
                VotePanelPlan.ParliamentBarLabel(null), VoteVisualPolish.BarLabelFontSize, CGold, ALeft));
            _barLabels.Add(Label(_root, "OI VP Label Court", VotePanelSelfPlan.CourtLabel,
                VotePanelPlan.CourtBarLabel(null), VoteVisualPolish.BarLabelFontSize, CGold, ALeft));

            _parlBarBox = VotePanelSelfPlan.ParliamentBar;
            _courtBarBox = VotePanelSelfPlan.CourtBar;
            
            
            
            
            
            _pixelScale = VotePanelSelfPlan.PixelScaleX(Screen.width);
            _barCells.Clear(); _barFillColors.Clear(); _barTicks.Clear();
            BuildBar(_parlBarBox, "Parliament", CGreen, VoteVisualPolish.ParliamentBarCells);
            BuildBar(_courtBarBox, "Court", CGreen, VoteVisualPolish.CourtBarCells);
            
            BuildBarTip();

            
            
            
            
            
            
            _barThresholdLabels.Clear();
            _barThresholdLabels.Add(Label(_root, "OI VP Threshold Parliament",
                VotePanelSelfPlan.BarThresholdNumber(_parlBarBox, VoteVisualPolish.ParliamentBarCells,
                    _pixelScale,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.ParliamentBar(null))),
                VotePanelPlan.BarThresholdText(VotePanelPlan.ParliamentBar(null)),
                VoteVisualPolish.BarThresholdFontSize, CGold, ACenter));
            _barThresholdLabels.Add(Label(_root, "OI VP Threshold Court",
                VotePanelSelfPlan.BarThresholdNumber(_courtBarBox, VoteVisualPolish.CourtBarCells,
                    _pixelScale,
                    VotePanelSelfPlan.BarThresholdFraction(VotePanelPlan.CourtBar(null))),
                VotePanelPlan.BarThresholdText(VotePanelPlan.CourtBar(null)),
                VoteVisualPolish.BarThresholdFontSize, CGold, ACenter));

            ArtBlock(_root, "OI VP Attitude Rule", VotePanelSelfPlan.AttitudeRule,
                VoteVanillaSkin.Separator, CLineDim);

            _attRows.Clear();
            for (int i = 0; i < VotePanelSelfPlan.AttitudeRowMax; i++)
            {
                var row = new AttRow();
                
                row.Bg = ArtBlock(_root, "OI VP Att BG " + i, VotePanelSelfPlan.AttitudeRow(i),
                    VoteVanillaSkin.Row, CRowBgAlt, true, 1f, CRowTint);
                row.Bar = Block(_root, "OI VP Att Bar " + i, VotePanelSelfPlan.AttitudeRowBar(i), CLineDim);
                
                
                
                
                
                
                row.Left = Label(_root, "OI VP Att Left " + i, VotePanelSelfPlan.AttitudeRowLeft(i), "",
                    VoteVisualPolish.AttitudeLeftFontSize, CText, ACenter);
                try { if (row.Left != null) row.Left.richText = true; } catch { }   
                row.Badge = Label(_root, "OI VP Att Badge " + i, VotePanelSelfPlan.AttitudeRowBadge(i),
                    VotePanelSelfPlan.UnknownBadge, VoteVisualPolish.AttitudeBadgeFontSize, CTextDim, ACenter);
                
                
                
                
                
                
                
                
                
                
                
                
                
                {
                    var blocRt = RectOf(_root, "OI VP Att Bloc " + i, VoteBlocArtPlan.IconBox(i));
                    if (blocRt != null)
                    {
                        row.Bloc = VoteUiKit.Img(blocRt, Color.white, null, true, false, false);
                        if (row.Bloc != null) row.Bloc.enabled = false;
                        else Warn("态度格 " + i + " 的子派系徽记没挂上 Image");
                    }
                }
                int slot = i;
                
                
                
                
                
                
                if (row.Bg != null)
                    row.Btn = VoteUiKit.BtnRing(row.Bg.rectTransform, row.Bg, () => OnAttitudeRowChosen(slot),
                        on => SetAttBlocHover(slot, on));
                
                
                
                if (row.Bg != null) row.Parts.Add(row.Bg.gameObject);
                if (row.Bar != null) row.Parts.Add(row.Bar.gameObject);
                if (row.Left != null) row.Parts.Add(row.Left.gameObject);
                if (row.Badge != null) row.Parts.Add(row.Badge.gameObject);
                if (row.Bloc != null) row.Parts.Add(row.Bloc.gameObject);
                _attRows.Add(row);
            }

            
            
            
            
            
            
            
            _tiers.Clear();

            
            
            
            
            
            
            
            
            
            
            
            
            _tierFabric = null; _bannerImg = null; _bannerGo = null; _bannerIdx = -1;
            
            
            
            
            
            
            
            
            
            
            _bandPlate = null;
            {
                VotePanelV2Plan.Rgb pf = VoteSceneBandPlan.BandFill();
                _bandPlate = Block(_root, "OI VP Band Plate", VoteSceneBandPlan.PlateBox(),
                    new Color(pf.R, pf.G, pf.B, 1f), false);
                if (_bandPlate != null) _bandPlate.gameObject.SetActive(false);   
            }
            {
                var fabRt = RectOf(_root, "OI VP Tier Fabric", VoteArtPlan.FabricBox());
                if (fabRt != null)
                {
                    Sprite fabSp = VoteArt.Fabric();
                    if (fabSp != null)
                    {
                        _tierFabric = VoteUiKit.Img(fabRt,
                            new Color(1f, 1f, 1f, VoteArtPlan.FabricAlpha), fabSp, false, false, false);
                        if (_tierFabric != null)
                        {
                            
                            
                            try { _tierFabric.type = Image.Type.Tiled; } catch { }
                        }
                        else _log.LogWarning("[OI][voteui] 底纹挂不上 Image（" + VoteArtPlan.ResTexFabric + "）");
                    }
                    else _log.LogWarning("[OI][voteui] 底纹贴图取不到（" + VoteArtPlan.ResTexFabric + "）⇒ 行动卡区没有底纹");
                }

                
                
                
                
                
                
                
                
                
                
                bool bannerOn = VoteArtPlan.BannerOn;
                if (bannerOn)
                {
                    var banRt = RectOf(_root, "OI VP Banner", VoteArtPlan.BannerBox());
                    if (banRt != null)
                    {
                        Sprite banSp = VoteArt.Banner();
                        if (banSp != null)
                        {
                            
                            
                            _bannerImg = VoteUiKit.Img(banRt, Color.white, banSp, true, false, false);
                            if (_bannerImg != null) { _bannerGo = banRt.gameObject; _bannerIdx = 0; }
                        }
                        else _log.LogWarning("[OI][voteui] 横幅贴图取不到（" + VoteArtPlan.ResBannerAirships + "）⇒ 不画横幅");
                    }
                }
                else
                {
                    _log.LogInfo("[OI][voteui] 横幅**已停用**（VoteArtPlan.BannerOn=false）⇒ 容器整段不建"
                        + "（一个节点都不建、不留空高）｜三档卡顶=" + VotePanelSelfPlan.TierBlockTop.ToString("0.#")
                        + "（= 2×2 矩阵底 " + VotePanelSelfPlan.AttitudeAreaBottom.ToString("0.#") + " + "
                        + (VotePanelSelfPlan.TierBlockTop - VotePanelSelfPlan.AttitudeAreaBottom).ToString("0.#")
                        + "）｜留档的横幅盒仍合法（" + VoteArtPlan.BannerBox().W.ToString("0.##") + "×"
                        + VoteArtPlan.BannerBox().H.ToString("0.##") + "）");
                }
            }

            for (int i = 0; i < 3; i++)
            {
                int tier = VotePanelSelfPlan.Tiers()[i];
                var blk = new TierBlock();
                
                
                
                
                
                
                blk.Bg = ArtBlock(_root, "OI VP Tier BG " + i, VotePanelSelfPlan.TierBlock(i),
                    VoteVanillaSkin.Row, CRowBg, false, 1f, CRowTint);
                int capturedIndex = i;   
                if (blk.Bg != null)
                {
                    blk.Parts.Add(blk.Bg.gameObject);   
                    
                    blk.Bg.raycastTarget = true;
                    VoteUiKit.AttachHover(blk.Bg.rectTransform, null, null, null,
                        (on) => OnTierCardHover(capturedIndex, on, false));
                }

                
                VotePanelV2Plan.Box faceBox = VotePanelSelfPlan.TierCardFaceBox(i);
                {
                    var gradRt = RectOf(_root, "OI VP Tier Face Gradient " + i, faceBox);
                    if (gradRt != null)
                    {
                        Sprite gradSp = VoteArt.TierCardGradient();
                        if (gradSp != null)
                        {
                            var gradImg = VoteUiKit.Img(gradRt, Color.white, gradSp, false, false, false);
                            if (gradImg != null) blk.Parts.Add(gradRt.gameObject);
                        }
                    }
                }
                {
                    var grainRt = RectOf(_root, "OI VP Tier Grain " + i, faceBox);
                    if (grainRt != null)
                    {
                        Sprite grainSp = VoteArt.CardGrain();
                        if (grainSp != null)
                        {
                            var grainImg = VoteUiKit.Img(grainRt, CCardGrain, grainSp, false, false, false);
                            if (grainImg != null)
                            {
                                try { grainImg.type = Image.Type.Tiled; } catch { }
                                blk.Parts.Add(grainRt.gameObject);
                            }
                        }
                    }
                }
                {
                    var wmRt = RectOf(_root, "OI VP Tier Watermark " + i,
                        VotePanelSelfPlan.TierCardWatermarkBox(i));
                    if (wmRt != null)
                    {
                        Sprite wmSp = VoteArt.CardWatermark(tier);
                        if (wmSp != null)
                        {
                            
                            var wmImg = VoteUiKit.Img(wmRt, CCardWatermark, wmSp, false, false, false);
                            if (wmImg != null) blk.Parts.Add(wmRt.gameObject);
                        }
                        else _log.LogWarning("[OI][voteui] 三档块 " + i
                            + " 的水印取不到（tier=" + tier + "）⇒ 该卡不画水印");
                    }
                }

                
                VotePanelV2Plan.Box frameBox = VotePanelSelfPlan.TierCardFrameBox(i);
                var washRt = RectOf(_root, "OI VP Tier Wash " + i, frameBox);
                if (washRt != null)
                {
                    blk.Wash = VoteUiKit.Img(washRt, CWash, null, false, false, false);
                    if (blk.Wash != null) { blk.Wash.enabled = false; blk.Parts.Add(washRt.gameObject); }
                }
                
                {
                    var hoverRt = RectOf(_root, "OI VP Tier Hover Wash " + i, faceBox);
                    if (hoverRt != null)
                    {
                        blk.HoverWash = VoteUiKit.Img(hoverRt, CCardHoverWash, null, false, false, false);
                        if (blk.HoverWash != null)
                        {
                            blk.HoverWash.enabled = false;
                            blk.Parts.Add(hoverRt.gameObject);
                        }
                    }
                }
                
                VotePanelV2Plan.Box archiveBox = VotePanelSelfPlan.TierCardArchiveBox(i);
                {
                    List<Image> archive = FrameLines("OI VP Tier Archive " + i, archiveBox,
                        VotePanelSelfPlan.TierCardArchiveW, CCardArchive);
                    for (int k = 0; k < archive.Count; k++)
                        if (archive[k] != null) blk.Parts.Add(archive[k].gameObject);
                    for (int corner = 0; corner < 4; corner++)
                    {
                        for (int seg = 0; seg < 2; seg++)
                        {
                            var cimg = Block(_root, "OI VP Tier Archive Corner " + i + "_" + corner + "_" + seg,
                                VotePanelSelfPlan.TierCardArchiveCornerBox(i, corner, seg), CCardArchive);
                            if (cimg != null) blk.Parts.Add(cimg.gameObject);
                        }
                    }
                }
                
                {
                    var headRule = Block(_root, "OI VP Tier Rule Head " + i,
                        VotePanelSelfPlan.TierCardHeadRuleBox(i), CCardRule);
                    if (headRule != null) blk.Parts.Add(headRule.gameObject);
                    var footRule = Block(_root, "OI VP Tier Rule Foot " + i,
                        VotePanelSelfPlan.TierCardFootRuleBox(i), CCardRule);
                    if (footRule != null) blk.Parts.Add(footRule.gameObject);
                }
                
                blk.FrameThin.AddRange(FrameLines("OI VP Tier Frame " + i, frameBox,
                    VoteVisualPolish.TierCardFrameW, CCardFrameNormal));
                blk.FrameThick.AddRange(FrameLines("OI VP Tier Frame Sel " + i, frameBox,
                    VoteVisualPolish.TierCardFrameSelW, CChampagne));
                for (int k = 0; k < blk.FrameThin.Count; k++)
                    if (blk.FrameThin[k] != null) blk.Parts.Add(blk.FrameThin[k].gameObject);
                for (int k = 0; k < blk.FrameThick.Count; k++)
                {
                    var im = blk.FrameThick[k];
                    if (im == null) continue;
                    im.enabled = false;                       
                    blk.Parts.Add(im.gameObject);
                }
                
                var badgeRt = RectOf(_root, "OI VP Tier Badge " + i, VotePanelSelfPlan.TierCardBadgeBox(i));
                if (badgeRt != null)
                {
                    blk.Badge = VoteUiKit.Img(badgeRt, CChampagne, null, false, false, false);
                    if (blk.Badge != null)
                    {
                        VoteUiKit.RotateZ(badgeRt, 45f);
                        blk.Badge.enabled = false;
                        blk.Parts.Add(badgeRt.gameObject);
                    }
                }
                
                
                blk.Pay = Label(_root, "OI VP Tier Pay " + i, VotePanelSelfPlan.TierPayText(i),
                    "", VoteVisualPolish.TierPayFontSize, CChampagne, ACenter);
                if (blk.Pay != null)
                {
                    
                    try { blk.Pay.characterSpacing = VotePanelSelfPlan.TierPayLetterSpacing; } catch { }
                    blk.Parts.Add(blk.Pay.gameObject);
                }
                
                {
                    var nameRule = Block(_root, "OI VP Tier Name Rule " + i,
                        VotePanelSelfPlan.TierCardNameRuleBox(i), CCardNameRule);
                    if (nameRule != null) blk.Parts.Add(nameRule.gameObject);
                }
                
                blk.StampBar = Block(_root, "OI VP Tier Stamp " + i,
                    VotePanelSelfPlan.TierCardStampBarBox(i), CChampagne);
                if (blk.StampBar != null)
                {
                    blk.StampBar.enabled = false;
                    blk.Parts.Add(blk.StampBar.gameObject);
                }
                
                
                
                
                
                bool headLabelOn = VotePanelSelfPlan.TierHeadLabelOn;
                if (headLabelOn)
                {
                    blk.Gain = Label(_root, "OI VP Tier Gain " + i, VotePanelSelfPlan.TierGainText(i),
                        "", VoteVisualPolish.TierHeadFontSize, CText, ALeft);
                    if (blk.Gain != null) blk.Parts.Add(blk.Gain.gameObject);
                }

                
                
                
                
                var iconRt = RectOf(_root, "OI VP Tier Icon " + i, VotePanelSelfPlan.TierIconBox(i));
                if (iconRt != null)
                {
                    Sprite tierIcon = VoteArt.TierIcon(tier);
                    if (tierIcon != null) { blk.Icon = VoteUiKit.Img(iconRt, CGold, tierIcon); blk.Parts.Add(iconRt.gameObject); }
                    else _log.LogWarning("[OI][voteui] 三档块 " + i + " 的档位图标取不到（tier=" + tier + "）⇒ 该块不画图标");
                }
                
                for (int k = 0; k < VotePanelSelfPlan.TierTickCount; k++)
                {
                    Color tc = k < VotePanelSelfPlan.TierTicksLit(i) ? CGold : CLineDim;
                    var tick = Block(_root, "OI VP Tier Tick " + i + "_" + k,
                        VotePanelSelfPlan.TierTickBox(i, k), tc);
                    if (tick != null) { blk.Ticks.Add(tick); blk.Parts.Add(tick.gameObject); }
                }

                var chooseRt = RectOf(_root, "OI VP Tier Choose " + i, VotePanelSelfPlan.TierChooseButton(i));
                if (chooseRt != null)
                {
                    
                    
                    
                    
                    if (VoteVanillaSkin.BtnSign != null && VoteVanillaSkin.BtnSign.Ok)
                        blk.ChooseBg = VoteUiKit.Img(chooseRt, Solid(VoteVanillaSkin.BtnSign.Color),
                            VoteVanillaSkin.BtnSign.Sprite, false, true, true);
                    if (blk.ChooseBg == null) blk.ChooseBg = VoteUiKit.Img(chooseRt, CGoldBgHi, null, false, true);
                    if (blk.ChooseBg != null) blk.ChooseBgBase = blk.ChooseBg.color;   
                    
                    VotePanelV2Plan.Box cb = VotePanelSelfPlan.TierChooseButton(i);
                    List<Image> inner = FrameLines("OI VP Tier Choose Inner " + i,
                        new VotePanelV2Plan.Box(cb.X1 + 3f, cb.Y1 + 3f, cb.X2 - 3f, cb.Y2 - 3f), 1f, CGoldDim);
                    for (int k = 0; k < inner.Count; k++)
                        if (inner[k] != null) blk.Parts.Add(inner[k].gameObject);
                    var txtRt = VoteUiKit.Stretch("Text", chooseRt);
                    if (txtRt != null) blk.ChooseTxt = VoteUiKit.Txt(txtRt, VotePanelSelfPlan.TierChooseText,
                        VoteVisualPolish.TierChooseFontSize, CChampagne, ACenter, _font);
                    int capturedTier = tier;
                    blk.Choose = VoteUiKit.Btn(chooseRt, blk.ChooseBg, () => OnTierChosen(capturedTier));
                    blk.Parts.Add(chooseRt.gameObject);   
                    
                    
                    
                    var ringBox = VoteHoverPlan.RectRingBox(VotePanelSelfPlan.TierChooseButton(i));
                    var ringRt = RectOf(_root, "OI VP Tier Choose Ring " + i, ringBox);
                    Image rectRing = null;
                    if (ringRt != null)
                    {
                        Sprite ringSp = VoteArt.RingRect();
                        if (ringSp != null)
                        {
                            rectRing = VoteUiKit.Img(ringRt, Color.white, ringSp, false, false, true);
                            if (rectRing != null) rectRing.enabled = false;
                        }
                        else
                        {
                            _log.LogWarning("[OI][voteui] 矩形描边圈贴图取不到（" + VoteHoverPlan.ResRingRect
                                + "）⇒ 三个操作键没有悬停外圈");
                        }
                    }
                    if (ringRt != null) blk.Parts.Add(ringRt.gameObject);   
                    VoteUiKit.AttachHover(chooseRt, rectRing, chooseRt, txtRt,
                        (on) => { ShowHoverTip(on, capturedTier); OnTierCardHover(capturedIndex, on, true); });
                }
                _tiers.Add(blk);
            }

            
            
            
            
            
            
            _flagImg = null;
            {
                VotePanelV2Plan.Box fb = VoteFlagPlan.FlagBox();
                var flagRt = RectOf(_root, "OI VP Flag", fb);
                if (flagRt != null)
                {
                    Sprite flagSp = VoteArt.Flag();
                    if (flagSp != null)
                    {
                        _flagImg = VoteUiKit.Img(flagRt, Color.white, flagSp, true, false, false);
                        if (_flagImg != null) _flagImg.enabled = true;
                    }
                    else
                    {
                        _log.LogWarning("[OI][voteui] 国旗贴图取不到（" + VoteFlagPlan.ResFlag
                            + "）⇒ 未选中派系时那块地方保持空白");
                    }
                    _flagGo = flagRt.gameObject;
                    if (_flagGo != null) _flagGo.SetActive(false);   
                }
            }

            
            
            
            
            
            
            
            
            
            
            
            
            
            _flagBigImg = null; _flagBigGo = null; _flagBigVig = null;
            _flagBigFrame.Clear();
            {
                VotePanelV2Plan.Box bb = VoteFlagPlan.FlagDefaultBox();
                var bigRt = RectOf(_root, "OI VP Flag Big", bb);
                if (bigRt != null)
                {
                    
                    
                    if (VoteFlagPlan.FlagVignetteOn)
                    {
                        Sprite vg = VoteArt.Vignette();
                        if (vg != null)
                        {
                            _flagBigVig = Block(_root, "OI VP Flag Big Vignette", bb,
                                new Color(1f, 1f, 1f, VoteFlagPlan.FlagVignetteAlpha),
                                false, vg, false);
                        }
                    }
                    
                    
                    
                    
                    
                    Sprite flagSp2 = VoteArt.Flag();
                    if (flagSp2 != null)
                    {
                        _flagBigImg = VoteUiKit.Img(bigRt,
                            VoteUiKit.Of(VoteFlagPlan.FlagBigTint), flagSp2, true, false, false);
                        if (_flagBigImg != null) _flagBigImg.enabled = true;
                    }
                    else
                    {
                        _log.LogWarning("[OI][voteui] 国旗贴图取不到（" + VoteFlagPlan.ResFlag
                            + "）⇒ 默认态中央保持空白");
                    }
                    
                    _flagBigFrame.AddRange(FrameLines("OI VP Flag Big Frame", bb,
                        VoteFlagPlan.FlagFrameW, VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder)));
                    _flagBigGo = bigRt.gameObject;
                    if (_flagBigGo != null) _flagBigGo.SetActive(false);   
                    _log.LogInfo("[OI][voteui] 默认态大国旗已建｜盒=" + bb.X1.ToString("0.#") + ".."
                        + bb.X2.ToString("0.#") + " y " + bb.Y1.ToString("0.#") + ".." + bb.Y2.ToString("0.#")
                        + "（" + bb.W.ToString("0.##") + "×" + bb.H.ToString("0.##")
                        + " · 原版 250:140 等比 · 中栏水平居中 · 422..920 竖直居中）"
                        + "｜暗角 α=" + VoteFlagPlan.FlagVignetteAlpha.ToString("0.##")
                        + "（峰值 " + VoteFlagPlan.FlagVignettePeakAlpha.ToString("0.##")
                        + " = 2.17.78 加强 · 2.17.73 那只 0.22 已作废）"
                        + "｜冷青压暗乘子=(" + VoteFlagPlan.FlagBigTintR.ToString("0.##", CultureInfo.InvariantCulture)
                        + "," + VoteFlagPlan.FlagBigTintG.ToString("0.##", CultureInfo.InvariantCulture)
                        + "," + VoteFlagPlan.FlagBigTintB.ToString("0.##", CultureInfo.InvariantCulture)
                        + ") ⇒ 白带 " + VoteFlagPlan.FlagWhiteBandBase.ToString("0.#", CultureInfo.InvariantCulture)
                        + " → " + VoteFlagPlan.FlagWhiteBandAfterTintMin.ToString("0.#", CultureInfo.InvariantCulture)
                        + ".." + VoteFlagPlan.FlagWhiteBandAfterTintMax.ToString("0.#", CultureInfo.InvariantCulture)
                        + "｜细金边 " + VoteFlagPlan.FlagFrameW.ToString("0.#") + " px #F6E09C（**不被乘子影响**）"
                        + "｜**选中任一党 ⇒ 让位给小旗 / 三档卡**");
                }
            }

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            _sceneImg = null; _sceneGo = null; _sceneVig = null;
            _sceneFrame.Clear();
            {
                VotePanelV2Plan.Box sb = VoteSceneBandPlan.SceneBox();
                var sceneRt = RectOf(_root, "OI VP Scene Band", sb);
                if (sceneRt != null)
                {
                    
                    if (VoteSceneBandPlan.SceneVignetteOn)
                    {
                        Sprite vg2 = VoteArt.Vignette();
                        if (vg2 != null)
                        {
                            _sceneVig = Block(_root, "OI VP Scene Vignette", sb,
                                new Color(1f, 1f, 1f, VoteSceneBandPlan.SceneVignetteAlpha),
                                false, vg2, false);
                        }
                    }
                    
                    Sprite sceneSp = VoteArt.SceneBand();
                    bool cropped = sceneSp != null;
                    if (!cropped) sceneSp = VoteArt.SceneAssembly();
                    if (sceneSp != null)
                    {
                        VotePanelV2Plan.Rgb tr = VoteSceneBandPlan.SceneTint();
                        _sceneImg = VoteUiKit.Img(sceneRt,
                            new Color(tr.R, tr.G, tr.B, 1f), sceneSp,
                            !cropped,   
                                        
                            false, false);
                        if (_sceneImg != null) _sceneImg.enabled = true;
                        if (!cropped)
                        {
                            _log.LogWarning("[OI][voteui] 底栏场景图裁切件取不到（" + VoteArt.ResSceneAssembly
                                + "）⇒ 退回**整张** + preserveAspect（contain + 留边，不拉伸）");
                        }
                    }
                    else
                    {
                        _log.LogWarning("[OI][voteui] 场景图贴图取不到（" + VoteSceneBandPlan.ResScene
                            + "）⇒ 「有党·没派系」那一态底栏保持空白");
                    }
                    
                    
                    
                    _sceneFrame.AddRange(FrameLines("OI VP Scene Frame", sb,
                        VoteSceneBandPlan.SceneFrameW, VoteUiKit.Of(VotePanelSelfPlan.AmendSlotBorder)));
                    _sceneGo = sceneRt.gameObject;
                    if (_sceneGo != null) _sceneGo.SetActive(false);   
                    _log.LogInfo("[OI][voteui] 派系联动底栏场景图已建｜盒=" + sb.X1.ToString("0.#") + ".."
                        + sb.X2.ToString("0.#") + " y " + sb.Y1.ToString("0.#") + ".." + sb.Y2.ToString("0.#")
                        + "（" + sb.W.ToString("0.##") + "×" + sb.H.ToString("0.##")
                        + " · 底栏 632..932 满幅 · 886 宽居中 · cover-crop 不变形）"
                        + "｜源图 " + VoteSceneBandPlan.SceneTexW.ToString("0.#") + "×"
                        + VoteSceneBandPlan.SceneTexH.ToString("0.#")
                        + "｜冷青压暗=(" + VoteSceneBandPlan.SceneTintR.ToString("0.##", CultureInfo.InvariantCulture)
                        + "," + VoteSceneBandPlan.SceneTintG.ToString("0.##", CultureInfo.InvariantCulture)
                        + "," + VoteSceneBandPlan.SceneTintB.ToString("0.##", CultureInfo.InvariantCulture) + ")"
                        + "｜暗角 α=" + VoteSceneBandPlan.SceneVignetteAlpha.ToString("0.##", CultureInfo.InvariantCulture)
                        + "（峰值 " + VoteSceneBandPlan.SceneVignettePeakAlpha.ToString("0.##", CultureInfo.InvariantCulture) + "）"
                        + "｜细金边 " + VoteSceneBandPlan.SceneFrameW.ToString("0.#") + " px #F6E09C"
                        + "｜**框（底+金边）两态都在 · 图只在 PARTY 态**（选了派系 ⇒ 图没了、框还在，"
                        + "同一只底栏换成三张贿赂卡）");
                }
            }

            
            
            
            
            
            
            
            
            
            
            
            
            {
                TMP_FontAsset finFont = _font != null ? _font : VoteVanillaSkin.FinishFont;
                float finSize = VoteVanillaSkin.FinishFontSize > 1f
                    ? VoteVanillaSkin.FinishFontSize : VotePanelSelfPlan.FinishFontSize;
                Color finColor = VoteVanillaSkin.FinishFontSize > 1f
                    ? VoteVanillaSkin.FinishTextColor
                    : new Color(VotePanelSelfPlan.FinishTextR, VotePanelSelfPlan.FinishTextG,
                        VotePanelSelfPlan.FinishTextB, 1f);
                var finishBtn = MakeArtButton(_root, "OI VP Finish", VotePanelSelfPlan.FinishButton,
                    VoteVanillaSkin.BtnFinish, VoteVanillaSkin.BtnSign, CGoldBgHi, finColor,
                    VotePanelSelfPlan.FinishText, finSize, OnFinish, finFont);
                
                AddHoverRing(finishBtn);
                _log.LogInfo("[OI][voteui] Finish 文字｜font=" + (finFont != null ? finFont.name : "✘")
                    + " size=" + finSize.ToString("0.##", CultureInfo.InvariantCulture)
                    + " color=(" + finColor.r.ToString("0.000", CultureInfo.InvariantCulture) + ","
                    + finColor.g.ToString("0.000", CultureInfo.InvariantCulture) + ","
                    + finColor.b.ToString("0.000", CultureInfo.InvariantCulture) + ","
                    + finColor.a.ToString("0.000", CultureInfo.InvariantCulture) + ")"
                    + "｜底 sprite=" + (VoteVanillaSkin.BtnFinish.Ok ? VoteVanillaSkin.BtnFinish.SpriteName : "✘")
                    + " alpha=" + (VoteVanillaSkin.BtnFinish.Ok
                        ? Solid(VoteVanillaSkin.BtnFinish.Color).a.ToString("0.000", CultureInfo.InvariantCulture)
                        : "?")
                    + " 盒=" + VotePanelSelfPlan.FinishButton.W + "×" + VotePanelSelfPlan.FinishButton.H);
            }
        }

        private static void BuildBar(VotePanelV2Plan.Box box, string tag, Color fill, int cells)
        {
            
            
            
            
            
            ResetBarHover();
            Block(_root, "OI VP Bar Track " + tag, box, CBarTrack);
            
            
            bool segmented = VoteVisualPolish.BarCells;
            var cellImgs = new List<Image>();
            if (segmented)
            {
                for (int i = 0; i < cells; i++)
                {
                    var cimg = Block(_root, "OI VP Bar Cell " + tag + " " + i,
                        VotePanelSelfPlan.BarCell(box, cells, i, _pixelScale), CBarTrack);
                    cellImgs.Add(cimg);
                    
                    
                    if (cimg != null)
                    {
                        int barIdx = _barCells.Count;      
                        int cellIdx = i;
                        try { cimg.raycastTarget = true; } catch { }
                        VoteUiKit.AttachHover(cimg.rectTransform, null, null, null,
                            on => OnBarCellHover(barIdx, cellIdx, on));
                    }
                }
                
                try
                {
                    VotePanelSelfPlan.BarGrid g = VotePanelSelfPlan.BarGridFor(box, cells, _pixelScale);
                    _log.LogInfo("[OI][voteui][barcells] " + tag + "｜格=" + g.Cells
                        + " 格宽=" + g.CellPx + "px 缝=" + g.GapPx + "px 周期=" + g.PeriodPx + "px"
                        + " 内宽=" + g.InnerPx + "px 总占=" + g.TotalPx + "px 首尾留白=" + g.LeftPx + "px"
                        + " 缩放=" + _pixelScale.ToString("0.###", CultureInfo.InvariantCulture)
                        + "（整数屏幕像素网格 ⇒ 每格等宽）");
                }
                catch { }
            }
            _barCells.Add(cellImgs);
            _barFillColors.Add(fill);

            var tickRt = RectOf(_root, "OI VP Bar Tick " + tag,
                new VotePanelV2Plan.Box(box.X1, box.Y1 - 6f, box.X1 + 2f, box.Y2 + 6f));
            if (tickRt != null) VoteUiKit.Img(tickRt, CGold);
            _barTicks.Add(tickRt);

            
            
            bool border = VoteVisualPolish.BarBorders;
            if (border)
            {
                float t = VoteVisualPolish.BarBorderThickness;
                HLine(_root, "OI VP Bar Border Top " + tag, box.X1, box.X2, box.Y1, t, CLine);
                HLine(_root, "OI VP Bar Border Bottom " + tag, box.X1, box.X2, box.Y2 - t, t, CLine);
                VLine(_root, "OI VP Bar Border Left " + tag, box.X1, box.Y1, box.Y2, t, CLine);
                VLine(_root, "OI VP Bar Border Right " + tag, box.X2 - t, box.Y1, box.Y2, t, CLine);
            }
        }

        
        
        
        
        
        
        
        
        
        private static int _barHoverBar = -1, _barHoverCell = -1;
        private static Vector3 _barHoverScale0 = Vector3.one;
        private static Color _barHoverColor0 = Color.white;
        private static int _barHoverSibling0 = -1;
        private static RectTransform _barTipRt;
        private static Image _barTipBg;
        private static TextMeshProUGUI _barTipTxt;
        private static readonly List<RectTransform> _barTipLines = new List<RectTransform>();
        private static int _barTipShown;

        
        private static void BuildBarTip()
        {
            try
            {
                _barTipRt = null; _barTipBg = null; _barTipTxt = null; _barTipLines.Clear();
                var rt = RectOf(_root, "OI VP Bar Tip", new VotePanelV2Plan.Box(0f, 0f, 1f, 1f));
                if (rt == null) return;
                _barTipBg = VoteUiKit.Img(rt, VoteUiKit.Of(VoteBarHoverPlan.TipFill), null, false, false);
                if (_barTipBg != null) _barTipBg.raycastTarget = false;      
                
                List<Image> lines = FrameLines("OI VP Bar Tip Frame",
                    new VotePanelV2Plan.Box(0f, 0f, 1f, 1f), VoteBarHoverPlan.TipBorderW,
                    VoteUiKit.Of(VoteBarHoverPlan.TipBorder));
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i] == null) continue;
                    lines[i].raycastTarget = false;
                    _barTipLines.Add(lines[i].rectTransform);
                }
                var txtRt = VoteUiKit.Stretch("Text", rt);
                if (txtRt != null)
                {
                    _barTipTxt = VoteUiKit.Txt(txtRt, "", VoteBarHoverPlan.TipFontSize,
                        VoteUiKit.Of(VoteBarHoverPlan.TipBorder), ACenter, _font);
                    if (_barTipTxt != null) _barTipTxt.raycastTarget = false;    
                }
                rt.gameObject.SetActive(false);
                _barTipRt = rt;
            }
            catch (Exception e) { Warn("BuildBarTip 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        private static Image BarCellImage(int bar, int cell)
        {
            if (bar < 0 || bar >= _barCells.Count) return null;
            var list = _barCells[bar];
            if (list == null || cell < 0 || cell >= list.Count) return null;
            return list[cell];
        }

        



        private static void OnBarCellHover(int bar, int cell, bool on)
        {
            try
            {
                if (_barHoverBar == bar && _barHoverCell == cell && on) return;
                if (!on)
                {
                    if (_barHoverBar == bar && _barHoverCell == cell) RestoreBarHover();
                    return;
                }
                RestoreBarHover();                     
                Image img = BarCellImage(bar, cell);
                if (img == null) return;
                string text = BarTipText(bar, cell);
                if (string.IsNullOrEmpty(text)) return;   
                var rt = img.rectTransform;
                _barHoverBar = bar; _barHoverCell = cell;
                _barHoverScale0 = rt.localScale;
                _barHoverColor0 = img.color;
                _barHoverSibling0 = rt.GetSiblingIndex();
                rt.localScale = _barHoverScale0 * VoteBarHoverPlan.HoverScale;       
                img.color = VoteUiKit.Of(VoteBarHoverPlan.HoverGold);                
                rt.SetAsLastSibling();                                               
                ShowBarTip(bar, cell, text);
            }
            catch (Exception e) { Warn("OnBarCellHover 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        private static string BarTipText(int bar, int cell)
        {
            if (bar == 0)
            {
                int f = VoteFactionPlan.ParliamentFactionAt(cell, _barAtt);
                return VoteBarHoverPlan.ParliamentText(f);
            }
            int b = VoteFactionPlan.CourtBlocAt(cell, _barChief);
            return VoteBarHoverPlan.CourtText(b);
        }

        
        private static void RestoreBarHover()
        {
            try
            {
                if (_barHoverBar >= 0 && _barHoverCell >= 0)
                {
                    Image img = BarCellImage(_barHoverBar, _barHoverCell);
                    if (img != null)
                    {
                        var rt = img.rectTransform;
                        rt.localScale = _barHoverScale0;
                        img.color = _barHoverColor0;
                        if (_barHoverSibling0 >= 0) rt.SetSiblingIndex(_barHoverSibling0);
                    }
                }
                HideBarTip();
            }
            catch (Exception e) { Warn("RestoreBarHover 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
            finally { _barHoverBar = -1; _barHoverCell = -1; _barHoverSibling0 = -1; }
        }

        
        private static void ResetBarHover()
        {
            try { RestoreBarHover(); } catch { }
        }

        
        private static void ResetTierHover()
        {
            _tierHoverBg = -1;
            _tierHoverBtn = -1;
            
            _tierStateSig = null;
            
            _tierGateSig = null;
        }

        
        private static void HideBarTip()
        {
            try
            {
                if (_barTipRt != null && _barTipRt.gameObject.activeSelf) _barTipRt.gameObject.SetActive(false);
            }
            catch { }
        }

        



        private static void ShowBarTip(int bar, int cell, string text)
        {
            try
            {
                if (_barTipRt == null) BuildBarTip();
                if (_barTipRt == null) return;
                VotePanelV2Plan.Box box = bar == 0 ? _parlBarBox : _courtBarBox;
                int cells = bar == 0 ? VoteVisualPolish.ParliamentBarCells : VoteVisualPolish.CourtBarCells;
                VotePanelV2Plan.Box cb = VotePanelSelfPlan.BarCell(box, cells, cell, _pixelScale);
                float ax = (cb.X1 + cb.X2) * 0.5f, ay = (cb.Y1 + cb.Y2) * 0.5f;
                VotePanelV2Plan.Box tip = VoteBarHoverPlan.TipBox(ax, ay, text, VoteBarHoverPlan.AvoidBox());
                VoteUiKit.ApplyAnchors(_barTipRt, tip,
                    VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH);
                
                if (_barTipLines.Count == 4)
                {
                    VotePanelV2Plan.Box[] lb =
                    {
                        new VotePanelV2Plan.Box(tip.X1, tip.Y1, tip.X2, tip.Y1 + VoteBarHoverPlan.TipBorderW),
                        new VotePanelV2Plan.Box(tip.X1, tip.Y2 - VoteBarHoverPlan.TipBorderW, tip.X2, tip.Y2),
                        new VotePanelV2Plan.Box(tip.X1, tip.Y1, tip.X1 + VoteBarHoverPlan.TipBorderW, tip.Y2),
                        new VotePanelV2Plan.Box(tip.X2 - VoteBarHoverPlan.TipBorderW, tip.Y1, tip.X2, tip.Y2),
                    };
                    for (int i = 0; i < 4 && i < _barTipLines.Count; i++)
                        if (_barTipLines[i] != null)
                            VoteUiKit.ApplyAnchors(_barTipLines[i], lb[i],
                                VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH);
                }
                if (_barTipTxt != null) _barTipTxt.text = text;
                if (!_barTipRt.gameObject.activeSelf) _barTipRt.gameObject.SetActive(true);
                _barTipRt.SetAsLastSibling();          
                if (_barTipShown++ < 3)
                    _log.LogInfo("[OI][voteui][barhover] 悬停色块｜条=" + (bar == 0 ? "议会" : "法院")
                        + " 格=" + cell + " ⇒ 缩放×" + VoteBarHoverPlan.HoverScale.ToString("0.##", CultureInfo.InvariantCulture)
                        + " + 细金(208,208,80) + 置顶｜浮框=\"" + text + "\""
                        + " 盒=" + tip.X1.ToString("0.#") + ".." + tip.X2.ToString("0.#")
                        + " y " + tip.Y1.ToString("0.#") + ".." + tip.Y2.ToString("0.#")
                        + "（视口内=" + VoteBarHoverPlan.InViewport(tip)
                        + " · 压按钮=" + VotePanelV2Plan.Overlaps(tip, VoteBarHoverPlan.AvoidBox()) + "）");
            }
            catch (Exception e) { Warn("ShowBarTip 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        private static int?[] _barAtt;
        private static int _barChief;

        
        private static void BuildRight()
        {
            ArtBlock(_root, "OI VP Right Top", VotePanelSelfPlan.RightTopPanel, VoteVanillaSkin.Panel, CPanel,
                false, 1f, CPanelTint);
            ArtBlock(_root, "OI VP Right Bottom", VotePanelSelfPlan.RightBottomPanel, VoteVanillaSkin.Panel, CPanel,
                false, 1f, CPanelTint);
            PanelFrame("OI VP Right Top", VotePanelSelfPlan.RightTopPanel);
            
            
            
            
            
            
            
            
            if (VotePanelSelfPlan.PanelFrameGold("OI VP Right Bottom"))
            {
                PanelFrame("OI VP Right Bottom", VotePanelSelfPlan.RightBottomPanel,
                    VoteUiKit.Of(VotePanelSelfPlan.CourtPanelFrame,
                        VotePanelSelfPlan.CourtPanelFrameAlphaOuter),
                    VoteUiKit.Of(VotePanelSelfPlan.CourtPanelFrame,
                        VotePanelSelfPlan.CourtPanelFrameAlphaInner),
                    VotePanelSelfPlan.CourtPanelFrameW);
            }
            else
            {
                PanelFrame("OI VP Right Bottom", VotePanelSelfPlan.RightBottomPanel);
            }

            
            Label(_root, "OI VP Right Header", VotePanelSelfPlan.RightHeaderText,
                VotePanelSelfPlan.HeaderCourt, VoteVisualPolish.HeaderFontSize, CGold, ALeft,
                VoteVanillaSkin.TitleFont);
            HeaderRule("Right", VotePanelSelfPlan.RightTopPanel, VotePanelSelfPlan.RightHeader,
                VotePanelSelfPlan.HeaderCourt);
            
            
            bool showCaption = VotePanelSelfPlan.ShowCourtCaption;
            if (showCaption)
                Label(_root, "OI VP Right Caption", VotePanelSelfPlan.RightCaption,
                    VotePanelSelfPlan.CourtCaption, VoteVisualPolish.CaptionFontSize, CTextDim, ACenter);

            _courtDots.Clear();
            _courtDotRts.Clear();
            Sprite dot = VoteArt.CourtDot();
            for (int i = 0; i < VotePanelSelfPlan.CourtDotCount(); i++)
            {
                Image img = null;
                
                
                
                if (dot != null)
                    img = Block(_root, "OI VP Court Dot " + i, VotePanelSelfPlan.CourtDot(i),
                        Color.white, true, dot, true);
                else
                    img = Block(_root, "OI VP Court Dot " + i, VotePanelSelfPlan.CourtDot(i), CLineDim, true);
                _courtDots.Add(img);
                RectTransform drt = img != null ? img.rectTransform : null;
                _courtDotRts.Add(drt);
                if (drt != null)
                {
                    int seat = i;
                    VoteUiKit.AttachHover(drt, null, null, null, (on) => OnCourtDotHover(seat, on));
                }
            }
            if (dot == null) Warn("法院单点贴图缺失（vote_court_dot.png）⇒ 用小方块代替");

            
            
            
            
            
            
            
            
            
            {
                var chiefRt = RectOf(_root, "OI VP Court Chief Ring", VotePanelSelfPlan.CourtChiefRingBox());
                if (chiefRt != null)
                {
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    Sprite chiefSp = VoteArt.CourtChief();
                    bool chiefIsBadge = chiefSp != null;
                    if (!chiefIsBadge) chiefSp = VoteArt.RingRound();   
                    if (chiefSp != null)
                    {
                        var chiefRing = VoteUiKit.Img(chiefRt, Color.white, chiefSp, false, false, false);
                        if (chiefRing != null) chiefRing.raycastTarget = false;   
                    }
                    else
                    {
                        _log.LogWarning("[OI][voteui] 首席大法官标识贴图取不到（" + VoteArt2Plan.ChiefRes()
                            + " / " + VoteHoverPlan.ResRingRound + "）⇒ 那一席没有标识");
                    }
                    _log.LogInfo("[OI][voteui][courtart] 首席大法官标识｜贴图="
                        + (chiefIsBadge ? VoteArt2Plan.ChiefRes() : (VoteHoverPlan.ResRingRound + "（退化）"))
                        + "｜盒=" + VotePanelSelfPlan.CourtChiefRingSide.ToString("0.#", CultureInfo.InvariantCulture)
                        + "×" + VotePanelSelfPlan.CourtChiefRingSide.ToString("0.#", CultureInfo.InvariantCulture)
                        + "（第 " + VotePanelSelfPlan.ChiefJusticeDotIndex + " 席 · 同心 · 几何没动）"
                        + "｜原版金环叠不叠=" + VoteArt2Plan.ChiefStacksOldRing
                        + "（徽记自带环 ⇒ **不叠**）｜色=白（浅金实色，不 CGold 染）");
                }
                Block(_root, "OI VP Court Ruler Base", VotePanelSelfPlan.CourtRulerBaseBox(), CLineDim);
                int rTicks = VotePanelSelfPlan.CourtRulerTickCount();
                for (int k = 0; k < rTicks; k++)
                {
                    bool isTh = k == VotePanelSelfPlan.CourtRulerThresholdTick();
                    Block(_root, "OI VP Court Ruler Tick " + k, VotePanelSelfPlan.CourtRulerTickBox(k),
                        isTh ? CGold : CLineDim);
                }
                var ptrRt = RectOf(_root, "OI VP Court Ruler Pointer", VotePanelSelfPlan.CourtRulerPointerBox());
                if (ptrRt != null) { VoteUiKit.Img(ptrRt, CGold); VoteUiKit.RotateZ(ptrRt, 45f); }
                Label(_root, "OI VP Court Ruler Number", VotePanelSelfPlan.CourtRulerNumberBox(),
                    VoteUiData.CourtThreshold.ToString(CultureInfo.InvariantCulture),
                    VoteVisualPolish.CourtRulerNumberFontSize, CGold, ACenter);
            }

            _blocs.Clear();
            
            
            
            
            
            
            
            
            
            
            
            for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
            {
                var row = new BlocRow();
                VotePanelV2Plan.Box cell = VotePanelSelfPlan.CourtCell(b);
                
                row.Bg = ArtBlock(_root, "OI VP Court Cell " + b, cell, VoteVanillaSkin.Row, CRowBg,
                    true, 1f, CRowTint);

                
                
                
                
                Sprite porSp;
                bool realPortrait = false;
                {
                    bool usePor = VoteArt2Plan.UseCourtPortraits;      
                    Sprite rtSp = usePor ? VoteCourtPortrait.Runtime(b) : null;
                    float rtSide = 0f;
                    if (rtSp != null)
                    {
                        try { rtSide = Math.Min(rtSp.rect.width, rtSp.rect.height); } catch { rtSide = 0f; }
                    }
                    bool rtOk = VoteArt2Plan.CourtPortraitUsable(usePor, rtSp != null, rtSide);

                    Sprite embSp = null;
                    float embSide = 0f;
                    if (!rtOk)
                    {
                        embSp = usePor ? VoteArt.CourtPortrait(b) : null;   
                        if (embSp != null)
                        {
                            try { embSide = Math.Min(embSp.rect.width, embSp.rect.height); } catch { embSide = 0f; }
                        }
                    }
                    bool embOk = VoteArt2Plan.CourtPortraitUsable(usePor, embSp != null, embSide);

                    int src = VotePortraitPlan.Pick(usePor, rtOk, embOk);
                    realPortrait = VotePortraitPlan.IsRealPortrait(src);
                    row.PortraitSource = src;
                    porSp = src == VotePortraitPlan.SrcRuntime ? rtSp
                        : src == VotePortraitPlan.SrcEmbedded ? embSp
                        : VoteArt.CourtIcon(b);
                }
                row.PortraitIsReal = realPortrait;
                if (porSp != null)
                {
                    
                    
                    Color pc = realPortrait
                        ? new Color(VoteArt2Plan.CourtPortraitTintR, VoteArt2Plan.CourtPortraitTintG,
                            VoteArt2Plan.CourtPortraitTintB, 1f)
                        : Color.white;
                    row.Portrait = Block(_root, "OI VP Court Portrait " + b,
                        VotePanelSelfPlan.CourtCellPortrait(b), pc, false, porSp, true);
                }
                else
                {
                    Warn("法院仓 " + b + " 的肖像层两张贴图都取不到（" + VoteArt2Plan.CourtPortraitRes(b)
                        + " / " + VoteArt2Plan.CourtIconRes(b) + "）⇒ 这一格没有肖像");
                }
                
                {
                    bool vigOn = VoteArt2Plan.CourtPortraitVignetteOn;   
                    if (realPortrait && vigOn)
                    {
                        Sprite vg = VoteArt.Vignette();
                        if (vg != null)
                            row.Vignette = Block(_root, "OI VP Court Vignette " + b,
                                VotePanelSelfPlan.CourtCellPortrait(b), Color.white, false, vg, false);
                    }
                }
                
                row.Frame.AddRange(FrameLines("OI VP Court Frame " + b,
                    VotePanelSelfPlan.CourtCellFrame(b), VoteArt2Plan.CourtPortraitFrameW, CGoldDim));

                
                
                
                
                
                
                if (realPortrait)
                {
                    Sprite crest = VoteArt.CourtIcon(b);
                    if (crest != null)
                        row.Crest = Block(_root, "OI VP Court Crest " + b,
                            VotePanelSelfPlan.CourtCellCrest(b), Color.white, false, crest, true);
                    else
                        Warn("法院仓 " + b + " 的派系徽记贴图取不到（" + VoteArt2Plan.CourtIconRes(b) + "）⇒ 左上角没有徽记");
                }

                
                
                
                
                
                
                
                
                int captured = b;
                {
                    VotePanelV2Plan.Box db = VotePanelSelfPlan.CourtDealBox(b);
                    row.Deal = Block(_root, "OI VP Court Deal " + b, db,
                        VoteUiKit.Of(VotePanelSelfPlan.CourtDealFillNormal), true);
                    
                    
                    
                    
                    row.DealTxt = Label(_root, "OI VP Court Deal Text " + b,
                        VotePanelSelfPlan.CourtDealTextBox(b),
                        VotePanelSelfPlan.CourtDealText, VotePanelSelfPlan.CourtDealFontSize,
                        CChampagne, ACenter);
                    
                    if (row.DealTxt != null)
                    {
                        try { row.DealTxt.characterSpacing = VotePanelSelfPlan.CourtDealLetterSpacing; }
                        catch (Exception e) { Warn("「交涉」字距设置失败（已吞）: " + e.Message); }
                    }
                    
                    
                    
                    {
                        Sprite dealSp = VoteArt.DealIcon();
                        if (dealSp != null)
                        {
                            row.DealIcon = Block(_root, "OI VP Court Deal Icon " + b,
                                VotePanelSelfPlan.CourtDealIconBox(b), Color.white, false, dealSp, true);
                        }
                        else
                        {
                            Warn("「交涉」按钮图标取不到（" + VoteArtPlan.ResIconDeal + "）⇒ 按钮只剩文字");
                        }
                    }
                    row.DealFrame.AddRange(FrameLines("OI VP Court Deal Frame " + b, db,
                        VotePanelSelfPlan.CourtDealBorderW,
                        VoteUiKit.Of(VotePanelSelfPlan.CourtDealBorder,
                            VotePanelSelfPlan.CourtDealBorderAlphaNormal)));

                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    if (row.Deal != null)
                        VoteUiKit.AttachHover(row.Deal.rectTransform, null, null, null,
                            (on) => OnCourtDealHover(captured, on));
                }

                RectTransform rowRt = row.Bg != null ? row.Bg.rectTransform : null;
                if (rowRt != null)
                {
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    RectTransform ringHost = row.Portrait != null ? row.Portrait.rectTransform : rowRt;
                    row.Ring = VoteUiKit.RingImage(ringHost);       
                    VoteUiKit.AttachHover(rowRt, row.Ring, null, null, (on) => OnCourtBlocHover(captured, on));
                }
                _blocs.Add(row);
            }
        }

        
        private static void BuildSeal()
        {
            _sealRoot = RectOf(_root, VotePanelSelfPlan.SealRootName,
                new VotePanelV2Plan.Box(0f, 0f, VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH));
            if (_sealRoot == null) return;
            _sealLeft = BuildSealSide("Left", VotePanelSelfPlan.SealLeft, VotePanelV2Plan.SealLegislativeText,
                VotePanelSelfPlan.SealTapesLeft);
            _sealRight = BuildSealSide("Right", VotePanelSelfPlan.SealRight, VotePanelV2Plan.SealCourtText,
                VotePanelSelfPlan.SealTapesRight);
            try { _sealRoot.gameObject.SetActive(false); } catch { }
        }

        private static Transform BuildSealSide(string tag, VotePanelV2Plan.Box box, string text,
            VotePanelSelfPlan.SealTapeSpec[] tapes)
        {
            var side = RectOf(_sealRoot, VotePanelSelfPlan.SealSideName(tag),
                new VotePanelV2Plan.Box(0f, 0f, VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH));
            if (side == null) return null;
            Block(side, "OI VP Seal Veil " + tag, box, CVeil, true);

            
            
            
            
            Sprite tape = VoteArt.SealTape();
            if (tape != null)
            {
                int n = tapes == null ? 0 : tapes.Length;
                for (int i = 0; i < n; i++)
                {
                    VotePanelSelfPlan.SealTapeSpec spec = tapes[i];
                    VotePanelV2Plan.Box tb = VotePanelSelfPlan.SealTapeBox(spec, box);
                    var rt = RectOf(side, "OI VP Seal Tape " + tag + " " + i, tb);
                    if (rt == null) continue;
                    VoteUiKit.Img(rt, Color.white, tape, false, false);
                    VoteUiKit.RotateZ(rt, spec.AngleDeg);
                }
                _log.LogInfo("[OI][voteui][seal] 封条 " + tag + "：**" + n + " 条**斜带（每条角度/粗细不同，"
                    + "**已延长至框沿**）+ 上下 2 条 DANGER ZONE（也到框沿）");
            }
            else Warn("封条警示带贴图缺失（vote_seal_tape.png）");

            
            
            
            Sprite danger = VoteArt.SealDanger();
            if (danger != null)
            {
                Block(side, "OI VP Seal Danger Top " + tag,
                    VotePanelSelfPlan.SealDangerTop(box), Color.white, false, danger, true);
                Block(side, "OI VP Seal Danger Bottom " + tag,
                    VotePanelSelfPlan.SealDangerBottom(box), Color.white, false, danger, true);
            }

            
            
            var plate = VotePanelSelfPlan.SealPlate(box);
            Block(side, "OI VP Seal Plate " + tag, plate, CBg, false);
            bool sborder = VoteVisualPolish.SealPlateBorder;
            if (sborder)
            {
                float t = VoteVisualPolish.SealPlateBorderW;
                Block(side, "OI VP Seal Plate Border Top " + tag,
                    new VotePanelV2Plan.Box(plate.X1, plate.Y1, plate.X2, plate.Y1 + t), CSealBorder);
                Block(side, "OI VP Seal Plate Border Bottom " + tag,
                    new VotePanelV2Plan.Box(plate.X1, plate.Y2 - t, plate.X2, plate.Y2), CSealBorder);
                Block(side, "OI VP Seal Plate Border Left " + tag,
                    new VotePanelV2Plan.Box(plate.X1, plate.Y1, plate.X1 + t, plate.Y2), CSealBorder);
                Block(side, "OI VP Seal Plate Border Right " + tag,
                    new VotePanelV2Plan.Box(plate.X2 - t, plate.Y1, plate.X2, plate.Y2), CSealBorder);
            }
            
            
            Label(side, "OI VP Seal Text " + tag, plate, VoteVisualPolish.SealSpaced(text),
                VoteVisualPolish.SealTextFontSize, CSealText, ACenter);
            return side;
        }

        
        
        
        internal static void Refresh()
        {
            try
            {
                if (!_built || _root == null) return;
                string decree = _decree;
                if (string.IsNullOrEmpty(decree)) return;

                
                
                
                
                
                try { VoteSeed.EnsureSeeded(decree); } catch { }

                
                var att = new int?[VoteUiData.CellCount];
                for (int i = 0; i < att.Length; i++)
                    att[i] = VotePanel.ReadInt(VoteModelPlan.AttitudeVar(decree, i + 1));
                bool known = VoteModelPlan.AllKnown(att);
                int yes = VoteModelPlan.ParliamentYes(att);
                int? yesV = known ? (int?)yes : null;
                
                
                
                CourtOutcome courtCalc = new CourtOutcome();
                try { courtCalc = VoteCourt.Recompute(decree); } catch { }
                int? court = VotePanel.ReadInt(VotePanelPlan.CourtYesVar(decree));
                int? wealth = VotePanel.ReadWealthNow(false);   

                
                
                
                
                
                
                
                
                
                
                try { VoteGateCore.Recompute(decree, att, court); } catch { }

                
                
                
                
                
                string titleText = VotePanelSelfPlan.TitleFor(decree, OurDecrees.TitleOf(decree));
                
                
                if (_title != null)
                    _title.text = titleText;
                if (_titleShadow != null)
                    _titleShadow.text = titleText;

                
                if (_barLabels.Count > 0 && _barLabels[0] != null)
                    _barLabels[0].text = VotePanelPlan.ParliamentBarLabel(yesV);
                if (_barLabels.Count > 1 && _barLabels[1] != null)
                    _barLabels[1].text = VotePanelPlan.CourtBarLabel(court);
                
                
                if (_barThresholdLabels.Count > 0 && _barThresholdLabels[0] != null)
                    _barThresholdLabels[0].text =
                        VotePanelPlan.BarThresholdText(VotePanelPlan.ParliamentBar(yesV));
                if (_barThresholdLabels.Count > 1 && _barThresholdLabels[1] != null)
                    _barThresholdLabels[1].text =
                        VotePanelPlan.BarThresholdText(VotePanelPlan.CourtBar(court));
                LogThresholdOnce();
                
                
                
                int chiefBloc4 = ChiefBloc4();
                PaintBar(0, _parlBarBox, VotePanelPlan.ParliamentBar(yesV), att, chiefBloc4);
                PaintBar(1, _courtBarBox, VotePanelPlan.CourtBar(court), att, chiefBloc4);
                LogFactionBars(att, court, chiefBloc4);

                RefreshAttitudeRows(att);
                
                
                RefreshTierTexts();
                
                
                RefreshTierVisibility();
                
                
                RefreshTierStates();
                
                LogBarCellVerifyOnce();
                RefreshCourt(decree);
                RefreshBlocs(courtCalc);
                RefreshSeal(decree);
                RefreshParties();

                if (!_refreshLogged)
                {
                    _refreshLogged = true;
                    _log.LogInfo("[OI][voteui] 刷新｜D=" + VoteUiData.ShortDecree(decree)
                        + " 标题=" + titleText
                        + " 选中党团=" + (string.IsNullOrEmpty(_state.Group) ? "（默认态 · 未选任何党）" : _state.Group)
                        + " 选中派系=" + (_state.Cell < 0 ? "无" : VotePanelV2Plan.CellName(_state.Cell))
                        + " 议会票=" + (yesV.HasValue ? yesV.Value.ToString(CultureInfo.InvariantCulture) : "?")
                        + "/" + VoteModelPlan.ParliamentSeats
                        + " 门槛=" + VoteModelPlan.ParliamentThreshold
                        + " 法院合宪=" + (court.HasValue ? court.Value.ToString(CultureInfo.InvariantCulture) : "?")
                        + "/" + VoteUiData.CourtSeats
                        + " 财富=" + (wealth.HasValue ? wealth.Value.ToString(CultureInfo.InvariantCulture) : "?"));
                }
            }
            catch (Exception e) { Warn("Refresh 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        private static void PaintBar(int index, VotePanelV2Plan.Box box, VotePanelPlan.BarModel m,
            int?[] att, int chiefBloc4)
        {
            if (index < 0) return;
            
            
            _barAtt = att; _barChief = chiefBloc4;
            float w = box.W;
            bool segmented = VoteVisualPolish.BarCells;
            if (segmented && index < _barCells.Count)
            {
                var cells = _barCells[index];
                int filled = m.Known ? Math.Max(0, Math.Min(cells.Count, m.Filled)) : 0;
                Color fc = index < _barFillColors.Count ? _barFillColors[index] : CGreen;
                for (int i = 0; i < cells.Count; i++)
                {
                    if (cells[i] == null) continue;
                    Color c = CBarTrack;
                    if (i < filled)
                    {
                        
                        
                        
                        
                        
                        int f = index == 0
                            ? VoteFactionPlan.ParliamentFactionAt(i, att)   
                            : VoteFactionPlan.CourtBlocAt(i, chiefBloc4);    
                        c = f >= 0
                            ? VoteUiKit.Of(index == 0
                                ? VoteFactionPlan.FactionColor(f)
                                : VoteFactionPlan.CourtBlocColor(f))
                            : fc;
                    }
                    cells[i].color = c;
                }
            }
            if (index < _barTicks.Count && _barTicks[index] != null)
            {
                float tf = VotePanelSelfPlan.BarThresholdFraction(m);
                
                
                
                int cellsHere = index == 0 ? VoteVisualPolish.ParliamentBarCells
                                           : VoteVisualPolish.CourtBarCells;
                float tx = VotePanelSelfPlan.BarThresholdX(box, cellsHere, _pixelScale, tf) - 1f;
                var rt = _barTicks[index];
                VoteUiKit.ApplyAnchors(rt, new VotePanelV2Plan.Box(tx, box.Y1 - 6f, tx + 2f, box.Y2 + 6f),
                    VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH);
            }
        }

        

        private static int _chiefLast = -1;

        






        private static int ChiefBloc4()
        {
            bool? grecer = VotePanel.ReadBoolTri(VoteUiData.CourtChiefGrecer);
            bool? garaci = VotePanel.ReadBoolTri(VoteUiData.CourtChiefGaraci);
            bool? hawker = VotePanel.ReadBoolTri(VoteUiData.CourtChiefHawker);
            if (grecer.HasValue && garaci.HasValue && hawker.HasValue)
            {
                _chiefLast = VoteModelPlan.ChiefJusticeBloc4(grecer.Value, garaci.Value, hawker.Value);
                return _chiefLast;
            }
            
            return _chiefLast >= 0 ? _chiefLast : 0;
        }

        
        private static bool _thresholdLogged;

        



        private static void LogThresholdOnce()
        {
            if (_thresholdLogged) return;
            _thresholdLogged = true;
            try
            {
                var pBar = VotePanelPlan.ParliamentBar(null);
                var cBar = VotePanelPlan.CourtBar(null);
                VotePanelV2Plan.Box pBox = VotePanelSelfPlan.BarThresholdNumber(_parlBarBox,
                    VoteVisualPolish.ParliamentBarCells, _pixelScale,
                    VotePanelSelfPlan.BarThresholdFraction(pBar));
                VotePanelV2Plan.Box cBox = VotePanelSelfPlan.BarThresholdNumber(_courtBarBox,
                    VoteVisualPolish.CourtBarCells, _pixelScale,
                    VotePanelSelfPlan.BarThresholdFraction(cBar));
                _log.LogInfo("[OI][voteui][thresh] 门槛数字（金刻度正上方）｜议会 门槛=" + pBar.Threshold
                    + " 数字=\"" + VotePanelPlan.BarThresholdText(pBar) + "\""
                    + " 盒=" + pBox.X1.ToString("0.#") + ".." + pBox.X2.ToString("0.#")
                    + " 盒心x=" + ((pBox.X1 + pBox.X2) * 0.5f).ToString("0.#")
                    + " y=" + pBox.Y1.ToString("0.#") + ".." + pBox.Y2.ToString("0.#")
                    + "｜法院 门槛=" + cBar.Threshold
                    + " 数字=\"" + VotePanelPlan.BarThresholdText(cBar) + "\""
                    + " 盒=" + cBox.X1.ToString("0.#") + ".." + cBox.X2.ToString("0.#")
                    + " 盒心x=" + ((cBox.X1 + cBox.X2) * 0.5f).ToString("0.#")
                    + " y=" + cBox.Y1.ToString("0.#") + ".." + cBox.Y2.ToString("0.#")
                    + "｜字号=" + VoteVisualPolish.BarThresholdFontSize.ToString("0.#")
                    + " 字色=金｜条上标签=\"" + VotePanelPlan.ParliamentBarLabel(null)
                    + "\" / \"" + VotePanelPlan.CourtBarLabel(null) + "\"");
            }
            catch { }
        }

        private static bool _factionLogged;

        


        private static void LogFactionBars(int?[] att, int? court, int chiefBloc4)
        {
            if (_factionLogged) return;
            _factionLogged = true;
            try
            {
                int[] counts = VoteFactionPlan.FactionVoteCounts(att);
                int total = 0, segs = 0;
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < counts.Length; i++)
                {
                    total += counts[i];
                    if (counts[i] <= 0) continue;
                    segs++;
                    VotePanelV2Plan.Rgb c = VoteFactionPlan.FactionColors[i];
                    if (sb.Length > 0) sb.Append(" · ");
                    sb.Append(VoteFactionPlan.FactionShortNames[i]).Append(" ").Append(counts[i]).Append("格(")
                        .Append((c.R * 255f).ToString("0", CultureInfo.InvariantCulture)).Append(",")
                        .Append((c.G * 255f).ToString("0", CultureInfo.InvariantCulture)).Append(",")
                        .Append((c.B * 255f).ToString("0", CultureInfo.InvariantCulture)).Append(")");
                }
                int[] seats = VoteModelPlan.CourtSeatBlocs(chiefBloc4);
                int filledCourt = court.HasValue ? Math.Max(0, Math.Min(seats.Length, court.Value)) : 0;
                var csb = new System.Text.StringBuilder();
                for (int i = 0; i < filledCourt; i++)
                {
                    if (csb.Length > 0) csb.Append(",");
                    csb.Append(seats[i]);
                }
                _log.LogInfo("[OI][voteui][faction] 分段条按派系上色｜议会 段数=" + segs + " 合计=" + total
                    + "/" + VoteModelPlan.ParliamentSeats + " 门槛=" + VoteModelPlan.ParliamentThreshold + "｜"
                    + (sb.Length > 0 ? sb.ToString() : "（全暗：读不到态度）")
                    + "｜法院 合宪=" + (court.HasValue
                        ? court.Value.ToString(CultureInfo.InvariantCulture) : "?")
                    + "/" + VoteUiData.CourtSeats + " 首席仓=" + chiefBloc4
                    + " 已填仓序=[" + csb.ToString() + "]");
            }
            catch (Exception e) { Warn("LogFactionBars 异常: " + e.Message); }
        }

        










        private static void RefreshTierTexts()
        {
            try
            {
                int cell = _state.Cell;                    
                int[] tiers = VotePanelSelfPlan.Tiers();
                for (int i = 0; i < _tiers.Count; i++)
                {
                    var blk = _tiers[i];
                    int tier = i < tiers.Length ? tiers[i] : 0;
                    
                    if (blk.Pay != null) blk.Pay.text = VoteTierTextPlan.MainText(cell, tier);
                    
                    
                    
                    
                    
                    
                    if (blk.Icon != null)
                    {
                        string key = VoteArtPlan.IconKey(cell, tier);
                        if (!string.Equals(key, blk.IconKey, StringComparison.Ordinal))
                        {
                            Sprite sp = VoteArt.TierIcon(cell, tier);
                            if (sp != null)
                            {
                                blk.Icon.sprite = sp;
                                blk.Icon.color = VoteArtPlan.IsSelfColored(key) ? Color.white : CGold;
                                blk.IconKey = key;
                            }
                        }
                    }
                    
                    
                    
                }
            }
            catch (Exception e) { Warn("RefreshTierTexts 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        private static void RefreshTierStates()
        {
            try
            {
                string group = VotePanelSelfPlan.TierTargetGroup(_state);
                int? paid = null, wealth = null;
                
                if (!string.IsNullOrEmpty(_decree) && !string.IsNullOrEmpty(group))
                {
                    try { paid = VotePanel.ReadInt(VoteUiData.BribeVar(_decree, group)); } catch { }
                }
                
                
                
                try { wealth = VotePanel.ReadWealthNow(false); } catch { }
                bool alreadyPaid = VoteBribePlan.AlreadyPaid(paid);
                int[] tiers = VotePanelSelfPlan.Tiers();

                for (int i = 0; i < _tiers.Count; i++)
                {
                    var blk = _tiers[i];
                    int tier = i < tiers.Length ? tiers[i] : 0;
                    bool sel = tier == _tierSel;
                    
                    bool hovered = (_tierHoverBg == i || _tierHoverBtn == i);
                    
                    
                    bool poor = wealth.HasValue && tier > wealth.Value;
                    bool disabled = alreadyPaid || poor;

                    
                    for (int k = 0; k < blk.FrameThin.Count; k++)
                    {
                        var im = blk.FrameThin[k];
                        if (im == null) continue;
                        im.color = disabled ? CLineDim
                            : ((hovered && !sel) ? CChampagne : CCardFrameNormal);
                        if (im.enabled != !sel) im.enabled = !sel;
                    }
                    for (int k = 0; k < blk.FrameThick.Count; k++)
                    {
                        var im = blk.FrameThick[k];
                        if (im == null) continue;
                        if (im.enabled != sel) im.enabled = sel;
                    }
                    
                    if (blk.Wash != null && blk.Wash.enabled != sel) blk.Wash.enabled = sel;
                    if (blk.Badge != null && blk.Badge.enabled != sel) blk.Badge.enabled = sel;
                    if (blk.StampBar != null && blk.StampBar.enabled != sel) blk.StampBar.enabled = sel;
                    if (blk.HoverWash != null)
                    {
                        bool hwOn = hovered && !sel && !disabled;
                        if (blk.HoverWash.enabled != hwOn) blk.HoverWash.enabled = hwOn;
                    }
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    
                    if (blk.Choose != null && !blk.Choose.interactable)
                        blk.Choose.interactable = true;
                    if (blk.ChooseBg != null)
                        blk.ChooseBg.color = disabled ? Mul(blk.ChooseBgBase, 0.55f) : blk.ChooseBgBase;
                    if (blk.ChooseTxt != null) blk.ChooseTxt.color = disabled ? CTextDim : CChampagne;
                    
                    if (blk.Gain != null)
                    {
                        blk.Gain.text = (alreadyPaid && paid.HasValue && paid.Value == tier)
                            ? VotePanelSelfPlan.TierPaidLabel(tier)
                            : VotePanelSelfPlan.TierHeadLabel(tier);
                        blk.Gain.color = disabled ? CTextDim : CText;
                    }
                    if (blk.Pay != null) blk.Pay.color = disabled ? CTextDim : CChampagne;
                }

                
                
                
                {
                    string mask = "";
                    for (int i = 0; i < _tiers.Count; i++)
                    {
                        int t = i < tiers.Length ? tiers[i] : 0;
                        bool po = wealth.HasValue && t > wealth.Value;
                        mask += ((alreadyPaid || po) ? "禁" : "可");
                    }
                    string sig = "财富=" + (wealth.HasValue
                            ? wealth.Value.ToString(CultureInfo.InvariantCulture) : "读不到")
                        + " 已付=" + (paid.HasValue
                            ? paid.Value.ToString(CultureInfo.InvariantCulture) : "读不到")
                        + " 集团=" + (string.IsNullOrEmpty(group) ? "（无）" : group)
                        + " 视觉禁用/可点=" + mask;
                    if (sig != _tierStateSig && _tierStateLogs++ < 8)
                    {
                        _tierStateSig = sig;
                        _log.LogInfo("[OI][voteui][tierstate] 三档「选择」键｜**一律可点**（2.17.82 ·"
                            + " 禁用只改颜色）｜" + sig
                            + "｜付款由 `VoteBribePlan.CanPay` 判定（拒绝会写 `[bribe] ✘ 拒绝付款` 一行）");
                    }
                }
            }
            catch (Exception e) { Warn("RefreshTierStates 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        private static bool _barVerifyLogged;

        







        private static void LogBarCellVerifyOnce()
        {
            if (_barVerifyLogged) return;
            try
            {
                if (_canvasGo == null || _barCells.Count == 0) return;
                float sc = 0f;
                try { var cv = _canvasGo.GetComponent<Canvas>(); if (cv != null) sc = cv.scaleFactor; } catch { }
                float want = VotePanelSelfPlan.PixelScaleY(Screen.height);
                if (sc <= 0.001f || Math.Abs(sc - want) > 0.02f) return;   
                _barVerifyLogged = true;

                for (int idx = 0; idx < _barCells.Count; idx++)
                {
                    var cells = _barCells[idx];
                    if (cells == null || cells.Count == 0) continue;
                    float w0 = -1f, minW = float.MaxValue, maxW = float.MinValue;
                    int bad = 0, nulls = 0;
                    float leftMost = float.MaxValue, rightMost = float.MinValue;
                    var c = new Vector3[4];
                    for (int i = 0; i < cells.Count; i++)
                    {
                        var img = cells[i];
                        if (img == null) { nulls++; continue; }
                        var rt = img.rectTransform;
                        rt.GetWorldCorners(c);
                        float w = c[2].x - c[1].x;          
                        if (w0 < 0f) w0 = w;
                        if (Math.Abs(w - w0) > 0.01f) bad++;
                        if (w < minW) minW = w;
                        if (w > maxW) maxW = w;
                        if (c[0].x < leftMost) leftMost = c[0].x;
                        if (c[2].x > rightMost) rightMost = c[2].x;
                    }
                    _log.LogInfo("[OI][voteui][barcells:verify] " + (idx == 0 ? "Parliament" : "Court")
                        + "｜实测屏幕像素宽 min=" + minW.ToString("0.###") + " max=" + maxW.ToString("0.###")
                        + " 不一致=" + bad + "/" + cells.Count
                        + "｜整条 " + leftMost.ToString("0.#") + ".." + rightMost.ToString("0.#")
                        + " px｜canvas.scaleFactor=" + sc.ToString("0.###")
                        + " 横向比例=" + _pixelScale.ToString("0.###")
                        + (bad == 0 && nulls == 0 ? " ✓ 每格等宽" : " ✘ 还有不一致"));
                }
            }
            catch (Exception e) { Warn("LogBarCellVerifyOnce 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        private static Color Invert(Color c)
        {
            return new Color(1f - c.r, 1f - c.g, 1f - c.b, c.a);
        }

        












        private static Color Lift(Color c, float t = VoteVisualPolish.SelectedInkLift)
        {
            return new Color(c.r + (1f - c.r) * t, c.g + (1f - c.g) * t, c.b + (1f - c.b) * t, 1f);
        }

        








        private static Color SelBg(Color baseTint)
        {
            Color inv = Invert(baseTint);
            float t = VoteVisualPolish.SelectedBgLift;
            return new Color(inv.r + (1f - inv.r) * t, inv.g + (1f - inv.g) * t,
                             inv.b + (1f - inv.b) * t, inv.a);
        }

        




        private static string ColoredRowName(int cellIndex, bool sel)
        {
            string head, tail;
            VotePanelV2Plan.SplitRowName(cellIndex, out head, out tail);
            if (tail.Length == 0) return head;

            int grp = (cellIndex >= 0 && cellIndex < VoteUiData.Cells.Length)
                ? VotePanelV2Plan.PartyIndex(VoteUiData.Cells[cellIndex].Group) : -1;
            Color pc = grp >= 0 ? VoteUiKit.Of(VotePanelV2Plan.PartyColors[grp]) : CTextDim;
            Color fc = VoteUiKit.Of(VoteFactionPlan.FactionColor(cellIndex));
            
            
            
            
            if (sel) { pc = Lift(pc); fc = Lift(fc); }
            else { pc = Lift(pc, VoteVisualPolish.AttitudeInkLift); fc = Lift(fc, VoteVisualPolish.AttitudeInkLift); }
            return "<color=#" + ColorUtility.ToHtmlStringRGB(pc) + ">" + head + "</color> · <color=#"
                + ColorUtility.ToHtmlStringRGB(fc) + ">" + tail + "</color>";
        }

        private static void RefreshAttitudeRows(int?[] att)
        {
            int[] cells = VotePanelSelfPlan.VisibleCells(_state);
            int partyIdx = VotePanelV2Plan.PartyIndex(_state.Group);
            Color partyColor = partyIdx >= 0
                ? VoteUiKit.Of(VotePanelV2Plan.PartyColors[partyIdx]) : CLineDim;

            for (int r = 0; r < _attRows.Count; r++)
            {
                var row = _attRows[r];
                bool used = r < cells.Length;
                int ci = used ? cells[r] : -1;
                int? a = (ci >= 0 && ci < att.Length) ? att[ci] : null;
                bool selNow = used && ci == _state.Cell;

                
                if (row.Left != null) row.Left.text = used ? ColoredRowName(ci, selNow) : "";
                if (row.Badge != null) row.Badge.text = used ? VotePanelV2Plan.AttitudeBadge(a) : "";

                Color badgeColor = CTextDim;
                if (used && a.HasValue)
                {
                    int tone = VoteModelPlan.AttitudeTone(a.Value);
                    
                    
                    
                    
                    badgeColor = VoteUiKit.Of(VotePanelV2Plan.ToneColor(tone));
                }
                if (row.Bar != null) row.Bar.color = used ? partyColor : CLineDim;

                
                
                
                
                
                
                
                
                
                
                
                
                row.Cell = used ? ci : -1;
                if (row.Bloc != null)
                {
                    string bkey = used ? VoteBlocArtPlan.BlocKey(ci) : null;
                    if (bkey == null)
                    {
                        if (row.Bloc.enabled) row.Bloc.enabled = false;
                        row.BlocKey = null;
                    }
                    else
                    {
                        if (!string.Equals(bkey, row.BlocKey, StringComparison.Ordinal) || row.Bloc.sprite == null)
                        {
                            Sprite bsp = VoteArt.BlocIcon(ci);
                            if (bsp != null) { row.Bloc.sprite = bsp; row.BlocKey = bkey; }
                        }
                        if (row.Bloc.sprite != null)
                        {
                            row.Bloc.color = BlocInk(selNow, row.Hover);
                            if (!row.Bloc.enabled) row.Bloc.enabled = true;
                        }
                    }
                }

                
                
                
                
                
                if (row.Left != null) row.Left.color = Color.white;         
                
                if (row.Badge != null)
                    row.Badge.color = selNow ? Lift(badgeColor) : Lift(badgeColor, VoteVisualPolish.AttitudeInkLift);

                
                
                if (row.Bg != null)
                {
                    Color bg = Tint(VoteVanillaSkin.Row, 1.0f, CRowBgAlt);
                    
                    row.Bg.color = selNow ? SelBg(bg) : bg;
                }
            }
        }

        
        
        
        
        
        
        
        
        
        private static void SetAttBlocHover(int slot, bool on)
        {
            try
            {
                if (slot < 0 || slot >= _attRows.Count) return;
                var row = _attRows[slot];
                row.Hover = on;
                if (row.Bloc == null || !row.Bloc.enabled) return;
                bool sel = row.Cell >= 0 && row.Cell == _state.Cell;
                row.Bloc.color = BlocInk(sel, on);
            }
            catch (Exception e) { Warn("SetAttBlocHover 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        




        private static Color BlocInk(bool selected, bool hover)
        {
            float k = VoteBlocArtPlan.Brightness(selected, hover);
            return new Color(k, k, k, 1f);
        }

        private static void RefreshCourt(string decree)
        {
            int chief = ChiefBloc4();
            
            _courtSeatBlocs = VoteModelPlan.CourtSeatBlocs(chief);
            PaintCourtDots();
        }

        



        private static void PaintCourtDots()
        {
            try
            {
                for (int i = 0; i < _courtDots.Count; i++)
                {
                    var img = _courtDots[i];
                    if (img == null) continue;
                    int b = (i < _courtSeatBlocs.Length) ? _courtSeatBlocs[i] : 0;
                    if (b < 0 || b >= VotePanelV2Plan.BlocColors.Length) b = 0;
                    Color c = VoteUiKit.Of(VotePanelV2Plan.BlocColors[b]);
                    if (_courtHoverBloc >= 0 && b == _courtHoverBloc) c = Lift(c);
                    img.color = c;
                }
            }
            catch (Exception e) { Warn("PaintCourtDots 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        
        
        
        
        
        
        
        
        
        
        private static void OnCourtBlocHover(int bloc, bool on)
        {
            SetCourtHoverBloc(on ? bloc : (_courtHoverBloc == bloc ? -1 : _courtHoverBloc));
        }

        
        
        
        
        
        
        
        
        
        
        private static void OnCourtDealHover(int bloc, bool on)
        {
            SetCourtDealHoverBloc(on ? bloc
                : (_courtDealHoverBloc == bloc ? -1 : _courtDealHoverBloc));
        }

        
        private static void SetCourtDealHoverBloc(int bloc)
        {
            if (_courtDealHoverBloc == bloc) return;
            _courtDealHoverBloc = bloc;
            try
            {
                
                
                
                if (VotePanelSelfPlan.CourtDealHoverClearsCell(_courtHoverBloc, bloc))
                    SetCourtHoverBloc(-1);
                PaintCourtDeal();
                if (_courtDealHoverShown++ < 3)
                    _log.LogInfo("[OI][voteui][court-deal-hover] 悬停「" + VotePanelSelfPlan.CourtDealText
                        + "」按钮｜按钮仓=" + _courtDealHoverBloc + "（-1 = 无）｜整格悬停="
                        + _courtHoverBloc + "（-1 = 无）｜Hover 亮 "
                        + VotePanelSelfPlan.CourtHoverLitCount(
                            new VotePanelSelfPlan.CourtHoverPair
                            {
                                CellHoverBloc = _courtHoverBloc,
                                DealHoverBloc = _courtDealHoverBloc
                            }, 2)
                        + " 格 · 圈亮 "
                        + VotePanelSelfPlan.CourtHoverLitCount(
                            new VotePanelSelfPlan.CourtHoverPair
                            {
                                CellHoverBloc = _courtHoverBloc,
                                DealHoverBloc = _courtDealHoverBloc
                            }, 0) + " 格");
            }
            catch (Exception e)
            {
                Warn("SetCourtDealHoverBloc 异常（已吞）: " + e.GetType().Name + " " + e.Message);
            }
        }

        private static int _courtDealHoverShown;

        private static void OnCourtDotHover(int seat, bool on)
        {
            int b = (seat >= 0 && seat < _courtSeatBlocs.Length) ? _courtSeatBlocs[seat] : -1;
            if (b < 0) return;
            SetCourtHoverBloc(on ? b : (_courtHoverBloc == b ? -1 : _courtHoverBloc));
        }

        private static void SetCourtHoverBloc(int bloc)
        {
            if (_courtHoverBloc == bloc) return;
            _courtHoverBloc = bloc;
            try
            {
                
                
                if (VotePanelSelfPlan.CourtCellHoverClearsDeal(bloc, _courtDealHoverBloc))
                    _courtDealHoverBloc = -1;
                for (int b = 0; b < _blocs.Count; b++)
                {
                    var ring = _blocs[b].Ring;
                    if (ring == null) continue;
                    
                    
                    
                    bool on = b == _courtHoverBloc;
                    if (ring.enabled != on) ring.enabled = on;
                }
                PaintCourtDots();           
                PaintCourtCellFrames();     
                if (_courtHoverShown++ < 3)
                    _log.LogInfo("[OI][voteui][court-hover] 悬停联动｜仓=" + _courtHoverBloc
                        + "（-1 = 无）｜点阵 " + _courtDots.Count + " 席 · 席位→仓表="
                        + string.Join(",", Array.ConvertAll(_courtSeatBlocs, x => x.ToString(CultureInfo.InvariantCulture))));
            }
            catch (Exception e) { Warn("SetCourtHoverBloc 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        private static int _courtHoverShown;

        private static void RefreshBlocs(CourtOutcome co)
        {
            for (int b = 0; b < _blocs.Count && b < VotePanelV2Plan.BlocColors.Length; b++)
            {
                
                _courtHigh[b] = CourtBlocHighTurnout(co, b);
                
                
                
                
            }
            PaintCourtCellFrames();
        }

        



        private static bool CourtBlocHighTurnout(CourtOutcome co, int bloc)
        {
            try
            {
                
                if (!co.Complete || co.BlocYes == null) return false;
                if (bloc < 0 || bloc >= co.BlocYes.Length) return false;
                if (bloc < 0 || bloc >= VoteModelPlan.CourtBloc4Seats.Length) return false;
                return co.BlocYes[bloc] >= VoteModelPlan.CourtBloc4Seats[bloc];
            }
            catch { return false; }
        }

        
        private static readonly bool[] _courtHigh = new bool[VoteModelPlan.CourtBloc4Count];

        



        private static void PaintCourtCellFrames()
        {
            try
            {
                for (int b = 0; b < _blocs.Count; b++)
                {
                    bool hi = (b < _courtHigh.Length && _courtHigh[b]) || _courtHoverBloc == b;
                    Color c = hi ? CChampagne : CGoldDim;
                    var fr = _blocs[b].Frame;
                    for (int k = 0; k < fr.Count; k++)
                        if (fr[k] != null) fr[k].color = c;
                }
                
                PaintCourtDeal();
            }
            catch (Exception e) { Warn("PaintCourtCellFrames 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        
        
        
        
        
        
        
        
        
        
        private static readonly bool[] _courtDealEnabled = new bool[VoteModelPlan.CourtBloc4Count];

        
        private static bool CourtDealEnabled(int b)
        {
            if (b < 0) return false;
            if (b >= _courtDealEnabled.Length) return VotePanelSelfPlan.CourtDealDefaultEnabled;
            return _courtDealEnabled[b];
        }

        
        private static void PaintCourtDeal()
        {
            for (int b = 0; b < _blocs.Count; b++)
            {
                var row = _blocs[b];
                if (row.Deal == null && row.DealTxt == null && row.DealIcon == null
                    && row.DealFrame.Count == 0) continue;
                
                
                
                var st = VotePanelSelfPlan.CourtDealStateForHover(b, _courtHoverBloc, _courtDealHoverBloc,
                    CourtDealEnabled(b));
                float a = VotePanelSelfPlan.CourtDealAlpha(st);
                if (row.Deal != null)
                    row.Deal.color = VoteUiKit.Of(VotePanelSelfPlan.CourtDealFill(st), a);
                Color bd = VoteUiKit.Of(VotePanelSelfPlan.CourtDealBorder,
                    VotePanelSelfPlan.CourtDealBorderAlpha(st) * a);
                for (int k = 0; k < row.DealFrame.Count; k++)
                    if (row.DealFrame[k] != null) row.DealFrame[k].color = bd;
                if (row.DealTxt != null)
                {
                    Color ink = CChampagne; ink.a = a;
                    row.DealTxt.color = ink;
                }
                
                if (row.DealIcon != null)
                {
                    Color ic = Color.white; ic.a = a;
                    row.DealIcon.color = ic;
                }
            }
        }

        private static void RefreshParties()
        {
            for (int i = 0; i < _parties.Count; i++)
            {
                string code = VotePanelV2Plan.PartyCodesNames[i, 0];
                var row = _parties[i];
                bool sel = string.Equals(code, _state.Group, StringComparison.Ordinal);

                
                
                
                
                if (row.Bg != null)
                {
                    Color bg = Tint(VoteVanillaSkin.Row, 1.0f, CRowBgAlt);
                    
                    row.Bg.color = sel ? SelBg(bg) : bg;
                }
                
                if (row.Name != null)
                {
                    int pidx = VotePanelV2Plan.PartyIndex(code);
                    if (pidx >= 0)
                    {
                        Color pc = VoteUiKit.Of(VotePanelV2Plan.PartyColors[pidx]);
                        row.Name.color = sel ? Lift(pc) : pc;
                    }
                }
            }
        }

        private static void RefreshSeal(string decree)
        {
            if (_sealRoot == null) return;
            
            
            
            bool? stronger = VotePanel.ReadBoolTri("BaseGame.Policy_Law_Decree_Stronger");
            bool? defaultLaw = VotePanel.ReadBoolTri("BaseGame.Policy_Law_Decree_Default");
            bool? weaker = VotePanel.ReadBoolTri("BaseGame.Policy_Law_Decree_Weaker");
            if (!stronger.HasValue || !defaultLaw.HasValue || !weaker.HasValue) return;
            var seal = VotePanelV2Plan.PlanSeal(stronger.Value, defaultLaw.Value, weaker.Value);

            bool any = seal.SealLegislative || seal.SealCourt;
            try
            {
                if (_sealRoot.gameObject.activeSelf != any) _sealRoot.gameObject.SetActive(any);
            }
            catch { }
            if (_sealLeft != null)
            {
                try { if (_sealLeft.gameObject.activeSelf != seal.SealLegislative) _sealLeft.gameObject.SetActive(seal.SealLegislative); }
                catch { }
            }
            if (_sealRight != null)
            {
                try { if (_sealRight.gameObject.activeSelf != seal.SealCourt) _sealRight.gameObject.SetActive(seal.SealCourt); }
                catch { }
            }
            
            
            
            
            string sig = stronger + "/" + defaultLaw + "/" + weaker + "⇒" + seal.Label
                       + "/" + seal.SealLegislative + "/" + seal.SealCourt;
            if (!string.Equals(sig, _sealSig, StringComparison.Ordinal))
            {
                _sealSig = sig;
                _log.LogInfo("[OI][voteui][seal] Stronger=" + stronger + " Default=" + defaultLaw
                    + " Weaker=" + weaker + " ⇒ 档位=" + seal.Label
                    + " 左封=" + seal.SealLegislative + " 右封=" + seal.SealCourt);
            }
        }

        private static string _sealSig;

        
        
        
        private static void OnPartyChosen(string group)
        {
            try
            {
                
                
                ResetBarHover();
                ResetTierHover();
                _state = VotePanelSelfPlan.ChooseParty(_state, group);
                _tierSel = -1;   
                
                _log.LogInfo("[OI][voteui] 点党团 ⇒ "
                    + (string.IsNullOrEmpty(_state.Group) ? "（取消选择 = 默认大国旗态）" : _state.Group)
                    + "（中栏派系行 " + VotePanelSelfPlan.VisibleCells(_state).Length + " 行 · 2×2 派系栏="
                    + (VotePanelSelfPlan.ShowFactionGrid(_state) ? "展开" : "隐藏")
                    + " · 大国旗=" + (VotePanelSelfPlan.ShowBigFlag(_state) ? "开" : "让位")
                    + " · 底栏=" + (VotePanelSelfPlan.ShowSceneBand(_state) ? "议会场景图（框在）"
                        : (VotePanelSelfPlan.ShowTierBlocks(_state) ? "贿赂按钮组（框在）" : "隐藏"))
                    + " · 底栏框=" + (VotePanelSelfPlan.ShowBandFrame(_state) ? "开" : "隐藏") + "）");
                Refresh();
            }
            catch (Exception e) { Warn("OnPartyChosen 异常: " + e.Message); }
        }

        private static void OnAttitudeRowChosen(int slot)
        {
            try
            {
                _state = VotePanelSelfPlan.ChooseCell(_state, slot);
                if (_state.Cell < 0) return;
                _tierSel = -1;   
                ResetTierHover();   
                _log.LogInfo("[OI][voteui] 点派系 ⇒ " + VotePanelV2Plan.CellName(_state.Cell)
                    + "（下方三档 = 付 1/2/4 财富 → 态度 +1/+2/+4）");
                Refresh();
            }
            catch (Exception e) { Warn("OnAttitudeRowChosen 异常: " + e.Message); }
        }

        




        private static void OnTierCardHover(int blockIndex, bool on, bool fromButton)
        {
            try
            {
                if (fromButton)
                    _tierHoverBtn = on ? blockIndex
                        : (_tierHoverBtn == blockIndex ? -1 : _tierHoverBtn);
                else
                    _tierHoverBg = on ? blockIndex
                        : (_tierHoverBg == blockIndex ? -1 : _tierHoverBg);
                RefreshTierStates();
            }
            catch (Exception e) { Warn("OnTierCardHover 异常: " + e.Message); }
        }

        private static void OnTierChosen(int tier)
        {
            try
            {
                string group = VotePanelSelfPlan.TierTargetGroup(_state);
                
                
                
                if (string.IsNullOrEmpty(group))
                {
                    _log.LogInfo("[OI][voteui] 点「选择」被忽略：还没选党团（默认态 · 三档卡是隐藏的）");
                    return;
                }
                
                
                
                
                
                
                
                
                
                
                
                
                int? wealthNow = VotePanel.ReadWealthNow(true);
                if (!VoteBribePlan.Affordable(wealthNow, tier))
                {
                    LogTierGateOnce(wealthNow, tier);
                    return;
                }
                
                
                
                
                
                
                
                _log.LogInfo("[OI][voteui] 点「选择」⇒ G=" + group + " 档位=" + tier
                    + "（" + VotePanelSelfPlan.TierPayLabel(tier) + " → " + VotePanelSelfPlan.TierGainLabel(tier) + "）");
                VotePanel.BribeTierChosen(group, tier);
                {
                    int? paidNow = null;
                    try
                    {
                        if (!string.IsNullOrEmpty(_decree))
                            paidNow = VotePanel.ReadInt(VoteUiData.BribeVar(_decree, group));
                    }
                    catch { }
                    _tierSel = (paidNow.HasValue && paidNow.Value != tier) ? -1 : tier;
                }
                Refresh();
            }
            catch (Exception e) { Warn("OnTierChosen 异常: " + e.Message); }
        }

        




        private static void LogTierGateOnce(int? wealth, int tier)
        {
            try
            {
                string sig = "财富=" + (wealth.HasValue
                        ? wealth.Value.ToString(CultureInfo.InvariantCulture) : "读不到")
                    + " 档位=" + tier.ToString(CultureInfo.InvariantCulture);
                if (sig == _tierGateSig || _tierGateLogs >= 3) return;
                _tierGateSig = sig;
                _tierGateLogs++;
                _log.LogInfo("[OI][voteui] 点「选择」**静默**（财富 < 档位）｜" + sig
                    + " ⇒ 不执行任何操作（2.17.83 · 人类：「大于等于则扣除，反之不执行任何操作」）");
            }
            catch { }
        }

        private static void OnFinish()
        {
            try
            {
                _log.LogInfo("[OI][voteui] Finish 被点 ⇒ 关表决面板并回总统令面板");
                VotePanel.CloseBallotFromUi();
            }
            catch (Exception e) { Warn("OnFinish 异常: " + e.Message); }
        }
    }
}
