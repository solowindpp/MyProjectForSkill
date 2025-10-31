using System;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.FlowNodes.Actions;
using QkFramework;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NXII.Battle.Flows
{
    /// <summary>
    /// 判断目标死亡
    /// </summary>
    public sealed class BeforeHurtDieJudge : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            if (!data.Target.IsAlive())
            {
                //目标已经死亡
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// 判断目标无敌
    /// </summary>
    public sealed class BeforeHurtInvincibleJudge : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            if (ECSHelper.Instance.InvincibleStash.Has(data.Target))
            {
                //目标无敌
                data.IsNoHurt = true;
            }

            return true;
        }
    }

    /// <summary>
    /// 判断FullAttack 格挡
    /// </summary>
    public sealed class BeforeHurtFullAttackJudge : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            if (ECSHelper.Instance.BlockFullAttackStash.Has(data.Target))
            {
                data.IsNoHurt = true;
                var comp = ECSHelper.Instance.BlockFullAttackStash.Get(data.Target);
                try
                {
                    comp.OnBlock(data.Fire);
                    if (ECSHelper.Instance.EventStash.Has(data.Target))
                    {
                        ECSHelper.Instance.EventStash.Get(data.Target).dispatcher.Publish(
                            new EntityEventMessageDefine.BlockEvent()
                            {
                                FireEntity = data.Fire,
                            });
                    }
                }
                catch (Exception e)
                {
                    QUnity.Logger.LogError(e);
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 判断近战伤害格挡
    /// </summary>
    public sealed class BeforeMeleeAttackJudge : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            if (data.AttackMethod != AttackMethod.MeleeAttack) return true;
            if (ECSHelper.Instance.BlockMeleeAttackStash.Has(data.Target))
            {
                data.IsNoHurt = true;
                var comp = ECSHelper.Instance.BlockMeleeAttackStash.Get(data.Target);
                try
                {
                    comp.OnBlock(data.Fire);
                    if (ECSHelper.Instance.EventStash.Has(data.Target))
                    {
                        ECSHelper.Instance.EventStash.Get(data.Target).dispatcher.Publish(
                            new EntityEventMessageDefine.BlockEvent()
                            {
                                FireEntity = data.Fire,
                            });
                    }
                }
                catch (Exception e)
                {
                    QUnity.Logger.LogError(e);
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 判断近战伤害格挡
    /// </summary>
    public sealed class BeforeRangedAttackJudge : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            if (data.AttackMethod != AttackMethod.RangedAttack) return true;
            if (ECSHelper.Instance.BlockRangedAttackStash.Has(data.Target))
            {
                data.IsNoHurt = true;
                var comp = ECSHelper.Instance.BlockRangedAttackStash.Get(data.Target);
                try
                {
                    comp.OnBlock(data.Fire);
                    if (ECSHelper.Instance.EventStash.Has(data.Target))
                    {
                        ECSHelper.Instance.EventStash.Get(data.Target).dispatcher.Publish(
                            new EntityEventMessageDefine.BlockEvent()
                            {
                                FireEntity = data.Fire,
                            });
                    }
                }
                catch (Exception e)
                {
                    QUnity.Logger.LogError(e);
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 判断BlockAngle 格挡
    /// </summary>
    public sealed class BeforeHurtBlockAngleJudge : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            //判断是否有格挡
            if (data.Fire.IsAlive() && ECSHelper.Instance.BlockAngleStash.Has(data.Target) &&
                ECSHelper.Instance.RotationStash.Has(data.Target))
            {
                var comp = ECSHelper.Instance.BlockAngleStash.Get(data.Target);
                var targetRotationComp = ECSHelper.Instance.RotationStash.Get(data.Target);
                //判断攻击者和Target的角度 是否在格挡角度内
                var firePosition = ECSHelper.Instance.PositionStash.Get(data.Fire);
                var targetPosition = ECSHelper.Instance.PositionStash.Get(data.Target);
                var angle = Vector3.Angle(firePosition.position - targetPosition.position,
                    targetRotationComp.rotation * Vector3.forward);
                if (angle <= comp.Angle * 0.5f)
                {
                    data.IsNoHurt = true;
                    try
                    {
                        comp.OnBlock(data.Fire);
                        if (ECSHelper.Instance.EventStash.Has(data.Target))
                        {
                            ECSHelper.Instance.EventStash.Get(data.Target).dispatcher.Publish(
                                new EntityEventMessageDefine.BlockEvent()
                                {
                                    FireEntity = data.Fire,
                                });
                        }
                    }
                    catch (Exception e)
                    {
                        QUnity.Logger.LogError(e);
                    }
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 判断屏障
    /// </summary>
    public sealed class BeforeHurtBarrierJudge : IBeforeHurtFlow
    {
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
            if (ECSHelper.Instance.BarrierStash.Has(data.Target))
            {
                data.IsNoHurt = true;

                if (ECSHelper.Instance.BarrierHasBlockTagStash.Has(data.Target))
                {
                    var comp = ECSHelper.Instance.BarrierHasBlockTagStash.Get(data.Target);
                    try
                    {
                        comp.OnBlock(data.Fire);
                        if (ECSHelper.Instance.EventStash.Has(data.Target))
                        {
                            ECSHelper.Instance.EventStash.Get(data.Target).dispatcher.Publish(
                                new EntityEventMessageDefine.BlockEvent()
                                {
                                    FireEntity = data.Fire,
                                });
                        }
                    }
                    catch (Exception e)
                    {
                        QUnity.Logger.LogError(e);
                    }
                }
            }

            return true;
        }
    }

    /// <summary>
    /// 伤害计算
    /// </summary>
    public sealed class BeforeHurtCalculate : IBeforeHurtFlow
    {
        [Server]
        public bool OnBeforeHurt(ref BeforeHurtData data)
        {
#if UNITY_EDITOR
            if (ECSHelper.Instance.PlayerFilter.Has(data.Fire) && ECSHelper.Instance.ViewStash.Has(data.Fire))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(data.Fire);
                if (viewComp.View is Player { Super_Atk: true })
                {
                    data.Hurt = 9999999;
                    return true;
                }
            }
#endif

            if (data.Fire.IsAlive())
            {
                if (data.IsNoHurt)
                {
                    data.Hurt = 0;
                }
                else if (data.OnlyUseBaseAtk)
                {
                    data.Hurt = data.AtkAddition;
                }
                else
                {
                    var atk = 0;
                    atk += data.AtkAddition;
                    var crit = data.Fire.GetFloatProperty(AttributesType.CritF);
                    crit += data.CritAddition;
                    var critDamange = data.Fire.GetFloatProperty(AttributesType.CritDamageF);
                    critDamange += data.CritDamageAddition;
                    ref var cvComp = ref ECSHelper.Instance.FloatingCoefficientStash.Get(data.Fire);
                    var targetDef = data.Target.GetFloatProperty(AttributesType.ReducedDamageF);

                    if (ECSHelper.Instance.PlayerTagStash.Has(data.Fire))
                    {
                        //攻击者是玩家
                        float h = atk;
                        h *= (1 - targetDef);
                        if (data.CanCrit)
                        {
                            if (data.HurtType == HurtType.Direct && ECSHelper.Instance.BackTargetCritStash.Has(data.Fire))
                            {
                                //继续判断是否在目标身后，通过向量判断
                                if (BattleGlobal.Instance.IsFireBehindTarget(data.Fire, data.Target))
                                {
                                    crit = 100; // 背后攻击必定暴击
                                }
                            }

                            data.IsCrit = Random.Range(1, 101) <= crit;
                            float critV = data.IsCrit ? critDamange : 1;
                            h *= critV;
                        }

                        data.Hurt = (int)h;
                    }
                    else if (ECSHelper.Instance.MonsterTagStash.Has(data.Fire))
                    {
                        //攻击者是怪或boss
                        float cv = cvComp.GetCoefficient();
                        var levelComp = ECSHelper.Instance.LevelStash.Get(data.Fire);
                        var lv = levelComp.Lv;
                        var x = data.Fire.GetFloatProperty(AttributesType.RootsAtkF);
                        var y = data.Fire.GetFloatProperty(AttributesType.RootlessAtkF);
                        var faithTypeComp = ECSHelper.Instance.FaithTypeStash.Get(data.Fire);
                        var bf = BattleFormula.Instance.MonsterFaithAddition(faithTypeComp.FaithType, x, y);
                        data.Hurt = (data.HurtType != HurtType.Dot && data.HurtType != HurtType.DerivedDot)
                            ? BattleFormula.Instance.MonsterHurt(atk, cv, lv, bf, crit, critDamange, targetDef,
                                out data.IsCrit)
                            : BattleFormula.Instance.MonsterDotHurt(atk, cv, lv, bf, targetDef);
                    }
                }
            }

            return true;
        }
    }
}
