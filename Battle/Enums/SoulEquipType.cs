namespace NXII.Battle
{
    /// <summary>
    /// 灵魂配件主属性类型
    /// </summary>
    public enum SoulEquipMainAttrType
    {
        None = -1,

        /// <summary>
        /// 武器
        /// </summary>
        Weapon = 0,

        /// <summary>
        /// 特殊攻击
        /// </summary>
        Special = 1,

        /// <summary>
        /// 大招
        /// </summary>
        BigSkill = 2,

        /// <summary>
        /// 瞬闪
        /// </summary>
        Dash = 3,
    }

    /// <summary>
    /// 技能类型
    /// </summary>
    public enum SkillType
    {
        None = SoulEquipMainAttrType.None,
        Weapon = SoulEquipMainAttrType.Weapon,
        Special = SoulEquipMainAttrType.Special,
        BigSkill = SoulEquipMainAttrType.BigSkill,
        Dash = SoulEquipMainAttrType.Dash,
        Reborn = 10,
        Die = 11,
        Dynamic = 12,
        Born = 13,
    }
}
