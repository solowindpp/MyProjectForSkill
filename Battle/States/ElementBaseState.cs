using NXII.Battle.ECS;
using QkFramework.Fsm;
using Scellecs.Morpeh;

namespace NXII.Battle.States
{
    public abstract class ElementBaseState :BaseState
    {
        protected Entity @Entity;

        public override void Enter(IFsmElement element)
        {
            this.Entity = element.Entity;
            if (! this.Entity.IsAlive())
            {
                this.ExitState(element);
                return;
            }
            base.Enter(element);
            ref var stateComp = ref ECSHelper.Instance.StateStash.Get( this.Entity);
            stateComp.state = this.StateType;
        }
    }
}
