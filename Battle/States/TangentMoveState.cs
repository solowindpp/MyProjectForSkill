using NXII.Battle.ECS;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 切线移动状态
    /// </summary>
    public class TangentMoveState : BaseMoveState
    {
        public override int StateType => EStates.TangentMove;

        private bool _isWaiting;
        private float _waitTimer;
        private int _currentMoveCount;
        private bool _isClockwise;
        private bool _isFirstMove;
        private float _currentRadius;
        private Vector3 _currentTargetPosition;
        private float _stopDistanceThreshold;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var self = element.Entity;

            // 从黑板读取参数
            var initialRadius = Blackboard.Get<float>("initialRadius", 6f);
            var targetRadius = Blackboard.Get<float>("targetRadius", 3f);
            _stopDistanceThreshold = Blackboard.Get<float>("stopDistanceThreshold", 0.5f);

            // 初始化状态
            _currentRadius = Mathf.Max(initialRadius, targetRadius);
            _currentMoveCount = 0;
            _isFirstMove = true;
            _isWaiting = false;
            _waitTimer = 0f;

            // 验证组件
            if (!ValidateComponents(self))
            {
                ExitState(element);
                return;
            }

            // 检查是否已在目标半径内
            if (IsWithinTargetRadius(self))
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 计算首次切线目标
            CalculateTangentTarget(self);
        }

        public override void Update(IFsmElement element)
        {
            var self = element.Entity;

            // 验证组件
            if (!ValidateComponents(self))
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            var maxMoveCount = Blackboard.Get<int>("maxMoveCount", 10);
            var targetRadius = Blackboard.Get<float>("targetRadius", 3f);

            // 检查移动次数限制
            if (_currentMoveCount >= maxMoveCount)
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 检查是否到达目标半径
            if (IsWithinTargetRadius(self))
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 处理等待逻辑
            if (_isWaiting)
            {
                _waitTimer -= Time.deltaTime;
                if (_waitTimer <= 0)
                {
                    _isWaiting = false;
                    CalculateTangentTarget(self);
                }
                return;
            }

            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;

            // 检查是否到达当前目标点
            if (Vector3.Distance(selfPos, _currentTargetPosition) <= _stopDistanceThreshold)
            {
                _currentMoveCount++;

                var waitTimeAfterMove = Blackboard.Get<float>("waitTimeAfterMove", 0.5f);
                var radiusDecay = Blackboard.Get<float>("radiusDecay", 0.5f);

                _isWaiting = true;
                _waitTimer = waitTimeAfterMove;
                _currentRadius = Mathf.Max(targetRadius, _currentRadius - radiusDecay);
                return;
            }

            // 执行移动
            ExecuteMovement(self, _currentTargetPosition, false);
        }

        protected override bool ValidateComponents(Entity self)
        {
            // 基类的验证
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

        private bool IsWithinTargetRadius(Entity self)
        {
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var target = hasTargetComp.Target;

            if (target.Id == 0 || !ECSHelper.Instance.PositionStash.Has(target))
                return false;

            var targetRadius = Blackboard.Get<float>("targetRadius", 3f);
            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);

            return Vector3.Distance(selfPositionComp.position, targetPositionComp.position) <= targetRadius;
        }

        private void CalculateTangentTarget(Entity self)
        {
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var target = hasTargetComp.Target;
            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);

            Vector3 toTarget = targetPositionComp.position - selfPositionComp.position;
            toTarget.y = 0;
            toTarget.Normalize();

            // 确定旋转方向
            if (_isFirstMove)
            {
                _isClockwise = Random.Range(0f, 1f) > 0.5f;
                _isFirstMove = false;
            }
            else
            {
                var isAlwaysReverse = Blackboard.Get<bool>("isAlwaysReverse", false);
                _isClockwise = isAlwaysReverse ? !_isClockwise : Random.Range(0f, 1f) > 0.5f;
            }

            // 计算切线方向
            Vector3 tangentDirection = _isClockwise ?
                new Vector3(toTarget.z, 0, -toTarget.x) :
                new Vector3(-toTarget.z, 0, toTarget.x);

            // 计算目标圆心到切点的向量
            Vector3 radiusVector = tangentDirection * _currentRadius;
            // 计算切点位置
            Vector3 tangentPoint = targetPositionComp.position + radiusVector;
            // 计算移动方向（从当前位置指向切点）
            Vector3 moveDirection = (tangentPoint - selfPositionComp.position);
            moveDirection.y = 0;
            moveDirection.Normalize();

            // 计算实际移动目标点（限制最大移动距离）
            var maxMoveDistance = Blackboard.Get<float>("maxMoveDistance", 5f);
            float actualMoveDistance = Mathf.Min(maxMoveDistance,
                Vector3.Distance(selfPositionComp.position, tangentPoint));

            _currentTargetPosition = selfPositionComp.position + moveDirection * actualMoveDistance;

            // NavMesh采样
            if (UnityEngine.AI.NavMesh.SamplePosition(_currentTargetPosition, out var hit, 10f, UnityEngine.AI.NavMesh.AllAreas))
            {
                _currentTargetPosition = hit.position;
            }
        }
    }
}
