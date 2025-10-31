using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取浮动系数")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取浮动系数")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetFloatingCoefficientNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private float _resultValue = 0f;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("Entity");
            AddValueOutput("Value", () => _resultValue);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive()&&ECSHelper.Instance.FloatingCoefficientStash.Has(entity))
                {
                    var floatingCoefficient = ECSHelper.Instance.FloatingCoefficientStash.Get(entity);
                    _resultValue = floatingCoefficient.GetCoefficient();
                }
                f.Call(this._output);
            });
        }
    }
}
