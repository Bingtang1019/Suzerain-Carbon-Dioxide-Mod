using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    






























    internal static class VoteBlocArtPlan
    {
        
        
        
        
        
        internal const string ResUspC = "vote_bloc_usp_c.png";
        internal const string ResUspM = "vote_bloc_usp_m.png";
        internal const string ResUspU = "vote_bloc_usp_u.png";
        internal const string ResUspR = "vote_bloc_usp_r.png";
        internal const string ResNfpC = "vote_bloc_nfp_c.png";
        internal const string ResNfpR = "vote_bloc_nfp_r.png";
        internal const string ResPfjpC = "vote_bloc_pfjp_c.png";
        internal const string ResPfjpM = "vote_bloc_pfjp_m.png";
        internal const string ResPfjpU = "vote_bloc_pfjp_u.png";
        internal const string ResPfjpR = "vote_bloc_pfjp_r.png";
        internal const string ResInd = "vote_bloc_ind.png";

        
        internal static readonly string[] AllRes =
        {
            ResUspC, ResUspM, ResUspU, ResUspR,
            ResNfpC, ResNfpR,
            ResPfjpC, ResPfjpM, ResPfjpU, ResPfjpR,
            ResInd,
        };

        
        internal const int CellCount = 11;

        
        internal const float TexSide = 64f;

        
        
        
        



        internal static string BlocKey(int cellIndex)
        {
            if (cellIndex < 0 || cellIndex >= VoteUiData.Cells.Length) return null;
            string id = VoteUiData.Cells[cellIndex].Id;
            if (string.IsNullOrEmpty(id)) return null;
            return id.ToLowerInvariant().Replace('-', '_');
        }

        
        internal static string BlocRes(int cellIndex)
        {
            string key = BlocKey(cellIndex);
            return key == null ? null : ("vote_bloc_" + key + ".png");
        }

        




        internal static bool UseWhiteTint(int cellIndex)
        {
            return BlocKey(cellIndex) != null;
        }

        
        
        
        








        internal const float IconSide = 32f;
        
        internal const float IconSideMax = 32f;
        
        internal const float IconLeftInset = 14f;

        






        internal static VotePanelV2Plan.Box IconBox(int row)
        {
            VotePanelV2Plan.Box cell = VotePanelSelfPlan.AttitudeRow(row);
            VotePanelV2Plan.Box name = VotePanelSelfPlan.AttitudeRowLeft(row);
            float cy = (name.Y1 + name.Y2) * 0.5f;
            float x1 = cell.X1 + IconLeftInset;
            return new VotePanelV2Plan.Box(x1, cy - IconSide * 0.5f, x1 + IconSide, cy + IconSide * 0.5f);
        }

        




        internal static float NameTextLeftWorst(int row)
        {
            VotePanelV2Plan.Box name = VotePanelSelfPlan.AttitudeRowLeft(row);
            float cx = (name.X1 + name.X2) * 0.5f;
            float w = 0f;
            for (int i = 0; i < VotePanelV2Plan.CellDisplayNames.Length; i++)
            {
                string s = VotePanelV2Plan.CellDisplayNames[i] ?? "";
                
                
                float sw = WorstNameWidth(s);
                if (sw > w) w = sw;
            }
            return cx - w * 0.5f;
        }

        
        internal static float WorstNameWidth(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0f;
            float f = VoteVisualPolish.AttitudeLeftFontSize;
            float w = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == ' ') w += f * VoteVisualPolish.SpaceWidthFactor;
                else w += (c < 0x80) ? f * VoteVisualPolish.AsciiWidthFactor : f;
            }
            return w;
        }

        
        
        
        
        internal const float NormalBrightness = 0.86f;
        
        internal const float HoverBrightness = 0.94f;
        
        internal const float SelBrightness = 1.00f;

        
        internal static float Brightness(bool selected, bool hover)
        {
            if (selected) return SelBrightness;
            return hover ? HoverBrightness : NormalBrightness;
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            var seenKey = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seenRes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (VoteUiData.Cells.Length != CellCount)
                errs.Add("VoteUiData.Cells 不是 " + CellCount + " 格（实测 " + VoteUiData.Cells.Length + "）");
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
            {
                string key = BlocKey(i);
                string res = BlocRes(i);
                if (string.IsNullOrEmpty(key)) { errs.Add("格 " + i + " 的徽记键为空"); continue; }
                if (string.IsNullOrEmpty(res)) { errs.Add("格 " + i + " 的徽记资源名为空"); continue; }
                if (key.IndexOf('-') >= 0 || key.IndexOf(' ') >= 0 || key != key.ToLowerInvariant())
                    errs.Add("格 " + i + " 的徽记键 [" + key + "] 不是「小写 + 无连字符」形态");
                string want = "vote_bloc_" + key + ".png";
                if (res != want) errs.Add("格 " + i + " 资源名 " + res + "（应 " + want + "）");
                if (!res.StartsWith("vote_bloc_", StringComparison.Ordinal))
                    errs.Add("格 " + i + " 资源名 " + res + " 不以 vote_bloc_ 开头（csproj 的 vote_*.png glob 收得到，但容易和党徽 vote_party_* 混）");
                if (!seenKey.Add(key)) errs.Add("徽记键重复：" + key);
                if (!seenRes.Add(res)) errs.Add("徽记资源名重复：" + res);
                if (i < AllRes.Length && AllRes[i] != res)
                    errs.Add("AllRes[" + i + "]=" + AllRes[i] + " ≠ 派生值 " + res + "（表与 Cells 顺序漂移）");
            }
            if (AllRes.Length != CellCount)
                errs.Add("AllRes 长度 " + AllRes.Length + " ≠ " + CellCount);
            
            if (BlocKey(-1) != null) errs.Add("BlocKey(-1) 应为 null");
            if (BlocKey(CellCount) != null) errs.Add("BlocKey(" + CellCount + ") 应为 null");
            if (BlocRes(-1) != null) errs.Add("BlocRes(-1) 应为 null");
            if (BlocRes(999) != null) errs.Add("BlocRes(999) 应为 null");
            
            for (int i = 0; i < AllRes.Length; i++)
                if (AllRes[i].StartsWith("vote_party_", StringComparison.OrdinalIgnoreCase))
                    errs.Add("徽记资源名 " + AllRes[i] + " 与党徽同名");

            
            for (int i = 0; i < CellCount; i++)
                if (!UseWhiteTint(i)) errs.Add("格 " + i + " 应判为自带色（浅金实色 ⇒ Image.color 走白）");
            if (UseWhiteTint(-1)) errs.Add("UseWhiteTint(-1) 应为 false");
            if (UseWhiteTint(CellCount)) errs.Add("UseWhiteTint(" + CellCount + ") 应为 false");

            
            float side = IconSide, inset = IconLeftInset, sideMax = IconSideMax;
            if (side < 20f || side > sideMax)
                errs.Add("徽记边长 " + Num(side) + " 不在人类给的口径（≥20 且 ≤ " + Num(sideMax) + "）内");
            
            if (Math.Abs(side - 32f) > 4f)
                errs.Add("徽记边长 " + Num(side) + " 不是人类要的「约 32px」");
            if (inset < VoteVisualPolish.PartyColorBarW)
                errs.Add("徽记左缩进 " + Num(inset) + " < 色条宽 " + Num(VoteVisualPolish.PartyColorBarW) + "（会压色条）");
            for (int r = 0; r < VotePanelSelfPlan.AttitudeRowMax; r++)
            {
                VotePanelV2Plan.Box cell = VotePanelSelfPlan.AttitudeRow(r);
                VotePanelV2Plan.Box bar = VotePanelSelfPlan.AttitudeRowBar(r);
                VotePanelV2Plan.Box name = VotePanelSelfPlan.AttitudeRowLeft(r);
                VotePanelV2Plan.Box b = IconBox(r);
                if (Math.Abs(b.W - side) > 0.01f || Math.Abs(b.H - side) > 0.01f)
                    errs.Add("派系行 " + r + " 的徽记盒不是 " + Num(side) + "×" + Num(side)
                        + "（实测 " + Num(b.W) + "×" + Num(b.H) + "）");
                if (b.X1 < cell.X1 - 0.01f || b.X2 > cell.X2 + 0.01f
                    || b.Y1 < cell.Y1 - 0.01f || b.Y2 > cell.Y2 + 0.01f)
                    errs.Add("派系行 " + r + " 的徽记掉出格（徽记 " + Num(b.X1) + ".." + Num(b.X2)
                        + " y " + Num(b.Y1) + ".." + Num(b.Y2) + " vs 格 " + Num(cell.X1) + ".." + Num(cell.X2)
                        + " y " + Num(cell.Y1) + ".." + Num(cell.Y2) + "）");
                if (b.X1 < bar.X2 + 1f)
                    errs.Add("派系行 " + r + " 的徽记压到左色条（徽记左沿 " + Num(b.X1)
                        + " vs 色条右沿 " + Num(bar.X2) + "）");
                if (Math.Abs((b.Y1 + b.Y2) * 0.5f - (name.Y1 + name.Y2) * 0.5f) > 0.01f)
                    errs.Add("派系行 " + r + " 的徽记没对齐名字行中线（徽记心 "
                        + Num((b.Y1 + b.Y2) * 0.5f) + " vs 名字行心 " + Num((name.Y1 + name.Y2) * 0.5f) + "）");
                
                float gap = NameTextLeftWorst(r) - b.X2;
                if (gap < 8f)
                    errs.Add("派系行 " + r + " 的徽记离名字文本太近（余 " + Num(gap)
                        + " px，至少要 8；徽记右沿 " + Num(b.X2) + " vs 最坏文本左沿 " + Num(NameTextLeftWorst(r)) + "）");
                
                VotePanelV2Plan.Box badge = VotePanelSelfPlan.AttitudeRowBadge(r);
                if (VotePanelV2Plan.Overlaps(b, badge) && b.X2 > badge.X1)
                    errs.Add("派系行 " + r + " 的徽记压到第二行徽章盒");
            }

            
            float n = NormalBrightness, h = HoverBrightness, s = SelBrightness;
            if (!(n > 0f && n < h && h < s && s <= 1f))
                errs.Add("徽记亮度序不对：常态 " + Num(n) + " / 悬停 " + Num(h) + " / 选中 " + Num(s)
                    + "（应 0 < 常态 < 悬停 < 选中 ≤ 1）");
            if (Math.Abs(Brightness(true, true) - s) > 1e-6f
                || Math.Abs(Brightness(false, true) - h) > 1e-6f
                || Math.Abs(Brightness(false, false) - n) > 1e-6f)
                errs.Add("Brightness(选中/悬停/常态) 与常量不一致");

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
