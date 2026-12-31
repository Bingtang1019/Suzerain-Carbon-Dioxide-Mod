using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using UnityEngine;

namespace Oikonomia
{
    









































    internal static class VotePanel
    {
        internal const string BusOwner = "Oikonomia.VotePanel";

        
        private const int BusPrio = 640;

        private static ManualLogSource _log;
        private static Assembly _asm;
        private static Type _panelsType;
        private static Type _panelType;
        private static Type _edmType;

        private static object _voteData;      
        private static MethodInfo _setupM;

        
        
        
        private sealed class PanelRuntime
        {
            internal string Kind;                 
            internal object Clone;                
            internal Transform MirrorRoot;        
            internal Transform MirrorContainer;   
            internal Transform EntryHost;         
            internal object EntryRow;             
            internal Transform RowsHost;          
            internal Transform ApprovalColumn;    
            internal Transform StateInfo;         
            internal Transform PageRoot;          
            internal object CloseButton;          
            internal object InfoButton;           
            internal readonly List<object> BribeRows = new List<object>();   
            internal readonly List<object> BarCells = new List<object>();    
            internal readonly List<object> BarLabels = new List<object>();   
            internal readonly List<List<object>> RowBars = new List<List<object>>();  

            
        }

        private static readonly PanelRuntime _decreeRt = new PanelRuntime { Kind = "decree" };
        private static readonly PanelRuntime _ballotRt = new PanelRuntime { Kind = "ballot" };

        
        private static object _ballotDecree;

        
        private static bool _bribeDialogOpen;

        







        private static int _dialogClosedFrame = -1;

        private static bool _loggedOnce;
        private static bool _ballotLoggedOnce;
        private static bool _v2Logged;
        private static bool _v2SealLogged;
        private static bool _bribeLogged;
        private static bool _ballotTextLogged;
        private static int _warned;

        
        
        
        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            _asm = asm;
            try { VoteArt.Install(log); } catch { }
            
            
            try { VoteCourtPortrait.Install(asm, log); } catch { }
            
            try { VoteUiKit.Install(log); } catch { }
            
            try { VoteVanillaSkin.Install(log); } catch { }
            
            try { VoteHoverFx.Install(log); } catch { }
            try { VotePanelSelfUi.Install(log); } catch { }
            try
            {
                EconomyPatches.EnsurePatchBus();
                _panelsType = Reflect.FindType(asm, "Panels");
                _panelType = Reflect.FindType(asm, "OneTimeDecreesPanel");
                _edmType = Reflect.FindType(asm, "EntityDataManager");
                if (_panelsType == null || _panelType == null)
                {
                    miss++;
                    log.LogWarning("[OI][votepanel] ✘ Panels / OneTimeDecreesPanel 类型未找到 ⇒ 表决面板不启用");
                    return;
                }

                
                
                var showDetails = Reflect.FindMethod(_panelType, "ShowDecreeDetails");
                if (showDetails != null)
                {
                    try
                    {
                        EconomyPatches.BusPost(harmony, BusOwner, showDetails, BusPrio,
                            ctx => Post_ShowDecreeDetails(ctx));
                        ok++;
                    }
                    catch (Exception e)
                    {
                        miss++;
                        log.LogWarning("[OI][votepanel] ✘ 订阅 ShowDecreeDetails 失败: " + e.Message);
                    }
                }
                else
                {
                    miss++;
                    log.LogWarning("[OI][votepanel] ✘ OneTimeDecreesPanel.ShowDecreeDetails 未找到"
                        + " ⇒ 镜像列/合计行/贿赂行都不会生效（面板能打开，但 10 张卡全在左列）");
                }

                
                var onCancel = Reflect.FindMethod(_panelsType, "OnCancel");
                if (onCancel != null)
                {
                    try
                    {
                        EconomyPatches.BusPost(harmony, BusOwner, onCancel, BusPrio, ctx => Post_OnCancel());
                        ok++;
                    }
                    catch (Exception e)
                    {
                        miss++;
                        log.LogWarning("[OI][votepanel] ✘ 订阅 Panels.OnCancel 失败: " + e.Message);
                    }
                }
                else
                {
                    miss++;
                    log.LogWarning("[OI][votepanel] ✘ Panels.OnCancel 未找到 ⇒ ESC 关不掉表决面板");
                }

                
                var onBack = Reflect.FindMethod(_panelType, "OnBackButtonClick");
                if (onBack != null)
                {
                    try
                    {
                        EconomyPatches.BusPreCtl(harmony, BusOwner, onBack, BusPrio, ctx => Pre_OnBackButtonClick(ctx));
                        ok++;
                    }
                    catch (Exception e)
                    {
                        miss++;
                        log.LogWarning("[OI][votepanel] ✘ 订阅 OneTimeDecreesPanel.OnBackButtonClick 失败: " + e.Message);
                    }
                }
                else
                {
                    miss++;
                    log.LogWarning("[OI][votepanel] ✘ OneTimeDecreesPanel.OnBackButtonClick 未找到"
                        + " ⇒ 表决面板的返回键会走原版语义（回空的列表页）");
                }

                
                
                
                var rowType = Reflect.FindType(asm, "TemplateDecree");
                var onRowClick = rowType == null ? null : Reflect.FindMethod(rowType, "OnDecreeClick");
                if (onRowClick != null)
                {
                    try
                    {
                        EconomyPatches.BusPreCtl(harmony, BusOwner, onRowClick, BusPrio, ctx => Pre_OnDecreeRowClick(ctx));
                        ok++;
                    }
                    catch (Exception e)
                    {
                        miss++;
                        log.LogWarning("[OI][votepanel] ✘ 订阅 TemplateDecree.OnDecreeClick 失败: " + e.Message);
                    }
                }
                else
                {
                    miss++;
                    log.LogWarning("[OI][votepanel] ✘ TemplateDecree.OnDecreeClick 未找到"
                        + " ⇒ 入口行与贿赂行点了不会有反应（行本身仍在）");
                }

                
                
                
                var cpType = Reflect.FindType(asm, "ConfirmationPanel");
                var cpCancel = cpType == null ? null : Reflect.FindMethod(cpType, "OnCancel");
                if (cpCancel != null)
                {
                    try
                    {
                        EconomyPatches.BusPreCtl(harmony, BusOwner, cpCancel, BusPrio,
                            ctx => Pre_ConfirmationPanelOnCancel(ctx));
                        ok++;
                    }
                    catch (Exception e)
                    {
                        miss++;
                        log.LogWarning("[OI][votepanel] ✘ 订阅 ConfirmationPanel.OnCancel 失败: " + e.Message);
                    }
                }
                else
                {
                    miss++;
                    log.LogWarning("[OI][votepanel] ✘ ConfirmationPanel.OnCancel 未找到"
                        + " ⇒ ESC 只靠 data.buttonAction_1=null 兜底（§3.1-b 方案 A）");
                }

                log.LogInfo("[OI][votepanel] 已安装：ShowDecreeDetails postfix（镜像列 + 法官卡 reparent + 入口行）"
                    + " · Panels.OnCancel postfix（ESC 路由）· OnBackButtonClick control-prefix（表决面板返回键）"
                    + " · TemplateDecree.OnDecreeClick control-prefix（入口行 + 贿赂行）"
                    + " · ConfirmationPanel.OnCancel control-prefix（ESC 关框不扣款）· prio=" + BusPrio);

                
                try
                {
                    var bErrs = VoteBribePlan.SelfCheck();
                    log.LogInfo("[OI][votepanel][bribe] 自证："
                        + (bErrs.Count == 0
                            ? "全过（5 集团 · 11 格除 USP-U 各被覆盖 1 次 · 法院封顶 {2,1,1} · 三档 {1,2,4}）"
                            : ("✘ " + string.Join(" | ", bErrs.ToArray()))));
                }
                catch (Exception eSelf) { log.LogWarning("[OI][votepanel][bribe] 自证异常：" + eSelf.Message); }
            }
            catch (Exception e)
            {
                miss++;
                try { log.LogWarning("[OI][votepanel] Install 异常（已隔离，本体不受影响）：" + e.GetType().Name + ": " + e.Message); }
                catch { }
            }
        }

        
        
        
        internal static bool Show(bool byUser)
        {
            try
            {
                if (!EnsureClone(byUser)) return false;

                
                HideOtherPanels(_decreeRt);

                if (IsShowing(_decreeRt.Clone)) Reflect.Call0(_decreeRt.Clone, "Hide");
                if (!SetupPanel(_decreeRt)) return false;

                bool shown = IsShowing(_decreeRt.Clone);
                if (shown)
                {
                    if (!_loggedOnce)
                    {
                        _loggedOnce = true;
                        _log.LogInfo("[OI][votepanel] 总统令面板已显示｜cloneId=" + IdOf(_decreeRt.Clone)
                            + " data=" + NameOf(_voteData)
                            + " 镜像列=" + (IsUnityNull(_decreeRt.MirrorContainer) ? "未建" : "在位"));
                    }
                    return true;
                }

                
                ResetRuntime(_decreeRt);
                WarnOnce("总统令面板 Setup 后 isShowing=False（丢弃并重建）");
                if (!EnsureClone(byUser)) return false;
                if (IsShowing(_decreeRt.Clone)) Reflect.Call0(_decreeRt.Clone, "Hide");
                if (!SetupPanel(_decreeRt)) return false;
                bool shown2 = IsShowing(_decreeRt.Clone);
                if (shown2) _log.LogInfo("[OI][votepanel] 重建后已显示｜cloneId=" + IdOf(_decreeRt.Clone));
                return shown2;
            }
            catch (Exception e)
            {
                WarnOnce("Show 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        private static bool SetupPanel(PanelRuntime rt)
        {
            if (_setupM == null) _setupM = Reflect.FindMethod(_panelType, "Setup");
            if (_setupM == null) { WarnOnce("SetupPanel: 面板类型上没有 Setup"); return false; }
            int scope = OurDecrees.BeginPanelScope();
            try { _setupM.Invoke(rt.Clone, new object[] { _voteData, null }); }
            finally { OurDecrees.EndPanelScope(); }
            return true;
        }

        private static void ResetRuntime(PanelRuntime rt)
        {
            rt.Clone = null;
            rt.MirrorRoot = null;
            rt.MirrorContainer = null;
            rt.EntryHost = null;
            rt.EntryRow = null;
            rt.RowsHost = null;
            rt.ApprovalColumn = null;
            rt.StateInfo = null;
            rt.PageRoot = null;
            rt.CloseButton = null;
            rt.InfoButton = null;
            rt.BribeRows.Clear();
            rt.BarCells.Clear();
            rt.BarLabels.Clear();
            rt.RowBars.Clear();
        }

        
        private static void HideOtherPanels(PanelRuntime opening)
        {
            try
            {
                
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels != null)
                {
                    var vanilla = Reflect.Prop(panels, "OneTimeDecreesPanel");
                    if (!IsUnityNull(vanilla) && IsShowing(vanilla)) Reflect.Call0(vanilla, "Hide");
                }
                
                PanelRuntime other = ReferenceEquals(opening, _decreeRt) ? _ballotRt : _decreeRt;
                if (!IsUnityNull(other.Clone) && IsShowing(other.Clone)) Reflect.Call0(other.Clone, "Hide");
            }
            catch (Exception e) { WarnOnce("HideOtherPanels 异常: " + e.Message); }
        }

        private static bool EnsureClone(bool byUser)
        {
            if (!IsUnityNull(_decreeRt.Clone)) return true;
            ResetRuntime(_decreeRt);
            try
            {
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels == null) { WarnOnce("EnsureClone: Panels.Instance 还没建好"); return false; }

                if (IsUnityNull(_voteData)) _voteData = FindVoteData();
                if (IsUnityNull(_voteData)) { WarnOnce("EnsureClone: 找不到面板数据 " + OurDecrees.PanelName); return false; }

                var template = Reflect.Prop(panels, "OneTimeDecreesPanel");
                if (IsUnityNull(template)) { WarnOnce("EnsureClone: Panels.OneTimeDecreesPanel 取不到"); return false; }

                if (!BuildClone(_decreeRt, template, VotePanelPlan.DecreeNodeName, "总统令")) return false;

                
                if (IsShowing(_decreeRt.Clone)) Reflect.Call0(_decreeRt.Clone, "Hide");

                
                EnsureMirror(_decreeRt);

                SetupPanel(_decreeRt);

                _log.LogInfo("[OI][votepanel] 总统令面板克隆体已建｜cloneId=" + IdOf(_decreeRt.Clone)
                    + " data=" + NameOf(_voteData)
                    + " showing=" + IsShowing(_decreeRt.Clone)
                    + " 镜像列=" + (IsUnityNull(_decreeRt.MirrorContainer) ? "未建" : "在位"));
                return true;
            }
            catch (Exception e)
            {
                ResetRuntime(_decreeRt);
                WarnOnce("EnsureClone 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        

        private static bool EnsureBallot()
        {
            if (!IsUnityNull(_ballotRt.Clone)) return true;
            ResetRuntime(_ballotRt);
            try
            {
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels == null) { WarnOnce("EnsureBallot: Panels.Instance 还没建好"); return false; }
                if (IsUnityNull(_voteData)) _voteData = FindVoteData();
                if (IsUnityNull(_voteData)) { WarnOnce("EnsureBallot: 找不到面板数据 " + OurDecrees.PanelName); return false; }

                var template = Reflect.Prop(panels, "OneTimeDecreesPanel");
                if (IsUnityNull(template)) { WarnOnce("EnsureBallot: Panels.OneTimeDecreesPanel 取不到"); return false; }

                if (!BuildClone(_ballotRt, template, VotePanelPlan.BallotNodeName, "表决")) return false;

                if (IsShowing(_ballotRt.Clone)) Reflect.Call0(_ballotRt.Clone, "Hide");

                if (VotePanelPlan.BallotMirrorEnabled()) EnsureMirror(_ballotRt);

                SetupPanel(_ballotRt);

                _log.LogInfo("[OI][votepanel] 表决面板克隆体已建｜cloneId=" + IdOf(_ballotRt.Clone)
                    + " name=" + NodeNameOf(_ballotRt.Clone)
                    + " data=" + NameOf(_voteData)
                    + " showing=" + IsShowing(_ballotRt.Clone)
                    + " 镜像列=" + (VotePanelPlan.BallotMirrorEnabled() ? "按裁定应为未建" : "未建（Q1：6+4 不搬）"));
                return true;
            }
            catch (Exception e)
            {
                ResetRuntime(_ballotRt);
                WarnOnce("EnsureBallot 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        
        private static bool BuildClone(PanelRuntime rt, object template, string nodeName, string label)
        {
            var tplComp = template as Component;
            if (tplComp == null) { WarnOnce(label + "：模板面板不是 Component"); return false; }
            Transform parentT = tplComp.transform.parent;

            rt.Clone = InstantiateComponent(tplComp, _panelType, parentT);
            if (IsUnityNull(rt.Clone)) { WarnOnce(label + "：泛型 Instantiate 未取到面板组件"); return false; }

            var cc = rt.Clone as Component;
            var go = cc == null ? null : cc.gameObject;
            if (go != null)
            {
                go.name = nodeName;
                go.SetActive(true);
            }

            _setupM = Reflect.FindMethod(_panelType, "Setup");
            if (_setupM == null)
            {
                ResetRuntime(rt);
                WarnOnce(label + "：面板类型上没有 Setup");
                return false;
            }
            return true;
        }

        
        private static object FindVoteData()
        {
            try
            {
                if (_edmType == null) return null;
                object list = Reflect.Static(_edmType, "OneTimeDecreesPanelData");
                int count = Reflect.ListCount(list);
                var itemProp = list == null ? null : list.GetType().GetProperty("Item");
                for (int i = 0; i < count && itemProp != null; i++)
                {
                    object item = itemProp.GetValue(list, new object[] { i });
                    if (item == null) continue;
                    string nm = Reflect.Str(Reflect.Prop(item, "NameInDatabase"));
                    if (string.Equals(nm, OurDecrees.PanelName, StringComparison.Ordinal)) return item;
                }
            }
            catch (Exception e) { WarnOnce("FindVoteData 异常: " + e.Message); }
            return null;
        }

        
        
        
        private static bool ShowBallot(object decree)
        {
            try
            {
                if (IsUnityNull(decree)) { WarnOnce("ShowBallot: 没有法令数据 ⇒ 不开表决面板"); return false; }

                
                if (!IsUnityNull(_decreeRt.Clone) && IsShowing(_decreeRt.Clone)
                    && VotePanelPlan.MustHideDecreeBeforeBallot(true))
                {
                    Reflect.Call0(_decreeRt.Clone, "Hide");
                }

                if (!EnsureBallot()) return false;
                HideOtherPanels(_ballotRt);

                if (IsShowing(_ballotRt.Clone)) Reflect.Call0(_ballotRt.Clone, "Hide");
                if (!SetupPanel(_ballotRt)) return false;

                _ballotDecree = decree;      
                Reflect.Call1(_ballotRt.Clone, "ShowDecreeDetails", decree);

                bool shown = IsShowing(_ballotRt.Clone);
                bool excl = VotePanelPlan.PanelsExclusive(
                    !IsUnityNull(_decreeRt.Clone) && IsShowing(_decreeRt.Clone), shown);
                if (!_ballotLoggedOnce || !shown)
                {
                    _ballotLoggedOnce = true;
                    _log.LogInfo("[OI][votepanel] 表决面板：" + NodeNameOf(_ballotRt.Clone)
                        + " showing=" + shown
                        + " 总统令面板=" + (!IsUnityNull(_decreeRt.Clone) && IsShowing(_decreeRt.Clone))
                        + " 互斥=" + excl
                        + " 法令=" + NameOf(decree)
                        + " 贿赂行=" + _ballotRt.BribeRows.Count + "/" + VoteBribePlan.RowCount);
                }
                return shown;
            }
            catch (Exception e)
            {
                WarnOnce("ShowBallot 异常（已吞）: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        
        private static void CloseBallot()
        {
            try
            {
                VotePanelSelfUi.Hide();
                if (!IsUnityNull(_ballotRt.Clone) && IsShowing(_ballotRt.Clone))
                {
                    Reflect.Call0(_ballotRt.Clone, "Hide");
                }

                
                object decree = _ballotDecree;
                bool back = Show(false);
                if (back && !IsUnityNull(decree))
                {
                    Reflect.Call1(_decreeRt.Clone, "ShowDecreeDetails", decree);
                }
                _log.LogInfo("[OI][votepanel] 表决面板已关｜回总统令面板=" + back
                    + " 法令=" + NameOf(decree)
                    + " 对话键=" + ConfirmationPanelShowing());
            }
            catch (Exception e) { WarnOnce("CloseBallot 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        
        
        private static bool EnsureMirror(PanelRuntime rt)
        {
            if (!IsUnityNull(rt.MirrorContainer)) return true;
            try
            {
                object containerObj = Reflect.Prop(rt.Clone, "decreeApprovalsContainer");
                var container = containerObj as Transform;
                if (container == null) { WarnOnce("EnsureMirror: decreeApprovalsContainer 取不到"); return false; }

                Transform approvalsPanel = container.parent;      
                if (approvalsPanel == null) { WarnOnce("EnsureMirror: Container 没有父节点（Approvals Panel）"); return false; }
                Transform grandParent = approvalsPanel.parent;     
                if (grandParent == null) { WarnOnce("EnsureMirror: Approvals Panel 没有父节点"); return false; }

                var mirrorGo = UnityEngine.Object.Instantiate(approvalsPanel.gameObject, grandParent);
                if (mirrorGo == null) { WarnOnce("EnsureMirror: 克隆 Approvals Panel 失败"); return false; }
                mirrorGo.name = VotePanelPlan.MirrorNodeName;

                
                var rtT = mirrorGo.GetComponent<RectTransform>();
                if (rtT == null) { WarnOnce("EnsureMirror: 克隆体上没有 RectTransform"); return false; }
                rtT.anchorMin = new Vector2(VotePanelPlan.MirrorAnchorMinX, VotePanelPlan.MirrorAnchorMinY);
                rtT.anchorMax = new Vector2(VotePanelPlan.MirrorAnchorMaxX, VotePanelPlan.MirrorAnchorMaxY);
                rtT.pivot = new Vector2(VotePanelPlan.MirrorPivotX, VotePanelPlan.MirrorPivotY);
                rtT.anchoredPosition = new Vector2(VotePanelPlan.MirrorPosX, VotePanelPlan.MirrorPosY);
                rtT.sizeDelta = new Vector2(VotePanelPlan.MirrorSizeX, VotePanelPlan.MirrorSizeY);

                Transform mc = FindContainerChild(mirrorGo.transform);
                if (mc == null)
                {
                    UnityEngine.Object.Destroy(mirrorGo);
                    WarnOnce("EnsureMirror: 镜像列里找不到 Container 子物体");
                    return false;
                }

                ClearChildren(mc);

                object vlg = FindVerticalLayoutGroup(mc.gameObject);
                bool alignOk = false;
                int alignBack = -1;
                if (vlg != null)
                {
                    alignOk = SetEnumMember(vlg, "childAlignment", VotePanelPlan.MirrorChildAlignment);
                    alignBack = Reflect.ToInt(Reflect.Prop(vlg, "childAlignment"));
                    alignOk = alignOk && alignBack == VotePanelPlan.MirrorChildAlignment;
                }
                if (!alignOk)
                    WarnOnce("EnsureMirror: childAlignment 没设成（无妨：列宽=卡宽 100 ⇒ 卡仍钉在页 x [694,794]）");

                rt.MirrorRoot = mirrorGo.transform;
                rt.MirrorContainer = mc;
                _log.LogInfo("[OI][votepanel] 镜像列已建｜name=" + mirrorGo.name
                    + " parent=" + (grandParent == null ? "?" : grandParent.name)
                    + " anchorMin=" + rtT.anchorMin + " anchorMax=" + rtT.anchorMax
                    + " pivot=" + rtT.pivot + " pos=" + rtT.anchoredPosition + " size=" + rtT.sizeDelta
                    + " 页x=" + VotePanelPlan.MirrorPageLeftX().ToString("0.##", CultureInfo.InvariantCulture)
                    + ".." + VotePanelPlan.MirrorPageRightX().ToString("0.##", CultureInfo.InvariantCulture)
                    + " vlg=" + (vlg != null ? "在位" : "未取到")
                    + " childAlignment=" + (vlg == null ? "-" : (alignOk ? alignBack.ToString(CultureInfo.InvariantCulture) : "FAILED(读到" + alignBack + ")")));
                return true;
            }
            catch (Exception e)
            {
                WarnOnce("EnsureMirror 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        
        
        
        
        private static void Post_ShowDecreeDetails(PatchContext ctx)
        {
            try
            {
                object panel = ctx == null ? null : ctx.Instance;
                bool isDecree = SameObject(panel, _decreeRt.Clone);
                bool isBallot = SameObject(panel, _ballotRt.Clone);
                if (!isDecree && !isBallot) return;        

                object decreeData = (ctx.Args != null && ctx.Args.Length > 0) ? ctx.Args[0] : null;

                if (isDecree) DecreePass(panel, decreeData);
                else BallotPass(panel, decreeData);
            }
            catch (Exception e)
            {
                WarnOnce("Post_ShowDecreeDetails 异常（已吞）: " + e.GetType().Name + " " + e.Message);
            }
        }

        


        private static void DecreePass(object panel, object decreeData)
        {
            if (IsUnityNull(_decreeRt.MirrorContainer)) EnsureMirror(_decreeRt);

            int moved, evicted, ledger;
            MirrorPass(panel, _decreeRt, out moved, out evicted, out ledger);

            
            try { EnsureEntryRow(panel); }
            catch (Exception eE) { WarnOnce("入口行 建 异常（已吞）: " + eE.GetType().Name + " " + eE.Message); }

            if (VotePanelPlan.DecreeWritesTotal()) WriteTotal(panel, decreeData);

            if (!_loggedOnce || moved != VoteUiData.JudgeCardCount || evicted > 0)
            {
                _log.LogInfo("[OI][votepanel] ShowDecreeDetails 后处理（总统令）：法官卡 reparent=" + moved
                    + "/" + VoteUiData.JudgeCardCount
                    + " 清场=" + evicted
                    + " 账上=" + ledger
                    + " 镜像列=" + (IsUnityNull(_decreeRt.MirrorContainer) ? "未建" : "在位")
                    + " 入口行=" + (IsUnityNull(_decreeRt.EntryRow) ? "未建" : "在位")
                    + " 合计行=不写（人类：不在总统令面板出现）");
                if (moved == VoteUiData.JudgeCardCount) _loggedOnce = true;
            }
        }

        
        private static void BallotPass(object panel, object decreeData)
        {
            
            if (VotePanelPlan.BallotHidesApprovalColumn) HideApprovalColumn(_ballotRt, panel);

            
            if (VotePanelPlan.BallotHidesStateInfo) HideStateInfo(_ballotRt, panel);

            
            
            
            
            try
            {
                HideVanillaChromeV2(panel);
                string decreeName = CurrentDecreeName(_ballotRt);
                if (string.IsNullOrEmpty(decreeName) && decreeData != null)
                    decreeName = Reflect.Str(Reflect.Prop(decreeData, "NameInDatabase"));
                bool on = VotePanelSelfUi.Show(decreeName);
                if (!on) WarnOnce("自建表决面板没显示出来（见 [OI][voteui] 的日志）");
            }
            catch (Exception eR) { WarnOnce("自建表决面板 建/刷 异常（已吞）: " + eR.GetType().Name + " " + eR.Message); }

            if (!_ballotLoggedOnce)
            {
                _ballotLoggedOnce = true;
                _log.LogInfo("[OI][votepanel] ShowDecreeDetails 后处理（表决）：审批列="
                    + (IsUnityNull(_ballotRt.ApprovalColumn) ? "未找到" : ("已藏 activeSelf=" + SafeActiveSelf(_ballotRt.ApprovalColumn.gameObject)))
                    + " 法令状态角标=" + (IsUnityNull(_ballotRt.StateInfo) ? "未找到" : ("已藏 activeSelf=" + SafeActiveSelf(_ballotRt.StateInfo.gameObject)))
                    + " 自标题=议会表决 · …｜右上按钮 ×=" + (IsUnityNull(_ballotRt.CloseButton) ? "未建" : "在位")
                    + " ⓘ=" + (IsUnityNull(_ballotRt.InfoButton) ? "未建" : "在位")
                    + " 内容块=" + (IsUnityNull(_ballotRt.RowsHost) ? "未建" : "在位")
                    + " 贿赂行=" + _ballotRt.BribeRows.Count + "/" + VoteBribePlan.RowCount
                    + " 分段条格=" + _ballotRt.BarCells.Count
                    + "/" + (VoteUiData.SeatTotal + VoteUiData.CourtSeats)
                    + " 条上标签=" + _ballotRt.BarLabels.Count
                    + " 派系卡支持度条=" + _ballotRt.RowBars.Count
                    + " 页x=" + VotePanelPlan.RowsPosX + ".." + VotePanelPlan.BallotBodyRightX()
                    + " 页topY=" + VotePanelPlan.BallotBodyTopY().ToString("0.##", CultureInfo.InvariantCulture));
            }
        }

        
        private static void HideApprovalColumn(PanelRuntime rt, object panel)
        {
            try
            {
                if (!IsUnityNull(rt.ApprovalColumn))
                {
                    var g0 = rt.ApprovalColumn.gameObject;
                    if (g0 != null && g0.activeSelf) g0.SetActive(false);
                    return;
                }
                object containerObj = Reflect.Prop(panel, "decreeApprovalsContainer");
                var container = containerObj as Transform;
                if (container == null) { WarnOnce("Q1: decreeApprovalsContainer 取不到 ⇒ 表决面板里仍会看到 10 张卡"); return; }
                Transform col = container.parent;      
                if (col == null) { WarnOnce("Q1: Container 没有父节点（Approvals Panel）"); return; }
                rt.ApprovalColumn = col;
                var go = col.gameObject;
                if (go != null) go.SetActive(false);
            }
            catch (Exception e) { WarnOnce("HideApprovalColumn 异常: " + e.Message); }
        }

        




        private static void HideStateInfo(PanelRuntime rt, object panel)
        {
            try
            {
                if (!IsUnityNull(rt.StateInfo))
                {
                    var g0 = rt.StateInfo.gameObject;
                    if (g0 != null && g0.activeSelf) g0.SetActive(false);
                    return;
                }
                object page = Reflect.Prop(panel, "decreeDetailsPage");
                object containerObj = page == null ? null : Reflect.Prop(page, "decreeStateInfoContainer");
                var t = containerObj as Transform;
                if (t == null)
                {
                    var c = containerObj as Component;
                    t = c == null ? null : c.transform;
                }
                if (t == null) { WarnOnce("HideStateInfo: decreeStateInfoContainer 取不到 ⇒ 表决面板里仍会看到法令的状态角标"); return; }
                rt.StateInfo = t;
                var go = t.gameObject;
                if (go != null && go.activeSelf) go.SetActive(false);
            }
            catch (Exception e) { WarnOnce("HideStateInfo 异常: " + e.Message); }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private static bool EnsureBallotChrome(object panel)
        {
            try
            {
                if (!IsUnityNull(_ballotRt.CloseButton) && !IsUnityNull(_ballotRt.InfoButton)) return true;
                object page = Reflect.Prop(panel, "decreeDetailsPage");
                var pageComp = page as Component;
                Transform pageT = pageComp == null ? null : pageComp.transform;
                if (pageT == null)
                {
                    Transform container = TransformOf(panel);
                    pageT = container == null ? null : container.Find("Decree Details Page");
                }
                if (pageT == null) { WarnOnce("EnsureBallotChrome: `Decree Details Page` 的 Transform 取不到 ⇒ 右上角按钮不建"); return false; }
                _ballotRt.PageRoot = pageT;

                object tpl = Reflect.Prop(panel, "backButton");
                var tplComp = tpl as Component;
                if (tplComp == null) { WarnOnce("EnsureBallotChrome: backButton 取不到 ⇒ 右上角按钮不建"); return false; }

                if (IsUnityNull(_ballotRt.CloseButton))
                    _ballotRt.CloseButton = MakeTopButton(pageT, tplComp, VotePanelPlan.CloseButtonNodeName,
                        VotePanelPlan.CloseGlyph, VotePanelPlan.CloseButtonRight, VotePanelPlan.TopButtonTop,
                        () =>
                        {
                            _log.LogInfo("[OI][votepanel] 表决面板的 ×（关闭）被点 ⇒ 关表决面板并回总统令面板（Q5）");
                            CloseBallot();
                        });

                if (IsUnityNull(_ballotRt.InfoButton))
                    _ballotRt.InfoButton = MakeTopButton(pageT, tplComp, VotePanelPlan.InfoButtonNodeName,
                        VotePanelPlan.InfoGlyph, VotePanelPlan.CloseButtonRight + VotePanelPlan.TopButtonSize + VotePanelPlan.TopButtonGap,
                        VotePanelPlan.TopButtonTop,
                        () => OpenInfoDialog());

                _log.LogInfo("[OI][votepanel] 表决面板右上角按钮｜×=" + (IsUnityNull(_ballotRt.CloseButton) ? "未建" : "在位")
                    + " ⓘ=" + (IsUnityNull(_ballotRt.InfoButton) ? "未建" : "在位")
                    + " 页x×=" + VotePanelPlan.CloseButtonRightX().ToString("0.##", CultureInfo.InvariantCulture)
                    + " 页xⓘ=" + VotePanelPlan.InfoButtonRightX().ToString("0.##", CultureInfo.InvariantCulture)
                    + " 不重叠=" + VotePanelPlan.TopButtonsDoNotOverlap()
                    + " 在页内=" + VotePanelPlan.TopButtonsInsidePage());
                return !IsUnityNull(_ballotRt.CloseButton) || !IsUnityNull(_ballotRt.InfoButton);
            }
            catch (Exception e)
            {
                WarnOnce("EnsureBallotChrome 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        




        private static object MakeTopButton(Transform pageT, Component tpl, string nodeName, string glyph,
            float rightInset, float topInset, Action onClick)
        {
            try
            {
                var go = UnityEngine.Object.Instantiate(tpl.gameObject, pageT);
                if (go == null) { WarnOnce("MakeTopButton(" + nodeName + "): 克隆失败"); return null; }
                go.name = nodeName;
                if (!go.activeSelf) go.SetActive(true);

                var rtT = go.GetComponent<RectTransform>();
                if (rtT != null)
                {
                    rtT.anchorMin = new Vector2(1f, 1f);
                    rtT.anchorMax = new Vector2(1f, 1f);
                    rtT.pivot = new Vector2(1f, 1f);
                    rtT.sizeDelta = new Vector2(VotePanelPlan.TopButtonSize, VotePanelPlan.TopButtonSize);
                    rtT.anchoredPosition = new Vector2(-rightInset, -topInset);
                }

                
                HideChild(go.transform, "Icon");

                
                GameObject tmpSrc = SignButtonTextSource();
                if (tmpSrc != null)
                {
                    var glyphGo = UnityEngine.Object.Instantiate(tmpSrc, go.transform);
                    if (glyphGo != null)
                    {
                        glyphGo.name = "Glyph";
                        if (!glyphGo.activeSelf) glyphGo.SetActive(true);
                        var gRt = glyphGo.GetComponent<RectTransform>();
                        if (gRt != null)
                        {
                            gRt.anchorMin = new Vector2(0f, 0f);
                            gRt.anchorMax = new Vector2(1f, 1f);
                            gRt.offsetMin = Vector2.zero;
                            gRt.offsetMax = Vector2.zero;
                        }
                        object tmp = GetComponentByTypeName(glyphGo, "TMPro.TextMeshProUGUI");
                        if (tmp == null) tmp = GetComponentByTypeName(glyphGo, "TextMeshProUGUI");
                        if (tmp != null)
                        {
                            Reflect.SetPropOrField(tmp, "text", glyph ?? "");
                            Reflect.SetPropOrField(tmp, "fontSize", 34f);
                            Reflect.SetPropOrField(tmp, "raycastTarget", false);
                        }
                    }
                }
                else
                    WarnOnce("MakeTopButton(" + nodeName + "): 找不到可克隆的 TMP（signButton 的 `Text (TMP)`）⇒ 按钮只有底框、没有字形");

                
                object btn = GetComponentByTypeName(go, "UnityEngine.UI.Button");
                if (btn == null) btn = GetComponentByTypeName(go, "Button");
                if (btn != null)
                {
                    object onClickEv = Reflect.Prop(btn, "onClick");
                    RemoveAllListeners(onClickEv);
                    if (onClick != null)
                    {
                        UnityEngine.Events.UnityAction act = new Action(onClick);
                        bool wired = AddListener(onClickEv, act);
                        if (!wired) WarnOnce("MakeTopButton(" + nodeName + "): AddListener 失败 ⇒ 点了没反应");
                    }
                }
                else
                    WarnOnce("MakeTopButton(" + nodeName + "): 克隆体上取不到 Button 组件 ⇒ 点了没反应");
                return btn;
            }
            catch (Exception e)
            {
                WarnOnce("MakeTopButton 异常: " + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        
        private static GameObject SignButtonTextSource()
        {
            try
            {
                object sb = Reflect.Prop(_ballotRt.Clone, "decreeDetailsPage");
                object sign = sb == null ? null : Reflect.Prop(sb, "signButton");
                var comp = sign as Component;
                if (comp == null) return null;
                Transform t = comp.transform.Find("Text (TMP)");
                if (t == null) return null;
                return t.gameObject;
            }
            catch { return null; }
        }

        
        private static bool SetTmpText(object tmp, string want, string tag)
        {
            try
            {
                if (!Reflect.Usable(tmp)) { WarnOnce(tag + ": TMP 取不到"); return false; }
                string cur = Reflect.Str(Reflect.Prop(tmp, "text")) ?? "";
                if (string.Equals(cur, want ?? "", StringComparison.Ordinal)) return true;
                bool ok = Reflect.SetPropOrField(tmp, "text", want ?? "");
                string back = Reflect.Str(Reflect.Prop(tmp, "text")) ?? "";
                bool same = string.Equals(back, want ?? "", StringComparison.Ordinal);
                if (!same) WarnOnce(tag + ": 回读不一致（要写 \"" + want + "\" 读到 \"" + back + "\"）");
                return ok && same;
            }
            catch (Exception e) { WarnOnce(tag + " 异常: " + e.GetType().Name + " " + e.Message); return false; }
        }

        
        private static void WriteBallotTexts(object panel, object decreeData)
        {
            try
            {
                object page = Reflect.Prop(panel, "decreeDetailsPage");
                if (page == null) { WarnOnce("WriteBallotTexts: decreeDetailsPage 取不到"); return; }

                string name = decreeData == null ? null : Reflect.Str(Reflect.Prop(decreeData, "NameInDatabase"));
                if (string.IsNullOrEmpty(name))
                {
                    object cur = Reflect.Prop(page, "currentDecreeData");
                    if (cur != null) name = Reflect.Str(Reflect.Prop(cur, "NameInDatabase"));
                }
                if (string.IsNullOrEmpty(name)) { WarnOnce("WriteBallotTexts: 没有当前法令名"); return; }

                int? yes = ReadInt(VoteUiData.YesVar(name));
                int? court = ReadInt(VotePanelPlan.CourtYesVar(name));
                int? wealth = ReadWealthNow(true);   
                int bribed = CountBribedGroups(name);

                
                object titleTmp = Reflect.Prop(page, "decreeDetailsTitle");
                string vanilla = Reflect.Str(Reflect.Prop(titleTmp, "text")) ?? "";
                bool titleOk = SetTmpText(titleTmp, VotePanelPlan.BallotTitle(vanilla), "表决自标题");
                
                bool marginOk = false;
                try
                {
                    if (Reflect.Usable(titleTmp))
                        marginOk = Reflect.SetPropOrField(titleTmp, "margin", new Vector4(0f, 0f, 120f, 0f));
                }
                catch { }

                
                object descTmp = Reflect.Prop(page, "decreeDetailsDescription");
                bool descOk = SetTmpText(descTmp, VotePanelPlan.BallotStatusText(yes, court, wealth, bribed), "表决态势区");

                
                object costTmp = Reflect.Prop(page, "costText");
                bool costOk = SetTmpText(costTmp, VotePanelPlan.WealthLine(wealth), "表决财富行");

                if (!_ballotTextLogged)
                {
                    _ballotTextLogged = true;
                    _log.LogInfo("[OI][votepanel][look] 表决面板文本面｜D=" + VoteUiData.ShortDecree(name)
                        + " 自标题=" + titleOk + " 标题右内缩=" + marginOk + " 态势区=" + descOk + " 财富行=" + costOk
                        + " yes=" + Fmt(yes) + " court=" + Fmt(court) + " 财富=" + Fmt(wealth)
                        + " 已贿赂集团=" + bribed + "/" + VoteBribePlan.GroupCount);
                }
            }
            catch (Exception e)
            {
                WarnOnce("WriteBallotTexts 异常（已吞）: " + e.GetType().Name + " " + e.Message);
            }
        }

        
        private static int CountBribedGroups(string decreeName)
        {
            int n = 0;
            if (string.IsNullOrEmpty(decreeName)) return 0;
            for (int i = 0; i < VoteBribePlan.GroupKeys.Length; i++)
            {
                try
                {
                    if (VoteBribePlan.AlreadyPaid(ReadInt(VoteUiData.BribeVar(decreeName, VoteBribePlan.GroupKeys[i])))) n++;
                }
                catch { }
            }
            return n;
        }

        
        
        
        
        
        private static object RowTemplate(PanelRuntime rt)
        {
            try
            {
                object listPage = Reflect.Prop(rt.Clone, "decreeListPage");
                if (listPage == null) return null;
                object tpl = Reflect.Prop(listPage, "templateDecree");
                if (IsUnityNull(tpl)) return null;
                return tpl;
            }
            catch { return null; }
        }

        
        private static object MakeRow(PanelRuntime rt, Transform host, string rowName, string text)
        {
            return MakeRow(rt, host, rowName, text, false);
        }

        




        private static object MakeRow(PanelRuntime rt, Transform host, string rowName, string text, bool withSupportBar, float height = 0f)
        {
            try
            {
                object tpl = RowTemplate(rt);
                if (tpl == null) { WarnOnce("MakeRow: templateDecree 取不到 ⇒ 没有可克隆的行模板"); return null; }
                var tplComp = tpl as Component;
                if (tplComp == null) { WarnOnce("MakeRow: templateDecree 不是 Component"); return null; }

                var rowGo = UnityEngine.Object.Instantiate(tplComp.gameObject, host);
                if (rowGo == null) { WarnOnce("MakeRow: 克隆行失败（" + rowName + "）"); return null; }
                rowGo.name = rowName;
                
                if (!rowGo.activeSelf) rowGo.SetActive(true);

                
                HideChild(rowGo.transform, "Decree State Container");
                HideChild(rowGo.transform, "Notification Icon");
                HideChild(rowGo.transform, "Enacted");
                HideChild(rowGo.transform, "Unavailable");
                HideChild(rowGo.transform, "Selected");

                
                SetRowRect(rowGo, height);
                SetRowTitle(rowGo, text, withSupportBar, height);

                var comp = GetComponentByTypeName(rowGo, "TemplateDecree");
                if (comp == null) WarnOnce("MakeRow: 克隆行上取不到 TemplateDecree 组件（点击可能不通）");
                else WireRowClick(comp, rowName);
                return comp;
            }
            catch (Exception e)
            {
                WarnOnce("MakeRow 异常: " + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        private static Type RowType()
        {
            return Reflect.FindType(_asm, "TemplateDecree");
        }

        












        private static void WireRowClick(object rowComp, string rowName)
        {
            try
            {
                if (rowComp == null) return;
                object btn = Reflect.Prop(rowComp, "button");
                if (btn == null) { WarnOnce("WireRowClick(" + rowName + "): 行上没有 button ⇒ 点了没反应"); return; }
                int persistent = PersistentCount(btn);
                if (persistent > 0)
                {
                    _log.LogInfo("[OI][votepanel] 行点击｜" + rowName + " 持久监听=" + persistent
                        + " ⇒ 交给 TemplateDecree.OnDecreeClick 的 control-prefix");
                    return;
                }
                object onClick = Reflect.Prop(btn, "onClick");
                object captured = rowComp;
                UnityEngine.Events.UnityAction act = new Action(() => DispatchOurRow(captured));
                bool ok = AddListener(onClick, act);
                _log.LogInfo("[OI][votepanel] 行点击｜" + rowName + " 持久监听=0 ⇒ 内核 AddListener=" + ok);
            }
            catch (Exception e) { WarnOnce("WireRowClick 异常: " + e.Message); }
        }

        
        private static void DispatchOurRow(object inst)
        {
            if (inst == null) return;
            if (SameObject(inst, _decreeRt.EntryRow)) { OpenBallotFromEntry(); return; }
            int gi = BribeRowIndexOf(inst);
            if (gi >= 0) { OpenBribeDialog(VoteBribePlan.GroupKeys[gi]); return; }
        }

        
        private static void SetRowRect(GameObject rowGo, float height = 0f)
        {
            try
            {
                var rtT = rowGo.GetComponent<RectTransform>();
                if (rtT == null) { WarnOnce("SetRowRect: 行上没有 RectTransform"); return; }
                rtT.anchorMin = new Vector2(0f, 1f);
                rtT.anchorMax = new Vector2(0f, 1f);
                rtT.pivot = new Vector2(0f, 1f);
                rtT.sizeDelta = new Vector2(VotePanelPlan.RowWidth, height > 0f ? height : VotePanelPlan.RowHeight);
            }
            catch (Exception e) { WarnOnce("SetRowRect 异常: " + e.Message); }
        }

        
        private static void SetRowTitle(GameObject rowGo, string text, bool narrowForSupportBar = false, float height = 0f)
        {
            try
            {
                Transform title = rowGo.transform.Find("Decree Title");
                if (title == null) { WarnOnce("SetRowTitle: 行里找不到 `Decree Title` 子物"); return; }
                
                float titleW = narrowForSupportBar
                    ? VotePanelPlan.RowTitleWidth()
                    : VotePanelPlan.RowWidth - 2f * VotePanelPlan.RowTitlePadX;
                float titleCx = VotePanelPlan.RowTitlePadX + titleW * 0.5f;
                var rtT = title.GetComponent<RectTransform>();
                if (rtT != null)
                {
                    rtT.anchorMin = new Vector2(0f, 1f);
                    rtT.anchorMax = new Vector2(0f, 1f);
                    rtT.pivot = new Vector2(0.5f, 0.5f);
                    rtT.sizeDelta = new Vector2(titleW, height > 0f ? height : VotePanelPlan.RowHeight);
                    rtT.anchoredPosition = new Vector2(titleCx, -(height > 0f ? height : VotePanelPlan.RowHeight) * 0.5f);
                }
                object tmp = GetComponentByTypeName(title.gameObject, "TMPro.TextMeshProUGUI");
                if (tmp == null) tmp = GetComponentByTypeName(title.gameObject, "TextMeshProUGUI");
                if (tmp == null) { WarnOnce("SetRowTitle: `Decree Title` 上取不到 TMP"); return; }
                if (!Reflect.SetPropOrField(tmp, "text", text ?? ""))
                    WarnOnce("SetRowTitle: TMP.text 写不进去");
            }
            catch (Exception e) { WarnOnce("SetRowTitle 异常: " + e.Message); }
        }

        
        private static void PaintRowYellow(GameObject rowGo, bool paid)
        {
            try
            {
                Transform bg = rowGo.transform.Find("Background");
                if (bg == null) return;
                object img = GetComponentByTypeName(bg.gameObject, "UnityEngine.UI.Image");
                if (!Reflect.Usable(img)) return;
                var c = paid ? new Color(0.45f, 0.45f, 0.45f, 1f) : new Color(1f, 0.82f, 0.16f, 1f);
                if (!Reflect.SetPropOrField(img, "color", c))
                    WarnOnce("PaintRowYellow: Background.color 写不进去（底色仍是原版）");
            }
            catch (Exception e) { WarnOnce("PaintRowYellow 异常: " + e.Message); }
        }

        
        private static Transform MakeHost(PanelRuntime rt, object panel, string nodeName,
            float posX, float posY, float w, float h)
        {
            try
            {
                object containerObj = Reflect.Prop(panel, "decreeApprovalsContainer");
                var container = containerObj as Transform;
                if (container == null) { WarnOnce("MakeHost(" + nodeName + "): decreeApprovalsContainer 取不到"); return null; }
                Transform approvalsPanel = container.parent;
                if (approvalsPanel == null) { WarnOnce("MakeHost(" + nodeName + "): Container 没有父节点"); return null; }
                Transform grandParent = approvalsPanel.parent;
                if (grandParent == null) { WarnOnce("MakeHost(" + nodeName + "): Approvals Panel 没有父节点"); return null; }

                var hostGo = UnityEngine.Object.Instantiate(approvalsPanel.gameObject, grandParent);
                if (hostGo == null) { WarnOnce("MakeHost(" + nodeName + "): 克隆 Approvals Panel 失败"); return null; }
                hostGo.name = nodeName;
                if (!hostGo.activeSelf) hostGo.SetActive(true);

                var rtT = hostGo.GetComponent<RectTransform>();
                if (rtT == null) { WarnOnce("MakeHost(" + nodeName + "): 克隆体上没有 RectTransform"); return null; }
                rtT.anchorMin = new Vector2(0f, 0f);
                rtT.anchorMax = new Vector2(0f, 0f);
                rtT.pivot = new Vector2(0f, 0f);
                rtT.anchoredPosition = new Vector2(posX, posY);
                rtT.sizeDelta = new Vector2(w, h);

                
                object vlg = FindVerticalLayoutGroup(hostGo);
                if (vlg != null) Reflect.SetPropOrField(vlg, "enabled", false);

                ClearChildren(hostGo.transform);
                return hostGo.transform;
            }
            catch (Exception e)
            {
                WarnOnce("MakeHost 异常: " + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        

        private static bool EnsureEntryRow(object panel)
        {
            if (!IsUnityNull(_decreeRt.EntryRow)) return true;
            try
            {
                Transform host = _decreeRt.EntryHost;
                if (IsUnityNull(host))
                {
                    host = MakeHost(_decreeRt, panel, VotePanelPlan.EntryNodeName,
                        VotePanelPlan.EntryPosX, VotePanelPlan.EntryPosY,
                        VotePanelPlan.RowWidth, VotePanelPlan.EntryRowHeight + 8f);
                    if (host == null) return false;
                    _decreeRt.EntryHost = host;
                }

                object row = MakeRow(_decreeRt, host, VotePanelPlan.EntryRowName, VotePanelPlan.EntryRowText, false, VotePanelPlan.EntryRowHeight);
                if (row == null) { WarnOnce("EnsureEntryRow: 入口行没建出来"); return false; }
                var comp = row as Component;
                if (comp != null) PlaceRow(comp.gameObject, 0f, VotePanelPlan.EntryRowHeight);
                PaintRowYellow(comp == null ? null : comp.gameObject, false);
                _decreeRt.EntryRow = row;

                _log.LogInfo("[OI][votepanel] 入口行已建｜name=" + VotePanelPlan.EntryRowName
                    + " 文字=\"" + VotePanelPlan.EntryRowText + "\""
                    + " 页x=" + VotePanelPlan.EntryPosX + ".." + VotePanelPlan.EntryRightX().ToString("0.##", CultureInfo.InvariantCulture)
                    + " 页topY=" + VotePanelPlan.EntryTopY().ToString("0.##", CultureInfo.InvariantCulture)
                    + " 入口数=" + VotePanelPlan.EntryRowCount
                    + " 不压签署键=" + VotePanelPlan.EntryClearsSignButton());
                return true;
            }
            catch (Exception e)
            {
                WarnOnce("EnsureEntryRow 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        
        private static void PlaceRow(GameObject rowGo, float offsetY, float height = 0f)
        {
            try
            {
                if (rowGo == null) return;
                var rtT = rowGo.GetComponent<RectTransform>();
                if (rtT == null) return;
                rtT.anchorMin = new Vector2(0f, 1f);
                rtT.anchorMax = new Vector2(0f, 1f);
                rtT.pivot = new Vector2(0f, 1f);
                rtT.sizeDelta = new Vector2(VotePanelPlan.RowWidth, height > 0f ? height : VotePanelPlan.RowHeight);
                rtT.anchoredPosition = new Vector2(0f, -offsetY);
            }
            catch (Exception e) { WarnOnce("PlaceRow 异常: " + e.Message); }
        }

        
        private static bool EnsureRowsHost(object panel)
        {
            if (!IsUnityNull(_ballotRt.RowsHost)) return true;
            try
            {
                float w = VotePanelPlan.BallotBodyWidth();
                float h = VotePanelPlan.BallotBodyHeight();
                Transform host = MakeHost(_ballotRt, panel, VotePanelPlan.RowsNodeName,
                    VotePanelPlan.RowsPosX, VotePanelPlan.RowsPosY, w, h);
                if (host == null) return false;
                _ballotRt.RowsHost = host;

                
                _ballotRt.BarLabels.Clear();
                var lbl0 = MakeBarLabel(host, "OI Label Parliament",
                    VotePanelPlan.ParliamentBarLabel(null), VotePanelPlan.BarLabelTopY(0));
                var lbl1 = MakeBarLabel(host, "OI Label Court",
                    VotePanelPlan.CourtBarLabel(null), VotePanelPlan.BarLabelTopY(1));
                if (lbl0 != null) _ballotRt.BarLabels.Add(lbl0);
                if (lbl1 != null) _ballotRt.BarLabels.Add(lbl1);

                
                EnsureBar(host, 0, VoteUiData.SeatTotal, "OI Bar Parliament");
                EnsureBar(host, 1, VoteUiData.CourtSeats, "OI Bar Court");

                
                _ballotRt.BribeRows.Clear();
                _ballotRt.RowBars.Clear();
                float rowsTop = VotePanelPlan.BarStackHeight() + VotePanelPlan.BarTopGap;
                int made = 0;
                for (int gi = 0; gi < VoteBribePlan.GroupKeys.Length; gi++)
                {
                    string group = VoteBribePlan.GroupKeys[gi];
                    object row = MakeRow(_ballotRt, host,
                        VotePanelPlan.RowNamePrefix + group,
                        VoteBribePlan.RowTitle(group, null), true);
                    if (row == null)
                    {
                        WarnOnce("EnsureRowsHost: 第 " + gi + " 条贿赂行（" + group + "）没建出来");
                        _ballotRt.BribeRows.Add(null);
                        _ballotRt.RowBars.Add(null);
                        continue;
                    }
                    var comp = row as Component;
                    if (comp != null)
                    {
                        float off = rowsTop + gi * (VotePanelPlan.RowHeight + VotePanelPlan.RowGap);
                        PlaceRow(comp.gameObject, off);
                        PaintRowYellow(comp.gameObject, false);
                        _ballotRt.RowBars.Add(EnsureRowSupportBar(comp.gameObject, gi));
                    }
                    else _ballotRt.RowBars.Add(null);
                    _ballotRt.BribeRows.Add(row);
                    made++;
                }

                _log.LogInfo("[OI][votepanel][bribe] 表决面板内容块已建｜name=" + VotePanelPlan.RowsNodeName
                    + " 贿赂行=" + made + "/" + VoteBribePlan.RowCount
                    + " 行模板=TemplateDecree（无肖像 · Q4 文字行）"
                    + " 行内支持度条=" + _ballotRt.RowBars.Count + "×" + VotePanelPlan.SupportBarCells + " 格"
                    + " 分段条格=" + _ballotRt.BarCells.Count + "/" + (VoteUiData.SeatTotal + VoteUiData.CourtSeats)
                    + " 条上标签=" + _ballotRt.BarLabels.Count
                    + " 页x=" + VotePanelPlan.RowsPosX + ".." + VotePanelPlan.BallotBodyRightX()
                    + " 页topY=" + VotePanelPlan.BallotBodyTopY().ToString("0.##", CultureInfo.InvariantCulture)
                    + " 不压签署键=" + VotePanelPlan.BallotBodyClearsSignButton());
                return true;
            }
            catch (Exception e)
            {
                _ballotRt.RowsHost = null;
                _ballotRt.BribeRows.Clear();
                _ballotRt.BarCells.Clear();
                _ballotRt.BarLabels.Clear();
                _ballotRt.RowBars.Clear();
                WarnOnce("EnsureRowsHost 异常: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        



        private static object MakeBarLabel(Transform host, string nodeName, string text, float topY)
        {
            try
            {
                object tpl = RowTemplate(_ballotRt);
                var tplComp = tpl as Component;
                if (tplComp == null) { WarnOnce("MakeBarLabel(" + nodeName + "): templateDecree 取不到"); return null; }
                Transform title = tplComp.transform.Find("Decree Title");
                if (title == null) { WarnOnce("MakeBarLabel(" + nodeName + "): 模板行里找不到 `Decree Title`"); return null; }

                var go = UnityEngine.Object.Instantiate(title.gameObject, host);
                if (go == null) { WarnOnce("MakeBarLabel(" + nodeName + "): 克隆失败"); return null; }
                go.name = nodeName;
                if (!go.activeSelf) go.SetActive(true);

                var rtT = go.GetComponent<RectTransform>();
                if (rtT != null)
                {
                    rtT.anchorMin = new Vector2(0f, 1f);
                    rtT.anchorMax = new Vector2(0f, 1f);
                    rtT.pivot = new Vector2(0f, 1f);
                    rtT.sizeDelta = new Vector2(VotePanelPlan.RowWidth, VotePanelPlan.BarLabelHeight);
                    rtT.anchoredPosition = new Vector2(0f, -topY);
                }
                object tmp = GetComponentByTypeName(go, "TMPro.TextMeshProUGUI");
                if (tmp == null) tmp = GetComponentByTypeName(go, "TextMeshProUGUI");
                if (tmp == null) { WarnOnce("MakeBarLabel(" + nodeName + "): 克隆体上取不到 TMP"); return null; }
                Reflect.SetPropOrField(tmp, "fontSize", 18f);
                Reflect.SetPropOrField(tmp, "raycastTarget", false);
                SetTmpText(tmp, text ?? "", "条上标签 " + nodeName);
                return tmp;
            }
            catch (Exception e) { WarnOnce("MakeBarLabel 异常: " + e.GetType().Name + " " + e.Message); return null; }
        }

        



        private static List<object> EnsureRowSupportBar(GameObject rowGo, int rowIndex)
        {
            var cells = new List<object>();
            try
            {
                if (rowGo == null) return cells;
                GameObject src = BarCellSource();
                if (src == null) { WarnOnce("EnsureRowSupportBar: 找不到可克隆的原版 Image（行里的 `Background`）"); return cells; }

                float left = VotePanelPlan.RowSupportBarLeftX();
                float top = (VotePanelPlan.RowHeight - VotePanelPlan.BarHeight) * 0.5f;
                for (int i = 0; i < VotePanelPlan.SupportBarCells; i++)
                {
                    var cellGo = UnityEngine.Object.Instantiate(src, rowGo.transform);
                    if (cellGo == null) continue;
                    cellGo.name = "OI Support Cell " + rowIndex + "-" + i;
                    if (!cellGo.activeSelf) cellGo.SetActive(true);
                    var cRt = cellGo.GetComponent<RectTransform>();
                    if (cRt != null)
                    {
                        cRt.anchorMin = new Vector2(0f, 1f);
                        cRt.anchorMax = new Vector2(0f, 1f);
                        cRt.pivot = new Vector2(0f, 1f);
                        cRt.sizeDelta = new Vector2(VotePanelPlan.SupportBarCellWidth, VotePanelPlan.BarHeight);
                        cRt.anchoredPosition = new Vector2(
                            left + i * (VotePanelPlan.SupportBarCellWidth + VotePanelPlan.SupportBarCellGap), -top);
                    }
                    object img = GetComponentByTypeName(cellGo, "UnityEngine.UI.Image");
                    if (img != null) Reflect.SetPropOrField(img, "raycastTarget", false);
                    cells.Add(img);
                }
                if (cells.Count != VotePanelPlan.SupportBarCells)
                    WarnOnce("EnsureRowSupportBar(" + rowIndex + "): 只造出 " + cells.Count
                           + "/" + VotePanelPlan.SupportBarCells + " 格");
            }
            catch (Exception e) { WarnOnce("EnsureRowSupportBar 异常: " + e.GetType().Name + " " + e.Message); }
            return cells;
        }

        
        private static void EnsureBar(Transform host, int line, int cells, string nodeName)
        {
            try
            {
                GameObject src = BarCellSource();
                if (src == null) { WarnOnce("EnsureBar(" + nodeName + "): 找不到可克隆的原版 Image（行里的 `Background`）"); return; }

                float w = VotePanelPlan.BarPixelWidth(cells);
                string barName = nodeName + " BG";
                var barGo = UnityEngine.Object.Instantiate(src, host);
                if (barGo == null) { WarnOnce("EnsureBar(" + nodeName + "): 克隆条容器失败"); return; }
                barGo.name = barName;
                if (!barGo.activeSelf) barGo.SetActive(true);
                var barRt = barGo.GetComponent<RectTransform>();
                if (barRt != null)
                {
                    barRt.anchorMin = new Vector2(0f, 1f);
                barRt.anchorMax = new Vector2(0f, 1f);
                barRt.pivot = new Vector2(0f, 1f);
                barRt.sizeDelta = new Vector2(w, VotePanelPlan.BarHeight);
                barRt.anchoredPosition = new Vector2(0f, -VotePanelPlan.BarTopY(line));
            }
                
                
                object barImg = GetComponentByTypeName(barGo, "UnityEngine.UI.Image");
                if (barImg != null)
                {
                    Reflect.SetPropOrField(barImg, "enabled", false);
                    Reflect.SetPropOrField(barImg, "raycastTarget", false);
                }

                int made = 0;
                for (int i = 0; i < cells; i++)
                {
                    var cellGo = UnityEngine.Object.Instantiate(src, barGo.transform);
                    if (cellGo == null) continue;
                    cellGo.name = nodeName + " Cell " + i;
                    if (!cellGo.activeSelf) cellGo.SetActive(true);
                    var cRt = cellGo.GetComponent<RectTransform>();
                    if (cRt != null)
                    {
                        cRt.anchorMin = new Vector2(0f, 1f);
                        cRt.anchorMax = new Vector2(0f, 1f);
                        cRt.pivot = new Vector2(0f, 1f);
                        cRt.sizeDelta = new Vector2(VotePanelPlan.BarCellWidthFor(cells), VotePanelPlan.BarHeight);
                        cRt.anchoredPosition = new Vector2(VotePanelPlan.BarCellLeftX(cells, i), 0f);
                    }
                    object img = GetComponentByTypeName(cellGo, "UnityEngine.UI.Image");
                    if (img != null) Reflect.SetPropOrField(img, "raycastTarget", false);
                    _ballotRt.BarCells.Add(img);
                    made++;
                }
                if (made != cells)
                    WarnOnce("EnsureBar(" + nodeName + "): 只造出 " + made + "/" + cells + " 格");
            }
            catch (Exception e) { WarnOnce("EnsureBar 异常: " + e.GetType().Name + " " + e.Message); }
        }

        
        private static GameObject BarCellSource()
        {
            try
            {
                object tpl = RowTemplate(_ballotRt);
                var comp = tpl as Component;
                if (comp == null) return null;
                Transform bg = comp.transform.Find("Background");
                if (bg == null) return null;
                var go = bg.gameObject;
                return go;
            }
            catch { return null; }
        }

        
        private static void RefreshBars()
        {
            try
            {
                string decree = CurrentDecreeName(_ballotRt);
                if (string.IsNullOrEmpty(decree)) return;
                if (_ballotRt.BarCells.Count < VoteUiData.SeatTotal + VoteUiData.CourtSeats) return;

                var parl = VotePanelPlan.ParliamentBar(ReadInt(VoteUiData.YesVar(decree)));
                var court = VotePanelPlan.CourtBar(ReadInt(VotePanelPlan.CourtYesVar(decree)));

                PaintBar(_ballotRt.BarCells, 0, parl);
                PaintBar(_ballotRt.BarCells, VoteUiData.SeatTotal, court);

                
                if (_ballotRt.BarLabels.Count > 0)
                    SetTmpText(_ballotRt.BarLabels[0], VotePanelPlan.ParliamentBarLabel(ReadInt(VoteUiData.YesVar(decree))), "议会条标签");
                if (_ballotRt.BarLabels.Count > 1)
                    SetTmpText(_ballotRt.BarLabels[1], VotePanelPlan.CourtBarLabel(ReadInt(VotePanelPlan.CourtYesVar(decree))), "法院条标签");
            }
            catch (Exception e) { WarnOnce("RefreshBars 异常: " + e.Message); }
        }

        private static void PaintBar(List<object> cells, int baseIndex, VotePanelPlan.BarModel m)
        {
            try
            {
                var filled = new Color(0.29f, 0.72f, 0.42f, 1f);
                var empty = new Color(0.25f, 0.25f, 0.29f, 1f);
                var mark = new Color(0.85f, 0.75f, 0.30f, 1f);
                for (int i = 0; i < m.Total; i++)
                {
                    int k = baseIndex + i;
                    if (k >= cells.Count) break;
                    object img = cells[k];
                    if (!Reflect.Usable(img)) continue;
                    Color c;
                    if (VotePanelPlan.BarCellFilled(m, i)) c = filled;
                    else if (VotePanelPlan.BarCellIsThreshold(m, i)) c = mark;   
                    else c = empty;
                    if (!m.Known) c = empty;
                    Reflect.SetPropOrField(img, "color", c);
                }
            }
            catch (Exception e) { WarnOnce("PaintBar 异常: " + e.Message); }
        }

        
        private static void RefreshBribeRows()
        {
            try
            {
                string decree = CurrentDecreeName(_ballotRt);
                if (string.IsNullOrEmpty(decree)) return;
                for (int gi = 0; gi < _ballotRt.BribeRows.Count && gi < VoteBribePlan.GroupKeys.Length; gi++)
                {
                    object row = _ballotRt.BribeRows[gi];
                    var comp = row as Component;
                    if (comp == null) continue;
                    string group = VoteBribePlan.GroupKeys[gi];
                    int? paid = ReadInt(VoteUiData.BribeVar(decree, group));
                    bool wasPaid = VoteBribePlan.AlreadyPaid(paid);
                    SetRowTitle(comp.gameObject, VoteBribePlan.RowTitle(group, paid), true);
                    SetRowInteractable(comp.gameObject, !wasPaid);
                    PaintRowYellow(comp.gameObject, wasPaid);
                    
                    if (gi < _ballotRt.RowBars.Count && _ballotRt.RowBars[gi] != null)
                        PaintBar(_ballotRt.RowBars[gi], 0, VotePanelPlan.SupportBar(paid));
                }
                if (!_bribeLogged)
                {
                    _bribeLogged = true;
                    _log.LogInfo("[OI][votepanel][bribe] 行状态已刷｜D=" + VoteUiData.ShortDecree(decree)
                        + " 行=" + _ballotRt.BribeRows.Count
                        + " 财富=" + Fmt(ReadWealthNow(true)));   
                }
            }
            catch (Exception e) { WarnOnce("RefreshBribeRows 异常: " + e.Message); }
        }

        private static void SetRowInteractable(GameObject rowGo, bool on)
        {
            try
            {
                if (rowGo == null) return;
                object rowComp = GetComponentByTypeName(rowGo, "TemplateDecree");
                object btn = rowComp == null ? null : Reflect.Prop(rowComp, "button");
                if (btn == null) return;
                Reflect.SetPropOrField(btn, "interactable", on);
            }
            catch (Exception e) { WarnOnce("SetRowInteractable 异常: " + e.Message); }
        }

        
        
        
        
        private static bool Pre_OnDecreeRowClick(PatchContext ctx)
        {
            try
            {
                object inst = ctx == null ? null : ctx.Instance;
                if (inst == null) return true;

                
                bool isOurs = SameObject(inst, _decreeRt.EntryRow) || BribeRowIndexOf(inst) >= 0;
                if (!isOurs) return true;                       

                if (ctx != null) ctx.Skip = true;               
                DispatchOurRow(inst);
            }
            catch (Exception e) { WarnOnce("Pre_OnDecreeRowClick 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
            return true;
        }

        private static int BribeRowIndexOf(object rowComp)
        {
            if (rowComp == null) return -1;
            for (int i = 0; i < _ballotRt.BribeRows.Count; i++)
            {
                object c = _ballotRt.BribeRows[i];
                if (c == null) continue;
                if (ReferenceEquals(c, rowComp) || SameObject(c, rowComp)) return i;
            }
            return -1;
        }

        
        private static void OpenBallotFromEntry()
        {
            try
            {
                object decree = CurrentDecreeData(_decreeRt);
                if (decree == null) { WarnOnce("入口行：读不到当前法令（decreeDetailsPage.currentDecreeData 为空）⇒ 不开表决面板"); return; }
                string nm = Reflect.Str(Reflect.Prop(decree, "NameInDatabase"));
                _log.LogInfo("[OI][votepanel] 入口行被点｜法令=" + (nm ?? "<空>")
                    + " ⇒ 开表决面板（先藏总统令面板）");
                ShowBallot(decree);
            }
            catch (Exception e) { WarnOnce("OpenBallotFromEntry 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        
        
        
        private static bool Pre_OnBackButtonClick(PatchContext ctx)
        {
            try
            {
                object inst = ctx == null ? null : ctx.Instance;
                bool isBallot = SameObject(inst, _ballotRt.Clone);
                if (VotePanelPlan.RouteBackButton(isBallot) == VotePanelPlan.BackTarget.PassThrough) return true;

                if (ctx != null) ctx.Skip = true;      
                _log.LogInfo("[OI][votepanel] 表决面板返回键（Q3）⇒ 关表决面板并回总统令面板（Q5）");
                CloseBallot();
            }
            catch (Exception e) { WarnOnce("Pre_OnBackButtonClick 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
            return true;
        }

        
        
        
        private static void Post_OnCancel()
        {
            try
            {
                
                int frame = -1;
                try { frame = Time.frameCount; } catch { }
                if (frame >= 0 && frame == _dialogClosedFrame)
                {
                    _log.LogInfo("[OI][votepanel] ESC：本帧已用于关贿赂对话框 ⇒ 面板不再动（双路去重）");
                    return;
                }

                bool dialog = ConfirmationPanelShowing();
                bool ballot = !IsUnityNull(_ballotRt.Clone) && IsShowing(_ballotRt.Clone);
                bool decree = !IsUnityNull(_decreeRt.Clone) && IsShowing(_decreeRt.Clone);

                var target = VotePanelPlan.RouteEsc(dialog, ballot, decree);
                switch (target)
                {
                    case VotePanelPlan.EscTarget.CloseBribeDialog:
                        
                        HideConfirmationPanel();
                        _bribeDialogOpen = false;
                        try { _dialogClosedFrame = Time.frameCount; } catch { }
                        _log.LogInfo("[OI][votepanel] ESC：关贿赂对话框（未扣款；面板保持 "
                            + (ballot ? "表决" : (decree ? "总统令" : "无")) + "）");
                        break;

                    case VotePanelPlan.EscTarget.CloseBallotPanel:
                        CloseBallot();
                        _log.LogInfo("[OI][votepanel] ESC：表决面板已关（回总统令面板）");
                        break;

                    case VotePanelPlan.EscTarget.CloseDecreePanel:
                        Reflect.Call0(_decreeRt.Clone, "Hide");
                        _log.LogInfo("[OI][votepanel] ESC：总统令面板已隐藏");
                        break;
                }
            }
            catch (Exception e) { WarnOnce("Post_OnCancel 异常: " + e.Message); }
        }

        private static bool ConfirmationPanelShowing()
        {
            try
            {
                object cp = ConfirmationPanelInstance();
                if (IsUnityNull(cp)) return false;
                return SafeIsShowing(cp);
            }
            catch { return false; }
        }

        private static void HideConfirmationPanel()
        {
            try
            {
                object cp = ConfirmationPanelInstance();
                if (IsUnityNull(cp)) return;
                Reflect.Call0(cp, "Hide");
            }
            catch (Exception e) { WarnOnce("HideConfirmationPanel 异常: " + e.Message); }
        }

        









        private static bool Pre_ConfirmationPanelOnCancel(PatchContext ctx)
        {
            try
            {
                if (!_bribeDialogOpen) return true;          
                _bribeDialogOpen = false;
                if (ctx != null) ctx.Skip = true;
                HideConfirmationPanel();
                try { _dialogClosedFrame = Time.frameCount; } catch { }
                _log.LogInfo("[OI][votepanel][bribe] ESC 关框（未扣款）｜原版 OnCancel 体已跳过"
                    + "（否则它会先调 data.buttonAction_1 = 付 1 财富）");
            }
            catch (Exception e) { WarnOnce("Pre_ConfirmationPanelOnCancel 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
            return true;
        }

        
        
        
        private static void MirrorPass(object panel, PanelRuntime rt, out int moved, out int evicted, out int ledger)
        {
            moved = 0; evicted = 0; ledger = 0;
            try
            {
                if (IsUnityNull(rt.MirrorContainer))
                {
                    WarnOnce("MirrorPass: 镜像容器不在位 ⇒ 本次不清场也不搬卡");
                    return;
                }

                object list = Reflect.Prop(panel, "instantiatedDecreeApprovals");
                int n = Reflect.ListCount(list);
                if (n <= 0) { WarnOnce("MirrorPass: instantiatedDecreeApprovals 取不到/为空（n=" + n + "）"); return; }
                var itemProp = list.GetType().GetProperty("Item");
                if (itemProp == null) { WarnOnce("MirrorPass: 账上没有 Item 索引器"); return; }

                var cards = new object[n];
                var probes = new VotePanelPlan.ApprovalCardState[n];
                for (int i = 0; i < n; i++)
                {
                    object card = itemProp.GetValue(list, new object[] { i });
                    cards[i] = card;
                    if (IsUnityNull(card)) continue;
                    Transform t = TransformOf(card);
                    probes[i].Alive = true;
                    probes[i].Judge = IsJudgeCard(card, i);
                    probes[i].InMirror = t != null && t.parent == rt.MirrorContainer;
                }

                var plan = VotePanelPlan.PlanMirrorPass(probes);

                for (int k = plan.Evict.Length - 1; k >= 0; k--)
                {
                    int i = plan.Evict[k];
                    if (!ListRemoveAt(list, i))
                        WarnOnce("MirrorPass: 账上 RemoveAt(" + i + ") 失败 ⇒ 残留卡仍留在 instantiatedDecreeApprovals");
                    DestroyCard(cards[i]);
                    evicted++;
                }
                if (plan.Evict.Length > 0) SweepMirrorOrphans(rt);

                ledger = Math.Max(0, n - evicted);

                for (int k = 0; k < plan.Move.Length; k++)
                {
                    Transform t = TransformOf(cards[plan.Move[k]]);
                    if (t == null) continue;
                    if (t.parent == rt.MirrorContainer) { moved++; continue; }
                    if (SetParent(t, rt.MirrorContainer)) moved++;
                }
            }
            catch (Exception e) { WarnOnce("MirrorPass 异常: " + e.GetType().Name + " " + e.Message); }
        }

        private static bool IsJudgeCard(object card, int index)
        {
            string charName = CharNameOf(card);
            return !string.IsNullOrEmpty(charName)
                ? VotePanelPlan.IsMirrorCharName(charName)
                : VotePanelPlan.IsMirrorCard(index);
        }

        private static Transform TransformOf(object card)
        {
            try
            {
                var comp = card as Component;
                if (ReferenceEquals(comp, null)) return null;
                return comp.transform;
            }
            catch { return null; }
        }

        private static void DestroyCard(object card)
        {
            try
            {
                var comp = card as Component;
                if (ReferenceEquals(comp, null)) return;
                var go = comp.gameObject;
                if (go != null) UnityEngine.Object.Destroy(go);
            }
            catch (Exception e) { WarnOnce("DestroyCard 异常: " + e.Message); }
        }

        private static void SweepMirrorOrphans(PanelRuntime rt)
        {
            try
            {
                if (IsUnityNull(rt.MirrorContainer)) return;
                ClearChildren(rt.MirrorContainer);
            }
            catch (Exception e) { WarnOnce("SweepMirrorOrphans 异常: " + e.Message); }
        }

        private static bool ListRemoveAt(object list, int i)
        {
            if (list == null || i < 0) return false;
            try
            {
                var t = list.GetType();
                MethodInfo m = null;
                try { m = t.GetMethod("RemoveAt", new Type[] { typeof(int) }); } catch { }
                if (m == null)
                {
                    foreach (var it in t.GetInterfaces())
                    {
                        try { m = it.GetMethod("RemoveAt", new Type[] { typeof(int) }); } catch { }
                        if (m != null) break;
                    }
                }
                if (m == null)
                {
                    var il = list as System.Collections.IList;
                    if (il != null) { il.RemoveAt(i); return true; }
                    WarnOnce("ListRemoveAt: 集合类型 " + t.Name + " 没有 RemoveAt(int)");
                    return false;
                }
                m.Invoke(list, new object[] { i });
                return true;
            }
            catch (Exception e)
            {
                WarnOnce("ListRemoveAt 异常: " + (e.InnerException ?? e).GetType().Name + " " + (e.InnerException ?? e).Message);
                return false;
            }
        }

        private static string CharNameOf(object card)
        {
            try
            {
                object cd = Reflect.Prop(card, "decreeApprovalCharacterData");
                if (cd == null) return null;
                return Reflect.Str(Reflect.Prop(cd, "NameInDatabase"));
            }
            catch { return null; }
        }

        
        
        
        private static void WriteTotal(object panel, object decreeData)
        {
            try
            {
                object page = Reflect.Prop(panel, "decreeDetailsPage");
                if (page == null) { WarnOnce("WriteTotal: decreeDetailsPage 取不到"); return; }
                object costText = Reflect.Prop(page, "costText");
                if (!Reflect.Usable(costText)) { WarnOnce("WriteTotal: costText 取不到"); return; }

                string name = decreeData == null ? null : Reflect.Str(Reflect.Prop(decreeData, "NameInDatabase"));
                if (string.IsNullOrEmpty(name))
                {
                    object cur = Reflect.Prop(page, "currentDecreeData");
                    if (cur != null) name = Reflect.Str(Reflect.Prop(cur, "NameInDatabase"));
                }
                if (string.IsNullOrEmpty(name)) { WarnOnce("WriteTotal: 没有当前法令名"); return; }

                int? yes = ReadInt(VoteUiData.YesVar(name));
                int? court = ReadInt(VotePanelPlan.CourtYesVar(name));
                string line = VotePanelPlan.TotalLine(yes, court);

                string curText = Reflect.Str(Reflect.Prop(costText, "text")) ?? "";
                string next = VotePanelPlan.ComposeCostText(curText, line);
                if (string.Equals(next, curText, StringComparison.Ordinal)) return;

                bool ok = Reflect.SetPropOrField(costText, "text", next);
                string back = Reflect.Str(Reflect.Prop(costText, "text")) ?? "";
                _log.LogInfo("[OI][votepanel][cost] D=" + VoteUiData.ShortDecree(name)
                    + " yes=" + (yes.HasValue ? yes.Value.ToString(CultureInfo.InvariantCulture) : "?")
                    + " court=" + (court.HasValue ? court.Value.ToString(CultureInfo.InvariantCulture) : "?")
                    + " ok=" + ok + " 行=\"" + line + "\""
                    + " 回读一致=" + string.Equals(back, next, StringComparison.Ordinal));
            }
            catch (Exception e)
            {
                WarnOnce("WriteTotal 异常（已吞）: " + e.GetType().Name + " " + e.Message);
            }
        }

        
        internal static int? ReadInt(string varName)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (!ArticyVars.TryReadScalar(varName, out raw, out kind, out pres, out how)) return null;
                if (string.IsNullOrEmpty(raw)) return null;
                int v;
                if (int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return v;
                return null;
            }
            catch { return null; }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        private static MethodInfo _luaIsTrue;              
        private static bool _luaIsTrueProbed;
        private static int? _wealthCache;
        private static DateTime _wealthNextRead = DateTime.MinValue;
        private static int _wealthLogs;

        



        private static bool NativeIsTrue(string expr)
        {
            try
            {
                if (!_luaIsTrueProbed)
                {
                    _luaIsTrueProbed = true;
                    var t = ArticyVars.HelperType();
                    if (t != null) _luaIsTrue = Reflect.FindMethod(t, "IsTrue");
                }
                if (_luaIsTrue == null) return false;
                
                
                object r; string why;
                if (!ArticyVars.TryInvokeLua("IsTrue", new object[] { expr }, out r, out why)) return false;
                return r is bool b && b;
            }
            catch (Exception e)
            {
                if (_wealthLogs < 6)
                {
                    _wealthLogs++;
                    _log.LogWarning("[OI][voteui][wealth] 原生 IsTrue 异常（已吞）："
                        + e.GetType().Name + " " + e.Message);
                }
                return false;
            }
        }

        




        private static int? ScanWealthNative()
        {
            try
            {
                string n = VoteBribePlan.WealthVar;
                const int Lo = -40, Hi = 200;
                
                if (!NativeIsTrue(n + " >= " + Lo.ToString(CultureInfo.InvariantCulture))) return null;
                if (NativeIsTrue(n + " >= " + (Hi + 1).ToString(CultureInfo.InvariantCulture))) return null;
                
                int lo = Lo, hi = Hi;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo + 1) / 2;
                    if (NativeIsTrue(n + " >= " + mid.ToString(CultureInfo.InvariantCulture))) lo = mid;
                    else hi = mid - 1;
                }
                
                if (!NativeIsTrue(n + " == " + lo.ToString(CultureInfo.InvariantCulture))) return null;
                return lo;
            }
            catch { return null; }
        }

        






        internal static int? ReadWealthNow(bool fresh)
        {
            try
            {
                if (!fresh && _wealthCache.HasValue && DateTime.UtcNow < _wealthNextRead)
                    return _wealthCache;
                _wealthNextRead = DateTime.UtcNow.AddMilliseconds(750);

                int? live = ScanWealthNative();                       
                int? table = ReadInt(VoteBribePlan.WealthVar);        
                int? pick = VoteBribePlan.PickWealth(live, table);    
                _wealthCache = pick;

                bool disagree = live.HasValue && table.HasValue && live.Value != table.Value;
                if (_wealthLogs < 4 && (_wealthLogs == 0 || disagree))
                {
                    _wealthLogs++;
                    _log.LogInfo("[OI][voteui][wealth] 个人财富读口｜活口(Lua 条件引擎)=" + Fmt(live)
                        + " 活值表(Variables)=" + Fmt(table) + " ⇒ 取 " + Fmt(pick)
                        + "（活口优先；" + (disagree ? "⚠ 两读口不一致" : "两读口一致") + "）");
                }
                return pick;
            }
            catch (Exception e)
            {
                WarnOnce("ReadWealthNow 异常（已吞）: " + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        
        
        
        private static void OpenBribeDialog(string group)
        {
            try
            {
                string decree = CurrentDecreeName(_ballotRt);
                if (string.IsNullOrEmpty(decree)) decree = CurrentDecreeName(_decreeRt);
                if (string.IsNullOrEmpty(decree)) { WarnOnce("贿赂: 读不到当前议案名 ⇒ 不开对话框"); return; }

                object cp = ConfirmationPanelInstance();
                if (IsUnityNull(cp)) { WarnOnce("贿赂: Panels.Instance.confirmationPanel 取不到 ⇒ 不开对话框"); return; }

                int? wealth = ReadWealthNow(true);   
                int? paid = ReadInt(VoteUiData.BribeVar(decree, group));

                string[] texts = VoteBribePlan.TierButtonTexts(group);
                int[] tiers = VotePanelPlan.BribeTiers;
                var acts = new Action[3];
                for (int i = 0; i < 3; i++)
                {
                    int tier = i < tiers.Length ? tiers[i] : 0;   
                    string grp = group;
                    acts[i] = () => OnBribeTierChosen(grp, tier);
                }

                ShowVoteDialog("[OI][votepanel][bribe] 贿赂对话框",
                    VoteBribePlan.DialogTitle(group),
                    VoteBribePlan.DialogSubtitle(decree, group, wealth, paid),
                    texts, acts, false, VotePanelPlan.ClearButtonAction1AfterSetup(),
                    "G=" + group + " D=" + VoteUiData.ShortDecree(decree)
                    + " 财富=" + Fmt(wealth) + " 已付=" + Fmt(paid));
            }
            catch (Exception e) { WarnOnce("OpenBribeDialog 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        




        private static void OpenInfoDialog()
        {
            try
            {
                string decree = CurrentDecreeName(_ballotRt);
                if (string.IsNullOrEmpty(decree)) decree = CurrentDecreeName(_decreeRt);
                object cp = ConfirmationPanelInstance();
                if (IsUnityNull(cp)) { WarnOnce("ⓘ: Panels.Instance.confirmationPanel 取不到 ⇒ 不开须知"); return; }

                var acts = new Action[3];
                acts[0] = () => { _bribeDialogOpen = false; HideConfirmationPanel(); };
                ShowVoteDialog("[OI][votepanel][info] 表决须知对话框",
                    VotePanelPlan.InfoDialogTitleText,
                    VotePanelPlan.InfoDialogSubtitle(decree),
                    new string[] { VotePanelPlan.InfoDialogOkText, "", "" },
                    acts, VotePanelPlan.InfoDialogHidesExtraButtons(), true,
                    "D=" + VoteUiData.ShortDecree(decree ?? ""));
            }
            catch (Exception e) { WarnOnce("OpenInfoDialog 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        










        private static bool ShowVoteDialog(string tag, string title, string subtitle,
            string[] texts, Action[] actions, bool hideExtraButtons, bool clearAction1, string extra)
        {
            try
            {
                object cp = ConfirmationPanelInstance();
                if (IsUnityNull(cp)) { WarnOnce(tag + ": confirmationPanel 取不到"); return false; }

                Type dataType = null;
                try { dataType = cp.GetType().GetNestedType("ConfirmationPanelData", BindingFlags.Public | BindingFlags.NonPublic); }
                catch { }
                if (dataType == null) { WarnOnce(tag + ": ConfirmationPanel.ConfirmationPanelData 嵌套类型取不到"); return false; }

                object data = null;
                try { data = Activator.CreateInstance(dataType); }
                catch (Exception e) { WarnOnce(tag + ": 造 ConfirmationPanelData 失败: " + e.Message); return false; }
                if (data == null) { WarnOnce(tag + ": ConfirmationPanelData 为 null"); return false; }

                Reflect.SetPropOrField(data, "titleData", title);
                Reflect.SetPropOrField(data, "subtitleData", subtitle);

                int actionCount = 0;
                for (int i = 0; i < 3; i++)
                {
                    int idx = i + 1;
                    string txt = (texts != null && i < texts.Length) ? texts[i] : "";
                    Reflect.SetPropOrField(data, "buttonTextData_" + idx, txt);
                    Action act = (actions != null && i < actions.Length) ? actions[i] : null;
                    if (act == null) continue;
                    try
                    {
                        UnityEngine.Events.UnityAction ua = new Action(act);
                        if (Reflect.SetPropOrField(data, "buttonAction_" + idx, ua)) actionCount++;
                    }
                    catch (Exception eAct)
                    {
                        WarnOnce(tag + ": buttonAction_" + idx + " 装不上（按钮会点了没反应）: "
                               + eAct.GetType().Name + " " + eAct.Message);
                    }
                }

                MethodInfo setup = FindSetupByParamName(cp.GetType(), "ConfirmationPanelData");
                if (setup == null) { WarnOnce(tag + ": ConfirmationPanel.Setup(ConfirmationPanelData) 取不到"); return false; }
                setup.Invoke(cp, new object[] { data });
                _bribeDialogOpen = true;

                
                string closeLog = "未找到 closeButton";
                try
                {
                    object cb = Reflect.Prop(cp, "closeButton");
                    if (VotePanelPlan.EnableCloseButton() && Reflect.Usable(cb))
                    {
                        var cbComp = cb as Component;
                        var cbGo = cbComp == null ? null : cbComp.gameObject;
                        if (cbGo != null && !cbGo.activeSelf) cbGo.SetActive(true);

                        int persistent = PersistentCount(cb);
                        var wire = VotePanelPlan.PlanCloseButtonWire(persistent);
                        object onClick = Reflect.Prop(cb, "onClick");
                        bool wiped = false;
                        if (wire == VotePanelPlan.CloseButtonWire.RemoveAllThenAdd)
                            wiped = RemoveAllListeners(onClick);

                        bool wired = false;
                        if (onClick != null)
                        {
                            UnityEngine.Events.UnityAction closer = new Action(() =>
                            {
                                _bribeDialogOpen = false;
                                HideConfirmationPanel();
                                _log.LogInfo("[OI][votepanel][dialog] 关闭键被点 ⇒ 关框（未扣款）");
                            });
                            wired = AddListener(onClick, closer);
                        }
                        closeLog = (cbGo != null && cbGo.activeSelf ? "在位" : "未激活")
                            + "｜持久监听=" + persistent
                            + "｜接法=" + wire
                            + "｜清原版=" + wiped
                            + "｜我们的 Hide()=" + (wired ? "已接" : "接不上 ⇒ 只能靠 ESC");
                    }
                }
                catch (Exception eClose) { closeLog = "异常:" + eClose.GetType().Name + " " + eClose.Message; }

                
                bool cleared = false;
                if (clearAction1)
                {
                    try { cleared = Reflect.SetPropOrField(data, "buttonAction_1", null); }
                    catch (Exception eClr) { WarnOnce(tag + ": buttonAction_1 清零异常: " + eClr.Message); }
                }

                
                bool hid2 = false, hid3 = false;
                try
                {
                    if (hideExtraButtons)
                    {
                        hid2 = SetConfirmationButtonVisible(cp, 2, false);
                        hid3 = SetConfirmationButtonVisible(cp, 3, false);
                    }
                    else
                    {
                        SetConfirmationButtonVisible(cp, 2, true);
                        SetConfirmationButtonVisible(cp, 3, true);
                    }
                }
                catch (Exception eVis) { WarnOnce(tag + ": 按钮显隐异常: " + eVis.Message); }

                
                int textFixed = 0;
                for (int i = 0; i < 3 && texts != null && i < texts.Length; i++)
                    if (EnsureTmpMemberText(cp, "buttonText_" + (i + 1), texts[i])) textFixed++;

                _log.LogInfo(tag + " 已开｜动作装上=" + actionCount + "/3"
                    + " 文字覆盖=" + textFixed + "/3"
                    + " 关闭键=" + closeLog
                    + " buttonAction_1清零=" + (clearAction1 ? cleared.ToString() : "-")
                    + " 隐掉2/3号=" + hid2 + "/" + hid3
                    + " isShowing=" + SafeIsShowing(cp)
                    + (string.IsNullOrEmpty(extra) ? "" : "｜" + extra));
                return true;
            }
            catch (Exception e)
            {
                WarnOnce(tag + " 异常（已吞）: " + e.GetType().Name + " " + e.Message);
                return false;
            }
        }

        
        private static bool SetConfirmationButtonVisible(object cp, int idx, bool visible)
        {
            try
            {
                if (cp == null) return false;
                object b = Reflect.Prop(cp, "button_" + idx);
                var comp = b as Component;
                if (comp == null) return false;
                var go = comp.gameObject;
                if (go == null) return false;
                if (go.activeSelf != visible) go.SetActive(visible);
                return true;
            }
            catch (Exception e) { WarnOnce("SetConfirmationButtonVisible(" + idx + ") 异常: " + e.Message); return false; }
        }

        
        private static bool EnsureTmpMemberText(object owner, string member, string want)
        {
            try
            {
                object tmp = Reflect.Prop(owner, member);
                if (tmp == null) return false;
                string cur = Reflect.Str(Reflect.Prop(tmp, "text")) ?? "";
                if (string.Equals(cur, want, StringComparison.Ordinal)) return false;
                Reflect.SetPropOrField(tmp, "text", want);
                return true;
            }
            catch { return false; }
        }

        private static bool SafeIsShowing(object panel)
        {
            try
            {
                var m = Reflect.FindMethod(panel == null ? null : panel.GetType(), "IsShowing");
                if (m != null && m.GetParameters().Length == 0)
                    return Reflect.ToBool(m.Invoke(panel, null));
            }
            catch { }
            try { return Reflect.ToBool(Reflect.Prop(panel, "isShowing")); } catch { return false; }
        }

        
        private static void OnBribeTierChosen(string group, int tier)
        {
            try
            {
                string decree = CurrentDecreeName(_ballotRt);
                if (string.IsNullOrEmpty(decree)) decree = CurrentDecreeName(_decreeRt);
                if (string.IsNullOrEmpty(decree)) { WarnOnce("贿赂: 付款时读不到当前议案名"); return; }

                int? paidBefore = ReadInt(VoteUiData.BribeVar(decree, group));
                int? wealthBefore = ReadWealthNow(true);   
                string why;
                if (!VoteBribePlan.CanPay(group, tier, paidBefore, wealthBefore, out why))
                {
                    _log.LogWarning("[OI][votepanel][bribe] ✘ 拒绝付款｜G=" + group
                        + " 档位=" + tier + " 理由=" + why);
                    RefreshBribeRows();
                    return;
                }

                string lua = VoteBribePlan.PayLua(decree, group, tier);
                bool ran = OiLua.RunInstant(lua);
                int? paidAfter = ReadInt(VoteUiData.BribeVar(decree, group));
                int? wealthAfter = ReadWealthNow(true);    

                bool stored = paidAfter.HasValue && paidAfter.Value == tier;
                bool debited = !wealthBefore.HasValue || !wealthAfter.HasValue
                    ? false : wealthAfter.Value == wealthBefore.Value - tier;
                
                
                
                
                
                
                
                bool paidLua = NativeIsTrue(VoteUiData.BribeVar(decree, group) + " == "
                    + tier.ToString(CultureInfo.InvariantCulture));

                _log.LogInfo("[OI][votepanel][bribe] 付款｜" + VoteBribePlan.PayLog(decree, group, tier, wealthBefore, wealthAfter)
                    + " ran=" + ran
                    + " 档位回读=" + Fmt(paidAfter) + (stored ? " ✓" : " ✘")
                    + " Lua回读=" + (paidLua ? "1" : "0") + (paidLua == stored ? "" : " ⚠两通道不一致")
                    + " 扣款落地=" + debited + (debited ? " ✓" : " ✘")
                    + " lua=\"" + lua + "\"");
                if (!stored)
                    _log.LogWarning("[OI][votepanel][bribe] ✘ 档位变量没写进去（" + VoteUiData.BribeVar(decree, group)
                        + " 回读=" + Fmt(paidAfter) + "）⇒ 这一笔不算付过");

                RefreshBribeRows();
                
                
                
                if (VoteBribePlan.IsCourtGroup(group)) { try { VoteCourt.Recompute(decree); } catch { } }
                
                
                
                try { VoteSeed.EnsureSeeded(decree); } catch { }
                RefreshBars();
                
                if (!IsUnityNull(_ballotRt.Clone)) WriteBallotTexts(_ballotRt.Clone, null);
            }
            catch (Exception e) { WarnOnce("OnBribeTierChosen 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
        }

        private static object ConfirmationPanelInstance()
        {
            try
            {
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels == null) return null;
                return Reflect.Prop(panels, "confirmationPanel");
            }
            catch { return null; }
        }

        private static MethodInfo FindSetupByParamName(Type t, string paramTypeNameFragment)
        {
            try
            {
                if (t == null) return null;
                MethodInfo[] all = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                MethodInfo fallback = null;
                for (int i = 0; i < all.Length; i++)
                {
                    var m = all[i];
                    if (m == null || m.Name != "Setup") continue;
                    var ps = m.GetParameters();
                    if (ps.Length != 1) continue;
                    fallback = fallback ?? m;
                    string tn = ps[0].ParameterType.Name ?? "";
                    if (tn.IndexOf(paramTypeNameFragment, StringComparison.Ordinal) >= 0) return m;
                }
                if (fallback != null)
                    WarnOnce("FindSetupByParamName: Setup 的 1 参重载里没有 " + paramTypeNameFragment
                        + "（退回参数名 " + fallback.GetParameters()[0].ParameterType.Name + "）");
                return fallback;
            }
            catch (Exception e) { WarnOnce("FindSetupByParamName 异常: " + e.Message); return null; }
        }

        
        
        
        private static object CurrentDecreeData(PanelRuntime rt)
        {
            try
            {
                if (IsUnityNull(rt.Clone)) return null;
                object page = Reflect.Prop(rt.Clone, "decreeDetailsPage");
                if (page == null) return null;
                return Reflect.Prop(page, "currentDecreeData");
            }
            catch { return null; }
        }

        private static string CurrentDecreeName(PanelRuntime rt)
        {
            try
            {
                object cur = CurrentDecreeData(rt);
                if (cur == null) return null;
                return Reflect.Str(Reflect.Prop(cur, "NameInDatabase"));
            }
            catch { return null; }
        }

        private static string Fmt(int? v)
        {
            return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "?";
        }

        
        
        
        private static object GetComponentByTypeName(GameObject go, string interopTypeName)
        {
            try
            {
                if (go == null) return null;
                var t = Reflect.FindType(_asm, interopTypeName);
                if (t == null) { WarnOnce("GetComponent: 类型未解析 " + interopTypeName); return null; }
                var methods = go.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int i = 0; i < methods.Length; i++)
                {
                    var m = methods[i];
                    if (m == null || m.Name != "GetComponent" || !m.IsGenericMethodDefinition) continue;
                    if (m.GetGenericArguments().Length != 1) continue;
                    if (m.GetParameters().Length != 0) continue;
                    MethodInfo gm;
                    try { gm = m.MakeGenericMethod(t); } catch { continue; }
                    var v = gm.Invoke(go, null);
                    if (v != null) return v;
                }
            }
            catch (Exception e) { WarnOnce("GetComponentByTypeName(" + interopTypeName + ") 异常: " + e.Message); }
            return null;
        }

        private static Transform FindContainerChild(Transform root)
        {
            if (root == null) return null;
            Transform mc = root.Find(VotePanelPlan.MirrorContainerName);
            if (mc != null) return mc;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform ch = root.GetChild(i);
                if (ch == null) continue;
                if (FindVerticalLayoutGroup(ch.gameObject) != null) return ch;
            }
            return null;
        }

        private static void ClearChildren(Transform t)
        {
            if (t == null) return;
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                Transform ch = t.GetChild(i);
                if (ch != null && ch.gameObject != null) UnityEngine.Object.Destroy(ch.gameObject);
            }
        }

        private static void HideChild(Transform parent, string childName)
        {
            try
            {
                if (parent == null) return;
                Transform ch = parent.Find(childName);
                if (ch == null) return;
                var go = ch.gameObject;
                if (go != null && go.activeSelf) go.SetActive(false);
            }
            catch { }
        }

        private static int PersistentCount(object buttonComp)
        {
            try
            {
                if (buttonComp == null) return 0;
                object onClick = Reflect.Prop(buttonComp, "onClick");
                if (onClick == null) return 0;
                var m = Reflect.FindMethod(onClick.GetType(), "GetPersistentEventCount");
                if (m != null && m.GetParameters().Length == 0) return Reflect.ToInt(m.Invoke(onClick, null));
            }
            catch { }
            return 0;
        }

        private static bool AddListener(object unityEvent, UnityEngine.Events.UnityAction act)
        {
            try
            {
                if (unityEvent == null || act == null) return false;
                var t = unityEvent.GetType();
                var methods = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int i = 0; i < methods.Length; i++)
                {
                    var m = methods[i];
                    if (m == null || m.Name != "AddListener") continue;
                    var ps = m.GetParameters();
                    if (ps.Length != 1) continue;
                    try
                    {
                        if (!ps[0].ParameterType.IsAssignableFrom(typeof(UnityEngine.Events.UnityAction))
                            && !typeof(UnityEngine.Events.UnityAction).IsAssignableFrom(ps[0].ParameterType)) continue;
                        m.Invoke(unityEvent, new object[] { act });
                        return true;
                    }
                    catch (Exception eInv)
                    {
                        WarnOnce("AddListener 调用失败: " + (eInv.InnerException ?? eInv).GetType().Name
                              + " " + (eInv.InnerException ?? eInv).Message);
                    }
                }
            }
            catch (Exception e) { WarnOnce("AddListener 异常: " + e.Message); }
            return false;
        }

        






        private static bool RemoveAllListeners(object unityEvent)
        {
            try
            {
                if (unityEvent == null) return false;
                var m = Reflect.FindMethod(unityEvent.GetType(), "RemoveAllListeners");
                if (m == null || m.GetParameters().Length != 0) return false;
                m.Invoke(unityEvent, null);
                return true;
            }
            catch (Exception e)
            {
                WarnOnce("RemoveAllListeners 异常: " + (e.InnerException ?? e).GetType().Name
                      + " " + (e.InnerException ?? e).Message);
                return false;
            }
        }

        private static bool SafeActiveSelf(GameObject go)
        {
            try { return go != null && go.activeSelf; } catch { return false; }
        }

        private static object InstantiateComponent(object original, Type compType, Transform parent)
        {
            try
            {
                var methods = typeof(UnityEngine.Object).GetMethods();
                for (int i = 0; i < methods.Length; i++)
                {
                    var m = methods[i];
                    if (m.Name != "Instantiate" || !m.IsGenericMethodDefinition) continue;
                    var ps = m.GetParameters();
                    if (ps.Length != 2 || ps[1].ParameterType != typeof(Transform)) continue;
                    var g = m.MakeGenericMethod(compType);
                    return g.Invoke(null, new object[] { original, parent });
                }
                WarnOnce("InstantiateComponent: 找不到 Instantiate<T>(T, Transform) 泛型重载");
            }
            catch (Exception e) { WarnOnce("InstantiateComponent failed: " + e.Message); }
            return null;
        }

        private static bool SetParent(Transform child, Transform parent)
        {
            try
            {
                var t = child.GetType();
                var m2 = t.GetMethod("SetParent", new Type[] { typeof(Transform), typeof(bool) });
                if (m2 != null) { m2.Invoke(child, new object[] { parent, false }); return true; }
                var m1 = t.GetMethod("SetParent", new Type[] { typeof(Transform) });
                if (m1 != null) { m1.Invoke(child, new object[] { parent }); return true; }
            }
            catch (Exception e) { WarnOnce("SetParent failed: " + e.Message); }
            return false;
        }

        private static object FindVerticalLayoutGroup(GameObject go)
        {
            try
            {
                if (go == null) return null;
                var vlgType = Reflect.FindType(_asm, "UnityEngine.UI.VerticalLayoutGroup");
                if (vlgType == null) { WarnOnce("FindVerticalLayoutGroup: 类型未解析（UnityEngine.UI.VerticalLayoutGroup）"); return null; }
                var methods = go.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int i = 0; i < methods.Length; i++)
                {
                    var m = methods[i];
                    if (m == null || m.Name != "GetComponent" || !m.IsGenericMethodDefinition) continue;
                    if (m.GetGenericArguments().Length != 1) continue;
                    if (m.GetParameters().Length != 0) continue;
                    MethodInfo gm;
                    try { gm = m.MakeGenericMethod(vlgType); } catch { continue; }
                    var v = gm.Invoke(go, null);
                    if (v != null) return v;
                }
            }
            catch (Exception e) { WarnOnce("FindVerticalLayoutGroup 异常: " + e.GetType().Name + " " + e.Message); }
            return null;
        }

        private static bool SetEnumMember(object obj, string name, int value)
        {
            try
            {
                var t = obj.GetType();
                var p = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (p != null && p.CanWrite)
                {
                    p.SetValue(obj, Enum.ToObject(p.PropertyType, value), null);
                    return true;
                }
                var f = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (f != null)
                {
                    f.SetValue(obj, Enum.ToObject(f.FieldType, value));
                    return true;
                }
            }
            catch (Exception e) { WarnOnce("SetEnumMember(" + name + ") failed: " + e.Message); }
            return false;
        }

        private static bool IsShowing(object panel)
        {
            try { return Reflect.ToBool(Reflect.Prop(panel, "isShowing")); }
            catch { return false; }
        }

        private static bool IsUnityNull(object o)
        {
            if (o == null) return true;
            try
            {
                var uo = o as UnityEngine.Object;
                if (ReferenceEquals(uo, null)) return false;
                if (uo == null) return true;
                var _ = uo.name;
                return false;
            }
            catch { return true; }
        }

        private static bool SameObject(object a, object b)
        {
            if (a == null || b == null) return false;
            if (ReferenceEquals(a, b)) return true;
            try
            {
                var ua = a as UnityEngine.Object;
                var ub = b as UnityEngine.Object;
                if (ua == null || ub == null) return false;
                return ua.GetInstanceID() == ub.GetInstanceID();
            }
            catch { return false; }
        }

        private static string IdOf(object o)
        {
            if (o == null) return "-1";
            try
            {
                var uo = o as UnityEngine.Object;
                return uo == null ? "?" : uo.GetInstanceID().ToString(CultureInfo.InvariantCulture);
            }
            catch { return "?"; }
        }

        private static string NodeNameOf(object o)
        {
            try
            {
                var c = o as Component;
                var go = c == null ? null : c.gameObject;
                return go == null ? "<无>" : go.name;
            }
            catch { return "?"; }
        }

        private static string NameOf(object data)
        {
            if (data == null) return "<null>";
            try { return Reflect.Str(Reflect.Prop(data, "NameInDatabase")) ?? "<empty>"; }
            catch { return "<err>"; }
        }


        
        private static void HideVanillaChromeV2(object panel)
        {
            try
            {
                object pageObj = Reflect.Prop(panel, "decreeDetailsPage");
                var pageComp = pageObj as Component;
                Transform pageT = pageComp == null ? null : pageComp.transform;
                if (pageT == null) return;
                HideChild(pageT, "Decree Details Container");
            }
            catch (Exception e) { WarnOnce("HideVanillaChromeV2 异常: " + e.Message); }
        }

        
        internal static bool ReadBool(string varName)
        {
            try
            {
                bool v;
                string how;
                if (ArticyVars.TryReadBool(varName, out v, out how)) return v;
            }
            catch { }
            return false;
        }

        







        internal static bool? ReadBoolTri(string varName)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (ArticyVars.TryReadScalar(varName, out raw, out kind, out pres, out how))
                {
                    string t = (raw ?? "").Trim();
                    if (string.Equals(t, "true", StringComparison.OrdinalIgnoreCase)) return true;
                    if (string.Equals(t, "false", StringComparison.OrdinalIgnoreCase)) return false;
                    return null;                                   
                }
                if (pres == ArticyVars.Presence.Absent) return false;  
                bool v;
                if (ArticyVars.TryReadBool(varName, out v, out how)) return v;   
            }
            catch { }
            return null;
        }

        



        internal static object FontSource()
        {
            try
            {
                GameObject go = SignButtonTextSource();
                if (go == null) return null;
                object tmp = GetComponentByTypeName(go, "TMPro.TextMeshProUGUI");
                if (tmp == null) tmp = GetComponentByTypeName(go, "TextMeshProUGUI");
                return tmp;
            }
            catch { return null; }
        }

        





        internal static Transform VanillaCloneRoot()
        {
            try
            {
                var comp = _ballotRt.Clone as Component;
                return comp == null ? null : comp.transform;
            }
            catch { return null; }
        }

        
        internal static object VanillaPanelObject() { return _ballotRt.Clone; }

        
        internal static void BribeTierChosen(string group, int tier)
        {
            OnBribeTierChosen(group, tier);
        }

        
        internal static void CloseBallotFromUi()
        {
            VotePanelSelfUi.Hide();
            CloseBallot();
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static bool IsAnyShowing
        {
            get
            {
                try
                {
                    if (VotePanelSelfUi.IsOpen) return true;
                    if (!IsUnityNull(_ballotRt.Clone) && IsShowing(_ballotRt.Clone)) return true;
                    if (!IsUnityNull(_decreeRt.Clone) && IsShowing(_decreeRt.Clone)) return true;
                }
                catch { }
                return false;
            }
        }

        
        internal static bool HideAll()
        {
            bool any = false;
            try
            {
                if (VotePanelSelfUi.IsOpen) { VotePanelSelfUi.Hide(); any = true; }
                if (!IsUnityNull(_ballotRt.Clone) && IsShowing(_ballotRt.Clone))
                {
                    Reflect.Call0(_ballotRt.Clone, "Hide");
                    any = true;
                }
                if (!IsUnityNull(_decreeRt.Clone) && IsShowing(_decreeRt.Clone))
                {
                    Reflect.Call0(_decreeRt.Clone, "Hide");
                    any = true;
                }
            }
            catch (Exception e) { WarnOnce("HideAll 异常（已吞）: " + e.GetType().Name + " " + e.Message); }
            return any;
        }

        private static void WarnOnce(string msg)
        {
            try
            {
                if (_warned++ < 12 && _log != null) _log.LogWarning("[OI][votepanel] " + msg);
            }
            catch { }
        }
    }
}
