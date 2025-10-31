using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取2个Element之间的距离")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取2个Element之间的距离")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetEntitiesDistanceNode : FlowControlNode
    {
        private ValueInput<Entity> _one;
        private ValueInput<Entity> _two;
        private ValueInput<float> _y;
        private ValueOutput<float> _result;
        private FlowOutput _output;

        private float _resultValue = 0;

        protected override void RegisterPorts()
        {
            _one = AddValueInput<Entity>("Element 1");
            _two = AddValueInput<Entity>("Element 2");
            _result = AddValueOutput("Distance", () => _resultValue);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                _resultValue = 0;
                if (this._one.value.IsAlive() && this._two.value.IsAlive())
                {
                    var posCompOne = ECSHelper.Instance.PositionStash.Get(this._one.value);
                    var posCompTwo = ECSHelper.Instance.PositionStash.Get(this._two.value);
                    _resultValue = Vector3.Distance(posCompTwo.position, posCompOne.position);
                }
                f.Call(_output);
            });
        }
    }
}
