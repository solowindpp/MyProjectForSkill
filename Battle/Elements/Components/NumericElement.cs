using Mirror;

namespace NXII.Battle
{
    public abstract class NumericElement : NetworkElement, INumericElement
    {
        public SyncDictionary<int, int> NumericDic { get; } = new();
    }
}
