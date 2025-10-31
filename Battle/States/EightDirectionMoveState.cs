using NXII.Battle.ECS;
using NXII.ECS.Enums;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle.States
{
    /// <summary>
    /// 八方向移动状态
    /// </summary>
    public class EightDirectionMoveState : BaseMoveState
    {
        public override int StateType => EStates.EightDirectionMove;

        private Vector3 _targetPosition;
        private float _startTime;
        private float _timeThreshold;
        private float _stopDistanceThreshold;

        // 用于方向计算
        private Vector3 _initialForward;
        private Vector3 _initialRight;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var self = element.Entity;

            // 验证组件
            if (!ValidateComponents(self))
            {
                ExitState(element);
                return;
            }

            // 从黑板读取参数
            var direction = Blackboard.Get<int>("direction", 0); // EightDirection
            var distance = Blackboard.Get<float>("distance", 5f);
            var distanceType = Blackboard.Get<int>("distanceType", 0); // MoveDistanceType
            _stopDistanceThreshold = Blackboard.Get<float>("stopDistanceThreshold", 0.1f);

            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;

            // 计算初始方向向量（两种模式都需要）
            CalculateInitialDirections(self);

            // 根据距离类型计算目标位置
            if (distanceType == 0) // FixedDistance
            {
                // 计算固定距离目标位置
                _targetPosition = CalculateFixedDistanceTargetPosition(selfPos, (EightDirection)direction, distance);
            }
            else // SpecifiedDistance
            {
                // 计算指定距离目标位置（在目标周围的圆上）
                _targetPosition = CalculateSpecifiedDistanceTargetPosition(self, (EightDirection)direction, distance);
            }

            // 计算超时时间
            var velocity = GetVelocity(self);
            _timeThreshold = velocity > 0
                ? (Vector3.Distance(selfPos, _targetPosition) / velocity) * 1.5f
                : 10f;

            _startTime = Time.time;
        }

        public override void Update(IFsmElement element)
        {
            var self = element.Entity;

            // 检查超时
            if (Time.time - _startTime > _timeThreshold)
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 检查是否到达目标
            if (navMeshHelper.IsReached(self, _targetPosition, _stopDistanceThreshold))
            {
                element.Hsm.ChangeState(EStates.IDLE);
                navMeshHelper.Reset();
                return;
            }

            // 执行移动
            ExecuteMovement(self, _targetPosition, false);
        }

        protected override bool ValidateComponents(Entity self)
        {
            // 基类验证
            if (!base.ValidateComponents(self))
                return false;

            // 检查目标相关组件
            if (!ECSHelper.Instance.TargetStash.Has(self))
                return false;

            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);

            return hasTargetComp.HasTarget() &&
                   !ECSHelper.Instance.DieTagStash.Has(hasTargetComp.Target) &&
                   ECSHelper.Instance.PositionStash.Has(hasTargetComp.Target);
        }

        /// <summary>
        /// 计算初始方向向量（基于朝向目标）
        /// </summary>
        private void CalculateInitialDirections(Entity self)
        {
            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;
            var targetComp = ECSHelper.Instance.TargetStash.Get(self);
            var targetPos = ECSHelper.Instance.PositionStash.Get(targetComp.Target).position;

            var dir2Target = (targetPos - selfPos).normalized;
            var rot = Quaternion.LookRotation(dir2Target, Vector3.up);

            _initialForward = rot * Vector3.forward;
            _initialRight = rot * Vector3.right;
            _initialForward.y = 0;
            _initialRight.y = 0;
            _initialForward.Normalize();
            _initialRight.Normalize();
        }

        /// <summary>
        /// 固定距离模式：从当前位置沿指定方向移动
        /// </summary>
        private Vector3 CalculateFixedDistanceTargetPosition(Vector3 currentPosition, EightDirection direction, float distance)
        {
            Vector3 moveDirection = GetDirectionVector(direction);
            Vector3 targetPos = currentPosition + moveDirection * distance;

            if (NavMesh.SamplePosition(targetPos, out var hit, 5f, NavMesh.AllAreas))
            {
                return hit.position;
            }

            return targetPos;
        }

        /// <summary>
        /// 指定距离模式：在目标周围的圆上找到最合适的点
        /// </summary>
        private Vector3 CalculateSpecifiedDistanceTargetPosition(Entity self, EightDirection direction, float distance)
        {
            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;
            var targetComp = ECSHelper.Instance.TargetStash.Get(self);
            var targetPos = ECSHelper.Instance.PositionStash.Get(targetComp.Target).position;

            Vector3 idealPoint = GetCirclePointByDirection(targetPos, selfPos, distance, direction);
            return FindNearestReachablePointOnCircle(selfPos, targetPos, idealPoint, distance);
        }

        private Vector3 GetCirclePointByDirection(Vector3 centerPos, Vector3 selfPos, float radius, EightDirection dir)
        {
            // 对于SpecifiedDistance，重新定义方向的含义
            // Forward = 在目标和自己之间
            // Back = 在目标后方（越过目标）

            Vector3 fromTargetToSelf = (selfPos - centerPos).normalized;
            Vector3 rightDir = Vector3.Cross(Vector3.up, fromTargetToSelf).normalized;

            Vector3 directionVector;
            switch (dir)
            {
                case EightDirection.Forward:
                    directionVector = fromTargetToSelf;  // 朝向自己
                    break;
                case EightDirection.Back:
                    directionVector = -fromTargetToSelf;  // 远离自己
                    break;
                case EightDirection.Right:
                    directionVector = rightDir;
                    break;
                case EightDirection.Left:
                    directionVector = -rightDir;
                    break;
                // ... 处理其他方向
                default:
                    directionVector = fromTargetToSelf;
                    break;
            }

            Vector3 circlePoint = centerPos + directionVector * radius;
            circlePoint.y = centerPos.y;

            return circlePoint;
        }

        /// <summary>
        /// 在圆上寻找最近的可达点
        /// </summary>
        private Vector3 FindNearestReachablePointOnCircle(Vector3 selfPos, Vector3 centerPos, Vector3 idealPoint, float radius)
        {
            // 首先尝试理想点
            if (IsPointReachable(selfPos, idealPoint, out Vector3 reachablePoint))
            {
                return reachablePoint;
            }

            // 如果理想点不可达，在圆弧上搜索
            Vector3 bestPoint = selfPos;
            float bestDistance = float.MaxValue;
            bool foundValid = false;

            // 搜索策略：从理想点开始，向两侧扩展搜索
            float searchAngleStep = 15f; // 每次搜索15度
            int maxSearchSteps = 12; // 最多搜索180度

            for (int i = 1; i <= maxSearchSteps; i++)
            {
                for (int sign = -1; sign <= 1; sign += 2) // 正负两个方向
                {
                    float angleOffset = i * searchAngleStep * sign;
                    Vector3 searchPoint = RotatePointAroundCenter(idealPoint, centerPos, angleOffset);

                    if (IsPointReachable(selfPos, searchPoint, out Vector3 validPoint))
                    {
                        float dist = Vector3.Distance(selfPos, validPoint);
                        if (dist < bestDistance)
                        {
                            bestDistance = dist;
                            bestPoint = validPoint;
                            foundValid = true;
                        }
                    }
                }

                // 如果找到有效点，可以提前结束
                if (foundValid && i >= 3)
                {
                    break;
                }
            }

            return foundValid ? bestPoint : selfPos;
        }

        /// <summary>
        /// 将点绕中心旋转指定角度
        /// </summary>
        private Vector3 RotatePointAroundCenter(Vector3 point, Vector3 center, float angle)
        {
            Vector3 dir = point - center;
            dir.y = 0;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);
            Vector3 rotatedDir = rotation * dir;
            return center + rotatedDir;
        }

        /// <summary>
        /// 检查点是否可达
        /// </summary>
        private bool IsPointReachable(Vector3 fromPos, Vector3 toPos, out Vector3 reachablePos)
        {
            reachablePos = toPos;

            // 在目标点附近采样NavMesh上的有效点
            if (!NavMesh.SamplePosition(toPos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                return false;
            }

            reachablePos = hit.position;
            return true;
        }

        /// <summary>
        /// 根据八方向枚举获取方向向量
        /// </summary>
        private Vector3 GetDirectionVector(EightDirection dir)
        {
            switch (dir)
            {
                case EightDirection.Forward:
                    return _initialForward;
                case EightDirection.ForwardRight:
                    return (_initialForward + _initialRight).normalized;
                case EightDirection.Right:
                    return _initialRight;
                case EightDirection.BackRight:
                    return (-_initialForward + _initialRight).normalized;
                case EightDirection.Back:
                    return -_initialForward;
                case EightDirection.BackLeft:
                    return (-_initialForward - _initialRight).normalized;
                case EightDirection.Left:
                    return -_initialRight;
                case EightDirection.ForwardLeft:
                    return (_initialForward - _initialRight).normalized;
                default:
                    return _initialForward;
            }
        }
    }
}
