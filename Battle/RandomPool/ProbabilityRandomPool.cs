using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle.RandomPool
{
    public class ProbabilityRandomPool : IRandomPool
    {
        private List<int> _ids = new List<int>(); // 元素ID列表
        private List<int> _weights = new List<int>(); // 对应的万分比列表
        private Dictionary<int, int> _idToIndex = new Dictionary<int, int>(); // ID到索引映射

        private List<int> _cumulative = new List<int>(); // 累加权重数组（用于DrawOne的二分查找）
        private int _totalProb = 0;
        private bool _dirty = true; // 是否需要重新计算累计权重

        public ProbabilityRandomPool(string name)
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

            return -1;
        }

        /// <summary>
        /// 添加一个新元素（ID唯一）
        /// </summary>
        public void AddItem(int id, int prob)
        {
            if (_idToIndex.ContainsKey(id) || prob <= 0) return;

            _idToIndex[id] = _ids.Count;
            _ids.Add(id);
            _weights.Add(prob);
            _totalProb += prob;
            _dirty = true;
        }

        /// <summary>
        /// 更新指定元素的权重
        /// </summary>
        public void UpdateWeight(int id, int newWeight)
        {
            if (_idToIndex.TryGetValue(id, out var index) && newWeight > 0)
            {
                _totalProb -= _weights[index];
                _weights[index] = newWeight;
                _totalProb += newWeight;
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
                // 交换当前元素和最后一个元素
                if (index != last)
                {
                    _ids[index] = _ids[last];
                    _weights[index] = _weights[last];
                    _idToIndex[_ids[index]] = index;
                }

                // 总权重减去最后一个元素的权重
                _totalProb -= _weights[last];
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
            _totalProb = 0;
            _dirty = false;
        }


        /// <summary>
        /// 重新计算累计权重数组（用于DrawOne）
        /// </summary>
        private void RecalculateCumulative()
        {
            _cumulative.Clear();
            _totalProb = 0;

            for (int i = 0; i < _weights.Count; i++)
            {
                _totalProb += _weights[i];
                _cumulative.Add(_totalProb);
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

            int r = Random.Range(0, 10000);
            // 如果随机值大于等于总权重，表示没有抽中任何元素
            if (r >= _totalProb)
            {
                return -1;
            }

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

            int remainingWeight = _totalProb;
            for (int i = 0; i < n; i++)
            {
                int r = Random.Range(0, 10000);
                if (r >= remainingWeight)
                {
                    // 如果随机值大于等于剩余权重，表示没有抽中任何元素
                    results.Add(-1);
                    continue;
                }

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