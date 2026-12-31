using System;

namespace Oikonomia
{
    























    internal sealed class ArtHarvestLatch
    {
        private bool _harvested;      
        private int _harvestedOk;     
        private int _generation;      

        
        internal bool Harvested { get { return _harvested; } }

        
        internal int HarvestedOk { get { return _harvestedOk; } }

        
        internal int Generation { get { return _generation; } }

        
        internal void Reset()
        {
            _harvested = false;
            _harvestedOk = 0;
            _generation = 0;
        }

        







        internal bool ShouldHarvest(int aliveNow)
        {
            if (!_harvested) return true;              
            if (_harvestedOk <= 0) return false;       
            if (aliveNow >= _harvestedOk) return false; 

            
            _harvested = false;
            _generation++;
            return true;
        }

        



        internal void MarkHarvested(int okNow)
        {
            _harvested = true;
            _harvestedOk = okNow < 0 ? 0 : okNow;
        }
    }
}
