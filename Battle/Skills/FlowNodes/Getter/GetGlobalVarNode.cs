using FlowCanvas;
using FlowCanvas.Nodes;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取Global属性")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取Global属性")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetGlobalVarNode<T> : FlowControlNode
    {
        [ExposeField, UnityEngine.SerializeField] [Name("属性名")]
        private string _propertyName = "";


        private T _result;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            AddValueOutput("值", () => this._result);
            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var blackboard = GlobalBlackboard.Find("Global");
                if (blackboard != null && blackboard.TryGetVariableValue<T>(this._propertyName, out var value))
                {
                    this._result = value;
                }
                else
                {
                    this._result = default(T);
                }

                _out.Call(f);
            });
        }
    }
}
