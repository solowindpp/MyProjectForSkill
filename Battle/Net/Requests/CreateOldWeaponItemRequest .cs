using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 创建已知的武器
        /// </summary>
        [Command]
        public void CreateOldWeaponItemRequest(int id, List<int> subAttrs, string owner, bool isShared, Vector3 position)
        {
            // 没有坐标则设定为玩家当前坐标
            if (position == Vector3.zero)
            {
                position = this.transform.position;
            }

            this.Server_CreateWeaponItem(id, subAttrs, owner, isShared, position);
        }
    }
}
