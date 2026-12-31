using System;
using System.Collections.Generic;

namespace Oikonomia
{
    
























    internal sealed class VoteArtCache<T> where T : class
    {
        private readonly Dictionary<string, T> _cache;
        private readonly HashSet<string> _missing;
        private readonly Func<T, bool> _alive;
        private string _probeKey;      
        private int _generation;       

        




        internal VoteArtCache(Func<T, bool> alive, IEqualityComparer<string> comparer = null)
        {
            if (alive == null) throw new ArgumentNullException("alive");
            _alive = alive;
            var cmp = comparer ?? StringComparer.OrdinalIgnoreCase;
            _cache = new Dictionary<string, T>(cmp);
            _missing = new HashSet<string>(cmp);
        }

        
        internal int Count { get { return _cache.Count; } }

        
        internal int MissingCount { get { return _missing.Count; } }

        
        internal int Generation { get { return _generation; } }

        
        internal int LastSweepDropped { get; private set; }

        
        internal int LastSweepMissingCleared { get; private set; }

        
        internal void Reset()
        {
            _cache.Clear();
            _missing.Clear();
            _probeKey = null;
        }

        





        internal T Get(string key, Func<T> build, out ArtCacheEvent ev)
        {
            LastSweepDropped = 0;
            LastSweepMissingCleared = 0;
            if (key == null) { ev = ArtCacheEvent.BuildFailed; return null; }

            
            SweepIfStale();

            T v;
            if (_cache.TryGetValue(key, out v))
            {
                
                if (v != null && _alive(v)) { ev = ArtCacheEvent.Hit; return v; }
                _cache.Remove(key);
                _missing.Clear();
                _generation++;
                return BuildOne(key, build, ArtCacheEvent.StaleRebuild, out ev);
            }

            if (_missing.Contains(key)) { ev = ArtCacheEvent.SkippedMissing; return null; }

            return BuildOne(key, build, ArtCacheEvent.Rebuild, out ev);
        }

        
        private T BuildOne(string key, Func<T> build, ArtCacheEvent okEvent, out ArtCacheEvent ev)
        {
            T v = build == null ? null : build();
            if (v == null || !_alive(v))
            {
                _missing.Add(key);
                ev = ArtCacheEvent.BuildFailed;
                return null;
            }
            _cache[key] = v;
            if (_probeKey == null) _probeKey = key;
            ev = okEvent;
            return v;
        }

        



        private void SweepIfStale()
        {
            if (_probeKey == null) return;
            T probe;
            if (!_cache.TryGetValue(_probeKey, out probe)) { _probeKey = null; return; }
            if (probe != null && _alive(probe)) return;
            LastSweepDropped = _cache.Count;
            LastSweepMissingCleared = _missing.Count;
            _cache.Clear();
            _missing.Clear();
            _probeKey = null;
            _generation++;
        }
    }

    
    internal enum ArtCacheEvent
    {
        
        Hit,
        
        Rebuild,
        
        StaleRebuild,
        
        BuildFailed,
        
        SkippedMissing
    }
}
