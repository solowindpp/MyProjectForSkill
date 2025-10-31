using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 击退组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct BeHitBackComponent : IComponent
    {
        /// <summary>
        /// 击退距离
        /// </summary>
        public float Distance;
        
        /// <summary>
        /// 当前已击退距离
        /// </summary>
        public float CurrentDistance;
        
        /// <summary>
        /// 击退速度曲线（X轴为时间进度0-1，Y轴为速度倍数）
        /// </summary>
        public AnimationCurve SpeedCurve;
        
        /// <summary>
        /// 持续时间
        /// </summary>
        public float Duration;
        
        /// <summary>
        /// 击退方向
        /// </summary>
        public Vector3 Direction;
        
        /// <summary>
        /// 开始时间
        /// </summary>
        public float StartTime;
        
        /// <summary>
        /// 击退结束回调
        /// </summary>
        public System.Action<Entity> OnHitBackEnd;
        
        /// <summary>
        /// 击退完成所需的总时间
        /// </summary>
        public float KnockbackTime;
    }
}