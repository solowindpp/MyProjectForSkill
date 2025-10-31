using Mirror;
using NXII.Battle.Controls;
using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.Configs;
using QkFramework.Actions;
using QkFramework.Events;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using QkFramework.Utils;
using System.Collections.Generic;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Fsm;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle
{
    /// <summary>
    /// 怪物
    /// </summary>
    public class Monster : AvatarNetworkElementMover, IAIElement
    {
        public override ElementType EType => ElementType.Monster;
        public NavMeshAgent MoveAgent;
        public NavMeshObstacle NavMeshObstacle;

        [SyncVar] public int MonsterId;

        // 哪个事件召出来的怪
        public string EventID;

        // 注入对象池系统
        [Inject] public IReferencePoolSystem PoolSystem { get; set; }
        [Inject] public IMDBSystem MDBSystem { get; set; }

        [HideInInspector] public string GroupKey { get; set; } = string.Empty;
        [HideInInspector] public int Index { get; set; } = 0;
        [HideInInspector] public int TotalCount { get; set; } = 0;

        private bool _isInit = false;
        private bool _recoverMove = false;

        protected override void InitStates()
        {
            this.Hsm.AddLayer(new SecondStateLayer(this));
            this.Hsm.AddState(new MoveState());
            this.Hsm.AddState(new MoveToTargetState());
            this.Hsm.AddState(new MoveToVectorState());
            this.Hsm.AddState(new RunawayState());
            this.Hsm.AddState(new EightDirectionMoveState());
            this.Hsm.AddState(new TangentMoveState());
            this.Hsm.AddState(new PatrolState());
            this.Hsm.AddState(new AttackState());
            this.Hsm.AddState<SecondStateLayer>(new BeHitBackState());
            this.Hsm.AddState(new AimStartState());
            this.Hsm.AddState(new AimLoopState());
            this.Hsm.AddState(new BeHitState());
            this.Hsm.AddState(new DieState());
            this.Hsm.AddState(new BornState());
            this.Hsm.AddState(new ReadyToBattleState());
            this.Hsm.AddState(new DizzinessState());
            this.Hsm.AddState(new FreezeState());
        }

        protected override void InitComponents()
        {
            var config = this.MDBSystem.GetTable<MonsterConfig>().Rows.Find(config => config.ID == this.MonsterId);
            if (config == null)
            {
                QUnity.Logger.LogError($" 怪物配置不存在，ID: {this.MonsterId}");
                return;
            }

            if (config.Type == (int)ElementType.Boss)
            {
                ECSHelper.Instance.BossTagStash.Add(this.Entity);
            }
            ECSHelper.Instance.MonsterTagStash.Add(this.Entity);

            ref var niComp = ref ECSHelper.Instance.NetworkIdentityStash.Add(this.Entity);
            niComp.networkIdentity = this.GetComponent<NetworkIdentity>();

            ref var elementTypeComp = ref ECSHelper.Instance.ElementTypeStash.Add(this.Entity);
            elementTypeComp.Type = (ElementType)config.Type;

            ref var eventComp = ref ECSHelper.Instance.EventStash.Add(this.Entity);
            eventComp.dispatcher = new EventDispatcher();
            ref var monsterConfigComp = ref ECSHelper.Instance.MonsterConfigIDStash.Add(this.Entity);
            monsterConfigComp.ID = config.ID;
            ref var bornTransformComp = ref ECSHelper.Instance.BornTransformStash.Add(this.Entity);
            ref var posComp = ref ECSHelper.Instance.PositionStash.Add(this.Entity);
            posComp.position = this.transform.position;
            posComp.SyncType = ECSGameObjectSyncType.GTE;
            bornTransformComp.position = this.transform.position;
            ref var rotComp = ref ECSHelper.Instance.RotationStash.Add(this.Entity);
            rotComp.rotation = this.transform.rotation;
            bornTransformComp.angle = this.transform.eulerAngles;
            ref var scaleComp = ref ECSHelper.Instance.ScaleStash.Add(this.Entity);
            scaleComp.scale = this.transform.localScale;
            bornTransformComp.scale = this.transform.localScale;
            ref var numericComp = ref ECSHelper.Instance.NumericStash.Add(this.Entity);
            numericComp.numericDic = new();
            ref var viewComp = ref ECSHelper.Instance.ViewStash.Add(this.Entity);
            viewComp.View = this;
            ref var hsmComp = ref ECSHelper.Instance.HsmStash.Add(this.Entity);
            hsmComp.hsm = this.Hsm;
            ref var stateComp = ref ECSHelper.Instance.StateStash.Add(this.Entity);
            stateComp.state = EStates.None;

            //添加眩晕组件
            ref var dizzinessComp = ref ECSHelper.Instance.DizzinessStash.Add(this.Entity);
            dizzinessComp.DizzinessIndexClearTime = config.DizzinessIndexClearTime;
            dizzinessComp.DizzinessStartReduceTime = config.DizzinessStartReduceTime;
            dizzinessComp.Index = 0;
            dizzinessComp.LastHurtTime = 0f;
            dizzinessComp.InDizziness = false;
            dizzinessComp.ReduceTotal = 0;

            // 添加模型
            ref var assetComp = ref ECSHelper.Instance.AssetStash.Add(this.Entity);
            assetComp.asset = config.Model.Asset;
            assetComp.isDefaultClose = true;

            ref var navMeshAgentComp = ref ECSHelper.Instance.NavMeshAgentStash.Add(this.Entity);
            navMeshAgentComp.Agent = MoveAgent;
            navMeshAgentComp.Obstacle = NavMeshObstacle;
            NavMeshObstacle.enabled = false;

            // 初始化避障组件
            ref var avoidanceComp = ref ECSHelper.Instance.AvoidanceStash.Add(this.Entity);
            avoidanceComp = AvoidanceComponent.CreateDefault();

            // 根据怪物类型调整避障参数
            if (config.Type == (int)ElementType.Boss)
            {
                avoidanceComp.PersonalSpace = 2.5f; // Boss需要更大的个人空间
                avoidanceComp.DetectionRadius = 8f;
            }

            // 初始化邻近实体缓存组件
            ref var nearbyComp = ref ECSHelper.Instance.NearbyEntitiesStash.Add(this.Entity);
            nearbyComp = NXII.ECS.Components.NearbyEntitiesComponent.CreateDefault();

            ref var skillComp = ref ECSHelper.Instance.SkillStash.Add(this.Entity);
            skillComp.Skills = new SkillInfo[config.Skills.Length];
            ref var actionDirector = ref ECSHelper.Instance.ActionDirectorStash.Add(this.Entity);
            actionDirector.director = this.gameObject.GetComponent<ActionDirector>();
            ref var buffComp = ref ECSHelper.Instance.BuffStash.Add(this.Entity);
            buffComp.Controller = new BuffController(this.netId, this.Entity);
            ref var levelComp = ref ECSHelper.Instance.LevelStash.Add(this.Entity);
            levelComp.Lv = config.Lv;
            ref var floatingCoefficientComp = ref ECSHelper.Instance.FloatingCoefficientStash.Add(this.Entity);
            floatingCoefficientComp.Coefficients = new Queue<float>(10);
            ref var faithTypeComp = ref ECSHelper.Instance.FaithTypeStash.Add(this.Entity);
            faithTypeComp.FaithType = (FaithType)config.FaithType;

            ref var disWithPlayerComp = ref ECSHelper.Instance.DistanceWithPlayerStash.Add(this.Entity);
            disWithPlayerComp.Player = new(10);
            disWithPlayerComp.Distance = new(10);

            // 添加无敌状态
            ref var invincibleComp = ref ECSHelper.Instance.InvincibleStash.Add(this.Entity);
            invincibleComp.Count = 1;
            ECSHelper.Instance.BornTagStash.Add(this.Entity);

            if (!string.IsNullOrEmpty(this.GroupKey))
            {
                ref var groupComp = ref ECSHelper.Instance.GroupStash.Add(this.Entity);
                groupComp.key = this.GroupKey;
                groupComp.index = this.Index;
                groupComp.count = this.TotalCount;
            }

            ref var monsterGroupTagComp = ref ECSHelper.Instance.MonsterGroupTagStash.Add(this.Entity);
            monsterGroupTagComp.Tag = this.EventID;

            if (TryGetComponent<Collider>(out var collider))
            {
                ref var colliderComp = ref ECSHelper.Instance.ColliderStash.Add(this.Entity);
                colliderComp.collider = collider;
            }

            var dieSkillConfig = this.MDBSystem.GetRow<SkillConfig>(config.DieSkill);
            if (dieSkillConfig != null)
            {
                ref var dieSkillComp = ref ECSHelper.Instance.DieSkillStash.Add(this.Entity);
                dieSkillComp.Skill = new SkillInfo()
                {
                    Id = dieSkillConfig.ID,
                    Asset = dieSkillConfig.Asset,
                    StartTime = 0,
                    ComboTime = dieSkillConfig.ComboTime,
                    Cd = dieSkillConfig.Cd,
                    State = SkillState.None,
                    SkillType = (SkillType)dieSkillConfig.Type,
                };
            }

            var bornSkillConfig = this.MDBSystem.GetRow<SkillConfig>(config.BornSkill);
            if (bornSkillConfig != null)
            {
                ref var bornSkillComp = ref ECSHelper.Instance.BornSkillStash.Add(this.Entity);
                bornSkillComp.Skill = new SkillInfo()
                {
                    Id = bornSkillConfig.ID,
                    Asset = bornSkillConfig.Asset,
                    StartTime = 0,
                    ComboTime = bornSkillConfig.ComboTime,
                    Cd = bornSkillConfig.Cd,
                    State = SkillState.None,
                    SkillType = (SkillType)bornSkillConfig.Type,
                };
            }

            for (int i = 0; i < config.Skills.Length; i++)
            {
                var id = config.Skills[i];
                var skillConfig = this.MDBSystem.GetRow<SkillConfig>(id);
                Guard.RequireNotNull(skillConfig, $"技能配置不存在，ID: {id}");
                skillComp.Skills[i] = new SkillInfo()
                {
                    Id = skillConfig.ID,
                    Asset = skillConfig.Asset,
                    StartTime = 0,
                    ComboTime = skillConfig.ComboTime,
                    Cd = skillConfig.Cd,
                    State = SkillState.None,
                    SkillType = (SkillType)skillConfig.Type,
                };
            }

            if (this.isServer)
            {
                this.Entity.InitProperties(config.Properties);

                // 添加AI
                if (!string.IsNullOrEmpty(config.AIControllerAsset))
                {
                    ref var aiComp = ref ECSHelper.Instance.AIStash.Add(this.Entity);
                    aiComp.asset = config.AIControllerAsset;
                }
            }

            QUnity.Dispatcher.Publish(this, new BattleEventDefine.AreaMonsterCreateEvent()
            {
                EventID = this.EventID,
                MonsterID = MonsterId
            });
        }

        public override void Move(Vector3 motion)
        {
            if (_recoverMove)
            {
                _recoverMove = false;
                MoveAgent.enabled = true;
                return;
            }

            if (!this.MoveAgent || !this.MoveAgent.isOnNavMesh)
            {
                // 同时开启agent和obstacle会导致闪烁问题
                if (NavMeshObstacle.enabled)
                {
                    NavMeshObstacle.carving = false;
                    NavMeshObstacle.enabled = false;
                    _recoverMove = true;
                }

                return;
            }

            MoveAgent.Warp(transform.position);
            MoveAgent.velocity = Vector3.zero;

            if (motion == Vector3.zero)
            {
                MoveAgent.ResetPath();
                MoveAgent.isStopped = true;
                MoveAgent.enabled = false;
                NavMeshObstacle.enabled = true;
                NavMeshObstacle.carving = true;
            }
            else
            {
                var lastPosition = transform.position;

                MoveAgent.isStopped = false;
                MoveAgent.Move(motion);

                // if (Vector3.Distance(lastPosition, transform.position) < 0.01f)
                // {
                //     _moveCoroutine ??= QUnity.Mono.StartCoroutine(CoroutineHelper.Instance.WaitForSeconds(0.15f, StopMove));
                // }
                // else
                // {
                //     if (_moveCoroutine != null)
                //     {
                //         QUnity.Mono.StopCoroutine(_moveCoroutine);
                //         _moveCoroutine = null;
                //     }
                // }
            }
        }

        public override void MoveToPoint(Vector3 point)
        {
            if (!this.MoveAgent) return;
            MoveAgent.isStopped = false;
            MoveAgent.SetDestination(point);
        }

        public override void StopMove()
        {
            this.Move(Vector3.zero);
        }

        protected override void OnDie()
        {
            //dispatcher event
            if (ECSHelper.Instance.MonsterConfigIDStash.Has(this.Entity))
            {
                var monsterConfigID = ECSHelper.Instance.MonsterConfigIDStash.Get(this.Entity);
                var elementTypeComp = ECSHelper.Instance.ElementTypeStash.Get(this.Entity);
                QUnity.Dispatcher.Publish(this, new BattleEventDefine.AreaMonsterDeathEvent()
                {
                    EventID = this.EventID,
                    MonsterID = monsterConfigID.ID,
                    MonsterType = (int)elementTypeComp.Type
                });
            }

            this.Hsm.ChangeStateForce(EStates.Die);
        }


    }
}
