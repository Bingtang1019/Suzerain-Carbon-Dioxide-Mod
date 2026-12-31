using System;
using Suzerain.Shared;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace Oikonomia
{
    









    [BepInPlugin(Guid, "Oikonomia", PluginVersion)]
    public class Plugin : BasePlugin
    {
        public const string Guid = "com.dell.suzerain.oikonomia";
        



























        
        
        
        
        
        
        public const string PluginVersion = VersionInfo.PluginVersion;

        public override void Load()
        {
            Log.LogInfo("[OI] === 安济艺术 Oikonomia " + PluginVersion + " 启动 ===");
            
            
            
            
            RuntimeEnvProbe.Init();
            Log.LogInfo("[OI][env] 游戏版本=" + RuntimeEnv.GameVersionOrFallback()
                        + " ｜ 环境=" + RuntimeEnv.EnvNoteOrFallback());
            
            ManifestCheck.Run(Log);

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            try
            {
                string compatJson = null;
                try
                {
                    string compatDir = System.IO.Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
                    if (!string.IsNullOrEmpty(compatDir))
                    {
                        string compatPath = System.IO.Path.Combine(compatDir, ManifestCheck.FileName);
                        if (System.IO.File.Exists(compatPath))
                            compatJson = System.IO.File.ReadAllText(compatPath, System.Text.Encoding.UTF8);
                    }
                }
                catch { }
                if (compatJson != null) Suzerain.PatchBus.LoaderCompat.ApplyFeaturesJson(compatJson);

                Suzerain.PatchBus.LoaderCompat.Report();

                
                
                
                
                
                
                PendingLoaderCompatRejudge = Suzerain.PatchBus.LoaderCompat.RejudgePending;

                
                if (Suzerain.PatchBus.LoaderCompat.Mode == Suzerain.PatchBus.LoaderCompatMode.PatchFile)
                {
                    try { Suzerain.PatchBus.LoaderCompat.EnsureVersionDllPatched(false); }
                    catch (Exception e2)
                    {
                        Log.LogWarning("[OI][compat] 打墙 A 补丁被拒/失败（已隔离）：" + e2.Message);
                    }
                }
            }
            catch (Exception e)
            {
                Log.LogWarning("[OI][compat] 共存探测异常（已隔离，本体不受影响）："
                               + e.GetType().Name + ": " + e.Message);
            }

            
            
            
            
            
            
            
            PendingIzaLocCheck = true;

            
            
            
            
            
            
            Reflect.Log = line => { try { Log.LogInfo(line); } catch { } };
            Reflect.Verbose = true;

            try
            {
                OIConfig.Init(Config, Log);
                EconomyConfig.Init(Config, Log);
                
                
                
                
                
                try { OIConfig.LogValues("初始化"); }
                catch (Exception e) { Log.LogWarning("[OI] 配置自述打不出来（已忽略）：" + e.GetType().Name + " — " + e.Message); }
                
                
                
                
                try { OIConfig.RefreshLanguage(); }
                catch (Exception e) { Log.LogWarning("[OI][i18n] 启动解析异常（已忽略）：" + e.GetType().Name + " — " + e.Message); }
            }
            catch (Exception e)
            {
                Log.LogError("[OI] 配置初始化失败（将使用内置默认值）：" + e.Message);
            }

            
            
            
            
            try
            {
                var wqErrs = PersonalWealthQuote.SelfCheck();
                if (wqErrs != null && wqErrs.Count > 0)
                    Log.LogError("[OI][wealth] ✘ 财富引文自检未过（" + wqErrs.Count + " 条；首条：" + wqErrs[0] + "）");
                else
                    Log.LogInfo("[OI][wealth] 财富引文自检 ✓（档位常量 ↔ 源文本 axes 一致；16 格 / 已填条数一致）");
            }
            catch (Exception e)
            {
                Log.LogWarning("[OI][wealth] 财富引文自检异常（已忽略）：" + e.GetType().Name + " — " + e.Message);
            }

            try
            {
                Bridge.Init(Log);
                Bridge.WriteState("插件启动", "", 0);
            }
            catch (Exception e)
            {
                Log.LogWarning("[OI] 文件桥初始化失败（不影响本体）：" + e.Message);
            }

            Assembly asm;
            try
            {
                asm = Assembly.Load("Assembly-CSharp");
            }
            catch (Exception e)
            {
                _ = e;
                
                
                
                asm = typeof(Plugin).Assembly;
                Log.LogWarning("[OI] Assembly.Load(\"Assembly-CSharp\") 失败（" + e.Message
                               + "）⇒ 退回以本插件程序集为起始点，由 Reflect.FindType 的多程序集回退继续解析");
            }
            Log.LogInfo("[OI][refl] 起始程序集 = " + (asm == null ? "null" : asm.GetName().Name)
                        + "｜回退链 = Assembly-CSharp → Suzerain.Data → Suzerain.Runtime → VeinsRuntime → 全 AppDomain");

            
            
            Harmony harmony = null;
            try { harmony = new Harmony(Guid); }
            catch (Exception e) { Log.LogError("[OI] Harmony 实例创建失败：" + e.GetType().Name + ": " + e.Message); }

            
            
            
            
            
            
            
            
            InstallIzaLocPump(harmony);

            
            
            InstallLoaderCompatPump(harmony);

            try
            {
                
                Suzerain.DiagKit.Diag.Reset();
                Suzerain.DiagKit.Diag.Label = "挂载点";
                Suzerain.DiagKit.Diag.Sink = e =>
                {
                    var line = Suzerain.DiagKit.Diag.EntryLine(e);
                    if (e.Status == Suzerain.DiagKit.DiagStatus.Failed) Log.LogError(line);
                    else if (e.Status == Suzerain.DiagKit.DiagStatus.Missing) Log.LogWarning(line);
                };
                DecreeLimit.Init(asm, Log);
                DecreePatches.Install(harmony, asm, Log);
                
                
                
                
                try { VoteTally.Install(Log); }
                catch (Exception e) { Log.LogWarning("[OI][vote] Install 异常（已吞）：" + e.Message); }
                EconomyPatches.Install(harmony, asm, Log);
                
                
                
            }
            catch (Exception e)
            {
                Log.LogError("[OI] 补丁安装失败，模组禁用：" + e.Message);
            }

            
            
            
            
            
            try { PagedDecisionInject.Install(harmony, asm, Log); }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("pageddecision.inject", "outer: " + e.GetType().Name + ": " + e.Message);
                Log.LogWarning("[OI][paged] 安装异常（已隔离，本体不受影响）：" + e.GetType().Name + ": " + e.Message);
            }

            
            
            
            try { PillarInvestment.InstallProbe(harmony, asm, Log); }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("pillar.probe", "outer: " + e.GetType().Name + ": " + e.Message);
                Log.LogWarning("[OI][pillar] 探针安装异常（已隔离，本体与决策注入不受影响）："
                               + e.GetType().Name + ": " + e.Message);
            }

            
            
            
            
            
            
            
            try
            {
                int billsOk = 0, billsMiss = 0;
                OurBills.Install(harmony, asm, Log, ref billsOk, ref billsMiss);
                Log.LogInfo("[OI][bills] 状态：" + OurBills.Describe());
            }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("bills.inject", "outer: " + e.GetType().Name + ": " + e.Message);
                Log.LogWarning("[OI][bills] 安装异常（已隔离，本体与其它注入不受影响）："
                               + e.GetType().Name + ": " + e.Message);
            }

            
            
            
            
            
            
            try
            {
                int taxOk = 0, taxMiss = 0;
                TaxBillsMove.Install(harmony, asm, Log, ref taxOk, ref taxMiss);
                Log.LogInfo("[OI][taxmove] 状态：" + TaxBillsMove.Describe());
            }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("taxmove.inject", "outer: " + e.GetType().Name + ": " + e.Message);
                Log.LogWarning("[OI][taxmove] 安装异常（已隔离，本体与其它注入不受影响）："
                               + e.GetType().Name + ": " + e.Message);
            }

            
            
            
            
            
            
            
            
            
            
            
            
            
            try
            {
                bool ceLoaded = false;
                Assembly[] loaded = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < loaded.Length; i++)
                {
                    Assembly a = loaded[i];
                    if (a == null) continue;
                    if (string.Equals(a.GetName().Name, "ChoiceEffects", StringComparison.Ordinal)) { ceLoaded = true; break; }
                }
                if (ceLoaded)
                {
                    Log.LogInfo("[OI][ce] 独立插件 ChoiceEffects 已加载 ⇒ 选项/法案/决策的效果标注由它提供 ✔");
                }
                else
                {
                    
                    
                    
                    Log.LogError("[OI][ce] ⚠ 选项/法案/决策的**效果标注已不在本模组里**，"
                                 + "且未检测到独立插件 ChoiceEffects。"
                                 + " ⇒ 这三个面不会有任何标注。要恢复请安装含 ChoiceEffects.dll 的包"
                                 + "（汉化包 或 独立插件包）。"
                                 + " 本条**不是错误**，是本功能已迁出的正常状态；写 Error 级是为了让它出现在默认日志里。");
                }
            }
            catch (Exception e)
            {
                
                Log.LogWarning("[OI][ce] 迁出检测异常（不影响本体）：" + e.GetType().Name + ": " + e.Message);
            }

            
            
            
            
            
            try
            {
                VeinsInject.SetAssembly(asm);
                VeinsInject.Install(harmony, asm, Log);
                Log.LogInfo("[OI][veins] 总闸状态：" + VeinsInject.Describe());
            }
            catch (Exception e)
            {
                Suzerain.DiagKit.Diag.Fail("veins.inject.outer", e.GetType().Name + ": " + e.Message);
                Log.LogError("[OI][veins] ✘ 数据注入总闸安装异常（已隔离）："
                             + e.GetType().Name + ": " + e.Message
                             + " ⇒ 4.0.0 上所有内容注入不会生效，请改走离线 bundle 路线");
            }

            
            
            
            
            
            
            try { VeinsInject.AddAfterDataReady(ResetReflectTypeCacheAfterLoad); }
            catch (Exception e)
            {
                Log.LogWarning("[OI][refl] 挂「数据装载完成后清类型缓存」失败（已忽略）："
                    + e.GetType().Name + ": " + e.Message);
            }

            Log.LogInfo("[OI][diag] " + Suzerain.DiagKit.Diag.Summary());
            if (Suzerain.DiagKit.Diag.Problems().Count > 0)
                Log.LogInfo("[OI][diag] " + Suzerain.DiagKit.Diag.Detail());
            try { CfgGuard.Init(Log); EconomyPatches.BindConfigFile(this.Config); EconomyPatches.LogConfigFacts(); } catch { }
            
            try
            {
                Log.LogInfo("[OI][wealth] 规则装载自证"
                    + "｜档位=R1/R2/R3"
                    + "｜寡头=R6/R7/R9/R10/R8"
                    + "｜投资=R11/R12/R13"
                    + "｜写入开关 Enabled=" + EconomyConfig.WealthEnabledOn
                    + " Scandal=" + EconomyConfig.OligarchScandalOn
                    + " Probe=" + EconomyConfig.WealthProbeOn
                    + "｜提示：规则只在**回合结算**时执行");
            }
            catch { }
            Log.LogInfo("[OI] 初始化完成。");
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        



        private void OnDestroy()
        {
            try { Bridge.Stop(); } catch { }
            try { EconomyPatches.ArchiveLogForMe("退出"); } catch { }
        }

        
        private void OnApplicationQuit()
        {
            try { EconomyPatches.ArchiveLogForMe("退出quit"); } catch { }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        

        private static bool PendingIzaLocCheck;

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private const string BusOwnerIzaLocPump = "Oikonomia.Plugin.IzaLocPump";

        
        private const int IzaLocPumpDelayFrames = 180;

        private static int _izaLocFrames;

        







        private static bool _reflectCacheResetDone;

        private void ResetReflectTypeCacheAfterLoad()
        {
            if (_reflectCacheResetDone) return;
            _reflectCacheResetDone = true;
            try
            {
                Reflect.ResetCache();
                Log.LogInfo("[OI][refl] ★ 数据装载完成 ⇒ 已清一次类型缓存（⑤Q8）："
                    + "启动期被判成 MISS 而缓存的 null 从这里起**再试一次**");
            }
            catch (Exception e)
            {
                Log.LogWarning("[OI][refl] 清类型缓存失败（已忽略）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        private void InstallIzaLocPump(Harmony harmony)
        {
            if (!PendingIzaLocCheck) return;
            try
            {
                if (harmony == null)
                {
                    PendingIzaLocCheck = false;
                    Log.LogDebug("[OI][izaloc] 无 harmony 实例 ⇒ 跳过批次自检（不影响功能）");
                    return;
                }

                
                
                
                Type pumpType; System.Reflection.MethodInfo pumpM; string pumpName, pumpWhy;
                if (!MainThreadPump.TryFind(out pumpType, out pumpM, out pumpName, out pumpWhy))
                {
                    PendingIzaLocCheck = false;
                    Log.LogWarning("[OI][izaloc] 找不到可用的主线程泵 ⇒ 批次自检在 4.0.0 上暂不可用"
                                   + "（不影响任何游戏功能）。试过：" + pumpWhy);
                    return;
                }

                
                EconomyPatches.BusPost(harmony, BusOwnerIzaLocPump, pumpM, 100,
                    ctx => Post_IzaLocPump());
                Log.LogInfo("[OI][izaloc] 批次自检已挂到主线程泵 " + pumpName + ".Update"
                            + "（" + IzaLocPumpDelayFrames + " 帧后跑一次）");
            }
            catch (Exception e)
            {
                PendingIzaLocCheck = false;
                Log.LogDebug("[OI][izaloc] 泵挂载失败 ⇒ 跳过批次自检（不影响功能）: " + e.GetType().Name);
            }
        }

        



        private void Post_IzaLocPump()
        {
            if (!PendingIzaLocCheck) return;
            if (++_izaLocFrames < IzaLocPumpDelayFrames) return;

            PendingIzaLocCheck = false;
            try { IzaLocCheck.Run(Log); }
            catch (Exception e)
            {
                
                try { Log.LogDebug("[OI][izaloc] 自检异常（已忽略，不影响功能）: " + e.GetType().Name); } catch { }
            }
        }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        private const string BusOwnerLoaderCompatPump = "Oikonomia.Plugin.LoaderCompatPump";

        
        private static bool PendingLoaderCompatRejudge;

        
        private void InstallLoaderCompatPump(Harmony harmony)
        {
            if (!PendingLoaderCompatRejudge) return;
            try
            {
                if (harmony == null)
                {
                    PendingLoaderCompatRejudge = false;
                    Log.LogDebug("[OI][compat] 无 harmony 实例 ⇒ 延迟重判不可用（首次判定保持不变）");
                    return;
                }

                
                Type pumpType; System.Reflection.MethodInfo pumpM; string pumpName, pumpWhy;
                if (!MainThreadPump.TryFind(out pumpType, out pumpM, out pumpName, out pumpWhy))
                {
                    PendingLoaderCompatRejudge = false;
                    Log.LogWarning("[OI][compat] 找不到可用的主线程泵 ⇒ 延迟重判不可用（首次判定保持不变）。试过：" + pumpWhy);
                    return;
                }

                
                EconomyPatches.BusPost(harmony, BusOwnerLoaderCompatPump, pumpM, 100,
                    ctx => Post_LoaderCompatPump());
                Log.LogInfo("[OI][compat] 延迟重判已挂到主线程泵 " + pumpName + ".Update"
                            + "（每 2 秒重探一次、最多 30 次；只在 state 改变时打一行，判到 Coexist 就停）");
            }
            catch (Exception e)
            {
                PendingLoaderCompatRejudge = false;
                Log.LogDebug("[OI][compat] 延迟重判泵挂载失败 ⇒ 跳过（不影响功能）: " + e.GetType().Name);
            }
        }

        




        private void Post_LoaderCompatPump()
        {
            if (!PendingLoaderCompatRejudge) return;
            try
            {
                if (!Suzerain.PatchBus.LoaderCompat.RejudgeTick()) PendingLoaderCompatRejudge = false;
            }
            catch (Exception e)
            {
                
                PendingLoaderCompatRejudge = false;
                try { Log.LogDebug("[OI][compat] 重判异常（已忽略，不影响功能）: " + e.GetType().Name); } catch { }
            }
        }
    }
}
