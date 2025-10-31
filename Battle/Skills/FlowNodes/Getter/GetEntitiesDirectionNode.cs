using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取2个Entity之间的朝向")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取2个Entity之间的朝向")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetEntitiesDirectionNode : FlowControlNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("计算距离")]
        private bool _judgeDistance = false;

        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("锁定Y值")]
        private bool _lockY = false;

        private ValueInput<Entity> _one;
        private ValueInput<Entity> _two;
        private ValueInput<float> _y;
        private FlowOutput _output;

        private Vector3 _resultValue = new();
        private float _distance = 0;

        protected override void RegisterPorts()
        {
            _one = AddValueInput<Entity>("Entity1");
            _two = AddValueInput<Entity>("Entity2");
            AddValueOutput<Vector3>("朝向", () => _resultValue);
            if (_judgeDistance)
            {
                AddValueOutput("距离", () => _distance);
            }
            _output = AddFlowOutput("Out");

            if (_lockY)
            {
                this._y = AddValueInput<float>("Y值");
            }

            AddFlowInput("In", (f) =>
            {
                this._resultValue = Vector3.zero;
                this._distance = 0;
                if (this._one.value.IsAlive() && this._two.value.IsAlive())
                {
                    var posCompOne = ECSHelper.Instance.PositionStash.Get(this._one.value);
                    var posCompTwo = ECSHelper.Instance.PositionStash.Get(this._two.value);
                    var dir = posCompTwo.position - posCompOne.position;
                    _resultValue = dir.normalized;
                    if (_judgeDistance)
                    {
                        _distance = Vector3.Distance(posCompOne.position, posCompTwo.position);
                    }
                    if (this._lockY) _resultValue.y = this._y.value;
                }

                f.Call(_output);
            });
        }
    }
}
