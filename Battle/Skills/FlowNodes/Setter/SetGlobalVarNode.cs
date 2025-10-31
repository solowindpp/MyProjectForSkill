using FlowCanvas;
using FlowCanvas.Nodes;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using QkFramework;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("设置Global属性")]
    [Category("QUnity/Skill/Setter")]
    [Description("设置Global属性")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetGlobalVarNode<T> : FlowControlNode
    {
        [ExposeField, UnityEngine.SerializeField] [Name("属性名")]
        private string _propertyName = "";

        private ValueInput<T> _inputValue;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            _inputValue = AddValueInput<T>("Value");
            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var blackboard = GlobalBlackboard.Find("Global");
                if (blackboard != null)
                {
                    blackboard.SetVariableValue(this._propertyName, _inputValue.value);
                    _out.Call(f);
                }
                else
                {
                    QUnity.Logger.LogError($" Global Blackboard not found! ");
                }
            });
        }
    }
}
