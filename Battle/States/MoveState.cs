using Animancer;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using Scellecs.Morpeh;

namespace NXII.Battle.States
{
    public class MoveState : ElementBaseState
    {
        public override int StateType => EStates.Move;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            var animatorStash = World.Default.GetStash<AnimatorComponent>();
            if (animatorStash.Has(entity))
            {
                var power = Blackboard.Get<float>("power", 1f);
                var comp = animatorStash.Get(entity);
                comp.controller.PlayAnimation("Monster_Move_A", 0, power);
            }
        }
    }
}
