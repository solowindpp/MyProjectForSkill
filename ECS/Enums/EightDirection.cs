namespace NXII.ECS.Enums
{
    /// <summary>
    /// 八方向枚举，用于移动和旋转操作
    /// </summary>
    public enum EightDirection
    {
        Forward = 0,        // 前
        ForwardRight = 45,  // 右前
        Right = 90,         // 右
        BackRight = 135,    // 右后
        Back = 180,         // 后
        BackLeft = 225,     // 左后
        Left = 270,         // 左
        ForwardLeft = 315   // 左前
    }
}