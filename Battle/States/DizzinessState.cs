using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Helpers;
using QkFramework;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 眩晕状态
    /// </summary>
    public class DizzinessState : BaseStrongControlState
    {
        public override int StateType => EStates.Dizziness;

        private string _stunStart;
        private string _stunLoop;
        private string _stunEnd;

        private bool _isExit = false; //已经退出了状态
        private Entity _fxEntity;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            if (!entity.IsAlive()) return;

            ref var dizzinessComp = ref ECSHelper.Instance.DizzinessStash.Get(entity);
            dizzinessComp.InDizziness = true;
            dizzinessComp.Index++;

            this._stunStart = this._stunLoop = this._stunEnd = string.Empty;
            this._isExit = false;

            var positionComp = ECSHelper.Instance.PositionStash.Get(entity);
            var rotationComp = ECSHelper.Instance.RotationStash.Get(entity);
            //播放特效
            this._fxEntity = BattleHelper.Instance.CreateEffect("Stun_FX", element.Entity,
                positionComp.position, Vector3.zero, Vector3.one, OffsetPositionType.Relative,
                rotationComp.rotation.eulerAngles, Vector3.zero, 0, entity, null, FollowPivot.Top, true,
                false);

            //播放眩晕动画
            var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
            var tmpList = animatorComp.controller.AllAnimations;
            foreach (var animationInfo in tmpList)
            {
                string clipName = animationInfo.Clip.name;
                if (clipName.Contains("Stun_Start"))
                {
                    this._stunStart = clipName;
                }

                if (clipName.Contains("Stun_Loop"))
                {
                    this._stunLoop = clipName;
                }

                if (clipName.Contains("Stun_End"))
                {
                    this._stunEnd = clipName;
                }
            }

            if (string.IsNullOrEmpty(this._stunStart) || string.IsNullOrEmpty(this._stunLoop) ||
                string.IsNullOrEmpty(this._stunEnd))
            {
                return; //没有眩晕动画
            }

            var state = animatorComp.controller.PlayAnimation(this._stunStart);
            if (state != null)
            {
                state.Events(QUnity.SharedOwner).OnEnd = () =>
                {
                    if (!this._isExit)
                    {
                        animatorComp.controller.PlayAnimation(this._stunLoop);
                    }
                };
            }
        }

        public override void Exit(IFsmElement element)
        {
            this._isExit = true;
            if (this._fxEntity.IsAlive())
            {
                this._fxEntity.Destroy();
            }
            var entity = element.Entity;
            if (!entity.IsAlive()) return;
            ref var dizzinessComp = ref ECSHelper.Instance.DizzinessStash.Get(entity);
            dizzinessComp.InDizziness = false;
            base.Exit(element);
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
