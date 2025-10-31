using NXII.MapEditor;
using NXII.UI.ActHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using QkFramework.Systems.UI;
using UnityEngine;

namespace NXII.Battle
{
    [DisallowMultipleComponent]
    public class ChestAwardTrigger : ActTrigger
    {
        public AwardType AwardType;
        private bool _isOpen;

        private Animator _animator;

        private void OnEnable()
        {
            this._animator = GetComponent<Animator>();
        }

        protected override void EnterLogic()
        {
            if (this._isOpen)
            {
                return;
            }

            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
            uiSystem.Open<ActHudView>(new ActHudData()
            {
                I18Key = this.I18Key,
                Target = this.transform,
                Type = nameof(ActHudType.ChestAward)
            });
        }

        protected override void ExitLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
        }

        public void OnGet()
        {
            this._isOpen = true;
            this._animator.SetTrigger("ChestOpen");
        }
    }
}
