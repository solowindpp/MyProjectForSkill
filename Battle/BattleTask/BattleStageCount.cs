using System.Collections.Generic;

using NXII.MapEditor;

namespace NXII.Battle.BattleTask
{
    public class BattleStageCount : AccumulateValueTask, IBattleTask
    {
        public TaskType TaskType { get; } = TaskType.BattleStageCount;

        public static bool CheckTaskValue(List<string> taskParams)
        {
            return ValueParser(taskParams, out int completeValue);
        }

        public BattleStageCount(List<string> taskParams)
        {
            ValueParser(taskParams, out int completeValue);
            CompleteValue = completeValue;

            if (IsComplete())
            {
                return;
            }

            // 监听数据变化
            // todo
        }

        // 任务停止监听数据
        public void Stop()
        {
            // todo
        }



        public void UpdateTaskValue(object value)
        {
        }

        // 更新数据时回调
        private void OnUpdateData()
        {
            // this.UpdateData();
        }

        private static bool ValueParser(List<string> taskParams, out int completeValue)
        {
            completeValue = -1;
            if (taskParams == null || taskParams.Count != 1)
            {
                return false;
            }

            // 解析数值
            if (!int.TryParse(taskParams[0], out completeValue))
            {
                return false;
            }

            // 完成关卡必须大于0
            if (completeValue <= 0)
            {
                return false;
            }

            return true;
        }
    }
}