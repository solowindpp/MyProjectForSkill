using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取玩家连击信息")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取玩家连击信息")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPlayerComboNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;

        private int _count;
        private int _maxCount;

        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            AddValueOutput("Count", () => _count);
            AddValueOutput("MaxCount", () => _maxCount);

            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                this._count = this._maxCount = 0;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.PlayerComboStash.Has(entity))
                    {
                        var comp = ECSHelper.Instance.PlayerComboStash.Get(entity);
                        this._count= comp.ComboCount;
                        this._maxCount = comp.MaxComboCount;
                    }
                }
                f.Call(this._out);
            });
        }
    }
}
