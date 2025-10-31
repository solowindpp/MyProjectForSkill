using NXII.UI.ActHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using System;
using UnityEngine;

namespace NXII.Battle
{
    public sealed class ActHudTriggerExitEvent : EventArgs
    {
    }
    
    public class ActTrigger : MonoBehaviour
    {
        public string I18Key;
        
        private void OnTriggerEnter(Collider other)
        {
            if (!other.IsMy()) return;
            EnterLogic();
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.IsMy()) return;
            ExitLogic();
        }
        
        protected virtual void EnterLogic()
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
            uiSystem.Open<ActHudView>(new ActHudData()
            {
                I18Key = this.I18Key,
                Target = this.transform,
                Type = this.GetTypeName()
            });
        }
        
        protected virtual void ExitLogic()
        {
            QUnity.Dispatcher.Publish(this, new ActHudTriggerExitEvent());
            var uiSystem = QUnity.That.Get<IUISystem>();
            uiSystem.Close<ActHudView>();
        }
        
        protected virtual string GetTypeName()
        {
            return this.GetType().ToString();
        }
    }
}