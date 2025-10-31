using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取Entity")]
    [Category("QUnity/Skill/Getter")]
    [Description("通过Element类型 获取Entity")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetEntityByTypeNode : FlowControlNode
    {
        private AutomaticArray<Entity> _entities = new(5);
        private ValueInput<ElementType> _elementType;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            _elementType = AddValueInput<ElementType>("ElementType");
            AddValueOutput("Entities", () => _entities);
            AddValueOutput("Count", () => _entities.Count);
            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                this._entities.Clear();
                Filter filter = null;
                switch (this._elementType.value)
                {
                    case ElementType.Player:
                        filter = ECSHelper.Instance.PlayerFilter;
                        break;
                    case ElementType.Monster:
                        filter = ECSHelper.Instance.MonsterFilter;
                        break;
                    default:
                        break;
                }

                if (filter != null && filter.GetLengthSlow() > 0)
                {
                    foreach (var entity in filter)
                    {
                        this._entities.Add(entity);
                    }
                }

                f.Call(_out);
            });
        }
    }
}
