using System;
using System.Collections.Generic;
using NXII.Battle.ECS.Components;
using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class ManaReduceSystem : UpdateSystem
    {
        Filter _filter;
        float _ac;//衰减系数
        private float _moneyToManaPercent = 0;
        private IMDBSystem _mdbSystem;

        public override void OnAwake()
        {
            this._mdbSystem = QUnity.That.Get<IMDBSystem>();
            this._filter = this.World.Filter.With<NumericComponent>().With<FurnaceComponent>().With<ManaReduceComponent>().With<MoneyComponent>().Build();
            this._moneyToManaPercent = this._mdbSystem.GetTable<SystemGlobal>().Rows.GetMoneyToManaPercent();
        }

        public override void OnUpdate(float deltaTime)
        {
            List<Entity> toRemove = new List<Entity>();

            foreach (var entity in this._filter)
            {
                ref var manaReduceComp = ref ECSHelper.Instance.ManaReduceStash.Get(entity);
                var furnaceComp = ECSHelper.Instance.FurnaceStash.Get(entity);
                var config = this._mdbSystem.GetRow<Furnace>(furnaceComp.furnaceID);
                this._ac = config.AttenuationCoefficient;
#if UNITY_EDITOR
                QUnity.Logger.Log($"进入大招状态 {entity.Id} 能量衰减系数: {this._ac}");
#endif
                if (this._ac == 0) return;
                var a = entity.GetIntProperty(AttributesType.Attenuation);
                manaReduceComp.Accumulate += this._ac * a * UnityEngine.Time.deltaTime;
                int v = Mathf.CeilToInt(manaReduceComp.Accumulate);
                if (v > 0)
                {
                    if (ECSHelper.Instance.BigSkillConsumeMoneyTagStash.Has(entity))
                    {
                        //拥有此tag 先扣除金币
                        if (ECSHelper.Instance.MoneyStash.Has(entity))
                        {
                            ref var moneyComp = ref ECSHelper.Instance.MoneyStash.Get(entity);
                            if (moneyComp.MoneyNum.ContainsKey(MoneyType.Gold))
                            {
                                int money = moneyComp.MoneyNum[MoneyType.Gold];
                                if (money > 0)
                                {
                                    int reduceMoney = Mathf.CeilToInt(v * this._moneyToManaPercent);
                                    if (reduceMoney <= 0) return; //有金币，但目前消耗还不足以扣除1金币
                                    v = money - reduceMoney >= 0 ? 0 : reduceMoney - money;
                                    entity.AddMoney(MoneyType.Gold, v >= 0 ? -reduceMoney : money);
                                    manaReduceComp.Accumulate -= reduceMoney / this._moneyToManaPercent;
                                }
                            }
                        }
                    }

                    if (v > 0)
                    {
                        manaReduceComp.Accumulate -= v;
                        //熔炉能量开始衰减
                        var nowV = entity.AddMana(-v);
#if UNITY_EDITOR
                        QUnity.Logger.Log(
                            $"大招状态 {entity.Id}Mana:{entity.GetIntProperty(AttributesType.Mana)} 当前能量衰减: {a} 当前能量衰减系数: {this._ac},衰减值:{v}");
#endif
                        if (nowV <= 0)
                        {
                            //能量耗尽，退出变身状态
                            toRemove.Add(entity);
                        }
                    }
                }
            }

            foreach (var entity in toRemove)
            {
                if (ECSHelper.Instance.ManaReduceStash.Has(entity))
                {
                    var comp =ECSHelper.Instance.ManaReduceStash.Get(entity);
                    try
                    {
                        comp.OnComplete?.Invoke();
                    }
                    catch (Exception e)
                    {
                        QUnity.Logger.LogError(e);
                    }
                    finally
                    {
                        var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                        eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.ExitBigSkillStateEvent());
                        eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.FireEvent() { AttackType = AttackType.BigAttackEnd, });
                        ECSHelper.Instance.ManaReduceStash.Remove(entity);
                    }
                }
            }
        }
    }
}
