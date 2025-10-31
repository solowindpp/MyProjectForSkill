using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    public enum SpecialTagType
    {
        BigSkillConsumeMoney,
        /// <summary>
        /// 被刺必定暴击
        /// </summary>
        BackCrit,
        /// <summary>
        /// 屏障具有格挡效果
        /// </summary>
        BarrierHasBlock,
        /// <summary>
        /// 霸体
        /// </summary>
        CannotControl,
    }

    [Name("添加特殊标签")]
    [Category("QUnity/Skill/Actions")]
    [Description("添加特殊标签")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class AddSpecialTagNode : FlowControlNode
    {
        [ExposeField, DelayedField, SerializeField, GatherPortsCallback]
        [Name("标签类型")]
        private SpecialTagType _type = SpecialTagType.BigSkillConsumeMoney;

        [RequiredField] private ValueInput<Entity> _entity;

        private Entity _fireEntity;

        private Flow _flow;
        private FlowOutput _output;
        private FlowOutput _outputBlock;


        protected override void RegisterPorts()
        {
            _output = AddFlowOutput("Out");
            _entity = AddValueInput<Entity>("TargetEntity");

            if (this._type == SpecialTagType.BarrierHasBlock)
            {
                AddValueOutput("FireEntity", () => this._fireEntity);
                _outputBlock = AddFlowOutput("Block");
            }

            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                if (entity.IsAlive())
                {
                    this._flow = f;
                    switch (this._type)
                    {
                        case SpecialTagType.BigSkillConsumeMoney:
                            if (!ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Has(entity))
                            {
                                ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Add(entity);
                            }
                            ref var bigSkillConsumeMoneyTagComp = ref ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Get(entity);
                            bigSkillConsumeMoneyTagComp.Count++;
                            break;
                        case SpecialTagType.BackCrit:
                            if (!ECSHelper.Instance.BackTargetCritStash.Has(entity))
                            {
                                ECSHelper.Instance.BackTargetCritStash.Add(entity);
                            }
                            ref var backTargetCritComp = ref ECSHelper.Instance.BackTargetCritStash.Get(entity);
                            backTargetCritComp.Count++;
                            break;
                        case SpecialTagType.BarrierHasBlock:
                            if (!ECSHelper.Instance.BarrierHasBlockTagStash.Has(entity))
                            {
                                ECSHelper.Instance.BarrierHasBlockTagStash.Add(entity);
                            }
                            ref var barrierHasBlockTagComp = ref ECSHelper.Instance.BarrierHasBlockTagStash.Get(entity);
                            barrierHasBlockTagComp.BlockEvent += this.Dispatch;
                            barrierHasBlockTagComp.Count++;
                            break;
                        case SpecialTagType.CannotControl:
                            if (!ECSHelper.Instance.CannotControlTagStash.Has(entity))
                            {
                                ECSHelper.Instance.CannotControlTagStash.Add(entity);
                            }
                            ref var cannotControlTagComp = ref ECSHelper.Instance.CannotControlTagStash.Get(entity);
                            cannotControlTagComp.Count++;
                            break;
                    }
                }
                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                this.RemoveTag();
            });
        }
        private void Dispatch(Entity fireEntity)
        {
            this._fireEntity = fireEntity;
            this._flow.Call(this._outputBlock);
        }
        private void RemoveTag()
        {
            var entity = _entity.value;
            if (entity.IsAlive())
            {
                switch (this._type)
                {
                    case SpecialTagType.BigSkillConsumeMoney:
                        if (ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Has(entity))
                        {
                            ref var bigSkillConsumeMoneyTagComp = ref ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Get(entity);
                            bigSkillConsumeMoneyTagComp.Count--;
                            if (bigSkillConsumeMoneyTagComp.Count <= 0)
                            {
                                ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Remove(entity);
                            }
                        }
                        break;
                    case SpecialTagType.BackCrit:
                        if (ECSHelper.Instance.BackTargetCritStash.Has(entity))
                        {
                            ref var backTargetCritComp = ref ECSHelper.Instance.BackTargetCritStash.Get(entity);
                            backTargetCritComp.Count--;
                            if (backTargetCritComp.Count <= 0)
                            {
                                ECSHelper.Instance.BackTargetCritStash.Remove(entity);
                            }
                        }
                        break;
                    case SpecialTagType.BarrierHasBlock:
                        if (ECSHelper.Instance.BarrierHasBlockTagStash.Has(entity))
                        {
                            ref var barrierHasBlockTagComp = ref ECSHelper.Instance.BarrierHasBlockTagStash.Get(entity);
                            barrierHasBlockTagComp.Count--;
                            barrierHasBlockTagComp.BlockEvent -= this.Dispatch;
                            if (barrierHasBlockTagComp.Count <= 0)
                            {
                                ECSHelper.Instance.BarrierHasBlockTagStash.Remove(entity);
                            }
                        }
                        break;
                    case SpecialTagType.CannotControl:
                        if (ECSHelper.Instance.CannotControlTagStash.Has(entity))
                        {
                            ref var cannotControlTagComp = ref ECSHelper.Instance.CannotControlTagStash.Get(entity);
                            cannotControlTagComp.Count--;
                            if (cannotControlTagComp.Count <= 0)
                            {
                                ECSHelper.Instance.CannotControlTagStash.Remove(entity);
                            }
                        }
                        break;
                }
            }
        }

        public override void OnGraphDissable()
        {
            this.RemoveTag();
        }
    }
}
