using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct KnockbackComponent : IComponent
    {
        /// <summary>
        /// 击退方向
        /// </summary>
        public Vector3 KnockbackDirection;
        
        /// <summary>
        /// 击退力度
        /// </summary>
        public float KnockbackForce;

        public float MaxDistance;
    }
}