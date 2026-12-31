using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    
















    internal static class VoteBarHoverPlan
    {
        
        
        
        
        internal const float HoverScale = 1.35f;
        
        internal const float RestoreScale = 1f;
        



        internal static VotePanelV2Plan.Rgb HoverGold { get { return VotePanelV2Plan.Gold; } }

        
        internal static float ApplyScale(float baseScale) { return baseScale * HoverScale; }

        



        internal static bool RestoresExactly(float scale0, float scaleAfterHover, float scaleAfterRestore,
            int sibling0, int siblingAfterHover, int siblingAfterRestore)
        {
            bool hovered = Math.Abs(scaleAfterHover - ApplyScale(scale0)) < 1e-4f;
            bool back = Math.Abs(scaleAfterRestore - scale0) < 1e-4f;
            bool siblingBack = siblingAfterRestore == sibling0;
            bool siblingMoved = siblingAfterHover != sibling0 || sibling0 == 0;
            
            
            
            return hovered && back && siblingBack && siblingMoved;
        }

        
        
        
        
        internal static string TipPrefix { get { return L10n.T("该赞成票来自", "This aye comes from "); } }
        
        internal static VotePanelV2Plan.Rgb TipFill { get { return VotePanelSelfPlan.AmendSlotFill; } }
        
        internal static VotePanelV2Plan.Rgb TipBorder { get { return VotePanelSelfPlan.AmendSlotBorder; } }
        
        internal const float TipBorderW = 1f;
        
        internal const float TipFontSize = 20f;
        
        internal const float TipPadX = 12f, TipPadY = 8f;
        
        internal const float TipCharW = 20f;
        
        internal const float TipMaxW = 420f;
        
        internal const float TipMargin = 8f;
        
        internal const float TipAvoidGap = 8f;
        
        internal const float TipAboveDy = 14f;

        




        internal static string ParliamentText(int faction)
        {
            if (faction < 0 || faction >= VotePanelV2Plan.CellDisplayNames.Length) return null;
            string nm = VotePanelV2Plan.CellDisplayNames[faction] ?? "";
            if (nm.Length == 0) return null;
            nm = nm.Replace(" · ", "·").Replace(" ·", "·").Replace("· ", "·");
            return TipPrefix + nm;
        }

        
        internal static string CourtText(int bloc4)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Names.Length) return null;
            string nm = VoteModelPlan.CourtBloc4Names[bloc4] ?? "";
            if (nm.Length == 0) return null;
            return TipPrefix + nm;
        }

        
        internal static float TipWidth(string text)
        {
            int n = text != null ? text.Length : 0;
            float w = n * TipCharW + TipPadX * 2f;
            if (w > TipMaxW) w = TipMaxW;
            if (w < 40f) w = 40f;
            return w;
        }

        
        internal static float TipHeight() { return TipFontSize + 6f + TipPadY * 2f; }

        



        internal static VotePanelV2Plan.Box AvoidBox()
        {
            VotePanelV2Plan.Box f = VotePanelSelfPlan.FinishButton;
            float x1 = f.X1, x2 = f.X2, y1 = f.Y1, y2 = f.Y2;
            for (int i = 0; i < 3; i++)
            {
                VotePanelV2Plan.Box b = VotePanelSelfPlan.TierChooseButton(i);
                if (b.X1 < x1) x1 = b.X1;
                if (b.X2 > x2) x2 = b.X2;
                if (b.Y1 < y1) y1 = b.Y1;
                if (b.Y2 > y2) y2 = b.Y2;
            }
            return new VotePanelV2Plan.Box(x1, y1, x2, y2);
        }

        




        internal static VotePanelV2Plan.Box TipBox(float anchorX, float anchorY, string text,
            VotePanelV2Plan.Box avoid)
        {
            float w = TipWidth(text), h = TipHeight();
            float x1 = anchorX - w * 0.5f;
            float y1 = anchorY - TipAboveDy - h;
            
            float maxX = VotePanelSelfPlan.CanvasW - TipMargin - w;
            float maxY = VotePanelSelfPlan.CanvasH - TipMargin - h;
            if (x1 < TipMargin) x1 = TipMargin;
            if (x1 > maxX) x1 = maxX;
            if (y1 < TipMargin) y1 = TipMargin;
            if (y1 > maxY) y1 = maxY;
            var box = new VotePanelV2Plan.Box(x1, y1, x1 + w, y1 + h);
            
            if (VotePanelV2Plan.Overlaps(box, avoid))
            {
                float ny1 = avoid.Y1 - TipAvoidGap - h;
                if (ny1 < TipMargin) ny1 = TipMargin;
                box = new VotePanelV2Plan.Box(x1, ny1, x1 + w, ny1 + h);
            }
            return box;
        }

        
        internal static bool InViewport(VotePanelV2Plan.Box b)
        {
            return b.X1 >= -0.01f && b.Y1 >= -0.01f
                && b.X2 <= VotePanelSelfPlan.CanvasW + 0.01f
                && b.Y2 <= VotePanelSelfPlan.CanvasH + 0.01f;
        }

        
        
        
        




        internal static readonly string[] CleanupSteps =
        {
            "restore-scale", "restore-color", "restore-sibling", "hide-tooltip",
        };

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            float sc = HoverScale;
            if (Math.Abs(sc - 1.35f) > 0.001f)
                errs.Add("悬停缩放 " + Num(sc) + "（人类：「约 **1.35x**」）");
            if (!(sc > 1f && sc < 2f))
                errs.Add("悬停缩放 " + Num(sc) + " 不正常（应 1 < s < 2）");
            if (Math.Abs(RestoreScale - 1f) > 0.001f)
                errs.Add("还原缩放不是 1（" + Num(RestoreScale) + "）");
            if (Math.Abs(ApplyScale(1f) - 1.35f) > 1e-4f)
                errs.Add("ApplyScale(1) = " + Num(ApplyScale(1f)) + "（应 1.35）");
            
            if (!RestoresExactly(1f, 1.35f, 1f, 12, 249, 12))
                errs.Add("RestoresExactly 正常路径应为 true");
            if (RestoresExactly(1f, 1.35f, 1.2f, 12, 249, 12))
                errs.Add("RestoresExactly 对「没还原 scale」应为 false");
            if (RestoresExactly(1f, 1.35f, 1f, 12, 249, 13))
                errs.Add("RestoresExactly 对「没还原层级」应为 false");
            if (RestoresExactly(1f, 1.0f, 1f, 12, 249, 12))
                errs.Add("RestoresExactly 对「没放大」应为 false");

            
            
            string pfx = TipPrefix;
            if (pfx != L10n.T("该赞成票来自", "This aye comes from "))
                errs.Add("浮框前缀不是「该赞成票来自」（实测「" + pfx + "」）");
            for (int c = 0; c < VotePanelV2Plan.CellDisplayNames.Length; c++)
            {
                string t = ParliamentText(c);
                if (t == null || !t.StartsWith(TipPrefix, StringComparison.Ordinal))
                { errs.Add("议会格 " + c + " 的浮框文案取不到（" + (t ?? "null") + "）"); continue; }
                string nm = VotePanelV2Plan.CellDisplayNames[c] ?? "";
                
                
                string nmSqueezed = nm.Replace(" · ", "·").Replace(" ·", "·").Replace("· ", "·");
                if (t != TipPrefix + nmSqueezed)
                    errs.Add("议会格 " + c + " 的浮框文案不是「前缀 + 党·派系」：" + t);
            }
            if (ParliamentText(-1) != null) errs.Add("ParliamentText(-1) 应为 null（没有色块就没有浮框）");
            if (ParliamentText(VotePanelV2Plan.CellDisplayNames.Length) != null)
                errs.Add("ParliamentText(越界) 应为 null");
            for (int b = 0; b < VoteModelPlan.CourtBloc4Count; b++)
            {
                string t = CourtText(b);
                string want = TipPrefix + (VoteModelPlan.CourtBloc4Names[b] ?? "");
                if (t != want) errs.Add("法院仓 " + b + " 的浮框文案 = 「" + (t ?? "null") + "」（应「" + want + "」）");
            }
            if (CourtText(-1) != null) errs.Add("CourtText(-1) 应为 null");
            if (CourtText(VoteModelPlan.CourtBloc4Count) != null) errs.Add("CourtText(越界) 应为 null");

            
            float fr = TipFill.R * 255f, fg = TipFill.G * 255f, fb = TipFill.B * 255f;
            if (Math.Abs(fr - 11f) > 0.01f || Math.Abs(fg - 13f) > 0.01f || Math.Abs(fb - 14f) > 0.01f)
                errs.Add("浮框底色不是 #0B0D0E（" + Num(fr) + "," + Num(fg) + "," + Num(fb) + "）");
            float br = TipBorder.R * 255f, bg = TipBorder.G * 255f, bb = TipBorder.B * 255f;
            if (Math.Abs(br - 246f) > 0.01f || Math.Abs(bg - 224f) > 0.01f || Math.Abs(bb - 156f) > 0.01f)
                errs.Add("浮框金边不是 #F6E09C（" + Num(br) + "," + Num(bg) + "," + Num(bb) + "）");
            if (Math.Abs(TipBorderW - 1f) > 0.01f) errs.Add("浮框金边不是 1 px（" + Num(TipBorderW) + "）");
            
            float hr = HoverGold.R * 255f, hg = HoverGold.G * 255f, hb = HoverGold.B * 255f;
            if (Math.Abs(hr - 208f) > 1.5f || Math.Abs(hg - 208f) > 1.5f || Math.Abs(hb - 80f) > 1.5f)
                errs.Add("悬停高亮不是既有 Gold (208,208,80)（" + Num(hr) + "," + Num(hg) + "," + Num(hb) + "）");

            
            VotePanelV2Plan.Box avoid = AvoidBox();
            if (avoid.W < 100f || avoid.H < 40f)
                errs.Add("避让盒（选择 3 只 + 完成）不合法（" + Num(avoid.W) + "×" + Num(avoid.H) + "）");
            string[] samples =
            {
                ParliamentText(0), ParliamentText(6), ParliamentText(10), CourtText(0),
            };
            
            float[] axs = { 4f, 470f, 960f, 1460f, 1916f };
            float[] ays = { 8f, 264f, 368f, 1040f };
            for (int s = 0; s < samples.Length; s++)
            {
                if (samples[s] == null) { errs.Add("几何样本 " + s + " 文案为 null"); continue; }
                for (int ix = 0; ix < axs.Length; ix++)
                {
                    for (int iy = 0; iy < ays.Length; iy++)
                    {
                        VotePanelV2Plan.Box tb = TipBox(axs[ix], ays[iy], samples[s], avoid);
                        if (!InViewport(tb))
                            errs.Add("浮框跑出视口（锚 " + Num(axs[ix]) + "," + Num(ays[iy]) + " ⇒ 盒 "
                                + Num(tb.X1) + ".." + Num(tb.X2) + " / " + Num(tb.Y1) + ".." + Num(tb.Y2) + "）");
                        if (VotePanelV2Plan.Overlaps(tb, avoid))
                            errs.Add("浮框压到「选择 / 完成」按钮（锚 " + Num(axs[ix]) + "," + Num(ays[iy]) + "）");
                        if (tb.W > TipMaxW + 0.01f)
                            errs.Add("浮框宽 " + Num(tb.W) + " 超过上限 " + Num(TipMaxW));
                    }
                }
            }
            
            string shortT = ParliamentText(10), longT = ParliamentText(6);
            if (shortT != null && longT != null
                && TipWidth(longT) < TipWidth(shortT) - 0.01f)
                errs.Add("浮框宽没有随文案变长（" + Num(TipWidth(shortT)) + " → " + Num(TipWidth(longT)) + "）");
            if (TipHeight() < TipFontSize)
                errs.Add("浮框高 " + Num(TipHeight()) + " 小于字号 " + Num(TipFontSize));

            
            if (CleanupSteps.Length != 4)
                errs.Add("清理步骤数 = " + CleanupSteps.Length + "（应 4：restore-scale/color/sibling + hide-tooltip）");

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
