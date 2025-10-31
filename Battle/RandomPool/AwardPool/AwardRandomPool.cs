using System.Collections.Generic;

namespace NXII.Battle.RandomPool.AwardPool
{
    public class AwardRandomPool
    {
        private IRandomPool _pool;
        private Dictionary<int, Configs.AwardPool> _elementDic = new Dictionary<int, Configs.AwardPool>();
        private int _poolID = 0; // 随机池ID
        private bool _isPercentage = false; // 是否是百分比

        public AwardRandomPool(int poolID, bool isPercentage)
        {
            _poolID = poolID;
            _isPercentage = isPercentage;
            // 初始化随机池
            if (isPercentage)
            {
                _pool = new ProbabilityRandomPool($"AwardPool_{poolID}");
            }
            else
            {
                _pool = new WeightRandomPool($"AwardPool_{poolID}");
            }
        }

        public void Release()
        {
            _pool?.Clear();
            _pool = null;
            _elementDic.Clear();
            _elementDic = null;
            _poolID = 0;
            _isPercentage = false;
        }

        public void AddItem(Configs.AwardPool element)
        {
            // 重复的奖励不添加
            if (!_elementDic.TryAdd(element.ID, element))
            {
                return;
            }

            _pool.AddItem(element.ID, element.Weight);
        }

        public void RemoveItem(int id)
        {
            if (!_elementDic.TryGetValue(id, out var element)) return;

            _pool.RemoveItem(id);
            _elementDic.Remove(id);
        }

        public Configs.AwardPool DrawOne()
        {
            if (_pool.Count == 0)
            {
                return null;
            }

            var id = _pool.DrawOne();
            return id < 0 ? null : _elementDic.GetValueOrDefault(id);
        }

        public List<Configs.AwardPool> DrawN(int count)
        {
            if (_pool.Count == 0)
            {
                return null;
            }

            var ids = _pool.DrawN(count);
            var elements = new List<Configs.AwardPool>();
            foreach (var id in ids)
            {
                if (_elementDic.TryGetValue(id, out var element))
                {
                    elements.Add(element);
                }
            }

            return elements;
        }
    }
}
