using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 眩晕组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct DizzinessComponent : IComponent
    {
        /// <summary>
        /// 眩晕Index
        /// </summary>
        public int Index;

        /// <summary>
        /// 眩晕累计次数清除间隔时间
        /// </summary>
        public float DizzinessIndexClearTime;

        /// <summary>
        /// 该时间内未受到伤害时,眩晕值开始衰退
        /// </summary>
        public float DizzinessStartReduceTime;

        /// <summary>
        /// 上次受到伤害的时间
        /// </summary>
        public float LastHurtTime;

        /// <summary>
        /// 是否处于眩晕状态
        /// </summary>
        public bool InDizziness;

        /// <summary>
        /// 累计衰减值
        /// </summary>
        public float ReduceTotal;
    }
}
