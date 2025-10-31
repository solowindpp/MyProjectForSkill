using Mirror;
using NXII.Battle.ECS;
using NXII.UI.ActHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 所有玩家都选择了同一个地块
        /// </summary>
        [ClientRpc]
        private void SelectedAreaRPC(int areaId)
        {
            var areaInfoComponent = ECSHelper.Instance.AreaInfoStash.Get(BattleGlobal.Instance.MyPlayer);
            if (areaInfoComponent.curAreaId == areaId)
            {
                areaInfoComponent.curAreaId = areaId;
                areaInfoComponent.selectAreaId = 0;
                areaInfoComponent.isEnterCurArea = false;
            }

            // 所有玩家都预加载地块，开关门操作
            Scenes.ChapterController.Instance.OnChangeCurArea(areaId);
            QUnity.That.Get<IUISystem>().Close<ActHudView>();

            // 通知服务器上，这个玩家地块切换完毕
            this.PlayerChangeCurAreaEndRequest(areaId);
        }
    }
}
