using NXII.Battle.ECS;
using NXII.UI.ActHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;

namespace NXII.Battle
{
    public class NextChapterReadyTrigger : ActTrigger
    {
        protected override void EnterLogic()
        {
            var data = new ActHudData();
            data.Target = this.transform;
            data.Type = nameof(ActHudType.ChapterReady);

            var component = ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer);
            if (component.isReady)
            {
                data.I18Key = "I18Key_取消";
            }
            else
            {
                data.I18Key = "I18Key_准备";
            }

            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
            uiSystem.Open<ActHudView>(data);
        }

        protected override void ExitLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
        }
    }
}
