using Mirror;
using NXII.Battle.ECS;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 开始地块战斗
        /// </summary>
        [Command]
        public void StartAreaFightRequest()
        {
            // 没有进入地块的玩家进行传送
            foreach (var conn in NetworkServer.connections)
            {
                // 有玩家没有选择同一地块
                var player = conn.Value.identity.GetComponent<Player>();
                var component = ECSHelper.Instance.AreaInfoStash.Get(player.Entity);
                if (!component.isEnterCurArea)
                {
                    // 传送至出生点
                    // todo
                }
            }
        }
    }
}