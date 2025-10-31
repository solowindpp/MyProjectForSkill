using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.Skills.FlowNodes.Actions
{
    [Name("减少玩家技能当前CD")]
    [Category("QUnity/Skill/Actions")]
    [Description("减少玩家技能当前CD")]
    [Color(FlowNodeColors.ActionColor)]
    public class ReduceSkillCooldownNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private ValueInput<SkillType> _skillType;
        private ValueInput<float> _reduceValue;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _skillType = AddValueInput<SkillType>("SkillType");
            _reduceValue = AddValueInput<float>("Seconds(0 means instant)");
            this._output = AddFlowOutput("Out");
            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.PlayerSkillStash.Has(entity))
                {
                    ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
                    var skillType = this._skillType.value;
                    switch (skillType)
                    {
                        case SkillType.Special:
                            var skillInfo = skillComp.Controller.Special.GetSkill();
                            this.ReduceSkillCd(skillInfo,this._reduceValue.value);
                            break;
                        case SkillType.Dash:
                            skillInfo = skillComp.Controller.Dodge.GetSkill();
                            this.ReduceSkillCd(skillInfo,this._reduceValue.value);
                            break;
                    }
                }

                f.Call(_output);
            });
        }

        private void ReduceSkillCd(SkillInfo skillInfo,float reduceValue)
        {
            if (skillInfo.Cd > 0 && Time.time - skillInfo.EndTime < skillInfo.Cd)
            {
                //CD 中的技能才处理
                if (reduceValue == 0)
                {
                    skillInfo.EndTime = 0;
                }
                else
                {
                    skillInfo.EndTime -= reduceValue;
                }
            }
        }
    }
}
