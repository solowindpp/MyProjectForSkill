using System;
using System.Collections.Generic;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.Scenes;
using NXII.Configs;
using NXII.MapEditor;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        [Server]
        public void Server_CreateMonster(int monsterId, string eventId, TransformInfo transformInfo,
            float outerRadius = 0f, float innerRadius = 0f, string groupKey = "", int groupIndex = 0,
            int groupTotalCount = 0)
        {
            var monsterConfig = this.MdbSystem.GetRow<MonsterConfig>(monsterId);
            if (monsterConfig == null)
            {
                QUnity.Logger.LogError($"Create Monster, Monster Config Not Found, Monster ID: {monsterId}");
                return;
            }

            var bronPos = transformInfo.Position;
            if (outerRadius > 0 || innerRadius > 0)
            {
                bronPos = RandPointHelper.Instance.GeneratePoint(transformInfo.Position, innerRadius, outerRadius);
            }

            var prefab = NetworkManager.singleton.spawnPrefabs.Find(prefab =>
                prefab.name == (monsterConfig.Type == (int)ElementType.Boss ? "Boss" : "Monster")
            );

            var go = Instantiate(prefab);
            go.SetActive(false);
            var monster = go.GetComponent<Monster>();
            // var monster = monsterConfig.Type == (int)ElementType.Boss ? go.GetComponent<Boss>() : go.GetComponent<Monster>();
            monster.transform.SetPositionAndRotation(Scenes.ChapterController.Instance.TransformAreaPoint(bronPos),
                Quaternion.Euler(transformInfo.Rotation));
            monster.transform.localScale = transformInfo.Scale;
            monster.MonsterId = monsterId;
            monster.EventID = eventId;
            monster.GroupKey = groupKey;
            monster.Index = groupIndex;
            monster.TotalCount = groupTotalCount;
            go.SetActive(true);
            QUnity.Logger.Log(
                $"Create Monster, Raw Position: {transformInfo.Position}, World Position: {monster.transform.position}, Local Position: {monster.transform.localPosition}"
            );
            NetworkServer.Spawn(go);
        }


        /// <summary>
        /// 这里必须是确切的奖励和坐标
        /// </summary>
        /// <param name="award"></param>
        /// <param name="pos"></param>
        [Server]
        private void Server_CreateAward(AwardInfo award, Vector3 pos)
        {
            switch (award.AwardType)
            {
                case AwardType.Money:
                    this.Server_CreateMoneyItem(award.ID, award.Count, pos);
                    break;
                case AwardType.SoulEquip:
                    if (award.SoulEquip == null)
                    {
                        QUnity.Logger.LogError($"CreateAward: SoulEquip Data Error, ID: {award.ID}");
                        return;
                    }
                    else
                    {
                        this.Server_CreateSoulEquipItem(award.SoulEquip, pos);
                    }
                    break;
                case AwardType.Weapon:
                    this.Server_CreateWeaponItem(award.ID, award.RandAttrs, this.PlayerId, false, pos);
                    break;
                default:
                    QUnity.Logger.LogError(
                        $"CreateAward: AwardType:{award.AwardType} 不支持的奖励类型");
                    break;
            }

            QUnity.Logger.Log(
                $"CreateAward: 掉落奖励: {award.AwardType}, ID: {award.ID}, Count: {award.Count}");
        }

        [Server]
        private void Server_CreateAwards(List<AwardInfo> awards, Vector3 centerPos)
        {
            var posList = BlockPointHelper.Instance.GetValidatedGridPoints(centerPos, 1f, awards.Count);
            for (var i = 0; i < awards.Count; i++)
            {
                if (i >= posList.Count) break;

                var award = awards[i];
                var pos = posList[i];
                // if (!RandPointHelper.Instance.TryGetPointOnNavMeshInRadius(centerPos, 3f, out var pos))
                // {
                //     continue;
                // }

                this.Server_CreateAward(award, pos);
            }
        }

        [Server]
        private void Server_CreateMoneyItem(int moneyType, int moneyNum, Vector3 position)
        {
            // 检查MoneyType是否合法
            if (!Enum.IsDefined(typeof(MoneyType), moneyType))
            {
                QUnity.Logger.LogError($"CreateMoneyItem: MoneyType Error, MoneyType: {moneyType}");
                return;
            }

            var prefab = NetworkManager.singleton.spawnPrefabs.Find(prefab => prefab.name == "Item");
            var go = Instantiate(prefab);
            go.SetActive(false);
            var item = go.GetComponent<Item>();
            item.SetMoney((MoneyType)moneyType, moneyNum, position);
            go.SetActive(true);

            NetworkServer.Spawn(go);
        }

        [Server]
        public void Server_RemoveItem(Entity itemEntity)
        {
            World.Default.RemoveEntity(itemEntity);
        }

        [Server]
        public void Server_CreateAreaTrigger(string eventID, TransformInfo transformInfo)
        {
            var prefab = NetworkManager.singleton.spawnPrefabs.Find(prefab =>
                prefab.name == "AreaTrigger"
            );
            var go = Instantiate(prefab);

            go.SetActive(false);
            var areaTrigger = go.GetComponent<AreaTrigger>();
            areaTrigger.transform.position = Scenes.ChapterController.Instance.TransformAreaPoint(
                transformInfo.Position
            );
            areaTrigger.transform.rotation = new Quaternion(
                transformInfo.Rotation.x,
                transformInfo.Rotation.y,
                transformInfo.Rotation.z,
                0
            );
            areaTrigger.transform.localScale = transformInfo.Scale;
            areaTrigger.AreaEventID = eventID;
            go.SetActive(true);
            QUnity.Logger.Log(
                $"Create Monster, Raw Position: {transformInfo.Position}, World Position: {areaTrigger.transform.position}, Local Position: {areaTrigger.transform.localPosition}"
            );
            NetworkServer.Spawn(go);
        }

        // 初始化房间奖励
        [Server]
        private void Server_RandomAreaAward()
        {
            ref var areaAwardComp = ref ECSHelper.Instance.PlayerAreaAwardStash.Get(this.Entity);
            areaAwardComp.Awards.Clear();

            var areaInfo = Scenes.ChapterController.Instance.CurrentAreaController.AreaInfo;
            foreach (var award in areaInfo.CompleteAwards)
            {
                if (award == null)
                {
                    continue;
                }

                switch (award.AwardType)
                {
                    case (int)AwardType.Money:
                        var awardInfo = new AwardInfo();
                        awardInfo.AwardType = (AwardType)award.AwardType;
                        awardInfo.ID = award.ID;
                        awardInfo.Count = award.Count;
                        areaAwardComp.Awards.Add(awardInfo);
                        break;
                    case (int)AwardType.SoulEquipPool:
                        for (var i = 0; i < award.Count; i++)
                        {
                            var equipInfo = new AwardInfo();
                            equipInfo.AwardType = AwardType.SoulEquip;
                            equipInfo.ID = equipInfo.SoulEquip.Info.ConfigID;
                            equipInfo.Count = 1;
                            equipInfo.SoulEquip = this.EquipID2Data(equipInfo.ID);
                            areaAwardComp.Awards.Add(equipInfo);
                        }
                        break;
                    default:
                        QUnity.Logger.LogError(
                            $"[AreaAward]AreaID:{areaInfo.Id}, AreaName:{areaInfo.Name}, AwardType:{award.AwardType}区域奖励类型不支持: "
                        );
                        continue;
                }
            }

            // 如果没有奖励，走通用奖励流程
            if (areaAwardComp.Awards.Count == 0)
            {
                var awardInfos = this.RandAreaCommonAward();
                foreach (var awardInfo in awardInfos)
                {
                    switch (awardInfo.AwardType)
                    {
                        case AwardType.Money:
                            areaAwardComp.Awards.Add(awardInfo);
                            break;
                        case AwardType.SoulEquip:
                            for (var count = 0; count < awardInfo.Count; count++)
                            {
                                var award = new AwardInfo();
                                award.AwardType = AwardType.SoulEquip;
                                award.ID = awardInfo.ID;
                                award.Count = 1;
                                award.SoulEquip = this.EquipID2Data(awardInfo.ID);
                                areaAwardComp.Awards.Add(award);
                            }

                            break;
                        default:
                            QUnity.Logger.LogError(
                                $"[AreaAward]AreaID:{areaInfo.Id}, AreaName:{areaInfo.Name}, AwardType:{awardInfo.AwardType}区域奖励类型不支持!!"
                            );
                            break;
                    }
                }
            }
        }

        //--------------------------------------------------------------------------------------------------------------------
        // Rand
        private List<AwardInfo> RandAreaCommonAward()
        {
            var awardInfos = new List<AwardInfo>();

            // 随机品质
            var quantity = Scenes.ChapterController.Instance.RandQuantity();

            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            var awardType = randComp.Control.AreaCommonAwardRandom.RandAwardType();
            if (awardType == ItemType.SoulEquip)
            {
                var awardEquip = RandEquip(quantity);
                awardInfos.Add(awardEquip);
            }
            else
            {
                var awardResoures = RandResource(quantity);
                awardInfos.AddRange(awardResoures);
            }

            return awardInfos;
        }

        private List<AwardInfo> RandAwardPool(int poolID)
        {
            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            var randAward = randComp.Control.AwardPoolRandom.DrawOne(poolID);
            if (randAward == null)
            {
                QUnity.Logger.LogError($"[RandAwardPool]PoolID:{poolID}没有奖励");
                return null;
            }

            return randAward.AwardInfos;
        }

        private List<AwardInfo> RandResource(int quality)
        {
            var poolID = 100;
            switch (quality)
            {
                case (int)Quality.Green:
                    poolID = 200;
                    break;
                case (int)Quality.Purple:
                    poolID = 300;
                    break;
                case (int)Quality.Orange:
                    poolID = 400;
                    break;
                case (int)Quality.Red:
                    poolID = 500;
                    break;
                default:
                    break;
            }

            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            return randComp.Control.DrawOneAward(poolID);
        }

        // 因为奖励会有多个奖励,需要将他们一一展开,便于掉落呈现
        private List<AwardInfo> TransformAwards(List<AwardInfo> awardInfos)
        {
            var awardResult = new List<AwardInfo>();
            foreach (var awardInfo in awardInfos)
            {
                switch (awardInfo.AwardType)
                {
                    case AwardType.Money:
                        awardResult.Add(awardInfo);
                        break;
                    // 处理装备奖励
                    case AwardType.SoulEquip:
                        // 有多个装备奖励,需要展开
                        for (var count = 0; count < awardInfo.Count; count++)
                        {
                            var award = new AwardInfo();
                            award.AwardType = AwardType.SoulEquip;
                            award.ID = awardInfo.ID;
                            award.Count = 1;
                            // 新的装备奖励没有数据时,随机词条并创建数据
                            if (award.SoulEquip == null)
                            {
                                award.SoulEquip = EquipID2Data(award.ID);
                            }
                            // 有数据直接拷贝
                            else
                            {
                                award.SoulEquip = awardInfo.SoulEquip;
                            }
                            awardResult.Add(award);
                        }
                        break;
                    case AwardType.Weapon:
                        if (awardInfo.RandAttrs == null) awardInfo.RandAttrs = new List<int>();
                        for (var count = 0; count < awardInfo.Count; count++)
                        {
                            var award = new AwardInfo();
                            award.AwardType = AwardType.Weapon;
                            award.ID = awardInfo.ID;
                            award.Count = 1;
                            award.RandAttrs = awardInfo.RandAttrs;
                            awardResult.Add(award);
                        }
                        break;
                    // 处理装备池奖励
                    case AwardType.SoulEquipPool:
                        for (var count = 0; count < awardInfo.Count; count++)
                        {
                            var quality = ChapterController.Instance.RandQuantity();
                            var equip = RandEquip(quality);
                            if (equip == null) continue;
                            awardResult.Add(equip);
                        }
                        break;
                    // 处理武器池奖励
                    case AwardType.WeaponPool:
                        for (var count = 0; count < awardInfo.Count; count++)
                        {
                            var quality = ChapterController.Instance.RandQuantity();
                            var weapon = RandWeapon(quality);
                            if (weapon == null) continue;
                            awardResult.Add(weapon);
                        }
                        break;
                    // 处理奖励池奖励
                    case AwardType.AwardPool:
                        for (var count = 0; count < awardInfo.Count; count++)
                        {
                            // 先进行奖励池随机
                            var randAward = RandAwardPool(awardInfo.ID);
                            if (randAward == null || randAward.Count <= 0) continue;
                            // 递归展开奖励池奖励
                            var randAwards = this.TransformAwards(randAward);
                            if (randAwards == null || randAwards.Count <= 0) continue;
                            awardResult.AddRange(randAwards);
                        }
                        break;
                    default:
                        QUnity.Logger.LogError(
                            $"[TransformAwards]AwardType:{awardInfo.AwardType}奖励类型不支持!!"
                        );
                        break;
                }
            }
            return awardResult;
        }
    }
}
