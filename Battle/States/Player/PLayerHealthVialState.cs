using NXII.Battle.ECS;
using QkFramework.Fsm;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 血瓶状态
    /// </summary>
    public class PLayerHealthVialState : PlayerBaseState
    {
        public override int StateType => EStates.HealthVial;
        private SkillInfo _skill;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            var playerSkillComp = ECSHelper.Instance.PlayerSkillStash.Get(entity);

            this._skill = playerSkillComp.Controller.HealthVial.GetSkill();
            if (this._skill == null || this._skill.State != SkillState.Loaded)
            {
                this.ExitState(element);
                return;
            }

            this._skill.FlowController.OnStop = () =>
            {
                //回血
                if (!entity.IsAlive()) return;
                var hp = entity.GetIntProperty(AttributesType.Hp);
                var maxHp = entity.GetIntProperty(AttributesType.MaxHp);
                var hvPecent = entity.GetFloatProperty(AttributesType.HVRTotalPercentF);
                var addHp = maxHp * hvPecent;
                var newHp = entity.AddHp((int)addHp);
                if (hp != newHp)
                {
                    //加血成功，扣除次数
                    entity.AddHealthVial(-1);
                }

                //执行后面逻辑
                var eventComp = ECSHelper.Instance.EventStash.Get(element.Entity);
                eventComp.dispatcher.Publish(this,
                    new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.HealthVialEnd });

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
            this._skill.StartTime = Time.time;
            this._skill.FlowController.Fire();
            var eventComp = ECSHelper.Instance.EventStash.Get(entity);
            eventComp.dispatcher.Publish(this,
                new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.HealthVialStart });
        }

        public override void Update(IFsmElement element)
        {
            if (this._skill == null) return;
            this._skill.FlowController.ManualUpdate();
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            if (!element.Entity.IsAlive()) return false;
            var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(element.Entity);
            var skill = skillComp.Controller.HealthVial.GetSkill();
            if (skill == null) return true;
            if ((willChangeStateType == EStates.INSTANT_DOGE || willChangeStateType == EStates.BEHIT) && skill.FlowController.CanBreak) return true;
            return false;
        }

        public override void Exit(IFsmElement element)
        {
            if (this._skill != null)
            {
                this._skill.EndTime = Time.time;
                this._skill.FlowController.InterruptStop();
            }

            base.Exit(element);
        }
    }
}
