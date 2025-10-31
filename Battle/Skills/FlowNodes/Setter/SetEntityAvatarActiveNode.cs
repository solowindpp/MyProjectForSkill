using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("设置 Entity Avatar 启用")]
    [Category("QUnity/Skill/Setter")]
    [Description("设置 Entity Avatar 启用")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetEntityAvatarActiveNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.IsAlive() && ECSHelper.Instance.AvatarStash.Has(this._entity.value))
                {
                    var avatarComp = ECSHelper.Instance.AvatarStash.Get(this._entity.value);
                    avatarComp.Spawn.Go.SetActive(true);
                }

                f.Call(_output);
            });
        }
    }
}
