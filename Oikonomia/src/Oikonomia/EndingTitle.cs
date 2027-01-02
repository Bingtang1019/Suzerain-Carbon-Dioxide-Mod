























using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    internal static class EndingTitle
    {
        internal const string BusOwner = "Oikonomia.EndingTitle";
        private const int BusPrio = 1300;

        
        
        internal const string VarMiracle = "BaseGame.Situation_Economy_Sordland_SordlandMiracle";
        internal const string VarIndicator = "BaseGame.Economy_Indicator";
        internal const string VarBudget = "BaseGame.GovernmentBudget";
        internal const string VarTitle = "BaseGame.Summary_Title";

        
        internal static readonly string[] VarProjects = {
            "BaseGame.Policy_Economy_HighwayProject",
            "BaseGame.Policy_Economy_RailwayProject",
            "BaseGame.Policy_Economy_AirportProject",
            "BaseGame.Policy_Economy_IndustrialZone",
            "BaseGame.Policy_Economy_PortProject",
            "BaseGame.Policy_Economy_AgriculturalZone"
        };

        




        internal static readonly string[] VarTrades = {
            "BaseGame.Situation_Diplomacy_Lespia_Coal_Trade",
            "BaseGame.Situation_Diplomacy_Lespia_Fish_Trade",
            "BaseGame.Situation_Diplomacy_Lespia_Tungsten_Trade",
            "BaseGame.Situation_Diplomacy_Lespia_Wheat_Trade",
            "BaseGame.Situation_Diplomacy_Lespia_SordishPetroleum",
            "BaseGame.Situation_Diplomacy_FTZLespia",
            "BaseGame.Situation_Diplomacy_Valgsland_Coal_Trade",
            "BaseGame.Situation_Diplomacy_Valgsland_Fish_Trade",
            "BaseGame.Situation_Diplomacy_Valgsland_Tungsten_Trade",
            "BaseGame.Situation_Diplomacy_Valgsland_Wheat_Trade",
            "BaseGame.Situation_Diplomacy_FTZValgsland",
            "BaseGame.Situation_Diplomacy_Wehlen_FreeTariffs_Oil",
            "BaseGame.Situation_Diplomacy_Agnolia_Agriculture_Market_Access",
            "BaseGame.Situation_Diplomacy_Rumburg_GasPipeline"
        };

        private static ManualLogSource _log;
        private static bool _installed;
        private static bool _loggedOff;
        private static Assembly _asm;
        private static Type _tVrm;
        private static string _lastNote;
        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();

        private static void L(string s) { try { if (_log != null) _log.LogInfo(s); } catch { } }
        private static void W(string s) { try { if (_log != null) _log.LogWarning(s); } catch { } }
        private static void E(string s) { try { if (_log != null) _log.LogError(s); } catch { } }

        private static void LOnce(string key, string s)
        {
            if (string.Equals(key, _lastNote, StringComparison.Ordinal)) return;
            _lastNote = key;
            L(s);
        }

        private static void WarnOnce(string key, string s) { LOnce("W|" + key, s); }

        
        
        

        internal static void Install(Harmony harmony, Assembly asm, ref int ok, ref int miss)
        {
            if (_installed) return;
            _installed = true;
            try
            {
                if (_log == null) { try { _log = Logger.CreateLogSource("Oikonomia.EndingTitle"); } catch { } }
                if (!EconomyConfig.EndingTitleOn)
                {
                    miss++;
                    if (!_loggedOff)
                    {
                        _loggedOff = true;
                        L("[OI][title] 关闭（cfg [EndingTitle] Enabled=false）⇒ 不挂钩子、不写 Summary_Title、不动字幕");
                    }
                    return;
                }
                if (harmony == null) { miss++; W("[OI][title] ✘ harmony=null ⇒ 不挂钩子"); return; }

                _asm = asm;
                _tVrm = Reflect.FindType(asm, "VeinsRuntimeManager");

                Type tPanel = Reflect.FindType(asm, "CompassPanel");
                if (tPanel == null) { miss++; E("[OI][title] ✘ 反射不到 CompassPanel ⇒ 不挂钩子"); return; }

                MethodInfo mSetup = Reflect.FindMethod(tPanel, "SetupCompass", 0);
                if (mSetup == null) { miss++; E("[OI][title] ✘ 反射不到 CompassPanel.SetupCompass(0) ⇒ 不挂钩子"); return; }

                _busSubs.Add(PatchBus.SubscribePostfix(harmony, BusOwner, mSetup, PatchScope.Any,
                    BusPrio, ctx => OnSetupCompass(ctx)));

                ok++;
                L("[OI][title][install] ✓ 钩子 1/1（CompassPanel.SetupCompass=Postfix）"
                  + "｜写 " + VarTitle + " + 覆写 compassSubtitle｜门=compassTitleData.TitleVariable==\"" + VarTitle + "\""
                  + "｜核=EndingTitleCore（P0..P6 first-match）");
            }
            catch (Exception e)
            {
                miss++;
                try { W("[OI][title] 安装异常（已隔离）：" + e.GetType().Name + ": " + e.Message); } catch { }
            }
        }

        
        
        

        private static void OnSetupCompass(PatchContext ctx)
        {
            try
            {
                if (ctx == null) return;
                object panel = ctx.Instance;
                if (panel == null) return;

                
                
                
                
                string titleVar = TitleVariableOf(panel);
                if (!string.Equals(titleVar, VarTitle, StringComparison.Ordinal))
                {
                    LOnce("skip|" + (titleVar ?? "<null>"),
                        "[OI][title] 跳过（不是索德兰那张 CompassTitleData）：TitleVariable="
                        + (titleVar ?? "<读不到>"));
                    return;
                }

                EndingTitleCore.State s = ReadState();
                EndingTitleCore.Decision d = EndingTitleCore.Decide(s);

                if (d.Text == null)
                {
                    bool unk = d.Rule == EndingTitleCore.RuleUnknown;
                    string key = "eval|" + d.Rule + "|" + Describe(s);
                    if (unk)
                        LOnce(key, "[OI][title] eval rule=unknown ⇒ 读不到变量（不当作 false）⇒ 保留原版｜" + Describe(s));
                    else
                        LOnce(key, "[OI][title] eval rule=none ⇒ 保留原版（原版 16 条称号不动）｜" + Describe(s));
                    return;
                }

                string readback, via;
                bool wrote = WriteTitle(d.Text, out readback, out via);

                string before;
                bool ui = SetSubtitle(panel, d.Text, out before);

                string note = "[OI][title] eval rule=" + d.Rule + " text=\"" + d.Text + "\" wrote="
                              + (wrote ? "true" : "false") + " readback=\"" + (readback ?? "<读不到>") + "\""
                              + " via=" + (via ?? "-")
                              + "｜ui.subtitle=" + (ui ? "覆盖 ok" : "覆盖失败")
                              + "（原=\"" + (before ?? "") + "\"）｜" + Describe(s);
                LOnce("hit|" + d.Rule + "|" + ui + "|" + wrote, note);
            }
            catch (Exception e)
            {
                WarnOnce("cb", "[OI][title] 回调异常（已吞，不影响游戏）：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private static string TitleVariableOf(object panel)
        {
            try
            {
                object data = Reflect.Prop(panel, "compassTitleData");
                if (data == null) return null;
                object props = Reflect.Prop(data, "CompassTitleProperties");
                if (props == null) return null;
                return Reflect.Str(Reflect.Prop(props, "TitleVariable"));
            }
            catch { return null; }
        }

        
        
        

        private static bool? BoolOf(Tri t)
        {
            if (t == Tri.True) return true;
            if (t == Tri.False) return false;
            return null;
        }

        private static EndingTitleCore.State ReadState()
        {
            var s = new EndingTitleCore.State();

            s.Miracle = BoolOf(CfgGuard.FlagTri(VarMiracle));

            bool? six = true;
            for (int i = 0; i < VarProjects.Length; i++)
                six = EndingTitleCore.And(six, BoolOf(CfgGuard.FlagTri(VarProjects[i])));
            s.SixProjects = six;

            s.Indicator = ReadInt(VarIndicator);
            s.Budget = ReadInt(VarBudget);

            int tt = 0, tu = 0;
            for (int i = 0; i < VarTrades.Length; i++)
            {
                Tri t = CfgGuard.FlagTri(VarTrades[i]);
                if (t == Tri.True) tt++;
                else if (t == Tri.Unknown) tu++;
            }
            s.TradeTrue = tt;
            s.TradeUnknown = tu;
            return s;
        }

        
        private static int? ReadInt(string name)
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (!ArticyVars.TryReadScalar(name, out raw, out kind, out pres, out how)) return null;
                int v;
                if (int.TryParse((raw ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return v;
                return null;
            }
            catch { return null; }
        }

        private static string Describe(EndingTitleCore.State s)
        {
            return "state{miracle=" + B(s.Miracle)
                   + " six=" + B(s.SixProjects)
                   + " ind=" + I(s.Indicator)
                   + " trade=" + s.TradeTrue + "真/" + s.TradeUnknown + "读不到"
                   + " budget=" + I(s.Budget) + "}";
        }

        private static string B(bool? v) { return v.HasValue ? (v.Value ? "true" : "false") : "?"; }
        private static string I(int? v) { return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "?"; }

        
        
        

        private static bool WriteTitle(string text, out string readback, out string via)
        {
            readback = null;
            via = null;
            if (string.IsNullOrEmpty(text)) return false;
            try
            {
                if (!ArticyVars.CheckWrite(VarTitle, "EndingTitle"))
                {
                    WarnOnce("checkwrite", "[OI][title] ✘ CheckWrite 拒写 " + VarTitle + " ⇒ 不写变量（只覆写字幕）");
                    return false;
                }

                
                if (_tVrm != null)
                {
                    object r; string why;
                    if (Reflect.TryInvokeStatic(_tVrm, "SetString", new object[] { VarTitle, text }, out r, out why))
                    {
                        readback = ReadBackText();
                        if (string.Equals(readback, text, StringComparison.Ordinal))
                        {
                            via = "VeinsRuntimeManager.SetString";
                            return true;
                        }
                        WarnOnce("setstring|" + readback,
                            "[OI][title] VeinsRuntimeManager.SetString 调用成功但回读不符 want=\"" + text
                            + "\" got=\"" + (readback ?? "<读不到>") + "\" ⇒ 降级到 Lua");
                    }
                    else WarnOnce("setstring|why", "[OI][title] VeinsRuntimeManager.SetString 调用失败：" + why);
                }

                
                string lua = "Variable[\"" + VarTitle + "\"] = \"" + LuaStr(text) + "\";";
                if (OiLua.RunInstant(lua))
                {
                    readback = ReadBackText();
                    if (string.Equals(readback, text, StringComparison.Ordinal))
                    {
                        via = "Lua/RunInstant";
                        return true;
                    }
                }

                WarnOnce("write|" + (readback ?? "-"), "[OI][title] ✘ 写入 " + VarTitle + " 全部通道失败"
                    + "（回读=\"" + (readback ?? "<读不到>") + "\"）");
                return false;
            }
            catch (Exception e)
            {
                WarnOnce("write|ex", "[OI][title] WriteTitle 异常：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }

        private static string ReadBackText()
        {
            try
            {
                string raw, kind, how;
                ArticyVars.Presence pres;
                if (ArticyVars.TryReadScalar(VarTitle, out raw, out kind, out pres, out how)) return raw;
                return null;
            }
            catch { return null; }
        }

        private static string LuaStr(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");
        }

        
        
        

        private static bool SetSubtitle(object panel, string text, out string before)
        {
            before = null;
            try
            {
                object tmp = Reflect.Prop(panel, "compassSubtitle");
                if (tmp == null)
                {
                    WarnOnce("sub|null", "[OI][title] ⚠ compassSubtitle 读不到（TMP 组件为空）⇒ 只写了变量，UI 仍是原版文本");
                    return false;
                }
                before = Reflect.Str(Reflect.Prop(tmp, "text"));
                if (!Reflect.SetPropOrField(tmp, "text", text))
                {
                    WarnOnce("sub|set", "[OI][title] ⚠ compassSubtitle.text 赋值失败（SetPropOrField 返回 false）");
                    return false;
                }
                string after = Reflect.Str(Reflect.Prop(tmp, "text"));
                return string.Equals(after, text, StringComparison.Ordinal);
            }
            catch (Exception e)
            {
                WarnOnce("sub|ex", "[OI][title] SetSubtitle 异常：" + e.GetType().Name + ": " + e.Message);
                return false;
            }
        }
    }
}
