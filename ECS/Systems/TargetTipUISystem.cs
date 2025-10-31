using GameMain.Scripts.NXII.UI.TargetTipUI;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using QkFramework.Systems.UI;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class TargetTipUISystem : UpdateSystem
    {
        private Filter _filter;
        private ComponentTracker<TargetTipUIComponent> _componentTracker;
        private IUISystem _uiSystem;

        public override void OnAwake()
        {
            _filter = this.World.Filter.With<TargetTipUIComponent>().With<PositionComponent>().With<AvatarComponent>().Build();
            _componentTracker = new ComponentTracker<TargetTipUIComponent>(OnComponentAdded, null, OnComponentRemoved);
            _uiSystem = QUnity.That.Get<IUISystem>();
        }

        public override void OnUpdate(float deltaTime)
        {
            _componentTracker.Update(_filter);

            foreach (var item in _filter)
            {
                ref var targetTipUIComp = ref ECSHelper.Instance.TargetTipUIStash.Get(item);
                var inView = IsInView(item);
                if (inView && targetTipUIComp is { View: not null, IsShow: true })
                {
                    _uiSystem.Close(targetTipUIComp.View);
                    targetTipUIComp.View = null;
                    targetTipUIComp.IsShow = false;
                }
                else if (!inView && targetTipUIComp.View == null && !targetTipUIComp.IsShow)
                {
                    _uiSystem.Open<TargetTipUIView>(item, new UICallbackHandler()
                    {
                        OnBeforeShow = (v, d) =>
                        {
                            ref var comp = ref ECSHelper.Instance.TargetTipUIStash.Get(item);
                            comp.View = v as BaseView;
                        }
                    });

                    targetTipUIComp.IsShow = true;
                }
            }
        }

        private void OnComponentAdded(Entity entity, TargetTipUIComponent component)
        {

        }

        private void OnComponentRemoved(Entity entity, TargetTipUIComponent component)
        {
            if (component.View != null)
            {
                _uiSystem.Close(component.View);
                component.View = null;
            }
        }

        private bool IsInView(Entity entity)
        {
            if (!ECSHelper.Instance.PositionStash.Has(entity)) return false;

            var positionComp = ECSHelper.Instance.PositionStash.Get(entity);
            var position = positionComp.position;
            var screenPoint = ECSHelper.Instance.CameraStash.Get(BattleGlobal.Instance.MyPlayer).cc.MainCamera.WorldToScreenPoint(position);

            return screenPoint.z > 0 &&
                   screenPoint.x <= Screen.width && screenPoint.x >= 0 &&
                   screenPoint.y <= Screen.height && screenPoint.y >= 0;
        }
    }
}
