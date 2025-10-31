using System.Collections.Generic;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.Configs;

namespace NXII.Battle
{
    public partial class Player
    {
        [ClientRpc]
        private void ChangeWeaponRPC(int weaponId, List<int> subAttrs, string owner, bool isShared)
        {
            var weaponData = new WeaponData(weaponId, subAttrs, owner, isShared);

            ref var weaponComp = ref ECSHelper.Instance.WeaponStash.Get(this.Entity);
            if (weaponComp.id != weaponId)
            {
                // var config = this.MdbSystem.GetRow<Weapon>(weaponId);
                weaponComp.id = weaponId;
                weaponComp.Addition = 1 + weaponData.Config.QualityDamage;
                weaponComp.WeaponData = weaponData;

                // 如果骨骼发生变化，重新设置骨骼
                var component = ECSHelper.Instance.HsmStash.Get(this.Entity);
                component.hsm.ChangeStateForce(EStates.CHANGE_EQUIPMENT);
                var eventComp = ECSHelper.Instance.EventStash.Get(this.Entity);
                eventComp.dispatcher.Publish(this,
                    new EntityEventMessageDefine.ChangeWaaponEvent()
                    {
                        OldWeaponId = ECSHelper.Instance.OldWeaponStash.Get(this.Entity).id,
                        NewWeaponId = weaponId
                    });
            }
        }
    }
}