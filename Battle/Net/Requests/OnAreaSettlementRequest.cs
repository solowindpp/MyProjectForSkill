using Mirror;
using NXII.Battle.ECS;
using NXII.MapEditor;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 玩家掉落区域奖励
        /// </summary>
        [Command]
        public void DropAreaAwardRequest()
        {
            // 自己掉落自己的奖励
            ref var areaAwardComp = ref ECSHelper.Instance.PlayerAreaAwardStash.Get(this.Entity);
            this.Server_CreateAwards(areaAwardComp.Awards,
                Scenes.ChapterController.Instance.CurrentAreaController.GetDropLocationInfo().Position);
            areaAwardComp.Awards.Clear();

            // 增加完成区域数量
            ref var areaInfoComp = ref ECSHelper.Instance.AreaInfoStash.Get(this.Entity);
            areaInfoComp.CompleteCount++;

            var record = ECSHelper.Instance.PlayerRecordStash.Get(this.Entity);

            // 变更通用随机池
            // ref var randComp = ref ECSHelper.Instance.PlayerRandomPoolStash.Get(this.Entity);
            // randComp.Control.AreaCommonAwardRandom.UpdateCount(record.DropEquipCount[0], record.DropWeaponCount[0], areaInfoComp.CompleteCount);
        }
    }
}
