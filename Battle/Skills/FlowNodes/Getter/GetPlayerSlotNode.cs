using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取Player槽位")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取Player槽位")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPlayerSlotNode : FlowControlNode
    {
        private ValueInput<int> _slotType;
        private ValueInput<Entity> _entity;

        private Entity _result;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            _slotType = AddValueInput<int>("Slot Type");
            _entity = AddValueInput<Entity>("Entity");
            AddValueOutput("Slot Entity", () => _result);

            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.IsAlive())
                {
                    var comp = ECSHelper.Instance.SlotStash.Get(this._entity.value);
                    if (comp.Slots.TryGetValue((SoulEquipMainAttrType)this._slotType.value, out var slotEntity))
                    {
                        _result = slotEntity;
                        f.Call(this._out);
                    }
                }
                else
                {
                    _result = default;
                    f.Call(this._out);
                }
            });
        }
    }
}
