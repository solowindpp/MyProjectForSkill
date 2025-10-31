using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("设置目标")]
    [Category("QUnity/Skill/Setter")]
    [Description("设置 Entity 目标")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetTargetNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _selfEntity;
        [RequiredField] private ValueInput<Entity> _targetEntity;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _selfEntity = AddValueInput<Entity>("自身");
            _targetEntity = AddValueInput<Entity>("目标");

            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._selfEntity.value.IsAlive() && this._targetEntity.value.IsAlive())
                {
                    ref var targetComp = ref ECSHelper.Instance.TargetStash.AddOrGet(_selfEntity.value);
                    targetComp.Target = _targetEntity.value;
                }

                f.Call(_output);
            });
        }
    }
}
