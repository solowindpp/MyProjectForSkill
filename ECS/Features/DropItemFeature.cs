using Scellecs.Morpeh.Addons.Feature;

namespace NXII.Battle.ECS.Features
{
    public class DropItemFeature : UpdateFeature
    {
        protected override void Initialize()
        {
            AddSystem(new PingPongMoveSystem());
        }
    }
}
