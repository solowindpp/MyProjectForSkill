using NXII.Battle.ECS;
using NXII.Configs;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家大招变身状态
    /// </summary>
    public class PlayerBigSkillState : ElementBaseState
    {
        public override int StateType => EStates.PlayerBigSKill;

        [Inject] public IMDBSystem MdbSystem { get; set; }

        private SkillFlowController _skill;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var furnaceComp = ECSHelper.Instance.FurnaceStash.Get(this.Entity);
            var config = this.MdbSystem.GetRow<Furnace>(furnaceComp.furnaceID);

            var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(this.Entity);
            this._skill = skillComp.Controller.Big.BigSkill.FlowController;
            this._skill.OnStop = () =>
            {
                ref var inputComp = ref ECSHelper.Instance.InputStash.Get(this.Entity);
                if (inputComp.Controller.HasInputBuff())
                {
                    inputComp.Controller.ExcuteInputBuff();
                }
                else
                {
                    element.Hsm.ChangeStateForce(EStates.IDLE);
                }
            };
            this._skill.Fire();
            var eventComp = ECSHelper.Instance.EventStash.Get(this.Entity);
            eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.EnterBigSkillStateEvent());
            eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.BigAttackStart, });
        }


        public override bool CanBreak(IFsmElement IFsmElement, int willChangeStateType)
        {
            return false;
        }

        public override void Exit(IFsmElement element)
        {
            base.Exit(element);
            if (!this.Entity.IsAlive()) return;
            this._skill?.InterruptStop();
            QUnity.Logger.Log($"退出大招状态 {this.Entity.Id}");
        }
    }
}
