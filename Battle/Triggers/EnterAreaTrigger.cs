using NXII.Battle.ECS;
using UnityEngine;

namespace NXII.Battle
{
    public class EnterAreaTrigger : MonoBehaviour
    {
        public bool IsEnter;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.IsMy()) return;

            this.CallTriggerEnter();
        }

        public void CallTriggerEnter()
        {
            var viewComp = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
            (viewComp.View as Player).EnterAreaRequest(IsEnter);
        }
    }
}
