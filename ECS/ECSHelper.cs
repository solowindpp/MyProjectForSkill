// 此文件由ECSHelperGenerator自动生成，请勿手动修改
// 自动检索NXII程序集下所有继承IComponent接口的类型
// 如需修改生成逻辑，请编辑ECSHelperGenerator.cs

using NXII.Battle.ECS.Components;
using NXII.Battle.ECS.Components.QJSkill;
using NXII.ECS.Components;
using QkFramework.Fsm;
using QkFramework.Utils;
using Scellecs.Morpeh;

namespace NXII.Battle.ECS
{
    public partial class ECSHelper : SingletonClass<ECSHelper>
    {
        private Stash<ActionDirectorComponent> _actionDirectorStash;
        public Stash<ActionDirectorComponent> ActionDirectorStash => _actionDirectorStash ??= World.Default.GetStash<ActionDirectorComponent>();

        private Stash<AIComponent> _aIStash;
        public Stash<AIComponent> AIStash => _aIStash ??= World.Default.GetStash<AIComponent>();

        private Stash<AimAnimationComponent> _aimAnimationStash;
        public Stash<AimAnimationComponent> AimAnimationStash => _aimAnimationStash ??= World.Default.GetStash<AimAnimationComponent>();

        private Stash<AnimatorComponent> _animatorStash;
        public Stash<AnimatorComponent> AnimatorStash => _animatorStash ??= World.Default.GetStash<AnimatorComponent>();

        private Stash<AOIComponent> _aOIStash;
        public Stash<AOIComponent> AOIStash => _aOIStash ??= World.Default.GetStash<AOIComponent>();

        private Stash<AreaInfoComponent> _areaInfoStash;
        public Stash<AreaInfoComponent> AreaInfoStash => _areaInfoStash ??= World.Default.GetStash<AreaInfoComponent>();

        private Stash<AssetComponent> _assetStash;
        public Stash<AssetComponent> AssetStash => _assetStash ??= World.Default.GetStash<AssetComponent>();

        private Stash<AvatarCombineRequest> _avatarCombineRequestStash;
        public Stash<AvatarCombineRequest> AvatarCombineRequestStash => _avatarCombineRequestStash ??= World.Default.GetStash<AvatarCombineRequest>();

        private Stash<AvatarComponent> _avatarStash;
        public Stash<AvatarComponent> AvatarStash => _avatarStash ??= World.Default.GetStash<AvatarComponent>();

        private Stash<AvoidanceComponent> _avoidanceStash;
        public Stash<AvoidanceComponent> AvoidanceStash => _avoidanceStash ??= World.Default.GetStash<AvoidanceComponent>();

        private Stash<BackTargetCritComponent> _backTargetCritStash;
        public Stash<BackTargetCritComponent> BackTargetCritStash => _backTargetCritStash ??= World.Default.GetStash<BackTargetCritComponent>();

        private Stash<BarrierComponent> _barrierStash;
        public Stash<BarrierComponent> BarrierStash => _barrierStash ??= World.Default.GetStash<BarrierComponent>();

        private Stash<BarrierHasBlockTag> _barrierHasBlockTagStash;
        public Stash<BarrierHasBlockTag> BarrierHasBlockTagStash => _barrierHasBlockTagStash ??= World.Default.GetStash<BarrierHasBlockTag>();

        private Stash<BeHitBackComponent> _beHitBackStash;
        public Stash<BeHitBackComponent> BeHitBackStash => _beHitBackStash ??= World.Default.GetStash<BeHitBackComponent>();

        private Stash<BigSkillConsumeMoneyTag> _bigSkillConsumeMoneyTagStash;
        public Stash<BigSkillConsumeMoneyTag> BigSkillConsumeMoneyTagStash => _bigSkillConsumeMoneyTagStash ??= World.Default.GetStash<BigSkillConsumeMoneyTag>();

        private Stash<BlockAngleComponent> _blockAngleStash;
        public Stash<BlockAngleComponent> BlockAngleStash => _blockAngleStash ??= World.Default.GetStash<BlockAngleComponent>();

        private Stash<BlockFullAttackComponent> _blockFullAttackStash;
        public Stash<BlockFullAttackComponent> BlockFullAttackStash => _blockFullAttackStash ??= World.Default.GetStash<BlockFullAttackComponent>();

        private Stash<BlockMeleeAttackComponent> _blockMeleeAttackStash;
        public Stash<BlockMeleeAttackComponent> BlockMeleeAttackStash => _blockMeleeAttackStash ??= World.Default.GetStash<BlockMeleeAttackComponent>();

        private Stash<BlockRangedAttackComponent> _blockRangedAttackStash;
        public Stash<BlockRangedAttackComponent> BlockRangedAttackStash => _blockRangedAttackStash ??= World.Default.GetStash<BlockRangedAttackComponent>();

        private Stash<BodyComponent> _bodyStash;
        public Stash<BodyComponent> BodyStash => _bodyStash ??= World.Default.GetStash<BodyComponent>();

        private Stash<BodyRadiusComponent> _bodyRadiusStash;
        public Stash<BodyRadiusComponent> BodyRadiusStash => _bodyRadiusStash ??= World.Default.GetStash<BodyRadiusComponent>();

        private Stash<BoneComponent> _boneStash;
        public Stash<BoneComponent> BoneStash => _boneStash ??= World.Default.GetStash<BoneComponent>();

        private Stash<BornSkillComponent> _bornSkillStash;
        public Stash<BornSkillComponent> BornSkillStash => _bornSkillStash ??= World.Default.GetStash<BornSkillComponent>();

        private Stash<BornTag> _bornTagStash;
        public Stash<BornTag> BornTagStash => _bornTagStash ??= World.Default.GetStash<BornTag>();

        private Stash<BornTransformComponent> _bornTransformStash;
        public Stash<BornTransformComponent> BornTransformStash => _bornTransformStash ??= World.Default.GetStash<BornTransformComponent>();

        private Stash<BossTag> _bossTagStash;
        public Stash<BossTag> BossTagStash => _bossTagStash ??= World.Default.GetStash<BossTag>();

        private Stash<BrokenItemTag> _brokenItemTagStash;
        public Stash<BrokenItemTag> BrokenItemTagStash => _brokenItemTagStash ??= World.Default.GetStash<BrokenItemTag>();

        private Stash<BuffComponent> _buffStash;
        public Stash<BuffComponent> BuffStash => _buffStash ??= World.Default.GetStash<BuffComponent>();

        private Stash<BulletTag> _bulletTagStash;
        public Stash<BulletTag> BulletTagStash => _bulletTagStash ??= World.Default.GetStash<BulletTag>();

        private Stash<CameraComponent> _cameraStash;
        public Stash<CameraComponent> CameraStash => _cameraStash ??= World.Default.GetStash<CameraComponent>();

        private Stash<CannotControlTag> _cannotControlTagStash;
        public Stash<CannotControlTag> CannotControlTagStash => _cannotControlTagStash ??= World.Default.GetStash<CannotControlTag>();

        private Stash<ChapterInfoComponent> _chapterInfoStash;
        public Stash<ChapterInfoComponent> ChapterInfoStash => _chapterInfoStash ??= World.Default.GetStash<ChapterInfoComponent>();

        private Stash<CharacterControllerComponent> _characterControllerStash;
        public Stash<CharacterControllerComponent> CharacterControllerStash => _characterControllerStash ??= World.Default.GetStash<CharacterControllerComponent>();

        private Stash<ColliderComponent> _colliderStash;
        public Stash<ColliderComponent> ColliderStash => _colliderStash ??= World.Default.GetStash<ColliderComponent>();

        private Stash<CurSelectFurnaceComponent> _curSelectFurnaceStash;
        public Stash<CurSelectFurnaceComponent> CurSelectFurnaceStash => _curSelectFurnaceStash ??= World.Default.GetStash<CurSelectFurnaceComponent>();

        private Stash<DieSkillComponent> _dieSkillStash;
        public Stash<DieSkillComponent> DieSkillStash => _dieSkillStash ??= World.Default.GetStash<DieSkillComponent>();

        private Stash<DieTag> _dieTagStash;
        public Stash<DieTag> DieTagStash => _dieTagStash ??= World.Default.GetStash<DieTag>();

        private Stash<DistanceWithPlayerComponent> _distanceWithPlayerStash;
        public Stash<DistanceWithPlayerComponent> DistanceWithPlayerStash => _distanceWithPlayerStash ??= World.Default.GetStash<DistanceWithPlayerComponent>();

        private Stash<DizzinessComponent> _dizzinessStash;
        public Stash<DizzinessComponent> DizzinessStash => _dizzinessStash ??= World.Default.GetStash<DizzinessComponent>();

        private Stash<DropItemTag> _dropItemTagStash;
        public Stash<DropItemTag> DropItemTagStash => _dropItemTagStash ??= World.Default.GetStash<DropItemTag>();

        private Stash<DurationComponent> _durationStash;
        public Stash<DurationComponent> DurationStash => _durationStash ??= World.Default.GetStash<DurationComponent>();

        private Stash<EffectTag> _effectTagStash;
        public Stash<EffectTag> EffectTagStash => _effectTagStash ??= World.Default.GetStash<EffectTag>();

        private Stash<ElementTypeComponent> _elementTypeStash;
        public Stash<ElementTypeComponent> ElementTypeStash => _elementTypeStash ??= World.Default.GetStash<ElementTypeComponent>();

        private Stash<EntityComponent> _entityStash;
        public Stash<EntityComponent> EntityStash => _entityStash ??= World.Default.GetStash<EntityComponent>();

        private Stash<EventComponent> _eventStash;
        public Stash<EventComponent> EventStash => _eventStash ??= World.Default.GetStash<EventComponent>();

        private Stash<FaithTypeComponent> _faithTypeStash;
        public Stash<FaithTypeComponent> FaithTypeStash => _faithTypeStash ??= World.Default.GetStash<FaithTypeComponent>();

        private Stash<FlightContinuationComponent> _flightContinuationStash;
        public Stash<FlightContinuationComponent> FlightContinuationStash => _flightContinuationStash ??= World.Default.GetStash<FlightContinuationComponent>();

        private Stash<FloatingCoefficientComponent> _floatingCoefficientStash;
        public Stash<FloatingCoefficientComponent> FloatingCoefficientStash => _floatingCoefficientStash ??= World.Default.GetStash<FloatingCoefficientComponent>();

        private Stash<FollowAroundMoveComponent> _followAroundMoveStash;
        public Stash<FollowAroundMoveComponent> FollowAroundMoveStash => _followAroundMoveStash ??= World.Default.GetStash<FollowAroundMoveComponent>();

        private Stash<FollowMoveComponent> _followMoveStash;
        public Stash<FollowMoveComponent> FollowMoveStash => _followMoveStash ??= World.Default.GetStash<FollowMoveComponent>();

        private Stash<FootComponent> _footStash;
        public Stash<FootComponent> FootStash => _footStash ??= World.Default.GetStash<FootComponent>();

        private Stash<FootstepComponent> _footstepStash;
        public Stash<FootstepComponent> FootstepStash => _footstepStash ??= World.Default.GetStash<FootstepComponent>();

        private Stash<FreezeComponent> _freezeStash;
        public Stash<FreezeComponent> FreezeStash => _freezeStash ??= World.Default.GetStash<FreezeComponent>();

        private Stash<FurnaceComponent> _furnaceStash;
        public Stash<FurnaceComponent> FurnaceStash => _furnaceStash ??= World.Default.GetStash<FurnaceComponent>();

        private Stash<FurnaceTalentListComponent> _furnaceTalentListStash;
        public Stash<FurnaceTalentListComponent> FurnaceTalentListStash => _furnaceTalentListStash ??= World.Default.GetStash<FurnaceTalentListComponent>();

        private Stash<GroupComponent> _groupStash;
        public Stash<GroupComponent> GroupStash => _groupStash ??= World.Default.GetStash<GroupComponent>();

        private Stash<HandComponent> _handStash;
        public Stash<HandComponent> HandStash => _handStash ??= World.Default.GetStash<HandComponent>();

        private Stash<HeadComponent> _headStash;
        public Stash<HeadComponent> HeadStash => _headStash ??= World.Default.GetStash<HeadComponent>();

        private Stash<HitFlashComponent> _hitFlashStash;
        public Stash<HitFlashComponent> HitFlashStash => _hitFlashStash ??= World.Default.GetStash<HitFlashComponent>();

        private Stash<HsmComponent> _hsmStash;
        public Stash<HsmComponent> HsmStash => _hsmStash ??= World.Default.GetStash<HsmComponent>();

        private Stash<HurtMultiplierComponent> _hurtMultiplierStash;
        public Stash<HurtMultiplierComponent> HurtMultiplierStash => _hurtMultiplierStash ??= World.Default.GetStash<HurtMultiplierComponent>();

        private Stash<IdComponent> _idStash;
        public Stash<IdComponent> IdStash => _idStash ??= World.Default.GetStash<IdComponent>();

        private Stash<InputComponent> _inputStash;
        public Stash<InputComponent> InputStash => _inputStash ??= World.Default.GetStash<InputComponent>();

        private Stash<InStrongControlStateComponent> _inStrongControlStateStash;
        public Stash<InStrongControlStateComponent> InStrongControlStateStash => _inStrongControlStateStash ??= World.Default.GetStash<InStrongControlStateComponent>();

        private Stash<InvincibleComponent> _invincibleStash;
        public Stash<InvincibleComponent> InvincibleStash => _invincibleStash ??= World.Default.GetStash<InvincibleComponent>();

        private Stash<ItemTypeComponent> _itemTypeStash;
        public Stash<ItemTypeComponent> ItemTypeStash => _itemTypeStash ??= World.Default.GetStash<ItemTypeComponent>();

        private Stash<KillEnemyCountComponent> _killEnemyCountStash;
        public Stash<KillEnemyCountComponent> KillEnemyCountStash => _killEnemyCountStash ??= World.Default.GetStash<KillEnemyCountComponent>();

        private Stash<KnockbackComponent> _knockbackStash;
        public Stash<KnockbackComponent> KnockbackStash => _knockbackStash ??= World.Default.GetStash<KnockbackComponent>();

        private Stash<LevelComponent> _levelStash;
        public Stash<LevelComponent> LevelStash => _levelStash ??= World.Default.GetStash<LevelComponent>();

        private Stash<LineMoveComponent> _lineMoveStash;
        public Stash<LineMoveComponent> LineMoveStash => _lineMoveStash ??= World.Default.GetStash<LineMoveComponent>();

        private Stash<LocalPlayerTag> _localPlayerTagStash;
        public Stash<LocalPlayerTag> LocalPlayerTagStash => _localPlayerTagStash ??= World.Default.GetStash<LocalPlayerTag>();

        private Stash<ManaReduceComponent> _manaReduceStash;
        public Stash<ManaReduceComponent> ManaReduceStash => _manaReduceStash ??= World.Default.GetStash<ManaReduceComponent>();

        private Stash<MoneyComponent> _moneyStash;
        public Stash<MoneyComponent> MoneyStash => _moneyStash ??= World.Default.GetStash<MoneyComponent>();

        private Stash<MonsterConfigIDComponent> _monsterConfigIDStash;
        public Stash<MonsterConfigIDComponent> MonsterConfigIDStash => _monsterConfigIDStash ??= World.Default.GetStash<MonsterConfigIDComponent>();

        private Stash<MonsterGroupTagComponent> _monsterGroupTagStash;
        public Stash<MonsterGroupTagComponent> MonsterGroupTagStash => _monsterGroupTagStash ??= World.Default.GetStash<MonsterGroupTagComponent>();

        private Stash<MonsterHpComponent> _monsterHpStash;
        public Stash<MonsterHpComponent> MonsterHpStash => _monsterHpStash ??= World.Default.GetStash<MonsterHpComponent>();

        private Stash<MonsterTag> _monsterTagStash;
        public Stash<MonsterTag> MonsterTagStash => _monsterTagStash ??= World.Default.GetStash<MonsterTag>();

        private Stash<MoveRequest> _moveRequestStash;
        public Stash<MoveRequest> MoveRequestStash => _moveRequestStash ??= World.Default.GetStash<MoveRequest>();

        private Stash<NavMeshAgentComponent> _navMeshAgentStash;
        public Stash<NavMeshAgentComponent> NavMeshAgentStash => _navMeshAgentStash ??= World.Default.GetStash<NavMeshAgentComponent>();

        private Stash<NearbyEntitiesComponent> _nearbyEntitiesStash;
        public Stash<NearbyEntitiesComponent> NearbyEntitiesStash => _nearbyEntitiesStash ??= World.Default.GetStash<NearbyEntitiesComponent>();

        private Stash<NetworkIdentityComponent> _networkIdentityStash;
        public Stash<NetworkIdentityComponent> NetworkIdentityStash => _networkIdentityStash ??= World.Default.GetStash<NetworkIdentityComponent>();

        private Stash<NicknameComponent> _nicknameStash;
        public Stash<NicknameComponent> NicknameStash => _nicknameStash ??= World.Default.GetStash<NicknameComponent>();

        private Stash<NumericComponent> _numericStash;
        public Stash<NumericComponent> NumericStash => _numericStash ??= World.Default.GetStash<NumericComponent>();

        private Stash<OffsetAngleComponent> _offsetAngleStash;
        public Stash<OffsetAngleComponent> OffsetAngleStash => _offsetAngleStash ??= World.Default.GetStash<OffsetAngleComponent>();

        private Stash<OffsetPositionComponent> _offsetPositionStash;
        public Stash<OffsetPositionComponent> OffsetPositionStash => _offsetPositionStash ??= World.Default.GetStash<OffsetPositionComponent>();

        private Stash<OldWeaponComponent> _oldWeaponStash;
        public Stash<OldWeaponComponent> OldWeaponStash => _oldWeaponStash ??= World.Default.GetStash<OldWeaponComponent>();

        private Stash<OwnerComponent> _ownerStash;
        public Stash<OwnerComponent> OwnerStash => _ownerStash ??= World.Default.GetStash<OwnerComponent>();

        private Stash<ParentComponent> _parentStash;
        public Stash<ParentComponent> ParentStash => _parentStash ??= World.Default.GetStash<ParentComponent>();

        private Stash<PingPongMoveComponent> _pingPongMoveStash;
        public Stash<PingPongMoveComponent> PingPongMoveStash => _pingPongMoveStash ??= World.Default.GetStash<PingPongMoveComponent>();

        private Stash<PlayerAreaAwardComponent> _playerAreaAwardStash;
        public Stash<PlayerAreaAwardComponent> PlayerAreaAwardStash => _playerAreaAwardStash ??= World.Default.GetStash<PlayerAreaAwardComponent>();

        private Stash<PlayerComboComponent> _playerComboStash;
        public Stash<PlayerComboComponent> PlayerComboStash => _playerComboStash ??= World.Default.GetStash<PlayerComboComponent>();

        private Stash<PlayerDizzinessComponent> _playerDizzinessStash;
        public Stash<PlayerDizzinessComponent> PlayerDizzinessStash => _playerDizzinessStash ??= World.Default.GetStash<PlayerDizzinessComponent>();

        private Stash<PlayerRandomPoolComponent> _playerRandomPoolStash;
        public Stash<PlayerRandomPoolComponent> PlayerRandomPoolStash => _playerRandomPoolStash ??= World.Default.GetStash<PlayerRandomPoolComponent>();

        private Stash<PlayerRecordComponent> _playerRecordStash;
        public Stash<PlayerRecordComponent> PlayerRecordStash => _playerRecordStash ??= World.Default.GetStash<PlayerRecordComponent>();

        private Stash<PlayerSkillComponent> _playerSkillStash;
        public Stash<PlayerSkillComponent> PlayerSkillStash => _playerSkillStash ??= World.Default.GetStash<PlayerSkillComponent>();

        private Stash<PlayerTag> _playerTagStash;
        public Stash<PlayerTag> PlayerTagStash => _playerTagStash ??= World.Default.GetStash<PlayerTag>();

        private Stash<PositionComponent> _positionStash;
        public Stash<PositionComponent> PositionStash => _positionStash ??= World.Default.GetStash<PositionComponent>();

        private Stash<PreCreateComponent> _preCreateStash;
        public Stash<PreCreateComponent> PreCreateStash => _preCreateStash ??= World.Default.GetStash<PreCreateComponent>();

        private Stash<QJGobackTag> _qJGobackTagStash;
        public Stash<QJGobackTag> QJGobackTagStash => _qJGobackTagStash ??= World.Default.GetStash<QJGobackTag>();

        private Stash<ReadyToBattleComponent> _readyToBattleStash;
        public Stash<ReadyToBattleComponent> ReadyToBattleStash => _readyToBattleStash ??= World.Default.GetStash<ReadyToBattleComponent>();

        private Stash<RebornSkillComponent> _rebornSkillStash;
        public Stash<RebornSkillComponent> RebornSkillStash => _rebornSkillStash ??= World.Default.GetStash<RebornSkillComponent>();

        private Stash<RoomPlayerTag> _roomPlayerTagStash;
        public Stash<RoomPlayerTag> RoomPlayerTagStash => _roomPlayerTagStash ??= World.Default.GetStash<RoomPlayerTag>();

        private Stash<RotationComponent> _rotationStash;
        public Stash<RotationComponent> RotationStash => _rotationStash ??= World.Default.GetStash<RotationComponent>();

        private Stash<ScaleComponent> _scaleStash;
        public Stash<ScaleComponent> ScaleStash => _scaleStash ??= World.Default.GetStash<ScaleComponent>();

        private Stash<ServerTag> _serverTagStash;
        public Stash<ServerTag> ServerTagStash => _serverTagStash ??= World.Default.GetStash<ServerTag>();

        private Stash<SimplyGravityComponent> _simplyGravityStash;
        public Stash<SimplyGravityComponent> SimplyGravityStash => _simplyGravityStash ??= World.Default.GetStash<SimplyGravityComponent>();

        private Stash<SkillComponent> _skillStash;
        public Stash<SkillComponent> SkillStash => _skillStash ??= World.Default.GetStash<SkillComponent>();

        private Stash<SlotComponent> _slotStash;
        public Stash<SlotComponent> SlotStash => _slotStash ??= World.Default.GetStash<SlotComponent>();

        private Stash<SoulEquipComponent> _soulEquipStash;
        public Stash<SoulEquipComponent> SoulEquipStash => _soulEquipStash ??= World.Default.GetStash<SoulEquipComponent>();

        private Stash<SoulEquipDataComponent> _soulEquipDataStash;
        public Stash<SoulEquipDataComponent> SoulEquipDataStash => _soulEquipDataStash ??= World.Default.GetStash<SoulEquipDataComponent>();

        private Stash<StartRunawayPositionComponent> _startRunawayPositionStash;
        public Stash<StartRunawayPositionComponent> StartRunawayPositionStash => _startRunawayPositionStash ??= World.Default.GetStash<StartRunawayPositionComponent>();

        private Stash<StateComponent> _stateStash;
        public Stash<StateComponent> StateStash => _stateStash ??= World.Default.GetStash<StateComponent>();

        private Stash<TagComponent> _tagStash;
        public Stash<TagComponent> TagStash => _tagStash ??= World.Default.GetStash<TagComponent>();

        private Stash<TargetComponent> _targetStash;
        public Stash<TargetComponent> TargetStash => _targetStash ??= World.Default.GetStash<TargetComponent>();

        private Stash<TargetTipUIComponent> _targetTipUIStash;
        public Stash<TargetTipUIComponent> TargetTipUIStash => _targetTipUIStash ??= World.Default.GetStash<TargetTipUIComponent>();

        private Stash<TriggerDataComponent> _triggerDataStash;
        public Stash<TriggerDataComponent> TriggerDataStash => _triggerDataStash ??= World.Default.GetStash<TriggerDataComponent>();

        private Stash<ViewComponent> _viewStash;
        public Stash<ViewComponent> ViewStash => _viewStash ??= World.Default.GetStash<ViewComponent>();

        private Stash<WeaponComboIndexComponent> _weaponComboIndexStash;
        public Stash<WeaponComboIndexComponent> WeaponComboIndexStash => _weaponComboIndexStash ??= World.Default.GetStash<WeaponComboIndexComponent>();

        private Stash<WeaponComponent> _weaponStash;
        public Stash<WeaponComponent> WeaponStash => _weaponStash ??= World.Default.GetStash<WeaponComponent>();

        private Stash<WeaponFinalAttackComponent> _weaponFinalAttackStash;
        public Stash<WeaponFinalAttackComponent> WeaponFinalAttackStash => _weaponFinalAttackStash ??= World.Default.GetStash<WeaponFinalAttackComponent>();

        private Stash<WeaponHudInfoComponent> _weaponHudInfoStash;
        public Stash<WeaponHudInfoComponent> WeaponHudInfoStash => _weaponHudInfoStash ??= World.Default.GetStash<WeaponHudInfoComponent>();

        private Stash<WeaponInstancesComponent> _weaponInstancesStash;
        public Stash<WeaponInstancesComponent> WeaponInstancesStash => _weaponInstancesStash ??= World.Default.GetStash<WeaponInstancesComponent>();

    }
}
