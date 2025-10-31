using System.Collections.Generic;
using NXII.Battle.ECS;
using NXII.ECS.Components;
using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;

namespace NXII.ECS.Systems
{
    /// <summary>
    /// 移动协调系统，负责全局移动协调和目标点管理
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class MovementCoordinationSystem : ISystem
    {
        private Stash<PositionComponent> _positionStash;
        private Stash<AvoidanceComponent> _avoidanceStash;
        private Stash<NavMeshAgentComponent> _navMeshAgentStash;
        private Filter _movingEntitiesFilter;

        // 全局目标点管理
        private Dictionary<Vector3, List<Entity>> _targetOccupancy = new Dictionary<Vector3, List<Entity>>();
        private Dictionary<Entity, Vector3> _entityTargets = new Dictionary<Entity, Vector3>();
        
        // 空间分区优化
        private Dictionary<Vector2Int, List<Entity>> _spatialGrid = new Dictionary<Vector2Int, List<Entity>>();
        private const float GRID_SIZE = 10f;
        private const float TARGET_CONFLICT_RADIUS = 2f;

        public World World { get; set; }

        public void OnAwake()
        {
            _positionStash = World.GetStash<PositionComponent>();
            _avoidanceStash = World.GetStash<AvoidanceComponent>();
            _navMeshAgentStash = World.GetStash<NavMeshAgentComponent>();

            _movingEntitiesFilter = World.Filter
                .With<PositionComponent>()
                .With<AvoidanceComponent>()
                .With<NavMeshAgentComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            UpdateSpatialGrid();
            UpdateEnvironmentDensity();
            ManageTargetConflicts();
        }

        public void Dispose()
        {
            _targetOccupancy?.Clear();
            _entityTargets?.Clear();
            _spatialGrid?.Clear();
        }

        /// <summary>
        /// 更新空间分区网格
        /// </summary>
        private void UpdateSpatialGrid()
        {
            _spatialGrid.Clear();

            foreach (var entity in _movingEntitiesFilter)
            {
                if (!entity.IsAlive()) continue;

                var position = _positionStash.Get(entity).position;
                var gridKey = GetGridKey(position);

                if (!_spatialGrid.ContainsKey(gridKey))
                    _spatialGrid[gridKey] = new List<Entity>();

                _spatialGrid[gridKey].Add(entity);
            }
        }

        /// <summary>
        /// 更新环境密度感知
        /// </summary>
        private void UpdateEnvironmentDensity()
        {
            foreach (var entity in _movingEntitiesFilter)
            {
                if (!entity.IsAlive()) continue;

                ref var avoidanceComp = ref _avoidanceStash.Get(entity);
                var position = _positionStash.Get(entity).position;

                // 计算周围实体密度
                int nearbyCount = 0;
                var gridKey = GetGridKey(position);

                // 检查周围9个网格
                for (int x = -1; x <= 1; x++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        var checkKey = new Vector2Int(gridKey.x + x, gridKey.y + z);
                        if (_spatialGrid.ContainsKey(checkKey))
                        {
                            foreach (var nearbyEntity in _spatialGrid[checkKey])
                            {
                                if (nearbyEntity == entity || !nearbyEntity.IsAlive()) continue;

                                var nearbyPos = _positionStash.Get(nearbyEntity).position;
                                float distance = Vector3.Distance(position, nearbyPos);
                                
                                if (distance <= avoidanceComp.DetectionRadius)
                                {
                                    nearbyCount++;
                                }
                            }
                        }
                    }
                }

                // 更新环境密度
                avoidanceComp.EnvironmentDensity = Mathf.Clamp01(nearbyCount / (float)avoidanceComp.MaxNeighbors);
            }
        }

        /// <summary>
        /// 管理目标点冲突
        /// </summary>
        private void ManageTargetConflicts()
        {
            _targetOccupancy.Clear();

            // 收集所有实体的目标点
            foreach (var entity in _movingEntitiesFilter)
            {
                if (!entity.IsAlive()) continue;

                if (_navMeshAgentStash.Has(entity))
                {
                    var agent = _navMeshAgentStash.Get(entity).Agent;
                    if (agent != null && agent.hasPath && agent.destination != Vector3.zero)
                    {
                        var target = agent.destination;
                        var roundedTarget = RoundToGrid(target, TARGET_CONFLICT_RADIUS);

                        if (!_targetOccupancy.ContainsKey(roundedTarget))
                            _targetOccupancy[roundedTarget] = new List<Entity>();

                        _targetOccupancy[roundedTarget].Add(entity);
                        _entityTargets[entity] = target;
                    }
                }
            }

            // 解决目标点冲突
            foreach (var kvp in _targetOccupancy)
            {
                if (kvp.Value.Count > 1)
                {
                    ResolveTargetConflict(kvp.Key, kvp.Value);
                }
            }
        }

        /// <summary>
        /// 解决目标点冲突
        /// </summary>
        private void ResolveTargetConflict(Vector3 conflictTarget, List<Entity> conflictingEntities)
        {
            // 按距离排序，距离最近的优先
            conflictingEntities.Sort((a, b) =>
            {
                float distA = Vector3.Distance(_positionStash.Get(a).position, conflictTarget);
                float distB = Vector3.Distance(_positionStash.Get(b).position, conflictTarget);
                return distA.CompareTo(distB);
            });

            // 第一个实体保持原目标，其他实体分配备选目标
            for (int i = 1; i < conflictingEntities.Count; i++)
            {
                var entity = conflictingEntities[i];
                if (!entity.IsAlive()) continue;

                Vector3 alternativeTarget = FindAlternativeTargetForEntity(entity, conflictTarget);
                if (alternativeTarget != Vector3.zero)
                {
                    var agent = _navMeshAgentStash.Get(entity).Agent;
                    if (agent != null)
                    {
                        agent.SetDestination(alternativeTarget);
                    }
                }
            }
        }

        /// <summary>
        /// 为实体寻找备选目标点
        /// </summary>
        private Vector3 FindAlternativeTargetForEntity(Entity entity, Vector3 originalTarget)
        {
            var selfPos = _positionStash.Get(entity).position;
            var agent = _navMeshAgentStash.Get(entity).Agent;
            
            if (agent == null) return Vector3.zero;

            // 在原目标周围寻找备选点
            float[] searchRadii = { 3f, 5f, 7f };
            int[] angleSteps = { 8, 12, 16 };

            for (int radiusIndex = 0; radiusIndex < searchRadii.Length; radiusIndex++)
            {
                float radius = searchRadii[radiusIndex];
                int steps = angleSteps[radiusIndex];

                for (int i = 0; i < steps; i++)
                {
                    float angle = (360f / steps) * i * Mathf.Deg2Rad;
                    Vector3 searchPos = originalTarget + new Vector3(
                        Mathf.Cos(angle) * radius,
                        0f,
                        Mathf.Sin(angle) * radius
                    );

                    // 检查该位置是否被占用
                    var roundedPos = RoundToGrid(searchPos, TARGET_CONFLICT_RADIUS);
                    if (_targetOccupancy.ContainsKey(roundedPos))
                        continue;

                    // 验证路径可达性
                    if (UnityEngine.AI.NavMesh.SamplePosition(searchPos, out var hit, 2f, agent.areaMask))
                    {
                        var testPath = new UnityEngine.AI.NavMeshPath();
                        if (UnityEngine.AI.NavMesh.CalculatePath(selfPos, hit.position, agent.areaMask, testPath) &&
                            testPath.status == UnityEngine.AI.NavMeshPathStatus.PathComplete)
                        {
                            return hit.position;
                        }
                    }
                }
            }

            return Vector3.zero;
        }

        /// <summary>
        /// 获取网格键值
        /// </summary>
        private Vector2Int GetGridKey(Vector3 position)
        {
            return new Vector2Int(
                Mathf.FloorToInt(position.x / GRID_SIZE),
                Mathf.FloorToInt(position.z / GRID_SIZE)
            );
        }

        /// <summary>
        /// 将位置舍入到网格
        /// </summary>
        private Vector3 RoundToGrid(Vector3 position, float gridSize)
        {
            return new Vector3(
                Mathf.Round(position.x / gridSize) * gridSize,
                position.y,
                Mathf.Round(position.z / gridSize) * gridSize
            );
        }
    }
}