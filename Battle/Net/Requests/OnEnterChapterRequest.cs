using Mirror;
using NXII.Battle.ECS;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 玩家进入新的章节之后
        /// </summary>
        /// <param name="chapterId"></param>
        /// <param name="firstAreaId"></param>
        [Command]
        private void OnEnterChapterRequest(int chapterId, int firstAreaId)
        {
            // 设置出生点
            var bronPoint = Scenes.ChapterController.Instance.GetChapterBronPoint(this.PlayerIndex);
            this.transform.position = bronPoint;

            // 设置玩家的当前地块Id
            ref var chapterComponent = ref ECSHelper.Instance.ChapterInfoStash.Get(this.Entity);
            chapterComponent.curChapterId = chapterId;
            chapterComponent.isReady = false;

            ref var areaComp = ref ECSHelper.Instance.AreaInfoStash.Get(this.Entity);
            areaComp.curAreaId = firstAreaId;
            areaComp.selectAreaId = 0;
            areaComp.isEnterCurArea = true;

            // 设置选择地块，并同步到所有客户端
            this.SelectAreaId = 0;

            // 初始化区域奖励
            this.Server_RandomAreaAward();

            // 玩家是否全部都进入了新的地块
            foreach (var conn in NetworkServer.connections)
            {
                // 有玩家没有选择同一地块
                var player = conn.Value.identity.GetComponent<Player>();
                if (player.PlayerId == this.PlayerId)
                {
                    continue;
                }

                if (ECSHelper.Instance.AreaInfoStash.Get(player.Entity).curAreaId != firstAreaId)
                {
                    return;
                }
            }

            // 玩家全部都章节切换完毕，服务器初始化地块事件
            Scenes.ChapterController.Instance.InitAreaEvents();

            // 通知所有客户端，全部都进入地块了
            this.ChangeChapterEndRPC();
        }
    }
}
