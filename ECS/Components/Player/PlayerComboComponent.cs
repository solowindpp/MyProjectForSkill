using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 玩家攻击 Combo 统计
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct PlayerComboComponent : IComponent
    {
        /// <summary>
        /// 最后一次攻击时间
        /// </summary>
        public float LastAttackTime;
        /// <summary>
        /// 当前连击数量
        /// </summary>
        public int ComboCount;
        /// <summary>
        /// 最大连击数量
        /// </summary>
        public int MaxComboCount;
        /// <summary>
        /// 连击重置时间
        /// </summary>
        public float ComboResetTime;
    }
}
