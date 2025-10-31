using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("旋转向量")]
    [Category("QUnity/Skill/Setter")]
    [Description("旋转向量")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class RotateVectorNode : FlowControlNode
    {
        private ValueInput<Vector3> _vector;
        private ValueInput<Vector3> _offsetAngle;
        private ValueOutput<Vector3> _outVector;

        private Vector3 _resultVector;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _vector = AddValueInput<Vector3>("Vector");
            _offsetAngle = AddValueInput<Vector3>("Angle Offset");
            _outVector = AddValueOutput<Vector3>("Final Vector", () => _resultVector);
            _output = AddFlowOutput("Out");

            AddFlowInput("In",  (f) =>
            {
                _resultVector =  Quaternion.Euler(_offsetAngle.value) * _vector.value;
                f.Call(_output);
            });
        }
    }
}