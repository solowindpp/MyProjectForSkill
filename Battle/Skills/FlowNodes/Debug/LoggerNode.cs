using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    [Name("日志输出")]
    [Category("QUnity/Debug")]
    [Description("Logger Node")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.DebugColor)]
    public class LoggerNode : CallableActionNode<LogType, string>
    {
        public override void Invoke(LogType a, string b)
        {
            QUnity.Logger.LogFormat(a, LogOption.None, null, b);
        }
    }

}