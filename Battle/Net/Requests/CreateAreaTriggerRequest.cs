using Mirror;
using NXII.MapEditor;


namespace NXII.Battle
{
    public partial class Player
    {
        [Command]
        public void CreateAreaTriggerRequest(string eventID, TransformInfo transformInfo)
        {
            this.Server_CreateAreaTrigger(eventID, transformInfo);
        }
    }
}
