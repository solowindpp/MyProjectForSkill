using Scellecs.Morpeh.Addons.Feature;

namespace NXII.Battle.ECS.Features
{
    public class PlayerFixedFeature : FixedUpdateFeature
    {
        protected override void Initialize()
        {
           AddSystem(new SimplyGravitySystem());
        }
    }
}