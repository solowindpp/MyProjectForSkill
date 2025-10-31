using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取角色槽位属性")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取角色槽位属性")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPlayerSoltPropertyNode : FlowControlNode
    {
        [SerializeField, RequiredField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("属性类型")]
        private AttributesType _attrType;

        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<SoulEquipMainAttrType> _slotType;
        [RequiredField] private ValueOutput<int> _value;
        [RequiredField] private ValueOutput<float> _valueFloat;

        private FlowOutput _output;
        private int _resultValue = 0;
        private float _resultValueFloat = 0f;

        protected override void RegisterPorts()
        {
            switch (this._attrType)
            {
                case AttributesType.GlobalAtkF:
                case AttributesType.NormalAtkF:
                case AttributesType.CritF:
                case AttributesType.CritDamageF:
                case AttributesType.SkillCdF:
                    _valueFloat = AddValueOutput("ValueFloat", () => _resultValueFloat);
                    break;
                case AttributesType.NormalAtk:
                    _value = AddValueOutput("Value", () => _resultValue);
                    break;
                default:
                    break;
            }

            _entity = AddValueInput<Entity>("Element");
            _slotType = AddValueInput<SoulEquipMainAttrType>("Slot Type");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                this._resultValue = 0;
                this._resultValueFloat = 0f;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.SlotStash.Has(entity))
                    {
                        var soulComp = ECSHelper.Instance.SlotStash.Get(entity);
                        if (soulComp.Slots.TryGetValue(this._slotType.value, out var slotEntity))
                        {
                            entity = slotEntity;
                            if (ECSHelper.Instance.NumericStash.Has(entity))
                            {
                                switch (this._attrType)
                                {
                                    case AttributesType.GlobalAtkF:
                                    case AttributesType.NormalAtkF:
                                    case AttributesType.CritF:
                                    case AttributesType.CritDamageF:
                                    case AttributesType.SkillCdF:
                                        this._resultValueFloat = entity.GetFloatProperty(this._attrType);
                                        break;
                                    case AttributesType.NormalAtk:
                                        this._resultValue = entity.GetIntProperty(this._attrType);
                                        break;
                                    default:
                                        this._resultValueFloat = 0;
                                        this._resultValue = 0;
                                        QUnity.Logger.LogError($"角色部件上没有此属性类型 {_attrType}");
                                        break;
                                }
                            }
                        }
                    }
                }

                f.Call(_output);
            });
        }
    }
}
