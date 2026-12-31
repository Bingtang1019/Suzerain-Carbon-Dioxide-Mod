using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;

namespace Oikonomia
{
    



















    internal static class VoteArt
    {
        private static ManualLogSource _log;

        







        private static readonly VoteArtCache<Sprite> _cache =
            new VoteArtCache<Sprite>(s => s != null);

        




        private static readonly List<UnityEngine.Object> _keep = new List<UnityEngine.Object>();

        internal const string ResAssembly = "vote_assembly.png";
        internal const string ResEmblem = "vote_emblem.png";
        internal const string ResMoney = "vote_money.png";
        internal const string ResCourtDot = "vote_court_dot.png";
        internal const string ResSealTape = "vote_seal_tape.png";
        internal const string ResSealDanger = "vote_seal_danger.png";
        
        internal const string ResPartyUsp = "vote_party_usp.png";
        internal const string ResPartyPfjp = "vote_party_pfjp.png";
        internal const string ResPartyNfp = "vote_party_nfp.png";
        internal const string ResPartyInd = "vote_party_ind.png";
        
        
        internal const string ResCrest = "vote_crest.png";   
        internal const string ResBand = "vote_band.png";     
        
        
        
        
        
        
        internal const string ResIconPerson = "vote_icon_person.png";
        internal const string ResIconDeal = "vote_icon_deal.png";
        internal const string ResIconCash = "vote_icon_cash.png";
        
        
        internal const string ResWmPerson = "vote_wm_person.png";
        internal const string ResWmDeal = "vote_wm_deal.png";
        internal const string ResWmCash = "vote_wm_cash.png";
        internal const string ResGrain = "vote_grain.png";
        
        
        
        
        
        
        
        internal const string ResRingRect = VoteHoverPlan.ResRingRect;
        internal const string ResRingRound = VoteHoverPlan.ResRingRound;
        internal const string ResTooltip = VoteHoverPlan.ResTooltip;
        
        
        internal const string ResFlag = VoteFlagPlan.ResFlag;
        
        
        
        
        
        
        
        internal const string ResIconMedal = VoteArtPlan.ResIconMedal;
        internal const string ResIconMic = VoteArtPlan.ResIconMic;
        internal const string ResIconSafe = VoteArtPlan.ResIconSafe;
        internal const string ResBannerAirships = VoteArtPlan.ResBannerAirships;
        internal const string ResTexFabric = VoteArtPlan.ResTexFabric;
        
        
        
        
        internal const string ResBlocUspC = VoteBlocArtPlan.ResUspC;
        internal const string ResBlocUspM = VoteBlocArtPlan.ResUspM;
        internal const string ResBlocUspU = VoteBlocArtPlan.ResUspU;
        internal const string ResBlocUspR = VoteBlocArtPlan.ResUspR;
        internal const string ResBlocNfpC = VoteBlocArtPlan.ResNfpC;
        internal const string ResBlocNfpR = VoteBlocArtPlan.ResNfpR;
        internal const string ResBlocPfjpC = VoteBlocArtPlan.ResPfjpC;
        internal const string ResBlocPfjpM = VoteBlocArtPlan.ResPfjpM;
        internal const string ResBlocPfjpU = VoteBlocArtPlan.ResPfjpU;
        internal const string ResBlocPfjpR = VoteBlocArtPlan.ResPfjpR;
        internal const string ResBlocInd = VoteBlocArtPlan.ResInd;
        
        
        
        
        
        
        
        
        
        internal const string ResCourtHard = VoteArt2Plan.ResCourtHard;
        internal const string ResCourtOpp = VoteArt2Plan.ResCourtOpp;
        internal const string ResCourtMid = VoteArt2Plan.ResCourtMid;
        internal const string ResCourtReform = VoteArt2Plan.ResCourtReform;
        internal const string ResCourtChief = VoteArt2Plan.ResCourtChief;
        internal const string ResBannerTv = VoteArt2Plan.ResBannerTv;

        internal static void Install(ManualLogSource log)
        {
            _log = log;
            _cache.Reset();
            try { _keep.Clear(); } catch { }
        }

        internal static Sprite Assembly() { return Get(ResAssembly); }
        internal static Sprite Emblem() { return Get(ResEmblem); }
        internal static Sprite Money() { return Get(ResMoney); }
        internal static Sprite CourtDot() { return Get(ResCourtDot); }
        internal static Sprite SealTape() { return Get(ResSealTape); }
        internal static Sprite SealDanger() { return Get(ResSealDanger); }

        






        internal static Sprite AmendIcon() { return Get(VoteArtPlan.ResIconAmend); }
        



        internal static Sprite DealIcon() { return Get(VoteArtPlan.ResIconDeal); }

        
        internal static Sprite PartyLogo(string code)
        {
            switch (code)
            {
                case "USP": return Get(ResPartyUsp);
                case "PFJP": return Get(ResPartyPfjp);
                case "NFP": return Get(ResPartyNfp);
                case "IND": return Get(ResPartyInd);
                default: return null;
            }
        }

        





        internal static Sprite Crest() { return Get(ResCrest); }

        



        internal static Sprite Band() { return Get(ResBand); }

        







        internal static Sprite BlocIcon(int cellIndex)
        {
            string res = VoteBlocArtPlan.BlocRes(cellIndex);
            if (string.IsNullOrEmpty(res)) return null;
            return Get(res);
        }

        






        internal static Sprite CourtIcon(int bloc)
        {
            string res = VoteArt2Plan.CourtIconRes(bloc);
            if (string.IsNullOrEmpty(res)) return null;
            return Get(res);
        }

        





        internal static Sprite CourtChief() { return Get(VoteArt2Plan.ChiefRes()); }

        
        
        
        






        internal static Sprite CourtPortrait(int bloc)
        {
            string res = VoteArt2Plan.CourtPortraitRes(bloc);
            if (string.IsNullOrEmpty(res)) return null;
            return Get(res);
        }

        







        internal static Sprite Vignette()
        {
            ArtCacheEvent ev;
            Sprite sp = _cache.Get(ResVignette, BuildVignette, out ev);
            return sp;
        }
        private const string ResVignette = "__procedural_vignette";
        
        private const int VignetteSide = 32;

        private static Sprite BuildVignette()
        {
            try
            {
                int n = VignetteSide;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
                float maxA = VoteArt2Plan.CourtPortraitVignetteAlpha;
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                {
                    for (int x = 0; x < n; x++)
                    {
                        
                        float dx = (x + 0.5f) / n * 2f - 1f;
                        float dy = (y + 0.5f) / n * 2f - 1f;
                        float r = (float)Math.Sqrt(dx * dx + dy * dy) / 1.41421356f;
                        if (r > 1f) r = 1f;
                        float a = maxA * r * r;          
                        px[y * n + x] = new Color32(0, 0, 0, (byte)Math.Round(a * 255f));
                    }
                }
                tex.SetPixels32(px);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.Apply(false, false);
                Sprite sp = CreateSprite(tex, Vector4.zero, true);
                KeepAlive(tex);
                KeepAlive(sp);
                _log?.LogInfo("[OI][votepanel][art] 暗角（程序化径向渐变）已建｜" + n + "x" + n
                    + " 最大α=" + maxA.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
                return sp;
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][votepanel][art] 暗角生成失败（面板照旧，无暗角）："
                    + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        




        internal static Sprite TierCardGradient()
        {
            ArtCacheEvent ev;
            return _cache.Get(ResCardGradient, BuildCardGradient, out ev);
        }
        private const string ResCardGradient = "__procedural_tier_card_gradient";
        private const int CardGradientW = 2, CardGradientH = 64;

        private static Sprite BuildCardGradient()
        {
            try
            {
                int w = CardGradientW, h = CardGradientH;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                var px = new Color32[w * h];
                VotePanelV2Plan.Rgb top = VoteVisualPolish.TierCardGradTop;
                VotePanelV2Plan.Rgb bot = VoteVisualPolish.TierCardGradBottom;
                float ta = VoteVisualPolish.TierCardGradTopAlpha;
                float ba = VoteVisualPolish.TierCardGradBottomAlpha;
                for (int y = 0; y < h; y++)
                {
                    
                    float t = (y + 0.5f) / h;
                    float r = bot.R + (top.R - bot.R) * t;
                    float g = bot.G + (top.G - bot.G) * t;
                    float b = bot.B + (top.B - bot.B) * t;
                    float a = ba + (ta - ba) * t;
                    var c = new Color32(
                        (byte)Math.Round(r * 255f), (byte)Math.Round(g * 255f),
                        (byte)Math.Round(b * 255f), (byte)Math.Round(a * 255f));
                    for (int x = 0; x < w; x++) px[y * w + x] = c;
                }
                tex.SetPixels32(px);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.Apply(false, false);
                Sprite sp = CreateSprite(tex, Vector4.zero, true);
                KeepAlive(tex);
                KeepAlive(sp);
                _log?.LogInfo("[OI][votepanel][art] 卡面渐变已建｜" + w + "x" + h
                    + " 顶部α=" + Num3(ta) + " 底部α=" + Num3(ba));
                return sp;
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][votepanel][art] 卡面渐变生成失败（卡面照旧，无渐变）："
                    + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        





        internal static Sprite CardGrain()
        {
            return Get(ResGrain, Vector4.zero, true, true);
        }

        







        internal static Sprite CardWatermark(int tier)
        {
            string res;
            switch (tier)
            {
                case 1: res = ResWmPerson; break;
                case 2: res = ResWmDeal; break;
                case 4: res = ResWmCash; break;
                default: return null;
            }
            ArtCacheEvent ev;
            return _cache.Get(res + "__card_crop", () => BuildCardWatermark(res), out ev);
        }

        private static Sprite BuildCardWatermark(string resName)
        {
            try
            {
                string hit; int byteCount;
                Texture2D tex = LoadEmbeddedTexture(resName, out hit, out byteCount);
                if (tex == null) return null;
                float rx, ry, rw, rh;
                VotePanelSelfPlan.TierCardWatermarkCrop(tex.width, tex.height,
                    out rx, out ry, out rw, out rh);
                
                
                Sprite sp = Sprite.Create(tex, new Rect(rx, ry, rw, rh), new Vector2(0.5f, 0.5f),
                    100f, 0u, SpriteMeshType.FullRect, Vector4.zero, false);
                KeepAlive(tex);
                KeepAlive(sp);
                _log?.LogInfo("[OI][votepanel][art] 卡面水印（裁切）已建｜源 " + tex.width + "x" + tex.height
                    + " ← " + hit + "｜裁出 " + Num3(rw) + "x" + Num3(rh)
                    + " @(" + Num3(rx) + "," + Num3(ry) + ")（铺满卡宽 · 垂直居中）");
                return sp;
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][votepanel][art] 卡面水印裁切失败（卡面照旧，无水印）："
                    + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        
        internal static int LoadedCount() { return _cache.Count; }

        
        internal static int MissingCount() { return _cache.MissingCount; }

        







        internal static Sprite TierIcon(int tier)
        {
            return TierIconByKey(VotePanelSelfPlan.TierIconKey(tier));
        }

        






        internal static Sprite TierIcon(int cellIndex, int tier)
        {
            return TierIconByKey(VoteArtPlan.IconKey(cellIndex, tier));
        }

        


        internal static Sprite TierIconByKey(string key)
        {
            switch (key)
            {
                case "person": return Get(ResIconPerson);
                case "deal": return Get(ResIconDeal);
                case "cash": return Get(ResIconCash);
                case "medal": return Get(ResIconMedal);
                case "mic": return Get(ResIconMic);
                case "safe": return Get(ResIconSafe);
                default:
                    {
                        
                        
                        
                        string tier = VoteArtPlan.TierRes(key);
                        if (!string.IsNullOrEmpty(tier)) return Get(tier);
                        return null;
                    }
            }
        }

        







        internal static Sprite Banner() { return Get(ResBannerAirships); }

        




        internal static Sprite Banner(int index)
        {
            string res = VoteArt2Plan.BannerResAt(index);
            if (string.IsNullOrEmpty(res)) return null;
            return Get(res);
        }

        






        internal static Sprite Fabric() { return Get(ResTexFabric, Vector4.zero, true, true); }

        



        internal static Sprite RingRect() { return Get(ResRingRect, new Vector4(16f, 16f, 16f, 16f)); }

        



        internal static Sprite RingRound() { return Get(ResRingRound); }

        



        internal static Sprite TooltipBg() { return Get(ResTooltip, new Vector4(16f, 16f, 16f, 16f)); }

        



        internal static Sprite Flag() { return Get(ResFlag); }

        
        
        
        
        
        
        internal const string ResSceneAssembly = "vote_scene_assembly.png";

        



        internal static Sprite SceneAssembly() { return Get(ResSceneAssembly); }

        









        internal static Sprite SceneBand()
        {
            ArtCacheEvent ev;
            Sprite sp = _cache.Get(ResSceneBandKey, BuildSceneBand, out ev);
            return sp;
        }
        private const string ResSceneBandKey = "__procedural_scene_band";

        private static Sprite BuildSceneBand()
        {
            try
            {
                string hit; int bytes;
                Texture2D tex = LoadEmbeddedTexture(ResSceneAssembly, out hit, out bytes);
                if (tex == null) return null;
                float rx, ry, rw, rh;
                VoteSceneBandPlan.CropRect(tex.width, tex.height, out rx, out ry, out rw, out rh);
                
                
                
                Sprite sp = Sprite.Create(tex, new Rect(rx, ry, rw, rh), new Vector2(0.5f, 0.5f),
                    100f, 0u, SpriteMeshType.FullRect, Vector4.zero, false);
                KeepAlive(tex);
                KeepAlive(sp);
                _log?.LogInfo("[OI][votepanel][art] 底栏场景图（cover-crop）已建｜源 " + tex.width + "x" + tex.height
                    + " ← " + hit + "｜裁出 " + Num3(rw) + "x" + Num3(rh) + " @(" + Num3(rx) + "," + Num3(ry) + ")"
                    + "（水平满宽 · 垂直居中 · 比例 = 底栏 " + Num3(rw / rh) + "）");
                return sp;
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][votepanel][art] 底栏场景图裁切失败（退回整张 contain）："
                    + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        private static Sprite Get(string resName) { return Get(resName, Vector4.zero); }

        private static Sprite Get(string resName, Vector4 border)
        {
            return Get(resName, border, false, false);
        }

        

        private static Sprite Get(string resName, Vector4 border, bool fullRect, bool repeat)
        {
            
            
            ArtCacheEvent ev;
            Sprite sp = _cache.Get(resName, () => Build(resName, border, fullRect, repeat), out ev);
            if (_cache.LastSweepDropped > 0)
                _log?.LogInfo("[OI][votepanel][art] 换场景/读档 ⇒ 缓存贴图已被 Unity 销毁："
                    + _cache.LastSweepDropped + " 张整表作废（顺带放行 " + _cache.LastSweepMissingCleared
                    + " 条失败记录）· 第 " + _cache.Generation + " 次换表");
            else if (ev == ArtCacheEvent.StaleRebuild)
                _log?.LogInfo("[OI][votepanel][art] 缓存贴图已失效（Unity 已销毁）⇒ 丢弃重建｜" + resName);
            return sp;
        }

        private static Sprite Build(string resName) { return Build(resName, Vector4.zero); }

        private static Sprite Build(string resName, Vector4 border)
        {
            return Build(resName, border, false, false);
        }

        private static Sprite Build(string resName, Vector4 border, bool fullRect, bool repeat)
        {
            try
            {
                string hit; int byteCount;
                Texture2D tex = LoadEmbeddedTexture(resName, out hit, out byteCount);
                if (tex == null) return null;
                
                
                if (repeat) tex.wrapMode = TextureWrapMode.Repeat;
                Sprite sp = CreateSprite(tex, border, fullRect);
                
                
                KeepAlive(tex);
                KeepAlive(sp);
                _log?.LogInfo("[OI][votepanel][art] 贴图已建｜" + resName + " ← " + hit
                    + " " + tex.width + "x" + tex.height + " bytes=" + byteCount
                    + (border != Vector4.zero ? " border=" + Num(border) : ""));
                return sp;
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][votepanel][art] 构建失败 " + resName + "：" + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        





        private static Texture2D LoadEmbeddedTexture(string resName, out string hit, out int byteCount)
        {
            hit = null;
            byteCount = 0;
            var asm = typeof(VoteArt).Assembly;
            Stream st = null;
            foreach (var n in asm.GetManifestResourceNames())
            {
                if (n.EndsWith(resName, StringComparison.OrdinalIgnoreCase)) { st = asm.GetManifestResourceStream(n); hit = n; break; }
            }
            if (st == null)
            {
                _log?.LogWarning("[OI][votepanel][art] 内嵌贴图缺失：" + resName);
                return null;
            }
            byte[] bytes;
            using (var ms = new MemoryStream()) { st.CopyTo(ms); bytes = ms.ToArray(); }
            byteCount = bytes.Length;

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(tex, bytes))
            {
                _log?.LogWarning("[OI][votepanel][art] LoadImage 失败：" + resName);
                return null;
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        





        private static Sprite CreateSprite(Texture2D tex, Vector4 border)
        {
            return CreateSprite(tex, border, false);
        }

        



        private static Sprite CreateSprite(Texture2D tex, Vector4 border, bool fullRect)
        {
            if (border == Vector4.zero && !fullRect)
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            try
            {
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f),
                    100f, 0u, SpriteMeshType.FullRect, border, false);
            }
            catch (Exception e)
            {
                _log?.LogWarning("[OI][votepanel][art] 带 border 的 Sprite.Create 失败（退无 border）："
                    + (e.InnerException ?? e).Message);
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        






        private static void KeepAlive(UnityEngine.Object o)
        {
            if (o == null) return;
            try { UnityEngine.Object.DontDestroyOnLoad(o); } catch { }
            try
            {
                if (_keep.Count > 64)
                    _keep.RemoveAll(x => x == null);   
                _keep.Add(o);
            }
            catch { }
        }

        
        private static string Num3(float v)
        {
            return v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static string Num(Vector4 v)
        {
            return "(" + v.x.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                + "," + v.y.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                + "," + v.z.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                + "," + v.w.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ")";
        }
    }
}
