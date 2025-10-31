using Mirror;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// RPC播放特效
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="duration"></param>
        [ClientRpc]
        private void PlayFxRPC(string asset, float duration, bool isLocalPlayer)
        {
            // 如果是本地玩家，则不播放特效   
            if (!isLocalPlayer && this.isLocalPlayer) return;
            // 其它Player播放特效
        }
    }
}