using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.Flows;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    /// <summary>
    /// 攻击方式
    /// </summary>
    public enum AttackMethod
    {
        /// <summary>
        /// 近战攻击
        /// </summary>
        MeleeAttack,

        /// <summary>
        /// 远程攻击
        /// </summary>
        RangedAttack,
    }


    [Name("造成伤害")]
    [Category("QUnity/Skill/Actions")]
    [Description("攻击节点")]
    [Color(FlowNodeColors.ActionColor)]
    [HasRefreshButton]
    public class AttackNode : FlowControlNode
    {
        [ExposeField, DelayedField, SerializeField, GatherPortsCallback][Name("延迟伤害")]
        private bool _isDelay = false;

        [ExposeField] [SerializeField][Name("是否展示Hud")]
        private bool _showHud = true;

        [ExposeField] [SerializeField] [Name("是否可以暴击")]
        private bool _canCrit = true;

        [ExposeField] [SerializeField] [Name("只使用传入的BaseAtk")]
        private bool _onlyUseBaseAtk = false;

        [ExposeField] [SerializeField] [Name("当前攻击方式")]
        private AttackMethod _attackMethod = AttackMethod.MeleeAttack;

        private ValueInput<float> _delayTime;
        [RequiredField] private ValueInput<Entity> _fire;
        [RequiredField] private ValueInput<Entity> _target;
        [RequiredField] private ValueInput<HurtType> _attackType;

        [RequiredField] private ValueInput<int> _baseAtk; //基础攻击
        [RequiredField] private ValueInput<float> _critAddition; //暴击率加成
        [RequiredField] private ValueInput<float> _critDamageAddition; //暴击伤害加成
        [RequiredField] private ValueInput<float> _dizzinessAddition; //眩晕加成


        private int _resultHurt = 0;
        private bool _resultCrit = false;
        private bool _resultDie = false;
        private bool _resultSlay = false;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _fire = AddValueInput<Entity>("Fire Entity");
            _target = AddValueInput<Entity>("Target Entity");
            _attackType = AddValueInput<HurtType>("Attack Type");
            _baseAtk = AddValueInput<int>("BaseAtk");
            _critAddition = AddValueInput<float>("CritF");
            _critDamageAddition = AddValueInput<float>("CritDamageF");
            _dizzinessAddition = AddValueInput<float>("DizzinessF");
            if (this._isDelay)
            {
                _delayTime = AddValueInput<float>("DelayTime");
            }
            else
            {
                AddValueOutput("Hurt", () => _resultHurt);
                AddValueOutput("IsCrit", () => _resultCrit);
                AddValueOutput("IsDie", () => _resultDie);
                AddValueOutput("IsSlay", () => _resultSlay);
            }


            _output = AddFlowOutput("Out");


            AddFlowInput("In", (f) =>
            {
                var fire = _fire.value;
                var target = this._target.value;
                this._resultHurt = 0;
                this._resultCrit = this._resultDie = this._resultSlay = false;
                if (target.IsAlive())
                {
                    int skillType = -1;
                    if (this.graphAgent is ISkillInfo skillInfo)
                    {
                        skillType = (int)skillInfo.Info.SkillType;
                    }

                    var data = new AttackData()
                    {
                        Fire = fire,
                        Target = target,
                        AttackMethod = _attackMethod,
                        HurtType = _attackType.value,
                        AtkAddition = _baseAtk.value,
                        CritAddition = _critAddition.value,
                        CritDamageAddition = _critDamageAddition.value,
                        DizzinessAddition = _dizzinessAddition.value,
                        OnlyUseBaseAtk = this._onlyUseBaseAtk,
                        CanCrit = this._canCrit,
                        IsDie = false,
                        IsCrit = false,
                        SkillType = skillType
                    };

                    if (this._isDelay && this._delayTime.value > 0)
                    {
                        BattleGlobal.Instance.AttackDelay(data, this._delayTime.value);
                    }
                    else
                    {
                        this._resultHurt = BattleGlobal.Instance.Attack(ref data);
                        this._resultCrit = data.IsCrit;
                        this._resultDie = data.IsDie;
                    }
                }

                f.Call(_output);
            });
        }
    }
}
