using BestHTTP.PlatformSupport.IL2CPP;
using Mirror;
using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class BornSkillSystem : UpdateSystem
    {
        Filter _filter;
        ComponentTracker<BornSkillComponent> _componentTracker;
        private Stash<BornSkillComponent> _bornSkillStash;

        private IReferencePoolSystem PoolSystem { get; set; }

        public override void OnAwake()
        {
            this.PoolSystem = QUnity.That.Get<IReferencePoolSystem>();
            this._filter = this.World.Filter.With<BornSkillComponent>().With<AvatarComponent>().Build();
            this._bornSkillStash = this.World.GetStash<BornSkillComponent>();
            this._componentTracker =
                new ComponentTracker<BornSkillComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        private void OnComponentAdded(Entity entity, BornSkillComponent component)
        {
            ref var bornSkillComponent = ref this._bornSkillStash.Get(entity);
            bornSkillComponent.Skill.State = SkillState.Loading;
            var loader = new AssetLoader<Entity>(this.PoolSystem, entity);
            loader.StartLoad(0, bornSkillComponent.Skill.Asset, this.OnLoadCompleted);
        }

        private void OnLoadCompleted(Entity entity, int index, ISpawnGameObject spawn)
        {
            ref var bornSkillComponent = ref this._bornSkillStash.Get(entity);
            bornSkillComponent.Skill.Spawn = spawn;
            var flowController = spawn.Go.GetComponent<SkillFlowController>();
            flowController.Init(entity, bornSkillComponent.Skill);
            bornSkillComponent.Skill.FlowController = flowController;
            bornSkillComponent.Skill.State = SkillState.Loaded;

            if (NetworkServer.active)
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(entity);
                hsmComp.hsm.ChangeStateForce(EStates.Born);
            }
        }

        private void OnComponentRemoved(Entity entity, BornSkillComponent component)
        {
            if (component.Skill.Spawn != null) component.Skill.Spawn.Restore();
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }
    }
}
