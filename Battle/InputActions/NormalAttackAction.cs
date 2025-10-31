using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    /// <summary>
    /// 普通攻击输入动作
    /// </summary>
    public struct NormalAttackAction : IInputAction
    {
        public bool Excute(Entity player, bool force = false)
        {
            var viewComp = player.GetComponent<ViewComponent>();
            int state = 0;

            if (force)
            {
               state= viewComp.View.Hsm.ChangeStateForce(EStates.NORMAL_ATTACK);
            }
            else
            {
                state= viewComp.View.Hsm.ChangeState(EStates.NORMAL_ATTACK);
            }

            return state == EStates.NORMAL_ATTACK;
        }
    }
}
