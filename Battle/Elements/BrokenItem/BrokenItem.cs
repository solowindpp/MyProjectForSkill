using Mirror;
using NXII.Battle.Controls;
using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework.Events;
using System.Collections.Generic;
using QkFramework;
using UnityEngine;
using RayFire;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using QkFramework.Systems.Api.MDB;
using NXII.Configs;

namespace NXII.Battle
{
    /// <summary>
    /// 可破坏物
    /// </summary>
    public class BrokenItem : NumericElement
    {
        public override ElementType EType => ElementType.BrokenItem;

        // [Header("State")]
        // [SyncVar(hook = nameof(OnDestroyedChanged))] bool Destroyed;
        bool Broken;

        [Header("Refs")] public RayfireRigid rfr; // 断参时自动 GetComponent

        [Header("触发条件")] public LayerMask requiredLayers = ~0; // 允许的层；默认任意
        public float minRelativeSpeed = 0f; // 相对速度阈值；<=0 则不校验
        // public float minImpulse = 0f;             // 物理冲量阈值；<=0 则不校验

        // [Header("破碎后给碎片一个爆破力（可选）")]
        // public float explosionForce = 0f;         // >0 才会施加
        // public float explosionRadius = 1.5f;
        // public float upwardsMod = 0.2f;

        // 注入对象池系统
        [Inject] public IReferencePoolSystem PoolSystem { get; set; }
        [Inject] public IMDBSystem MDBSystem { get; set; }

        protected override void InitStates()
        {
            this.Hsm.AddState(new DieState());
        }

        protected override void InitComponents()
        {
            if (rfr == null) this.rfr = GetComponentInChildren<RayfireRigid>();
            this.rfr.Initialize();

            ref var niComp = ref ECSHelper.Instance.NetworkIdentityStash.Add(this.Entity);
            niComp.networkIdentity = this.GetComponent<NetworkIdentity>();

            ECSHelper.Instance.BrokenItemTagStash.Add(this.Entity);

            ref var elementTypeComp = ref ECSHelper.Instance.ElementTypeStash.Add(this.Entity);
            elementTypeComp.Type = ElementType.BrokenItem;

            ref var eventComp = ref ECSHelper.Instance.EventStash.Add(this.Entity);
            eventComp.dispatcher = new EventDispatcher();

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

            ref var floatingCoefficientComp = ref ECSHelper.Instance.FloatingCoefficientStash.Add(this.Entity);
            floatingCoefficientComp.Coefficients = new Queue<float>(10);

            ref var disWithPlayerComp = ref ECSHelper.Instance.DistanceWithPlayerStash.Add(this.Entity);
            disWithPlayerComp.Player = new(10);
            disWithPlayerComp.Distance = new(10);

            var dieSkillConfig = this.MDBSystem.GetRow<SkillConfig>(299991);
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


            if (TryGetComponent<Collider>(out var collider))
            {
                ref var colliderComp = ref ECSHelper.Instance.ColliderStash.Add(this.Entity);
                colliderComp.collider = collider;
            }

            this.Entity.InitProperties("10021_1|10031_1|10151_10000|10161_1|10171_100|10361_20|10181_10000|10231_500"
                .Split('|'));
        }

        protected override void OnDie()
        {
            if (this.Broken)
            {
                return;
            }

            this.DoBroken();
            this.Hsm.ChangeStateForce(EStates.Die);
        }

        // 如果你的 Player 用的是 CharacterController 而非刚体，还可加这个：
        void OnTriggerEnter(Collider other)
        {
            if (Broken || !NetworkServer.active) return;

            QUnity.Logger.Log($"[Rayfire]OnTriggerEnter:{other.name}");

            if ((requiredLayers & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            // 检测速度
            // if (minRelativeSpeed > 0f)
            // {
            //     if (other.TryGetComponent<Rigidbody>(out var rb))
            //     {
            //         var relativeSpeed = (rb.velocity - transform.velocity).magnitude;
            //         if (relativeSpeed < minRelativeSpeed)
            //         {
            //             return;
            //         }
            //     }
            // }

            this.ToDie();
        }

        public void DoBroken(Vector3? blastCenter = null)
        {
            if (Broken) return;
            Broken = true;

            // 确保按方法初始化
            // rfr.Initialize();

            // 直接手动拆解
            rfr.Activate();

            // 可选：给碎片加一波力（需要你的 Reference/预碎设置正确）
            // if (explosionForce > 0f)
            // {
            //     Vector3 center = blastCenter ?? transform.position;
            //     // RayFire 会把碎片实例化成独立刚体，遍历并施力
            //     var rbs = GetComponentsInChildren<Rigidbody>();
            //     foreach (var rb in rbs)
            //     {
            //         if (rb != null && rb != GetComponent<Rigidbody>())
            //             rb.AddExplosionForce(explosionForce, center, explosionRadius, upwardsMod, ForceMode.Impulse);
            //     }
            // }
        }
    }
}
