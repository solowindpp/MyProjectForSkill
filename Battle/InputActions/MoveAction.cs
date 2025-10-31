using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    /// <summary>
    /// 移动攻击输入动作
    /// </summary>
    public struct MoveAction : IInputAction
    {
        public bool Excute(Entity player, bool force = false)
        {
            int state = 0;
            var viewComp = player.GetComponent<ViewComponent>();
            state = viewComp.View.Hsm.ChangeState(EStates.Move);
            return state == EStates.Move;
        }
    }
}
