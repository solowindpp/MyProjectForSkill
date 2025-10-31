using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("玩家眩晕")]
    [Category("QUnity/Skill/Actions")]
    [Description("玩家眩晕")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class PlayerDizzinessNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private ValueInput<float> _duration;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            _duration = AddValueInput<float>("Duration");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (!ECSHelper.Instance.PlayerDizzinessStash.Has(entity))
                    {
                        ref var comp = ref ECSHelper.Instance.PlayerDizzinessStash.Add(entity);
                        comp.Duration = this._duration.value;
                    }
                }

                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                ECSHelper.Instance.PlayerDizzinessStash.TryRemove(this._entity.value);
            });
        }
    }
}
