using NXII.Battle.States;
using QkFramework.Fsm;

namespace NXII.Battle
{
    /// <summary>
    /// Boss
    /// </summary>
    public class Boss : Monster
    {
        public override ElementType EType => ElementType.Boss;

        protected override void InitStates()
        {
            this.Hsm.AddLayer(new SecondStateLayer(this));
            this.Hsm.AddState(new MoveState());
            this.Hsm.AddState(new BossAttackState());
            this.Hsm.AddState<SecondStateLayer>(new BeHitBackState());
            this.Hsm.AddState(new AimStartState());
            this.Hsm.AddState(new AimLoopState());
            this.Hsm.AddState(new BeHitState());
            this.Hsm.AddState(new DieState());
            this.Hsm.AddState(new BornState());
            this.Hsm.AddState(new ReadyToBattleState());
            this.Hsm.AddState(new DizzinessState());
            this.Hsm.AddState(new FreezeState());
        }
    }
}
