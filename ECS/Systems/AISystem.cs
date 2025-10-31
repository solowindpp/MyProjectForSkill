using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class AISystem : UpdateSystem
    {
        Filter _filter;
        ComponentTracker<AIComponent> _componentTracker;
        private IReferencePoolSystem _referencePoolSystem;

        public override void OnAwake()
        {
            this._referencePoolSystem = QUnity.That.Get<IReferencePoolSystem>();
            this._filter = this.World.Filter.With<AIComponent>().With<AvatarComponent>().Build();
            this._componentTracker =
                new ComponentTracker<AIComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, AIComponent component)
        {
            ref var comp = ref ECSHelper.Instance.AIStash.Get(entity);
            var loader = new AssetLoader<Entity>(this._referencePoolSystem, entity);
            loader.StartLoad(0, comp.asset, this.OnLoadCompleted);
        }

        private void OnComponentRemoved(Entity entity, AIComponent component)
        {
            if (component.controller != null)
            {
                component.controller.InterruptStop();
                component.controller.Release();
            }
            component.spawn?.Restore();
        }

        private void OnLoadCompleted(Entity entity, int index, ISpawnGameObject spawn)
        {
            ref var comp = ref ECSHelper.Instance.AIStash.Get(entity);
            comp.spawn = spawn;
            comp.controller = spawn.Go.GetComponent<AIFlowController>();
            comp.controller.OnAfterInit = (v) => { v.Fire(); };
            comp.controller.Init(entity);
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
            foreach (var entity in this._filter)
            {
                if (ECSHelper.Instance.DieTagStash.Has(entity) || ECSHelper.Instance.BornTagStash.Has(entity))
                {
                    //死亡 | 出生
                    continue;
                }

                var aiComponent = ECSHelper.Instance.AIStash.Get(entity);
                if (aiComponent.controller != null)
                {
                    aiComponent.controller.ManualUpdate();
                }
            }
        }

    }
}
