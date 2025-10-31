using System.Collections.Generic;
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
        [Server]
        public void Server_ShareSoulEquip(Entity itemEntity)
        {
            // 修改服务器上ECS的数据
            ref var comp = ref ECSHelper.Instance.SoulEquipDataStash.Get(itemEntity);
            comp.Data.Info.IsShared = !comp.Data.Info.IsShared;

            // 修改Item脚本上的同步数据，同步到所有Client
            var viewComp = ECSHelper.Instance.ViewStash.Get(itemEntity);
            (viewComp.View as Item).IsShared = comp.Data.Info.IsShared;
        }

        /// <summary>
        /// 指定ID的情况下创建一个灵魂配件掉落物,没有随机数据
        /// </summary>
        /// <param name="equipId"></param>
        /// <param name="position"></param>
        [Server]
        private void Server_CreateNewSoulEquipItem(int equipId, Vector3 position)
        {
            var equipData = EquipID2Data(equipId);
            this.Server_CreateSoulEquipItem(equipData, position);
        }

        /// <summary>
        /// 创建一个灵魂配件掉落物,已经有灵魂配件数据的情况下
        /// </summary>
        /// <param name="equipData"></param>
        /// <param name="position"></param>
        [Server]
        private void Server_CreateSoulEquipItem(SoulEquipData equipData, Vector3 position)
        {
            var prefab = NetworkManager.singleton.spawnPrefabs.Find(prefab => prefab.name == "Item");
            var go = Instantiate(prefab);

            go.SetActive(false);
            var item = go.GetComponent<Item>();
            item.SetSoulEquip(equipData, position);
            go.SetActive(true);

            NetworkServer.Spawn(go);

            // 记录掉落
            ref var recordComp = ref ECSHelper.Instance.PlayerRecordStash.Get(this.Entity);
            recordComp.DropEquipCount[0]++;
            recordComp.DropEquipCount[(int)equipData.Config.Quality]++;
        }

        //-----------------------------------------------------------------------------------------
        private SoulEquipData EquipID2Data(int soulEquipID)
        {
            var config = MdbSystem.GetTable<SoulEquip>().Rows.Find(c => c.ID == soulEquipID);
            if (config == null)
            {
                QUnity.Logger.LogError($"SoulEquip config not found for ID: {soulEquipID}");
                return null;
            }

            var qualityConfig = MdbSystem.GetTable<Configs.Quality>().Rows.Find(c => c.ID == config.Quality);
            if (qualityConfig == null)
            {
                QUnity.Logger.LogError($"Quality config not found for ID: {config.Quality}");
                return null;
            }

            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            var randSubArrt = randComp.Control.EquipAttrPool.RandAttr(config.MainTag, config.SubTag, config.Quality,
                qualityConfig.EquipSubAttrCount);
            var info = new SoulEquipInfo()
            {
                ConfigID = config.ID,
                EquipTypeID = (int)SoulEquipMainAttrType.None,
                RandAttributes = randSubArrt,
                Owner = this.PlayerId,
                IsShared = false
            };
            return new SoulEquipData(info);
        }

        private AwardInfo RandEquip(int quality)
        {
            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            var equipID = randComp.Control.SoulEquipRandom.DrawOne(quality);
            var soulData = this.EquipID2Data(equipID);
            if (soulData == null)
            {
                return null;
            }

            var awardInfo = new AwardInfo();
            awardInfo.AwardType = AwardType.SoulEquip;
            awardInfo.ID = equipID;
            awardInfo.Count = 1;
            awardInfo.SoulEquip = soulData;
            return awardInfo;
        }
    }
}
