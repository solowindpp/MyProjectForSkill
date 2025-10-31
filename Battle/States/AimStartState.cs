using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Fsm;

namespace NXII.Battle.States
{
    public class AimStartState : ElementBaseState
    {
        private string _currentAnimationName;
        private AimAnimationComponent _aimAnimationComp;

        public override int StateType => EStates.AIM_START;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);

            var entity = element.Entity;
            if (!ECSHelper.Instance.AimAnimationStash.Has(entity))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(entity);
                hsmComp.hsm.ChangeState(EStates.IDLE);
                return;
            }

            _aimAnimationComp = ECSHelper.Instance.AimAnimationStash.Get(entity);
            PlayStartAnimation(element);
        }

        public override void Update(IFsmElement element)
        {
            base.Update(element);
        }

        private void PlayStartAnimation(IFsmElement element)
        {
            var animationName = _aimAnimationComp.StartAnimationName;

            if (string.IsNullOrEmpty(animationName))
            {
                TransitionToLoopState(element);
                return;
            }

            var animatorComp = GetAnimatorComponent(element);
            animatorComp.controller.PlayAnimation(animationName);
            _currentAnimationName = animationName;
            RegisterAnimationFinished(element);
        }

        private void RegisterAnimationFinished(IFsmElement element)
        {
            var animatorComp = GetAnimatorComponent(element);
            var animator = animatorComp.controller;
            var state = animator.PlayAnimation(_currentAnimationName);
            if (state == null)
            {
                TransitionToLoopState(element);
                return;
            }

            state.Events(QUnity.SharedOwner).OnEnd = () => { TransitionToLoopState(element); };
        }

        private void TransitionToLoopState(IFsmElement element)
        {
            var hsmComp = ECSHelper.Instance.HsmStash.Get(element.Entity);
            hsmComp.hsm.ChangeState(EStates.AIM_LOOP);
        }

        private AnimatorComponent GetAnimatorComponent(IFsmElement element)
        {
            var entity = element.Entity;
            return ECSHelper.Instance.AnimatorStash.Get(entity);
        }
    }
}
