using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Suzerain.PatchBus;

namespace Oikonomia
{
    































    internal static class NewsIndexFix
    {
        internal const string BusOwner = "Oikonomia.NewsIndexFix";

        
        private const string Marker = "OI_News_Mtfc1953";

        private static ManualLogSource _log;
        private static MethodInfo _mAssign;      
        private static MethodInfo _mGetNewsData; 
        

        private static readonly List<IDisposable> _busSubs = new List<IDisposable>();
        private static bool _resolveLogged;
        private static int _assignedTotal;
        private static int _scannedTotal;
        private static bool _failLogged;
        
        private static bool _shapeWarned;

        


        internal static void Install(Harmony harmony, Assembly asm, ManualLogSource log, ref int ok, ref int miss)
        {
            _log = log;

            Type tPanel = Reflect.FindType(asm, "NewsPanel");
            if (tPanel == null) { miss++; _log.LogWarning("[OI][newsidx] NewsPanel 类型找不到 ⇒ 跳过（不影响其它功能）"); return; }

            MethodInfo mSetup = Reflect.FindMethod(tPanel, "Setup", 0);
            if (mSetup == null)
            {
                miss++;
                _log.LogWarning("[OI][newsidx] NewsPanel.Setup() 找不到 ⇒ 跳过");
                return;
            }

            
            Type tNews = Reflect.FindType(asm, "News");
            Type tNewsData = Reflect.FindType(asm, "NewsData");
            if (tNews == null || tNewsData == null)
            {
                miss++;
                _log.LogWarning("[OI][newsidx] News / NewsData 类型找不到（News=" + (tNews == null ? "✗" : "✓")
                                + " NewsData=" + (tNewsData == null ? "✗" : "✓") + "）⇒ 跳过");
                return;
            }

            _mAssign = tNews.GetMethod("AssignArticleIndex",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                null, new[] { tNewsData }, null);
            if (_mAssign == null)
            {
                miss++;
                _log.LogWarning("[OI][newsidx] News.AssignArticleIndex(NewsData) 找不到 ⇒ 跳过（4.0.0 形状变了？）");
                return;
            }

            Type tEdm = Reflect.FindType(asm, "EntityDataManager");
            _mGetNewsData = tEdm == null ? null : tEdm.GetMethod("get_NewsData",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null, Type.EmptyTypes, null);
            if (_mGetNewsData == null)
            {
                miss++;
                _log.LogWarning("[OI][newsidx] EntityDataManager.get_NewsData() 找不到 ⇒ 跳过");
                return;
            }

            try
            {
                _busSubs.Add(PatchBus.SubscribePrefixReadOnly(harmony, BusOwner, mSetup, PatchScope.Any, BusPrio,
                    ctx => OnSetup()));
                ok++;
                _log.LogInfo("[OI][newsidx] mounted NewsPanel.Setup prefix（p" + BusPrio + "）"
                             + "｜赋号方法=News.AssignArticleIndex(NewsData)｜扫描=EntityDataManager.get_NewsData()");
            }
            catch (Exception e)
            {
                miss++;
                _log.LogWarning("[OI][newsidx] 订阅 NewsPanel.Setup 失败：" + e.GetType().Name + ": " + e.Message);
            }
        }

        
        private const int BusPrio = 100;

        
        private static void OnSetup()
        {
            try
            {
                object list = _mGetNewsData.Invoke(null, null);
                if (list == null) return;

                
                
                
                
                
                
                
                
                
                
                
                
                
                int n = Reflect.ListCount(list);
                MethodInfo getItem = n >= 0 ? FindIntIndexer(list) : null;
                IEnumerable en = getItem == null ? (list as IEnumerable) : null;
                if (getItem == null && en == null)
                {
                    if (!_shapeWarned)
                    {
                        _shapeWarned = true;
                        _log.LogWarning("[OI][newsidx] get_NewsData() 返回的对象既取不到 Count（=" + n
                                        + "）也没有 int 索引器，也不是 IEnumerable（类型="
                                        + (list.GetType() == null ? "?" : list.GetType().Name)
                                        + "）⇒ 无法扫描 ⇒ 本次不赋号（这不是「没问题」，请回报）");
                    }
                    return;
                }

                int scanned = 0, ours = 0, assigned = 0;
                if (getItem != null)
                {
                    for (int i = 0; i < n; i++)
                    {
                        object nd;
                        try { nd = getItem.Invoke(list, new object[] { i }); }
                        catch { continue; }
                        AssignOne(nd, ref scanned, ref ours, ref assigned);
                    }
                }
                else
                {
                    foreach (object nd in en) AssignOne(nd, ref scanned, ref ours, ref assigned);
                }

                _scannedTotal += scanned;
                _assignedTotal += assigned;

                
                if (assigned > 0 || !_resolveLogged)
                {
                    _resolveLogged = true;
                    _log.LogInfo("[OI][newsidx] NewsPanel.Setup 前扫描：总数=" + scanned
                                 + " 我们=" + ours + " 本次赋号=" + assigned
                                 + "（累计赋号=" + _assignedTotal + "）");
                }
            }
            catch (Exception e)
            {
                if (!_failLogged)
                {
                    _failLogged = true;
                    _log.LogWarning("[OI][newsidx] 赋号异常（已吞，游戏不受影响）：" + e.GetType().Name + ": " + e.Message);
                }
            }
        }

        
        private static MethodInfo FindIntIndexer(object list)
        {
            try
            {
                var t = list.GetType();
                var m = t.GetMethod("get_Item", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                    null, new[] { typeof(int) }, null);
                if (m != null) return m;
                foreach (var cand in t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (cand == null || cand.Name != "get_Item") continue;
                    var ps = cand.GetParameters();
                    if (ps.Length == 1 && ps[0].ParameterType == typeof(int)) return cand;
                }
            }
            catch { }
            return null;
        }

        
        private static void AssignOne(object nd, ref int scanned, ref int ours, ref int assigned)
        {
            if (nd == null) return;
            scanned++;

            string name = Reflect.Str(Reflect.Prop(nd, "NameInDatabase"));
            if (string.IsNullOrEmpty(name) || name.IndexOf(Marker, StringComparison.Ordinal) < 0) return;
            ours++;

            
            object props = Reflect.Prop(nd, "NewsProperties");
            if (props == null) return;
            object idxv = Reflect.Prop(props, "Index");
            int idx;
            try { idx = idxv == null ? -1 : Convert.ToInt32(idxv); } catch { return; }

            if (idx >= 0) return;   

            try
            {
                _mAssign.Invoke(null, new[] { nd });
                assigned++;
            }
            catch (Exception e)
            {
                if (!_failLogged)
                {
                    _failLogged = true;
                    _log.LogWarning("[OI][newsidx] AssignArticleIndex 抛了（只记一次）："
                                    + e.GetType().Name + ": " + e.Message);
                }
            }
        }
    }
}
