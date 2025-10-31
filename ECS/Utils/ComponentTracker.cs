using System;
using System.Collections.Generic;
using Scellecs.Morpeh;

namespace NXII.Battle.ECS
{
    /// <summary>
    /// 组件状态跟踪器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ComponentTracker<T>
        where T : struct, IComponent
    {
        private Dictionary<Entity, T> trackComponents = new();
        private Action<Entity, T, T> onChanged;
        private Action<Entity, T> onAdded;
        private Action<Entity, T> onRemoved;

        public ComponentTracker(
            Action<Entity, T> onAdded = null,
            Action<Entity, T, T> onChanged = null,
            Action<Entity, T> onRemoved = null
        )
        {
            this.onAdded = onAdded;
            this.onChanged = onChanged;
            this.onRemoved = onRemoved;
        }

        public void Update(Filter filter)
        {
            var currentEntities = new HashSet<Entity>();
            foreach (var entity in filter)
            {
                if (!entity.Has<T>())
                    continue;
                currentEntities.Add(entity);
                ref var component = ref entity.GetComponent<T>();
                if (trackComponents.ContainsKey(entity))
                {
                    var oldComponent = trackComponents[entity];
                    if (!oldComponent.Equals(component))
                    {
                        onChanged?.Invoke(entity, oldComponent, component);
                        trackComponents[entity] = component;
                    }
                }
                else
                {
                    onAdded?.Invoke(entity, component);
                    trackComponents.Add(entity, component);
                }
            }

            // 处理移除的实体
            var toRemove = new List<Entity>();
            foreach (var entity in trackComponents.Keys)
            {
                if (!currentEntities.Contains(entity))
                {
                    toRemove.Add(entity);
                    onRemoved?.Invoke(entity, trackComponents[entity]);
                }
            }

            foreach (var entity in toRemove)
            {
                trackComponents.Remove(entity);
            }
        }
    }
}
