namespace NXII.ECS.Enums
{
    /// <summary>
    /// 移动距离类型枚举，用于八方向移动的距离计算模式
    /// </summary>
    public enum MoveDistanceType
    {
        /// <summary>
        /// 固定距离：按指定方向移动固定距离
        /// </summary>
        FixedDistance = 0,

        /// <summary>
        /// 指定距离：在指定方向上寻找最接近目标距离的可达点
        /// </summary>
        SpecifiedDistance = 1
    }
}