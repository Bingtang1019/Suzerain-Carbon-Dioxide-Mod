using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    



























    internal static class VoteHoverPlan
    {
        
        
        
        
        internal const string ResRingRect = "vote_ring_rect.png";
        
        internal const string ResRingRound = "vote_ring_round.png";
        
        internal const string ResTooltip = "vote_tooltip.png";

        
        internal const float RectRingBorder = 16f;
        
        internal const float TooltipBorder = 16f;
        



        internal const float RoundRingSide = 146f;
        





        internal const float RectRingPad = 6f;

        
        
        
        
        internal const float BackgroundMaxScale = 1.1f;
        

        internal const float IconMaxScale = 1.2f;
        

        internal static float TextLocalScale { get { return IconMaxScale / BackgroundMaxScale; } }

        
        
        
        
        internal const float TooltipFontSize = 20f;
        
        internal const float TooltipTextR = 0.9647059f, TooltipTextG = 0.8784314f, TooltipTextB = 0.6117647f;
        

        internal const float TooltipPadX = 30f;
        
        internal const float TooltipPadY = 30f;
        
        internal const float TooltipGap = 12f;
        
        internal const float TooltipScreenMargin = 6f;

        




        internal static string TierWord(int tier)
        {
            switch (tier)
            {
                case 1: return L10n.T("略微", "slightly");
                case 2: return L10n.T("少许", "somewhat");
                case 4: return L10n.T("更多", "much");
                default: return "";
            }
        }

        







        internal static string TooltipText(string cellName, int tier)
        {
            string w = TierWord(tier);
            if (w.Length == 0) return "";
            if (string.IsNullOrEmpty(cellName)) return "";
            
            return L10n.T("这将" + cellName + "对这一法案的态度" + w + "有利于我们",
                          "This will make " + cellName + "'s attitude toward this bill " + w + " more favourable to us");
        }

        
        internal static string TooltipTextFor(int cellIndex, int tier)
        {
            if (cellIndex < 0 || cellIndex >= VotePanelV2Plan.CellDisplayNames.Length) return "";
            return TooltipText(VotePanelV2Plan.CellDisplayNames[cellIndex], tier);
        }

        


        internal static float TextUnits(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            float u = 0f;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                u += (c >= 0x2E80) ? 1f : 0.5f;
            }
            return u;
        }

        
        internal static float TooltipWidth(string text, float fontSize)
        {
            float w = TextUnits(text) * fontSize + TooltipPadX * 2f;
            float max = VotePanelSelfPlan.CanvasW - TooltipScreenMargin * 2f;
            if (w > max) w = max;
            if (w < 120f) w = 120f;
            return w;
        }

        
        internal static float TooltipHeight(float fontSize)
        {
            return fontSize + TooltipPadY * 2f;
        }

        




        internal static VotePanelV2Plan.Box TooltipBox(string text, VotePanelV2Plan.Box anchor, float fontSize)
        {
            float w = TooltipWidth(text, fontSize);
            float h = TooltipHeight(fontSize);
            float cx = (anchor.X1 + anchor.X2) * 0.5f;
            float x = cx - w * 0.5f;
            float y1 = anchor.Y1 - TooltipGap - h;           
            if (y1 < TooltipScreenMargin) y1 = anchor.Y2 + TooltipGap;   
            float maxX = VotePanelSelfPlan.CanvasW - TooltipScreenMargin - w;
            if (x > maxX) x = maxX;
            if (x < TooltipScreenMargin) x = TooltipScreenMargin;
            float maxY = VotePanelSelfPlan.CanvasH - TooltipScreenMargin - h;
            if (y1 > maxY) y1 = maxY;
            if (y1 < TooltipScreenMargin) y1 = TooltipScreenMargin;
            return new VotePanelV2Plan.Box(x, y1, x + w, y1 + h);
        }

        
        internal static VotePanelV2Plan.Box RoundRingBox(VotePanelV2Plan.Box button)
        {
            float cx = (button.X1 + button.X2) * 0.5f;
            float cy = (button.Y1 + button.Y2) * 0.5f;
            float h = RoundRingSide * 0.5f;
            return new VotePanelV2Plan.Box(cx - h, cy - h, cx + h, cy + h);
        }

        



        internal static VotePanelV2Plan.Box RectRingBox(VotePanelV2Plan.Box button)
        {
            float cx = (button.X1 + button.X2) * 0.5f;
            float cy = (button.Y1 + button.Y2) * 0.5f;
            float hw = button.W * BackgroundMaxScale * 0.5f + RectRingPad;
            float hh = button.H * BackgroundMaxScale * 0.5f + RectRingPad;
            return new VotePanelV2Plan.Box(cx - hw, cy - hh, cx + hw, cy + hh);
        }

        
        
        
        




        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            if (TierWord(1) != L10n.T("略微", "slightly")) errs.Add("档位 1 的程度词不是「略微」（实际「" + TierWord(1) + "」）");
            if (TierWord(2) != L10n.T("少许", "somewhat")) errs.Add("档位 2 的程度词不是「少许」（实际「" + TierWord(2) + "」）");
            if (TierWord(4) != L10n.T("更多", "much")) errs.Add("档位 4 的程度词不是「更多」（实际「" + TierWord(4) + "」）");
            if (TierWord(0).Length != 0 || TierWord(3).Length != 0)
                errs.Add("0/3 档不该有程度词（实际「" + TierWord(0) + "」/「" + TierWord(3) + "」）");
            int[] tiers = VotePanelSelfPlan.Tiers();
            if (tiers.Length != 3 || tiers[0] != 1 || tiers[1] != 2 || tiers[2] != 4)
                errs.Add("三档块的档位不是 1/2/4（实际 " + string.Join("/", tiers) + "）");

            
            
            string sampleCell = VotePanelV2Plan.CellDisplayNames[0];
            string t = TooltipText(sampleCell, 1);
            string want = L10n.T("这将" + sampleCell + "对这一法案的态度略微有利于我们",
                                 "This will make " + sampleCell + "'s attitude toward this bill slightly more favourable to us");
            if (t != want) errs.Add("说明框文案不符模板：「" + t + "」≠「" + want + "」");
            if (t.IndexOf(L10n.T("法案", "bill"), StringComparison.Ordinal) < 0)
                errs.Add("说明框文案里没有「法案」二字（人类原话是「法案」）");
            if (TooltipText("", 1).Length != 0) errs.Add("派系名为空时仍产出了文案（应不弹框）");
            if (TooltipTextFor(-1, 1).Length != 0) errs.Add("没选派系（cell=-1）时仍产出了文案（应不弹框）");
            for (int i = 0; i < VotePanelV2Plan.CellDisplayNames.Length; i++)
            {
                if (TooltipTextFor(i, 1).Length == 0)
                { errs.Add("第 " + i + " 个派系（" + VotePanelV2Plan.CellDisplayNames[i] + "）的说明框文案是空串"); break; }
            }

            
            for (int i = 0; i < 3; i++)
            {
                int tier = tiers[i];
                VotePanelV2Plan.Box btn = VotePanelSelfPlan.TierChooseButton(i);
                string text = TooltipText(sampleCell, tier);
                VotePanelV2Plan.Box tip = TooltipBox(text, btn, TooltipFontSize);
                if (tip.X1 < TooltipScreenMargin - 0.01f || tip.Y1 < TooltipScreenMargin - 0.01f
                    || tip.X2 > VotePanelSelfPlan.CanvasW - TooltipScreenMargin + 0.01f
                    || tip.Y2 > VotePanelSelfPlan.CanvasH - TooltipScreenMargin + 0.01f)
                {
                    errs.Add("第 " + i + " 块的说明框出屏：x " + Num(tip.X1) + ".." + Num(tip.X2)
                        + " y " + Num(tip.Y1) + ".." + Num(tip.Y2));
                }
                if (VotePanelV2Plan.Overlaps(tip, btn))
                    errs.Add("第 " + i + " 块的说明框压住了「选择」按钮");
            }

            
            
            
            for (int i = 0; i < 3; i++)
            {
                VotePanelV2Plan.Box btn = VotePanelSelfPlan.TierChooseButton(i);
                VotePanelV2Plan.Box rb = RectRingBox(btn);
                float bcx = (btn.X1 + btn.X2) * 0.5f, bcy = (btn.Y1 + btn.Y2) * 0.5f;
                float rcx = (rb.X1 + rb.X2) * 0.5f, rcy = (rb.Y1 + rb.Y2) * 0.5f;
                if (Math.Abs(bcx - rcx) > 0.01f || Math.Abs(bcy - rcy) > 0.01f)
                    errs.Add("第 " + i + " 块的矩形描边圈没和按钮同心");
                if (!(rb.W > btn.W * BackgroundMaxScale + 1f && rb.H > btn.H * BackgroundMaxScale + 1f))
                {
                    errs.Add("第 " + i + " 块的矩形描边圈没盖到按钮外面（环 " + Num(rb.W) + "×" + Num(rb.H)
                        + " vs 放大后的按钮 " + Num(btn.W * BackgroundMaxScale) + "×"
                        + Num(btn.H * BackgroundMaxScale) + "）");
                }
                if (rb.X1 < 0f || rb.X2 > VotePanelSelfPlan.CanvasW || rb.Y1 < 0f || rb.Y2 > VotePanelSelfPlan.CanvasH)
                    errs.Add("第 " + i + " 块的矩形描边圈出屏");
            }

            
            if (Math.Abs(BackgroundMaxScale - 1.1f) > 0.0001f)
                errs.Add("底放大倍率不是原版的 1.1（实际 " + Num(BackgroundMaxScale) + "）");
            if (Math.Abs(IconMaxScale - 1.2f) > 0.0001f)
                errs.Add("字/图标放大倍率不是原版的 1.2（实际 " + Num(IconMaxScale) + "）");
            if (Math.Abs(TextLocalScale * BackgroundMaxScale - IconMaxScale) > 0.0001f)
                errs.Add("局部倍率换算不成立（" + Num(TextLocalScale) + " × " + Num(BackgroundMaxScale)
                    + " ≠ " + Num(IconMaxScale) + "）");

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
