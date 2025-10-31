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
    public sealed class FollowAroundMoveSystem : UpdateSystem
    {
        private Filter _filter;
        private AspectFactory<TransformAspect> _transform;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<FollowAroundMoveComponent>().Without<QJGobackTag>().Extend<TransformAspect>().Build();
            this._transform = this.World.GetAspectFactory<TransformAspect>();
        }

        public override void OnUpdate(float deltaTime)
        {
            int count = this._filter.GetLengthSlow();
            for (int i = count - 1; i >= 0; i--)
            {
                var entity = this._filter.GetEntity(i);
                if (!entity.IsAlive()) continue;

                if (!ECSHelper.Instance.FollowAroundMoveStash.Has(entity))
                {
                    OnComplete(entity);
                }
                else
                {
                    ref var arroundMoveComp = ref ECSHelper.Instance.FollowAroundMoveStash.Get(entity);
                    if (!arroundMoveComp.Target.IsAlive())
                    {
                        OnComplete(entity);
                        continue;
                    }

                    var trs = this._transform.Get(entity);
                    ref var firePosComp = ref trs.Translation;
                    ref var fireRotComp = ref trs.Rotation;
                    var viewComp = ECSHelper.Instance.ViewStash.Get(entity);

                    float nowSpeed = arroundMoveComp.Speed;
                    nowSpeed = CalculateCurvePoint(arroundMoveComp.BaseData.NowTime + Time.deltaTime, 1, arroundMoveComp.BaseData.CurveSpeed) * nowSpeed;

                    if (arroundMoveComp.BaseData.Duration > 0)
                    {
                        arroundMoveComp.BaseData.NowTime += Time.deltaTime;
                        if (arroundMoveComp.BaseData.NowTime > arroundMoveComp.BaseData.Duration)
                        {
                            if (OnComplete(entity)) continue;
                        }
                    }

                    var timeOffset = Time.time - arroundMoveComp.StartTime;

                    Vector3 centerPosition;
                    if (arroundMoveComp.IsFollowTarget)
                    {
                        var targetPosComp = ECSHelper.Instance.PositionStash.Get(arroundMoveComp.Target);
                        centerPosition = targetPosComp.position;
                    }
                    else
                    {
                        var bornTransformComp = ECSHelper.Instance.BornTransformStash.Get(entity);
                        centerPosition = bornTransformComp.position;
                    }

                    var offsetPosition = arroundMoveComp.OffsetPosition ?? Vector3.zero;
                    var tmpAngle = timeOffset * nowSpeed;
                    tmpAngle %= 360;

                    float t = arroundMoveComp.BaseData.Duration > 0 ? arroundMoveComp.BaseData.NowTime / arroundMoveComp.BaseData.Duration : 0f;
                    if (arroundMoveComp.AllowLoop) t = arroundMoveComp.BaseData.Duration > 0 ? arroundMoveComp.BaseData.NowTime % arroundMoveComp.BaseData.Duration / arroundMoveComp.BaseData.Duration : 0f;
                    Vector3 dir = new Vector3(CalculateCurvePoint(t, arroundMoveComp.BaseData.OffsetPositionPower, arroundMoveComp.BaseData.CurveOffsetPosition), 0, 1);
                    Quaternion rotation = Quaternion.Euler(0, tmpAngle, 0);

                    if (!arroundMoveComp.FixedOffset)
                    {
                        dir = rotation * dir;
                        dir *= arroundMoveComp.Radius;
                        var view = (viewComp.View as MonoBehaviour);
                        if (view != null) view.transform.position = centerPosition + dir + offsetPosition;
                    }
                    else
                    {
                        var view = (viewComp.View as MonoBehaviour);
                        if (view != null) view.transform.position = centerPosition + rotation * offsetPosition;
                    }

                    fireRotComp.rotation = rotation * Quaternion.Euler(arroundMoveComp.OffsetRotation);
                }
            }
        }

        private bool OnComplete(Entity entity)
        {
            if (ECSHelper.Instance.FollowAroundMoveStash.Has(entity))
            {
                var followAroundMoveComp = ECSHelper.Instance.FollowAroundMoveStash.Get(entity);
                if (followAroundMoveComp.OnEnd != null && followAroundMoveComp.OnEnd() && !followAroundMoveComp.AllowLoop)
                {
                    if (entity.IsAlive())
                        entity.Destroy();
                    return true;
                }

                if (!followAroundMoveComp.Target.IsAlive())
                {
                    return true;
                }
            }
            else
            {
                if (entity.IsAlive())
                    entity.Destroy();
                return true;
            }

            return false;
        }

        private float CalculateCurvePoint(float t, float power, AnimationCurve curve)
        {
            return curve?.Evaluate(t) ?? 1f * power;
        }
    }
}
