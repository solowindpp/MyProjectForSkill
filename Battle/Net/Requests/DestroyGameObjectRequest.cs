using Mirror;
using NXII.Battle.ECS;
using QkFramework;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 销毁GameObject请求
        /// </summary>
        [Command]
        public void DestroyGameObjectRequest(uint uniqueId)
        {
            if (NetworkServer.spawned.TryGetValue(uniqueId, out var networkIdentity))
            {
                NetworkServer.Destroy(networkIdentity.gameObject);
            }
        }

    }
}
