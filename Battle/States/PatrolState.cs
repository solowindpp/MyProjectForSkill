using Animancer;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.Scenes;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle.States
{
    /// <summary>
    /// 巡逻状态
    /// </summary>
    public class PatrolState : BaseMoveState
    {
        public override int StateType => EStates.Patrol;

        private bool _hasTarget;
        private int _reachedCount;
        private bool _isWaiting;
        private float _waitTimer;
        private Vector3 _currentTargetPosition;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var self = element.Entity;

            // 初始化状态
            _reachedCount = 0;
            _isWaiting = false;
            _waitTimer = 0f;

            // 验证组件
            if (!ValidateComponents(self))
            {
                ExitState(element);
                return;
            }

            PickNextPatrolPoint(self);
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

            var patrolCount = Blackboard.Get<int>("patrolCount", 0);

            // 检查巡逻次数限制
            if (patrolCount > 0 && _reachedCount >= patrolCount)
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 处理等待逻辑
            if (_isWaiting)
            {
                _waitTimer -= Time.deltaTime;
                if (_waitTimer <= 0f)
                {
                    _isWaiting = false;
                    PlayMoveAnimation(self);
                }
                else return;
            }

            if (!_hasTarget) PickNextPatrolPoint(self);

            var stopDistanceThreshold = Blackboard.Get<float>("stopDistanceThreshold", 0.1f);
            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;

            // 检查是否到达当前路点
            if (Vector3.Distance(selfPos, _currentTargetPosition) <= stopDistanceThreshold)
            {
                _reachedCount++;
                PlayCompleteAnimation(self);

                var waitTime = Blackboard.Get<float>("waitTime", 0f);
                _isWaiting = true;
                _waitTimer = Mathf.Max(0f, waitTime);
                _hasTarget = false;
                Move(self, Vector3.zero);
                return;
            }

            // 执行移动
            ExecuteMovement(self, _currentTargetPosition, true);
        }

        protected override bool ValidateComponents(Entity self)
        {
            // 基类验证
            if (!base.ValidateComponents(self))
                return false;

            // 检查是否需要中断巡逻（找到目标）
            var findTargetBreakPatrol = Blackboard.Get<bool>("findTargetBreakPatrol", true);
            if (findTargetBreakPatrol)
            {
                if (ECSHelper.Instance.TargetStash.Has(self))
                {
                    var targetComp = ECSHelper.Instance.TargetStash.Get(self);
                    if (targetComp.HasTarget())
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private Vector3 GetPatrolCenter(Entity self)
        {
            var centerType = Blackboard.Get<int>("centerType", 0); // ECenterType.BornPoint

            switch (centerType)
            {
                case 0: // BornPoint
                    if (ECSHelper.Instance.BornTransformStash.Has(self))
                    {
                        var bornTransformComp = ECSHelper.Instance.BornTransformStash.Get(self);
                        return bornTransformComp.position;
                    }
                    break;

                case 1: // CurrentPosition
                    return ECSHelper.Instance.PositionStash.Get(self).position;

                case 2: // TargetPosition
                    if (ECSHelper.Instance.TargetStash.Has(self))
                    {
                        var targetComp = ECSHelper.Instance.TargetStash.Get(self);
                        if (targetComp.HasTarget() && ECSHelper.Instance.PositionStash.Has(targetComp.Target))
                        {
                            return ECSHelper.Instance.PositionStash.Get(targetComp.Target).position;
                        }
                    }
                    break;

                case 3: // DesignatedPosition
                    return ChapterController.Instance.TransformAreaPoint(Blackboard.Get<Vector3>("designatedPosition", Vector3.zero));
            }

            return Vector3.zero;
        }

        private bool PickNextPatrolPoint(Entity self)
        {
            Vector3 center = GetPatrolCenter(self);
            var randomInnerRadius = Blackboard.Get<float>("randomInnerRadius", 0f);
            var randomOuterRadius = Blackboard.Get<float>("randomOuterRadius", 5f);

            float inner = Mathf.Max(0f, randomInnerRadius);
            float outer = Mathf.Max(inner + 0.1f, randomOuterRadius);
            if (outer < inner)
            {
                (outer, inner) = (inner, outer);
            }

            var radius = Random.Range(inner, outer);
            var angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            var offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            var candidate = center + offset;

            if (NavMesh.SamplePosition(candidate, out var hit, 5f, NavMesh.AllAreas))
            {
                _currentTargetPosition = hit.position;
                _hasTarget = true;
                return true;
            }

            _hasTarget = false;
            return false;
        }

        private void PlayCompleteAnimation(Entity self)
        {
            var completeAnimationName = Blackboard.Get<string>("completeAnimationName", "");
            if (string.IsNullOrEmpty(completeAnimationName))
                return;

            if (!ECSHelper.Instance.AnimatorStash.Has(self))
                return;

            var animatorComp = ECSHelper.Instance.AnimatorStash.Get(self);
            animatorComp.controller.PlayAnimation(completeAnimationName);
        }
    }
}
