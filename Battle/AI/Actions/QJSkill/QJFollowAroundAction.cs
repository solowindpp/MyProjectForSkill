using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("七剑跟随环绕")]
    [Category("QUnity/QJ")]
    public class QJFollowAroundAction : FollowAroundTargetAction
    {
        [Name("距离")] public BBParameter<float> Distance = 5f;
        [Name("是否跟随目标")] public BBParameter<bool> IsFollowTarget = true;

        protected override string info => "七剑跟随环绕";

        protected override void OnExecute()
        {
            var self = this.agent;

            var playerTarget = BattleGlobal.Instance.MyPlayer;
            if (!playerTarget.IsAlive())
            {
                this.EndAction(false);
                return;
            }

            if (ECSHelper.Instance.FollowAroundMoveStash.Has(self))
            {
                if (IsFollowTarget.value)
                {
                    ref var tmpComp = ref ECSHelper.Instance.FollowAroundMoveStash.Get(self);
                    var targetEntity = tmpComp.Target;
                    var selfPos = ECSHelper.Instance.BornTransformStash.Get(self).position;
                    var targetPos = ECSHelper.Instance.PositionStash.Get(targetEntity).position;
                    tmpComp.IsFollowTarget = Vector3.Distance(selfPos, targetPos) <= Distance.value;
                }

                this.EndAction(false);
                return;
            }

            var groupComp = ECSHelper.Instance.GroupStash.AddOrGet(self);
            var circleOffset = CalculateCirclePoint(groupComp.index, groupComp.count, Radius.value);
            var yOffset = Vector3.zero;
            if (ECSHelper.Instance.BodyRadiusStash.Has(playerTarget))
            {
                var bodyRadiusComp = ECSHelper.Instance.BodyRadiusStash.Get(playerTarget);
                yOffset = Vector3.up * (bodyRadiusComp.Height * TargetOffsetHeightPow.value);
            }
            yOffset += Vector3.up * OffsetHeight.value;

            ref var followAroundMoveComp = ref ECSHelper.Instance.FollowAroundMoveStash.Add(self);
            followAroundMoveComp.BaseData = new MovementBaseData()
            {
                Duration = Duration.value,
                AutoRotation = AutoRotation.value,
                OffsetPositionPower = OffsetPositionPower.value,
                NowTime = 0f,
                CurveOffsetPosition = null,
                CurveSpeed = null
            };
            followAroundMoveComp.Target = playerTarget;
            followAroundMoveComp.TargetOffsetHeightPow = TargetOffsetHeightPow.value;
            followAroundMoveComp.Radius = Radius.value;
            followAroundMoveComp.Speed = Speed.value;
            followAroundMoveComp.AllowLoop = AllowLoop.value;
            followAroundMoveComp.FixedOffset = FixedOffset.value;
            followAroundMoveComp.OffsetRotation = OffsetRotation.value;
            followAroundMoveComp.OffsetPosition = yOffset + circleOffset;
            followAroundMoveComp.IsFollowTarget = IsFollowTarget.value;
            followAroundMoveComp.StartTime = this.ownerSystem.elapsedTime;

            ECSHelper.Instance.QJGobackTagStash.AddOrGet(self);
            this.EndAction(true);
        }

        /// <summary>
        /// 计算圆周分布点位置
        /// </summary>
        /// <param name="index">当前索引</param>
        /// <param name="count">总数量</param>
        /// <param name="radius">半径</param>
        /// <returns>圆周上的位置偏移</returns>
        private Vector3 CalculateCirclePoint(int index, int count, float radius)
        {
            if (count <= 0) return Vector3.zero;

            float angleDeg = 360f / count * index;
            float angleRad = angleDeg * Mathf.Deg2Rad;
            float x = Mathf.Cos(angleRad) * radius;
            float z = Mathf.Sin(angleRad) * radius;

            return new Vector3(x, 0f, z);
        }
    }
}
