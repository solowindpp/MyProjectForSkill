using System.Collections.Generic;
using NXII.MapEditor;

namespace NXII.Battle.BattleTask
{
    public class BattleKillAnyEnemyCount : MaxValueTask, IBattleTask
    {
        public TaskType TaskType { get; } = TaskType.BattleKillAnyEnemyCount;

        public static bool CheckTaskValue(List<string> taskParams)
        {
            return ValueParser(taskParams, out int monsterId, out int completeValue);
        }

        public BattleKillAnyEnemyCount(List<string> taskParams)
        {
            ValueParser(taskParams, out int monsterId, out int completeValue);
            this.CompleteValue = completeValue;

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
            // UpdateData();
        }

        private static bool ValueParser(List<string> taskParams, out int monsterId, out int completeValue)
        {
            monsterId = -1;
            completeValue = -1;
            if (taskParams == null || taskParams.Count != 2)
            {
                return false;
            }

            // 解析数值
            if (!int.TryParse(taskParams[0], out monsterId))
            {
                return false;
            }

            // 怪物ID必须大于0
            if (monsterId <= 0)
            {
                return false;
            }

            if (!int.TryParse(taskParams[1], out completeValue))
            {
                return false;
            }

            // 数量必须大于0
            if (completeValue <= 0)
            {
                return false;
            }

            return true;
        }
    }
}