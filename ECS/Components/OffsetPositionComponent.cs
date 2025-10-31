using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    
    public enum OffsetPositionType
    {
        /// <summary>
        /// 相对,相对于目标位置（会根据目标的旋转而改变）
        /// </summary>
        Relative,

        /// <summary>
        /// 绝对,不会根据目标的旋转而改变
        /// </summary>
        Absolute
    }

    /// <summary>
    /// 偏移组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct OffsetPositionComponent : IComponent 
    {
        public FollowPivot Pivot;
        public Vector3 Value;
        public OffsetPositionType Type;
    }    
}
