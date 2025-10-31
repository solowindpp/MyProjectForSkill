using NXII.Battle.ECS;
using QkFramework.Fsm;

namespace NXII.Battle.States
{
    public abstract class BaseStrongControlState : ElementBaseState, IStrongControlState
    {
        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var self = element.Entity;
            if(!self.IsAlive())return;
            if (!ECSHelper.Instance.InStrongControlStateStash.Has(self))
            {
                ECSHelper.Instance.InStrongControlStateStash.Add(self);
            }
            ref var comp = ref ECSHelper.Instance.InStrongControlStateStash.Get(self);
            comp.Count++;
        }

        public override void Exit(IFsmElement element)
        {
            base.Exit(element);
            var self = element.Entity;
            if(!self.IsAlive())return;
            if (!ECSHelper.Instance.InStrongControlStateStash.Has(self)) return;
            ref var comp = ref ECSHelper.Instance.InStrongControlStateStash.Get(self);
            comp.Count--;
            if (comp.Count <= 0)
            {
                ECSHelper.Instance.InStrongControlStateStash.Remove(self);
            }
        }
    }
}
