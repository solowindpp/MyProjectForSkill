using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using IEventData = NXII.MapEditor.IEventData;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionOnKillAllEnemyInEvent : IEventCondition
    {
        private bool _isComplete = false;
        private KillAllEnemyInEventEventData _eventData;
        private string _tag;

        public EventConditionOnKillAllEnemyInEvent(IEventData eventData, string tag)
        {
            this._eventData = eventData as KillAllEnemyInEventEventData;
            this._tag = tag;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public void Reset()
        {
            this._isComplete = false;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.KillAllEnemyInEvent;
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

            // 获取当前区域内的怪物存活数量
            var count = Scenes.ChapterController.Instance.GetMonsterAliveCount(this._tag);
            this._isComplete = count <= 0;
            return this._isComplete;
        }
    }
}
