using System.Collections.Generic;
using NXII.Battle.ECS;
using UnityEngine;
using UnityEngine.AI;
using Scellecs.Morpeh;
using NXII.ECS.Components;
using NXII.Battle.ECS.Components;
using QkFramework.Utils.Helper;

namespace NXII.ECS.Systems
{
    public class AvoidanceSystem : ISystem
    {
        private Stash<AvoidanceComponent> _avoidanceStash;
        private Stash<NearbyEntitiesComponent> _nearbyStash;
        private Stash<PositionComponent> _positionStash;
        private Stash<NavMeshAgentComponent> _navMeshAgentStash;
        private Filter _avoidanceFilter;

        public World World { get; set; }

        public void OnAwake()
        {
            _avoidanceStash = World.GetStash<AvoidanceComponent>();
            _nearbyStash = World.GetStash<NearbyEntitiesComponent>();
            _positionStash = World.GetStash<PositionComponent>();
            _navMeshAgentStash = World.GetStash<NavMeshAgentComponent>();

            _avoidanceFilter = World.Filter
                .With<AvoidanceComponent>()
                .With<NearbyEntitiesComponent>()
                .With<PositionComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            UpdateNearbyEntities(deltaTime);
            UpdateDynamicParameters(deltaTime);
            CalculateAvoidanceVectors(deltaTime);
        }

        public void Dispose() { }

        /// <summary>
        /// 更新动态参数
        /// </summary>
        private void UpdateDynamicParameters(float deltaTime)
        {
            foreach (var entity in _avoidanceFilter)
            {
                ref var avoidanceComp = ref _avoidanceStash.Get(entity);

                // 根据环境密度动态调整避障参数
                float densityFactor = avoidanceComp.EnvironmentDensity;

                // 动态调整检测半径（密度高时减小检测范围，提高响应速度）
                avoidanceComp.DetectionRadius = Mathf.Lerp(5f, 3.5f, densityFactor);

                // 动态调整避障力度（密度高时增加避障力度）
                avoidanceComp.AvoidanceForce = Mathf.Lerp(30f, 45f, densityFactor);

                // 动态调整个人空间（密度高时减小个人空间要求）
                avoidanceComp.PersonalSpace = Mathf.Lerp(1.5f, 1.2f, densityFactor);

                // 更新动态避障权重
                avoidanceComp.DynamicAvoidanceWeight = Mathf.Lerp(1.0f, 1.3f, densityFactor);

                // 记录有效移动方向
                if (avoidanceComp.Velocity.magnitude > 0.1f)
                {
                    avoidanceComp.LastValidDirection = avoidanceComp.Velocity.normalized;
                }
            }
        }

        private void UpdateNearbyEntities(float deltaTime)
        {
            foreach (var entity in _avoidanceFilter)
            {
                ref var nearbyComp = ref _nearbyStash.Get(entity);

                if (!nearbyComp.NeedsUpdate(Time.time))
                    continue;

                ref var avoidanceComp = ref _avoidanceStash.Get(entity);
                var selfPos = _positionStash.Get(entity).position;

                nearbyComp.PrepareForUpdate(Time.time);

                var colliders = Physics.OverlapSphere(selfPos, avoidanceComp.DetectionRadius,
                    LayerMask.GetMask("Monster"));

                foreach (var collider in colliders)
                {
                    if (collider.transform.position == selfPos)
                        continue;

                    var otherView = collider.GetComponent<NXII.Battle.IElement>();
                    if (otherView != null && otherView.Entity.IsAlive())
                    {
                        if (nearbyComp.NearbyMonsters.Count >= avoidanceComp.MaxNeighbors)
                            break;

                        nearbyComp.NearbyMonsters.Add(otherView.Entity);
                    }
                }
            }
        }

        private void CalculateAvoidanceVectors(float deltaTime)
        {
            foreach (var entity in _avoidanceFilter)
            {
                ref var avoidanceComp = ref _avoidanceStash.Get(entity);
                ref var nearbyComp = ref _nearbyStash.Get(entity);

                if (nearbyComp.NearbyMonsters == null || nearbyComp.NearbyMonsters.Count == 0)
                {
                    avoidanceComp.AvoidanceVector = Vector3.zero;
                    continue;
                }

                Vector3 avoidanceVector = CalculateObstacleAvoidance(entity, deltaTime) *
                                         avoidanceComp.ObstacleAvoidWeight;

                avoidanceComp.AvoidanceVector = avoidanceVector;
                avoidanceComp.LastUpdateTime = Time.time;
            }
        }

        private Vector3 CalculateObstacleAvoidance(Entity self, float deltaTime)
        {
            if (!_navMeshAgentStash.Has(self))
                return Vector3.zero;

            var agent = _navMeshAgentStash.Get(self).Agent;
            if (agent == null)
                return Vector3.zero;

            ref var avoidanceComp = ref _avoidanceStash.Get(self);
            var selfPos = _positionStash.Get(self).position + Vector3.up * agent.height / 2f;

            // 获取当前实际朝向和目标方向
            Vector3 currentForward = agent.transform.forward; // 当前实际朝向
            Vector3 targetForward = avoidanceComp.Velocity.normalized; // 目标移动方向

            // 如果正在避障，首先检查当前朝向前方是否通畅
            if (avoidanceComp.StartAvoidance)
            {
                // 检测当前朝向前方（使用较短的检测距离）
                float currentCheckDistance = avoidanceComp.DetectionRadius * 0.7f;
                Debug.DrawRay(selfPos, currentForward * currentCheckDistance, Color.green);

                bool currentPathBlocked = DetectObstacle(selfPos, agent.radius * 0.8f, currentForward,
                    out var currentHit, currentCheckDistance, LayerMask.GetMask("Monster"));

                // 如果当前朝向前方没有障碍物，且已经避障一段时间，可以考虑结束避障
                if (!currentPathBlocked)
                {
                    float avoidanceDuration = Time.time - avoidanceComp.AvoidanceStartTime;
                    if (avoidanceDuration > 0.3f) // 至少避障0.3秒
                    {
                        // 检查是否已经偏离原始障碍物足够远
                        Vector3 toTarget = (GetCurrentTargetPosition(self) - selfPos).normalized;
                        float angleToTarget = Vector3.Angle(currentForward, toTarget);

                        // 如果当前朝向与目标方向夹角不大，说明已经绕过障碍物
                        if (angleToTarget < 45f)
                        {
                            ResetAvoidanceState(ref avoidanceComp, self);
                            return Vector3.zero;
                        }
                    }
                }
            }

            // 检测目标方向上的障碍物
            Debug.DrawRay(selfPos, targetForward * avoidanceComp.DetectionRadius, Color.yellow);
            var mainCheck = DetectObstacle(selfPos, agent.radius, targetForward, out var hit,
                avoidanceComp.DetectionRadius, LayerMask.GetMask("Monster", "Player"));

            if (!mainCheck)
            {
                // 目标方向没有障碍物，重置避障状态
                ResetAvoidanceState(ref avoidanceComp, self);
                return Vector3.zero;
            }

            // 忽略玩家
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                avoidanceComp.StartAvoidance = false;
                return Vector3.zero;
            }

            // 可视化
            GizmosHelper.Instance.DrawCircle(hit.point, Vector3.up, agent.radius, Color.yellow);

            // 计算避障强度
            float avoidanceIntensity = CalculateAvoidanceIntensity(hit, selfPos, agent.radius);

            // 计算避障方向和力度
            return CalculateAvoidanceForce(self, hit, selfPos, agent,
                avoidanceIntensity, currentForward, targetForward, deltaTime);
        }

        /// <summary>
        /// 计算避障强度（基于击中点到目标中轴线的距离）
        /// </summary>
        private float CalculateAvoidanceIntensity(RaycastHit hit, Vector3 selfPos, float selfRadius)
        {
            var otherCenter = hit.collider.bounds.center;

            // 获取目标的运动方向作为中轴线
            Vector3 targetForward = Vector3.forward;
            if (hit.collider.TryGetComponent<NavMeshAgent>(out var otherAgent))
            {
                if (otherAgent.velocity.magnitude > 0.1f)
                    targetForward = otherAgent.velocity.normalized;
                else if (hit.collider.transform != null)
                    targetForward = hit.collider.transform.forward;
            }

            // 计算击中点到中轴线的距离
            float distanceToAxis = CalculateDistanceToAxis(hit.point, otherCenter, targetForward);
            float targetRadius = otherAgent != null ? otherAgent.radius : selfRadius;

            // 计算强度系数（越靠近中轴线越强）
            float axisDistanceRatio = Mathf.Clamp01(distanceToAxis / (targetRadius * 2f));
            float intensity = Mathf.Pow(1f - axisDistanceRatio, 2f);

            // 可视化调试
            Debug.DrawLine(otherCenter, otherCenter + targetForward * 3f, Color.blue);
            Debug.DrawLine(hit.point, otherCenter, Color.red);

            return intensity;
        }

        /// <summary>
        /// 计算避障力
        /// </summary>
        private Vector3 CalculateAvoidanceForce(Entity self, RaycastHit hit, Vector3 selfPos,
            NavMeshAgent agent, float avoidanceIntensity, Vector3 currentForward,
            Vector3 targetForward, float deltaTime)
        {
            ref var avoidanceComp = ref _avoidanceStash.Get(self);

            var otherCenter = hit.collider.bounds.center;
            var toOther = (otherCenter - selfPos);
            toOther.y = 0; // 保持在水平面

            float targetRadius = hit.collider.TryGetComponent<NavMeshAgent>(out var otherAgent)
                ? otherAgent.radius : agent.radius;
            float combinedRadius = agent.radius + targetRadius;

            // 计算到目标的距离
            float distance = toOther.magnitude;

            // 初始化或更新避障状态
            if (!avoidanceComp.StartAvoidance)
            {
                InitializeAvoidance(ref avoidanceComp, self, selfPos, currentForward);
            }
            else
            {
                // 检查是否需要切换方向（增加当前朝向检测）
                if (ShouldSwitchDirection(self, avoidanceComp, currentForward))
                {
                    SwitchAvoidanceDirection(ref avoidanceComp, self, currentForward);
                }
            }

            // 计算切线方向（垂直于连线的方向）
            Vector3 tangentDir = CalculateTangentDirection(toOther, avoidanceComp.LastDirectionSign);

            // 计算最终力度
            float clearance = Mathf.Max(0.001f, distance - combinedRadius);
            float distanceWeight = Mathf.Clamp01(1f - clearance / avoidanceComp.DetectionRadius);
            float finalIntensity = distanceWeight * 0.5f * avoidanceIntensity;

            avoidanceComp.StartAvoidance = true;

            return tangentDir.normalized * (finalIntensity * avoidanceComp.AvoidanceForce * deltaTime);
        }

        /// <summary>
        /// 初始化避障状态
        /// </summary>
        private void InitializeAvoidance(ref AvoidanceComponent avoidanceComp, Entity self,
            Vector3 selfPos, Vector3 currentForward)
        {
            avoidanceComp.StartAvoidance = true;
            avoidanceComp.AvoidanceStartTime = Time.time;
            avoidanceComp.LastPosition = _positionStash.Get(self).position;

            // 选择避障方向
            if (avoidanceComp.LastDirectionSign == 0)
            {
                avoidanceComp.LastDirectionSign = SelectAvoidanceDirection(self, selfPos, currentForward);
            }
        }

        /// <summary>
        /// 选择避障方向（考虑当前朝向）
        /// </summary>
        private int SelectAvoidanceDirection(Entity self, Vector3 selfPos, Vector3 currentForward)
        {
            ref var avoidanceComp = ref _avoidanceStash.Get(self);

            // 使用当前朝向和目标方向的混合来决定检测方向
            var forward = Vector3.Lerp(currentForward, avoidanceComp.Velocity.normalized, 0.5f).normalized;

            // 检测左右两侧的通畅度
            float checkAngle = Mathf.Min(avoidanceComp.Angle / 2, 60f); // 限制最大检测角度
            var leftDir = Quaternion.AngleAxis(-checkAngle, Vector3.up) * forward;
            var rightDir = Quaternion.AngleAxis(checkAngle, Vector3.up) * forward;

            float leftClearance = avoidanceComp.DetectionRadius;
            float rightClearance = avoidanceComp.DetectionRadius;

            Debug.DrawRay(selfPos, leftDir * avoidanceComp.DetectionRadius, Color.cyan);
            Debug.DrawRay(selfPos, rightDir * avoidanceComp.DetectionRadius, Color.magenta);

            if (DetectObstacle(selfPos, 0.5f, leftDir, out var leftHit,
                avoidanceComp.DetectionRadius))
            {
                leftClearance = leftHit.distance;
            }

            if (DetectObstacle(selfPos, 0.5f, rightDir, out var rightHit,
                avoidanceComp.DetectionRadius))
            {
                rightClearance = rightHit.distance;
            }

            // 选择更通畅的方向（增加阈值避免频繁切换）
            float clearanceThreshold = 1.0f; // 增加阈值

            if (rightClearance > leftClearance + clearanceThreshold)
                return 1;
            if (leftClearance > rightClearance + clearanceThreshold)
                return -1;

            // 如果两侧差不多，考虑目标方向
            Vector3 targetPos = GetCurrentTargetPosition(self);
            Vector3 toTarget = (targetPos - selfPos).normalized;
            float targetSide = Vector3.Dot(toTarget, Vector3.Cross(Vector3.up, forward));

            return targetSide >= 0 ? 1 : -1;
        }

        /// <summary>
        /// 计算切线方向
        /// </summary>
        private Vector3 CalculateTangentDirection(Vector3 toTarget, int directionSign)
        {
            if (toTarget.magnitude < 0.001f)
            {
                // 目标重合时，使用默认方向
                return directionSign * Vector3.right;
            }

            // 计算垂直于连线的切线方向
            Vector3 tangent = Vector3.Cross(Vector3.up, toTarget.normalized);
            return directionSign * tangent;
        }

        /// <summary>
        /// 判断是否需要切换方向（增加当前朝向检测）
        /// </summary>
        private bool ShouldSwitchDirection(Entity self, AvoidanceComponent avoidanceComp, Vector3 currentForward)
        {
            // 限制切换频率
            if (Time.time - avoidanceComp.DirectionChangeTime < 1.0f) // 增加到1秒
                return false;

            var selfPos = _positionStash.Get(self).position;

            // 检查当前避障方向是否仍然有效
            float checkAngle = avoidanceComp.LastDirectionSign * 60f;
            Vector3 avoidanceDir = Quaternion.AngleAxis(checkAngle, Vector3.up) * currentForward;

            // 检测当前避障方向前方是否有新的障碍物
            Debug.DrawRay(selfPos, avoidanceDir * avoidanceComp.DetectionRadius * 0.5f, Color.white);
            bool avoidancePathBlocked = DetectObstacle(selfPos, 0.5f, avoidanceDir,
                out var avoidHit, avoidanceComp.DetectionRadius * 0.5f,
                LayerMask.GetMask("Monster", "Player"));

            if (!avoidancePathBlocked)
            {
                // 当前避障方向通畅，不需要切换
                return false;
            }

            // 检测是否真的卡住了
            var currentPos = _positionStash.Get(self).position;
            float posDelta = Vector3.Distance(currentPos, avoidanceComp.LastPosition);
            float avoidanceDuration = Time.time - avoidanceComp.AvoidanceStartTime;

            // 只有在真的卡住且避障方向被阻塞时才切换
            bool isStuck = posDelta < 0.05f && avoidanceDuration > 1.5f;

            return isStuck && avoidancePathBlocked;
        }

        /// <summary>
        /// 切换避障方向
        /// </summary>
        private void SwitchAvoidanceDirection(ref AvoidanceComponent avoidanceComp, Entity self, Vector3 currentForward)
        {
            var selfPos = _positionStash.Get(self).position;

            // 重新评估方向，但不是简单反向
            int newDirection = SelectAvoidanceDirection(self, selfPos, currentForward);

            // 只有新方向确实更好时才切换
            if (newDirection != avoidanceComp.LastDirectionSign)
            {
                avoidanceComp.LastDirectionSign = newDirection;
                avoidanceComp.DirectionChangeTime = Time.time;
                avoidanceComp.AvoidanceStartTime = Time.time;
                avoidanceComp.LastPosition = selfPos;
            }
        }

        /// <summary>
        /// 重置避障状态
        /// </summary>
        private void ResetAvoidanceState(ref AvoidanceComponent avoidanceComp, Entity self)
        {
            avoidanceComp.Velocity = Vector3.zero;
            avoidanceComp.StartAvoidance = false;
            avoidanceComp.AvoidanceStartTime = 0f;
            avoidanceComp.LastPosition = _positionStash.Get(self).position;
            avoidanceComp.LastDirectionSign = 0; // 重置方向选择
        }

        /// <summary>
        /// 检测障碍物（SphereCast + Raycast双重检测）
        /// </summary>
        private bool DetectObstacle(Vector3 startPos, float radius, Vector3 direction,
            out RaycastHit hitInfo, float maxDistance, int layers = ~(1 << 0))
        {
            // SphereCast用于检测较大范围
            if (Physics.SphereCast(startPos, radius, direction, out hitInfo, maxDistance, layers))
                return true;

            // Raycast用于检测近距离精确碰撞
            return Physics.Raycast(startPos, direction, out hitInfo, maxDistance, layers);
        }

        /// <summary>
        /// 计算点到中轴线的垂直距离
        /// </summary>
        private float CalculateDistanceToAxis(Vector3 point, Vector3 axisOrigin, Vector3 axisDirection)
        {
            // 没有有效方向时，返回点到原点的距离
            if (axisDirection.magnitude < 0.1f)
            {
                return Vector3.Distance(point, axisOrigin);
            }

            Vector3 pointToOrigin = point - axisOrigin;
            axisDirection = axisDirection.normalized;

            // 投影到方向向量上
            float projection = Vector3.Dot(pointToOrigin, axisDirection);

            // 计算垂直分量
            Vector3 perpendicular = pointToOrigin - projection * axisDirection;

            return perpendicular.magnitude;
        }

        /// <summary>
        /// 获取当前实体的目标位置
        /// </summary>
        private Vector3 GetCurrentTargetPosition(Entity self)
        {
            if (_navMeshAgentStash.Has(self))
            {
                var agent = _navMeshAgentStash.Get(self).Agent;
                if (agent != null && agent.hasPath && agent.destination != Vector3.zero)
                {
                    return agent.destination;
                }
            }

            // 没有明确目标时，返回前方位置
            var selfPos = _positionStash.Get(self).position;
            var avoidanceComp = _avoidanceStash.Get(self);
            return selfPos + avoidanceComp.Velocity.normalized * 10f;
        }
    }
}
