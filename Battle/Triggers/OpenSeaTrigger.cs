using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public class OpenSeaTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.IsMy()) return;
            if (!NetworkClient.ready)
            {
                NetworkClient.Ready();
            }

            var viewComp = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
            (viewComp.View as Player).OpenSea();
        }
    }
}