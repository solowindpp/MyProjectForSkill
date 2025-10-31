namespace NXII.Battle
{
    /// <summary>
    /// 实体自身事件类型
    /// </summary>
    public enum EntityEventType
    {
        /// <summary>
        /// 攻击事件
        /// </summary>
        Fire,

        /// <summary>
        /// 攻击造成伤害事件
        /// </summary>
        AttackHurt,

        /// <summary>
        /// 基础数值变化事件
        /// </summary>
        NumericChange,

        /// <summary>
        /// 修改武器事件
        /// </summary>
        ChangeWeapon,

        /// <summary>
        /// 装载灵魂装备事件
        /// </summary>
        LoadSoulEquip,

        /// <summary>
        /// 卸载灵魂配件事件
        /// </summary>
        UnloadSoulEquip,

        /// <summary>
        /// 被击事件
        /// </summary>
        BeHit,
        /// <summary>
        /// 进入变身技能事件
        /// </summary>
        EnterTransformSkill,

        /// <summary>
        /// 退出变身技能事件
        /// </summary>
        ExitTransformSkill,
        /// <summary>
        /// 进入大招事件
        /// </summary>
        EnterBigSkill,

        /// <summary>
        /// 退出大招事件
        /// </summary>
        ExitBigSkill,
        /// <summary>
        /// 屏障添加事件
        /// </summary>
        BarrierAdd,
        /// <summary>
        /// 屏障移除事件
        /// </summary>
        BarrierRemove,
        /// <summary>
        /// 格挡成功
        /// </summary>
        BlockEvent,
        /// <summary>
        /// 分解
        /// </summary>
        Disassemble,
        /// <summary>
        /// 技能进入cd状态
        /// </summary>
        SkillInCd,
        /// <summary>
        /// 技能退出Cd状态
        /// </summary>
        SkillExitCd,
        /// <summary>
        /// 货币变化
        /// </summary>
        MoneyChanged
    }
}
