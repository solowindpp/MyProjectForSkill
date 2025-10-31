using NXII.Battle.ECS.Components;
using NXII.MapEditor;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class PingPongMoveSystem : UpdateSystem
    {
        private Filter _filter;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<PingPongMoveComponent>().Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in this._filter)
            {
                if (entity.Id == 0) continue;
                ref var comp = ref ECSHelper.Instance.PingPongMoveStash.Get(entity);
                if (comp.Step == PingPongSetp.Back)
                {
                    this.OnBackMove(entity);
                }
                else
                {
                    this.OnFowardMove(entity);
                }
            }
        }

        private void OnBackMove(Entity entity)
        {
            ref var ppComp = ref ECSHelper.Instance.PingPongMoveStash.Get(entity);
            ref var posComp = ref ECSHelper.Instance.PositionStash.Get(entity);
            if (ppComp.BackDir == Vector3.zero)
            {
                var targetPosComp = ECSHelper.Instance.PositionStash.Get(ppComp.Target);
                ppComp.BackDir = (posComp.position - targetPosComp.position).normalized;
                ppComp.BackDir.y = 0.1f;
            }

            var dis = ppComp.Speed * Time.deltaTime * 0.5f;
            var backVector = dis * ppComp.BackDir;
            ppComp.NowBackDistance += dis;
            posComp.position += backVector;
            if (ppComp.NowBackDistance >= ppComp.BackDistance)
            {
                ppComp.Step = PingPongSetp.Foward;
            }
        }

        private void OnFowardMove(Entity entity)
        {
            ref var ppComp = ref ECSHelper.Instance.PingPongMoveStash.Get(entity);
            var targetPosComp = ECSHelper.Instance.PositionStash.Get(ppComp.Target);
            var targetPosition = targetPosComp.position;
            targetPosition.y = 0.5f;

            ref var posComp = ref ECSHelper.Instance.PositionStash.Get(entity);
            var position = posComp.position;

            //先移动
            Vector3 dir = (targetPosition - position).normalized;
            float speed = ppComp.Speed + ppComp.Acceleration * (Time.time - ppComp.StartTime);
            position = posComp.position += dir * Time.deltaTime * speed;
            position.y = 0.5f;
            //再判断是否到达
            Vector3 targetDir = (targetPosition - position).normalized;
            if (Vector3.Dot(targetDir, dir) < 0)
            {
                if (ECSHelper.Instance.DropItemTagStash.Has(entity))
                {
                    //DropItem
                    var itemTypeComp = ECSHelper.Instance.ItemTypeStash.Get(entity);
                    switch (itemTypeComp.type)
                    {
                        case ItemType.Money:
                            var moneyComp = ECSHelper.Instance.MoneyStash.Get(entity);
                            if (ECSHelper.Instance.PlayerTagStash.Has(ppComp.Target))
                            {
                                // foreach (var keyValue in moneyComp.MoneyNum)
                                // {

                                //     var key = keyValue.Key;
                                //     var value = keyValue.Value;
                                //     ppComp.Target.AddMoney(key, value);
                                // }

                                var playerView = ECSHelper.Instance.ViewStash.Get(ppComp.Target).View as Player;
                                if (playerView != null)
                                {
                                    foreach (var keyValue in moneyComp.MoneyNum)
                                    {
                                        playerView.PlayerChangeMoney(keyValue.Key, keyValue.Value);
                                    }

                                    playerView.Server_RemoveItem(entity);
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}
