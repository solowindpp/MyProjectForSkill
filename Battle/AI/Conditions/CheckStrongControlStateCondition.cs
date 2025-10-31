using NodeCanvas.Framework;
using NXII.Battle.ECS;
using ParadoxNotion.Design;

namespace HotFix.Battle.BTree
{
    [Name("检查强控状态")]
    [Category("QUnity")]
    public class CheckStrongControlStateCondition : BaseConditionTask
    {
        protected override string info => $"检查强控状态";

        protected override bool OnCheck()
        {
            var self = this.agent;

            if (self.Id == 0)
            {
                return false;
            }

            if (!ECSHelper.Instance.StateStash.Has(self))
            {
                return false;
            }
            
            return ECSHelper.Instance.InStrongControlStateStash.Has(self);
        }
    }
}