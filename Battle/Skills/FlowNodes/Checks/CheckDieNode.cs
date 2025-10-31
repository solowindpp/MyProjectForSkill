using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("检查Entity 死亡")]
    [Category("QUnity/Skill/Checks")]
    [Description("检查Entity 死亡")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class CheckDieNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private FlowOutput _trueOut;
        private FlowOutput _falseOut;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            this._trueOut = AddFlowOutput("True");
            this._falseOut = AddFlowOutput("False");

            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.DieTagStash.Has(entity))
                {
                    f.Call(this._trueOut);
                }
                else
                {
                    f.Call(this._falseOut);
                }
            });
        }
    }
}
