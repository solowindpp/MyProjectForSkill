using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("改变Element属性")]
    [Category("QUnity/Skill/Actions")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class ChangeAttributeNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [SerializeField] [Name("属性类型")]
        private AttributesType _attrType;

        [RequiredField] private ValueInput<int> _value;
        [RequiredField] private ValueInput<Entity> _entity;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _value = AddValueInput<int>("Value");
            _entity = AddValueInput<Entity>("Target");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (ECSHelper.Instance.NumericStash.Has(entity))
                {
                    int v = this._value.value;
                    if (v != 0)
                    {
                        if (_attrType == AttributesType.HpAdd)
                        {
                            entity.AddHp(v);
                        }
                        else if ((int)_attrType / 10 == (int)AttributesType.MaxHp)
                        {
                            entity.AddMaxHp(v);
                        }
                        else if (_attrType == AttributesType.ManaAdd)
                        {
                            entity.AddMana(v);
                        }
                        else if ((int)_attrType / 10 == (int)AttributesType.ManaMax)
                        {
                            entity.AddMaxMana(v);
                        }
                        else if (_attrType == AttributesType.HealthVialCurrentNumAdd)
                        {
                            entity.AddHealthVial(v);
                        }
                        else if ((int)_attrType / 10 == (int)AttributesType.HealthVialMaxNum)
                        {
                            entity.AddMaxHealthVial(v);
                        }
                        else if ((int)_attrType / 10 == (int)AttributesType.Shield)
                        {
                            entity.AddShield(v);
                        }
                        else
                        {
                            entity.AddPropertie(_attrType, v);
                        }
                    }
                }

                f.Call(_output);
            });
        }
    }
}
