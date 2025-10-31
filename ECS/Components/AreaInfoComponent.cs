using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 选择的Area组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct AreaInfoComponent : IComponent
    {
        public int selectAreaId; // 选择的地块ID
        public int curAreaId; // 当前地块ID，在全部玩家选择了地块之后变更
        public bool isEnterCurArea; // 是否进入了当前地块
        public int CompleteCount;   // 完成区域的数量
    }
}
