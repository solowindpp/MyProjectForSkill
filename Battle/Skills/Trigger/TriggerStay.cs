using System;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace  NXII.Battle
{
    public class TriggerStay : MonoBehaviour
    {
        public Action<Entity, Collider, object> OnTriggerStayAction;

        private Entity _entity;
        private object _userData;

        public void Init(Entity entity, object userData = null)
        {
            this._entity = entity;
            this._userData = userData;
        }

        private void OnTriggerStay(Collider other)
        {
            if (this.OnTriggerStayAction != null)
            {
                if (QUnity.Profiler.Enable)
                {
                    QUnity.Profiler.DoActionLogTime(
                        () => { this.OnTriggerStayAction(this._entity, other, this._userData); },
                        $"TriggerHelper.OnTriggerStay", 3);
                }
                else
                {
                    this.OnTriggerStayAction(this._entity, other, this._userData);
                }
            }
        }

        private void OnDestroy()
        {
            this.Reset();
        }

        public void Reset()
        {
            this.OnTriggerStayAction = null;
        }
    }
}