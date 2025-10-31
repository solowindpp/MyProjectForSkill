using FlowCanvas;
using QkFramework;
using QkFramework.Actions;
using System;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("Call Stop")]
    [Category("QUnity/Skill/Actions")]
    [HasRefreshButton]
    [ParadoxNotion.Design.Color(FlowNodeColors.TimelineColor)]
    public class CallStopNode : FlowNode
    {
        protected override void RegisterPorts()
        {
            AddFlowInput("In", (f) =>
            {
                try
                {
                    (this.graphAgent as IFireInfo)?.Stop();
                }
                catch (Exception e)
                {
                    QUnity.Logger.LogError(e);
                }
            });
        }
    }
}

