using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("次数限制")]
    [Category("QUnity")]
    [ParadoxNotion.Design.Icon("Clock")]
    [Description("限制子节点可计数次数；当'仅成功计数'为真时，仅在子节点返回Success时计数。计数用尽后，不再执行子节点并直接返回Failure。")]
    public class CountLimiter : BTDecorator
    {
        public BBParameter<int> CheckCount = 1;
        public BBParameter<bool> RequireSuccessToCount = false;

        private int _usedCount = 0;

        public override void OnGraphStarted()
        {
            _usedCount = 0;
        }

        public override void OnGraphStoped()
        {
            _usedCount = 0;
        }

        protected override Status OnExecute(Component agent, IBlackboard blackboard)
        {
            if (decoratedConnection == null)
            {
                return Status.Optional;
            }

            if (_usedCount >= CheckCount.value || CheckCount.value <= 0)
            {
                return Status.Failure;
            }

            var childStatus = decoratedConnection.Execute(agent, blackboard);

            if (childStatus == Status.Running)
            {
                return Status.Running;
            }

            bool shouldCount = !RequireSuccessToCount.value || childStatus == Status.Success;
            if (shouldCount) _usedCount++;

            return childStatus;
        }

        protected override void OnReset()
        {
        }
    }
}