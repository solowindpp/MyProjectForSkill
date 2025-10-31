using System.Collections.Generic;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct HitFlashComponent : IComponent
    {
        public float StartTime;
        public float RiseDuration;
        public float HoldDuration;
        public float FallDuration;
        public bool Initialized;
        public List<Material> Materials;

        public static HitFlashComponent CreateDefault()
        {
            return new HitFlashComponent()
            {
                RiseDuration = 0.01f,
                HoldDuration = 0.01f,
                FallDuration = 0.02f,
                Initialized = false
            };
        }
    }
}
