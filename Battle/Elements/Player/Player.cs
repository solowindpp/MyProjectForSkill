using System;
using Mirror;
using NXII.Battle.Controls;
using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.Configs;
using NXII.UI.GM;
using NXII.Utils;
using QkFramework;
using QkFramework.Actions;
using QkFramework.Events;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.UI;
using QkFramework.Utils;
using Scellecs.Morpeh;
using System.Collections.Generic;
using NXII.Battle.RandomPool;
using UnityEngine;
using System.Linq;
using NXII.Battle.Scenes;
using NXII.Cmds;
using NXII.Helpers;
using QkFramework.Fsm;
using QkFramework.Systems.Cmd;

namespace NXII.Battle
{
    /// <summary>
    /// 玩家
    /// </summary>
    public partial class Player : AvatarNetworkElementMover
    {
        public override ElementType EType => ElementType.Player;
        [SerializeField] private CharacterController _characterController;
        public CharacterController CController => _characterController;

        [Inject] public ICmdSystem CmdSystem { get; set; }
        [Inject] public IMDBSystem MdbSystem { get; set; }

        // 无敌开关
        [SyncVar] public bool Super_Atk = false;

        /// <summary>
        /// 唯一Id
        /// </summary>
        [SyncVar] public string PlayerId;

        /// <summary>
        /// 昵称
        /// </summary>
        [SyncVar] public string Nickname;

        /// <summary>
        /// 玩家序号
        /// </summary>
        [SyncVar] public int PlayerIndex;


        private Rigidbody _rigidbody;
        protected override void InitStates()
        {
            this.Hsm.AddLayer(new SecondStateLayer(this));
            //Default Layer
            this.Hsm.AddState(new PlayerMoveState());
            this.Hsm.AddState(new PlayerNormalAttackState());
            this.Hsm.AddState(new PlayerNormalAttackEndState());
            this.Hsm.AddState(new PlayerInstantDodgeState());
            this.Hsm.AddState(new PlayerSpecialSkillState());
            this.Hsm.AddState(new PlayerChangeEquipmentState());
            this.Hsm.AddState(new BeHitState());
            this.Hsm.AddState(new PlayerDieState());
            this.Hsm.AddState(new PlayerRebornState());
            this.Hsm.AddState<SecondStateLayer>(new PlayerBeHitBackState());
            this.Hsm.AddState(new PLayerHealthVialState());
            this.Hsm.AddState(new PlayerDizzinessState());
            this.Hsm.AddState(new PlayerBigSkillState());
            this.Hsm.AddState(new PlayerMoveToVectorState());
        }

        protected override void InitComponents()
        {
            ECSHelper.Instance.PlayerTagStash.Add(this.Entity);

            ref var niComp = ref ECSHelper.Instance.NetworkIdentityStash.Add(this.Entity);
            niComp.networkIdentity = this.GetComponent<NetworkIdentity>();

            ref var idComp = ref ECSHelper.Instance.IdStash.Add(this.Entity);
            idComp.id = this.PlayerId;

            ref var eventComp = ref ECSHelper.Instance.EventStash.Add(this.Entity);
            eventComp.dispatcher = new EventDispatcher();

            ref var viewComponent = ref ECSHelper.Instance.ViewStash.Add(this.Entity);
            viewComponent.View = this;

            ref var pos = ref ECSHelper.Instance.PositionStash.Add(this.Entity);
            pos.position = this.transform.position;
            pos.SyncType = ECSGameObjectSyncType.GTE;

            ref var rot = ref ECSHelper.Instance.RotationStash.Add(this.Entity);
            rot.rotation = this.transform.rotation;

            ref var scaleComp = ref ECSHelper.Instance.ScaleStash.Add(this.Entity);
            scaleComp.scale = this.transform.localScale;

            var roomPlayer = BattleGlobal.Instance.GetRoomPlayer(this.PlayerId);
            var furnaceId = ECSHelper.Instance.FurnaceStash.Get(roomPlayer).furnaceID;
            ref var furnaceComp = ref ECSHelper.Instance.FurnaceStash.Add(this.Entity);
            furnaceComp.furnaceID = furnaceId;

            ref var hsmComp = ref ECSHelper.Instance.HsmStash.Add(this.Entity);
            hsmComp.hsm = this.Hsm;

            ref var ccComp = ref ECSHelper.Instance.CharacterControllerStash.Add(this.Entity);
            ccComp.cc = this.CController;

            ref var stateComp = ref ECSHelper.Instance.StateStash.Add(this.Entity);
            stateComp.state = EStates.None;

            ref var directorComp = ref ECSHelper.Instance.ActionDirectorStash.Add(this.Entity);
            directorComp.director = this.gameObject.GetComponent<ActionDirector>();

            ref var bodyRadiusComp = ref ECSHelper.Instance.BodyRadiusStash.Add(this.Entity);
            bodyRadiusComp.Radius = CController.radius;
            bodyRadiusComp.Height = CController.height;

            ref var weaponInstancesComp = ref ECSHelper.Instance.WeaponInstancesStash.Add(this.Entity);
            weaponInstancesComp.WeaponList = new List<GameObject>();

            #region 初始化Avatar

            var furnace = this.MdbSystem.GetRow<Furnace>(furnaceId);
            var defaultAvatar = this.MdbSystem.GetRow<NXII.Configs.Avatar>(furnace.AvatarID);
            var defaultWeaponConfig = this.MdbSystem.GetRow<Weapon>(defaultAvatar.Weapon);
            var defaultWeaponData =
                new WeaponData(defaultAvatar.Weapon, defaultWeaponConfig.SubAttrID.ToList(), this.PlayerId);

            ref var boneComponent = ref ECSHelper.Instance.BoneStash.Add(this.Entity);
            boneComponent.bone = defaultWeaponConfig.Bone;
            ref var weaponComponent = ref ECSHelper.Instance.WeaponStash.Add(this.Entity);
            weaponComponent.id = defaultAvatar.Weapon;
            weaponComponent.WeaponData = defaultWeaponData;
            ref var oldComponent = ref ECSHelper.Instance.OldWeaponStash.Add(this.Entity);
            oldComponent.id = -1;
            ref var bodyComponent = ref ECSHelper.Instance.BodyStash.Add(this.Entity);
            bodyComponent.id = this.MdbSystem.GetRow<FashionConfig>(defaultAvatar.Body).ModeId;
            ref var footComponent = ref ECSHelper.Instance.FootStash.Add(this.Entity);
            footComponent.id = this.MdbSystem.GetRow<FashionConfig>(defaultAvatar.Foot).ModeId;
            ref var handComponent = ref ECSHelper.Instance.HandStash.Add(this.Entity);
            handComponent.id = this.MdbSystem.GetRow<FashionConfig>(defaultAvatar.Hand).ModeId;
            ref var headComponent = ref ECSHelper.Instance.HeadStash.Add(this.Entity);
            headComponent.id = this.MdbSystem.GetRow<FashionConfig>(defaultAvatar.Head).ModeId;

            var component = ECSHelper.Instance.HsmStash.Get(this.Entity);
            component.hsm.ChangeStateForce(EStates.CHANGE_EQUIPMENT);

            #endregion

            //tag
            ref var tagComp = ref ECSHelper.Instance.TagStash.Add(this.Entity);
            tagComp.tag = this.gameObject.tag = this.isLocalPlayer ? Tags.Hero : Tags.Player;

            ref var numericComp = ref ECSHelper.Instance.NumericStash.Add(this.Entity);
            numericComp.numericDic = new();

            ref var buffComp = ref ECSHelper.Instance.BuffStash.Add(this.Entity);
            buffComp.Controller = new BuffController(this.netId, this.Entity);


            ECSHelper.Instance.ChapterInfoStash.Add(this.Entity);
            ECSHelper.Instance.AreaInfoStash.Add(this.Entity);

            ref var soulEquipComp = ref ECSHelper.Instance.SoulEquipStash.Add(this.Entity);
            soulEquipComp.SoulEquipments = new SoulEquipData[5];

            World world = World.Default;

            //槽位 Entity
            ref var slotComp = ref ECSHelper.Instance.SlotStash.Add(this.Entity);
            slotComp.Slots = new();
            var weaponEntity = world.CreateEntity();
            CreateSlotEntity(ref weaponEntity);
            slotComp.Slots.Add(SoulEquipMainAttrType.Weapon, weaponEntity);
            var specialEntity = world.CreateEntity();
            CreateSlotEntity(ref specialEntity);
            slotComp.Slots.Add(SoulEquipMainAttrType.Special, specialEntity);
            var passiveEntity = world.CreateEntity();
            CreateSlotEntity(ref passiveEntity);
            slotComp.Slots.Add(SoulEquipMainAttrType.BigSkill, passiveEntity);
            var dashEntity = world.CreateEntity();
            CreateSlotEntity(ref dashEntity);
            slotComp.Slots.Add(SoulEquipMainAttrType.Dash, dashEntity);

            ref var floatingCoefficientComp = ref ECSHelper.Instance.FloatingCoefficientStash.Add(this.Entity);
            floatingCoefficientComp.Coefficients = new Queue<float>(10);

            ECSHelper.Instance.SimplyGravityStash.Add(this.Entity);
            ECSHelper.Instance.HurtMultiplierStash.Add(this.Entity);

            ref var playerSkillComp = ref ECSHelper.Instance.PlayerSkillStash.Add(this.Entity);
            playerSkillComp.Controller = new PlayerSkillController(this.Entity);

            //Combo 组件
            ref var playerComboComp = ref ECSHelper.Instance.PlayerComboStash.Add(this.Entity);
            playerComboComp.ComboResetTime = MdbSystem.GetTable<SystemGlobal>().Rows.GetComboReseTime();
            playerComboComp.MaxComboCount = 0;
            playerComboComp.ComboCount = 0;
            playerComboComp.LastAttackTime = 0f;

            //Money组件
            ref var moneyComp = ref ECSHelper.Instance.MoneyStash.Add(this.Entity);
            moneyComp.MoneyNum = new();
            moneyComp.MoneyNum.Add(MoneyType.Reborn, 1);

            #region 熔炉技能

            //dodge skill
            var skillConfig = this.MdbSystem.GetRow<SkillConfig>(furnace.InstantDodgeSkill);
            playerSkillComp.Controller.Dodge.AddDefault(skillConfig.ToSkillInfo());

            //血瓶技能
            skillConfig = this.MdbSystem.GetRow<SkillConfig>(furnace.HealthVialSkill);
            playerSkillComp.Controller.HealthVial.AddDefault(skillConfig.ToSkillInfo());

            //special skill
            skillConfig = this.MdbSystem.GetRow<SkillConfig>(furnace.SpecialSkill);
            playerSkillComp.Controller.Special.AddDefault(skillConfig.ToSkillInfo());

            //大招
            skillConfig = this.MdbSystem.GetRow<SkillConfig>(furnace.BigSkill[0]);
            if (skillConfig != null)
            {
                var skillInfo = skillConfig.ToSkillInfo();
                playerSkillComp.Controller.Big.AddBig(skillInfo);
            }
            else
            {
                QUnity.Logger.LogError($"TransformSkill with ID {furnace.BigSkill} not found in Furnace {furnaceId}.");
            }

            //小技能
            skillConfig = this.MdbSystem.GetRow<SkillConfig>(furnace.SmallSkill);
            if (skillConfig != null)
            {
                var skillInfo = skillConfig.ToSkillInfo();
                playerSkillComp.Controller.Big.AddSmall(skillInfo);
            }
            else
            {
                QUnity.Logger.LogError($"SmallSKill with ID {furnace.SmallSkill} not found in Furnace {furnaceId}.");
            }

            foreach (var skill in furnace.Skillids)
            {
                if (skill == 0) continue;
                skillConfig = this.MdbSystem.GetRow<SkillConfig>(skill);
                Guard.RequireNotNull(skillConfig, $"SkillConfig with ID {skill} not found.");
                var skillInfo = skillConfig.ToSkillInfo();
                switch ((SkillType)skillConfig.Type)
                {
                    case SkillType.None:
                        playerSkillComp.Controller.Base.Add(skillInfo);
                        break;
                    case SkillType.Reborn:
                        ref var rebornSkillComp = ref ECSHelper.Instance.RebornSkillStash.Add(this.Entity);
                        rebornSkillComp.Skill = skillInfo;
                        break;
                    case SkillType.Weapon:
                        playerSkillComp.Controller.Big.AddWeapon(skillInfo, skillConfig.Index);
                        break;
                    case SkillType.Die:
                        ref var dieSkillComp = ref ECSHelper.Instance.DieSkillStash.Add(this.Entity);
                        dieSkillComp.Skill = skillInfo;
                        break;
                    default:
                        QUnity.Logger.LogError(
                            $"SkillType {skillConfig.Type} not supported for skill ID {skillConfig.ID}.");
                        break;
                }
            }

            ref var weaponHudInfoComp = ref ECSHelper.Instance.WeaponHudInfoStash.Add(this.Entity);
            weaponHudInfoComp.IsCompare = false;

            #endregion


            if (this.isLocalPlayer)
            {
                ECSHelper.Instance.LocalPlayerTagStash.Add(this.Entity);
                ECSHelper.Instance.InputStash.Add(this.Entity);
                ECSHelper.Instance.CameraStash.Add(this.Entity);

                //添加AudioListener
                if (!this.gameObject.GetComponent<AudioListener>())
                {
                    this.gameObject.AddComponent<AudioListener>();
                }
            }

            if (this.isServer)
            {
                ECSHelper.Instance.ServerTagStash.Add(this.Entity);
                //初始属性
                var furnaceConfig = MdbSystem.GetRow<Furnace>(furnaceId);
                Guard.RequireNotNull(furnaceConfig);
                var avatarConfig = MdbSystem.GetRow<Configs.Avatar>(furnaceConfig.AvatarID);
                Guard.RequireNotNull(avatarConfig);
                //添加熔炉属性+角色属性
                var properties = new List<string>();
                properties.AddRange(furnaceConfig.Properties);
                properties.AddRange(avatarConfig.Properties);
                this.Entity.InitProperties(properties.ToArray());

                //货币 只在服务器上初始化
                // this.Entity.AddMoney(MoneyType.Reborn, 9999);

                ref var killCountComp = ref ECSHelper.Instance.KillEnemyCountStash.Add(this.Entity);
                killCountComp.AreaKillAnyCount = 0;

                ref var recordComp = ref ECSHelper.Instance.PlayerRecordStash.Add(this.Entity);
                recordComp.DropEquipCount = new int[(int)Quality.Max];
                recordComp.DropWeaponCount = new int[(int)Quality.Max];
            }

            #region 脚步声
            ref var footstepComp = ref ECSHelper.Instance.FootstepStash.Add(this.Entity);
            footstepComp.StepTimer = -1;
            footstepComp.IsRunning = false;
            footstepComp.WalkStepInterval = 0.25f;
            footstepComp.RunStepInterval = 0.25f;
            footstepComp.CurrentSurfaceTag = ECS.Components.SurfaceTag.None;
            footstepComp.FootstepDatas = new()
            {
                new ECS.Components.SurfaceFootstepData()
                {
                    Tag = ECS.Components.SurfaceTag.Gravel,
                    WalkClips = new List<string>() { "Audio/Footstep/Player_Footstep_Gravel_01.wav", "Audio/Footstep/Player_Footstep_Gravel_02.wav", "Audio/Footstep/Player_Footstep_Gravel_03.wav", "Audio/Footstep/Player_Footstep_Gravel_04.wav" },
                    RunClips = new List<string>() { "Audio/Footstep/Player_Footstep_Gravel_01.wav", "Audio/Footstep/Player_Footstep_Gravel_02.wav", "Audio/Footstep/Player_Footstep_Gravel_03.wav", "Audio/Footstep/Player_Footstep_Gravel_04.wav" },
                    WalkVolume = 1f,
                    RunVolume = 1f,
                }
            };
            #endregion

            ref var randomPoolComp = ref ECSHelper.Instance.PlayerRandomPoolStash.Add(this.Entity);
            randomPoolComp.Control = new PlayerRandomPoolControl();
            randomPoolComp.Control.OnInit();

            ref var areaAwardComp = ref ECSHelper.Instance.PlayerAreaAwardStash.Add(this.Entity);
            areaAwardComp.Awards = new List<AwardInfo>();

            this._rigidbody = this.GetComponent<Rigidbody>();
        }

        private void CreateSlotEntity(ref Entity entity)
        {
            ref var numericComp = ref ECSHelper.Instance.NumericStash.Add(entity);
            numericComp.numericDic = new();
            entity.InitProperties(new Dictionary<int, int>()
            {
                { (int)AttributesType.GlobalAtkFBase, 0 },
                { (int)AttributesType.NormalAtkFBase, 0 },
                { (int)AttributesType.CritFBase, 0 },
                { (int)AttributesType.CritDamageFBase, 0 },
                { (int)AttributesType.SkillCdFBase, 0 },
                { (int)AttributesType.NormalAtkBase, 0 },
            });
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            // 服务器：加入战斗
            this.JoinBattleRequest();

            // 创建开始奖励
            Invoke(nameof(CreateStartAward), 3f);
        }

        public override void OnStartLocalPlayer()
        {
#if UNITY_EDITOR
            QUnity.That.Get<IUISystem>().Open<GMView>();
#endif
            QUnity.Logger.Log("OnStartLocalPlayer");
        }

        public override void OnStopLocalPlayer()
        {
            QUnity.Logger.Log("OnStopLocalPlayer");
        }

        public override void Move(Vector3 motion)
        {
            if (!CController || !CController.enabled) return;

            var positionBeforeMove = transform.position;
            this.CController?.Move(motion);

            if (ECSHelper.Instance.BeHitBackStash.Has(this.Entity)) return;
            if (Physics.SphereCast(new Ray(positionBeforeMove, motion.normalized), CController.radius, out var hitInfo, motion.magnitude, 1 << 10 | 1 << 7))
            {
                if (hitInfo.collider.gameObject.layer == 7) return;

                var actualMoveDir = (transform.position - positionBeforeMove).normalized;
                if (actualMoveDir.magnitude > 0.01f)
                {
                    var actualDistance = Vector3.Distance(transform.position, positionBeforeMove);
                    if (!BattleHelper.Instance.CheckMoveByDirection(this.Entity, positionBeforeMove, actualMoveDir, actualDistance, 1 << 7 | 1 << 13 | 1 << 10))
                    {
                        // cc内部缓存了一个坐标，所以只能通过重新move来恢复位置
                        this.CController?.Move(actualMoveDir * actualDistance * -1f);
                    }
                }
            }
        }

        public override void StopMove()
        {
            this.CController.Move(Vector3.zero);
        }

        public override void MoveToPoint(Vector3 point)
        {
        }

        public void MoveToPoint(Vector3 point, float moveTime, bool isRun)
        {
            var hsmComp = ECSHelper.Instance.HsmStash.Get(this.Entity);
            hsmComp.hsm.Blackboard.Set("targetPosition", point);
            hsmComp.hsm.Blackboard.Set("moveTime", moveTime);
            hsmComp.hsm.Blackboard.Set("isRun", isRun);
            this.Hsm.ChangeStateForce(EStates.PlayerMoveToState);
        }

        public void BeMoved(Vector3 deltaPosition)
        {
            this.transform.position += deltaPosition;
        }

        public void SetPlayerControl(bool enable)
        {
            QUnity.Logger.Log($"Player:{this.PlayerId} SetPlayerControl:{enable}");
            var data = new ChangePlayeInputLevelCommandData();
            data.InputLevel = enable ? PlayerInputLevel.AllEnable : PlayerInputLevel.Disable;

            QUnity.That.Get<ICmdSystem>().Excute<ChangePlayerInputLevelCommand, OneCommandData<ChangePlayeInputLevelCommandData>>(
                new OneCommandData<ChangePlayeInputLevelCommandData>(data));
        }

        public void SetCCActive(bool active)
        {
            this.CController.enabled = active;
            QUnity.Logger.Log($"Player:{this.PlayerId} SetCCActive:{active}");
        }
    }
}
