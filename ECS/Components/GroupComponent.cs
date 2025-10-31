using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 分组 组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct GroupComponent : IComponent
    {
        /// <summary>
        /// key
        /// </summary>
        public string key;
        /// <summary>
        /// 当前index
        /// </summary>
        public int index;
        /// <summary>
        /// 总数量
        /// </summary>
        public int count;

    }
}
