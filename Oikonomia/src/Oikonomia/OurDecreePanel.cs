using System;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;
using UnityEngine;

namespace Oikonomia
{
    

















    internal static class OurDecreePanel
    {
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        internal const string BusOwnerOurDecreePanel = "Oikonomia.OurDecreePanel";

        
        private const int BusPrioObserve = 100;

        

        private const int BusPrioControl = 1000;

        private static ManualLogSource _log;
        private static Assembly _asm;

        private static Type _panelsType;
        private static Type _panelType;
        private static Type _edmType;
        private static Type _toggleType;   

        private static object _clone;        
        private static object _ourData;      
        private static object _ourToggle;    
        private static GameObject _buttonGo; 
        private static object _navForButton; 
        private static bool _cloneFailed;
        private static MethodInfo _setupM;
        private static bool _loggedNoData;   
        private static int _buttonAttempts;   
        private static float _nextTryAt;
        private static bool _diagLogged;

        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;
            _asm = asm;
            
            
            EconomyPatches.EnsurePatchBus();
            _panelsType = Reflect.FindType(asm, "Panels");
            _panelType = Reflect.FindType(asm, "OneTimeDecreesPanel");
            _edmType = Reflect.FindType(asm, "EntityDataManager");

            if (_panelsType == null || _panelType == null)
            {
                miss++;
                _log.LogWarning("[OI][ourdecree] Panels / OneTimeDecreesPanel type not found");
                return;
            }

            
            var onCancel = Reflect.FindMethod(_panelsType, "OnCancel");
            if (onCancel != null)
            {
                try
                {
                    
                    EconomyPatches.BusPost(harmony, BusOwnerOurDecreePanel, onCancel, BusPrioObserve,
                        ctx => Post_OnCancel());
                    ok++;
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][ourdecree] patch OnCancel failed: " + e.Message); }
            }
            else { miss++; _log.LogWarning("[OI][ourdecree] Panels.OnCancel not found"); }

            
            
            
            
            
            
            
            var pumpType = FindTypeAnywhere("PixelCrushers.InputDeviceManager")
                           ?? FindTypeAnywhere("InputDeviceManager");
            var pumpM = pumpType == null ? null : Reflect.FindMethod(pumpType, "Update");
            if (pumpM != null)
            {
                try
                {
                    
                    EconomyPatches.BusPost(harmony, BusOwnerOurDecreePanel, pumpM, BusPrioObserve,
                        ctx => Post_Pump());
                    ok++;
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][ourdecree] patch pump failed: " + e.Message); }
            }
            else { miss++; _log.LogWarning("[OI][ourdecree] InputDeviceManager.Update not found（调试触发不可用）"); }

            
            
            
            _toggleType = Reflect.FindType(asm, "TemplatePanelToggle");
            var onVal = _toggleType == null ? null : Reflect.FindMethod(_toggleType, "OnValueChanged");
            if (onVal != null)
            {
                try
                {
                    
                    
                    
                    
                    
                    EconomyPatches.BusPreCtl(harmony, BusOwnerOurDecreePanel, onVal, BusPrioControl,
                        ctx => { if (!Pre_ToggleValueChanged(ctx.Instance)) ctx.Skip = true; });
                    ok++;
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][ourdecree] patch OnValueChanged failed: " + e.Message); }
            }
            else { miss++; _log.LogWarning("[OI][ourdecree] TemplatePanelToggle.OnValueChanged not found（按钮点击无响应）"); }

            
            var navType = Reflect.FindType(asm, "NavigationPanel");
            var navSetup = navType == null ? null : Reflect.FindMethod(navType, "SetupPanelToggles");
            if (navSetup != null)
            {
                try
                {
                    
                    EconomyPatches.BusPost(harmony, BusOwnerOurDecreePanel, navSetup, BusPrioObserve,
                        ctx => Post_NavSetup(ctx.Instance));
                    ok++;
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][ourdecree] patch SetupPanelToggles failed: " + e.Message); }
            }
            else { miss++; _log.LogWarning("[OI][ourdecree] NavigationPanel.SetupPanelToggles not found"); }

            
            
            
            var navSetupMain = navType == null ? null : Reflect.FindMethod(navType, "Setup");
            if (navSetupMain != null)
            {
                try
                {
                    
                    EconomyPatches.BusPost(harmony, BusOwnerOurDecreePanel, navSetupMain, BusPrioObserve,
                        ctx => Post_NavSetupMain(ctx.Instance));
                    ok++;
                    _log.LogInfo("[OI][ourdecree] 已挂 NavigationPanel.Setup postfix（重建结束后再插入）");
                }
                catch (Exception e) { miss++; _log.LogWarning("[OI][ourdecree] patch Setup postfix failed: " + e.Message); }
            }
            else { miss++; _log.LogWarning("[OI][ourdecree] NavigationPanel.Setup not found"); }

            
            
            
            
            DumpBusMatrixTail();
        }

        
        private static void DumpBusMatrixTail()
        {
            try
            {
                string m = PatchBus.DumpMatrix() ?? "";
                var lines = m.Replace("\r\n", "\n").Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Length == 0) continue;
                    _log.LogInfo(i == 0
                        ? "[OI][bus][matrix] B3(UI) 安装完成后（含 OurDecreePanel 5 个目标） " + lines[i]
                        : lines[i]);
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][bus][matrix] 矩阵转储失败：" + e.GetType().Name); }
        }

        
        private static void Post_OnCancel()
        {
            try
            {
                if (_clone == null) return;
                if (!IsShowing(_clone)) return;
                Reflect.Call0(_clone, "Hide");
                _log.LogInfo("[OI][ourdecree] ESC：关闭自建面板");
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] ESC hide failed: " + e.Message); }
        }

        
        
        

        
        internal static volatile bool RequestOpen;

        private static bool _pumpLogged;

        private static void Post_Pump()
        {
            if (!_pumpLogged) { _pumpLogged = true; _log.LogInfo("[OI][ourdecree] 逐帧泵已运行（Post_Pump 首次调用）"); }
            
            
            Mega2.Tick();
            EnsureButton();
            if (!RequestOpen) return;
            RequestOpen = false;
            _log.LogInfo("[OI][ourdecree] cfg 触发：打开自建面板");
            ShowOurPanel();
        }

        
        
        
        
        private static bool Pre_ToggleValueChanged(object __instance)
        {
            try
            {
                if (__instance == null) return true;
                try
                {
                    var cc = __instance as Component;
                    string gname = cc == null || cc.gameObject == null ? "<null>" : cc.gameObject.name;
                    string slots = "";
                    string[] names = { "currentGraphPanelData", "currentReminderPanelData", "currentReusableDecreesPanelData", "currentWarProductionPanelData" };
                    for (int i = 0; i < names.Length; i++)
                    {
                        object v = Reflect.Prop(__instance, names[i]);
                        slots += (i > 0 ? "," : "") + names[i].Replace("current", "").Replace("PanelData", "") + "=" + (v == null ? "-" : "Y");
                    }
                    bool isOurs = (_ourToggle != null && ReferenceEquals(__instance, _ourToggle))
                                  || (_buttonGo != null && cc != null && cc.gameObject == _buttonGo);
                    _log.LogInfo("[OI][click] OnValueChanged go=" + gname + " id=" + IdOf(cc) + " ours=" + isOurs + " | " + slots);
                    
                    DumpContainer("click");
                }
                catch (Exception eClk) { _log.LogWarning("[OI][click] 现场记录失败: " + eClk.Message); }
                bool mine = false;
                if (_ourToggle != null) mine = ReferenceEquals(__instance, _ourToggle);
                if (!mine && _buttonGo != null)
                {
                    var c = __instance as Component;
                    if (c != null && c.gameObject != null && c.gameObject == _buttonGo) mine = true;
                }
                if (!mine) return true;   
                _log.LogInfo("[OI][ourdecree] 自建按钮被点击（识别方式=" + (_ourToggle != null ? "组件引用" : "名字匹配") + "）");
                ShowOurPanel();
                return false;   
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][ourdecree] toggle click failed: " + e.Message);
                return true;
            }
        }

        private static bool EnsureButton()
        {
            if (_ourToggle != null && !IsDestroyed(_ourToggle)) return true;
            if (_ourToggle != null) { _log.LogWarning("[OI][ourdecree] 按钮已被销毁，重建"); _ourToggle = null; }
            
            
            if (Time.time < _nextTryAt) return false;
            _nextTryAt = Time.time + 1f;
            if (_buttonAttempts >= 30) return false;
            _buttonAttempts++;
            try
            {
                if (_toggleType == null)
                {
                    _log.LogWarning("[OI][ourdecree] TemplatePanelToggle 类型未找到 ⇒ 按钮无法创建");
                    _buttonAttempts = 30;
                    return false;
                }
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels == null) { if (_buttonAttempts <= 3) _log.LogInfo("[OI][ourdecree] 等 Panels.Instance"); return false; }
                object nav = Reflect.Prop(panels, "NavigationPanel");
                if (IsDestroyed(nav)) { if (_buttonAttempts <= 3) _log.LogInfo("[OI][ourdecree] 等 NavigationPanel"); return false; }

                
                
                
                
                try
                {
                    object sp = Reflect.Static(_edmType, "CurrentStoryPackData");
                    if (sp != null)
                    {
                        bool isSord = Reflect.ToBool(Reflect.Prop(sp, "IsSordland"));
                        bool isRizia = Reflect.ToBool(Reflect.Prop(sp, "IsRizia"));
                        if (!isSord)
                        {
                            if (!_loggedNoData)
                            {
                                _loggedNoData = true;
                                _log.LogInfo("[OI][ourdecree] 当前剧本非索德兰（IsSordland=False IsRizia=" + isRizia
                                    + "）⇒ 不创建按钮");
                            }
                            return false;
                        }
                    }
                }
                catch (Exception eSp) { _log.LogWarning("[OI][ourdecree] 剧本判定失败（按索德兰处理）: " + eSp.Message); }

                
                
                if (_ourToggle != null && _navForButton != null && !ReferenceEquals(nav, _navForButton))
                {
                    _log.LogInfo("[OI][ourdecree] NavigationPanel 换实例 ⇒ 重建按钮（旧按钮作废）");
                    try { if (_buttonGo != null) UnityEngine.Object.Destroy(_buttonGo); } catch { }
                    _ourToggle = null; _buttonGo = null; _buttonAttempts = 0;
                }
                object tpl = PropEither(nav, "templatePanelToggle", "TemplatePanelToggle");
                if (IsDestroyed(tpl))
                {
                    if (_buttonAttempts <= 3) _log.LogInfo("[OI][ourdecree] 等 templatePanelToggle（第 " + _buttonAttempts + " 次）");
                    return false;
                }

                var tplComp = tpl as Component;
                if (tplComp == null) { _log.LogWarning("[OI][ourdecree] 模板不是 Component，无法克隆"); return false; }

                
                
                
                
                var tplGo = tplComp.gameObject;
                if (tplGo == null) { _log.LogWarning("[OI][ourdecree] 模板 gameObject 为空"); return false; }
                
                
                
                
                
                
                
                object parentObj = Reflect.Prop(nav, "panelToggleContainer");
                var parentT = parentObj as Transform;
                if (parentT == null) { _log.LogWarning("[OI][ourdecree] panelToggleContainer 取不到"); return false; }
                string parentVia = "panelToggleContainer";
                var prt0 = parentT.gameObject.GetComponent<RectTransform>();
                _log.LogInfo("[OI][ourdecree] 父容器=" + parentT.name + "（" + parentVia + "）size=" + (prt0 == null ? "<无RT>" : prt0.sizeDelta.ToString())
                    + " anchorMin=" + (prt0 == null ? "?" : prt0.anchorMin.ToString())
                    + " anchorMax=" + (prt0 == null ? "?" : prt0.anchorMax.ToString()));

                
                try
                {
                    var stale = parentT.Find("OI OurDecrees Toggle");
                    if (stale != null) UnityEngine.Object.Destroy(stale.gameObject);
                }
                catch { }

                
                
                
                
                _ourToggle = InstantiateComponent(tplComp, _toggleType, parentT);
                GameObject cloneGo;
                if (_ourToggle != null)
                {
                    var c = _ourToggle as Component;
                    cloneGo = c == null ? null : c.gameObject;
                }
                else
                {
                    
                    cloneGo = (GameObject)UnityEngine.Object.Instantiate(tplGo, parentT);
                    _log.LogWarning("[OI][ourdecree] 泛型 Instantiate 未取到组件，退回 GameObject 克隆 + 按名字识别");
                }
                if (cloneGo == null) { _log.LogWarning("[OI][ourdecree] 克隆体 gameObject 为空"); return false; }

                cloneGo.name = "OI OurDecrees Toggle";
                cloneGo.transform.SetAsLastSibling();   
                cloneGo.SetActive(true);                
                _buttonGo = cloneGo;
                _navForButton = nav;



                if (_ourToggle == null) { _log.LogWarning("[OI][ourdecree] 克隆体上没有组件引用（将按名字识别点击）"); }

                
                try
                {
                    object list = Reflect.Prop(nav, "instantiatedPanelToggles");
                    var addM = list == null ? null : list.GetType().GetMethod("Add");
                    if (addM != null) addM.Invoke(list, new object[] { _ourToggle });
                }
                catch (Exception e) { _log.LogWarning("[OI][ourdecree] 登记 instantiatedPanelToggles 失败: " + e.Message); }

                
                
                
                int persistent = PersistentCount(_ourToggle);
                LogPersistentTargets(_ourToggle);
                _log.LogInfo("[OI][ourdecree] 按钮监听计数 persistent=" + persistent
                    + (persistent == 1 ? "（克隆自带监听，符合原版）" : "（异常：应为 1）"));

                SetTooltip(_ourToggle, OurDecrees.PanelTitle);

                
                
                
                try
                {
                    object icon = Reflect.Prop(_ourToggle, "reusableDecreesPanelIcon");
                    if (icon != null)
                    {
                        object dImg = Reflect.Prop(_ourToggle, "defaultIcon");
                        object sImg = Reflect.Prop(_ourToggle, "selectedIcon");
                        bool a = dImg != null && Reflect.SetPropOrField(dImg, "sprite", icon);
                        bool b = sImg != null && Reflect.SetPropOrField(sImg, "sprite", icon);
                        _log.LogInfo("[OI][ourdecree] 图标已灌入｜default=" + a + " selected=" + b);
                    }
                    else _log.LogInfo("[OI][ourdecree] reusableDecreesPanelIcon 为空，沿用模板图标");
                }
                catch (Exception eIcon) { _log.LogWarning("[OI][ourdecree] 图标设置失败: " + eIcon.Message); }

                
                
                
                
                

                var par = cloneGo.transform.parent;
                _log.LogInfo("[OI][ourdecree] 按钮已创建｜go=" + cloneGo.name
                    + " parent=" + (par == null ? "<null>" : par.name)
                    + " idx=" + cloneGo.transform.GetSiblingIndex()
                    + " siblings=" + (par == null ? -1 : par.childCount)
                    + " active=" + cloneGo.activeInHierarchy
                    + " id=" + cloneGo.GetInstanceID()
                    + " attempt=" + _buttonAttempts
                    + " lossyScale=" + cloneGo.transform.lossyScale);
                DumpContainer("post");
                return true;
            }
            catch (Exception e)
            {
                _log.LogWarning("[OI][ourdecree] 创建按钮失败(第 " + _buttonAttempts + " 次): " + e.GetType().Name + " " + e.Message);
                if (_buttonAttempts >= 30) _log.LogWarning("[OI][ourdecree] 放弃创建按钮（已重试 30 次，约 30 秒）");
                return false;
            }
        }

        




        private static void WireClick(object toggleComp)
        {
            try
            {
                object uiToggle = Reflect.Prop(toggleComp, "toggle");
                if (uiToggle == null) { _log.LogWarning("[OI][ourdecree] 按钮上没有 toggle 字段"); return; }
                object ev = Reflect.Prop(uiToggle, "onValueChanged");
                if (ev == null) { _log.LogWarning("[OI][ourdecree] toggle.onValueChanged 取不到"); return; }

                int before = -1;
                try
                {
                    var cnt = ev.GetType().GetMethod("GetPersistentEventCount");
                    if (cnt != null) before = (int)cnt.Invoke(ev, null);
                }
                catch { }

                try
                {
                    var clear = ev.GetType().GetMethod("RemoveAllListeners");
                    if (clear != null) clear.Invoke(ev, null);
                }
                catch (Exception e) { _log.LogWarning("[OI][ourdecree] RemoveAllListeners failed: " + e.Message); }

                
                
                MethodInfo addM = null;
                var cands = ev.GetType().GetMethods();
                for (int i = 0; i < cands.Length; i++)
                {
                    var m0 = cands[i];
                    if (m0.Name != "AddListener") continue;
                    var ps0 = m0.GetParameters();
                    if (ps0.Length != 1) continue;
                    addM = m0; break;
                }
                if (addM == null) { _log.LogWarning("[OI][ourdecree] onValueChanged.AddListener(1参) 不存在"); return; }
                var delType = addM.GetParameters()[0].ParameterType;
                var mi = typeof(OurDecreePanel).GetMethod("OnOurToggleClicked",
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                    null, new Type[] { typeof(bool) }, null);
                if (mi == null) { _log.LogWarning("[OI][ourdecree] 回调方法 OnOurToggleClicked(bool) 取不到"); return; }
                var del = Delegate.CreateDelegate(delType, mi);
                addM.Invoke(ev, new object[] { del });

                _log.LogInfo("[OI][ourdecree] 按钮已接线｜persistentBefore=" + before
                    + " delegate=" + delType.Name + " handler=" + mi.Name);
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] WireClick failed: " + e.Message); }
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
                _log.LogWarning("[OI][ourdecree] 找不到 Instantiate<T>(T, Transform) 泛型重载");
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] InstantiateComponent failed: " + e.Message); }
            return null;
        }

        
        private static void LogPersistentTargets(object toggleComp)
        {
            try
            {
                object uiToggle = Reflect.Prop(toggleComp, "toggle");
                object ev = uiToggle == null ? null : Reflect.Prop(uiToggle, "onValueChanged");
                if (ev == null) return;
                var t = ev.GetType();
                var getCount = t.GetMethod("GetPersistentEventCount");
                var getTarget = t.GetMethod("GetPersistentTarget");
                if (getCount == null || getTarget == null) { _log.LogInfo("[OI][persist] 取不到 GetPersistentTarget"); return; }
                int c = (int)getCount.Invoke(ev, null);
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < c; i++)
                {
                    object tgt = null;
                    try { tgt = getTarget.Invoke(ev, new object[] { i }); } catch { }
                    var uo = tgt as UnityEngine.Object;
                    sb.Append(i).Append("=").Append(uo == null ? "<null>" : uo.name).Append("  ");
                }
                _log.LogInfo("[OI][persist] count=" + c + " targets: " + sb);
            }
            catch (Exception e) { _log.LogWarning("[OI][persist] 打印失败: " + e.Message); }
        }

        
        private static int PersistentCount(object toggleComp)
        {
            try
            {
                object uiToggle = Reflect.Prop(toggleComp, "toggle");
                object ev = uiToggle == null ? null : Reflect.Prop(uiToggle, "onValueChanged");
                var cnt = ev == null ? null : ev.GetType().GetMethod("GetPersistentEventCount");
                return cnt == null ? -1 : (int)cnt.Invoke(ev, null);
            }
            catch { return -1; }
        }

        
        private static void OnOurToggleClicked(bool value)
        {
            _log.LogInfo("[OI][ourdecree] 自建按钮被点击（value=" + value + "）");
            ShowOurPanel();
        }

        



        private static void DumpContainer(string tag)
        {
            try
            {
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels == null) return;
                object nav = Reflect.Prop(panels, "NavigationPanel");
                object tpl = PropEither(nav, "templatePanelToggle", "TemplatePanelToggle");
                var comp = tpl as Component;
                if (comp == null) { _log.LogWarning("[OI][navdump:" + tag + "] 取不到模板"); return; }
                var parent = comp.transform.parent;
                if (parent == null) { _log.LogWarning("[OI][navdump:" + tag + "] 模板没有父物体"); return; }

                string pinfo = "";
                try
                {
                    var prt = parent.gameObject.GetComponent<RectTransform>();
                    if (prt != null) pinfo = " pSize=" + prt.sizeDelta.ToString() + " pPos=" + prt.anchoredPosition.ToString();
                    var pc = parent.gameObject.GetComponents<Component>();
                    var sb2 = new System.Text.StringBuilder();
                    for (int k = 0; k < pc.Length; k++) { if (pc[k] == null) continue; if (k > 0) sb2.Append("|"); sb2.Append(pc[k].GetType().Name); }
                    pinfo += " pComps=" + sb2;
                }
                catch (Exception e3) { pinfo = " <父容器信息取不到: " + e3.GetType().Name + ">"; }
                string scene = "<?>", navId = "?", poolN = "?";
                try { scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; } catch { }
                try { navId = IdOf(nav); } catch { }
                try { object pool = Reflect.Prop(nav, "instantiatedPanelToggles"); poolN = Reflect.ListCount(pool).ToString(); } catch { }
                string scr = "?";
                string cscale = "?";
                try { scr = Screen.width + "x" + Screen.height; } catch { }
                try { cscale = parent.lossyScale.ToString(); } catch { }
                _log.LogInfo("[OI][navdump:" + tag + "] screen=" + scr + " parentLossyScale=" + cscale);
                _log.LogInfo("[OI][navdump:" + tag + "] scene=" + scene + " navId=" + navId + " pool=" + poolN
                    + " parent=" + parent.name + " children=" + parent.childCount + pinfo);
                for (int i = 0; i < parent.childCount; i++)
                {
                    var ch = parent.GetChild(i);
                    var go = ch.gameObject;
                    string extra = "";
                    try
                    {
                        
                        var rt = go.GetComponent<RectTransform>();
                        if (rt != null)
                            extra = " pos=" + rt.anchoredPosition.ToString()
                                  + " size=" + rt.sizeDelta.ToString()
                                  + " anchorMin=" + rt.anchorMin.ToString()
                                  + " pivot=" + rt.pivot.ToString()
                                  + " world=" + rt.position.ToString()
                                  + " scale=" + rt.localScale.ToString();
                        else extra = " <无 RectTransform>";
                    }
                    catch (Exception e2) { extra = " <几何取不到: " + e2.GetType().Name + ">"; }
                    string tip = "";
                    if (go == comp.gameObject) tip = " <-- 模板本身";
                    _log.LogInfo("[OI][navdump:" + tag + "] [" + i + "] " + go.name
                        + " activeSelf=" + go.activeSelf + " inHierarchy=" + go.activeInHierarchy
                        + extra + tip);
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][navdump:" + tag + "] failed: " + e.Message); }

            
            try
            {
                var panels2 = Reflect.Static(_panelsType, "Instance");
                object nav2 = panels2 == null ? null : Reflect.Prop(panels2, "NavigationPanel");
                if (nav2 == null) return;
                string[] real = { "newsToggle", "overviewToggle", "connectionsToggle", "codexToggle", "journalToggle" };
                for (int j = 0; j < real.Length; j++)
                {
                    object t = Reflect.Prop(nav2, real[j]);
                    var c = t as Component;
                    if (c == null) { _log.LogInfo("[OI][realtoggle:" + tag + "] " + real[j] + " = <null>"); continue; }
                    var g = c.gameObject;
                    var rt = g.GetComponent<RectTransform>();
                    string geo = rt == null ? "<无RT>" : ("pos=" + rt.anchoredPosition + " size=" + rt.sizeDelta + " world=" + rt.position);
                    _log.LogInfo("[OI][realtoggle:" + tag + "] " + real[j]
                        + " go=" + g.name
                        + " active=" + g.activeSelf + "/" + g.activeInHierarchy
                        + " parent=" + (g.transform.parent == null ? "<null>" : g.transform.parent.name)
                        + " " + geo);
                }
            }
            catch (Exception e4) { _log.LogWarning("[OI][realtoggle:" + tag + "] failed: " + e4.Message); }

            
            try
            {
                var panels3 = Reflect.Static(_panelsType, "Instance");
                object nav3 = panels3 == null ? null : Reflect.Prop(panels3, "NavigationPanel");
                if (nav3 == null) return;
                string[] cols = { "leftPanelRect", "rightPanelRect" };
                for (int ci = 0; ci < cols.Length; ci++)
                {
                    object r = Reflect.Prop(nav3, cols[ci]);
                    var rc = r as Component;
                    if (rc == null) { _log.LogInfo("[OI][col:" + tag + "] " + cols[ci] + " = <null>"); continue; }
                    var cg = rc.gameObject;
                    var crt = cg.GetComponent<RectTransform>();
                    _log.LogInfo("[OI][col:" + tag + "] " + cols[ci] + " go=" + cg.name
                        + " active=" + cg.activeSelf + "/" + cg.activeInHierarchy
                        + (crt == null ? "" : (" pos=" + crt.anchoredPosition + " size=" + crt.sizeDelta + " world=" + crt.position))
                        + " children=" + cg.transform.childCount);
                    int limit = cg.transform.childCount > 20 ? 20 : cg.transform.childCount;
                    for (int k = 0; k < limit; k++)
                    {
                        var kid = cg.transform.GetChild(k).gameObject;
                        var krt = kid.GetComponent<RectTransform>();
                        _log.LogInfo("[OI][col:" + tag + "]   [" + k + "] " + kid.name
                            + " active=" + kid.activeSelf + "/" + kid.activeInHierarchy
                            + (krt == null ? "" : (" pos=" + krt.anchoredPosition + " size=" + krt.sizeDelta + " world=" + krt.position)));
                    }
                }
            }
            catch (Exception e5) { _log.LogWarning("[OI][col:" + tag + "] failed: " + e5.Message); }

            
            try
            {
                var panels4 = Reflect.Static(_panelsType, "Instance");
                object hud = panels4 == null ? null : Reflect.Prop(panels4, "HUDPanel");
                if (hud == null) hud = panels4 == null ? null : Reflect.Prop(panels4, "hudPanel");
                var hc = hud as Component;
                if (hc == null) { _log.LogInfo("[OI][hud:" + tag + "] hudPanel = <null>"); return; }
                var hg = hc.gameObject;
                _log.LogInfo("[OI][hud:" + tag + "] hud go=" + hg.name + " children=" + hg.transform.childCount);
                int lim = hg.transform.childCount > 30 ? 30 : hg.transform.childCount;
                for (int k = 0; k < lim; k++)
                {
                    var kid = hg.transform.GetChild(k).gameObject;
                    var krt = kid.GetComponent<RectTransform>();
                    _log.LogInfo("[OI][hud:" + tag + "]   [" + k + "] " + kid.name
                        + " active=" + kid.activeSelf + "/" + kid.activeInHierarchy
                        + (krt == null ? "" : (" pos=" + krt.anchoredPosition + " size=" + krt.sizeDelta + " world=" + krt.position)));
                    
                    int lim2 = kid.transform.childCount > 10 ? 10 : kid.transform.childCount;
                    for (int m = 0; m < lim2; m++)
                    {
                        var kk = kid.transform.GetChild(m).gameObject;
                        var kkrt = kk.GetComponent<RectTransform>();
                        _log.LogInfo("[OI][hud:" + tag + "]       [" + k + "." + m + "] " + kk.name
                            + " active=" + kk.activeSelf + "/" + kk.activeInHierarchy
                            + (kkrt == null ? "" : (" pos=" + kkrt.anchoredPosition + " world=" + kkrt.position)));
                    }
                }
            }
            catch (Exception e6) { _log.LogWarning("[OI][hud:" + tag + "] failed: " + e6.Message); }

            
            try
            {
                var panels5 = Reflect.Static(_panelsType, "Instance");
                object raycaster = panels5 == null ? null : Reflect.Prop(panels5, "MainCanvasGraphicRaycaster");
                var rc2 = raycaster as Component;
                if (rc2 == null) { _log.LogInfo("[OI][tree:" + tag + "] MainCanvasGraphicRaycaster = <null>"); return; }
                var root = rc2.gameObject.transform;
                _log.LogInfo("[OI][tree:" + tag + "] root=" + root.name + " children=" + root.childCount);
                int budget = 240;
                DumpTree(root, 0, 3, ref budget, tag);
            }
            catch (Exception e7) { _log.LogWarning("[OI][tree:" + tag + "] failed: " + e7.Message); }
        }

        
        private static void SetTooltip(object toggleComp, string text)
        {
            try
            {
                object tt = Reflect.Prop(toggleComp, "tooltipText");
                if (tt == null) { _log.LogInfo("[OI][ourdecree] tooltipText 为空，跳过"); return; }
                _log.LogInfo("[OI][ourdecree] tooltipText 类型=" + tt.GetType().FullName);
                if (tt is string) { Reflect.SetPropOrField(toggleComp, "tooltipText", text); return; }
                if (Reflect.SetPropOrField(tt, "text", text))
                    _log.LogInfo("[OI][ourdecree] tooltip 已设置（组件 .text）: " + text);
                else
                    _log.LogWarning("[OI][ourdecree] tooltip 组件设不进去：" + tt.GetType().Name);
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] tooltip failed: " + e.Message); }
        }

        
        internal static bool ShowOurPanel()
        {
            if (!EnsureClone()) return false;
            try
            {
                
                
                if (IsUnityNull(_ourData))
                {
                    object again = FindOurPanelData();
                    _log.LogInfo("[OI][ourdecree] 面板数据引用失效 ⇒ 重新查找：" + (again == null ? "没找到 ✘" : "已取到 ✓"));
                    if (again != null) _ourData = again;
                }
                if (IsUnityNull(_ourData))
                {
                    _log.LogWarning("[OI][ourdecree] 面板数据为空 ⇒ 本次不显示（下次点击会重试）");
                    return false;
                }
                
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels != null)
                {
                    var vanilla = Reflect.Prop(panels, "OneTimeDecreesPanel");
                    if (vanilla != null && IsShowing(vanilla))
                    {
                        Reflect.Call0(vanilla, "Hide");
                        _log.LogInfo("[OI][ourdecree] 已关闭原版面板（避免 chrome 互踩）");
                    }
                }
                
                
                
                
                if (IsShowing(_clone)) { Reflect.Call0(_clone, "Hide"); }
                int _scope = OurDecrees.BeginPanelScope();   
                if (_scope >= 0) _log.LogInfo("[OI][ourdecree] 面板作用域：Setup 期间摘掉非我方法令 " + _scope + " 条（返回后放回）");
                try { _setupM.Invoke(_clone, new object[] { _ourData, null }); }
                finally { OurDecrees.EndPanelScope(); }
                bool shown = IsShowing(_clone);
                _log.LogInfo("[OI][ourdecree] 自建面板已显示｜cloneId=" + IdOf(_clone)
                    + " cloneUnityNull=" + IsUnityNull(_clone) + " dataUnityNull=" + IsUnityNull(_ourData)
                    + " dataId=" + IdOf(_ourData) + " data=" + NameOf(_ourData)
                    + " showing=" + shown);

                if (shown) return true;

                
                
                
                
                
                _log.LogWarning("[OI][ourdecree] Setup 后 isShowing=False ⇒ 克隆体已死但没被判出，丢弃并重建一次");
                _clone = null;
                _cloneFailed = false;
                if (!EnsureClone()) return false;
                if (IsShowing(_clone)) { Reflect.Call0(_clone, "Hide"); }
                int _scope2 = OurDecrees.BeginPanelScope();   
                try { _setupM.Invoke(_clone, new object[] { _ourData, null }); }
                finally { OurDecrees.EndPanelScope(); }
                bool shown2 = IsShowing(_clone);
                _log.LogInfo("[OI][ourdecree] 重建后｜cloneId=" + IdOf(_clone)
                    + " showing=" + shown2 + " data=" + NameOf(_ourData));
                if (!shown2) _log.LogWarning("[OI][ourdecree] 重建后仍打不开 ⇒ 本次放弃（下次点击再来）");
                return shown2;
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] Show failed: " + e.Message); return false; }
        }

        private static bool EnsureClone()
        {
            
            if (!IsUnityNull(_clone)) return true;
            if (_clone != null)
            {
                _log.LogWarning("[OI][ourdecree] 面板克隆体已被销毁（Unity 假 null）⇒ 重建");
                _clone = null;
                _cloneFailed = false;   
            }
            if (_cloneFailed) return false;
            try
            {
                var panels = Reflect.Static(_panelsType, "Instance");
                if (panels == null) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] Panels.Instance null"); return false; }
                _ourData = FindOurPanelData();
                if (_ourData == null)
                {
                    _cloneFailed = true;
                    _log.LogWarning("[OI][ourdecree] 没找到面板数据 " + OurDecrees.PanelName + "（数据注入是否生效？）");
                    return false;
                }
                var template = Reflect.Prop(panels, "OneTimeDecreesPanel");
                if (template == null) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] 模板面板 null"); return false; }

                var go = (GameObject)Reflect.Prop(template, "gameObject");
                if (go == null) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] 模板 gameObject null"); return false; }

                var cloneGo = UnityEngine.Object.Instantiate(go, go.transform.parent);
                cloneGo.name = "Oikonomia Decrees Panel (clone)";
                
                
                var parentT = cloneGo.transform.parent;
                bool parentActive = parentT != null && parentT.gameObject.activeInHierarchy;
                cloneGo.SetActive(true);
                _log.LogInfo("[OI][ourdecree] 克隆体已激活｜parent=" + (parentT == null ? "<null>" : parentT.name)
                    + " parentActiveInHierarchy=" + parentActive
                    + " activeInHierarchy=" + cloneGo.activeInHierarchy);

                
                
                
                try
                {
                    var tplComp2 = template as Component;
                    if (tplComp2 == null) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] 模板面板不是 Component"); return false; }
                    
                    UnityEngine.Object.Destroy(cloneGo);
                    _clone = InstantiateComponent(tplComp2, _panelType, parentT);
                    if (_clone != null)
                    {
                        var cc2 = _clone as Component;
                        cloneGo = cc2 == null ? null : cc2.gameObject;
                        if (cloneGo != null)
                        {
                            cloneGo.name = "Oikonomia Decrees Panel (clone)";
                            cloneGo.SetActive(true);
                            _log.LogInfo("[OI][ourdecree] 面板改用泛型 Instantiate 克隆成功｜go=" + cloneGo.name
                                + " activeInHierarchy=" + cloneGo.activeInHierarchy);
                        }
                    }
                    if (_clone == null) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] 泛型 Instantiate 未取到面板组件"); return false; }
                }
                catch (Exception eComp) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] 取面板组件失败: " + eComp.Message); return false; }

                _setupM = Reflect.FindMethod(_panelType, "Setup");
                if (_setupM == null) { _cloneFailed = true; _log.LogWarning("[OI][ourdecree] Setup not found"); return false; }

                
                
                bool inherited = IsShowing(_clone);
                if (inherited) { Reflect.Call0(_clone, "Hide"); _log.LogInfo("[OI][ourdecree] 克隆体继承了 isShowing=1，已 Hide 清零"); }

                
                int _scope = OurDecrees.BeginPanelScope();   
                if (_scope >= 0) _log.LogInfo("[OI][ourdecree] 面板作用域：Setup 期间摘掉非我方法令 " + _scope + " 条（返回后放回）");
                try { _setupM.Invoke(_clone, new object[] { _ourData, null }); }
                finally { OurDecrees.EndPanelScope(); }

                
                try
                {
                    object props = Reflect.Prop(_ourData, "OneTimeDecreesPanelProperties");
                    _log.LogInfo("[OI][paneldata] Title=" + Reflect.Str(Reflect.Prop(props, "Title"))
                        + " | Subtitle=" + Reflect.Str(Reflect.Prop(props, "Subtitle"))
                        + " | Max=" + Reflect.ToInt(Reflect.Prop(props, "MaxNumberOfEnactedDecrees")));
                }
                catch (Exception eData) { _log.LogWarning("[OI][paneldata] 读取失败: " + eData.Message); }

                
                try
                {
                    var cloneComp = _clone as Component;
                    var root = cloneComp == null ? null : cloneComp.transform;
                    var desc = root == null ? null : root.Find("Container/One-Time Decrees Container/Top/Main Panel Description");
                    if (desc == null) _log.LogInfo("[OI][subtitle] 找不到 Main Panel Description 节点");
                    else
                    {
                        string txt = "<无 text 属性>";
                        var comps = desc.gameObject.GetComponents<Component>();
                        for (int ci = 0; ci < comps.Length; ci++)
                        {
                            if (comps[ci] == null) continue;
                            object v = Reflect.Prop(comps[ci], "text");
                            if (v is string) { txt = (string)v; break; }
                        }
                        
                        try
                        {
                            var rtS = desc.gameObject.GetComponent<RectTransform>();
                            string g = rtS == null ? "<无RT>" : ("size=" + rtS.sizeDelta + " pos=" + rtS.anchoredPosition
                                + " anchorMin=" + rtS.anchorMin + " pivot=" + rtS.pivot + " world=" + rtS.position);
                            string tp = "";
                            var cs = desc.gameObject.GetComponents<Component>();
                            for (int qi = 0; qi < cs.Length; qi++)
                            {
                                if (cs[qi] == null) continue;
                                object fs2 = Reflect.Prop(cs[qi], "fontSize");
                                if (fs2 == null) continue;
                                tp = " fontSize=" + fs2 + " wrap=" + Reflect.Prop(cs[qi], "enableWordWrapping")
                                   + " overflow=" + Reflect.Prop(cs[qi], "overflowMode");
                                object ti = Reflect.Prop(cs[qi], "textInfo");
                                if (ti != null) tp += " lines=" + Reflect.Prop(ti, "lineCount");
                                break;
                            }
                            _log.LogInfo("[OI][subtitle][geo] " + g + tp);

                            
                            
                            try
                            {
                                object tmpX = null;
                                var csX = desc.gameObject.GetComponents<Component>();
                                for (int xi = 0; xi < csX.Length; xi++)
                                {
                                    if (csX[xi] == null) continue;
                                    if (Reflect.Prop(csX[xi], "fontSize") != null) { tmpX = csX[xi]; break; }
                                }
                                if (tmpX != null)
                                {
                                    if (!Reflect.ToBool(Reflect.Prop(tmpX, "enabled"))) Reflect.SetPropOrField(tmpX, "enabled", true);
                                    var tx = tmpX.GetType();
                                    var mAll = tx.GetMethod("SetAllDirty", Type.EmptyTypes);
                                    var mForce = tx.GetMethod("ForceMeshUpdate", Type.EmptyTypes);
                                    var mVerts = tx.GetMethod("SetVerticesDirty", Type.EmptyTypes);
                                    _log.LogInfo("[OI][subtitle][sync] SetAllDirty=" + (mAll != null)
                                        + " ForceMeshUpdate=" + (mForce != null) + " SetVerticesDirty=" + (mVerts != null));
                                    try { if (mAll != null) mAll.Invoke(tmpX, null); } catch (Exception eA) { _log.LogWarning("[OI][subtitle][sync] SetAllDirty 抛: " + eA.Message); }
                                    try { if (mVerts != null) mVerts.Invoke(tmpX, null); } catch { }
                                    try { if (mForce != null) mForce.Invoke(tmpX, null); } catch (Exception eF) { _log.LogWarning("[OI][subtitle][sync] ForceMeshUpdate 抛: " + eF.Message); }
                                    
                                    var mAll2 = tmpX.GetType().GetMethod("SetAllDirty", Type.EmptyTypes);
                                    bool isTmp = Reflect.Prop(tmpX, "textInfo") != null;
                                    
                                    object aProp = Reflect.Prop(tmpX, "alpha");
                                    string colStr = "";
                                    try { colStr = Reflect.Prop(tmpX, "color").ToString(); } catch { }
                                    var lsc = desc.localScale;
                                    _log.LogInfo("[OI][subtitle][vis] tmpAlpha=" + (aProp == null ? "?" : aProp.ToString())
                                        + " color=" + colStr + " localScale=" + lsc
                                        + " text=[" + (Reflect.Prop(tmpX, "text") as string ?? "?") + "]");
                                    if (aProp != null && Reflect.ToFloat(aProp) <= 0f)
                                    {
                                        bool okA = Reflect.SetPropOrField(tmpX, "alpha", 1f);
                                        _log.LogInfo("[OI][subtitle][vis] tmpAlpha=0 ⇒ 置 1, 结果=" + okA);
                                    }
                                    if (lsc.x == 0f || lsc.y == 0f)
                                    {
                                        desc.localScale = new Vector3(1f, 1f, 1f);
                                        _log.LogInfo("[OI][subtitle][vis] localScale 含 0 ⇒ 置 (1,1,1)");
                                    }
                                    _log.LogInfo("[OI][subtitle][kind] isTMP=" + isTmp
                                        + " hasFont=" + (Reflect.Prop(tmpX, "font") != null)
                                        + " vertOverflow=" + Reflect.Prop(tmpX, "verticalOverflow")
                                        + " horizOverflow=" + Reflect.Prop(tmpX, "horizontalOverflow")
                                        + " resizeBestFit=" + Reflect.Prop(tmpX, "resizeTextForBestFit"));

                                    if (!isTmp)
                                    {
                                        
                                        
                                        var rtL = desc.gameObject.GetComponent<RectTransform>();
                                        if (rtL != null)
                                        {
                                            rtL.sizeDelta = new Vector2(rtL.sizeDelta.x, 44f);
                                            _log.LogInfo("[OI][subtitle][kind] 高度设为 44 ⇒ " + rtL.sizeDelta);
                                        }
                                        bool okV = Reflect.SetPropOrField(tmpX, "verticalOverflow", 1);   
                                        bool okH = Reflect.SetPropOrField(tmpX, "horizontalOverflow", 1); 
                                        bool okB = Reflect.SetPropOrField(tmpX, "resizeTextForBestFit", true);
                                        _log.LogInfo("[OI][subtitle][kind] 设 verticalOverflow=" + okV
                                            + " horizontalOverflow=" + okH + " bestFit=" + okB);
                                        try { if (mAll2 != null) mAll2.Invoke(tmpX, null); } catch { }
                                    }

                                    var tiX = Reflect.Prop(tmpX, "textInfo");
                                    _log.LogInfo("[OI][subtitle][sync] 之后 lines=" + (tiX == null ? -1 : Reflect.ToInt(Reflect.Prop(tiX, "lineCount")))
                                        + " enabled=" + Reflect.Prop(tmpX, "enabled"));
                                }
                            }
                            catch (Exception eSync) { _log.LogWarning("[OI][subtitle][sync] 失败: " + eSync.Message); }

                            
                            try
                            {
                                object tmpC = null;
                                var cs2 = desc.gameObject.GetComponents<Component>();
                                for (int fi = 0; fi < cs2.Length; fi++)
                                {
                                    if (cs2[fi] == null) continue;
                                    if (Reflect.Prop(cs2[fi], "fontSize") != null) { tmpC = cs2[fi]; break; }
                                }
                                if (tmpC != null)
                                {
                                    object en = Reflect.Prop(tmpC, "enabled");
                                    _log.LogInfo("[OI][subtitle][state] tmp.enabled=" + en);
                                    if (en is bool && !(bool)en)
                                    {
                                        bool ok = Reflect.SetPropOrField(tmpC, "enabled", true);
                                        _log.LogInfo("[OI][subtitle][state] TMP 原为禁用 ⇒ 已启用, 结果=" + ok);
                                    }
                                }
                                
                                var t2 = desc;
                                int depth = 0;
                                while (t2 != null && depth < 6)
                                {
                                    
                                    string a = "-";
                                    try
                                    {
                                        var cgType = FindTypeAnywhere("UnityEngine.CanvasGroup");
                                        if (cgType != null)
                                        {
                                            var gcm = t2.gameObject.GetType().GetMethods();
                                            for (int gm = 0; gm < gcm.Length; gm++)
                                            {
                                                var mm = gcm[gm];
                                                if (mm.Name != "GetComponent" || !mm.IsGenericMethodDefinition) continue;
                                                if (mm.GetParameters().Length != 0) continue;
                                                var cgObj = mm.MakeGenericMethod(cgType).Invoke(t2.gameObject, null);
                                                if (cgObj != null) { var al = Reflect.Prop(cgObj, "alpha"); a = al == null ? "?" : al.ToString(); }
                                                break;
                                            }
                                        }
                                    }
                                    catch { }
                                    _log.LogInfo("[OI][subtitle][anc] " + depth + " " + t2.name
                                        + " active=" + t2.gameObject.activeSelf + " alpha=" + a);
                                    t2 = t2.parent; depth++;
                                }
                                
                                var rtZ = desc.gameObject.GetComponent<RectTransform>();
                                if (rtZ != null && rtZ.sizeDelta.y <= 0f)
                                {
                                    rtZ.sizeDelta = new Vector2(rtZ.sizeDelta.x, 32f);
                                    _log.LogInfo("[OI][subtitle][state] 高度原为 0 ⇒ 撑到 32");
                                }
                            }
                            catch (Exception eS2) { _log.LogWarning("[OI][subtitle][state] 失败: " + eS2.Message); }

                            
                            
                            try
                            {
                                var rtFit = desc.gameObject.GetComponent<RectTransform>();
                                object tmpFit = null;
                                var csFit = desc.gameObject.GetComponents<Component>();
                                for (int fi = 0; fi < csFit.Length; fi++)
                                {
                                    if (csFit[fi] == null) continue;
                                    if (Reflect.Prop(csFit[fi], "fontSize") != null) { tmpFit = csFit[fi]; break; }
                                }
                                if (rtFit != null && tmpFit != null)
                                {
                                    Reflect.Call0(tmpFit, "ForceMeshUpdate");
                                    object tiFit = Reflect.Prop(tmpFit, "textInfo");
                                    int lines = tiFit == null ? 0 : Reflect.ToInt(Reflect.Prop(tiFit, "lineCount"));
                                    float fsz = Reflect.ToFloat(Reflect.Prop(tmpFit, "fontSize"));
                                    float need = lines * fsz * 1.5f;
                                    _log.LogInfo("[OI][subtitle][fit] lines=" + lines + " fontSize=" + fsz
                                        + " needH=" + need + " curH=" + rtFit.sizeDelta.y);
                                    if (lines >= 2 && need > rtFit.sizeDelta.y)
                                    {
                                        rtFit.sizeDelta = new Vector2(rtFit.sizeDelta.x, need);
                                        _log.LogInfo("[OI][subtitle][fit] 已把高度撑到 " + need);
                                    }
                                }
                            }
                            catch (Exception eFit) { _log.LogWarning("[OI][subtitle][fit] 失败: " + eFit.Message); }
                        }
                        catch (Exception eG) { _log.LogWarning("[OI][subtitle][geo] 失败: " + eG.Message); }
                        _log.LogInfo("[OI][subtitle] node=Main Panel Description activeSelf=" + desc.gameObject.activeSelf
                            + " inHierarchy=" + desc.gameObject.activeInHierarchy
                            + " text=[" + txt + "]");
                    }
                }
                catch (Exception eSub) { _log.LogWarning("[OI][subtitle] 读取失败: " + eSub.Message); }

                
                
                try
                {
                    var cloneComp2 = _clone as Component;
                    var root2 = cloneComp2 == null ? null : cloneComp2.transform;
                    var desc2 = root2 == null ? null : root2.Find("Container/One-Time Decrees Container/Top/Main Panel Description");
                    if (desc2 != null)
                    {
                        if (!desc2.gameObject.activeSelf) { desc2.gameObject.SetActive(true); _log.LogInfo("[OI][subtitle] 节点原为隐藏，已激活"); }
                        string want = "我若甘心做这事，就有赏赐；若不甘心做，也是托付(Oikonomia)给我的。";
                        var comps2 = desc2.gameObject.GetComponents<Component>();
                        for (int ci = 0; ci < comps2.Length; ci++)
                        {
                            if (comps2[ci] == null) continue;
                            object cur = Reflect.Prop(comps2[ci], "text");
                            if (!(cur is string)) continue;
                            if (string.IsNullOrEmpty((string)cur))
                            {
                                bool ok = Reflect.SetPropOrField(comps2[ci], "text", want);
                                _log.LogInfo("[OI][subtitle] Setup 没写入 ⇒ 由我们直写 TMP，结果=" + ok);
                            }
                            else _log.LogInfo("[OI][subtitle] Setup 已写入，保持原样 text=[" + cur + "]");
                            break;
                        }
                    }
                }
                catch (Exception eFb) { _log.LogWarning("[OI][subtitle] 兜底失败: " + eFb.Message); }

                var dataName = NameOf(Reflect.Prop(_clone, "currentOneTimeDecreesPanelData"));
                _log.LogInfo("[OI][ourdecree] 克隆完成｜cloneId=" + IdOf(_clone)
                    + " ownDataId=" + IdOf(_ourData)
                    + " inheritedShowing=" + inherited
                    + " showingNow=" + IsShowing(_clone)
                    + " boundName=" + dataName
                    + " boundOk=" + (dataName == OurDecrees.PanelName));
                return true;
            }
            catch (Exception e)
            {
                _cloneFailed = true;
                _log.LogWarning("[OI][ourdecree] clone failed: " + e.Message);
                return false;
            }
        }

        private static object FindOurPanelData()
        {
            try
            {
                if (_edmType == null) return null;
                object list = Reflect.Static(_edmType, "OneTimeDecreesPanelData");
                int n = Reflect.ListCount(list);
                var itemProp = list == null ? null : list.GetType().GetProperty("Item");
                for (int i = 0; i < n && itemProp != null; i++)
                {
                    object item = itemProp.GetValue(list, new object[] { i });
                    if (NameOf(item) == OurDecrees.PanelName) return item;
                }
                _log.LogWarning("[OI][ourdecree] 面板数据列表 count=" + n + "，未命中 " + OurDecrees.PanelName);
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] find panel data failed: " + e.Message); }
            return null;
        }

        
        private static int _setupCount;

        private static void Post_NavSetupMain(object __instance)
        {
            try
            {
                _setupCount++;
                
                
                
                bool oldNull = _buttonGo == null;
                _log.LogInfo("[OI][ourdecree] NavigationPanel.Setup 结束（第 " + _setupCount + " 次）"
                    + " | 旧克隆UnityNull=" + oldNull + " ⇒ 重新插入");
                
                
                
                
                
                
                
                
                
                
                
                
                
                try
                {
                    if (_buttonGo != null) UnityEngine.Object.Destroy(_buttonGo);
                }
                catch (Exception eD) { _log.LogWarning("[OI][ourdecree] 销毁旧克隆失败: " + eD.Message); }

                _ourToggle = null;
                _buttonGo = null;
                _buttonAttempts = 0;
                _nextTryAt = 0f;
                EnsureButton();

                
                try
                {
                    var panels6 = Reflect.Static(_panelsType, "Instance");
                    object nav6 = panels6 == null ? null : Reflect.Prop(panels6, "NavigationPanel");
                    object cont6 = nav6 == null ? null : Reflect.Prop(nav6, "panelToggleContainer");
                    object list6 = nav6 == null ? null : Reflect.Prop(nav6, "instantiatedPanelToggles");
                    var tr6 = cont6 as Transform;
                    int listN = Reflect.ListCount(list6);
                    int childN = tr6 == null ? -1 : tr6.childCount;
                    _log.LogInfo("[OI][invariant] list.Count=" + listN + " container.childCount-1=" + (childN - 1)
                        + (listN == childN - 1 ? "（一致 ✓）" : "（不一致 ✗ 有外来子物体或 List 里有已销毁项）"));
                }
                catch (Exception e6) { _log.LogWarning("[OI][invariant] 自检失败: " + e6.Message); }
                DumpContainer("afterSetup");
            }
            catch (Exception e) { _log.LogWarning("[OI][ourdecree] Post_NavSetupMain failed: " + e.Message); }
        }

        
        private static void Post_NavSetup(object __instance)
        {
            
            if (_buttonGo != null && IsDestroyed(_buttonGo))
            {
                _log.LogWarning("[OI][ourdecree] 导航栏重建后我们的按钮已消失（被原版刷新清掉），立即重建");
                _ourToggle = null; _buttonGo = null; _buttonAttempts = 0;
            }
            EnsureButton();
            DumpContainer("pre");

            if (_diagLogged) return;
            _diagLogged = true;
            try
            {
                object tpl = Reflect.Prop(__instance, "templatePanelToggle") ?? Reflect.Prop(__instance, "TemplatePanelToggle");
                if (tpl == null) { _log.LogWarning("[OI][nav] templatePanelToggle 取不到"); return; }

                var comp = (Component)tpl;
                var g = comp == null ? null : comp.gameObject;
                _log.LogInfo("[OI][nav] template=" + (g == null ? "<null>" : g.name)
                    + " parent=" + (g == null || g.transform.parent == null ? "<null>" : g.transform.parent.name)
                    + " siblings=" + (g == null || g.transform.parent == null ? -1 : g.transform.parent.childCount));

                if (g != null)
                {
                    var comps = g.GetComponents<Component>();
                    var sb = new System.Text.StringBuilder();
                    for (int i = 0; i < comps.Length; i++)
                    {
                        if (comps[i] == null) continue;
                        if (i > 0) sb.Append(" | ");
                        sb.Append(comps[i].GetType().Name);
                    }
                    _log.LogInfo("[OI][nav] components: " + sb);
                    _log.LogInfo("[OI][nav] children=" + g.transform.childCount);
                }
            }
            catch (Exception e) { _log.LogWarning("[OI][nav] diag failed: " + e.Message); }
        }

        
        
        private static Type FindTypeAnywhere(string fullName)
        {
            var t = Reflect.FindType(_asm, fullName);
            if (t != null) return t;
            try
            {
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        var x = a.GetType(fullName);
                        if (x != null) return x;
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        private static void DumpTree(Transform t, int depth, int maxDepth, ref int budget, string tag)
        {
            if (budget <= 0 || t == null || depth > maxDepth) return;
            int n = t.childCount;
            int lim = n > 12 ? 12 : n;
            for (int i = 0; i < lim; i++)
            {
                var ch = t.GetChild(i);
                if (ch == null) continue;
                var go = ch.gameObject;
                var rt = go.GetComponent<RectTransform>();
                string geo = rt == null ? "" : (" pos=" + rt.anchoredPosition + " size=" + rt.sizeDelta + " world=" + rt.position);
                _log.LogInfo("[OI][tree:" + tag + "] " + new string((char)32, depth * 2) + "- " + go.name
                    + " active=" + go.activeSelf + "/" + go.activeInHierarchy + geo);
                budget--;
                if (budget <= 0) return;
                DumpTree(ch, depth + 1, maxDepth, ref budget, tag);
            }
            if (n > lim) _log.LogInfo("[OI][tree:" + tag + "] " + new string((char)32, depth * 2) + "  ...(" + (n - lim) + " more)");
        }

        
        private static object PropEither(object obj, params string[] names)
        {
            foreach (var n in names)
            {
                var v = Reflect.Prop(obj, n);
                if (v != null) return v;
            }
            return null;
        }

        private static bool IsShowing(object panel)
        {
            try { return Reflect.ToBool(PropEither(panel, "isShowing", "IsShowing")); }
            catch { return false; }
        }

        



        private static bool IsDestroyed(object o) => IsUnityNull(o);

        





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

        private static string NameOf(object data)
        {
            if (data == null) return "<null>";
            try { return Reflect.Str(Reflect.Prop(data, "NameInDatabase")) ?? "<empty>"; }
            catch { return "<err>"; }
        }

        private static string IdOf(object o)
        {
            if (o == null) return "-1";
            try
            {
                var uo = o as UnityEngine.Object;
                return uo == null ? "?" : uo.GetInstanceID().ToString();
            }
            catch { return "?"; }
        }
    }
}
