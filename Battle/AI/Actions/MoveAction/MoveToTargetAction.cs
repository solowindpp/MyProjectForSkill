using NodeCanvas.Framework;
using NXII.Battle.ECS;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("朝目标移动")]
    [Category("QUnity")]
    public class MoveToTargetAction : BaseMoveAction
    {
        public BBParameter<float> distance;

        protected override string info
        {
            get { return "朝目标移动"; }
        }

        protected override int GetTargetStateType()
        {
            return EStates.MoveToTarget;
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

            // 将distance参数写入黑板
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("distance", distance.GetValue());

                // 切换到MoveToTarget状态
                hsmComp.hsm.ChangeState(EStates.MoveToTarget);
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
