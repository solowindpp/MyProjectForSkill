using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{

    /// <summary>
    /// Entity 预创建组件，记录关键信息，用于之后创建对比
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct PreCreateComponent : IComponent
    {
        public int preCreateKey; // 预创建的key
    }
}
