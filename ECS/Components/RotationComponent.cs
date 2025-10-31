using Scellecs.Morpeh;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 旋转组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct RotationComponent : IComponent 
    {
        /// <summary>
        /// 旋转
        /// </summary>
        public  Quaternion rotation;
    }    
}
