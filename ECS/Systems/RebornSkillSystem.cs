using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    /// <summary>
    /// 重生技能
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class RebornSkillSystem : UpdateSystem
    {
        Filter _filter;
        ComponentTracker<RebornSkillComponent> _componentTracker;

        private IReferencePoolSystem PoolSystem { get; set; }

        public override void OnAwake()
        {
            this.PoolSystem = QUnity.That.Get<IReferencePoolSystem>();
            this._filter = this.World.Filter.With<RebornSkillComponent>().Build();
            this._componentTracker =
                new ComponentTracker<RebornSkillComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, RebornSkillComponent component)
        {
            ref var skillComp = ref ECSHelper.Instance.RebornSkillStash.Get(entity);
            skillComp.Skill.State = SkillState.Loading;
            var loader = new AssetLoader<Entity>(this.PoolSystem, entity);
            loader.StartLoad(0, skillComp.Skill.Asset, this.OnLoadCompleted);
        }

        private void OnLoadCompleted(Entity entity, int index, ISpawnGameObject spawn)
        {
            ref var skillComp = ref ECSHelper.Instance.RebornSkillStash.Get(entity);
            skillComp.Skill.Spawn = spawn;
            var flowController = spawn.Go.GetComponent<SkillFlowController>();
            flowController.Init(entity, skillComp.Skill);
            skillComp.Skill.FlowController = flowController;
            skillComp.Skill.State = SkillState.Loaded;
        }

        private void OnComponentRemoved(Entity entity, RebornSkillComponent component)
        {
            if (component.Skill.Spawn != null) component.Skill.Spawn.Restore();
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }
    }
}
