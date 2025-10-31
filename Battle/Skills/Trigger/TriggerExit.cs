using System;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace  NXII.Battle
{
    public class TriggerExit : MonoBehaviour
    {
        public Action<Entity, Collider, object> OnTriggerExitAction;

        private Entity _entity;
        private object _userData;

        public void Init(Entity entity, object userData = null)
        {
            this._entity = entity;
            this._userData = userData;
        }


        private void OnTriggerExit(Collider other)
        {
            if (this.OnTriggerExitAction != null)
            {
                if (QUnity.Profiler.Enable)
                {
                    QUnity.Profiler.DoActionLogTime(
                        () => { this.OnTriggerExitAction(this._entity, other, this._userData); },
                        $"TriggerHelper.OnTriggerExit", 3);
                }
                else
                {
                    this.OnTriggerExitAction(this._entity, other, this._userData);
                }
            }
        }

        private void OnDestroy()
        {
            this.Reset();
        }

        public void Reset()
        {
            this.OnTriggerExitAction = null;
        }
    }
}