using NXII.Battle;
using NXII.Battle.ECS;
using ParadoxNotion.Design;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("清除目标")]
    [Category("QUnity")]
    public class ClearTargetAction : BaseActionTask
    {
        protected override string info
        {
            get { return "清除目标"; }
        }

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!ECSHelper.Instance.TargetStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            ref var hasTargetCmp = ref ECSHelper.Instance.TargetStash.Get(self);
            hasTargetCmp.Target = default;
            this.EndAction();
        }
    }
}
