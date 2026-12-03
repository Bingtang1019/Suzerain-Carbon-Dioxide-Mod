using System;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia.Probe
{
    










































    internal static class ProbeR1
    {
        private const BindingFlags All = BindingFlags.Static | BindingFlags.Instance
                                       | BindingFlags.Public | BindingFlags.NonPublic;

        
        
        

        
        private static ProbeR1Cfg _cfg = new ProbeR1Cfg();

        
        private static volatile bool _killed;

        private static bool _cfgHooked;

        private static Harmony _hA, _hB;
        private static PatchSubscription _subA, _subB;

        
        private sealed class Slot
        {
            public readonly string Tag;      
            public Type Type;
            public MethodInfo Mi;
            public int Hits;                 
            public int OwnCalls;             
            public bool Fired;               
            public bool Busy;                
            public bool ArmVeto;             
            public bool ArmArg;              
            public string ArmFrom;           
            public string ArmTo;             
            public bool VetoHappened;        
            public bool ArgHappened;         
            public Slot(string tag) { Tag = tag; }
        }

        private static readonly Slot A = new Slot("A");
        private static readonly Slot B = new Slot("B");

        
        
        

        


        public static void Install(Assembly asm)
        {
            _cfg = ProbeR1Cfg.Load(CfgPath());
            _killed = _cfg.Kill;

            
            if (_cfg.AllOff)
            {
                ProbeLog.Line("[R1] R-1 写回探针全部关闭（默认）：probeR1A=false probeR1B=false ⇒ 不挂任何钩子");
                ProbeStatus.Record("r1", "skipped", "R-1 写回探针", "probeR1A/probeR1B 均为 false（默认）");
                return;
            }
            if (_cfg.Kill)
            {
                ProbeLog.Mark("[R1] cfg probeR1Kill=true ⇒ 本次不挂任何钩子（kill switch 优先于探针开关）");
                ProbeStatus.Record("r1", "skipped", "R-1 写回探针", "probeR1Kill=true");
                return;
            }

            ProbeLog.Mark("[R1] R-1 写回探针装配：" + _cfg.Summary());
            ProbeLog.Line("[R1] 判据文档：Oikonomia\\docs\\探针-R1写回能力验证-20261119.md"
                          + "（开、看哪几行、判定、复原，全在那一份里）");

            try { HookCfgHotReload(); } catch (Exception e) { ProbeLog.Error("[R1] 挂 kill 热生效失败（不影响自证）：" + e.GetType().Name); }

            if (_cfg.R1A || _cfg.R1Bp) MountA(asm);   
            if (_cfg.R1B) MountB(asm);

            ProbeLog.Mark("[R1] 装配结束：A=" + (_subA != null) + " B=" + (_subB != null)
                          + " ｜ 目标A上的玩法=" + ModeOnTargetA()
                          + "（false = 未挂，原因见上面 [R1] 行；不会静默）");
        }

        
        private static string ModeOnTargetA()
        {
            if (_cfg.R1A && _cfg.R1Bp) return "A(veto+__result) 后接 B'(参数写回)，串行";
            if (_cfg.R1A) return "只有 A(veto+__result)";
            if (_cfg.R1Bp) return "只有 B'(参数写回)";
            return "无";
        }

        private static void MountA(Assembly asm)
        {
            try
            {
                A.Type = FindGameType(asm, "ArticyLuaHelper", "ArticyLuaHelper");
                if (A.Type == null)
                {
                    ProbeLog.Error("[R1][A] 找不到类型 ArticyLuaHelper ⇒ R1-A 不挂（游戏版本差异？先在日志里搜 [R1][A]）");
                    ProbeStatus.Record("r1a", "missing", "ArticyLuaHelper", "类型不存在");
                    return;
                }
                A.Mi = FindIsTrue(A.Type);
                if (A.Mi == null)
                {
                    ProbeLog.Error("[R1][A] ArticyLuaHelper 上找不到 IsTrue(string) → bool ⇒ R1-A 不挂"
                                   + "（实际成员数=" + SafeMethodCount(A.Type) + "）");
                    ProbeStatus.Record("r1a", "missing", "ArticyLuaHelper.IsTrue", "签名不匹配");
                    return;
                }

                
                var refusal = SafeResolve.PatchRefusal(A.Mi);
                if (refusal != null)
                {
                    ProbeLog.Error("[R1][A] 体检拒绝 ⇒ 不挂：" + refusal);
                    ProbeStatus.Record("r1a", "refused", SafeResolve.Describe(A.Mi), refusal);
                    return;
                }

                _hA = new Harmony(ProbePlugin.Guid + ".r1a");
                ProbeTier.Register("r1a", _hA);
                ProbeLog.Line("[R1][A] 目标 = " + SafeResolve.Describe(A.Mi)
                              + " ｜ 程序集=" + AsmName(A.Mi) + " ｜ arity=" + A.Mi.GetParameters().Length
                              + " ｜ 期望 RVA 0x0071ACE0");

                _subA = PatchBus.SubscribeControlPrefix(_hA, "OI.Probe.R1A", A.Mi, PatchScope.Any, 0, OnPrefixA);
                ProbeLog.Mark("[R1][A] 订阅完成（PatchBus ControlPrefix，owner=OI.Probe.R1A，priority=0）");
                ProbeStatus.Record("r1a", "mounted", SafeResolve.Describe(A.Mi), "ControlPrefix 已订阅");
            }
            catch (Exception e)
            {
                ProbeLog.Error("[R1][A] 挂载失败（已吞，游戏继续）：" + e.GetType().Name + " : " + e.Message);
                ProbeStatus.Record("r1a", "failed", "ArticyLuaHelper.IsTrue", e.GetType().Name + " : " + e.Message);
                try { _subA = null; } catch { }
            }
        }

        private static void MountB(Assembly asm)
        {
            try
            {
                B.Type = FindGameType(asm, "PixelCrushers.DialogueSystem.Lua", "Lua");
                if (B.Type == null)
                {
                    ProbeLog.Error("[R1][B] 找不到类型 PixelCrushers.DialogueSystem.Lua ⇒ R1-B 不挂");
                    ProbeStatus.Record("r1b", "missing", "PixelCrushers.DialogueSystem.Lua", "类型不存在");
                    return;
                }
                B.Mi = FindIsTrue(B.Type);
                if (B.Mi == null)
                {
                    ProbeLog.Error("[R1][B] Lua 上找不到 IsTrue(string) → bool ⇒ R1-B 不挂"
                                   + "（实际成员数=" + SafeMethodCount(B.Type) + "；注意该类型有 3 个 IsTrue 重载，"
                                   + "生产 CompanyProbe 也是按 ps.Length==1 && ps[0]==string 过滤的）");
                    ProbeStatus.Record("r1b", "missing", "Lua.IsTrue", "签名不匹配");
                    return;
                }

                var refusal = SafeResolve.PatchRefusal(B.Mi);
                if (refusal != null)
                {
                    ProbeLog.Error("[R1][B] 体检拒绝 ⇒ 不挂：" + refusal);
                    ProbeLog.Line("[R1][B] ★这是**预期**结果（2026-11-19 06:55 真机已验）："
                                  + "PixelCrushers.DialogueSystem 不在 Assembly-CSharp 上 ⇒ 安全层不挂 interop detour。"
                                  + "**不要**为了测 B 去翻 tier=full（0.3.3/0.3.4 两次 AccessViolation 就在这一类）。"
                                  + "参数写回请开 probeR1Bp（同一玩法，落在 Assembly-CSharp 的 ArticyLuaHelper.IsTrue 上）。");
                    ProbeStatus.Record("r1b", "refused", SafeResolve.Describe(B.Mi), refusal);
                    return;
                }

                _hB = new Harmony(ProbePlugin.Guid + ".r1b");
                ProbeTier.Register("r1b", _hB);
                ProbeLog.Line("[R1][B] 目标 = " + SafeResolve.Describe(B.Mi)
                              + " ｜ 程序集=" + AsmName(B.Mi) + " ｜ arity=" + B.Mi.GetParameters().Length
                              + " ｜ 生产同族（CompanyProbe.Pre_SpyIsTrue）");

                _subB = PatchBus.SubscribeControlPrefix(_hB, "OI.Probe.R1B", B.Mi, PatchScope.Any, 0, OnPrefixB);
                ProbeLog.Mark("[R1][B] 订阅完成（PatchBus ControlPrefix，owner=OI.Probe.R1B，priority=0）");
                ProbeStatus.Record("r1b", "mounted", SafeResolve.Describe(B.Mi), "ControlPrefix 已订阅");
            }
            catch (Exception e)
            {
                ProbeLog.Error("[R1][B] 挂载失败（已吞，游戏继续）：" + e.GetType().Name + " : " + e.Message);
                ProbeStatus.Record("r1b", "failed", "Lua.IsTrue", e.GetType().Name + " : " + e.Message);
                try { _subB = null; } catch { }
            }
        }

        
        
        

        



        private static void OnPrefixA(PatchContext ctx)
        {
            if (!_cfg.R1A && !_cfg.R1Bp) return;                     
            if (_killed) return;
            try { StepA(ctx); }
            catch (Exception e) { Trip(A, e); }
        }

        
        private static void OnPrefixB(PatchContext ctx)
        {
            if (!_cfg.R1B) return;                                  
            if (_killed) return;
            try { StepB(ctx); }
            catch (Exception e) { Trip(B, e); }
        }

        

        private static void StepA(PatchContext ctx)
        {
            if (ctx == null) return;
            Interlocked.Increment(ref A.Hits);
            string arg = ArgAt(ctx, 0);

            
            if (A.ArmVeto && string.Equals(arg, A.ArmFrom, StringComparison.Ordinal))
            {
                A.ArmVeto = false;                                  
                A.VetoHappened = true;
                ctx.Skip = true;                                    
                ctx.Result = true;                                  
                ProbeLog.Mark("[R1][A][①] veto 发生：arg=" + Q(arg) + " ⇒ ctx.Skip=true, ctx.Result=true"
                              + "（命中#" + A.Hits + "）");
                return;
            }

            
            if (A.ArmArg && string.Equals(arg, A.ArmFrom, StringComparison.Ordinal))
            {
                A.ArmArg = false;                                   
                A.ArgHappened = true;
                if (ctx.Args == null || ctx.Args.Length < 1)
                {
                    ProbeLog.Error("[R1][Bp] 参数写回失败：总线给的 Args 为空（长度="
                                   + (ctx.Args == null ? "null" : ctx.Args.Length.ToString()) + "）⇒ 本次不计入");
                    return;
                }
                ctx.Args[0] = A.ArmTo;                              
                ProbeLog.Mark("[R1][Bp][①] 参数写回发生：__0 " + Q(arg) + " → " + Q(A.ArmTo)
                              + "（不 veto，原方法照常跑；命中#" + A.Hits + "）");
                return;
            }

            
            if (A.Fired || A.Busy) return;
            A.Busy = true;
            A.Fired = true;
            ProbeLog.Mark("[R1][A] ★命中#1（来源=游戏，arg=" + Q(arg) + "）⇒ 就地自证；本轮玩法="
                          + ModeOnTargetA() + "（嵌套深度 ≤ 2，跑完永久放行）");
            try
            {
                if (_cfg.R1A) SelfTestA();          
                if (_cfg.R1Bp) SelfTestBp();        
            }
            catch (Exception e) { ProbeLog.Error("[R1][A] 自证异常（已吞）：" + e.GetType().Name + " : " + e.Message); }
            finally { A.Busy = false; }
        }

        private static void SelfTestA()
        {
            string ef = _cfg.ExprFalse, et = _cfg.ExprTrue;

            
            object b1 = Call(A, ef);
            object b2 = Call(A, et);
            bool instrumentOk = IsBool(b1, false) && IsBool(b2, true);
            ProbeLog.Mark("[R1][A] 基线：arg=" + Q(ef) + " → " + Show(b1)
                          + " ｜ arg=" + Q(et) + " → " + Show(b2)
                          + (instrumentOk ? "  ✓ 仪器有效（引擎认得这两个表达式）"
                                          : "  ✗ 仪器无效"));
            if (!instrumentOk)
            {
                ProbeLog.Error("[R1][A] ★判定 A = 不可判定：基线不符合预期 ⇒ 本次结论一律作废。"
                               + "先确认 cfg 的 probeR1ExprFalse/True 没被改坏（默认 \"1 == 2\" / \"1 == 1\"），"
                               + "以及这个目标的返回类型确实是 bool。");
                ProbeStatus.Record("r1a", "inconclusive", "ArticyLuaHelper.IsTrue", "基线不符合预期");
                return;
            }

            
            A.VetoHappened = false;
            A.ArmFrom = ef;
            A.ArmTo = null;
            A.ArmVeto = true;
            object r = Call(A, ef);
            bool got = IsBool(r, true);

            ProbeLog.Mark("[R1][A][①] veto 发生 = " + YesNo(A.VetoHappened) + "（总线 ctx.Skip=true）");
            ProbeLog.Mark("[R1][A][②] 写回值 = true（总线 ctx.Result=true）");
            ProbeLog.Mark("[R1][A][③] 调用方拿到 = " + Show(r)
                          + (got ? "  ⇒ 与写回值一致 ✓" : "  ⇒ 与写回值不一致 ✗"));

            if (!A.VetoHappened)
            {
                ProbeLog.Error("[R1][A] ★判定 A = 通道未命中：探针自己的调用没有经过 detour"
                               + "（patch 声称成功、但自调用拿不到回调）⇒ 这一条不成立，"
                               + "详见 docs 判断表 D 行");
                ProbeStatus.Record("r1a", "miss", "ArticyLuaHelper.IsTrue", "自调用未命中 detour");
                return;
            }
            if (got)
            {
                ProbeLog.Mark("[R1][A] ★判定 A = 支持：IL2CPP 上控制流 Prefix 的 veto + ref bool __result 写回"
                              + "**整条链生效**（调用方拿到 true，而原方法对该表达式只可能返回 false）");
                ProbeStatus.Record("r1a", "ok", "ArticyLuaHelper.IsTrue", "veto + ref __result 全生效");
            }
            else
            {
                ProbeLog.Error("[R1][A] ★判定 A = 部分支持：veto 生效、但 ref bool __result **没落地**"
                               + "（调用方拿到 " + Show(r) + "，等于原方法的真值）⇒ A1/A2 在 IL2CPP 上不可用，"
                               + "详见 docs 判断表 C 行");
                ProbeStatus.Record("r1a", "partial", "ArticyLuaHelper.IsTrue", "veto 生效但 __result 未写回");
            }
        }

        

        









        private static void SelfTestBp()
        {
            string ef = _cfg.ExprFalse, et = _cfg.ExprTrue;

            object b0 = Call(A, ef);
            bool instrumentOk = IsBool(b0, false);
            ProbeLog.Mark("[R1][Bp] 基线：arg=" + Q(ef) + " → " + Show(b0)
                          + (instrumentOk ? "  ✓ 仪器有效（真值应为 false）" : "  ✗ 仪器无效"));
            if (!instrumentOk)
            {
                ProbeLog.Error("[R1][Bp] ★判定 B' = 不可判定：基线不符合预期 ⇒ 本次结论作废。");
                ProbeStatus.Record("r1bp", "inconclusive", "ArticyLuaHelper.IsTrue", "基线不符合预期");
                return;
            }

            
            A.ArgHappened = false;
            A.ArmFrom = ef; A.ArmTo = et; A.ArmArg = true;
            object f1 = Call(A, ef);
            bool fwd = IsBool(f1, true);
            ProbeLog.Mark("[R1][Bp][①] 正向写回发生 = " + YesNo(A.ArgHappened)
                          + " ｜ [②] 原方法返回 = " + Show(f1)
                          + "（若它仍看到旧参数 " + Q(ef) + "，必然返回 false）");

            
            A.ArgHappened = false;
            A.ArmFrom = et; A.ArmTo = ef; A.ArmArg = true;
            object f2 = Call(A, et);
            bool rev = IsBool(f2, false);
            ProbeLog.Mark("[R1][Bp][①] 反向写回发生 = " + YesNo(A.ArgHappened)
                          + " ｜ [②] 原方法返回 = " + Show(f2)
                          + "（若它仍看到旧参数 " + Q(et) + "，必然返回 true）");

            if (fwd && rev)
            {
                ProbeLog.Mark("[R1][Bp] ★判定 B' = 支持：ref object __0 写回后**原方法真的读到新参数**"
                              + "（正向 true + 反向 false，两个方向都翻过来了 ⇒ 排除「恒真/恒假」伪故障）"
                              + " ⇒ A3 在 IL2CPP + Assembly-CSharp 上可用");
                ProbeStatus.Record("r1bp", "ok", "ArticyLuaHelper.IsTrue", "参数写回双向生效（Assembly-CSharp）");
            }
            else if (!fwd && !rev)
            {
                ProbeLog.Error("[R1][Bp] ★判定 B' = 不支持：两个方向都没翻（正向 " + Show(f1) + " / 反向 "
                               + Show(f2) + "）⇒ 原方法读到的仍是旧参数，ref object __0 写回在 IL2CPP 上不落地");
                ProbeStatus.Record("r1bp", "fail", "ArticyLuaHelper.IsTrue", "参数写回未生效");
            }
            else
            {
                ProbeLog.Error("[R1][Bp] ★判定 B' = 异常：只有一个方向翻了（正向 " + Show(f1) + " / 反向 "
                               + Show(f2) + "）⇒ 既不是成功也不是失败，更可能是目标被别的补丁改过返回值"
                               + " ⇒ 请在 Oikonomia 的 [Company] Probe=false（默认）下重跑一次");
                ProbeStatus.Record("r1bp", "weird", "ArticyLuaHelper.IsTrue", "单向翻转");
            }
        }

        

        private static void StepB(PatchContext ctx)
        {
            if (ctx == null) return;
            Interlocked.Increment(ref B.Hits);
            string arg = ArgAt(ctx, 0);

            
            if (B.ArmArg && string.Equals(arg, B.ArmFrom, StringComparison.Ordinal))
            {
                B.ArmArg = false;
                B.ArgHappened = true;
                if (ctx.Args == null || ctx.Args.Length < 1)
                {
                    ProbeLog.Error("[R1][B] 参数写回失败：总线给的 Args 为空（长度="
                                   + (ctx.Args == null ? "null" : ctx.Args.Length.ToString()) + "）⇒ 本次不计入");
                    return;
                }
                ctx.Args[0] = B.ArmTo;                              
                ProbeLog.Mark("[R1][B][①] 参数写回发生：__0 " + Q(arg) + " → " + Q(B.ArmTo)
                              + "（不 veto，原方法照常跑；命中#" + B.Hits + "）");
                return;
            }

            if (B.Fired || B.Busy) return;
            B.Busy = true;
            B.Fired = true;
            ProbeLog.Mark("[R1][B] ★命中#1（来源=游戏，arg=" + Q(arg) + "）⇒ 就地自证一次（嵌套深度 ≤ 2，跑完永久放行）");
            try { SelfTestB(); }
            catch (Exception e) { ProbeLog.Error("[R1][B] 自证异常（已吞）：" + e.GetType().Name + " : " + e.Message); }
            finally { B.Busy = false; }
        }

        private static void SelfTestB()
        {
            string ef = _cfg.ExprFalse, et = _cfg.ExprTrue;

            object b0 = Call(B, ef);
            bool instrumentOk = IsBool(b0, false);
            ProbeLog.Mark("[R1][B] 基线：arg=" + Q(ef) + " → " + Show(b0)
                          + (instrumentOk ? "  ✓ 仪器有效（真值应为 false）" : "  ✗ 仪器无效"));
            if (!instrumentOk)
            {
                ProbeLog.Error("[R1][B] ★判定 B = 不可判定：基线不符合预期 ⇒ 本次结论作废。");
                ProbeStatus.Record("r1b", "inconclusive", "Lua.IsTrue", "基线不符合预期");
                return;
            }

            
            B.ArgHappened = false;
            B.ArmFrom = ef; B.ArmTo = et; B.ArmArg = true;
            object f1 = Call(B, ef);
            bool fwd = IsBool(f1, true);
            ProbeLog.Mark("[R1][B][①] 正向写回发生 = " + YesNo(B.ArgHappened)
                          + " ｜ [②] 原方法返回 = " + Show(f1)
                          + "（若它仍看到旧参数 " + Q(ef) + "，必然返回 false）");

            
            B.ArgHappened = false;
            B.ArmFrom = et; B.ArmTo = ef; B.ArmArg = true;
            object f2 = Call(B, et);
            bool rev = IsBool(f2, false);
            ProbeLog.Mark("[R1][B][①] 反向写回发生 = " + YesNo(B.ArgHappened)
                          + " ｜ [②] 原方法返回 = " + Show(f2)
                          + "（若它仍看到旧参数 " + Q(et) + "，必然返回 true）");

            if (fwd && rev)
            {
                ProbeLog.Mark("[R1][B] ★判定 B = 支持：ref object __0 写回后**原方法真的读到新参数**"
                              + "（正向 true + 反向 false，两个方向都翻过来了 ⇒ 排除「恒真/恒假」伪故障）");
                ProbeStatus.Record("r1b", "ok", "Lua.IsTrue", "参数写回双向生效");
            }
            else if (!fwd && !rev)
            {
                ProbeLog.Error("[R1][B] ★判定 B = 不支持：两个方向都没翻（正向 " + Show(f1) + " / 反向 "
                               + Show(f2) + "）⇒ 原方法读到的仍是旧参数，ref object __0 写回在 IL2CPP 上不落地");
                ProbeStatus.Record("r1b", "fail", "Lua.IsTrue", "参数写回未生效");
            }
            else
            {
                ProbeLog.Error("[R1][B] ★判定 B = 异常：只有一个方向翻了（正向 " + Show(f1) + " / 反向 "
                               + Show(f2) + "）⇒ 不是「写回成功」也不是「写回失败」，"
                               + "更可能是目标被别的补丁改过返回值 ⇒ 请在 [Company] Probe=false 下重跑一次");
                ProbeStatus.Record("r1b", "weird", "Lua.IsTrue", "单向翻转");
            }
        }

        
        
        

        
        private static object Call(Slot st, string expr)
        {
            if (st == null || st.Mi == null) return null;
            try
            {
                Interlocked.Increment(ref st.OwnCalls);
                return st.Mi.Invoke(null, new object[] { expr });
            }
            catch (TargetInvocationException e)
            {
                var inner = e.InnerException ?? e;
                ProbeLog.Error("[R1][" + st.Tag + "] 自调用抛异常：" + inner.GetType().Name
                               + " : " + inner.Message);
                return null;
            }
            catch (Exception e)
            {
                ProbeLog.Error("[R1][" + st.Tag + "] 自调用抛异常：" + e.GetType().Name + " : " + e.Message);
                return null;
            }
        }

        
        private static void Trip(Slot st, Exception e)
        {
            try
            {
                ProbeLog.Error("[R1][" + st.Tag + "] 钩子体抛异常 ⇒ 立即自我放行（异常绝不外泄）："
                               + e.GetType().Name + " : " + e.Message);
                ProbeStatus.Record("r1" + st.Tag.ToLowerInvariant(), "tripped", st.Tag,
                                   "运行期异常 → 全部放行：" + e.GetType().Name);
            }
            catch { }
            _killed = true;
            DisposeSubs();
        }

        private static void DisposeSubs()
        {
            try { if (_subA != null) { _subA.Dispose(); _subA = null; } } catch { }
            try { if (_subB != null) { _subB.Dispose(); _subB = null; } } catch { }
        }

        
        public static void Dispose()
        {
            _killed = true;
            DisposeSubs();
            if (_cfgHooked)
            {
                try { ProbeTier.ConfigRawChanged -= OnConfigRaw; } catch { }
                _cfgHooked = false;
            }
            ProbeLog.Mark("[R1] 已 Dispose：两条订阅摘掉 ⇒ 之后一律放行（detour 仍在，PatchBus 刻意不 Unpatch）");
        }

        private static void KillNow(string why)
        {
            if (_killed) return;
            _killed = true;
            DisposeSubs();
            ProbeLog.Mark("[R1] ★kill switch 生效（" + why + "）：两条订阅已 Dispose ⇒ 之后一律放行；"
                          + "detour 不拆（PatchBus 既有设计），但恒返回 true、零副作用");
        }

        

        private static void HookCfgHotReload()
        {
            if (_cfgHooked) return;
            ProbeTier.ConfigRawChanged += OnConfigRaw;
            _cfgHooked = true;
        }

        private static void OnConfigRaw(string raw)
        {
            try
            {
                if (raw == null) return;
                var c = ProbeR1Cfg.Parse(raw);
                if (c.Kill)
                {
                    _cfg = c;
                    KillNow("cfg probeR1Kill=true");
                }
            }
            catch { }
        }

        
        
        

        private static string CfgPath()
        {
            try { return System.IO.Path.Combine(ProbeLog.Dir, "oi-probe.json"); }
            catch { return null; }
        }

        


        private static Type FindGameType(Assembly asm, string fullName, string simpleName)
        {
            try
            {
                var t = SafeResolve.FindType(fullName);
                if (t != null) return t;
            }
            catch { }
            try
            {
                if (asm != null)
                {
                    var t = asm.GetType(fullName, false);
                    if (t != null) return t;
                    foreach (var x in asm.GetTypes())
                    {
                        if (x != null && x.Name == simpleName) return x;
                    }
                }
            }
            catch { }
            return null;
        }

        
        private static MethodInfo FindIsTrue(Type t)
        {
            try
            {
                foreach (var m in t.GetMethods(All))
                {
                    if (m == null || m.Name != "IsTrue") continue;
                    if (m.ReturnType != typeof(bool)) continue;
                    if (m.IsGenericMethodDefinition) continue;
                    var ps = m.GetParameters();
                    if (ps.Length != 1) continue;
                    if (ps[0].ParameterType != typeof(string)) continue;
                    return m;
                }
            }
            catch (Exception e)
            {
                ProbeLog.Error("[R1] 反射枚举 IsTrue 失败：" + e.GetType().Name + " : " + e.Message);
            }
            return null;
        }

        private static int SafeMethodCount(Type t)
        {
            try { return t.GetMethods(All).Length; } catch { return -1; }
        }

        private static string AsmName(MethodInfo mi)
        {
            try { return mi.DeclaringType == null ? "?" : mi.DeclaringType.Assembly.GetName().Name; }
            catch { return "?"; }
        }

        private static string ArgAt(PatchContext ctx, int i)
        {
            try
            {
                if (ctx != null && ctx.Args != null && i >= 0 && i < ctx.Args.Length)
                    return ctx.Args[i] as string;
            }
            catch { }
            return null;
        }

        private static bool IsBool(object v, bool want)
        {
            return v is bool && (bool)v == want;
        }

        private static string Show(object v)
        {
            if (v == null) return "<null>";
            if (v is bool) return ((bool)v) ? "true" : "false";
            return v.GetType().Name + "(" + Q(v.ToString()) + ")";
        }

        private static string YesNo(bool b) { return b ? "YES" : "NO"; }

        
        private static string Q(string s)
        {
            if (s == null) return "<null>";
            var sb = new System.Text.StringBuilder(s.Length + 2);
            sb.Append('"');
            for (int i = 0; i < s.Length && i < 60; i++)
            {
                char ch = s[i];
                if (ch == '\n') sb.Append("\\n");
                else if (ch == '\r') sb.Append("\\r");
                else if (ch == '\t') sb.Append("\\t");
                else if (ch < ' ') sb.Append('?');
                else sb.Append(ch);
            }
            if (s.Length > 60) sb.Append("…");
            sb.Append('"');
            return sb.ToString();
        }

        
        public static string Describe()
        {
            return "R1A=" + (_subA != null) + " A(hits=" + A.Hits + ",own=" + A.OwnCalls + ",fired=" + A.Fired + ")"
                 + " ｜ R1B=" + (_subB != null) + " B(hits=" + B.Hits + ",own=" + B.OwnCalls + ",fired=" + B.Fired + ")"
                 + " ｜ killed=" + _killed;
        }
    }
}
