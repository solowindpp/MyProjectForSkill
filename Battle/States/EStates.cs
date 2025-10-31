namespace NXII.Battle.States
{
    /// <summary>
    /// 元素状态
    /// </summary>
    public sealed class EStates
    {
        public const int None = 0;

        /// <summary>
        /// 待机
        /// </summary>
        public const int IDLE = 1;

        /// <summary>
        /// 移动
        /// </summary>
        public const int Move = 2;

        /// <summary>
        /// 普通攻击
        /// </summary>
        public const int NORMAL_ATTACK = 3;

        /// <summary>
        /// 普通攻击 尾招
        /// </summary>
        public const int NORMAL_ATTACK_END = 4;

        /// <summary>
        /// 瞬闪
        /// </summary>
        public const int INSTANT_DOGE = 5;

        /// <summary>
        /// 特殊技能 Y技
        /// </summary>
        public const int SPECAIL_SKILL = 6;

        /// <summary>
        /// 换装
        /// </summary>
        public const int CHANGE_EQUIPMENT = 7;

        public const int ATTACK = 8;

        public const int BEHIT = 9;

        /// <summary>
        /// 玩家被击退
        /// </summary>
        public const int KNOCKBACK = 10;

        public const int AIM_START = 11;

        public const int AIM_LOOP = 12;

        /// <summary>
        /// 死亡
        /// </summary>
        public const int Die = 13;
        /// <summary>
        /// 玩家死亡
        /// </summary>
        public const int PlayerDie = 14;
        /// <summary>
        /// 玩家重生
        /// </summary>
        public const int PlayerReborn = 15;

        /// <summary>
        /// 玩家大招
        /// </summary>
        public const int PlayerBigSKill = 16;

        /// <summary>
        /// 出生
        /// </summary>
        public const int Born = 17;

        /// <summary>
        /// 吃血瓶
        /// </summary>
        public const int HealthVial = 18;

        public const int READYTOBATTLE = 19;

        /// <summary>
        /// 眩晕
        /// </summary>
        public const int Dizziness = 20;

        /// <summary>
        /// 定身状态
        /// </summary>
        public const int Freeze = 21;

        /// <summary>
        /// 移动到目标
        /// </summary>
        public const int MoveToTarget = 22;

        /// <summary>
        /// 移动至目标点
        /// </summary>
        public const int MoveToVector = 23;

        /// <summary>
        /// 远离目标
        /// </summary>
        public const int Runaway = 24;

        /// <summary>
        /// 八方向移动
        /// </summary>
        public const int EightDirectionMove = 25;

        /// <summary>
        /// 切线移动
        /// </summary>
        public const int TangentMove = 26;

        /// <summary>
        /// 巡逻
        /// </summary>
        public const int Patrol = 27;
        /// <summary>
        /// 移动至目标点
        /// </summary>
        public const int PlayerMoveToState = 28;

    }
}
