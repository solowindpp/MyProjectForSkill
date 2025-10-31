namespace NXII.Battle
{
    /// <summary>
    /// 攻击类型
    /// </summary>
    public enum AttackType
    {
        /// <summary>
        /// 普通攻击开始
        /// </summary>
        NormalAttackStart,
        /// <summary>
        /// 普通攻击结束
        /// </summary>
        NormalAttackEnd,
        /// <summary>
        /// 特殊攻击开始
        /// </summary>
        SpecialAttackStart,
        /// <summary>
        /// 特殊攻击结束
        /// </summary>
        SpecialAttackEnd,
        /// <summary>
        /// 闪避开始
        /// </summary>
        InstantDodgeStart,
        /// <summary>
        /// 闪避结束
        /// </summary>
        InstantDodgeEnd,
        /// <summary>
        /// 大招开始
        /// </summary>
        BigAttackStart,
        /// <summary>
        /// 大招结束
        /// </summary>
        BigAttackEnd,
        /// <summary>
        /// 吃血瓶
        /// </summary>
        HealthVialStart,
        /// <summary>
        /// 吃血瓶结束
        /// </summary>
        HealthVialEnd,
    }
}