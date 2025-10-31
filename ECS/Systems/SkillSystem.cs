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
    /// 普通攻击
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class SkillSystem : UpdateSystem
    {
        Filter _filter;
        ComponentTracker<SkillComponent> _componentTracker;
        private IReferencePoolSystem PoolSystem { get; set; }

        public override void OnAwake()
        {
            this.PoolSystem = QUnity.That.Get<IReferencePoolSystem>();
            this._filter = this.World.Filter.With<SkillComponent>().Build();
            this._componentTracker =
                new ComponentTracker<SkillComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, SkillComponent component)
        {
            ref var comp = ref ECSHelper.Instance.SkillStash.Get(entity);
            for (int i = 0; i < comp.Skills.Length; i++)
            {
                ref var skill = ref comp.Skills[i];
                skill.State = SkillState.Loading;
                var loader = new AssetLoader<Entity>(this.PoolSystem, entity);
                loader.StartLoad(i, skill.Asset, this.OnLoadCompleted);
            }
        }

        private void OnLoadCompleted(Entity entity, int index, ISpawnGameObject spawn)
        {
            ref var comp = ref ECSHelper.Instance.SkillStash.Get(entity);
            ref var skill = ref comp.Skills[index];
            skill.Spawn = spawn;
            var flowController = spawn.Go.GetComponent<SkillFlowController>();
            flowController.Init(entity, skill);
            skill.FlowController = flowController;
            skill.State = SkillState.Loaded;
        }

        private void OnComponentRemoved(Entity entity, SkillComponent component)
        {
            foreach (var skill in component.Skills)
            {
                skill.Unload();
            }
        }

        public override void OnUpdate(float deltaTime)
        {
            //手动调用 update
            foreach (var entity in this._filter)
            {
                var skillComp = ECSHelper.Instance.SkillStash.Get(entity);
                foreach (var skill in skillComp.Skills)
                {
                    if(skill.FlowController==null||skill.FlowController.State != RuningState.Running)continue;
                    skill.FlowController.ManualUpdate();
                }
            }
            this._componentTracker.Update(this._filter);
        }
    }
}
