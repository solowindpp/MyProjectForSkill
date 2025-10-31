using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class CameraSystem : UpdateSystem
    {
        private Filter _filter;
        ComponentTracker<CameraComponent> _componentTracker;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<CameraComponent>().With<ViewComponent>().Build();
            this._componentTracker =
                new ComponentTracker<CameraComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, CameraComponent component)
        {
            ref var comp = ref ECSHelper.Instance.CameraStash.Get(entity);
            var controller = new CameraController(entity);
            controller.Init(ECSHelper.Instance.ViewStash.Get(entity).View as Player);
            comp.cc = controller;
        }

        private void OnComponentRemoved(Entity entity, CameraComponent component)
        {
            // if (!entity.IsAlive()) return;
            // ref var comp = ref ECSHelper.Instance.CameraStash.Get(entity);
            // comp.cc.Dispose();
            // comp.cc = null;
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
            foreach (var entity in this._filter)
            {
                ref var cameraComponent = ref ECSHelper.Instance.CameraStash.Get(entity);
                if (cameraComponent.cc != null)
                {
                    cameraComponent.cc.Update(deltaTime);
                }
            }
        }
    }
}
