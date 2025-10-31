using NXII.MapEditor;
using System.Collections.Generic;

namespace NXII.Battle.BattleTask
{
    public class AchievementByIDComplete : StringKeyValueTask, IBattleTask
    {
        public TaskType TaskType { get; } = TaskType.AchievementByIDComplete;

        public static bool CheckTaskValue(List<string> taskParams)
        {
            return ValueParser(taskParams, out string completeValue);
        }

        public AchievementByIDComplete(List<string> taskParams)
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