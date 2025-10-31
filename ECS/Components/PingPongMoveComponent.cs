using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// PingPong Move 步骤
    /// </summary>
    public enum PingPongSetp
    {
        Back,
        Foward
    }

    /// <summary>
    /// PingPong Move 组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct PingPongMoveComponent : IComponent
    {
        public Entity Target;
        /// <summary>
        /// 速度
        /// </summary>
        public float Speed;
        /// <summary>
        /// 加速度
        /// </summary>
        public float Acceleration;
        /// <summary>
        /// 后退最大距离
        /// </summary>
        public float BackDistance;
        /// <summary>
        /// 当前后退距离
        /// </summary>
        public float NowBackDistance;
        public PingPongSetp Step;
        /// <summary>
        /// Back Dir
        /// </summary>
        public Vector3 BackDir;

        /// <summary>
        /// 开始时间
        /// </summary>
        public float StartTime;
    }
}
