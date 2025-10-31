using NXII.Battle.ECS.Features;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Feature;
using Scellecs.Morpeh.Addons.Feature.Unity;
using System;

namespace NXII.Battle.ECS
{
    public class FeaturesInstaller : BaseFeaturesInstaller
    {
        protected override void InitializeShared()
        {
            World.Default.DoNotDisableSystemOnException = true;
            World.Default.UpdateByUnity = false;
        }

        protected override UpdateFeature[] InitializeUpdateFeatures()
        {
            return new UpdateFeature[]
            {
                new SharedFeature(),
                new PlayerFeature(),
                new MonsterFeature(),
                new DropItemFeature(),
                new BulletFeature()
            };
        }

        protected override FixedUpdateFeature[] InitializeFixedUpdateFeatures()
        {
            return new FixedUpdateFeature[] { new PlayerFixedFeature() };
        }

        protected override LateUpdateFeature[] InitializeLateUpdateFeatures()
        {
            return Array.Empty<LateUpdateFeature>();
        }
    }
}
