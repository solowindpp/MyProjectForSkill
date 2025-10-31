using Mirror;
using NXII.Battle.ECS;
using QkFramework;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 玩家进入区域事件触发器请求
        /// </summary>
        [Command]
        public void EnterAreaEventTriggerRequest(string areaEventID)
        {
            QUnity.Logger.Log($"AreaTrigger: {areaEventID}!!!");
            QUnity.Dispatcher.Publish(this, new BattleEventDefine.EnterAreaTriggerEvent()
            {
                Tag = areaEventID
            });
        }
    }
}
