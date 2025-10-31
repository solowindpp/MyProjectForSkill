using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.ECS
{
    [Name("销毁Entity")]
    [Category("QUnity/ECS")]
    [Description("销毁 Entity 对象")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class EntityDestroyNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("Entity");
            var outPort = AddFlowOutput("Out");
            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.PlayerTagStash.Has(entity))
                    {
                        QUnity.Logger.LogError($"Player被技能{this.graphAgent.name}逻辑销毁了！！！！！");
                    }

                    entity.Destroy();
                }

                f.Call(outPort);
            });
        }
    }
}
