using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class PlayerDizzinessSystem : UpdateSystem
    {
        private Filter _filter;
        ComponentTracker<PlayerDizzinessComponent> _componentTracker;

        public override void OnAwake()
        {
            _filter = World.Filter.With<ViewComponent>().With<AnimatorComponent>().Build();
            this._componentTracker =
                new ComponentTracker<PlayerDizzinessComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }

        private void OnComponentAdded(Entity entity, PlayerDizzinessComponent component)
        {
            if (ECSHelper.Instance.ViewStash.Has(entity))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
                viewComp.View.Hsm.ChangeStateForce(EStates.Dizziness);
            }
        }

        private void OnComponentRemoved(Entity entity, PlayerDizzinessComponent component)
        {

        }
    }
}
