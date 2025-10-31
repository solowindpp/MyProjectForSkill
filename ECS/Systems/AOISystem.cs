using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.AOI.SpatialHash;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class AOISystem : UpdateSystem
    {
        private Filter _filter;
        ComponentTracker<AOIComponent> _componentTracker;
        private ISpatialHashSystem _aoiSystem;

        public override void OnAwake()
        {
            _filter = World.Filter.With<AOIComponent>().With<PositionComponent>().With<NetworkIdentityComponent>()
                .Build();
            this._componentTracker =
                new ComponentTracker<AOIComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
            _aoiSystem = QUnity.That.Get<ISpatialHashSystem>();
        }

        public override void OnUpdate(float deltaTime)
        {
            // 更新AOI系统
            foreach (var entity in this._filter)
            {
                ref var aoiComp = ref ECSHelper.Instance.AOIStash.Get(entity);
                var posComp = ECSHelper.Instance.PositionStash.Get(entity);
                if (aoiComp.LastPosition != posComp.position)
                {
                    var niComp = ECSHelper.Instance.NetworkIdentityStash.Get(entity);
                    //更新
                    this._aoiSystem.UpdateObjectPosition(niComp.networkIdentity);
                    aoiComp.LastPosition = posComp.position;
                }
            }
            this._componentTracker.Update(this._filter);
        }

        private void OnComponentAdded(Entity entity, AOIComponent component)
        {
            var comp = ECSHelper.Instance.NetworkIdentityStash.Get(entity);
            this._aoiSystem.AddObject(comp.networkIdentity);
        }

        private void OnComponentRemoved(Entity entity, AOIComponent component)
        {
            var comp = ECSHelper.Instance.NetworkIdentityStash.Get(entity);
            this._aoiSystem.RemoveObject(comp.networkIdentity);
        }
    }
}
