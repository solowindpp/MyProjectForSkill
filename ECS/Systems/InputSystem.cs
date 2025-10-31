using NXII.Battle.Controls;
using NXII.Battle.ECS.Components;
using QkFramework;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class InputSystem : UpdateSystem
    {
        Filter _filter;
        ComponentTracker<InputComponent> _componentTracker;
        private Stash<InputComponent> _inputStash;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<InputComponent>().Build();
            this._inputStash = this.World.GetStash<InputComponent>();
            this._componentTracker =
                new ComponentTracker<InputComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, InputComponent component)
        {
            ref var comp = ref this._inputStash.Get(entity);
            var controller = new InputController(entity);
            comp.Controller = controller;
        }

        private void OnComponentRemoved(Entity entity, InputComponent component)
        {
            QUnity.That.Release(component.Controller);
            component.Controller.Dispose();
            component.Controller = null;
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }
    }
}
