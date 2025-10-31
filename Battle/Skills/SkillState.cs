namespace NXII.Battle
{

    /// <summary>
    /// 技能当前状态
    /// </summary>
    public enum SkillState
    {
        None,
        /// <summary>
        /// 加载中
        /// </summary>
        Loading,
        /// <summary>
        /// 加载完成
        /// </summary>
        Loaded,
        /// <summary>
        /// CD 中
        /// </summary>
        Cd,
        /// <summary>
        /// 可以释放
        /// </summary>
        IsReady,
        /// <summary>
        /// 已销毁
        /// </summary>
        Destroy
    }

}
