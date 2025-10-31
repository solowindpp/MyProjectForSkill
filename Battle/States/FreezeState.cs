using NXII.Battle.ECS;
using QkFramework.Fsm;
using Scellecs.Morpeh;

namespace NXII.Battle.States
{
    /// <summary>
    /// 被定身状态
    /// </summary>
    public class FreezeState : BaseStrongControlState
    {
        public override int StateType => EStates.Freeze;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            if (!entity.IsAlive()) return;

            if (ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
                animatorComp.controller.Pause();
            }
        }

        public override void Update(IFsmElement element)
        {
            var entity = element.Entity;
            if (!entity.IsAlive())
            {
                //已死亡，直接退出当前状态
                this.ExitState(element);
                return;
            }
        }

        public override void Exit(IFsmElement element)
        {
            var entity = element.Entity;
            if (!entity.IsAlive()) return;
            if (ECSHelper.Instance.FreezeStash.Has(entity))
            {
                ref var comp = ref ECSHelper.Instance.FreezeStash.Get(entity);
                comp.Count--;
                if (comp.Count <= 0)
                {
                    this.ResumeAnimator(entity);
                    ECSHelper.Instance.FreezeStash.Remove(entity);
                }
            }
            else
            {
                this.ResumeAnimator(entity);
            }
            base.Exit(element);
        }

        private void ResumeAnimator(Entity entity)
        {
            if (ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
                animatorComp.controller.Resume();
            }
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            var entity = element.Entity;
            if (!entity.IsAlive()) return false;
            if (willChangeStateType == EStates.Die) return true;
            return false;
        }

        public override bool CanChangeToState(BaseState state)
        {
            if (state.StateType == EStates.Die) return true;
            return false;
        }
    }
}
