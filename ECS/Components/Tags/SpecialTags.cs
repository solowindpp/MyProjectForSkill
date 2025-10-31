using System;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 拥有此Tag 代表 大招递减先消耗金钱 后消耗能量
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct BigSkillConsumeMoneyTag : IComponent
    {
        public int Count;
    }

    /// <summary>
    /// 拥有此Tag 代表 屏障具有格挡效果
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct BarrierHasBlockTag : IComponent
    {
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

    /// <summary>
    /// 霸体组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct CannotControlTag : IComponent
    {
        public int Count;
    }

}
