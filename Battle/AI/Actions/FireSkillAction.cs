using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh.Helpers;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("施放技能")]
    [Category("QUnity")]
    public class FireSkillAction : BaseActionTask
    {
        [Name("技能名称")] public BBParameter<int> skillID = 0;
        [Name("是否需要检测目标")] public BBParameter<bool> isCheckTarget = false;
        [Name("是否强制切换攻击")] public BBParameter<bool> isForceSwitchAttack = false;
        [Name("仅检测技能完成")] public BBParameter<bool> isOnlyCheckComplete = false;

        protected override string info => $"施放技能:{skillID.value}";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!self.IsAlive() || ECSHelper.Instance.DieTagStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            if (isCheckTarget.value)
            {
                if (ECSHelper.Instance.TargetStash.Has(self))
                {
                    var hasTargetCmp = ECSHelper.Instance.TargetStash.Get(self);
                    if (!hasTargetCmp.HasTarget() || ECSHelper.Instance.DieTagStash.Has(hasTargetCmp.Target))
                    {
                        this.EndAction(false);
                        return;
                    }
                }
                else
                {
                    this.EndAction(false);
                    return;
                }
            }

            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("skillID", skillID.value);
                hsmComp.hsm.Blackboard.Set("isOnlyCheckComplete", isOnlyCheckComplete.value);
                if (isForceSwitchAttack.value)
                {
                    hsmComp.hsm.ChangeStateForce(EStates.ATTACK);
                }
                else hsmComp.hsm.ChangeState(EStates.ATTACK);
            }
        }

        protected override void OnUpdate()
        {
            var self = this.agent;

            if (ECSHelper.Instance.StateStash.Has(self))
            {
                var stateComp = ECSHelper.Instance.StateStash.Get(self);

                if (stateComp.state == EStates.ATTACK) return;
                EndAction();
            }
        }

        protected override void OnStop()
        {
            base.OnStop();
        }
    }
}
