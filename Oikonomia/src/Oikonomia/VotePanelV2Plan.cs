using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    

















    internal static class VotePanelV2Plan
    {
        
        
        
        internal const float DesignW = 1920f;
        internal const float DesignH = 1080f;

        
        internal struct Box
        {
            internal float X1, Y1, X2, Y2;
            internal Box(float x1, float y1, float x2, float y2) { X1 = x1; Y1 = y1; X2 = x2; Y2 = y2; }
            internal float W { get { return X2 - X1; } }
            internal float H { get { return Y2 - Y1; } }
        }

        
        internal static float NormX(float designX) { return designX / DesignW; }
        
        internal static float NormY(float designY) { return 1f - (designY / DesignH); }

        internal static float AnchorMinX(Box b) { return NormX(b.X1); }
        internal static float AnchorMaxX(Box b) { return NormX(b.X2); }
        internal static float AnchorMinY(Box b) { return NormY(b.Y2); }
        internal static float AnchorMaxY(Box b) { return NormY(b.Y1); }

        
        internal static bool Overlaps(Box a, Box b)
        {
            return a.X1 < b.X2 - 1f && b.X1 < a.X2 - 1f && a.Y1 < b.Y2 - 1f && b.Y1 < a.Y2 - 1f;
        }

        
        
        

        
        
        internal static readonly Box Emblem = new Box(810f, 2f, 1110f, 63f);
        
        internal static readonly Box Title = new Box(60f, 56f, 1860f, 116f);

        
        internal static readonly Box LeftSeatsPanel = new Box(30f, 122f, 470f, 560f);
        internal static readonly Box LeftPartyPanel = new Box(30f, 572f, 470f, 1066f);
        internal static readonly Box LeftCabinetHeader = new Box(48f, 128f, 452f, 166f);
        internal static readonly Box LeftSeatsImage = new Box(100f, 178f, 400f, 178f + 300f * 122f / 234f);
        internal static readonly Box LeftPartyHint = new Box(48f, 584f, 452f, 610f);
        internal const float PartyRowX1 = 44f, PartyRowX2 = 456f, PartyRowTop = 620f, PartyRowH = 100f, PartyRowGap = 12f;
        internal const int PartyRowCount = 4;

        internal static Box PartyRow(int i)
        {
            float y = PartyRowTop + i * (PartyRowH + PartyRowGap);
            return new Box(PartyRowX1, y, PartyRowX2, y + PartyRowH);
        }

        
        internal const float MidX1 = 492f, MidX2 = 1428f;

        
        internal static readonly Box ParliamentLabel = new Box(492f, 130f, 1428f, 158f);
        
        internal static readonly Box ParliamentBar = new Box(492f, 162f, 1428f, 196f);
        
        internal static readonly Box CourtLabel = new Box(492f, 224f, 1428f, 252f);
        
        internal static readonly Box CourtBar = new Box(492f, 256f, 1428f, 290f);

        
        internal const float AttitudeRuleY = 316f;
        internal const float AttitudeRowX1 = 492f, AttitudeRowX2 = 1428f;
        internal const float AttitudeRowTop = 332f, AttitudeRowH = 44f, AttitudeRowStep = 52f;
        
        internal const int AttitudeRowMax = VoteUiData.CellCount;

        internal static Box AttitudeRow(int i)
        {
            float y = AttitudeRowTop + i * AttitudeRowStep;
            return new Box(AttitudeRowX1, y, AttitudeRowX2, y + AttitudeRowH);
        }

        
        internal static readonly Box BribeButton = new Box(492f, 566f, 778f, 632f);
        
        internal static readonly Box ExpandArea = new Box(492f, 652f, 1428f, 984f);
        
        internal static readonly Box FinishButton = new Box(860f, 996f, 1060f, 1050f);

        
        internal static readonly Box RightCourtPanel = new Box(1452f, 122f, 1890f, 512f);
        internal static readonly Box RightBlocPanel = new Box(1452f, 524f, 1890f, 1066f);
        internal static readonly Box RightCourtHeader = new Box(1470f, 128f, 1872f, 166f);
        
        internal static readonly Box RightCourtImage = new Box(1480f, 176f, 1862f, 176f + 382f * 458f / 783f);
        
        internal static readonly Box RightCourtCaption = new Box(1470f, 404f, 1872f, 434f);

        internal const float BlocRowX1 = 1466f, BlocRowX2 = 1876f, BlocRowTop = 536f, BlocRowH = 118f, BlocRowGap = 12f;

        internal static Box BlocRow(int i)
        {
            float y = BlocRowTop + i * (BlocRowH + BlocRowGap);
            return new Box(BlocRowX1, y, BlocRowX2, y + BlocRowH);
        }

        
        internal const int BlocDots = VoteUiData.CourtSeats;

        
        
        
        
        internal const float CourtSrcW = 783f, CourtSrcH = 458f, CourtSrcR = 60f;

        
        internal static readonly float[] CourtDotCenters = new float[]
        {
            
            94.5f, 228.5f,  242.5f, 228.5f,  390.5f, 228.5f,  538.5f, 228.5f,  686.5f, 228.5f,
            
            94.5f, 372.5f,  242.5f, 372.5f,  390.5f, 372.5f,  538.5f, 372.5f,  686.5f, 372.5f,
            
            390.5f, 84.5f,
        };

        
        internal static int CourtDotCount() { return CourtDotCenters.Length / 2; }

        
        
        
        
        
        internal static string HeaderLegislative { get { return L10n.T("大国民议会", "Grand National Assembly"); } }
        internal static string HeaderCourt { get { return L10n.T("最高法院", "Supreme Court"); } }
        internal static string PartyHintText
        {
            get { return L10n.T("党团（点右侧按钮 → 中间展开贿赂）", "Party groups (click the button on the right -> bribe opens in the middle)"); }
        }
        internal static string BribeButtonText { get { return L10n.T("施 以 恩 惠", "GRANT A FAVOUR"); } }
        
        internal const string FinishText = "Finish";
        internal static string ExpandPlaceholder
        {
            get { return L10n.T("（点击左侧党团右侧按钮 / 「施以恩惠」 → 在此处展开）", "(click a party's right-hand button / \"Grant a Favour\" -> opens here)"); }
        }
        internal static string ExpandHead
        {
            get { return L10n.T("贿赂展开区：三档  1 财富 → +1 ｜ 2 财富 → +2 ｜ 4 财富 → +4", "Bribe area: three tiers  1 wealth -> +1 | 2 wealth -> +2 | 4 wealth -> +4"); }
        }
        internal static string ExpandFoot
        {
            get { return L10n.T("每案每集团限一次 · 付过的显示「已付 N 财富」", "Once per group per bill · paid ones show \"Paid N wealth\""); }
        }
        internal static string AttitudeRowTail { get { return L10n.T("对这一总统令", "on this decree"); } }
        internal static string CourtCaption { get { return L10n.T("11 席 · 合宪门槛 6", "11 seats · Constitution threshold 6"); } }
        internal static string WeightHead { get { return L10n.T("权重 ", "Weight "); } }
        internal static string SeatHead { get { return L10n.T("席位 ", "Seats "); } }

        
        internal static string UnknownBadge { get { return L10n.T("【未定】", "[Undecided]"); } }

        
        internal static readonly string[,] PartyCodesNames = new string[,]
        {
            { "USP",  "统一索德兰党" },
            { "PFJP", "人民自由与正义党" },
            { "NFP",  "民族阵线党" },
            { "IND",  "独立议员" },
        };

        


        internal static readonly string[] PartyNamesEn = new string[]
        {
            "United Sordland Party",
            "People's Freedom and Justice Party",
            "National Front Party",
            "Independents",
        };

        









        internal static readonly string[] CellDisplayNamesZh = new string[]
        {
            "统一索德兰党 · 保守派",     
            "统一索德兰党 · 中间派",     
            "统一索德兰党 · 无所属",     
            "统一索德兰党 · 改革派",     
            "民族阵线党 · 建制派",       
            "民族阵线党 · 强硬派",       
            "人民自由与正义党 · 亲商派", 
            "人民自由与正义党 · 自由派", 
            "人民自由与正义党 · 温和派", 
            "人民自由与正义党 · 进步派", 
            "独立议员",                  
        };

        



        internal static readonly string[] CellDisplayNamesEn = new string[]
        {
            "USP · Conservatives",     
            "USP · Centrists",         
            "USP · Unaffiliated",      
            "USP · Reformists",        
            "NFP · Establishment",     
            "NFP · Hardliners",        
            "PFJP · Pro-Business",     
            "PFJP · Liberals",         
            "PFJP · Moderates",        
            "PFJP · Progressives",     
            "Independents",            
        };

        
        internal static string[] CellDisplayNames
        {
            get { return L10n.Lang == "en" ? CellDisplayNamesEn : CellDisplayNamesZh; }
        }

        
        internal static int PartyIndex(string code)
        {
            for (int i = 0; i < PartyRowCount; i++)
                if (string.Equals(PartyCodesNames[i, 0], code, StringComparison.Ordinal)) return i;
            return -1;
        }

        
        internal static string PartyName(string code)
        {
            int i = PartyIndex(code);
            if (i < 0) return code;
            return L10n.T(PartyCodesNames[i, 1] ?? "",
                (i < PartyNamesEn.Length) ? PartyNamesEn[i] : "");
        }

        






        internal static string CellPartyPrefix(string group)
        {
            int i = PartyIndex(group);
            if (i < 0) return group ?? "";
            return L10n.T(PartyCodesNames[i, 1] ?? "",
                (i < CellPartyPrefixEn.Length) ? (CellPartyPrefixEn[i] ?? "") : "");
        }

        

        internal static readonly string[] CellPartyPrefixEn = new string[]
        {
            "USP", "PFJP", "NFP", "Independents",
        };

        
        internal static int PartyWeight(string code)
        {
            if (string.IsNullOrEmpty(code)) return 0;
            int s = 0;
            for (int i = 0; i < VoteUiData.Cells.Length; i++)
                if (string.Equals(VoteUiData.Cells[i].Group, code, StringComparison.Ordinal))
                    s += VoteUiData.Cells[i].Weight;
            return s;
        }

        
        internal static string PartyRowTitle(string code) { return PartyName(code); }
        
        internal static string PartyRowSub(string code)
        {
            return WeightHead + PartyWeight(code).ToString(CultureInfo.InvariantCulture);
        }

        
        internal static string CellName(int cellIndex)
        {
            if (cellIndex < 0 || cellIndex >= CellDisplayNames.Length) return "";
            return CellDisplayNames[cellIndex];
        }

        


        internal static string AttitudeRowLeft(int cellIndex)
        {
            
            return CellName(cellIndex);
        }

        




        internal static void SplitRowName(int cellIndex, out string head, out string tail)
        {
            string full = AttitudeRowLeft(cellIndex);
            int dot = full.IndexOf(" · ", StringComparison.Ordinal);
            if (dot < 0) { head = full; tail = ""; return; }
            head = full.Substring(0, dot);
            tail = full.Substring(dot + 3);
        }

        


        internal static string AttitudeBadge(int? attitude)
        {
            return attitude.HasValue ? VoteModelPlan.AttitudeBadge(attitude.Value) : UnknownBadge;
        }

        
        internal static string BlocTitle(int bloc4)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Count) return "";
            return VoteModelPlan.CourtBloc4Names[bloc4];
        }

        
        internal static string BlocSeatText(int bloc4)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Count) return "";
            return SeatHead + VoteModelPlan.CourtBloc4Seats[bloc4].ToString(CultureInfo.InvariantCulture);
        }

        




        internal static string BlocAttitudeText(int bloc4, int? attitude, int? yes)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Count) return "";
            
            
            return (attitude.HasValue ? VoteModelPlan.CourtAttitudeBadge(attitude.Value) : UnknownBadge)
                + L10n.T(" · 合宪 ", " · Constitutional ")
                + (yes.HasValue ? yes.Value.ToString(CultureInfo.InvariantCulture) : "?")
                + L10n.T(" 票", " votes");
        }

        





        internal static string BlocVoteText(int bloc4, int? yes)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Count) return "";
            return (yes.HasValue ? yes.Value.ToString(CultureInfo.InvariantCulture) : "?") + L10n.T(" 票", " votes");
        }

        
        internal static int BlocDotsFilled(int bloc4)
        {
            if (bloc4 < 0 || bloc4 >= VoteModelPlan.CourtBloc4Count) return 0;
            return VoteModelPlan.CourtBloc4Seats[bloc4];
        }

        
        
        
        internal static string SealLegislativeText { get { return L10n.T("议会的意见毫无意义", "ASSEMBLY MOOT"); } }
        internal static string SealCourtText { get { return L10n.T("司法机构已经噤声", "COURT GAGGED"); } }

        
        internal struct SealModel
        {
            internal bool SealLegislative;
            internal bool SealCourt;
            internal string Label;      
        }

        internal static SealModel PlanSeal(bool stronger, bool defaultLaw, bool weaker)
        {
            
            bool strong = stronger;
            bool mid = !strong && defaultLaw;
            bool weak = !strong && !mid && weaker;
            return new SealModel
            {
                SealLegislative = strong || mid,
                SealCourt = strong,
                Label = strong ? "强" : (mid ? "中" : (weak ? "弱" : "未定")),
            };
        }

        
        
        
        
        internal struct Rgb
        {
            internal float R, G, B;
            internal Rgb(float r, float g, float b) { R = r; G = g; B = b; }
        }

        
        internal static readonly Rgb BgDark = new Rgb(8f / 255f, 19f / 255f, 23f / 255f);
        
        internal static readonly Rgb Panel = new Rgb(10f / 255f, 25f / 255f, 28f / 255f);
        
        internal static readonly Rgb Line = new Rgb(112f / 255f, 176f / 255f, 176f / 255f);
        
        internal static readonly Rgb LineDim = new Rgb(56f / 255f, 96f / 255f, 96f / 255f);
        
        internal static readonly Rgb Text = new Rgb(238f / 255f, 238f / 255f, 232f / 255f);
        internal static readonly Rgb TextDim = new Rgb(140f / 255f, 160f / 255f, 158f / 255f);
        
        internal static readonly Rgb Gold = new Rgb(208f / 255f, 208f / 255f, 80f / 255f);
        
        internal static readonly Rgb GoldDim = new Rgb(128f / 255f, 128f / 255f, 52f / 255f);
        
        internal static readonly Rgb Green = new Rgb(110f / 255f, 205f / 255f, 160f / 255f);
        
        internal static readonly Rgb Red = new Rgb(232f / 255f, 120f / 255f, 112f / 255f);
        















        internal static Rgb ToneColor(int tone)
        {
            
            
            
            
            if (tone == 0) return TextDim;
            int mag = tone > 0 ? tone : -tone;                 
            Rgb baseCol = tone > 0 ? Green : Red;
            if (mag <= 4) return TierMix(baseCol, mag - 1);
            return baseCol;
        }

        
        private static Rgb TierMix(Rgb baseCol, int step)
        {
            if (step <= 0) return baseCol;
            float t = step * 0.22f;                            
            if (t > 0.66f) t = 0.66f;
            return new Rgb(
                baseCol.R + (1f - baseCol.R) * t,
                baseCol.G + (1f - baseCol.G) * t,
                baseCol.B + (1f - baseCol.B) * t);
        }
        
        internal static readonly Rgb CellEmpty = new Rgb(26f / 255f, 50f / 255f, 54f / 255f);
        
        internal static readonly Rgb BarTrack = new Rgb(9f / 255f, 21f / 255f, 24f / 255f);
        
        internal static readonly Rgb SealText = new Rgb(255f / 255f, 226f / 255f, 208f / 255f);
        
        internal static readonly Rgb SealBorder = new Rgb(196f / 255f, 62f / 255f, 58f / 255f);
        
        internal static readonly Rgb BandBackdrop = new Rgb(60f / 255f, 30f / 255f, 38f / 255f);
        




        internal static readonly Rgb RowTint = new Rgb(0.30f, 0.98f, 0.96f);
        




        internal static readonly Rgb PanelTint = new Rgb(0.22f, 0.46f, 0.50f);

        
        internal static readonly Rgb[] BlocColors = new Rgb[]
        {
            new Rgb(176f / 255f, 48f / 255f, 38f / 255f),    
            new Rgb(208f / 255f, 150f / 255f, 32f / 255f),   
            new Rgb(96f / 255f, 168f / 255f, 216f / 255f),   
            new Rgb(86f / 255f, 205f / 255f, 152f / 255f),   
        };

        



        
        
        
        
        
        internal static readonly Rgb[] PartyColors = new Rgb[]
        {
            new Rgb(166f / 255f, 62f / 255f, 78f / 255f),    
            new Rgb(72f / 255f, 196f / 255f, 176f / 255f),   
            new Rgb(158f / 255f, 112f / 255f, 210f / 255f),  
            new Rgb(166f / 255f, 170f / 255f, 174f / 255f),  
        };

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();
            if (PartyCodesNames.GetLength(0) != PartyRowCount)
                errs.Add("党团行数=" + PartyCodesNames.GetLength(0) + "（应为 " + PartyRowCount + "）");
            if (CellDisplayNames.Length != VoteUiData.CellCount)
                errs.Add("11 格显示名个数=" + CellDisplayNames.Length + "（应为 " + VoteUiData.CellCount + "）");
            
            
            
            {
                var seenNames = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < CellDisplayNames.Length && i < VoteUiData.Cells.Length; i++)
                {
                    string nm = CellDisplayNames[i] ?? "";
                    if (!seenNames.Add(nm)) errs.Add("格 " + i + " 显示名重复：" + nm);
                    string party = CellPartyPrefix(VoteUiData.Cells[i].Group);
                    bool bare = nm == party;                      
                    if (!bare && nm.IndexOf(party + " · ", StringComparison.Ordinal) != 0)
                        errs.Add("格 " + i + " 显示名 \"" + nm + "\" 没挂在党团官方名 \"" + party + "\" 下面");
                }
            }
            if (CourtDotCount() != VoteUiData.CourtSeats)
                errs.Add("法院圆心数=" + CourtDotCount() + "（应为 " + VoteUiData.CourtSeats + "）");
            if (BlocColors.Length != VoteModelPlan.CourtBloc4Count)
                errs.Add("4 仓色数=" + BlocColors.Length + "（应为 " + VoteModelPlan.CourtBloc4Count + "）");
            if (PartyColors.Length != PartyRowCount)
                errs.Add("党团色数=" + PartyColors.Length + "（应为 " + PartyRowCount + "）");

            
            if (Overlaps(LeftSeatsPanel, new Box(MidX1, 122f, MidX2, 1066f)))
                errs.Add("左栏与中栏重叠");
            if (Overlaps(LeftPartyPanel, new Box(MidX1, 122f, MidX2, 1066f)))
                errs.Add("左栏（党团）与中栏重叠");
            if (Overlaps(new Box(MidX1, 122f, MidX2, 1066f), RightCourtPanel))
                errs.Add("中栏与右栏重叠");
            if (Overlaps(LeftSeatsPanel, LeftPartyPanel)) errs.Add("左栏两块重叠");
            if (Overlaps(RightCourtPanel, RightBlocPanel)) errs.Add("右栏两块重叠");

            
            if (!(ParliamentBar.Y2 <= CourtLabel.Y1)) errs.Add("议会条压住了法院标签");
            if (!(CourtBar.Y2 <= AttitudeRowTop)) errs.Add("法院条压住了态度行");
            if (!(AttitudeRow(3).Y2 <= BribeButton.Y1)) errs.Add("态度行压住了「施以恩惠」");
            if (!(BribeButton.Y2 <= ExpandArea.Y1)) errs.Add("「施以恩惠」压住了展开区");
            if (!(ExpandArea.Y2 <= FinishButton.Y1)) errs.Add("展开区压住了 Finish");
            if (Overlaps(FinishButton, ExpandArea)) errs.Add("Finish 压住了展开区");

            
            for (int i = 0; i < PartyRowCount; i++)
            {
                Box r = PartyRow(i);
                if (r.Y2 > LeftPartyPanel.Y2) errs.Add("第 " + i + " 条党团行掉出左栏面板");
            }
            
            for (int i = 0; i < VoteModelPlan.CourtBloc4Count; i++)
            {
                Box r = BlocRow(i);
                if (r.Y2 > RightBlocPanel.Y2) errs.Add("第 " + i + " 条法院仓行掉出右栏面板");
            }
            
            float midC = (MidX1 + MidX2) * 0.5f;
            float finC = (FinishButton.X1 + FinishButton.X2) * 0.5f;
            if (Math.Abs(midC - finC) > 1f) errs.Add("Finish 没在中栏居中（中 " + midC + " vs Finish " + finC + "）");
            return errs;
        }
    }
}
