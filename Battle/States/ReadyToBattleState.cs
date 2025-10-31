using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using QkFramework.Utils;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 战斗准备状态 - 不可被打断的强控制状态
    /// </summary>
    public class ReadyToBattleState : BaseStrongControlState
    {
        public override int StateType => EStates.READYTOBATTLE;

        private float _startTime;
        private float _duration;
        private bool _isAnimationBased;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);

            var entity = element.Entity;
            if (!ECSHelper.Instance.ReadyToBattleStash.Has(entity))
            {
                element.Hsm.ChangeStateForce(EStates.IDLE);
                return;
            }

            var readyToBattleComp = ECSHelper.Instance.ReadyToBattleStash.Get(entity);
            _duration = readyToBattleComp.Duration;
            _startTime = Time.time;

            if (!string.IsNullOrEmpty(readyToBattleComp.AnimationName))
            {
                _isAnimationBased = true;
                PlayAnimation(element, readyToBattleComp.AnimationName, readyToBattleComp.BlendInTime);
            }
            else
            {
                _isAnimationBased = false;
            }
        }

        public override void Update(IFsmElement element)
        {
            base.Update(element);

            if (!_isAnimationBased)
            {
                if (Time.time - _startTime >= _duration)
                {
                    element.Hsm.ChangeStateForce(EStates.IDLE);
                    return;
                }
            }
        }

        public override void Exit(IFsmElement element)
        {
            base.Exit(element);

            var entity = element.Entity;
            if (ECSHelper.Instance.ReadyToBattleStash.Has(entity))
            {
                ECSHelper.Instance.ReadyToBattleStash.Remove(entity);
            }
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return willChangeStateType == EStates.Die;
        }

        private void PlayAnimation(IFsmElement element, string animationName, float blendInTime)
        {
            var entity = element.Entity;
            if (!ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                _isAnimationBased = false;
                return;
            }

            var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
            var animator = animatorComp.controller;
            var state = animator.PlayAnimation(animationName);

            if (state != null)
            {
                state.Events(this).OnEnd = () =>
                {
                    if (Time.time - _startTime >= _duration)
                    {
                        element.Hsm.ChangeStateForce(EStates.IDLE);
                    }
                    else
                    {
                        _isAnimationBased = false;
                    }
                };
            }
            else
            {
                _isAnimationBased = false;
            }
        }
    }
}
