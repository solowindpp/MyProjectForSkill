using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取玩家货币数量")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取玩家货币数量")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPlayerMoneyNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private ValueInput<MoneyType> _moneyType;

        private int _num;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _moneyType = AddValueInput<MoneyType>("MoneyType");
            AddValueOutput("Num", () => _num);

            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                this._num = 0;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.MoneyStash.Has(entity))
                    {
                        var moneyComp = ECSHelper.Instance.MoneyStash.Get(entity);
                        moneyComp.MoneyNum.TryGetValue(this._moneyType.value, out _num);
                    }
                }
                f.Call(this._out);
            });
        }
    }
}
