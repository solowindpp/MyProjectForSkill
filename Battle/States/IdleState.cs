using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using System.Collections.Generic;
using System.Linq;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 待机状态
    /// </summary>
    public class IdleState : ElementBaseState
    {
        private List<string> _stateNameList;
        private string _currentState;
        private bool _isAnimationFinished;

        public override int StateType => EStates.IDLE;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            var animatorStash = World.Default.GetStash<AnimatorComponent>();
            if (animatorStash.Has(entity))
            {
                if (_stateNameList == null || _stateNameList.Count <= 0)
                {
                    var comp = animatorStash.Get(entity);
                    var tmpList = comp.controller.AllAnimations;

                    if (tmpList is { Count: > 0 })
                    {
                        _stateNameList = tmpList
                            .Where(x => x.Clip.name.Contains("Idle"))
                            .Select(x => x.Clip.name).ToList();

                        if (_stateNameList.Count <= 0)
                        {
                            QUnity.Logger.LogError("没有找到待机动画");
                            return;
                        }

                        var index = Random.Range(0, _stateNameList.Count);
                        _currentState = _stateNameList[0];
                    }
                }

                RegisterAnimationFinished(element);
            }
        }

        public override void Exit(IFsmElement element)
        {
            base.Exit(element);
            _stateNameList?.Clear();
            _stateNameList = null;
        }

        private void RegisterAnimationFinished(IFsmElement element)
        {
            var animatorComp = GetAnimatorComponent(element);
            var animator = animatorComp.controller;
            var state = animator.PlayAnimation(_currentState);
            if (state != null)
            {
                state.Events(QUnity.SharedOwner).OnEnd = () => OnAnimationFinished(element);
            }
        }

        private void OnAnimationFinished(IFsmElement element)
        {
           // PlayNextIdleAnimation(element);
        }

        private void PlayNextIdleAnimation(IFsmElement element)
        {
            if (_stateNameList != null && _stateNameList.Count > 0)
            {
                var animatorComp = GetAnimatorComponent(element);
                var animator = animatorComp.controller;

                if (!string.IsNullOrEmpty(_currentState))
                {
                    var currentState = animator.GetCurrentState();
                    if (currentState != null)
                    {
                        currentState.Stop();
                    }
                }

                if (_stateNameList.Count is > 0 and <= 1)
                {
                    var state = animator.PlayAnimation(_stateNameList[0]);
                    _currentState = _stateNameList[0];

                    if (state != null)
                    {
                        state.Events(QUnity.SharedOwner).OnEnd = () => OnAnimationFinished(element);
                    }
                }
                else if (_stateNameList.Count > 1)
                {
                    var index = Random.Range(0, _stateNameList.Count);
                    var tmp = _stateNameList[index];
                    var state = animator.PlayAnimation(tmp);
                    _currentState = tmp;

                    if (state != null)
                    {
                        state.Events(QUnity.SharedOwner).OnEnd = () => OnAnimationFinished(element);
                    }
                }

                _isAnimationFinished = false;
            }
        }

        private AnimatorComponent GetAnimatorComponent(IFsmElement element)
        {
            return ECSHelper.Instance.AnimatorStash.Get(element.Entity);
        }
    }
}
