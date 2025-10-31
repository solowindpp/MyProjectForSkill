using Mirror;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        ///  播放特效 服务器转发 不处理逻辑
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="duration"></param>
        [Command]
        public void PlayFxRequest(string asset, float duration)
        {
            this.PlayFxRPC(asset, duration, false);
        }
    }
}