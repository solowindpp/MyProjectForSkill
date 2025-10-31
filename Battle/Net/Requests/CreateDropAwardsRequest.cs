using System.Collections.Generic;
using Mirror;
using NXII.MapEditor;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 在一个范围内创建多个掉落物
        /// </summary>
        [Command]
        public void CreateDropAwardsRequest(List<int> awardTypes, List<int> awardIds, List<int> counts, Vector3 centerPos)
        {
            // 没有坐标则设定为玩家当前坐标
            if (centerPos == Vector3.zero)
            {
                centerPos = this.transform.position;
            }

            var awards = new List<AwardInfo>();
            for (int i = 0; i < awardTypes.Count; i++)
            {
                awards.Add(new AwardInfo()
                {
                    AwardType = (AwardType)awardTypes[i],
                    ID = awardIds[i],
                    Count = counts[i],
                });
            }

            awards = this.TransformAwards(awards);
            if (awards == null || awards.Count == 0)
            {
                return;
            }

            this.Server_CreateAwards(awards, centerPos);
        }

        [Command]
        public void CreateDropAwardRequest(int awardType, int awardId, int count, Vector3 pos)
        {
            // 没有坐标则设定为玩家当前坐标
            if (pos == Vector3.zero)
            {
                pos = this.transform.position;
            }

            var awards = new List<AwardInfo>()
            {
                new AwardInfo()
                {
                    AwardType = (AwardType)awardType,
                    ID = awardId,
                    Count = count,
                },
            };

            awards = this.TransformAwards(awards);
            if (awards == null || awards.Count == 0)
            {
                return;
            }

            if (awards.Count == 1)
            {
                this.Server_CreateAward(awards[0], pos);
                return;
            }

            this.Server_CreateAwards(awards, pos);
        }
    }
}