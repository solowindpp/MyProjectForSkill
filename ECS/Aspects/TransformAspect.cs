using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;

namespace NXII.Battle.ECS
{
    /// <summary>
    /// Transform Aspect
    /// </summary>
    public struct TransformAspect : IAspect, IFilterExtension {
        public Entity Entity { get; set;}
    
        public ref PositionComponent Translation => ref this._translation.Get(this.Entity);
        public ref RotationComponent  Rotation => ref this._rotation.Get(this.Entity);
        public ref ScaleComponent Scale => ref this._scale.Get(this.Entity);
    
        private Stash<PositionComponent> _translation;
        private Stash<RotationComponent> _rotation;
        private Stash<ScaleComponent> _scale;

        public void OnGetAspectFactory(World world) {
            this._translation = world.GetStash<PositionComponent>();
            this._rotation = world.GetStash<RotationComponent>();
            this._scale = world.GetStash<ScaleComponent>();
        }
        public FilterBuilder Extend(FilterBuilder rootFilter) => rootFilter.With<PositionComponent>().With<RotationComponent>().With<ScaleComponent>();
    }
}
