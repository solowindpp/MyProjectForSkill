using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct ReadyToBattleComponent : IComponent
    {
        /// <summary>
        /// 战斗准备状态持续时间（秒）
        /// </summary>
        public float Duration;

        /// <summary>
        /// 播放的动画名称，如果为空则不播放动画
        /// </summary>
        public string AnimationName;

        /// <summary>
        /// 动画混入时间（秒）
        /// </summary>
        public float BlendInTime;
    }
}
