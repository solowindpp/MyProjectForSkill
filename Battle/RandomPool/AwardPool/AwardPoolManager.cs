using QkFramework.Utils;
using System.Collections.Generic;
using NXII.Battle.Scenes;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;

namespace NXII.Battle.RandomPool.AwardPool
{
    public class AwardPoolManager
    {
        private Dictionary<int, AwardRandomPool> _pools = new Dictionary<int, AwardRandomPool>();
        [Inject] private IMDBSystem MdbSystem { get; set; }

        public void OnInit()
        {
            foreach (var element in _pools)
            {
                element.Value.Release();
            }

            _pools.Clear();
        }

        public void AddItem(Configs.AwardPool awardPool)
        {
            if (!_pools.TryGetValue(awardPool.PoolID, out AwardRandomPool pool))
            {
                pool = new AwardRandomPool(awardPool.PoolID, awardPool.IsPercentage);
                this._pools.Add(awardPool.PoolID, pool);
            }

            pool.AddItem(awardPool);
        }

        public void RemoveItem(int poolId, int id)
        {
            if (_pools.TryGetValue(poolId, out AwardRandomPool pool))
            {
                pool.RemoveItem(id);
            }
        }

        public Configs.AwardPool DrawOne(int poolId)
        {
            if (_pools.TryGetValue(poolId, out AwardRandomPool pool))
            {
                return pool.DrawOne();
            }

            return null;
        }

        public List<Configs.AwardPool> DrawN(int poolId, int count)
        {
            if (_pools.TryGetValue(poolId, out AwardRandomPool pool))
            {
                return pool.DrawN(count);
            }

            return null;
        }
    }
}
