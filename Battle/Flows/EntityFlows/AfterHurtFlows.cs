using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework.Systems.HurtHud;
using UnityEngine;

namespace NXII.Battle.Flows
{
    /// <summary>
    /// 显示伤害飘字
    /// </summary>
    public sealed class AfterHurtShowHud : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            if (data.Hurt > 0 && ECSHelper.Instance.ViewStash.Has(data.Target))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(data.Target);
                if (viewComp.View is AvatarNetworkElementMover element)
                {
                    element.BeHit((int)(data.IsCrit ? HurtHudStyleType.FireAtkCrit : HurtHudStyleType.NormalAtk),
                        data.HurtType, data.Hurt);
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 死亡处理
    /// </summary>
    public sealed class AfterHurtDie : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            if (data.IsDie && ECSHelper.Instance.ViewStash.Has(data.Target))
            {
                return BattleGlobal.Instance.ToDie(data.Target);
            }

            return true;
        }
    }

    /// <summary>
    /// 眩晕值计算
    /// </summary>
    public sealed class AfterHurtDizziness : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            var target = data.Target;
            if (data.IsDie || !target.IsAlive()) return true;
            if (ECSHelper.Instance.CannotControlTagStash.Has(target)) return true; //处于霸体状态 不计算眩晕值
            if (data.Hurt > 0 && ECSHelper.Instance.DizzinessStash.Has(target))
            {
                ref var dizzinessComp = ref ECSHelper.Instance.DizzinessStash.Get(target);
                dizzinessComp.LastHurtTime = Time.time;

                if (data.DizzinessAddition != 0 && !dizzinessComp.InDizziness) //不在眩晕中
                {
                    var vertigoDef = target.GetFloatProperty(AttributesType.VertigoDefF);
                    //计算眩晕值
                    var dizziness =
                        BattleFormula.Instance.GetDizzinessValue(data.Hurt, data.DizzinessAddition, vertigoDef,
                            dizzinessComp.Index);
                    if (dizziness != 0)
                    {
                        target.AddVizziness(dizziness);
                    }
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 玩家连击统计
    /// </summary>
    public sealed class PlayerComboCount : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            if (!data.Fire.IsAlive()) return true;
            if (ECSHelper.Instance.PlayerComboStash.Has(data.Fire))
            {
                float nowTime = Time.time;
                ref var comboComp = ref ECSHelper.Instance.PlayerComboStash.Get(data.Fire);
                if (comboComp.LastAttackTime == 0 || nowTime - comboComp.LastAttackTime <= comboComp.ComboResetTime)
                {
                    comboComp.ComboCount++;
                    if (comboComp.ComboCount > comboComp.MaxComboCount)
                    {
                        comboComp.MaxComboCount = comboComp.ComboCount;
                    }

                    comboComp.LastAttackTime = nowTime;
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 被击状态切换
    /// </summary>
    public sealed class AfterHurtBehitEvent : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            if (data.Hurt > 0 && ECSHelper.Instance.ViewStash.Has(data.Target))
            {
                if (data.HurtType == HurtType.Dot || data.HurtType == HurtType.DerivedDot) return true;

                var viewComp = ECSHelper.Instance.ViewStash.Get(data.Target);
                if (viewComp.View is NetworkElement element)
                {
                    element.Hsm.ChangeState(EStates.BEHIT);
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 派发玩家的攻击事件
    /// </summary>
    public sealed class AfterHurtDispatchAttackHurtEvent : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            if (!data.Fire.IsAlive()) return true;
            if (data.HurtType == HurtType.Dot || data.HurtType == HurtType.DerivedDot) return true; //dot伤害不派发
            if (ECSHelper.Instance.PlayerTagStash.Has(data.Fire) && ECSHelper.Instance.EventStash.Has(data.Fire))
            {
                ECSHelper.Instance.EventStash.Get(data.Fire).dispatcher.Publish(
                    new EntityEventMessageDefine.AttackHurtEvent()
                    {
                        FireEntity = data.Fire,
                        TargetEntity = data.Target,
                        Damage = data.Hurt,
                        IsCrit = data.IsCrit,
                        TargetIsDie = data.IsDie,
                        IsBehead = false,
                        SkillType = data.SkillType
                    });
            }

            return true;
        }
    }

    /// <summary>
    /// 派发被击事件
    /// </summary>
    public sealed class AfterHurtDispatchBeHitEvent : IAfterHurtFlow
    {
        [Server]
        public bool OnAfterHurt(ref AfterHurtData data)
        {
            if (data.IsDie) return true;
            if (ECSHelper.Instance.EventStash.Has(data.Target))
            {
                ECSHelper.Instance.EventStash.Get(data.Target).dispatcher.Publish(
                    new EntityEventMessageDefine.BeHitEvent()
                    {
                        FireEntity = data.Fire,
                        Damage = data.Hurt,
                    });
            }

            return true;
        }
    }
}
