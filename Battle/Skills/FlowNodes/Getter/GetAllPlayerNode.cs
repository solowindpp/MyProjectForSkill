using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取所有玩家")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取所有玩家")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetAllPlayerNode : FlowControlNode
    {
        private AutomaticArray<Entity> _entities = new(5);
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            AddValueOutput("Entities", () => _entities);
            AddValueOutput("Count", () => _entities.Count);
            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                this._entities.Clear();
                Filter filter = null;
                filter = ECSHelper.Instance.PlayerFilter;
                if (filter != null && filter.GetLengthSlow() > 0)
                {
                    foreach (var entity in filter)
                    {
                        if (!entity.IsAlive()) continue;
                        this._entities.Add(entity);
                    }
                }

                f.Call(_out);
            });
        }
    }
}
