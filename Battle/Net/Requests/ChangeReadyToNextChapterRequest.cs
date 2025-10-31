using Mirror;
using NXII.Battle.ECS;


namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 变更章节切换Ready状态
        /// </summary>
        [Command]
        public void ChangeReadyToNextChapterRequest(bool isReady)
        {
            // 在Server端变更值同步到所有Client
            this.IsReadyToBattle = isReady;
            ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer).isReady = this.IsReadyToBattle;

            // 玩家是否全部都准备好了
            foreach (var conn in NetworkServer.connections)
            {
                // 有玩家没有选择同一地块
                var player = conn.Value.identity.GetComponent<Player>();
                if (!player.IsReadyToBattle)
                {
                    return;
                }
            }

            // 所有玩家都准备好了
            foreach (var conn in NetworkServer.connections)
            {
                var player = conn.Value.identity.GetComponent<Player>();
                ECSHelper.Instance.ChapterInfoStash.Get(player.Entity).isReady = false;
                // 将值同步到所有客户端
                player.IsReadyToBattle = false;
            }

            var nextChapterId = Scenes.ChapterController.Instance.GetCurChapterId() + 1;
            // 通知所有玩家切换章节
            ChangeChapterStartRPC(nextChapterId);
        }
    }
}