using NXII.Utils;
using UnityEngine;

namespace NXII.Battle
{
    public static class ColliderExtension
    {
        /// <summary>
        /// 是否碰撞到自己
        /// </summary>
        /// <param name="collider"></param>
        /// <returns></returns>
        public static bool IsMy(this Collider collider)
        {
            return collider.CompareTag(Tags.Hero);
        }
    }
}