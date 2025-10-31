using System.Collections.Generic;
using System.Linq;
using NXII.Battle.RandomPool.AwardPool;
using NXII.Battle.RandomPool.NXII.Battle.RandomPool;
using NXII.Configs;
using NXII.DB;
using NXII.MapEditor;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;

namespace NXII.Battle.RandomPool
{
    public class PlayerRandomPoolControl
    {
        public SoulEquipRandomManager SoulEquipRandom { get; private set; } = new SoulEquipRandomManager();
        public WeaponRandomManager WeaponRandom { get; private set; } = new WeaponRandomManager();
        public AwardPoolManager AwardPoolRandom { get; private set; } = new AwardPoolManager();
        public AreaCommonAwardRandom AreaCommonAwardRandom { get; private set; } = new AreaCommonAwardRandom();
        public EquipAttrPool EquipAttrPool { get; private set; } = new EquipAttrPool();

        [Inject] private IMDBSystem MdbSystem { get; set; }

        public void OnInit()
        {
            // 初始化灵魂配件随机池
            SoulEquipRandom.OnInit((int)Quality.Max - 1);
            var configs = QUnity.That.Get<IMDBSystem>().GetTable<SoulEquip>().Rows;
            foreach (var config in configs)
            {
                SoulEquipRandom.AddItem(config);
            }

            // 初始化武器随机池
            WeaponRandom.OnInit((int)Quality.Max - 1);
            var weaponConfigs = QUnity.That.Get<IMDBSystem>().GetTable<Weapon>().Rows;
            foreach (var config in weaponConfigs)
            {
                WeaponRandom.AddItem(config);
            }

            // 初始化奖励池
            AwardPoolRandom.OnInit();
            var awardPoolConfigs = QUnity.That.Get<IMDBSystem>().GetTable<Configs.AwardPool>().Rows;
            foreach (var config in awardPoolConfigs)
            {
                this.AwardPoolRandom.AddItem(config);
            }

            // 初始化装备属性随机池
            EquipAttrPool.OnInit(QUnity.That.Get<IMDBSystem>().GetTable<EquipAttr>().Rows);
        }

        public List<AwardInfo> DrawOneAward(int poolId)
        {
            var awardPoolConfig = this.AwardPoolRandom.DrawOne(poolId);
            if (awardPoolConfig == null)
            {
                return null;
            }

            // 深拷贝
            var awardInfos = new List<AwardInfo>();
            foreach (var awardInfo in awardPoolConfig.AwardInfos)
            {
                awardInfos.Add(new AwardInfo()
                {
                    AwardType = (AwardType)awardInfo.AwardType,
                    ID = awardInfo.ID,
                    Count = awardInfo.Count,
                });
            }

            return awardInfos;
        }
    }
}
