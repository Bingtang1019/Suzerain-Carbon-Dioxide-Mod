using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    



































    internal static class VoteArtPlan
    {
        
        
        
        
        internal const string ResIconMedal = "vote_icon_medal.png";
        internal const string ResIconMic = "vote_icon_mic.png";
        internal const string ResIconSafe = "vote_icon_safe.png";
        






        internal const string ResIconAmend = "vote_icon_amend.png";
        
        internal const string KeyAmend = "amend";
        















        internal const string ResIconDeal = "vote_icon_court_deal.png";
        
        internal const string KeyCourtDeal = "court_deal";
        internal const string ResBannerAirships = "vote_banner_airship.png";
        internal const string ResTexFabric = "vote_tex_fabric.png";

        
        internal const float IconTexSide = 64f;
        
        internal const float BannerTexW = 520f, BannerTexH = 96f;
        
        internal const float FabricTexSide = 64f;

        
        
        
        
        internal const int CellCount = 11;
        
        internal const int SlotCount = 3;
        




        internal const int NewArtCell = 3;
        
        internal static readonly string[] DefaultKeys = { "person", "deal", "cash" };
        
        internal static readonly string[] NewArtKeys = { "medal", "mic", "safe" };

        
        
        
        
        
        
        
        
        
        
        
        internal const int UspTierCellCount = 3;

        
        
        
        
        
        
        
        
        
        
        
        
        internal static string TierKeyPrefix(string cellId)
        {
            if (string.IsNullOrEmpty(cellId)) return null;
            return cellId.ToLowerInvariant().Replace('-', '_');
        }

        



        internal static readonly string[][] CellTierKeys = BuildCellTierKeys();

        private static string[][] BuildCellTierKeys()
        {
            VoteCellDef[] cells = VoteUiData.Cells;
            int n = cells != null ? cells.Length : 0;
            var t = new string[n][];
            for (int i = 0; i < n; i++)
            {
                string p = cells[i] != null ? TierKeyPrefix(cells[i].Id) : null;
                t[i] = p == null ? null : new string[] { p + "_1", p + "_2", p + "_4" };
            }
            
            
            if (t != null && NewArtCell >= 0 && NewArtCell < t.Length) t[NewArtCell] = NewArtKeys;
            return t;
        }

        



        internal static readonly string[][] UspTierKeys = SliceCells(CellTierKeys, 0, UspTierCellCount);

        private static string[][] SliceCells(string[][] src, int from, int count)
        {
            var t = new string[count][];
            if (src == null) return t;
            for (int i = 0; i < count; i++)
            {
                int r = from + i;
                t[i] = (r >= 0 && r < src.Length) ? src[r] : null;
            }
            return t;
        }

        
        internal static string[] TierRow(int cellIndex)
        {
            if (cellIndex < 0 || cellIndex >= CellTierKeys.Length) return null;
            return CellTierKeys[cellIndex];
        }

        
        internal static string TierKey(int cellIndex, int slot)
        {
            string[] row = TierRow(cellIndex);
            if (row == null || slot < 0 || slot >= row.Length) return null;
            return row[slot];
        }

        






        internal static string TierRes(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            for (int c = 0; c < CellTierKeys.Length; c++)
            {
                if (c == NewArtCell) continue;        
                string[] row = CellTierKeys[c];
                if (row == null) continue;
                for (int s = 0; s < row.Length; s++)
                    if (string.Equals(row[s], key, StringComparison.Ordinal))
                        return "vote_tier_" + key + ".png";
            }
            return null;
        }

        




        internal static string UspTierRes(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            for (int c = 0; c < UspTierKeys.Length; c++)
            {
                string[] row = UspTierKeys[c];
                if (row == null) continue;
                for (int s = 0; s < row.Length; s++)
                    if (string.Equals(row[s], key, StringComparison.Ordinal))
                        return "vote_tier_" + key + ".png";
            }
            return null;
        }

        








        internal static string IconKey(int cellIndex, int tier)
        {
            int slot = VoteTierTextPlan.SlotOfTier(tier);
            if (slot < 0 || slot >= SlotCount) return null;
            string k = TierKey(cellIndex, slot);
            if (k != null) return k;
            return DefaultKeys[slot];
        }

        







        internal static bool IsSelfColored(string key)
        {
            if (key == "medal" || key == "mic" || key == "safe") return true;   
            if (key == KeyAmend) return true;   
            if (key == KeyCourtDeal) return true;   
            return TierRes(key) != null;      
        }

        
        
        
        









        internal const bool BannerOn = false;
        





        internal const float BannerBandBottomLegacy = 693f;
        
        internal const float BannerInset = 4f;
        






        internal static VotePanelV2Plan.Box BannerBox()
        {
            VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
            float y1 = area.Y1 + BannerInset;
            
            
            float y2 = BannerBandBottomLegacy - BannerInset;
            float h = y2 - y1;
            float w = h * (BannerTexW / BannerTexH);
            float cx = (area.X1 + area.X2) * 0.5f;
            return new VotePanelV2Plan.Box(cx - w * 0.5f, y1, cx + w * 0.5f, y2);
        }

        
        
        
        





        internal const float FabricAlpha = 0.16f;
        
        internal const float FabricInset = 4f;
        
        internal const float FabricTile = FabricTexSide;

        internal static VotePanelV2Plan.Box FabricBox()
        {
            VotePanelV2Plan.Box a = VotePanelSelfPlan.TierArea;
            float k = FabricInset;
            return new VotePanelV2Plan.Box(a.X1 + k, a.Y1 + k, a.X2 - k, a.Y2 - k);
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            
            int[] tiers = VotePanelPlan.BribeTiers;
            if (tiers == null || tiers.Length != 3 || tiers[0] != 1 || tiers[1] != 2 || tiers[2] != 4)
                errs.Add("三档不是 {1,2,4}：（" + (tiers == null ? "null" : string.Join(",", tiers)) + "）");
            else
            {
                if (CellTierKeys.Length != CellCount)
                    errs.Add("CellTierKeys 行数=" + CellTierKeys.Length + "（应 " + CellCount
                        + " = VoteUiData.Cells 的格数）");
                for (int s = 0; s < 3; s++)
                {
                    string wantNew = NewArtKeys[s], wantOld = DefaultKeys[s];
                    string gotNew = IconKey(NewArtCell, tiers[s]);
                    if (gotNew != wantNew)
                        errs.Add("格 " + NewArtCell + " 档 " + tiers[s] + " 图标键=" + (gotNew ?? "null")
                            + "（应 " + wantNew + "）");
                    for (int c = 0; c < CellCount; c++)
                    {
                        
                        string wantKey = TierKey(c, s);
                        if (wantKey == null) { errs.Add("格 " + c + " 第 " + s + " 档在 CellTierKeys 里没有键"); continue; }
                        string k = IconKey(c, tiers[s]);
                        if (k != wantKey)
                            errs.Add("格 " + c + " 档 " + tiers[s] + " 图标键=" + (k ?? "null")
                                + "（应 " + wantKey + "）");
                    }
                    if (IconKey(-1, tiers[s]) != wantOld)
                        errs.Add("未选中派系（cell=-1）档 " + tiers[s] + " 图标键=" + (IconKey(-1, tiers[s]) ?? "null")
                            + "（应回退 " + wantOld + "）");
                }
                
                var seenTierKey = new HashSet<string>(StringComparer.Ordinal);
                for (int c = 0; c < CellTierKeys.Length; c++)
                {
                    string[] rowC = CellTierKeys[c];
                    if (rowC == null || rowC.Length != SlotCount)
                    { errs.Add("CellTierKeys 第 " + c + " 行不是 " + SlotCount + " 档"); continue; }
                    for (int s = 0; s < rowC.Length; s++)
                    {
                        string key1 = rowC[s];
                        if (string.IsNullOrEmpty(key1)) { errs.Add("CellTierKeys[" + c + "," + s + "] 为空"); continue; }
                        if (!seenTierKey.Add(key1)) errs.Add("三档图标键重复：" + key1);
                        if (c == NewArtCell)
                        {
                            if (TierRes(key1) != null)
                                errs.Add("格 " + c + " 的键 " + key1 + " 不该派生出 vote_tier_*.png（它是 vote_icon_*）");
                        }
                        else
                        {
                            string wantRes = "vote_tier_" + key1 + ".png";
                            if (TierRes(key1) != wantRes)
                                errs.Add("键 " + key1 + " ⇒ " + (TierRes(key1) ?? "null") + "（应 " + wantRes + "）");
                        }
                    }
                }
                if (seenTierKey.Count != CellCount * SlotCount)
                    errs.Add("三档图标键数=" + seenTierKey.Count + "（应 " + (CellCount * SlotCount) + " = 11 格 × 3 档）");
                if (IconKey(NewArtCell, 3) != null || IconKey(NewArtCell, 0) != null)
                    errs.Add("越界档（0 / 3）应返回 null（不画）");
                if (IconKey(999, 1) != "person" || IconKey(-7, 4) != "cash")
                    errs.Add("越界格应回退既有三张（实测 " + (IconKey(999, 1) ?? "null") + "/"
                        + (IconKey(-7, 4) ?? "null") + "）");
                
                if (TierKey(0, 0) != "usp_c_1" || TierKey(1, 1) != "usp_m_2" || TierKey(2, 2) != "usp_u_4")
                    errs.Add("格 0/1/2 的 usp_* 键（2.17.67）被改动了");
                if (TierKey(NewArtCell, 0) != "medal" || TierKey(NewArtCell, 1) != "mic"
                    || TierKey(NewArtCell, 2) != "safe")
                    errs.Add("格 " + NewArtCell + " 的 medal/mic/safe 键（2.17.65）被改动了");
                if (UspTierKeys.Length != UspTierCellCount)
                    errs.Add("UspTierKeys 行数=" + UspTierKeys.Length + "（应 " + UspTierCellCount + "）");
                for (int c = 0; c < UspTierKeys.Length; c++)
                    for (int s = 0; s < SlotCount; s++)
                        if (UspTierKeys[c] == null || UspTierKeys[c][s] != TierKey(c, s))
                            errs.Add("UspTierKeys[" + c + "," + s + "] 与 CellTierKeys 漂移");
            }
            
            for (int s = 0; s < SlotCount; s++)
                if (DefaultKeys[s] == NewArtKeys[s])
                    errs.Add("档 " + s + " 新旧图标键同名：" + DefaultKeys[s]);
            if (NewArtKeys[0] == NewArtKeys[1] || NewArtKeys[1] == NewArtKeys[2] || NewArtKeys[0] == NewArtKeys[2])
                errs.Add("新三张图标键有重复");

            
            for (int s = 0; s < SlotCount; s++)
            {
                if (!IsSelfColored(NewArtKeys[s])) errs.Add("新图标 " + NewArtKeys[s] + " 应判为自带色");
                if (IsSelfColored(DefaultKeys[s])) errs.Add("旧图标 " + DefaultKeys[s] + " 不应判为自带色");
            }
            if (IsSelfColored(null)) errs.Add("IsSelfColored(null) 应为 false");

            
            if (VoteTierTextPlan.Phrases.GetLength(0) > NewArtCell)
            {
                
                string p0 = VoteTierTextPlan.Phrase(NewArtCell, 1) ?? "";
                string p1 = VoteTierTextPlan.Phrase(NewArtCell, 2) ?? "";
                string p2 = VoteTierTextPlan.Phrase(NewArtCell, 4) ?? "";
                
                if (p0 != L10n.T("青年聚会", "Youth Meet")
                    || p1 != L10n.T("舆论造势", "Media Push")
                    || p2 != L10n.T("议题资助", "Issue Grant"))
                    errs.Add("格 " + NewArtCell + " 三档主文案=(" + p0 + "/" + p1 + "/" + p2
                             + ") —— 与新图标给的三句（青年聚会/舆论造势/议题资助）不符 ⇒ 图标挂错了行");
            }
            else errs.Add("VoteTierTextPlan.Phrases 行数不足 " + (NewArtCell + 1));

            
            
            
            VotePanelV2Plan.Box area = VotePanelSelfPlan.TierArea;
            VotePanelV2Plan.Box card0 = VotePanelSelfPlan.TierBlock(0);
            VotePanelV2Plan.Box bn = BannerBox();
            if (bn.Y1 < area.Y1 - 0.01f || bn.Y2 > BannerBandBottomLegacy + 0.01f)
                errs.Add("横幅盒越出「三档区顶..横幅带下沿」那条空带：y " + Num(bn.Y1) + ".." + Num(bn.Y2)
                    + "（带 " + Num(area.Y1) + ".." + Num(BannerBandBottomLegacy) + "）");
            
            
            bool bannerOn = BannerOn;
            if (bannerOn)
            {
                for (int i = 0; i < 3; i++)
                    if (VotePanelV2Plan.Overlaps(bn, VotePanelSelfPlan.TierBlock(i)))
                        errs.Add("横幅盒压住第 " + i + " 张三档卡");
            }
            else
            {
                if (!(card0.Y1 < BannerBandBottomLegacy - 0.01f))
                    errs.Add("横幅已关（BannerOn=false）但三档卡顶还在 " + Num(card0.Y1)
                        + "（应 < " + Num(BannerBandBottomLegacy) + "）⇒ 那条 73 px 空带没被吃掉");
                
                
            }
            double asp = bn.W / bn.H, want = BannerTexW / BannerTexH;
            if (Math.Abs(asp - want) > 0.001)
                errs.Add("横幅盒长宽比 " + asp.ToString("0.####", CultureInfo.InvariantCulture) + " ≠ 贴图 "
                    + want.ToString("0.####", CultureInfo.InvariantCulture) + "（会被拉变形）");
            float bcx = (bn.X1 + bn.X2) * 0.5f, acx = (area.X1 + area.X2) * 0.5f;
            if (Math.Abs(bcx - acx) > 0.01f)
                errs.Add("横幅盒没在中栏水平居中（" + Num(bcx) + " vs " + Num(acx) + "）");
            if (bn.W > area.W)
                errs.Add("横幅盒比三档区还宽（" + Num(bn.W) + " > " + Num(area.W) + "）");

            
            
            float fa = FabricAlpha;
            if (fa < 0.10f - 1e-6f || fa > 0.20f + 1e-6f)
                errs.Add("底纹 α=" + Num(fa) + "（人类给的是 0.10–0.20）");
            if (Math.Abs(FabricTile - FabricTexSide) > 0.01f)
                errs.Add("底纹平铺周期 " + Num(FabricTile) + " ≠ 贴图边长 " + Num(FabricTexSide)
                    + "（不是 1:1 平铺，会缩放/联缝）");
            VotePanelV2Plan.Box fb = FabricBox();
            if (fb.X1 < area.X1 - 0.01f || fb.X2 > area.X2 + 0.01f
                || fb.Y1 < area.Y1 - 0.01f || fb.Y2 > area.Y2 + 0.01f)
                errs.Add("底纹盒出了三档区（行动卡区）");

            
            string[] res =
            {
                ResIconMedal, ResIconMic, ResIconSafe, ResBannerAirships, ResTexFabric
            };
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < res.Length; i++)
            {
                if (string.IsNullOrEmpty(res[i])) { errs.Add("资源名 " + i + " 为空"); continue; }
                if (!res[i].StartsWith("vote_", StringComparison.Ordinal) || !res[i].EndsWith(".png", StringComparison.Ordinal))
                    errs.Add("资源名 " + res[i] + " 不是 vote_*.png（csproj 的 glob 收不到）");
                if (!seen.Add(res[i])) errs.Add("资源名重复：" + res[i]);
            }
            
            if (res[0] == VotePanelSelfPlan.TierIconKey(1) || res[2] == VotePanelSelfPlan.TierIconKey(4))
                errs.Add("新图标资源名与既有档位图标冲突");

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
