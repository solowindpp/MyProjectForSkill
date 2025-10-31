using UnityEngine;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 避障组件，存储怪物的避障参数和计算结果
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct AvoidanceComponent : IComponent
    {
        // 检测参数
        public float DetectionRadius;      // 检测半径，用于发现附近的其他怪物
        public float PersonalSpace;         // 个人空间，保持与其他怪物的最小距离
        public float AvoidanceForce;        // 避障力度，控制避障的强度
        public int MaxNeighbors;            // 最大邻居数量，限制计算的怪物数量
        public float Angle;

        // 避障权重 - 控制不同避障行为的影响力
        public float SeparationWeight;      // 分离权重：避免碰撞
        public float AlignmentWeight;       // 对齐权重：保持群体方向一致
        public float CohesionWeight;        // 凝聚权重：向群体中心靠拢
        public float ObstacleAvoidWeight;   // 障碍物避障权重

        // 计算结果缓存
        public Vector3 AvoidanceVector;     // 最终的避障向量
        public float LastUpdateTime;        // 上次更新时间

        public Vector3 Velocity;
        public int LastDirectionSign;
        public bool StartAvoidance;

        // 僵持检测与超时切换机制
        public float AvoidanceStartTime;     // 避障开始时间
        public Vector3 LastPosition;         // 上一次位置（用于僵持检测）
        public float SideSelectionBoost;     // 选择强化系数（0.5-2.0）
        public float DeadlockTimeout;        // 僵持超时阈值（秒）

        // 新增路径控制字段
        public int PathRetryCount;            // 路径重试计数
        public float PathRetryTimeout;        // 路径重试超时时间
        public float LastPathCalculationTime; // 上次路径计算时间
        public bool IsPathBlocked;            // 路径是否被阻塞

        // 动态避障参数
        public float DynamicAvoidanceWeight; // 动态避障权重
        public float EnvironmentDensity;     // 环境密度感知
        public Vector3 LastValidDirection;   // 上次有效方向
        public float DirectionChangeTime;    // 方向改变时间

        /// <summary>
        /// 初始化默认值
        /// </summary>
        public static AvoidanceComponent CreateDefault()
        {
            return new AvoidanceComponent
            {
                DetectionRadius = 5f,
                PersonalSpace = 1.5f,
                AvoidanceForce = 0.85f,
                MaxNeighbors = 10,
                Angle = 45f,
                SeparationWeight = 1f,
                AlignmentWeight = 1f,
                CohesionWeight = 1f,
                ObstacleAvoidWeight = 1f,
                AvoidanceVector = Vector3.zero,
                LastUpdateTime = 0f,
                Velocity = Vector3.zero,
                LastDirectionSign = 1,
                StartAvoidance = false,
                AvoidanceStartTime = 0f,
                LastPosition = Vector3.zero,
                SideSelectionBoost = 1.0f,
                DeadlockTimeout = 1.25f,

                // 初始化新字段
                PathRetryCount = 0,
                PathRetryTimeout = 3.0f,
                LastPathCalculationTime = 0f,
                IsPathBlocked = false,
                DynamicAvoidanceWeight = 1.0f,
                EnvironmentDensity = 0f,
                LastValidDirection = Vector3.forward,
                DirectionChangeTime = 0f
            };
        }
    }
}
