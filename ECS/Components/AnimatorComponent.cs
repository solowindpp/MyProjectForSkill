using NXII.Battle.Controls;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 动画控制器组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct AnimatorComponent : IComponent 
    {
        public AnimatorController controller;
    }
}
