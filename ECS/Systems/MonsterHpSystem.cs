using NXII.Battle.ECS.Components;
using NXII.Configs;
using NXII.UI.BloodHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.UI;
using QkFramework.Systems.UI;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class MonsterHpSystem : UpdateSystem
    {
        private ComponentTracker<MonsterHpComponent> _componentTracker;
        private Filter _filter;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<MonsterHpComponent>().With<PositionComponent>().With<BodyRadiusComponent>().With<ViewComponent>().Build();
            this._componentTracker = new ComponentTracker<MonsterHpComponent>(this.OnComponentAdded, null, this.OnComponentRemoved);
        }

        public override void OnUpdate(float deltaTime)
        {
            _componentTracker.Update(this._filter);
        }

        private void OnComponentAdded(Entity entity, MonsterHpComponent component)
        {
            var uiSystem = QUnity.That.Get<IUISystem>();
            var configId = ECSHelper.Instance.MonsterConfigIDStash.Get(entity).ID;

            uiSystem.Open<BloodHudView>(new BloodHudData()
            {
                Entity = entity,
                Type = QUnity.That.Get<IMDBSystem>().GetRow<MonsterConfig>(configId).Type,
            }, new UICallbackHandler()
            {
                OnBeforeShow = (v, d) =>
                {
                    ref var comp = ref ECSHelper.Instance.MonsterHpStash.Get(entity);
                    comp.View = v as BaseView;
                }
            });
        }

        private void OnComponentRemoved(Entity entity, MonsterHpComponent component)
        {
        }
    }
}
