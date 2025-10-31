using Scellecs.Morpeh;
using System;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    ///  Asset组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct AssetComponent : IComponent
    {
        public string asset;
        public Action<Entity> OnViewCreated;
        public bool isDefaultClose;
    }
}
