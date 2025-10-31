using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("取反")]
    [Category("QUnity")]
    public class NegationDecorator : BTDecorator
    {
        protected override Status OnExecute(Component agent, IBlackboard blackboard)
        {
            if (decoratedConnection.status == Status.Success)
            {
                return Status.Failure;
            }

            if (decoratedConnection.status == Status.Failure)
            {
                return Status.Success;
            }
            
            return decoratedConnection.Execute(agent, blackboard);
        }
    }
}