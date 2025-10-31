using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.Scenes;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 玩家进入当前地块
        /// </summary>
        [Command]
        public void EnterAreaRequest(bool isEnter)
        {
            var stash = ECSHelper.Instance.AreaInfoStash;
            stash.Get(BattleGlobal.Instance.MyPlayer).isEnterCurArea = isEnter;
            // 从地块出去
            if (!isEnter)
            {
                return;
            }

            // 所有玩家都进入了当前地块
            foreach (var conn in NetworkServer.connections)
            {
                var player = conn.Value.identity.GetComponent<Player>();
                if (!stash.Get(player.Entity).isEnterCurArea)
                {
                    return;
                }
            }

            // 服务器初始化地块事件
            ChapterController.Instance.InitAreaEvents();

            // 通知所有玩家开始战斗
            StartFightRPC();
        }
    }
}
