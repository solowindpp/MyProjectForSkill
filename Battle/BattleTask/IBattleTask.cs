using NXII.MapEditor;
using System;

namespace NXII.Battle.BattleTask
{
    public interface IBattleTask
    {
        public TaskType TaskType { get; }
        public void Stop();
        public void UpdateTaskValue(object value);
        public void ResetData();
        public void CheckComplete();
        public bool IsComplete();
        public void OnTaskComplete(Action onTaskComplete);

        // public int GetTaskValue();

        // public int GetCompleteValue();
    }
}