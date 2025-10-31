using NXII.Battle.ECS;
using UnityEngine;

namespace NXII.Battle
{
    public class ExitAreaTrigger : MonoBehaviour
    {
        public bool IsEnter;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.IsMy()) return;

            var viewComp = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
            (viewComp.View as Player).EnterAreaRequest(IsEnter);
        }
    }
}