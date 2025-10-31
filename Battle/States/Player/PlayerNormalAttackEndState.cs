using NXII.Battle.ECS;
using QkFramework;
using QkFramework.Fsm;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家普通攻击 尾招 状态
    /// </summary>
    public class PlayerNormalAttackEndState : PlayerBaseState
    {
        public override int StateType => EStates.NORMAL_ATTACK_END;
        private AnimatorStateInfo _stateInfo;

        private bool _isExit = false;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            if (!entity.IsAlive())
            {
                this.ExitState(element);
                return;
            }

            if (!ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                element.Hsm.ChangeStateForce(EStates.IDLE);
                return;
            }

            var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
            var state = animatorComp.controller.GetCurrentState();
            string endName = $"{state.Clip?.name}_End";

            if (animatorComp.controller.HasAnimation(endName))
            {
                QUnity.Logger.Log($"[PlayerNormalAttackEndState] Enter");
                state = animatorComp.controller.PlayAnimation(endName);
                state.Events(this).OnEnd ??= () =>
                {
                    if (_isExit)
                        this.ToNextState(element);
                };
                _isExit = true;
            }
            else
            {
                this.ToNextState(element);
            }
        }

        private void ToNextState(IFsmElement element)
        {
            var entity = element.Entity;
            var inputComp = ECSHelper.Instance.InputStash.Get(entity);
            element.Hsm.ChangeStateForce(inputComp.Controller.Axis != Vector2.zero ? EStates.Move : EStates.IDLE);
        }

        public override void Exit(IFsmElement element)
        {
            _isExit = false;
            base.Exit(element);
        }
    }
}
