using System.Collections.Generic;
using UnityEngine;

using NXII.MapEditor;

namespace NXII.Battle.BattleTask
{
    public class BattleStageTotalCount : MaxValueTask, IBattleTask
    {
        public TaskType TaskType { get; } = TaskType.BattleStageTotalCount;

        public static bool CheckTaskValue(List<string> taskParams)
        {
            return ValueParser(taskParams, out int completeValue);
        }

        public BattleStageTotalCount(List<string> taskParams)
        {
            ValueParser(taskParams, out int completeValue);
            CompleteValue = completeValue;

            // 获取当前已经完成的关卡数量
            // todo
            // UpdateData();

            // test
            UpdateData(1);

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
            if (value is int completeValue)
            {
                UpdateData(completeValue);
                Debug.Log($"Task:{TaskType}任务进度更新: {GetTaskValue()}/{GetCompleteValue()}");
            }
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

            // 角色等级必须大于0
            if (completeValue <= 0)
            {
                return false;
            }

            return true;
        }
    }
}