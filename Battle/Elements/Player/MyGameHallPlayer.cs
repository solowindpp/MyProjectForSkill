using Mirror;
using NXII.Battle.Scenes.GameHall;
using QkFramework;
using System.Collections.Generic;
using NXII.Battle.ECS;
using NXII.Configs;
using NXII.MapEditor;
using UnityEngine;
using RayFire;
using QkFramework.Systems.Api.MDB;
using QkFramework.Injection;
using UnityEngine.Playables;
using NXII.Cmds;

namespace NXII.Battle
{
    public partial class Player
    {
        // private RayfireRigid _rigid;

        /// <summary>
        /// 海开
        /// </summary>
        [Command]
        public void OpenSea()
        {
            // if (!this.isLocalPlayer) return;
            GameHall.Instance.OpenSea();

            // Elong Test
            var awardTypes = new List<int>()
                {  (int)AwardType.Money, (int)AwardType.SoulEquip, (int)AwardType.Weapon };
            var awardIds = new List<int>()
                { (int)MoneyType.TalentPoint, 1110, UnityEngine.Random.Range(1001, 1004) };
            var counts = new List<int>() { 1, 1, 1 };
            this.CreateDropAwardsRequest(awardTypes, awardIds, counts, Vector3.zero);

            // this.CreateDropAwardRequest((int)AwardType.SoulEquip, 1110, 1, Vector3.zero);

            // 测试随机词条
            var list = MdbSystem.GetTable<SoulEquip>().Rows;
            var qualityList = MdbSystem.GetTable<Configs.Quality>().Rows;
            var randComp = ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);

            foreach (var config in list)
            {
                var qualityConfig = qualityList.Find(c => c.ID == config.Quality);
                if (qualityConfig == null)
                {
                    QUnity.Logger.LogError(
                        $"Quality config not found for Equip: {config.ID}, Quality: {config.Quality}");
                    continue;
                }

                var randSubArrt = randComp.Control.EquipAttrPool.RandAttr(config.MainTag, config.SubTag, config.Quality,
                    qualityConfig.EquipSubAttrCount);
                QUnity.Logger.Log(
                    $"---------------------测试随机词条, EquipID:{config.ID}, RandAttrs:{string.Join(",", randSubArrt)}---------------------");
            }
            // 测试返回主界面
            // this.CmdSystem.Excute<BackToStartCommand>();

            // 在Secne中找到节点DirectorPlayerMoveTest
            // var director = GameObject.Find("DirectorPlayerMoveTest").GetComponent<PlayableDirector>();
            // director.Play();

            // this.PlayTimeline();
        }

        public void CreateStartAward()
        {
            var awards = QUnity.That.Get<IMDBSystem>().GetTable<SystemGlobal>().Rows.GetStartAward();
            var points = GameHall.Instance.GetStartDropPoints();

            // var points = BlockPointHelper.Instance.GetValidatedGridPoints(this.transform.position, 3.0f, 9);

            for (var i = 0; i < awards.Count; i++)
            {
                var awardInfo = awards[i];
                if (i >= points.Count) break;

                var point = points[i];
                this.CreateDropAwardRequest((int)awardInfo.AwardType, awardInfo.ID, awardInfo.Count, point);
            }
        }

    }
}
