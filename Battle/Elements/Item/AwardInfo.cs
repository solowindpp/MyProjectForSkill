using System.Collections.Generic;
using NXII.MapEditor;

namespace NXII.Battle
{
    public class AwardInfo
    {
        public AwardType AwardType;
        public int ID;
        public int Count;

        public SoulEquipData SoulEquip;
        public List<int> RandAttrs;
    }
}
