using NXII.ECS.Systems;
using Scellecs.Morpeh.Addons.Feature;

namespace NXII.Battle.ECS.Features
{
    public class MonsterFeature : UpdateFeature
    {
        protected override void Initialize()
        {
            AddSystem(new MonsterHpSystem());
            AddSystem(new DistanceWithPlayerSystem());
            AddSystem(new NavMeshAgentSystem());
            AddSystem(new MovementCoordinationSystem()); // 添加移动协调系统
            AddSystem(new AvoidanceSystem()); // 确保避障系统在协调系统之后
            AddSystem(new AISystem());
            AddSystem(new SkillSystem());
            AddSystem(new TargetTipUISystem());
            AddSystem(new BornSkillSystem());
            AddSystem(new DieSkillSystem());
            //AddSystem(new AOISystem());
        }
    }
}
