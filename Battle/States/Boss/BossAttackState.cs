using QkFramework.Fsm;

namespace NXII.Battle.States
{
    /// <summary>
    /// Boss 技能攻击状态
    /// </summary>
    public class BossAttackState : AttackState
    {
        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            if (_skill == null || _skill.State != SkillState.Loaded) return false;
            if (willChangeStateType == EStates.Die && _skill.FlowController.CanBreak) return true;
            return false;
        }
    }
}
