using NXII.Battle.BattleTask;
using NXII.Configs;
using NXII.MapEditor;

namespace NXII.Battle.GameAchievement
{
    public class GameAchievement
    {
        public int CurProgress { get; private set; }
        public bool IsComplete { get; private set; }

        private Achievement _config;

        private IBattleTask _task;

        public GameAchievement(Achievement config, int progress = 0, bool isComplete = false)
        {
            CurProgress = progress;
            IsComplete = isComplete;
            _config = config;

            if (IsComplete)
            {
                return;
            }


            // 根据配置表创建任务
            var task = BattleTaskFactory.CreateBattleTask((TaskType)_config.TaskInfo.TaskType,
                _config.TaskInfo.TaskParams);
            if (task == null)
            {
                return;
            }

            _task = task;
            // 任务没有完成
            if (!task.IsComplete())
            {
                // 添加回调,任务完成的时候,检查element是否解锁
                task.OnTaskComplete(OnAchievementComplete);
            }
            // 任务已经完成
            else
            {
                OnAchievementComplete();
            }
        }

        public Achievement GetConfig()
        {
            return _config;
        }


        private void OnAchievementComplete()
        {
            IsComplete = true;
            // todo
            // 发送事件
        }
    }
}