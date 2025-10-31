using System.Collections.Generic;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle
{
    /// <summary>
    /// World 扩展
    /// </summary>
    public static class WorldExtension
    {
        /// <summary>
        /// 移除世界中的所有 Entity
        /// 修复了空 Filter 缓存导致无法检测新 Entity 的问题
        /// </summary>
        public static void RemoveAllEntity(this World world)
        {
            // 方法1：直接遍历所有 Archetype（推荐）
            RemoveAllEntityDirect(world);
        }

        /// <summary>
        /// 移除世界中的所有实体（推荐方法）
        /// 使用空 Filter 来获取所有实体
        /// </summary>
        public static void RemoveAllEntityDirect(this World world)
        {
            if (world == null || world.IsDisposed)
            {
                QUnity.Logger.LogWarning("World is null or disposed");
                return;
            }

            var entitiesToRemove = new List<Entity>();

            // 使用空 Filter 来获取所有实体
            var allEntitiesFilter = world.Filter.Build();

            try
            {
                // 收集所有实体
                foreach (var entity in allEntitiesFilter)
                {
                    if (!world.IsDisposed(entity))
                    {
                        entitiesToRemove.Add(entity);
                    }
                }

                // 批量移除实体
                foreach (var entity in entitiesToRemove)
                {
                    if (!world.IsDisposed(entity))
                    {
                        world.RemoveEntity(entity);
                    }
                }

                // 确保所有更改都被提交
                world.Commit();

                QUnity.Logger.Log($"Removed {entitiesToRemove.Count} entities from world");
            }
            finally
            {
                // 释放 Filter 资源
                allEntitiesFilter?.Dispose();
            }
        }

        /// <summary>
        /// 使用新的 FilterBuilder 来移除所有实体（备选方法）
        /// 每次都创建新的 Filter，避免缓存问题
        /// </summary>
        public static void RemoveAllEntityWithFreshFilter(this World world)
        {
            if (world == null || world.IsDisposed)
            {
                QUnity.Logger.LogWarning("World is null or disposed");
                return;
            }

            int removedCount = 0;
            int maxIterations = 100; // 防止无限循环
            int currentIteration = 0;

            while (currentIteration < maxIterations)
            {
                currentIteration++;

                // 每次都创建新的 Filter 来避免缓存问题
                var filter = world.Filter.Build();
                var entitiesToRemove = new List<Entity>();

                try
                {
                    // 收集当前所有实体
                    foreach (var entity in filter)
                    {
                        if (!world.IsDisposed(entity))
                        {
                            entitiesToRemove.Add(entity);
                        }
                    }

                    // 如果没有实体了，退出循环
                    if (entitiesToRemove.Count == 0)
                    {
                        break;
                    }

                    // 移除这批实体
                    foreach (var entity in entitiesToRemove)
                    {
                        if (!world.IsDisposed(entity))
                        {
                            world.RemoveEntity(entity);
                            removedCount++;
                        }
                    }

                    // 提交更改
                    world.Commit();
                }
                finally
                {
                    filter?.Dispose();
                }
            }

            if (currentIteration >= maxIterations)
            {
                QUnity.Logger.LogWarning($"RemoveAllEntity reached maximum iterations ({maxIterations}). Some entities might remain.");
            }

            QUnity.Logger.Log($"Removed {removedCount} entities in {currentIteration} iterations");
        }

    }
}
