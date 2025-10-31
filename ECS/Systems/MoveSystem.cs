using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class MoveSystem : UpdateSystem
    {
        private Filter _filter;
        private Stash<MoveRequest> _moveStash;
        private Stash<ViewComponent> _viewStash;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<MoveRequest>().With<ViewComponent>().Build();
            this._moveStash = this.World.GetStash<MoveRequest>();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in this._filter)
            {
                var moveComp = this._moveStash.Get(entity);
                var viewComp = this.World.GetStash<ViewComponent>().Get(entity);
                (viewComp.View as IElementMover)?.Move(moveComp.moveOffset);
                this._moveStash.Remove(entity);
            }
        }
    }
}
