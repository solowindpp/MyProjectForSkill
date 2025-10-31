using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// Entity 创建组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]public struct EntityComponent : IComponent
    {
        
    }
}