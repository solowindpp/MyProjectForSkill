using NXII.Battle.ECS.Components;
using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.AI;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class NavMeshAgentSystem : UpdateSystem
    {
        ComponentTracker<NavMeshAgentComponent> _componentTracker;
        Filter _filter;

        public IMDBSystem MDBSystem { get; set; }

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<NavMeshAgentComponent>().With<BodyRadiusComponent>().Build();
            this._componentTracker =
                new ComponentTracker<NavMeshAgentComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
            this.MDBSystem = QUnity.That.Get<IMDBSystem>();
        }

        private void OnComponentAdded(Entity entity, NavMeshAgentComponent component)
        {
            ref var navMeshAgentComp = ref this.World.GetStash<NavMeshAgentComponent>().Get(entity);
            var monsterComp = ECSHelper.Instance.MonsterConfigIDStash.Get(entity);
            var config = this.MDBSystem.GetTable<MonsterConfig>().Rows.Find(config => config.ID == monsterComp.ID);

            navMeshAgentComp.Agent.autoBraking = true;
            navMeshAgentComp.Agent.avoidancePriority = config.NavMeshAgentPriority;
            navMeshAgentComp.Agent.radius = config.NavMeshAgentRadius;
            navMeshAgentComp.Agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            navMeshAgentComp.Agent.enabled = true;
        }

        private void OnComponentRemoved(Entity entity, NavMeshAgentComponent component)
        {
            if (component.Agent == null) return;
            component.Agent.enabled = false;
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }
    }
}
