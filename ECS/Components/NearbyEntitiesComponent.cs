using System.Collections.Generic;
using UnityEngine;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.ECS.Components
{
    /// <summary>
    /// 邻近实体组件，缓存附近的怪物实体
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct NearbyEntitiesComponent : IComponent
    {
        // 附近的怪物列表
        public List<Entity> NearbyMonsters;

        // 更新控制
        public float UpdateInterval;        // 更新间隔，避免每帧都进行检测
        public float LastUpdateTime;        // 上次更新时间

        /// <summary>
        /// 初始化默认值
        /// </summary>
        public static NearbyEntitiesComponent CreateDefault()
        {
            return new NearbyEntitiesComponent
            {
                NearbyMonsters = new List<Entity>(10),
                UpdateInterval = 0.2f,  // 每0.2秒更新一次
                LastUpdateTime = 0f
            };
        }

        /// <summary>
        /// 是否需要更新
        /// </summary>
        public bool NeedsUpdate(float currentTime)
        {
            return currentTime - LastUpdateTime >= UpdateInterval;
        }

        /// <summary>
        /// 清空并准备更新
        /// </summary>
        public void PrepareForUpdate(float currentTime)
        {
            NearbyMonsters?.Clear();
            LastUpdateTime = currentTime;
        }
    }
}
