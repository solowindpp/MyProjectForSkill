using NXII.Battle.ECS;
using Scellecs.Morpeh;

namespace NXII.Battle
{
    public static class StashExtension
    {

        /// <summary>
        /// 尝试从Stash中移除指定实体的组件
        /// </summary>
        /// <param name="stash"></param>
        /// <param name="entity"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool TryRemove<T>(this Stash<T> stash, Entity entity) where T : struct, IComponent
        {
            if (!entity.IsAlive()) return false;
            if (stash.Has(entity))
            {
                return stash.Remove(entity);
            }

            return false;
        }

        /// <summary>
        /// 尝试从Stash中获取指定实体的组件
        /// </summary>
        /// <param name="stash"></param>
        /// <param name="entity"></param>
        /// <param name="component"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool TryGet<T>(this Stash<T> stash, Entity entity, ref T component) where T : struct, IComponent
        {
            if (!entity.IsAlive()) return false;
            component = default;
            if (stash.Has(entity))
            {
                component = ref stash.Get(entity);
                return true;
            }

            return false;
        }
    }
}
