using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取角色属性")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取Entity 属性")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetAttributeNode : FlowControlNode
    {
        [SerializeField, RequiredField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("属性类型")]
        private AttributesType _attrType;

        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueOutput<int> _value;
        [RequiredField] private ValueOutput<float> _valueFloat;

        private FlowOutput _output;
        private int _resultValue = 0;
        private float _resultValueFloat = 0f;

        protected override void RegisterPorts()
        {
            switch (this._attrType)
            {
                case AttributesType.AngularVelocityF:
                case AttributesType.GlobalAtkF:
                case AttributesType.NormalAtkF:
                case AttributesType.RootlessAtkF:
                case AttributesType.RootsAtkF:
                case AttributesType.GlobalRootlessAtkF:
                case AttributesType.GlobalRootsAtkF:
                case AttributesType.MoveF:
                case AttributesType.AccF:
                case AttributesType.CritF:
                case AttributesType.CritDamageF:
                case AttributesType.AtkSpeedF:
                case AttributesType.SkillCdF:
                case AttributesType.VertigoReduceF:
                case AttributesType.ReducedDamageF:
                case AttributesType.EvaF:
                case AttributesType.CritDefF:
                case AttributesType.VertigoIncreaseF:
                case AttributesType.VertigoDefF:
                case AttributesType.BeControlDefF:
                case AttributesType.ManaIncreaseF:
                case AttributesType.ExpUpF:
                case AttributesType.CoinUpF:
                case AttributesType.HVRTotalPercentF:
                case AttributesType.HVRTotalSpeedF:
                    _valueFloat = AddValueOutput("ValueFloat", () => _resultValueFloat);
                    break;
                default:
                    _value = AddValueOutput("Value", () => _resultValue);
                    break;
            }

            _entity = AddValueInput<Entity>("Element");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                this._resultValue = 0;
                this._resultValueFloat = 0f;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.NumericStash.Has(entity))
                    {
                        switch (this._attrType)
                        {
                            case AttributesType.AngularVelocityF:
                            case AttributesType.GlobalAtkF:
                            case AttributesType.NormalAtkF:
                            case AttributesType.RootlessAtkF:
                            case AttributesType.RootsAtkF:
                            case AttributesType.GlobalRootlessAtkF:
                            case AttributesType.GlobalRootsAtkF:
                            case AttributesType.MoveF:
                            case AttributesType.AccF:
                            case AttributesType.CritF:
                            case AttributesType.CritDamageF:
                            case AttributesType.AtkSpeedF:
                            case AttributesType.SkillCdF:
                            case AttributesType.VertigoReduceF:
                            case AttributesType.ReducedDamageF:
                            case AttributesType.EvaF:
                            case AttributesType.CritDefF:
                            case AttributesType.VertigoIncreaseF:
                            case AttributesType.VertigoDefF:
                            case AttributesType.BeControlDefF:
                            case AttributesType.ManaIncreaseF:
                            case AttributesType.ExpUpF:
                            case AttributesType.CoinUpF:
                                this._resultValueFloat = entity.GetFloatProperty(this._attrType);
                                break;
                            default:
                                this._resultValue = entity.GetIntProperty(this._attrType);
                                break;
                        }
                    }
                }

                f.Call(_output);
            });
        }
    }
}
