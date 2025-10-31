using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionKillOrderTagAndCountEnemy : IEventCondition
    {
        private bool _isComplete = false;
        private KillOrderTagAndCountEnemyEventData _eventData;

        public EventConditionKillOrderTagAndCountEnemy(IEventData eventData)
        {
            this._eventData = eventData as KillOrderTagAndCountEnemyEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.KillOrderTagAndCountEnemy;
        }

        public void Reset()
        {
            this._isComplete = false;
        }

        public bool IsComplete()
        {
            return _isComplete;
        }

        public bool CheckComplete()
        {
            if (_isComplete)
            {
                return true;
            }

            // 获取击杀数量
            var killCount = ChapterController.Instance.GetMonsterDeadCount(this._eventData.Tag);
            this._isComplete = killCount >= this._eventData.Count;
            return this._isComplete;
        }
    }
}
