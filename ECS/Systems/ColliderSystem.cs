using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class ColliderSystem : UpdateSystem
    {
        private Filter _filter;
        ComponentTracker<ColliderComponent> _componentTracker;

        public override void OnAwake()
        {
            _filter = World.Filter.With<ColliderComponent>().Build();
            this._componentTracker =
                new ComponentTracker<ColliderComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }

        private void OnComponentAdded(Entity entity, ColliderComponent component)
        {
            component.collider.enabled = true;
        }

        private void OnComponentRemoved(Entity entity, ColliderComponent component)
        {
            if (component.collider != null)
                component.collider.enabled = false;
        }
    }
}
