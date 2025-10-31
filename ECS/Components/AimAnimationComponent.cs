using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct AimAnimationComponent : IComponent
    {
        public string StartAnimationName;
        public float StartFadeInTime;
        
        public string LoopAnimationName;
        public float LoopFadeInTime;
    }
}