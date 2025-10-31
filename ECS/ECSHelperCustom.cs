using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;

namespace NXII.Battle.ECS
{
    public partial class ECSHelper
    {
        private Filter _deadMonsterFilter;
        public Filter DeadMonsterFilter =>
            _deadMonsterFilter ??= World.Default.Filter.With<DieTag>().With<MonsterTag>().Build();

        public Filter _monsterFilter;
        public Filter MonsterFilter => _monsterFilter ??= World.Default.Filter.With<MonsterTag>().Build();

        private Filter _dropItemFilter;
        public Filter DropItemFilter =>
            _dropItemFilter ??= World.Default.Filter.With<DropItemTag>().Build();

        private Filter _bossFilter;
        public Filter BossFilter =>
            _bossFilter ??= World.Default.Filter.With<BossTag>().Build();

        private Filter _playerFilter;
        public Filter PlayerFilter =>
            _playerFilter ??= World.Default.Filter.With<PlayerTag>().Build();

        private Filter _effectFilter;
        public Filter EffectFilter =>
            _effectFilter ??= World.Default.Filter.With<EffectTag>().Build();

        private Filter _roomPlayerFilter;
        public Filter RoomPlayerFilter => _roomPlayerFilter ??= World.Default.Filter.With<RoomPlayerTag>().Build();

        private Filter _preCreateFilter;

        public Filter PreCreateFilter => _preCreateFilter ??= World.Default.Filter.With<PreCreateComponent>().Build();


        private Filter _monsterGroupFilter;

        public Filter MonsterGroupFilter => _monsterGroupFilter ??= World.Default.Filter.With<MonsterTag>().With<GroupComponent>().Build();
    }
}
