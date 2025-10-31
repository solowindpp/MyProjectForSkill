using NXII.Battle.ECS;
using QkFramework;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using System.Linq;

namespace NXII.Battle.States
{
    public class AttackState : ElementBaseState
    {
        public override int StateType => EStates.ATTACK;

        protected SkillInfo _skill;
        private bool _isOnlyCheckComplete;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            this.Attack(entity);
        }

        public override void Update(IFsmElement element)
        {
            if (_skill == null) return;
            if (_skill.FlowController.State == RuningState.Stopped)
            {
                element.Hsm.ChangeStateForce(EStates.IDLE);
            }
        }


        private void Attack(Entity entity)
        {
            if (!ECSHelper.Instance.SkillStash.Has(entity)) return;

            ref var skillComp = ref ECSHelper.Instance.SkillStash.Get(entity);
            var skillId = Blackboard.Get<int>("skillID", 0);
            _isOnlyCheckComplete = Blackboard.Get<bool>("isOnlyCheckComplete", false);

            if (skillId == 0)
            {
                QUnity.Logger.LogError($"EntityID:{entity.Id}，技能名为空");
                return;
            }

            _skill = skillComp.Skills.FirstOrDefault(x => x.Id == skillId);

            if (_skill != null)
            {
                if (_skill.State != SkillState.Loaded)
                {
                    QUnity.Logger.LogError($"技能未加载完成,ID:{skillId},State:{_skill.State}");
                    return;
                }

                _skill.FlowController.Fire();
            }
            else
            {
                QUnity.Logger.LogError($"[AttackState]技能不存在,ID:{skillId}");
            }
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            if (_skill == null || _skill.State != SkillState.Loaded) return false;

            if ((willChangeStateType == EStates.BEHIT && _skill.FlowController.CanBreak && !_isOnlyCheckComplete) ||
                willChangeStateType == EStates.Die) return true;

            return false;
        }

        public override void Exit(IFsmElement element)
        {
            if (_skill != null) ExitAttack(element);
            base.Exit(element);
        }

        private void ExitAttack(IFsmElement element)
        {
            if (_skill != null && this._skill.FlowController != null) this._skill.FlowController.InterruptStop();
        }
    }
}
