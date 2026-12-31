using System;
using BepInEx.Logging;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oikonomia
{
    






















    internal static class VoteHoverFx
    {
        private static ManualLogSource _log;
        private static int _warned;

        internal static void Install(ManualLogSource log) { _log = log; _warned = 0; }

        
        
        
        
        private static readonly System.Collections.Generic.List<State> _states =
            new System.Collections.Generic.List<State>();

        
        internal static int StateCount { get { return _states.Count; } }

        
        internal static void Clear() { _states.Clear(); }

        



        internal static int ResetAll()
        {
            int n = 0;
            for (int i = 0; i < _states.Count; i++)
            {
                var st = _states[i];
                if (st == null || !st.On) continue;
                try { st.Apply(false); n++; } catch { }
            }
            return n;
        }

        
        internal sealed class State
        {
            internal Image Ring;
            internal RectTransform ScaleRoot;
            internal RectTransform ScaleIcon;
            internal Action<bool> OnHover;
            internal bool On;

            


            internal void Apply(bool on)
            {
                On = on;
                try
                {
                    if (Ring != null && Ring.enabled != on) Ring.enabled = on;
                }
                catch (Exception e) { Warn("圈开关失败：" + e.Message); }
                try
                {
                    if (ScaleRoot != null)
                        ScaleRoot.localScale = on
                            ? new Vector3(VoteHoverPlan.BackgroundMaxScale, VoteHoverPlan.BackgroundMaxScale, 1f)
                            : new Vector3(1f, 1f, 1f);
                }
                catch (Exception e) { Warn("按钮缩放失败：" + e.Message); }
                try
                {
                    if (ScaleIcon != null)
                    {
                        float k = on ? VoteHoverPlan.TextLocalScale : 1f;
                        ScaleIcon.localScale = new Vector3(k, k, 1f);
                    }
                }
                catch (Exception e) { Warn("文字缩放失败：" + e.Message); }
                try
                {
                    var cb = OnHover;
                    if (cb != null) cb(on);
                }
                catch (Exception e) { Warn("悬停回调失败：" + e.Message); }
            }
        }

        




        internal static State Attach(RectTransform host, Image ring, RectTransform scaleRoot,
            RectTransform scaleIcon, Action<bool> onHover)
        {
            if (host == null) return null;
            try
            {
                var go = host.gameObject;
                EventTrigger et = null;
                try { et = go.GetComponent<EventTrigger>(); } catch { }
                if (et == null)
                {
                    try { et = go.AddComponent<EventTrigger>(); }
                    catch (Exception e)
                    {
                        Warn("AddComponent<EventTrigger> 失败，改走 Il2CppType：" + (e.InnerException ?? e).Message);
                    }
                }
                if (et == null)
                {
                    try { et = go.AddComponent(Il2CppType.From(typeof(EventTrigger))) as EventTrigger; } catch { }
                }
                if (et == null) { Warn("挂不上 EventTrigger（" + host.name + "）⇒ 该按钮没有悬停特效"); return null; }

                var st = new State { Ring = ring, ScaleRoot = scaleRoot, ScaleIcon = scaleIcon, OnHover = onHover };
                bool a = AddTrigger(et, EventTriggerType.PointerEnter, st, true, host.name);
                bool b = AddTrigger(et, EventTriggerType.PointerExit, st, false, host.name);
                st.Apply(false);   
                try { _states.Add(st); } catch { }   
                if (!a || !b) Warn("悬停事件只接上了一条（" + host.name + "）enter=" + a + " exit=" + b);
                return st;
            }
            catch (Exception e)
            {
                Warn("Attach(" + host.name + ") 异常（已吞）：" + e.GetType().Name + " " + e.Message);
                return null;
            }
        }

        private static bool AddTrigger(EventTrigger et, EventTriggerType type, State st, bool on, string who)
        {
            try
            {
                var entry = new EventTrigger.Entry();
                entry.eventID = type;
                UnityEngine.Events.UnityAction<BaseEventData> act =
                    new Action<BaseEventData>(delegate (BaseEventData _) { st.Apply(on); });
                entry.callback.AddListener(act);
                et.triggers.Add(entry);
                return true;
            }
            catch (Exception e)
            {
                Warn("AddTrigger(" + type + " · " + who + ") 失败：" + (e.InnerException ?? e).GetType().Name
                    + " " + (e.InnerException ?? e).Message);
                return false;
            }
        }

        private static void Warn(string msg)
        {
            try
            {
                if (_warned++ < 20 && _log != null) _log.LogWarning("[OI][voteui][hover] " + msg);
            }
            catch { }
        }
    }
}
