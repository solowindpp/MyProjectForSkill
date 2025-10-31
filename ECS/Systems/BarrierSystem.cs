using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class BarrierSystem : UpdateSystem
    {
        private ComponentTracker<BarrierComponent> _componentTracker;
        private Filter _filter;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<BarrierComponent>().With<EventComponent>().Build();
            this._componentTracker = new ComponentTracker<BarrierComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        public override void OnUpdate(float deltaTime)
        {
            _componentTracker.Update(this._filter);
        }

        private void OnComponentAdded(Entity entity, BarrierComponent component)
        {
            if(!entity.IsAlive())return;
            if (ECSHelper.Instance.EventStash.Has(entity))
            {
                ECSHelper.Instance.EventStash.Get(entity).dispatcher.Publish(
                    new EntityEventMessageDefine.BarrierAddEvent());
            }
        }

        private void OnComponentRemoved(Entity entity, BarrierComponent component)
        {
            if(!entity.IsAlive())return;
            if (ECSHelper.Instance.EventStash.Has(entity))
            {
                ECSHelper.Instance.EventStash.Get(entity).dispatcher.Publish(
                    new EntityEventMessageDefine.BarrierRemoveEvent());
            }
        }
    }
}
