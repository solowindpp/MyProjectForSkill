using NodeCanvas.Framework;
using NXII.Battle.ECS;
using ParadoxNotion.Design;

namespace HotFix.Battle.BTree
{
    [Name("检查目标死亡")]
    [Category("QUnity")]
    public class CheckTargetIsAliveCondition : BaseConditionTask
    {
        protected override bool OnCheck()
        {
            var self = this.agent;

            if (!ECSHelper.Instance.TargetStash.Has(self)) return true;
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);

            return hasTargetComp.HasTarget() && ECSHelper.Instance.DieTagStash.Has(hasTargetComp.Target);
        }
    }
}
