using Mirror;
using NXII.Battle.ECS;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public class AreaTrigger : NetworkElement
    {
        public override ElementType EType => ElementType.Trigger;

        public string AreaEventID { get; set; }

        [SyncVar(hook = nameof(OnUseCountChange))]
        public int UseCount = 1;

        protected override void InitComponents()
        {

        }

        private void OnTriggerEnter(Collider other) {
            if(!other.IsMy())
            {
                return;
            }

            this.DoTriggerEnter();
        }

        public void DoTriggerEnter()
        {
            if (this.UseCount <= 0)
                return;

            this.UseCount--;

            var viewComp = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
            (viewComp.View as Player).EnterAreaEventTriggerRequest(this.AreaEventID);

            if (isServer)
            {
                if (this.UseCount <= 0)
                {
                    World.Default.RemoveEntity(this.Entity);
                }
            }
        }

        private void OnUseCountChange(int oldValue, int newValue)
        {
            if (isServer)
            {
                if (this.UseCount <= 0)
                {
                    World.Default.RemoveEntity(this.Entity);
                }
            }
        }

    }
}
