using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{

    /// <summary>
    /// 格挡类型
    /// </summary>
    public enum BlockType
    {
        /// <summary>
        /// 格挡所有伤害
        /// </summary>
        FullAttack,
        /// <summary>
        /// 格挡近战攻击
        /// </summary>
        MeleeAttack,
        /// <summary>
        /// 格挡远程攻击
        /// </summary>
        RangedAttack,
        /// <summary>
        /// 角度格挡
        /// </summary>
        Angle,
    }


    [Name("添加格挡")]
    [Category("QUnity/Skill/Actions")]
    [Description("添加格挡")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class AddBlockNode : FlowControlNode
    {

        [SerializeField][Name("格挡类型")][ExposeField][GatherPortsCallback][DelayedField] private BlockType _blockType = BlockType.FullAttack;
        [RequiredField] private ValueInput<Entity> _entity;

        private ValueInput<float> _angle;

        private Flow _flow;
        private Entity _fireEntity;
        private FlowOutput _output;
        private FlowOutput _outputBlock;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");

            if (_blockType == BlockType.Angle)
            {
                this._angle = AddValueInput<float>("Angle");
            }

            AddValueOutput("FireEntity", () => this._fireEntity);
            _output = AddFlowOutput("Out");
            _outputBlock = AddFlowOutput("Block");

            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                if (entity.IsAlive())
                {
                    this._flow = f;
                    switch (this._blockType)
                    {
                        case BlockType.FullAttack:
                            if (!ECSHelper.Instance.BlockFullAttackStash.Has(entity))
                            {
                                ECSHelper.Instance.BlockFullAttackStash.Add(entity);
                            }
                            ref var ftComp = ref ECSHelper.Instance.BlockFullAttackStash.Get(entity);
                            ftComp.BlockEvent += this.Dispatch;
                            ftComp.Count++;
                            break;
                        case BlockType.Angle:
                            if (!ECSHelper.Instance.BlockAngleStash.Has(entity))
                            {
                                ECSHelper.Instance.BlockAngleStash.Add(entity);
                            }
                            ref var aComp = ref ECSHelper.Instance.BlockAngleStash.Get(entity);
                            aComp.BlockEvent += this.Dispatch;
                            aComp.Count++;
                            break;
                        case BlockType.MeleeAttack:
                            if (!ECSHelper.Instance.BlockMeleeAttackStash.Has(entity))
                            {
                                ECSHelper.Instance.BlockMeleeAttackStash.Add(entity);
                            }
                            ref var maComp = ref ECSHelper.Instance.BlockMeleeAttackStash.Get(entity);
                            maComp.BlockEvent += this.Dispatch;
                            maComp.Count++;
                            break;
                        case BlockType.RangedAttack:
                            if (!ECSHelper.Instance.BlockRangedAttackStash.Has(entity))
                            {
                                ECSHelper.Instance.BlockRangedAttackStash.Add(entity);
                            }
                            ref var braComp = ref ECSHelper.Instance.BlockRangedAttackStash.Get(entity);
                            braComp.BlockEvent += this.Dispatch;
                            braComp.Count++;
                            break;
                    }
                }
                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                this.RemoveBlock();
            });
        }

        private void Dispatch(Entity fireEntity)
        {
            this._fireEntity = fireEntity;
           this._flow.Call(this._outputBlock);
        }

        public override void OnGraphDissable()
        {
            this.RemoveBlock();
        }

        private void RemoveBlock()
        {
            var entity = _entity.value;
            if (entity.IsAlive())
            {
                switch (this._blockType)
                {
                    case BlockType.FullAttack:
                        if (ECSHelper.Instance.BlockFullAttackStash.Has(entity))
                        {
                            ref var faComp = ref ECSHelper.Instance.BlockFullAttackStash.Get(entity);
                            faComp.Count--;
                            faComp.BlockEvent -= this.Dispatch;
                            if (faComp.Count <= 0)
                            {
                                ECSHelper.Instance.BlockFullAttackStash.Remove(entity);
                            }
                        }
                        break;
                    case BlockType.Angle:
                        if (ECSHelper.Instance.BlockAngleStash.Has(entity))
                        {
                            ref var aComp = ref ECSHelper.Instance.BlockAngleStash.Get(entity);
                            aComp.Count--;
                            aComp.BlockEvent -= this.Dispatch;
                            if (aComp.Count <= 0)
                            {
                                ECSHelper.Instance.BlockAngleStash.Remove(entity);
                            }
                        }
                        break;
                    case BlockType.MeleeAttack:
                        if (ECSHelper.Instance.BlockMeleeAttackStash.Has(entity))
                        {
                            ref var maComp = ref ECSHelper.Instance.BlockMeleeAttackStash.Get(entity);
                            maComp.Count--;
                            maComp.BlockEvent -= this.Dispatch;
                            if (maComp.Count <= 0)
                            {
                                ECSHelper.Instance.BlockMeleeAttackStash.Remove(entity);
                            }
                        }
                        break;
                    case BlockType.RangedAttack:
                        if (ECSHelper.Instance.BlockRangedAttackStash.Has(entity))
                        {
                            ref var raComp = ref ECSHelper.Instance.BlockRangedAttackStash.Get(entity);
                            raComp.Count--;
                            raComp.BlockEvent -= this.Dispatch;
                            if (raComp.Count <= 0)
                            {
                                ECSHelper.Instance.BlockRangedAttackStash.Remove(entity);
                            }
                        }
                        break;
                }
            }
        }
    }
}
