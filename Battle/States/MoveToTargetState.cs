using NXII.Battle.ECS;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 朝目标移动状态
    /// </summary>
    public class MoveToTargetState : BaseMoveState
    {
        public override int StateType => EStates.MoveToTarget;

        private Vector3 _currentTargetPosition;
        private float _singleTimeThreshold;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var self = element.Entity;

            // 从黑板读取distance参数
            var distance = Blackboard.Get<float>("distance", 0f);
            _singleTimeThreshold = distance;

            // 验证组件
            if (!ValidateComponents(self))
            {
                ExitState(element);
                return;
            }

            // 获取目标位置
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(hasTargetComp.Target);
            _currentTargetPosition = targetPositionComp.position;
        }

        public override void Update(IFsmElement element)
        {
            var self = element.Entity;

            // 验证组件（包括目标是否存活）
            if (!ValidateComponents(self))
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var target = hasTargetComp.Target;

            // 获取距离参数
            var dis = Blackboard.Get<float>("distance", 0f);
            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);

            // 计算双方半径之和作为最小距离，确保distance不小于双方半径相加
            float minDistance = 0f;
            if (ECSHelper.Instance.BodyRadiusStash.Has(target) && ECSHelper.Instance.BodyRadiusStash.Has(self))
            {
                var targetBodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(target);
                var selfBodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(self);
                minDistance = targetBodyRadius.Radius + selfBodyRadius.Radius;
            }

            // 使用Mathf.Max确保distance不小于双方半径相加
            dis = Mathf.Max(dis, minDistance);

            // 检查是否到达目标距离
            if (ECSHelper.Instance.DistanceWithPlayerStash.Has(self) && ECSHelper.Instance.PlayerTagStash.Has(target))
            {
                var distanceWithPlayerComp = ECSHelper.Instance.DistanceWithPlayerStash.Get(self);
                var tmpDis = distanceWithPlayerComp.GetDistance(target);
                if (tmpDis < dis)
                {
                    element.Hsm.ChangeState(EStates.IDLE);
                    return;
                }
            }
            else
            {
                if (navMeshHelper.IsReached(self, _currentTargetPosition, _singleTimeThreshold))
                {
                    element.Hsm.ChangeState(EStates.IDLE);
                    navMeshHelper.Reset();
                    return;
                }
            }

            // 更新目标位置并执行移动
            _currentTargetPosition = targetPositionComp.position;
            ExecuteMovement(self, _currentTargetPosition, true);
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
    }
}
