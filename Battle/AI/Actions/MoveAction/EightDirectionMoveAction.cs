using NodeCanvas.Framework;
using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.ECS.Enums;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("八方位移动")]
    [Category("QUnity")]
    public class EightDirectionMoveAction : BaseMoveAction
    {
        [Name("移动方向")] public BBParameter<EightDirection> direction = EightDirection.Forward;
        [Name("移动距离")] public BBParameter<float> distance = 5f;
        [Name("移动距离类型")] public BBParameter<MoveDistanceType> distanceType = MoveDistanceType.FixedDistance;
        [Name("停止距离阈值")] public BBParameter<float> stopDistanceThreshold = 0.1f;

        protected override string info => "八方位移动";

        protected override int GetTargetStateType()
        {
            return EStates.EightDirectionMove;
        }

        protected override void OnExecute()
        {
            base.OnExecute(); // 写入通用参数到黑板

            var self = this.agent;

            if (!ValidateComponents(self))
            {
                this.EndAction(false);
                return;
            }

            // 将所有参数写入黑板
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("direction", (int)direction.GetValue());
                hsmComp.hsm.Blackboard.Set("distance", distance.GetValue());
                hsmComp.hsm.Blackboard.Set("distanceType", (int)distanceType.GetValue());
                hsmComp.hsm.Blackboard.Set("stopDistanceThreshold", stopDistanceThreshold.GetValue());

                // 切换到EightDirectionMove状态
                hsmComp.hsm.ChangeState(EStates.EightDirectionMove);
            }
        }

        protected override bool ValidateComponents(Entity self)
        {
            var result = base.ValidateComponents(self) && ECSHelper.Instance.TargetStash.Has(self);
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);

            return result &&
                   hasTargetComp.HasTarget() &&
                   !ECSHelper.Instance.DieTagStash.Has(hasTargetComp.Target) &&
                   ECSHelper.Instance.PositionStash.Has(hasTargetComp.Target);
        }
    }
}
