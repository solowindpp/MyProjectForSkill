using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionAliveOrderTagAndCountEnemy : IEventCondition
    {
        private bool _isComplete = false;
        private AliveOrderTagAndCountEnemyEventData _eventData;

        public EventConditionAliveOrderTagAndCountEnemy(IEventData eventData)
        {
            this._eventData = eventData as AliveOrderTagAndCountEnemyEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.AliveOrderTagAndCountEnemy;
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
            var aliveCount = ChapterController.Instance.GetMonsterAliveCount(this._eventData.Tag);
            this._isComplete = aliveCount <= this._eventData.Count;
            return this._isComplete;
        }
    }
}
