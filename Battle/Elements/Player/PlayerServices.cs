using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using UnityEngine.Playables;

namespace NXII.Battle
{
    public partial class Player
    {
        private SoulEquipData DoLoadSoulEquipment(SoulEquipData soulEquipments, int index)
        {
            // 获取玩家的SoulEquipComponent
            ref SoulEquipComponent comp = ref ECSHelper.Instance.SoulEquipStash.Get(this.Entity);
            SoulEquipData oldEquip = comp.SoulEquipments[index];
            comp.SoulEquipments[index] = soulEquipments;
            return oldEquip;
        }
    }
}
