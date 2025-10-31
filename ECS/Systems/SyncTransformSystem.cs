using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;

namespace NXII.Battle.ECS
{
    public class SyncTransformSystem : UpdateSystem
    {
        private Filter _filter;
        private AspectFactory<TransformAspect> _transform;
        private Stash<ViewComponent> _viewStash;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<ViewComponent>().Extend<TransformAspect>().Build();
            this._transform = this.World.GetAspectFactory<TransformAspect>();
            this._viewStash = this.World.GetStash<ViewComponent>();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in this._filter)
            {
                //Getting aspect copy for current entity
                var trs = this._transform.Get(entity);
                ref var trans = ref trs.Translation;
                ref var rot = ref trs.Rotation;
                ref var scale = ref trs.Scale;
                ref var viewComp = ref this._viewStash.Get(entity);
                viewComp.View.Transform.localScale = scale.scale;
                viewComp.View.Transform.rotation = rot.rotation;

                if (trans.SyncType == ECSGameObjectSyncType.GTE)
                {
                    trans.position = viewComp.View.Transform.position;
                }
                else
                {
                    viewComp.View.Transform.position = trans.position;
                }
            }
        }
    }
}
