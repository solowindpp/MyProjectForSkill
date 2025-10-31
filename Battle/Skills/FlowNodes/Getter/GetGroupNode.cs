using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取分组信息")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取分组信息")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetGroupNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;

        private int _resultIndex;
        private string _resultGroupKey;
        private int _resultTotalCount;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("Entity");
            AddValueOutput("Key", () => _resultGroupKey);
            AddValueOutput("Index", () => _resultIndex);
            AddValueOutput("TotalCount", () => _resultTotalCount);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                this._resultGroupKey = string.Empty;
                this._resultIndex = 0;
                this._resultTotalCount = 0;

                var entity = this._entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.GroupStash.Has(entity))
                {
                    var group = ECSHelper.Instance.GroupStash.Get(entity);
                    _resultGroupKey = group.key;
                    _resultIndex = group.index;
                    _resultTotalCount = group.count;
                }

                f.Call(_output);
            });
        }
    }
}
