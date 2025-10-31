using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Helpers;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.Input;
using QkFramework.Systems.Input;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 玩家普通攻击状态
    /// </summary>
    public class PlayerNormalAttackState : PlayerBaseState
    {
        public override int StateType => EStates.NORMAL_ATTACK;
        private bool _isInRotation = false;

        private bool CheckComponents(IFsmElement element)
        {
            var entity = element.Entity;
            if (!ECSHelper.Instance.InputStash.Has(entity) || !ECSHelper.Instance.RotationStash.Has(entity))
            {
                // 如果没有组件，直接切换到待机状态
                element.Hsm.ChangeStateForce(EStates.IDLE);
                return false;
            }

            return true;
        }


        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var inputSystem = QUnity.That.Get<IInputSystem>();
            var entity = element.Entity;

            var inputComp = ECSHelper.Instance.InputStash.Get(entity);
            var axis = inputSystem.DeviceType == InputDeviceType.Gamepad
                ? inputComp.Controller.Axis
                : inputComp.Controller.MouseDir;

            ref var comboIndexComp = ref ECSHelper.Instance.WeaponComboIndexStash.AddOrGet(entity);
            comboIndexComp = default;

            this._isInRotation = true;
            if (axis != Vector2.zero)
            {
                ref var comp = ref ECSHelper.Instance.RotationStash.Get(entity);
                var quaternion =
                    BattleHelper.Instance.GetRotationFromCameraToDir(inputComp.Controller.CameraForward, axis);
                comp.rotation = quaternion;
            }

            this.Attack(element);
        }

        private void Attack(IFsmElement element)
        {
            var entity = element.Entity;
            ref var comboIndexComp = ref ECSHelper.Instance.WeaponComboIndexStash.Get(entity);
            ref var skillComponent = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            var finalAttackIndex = ECSHelper.Instance.WeaponFinalAttackStash.Get(entity);
            int attackCount = skillComponent.Controller.Normal.Count;
            if (attackCount == 0)
            {
                QUnity.Logger.LogError($"普攻技能数量为0，Entity: {entity}");
                this.ExitState(element);
                return;
            }

            var currSkill = skillComponent.Controller.Normal.GetSkill();

            int index = 0;
            if (skillComponent.Controller.Normal.Index >= attackCount - 1 ||
                Time.time - skillComponent.Controller.Normal.EndTime >
                currSkill.ComboTime)
            {
                index = 0;
            }
            else
            {
                index = skillComponent.Controller.Normal.Index + 1;
            }

            var skill = skillComponent.Controller.Normal.GetSkill(index);
            if (skill == null)
            {
                QUnity.Logger.LogError($" 普攻技能获取失败，Entity: {entity}");
                this.ExitState(element);
                return;
            }

            if (skill.FlowController == null)
            {
                QUnity.Logger.Log($" 普攻技能还未加载完毕，Skill: {skill.Asset}");
                this.ExitState(element);
                return;
            }

            skill.FlowController.OnStop = () =>
            {
                ref var attackComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
                attackComp.Controller.Normal.AttackEnd();
                //结束
                var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.FireEvent()
                {
                    AttackType = AttackType.NormalAttackEnd,
                });
                ref var inputComp = ref ECSHelper.Instance.InputStash.Get(entity);
                if (inputComp.Controller.HasInputBuff())
                {
                    inputComp.Controller.ExcuteInputBuff();
                }
                else
                {
                    element.Hsm.ChangeStateForce(EStates.NORMAL_ATTACK_END);
                }
            };

            if (skill.FlowController.Fire())
            {
                skillComponent.Controller.Normal.Index = index;
                comboIndexComp.ComboIndex = skillComponent.Controller.Normal.Index;
                comboIndexComp.IsLastCombo =
                    finalAttackIndex.WeaponFinalAttackIndexList.Contains(skillComponent.Controller.Normal.Index);
                var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                this._isInRotation = false;
                eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.FireEvent()
                {
                    AttackType = AttackType.NormalAttackStart,
                });
            }
            else
            {
                // 技能释放失败，直接切换到待机状态
                this.ExitState(element);
            }
        }

        public override void Update(IFsmElement element)
        {
            if (!element.Entity.IsAlive() || this._isInRotation) return;
            if (!CheckComponents(element)) return;
            var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(element.Entity);
            var skill = skillComp.Controller.Normal.GetSkill();
            if (skill == null) return;
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            if (!element.Entity.IsAlive() || this._isInRotation) return false;
            var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(element.Entity);
            var skill = skillComp.Controller.Normal.GetSkill();
            if (skill == null) return true;
            if (willChangeStateType == EStates.INSTANT_DOGE && skill.FlowController.CanBreak) return true;
            return false;
        }

        public override void Exit(IFsmElement element)
        {
            var entity = element.Entity;
            if (!entity.IsAlive()) return;
            var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(element.Entity);
            var skill = skillComp.Controller.Normal.GetSkill();
            if (skill != null && skill.FlowController.InterruptStop() && ECSHelper.Instance.EventStash.Has(entity))
            {
                var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.FireEvent()
                {
                    AttackType = AttackType.NormalAttackEnd,
                });
            }

            ECSHelper.Instance.WeaponComboIndexStash.Remove(entity);
        }
    }
}
