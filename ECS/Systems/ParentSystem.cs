using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class ParentSystem : UpdateSystem
    {
        private Filter _filter;
        private AspectFactory<TransformAspect> _transform;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<ParentComponent>().With<OffsetPositionComponent>().With<OffsetAngleComponent>().Extend<TransformAspect>().Build();
            this._transform = this.World.GetAspectFactory<TransformAspect>();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in this._filter)
            {
                if (!entity.IsAlive()) continue;
                ref var parentComp = ref ECSHelper.Instance.ParentStash.Get(entity);
                var trs = this._transform.Get(entity);
                ref var trans = ref trs.Translation;
                ref var rot = ref trs.Rotation;
                ref var scale = ref trs.Scale;
                var offsetComp = ECSHelper.Instance.OffsetPositionStash.Get(entity);
                var offsetAngleComp = ECSHelper.Instance.OffsetAngleStash.Get(entity);
                var target = parentComp.Parent;
                var targetTrs = this._transform.Get(target);

                if (target.IsAlive())
                {
                    ref var target_trans = ref targetTrs.Translation;
                    ref var target_rot = ref targetTrs.Rotation;
                    ref var target_scale = ref targetTrs.Scale;

                    //change position
                    if (parentComp.IsFollowPosition)
                    {
                        var offset = offsetComp.Type == OffsetPositionType.Relative
                            ? target_rot.rotation * offsetComp.Value
                            : offsetComp.Value;

                        var targetPos = target_trans.position + offset;
                        float halfHeight = 0.5f;
                        if (ECSHelper.Instance.BodyRadiusStash.Has(target))
                        {
                            var bodyRadiusComp = ECSHelper.Instance.BodyRadiusStash.Get(target);
                            halfHeight = bodyRadiusComp.Height * 0.5f;
                        }

                        switch (offsetComp.Pivot)
                        {
                            case FollowPivot.Center:
                                break;
                            case FollowPivot.Top:
                                halfHeight *= 2;
                                break;
                            case FollowPivot.Bottom:
                                halfHeight = 0f;
                                break;
                        }

                        targetPos.y += halfHeight;
                        trans.position = targetPos;
                    }

                    //change rotation
                    if (parentComp.IsFollowRotation)
                    {
                        var angle = target_rot.rotation.eulerAngles + offsetAngleComp.Angle;
                        rot.rotation = Quaternion.Euler(angle);
                    }
                }
                else
                {
                    entity.Destroy();
                }
            }
        }
    }
}
