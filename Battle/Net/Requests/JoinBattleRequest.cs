using Mirror;

namespace NXII.Battle
{
 
    public partial class Player
    {
        /// <summary>
        /// 加入BattleRoom
        /// </summary>
        [Command]
        public void JoinBattleRequest()
        {
            var index = Server.RoomInfo.Instance.PlayerJoinRoom(this.PlayerId);
            if (index != -1)
            {
                // 设置玩家的PlayerIndex，会同步到Client
                this.PlayerIndex = index;
            }
        }
    }   
}