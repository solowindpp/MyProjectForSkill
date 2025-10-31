using System;
using System.Collections.Generic;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using NXII.DB;
using NXII.MapEditor;
using NXII.Network.Room;
using QkFramework;
using QkFramework.Events;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.HurtHud;
using QkFramework.Systems.HurtHud;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Serialization;

namespace NXII.Battle
{
    public abstract class SimpleElement : MonoBehaviour, IElement
    {
        public HStateMachine Hsm { get; private set; }
        public Entity @Entity { get; set; }
        public GameObject GameObject => this.gameObject;
        public Transform Transform => this.transform;

        /// <summary>
        /// 元素类型
        /// </summary>
        public abstract ElementType EType { get; }

        protected virtual void Awake()
        {
            QUnity.That?.Inject(this);
            DontDestroyOnLoad(this.GameObject);
            //初始化状态机
            this.Hsm = new HStateMachine(this);
            var idleState = new IdleState();
            this.Hsm.AddState(idleState);
            this.InitStates();
        }

        /// <summary>
        /// 初始化状态
        /// </summary>
        protected virtual void InitStates()
        {
        }

        protected virtual void Update()
        {
            this.Hsm?.Update();
        }
    }


    public abstract class SimpleNetworkElement : NetworkBehaviour, INetworkElement
    {
        public HStateMachine Hsm { get; private set; }
        public Entity @Entity { get; protected set; }
        public GameObject GameObject => this.gameObject;
        public Transform Transform => this.transform;
        public uint UniqueId { get; private set; }

        [SyncVar] public int cid = 0;
        [SyncVar] public int preCreateKey = 0;

        public int Cid => this.cid;
        public int PreCreateKey => this.preCreateKey;

        private NetworkIdentity _networkIdentity;

        /// <summary>
        /// 元素类型
        /// </summary>
        public abstract ElementType EType { get; }

        protected virtual void Awake()
        {
            QUnity.That?.Inject(this);
            DontDestroyOnLoad(this.GameObject);
            this._networkIdentity = this.GetComponent<NetworkIdentity>();
            //初始化状态机
            this.Hsm = new HStateMachine(this);
            var idleState = new IdleState();
            this.Hsm.AddState(idleState);
            this.InitStates();
        }

        private void Start()
        {
            if (this.cid != 0 && this.cid == LoginInfo.Instance.AccountHash)
            {
                //是我请求创建的Bullet,查找预生成的Entity
                Filter filter = ECSHelper.Instance.PreCreateFilter;

                foreach (var bullet in filter)
                {
                    if (ECSHelper.Instance.PreCreateStash.Has(bullet))
                    {
                        var preCreateComp = ECSHelper.Instance.PreCreateStash.Get(bullet);
                        if (preCreateComp.preCreateKey == this.preCreateKey)
                        {
                            this.Entity = bullet;
                            //可以移除，预创建组件
                            ECSHelper.Instance.PreCreateStash.Remove(bullet);
                            this.InitComponents();
                            return;
                        }
                    }
                }

                // 没有找到预创建的Entity,说明 前端由于各种原因已经销毁了 Entity
                if (NetworkServer.active)
                {
                    //如果当前是服务端,则直接删除GameObject
                    NetworkServer.Destroy(this.gameObject);
                }
                else
                {
                    var mySelf = BattleGlobal.Instance.MyPlayer;
                    //请求服务器删除当前GameObject
                    if (mySelf.IsAlive())
                    {
                        var viewComp = ECSHelper.Instance.ViewStash.Get(mySelf);
                        var player = viewComp.View as Player;
                        player?.DestroyGameObjectRequest(this.UniqueId);
                    }
                }
            }
            else
            {
                this.Entity = World.Default.CreateEntity();
                this.InitComponents();
            }
        }

        /// <summary>
        /// 给Entity 初始化组件
        /// </summary>
        protected abstract void InitComponents();


        /// <summary>
        /// 初始化状态
        /// </summary>
        protected virtual void InitStates()
        {
        }

        public override void OnStartClient()
        {
            this.UniqueId = this._networkIdentity != null ? this._networkIdentity.netId : 0;
        }

        protected virtual void Update()
        {
            if (!this.Entity.IsAlive()) return;
            this.Hsm?.Update();
        }

        /// <summary>
        /// 创建弹道
        /// </summary>
        /// <param name="fxName"></param>
        /// <param name="skillName"></param>
        /// <param name="target"></param>
        /// <param name="groupKey"></param>
        /// <param name="index"></param>
        /// <param name="totalCount"></param>
        /// <param name="skillType"></param>
        /// <param name="transformInfo"></param>
        /// <param name="baseAtk"></param>
        /// <returns></returns>
        public Entity CreateBullete(string fxName, string skillName, Entity target, string groupKey, int index,
            int totalCount, SkillType skillType, TransformInfo transformInfo, int baseAtk)
        {
            var entity = World.Default.CreateEntity();
            ECSHelper.Instance.BulletTagStash.Add(entity);
            int ckey = Guid.NewGuid().GetHashCode();
            ref var preCreateComp = ref ECSHelper.Instance.PreCreateStash.Add(entity);
            preCreateComp.preCreateKey = ckey;
            uint targetUid = 0;
            if (target.IsAlive() && ECSHelper.Instance.NetworkIdentityStash.Has(target))
            {
                targetUid = ECSHelper.Instance.NetworkIdentityStash.Get(target)
                    .networkIdentity.netId;
            }


            if (NetworkServer.active)
            {
                //需求延迟一帧请求，否则组件未挂载成功，后续找不到Entity
                QUnity.Mono.Invoke((v) =>
                {
                    EntityFactory.Instance.Server_CreateBullet(
                        (NetworkServer.localConnection.authenticationData as PlayerInfo)!.Id.GetHashCode(),
                        this.UniqueId,
                        ckey, fxName,
                        skillName, targetUid, groupKey, index, totalCount, skillType, transformInfo, baseAtk);
                }, 0);
            }
            else
            {
                if (this.authority)
                {
                    this.CreateBulletCommand(ckey, fxName, skillName, targetUid, groupKey, index, totalCount, skillType,
                        transformInfo, baseAtk);
                }
                else
                {
                    QUnity.Logger.LogError(
                        $" 当前客户端没有权限创建弹道，请检查是否有Authority，fxName={fxName}, skillName={skillName}, targetUid={targetUid}, groupKey={groupKey}, index={index}, totalCount={totalCount}");
                }
            }

            return entity;
        }

        [Command]
        private void CreateBulletCommand(int ckey, string fxName, string skillName, uint targetUid,
            string groupKey, int index, int totalCount, SkillType skillType,
            TransformInfo transformInfo, int baseAtk)
        {
            EntityFactory.Instance.Server_CreateBullet(
                (connectionToClient.authenticationData as PlayerInfo)!.Id.GetHashCode(), this.UniqueId, ckey, fxName,
                skillName, targetUid, groupKey, index, totalCount, skillType, transformInfo, baseAtk);
        }
    }


    /// <summary>
    /// 所有元素的基类
    /// </summary>
    public abstract class NetworkElement : SimpleNetworkElement
    {
        public EventDispatcher EventDispatcher { get; private set; } = new EventDispatcher();

        /// <summary>
        /// 死亡
        /// </summary>
        [Server]
        public  void ToDie()
        {
            ECSHelper.Instance.DieTagStash.Add(this.Entity);
            this.OnDie();
        }

        protected virtual void OnDie()
        {

        }

        /// <summary>
        /// 被击
        /// </summary>
        /// <param name="hurt"></param>
        /// <param name="isCrit"></param>
        /// <param name="isSlay"></param>
        [ClientRpc]
        public virtual void BeHitRPC(uint netId, int hurt, bool isCrit, bool isSlay)
        {
            if (this.Entity.Id == 0) return;
            if (ECSHelper.Instance.EventStash.Has(this.Entity))
            {
                if (NetworkClient.spawned.TryGetValue(netId, out var identity))
                {
                    if (!identity.TryGetComponent<IElement>(out var element))
                    {
                        QUnity.Logger.LogError($"找不到对应的施法者IElement，netId={netId}");
                        return;
                    }

                    var eventComp = ECSHelper.Instance.EventStash.Get(this.Entity);
                    eventComp.dispatcher.Publish(this,
                        new EntityEventMessageDefine.BeHitEvent() { FireEntity = element.Entity, Damage = hurt, });
                }
            }

            if (hurt > 0)
            {
                this.Hsm.ChangeState(EStates.BEHIT);
            }
        }
    }

    public abstract class AvatarNetworkElementMover : NumericElement, IElementMover
    {
        /// <summary>
        /// 移动
        /// </summary>
        /// <param name="motion">offset</param>
        public abstract void Move(Vector3 motion);

        /// <summary>
        /// 移动到目标位置
        /// </summary>
        /// <param name="point"></param>
        public abstract void MoveToPoint(Vector3 point);

        /// <summary>
        /// 停止移动
        /// </summary>
        public abstract void StopMove();

        [Inject] public IHurtHudSystem HurtHudSystem { get; set; }


        [ClientRpc]
        public void BeHit(int type, HurtType hurtType, int hurt)
        {
            if (this.EType != ElementType.Player)
            {
                var pos = this.transform.position;
                if (ECSHelper.Instance.BodyRadiusStash.Has(this.Entity))
                {
                    var bodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(this.Entity);
                    pos += Vector3.up * bodyRadius.Height;
                }

                this.HurtHudSystem.CreatFloatingText((HurtHudStyleType)type, hurt.ToString(), pos);
            }

            if (hurtType == HurtType.Direct || hurtType == HurtType.DerivedDirect)
            {
                if (ECSHelper.Instance.HitFlashStash.Has(this.Entity))
                {
                    ref var hitFlash = ref ECSHelper.Instance.HitFlashStash.Get(this.Entity);
                    hitFlash = HitFlashComponent.CreateDefault();
                }
                else
                {
                    ref var hitFlash = ref ECSHelper.Instance.HitFlashStash.Add(this.Entity);
                    hitFlash = HitFlashComponent.CreateDefault();
                }
            }
        }
    }
}
