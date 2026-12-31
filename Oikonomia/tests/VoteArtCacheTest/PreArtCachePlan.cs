using System;
using System.Collections.Generic;

namespace VoteArtCacheTest
{
    





















    internal sealed class PreArtCachePlan<T> where T : class
    {
        private readonly Dictionary<string, T> _cache =
            new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _missing =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        internal int Count { get { return _cache.Count; } }

        internal int MissingCount { get { return _missing.Count; } }

        
        internal int Generation { get { return 0; } }

        
        internal int LastSweepDropped { get { return 0; } }

        internal int LastSweepMissingCleared { get { return 0; } }

        internal T Get(string key, Func<T> build)
        {
            T sp;
            if (_cache.TryGetValue(key, out sp)) return sp;
            if (_missing.Contains(key)) return null;
            sp = build == null ? null : build();
            if (sp == null) { _missing.Add(key); return null; }
            _cache[key] = sp;
            return sp;
        }

        internal void Reset()
        {
            _cache.Clear();
            _missing.Clear();
        }
    }
}
