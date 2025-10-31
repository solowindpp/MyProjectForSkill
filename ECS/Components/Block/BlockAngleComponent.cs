using System;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 格挡正前方某个角度内的所有伤害组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct BlockAngleComponent : IComponent
    {
        /// <summary>
        /// 格挡角度
        /// </summary>
        public float Angle;
        /// <summary>
        /// 数量
        /// </summary>
        public int Count;
        /// <summary>
        /// Block事件
        /// </summary>
        public event Action<Entity> BlockEvent;

        public void OnBlock(Entity fireEntity)
        {
            BlockEvent?.Invoke(fireEntity);
        }
    }
}
