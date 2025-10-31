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
    public sealed class LineMoveSystem : UpdateSystem
    {
        private Filter _filter;
        private AspectFactory<TransformAspect> _transform;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<LineMoveComponent>().With<ViewComponent>().Extend<TransformAspect>()
                .Build();
            this._transform = this.World.GetAspectFactory<TransformAspect>();
        }

        public override void OnUpdate(float deltaTime)
        {
            int count = this._filter.GetLengthSlow();
            for (int i = count - 1; i >= 0; i--)
            {
                var entity = this._filter.GetEntity(i);
                if (!entity.IsAlive()) continue;
                var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
                if (viewComp.View is not IElementMover mover)
                {
                    continue;
                }

                var trs = this._transform.Get(entity);
                ref var pos = ref trs.Translation;
                ref var rot = ref trs.Rotation;
                ref var scale = ref trs.Scale;

                if (!ECSHelper.Instance.LineMoveStash.Has(entity)) continue;
                ref var lineMoveComp = ref ECSHelper.Instance.LineMoveStash.Get(entity);
                var speed = lineMoveComp.BaseData.CurveSpeed.Evaluate(lineMoveComp.BaseData.NowTime + Time.deltaTime);
                var nowspeed = speed * lineMoveComp.Speed;
                lineMoveComp.BaseData.NowTime += Time.deltaTime * nowspeed;
                if (lineMoveComp.BaseData.NowTime > lineMoveComp.BaseData.Duration)
                {
                    if (lineMoveComp.ArriveMaxDistanceCallback != null)
                    {
                        if (lineMoveComp.ArriveMaxDistanceCallback())
                        {
                            mover.StopMove();
                            if (entity.IsAlive()) entity.Destroy();
                            continue;
                        }
                    }
                    else
                    {
                        mover.StopMove();
                        if (entity.IsAlive()) entity.Destroy();
                        continue;
                    }
                }

                if (lineMoveComp.BaseData.Duration == 0) continue;
                Vector3 position = CalculateCurvePoint(lineMoveComp.BaseData.NowTime / lineMoveComp.BaseData.Duration,
                    lineMoveComp.BaseData.OffsetPositionPower,
                    lineMoveComp.StartPosition, lineMoveComp.Direction, lineMoveComp.MaxDistance,
                    lineMoveComp.BaseData.CurveOffsetPosition);

                mover.Move(position- pos.position);
                if (lineMoveComp.BaseData.AutoRotation && lineMoveComp.Direction != Vector3.zero)
                    rot.rotation = Quaternion.LookRotation(lineMoveComp.Direction);
            }
        }

        private Vector3 CalculateCurvePoint(float t, float power, Vector3 startPoint, Vector3 dir, float maxDistance,
            AnimationCurve curve)
        {
            if (dir == Vector3.zero) return startPoint;
            Vector3 point = startPoint + dir * t * maxDistance;
            Quaternion quat = Quaternion.LookRotation(dir);
            Vector3 offset = quat * new Vector3(curve.Evaluate(t), 0, 0);
            point += offset * power;
            return point;
        }
    }
}
