using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    public static class PhysicGlobal
    {
        public static readonly Collider[] CatchResults = new Collider[50];
        public static readonly RaycastHit[] CatchHits = new RaycastHit[50];
    }
}