using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    /// <summary>
    /// 瞬闪输入动作
    /// </summary>
    public struct InstantDodgeAction : IInputAction
    {
        public bool Excute(Entity player, bool force = false)
        {
            var hsmComp = ECSHelper.Instance.HsmStash.Get(player);
            int state = 0;
            if (ECSHelper.Instance.PlayerSkillStash.Has(player))
            {
                var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(player);
                if (skillComp.Controller.Dodge.IsReady)
                {
                    if (force)
                    {
                        state = hsmComp.hsm.ChangeStateForce(EStates.INSTANT_DOGE);
                    }
                    else
                    {
                        state = hsmComp.hsm.ChangeState(EStates.INSTANT_DOGE);
                    }
                }
                else
                {
                    //技能未准备好,todo..
                    QUnity.Logger.Log($" 瞬闪技能未准备好");
                }
            }
            else
            {
                QUnity.Logger.LogError("玩家没有技能组件，无法使用瞬闪技能");
            }

            return state == EStates.INSTANT_DOGE;
        }
    }
}
