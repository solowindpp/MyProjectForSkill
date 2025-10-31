using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Serialization;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    ///  跟随组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct ParentComponent : IComponent
    {
        public Entity Parent;
        public bool IsFollowPosition;
        public bool IsFollowRotation;
    }
}