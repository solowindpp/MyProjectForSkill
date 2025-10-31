using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.Helpers;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    public class HealthVialAction : IInputAction
    {
        public bool Excute(Entity player, bool force = false)
        {
            int state = 0;
            if (BattleHelper.Instance.CanHealthVial(player))
            {
                var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(player);
                if (skillComp.Controller.HealthVial.IsReady)
                {
                    var hsmComp = ECSHelper.Instance.HsmStash.Get(player);
                    if (force)
                    {
                        state = hsmComp.hsm.ChangeStateForce(EStates.HealthVial);
                    }
                    else
                    {
                        state = hsmComp.hsm.ChangeState(EStates.HealthVial);
                    }
                }
                else
                {
                    //技能未准备好,todo..
                    QUnity.Logger.Log($" 血瓶技能未准备好");
                }
            }
            return state == EStates.INSTANT_DOGE;
        }
    }
}
