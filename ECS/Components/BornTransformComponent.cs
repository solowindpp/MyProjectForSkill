using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 出生时的变换组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct BornTransformComponent : IComponent
    {
        /// <summary>
        /// position
        /// </summary>
        public Vector3 position;
        /// <summary>
        /// 角度
        /// </summary>
        public Vector3 angle;
        /// <summary>
        /// 缩放
        /// </summary>
        public Vector3 scale;
    }
}
