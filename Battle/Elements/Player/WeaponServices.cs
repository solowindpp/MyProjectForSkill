using System.Collections.Generic;
using System.Linq;
using Mirror;
using NXII.Battle.ECS;
using NXII.Configs;
using NXII.DB;
using NXII.MapEditor;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 在自己的随机池中随机一个灵魂配件
        /// </summary>
        /// <returns></returns>
        // [Server]
        // private SoulEquipData Server_RandomWeapon()
        // {
        //     // 随机品质
        //     var quantity = Scenes.ChapterController.Instance.RandQuantity();
        //     var randomPoolComponent = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
        //     var soulEquipData = randomPoolComponent.Control.DrawOneWeapon(quantity);
        //     soulEquipData.Info.Owner = this.PlayerId;
        //     return soulEquipData;
        // }

        //--------------------------------------
        /// <summary>
        /// 指定ID的情况下创建一个武器掉落物,没有随机数据
        /// </summary>
        /// <param name="equipId"></param>
        /// <param name="position"></param>
        [Server]
        private void Server_CreateNewWeaponItem(int weaponID, Vector3 position)
        {
            var config = MdbSystem.GetTable<Weapon>().Rows.Find(c => c.ID == weaponID);
            if (config == null)
            {
                QUnity.Logger.LogError($"Weapon config not found for ID: {weaponID}");
                return;

            }

            // var qualityConfig = MdbSystem.GetTable<Configs.Quality>().Rows.Find(c => c.ID == config.Quality);
            // if (qualityConfig == null)
            // {
            //     QUnity.Logger.LogError($"Quality config not found for ID: {config.Quality}");
            //     return;
            // }

            // var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            // var randSubArrt = randComp.Control.EquipAttrPool.RandAttr(config, qualityConfig.EquipSubAttrCount);

            this.Server_CreateWeaponItem(weaponID, config.SubAttrID.ToList(), this.PlayerId, false, position);
        }

        /// <summary>
        /// 创建一个灵魂配件掉落物,已经有灵魂配件数据的情况下
        /// </summary>
        /// <param name="equipData"></param>
        /// <param name="position"></param>
        [Server]
        private void Server_CreateWeaponItem(int weaponID, List<int> randAttrs, string owner, bool isShared, Vector3 position)
        {
            var weaponData = new WeaponData(weaponID, randAttrs, owner, isShared);

            var prefab = NetworkManager.singleton.spawnPrefabs.Find(prefab => prefab.name == "Item");
            var go = Instantiate(prefab);

            go.SetActive(false);
            var item = go.GetComponent<Item>();
            item.SetWeapon(weaponData, position);
            go.SetActive(true);

            NetworkServer.Spawn(go);

            // 记录掉落
            ref var recordComp = ref ECSHelper.Instance.PlayerRecordStash.Get(this.Entity);
            recordComp.DropWeaponCount[0]++;
            recordComp.DropWeaponCount[(int)weaponData.Config.Quality]++;
        }


        private AwardInfo RandWeapon(int quality)
        {
            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            var weaponID = randComp.Control.WeaponRandom.DrawOne(quality);

            var config = MdbSystem.GetTable<Weapon>().Rows.Find(c => c.ID == weaponID);
            if (config == null)
            {
                QUnity.Logger.LogError($"Weapon config not found for ID: {weaponID}");
                return null;

            }
            var awardInfo = new AwardInfo();
            awardInfo.AwardType = AwardType.Weapon;
            awardInfo.ID = config.ID;
            awardInfo.Count = 1;
            awardInfo.RandAttrs = config.SubAttrID.ToList();
            return awardInfo;
        }
    }
}
