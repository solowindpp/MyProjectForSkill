using NXII.Battle.ECS;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using Scellecs.Morpeh;

namespace NXII.Battle.States
{
    /// <summary>
    /// 死亡状态
    /// </summary>
    public class DieState : ElementBaseState
    {
        public override int StateType => EStates.Die;

        [Inject] public IUISystem UISystem { get; set; }

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);

            if (ECSHelper.Instance.MonsterHpStash.Has(element.Entity))
            {
                var monsterBloodComp = ECSHelper.Instance.MonsterHpStash.Get(element.Entity);
                if (monsterBloodComp.View != null)
                    this.UISystem.Close(monsterBloodComp.View);
            }

            if (ECSHelper.Instance.TargetTipUIStash.Has(element.Entity))
            {
                ECSHelper.Instance.TargetTipUIStash.Remove(element.Entity);
            }

            if (ECSHelper.Instance.ColliderStash.Has(element.Entity))
            {
                ECSHelper.Instance.ColliderStash.Remove(element.Entity);
            }

            if (ECSHelper.Instance.NavMeshAgentStash.Has(element.Entity))
            {
                ECSHelper.Instance.NavMeshAgentStash.Remove(element.Entity);
            }

            //移除技能
            if (ECSHelper.Instance.SkillStash.Has(element.Entity))
            {
                ECSHelper.Instance.SkillStash.Remove(element.Entity);
            }

            //移除buff
            if (ECSHelper.Instance.BuffStash.Has(element.Entity))
            {
                ECSHelper.Instance.BuffStash.Remove(element.Entity);
            }

            if (ECSHelper.Instance.DieSkillStash.Has(element.Entity))
            {
                var dieSkillComponent = ECSHelper.Instance.DieSkillStash.Get(element.Entity);
                if (dieSkillComponent.Skill.State == SkillState.Loaded)
                {
                    dieSkillComponent.Skill.FlowController.OnStop = () =>
                    {
                        //死亡播放完毕,开始销毁GameObject
                        World.Default.RemoveEntity(element.Entity);
                    };
                    dieSkillComponent.Skill.FlowController.Fire();
                }
                else
                {
                    QUnity.Logger.LogError($"DieSkill is not loaded for entity {element.Entity.Id}. " +
                                           $"Current state: {dieSkillComponent.Skill.State}");
                }
            }
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return false;
        }
    }
}
