using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.Controls;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取佩戴的魂装备类型数量")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取佩戴的魂装备类型数量")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetSoulEquipTypeCountNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private ValueInput<int> _soulEquipMainAttrType;
        private FlowOutput _output;

        private int _x;
        private int _y;
        private int _z;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _soulEquipMainAttrType = AddValueInput<int>("SoulEquipMainAttrType");
            _output = AddFlowOutput("Out");
            AddValueOutput<int>("Roots Num", () => _x);
            AddValueOutput<int>("Rootless Num", () => _y);
            AddValueOutput<int>("None Num", () => _z);

            AddFlowInput("In", (f) =>
            {
                this._x = this._y = this._z = 0;
                if (this._entity.value.IsAlive())
                {
                    int type = this._soulEquipMainAttrType.value;
                    if (type == -1)
                    {
                        QUnity.Logger.LogError($"[GetSoulEquipTypeCountNode]：节点传进来的灵魂配件类型是-1");
                    }
                    else
                    {
                        (this._x, this._y, this._z) = SoulEquipController.Instance.GetSoulEquipTypeCount(this._entity.value, (SoulEquipMainAttrType)this._soulEquipMainAttrType.value);
                    }
                }

                f.Call(_output);
            });
        }
    }
}
