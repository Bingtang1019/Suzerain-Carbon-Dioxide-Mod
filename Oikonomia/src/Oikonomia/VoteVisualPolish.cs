using System;
using System.Collections.Generic;

namespace Oikonomia
{
    















    internal static class VoteVisualPolish
    {
        
        
        internal const float TitleFontSize = 42f;
        
        internal const float HeaderFontSize = 30f;
        
        internal const float CaptionFontSize = 22f;
        
        internal const float BarLabelFontSize = 26f;
        





        internal const float BarThresholdFontSize = 26f;
        
        internal const float PartyNameFontSize = 25f;
        
        internal const float BlocTitleFontSize = 25f;
        




        internal const float BlocAttFontSize = 19f;
        



        internal const float AttitudeLeftFontSize = 24f;
        
        internal const float AttitudeTailFontSize = 20f;
        
        internal const float AttitudeBadgeFontSize = 22f;
        




        internal const float AttitudeInkLift = 0.15f;
        
        internal const float TierPayFontSize = 26f;
        
        internal const float TierGainFontSize = 25f;
        





        internal const float TierSubFontSize = 20f;
        
        internal const float TierChooseFontSize = 23f;
        



        internal const float TierHeadFontSize = 20f;
        
        internal const float BlocVoteFontSize = 22f;
        






        internal const float AmendFontSize = 24f;
        
        internal const float CourtRulerNumberFontSize = 20f;
        


        internal const float TierCardFrameW = 1f;
        
        internal const float TierCardFrameSelW = 2f;
        



        internal static readonly VotePanelV2Plan.Rgb TierCardFrameSelected =
            new VotePanelV2Plan.Rgb(VoteHoverPlan.TooltipTextR, VoteHoverPlan.TooltipTextG, VoteHoverPlan.TooltipTextB);
        

        internal static readonly VotePanelV2Plan.Rgb TierCardFrameNormal = VotePanelSelfPlan.AmendSlotBorder;
        
        internal const float TierCardFrameNormalAlpha = 0.45f;
        



        internal static readonly VotePanelV2Plan.Rgb TierCardSelectedWash =
            new VotePanelV2Plan.Rgb(30f / 255f, 62f / 255f, 66f / 255f);
        internal const float TierCardSelectedWashAlpha = 0.55f;

        
        
        
        
        
        internal const float TierCardArchiveAlpha = 0.20f;
        
        internal const float TierCardRuleAlpha = 0.35f;
        
        internal const float TierCardHoverWashAlpha = 0.10f;
        
        internal const float TierCardWatermarkAlpha = 0.06f;
        
        internal const float TierCardNameRuleAlpha = 0.55f;
        
        internal const float TierCardGrainAlphaMin = 0.02f, TierCardGrainAlphaMax = 0.04f;
        
        internal const float TierCardGrainColorAlpha = 0.05f;
        
        internal const float TierCardGrainTexMaxAlpha = 195f / 255f;
        
        internal static float TierCardGrainEffectiveMax
        {
            get { return TierCardGrainColorAlpha * TierCardGrainTexMaxAlpha; }
        }
        
        internal static readonly VotePanelV2Plan.Rgb TierCardGradTop =
            new VotePanelV2Plan.Rgb(18f / 255f, 44f / 255f, 36f / 255f);
        internal static readonly VotePanelV2Plan.Rgb TierCardGradBottom =
            new VotePanelV2Plan.Rgb(4f / 255f, 8f / 255f, 9f / 255f);
        
        internal const float TierCardGradTopAlpha = 0.18f, TierCardGradBottomAlpha = 0.60f;
        



        internal const float SealTextFontSize = 30f;

        
        
        
        
        
        
        
        
        internal const bool SealTextLetterSpaced = true;
        
        internal const float SpaceWidthFactor = 0.34f;
        

        internal const float AsciiWidthFactor = 0.55f;

        



        internal static string SealSpaced(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            
            bool spaced = SealTextLetterSpaced;
            if (!spaced) return s;
            var sb = new System.Text.StringBuilder(s.Length * 2);
            for (int i = 0; i < s.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        
        internal static float SealSpacedTextWidth(string spaced, float fontSize)
        {
            if (string.IsNullOrEmpty(spaced)) return 0f;
            float w = 0f;
            for (int i = 0; i < spaced.Length; i++)
            {
                char c = spaced[i];
                
                if (c == ' ') w += fontSize * SpaceWidthFactor;
                else w += (c < 0x80) ? fontSize * AsciiWidthFactor : fontSize;
            }
            return w;
        }

        
        
        internal const bool FrameInnerLine = true;
        internal const float FrameInnerInset = 8f;
        
        internal const bool FrameGoldCorners = true;
        internal const float FrameCornerLen = 26f;
        internal const float FrameCornerThickness = 3f;
        
        internal const bool PanelDoubleBorder = true;
        internal const float PanelBorderThickness = 2f;
        internal const float PanelInnerInset = 5f;
        
        internal const bool TitleBarRule = true;
        





        internal const bool HeaderBackdrop = true;
        internal const float HeaderBackdropH = 96f;
        
        internal const bool TitleOrnaments = true;
        internal const float TitleOrnamentInsetX = 40f;
        internal const float TitleOrnamentLineLen = 240f;

        
        
        
        
        
        
        
        
        
        
        
        internal const float CjkAdvanceEm = 1.11f;
        
        internal const float HeaderRuleCharW = CjkAdvanceEm;
        
        
        

        
        
        
        
        
        
        
        
        
        
        
        internal const float SelectedBgLift = 0.55f;
        
        internal const float SelectedInkLift = 0.55f;

        
        internal static VotePanelV2Plan.Rgb InvertTint(VotePanelV2Plan.Rgb c)
        {
            return new VotePanelV2Plan.Rgb(1f - c.R, 1f - c.G, 1f - c.B);
        }

        

        internal static VotePanelV2Plan.Rgb LiftTint(VotePanelV2Plan.Rgb inv, float t)
        {
            return new VotePanelV2Plan.Rgb(inv.R + (1f - inv.R) * t,
                                           inv.G + (1f - inv.G) * t,
                                           inv.B + (1f - inv.B) * t);
        }
        
        internal const bool HeaderRules = true;
        internal const float HeaderRuleDrop = 17f;     
        internal const float HeaderRuleGoldLen = 120f;
        
        internal const bool TierAreaCorners = true;
        internal const float TierAreaCornerLen = 18f;
        
        internal const bool PartyColorBar = true;
        internal const float PartyColorBarW = 4f;
        internal const float PartyColorBarInsetY = 8f;
        
        internal const bool PartyNameCentered = true;
        internal const float PartyNameTopOffset = 20f;
        internal const float PartyNameBottomOffset = 70f;
        
        internal const bool SealPlateBorder = true;
        internal const float SealPlateBorderW = 2f;
        internal const float SealPlateH = 60f;
        internal const float SealPlatePadX = 30f;

        
        internal const bool BarBorders = true;
        internal const float BarBorderThickness = 2f;
        



        internal const bool BarCells = true;
        internal const int ParliamentBarCells = 250;
        internal const int CourtBarCells = 11;
        internal const float BarCellPad = 2f;
        internal const float BarCellPadY = 3f;
        internal const float BarCellGapMin = 1f;
        internal const float BarCellGapMax = 3f;

        
        internal const bool TitleShadow = true;
        internal const float TitleShadowOffset = 2f;

        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            float t = TitleFontSize, h = HeaderFontSize, cap = CaptionFontSize, bar = BarLabelFontSize;
            if (t <= 40f) errs.Add("标题字号没有放大（" + t + "）");
            if (h <= 28f) errs.Add("栏头字号没有放大（" + h + "）");
            if (cap <= 20f) errs.Add("右栏说明字号没有放大（" + cap + "）");
            if (bar <= 24f) errs.Add("条标签字号没有放大（" + bar + "）");
            float left = AttitudeLeftFontSize, tail = AttitudeTailFontSize, badge = AttitudeBadgeFontSize;
            if (!(left > 22f && tail > 18f && badge > 20f))
                errs.Add("态度行字号没有放大（左 " + left + " / 尾 " + tail + " / 徽 " + badge + "）");
            float pay = TierPayFontSize, gain = TierGainFontSize;
            
            if (!(pay >= 24f && pay <= 27f && gain > 24f))
                errs.Add("三档字号不在新口径（卡名 24..27 / 态度 >24）：付 " + pay + " / 态度 " + gain);
            
            
            
            
            float cjkEm = CjkAdvanceEm, hdrCharW = HeaderRuleCharW;
            float selBg = SelectedBgLift, selInk = SelectedInkLift;
            if (!(cjkEm >= 1.05f && cjkEm <= 1.20f))
                errs.Add("中文步进系数不在实测区间 1.05..1.20（" + cjkEm + "）");
            if (!(hdrCharW >= 1.05f))
                errs.Add("栏头金线字宽系数 < 1.05（金线会比字短 ⇒ 菱形压字）");
            
            if (!(selBg > 0.05f && selBg < 0.85f))
                errs.Add("选中态底色提亮量不在 (0.05,0.85)（" + selBg + "）—— 0 = 还是太深，0.85+ = 成了白底块");
            if (!(selInk > 0.25f && selInk < 0.80f))
                errs.Add("选中态字色提亮量不在 (0.25,0.8)（" + selInk + "）");
            float seal = SealTextFontSize;
            if (seal <= 22f) errs.Add("封条字没有放大（" + seal + "）");
            
            if (seal <= 28f) errs.Add("封条字没有放大两档（应 > 28，实际 " + seal + "）");
            bool sealSpace = SealTextLetterSpaced;
            if (!sealSpace) errs.Add("封条字没有逐字加空格");
            {
                string spL = SealSpaced(VotePanelV2Plan.SealLegislativeText);
                if (spL.IndexOf(' ') < 0) errs.Add("左封条字逐字空格没生效（" + spL + "）");
                float wL = SealSpacedTextWidth(spL, seal);
                float pwL = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealLeft).W;
                if (wL > pwL)
                    errs.Add("左封条字加空格后估宽 " + wL + " > 牌宽 " + pwL + "（会溢出）");
                string spR = SealSpaced(VotePanelV2Plan.SealCourtText);
                float wR = SealSpacedTextWidth(spR, seal);
                float pwR = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealRight).W;
                if (wR > pwR)
                    errs.Add("右封条字加空格后估宽 " + wR + " > 牌宽 " + pwR + "（会溢出）");
            }

            bool inner = FrameInnerLine, corners = FrameGoldCorners;
            if (!inner || FrameInnerInset <= 0f) errs.Add("外框没有内细线");
            if (!corners || FrameCornerLen <= 0f) errs.Add("外框没有四角金括号");
            bool pborder = PanelDoubleBorder;
            if (!pborder || PanelBorderThickness <= 0f || PanelInnerInset <= 0f)
                errs.Add("面板块没有双重描边");
            bool titleRule = TitleBarRule, ornaments = TitleOrnaments, hdr = HeaderRules;
            if (!titleRule) errs.Add("标题条下没有分隔线");
            bool backdrop = HeaderBackdrop;
            if (!backdrop || HeaderBackdropH < 80f) errs.Add("顶栏没有定稿图的暗红底（96 高）");
            if (!ornaments) errs.Add("标题两侧没有装饰线/菱形");
            if (!hdr) errs.Add("栏头下没有装饰线");
            bool pbar = PartyColorBar;
            if (!pbar || PartyColorBarW <= 0f) errs.Add("党团行没有左侧色条");
            bool pcenter = PartyNameCentered;
            if (!pcenter) errs.Add("党团名没有垂直居中");
            bool sborder = SealPlateBorder;
            if (!sborder || SealPlateBorderW <= 0f) errs.Add("封条牌没有红描边");
            bool cells = BarCells;
            if (!cells || ParliamentBarCells != 250 || CourtBarCells != 11)
                errs.Add("分段条没有按 250 / 11 格分段");

            
            float rr = VotePanelV2Plan.RowTint.R, rg = VotePanelV2Plan.RowTint.G, rb = VotePanelV2Plan.RowTint.B;
            if (!(rr < 0.6f && rg > 0.7f && rb > 0.7f))
                errs.Add("行底 tint 不是定稿图的青绿（" + rr + "," + rg + "," + rb + "）");
            float pr = VotePanelV2Plan.PanelTint.R, pg = VotePanelV2Plan.PanelTint.G, pb = VotePanelV2Plan.PanelTint.B;
            if (!(pr < 0.6f && pg < 0.7f && pb < 0.7f))
                errs.Add("面板 tint 不是定稿图的深色（" + pr + "," + pg + "," + pb + "）");

            
            if (PartyNameCentered)
            {
                float rowCy = (VotePanelSelfPlan.PartyRow(0).Y1 + VotePanelSelfPlan.PartyRow(0).Y2) * 0.5f;
                float nameCy = (VotePanelSelfPlan.PartyName(0).Y1 + VotePanelSelfPlan.PartyName(0).Y2) * 0.5f;
                if (Math.Abs(rowCy - nameCy) > 0.5f)
                    errs.Add("党团名盒没有垂直居中（行心 " + rowCy + " vs 名心 " + nameCy + "）");
            }

            
            if (SealPlateBorder)
            {
                VotePanelV2Plan.Box plate = VotePanelSelfPlan.SealPlate(VotePanelSelfPlan.SealLeft);
                if (plate.X1 < VotePanelSelfPlan.SealLeft.X1 - 0.01f
                    || plate.X2 > VotePanelSelfPlan.SealLeft.X2 + 0.01f
                    || plate.Y1 < VotePanelSelfPlan.SealLeft.Y1 - 0.01f
                    || plate.Y2 > VotePanelSelfPlan.SealLeft.Y2 + 0.01f)
                    errs.Add("封条牌掉出左列");
            }

            
            
            
            {
                float headFs = TierHeadFontSize, voteFs = BlocVoteFontSize, rulerFs = CourtRulerNumberFontSize;
                if (headFs < 18f) errs.Add("头行短标签字号 " + headFs + " 太小（≥18）");
                if (voteFs < 20f) errs.Add("档案行票数字号 " + voteFs + " 太小（≥20）");
                if (rulerFs < 18f) errs.Add("标尺门槛数字字号 " + rulerFs + " 太小（≥18）");
                float sr = TierCardFrameSelected.R, sg = TierCardFrameSelected.G, sb = TierCardFrameSelected.B;
                if (!(sr > 0.9f && sg > 0.8f && sb > 0.5f))
                    errs.Add("选中态描边不是香槟金 (0.965,0.878,0.612)（实测 " + sr + "," + sg + "," + sb + "）");
                float nw = TierCardFrameW, sw = TierCardFrameSelW;
                if (!(sw > nw)) errs.Add("选中态线宽 " + sw + " 不大于常态 " + nw);
                float wa = TierCardSelectedWashAlpha, wr = TierCardSelectedWash.R;
                
                float arc = TierCardArchiveAlpha, hw = TierCardHoverWashAlpha, wmA = TierCardWatermarkAlpha;
                float grMin = TierCardGrainAlphaMin, grMax = TierCardGrainAlphaMax;
                float nrA = TierCardNameRuleAlpha, nf = TierCardFrameNormalAlpha;
                if (!(arc >= 0.15f && arc <= 0.25f)) errs.Add("档案框 alpha 不在 15–25%：" + arc);
                if (!(hw >= 0.08f && hw <= 0.12f)) errs.Add("悬停底晕 alpha 不在 8–12%：" + hw);
                if (!(wmA >= 0.04f && wmA <= 0.07f)) errs.Add("水印 alpha 不在 4–7%：" + wmA);
                if (!(grMin >= 0.02f && grMax <= 0.04f && grMin <= grMax))
                    errs.Add("颗粒目标 alpha 不在 2–4%：" + grMin + ".." + grMax);
                float geff = TierCardGrainEffectiveMax;
                if (!(geff >= 0.02f && geff <= 0.04f))
                    errs.Add("颗粒有效最大 alpha 不在 2–4%：" + geff);
                if (!(nrA > 0.05f && nrA < 0.9f)) errs.Add("卡名短横线 alpha 不合理：" + nrA);
                if (!(nf >= 0.30f && nf <= 0.60f)) errs.Add("常态细框 alpha 不合理：" + nf);
                float gta = TierCardGradTopAlpha, gba = TierCardGradBottomAlpha;
                if (!(gta > 0f && gta < gba && gba < 1f))
                    errs.Add("卡面渐变不满足 顶部略透<底部压暗<1：" + gta + " / " + gba);
                if (!(wa > 0.05f && wa < 0.85f)) errs.Add("选中态底纹 alpha 不在 (0.05,0.85)：" + wa);
                if (!(wr < 0.5f)) errs.Add("选中态底纹不是深青（R=" + wr + "）");
                float inkLift = AttitudeInkLift;
                if (!(inkLift > 0.05f && inkLift < 0.45f))
                    errs.Add("态度词提亮量不在 (0.05,0.45)：" + inkLift);
                
                float newLeft = AttitudeLeftFontSize, newBadge = AttitudeBadgeFontSize;
                if (!(newLeft >= 24f && newBadge >= 22f))
                    errs.Add("态度格名字/徽章没调到 24/22（实测 " + newLeft + " / " + newBadge + "）");
            }
            return errs;
        }
    }
}
