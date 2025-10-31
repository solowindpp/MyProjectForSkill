using System.Collections.Generic;
using Mirror;
using NXII.DB;
using NXII.MapEditor;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 创建已知的装备
        /// </summary>
        [Command]
        public void CreateOldEquipItemRequest(int id, List<int> subAttrs, string owner, bool isShared, Vector3 position)
        {
            // 没有坐标则设定为玩家当前坐标
            if (position == Vector3.zero)
            {
                position = this.transform.position;
            }

            var data = new SoulEquipData(id, subAttrs, owner, isShared);
            this.Server_CreateSoulEquipItem(data, position);
        }
    }
}
