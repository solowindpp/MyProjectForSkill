using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [System.Serializable]
    public enum SpecialAttributeType
    {
        ComboCount,
        WeaponComboIndex
    }

    [Name("获取玩家特殊属性")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取玩家特殊属性")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPlayerSpecialAttributeNode : FlowControlNode
    {
        [SerializeField, RequiredField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("属性类型")]
        private SpecialAttributeType _attrType;

        [RequiredField] private ValueInput<Entity> _entity;

        private int _resultValueInt;
        private int _maxComboCount;
        private bool _resultValueBool;

        private FlowOutput _output;


        protected override void RegisterPorts()
        {
            switch (_attrType)
            {
                case SpecialAttributeType.WeaponComboIndex:
                    AddValueOutput<int>("当前连招Index", () => _resultValueInt);
                    AddValueOutput<bool>("是否是最终攻击", () => _resultValueBool);
                    break;
                case SpecialAttributeType.ComboCount:
                    AddValueOutput<int>("当前连击数", () => _resultValueInt);
                    AddValueOutput<int>("最大连击数", () => _maxComboCount);
                    break;
            }

            _entity = AddValueInput<Entity>("获取对象");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    switch (_attrType)
                    {
                        case SpecialAttributeType.ComboCount:
                            if (ECSHelper.Instance.PlayerComboStash.Has(entity))
                            {
                                var comboCountComponent = ECSHelper.Instance.PlayerComboStash.Get(entity);
                                _resultValueInt = comboCountComponent.ComboCount;
                                _maxComboCount = comboCountComponent.MaxComboCount;
                            }
                            break;
                        case SpecialAttributeType.WeaponComboIndex:
                            if (ECSHelper.Instance.WeaponComboIndexStash.Has(entity))
                            {
                                var weaponComboIndexComp = ECSHelper.Instance.WeaponComboIndexStash.Get(entity);
                                _resultValueInt = weaponComboIndexComp.ComboIndex;
                                _resultValueBool = weaponComboIndexComp.IsLastCombo;
                            }
                            break;
                    }
                }
                f.Call(_output);
            });
        }
    }
}
