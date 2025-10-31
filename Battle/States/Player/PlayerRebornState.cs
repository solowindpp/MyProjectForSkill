using NXII.Battle.ECS;
using QkFramework;
using QkFramework.Fsm;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家重生状态
    /// </summary>
    public class PlayerRebornState : ElementBaseState
    {
        public override int StateType => EStates.PlayerReborn;

        private SkillFlowController _skill;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            if (ECSHelper.Instance.RebornSkillStash.Has(entity))
            {
                var skillComp = ECSHelper.Instance.RebornSkillStash.Get(entity);
                if (skillComp.Skill.State == SkillState.Loaded)
                {
                    skillComp.Skill.FlowController.OnStop = () =>
                    {
                        if (ECSHelper.Instance.DieTagStash.TryRemove(entity))
                        {
                            var maxHp = entity.GetIntProperty(AttributesType.MaxHp);
                            entity.SetIntProperty(AttributesType.HpBase, maxHp);
                            ref var inputComp = ref ECSHelper.Instance.InputStash.Get(entity);
                            if (inputComp.Controller.HasInputBuff())
                            {
                                inputComp.Controller.ExcuteInputBuff();
                            }
                            else
                            {
                                element.Hsm.ChangeStateForce(EStates.IDLE);
                            }
                        }
                        else
                        {
                            //重生失败
                            QUnity.Logger.LogError($"Failed to remove DieTag for entity {entity.Id} during rebirth.");
                        }
                    };
                    this._skill = skillComp.Skill.FlowController;
                    this._skill.Fire();
                }
                else
                {
                    QUnity.Logger.LogError($"RebornSkill is not loaded for entity {entity.Id}. " +
                                           $"Current state: {skillComp.Skill.State}");
                }
            }
        }


        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return false;
        }

        public override void Exit(IFsmElement element)
        {
            if (element.Entity.IsAlive())
            {
                ECSHelper.Instance.DieTagStash.TryRemove(element.Entity);
                if (this._skill != null && this._skill.InterruptStop())
                {
                    QUnity.Logger.LogError($"重生技能被中断，Entity: {element.Entity.Id}");
                }
            }

            base.Exit(element);
        }
    }
}
