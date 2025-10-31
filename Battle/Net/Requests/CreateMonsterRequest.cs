using Mirror;
using NXII.MapEditor;


namespace NXII.Battle
{
    public partial class Player
    {
        [Command]
        public void CreateMonsterRequest(int monsterId, string eventId, TransformInfo transformInfo, float outerRadius, float innerRadius)
        {
            this.Server_CreateMonster(monsterId, eventId, transformInfo, outerRadius, innerRadius);
        }

        [Command]
        public void CreateMonsterRequest(int monsterId, string eventId, TransformInfo transformInfo, string groupKey, int groupIndex, int groupTotalCount)
        {
            this.Server_CreateMonster(monsterId, eventId, transformInfo, 0f, 0f, groupKey, groupIndex, groupTotalCount);
        }
    }
}
