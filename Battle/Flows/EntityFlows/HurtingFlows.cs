using Mirror;
using NXII.Battle.ECS;

namespace NXII.Battle.Flows
{
    /// <summary>
    /// 伤害0判断
    /// </summary>
    public sealed class HurtingZeroJudge : IHurtingFlow
    {
        [Server]
        public bool OnHurting(ref HurtingData data)
        {
            if (data.Hurt == 0)
            {
                // No damage to apply
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// 护盾伤害吸收
    /// </summary>
    public sealed class HurtingHudun : IHurtingFlow
    {
        [Server]
        public bool OnHurting(ref HurtingData data)
        {
            var hudun = data.Target.GetIntProperty(AttributesType.Shield);
            if (hudun > 0 && data.Hurt > 0)
            {
                //有护盾值,先扣除护盾值
                data.Target.AddShield(-data.Hurt);
                int overflow = data.Hurt - hudun;
                data.Hurt = overflow > 0 ? overflow : 0; //溢伤
            }

            return true;
        }
    }


    public sealed class Hurting : IHurtingFlow
    {
        [Server]
        public bool OnHurting(ref HurtingData data)
        {
            if (data.Hurt == 0)
            {
                return false;
            }
            else
            {
                var nowHp = data.Target.AddHp(-data.Hurt);
                if (nowHp == 0)
                {
                    data.IsDie = true;
                }
            }

            return true;
        }
    }
}
