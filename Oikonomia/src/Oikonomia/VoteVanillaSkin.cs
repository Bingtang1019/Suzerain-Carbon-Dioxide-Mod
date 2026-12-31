using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.UI;

namespace Oikonomia
{
    

















    internal static class VoteVanillaSkin
    {
        private static ManualLogSource _log;
        







        private static readonly ArtHarvestLatch _latch = new ArtHarvestLatch();
        private static int _warned;

        



        internal static TMPro.TMP_FontAsset FinishFont;
        
        internal static float FinishFontSize;
        
        internal static Color FinishTextColor = UnityEngine.Color.white;

        
        internal sealed class Slot
        {
            internal Sprite Sprite;
            internal Color Color = UnityEngine.Color.white;
            internal string Path = "";
            internal string SpriteName = "";
            
            
            
            
            internal float RectW;
            
            internal float RectH;
            
            internal bool PreserveAspect;
            
            internal string ImageType = "";
            internal bool Ok { get { return Sprite != null; } }
            
            internal string RectText()
            {
                return RectW.ToString("0.##", CultureInfo.InvariantCulture) + "×"
                    + RectH.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        
        
        internal static readonly Slot Panel = new Slot();
        
        internal static readonly Slot Overlay = new Slot();
        
        internal static readonly Slot Separator = new Slot();
        
        internal static readonly Slot Card = new Slot();
        










        internal static readonly Slot Row = new Slot();
        
        internal static readonly Slot CardPos = new Slot();
        internal static readonly Slot CardNeu = new Slot();
        internal static readonly Slot CardNeg = new Slot();
        
        internal static readonly Slot BtnSign = new Slot();
        internal static readonly Slot BtnBack = new Slot();
        internal static readonly Slot BtnFinish = new Slot();
        
        internal static TMPro.TMP_FontAsset TitleFont;
        
        
        internal static float VanillaBandW, VanillaBandH, VanillaEmblemW, VanillaEmblemH;
        
        internal static bool? VanillaEmblemPreserveAspect;

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _latch.Reset();          
            _warned = 0;
            TitleFont = null;
            FinishFont = null;
            FinishFontSize = 0f;
            FinishTextColor = UnityEngine.Color.white;
            foreach (var s in All()) Reset(s);
        }

        




        internal static Color Opaque(Color c)
        {
            return new Color(c.r, c.g, c.b, 1f);
        }

        private static Slot[] All()
        {
            return new[]
            {
                Panel, Overlay, Separator, Card, Row, CardPos, CardNeu, CardNeg, BtnSign, BtnBack, BtnFinish
            };
        }

        private static void Reset(Slot s)
        {
            s.Sprite = null;
            s.Color = UnityEngine.Color.white;
            s.Path = "";
            s.SpriteName = "";
            s.RectW = 0f; s.RectH = 0f;
            s.PreserveAspect = false;
            s.ImageType = "";
        }

        internal static void Warn(string msg)
        {
            try
            {
                if (_warned++ < 30 && _log != null) _log.LogWarning("[OI][voteui][skin] " + msg);
            }
            catch { }
        }

        
        internal static int OkCount()
        {
            int n = 0;
            foreach (var s in All()) if (s.Ok) n++;
            return n;
        }

        




        private static void ClearDead()
        {
            foreach (var s in All())
            {
                try { if (s.Sprite == null) Reset(s); } catch { }
            }
        }

        
        internal static int SlotCount() { return All().Length; }

        
        
        

        





        internal static bool Harvest(Transform cloneRoot, object panel)
        {
            
            
            
            
            
            
            
            int aliveNow = OkCount();
            bool hadHarvest = _latch.Harvested;      
            if (!_latch.ShouldHarvest(aliveNow))
                return OkCount() > 0;                

            if (hadHarvest)
            {
                try
                {
                    _log?.LogInfo("[OI][voteui][skin] 换场景/读档 ⇒ 原版素材贴图已被 Unity 销毁：活着 "
                        + aliveNow + "/" + _latch.HarvestedOk + " ⇒ 清掉死槽重抓（第 "
                        + _latch.Generation + " 次）");
                }
                catch { }
                ClearDead();                         
            }
            try
            {
                if (cloneRoot == null) { Warn("✘ 克隆体根取不到 ⇒ 原版素材一个都抓不了（退回平涂色）"); return false; }

                
                var sb = new StringBuilder();
                int images = 0, withSprite = 0;
                Walk(cloneRoot, "", 0, sb, ref images, ref withSprite);
                _log?.LogInfo("[OI][voteui][skin] 原版克隆体 Image 普查｜节点 Image=" + images
                    + " 其中有 sprite 的=" + withSprite + " ⇒ 逐条如下：\n" + sb.ToString().TrimEnd());

                
                object backBtn = SafeProp(panel, "backButton");
                object finishBtn = SafeProp(panel, "finishButton");
                object tplApproval = SafeProp(panel, "templateDecreeApproval");
                object page = SafeProp(panel, "decreeDetailsPage");
                object signBtn = page == null ? null : SafeProp(page, "signButton");

                TakeButtonImage(BtnBack, backBtn, "backButton");
                TakeButtonImage(BtnFinish, finishBtn, "finishButton");
                TakeButtonImage(BtnSign, signBtn, "signButton");
                
                
                
                if (BtnBack.Ok) CopySlot(Row, BtnBack, "backButton→sordland_button（行/块底）");
                else if (BtnFinish.Ok) CopySlot(Row, BtnFinish, "finishButton→sordland_button（行/块底）");
                else Warn("✘ 行/块底取不到（backButton / finishButton 都为空）⇒ 行底仍是圆钮");
                if (signBtn == null)
                {
                    
                    Transform t = FindByName(cloneRoot, "Sign Button");
                    if (t != null) TakeImageOf(BtnSign, t, "节点 Sign Button");
                }

                
                if (tplApproval != null)
                {
                    var ab = SafeProp(tplApproval, "approvalBackground") as Image;
                    if (ab != null) TakeFromImage(Card, ab, "TemplateDecreeApproval.approvalBackground");
                    TakeSpriteField(CardPos, tplApproval, "positiveBackground", "TemplateDecreeApproval.positiveBackground");
                    TakeSpriteField(CardNeu, tplApproval, "neutralBackground", "TemplateDecreeApproval.neutralBackground");
                    TakeSpriteField(CardNeg, tplApproval, "negativeBackground", "TemplateDecreeApproval.negativeBackground");
                }
                else Warn("✘ templateDecreeApproval 取不到 ⇒ 行/卡底与三态底抓不了");

                
                Transform titleT = FindByName(cloneRoot, "Decree Details Title");
                if (titleT != null)
                {
                    try
                    {
                        var tmp = titleT.gameObject.GetComponent<TMPro.TextMeshProUGUI>();
                        if (tmp != null && tmp.font != null)
                        {
                            TitleFont = tmp.font;
                            _log?.LogInfo("[OI][voteui][skin] 标题字体 ← 原版 `Decree Details Title` 的 TMP："
                                + tmp.font.name);
                        }
                    }
                    catch (Exception e) { Warn("读 Decree Details Title 字体失败：" + e.Message); }
                }

                
                
                HarvestFinishText(finishBtn);

                _log?.LogInfo("[OI][voteui][skin] 原版素材抓取结果｜拿到 " + OkCount() + "/" + All().Length
                    + " 个角色：面板底=" + Tag(Panel) + " 遮罩=" + Tag(Overlay) + " 分隔线=" + Tag(Separator)
                    + " 行底(圆钮)=" + Tag(Card) + " 行/块底(9-slice 宽按钮)=" + Tag(Row)
                    + " 三态(负/中/正)=" + Tag(CardNeg) + "/" + Tag(CardNeu) + "/" + Tag(CardPos)
                    + " 按钮(签/回/完成)=" + Tag(BtnSign) + "/" + Tag(BtnBack) + "/" + Tag(BtnFinish));

                
                MeasureBanner(cloneRoot, "Banner");
                MeasureBanner(cloneRoot, "Country Icon");
                _log?.LogInfo("[OI][voteui][skin] 原版几何实测｜暗红带[" + "Banner]=" + Num(VanillaBandW) + "×" + Num(VanillaBandH)
                    + " · 国徽[Country Icon]=" + Num(VanillaEmblemW) + "×" + Num(VanillaEmblemH)
                    + " · Sign Button 的 Image=" + BtnSign.RectText() + "(" + BtnSign.ImageType + ")"
                    + " · Finish Button 的 Image=" + BtnFinish.RectText() + "(" + BtnFinish.ImageType + ")"
                    + " · Back Button 的 Image=" + BtnBack.RectText() + "(" + BtnBack.ImageType + ")"
                    + " ｜ 计划值：带高 " + Num(VotePanelSelfPlan.VanillaBandHeight)
                    + " 国徽 " + Num(VotePanelSelfPlan.VanillaEmblemSide) + "×" + Num(VotePanelSelfPlan.VanillaEmblemSide)
                    + " Sign " + Num(VotePanelSelfPlan.VanillaBtnSignSide) + "×" + Num(VotePanelSelfPlan.VanillaBtnSignSide)
                    + " Finish/Back " + Num(VotePanelSelfPlan.VanillaBtnWideW) + "×" + Num(VotePanelSelfPlan.VanillaBtnWideH)
                    + " ⇒ " + VanillaGeoVerdict());
                return OkCount() > 0;
            }
            catch (Exception e)
            {
                Warn("Harvest 异常（已吞）: " + e.GetType().Name + " " + e.Message);
                return false;
            }
            finally
            {
                
                
                try { _latch.MarkHarvested(OkCount()); } catch { }
            }
        }

        private static string Tag(Slot s)
        {
            return s.Ok ? (s.SpriteName + "(" + VoteUiKit.BorderText(s.Sprite) + ")") : "✘";
        }

        




        private static void HarvestFinishText(object finishButton)
        {
            try
            {
                var comp = finishButton as Component;
                if (comp == null) { Warn("✘ finishButton 取不到 ⇒ Finish 文字退回主字体/计划值"); return; }
                Transform t = FindByName(comp.transform, "Title Text");
                if (t == null)
                {
                    Warn("✘ Finish Button 子树里没有 `Title Text` 节点 ⇒ Finish 文字退回主字体/计划值");
                    return;
                }
                var tmp = t.gameObject.GetComponent<TMPro.TextMeshProUGUI>();
                if (tmp == null) { Warn("✘ `Finish Button/Title Text` 上没有 TMP ⇒ 退回主字体/计划值"); return; }
                if (tmp.font != null) FinishFont = tmp.font;
                try { FinishFontSize = tmp.fontSize; } catch { }
                try { FinishTextColor = tmp.color; } catch { }
                _log?.LogInfo("[OI][voteui][skin] Finish 文字 ← 原版 `Finish Button/Title Text`：font="
                    + (tmp.font != null ? tmp.font.name : "✘")
                    + " size=" + FinishFontSize.ToString("0.##", CultureInfo.InvariantCulture)
                    + " color=(" + C(FinishTextColor.r) + "," + C(FinishTextColor.g) + ","
                    + C(FinishTextColor.b) + "," + C(FinishTextColor.a) + ")");
            }
            catch (Exception e) { Warn("读 Finish 文字失败：" + e.Message); }
        }

        
        private static void CopySlot(Slot dst, Slot src, string label)
        {
            if (dst == null || src == null || !src.Ok) return;
            dst.Sprite = src.Sprite;
            dst.Color = src.Color;
            dst.Path = label;
            dst.SpriteName = src.SpriteName;
            dst.RectW = src.RectW;
            dst.RectH = src.RectH;
            dst.PreserveAspect = src.PreserveAspect;
            dst.ImageType = src.ImageType;
            _log?.LogInfo("[OI][voteui][skin] 行底 ← " + label + " → sprite=" + dst.SpriteName
                + " " + VoteUiKit.BorderText(dst.Sprite)
                + " 色=(" + C(dst.Color.r) + "," + C(dst.Color.g) + "," + C(dst.Color.b) + "," + C(dst.Color.a) + ")");
        }

        private static string Num(float v)
        {
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }

        



        private static string VanillaGeoVerdict()
        {
            var sb = new StringBuilder();
            sb.Append(Near(VanillaBandH, VotePanelSelfPlan.VanillaBandHeight) ? "带高✓" : "带高✘");
            sb.Append(Near(VanillaEmblemW, VotePanelSelfPlan.VanillaEmblemSide)
                && Near(VanillaEmblemH, VotePanelSelfPlan.VanillaEmblemSide) ? " 国徽✓" : " 国徽✘");
            sb.Append(Near(BtnSign.RectW, VotePanelSelfPlan.VanillaBtnSignSide)
                && Near(BtnSign.RectH, VotePanelSelfPlan.VanillaBtnSignSide) ? " Sign✓" : " Sign✘");
            sb.Append(Near(BtnFinish.RectW, VotePanelSelfPlan.VanillaBtnWideW)
                && Near(BtnFinish.RectH, VotePanelSelfPlan.VanillaBtnWideH) ? " Finish✓" : " Finish✘");
            return sb.ToString();
        }

        private static bool Near(float a, float b)
        {
            
            if (a <= 0.001f || b <= 0.001f) return false;
            return Math.Abs(a - b) <= Math.Max(1f, b * 0.02f);
        }

        
        private static void MeasureBanner(Transform root, string nodeName)
        {
            try
            {
                Transform t = FindByName(root, nodeName);
                if (t == null) return;
                var rt = t as RectTransform;
                if (rt == null) { try { rt = t.GetComponent<RectTransform>(); } catch { } }
                if (rt == null) return;
                Rect r = rt.rect;
                if (nodeName == "Banner") { VanillaBandW = r.width; VanillaBandH = r.height; }
                else if (nodeName == "Country Icon")
                {
                    VanillaEmblemW = r.width; VanillaEmblemH = r.height;
                    try
                    {
                        var img = t.gameObject.GetComponent<Image>();
                        if (img != null) VanillaEmblemPreserveAspect = img.preserveAspect;
                    }
                    catch { }
                }
            }
            catch (Exception e) { Warn("量 `" + nodeName + "` 的 RectTransform 失败：" + e.Message); }
        }

        private static object SafeProp(object o, string name)
        {
            try { return o == null ? null : Reflect.Prop(o, name); }
            catch { return null; }
        }

        
        private static void Walk(Transform t, string prefix, int depth, StringBuilder sb,
            ref int images, ref int withSprite)
        {
            if (t == null || depth > 14) return;
            string path = depth == 0 ? t.name : prefix + "/" + t.name;
            try
            {
                var img = t.gameObject.GetComponent<Image>();
                if (img != null)
                {
                    images++;
                    Sprite sp = null;
                    Color col = UnityEngine.Color.white;
                    try { sp = img.sprite; } catch { }
                    try { col = img.color; } catch { }
                    if (sp != null)
                    {
                        withSprite++;
                        if (sb.Length < 6000)
                            sb.Append("  · ").Append(path)
                              .Append(" → sprite=").Append(sp.name)
                              .Append(" ").Append(VoteUiKit.BorderText(sp))
                              .Append(" 色=(").Append(C(col.r)).Append(",").Append(C(col.g)).Append(",")
                              .Append(C(col.b)).Append(",").Append(C(col.a)).Append(")")
                              .Append(" type=").Append(SafeTypeName(img))
                              .Append("\n");
                        Match(path, img, sp, col);
                    }
                }
            }
            catch (Exception e) { Warn("Walk(" + path + ") 读 Image 失败：" + e.Message); }

            int n = 0;
            try { n = t.childCount; } catch { }
            for (int i = 0; i < n; i++)
            {
                Transform c = null;
                try { c = t.GetChild(i); } catch { }
                if (c != null) Walk(c, path, depth + 1, sb, ref images, ref withSprite);
            }
        }

        private static string C(float v) { return v.ToString("0.00", CultureInfo.InvariantCulture); }

        private static string SafeTypeName(Image img)
        {
            try { return img.type.ToString(); } catch { return "?"; }
        }

        
        private static void Match(string path, Image img, Sprite sp, Color col)
        {
            string p = path ?? "";
            string lower = p.ToLowerInvariant();

            if (lower.EndsWith("/background overlay")) { TakeFromImage(Overlay, img, p); return; }
            if (lower.EndsWith("decree details container/background")) { TakeFromImage(Panel, img, p); return; }
            if (lower.EndsWith("/separator top") || lower.EndsWith("/separator bottom"))
            {
                if (!Separator.Ok) TakeFromImage(Separator, img, p);
                return;
            }
            if (lower.EndsWith("/approval background")) { if (!Card.Ok) TakeFromImage(Card, img, p); return; }
        }

        private static void TakeFromImage(Slot slot, Image img, string path)
        {
            try
            {
                if (img == null) return;
                var sp = img.sprite;
                if (sp == null) { Warn("`" + path + "` 的 Image.sprite 是 null"); return; }
                slot.Sprite = sp;
                slot.Color = img.color;
                slot.Path = path;
                slot.SpriteName = sp.name;
                CaptureRenderParams(slot, img);
            }
            catch (Exception e) { Warn("TakeFromImage(" + path + ") 失败：" + e.Message); }
        }

        







        private static void CaptureRenderParams(Slot slot, Image img)
        {
            try
            {
                var rt = img.rectTransform;
                if (rt != null)
                {
                    Rect r = rt.rect;
                    slot.RectW = r.width;
                    slot.RectH = r.height;
                }
            }
            catch { }
            try { slot.PreserveAspect = img.preserveAspect; } catch { }
            try { slot.ImageType = img.type.ToString(); } catch { }
        }

        private static void TakeButtonImage(Slot slot, object buttonComp, string label)
        {
            try
            {
                var comp = buttonComp as Component;
                if (comp == null) { Warn("✘ " + label + " 取不到（字段为空）"); return; }
                TakeImageOf(slot, comp.transform, label);
            }
            catch (Exception e) { Warn("TakeButtonImage(" + label + ") 失败：" + e.Message); }
        }

        
        private static void TakeImageOf(Slot slot, Transform t, string label)
        {
            if (t == null) return;
            var img = FirstImage(t, 0);
            if (img == null) { Warn("✘ `" + label + "` 子树里没有带 sprite 的 Image"); return; }
            TakeFromImage(slot, img, label);
            if (slot.Ok)
                _log?.LogInfo("[OI][voteui][skin] " + label + " → sprite=" + slot.SpriteName
                    + " " + VoteUiKit.BorderText(slot.Sprite) + " 色=(" + C(slot.Color.r) + ","
                    + C(slot.Color.g) + "," + C(slot.Color.b) + "," + C(slot.Color.a) + ")");
        }

        private static Image FirstImage(Transform t, int depth)
        {
            if (t == null || depth > 6) return null;
            try
            {
                var img = t.gameObject.GetComponent<Image>();
                if (img != null && img.sprite != null) return img;
            }
            catch { }
            int n = 0;
            try { n = t.childCount; } catch { }
            for (int i = 0; i < n; i++)
            {
                Transform c = null;
                try { c = t.GetChild(i); } catch { }
                var r = FirstImage(c, depth + 1);
                if (r != null) return r;
            }
            return null;
        }

        private static void TakeSpriteField(Slot slot, object comp, string field, string label)
        {
            try
            {
                var sp = SafeProp(comp, field) as Sprite;
                if (sp == null) { Warn("✘ " + label + " 是 null"); return; }
                slot.Sprite = sp;
                slot.Color = UnityEngine.Color.white;
                slot.Path = label;
                slot.SpriteName = sp.name;
            }
            catch (Exception e) { Warn("TakeSpriteField(" + label + ") 失败：" + e.Message); }
        }

        private static Transform FindByName(Transform root, string name)
        {
            if (root == null) return null;
            try
            {
                if (string.Equals(root.name, name, StringComparison.Ordinal)) return root;
                int n = root.childCount;
                for (int i = 0; i < n; i++)
                {
                    Transform c = null;
                    try { c = root.GetChild(i); } catch { }
                    var r = FindByName(c, name);
                    if (r != null) return r;
                }
            }
            catch { }
            return null;
        }
    }
}
