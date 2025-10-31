using NXII.Battle.ECS;
using NXII.Configs;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 远离目标状态
    /// </summary>
    public class RunawayState : BaseMoveState
    {
        public override int StateType => EStates.Runaway;

        private Vector3 _targetPosition;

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

            // 执行远离逻辑
            ExecuteRunawayLogic(self);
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

        private void ExecuteRunawayLogic(Entity self)
        {
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(hasTargetComp.Target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);
            var targetPosition = targetPositionComp.position;
            var velocity = GetVelocity(self) * Time.deltaTime;

            // 计算远离方向
            var dir = (selfPositionComp.position - targetPosition).normalized;
            var motion = dir * velocity;
            var finalPoint = selfPositionComp.position + motion;

            ExecuteMovement(self, finalPoint, true);
        }
    }
}
