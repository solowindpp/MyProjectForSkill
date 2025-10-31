using Mirror;
using NXII.Battle.ECS;
using NXII.Cmds;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 跳转指定章节
        /// </summary>
        /// <param name="chapterId"></param>
        [ClientRpc]
        private void ChangeChapterStartRPC(int chapterId)
        {
            // 章节相同，不处理
            if (ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer).curChapterId == chapterId)
            {
                return;
            }

            this._characterController.enabled = false;
            CmdSystem.Excute<DisablePlayerControlCommand>();

            var fsm = new ChangeChapterFsm();
            fsm.Start(new ChangeChapterFsmData() { ChapterId = chapterId });
        }
    }
}