namespace NXII.Battle.RandomPool
{
    public interface IRandomElement
    {
        public bool IsUnlock();
        // 获取最终权重
        public int GetFinalWeight();
    }
}