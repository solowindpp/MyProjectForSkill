using NXII.Battle.ECS;
using NXII.UI.Death;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家死亡状态
    /// </summary>
    public class PlayerDieState : ElementBaseState
    {
        [Inject] public IUISystem UISystem { get; set; }
        public override int StateType => EStates.PlayerDie;

        public override async void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;

            bool isSingleGameMode = QUnity.GlobalSetting.GetValue<GameNetMode>(GlobalValueDefine.GameNetMode) ==
                                    GameNetMode.Local;
            //本地玩家死亡，并且当前是单机，直接播放死亡UI
            if (ECSHelper.Instance.LocalPlayerTagStash.Has(entity) && isSingleGameMode)
            {
                //打开死亡UI
                await this.UISystem.Open<DeathView>();
            }

            if (ECSHelper.Instance.DieSkillStash.Has(entity))
            {
                var skillComp = ECSHelper.Instance.DieSkillStash.Get(entity);
                if (skillComp.Skill.State == SkillState.Loaded)
                {
                    skillComp.Skill.FlowController.OnStop = () => { };
                    skillComp.Skill.FlowController.Fire();
                }
                else
                {
                    QUnity.Logger.LogError($"DieSkill is not loaded for entity {entity.Id}. " + $"Current state: {skillComp.Skill.State}");
                }
            }
        }

        public override bool CanBreak(IFsmElement element,int willChangeStateType)
        {
            return false;
        }
    }
}
