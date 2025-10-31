using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class DistanceWithPlayerSystem : UpdateSystem
    {
        private Filter _filter;
        private Filter _playerFilter;

        public override void OnAwake()
        {
            _filter = World.Filter.With<DistanceWithPlayerComponent>().With<PositionComponent>().Without<PlayerTag>()
                .Build();
            _playerFilter = World.Filter.With<PlayerTag>().With<PositionComponent>().Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            if (_filter.IsEmpty() || _playerFilter.IsEmpty())
            {
                return;
            }
            foreach (var entity in _filter)
            {
                ref var distanceComp = ref ECSHelper.Instance.DistanceWithPlayerStash.Get(entity);
                distanceComp.Distance.Clear();
                distanceComp.Player.Clear();
                var posComp= ECSHelper.Instance.PositionStash.Get(entity);
                foreach (var player in _playerFilter)
                {
                    distanceComp.Player.Add(player);
                    distanceComp.Distance.Add(Vector3.Distance(posComp.position, ECSHelper.Instance.PositionStash.Get(player).position));
                }
            }
        }
    }
}
