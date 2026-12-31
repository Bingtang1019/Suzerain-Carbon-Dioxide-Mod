using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    




















    internal static class VoteFlagPlan
    {
        
        internal const string ResFlag = "vote_flag.png";
        
        internal const float FlagTexW = 250f, FlagTexH = 140f;

        




        internal const float FlagHeight = 0f;
        
        internal const float FlagInset = 6f;

        
        internal static bool ShowFlag(int cellIndex) { return cellIndex < 0; }

        
        internal static bool ShowTierBlocks(int cellIndex) { return cellIndex >= 0; }

        





        internal static VotePanelV2Plan.Box FlagBox()
        {
            VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
            float maxW = area.W - FlagInset * 2f;
            float maxH = area.H - FlagInset * 2f;
            float h = maxH;
            float w = h * (FlagTexW / FlagTexH);
            if (w > maxW) { w = maxW; h = w * (FlagTexH / FlagTexW); }
            float cx = (area.X1 + area.X2) * 0.5f;
            float cy = (area.Y1 + area.Y2) * 0.5f;
            return new VotePanelV2Plan.Box(cx - w * 0.5f, cy - h * 0.5f, cx + w * 0.5f, cy + h * 0.5f);
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal static float FlagDefaultBandTop { get { return VotePanelSelfPlan.AttitudeAreaTop; } }
        




        internal const float FlagDefaultBandBottomY = 920f;
        internal static float FlagDefaultBandBottom { get { return FlagDefaultBandBottomY; } }

        



        internal static VotePanelV2Plan.Box FlagDefaultBox()
        {
            float top = FlagDefaultBandTop, bottom = FlagDefaultBandBottom;
            float cx = (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f;
            float cy = (top + bottom) * 0.5f;
            float maxW = (VotePanelSelfPlan.MidX2 - VotePanelSelfPlan.MidX1) - FlagInset * 2f;
            float maxH = (bottom - top) - FlagInset * 2f;
            float h = maxH;
            float w = h * (FlagTexW / FlagTexH);
            if (w > maxW) { w = maxW; h = w * (FlagTexH / FlagTexW); }
            return new VotePanelV2Plan.Box(cx - w * 0.5f, cy - h * 0.5f, cx + w * 0.5f, cy + h * 0.5f);
        }

        










        internal const float FlagVignetteAlpha = 0.85f;
        
        internal const bool FlagVignetteOn = true;
        


        internal static float FlagVignettePeakAlpha
        {
            get { return FlagVignetteAlpha * VoteArt2Plan.CourtPortraitVignetteAlpha; }
        }
        
        internal const float FlagVignettePeakMin = 0.40f, FlagVignettePeakMax = 0.50f;
        
        internal const float FlagFrameW = 1f;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        internal const float FlagBigTintR = 0.78f, FlagBigTintG = 0.82f, FlagBigTintB = 0.84f;
        
        internal static VotePanelV2Plan.Rgb FlagBigTint
        {
            get { return new VotePanelV2Plan.Rgb(FlagBigTintR, FlagBigTintG, FlagBigTintB); }
        }
        
        internal const float FlagWhiteBandBase = 245f;
        
        internal static float FlagWhiteBandAfterTintMax { get { return FlagWhiteBandBase * FlagBigTintB; } }
        
        internal static float FlagWhiteBandAfterTintMin { get { return FlagWhiteBandBase * FlagBigTintR; } }
        
        internal const float FlagWhiteBandAfterTintLo = 185f, FlagWhiteBandAfterTintHi = 210f;

        
        internal static bool[] TierBlockVisible(int cellIndex)
        {
            bool on = ShowTierBlocks(cellIndex);
            return new bool[] { on, on, on };
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
            VotePanelV2Plan.Box fb = FlagBox();

            
            if (!ShowFlag(-1)) errs.Add("未选中派系（cell=-1）时没显示国旗");
            if (ShowFlag(0)) errs.Add("选中派系（cell=0）时还显示国旗");
            if (ShowTierBlocks(-1)) errs.Add("未选中派系时三档块还开着");
            if (!ShowTierBlocks(0)) errs.Add("选中派系后三档块没恢复");
            for (int c = -1; c < VotePanelV2Plan.CellDisplayNames.Length; c++)
            {
                if (ShowFlag(c) == ShowTierBlocks(c))
                { errs.Add("cell=" + c + " 时国旗与三档块同开同关（应互为反相）"); break; }
            }

            
            if (fb.X1 < area.X1 + FlagInset - 0.01f || fb.X2 > area.X2 - FlagInset + 0.01f
                || fb.Y1 < area.Y1 + FlagInset - 0.01f || fb.Y2 > area.Y2 - FlagInset + 0.01f)
                errs.Add("国旗盒掉出三档区/太贴边：x " + Num(fb.X1) + ".." + Num(fb.X2)
                    + " y " + Num(fb.Y1) + ".." + Num(fb.Y2) + "（区 " + Num(area.X1) + ".." + Num(area.X2)
                    + " / " + Num(area.Y1) + ".." + Num(area.Y2) + "）");
            float fcx = (fb.X1 + fb.X2) * 0.5f, fcy = (fb.Y1 + fb.Y2) * 0.5f;
            float acx = (area.X1 + area.X2) * 0.5f, acy = (area.Y1 + area.Y2) * 0.5f;
            if (Math.Abs(fcx - acx) > 0.01f || Math.Abs(fcy - acy) > 0.01f)
                errs.Add("国旗盒没在三档区正中（国旗中心 " + Num(fcx) + "," + Num(fcy)
                    + " vs 区中心 " + Num(acx) + "," + Num(acy) + "）");
            double asp = fb.W / fb.H, want = FlagTexW / FlagTexH;
            if (Math.Abs(asp - want) > 0.001)
                errs.Add("国旗盒长宽比 " + asp.ToString("0.####", CultureInfo.InvariantCulture)
                    + " ≠ 原版 " + want.ToString("0.####", CultureInfo.InvariantCulture) + "（会被拉变形）");

            
            bool[] vis = TierBlockVisible(-1);
            if (vis.Length != 3) errs.Add("三档块可见性数组长度=" + vis.Length + "（应 3）");
            if (vis[0] || vis[1] || vis[2]) errs.Add("未选中时三档块可见性不是全 false");
            bool[] vis2 = TierBlockVisible(0);
            if (!vis2[0] || !vis2[1] || !vis2[2]) errs.Add("选中后三档块可见性不是全 true");

            
            
            
            VotePanelV2Plan.Box big = FlagDefaultBox();
            float bandTop = FlagDefaultBandTop, bandBottom = FlagDefaultBandBottom;

            
            if (big.Y1 < bandTop + FlagInset - 0.01f || big.Y2 > bandBottom - FlagInset + 0.01f)
                errs.Add("默认态国旗盒掉出 422..920 带/太贴边：y " + Num(big.Y1) + ".." + Num(big.Y2)
                    + "（带 " + Num(bandTop) + ".." + Num(bandBottom) + "）");
            if (big.X1 < VotePanelSelfPlan.MidX1 - 0.01f || big.X2 > VotePanelSelfPlan.MidX2 + 0.01f)
                errs.Add("默认态国旗盒掉出中栏：x " + Num(big.X1) + ".." + Num(big.X2)
                    + "（中栏 " + Num(VotePanelSelfPlan.MidX1) + ".." + Num(VotePanelSelfPlan.MidX2) + "）");
            {
                float bcx = (big.X1 + big.X2) * 0.5f, bcy = (big.Y1 + big.Y2) * 0.5f;
                float mcx = (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f;
                float wcy = (bandTop + bandBottom) * 0.5f;
                if (Math.Abs(bcx - mcx) > 0.01f)
                    errs.Add("默认态国旗盒没在中栏水平居中（" + Num(bcx) + " vs " + Num(mcx) + "）");
                if (Math.Abs(bcy - wcy) > 0.01f)
                    errs.Add("默认态国旗盒没在 422..920 里竖直居中（" + Num(bcy) + " vs " + Num(wcy) + "）");
                double basp = big.W / big.H;
                if (Math.Abs(basp - want) > 0.001)
                    errs.Add("默认态国旗盒长宽比 " + basp.ToString("0.####", CultureInfo.InvariantCulture)
                        + " ≠ 原版 " + want.ToString("0.####", CultureInfo.InvariantCulture));
            }
            
            {
                float k = big.H / fb.H;
                if (k < 1.5f)
                    errs.Add("默认态国旗没放大：高 " + Num(big.H) + " vs 小旗 " + Num(fb.H)
                        + "（倍数 " + k.ToString("0.###", CultureInfo.InvariantCulture) + " < 1.5）");
            }
            
            {
                float peak = FlagVignettePeakAlpha;
                
                if (!(peak >= FlagVignettePeakMin - 0.001f && peak <= FlagVignettePeakMax + 0.001f))
                    errs.Add("国旗暗角峰值 alpha=" + peak.ToString("0.###", CultureInfo.InvariantCulture)
                        + "（应 " + FlagVignettePeakMin.ToString("0.##", CultureInfo.InvariantCulture)
                        + ".." + FlagVignettePeakMax.ToString("0.##", CultureInfo.InvariantCulture)
                        + " · 2.17.78 人类「暗角太弱」• 2.17.73 那只 0.22 **已作废**）");
                if (Math.Abs(FlagFrameW - 1f) > 0.001f)
                    errs.Add("国旗细金边粗=" + Num(FlagFrameW) + "（应 **1 px**）");
            }
            
            {
                float tr = FlagBigTintR, tg = FlagBigTintG, tb = FlagBigTintB;
                
                if (!(tr < 1f && tg < 1f && tb < 1f))
                    errs.Add("大旗压暗乘子不是三通道都 < 1（实测 " + Num(tr) + "," + Num(tg) + "," + Num(tb) + "）");
                
                if (!(tr < tg && tg <= tb + 0.001f))
                    errs.Add("大旗压暗乘子不是冷青形（应 R < G ≤ B，实测 " + Num(tr) + "," + Num(tg)
                        + "," + Num(tb) + "）");
                
                float hi = FlagWhiteBandAfterTintMax, lo = FlagWhiteBandAfterTintMin;
                if (!(hi <= FlagWhiteBandAfterTintHi + 0.001f && lo >= FlagWhiteBandAfterTintLo - 0.001f))
                    errs.Add("大旗白带压暗后 = " + Num(lo) + ".." + Num(hi)
                        + "（应落在 " + Num(FlagWhiteBandAfterTintLo) + ".." + Num(FlagWhiteBandAfterTintHi)
                        + " · 人类给的 190–205 档）");
                
                VotePanelV2Plan.Rgb gd = VotePanelSelfPlan.AmendSlotBorder;
                if (Math.Abs(gd.R * 255f - 246f) > 0.01f || Math.Abs(gd.G * 255f - 224f) > 0.01f
                    || Math.Abs(gd.B * 255f - 156f) > 0.01f)
                    errs.Add("大旗 1 px 细金边不是 #F6E09C（实测 " + (gd.R * 255f).ToString("0.#", CultureInfo.InvariantCulture)
                        + "," + (gd.G * 255f).ToString("0.#", CultureInfo.InvariantCulture)
                        + "," + (gd.B * 255f).ToString("0.#", CultureInfo.InvariantCulture) + "）");
            }
            
            {
                VotePanelSelfPlan.SelfUiState st0 = VotePanelSelfPlan.Initial();
                if (!VotePanelSelfPlan.ShowBigFlag(st0)) errs.Add("默认态（Initial()）没开大国旗");
                if (VotePanelSelfPlan.ShowSmallFlag(st0)) errs.Add("默认态还在开小国旗（应只开大国旗）");
                if (VotePanelSelfPlan.ShowFactionGrid(st0)) errs.Add("默认态 2×2 派系栏还开着（应隐藏）");
                if (VotePanelSelfPlan.ShowTierBlocks(st0)) errs.Add("默认态三档卡还开着（应隐藏）");
                VotePanelSelfPlan.SelfUiState st1 = VotePanelSelfPlan.ChooseParty(st0, "PFJP");
                if (!VotePanelSelfPlan.ShowFactionGrid(st1)) errs.Add("选了党团后 2×2 派系栏没展开");
                if (VotePanelSelfPlan.ShowBigFlag(st1)) errs.Add("选了党团后大国旗还开着（应让位）");
                
                
                if (!VotePanelSelfPlan.ShowSceneBand(st1)) errs.Add("选了党团但没选派系时底栏场景图没开");
                if (VotePanelSelfPlan.ShowSmallFlag(st1)) errs.Add("小国旗还在开（**2.17.74 起被底栏场景图接管**）");
                if (VotePanelSelfPlan.ShowTierBlocks(st1)) errs.Add("还没选派系就把三档卡开了（内容是空的）");
                VotePanelSelfPlan.SelfUiState st2 = VotePanelSelfPlan.ChooseCell(st1, 0);
                if (!VotePanelSelfPlan.ShowTierBlocks(st2)) errs.Add("选了派系后三档卡没展开");
                if (VotePanelSelfPlan.ShowSmallFlag(st2)) errs.Add("选了派系后小国旗还开着（应让位给三档卡）");
                if (VotePanelSelfPlan.ShowSceneBand(st2)) errs.Add("选了派系后底栏场景图还开着（应让位给贿赂按钮组）");
                
                VotePanelSelfPlan.SelfUiState st3 = VotePanelSelfPlan.ChooseParty(st2, "PFJP");
                if (VotePanelSelfPlan.PartySelected(st3)) errs.Add("再点同一党团没取消选择（应回到默认态）");
                if (!VotePanelSelfPlan.ShowBigFlag(st3)) errs.Add("取消选择后大国旗没回来");
                if (VotePanelSelfPlan.ShowSceneBand(st3)) errs.Add("取消选择后底栏场景图没藏（应整条隐藏）");
            }

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
