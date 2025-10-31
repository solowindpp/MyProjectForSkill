using GameMain.Scripts.NXII.UI.Battle;
using Mirror;
using NXII.Battle.Scenes;
using NXII.Cmds;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Api.UI;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 通知所有玩家,所有玩家都进入了新的场景
        /// </summary>
        [ClientRpc]
        private void ChangeChapterEndRPC()
        {
            // 打开章节标题
            QUnity.That.Get<IUISystem>().Open<ChapterOpenView>(null, new QkFramework.Systems.UI.UICallbackHandler()
            {
                // 打开章节标题后
                OnAfterShow = (view, data) =>
                {
                    // 关闭Loading
                    QUnity.That.Get<IUISystem>().Close<BattleLoadingView>();
                }
            });
        }
    }
}
