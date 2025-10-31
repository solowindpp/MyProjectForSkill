using System.Collections.Generic;

using NXII.MapEditor;

namespace NXII.Battle.BattleTask
{
    public class BattleTaskFactory
    {
        public static IBattleTask CreateBattleTask(TaskType taskType, List<string> taskParams)
        {
            switch (taskType)
            {
                case TaskType.BattleRoleLevel:
                    return new BattleRoleLevel(taskParams);
                case TaskType.BattleStageTotalCount:
                    return new BattleStageTotalCount(taskParams);
                case TaskType.BattleStageCount:
                    return new BattleStageCount(taskParams);
                case TaskType.BattleStageByIDEnter:
                    return new BattleStageByIDEnter(taskParams);
                case TaskType.WeaponQualityGetCount:
                    return new WeaponQualityGetCount(taskParams);
                case TaskType.SoulEquipQualityGetCount:
                    return new SoulEquipQualityGetCount(taskParams);
                case TaskType.ItemGetCount:
                    return new ItemGetCount(taskParams);
                case TaskType.BattleKillAnyEnemyTotalCount:
                    return new BattleKillAnyEnemyTotalCount(taskParams);
                case TaskType.BattleKillAnyEnemyCount:
                    return new BattleKillAnyEnemyCount(taskParams);
                case TaskType.BattleKillEnemyByIDCount:
                    return new BattleKillEnemyByIDCount(taskParams);
                case TaskType.AchievementByIDComplete:
                    return new AchievementByIDComplete(taskParams);
                case TaskType.StoryByIDComplete:
                    return new StoryByIDComplete(taskParams);
            }

            return null;
        }

        public static bool CheckBattleTask(TaskType taskType, List<string> taskParams)
        {
            switch (taskType)
            {
                case TaskType.BattleRoleLevel:
                    return BattleRoleLevel.CheckTaskValue(taskParams);
                case TaskType.BattleStageTotalCount:
                    return BattleStageTotalCount.CheckTaskValue(taskParams);
                case TaskType.BattleStageCount:
                    return BattleStageCount.CheckTaskValue(taskParams);
                case TaskType.BattleStageByIDEnter:
                    return BattleStageByIDEnter.CheckTaskValue(taskParams);
                case TaskType.WeaponQualityGetCount:
                    return WeaponQualityGetCount.CheckTaskValue(taskParams);
                case TaskType.SoulEquipQualityGetCount:
                    return SoulEquipQualityGetCount.CheckTaskValue(taskParams);
                case TaskType.ItemGetCount:
                    return ItemGetCount.CheckTaskValue(taskParams);
                case TaskType.BattleKillAnyEnemyTotalCount:
                    return BattleKillAnyEnemyTotalCount.CheckTaskValue(taskParams);
                case TaskType.BattleKillAnyEnemyCount:
                    return BattleKillAnyEnemyCount.CheckTaskValue(taskParams);
                case TaskType.BattleKillEnemyByIDCount:
                    return BattleKillEnemyByIDCount.CheckTaskValue(taskParams);
                case TaskType.AchievementByIDComplete:
                    return AchievementByIDComplete.CheckTaskValue(taskParams);
                case TaskType.StoryByIDComplete:
                    return StoryByIDComplete.CheckTaskValue(taskParams);
            }

            return false;
        }
    }
}