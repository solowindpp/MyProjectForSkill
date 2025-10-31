using Scellecs.Morpeh.Addons.Feature;

namespace NXII.Battle.ECS.Features
{
    public class BulletFeature : UpdateFeature
    {
        protected override void Initialize()
        {
            AddSystem(new LineMoveSystem());
            AddSystem(new FollowMoveSystem());
            AddSystem(new FollowAroundMoveSystem());
        }
    }
}
