using System;
using System.Collections.Generic;
using System.Globalization;

namespace Oikonomia
{
    

































    internal static class VoteArt2Plan
    {
        
        
        
        
        
        internal const string ResCourtHard = "vote_court_hard.png";
        internal const string ResCourtOpp = "vote_court_opp.png";
        internal const string ResCourtMid = "vote_court_mid.png";
        internal const string ResCourtReform = "vote_court_reform.png";
        
        internal const string ResCourtChief = "vote_court_chief.png";
        
        internal const string ResBannerTv = "vote_banner_tv.png";

        
        internal static readonly string[] CourtRes =
        {
            ResCourtHard, ResCourtOpp, ResCourtMid, ResCourtReform,
        };

        
        
        internal const float CourtIconTexSide = 64f;
        
        internal const float ChiefTexSide = 128f;
        
        internal const float TvBannerTexW = 520f, TvBannerTexH = 96f;

        
        
        
        



        internal static string CourtIconRes(int bloc)
        {
            if (bloc < 0 || bloc >= CourtRes.Length) return null;
            return CourtRes[bloc];
        }

        




        internal static bool UseWhiteTint(int bloc)
        {
            return CourtIconRes(bloc) != null;
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        





        internal const bool UseCourtPortraits = true;
        
        internal static string CourtPortraitRes(int bloc)
        {
            if (bloc < 0 || bloc >= CourtBlocCount()) return null;
            return "vote_court_portrait_" + bloc.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".png";
        }
        
        private static int CourtBlocCount() { return CourtRes.Length; }
        
        internal const float CourtPortraitMinSide = 128f;
        




        internal static bool CourtPortraitUsable(bool usePortraits, bool haveSprite, float minSide)
        {
            if (!usePortraits) return false;
            if (!haveSprite) return false;
            float need = CourtPortraitMinSide;
            return minSide >= need;
        }
        



        internal const float CourtPortraitTintR = 0.62f, CourtPortraitTintG = 0.78f, CourtPortraitTintB = 0.82f;
        
        internal const float CourtPortraitVignetteAlpha = 0.55f;
        
        internal const bool CourtPortraitVignetteOn = true;
        
        internal const float CourtPortraitFrameW = 1f;

        



        internal static readonly string[,] CourtIconNameTokens = new string[,]
        {
            { "hard",   "强硬" },   
            { "opp",    "投机" },   
            { "mid",    "中间" },   
            { "reform", "改革" },   
        };

        

        internal static readonly string[] CourtIconWordsEn = new string[]
        {
            "Hardline", "Opportunist", "Centrist", "Reformist",
        };

        
        
        
        
        internal static string ChiefRes() { return ResCourtChief; }

        




        internal const bool ChiefStacksOldRing = false;

        
        
        
        
        internal const int BannerCount = 2;
        



        internal static readonly string[] BannerRes =
        {
            VoteArtPlan.ResBannerAirships, ResBannerTv,
        };

        









        internal static int BannerPick(int openSerial)
        {
            int n = BannerCount;
            if (n <= 0) return -1;
            int s = openSerial < 0 ? 0 : openSerial;
            return s % n;
        }

        
        internal static string BannerResAt(int index)
        {
            if (index < 0 || index >= BannerRes.Length) return null;
            return BannerRes[index];
        }

        



        internal static int BannerOther(int index)
        {
            
            int n = BannerRes.Length;
            if (n < 2 || index < 0 || index >= n) return -1;
            return (index + 1) % n;
        }

        
        internal static float BannerAspect(int index)
        {
            if (index < 0 || index >= BannerCount) return 0f;
            if (index == 1) return TvBannerTexW / TvBannerTexH;
            return VoteArtPlan.BannerTexW / VoteArtPlan.BannerTexH;   
        }

        
        
        
        
        


        internal static string UspTierKey(int cell, int slot)
        {
            if (cell < 0 || cell >= VoteArtPlan.UspTierKeys.Length) return null;
            string[] row = VoteArtPlan.UspTierKeys[cell];
            if (row == null || slot < 0 || slot >= row.Length) return null;
            return row[slot];
        }

        
        
        
        



        internal static string[] AllRes()
        {
            var list = new List<string>();
            for (int i = 0; i < CourtRes.Length; i++) list.Add(CourtRes[i]);
            list.Add(ResCourtChief);
            list.Add(ResBannerTv);
            for (int c = 0; c < VoteArtPlan.UspTierKeys.Length; c++)
                for (int s = 0; s < VoteArtPlan.UspTierKeys[c].Length; s++)
                {
                    string r = VoteArtPlan.UspTierRes(VoteArtPlan.UspTierKeys[c][s]);
                    if (!string.IsNullOrEmpty(r)) list.Add(r);
                }
            return list.ToArray();
        }

        
        
        
        internal static List<string> SelfCheck()
        {
            var errs = new List<string>();

            
            if (CourtRes.Length != VoteModelPlan.CourtBloc4Count)
                errs.Add("法院 4 仓图标数=" + CourtRes.Length + "（应 " + VoteModelPlan.CourtBloc4Count + "）");
            var seenRes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < CourtRes.Length; i++)
            {
                string r = CourtRes[i];
                if (string.IsNullOrEmpty(r)) { errs.Add("法院仓 " + i + " 的图标资源名为空"); continue; }
                if (!r.StartsWith("vote_", StringComparison.Ordinal) || !r.EndsWith(".png", StringComparison.Ordinal))
                    errs.Add("法院仓 " + i + " 资源名 " + r + " 不是 vote_*.png（csproj 的 glob 收不到）");
                if (!seenRes.Add(r)) errs.Add("法院仓图标资源名重复：" + r);
                if (CourtIconRes(i) != r) errs.Add("CourtIconRes(" + i + ") ≠ CourtRes[" + i + "]");
                
                string name = VoteModelPlan.CourtBloc4Names[i] ?? "";
                string token = CourtIconNameTokens[i, 0] ?? "";
                string word = L10n.T(CourtIconNameTokens[i, 1] ?? "",
                    (i >= 0 && i < CourtIconWordsEn.Length) ? CourtIconWordsEn[i] : "");
                if (name.IndexOf(word, StringComparison.Ordinal) < 0)
                    errs.Add("4 仓名[" + i + "]=「" + name + "」里没有「" + word + "」⇒ 名字表与本轮的图标顺序对不上");
                if (r.IndexOf(token, StringComparison.OrdinalIgnoreCase) < 0)
                    errs.Add("4 仓图标[" + i + "]=" + r + " 里没有 token「" + token + "」⇒ 图标顺序与仓名对不上");
            }
            if (CourtIconRes(-1) != null) errs.Add("CourtIconRes(-1) 应为 null");
            if (CourtIconRes(CourtRes.Length) != null) errs.Add("CourtIconRes(" + CourtRes.Length + ") 应为 null");

            
            for (int i = 0; i < CourtRes.Length; i++)
                if (!UseWhiteTint(i)) errs.Add("法院仓 " + i + " 应判为自带色（浅金实色 ⇒ Image.color 走白，不 CGold 染）");
            if (UseWhiteTint(-1)) errs.Add("UseWhiteTint(-1) 应为 false");
            if (UseWhiteTint(CourtRes.Length)) errs.Add("UseWhiteTint(" + CourtRes.Length + ") 应为 false");

            
            if (ChiefRes() != ResCourtChief) errs.Add("ChiefRes() ≠ " + ResCourtChief);
            if (ResCourtChief.IndexOf("chief", StringComparison.OrdinalIgnoreCase) < 0)
                errs.Add("首席徽记资源名 " + ResCourtChief + " 里没有 chief");
            float chiefSide = ChiefTexSide;
            if (chiefSide < 64f) errs.Add("首席徽记贴图边长 " + Num(chiefSide) + " 太小（< 64）");
            
            float ringStack = ChiefStacksOldRing ? 1f : 0f;
            if (ringStack > 0.5f)
                errs.Add("ChiefStacksOldRing 应为 false：新徽记自带环，再叠一圈 vote_ring_round 就是两层环");

            
            int bn = BannerCount;
            if (bn != 2) errs.Add("横幅池张数=" + bn + "（应 2：飞艇 + 电视台演播室）");
            if (BannerRes.Length != bn) errs.Add("BannerRes 长度 " + BannerRes.Length + " ≠ BannerCount " + bn);
            var seenB = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < BannerRes.Length; i++)
            {
                string r = BannerRes[i];
                if (string.IsNullOrEmpty(r)) { errs.Add("横幅池第 " + i + " 张资源名为空"); continue; }
                if (!r.StartsWith("vote_", StringComparison.Ordinal) || !r.EndsWith(".png", StringComparison.Ordinal))
                    errs.Add("横幅池第 " + i + " 张资源名 " + r + " 不是 vote_*.png");
                if (!seenB.Add(r)) errs.Add("横幅池里资源名重复：" + r);
                if (BannerResAt(i) != r) errs.Add("BannerResAt(" + i + ") ≠ BannerRes[" + i + "]");
            }
            if (BannerRes[0] != VoteArtPlan.ResBannerAirships)
                errs.Add("横幅池第 0 张应是 2.17.65 的飞艇（" + VoteArtPlan.ResBannerAirships + "），实测 " + BannerRes[0]);
            if (BannerResAt(-1) != null) errs.Add("BannerResAt(-1) 应为 null");
            if (BannerResAt(bn) != null) errs.Add("BannerResAt(" + bn + ") 应为 null");
            if (BannerOther(0) != 1 || BannerOther(1) != 0)
                errs.Add("BannerOther(0/1) 应为 1/0（两张互为兜底）");
            if (BannerOther(-1) != -1 || BannerOther(bn) != -1)
                errs.Add("BannerOther 越界应返回 -1");
            
            int[] wantPick = { 0, 1, 0, 1, 0 };
            for (int i = 0; i < wantPick.Length; i++)
                if (BannerPick(i) != wantPick[i])
                    errs.Add("BannerPick(" + i + ")=" + BannerPick(i) + "（应 " + wantPick[i] + "）");
            if (BannerPick(-3) < 0) errs.Add("BannerPick(-3) 应为非负（负数当 0）");
            
            float a0 = BannerAspect(0), a1 = BannerAspect(1);
            if (Math.Abs(a0 - a1) > 0.001f)
                errs.Add("横幅池两张长宽比不同（" + Num(a0) + " vs " + Num(a1)
                    + "）⇒ 同一个盒子会拉变形");
            if (BannerAspect(-1) != 0f || BannerAspect(bn) != 0f)
                errs.Add("BannerAspect 越界应为 0");
            
            if (Math.Abs(TvBannerTexW / TvBannerTexH - VoteArtPlan.BannerTexW / VoteArtPlan.BannerTexH) > 0.001f)
                errs.Add("电视台横幅 " + Num(TvBannerTexW) + "×" + Num(TvBannerTexH)
                    + " 与 2.17.65 的横幅盒（" + Num(VoteArtPlan.BannerTexW) + "×" + Num(VoteArtPlan.BannerTexH)
                    + "）长宽比不一致 ⇒ 同一个盒子会拉变形");

            
            if (VoteArtPlan.UspTierKeys.Length != 3)
                errs.Add("USP tier 键表行数=" + VoteArtPlan.UspTierKeys.Length + "（应 3 = USP-C/M/U）");
            var seenKey = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seenTierRes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int[] tiers = VotePanelPlan.BribeTiers;
            for (int c = 0; c < VoteArtPlan.UspTierKeys.Length; c++)
            {
                string[] row = VoteArtPlan.UspTierKeys[c];
                if (row == null || row.Length != VoteArtPlan.SlotCount)
                {
                    errs.Add("USP tier 键表第 " + c + " 行不是 " + VoteArtPlan.SlotCount + " 档");
                    continue;
                }
                for (int s = 0; s < row.Length; s++)
                {
                    string k = row[s];
                    if (string.IsNullOrEmpty(k)) { errs.Add("USP tier 键[" + c + "," + s + "] 为空"); continue; }
                    if (!seenKey.Add(k)) errs.Add("USP tier 键重复：" + k);
                    if (UspTierKey(c, s) != k) errs.Add("UspTierKey(" + c + "," + s + ") ≠ 表里的 " + k);
                    if (!VoteArtPlan.IsSelfColored(k))
                        errs.Add("USP tier 键 " + k + " 应判为自带色（浅金实色 ⇒ Image.color 走白）");
                    if (VoteArtPlan.IconKey(c, tiers[s]) != k)
                        errs.Add("IconKey(格 " + c + " · 档 " + tiers[s] + ")="
                            + (VoteArtPlan.IconKey(c, tiers[s]) ?? "null") + "（应 " + k + "）");
                    string r = VoteArtPlan.UspTierRes(k);
                    if (string.IsNullOrEmpty(r)) { errs.Add("USP tier 键 " + k + " 派生不出资源名"); continue; }
                    if (!r.StartsWith("vote_tier_usp_", StringComparison.Ordinal) || !r.EndsWith(".png", StringComparison.Ordinal))
                        errs.Add("USP tier 资源名 " + r + " 不是 vote_tier_usp_*.png");
                    if (!seenTierRes.Add(r)) errs.Add("USP tier 资源名重复：" + r);
                }
            }
            if (seenKey.Count != 9) errs.Add("USP tier 键数=" + seenKey.Count + "（应 9）");
            if (UspTierKey(-1, 0) != null || UspTierKey(3, 0) != null || UspTierKey(0, 9) != null)
                errs.Add("UspTierKey 越界应返回 null");
            if (VoteArtPlan.UspTierRes(null) != null || VoteArtPlan.UspTierRes("person") != null)
                errs.Add("UspTierRes 只该认 9 个 usp_* 键（null / person 应返回 null）");

            
            string[] all = AllRes();
            if (all.Length != 15) errs.Add("本轮资源名合计=" + all.Length + "（应 15）");
            var seenAll = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < all.Length; i++)
            {
                if (string.IsNullOrEmpty(all[i])) { errs.Add("AllRes[" + i + "] 为空"); continue; }
                if (!seenAll.Add(all[i])) errs.Add("AllRes 里有重复：" + all[i]);
            }
            
            string[] old5 =
            {
                VoteArtPlan.ResIconMedal, VoteArtPlan.ResIconMic, VoteArtPlan.ResIconSafe,
                VoteArtPlan.ResBannerAirships, VoteArtPlan.ResTexFabric,
            };
            for (int i = 0; i < all.Length; i++)
                for (int k = 0; k < old5.Length; k++)
                    if (string.Equals(all[i], old5[k], StringComparison.OrdinalIgnoreCase))
                        errs.Add("本轮资源名 " + all[i] + " 与 2.17.65 的常量撞名（会顶掉上一轮那张图）");

            
            
            
            
            
            
            {
                
                var seenPor = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < CourtRes.Length; i++)
                {
                    string r = CourtPortraitRes(i);
                    if (string.IsNullOrEmpty(r)) { errs.Add("立绘资源名 " + i + " 为空"); continue; }
                    if (r != "vote_court_portrait_" + i + ".png")
                        errs.Add("立绘资源名 " + i + "=「" + r + "」（应 vote_court_portrait_" + i + ".png）");
                    if (!r.StartsWith("vote_", StringComparison.Ordinal) || !r.EndsWith(".png", StringComparison.Ordinal))
                        errs.Add("立绘资源名 " + r + " 不是 vote_*.png（csproj 的 glob 收不到）");
                    if (!seenPor.Add(r)) errs.Add("立绘资源名重复：" + r);
                    if (string.Equals(r, CourtIconRes(i), StringComparison.OrdinalIgnoreCase))
                        errs.Add("立绘资源名 " + r + " 与 4 仓符号同名（回退就变成同一张图）");
                }
                if (CourtPortraitRes(-1) != null) errs.Add("CourtPortraitRes(-1) 应为 null");
                if (CourtPortraitRes(CourtRes.Length) != null)
                    errs.Add("CourtPortraitRes(" + CourtRes.Length + ") 应为 null");
                
                bool usePor = UseCourtPortraits;
                if (!usePor) errs.Add("UseCourtPortraits 现在应为 true（2.17.70 起：运行时立绘 + 4 张嵌入原版都在仓）");
                
                float need = CourtPortraitMinSide;
                if (!(need >= 64f)) errs.Add("立绘最短边门槛 " + Num(need) + " < 64（太小，糊图也会被当成可用）");
                if (CourtPortraitUsable(false, true, 512f))
                    errs.Add("开关关着时 CourtPortraitUsable 应为 false（应走符号）");
                if (CourtPortraitUsable(true, false, 512f))
                    errs.Add("没有立绘时 CourtPortraitUsable 应为 false（应走符号）");
                if (CourtPortraitUsable(true, true, need - 1f))
                    errs.Add("立绘短边 " + Num(need - 1f) + " < 门槛 " + Num(need) + " 时应为 false（防「糊成一团」）");
                if (!CourtPortraitUsable(true, true, need))
                    errs.Add("立绘短边 = 门槛 " + Num(need) + " 时应为 true");
                if (!CourtPortraitUsable(true, true, 512f))
                    errs.Add("立绘充足时 CourtPortraitUsable 应为 true");
                
                float tr = CourtPortraitTintR, tg = CourtPortraitTintG, tb = CourtPortraitTintB;
                if (tr > 1f || tg > 1f || tb > 1f)
                    errs.Add("冷青暗调乘子超过 1（" + Num(tr) + "," + Num(tg) + "," + Num(tb) + "）⇒ 会提亮而不是压高光");
                if (!(tg > tr && tb > tr))
                    errs.Add("冷青暗调不是冷调（R=" + Num(tr) + " G=" + Num(tg) + " B=" + Num(tb)
                        + "，应 G、B 都高于 R）");
                if (Math.Max(tr, Math.Max(tg, tb)) >= 1f)
                    errs.Add("冷青暗调的峰值 = 1 ⇒ 没压高光");
                
                float va = CourtPortraitVignetteAlpha;
                if (!(va > 0.05f && va < 0.95f))
                    errs.Add("暗角 α=" + Num(va) + " 不在 (0.05, 0.95) 内");
                float fw = CourtPortraitFrameW;
                if (Math.Abs(fw - 1f) > 0.01f)
                    errs.Add("肖像层细金边框 " + Num(fw) + " px（人类要 **1px**）");
            }

            return errs;
        }

        private static string Num(float v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
