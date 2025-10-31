using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using QkFramework.Utils;
using Scellecs.Morpeh;
using System.Collections.Generic;
using System.Linq;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 被击状态
    /// </summary>
    public class BeHitState : BaseStrongControlState
    {
        public override int StateType => EStates.BEHIT;
        private List<string> _stateNameList;
        private string _currentState;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            if (ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                if (_stateNameList == null || _stateNameList.Count <= 0)
                {
                    var comp = GetAnimatorComponent(element);
                    var tmpList = comp.controller.AllAnimations;

                    if (tmpList is { Count: > 0 })
                    {
                        _stateNameList = tmpList
                            .Where(x => x.Clip.name.Contains("BeHit"))
                            .Select(x => x.Clip.name).ToList();

                        if (_stateNameList.Count <= 0)
                        {
                            QUnity.Logger.LogError("没有找到被击动画");
                            return;
                        }

                        var index = Random.Range(0, _stateNameList.Count);
                        _currentState = _stateNameList[index];
                    }
                }

                if (ECSHelper.Instance.BeHitBackStash.Has(entity))
                {
                    element.Hsm.ChangeState(EStates.KNOCKBACK);
                }

                RegisterAnimationFinished(element);
            }
        }

        public override void Exit(IFsmElement element)
        {
            base.Exit(element);
        }

        private void RegisterAnimationFinished(IFsmElement element)
        {
            var animatorComp = GetAnimatorComponent(element);
            var animator = animatorComp.controller;
            var state = animator.PlayAnimation(_currentState);

            if (state != null)
            {
                state.Events(QUnity.SharedOwner).OnEnd = () =>
                {
                    if (element.Hsm.CurrentState().StateType == EStates.BEHIT)
                        element.Hsm.ChangeStateForce(EStates.IDLE);
                };
            }
            else
            {
                element.Hsm.ChangeStateForce(EStates.IDLE);
            }
        }

        private AnimatorComponent GetAnimatorComponent(IFsmElement element)
        {
            return ECSHelper.Instance.AnimatorStash.Get(element.Entity);
        }

        public override bool CanBreak(IFsmElement element,int willChangeStateType)
        {
            return willChangeStateType == EStates.KNOCKBACK || willChangeStateType == EStates.Die;
        }
    }
}
