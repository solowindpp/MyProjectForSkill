using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    /// <summary>
    /// 特殊攻击输入动作
    /// </summary>
    public struct SpecialAttackAction : IInputAction
    {
        public bool Excute(Entity player, bool force = false)
        {
            var hsmComp = ECSHelper.Instance.HsmStash.Get(player);
            int state = 0;
            if (ECSHelper.Instance.PlayerSkillStash.Has(player))
            {
                var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(player);
                if (skillComp.Controller.Special.IsReady)
                {
                    if (force)
                    {
                        state = hsmComp.hsm.ChangeStateForce(EStates.SPECAIL_SKILL);
                    }
                    else
                    {
                        state = hsmComp.hsm.ChangeState(EStates.SPECAIL_SKILL);
                    }
                }
                else
                {
                    //技能未准备好,todo..
                    QUnity.Logger.Log($" 特殊技能未准备好");
                }
            }
            else
            {
                QUnity.Logger.LogError("玩家没有技能组件，无法使用特殊技能");
            }

            return state == EStates.SPECAIL_SKILL;
        }
    }
}
