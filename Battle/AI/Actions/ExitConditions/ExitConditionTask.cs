using NodeCanvas.Framework;

namespace GameMain.Scripts.NXII.Battle.AI.Actions.ExitConditions
{
    /// <summary>
    /// 退出条件接口，用于装饰器模式的外部黑板输入退出条件
    /// </summary>
    public abstract class ExitConditionTask : Task
    {
        /// <summary>
        /// 初始化退出条件
        /// </summary>
        /// <param name="actionTask">关联的Action任务</param>
        public abstract void Initialize(ActionTask actionTask);

        /// <summary>
        /// 检查是否满足退出条件
        /// </summary>
        /// <returns>true表示满足退出条件</returns>
        public abstract bool ShouldExit();

        /// <summary>
        /// 重置退出条件状态
        /// </summary>
        public abstract void Reset();
    }
}
