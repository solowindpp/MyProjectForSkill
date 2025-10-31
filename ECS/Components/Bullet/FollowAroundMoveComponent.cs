using System;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 直线运动 组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct FollowAroundMoveComponent : IComponent
    {
        public MovementBaseData BaseData;

        /// <summary>
        /// 跟随目标
        /// </summary>
        public Entity Target;

        /// <summary>
        /// 是否跟随目标位置，为false时使用BornTransformComponent的出生位置作为环绕中心
        /// </summary>
        public bool IsFollowTarget;

        /// <summary>
        /// 半径
        /// </summary>
        public float Radius;

        /// <summary>
        /// 速度
        /// </summary>
        public float Speed;

        public float StartTime;

        public Func<bool> OnEnd;

        /// <summary>
        /// 固定位置
        /// </summary>
        public bool FixedOffset;

        /// <summary>
        /// 允许循环
        /// </summary>
        public bool AllowLoop;

        /// <summary>
        /// 目标偏移高度
        /// </summary>
        public float TargetOffsetHeightPow;

        public Vector3? OffsetPosition;

        public Vector3 OffsetRotation;
    }
}
