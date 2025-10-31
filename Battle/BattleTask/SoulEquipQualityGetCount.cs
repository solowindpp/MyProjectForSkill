using System.Collections.Generic;
using NXII.MapEditor;

namespace NXII.Battle.BattleTask
{
    public class SoulEquipQualityGetCount : AccumulateValueTask, IBattleTask
    {
        private int _quality;
        public TaskType TaskType { get; } = TaskType.SoulEquipQualityGetCount;

        public static bool CheckTaskValue(List<string> taskParams)
        {
            return ValueParser(taskParams, out int quality, out int completeValue);
        }

        public SoulEquipQualityGetCount(List<string> taskParams)
        {
            ValueParser(taskParams, out int quality, out int completeValue);
            CompleteValue = completeValue;
            _quality = quality;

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

        private static bool ValueParser(List<string> taskParams, out int quality, out int completeValue)
        {
            completeValue = -1;
            quality = -1;
            if (taskParams == null || taskParams.Count != 2)
            {
                return false;
            }

            // 解析数值
            if (!int.TryParse(taskParams[0], out quality))
            {
                return false;
            }

            // 品质必须大于0
            if (quality < 0)
            {
                return false;
            }

            if (!int.TryParse(taskParams[1], out completeValue))
            {
                return false;
            }

            // 必须大于0
            if (completeValue <= 0)
            {
                return false;
            }

            return true;
        }
    }
}