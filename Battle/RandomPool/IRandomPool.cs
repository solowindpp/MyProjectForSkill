using System.Collections.Generic;

namespace NXII.Battle.RandomPool
{
    public interface IRandomPool
    {
        public string Name { get; }
        public int Count { get; }
        public bool HasItem(int id);
        public int GetWeight(int id);
        public void AddItem(int id, int weight);
        public void UpdateWeight(int id, int newWeight);
        public void RemoveItem(int id);
        public void Clear();
        public int DrawOne();
        public List<int> DrawN(int n);
    }
}