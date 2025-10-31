using NXII.MapEditor;
using NXII.UI.ActHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using UnityEngine;

namespace NXII.Battle
{
    [DisallowMultipleComponent]
    public class SelectAreaTrigger : ActTrigger
    {
        private int _areaId;

        public void SetAreaId(int areaId)
        {
            this._areaId = areaId;
        }

        protected override void EnterLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
            uiSystem.Open<ActHudView>(new ActHudData()
            {
                Target = this.transform, Type = nameof(ActHudType.AreaSelect), AreaId = _areaId
            });
        }

        protected override void ExitLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
        }
    }
}
