using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取目标")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取目标")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetTargetNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;

        private Entity _target;

        private FlowOutput _trueOut;
        private FlowOutput _falseOut;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            AddValueOutput("Target", () => this._target);

            _trueOut = AddFlowOutput("Has");
            _falseOut = AddFlowOutput("No");

            AddFlowInput("In", (f) =>
            {
                this._target = default;
                if (this._entity.value.Id == 0) return;
                if (!ECSHelper.Instance.TargetStash.Has(this._entity.value))
                {
                    f.Call(_falseOut);
                    return;
                }
                var targetComp = ECSHelper.Instance.TargetStash.Get(this._entity.value);
                this._target = targetComp.Target;
                f.Call(_trueOut);
            });
        }
    }
}
