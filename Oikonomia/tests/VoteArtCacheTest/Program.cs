























using System;
using System.Collections.Generic;
using System.IO;
using Oikonomia;

namespace VoteArtCacheTest
{
    
    internal sealed class FakeSprite
    {
        private static int _next;
        internal readonly int Id;
        internal readonly string Key;
        internal FakeSprite(string key) { Key = key; Id = ++_next; }
        public override string ToString() { return Key + "#" + Id; }
    }

    



    internal sealed class UnityWorld
    {
        internal readonly HashSet<FakeSprite> Destroyed = new HashSet<FakeSprite>();
        internal readonly HashSet<string> Failing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        internal readonly Dictionary<string, int> Builds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly List<FakeSprite> _live = new List<FakeSprite>();

        internal bool Alive(FakeSprite s) { return s != null && !Destroyed.Contains(s); }

        internal FakeSprite Build(string key)
        {
            int n;
            Builds.TryGetValue(key, out n);
            Builds[key] = n + 1;
            if (Failing.Contains(key)) return null;
            var sp = new FakeSprite(key);
            _live.Add(sp);
            return sp;
        }

        internal int BuildsOf(string key)
        {
            int n;
            return Builds.TryGetValue(key, out n) ? n : 0;
        }

        internal void Destroy(FakeSprite s)
        {
            if (s != null) { Destroyed.Add(s); _live.Remove(s); }
        }

        
        internal void SceneChange()
        {
            foreach (var s in _live) Destroyed.Add(s);
            _live.Clear();
        }
    }

    internal static class Program
    {
        private static int checks, failed;
        private static bool before;

        private delegate FakeSprite GetFn(string key, Func<FakeSprite> build, out ArtCacheEvent ev);

        private sealed class Arm
        {
            internal GetFn Get;
            internal Func<int> Count;
            internal Func<int> MissingCount;
            internal Func<int> Generation;
            internal Action Reset;
        }

        private static void Check(string name, bool ok, string note = null)
        {
            checks++;
            if (!ok) failed++;
            Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + name.PadRight(86) + (ok ? "" : "  " + (note ?? "")));
        }

        
        private static void CheckAfterOnly(string name, bool ok, string note = null)
        {
            if (before) { Console.WriteLine("  SKIP  " + name.PadRight(86) + "  (BEFORE 臂没有这个判据)"); return; }
            Check(name, ok, note);
        }

        private static void Section(string t)
        {
            Console.WriteLine();
            Console.WriteLine("── " + t + " ──");
        }

        
        private static Arm NewArm(UnityWorld w)
        {
            if (!before)
            {
                var c = new VoteArtCache<FakeSprite>(w.Alive);
                return new Arm
                {
                    Get = (string k, Func<FakeSprite> b, out ArtCacheEvent ev) => c.Get(k, b, out ev),
                    Count = () => c.Count,
                    MissingCount = () => c.MissingCount,
                    Generation = () => c.Generation,
                    Reset = () => c.Reset()
                };
            }
            var p = new PreArtCachePlan<FakeSprite>();
            return new Arm
            {
                Get = (string k, Func<FakeSprite> b, out ArtCacheEvent ev) => { ev = ArtCacheEvent.Hit; return p.Get(k, b); },
                Count = () => p.Count,
                MissingCount = () => p.MissingCount,
                Generation = () => 0,
                Reset = () => p.Reset()
            };
        }

        
        private sealed class SkinArm
        {
            internal Func<int, bool> ShouldHarvest;
            internal Action<int> MarkHarvested;
            internal Func<int> Generation;
            internal Func<bool> Harvested;
            internal Func<int> HarvestedOk;
            internal Action Reset;
        }

        
        private static SkinArm NewSkinArm()
        {
            if (!before)
            {
                var l = new ArtHarvestLatch();
                return new SkinArm
                {
                    ShouldHarvest = alive => l.ShouldHarvest(alive),
                    MarkHarvested = ok => l.MarkHarvested(ok),
                    Generation = () => l.Generation,
                    Harvested = () => l.Harvested,
                    HarvestedOk = () => l.HarvestedOk,
                    Reset = () => l.Reset()
                };
            }
            var p = new PreSkinLatch();
            return new SkinArm
            {
                ShouldHarvest = alive => p.ShouldHarvest(alive),
                MarkHarvested = ok => p.MarkHarvested(ok),
                Generation = () => p.Generation,
                Harvested = () => p.Harvested,
                HarvestedOk = () => p.HarvestedOk,
                Reset = () => p.Reset()
            };
        }

        private sealed class CodexArm
        {
            internal Func<Func<FakeSprite>, FakeSprite> Get;
            internal Action Reset;
        }

        
        private static CodexArm NewCodexArm(UnityWorld w)
        {
            if (!before)
            {
                var c = new VoteArtCache<FakeSprite>(w.Alive);
                return new CodexArm
                {
                    Get = build => { ArtCacheEvent ev; return c.Get("Codex Entries/c_mtfc", build, out ev); },
                    Reset = () => c.Reset()
                };
            }
            var p = new PreCodexLatch<FakeSprite>();
            return new CodexArm { Get = build => p.Get(build), Reset = () => p.Reset() };
        }

        private static string FindModuleRoot()
        {
            try
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                for (int i = 0; i < 10 && dir != null; i++, dir = dir.Parent)
                {
                    string probe = Path.Combine(dir.FullName, "src", "Oikonomia", "VoteArt.cs");
                    if (File.Exists(probe)) return dir.FullName;
                }
            }
            catch { }
            return null;
        }

        private static string ReadTextSafe(string path)
        {
            try { return File.Exists(path) ? File.ReadAllText(path) : ""; }
            catch { return ""; }
        }

        



        private static bool CodeLineExists(string text, string code)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (var raw in text.Split('\n'))
            {
                string l = raw.Trim();
                if (l.StartsWith("//")) continue;
                if (l == code) return true;
            }
            return false;
        }

        private static int Main(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
                if (string.Equals(args[i], "--before", StringComparison.Ordinal)) before = true;

            Console.WriteLine("贴图缓存 / 抓取闩 · 离线判据｜臂="
                + (before
                    ? "BEFORE(2.17.53：缓存命中不判 destroyed ＋ 两把一次性闩不判 destroyed)"
                    : "AFTER(生产源码 VoteArtCache<T> ＋ ArtHarvestLatch)"));

            ArtCacheEvent ev;

            
            Section("S1 单次开场（命中 / 不重建 / 大小写不敏感）");
            {
                var w = new UnityWorld();
                var a = NewArm(w);
                var s1 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                Check("S1.01 首次取 ⇒ 拿到一张（非 null）", s1 != null);
                Check("S1.02 首次取 ⇒ 对象是活的", w.Alive(s1));
                Check("S1.03 首次取 ⇒ 只构建 1 次", w.BuildsOf("vote_band.png") == 1, "builds=" + w.BuildsOf("vote_band.png"));
                CheckAfterOnly("S1.04 首次取 ⇒ ev=Rebuild", ev == ArtCacheEvent.Rebuild, "ev=" + ev);
                var s2 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                Check("S1.05 再取同一键 ⇒ 同一张（缓存命中，不重建）", ReferenceEquals(s1, s2));
                Check("S1.06 再取 ⇒ 构建次数仍 1", w.BuildsOf("vote_band.png") == 1, "builds=" + w.BuildsOf("vote_band.png"));
                CheckAfterOnly("S1.07 命中路 ⇒ ev=Hit", ev == ArtCacheEvent.Hit, "ev=" + ev);
                Check("S1.08 Count == 1", a.Count() == 1, "count=" + a.Count());
                int buildsBeforeCase = w.BuildsOf("vote_band.png");
                var s3 = a.Get("VOTE_BAND.PNG", () => w.Build("VOTE_BAND.PNG"), out ev);
                Check("S1.09 键比较器仍是 OrdinalIgnoreCase（大小写不同也命中，旧行为不变）",
                    ReferenceEquals(s1, s3) && w.BuildsOf("vote_band.png") == buildsBeforeCase,
                    "builds=" + w.BuildsOf("vote_band.png") + " (期望 " + buildsBeforeCase + ")");
            }

            
            Section("S2 `_missing`（构建失败不许反复重试）");
            {
                var w = new UnityWorld();
                w.Failing.Add("vote_gone.png");
                var a = NewArm(w);
                var g1 = a.Get("vote_gone.png", () => w.Build("vote_gone.png"), out ev);
                Check("S2.01 构建失败的键 ⇒ Get 返回 null", g1 == null);
                CheckAfterOnly("S2.02 ⇒ ev=BuildFailed", ev == ArtCacheEvent.BuildFailed, "ev=" + ev);
                Check("S2.03 MissingCount == 1", a.MissingCount() == 1, "missing=" + a.MissingCount());
                var g2 = a.Get("vote_gone.png", () => w.Build("vote_gone.png"), out ev);
                Check("S2.04 再取 ⇒ 仍 null（不重试）", g2 == null);
                Check("S2.05 再取 ⇒ 构建次数仍 1（_missing 挡住了）", w.BuildsOf("vote_gone.png") == 1,
                    "builds=" + w.BuildsOf("vote_gone.png"));
                CheckAfterOnly("S2.06 ⇒ ev=SkippedMissing", ev == ArtCacheEvent.SkippedMissing, "ev=" + ev);
                Check("S2.07 Count 不受影响（== 0）", a.Count() == 0, "count=" + a.Count());
            }

            
            Section("S3 ★ 换场景 / 读档：缓存里的对象已被 Unity 销毁（**BEFORE 红**）");
            {
                var w = new UnityWorld();
                var a = NewArm(w);
                string[] keys = { "vote_band.png", "vote_crest.png", "vote_assembly.png" };
                bool aliveFirst = true;
                foreach (var k in keys) { var s = a.Get(k, () => w.Build(k), out ev); if (!w.Alive(s)) aliveFirst = false; }
                Check("S3.01 换场景前：3 张都建好且都活着", aliveFirst && a.Count() == 3, "count=" + a.Count());

                w.SceneChange();   

                var r1 = a.Get(keys[0], () => w.Build(keys[0]), out ev);
                Check("S3.02 ★★ 换场景后取第一个键 ⇒ 拿到的是**活**对象（不是被销毁的那张）", w.Alive(r1),
                    "alive=" + w.Alive(r1));
                CheckAfterOnly("S3.03 换场景后 ⇒ ev=Rebuild（整表作废之后的重建）", ev == ArtCacheEvent.Rebuild, "ev=" + ev);
                bool aliveAfter = true;
                var fresh = new FakeSprite[keys.Length];
                for (int i = 0; i < keys.Length; i++)
                {
                    var kk = keys[i];
                    fresh[i] = a.Get(kk, () => w.Build(kk), out ev);
                    if (!w.Alive(fresh[i])) aliveAfter = false;
                }
                Check("S3.04 ★★ 换场景后：3 个键**全部**拿得到活对象（250 席 / 国徽 / 暗红带）", aliveAfter);
                Check("S3.05 换场景后 Count 重新装满 == 3", a.Count() == 3, "count=" + a.Count());
                Check("S3.06 换场景后每键只重建 1 次（不是每次取都重建）",
                    w.BuildsOf(keys[0]) == 2 && w.BuildsOf(keys[1]) == 2 && w.BuildsOf(keys[2]) == 2,
                    "builds=" + w.BuildsOf(keys[0]) + "/" + w.BuildsOf(keys[1]) + "/" + w.BuildsOf(keys[2]));
                CheckAfterOnly("S3.07 换表次数 == 1（整表作废只发生一次，不是每键一次）", a.Generation() == 1,
                    "gen=" + a.Generation());
                var again = a.Get(keys[0], () => w.Build(keys[0]), out ev);
                Check("S3.08 换场景后第二次取 ⇒ 仍命中（不重建）",
                    ReferenceEquals(again, fresh[0]) && w.BuildsOf(keys[0]) == 2,
                    "builds=" + w.BuildsOf(keys[0]));
                CheckAfterOnly("S3.09 这一次命中 ⇒ ev=Hit", ev == ArtCacheEvent.Hit, "ev=" + ev);
            }

            
            Section("S4 ★ 局部失效：只有个别张被销毁（探针还活着）");
            {
                var w = new UnityWorld();
                var a = NewArm(w);
                var k0 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                var k1 = a.Get("vote_crest.png", () => w.Build("vote_crest.png"), out ev);
                var k2 = a.Get("vote_assembly.png", () => w.Build("vote_assembly.png"), out ev);
                Check("S4.01 3 张都建好", w.Alive(k0) && w.Alive(k1) && w.Alive(k2) && a.Count() == 3);

                w.Destroy(k1);   

                var n1 = a.Get("vote_crest.png", () => w.Build("vote_crest.png"), out ev);
                Check("S4.02 ★★ 只有个别张被销毁 ⇒ 取它拿到活对象（不是死的）", w.Alive(n1), "alive=" + w.Alive(n1));
                Check("S4.03 拿到的是新建的（不是被销毁的那一个）", n1 != null && !ReferenceEquals(n1, k1));
                CheckAfterOnly("S4.04 ⇒ ev=StaleRebuild（局部失效那条路）", ev == ArtCacheEvent.StaleRebuild, "ev=" + ev);
                var alive0 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                Check("S4.05 没被销毁的键仍命中同一个对象（没被误伤）",
                    ReferenceEquals(alive0, k0) && w.BuildsOf("vote_band.png") == 1);
                CheckAfterOnly("S4.06 ⇒ ev=Hit", ev == ArtCacheEvent.Hit, "ev=" + ev);
                Check("S4.07 局部失效后该键只重建 1 次", w.BuildsOf("vote_crest.png") == 2,
                    "builds=" + w.BuildsOf("vote_crest.png"));
                CheckAfterOnly("S4.08 换表次数 == 1", a.Generation() == 1, "gen=" + a.Generation());
                var alive2 = a.Get("vote_assembly.png", () => w.Build("vote_assembly.png"), out ev);
                Check("S4.09 第三个键也照旧命中", ReferenceEquals(alive2, k2));
            }

            
            Section("S5 ★ `_missing` 的清理（换场景后『以前失败过』的键重试）");
            {
                var w = new UnityWorld();
                w.Failing.Add("vote_x.png");
                var a = NewArm(w);
                var p0 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                var f0 = a.Get("vote_x.png", () => w.Build("vote_x.png"), out ev);
                Check("S5.01 失败的键返回 null 并记进 _missing", f0 == null && a.MissingCount() == 1);

                w.Failing.Remove("vote_x.png");   
                var f1 = a.Get("vote_x.png", () => w.Build("vote_x.png"), out ev);
                Check("S5.02 环境没变时 ⇒ _missing 挡住（仍 null，不重试）",
                    f1 == null && w.BuildsOf("vote_x.png") == 1, "builds=" + w.BuildsOf("vote_x.png"));

                w.SceneChange();                  
                var f2 = a.Get("vote_x.png", () => w.Build("vote_x.png"), out ev);
                Check("S5.03 ★★ 换场景后：以前失败过的键**重试**并成功", w.Alive(f2), "alive=" + w.Alive(f2));
                Check("S5.04 换场景后 MissingCount 归零", a.MissingCount() == 0, "missing=" + a.MissingCount());
                Check("S5.05 该键构建次数 == 2（1 次失败 + 1 次成功）", w.BuildsOf("vote_x.png") == 2,
                    "builds=" + w.BuildsOf("vote_x.png"));
                Check("S5.06 探针键也重建成功", w.Alive(a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev))
                    && w.BuildsOf("vote_band.png") == 2, "builds=" + w.BuildsOf("vote_band.png"));
            }

            
            Section("S6 ★ 换场景后**第一个**被请求的就是 _missing 里的键（顺序无关）");
            {
                var w = new UnityWorld();
                w.Failing.Add("vote_y.png");
                var a = NewArm(w);
                var q0 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                var q1 = a.Get("vote_y.png", () => w.Build("vote_y.png"), out ev);
                Check("S6.01 探针建好 + 另一个键失败", w.Alive(q0) && q1 == null && a.MissingCount() == 1);

                w.Failing.Remove("vote_y.png");
                w.SceneChange();
                var q2 = a.Get("vote_y.png", () => w.Build("vote_y.png"), out ev);   
                Check("S6.02 ★★ 也能重试成功（不依赖请求顺序）", w.Alive(q2), "alive=" + w.Alive(q2));
                var q3 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                Check("S6.03 随后取探针键 ⇒ 同样重建成功",
                    w.Alive(q3) && w.BuildsOf("vote_band.png") == 2, "builds=" + w.BuildsOf("vote_band.png"));
            }

            
            Section("S7 Reset（VoteArt.Install 调的那个）");
            {
                var w = new UnityWorld();
                var a = NewArm(w);
                var z0 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                w.Failing.Add("vote_z.png");
                var zz = a.Get("vote_z.png", () => w.Build("vote_z.png"), out ev);
                Check("S7.01 Reset 前：1 张 + 1 条失败", w.Alive(z0) && zz == null && a.Count() == 1 && a.MissingCount() == 1);

                a.Reset();
                Check("S7.02 Reset 后 Count / MissingCount 都归零", a.Count() == 0 && a.MissingCount() == 0,
                    "count=" + a.Count() + " missing=" + a.MissingCount());
                var z1 = a.Get("vote_band.png", () => w.Build("vote_band.png"), out ev);
                Check("S7.03 Reset 后重新构建（不是命中旧对象）",
                    !ReferenceEquals(z1, z0) && w.Alive(z1) && w.BuildsOf("vote_band.png") == 2,
                    "builds=" + w.BuildsOf("vote_band.png"));
                CheckAfterOnly("S7.04 ⇒ ev=Rebuild", ev == ArtCacheEvent.Rebuild, "ev=" + ev);
            }

            
            Section("S8 生产接线闸（VoteArt.cs 真的接上了纯逻辑侧 + 保活）");
            {
                string root = FindModuleRoot();
                string art = root == null ? "" : ReadTextSafe(Path.Combine(root, "src", "Oikonomia", "VoteArt.cs"));
                Check("S8.01 找得到 src/Oikonomia/VoteArt.cs", art.Length > 0, "root=" + (root ?? "(null)"));
                Check("S8.02 缓存由纯逻辑侧持有，注入的是 Unity 的 == 判据（s => s != null）",
                    art.Contains("new VoteArtCache<Sprite>(s => s != null)"));
                Check("S8.03 Get 真的走了纯逻辑侧（_cache.Get(resName, …)）", art.Contains("_cache.Get(resName"));
                Check("S8.04 旧的那句「命中就 return（不判 destroyed）」已不在源码里",
                    !art.Contains("if (_cache.TryGetValue(resName, out sp)) return sp;"));
                Check("S8.05 Build 里贴图与 Sprite 都保活（DontDestroyOnLoad）",
                    art.Contains("UnityEngine.Object.DontDestroyOnLoad(o)")
                    && art.Contains("KeepAlive(tex)") && art.Contains("KeepAlive(sp)"));
                Check("S8.06 Install 走 _cache.Reset()（两张表一起清）", art.Contains("_cache.Reset()"));
                Check("S8.07 LoadedCount 口径没变（_cache.Count）",
                    art.Contains("LoadedCount() { return _cache.Count; }"));
            }

            
            Section("S9 ★ 原版素材抓取闩：换场景后那批原版贴图死掉 ⇒ 必须放行重抓（**BEFORE 红**）");
            {
                var a = NewSkinArm();
                Check("S9.01 首次（还没抓过，alive=0）⇒ 放行抓取", a.ShouldHarvest(0));
                a.MarkHarvested(10);                        
                bool keep = a.ShouldHarvest(10);
                Check("S9.02 抓完（10/11）后再开面板、都还活着 ⇒ **不**重抓（旧行为一条不改）", !keep,
                    "shouldFetch=" + keep);
                Check("S9.03 没重抓 ⇒ Generation 仍 0", a.Generation() == 0, "gen=" + a.Generation());

                
                bool again = a.ShouldHarvest(0);
                Check("S9.04 ★★ 换场景后原版贴图全死 ⇒ 放行重抓（否则面板底/行底/按钮底静默变平涂）", again,
                    "shouldFetch=" + again);
                Check("S9.05 重抓 ⇒ Generation == 1", a.Generation() == 1, "gen=" + a.Generation());
                a.MarkHarvested(10);
                Check("S9.06 重抓成功后 ⇒ 又不再重抓（不是每次开面板都重抓）", !a.ShouldHarvest(10));

                
                var b = NewSkinArm();
                b.ShouldHarvest(0); b.MarkHarvested(10);
                bool partial = b.ShouldHarvest(7);
                Check("S9.07 ★ 局部失效（活着 7 < 上次抓到 10）⇒ 也放行重抓", partial, "shouldFetch=" + partial);

                
                var c = NewSkinArm();
                c.ShouldHarvest(0); c.MarkHarvested(0);
                Check("S9.08 抓过但一个都没拿到（0/11）⇒ 不反复重试（旧闩语义保持）", !c.ShouldHarvest(0));
                Check("S9.09 同上 ⇒ Generation 仍 0", c.Generation() == 0, "gen=" + c.Generation());

                
                var d = NewSkinArm();
                d.ShouldHarvest(0); d.MarkHarvested(10);
                d.Reset();
                Check("S9.10 Reset（= Install）后 ⇒ 重新放行（连「上次抓到几个」一起清）", d.ShouldHarvest(0));
                Check("S9.11 Reset 后 Generation 归零", d.Generation() == 0, "gen=" + d.Generation());

                var e = NewSkinArm();
                e.ShouldHarvest(0); e.MarkHarvested(9);
                CheckAfterOnly("S9.12 MarkHarvested(9) 记下来了（HarvestedOk == 9）", e.HarvestedOk() == 9,
                    "ok=" + e.HarvestedOk());
                CheckAfterOnly("S9.13 Harvested 口径没变（= 旧闩那个 bool 的意思）", e.Harvested());
            }

            
            Section("S10 ★ 法典贴图 `c_mtfc.png`：换场景后那张 Sprite 死掉 ⇒ 必须重建（**BEFORE 红**）");
            {
                var w = new UnityWorld();
                var a = NewCodexArm(w);
                var c1 = a.Get(() => w.Build("c_mtfc.png"));
                Check("S10.01 首次 ⇒ 建 1 次且拿到活对象", w.Alive(c1) && w.BuildsOf("c_mtfc.png") == 1,
                    "builds=" + w.BuildsOf("c_mtfc.png"));
                var c2 = a.Get(() => w.Build("c_mtfc.png"));
                Check("S10.02 再取 ⇒ 命中同一张（不重建）",
                    ReferenceEquals(c1, c2) && w.BuildsOf("c_mtfc.png") == 1, "builds=" + w.BuildsOf("c_mtfc.png"));

                w.SceneChange();                      

                var c3 = a.Get(() => w.Build("c_mtfc.png"));
                Check("S10.03 ★★ 换场景后 ⇒ 重建出**活**对象（法典里那张图回来了）", w.Alive(c3),
                    "alive=" + w.Alive(c3));
                Check("S10.04 重建 ⇒ 构建次数 == 2", w.BuildsOf("c_mtfc.png") == 2,
                    "builds=" + w.BuildsOf("c_mtfc.png"));
                var c4 = a.Get(() => w.Build("c_mtfc.png"));
                Check("S10.05 之后仍命中（不每次 AssetLoader 调用都重建）",
                    ReferenceEquals(c3, c4) && w.BuildsOf("c_mtfc.png") == 2, "builds=" + w.BuildsOf("c_mtfc.png"));

                
                var w2 = new UnityWorld();
                w2.Failing.Add("c_mtfc.png");
                var b = NewCodexArm(w2);
                var f1 = b.Get(() => w2.Build("c_mtfc.png"));
                Check("S10.06 建不出来 ⇒ 返回 null", f1 == null);
                var f2 = b.Get(() => w2.Build("c_mtfc.png"));
                Check("S10.07 再取 ⇒ 不重试（构建次数仍 1）—— 与旧闩「建不出就再也不试」同义",
                    w2.BuildsOf("c_mtfc.png") == 1 && f2 == null, "builds=" + w2.BuildsOf("c_mtfc.png"));
            }

            
            Section("S11 生产接线闸（VoteVanillaSkin / CodexArt 真的接上了闩 ＋ 旧的坏写法已删）");
            {
                string root = FindModuleRoot();
                string skin = root == null ? "" : ReadTextSafe(Path.Combine(root, "src", "Oikonomia", "VoteVanillaSkin.cs"));
                string codex = root == null ? "" : ReadTextSafe(Path.Combine(root, "src", "Oikonomia", "CodexArt.cs"));
                Check("S11.01 找得到 VoteVanillaSkin.cs / CodexArt.cs", skin.Length > 0 && codex.Length > 0,
                    "root=" + (root ?? "(null)"));

                Check("S11.02 ★ 旧闩那句不在源码里了（`if (_harvested) return OkCount() > 0;`；注释里引用不算）",
                    !CodeLineExists(skin, "if (_harvested) return OkCount() > 0;"));
                Check("S11.03 VoteVanillaSkin 的闩换成纯逻辑侧 ArtHarvestLatch",
                    skin.Contains("private static readonly ArtHarvestLatch _latch = new ArtHarvestLatch();"));
                Check("S11.04 Harvest 的门走 _latch.ShouldHarvest(…)", skin.Contains("_latch.ShouldHarvest("));
                Check("S11.05 抓完必落闩（_latch.MarkHarvested(OkCount()) 在 finally 里）",
                    skin.Contains("_latch.MarkHarvested(OkCount())"));
                Check("S11.06 Install 走 _latch.Reset()", skin.Contains("_latch.Reset()"));
                Check("S11.07 重抓之前只清死槽（ClearDead: if (s.Sprite == null) Reset(s);）",
                    skin.Contains("ClearDead()") && skin.Contains("if (s.Sprite == null) Reset(s);"));
                Check("S11.08 自愈留痕：新增「换场景/读档 ⇒ 原版素材贴图已被 Unity 销毁」日志行",
                    skin.Contains("[OI][voteui][skin] 换场景/读档 ⇒ 原版素材贴图已被 Unity 销毁：活着 "));
                Check("S11.09 ★ 日志语义没改：`原版素材抓取结果｜拿到 N/M 个角色` 还在",
                    skin.Contains("原版素材抓取结果｜拿到 "));
                Check("S11.10 ★ 口径没改：OkCount() / SlotCount() 原样",
                    skin.Contains("internal static int OkCount()")
                    && skin.Contains("internal static int SlotCount() { return All().Length; }"));

                Check("S11.11 ★ CodexArt 的旧闩不在源码里了（`if (_tried) return _sprite;`；注释里引用不算）",
                    !CodeLineExists(codex, "if (_tried) return _sprite;"));
                Check("S11.12 CodexArt 换成 VoteArtCache<Sprite>（alive = Unity 的 == 判据）",
                    codex.Contains("new VoteArtCache<Sprite>(s => s != null)"));
                Check("S11.13 Ensure 真的走了纯逻辑侧（_cache.Get(ImagePath, BuildSprite, out ev)）",
                    codex.Contains("_cache.Get(ImagePath, BuildSprite, out ev)"));
                Check("S11.14 建贴图里 tex / sprite 都保活（DontDestroyOnLoad）",
                    codex.Contains("UnityEngine.Object.DontDestroyOnLoad(o)") && codex.Contains("KeepAlive(tex)")
                    && codex.Contains("KeepAlive(sp)"));
                Check("S11.15 ★ 对外日志语义没改：`[OI][art] sprite built ` 还在",
                    codex.Contains("[OI][art] sprite built "));
                Check("S11.16 ★ 对外日志语义没改：`[OI][art] sprite served ` 还在",
                    codex.Contains("[OI][art] sprite served "));
                Check("S11.17 ★ 三条失败路日志没改（embedded png missing / LoadImage failed / build fail）",
                    codex.Contains("[OI][art] embedded png missing") && codex.Contains("[OI][art] LoadImage failed")
                    && codex.Contains("[OI][art] build fail: "));
                Check("S11.18 自愈留痕：新增「缓存贴图已失效（Unity 已销毁）⇒ 丢弃重建」日志行",
                    codex.Contains("[OI][art] 缓存贴图已失效（Unity 已销毁）⇒ 丢弃重建｜"));
            }

            Console.WriteLine();
            Console.WriteLine("SUMMARY " + (before ? "before-2.17.53-stale-cache-latch" : "after-cache-selfheal-latch")
                + " checks=" + checks + " passed=" + (checks - failed) + " failed=" + failed);
            Console.WriteLine("结果：" + (failed == 0 ? (checks + "/" + checks + " 全部通过 ✓")
                : ("PASS=" + (checks - failed) + "  FAIL=" + failed)));
            return failed == 0 ? 0 : 1;
        }
    }
}
