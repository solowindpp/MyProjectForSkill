using NXII.Battle.ECS;
using NXII.Helpers;
using QkFramework.Fsm;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家瞬闪状态
    /// </summary>
    public class PlayerInstantDodgeState : PlayerBaseState
    {
        public override int StateType => EStates.INSTANT_DOGE;
        private SkillInfo _dodgeSkill;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            var playerSkillComp = ECSHelper.Instance.PlayerSkillStash.Get(entity);

            this._dodgeSkill = playerSkillComp.Controller.Dodge.GetSkill();
            if (this._dodgeSkill == null || this._dodgeSkill.State != SkillState.Loaded)
            {
                this.ExitState(element);
                return;
            }

            //立即转向到摇杆方向
            var inputComp = ECSHelper.Instance.InputStash.Get(entity);
            var axis = inputComp.Controller.Axis;
            if (axis != Vector2.zero)
            {
                var quaternion =
                    BattleHelper.Instance.GetRotationFromCameraToDir(inputComp.Controller.CameraForward, axis);
                ref var rotationComp = ref ECSHelper.Instance.RotationStash.Get(entity);
                rotationComp.rotation = quaternion;
            }

            this._dodgeSkill.FlowController.OnStop = () =>
            {
                var eventComp = ECSHelper.Instance.EventStash.Get(element.Entity);
                eventComp.dispatcher.Publish(this,
                    new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.InstantDodgeEnd, });

                if (ECSHelper.Instance.InputStash.Has(entity))
                {
                    ref var inputComp = ref ECSHelper.Instance.InputStash.Get(entity);
                    if (inputComp.Controller.HasInputBuff())
                    {
                        inputComp.Controller.ExcuteInputBuff();
                    }
                    else
                    {
                        //移动
                        (element as Player)?.Hsm.ChangeStateForce(inputComp.Controller.Axis != Vector2.zero
                            ? EStates.Move
                            : EStates.IDLE);
                    }
                }
            };
            this._dodgeSkill.EndTime = this._dodgeSkill.StartTime = Time.time;
            // 临时移到fire之前
            var eventComp = ECSHelper.Instance.EventStash.Get(entity);
            eventComp.dispatcher.Publish(this,
                new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.InstantDodgeStart, });
            this._dodgeSkill.FlowController.Fire();
        }


        public override void Update(IFsmElement element)
        {
            if (this._dodgeSkill == null) return;
            this._dodgeSkill.FlowController.ManualUpdate();
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return false;
        }

        public override void Exit(IFsmElement element)
        {
            if (this._dodgeSkill != null)
            {
                if (this._dodgeSkill.FlowController.InterruptStop() &&
                    ECSHelper.Instance.EventStash.Has(element.Entity))
                {
                    var eventComp = ECSHelper.Instance.EventStash.Get(element.Entity);
                    eventComp.dispatcher.Publish(this,
                        new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.InstantDodgeEnd, });
                }
            }

            base.Exit(element);
        }
    }
}
