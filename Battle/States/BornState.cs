using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Configs;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.UI;

namespace NXII.Battle.States
{
    public class BornState : ElementBaseState
    {
        public override int StateType => EStates.Born;

        [Inject] public IUISystem UISystem { get; set; }
        [Inject] public IMDBSystem MdbSystem { get; set; }

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);

            if (ECSHelper.Instance.BornSkillStash.Has(element.Entity))
            {
                var bornSkillComponent = ECSHelper.Instance.BornSkillStash.Get(element.Entity);
                if (bornSkillComponent.Skill.State == SkillState.Loaded)
                {
                    bornSkillComponent.Skill.FlowController.OnStop = () =>
                    {
                        var hsmCom = ECSHelper.Instance.HsmStash.Get(element.Entity);
                        hsmCom.hsm.ChangeStateForce(EStates.IDLE);
                    };
                    bornSkillComponent.Skill.FlowController.Fire();
                }
                else
                {
                    var hsmCom = ECSHelper.Instance.HsmStash.Get(element.Entity);
                    hsmCom.hsm.ChangeStateForce(EStates.IDLE);

                    QUnity.Logger.LogError($"BornSkill is not loaded for entity {element.Entity.Id}. " +
                                           $"Current state: {bornSkillComponent.Skill.State}");
                }
            }
            else
            {
                var hsmCom = ECSHelper.Instance.HsmStash.Get(element.Entity);
                hsmCom.hsm.ChangeStateForce(EStates.IDLE);

                QUnity.Logger.LogError($"BornSkill is not found for entity {element.Entity.Id}");
            }
        }

        public override void Exit(IFsmElement element)
        {
            var monsterConfigIDComp = ECSHelper.Instance.MonsterConfigIDStash.Get(element.Entity);
            var monsterConfig = MdbSystem.GetRow<MonsterConfig>(monsterConfigIDComp.ID);
            if (monsterConfig != null)
            {
                switch (monsterConfig.Type)
                {
                    case 1:
                    case 2:
                    case 3:
                        ECSHelper.Instance.TargetTipUIStash.Add(element.Entity);
                        break;
                }
            }

            ECSHelper.Instance.MonsterHpStash.Add(element.Entity);
            ECSHelper.Instance.AvatarStash.Get(element.Entity).Spawn?.Go.SetActive(true);

            if (ECSHelper.Instance.InvincibleStash.Has(element.Entity))
            {
                ref var invincibleComp = ref ECSHelper.Instance.InvincibleStash.Get(element.Entity);
                invincibleComp.Count--;
                if (invincibleComp.Count <= 0)
                    ECSHelper.Instance.InvincibleStash.Remove(element.Entity);
            }

            if (ECSHelper.Instance.BornTagStash.Has(element.Entity))
                ECSHelper.Instance.BornTagStash.Remove(element.Entity);

            var bornSkillComponent = ECSHelper.Instance.BornSkillStash.Get(element.Entity);
            if (bornSkillComponent.Skill.FlowController.InterruptStop())
            {
                QUnity.Logger.LogError($"出生技能被中断，Entity: {element.Entity.Id}");
            }

            base.Exit(element);
        }


        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return false;
        }
    }
}
