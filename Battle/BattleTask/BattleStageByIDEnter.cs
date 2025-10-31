using System.Collections.Generic;

using NXII.MapEditor;

namespace NXII.Battle.BattleTask
{
    public class BattleStageByIDEnter : StringKeyValueTask, IBattleTask
    {
        public TaskType TaskType { get; } = TaskType.BattleStageByIDEnter;

        public static bool CheckTaskValue(List<string> taskParams)
        {
            return ValueParser(taskParams, out string completeValue);
        }

        public BattleStageByIDEnter(List<string> taskParams)
        {
            ValueParser(taskParams, out string completeValue);
            CompleteValue = completeValue;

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

        private static bool ValueParser(List<string> taskParams, out string completeValue)
        {
            completeValue = string.Empty;
            if (taskParams == null || taskParams.Count != 1)
            {
                return false;
            }

            return true;
        }
    }
}