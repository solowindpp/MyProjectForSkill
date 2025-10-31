using NodeCanvas.Framework;
using NXII.Battle.ECS;
using ParadoxNotion.Design;

namespace NXII.Battle.BTree
{
    [Name("取消跟随环绕目标")]
    [Category("QUnity")]
    public class CancelFollowAroundTargetAction : BaseActionTask
    {
        protected override string info => "取消跟随环绕目标";

        protected override void OnExecute()
        {
            var self = this.agent;

            // 移除FollowAroundMoveComponent组件以停止环绕移动
            if (ECSHelper.Instance.FollowAroundMoveStash.Has(self))
            {
                ECSHelper.Instance.FollowAroundMoveStash.Remove(self);
            }

            EndAction();
        }
    }
}
