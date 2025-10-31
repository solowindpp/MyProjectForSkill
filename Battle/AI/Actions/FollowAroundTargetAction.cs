using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("跟随环绕目标")]
    [Category("QUnity")]
    public class FollowAroundTargetAction : BaseActionTask
    {
        [Name("环绕半径")] public BBParameter<float> Radius = 5f;
        [Name("坐标偏移")] public BBParameter<Vector3> OffsetPosition = Vector3.zero;
        [Name("高度偏移")] public BBParameter<float> OffsetHeight = 0f;
        [Name("跟随环绕目标")] public BBParameter<Entity> FollowAroundTarget;
        [Name("自动旋转")] public BBParameter<bool> AutoRotation = true;
        [Name("持续时间")] public BBParameter<float> Duration = 1f;
        [Name("位置偏移强度")] public BBParameter<float> OffsetPositionPower = 1f;
        [Name("移动速度")] public BBParameter<float> Speed = 100f;
        [Name("目标偏移高度幂次")] public BBParameter<float> TargetOffsetHeightPow = 0.5f;
        [Name("允许循环")] public BBParameter<bool> AllowLoop = true;
        [Name("固定偏移")] public BBParameter<bool> FixedOffset = true;
        [Name("偏移旋转")] public BBParameter<Vector3> OffsetRotation = new Vector3(0, 0, 90);

        protected override string info => "跟随环绕目标";

        protected override void OnExecute()
        {
            var self = this.agent;

            var target = FollowAroundTarget.value;
            if (!target.IsAlive())
            {
                this.EndAction(false);
                return;
            }

            if (ECSHelper.Instance.FollowAroundMoveStash.Has(self))
            {
                this.EndAction(true);
                return;
            }

            var yOffset = Vector3.zero;
            if (OffsetHeight.value != 0f)
            {
                if (ECSHelper.Instance.BodyRadiusStash.Has(target))
                {
                    var bodyRadiusComp = ECSHelper.Instance.BodyRadiusStash.Get(target);
                    yOffset = Vector3.up * (bodyRadiusComp.Height * OffsetHeight.value);
                }
                else
                {
                    yOffset = Vector3.up * OffsetHeight.value;
                }
            }

            ref var followAroundMoveComp = ref ECSHelper.Instance.FollowAroundMoveStash.Add(this.agent);

            followAroundMoveComp.BaseData = new MovementBaseData()
            {
                Duration = Duration.value,
                AutoRotation = AutoRotation.value,
                OffsetPositionPower = OffsetPositionPower.value,
                NowTime = 0f,
                CurveOffsetPosition = null,
                CurveSpeed = null
            };

            followAroundMoveComp.Target = target;
            followAroundMoveComp.TargetOffsetHeightPow = TargetOffsetHeightPow.value;
            followAroundMoveComp.Radius = Radius.value;
            followAroundMoveComp.Speed = Speed.value;
            followAroundMoveComp.AllowLoop = AllowLoop.value;
            followAroundMoveComp.FixedOffset = FixedOffset.value;
            followAroundMoveComp.OffsetRotation = OffsetRotation.value;
            followAroundMoveComp.OffsetPosition = yOffset + OffsetPosition.value;
            followAroundMoveComp.IsFollowTarget = true;
        }
    }
}
