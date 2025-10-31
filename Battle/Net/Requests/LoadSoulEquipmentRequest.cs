using System.Collections.Generic;
using Mirror;
using NXII.DB;

namespace NXII.Battle
{
    public partial class Player
    {
        [Command]
        private void LoadSoulEquipmentRequest(int id, List<int> subAttrs, string owner, bool isShared,
            SoulEquipMainAttrType mainAttrType, int index)
        {
            var soulEquipData = new SoulEquipData(id, subAttrs, owner, isShared, mainAttrType);
            this.DoLoadSoulEquipment(soulEquipData, index);
        }
    }
}
