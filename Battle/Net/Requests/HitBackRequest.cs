using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.FlowNodes.Actions;
using NXII.Battle.States;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        [Command]
        public void HitBackRequest(uint networkId, float distance, AnimationCurve speedCurve, float duration, Vector3 direction, BehitType addType, float knockbackTime)
        {
            if (speedCurve == null)
            {
                QUnity.Logger.LogError("HitBackRequest: speedCurve is null, aborting request");
                return;
            }

            if (speedCurve.keys == null || speedCurve.keys.Length == 0)
            {
                QUnity.Logger.LogError("HitBackRequest: speedCurve has no keys, aborting request");
                return;
            }

            if (NetworkServer.spawned.TryGetValue(networkId, out var identity))
            {
                var element = identity.GetComponent<IElement>();
                if (element == null)
                {
                    QUnity.Logger.LogError($"CMD_HitBack: Element not found for NetworkId {networkId}");
                    return;
                }

                var entity = element.Entity;
                if (ECSHelper.Instance.DieTagStash.Has(entity)) return;
                if (!ECSHelper.Instance.NavMeshAgentStash.Has(entity)) return;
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
                            comp.SpeedCurve = speedCurve;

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
            else
            {
                QUnity.Logger.LogError($"CMD_HitBack: Target Entity not found for NetworkId {networkId}");
            }
        }
    }
}
