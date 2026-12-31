using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    




















































    internal static class VoteSceneBandPlan
    {
        
        
        
        
        internal const string ResScene = "vote_scene_assembly.png";
        





        internal const float SceneTexW = 1329f, SceneTexH = 450f;
        
        internal static float SceneAspect { get { return SceneTexW / SceneTexH; } }
        




        internal const float SceneSrcW = 1344f, SceneSrcH = 756f;
        internal const float SceneSrcCropX = 7f, SceneSrcCropY = 205f;
        
        internal const float SceneTexWLegacy = 1280f, SceneTexHLegacy = 400f;

        
        
        
        

        internal const float BandTop = VotePanelSelfPlan.TierAreaTop;
        
        internal const float BandBottom = VotePanelSelfPlan.TierAreaBottom;
        
        internal const float BandH = BandBottom - BandTop;

        




        internal static float BandW { get { return VotePanelSelfPlan.TierGroupW; } }
        
        internal static float BandX1
        {
            get { return (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f - BandW * 0.5f; }
        }
        
        internal static float BandX2
        {
            get { return (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f + BandW * 0.5f; }
        }

        




        internal static VotePanelV2Plan.Box BandBox()
        {
            return new VotePanelV2Plan.Box(BandX1, BandTop, BandX2, BandBottom);
        }

        



        internal static VotePanelV2Plan.Box SceneBox() { return BandBox(); }

        
        
        
        
        
        
        
        
        
        
        internal static VotePanelV2Plan.Box PlateBox() { return BandBox(); }
        
        internal static VotePanelV2Plan.Rgb BandFill() { return VotePanelSelfPlan.AmendSlotFill; }

        
        
        
        




        internal const float CropCenterY = 0.5f;

        








        internal static void CropRect(float texW, float texH,
            out float rx, out float ry, out float rw, out float rh)
        {
            float want = BandBox().W / BandBox().H;          
            float have = texW / texH;                        
            rx = 0f; ry = 0f; rw = texW; rh = texH;
            if (want <= 0f || have <= 0f) return;
            if (have < want)
            {
                
                rw = texW;
                rh = texW / want;
            }
            else
            {
                
                rh = texH;
                rw = texH * want;
            }
            if (rw > texW) rw = texW;
            if (rh > texH) rh = texH;
            rx = (texW - rw) * 0.5f;                          
            ry = (texH - rh) * CropCenterY;                   
            if (rx < 0f) rx = 0f;
            if (ry < 0f) ry = 0f;
        }

        
        internal static float CropAspect
        {
            get
            {
                float rx, ry, rw, rh;
                CropRect(SceneTexW, SceneTexH, out rx, out ry, out rw, out rh);
                return rh > 0.0001f ? rw / rh : 0f;
            }
        }

        
        
        
        







        internal const float SceneTintR = 0.62f, SceneTintG = 0.74f, SceneTintB = 0.80f;
        

        internal static VotePanelV2Plan.Rgb SceneTint()
        {
            return new VotePanelV2Plan.Rgb(SceneTintR, SceneTintG, SceneTintB);
        }

        
        
        
        






        internal const float SceneVignetteAlpha = 0.55f;
        
        internal const bool SceneVignetteOn = true;
        
        internal static float SceneVignettePeakAlpha
        {
            get { return SceneVignetteAlpha * VoteArt2Plan.CourtPortraitVignetteAlpha; }
        }
        
        internal const float SceneFrameW = 1f;

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            VotePanelV2Plan.Box band = BandBox();
            VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;

            
            if (Math.Abs(band.Y1 - 632f) > 0.01f || Math.Abs(band.Y2 - 932f) > 0.01f)
                errs.Add("底栏盒不是 632..932（实测 y " + Num(band.Y1) + ".." + Num(band.Y2) + "）");
            if (Math.Abs(band.H - 300f) > 0.01f)
                errs.Add("底栏高不是 300（实测 " + Num(band.H) + "）");
            {
                float minW = VotePanelSelfPlan.TierGroupW;        
                if (band.W < minW - 0.01f)
                    errs.Add("底栏宽 " + Num(band.W) + " < 三档卡组宽 " + Num(minW)
                        + "（收窄过头 ⇒ CELL 态三张卡装不下）");
                if (Math.Abs(band.W - minW) > 0.01f)
                    errs.Add("底栏宽不是三档卡组宽（" + Num(band.W) + " vs " + Num(minW)
                        + "）⇒「容器 = 卡组」不成立");
                float midC = (VotePanelSelfPlan.MidX1 + VotePanelSelfPlan.MidX2) * 0.5f;
                float bc = (band.X1 + band.X2) * 0.5f;
                if (Math.Abs(bc - midC) > 0.01f)
                    errs.Add("底栏盒没有以中栏中心居中（盒心 " + Num(bc) + " vs 中栏心 " + Num(midC) + "）");
                float lg = band.X1 - VotePanelSelfPlan.MidX1, rg = VotePanelSelfPlan.MidX2 - band.X2;
                if (Math.Abs(lg - rg) > 0.01f)
                    errs.Add("底栏盒左右留白不等（左 " + Num(lg) + " / 右 " + Num(rg) + "）");
            }
            if (Math.Abs(band.X1 - area.X1) > 0.01f || Math.Abs(band.X2 - area.X2) > 0.01f)
                errs.Add("底栏盒与三档区不同宽（底栏 " + Num(band.X1) + ".." + Num(band.X2)
                    + " vs 三档区 " + Num(area.X1) + ".." + Num(area.X2) + "）");
            if (Math.Abs(band.Y1 - area.Y1) > 0.01f || Math.Abs(band.Y2 - area.Y2) > 0.01f)
                errs.Add("底栏盒与三档区不同高（底栏 " + Num(band.Y1) + ".." + Num(band.Y2)
                    + " vs 三档区 " + Num(area.Y1) + ".." + Num(area.Y2) + "）");

            
            VotePanelV2Plan.Box sb = SceneBox();
            if (Math.Abs(sb.X1 - band.X1) > 0.01f || Math.Abs(sb.Y1 - band.Y1) > 0.01f
                || Math.Abs(sb.X2 - band.X2) > 0.01f || Math.Abs(sb.Y2 - band.Y2) > 0.01f)
                errs.Add("场景图显示盒 ≠ 底栏盒（不铺满底栏）");
            {
                VotePanelV2Plan.Box pl = PlateBox();
                if (Math.Abs(pl.X1 - band.X1) > 0.01f || Math.Abs(pl.Y1 - band.Y1) > 0.01f
                    || Math.Abs(pl.X2 - band.X2) > 0.01f || Math.Abs(pl.Y2 - band.Y2) > 0.01f)
                    errs.Add("底栏底（Plate）≠ 底栏盒（框和底不是同一只盒）");
                VotePanelV2Plan.Rgb f = BandFill();
                if (!(f.R < 0.1f && f.G < 0.1f && f.B < 0.1f))
                    errs.Add("底栏底色不是深档（R=" + Num(f.R) + " G=" + Num(f.G) + " B=" + Num(f.B) + "）");
            }
            {
                double a = sb.W / sb.H, want = band.W / band.H;
                if (Math.Abs(a - want) > 0.001)
                    errs.Add("场景图显示盒比例 " + a.ToString("0.####", CultureInfo.InvariantCulture)
                        + " ≠ 底栏比例 " + want.ToString("0.####", CultureInfo.InvariantCulture));
            }

            
            float rx, ry, rw, rh;
            CropRect(SceneTexW, SceneTexH, out rx, out ry, out rw, out rh);
            if (rw <= 0f || rh <= 0f) errs.Add("裁切矩形是空的");
            if (rx < -0.01f || ry < -0.01f || rx + rw > SceneTexW + 0.01f || ry + rh > SceneTexH + 0.01f)
                errs.Add("裁切矩形掉出源图（" + Num(rx) + "," + Num(ry) + " " + Num(rw) + "×" + Num(rh) + "）");
            if (Math.Abs(rw - SceneTexW) > 0.01f)
                errs.Add("cover-crop 没有水平满宽（rw=" + Num(rw) + " vs 源宽 " + Num(SceneTexW) + "）");
            if (Math.Abs(ry - (SceneTexH - rh - ry)) > 0.01f)
                errs.Add("cover-crop 垂直不居中（上 " + Num(ry) + " vs 下 " + Num(SceneTexH - rh - ry) + "）");
            {
                
                
                
                
                
                double sa = SceneAspect, want = band.W / band.H;
                if (Math.Abs(sa - want) > want * 0.01)
                    errs.Add("源图比例 " + sa.ToString("0.####", CultureInfo.InvariantCulture)
                        + " 与底栏比例 " + want.ToString("0.####", CultureInfo.InvariantCulture)
                        + " 差 > 1%（素材没按底栏比例裁）");
            }
            {
                double ca = rh > 0.0001f ? rw / rh : 0.0;
                double want = band.W / band.H;
                if (Math.Abs(ca - want) > 0.001)
                    errs.Add("裁切件比例 " + ca.ToString("0.####", CultureInfo.InvariantCulture)
                        + " ≠ 底栏比例 " + want.ToString("0.####", CultureInfo.InvariantCulture)
                        + " ⇒ 会被拉变形");
            }
            {
                
                
                float cropH = rh / SceneTexH;
                if (cropH < 0.90f)
                    errs.Add("cover-crop 裁掉太多（只剩源图高 " + Num(cropH * 100f) + "% · 应 ≥ 90%）");
            }

            
            {
                float tr = SceneTintR, tg = SceneTintG, tb = SceneTintB;
                if (!(tr < 1f && tg < 1f && tb < 1f))
                    errs.Add("冷青暗调乘子没有全部 < 1（" + Num(tr) + "," + Num(tg) + "," + Num(tb)
                        + "）⇒ 不是压暗");
                if (!(tg > tr && tb > tr))
                    errs.Add("冷青暗调不是冷调（R=" + Num(tr) + " G=" + Num(tg) + " B=" + Num(tb) + "）");
                float peak = Math.Max(tr, Math.Max(tg, tb));
                if (!(peak <= 0.85f && peak >= 0.5f))
                    errs.Add("压暗乘子峰值 " + Num(peak) + " 不在 0.50..0.85（太亮压不住 / 太暗看不清）");
            }

            
            {
                float vp = SceneVignettePeakAlpha;
                if (!(vp > 0.15f && vp <= 0.45f))
                    errs.Add("场景图暗角峰值 alpha=" + Num(vp) + "（应 0.15..0.45）");
                if (Math.Abs(SceneFrameW - 1f) > 0.001f)
                    errs.Add("场景图细金边粗=" + Num(SceneFrameW) + "（应 **1 px**）");
            }

            
            {
                VotePanelSelfPlan.SelfUiState st0 = VotePanelSelfPlan.Initial();
                
                if (VotePanelSelfPlan.ShowSceneBand(st0)) errs.Add("DEFAULT 态底栏场景图还开着（应隐藏）");
                if (VotePanelSelfPlan.ShowTierBlocks(st0)) errs.Add("DEFAULT 态底栏三档卡还开着（应隐藏）");
                if (VotePanelSelfPlan.ShowSmallFlag(st0)) errs.Add("DEFAULT 态小旗还开着（被底栏接管了）");
                if (!VotePanelSelfPlan.ShowBigFlag(st0)) errs.Add("DEFAULT 态大国旗没开（应恢复默认国旗展示）");
                if (VotePanelSelfPlan.ShowFactionGrid(st0)) errs.Add("DEFAULT 态 2×2 派系栏还开着（应隐藏）");
                
                VotePanelSelfPlan.SelfUiState st1 = VotePanelSelfPlan.ChooseParty(st0, "PFJP");
                if (!VotePanelSelfPlan.ShowSceneBand(st1)) errs.Add("PARTY 态底栏没显示场景图");
                if (VotePanelSelfPlan.ShowTierBlocks(st1)) errs.Add("PARTY 态底栏把贿赂按钮组开了（应等选了派系）");
                if (VotePanelSelfPlan.ShowSmallFlag(st1)) errs.Add("PARTY 态小旗还开着（应让位给底栏场景图）");
                if (VotePanelSelfPlan.ShowBigFlag(st1)) errs.Add("PARTY 态大国旗还开着（应让位）");
                if (!VotePanelSelfPlan.ShowFactionGrid(st1)) errs.Add("PARTY 态 2×2 派系栏没展开");
                
                VotePanelSelfPlan.SelfUiState st2 = VotePanelSelfPlan.ChooseCell(st1, 0);
                if (!VotePanelSelfPlan.ShowTierBlocks(st2)) errs.Add("CELL 态底栏没切成贿赂按钮组（三档卡）");
                if (VotePanelSelfPlan.ShowSceneBand(st2)) errs.Add("CELL 态底栏场景图还开着（应让位给三档卡）");
                if (VotePanelSelfPlan.ShowSmallFlag(st2)) errs.Add("CELL 态小旗还开着");
                if (VotePanelSelfPlan.ShowBigFlag(st2)) errs.Add("CELL 态大国旗还开着");
                
                VotePanelSelfPlan.SelfUiState st3 = VotePanelSelfPlan.ChooseParty(st2, "PFJP");
                if (VotePanelSelfPlan.ShowSceneBand(st3) || VotePanelSelfPlan.ShowTierBlocks(st3))
                    errs.Add("取消选择后底栏没藏起来");
                if (!VotePanelSelfPlan.ShowBigFlag(st3)) errs.Add("取消选择后大国旗没回来");
                
                string[] codes = new string[] { "USP", "PFJP", "NFP", "IND" };
                for (int ci = 0; ci < codes.Length; ci++)
                {
                    for (int cell = -1; cell < VotePanelV2Plan.CellDisplayNames.Length; cell++)
                    {
                        var s = new VotePanelSelfPlan.SelfUiState { Group = codes[ci], Cell = cell };
                        if (VotePanelSelfPlan.ShowSceneBand(s) && VotePanelSelfPlan.ShowTierBlocks(s))
                        { errs.Add("Group=" + codes[ci] + " cell=" + cell + " 底栏同开场景图与三档卡"); }
                        if (VotePanelSelfPlan.ShowSmallFlag(s))
                        { errs.Add("Group=" + codes[ci] + " cell=" + cell + " 小旗还在开（被底栏接管）"); }
                    }
                }
            }

            
            
            {
                for (int i = 0; i < 3; i++)
                {
                    VotePanelV2Plan.Box t = VotePanelSelfPlan.TierBlock(i);
                    if (t.Y1 < band.Y1 - 0.01f || t.Y2 > band.Y2 + 0.01f
                        || t.X1 < band.X1 - 0.01f || t.X2 > band.X2 + 0.01f)
                        errs.Add("三档卡 " + i + " 掉出底栏盒（卡 " + Num(t.X1) + ".." + Num(t.X2)
                            + " y " + Num(t.Y1) + ".." + Num(t.Y2) + "）");
                }
                VotePanelV2Plan.Box g0 = VotePanelSelfPlan.TierBlock(0);
                VotePanelV2Plan.Box g2 = VotePanelSelfPlan.TierBlock(2);
                if (Math.Abs(g0.X1 - band.X1) > 0.01f)
                    errs.Add("三档卡组**左沿**没和底栏框左沿对齐（" + Num(g0.X1) + " vs " + Num(band.X1) + "）");
                if (Math.Abs(g2.X2 - band.X2) > 0.01f)
                    errs.Add("三档卡组**右沿**没和底栏框右沿对齐（" + Num(g2.X2) + " vs " + Num(band.X2) + "）");
                if (Math.Abs(g0.Y1 - band.Y1) > 0.01f)
                    errs.Add("三档卡**顶**没和底栏框顶对齐（" + Num(g0.Y1) + " vs " + Num(band.Y1) + "）");
                if (Math.Abs(g0.Y2 - band.Y2) > 0.01f)
                    errs.Add("三档卡**底**没和底栏框底对齐（" + Num(g0.Y2) + " vs " + Num(band.Y2) + "）");
            }

            
            
            
            {
                VotePanelSelfPlan.SelfUiState d = VotePanelSelfPlan.Initial();
                VotePanelSelfPlan.SelfUiState p = VotePanelSelfPlan.ChooseParty(d, "PFJP");
                VotePanelSelfPlan.SelfUiState c = VotePanelSelfPlan.ChooseCell(p, 0);
                if (VotePanelSelfPlan.ShowBandFrame(d)) errs.Add("DEFAULT 态底栏框还开着（应整条隐藏）");
                if (!VotePanelSelfPlan.ShowBandFrame(p)) errs.Add("PARTY 态底栏框没开");
                if (!VotePanelSelfPlan.ShowBandFrame(c)) errs.Add("CELL 态底栏框没开（人类：图消失但框不消失）");
                if (!VotePanelSelfPlan.ShowSceneBand(p)) errs.Add("PARTY 态底栏场景图没开");
                if (VotePanelSelfPlan.ShowSceneBand(c)) errs.Add("CELL 态底栏场景图还开着（应消失）");
                
                string[] codes = new string[] { "USP", "PFJP", "NFP", "IND" };
                for (int ci = 0; ci < codes.Length; ci++)
                {
                    for (int cell = -1; cell < VotePanelV2Plan.CellDisplayNames.Length; cell++)
                    {
                        var s = new VotePanelSelfPlan.SelfUiState { Group = codes[ci], Cell = cell };
                        if (VotePanelSelfPlan.ShowSceneBand(s) && !VotePanelSelfPlan.ShowBandFrame(s))
                        { errs.Add("Group=" + codes[ci] + " cell=" + cell + " 有场景图却没有框"); }
                        if (VotePanelSelfPlan.ShowSceneBand(s) && VotePanelSelfPlan.ShowTierBlocks(s))
                        { errs.Add("Group=" + codes[ci] + " cell=" + cell + " 场景图与三档卡同开"); }
                    }
                }
            }

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
