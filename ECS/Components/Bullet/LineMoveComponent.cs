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
    public struct LineMoveComponent:IComponent
    {
        public MovementBaseData BaseData;

        /// <summary>
        /// 开始位置
        /// </summary>
        public Vector3 StartPosition;
        /// <summary>
        /// 上次位置
        /// </summary>
        public Vector3 LastPosition;
        /// <summary>
        /// 朝向
        /// </summary>
        public Vector3 Direction;
        /// <summary>
        /// 速度
        /// </summary>
        public float Speed;
        /// <summary>
        /// 最大距离
        /// </summary>
        public float MaxDistance;
        /// <summary>
        /// 到达最远位置事件
        /// </summary>
        public Func<bool> ArriveMaxDistanceCallback;

    }
}
