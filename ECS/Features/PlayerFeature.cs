using NXII.Battle.ECS.Components;
using Scellecs.Morpeh.Addons.Feature;

namespace NXII.Battle.ECS.Features
{
    public class PlayerFeature : UpdateFeature
    {
        protected override void Initialize()
        {
            AddInitializer(new PlayerSkillDisposeInitializer());
            RegisterRequest<AvatarCombineRequest>();
            RegisterRequest<MoveRequest>();
            AddSystem(new AvatarCombineSystem());
            AddSystem(new RebornSkillSystem());
            AddSystem(new InputSystem());
            AddSystem(new CameraSystem());
            AddSystem(new MoveSystem());
            AddSystem(new SyncTransformSystem());
            AddSystem(new PlayerComboSystem());
            AddSystem(new PlayerSkillSystem());
            AddSystem(new ManaReduceSystem());
            AddSystem(new PlayerDizzinessSystem());
        }
    }
}
