using NXII.Configs;
using QkFramework;
using System.Collections.Generic;

namespace NXII.Battle.RandomPool
{
    public class SoulEquipRandomPool
    {
        private WeightRandomPool _randomPool;

        // private List<SoulEquipRandomElement> _elementList = new List<SoulEquipRandomElement>();
        private Dictionary<int, SoulEquipRandomElement> _elementDic = new Dictionary<int, SoulEquipRandomElement>();
        private int _quality = 0;

        public SoulEquipRandomPool(int quality)
        {
            _quality = quality;
            // 初始化随机池
            _randomPool = new WeightRandomPool($"SoulEquipPool_{quality}");
        }

        public void PrintInfo()
        {
            QUnity.Logger.Log($"{_randomPool.Name}, ElementCount:{_elementDic.Count} Count:{GetPoolCount()}");
            foreach (var element in _elementDic)
            {
                var config = element.Value.GetConfig();
                if (config == null)
                {
                    continue;
                }

                QUnity.Logger.Log(
                    $"ID: {config.ID}, Quality: {config.Quality}, Unlock:{element.Value.IsUnlock()}, Weight:{element.Value.GetFinalWeight()}");
            }
        }

        public int GetPoolCount()
        {
            return _randomPool.Count;
        }

        public void AddItem(SoulEquipRandomElement element)
        {
            // 重复的灵魂配件不添加
            if (_elementDic.ContainsKey(element.GetConfig().ID))
            {
                return;
            }

            // _elementList.Add(element);
            _elementDic.Add(element.GetConfig().ID, element);
            // 没有解锁的情况下不用进入随机池
            if (!element.IsUnlock())
            {
                return;
            }

            // 没有权重的情况下也不用进入随机池
            var finalWeight = element.GetFinalWeight();
            if (finalWeight == 0)
            {
                return;
            }

            _randomPool.AddItem(element.GetConfig().ID, finalWeight);
        }

        public void OnElementUpdate(SoulEquipRandomElement element)
        {
            // 不在随机池中的元素不需要更新
            if (!_elementDic.ContainsKey(element.GetConfig().ID))
            {
                return;
            }

            var finalWeight = element.GetFinalWeight();
            if (!element.IsUnlock() || finalWeight == 0)
            {
                // 被锁定,或者权重为0
                // 应该从随机池中移除
                if (_randomPool.HasItem(element.GetConfig().ID))
                {
                    // 移除随机池中的元素
                    _randomPool.RemoveItem(element.GetConfig().ID);
                }

                return;
            }

            // 已解锁,且权重大于0
            // 应该放到随机池中
            // 不在pool中
            if (!_randomPool.HasItem(element.GetConfig().ID))
            {
                // 添加到随机池
                _randomPool.AddItem(element.GetConfig().ID, element.GetFinalWeight());
                return;
            }

            // 在随机池中
            var oldWeight = _randomPool.GetWeight(element.GetConfig().ID);
            // 更新权重
            if (oldWeight != finalWeight)
            {
                _randomPool.UpdateWeight(element.GetConfig().ID, finalWeight);
            }
        }

        public int DrawOne()
        {
            // 随机池没有元素
            if (_randomPool.Count <= 0)
            {
                return -1;
            }

            return _randomPool.DrawOne();
        }

        public List<int> DrawN(int count)
        {
            // 随机池没有元素
            if (_randomPool.Count <= 0)
            {
                return null;
            }

            return _randomPool.DrawN(count);
        }
    }
}