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
    public class FreezeSystem : UpdateSystem
    {
        private Filter _filter;
        private ComponentTracker<FreezeComponent> _componentTracker;

        public override void OnAwake()
        {
            _filter = this.World.Filter.With<FreezeComponent>().With<ViewComponent>().Build();
            _componentTracker =
                new ComponentTracker<FreezeComponent>(OnComponentAdded, null, OnComponentRemoved);
        }

        public override void OnUpdate(float deltaTime)
        {
            _componentTracker.Update(_filter);
        }

        private void OnComponentAdded(Entity entity, FreezeComponent component)
        {
            if (!entity.IsAlive()) return;
            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            if (!viewComp.View.Hsm.IsInState(EStates.Freeze))
            {
                viewComp.View.Hsm.ChangeStateForce(EStates.Freeze);
            }
        }

        private void OnComponentRemoved(Entity entity, FreezeComponent component)
        {
            if (!entity.IsAlive()) return;
            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            if (viewComp.View.Hsm.IsInState(EStates.Freeze))
            {
                viewComp.View.Hsm.ChangeStateForce(EStates.IDLE);
            }
        }
    }
}
