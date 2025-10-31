using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class BuffSystem : UpdateSystem
    {
        private Filter _filter;
        ComponentTracker<BuffComponent> _componentTracker;

        public override void OnAwake()
        {
            _filter = World.Filter.With<BuffComponent>().Build();
            this._componentTracker =
                new ComponentTracker<BuffComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, BuffComponent component)
        {

        }
        private void OnComponentRemoved(Entity entity, BuffComponent component)
        {
            component.Controller?.Dispose();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                var buffComp = ECSHelper.Instance.BuffStash.Get(entity);
                buffComp.Controller?.Update();
            }
            this._componentTracker.Update(this._filter);
        }
    }
}
