using Animancer;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class AssetSystem : UpdateSystem
    {
        private Filter _filter;
        private IReferencePoolSystem _referencePoolSystem;
        ComponentTracker<AssetComponent> _componentTracker;

        public override void OnAwake()
        {
            _filter = World.Filter.With<AssetComponent>().With<ViewComponent>().Build();
            _referencePoolSystem = QUnity.That.Get<IReferencePoolSystem>();
            this._componentTracker = new ComponentTracker<AssetComponent>(
                this.OnComponentAdded,
                null,
                this.OnComponentRemoved
            );
        }

        public override void OnUpdate(float deltaTime)
        {
            this._componentTracker.Update(this._filter);
        }

        private void OnComponentAdded(Entity entity, AssetComponent component)
        {
            ref var comp = ref ECSHelper.Instance.AssetStash.Get(entity);
            if (string.IsNullOrEmpty(comp.asset))
            {
                QUnity.Logger.LogError("AssetSystem: asset is null or empty for entity " + entity.Id);
                return;
            }
            var loader = new AssetLoader<Entity>(this._referencePoolSystem, entity);
            loader.StartLoad(0, comp.asset, this.OnLoadCompleted);
        }

        private void OnComponentRemoved(Entity entity, AssetComponent component)
        {
            //if (component.spawn != null) component.spawn.Restore();
        }

        private void OnLoadCompleted(Entity entity, int index, ISpawnGameObject spawn)
        {
            if (spawn.Go == null)
            {
                QUnity.Logger.LogError("AssetSystem: spawn.Go is null or destroyed");
                return;
            }

            if (!entity.IsAlive() || !ECSHelper.Instance.ViewStash.Has(entity))
            {
                //entity 已经被销毁
                spawn.Restore();
                return;
            }

            if (ECSHelper.Instance.PlayerTagStash.Has(entity) || ECSHelper.Instance.MonsterTagStash.Has(entity))
            {
                spawn.Go.name = "Avatar";
            }
            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            spawn.Go.transform.SetParent(viewComp.View.Transform, false);
            spawn.Go.transform.localRotation = Quaternion.identity;

            if (spawn.Go.TryGetComponent<AnimancerComponent>(out var animancerComp))
            {
                if (!ECSHelper.Instance.AnimatorStash.Has(entity))
                {
                    ECSHelper.Instance.AnimatorStash.Add(entity);
                }
                ref var animatorComp = ref ECSHelper.Instance.AnimatorStash.Get(entity);
                animatorComp.controller = new(animancerComp, spawn.Go);
            }

            var navMeshAgent = viewComp.View.GameObject.GetComponent<NavMeshAgent>();
            var parentCollider = viewComp.View.GameObject.GetComponent<CapsuleCollider>();
            var navMeshObstacle = viewComp.View.GameObject.GetComponent<NavMeshObstacle>();
            var childCollider = spawn.Go.GetComponent<CapsuleCollider>();
            if (navMeshAgent != null && parentCollider != null && childCollider != null)
            {
                childCollider.enabled = false;
                parentCollider.enabled = true;
                parentCollider.center = childCollider.center;
                parentCollider.radius = childCollider.radius;
                navMeshAgent.height = parentCollider.height = childCollider.height;

                ref var bodyRadiusComp = ref ECSHelper.Instance.BodyRadiusStash.Add(entity);
                bodyRadiusComp.Radius = childCollider.radius;
                bodyRadiusComp.Height = childCollider.height;

                navMeshObstacle.center = childCollider.center;
                navMeshObstacle.height = childCollider.height;
                navMeshObstacle.radius = childCollider.radius * 0.55f;
            }

            ref var avatarComp = ref ECSHelper.Instance.AvatarStash.Add(entity);
            avatarComp.Spawn = spawn;

            var comp = ECSHelper.Instance.AssetStash.Get(entity);
            if (comp.isDefaultClose) spawn.Go.SetActive(false);
            comp.OnViewCreated?.Invoke(entity);
        }
    }
}
