using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.HurtHud;
using QkFramework.Systems.HurtHud;
using Scellecs.Morpeh;
using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle.ECS
{
    public static class Extensions
    {
        /// <summary>
        /// 销毁
        /// </summary>
        /// <param name="entity"></param>
        public static void Destroy(this Entity entity)
        {
            var world = World.Default;
            if (!world.IsDisposed(entity))
            {
                world.RemoveEntity(entity);
            }
        }

        /// <summary>
        /// Entity 是否还存在，未被销毁
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static bool IsAlive(this Entity entity)
        {
            return entity.Id != 0 && World.Default != null && !World.Default.IsDisposed(entity);
        }


        /// <summary>
        /// 获取属性 float
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="numericType"></param>
        /// <returns></returns>
        public static float GetAttributeAsFloat(this Entity entity, AttributesType numericType)
        {
            return GetAttributeByKey(entity, (int)numericType) * 0.0001f;
        }

        /// <summary>
        /// 获取属性 int
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="numericType"></param>
        /// <returns></returns>
        public static int GetAttributeAsInt(this Entity entity, AttributesType numericType)
        {
            return GetAttributeByKey(entity, (int)numericType);
        }

        /// <summary>
        /// 设置属性
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="nt"></param>
        /// <param name="value"></param>
        private static void SetAttribute(this Entity entity, AttributesType nt, float value)
        {
            if (!ECSHelper.Instance.NumericStash.Has(entity))
            {
                QUnity.Logger.LogError($"Entity {entity.Id} does not have NumericComponent.");
                return;
            }

            ref var comp = ref ECSHelper.Instance.NumericStash.Get(entity);
            var r = (int)(value * 10000);
            if (nt <= AttributesType.Max) return;
            int v = GetAttributeByKey(entity, (int)nt);
            if (v == r)
            {
                return;
            }

            comp.numericDic[(int)nt] = r;
            FreshAttribute(entity, nt);
        }

        /// <summary>
        /// 设置属性
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="nt"></param>
        /// <param name="value"></param>
        private static void SetAttribute(this Entity entity, AttributesType nt, int value)
        {
            if (!ECSHelper.Instance.NumericStash.Has(entity))
            {
                QUnity.Logger.LogError($"Entity {entity.Id} does not have NumericComponent.");
                return;
            }

            ref var comp = ref ECSHelper.Instance.NumericStash.Get(entity);

            if (nt <= AttributesType.Max) return;
            int v = GetAttributeByKey(entity, (int)nt);
            if (v == value)
            {
                return;
            }

            comp.numericDic[(int)nt] = value;
            FreshAttribute(entity, nt);
        }

        private static int GetAttributeByKey(this Entity entity, int key)
        {
            if (!ECSHelper.Instance.NumericStash.Has(entity))
            {
                QUnity.Logger.LogError($"Entity {entity.Id} does not have NumericComponent.");
                return -1;
            }

            var comp = ECSHelper.Instance.NumericStash.Get(entity);
            return comp.numericDic.GetValueOrDefault(key, -1);
        }

        private static int FreshAttribute(this Entity entity, AttributesType numericType, bool dispatchEvent = true)
        {
            if (!ECSHelper.Instance.NumericStash.Has(entity))
            {
                QUnity.Logger.LogError($"Entity {entity.Id} does not have NumericComponent.");
                return -1;
            }

            ref var comp = ref ECSHelper.Instance.NumericStash.Get(entity);

            int result = -1;
            if (numericType > AttributesType.Max)
            {
                return result;
            }

            int final = (int)numericType;
            int bas = final * 10 + 1;
            int add = final * 10 + 2;
            int pct = final * 10 + 3;
            int finalAdd = final * 10 + 4;
            int finalPct = final * 10 + 5;
            result = comp.numericDic[final] =
                Mathf.CeilToInt(
                    ((comp.numericDic[bas] + comp.numericDic[add]) * (1 + comp.numericDic[pct] * 0.0001f) +
                     comp.numericDic[finalAdd]) * (1 + comp.numericDic[finalPct] * 0.0001f));
            if (dispatchEvent && ECSHelper.Instance.EventStash.Has(entity))
            {
                var eventDispatcher = ECSHelper.Instance.EventStash.Get(entity);
                eventDispatcher.dispatcher.Publish(null,
                    new EntityEventMessageDefine.NumericChangeEvent()
                    {
                        Entity = entity,
                        Type = numericType,
                        Value = result
                    });
            }

            return result;
        }


        /// <summary>
        /// 初始化属性
        /// </summary>
        /// <param name="element"></param>
        /// <param name="properties">用于 | 分隔的属性</param>
        public static void InitProperties(this Entity element, string[] properties)
        {
            var attributes = new Dictionary<int, int>();
            for (int i = 0; i < properties.Length; i++)
            {
                var v = properties[i].Split('_');
                int type = int.Parse(v[0]);
                int value = int.Parse(v[1]);
                attributes.Add(type, value);
            }

            if (attributes.Count > 0)
                InitProperties(element, attributes);
        }

        public static void InitProperties(this Entity element, Dictionary<int, int> attributes)
        {
            InitProperties(element, attributes, AttributesType.AngularVelocityF);
            InitProperties(element, attributes, AttributesType.Hp);
            InitProperties(element, attributes, AttributesType.MaxHp);
            InitProperties(element, attributes, AttributesType.GlobalAtkF);
            InitProperties(element, attributes, AttributesType.NormalAtkF);
            InitProperties(element, attributes, AttributesType.RootlessAtkF);
            InitProperties(element, attributes, AttributesType.RootsAtkF);
            InitProperties(element, attributes, AttributesType.GlobalRootlessAtkF);
            InitProperties(element, attributes, AttributesType.GlobalRootsAtkF);
            InitProperties(element, attributes, AttributesType.MoveF);
            InitProperties(element, attributes, AttributesType.AccF);
            InitProperties(element, attributes, AttributesType.CritF);
            InitProperties(element, attributes, AttributesType.CritDamageF);
            InitProperties(element, attributes, AttributesType.AtkSpeedF);
            InitProperties(element, attributes, AttributesType.SkillCdF);
            InitProperties(element, attributes, AttributesType.VertigoBlock);
            InitProperties(element, attributes, AttributesType.VertigoBlockMax);
            InitProperties(element, attributes, AttributesType.VertigoReduceF);
            InitProperties(element, attributes, AttributesType.ReducedDamageF);
            InitProperties(element, attributes, AttributesType.EvaF);
            InitProperties(element, attributes, AttributesType.CritDefF);
            InitProperties(element, attributes, AttributesType.VertigoIncreaseF);
            InitProperties(element, attributes, AttributesType.VertigoDefF);
            InitProperties(element, attributes, AttributesType.BeControlDefF);
            InitProperties(element, attributes, AttributesType.Mana);
            InitProperties(element, attributes, AttributesType.ManaMax);
            InitProperties(element, attributes, AttributesType.ManaIncreaseF);
            InitProperties(element, attributes, AttributesType.ExpUpF);
            InitProperties(element, attributes, AttributesType.CoinUpF);
            InitProperties(element, attributes, AttributesType.NormalAtk);
            InitProperties(element, attributes, AttributesType.Attenuation);
            InitProperties(element, attributes, AttributesType.HealthVialCurrentNum);
            InitProperties(element, attributes, AttributesType.HealthVialMaxNum);
            InitProperties(element, attributes, AttributesType.HVRTotalPercentF);
            InitProperties(element, attributes, AttributesType.HVRTotalSpeedF);
            InitProperties(element, attributes, AttributesType.VertigoReduce);
            InitProperties(element, attributes, AttributesType.Shield);

            //判断最大血量
            if (element.GetIntProperty(AttributesType.Hp) > element.GetIntProperty(AttributesType.MaxHp))
            {
                element.SetIntProperty(AttributesType.HpBase, element.GetIntProperty(AttributesType.MaxHp));
            }

            //判断最大Mana
            if (element.GetIntProperty(AttributesType.Mana) > element.GetIntProperty(AttributesType.ManaMax))
            {
                element.SetIntProperty(AttributesType.ManaBase, element.GetIntProperty(AttributesType.ManaMax));
            }

            //判断最大HealthVial
            if (element.GetIntProperty(AttributesType.HealthVialCurrentNum) >
                element.GetIntProperty(AttributesType.HealthVialMaxNum))
            {
                element.SetIntProperty(AttributesType.HealthVialCurrentNum,
                    element.GetIntProperty(AttributesType.HealthVialMaxNum));
            }
        }

        /// <summary>
        /// 增加没有的属性
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="attributes"></param>
        /// <param name="type"></param>
        public static void AddProperties(this Entity entity, Dictionary<int, int> attributes,
            AttributesType type)
        {
            InitProperties(entity, attributes, type);
        }

        private static void InitProperties(Entity entity, Dictionary<int, int> attributes,
            AttributesType numericType)
        {
            if (numericType > AttributesType.Max)
            {
                return;
            }

            int final = (int)numericType;
            int bas = final * 10 + 1;
            int add = final * 10 + 2;
            int pct = final * 10 + 3;
            int finalAdd = final * 10 + 4;
            int finalPct = final * 10 + 5;

            int bv = attributes.TryGetValue(bas, out var basValue) ? basValue : 0;
            int av = attributes.TryGetValue(add, out var addValue) ? addValue : 0;

            if (numericType == AttributesType.Hp || numericType == AttributesType.MaxHp)
            {
                //转换
                bv += av;
                av = 0;
            }

            entity.SetAttribute((AttributesType)bas, bv);
            entity.SetAttribute((AttributesType)add, av);
            entity.SetAttribute((AttributesType)pct, attributes.TryGetValue(pct, out var pctValue) ? pctValue : 0);
            entity.SetAttribute((AttributesType)finalAdd,
                attributes.TryGetValue(finalAdd, out var finalAddValue) ? finalAddValue : 0);
            entity.SetAttribute((AttributesType)finalPct,
                attributes.TryGetValue(finalPct, out var finalPctValue) ? finalPctValue : 0);

            entity.FreshAttribute(numericType, false);
        }

        /// <summary>
        /// 添加属性值
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <param name="changeType"></param>
        public static int AddPropertie(this Entity entity, AttributesType type, int value)
        {
            if (type > AttributesType.Max)
            {
                if (!ECSHelper.Instance.NumericStash.Has(entity))
                {
                    QUnity.Logger.LogError($"Entity {entity.Id} does not have NumericComponent.");
                    return -1;
                }

                ref var comp = ref ECSHelper.Instance.NumericStash.Get(entity);
                var a = comp[type];
                comp.numericDic[(int)type] = a + value;
                return entity.FreshAttribute((AttributesType)((int)type / 10));
            }

            return -1;
        }

        /// <summary>
        /// 获取属性（int）
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static int GetIntProperty(this Entity entity, AttributesType type)
        {
            return entity.GetAttributeAsInt(type);
        }

        /// <summary>
        /// 设置基础属性值
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="type"></param>
        /// <param name="value"></param>
        public static void SetIntProperty(this Entity entity, AttributesType type, int value)
        {
            entity.SetAttribute(type, value);
            entity.FreshAttribute(AttributesType.Hp);
        }


        /// <summary>
        /// 获取属性
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static float GetFloatProperty(this Entity entity, AttributesType type)
        {
            return entity.GetAttributeAsFloat(type);
        }

        /// <summary>
        /// copy属性值
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="other"></param>
        /// <param name="numericType"></param>
        public static void CopyFrom(this Entity entity, Entity other, AttributesType numericType)
        {
            if (numericType > AttributesType.Max)
            {
                return;
            }

            int final = (int)numericType;
            int bas = final * 10 + 1;
            int add = final * 10 + 2;
            int pct = final * 10 + 3;
            int finalAdd = final * 10 + 4;
            int finalPct = final * 10 + 5;

            entity.SetAttribute((AttributesType)bas, other.GetAttributeAsInt((AttributesType)bas));
            entity.SetAttribute((AttributesType)add, other.GetAttributeAsInt((AttributesType)add));
            entity.SetAttribute((AttributesType)pct, other.GetAttributeAsInt((AttributesType)pct));
            entity.SetAttribute((AttributesType)finalAdd, other.GetAttributeAsInt((AttributesType)finalAdd));
            entity.SetAttribute((AttributesType)finalPct, other.GetAttributeAsInt((AttributesType)finalPct));
            entity.FreshAttribute(numericType, false);
        }

        #region HP & MaxHp

        /// <summary>
        /// 修改血量
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddHp(this Entity entity, int value)
        {
            var hp = entity.GetIntProperty(AttributesType.Hp);
            if (hp == 0) return 0; //已死亡,不继续执行
            hp += value;
            if (hp <= 0)
            {
                hp = 0;
            }
            else if (hp > entity.GetIntProperty(AttributesType.MaxHp))
            {
                hp = entity.GetIntProperty(AttributesType.MaxHp);
            }

            entity.SetAttribute(AttributesType.HpBase, hp);
            entity.FreshAttribute(AttributesType.Hp);
            return hp;
        }

        /// <summary>
        /// 修改最大血量
        /// </summary>
        /// <param name="element"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddMaxHp(this Entity element, int value)
        {
            var maxHp = element.GetIntProperty(AttributesType.MaxHp);
            maxHp += value;
            if (maxHp <= 0)
            {
                maxHp = 0;
            }

            element.SetAttribute(AttributesType.MaxHpBase, maxHp);
            element.FreshAttribute(AttributesType.MaxHp);

            int hp = element.GetIntProperty(AttributesType.Hp);
            if (hp > maxHp)
            {
                //修改当前血量值
                element.AddHp(maxHp - hp);
            }
            else if (value > 0)
            {
                element.AddHp(value);
            }

            return maxHp;
        }

        #endregion

        #region Shield

        /// <summary>
        /// 添加护盾值
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddShield(this Entity entity, int value)
        {
            var shield = entity.GetIntProperty(AttributesType.Shield);
            var hpMax = entity.GetIntProperty(AttributesType.MaxHp);
            shield += value;
            if (shield <= 0)
            {
                shield = 0;
            }

            if (shield >= hpMax)
            {
                shield = hpMax;
            }

            entity.SetAttribute(AttributesType.ShieldBase, shield);
            entity.FreshAttribute(AttributesType.Shield);
            return shield;
        }

        #endregion

        #region Mana & MaxMana

        /// <summary>
        /// 添加神仙Mana
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddMana(this Entity entity, int value)
        {
            var mana = entity.GetIntProperty(AttributesType.Mana);
            mana += value;
            if (mana <= 0)
            {
                mana = 0;
            }
            else if (mana > entity.GetIntProperty(AttributesType.ManaMax))
            {
                mana = entity.GetIntProperty(AttributesType.ManaMax);
            }

            entity.SetAttribute(AttributesType.ManaBase, mana);
            entity.FreshAttribute(AttributesType.Mana);
            return mana;
        }

        /// <summary>
        /// 修改神像MaxMana
        /// </summary>
        /// <param name="element"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddMaxMana(this Entity element, int value)
        {
            var maxMana = element.GetIntProperty(AttributesType.ManaMax);
            maxMana += value;
            if (maxMana <= 0)
            {
                maxMana = 0;
            }

            element.SetAttribute(AttributesType.ManaMaxBase, maxMana);
            element.FreshAttribute(AttributesType.ManaMax);

            int mana = element.GetIntProperty(AttributesType.Mana);
            if (mana > maxMana)
            {
                //修改当前Mana
                element.AddMana(maxMana - mana);
            }
            else if (value > 0)
            {
                element.AddMana(value);
            }

            return maxMana;
        }

        #endregion

        #region HealthVial & MaxHealthVial

        /// <summary>
        /// 添加血瓶数量
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddHealthVial(this Entity entity, int value)
        {
            var hv = entity.GetIntProperty(AttributesType.HealthVialCurrentNum);
            hv += value;
            if (hv <= 0)
            {
                hv = 0;
            }
            else if (hv > entity.GetIntProperty(AttributesType.HealthVialMaxNum))
            {
                hv = entity.GetIntProperty(AttributesType.HealthVialMaxNum);
            }

            entity.SetAttribute(AttributesType.HealthVialCurrentNumBase, hv);
            entity.FreshAttribute(AttributesType.HealthVialCurrentNum);
            return hv;
        }

        /// <summary>
        /// 修改血瓶最大数量
        /// </summary>
        /// <param name="element"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddMaxHealthVial(this Entity element, int value)
        {
            var maxHV = element.GetIntProperty(AttributesType.HealthVialMaxNum);
            maxHV += value;
            if (maxHV <= 0)
            {
                maxHV = 0;
            }

            element.SetAttribute(AttributesType.HealthVialMaxNumBase, maxHV);
            element.FreshAttribute(AttributesType.HealthVialMaxNum);

            int hv = element.GetIntProperty(AttributesType.HealthVialCurrentNum);
            if (hv > maxHV)
            {
                //修改当前血瓶
                element.AddHealthVial(maxHV - hv);
            }
            else if (value > 0)
            {
                element.AddHealthVial(value);
            }

            return maxHV;
        }

        #endregion

        #region Vizziness

        /// <summary>
        /// 修改眩晕值
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int AddVizziness(this Entity entity, int value)
        {
            var v = entity.GetIntProperty(AttributesType.VertigoBlock);
            v += value;
            if (v <= 0)
            {
                v = 0;
            }
            else if (v > entity.GetIntProperty(AttributesType.VertigoBlockMax))
            {
                v = entity.GetIntProperty(AttributesType.VertigoBlockMax);
            }

            entity.SetAttribute(AttributesType.VertigoBlockBase, v);
            entity.FreshAttribute(AttributesType.VertigoBlock);
            return v;
        }

        #endregion

        #region Money

        /// <summary>
        /// 添加货币
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="type"></param>
        /// <param name="addValue"></param>
        /// <returns></returns>
        public static int AddMoney(this Entity entity, MoneyType type, int addValue)
        {
            return entity.AddMoney((int)type, addValue);
        }

        /// <summary>
        /// 添加货币
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="type"></param>
        /// <param name="addValue"></param>
        /// <returns></returns>
        public static int AddMoney(this Entity entity, int type, int addValue)
        {
            int r = 0;
            int oldV = 0;
            if (addValue == 0) return r;

            ref var moneyComp = ref !ECSHelper.Instance.MoneyStash.Has(entity)
                ? ref ECSHelper.Instance.MoneyStash.Add(entity)
                : ref ECSHelper.Instance.MoneyStash.Get(entity);

            if (moneyComp.MoneyNum == null) moneyComp.MoneyNum = new();
            var moneyType = (MoneyType)type;
            if (moneyComp.MoneyNum.ContainsKey(moneyType))
            {
                oldV = moneyComp.MoneyNum[moneyType];
                int v = oldV + addValue;
                r = moneyComp.MoneyNum[moneyType] = Mathf.Max(0, v);
            }
            else if (addValue > 0)
            {
                r = addValue;
                moneyComp.MoneyNum.Add(moneyType, addValue);
            }

            if (ECSHelper.Instance.EventStash.Has(entity))
            {
                ECSHelper.Instance.EventStash.Get(entity).dispatcher.Publish(null,
                    new EntityEventMessageDefine.MoneyChangeEvent()
                    {
                        Type = type,
                        OldValue = oldV,
                        NewValue = r
                    });
            }

            return r;
        }

        #endregion
    }
}
