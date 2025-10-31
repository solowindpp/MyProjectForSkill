using UnityEngine;

namespace NXII.Battle.ECS.Components
{

    public  struct  MovementBaseData
    {
        /// <summary>
        /// 自动控制朝向
        /// </summary>
        public bool AutoRotation;
        /// <summary>
        /// 持续时间
        /// </summary>
        public float Duration;
        /// <summary>
        /// 当前时间
        /// </summary>
        public float NowTime;
        /// <summary>
        /// 位置偏移曲线
        /// </summary>
        public AnimationCurve CurveOffsetPosition;
        /// <summary>
        /// 速度曲线
        /// </summary>
        public AnimationCurve CurveSpeed;
        /// <summary>
        /// 位置偏移强度
        /// </summary>
        public float OffsetPositionPower;

    }
}
