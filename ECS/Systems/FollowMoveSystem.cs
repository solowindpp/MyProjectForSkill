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
    public sealed class FollowMoveSystem : UpdateSystem
    {
        private Filter _filter;
        private AspectFactory<TransformAspect> _transform;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<FollowMoveComponent>().Extend<TransformAspect>().Build();
            this._transform = this.World.GetAspectFactory<TransformAspect>();
        }

        public override void OnUpdate(float deltaTime)
        {
            int count = this._filter.GetLengthSlow();
            for (int i = count - 1; i >= 0; i--)
            {
                var entity = this._filter.GetEntity(i);
                if (!entity.IsAlive()) continue;

                ref var followMoveComp = ref ECSHelper.Instance.FollowMoveStash.Get(entity);

                var trs = this._transform.Get(entity);
                ref var firePosComp = ref trs.Translation;
                ref var fireRotComp = ref trs.Rotation;

                var target = followMoveComp.Target;

                if (!target.IsAlive() || (target.IsAlive() && followMoveComp.LastTargetPosition == Vector3.zero))
                {
                    //丢失目标
                    TriggerEnd(entity);
                    continue;
                }

                Vector3 targetPosition = target.IsAlive()
                    ? ECSHelper.Instance.PositionStash.Get(target).position
                    : followMoveComp.LastTargetPosition;
                followMoveComp.LastTargetPosition = targetPosition;

                if (ECSHelper.Instance.BodyRadiusStash.Has(target))
                {
                    var bodyRadiusComp = ECSHelper.Instance.BodyRadiusStash.Get(target);
                    targetPosition += new Vector3(0, bodyRadiusComp.Height * 0.5f, 0);
                }
                else
                {
                    targetPosition += new Vector3(0, 0.5f, 0);
                }

                if (Vector3.Distance(targetPosition, firePosComp.position) < followMoveComp.JudgeDistance)
                {
                    TriggerEnd(entity);
                    continue;
                }

                followMoveComp.BaseData.Duration = Vector3.Distance(targetPosition, followMoveComp.StartPosition);
                if (followMoveComp.BaseData.Duration == 0)
                {
                    followMoveComp.BaseData.Duration = 1;
                }

                var nowspeed = followMoveComp.BaseData.CurveSpeed.Evaluate(followMoveComp.BaseData.NowTime + Time.deltaTime) * followMoveComp.Speed;
                followMoveComp.BaseData.NowTime += Time.deltaTime * nowspeed;

                var t = followMoveComp.BaseData.NowTime / followMoveComp.BaseData.Duration;
                Vector3 point = Vector3.Lerp(followMoveComp.StartPosition, targetPosition, t);
                Vector3 dir = (targetPosition - followMoveComp.StartPosition).normalized;
                Quaternion quat = Quaternion.LookRotation(dir);
                Vector3 offset = quat * new Vector3(followMoveComp.BaseData.CurveOffsetPosition.Evaluate(t), 0, 0);
                point += offset * followMoveComp.BaseData.OffsetPositionPower;
                firePosComp.position = point;
                fireRotComp.rotation = quat;

                //dispatch move event
                if (followMoveComp.OnMove != null)
                {
                    followMoveComp.OnMove(entity);
                }
            }
        }

        private void TriggerEnd(Entity entity)
        {
            if (ECSHelper.Instance.FollowMoveStash.Has(entity))
            {
                var comp = ECSHelper.Instance.FollowMoveStash.Get(entity);
                if (comp.OnArrive())
                {
                    if (entity.IsAlive())
                        entity.Destroy();
                }
            }
            else
            {
                if (entity.IsAlive())
                    entity.Destroy();
            }
        }
    }
}
