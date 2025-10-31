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
    /// 死亡技能
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class DieSkillSystem : UpdateSystem
    {
        Filter _filter;
        ComponentTracker<DieSkillComponent> _componentTracker;
        private Stash<DieSkillComponent> _dieSkillStash;

        private IReferencePoolSystem PoolSystem { get; set; }

        public override void OnAwake()
        {
            this.PoolSystem = QUnity.That.Get<IReferencePoolSystem>();
            this._filter = this.World.Filter.With<DieSkillComponent>().Build();
            this._dieSkillStash = this.World.GetStash<DieSkillComponent>();
            this._componentTracker =
                new ComponentTracker<DieSkillComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, DieSkillComponent component)
        {
            ref var dieSkillComponent = ref this._dieSkillStash.Get(entity);
            dieSkillComponent.Skill.State = SkillState.Loading;
            var loader = new AssetLoader<Entity>(this.PoolSystem, entity);
            loader.StartLoad(0, dieSkillComponent.Skill.Asset, this.OnLoadCompleted);
        }

        private void OnLoadCompleted(Entity entity, int index, ISpawnGameObject spawn)
        {
            ref var dieSkillComponent = ref this._dieSkillStash.Get(entity);
            dieSkillComponent.Skill.Spawn = spawn;
            var flowController = spawn.Go.GetComponent<SkillFlowController>();
            flowController.Init(entity, dieSkillComponent.Skill);
            dieSkillComponent.Skill.FlowController = flowController;
            dieSkillComponent.Skill.State = SkillState.Loaded;
        }

        private void OnComponentRemoved(Entity entity, DieSkillComponent component)
        {
            if (component.Skill.Spawn != null)
            {
                component.Skill.Spawn.Restore();
            }
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }
    }
}
