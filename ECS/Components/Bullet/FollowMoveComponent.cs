using System;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 轴心位置
    /// </summary>
    public enum FollowPivot
    {
        Center,
        Top,
        Bottom
    }


    /// <summary>
    /// 直线运动 组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct FollowMoveComponent : IComponent
    {
        public MovementBaseData BaseData;

        /// <summary>
        /// 开始位置
        /// </summary>
        public Vector3 StartPosition;

        public Entity Target;

        /// <summary>
        /// 和目标的距离
        /// </summary>
        public float JudgeDistance;

        public float Speed;
        public Func<bool> OnArrive;
        public Action<Entity> OnMove;

        /// <summary>
        /// 目标最后位置
        /// </summary>
        public Vector3 LastTargetPosition;
    }
}
