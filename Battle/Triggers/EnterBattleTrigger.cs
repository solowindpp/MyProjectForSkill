using NXII.Battle.ECS.Components;
using NXII.Cmds;
using NXII.UI.BattleLobby.ReadyPanel;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Api.UI;
using Scellecs.Morpeh;

namespace NXII.Battle
{
    public class EnterBattleTrigger : ActTrigger
    {
        protected override void EnterLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            var cmdSystem = QUnity.That.Get<ICmdSystem>();
            uiSystem.Close<ReadyPanelView>();
            uiSystem.Open<ReadyPanelView>(new ReadyPanelData()
            {
                I18Key = BattleGlobal.Instance.MyPlayer.Has<ReadyToBattleComponent>() ? "是否取消准备" : "是否准备",
                OnConfirm = () =>
                {
                    cmdSystem.Excute<PlayerReadyCommand>();
                }
            });
        }

        protected override void ExitLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ReadyPanelView>();
        }
    }
}