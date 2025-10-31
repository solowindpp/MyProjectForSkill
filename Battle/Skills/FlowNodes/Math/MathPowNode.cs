using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;


namespace NXII.Battle.FlowNodes
{
    [Name("Pow")]
    [Category("QUnity/Skill/Math")]
    [Description("Mathf.Pow")]
    [Color(FlowNodeColors.MathColor)]
    [HasRefreshButton]
    public class MathPowNode : FlowControlNode
    {
        private ValueInput<float> _a;
        private ValueInput<float> _b;
        private FlowOutput _output;

        private float _result;

        protected override void RegisterPorts()
        {
            this._a = AddValueInput<float>("a");
            this._b = AddValueInput<float>("b");
            AddValueOutput("Result", () => _result);
            this._output = AddFlowOutput("Out");
            
            AddFlowInput("In", (f) =>
            {
                var a = this._a.value;
                var b = this._b.value;

                this._result = Mathf.Pow(a, b);
                f.Call(_output);
            });
        }
    }
}