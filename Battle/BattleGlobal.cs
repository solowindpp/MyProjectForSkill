using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.FlowNodes.Actions;
using NXII.Battle.Flows;
using NXII.Battle.States;
using QkFramework;
using QkFramework.Utils;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public class BattleGlobal : DisposableObject
    {
        private static BattleGlobal _instance;

        public static BattleGlobal Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new BattleGlobal();
                }

                return _instance;
            }
        }

        public Entity MyRoomPlayer => this._myRoomPlayerFilter.FirstOrDefault();
        public Entity MyPlayer => this._myPlayerFilter.FirstOrDefault();

        private readonly Filter _myRoomPlayerFilter;
        private readonly Filter _roomPlayerFilter;
        private readonly Filter _myPlayerFilter;
        private readonly Filter _playerFilter;

        private BattleGlobal()
        {
            var world = World.Default;
            this._roomPlayerFilter = world.Filter.With<RoomPlayerTag>().Build();
            this._myRoomPlayerFilter = world.Filter.With<RoomPlayerTag>().With<LocalPlayerTag>().Build();
            this._myPlayerFilter = world.Filter.With<PlayerTag>().With<LocalPlayerTag>().Build();
        }

        /// <summary>
        /// 获取RoomPlayer
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public Entity GetRoomPlayer(string playerId)
        {
            foreach (var entity in this._roomPlayerFilter)
            {
                var idComp = ECSHelper.Instance.IdStash.Get(entity);
                if (idComp.id == playerId)
                {
                    return entity;
                }
            }

            return default;
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
            }

            _instance = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// 延迟伤害
        /// </summary>
        /// <param name="data"></param>
        /// <param name="time"></param>
        public void AttackDelay(AttackData data, float time)
        {
            QUnity.Mono.Invoke((v) =>
            {
                this.Attack(ref data);
            }, time);
        }

        /// <summary>
        /// 攻击
        /// </summary>
        /// <param name="data">攻击数据</param>
        /// <returns>最终伤害值</returns>
        public int Attack(ref AttackData data)
        {
            // 创建伤害前处理数据
            var beforeHurtData = new BeforeHurtData
            {
                Fire = data.Fire,
                AttackMethod = data.AttackMethod,
                Target = data.Target,
                HurtType = data.HurtType,
                AtkAddition = data.AtkAddition,
                CritAddition = data.CritAddition,
                CritDamageAddition = data.CritDamageAddition,
                OnlyUseBaseAtk = data.OnlyUseBaseAtk,
                CanCrit = data.CanCrit,
                Hurt = 0,
                IsCrit = data.IsCrit,
                IsNoHurt = false
            };

            // 伤害前处理
            EntityBattleFlow.OnBeforeHurt(ref beforeHurtData);

            // 创建伤害处理数据
            var hurtingData = new HurtingData
            {
                Fire = data.Fire,
                Target = data.Target,
                Hurt = beforeHurtData.Hurt,
                IsCrit = beforeHurtData.IsCrit,
                IsDie = data.IsDie
            };

            // 伤害处理
            EntityBattleFlow.OnHurting(ref hurtingData);

            // 创建伤害后处理数据
            var afterHurtData = new AfterHurtData
            {
                Fire = data.Fire,
                Target = data.Target,
                HurtType = data.HurtType,
                Hurt = beforeHurtData.Hurt,
                DizzinessAddition = data.DizzinessAddition,
                IsCrit = hurtingData.IsCrit,
                IsDie = hurtingData.IsDie,
                SkillType = data.SkillType
            };

            // 伤害后处理
            EntityBattleFlow.OnAfterHurt(ref afterHurtData);

            // 更新数据结构中的结果
            data.IsCrit = afterHurtData.IsCrit;
            data.IsDie = afterHurtData.IsDie;

            return beforeHurtData.Hurt;
        }

        /// <summary>
        /// 判断攻击者是否在目标身后
        /// </summary>
        /// <param name="fire">攻击者</param>
        /// <param name="target">目标</param>
        /// <returns>true表示在身后，false表示不在身后</returns>
        public bool IsFireBehindTarget(Entity fire, Entity target)
        {
            if (!ECSHelper.Instance.PositionStash.Has(fire) || !ECSHelper.Instance.PositionStash.Has(target) ||
                !ECSHelper.Instance.RotationStash.Has(target))
            {
                return false;
            }

            var firePosition = ECSHelper.Instance.PositionStash.Get(fire).position;
            var targetPosition = ECSHelper.Instance.PositionStash.Get(target).position;
            var targetRotation = ECSHelper.Instance.RotationStash.Get(target).rotation;

            // 计算从目标到攻击者的方向向量
            var directionToFire = (firePosition - targetPosition).normalized;
            // 目标的前方向量
            var targetForward = targetRotation * Vector3.forward;

            // 使用点乘判断，点乘结果小于0表示角度大于90度，即攻击者在目标身后
            var dotProduct = Vector3.Dot(targetForward, directionToFire);
            return dotProduct < 0f;
        }

        /// <summary>
        /// Entity 死亡处理
        /// </summary>
        /// <param name="entity"></param>
        public bool ToDie(Entity entity)
        {
            // //先添加DieTag
            // if (ECSHelper.Instance.DieTagStash.Has(entity))
            // {
            //     return true;
            // }
            // ECSHelper.Instance.DieTagStash.Add(entity);
            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            if (ECSHelper.Instance.PlayerTagStash.Has(entity))
            {
                if (ECSHelper.Instance.DieTagStash.Has(entity)) return true;
                if (viewComp.View is Player player)
                {
                    ECSHelper.Instance.DieTagStash.Add(entity);
                    if (ECSHelper.Instance.MoneyStash.Has(entity))
                    {
                        var moneyComp = ECSHelper.Instance.MoneyStash.Get(entity);
                        if (moneyComp.MoneyNum.TryGetValue(MoneyType.Reborn, out int v) && v > 0)
                        {
                            //可以复活,扣除复活币
                            player.Entity.AddMoney(MoneyType.Reborn, -1);
                            player.Hsm.ChangeStateForce(EStates.PlayerReborn);
                            // player.PlayerRebornRPC();
                            return true;
                        }
                    }
                    //死亡处理
                    // player.PlayerDieRPC();
                    //复活
                    player.Hsm.ChangeStateForce(EStates.PlayerDie);
                }
            }
            else
            {
                if (ECSHelper.Instance.DieTagStash.Has(entity)) return true;
                if (viewComp.View is NetworkElement networkElement)
                {
                    networkElement.ToDie();
                }
            }

            return true;
        }
    }
}
