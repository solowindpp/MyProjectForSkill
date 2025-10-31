using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct HurtMultiplierComponent : IComponent
    {
        public List<HurtType> HurtTypeList;

        public List<float> MultiplierList;
    }
}