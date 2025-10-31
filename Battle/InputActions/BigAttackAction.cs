using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    /// <summary>
    /// 大招Action
    /// </summary>
    public struct BigAttackAction : IInputAction
    {
        public bool Excute(Entity player, bool force = false)
        {
            if (!player.IsAlive()) return false;
            var hsmComp = ECSHelper.Instance.HsmStash.Get(player);
            if (hsmComp.hsm.IsInState(EStates.PlayerBigSKill))
            {
                //已经在 大招中
                return false;
            }

            int state = 0;

            //判断Mana
            var mana = player.GetIntProperty(AttributesType.Mana);
            var manaMax = player.GetIntProperty(AttributesType.ManaMax);
            if (mana >= manaMax)
            {
                //可以放大招
                state= hsmComp.hsm.ChangeStateForce(EStates.PlayerBigSKill);
            }
            else
            {
                QUnity.Logger.Log($"Mana不足, 当前Mana {mana}/{manaMax}");
            }

            return state == EStates.PlayerBigSKill;
        }
    }
}
