using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 重生
        /// </summary>
        [ClientRpc]
        public void PlayerRebornRPC()
        {
            if (!ECSHelper.Instance.DieTagStash.Has(this.Entity))
            {
                ECSHelper.Instance.DieTagStash.Add(this.Entity);
            }
            this.Hsm.ChangeStateForce(EStates.PlayerReborn);
            // else
            // {
            //     QUnity.Logger.LogError($"Player 已经存在 DieTag 了，不能重复添加");
            // }
            //复活
        }
    }
}
