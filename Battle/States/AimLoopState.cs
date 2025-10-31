using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    public class AimLoopState : ElementBaseState
    {
        private AimAnimationComponent _aimAnimationComp;

        public override int StateType => EStates.AIM_LOOP;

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

            PlayLoopAnimation(element);
        }

        public override void Update(IFsmElement element)
        {
            base.Update(element);
        }

        public override void Exit(IFsmElement element)
        {
            base.Exit(element);

            var entity = element.Entity;

            if (ECSHelper.Instance.AimAnimationStash.Has(entity))
            {
                ECSHelper.Instance.AimAnimationStash.Remove(entity);
            }
        }

        private void PlayLoopAnimation(IFsmElement element)
        {
            var animationName = _aimAnimationComp.LoopAnimationName;

            if (!string.IsNullOrEmpty(animationName))
            {
                var animatorComp = GetAnimatorComponent(element);
                animatorComp.controller.PlayAnimation(animationName);
            }
        }

        private AnimatorComponent GetAnimatorComponent(IFsmElement element)
        {
            var entity = element.Entity;
            return ECSHelper.Instance.AnimatorStash.Get(entity);
        }
    }
}
