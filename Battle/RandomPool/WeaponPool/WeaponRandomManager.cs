using NXII.Configs;
using QkFramework.Utils;
using System.Collections.Generic;

namespace NXII.Battle.RandomPool
{
    public class WeaponRandomManager : SingletonClass<WeaponRandomManager>
    {
        // 灵魂配件随机池,0包含所有的灵魂配件,后面index对应不同品质的灵魂配件
        private List<WeaponRandomPool> _pools = new List<WeaponRandomPool>();

        private Dictionary<int, WeaponRandomElement> _allWeaponElements =
            new Dictionary<int, WeaponRandomElement>();

        private ProbabilityRandomPool _probabilityPool = new ProbabilityRandomPool("WeaponProbabilityPool");

        public void OnInit(int maxLv)
        {
            // 初始化随机池
            for (int i = 0; i < maxLv; i++)
            {
                _pools.Add(new WeaponRandomPool(i));
            }
        }

        public void AddItem(Weapon Weapon)
        {
            // 重复的灵魂配件不添加
            if (_allWeaponElements.ContainsKey(Weapon.ID))
            {
                return;
            }

            var element = new WeaponRandomElement(Weapon, this);
            _allWeaponElements.Add(Weapon.ID, element);
            // 添加灵魂配件到随机池
            if (Weapon.Quality > 0 && Weapon.Quality < _pools.Count)
            {
                // 添加到对应品质的随机池
                _pools[Weapon.Quality].AddItem(element);
            }

            // 添加到所有品质的随机池
            _pools[0].AddItem(element);
        }

        public void OnElementUpdate(int WeaponId)
        {
            if (!_allWeaponElements.TryGetValue(WeaponId, out var element))
            {
                // log
                // todo

                return;
            }

            var pool = GetPool(0);
            if (pool == null)
            {
                // log
                // todo

                return;
            }

            pool.OnElementUpdate(element);

            pool = GetPool(element.GetConfig().Quality);
            if (pool == null)
            {
                // log
                // todo

                return;
            }

            pool.OnElementUpdate(element);
        }

        // 更新权重池中
        public void UpdateLock(int WeaponId, string lockId, bool isLock)
        {
            if (!_allWeaponElements.TryGetValue(WeaponId, out var element))
            {
                // log
                // todo
                return;
            }

            var oldUnlock = element.IsUnlock();

            if (isLock)
            {
                element.AddLock(lockId);
            }
            else
            {
                element.RemoveLock(lockId);
            }

            if (oldUnlock != element.IsUnlock())
            {
                OnElementUpdate(element.GetConfig().ID);
            }
        }

        // 添加权重池中,指定元素的指定额外权重
        public void AddChangeWeight(int WeaponId, string changeId, int weight)
        {
            if (!_allWeaponElements.TryGetValue(WeaponId, out var element))
            {
                // log
                // todo
                return;
            }

            var oldWeight = element.GetFinalWeight();
            element.AddChangeWeight(changeId, weight);
            if (oldWeight != element.GetFinalWeight())
            {
                OnElementUpdate(element.GetConfig().ID);
            }
        }

        // 更新权重池中,指定元素的指定额外权重
        public void UpdateChangeWeight(int WeaponId, string changeId, int weight)
        {
            if (!_allWeaponElements.TryGetValue(WeaponId, out var element))
            {
                // log
                // todo
                return;
            }

            var oldWeight = element.GetFinalWeight();
            element.UpdateChangeWeight(changeId, weight);
            if (oldWeight != element.GetFinalWeight())
            {
                OnElementUpdate(element.GetConfig().ID);
            }
        }

        // 移除权重池中,指定元素的指定额外权重
        public void RemoveChangeWeight(int WeaponId, string changeId)
        {
            if (!_allWeaponElements.TryGetValue(WeaponId, out var element))
            {
                // log
                // todo
                return;
            }

            var oldWeight = element.GetFinalWeight();
            element.RemoveChangeWeight(changeId);
            if (oldWeight != element.GetFinalWeight())
            {
                OnElementUpdate(element.GetConfig().ID);
            }
        }

        // 从权重池中抽取一个物品
        public int DrawOne(int quality)
        {
            var pool = GetPool(quality);
            if (pool == null)
            {
                // log
                // todo
                return -1;
            }

            return pool.DrawOne();
        }

        // 从权重池中抽取N个不同的物品
        public List<int> DrawN(int quality, int count)
        {
            var pool = GetPool(quality);
            if (pool == null)
            {
                // log
                // todo
                return null;
            }

            return pool.DrawN(count);
        }

        // 向概率池中添加物品,或者更新物品的概率
        public void AddProbItem(int id, int prob)
        {
            var curProb = _probabilityPool.GetWeight(id);
            if (curProb < 0)
            {
                _probabilityPool.AddItem(id, prob);
            }
            else
            {
                _probabilityPool.UpdateWeight(id, curProb + prob);
            }
        }

        // 移除概率池中的物品
        public void RemoveProbItem(int id)
        {
            _probabilityPool.RemoveItem(id);
        }

        // 从概率池中抽取一个物品
        public int DrawOneProbItem()
        {
            return _probabilityPool.DrawOne();
        }

        // 从概率池中抽取N个物品
        public List<int> DrawNProbItem(int count)
        {
            return _probabilityPool.DrawN(count);
        }

        private WeaponRandomPool GetPool(int quality)
        {
            if (quality < 0 || quality >= _pools.Count)
            {
                // log
                // todo
                return null;
            }

            var pool = _pools[quality];
            // 指定池的元素数量为0
            if (pool.GetPoolCount() != 0)
            {
                return pool;
            }

            return GetPool(quality - 1);
        }
    }
}