using System;

namespace NXII.Battle
{
    public class NPCTrigger : ActTrigger
    {
        public NPCType NPCType;
        
        protected override string GetTypeName()
        {
            return Enum.GetName(typeof(NPCType), NPCType);
        }
    }
}