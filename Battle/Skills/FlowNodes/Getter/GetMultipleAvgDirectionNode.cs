using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("平均获取多个方向")]
    [Category("QUnity/Skill/Getter")]
    [Description("平均获取多个方向")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetMultipleAvgDirectionNode : FlowControlNode
    {
        private ValueInput<float> _maxAngle;
        private ValueInput<int> _count;
        private ValueInput<Vector3> _normal;
        [RequiredField] private ValueOutput<Vector3[]> _directions;
        private FlowOutput _output;
        private Vector3[] _directionsValue;

        protected override void RegisterPorts()
        {
            _maxAngle = AddValueInput<float>("Max Angel");
            _count = AddValueInput<int>("Number");
            _normal = AddValueInput<Vector3>("Normal Direction");
            _directions = AddValueOutput<Vector3[]>("Directions", () => _directionsValue);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                _directionsValue = new Vector3[_count.value];
                int total = _count.value;
                float angle = _maxAngle.value / total;
                float halfAngle = _maxAngle.value * 0.5f;

                float halfCount = total * 0.5f;

                for (int i = 0; i < total; i++)
                {
                    Quaternion rotation;
                    if (i + 1 <= halfCount)
                    {
                        rotation = Quaternion.Euler(0, -halfAngle + i * angle, 0);
                    }
                    else
                    {
                        rotation = Quaternion.Euler(0, halfAngle - (total - (i + 1)) * angle, 0);
                    }

                    _directionsValue[i] = rotation * _normal.value;
                }

                f.Call(_output);
            });
        }
    }
}