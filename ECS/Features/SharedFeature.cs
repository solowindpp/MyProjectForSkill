using Scellecs.Morpeh.Addons.Feature;

namespace NXII.Battle.ECS.Features
{
    public class SharedFeature : UpdateFeature
    {
        protected override void Initialize()
        {
            AddInitializer(new AvatarDisposeInitializer());
            AddInitializer(new ViewDisposeInitializer());
            AddInitializer(new CameraDisposeInitializer());
            AddSystem(new AssetSystem());
            AddSystem(new ColliderSystem());
            AddSystem(new DurationSystem());
            AddSystem(new ParentSystem());
            AddSystem(new BuffSystem());
            AddSystem(new DizzinessSystem());
            AddSystem(new FreezeSystem());
            AddSystem(new BarrierSystem());
            AddSystem(new HitFlashSystem());
        }
    }
}
