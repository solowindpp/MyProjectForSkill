using Mirror;
using NXII.Battle.ECS;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 0:没有选择地块;!=0:地块ID
        /// </summary>
        /// <param name="areaId"></param>
        [Command]
        public void PlayerSelectNextAreaRequest(int areaId)
        {
            // 在Server端变更值同步到所有Client
            this.SelectAreaId = areaId;
            ECSHelper.Instance.AreaInfoStash.Get(BattleGlobal.Instance.MyPlayer).selectAreaId = areaId;

            // 玩家是否选择了同一个地块
            foreach (var conn in NetworkServer.connections)
            {
                // 有玩家没有选择同一地块
                var player = conn.Value.identity.GetComponent<Player>();
                if (player.SelectAreaId != areaId)
                {
                    return;
                }
            }

            // 所有玩家都选择了同一地块
            foreach (var conn in NetworkServer.connections)
            {
                var player = conn.Value.identity.GetComponent<Player>();
                ref var component = ref ECSHelper.Instance.AreaInfoStash.Get(player.Entity);
                component.curAreaId = areaId;
                component.selectAreaId = 0;
                component.isEnterCurArea = false;
            }

            // 通知所有玩家切换地块
            SelectedAreaRPC(areaId);
        }
    }
}
