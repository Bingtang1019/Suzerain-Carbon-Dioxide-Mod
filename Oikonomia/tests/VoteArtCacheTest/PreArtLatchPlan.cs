












namespace VoteArtCacheTest
{
    
    internal sealed class PreSkinLatch
    {
        private bool _harvested;

        





        internal bool ShouldHarvest(int aliveNow)
        {
            if (_harvested) return false;
            _harvested = true;      
            return true;
        }

        
        internal void MarkHarvested(int okNow) { }

        internal int Generation { get { return 0; } }
        internal int HarvestedOk { get { return 0; } }
        internal bool Harvested { get { return _harvested; } }
        internal void Reset() { _harvested = false; }
    }

    
    internal sealed class PreCodexLatch<T> where T : class
    {
        private bool _tried;
        private T _sprite;

        internal T Get(System.Func<T> build)
        {
            if (_tried) return _sprite;      
            _tried = true;
            _sprite = build == null ? null : build();
            return _sprite;
        }

        internal void Reset() { _tried = false; _sprite = null; }
    }
}
