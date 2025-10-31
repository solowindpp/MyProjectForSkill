using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle.RandomPool
{
    /// <summary>
    /// 整数权重随机池工具类（适用于抽卡/掉落系统）
    /// 支持元素增删、权重更新、抽一个、抽多个（不重复）
    /// </summary>
    public class WeightRandomPool : IRandomPool
    {
        private List<int> _ids = new List<int>(); // 元素ID列表
        private List<int> _weights = new List<int>(); // 对应的权重列表
        private Dictionary<int, int> _idToIndex = new Dictionary<int, int>(); // ID到索引映射

        private List<int> _cumulative = new List<int>(); // 累加权重数组（用于DrawOne的二分查找）
        public int TotalWeight { get; private set; } = 0; // 总权重
        private bool _dirty = false; // 是否需要重新计算累计权重

        public WeightRandomPool(string name)
        {
            Name = name;
        }

        public string Name { get; }

        /// <summary>
        /// 获取当前元素总数
        /// </summary>
        public int Count => _ids.Count;

        public bool HasItem(int id)
        {
            return _idToIndex.ContainsKey(id);
        }

        public int GetWeight(int id)
        {
            if (_idToIndex.TryGetValue(id, out var index))
            {
                return _weights[index];
            }

            return 0;
        }

        /// <summary>
        /// 添加一个新元素（ID唯一）
        /// </summary>
        public void AddItem(int id, int weight)
        {
            if (_idToIndex.ContainsKey(id) || weight <= 0) return;

            _idToIndex[id] = _ids.Count;
            _ids.Add(id);
            _weights.Add(weight);
            TotalWeight += weight;
            _cumulative.Add(TotalWeight);
            // _dirty = false;
        }

        /// <summary>
        /// 更新指定元素的权重
        /// </summary>
        public void UpdateWeight(int id, int newWeight)
        {
            if (_idToIndex.TryGetValue(id, out var index) && newWeight > 0)
            {
                _weights[index] = newWeight;
                _dirty = true;
            }
        }

        /// <summary>
        /// 移除指定ID的元素
        /// </summary>
        public void RemoveItem(int id)
        {
            if (_idToIndex.TryGetValue(id, out int index))
            {
                int last = _ids.Count - 1;
                if (index != last)
                {
                    _ids[index] = _ids[last];
                    _weights[index] = _weights[last];
                    _idToIndex[_ids[index]] = index;
                }

                _ids.RemoveAt(last);
                _weights.RemoveAt(last);
                _idToIndex.Remove(id);
                _dirty = true;
            }
        }

        /// <summary>
        /// 清空所有元素
        /// </summary>
        public void Clear()
        {
            _ids.Clear();
            _weights.Clear();
            _cumulative.Clear();
            _idToIndex.Clear();
            TotalWeight = 0;
            _dirty = false;
        }

        /// <summary>
        /// 重新计算累计权重数组（用于DrawOne）
        /// </summary>
        private void RecalculateCumulative()
        {
            _cumulative.Clear();
            TotalWeight = 0;

            for (int i = 0; i < _weights.Count; i++)
            {
                TotalWeight += _weights[i];
                _cumulative.Add(TotalWeight);
            }

            _dirty = false;
        }

        /// <summary>
        /// 使用二分查找，从累计权重数组中查找随机值落点
        /// </summary>
        private int FindIndexByWeight(int r)
        {
            int left = 0;
            int right = _cumulative.Count - 1;

            while (left < right)
            {
                int mid = (left + right) / 2;
                if (r < _cumulative[mid])
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }

        /// <summary>
        /// 按权重抽取一个ID
        /// 使用累计权重+二分查找，效率较高
        /// </summary>
        public int DrawOne()
        {
            if (_weights.Count == 0) return -1;
            if (_dirty) RecalculateCumulative();

            int r = Random.Range(0, TotalWeight);
            int index = FindIndexByWeight(r);
            return _ids[index];
        }

        /// <summary>
        /// 抽取多个不重复的ID，权重越大越容易被抽中
        /// 在元素总数较小时更推荐此方式（稳定且不死循环）
        /// </summary>
        public List<int> DrawN(int n)
        {
            if (_weights.Count == 0) return new List<int>();
            if (_dirty)
                RecalculateCumulative(); // 我们这里需要 totalWeight 初始化

            n = Mathf.Min(n, _ids.Count);
            if (n == _ids.Count)
                return new List<int>(_ids);

            var selected = new HashSet<int>();
            var results = new List<int>();

            int remainingWeight = TotalWeight;

            for (int i = 0; i < n; i++)
            {
                int r = Random.Range(0, remainingWeight);
                int sum = 0;

                for (int j = 0; j < _weights.Count; j++)
                {
                    if (selected.Contains(j)) continue;

                    sum += _weights[j];
                    if (r < sum)
                    {
                        selected.Add(j);
                        results.Add(_ids[j]);
                        remainingWeight -= _weights[j];
                        break;
                    }
                }
            }

            return results;
        }
    }
}
