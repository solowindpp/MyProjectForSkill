using System.Collections.Generic;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using Scellecs.Morpeh;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 切换武器
        /// </summary>
        /// <param name="monsterId"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        [Command]
        public void ChangeWeaponRequest(int weaponId, List<int> subAttrs, string owner, bool isShared)
        {
            this.ChangeWeaponRPC(weaponId, subAttrs, owner, isShared);
        }
    }
}