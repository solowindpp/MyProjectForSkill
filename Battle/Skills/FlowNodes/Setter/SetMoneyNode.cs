using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("添加货币")]
    [Category("QUnity/Skill/Setter")]
    [Description("添加货币")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetMoneyNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<int> _moneyType;
        [RequiredField] private ValueInput<int> _value;

        private int _resultValue;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            _moneyType = AddValueInput<int>("MoneyType");
            _value = AddValueInput<int>("AddValue");
            AddValueOutput("FinalValue", () => _resultValue);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    this._resultValue = entity.AddMoney(this._moneyType.value, this._value.value);
                }

                f.Call(_output);
            });
        }
    }
}
