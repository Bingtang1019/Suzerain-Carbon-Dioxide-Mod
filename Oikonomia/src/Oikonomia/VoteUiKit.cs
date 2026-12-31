using System;
using BepInEx.Logging;
using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oikonomia
{
    















    internal static class VoteUiKit
    {
        private static ManualLogSource _log;
        private static int _warned;

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _warned = 0;
        }

        internal static void Warn(string msg)
        {
            try
            {
                if (_warned++ < 40 && _log != null) _log.LogWarning("[OI][voteui] " + msg);
            }
            catch { }
        }

        
        
        

        
        internal static GameObject NewGo(string name, Transform parent)
        {
            GameObject go = null;
            try
            {
                go = new GameObject(name, new Il2CppSystem.Type[] { Il2CppType.Of<RectTransform>() });
            }
            catch (Exception e)
            {
                Warn("new GameObject(name,{RectTransform}) 失败：" + (e.InnerException ?? e).GetType().Name
                    + " " + (e.InnerException ?? e).Message);
            }
            if (go == null)
            {
                try
                {
                    go = new GameObject(name);
                    go.AddComponent<RectTransform>();
                }
                catch (Exception e2)
                {
                    Warn("new GameObject(name) + AddComponent<RectTransform> 失败："
                        + (e2.InnerException ?? e2).GetType().Name + " " + (e2.InnerException ?? e2).Message);
                    return null;
                }
            }
            if (parent != null)
            {
                try { go.transform.SetParent(parent, false); }
                catch (Exception e3) { Warn("SetParent 失败：" + e3.Message); }
            }
            return go;
        }

        
        internal static RectTransform Rect(string name, Transform parent, float x1, float y1, float x2, float y2)
        {
            GameObject go = NewGo(name, parent);
            if (go == null) return null;
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) { Warn("Rect(" + name + ")：新节点上没有 RectTransform"); return null; }
            try
            {
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(x1, -y1);
                rt.sizeDelta = new Vector2(Math.Max(0f, x2 - x1), Math.Max(0f, y2 - y1));
                rt.localScale = new Vector3(1f, 1f, 1f);
            }
            catch (Exception e) { Warn("Rect(" + name + ") 摆位失败：" + e.Message); }
            return rt;
        }

        internal static RectTransform Rect(string name, Transform parent, VotePanelV2Plan.Box b)
        {
            return Rect(name, parent, b.X1, b.Y1, b.X2, b.Y2);
        }

        
        
        
        
        
        
        
        
        

        
        internal static void ApplyAnchors(RectTransform rt, VotePanelV2Plan.Box b, float designW, float designH)
        {
            if (rt == null) return;
            try
            {
                rt.anchorMin = new Vector2(b.X1 / designW, 1f - b.Y2 / designH);
                rt.anchorMax = new Vector2(b.X2 / designW, 1f - b.Y1 / designH);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                rt.localScale = new Vector3(1f, 1f, 1f);
            }
            catch (Exception e) { Warn("ApplyAnchors(" + rt.name + ") 失败：" + e.Message); }
        }

        
        internal static RectTransform AnchorRect(string name, Transform parent, VotePanelV2Plan.Box b,
            float designW, float designH)
        {
            GameObject go = NewGo(name, parent);
            if (go == null) return null;
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) { Warn("AnchorRect(" + name + ")：新节点上没有 RectTransform"); return null; }
            try { rt.pivot = new Vector2(0.5f, 0.5f); } catch { }
            ApplyAnchors(rt, b, designW, designH);
            return rt;
        }

        
        internal static void RotateZ(RectTransform rt, float deg)
        {
            if (rt == null) return;
            try { rt.localRotation = Quaternion.Euler(0f, 0f, deg); }
            catch (Exception e) { Warn("RotateZ(" + rt.name + ") 失败：" + e.Message); }
        }

        
        internal static RectTransform Stretch(string name, Transform parent)
        {
            GameObject go = NewGo(name, parent);
            if (go == null) return null;
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) return null;
            try
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                rt.localScale = new Vector3(1f, 1f, 1f);
            }
            catch (Exception e) { Warn("Stretch(" + name + ") 失败：" + e.Message); }
            return rt;
        }

        
        
        

        internal static Image AddImage(GameObject go)
        {
            if (go == null) return null;
            try
            {
                var img = go.AddComponent<Image>();
                if (img != null) return img;
            }
            catch (Exception e)
            {
                Warn("AddComponent<Image> 失败，改走 AddComponent(Il2CppType)："
                    + (e.InnerException ?? e).GetType().Name + " " + (e.InnerException ?? e).Message);
            }
            try { return go.AddComponent(Il2CppType.From(typeof(Image))) as Image; }
            catch (Exception e2) { Warn("AddComponent(Image) 兜底也失败：" + e2.Message); return null; }
        }

        
        internal static Image Img(RectTransform rt, Color color, Sprite sprite = null,
            bool preserveAspect = false, bool raycast = false, bool sliced = false)
        {
            if (rt == null) return null;
            var img = AddImage(rt.gameObject);
            if (img == null) { Warn("Img(" + rt.name + ")：没挂上 Image"); return null; }
            try
            {
                img.type = Image.Type.Simple;
                img.color = color;
                img.raycastTarget = raycast;
                if (sprite != null)
                {
                    img.sprite = sprite;
                    img.preserveAspect = preserveAspect;
                    
                    
                    if (sliced && HasBorder(sprite) && FitsBorder(rt, sprite))
                    {
                        img.type = Image.Type.Sliced;
                        try { img.pixelsPerUnitMultiplier = 1f; } catch { }
                    }
                }
                img.enabled = true;
            }
            catch (Exception e) { Warn("Img(" + rt.name + ") 配置失败：" + e.Message); }
            return img;
        }

        




        internal static bool HasBorder(Sprite sp)
        {
            if (sp == null) return false;
            try
            {
                Vector4 b = sp.border;
                return b.x > 0f || b.y > 0f || b.z > 0f || b.w > 0f;
            }
            catch { return false; }
        }

        





        internal static bool FitsBorder(RectTransform rt, Sprite sp)
        {
            if (rt == null || sp == null) return false;
            try
            {
                Vector4 b = sp.border;
                
                
                
                
                float w = 0f, h = 0f;
                try { Rect r = rt.rect; w = r.width; h = r.height; } catch { }
                if (w <= 0.001f || h <= 0.001f)
                {
                    w = (rt.anchorMax.x - rt.anchorMin.x) * VotePanelSelfPlan.CanvasW;
                    h = (rt.anchorMax.y - rt.anchorMin.y) * VotePanelSelfPlan.CanvasH;
                }
                if (w <= 0.001f || h <= 0.001f)
                {
                    Vector2 sd = rt.sizeDelta;
                    w = sd.x; h = sd.y;
                }
                return w >= (b.x + b.z + 2f) && h >= (b.y + b.w + 2f);
            }
            catch { return false; }
        }

        
        internal static string BorderText(Sprite sp)
        {
            if (sp == null) return "border=∅";
            try
            {
                Vector4 b = sp.border;
                return "border=(" + b.x.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)
                    + "," + b.z.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)
                    + "," + b.y.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)
                    + "," + b.w.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + ")";
            }
            catch { return "border=?"; }
        }

        









        internal static void MirrorType(RectTransform rt, Image img, Sprite sp, string typeName)
        {
            if (img == null) return;
            try
            {
                if (string.Equals(typeName, "Sliced", StringComparison.Ordinal))
                    img.type = (sp != null && HasBorder(sp) && FitsBorder(rt, sp))
                        ? Image.Type.Sliced : Image.Type.Simple;
                else if (string.Equals(typeName, "Tiled", StringComparison.Ordinal))
                    img.type = Image.Type.Tiled;
                else if (string.Equals(typeName, "Filled", StringComparison.Ordinal))
                    img.type = Image.Type.Filled;
                else
                    img.type = Image.Type.Simple;
            }
            catch (Exception e) { Warn("MirrorType(" + (rt != null ? rt.name : "?") + ") 失败：" + e.Message); }
        }

        
        
        

        internal static TextMeshProUGUI AddTmp(GameObject go)
        {
            if (go == null) return null;
            try
            {
                var t = go.AddComponent<TextMeshProUGUI>();
                if (t != null) return t;
            }
            catch (Exception e)
            {
                Warn("AddComponent<TextMeshProUGUI> 失败，改走 AddComponent(Il2CppType)："
                    + (e.InnerException ?? e).GetType().Name + " " + (e.InnerException ?? e).Message);
            }
            try { return go.AddComponent(Il2CppType.From(typeof(TextMeshProUGUI))) as TextMeshProUGUI; }
            catch (Exception e2) { Warn("AddComponent(TextMeshProUGUI) 兜底也失败：" + e2.Message); return null; }
        }

        






        internal static TextMeshProUGUI Txt(RectTransform rt, string text, float fontSize, Color color,
            TextAlignmentOptions align, TMP_FontAsset font, bool wrap = false)
        {
            if (rt == null) return null;
            var tmp = AddTmp(rt.gameObject);
            if (tmp == null) { Warn("Txt(" + rt.name + ")：没挂上 TMP"); return null; }
            try
            {
                if (font != null) tmp.font = font;
                tmp.fontSize = fontSize;
                tmp.color = color;
                tmp.alignment = align;
                tmp.raycastTarget = false;
                tmp.enableAutoSizing = false;
                try { tmp.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; }
                catch { }
                try { tmp.overflowMode = TextOverflowModes.Overflow; }
                catch { }
                tmp.richText = false;
                tmp.text = text ?? "";
            }
            catch (Exception e) { Warn("Txt(" + rt.name + ") 配置失败：" + e.Message); }
            return tmp;
        }

        
        
        

        internal static Button AddButton(GameObject go)
        {
            if (go == null) return null;
            try
            {
                var b = go.AddComponent<Button>();
                if (b != null) return b;
            }
            catch (Exception e)
            {
                Warn("AddComponent<Button> 失败，改走 AddComponent(Il2CppType)："
                    + (e.InnerException ?? e).GetType().Name + " " + (e.InnerException ?? e).Message);
            }
            try { return go.AddComponent(Il2CppType.From(typeof(Button))) as Button; }
            catch (Exception e2) { Warn("AddComponent(Button) 兜底也失败：" + e2.Message); return null; }
        }

        



        internal static Button Btn(RectTransform rt, Image target, Action onClick)
        {
            if (rt == null) return null;
            var b = AddButton(rt.gameObject);
            if (b == null) { Warn("Btn(" + rt.name + ")：没挂上 Button"); return null; }
            try
            {
                if (target != null)
                {
                    b.targetGraphic = target;
                    target.raycastTarget = true;
                }
                b.transition = Selectable.Transition.None;
                b.interactable = true;
                if (onClick != null)
                {
                    UnityEngine.Events.UnityAction act = new Action(onClick);
                    b.onClick.AddListener(act);
                }
            }
            catch (Exception e) { Warn("Btn(" + rt.name + ") 配置失败：" + e.Message); }
            return b;
        }

        
        
        
        
        
        
        
        

        






        internal static Button BtnRing(RectTransform rt, Image target, Action onClick,
            Action<bool> onHover = null)
        {
            var b = Btn(rt, target, onClick);
            if (b == null) return null;
            var ring = RingImage(rt);
            if (ring == null) return b;
            
            
            
            AttachHover(rt, ring, null, null, onHover);
            return b;
        }

        




        internal static Image RingImage(RectTransform host)
        {
            if (host == null) return null;
            var sp = VoteArt.RingRect();
            if (sp == null) { Warn("RingImage(" + host.name + ")：描边圈贴图取不到 ⇒ 该按钮没有悬停高亮"); return null; }
            var ringRt = Stretch("Selected", host);
            if (ringRt == null) return null;
            var img = Img(ringRt, Color.white, sp, false, false, true);
            if (img != null) img.enabled = false;
            return img;
        }

        




        internal static VoteHoverFx.State AttachHover(RectTransform rt, Image ring, RectTransform scaleRoot,
            RectTransform scaleIcon, Action<bool> onHover)
        {
            if (rt == null) return null;
            var st = VoteHoverFx.Attach(rt, ring, scaleRoot, scaleIcon, onHover);
            if (st == null) Warn("AttachHover(" + rt.name + ")：悬停事件没挂上 ⇒ 该按钮没有悬停特效");
            return st;
        }

        
        
        

        



        internal static GameObject CreateCanvas(string name, int sortingOrder, out Canvas canvas, out CanvasScaler scaler)
        {
            canvas = null; scaler = null;
            GameObject go = NewGo(name, null);
            if (go == null) { Warn("CreateCanvas：节点没造出来"); return null; }

            try
            {
                canvas = go.AddComponent<Canvas>();
                if (canvas == null) { Warn("CreateCanvas：AddComponent<Canvas> 返回空"); return null; }
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = sortingOrder;
                canvas.pixelPerfect = false;
                try { canvas.overrideSorting = true; } catch { }
            }
            catch (Exception e) { Warn("CreateCanvas: Canvas 配置失败：" + (e.InnerException ?? e).Message); }

            try
            {
                scaler = go.AddComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(VotePanelSelfPlan.CanvasW, VotePanelSelfPlan.CanvasH);
                    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    
                    
                    
                    
                    scaler.matchWidthOrHeight = VotePanelSelfPlan.CanvasMatchWidthOrHeight;
                }
                else Warn("CreateCanvas：AddComponent<CanvasScaler> 返回空（分辨率可能不按 1920×1080 缩放）");
            }
            catch (Exception e) { Warn("CreateCanvas: CanvasScaler 配置失败：" + (e.InnerException ?? e).Message); }

            try
            {
                var ray = go.AddComponent<GraphicRaycaster>();
                if (ray == null) Warn("CreateCanvas：AddComponent<GraphicRaycaster> 返回空（按钮可能点不动）");
            }
            catch (Exception e) { Warn("CreateCanvas: GraphicRaycaster 配置失败：" + (e.InnerException ?? e).Message); }

            return go;
        }

        
        
        

        internal static Color Of(VotePanelV2Plan.Rgb c, float a = 1f)
        {
            return new Color(c.R, c.G, c.B, a);
        }

        internal static Color Rgb(int r, int g, int b, float a = 1f)
        {
            return new Color(r / 255f, g / 255f, b / 255f, a);
        }
    }
}
