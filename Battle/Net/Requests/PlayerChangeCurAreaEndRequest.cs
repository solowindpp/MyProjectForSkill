using Mirror;
using NXII.Battle.ECS;
using NXII.MapEditor;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 玩家已经变更地块结束
        /// </summary>
        [Command]
        private void PlayerChangeCurAreaEndRequest(int areaID)
        {
            // 变更自己的地块信息
            this.SelectAreaId = 0;
            ref var areaComp = ref ECSHelper.Instance.AreaInfoStash.Get(this.Entity);
            areaComp.selectAreaId = 0;
            areaComp.curAreaId = areaID;
            areaComp.isEnterCurArea = false;

            // 初始化区域奖励
            this.Server_RandomAreaAward();

            // 玩家是否全部都章节切换完毕
            // foreach (var conn in NetworkServer.connections)
            // {
            //     // 有玩家没有选择同一地块
            //     var player = conn.Value.identity.GetComponent<Player>();
            //     if (player.SelectAreaId != 0)
            //     {
            //         return;
            //     }
            // }

            // 玩家全部都章节切换完毕，服务器初始化地块事件
            // Scenes.ChapterController.Instance.InitAreaEvents();
        }
    }
}
