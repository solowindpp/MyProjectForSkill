using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.States;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 死亡
        /// </summary>
        [ClientRpc]
        public void PlayerDieRPC()
        {
            if (!ECSHelper.Instance.DieTagStash.Has(this.Entity))
            {
                ECSHelper.Instance.DieTagStash.Add(this.Entity);
                //复活
                this.Hsm.ChangeStateForce(EStates.PlayerDie);
            }

        }
    }
}
