using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using Scellecs.Morpeh;

namespace NXII.Battle.States
{
    public abstract class PlayerBaseState :ElementBaseState
    {
        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            ref var stateComp = ref ECSHelper.Instance.StateStash.Get(element.Entity);
            stateComp.state = this.StateType;
        }
    }
}
