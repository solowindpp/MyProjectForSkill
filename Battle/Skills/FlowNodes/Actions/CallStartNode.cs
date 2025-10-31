using FlowCanvas;
using QkFramework;
using QkFramework.Actions;
using System;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("Call Start")]
    [Category("QUnity/Skill/Actions")]
    [HasRefreshButton]
    [ParadoxNotion.Design.Color(FlowNodeColors.TimelineColor)]
    public class CallStartNode : FlowNode
    {
        protected override void RegisterPorts()
        {
            AddFlowInput("In", (f) =>
            {
                try
                {
                    QUnity.Mono.Invoke((v) =>
                    {
                        (this.graphAgent as IFireInfo)?.Fire();
                    },0f);
                }
                catch (Exception e)
                {
                    QUnity.Logger.LogError(e);
                }
            });
        }
    }
}
