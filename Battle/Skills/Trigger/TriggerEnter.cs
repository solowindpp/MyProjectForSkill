using System;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace  NXII.Battle
{
    public class TriggerEnter : MonoBehaviour
    {
        public Action<Entity, Collider, object> OnTriggerEnterAction;

        private Entity _entity;
        private object _userData;

        public void Init(Entity entity, object userData = null)
        {
            this._entity = entity;
            this._userData = userData;
            this.enabled = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (this.OnTriggerEnterAction != null)
            {
                if (QUnity.Profiler.Enable)
                {
                    QUnity.Profiler.DoActionLogTime(
                        () => { this.OnTriggerEnterAction(this._entity, other, this._userData); },
                        $"TriggerHelper.OnTriggerEnter", 3);
                }
                else
                {
                    this.OnTriggerEnterAction(this._entity, other, this._userData);
                }
            }
        }


        private void OnDestroy()
        {
            this.Reset();
        }

        public void Reset()
        {
            this.OnTriggerEnterAction = null;
        }
    }
}
