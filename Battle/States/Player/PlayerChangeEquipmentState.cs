using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Configs;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Utils;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using System.Collections.Generic;
using Animancer;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 装备切换状态
    /// </summary>
    public class PlayerChangeEquipmentState : PlayerBaseState
    {
        public override int StateType => EStates.CHANGE_EQUIPMENT;

        private Stash<ViewComponent> _viewComponentStash;
        private Stash<OldWeaponComponent> _oldWeaponStash;
        private Stash<WeaponComponent> _weaponStash;

        public IMDBSystem MDBSystem { get; set; }

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            this.MDBSystem = QUnity.That.Get<IMDBSystem>();
            var world = World.Default;
            ref var request = ref ECSHelper.Instance.AvatarCombineRequestStash.Add(entity);
            _viewComponentStash = world.GetStash<ViewComponent>();
            _oldWeaponStash = world.GetStash<OldWeaponComponent>();
            _weaponStash = world.GetStash<WeaponComponent>();
            request.Callback = OnComplete;
        }

        public override bool CanBreak(IFsmElement element, int willChangeStateType)
        {
            return false;
        }

        private void OnComplete(GameObject go, Entity entity)
        {
            if (!go)
            {
                QUnity.Logger.LogError($"合批角色失败，GameObject为null，Entity: {entity}");
                return;
            }

            var animator = go.GetComponent<Animator>();
            animator.enabled = false;

            var animancerComp = go.GetComponent<AnimancerComponent>();
            if (animancerComp != null)
            {
                if (!ECSHelper.Instance.AnimatorStash.Has(entity))
                {
                    ECSHelper.Instance.AnimatorStash.Add(entity);
                }
                ref var animatorComp = ref ECSHelper.Instance.AnimatorStash.Get(entity);
                animatorComp.controller = new(animancerComp, go);
            }
            else
            {
                QUnity.Logger.LogError($"角色骨骼上未添加 AnimancerComponent 组件，go={go.name}");
            }

            var viewComp = _viewComponentStash.Get(entity);
            go.transform.SetParent(viewComp.View.Transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.name = "Avatar";
            go.SetActive(true);
            ref var oldWeaponComp = ref this._oldWeaponStash.Get(entity);
            var weaponComp = this._weaponStash.Get(entity);
            if (oldWeaponComp.id != weaponComp.id)
            {
                oldWeaponComp.id = weaponComp.id;
                QUnity.Logger.Log($"武器切换: {oldWeaponComp.id} -> {weaponComp.id}");

                //填充普通技能
                var weaponConfig = this.MDBSystem.GetRow<Weapon>(weaponComp.id);
                Guard.RequireNotNull(weaponConfig);
                if (weaponConfig.Skillids.Length > 0)
                {
                    var skills = new SkillInfo[weaponConfig.Skillids.Length];
                    foreach (var skillid in weaponConfig.Skillids)
                    {
                        var skillConfig = this.MDBSystem.GetRow<SkillConfig>(skillid);
                        Guard.RequireNotNull(skillConfig);
                        skills[skillConfig.Index] = new SkillInfo()
                        {
                            Id = skillConfig.ID,
                            ComboTime = skillConfig.ComboTime,
                            Cd = skillConfig.Cd,
                            Asset = skillConfig.Asset,
                            State = SkillState.None,
                            SkillType = (SkillType)skillConfig.Type,
                        };
                    }

                    if (skills.Length > 0)
                    {
                        ref var playerSKillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
                        playerSKillComp.Controller.Normal.FreshDefault(skills);
                    }
                    else
                    {
                        QUnity.Logger.LogError($"武器 {weaponComp.id} 没有配置技能");
                    }

                    ref var weaponFinalAttack = ref ECSHelper.Instance.WeaponFinalAttackStash.AddOrGet(entity);
                    weaponFinalAttack.WeaponFinalAttackIndexList = new List<int>() { weaponConfig.Skillids.Length - 1 };
                }
            }

            var component = entity.GetComponent<HsmComponent>();
            component.hsm.ChangeStateForce(EStates.IDLE);
        }
    }
}
