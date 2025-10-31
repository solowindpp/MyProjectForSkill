using NXII.Battle.ECS;
using NXII.Helpers;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.Input;
using QkFramework.Systems.Input;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家特殊技能状态
    /// </summary>
    public class PlayerSpecialSkillState : PlayerBaseState
    {
        public override int StateType => EStates.SPECAIL_SKILL;
        private SkillInfo _skill;

        [Inject] public IInputSystem InputSystem { get; set; }

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            var playerSkillComp = ECSHelper.Instance.PlayerSkillStash.Get(entity);

            this._skill = playerSkillComp.Controller.Special.GetSkill();
            if (this._skill == null || this._skill.State == SkillState.Loading)
            {
                this.ExitState(element);
                return;
            }

            var inputComp = ECSHelper.Instance.InputStash.Get(entity);
            //立即转向到摇杆 或者 鼠标方向
            var axis = this.InputSystem.DeviceType == InputDeviceType.Gamepad
                ? inputComp.Controller.Axis
                : inputComp.Controller.MouseDir;
            if (axis != Vector2.zero)
            {
                var quaternion =
                    BattleHelper.Instance.GetRotationFromCameraToDir(inputComp.Controller.CameraForward,
                        axis);
                ref var rotationComp = ref ECSHelper.Instance.RotationStash.Get(entity);
                rotationComp.rotation = quaternion;
            }

            this._skill.FlowController.OnStop = () =>
            {
                var eventComp = ECSHelper.Instance.EventStash.Get(element.Entity);
                eventComp.dispatcher.Publish(this,
                    new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.SpecialAttackEnd, });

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
            };
            this._skill.EndTime = this._skill.StartTime = Time.time;
            this._skill.FlowController.Fire();
            var eventComp = ECSHelper.Instance.EventStash.Get(entity);
            eventComp.dispatcher.Publish(this,
                new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.SpecialAttackStart, });
        }


        public override void Update(IFsmElement element)
        {
            if (this._skill == null) return;
            this._skill.FlowController.ManualUpdate();
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            if (willChangeStateType == EStates.INSTANT_DOGE && _skill.FlowController.CanBreak) return true;
            return false;
        }

        public override void Exit(IFsmElement element)
        {
            if (this._skill != null && this._skill.FlowController != null &&
                this._skill.FlowController.InterruptStop() && ECSHelper.Instance.EventStash.Has(element.Entity))
            {
                var eventComp = ECSHelper.Instance.EventStash.Get(element.Entity);
                eventComp.dispatcher.Publish(this,
                    new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.SpecialAttackEnd, });
            }

            base.Exit(element);
        }
    }
}
