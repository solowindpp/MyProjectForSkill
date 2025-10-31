using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using System;
using UnityEngine;

namespace NXII.Battle
{
    [Name("监听Entity事件")]
    [Category("QUnity/Skill/Event")]
    [Description("监听Entity事件")]
    public class ListenEventNode : FlowControlNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("事件类型")]
        private EntityEventType _eventType = EntityEventType.Fire;

        [RequiredField] private ValueInput<Entity> _entity;


        #region ChangeWeapon

        private int _oldWeaponId;
        private int _newWeaponId;

        #endregion

        #region Fire

        private ValueInput<AttackType> _attackType;

        #endregion


        #region NumericEvent

        private AttributesType _attributeType;

        #endregion

        #region SoulEquip

        private int _soulEquipId;
        private SoulEquipMainAttrType _semAttrType;
        private int _soulEquipQuality;

        #endregion

        #region AttackHurt

        private Entity _fireEntity;
        private Entity _targetEntity;
        private int _damage;
        private bool _isCrit;
        private bool _targetIsDie;
        private bool _isBehead;

        #endregion

        #region WeaponDisassemble

        private int _weaponId;
        private int _quality;
        private int _disassembleType;

        #endregion

        #region SillCd

        private int _skillId;
        private int _skillType;

        #endregion

        #region MoneyChanged

        private int _moneyType;
        private int _oldMoneyValue;
        private int _newMoneyValue;

        #endregion


        private FlowOutput _sussessOutput;
        private FlowOutput _faildOutput;
        private FlowOutput _dispatchOutput;
        private Flow _flow;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _sussessOutput = AddFlowOutput("Success");
            _dispatchOutput = AddFlowOutput("Dispatch");
            _faildOutput = AddFlowOutput("Faild");


            switch (_eventType)
            {
                case EntityEventType.Fire:
                    this._attackType = AddValueInput<AttackType>("Attack Type");
                    break;
                case EntityEventType.AttackHurt:
                    AddValueOutput("FireEntity", () => _fireEntity);
                    AddValueOutput("TargetEntity", () => _targetEntity);
                    AddValueOutput("Damage", () => _damage);
                    AddValueOutput("IsCrit", () => _isCrit);
                    AddValueOutput("TargetIsDie", () => _targetIsDie);
                    AddValueOutput("IsBehead", () => _isBehead);
                    AddValueOutput("SkillType", () => _skillType);
                    break;
                case EntityEventType.ChangeWeapon:
                    AddValueOutput("OldWeaponId", () => _oldWeaponId);
                    AddValueOutput("NewWeaponId", () => _newWeaponId);
                    break;
                case EntityEventType.NumericChange:
                    break;
                case EntityEventType.LoadSoulEquip:
                    AddValueOutput("SoulEquipId", () => _soulEquipId);
                    AddValueOutput("SoulEquipMainAttrType", () => _semAttrType);
                    AddValueOutput("SoulEquipQuality", () => _soulEquipQuality);
                    break;
                case EntityEventType.UnloadSoulEquip:
                    AddValueOutput("SoulEquipId", () => _soulEquipId);
                    break;
                case EntityEventType.BeHit:
                    AddValueOutput("FireEntity", () => _fireEntity);
                    AddValueOutput("Damage", () => _damage);
                    break;
                case EntityEventType.Disassemble:
                    AddValueOutput("Type", () => this._disassembleType);
                    AddValueOutput("Id", () => this._weaponId);
                    AddValueOutput("Quality", () => this._quality);
                    break;
                case EntityEventType.SkillInCd:
                case EntityEventType.SkillExitCd:
                    AddValueOutput("SkillId", () => this._skillId);
                    AddValueOutput("SkillType", () => this._skillType);
                    break;
                case EntityEventType.MoneyChanged:
                    AddValueOutput("Type", () => this._moneyType);
                    AddValueOutput("OldValue", () => this._oldMoneyValue);
                    AddValueOutput("NewValue", () => this._newMoneyValue);
                    break;
                case EntityEventType.BlockEvent:
                    AddValueOutput("FireEntity", () => _fireEntity);
                    break;
            }

            AddFlowInput("In", (f) =>
            {
                if (!this._entity.value.IsAlive())
                {
                    f.Call(_faildOutput);
                    return;
                }

                ref var eventComp = ref ECSHelper.Instance.EventStash.Get(this._entity.value);

                switch (_eventType)
                {
                    case EntityEventType.Fire:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.FireEvent>(this.OnFireHandler);
                        break;
                    case EntityEventType.AttackHurt:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.AttackHurtEvent>(
                            this.OnAttackHurtHandler);
                        break;
                    case EntityEventType.ChangeWeapon:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.ChangeWaaponEvent>(
                            this.OnChangeWeaponHandler);
                        break;
                    case EntityEventType.NumericChange:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.NumericChangeEvent>(
                            this.OnNumericChangeHandler);
                        break;
                    case EntityEventType.LoadSoulEquip:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.LoadSoulEquipEvent>(
                            this.OnLoadSoulEquipHandler);
                        break;
                    case EntityEventType.UnloadSoulEquip:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.UnloadSoulEquipEvent>(
                            this.OnUnloadSoulEquipHandler);
                        break;
                    case EntityEventType.BeHit:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.BeHitEvent>(
                            this.OnBeHit);
                        break;
                    case EntityEventType.EnterBigSkill:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.EnterBigSkillStateEvent>(
                            this.OnEnterBigSkillState);
                        break;
                    case EntityEventType.ExitBigSkill:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.ExitBigSkillStateEvent>(
                            this.OnExitBigSkillState);
                        break;
                    case EntityEventType.BarrierAdd:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.BarrierAddEvent>(
                            this.OnBarrierAdd);
                        break;
                    case EntityEventType.BarrierRemove:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.BarrierRemoveEvent>(
                            this.OnBarrierRemove);
                        break;
                    case EntityEventType.BlockEvent:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.BlockEvent>(
                            this.OnBlock);
                        break;
                    case EntityEventType.Disassemble:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.DisassembleEvent>(
                            this.OnDisassemble);
                        break;
                    case EntityEventType.SkillInCd:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.SkillInCdEvent>(
                            this.OnSkillInCd);
                        break;
                    case EntityEventType.SkillExitCd:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.SkillExitCdEvent>(
                            this.OnSkillExitCd);
                        break;
                    case EntityEventType.MoneyChanged:
                        eventComp.dispatcher.Subscribe<EntityEventMessageDefine.MoneyChangeEvent>(
                            this.OnMoneyChanged);
                        break;
                }

                this._flow = f;
                f.Call(this._sussessOutput);
            });

            AddFlowInput("Break", (f) => { this.RemoveListener(); });
        }

        private void RemoveListener()
        {
            var entity = this._entity.value;
            if (!entity.IsAlive())
            {
                return;
            }
            if(!ECSHelper.Instance.EventStash.Has(entity))return;

            ref var eventComp = ref ECSHelper.Instance.EventStash.Get(this._entity.value);
            switch (_eventType)
            {
                case EntityEventType.Fire:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.FireEvent>(this.OnFireHandler);
                    break;
                case EntityEventType.AttackHurt:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.AttackHurtEvent>(
                        this.OnAttackHurtHandler);
                    break;
                case EntityEventType.ChangeWeapon:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.ChangeWaaponEvent>(
                        this.OnChangeWeaponHandler);
                    break;
                case EntityEventType.NumericChange:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.NumericChangeEvent>(
                        this.OnNumericChangeHandler);
                    break;
                case EntityEventType.LoadSoulEquip:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.LoadSoulEquipEvent>(
                        this.OnLoadSoulEquipHandler);
                    break;
                case EntityEventType.UnloadSoulEquip:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.UnloadSoulEquipEvent>(
                        this.OnUnloadSoulEquipHandler);
                    break;
                case EntityEventType.BeHit:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.BeHitEvent>(this.OnBeHit);
                    break;
                case EntityEventType.EnterBigSkill:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.EnterBigSkillStateEvent>(
                        this.OnEnterBigSkillState);
                    break;
                case EntityEventType.ExitBigSkill:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.ExitBigSkillStateEvent>(
                        this.OnExitBigSkillState);
                    break;
                case EntityEventType.BarrierAdd:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.BarrierAddEvent>(
                        this.OnBarrierAdd);
                    break;
                case EntityEventType.BarrierRemove:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.BarrierRemoveEvent>(
                        this.OnBarrierRemove);
                    break;
                case EntityEventType.BlockEvent:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.BlockEvent>(this.OnBlock);
                    break;
                case EntityEventType.Disassemble:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.DisassembleEvent>(
                        this.OnDisassemble);
                    break;
                case EntityEventType.SkillInCd:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.SkillInCdEvent>(
                        this.OnSkillInCd);
                    break;
                case EntityEventType.SkillExitCd:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.SkillExitCdEvent>(
                        this.OnSkillExitCd);
                    break;
                case EntityEventType.MoneyChanged:
                    eventComp.dispatcher.Unsubscribe<EntityEventMessageDefine.MoneyChangeEvent>(
                        this.OnMoneyChanged);
                    break;
            }
        }


        public override void OnGraphDissable()
        {
            this.RemoveListener();
        }


        #region Handlers

        private void OnFireHandler(object sender, EventArgs e)
        {
            var fireEvent = e as EntityEventMessageDefine.FireEvent;
            if (fireEvent == null) return;

            var type = (int)fireEvent.AttackType;
            if ((int)this._attackType.value == type)
            {
                this._flow.Call(this._dispatchOutput);
            }
        }

        private void OnAttackHurtHandler(object sender, EventArgs e)
        {
            var attackHurtEvent = e as EntityEventMessageDefine.AttackHurtEvent;
            if (attackHurtEvent == null) return;
            this._fireEntity = attackHurtEvent.FireEntity;
            this._targetEntity = attackHurtEvent.TargetEntity;
            this._damage = attackHurtEvent.Damage;
            this._isCrit = attackHurtEvent.IsCrit;
            this._targetIsDie = attackHurtEvent.TargetIsDie;
            this._isBehead = attackHurtEvent.IsBehead;
            this._skillType = attackHurtEvent.SkillType;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnChangeWeaponHandler(object sender, EventArgs e)
        {
            var changeWeaponEvent = e as EntityEventMessageDefine.ChangeWaaponEvent;
            if (changeWeaponEvent == null) return;
            this._oldWeaponId = changeWeaponEvent.OldWeaponId;
            this._newWeaponId = changeWeaponEvent.NewWeaponId;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnNumericChangeHandler(object sender, EventArgs e)
        {
            var numericChangeEvent = e as EntityEventMessageDefine.NumericChangeEvent;
            if (numericChangeEvent == null) return;
            this._attributeType = numericChangeEvent.Type;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnLoadSoulEquipHandler(object sender, EventArgs e)
        {
            var loadSoulEquipEvent = e as EntityEventMessageDefine.LoadSoulEquipEvent;
            if (loadSoulEquipEvent == null) return;
            this._soulEquipId = loadSoulEquipEvent.Id;
            this._semAttrType = loadSoulEquipEvent.SemAttrType;
            this._soulEquipQuality = loadSoulEquipEvent.Quality;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnUnloadSoulEquipHandler(object sender, EventArgs e)
        {
            var unloadSoulEquipEvent = e as EntityEventMessageDefine.UnloadSoulEquipEvent;
            if (unloadSoulEquipEvent == null) return;
            this._soulEquipId = unloadSoulEquipEvent.Id;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnBeHit(object sender, EventArgs e)
        {
            var behit = e as EntityEventMessageDefine.BeHitEvent;
            if (behit == null) return;
            this._fireEntity = behit.FireEntity;
            this._damage = behit.Damage;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnEnterBigSkillState(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.EnterBigSkillStateEvent;
            if (a == null) return;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnExitBigSkillState(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.ExitBigSkillStateEvent;
            if (a == null) return;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnBarrierAdd(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.BarrierAddEvent;
            if (a == null) return;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnBarrierRemove(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.BarrierRemoveEvent;
            if (a == null) return;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnBlock(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.BlockEvent;
            if (a == null) return;
            this._fireEntity = a.FireEntity;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnDisassemble(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.DisassembleEvent;
            if (a == null) return;
            this._disassembleType = a.Type;
            this._weaponId = a.Id;
            this._quality = a.Quality;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnSkillInCd(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.SkillExitCdEvent;
            if (a == null) return;
            this._skillId = a.SkillId;
            this._skillType = (int)a.SkillType;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnSkillExitCd(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.SkillExitCdEvent;
            if (a == null) return;
            this._skillId = a.SkillId;
            this._skillType = (int)a.SkillType;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnMoneyChanged(object sender, EventArgs e)
        {
            var a = e as EntityEventMessageDefine.MoneyChangeEvent;
            if (a == null) return;
            this._moneyType = a.Type;
            this._oldMoneyValue = a.OldValue;
            this._newMoneyValue = a.NewValue;
            this._flow.Call(this._dispatchOutput);
        }
        #endregion
    }
}
