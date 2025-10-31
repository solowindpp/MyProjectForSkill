using QkFramework.Events;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    ///  Event组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct EventComponent : IComponent
    {
        public EventDispatcher dispatcher; // 事件分发器
    }
}