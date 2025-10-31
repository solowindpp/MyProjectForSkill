using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Helpers;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家眩晕状态
    /// </summary>
    public class PlayerDizzinessState : BaseStrongControlState
    {
        public override int StateType => EStates.Dizziness;

        private readonly string ANI_START_NAME = "Player_Stun_Start";
        private readonly string ANI_LOOP_NAME = "Player_Stun_Loop";
        private readonly string ANI_END_NAME = "Player_Stun_End";

        private int state = 0;
        private Entity _fxEntity;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;

            if (!ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                this.ExitState(element);
                return;
            }

            this.state = 0;

            var positionComp = ECSHelper.Instance.PositionStash.Get(entity);
            var rotationComp = ECSHelper.Instance.RotationStash.Get(entity);
            //播放特效
            this._fxEntity = BattleHelper.Instance.CreateEffect("Stun_FX", element.Entity,
                positionComp.position, Vector3.zero, Vector3.one, OffsetPositionType.Relative,
                rotationComp.rotation.eulerAngles, Vector3.zero, 0, entity, null, FollowPivot.Top, true,
                false);


            var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
            var state = animatorComp.controller.PlayAnimation(this.ANI_START_NAME);
            if (state != null)
            {
                state.Events(this).OnEnd = () => OnStartAnimationFinished(animatorComp, element);
            }
        }

        private void OnStartAnimationFinished(AnimatorComponent comp, IFsmElement element)
        {
            comp.controller.PlayAnimation(this.ANI_LOOP_NAME);
        }

        public override void Update(IFsmElement element)
        {
            var entity = element.Entity;
            if (!entity.IsAlive() || !ECSHelper.Instance.PlayerDizzinessStash.Has(entity) ||
                !ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                this.ExitState(element);
                return;
            }

            if (state != 0) return;
            ref var dizzinessComp = ref ECSHelper.Instance.PlayerDizzinessStash.Get(entity);
            dizzinessComp.Duration -= Time.deltaTime;
            if (dizzinessComp.Duration <= 0)
            {
                this.state = 1;
                var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
                var animState = animatorComp.controller.PlayAnimation(this.ANI_END_NAME);
                if (animState != null)
                {
                    animState.Events(this).OnEnd = () => ExitState(element);
                }
                else
                {
                    this.ExitState(element);
                }
            }
        }


        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return willChangeStateType == EStates.INSTANT_DOGE && this.state == 1;
        }

        public override void Exit(IFsmElement element)
        {
            if (this._fxEntity.IsAlive())
            {
                this._fxEntity.Destroy();
            }
            ECSHelper.Instance.PlayerDizzinessStash.TryRemove(element.Entity);
            base.Exit(element);
        }
    }
}
