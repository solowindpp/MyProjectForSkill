using Mirror;
using NXII.Battle.ECS;
using NXII.Cmds;
using NXII.UI.ActHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Api.UI;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 通知所有玩家，开始战斗
        /// </summary>
        [ClientRpc]
        private void StartFightRPC()
        {
            // 开始战斗流程
            QUnity.That.Get<ICmdSystem>().Excute<AreaStartFightCommand>();
        }
    }
}
