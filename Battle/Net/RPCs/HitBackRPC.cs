using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.States;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 怪物发起的击退RPC
        /// </summary>
        [TargetRpc]
        public void MonsterHitBackRPC(NetworkConnection connection, float distance, AnimationCurve speedCurve, float duration, Vector3 direction, BehitType addType, float knockbackTime)
        {
            if (speedCurve == null) return;

            var element = this;
            var entity = element.Entity;
            if (ECSHelper.Instance.DieTagStash.Has(entity)) return;
            if (!ECSHelper.Instance.BeHitBackStash.Has(entity))
            {
                ref var comp = ref ECSHelper.Instance.BeHitBackStash.Add(entity);
                comp.Distance = distance;
                comp.Duration = duration;
                comp.SpeedCurve = speedCurve;
                comp.Direction = direction;
                comp.StartTime = Time.time;
                comp.CurrentDistance = 0;
                comp.KnockbackTime = knockbackTime;

                var changedState = element.Hsm.ChangeState(EStates.KNOCKBACK);
                if (changedState != EStates.KNOCKBACK)
                {
                    ECSHelper.Instance.BeHitBackStash.Remove(entity);
                }
            }
            else
            {
                ref var comp = ref ECSHelper.Instance.BeHitBackStash.Get(entity);

                switch (addType)
                {
                    case BehitType.OnlyOne:
                        break;

                    case BehitType.Replace:
                        comp.CurrentDistance = 0;
                        comp.SpeedCurve = speedCurve;
                        comp.Distance = distance;
                        comp.Duration = duration;
                        comp.Direction = direction;
                        comp.StartTime = Time.time;
                        comp.KnockbackTime = knockbackTime;
                        break;

                    case BehitType.Add:
                        comp.Distance += distance;
                        comp.SpeedCurve = speedCurve; // 使用新的动画曲线

                        if (comp.Duration < duration)
                        {
                            comp.Duration = duration;
                        }

                        comp.StartTime = Time.time;
                        comp.Direction = direction;
                        comp.KnockbackTime = knockbackTime;
                        break;
                }
            }
        }
    }
}
