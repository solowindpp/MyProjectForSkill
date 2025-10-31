using Mirror;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.HurtHud;
using QkFramework.Systems.HurtHud;
using UnityEngine;
using NXII.Battle.ECS;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 被击
        /// </summary>
        /// <param name="hurt"></param>
        /// <param name="isCrit"></param>
        /// <param name="isSlay"></param>
        [ClientRpc]
        public override void BeHitRPC(uint netId, int hurt, bool isCrit, bool isSlay)
        {
            if (this.isLocalPlayer)
            {
                //HurtHudStyleType style = isCrit ? HurtHudStyleType.FireAtkCrit : HurtHudStyleType.NormalAtk;
                //QUnity.That.Get<IHurtHudSystem>().CreatFloatingText(style, hurt.ToString(), this.Transform.position);

                HurtHudStyleType style = isCrit ? HurtHudStyleType.FireAtkCrit : HurtHudStyleType.NormalAtk;
            
            // --- 这是你需要修改的地方 ---
            
            // 1. 获取这个Player对应的Entity
            //    (我假设 'this.Entity' 是有效的，如果不是，你需要找到获取它的方法)
            var playerEntity = this.Entity; 

            // 2. 像 BloodHudMediator 一样获取组件
            var posComp = ECSHelper.Instance.PositionStash.Get(playerEntity);
            var bodyRadiusComp = ECSHelper.Instance.BodyRadiusStash.Get(playerEntity);

            // 3. 计算头顶位置
            var headPosition = posComp.position + Vector3.up * bodyRadiusComp.Height;
            
            // 4. 使用 "headPosition" 而不是 "this.Transform.position"
            QUnity.That.Get<IHurtHudSystem>().CreatFloatingText(
                style, 
                hurt.ToString(), 
                headPosition // <-- 使用正确的位置
            );
            
            // --- 修改结束 ---

            }
            base.BeHitRPC(netId, hurt, isCrit, isSlay);
        }
    }
}
